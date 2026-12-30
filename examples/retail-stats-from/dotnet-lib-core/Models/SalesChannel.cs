using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Threading;
using TeaQL.Core;

namespace Generated.Models
{

    public class SalesChannel : global::TeaQL.Runtime.IEntityJsonDocument
    {
        internal static class __TeaqlFields
        {
            internal const string RETAIL_GROUP_PROPERTY_MEMBER = "RetailGroup";
            internal const string RETAIL_GROUP_PROPERTY_QUERY = "retail_group";
            internal const string RETAIL_GROUP_PROPERTY_STORAGE = "retail_group";
            internal const string RETAIL_GROUP_PROPERTY_MODEL = "retail_group";
            internal const string ID_PROPERTY_MEMBER = "Id";
            internal const string ID_PROPERTY_QUERY = "id";
            internal const string ID_PROPERTY_STORAGE = "id";
            internal const string ID_PROPERTY_MODEL = "id";
            internal const string NAME_PROPERTY_MEMBER = "Name";
            internal const string NAME_PROPERTY_QUERY = "name";
            internal const string NAME_PROPERTY_STORAGE = "name";
            internal const string NAME_PROPERTY_MODEL = "name";
            internal const string CODE_PROPERTY_MEMBER = "Code";
            internal const string CODE_PROPERTY_QUERY = "code";
            internal const string CODE_PROPERTY_STORAGE = "code";
            internal const string CODE_PROPERTY_MODEL = "code";
            internal const string COLOR_PROPERTY_MEMBER = "Color";
            internal const string COLOR_PROPERTY_QUERY = "color";
            internal const string COLOR_PROPERTY_STORAGE = "color";
            internal const string COLOR_PROPERTY_MODEL = "color";
            internal const string DISPLAY_ORDER_PROPERTY_MEMBER = "DisplayOrder";
            internal const string DISPLAY_ORDER_PROPERTY_QUERY = "display_order";
            internal const string DISPLAY_ORDER_PROPERTY_STORAGE = "display_order";
            internal const string DISPLAY_ORDER_PROPERTY_MODEL = "display_order";
            internal const string PROGRESS_PROPERTY_MEMBER = "Progress";
            internal const string PROGRESS_PROPERTY_QUERY = "progress";
            internal const string PROGRESS_PROPERTY_STORAGE = "progress";
            internal const string PROGRESS_PROPERTY_MODEL = "progress";
            internal const string VERSION_PROPERTY_MEMBER = "Version";
            internal const string VERSION_PROPERTY_QUERY = "version";
            internal const string VERSION_PROPERTY_STORAGE = "version";
            internal const string VERSION_PROPERTY_MODEL = "version";
        }

        internal static global::TeaQL.Runtime.EntityJsonSchema _teaqlJsonSchema { get; } = new global::TeaQL.Runtime.EntityJsonSchema("SalesChannel", new global::TeaQL.Runtime.EntityJsonField[] {
            new global::TeaQL.Runtime.EntityJsonField(SalesChannel.__TeaqlFields.RETAIL_GROUP_PROPERTY_MODEL, global::TeaQL.Runtime.EntityJsonKind.Reference, SalesChannel.__TeaqlFields.RETAIL_GROUP_PROPERTY_STORAGE, () => global::Generated.Models.RetailGroup._teaqlJsonSchema),
            new global::TeaQL.Runtime.EntityJsonField(SalesChannel.__TeaqlFields.ID_PROPERTY_MODEL, global::TeaQL.Runtime.EntityJsonKind.Id, SalesChannel.__TeaqlFields.ID_PROPERTY_STORAGE),
            new global::TeaQL.Runtime.EntityJsonField(SalesChannel.__TeaqlFields.NAME_PROPERTY_MODEL, global::TeaQL.Runtime.EntityJsonKind.Text, SalesChannel.__TeaqlFields.NAME_PROPERTY_STORAGE),
            new global::TeaQL.Runtime.EntityJsonField(SalesChannel.__TeaqlFields.CODE_PROPERTY_MODEL, global::TeaQL.Runtime.EntityJsonKind.Text, SalesChannel.__TeaqlFields.CODE_PROPERTY_STORAGE),
            new global::TeaQL.Runtime.EntityJsonField(SalesChannel.__TeaqlFields.COLOR_PROPERTY_MODEL, global::TeaQL.Runtime.EntityJsonKind.Text, SalesChannel.__TeaqlFields.COLOR_PROPERTY_STORAGE),
            new global::TeaQL.Runtime.EntityJsonField(SalesChannel.__TeaqlFields.DISPLAY_ORDER_PROPERTY_MODEL, global::TeaQL.Runtime.EntityJsonKind.Decimal, SalesChannel.__TeaqlFields.DISPLAY_ORDER_PROPERTY_STORAGE),
            new global::TeaQL.Runtime.EntityJsonField(SalesChannel.__TeaqlFields.PROGRESS_PROPERTY_MODEL, global::TeaQL.Runtime.EntityJsonKind.Decimal, SalesChannel.__TeaqlFields.PROGRESS_PROPERTY_STORAGE),
            new global::TeaQL.Runtime.EntityJsonField(SalesChannel.__TeaqlFields.VERSION_PROPERTY_MODEL, global::TeaQL.Runtime.EntityJsonKind.Version, SalesChannel.__TeaqlFields.VERSION_PROPERTY_STORAGE),
            new global::TeaQL.Runtime.EntityJsonField("sales_order_list", global::TeaQL.Runtime.EntityJsonKind.Many, "SalesOrderList", () => global::Generated.Models.SalesOrder._teaqlJsonSchema)}, global::TeaQL.Runtime.JsonFieldNamingProfiles.Parse("camelCase"));

        global::TeaQL.Runtime.EntityJsonSchema global::TeaQL.Runtime.IEntityJsonDocument.EntityJsonSchema => _teaqlJsonSchema;
        DynamicPropertySnapshot global::TeaQL.Runtime.IEntityJsonDocument.QueryProperties => DynamicProperties;

        internal bool TeaqlHasPending() => _entityRoot.HasPending(TeaqlEntityKey());

        public string ToJson(global::TeaQL.Runtime.JsonFieldNamingProfile? profile = null) => _teaqlJsonSchema.Serialize(this, profile);

        public static SalesChannel FromJson(string payload, global::TeaQL.Runtime.JsonFieldNamingProfile? profile = null) =>
            FromRecord(_teaqlJsonSchema.Parse(payload, profile));

