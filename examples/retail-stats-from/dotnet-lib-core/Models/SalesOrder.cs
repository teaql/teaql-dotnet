using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Threading;
using TeaQL.Core;

namespace Generated.Models
{

    public class SalesOrder : global::TeaQL.Runtime.IEntityJsonDocument
    {
        internal static class __TeaqlFields
        {
            internal const string ID_PROPERTY_MEMBER = "Id";
            internal const string ID_PROPERTY_QUERY = "id";
            internal const string ID_PROPERTY_STORAGE = "id";
            internal const string ID_PROPERTY_MODEL = "id";
            internal const string RETAIL_STORE_PROPERTY_MEMBER = "RetailStore";
            internal const string RETAIL_STORE_PROPERTY_QUERY = "retail_store";
            internal const string RETAIL_STORE_PROPERTY_STORAGE = "retail_store";
            internal const string RETAIL_STORE_PROPERTY_MODEL = "retail_store";
            internal const string MEMBER_ACCOUNT_PROPERTY_MEMBER = "MemberAccount";
            internal const string MEMBER_ACCOUNT_PROPERTY_QUERY = "member_account";
            internal const string MEMBER_ACCOUNT_PROPERTY_STORAGE = "member_account";
            internal const string MEMBER_ACCOUNT_PROPERTY_MODEL = "member_account";
            internal const string SALES_CHANNEL_PROPERTY_MEMBER = "SalesChannel";
            internal const string SALES_CHANNEL_PROPERTY_QUERY = "sales_channel";
            internal const string SALES_CHANNEL_PROPERTY_STORAGE = "sales_channel";
            internal const string SALES_CHANNEL_PROPERTY_MODEL = "sales_channel";
            internal const string ORDER_STATUS_PROPERTY_MEMBER = "OrderStatus";
            internal const string ORDER_STATUS_PROPERTY_QUERY = "order_status";
            internal const string ORDER_STATUS_PROPERTY_STORAGE = "order_status";
            internal const string ORDER_STATUS_PROPERTY_MODEL = "order_status";
            internal const string ORDER_NUMBER_PROPERTY_MEMBER = "OrderNumber";
            internal const string ORDER_NUMBER_PROPERTY_QUERY = "order_number";
            internal const string ORDER_NUMBER_PROPERTY_STORAGE = "order_number";
            internal const string ORDER_NUMBER_PROPERTY_MODEL = "order_number";
            internal const string BUSINESS_DATE_PROPERTY_MEMBER = "BusinessDate";
            internal const string BUSINESS_DATE_PROPERTY_QUERY = "business_date";
            internal const string BUSINESS_DATE_PROPERTY_STORAGE = "business_date";
            internal const string BUSINESS_DATE_PROPERTY_MODEL = "business_date";
            internal const string CURRENCY_CODE_PROPERTY_MEMBER = "CurrencyCode";
            internal const string CURRENCY_CODE_PROPERTY_QUERY = "currency_code";
            internal const string CURRENCY_CODE_PROPERTY_STORAGE = "currency_code";
            internal const string CURRENCY_CODE_PROPERTY_MODEL = "currency_code";
            internal const string TOTAL_MINOR_PROPERTY_MEMBER = "TotalMinor";
            internal const string TOTAL_MINOR_PROPERTY_QUERY = "total_minor";
            internal const string TOTAL_MINOR_PROPERTY_STORAGE = "total_minor";
            internal const string TOTAL_MINOR_PROPERTY_MODEL = "total_minor";
            internal const string COST_MINOR_PROPERTY_MEMBER = "CostMinor";
            internal const string COST_MINOR_PROPERTY_QUERY = "cost_minor";
            internal const string COST_MINOR_PROPERTY_STORAGE = "cost_minor";
            internal const string COST_MINOR_PROPERTY_MODEL = "cost_minor";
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

        internal static global::TeaQL.Runtime.EntityJsonSchema _teaqlJsonSchema { get; } = new global::TeaQL.Runtime.EntityJsonSchema("SalesOrder", new global::TeaQL.Runtime.EntityJsonField[] {
            new global::TeaQL.Runtime.EntityJsonField(SalesOrder.__TeaqlFields.ID_PROPERTY_MODEL, global::TeaQL.Runtime.EntityJsonKind.Id, SalesOrder.__TeaqlFields.ID_PROPERTY_STORAGE),
            new global::TeaQL.Runtime.EntityJsonField(SalesOrder.__TeaqlFields.RETAIL_STORE_PROPERTY_MODEL, global::TeaQL.Runtime.EntityJsonKind.Reference, SalesOrder.__TeaqlFields.RETAIL_STORE_PROPERTY_STORAGE, () => global::Generated.Models.RetailStore._teaqlJsonSchema),
            new global::TeaQL.Runtime.EntityJsonField(SalesOrder.__TeaqlFields.MEMBER_ACCOUNT_PROPERTY_MODEL, global::TeaQL.Runtime.EntityJsonKind.Reference, SalesOrder.__TeaqlFields.MEMBER_ACCOUNT_PROPERTY_STORAGE, () => global::Generated.Models.MemberAccount._teaqlJsonSchema),
            new global::TeaQL.Runtime.EntityJsonField(SalesOrder.__TeaqlFields.SALES_CHANNEL_PROPERTY_MODEL, global::TeaQL.Runtime.EntityJsonKind.Reference, SalesOrder.__TeaqlFields.SALES_CHANNEL_PROPERTY_STORAGE, () => global::Generated.Models.SalesChannel._teaqlJsonSchema),
            new global::TeaQL.Runtime.EntityJsonField(SalesOrder.__TeaqlFields.ORDER_STATUS_PROPERTY_MODEL, global::TeaQL.Runtime.EntityJsonKind.Reference, SalesOrder.__TeaqlFields.ORDER_STATUS_PROPERTY_STORAGE, () => global::Generated.Models.OrderStatus._teaqlJsonSchema),
            new global::TeaQL.Runtime.EntityJsonField(SalesOrder.__TeaqlFields.ORDER_NUMBER_PROPERTY_MODEL, global::TeaQL.Runtime.EntityJsonKind.Text, SalesOrder.__TeaqlFields.ORDER_NUMBER_PROPERTY_STORAGE),
            new global::TeaQL.Runtime.EntityJsonField(SalesOrder.__TeaqlFields.BUSINESS_DATE_PROPERTY_MODEL, global::TeaQL.Runtime.EntityJsonKind.Date, SalesOrder.__TeaqlFields.BUSINESS_DATE_PROPERTY_STORAGE),
            new global::TeaQL.Runtime.EntityJsonField(SalesOrder.__TeaqlFields.CURRENCY_CODE_PROPERTY_MODEL, global::TeaQL.Runtime.EntityJsonKind.Text, SalesOrder.__TeaqlFields.CURRENCY_CODE_PROPERTY_STORAGE),
            new global::TeaQL.Runtime.EntityJsonField(SalesOrder.__TeaqlFields.TOTAL_MINOR_PROPERTY_MODEL, global::TeaQL.Runtime.EntityJsonKind.Integer, SalesOrder.__TeaqlFields.TOTAL_MINOR_PROPERTY_STORAGE),
            new global::TeaQL.Runtime.EntityJsonField(SalesOrder.__TeaqlFields.COST_MINOR_PROPERTY_MODEL, global::TeaQL.Runtime.EntityJsonKind.Integer, SalesOrder.__TeaqlFields.COST_MINOR_PROPERTY_STORAGE),
            new global::TeaQL.Runtime.EntityJsonField(SalesOrder.__TeaqlFields.CREATE_TIME_PROPERTY_MODEL, global::TeaQL.Runtime.EntityJsonKind.DateTime, SalesOrder.__TeaqlFields.CREATE_TIME_PROPERTY_STORAGE),
            new global::TeaQL.Runtime.EntityJsonField(SalesOrder.__TeaqlFields.UPDATE_TIME_PROPERTY_MODEL, global::TeaQL.Runtime.EntityJsonKind.DateTime, SalesOrder.__TeaqlFields.UPDATE_TIME_PROPERTY_STORAGE),
            new global::TeaQL.Runtime.EntityJsonField(SalesOrder.__TeaqlFields.VERSION_PROPERTY_MODEL, global::TeaQL.Runtime.EntityJsonKind.Version, SalesOrder.__TeaqlFields.VERSION_PROPERTY_STORAGE),
            new global::TeaQL.Runtime.EntityJsonField("sales_line_list", global::TeaQL.Runtime.EntityJsonKind.Many, "SalesLineList", () => global::Generated.Models.SalesLine._teaqlJsonSchema)}, global::TeaQL.Runtime.JsonFieldNamingProfiles.Parse("camelCase"));

