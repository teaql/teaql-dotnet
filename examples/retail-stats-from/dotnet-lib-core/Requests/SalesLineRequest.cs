using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using TeaQL.Core;
using TeaQL.Runtime;
using Generated.Models;

namespace Generated.Requests
{
    public class SalesLineRequest
    {
        private SelectQuery _query;
        private string? _purpose;
        private string? _comment;
        private bool _countRequested;
        private readonly List<DynamicSearchWarning> _dynamicSearchWarnings = new();
        private static object TeaqlQueryValue(object value) =>
            value is TimeSpan time
                ? time.ToString(@"hh\:mm\:ss", System.Globalization.CultureInfo.InvariantCulture)
                : value;

        public SalesLineRequest()
        {
            _query = new SelectQuery("SalesLine");
            _query.Project("id");
            _query.Project("version");
            _query.AndFilter(new FilterExpression { Operator = "gt", Field = "version", Expected = 0L });
        }

        public SelectQuery GetQuery() => _query;

        public SalesLineRequest FilterByJson(string source, Action<DynamicSearchWarning>? warn = null)
        {
            var result = DynamicSearch.MergeGeneratedScalar(_query, source, GeneratedSearchModels.Models, warn);
            _query = result.Query;
            _dynamicSearchWarnings.AddRange(result.Warnings);
            return this;
        }

        public IReadOnlyList<DynamicSearchWarning> DynamicSearchWarnings => _dynamicSearchWarnings.ToArray();

        public SalesLineRequest WithDeletedRows()
        {
            _query.Filters.RemoveAll(filter => filter.Field == "version" && filter.Operator == "gt");
            return this;
        }

        public SalesLineRequest DeletedRowsOnly()
        {
            WithDeletedRows();
            _query.AndFilter(new FilterExpression { Operator = "lt", Field = "version", Expected = 0L });
            return this;
        }

        public SalesLineRequest Comment(string c)
        {
            _query.Comment(c);
            _comment = c;
            return this;
        }

        public ExecutableSalesLineRequest Purpose(string p)
        {
            p = QueryIntent.RequirePurpose(p);
            _query.Purpose(p);
            _purpose = p;
            return new ExecutableSalesLineRequest(
                ExecuteForListInternalAsync,
                ExecuteForOneInternalAsync,
                ExecuteForListWithMetadataInternalAsync,
                ExecuteForStreamInternalAsync,
                c => Comment(c),
                EnsureIntent);
        }

        public SalesLineRequest OptimizeForContinuousPageFetch()
        {
            _query.OptimizeForContinuousPageFetch();
            return this;
        }

        public SalesLineRequest OptimizeForContinuousPageFetchWith(string namespaceName, int ttlSeconds)
        {
            _query.OptimizeForContinuousPageFetchWith(namespaceName, ttlSeconds);
            return this;
        }

        public SalesLineRequest OptimizePaginationWithIdSet()
        {
            _query.OptimizePaginationWithIdSet();
            return this;
        }

        public SalesLineRequest OptimizePaginationWithIdSet(string namespaceName, int ttlSeconds, int maxIds)
        {
            _query.OptimizePaginationWithIdSet(namespaceName, ttlSeconds, maxIds);
            return this;
        }

        public SalesLineRequest TopNProbeParentThreshold(int threshold)
        {
            _query.TopNProbeParentThreshold(threshold);
            return this;
        }

        public SalesLineRequest Limit(int n)
        {
            _query.Limit(n);
            return this;
        }

        public SalesLineRequest Offset(int n)
        {
            _query.Offset(n);
            return this;
        }

        public SalesLineRequest SelectSelfFields()
        {
            _query.Project(global::Generated.Models.SalesLine.__TeaqlFields.ID_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.SalesLine.__TeaqlFields.SALES_ORDER_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.SalesLine.__TeaqlFields.STOCK_ITEM_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.SalesLine.__TeaqlFields.QUANTITY_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.SalesLine.__TeaqlFields.UNIT_PRICE_MINOR_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.SalesLine.__TeaqlFields.DISCOUNT_MINOR_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.SalesLine.__TeaqlFields.LINE_AMOUNT_MINOR_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.SalesLine.__TeaqlFields.UNIT_COST_MINOR_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.SalesLine.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.SalesLine.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.SalesLine.__TeaqlFields.VERSION_PROPERTY_QUERY);
            return this;
        }

                public SalesLineRequest SelectId()
                {
                    _query.Project(global::Generated.Models.SalesLine.__TeaqlFields.ID_PROPERTY_QUERY);
                    return this;
                }



                public SalesLineRequest SelectQuantity()
                {
                    _query.Project(global::Generated.Models.SalesLine.__TeaqlFields.QUANTITY_PROPERTY_QUERY);
                    return this;
                }

                public SalesLineRequest SelectUnitPriceMinor()
                {
                    _query.Project(global::Generated.Models.SalesLine.__TeaqlFields.UNIT_PRICE_MINOR_PROPERTY_QUERY);
                    return this;
                }

                public SalesLineRequest SelectDiscountMinor()
                {
                    _query.Project(global::Generated.Models.SalesLine.__TeaqlFields.DISCOUNT_MINOR_PROPERTY_QUERY);
                    return this;
                }

                public SalesLineRequest SelectLineAmountMinor()
                {
                    _query.Project(global::Generated.Models.SalesLine.__TeaqlFields.LINE_AMOUNT_MINOR_PROPERTY_QUERY);
                    return this;
                }

                public SalesLineRequest SelectUnitCostMinor()
                {
                    _query.Project(global::Generated.Models.SalesLine.__TeaqlFields.UNIT_COST_MINOR_PROPERTY_QUERY);
                    return this;
                }

                public SalesLineRequest SelectCreateTime()
                {
                    _query.Project(global::Generated.Models.SalesLine.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY);
                    return this;
                }

                public SalesLineRequest SelectUpdateTime()
                {
                    _query.Project(global::Generated.Models.SalesLine.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY);
                    return this;
                }

                public SalesLineRequest SelectVersion()
                {
                    _query.Project(global::Generated.Models.SalesLine.__TeaqlFields.VERSION_PROPERTY_QUERY);
                    return this;
                }

                public SalesLineRequest SelectSalesOrder()
                {
                    return SelectSalesOrderWith(new SalesOrderRequest());
                }

                public SalesLineRequest SelectSalesOrderWith(SalesOrderRequest related)
                {
                    _query.Project(global::Generated.Models.SalesLine.__TeaqlFields.SALES_ORDER_PROPERTY_QUERY);
                    _query.ForwardRelationQuery(global::Generated.Models.SalesLine.__TeaqlFields.SALES_ORDER_PROPERTY_MEMBER, "SalesOrder", global::Generated.Models.SalesLine.__TeaqlFields.SALES_ORDER_PROPERTY_QUERY, related.GetQuery());
                    _query.RelationLoads[^1] = _query.RelationLoads[^1] with {
                        Operation = new QueryOperation("relation", "SelectSalesOrderWith", Relation: global::Generated.Models.SalesLine.__TeaqlFields.SALES_ORDER_PROPERTY_MEMBER)
                    };
                    return this;
                }
                public SalesLineRequest SelectStockItem()
                {
                    return SelectStockItemWith(new StockItemRequest());
                }

                public SalesLineRequest SelectStockItemWith(StockItemRequest related)
                {
                    _query.Project(global::Generated.Models.SalesLine.__TeaqlFields.STOCK_ITEM_PROPERTY_QUERY);
                    _query.ForwardRelationQuery(global::Generated.Models.SalesLine.__TeaqlFields.STOCK_ITEM_PROPERTY_MEMBER, "StockItem", global::Generated.Models.SalesLine.__TeaqlFields.STOCK_ITEM_PROPERTY_QUERY, related.GetQuery());
                    _query.RelationLoads[^1] = _query.RelationLoads[^1] with {
                        Operation = new QueryOperation("relation", "SelectStockItemWith", Relation: global::Generated.Models.SalesLine.__TeaqlFields.STOCK_ITEM_PROPERTY_MEMBER)
                    };
                    return this;
                }
                public SalesLineRequest WithSalesOrderMatching(SalesOrderRequest related)
                {
                    _query.AndFilter(Expr.InSubquery(global::Generated.Models.SalesLine.__TeaqlFields.SALES_ORDER_PROPERTY_QUERY, GeneratedRuntimeModule.Module.Metadata.GetEntity("SalesOrder")!, related.GetQuery(), "id"));
                    return this;
                }

                public SalesLineRequest WithoutSalesOrderMatching(SalesOrderRequest related)
                {
                    _query.AndFilter(Expr.NotInSubquery(global::Generated.Models.SalesLine.__TeaqlFields.SALES_ORDER_PROPERTY_QUERY, GeneratedRuntimeModule.Module.Metadata.GetEntity("SalesOrder")!, related.GetQuery(), "id"));
                    return this;
                }
                public SalesLineRequest WithStockItemMatching(StockItemRequest related)
                {
                    _query.AndFilter(Expr.InSubquery(global::Generated.Models.SalesLine.__TeaqlFields.STOCK_ITEM_PROPERTY_QUERY, GeneratedRuntimeModule.Module.Metadata.GetEntity("StockItem")!, related.GetQuery(), "id"));
                    return this;
                }

                public SalesLineRequest WithoutStockItemMatching(StockItemRequest related)
                {
                    _query.AndFilter(Expr.NotInSubquery(global::Generated.Models.SalesLine.__TeaqlFields.STOCK_ITEM_PROPERTY_QUERY, GeneratedRuntimeModule.Module.Metadata.GetEntity("StockItem")!, related.GetQuery(), "id"));
                    return this;
                }