        IEnumerable<KeyValuePair<string, object?>> global::TeaQL.Runtime.IEntityJsonDocument.LoadedJsonFields()
        {
            if (IsLoaded(SalesChannel.__TeaqlFields.RETAIL_GROUP_PROPERTY_MEMBER))
            {
                object? jsonRetailGroup = IsLoaded("RetailGroupEntity") && RetailGroupEntity != null && RetailGroupEntity.Id == RetailGroup
                    ? RetailGroupEntity : RetailGroup;
                yield return new KeyValuePair<string, object?>(SalesChannel.__TeaqlFields.RETAIL_GROUP_PROPERTY_STORAGE, jsonRetailGroup);
            }
            if (IsLoaded(SalesChannel.__TeaqlFields.ID_PROPERTY_MEMBER))
            {
                yield return new KeyValuePair<string, object?>(SalesChannel.__TeaqlFields.ID_PROPERTY_STORAGE, Id);
            }
            if (IsLoaded(SalesChannel.__TeaqlFields.NAME_PROPERTY_MEMBER))
            {
                yield return new KeyValuePair<string, object?>(SalesChannel.__TeaqlFields.NAME_PROPERTY_STORAGE, Name);
            }
            if (IsLoaded(SalesChannel.__TeaqlFields.CODE_PROPERTY_MEMBER))
            {
                yield return new KeyValuePair<string, object?>(SalesChannel.__TeaqlFields.CODE_PROPERTY_STORAGE, Code);
            }
            if (IsLoaded(SalesChannel.__TeaqlFields.COLOR_PROPERTY_MEMBER))
            {
                yield return new KeyValuePair<string, object?>(SalesChannel.__TeaqlFields.COLOR_PROPERTY_STORAGE, Color);
            }
            if (IsLoaded(SalesChannel.__TeaqlFields.DISPLAY_ORDER_PROPERTY_MEMBER))
            {
                yield return new KeyValuePair<string, object?>(SalesChannel.__TeaqlFields.DISPLAY_ORDER_PROPERTY_STORAGE, DisplayOrder);
            }
            if (IsLoaded(SalesChannel.__TeaqlFields.PROGRESS_PROPERTY_MEMBER))
            {
                yield return new KeyValuePair<string, object?>(SalesChannel.__TeaqlFields.PROGRESS_PROPERTY_STORAGE, Progress);
            }
            if (IsLoaded(SalesChannel.__TeaqlFields.VERSION_PROPERTY_MEMBER))
            {
                yield return new KeyValuePair<string, object?>(SalesChannel.__TeaqlFields.VERSION_PROPERTY_STORAGE, Version);
            }
            if (SalesOrderList.IsLoaded || SalesOrderList.Any(child => child.TeaqlHasPending()))
                yield return new KeyValuePair<string, object?>("SalesOrderList", SalesOrderList);
        }

        public DynamicPropertySnapshot DynamicProperties { get; private set; } = DynamicPropertySnapshot.Empty;
        private static long _teaqlTemporaryId;
        private EntityRoot _entityRoot = new EntityRoot();
        private LoadedScalarSnapshot _loadedSnapshot = new LoadedScalarSnapshot(new Record());
        private EntityCreationState _creationState;
        private long _ledgerId = -Interlocked.Increment(ref _teaqlTemporaryId);
        private bool _teaqlForceCreate;
        private EntityKey TeaqlEntityKey() => new EntityKey("SalesChannel", Id ?? _ledgerId);
        internal EntityRoot TeaqlMutationLedger => _entityRoot;
        internal bool TeaqlCreationIntent => _teaqlForceCreate || _entityRoot.IsNew(TeaqlEntityKey());
        internal bool TeaqlHasPendingGraph(HashSet<object> visited)
        {
            if (!visited.Add(this)) return false;
            if (TeaqlCreationIntent || _markedForDeletion || _entityRoot.HasPending(TeaqlEntityKey())) return true;
            foreach (var child in SalesOrderList)
                if (child.TeaqlHasPendingGraph(visited)) return true;
            return false;
        }
        internal bool TeaqlIsCancelledNew()
        {
            if (!_markedForDeletion || !TeaqlCreationIntent) return false;
            var key = TeaqlEntityKey();
            EntityCreation.RequireMutation(_creationState, Id, true, true, _loadedSnapshot);
            if (!_entityRoot.IsNew(key) || !_entityRoot.IsDeleted(key)
                || !_loadedSnapshot.CopyValues().TryGetValue("id", out var reservedId) || reservedId.TryI64() != Id)
                throw new EntityCreationException();
            var visited = new HashSet<object>(ReferenceEqualityComparer.Instance) { this };
            foreach (var child in SalesOrderList)
                if (child.TeaqlHasPendingGraph(visited))
                    throw new CheckException(new[] { new CheckResult { RuleId = "invalid_deletion_state", EntityType = "SalesChannel", Location = ObjectLocation.Property("id"), Message = "Cancelled new entity has pending descendants; explicit resolution is required" } });
            return true;
        }
        internal void AttachRoot(EntityRoot root, bool hydration = false)
        {
            if (!hydration && TeaqlIsCancelledNew()) return;
            var key = TeaqlEntityKey();
            if (!ReferenceEquals(root, _entityRoot) && (hydration || _entityRoot.HasPending(key)))
            {
                root.MergeEntityFrom(_entityRoot, key);
                _entityRoot = root;
            }
            foreach (var child in SalesOrderList) child.AttachRoot(root, hydration);
        }
        private static Value TeaqlValue(object? value) => value switch {
            null => new Value.NullValue(), string v => new Value.TextValue(v), bool v => new Value.BoolValue(v),
            double v => new Value.F64Value(v), decimal v => new Value.DecimalValue(v), DateTime v => new Value.TimestampValue(new DateTimeOffset(v).ToUnixTimeMilliseconds()), TimeSpan v => new Value.TimeValue(v),
            int v => new Value.I64Value(v), long v => new Value.I64Value(v), _ => throw new ArgumentException($"Unsupported TeaQL value type: {value.GetType().FullName}")
        };
        private static DateTime TeaqlDateTime(Value value) => value switch {
            Value.TimestampValue v => DateTimeOffset.FromUnixTimeMilliseconds(v.Milliseconds).UtcDateTime,
            Value.I64Value v => DateTimeOffset.FromUnixTimeMilliseconds(v.Value).UtcDateTime,
            Value.U64Value v => DateTimeOffset.FromUnixTimeMilliseconds(checked((long)v.Value)).UtcDateTime,
            Value.DateTimeValue v => v.Value,
            Value.DateValue v => v.Value,
            _ => Convert.ToDateTime(value.Raw)
        };
        private SalesChannel() { _creationState = EntityCreationState.Hydrated; }
        internal static SalesChannel TeaqlNewWithReservedId(long value)
        {
            EntityCreation.RequireReserved(EntityCreationState.Reserved, value);
            var entity = new SalesChannel();
            entity._creationState = EntityCreationState.Reserved;
            entity.TeaqlInitializeNewId(value);
            return entity;
        }
        internal void TeaqlValidateReservedIdentity(long expected)
        {
            EntityCreation.RequireReserved(_creationState, Id);
            if (Id != expected || !_entityRoot.IsNew(TeaqlEntityKey())) throw new EntityCreationException();
        }
                public long? RetailGroup { get; set; }
                public long? Id { get; set; }
                public string? Name { get; set; }
                public string? Code { get; set; }
                public string? Color { get; set; }
                public decimal? DisplayOrder { get; set; }
                public decimal? Progress { get; set; }
                public long? Version { get; set; }
                public RetailGroup? RetailGroupEntity { get; set; }
                public SmartList<SalesOrder> SalesOrderList { get; } = SmartList<SalesOrder>.Empty();

