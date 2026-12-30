using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Threading;
using TeaQL.Core;

namespace Generated.Models
{

    public class ReturnCredit : global::TeaQL.Runtime.IEntityJsonDocument
    {
        internal static class __TeaqlFields
        {
            internal const string ID_PROPERTY_MEMBER = "Id";
            internal const string ID_PROPERTY_QUERY = "id";
            internal const string ID_PROPERTY_STORAGE = "id";
            internal const string ID_PROPERTY_MODEL = "id";
            internal const string SALES_LINE_PROPERTY_MEMBER = "SalesLine";
            internal const string SALES_LINE_PROPERTY_QUERY = "sales_line";
            internal const string SALES_LINE_PROPERTY_STORAGE = "sales_line";
            internal const string SALES_LINE_PROPERTY_MODEL = "sales_line";
            internal const string REFUND_STATUS_PROPERTY_MEMBER = "RefundStatus";
            internal const string REFUND_STATUS_PROPERTY_QUERY = "refund_status";
            internal const string REFUND_STATUS_PROPERTY_STORAGE = "refund_status";
            internal const string REFUND_STATUS_PROPERTY_MODEL = "refund_status";
            internal const string CREDIT_NUMBER_PROPERTY_MEMBER = "CreditNumber";
            internal const string CREDIT_NUMBER_PROPERTY_QUERY = "credit_number";
            internal const string CREDIT_NUMBER_PROPERTY_STORAGE = "credit_number";
            internal const string CREDIT_NUMBER_PROPERTY_MODEL = "credit_number";
            internal const string CREDIT_DATE_PROPERTY_MEMBER = "CreditDate";
            internal const string CREDIT_DATE_PROPERTY_QUERY = "credit_date";
            internal const string CREDIT_DATE_PROPERTY_STORAGE = "credit_date";
            internal const string CREDIT_DATE_PROPERTY_MODEL = "credit_date";
            internal const string RETURNED_UNITS_PROPERTY_MEMBER = "ReturnedUnits";
            internal const string RETURNED_UNITS_PROPERTY_QUERY = "returned_units";
            internal const string RETURNED_UNITS_PROPERTY_STORAGE = "returned_units";
            internal const string RETURNED_UNITS_PROPERTY_MODEL = "returned_units";
            internal const string REFUND_MINOR_PROPERTY_MEMBER = "RefundMinor";
            internal const string REFUND_MINOR_PROPERTY_QUERY = "refund_minor";
            internal const string REFUND_MINOR_PROPERTY_STORAGE = "refund_minor";
            internal const string REFUND_MINOR_PROPERTY_MODEL = "refund_minor";
            internal const string RECOVERED_COST_MINOR_PROPERTY_MEMBER = "RecoveredCostMinor";
            internal const string RECOVERED_COST_MINOR_PROPERTY_QUERY = "recovered_cost_minor";
            internal const string RECOVERED_COST_MINOR_PROPERTY_STORAGE = "recovered_cost_minor";
            internal const string RECOVERED_COST_MINOR_PROPERTY_MODEL = "recovered_cost_minor";
            internal const string CREATE_TIME_PROPERTY_MEMBER = "CreateTime";
            internal const string CREATE_TIME_PROPERTY_QUERY = "create_time";
            internal const string CREATE_TIME_PROPERTY_STORAGE = "create_time";
            internal const string CREATE_TIME_PROPERTY_MODEL = "create_time";
            internal const string UPDATE_TIME_PROPERTY_MEMBER = "UpdateTime";
            internal const string UPDATE_TIME_PROPERTY_QUERY = "update_time";
            internal const string UPDATE_TIME_PROPERTY_STORAGE = "update_time";
            internal const string UPDATE_TIME_PROPERTY_MODEL = "update_time";
            internal const string VERSION_PROPERTY_MEMBER = "Version";
            internal const string VERSION_PROPERTY_QUERY = "version";
            internal const string VERSION_PROPERTY_STORAGE = "version";
            internal const string VERSION_PROPERTY_MODEL = "version";
        }

        internal static global::TeaQL.Runtime.EntityJsonSchema _teaqlJsonSchema { get; } = new global::TeaQL.Runtime.EntityJsonSchema("ReturnCredit", new global::TeaQL.Runtime.EntityJsonField[] {
            new global::TeaQL.Runtime.EntityJsonField(ReturnCredit.__TeaqlFields.ID_PROPERTY_MODEL, global::TeaQL.Runtime.EntityJsonKind.Id, ReturnCredit.__TeaqlFields.ID_PROPERTY_STORAGE),
            new global::TeaQL.Runtime.EntityJsonField(ReturnCredit.__TeaqlFields.SALES_LINE_PROPERTY_MODEL, global::TeaQL.Runtime.EntityJsonKind.Reference, ReturnCredit.__TeaqlFields.SALES_LINE_PROPERTY_STORAGE, () => global::Generated.Models.SalesLine._teaqlJsonSchema),
            new global::TeaQL.Runtime.EntityJsonField(ReturnCredit.__TeaqlFields.REFUND_STATUS_PROPERTY_MODEL, global::TeaQL.Runtime.EntityJsonKind.Reference, ReturnCredit.__TeaqlFields.REFUND_STATUS_PROPERTY_STORAGE, () => global::Generated.Models.RefundStatus._teaqlJsonSchema),
            new global::TeaQL.Runtime.EntityJsonField(ReturnCredit.__TeaqlFields.CREDIT_NUMBER_PROPERTY_MODEL, global::TeaQL.Runtime.EntityJsonKind.Text, ReturnCredit.__TeaqlFields.CREDIT_NUMBER_PROPERTY_STORAGE),
            new global::TeaQL.Runtime.EntityJsonField(ReturnCredit.__TeaqlFields.CREDIT_DATE_PROPERTY_MODEL, global::TeaQL.Runtime.EntityJsonKind.Date, ReturnCredit.__TeaqlFields.CREDIT_DATE_PROPERTY_STORAGE),
            new global::TeaQL.Runtime.EntityJsonField(ReturnCredit.__TeaqlFields.RETURNED_UNITS_PROPERTY_MODEL, global::TeaQL.Runtime.EntityJsonKind.Integer, ReturnCredit.__TeaqlFields.RETURNED_UNITS_PROPERTY_STORAGE),
            new global::TeaQL.Runtime.EntityJsonField(ReturnCredit.__TeaqlFields.REFUND_MINOR_PROPERTY_MODEL, global::TeaQL.Runtime.EntityJsonKind.Integer, ReturnCredit.__TeaqlFields.REFUND_MINOR_PROPERTY_STORAGE),
            new global::TeaQL.Runtime.EntityJsonField(ReturnCredit.__TeaqlFields.RECOVERED_COST_MINOR_PROPERTY_MODEL, global::TeaQL.Runtime.EntityJsonKind.Integer, ReturnCredit.__TeaqlFields.RECOVERED_COST_MINOR_PROPERTY_STORAGE),
            new global::TeaQL.Runtime.EntityJsonField(ReturnCredit.__TeaqlFields.CREATE_TIME_PROPERTY_MODEL, global::TeaQL.Runtime.EntityJsonKind.DateTime, ReturnCredit.__TeaqlFields.CREATE_TIME_PROPERTY_STORAGE),
            new global::TeaQL.Runtime.EntityJsonField(ReturnCredit.__TeaqlFields.UPDATE_TIME_PROPERTY_MODEL, global::TeaQL.Runtime.EntityJsonKind.DateTime, ReturnCredit.__TeaqlFields.UPDATE_TIME_PROPERTY_STORAGE),
            new global::TeaQL.Runtime.EntityJsonField(ReturnCredit.__TeaqlFields.VERSION_PROPERTY_MODEL, global::TeaQL.Runtime.EntityJsonKind.Version, ReturnCredit.__TeaqlFields.VERSION_PROPERTY_STORAGE)}, global::TeaQL.Runtime.JsonFieldNamingProfiles.Parse("camelCase"));

