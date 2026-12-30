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
    public class SalesOrderRequest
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

        public SalesOrderRequest()
        {
            _query = new SelectQuery("SalesOrder");
            _query.Project("id");
            _query.Project("version");
            _query.AndFilter(new FilterExpression { Operator = "gt", Field = "version", Expected = 0L });
        }

        public SelectQuery GetQuery() => _query;

        public SalesOrderRequest FilterByJson(string source, Action<DynamicSearchWarning>? warn = null)
        {
            var result = DynamicSearch.MergeGeneratedScalar(_query, source, GeneratedSearchModels.Models, warn);
            _query = result.Query;
            _dynamicSearchWarnings.AddRange(result.Warnings);
            return this;
        }

        public IReadOnlyList<DynamicSearchWarning> DynamicSearchWarnings => _dynamicSearchWarnings.ToArray();

        public SalesOrderRequest WithDeletedRows()
        {
            _query.Filters.RemoveAll(filter => filter.Field == "version" && filter.Operator == "gt");
            return this;
        }

        public SalesOrderRequest DeletedRowsOnly()
        {
            WithDeletedRows();
            _query.AndFilter(new FilterExpression { Operator = "lt", Field = "version", Expected = 0L });
            return this;
        }

        public SalesOrderRequest Comment(string c)
        {
            _query.Comment(c);
            _comment = c;
            return this;
        }

        public ExecutableSalesOrderRequest Purpose(string p)
        {
            p = QueryIntent.RequirePurpose(p);
            _query.Purpose(p);
            _purpose = p;
            return new ExecutableSalesOrderRequest(
                ExecuteForListInternalAsync,
                ExecuteForOneInternalAsync,
                ExecuteForListWithMetadataInternalAsync,
                ExecuteForStreamInternalAsync,
                c => Comment(c),
                EnsureIntent);
        }

        public SalesOrderRequest OptimizeForContinuousPageFetch()
        {
            _query.OptimizeForContinuousPageFetch();
            return this;
        }

        public SalesOrderRequest OptimizeForContinuousPageFetchWith(string namespaceName, int ttlSeconds)
        {
            _query.OptimizeForContinuousPageFetchWith(namespaceName, ttlSeconds);
            return this;
        }

        public SalesOrderRequest OptimizePaginationWithIdSet()
        {
            _query.OptimizePaginationWithIdSet();
            return this;
        }

        public SalesOrderRequest OptimizePaginationWithIdSet(string namespaceName, int ttlSeconds, int maxIds)
        {
            _query.OptimizePaginationWithIdSet(namespaceName, ttlSeconds, maxIds);
            return this;
        }

        public SalesOrderRequest TopNProbeParentThreshold(int threshold)
        {
            _query.TopNProbeParentThreshold(threshold);
            return this;
        }

        public SalesOrderRequest Limit(int n)
        {
            _query.Limit(n);
            return this;
        }

        public SalesOrderRequest Offset(int n)
        {
            _query.Offset(n);
            return this;
        }

        public SalesOrderRequest SelectSelfFields()
        {
            _query.Project(global::Generated.Models.SalesOrder.__TeaqlFields.ID_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.SalesOrder.__TeaqlFields.RETAIL_STORE_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.SalesOrder.__TeaqlFields.MEMBER_ACCOUNT_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.SalesOrder.__TeaqlFields.SALES_CHANNEL_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.SalesOrder.__TeaqlFields.ORDER_STATUS_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.SalesOrder.__TeaqlFields.ORDER_NUMBER_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.SalesOrder.__TeaqlFields.BUSINESS_DATE_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.SalesOrder.__TeaqlFields.CURRENCY_CODE_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.SalesOrder.__TeaqlFields.TOTAL_MINOR_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.SalesOrder.__TeaqlFields.COST_MINOR_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.SalesOrder.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.SalesOrder.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.SalesOrder.__TeaqlFields.VERSION_PROPERTY_QUERY);
            return this;
        }

                public SalesOrderRequest SelectId()
                {
                    _query.Project(global::Generated.Models.SalesOrder.__TeaqlFields.ID_PROPERTY_QUERY);
                    return this;
                }





                public SalesOrderRequest SelectOrderNumber()
                {
                    _query.Project(global::Generated.Models.SalesOrder.__TeaqlFields.ORDER_NUMBER_PROPERTY_QUERY);
                    return this;
                }

                public SalesOrderRequest SelectBusinessDate()
                {
                    _query.Project(global::Generated.Models.SalesOrder.__TeaqlFields.BUSINESS_DATE_PROPERTY_QUERY);
                    return this;
                }

                public SalesOrderRequest SelectCurrencyCode()
                {
                    _query.Project(global::Generated.Models.SalesOrder.__TeaqlFields.CURRENCY_CODE_PROPERTY_QUERY);
                    return this;
                }

                public SalesOrderRequest SelectTotalMinor()
                {
                    _query.Project(global::Generated.Models.SalesOrder.__TeaqlFields.TOTAL_MINOR_PROPERTY_QUERY);
                    return this;
                }

                public SalesOrderRequest SelectCostMinor()
                {
                    _query.Project(global::Generated.Models.SalesOrder.__TeaqlFields.COST_MINOR_PROPERTY_QUERY);
                    return this;
                }

                public SalesOrderRequest SelectCreateTime()
                {
                    _query.Project(global::Generated.Models.SalesOrder.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY);
                    return this;
                }

                public SalesOrderRequest SelectUpdateTime()
                {
                    _query.Project(global::Generated.Models.SalesOrder.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY);
                    return this;
                }

                public SalesOrderRequest SelectVersion()
                {
                    _query.Project(global::Generated.Models.SalesOrder.__TeaqlFields.VERSION_PROPERTY_QUERY);
                    return this;
                }

                public SalesOrderRequest SelectRetailStore()
                {
                    return SelectRetailStoreWith(new RetailStoreRequest());
                }

                public SalesOrderRequest SelectRetailStoreWith(RetailStoreRequest related)
                {
                    _query.Project(global::Generated.Models.SalesOrder.__TeaqlFields.RETAIL_STORE_PROPERTY_QUERY);
                    _query.ForwardRelationQuery(global::Generated.Models.SalesOrder.__TeaqlFields.RETAIL_STORE_PROPERTY_MEMBER, "RetailStore", global::Generated.Models.SalesOrder.__TeaqlFields.RETAIL_STORE_PROPERTY_QUERY, related.GetQuery());
                    _query.RelationLoads[^1] = _query.RelationLoads[^1] with {
                        Operation = new QueryOperation("relation", "SelectRetailStoreWith", Relation: global::Generated.Models.SalesOrder.__TeaqlFields.RETAIL_STORE_PROPERTY_MEMBER)
                    };
                    return this;
                }
                public SalesOrderRequest SelectMemberAccount()
                {
                    return SelectMemberAccountWith(new MemberAccountRequest());
                }

                public SalesOrderRequest SelectMemberAccountWith(MemberAccountRequest related)
                {
                    _query.Project(global::Generated.Models.SalesOrder.__TeaqlFields.MEMBER_ACCOUNT_PROPERTY_QUERY);
                    _query.ForwardRelationQuery(global::Generated.Models.SalesOrder.__TeaqlFields.MEMBER_ACCOUNT_PROPERTY_MEMBER, "MemberAccount", global::Generated.Models.SalesOrder.__TeaqlFields.MEMBER_ACCOUNT_PROPERTY_QUERY, related.GetQuery());
                    _query.RelationLoads[^1] = _query.RelationLoads[^1] with {
                        Operation = new QueryOperation("relation", "SelectMemberAccountWith", Relation: global::Generated.Models.SalesOrder.__TeaqlFields.MEMBER_ACCOUNT_PROPERTY_MEMBER)
                    };
                    return this;
                }
                public SalesOrderRequest SelectSalesChannel()
                {
                    return SelectSalesChannelWith(new SalesChannelRequest());
                }

                public SalesOrderRequest SelectSalesChannelWith(SalesChannelRequest related)
                {
                    _query.Project(global::Generated.Models.SalesOrder.__TeaqlFields.SALES_CHANNEL_PROPERTY_QUERY);
                    _query.ForwardRelationQuery(global::Generated.Models.SalesOrder.__TeaqlFields.SALES_CHANNEL_PROPERTY_MEMBER, "SalesChannel", global::Generated.Models.SalesOrder.__TeaqlFields.SALES_CHANNEL_PROPERTY_QUERY, related.GetQuery());
                    _query.RelationLoads[^1] = _query.RelationLoads[^1] with {
                        Operation = new QueryOperation("relation", "SelectSalesChannelWith", Relation: global::Generated.Models.SalesOrder.__TeaqlFields.SALES_CHANNEL_PROPERTY_MEMBER)
                    };
                    return this;
                }
                public SalesOrderRequest SelectOrderStatus()
                {
                    return SelectOrderStatusWith(new OrderStatusRequest());
                }

                public SalesOrderRequest SelectOrderStatusWith(OrderStatusRequest related)
                {
                    _query.Project(global::Generated.Models.SalesOrder.__TeaqlFields.ORDER_STATUS_PROPERTY_QUERY);
                    _query.ForwardRelationQuery(global::Generated.Models.SalesOrder.__TeaqlFields.ORDER_STATUS_PROPERTY_MEMBER, "OrderStatus", global::Generated.Models.SalesOrder.__TeaqlFields.ORDER_STATUS_PROPERTY_QUERY, related.GetQuery());
                    _query.RelationLoads[^1] = _query.RelationLoads[^1] with {
                        Operation = new QueryOperation("relation", "SelectOrderStatusWith", Relation: global::Generated.Models.SalesOrder.__TeaqlFields.ORDER_STATUS_PROPERTY_MEMBER)
                    };
                    return this;
                }
                public SalesOrderRequest WithRetailStoreMatching(RetailStoreRequest related)
                {
                    _query.AndFilter(Expr.InSubquery(global::Generated.Models.SalesOrder.__TeaqlFields.RETAIL_STORE_PROPERTY_QUERY, GeneratedRuntimeModule.Module.Metadata.GetEntity("RetailStore")!, related.GetQuery(), "id"));
                    return this;
                }

                public SalesOrderRequest WithoutRetailStoreMatching(RetailStoreRequest related)
                {
                    _query.AndFilter(Expr.NotInSubquery(global::Generated.Models.SalesOrder.__TeaqlFields.RETAIL_STORE_PROPERTY_QUERY, GeneratedRuntimeModule.Module.Metadata.GetEntity("RetailStore")!, related.GetQuery(), "id"));
                    return this;
                }
                public SalesOrderRequest WithMemberAccountMatching(MemberAccountRequest related)
                {
                    _query.AndFilter(Expr.InSubquery(global::Generated.Models.SalesOrder.__TeaqlFields.MEMBER_ACCOUNT_PROPERTY_QUERY, GeneratedRuntimeModule.Module.Metadata.GetEntity("MemberAccount")!, related.GetQuery(), "id"));
                    return this;
                }

                public SalesOrderRequest WithoutMemberAccountMatching(MemberAccountRequest related)
                {
                    _query.AndFilter(Expr.NotInSubquery(global::Generated.Models.SalesOrder.__TeaqlFields.MEMBER_ACCOUNT_PROPERTY_QUERY, GeneratedRuntimeModule.Module.Metadata.GetEntity("MemberAccount")!, related.GetQuery(), "id"));
                    return this;
                }
                public SalesOrderRequest WithSalesChannelMatching(SalesChannelRequest related)
                {
                    _query.AndFilter(Expr.InSubquery(global::Generated.Models.SalesOrder.__TeaqlFields.SALES_CHANNEL_PROPERTY_QUERY, GeneratedRuntimeModule.Module.Metadata.GetEntity("SalesChannel")!, related.GetQuery(), "id"));
                    return this;
                }

                public SalesOrderRequest WithoutSalesChannelMatching(SalesChannelRequest related)
                {
                    _query.AndFilter(Expr.NotInSubquery(global::Generated.Models.SalesOrder.__TeaqlFields.SALES_CHANNEL_PROPERTY_QUERY, GeneratedRuntimeModule.Module.Metadata.GetEntity("SalesChannel")!, related.GetQuery(), "id"));
                    return this;
                }
                public SalesOrderRequest WithOrderStatusMatching(OrderStatusRequest related)
                {
                    _query.AndFilter(Expr.InSubquery(global::Generated.Models.SalesOrder.__TeaqlFields.ORDER_STATUS_PROPERTY_QUERY, GeneratedRuntimeModule.Module.Metadata.GetEntity("OrderStatus")!, related.GetQuery(), "id"));
                    return this;
                }

                public SalesOrderRequest WithoutOrderStatusMatching(OrderStatusRequest related)
                {
                    _query.AndFilter(Expr.NotInSubquery(global::Generated.Models.SalesOrder.__TeaqlFields.ORDER_STATUS_PROPERTY_QUERY, GeneratedRuntimeModule.Module.Metadata.GetEntity("OrderStatus")!, related.GetQuery(), "id"));
                    return this;
                }

                public SalesOrderRequest WithIdIs(object val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.SalesOrder.__TeaqlFields.ID_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesOrderRequest WithIdIsNot(object val)
                {
                    _query.AndFilter(Expr.Ne(global::Generated.Models.SalesOrder.__TeaqlFields.ID_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesOrderRequest WithIdIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.SalesOrder.__TeaqlFields.ID_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public SalesOrderRequest WithIdNotIn(params object[] vals)
                {
                    _query.AndFilter(Expr.NotIn(global::Generated.Models.SalesOrder.__TeaqlFields.ID_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public SalesOrderRequest WithIdGreaterThan(object val)
                {
                    _query.AndFilter(Expr.Gt(global::Generated.Models.SalesOrder.__TeaqlFields.ID_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesOrderRequest WithIdGreaterThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Gte(global::Generated.Models.SalesOrder.__TeaqlFields.ID_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesOrderRequest WithIdLessThan(object val)
                {
                    _query.AndFilter(Expr.Lt(global::Generated.Models.SalesOrder.__TeaqlFields.ID_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesOrderRequest WithIdLessThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Lte(global::Generated.Models.SalesOrder.__TeaqlFields.ID_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesOrderRequest WithIdBetween(object lower, object upper)
                {
                    _query.AndFilter(Expr.Between(global::Generated.Models.SalesOrder.__TeaqlFields.ID_PROPERTY_QUERY, TeaqlQueryValue(lower), TeaqlQueryValue(upper)));
                    return this;
                }

                public SalesOrderRequest WithIdIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.SalesOrder.__TeaqlFields.ID_PROPERTY_QUERY));
                    return this;
                }

                public SalesOrderRequest WithIdIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.SalesOrder.__TeaqlFields.ID_PROPERTY_QUERY));
                    return this;
                }

                public SalesOrderRequest FilterByRetailStore(object val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.SalesOrder.__TeaqlFields.RETAIL_STORE_PROPERTY_QUERY, val));
                    return this;
                }

                public SalesOrderRequest FilterByRetailStoreIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.SalesOrder.__TeaqlFields.RETAIL_STORE_PROPERTY_QUERY, vals));
                    return this;
                }

                public SalesOrderRequest WithRetailStoreIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.SalesOrder.__TeaqlFields.RETAIL_STORE_PROPERTY_QUERY));
                    return this;
                }

                public SalesOrderRequest WithRetailStoreIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.SalesOrder.__TeaqlFields.RETAIL_STORE_PROPERTY_QUERY));
                    return this;
                }

                public SalesOrderRequest FilterByMemberAccount(object val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.SalesOrder.__TeaqlFields.MEMBER_ACCOUNT_PROPERTY_QUERY, val));
                    return this;
                }

                public SalesOrderRequest FilterByMemberAccountIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.SalesOrder.__TeaqlFields.MEMBER_ACCOUNT_PROPERTY_QUERY, vals));
                    return this;
                }

                public SalesOrderRequest WithMemberAccountIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.SalesOrder.__TeaqlFields.MEMBER_ACCOUNT_PROPERTY_QUERY));
                    return this;
                }

                public SalesOrderRequest WithMemberAccountIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.SalesOrder.__TeaqlFields.MEMBER_ACCOUNT_PROPERTY_QUERY));
                    return this;
                }

                public SalesOrderRequest FilterBySalesChannel(object val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.SalesOrder.__TeaqlFields.SALES_CHANNEL_PROPERTY_QUERY, val));
                    return this;
                }

                public SalesOrderRequest FilterBySalesChannelIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.SalesOrder.__TeaqlFields.SALES_CHANNEL_PROPERTY_QUERY, vals));
                    return this;
                }

                public SalesOrderRequest WithSalesChannelIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.SalesOrder.__TeaqlFields.SALES_CHANNEL_PROPERTY_QUERY));
                    return this;
                }

                public SalesOrderRequest WithSalesChannelIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.SalesOrder.__TeaqlFields.SALES_CHANNEL_PROPERTY_QUERY));
                    return this;
                }
                public SalesOrderRequest WithSalesChannelIsOnline()
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.SalesOrder.__TeaqlFields.SALES_CHANNEL_PROPERTY_QUERY, 1001L));
                    return this;
                }

                public SalesOrderRequest WithSalesChannelIsCounter()
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.SalesOrder.__TeaqlFields.SALES_CHANNEL_PROPERTY_QUERY, 1002L));
                    return this;
                }


                public SalesOrderRequest FilterByOrderStatus(object val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.SalesOrder.__TeaqlFields.ORDER_STATUS_PROPERTY_QUERY, val));
                    return this;
                }

                public SalesOrderRequest FilterByOrderStatusIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.SalesOrder.__TeaqlFields.ORDER_STATUS_PROPERTY_QUERY, vals));
                    return this;
                }

                public SalesOrderRequest WithOrderStatusIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.SalesOrder.__TeaqlFields.ORDER_STATUS_PROPERTY_QUERY));
                    return this;
                }

                public SalesOrderRequest WithOrderStatusIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.SalesOrder.__TeaqlFields.ORDER_STATUS_PROPERTY_QUERY));
                    return this;
                }
                public SalesOrderRequest WithOrderStatusIsDraft()
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.SalesOrder.__TeaqlFields.ORDER_STATUS_PROPERTY_QUERY, 1001L));
                    return this;
                }

                public SalesOrderRequest WithOrderStatusIsConfirmed()
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.SalesOrder.__TeaqlFields.ORDER_STATUS_PROPERTY_QUERY, 1002L));
                    return this;
                }

                public SalesOrderRequest WithOrderStatusIsPaid()
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.SalesOrder.__TeaqlFields.ORDER_STATUS_PROPERTY_QUERY, 1003L));
                    return this;
                }

                public SalesOrderRequest WithOrderStatusIsCancelled()
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.SalesOrder.__TeaqlFields.ORDER_STATUS_PROPERTY_QUERY, 1004L));
                    return this;
                }


                public SalesOrderRequest WithOrderNumberContaining(string val)
                {
                    _query.AndFilter(Expr.Contain(global::Generated.Models.SalesOrder.__TeaqlFields.ORDER_NUMBER_PROPERTY_QUERY, val));
                    return this;
                }

                public SalesOrderRequest WithOrderNumberIs(string val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.SalesOrder.__TeaqlFields.ORDER_NUMBER_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }
                public SalesOrderRequest WithOrderNumberIsNot(object val)
                {
                    _query.AndFilter(Expr.Ne(global::Generated.Models.SalesOrder.__TeaqlFields.ORDER_NUMBER_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesOrderRequest WithOrderNumberIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.SalesOrder.__TeaqlFields.ORDER_NUMBER_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public SalesOrderRequest WithOrderNumberNotIn(params object[] vals)
                {
                    _query.AndFilter(Expr.NotIn(global::Generated.Models.SalesOrder.__TeaqlFields.ORDER_NUMBER_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public SalesOrderRequest WithOrderNumberGreaterThan(object val)
                {
                    _query.AndFilter(Expr.Gt(global::Generated.Models.SalesOrder.__TeaqlFields.ORDER_NUMBER_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesOrderRequest WithOrderNumberGreaterThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Gte(global::Generated.Models.SalesOrder.__TeaqlFields.ORDER_NUMBER_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesOrderRequest WithOrderNumberLessThan(object val)
                {
                    _query.AndFilter(Expr.Lt(global::Generated.Models.SalesOrder.__TeaqlFields.ORDER_NUMBER_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesOrderRequest WithOrderNumberLessThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Lte(global::Generated.Models.SalesOrder.__TeaqlFields.ORDER_NUMBER_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesOrderRequest WithOrderNumberBetween(object lower, object upper)
                {
                    _query.AndFilter(Expr.Between(global::Generated.Models.SalesOrder.__TeaqlFields.ORDER_NUMBER_PROPERTY_QUERY, TeaqlQueryValue(lower), TeaqlQueryValue(upper)));
                    return this;
                }

                public SalesOrderRequest WithOrderNumberIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.SalesOrder.__TeaqlFields.ORDER_NUMBER_PROPERTY_QUERY));
                    return this;
                }

                public SalesOrderRequest WithOrderNumberIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.SalesOrder.__TeaqlFields.ORDER_NUMBER_PROPERTY_QUERY));
                    return this;
                }
                public SalesOrderRequest WithOrderNumberNotContaining(string val)
                {
                    _query.AndFilter(Expr.NotContain(global::Generated.Models.SalesOrder.__TeaqlFields.ORDER_NUMBER_PROPERTY_QUERY, val));
                    return this;
                }

                public SalesOrderRequest WithOrderNumberStartingWith(string val)
                {
                    _query.AndFilter(Expr.BeginWith(global::Generated.Models.SalesOrder.__TeaqlFields.ORDER_NUMBER_PROPERTY_QUERY, val));
                    return this;
                }

                public SalesOrderRequest WithOrderNumberNotStartingWith(string val)
                {
                    _query.AndFilter(Expr.NotBeginWith(global::Generated.Models.SalesOrder.__TeaqlFields.ORDER_NUMBER_PROPERTY_QUERY, val));
                    return this;
                }

                public SalesOrderRequest WithOrderNumberEndingWith(string val)
                {
                    _query.AndFilter(Expr.EndWith(global::Generated.Models.SalesOrder.__TeaqlFields.ORDER_NUMBER_PROPERTY_QUERY, val));
                    return this;
                }

                public SalesOrderRequest WithOrderNumberNotEndingWith(string val)
                {
                    _query.AndFilter(Expr.NotEndWith(global::Generated.Models.SalesOrder.__TeaqlFields.ORDER_NUMBER_PROPERTY_QUERY, val));
                    return this;
                }

                public SalesOrderRequest WithOrderNumberSoundingLike(string val)
                {
                    _query.AndFilter(Expr.SoundLike(global::Generated.Models.SalesOrder.__TeaqlFields.ORDER_NUMBER_PROPERTY_QUERY, val));
                    return this;
                }

                public SalesOrderRequest WithBusinessDateIs(object val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.SalesOrder.__TeaqlFields.BUSINESS_DATE_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesOrderRequest WithBusinessDateIsNot(object val)
                {
                    _query.AndFilter(Expr.Ne(global::Generated.Models.SalesOrder.__TeaqlFields.BUSINESS_DATE_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesOrderRequest WithBusinessDateIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.SalesOrder.__TeaqlFields.BUSINESS_DATE_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public SalesOrderRequest WithBusinessDateNotIn(params object[] vals)
                {
                    _query.AndFilter(Expr.NotIn(global::Generated.Models.SalesOrder.__TeaqlFields.BUSINESS_DATE_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public SalesOrderRequest WithBusinessDateGreaterThan(object val)
                {
                    _query.AndFilter(Expr.Gt(global::Generated.Models.SalesOrder.__TeaqlFields.BUSINESS_DATE_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesOrderRequest WithBusinessDateGreaterThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Gte(global::Generated.Models.SalesOrder.__TeaqlFields.BUSINESS_DATE_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesOrderRequest WithBusinessDateLessThan(object val)
                {
                    _query.AndFilter(Expr.Lt(global::Generated.Models.SalesOrder.__TeaqlFields.BUSINESS_DATE_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesOrderRequest WithBusinessDateLessThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Lte(global::Generated.Models.SalesOrder.__TeaqlFields.BUSINESS_DATE_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesOrderRequest WithBusinessDateBetween(object lower, object upper)
                {
                    _query.AndFilter(Expr.Between(global::Generated.Models.SalesOrder.__TeaqlFields.BUSINESS_DATE_PROPERTY_QUERY, TeaqlQueryValue(lower), TeaqlQueryValue(upper)));
                    return this;
                }

                public SalesOrderRequest WithBusinessDateIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.SalesOrder.__TeaqlFields.BUSINESS_DATE_PROPERTY_QUERY));
                    return this;
                }

                public SalesOrderRequest WithBusinessDateIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.SalesOrder.__TeaqlFields.BUSINESS_DATE_PROPERTY_QUERY));
                    return this;
                }

                public SalesOrderRequest WithCurrencyCodeContaining(string val)
                {
                    _query.AndFilter(Expr.Contain(global::Generated.Models.SalesOrder.__TeaqlFields.CURRENCY_CODE_PROPERTY_QUERY, val));
                    return this;
                }

                public SalesOrderRequest WithCurrencyCodeIs(string val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.SalesOrder.__TeaqlFields.CURRENCY_CODE_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }
                public SalesOrderRequest WithCurrencyCodeIsNot(object val)
                {
                    _query.AndFilter(Expr.Ne(global::Generated.Models.SalesOrder.__TeaqlFields.CURRENCY_CODE_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesOrderRequest WithCurrencyCodeIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.SalesOrder.__TeaqlFields.CURRENCY_CODE_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public SalesOrderRequest WithCurrencyCodeNotIn(params object[] vals)
                {
                    _query.AndFilter(Expr.NotIn(global::Generated.Models.SalesOrder.__TeaqlFields.CURRENCY_CODE_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public SalesOrderRequest WithCurrencyCodeGreaterThan(object val)
                {
                    _query.AndFilter(Expr.Gt(global::Generated.Models.SalesOrder.__TeaqlFields.CURRENCY_CODE_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesOrderRequest WithCurrencyCodeGreaterThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Gte(global::Generated.Models.SalesOrder.__TeaqlFields.CURRENCY_CODE_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesOrderRequest WithCurrencyCodeLessThan(object val)
                {
                    _query.AndFilter(Expr.Lt(global::Generated.Models.SalesOrder.__TeaqlFields.CURRENCY_CODE_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesOrderRequest WithCurrencyCodeLessThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Lte(global::Generated.Models.SalesOrder.__TeaqlFields.CURRENCY_CODE_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesOrderRequest WithCurrencyCodeBetween(object lower, object upper)
                {
                    _query.AndFilter(Expr.Between(global::Generated.Models.SalesOrder.__TeaqlFields.CURRENCY_CODE_PROPERTY_QUERY, TeaqlQueryValue(lower), TeaqlQueryValue(upper)));
                    return this;
                }

                public SalesOrderRequest WithCurrencyCodeIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.SalesOrder.__TeaqlFields.CURRENCY_CODE_PROPERTY_QUERY));
                    return this;
                }

                public SalesOrderRequest WithCurrencyCodeIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.SalesOrder.__TeaqlFields.CURRENCY_CODE_PROPERTY_QUERY));
                    return this;
                }
                public SalesOrderRequest WithCurrencyCodeNotContaining(string val)
                {
                    _query.AndFilter(Expr.NotContain(global::Generated.Models.SalesOrder.__TeaqlFields.CURRENCY_CODE_PROPERTY_QUERY, val));
                    return this;
                }

                public SalesOrderRequest WithCurrencyCodeStartingWith(string val)
                {
                    _query.AndFilter(Expr.BeginWith(global::Generated.Models.SalesOrder.__TeaqlFields.CURRENCY_CODE_PROPERTY_QUERY, val));
                    return this;
                }

                public SalesOrderRequest WithCurrencyCodeNotStartingWith(string val)
                {
                    _query.AndFilter(Expr.NotBeginWith(global::Generated.Models.SalesOrder.__TeaqlFields.CURRENCY_CODE_PROPERTY_QUERY, val));
                    return this;
                }

                public SalesOrderRequest WithCurrencyCodeEndingWith(string val)
                {
                    _query.AndFilter(Expr.EndWith(global::Generated.Models.SalesOrder.__TeaqlFields.CURRENCY_CODE_PROPERTY_QUERY, val));
                    return this;
                }

                public SalesOrderRequest WithCurrencyCodeNotEndingWith(string val)
                {
                    _query.AndFilter(Expr.NotEndWith(global::Generated.Models.SalesOrder.__TeaqlFields.CURRENCY_CODE_PROPERTY_QUERY, val));
                    return this;
                }

                public SalesOrderRequest WithCurrencyCodeSoundingLike(string val)
                {
                    _query.AndFilter(Expr.SoundLike(global::Generated.Models.SalesOrder.__TeaqlFields.CURRENCY_CODE_PROPERTY_QUERY, val));
                    return this;
                }

                public SalesOrderRequest WithTotalMinorIs(object val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.SalesOrder.__TeaqlFields.TOTAL_MINOR_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesOrderRequest WithTotalMinorIsNot(object val)
                {
                    _query.AndFilter(Expr.Ne(global::Generated.Models.SalesOrder.__TeaqlFields.TOTAL_MINOR_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesOrderRequest WithTotalMinorIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.SalesOrder.__TeaqlFields.TOTAL_MINOR_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public SalesOrderRequest WithTotalMinorNotIn(params object[] vals)
                {
                    _query.AndFilter(Expr.NotIn(global::Generated.Models.SalesOrder.__TeaqlFields.TOTAL_MINOR_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public SalesOrderRequest WithTotalMinorGreaterThan(object val)
                {
                    _query.AndFilter(Expr.Gt(global::Generated.Models.SalesOrder.__TeaqlFields.TOTAL_MINOR_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesOrderRequest WithTotalMinorGreaterThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Gte(global::Generated.Models.SalesOrder.__TeaqlFields.TOTAL_MINOR_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesOrderRequest WithTotalMinorLessThan(object val)
                {
                    _query.AndFilter(Expr.Lt(global::Generated.Models.SalesOrder.__TeaqlFields.TOTAL_MINOR_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesOrderRequest WithTotalMinorLessThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Lte(global::Generated.Models.SalesOrder.__TeaqlFields.TOTAL_MINOR_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesOrderRequest WithTotalMinorBetween(object lower, object upper)
                {
                    _query.AndFilter(Expr.Between(global::Generated.Models.SalesOrder.__TeaqlFields.TOTAL_MINOR_PROPERTY_QUERY, TeaqlQueryValue(lower), TeaqlQueryValue(upper)));
                    return this;
                }

                public SalesOrderRequest WithTotalMinorIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.SalesOrder.__TeaqlFields.TOTAL_MINOR_PROPERTY_QUERY));
                    return this;
                }

                public SalesOrderRequest WithTotalMinorIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.SalesOrder.__TeaqlFields.TOTAL_MINOR_PROPERTY_QUERY));
                    return this;
                }

                public SalesOrderRequest WithCostMinorIs(object val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.SalesOrder.__TeaqlFields.COST_MINOR_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesOrderRequest WithCostMinorIsNot(object val)
                {
                    _query.AndFilter(Expr.Ne(global::Generated.Models.SalesOrder.__TeaqlFields.COST_MINOR_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesOrderRequest WithCostMinorIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.SalesOrder.__TeaqlFields.COST_MINOR_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public SalesOrderRequest WithCostMinorNotIn(params object[] vals)
                {
                    _query.AndFilter(Expr.NotIn(global::Generated.Models.SalesOrder.__TeaqlFields.COST_MINOR_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public SalesOrderRequest WithCostMinorGreaterThan(object val)
                {
                    _query.AndFilter(Expr.Gt(global::Generated.Models.SalesOrder.__TeaqlFields.COST_MINOR_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesOrderRequest WithCostMinorGreaterThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Gte(global::Generated.Models.SalesOrder.__TeaqlFields.COST_MINOR_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesOrderRequest WithCostMinorLessThan(object val)
                {
                    _query.AndFilter(Expr.Lt(global::Generated.Models.SalesOrder.__TeaqlFields.COST_MINOR_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesOrderRequest WithCostMinorLessThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Lte(global::Generated.Models.SalesOrder.__TeaqlFields.COST_MINOR_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesOrderRequest WithCostMinorBetween(object lower, object upper)
                {
                    _query.AndFilter(Expr.Between(global::Generated.Models.SalesOrder.__TeaqlFields.COST_MINOR_PROPERTY_QUERY, TeaqlQueryValue(lower), TeaqlQueryValue(upper)));
                    return this;
                }

                public SalesOrderRequest WithCostMinorIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.SalesOrder.__TeaqlFields.COST_MINOR_PROPERTY_QUERY));
                    return this;
                }

                public SalesOrderRequest WithCostMinorIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.SalesOrder.__TeaqlFields.COST_MINOR_PROPERTY_QUERY));
                    return this;
                }

                public SalesOrderRequest WithCreateTimeIs(object val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.SalesOrder.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesOrderRequest WithCreateTimeIsNot(object val)
                {
                    _query.AndFilter(Expr.Ne(global::Generated.Models.SalesOrder.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesOrderRequest WithCreateTimeIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.SalesOrder.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public SalesOrderRequest WithCreateTimeNotIn(params object[] vals)
                {
                    _query.AndFilter(Expr.NotIn(global::Generated.Models.SalesOrder.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public SalesOrderRequest WithCreateTimeGreaterThan(object val)
                {
                    _query.AndFilter(Expr.Gt(global::Generated.Models.SalesOrder.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesOrderRequest WithCreateTimeGreaterThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Gte(global::Generated.Models.SalesOrder.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesOrderRequest WithCreateTimeLessThan(object val)
                {
                    _query.AndFilter(Expr.Lt(global::Generated.Models.SalesOrder.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesOrderRequest WithCreateTimeLessThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Lte(global::Generated.Models.SalesOrder.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesOrderRequest WithCreateTimeBetween(object lower, object upper)
                {
                    _query.AndFilter(Expr.Between(global::Generated.Models.SalesOrder.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(lower), TeaqlQueryValue(upper)));
                    return this;
                }

                public SalesOrderRequest WithCreateTimeIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.SalesOrder.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY));
                    return this;
                }

                public SalesOrderRequest WithCreateTimeIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.SalesOrder.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY));
                    return this;
                }

                public SalesOrderRequest WithUpdateTimeIs(object val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.SalesOrder.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesOrderRequest WithUpdateTimeIsNot(object val)
                {
                    _query.AndFilter(Expr.Ne(global::Generated.Models.SalesOrder.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesOrderRequest WithUpdateTimeIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.SalesOrder.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public SalesOrderRequest WithUpdateTimeNotIn(params object[] vals)
                {
                    _query.AndFilter(Expr.NotIn(global::Generated.Models.SalesOrder.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public SalesOrderRequest WithUpdateTimeGreaterThan(object val)
                {
                    _query.AndFilter(Expr.Gt(global::Generated.Models.SalesOrder.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesOrderRequest WithUpdateTimeGreaterThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Gte(global::Generated.Models.SalesOrder.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesOrderRequest WithUpdateTimeLessThan(object val)
                {
                    _query.AndFilter(Expr.Lt(global::Generated.Models.SalesOrder.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesOrderRequest WithUpdateTimeLessThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Lte(global::Generated.Models.SalesOrder.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesOrderRequest WithUpdateTimeBetween(object lower, object upper)
                {
                    _query.AndFilter(Expr.Between(global::Generated.Models.SalesOrder.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(lower), TeaqlQueryValue(upper)));
                    return this;
                }

                public SalesOrderRequest WithUpdateTimeIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.SalesOrder.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY));
                    return this;
                }

                public SalesOrderRequest WithUpdateTimeIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.SalesOrder.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY));
                    return this;
                }

                public SalesOrderRequest WithVersionIs(object val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.SalesOrder.__TeaqlFields.VERSION_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesOrderRequest WithVersionIsNot(object val)
                {
                    _query.AndFilter(Expr.Ne(global::Generated.Models.SalesOrder.__TeaqlFields.VERSION_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesOrderRequest WithVersionIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.SalesOrder.__TeaqlFields.VERSION_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public SalesOrderRequest WithVersionNotIn(params object[] vals)
                {
                    _query.AndFilter(Expr.NotIn(global::Generated.Models.SalesOrder.__TeaqlFields.VERSION_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public SalesOrderRequest WithVersionGreaterThan(object val)
                {
                    _query.AndFilter(Expr.Gt(global::Generated.Models.SalesOrder.__TeaqlFields.VERSION_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesOrderRequest WithVersionGreaterThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Gte(global::Generated.Models.SalesOrder.__TeaqlFields.VERSION_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesOrderRequest WithVersionLessThan(object val)
                {
                    _query.AndFilter(Expr.Lt(global::Generated.Models.SalesOrder.__TeaqlFields.VERSION_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesOrderRequest WithVersionLessThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Lte(global::Generated.Models.SalesOrder.__TeaqlFields.VERSION_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesOrderRequest WithVersionBetween(object lower, object upper)
                {
                    _query.AndFilter(Expr.Between(global::Generated.Models.SalesOrder.__TeaqlFields.VERSION_PROPERTY_QUERY, TeaqlQueryValue(lower), TeaqlQueryValue(upper)));
                    return this;
                }

                public SalesOrderRequest WithVersionIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.SalesOrder.__TeaqlFields.VERSION_PROPERTY_QUERY));
                    return this;
                }

                public SalesOrderRequest WithVersionIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.SalesOrder.__TeaqlFields.VERSION_PROPERTY_QUERY));
                    return this;
                }

                public SalesOrderRequest OrderByIdAscending()
                {
                    _query.OrderBy(global::Generated.Models.SalesOrder.__TeaqlFields.ID_PROPERTY_QUERY, "asc");
                    return this;
                }

                public SalesOrderRequest OrderByIdDescending()
                {
                    _query.OrderBy(global::Generated.Models.SalesOrder.__TeaqlFields.ID_PROPERTY_QUERY, "desc");
                    return this;
                }





                public SalesOrderRequest OrderByOrderNumberAscending()
                {
                    _query.OrderBy(global::Generated.Models.SalesOrder.__TeaqlFields.ORDER_NUMBER_PROPERTY_QUERY, "asc");
                    return this;
                }

                public SalesOrderRequest OrderByOrderNumberDescending()
                {
                    _query.OrderBy(global::Generated.Models.SalesOrder.__TeaqlFields.ORDER_NUMBER_PROPERTY_QUERY, "desc");
                    return this;
                }

                public SalesOrderRequest OrderByBusinessDateAscending()
                {
                    _query.OrderBy(global::Generated.Models.SalesOrder.__TeaqlFields.BUSINESS_DATE_PROPERTY_QUERY, "asc");
                    return this;
                }

                public SalesOrderRequest OrderByBusinessDateDescending()
                {
                    _query.OrderBy(global::Generated.Models.SalesOrder.__TeaqlFields.BUSINESS_DATE_PROPERTY_QUERY, "desc");
                    return this;
                }

                public SalesOrderRequest OrderByCurrencyCodeAscending()
                {
                    _query.OrderBy(global::Generated.Models.SalesOrder.__TeaqlFields.CURRENCY_CODE_PROPERTY_QUERY, "asc");
                    return this;
                }

                public SalesOrderRequest OrderByCurrencyCodeDescending()
                {
                    _query.OrderBy(global::Generated.Models.SalesOrder.__TeaqlFields.CURRENCY_CODE_PROPERTY_QUERY, "desc");
                    return this;
                }

                public SalesOrderRequest OrderByTotalMinorAscending()
                {
                    _query.OrderBy(global::Generated.Models.SalesOrder.__TeaqlFields.TOTAL_MINOR_PROPERTY_QUERY, "asc");
                    return this;
                }

                public SalesOrderRequest OrderByTotalMinorDescending()
                {
                    _query.OrderBy(global::Generated.Models.SalesOrder.__TeaqlFields.TOTAL_MINOR_PROPERTY_QUERY, "desc");
                    return this;
                }

                public SalesOrderRequest OrderByCostMinorAscending()
                {
                    _query.OrderBy(global::Generated.Models.SalesOrder.__TeaqlFields.COST_MINOR_PROPERTY_QUERY, "asc");
                    return this;
                }

                public SalesOrderRequest OrderByCostMinorDescending()
                {
                    _query.OrderBy(global::Generated.Models.SalesOrder.__TeaqlFields.COST_MINOR_PROPERTY_QUERY, "desc");
                    return this;
                }

                public SalesOrderRequest OrderByCreateTimeAscending()
                {
                    _query.OrderBy(global::Generated.Models.SalesOrder.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, "asc");
                    return this;
                }

                public SalesOrderRequest OrderByCreateTimeDescending()
                {
                    _query.OrderBy(global::Generated.Models.SalesOrder.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, "desc");
                    return this;
                }

                public SalesOrderRequest OrderByUpdateTimeAscending()
                {
                    _query.OrderBy(global::Generated.Models.SalesOrder.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, "asc");
                    return this;
                }

                public SalesOrderRequest OrderByUpdateTimeDescending()
                {
                    _query.OrderBy(global::Generated.Models.SalesOrder.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, "desc");
                    return this;
                }

                public SalesOrderRequest OrderByVersionAscending()
                {
                    _query.OrderBy(global::Generated.Models.SalesOrder.__TeaqlFields.VERSION_PROPERTY_QUERY, "asc");
                    return this;
                }

                public SalesOrderRequest OrderByVersionDescending()
                {
                    _query.OrderBy(global::Generated.Models.SalesOrder.__TeaqlFields.VERSION_PROPERTY_QUERY, "desc");
                    return this;
                }


        public SalesOrderRequest Count()
        {
            return CountAs("count");
        }

        public SalesOrderRequest CountAs(string retName)
        {
            _countRequested = true;
            _query.Aggregate("Count", "id", retName);
            _query.PageCountOperation = new QueryOperation("count", "CountAs", retName);
            return this;
        }

                public SalesOrderRequest MinTotalMinor()
                {
                    return MinTotalMinorAs("minOfTotalMinor");
                }

                public SalesOrderRequest MinTotalMinorAs(string retName)
                {
                    _query.Aggregate("min", global::Generated.Models.SalesOrder.__TeaqlFields.TOTAL_MINOR_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesOrderRequest MaxTotalMinor()
                {
                    return MaxTotalMinorAs("maxOfTotalMinor");
                }

                public SalesOrderRequest MaxTotalMinorAs(string retName)
                {
                    _query.Aggregate("max", global::Generated.Models.SalesOrder.__TeaqlFields.TOTAL_MINOR_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesOrderRequest SumTotalMinor()
                {
                    return SumTotalMinorAs("sumOfTotalMinor");
                }

                public SalesOrderRequest SumTotalMinorAs(string retName)
                {
                    _query.Aggregate("sum", global::Generated.Models.SalesOrder.__TeaqlFields.TOTAL_MINOR_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesOrderRequest AvgTotalMinor()
                {
                    return AvgTotalMinorAs("avgOfTotalMinor");
                }

                public SalesOrderRequest AvgTotalMinorAs(string retName)
                {
                    _query.Aggregate("avg", global::Generated.Models.SalesOrder.__TeaqlFields.TOTAL_MINOR_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesOrderRequest StandardDeviationTotalMinor()
                {
                    return StandardDeviationTotalMinorAs("standardDeviationOfTotalMinor");
                }

                public SalesOrderRequest StandardDeviationTotalMinorAs(string retName)
                {
                    _query.Aggregate("stddev", global::Generated.Models.SalesOrder.__TeaqlFields.TOTAL_MINOR_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesOrderRequest SquareRootOfPopulationStandardDeviationTotalMinor()
                {
                    return SquareRootOfPopulationStandardDeviationTotalMinorAs("squareRootOfPopulationStandardDeviationOfTotalMinor");
                }

                public SalesOrderRequest SquareRootOfPopulationStandardDeviationTotalMinorAs(string retName)
                {
                    _query.Aggregate("stddev_pop", global::Generated.Models.SalesOrder.__TeaqlFields.TOTAL_MINOR_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesOrderRequest SampleVarianceTotalMinor()
                {
                    return SampleVarianceTotalMinorAs("sampleVarianceOfTotalMinor");
                }

                public SalesOrderRequest SampleVarianceTotalMinorAs(string retName)
                {
                    _query.Aggregate("var_samp", global::Generated.Models.SalesOrder.__TeaqlFields.TOTAL_MINOR_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesOrderRequest SamplePopulationVarianceTotalMinor()
                {
                    return SamplePopulationVarianceTotalMinorAs("samplePopulationVarianceOfTotalMinor");
                }

                public SalesOrderRequest SamplePopulationVarianceTotalMinorAs(string retName)
                {
                    _query.Aggregate("var_pop", global::Generated.Models.SalesOrder.__TeaqlFields.TOTAL_MINOR_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesOrderRequest MinCostMinor()
                {
                    return MinCostMinorAs("minOfCostMinor");
                }

                public SalesOrderRequest MinCostMinorAs(string retName)
                {
                    _query.Aggregate("min", global::Generated.Models.SalesOrder.__TeaqlFields.COST_MINOR_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesOrderRequest MaxCostMinor()
                {
                    return MaxCostMinorAs("maxOfCostMinor");
                }

                public SalesOrderRequest MaxCostMinorAs(string retName)
                {
                    _query.Aggregate("max", global::Generated.Models.SalesOrder.__TeaqlFields.COST_MINOR_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesOrderRequest SumCostMinor()
                {
                    return SumCostMinorAs("sumOfCostMinor");
                }

                public SalesOrderRequest SumCostMinorAs(string retName)
                {
                    _query.Aggregate("sum", global::Generated.Models.SalesOrder.__TeaqlFields.COST_MINOR_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesOrderRequest AvgCostMinor()
                {
                    return AvgCostMinorAs("avgOfCostMinor");
                }

                public SalesOrderRequest AvgCostMinorAs(string retName)
                {
                    _query.Aggregate("avg", global::Generated.Models.SalesOrder.__TeaqlFields.COST_MINOR_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesOrderRequest StandardDeviationCostMinor()
                {
                    return StandardDeviationCostMinorAs("standardDeviationOfCostMinor");
                }

                public SalesOrderRequest StandardDeviationCostMinorAs(string retName)
                {
                    _query.Aggregate("stddev", global::Generated.Models.SalesOrder.__TeaqlFields.COST_MINOR_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesOrderRequest SquareRootOfPopulationStandardDeviationCostMinor()
                {
                    return SquareRootOfPopulationStandardDeviationCostMinorAs("squareRootOfPopulationStandardDeviationOfCostMinor");
                }

                public SalesOrderRequest SquareRootOfPopulationStandardDeviationCostMinorAs(string retName)
                {
                    _query.Aggregate("stddev_pop", global::Generated.Models.SalesOrder.__TeaqlFields.COST_MINOR_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesOrderRequest SampleVarianceCostMinor()
                {
                    return SampleVarianceCostMinorAs("sampleVarianceOfCostMinor");
                }

                public SalesOrderRequest SampleVarianceCostMinorAs(string retName)
                {
                    _query.Aggregate("var_samp", global::Generated.Models.SalesOrder.__TeaqlFields.COST_MINOR_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesOrderRequest SamplePopulationVarianceCostMinor()
                {
                    return SamplePopulationVarianceCostMinorAs("samplePopulationVarianceOfCostMinor");
                }

                public SalesOrderRequest SamplePopulationVarianceCostMinorAs(string retName)
                {
                    _query.Aggregate("var_pop", global::Generated.Models.SalesOrder.__TeaqlFields.COST_MINOR_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesOrderRequest GroupById()
                {
                    _query.GroupBy(global::Generated.Models.SalesOrder.__TeaqlFields.ID_PROPERTY_QUERY);
                    return this;
                }

                public SalesOrderRequest GroupByIdAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.SalesOrder.__TeaqlFields.ID_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesOrderRequest GroupByRetailStore()
                {
                    _query.GroupBy(global::Generated.Models.SalesOrder.__TeaqlFields.RETAIL_STORE_PROPERTY_QUERY);
                    return this;
                }

                public SalesOrderRequest GroupByRetailStoreAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.SalesOrder.__TeaqlFields.RETAIL_STORE_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesOrderRequest GroupByMemberAccount()
                {
                    _query.GroupBy(global::Generated.Models.SalesOrder.__TeaqlFields.MEMBER_ACCOUNT_PROPERTY_QUERY);
                    return this;
                }

                public SalesOrderRequest GroupByMemberAccountAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.SalesOrder.__TeaqlFields.MEMBER_ACCOUNT_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesOrderRequest GroupBySalesChannel()
                {
                    _query.GroupBy(global::Generated.Models.SalesOrder.__TeaqlFields.SALES_CHANNEL_PROPERTY_QUERY);
                    return this;
                }

                public SalesOrderRequest GroupBySalesChannelAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.SalesOrder.__TeaqlFields.SALES_CHANNEL_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesOrderRequest GroupByOrderStatus()
                {
                    _query.GroupBy(global::Generated.Models.SalesOrder.__TeaqlFields.ORDER_STATUS_PROPERTY_QUERY);
                    return this;
                }

                public SalesOrderRequest GroupByOrderStatusAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.SalesOrder.__TeaqlFields.ORDER_STATUS_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesOrderRequest GroupByOrderNumber()
                {
                    _query.GroupBy(global::Generated.Models.SalesOrder.__TeaqlFields.ORDER_NUMBER_PROPERTY_QUERY);
                    return this;
                }

                public SalesOrderRequest GroupByOrderNumberAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.SalesOrder.__TeaqlFields.ORDER_NUMBER_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesOrderRequest GroupByBusinessDate()
                {
                    _query.GroupBy(global::Generated.Models.SalesOrder.__TeaqlFields.BUSINESS_DATE_PROPERTY_QUERY);
                    return this;
                }

                public SalesOrderRequest GroupByBusinessDateAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.SalesOrder.__TeaqlFields.BUSINESS_DATE_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesOrderRequest GroupByCurrencyCode()
                {
                    _query.GroupBy(global::Generated.Models.SalesOrder.__TeaqlFields.CURRENCY_CODE_PROPERTY_QUERY);
                    return this;
                }

                public SalesOrderRequest GroupByCurrencyCodeAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.SalesOrder.__TeaqlFields.CURRENCY_CODE_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesOrderRequest GroupByTotalMinor()
                {
                    _query.GroupBy(global::Generated.Models.SalesOrder.__TeaqlFields.TOTAL_MINOR_PROPERTY_QUERY);
                    return this;
                }

                public SalesOrderRequest GroupByTotalMinorAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.SalesOrder.__TeaqlFields.TOTAL_MINOR_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesOrderRequest GroupByCostMinor()
                {
                    _query.GroupBy(global::Generated.Models.SalesOrder.__TeaqlFields.COST_MINOR_PROPERTY_QUERY);
                    return this;
                }

                public SalesOrderRequest GroupByCostMinorAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.SalesOrder.__TeaqlFields.COST_MINOR_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesOrderRequest GroupByCreateTime()
                {
                    _query.GroupBy(global::Generated.Models.SalesOrder.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY);
                    return this;
                }

                public SalesOrderRequest GroupByCreateTimeAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.SalesOrder.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesOrderRequest GroupByUpdateTime()
                {
                    _query.GroupBy(global::Generated.Models.SalesOrder.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY);
                    return this;
                }

                public SalesOrderRequest GroupByUpdateTimeAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.SalesOrder.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesOrderRequest GroupByVersion()
                {
                    _query.GroupBy(global::Generated.Models.SalesOrder.__TeaqlFields.VERSION_PROPERTY_QUERY);
                    return this;
                }

                public SalesOrderRequest GroupByVersionAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.SalesOrder.__TeaqlFields.VERSION_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesOrderRequest SelectSalesLineList()
                {
                    return SelectSalesLineListWith(new SalesLineRequest());
                }

                public SalesOrderRequest SelectSalesLineListWith(SalesLineRequest child)
                {
                    _query.RelationQuery("SalesLineList", "SalesLine", "sales_order", true, child.GetQuery());
                    _query.RelationLoads[^1] = _query.RelationLoads[^1] with {
                        Operation = new QueryOperation("relation", "SelectSalesLineListWith", Relation: "SalesLineList")
                    };
                    return this;
                }
                public SalesOrderRequest HaveSalesLines()
                    => WithSalesLineListMatching(new SalesLineRequest());

                public SalesOrderRequest HaveNoSalesLines()
                    => WithoutSalesLineListMatching(new SalesLineRequest());

                public SalesOrderRequest WithSalesLineListMatching(SalesLineRequest child)
                {
                    _query.AndFilter(Expr.InSubquery("id", GeneratedRuntimeModule.Module.Metadata.GetEntity("SalesLine")!, child.GetQuery(), "sales_order"));
                    return this;
                }

                public SalesOrderRequest WithoutSalesLineListMatching(SalesLineRequest child)
                {
                    _query.AndFilter(Expr.NotInSubquery("id", GeneratedRuntimeModule.Module.Metadata.GetEntity("SalesLine")!, child.GetQuery(), "sales_order"));
                    return this;
                }
                public SalesOrderRequest CountSalesLines()
                    => CountSalesLinesAs("countSalesLines");

                public SalesOrderRequest CountSalesLinesAs(string alias)
                {
                    CountSalesLinesWith(alias, new SalesLineRequest());
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("count", "CountSalesLinesAs", alias, "SalesLineList")
                    };
                    return this;
                }

                public SalesOrderRequest CountSalesLinesWith(string alias, SalesLineRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.CountField("id", alias);
                    _query.RelationAggregate("SalesLineList", "SalesLine", "sales_order", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("count", "CountSalesLinesWith", alias, "SalesLineList")
                    };
                    return this;
                }

                public SalesOrderRequest MinQuantityOfSalesLines()
                    => MinQuantityOfSalesLinesAs("minOfQuantityOfSalesLines", new SalesLineRequest());

                public SalesOrderRequest MinQuantityOfSalesLinesAs(string alias, SalesLineRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("min", "quantity", alias);
                    _query.RelationAggregate("SalesLineList", "SalesLine", "sales_order", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "MinQuantityOfSalesLinesAs", alias, "SalesLineList")
                    };
                    return this;
                }
                public SalesOrderRequest MaxQuantityOfSalesLines()
                    => MaxQuantityOfSalesLinesAs("maxOfQuantityOfSalesLines", new SalesLineRequest());

                public SalesOrderRequest MaxQuantityOfSalesLinesAs(string alias, SalesLineRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("max", "quantity", alias);
                    _query.RelationAggregate("SalesLineList", "SalesLine", "sales_order", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "MaxQuantityOfSalesLinesAs", alias, "SalesLineList")
                    };
                    return this;
                }
                public SalesOrderRequest SumQuantityOfSalesLines()
                    => SumQuantityOfSalesLinesAs("sumOfQuantityOfSalesLines", new SalesLineRequest());

                public SalesOrderRequest SumQuantityOfSalesLinesAs(string alias, SalesLineRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("sum", "quantity", alias);
                    _query.RelationAggregate("SalesLineList", "SalesLine", "sales_order", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SumQuantityOfSalesLinesAs", alias, "SalesLineList")
                    };
                    return this;
                }
                public SalesOrderRequest AvgQuantityOfSalesLines()
                    => AvgQuantityOfSalesLinesAs("avgOfQuantityOfSalesLines", new SalesLineRequest());

                public SalesOrderRequest AvgQuantityOfSalesLinesAs(string alias, SalesLineRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("avg", "quantity", alias);
                    _query.RelationAggregate("SalesLineList", "SalesLine", "sales_order", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "AvgQuantityOfSalesLinesAs", alias, "SalesLineList")
                    };
                    return this;
                }
                public SalesOrderRequest StandardDeviationQuantityOfSalesLines()
                    => StandardDeviationQuantityOfSalesLinesAs("standardDeviationOfQuantityOfSalesLines", new SalesLineRequest());

                public SalesOrderRequest StandardDeviationQuantityOfSalesLinesAs(string alias, SalesLineRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("stddev", "quantity", alias);
                    _query.RelationAggregate("SalesLineList", "SalesLine", "sales_order", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "StandardDeviationQuantityOfSalesLinesAs", alias, "SalesLineList")
                    };
                    return this;
                }
                public SalesOrderRequest SquareRootOfPopulationStandardDeviationQuantityOfSalesLines()
                    => SquareRootOfPopulationStandardDeviationQuantityOfSalesLinesAs("squareRootOfPopulationStandardDeviationOfQuantityOfSalesLines", new SalesLineRequest());

                public SalesOrderRequest SquareRootOfPopulationStandardDeviationQuantityOfSalesLinesAs(string alias, SalesLineRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("stddev_pop", "quantity", alias);
                    _query.RelationAggregate("SalesLineList", "SalesLine", "sales_order", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SquareRootOfPopulationStandardDeviationQuantityOfSalesLinesAs", alias, "SalesLineList")
                    };
                    return this;
                }
                public SalesOrderRequest SampleVarianceQuantityOfSalesLines()
                    => SampleVarianceQuantityOfSalesLinesAs("sampleVarianceOfQuantityOfSalesLines", new SalesLineRequest());

                public SalesOrderRequest SampleVarianceQuantityOfSalesLinesAs(string alias, SalesLineRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("var_samp", "quantity", alias);
                    _query.RelationAggregate("SalesLineList", "SalesLine", "sales_order", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SampleVarianceQuantityOfSalesLinesAs", alias, "SalesLineList")
                    };
                    return this;
                }
                public SalesOrderRequest SamplePopulationVarianceQuantityOfSalesLines()
                    => SamplePopulationVarianceQuantityOfSalesLinesAs("samplePopulationVarianceOfQuantityOfSalesLines", new SalesLineRequest());

                public SalesOrderRequest SamplePopulationVarianceQuantityOfSalesLinesAs(string alias, SalesLineRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("var_pop", "quantity", alias);
                    _query.RelationAggregate("SalesLineList", "SalesLine", "sales_order", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SamplePopulationVarianceQuantityOfSalesLinesAs", alias, "SalesLineList")
                    };
                    return this;
                }
                public SalesOrderRequest MinUnitPriceMinorOfSalesLines()
                    => MinUnitPriceMinorOfSalesLinesAs("minOfUnitPriceMinorOfSalesLines", new SalesLineRequest());

                public SalesOrderRequest MinUnitPriceMinorOfSalesLinesAs(string alias, SalesLineRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("min", "unit_price_minor", alias);
                    _query.RelationAggregate("SalesLineList", "SalesLine", "sales_order", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "MinUnitPriceMinorOfSalesLinesAs", alias, "SalesLineList")
                    };
                    return this;
                }
                public SalesOrderRequest MaxUnitPriceMinorOfSalesLines()
                    => MaxUnitPriceMinorOfSalesLinesAs("maxOfUnitPriceMinorOfSalesLines", new SalesLineRequest());

                public SalesOrderRequest MaxUnitPriceMinorOfSalesLinesAs(string alias, SalesLineRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("max", "unit_price_minor", alias);
                    _query.RelationAggregate("SalesLineList", "SalesLine", "sales_order", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "MaxUnitPriceMinorOfSalesLinesAs", alias, "SalesLineList")
                    };
                    return this;
                }
                public SalesOrderRequest SumUnitPriceMinorOfSalesLines()
                    => SumUnitPriceMinorOfSalesLinesAs("sumOfUnitPriceMinorOfSalesLines", new SalesLineRequest());

                public SalesOrderRequest SumUnitPriceMinorOfSalesLinesAs(string alias, SalesLineRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("sum", "unit_price_minor", alias);
                    _query.RelationAggregate("SalesLineList", "SalesLine", "sales_order", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SumUnitPriceMinorOfSalesLinesAs", alias, "SalesLineList")
                    };
                    return this;
                }
                public SalesOrderRequest AvgUnitPriceMinorOfSalesLines()
                    => AvgUnitPriceMinorOfSalesLinesAs("avgOfUnitPriceMinorOfSalesLines", new SalesLineRequest());

                public SalesOrderRequest AvgUnitPriceMinorOfSalesLinesAs(string alias, SalesLineRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("avg", "unit_price_minor", alias);
                    _query.RelationAggregate("SalesLineList", "SalesLine", "sales_order", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "AvgUnitPriceMinorOfSalesLinesAs", alias, "SalesLineList")
                    };
                    return this;
                }
                public SalesOrderRequest StandardDeviationUnitPriceMinorOfSalesLines()
                    => StandardDeviationUnitPriceMinorOfSalesLinesAs("standardDeviationOfUnitPriceMinorOfSalesLines", new SalesLineRequest());

                public SalesOrderRequest StandardDeviationUnitPriceMinorOfSalesLinesAs(string alias, SalesLineRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("stddev", "unit_price_minor", alias);
                    _query.RelationAggregate("SalesLineList", "SalesLine", "sales_order", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "StandardDeviationUnitPriceMinorOfSalesLinesAs", alias, "SalesLineList")
                    };
                    return this;
                }
                public SalesOrderRequest SquareRootOfPopulationStandardDeviationUnitPriceMinorOfSalesLines()
                    => SquareRootOfPopulationStandardDeviationUnitPriceMinorOfSalesLinesAs("squareRootOfPopulationStandardDeviationOfUnitPriceMinorOfSalesLines", new SalesLineRequest());

                public SalesOrderRequest SquareRootOfPopulationStandardDeviationUnitPriceMinorOfSalesLinesAs(string alias, SalesLineRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("stddev_pop", "unit_price_minor", alias);
                    _query.RelationAggregate("SalesLineList", "SalesLine", "sales_order", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SquareRootOfPopulationStandardDeviationUnitPriceMinorOfSalesLinesAs", alias, "SalesLineList")
                    };
                    return this;
                }
                public SalesOrderRequest SampleVarianceUnitPriceMinorOfSalesLines()
                    => SampleVarianceUnitPriceMinorOfSalesLinesAs("sampleVarianceOfUnitPriceMinorOfSalesLines", new SalesLineRequest());

                public SalesOrderRequest SampleVarianceUnitPriceMinorOfSalesLinesAs(string alias, SalesLineRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("var_samp", "unit_price_minor", alias);
                    _query.RelationAggregate("SalesLineList", "SalesLine", "sales_order", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SampleVarianceUnitPriceMinorOfSalesLinesAs", alias, "SalesLineList")
                    };
                    return this;
                }
                public SalesOrderRequest SamplePopulationVarianceUnitPriceMinorOfSalesLines()
                    => SamplePopulationVarianceUnitPriceMinorOfSalesLinesAs("samplePopulationVarianceOfUnitPriceMinorOfSalesLines", new SalesLineRequest());

                public SalesOrderRequest SamplePopulationVarianceUnitPriceMinorOfSalesLinesAs(string alias, SalesLineRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("var_pop", "unit_price_minor", alias);
                    _query.RelationAggregate("SalesLineList", "SalesLine", "sales_order", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SamplePopulationVarianceUnitPriceMinorOfSalesLinesAs", alias, "SalesLineList")
                    };
                    return this;
                }
                public SalesOrderRequest MinDiscountMinorOfSalesLines()
                    => MinDiscountMinorOfSalesLinesAs("minOfDiscountMinorOfSalesLines", new SalesLineRequest());

                public SalesOrderRequest MinDiscountMinorOfSalesLinesAs(string alias, SalesLineRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("min", "discount_minor", alias);
                    _query.RelationAggregate("SalesLineList", "SalesLine", "sales_order", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "MinDiscountMinorOfSalesLinesAs", alias, "SalesLineList")
                    };
                    return this;
                }
                public SalesOrderRequest MaxDiscountMinorOfSalesLines()
                    => MaxDiscountMinorOfSalesLinesAs("maxOfDiscountMinorOfSalesLines", new SalesLineRequest());

                public SalesOrderRequest MaxDiscountMinorOfSalesLinesAs(string alias, SalesLineRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("max", "discount_minor", alias);
                    _query.RelationAggregate("SalesLineList", "SalesLine", "sales_order", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "MaxDiscountMinorOfSalesLinesAs", alias, "SalesLineList")
                    };
                    return this;
                }
                public SalesOrderRequest SumDiscountMinorOfSalesLines()
                    => SumDiscountMinorOfSalesLinesAs("sumOfDiscountMinorOfSalesLines", new SalesLineRequest());

                public SalesOrderRequest SumDiscountMinorOfSalesLinesAs(string alias, SalesLineRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("sum", "discount_minor", alias);
                    _query.RelationAggregate("SalesLineList", "SalesLine", "sales_order", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SumDiscountMinorOfSalesLinesAs", alias, "SalesLineList")
                    };
                    return this;
                }
                public SalesOrderRequest AvgDiscountMinorOfSalesLines()
                    => AvgDiscountMinorOfSalesLinesAs("avgOfDiscountMinorOfSalesLines", new SalesLineRequest());

                public SalesOrderRequest AvgDiscountMinorOfSalesLinesAs(string alias, SalesLineRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("avg", "discount_minor", alias);
                    _query.RelationAggregate("SalesLineList", "SalesLine", "sales_order", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "AvgDiscountMinorOfSalesLinesAs", alias, "SalesLineList")
                    };
                    return this;
                }
                public SalesOrderRequest StandardDeviationDiscountMinorOfSalesLines()
                    => StandardDeviationDiscountMinorOfSalesLinesAs("standardDeviationOfDiscountMinorOfSalesLines", new SalesLineRequest());

                public SalesOrderRequest StandardDeviationDiscountMinorOfSalesLinesAs(string alias, SalesLineRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("stddev", "discount_minor", alias);
                    _query.RelationAggregate("SalesLineList", "SalesLine", "sales_order", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "StandardDeviationDiscountMinorOfSalesLinesAs", alias, "SalesLineList")
                    };
                    return this;
                }
                public SalesOrderRequest SquareRootOfPopulationStandardDeviationDiscountMinorOfSalesLines()
                    => SquareRootOfPopulationStandardDeviationDiscountMinorOfSalesLinesAs("squareRootOfPopulationStandardDeviationOfDiscountMinorOfSalesLines", new SalesLineRequest());

                public SalesOrderRequest SquareRootOfPopulationStandardDeviationDiscountMinorOfSalesLinesAs(string alias, SalesLineRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("stddev_pop", "discount_minor", alias);
                    _query.RelationAggregate("SalesLineList", "SalesLine", "sales_order", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SquareRootOfPopulationStandardDeviationDiscountMinorOfSalesLinesAs", alias, "SalesLineList")
                    };
                    return this;
                }
                public SalesOrderRequest SampleVarianceDiscountMinorOfSalesLines()
                    => SampleVarianceDiscountMinorOfSalesLinesAs("sampleVarianceOfDiscountMinorOfSalesLines", new SalesLineRequest());

                public SalesOrderRequest SampleVarianceDiscountMinorOfSalesLinesAs(string alias, SalesLineRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("var_samp", "discount_minor", alias);
                    _query.RelationAggregate("SalesLineList", "SalesLine", "sales_order", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SampleVarianceDiscountMinorOfSalesLinesAs", alias, "SalesLineList")
                    };
                    return this;
                }
                public SalesOrderRequest SamplePopulationVarianceDiscountMinorOfSalesLines()
                    => SamplePopulationVarianceDiscountMinorOfSalesLinesAs("samplePopulationVarianceOfDiscountMinorOfSalesLines", new SalesLineRequest());

                public SalesOrderRequest SamplePopulationVarianceDiscountMinorOfSalesLinesAs(string alias, SalesLineRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("var_pop", "discount_minor", alias);
                    _query.RelationAggregate("SalesLineList", "SalesLine", "sales_order", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SamplePopulationVarianceDiscountMinorOfSalesLinesAs", alias, "SalesLineList")
                    };
                    return this;
                }
                public SalesOrderRequest MinLineAmountMinorOfSalesLines()
                    => MinLineAmountMinorOfSalesLinesAs("minOfLineAmountMinorOfSalesLines", new SalesLineRequest());

                public SalesOrderRequest MinLineAmountMinorOfSalesLinesAs(string alias, SalesLineRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("min", "line_amount_minor", alias);
                    _query.RelationAggregate("SalesLineList", "SalesLine", "sales_order", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "MinLineAmountMinorOfSalesLinesAs", alias, "SalesLineList")
                    };
                    return this;
                }
                public SalesOrderRequest MaxLineAmountMinorOfSalesLines()
                    => MaxLineAmountMinorOfSalesLinesAs("maxOfLineAmountMinorOfSalesLines", new SalesLineRequest());

                public SalesOrderRequest MaxLineAmountMinorOfSalesLinesAs(string alias, SalesLineRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("max", "line_amount_minor", alias);
                    _query.RelationAggregate("SalesLineList", "SalesLine", "sales_order", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "MaxLineAmountMinorOfSalesLinesAs", alias, "SalesLineList")
                    };
                    return this;
                }
                public SalesOrderRequest SumLineAmountMinorOfSalesLines()
                    => SumLineAmountMinorOfSalesLinesAs("sumOfLineAmountMinorOfSalesLines", new SalesLineRequest());

                public SalesOrderRequest SumLineAmountMinorOfSalesLinesAs(string alias, SalesLineRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("sum", "line_amount_minor", alias);
                    _query.RelationAggregate("SalesLineList", "SalesLine", "sales_order", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SumLineAmountMinorOfSalesLinesAs", alias, "SalesLineList")
                    };
                    return this;
                }
                public SalesOrderRequest AvgLineAmountMinorOfSalesLines()
                    => AvgLineAmountMinorOfSalesLinesAs("avgOfLineAmountMinorOfSalesLines", new SalesLineRequest());

                public SalesOrderRequest AvgLineAmountMinorOfSalesLinesAs(string alias, SalesLineRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("avg", "line_amount_minor", alias);
                    _query.RelationAggregate("SalesLineList", "SalesLine", "sales_order", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "AvgLineAmountMinorOfSalesLinesAs", alias, "SalesLineList")
                    };
                    return this;
                }
                public SalesOrderRequest StandardDeviationLineAmountMinorOfSalesLines()
                    => StandardDeviationLineAmountMinorOfSalesLinesAs("standardDeviationOfLineAmountMinorOfSalesLines", new SalesLineRequest());

                public SalesOrderRequest StandardDeviationLineAmountMinorOfSalesLinesAs(string alias, SalesLineRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("stddev", "line_amount_minor", alias);
                    _query.RelationAggregate("SalesLineList", "SalesLine", "sales_order", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "StandardDeviationLineAmountMinorOfSalesLinesAs", alias, "SalesLineList")
                    };
                    return this;
                }
                public SalesOrderRequest SquareRootOfPopulationStandardDeviationLineAmountMinorOfSalesLines()
                    => SquareRootOfPopulationStandardDeviationLineAmountMinorOfSalesLinesAs("squareRootOfPopulationStandardDeviationOfLineAmountMinorOfSalesLines", new SalesLineRequest());

                public SalesOrderRequest SquareRootOfPopulationStandardDeviationLineAmountMinorOfSalesLinesAs(string alias, SalesLineRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("stddev_pop", "line_amount_minor", alias);
                    _query.RelationAggregate("SalesLineList", "SalesLine", "sales_order", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SquareRootOfPopulationStandardDeviationLineAmountMinorOfSalesLinesAs", alias, "SalesLineList")
                    };
                    return this;
                }
                public SalesOrderRequest SampleVarianceLineAmountMinorOfSalesLines()
                    => SampleVarianceLineAmountMinorOfSalesLinesAs("sampleVarianceOfLineAmountMinorOfSalesLines", new SalesLineRequest());

                public SalesOrderRequest SampleVarianceLineAmountMinorOfSalesLinesAs(string alias, SalesLineRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("var_samp", "line_amount_minor", alias);
                    _query.RelationAggregate("SalesLineList", "SalesLine", "sales_order", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SampleVarianceLineAmountMinorOfSalesLinesAs", alias, "SalesLineList")
                    };
                    return this;
                }
                public SalesOrderRequest SamplePopulationVarianceLineAmountMinorOfSalesLines()
                    => SamplePopulationVarianceLineAmountMinorOfSalesLinesAs("samplePopulationVarianceOfLineAmountMinorOfSalesLines", new SalesLineRequest());

                public SalesOrderRequest SamplePopulationVarianceLineAmountMinorOfSalesLinesAs(string alias, SalesLineRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("var_pop", "line_amount_minor", alias);
                    _query.RelationAggregate("SalesLineList", "SalesLine", "sales_order", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SamplePopulationVarianceLineAmountMinorOfSalesLinesAs", alias, "SalesLineList")
                    };
                    return this;
                }
                public SalesOrderRequest MinUnitCostMinorOfSalesLines()
                    => MinUnitCostMinorOfSalesLinesAs("minOfUnitCostMinorOfSalesLines", new SalesLineRequest());

                public SalesOrderRequest MinUnitCostMinorOfSalesLinesAs(string alias, SalesLineRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("min", "unit_cost_minor", alias);
                    _query.RelationAggregate("SalesLineList", "SalesLine", "sales_order", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "MinUnitCostMinorOfSalesLinesAs", alias, "SalesLineList")
                    };
                    return this;
                }
                public SalesOrderRequest MaxUnitCostMinorOfSalesLines()
                    => MaxUnitCostMinorOfSalesLinesAs("maxOfUnitCostMinorOfSalesLines", new SalesLineRequest());

                public SalesOrderRequest MaxUnitCostMinorOfSalesLinesAs(string alias, SalesLineRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("max", "unit_cost_minor", alias);
                    _query.RelationAggregate("SalesLineList", "SalesLine", "sales_order", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "MaxUnitCostMinorOfSalesLinesAs", alias, "SalesLineList")
                    };
                    return this;
                }
                public SalesOrderRequest SumUnitCostMinorOfSalesLines()
                    => SumUnitCostMinorOfSalesLinesAs("sumOfUnitCostMinorOfSalesLines", new SalesLineRequest());

                public SalesOrderRequest SumUnitCostMinorOfSalesLinesAs(string alias, SalesLineRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("sum", "unit_cost_minor", alias);
                    _query.RelationAggregate("SalesLineList", "SalesLine", "sales_order", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SumUnitCostMinorOfSalesLinesAs", alias, "SalesLineList")
                    };
                    return this;
                }
                public SalesOrderRequest AvgUnitCostMinorOfSalesLines()
                    => AvgUnitCostMinorOfSalesLinesAs("avgOfUnitCostMinorOfSalesLines", new SalesLineRequest());

                public SalesOrderRequest AvgUnitCostMinorOfSalesLinesAs(string alias, SalesLineRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("avg", "unit_cost_minor", alias);
                    _query.RelationAggregate("SalesLineList", "SalesLine", "sales_order", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "AvgUnitCostMinorOfSalesLinesAs", alias, "SalesLineList")
                    };
                    return this;
                }
                public SalesOrderRequest StandardDeviationUnitCostMinorOfSalesLines()
                    => StandardDeviationUnitCostMinorOfSalesLinesAs("standardDeviationOfUnitCostMinorOfSalesLines", new SalesLineRequest());

                public SalesOrderRequest StandardDeviationUnitCostMinorOfSalesLinesAs(string alias, SalesLineRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("stddev", "unit_cost_minor", alias);
                    _query.RelationAggregate("SalesLineList", "SalesLine", "sales_order", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "StandardDeviationUnitCostMinorOfSalesLinesAs", alias, "SalesLineList")
                    };
                    return this;
                }
                public SalesOrderRequest SquareRootOfPopulationStandardDeviationUnitCostMinorOfSalesLines()
                    => SquareRootOfPopulationStandardDeviationUnitCostMinorOfSalesLinesAs("squareRootOfPopulationStandardDeviationOfUnitCostMinorOfSalesLines", new SalesLineRequest());

                public SalesOrderRequest SquareRootOfPopulationStandardDeviationUnitCostMinorOfSalesLinesAs(string alias, SalesLineRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("stddev_pop", "unit_cost_minor", alias);
                    _query.RelationAggregate("SalesLineList", "SalesLine", "sales_order", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SquareRootOfPopulationStandardDeviationUnitCostMinorOfSalesLinesAs", alias, "SalesLineList")
                    };
                    return this;
                }
                public SalesOrderRequest SampleVarianceUnitCostMinorOfSalesLines()
                    => SampleVarianceUnitCostMinorOfSalesLinesAs("sampleVarianceOfUnitCostMinorOfSalesLines", new SalesLineRequest());

                public SalesOrderRequest SampleVarianceUnitCostMinorOfSalesLinesAs(string alias, SalesLineRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("var_samp", "unit_cost_minor", alias);
                    _query.RelationAggregate("SalesLineList", "SalesLine", "sales_order", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SampleVarianceUnitCostMinorOfSalesLinesAs", alias, "SalesLineList")
                    };
                    return this;
                }
                public SalesOrderRequest SamplePopulationVarianceUnitCostMinorOfSalesLines()
                    => SamplePopulationVarianceUnitCostMinorOfSalesLinesAs("samplePopulationVarianceOfUnitCostMinorOfSalesLines", new SalesLineRequest());

                public SalesOrderRequest SamplePopulationVarianceUnitCostMinorOfSalesLinesAs(string alias, SalesLineRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("var_pop", "unit_cost_minor", alias);
                    _query.RelationAggregate("SalesLineList", "SalesLine", "sales_order", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SamplePopulationVarianceUnitCostMinorOfSalesLinesAs", alias, "SalesLineList")
                    };
                    return this;
                }
                public SalesOrderRequest StatsFromSalesLines(SalesLineRequest child)
                    => StatsFromSalesLinesAs("refinements", child);

                public SalesOrderRequest StatsFromSalesLinesAs(string alias, SalesLineRequest child, bool singleResult = false)
                {
                    _query.StatsFrom("SalesLineList", alias, child.GetQuery(), singleResult,
                        new QueryOperation("aggregate", "StatsFromSalesLinesAs", alias, "SalesLineList"));
                    return this;
                }
                public SalesOrderRequest FacetByRetailStoreAs(
                    string name, RetailStoreRequest request,
                    bool includeAllFacets = true)
                {
                    _query.Facets.Add(new FacetRequest(
                        name, global::Generated.Models.SalesOrder.__TeaqlFields.RETAIL_STORE_PROPERTY_MEMBER, request.GetQuery(), includeAllFacets) {
                        Operation = new QueryOperation("facet", "FacetByRetailStoreAs", name, global::Generated.Models.SalesOrder.__TeaqlFields.RETAIL_STORE_PROPERTY_QUERY)
                    });
                    return this;
                }

                public SalesOrderRequest FacetByMemberAccountAs(
                    string name, MemberAccountRequest request,
                    bool includeAllFacets = true)
                {
                    _query.Facets.Add(new FacetRequest(
                        name, global::Generated.Models.SalesOrder.__TeaqlFields.MEMBER_ACCOUNT_PROPERTY_MEMBER, request.GetQuery(), includeAllFacets) {
                        Operation = new QueryOperation("facet", "FacetByMemberAccountAs", name, global::Generated.Models.SalesOrder.__TeaqlFields.MEMBER_ACCOUNT_PROPERTY_QUERY)
                    });
                    return this;
                }

                public SalesOrderRequest FacetBySalesChannelAs(
                    string name, SalesChannelRequest request,
                    bool includeAllFacets = true)
                {
                    _query.Facets.Add(new FacetRequest(
                        name, global::Generated.Models.SalesOrder.__TeaqlFields.SALES_CHANNEL_PROPERTY_MEMBER, request.GetQuery(), includeAllFacets) {
                        Operation = new QueryOperation("facet", "FacetBySalesChannelAs", name, global::Generated.Models.SalesOrder.__TeaqlFields.SALES_CHANNEL_PROPERTY_QUERY)
                    });
                    return this;
                }

                public SalesOrderRequest FacetByOrderStatusAs(
                    string name, OrderStatusRequest request,
                    bool includeAllFacets = true)
                {
                    _query.Facets.Add(new FacetRequest(
                        name, global::Generated.Models.SalesOrder.__TeaqlFields.ORDER_STATUS_PROPERTY_MEMBER, request.GetQuery(), includeAllFacets) {
                        Operation = new QueryOperation("facet", "FacetByOrderStatusAs", name, global::Generated.Models.SalesOrder.__TeaqlFields.ORDER_STATUS_PROPERTY_QUERY)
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

        private async Task<Generated.Models.SalesOrder?> ExecuteForOneInternalAsync(UserContext context)
        {
            var entities = await ExecuteTypedListInternalAsync(context, true);
            return entities.Count == 0 ? null : entities[0];
        }

        private Task<SmartList<Generated.Models.SalesOrder>> ExecuteForListWithMetadataInternalAsync(UserContext context)
            => ExecuteTypedListInternalAsync(context, false);

        private async Task<SmartList<Generated.Models.SalesOrder>> ExecuteTypedListInternalAsync(UserContext context, bool limitOne)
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
            var entities = new SmartList<Generated.Models.SalesOrder>() {
                TotalCount = result.TotalCount, Aggregations = result.Aggregations,
                Summary = result.Summary, Facets = result.Facets
            };
            foreach (var row in result)
                entities.Add(Generated.Models.SalesOrder.FromRecord(row, new EntityRoot()));
            global::TeaQL.Runtime.EntityQueryProperties.CaptureList(entities, request.Query);
            return entities;
        }

        private IAsyncEnumerable<Generated.Models.SalesOrder> ExecuteForStreamInternalAsync(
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
                    Generated.Models.SalesOrder.FromRecord(row, new EntityRoot()), request.Query),
                chunkSize, cancellationToken);
        }

        private void EnsureIntent()
        {
            _ = new QueryIntent(_comment, _purpose);
        }

    }

    public sealed class ExecutableSalesOrderRequest
    {
        private readonly Func<UserContext, Task<QueryResult>> _executeForRows;
        private readonly Func<UserContext, Task<Generated.Models.SalesOrder?>> _executeForOne;
        private readonly Func<UserContext, Task<SmartList<Generated.Models.SalesOrder>>> _executeForList;
        private readonly Func<UserContext, int, CancellationToken, IAsyncEnumerable<Generated.Models.SalesOrder>> _executeForStream;
        private readonly Action<string> _comment;
        private readonly Action _ensureIntent;

        internal ExecutableSalesOrderRequest(
            Func<UserContext, Task<QueryResult>> executeForRows,
            Func<UserContext, Task<Generated.Models.SalesOrder?>> executeForOne,
            Func<UserContext, Task<SmartList<Generated.Models.SalesOrder>>> executeForList,
            Func<UserContext, int, CancellationToken, IAsyncEnumerable<Generated.Models.SalesOrder>> executeForStream,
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

        public ExecutableSalesOrderRequest Comment(string c)
        {
            _comment(c);
            return this;
        }

        public async Task<Generated.Models.SalesOrder> NewEntityAsync(UserContext context)
        {
            _ensureIntent();
            ArgumentNullException.ThrowIfNull(context);
            var identity = checked((long)await context.NextIdAsync("SalesOrder").ConfigureAwait(false));
            return context.InitializeEntity("SalesOrder", Generated.Models.SalesOrder.TeaqlNewWithReservedId(identity),
                entity => entity.TeaqlValidateReservedIdentity(identity));
        }
        public Task<QueryResult> ExecuteForRowsAsync(UserContext context)
            => _executeForRows(context);

        public Task<SmartList<Generated.Models.SalesOrder>> ExecuteForListAsync(UserContext context)
            => _executeForList(context);

        public IAsyncEnumerable<Generated.Models.SalesOrder> ExecuteForStreamAsync(
            UserContext context,
            int chunkSize = 1000,
            CancellationToken cancellationToken = default)
            => _executeForStream(context, chunkSize, cancellationToken);

        public Task<Generated.Models.SalesOrder?> ExecuteForOneAsync(
            UserContext context)
            => _executeForOne(context);
    }

}