        private string? _comment;
        private bool _markedForDeletion;
        private bool _fullyLoaded = true;
        private HashSet<string> _loadedFields = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        public bool IsLoaded(string field)
        {
            return _fullyLoaded || _loadedFields.Contains(field);
        }

        internal void TeaqlInitializeGeneratedBootstrapId(long value)
            => TeaqlInitializeNewId(value);

        internal void TeaqlInitializeNewId(long value)
        {
            EntityCreation.RequireReserved(_creationState, value);
            if (value <= 0) throw new ArgumentOutOfRangeException(nameof(value), "A positive identity is required");
            var oldKey = TeaqlEntityKey();
            Id = value;
            MarkLoaded("Id");
            _entityRoot.Rekey(oldKey, TeaqlEntityKey());
            _entityRoot.Set(TeaqlEntityKey(), "id", new Value.I64Value(value));
            _entityRoot.MarkAsNew(TeaqlEntityKey());
            _teaqlForceCreate = true;
            _loadedSnapshot = TeaqlScalarSnapshot(LoadedScalarSnapshotOrigin.CreationBaseline);
        }

        // Fixed model seeds do not consume an unrelated allocator value.
        internal static SalesChannel TeaqlNewWithFixedId(long value)
        {
            return TeaqlNewWithReservedId(value);
        }

        public SalesChannel MarkLoaded(params string[] fields)
        {
            foreach (var field in fields) _loadedFields.Add(field);
            return this;
        }

        public SalesChannel MarkLoadedOnly(params string[] fields)
        {
            _fullyLoaded = false;
            _loadedFields = new HashSet<string>(fields, StringComparer.OrdinalIgnoreCase);
            return this;
        }

        public SalesChannel AuditAs(string comment)
        {
            _comment = new MutationIntent(comment).Comment;
            return this;
        }

        public SalesChannel MarkForDeletion()
        {
            _markedForDeletion = true;
            _entityRoot.MarkAsDeleted(TeaqlEntityKey());
            return this;
        }

        public static SalesChannel Refer(long id)
        {
            var entity = new SalesChannel();
            entity._entityRoot.ClearEntity(entity.TeaqlEntityKey());
            entity.Id = id;
            return entity.MarkLoadedOnly("Id");
        }

