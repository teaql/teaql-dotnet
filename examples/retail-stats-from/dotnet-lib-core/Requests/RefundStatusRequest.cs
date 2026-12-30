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
    public class RefundStatusRequest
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

        public RefundStatusRequest()
        {
            _query = new SelectQuery("RefundStatus");
            _query.Project("id");
            _query.Project("version");
            _query.AndFilter(new FilterExpression { Operator = "gt", Field = "version", Expected = 0L });
        }

        public SelectQuery GetQuery() => _query;

        public RefundStatusRequest FilterByJson(string source, Action<DynamicSearchWarning>? warn = null)
        {
            var result = DynamicSearch.MergeGeneratedScalar(_query, source, GeneratedSearchModels.Models, warn);
            _query = result.Query;
            _dynamicSearchWarnings.AddRange(result.Warnings);
            return this;
        }

        public IReadOnlyList<DynamicSearchWarning> DynamicSearchWarnings => _dynamicSearchWarnings.ToArray();

        public RefundStatusRequest WithDeletedRows()
        {
            _query.Filters.RemoveAll(filter => filter.Field == "version" && filter.Operator == "gt");
            return this;
        }

        public RefundStatusRequest DeletedRowsOnly()
        {
            WithDeletedRows();
            _query.AndFilter(new FilterExpression { Operator = "lt", Field = "version", Expected = 0L });
            return this;
        }

        public RefundStatusRequest Comment(string c)
        {
            _query.Comment(c);
            _comment = c;
            return this;
        }

        public ExecutableRefundStatusRequest Purpose(string p)
        {
            p = QueryIntent.RequirePurpose(p);
            _query.Purpose(p);
            _purpose = p;
            return new ExecutableRefundStatusRequest(
                ExecuteForListInternalAsync,
                ExecuteForOneInternalAsync,
                ExecuteForListWithMetadataInternalAsync,
                ExecuteForStreamInternalAsync,
                c => Comment(c),
                EnsureIntent);
        }

        public RefundStatusRequest OptimizeForContinuousPageFetch()
        {
            _query.OptimizeForContinuousPageFetch();
            return this;
        }

        public RefundStatusRequest OptimizeForContinuousPageFetchWith(string namespaceName, int ttlSeconds)
        {
            _query.OptimizeForContinuousPageFetchWith(namespaceName, ttlSeconds);
            return this;
        }

        public RefundStatusRequest OptimizePaginationWithIdSet()
        {
            _query.OptimizePaginationWithIdSet();
            return this;
        }

        public RefundStatusRequest OptimizePaginationWithIdSet(string namespaceName, int ttlSeconds, int maxIds)
        {
            _query.OptimizePaginationWithIdSet(namespaceName, ttlSeconds, maxIds);
            return this;
        }

        public RefundStatusRequest TopNProbeParentThreshold(int threshold)
        {
            _query.TopNProbeParentThreshold(threshold);
            return this;
        }

        public RefundStatusRequest Limit(int n)
        {
            _query.Limit(n);
            return this;
        }

        public RefundStatusRequest Offset(int n)
        {
            _query.Offset(n);
            return this;
        }

        public RefundStatusRequest SelectSelfFields()
        {
            _query.Project(global::Generated.Models.RefundStatus.__TeaqlFields.RETAIL_GROUP_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.RefundStatus.__TeaqlFields.ID_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.RefundStatus.__TeaqlFields.NAME_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.RefundStatus.__TeaqlFields.CODE_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.RefundStatus.__TeaqlFields.COLOR_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.RefundStatus.__TeaqlFields.DISPLAY_ORDER_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.RefundStatus.__TeaqlFields.PROGRESS_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.RefundStatus.__TeaqlFields.VERSION_PROPERTY_QUERY);
            return this;
        }

                public RefundStatusRequest SelectId()
                {
                    _query.Project(global::Generated.Models.RefundStatus.__TeaqlFields.ID_PROPERTY_QUERY);
                    return this;
                }

                public RefundStatusRequest SelectName()
                {
                    _query.Project(global::Generated.Models.RefundStatus.__TeaqlFields.NAME_PROPERTY_QUERY);
                    return this;
                }

                public RefundStatusRequest SelectCode()
                {
                    _query.Project(global::Generated.Models.RefundStatus.__TeaqlFields.CODE_PROPERTY_QUERY);
                    return this;
                }

                public RefundStatusRequest SelectColor()
                {
                    _query.Project(global::Generated.Models.RefundStatus.__TeaqlFields.COLOR_PROPERTY_QUERY);
                    return this;
                }

                public RefundStatusRequest SelectDisplayOrder()
                {
                    _query.Project(global::Generated.Models.RefundStatus.__TeaqlFields.DISPLAY_ORDER_PROPERTY_QUERY);
                    return this;
                }

                public RefundStatusRequest SelectProgress()
                {
                    _query.Project(global::Generated.Models.RefundStatus.__TeaqlFields.PROGRESS_PROPERTY_QUERY);
                    return this;
                }

                public RefundStatusRequest SelectVersion()
                {
                    _query.Project(global::Generated.Models.RefundStatus.__TeaqlFields.VERSION_PROPERTY_QUERY);
                    return this;
                }

                public RefundStatusRequest SelectRetailGroup()
                {
                    return SelectRetailGroupWith(new RetailGroupRequest());
                }

                public RefundStatusRequest SelectRetailGroupWith(RetailGroupRequest related)
                {
                    _query.Project(global::Generated.Models.RefundStatus.__TeaqlFields.RETAIL_GROUP_PROPERTY_QUERY);
                    _query.ForwardRelationQuery(global::Generated.Models.RefundStatus.__TeaqlFields.RETAIL_GROUP_PROPERTY_MEMBER, "RetailGroup", global::Generated.Models.RefundStatus.__TeaqlFields.RETAIL_GROUP_PROPERTY_QUERY, related.GetQuery());
                    _query.RelationLoads[^1] = _query.RelationLoads[^1] with {
                        Operation = new QueryOperation("relation", "SelectRetailGroupWith", Relation: global::Generated.Models.RefundStatus.__TeaqlFields.RETAIL_GROUP_PROPERTY_MEMBER)
                    };
                    return this;
                }
                public RefundStatusRequest WithRetailGroupMatching(RetailGroupRequest related)
                {
                    _query.AndFilter(Expr.InSubquery(global::Generated.Models.RefundStatus.__TeaqlFields.RETAIL_GROUP_PROPERTY_QUERY, GeneratedRuntimeModule.Module.Metadata.GetEntity("RetailGroup")!, related.GetQuery(), "id"));
                    return this;
                }

                public RefundStatusRequest WithoutRetailGroupMatching(RetailGroupRequest related)
                {
                    _query.AndFilter(Expr.NotInSubquery(global::Generated.Models.RefundStatus.__TeaqlFields.RETAIL_GROUP_PROPERTY_QUERY, GeneratedRuntimeModule.Module.Metadata.GetEntity("RetailGroup")!, related.GetQuery(), "id"));
                    return this;
                }

                public RefundStatusRequest FilterByRetailGroup(object val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.RefundStatus.__TeaqlFields.RETAIL_GROUP_PROPERTY_QUERY, val));
                    return this;
                }

                public RefundStatusRequest FilterByRetailGroupIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.RefundStatus.__TeaqlFields.RETAIL_GROUP_PROPERTY_QUERY, vals));
                    return this;
                }

                public RefundStatusRequest WithRetailGroupIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.RefundStatus.__TeaqlFields.RETAIL_GROUP_PROPERTY_QUERY));
                    return this;
                }

                public RefundStatusRequest WithRetailGroupIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.RefundStatus.__TeaqlFields.RETAIL_GROUP_PROPERTY_QUERY));
                    return this;
                }

                public RefundStatusRequest WithIdIs(object val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.RefundStatus.__TeaqlFields.ID_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RefundStatusRequest WithIdIsNot(object val)
                {
                    _query.AndFilter(Expr.Ne(global::Generated.Models.RefundStatus.__TeaqlFields.ID_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RefundStatusRequest WithIdIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.RefundStatus.__TeaqlFields.ID_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public RefundStatusRequest WithIdNotIn(params object[] vals)
                {
                    _query.AndFilter(Expr.NotIn(global::Generated.Models.RefundStatus.__TeaqlFields.ID_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public RefundStatusRequest WithIdGreaterThan(object val)
                {
                    _query.AndFilter(Expr.Gt(global::Generated.Models.RefundStatus.__TeaqlFields.ID_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RefundStatusRequest WithIdGreaterThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Gte(global::Generated.Models.RefundStatus.__TeaqlFields.ID_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RefundStatusRequest WithIdLessThan(object val)
                {
                    _query.AndFilter(Expr.Lt(global::Generated.Models.RefundStatus.__TeaqlFields.ID_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RefundStatusRequest WithIdLessThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Lte(global::Generated.Models.RefundStatus.__TeaqlFields.ID_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RefundStatusRequest WithIdBetween(object lower, object upper)
                {
                    _query.AndFilter(Expr.Between(global::Generated.Models.RefundStatus.__TeaqlFields.ID_PROPERTY_QUERY, TeaqlQueryValue(lower), TeaqlQueryValue(upper)));
                    return this;
                }

                public RefundStatusRequest WithIdIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.RefundStatus.__TeaqlFields.ID_PROPERTY_QUERY));
                    return this;
                }

                public RefundStatusRequest WithIdIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.RefundStatus.__TeaqlFields.ID_PROPERTY_QUERY));
                    return this;
                }

                public RefundStatusRequest WithNameContaining(string val)
                {
                    _query.AndFilter(Expr.Contain(global::Generated.Models.RefundStatus.__TeaqlFields.NAME_PROPERTY_QUERY, val));
                    return this;
                }

                public RefundStatusRequest WithNameIs(string val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.RefundStatus.__TeaqlFields.NAME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }
                public RefundStatusRequest WithNameIsNot(object val)
                {
                    _query.AndFilter(Expr.Ne(global::Generated.Models.RefundStatus.__TeaqlFields.NAME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RefundStatusRequest WithNameIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.RefundStatus.__TeaqlFields.NAME_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public RefundStatusRequest WithNameNotIn(params object[] vals)
                {
                    _query.AndFilter(Expr.NotIn(global::Generated.Models.RefundStatus.__TeaqlFields.NAME_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public RefundStatusRequest WithNameGreaterThan(object val)
                {
                    _query.AndFilter(Expr.Gt(global::Generated.Models.RefundStatus.__TeaqlFields.NAME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RefundStatusRequest WithNameGreaterThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Gte(global::Generated.Models.RefundStatus.__TeaqlFields.NAME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RefundStatusRequest WithNameLessThan(object val)
                {
                    _query.AndFilter(Expr.Lt(global::Generated.Models.RefundStatus.__TeaqlFields.NAME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RefundStatusRequest WithNameLessThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Lte(global::Generated.Models.RefundStatus.__TeaqlFields.NAME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RefundStatusRequest WithNameBetween(object lower, object upper)
                {
                    _query.AndFilter(Expr.Between(global::Generated.Models.RefundStatus.__TeaqlFields.NAME_PROPERTY_QUERY, TeaqlQueryValue(lower), TeaqlQueryValue(upper)));
                    return this;
                }

                public RefundStatusRequest WithNameIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.RefundStatus.__TeaqlFields.NAME_PROPERTY_QUERY));
                    return this;
                }

                public RefundStatusRequest WithNameIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.RefundStatus.__TeaqlFields.NAME_PROPERTY_QUERY));
                    return this;
                }
                public RefundStatusRequest WithNameNotContaining(string val)
                {
                    _query.AndFilter(Expr.NotContain(global::Generated.Models.RefundStatus.__TeaqlFields.NAME_PROPERTY_QUERY, val));
                    return this;
                }

                public RefundStatusRequest WithNameStartingWith(string val)
                {
                    _query.AndFilter(Expr.BeginWith(global::Generated.Models.RefundStatus.__TeaqlFields.NAME_PROPERTY_QUERY, val));
                    return this;
                }

                public RefundStatusRequest WithNameNotStartingWith(string val)
                {
                    _query.AndFilter(Expr.NotBeginWith(global::Generated.Models.RefundStatus.__TeaqlFields.NAME_PROPERTY_QUERY, val));
                    return this;
                }

                public RefundStatusRequest WithNameEndingWith(string val)
                {
                    _query.AndFilter(Expr.EndWith(global::Generated.Models.RefundStatus.__TeaqlFields.NAME_PROPERTY_QUERY, val));
                    return this;
                }

                public RefundStatusRequest WithNameNotEndingWith(string val)
                {
                    _query.AndFilter(Expr.NotEndWith(global::Generated.Models.RefundStatus.__TeaqlFields.NAME_PROPERTY_QUERY, val));
                    return this;
                }

                public RefundStatusRequest WithNameSoundingLike(string val)
                {
                    _query.AndFilter(Expr.SoundLike(global::Generated.Models.RefundStatus.__TeaqlFields.NAME_PROPERTY_QUERY, val));
                    return this;
                }

                public RefundStatusRequest WithCodeContaining(string val)
                {
                    _query.AndFilter(Expr.Contain(global::Generated.Models.RefundStatus.__TeaqlFields.CODE_PROPERTY_QUERY, val));
                    return this;
                }

                public RefundStatusRequest WithCodeIs(string val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.RefundStatus.__TeaqlFields.CODE_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }
                public RefundStatusRequest WithCodeIsNot(object val)
                {
                    _query.AndFilter(Expr.Ne(global::Generated.Models.RefundStatus.__TeaqlFields.CODE_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RefundStatusRequest WithCodeIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.RefundStatus.__TeaqlFields.CODE_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public RefundStatusRequest WithCodeNotIn(params object[] vals)
                {
                    _query.AndFilter(Expr.NotIn(global::Generated.Models.RefundStatus.__TeaqlFields.CODE_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public RefundStatusRequest WithCodeGreaterThan(object val)
                {
                    _query.AndFilter(Expr.Gt(global::Generated.Models.RefundStatus.__TeaqlFields.CODE_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RefundStatusRequest WithCodeGreaterThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Gte(global::Generated.Models.RefundStatus.__TeaqlFields.CODE_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RefundStatusRequest WithCodeLessThan(object val)
                {
                    _query.AndFilter(Expr.Lt(global::Generated.Models.RefundStatus.__TeaqlFields.CODE_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RefundStatusRequest WithCodeLessThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Lte(global::Generated.Models.RefundStatus.__TeaqlFields.CODE_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RefundStatusRequest WithCodeBetween(object lower, object upper)
                {
                    _query.AndFilter(Expr.Between(global::Generated.Models.RefundStatus.__TeaqlFields.CODE_PROPERTY_QUERY, TeaqlQueryValue(lower), TeaqlQueryValue(upper)));
                    return this;
                }

                public RefundStatusRequest WithCodeIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.RefundStatus.__TeaqlFields.CODE_PROPERTY_QUERY));
                    return this;
                }

                public RefundStatusRequest WithCodeIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.RefundStatus.__TeaqlFields.CODE_PROPERTY_QUERY));
                    return this;
                }
                public RefundStatusRequest WithCodeNotContaining(string val)
                {
                    _query.AndFilter(Expr.NotContain(global::Generated.Models.RefundStatus.__TeaqlFields.CODE_PROPERTY_QUERY, val));
                    return this;
                }

                public RefundStatusRequest WithCodeStartingWith(string val)
                {
                    _query.AndFilter(Expr.BeginWith(global::Generated.Models.RefundStatus.__TeaqlFields.CODE_PROPERTY_QUERY, val));
                    return this;
                }

                public RefundStatusRequest WithCodeNotStartingWith(string val)
                {
                    _query.AndFilter(Expr.NotBeginWith(global::Generated.Models.RefundStatus.__TeaqlFields.CODE_PROPERTY_QUERY, val));
                    return this;
                }

                public RefundStatusRequest WithCodeEndingWith(string val)
                {
                    _query.AndFilter(Expr.EndWith(global::Generated.Models.RefundStatus.__TeaqlFields.CODE_PROPERTY_QUERY, val));
                    return this;
                }

                public RefundStatusRequest WithCodeNotEndingWith(string val)
                {
                    _query.AndFilter(Expr.NotEndWith(global::Generated.Models.RefundStatus.__TeaqlFields.CODE_PROPERTY_QUERY, val));
                    return this;
                }

                public RefundStatusRequest WithCodeSoundingLike(string val)
                {
                    _query.AndFilter(Expr.SoundLike(global::Generated.Models.RefundStatus.__TeaqlFields.CODE_PROPERTY_QUERY, val));
                    return this;
                }

                public RefundStatusRequest WithColorContaining(string val)
                {
                    _query.AndFilter(Expr.Contain(global::Generated.Models.RefundStatus.__TeaqlFields.COLOR_PROPERTY_QUERY, val));
                    return this;
                }

                public RefundStatusRequest WithColorIs(string val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.RefundStatus.__TeaqlFields.COLOR_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }
                public RefundStatusRequest WithColorIsNot(object val)
                {
                    _query.AndFilter(Expr.Ne(global::Generated.Models.RefundStatus.__TeaqlFields.COLOR_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RefundStatusRequest WithColorIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.RefundStatus.__TeaqlFields.COLOR_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public RefundStatusRequest WithColorNotIn(params object[] vals)
                {
                    _query.AndFilter(Expr.NotIn(global::Generated.Models.RefundStatus.__TeaqlFields.COLOR_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public RefundStatusRequest WithColorGreaterThan(object val)
                {
                    _query.AndFilter(Expr.Gt(global::Generated.Models.RefundStatus.__TeaqlFields.COLOR_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RefundStatusRequest WithColorGreaterThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Gte(global::Generated.Models.RefundStatus.__TeaqlFields.COLOR_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RefundStatusRequest WithColorLessThan(object val)
                {
                    _query.AndFilter(Expr.Lt(global::Generated.Models.RefundStatus.__TeaqlFields.COLOR_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RefundStatusRequest WithColorLessThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Lte(global::Generated.Models.RefundStatus.__TeaqlFields.COLOR_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RefundStatusRequest WithColorBetween(object lower, object upper)
                {
                    _query.AndFilter(Expr.Between(global::Generated.Models.RefundStatus.__TeaqlFields.COLOR_PROPERTY_QUERY, TeaqlQueryValue(lower), TeaqlQueryValue(upper)));
                    return this;
                }

                public RefundStatusRequest WithColorIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.RefundStatus.__TeaqlFields.COLOR_PROPERTY_QUERY));
                    return this;
                }

                public RefundStatusRequest WithColorIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.RefundStatus.__TeaqlFields.COLOR_PROPERTY_QUERY));
                    return this;
                }
                public RefundStatusRequest WithColorNotContaining(string val)
                {
                    _query.AndFilter(Expr.NotContain(global::Generated.Models.RefundStatus.__TeaqlFields.COLOR_PROPERTY_QUERY, val));
                    return this;
                }

                public RefundStatusRequest WithColorStartingWith(string val)
                {
                    _query.AndFilter(Expr.BeginWith(global::Generated.Models.RefundStatus.__TeaqlFields.COLOR_PROPERTY_QUERY, val));
                    return this;
                }

                public RefundStatusRequest WithColorNotStartingWith(string val)
                {
                    _query.AndFilter(Expr.NotBeginWith(global::Generated.Models.RefundStatus.__TeaqlFields.COLOR_PROPERTY_QUERY, val));
                    return this;
                }

                public RefundStatusRequest WithColorEndingWith(string val)
                {
                    _query.AndFilter(Expr.EndWith(global::Generated.Models.RefundStatus.__TeaqlFields.COLOR_PROPERTY_QUERY, val));
                    return this;
                }

                public RefundStatusRequest WithColorNotEndingWith(string val)
                {
                    _query.AndFilter(Expr.NotEndWith(global::Generated.Models.RefundStatus.__TeaqlFields.COLOR_PROPERTY_QUERY, val));
                    return this;
                }

                public RefundStatusRequest WithColorSoundingLike(string val)
                {
                    _query.AndFilter(Expr.SoundLike(global::Generated.Models.RefundStatus.__TeaqlFields.COLOR_PROPERTY_QUERY, val));
                    return this;
                }

                public RefundStatusRequest WithDisplayOrderIs(object val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.RefundStatus.__TeaqlFields.DISPLAY_ORDER_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RefundStatusRequest WithDisplayOrderIsNot(object val)
                {
                    _query.AndFilter(Expr.Ne(global::Generated.Models.RefundStatus.__TeaqlFields.DISPLAY_ORDER_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RefundStatusRequest WithDisplayOrderIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.RefundStatus.__TeaqlFields.DISPLAY_ORDER_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public RefundStatusRequest WithDisplayOrderNotIn(params object[] vals)
                {
                    _query.AndFilter(Expr.NotIn(global::Generated.Models.RefundStatus.__TeaqlFields.DISPLAY_ORDER_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public RefundStatusRequest WithDisplayOrderGreaterThan(object val)
                {
                    _query.AndFilter(Expr.Gt(global::Generated.Models.RefundStatus.__TeaqlFields.DISPLAY_ORDER_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RefundStatusRequest WithDisplayOrderGreaterThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Gte(global::Generated.Models.RefundStatus.__TeaqlFields.DISPLAY_ORDER_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RefundStatusRequest WithDisplayOrderLessThan(object val)
                {
                    _query.AndFilter(Expr.Lt(global::Generated.Models.RefundStatus.__TeaqlFields.DISPLAY_ORDER_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RefundStatusRequest WithDisplayOrderLessThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Lte(global::Generated.Models.RefundStatus.__TeaqlFields.DISPLAY_ORDER_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RefundStatusRequest WithDisplayOrderBetween(object lower, object upper)
                {
                    _query.AndFilter(Expr.Between(global::Generated.Models.RefundStatus.__TeaqlFields.DISPLAY_ORDER_PROPERTY_QUERY, TeaqlQueryValue(lower), TeaqlQueryValue(upper)));
                    return this;
                }

                public RefundStatusRequest WithDisplayOrderIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.RefundStatus.__TeaqlFields.DISPLAY_ORDER_PROPERTY_QUERY));
                    return this;
                }

                public RefundStatusRequest WithDisplayOrderIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.RefundStatus.__TeaqlFields.DISPLAY_ORDER_PROPERTY_QUERY));
                    return this;
                }

                public RefundStatusRequest WithProgressIs(object val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.RefundStatus.__TeaqlFields.PROGRESS_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RefundStatusRequest WithProgressIsNot(object val)
                {
                    _query.AndFilter(Expr.Ne(global::Generated.Models.RefundStatus.__TeaqlFields.PROGRESS_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RefundStatusRequest WithProgressIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.RefundStatus.__TeaqlFields.PROGRESS_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public RefundStatusRequest WithProgressNotIn(params object[] vals)
                {
                    _query.AndFilter(Expr.NotIn(global::Generated.Models.RefundStatus.__TeaqlFields.PROGRESS_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public RefundStatusRequest WithProgressGreaterThan(object val)
                {
                    _query.AndFilter(Expr.Gt(global::Generated.Models.RefundStatus.__TeaqlFields.PROGRESS_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RefundStatusRequest WithProgressGreaterThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Gte(global::Generated.Models.RefundStatus.__TeaqlFields.PROGRESS_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RefundStatusRequest WithProgressLessThan(object val)
                {
                    _query.AndFilter(Expr.Lt(global::Generated.Models.RefundStatus.__TeaqlFields.PROGRESS_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RefundStatusRequest WithProgressLessThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Lte(global::Generated.Models.RefundStatus.__TeaqlFields.PROGRESS_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RefundStatusRequest WithProgressBetween(object lower, object upper)
                {
                    _query.AndFilter(Expr.Between(global::Generated.Models.RefundStatus.__TeaqlFields.PROGRESS_PROPERTY_QUERY, TeaqlQueryValue(lower), TeaqlQueryValue(upper)));
                    return this;
                }

                public RefundStatusRequest WithProgressIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.RefundStatus.__TeaqlFields.PROGRESS_PROPERTY_QUERY));
                    return this;
                }

                public RefundStatusRequest WithProgressIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.RefundStatus.__TeaqlFields.PROGRESS_PROPERTY_QUERY));
                    return this;
                }

                public RefundStatusRequest WithVersionIs(object val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.RefundStatus.__TeaqlFields.VERSION_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RefundStatusRequest WithVersionIsNot(object val)
                {
                    _query.AndFilter(Expr.Ne(global::Generated.Models.RefundStatus.__TeaqlFields.VERSION_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RefundStatusRequest WithVersionIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.RefundStatus.__TeaqlFields.VERSION_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public RefundStatusRequest WithVersionNotIn(params object[] vals)
                {
                    _query.AndFilter(Expr.NotIn(global::Generated.Models.RefundStatus.__TeaqlFields.VERSION_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public RefundStatusRequest WithVersionGreaterThan(object val)
                {
                    _query.AndFilter(Expr.Gt(global::Generated.Models.RefundStatus.__TeaqlFields.VERSION_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RefundStatusRequest WithVersionGreaterThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Gte(global::Generated.Models.RefundStatus.__TeaqlFields.VERSION_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RefundStatusRequest WithVersionLessThan(object val)
                {
                    _query.AndFilter(Expr.Lt(global::Generated.Models.RefundStatus.__TeaqlFields.VERSION_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RefundStatusRequest WithVersionLessThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Lte(global::Generated.Models.RefundStatus.__TeaqlFields.VERSION_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RefundStatusRequest WithVersionBetween(object lower, object upper)
                {
                    _query.AndFilter(Expr.Between(global::Generated.Models.RefundStatus.__TeaqlFields.VERSION_PROPERTY_QUERY, TeaqlQueryValue(lower), TeaqlQueryValue(upper)));
                    return this;
                }

                public RefundStatusRequest WithVersionIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.RefundStatus.__TeaqlFields.VERSION_PROPERTY_QUERY));
                    return this;
                }

                public RefundStatusRequest WithVersionIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.RefundStatus.__TeaqlFields.VERSION_PROPERTY_QUERY));
                    return this;
                }

                public RefundStatusRequest OrderByIdAscending()
                {
                    _query.OrderBy(global::Generated.Models.RefundStatus.__TeaqlFields.ID_PROPERTY_QUERY, "asc");
                    return this;
                }

                public RefundStatusRequest OrderByIdDescending()
                {
                    _query.OrderBy(global::Generated.Models.RefundStatus.__TeaqlFields.ID_PROPERTY_QUERY, "desc");
                    return this;
                }

                public RefundStatusRequest OrderByNameAscending()
                {
                    _query.OrderBy(global::Generated.Models.RefundStatus.__TeaqlFields.NAME_PROPERTY_QUERY, "asc");
                    return this;
                }

                public RefundStatusRequest OrderByNameDescending()
                {
                    _query.OrderBy(global::Generated.Models.RefundStatus.__TeaqlFields.NAME_PROPERTY_QUERY, "desc");
                    return this;
                }

                public RefundStatusRequest OrderByCodeAscending()
                {
                    _query.OrderBy(global::Generated.Models.RefundStatus.__TeaqlFields.CODE_PROPERTY_QUERY, "asc");
                    return this;
                }

                public RefundStatusRequest OrderByCodeDescending()
                {
                    _query.OrderBy(global::Generated.Models.RefundStatus.__TeaqlFields.CODE_PROPERTY_QUERY, "desc");
                    return this;
                }

                public RefundStatusRequest OrderByColorAscending()
                {
                    _query.OrderBy(global::Generated.Models.RefundStatus.__TeaqlFields.COLOR_PROPERTY_QUERY, "asc");
                    return this;
                }

                public RefundStatusRequest OrderByColorDescending()
                {
                    _query.OrderBy(global::Generated.Models.RefundStatus.__TeaqlFields.COLOR_PROPERTY_QUERY, "desc");
                    return this;
                }

                public RefundStatusRequest OrderByDisplayOrderAscending()
                {
                    _query.OrderBy(global::Generated.Models.RefundStatus.__TeaqlFields.DISPLAY_ORDER_PROPERTY_QUERY, "asc");
                    return this;
                }

                public RefundStatusRequest OrderByDisplayOrderDescending()
                {
                    _query.OrderBy(global::Generated.Models.RefundStatus.__TeaqlFields.DISPLAY_ORDER_PROPERTY_QUERY, "desc");
                    return this;
                }

                public RefundStatusRequest OrderByProgressAscending()
                {
                    _query.OrderBy(global::Generated.Models.RefundStatus.__TeaqlFields.PROGRESS_PROPERTY_QUERY, "asc");
                    return this;
                }

                public RefundStatusRequest OrderByProgressDescending()
                {
                    _query.OrderBy(global::Generated.Models.RefundStatus.__TeaqlFields.PROGRESS_PROPERTY_QUERY, "desc");
                    return this;
                }

                public RefundStatusRequest OrderByVersionAscending()
                {
                    _query.OrderBy(global::Generated.Models.RefundStatus.__TeaqlFields.VERSION_PROPERTY_QUERY, "asc");
                    return this;
                }

                public RefundStatusRequest OrderByVersionDescending()
                {
                    _query.OrderBy(global::Generated.Models.RefundStatus.__TeaqlFields.VERSION_PROPERTY_QUERY, "desc");
                    return this;
                }


        public RefundStatusRequest Count()
        {
            return CountAs("count");
        }

        public RefundStatusRequest CountAs(string retName)
        {
            _countRequested = true;
            _query.Aggregate("Count", "id", retName);
            _query.PageCountOperation = new QueryOperation("count", "CountAs", retName);
            return this;
        }

                public RefundStatusRequest MinDisplayOrder()
                {
                    return MinDisplayOrderAs("minOfDisplayOrder");
                }

                public RefundStatusRequest MinDisplayOrderAs(string retName)
                {
                    _query.Aggregate("min", global::Generated.Models.RefundStatus.__TeaqlFields.DISPLAY_ORDER_PROPERTY_QUERY, retName);
                    return this;
                }
                public RefundStatusRequest MaxDisplayOrder()
                {
                    return MaxDisplayOrderAs("maxOfDisplayOrder");
                }

                public RefundStatusRequest MaxDisplayOrderAs(string retName)
                {
                    _query.Aggregate("max", global::Generated.Models.RefundStatus.__TeaqlFields.DISPLAY_ORDER_PROPERTY_QUERY, retName);
                    return this;
                }
                public RefundStatusRequest SumDisplayOrder()
                {
                    return SumDisplayOrderAs("sumOfDisplayOrder");
                }

                public RefundStatusRequest SumDisplayOrderAs(string retName)
                {
                    _query.Aggregate("sum", global::Generated.Models.RefundStatus.__TeaqlFields.DISPLAY_ORDER_PROPERTY_QUERY, retName);
                    return this;
                }
                public RefundStatusRequest AvgDisplayOrder()
                {
                    return AvgDisplayOrderAs("avgOfDisplayOrder");
                }

                public RefundStatusRequest AvgDisplayOrderAs(string retName)
                {
                    _query.Aggregate("avg", global::Generated.Models.RefundStatus.__TeaqlFields.DISPLAY_ORDER_PROPERTY_QUERY, retName);
                    return this;
                }
                public RefundStatusRequest StandardDeviationDisplayOrder()
                {
                    return StandardDeviationDisplayOrderAs("standardDeviationOfDisplayOrder");
                }

                public RefundStatusRequest StandardDeviationDisplayOrderAs(string retName)
                {
                    _query.Aggregate("stddev", global::Generated.Models.RefundStatus.__TeaqlFields.DISPLAY_ORDER_PROPERTY_QUERY, retName);
                    return this;
                }
                public RefundStatusRequest SquareRootOfPopulationStandardDeviationDisplayOrder()
                {
                    return SquareRootOfPopulationStandardDeviationDisplayOrderAs("squareRootOfPopulationStandardDeviationOfDisplayOrder");
                }

                public RefundStatusRequest SquareRootOfPopulationStandardDeviationDisplayOrderAs(string retName)
                {
                    _query.Aggregate("stddev_pop", global::Generated.Models.RefundStatus.__TeaqlFields.DISPLAY_ORDER_PROPERTY_QUERY, retName);
                    return this;
                }
                public RefundStatusRequest SampleVarianceDisplayOrder()
                {
                    return SampleVarianceDisplayOrderAs("sampleVarianceOfDisplayOrder");
                }

                public RefundStatusRequest SampleVarianceDisplayOrderAs(string retName)
                {
                    _query.Aggregate("var_samp", global::Generated.Models.RefundStatus.__TeaqlFields.DISPLAY_ORDER_PROPERTY_QUERY, retName);
                    return this;
                }
                public RefundStatusRequest SamplePopulationVarianceDisplayOrder()
                {
                    return SamplePopulationVarianceDisplayOrderAs("samplePopulationVarianceOfDisplayOrder");
                }

                public RefundStatusRequest SamplePopulationVarianceDisplayOrderAs(string retName)
                {
                    _query.Aggregate("var_pop", global::Generated.Models.RefundStatus.__TeaqlFields.DISPLAY_ORDER_PROPERTY_QUERY, retName);
                    return this;
                }
                public RefundStatusRequest MinProgress()
                {
                    return MinProgressAs("minOfProgress");
                }

                public RefundStatusRequest MinProgressAs(string retName)
                {
                    _query.Aggregate("min", global::Generated.Models.RefundStatus.__TeaqlFields.PROGRESS_PROPERTY_QUERY, retName);
                    return this;
                }
                public RefundStatusRequest MaxProgress()
                {
                    return MaxProgressAs("maxOfProgress");
                }

                public RefundStatusRequest MaxProgressAs(string retName)
                {
                    _query.Aggregate("max", global::Generated.Models.RefundStatus.__TeaqlFields.PROGRESS_PROPERTY_QUERY, retName);
                    return this;
                }
                public RefundStatusRequest SumProgress()
                {
                    return SumProgressAs("sumOfProgress");
                }

                public RefundStatusRequest SumProgressAs(string retName)
                {
                    _query.Aggregate("sum", global::Generated.Models.RefundStatus.__TeaqlFields.PROGRESS_PROPERTY_QUERY, retName);
                    return this;
                }
                public RefundStatusRequest AvgProgress()
                {
                    return AvgProgressAs("avgOfProgress");
                }

                public RefundStatusRequest AvgProgressAs(string retName)
                {
                    _query.Aggregate("avg", global::Generated.Models.RefundStatus.__TeaqlFields.PROGRESS_PROPERTY_QUERY, retName);
                    return this;
                }
                public RefundStatusRequest StandardDeviationProgress()
                {
                    return StandardDeviationProgressAs("standardDeviationOfProgress");
                }

                public RefundStatusRequest StandardDeviationProgressAs(string retName)
                {
                    _query.Aggregate("stddev", global::Generated.Models.RefundStatus.__TeaqlFields.PROGRESS_PROPERTY_QUERY, retName);
                    return this;
                }
                public RefundStatusRequest SquareRootOfPopulationStandardDeviationProgress()
                {
                    return SquareRootOfPopulationStandardDeviationProgressAs("squareRootOfPopulationStandardDeviationOfProgress");
                }

                public RefundStatusRequest SquareRootOfPopulationStandardDeviationProgressAs(string retName)
                {
                    _query.Aggregate("stddev_pop", global::Generated.Models.RefundStatus.__TeaqlFields.PROGRESS_PROPERTY_QUERY, retName);
                    return this;
                }
                public RefundStatusRequest SampleVarianceProgress()
                {
                    return SampleVarianceProgressAs("sampleVarianceOfProgress");
                }

                public RefundStatusRequest SampleVarianceProgressAs(string retName)
                {
                    _query.Aggregate("var_samp", global::Generated.Models.RefundStatus.__TeaqlFields.PROGRESS_PROPERTY_QUERY, retName);
                    return this;
                }
                public RefundStatusRequest SamplePopulationVarianceProgress()
                {
                    return SamplePopulationVarianceProgressAs("samplePopulationVarianceOfProgress");
                }

                public RefundStatusRequest SamplePopulationVarianceProgressAs(string retName)
                {
                    _query.Aggregate("var_pop", global::Generated.Models.RefundStatus.__TeaqlFields.PROGRESS_PROPERTY_QUERY, retName);
                    return this;
                }
                public RefundStatusRequest GroupByRetailGroup()
                {
                    _query.GroupBy(global::Generated.Models.RefundStatus.__TeaqlFields.RETAIL_GROUP_PROPERTY_QUERY);
                    return this;
                }

                public RefundStatusRequest GroupByRetailGroupAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.RefundStatus.__TeaqlFields.RETAIL_GROUP_PROPERTY_QUERY, retName);
                    return this;
                }
                public RefundStatusRequest GroupById()
                {
                    _query.GroupBy(global::Generated.Models.RefundStatus.__TeaqlFields.ID_PROPERTY_QUERY);
                    return this;
                }

                public RefundStatusRequest GroupByIdAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.RefundStatus.__TeaqlFields.ID_PROPERTY_QUERY, retName);
                    return this;
                }
                public RefundStatusRequest GroupByName()
                {
                    _query.GroupBy(global::Generated.Models.RefundStatus.__TeaqlFields.NAME_PROPERTY_QUERY);
                    return this;
                }

                public RefundStatusRequest GroupByNameAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.RefundStatus.__TeaqlFields.NAME_PROPERTY_QUERY, retName);
                    return this;
                }
                public RefundStatusRequest GroupByCode()
                {
                    _query.GroupBy(global::Generated.Models.RefundStatus.__TeaqlFields.CODE_PROPERTY_QUERY);
                    return this;
                }

                public RefundStatusRequest GroupByCodeAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.RefundStatus.__TeaqlFields.CODE_PROPERTY_QUERY, retName);
                    return this;
                }
                public RefundStatusRequest GroupByColor()
                {
                    _query.GroupBy(global::Generated.Models.RefundStatus.__TeaqlFields.COLOR_PROPERTY_QUERY);
                    return this;
                }

                public RefundStatusRequest GroupByColorAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.RefundStatus.__TeaqlFields.COLOR_PROPERTY_QUERY, retName);
                    return this;
                }
                public RefundStatusRequest GroupByDisplayOrder()
                {
                    _query.GroupBy(global::Generated.Models.RefundStatus.__TeaqlFields.DISPLAY_ORDER_PROPERTY_QUERY);
                    return this;
                }

                public RefundStatusRequest GroupByDisplayOrderAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.RefundStatus.__TeaqlFields.DISPLAY_ORDER_PROPERTY_QUERY, retName);
                    return this;
                }
                public RefundStatusRequest GroupByProgress()
                {
                    _query.GroupBy(global::Generated.Models.RefundStatus.__TeaqlFields.PROGRESS_PROPERTY_QUERY);
                    return this;
                }

                public RefundStatusRequest GroupByProgressAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.RefundStatus.__TeaqlFields.PROGRESS_PROPERTY_QUERY, retName);
                    return this;
                }
                public RefundStatusRequest GroupByVersion()
                {
                    _query.GroupBy(global::Generated.Models.RefundStatus.__TeaqlFields.VERSION_PROPERTY_QUERY);
                    return this;
                }

                public RefundStatusRequest GroupByVersionAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.RefundStatus.__TeaqlFields.VERSION_PROPERTY_QUERY, retName);
                    return this;
                }
                public RefundStatusRequest SelectReturnCreditList()
                {
                    return SelectReturnCreditListWith(new ReturnCreditRequest());
                }

                public RefundStatusRequest SelectReturnCreditListWith(ReturnCreditRequest child)
                {
                    _query.RelationQuery("ReturnCreditList", "ReturnCredit", "refund_status", true, child.GetQuery());
                    _query.RelationLoads[^1] = _query.RelationLoads[^1] with {
                        Operation = new QueryOperation("relation", "SelectReturnCreditListWith", Relation: "ReturnCreditList")
                    };
                    return this;
                }
                public RefundStatusRequest HaveReturnCredits()
                    => WithReturnCreditListMatching(new ReturnCreditRequest());

                public RefundStatusRequest HaveNoReturnCredits()
                    => WithoutReturnCreditListMatching(new ReturnCreditRequest());

                public RefundStatusRequest WithReturnCreditListMatching(ReturnCreditRequest child)
                {
                    _query.AndFilter(Expr.InSubquery("id", GeneratedRuntimeModule.Module.Metadata.GetEntity("ReturnCredit")!, child.GetQuery(), "refund_status"));
                    return this;
                }

                public RefundStatusRequest WithoutReturnCreditListMatching(ReturnCreditRequest child)
                {
                    _query.AndFilter(Expr.NotInSubquery("id", GeneratedRuntimeModule.Module.Metadata.GetEntity("ReturnCredit")!, child.GetQuery(), "refund_status"));
                    return this;
                }
                public RefundStatusRequest CountReturnCredits()
                    => CountReturnCreditsAs("countReturnCredits");

                public RefundStatusRequest CountReturnCreditsAs(string alias)
                {
                    CountReturnCreditsWith(alias, new ReturnCreditRequest());
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("count", "CountReturnCreditsAs", alias, "ReturnCreditList")
                    };
                    return this;
                }

                public RefundStatusRequest CountReturnCreditsWith(string alias, ReturnCreditRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.CountField("id", alias);
                    _query.RelationAggregate("ReturnCreditList", "ReturnCredit", "refund_status", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("count", "CountReturnCreditsWith", alias, "ReturnCreditList")
                    };
                    return this;
                }

                public RefundStatusRequest MinReturnedUnitsOfReturnCredits()
                    => MinReturnedUnitsOfReturnCreditsAs("minOfReturnedUnitsOfReturnCredits", new ReturnCreditRequest());

                public RefundStatusRequest MinReturnedUnitsOfReturnCreditsAs(string alias, ReturnCreditRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("min", "returned_units", alias);
                    _query.RelationAggregate("ReturnCreditList", "ReturnCredit", "refund_status", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "MinReturnedUnitsOfReturnCreditsAs", alias, "ReturnCreditList")
                    };
                    return this;
                }
                public RefundStatusRequest MaxReturnedUnitsOfReturnCredits()
                    => MaxReturnedUnitsOfReturnCreditsAs("maxOfReturnedUnitsOfReturnCredits", new ReturnCreditRequest());

                public RefundStatusRequest MaxReturnedUnitsOfReturnCreditsAs(string alias, ReturnCreditRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("max", "returned_units", alias);
                    _query.RelationAggregate("ReturnCreditList", "ReturnCredit", "refund_status", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "MaxReturnedUnitsOfReturnCreditsAs", alias, "ReturnCreditList")
                    };
                    return this;
                }
                public RefundStatusRequest SumReturnedUnitsOfReturnCredits()
                    => SumReturnedUnitsOfReturnCreditsAs("sumOfReturnedUnitsOfReturnCredits", new ReturnCreditRequest());

                public RefundStatusRequest SumReturnedUnitsOfReturnCreditsAs(string alias, ReturnCreditRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("sum", "returned_units", alias);
                    _query.RelationAggregate("ReturnCreditList", "ReturnCredit", "refund_status", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SumReturnedUnitsOfReturnCreditsAs", alias, "ReturnCreditList")
                    };
                    return this;
                }
                public RefundStatusRequest AvgReturnedUnitsOfReturnCredits()
                    => AvgReturnedUnitsOfReturnCreditsAs("avgOfReturnedUnitsOfReturnCredits", new ReturnCreditRequest());

                public RefundStatusRequest AvgReturnedUnitsOfReturnCreditsAs(string alias, ReturnCreditRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("avg", "returned_units", alias);
                    _query.RelationAggregate("ReturnCreditList", "ReturnCredit", "refund_status", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "AvgReturnedUnitsOfReturnCreditsAs", alias, "ReturnCreditList")
                    };
                    return this;
                }
                public RefundStatusRequest StandardDeviationReturnedUnitsOfReturnCredits()
                    => StandardDeviationReturnedUnitsOfReturnCreditsAs("standardDeviationOfReturnedUnitsOfReturnCredits", new ReturnCreditRequest());

                public RefundStatusRequest StandardDeviationReturnedUnitsOfReturnCreditsAs(string alias, ReturnCreditRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("stddev", "returned_units", alias);
                    _query.RelationAggregate("ReturnCreditList", "ReturnCredit", "refund_status", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "StandardDeviationReturnedUnitsOfReturnCreditsAs", alias, "ReturnCreditList")
                    };
                    return this;
                }
                public RefundStatusRequest SquareRootOfPopulationStandardDeviationReturnedUnitsOfReturnCredits()
                    => SquareRootOfPopulationStandardDeviationReturnedUnitsOfReturnCreditsAs("squareRootOfPopulationStandardDeviationOfReturnedUnitsOfReturnCredits", new ReturnCreditRequest());

                public RefundStatusRequest SquareRootOfPopulationStandardDeviationReturnedUnitsOfReturnCreditsAs(string alias, ReturnCreditRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("stddev_pop", "returned_units", alias);
                    _query.RelationAggregate("ReturnCreditList", "ReturnCredit", "refund_status", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SquareRootOfPopulationStandardDeviationReturnedUnitsOfReturnCreditsAs", alias, "ReturnCreditList")
                    };
                    return this;
                }
                public RefundStatusRequest SampleVarianceReturnedUnitsOfReturnCredits()
                    => SampleVarianceReturnedUnitsOfReturnCreditsAs("sampleVarianceOfReturnedUnitsOfReturnCredits", new ReturnCreditRequest());

                public RefundStatusRequest SampleVarianceReturnedUnitsOfReturnCreditsAs(string alias, ReturnCreditRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("var_samp", "returned_units", alias);
                    _query.RelationAggregate("ReturnCreditList", "ReturnCredit", "refund_status", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SampleVarianceReturnedUnitsOfReturnCreditsAs", alias, "ReturnCreditList")
                    };
                    return this;
                }
                public RefundStatusRequest SamplePopulationVarianceReturnedUnitsOfReturnCredits()
                    => SamplePopulationVarianceReturnedUnitsOfReturnCreditsAs("samplePopulationVarianceOfReturnedUnitsOfReturnCredits", new ReturnCreditRequest());

                public RefundStatusRequest SamplePopulationVarianceReturnedUnitsOfReturnCreditsAs(string alias, ReturnCreditRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("var_pop", "returned_units", alias);
                    _query.RelationAggregate("ReturnCreditList", "ReturnCredit", "refund_status", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SamplePopulationVarianceReturnedUnitsOfReturnCreditsAs", alias, "ReturnCreditList")
                    };
                    return this;
                }
                public RefundStatusRequest MinRefundMinorOfReturnCredits()
                    => MinRefundMinorOfReturnCreditsAs("minOfRefundMinorOfReturnCredits", new ReturnCreditRequest());

                public RefundStatusRequest MinRefundMinorOfReturnCreditsAs(string alias, ReturnCreditRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("min", "refund_minor", alias);
                    _query.RelationAggregate("ReturnCreditList", "ReturnCredit", "refund_status", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "MinRefundMinorOfReturnCreditsAs", alias, "ReturnCreditList")
                    };
                    return this;
                }
                public RefundStatusRequest MaxRefundMinorOfReturnCredits()
                    => MaxRefundMinorOfReturnCreditsAs("maxOfRefundMinorOfReturnCredits", new ReturnCreditRequest());

                public RefundStatusRequest MaxRefundMinorOfReturnCreditsAs(string alias, ReturnCreditRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("max", "refund_minor", alias);
                    _query.RelationAggregate("ReturnCreditList", "ReturnCredit", "refund_status", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "MaxRefundMinorOfReturnCreditsAs", alias, "ReturnCreditList")
                    };
                    return this;
                }
                public RefundStatusRequest SumRefundMinorOfReturnCredits()
                    => SumRefundMinorOfReturnCreditsAs("sumOfRefundMinorOfReturnCredits", new ReturnCreditRequest());

                public RefundStatusRequest SumRefundMinorOfReturnCreditsAs(string alias, ReturnCreditRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("sum", "refund_minor", alias);
                    _query.RelationAggregate("ReturnCreditList", "ReturnCredit", "refund_status", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SumRefundMinorOfReturnCreditsAs", alias, "ReturnCreditList")
                    };
                    return this;
                }
                public RefundStatusRequest AvgRefundMinorOfReturnCredits()
                    => AvgRefundMinorOfReturnCreditsAs("avgOfRefundMinorOfReturnCredits", new ReturnCreditRequest());

                public RefundStatusRequest AvgRefundMinorOfReturnCreditsAs(string alias, ReturnCreditRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("avg", "refund_minor", alias);
                    _query.RelationAggregate("ReturnCreditList", "ReturnCredit", "refund_status", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "AvgRefundMinorOfReturnCreditsAs", alias, "ReturnCreditList")
                    };
                    return this;
                }
                public RefundStatusRequest StandardDeviationRefundMinorOfReturnCredits()
                    => StandardDeviationRefundMinorOfReturnCreditsAs("standardDeviationOfRefundMinorOfReturnCredits", new ReturnCreditRequest());

                public RefundStatusRequest StandardDeviationRefundMinorOfReturnCreditsAs(string alias, ReturnCreditRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("stddev", "refund_minor", alias);
                    _query.RelationAggregate("ReturnCreditList", "ReturnCredit", "refund_status", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "StandardDeviationRefundMinorOfReturnCreditsAs", alias, "ReturnCreditList")
                    };
                    return this;
                }
                public RefundStatusRequest SquareRootOfPopulationStandardDeviationRefundMinorOfReturnCredits()
                    => SquareRootOfPopulationStandardDeviationRefundMinorOfReturnCreditsAs("squareRootOfPopulationStandardDeviationOfRefundMinorOfReturnCredits", new ReturnCreditRequest());

                public RefundStatusRequest SquareRootOfPopulationStandardDeviationRefundMinorOfReturnCreditsAs(string alias, ReturnCreditRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("stddev_pop", "refund_minor", alias);
                    _query.RelationAggregate("ReturnCreditList", "ReturnCredit", "refund_status", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SquareRootOfPopulationStandardDeviationRefundMinorOfReturnCreditsAs", alias, "ReturnCreditList")
                    };
                    return this;
                }
                public RefundStatusRequest SampleVarianceRefundMinorOfReturnCredits()
                    => SampleVarianceRefundMinorOfReturnCreditsAs("sampleVarianceOfRefundMinorOfReturnCredits", new ReturnCreditRequest());

                public RefundStatusRequest SampleVarianceRefundMinorOfReturnCreditsAs(string alias, ReturnCreditRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("var_samp", "refund_minor", alias);
                    _query.RelationAggregate("ReturnCreditList", "ReturnCredit", "refund_status", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SampleVarianceRefundMinorOfReturnCreditsAs", alias, "ReturnCreditList")
                    };
                    return this;
                }
                public RefundStatusRequest SamplePopulationVarianceRefundMinorOfReturnCredits()
                    => SamplePopulationVarianceRefundMinorOfReturnCreditsAs("samplePopulationVarianceOfRefundMinorOfReturnCredits", new ReturnCreditRequest());

                public RefundStatusRequest SamplePopulationVarianceRefundMinorOfReturnCreditsAs(string alias, ReturnCreditRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("var_pop", "refund_minor", alias);
                    _query.RelationAggregate("ReturnCreditList", "ReturnCredit", "refund_status", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SamplePopulationVarianceRefundMinorOfReturnCreditsAs", alias, "ReturnCreditList")
                    };
                    return this;
                }
                public RefundStatusRequest MinRecoveredCostMinorOfReturnCredits()
                    => MinRecoveredCostMinorOfReturnCreditsAs("minOfRecoveredCostMinorOfReturnCredits", new ReturnCreditRequest());

                public RefundStatusRequest MinRecoveredCostMinorOfReturnCreditsAs(string alias, ReturnCreditRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("min", "recovered_cost_minor", alias);
                    _query.RelationAggregate("ReturnCreditList", "ReturnCredit", "refund_status", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "MinRecoveredCostMinorOfReturnCreditsAs", alias, "ReturnCreditList")
                    };
                    return this;
                }
                public RefundStatusRequest MaxRecoveredCostMinorOfReturnCredits()
                    => MaxRecoveredCostMinorOfReturnCreditsAs("maxOfRecoveredCostMinorOfReturnCredits", new ReturnCreditRequest());

                public RefundStatusRequest MaxRecoveredCostMinorOfReturnCreditsAs(string alias, ReturnCreditRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("max", "recovered_cost_minor", alias);
                    _query.RelationAggregate("ReturnCreditList", "ReturnCredit", "refund_status", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "MaxRecoveredCostMinorOfReturnCreditsAs", alias, "ReturnCreditList")
                    };
                    return this;
                }
                public RefundStatusRequest SumRecoveredCostMinorOfReturnCredits()
                    => SumRecoveredCostMinorOfReturnCreditsAs("sumOfRecoveredCostMinorOfReturnCredits", new ReturnCreditRequest());

                public RefundStatusRequest SumRecoveredCostMinorOfReturnCreditsAs(string alias, ReturnCreditRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("sum", "recovered_cost_minor", alias);
                    _query.RelationAggregate("ReturnCreditList", "ReturnCredit", "refund_status", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SumRecoveredCostMinorOfReturnCreditsAs", alias, "ReturnCreditList")
                    };
                    return this;
                }
                public RefundStatusRequest AvgRecoveredCostMinorOfReturnCredits()
                    => AvgRecoveredCostMinorOfReturnCreditsAs("avgOfRecoveredCostMinorOfReturnCredits", new ReturnCreditRequest());

                public RefundStatusRequest AvgRecoveredCostMinorOfReturnCreditsAs(string alias, ReturnCreditRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("avg", "recovered_cost_minor", alias);
                    _query.RelationAggregate("ReturnCreditList", "ReturnCredit", "refund_status", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "AvgRecoveredCostMinorOfReturnCreditsAs", alias, "ReturnCreditList")
                    };
                    return this;
                }
                public RefundStatusRequest StandardDeviationRecoveredCostMinorOfReturnCredits()
                    => StandardDeviationRecoveredCostMinorOfReturnCreditsAs("standardDeviationOfRecoveredCostMinorOfReturnCredits", new ReturnCreditRequest());

                public RefundStatusRequest StandardDeviationRecoveredCostMinorOfReturnCreditsAs(string alias, ReturnCreditRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("stddev", "recovered_cost_minor", alias);
                    _query.RelationAggregate("ReturnCreditList", "ReturnCredit", "refund_status", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "StandardDeviationRecoveredCostMinorOfReturnCreditsAs", alias, "ReturnCreditList")
                    };
                    return this;
                }
                public RefundStatusRequest SquareRootOfPopulationStandardDeviationRecoveredCostMinorOfReturnCredits()
                    => SquareRootOfPopulationStandardDeviationRecoveredCostMinorOfReturnCreditsAs("squareRootOfPopulationStandardDeviationOfRecoveredCostMinorOfReturnCredits", new ReturnCreditRequest());

                public RefundStatusRequest SquareRootOfPopulationStandardDeviationRecoveredCostMinorOfReturnCreditsAs(string alias, ReturnCreditRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("stddev_pop", "recovered_cost_minor", alias);
                    _query.RelationAggregate("ReturnCreditList", "ReturnCredit", "refund_status", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SquareRootOfPopulationStandardDeviationRecoveredCostMinorOfReturnCreditsAs", alias, "ReturnCreditList")
                    };
                    return this;
                }
                public RefundStatusRequest SampleVarianceRecoveredCostMinorOfReturnCredits()
                    => SampleVarianceRecoveredCostMinorOfReturnCreditsAs("sampleVarianceOfRecoveredCostMinorOfReturnCredits", new ReturnCreditRequest());

                public RefundStatusRequest SampleVarianceRecoveredCostMinorOfReturnCreditsAs(string alias, ReturnCreditRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("var_samp", "recovered_cost_minor", alias);
                    _query.RelationAggregate("ReturnCreditList", "ReturnCredit", "refund_status", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SampleVarianceRecoveredCostMinorOfReturnCreditsAs", alias, "ReturnCreditList")
                    };
                    return this;
                }
                public RefundStatusRequest SamplePopulationVarianceRecoveredCostMinorOfReturnCredits()
                    => SamplePopulationVarianceRecoveredCostMinorOfReturnCreditsAs("samplePopulationVarianceOfRecoveredCostMinorOfReturnCredits", new ReturnCreditRequest());

                public RefundStatusRequest SamplePopulationVarianceRecoveredCostMinorOfReturnCreditsAs(string alias, ReturnCreditRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("var_pop", "recovered_cost_minor", alias);
                    _query.RelationAggregate("ReturnCreditList", "ReturnCredit", "refund_status", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SamplePopulationVarianceRecoveredCostMinorOfReturnCreditsAs", alias, "ReturnCreditList")
                    };
                    return this;
                }
                public RefundStatusRequest StatsFromReturnCredits(ReturnCreditRequest child)
                    => StatsFromReturnCreditsAs("refinements", child);

                public RefundStatusRequest StatsFromReturnCreditsAs(string alias, ReturnCreditRequest child, bool singleResult = false)
                {
                    _query.StatsFrom("ReturnCreditList", alias, child.GetQuery(), singleResult,
                        new QueryOperation("aggregate", "StatsFromReturnCreditsAs", alias, "ReturnCreditList"));
                    return this;
                }
                public RefundStatusRequest FacetByRetailGroupAs(
                    string name, RetailGroupRequest request,
                    bool includeAllFacets = true)
                {
                    _query.Facets.Add(new FacetRequest(
                        name, global::Generated.Models.RefundStatus.__TeaqlFields.RETAIL_GROUP_PROPERTY_MEMBER, request.GetQuery(), includeAllFacets) {
                        Operation = new QueryOperation("facet", "FacetByRetailGroupAs", name, global::Generated.Models.RefundStatus.__TeaqlFields.RETAIL_GROUP_PROPERTY_QUERY)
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

        private async Task<Generated.Models.RefundStatus?> ExecuteForOneInternalAsync(UserContext context)
        {
            var entities = await ExecuteTypedListInternalAsync(context, true);
            return entities.Count == 0 ? null : entities[0];
        }

        private Task<SmartList<Generated.Models.RefundStatus>> ExecuteForListWithMetadataInternalAsync(UserContext context)
            => ExecuteTypedListInternalAsync(context, false);

        private async Task<SmartList<Generated.Models.RefundStatus>> ExecuteTypedListInternalAsync(UserContext context, bool limitOne)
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
            var entities = new SmartList<Generated.Models.RefundStatus>() {
                TotalCount = result.TotalCount, Aggregations = result.Aggregations,
                Summary = result.Summary, Facets = result.Facets
            };
            foreach (var row in result)
                entities.Add(Generated.Models.RefundStatus.FromRecord(row, new EntityRoot()));
            global::TeaQL.Runtime.EntityQueryProperties.CaptureList(entities, request.Query);
            return entities;
        }

        private IAsyncEnumerable<Generated.Models.RefundStatus> ExecuteForStreamInternalAsync(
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
                    Generated.Models.RefundStatus.FromRecord(row, new EntityRoot()), request.Query),
                chunkSize, cancellationToken);
        }

        private void EnsureIntent()
        {
            _ = new QueryIntent(_comment, _purpose);
        }

    }

    public sealed class ExecutableRefundStatusRequest
    {
        private readonly Func<UserContext, Task<QueryResult>> _executeForRows;
        private readonly Func<UserContext, Task<Generated.Models.RefundStatus?>> _executeForOne;
        private readonly Func<UserContext, Task<SmartList<Generated.Models.RefundStatus>>> _executeForList;
        private readonly Func<UserContext, int, CancellationToken, IAsyncEnumerable<Generated.Models.RefundStatus>> _executeForStream;
        private readonly Action<string> _comment;
        private readonly Action _ensureIntent;

        internal ExecutableRefundStatusRequest(
            Func<UserContext, Task<QueryResult>> executeForRows,
            Func<UserContext, Task<Generated.Models.RefundStatus?>> executeForOne,
            Func<UserContext, Task<SmartList<Generated.Models.RefundStatus>>> executeForList,
            Func<UserContext, int, CancellationToken, IAsyncEnumerable<Generated.Models.RefundStatus>> executeForStream,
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

        public ExecutableRefundStatusRequest Comment(string c)
        {
            _comment(c);
            return this;
        }

        public async Task<Generated.Models.RefundStatus> NewEntityAsync(UserContext context)
        {
            _ensureIntent();
            ArgumentNullException.ThrowIfNull(context);
            var identity = checked((long)await context.NextIdAsync("RefundStatus").ConfigureAwait(false));
            return context.InitializeEntity("RefundStatus", Generated.Models.RefundStatus.TeaqlNewWithReservedId(identity),
                entity => entity.TeaqlValidateReservedIdentity(identity));
        }
        public Task<QueryResult> ExecuteForRowsAsync(UserContext context)
            => _executeForRows(context);

        public Task<SmartList<Generated.Models.RefundStatus>> ExecuteForListAsync(UserContext context)
            => _executeForList(context);

        public IAsyncEnumerable<Generated.Models.RefundStatus> ExecuteForStreamAsync(
            UserContext context,
            int chunkSize = 1000,
            CancellationToken cancellationToken = default)
            => _executeForStream(context, chunkSize, cancellationToken);

        public Task<Generated.Models.RefundStatus?> ExecuteForOneAsync(
            UserContext context)
            => _executeForOne(context);
    }

}