using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using TeaQL.Core;
using TeaQL.DataService;

namespace TeaQL.Runtime;

public partial class UserContext
{
    private static readonly IIdSetStore DefaultIdSetStore = new InMemoryIdSetStore();
    private const string ActiveRootResource = "teaql.activeRoot";
    private sealed record LocalCacheEntry(object Value, DateTimeOffset? ExpiresAt);
    private static readonly ConcurrentDictionary<string, LocalCacheEntry> LocalCache = new();
    private sealed record LocalLockEntry(UserContext Owner, DateTimeOffset? ExpiresAt);
    private static readonly object LocalLockGate = new();
    private static readonly Dictionary<string, LocalLockEntry> LocalLocks = new();
    public IMetadataStore? Metadata { get; set; }
    public IEntityRegistry? EntityRegistry { get; set; }
    
    private ConcurrentDictionary<Type, object> _typedResources = new();
    private ConcurrentDictionary<string, object> _namedResources = new();
    private ConcurrentDictionary<string, Value> _locals = new();
    private ConcurrentDictionary<string, List<Action<UserContext, object>>> _entityInitializers = new();
    private ConcurrentBag<object> _managedEntities = new();
    private ConcurrentDictionary<string, IEntityChecker> _checkers = new();
    internal IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> ContextRootFields { get; private set; }
        = new Dictionary<string, IReadOnlyDictionary<string, string>>();
    private MutationPolicyRuntimeState _mutationPolicy = new();
    private SemaphoreSlim _graphSaveGate = new(1, 1);
    // An execution-flow marker distinguishes a nested root Save (which would
    // wait on its own gate) from an independent caller that must still queue.
    // Child flows retain the token, not a permanent flag: once the owner exits,
    // those flows may start a new root Save normally.
    private sealed class GraphSaveInvocation { internal volatile bool Active = true; }
    private AsyncLocal<GraphSaveInvocation?> _graphSaveInvocation = new();
    private GraphMutationSession? _activeGraphSave;
    private DateTimeOffset? _graphFixTime;
    private IBusinessClock _businessClock = SystemBusinessClock.Instance;
    private ISchemaExecutor? _dataServiceSchemaExecutor;
    private ISchemaExecutor? _schemaExecutorOverride;
    private List<FixEvidence> _currentFixEvidence = new();
    private IReadOnlyList<FixEvidence> _lastFixEvidence = Array.Empty<FixEvidence>();
    public IReadOnlyList<FixEvidence> LastFixEvidence => _lastFixEvidence;