        public static SalesChannel FromRecord(Record record)
        {
            var entity = new SalesChannel().MarkLoadedOnly();
            entity._entityRoot.ClearEntity(entity.TeaqlEntityKey());
                    if (record.TryGetValue(SalesChannel.__TeaqlFields.RETAIL_GROUP_PROPERTY_MEMBER, out var retailGroupValue)
                        || record.TryGetValue(SalesChannel.__TeaqlFields.RETAIL_GROUP_PROPERTY_STORAGE, out retailGroupValue))
                    {
                        entity.MarkLoaded(SalesChannel.__TeaqlFields.RETAIL_GROUP_PROPERTY_MEMBER);
                        if (retailGroupValue.Raw is Record retailGroupRow)
                        {
                            entity.RetailGroupEntity = global::Generated.Models.RetailGroup.FromRecord(retailGroupRow);
                            entity.RetailGroup = entity.RetailGroupEntity.Id;
                            entity.MarkLoaded("RetailGroupEntity");
                        }
                        else if (retailGroupValue.Raw is IEnumerable<Record> retailGroupRows)
                        {
                            foreach (var row in retailGroupRows)
                            {
                                entity.RetailGroupEntity = global::Generated.Models.RetailGroup.FromRecord(row);
                                entity.RetailGroup = entity.RetailGroupEntity.Id;
                                entity.MarkLoaded("RetailGroupEntity");
                                break;
                            }
                        }
                        else if (retailGroupValue.Raw == null)
                            entity.MarkLoaded("RetailGroupEntity");
                        else if (retailGroupValue.Raw != null)
                            entity.RetailGroup = Convert.ToInt64(retailGroupValue.Raw);
                    }
                    if (record.TryGetValue(SalesChannel.__TeaqlFields.ID_PROPERTY_STORAGE, out var idValue))
                    {
                        entity.MarkLoaded(SalesChannel.__TeaqlFields.ID_PROPERTY_MEMBER);
                        if (idValue.Raw != null)
                            entity.Id = Convert.ToInt64(idValue.Raw);
                    }
                    if (record.TryGetValue(SalesChannel.__TeaqlFields.NAME_PROPERTY_STORAGE, out var nameValue))
                    {
                        entity.MarkLoaded(SalesChannel.__TeaqlFields.NAME_PROPERTY_MEMBER);
                        if (nameValue.Raw != null)
                            entity.Name = Convert.ToString(nameValue.Raw);
                    }
                    if (record.TryGetValue(SalesChannel.__TeaqlFields.CODE_PROPERTY_STORAGE, out var codeValue))
                    {
                        entity.MarkLoaded(SalesChannel.__TeaqlFields.CODE_PROPERTY_MEMBER);
                        if (codeValue.Raw != null)
                            entity.Code = Convert.ToString(codeValue.Raw);
                    }
                    if (record.TryGetValue(SalesChannel.__TeaqlFields.COLOR_PROPERTY_STORAGE, out var colorValue))
                    {
                        entity.MarkLoaded(SalesChannel.__TeaqlFields.COLOR_PROPERTY_MEMBER);
                        if (colorValue.Raw != null)
                            entity.Color = Convert.ToString(colorValue.Raw);
                    }
                    if (record.TryGetValue(SalesChannel.__TeaqlFields.DISPLAY_ORDER_PROPERTY_STORAGE, out var displayOrderValue))
                    {
                        entity.MarkLoaded(SalesChannel.__TeaqlFields.DISPLAY_ORDER_PROPERTY_MEMBER);
                        if (displayOrderValue.Raw != null)
                            entity.DisplayOrder = Convert.ToDecimal(displayOrderValue.Raw);
                    }
                    if (record.TryGetValue(SalesChannel.__TeaqlFields.PROGRESS_PROPERTY_STORAGE, out var progressValue))
                    {
                        entity.MarkLoaded(SalesChannel.__TeaqlFields.PROGRESS_PROPERTY_MEMBER);
                        if (progressValue.Raw != null)
                            entity.Progress = Convert.ToDecimal(progressValue.Raw);
                    }
                    if (record.TryGetValue(SalesChannel.__TeaqlFields.VERSION_PROPERTY_STORAGE, out var versionValue))
                    {
                        entity.MarkLoaded(SalesChannel.__TeaqlFields.VERSION_PROPERTY_MEMBER);
                        if (versionValue.Raw != null)
                            entity.Version = Convert.ToInt64(versionValue.Raw);
                    }
                        if (record.TryGetValue("SalesOrderList", out var salesOrderListValue))
                        {
                            entity.MarkLoaded("SalesOrderList");
                            entity.SalesOrderList.IsLoaded = true;
                            if (salesOrderListValue is Value.ListValue rows)
                            {
                                if (rows.Values is SmartList<Value> carrier)
                                    entity.SalesOrderList.Facets = carrier.Facets;
                                foreach (var row in rows.Values.OfType<Value.ObjectValue>())
                                    entity.SalesOrderList.Add(global::Generated.Models.SalesOrder.FromRecord(row.Value));
                            }
                        }
            entity.DynamicProperties = DynamicPropertySnapshot.Capture(record, new[] {
                SalesChannel.__TeaqlFields.RETAIL_GROUP_PROPERTY_QUERY, SalesChannel.__TeaqlFields.ID_PROPERTY_QUERY, SalesChannel.__TeaqlFields.NAME_PROPERTY_QUERY, SalesChannel.__TeaqlFields.CODE_PROPERTY_QUERY, SalesChannel.__TeaqlFields.COLOR_PROPERTY_QUERY, SalesChannel.__TeaqlFields.DISPLAY_ORDER_PROPERTY_QUERY, SalesChannel.__TeaqlFields.PROGRESS_PROPERTY_QUERY, SalesChannel.__TeaqlFields.VERSION_PROPERTY_QUERY,
                SalesChannel.__TeaqlFields.RETAIL_GROUP_PROPERTY_MEMBER, SalesChannel.__TeaqlFields.ID_PROPERTY_MEMBER, SalesChannel.__TeaqlFields.NAME_PROPERTY_MEMBER, SalesChannel.__TeaqlFields.CODE_PROPERTY_MEMBER, SalesChannel.__TeaqlFields.COLOR_PROPERTY_MEMBER, SalesChannel.__TeaqlFields.DISPLAY_ORDER_PROPERTY_MEMBER, SalesChannel.__TeaqlFields.PROGRESS_PROPERTY_MEMBER, SalesChannel.__TeaqlFields.VERSION_PROPERTY_MEMBER,
                "SalesOrderList"
            });
            entity._ledgerId = entity.Id ?? entity._ledgerId;
            entity._entityRoot.MarkAsPersisted(entity.TeaqlEntityKey());
            if (entity.Version.HasValue) entity._entityRoot.SetOriginalVersion(entity.TeaqlEntityKey(), entity.Version.Value);
            entity._loadedSnapshot = entity.TeaqlScalarSnapshot();
            return entity;
        }

        internal static SalesChannel FromRecord(Record record, EntityRoot root)
        {
            var entity = FromRecord(record);
            entity.AttachRoot(root, hydration: true);
            return entity;
        }

        public async global::System.Threading.Tasks.Task<SalesChannel> SaveAsync(UserContext context)
        {
            return await context.ExecuteGraphSaveAsync(_comment!, async graph =>
            {
                if (TeaqlIsCancelledNew()) throw new InvalidOperationException("Cannot save a cancelled new root");
                TeaqlValidateCreationGraph(new HashSet<object>(ReferenceEqualityComparer.Instance));
                graph.DeclareRootEntity("SalesChannel");
                if (!Id.HasValue || _teaqlForceCreate)
                {
                }
                TeaqlPrepareInputGraph(context, graph);
                graph.SealPreparedGraph();
                await global::System.Threading.Tasks.Task.CompletedTask;
            }, async graph =>
            {
                await TeaqlReserveGraphIdentitiesAsync(graph);
                TeaqlPreflightGraph(context, graph);
                return await TeaqlSaveWithinGraphAsync(context, graph);
            });
        }

        internal void TeaqlValidateCreationGraph(HashSet<object> visited, bool relationWillChange = false)
        {
            if (!visited.Add(this)) return;
            if (TeaqlIsCancelledNew()) return;
            EntityCreation.RequireMutation(_creationState, Id, TeaqlCreationIntent,
                TeaqlCreationIntent || _markedForDeletion || _entityRoot.HasPending(TeaqlEntityKey()) || relationWillChange,
                _loadedSnapshot);
            foreach (var child in SalesOrderList)
                child.TeaqlValidateCreationGraph(visited,
                    (child.TeaqlCreationIntent || child.IsLoaded("SalesChannel")) && child.SalesChannel != Id);
        }