        global::TeaQL.Runtime.EntityJsonSchema global::TeaQL.Runtime.IEntityJsonDocument.EntityJsonSchema => _teaqlJsonSchema;
        DynamicPropertySnapshot global::TeaQL.Runtime.IEntityJsonDocument.QueryProperties => DynamicProperties;

        internal bool TeaqlHasPending() => _entityRoot.HasPending(TeaqlEntityKey());

        public string ToJson(global::TeaQL.Runtime.JsonFieldNamingProfile? profile = null) => _teaqlJsonSchema.Serialize(this, profile);

        public static ReturnCredit FromJson(string payload, global::TeaQL.Runtime.JsonFieldNamingProfile? profile = null) =>
            FromRecord(_teaqlJsonSchema.Parse(payload, profile));

        IEnumerable<KeyValuePair<string, object?>> global::TeaQL.Runtime.IEntityJsonDocument.LoadedJsonFields()
        {
            if (IsLoaded(ReturnCredit.__TeaqlFields.ID_PROPERTY_MEMBER))
            {
                yield return new KeyValuePair<string, object?>(ReturnCredit.__TeaqlFields.ID_PROPERTY_STORAGE, Id);
            }
            if (IsLoaded(ReturnCredit.__TeaqlFields.SALES_LINE_PROPERTY_MEMBER))
            {
                object? jsonSalesLine = IsLoaded("SalesLineEntity") && SalesLineEntity != null && SalesLineEntity.Id == SalesLine
                    ? SalesLineEntity : SalesLine;
                yield return new KeyValuePair<string, object?>(ReturnCredit.__TeaqlFields.SALES_LINE_PROPERTY_STORAGE, jsonSalesLine);
            }
            if (IsLoaded(ReturnCredit.__TeaqlFields.REFUND_STATUS_PROPERTY_MEMBER))
            {
                object? jsonRefundStatus = IsLoaded("RefundStatusEntity") && RefundStatusEntity != null && RefundStatusEntity.Id == RefundStatus
                    ? RefundStatusEntity : RefundStatus;
                yield return new KeyValuePair<string, object?>(ReturnCredit.__TeaqlFields.REFUND_STATUS_PROPERTY_STORAGE, jsonRefundStatus);
            }
            if (IsLoaded(ReturnCredit.__TeaqlFields.CREDIT_NUMBER_PROPERTY_MEMBER))
            {
                yield return new KeyValuePair<string, object?>(ReturnCredit.__TeaqlFields.CREDIT_NUMBER_PROPERTY_STORAGE, CreditNumber);
            }
            if (IsLoaded(ReturnCredit.__TeaqlFields.CREDIT_DATE_PROPERTY_MEMBER))
            {
                yield return new KeyValuePair<string, object?>(ReturnCredit.__TeaqlFields.CREDIT_DATE_PROPERTY_STORAGE, CreditDate);
            }
            if (IsLoaded(ReturnCredit.__TeaqlFields.RETURNED_UNITS_PROPERTY_MEMBER))
            {
                yield return new KeyValuePair<string, object?>(ReturnCredit.__TeaqlFields.RETURNED_UNITS_PROPERTY_STORAGE, ReturnedUnits);
            }
            if (IsLoaded(ReturnCredit.__TeaqlFields.REFUND_MINOR_PROPERTY_MEMBER))
            {
                yield return new KeyValuePair<string, object?>(ReturnCredit.__TeaqlFields.REFUND_MINOR_PROPERTY_STORAGE, RefundMinor);
            }
            if (IsLoaded(ReturnCredit.__TeaqlFields.RECOVERED_COST_MINOR_PROPERTY_MEMBER))
            {
                yield return new KeyValuePair<string, object?>(ReturnCredit.__TeaqlFields.RECOVERED_COST_MINOR_PROPERTY_STORAGE, RecoveredCostMinor);
            }
            if (IsLoaded(ReturnCredit.__TeaqlFields.CREATE_TIME_PROPERTY_MEMBER))
            {
                yield return new KeyValuePair<string, object?>(ReturnCredit.__TeaqlFields.CREATE_TIME_PROPERTY_STORAGE, CreateTime);
            }
            if (IsLoaded(ReturnCredit.__TeaqlFields.UPDATE_TIME_PROPERTY_MEMBER))
            {
                yield return new KeyValuePair<string, object?>(ReturnCredit.__TeaqlFields.UPDATE_TIME_PROPERTY_STORAGE, UpdateTime);
            }
            if (IsLoaded(ReturnCredit.__TeaqlFields.VERSION_PROPERTY_MEMBER))
            {
                yield return new KeyValuePair<string, object?>(ReturnCredit.__TeaqlFields.VERSION_PROPERTY_STORAGE, Version);
            }
        }