    public void RecordFixEvidence(FixEvidence evidence)
    {
        var normalized = (evidence.SourceLabel ?? "").ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(evidence.EntityType) || string.IsNullOrWhiteSpace(evidence.ModelPath)
            || string.IsNullOrWhiteSpace(evidence.SourceLabel) || normalized.Contains("authorization")
            || normalized.Contains("cookie") || normalized.Contains("token="))
            throw new ArgumentException("Fix evidence must contain only safe framework provenance labels");
        if (_activeGraphSave == null && CheckerFixInvocation.Current(this) is { } invocation)
        {
            invocation.Record(evidence);
            return;
        }
        _currentFixEvidence.Add(evidence);
    }

    internal void CompleteStandaloneFixEvidence(IReadOnlyList<FixEvidence> evidence) => _lastFixEvidence = evidence;
    
    public string TraceId { get; set; }
    public string? UserIdentifier { get; set; }
    public string? Timezone { get; set; } = "UTC";
    
    public IServiceProvider? ServiceProvider { get; set; }
    public IRuntimeTelemetry RuntimeTelemetry { get; private set; }
    public RuntimeLogger Logger { get; }
    public IRuntimeTelemetry OperationTelemetry => new LocalLogTelemetry(RuntimeTelemetry, Logger);
    public IDiagnosticSqlLogSink? DiagnosticSqlLogSink { get; private set; }
    public ISensitiveDiagnosticSqlLogSink? SensitiveDiagnosticSqlLogSink { get; private set; }
    public bool QuerySqlLogEnabled { get; private set; } = true;
    public bool MutationSqlLogEnabled { get; private set; } = true;
    public TeaQLLocale Locale { get; private set; } = TeaQLLocale.English;
    public I18nCatalog I18nCatalog { get; private set; } = I18nCatalog.Builtin;
    public IIdSetStore IdSetStore { get; private set; } = DefaultIdSetStore;
    public IEntityReferenceCodec? EntityReferenceCodec { get; private set; }
    public IBusinessIdProfileFactory? BusinessIdProfileFactory { get; private set; }
    public IBusinessIdKeyProvider? BusinessIdKeyProvider { get; private set; }
    public IBusinessIdService? BusinessIdService { get; private set; }
    internal IInternalIdAllocator? InternalIdAllocator { get; private set; }
    public string IdSetPlan { get; private set; } = "ID_SET_DISABLED";
    public ulong IdSetCount { get; private set; }
    public string IdSetCountAccuracy { get; private set; } = "UNKNOWN";

    public UserContext SetLocaleCode(string code) { var locale = TeaQLLocales.Parse(code); Locale = locale; return this; }
    public UserContext SetLanguageCode(string code) => SetLocaleCode(code);
    public UserContext InstallI18nCatalog(I18nCatalog catalog) { I18nCatalog = catalog ?? throw new ArgumentNullException(nameof(catalog)); return this; }
    private CheckerPresentationModel _checkerMessageModel = CheckerPresentationModel.Empty;
    private CheckerMessageCatalog _checkerMessageCatalog = CheckerMessageCatalog.Builtin;
    private CheckerMessageRenderer _checkerMessageRenderer = CheckerMessages.Standard;
    private Action<CheckerMessageWarning> _checkerMessageWarning = CheckerMessages.DefaultWarning;
    public UserContext InstallCheckerPresentationModel(CheckerPresentationModel model) { _checkerMessageModel = model ?? throw new ArgumentNullException(nameof(model)); return this; }
    public UserContext InstallCheckerMessageCatalog(string source) { var catalog = CheckerMessageCatalog.FromJson(source); _checkerMessageCatalog = catalog; return this; }
    public UserContext InstallCheckerMessageRenderer(CheckerMessageRenderer renderer) { _checkerMessageRenderer = renderer ?? throw new ArgumentNullException(nameof(renderer)); return this; }
    public UserContext InstallCheckerMessageWarning(Action<CheckerMessageWarning> warning) { _checkerMessageWarning = warning ?? throw new ArgumentNullException(nameof(warning)); return this; }
    internal CheckerMessageConfiguration CaptureCheckerMessages() => new(_checkerMessageModel, _checkerMessageCatalog, I18nCatalog, Locale, _checkerMessageRenderer, _checkerMessageWarning);
    public IReadOnlyList<CheckResult> TranslateCheckResults(IReadOnlyList<CheckResult> results)
    {
        var config = _activeGraphSave?.CheckerConfiguration ?? CaptureCheckerMessages();
        return CheckerPrivacy.Translate(results, config.Legacy, config.Locale, this, natural: config,
            origin: _activeGraphSave?.CheckerOrigin is { } origin ? new(config.Model, origin) : null);
    }
    public IReadOnlyList<CheckResult> TranslateCheckResultsFrom(string origin, IReadOnlyList<CheckResult> results)
    {
        var config = CaptureCheckerMessages(); var owned = results.Select(result => result.Copy()).ToArray();
        foreach (var result in owned) CheckerMessages.Bind(result, config.Model, origin);
        return CheckerPrivacy.Translate(owned, config.Legacy, config.Locale, this, natural: config);
    }

    public UserContext() : this(RuntimeLogger.Default()) { }

    public UserContext(RuntimeLogger logger)
    {
        Logger = logger ?? throw new ArgumentNullException(nameof(logger));
        DiagnosticSqlLogSink = new RuntimeDiagnosticSqlLogSink(logger);
        RuntimeTelemetry = TelemetryStartup.Default();
        var pid = Environment.ProcessId;
        var threadId = Environment.CurrentManagedThreadId;
        var user = Environment.UserName;
        UserIdentifier = $"{user}@pid-{pid}.tid-{threadId}";
        TraceId = $"req-{pid}-{threadId}-{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}";
    }

    public UserContext WithMetadata(IMetadataStore metadata)
    {
        Metadata = metadata;
        return this;
    }

    public UserContext WithRuntimeTelemetry(IRuntimeTelemetry telemetry)
    {
        RuntimeTelemetry = telemetry ?? NoopRuntimeTelemetry.Instance;
        return this;
    }

    /// <summary>Installs a clock scoped to this context; no global clock is mutated.</summary>
    public UserContext WithBusinessClock(IBusinessClock clock)
    {
        _businessClock = clock ?? throw new ArgumentNullException(nameof(clock));
        return this;
    }

    /// <summary>Returns the date-time used by business logic.</summary>
    public DateTimeOffset BusinessTime => _businessClock.Now;

    /// <summary>Derives the business date from the same context-owned clock.</summary>
    public DateOnly BusinessDate => DateOnly.FromDateTime(BusinessTime.Date);

    public UserContext WithBusinessIdProfileFactory(IBusinessIdProfileFactory factory)
    {
        BusinessIdProfileFactory = factory ?? throw new ArgumentNullException(nameof(factory));
        return this;
    }

    public UserContext WithBusinessIdKeyProvider(IBusinessIdKeyProvider provider)
    {
        BusinessIdKeyProvider = provider ?? throw new ArgumentNullException(nameof(provider));
        return this;
    }

    public UserContext WithBusinessIdService(IBusinessIdService service)
    {
        BusinessIdService = service ?? throw new ArgumentNullException(nameof(service));
        return this;
    }

    public Task<BusinessIdValue> EnsureBusinessIdAsync(BusinessIdDefinition definition,
        string domainRootKey, string aggregateType, IBusinessIdSlot slot) =>
        (BusinessIdService ?? throw new InvalidOperationException(
            "Business ID service is not configured"))
        .EnsureAsync(this, definition, domainRootKey, aggregateType, slot);

    public UserContext WithDiagnosticSqlLogSink(IDiagnosticSqlLogSink? sink)
    {
        DiagnosticSqlLogSink = sink;
        return this;
    }

    public UserContext WithSensitiveDiagnosticSqlLogSink(ISensitiveDiagnosticSqlLogSink? sink)
    {
        SensitiveDiagnosticSqlLogSink = sink;
        return this;
    }

    public UserContext EnableQuerySqlLog(bool enabled = true) { QuerySqlLogEnabled = enabled; return this; }
    public UserContext EnableMutationSqlLog(bool enabled = true) { MutationSqlLogEnabled = enabled; return this; }
    public UserContext DisableQuerySqlLog() => EnableQuerySqlLog(false);
    public UserContext DisableMutationSqlLog() => EnableMutationSqlLog(false);

    internal void RecordExecutionMetadata(ExecutionMetadata? metadata)
    {
        if (metadata?.Statements.Count > 0) { foreach (var child in metadata.Statements) RecordExecutionMetadata(child); return; }
        if (metadata == null) return;
        if (RuntimeTelemetry is IRuntimeSqlTelemetry sqlTelemetry && metadata.SqlCorrelation is { } correlation)
            try { sqlTelemetry.RecordDiagnostic(RuntimeSqlTelemetry.Project(LogPrivacy.Project(metadata), correlation)); }
            catch (Exception error) when (error is not OutOfMemoryException) { }
        var query = metadata.Operation == DataServiceOperation.Query;
        if ((query && !QuerySqlLogEnabled) || (!query && !MutationSqlLogEnabled)) return;
        // Diagnostic projection and application-owned sinks are fail-open.
        // Never log the exception itself: it may contain unmasked SQL values.
        try { SensitiveDiagnosticSqlLogSink?.Write(LogPrivacy.Project(metadata, LogPrivacy.PlaintextEnabled())); }
        catch (Exception error) when (error is not OutOfMemoryException) { }
        try { DiagnosticSqlLogSink?.Write(LogPrivacy.Project(metadata)); }
        catch (Exception error) when (error is not OutOfMemoryException) { }
    }

    public UserContext WithDataService(IDataService provider)
    {
        ArgumentNullException.ThrowIfNull(provider);
        InsertResource<IDataService>(new RuntimeDataService(provider, this));
        void RegisterTransactionExecutor()
        {
            if (provider is ITransactionExecutor transactionExecutor)
            {
                InsertResource<ITransactionExecutor>(transactionExecutor);
                return;
            }
            _typedResources.TryRemove(typeof(ITransactionExecutor), out _);
        }
        RegisterTransactionExecutor();
        _dataServiceSchemaExecutor = provider as ISchemaExecutor;
        return this;
    }

    /// <summary>
    /// Installs internal ID allocation independently of the data service. Generated
    /// graph saves and direct mutations use this capability through the context.
    /// </summary>
    public UserContext WithInternalIdAllocator(IInternalIdAllocator allocator)
    {
        InternalIdAllocator = allocator ?? throw new ArgumentNullException(nameof(allocator));
        return this;
    }

    /// <summary>Reserves identity before constructing a new entity. Allocation
    /// errors and cancellation propagate without falling back to another allocator.</summary>
    public async Task<ulong> NextIdAsync(string entity)
    {
        if (string.IsNullOrWhiteSpace(entity))
            throw new ArgumentException("Entity name is required for ID allocation", nameof(entity));
        var allocator = InternalIdAllocator;
        if (allocator == null)
        {
            var service = RequireResource<IDataService>();
            allocator = service is RuntimeDataService runtime
                ? runtime.IdAllocator : service as IInternalIdAllocator;
        }
        if (allocator == null)
            throw new NotSupportedException("Configured data service requires internal ID allocation support");
        using var command = await EnterTransactionCommandAsync().ConfigureAwait(false);
        var identity = await allocator.NextIdAsync(entity).ConfigureAwait(false);
        if (identity == 0)
            throw new InvalidOperationException($"Internal ID allocator returned zero for {entity}");
        return identity;
    }

    /// <summary>
    /// Installs schema execution independently of the query/mutation data service.
    /// EnsureSchemaAsync remains the application entry point and also runs generated bootstrap.
    /// </summary>
    public UserContext WithSchemaExecutor(ISchemaExecutor executor)
    {
        _schemaExecutorOverride = executor ?? throw new ArgumentNullException(nameof(executor));
        return this;
    }

    public UserContext WithEntityReferenceCodec(IEntityReferenceCodec codec)
    {
        EntityReferenceCodec = codec ?? throw new ArgumentNullException(nameof(codec));
        return this;
    }

    public string EncodeEntityReference(string entityType, ulong id, long version, string purpose, TimeSpan lifetime)
    {
        if (EntityReferenceCodec != null) return EntityReferenceCodec.Encode(entityType, id, version, purpose, lifetime);
        if (!DevelopmentRawEntityReferenceCodec.Enabled) throw new EntityReferenceTokenException("ENTITY_REFERENCE_CODEC_REQUIRED");
        if (string.IsNullOrWhiteSpace(entityType) || id == 0 || lifetime <= TimeSpan.Zero)
            throw new EntityReferenceTokenException("ENTITY_REFERENCE_INVALID");
        var now = DateTimeOffset.UtcNow;
        return DevelopmentRawEntityReferenceCodec.Encode(new EntityReferenceClaims(entityType, id, version, now, now.Add(lifetime), purpose));
    }

    public EntityReferenceClaims DecodeEntityReference(string token, string expectedEntityType, string purpose)
    {
        if (EntityReferenceCodec != null) return EntityReferenceCodec.Decode(token, expectedEntityType, purpose);
        if (!DevelopmentRawEntityReferenceCodec.Enabled) throw new EntityReferenceTokenException("ENTITY_REFERENCE_CODEC_REQUIRED");
        var claims = DevelopmentRawEntityReferenceCodec.Decode(token);
        var now = DateTimeOffset.UtcNow;
        if (claims.ExpiresAt <= now || claims.IssuedAt > now.AddMinutes(1)
            || !string.Equals(claims.EntityType, expectedEntityType, StringComparison.Ordinal)
            || !string.Equals(claims.Purpose, purpose, StringComparison.Ordinal))
            throw new EntityReferenceTokenException("ENTITY_REFERENCE_INVALID");
        return claims;
    }

    public Task<T> ExecuteGraphSaveAsync<T>(string comment, Func<GraphMutationSession, Task<T>> work)
        => ExecuteGraphSaveBoundaryAsync(comment, null, work);

    /// <summary>Generated bridge: validate/fix the complete graph before opening its transaction.</summary>
    public async Task<T> ExecuteGraphSaveAsync<T>(string comment,
        Func<GraphMutationSession, Task> prepare, Func<GraphMutationSession, Task<T>> work)
    {
        ArgumentNullException.ThrowIfNull(prepare);
        ArgumentNullException.ThrowIfNull(work);
        return await ExecuteGraphSaveBoundaryAsync(comment, prepare, work).ConfigureAwait(false);
    }

    private async Task<T> ExecuteGraphSaveBoundaryAsync<T>(string comment,
        Func<GraphMutationSession, Task>? prepare, Func<GraphMutationSession, Task<T>> work)
    {
        try
        {
            _contextTransaction?.RequireWritable();
            var intent = new MutationIntent(comment);
            EnsureGraphSaveCanEnter();
            return await OperationTelemetry.ObserveAsync(RuntimeOperation.Create("mutation", "graph.save"),
                () => ExecuteGraphSaveCoreAsync(intent, prepare, work)).ConfigureAwait(false);
        }
        catch (Exception failure)
        {
            _contextTransaction?.Fail(failure);
            throw;
        }
    }

    private void EnsureGraphSaveCanEnter()
    {
        if (_graphSaveInvocation.Value is { Active: true })
            throw new InvalidOperationException("GRAPH_SAVE_REENTRANT");
    }

    private async Task<T> ExecuteGraphSaveCoreAsync<T>(MutationIntent intent,
        Func<GraphMutationSession, Task>? prepare, Func<GraphMutationSession, Task<T>> work)
    {
        await _graphSaveGate.WaitAsync().ConfigureAwait(false);
        var previousInvocation = _graphSaveInvocation.Value;
        var invocation = new GraphSaveInvocation();
        _graphSaveInvocation.Value = invocation;
        ITransaction? transaction = null;
        GraphMutationSession? session = null;
        try
        {
            _contextTransaction?.RequireWritable();
            session = new GraphMutationSession(this, intent);
            _contextTransaction?.Enlist(session);
            _activeGraphSave = session;
            _mutationPolicy.BeginGraph(intent.Comment);
            _graphFixTime = BusinessTime;
            _currentFixEvidence = new List<FixEvidence>();
            T result;
            try
            {
                if (prepare != null) await prepare(session).ConfigureAwait(false);
                if (!session.IsSealedEmpty)
                {
                    var graphProvider = _contextTransaction?.Provider;
                    if (graphProvider == null)
                    {
                        transaction = await RequireResource<ITransactionExecutor>()
                            .BeginTransactionAsync().ConfigureAwait(false);
                        graphProvider = transaction;
                    }
                    session.AttachTransaction(graphProvider);
                }
                result = await work(session).ConfigureAwait(false);
                session.ValidatePreparedGraphBeforeCommit();
                if (_contextTransaction != null) session.StageSavedState();
                if (transaction != null) await transaction.CommitAsync().ConfigureAwait(false);
            }
            catch (Exception failure)
            {
                if (failure is CheckException check)
                {
                    var config = session.CheckerConfiguration;
                    var errors = check.Violations.Select(error => error.Copy()).ToArray();
                    CheckerPrivacy.Translate(errors, config.Legacy, config.Locale, this, natural: config, origin: new(config.Model, session.CheckerOrigin));
                    check.RefreshPresentation(errors);
                }
                if (_contextTransaction == null)
                {
                    try { if (transaction != null) await transaction.RollbackAsync().ConfigureAwait(false); }
                    finally { session.Restore(); }
                }
                throw;
            }
            if (_contextTransaction == null) await session.CompleteAsync().ConfigureAwait(false);
            return result;
        }
        finally
        {
            try
            {
                // A read-only view of the active List is not an immutable receipt:
                // a later standalone Fix must never append to an older result.
                _lastFixEvidence = Array.AsReadOnly(_currentFixEvidence.ToArray());
                _currentFixEvidence = new List<FixEvidence>();
                if (_contextTransaction == null) session?.Close();
                _activeGraphSave = null;
                _mutationPolicy.EndGraph();
                _graphFixTime = null;
                // The execution-flow marker remains active through provider
                // cleanup, which must not re-enter this still-owned gate.
                transaction?.Dispose();
            }
            finally
            {
                invocation.Active = false;
                _graphSaveInvocation.Value = previousInvocation;
                _graphSaveGate.Release();
            }
        }
    }

    internal void ValidateGraphMutation(MutationRequest request, GraphMutationSession? owner)
    {
        if (owner != null)
        {
            owner.Validate(request);
            if (!ReferenceEquals(owner, _activeGraphSave))
                throw new InvalidOperationException("GRAPH_CAPABILITY_OWNER_MISMATCH");
            return;
        }
        if (_activeGraphSave != null || request.GraphOwner != null)
            throw new InvalidOperationException("GRAPH_CAPABILITY_REQUIRED");
    }

    public UserContext WithIdSetStore(IIdSetStore store)
    {
        IdSetStore = store ?? throw new ArgumentNullException(nameof(store));
        return this;
    }

    internal void ObserveIdSet(string plan, string accuracy = "UNKNOWN", ulong count = 0)
    {
        IdSetPlan = plan;
        IdSetCountAccuracy = accuracy;
        IdSetCount = count;
    }

    internal string IdSetSecurityScope()
    {
        _namedResources.TryGetValue("trustedTenant", out var tenant);
        _namedResources.TryGetValue(ActiveRootResource, out var root);
        _typedResources.TryGetValue(typeof(IRequestPolicy), out var policy);
        var policyIdentity = policy == null
            ? "none"
            : $"{policy.GetType().FullName}:{System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(policy)}";
        return $"{UserIdentifier}|{tenant}|{root}|{policyIdentity}";
    }

    public UserContext WithEntityRegistry(IEntityRegistry registry)
    {
        EntityRegistry = registry;
        return this;
    }

    public UserContext WithRequestPolicy(IRequestPolicy policy)
    {
        InsertResource(policy);
        return this;
    }

    public UserContext WithAppAuditEventSink(IAppAuditEventSink sink)
    {
        InsertResource(sink);
        return this;
    }

    public UserContext WithMutationPolicyRegistry(IMutationPolicyRegistry registry)
    {
        _mutationPolicy.Registry = registry ?? throw new ArgumentNullException(nameof(registry));
        return this;
    }

    public UserContext WithMutationPolicyApprovalProvider(IMutationPolicyApprovalProvider provider)
    {
        _mutationPolicy.ApprovalProvider = provider ?? throw new ArgumentNullException(nameof(provider));
        return this;
    }

    public UserContext WithMutationGovernanceSink(IMutationGovernanceSink sink)
    {
        _mutationPolicy.WarningSink = sink ?? throw new ArgumentNullException(nameof(sink));
        return this;
    }

    public MutationGovernanceSnapshot? CurrentMutationGovernance => _mutationPolicy.Current;

    public MutationGovernanceSnapshot ReviewMutationPlan(MutationPlan plan) =>
        _mutationPolicy.Review(this, plan ?? throw new ArgumentNullException(nameof(plan)));

    public UserContext WithTrustedTenant(string tenant)
    {
        if (string.IsNullOrWhiteSpace(tenant))
            throw new ArgumentException("A trusted tenant is required", nameof(tenant));
        InsertNamedResource("trustedTenant", tenant);
        return this;
    }

    public UserContext WithActiveRoot(string entityType, long id)
    {
        if (string.IsNullOrWhiteSpace(entityType)) throw new ArgumentException("Active root entity type is required", nameof(entityType));
        if (id <= 0) throw new ArgumentOutOfRangeException(nameof(id), "Active root id must be positive");
        InsertNamedResource(ActiveRootResource, new ContextEntityRef(entityType, id));
        return this;
    }

    public ContextEntityRef RequireActiveRoot(string expectedEntityType)
    {
        if (!_namedResources.TryGetValue(ActiveRootResource, out var value) || value is not ContextEntityRef root)
            throw new ContextRootException(expectedEntityType, null, "Active root is missing from UserContext");
        if (!string.Equals(root.EntityType, expectedEntityType, StringComparison.Ordinal))
            throw new ContextRootException(expectedEntityType, root, $"Active root type is {root.EntityType}, expected {expectedEntityType}");
        return root;
    }

    /// <summary>
    /// Generator integration scope for generated bootstrap mutations. It supplies the stable audit
    /// actor/category and active root, then restores the caller's context exactly on disposal.
    /// </summary>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public IDisposable EnterGeneratedBootstrap(string rootEntityType, long rootId)
    {
        var previousUser = UserIdentifier;
        var hadRoot = _namedResources.TryGetValue(ActiveRootResource, out var previousRoot);
        var hadCategory = _namedResources.TryGetValue("bootstrapCategory", out var previousCategory);
        UserIdentifier = "teaql-generated-bootstrap";
        WithActiveRoot(rootEntityType, rootId);
        InsertNamedResource("bootstrapCategory", "runtime-bootstrap");
        return new DelegateDisposable(() =>
        {
            UserIdentifier = previousUser;
            RestoreNamedResource(ActiveRootResource, hadRoot, previousRoot);
            RestoreNamedResource("bootstrapCategory", hadCategory, previousCategory);
        });
    }

    private void RestoreNamedResource(string name, bool existed, object? value)
    {
        if (existed && value != null)
        {
            _namedResources[name] = value;
            return;
        }
        _namedResources.TryRemove(name, out _);
    }

    private sealed class DelegateDisposable(Action dispose) : IDisposable
    {
        private Action? _dispose = dispose;
        public void Dispose() => Interlocked.Exchange(ref _dispose, null)?.Invoke();
    }

    /// <summary>
    /// Clones a complete query graph and applies the trusted policy once to
    /// every entity query before any provider can observe it.
    /// </summary>
    public SelectQuery ApplyRequestPolicy(SelectQuery query)
        => PrepareQueryRequest(new QueryRequest(query)).Query;

    /// <summary>Freeze root intent before customer Policy, including replacements.</summary>
    public QueryRequest PrepareQueryRequest(QueryRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        var policy = GetResource<IRequestPolicy>();
        var clone = CloneQueryTree(request.Query,
            new Dictionary<SelectQuery, SelectQuery>(ReferenceEqualityComparer.Instance));
        var authorized = policy == null ? clone : ApplyRequestPolicyTree(clone, policy,
            new Dictionary<SelectQuery, SelectQuery>(ReferenceEqualityComparer.Instance));
        authorized.Comment(request.Comment).Purpose(request.Purpose);
        return request.WithQuery(authorized);
    }

    private static SelectQuery ApplyRequestPolicyTree(SelectQuery query, IRequestPolicy policy,
        IDictionary<SelectQuery, SelectQuery> prepared)
    {
        if (prepared.TryGetValue(query, out var existing)) return existing;
        var authorized = policy.Apply(query)
            ?? throw new InvalidOperationException("Request policy returned a null query");
        authorized.RequestScope = query.RequestScope;
        authorized.PageCountOperation = query.PageCountOperation;
        if (query.RequestScope is { } owner) authorized.CommentText = owner.Comment;
        if (query.RequestScope is { } purposeOwner) authorized.Purpose(purposeOwner.Purpose);
        prepared[query] = authorized;
        prepared[authorized] = authorized;
        authorized.RelationLoads = authorized.RelationLoads
            .Select(load => load with { Query = load.Query == null ? null : ApplyRequestPolicyTree(load.Query, policy, prepared) }).ToList();
        authorized.RelationAggregates = authorized.RelationAggregates
            .Select(aggregate => aggregate with { Query = ApplyRequestPolicyTree(aggregate.Query, policy, prepared) }).ToList();
        authorized.ObjectGroupBys = authorized.ObjectGroupBys
            .Select(group => new ObjectGroupBy(group.PropertyName, group.StorageField,
                ApplyRequestPolicyTree(group.Query, policy, prepared))).ToList();
        authorized.ChildEnhancements = authorized.ChildEnhancements
            .Select(child => ApplyRequestPolicyTree(child, policy, prepared)).ToList();
        authorized.Facets = authorized.Facets
            .Select(facet => facet with { Query = ApplyRequestPolicyTree(facet.Query, policy, prepared) }).ToList();
        return authorized;
    }

    private static SelectQuery CloneQueryTree(SelectQuery source,
        IDictionary<SelectQuery, SelectQuery> clones)
    {
        if (clones.TryGetValue(source, out var existing)) return existing;
        var clone = source.CloneForExecution();
        clones[source] = clone;
        clone.RelationLoads = source.RelationLoads
            .Select(load => load with { Query = load.Query == null ? null : CloneQueryTree(load.Query, clones) }).ToList();
        clone.RelationAggregates = source.RelationAggregates
            .Select(aggregate => aggregate with { Query = CloneQueryTree(aggregate.Query, clones) }).ToList();
        clone.ObjectGroupBys = source.ObjectGroupBys
            .Select(group => new ObjectGroupBy(group.PropertyName, group.StorageField,
                CloneQueryTree(group.Query, clones))).ToList();
        clone.ChildEnhancements = source.ChildEnhancements
            .Select(child => CloneQueryTree(child, clones)).ToList();
        clone.Facets = source.Facets
            .Select(facet => facet with { Query = CloneQueryTree(facet.Query, clones) }).ToList();
        return clone;
    }

    public Task PublishAppAuditEventAsync(IReadOnlyDictionary<string, object?> safeEvent,
        CancellationToken cancellationToken = default) => PublishAppAuditEventAsync(
            safeEvent.TryGetValue("entityType", out var entity) ? entity?.ToString() ?? "unknown" : "unknown",
            safeEvent.TryGetValue("mutationKind", out var kind) ? kind?.ToString() ?? "unknown" : "unknown",
            safeEvent.TryGetValue("changedFieldCount", out var count) && count is IConvertible convertible
                ? convertible.ToInt32(System.Globalization.CultureInfo.InvariantCulture) : 0,
            safeEvent, cancellationToken);

    public Task PublishAppAuditEventAsync(string entityType, string mutationKind,
        int changedFieldCount, IReadOnlyDictionary<string, object?> safeEvent,
        CancellationToken cancellationToken = default) => OperationTelemetry.ObserveAsync(
            RuntimeOperation.Create("audit", $"{entityType}.audit",
                new Dictionary<string, object>
                {
                    ["teaql.entity.type"] = entityType,
                    ["teaql.mutation.kind"] = mutationKind,
                    ["teaql.audit.changed_field_count"] = changedFieldCount
                }),
            async () =>
            {
                if (GetResource<IAppAuditEventSink>() is { } sink)
                    await sink.RecordAsync(safeEvent, cancellationToken).ConfigureAwait(false);
                Logger.Write("INFO", "audit.event", "TeaQL audit event", new Dictionary<string, object?>
                {
                    ["category"] = "AUDIT", ["outcome"] = "success", ["audit"] = safeEvent
                });
                return true;
            });

    public async Task EnsureSchemaAsync()
    {
        if (_contextTransaction != null)
            throw new InvalidOperationException("Schema initialization requires the original UserContext");
        var provider = _schemaExecutorOverride ?? _dataServiceSchemaExecutor
            ?? GetResource<ISchemaExecutor>()
            ?? throw new InvalidOperationException("Missing resource of type ISchemaExecutor");
        var metadata = Metadata ?? throw new InvalidOperationException("Missing metadata");
        foreach (var entity in metadata.GetAllEntities())
            await provider.EnsureSchemaAsync(new SchemaRequest { EntityName = entity.Name });
        if (_generatedBootstrap != null)
            await _generatedBootstrap(this).ConfigureAwait(false);
    }

    private Func<UserContext, Task>? _generatedBootstrap;

    internal void InstallGeneratedBootstrap(Func<UserContext, Task>? callback) =>
        _generatedBootstrap = callback;

    public UserContext WithModule(RuntimeModule module)
    {
        module.ApplyTo(this);
        return this;
    }

    /// <summary>Installs a passive runtime manifest. Schema changes remain explicit.</summary>
    public UserContext Install(RuntimeModule module) => WithModule(module);

    internal void InstallCheckers(IReadOnlyDictionary<string, IEntityChecker> checkers)
    {
        foreach (var checker in checkers) _checkers[checker.Key] = checker.Value;
    }

    internal void InstallContextRootFields(IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> fields)
    {
        // Values have already been validated and frozen by RuntimeModule. Applying
        // another module replaces metadata; it cannot retain stale ownership rules.
        ContextRootFields = new System.Collections.ObjectModel.ReadOnlyDictionary<string, IReadOnlyDictionary<string, string>>(
            fields.ToDictionary(p => p.Key, p => p.Value, StringComparer.Ordinal));
    }

    internal void CheckAndFix(MutationRequest request)
    {
        if (_activeGraphSave != null) { CheckAndFixCore(request); return; }
        using var invocation = CheckerFixInvocation.Open(this);
        CheckAndFixCore(request);
    }

    private void CheckAndFixCore(MutationRequest request, bool invokeChecker = true)
    {
        var checkerMessages = _activeGraphSave?.CheckerConfiguration ?? CaptureCheckerMessages();
        MutationVersionAdmission.Validate(this, request);
        if (request is BatchMutationRequest batch)
        {
            foreach (var item in batch.Requests) CheckAndFixCore(item, invokeChecker);
            MutationVersionAdmission.Validate(this, request);
            return;
        }
        var entity = request switch
        {
            InsertMutationRequest insert => insert.Command.Entity,
            UpdateMutationRequest update => update.Command.Entity,
            DeleteMutationRequest delete => delete.Command.Entity,
            RecoverMutationRequest recover => recover.Command.Entity,
            _ => ""
        };
        CanonicalMutationFields.Validate(this, request);
        using var contextFix = ContextFix.Open(this, request);
        var beforeFix = invokeChecker ? MutationFixLedger.Capture(request) : null;
        var contextRoots = ContextRootAdmission.Capture(this, request);
        contextRoots?.Validate();
        if (invokeChecker) contextRoots?.ApplyCreateDefaults();
        var descriptor = Metadata?.GetEntity(entity);
        var deferredReferences = IntegralScalarAdmission.CaptureDeferred(descriptor, request,
            ReferenceEquals(request.GraphOwner, _activeGraphSave) && _activeGraphSave?.IsPreparing == true);
        var diagnosticSecrets = CheckerPrivacy.RequestSecrets(this, request).ToList();
        List<CheckResult> violations;
        try
        {
            violations = invokeChecker && _checkers.TryGetValue(entity, out var checker)
                ? checker.CheckAndFix(this, request, _graphFixTime ?? CheckerFixInvocation.Current(this)?.Now ?? BusinessTime).ToList()
                : new List<CheckResult>();
        }
        catch (CheckException error) { violations = error.Violations.ToList(); }
        MutationVersionAdmission.Validate(this, request);
        CanonicalMutationFields.Validate(this, request);
        contextRoots?.Validate(final: true);
        // Runtime admission is independent of generated/custom checker presence.
        // Inspect final values after Fix, allowing a custom checker to repair them.
        var values = request switch
        {
            InsertMutationRequest insert => insert.Command.Values,
            UpdateMutationRequest update => update.Command.Values,
            _ => null
        };
        if (values != null)
            foreach (var (field, value) in values)
                if (value is Value.F64Value number && !double.IsFinite(number.Value))
                    violations.Add(new CheckResult { RuleId = "invalid_type", EntityType = entity,
                        Location = ObjectLocation.Property(field),
                        Message = "Expected a finite Float/Double value" });
        violations.AddRange(IntegralScalarAdmission.Check(descriptor, request, deferredReferences));
        for (var index = 0; index < violations.Count; index++)
        {
            violations[index] = violations[index].ForDeclaringEntity(entity);
            CheckerMessages.Bind(violations[index], checkerMessages.Model, entity);
            // Generated Checkers can intentionally omit inputValue. Retain the
            // actual measured length, not the rejected string, in that case.
            if (violations[index].InputValue == null && CheckerMessages.Rule(violations[index].RuleId) is "checker.minLength" or "checker.maxLength"
                && violations[index].Location.Segments is [ObjectLocationSegment.Property field]
                && values != null && values.TryGetValue(field.Name, out var value) && value.Raw is string text)
                violations[index].ObservedLength = text.Length;
        }
        diagnosticSecrets.AddRange(CheckerPrivacy.RequestSecrets(this, request));
        CheckerPrivacy.Translate(violations, checkerMessages.Legacy, checkerMessages.Locale, this, diagnosticSecrets, entity, checkerMessages);
        if (violations.Count != 0) throw new CheckException(violations);
        contextFix.NormalizeFinalIntent();
        MutationFixLedger.WriteBack(request, beforeFix);
        contextFix.Complete();
    }

    /// <summary>Generated graph infrastructure validates/fixes every node before its first provider mutation.</summary>
    internal void PreflightMutation(MutationRequest request)
    {
        CheckAndFix(request);
        _mutationPolicy.RecordPreflight(request);
    }

    // A generated input has already run the customer's Checker/Fix exactly once.
    // Revalidate framework-owned identity/reference/scalar admission after ID
    // binding, without repeating business corrections or clock provenance.
    internal void PreflightPreparedMutation(MutationRequest request)
    {
        if (_activeGraphSave == null || !ReferenceEquals(request.GraphOwner, _activeGraphSave))
            throw new InvalidOperationException("GRAPH_CAPABILITY_OWNER_MISMATCH");
        CheckAndFixCore(request, invokeChecker: false);
        _mutationPolicy.RecordPreflight(request);
    }

    internal void DeclareGraphMutationRoot(string entityType) => _mutationPolicy.DeclareGraphRoot(entityType);

    internal IDisposable EnterMutationPolicyExecution(MutationRequest request) =>
        _mutationPolicy.EnterMutation(this, request);

    public UserContext RegisterEntityInitializer(string entityName, Action<UserContext, object> initializer)
    {
        if (string.IsNullOrWhiteSpace(entityName)) throw new ArgumentException("Entity name is required", nameof(entityName));
        ArgumentNullException.ThrowIfNull(initializer);
        var initializers = _entityInitializers.GetOrAdd(entityName, _ => new List<Action<UserContext, object>>());
        lock (initializers) initializers.Add(initializer);
        return this;
    }

    /// <summary>Applies trusted local defaults while preserving the concrete generated type.</summary>
    public T InitializeEntity<T>(string entityName, T entity) where T : class
        => InitializeEntity(entityName, entity, null);

    /// <summary>Run generated postconditions after all initializers, before registration.</summary>
    public T InitializeEntity<T>(string entityName, T entity, Action<T>? finalAdmission) where T : class
    {
        if (string.IsNullOrWhiteSpace(entityName)) throw new ArgumentException("Entity name is required", nameof(entityName));
        ArgumentNullException.ThrowIfNull(entity);
        ApplyEntityInitializers("*", entity);
        ApplyEntityInitializers(entityName, entity);
        finalAdmission?.Invoke(entity);
        _managedEntities.Add(entity);
        return entity;
    }

    public IReadOnlyCollection<object> ManagedEntities => _managedEntities.ToArray();

    private void ApplyEntityInitializers(string entityName, object entity)
    {
        if (!_entityInitializers.TryGetValue(entityName, out var initializers)) return;
        Action<UserContext, object>[] snapshot;
        lock (initializers) snapshot = initializers.ToArray();
        foreach (var initializer in snapshot) initializer(this, entity);
    }

    public EntityDescriptor? GetEntity(string name)
    {
        return Metadata?.GetEntity(name);
    }

    public EntityDescriptor RequireEntity(string name)
    {
        return GetEntity(name) ?? throw new InvalidOperationException($"Missing entity: {name}");
    }

    public void InsertResource<T>(T resource) where T : class
    {
        if (_contextTransaction != null && (typeof(T) == typeof(IDataService) || typeof(T) == typeof(ITransactionExecutor)))
            throw new InvalidOperationException("Cannot replace the data service of a transaction UserContext");
        _typedResources[typeof(T)] = resource;
    }

    public T? GetResource<T>() where T : class
    {
        if (_contextTransaction is { } scope)
        {
            if (typeof(T) == typeof(IDataService)) scope.RequireAccess();
            if (typeof(T) == typeof(ITransactionExecutor))
                throw new InvalidOperationException("The outer transaction owns the provider");
        }
        if (_typedResources.TryGetValue(typeof(T), out var resource))
        {
            return (T)resource;
        }
        
        return ServiceProvider?.GetService<T>();
    }

    public T RequireResource<T>() where T : class
    {
        return GetResource<T>() ?? throw new InvalidOperationException($"Missing resource of type {typeof(T).Name}");
    }

    public void InsertNamedResource<T>(string name, T resource) where T : class
    {
        _namedResources[name] = resource;
    }

    public T? GetNamedResource<T>(string name) where T : class
    {
        return _namedResources.TryGetValue(name, out var resource) ? (T)resource : null;
    }

    public T RequireNamedResource<T>(string name) where T : class
    {
        return GetNamedResource<T>(name) ?? throw new InvalidOperationException($"Missing named resource: {name}");
    }

    public void PutLocal(string key, Value value)
    {
        _locals[key] = value;
    }

    public Value? GetLocal(string key)
    {
        return _locals.TryGetValue(key, out var value) ? value : null;
    }

    public Value? RemoveLocal(string key)
    {
        return _locals.TryRemove(key, out var value) ? value : null;
    }

    // ==========================================
    // Context Attribute
    // ==========================================
    public void PutAttribute(string key, object value) { }
    public T? GetAttribute<T>(string key) { return default; }
    public object? GetAttribute(string key) { return null; }

    // ==========================================
    // Local Cache
    // ==========================================
    public void PutToLocalCache(string key, object value, int? timeToLiveInSeconds = null)
    {
        var scope = OperationTelemetry.StartSafely(RuntimeOperation.Create("cache", "local.put",
            new Dictionary<string, object> { ["teaql.cache.operation"] = "put" }));
        try
        {
        ArgumentNullException.ThrowIfNull(key);
        ArgumentNullException.ThrowIfNull(value);
        var expiresAt = timeToLiveInSeconds > 0
            ? DateTimeOffset.UtcNow.AddSeconds(timeToLiveInSeconds.Value)
            : (DateTimeOffset?)null;
        LocalCache[key] = new LocalCacheEntry(value, expiresAt);
            scope.Success(new Dictionary<string, object> { ["teaql.cache.result"] = "stored" });
        }
        catch (Exception error) { scope.Failure(error); throw; }
    }
    public T? GetFromLocalCache<T>(string key)
    {
        var scope = OperationTelemetry.StartSafely(RuntimeOperation.Create("cache", "local.get",
            new Dictionary<string, object> { ["teaql.cache.operation"] = "get" }));
        if (!LocalCache.TryGetValue(key, out var entry))
        {
            scope.Success(new Dictionary<string, object> { ["teaql.cache.result"] = "miss" });
            return default;
        }
        if (entry.ExpiresAt is not null && DateTimeOffset.UtcNow >= entry.ExpiresAt)
        {
            LocalCache.TryRemove(new KeyValuePair<string, LocalCacheEntry>(key, entry));
            scope.Success(new Dictionary<string, object> { ["teaql.cache.result"] = "miss" });
            return default;
        }
        var result = entry.Value is T value ? value : default;
        scope.Success(new Dictionary<string, object>
            { ["teaql.cache.result"] = result is null ? "miss" : "hit" });
        return result;
    }
    public void RemoveFromLocalCache(string key)
    {
        var scope = OperationTelemetry.StartSafely(RuntimeOperation.Create("cache", "local.remove",
            new Dictionary<string, object> { ["teaql.cache.operation"] = "remove" }));
        try
        {
            LocalCache.TryRemove(key, out _);
            scope.Success(new Dictionary<string, object> { ["teaql.cache.result"] = "removed" });
        }
        catch (Exception error) { scope.Failure(error); throw; }
    }

    // ==========================================
    // Remote Cache
    // ==========================================
    public void PutToRemoteCache(string key, object value, int? timeToLiveInSeconds = null)
    {
        var scope = OperationTelemetry.StartSafely(RuntimeOperation.Create("cache", "remote.put",
            new Dictionary<string, object> { ["teaql.cache.operation"] = "put" }));
        try
        {
            GetResource<IRemoteCacheProvider>()?.Put(key, value, timeToLiveInSeconds);
            scope.Success(new Dictionary<string, object> { ["teaql.cache.result"] = "stored" });
        }
        catch (Exception error) { scope.Failure(error); throw; }
    }
    public T? GetFromRemoteCache<T>(string key)
    {
        var scope = OperationTelemetry.StartSafely(RuntimeOperation.Create("cache", "remote.get",
            new Dictionary<string, object> { ["teaql.cache.operation"] = "get" }));
        try
        {
            var provider = GetResource<IRemoteCacheProvider>();
            var result = provider != null ? provider.Get<T>(key) : default;
            scope.Success(new Dictionary<string, object>
                { ["teaql.cache.result"] = result is null ? "miss" : "hit" });
            return result;
        }
        catch (Exception error) { scope.Failure(error); throw; }
    }
    public void RemoveFromRemoteCache(string key)
    {
        var scope = OperationTelemetry.StartSafely(RuntimeOperation.Create("cache", "remote.remove",
            new Dictionary<string, object> { ["teaql.cache.operation"] = "remove" }));
        try
        {
            GetResource<IRemoteCacheProvider>()?.Remove(key);
            scope.Success(new Dictionary<string, object> { ["teaql.cache.result"] = "removed" });
        }
        catch (Exception error) { scope.Failure(error); throw; }
    }

    // ==========================================
    // Local Lock
    // ==========================================
    public bool TryLocalLock(string key, long timeoutMillis, long expireMillis)
    {
        var deadline = DateTimeOffset.UtcNow.AddMilliseconds(Math.Max(timeoutMillis, 0));
        lock (LocalLockGate)
        {
            while (true)
            {
                var now = DateTimeOffset.UtcNow;
                if (!LocalLocks.TryGetValue(key, out var current)
                    || current.ExpiresAt is not null && now >= current.ExpiresAt
                    || ReferenceEquals(current.Owner, this))
                {
                    var expiresAt = expireMillis > 0 ? now.AddMilliseconds(expireMillis) : (DateTimeOffset?)null;
                    LocalLocks[key] = new LocalLockEntry(this, expiresAt);
                    return true;
                }
                var remaining = deadline - now;
                if (timeoutMillis <= 0 || remaining <= TimeSpan.Zero) return false;
                var leaseRemaining = current.ExpiresAt is null ? remaining : current.ExpiresAt.Value - now;
                Monitor.Wait(LocalLockGate, leaseRemaining < remaining ? leaseRemaining : remaining);
            }
        }
    }
    public void UnlockLocal(string key)
    {
        lock (LocalLockGate)
        {
            if (LocalLocks.TryGetValue(key, out var current) && ReferenceEquals(current.Owner, this))
            {
                LocalLocks.Remove(key);
                Monitor.PulseAll(LocalLockGate);
            }
        }
    }

    // ==========================================
    // Remote Lock
    // ==========================================
    public bool TryRemoteLock(string key, long timeoutMillis, long expireMillis)
    {
        var provider = GetResource<IRemoteLockProvider>();
        return provider != null ? provider.TryLock(key, timeoutMillis, expireMillis) : true;
    }
    public void UnlockRemote(string key)
    {
        GetResource<IRemoteLockProvider>()?.Unlock(key);
    }
}