                public SalesLineRequest WithIdIs(object val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.SalesLine.__TeaqlFields.ID_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesLineRequest WithIdIsNot(object val)
                {
                    _query.AndFilter(Expr.Ne(global::Generated.Models.SalesLine.__TeaqlFields.ID_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesLineRequest WithIdIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.SalesLine.__TeaqlFields.ID_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public SalesLineRequest WithIdNotIn(params object[] vals)
                {
                    _query.AndFilter(Expr.NotIn(global::Generated.Models.SalesLine.__TeaqlFields.ID_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public SalesLineRequest WithIdGreaterThan(object val)
                {
                    _query.AndFilter(Expr.Gt(global::Generated.Models.SalesLine.__TeaqlFields.ID_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesLineRequest WithIdGreaterThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Gte(global::Generated.Models.SalesLine.__TeaqlFields.ID_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesLineRequest WithIdLessThan(object val)
                {
                    _query.AndFilter(Expr.Lt(global::Generated.Models.SalesLine.__TeaqlFields.ID_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesLineRequest WithIdLessThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Lte(global::Generated.Models.SalesLine.__TeaqlFields.ID_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesLineRequest WithIdBetween(object lower, object upper)
                {
                    _query.AndFilter(Expr.Between(global::Generated.Models.SalesLine.__TeaqlFields.ID_PROPERTY_QUERY, TeaqlQueryValue(lower), TeaqlQueryValue(upper)));
                    return this;
                }

                public SalesLineRequest WithIdIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.SalesLine.__TeaqlFields.ID_PROPERTY_QUERY));
                    return this;
                }

                public SalesLineRequest WithIdIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.SalesLine.__TeaqlFields.ID_PROPERTY_QUERY));
                    return this;
                }

                public SalesLineRequest FilterBySalesOrder(object val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.SalesLine.__TeaqlFields.SALES_ORDER_PROPERTY_QUERY, val));
                    return this;
                }

                public SalesLineRequest FilterBySalesOrderIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.SalesLine.__TeaqlFields.SALES_ORDER_PROPERTY_QUERY, vals));
                    return this;
                }

                public SalesLineRequest WithSalesOrderIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.SalesLine.__TeaqlFields.SALES_ORDER_PROPERTY_QUERY));
                    return this;
                }

                public SalesLineRequest WithSalesOrderIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.SalesLine.__TeaqlFields.SALES_ORDER_PROPERTY_QUERY));
                    return this;
                }

                public SalesLineRequest FilterByStockItem(object val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.SalesLine.__TeaqlFields.STOCK_ITEM_PROPERTY_QUERY, val));
                    return this;
                }

                public SalesLineRequest FilterByStockItemIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.SalesLine.__TeaqlFields.STOCK_ITEM_PROPERTY_QUERY, vals));
                    return this;
                }

                public SalesLineRequest WithStockItemIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.SalesLine.__TeaqlFields.STOCK_ITEM_PROPERTY_QUERY));
                    return this;
                }

                public SalesLineRequest WithStockItemIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.SalesLine.__TeaqlFields.STOCK_ITEM_PROPERTY_QUERY));
                    return this;
                }

                public SalesLineRequest WithQuantityIs(object val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.SalesLine.__TeaqlFields.QUANTITY_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesLineRequest WithQuantityIsNot(object val)
                {
                    _query.AndFilter(Expr.Ne(global::Generated.Models.SalesLine.__TeaqlFields.QUANTITY_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesLineRequest WithQuantityIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.SalesLine.__TeaqlFields.QUANTITY_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public SalesLineRequest WithQuantityNotIn(params object[] vals)
                {
                    _query.AndFilter(Expr.NotIn(global::Generated.Models.SalesLine.__TeaqlFields.QUANTITY_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public SalesLineRequest WithQuantityGreaterThan(object val)
                {
                    _query.AndFilter(Expr.Gt(global::Generated.Models.SalesLine.__TeaqlFields.QUANTITY_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesLineRequest WithQuantityGreaterThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Gte(global::Generated.Models.SalesLine.__TeaqlFields.QUANTITY_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesLineRequest WithQuantityLessThan(object val)
                {
                    _query.AndFilter(Expr.Lt(global::Generated.Models.SalesLine.__TeaqlFields.QUANTITY_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesLineRequest WithQuantityLessThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Lte(global::Generated.Models.SalesLine.__TeaqlFields.QUANTITY_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesLineRequest WithQuantityBetween(object lower, object upper)
                {
                    _query.AndFilter(Expr.Between(global::Generated.Models.SalesLine.__TeaqlFields.QUANTITY_PROPERTY_QUERY, TeaqlQueryValue(lower), TeaqlQueryValue(upper)));
                    return this;
                }

                public SalesLineRequest WithQuantityIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.SalesLine.__TeaqlFields.QUANTITY_PROPERTY_QUERY));
                    return this;
                }

                public SalesLineRequest WithQuantityIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.SalesLine.__TeaqlFields.QUANTITY_PROPERTY_QUERY));
                    return this;
                }

                public SalesLineRequest WithUnitPriceMinorIs(object val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.SalesLine.__TeaqlFields.UNIT_PRICE_MINOR_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesLineRequest WithUnitPriceMinorIsNot(object val)
                {
                    _query.AndFilter(Expr.Ne(global::Generated.Models.SalesLine.__TeaqlFields.UNIT_PRICE_MINOR_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesLineRequest WithUnitPriceMinorIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.SalesLine.__TeaqlFields.UNIT_PRICE_MINOR_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public SalesLineRequest WithUnitPriceMinorNotIn(params object[] vals)
                {
                    _query.AndFilter(Expr.NotIn(global::Generated.Models.SalesLine.__TeaqlFields.UNIT_PRICE_MINOR_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public SalesLineRequest WithUnitPriceMinorGreaterThan(object val)
                {
                    _query.AndFilter(Expr.Gt(global::Generated.Models.SalesLine.__TeaqlFields.UNIT_PRICE_MINOR_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesLineRequest WithUnitPriceMinorGreaterThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Gte(global::Generated.Models.SalesLine.__TeaqlFields.UNIT_PRICE_MINOR_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesLineRequest WithUnitPriceMinorLessThan(object val)
                {
                    _query.AndFilter(Expr.Lt(global::Generated.Models.SalesLine.__TeaqlFields.UNIT_PRICE_MINOR_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesLineRequest WithUnitPriceMinorLessThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Lte(global::Generated.Models.SalesLine.__TeaqlFields.UNIT_PRICE_MINOR_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesLineRequest WithUnitPriceMinorBetween(object lower, object upper)
                {
                    _query.AndFilter(Expr.Between(global::Generated.Models.SalesLine.__TeaqlFields.UNIT_PRICE_MINOR_PROPERTY_QUERY, TeaqlQueryValue(lower), TeaqlQueryValue(upper)));
                    return this;
                }

                public SalesLineRequest WithUnitPriceMinorIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.SalesLine.__TeaqlFields.UNIT_PRICE_MINOR_PROPERTY_QUERY));
                    return this;
                }

                public SalesLineRequest WithUnitPriceMinorIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.SalesLine.__TeaqlFields.UNIT_PRICE_MINOR_PROPERTY_QUERY));
                    return this;
                }

                public SalesLineRequest WithDiscountMinorIs(object val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.SalesLine.__TeaqlFields.DISCOUNT_MINOR_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesLineRequest WithDiscountMinorIsNot(object val)
                {
                    _query.AndFilter(Expr.Ne(global::Generated.Models.SalesLine.__TeaqlFields.DISCOUNT_MINOR_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesLineRequest WithDiscountMinorIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.SalesLine.__TeaqlFields.DISCOUNT_MINOR_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public SalesLineRequest WithDiscountMinorNotIn(params object[] vals)
                {
                    _query.AndFilter(Expr.NotIn(global::Generated.Models.SalesLine.__TeaqlFields.DISCOUNT_MINOR_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public SalesLineRequest WithDiscountMinorGreaterThan(object val)
                {
                    _query.AndFilter(Expr.Gt(global::Generated.Models.SalesLine.__TeaqlFields.DISCOUNT_MINOR_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesLineRequest WithDiscountMinorGreaterThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Gte(global::Generated.Models.SalesLine.__TeaqlFields.DISCOUNT_MINOR_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesLineRequest WithDiscountMinorLessThan(object val)
                {
                    _query.AndFilter(Expr.Lt(global::Generated.Models.SalesLine.__TeaqlFields.DISCOUNT_MINOR_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesLineRequest WithDiscountMinorLessThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Lte(global::Generated.Models.SalesLine.__TeaqlFields.DISCOUNT_MINOR_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesLineRequest WithDiscountMinorBetween(object lower, object upper)
                {
                    _query.AndFilter(Expr.Between(global::Generated.Models.SalesLine.__TeaqlFields.DISCOUNT_MINOR_PROPERTY_QUERY, TeaqlQueryValue(lower), TeaqlQueryValue(upper)));
                    return this;
                }

                public SalesLineRequest WithDiscountMinorIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.SalesLine.__TeaqlFields.DISCOUNT_MINOR_PROPERTY_QUERY));
                    return this;
                }

                public SalesLineRequest WithDiscountMinorIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.SalesLine.__TeaqlFields.DISCOUNT_MINOR_PROPERTY_QUERY));
                    return this;
                }

                public SalesLineRequest WithLineAmountMinorIs(object val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.SalesLine.__TeaqlFields.LINE_AMOUNT_MINOR_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesLineRequest WithLineAmountMinorIsNot(object val)
                {
                    _query.AndFilter(Expr.Ne(global::Generated.Models.SalesLine.__TeaqlFields.LINE_AMOUNT_MINOR_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesLineRequest WithLineAmountMinorIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.SalesLine.__TeaqlFields.LINE_AMOUNT_MINOR_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public SalesLineRequest WithLineAmountMinorNotIn(params object[] vals)
                {
                    _query.AndFilter(Expr.NotIn(global::Generated.Models.SalesLine.__TeaqlFields.LINE_AMOUNT_MINOR_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public SalesLineRequest WithLineAmountMinorGreaterThan(object val)
                {
                    _query.AndFilter(Expr.Gt(global::Generated.Models.SalesLine.__TeaqlFields.LINE_AMOUNT_MINOR_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesLineRequest WithLineAmountMinorGreaterThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Gte(global::Generated.Models.SalesLine.__TeaqlFields.LINE_AMOUNT_MINOR_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesLineRequest WithLineAmountMinorLessThan(object val)
                {
                    _query.AndFilter(Expr.Lt(global::Generated.Models.SalesLine.__TeaqlFields.LINE_AMOUNT_MINOR_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesLineRequest WithLineAmountMinorLessThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Lte(global::Generated.Models.SalesLine.__TeaqlFields.LINE_AMOUNT_MINOR_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesLineRequest WithLineAmountMinorBetween(object lower, object upper)
                {
                    _query.AndFilter(Expr.Between(global::Generated.Models.SalesLine.__TeaqlFields.LINE_AMOUNT_MINOR_PROPERTY_QUERY, TeaqlQueryValue(lower), TeaqlQueryValue(upper)));
                    return this;
                }

                public SalesLineRequest WithLineAmountMinorIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.SalesLine.__TeaqlFields.LINE_AMOUNT_MINOR_PROPERTY_QUERY));
                    return this;
                }

                public SalesLineRequest WithLineAmountMinorIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.SalesLine.__TeaqlFields.LINE_AMOUNT_MINOR_PROPERTY_QUERY));
                    return this;
                }

                public SalesLineRequest WithUnitCostMinorIs(object val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.SalesLine.__TeaqlFields.UNIT_COST_MINOR_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesLineRequest WithUnitCostMinorIsNot(object val)
                {
                    _query.AndFilter(Expr.Ne(global::Generated.Models.SalesLine.__TeaqlFields.UNIT_COST_MINOR_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesLineRequest WithUnitCostMinorIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.SalesLine.__TeaqlFields.UNIT_COST_MINOR_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public SalesLineRequest WithUnitCostMinorNotIn(params object[] vals)
                {
                    _query.AndFilter(Expr.NotIn(global::Generated.Models.SalesLine.__TeaqlFields.UNIT_COST_MINOR_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public SalesLineRequest WithUnitCostMinorGreaterThan(object val)
                {
                    _query.AndFilter(Expr.Gt(global::Generated.Models.SalesLine.__TeaqlFields.UNIT_COST_MINOR_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesLineRequest WithUnitCostMinorGreaterThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Gte(global::Generated.Models.SalesLine.__TeaqlFields.UNIT_COST_MINOR_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesLineRequest WithUnitCostMinorLessThan(object val)
                {
                    _query.AndFilter(Expr.Lt(global::Generated.Models.SalesLine.__TeaqlFields.UNIT_COST_MINOR_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesLineRequest WithUnitCostMinorLessThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Lte(global::Generated.Models.SalesLine.__TeaqlFields.UNIT_COST_MINOR_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesLineRequest WithUnitCostMinorBetween(object lower, object upper)
                {
                    _query.AndFilter(Expr.Between(global::Generated.Models.SalesLine.__TeaqlFields.UNIT_COST_MINOR_PROPERTY_QUERY, TeaqlQueryValue(lower), TeaqlQueryValue(upper)));
                    return this;
                }

                public SalesLineRequest WithUnitCostMinorIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.SalesLine.__TeaqlFields.UNIT_COST_MINOR_PROPERTY_QUERY));
                    return this;
                }

                public SalesLineRequest WithUnitCostMinorIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.SalesLine.__TeaqlFields.UNIT_COST_MINOR_PROPERTY_QUERY));
                    return this;
                }

                public SalesLineRequest WithCreateTimeIs(object val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.SalesLine.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesLineRequest WithCreateTimeIsNot(object val)
                {
                    _query.AndFilter(Expr.Ne(global::Generated.Models.SalesLine.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesLineRequest WithCreateTimeIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.SalesLine.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public SalesLineRequest WithCreateTimeNotIn(params object[] vals)
                {
                    _query.AndFilter(Expr.NotIn(global::Generated.Models.SalesLine.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public SalesLineRequest WithCreateTimeGreaterThan(object val)
                {
                    _query.AndFilter(Expr.Gt(global::Generated.Models.SalesLine.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesLineRequest WithCreateTimeGreaterThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Gte(global::Generated.Models.SalesLine.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesLineRequest WithCreateTimeLessThan(object val)
                {
                    _query.AndFilter(Expr.Lt(global::Generated.Models.SalesLine.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesLineRequest WithCreateTimeLessThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Lte(global::Generated.Models.SalesLine.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesLineRequest WithCreateTimeBetween(object lower, object upper)
                {
                    _query.AndFilter(Expr.Between(global::Generated.Models.SalesLine.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(lower), TeaqlQueryValue(upper)));
                    return this;
                }

                public SalesLineRequest WithCreateTimeIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.SalesLine.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY));
                    return this;
                }

                public SalesLineRequest WithCreateTimeIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.SalesLine.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY));
                    return this;
                }

                public SalesLineRequest WithUpdateTimeIs(object val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.SalesLine.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesLineRequest WithUpdateTimeIsNot(object val)
                {
                    _query.AndFilter(Expr.Ne(global::Generated.Models.SalesLine.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesLineRequest WithUpdateTimeIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.SalesLine.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public SalesLineRequest WithUpdateTimeNotIn(params object[] vals)
                {
                    _query.AndFilter(Expr.NotIn(global::Generated.Models.SalesLine.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public SalesLineRequest WithUpdateTimeGreaterThan(object val)
                {
                    _query.AndFilter(Expr.Gt(global::Generated.Models.SalesLine.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesLineRequest WithUpdateTimeGreaterThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Gte(global::Generated.Models.SalesLine.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesLineRequest WithUpdateTimeLessThan(object val)
                {
                    _query.AndFilter(Expr.Lt(global::Generated.Models.SalesLine.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesLineRequest WithUpdateTimeLessThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Lte(global::Generated.Models.SalesLine.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesLineRequest WithUpdateTimeBetween(object lower, object upper)
                {
                    _query.AndFilter(Expr.Between(global::Generated.Models.SalesLine.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(lower), TeaqlQueryValue(upper)));
                    return this;
                }

                public SalesLineRequest WithUpdateTimeIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.SalesLine.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY));
                    return this;
                }

                public SalesLineRequest WithUpdateTimeIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.SalesLine.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY));
                    return this;
                }

                public SalesLineRequest WithVersionIs(object val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.SalesLine.__TeaqlFields.VERSION_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesLineRequest WithVersionIsNot(object val)
                {
                    _query.AndFilter(Expr.Ne(global::Generated.Models.SalesLine.__TeaqlFields.VERSION_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesLineRequest WithVersionIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.SalesLine.__TeaqlFields.VERSION_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public SalesLineRequest WithVersionNotIn(params object[] vals)
                {
                    _query.AndFilter(Expr.NotIn(global::Generated.Models.SalesLine.__TeaqlFields.VERSION_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public SalesLineRequest WithVersionGreaterThan(object val)
                {
                    _query.AndFilter(Expr.Gt(global::Generated.Models.SalesLine.__TeaqlFields.VERSION_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesLineRequest WithVersionGreaterThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Gte(global::Generated.Models.SalesLine.__TeaqlFields.VERSION_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesLineRequest WithVersionLessThan(object val)
                {
                    _query.AndFilter(Expr.Lt(global::Generated.Models.SalesLine.__TeaqlFields.VERSION_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesLineRequest WithVersionLessThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Lte(global::Generated.Models.SalesLine.__TeaqlFields.VERSION_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesLineRequest WithVersionBetween(object lower, object upper)
                {
                    _query.AndFilter(Expr.Between(global::Generated.Models.SalesLine.__TeaqlFields.VERSION_PROPERTY_QUERY, TeaqlQueryValue(lower), TeaqlQueryValue(upper)));
                    return this;
                }

                public SalesLineRequest WithVersionIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.SalesLine.__TeaqlFields.VERSION_PROPERTY_QUERY));
                    return this;
                }

                public SalesLineRequest WithVersionIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.SalesLine.__TeaqlFields.VERSION_PROPERTY_QUERY));
                    return this;
                }

                public SalesLineRequest OrderByIdAscending()
                {
                    _query.OrderBy(global::Generated.Models.SalesLine.__TeaqlFields.ID_PROPERTY_QUERY, "asc");
                    return this;
                }

                public SalesLineRequest OrderByIdDescending()
                {
                    _query.OrderBy(global::Generated.Models.SalesLine.__TeaqlFields.ID_PROPERTY_QUERY, "desc");
                    return this;
                }



                public SalesLineRequest OrderByQuantityAscending()
                {
                    _query.OrderBy(global::Generated.Models.SalesLine.__TeaqlFields.QUANTITY_PROPERTY_QUERY, "asc");
                    return this;
                }

                public SalesLineRequest OrderByQuantityDescending()
                {
                    _query.OrderBy(global::Generated.Models.SalesLine.__TeaqlFields.QUANTITY_PROPERTY_QUERY, "desc");
                    return this;
                }

                public SalesLineRequest OrderByUnitPriceMinorAscending()
                {
                    _query.OrderBy(global::Generated.Models.SalesLine.__TeaqlFields.UNIT_PRICE_MINOR_PROPERTY_QUERY, "asc");
                    return this;
                }

                public SalesLineRequest OrderByUnitPriceMinorDescending()
                {
                    _query.OrderBy(global::Generated.Models.SalesLine.__TeaqlFields.UNIT_PRICE_MINOR_PROPERTY_QUERY, "desc");
                    return this;
                }

                public SalesLineRequest OrderByDiscountMinorAscending()
                {
                    _query.OrderBy(global::Generated.Models.SalesLine.__TeaqlFields.DISCOUNT_MINOR_PROPERTY_QUERY, "asc");
                    return this;
                }

                public SalesLineRequest OrderByDiscountMinorDescending()
                {
                    _query.OrderBy(global::Generated.Models.SalesLine.__TeaqlFields.DISCOUNT_MINOR_PROPERTY_QUERY, "desc");
                    return this;
                }

                public SalesLineRequest OrderByLineAmountMinorAscending()
                {
                    _query.OrderBy(global::Generated.Models.SalesLine.__TeaqlFields.LINE_AMOUNT_MINOR_PROPERTY_QUERY, "asc");
                    return this;
                }

                public SalesLineRequest OrderByLineAmountMinorDescending()
                {
                    _query.OrderBy(global::Generated.Models.SalesLine.__TeaqlFields.LINE_AMOUNT_MINOR_PROPERTY_QUERY, "desc");
                    return this;
                }

                public SalesLineRequest OrderByUnitCostMinorAscending()
                {
                    _query.OrderBy(global::Generated.Models.SalesLine.__TeaqlFields.UNIT_COST_MINOR_PROPERTY_QUERY, "asc");
                    return this;
                }

                public SalesLineRequest OrderByUnitCostMinorDescending()
                {
                    _query.OrderBy(global::Generated.Models.SalesLine.__TeaqlFields.UNIT_COST_MINOR_PROPERTY_QUERY, "desc");
                    return this;
                }

                public SalesLineRequest OrderByCreateTimeAscending()
                {
                    _query.OrderBy(global::Generated.Models.SalesLine.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, "asc");
                    return this;
                }

                public SalesLineRequest OrderByCreateTimeDescending()
                {
                    _query.OrderBy(global::Generated.Models.SalesLine.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, "desc");
                    return this;
                }

                public SalesLineRequest OrderByUpdateTimeAscending()
                {
                    _query.OrderBy(global::Generated.Models.SalesLine.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, "asc");
                    return this;
                }

                public SalesLineRequest OrderByUpdateTimeDescending()
                {
                    _query.OrderBy(global::Generated.Models.SalesLine.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, "desc");
                    return this;
                }

                public SalesLineRequest OrderByVersionAscending()
                {
                    _query.OrderBy(global::Generated.Models.SalesLine.__TeaqlFields.VERSION_PROPERTY_QUERY, "asc");
                    return this;
                }

                public SalesLineRequest OrderByVersionDescending()
                {
                    _query.OrderBy(global::Generated.Models.SalesLine.__TeaqlFields.VERSION_PROPERTY_QUERY, "desc");
                    return this;
                }


        public SalesLineRequest Count()
        {
            return CountAs("count");
        }

        public SalesLineRequest CountAs(string retName)
        {
            _countRequested = true;
            _query.Aggregate("Count", "id", retName);
            _query.PageCountOperation = new QueryOperation("count", "CountAs", retName);
            return this;
        }

                public SalesLineRequest MinQuantity()
                {
                    return MinQuantityAs("minOfQuantity");
                }

                public SalesLineRequest MinQuantityAs(string retName)
                {
                    _query.Aggregate("min", global::Generated.Models.SalesLine.__TeaqlFields.QUANTITY_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesLineRequest MaxQuantity()
                {
                    return MaxQuantityAs("maxOfQuantity");
                }

                public SalesLineRequest MaxQuantityAs(string retName)
                {
                    _query.Aggregate("max", global::Generated.Models.SalesLine.__TeaqlFields.QUANTITY_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesLineRequest SumQuantity()
                {
                    return SumQuantityAs("sumOfQuantity");
                }

                public SalesLineRequest SumQuantityAs(string retName)
                {
                    _query.Aggregate("sum", global::Generated.Models.SalesLine.__TeaqlFields.QUANTITY_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesLineRequest AvgQuantity()
                {
                    return AvgQuantityAs("avgOfQuantity");
                }

                public SalesLineRequest AvgQuantityAs(string retName)
                {
                    _query.Aggregate("avg", global::Generated.Models.SalesLine.__TeaqlFields.QUANTITY_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesLineRequest StandardDeviationQuantity()
                {
                    return StandardDeviationQuantityAs("standardDeviationOfQuantity");
                }

                public SalesLineRequest StandardDeviationQuantityAs(string retName)
                {
                    _query.Aggregate("stddev", global::Generated.Models.SalesLine.__TeaqlFields.QUANTITY_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesLineRequest SquareRootOfPopulationStandardDeviationQuantity()
                {
                    return SquareRootOfPopulationStandardDeviationQuantityAs("squareRootOfPopulationStandardDeviationOfQuantity");
                }

                public SalesLineRequest SquareRootOfPopulationStandardDeviationQuantityAs(string retName)
                {
                    _query.Aggregate("stddev_pop", global::Generated.Models.SalesLine.__TeaqlFields.QUANTITY_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesLineRequest SampleVarianceQuantity()
                {
                    return SampleVarianceQuantityAs("sampleVarianceOfQuantity");
                }

                public SalesLineRequest SampleVarianceQuantityAs(string retName)
                {
                    _query.Aggregate("var_samp", global::Generated.Models.SalesLine.__TeaqlFields.QUANTITY_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesLineRequest SamplePopulationVarianceQuantity()
                {
                    return SamplePopulationVarianceQuantityAs("samplePopulationVarianceOfQuantity");
                }

                public SalesLineRequest SamplePopulationVarianceQuantityAs(string retName)
                {
                    _query.Aggregate("var_pop", global::Generated.Models.SalesLine.__TeaqlFields.QUANTITY_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesLineRequest MinUnitPriceMinor()
                {
                    return MinUnitPriceMinorAs("minOfUnitPriceMinor");
                }

                public SalesLineRequest MinUnitPriceMinorAs(string retName)
                {
                    _query.Aggregate("min", global::Generated.Models.SalesLine.__TeaqlFields.UNIT_PRICE_MINOR_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesLineRequest MaxUnitPriceMinor()
                {
                    return MaxUnitPriceMinorAs("maxOfUnitPriceMinor");
                }

                public SalesLineRequest MaxUnitPriceMinorAs(string retName)
                {
                    _query.Aggregate("max", global::Generated.Models.SalesLine.__TeaqlFields.UNIT_PRICE_MINOR_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesLineRequest SumUnitPriceMinor()
                {
                    return SumUnitPriceMinorAs("sumOfUnitPriceMinor");
                }

                public SalesLineRequest SumUnitPriceMinorAs(string retName)
                {
                    _query.Aggregate("sum", global::Generated.Models.SalesLine.__TeaqlFields.UNIT_PRICE_MINOR_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesLineRequest AvgUnitPriceMinor()
                {
                    return AvgUnitPriceMinorAs("avgOfUnitPriceMinor");
                }

                public SalesLineRequest AvgUnitPriceMinorAs(string retName)
                {
                    _query.Aggregate("avg", global::Generated.Models.SalesLine.__TeaqlFields.UNIT_PRICE_MINOR_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesLineRequest StandardDeviationUnitPriceMinor()
                {
                    return StandardDeviationUnitPriceMinorAs("standardDeviationOfUnitPriceMinor");
                }

                public SalesLineRequest StandardDeviationUnitPriceMinorAs(string retName)
                {
                    _query.Aggregate("stddev", global::Generated.Models.SalesLine.__TeaqlFields.UNIT_PRICE_MINOR_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesLineRequest SquareRootOfPopulationStandardDeviationUnitPriceMinor()
                {
                    return SquareRootOfPopulationStandardDeviationUnitPriceMinorAs("squareRootOfPopulationStandardDeviationOfUnitPriceMinor");
                }

                public SalesLineRequest SquareRootOfPopulationStandardDeviationUnitPriceMinorAs(string retName)
                {
                    _query.Aggregate("stddev_pop", global::Generated.Models.SalesLine.__TeaqlFields.UNIT_PRICE_MINOR_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesLineRequest SampleVarianceUnitPriceMinor()
                {
                    return SampleVarianceUnitPriceMinorAs("sampleVarianceOfUnitPriceMinor");
                }

                public SalesLineRequest SampleVarianceUnitPriceMinorAs(string retName)
                {
                    _query.Aggregate("var_samp", global::Generated.Models.SalesLine.__TeaqlFields.UNIT_PRICE_MINOR_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesLineRequest SamplePopulationVarianceUnitPriceMinor()
                {
                    return SamplePopulationVarianceUnitPriceMinorAs("samplePopulationVarianceOfUnitPriceMinor");
                }

                public SalesLineRequest SamplePopulationVarianceUnitPriceMinorAs(string retName)
                {
                    _query.Aggregate("var_pop", global::Generated.Models.SalesLine.__TeaqlFields.UNIT_PRICE_MINOR_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesLineRequest MinDiscountMinor()
                {
                    return MinDiscountMinorAs("minOfDiscountMinor");
                }

                public SalesLineRequest MinDiscountMinorAs(string retName)
                {
                    _query.Aggregate("min", global::Generated.Models.SalesLine.__TeaqlFields.DISCOUNT_MINOR_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesLineRequest MaxDiscountMinor()
                {
                    return MaxDiscountMinorAs("maxOfDiscountMinor");
                }

                public SalesLineRequest MaxDiscountMinorAs(string retName)
                {
                    _query.Aggregate("max", global::Generated.Models.SalesLine.__TeaqlFields.DISCOUNT_MINOR_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesLineRequest SumDiscountMinor()
                {
                    return SumDiscountMinorAs("sumOfDiscountMinor");
                }

                public SalesLineRequest SumDiscountMinorAs(string retName)
                {
                    _query.Aggregate("sum", global::Generated.Models.SalesLine.__TeaqlFields.DISCOUNT_MINOR_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesLineRequest AvgDiscountMinor()
                {
                    return AvgDiscountMinorAs("avgOfDiscountMinor");
                }

                public SalesLineRequest AvgDiscountMinorAs(string retName)
                {
                    _query.Aggregate("avg", global::Generated.Models.SalesLine.__TeaqlFields.DISCOUNT_MINOR_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesLineRequest StandardDeviationDiscountMinor()
                {
                    return StandardDeviationDiscountMinorAs("standardDeviationOfDiscountMinor");
                }

                public SalesLineRequest StandardDeviationDiscountMinorAs(string retName)
                {
                    _query.Aggregate("stddev", global::Generated.Models.SalesLine.__TeaqlFields.DISCOUNT_MINOR_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesLineRequest SquareRootOfPopulationStandardDeviationDiscountMinor()
                {
                    return SquareRootOfPopulationStandardDeviationDiscountMinorAs("squareRootOfPopulationStandardDeviationOfDiscountMinor");
                }

                public SalesLineRequest SquareRootOfPopulationStandardDeviationDiscountMinorAs(string retName)
                {
                    _query.Aggregate("stddev_pop", global::Generated.Models.SalesLine.__TeaqlFields.DISCOUNT_MINOR_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesLineRequest SampleVarianceDiscountMinor()
                {
                    return SampleVarianceDiscountMinorAs("sampleVarianceOfDiscountMinor");
                }

                public SalesLineRequest SampleVarianceDiscountMinorAs(string retName)
                {
                    _query.Aggregate("var_samp", global::Generated.Models.SalesLine.__TeaqlFields.DISCOUNT_MINOR_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesLineRequest SamplePopulationVarianceDiscountMinor()
                {
                    return SamplePopulationVarianceDiscountMinorAs("samplePopulationVarianceOfDiscountMinor");
                }

                public SalesLineRequest SamplePopulationVarianceDiscountMinorAs(string retName)
                {
                    _query.Aggregate("var_pop", global::Generated.Models.SalesLine.__TeaqlFields.DISCOUNT_MINOR_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesLineRequest MinLineAmountMinor()
                {
                    return MinLineAmountMinorAs("minOfLineAmountMinor");
                }

                public SalesLineRequest MinLineAmountMinorAs(string retName)
                {
                    _query.Aggregate("min", global::Generated.Models.SalesLine.__TeaqlFields.LINE_AMOUNT_MINOR_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesLineRequest MaxLineAmountMinor()
                {
                    return MaxLineAmountMinorAs("maxOfLineAmountMinor");
                }

                public SalesLineRequest MaxLineAmountMinorAs(string retName)
                {
                    _query.Aggregate("max", global::Generated.Models.SalesLine.__TeaqlFields.LINE_AMOUNT_MINOR_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesLineRequest SumLineAmountMinor()
                {
                    return SumLineAmountMinorAs("sumOfLineAmountMinor");
                }

                public SalesLineRequest SumLineAmountMinorAs(string retName)
                {
                    _query.Aggregate("sum", global::Generated.Models.SalesLine.__TeaqlFields.LINE_AMOUNT_MINOR_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesLineRequest AvgLineAmountMinor()
                {
                    return AvgLineAmountMinorAs("avgOfLineAmountMinor");
                }

                public SalesLineRequest AvgLineAmountMinorAs(string retName)
                {
                    _query.Aggregate("avg", global::Generated.Models.SalesLine.__TeaqlFields.LINE_AMOUNT_MINOR_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesLineRequest StandardDeviationLineAmountMinor()
                {
                    return StandardDeviationLineAmountMinorAs("standardDeviationOfLineAmountMinor");
                }

                public SalesLineRequest StandardDeviationLineAmountMinorAs(string retName)
                {
                    _query.Aggregate("stddev", global::Generated.Models.SalesLine.__TeaqlFields.LINE_AMOUNT_MINOR_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesLineRequest SquareRootOfPopulationStandardDeviationLineAmountMinor()
                {
                    return SquareRootOfPopulationStandardDeviationLineAmountMinorAs("squareRootOfPopulationStandardDeviationOfLineAmountMinor");
                }

                public SalesLineRequest SquareRootOfPopulationStandardDeviationLineAmountMinorAs(string retName)
                {
                    _query.Aggregate("stddev_pop", global::Generated.Models.SalesLine.__TeaqlFields.LINE_AMOUNT_MINOR_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesLineRequest SampleVarianceLineAmountMinor()
                {
                    return SampleVarianceLineAmountMinorAs("sampleVarianceOfLineAmountMinor");
                }

                public SalesLineRequest SampleVarianceLineAmountMinorAs(string retName)
                {
                    _query.Aggregate("var_samp", global::Generated.Models.SalesLine.__TeaqlFields.LINE_AMOUNT_MINOR_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesLineRequest SamplePopulationVarianceLineAmountMinor()
                {
                    return SamplePopulationVarianceLineAmountMinorAs("samplePopulationVarianceOfLineAmountMinor");
                }

                public SalesLineRequest SamplePopulationVarianceLineAmountMinorAs(string retName)
                {
                    _query.Aggregate("var_pop", global::Generated.Models.SalesLine.__TeaqlFields.LINE_AMOUNT_MINOR_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesLineRequest MinUnitCostMinor()
                {
                    return MinUnitCostMinorAs("minOfUnitCostMinor");
                }

                public SalesLineRequest MinUnitCostMinorAs(string retName)
                {
                    _query.Aggregate("min", global::Generated.Models.SalesLine.__TeaqlFields.UNIT_COST_MINOR_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesLineRequest MaxUnitCostMinor()
                {
                    return MaxUnitCostMinorAs("maxOfUnitCostMinor");
                }

                public SalesLineRequest MaxUnitCostMinorAs(string retName)
                {
                    _query.Aggregate("max", global::Generated.Models.SalesLine.__TeaqlFields.UNIT_COST_MINOR_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesLineRequest SumUnitCostMinor()
                {
                    return SumUnitCostMinorAs("sumOfUnitCostMinor");
                }

                public SalesLineRequest SumUnitCostMinorAs(string retName)
                {
                    _query.Aggregate("sum", global::Generated.Models.SalesLine.__TeaqlFields.UNIT_COST_MINOR_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesLineRequest AvgUnitCostMinor()
                {
                    return AvgUnitCostMinorAs("avgOfUnitCostMinor");
                }

                public SalesLineRequest AvgUnitCostMinorAs(string retName)
                {
                    _query.Aggregate("avg", global::Generated.Models.SalesLine.__TeaqlFields.UNIT_COST_MINOR_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesLineRequest StandardDeviationUnitCostMinor()
                {
                    return StandardDeviationUnitCostMinorAs("standardDeviationOfUnitCostMinor");
                }

                public SalesLineRequest StandardDeviationUnitCostMinorAs(string retName)
                {
                    _query.Aggregate("stddev", global::Generated.Models.SalesLine.__TeaqlFields.UNIT_COST_MINOR_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesLineRequest SquareRootOfPopulationStandardDeviationUnitCostMinor()
                {
                    return SquareRootOfPopulationStandardDeviationUnitCostMinorAs("squareRootOfPopulationStandardDeviationOfUnitCostMinor");
                }

                public SalesLineRequest SquareRootOfPopulationStandardDeviationUnitCostMinorAs(string retName)
                {
                    _query.Aggregate("stddev_pop", global::Generated.Models.SalesLine.__TeaqlFields.UNIT_COST_MINOR_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesLineRequest SampleVarianceUnitCostMinor()
                {
                    return SampleVarianceUnitCostMinorAs("sampleVarianceOfUnitCostMinor");
                }

                public SalesLineRequest SampleVarianceUnitCostMinorAs(string retName)
                {
                    _query.Aggregate("var_samp", global::Generated.Models.SalesLine.__TeaqlFields.UNIT_COST_MINOR_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesLineRequest SamplePopulationVarianceUnitCostMinor()
                {
                    return SamplePopulationVarianceUnitCostMinorAs("samplePopulationVarianceOfUnitCostMinor");
                }

                public SalesLineRequest SamplePopulationVarianceUnitCostMinorAs(string retName)
                {
                    _query.Aggregate("var_pop", global::Generated.Models.SalesLine.__TeaqlFields.UNIT_COST_MINOR_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesLineRequest GroupById()
                {
                    _query.GroupBy(global::Generated.Models.SalesLine.__TeaqlFields.ID_PROPERTY_QUERY);
                    return this;
                }

                public SalesLineRequest GroupByIdAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.SalesLine.__TeaqlFields.ID_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesLineRequest GroupBySalesOrder()
                {
                    _query.GroupBy(global::Generated.Models.SalesLine.__TeaqlFields.SALES_ORDER_PROPERTY_QUERY);
                    return this;
                }

                public SalesLineRequest GroupBySalesOrderAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.SalesLine.__TeaqlFields.SALES_ORDER_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesLineRequest GroupByStockItem()
                {
                    _query.GroupBy(global::Generated.Models.SalesLine.__TeaqlFields.STOCK_ITEM_PROPERTY_QUERY);
                    return this;
                }

                public SalesLineRequest GroupByStockItemAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.SalesLine.__TeaqlFields.STOCK_ITEM_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesLineRequest GroupByQuantity()
                {
                    _query.GroupBy(global::Generated.Models.SalesLine.__TeaqlFields.QUANTITY_PROPERTY_QUERY);
                    return this;
                }

                public SalesLineRequest GroupByQuantityAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.SalesLine.__TeaqlFields.QUANTITY_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesLineRequest GroupByUnitPriceMinor()
                {
                    _query.GroupBy(global::Generated.Models.SalesLine.__TeaqlFields.UNIT_PRICE_MINOR_PROPERTY_QUERY);
                    return this;
                }

                public SalesLineRequest GroupByUnitPriceMinorAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.SalesLine.__TeaqlFields.UNIT_PRICE_MINOR_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesLineRequest GroupByDiscountMinor()
                {
                    _query.GroupBy(global::Generated.Models.SalesLine.__TeaqlFields.DISCOUNT_MINOR_PROPERTY_QUERY);
                    return this;
                }

                public SalesLineRequest GroupByDiscountMinorAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.SalesLine.__TeaqlFields.DISCOUNT_MINOR_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesLineRequest GroupByLineAmountMinor()
                {
                    _query.GroupBy(global::Generated.Models.SalesLine.__TeaqlFields.LINE_AMOUNT_MINOR_PROPERTY_QUERY);
                    return this;
                }

                public SalesLineRequest GroupByLineAmountMinorAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.SalesLine.__TeaqlFields.LINE_AMOUNT_MINOR_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesLineRequest GroupByUnitCostMinor()
                {
                    _query.GroupBy(global::Generated.Models.SalesLine.__TeaqlFields.UNIT_COST_MINOR_PROPERTY_QUERY);
                    return this;
                }

                public SalesLineRequest GroupByUnitCostMinorAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.SalesLine.__TeaqlFields.UNIT_COST_MINOR_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesLineRequest GroupByCreateTime()
                {
                    _query.GroupBy(global::Generated.Models.SalesLine.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY);
                    return this;
                }

                public SalesLineRequest GroupByCreateTimeAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.SalesLine.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesLineRequest GroupByUpdateTime()
                {
                    _query.GroupBy(global::Generated.Models.SalesLine.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY);
                    return this;
                }

                public SalesLineRequest GroupByUpdateTimeAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.SalesLine.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesLineRequest GroupByVersion()
                {
                    _query.GroupBy(global::Generated.Models.SalesLine.__TeaqlFields.VERSION_PROPERTY_QUERY);
                    return this;
                }

                public SalesLineRequest GroupByVersionAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.SalesLine.__TeaqlFields.VERSION_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesLineRequest SelectReturnCreditList()
                {
                    return SelectReturnCreditListWith(new ReturnCreditRequest());
                }

                public SalesLineRequest SelectReturnCreditListWith(ReturnCreditRequest child)
                {
                    _query.RelationQuery("ReturnCreditList", "ReturnCredit", "sales_line", true, child.GetQuery());
                    _query.RelationLoads[^1] = _query.RelationLoads[^1] with {
                        Operation = new QueryOperation("relation", "SelectReturnCreditListWith", Relation: "ReturnCreditList")
                    };
                    return this;
                }
                public SalesLineRequest HaveReturnCredits()
                    => WithReturnCreditListMatching(new ReturnCreditRequest());

                public SalesLineRequest HaveNoReturnCredits()
                    => WithoutReturnCreditListMatching(new ReturnCreditRequest());

                public SalesLineRequest WithReturnCreditListMatching(ReturnCreditRequest child)
                {
                    _query.AndFilter(Expr.InSubquery("id", GeneratedRuntimeModule.Module.Metadata.GetEntity("ReturnCredit")!, child.GetQuery(), "sales_line"));
                    return this;
                }

                public SalesLineRequest WithoutReturnCreditListMatching(ReturnCreditRequest child)
                {
                    _query.AndFilter(Expr.NotInSubquery("id", GeneratedRuntimeModule.Module.Metadata.GetEntity("ReturnCredit")!, child.GetQuery(), "sales_line"));
                    return this;
                }
                public SalesLineRequest CountReturnCredits()
                    => CountReturnCreditsAs("countReturnCredits");

                public SalesLineRequest CountReturnCreditsAs(string alias)
                {
                    CountReturnCreditsWith(alias, new ReturnCreditRequest());
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("count", "CountReturnCreditsAs", alias, "ReturnCreditList")
                    };
                    return this;
                }

                public SalesLineRequest CountReturnCreditsWith(string alias, ReturnCreditRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.CountField("id", alias);
                    _query.RelationAggregate("ReturnCreditList", "ReturnCredit", "sales_line", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("count", "CountReturnCreditsWith", alias, "ReturnCreditList")
                    };
                    return this;
                }

                public SalesLineRequest MinReturnedUnitsOfReturnCredits()
                    => MinReturnedUnitsOfReturnCreditsAs("minOfReturnedUnitsOfReturnCredits", new ReturnCreditRequest());

                public SalesLineRequest MinReturnedUnitsOfReturnCreditsAs(string alias, ReturnCreditRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("min", "returned_units", alias);
                    _query.RelationAggregate("ReturnCreditList", "ReturnCredit", "sales_line", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "MinReturnedUnitsOfReturnCreditsAs", alias, "ReturnCreditList")
                    };
                    return this;
                }
                public SalesLineRequest MaxReturnedUnitsOfReturnCredits()
                    => MaxReturnedUnitsOfReturnCreditsAs("maxOfReturnedUnitsOfReturnCredits", new ReturnCreditRequest());

                public SalesLineRequest MaxReturnedUnitsOfReturnCreditsAs(string alias, ReturnCreditRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("max", "returned_units", alias);
                    _query.RelationAggregate("ReturnCreditList", "ReturnCredit", "sales_line", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "MaxReturnedUnitsOfReturnCreditsAs", alias, "ReturnCreditList")
                    };
                    return this;
                }
                public SalesLineRequest SumReturnedUnitsOfReturnCredits()
                    => SumReturnedUnitsOfReturnCreditsAs("sumOfReturnedUnitsOfReturnCredits", new ReturnCreditRequest());

                public SalesLineRequest SumReturnedUnitsOfReturnCreditsAs(string alias, ReturnCreditRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("sum", "returned_units", alias);
                    _query.RelationAggregate("ReturnCreditList", "ReturnCredit", "sales_line", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SumReturnedUnitsOfReturnCreditsAs", alias, "ReturnCreditList")
                    };
                    return this;
                }
                public SalesLineRequest AvgReturnedUnitsOfReturnCredits()
                    => AvgReturnedUnitsOfReturnCreditsAs("avgOfReturnedUnitsOfReturnCredits", new ReturnCreditRequest());

                public SalesLineRequest AvgReturnedUnitsOfReturnCreditsAs(string alias, ReturnCreditRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("avg", "returned_units", alias);
                    _query.RelationAggregate("ReturnCreditList", "ReturnCredit", "sales_line", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "AvgReturnedUnitsOfReturnCreditsAs", alias, "ReturnCreditList")
                    };
                    return this;
                }
                public SalesLineRequest StandardDeviationReturnedUnitsOfReturnCredits()
                    => StandardDeviationReturnedUnitsOfReturnCreditsAs("standardDeviationOfReturnedUnitsOfReturnCredits", new ReturnCreditRequest());

                public SalesLineRequest StandardDeviationReturnedUnitsOfReturnCreditsAs(string alias, ReturnCreditRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("stddev", "returned_units", alias);
                    _query.RelationAggregate("ReturnCreditList", "ReturnCredit", "sales_line", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "StandardDeviationReturnedUnitsOfReturnCreditsAs", alias, "ReturnCreditList")
                    };
                    return this;
                }
                public SalesLineRequest SquareRootOfPopulationStandardDeviationReturnedUnitsOfReturnCredits()
                    => SquareRootOfPopulationStandardDeviationReturnedUnitsOfReturnCreditsAs("squareRootOfPopulationStandardDeviationOfReturnedUnitsOfReturnCredits", new ReturnCreditRequest());

                public SalesLineRequest SquareRootOfPopulationStandardDeviationReturnedUnitsOfReturnCreditsAs(string alias, ReturnCreditRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("stddev_pop", "returned_units", alias);
                    _query.RelationAggregate("ReturnCreditList", "ReturnCredit", "sales_line", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SquareRootOfPopulationStandardDeviationReturnedUnitsOfReturnCreditsAs", alias, "ReturnCreditList")
                    };
                    return this;
                }
                public SalesLineRequest SampleVarianceReturnedUnitsOfReturnCredits()
                    => SampleVarianceReturnedUnitsOfReturnCreditsAs("sampleVarianceOfReturnedUnitsOfReturnCredits", new ReturnCreditRequest());

                public SalesLineRequest SampleVarianceReturnedUnitsOfReturnCreditsAs(string alias, ReturnCreditRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("var_samp", "returned_units", alias);
                    _query.RelationAggregate("ReturnCreditList", "ReturnCredit", "sales_line", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SampleVarianceReturnedUnitsOfReturnCreditsAs", alias, "ReturnCreditList")
                    };
                    return this;
                }
                public SalesLineRequest SamplePopulationVarianceReturnedUnitsOfReturnCredits()
                    => SamplePopulationVarianceReturnedUnitsOfReturnCreditsAs("samplePopulationVarianceOfReturnedUnitsOfReturnCredits", new ReturnCreditRequest());

                public SalesLineRequest SamplePopulationVarianceReturnedUnitsOfReturnCreditsAs(string alias, ReturnCreditRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("var_pop", "returned_units", alias);
                    _query.RelationAggregate("ReturnCreditList", "ReturnCredit", "sales_line", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SamplePopulationVarianceReturnedUnitsOfReturnCreditsAs", alias, "ReturnCreditList")
                    };
                    return this;
                }
                public SalesLineRequest MinRefundMinorOfReturnCredits()
                    => MinRefundMinorOfReturnCreditsAs("minOfRefundMinorOfReturnCredits", new ReturnCreditRequest());

                public SalesLineRequest MinRefundMinorOfReturnCreditsAs(string alias, ReturnCreditRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("min", "refund_minor", alias);
                    _query.RelationAggregate("ReturnCreditList", "ReturnCredit", "sales_line", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "MinRefundMinorOfReturnCreditsAs", alias, "ReturnCreditList")
                    };
                    return this;
                }
                public SalesLineRequest MaxRefundMinorOfReturnCredits()
                    => MaxRefundMinorOfReturnCreditsAs("maxOfRefundMinorOfReturnCredits", new ReturnCreditRequest());

                public SalesLineRequest MaxRefundMinorOfReturnCreditsAs(string alias, ReturnCreditRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("max", "refund_minor", alias);
                    _query.RelationAggregate("ReturnCreditList", "ReturnCredit", "sales_line", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "MaxRefundMinorOfReturnCreditsAs", alias, "ReturnCreditList")
                    };
                    return this;
                }
                public SalesLineRequest SumRefundMinorOfReturnCredits()
                    => SumRefundMinorOfReturnCreditsAs("sumOfRefundMinorOfReturnCredits", new ReturnCreditRequest());

                public SalesLineRequest SumRefundMinorOfReturnCreditsAs(string alias, ReturnCreditRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("sum", "refund_minor", alias);
                    _query.RelationAggregate("ReturnCreditList", "ReturnCredit", "sales_line", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SumRefundMinorOfReturnCreditsAs", alias, "ReturnCreditList")
                    };
                    return this;
                }
                public SalesLineRequest AvgRefundMinorOfReturnCredits()
                    => AvgRefundMinorOfReturnCreditsAs("avgOfRefundMinorOfReturnCredits", new ReturnCreditRequest());

                public SalesLineRequest AvgRefundMinorOfReturnCreditsAs(string alias, ReturnCreditRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("avg", "refund_minor", alias);
                    _query.RelationAggregate("ReturnCreditList", "ReturnCredit", "sales_line", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "AvgRefundMinorOfReturnCreditsAs", alias, "ReturnCreditList")
                    };
                    return this;
                }
                public SalesLineRequest StandardDeviationRefundMinorOfReturnCredits()
                    => StandardDeviationRefundMinorOfReturnCreditsAs("standardDeviationOfRefundMinorOfReturnCredits", new ReturnCreditRequest());

                public SalesLineRequest StandardDeviationRefundMinorOfReturnCreditsAs(string alias, ReturnCreditRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("stddev", "refund_minor", alias);
                    _query.RelationAggregate("ReturnCreditList", "ReturnCredit", "sales_line", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "StandardDeviationRefundMinorOfReturnCreditsAs", alias, "ReturnCreditList")
                    };
                    return this;
                }
                public SalesLineRequest SquareRootOfPopulationStandardDeviationRefundMinorOfReturnCredits()
                    => SquareRootOfPopulationStandardDeviationRefundMinorOfReturnCreditsAs("squareRootOfPopulationStandardDeviationOfRefundMinorOfReturnCredits", new ReturnCreditRequest());

                public SalesLineRequest SquareRootOfPopulationStandardDeviationRefundMinorOfReturnCreditsAs(string alias, ReturnCreditRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("stddev_pop", "refund_minor", alias);
                    _query.RelationAggregate("ReturnCreditList", "ReturnCredit", "sales_line", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SquareRootOfPopulationStandardDeviationRefundMinorOfReturnCreditsAs", alias, "ReturnCreditList")
                    };
                    return this;
                }
                public SalesLineRequest SampleVarianceRefundMinorOfReturnCredits()
                    => SampleVarianceRefundMinorOfReturnCreditsAs("sampleVarianceOfRefundMinorOfReturnCredits", new ReturnCreditRequest());

                public SalesLineRequest SampleVarianceRefundMinorOfReturnCreditsAs(string alias, ReturnCreditRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("var_samp", "refund_minor", alias);
                    _query.RelationAggregate("ReturnCreditList", "ReturnCredit", "sales_line", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SampleVarianceRefundMinorOfReturnCreditsAs", alias, "ReturnCreditList")
                    };
                    return this;
                }
                public SalesLineRequest SamplePopulationVarianceRefundMinorOfReturnCredits()
                    => SamplePopulationVarianceRefundMinorOfReturnCreditsAs("samplePopulationVarianceOfRefundMinorOfReturnCredits", new ReturnCreditRequest());

                public SalesLineRequest SamplePopulationVarianceRefundMinorOfReturnCreditsAs(string alias, ReturnCreditRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("var_pop", "refund_minor", alias);
                    _query.RelationAggregate("ReturnCreditList", "ReturnCredit", "sales_line", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SamplePopulationVarianceRefundMinorOfReturnCreditsAs", alias, "ReturnCreditList")
                    };
                    return this;
                }
                public SalesLineRequest MinRecoveredCostMinorOfReturnCredits()
                    => MinRecoveredCostMinorOfReturnCreditsAs("minOfRecoveredCostMinorOfReturnCredits", new ReturnCreditRequest());

                public SalesLineRequest MinRecoveredCostMinorOfReturnCreditsAs(string alias, ReturnCreditRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("min", "recovered_cost_minor", alias);
                    _query.RelationAggregate("ReturnCreditList", "ReturnCredit", "sales_line", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "MinRecoveredCostMinorOfReturnCreditsAs", alias, "ReturnCreditList")
                    };
                    return this;
                }
                public SalesLineRequest MaxRecoveredCostMinorOfReturnCredits()
                    => MaxRecoveredCostMinorOfReturnCreditsAs("maxOfRecoveredCostMinorOfReturnCredits", new ReturnCreditRequest());

                public SalesLineRequest MaxRecoveredCostMinorOfReturnCreditsAs(string alias, ReturnCreditRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("max", "recovered_cost_minor", alias);
                    _query.RelationAggregate("ReturnCreditList", "ReturnCredit", "sales_line", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "MaxRecoveredCostMinorOfReturnCreditsAs", alias, "ReturnCreditList")
                    };
                    return this;
                }
                public SalesLineRequest SumRecoveredCostMinorOfReturnCredits()
                    => SumRecoveredCostMinorOfReturnCreditsAs("sumOfRecoveredCostMinorOfReturnCredits", new ReturnCreditRequest());

                public SalesLineRequest SumRecoveredCostMinorOfReturnCreditsAs(string alias, ReturnCreditRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("sum", "recovered_cost_minor", alias);
                    _query.RelationAggregate("ReturnCreditList", "ReturnCredit", "sales_line", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SumRecoveredCostMinorOfReturnCreditsAs", alias, "ReturnCreditList")
                    };
                    return this;
                }
                public SalesLineRequest AvgRecoveredCostMinorOfReturnCredits()
                    => AvgRecoveredCostMinorOfReturnCreditsAs("avgOfRecoveredCostMinorOfReturnCredits", new ReturnCreditRequest());

                public SalesLineRequest AvgRecoveredCostMinorOfReturnCreditsAs(string alias, ReturnCreditRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("avg", "recovered_cost_minor", alias);
                    _query.RelationAggregate("ReturnCreditList", "ReturnCredit", "sales_line", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "AvgRecoveredCostMinorOfReturnCreditsAs", alias, "ReturnCreditList")
                    };
                    return this;
                }
                public SalesLineRequest StandardDeviationRecoveredCostMinorOfReturnCredits()
                    => StandardDeviationRecoveredCostMinorOfReturnCreditsAs("standardDeviationOfRecoveredCostMinorOfReturnCredits", new ReturnCreditRequest());

                public SalesLineRequest StandardDeviationRecoveredCostMinorOfReturnCreditsAs(string alias, ReturnCreditRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("stddev", "recovered_cost_minor", alias);
                    _query.RelationAggregate("ReturnCreditList", "ReturnCredit", "sales_line", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "StandardDeviationRecoveredCostMinorOfReturnCreditsAs", alias, "ReturnCreditList")
                    };
                    return this;
                }
                public SalesLineRequest SquareRootOfPopulationStandardDeviationRecoveredCostMinorOfReturnCredits()
                    => SquareRootOfPopulationStandardDeviationRecoveredCostMinorOfReturnCreditsAs("squareRootOfPopulationStandardDeviationOfRecoveredCostMinorOfReturnCredits", new ReturnCreditRequest());

                public SalesLineRequest SquareRootOfPopulationStandardDeviationRecoveredCostMinorOfReturnCreditsAs(string alias, ReturnCreditRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("stddev_pop", "recovered_cost_minor", alias);
                    _query.RelationAggregate("ReturnCreditList", "ReturnCredit", "sales_line", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SquareRootOfPopulationStandardDeviationRecoveredCostMinorOfReturnCreditsAs", alias, "ReturnCreditList")
                    };
                    return this;
                }
                public SalesLineRequest SampleVarianceRecoveredCostMinorOfReturnCredits()
                    => SampleVarianceRecoveredCostMinorOfReturnCreditsAs("sampleVarianceOfRecoveredCostMinorOfReturnCredits", new ReturnCreditRequest());

                public SalesLineRequest SampleVarianceRecoveredCostMinorOfReturnCreditsAs(string alias, ReturnCreditRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("var_samp", "recovered_cost_minor", alias);
                    _query.RelationAggregate("ReturnCreditList", "ReturnCredit", "sales_line", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SampleVarianceRecoveredCostMinorOfReturnCreditsAs", alias, "ReturnCreditList")
                    };
                    return this;
                }
                public SalesLineRequest SamplePopulationVarianceRecoveredCostMinorOfReturnCredits()
                    => SamplePopulationVarianceRecoveredCostMinorOfReturnCreditsAs("samplePopulationVarianceOfRecoveredCostMinorOfReturnCredits", new ReturnCreditRequest());

                public SalesLineRequest SamplePopulationVarianceRecoveredCostMinorOfReturnCreditsAs(string alias, ReturnCreditRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("var_pop", "recovered_cost_minor", alias);
                    _query.RelationAggregate("ReturnCreditList", "ReturnCredit", "sales_line", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SamplePopulationVarianceRecoveredCostMinorOfReturnCreditsAs", alias, "ReturnCreditList")
                    };
                    return this;
                }
                public SalesLineRequest StatsFromReturnCredits(ReturnCreditRequest child)
                    => StatsFromReturnCreditsAs("refinements", child);

                public SalesLineRequest StatsFromReturnCreditsAs(string alias, ReturnCreditRequest child, bool singleResult = false)
                {
                    _query.StatsFrom("ReturnCreditList", alias, child.GetQuery(), singleResult,
                        new QueryOperation("aggregate", "StatsFromReturnCreditsAs", alias, "ReturnCreditList"));
                    return this;
                }
                public SalesLineRequest FacetBySalesOrderAs(
                    string name, SalesOrderRequest request,
                    bool includeAllFacets = true)
                {
                    _query.Facets.Add(new FacetRequest(
                        name, global::Generated.Models.SalesLine.__TeaqlFields.SALES_ORDER_PROPERTY_MEMBER, request.GetQuery(), includeAllFacets) {
                        Operation = new QueryOperation("facet", "FacetBySalesOrderAs", name, global::Generated.Models.SalesLine.__TeaqlFields.SALES_ORDER_PROPERTY_QUERY)
                    });
                    return this;
                }

                public SalesLineRequest FacetByStockItemAs(
                    string name, StockItemRequest request,
                    bool includeAllFacets = true)
                {
                    _query.Facets.Add(new FacetRequest(
                        name, global::Generated.Models.SalesLine.__TeaqlFields.STOCK_ITEM_PROPERTY_MEMBER, request.GetQuery(), includeAllFacets) {
                        Operation = new QueryOperation("facet", "FacetByStockItemAs", name, global::Generated.Models.SalesLine.__TeaqlFields.STOCK_ITEM_PROPERTY_QUERY)
                    });
                    return this;
                }


        private async Task<QueryResult> ExecuteForListInternalAsync(UserContext context)
        {
            EnsureIntent();
            var service = context.RequireResource<IDataService>();
            var req = context.PrepareQueryRequest(new QueryRequest(_query, new QueryIntent(_comment, _purpose)));
            // The runtime owns authorized membership, recursive Facets and SQL provenance.
            return await service.QueryAsync(req);
        }

        private async Task<Generated.Models.SalesLine?> ExecuteForOneInternalAsync(UserContext context)
        {
            var entities = await ExecuteTypedListInternalAsync(context, true);
            return entities.Count == 0 ? null : entities[0];
        }

        private Task<SmartList<Generated.Models.SalesLine>> ExecuteForListWithMetadataInternalAsync(UserContext context)
            => ExecuteTypedListInternalAsync(context, false);

        private async Task<SmartList<Generated.Models.SalesLine>> ExecuteTypedListInternalAsync(UserContext context, bool limitOne)
        {
            EnsureIntent();
            var service = context.RequireResource<IDataService>();
            var query = _query.CloneForExecution();
            if (limitOne) query.Limit(1);
            var request = context.PrepareQueryRequest(new QueryRequest(query, new QueryIntent(_comment, _purpose)));
            if (request.Query.GroupByItems.Count > 0 || request.Query.ObjectGroupBys.Count > 0)
                throw new InvalidOperationException("Grouped projections require ExecuteForRowsAsync");
            SmartList<Record> result;
            if (_countRequested) result = await RuntimeDataService.FetchPageAsync(service, context, request);
            else {
                var rows = await service.QueryAsync(request);
                result = new SmartList<Record>(rows.Rows) { Facets = rows.Facets };
            }
            var alias = _countRequested ? request.Query.PageCountOperation?.Alias : null;
            var aggregateOnly = request.Query.AggregateItems.Any(item =>
                !(alias != null && item.Function == AggregateFunction.Count && item.Alias == alias));
            if (aggregateOnly) {
                if (result.Count > 0) foreach (var pair in result[0]) result.Aggregations[pair.Key] = pair.Value;
                result.Clear();
            }
            var entities = new SmartList<Generated.Models.SalesLine>() {
                TotalCount = result.TotalCount, Aggregations = result.Aggregations,
                Summary = result.Summary, Facets = result.Facets
            };
            foreach (var row in result)
                entities.Add(Generated.Models.SalesLine.FromRecord(row, new EntityRoot()));
            global::TeaQL.Runtime.EntityQueryProperties.CaptureList(entities, request.Query);
            return entities;
        }

        private IAsyncEnumerable<Generated.Models.SalesLine> ExecuteForStreamInternalAsync(
            UserContext context,
            int chunkSize,
            CancellationToken cancellationToken = default)
        {
            EnsureIntent();
            var service = context.RequireResource<IDataService>();
            if (service is not IStreamQueryExecutor streaming)
                throw new NotSupportedException("The configured data service does not provide a local streaming cursor; federation streaming requires a separate protocol");
            var request = context.PrepareQueryRequest(new QueryRequest(_query, new QueryIntent(_comment, _purpose)));
            if (request.Query.AggregateItems.Count > 0 || request.Query.GroupByItems.Count > 0 || request.Query.ObjectGroupBys.Count > 0)
                throw new InvalidOperationException("Entity streams require entity rows; use a record or aggregation query");
            return RuntimeDataService.StreamEntities(context, request,
                row => global::TeaQL.Runtime.EntityQueryProperties.Capture(
                    Generated.Models.SalesLine.FromRecord(row, new EntityRoot()), request.Query),
                chunkSize, cancellationToken);
        }

        private void EnsureIntent()
        {
            _ = new QueryIntent(_comment, _purpose);
        }

    }

    public sealed class ExecutableSalesLineRequest
    {
        private readonly Func<UserContext, Task<QueryResult>> _executeForRows;
        private readonly Func<UserContext, Task<Generated.Models.SalesLine?>> _executeForOne;
        private readonly Func<UserContext, Task<SmartList<Generated.Models.SalesLine>>> _executeForList;
        private readonly Func<UserContext, int, CancellationToken, IAsyncEnumerable<Generated.Models.SalesLine>> _executeForStream;
        private readonly Action<string> _comment;
        private readonly Action _ensureIntent;

        internal ExecutableSalesLineRequest(
            Func<UserContext, Task<QueryResult>> executeForRows,
            Func<UserContext, Task<Generated.Models.SalesLine?>> executeForOne,
            Func<UserContext, Task<SmartList<Generated.Models.SalesLine>>> executeForList,
            Func<UserContext, int, CancellationToken, IAsyncEnumerable<Generated.Models.SalesLine>> executeForStream,
            Action<string> comment,
            Action ensureIntent)
        {
            _executeForRows = executeForRows;
            _executeForOne = executeForOne;
            _executeForList = executeForList;
            _executeForStream = executeForStream;
            _comment = comment;
            _ensureIntent = ensureIntent;
        }

        public ExecutableSalesLineRequest Comment(string c)
        {
            _comment(c);
            return this;
        }

        public async Task<Generated.Models.SalesLine> NewEntityAsync(UserContext context)
        {
            _ensureIntent();
            ArgumentNullException.ThrowIfNull(context);
            var identity = checked((long)await context.NextIdAsync("SalesLine").ConfigureAwait(false));
            return context.InitializeEntity("SalesLine", Generated.Models.SalesLine.TeaqlNewWithReservedId(identity),
                entity => entity.TeaqlValidateReservedIdentity(identity));
        }
        public Task<QueryResult> ExecuteForRowsAsync(UserContext context)
            => _executeForRows(context);

        public Task<SmartList<Generated.Models.SalesLine>> ExecuteForListAsync(UserContext context)
            => _executeForList(context);

        public IAsyncEnumerable<Generated.Models.SalesLine> ExecuteForStreamAsync(
            UserContext context,
            int chunkSize = 1000,
            CancellationToken cancellationToken = default)
            => _executeForStream(context, chunkSize, cancellationToken);

        public Task<Generated.Models.SalesLine?> ExecuteForOneAsync(
            UserContext context)
            => _executeForOne(context);
    }

}