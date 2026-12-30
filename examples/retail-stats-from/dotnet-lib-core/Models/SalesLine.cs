using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Threading;
using TeaQL.Core;

namespace Generated.Models
{

    public class SalesLine : global::TeaQL.Runtime.IEntityJsonDocument
    {
        internal static class __TeaqlFields
        {
            internal const string ID_PROPERTY_MEMBER = "Id";
            internal const string ID_PROPERTY_QUERY = "id";
            internal const string ID_PROPERTY_STORAGE = "id";
            internal const string ID_PROPERTY_MODEL = "id";
            internal const string SALES_ORDER_PROPERTY_MEMBER = "SalesOrder";
            internal const string SALES_ORDER_PROPERTY_QUERY = "sales_order";
            internal const string SALES_ORDER_PROPERTY_STORAGE = "sales_order";
            internal const string SALES_ORDER_PROPERTY_MODEL = "sales_order";
            internal const string STOCK_ITEM_PROPERTY_MEMBER = "StockItem";
            internal const string STOCK_ITEM_PROPERTY_QUERY = "stock_item";
            internal const string STOCK_ITEM_PROPERTY_STORAGE = "stock_item";
            internal const string STOCK_ITEM_PROPERTY_MODEL = "stock_item";
            internal const string QUANTITY_PROPERTY_MEMBER = "Quantity";
            internal const string QUANTITY_PROPERTY_QUERY = "quantity";
            internal const string QUANTITY_PROPERTY_STORAGE = "quantity";
            internal const string QUANTITY_PROPERTY_MODEL = "quantity";
            internal const string UNIT_PRICE_MINOR_PROPERTY_MEMBER = "UnitPriceMinor";
            internal const string UNIT_PRICE_MINOR_PROPERTY_QUERY = "unit_price_minor";
            internal const string UNIT_PRICE_MINOR_PROPERTY_STORAGE = "unit_price_minor";
            internal const string UNIT_PRICE_MINOR_PROPERTY_MODEL = "unit_price_minor";
            internal const string DISCOUNT_MINOR_PROPERTY_MEMBER = "DiscountMinor";
            internal const string DISCOUNT_MINOR_PROPERTY_QUERY = "discount_minor";
            internal const string DISCOUNT_MINOR_PROPERTY_STORAGE = "discount_minor";
            internal const string DISCOUNT_MINOR_PROPERTY_MODEL = "discount_minor";
            internal const string LINE_AMOUNT_MINOR_PROPERTY_MEMBER = "LineAmountMinor";
            internal const string LINE_AMOUNT_MINOR_PROPERTY_QUERY = "line_amount_minor";
            internal const string LINE_AMOUNT_MINOR_PROPERTY_STORAGE = "line_amount_minor";
            internal const string LINE_AMOUNT_MINOR_PROPERTY_MODEL = "line_amount_minor";
            internal const string UNIT_COST_MINOR_PROPERTY_MEMBER = "UnitCostMinor";
            internal const string UNIT_COST_MINOR_PROPERTY_QUERY = "unit_cost_minor";
            internal const string UNIT_COST_MINOR_PROPERTY_STORAGE = "unit_cost_minor";
            internal const string UNIT_COST_MINOR_PROPERTY_MODEL = "unit_cost_minor";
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

        internal static global::TeaQL.Runtime.EntityJsonSchema _teaqlJsonSchema { get; } = new global::TeaQL.Runtime.EntityJsonSchema("SalesLine", new global::TeaQL.Runtime.EntityJsonField[] {
            new global::TeaQL.Runtime.EntityJsonField(SalesLine.__TeaqlFields.ID_PROPERTY_MODEL, global::TeaQL.Runtime.EntityJsonKind.Id, SalesLine.__TeaqlFields.ID_PROPERTY_STORAGE),
            new global::TeaQL.Runtime.EntityJsonField(SalesLine.__TeaqlFields.SALES_ORDER_PROPERTY_MODEL, global::TeaQL.Runtime.EntityJsonKind.Reference, SalesLine.__TeaqlFields.SALES_ORDER_PROPERTY_STORAGE, () => global::Generated.Models.SalesOrder._teaqlJsonSchema),
            new global::TeaQL.Runtime.EntityJsonField(SalesLine.__TeaqlFields.STOCK_ITEM_PROPERTY_MODEL, global::TeaQL.Runtime.EntityJsonKind.Reference, SalesLine.__TeaqlFields.STOCK_ITEM_PROPERTY_STORAGE, () => global::Generated.Models.StockItem._teaqlJsonSchema),
            new global::TeaQL.Runtime.EntityJsonField(SalesLine.__TeaqlFields.QUANTITY_PROPERTY_MODEL, global::TeaQL.Runtime.EntityJsonKind.Integer, SalesLine.__TeaqlFields.QUANTITY_PROPERTY_STORAGE),
            new global::TeaQL.Runtime.EntityJsonField(SalesLine.__TeaqlFields.UNIT_PRICE_MINOR_PROPERTY_MODEL, global::TeaQL.Runtime.EntityJsonKind.Integer, SalesLine.__TeaqlFields.UNIT_PRICE_MINOR_PROPERTY_STORAGE),
            new global::TeaQL.Runtime.EntityJsonField(SalesLine.__TeaqlFields.DISCOUNT_MINOR_PROPERTY_MODEL, global::TeaQL.Runtime.EntityJsonKind.Integer, SalesLine.__TeaqlFields.DISCOUNT_MINOR_PROPERTY_STORAGE),
            new global::TeaQL.Runtime.EntityJsonField(SalesLine.__TeaqlFields.LINE_AMOUNT_MINOR_PROPERTY_MODEL, global::TeaQL.Runtime.EntityJsonKind.Integer, SalesLine.__TeaqlFields.LINE_AMOUNT_MINOR_PROPERTY_STORAGE),
            new global::TeaQL.Runtime.EntityJsonField(SalesLine.__TeaqlFields.UNIT_COST_MINOR_PROPERTY_MODEL, global::TeaQL.Runtime.EntityJsonKind.Integer, SalesLine.__TeaqlFields.UNIT_COST_MINOR_PROPERTY_STORAGE),
            new global::TeaQL.Runtime.EntityJsonField(SalesLine.__TeaqlFields.CREATE_TIME_PROPERTY_MODEL, global::TeaQL.Runtime.EntityJsonKind.DateTime, SalesLine.__TeaqlFields.CREATE_TIME_PROPERTY_STORAGE),
            new global::TeaQL.Runtime.EntityJsonField(SalesLine.__TeaqlFields.UPDATE_TIME_PROPERTY_MODEL, global::TeaQL.Runtime.EntityJsonKind.DateTime, SalesLine.__TeaqlFields.UPDATE_TIME_PROPERTY_STORAGE),
            new global::TeaQL.Runtime.EntityJsonField(SalesLine.__TeaqlFields.VERSION_PROPERTY_MODEL, global::TeaQL.Runtime.EntityJsonKind.Version, SalesLine.__TeaqlFields.VERSION_PROPERTY_STORAGE),
            new global::TeaQL.Runtime.EntityJsonField("return_credit_list", global::TeaQL.Runtime.EntityJsonKind.Many, "ReturnCreditList", () => global::Generated.Models.ReturnCredit._teaqlJsonSchema)}, global::TeaQL.Runtime.JsonFieldNamingProfiles.Parse("camelCase"));