        internal void TeaqlPrepareInputGraph(UserContext context, GraphMutationSession graph)
        {
            graph.RequireKnownOutcome(this, _entityRoot);
            if (!graph.VisitEntity(this, global::TeaQL.Runtime.GraphMutationTraversal.Prepare)) return;
            if (TeaqlIsCancelledNew()) return;
            graph.DiscardRestoredFields("SalesChannel", _entityRoot, TeaqlEntityKey(), _loadedSnapshot);
            var creating = TeaqlCreationIntent;
            var changed = creating || _markedForDeletion || _entityRoot.HasPending(TeaqlEntityKey());
            EntityCreation.RequireMutation(_creationState, Id, creating, changed, _loadedSnapshot);
            if (changed)
            {
            if (!creating && !_markedForDeletion)
            {
                if (!IsLoaded(SalesChannel.__TeaqlFields.RETAIL_GROUP_PROPERTY_MEMBER))
                    throw new CheckException(new[] { new CheckResult { RuleId = "invalid_type", EntityType = "SalesChannel", Location = ObjectLocation.Property(SalesChannel.__TeaqlFields.RETAIL_GROUP_PROPERTY_MODEL), Message = "Mutation requires a fully loaded entity" } });
                if (!IsLoaded(SalesChannel.__TeaqlFields.ID_PROPERTY_MEMBER))
                    throw new CheckException(new[] { new CheckResult { RuleId = "invalid_type", EntityType = "SalesChannel", Location = ObjectLocation.Property(SalesChannel.__TeaqlFields.ID_PROPERTY_MODEL), Message = "Mutation requires a fully loaded entity" } });
                if (!IsLoaded(SalesChannel.__TeaqlFields.NAME_PROPERTY_MEMBER))
                    throw new CheckException(new[] { new CheckResult { RuleId = "invalid_type", EntityType = "SalesChannel", Location = ObjectLocation.Property(SalesChannel.__TeaqlFields.NAME_PROPERTY_MODEL), Message = "Mutation requires a fully loaded entity" } });
                if (!IsLoaded(SalesChannel.__TeaqlFields.CODE_PROPERTY_MEMBER))
                    throw new CheckException(new[] { new CheckResult { RuleId = "invalid_type", EntityType = "SalesChannel", Location = ObjectLocation.Property(SalesChannel.__TeaqlFields.CODE_PROPERTY_MODEL), Message = "Mutation requires a fully loaded entity" } });
                if (!IsLoaded(SalesChannel.__TeaqlFields.COLOR_PROPERTY_MEMBER))
                    throw new CheckException(new[] { new CheckResult { RuleId = "invalid_type", EntityType = "SalesChannel", Location = ObjectLocation.Property(SalesChannel.__TeaqlFields.COLOR_PROPERTY_MODEL), Message = "Mutation requires a fully loaded entity" } });
                if (!IsLoaded(SalesChannel.__TeaqlFields.DISPLAY_ORDER_PROPERTY_MEMBER))
                    throw new CheckException(new[] { new CheckResult { RuleId = "invalid_type", EntityType = "SalesChannel", Location = ObjectLocation.Property(SalesChannel.__TeaqlFields.DISPLAY_ORDER_PROPERTY_MODEL), Message = "Mutation requires a fully loaded entity" } });
                if (!IsLoaded(SalesChannel.__TeaqlFields.PROGRESS_PROPERTY_MEMBER))
                    throw new CheckException(new[] { new CheckResult { RuleId = "invalid_type", EntityType = "SalesChannel", Location = ObjectLocation.Property(SalesChannel.__TeaqlFields.PROGRESS_PROPERTY_MODEL), Message = "Mutation requires a fully loaded entity" } });
                if (!IsLoaded(SalesChannel.__TeaqlFields.VERSION_PROPERTY_MEMBER))
                    throw new CheckException(new[] { new CheckResult { RuleId = "invalid_type", EntityType = "SalesChannel", Location = ObjectLocation.Property(SalesChannel.__TeaqlFields.VERSION_PROPERTY_MODEL), Message = "Mutation requires a fully loaded entity" } });
            }
            var command = _markedForDeletion ? (object)ToDeleteCommand()
                : creating ? (object)ToInsertCommand() : (object)ToUpdateCommand();
            if (!creating && !_markedForDeletion)
            {
                ((UpdateCommand)command).Values = _entityRoot.Change(TeaqlEntityKey());
                var originalVersion = _entityRoot.OriginalVersion(TeaqlEntityKey()) ?? Version;
                if (originalVersion.HasValue) ((UpdateCommand)command).Values["version"] = new Value.I64Value(originalVersion.Value);
            }
            graph.PrepareInput(this, TeaqlMutationRequest(command, graph.Intent.Comment), TeaqlRestoreFixedValues);
            }
            for (var index = 0; index < SalesOrderList.Count; index++)
            {
                var child = SalesOrderList[index];
                if (child.TeaqlIsCancelledNew())
                {
                    child.TeaqlPrepareInputGraph(context, graph);
                    continue;
                }
                child.AttachRoot(_entityRoot);
                if ((child.TeaqlCreationIntent || child.IsLoaded("SalesChannel")) && child.SalesChannel != Id) child.UpdateSalesChannelId(Id);
                try { child.TeaqlPrepareInputGraph(context, graph); }
                catch (CheckException error)
                {
                    var prefix = ObjectLocation.Property("sales_order_list").Index(index);
                    throw new CheckException(context.TranslateCheckResults(error.Violations.Select(violation =>
                        violation.PrefixedBy(prefix)).ToArray()));
                }
            }
        }

        internal void TeaqlPreflightGraph(UserContext context, GraphMutationSession graph)
        {
            if (!graph.VisitEntity(this, global::TeaQL.Runtime.GraphMutationTraversal.Preflight)) return;
            if (TeaqlIsCancelledNew()) return;
            if (!Id.HasValue || _teaqlForceCreate || _markedForDeletion || _entityRoot.HasPending(TeaqlEntityKey()))
                graph.PreflightPrepared(this);
            for (var index = 0; index < SalesOrderList.Count; index++)
            {
                try { SalesOrderList[index].TeaqlPreflightGraph(context, graph); }
                catch (CheckException error)
                {
                    var prefix = ObjectLocation.Property("sales_order_list").Index(index);
                    throw new CheckException(context.TranslateCheckResults(error.Violations.Select(violation =>
                        violation.PrefixedBy(prefix)).ToArray()));
                }
            }
        }