        global::TeaQL.Runtime.EntityJsonSchema global::TeaQL.Runtime.IEntityJsonDocument.EntityJsonSchema => _teaqlJsonSchema;
        DynamicPropertySnapshot global::TeaQL.Runtime.IEntityJsonDocument.QueryProperties => DynamicProperties;

        internal bool TeaqlHasPending() => _entityRoot.HasPending(TeaqlEntityKey());

        public string ToJson(global::TeaQL.Runtime.JsonFieldNamingProfile? profile = null) => _teaqlJsonSchema.Serialize(this, profile);

        public static SalesOrder FromJson(string payload, global::TeaQL.Runtime.JsonFieldNamingProfile? profile = null) =>
            FromRecord(_teaqlJsonSchema.Parse(payload, profile));

        IEnumerable<KeyValuePair<string, object?>> global::TeaQL.Runtime.IEntityJsonDocument.LoadedJsonFields()
        {
            if (IsLoaded(SalesOrder.__TeaqlFields.ID_PROPERTY_MEMBER))
            {
                yield return new KeyValuePair<string, object?>(SalesOrder.__TeaqlFields.ID_PROPERTY_STORAGE, Id);
            }
            if (IsLoaded(SalesOrder.__TeaqlFields.RETAIL_STORE_PROPERTY_MEMBER))
            {
                object? jsonRetailStore = IsLoaded("RetailStoreEntity") && RetailStoreEntity != null && RetailStoreEntity.Id == RetailStore
                    ? RetailStoreEntity : RetailStore;
                yield return new KeyValuePair<string, object?>(SalesOrder.__TeaqlFields.RETAIL_STORE_PROPERTY_STORAGE, jsonRetailStore);
            }
            if (IsLoaded(SalesOrder.__TeaqlFields.MEMBER_ACCOUNT_PROPERTY_MEMBER))
            {
                object? jsonMemberAccount = IsLoaded("MemberAccountEntity") && MemberAccountEntity != null && MemberAccountEntity.Id == MemberAccount
                    ? MemberAccountEntity : MemberAccount;
                yield return new KeyValuePair<string, object?>(SalesOrder.__TeaqlFields.MEMBER_ACCOUNT_PROPERTY_STORAGE, jsonMemberAccount);
            }
            if (IsLoaded(SalesOrder.__TeaqlFields.SALES_CHANNEL_PROPERTY_MEMBER))
            {
                object? jsonSalesChannel = IsLoaded("SalesChannelEntity") && SalesChannelEntity != null && SalesChannelEntity.Id == SalesChannel
                    ? SalesChannelEntity : SalesChannel;
                yield return new KeyValuePair<string, object?>(SalesOrder.__TeaqlFields.SALES_CHANNEL_PROPERTY_STORAGE, jsonSalesChannel);
            }
            if (IsLoaded(SalesOrder.__TeaqlFields.ORDER_STATUS_PROPERTY_MEMBER))
            {
                object? jsonOrderStatus = IsLoaded("OrderStatusEntity") && OrderStatusEntity != null && OrderStatusEntity.Id == OrderStatus
                    ? OrderStatusEntity : OrderStatus;
                yield return new KeyValuePair<string, object?>(SalesOrder.__TeaqlFields.ORDER_STATUS_PROPERTY_STORAGE, jsonOrderStatus);
            }
            if (IsLoaded(SalesOrder.__TeaqlFields.ORDER_NUMBER_PROPERTY_MEMBER))
            {
                yield return new KeyValuePair<string, object?>(SalesOrder.__TeaqlFields.ORDER_NUMBER_PROPERTY_STORAGE, OrderNumber);
            }
            if (IsLoaded(SalesOrder.__TeaqlFields.BUSINESS_DATE_PROPERTY_MEMBER))
            {
                yield return new KeyValuePair<string, object?>(SalesOrder.__TeaqlFields.BUSINESS_DATE_PROPERTY_STORAGE, BusinessDate);
            }
            if (IsLoaded(SalesOrder.__TeaqlFields.CURRENCY_CODE_PROPERTY_MEMBER))
            {
                yield return new KeyValuePair<string, object?>(SalesOrder.__TeaqlFields.CURRENCY_CODE_PROPERTY_STORAGE, CurrencyCode);
            }
            if (IsLoaded(SalesOrder.__TeaqlFields.TOTAL_MINOR_PROPERTY_MEMBER))
            {
                yield return new KeyValuePair<string, object?>(SalesOrder.__TeaqlFields.TOTAL_MINOR_PROPERTY_STORAGE, TotalMinor);
            }
            if (IsLoaded(SalesOrder.__TeaqlFields.COST_MINOR_PROPERTY_MEMBER))
            {
                yield return new KeyValuePair<string, object?>(SalesOrder.__TeaqlFields.COST_MINOR_PROPERTY_STORAGE, CostMinor);
            }
            if (IsLoaded(SalesOrder.__TeaqlFields.CREATE_TIME_PROPERTY_MEMBER))
            {
                yield return new KeyValuePair<string, object?>(SalesOrder.__TeaqlFields.CREATE_TIME_PROPERTY_STORAGE, CreateTime);
            }
            if (IsLoaded(SalesOrder.__TeaqlFields.UPDATE_TIME_PROPERTY_MEMBER))
            {
                yield return new KeyValuePair<string, object?>(SalesOrder.__TeaqlFields.UPDATE_TIME_PROPERTY_STORAGE, UpdateTime);
            }
            if (IsLoaded(SalesOrder.__TeaqlFields.VERSION_PROPERTY_MEMBER))
            {
                yield return new KeyValuePair<string, object?>(SalesOrder.__TeaqlFields.VERSION_PROPERTY_STORAGE, Version);
            }
            if (SalesLineList.IsLoaded || SalesLineList.Any(child => child.TeaqlHasPending()))
                yield return new KeyValuePair<string, object?>("SalesLineList", SalesLineList);
        }