        global::TeaQL.Runtime.EntityJsonSchema global::TeaQL.Runtime.IEntityJsonDocument.EntityJsonSchema => _teaqlJsonSchema;
        DynamicPropertySnapshot global::TeaQL.Runtime.IEntityJsonDocument.QueryProperties => DynamicProperties;

        internal bool TeaqlHasPending() => _entityRoot.HasPending(TeaqlEntityKey());

        public string ToJson(global::TeaQL.Runtime.JsonFieldNamingProfile? profile = null) => _teaqlJsonSchema.Serialize(this, profile);

        public static SalesLine FromJson(string payload, global::TeaQL.Runtime.JsonFieldNamingProfile? profile = null) =>
            FromRecord(_teaqlJsonSchema.Parse(payload, profile));

        IEnumerable<KeyValuePair<string, object?>> global::TeaQL.Runtime.IEntityJsonDocument.LoadedJsonFields()
        {
            if (IsLoaded(SalesLine.__TeaqlFields.ID_PROPERTY_MEMBER))
            {
                yield return new KeyValuePair<string, object?>(SalesLine.__TeaqlFields.ID_PROPERTY_STORAGE, Id);
            }
            if (IsLoaded(SalesLine.__TeaqlFields.SALES_ORDER_PROPERTY_MEMBER))
            {
                object? jsonSalesOrder = IsLoaded("SalesOrderEntity") && SalesOrderEntity != null && SalesOrderEntity.Id == SalesOrder
                    ? SalesOrderEntity : SalesOrder;
                yield return new KeyValuePair<string, object?>(SalesLine.__TeaqlFields.SALES_ORDER_PROPERTY_STORAGE, jsonSalesOrder);
            }
            if (IsLoaded(SalesLine.__TeaqlFields.STOCK_ITEM_PROPERTY_MEMBER))
            {
                object? jsonStockItem = IsLoaded("StockItemEntity") && StockItemEntity != null && StockItemEntity.Id == StockItem
                    ? StockItemEntity : StockItem;
                yield return new KeyValuePair<string, object?>(SalesLine.__TeaqlFields.STOCK_ITEM_PROPERTY_STORAGE, jsonStockItem);
            }
            if (IsLoaded(SalesLine.__TeaqlFields.QUANTITY_PROPERTY_MEMBER))
            {
                yield return new KeyValuePair<string, object?>(SalesLine.__TeaqlFields.QUANTITY_PROPERTY_STORAGE, Quantity);
            }
            if (IsLoaded(SalesLine.__TeaqlFields.UNIT_PRICE_MINOR_PROPERTY_MEMBER))
            {
                yield return new KeyValuePair<string, object?>(SalesLine.__TeaqlFields.UNIT_PRICE_MINOR_PROPERTY_STORAGE, UnitPriceMinor);
            }
            if (IsLoaded(SalesLine.__TeaqlFields.DISCOUNT_MINOR_PROPERTY_MEMBER))
            {
                yield return new KeyValuePair<string, object?>(SalesLine.__TeaqlFields.DISCOUNT_MINOR_PROPERTY_STORAGE, DiscountMinor);
            }
            if (IsLoaded(SalesLine.__TeaqlFields.LINE_AMOUNT_MINOR_PROPERTY_MEMBER))
            {
                yield return new KeyValuePair<string, object?>(SalesLine.__TeaqlFields.LINE_AMOUNT_MINOR_PROPERTY_STORAGE, LineAmountMinor);
            }
            if (IsLoaded(SalesLine.__TeaqlFields.UNIT_COST_MINOR_PROPERTY_MEMBER))
            {
                yield return new KeyValuePair<string, object?>(SalesLine.__TeaqlFields.UNIT_COST_MINOR_PROPERTY_STORAGE, UnitCostMinor);
            }
            if (IsLoaded(SalesLine.__TeaqlFields.CREATE_TIME_PROPERTY_MEMBER))
            {
                yield return new KeyValuePair<string, object?>(SalesLine.__TeaqlFields.CREATE_TIME_PROPERTY_STORAGE, CreateTime);
            }
            if (IsLoaded(SalesLine.__TeaqlFields.UPDATE_TIME_PROPERTY_MEMBER))
            {
                yield return new KeyValuePair<string, object?>(SalesLine.__TeaqlFields.UPDATE_TIME_PROPERTY_STORAGE, UpdateTime);
            }
            if (IsLoaded(SalesLine.__TeaqlFields.VERSION_PROPERTY_MEMBER))
            {
                yield return new KeyValuePair<string, object?>(SalesLine.__TeaqlFields.VERSION_PROPERTY_STORAGE, Version);
            }
            if (ReturnCreditList.IsLoaded || ReturnCreditList.Any(child => child.TeaqlHasPending()))
                yield return new KeyValuePair<string, object?>("ReturnCreditList", ReturnCreditList);
        }

