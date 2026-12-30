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
    public class OrderStatusRequest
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

        public OrderStatusRequest()
        {
            _query = new SelectQuery("OrderStatus");
            _query.Project("id");
            _query.Project("version");
            _query.AndFilter(new FilterExpression { Operator = "gt", Field = "version", Expected = 0L });
        }

        public SelectQuery GetQuery() => _query;

        public OrderStatusRequest FilterByJson(string source, Action<DynamicSearchWarning>? warn = null)
        {
            var result = DynamicSearch.MergeGeneratedScalar(_query, source, GeneratedSearchModels.Models, warn);
            _query = result.Query;
            _dynamicSearchWarnings.AddRange(result.Warnings);
            return this;
        }

        public IReadOnlyList<DynamicSearchWarning> DynamicSearchWarnings => _dynamicSearchWarnings.ToArray();

        public OrderStatusRequest WithDeletedRows()
        {
            _query.Filters.RemoveAll(filter => filter.Field == "version" && filter.Operator == "gt");
            return this;
        }

        public OrderStatusRequest DeletedRowsOnly()
        {
            WithDeletedRows();
            _query.AndFilter(new FilterExpression { Operator = "lt", Field = "version", Expected = 0L });
            return this;
        }

        public OrderStatusRequest Comment(string c)
        {
            _query.Comment(c);
            _comment = c;
            return this;
        }

        public ExecutableOrderStatusRequest Purpose(string p)
        {
            p = QueryIntent.RequirePurpose(p);
            _query.Purpose(p);
            _purpose = p;
            return new ExecutableOrderStatusRequest(
                ExecuteForListInternalAsync,
                ExecuteForOneInternalAsync,
                ExecuteForListWithMetadataInternalAsync,
                ExecuteForStreamInternalAsync,
                c => Comment(c),
                EnsureIntent);
        }

        public OrderStatusRequest OptimizeForContinuousPageFetch()
        {
            _query.OptimizeForContinuousPageFetch();
            return this;
        }

        public OrderStatusRequest OptimizeForContinuousPageFetchWith(string namespaceName, int ttlSeconds)
        {
            _query.OptimizeForContinuousPageFetchWith(namespaceName, ttlSeconds);
            return this;
        }

        public OrderStatusRequest OptimizePaginationWithIdSet()
        {
            _query.OptimizePaginationWithIdSet();
            return this;
        }

        public OrderStatusRequest OptimizePaginationWithIdSet(string namespaceName, int ttlSeconds, int maxIds)
        {
            _query.OptimizePaginationWithIdSet(namespaceName, ttlSeconds, maxIds);
            return this;
        }

        public OrderStatusRequest TopNProbeParentThreshold(int threshold)
        {
            _query.TopNProbeParentThreshold(threshold);
            return this;
        }

        public OrderStatusRequest Limit(int n)
        {
            _query.Limit(n);
            return this;
        }

        public OrderStatusRequest Offset(int n)
        {
            _query.Offset(n);
            return this;
        }

        public OrderStatusRequest SelectSelfFields()
        {
            _query.Project(global::Generated.Models.OrderStatus.__TeaqlFields.RETAIL_GROUP_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.OrderStatus.__TeaqlFields.ID_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.OrderStatus.__TeaqlFields.NAME_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.OrderStatus.__TeaqlFields.CODE_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.OrderStatus.__TeaqlFields.COLOR_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.OrderStatus.__TeaqlFields.DISPLAY_ORDER_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.OrderStatus.__TeaqlFields.PROGRESS_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.OrderStatus.__TeaqlFields.VERSION_PROPERTY_QUERY);
            return this;
        }

                public OrderStatusRequest SelectId()
                {
                    _query.Project(global::Generated.Models.OrderStatus.__TeaqlFields.ID_PROPERTY_QUERY);
                    return this;
                }

                public OrderStatusRequest SelectName()
                {
                    _query.Project(global::Generated.Models.OrderStatus.__TeaqlFields.NAME_PROPERTY_QUERY);
                    return this;
                }

                public OrderStatusRequest SelectCode()
                {
                    _query.Project(global::Generated.Models.OrderStatus.__TeaqlFields.CODE_PROPERTY_QUERY);
                    return this;
                }

                public OrderStatusRequest SelectColor()
                {
                    _query.Project(global::Generated.Models.OrderStatus.__TeaqlFields.COLOR_PROPERTY_QUERY);
                    return this;
                }

                public OrderStatusRequest SelectDisplayOrder()
                {
                    _query.Project(global::Generated.Models.OrderStatus.__TeaqlFields.DISPLAY_ORDER_PROPERTY_QUERY);
                    return this;
                }

                public OrderStatusRequest SelectProgress()
                {
                    _query.Project(global::Generated.Models.OrderStatus.__TeaqlFields.PROGRESS_PROPERTY_QUERY);
                    return this;
                }

                public OrderStatusRequest SelectVersion()
                {
                    _query.Project(global::Generated.Models.OrderStatus.__TeaqlFields.VERSION_PROPERTY_QUERY);
                    return this;
                }

                public OrderStatusRequest SelectRetailGroup()
                {
                    return SelectRetailGroupWith(new RetailGroupRequest());
                }

                public OrderStatusRequest SelectRetailGroupWith(RetailGroupRequest related)
                {
                    _query.Project(global::Generated.Models.OrderStatus.__TeaqlFields.RETAIL_GROUP_PROPERTY_QUERY);
                    _query.ForwardRelationQuery(global::Generated.Models.OrderStatus.__TeaqlFields.RETAIL_GROUP_PROPERTY_MEMBER, "RetailGroup", global::Generated.Models.OrderStatus.__TeaqlFields.RETAIL_GROUP_PROPERTY_QUERY, related.GetQuery());
                    _query.RelationLoads[^1] = _query.RelationLoads[^1] with {
                        Operation = new QueryOperation("relation", "SelectRetailGroupWith", Relation: global::Generated.Models.OrderStatus.__TeaqlFields.RETAIL_GROUP_PROPERTY_MEMBER)
                    };
                    return this;
                }
                public OrderStatusRequest WithRetailGroupMatching(RetailGroupRequest related)
                {
                    _query.AndFilter(Expr.InSubquery(global::Generated.Models.OrderStatus.__TeaqlFields.RETAIL_GROUP_PROPERTY_QUERY, GeneratedRuntimeModule.Module.Metadata.GetEntity("RetailGroup")!, related.GetQuery(), "id"));
                    return this;
                }

                public OrderStatusRequest WithoutRetailGroupMatching(RetailGroupRequest related)
                {
                    _query.AndFilter(Expr.NotInSubquery(global::Generated.Models.OrderStatus.__TeaqlFields.RETAIL_GROUP_PROPERTY_QUERY, GeneratedRuntimeModule.Module.Metadata.GetEntity("RetailGroup")!, related.GetQuery(), "id"));
                    return this;
                }

                public OrderStatusRequest FilterByRetailGroup(object val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.OrderStatus.__TeaqlFields.RETAIL_GROUP_PROPERTY_QUERY, val));
                    return this;
                }

                public OrderStatusRequest FilterByRetailGroupIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.OrderStatus.__TeaqlFields.RETAIL_GROUP_PROPERTY_QUERY, vals));
                    return this;
                }

                public OrderStatusRequest WithRetailGroupIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.OrderStatus.__TeaqlFields.RETAIL_GROUP_PROPERTY_QUERY));
                    return this;
                }

                public OrderStatusRequest WithRetailGroupIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.OrderStatus.__TeaqlFields.RETAIL_GROUP_PROPERTY_QUERY));
                    return this;
                }

                public OrderStatusRequest WithIdIs(object val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.OrderStatus.__TeaqlFields.ID_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public OrderStatusRequest WithIdIsNot(object val)
                {
                    _query.AndFilter(Expr.Ne(global::Generated.Models.OrderStatus.__TeaqlFields.ID_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public OrderStatusRequest WithIdIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.OrderStatus.__TeaqlFields.ID_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public OrderStatusRequest WithIdNotIn(params object[] vals)
                {
                    _query.AndFilter(Expr.NotIn(global::Generated.Models.OrderStatus.__TeaqlFields.ID_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public OrderStatusRequest WithIdGreaterThan(object val)
                {
                    _query.AndFilter(Expr.Gt(global::Generated.Models.OrderStatus.__TeaqlFields.ID_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public OrderStatusRequest WithIdGreaterThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Gte(global::Generated.Models.OrderStatus.__TeaqlFields.ID_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public OrderStatusRequest WithIdLessThan(object val)
                {
                    _query.AndFilter(Expr.Lt(global::Generated.Models.OrderStatus.__TeaqlFields.ID_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public OrderStatusRequest WithIdLessThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Lte(global::Generated.Models.OrderStatus.__TeaqlFields.ID_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public OrderStatusRequest WithIdBetween(object lower, object upper)
                {
                    _query.AndFilter(Expr.Between(global::Generated.Models.OrderStatus.__TeaqlFields.ID_PROPERTY_QUERY, TeaqlQueryValue(lower), TeaqlQueryValue(upper)));
                    return this;
                }

                public OrderStatusRequest WithIdIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.OrderStatus.__TeaqlFields.ID_PROPERTY_QUERY));
                    return this;
                }

                public OrderStatusRequest WithIdIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.OrderStatus.__TeaqlFields.ID_PROPERTY_QUERY));
                    return this;
                }

                public OrderStatusRequest WithNameContaining(string val)
                {
                    _query.AndFilter(Expr.Contain(global::Generated.Models.OrderStatus.__TeaqlFields.NAME_PROPERTY_QUERY, val));
                    return this;
                }

                public OrderStatusRequest WithNameIs(string val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.OrderStatus.__TeaqlFields.NAME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }
                public OrderStatusRequest WithNameIsNot(object val)
                {
                    _query.AndFilter(Expr.Ne(global::Generated.Models.OrderStatus.__TeaqlFields.NAME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public OrderStatusRequest WithNameIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.OrderStatus.__TeaqlFields.NAME_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public OrderStatusRequest WithNameNotIn(params object[] vals)
                {
                    _query.AndFilter(Expr.NotIn(global::Generated.Models.OrderStatus.__TeaqlFields.NAME_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public OrderStatusRequest WithNameGreaterThan(object val)
                {
                    _query.AndFilter(Expr.Gt(global::Generated.Models.OrderStatus.__TeaqlFields.NAME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public OrderStatusRequest WithNameGreaterThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Gte(global::Generated.Models.OrderStatus.__TeaqlFields.NAME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public OrderStatusRequest WithNameLessThan(object val)
                {
                    _query.AndFilter(Expr.Lt(global::Generated.Models.OrderStatus.__TeaqlFields.NAME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public OrderStatusRequest WithNameLessThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Lte(global::Generated.Models.OrderStatus.__TeaqlFields.NAME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public OrderStatusRequest WithNameBetween(object lower, object upper)
                {
                    _query.AndFilter(Expr.Between(global::Generated.Models.OrderStatus.__TeaqlFields.NAME_PROPERTY_QUERY, TeaqlQueryValue(lower), TeaqlQueryValue(upper)));
                    return this;
                }

                public OrderStatusRequest WithNameIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.OrderStatus.__TeaqlFields.NAME_PROPERTY_QUERY));
                    return this;
                }

                public OrderStatusRequest WithNameIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.OrderStatus.__TeaqlFields.NAME_PROPERTY_QUERY));
                    return this;
                }
                public OrderStatusRequest WithNameNotContaining(string val)
                {
                    _query.AndFilter(Expr.NotContain(global::Generated.Models.OrderStatus.__TeaqlFields.NAME_PROPERTY_QUERY, val));
                    return this;
                }

                public OrderStatusRequest WithNameStartingWith(string val)
                {
                    _query.AndFilter(Expr.BeginWith(global::Generated.Models.OrderStatus.__TeaqlFields.NAME_PROPERTY_QUERY, val));
                    return this;
                }

                public OrderStatusRequest WithNameNotStartingWith(string val)
                {
                    _query.AndFilter(Expr.NotBeginWith(global::Generated.Models.OrderStatus.__TeaqlFields.NAME_PROPERTY_QUERY, val));
                    return this;
                }

                public OrderStatusRequest WithNameEndingWith(string val)
                {
                    _query.AndFilter(Expr.EndWith(global::Generated.Models.OrderStatus.__TeaqlFields.NAME_PROPERTY_QUERY, val));
                    return this;
                }

                public OrderStatusRequest WithNameNotEndingWith(string val)
                {
                    _query.AndFilter(Expr.NotEndWith(global::Generated.Models.OrderStatus.__TeaqlFields.NAME_PROPERTY_QUERY, val));
                    return this;
                }

                public OrderStatusRequest WithNameSoundingLike(string val)
                {
                    _query.AndFilter(Expr.SoundLike(global::Generated.Models.OrderStatus.__TeaqlFields.NAME_PROPERTY_QUERY, val));
                    return this;
                }

                public OrderStatusRequest WithCodeContaining(string val)
                {
                    _query.AndFilter(Expr.Contain(global::Generated.Models.OrderStatus.__TeaqlFields.CODE_PROPERTY_QUERY, val));
                    return this;
                }

                public OrderStatusRequest WithCodeIs(string val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.OrderStatus.__TeaqlFields.CODE_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }
                public OrderStatusRequest WithCodeIsNot(object val)
                {
                    _query.AndFilter(Expr.Ne(global::Generated.Models.OrderStatus.__TeaqlFields.CODE_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public OrderStatusRequest WithCodeIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.OrderStatus.__TeaqlFields.CODE_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public OrderStatusRequest WithCodeNotIn(params object[] vals)
                {
                    _query.AndFilter(Expr.NotIn(global::Generated.Models.OrderStatus.__TeaqlFields.CODE_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public OrderStatusRequest WithCodeGreaterThan(object val)
                {
                    _query.AndFilter(Expr.Gt(global::Generated.Models.OrderStatus.__TeaqlFields.CODE_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public OrderStatusRequest WithCodeGreaterThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Gte(global::Generated.Models.OrderStatus.__TeaqlFields.CODE_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public OrderStatusRequest WithCodeLessThan(object val)
                {
                    _query.AndFilter(Expr.Lt(global::Generated.Models.OrderStatus.__TeaqlFields.CODE_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public OrderStatusRequest WithCodeLessThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Lte(global::Generated.Models.OrderStatus.__TeaqlFields.CODE_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public OrderStatusRequest WithCodeBetween(object lower, object upper)
                {
                    _query.AndFilter(Expr.Between(global::Generated.Models.OrderStatus.__TeaqlFields.CODE_PROPERTY_QUERY, TeaqlQueryValue(lower), TeaqlQueryValue(upper)));
                    return this;
                }

                public OrderStatusRequest WithCodeIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.OrderStatus.__TeaqlFields.CODE_PROPERTY_QUERY));
                    return this;
                }

                public OrderStatusRequest WithCodeIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.OrderStatus.__TeaqlFields.CODE_PROPERTY_QUERY));
                    return this;
                }
                public OrderStatusRequest WithCodeNotContaining(string val)
                {
                    _query.AndFilter(Expr.NotContain(global::Generated.Models.OrderStatus.__TeaqlFields.CODE_PROPERTY_QUERY, val));
                    return this;
                }

                public OrderStatusRequest WithCodeStartingWith(string val)
                {
                    _query.AndFilter(Expr.BeginWith(global::Generated.Models.OrderStatus.__TeaqlFields.CODE_PROPERTY_QUERY, val));
                    return this;
                }

                public OrderStatusRequest WithCodeNotStartingWith(string val)
                {
                    _query.AndFilter(Expr.NotBeginWith(global::Generated.Models.OrderStatus.__TeaqlFields.CODE_PROPERTY_QUERY, val));
                    return this;
                }

                public OrderStatusRequest WithCodeEndingWith(string val)
                {
                    _query.AndFilter(Expr.EndWith(global::Generated.Models.OrderStatus.__TeaqlFields.CODE_PROPERTY_QUERY, val));
                    return this;
                }

                public OrderStatusRequest WithCodeNotEndingWith(string val)
                {
                    _query.AndFilter(Expr.NotEndWith(global::Generated.Models.OrderStatus.__TeaqlFields.CODE_PROPERTY_QUERY, val));
                    return this;
                }

                public OrderStatusRequest WithCodeSoundingLike(string val)
                {
                    _query.AndFilter(Expr.SoundLike(global::Generated.Models.OrderStatus.__TeaqlFields.CODE_PROPERTY_QUERY, val));
                    return this;
                }

                public OrderStatusRequest WithColorContaining(string val)
                {
                    _query.AndFilter(Expr.Contain(global::Generated.Models.OrderStatus.__TeaqlFields.COLOR_PROPERTY_QUERY, val));
                    return this;
                }

                public OrderStatusRequest WithColorIs(string val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.OrderStatus.__TeaqlFields.COLOR_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }
                public OrderStatusRequest WithColorIsNot(object val)
                {
                    _query.AndFilter(Expr.Ne(global::Generated.Models.OrderStatus.__TeaqlFields.COLOR_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public OrderStatusRequest WithColorIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.OrderStatus.__TeaqlFields.COLOR_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public OrderStatusRequest WithColorNotIn(params object[] vals)
                {
                    _query.AndFilter(Expr.NotIn(global::Generated.Models.OrderStatus.__TeaqlFields.COLOR_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public OrderStatusRequest WithColorGreaterThan(object val)
                {
                    _query.AndFilter(Expr.Gt(global::Generated.Models.OrderStatus.__TeaqlFields.COLOR_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public OrderStatusRequest WithColorGreaterThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Gte(global::Generated.Models.OrderStatus.__TeaqlFields.COLOR_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public OrderStatusRequest WithColorLessThan(object val)
                {
                    _query.AndFilter(Expr.Lt(global::Generated.Models.OrderStatus.__TeaqlFields.COLOR_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public OrderStatusRequest WithColorLessThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Lte(global::Generated.Models.OrderStatus.__TeaqlFields.COLOR_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public OrderStatusRequest WithColorBetween(object lower, object upper)
                {
                    _query.AndFilter(Expr.Between(global::Generated.Models.OrderStatus.__TeaqlFields.COLOR_PROPERTY_QUERY, TeaqlQueryValue(lower), TeaqlQueryValue(upper)));
                    return this;
                }

                public OrderStatusRequest WithColorIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.OrderStatus.__TeaqlFields.COLOR_PROPERTY_QUERY));
                    return this;
                }

                public OrderStatusRequest WithColorIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.OrderStatus.__TeaqlFields.COLOR_PROPERTY_QUERY));
                    return this;
                }
                public OrderStatusRequest WithColorNotContaining(string val)
                {
                    _query.AndFilter(Expr.NotContain(global::Generated.Models.OrderStatus.__TeaqlFields.COLOR_PROPERTY_QUERY, val));
                    return this;
                }

                public OrderStatusRequest WithColorStartingWith(string val)
                {
                    _query.AndFilter(Expr.BeginWith(global::Generated.Models.OrderStatus.__TeaqlFields.COLOR_PROPERTY_QUERY, val));
                    return this;
                }

                public OrderStatusRequest WithColorNotStartingWith(string val)
                {
                    _query.AndFilter(Expr.NotBeginWith(global::Generated.Models.OrderStatus.__TeaqlFields.COLOR_PROPERTY_QUERY, val));
                    return this;
                }

                public OrderStatusRequest WithColorEndingWith(string val)
                {
                    _query.AndFilter(Expr.EndWith(global::Generated.Models.OrderStatus.__TeaqlFields.COLOR_PROPERTY_QUERY, val));
                    return this;
                }

                public OrderStatusRequest WithColorNotEndingWith(string val)
                {
                    _query.AndFilter(Expr.NotEndWith(global::Generated.Models.OrderStatus.__TeaqlFields.COLOR_PROPERTY_QUERY, val));
                    return this;
                }

                public OrderStatusRequest WithColorSoundingLike(string val)
                {
                    _query.AndFilter(Expr.SoundLike(global::Generated.Models.OrderStatus.__TeaqlFields.COLOR_PROPERTY_QUERY, val));
                    return this;
                }

                public OrderStatusRequest WithDisplayOrderIs(object val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.OrderStatus.__TeaqlFields.DISPLAY_ORDER_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public OrderStatusRequest WithDisplayOrderIsNot(object val)
                {
                    _query.AndFilter(Expr.Ne(global::Generated.Models.OrderStatus.__TeaqlFields.DISPLAY_ORDER_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public OrderStatusRequest WithDisplayOrderIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.OrderStatus.__TeaqlFields.DISPLAY_ORDER_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public OrderStatusRequest WithDisplayOrderNotIn(params object[] vals)
                {
                    _query.AndFilter(Expr.NotIn(global::Generated.Models.OrderStatus.__TeaqlFields.DISPLAY_ORDER_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public OrderStatusRequest WithDisplayOrderGreaterThan(object val)
                {
                    _query.AndFilter(Expr.Gt(global::Generated.Models.OrderStatus.__TeaqlFields.DISPLAY_ORDER_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public OrderStatusRequest WithDisplayOrderGreaterThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Gte(global::Generated.Models.OrderStatus.__TeaqlFields.DISPLAY_ORDER_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public OrderStatusRequest WithDisplayOrderLessThan(object val)
                {
                    _query.AndFilter(Expr.Lt(global::Generated.Models.OrderStatus.__TeaqlFields.DISPLAY_ORDER_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public OrderStatusRequest WithDisplayOrderLessThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Lte(global::Generated.Models.OrderStatus.__TeaqlFields.DISPLAY_ORDER_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public OrderStatusRequest WithDisplayOrderBetween(object lower, object upper)
                {
                    _query.AndFilter(Expr.Between(global::Generated.Models.OrderStatus.__TeaqlFields.DISPLAY_ORDER_PROPERTY_QUERY, TeaqlQueryValue(lower), TeaqlQueryValue(upper)));
                    return this;
                }

                public OrderStatusRequest WithDisplayOrderIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.OrderStatus.__TeaqlFields.DISPLAY_ORDER_PROPERTY_QUERY));
                    return this;
                }

                public OrderStatusRequest WithDisplayOrderIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.OrderStatus.__TeaqlFields.DISPLAY_ORDER_PROPERTY_QUERY));
                    return this;
                }

                public OrderStatusRequest WithProgressIs(object val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.OrderStatus.__TeaqlFields.PROGRESS_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public OrderStatusRequest WithProgressIsNot(object val)
                {
                    _query.AndFilter(Expr.Ne(global::Generated.Models.OrderStatus.__TeaqlFields.PROGRESS_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public OrderStatusRequest WithProgressIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.OrderStatus.__TeaqlFields.PROGRESS_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public OrderStatusRequest WithProgressNotIn(params object[] vals)
                {
                    _query.AndFilter(Expr.NotIn(global::Generated.Models.OrderStatus.__TeaqlFields.PROGRESS_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public OrderStatusRequest WithProgressGreaterThan(object val)
                {
                    _query.AndFilter(Expr.Gt(global::Generated.Models.OrderStatus.__TeaqlFields.PROGRESS_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public OrderStatusRequest WithProgressGreaterThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Gte(global::Generated.Models.OrderStatus.__TeaqlFields.PROGRESS_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public OrderStatusRequest WithProgressLessThan(object val)
                {
                    _query.AndFilter(Expr.Lt(global::Generated.Models.OrderStatus.__TeaqlFields.PROGRESS_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public OrderStatusRequest WithProgressLessThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Lte(global::Generated.Models.OrderStatus.__TeaqlFields.PROGRESS_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public OrderStatusRequest WithProgressBetween(object lower, object upper)
                {
                    _query.AndFilter(Expr.Between(global::Generated.Models.OrderStatus.__TeaqlFields.PROGRESS_PROPERTY_QUERY, TeaqlQueryValue(lower), TeaqlQueryValue(upper)));
                    return this;
                }

                public OrderStatusRequest WithProgressIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.OrderStatus.__TeaqlFields.PROGRESS_PROPERTY_QUERY));
                    return this;
                }

                public OrderStatusRequest WithProgressIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.OrderStatus.__TeaqlFields.PROGRESS_PROPERTY_QUERY));
                    return this;
                }

                public OrderStatusRequest WithVersionIs(object val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.OrderStatus.__TeaqlFields.VERSION_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public OrderStatusRequest WithVersionIsNot(object val)
                {
                    _query.AndFilter(Expr.Ne(global::Generated.Models.OrderStatus.__TeaqlFields.VERSION_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public OrderStatusRequest WithVersionIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.OrderStatus.__TeaqlFields.VERSION_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public OrderStatusRequest WithVersionNotIn(params object[] vals)
                {
                    _query.AndFilter(Expr.NotIn(global::Generated.Models.OrderStatus.__TeaqlFields.VERSION_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public OrderStatusRequest WithVersionGreaterThan(object val)
                {
                    _query.AndFilter(Expr.Gt(global::Generated.Models.OrderStatus.__TeaqlFields.VERSION_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public OrderStatusRequest WithVersionGreaterThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Gte(global::Generated.Models.OrderStatus.__TeaqlFields.VERSION_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public OrderStatusRequest WithVersionLessThan(object val)
                {
                    _query.AndFilter(Expr.Lt(global::Generated.Models.OrderStatus.__TeaqlFields.VERSION_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public OrderStatusRequest WithVersionLessThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Lte(global::Generated.Models.OrderStatus.__TeaqlFields.VERSION_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public OrderStatusRequest WithVersionBetween(object lower, object upper)
                {
                    _query.AndFilter(Expr.Between(global::Generated.Models.OrderStatus.__TeaqlFields.VERSION_PROPERTY_QUERY, TeaqlQueryValue(lower), TeaqlQueryValue(upper)));
                    return this;
                }

                public OrderStatusRequest WithVersionIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.OrderStatus.__TeaqlFields.VERSION_PROPERTY_QUERY));
                    return this;
                }

                public OrderStatusRequest WithVersionIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.OrderStatus.__TeaqlFields.VERSION_PROPERTY_QUERY));
                    return this;
                }

                public OrderStatusRequest OrderByIdAscending()
                {
                    _query.OrderBy(global::Generated.Models.OrderStatus.__TeaqlFields.ID_PROPERTY_QUERY, "asc");
                    return this;
                }

                public OrderStatusRequest OrderByIdDescending()
                {
                    _query.OrderBy(global::Generated.Models.OrderStatus.__TeaqlFields.ID_PROPERTY_QUERY, "desc");
                    return this;
                }

                public OrderStatusRequest OrderByNameAscending()
                {
                    _query.OrderBy(global::Generated.Models.OrderStatus.__TeaqlFields.NAME_PROPERTY_QUERY, "asc");
                    return this;
                }

                public OrderStatusRequest OrderByNameDescending()
                {
                    _query.OrderBy(global::Generated.Models.OrderStatus.__TeaqlFields.NAME_PROPERTY_QUERY, "desc");
                    return this;
                }

                public OrderStatusRequest OrderByCodeAscending()
                {
                    _query.OrderBy(global::Generated.Models.OrderStatus.__TeaqlFields.CODE_PROPERTY_QUERY, "asc");
                    return this;
                }

                public OrderStatusRequest OrderByCodeDescending()
                {
                    _query.OrderBy(global::Generated.Models.OrderStatus.__TeaqlFields.CODE_PROPERTY_QUERY, "desc");
                    return this;
                }

                public OrderStatusRequest OrderByColorAscending()
                {
                    _query.OrderBy(global::Generated.Models.OrderStatus.__TeaqlFields.COLOR_PROPERTY_QUERY, "asc");
                    return this;
                }

                public OrderStatusRequest OrderByColorDescending()
                {
                    _query.OrderBy(global::Generated.Models.OrderStatus.__TeaqlFields.COLOR_PROPERTY_QUERY, "desc");
                    return this;
                }

                public OrderStatusRequest OrderByDisplayOrderAscending()
                {
                    _query.OrderBy(global::Generated.Models.OrderStatus.__TeaqlFields.DISPLAY_ORDER_PROPERTY_QUERY, "asc");
                    return this;
                }

                public OrderStatusRequest OrderByDisplayOrderDescending()
                {
                    _query.OrderBy(global::Generated.Models.OrderStatus.__TeaqlFields.DISPLAY_ORDER_PROPERTY_QUERY, "desc");
                    return this;
                }

                public OrderStatusRequest OrderByProgressAscending()
                {
                    _query.OrderBy(global::Generated.Models.OrderStatus.__TeaqlFields.PROGRESS_PROPERTY_QUERY, "asc");
                    return this;
                }

                public OrderStatusRequest OrderByProgressDescending()
                {
                    _query.OrderBy(global::Generated.Models.OrderStatus.__TeaqlFields.PROGRESS_PROPERTY_QUERY, "desc");
                    return this;
                }

                public OrderStatusRequest OrderByVersionAscending()
                {
                    _query.OrderBy(global::Generated.Models.OrderStatus.__TeaqlFields.VERSION_PROPERTY_QUERY, "asc");
                    return this;
                }

                public OrderStatusRequest OrderByVersionDescending()
                {
                    _query.OrderBy(global::Generated.Models.OrderStatus.__TeaqlFields.VERSION_PROPERTY_QUERY, "desc");
                    return this;
                }


        public OrderStatusRequest Count()
        {
            return CountAs("count");
        }

        public OrderStatusRequest CountAs(string retName)
        {
            _countRequested = true;
            _query.Aggregate("Count", "id", retName);
            _query.PageCountOperation = new QueryOperation("count", "CountAs", retName);
            return this;
        }

                public OrderStatusRequest MinDisplayOrder()
                {
                    return MinDisplayOrderAs("minOfDisplayOrder");
                }

                public OrderStatusRequest MinDisplayOrderAs(string retName)
                {
                    _query.Aggregate("min", global::Generated.Models.OrderStatus.__TeaqlFields.DISPLAY_ORDER_PROPERTY_QUERY, retName);
                    return this;
                }
                public OrderStatusRequest MaxDisplayOrder()
                {
                    return MaxDisplayOrderAs("maxOfDisplayOrder");
                }

                public OrderStatusRequest MaxDisplayOrderAs(string retName)
                {
                    _query.Aggregate("max", global::Generated.Models.OrderStatus.__TeaqlFields.DISPLAY_ORDER_PROPERTY_QUERY, retName);
                    return this;
                }
                public OrderStatusRequest SumDisplayOrder()
                {
                    return SumDisplayOrderAs("sumOfDisplayOrder");
                }

                public OrderStatusRequest SumDisplayOrderAs(string retName)
                {
                    _query.Aggregate("sum", global::Generated.Models.OrderStatus.__TeaqlFields.DISPLAY_ORDER_PROPERTY_QUERY, retName);
                    return this;
                }
                public OrderStatusRequest AvgDisplayOrder()
                {
                    return AvgDisplayOrderAs("avgOfDisplayOrder");
                }

                public OrderStatusRequest AvgDisplayOrderAs(string retName)
                {
                    _query.Aggregate("avg", global::Generated.Models.OrderStatus.__TeaqlFields.DISPLAY_ORDER_PROPERTY_QUERY, retName);
                    return this;
                }
                public OrderStatusRequest StandardDeviationDisplayOrder()
                {
                    return StandardDeviationDisplayOrderAs("standardDeviationOfDisplayOrder");
                }

                public OrderStatusRequest StandardDeviationDisplayOrderAs(string retName)
                {
                    _query.Aggregate("stddev", global::Generated.Models.OrderStatus.__TeaqlFields.DISPLAY_ORDER_PROPERTY_QUERY, retName);
                    return this;
                }
                public OrderStatusRequest SquareRootOfPopulationStandardDeviationDisplayOrder()
                {
                    return SquareRootOfPopulationStandardDeviationDisplayOrderAs("squareRootOfPopulationStandardDeviationOfDisplayOrder");
                }

                public OrderStatusRequest SquareRootOfPopulationStandardDeviationDisplayOrderAs(string retName)
                {
                    _query.Aggregate("stddev_pop", global::Generated.Models.OrderStatus.__TeaqlFields.DISPLAY_ORDER_PROPERTY_QUERY, retName);
                    return this;
                }
                public OrderStatusRequest SampleVarianceDisplayOrder()
                {
                    return SampleVarianceDisplayOrderAs("sampleVarianceOfDisplayOrder");
                }

                public OrderStatusRequest SampleVarianceDisplayOrderAs(string retName)
                {
                    _query.Aggregate("var_samp", global::Generated.Models.OrderStatus.__TeaqlFields.DISPLAY_ORDER_PROPERTY_QUERY, retName);
                    return this;
                }
                public OrderStatusRequest SamplePopulationVarianceDisplayOrder()
                {
                    return SamplePopulationVarianceDisplayOrderAs("samplePopulationVarianceOfDisplayOrder");
                }

                public OrderStatusRequest SamplePopulationVarianceDisplayOrderAs(string retName)
                {
                    _query.Aggregate("var_pop", global::Generated.Models.OrderStatus.__TeaqlFields.DISPLAY_ORDER_PROPERTY_QUERY, retName);
                    return this;
                }
                public OrderStatusRequest MinProgress()
                {
                    return MinProgressAs("minOfProgress");
                }

                public OrderStatusRequest MinProgressAs(string retName)
                {
                    _query.Aggregate("min", global::Generated.Models.OrderStatus.__TeaqlFields.PROGRESS_PROPERTY_QUERY, retName);
                    return this;
                }
                public OrderStatusRequest MaxProgress()
                {
                    return MaxProgressAs("maxOfProgress");
                }

                public OrderStatusRequest MaxProgressAs(string retName)
                {
                    _query.Aggregate("max", global::Generated.Models.OrderStatus.__TeaqlFields.PROGRESS_PROPERTY_QUERY, retName);
                    return this;
                }
                public OrderStatusRequest SumProgress()
                {
                    return SumProgressAs("sumOfProgress");
                }

                public OrderStatusRequest SumProgressAs(string retName)
                {
                    _query.Aggregate("sum", global::Generated.Models.OrderStatus.__TeaqlFields.PROGRESS_PROPERTY_QUERY, retName);
                    return this;
                }
                public OrderStatusRequest AvgProgress()
                {
                    return AvgProgressAs("avgOfProgress");
                }

                public OrderStatusRequest AvgProgressAs(string retName)
                {
                    _query.Aggregate("avg", global::Generated.Models.OrderStatus.__TeaqlFields.PROGRESS_PROPERTY_QUERY, retName);
                    return this;
                }
                public OrderStatusRequest StandardDeviationProgress()
                {
                    return StandardDeviationProgressAs("standardDeviationOfProgress");
                }

                public OrderStatusRequest StandardDeviationProgressAs(string retName)
                {
                    _query.Aggregate("stddev", global::Generated.Models.OrderStatus.__TeaqlFields.PROGRESS_PROPERTY_QUERY, retName);
                    return this;
                }
                public OrderStatusRequest SquareRootOfPopulationStandardDeviationProgress()
                {
                    return SquareRootOfPopulationStandardDeviationProgressAs("squareRootOfPopulationStandardDeviationOfProgress");
                }

                public OrderStatusRequest SquareRootOfPopulationStandardDeviationProgressAs(string retName)
                {
                    _query.Aggregate("stddev_pop", global::Generated.Models.OrderStatus.__TeaqlFields.PROGRESS_PROPERTY_QUERY, retName);
                    return this;
                }
                public OrderStatusRequest SampleVarianceProgress()
                {
                    return SampleVarianceProgressAs("sampleVarianceOfProgress");
                }

                public OrderStatusRequest SampleVarianceProgressAs(string retName)
                {
                    _query.Aggregate("var_samp", global::Generated.Models.OrderStatus.__TeaqlFields.PROGRESS_PROPERTY_QUERY, retName);
                    return this;
                }
                public OrderStatusRequest SamplePopulationVarianceProgress()
                {
                    return SamplePopulationVarianceProgressAs("samplePopulationVarianceOfProgress");
                }

                public OrderStatusRequest SamplePopulationVarianceProgressAs(string retName)
                {
                    _query.Aggregate("var_pop", global::Generated.Models.OrderStatus.__TeaqlFields.PROGRESS_PROPERTY_QUERY, retName);
                    return this;
                }
                public OrderStatusRequest GroupByRetailGroup()
                {
                    _query.GroupBy(global::Generated.Models.OrderStatus.__TeaqlFields.RETAIL_GROUP_PROPERTY_QUERY);
                    return this;
                }

                public OrderStatusRequest GroupByRetailGroupAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.OrderStatus.__TeaqlFields.RETAIL_GROUP_PROPERTY_QUERY, retName);
                    return this;
                }
                public OrderStatusRequest GroupById()
                {
                    _query.GroupBy(global::Generated.Models.OrderStatus.__TeaqlFields.ID_PROPERTY_QUERY);
                    return this;
                }

                public OrderStatusRequest GroupByIdAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.OrderStatus.__TeaqlFields.ID_PROPERTY_QUERY, retName);
                    return this;
                }
                public OrderStatusRequest GroupByName()
                {
                    _query.GroupBy(global::Generated.Models.OrderStatus.__TeaqlFields.NAME_PROPERTY_QUERY);
                    return this;
                }

                public OrderStatusRequest GroupByNameAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.OrderStatus.__TeaqlFields.NAME_PROPERTY_QUERY, retName);
                    return this;
                }
                public OrderStatusRequest GroupByCode()
                {
                    _query.GroupBy(global::Generated.Models.OrderStatus.__TeaqlFields.CODE_PROPERTY_QUERY);
                    return this;
                }

                public OrderStatusRequest GroupByCodeAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.OrderStatus.__TeaqlFields.CODE_PROPERTY_QUERY, retName);
                    return this;
                }
                public OrderStatusRequest GroupByColor()
                {
                    _query.GroupBy(global::Generated.Models.OrderStatus.__TeaqlFields.COLOR_PROPERTY_QUERY);
                    return this;
                }

                public OrderStatusRequest GroupByColorAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.OrderStatus.__TeaqlFields.COLOR_PROPERTY_QUERY, retName);
                    return this;
                }
                public OrderStatusRequest GroupByDisplayOrder()
                {
                    _query.GroupBy(global::Generated.Models.OrderStatus.__TeaqlFields.DISPLAY_ORDER_PROPERTY_QUERY);
                    return this;
                }

                public OrderStatusRequest GroupByDisplayOrderAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.OrderStatus.__TeaqlFields.DISPLAY_ORDER_PROPERTY_QUERY, retName);
                    return this;
                }
                public OrderStatusRequest GroupByProgress()
                {
                    _query.GroupBy(global::Generated.Models.OrderStatus.__TeaqlFields.PROGRESS_PROPERTY_QUERY);
                    return this;
                }

                public OrderStatusRequest GroupByProgressAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.OrderStatus.__TeaqlFields.PROGRESS_PROPERTY_QUERY, retName);
                    return this;
                }
                public OrderStatusRequest GroupByVersion()
                {
                    _query.GroupBy(global::Generated.Models.OrderStatus.__TeaqlFields.VERSION_PROPERTY_QUERY);
                    return this;
                }

                public OrderStatusRequest GroupByVersionAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.OrderStatus.__TeaqlFields.VERSION_PROPERTY_QUERY, retName);
                    return this;
                }
                public OrderStatusRequest SelectSalesOrderList()
                {
                    return SelectSalesOrderListWith(new SalesOrderRequest());
                }

                public OrderStatusRequest SelectSalesOrderListWith(SalesOrderRequest child)
                {
                    _query.RelationQuery("SalesOrderList", "SalesOrder", "order_status", true, child.GetQuery());
                    _query.RelationLoads[^1] = _query.RelationLoads[^1] with {
                        Operation = new QueryOperation("relation", "SelectSalesOrderListWith", Relation: "SalesOrderList")
                    };
                    return this;
                }
                public OrderStatusRequest HaveSalesOrders()
                    => WithSalesOrderListMatching(new SalesOrderRequest());

                public OrderStatusRequest HaveNoSalesOrders()
                    => WithoutSalesOrderListMatching(new SalesOrderRequest());

                public OrderStatusRequest WithSalesOrderListMatching(SalesOrderRequest child)
                {
                    _query.AndFilter(Expr.InSubquery("id", GeneratedRuntimeModule.Module.Metadata.GetEntity("SalesOrder")!, child.GetQuery(), "order_status"));
                    return this;
                }

                public OrderStatusRequest WithoutSalesOrderListMatching(SalesOrderRequest child)
                {
                    _query.AndFilter(Expr.NotInSubquery("id", GeneratedRuntimeModule.Module.Metadata.GetEntity("SalesOrder")!, child.GetQuery(), "order_status"));
                    return this;
                }
                public OrderStatusRequest CountSalesOrders()
                    => CountSalesOrdersAs("countSalesOrders");

                public OrderStatusRequest CountSalesOrdersAs(string alias)
                {
                    CountSalesOrdersWith(alias, new SalesOrderRequest());
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("count", "CountSalesOrdersAs", alias, "SalesOrderList")
                    };
                    return this;
                }

                public OrderStatusRequest CountSalesOrdersWith(string alias, SalesOrderRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.CountField("id", alias);
                    _query.RelationAggregate("SalesOrderList", "SalesOrder", "order_status", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("count", "CountSalesOrdersWith", alias, "SalesOrderList")
                    };
                    return this;
                }

                public OrderStatusRequest MinTotalMinorOfSalesOrders()
                    => MinTotalMinorOfSalesOrdersAs("minOfTotalMinorOfSalesOrders", new SalesOrderRequest());

                public OrderStatusRequest MinTotalMinorOfSalesOrdersAs(string alias, SalesOrderRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("min", "total_minor", alias);
                    _query.RelationAggregate("SalesOrderList", "SalesOrder", "order_status", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "MinTotalMinorOfSalesOrdersAs", alias, "SalesOrderList")
                    };
                    return this;
                }
                public OrderStatusRequest MaxTotalMinorOfSalesOrders()
                    => MaxTotalMinorOfSalesOrdersAs("maxOfTotalMinorOfSalesOrders", new SalesOrderRequest());

                public OrderStatusRequest MaxTotalMinorOfSalesOrdersAs(string alias, SalesOrderRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("max", "total_minor", alias);
                    _query.RelationAggregate("SalesOrderList", "SalesOrder", "order_status", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "MaxTotalMinorOfSalesOrdersAs", alias, "SalesOrderList")
                    };
                    return this;
                }
                public OrderStatusRequest SumTotalMinorOfSalesOrders()
                    => SumTotalMinorOfSalesOrdersAs("sumOfTotalMinorOfSalesOrders", new SalesOrderRequest());

                public OrderStatusRequest SumTotalMinorOfSalesOrdersAs(string alias, SalesOrderRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("sum", "total_minor", alias);
                    _query.RelationAggregate("SalesOrderList", "SalesOrder", "order_status", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SumTotalMinorOfSalesOrdersAs", alias, "SalesOrderList")
                    };
                    return this;
                }
                public OrderStatusRequest AvgTotalMinorOfSalesOrders()
                    => AvgTotalMinorOfSalesOrdersAs("avgOfTotalMinorOfSalesOrders", new SalesOrderRequest());

                public OrderStatusRequest AvgTotalMinorOfSalesOrdersAs(string alias, SalesOrderRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("avg", "total_minor", alias);
                    _query.RelationAggregate("SalesOrderList", "SalesOrder", "order_status", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "AvgTotalMinorOfSalesOrdersAs", alias, "SalesOrderList")
                    };
                    return this;
                }
                public OrderStatusRequest StandardDeviationTotalMinorOfSalesOrders()
                    => StandardDeviationTotalMinorOfSalesOrdersAs("standardDeviationOfTotalMinorOfSalesOrders", new SalesOrderRequest());

                public OrderStatusRequest StandardDeviationTotalMinorOfSalesOrdersAs(string alias, SalesOrderRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("stddev", "total_minor", alias);
                    _query.RelationAggregate("SalesOrderList", "SalesOrder", "order_status", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "StandardDeviationTotalMinorOfSalesOrdersAs", alias, "SalesOrderList")
                    };
                    return this;
                }
                public OrderStatusRequest SquareRootOfPopulationStandardDeviationTotalMinorOfSalesOrders()
                    => SquareRootOfPopulationStandardDeviationTotalMinorOfSalesOrdersAs("squareRootOfPopulationStandardDeviationOfTotalMinorOfSalesOrders", new SalesOrderRequest());

                public OrderStatusRequest SquareRootOfPopulationStandardDeviationTotalMinorOfSalesOrdersAs(string alias, SalesOrderRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("stddev_pop", "total_minor", alias);
                    _query.RelationAggregate("SalesOrderList", "SalesOrder", "order_status", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SquareRootOfPopulationStandardDeviationTotalMinorOfSalesOrdersAs", alias, "SalesOrderList")
                    };
                    return this;
                }
                public OrderStatusRequest SampleVarianceTotalMinorOfSalesOrders()
                    => SampleVarianceTotalMinorOfSalesOrdersAs("sampleVarianceOfTotalMinorOfSalesOrders", new SalesOrderRequest());

                public OrderStatusRequest SampleVarianceTotalMinorOfSalesOrdersAs(string alias, SalesOrderRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("var_samp", "total_minor", alias);
                    _query.RelationAggregate("SalesOrderList", "SalesOrder", "order_status", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SampleVarianceTotalMinorOfSalesOrdersAs", alias, "SalesOrderList")
                    };
                    return this;
                }
                public OrderStatusRequest SamplePopulationVarianceTotalMinorOfSalesOrders()
                    => SamplePopulationVarianceTotalMinorOfSalesOrdersAs("samplePopulationVarianceOfTotalMinorOfSalesOrders", new SalesOrderRequest());

                public OrderStatusRequest SamplePopulationVarianceTotalMinorOfSalesOrdersAs(string alias, SalesOrderRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("var_pop", "total_minor", alias);
                    _query.RelationAggregate("SalesOrderList", "SalesOrder", "order_status", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SamplePopulationVarianceTotalMinorOfSalesOrdersAs", alias, "SalesOrderList")
                    };
                    return this;
                }
                public OrderStatusRequest MinCostMinorOfSalesOrders()
                    => MinCostMinorOfSalesOrdersAs("minOfCostMinorOfSalesOrders", new SalesOrderRequest());

                public OrderStatusRequest MinCostMinorOfSalesOrdersAs(string alias, SalesOrderRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("min", "cost_minor", alias);
                    _query.RelationAggregate("SalesOrderList", "SalesOrder", "order_status", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "MinCostMinorOfSalesOrdersAs", alias, "SalesOrderList")
                    };
                    return this;
                }
                public OrderStatusRequest MaxCostMinorOfSalesOrders()
                    => MaxCostMinorOfSalesOrdersAs("maxOfCostMinorOfSalesOrders", new SalesOrderRequest());

                public OrderStatusRequest MaxCostMinorOfSalesOrdersAs(string alias, SalesOrderRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("max", "cost_minor", alias);
                    _query.RelationAggregate("SalesOrderList", "SalesOrder", "order_status", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "MaxCostMinorOfSalesOrdersAs", alias, "SalesOrderList")
                    };
                    return this;
                }
                public OrderStatusRequest SumCostMinorOfSalesOrders()
                    => SumCostMinorOfSalesOrdersAs("sumOfCostMinorOfSalesOrders", new SalesOrderRequest());

                public OrderStatusRequest SumCostMinorOfSalesOrdersAs(string alias, SalesOrderRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("sum", "cost_minor", alias);
                    _query.RelationAggregate("SalesOrderList", "SalesOrder", "order_status", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SumCostMinorOfSalesOrdersAs", alias, "SalesOrderList")
                    };
                    return this;
                }
                public OrderStatusRequest AvgCostMinorOfSalesOrders()
                    => AvgCostMinorOfSalesOrdersAs("avgOfCostMinorOfSalesOrders", new SalesOrderRequest());

                public OrderStatusRequest AvgCostMinorOfSalesOrdersAs(string alias, SalesOrderRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("avg", "cost_minor", alias);
                    _query.RelationAggregate("SalesOrderList", "SalesOrder", "order_status", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "AvgCostMinorOfSalesOrdersAs", alias, "SalesOrderList")
                    };
                    return this;
                }
                public OrderStatusRequest StandardDeviationCostMinorOfSalesOrders()
                    => StandardDeviationCostMinorOfSalesOrdersAs("standardDeviationOfCostMinorOfSalesOrders", new SalesOrderRequest());

                public OrderStatusRequest StandardDeviationCostMinorOfSalesOrdersAs(string alias, SalesOrderRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("stddev", "cost_minor", alias);
                    _query.RelationAggregate("SalesOrderList", "SalesOrder", "order_status", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "StandardDeviationCostMinorOfSalesOrdersAs", alias, "SalesOrderList")
                    };
                    return this;
                }
                public OrderStatusRequest SquareRootOfPopulationStandardDeviationCostMinorOfSalesOrders()
                    => SquareRootOfPopulationStandardDeviationCostMinorOfSalesOrdersAs("squareRootOfPopulationStandardDeviationOfCostMinorOfSalesOrders", new SalesOrderRequest());

                public OrderStatusRequest SquareRootOfPopulationStandardDeviationCostMinorOfSalesOrdersAs(string alias, SalesOrderRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("stddev_pop", "cost_minor", alias);
                    _query.RelationAggregate("SalesOrderList", "SalesOrder", "order_status", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SquareRootOfPopulationStandardDeviationCostMinorOfSalesOrdersAs", alias, "SalesOrderList")
                    };
                    return this;
                }
                public OrderStatusRequest SampleVarianceCostMinorOfSalesOrders()
                    => SampleVarianceCostMinorOfSalesOrdersAs("sampleVarianceOfCostMinorOfSalesOrders", new SalesOrderRequest());

                public OrderStatusRequest SampleVarianceCostMinorOfSalesOrdersAs(string alias, SalesOrderRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("var_samp", "cost_minor", alias);
                    _query.RelationAggregate("SalesOrderList", "SalesOrder", "order_status", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SampleVarianceCostMinorOfSalesOrdersAs", alias, "SalesOrderList")
                    };
                    return this;
                }
                public OrderStatusRequest SamplePopulationVarianceCostMinorOfSalesOrders()
                    => SamplePopulationVarianceCostMinorOfSalesOrdersAs("samplePopulationVarianceOfCostMinorOfSalesOrders", new SalesOrderRequest());

                public OrderStatusRequest SamplePopulationVarianceCostMinorOfSalesOrdersAs(string alias, SalesOrderRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("var_pop", "cost_minor", alias);
                    _query.RelationAggregate("SalesOrderList", "SalesOrder", "order_status", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SamplePopulationVarianceCostMinorOfSalesOrdersAs", alias, "SalesOrderList")
                    };
                    return this;
                }
                public OrderStatusRequest StatsFromSalesOrders(SalesOrderRequest child)
                    => StatsFromSalesOrdersAs("refinements", child);

                public OrderStatusRequest StatsFromSalesOrdersAs(string alias, SalesOrderRequest child, bool singleResult = false)
                {
                    _query.StatsFrom("SalesOrderList", alias, child.GetQuery(), singleResult,
                        new QueryOperation("aggregate", "StatsFromSalesOrdersAs", alias, "SalesOrderList"));
                    return this;
                }
                public OrderStatusRequest FacetByRetailGroupAs(
                    string name, RetailGroupRequest request,
                    bool includeAllFacets = true)
                {
                    _query.Facets.Add(new FacetRequest(
                        name, global::Generated.Models.OrderStatus.__TeaqlFields.RETAIL_GROUP_PROPERTY_MEMBER, request.GetQuery(), includeAllFacets) {
                        Operation = new QueryOperation("facet", "FacetByRetailGroupAs", name, global::Generated.Models.OrderStatus.__TeaqlFields.RETAIL_GROUP_PROPERTY_QUERY)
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

        private async Task<Generated.Models.OrderStatus?> ExecuteForOneInternalAsync(UserContext context)
        {
            var entities = await ExecuteTypedListInternalAsync(context, true);
            return entities.Count == 0 ? null : entities[0];
        }

        private Task<SmartList<Generated.Models.OrderStatus>> ExecuteForListWithMetadataInternalAsync(UserContext context)
            => ExecuteTypedListInternalAsync(context, false);

        private async Task<SmartList<Generated.Models.OrderStatus>> ExecuteTypedListInternalAsync(UserContext context, bool limitOne)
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
            var entities = new SmartList<Generated.Models.OrderStatus>() {
                TotalCount = result.TotalCount, Aggregations = result.Aggregations,
                Summary = result.Summary, Facets = result.Facets
            };
            foreach (var row in result)
                entities.Add(Generated.Models.OrderStatus.FromRecord(row, new EntityRoot()));
            global::TeaQL.Runtime.EntityQueryProperties.CaptureList(entities, request.Query);
            return entities;
        }

        private IAsyncEnumerable<Generated.Models.OrderStatus> ExecuteForStreamInternalAsync(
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
                    Generated.Models.OrderStatus.FromRecord(row, new EntityRoot()), request.Query),
                chunkSize, cancellationToken);
        }

        private void EnsureIntent()
        {
            _ = new QueryIntent(_comment, _purpose);
        }

    }

    public sealed class ExecutableOrderStatusRequest
    {
        private readonly Func<UserContext, Task<QueryResult>> _executeForRows;
        private readonly Func<UserContext, Task<Generated.Models.OrderStatus?>> _executeForOne;
        private readonly Func<UserContext, Task<SmartList<Generated.Models.OrderStatus>>> _executeForList;
        private readonly Func<UserContext, int, CancellationToken, IAsyncEnumerable<Generated.Models.OrderStatus>> _executeForStream;
        private readonly Action<string> _comment;
        private readonly Action _ensureIntent;

        internal ExecutableOrderStatusRequest(
            Func<UserContext, Task<QueryResult>> executeForRows,
            Func<UserContext, Task<Generated.Models.OrderStatus?>> executeForOne,
            Func<UserContext, Task<SmartList<Generated.Models.OrderStatus>>> executeForList,
            Func<UserContext, int, CancellationToken, IAsyncEnumerable<Generated.Models.OrderStatus>> executeForStream,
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

        public ExecutableOrderStatusRequest Comment(string c)
        {
            _comment(c);
            return this;
        }

        public async Task<Generated.Models.OrderStatus> NewEntityAsync(UserContext context)
        {
            _ensureIntent();
            ArgumentNullException.ThrowIfNull(context);
            var identity = checked((long)await context.NextIdAsync("OrderStatus").ConfigureAwait(false));
            return context.InitializeEntity("OrderStatus", Generated.Models.OrderStatus.TeaqlNewWithReservedId(identity),
                entity => entity.TeaqlValidateReservedIdentity(identity));
        }
        public Task<QueryResult> ExecuteForRowsAsync(UserContext context)
            => _executeForRows(context);

        public Task<SmartList<Generated.Models.OrderStatus>> ExecuteForListAsync(UserContext context)
            => _executeForList(context);

        public IAsyncEnumerable<Generated.Models.OrderStatus> ExecuteForStreamAsync(
            UserContext context,
            int chunkSize = 1000,
            CancellationToken cancellationToken = default)
            => _executeForStream(context, chunkSize, cancellationToken);

        public Task<Generated.Models.OrderStatus?> ExecuteForOneAsync(
            UserContext context)
            => _executeForOne(context);
    }

}