        public DynamicPropertySnapshot DynamicProperties { get; private set; } = DynamicPropertySnapshot.Empty;
        private static long _teaqlTemporaryId;
        private EntityRoot _entityRoot = new EntityRoot();
        private LoadedScalarSnapshot _loadedSnapshot = new LoadedScalarSnapshot(new Record());
        private EntityCreationState _creationState;
        private long _ledgerId = -Interlocked.Increment(ref _teaqlTemporaryId);
        private bool _teaqlForceCreate;
        private EntityKey TeaqlEntityKey() => new EntityKey("ReturnCredit", Id ?? _ledgerId);
        internal EntityRoot TeaqlMutationLedger => _entityRoot;
        internal bool TeaqlCreationIntent => _teaqlForceCreate || _entityRoot.IsNew(TeaqlEntityKey());
        internal bool TeaqlHasPendingGraph(HashSet<object> visited)
        {
            if (!visited.Add(this)) return false;
            if (TeaqlCreationIntent || _markedForDeletion || _entityRoot.HasPending(TeaqlEntityKey())) return true;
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
        private ReturnCredit() { _creationState = EntityCreationState.Hydrated; }
        internal static ReturnCredit TeaqlNewWithReservedId(long value)
        {
            EntityCreation.RequireReserved(EntityCreationState.Reserved, value);
            var entity = new ReturnCredit();
            entity._creationState = EntityCreationState.Reserved;
            entity.TeaqlInitializeNewId(value);
            return entity;
        }
        internal void TeaqlValidateReservedIdentity(long expected)
        {
            EntityCreation.RequireReserved(_creationState, Id);
            if (Id != expected || !_entityRoot.IsNew(TeaqlEntityKey())) throw new EntityCreationException();
        }
                public long? Id { get; set; }
                public long? SalesLine { get; set; }
                public long? RefundStatus { get; set; }
                public string? CreditNumber { get; set; }
                public DateTime? CreditDate { get; set; }
                public long? ReturnedUnits { get; set; }
                public long? RefundMinor { get; set; }
                public long? RecoveredCostMinor { get; set; }
                public DateTime? CreateTime { get; set; }
                public DateTime? UpdateTime { get; set; }
                public long? Version { get; set; }
                public SalesLine? SalesLineEntity { get; set; }
                public RefundStatus? RefundStatusEntity { get; set; }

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
        internal static ReturnCredit TeaqlNewWithFixedId(long value)
        {
            return TeaqlNewWithReservedId(value);
        }

        public ReturnCredit MarkLoaded(params string[] fields)
        {
            foreach (var field in fields) _loadedFields.Add(field);
            return this;
        }

        public ReturnCredit MarkLoadedOnly(params string[] fields)
        {
            _fullyLoaded = false;
            _loadedFields = new HashSet<string>(fields, StringComparer.OrdinalIgnoreCase);
            return this;
        }

        public ReturnCredit AuditAs(string comment)
        {
            _comment = new MutationIntent(comment).Comment;
            return this;
        }

        public ReturnCredit MarkForDeletion()
        {
            _markedForDeletion = true;
            _entityRoot.MarkAsDeleted(TeaqlEntityKey());
            return this;
        }

        public static ReturnCredit Refer(long id)
        {
            var entity = new ReturnCredit();
            entity._entityRoot.ClearEntity(entity.TeaqlEntityKey());
            entity.Id = id;
            return entity.MarkLoadedOnly("Id");
        }

        public static ReturnCredit FromRecord(Record record)
        {
            var entity = new ReturnCredit().MarkLoadedOnly();
            entity._entityRoot.ClearEntity(entity.TeaqlEntityKey());
                    if (record.TryGetValue(ReturnCredit.__TeaqlFields.ID_PROPERTY_STORAGE, out var idValue))
                    {
                        entity.MarkLoaded(ReturnCredit.__TeaqlFields.ID_PROPERTY_MEMBER);
                        if (idValue.Raw != null)
                            entity.Id = Convert.ToInt64(idValue.Raw);
                    }
                    if (record.TryGetValue(ReturnCredit.__TeaqlFields.SALES_LINE_PROPERTY_MEMBER, out var salesLineValue)
                        || record.TryGetValue(ReturnCredit.__TeaqlFields.SALES_LINE_PROPERTY_STORAGE, out salesLineValue))
                    {
                        entity.MarkLoaded(ReturnCredit.__TeaqlFields.SALES_LINE_PROPERTY_MEMBER);
                        if (salesLineValue.Raw is Record salesLineRow)
                        {
                            entity.SalesLineEntity = global::Generated.Models.SalesLine.FromRecord(salesLineRow);
                            entity.SalesLine = entity.SalesLineEntity.Id;
                            entity.MarkLoaded("SalesLineEntity");
                        }
                        else if (salesLineValue.Raw is IEnumerable<Record> salesLineRows)
                        {
                            foreach (var row in salesLineRows)
                            {
                                entity.SalesLineEntity = global::Generated.Models.SalesLine.FromRecord(row);
                                entity.SalesLine = entity.SalesLineEntity.Id;
                                entity.MarkLoaded("SalesLineEntity");
                                break;
                            }
                        }
                        else if (salesLineValue.Raw == null)
                            entity.MarkLoaded("SalesLineEntity");
                        else if (salesLineValue.Raw != null)
                            entity.SalesLine = Convert.ToInt64(salesLineValue.Raw);
                    }
                    if (record.TryGetValue(ReturnCredit.__TeaqlFields.REFUND_STATUS_PROPERTY_MEMBER, out var refundStatusValue)
                        || record.TryGetValue(ReturnCredit.__TeaqlFields.REFUND_STATUS_PROPERTY_STORAGE, out refundStatusValue))
                    {
                        entity.MarkLoaded(ReturnCredit.__TeaqlFields.REFUND_STATUS_PROPERTY_MEMBER);
                        if (refundStatusValue.Raw is Record refundStatusRow)
                        {
                            entity.RefundStatusEntity = global::Generated.Models.RefundStatus.FromRecord(refundStatusRow);
                            entity.RefundStatus = entity.RefundStatusEntity.Id;
                            entity.MarkLoaded("RefundStatusEntity");
                        }
                        else if (refundStatusValue.Raw is IEnumerable<Record> refundStatusRows)
                        {
                            foreach (var row in refundStatusRows)
                            {
                                entity.RefundStatusEntity = global::Generated.Models.RefundStatus.FromRecord(row);
                                entity.RefundStatus = entity.RefundStatusEntity.Id;
                                entity.MarkLoaded("RefundStatusEntity");
                                break;
                            }
                        }
                        else if (refundStatusValue.Raw == null)
                            entity.MarkLoaded("RefundStatusEntity");
                        else if (refundStatusValue.Raw != null)
                            entity.RefundStatus = Convert.ToInt64(refundStatusValue.Raw);
                    }
                    if (record.TryGetValue(ReturnCredit.__TeaqlFields.CREDIT_NUMBER_PROPERTY_STORAGE, out var creditNumberValue))
                    {
                        entity.MarkLoaded(ReturnCredit.__TeaqlFields.CREDIT_NUMBER_PROPERTY_MEMBER);
                        if (creditNumberValue.Raw != null)
                            entity.CreditNumber = Convert.ToString(creditNumberValue.Raw);
                    }
                    if (record.TryGetValue(ReturnCredit.__TeaqlFields.CREDIT_DATE_PROPERTY_STORAGE, out var creditDateValue))
                    {
                        entity.MarkLoaded(ReturnCredit.__TeaqlFields.CREDIT_DATE_PROPERTY_MEMBER);
                        if (creditDateValue.Raw != null)
                            entity.CreditDate = TeaqlDateTime(creditDateValue);
                    }
                    if (record.TryGetValue(ReturnCredit.__TeaqlFields.RETURNED_UNITS_PROPERTY_STORAGE, out var returnedUnitsValue))
                    {
                        entity.MarkLoaded(ReturnCredit.__TeaqlFields.RETURNED_UNITS_PROPERTY_MEMBER);
                        if (returnedUnitsValue.Raw != null)
                            entity.ReturnedUnits = Convert.ToInt64(returnedUnitsValue.Raw);
                    }
                    if (record.TryGetValue(ReturnCredit.__TeaqlFields.REFUND_MINOR_PROPERTY_STORAGE, out var refundMinorValue))
                    {
                        entity.MarkLoaded(ReturnCredit.__TeaqlFields.REFUND_MINOR_PROPERTY_MEMBER);
                        if (refundMinorValue.Raw != null)
                            entity.RefundMinor = Convert.ToInt64(refundMinorValue.Raw);
                    }
                    if (record.TryGetValue(ReturnCredit.__TeaqlFields.RECOVERED_COST_MINOR_PROPERTY_STORAGE, out var recoveredCostMinorValue))
                    {
                        entity.MarkLoaded(ReturnCredit.__TeaqlFields.RECOVERED_COST_MINOR_PROPERTY_MEMBER);
                        if (recoveredCostMinorValue.Raw != null)
                            entity.RecoveredCostMinor = Convert.ToInt64(recoveredCostMinorValue.Raw);
                    }
                    if (record.TryGetValue(ReturnCredit.__TeaqlFields.CREATE_TIME_PROPERTY_STORAGE, out var createTimeValue))
                    {
                        entity.MarkLoaded(ReturnCredit.__TeaqlFields.CREATE_TIME_PROPERTY_MEMBER);
                        if (createTimeValue.Raw != null)
                            entity.CreateTime = TeaqlDateTime(createTimeValue);
                    }
                    if (record.TryGetValue(ReturnCredit.__TeaqlFields.UPDATE_TIME_PROPERTY_STORAGE, out var updateTimeValue))
                    {
                        entity.MarkLoaded(ReturnCredit.__TeaqlFields.UPDATE_TIME_PROPERTY_MEMBER);
                        if (updateTimeValue.Raw != null)
                            entity.UpdateTime = TeaqlDateTime(updateTimeValue);
                    }
                    if (record.TryGetValue(ReturnCredit.__TeaqlFields.VERSION_PROPERTY_STORAGE, out var versionValue))
                    {
                        entity.MarkLoaded(ReturnCredit.__TeaqlFields.VERSION_PROPERTY_MEMBER);
                        if (versionValue.Raw != null)
                            entity.Version = Convert.ToInt64(versionValue.Raw);
                    }
            entity.DynamicProperties = DynamicPropertySnapshot.Capture(record, new[] {
                ReturnCredit.__TeaqlFields.ID_PROPERTY_QUERY, ReturnCredit.__TeaqlFields.SALES_LINE_PROPERTY_QUERY, ReturnCredit.__TeaqlFields.REFUND_STATUS_PROPERTY_QUERY, ReturnCredit.__TeaqlFields.CREDIT_NUMBER_PROPERTY_QUERY, ReturnCredit.__TeaqlFields.CREDIT_DATE_PROPERTY_QUERY, ReturnCredit.__TeaqlFields.RETURNED_UNITS_PROPERTY_QUERY, ReturnCredit.__TeaqlFields.REFUND_MINOR_PROPERTY_QUERY, ReturnCredit.__TeaqlFields.RECOVERED_COST_MINOR_PROPERTY_QUERY, ReturnCredit.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, ReturnCredit.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, ReturnCredit.__TeaqlFields.VERSION_PROPERTY_QUERY,
                ReturnCredit.__TeaqlFields.ID_PROPERTY_MEMBER, ReturnCredit.__TeaqlFields.SALES_LINE_PROPERTY_MEMBER, ReturnCredit.__TeaqlFields.REFUND_STATUS_PROPERTY_MEMBER, ReturnCredit.__TeaqlFields.CREDIT_NUMBER_PROPERTY_MEMBER, ReturnCredit.__TeaqlFields.CREDIT_DATE_PROPERTY_MEMBER, ReturnCredit.__TeaqlFields.RETURNED_UNITS_PROPERTY_MEMBER, ReturnCredit.__TeaqlFields.REFUND_MINOR_PROPERTY_MEMBER, ReturnCredit.__TeaqlFields.RECOVERED_COST_MINOR_PROPERTY_MEMBER, ReturnCredit.__TeaqlFields.CREATE_TIME_PROPERTY_MEMBER, ReturnCredit.__TeaqlFields.UPDATE_TIME_PROPERTY_MEMBER, ReturnCredit.__TeaqlFields.VERSION_PROPERTY_MEMBER,
            });
            entity._ledgerId = entity.Id ?? entity._ledgerId;
            entity._entityRoot.MarkAsPersisted(entity.TeaqlEntityKey());
            if (entity.Version.HasValue) entity._entityRoot.SetOriginalVersion(entity.TeaqlEntityKey(), entity.Version.Value);
            entity._loadedSnapshot = entity.TeaqlScalarSnapshot();
            return entity;
        }

        internal static ReturnCredit FromRecord(Record record, EntityRoot root)
        {
            var entity = FromRecord(record);
            entity.AttachRoot(root, hydration: true);
            return entity;
        }

        public async global::System.Threading.Tasks.Task<ReturnCredit> SaveAsync(UserContext context)
        {
            return await context.ExecuteGraphSaveAsync(_comment!, async graph =>
            {
                if (TeaqlIsCancelledNew()) throw new InvalidOperationException("Cannot save a cancelled new root");
                TeaqlValidateCreationGraph(new HashSet<object>(ReferenceEqualityComparer.Instance));
                graph.DeclareRootEntity("ReturnCredit");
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
        }

        internal void TeaqlPrepareInputGraph(UserContext context, GraphMutationSession graph)
        {
            graph.RequireKnownOutcome(this, _entityRoot);
            if (!graph.VisitEntity(this, global::TeaQL.Runtime.GraphMutationTraversal.Prepare)) return;
            if (TeaqlIsCancelledNew()) return;
            graph.DiscardRestoredFields("ReturnCredit", _entityRoot, TeaqlEntityKey(), _loadedSnapshot);
            var creating = TeaqlCreationIntent;
            var changed = creating || _markedForDeletion || _entityRoot.HasPending(TeaqlEntityKey());
            EntityCreation.RequireMutation(_creationState, Id, creating, changed, _loadedSnapshot);
            if (changed)
            {
            if (!creating && !_markedForDeletion)
            {
                if (!IsLoaded(ReturnCredit.__TeaqlFields.ID_PROPERTY_MEMBER))
                    throw new CheckException(new[] { new CheckResult { RuleId = "invalid_type", EntityType = "ReturnCredit", Location = ObjectLocation.Property(ReturnCredit.__TeaqlFields.ID_PROPERTY_MODEL), Message = "Mutation requires a fully loaded entity" } });
                if (!IsLoaded(ReturnCredit.__TeaqlFields.SALES_LINE_PROPERTY_MEMBER))
                    throw new CheckException(new[] { new CheckResult { RuleId = "invalid_type", EntityType = "ReturnCredit", Location = ObjectLocation.Property(ReturnCredit.__TeaqlFields.SALES_LINE_PROPERTY_MODEL), Message = "Mutation requires a fully loaded entity" } });
                if (!IsLoaded(ReturnCredit.__TeaqlFields.REFUND_STATUS_PROPERTY_MEMBER))
                    throw new CheckException(new[] { new CheckResult { RuleId = "invalid_type", EntityType = "ReturnCredit", Location = ObjectLocation.Property(ReturnCredit.__TeaqlFields.REFUND_STATUS_PROPERTY_MODEL), Message = "Mutation requires a fully loaded entity" } });
                if (!IsLoaded(ReturnCredit.__TeaqlFields.CREDIT_NUMBER_PROPERTY_MEMBER))
                    throw new CheckException(new[] { new CheckResult { RuleId = "invalid_type", EntityType = "ReturnCredit", Location = ObjectLocation.Property(ReturnCredit.__TeaqlFields.CREDIT_NUMBER_PROPERTY_MODEL), Message = "Mutation requires a fully loaded entity" } });
                if (!IsLoaded(ReturnCredit.__TeaqlFields.CREDIT_DATE_PROPERTY_MEMBER))
                    throw new CheckException(new[] { new CheckResult { RuleId = "invalid_type", EntityType = "ReturnCredit", Location = ObjectLocation.Property(ReturnCredit.__TeaqlFields.CREDIT_DATE_PROPERTY_MODEL), Message = "Mutation requires a fully loaded entity" } });
                if (!IsLoaded(ReturnCredit.__TeaqlFields.RETURNED_UNITS_PROPERTY_MEMBER))
                    throw new CheckException(new[] { new CheckResult { RuleId = "invalid_type", EntityType = "ReturnCredit", Location = ObjectLocation.Property(ReturnCredit.__TeaqlFields.RETURNED_UNITS_PROPERTY_MODEL), Message = "Mutation requires a fully loaded entity" } });
                if (!IsLoaded(ReturnCredit.__TeaqlFields.REFUND_MINOR_PROPERTY_MEMBER))
                    throw new CheckException(new[] { new CheckResult { RuleId = "invalid_type", EntityType = "ReturnCredit", Location = ObjectLocation.Property(ReturnCredit.__TeaqlFields.REFUND_MINOR_PROPERTY_MODEL), Message = "Mutation requires a fully loaded entity" } });
                if (!IsLoaded(ReturnCredit.__TeaqlFields.RECOVERED_COST_MINOR_PROPERTY_MEMBER))
                    throw new CheckException(new[] { new CheckResult { RuleId = "invalid_type", EntityType = "ReturnCredit", Location = ObjectLocation.Property(ReturnCredit.__TeaqlFields.RECOVERED_COST_MINOR_PROPERTY_MODEL), Message = "Mutation requires a fully loaded entity" } });
                if (!IsLoaded(ReturnCredit.__TeaqlFields.CREATE_TIME_PROPERTY_MEMBER))
                    throw new CheckException(new[] { new CheckResult { RuleId = "invalid_type", EntityType = "ReturnCredit", Location = ObjectLocation.Property(ReturnCredit.__TeaqlFields.CREATE_TIME_PROPERTY_MODEL), Message = "Mutation requires a fully loaded entity" } });
                if (!IsLoaded(ReturnCredit.__TeaqlFields.UPDATE_TIME_PROPERTY_MEMBER))
                    throw new CheckException(new[] { new CheckResult { RuleId = "invalid_type", EntityType = "ReturnCredit", Location = ObjectLocation.Property(ReturnCredit.__TeaqlFields.UPDATE_TIME_PROPERTY_MODEL), Message = "Mutation requires a fully loaded entity" } });
                if (!IsLoaded(ReturnCredit.__TeaqlFields.VERSION_PROPERTY_MEMBER))
                    throw new CheckException(new[] { new CheckResult { RuleId = "invalid_type", EntityType = "ReturnCredit", Location = ObjectLocation.Property(ReturnCredit.__TeaqlFields.VERSION_PROPERTY_MODEL), Message = "Mutation requires a fully loaded entity" } });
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
        }

        internal void TeaqlPreflightGraph(UserContext context, GraphMutationSession graph)
        {
            if (!graph.VisitEntity(this, global::TeaQL.Runtime.GraphMutationTraversal.Preflight)) return;
            if (TeaqlIsCancelledNew()) return;
            if (!Id.HasValue || _teaqlForceCreate || _markedForDeletion || _entityRoot.HasPending(TeaqlEntityKey()))
                graph.PreflightPrepared(this);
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
            var teaqlOriginalId = this.Id;
            var teaqlOriginalSalesLine = this.SalesLine;
            var teaqlOriginalRefundStatus = this.RefundStatus;
            var teaqlOriginalCreditNumber = this.CreditNumber;
            var teaqlOriginalCreditDate = this.CreditDate;
            var teaqlOriginalReturnedUnits = this.ReturnedUnits;
            var teaqlOriginalRefundMinor = this.RefundMinor;
            var teaqlOriginalRecoveredCostMinor = this.RecoveredCostMinor;
            var teaqlOriginalCreateTime = this.CreateTime;
            var teaqlOriginalUpdateTime = this.UpdateTime;
            var teaqlOriginalVersion = this.Version;
            graph.AfterRollback(() =>
            {
                var currentKey = TeaqlEntityKey();
                var later = restoreLedger != null ? _entityRoot.Change(currentKey) : null;
                var laterDeleted = restoreLedger != null && _entityRoot.IsDeleted(currentKey);
                if (later?.ContainsKey(ReturnCredit.__TeaqlFields.SALES_LINE_PROPERTY_MODEL) == true && _loadedFields.Contains(ReturnCredit.__TeaqlFields.SALES_LINE_PROPERTY_MEMBER))
                {
                    teaqlOriginalSalesLine = this.SalesLine;
                    teaqlOriginalLoadedFields.Add(ReturnCredit.__TeaqlFields.SALES_LINE_PROPERTY_MEMBER);
                }
                if (later?.ContainsKey(ReturnCredit.__TeaqlFields.REFUND_STATUS_PROPERTY_MODEL) == true && _loadedFields.Contains(ReturnCredit.__TeaqlFields.REFUND_STATUS_PROPERTY_MEMBER))
                {
                    teaqlOriginalRefundStatus = this.RefundStatus;
                    teaqlOriginalLoadedFields.Add(ReturnCredit.__TeaqlFields.REFUND_STATUS_PROPERTY_MEMBER);
                }
                if (later?.ContainsKey(ReturnCredit.__TeaqlFields.CREDIT_NUMBER_PROPERTY_MODEL) == true && _loadedFields.Contains(ReturnCredit.__TeaqlFields.CREDIT_NUMBER_PROPERTY_MEMBER))
                {
                    teaqlOriginalCreditNumber = this.CreditNumber;
                    teaqlOriginalLoadedFields.Add(ReturnCredit.__TeaqlFields.CREDIT_NUMBER_PROPERTY_MEMBER);
                }
                if (later?.ContainsKey(ReturnCredit.__TeaqlFields.CREDIT_DATE_PROPERTY_MODEL) == true && _loadedFields.Contains(ReturnCredit.__TeaqlFields.CREDIT_DATE_PROPERTY_MEMBER))
                {
                    teaqlOriginalCreditDate = this.CreditDate;
                    teaqlOriginalLoadedFields.Add(ReturnCredit.__TeaqlFields.CREDIT_DATE_PROPERTY_MEMBER);
                }
                if (later?.ContainsKey(ReturnCredit.__TeaqlFields.RETURNED_UNITS_PROPERTY_MODEL) == true && _loadedFields.Contains(ReturnCredit.__TeaqlFields.RETURNED_UNITS_PROPERTY_MEMBER))
                {
                    teaqlOriginalReturnedUnits = this.ReturnedUnits;
                    teaqlOriginalLoadedFields.Add(ReturnCredit.__TeaqlFields.RETURNED_UNITS_PROPERTY_MEMBER);
                }
                if (later?.ContainsKey(ReturnCredit.__TeaqlFields.REFUND_MINOR_PROPERTY_MODEL) == true && _loadedFields.Contains(ReturnCredit.__TeaqlFields.REFUND_MINOR_PROPERTY_MEMBER))
                {
                    teaqlOriginalRefundMinor = this.RefundMinor;
                    teaqlOriginalLoadedFields.Add(ReturnCredit.__TeaqlFields.REFUND_MINOR_PROPERTY_MEMBER);
                }
                if (later?.ContainsKey(ReturnCredit.__TeaqlFields.RECOVERED_COST_MINOR_PROPERTY_MODEL) == true && _loadedFields.Contains(ReturnCredit.__TeaqlFields.RECOVERED_COST_MINOR_PROPERTY_MEMBER))
                {
                    teaqlOriginalRecoveredCostMinor = this.RecoveredCostMinor;
                    teaqlOriginalLoadedFields.Add(ReturnCredit.__TeaqlFields.RECOVERED_COST_MINOR_PROPERTY_MEMBER);
                }
                if (later?.ContainsKey(ReturnCredit.__TeaqlFields.CREATE_TIME_PROPERTY_MODEL) == true && _loadedFields.Contains(ReturnCredit.__TeaqlFields.CREATE_TIME_PROPERTY_MEMBER))
                {
                    teaqlOriginalCreateTime = this.CreateTime;
                    teaqlOriginalLoadedFields.Add(ReturnCredit.__TeaqlFields.CREATE_TIME_PROPERTY_MEMBER);
                }
                if (later?.ContainsKey(ReturnCredit.__TeaqlFields.UPDATE_TIME_PROPERTY_MODEL) == true && _loadedFields.Contains(ReturnCredit.__TeaqlFields.UPDATE_TIME_PROPERTY_MEMBER))
                {
                    teaqlOriginalUpdateTime = this.UpdateTime;
                    teaqlOriginalLoadedFields.Add(ReturnCredit.__TeaqlFields.UPDATE_TIME_PROPERTY_MEMBER);
                }

                this.Id = teaqlOriginalId;
                this.SalesLine = teaqlOriginalSalesLine;
                this.RefundStatus = teaqlOriginalRefundStatus;
                this.CreditNumber = teaqlOriginalCreditNumber;
                this.CreditDate = teaqlOriginalCreditDate;
                this.ReturnedUnits = teaqlOriginalReturnedUnits;
                this.RefundMinor = teaqlOriginalRefundMinor;
                this.RecoveredCostMinor = teaqlOriginalRecoveredCostMinor;
                this.CreateTime = teaqlOriginalCreateTime;
                this.UpdateTime = teaqlOriginalUpdateTime;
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
            await global::System.Threading.Tasks.Task.CompletedTask;
        }

        internal async global::System.Threading.Tasks.Task<ReturnCredit> TeaqlSaveWithinGraphAsync(UserContext context,
            GraphMutationSession graph, MutationTraceScope? parentScope = null)
        {
            if (!graph.VisitEntity(this, global::TeaQL.Runtime.GraphMutationTraversal.Write)) return this;
            if (TeaqlIsCancelledNew()) return this;
            var creating = TeaqlCreationIntent;
            if (!creating && !_markedForDeletion && !_entityRoot.HasPending(TeaqlEntityKey()))
            {
                var cleanScope = graph.Scope("ReturnCredit",
                    Id.HasValue ? checked((ulong)Id.Value) : null, _comment, parentScope);
                await TeaqlSaveChildrenAsync(context, graph, cleanScope);
                return this;
            }
            var scope = graph.Scope("ReturnCredit",
                Id.HasValue ? checked((ulong)Id.Value) : null, _comment, parentScope);
            var mutationResult = await graph.MutatePreparedAsync(this, scope);
            if (mutationResult.PersistedRecord == null)
                throw new InvalidOperationException("Mutation provider did not return authoritative persisted state for ReturnCredit");
            var saved = FromRecord(mutationResult.PersistedRecord);
            var committedSnapshot = saved._loadedSnapshot;
            graph.AcceptSavedState(() => _loadedSnapshot = committedSnapshot);
            var oldKey = TeaqlEntityKey();
            this.Id = saved.Id;
            this.SalesLine = saved.SalesLine;
            this.RefundStatus = saved.RefundStatus;
            this.CreditNumber = saved.CreditNumber;
            this.CreditDate = saved.CreditDate;
            this.ReturnedUnits = saved.ReturnedUnits;
            this.RefundMinor = saved.RefundMinor;
            this.RecoveredCostMinor = saved.RecoveredCostMinor;
            this.CreateTime = saved.CreateTime;
            this.UpdateTime = saved.UpdateTime;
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
                        if (IsLoaded(ReturnCredit.__TeaqlFields.ID_PROPERTY_MEMBER)) record[ReturnCredit.__TeaqlFields.ID_PROPERTY_STORAGE] = TeaqlValue(Id);
                        if (IsLoaded(ReturnCredit.__TeaqlFields.SALES_LINE_PROPERTY_MEMBER)) record[ReturnCredit.__TeaqlFields.SALES_LINE_PROPERTY_STORAGE] = TeaqlValue(SalesLine);
                        if (IsLoaded(ReturnCredit.__TeaqlFields.REFUND_STATUS_PROPERTY_MEMBER)) record[ReturnCredit.__TeaqlFields.REFUND_STATUS_PROPERTY_STORAGE] = TeaqlValue(RefundStatus);
                        if (IsLoaded(ReturnCredit.__TeaqlFields.CREDIT_NUMBER_PROPERTY_MEMBER)) record[ReturnCredit.__TeaqlFields.CREDIT_NUMBER_PROPERTY_STORAGE] = TeaqlValue(CreditNumber);
                        if (IsLoaded(ReturnCredit.__TeaqlFields.CREDIT_DATE_PROPERTY_MEMBER)) record[ReturnCredit.__TeaqlFields.CREDIT_DATE_PROPERTY_STORAGE] = TeaqlValue(CreditDate);
                        if (IsLoaded(ReturnCredit.__TeaqlFields.RETURNED_UNITS_PROPERTY_MEMBER)) record[ReturnCredit.__TeaqlFields.RETURNED_UNITS_PROPERTY_STORAGE] = TeaqlValue(ReturnedUnits);
                        if (IsLoaded(ReturnCredit.__TeaqlFields.REFUND_MINOR_PROPERTY_MEMBER)) record[ReturnCredit.__TeaqlFields.REFUND_MINOR_PROPERTY_STORAGE] = TeaqlValue(RefundMinor);
                        if (IsLoaded(ReturnCredit.__TeaqlFields.RECOVERED_COST_MINOR_PROPERTY_MEMBER)) record[ReturnCredit.__TeaqlFields.RECOVERED_COST_MINOR_PROPERTY_STORAGE] = TeaqlValue(RecoveredCostMinor);
                        if (IsLoaded(ReturnCredit.__TeaqlFields.CREATE_TIME_PROPERTY_MEMBER)) record[ReturnCredit.__TeaqlFields.CREATE_TIME_PROPERTY_STORAGE] = TeaqlValue(CreateTime);
                        if (IsLoaded(ReturnCredit.__TeaqlFields.UPDATE_TIME_PROPERTY_MEMBER)) record[ReturnCredit.__TeaqlFields.UPDATE_TIME_PROPERTY_STORAGE] = TeaqlValue(UpdateTime);
                        if (IsLoaded(ReturnCredit.__TeaqlFields.VERSION_PROPERTY_MEMBER)) record[ReturnCredit.__TeaqlFields.VERSION_PROPERTY_STORAGE] = TeaqlValue(Version);
            return new LoadedScalarSnapshot(TeaqlEntityKey(), record, origin);
        }

        // Repair native scalar values cancelled against an owner/version-qualified baseline.
        // Do not change identity, loading state, or relations through serialization.
        private void TeaqlRestoreFixedValues(Record record)
        {
                    if (record.TryGetValue(ReturnCredit.__TeaqlFields.SALES_LINE_PROPERTY_STORAGE, out var salesLineValue))
                        this.SalesLine = salesLineValue.Raw == null ? null : Convert.ToInt64(salesLineValue.Raw);

                    if (record.TryGetValue(ReturnCredit.__TeaqlFields.REFUND_STATUS_PROPERTY_STORAGE, out var refundStatusValue))
                        this.RefundStatus = refundStatusValue.Raw == null ? null : Convert.ToInt64(refundStatusValue.Raw);

                    if (record.TryGetValue(ReturnCredit.__TeaqlFields.CREDIT_NUMBER_PROPERTY_STORAGE, out var creditNumberValue))
                        this.CreditNumber = creditNumberValue.Raw == null ? null : Convert.ToString(creditNumberValue.Raw);

                    if (record.TryGetValue(ReturnCredit.__TeaqlFields.CREDIT_DATE_PROPERTY_STORAGE, out var creditDateValue))
                        this.CreditDate = creditDateValue.Raw == null ? null : TeaqlDateTime(creditDateValue);

                    if (record.TryGetValue(ReturnCredit.__TeaqlFields.RETURNED_UNITS_PROPERTY_STORAGE, out var returnedUnitsValue))
                        this.ReturnedUnits = returnedUnitsValue.Raw == null ? null : Convert.ToInt64(returnedUnitsValue.Raw);

                    if (record.TryGetValue(ReturnCredit.__TeaqlFields.REFUND_MINOR_PROPERTY_STORAGE, out var refundMinorValue))
                        this.RefundMinor = refundMinorValue.Raw == null ? null : Convert.ToInt64(refundMinorValue.Raw);

                    if (record.TryGetValue(ReturnCredit.__TeaqlFields.RECOVERED_COST_MINOR_PROPERTY_STORAGE, out var recoveredCostMinorValue))
                        this.RecoveredCostMinor = recoveredCostMinorValue.Raw == null ? null : Convert.ToInt64(recoveredCostMinorValue.Raw);

                    if (record.TryGetValue(ReturnCredit.__TeaqlFields.CREATE_TIME_PROPERTY_STORAGE, out var createTimeValue))
                        this.CreateTime = createTimeValue.Raw == null ? null : TeaqlDateTime(createTimeValue);

                    if (record.TryGetValue(ReturnCredit.__TeaqlFields.UPDATE_TIME_PROPERTY_STORAGE, out var updateTimeValue))
                        this.UpdateTime = updateTimeValue.Raw == null ? null : TeaqlDateTime(updateTimeValue);


        }

        public InsertCommand ToInsertCommand()
        {
            var record = new Record();
                    if (Id.HasValue) record[ReturnCredit.__TeaqlFields.ID_PROPERTY_STORAGE] = new Value.I64Value(Id.Value);

                    if (SalesLine.HasValue) record[ReturnCredit.__TeaqlFields.SALES_LINE_PROPERTY_STORAGE] = new Value.I64Value(SalesLine.Value);

                    if (RefundStatus.HasValue) record[ReturnCredit.__TeaqlFields.REFUND_STATUS_PROPERTY_STORAGE] = new Value.I64Value(RefundStatus.Value);

                    if (CreditNumber != null) record[ReturnCredit.__TeaqlFields.CREDIT_NUMBER_PROPERTY_STORAGE] = new Value.TextValue(CreditNumber);

                    if (CreditDate.HasValue) record[ReturnCredit.__TeaqlFields.CREDIT_DATE_PROPERTY_STORAGE] = new Value.DateValue(CreditDate.Value);

                    if (ReturnedUnits.HasValue) record[ReturnCredit.__TeaqlFields.RETURNED_UNITS_PROPERTY_STORAGE] = new Value.I64Value(ReturnedUnits.Value);

                    if (RefundMinor.HasValue) record[ReturnCredit.__TeaqlFields.REFUND_MINOR_PROPERTY_STORAGE] = new Value.I64Value(RefundMinor.Value);

                    if (RecoveredCostMinor.HasValue) record[ReturnCredit.__TeaqlFields.RECOVERED_COST_MINOR_PROPERTY_STORAGE] = new Value.I64Value(RecoveredCostMinor.Value);

                    if (CreateTime.HasValue) record[ReturnCredit.__TeaqlFields.CREATE_TIME_PROPERTY_STORAGE] = new Value.TimestampValue(new DateTimeOffset(CreateTime.Value).ToUnixTimeMilliseconds());

                    if (UpdateTime.HasValue) record[ReturnCredit.__TeaqlFields.UPDATE_TIME_PROPERTY_STORAGE] = new Value.TimestampValue(new DateTimeOffset(UpdateTime.Value).ToUnixTimeMilliseconds());

                    if (Version.HasValue) record[ReturnCredit.__TeaqlFields.VERSION_PROPERTY_STORAGE] = new Value.I64Value(Version.Value);

            return new InsertCommand { Entity = "ReturnCredit", Values = record };
        }

        public UpdateCommand ToUpdateCommand()
        {
            var record = new Record();
                    if (SalesLine.HasValue) record[ReturnCredit.__TeaqlFields.SALES_LINE_PROPERTY_STORAGE] = new Value.I64Value(SalesLine.Value);

                    if (RefundStatus.HasValue) record[ReturnCredit.__TeaqlFields.REFUND_STATUS_PROPERTY_STORAGE] = new Value.I64Value(RefundStatus.Value);

                    if (CreditNumber != null) record[ReturnCredit.__TeaqlFields.CREDIT_NUMBER_PROPERTY_STORAGE] = new Value.TextValue(CreditNumber);

                    if (CreditDate.HasValue) record[ReturnCredit.__TeaqlFields.CREDIT_DATE_PROPERTY_STORAGE] = new Value.DateValue(CreditDate.Value);

                    if (ReturnedUnits.HasValue) record[ReturnCredit.__TeaqlFields.RETURNED_UNITS_PROPERTY_STORAGE] = new Value.I64Value(ReturnedUnits.Value);

                    if (RefundMinor.HasValue) record[ReturnCredit.__TeaqlFields.REFUND_MINOR_PROPERTY_STORAGE] = new Value.I64Value(RefundMinor.Value);

                    if (RecoveredCostMinor.HasValue) record[ReturnCredit.__TeaqlFields.RECOVERED_COST_MINOR_PROPERTY_STORAGE] = new Value.I64Value(RecoveredCostMinor.Value);

                    if (CreateTime.HasValue) record[ReturnCredit.__TeaqlFields.CREATE_TIME_PROPERTY_STORAGE] = new Value.TimestampValue(new DateTimeOffset(CreateTime.Value).ToUnixTimeMilliseconds());

                    if (UpdateTime.HasValue) record[ReturnCredit.__TeaqlFields.UPDATE_TIME_PROPERTY_STORAGE] = new Value.TimestampValue(new DateTimeOffset(UpdateTime.Value).ToUnixTimeMilliseconds());

                    if (Version.HasValue) record[ReturnCredit.__TeaqlFields.VERSION_PROPERTY_STORAGE] = new Value.I64Value(Version.Value);

            return new UpdateCommand { 
                Entity = "ReturnCredit", 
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
                Entity = "ReturnCredit",
                Id = new Value.I64Value(Id.Value),
                Version = new Value.I64Value(_entityRoot.OriginalVersion(TeaqlEntityKey()) ?? Version.Value)
            };
        }

        public SelectQuery ToSelectQuery()
        {
            return new SelectQuery("ReturnCredit");
        }

                public ReturnCredit UpdateId(long? value)
                {
                    this.Id = value;
                    MarkLoaded(ReturnCredit.__TeaqlFields.ID_PROPERTY_MEMBER);
                    _entityRoot.Set(TeaqlEntityKey(), ReturnCredit.__TeaqlFields.ID_PROPERTY_STORAGE, TeaqlValue(value));
                    return this;
                }

                public ReturnCredit UpdateSalesLine(long? value)
                {
                    if (this.SalesLine != value) this.SalesLineEntity = null;
                    this.SalesLine = value;
                    MarkLoaded(ReturnCredit.__TeaqlFields.SALES_LINE_PROPERTY_MEMBER);
                    _entityRoot.Set(TeaqlEntityKey(), ReturnCredit.__TeaqlFields.SALES_LINE_PROPERTY_STORAGE, TeaqlValue(value));
                    return this;
                }

                public ReturnCredit UpdateRefundStatus(long? value)
                {
                    if (this.RefundStatus != value) this.RefundStatusEntity = null;
                    this.RefundStatus = value;
                    MarkLoaded(ReturnCredit.__TeaqlFields.REFUND_STATUS_PROPERTY_MEMBER);
                    _entityRoot.Set(TeaqlEntityKey(), ReturnCredit.__TeaqlFields.REFUND_STATUS_PROPERTY_STORAGE, TeaqlValue(value));
                    return this;
                }

                public ReturnCredit UpdateCreditNumber(string value)
                {
                    this.CreditNumber = value;
                    MarkLoaded(ReturnCredit.__TeaqlFields.CREDIT_NUMBER_PROPERTY_MEMBER);
                    _entityRoot.Set(TeaqlEntityKey(), ReturnCredit.__TeaqlFields.CREDIT_NUMBER_PROPERTY_STORAGE, TeaqlValue(value));
                    return this;
                }

                public ReturnCredit UpdateCreditDate(DateTime? value)
                {
                    this.CreditDate = value;
                    MarkLoaded(ReturnCredit.__TeaqlFields.CREDIT_DATE_PROPERTY_MEMBER);
                    _entityRoot.Set(TeaqlEntityKey(), ReturnCredit.__TeaqlFields.CREDIT_DATE_PROPERTY_STORAGE, TeaqlValue(value));
                    return this;
                }

                public ReturnCredit UpdateReturnedUnits(long? value)
                {
                    this.ReturnedUnits = value;
                    MarkLoaded(ReturnCredit.__TeaqlFields.RETURNED_UNITS_PROPERTY_MEMBER);
                    _entityRoot.Set(TeaqlEntityKey(), ReturnCredit.__TeaqlFields.RETURNED_UNITS_PROPERTY_STORAGE, TeaqlValue(value));
                    return this;
                }

                public ReturnCredit UpdateRefundMinor(long? value)
                {
                    this.RefundMinor = value;
                    MarkLoaded(ReturnCredit.__TeaqlFields.REFUND_MINOR_PROPERTY_MEMBER);
                    _entityRoot.Set(TeaqlEntityKey(), ReturnCredit.__TeaqlFields.REFUND_MINOR_PROPERTY_STORAGE, TeaqlValue(value));
                    return this;
                }

                public ReturnCredit UpdateRecoveredCostMinor(long? value)
                {
                    this.RecoveredCostMinor = value;
                    MarkLoaded(ReturnCredit.__TeaqlFields.RECOVERED_COST_MINOR_PROPERTY_MEMBER);
                    _entityRoot.Set(TeaqlEntityKey(), ReturnCredit.__TeaqlFields.RECOVERED_COST_MINOR_PROPERTY_STORAGE, TeaqlValue(value));
                    return this;
                }

                public ReturnCredit UpdateCreateTime(DateTime? value)
                {
                    this.CreateTime = value;
                    MarkLoaded(ReturnCredit.__TeaqlFields.CREATE_TIME_PROPERTY_MEMBER);
                    _entityRoot.Set(TeaqlEntityKey(), ReturnCredit.__TeaqlFields.CREATE_TIME_PROPERTY_STORAGE, TeaqlValue(value));
                    return this;
                }

                public ReturnCredit UpdateUpdateTime(DateTime? value)
                {
                    this.UpdateTime = value;
                    MarkLoaded(ReturnCredit.__TeaqlFields.UPDATE_TIME_PROPERTY_MEMBER);
                    _entityRoot.Set(TeaqlEntityKey(), ReturnCredit.__TeaqlFields.UPDATE_TIME_PROPERTY_STORAGE, TeaqlValue(value));
                    return this;
                }

                public ReturnCredit UpdateVersion(long? value)
                {
                    this.Version = value;
                    MarkLoaded(ReturnCredit.__TeaqlFields.VERSION_PROPERTY_MEMBER);
                    _entityRoot.Set(TeaqlEntityKey(), ReturnCredit.__TeaqlFields.VERSION_PROPERTY_STORAGE, TeaqlValue(value));
                    return this;
                }
                public ReturnCredit UpdateSalesLine(SalesLine value)
                {
                    UpdateSalesLine(value?.Id);
                    this.SalesLineEntity = value;
                    return this;
                }


                public ReturnCredit UpdateSalesLineId(long? value)
                {
                    return UpdateSalesLine(value);
                }


                public ReturnCredit UpdateRefundStatus(RefundStatus value)
                {
                    UpdateRefundStatus(value?.Id);
                    this.RefundStatusEntity = value;
                    return this;
                }


                public ReturnCredit UpdateRefundStatusId(long? value)
                {
                    return UpdateRefundStatus(value);
                }
                public ReturnCredit UpdateRefundStatusToRequested()
                {
                    return UpdateRefundStatus(1001);
                }

                public ReturnCredit UpdateRefundStatusToSettled()
                {
                    return UpdateRefundStatus(1002);
                }

                public ReturnCredit UpdateRefundStatusToRejected()
                {
                    return UpdateRefundStatus(1003);
                }


    }
}