        public DynamicPropertySnapshot DynamicProperties { get; private set; } = DynamicPropertySnapshot.Empty;
        private static long _teaqlTemporaryId;
        private EntityRoot _entityRoot = new EntityRoot();
        private LoadedScalarSnapshot _loadedSnapshot = new LoadedScalarSnapshot(new Record());
        private EntityCreationState _creationState;
        private long _ledgerId = -Interlocked.Increment(ref _teaqlTemporaryId);
        private bool _teaqlForceCreate;
        private EntityKey TeaqlEntityKey() => new EntityKey("SalesLine", Id ?? _ledgerId);
        internal EntityRoot TeaqlMutationLedger => _entityRoot;
        internal bool TeaqlCreationIntent => _teaqlForceCreate || _entityRoot.IsNew(TeaqlEntityKey());
        internal bool TeaqlHasPendingGraph(HashSet<object> visited)
        {
            if (!visited.Add(this)) return false;
            if (TeaqlCreationIntent || _markedForDeletion || _entityRoot.HasPending(TeaqlEntityKey())) return true;
            foreach (var child in ReturnCreditList)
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
            foreach (var child in ReturnCreditList)
                if (child.TeaqlHasPendingGraph(visited))
                    throw new CheckException(new[] { new CheckResult { RuleId = "invalid_deletion_state", EntityType = "SalesLine", Location = ObjectLocation.Property("id"), Message = "Cancelled new entity has pending descendants; explicit resolution is required" } });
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
            foreach (var child in ReturnCreditList) child.AttachRoot(root, hydration);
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
        private SalesLine() { _creationState = EntityCreationState.Hydrated; }
        internal static SalesLine TeaqlNewWithReservedId(long value)
        {
            EntityCreation.RequireReserved(EntityCreationState.Reserved, value);
            var entity = new SalesLine();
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
                public long? SalesOrder { get; set; }
                public long? StockItem { get; set; }
                public long? Quantity { get; set; }
                public long? UnitPriceMinor { get; set; }
                public long? DiscountMinor { get; set; }
                public long? LineAmountMinor { get; set; }
                public long? UnitCostMinor { get; set; }
                public DateTime? CreateTime { get; set; }
                public DateTime? UpdateTime { get; set; }
                public long? Version { get; set; }
                public SalesOrder? SalesOrderEntity { get; set; }
                public StockItem? StockItemEntity { get; set; }
                public SmartList<ReturnCredit> ReturnCreditList { get; } = SmartList<ReturnCredit>.Empty();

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
        internal static SalesLine TeaqlNewWithFixedId(long value)
        {
            return TeaqlNewWithReservedId(value);
        }

        public SalesLine MarkLoaded(params string[] fields)
        {
            foreach (var field in fields) _loadedFields.Add(field);
            return this;
        }

        public SalesLine MarkLoadedOnly(params string[] fields)
        {
            _fullyLoaded = false;
            _loadedFields = new HashSet<string>(fields, StringComparer.OrdinalIgnoreCase);
            return this;
        }

        public SalesLine AuditAs(string comment)
        {
            _comment = new MutationIntent(comment).Comment;
            return this;
        }

        public SalesLine MarkForDeletion()
        {
            _markedForDeletion = true;
            _entityRoot.MarkAsDeleted(TeaqlEntityKey());
            return this;
        }

        public static SalesLine Refer(long id)
        {
            var entity = new SalesLine();
            entity._entityRoot.ClearEntity(entity.TeaqlEntityKey());
            entity.Id = id;
            return entity.MarkLoadedOnly("Id");
        }

        public static SalesLine FromRecord(Record record)
        {
            var entity = new SalesLine().MarkLoadedOnly();
            entity._entityRoot.ClearEntity(entity.TeaqlEntityKey());
                    if (record.TryGetValue(SalesLine.__TeaqlFields.ID_PROPERTY_STORAGE, out var idValue))
                    {
                        entity.MarkLoaded(SalesLine.__TeaqlFields.ID_PROPERTY_MEMBER);
                        if (idValue.Raw != null)
                            entity.Id = Convert.ToInt64(idValue.Raw);
                    }
                    if (record.TryGetValue(SalesLine.__TeaqlFields.SALES_ORDER_PROPERTY_MEMBER, out var salesOrderValue)
                        || record.TryGetValue(SalesLine.__TeaqlFields.SALES_ORDER_PROPERTY_STORAGE, out salesOrderValue))
                    {
                        entity.MarkLoaded(SalesLine.__TeaqlFields.SALES_ORDER_PROPERTY_MEMBER);
                        if (salesOrderValue.Raw is Record salesOrderRow)
                        {
                            entity.SalesOrderEntity = global::Generated.Models.SalesOrder.FromRecord(salesOrderRow);
                            entity.SalesOrder = entity.SalesOrderEntity.Id;
                            entity.MarkLoaded("SalesOrderEntity");
                        }
                        else if (salesOrderValue.Raw is IEnumerable<Record> salesOrderRows)
                        {
                            foreach (var row in salesOrderRows)
                            {
                                entity.SalesOrderEntity = global::Generated.Models.SalesOrder.FromRecord(row);
                                entity.SalesOrder = entity.SalesOrderEntity.Id;
                                entity.MarkLoaded("SalesOrderEntity");
                                break;
                            }
                        }
                        else if (salesOrderValue.Raw == null)
                            entity.MarkLoaded("SalesOrderEntity");
                        else if (salesOrderValue.Raw != null)
                            entity.SalesOrder = Convert.ToInt64(salesOrderValue.Raw);
                    }
                    if (record.TryGetValue(SalesLine.__TeaqlFields.STOCK_ITEM_PROPERTY_MEMBER, out var stockItemValue)
                        || record.TryGetValue(SalesLine.__TeaqlFields.STOCK_ITEM_PROPERTY_STORAGE, out stockItemValue))
                    {
                        entity.MarkLoaded(SalesLine.__TeaqlFields.STOCK_ITEM_PROPERTY_MEMBER);
                        if (stockItemValue.Raw is Record stockItemRow)
                        {
                            entity.StockItemEntity = global::Generated.Models.StockItem.FromRecord(stockItemRow);
                            entity.StockItem = entity.StockItemEntity.Id;
                            entity.MarkLoaded("StockItemEntity");
                        }
                        else if (stockItemValue.Raw is IEnumerable<Record> stockItemRows)
                        {
                            foreach (var row in stockItemRows)
                            {
                                entity.StockItemEntity = global::Generated.Models.StockItem.FromRecord(row);
                                entity.StockItem = entity.StockItemEntity.Id;
                                entity.MarkLoaded("StockItemEntity");
                                break;
                            }
                        }
                        else if (stockItemValue.Raw == null)
                            entity.MarkLoaded("StockItemEntity");
                        else if (stockItemValue.Raw != null)
                            entity.StockItem = Convert.ToInt64(stockItemValue.Raw);
                    }
                    if (record.TryGetValue(SalesLine.__TeaqlFields.QUANTITY_PROPERTY_STORAGE, out var quantityValue))
                    {
                        entity.MarkLoaded(SalesLine.__TeaqlFields.QUANTITY_PROPERTY_MEMBER);
                        if (quantityValue.Raw != null)
                            entity.Quantity = Convert.ToInt64(quantityValue.Raw);
                    }
                    if (record.TryGetValue(SalesLine.__TeaqlFields.UNIT_PRICE_MINOR_PROPERTY_STORAGE, out var unitPriceMinorValue))
                    {
                        entity.MarkLoaded(SalesLine.__TeaqlFields.UNIT_PRICE_MINOR_PROPERTY_MEMBER);
                        if (unitPriceMinorValue.Raw != null)
                            entity.UnitPriceMinor = Convert.ToInt64(unitPriceMinorValue.Raw);
                    }
                    if (record.TryGetValue(SalesLine.__TeaqlFields.DISCOUNT_MINOR_PROPERTY_STORAGE, out var discountMinorValue))
                    {
                        entity.MarkLoaded(SalesLine.__TeaqlFields.DISCOUNT_MINOR_PROPERTY_MEMBER);
                        if (discountMinorValue.Raw != null)
                            entity.DiscountMinor = Convert.ToInt64(discountMinorValue.Raw);
                    }
                    if (record.TryGetValue(SalesLine.__TeaqlFields.LINE_AMOUNT_MINOR_PROPERTY_STORAGE, out var lineAmountMinorValue))
                    {
                        entity.MarkLoaded(SalesLine.__TeaqlFields.LINE_AMOUNT_MINOR_PROPERTY_MEMBER);
                        if (lineAmountMinorValue.Raw != null)
                            entity.LineAmountMinor = Convert.ToInt64(lineAmountMinorValue.Raw);
                    }
                    if (record.TryGetValue(SalesLine.__TeaqlFields.UNIT_COST_MINOR_PROPERTY_STORAGE, out var unitCostMinorValue))
                    {
                        entity.MarkLoaded(SalesLine.__TeaqlFields.UNIT_COST_MINOR_PROPERTY_MEMBER);
                        if (unitCostMinorValue.Raw != null)
                            entity.UnitCostMinor = Convert.ToInt64(unitCostMinorValue.Raw);
                    }
                    if (record.TryGetValue(SalesLine.__TeaqlFields.CREATE_TIME_PROPERTY_STORAGE, out var createTimeValue))
                    {
                        entity.MarkLoaded(SalesLine.__TeaqlFields.CREATE_TIME_PROPERTY_MEMBER);
                        if (createTimeValue.Raw != null)
                            entity.CreateTime = TeaqlDateTime(createTimeValue);
                    }
                    if (record.TryGetValue(SalesLine.__TeaqlFields.UPDATE_TIME_PROPERTY_STORAGE, out var updateTimeValue))
                    {
                        entity.MarkLoaded(SalesLine.__TeaqlFields.UPDATE_TIME_PROPERTY_MEMBER);
                        if (updateTimeValue.Raw != null)
                            entity.UpdateTime = TeaqlDateTime(updateTimeValue);
                    }
                    if (record.TryGetValue(SalesLine.__TeaqlFields.VERSION_PROPERTY_STORAGE, out var versionValue))
                    {
                        entity.MarkLoaded(SalesLine.__TeaqlFields.VERSION_PROPERTY_MEMBER);
                        if (versionValue.Raw != null)
                            entity.Version = Convert.ToInt64(versionValue.Raw);
                    }
                        if (record.TryGetValue("ReturnCreditList", out var returnCreditListValue))
                        {
                            entity.MarkLoaded("ReturnCreditList");
                            entity.ReturnCreditList.IsLoaded = true;
                            if (returnCreditListValue is Value.ListValue rows)
                            {
                                if (rows.Values is SmartList<Value> carrier)
                                    entity.ReturnCreditList.Facets = carrier.Facets;
                                foreach (var row in rows.Values.OfType<Value.ObjectValue>())
                                    entity.ReturnCreditList.Add(global::Generated.Models.ReturnCredit.FromRecord(row.Value));
                            }
                        }
            entity.DynamicProperties = DynamicPropertySnapshot.Capture(record, new[] {
                SalesLine.__TeaqlFields.ID_PROPERTY_QUERY, SalesLine.__TeaqlFields.SALES_ORDER_PROPERTY_QUERY, SalesLine.__TeaqlFields.STOCK_ITEM_PROPERTY_QUERY, SalesLine.__TeaqlFields.QUANTITY_PROPERTY_QUERY, SalesLine.__TeaqlFields.UNIT_PRICE_MINOR_PROPERTY_QUERY, SalesLine.__TeaqlFields.DISCOUNT_MINOR_PROPERTY_QUERY, SalesLine.__TeaqlFields.LINE_AMOUNT_MINOR_PROPERTY_QUERY, SalesLine.__TeaqlFields.UNIT_COST_MINOR_PROPERTY_QUERY, SalesLine.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, SalesLine.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, SalesLine.__TeaqlFields.VERSION_PROPERTY_QUERY,
                SalesLine.__TeaqlFields.ID_PROPERTY_MEMBER, SalesLine.__TeaqlFields.SALES_ORDER_PROPERTY_MEMBER, SalesLine.__TeaqlFields.STOCK_ITEM_PROPERTY_MEMBER, SalesLine.__TeaqlFields.QUANTITY_PROPERTY_MEMBER, SalesLine.__TeaqlFields.UNIT_PRICE_MINOR_PROPERTY_MEMBER, SalesLine.__TeaqlFields.DISCOUNT_MINOR_PROPERTY_MEMBER, SalesLine.__TeaqlFields.LINE_AMOUNT_MINOR_PROPERTY_MEMBER, SalesLine.__TeaqlFields.UNIT_COST_MINOR_PROPERTY_MEMBER, SalesLine.__TeaqlFields.CREATE_TIME_PROPERTY_MEMBER, SalesLine.__TeaqlFields.UPDATE_TIME_PROPERTY_MEMBER, SalesLine.__TeaqlFields.VERSION_PROPERTY_MEMBER,
                "ReturnCreditList"
            });
            entity._ledgerId = entity.Id ?? entity._ledgerId;
            entity._entityRoot.MarkAsPersisted(entity.TeaqlEntityKey());
            if (entity.Version.HasValue) entity._entityRoot.SetOriginalVersion(entity.TeaqlEntityKey(), entity.Version.Value);
            entity._loadedSnapshot = entity.TeaqlScalarSnapshot();
            return entity;
        }

        internal static SalesLine FromRecord(Record record, EntityRoot root)
        {
            var entity = FromRecord(record);
            entity.AttachRoot(root, hydration: true);
            return entity;
        }

        public async global::System.Threading.Tasks.Task<SalesLine> SaveAsync(UserContext context)
        {
            return await context.ExecuteGraphSaveAsync(_comment!, async graph =>
            {
                if (TeaqlIsCancelledNew()) throw new InvalidOperationException("Cannot save a cancelled new root");
                TeaqlValidateCreationGraph(new HashSet<object>(ReferenceEqualityComparer.Instance));
                graph.DeclareRootEntity("SalesLine");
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
            foreach (var child in ReturnCreditList)
                child.TeaqlValidateCreationGraph(visited,
                    (child.TeaqlCreationIntent || child.IsLoaded("SalesLine")) && child.SalesLine != Id);
        }

        internal void TeaqlPrepareInputGraph(UserContext context, GraphMutationSession graph)
        {
            graph.RequireKnownOutcome(this, _entityRoot);
            if (!graph.VisitEntity(this, global::TeaQL.Runtime.GraphMutationTraversal.Prepare)) return;
            if (TeaqlIsCancelledNew()) return;
            graph.DiscardRestoredFields("SalesLine", _entityRoot, TeaqlEntityKey(), _loadedSnapshot);
            var creating = TeaqlCreationIntent;
            var changed = creating || _markedForDeletion || _entityRoot.HasPending(TeaqlEntityKey());
            EntityCreation.RequireMutation(_creationState, Id, creating, changed, _loadedSnapshot);
            if (changed)
            {
            if (!creating && !_markedForDeletion)
            {
                if (!IsLoaded(SalesLine.__TeaqlFields.ID_PROPERTY_MEMBER))
                    throw new CheckException(new[] { new CheckResult { RuleId = "invalid_type", EntityType = "SalesLine", Location = ObjectLocation.Property(SalesLine.__TeaqlFields.ID_PROPERTY_MODEL), Message = "Mutation requires a fully loaded entity" } });
                if (!IsLoaded(SalesLine.__TeaqlFields.SALES_ORDER_PROPERTY_MEMBER))
                    throw new CheckException(new[] { new CheckResult { RuleId = "invalid_type", EntityType = "SalesLine", Location = ObjectLocation.Property(SalesLine.__TeaqlFields.SALES_ORDER_PROPERTY_MODEL), Message = "Mutation requires a fully loaded entity" } });
                if (!IsLoaded(SalesLine.__TeaqlFields.STOCK_ITEM_PROPERTY_MEMBER))
                    throw new CheckException(new[] { new CheckResult { RuleId = "invalid_type", EntityType = "SalesLine", Location = ObjectLocation.Property(SalesLine.__TeaqlFields.STOCK_ITEM_PROPERTY_MODEL), Message = "Mutation requires a fully loaded entity" } });
                if (!IsLoaded(SalesLine.__TeaqlFields.QUANTITY_PROPERTY_MEMBER))
                    throw new CheckException(new[] { new CheckResult { RuleId = "invalid_type", EntityType = "SalesLine", Location = ObjectLocation.Property(SalesLine.__TeaqlFields.QUANTITY_PROPERTY_MODEL), Message = "Mutation requires a fully loaded entity" } });
                if (!IsLoaded(SalesLine.__TeaqlFields.UNIT_PRICE_MINOR_PROPERTY_MEMBER))
                    throw new CheckException(new[] { new CheckResult { RuleId = "invalid_type", EntityType = "SalesLine", Location = ObjectLocation.Property(SalesLine.__TeaqlFields.UNIT_PRICE_MINOR_PROPERTY_MODEL), Message = "Mutation requires a fully loaded entity" } });
                if (!IsLoaded(SalesLine.__TeaqlFields.DISCOUNT_MINOR_PROPERTY_MEMBER))
                    throw new CheckException(new[] { new CheckResult { RuleId = "invalid_type", EntityType = "SalesLine", Location = ObjectLocation.Property(SalesLine.__TeaqlFields.DISCOUNT_MINOR_PROPERTY_MODEL), Message = "Mutation requires a fully loaded entity" } });
                if (!IsLoaded(SalesLine.__TeaqlFields.LINE_AMOUNT_MINOR_PROPERTY_MEMBER))
                    throw new CheckException(new[] { new CheckResult { RuleId = "invalid_type", EntityType = "SalesLine", Location = ObjectLocation.Property(SalesLine.__TeaqlFields.LINE_AMOUNT_MINOR_PROPERTY_MODEL), Message = "Mutation requires a fully loaded entity" } });
                if (!IsLoaded(SalesLine.__TeaqlFields.UNIT_COST_MINOR_PROPERTY_MEMBER))
                    throw new CheckException(new[] { new CheckResult { RuleId = "invalid_type", EntityType = "SalesLine", Location = ObjectLocation.Property(SalesLine.__TeaqlFields.UNIT_COST_MINOR_PROPERTY_MODEL), Message = "Mutation requires a fully loaded entity" } });
                if (!IsLoaded(SalesLine.__TeaqlFields.CREATE_TIME_PROPERTY_MEMBER))
                    throw new CheckException(new[] { new CheckResult { RuleId = "invalid_type", EntityType = "SalesLine", Location = ObjectLocation.Property(SalesLine.__TeaqlFields.CREATE_TIME_PROPERTY_MODEL), Message = "Mutation requires a fully loaded entity" } });
                if (!IsLoaded(SalesLine.__TeaqlFields.UPDATE_TIME_PROPERTY_MEMBER))
                    throw new CheckException(new[] { new CheckResult { RuleId = "invalid_type", EntityType = "SalesLine", Location = ObjectLocation.Property(SalesLine.__TeaqlFields.UPDATE_TIME_PROPERTY_MODEL), Message = "Mutation requires a fully loaded entity" } });
                if (!IsLoaded(SalesLine.__TeaqlFields.VERSION_PROPERTY_MEMBER))
                    throw new CheckException(new[] { new CheckResult { RuleId = "invalid_type", EntityType = "SalesLine", Location = ObjectLocation.Property(SalesLine.__TeaqlFields.VERSION_PROPERTY_MODEL), Message = "Mutation requires a fully loaded entity" } });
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
            for (var index = 0; index < ReturnCreditList.Count; index++)
            {
                var child = ReturnCreditList[index];
                if (child.TeaqlIsCancelledNew())
                {
                    child.TeaqlPrepareInputGraph(context, graph);
                    continue;
                }
                child.AttachRoot(_entityRoot);
                if ((child.TeaqlCreationIntent || child.IsLoaded("SalesLine")) && child.SalesLine != Id) child.UpdateSalesLineId(Id);
                try { child.TeaqlPrepareInputGraph(context, graph); }
                catch (CheckException error)
                {
                    var prefix = ObjectLocation.Property("return_credit_list").Index(index);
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
            for (var index = 0; index < ReturnCreditList.Count; index++)
            {
                try { ReturnCreditList[index].TeaqlPreflightGraph(context, graph); }
                catch (CheckException error)
                {
                    var prefix = ObjectLocation.Property("return_credit_list").Index(index);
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
            var teaqlOriginalSalesOrder = this.SalesOrder;
            var teaqlOriginalStockItem = this.StockItem;
            var teaqlOriginalQuantity = this.Quantity;
            var teaqlOriginalUnitPriceMinor = this.UnitPriceMinor;
            var teaqlOriginalDiscountMinor = this.DiscountMinor;
            var teaqlOriginalLineAmountMinor = this.LineAmountMinor;
            var teaqlOriginalUnitCostMinor = this.UnitCostMinor;
            var teaqlOriginalCreateTime = this.CreateTime;
            var teaqlOriginalUpdateTime = this.UpdateTime;
            var teaqlOriginalVersion = this.Version;
            graph.AfterRollback(() =>
            {
                var currentKey = TeaqlEntityKey();
                var later = restoreLedger != null ? _entityRoot.Change(currentKey) : null;
                var laterDeleted = restoreLedger != null && _entityRoot.IsDeleted(currentKey);
                if (later?.ContainsKey(SalesLine.__TeaqlFields.SALES_ORDER_PROPERTY_MODEL) == true && _loadedFields.Contains(SalesLine.__TeaqlFields.SALES_ORDER_PROPERTY_MEMBER))
                {
                    teaqlOriginalSalesOrder = this.SalesOrder;
                    teaqlOriginalLoadedFields.Add(SalesLine.__TeaqlFields.SALES_ORDER_PROPERTY_MEMBER);
                }
                if (later?.ContainsKey(SalesLine.__TeaqlFields.STOCK_ITEM_PROPERTY_MODEL) == true && _loadedFields.Contains(SalesLine.__TeaqlFields.STOCK_ITEM_PROPERTY_MEMBER))
                {
                    teaqlOriginalStockItem = this.StockItem;
                    teaqlOriginalLoadedFields.Add(SalesLine.__TeaqlFields.STOCK_ITEM_PROPERTY_MEMBER);
                }
                if (later?.ContainsKey(SalesLine.__TeaqlFields.QUANTITY_PROPERTY_MODEL) == true && _loadedFields.Contains(SalesLine.__TeaqlFields.QUANTITY_PROPERTY_MEMBER))
                {
                    teaqlOriginalQuantity = this.Quantity;
                    teaqlOriginalLoadedFields.Add(SalesLine.__TeaqlFields.QUANTITY_PROPERTY_MEMBER);
                }
                if (later?.ContainsKey(SalesLine.__TeaqlFields.UNIT_PRICE_MINOR_PROPERTY_MODEL) == true && _loadedFields.Contains(SalesLine.__TeaqlFields.UNIT_PRICE_MINOR_PROPERTY_MEMBER))
                {
                    teaqlOriginalUnitPriceMinor = this.UnitPriceMinor;
                    teaqlOriginalLoadedFields.Add(SalesLine.__TeaqlFields.UNIT_PRICE_MINOR_PROPERTY_MEMBER);
                }
                if (later?.ContainsKey(SalesLine.__TeaqlFields.DISCOUNT_MINOR_PROPERTY_MODEL) == true && _loadedFields.Contains(SalesLine.__TeaqlFields.DISCOUNT_MINOR_PROPERTY_MEMBER))
                {
                    teaqlOriginalDiscountMinor = this.DiscountMinor;
                    teaqlOriginalLoadedFields.Add(SalesLine.__TeaqlFields.DISCOUNT_MINOR_PROPERTY_MEMBER);
                }
                if (later?.ContainsKey(SalesLine.__TeaqlFields.LINE_AMOUNT_MINOR_PROPERTY_MODEL) == true && _loadedFields.Contains(SalesLine.__TeaqlFields.LINE_AMOUNT_MINOR_PROPERTY_MEMBER))
                {
                    teaqlOriginalLineAmountMinor = this.LineAmountMinor;
                    teaqlOriginalLoadedFields.Add(SalesLine.__TeaqlFields.LINE_AMOUNT_MINOR_PROPERTY_MEMBER);
                }
                if (later?.ContainsKey(SalesLine.__TeaqlFields.UNIT_COST_MINOR_PROPERTY_MODEL) == true && _loadedFields.Contains(SalesLine.__TeaqlFields.UNIT_COST_MINOR_PROPERTY_MEMBER))
                {
                    teaqlOriginalUnitCostMinor = this.UnitCostMinor;
                    teaqlOriginalLoadedFields.Add(SalesLine.__TeaqlFields.UNIT_COST_MINOR_PROPERTY_MEMBER);
                }
                if (later?.ContainsKey(SalesLine.__TeaqlFields.CREATE_TIME_PROPERTY_MODEL) == true && _loadedFields.Contains(SalesLine.__TeaqlFields.CREATE_TIME_PROPERTY_MEMBER))
                {
                    teaqlOriginalCreateTime = this.CreateTime;
                    teaqlOriginalLoadedFields.Add(SalesLine.__TeaqlFields.CREATE_TIME_PROPERTY_MEMBER);
                }
                if (later?.ContainsKey(SalesLine.__TeaqlFields.UPDATE_TIME_PROPERTY_MODEL) == true && _loadedFields.Contains(SalesLine.__TeaqlFields.UPDATE_TIME_PROPERTY_MEMBER))
                {
                    teaqlOriginalUpdateTime = this.UpdateTime;
                    teaqlOriginalLoadedFields.Add(SalesLine.__TeaqlFields.UPDATE_TIME_PROPERTY_MEMBER);
                }

                this.Id = teaqlOriginalId;
                this.SalesOrder = teaqlOriginalSalesOrder;
                this.StockItem = teaqlOriginalStockItem;
                this.Quantity = teaqlOriginalQuantity;
                this.UnitPriceMinor = teaqlOriginalUnitPriceMinor;
                this.DiscountMinor = teaqlOriginalDiscountMinor;
                this.LineAmountMinor = teaqlOriginalLineAmountMinor;
                this.UnitCostMinor = teaqlOriginalUnitCostMinor;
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
            foreach (var child in ReturnCreditList) await child.TeaqlReserveGraphIdentitiesAsync(graph);
            await global::System.Threading.Tasks.Task.CompletedTask;
        }

        internal async global::System.Threading.Tasks.Task<SalesLine> TeaqlSaveWithinGraphAsync(UserContext context,
            GraphMutationSession graph, MutationTraceScope? parentScope = null)
        {
            if (!graph.VisitEntity(this, global::TeaQL.Runtime.GraphMutationTraversal.Write)) return this;
            if (TeaqlIsCancelledNew()) return this;
            var creating = TeaqlCreationIntent;
            if (!creating && !_markedForDeletion && !_entityRoot.HasPending(TeaqlEntityKey()))
            {
                var cleanScope = graph.Scope("SalesLine",
                    Id.HasValue ? checked((ulong)Id.Value) : null, _comment, parentScope);
                await TeaqlSaveChildrenAsync(context, graph, cleanScope);
                return this;
            }
            var scope = graph.Scope("SalesLine",
                Id.HasValue ? checked((ulong)Id.Value) : null, _comment, parentScope);
            var mutationResult = await graph.MutatePreparedAsync(this, scope);
            if (mutationResult.PersistedRecord == null)
                throw new InvalidOperationException("Mutation provider did not return authoritative persisted state for SalesLine");
            var saved = FromRecord(mutationResult.PersistedRecord);
            var committedSnapshot = saved._loadedSnapshot;
            graph.AcceptSavedState(() => _loadedSnapshot = committedSnapshot);
            var oldKey = TeaqlEntityKey();
            this.Id = saved.Id;
            this.SalesOrder = saved.SalesOrder;
            this.StockItem = saved.StockItem;
            this.Quantity = saved.Quantity;
            this.UnitPriceMinor = saved.UnitPriceMinor;
            this.DiscountMinor = saved.DiscountMinor;
            this.LineAmountMinor = saved.LineAmountMinor;
            this.UnitCostMinor = saved.UnitCostMinor;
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
            for (var index = 0; index < ReturnCreditList.Count; index++)
            {
                var child = ReturnCreditList[index];
                if (child.TeaqlIsCancelledNew()) continue;
                child.AttachRoot(_entityRoot);
                if ((child.TeaqlCreationIntent || child.IsLoaded("SalesLine")) && child.SalesLine != Id) child.UpdateSalesLineId(Id);
                try { await child.TeaqlSaveWithinGraphAsync(context, graph, scope); }
                catch (CheckException error)
                {
                    var prefix = ObjectLocation.Property("return_credit_list").Index(index);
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
                        if (IsLoaded(SalesLine.__TeaqlFields.ID_PROPERTY_MEMBER)) record[SalesLine.__TeaqlFields.ID_PROPERTY_STORAGE] = TeaqlValue(Id);
                        if (IsLoaded(SalesLine.__TeaqlFields.SALES_ORDER_PROPERTY_MEMBER)) record[SalesLine.__TeaqlFields.SALES_ORDER_PROPERTY_STORAGE] = TeaqlValue(SalesOrder);
                        if (IsLoaded(SalesLine.__TeaqlFields.STOCK_ITEM_PROPERTY_MEMBER)) record[SalesLine.__TeaqlFields.STOCK_ITEM_PROPERTY_STORAGE] = TeaqlValue(StockItem);
                        if (IsLoaded(SalesLine.__TeaqlFields.QUANTITY_PROPERTY_MEMBER)) record[SalesLine.__TeaqlFields.QUANTITY_PROPERTY_STORAGE] = TeaqlValue(Quantity);
                        if (IsLoaded(SalesLine.__TeaqlFields.UNIT_PRICE_MINOR_PROPERTY_MEMBER)) record[SalesLine.__TeaqlFields.UNIT_PRICE_MINOR_PROPERTY_STORAGE] = TeaqlValue(UnitPriceMinor);
                        if (IsLoaded(SalesLine.__TeaqlFields.DISCOUNT_MINOR_PROPERTY_MEMBER)) record[SalesLine.__TeaqlFields.DISCOUNT_MINOR_PROPERTY_STORAGE] = TeaqlValue(DiscountMinor);
                        if (IsLoaded(SalesLine.__TeaqlFields.LINE_AMOUNT_MINOR_PROPERTY_MEMBER)) record[SalesLine.__TeaqlFields.LINE_AMOUNT_MINOR_PROPERTY_STORAGE] = TeaqlValue(LineAmountMinor);
                        if (IsLoaded(SalesLine.__TeaqlFields.UNIT_COST_MINOR_PROPERTY_MEMBER)) record[SalesLine.__TeaqlFields.UNIT_COST_MINOR_PROPERTY_STORAGE] = TeaqlValue(UnitCostMinor);
                        if (IsLoaded(SalesLine.__TeaqlFields.CREATE_TIME_PROPERTY_MEMBER)) record[SalesLine.__TeaqlFields.CREATE_TIME_PROPERTY_STORAGE] = TeaqlValue(CreateTime);
                        if (IsLoaded(SalesLine.__TeaqlFields.UPDATE_TIME_PROPERTY_MEMBER)) record[SalesLine.__TeaqlFields.UPDATE_TIME_PROPERTY_STORAGE] = TeaqlValue(UpdateTime);
                        if (IsLoaded(SalesLine.__TeaqlFields.VERSION_PROPERTY_MEMBER)) record[SalesLine.__TeaqlFields.VERSION_PROPERTY_STORAGE] = TeaqlValue(Version);
            return new LoadedScalarSnapshot(TeaqlEntityKey(), record, origin);
        }

        // Repair native scalar values cancelled against an owner/version-qualified baseline.
        // Do not change identity, loading state, or relations through serialization.
        private void TeaqlRestoreFixedValues(Record record)
        {
                    if (record.TryGetValue(SalesLine.__TeaqlFields.SALES_ORDER_PROPERTY_STORAGE, out var salesOrderValue))
                        this.SalesOrder = salesOrderValue.Raw == null ? null : Convert.ToInt64(salesOrderValue.Raw);

                    if (record.TryGetValue(SalesLine.__TeaqlFields.STOCK_ITEM_PROPERTY_STORAGE, out var stockItemValue))
                        this.StockItem = stockItemValue.Raw == null ? null : Convert.ToInt64(stockItemValue.Raw);

                    if (record.TryGetValue(SalesLine.__TeaqlFields.QUANTITY_PROPERTY_STORAGE, out var quantityValue))
                        this.Quantity = quantityValue.Raw == null ? null : Convert.ToInt64(quantityValue.Raw);

                    if (record.TryGetValue(SalesLine.__TeaqlFields.UNIT_PRICE_MINOR_PROPERTY_STORAGE, out var unitPriceMinorValue))
                        this.UnitPriceMinor = unitPriceMinorValue.Raw == null ? null : Convert.ToInt64(unitPriceMinorValue.Raw);

                    if (record.TryGetValue(SalesLine.__TeaqlFields.DISCOUNT_MINOR_PROPERTY_STORAGE, out var discountMinorValue))
                        this.DiscountMinor = discountMinorValue.Raw == null ? null : Convert.ToInt64(discountMinorValue.Raw);

                    if (record.TryGetValue(SalesLine.__TeaqlFields.LINE_AMOUNT_MINOR_PROPERTY_STORAGE, out var lineAmountMinorValue))
                        this.LineAmountMinor = lineAmountMinorValue.Raw == null ? null : Convert.ToInt64(lineAmountMinorValue.Raw);

                    if (record.TryGetValue(SalesLine.__TeaqlFields.UNIT_COST_MINOR_PROPERTY_STORAGE, out var unitCostMinorValue))
                        this.UnitCostMinor = unitCostMinorValue.Raw == null ? null : Convert.ToInt64(unitCostMinorValue.Raw);

                    if (record.TryGetValue(SalesLine.__TeaqlFields.CREATE_TIME_PROPERTY_STORAGE, out var createTimeValue))
                        this.CreateTime = createTimeValue.Raw == null ? null : TeaqlDateTime(createTimeValue);

                    if (record.TryGetValue(SalesLine.__TeaqlFields.UPDATE_TIME_PROPERTY_STORAGE, out var updateTimeValue))
                        this.UpdateTime = updateTimeValue.Raw == null ? null : TeaqlDateTime(updateTimeValue);


        }

        public InsertCommand ToInsertCommand()
        {
            var record = new Record();
                    if (Id.HasValue) record[SalesLine.__TeaqlFields.ID_PROPERTY_STORAGE] = new Value.I64Value(Id.Value);

                    if (SalesOrder.HasValue) record[SalesLine.__TeaqlFields.SALES_ORDER_PROPERTY_STORAGE] = new Value.I64Value(SalesOrder.Value);

                    if (StockItem.HasValue) record[SalesLine.__TeaqlFields.STOCK_ITEM_PROPERTY_STORAGE] = new Value.I64Value(StockItem.Value);

                    if (Quantity.HasValue) record[SalesLine.__TeaqlFields.QUANTITY_PROPERTY_STORAGE] = new Value.I64Value(Quantity.Value);

                    if (UnitPriceMinor.HasValue) record[SalesLine.__TeaqlFields.UNIT_PRICE_MINOR_PROPERTY_STORAGE] = new Value.I64Value(UnitPriceMinor.Value);

                    if (DiscountMinor.HasValue) record[SalesLine.__TeaqlFields.DISCOUNT_MINOR_PROPERTY_STORAGE] = new Value.I64Value(DiscountMinor.Value);

                    if (LineAmountMinor.HasValue) record[SalesLine.__TeaqlFields.LINE_AMOUNT_MINOR_PROPERTY_STORAGE] = new Value.I64Value(LineAmountMinor.Value);

                    if (UnitCostMinor.HasValue) record[SalesLine.__TeaqlFields.UNIT_COST_MINOR_PROPERTY_STORAGE] = new Value.I64Value(UnitCostMinor.Value);

                    if (CreateTime.HasValue) record[SalesLine.__TeaqlFields.CREATE_TIME_PROPERTY_STORAGE] = new Value.TimestampValue(new DateTimeOffset(CreateTime.Value).ToUnixTimeMilliseconds());

                    if (UpdateTime.HasValue) record[SalesLine.__TeaqlFields.UPDATE_TIME_PROPERTY_STORAGE] = new Value.TimestampValue(new DateTimeOffset(UpdateTime.Value).ToUnixTimeMilliseconds());

                    if (Version.HasValue) record[SalesLine.__TeaqlFields.VERSION_PROPERTY_STORAGE] = new Value.I64Value(Version.Value);

            return new InsertCommand { Entity = "SalesLine", Values = record };
        }

        public UpdateCommand ToUpdateCommand()
        {
            var record = new Record();
                    if (SalesOrder.HasValue) record[SalesLine.__TeaqlFields.SALES_ORDER_PROPERTY_STORAGE] = new Value.I64Value(SalesOrder.Value);

                    if (StockItem.HasValue) record[SalesLine.__TeaqlFields.STOCK_ITEM_PROPERTY_STORAGE] = new Value.I64Value(StockItem.Value);

                    if (Quantity.HasValue) record[SalesLine.__TeaqlFields.QUANTITY_PROPERTY_STORAGE] = new Value.I64Value(Quantity.Value);

                    if (UnitPriceMinor.HasValue) record[SalesLine.__TeaqlFields.UNIT_PRICE_MINOR_PROPERTY_STORAGE] = new Value.I64Value(UnitPriceMinor.Value);

                    if (DiscountMinor.HasValue) record[SalesLine.__TeaqlFields.DISCOUNT_MINOR_PROPERTY_STORAGE] = new Value.I64Value(DiscountMinor.Value);

                    if (LineAmountMinor.HasValue) record[SalesLine.__TeaqlFields.LINE_AMOUNT_MINOR_PROPERTY_STORAGE] = new Value.I64Value(LineAmountMinor.Value);

                    if (UnitCostMinor.HasValue) record[SalesLine.__TeaqlFields.UNIT_COST_MINOR_PROPERTY_STORAGE] = new Value.I64Value(UnitCostMinor.Value);

                    if (CreateTime.HasValue) record[SalesLine.__TeaqlFields.CREATE_TIME_PROPERTY_STORAGE] = new Value.TimestampValue(new DateTimeOffset(CreateTime.Value).ToUnixTimeMilliseconds());

                    if (UpdateTime.HasValue) record[SalesLine.__TeaqlFields.UPDATE_TIME_PROPERTY_STORAGE] = new Value.TimestampValue(new DateTimeOffset(UpdateTime.Value).ToUnixTimeMilliseconds());

                    if (Version.HasValue) record[SalesLine.__TeaqlFields.VERSION_PROPERTY_STORAGE] = new Value.I64Value(Version.Value);

            return new UpdateCommand { 
                Entity = "SalesLine", 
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
                Entity = "SalesLine",
                Id = new Value.I64Value(Id.Value),
                Version = new Value.I64Value(_entityRoot.OriginalVersion(TeaqlEntityKey()) ?? Version.Value)
            };
        }

        public SelectQuery ToSelectQuery()
        {
            return new SelectQuery("SalesLine");
        }

                public SalesLine UpdateId(long? value)
                {
                    this.Id = value;
                    MarkLoaded(SalesLine.__TeaqlFields.ID_PROPERTY_MEMBER);
                    _entityRoot.Set(TeaqlEntityKey(), SalesLine.__TeaqlFields.ID_PROPERTY_STORAGE, TeaqlValue(value));
                    return this;
                }

                public SalesLine UpdateSalesOrder(long? value)
                {
                    if (this.SalesOrder != value) this.SalesOrderEntity = null;
                    this.SalesOrder = value;
                    MarkLoaded(SalesLine.__TeaqlFields.SALES_ORDER_PROPERTY_MEMBER);
                    _entityRoot.Set(TeaqlEntityKey(), SalesLine.__TeaqlFields.SALES_ORDER_PROPERTY_STORAGE, TeaqlValue(value));
                    return this;
                }

                public SalesLine UpdateStockItem(long? value)
                {
                    if (this.StockItem != value) this.StockItemEntity = null;
                    this.StockItem = value;
                    MarkLoaded(SalesLine.__TeaqlFields.STOCK_ITEM_PROPERTY_MEMBER);
                    _entityRoot.Set(TeaqlEntityKey(), SalesLine.__TeaqlFields.STOCK_ITEM_PROPERTY_STORAGE, TeaqlValue(value));
                    return this;
                }

                public SalesLine UpdateQuantity(long? value)
                {
                    this.Quantity = value;
                    MarkLoaded(SalesLine.__TeaqlFields.QUANTITY_PROPERTY_MEMBER);
                    _entityRoot.Set(TeaqlEntityKey(), SalesLine.__TeaqlFields.QUANTITY_PROPERTY_STORAGE, TeaqlValue(value));
                    return this;
                }

                public SalesLine UpdateUnitPriceMinor(long? value)
                {
                    this.UnitPriceMinor = value;
                    MarkLoaded(SalesLine.__TeaqlFields.UNIT_PRICE_MINOR_PROPERTY_MEMBER);
                    _entityRoot.Set(TeaqlEntityKey(), SalesLine.__TeaqlFields.UNIT_PRICE_MINOR_PROPERTY_STORAGE, TeaqlValue(value));
                    return this;
                }

                public SalesLine UpdateDiscountMinor(long? value)
                {
                    this.DiscountMinor = value;
                    MarkLoaded(SalesLine.__TeaqlFields.DISCOUNT_MINOR_PROPERTY_MEMBER);
                    _entityRoot.Set(TeaqlEntityKey(), SalesLine.__TeaqlFields.DISCOUNT_MINOR_PROPERTY_STORAGE, TeaqlValue(value));
                    return this;
                }

                public SalesLine UpdateLineAmountMinor(long? value)
                {
                    this.LineAmountMinor = value;
                    MarkLoaded(SalesLine.__TeaqlFields.LINE_AMOUNT_MINOR_PROPERTY_MEMBER);
                    _entityRoot.Set(TeaqlEntityKey(), SalesLine.__TeaqlFields.LINE_AMOUNT_MINOR_PROPERTY_STORAGE, TeaqlValue(value));
                    return this;
                }

                public SalesLine UpdateUnitCostMinor(long? value)
                {
                    this.UnitCostMinor = value;
                    MarkLoaded(SalesLine.__TeaqlFields.UNIT_COST_MINOR_PROPERTY_MEMBER);
                    _entityRoot.Set(TeaqlEntityKey(), SalesLine.__TeaqlFields.UNIT_COST_MINOR_PROPERTY_STORAGE, TeaqlValue(value));
                    return this;
                }

                public SalesLine UpdateCreateTime(DateTime? value)
                {
                    this.CreateTime = value;
                    MarkLoaded(SalesLine.__TeaqlFields.CREATE_TIME_PROPERTY_MEMBER);
                    _entityRoot.Set(TeaqlEntityKey(), SalesLine.__TeaqlFields.CREATE_TIME_PROPERTY_STORAGE, TeaqlValue(value));
                    return this;
                }

                public SalesLine UpdateUpdateTime(DateTime? value)
                {
                    this.UpdateTime = value;
                    MarkLoaded(SalesLine.__TeaqlFields.UPDATE_TIME_PROPERTY_MEMBER);
                    _entityRoot.Set(TeaqlEntityKey(), SalesLine.__TeaqlFields.UPDATE_TIME_PROPERTY_STORAGE, TeaqlValue(value));
                    return this;
                }

                public SalesLine UpdateVersion(long? value)
                {
                    this.Version = value;
                    MarkLoaded(SalesLine.__TeaqlFields.VERSION_PROPERTY_MEMBER);
                    _entityRoot.Set(TeaqlEntityKey(), SalesLine.__TeaqlFields.VERSION_PROPERTY_STORAGE, TeaqlValue(value));
                    return this;
                }
                public SalesLine UpdateSalesOrder(SalesOrder value)
                {
                    UpdateSalesOrder(value?.Id);
                    this.SalesOrderEntity = value;
                    return this;
                }


                public SalesLine UpdateSalesOrderId(long? value)
                {
                    return UpdateSalesOrder(value);
                }


                public SalesLine UpdateStockItem(StockItem value)
                {
                    UpdateStockItem(value?.Id);
                    this.StockItemEntity = value;
                    return this;
                }


                public SalesLine UpdateStockItemId(long? value)
                {
                    return UpdateStockItem(value);
                }

    }
}