        internal async global::System.Threading.Tasks.Task TeaqlReserveGraphIdentitiesAsync(GraphMutationSession graph)
        {
            if (!graph.VisitEntity(this, global::TeaQL.Runtime.GraphMutationTraversal.Reserve)) return;
            if (TeaqlIsCancelledNew()) return;
            var creating = TeaqlCreationIntent;
            if (creating || _markedForDeletion || _entityRoot.HasPending(TeaqlEntityKey()))
            {
            var teaqlOriginalKey = TeaqlEntityKey();
            var restoreLedger = graph.HasOuterTransaction ? _entityRoot.CaptureTransactionKey(teaqlOriginalKey) : null;
            var teaqlPreviousSnapshot = _loadedSnapshot;
            var teaqlOriginalLedgerId = _ledgerId;
            var teaqlOriginalMarkedForDeletion = _markedForDeletion;
            var teaqlOriginalForceCreate = _teaqlForceCreate;
            var teaqlOriginalCreationState = _creationState;
            var teaqlOriginalFullyLoaded = _fullyLoaded;
            var teaqlOriginalLoadedFields = new HashSet<string>(_loadedFields, StringComparer.OrdinalIgnoreCase);
            var teaqlOriginalRetailGroup = this.RetailGroup;
            var teaqlOriginalId = this.Id;
            var teaqlOriginalName = this.Name;
            var teaqlOriginalCode = this.Code;
            var teaqlOriginalColor = this.Color;
            var teaqlOriginalDisplayOrder = this.DisplayOrder;
            var teaqlOriginalProgress = this.Progress;
            var teaqlOriginalVersion = this.Version;
            graph.AfterRollback(() =>
            {
                var currentKey = TeaqlEntityKey();
                var later = restoreLedger != null ? _entityRoot.Change(currentKey) : null;
                var laterDeleted = restoreLedger != null && _entityRoot.IsDeleted(currentKey);
                if (later?.ContainsKey(SalesChannel.__TeaqlFields.RETAIL_GROUP_PROPERTY_MODEL) == true && _loadedFields.Contains(SalesChannel.__TeaqlFields.RETAIL_GROUP_PROPERTY_MEMBER))
                {
                    teaqlOriginalRetailGroup = this.RetailGroup;
                    teaqlOriginalLoadedFields.Add(SalesChannel.__TeaqlFields.RETAIL_GROUP_PROPERTY_MEMBER);
                }

                if (later?.ContainsKey(SalesChannel.__TeaqlFields.NAME_PROPERTY_MODEL) == true && _loadedFields.Contains(SalesChannel.__TeaqlFields.NAME_PROPERTY_MEMBER))
                {
                    teaqlOriginalName = this.Name;
                    teaqlOriginalLoadedFields.Add(SalesChannel.__TeaqlFields.NAME_PROPERTY_MEMBER);
                }
                if (later?.ContainsKey(SalesChannel.__TeaqlFields.CODE_PROPERTY_MODEL) == true && _loadedFields.Contains(SalesChannel.__TeaqlFields.CODE_PROPERTY_MEMBER))
                {
                    teaqlOriginalCode = this.Code;
                    teaqlOriginalLoadedFields.Add(SalesChannel.__TeaqlFields.CODE_PROPERTY_MEMBER);
                }
                if (later?.ContainsKey(SalesChannel.__TeaqlFields.COLOR_PROPERTY_MODEL) == true && _loadedFields.Contains(SalesChannel.__TeaqlFields.COLOR_PROPERTY_MEMBER))
                {
                    teaqlOriginalColor = this.Color;
                    teaqlOriginalLoadedFields.Add(SalesChannel.__TeaqlFields.COLOR_PROPERTY_MEMBER);
                }
                if (later?.ContainsKey(SalesChannel.__TeaqlFields.DISPLAY_ORDER_PROPERTY_MODEL) == true && _loadedFields.Contains(SalesChannel.__TeaqlFields.DISPLAY_ORDER_PROPERTY_MEMBER))
                {
                    teaqlOriginalDisplayOrder = this.DisplayOrder;
                    teaqlOriginalLoadedFields.Add(SalesChannel.__TeaqlFields.DISPLAY_ORDER_PROPERTY_MEMBER);
                }
                if (later?.ContainsKey(SalesChannel.__TeaqlFields.PROGRESS_PROPERTY_MODEL) == true && _loadedFields.Contains(SalesChannel.__TeaqlFields.PROGRESS_PROPERTY_MEMBER))
                {
                    teaqlOriginalProgress = this.Progress;
                    teaqlOriginalLoadedFields.Add(SalesChannel.__TeaqlFields.PROGRESS_PROPERTY_MEMBER);
                }

                this.RetailGroup = teaqlOriginalRetailGroup;
                this.Id = teaqlOriginalId;
                this.Name = teaqlOriginalName;
                this.Code = teaqlOriginalCode;
                this.Color = teaqlOriginalColor;
                this.DisplayOrder = teaqlOriginalDisplayOrder;
                this.Progress = teaqlOriginalProgress;
                this.Version = teaqlOriginalVersion;
                _ledgerId = teaqlOriginalLedgerId;
                _markedForDeletion = teaqlOriginalMarkedForDeletion || laterDeleted;
                _teaqlForceCreate = teaqlOriginalForceCreate;
                _creationState = teaqlOriginalCreationState;
                _fullyLoaded = teaqlOriginalFullyLoaded;
                _loadedFields = teaqlOriginalLoadedFields;
                _entityRoot.Rekey(currentKey, teaqlOriginalKey);
                if (restoreLedger != null)
                {
                    restoreLedger(later!, laterDeleted);
                    _loadedSnapshot = teaqlPreviousSnapshot;
                }
            });
            graph.AcceptSavedState(() =>
            {
                _entityRoot.ClearEntity(TeaqlEntityKey());
                if (Version.HasValue) _entityRoot.AcceptCommittedVersion(TeaqlEntityKey(), Version.Value);
            });
            if (_markedForDeletion && creating)
                throw new InvalidOperationException("Cannot delete an entity without an id");
            if (creating)
            {
                EntityCreation.RequireReserved(_creationState, Id);
                graph.BindPreparedId(this, Id!.Value);
            }
            }
            foreach (var child in SalesOrderList) await child.TeaqlReserveGraphIdentitiesAsync(graph);
            await global::System.Threading.Tasks.Task.CompletedTask;
        }

        internal async global::System.Threading.Tasks.Task<SalesChannel> TeaqlSaveWithinGraphAsync(UserContext context,
            GraphMutationSession graph, MutationTraceScope? parentScope = null)
        {
            if (!graph.VisitEntity(this, global::TeaQL.Runtime.GraphMutationTraversal.Write)) return this;
            if (TeaqlIsCancelledNew()) return this;
            var creating = TeaqlCreationIntent;
            if (!creating && !_markedForDeletion && !_entityRoot.HasPending(TeaqlEntityKey()))
            {
                var cleanScope = graph.Scope("SalesChannel",
                    Id.HasValue ? checked((ulong)Id.Value) : null, _comment, parentScope);
                await TeaqlSaveChildrenAsync(context, graph, cleanScope);
                return this;
            }
            var scope = graph.Scope("SalesChannel",
                Id.HasValue ? checked((ulong)Id.Value) : null, _comment, parentScope);
            var mutationResult = await graph.MutatePreparedAsync(this, scope);
            if (mutationResult.PersistedRecord == null)
                throw new InvalidOperationException("Mutation provider did not return authoritative persisted state for SalesChannel");
            var saved = FromRecord(mutationResult.PersistedRecord);
            var committedSnapshot = saved._loadedSnapshot;
            graph.AcceptSavedState(() => _loadedSnapshot = committedSnapshot);
            var oldKey = TeaqlEntityKey();
            this.RetailGroup = saved.RetailGroup;
            this.Id = saved.Id;
            this.Name = saved.Name;
            this.Code = saved.Code;
            this.Color = saved.Color;
            this.DisplayOrder = saved.DisplayOrder;
            this.Progress = saved.Progress;
            this.Version = saved.Version;
            _ledgerId = Id ?? _ledgerId;
            _teaqlForceCreate = false;
            _creationState = EntityCreationState.Hydrated;
            _entityRoot.Rekey(oldKey, TeaqlEntityKey());
            await TeaqlSaveChildrenAsync(context, graph, scope);
            return graph.HasOuterTransaction ? this : saved;
        }