        public DynamicPropertySnapshot DynamicProperties { get; private set; } = DynamicPropertySnapshot.Empty;
        private static long _teaqlTemporaryId;
        private EntityRoot _entityRoot = new EntityRoot();
        private LoadedScalarSnapshot _loadedSnapshot = new LoadedScalarSnapshot(new Record());
        private EntityCreationState _creationState;
        private long _ledgerId = -Interlocked.Increment(ref _teaqlTemporaryId);
        private bool _teaqlForceCreate;
        private EntityKey TeaqlEntityKey() => new EntityKey("SalesOrder", Id ?? _ledgerId);
        internal EntityRoot TeaqlMutationLedger => _entityRoot;
        internal bool TeaqlCreationIntent => _teaqlForceCreate || _entityRoot.IsNew(TeaqlEntityKey());
        internal bool TeaqlHasPendingGraph(HashSet<object> visited)
        {
            if (!visited.Add(this)) return false;
            if (TeaqlCreationIntent || _markedForDeletion || _entityRoot.HasPending(TeaqlEntityKey())) return true;
            foreach (var child in SalesLineList)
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
            foreach (var child in SalesLineList)
                if (child.TeaqlHasPendingGraph(visited))
                    throw new CheckException(new[] { new CheckResult { RuleId = "invalid_deletion_state", EntityType = "SalesOrder", Location = ObjectLocation.Property("id"), Message = "Cancelled new entity has pending descendants; explicit resolution is required" } });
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
            foreach (var child in SalesLineList) child.AttachRoot(root, hydration);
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
        private SalesOrder() { _creationState = EntityCreationState.Hydrated; }
        internal static SalesOrder TeaqlNewWithReservedId(long value)
        {
            EntityCreation.RequireReserved(EntityCreationState.Reserved, value);
            var entity = new SalesOrder();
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
                public long? RetailStore { get; set; }
                public long? MemberAccount { get; set; }
                public long? SalesChannel { get; set; }
                public long? OrderStatus { get; set; }
                public string? OrderNumber { get; set; }
                public DateTime? BusinessDate { get; set; }
                public string? CurrencyCode { get; set; }
                public long? TotalMinor { get; set; }
                public long? CostMinor { get; set; }
                public DateTime? CreateTime { get; set; }
                public DateTime? UpdateTime { get; set; }
                public long? Version { get; set; }
                public RetailStore? RetailStoreEntity { get; set; }
                public MemberAccount? MemberAccountEntity { get; set; }
                public SalesChannel? SalesChannelEntity { get; set; }
                public OrderStatus? OrderStatusEntity { get; set; }
                public SmartList<SalesLine> SalesLineList { get; } = SmartList<SalesLine>.Empty();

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
        internal static SalesOrder TeaqlNewWithFixedId(long value)
        {
            return TeaqlNewWithReservedId(value);
        }

        public SalesOrder MarkLoaded(params string[] fields)
        {
            foreach (var field in fields) _loadedFields.Add(field);
            return this;
        }

        public SalesOrder MarkLoadedOnly(params string[] fields)
        {
            _fullyLoaded = false;
            _loadedFields = new HashSet<string>(fields, StringComparer.OrdinalIgnoreCase);
            return this;
        }

        public SalesOrder AuditAs(string comment)
        {
            _comment = new MutationIntent(comment).Comment;
            return this;
        }

        public SalesOrder MarkForDeletion()
        {
            _markedForDeletion = true;
            _entityRoot.MarkAsDeleted(TeaqlEntityKey());
            return this;
        }

        public static SalesOrder Refer(long id)
        {
            var entity = new SalesOrder();
            entity._entityRoot.ClearEntity(entity.TeaqlEntityKey());
            entity.Id = id;
            return entity.MarkLoadedOnly("Id");
        }

        public static SalesOrder FromRecord(Record record)
        {
            var entity = new SalesOrder().MarkLoadedOnly();
            entity._entityRoot.ClearEntity(entity.TeaqlEntityKey());
                    if (record.TryGetValue(SalesOrder.__TeaqlFields.ID_PROPERTY_STORAGE, out var idValue))
                    {
                        entity.MarkLoaded(SalesOrder.__TeaqlFields.ID_PROPERTY_MEMBER);
                        if (idValue.Raw != null)
                            entity.Id = Convert.ToInt64(idValue.Raw);
                    }
                    if (record.TryGetValue(SalesOrder.__TeaqlFields.RETAIL_STORE_PROPERTY_MEMBER, out var retailStoreValue)
                        || record.TryGetValue(SalesOrder.__TeaqlFields.RETAIL_STORE_PROPERTY_STORAGE, out retailStoreValue))
                    {
                        entity.MarkLoaded(SalesOrder.__TeaqlFields.RETAIL_STORE_PROPERTY_MEMBER);
                        if (retailStoreValue.Raw is Record retailStoreRow)
                        {
                            entity.RetailStoreEntity = global::Generated.Models.RetailStore.FromRecord(retailStoreRow);
                            entity.RetailStore = entity.RetailStoreEntity.Id;
                            entity.MarkLoaded("RetailStoreEntity");
                        }
                        else if (retailStoreValue.Raw is IEnumerable<Record> retailStoreRows)
                        {
                            foreach (var row in retailStoreRows)
                            {
                                entity.RetailStoreEntity = global::Generated.Models.RetailStore.FromRecord(row);
                                entity.RetailStore = entity.RetailStoreEntity.Id;
                                entity.MarkLoaded("RetailStoreEntity");
                                break;
                            }
                        }
                        else if (retailStoreValue.Raw == null)
                            entity.MarkLoaded("RetailStoreEntity");
                        else if (retailStoreValue.Raw != null)
                            entity.RetailStore = Convert.ToInt64(retailStoreValue.Raw);
                    }
                    if (record.TryGetValue(SalesOrder.__TeaqlFields.MEMBER_ACCOUNT_PROPERTY_MEMBER, out var memberAccountValue)
                        || record.TryGetValue(SalesOrder.__TeaqlFields.MEMBER_ACCOUNT_PROPERTY_STORAGE, out memberAccountValue))
                    {
                        entity.MarkLoaded(SalesOrder.__TeaqlFields.MEMBER_ACCOUNT_PROPERTY_MEMBER);
                        if (memberAccountValue.Raw is Record memberAccountRow)
                        {
                            entity.MemberAccountEntity = global::Generated.Models.MemberAccount.FromRecord(memberAccountRow);
                            entity.MemberAccount = entity.MemberAccountEntity.Id;
                            entity.MarkLoaded("MemberAccountEntity");
                        }
                        else if (memberAccountValue.Raw is IEnumerable<Record> memberAccountRows)
                        {
                            foreach (var row in memberAccountRows)
                            {
                                entity.MemberAccountEntity = global::Generated.Models.MemberAccount.FromRecord(row);
                                entity.MemberAccount = entity.MemberAccountEntity.Id;
                                entity.MarkLoaded("MemberAccountEntity");
                                break;
                            }
                        }
                        else if (memberAccountValue.Raw == null)
                            entity.MarkLoaded("MemberAccountEntity");
                        else if (memberAccountValue.Raw != null)
                            entity.MemberAccount = Convert.ToInt64(memberAccountValue.Raw);
                    }
                    if (record.TryGetValue(SalesOrder.__TeaqlFields.SALES_CHANNEL_PROPERTY_MEMBER, out var salesChannelValue)
                        || record.TryGetValue(SalesOrder.__TeaqlFields.SALES_CHANNEL_PROPERTY_STORAGE, out salesChannelValue))
                    {
                        entity.MarkLoaded(SalesOrder.__TeaqlFields.SALES_CHANNEL_PROPERTY_MEMBER);
                        if (salesChannelValue.Raw is Record salesChannelRow)
                        {
                            entity.SalesChannelEntity = global::Generated.Models.SalesChannel.FromRecord(salesChannelRow);
                            entity.SalesChannel = entity.SalesChannelEntity.Id;
                            entity.MarkLoaded("SalesChannelEntity");
                        }
                        else if (salesChannelValue.Raw is IEnumerable<Record> salesChannelRows)
                        {
                            foreach (var row in salesChannelRows)
                            {
                                entity.SalesChannelEntity = global::Generated.Models.SalesChannel.FromRecord(row);
                                entity.SalesChannel = entity.SalesChannelEntity.Id;
                                entity.MarkLoaded("SalesChannelEntity");
                                break;
                            }
                        }
                        else if (salesChannelValue.Raw == null)
                            entity.MarkLoaded("SalesChannelEntity");
                        else if (salesChannelValue.Raw != null)
                            entity.SalesChannel = Convert.ToInt64(salesChannelValue.Raw);
                    }
                    if (record.TryGetValue(SalesOrder.__TeaqlFields.ORDER_STATUS_PROPERTY_MEMBER, out var orderStatusValue)
                        || record.TryGetValue(SalesOrder.__TeaqlFields.ORDER_STATUS_PROPERTY_STORAGE, out orderStatusValue))
                    {
                        entity.MarkLoaded(SalesOrder.__TeaqlFields.ORDER_STATUS_PROPERTY_MEMBER);
                        if (orderStatusValue.Raw is Record orderStatusRow)
                        {
                            entity.OrderStatusEntity = global::Generated.Models.OrderStatus.FromRecord(orderStatusRow);
                            entity.OrderStatus = entity.OrderStatusEntity.Id;
                            entity.MarkLoaded("OrderStatusEntity");
                        }
                        else if (orderStatusValue.Raw is IEnumerable<Record> orderStatusRows)
                        {
                            foreach (var row in orderStatusRows)
                            {
                                entity.OrderStatusEntity = global::Generated.Models.OrderStatus.FromRecord(row);
                                entity.OrderStatus = entity.OrderStatusEntity.Id;
                                entity.MarkLoaded("OrderStatusEntity");
                                break;
                            }
                        }
                        else if (orderStatusValue.Raw == null)
                            entity.MarkLoaded("OrderStatusEntity");
                        else if (orderStatusValue.Raw != null)
                            entity.OrderStatus = Convert.ToInt64(orderStatusValue.Raw);
                    }
                    if (record.TryGetValue(SalesOrder.__TeaqlFields.ORDER_NUMBER_PROPERTY_STORAGE, out var orderNumberValue))
                    {
                        entity.MarkLoaded(SalesOrder.__TeaqlFields.ORDER_NUMBER_PROPERTY_MEMBER);
                        if (orderNumberValue.Raw != null)
                            entity.OrderNumber = Convert.ToString(orderNumberValue.Raw);
                    }
                    if (record.TryGetValue(SalesOrder.__TeaqlFields.BUSINESS_DATE_PROPERTY_STORAGE, out var businessDateValue))
                    {
                        entity.MarkLoaded(SalesOrder.__TeaqlFields.BUSINESS_DATE_PROPERTY_MEMBER);
                        if (businessDateValue.Raw != null)
                            entity.BusinessDate = TeaqlDateTime(businessDateValue);
                    }
                    if (record.TryGetValue(SalesOrder.__TeaqlFields.CURRENCY_CODE_PROPERTY_STORAGE, out var currencyCodeValue))
                    {
                        entity.MarkLoaded(SalesOrder.__TeaqlFields.CURRENCY_CODE_PROPERTY_MEMBER);
                        if (currencyCodeValue.Raw != null)
                            entity.CurrencyCode = Convert.ToString(currencyCodeValue.Raw);
                    }
                    if (record.TryGetValue(SalesOrder.__TeaqlFields.TOTAL_MINOR_PROPERTY_STORAGE, out var totalMinorValue))
                    {
                        entity.MarkLoaded(SalesOrder.__TeaqlFields.TOTAL_MINOR_PROPERTY_MEMBER);
                        if (totalMinorValue.Raw != null)
                            entity.TotalMinor = Convert.ToInt64(totalMinorValue.Raw);
                    }
                    if (record.TryGetValue(SalesOrder.__TeaqlFields.COST_MINOR_PROPERTY_STORAGE, out var costMinorValue))
                    {
                        entity.MarkLoaded(SalesOrder.__TeaqlFields.COST_MINOR_PROPERTY_MEMBER);
                        if (costMinorValue.Raw != null)
                            entity.CostMinor = Convert.ToInt64(costMinorValue.Raw);
                    }
                    if (record.TryGetValue(SalesOrder.__TeaqlFields.CREATE_TIME_PROPERTY_STORAGE, out var createTimeValue))
                    {
                        entity.MarkLoaded(SalesOrder.__TeaqlFields.CREATE_TIME_PROPERTY_MEMBER);
                        if (createTimeValue.Raw != null)
                            entity.CreateTime = TeaqlDateTime(createTimeValue);
                    }
                    if (record.TryGetValue(SalesOrder.__TeaqlFields.UPDATE_TIME_PROPERTY_STORAGE, out var updateTimeValue))
                    {
                        entity.MarkLoaded(SalesOrder.__TeaqlFields.UPDATE_TIME_PROPERTY_MEMBER);
                        if (updateTimeValue.Raw != null)
                            entity.UpdateTime = TeaqlDateTime(updateTimeValue);
                    }
                    if (record.TryGetValue(SalesOrder.__TeaqlFields.VERSION_PROPERTY_STORAGE, out var versionValue))
                    {
                        entity.MarkLoaded(SalesOrder.__TeaqlFields.VERSION_PROPERTY_MEMBER);
                        if (versionValue.Raw != null)
                            entity.Version = Convert.ToInt64(versionValue.Raw);
                    }
                        if (record.TryGetValue("SalesLineList", out var salesLineListValue))
                        {
                            entity.MarkLoaded("SalesLineList");
                            entity.SalesLineList.IsLoaded = true;
                            if (salesLineListValue is Value.ListValue rows)
                            {
                                if (rows.Values is SmartList<Value> carrier)
                                    entity.SalesLineList.Facets = carrier.Facets;
                                foreach (var row in rows.Values.OfType<Value.ObjectValue>())
                                    entity.SalesLineList.Add(global::Generated.Models.SalesLine.FromRecord(row.Value));
                            }
                        }
            entity.DynamicProperties = DynamicPropertySnapshot.Capture(record, new[] {
                SalesOrder.__TeaqlFields.ID_PROPERTY_QUERY, SalesOrder.__TeaqlFields.RETAIL_STORE_PROPERTY_QUERY, SalesOrder.__TeaqlFields.MEMBER_ACCOUNT_PROPERTY_QUERY, SalesOrder.__TeaqlFields.SALES_CHANNEL_PROPERTY_QUERY, SalesOrder.__TeaqlFields.ORDER_STATUS_PROPERTY_QUERY, SalesOrder.__TeaqlFields.ORDER_NUMBER_PROPERTY_QUERY, SalesOrder.__TeaqlFields.BUSINESS_DATE_PROPERTY_QUERY, SalesOrder.__TeaqlFields.CURRENCY_CODE_PROPERTY_QUERY, SalesOrder.__TeaqlFields.TOTAL_MINOR_PROPERTY_QUERY, SalesOrder.__TeaqlFields.COST_MINOR_PROPERTY_QUERY, SalesOrder.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, SalesOrder.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, SalesOrder.__TeaqlFields.VERSION_PROPERTY_QUERY,
                SalesOrder.__TeaqlFields.ID_PROPERTY_MEMBER, SalesOrder.__TeaqlFields.RETAIL_STORE_PROPERTY_MEMBER, SalesOrder.__TeaqlFields.MEMBER_ACCOUNT_PROPERTY_MEMBER, SalesOrder.__TeaqlFields.SALES_CHANNEL_PROPERTY_MEMBER, SalesOrder.__TeaqlFields.ORDER_STATUS_PROPERTY_MEMBER, SalesOrder.__TeaqlFields.ORDER_NUMBER_PROPERTY_MEMBER, SalesOrder.__TeaqlFields.BUSINESS_DATE_PROPERTY_MEMBER, SalesOrder.__TeaqlFields.CURRENCY_CODE_PROPERTY_MEMBER, SalesOrder.__TeaqlFields.TOTAL_MINOR_PROPERTY_MEMBER, SalesOrder.__TeaqlFields.COST_MINOR_PROPERTY_MEMBER, SalesOrder.__TeaqlFields.CREATE_TIME_PROPERTY_MEMBER, SalesOrder.__TeaqlFields.UPDATE_TIME_PROPERTY_MEMBER, SalesOrder.__TeaqlFields.VERSION_PROPERTY_MEMBER,
                "SalesLineList"
            });
            entity._ledgerId = entity.Id ?? entity._ledgerId;
            entity._entityRoot.MarkAsPersisted(entity.TeaqlEntityKey());
            if (entity.Version.HasValue) entity._entityRoot.SetOriginalVersion(entity.TeaqlEntityKey(), entity.Version.Value);
            entity._loadedSnapshot = entity.TeaqlScalarSnapshot();
            return entity;
        }

        internal static SalesOrder FromRecord(Record record, EntityRoot root)
        {
            var entity = FromRecord(record);
            entity.AttachRoot(root, hydration: true);
            return entity;
        }

        public async global::System.Threading.Tasks.Task<SalesOrder> SaveAsync(UserContext context)
        {
            return await context.ExecuteGraphSaveAsync(_comment!, async graph =>
            {
                if (TeaqlIsCancelledNew()) throw new InvalidOperationException("Cannot save a cancelled new root");
                TeaqlValidateCreationGraph(new HashSet<object>(ReferenceEqualityComparer.Instance));
                graph.DeclareRootEntity("SalesOrder");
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
            foreach (var child in SalesLineList)
                child.TeaqlValidateCreationGraph(visited,
                    (child.TeaqlCreationIntent || child.IsLoaded("SalesOrder")) && child.SalesOrder != Id);
        }

        internal void TeaqlPrepareInputGraph(UserContext context, GraphMutationSession graph)
        {
            graph.RequireKnownOutcome(this, _entityRoot);
            if (!graph.VisitEntity(this, global::TeaQL.Runtime.GraphMutationTraversal.Prepare)) return;
            if (TeaqlIsCancelledNew()) return;
            graph.DiscardRestoredFields("SalesOrder", _entityRoot, TeaqlEntityKey(), _loadedSnapshot);
            var creating = TeaqlCreationIntent;
            var changed = creating || _markedForDeletion || _entityRoot.HasPending(TeaqlEntityKey());
            EntityCreation.RequireMutation(_creationState, Id, creating, changed, _loadedSnapshot);
            if (changed)
            {
            if (!creating && !_markedForDeletion)
            {
                if (!IsLoaded(SalesOrder.__TeaqlFields.ID_PROPERTY_MEMBER))
                    throw new CheckException(new[] { new CheckResult { RuleId = "invalid_type", EntityType = "SalesOrder", Location = ObjectLocation.Property(SalesOrder.__TeaqlFields.ID_PROPERTY_MODEL), Message = "Mutation requires a fully loaded entity" } });
                if (!IsLoaded(SalesOrder.__TeaqlFields.RETAIL_STORE_PROPERTY_MEMBER))
                    throw new CheckException(new[] { new CheckResult { RuleId = "invalid_type", EntityType = "SalesOrder", Location = ObjectLocation.Property(SalesOrder.__TeaqlFields.RETAIL_STORE_PROPERTY_MODEL), Message = "Mutation requires a fully loaded entity" } });
                if (!IsLoaded(SalesOrder.__TeaqlFields.MEMBER_ACCOUNT_PROPERTY_MEMBER))
                    throw new CheckException(new[] { new CheckResult { RuleId = "invalid_type", EntityType = "SalesOrder", Location = ObjectLocation.Property(SalesOrder.__TeaqlFields.MEMBER_ACCOUNT_PROPERTY_MODEL), Message = "Mutation requires a fully loaded entity" } });
                if (!IsLoaded(SalesOrder.__TeaqlFields.SALES_CHANNEL_PROPERTY_MEMBER))
                    throw new CheckException(new[] { new CheckResult { RuleId = "invalid_type", EntityType = "SalesOrder", Location = ObjectLocation.Property(SalesOrder.__TeaqlFields.SALES_CHANNEL_PROPERTY_MODEL), Message = "Mutation requires a fully loaded entity" } });
                if (!IsLoaded(SalesOrder.__TeaqlFields.ORDER_STATUS_PROPERTY_MEMBER))
                    throw new CheckException(new[] { new CheckResult { RuleId = "invalid_type", EntityType = "SalesOrder", Location = ObjectLocation.Property(SalesOrder.__TeaqlFields.ORDER_STATUS_PROPERTY_MODEL), Message = "Mutation requires a fully loaded entity" } });
                if (!IsLoaded(SalesOrder.__TeaqlFields.ORDER_NUMBER_PROPERTY_MEMBER))
                    throw new CheckException(new[] { new CheckResult { RuleId = "invalid_type", EntityType = "SalesOrder", Location = ObjectLocation.Property(SalesOrder.__TeaqlFields.ORDER_NUMBER_PROPERTY_MODEL), Message = "Mutation requires a fully loaded entity" } });
                if (!IsLoaded(SalesOrder.__TeaqlFields.BUSINESS_DATE_PROPERTY_MEMBER))
                    throw new CheckException(new[] { new CheckResult { RuleId = "invalid_type", EntityType = "SalesOrder", Location = ObjectLocation.Property(SalesOrder.__TeaqlFields.BUSINESS_DATE_PROPERTY_MODEL), Message = "Mutation requires a fully loaded entity" } });
                if (!IsLoaded(SalesOrder.__TeaqlFields.CURRENCY_CODE_PROPERTY_MEMBER))
                    throw new CheckException(new[] { new CheckResult { RuleId = "invalid_type", EntityType = "SalesOrder", Location = ObjectLocation.Property(SalesOrder.__TeaqlFields.CURRENCY_CODE_PROPERTY_MODEL), Message = "Mutation requires a fully loaded entity" } });
                if (!IsLoaded(SalesOrder.__TeaqlFields.TOTAL_MINOR_PROPERTY_MEMBER))
                    throw new CheckException(new[] { new CheckResult { RuleId = "invalid_type", EntityType = "SalesOrder", Location = ObjectLocation.Property(SalesOrder.__TeaqlFields.TOTAL_MINOR_PROPERTY_MODEL), Message = "Mutation requires a fully loaded entity" } });
                if (!IsLoaded(SalesOrder.__TeaqlFields.COST_MINOR_PROPERTY_MEMBER))
                    throw new CheckException(new[] { new CheckResult { RuleId = "invalid_type", EntityType = "SalesOrder", Location = ObjectLocation.Property(SalesOrder.__TeaqlFields.COST_MINOR_PROPERTY_MODEL), Message = "Mutation requires a fully loaded entity" } });
                if (!IsLoaded(SalesOrder.__TeaqlFields.CREATE_TIME_PROPERTY_MEMBER))
                    throw new CheckException(new[] { new CheckResult { RuleId = "invalid_type", EntityType = "SalesOrder", Location = ObjectLocation.Property(SalesOrder.__TeaqlFields.CREATE_TIME_PROPERTY_MODEL), Message = "Mutation requires a fully loaded entity" } });
                if (!IsLoaded(SalesOrder.__TeaqlFields.UPDATE_TIME_PROPERTY_MEMBER))
                    throw new CheckException(new[] { new CheckResult { RuleId = "invalid_type", EntityType = "SalesOrder", Location = ObjectLocation.Property(SalesOrder.__TeaqlFields.UPDATE_TIME_PROPERTY_MODEL), Message = "Mutation requires a fully loaded entity" } });
                if (!IsLoaded(SalesOrder.__TeaqlFields.VERSION_PROPERTY_MEMBER))
                    throw new CheckException(new[] { new CheckResult { RuleId = "invalid_type", EntityType = "SalesOrder", Location = ObjectLocation.Property(SalesOrder.__TeaqlFields.VERSION_PROPERTY_MODEL), Message = "Mutation requires a fully loaded entity" } });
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
            for (var index = 0; index < SalesLineList.Count; index++)
            {
                var child = SalesLineList[index];
                if (child.TeaqlIsCancelledNew())
                {
                    child.TeaqlPrepareInputGraph(context, graph);
                    continue;
                }
                child.AttachRoot(_entityRoot);
                if ((child.TeaqlCreationIntent || child.IsLoaded("SalesOrder")) && child.SalesOrder != Id) child.UpdateSalesOrderId(Id);
                try { child.TeaqlPrepareInputGraph(context, graph); }
                catch (CheckException error)
                {
                    var prefix = ObjectLocation.Property("sales_line_list").Index(index);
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
            for (var index = 0; index < SalesLineList.Count; index++)
            {
                try { SalesLineList[index].TeaqlPreflightGraph(context, graph); }
                catch (CheckException error)
                {
                    var prefix = ObjectLocation.Property("sales_line_list").Index(index);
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
            var teaqlOriginalId = this.Id;
            var teaqlOriginalRetailStore = this.RetailStore;
            var teaqlOriginalMemberAccount = this.MemberAccount;
            var teaqlOriginalSalesChannel = this.SalesChannel;
            var teaqlOriginalOrderStatus = this.OrderStatus;
            var teaqlOriginalOrderNumber = this.OrderNumber;
            var teaqlOriginalBusinessDate = this.BusinessDate;
            var teaqlOriginalCurrencyCode = this.CurrencyCode;
            var teaqlOriginalTotalMinor = this.TotalMinor;
            var teaqlOriginalCostMinor = this.CostMinor;
            var teaqlOriginalCreateTime = this.CreateTime;
            var teaqlOriginalUpdateTime = this.UpdateTime;
            var teaqlOriginalVersion = this.Version;
            graph.AfterRollback(() =>
            {
                var currentKey = TeaqlEntityKey();
                var later = restoreLedger != null ? _entityRoot.Change(currentKey) : null;
                var laterDeleted = restoreLedger != null && _entityRoot.IsDeleted(currentKey);
                if (later?.ContainsKey(SalesOrder.__TeaqlFields.RETAIL_STORE_PROPERTY_MODEL) == true && _loadedFields.Contains(SalesOrder.__TeaqlFields.RETAIL_STORE_PROPERTY_MEMBER))
                {
                    teaqlOriginalRetailStore = this.RetailStore;
                    teaqlOriginalLoadedFields.Add(SalesOrder.__TeaqlFields.RETAIL_STORE_PROPERTY_MEMBER);
                }
                if (later?.ContainsKey(SalesOrder.__TeaqlFields.MEMBER_ACCOUNT_PROPERTY_MODEL) == true && _loadedFields.Contains(SalesOrder.__TeaqlFields.MEMBER_ACCOUNT_PROPERTY_MEMBER))
                {
                    teaqlOriginalMemberAccount = this.MemberAccount;
                    teaqlOriginalLoadedFields.Add(SalesOrder.__TeaqlFields.MEMBER_ACCOUNT_PROPERTY_MEMBER);
                }
                if (later?.ContainsKey(SalesOrder.__TeaqlFields.SALES_CHANNEL_PROPERTY_MODEL) == true && _loadedFields.Contains(SalesOrder.__TeaqlFields.SALES_CHANNEL_PROPERTY_MEMBER))
                {
                    teaqlOriginalSalesChannel = this.SalesChannel;
                    teaqlOriginalLoadedFields.Add(SalesOrder.__TeaqlFields.SALES_CHANNEL_PROPERTY_MEMBER);
                }
                if (later?.ContainsKey(SalesOrder.__TeaqlFields.ORDER_STATUS_PROPERTY_MODEL) == true && _loadedFields.Contains(SalesOrder.__TeaqlFields.ORDER_STATUS_PROPERTY_MEMBER))
                {
                    teaqlOriginalOrderStatus = this.OrderStatus;
                    teaqlOriginalLoadedFields.Add(SalesOrder.__TeaqlFields.ORDER_STATUS_PROPERTY_MEMBER);
                }
                if (later?.ContainsKey(SalesOrder.__TeaqlFields.ORDER_NUMBER_PROPERTY_MODEL) == true && _loadedFields.Contains(SalesOrder.__TeaqlFields.ORDER_NUMBER_PROPERTY_MEMBER))
                {
                    teaqlOriginalOrderNumber = this.OrderNumber;
                    teaqlOriginalLoadedFields.Add(SalesOrder.__TeaqlFields.ORDER_NUMBER_PROPERTY_MEMBER);
                }
                if (later?.ContainsKey(SalesOrder.__TeaqlFields.BUSINESS_DATE_PROPERTY_MODEL) == true && _loadedFields.Contains(SalesOrder.__TeaqlFields.BUSINESS_DATE_PROPERTY_MEMBER))
                {
                    teaqlOriginalBusinessDate = this.BusinessDate;
                    teaqlOriginalLoadedFields.Add(SalesOrder.__TeaqlFields.BUSINESS_DATE_PROPERTY_MEMBER);
                }
                if (later?.ContainsKey(SalesOrder.__TeaqlFields.CURRENCY_CODE_PROPERTY_MODEL) == true && _loadedFields.Contains(SalesOrder.__TeaqlFields.CURRENCY_CODE_PROPERTY_MEMBER))
                {
                    teaqlOriginalCurrencyCode = this.CurrencyCode;
                    teaqlOriginalLoadedFields.Add(SalesOrder.__TeaqlFields.CURRENCY_CODE_PROPERTY_MEMBER);
                }
                if (later?.ContainsKey(SalesOrder.__TeaqlFields.TOTAL_MINOR_PROPERTY_MODEL) == true && _loadedFields.Contains(SalesOrder.__TeaqlFields.TOTAL_MINOR_PROPERTY_MEMBER))
                {
                    teaqlOriginalTotalMinor = this.TotalMinor;
                    teaqlOriginalLoadedFields.Add(SalesOrder.__TeaqlFields.TOTAL_MINOR_PROPERTY_MEMBER);
                }
                if (later?.ContainsKey(SalesOrder.__TeaqlFields.COST_MINOR_PROPERTY_MODEL) == true && _loadedFields.Contains(SalesOrder.__TeaqlFields.COST_MINOR_PROPERTY_MEMBER))
                {
                    teaqlOriginalCostMinor = this.CostMinor;
                    teaqlOriginalLoadedFields.Add(SalesOrder.__TeaqlFields.COST_MINOR_PROPERTY_MEMBER);
                }
                if (later?.ContainsKey(SalesOrder.__TeaqlFields.CREATE_TIME_PROPERTY_MODEL) == true && _loadedFields.Contains(SalesOrder.__TeaqlFields.CREATE_TIME_PROPERTY_MEMBER))
                {
                    teaqlOriginalCreateTime = this.CreateTime;
                    teaqlOriginalLoadedFields.Add(SalesOrder.__TeaqlFields.CREATE_TIME_PROPERTY_MEMBER);
                }
                if (later?.ContainsKey(SalesOrder.__TeaqlFields.UPDATE_TIME_PROPERTY_MODEL) == true && _loadedFields.Contains(SalesOrder.__TeaqlFields.UPDATE_TIME_PROPERTY_MEMBER))
                {
                    teaqlOriginalUpdateTime = this.UpdateTime;
                    teaqlOriginalLoadedFields.Add(SalesOrder.__TeaqlFields.UPDATE_TIME_PROPERTY_MEMBER);
                }

                this.Id = teaqlOriginalId;
                this.RetailStore = teaqlOriginalRetailStore;
                this.MemberAccount = teaqlOriginalMemberAccount;
                this.SalesChannel = teaqlOriginalSalesChannel;
                this.OrderStatus = teaqlOriginalOrderStatus;
                this.OrderNumber = teaqlOriginalOrderNumber;
                this.BusinessDate = teaqlOriginalBusinessDate;
                this.CurrencyCode = teaqlOriginalCurrencyCode;
                this.TotalMinor = teaqlOriginalTotalMinor;
                this.CostMinor = teaqlOriginalCostMinor;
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
            foreach (var child in SalesLineList) await child.TeaqlReserveGraphIdentitiesAsync(graph);
            await global::System.Threading.Tasks.Task.CompletedTask;
        }

        internal async global::System.Threading.Tasks.Task<SalesOrder> TeaqlSaveWithinGraphAsync(UserContext context,
            GraphMutationSession graph, MutationTraceScope? parentScope = null)
        {
            if (!graph.VisitEntity(this, global::TeaQL.Runtime.GraphMutationTraversal.Write)) return this;
            if (TeaqlIsCancelledNew()) return this;
            var creating = TeaqlCreationIntent;
            if (!creating && !_markedForDeletion && !_entityRoot.HasPending(TeaqlEntityKey()))
            {
                var cleanScope = graph.Scope("SalesOrder",
                    Id.HasValue ? checked((ulong)Id.Value) : null, _comment, parentScope);
                await TeaqlSaveChildrenAsync(context, graph, cleanScope);
                return this;
            }
            var scope = graph.Scope("SalesOrder",
                Id.HasValue ? checked((ulong)Id.Value) : null, _comment, parentScope);
            var mutationResult = await graph.MutatePreparedAsync(this, scope);
            if (mutationResult.PersistedRecord == null)
                throw new InvalidOperationException("Mutation provider did not return authoritative persisted state for SalesOrder");
            var saved = FromRecord(mutationResult.PersistedRecord);
            var committedSnapshot = saved._loadedSnapshot;
            graph.AcceptSavedState(() => _loadedSnapshot = committedSnapshot);
            var oldKey = TeaqlEntityKey();
            this.Id = saved.Id;
            this.RetailStore = saved.RetailStore;
            this.MemberAccount = saved.MemberAccount;
            this.SalesChannel = saved.SalesChannel;
            this.OrderStatus = saved.OrderStatus;
            this.OrderNumber = saved.OrderNumber;
            this.BusinessDate = saved.BusinessDate;
            this.CurrencyCode = saved.CurrencyCode;
            this.TotalMinor = saved.TotalMinor;
            this.CostMinor = saved.CostMinor;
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
            for (var index = 0; index < SalesLineList.Count; index++)
            {
                var child = SalesLineList[index];
                if (child.TeaqlIsCancelledNew()) continue;
                child.AttachRoot(_entityRoot);
                if ((child.TeaqlCreationIntent || child.IsLoaded("SalesOrder")) && child.SalesOrder != Id) child.UpdateSalesOrderId(Id);
                try { await child.TeaqlSaveWithinGraphAsync(context, graph, scope); }
                catch (CheckException error)
                {
                    var prefix = ObjectLocation.Property("sales_line_list").Index(index);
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
                        if (IsLoaded(SalesOrder.__TeaqlFields.ID_PROPERTY_MEMBER)) record[SalesOrder.__TeaqlFields.ID_PROPERTY_STORAGE] = TeaqlValue(Id);
                        if (IsLoaded(SalesOrder.__TeaqlFields.RETAIL_STORE_PROPERTY_MEMBER)) record[SalesOrder.__TeaqlFields.RETAIL_STORE_PROPERTY_STORAGE] = TeaqlValue(RetailStore);
                        if (IsLoaded(SalesOrder.__TeaqlFields.MEMBER_ACCOUNT_PROPERTY_MEMBER)) record[SalesOrder.__TeaqlFields.MEMBER_ACCOUNT_PROPERTY_STORAGE] = TeaqlValue(MemberAccount);
                        if (IsLoaded(SalesOrder.__TeaqlFields.SALES_CHANNEL_PROPERTY_MEMBER)) record[SalesOrder.__TeaqlFields.SALES_CHANNEL_PROPERTY_STORAGE] = TeaqlValue(SalesChannel);
                        if (IsLoaded(SalesOrder.__TeaqlFields.ORDER_STATUS_PROPERTY_MEMBER)) record[SalesOrder.__TeaqlFields.ORDER_STATUS_PROPERTY_STORAGE] = TeaqlValue(OrderStatus);
                        if (IsLoaded(SalesOrder.__TeaqlFields.ORDER_NUMBER_PROPERTY_MEMBER)) record[SalesOrder.__TeaqlFields.ORDER_NUMBER_PROPERTY_STORAGE] = TeaqlValue(OrderNumber);
                        if (IsLoaded(SalesOrder.__TeaqlFields.BUSINESS_DATE_PROPERTY_MEMBER)) record[SalesOrder.__TeaqlFields.BUSINESS_DATE_PROPERTY_STORAGE] = TeaqlValue(BusinessDate);
                        if (IsLoaded(SalesOrder.__TeaqlFields.CURRENCY_CODE_PROPERTY_MEMBER)) record[SalesOrder.__TeaqlFields.CURRENCY_CODE_PROPERTY_STORAGE] = TeaqlValue(CurrencyCode);
                        if (IsLoaded(SalesOrder.__TeaqlFields.TOTAL_MINOR_PROPERTY_MEMBER)) record[SalesOrder.__TeaqlFields.TOTAL_MINOR_PROPERTY_STORAGE] = TeaqlValue(TotalMinor);
                        if (IsLoaded(SalesOrder.__TeaqlFields.COST_MINOR_PROPERTY_MEMBER)) record[SalesOrder.__TeaqlFields.COST_MINOR_PROPERTY_STORAGE] = TeaqlValue(CostMinor);
                        if (IsLoaded(SalesOrder.__TeaqlFields.CREATE_TIME_PROPERTY_MEMBER)) record[SalesOrder.__TeaqlFields.CREATE_TIME_PROPERTY_STORAGE] = TeaqlValue(CreateTime);
                        if (IsLoaded(SalesOrder.__TeaqlFields.UPDATE_TIME_PROPERTY_MEMBER)) record[SalesOrder.__TeaqlFields.UPDATE_TIME_PROPERTY_STORAGE] = TeaqlValue(UpdateTime);
                        if (IsLoaded(SalesOrder.__TeaqlFields.VERSION_PROPERTY_MEMBER)) record[SalesOrder.__TeaqlFields.VERSION_PROPERTY_STORAGE] = TeaqlValue(Version);
            return new LoadedScalarSnapshot(TeaqlEntityKey(), record, origin);
        }

        // Repair native scalar values cancelled against an owner/version-qualified baseline.
        // Do not change identity, loading state, or relations through serialization.
        private void TeaqlRestoreFixedValues(Record record)
        {
                    if (record.TryGetValue(SalesOrder.__TeaqlFields.RETAIL_STORE_PROPERTY_STORAGE, out var retailStoreValue))
                        this.RetailStore = retailStoreValue.Raw == null ? null : Convert.ToInt64(retailStoreValue.Raw);

                    if (record.TryGetValue(SalesOrder.__TeaqlFields.MEMBER_ACCOUNT_PROPERTY_STORAGE, out var memberAccountValue))
                        this.MemberAccount = memberAccountValue.Raw == null ? null : Convert.ToInt64(memberAccountValue.Raw);

                    if (record.TryGetValue(SalesOrder.__TeaqlFields.SALES_CHANNEL_PROPERTY_STORAGE, out var salesChannelValue))
                        this.SalesChannel = salesChannelValue.Raw == null ? null : Convert.ToInt64(salesChannelValue.Raw);

                    if (record.TryGetValue(SalesOrder.__TeaqlFields.ORDER_STATUS_PROPERTY_STORAGE, out var orderStatusValue))
                        this.OrderStatus = orderStatusValue.Raw == null ? null : Convert.ToInt64(orderStatusValue.Raw);

                    if (record.TryGetValue(SalesOrder.__TeaqlFields.ORDER_NUMBER_PROPERTY_STORAGE, out var orderNumberValue))
                        this.OrderNumber = orderNumberValue.Raw == null ? null : Convert.ToString(orderNumberValue.Raw);

                    if (record.TryGetValue(SalesOrder.__TeaqlFields.BUSINESS_DATE_PROPERTY_STORAGE, out var businessDateValue))
                        this.BusinessDate = businessDateValue.Raw == null ? null : TeaqlDateTime(businessDateValue);

                    if (record.TryGetValue(SalesOrder.__TeaqlFields.CURRENCY_CODE_PROPERTY_STORAGE, out var currencyCodeValue))
                        this.CurrencyCode = currencyCodeValue.Raw == null ? null : Convert.ToString(currencyCodeValue.Raw);

                    if (record.TryGetValue(SalesOrder.__TeaqlFields.TOTAL_MINOR_PROPERTY_STORAGE, out var totalMinorValue))
                        this.TotalMinor = totalMinorValue.Raw == null ? null : Convert.ToInt64(totalMinorValue.Raw);

                    if (record.TryGetValue(SalesOrder.__TeaqlFields.COST_MINOR_PROPERTY_STORAGE, out var costMinorValue))
                        this.CostMinor = costMinorValue.Raw == null ? null : Convert.ToInt64(costMinorValue.Raw);

                    if (record.TryGetValue(SalesOrder.__TeaqlFields.CREATE_TIME_PROPERTY_STORAGE, out var createTimeValue))
                        this.CreateTime = createTimeValue.Raw == null ? null : TeaqlDateTime(createTimeValue);

                    if (record.TryGetValue(SalesOrder.__TeaqlFields.UPDATE_TIME_PROPERTY_STORAGE, out var updateTimeValue))
                        this.UpdateTime = updateTimeValue.Raw == null ? null : TeaqlDateTime(updateTimeValue);


        }

        public InsertCommand ToInsertCommand()
        {
            var record = new Record();
                    if (Id.HasValue) record[SalesOrder.__TeaqlFields.ID_PROPERTY_STORAGE] = new Value.I64Value(Id.Value);

                    if (RetailStore.HasValue) record[SalesOrder.__TeaqlFields.RETAIL_STORE_PROPERTY_STORAGE] = new Value.I64Value(RetailStore.Value);

                    if (MemberAccount.HasValue) record[SalesOrder.__TeaqlFields.MEMBER_ACCOUNT_PROPERTY_STORAGE] = new Value.I64Value(MemberAccount.Value);

                    if (SalesChannel.HasValue) record[SalesOrder.__TeaqlFields.SALES_CHANNEL_PROPERTY_STORAGE] = new Value.I64Value(SalesChannel.Value);

                    if (OrderStatus.HasValue) record[SalesOrder.__TeaqlFields.ORDER_STATUS_PROPERTY_STORAGE] = new Value.I64Value(OrderStatus.Value);

                    if (OrderNumber != null) record[SalesOrder.__TeaqlFields.ORDER_NUMBER_PROPERTY_STORAGE] = new Value.TextValue(OrderNumber);

                    if (BusinessDate.HasValue) record[SalesOrder.__TeaqlFields.BUSINESS_DATE_PROPERTY_STORAGE] = new Value.DateValue(BusinessDate.Value);

                    if (CurrencyCode != null) record[SalesOrder.__TeaqlFields.CURRENCY_CODE_PROPERTY_STORAGE] = new Value.TextValue(CurrencyCode);

                    if (TotalMinor.HasValue) record[SalesOrder.__TeaqlFields.TOTAL_MINOR_PROPERTY_STORAGE] = new Value.I64Value(TotalMinor.Value);

                    if (CostMinor.HasValue) record[SalesOrder.__TeaqlFields.COST_MINOR_PROPERTY_STORAGE] = new Value.I64Value(CostMinor.Value);

                    if (CreateTime.HasValue) record[SalesOrder.__TeaqlFields.CREATE_TIME_PROPERTY_STORAGE] = new Value.TimestampValue(new DateTimeOffset(CreateTime.Value).ToUnixTimeMilliseconds());

                    if (UpdateTime.HasValue) record[SalesOrder.__TeaqlFields.UPDATE_TIME_PROPERTY_STORAGE] = new Value.TimestampValue(new DateTimeOffset(UpdateTime.Value).ToUnixTimeMilliseconds());

                    if (Version.HasValue) record[SalesOrder.__TeaqlFields.VERSION_PROPERTY_STORAGE] = new Value.I64Value(Version.Value);

            return new InsertCommand { Entity = "SalesOrder", Values = record };
        }

        public UpdateCommand ToUpdateCommand()
        {
            var record = new Record();
                    if (RetailStore.HasValue) record[SalesOrder.__TeaqlFields.RETAIL_STORE_PROPERTY_STORAGE] = new Value.I64Value(RetailStore.Value);

                    if (MemberAccount.HasValue) record[SalesOrder.__TeaqlFields.MEMBER_ACCOUNT_PROPERTY_STORAGE] = new Value.I64Value(MemberAccount.Value);

                    if (SalesChannel.HasValue) record[SalesOrder.__TeaqlFields.SALES_CHANNEL_PROPERTY_STORAGE] = new Value.I64Value(SalesChannel.Value);

                    if (OrderStatus.HasValue) record[SalesOrder.__TeaqlFields.ORDER_STATUS_PROPERTY_STORAGE] = new Value.I64Value(OrderStatus.Value);

                    if (OrderNumber != null) record[SalesOrder.__TeaqlFields.ORDER_NUMBER_PROPERTY_STORAGE] = new Value.TextValue(OrderNumber);

                    if (BusinessDate.HasValue) record[SalesOrder.__TeaqlFields.BUSINESS_DATE_PROPERTY_STORAGE] = new Value.DateValue(BusinessDate.Value);

                    if (CurrencyCode != null) record[SalesOrder.__TeaqlFields.CURRENCY_CODE_PROPERTY_STORAGE] = new Value.TextValue(CurrencyCode);

                    if (TotalMinor.HasValue) record[SalesOrder.__TeaqlFields.TOTAL_MINOR_PROPERTY_STORAGE] = new Value.I64Value(TotalMinor.Value);

                    if (CostMinor.HasValue) record[SalesOrder.__TeaqlFields.COST_MINOR_PROPERTY_STORAGE] = new Value.I64Value(CostMinor.Value);

                    if (CreateTime.HasValue) record[SalesOrder.__TeaqlFields.CREATE_TIME_PROPERTY_STORAGE] = new Value.TimestampValue(new DateTimeOffset(CreateTime.Value).ToUnixTimeMilliseconds());

                    if (UpdateTime.HasValue) record[SalesOrder.__TeaqlFields.UPDATE_TIME_PROPERTY_STORAGE] = new Value.TimestampValue(new DateTimeOffset(UpdateTime.Value).ToUnixTimeMilliseconds());

                    if (Version.HasValue) record[SalesOrder.__TeaqlFields.VERSION_PROPERTY_STORAGE] = new Value.I64Value(Version.Value);

            return new UpdateCommand { 
                Entity = "SalesOrder", 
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
                Entity = "SalesOrder",
                Id = new Value.I64Value(Id.Value),
                Version = new Value.I64Value(_entityRoot.OriginalVersion(TeaqlEntityKey()) ?? Version.Value)
            };
        }

        public SelectQuery ToSelectQuery()
        {
            return new SelectQuery("SalesOrder");
        }

                public SalesOrder UpdateId(long? value)
                {
                    this.Id = value;
                    MarkLoaded(SalesOrder.__TeaqlFields.ID_PROPERTY_MEMBER);
                    _entityRoot.Set(TeaqlEntityKey(), SalesOrder.__TeaqlFields.ID_PROPERTY_STORAGE, TeaqlValue(value));
                    return this;
                }

                public SalesOrder UpdateRetailStore(long? value)
                {
                    if (this.RetailStore != value) this.RetailStoreEntity = null;
                    this.RetailStore = value;
                    MarkLoaded(SalesOrder.__TeaqlFields.RETAIL_STORE_PROPERTY_MEMBER);
                    _entityRoot.Set(TeaqlEntityKey(), SalesOrder.__TeaqlFields.RETAIL_STORE_PROPERTY_STORAGE, TeaqlValue(value));
                    return this;
                }

                public SalesOrder UpdateMemberAccount(long? value)
                {
                    if (this.MemberAccount != value) this.MemberAccountEntity = null;
                    this.MemberAccount = value;
                    MarkLoaded(SalesOrder.__TeaqlFields.MEMBER_ACCOUNT_PROPERTY_MEMBER);
                    _entityRoot.Set(TeaqlEntityKey(), SalesOrder.__TeaqlFields.MEMBER_ACCOUNT_PROPERTY_STORAGE, TeaqlValue(value));
                    return this;
                }

                public SalesOrder UpdateSalesChannel(long? value)
                {
                    if (this.SalesChannel != value) this.SalesChannelEntity = null;
                    this.SalesChannel = value;
                    MarkLoaded(SalesOrder.__TeaqlFields.SALES_CHANNEL_PROPERTY_MEMBER);
                    _entityRoot.Set(TeaqlEntityKey(), SalesOrder.__TeaqlFields.SALES_CHANNEL_PROPERTY_STORAGE, TeaqlValue(value));
                    return this;
                }

                public SalesOrder UpdateOrderStatus(long? value)
                {
                    if (this.OrderStatus != value) this.OrderStatusEntity = null;
                    this.OrderStatus = value;
                    MarkLoaded(SalesOrder.__TeaqlFields.ORDER_STATUS_PROPERTY_MEMBER);
                    _entityRoot.Set(TeaqlEntityKey(), SalesOrder.__TeaqlFields.ORDER_STATUS_PROPERTY_STORAGE, TeaqlValue(value));
                    return this;
                }

                public SalesOrder UpdateOrderNumber(string value)
                {
                    this.OrderNumber = value;
                    MarkLoaded(SalesOrder.__TeaqlFields.ORDER_NUMBER_PROPERTY_MEMBER);
                    _entityRoot.Set(TeaqlEntityKey(), SalesOrder.__TeaqlFields.ORDER_NUMBER_PROPERTY_STORAGE, TeaqlValue(value));
                    return this;
                }

                public SalesOrder UpdateBusinessDate(DateTime? value)
                {
                    this.BusinessDate = value;
                    MarkLoaded(SalesOrder.__TeaqlFields.BUSINESS_DATE_PROPERTY_MEMBER);
                    _entityRoot.Set(TeaqlEntityKey(), SalesOrder.__TeaqlFields.BUSINESS_DATE_PROPERTY_STORAGE, TeaqlValue(value));
                    return this;
                }

                public SalesOrder UpdateCurrencyCode(string value)
                {
                    this.CurrencyCode = value;
                    MarkLoaded(SalesOrder.__TeaqlFields.CURRENCY_CODE_PROPERTY_MEMBER);
                    _entityRoot.Set(TeaqlEntityKey(), SalesOrder.__TeaqlFields.CURRENCY_CODE_PROPERTY_STORAGE, TeaqlValue(value));
                    return this;
                }

                public SalesOrder UpdateTotalMinor(long? value)
                {
                    this.TotalMinor = value;
                    MarkLoaded(SalesOrder.__TeaqlFields.TOTAL_MINOR_PROPERTY_MEMBER);
                    _entityRoot.Set(TeaqlEntityKey(), SalesOrder.__TeaqlFields.TOTAL_MINOR_PROPERTY_STORAGE, TeaqlValue(value));
                    return this;
                }

                public SalesOrder UpdateCostMinor(long? value)
                {
                    this.CostMinor = value;
                    MarkLoaded(SalesOrder.__TeaqlFields.COST_MINOR_PROPERTY_MEMBER);
                    _entityRoot.Set(TeaqlEntityKey(), SalesOrder.__TeaqlFields.COST_MINOR_PROPERTY_STORAGE, TeaqlValue(value));
                    return this;
                }

                public SalesOrder UpdateCreateTime(DateTime? value)
                {
                    this.CreateTime = value;
                    MarkLoaded(SalesOrder.__TeaqlFields.CREATE_TIME_PROPERTY_MEMBER);
                    _entityRoot.Set(TeaqlEntityKey(), SalesOrder.__TeaqlFields.CREATE_TIME_PROPERTY_STORAGE, TeaqlValue(value));
                    return this;
                }

                public SalesOrder UpdateUpdateTime(DateTime? value)
                {
                    this.UpdateTime = value;
                    MarkLoaded(SalesOrder.__TeaqlFields.UPDATE_TIME_PROPERTY_MEMBER);
                    _entityRoot.Set(TeaqlEntityKey(), SalesOrder.__TeaqlFields.UPDATE_TIME_PROPERTY_STORAGE, TeaqlValue(value));
                    return this;
                }

                public SalesOrder UpdateVersion(long? value)
                {
                    this.Version = value;
                    MarkLoaded(SalesOrder.__TeaqlFields.VERSION_PROPERTY_MEMBER);
                    _entityRoot.Set(TeaqlEntityKey(), SalesOrder.__TeaqlFields.VERSION_PROPERTY_STORAGE, TeaqlValue(value));
                    return this;
                }
                public SalesOrder UpdateRetailStore(RetailStore value)
                {
                    UpdateRetailStore(value?.Id);
                    this.RetailStoreEntity = value;
                    return this;
                }


                public SalesOrder UpdateRetailStoreId(long? value)
                {
                    return UpdateRetailStore(value);
                }


                public SalesOrder UpdateMemberAccount(MemberAccount value)
                {
                    UpdateMemberAccount(value?.Id);
                    this.MemberAccountEntity = value;
                    return this;
                }


                public SalesOrder UpdateMemberAccountId(long? value)
                {
                    return UpdateMemberAccount(value);
                }


                public SalesOrder UpdateSalesChannel(SalesChannel value)
                {
                    UpdateSalesChannel(value?.Id);
                    this.SalesChannelEntity = value;
                    return this;
                }


                public SalesOrder UpdateSalesChannelId(long? value)
                {
                    return UpdateSalesChannel(value);
                }
                public SalesOrder UpdateSalesChannelToOnline()
                {
                    return UpdateSalesChannel(1001);
                }

                public SalesOrder UpdateSalesChannelToCounter()
                {
                    return UpdateSalesChannel(1002);
                }



                public SalesOrder UpdateOrderStatus(OrderStatus value)
                {
                    UpdateOrderStatus(value?.Id);
                    this.OrderStatusEntity = value;
                    return this;
                }


                public SalesOrder UpdateOrderStatusId(long? value)
                {
                    return UpdateOrderStatus(value);
                }
                public SalesOrder UpdateOrderStatusToDraft()
                {
                    return UpdateOrderStatus(1001);
                }

                public SalesOrder UpdateOrderStatusToConfirmed()
                {
                    return UpdateOrderStatus(1002);
                }

                public SalesOrder UpdateOrderStatusToPaid()
                {
                    return UpdateOrderStatus(1003);
                }

                public SalesOrder UpdateOrderStatusToCancelled()
                {
                    return UpdateOrderStatus(1004);
                }


    }
}