        private async global::System.Threading.Tasks.Task TeaqlSaveChildrenAsync(UserContext context, GraphMutationSession graph, MutationTraceScope scope)
        {
            for (var index = 0; index < SalesOrderList.Count; index++)
            {
                var child = SalesOrderList[index];
                if (child.TeaqlIsCancelledNew()) continue;
                child.AttachRoot(_entityRoot);
                if ((child.TeaqlCreationIntent || child.IsLoaded("SalesChannel")) && child.SalesChannel != Id) child.UpdateSalesChannelId(Id);
                try { await child.TeaqlSaveWithinGraphAsync(context, graph, scope); }
                catch (CheckException error)
                {
                    var prefix = ObjectLocation.Property("sales_order_list").Index(index);
                    throw new CheckException(context.TranslateCheckResults(error.Violations.Select(violation =>
                        violation.PrefixedBy(prefix)).ToArray()));
                }
            }
            await global::System.Threading.Tasks.Task.CompletedTask;
        }

        private MutationRequest TeaqlMutationRequest(object command, string rootComment) => (command switch
        {
            InsertCommand insert => MutationRequest.Create(insert, rootComment, TeaqlEntityKey(), _entityRoot),
            UpdateCommand update => MutationRequest.Create(update, rootComment, TeaqlEntityKey(), _entityRoot),
            DeleteCommand delete => MutationRequest.Create(delete, rootComment, TeaqlEntityKey(), _entityRoot),
            _ => throw new InvalidOperationException("Unsupported mutation command")
        }).WithLoadedSnapshot(_loadedSnapshot);

        private LoadedScalarSnapshot TeaqlScalarSnapshot(LoadedScalarSnapshotOrigin origin = LoadedScalarSnapshotOrigin.Hydrated)
        {
            var record = new Record();
                        if (IsLoaded(SalesChannel.__TeaqlFields.RETAIL_GROUP_PROPERTY_MEMBER)) record[SalesChannel.__TeaqlFields.RETAIL_GROUP_PROPERTY_STORAGE] = TeaqlValue(RetailGroup);
                        if (IsLoaded(SalesChannel.__TeaqlFields.ID_PROPERTY_MEMBER)) record[SalesChannel.__TeaqlFields.ID_PROPERTY_STORAGE] = TeaqlValue(Id);
                        if (IsLoaded(SalesChannel.__TeaqlFields.NAME_PROPERTY_MEMBER)) record[SalesChannel.__TeaqlFields.NAME_PROPERTY_STORAGE] = TeaqlValue(Name);
                        if (IsLoaded(SalesChannel.__TeaqlFields.CODE_PROPERTY_MEMBER)) record[SalesChannel.__TeaqlFields.CODE_PROPERTY_STORAGE] = TeaqlValue(Code);
                        if (IsLoaded(SalesChannel.__TeaqlFields.COLOR_PROPERTY_MEMBER)) record[SalesChannel.__TeaqlFields.COLOR_PROPERTY_STORAGE] = TeaqlValue(Color);
                        if (IsLoaded(SalesChannel.__TeaqlFields.DISPLAY_ORDER_PROPERTY_MEMBER)) record[SalesChannel.__TeaqlFields.DISPLAY_ORDER_PROPERTY_STORAGE] = TeaqlValue(DisplayOrder);
                        if (IsLoaded(SalesChannel.__TeaqlFields.PROGRESS_PROPERTY_MEMBER)) record[SalesChannel.__TeaqlFields.PROGRESS_PROPERTY_STORAGE] = TeaqlValue(Progress);
                        if (IsLoaded(SalesChannel.__TeaqlFields.VERSION_PROPERTY_MEMBER)) record[SalesChannel.__TeaqlFields.VERSION_PROPERTY_STORAGE] = TeaqlValue(Version);
            return new LoadedScalarSnapshot(TeaqlEntityKey(), record, origin);
        }

        // Repair native scalar values cancelled against an owner/version-qualified baseline.
        // Do not change identity, loading state, or relations through serialization.
        private void TeaqlRestoreFixedValues(Record record)
        {
                    if (record.TryGetValue(SalesChannel.__TeaqlFields.RETAIL_GROUP_PROPERTY_STORAGE, out var retailGroupValue))
                        this.RetailGroup = retailGroupValue.Raw == null ? null : Convert.ToInt64(retailGroupValue.Raw);


                    if (record.TryGetValue(SalesChannel.__TeaqlFields.NAME_PROPERTY_STORAGE, out var nameValue))
                        this.Name = nameValue.Raw == null ? null : Convert.ToString(nameValue.Raw);

                    if (record.TryGetValue(SalesChannel.__TeaqlFields.CODE_PROPERTY_STORAGE, out var codeValue))
                        this.Code = codeValue.Raw == null ? null : Convert.ToString(codeValue.Raw);

                    if (record.TryGetValue(SalesChannel.__TeaqlFields.COLOR_PROPERTY_STORAGE, out var colorValue))
                        this.Color = colorValue.Raw == null ? null : Convert.ToString(colorValue.Raw);

                    if (record.TryGetValue(SalesChannel.__TeaqlFields.DISPLAY_ORDER_PROPERTY_STORAGE, out var displayOrderValue))
                        this.DisplayOrder = displayOrderValue.Raw == null ? null : Convert.ToDecimal(displayOrderValue.Raw);

                    if (record.TryGetValue(SalesChannel.__TeaqlFields.PROGRESS_PROPERTY_STORAGE, out var progressValue))
                        this.Progress = progressValue.Raw == null ? null : Convert.ToDecimal(progressValue.Raw);


        }

        public InsertCommand ToInsertCommand()
        {
            var record = new Record();
                    if (RetailGroup.HasValue) record[SalesChannel.__TeaqlFields.RETAIL_GROUP_PROPERTY_STORAGE] = new Value.I64Value(RetailGroup.Value);

                    if (Id.HasValue) record[SalesChannel.__TeaqlFields.ID_PROPERTY_STORAGE] = new Value.I64Value(Id.Value);

                    if (Name != null) record[SalesChannel.__TeaqlFields.NAME_PROPERTY_STORAGE] = new Value.TextValue(Name);

                    if (Code != null) record[SalesChannel.__TeaqlFields.CODE_PROPERTY_STORAGE] = new Value.TextValue(Code);

                    if (Color != null) record[SalesChannel.__TeaqlFields.COLOR_PROPERTY_STORAGE] = new Value.TextValue(Color);

                    if (DisplayOrder.HasValue) record[SalesChannel.__TeaqlFields.DISPLAY_ORDER_PROPERTY_STORAGE] = new Value.DecimalValue(DisplayOrder.Value);

                    if (Progress.HasValue) record[SalesChannel.__TeaqlFields.PROGRESS_PROPERTY_STORAGE] = new Value.DecimalValue(Progress.Value);

                    if (Version.HasValue) record[SalesChannel.__TeaqlFields.VERSION_PROPERTY_STORAGE] = new Value.I64Value(Version.Value);

            return new InsertCommand { Entity = "SalesChannel", Values = record };
        }

        public UpdateCommand ToUpdateCommand()
        {
            var record = new Record();
                    if (RetailGroup.HasValue) record[SalesChannel.__TeaqlFields.RETAIL_GROUP_PROPERTY_STORAGE] = new Value.I64Value(RetailGroup.Value);


                    if (Name != null) record[SalesChannel.__TeaqlFields.NAME_PROPERTY_STORAGE] = new Value.TextValue(Name);

                    if (Code != null) record[SalesChannel.__TeaqlFields.CODE_PROPERTY_STORAGE] = new Value.TextValue(Code);

                    if (Color != null) record[SalesChannel.__TeaqlFields.COLOR_PROPERTY_STORAGE] = new Value.TextValue(Color);

                    if (DisplayOrder.HasValue) record[SalesChannel.__TeaqlFields.DISPLAY_ORDER_PROPERTY_STORAGE] = new Value.DecimalValue(DisplayOrder.Value);

                    if (Progress.HasValue) record[SalesChannel.__TeaqlFields.PROGRESS_PROPERTY_STORAGE] = new Value.DecimalValue(Progress.Value);

                    if (Version.HasValue) record[SalesChannel.__TeaqlFields.VERSION_PROPERTY_STORAGE] = new Value.I64Value(Version.Value);

            return new UpdateCommand { 
                Entity = "SalesChannel", 
                Id = this.Id.HasValue ? new Value.I64Value(this.Id.Value) : throw new InvalidOperationException("Update requires a loaded id"),
                ExpectedVersionValue = _entityRoot.OriginalVersion(TeaqlEntityKey()) ?? this.Version,
                Values = record 
            };
        }

        public DeleteCommand ToDeleteCommand()
        {
            if (!Id.HasValue || !Version.HasValue)
                throw new InvalidOperationException("Delete requires a loaded id and version");
            return new DeleteCommand {
                Entity = "SalesChannel",
                Id = new Value.I64Value(Id.Value),
                Version = new Value.I64Value(_entityRoot.OriginalVersion(TeaqlEntityKey()) ?? Version.Value)
            };
        }

        public SelectQuery ToSelectQuery()
        {
            return new SelectQuery("SalesChannel");
        }

                public SalesChannel UpdateRetailGroup(long? value)
                {
                    if (this.RetailGroup != value) this.RetailGroupEntity = null;
                    this.RetailGroup = value;
                    MarkLoaded(SalesChannel.__TeaqlFields.RETAIL_GROUP_PROPERTY_MEMBER);
                    _entityRoot.Set(TeaqlEntityKey(), SalesChannel.__TeaqlFields.RETAIL_GROUP_PROPERTY_STORAGE, TeaqlValue(value));
                    return this;
                }

                public SalesChannel UpdateId(long? value)
                {
                    this.Id = value;
                    MarkLoaded(SalesChannel.__TeaqlFields.ID_PROPERTY_MEMBER);
                    _entityRoot.Set(TeaqlEntityKey(), SalesChannel.__TeaqlFields.ID_PROPERTY_STORAGE, TeaqlValue(value));
                    return this;
                }

                public SalesChannel UpdateName(string value)
                {
                    this.Name = value;
                    MarkLoaded(SalesChannel.__TeaqlFields.NAME_PROPERTY_MEMBER);
                    _entityRoot.Set(TeaqlEntityKey(), SalesChannel.__TeaqlFields.NAME_PROPERTY_STORAGE, TeaqlValue(value));
                    return this;
                }

                public SalesChannel UpdateCode(string value)
                {
                    this.Code = value;
                    MarkLoaded(SalesChannel.__TeaqlFields.CODE_PROPERTY_MEMBER);
                    _entityRoot.Set(TeaqlEntityKey(), SalesChannel.__TeaqlFields.CODE_PROPERTY_STORAGE, TeaqlValue(value));
                    return this;
                }

                public SalesChannel UpdateColor(string value)
                {
                    this.Color = value;
                    MarkLoaded(SalesChannel.__TeaqlFields.COLOR_PROPERTY_MEMBER);
                    _entityRoot.Set(TeaqlEntityKey(), SalesChannel.__TeaqlFields.COLOR_PROPERTY_STORAGE, TeaqlValue(value));
                    return this;
                }

                public SalesChannel UpdateDisplayOrder(decimal? value)
                {
                    this.DisplayOrder = value;
                    MarkLoaded(SalesChannel.__TeaqlFields.DISPLAY_ORDER_PROPERTY_MEMBER);
                    _entityRoot.Set(TeaqlEntityKey(), SalesChannel.__TeaqlFields.DISPLAY_ORDER_PROPERTY_STORAGE, TeaqlValue(value));
                    return this;
                }

                public SalesChannel UpdateProgress(decimal? value)
                {
                    this.Progress = value;
                    MarkLoaded(SalesChannel.__TeaqlFields.PROGRESS_PROPERTY_MEMBER);
                    _entityRoot.Set(TeaqlEntityKey(), SalesChannel.__TeaqlFields.PROGRESS_PROPERTY_STORAGE, TeaqlValue(value));
                    return this;
                }

                public SalesChannel UpdateVersion(long? value)
                {
                    this.Version = value;
                    MarkLoaded(SalesChannel.__TeaqlFields.VERSION_PROPERTY_MEMBER);
                    _entityRoot.Set(TeaqlEntityKey(), SalesChannel.__TeaqlFields.VERSION_PROPERTY_STORAGE, TeaqlValue(value));
                    return this;
                }
                public SalesChannel UpdateRetailGroup(RetailGroup value)
                {
                    UpdateRetailGroup(value?.Id);
                    this.RetailGroupEntity = value;
                    return this;
                }


                public SalesChannel UpdateRetailGroupId(long? value)
                {
                    return UpdateRetailGroup(value);
                }

    }
}