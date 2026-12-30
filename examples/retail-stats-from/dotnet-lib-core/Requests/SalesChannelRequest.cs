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
    public class SalesChannelRequest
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

        public SalesChannelRequest()
        {
            _query = new SelectQuery("SalesChannel");
            _query.Project("id");
            _query.Project("version");
            _query.AndFilter(new FilterExpression { Operator = "gt", Field = "version", Expected = 0L });
        }

        public SelectQuery GetQuery() => _query;

        public SalesChannelRequest FilterByJson(string source, Action<DynamicSearchWarning>? warn = null)
        {
            var result = DynamicSearch.MergeGeneratedScalar(_query, source, GeneratedSearchModels.Models, warn);
            _query = result.Query;
            _dynamicSearchWarnings.AddRange(result.Warnings);
            return this;
        }

        public IReadOnlyList<DynamicSearchWarning> DynamicSearchWarnings => _dynamicSearchWarnings.ToArray();

        public SalesChannelRequest WithDeletedRows()
        {
            _query.Filters.RemoveAll(filter => filter.Field == "version" && filter.Operator == "gt");
            return this;
        }

        public SalesChannelRequest DeletedRowsOnly()
        {
            WithDeletedRows();
            _query.AndFilter(new FilterExpression { Operator = "lt", Field = "version", Expected = 0L });
            return this;
        }

        public SalesChannelRequest Comment(string c)
        {
            _query.Comment(c);
            _comment = c;
            return this;
        }

        public ExecutableSalesChannelRequest Purpose(string p)
        {
            p = QueryIntent.RequirePurpose(p);
            _query.Purpose(p);
            _purpose = p;
            return new ExecutableSalesChannelRequest(
                ExecuteForListInternalAsync,
                ExecuteForOneInternalAsync,
                ExecuteForListWithMetadataInternalAsync,
                ExecuteForStreamInternalAsync,
                c => Comment(c),
                EnsureIntent);
        }

        public SalesChannelRequest OptimizeForContinuousPageFetch()
        {
            _query.OptimizeForContinuousPageFetch();
            return this;
        }

        public SalesChannelRequest OptimizeForContinuousPageFetchWith(string namespaceName, int ttlSeconds)
        {
            _query.OptimizeForContinuousPageFetchWith(namespaceName, ttlSeconds);
            return this;
        }

        public SalesChannelRequest OptimizePaginationWithIdSet()
        {
            _query.OptimizePaginationWithIdSet();
            return this;
        }

        public SalesChannelRequest OptimizePaginationWithIdSet(string namespaceName, int ttlSeconds, int maxIds)
        {
            _query.OptimizePaginationWithIdSet(namespaceName, ttlSeconds, maxIds);
            return this;
        }

        public SalesChannelRequest TopNProbeParentThreshold(int threshold)
        {
            _query.TopNProbeParentThreshold(threshold);
            return this;
        }

        public SalesChannelRequest Limit(int n)
        {
            _query.Limit(n);
            return this;
        }

        public SalesChannelRequest Offset(int n)
        {
            _query.Offset(n);
            return this;
        }

        public SalesChannelRequest SelectSelfFields()
        {
            _query.Project(global::Generated.Models.SalesChannel.__TeaqlFields.RETAIL_GROUP_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.SalesChannel.__TeaqlFields.ID_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.SalesChannel.__TeaqlFields.NAME_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.SalesChannel.__TeaqlFields.CODE_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.SalesChannel.__TeaqlFields.COLOR_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.SalesChannel.__TeaqlFields.DISPLAY_ORDER_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.SalesChannel.__TeaqlFields.PROGRESS_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.SalesChannel.__TeaqlFields.VERSION_PROPERTY_QUERY);
            return this;
        }

                public SalesChannelRequest SelectId()
                {
                    _query.Project(global::Generated.Models.SalesChannel.__TeaqlFields.ID_PROPERTY_QUERY);
                    return this;
                }

                public SalesChannelRequest SelectName()
                {
                    _query.Project(global::Generated.Models.SalesChannel.__TeaqlFields.NAME_PROPERTY_QUERY);
                    return this;
                }

                public SalesChannelRequest SelectCode()
                {
                    _query.Project(global::Generated.Models.SalesChannel.__TeaqlFields.CODE_PROPERTY_QUERY);
                    return this;
                }

                public SalesChannelRequest SelectColor()
                {
                    _query.Project(global::Generated.Models.SalesChannel.__TeaqlFields.COLOR_PROPERTY_QUERY);
                    return this;
                }

                public SalesChannelRequest SelectDisplayOrder()
                {
                    _query.Project(global::Generated.Models.SalesChannel.__TeaqlFields.DISPLAY_ORDER_PROPERTY_QUERY);
                    return this;
                }

                public SalesChannelRequest SelectProgress()
                {
                    _query.Project(global::Generated.Models.SalesChannel.__TeaqlFields.PROGRESS_PROPERTY_QUERY);
                    return this;
                }

                public SalesChannelRequest SelectVersion()
                {
                    _query.Project(global::Generated.Models.SalesChannel.__TeaqlFields.VERSION_PROPERTY_QUERY);
                    return this;
                }

                public SalesChannelRequest SelectRetailGroup()
                {
                    return SelectRetailGroupWith(new RetailGroupRequest());
                }

                public SalesChannelRequest SelectRetailGroupWith(RetailGroupRequest related)
                {
                    _query.Project(global::Generated.Models.SalesChannel.__TeaqlFields.RETAIL_GROUP_PROPERTY_QUERY);
                    _query.ForwardRelationQuery(global::Generated.Models.SalesChannel.__TeaqlFields.RETAIL_GROUP_PROPERTY_MEMBER, "RetailGroup", global::Generated.Models.SalesChannel.__TeaqlFields.RETAIL_GROUP_PROPERTY_QUERY, related.GetQuery());
                    _query.RelationLoads[^1] = _query.RelationLoads[^1] with {
                        Operation = new QueryOperation("relation", "SelectRetailGroupWith", Relation: global::Generated.Models.SalesChannel.__TeaqlFields.RETAIL_GROUP_PROPERTY_MEMBER)
                    };
                    return this;
                }
                public SalesChannelRequest WithRetailGroupMatching(RetailGroupRequest related)
                {
                    _query.AndFilter(Expr.InSubquery(global::Generated.Models.SalesChannel.__TeaqlFields.RETAIL_GROUP_PROPERTY_QUERY, GeneratedRuntimeModule.Module.Metadata.GetEntity("RetailGroup")!, related.GetQuery(), "id"));
                    return this;
                }

                public SalesChannelRequest WithoutRetailGroupMatching(RetailGroupRequest related)
                {
                    _query.AndFilter(Expr.NotInSubquery(global::Generated.Models.SalesChannel.__TeaqlFields.RETAIL_GROUP_PROPERTY_QUERY, GeneratedRuntimeModule.Module.Metadata.GetEntity("RetailGroup")!, related.GetQuery(), "id"));
                    return this;
                }

                public SalesChannelRequest FilterByRetailGroup(object val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.SalesChannel.__TeaqlFields.RETAIL_GROUP_PROPERTY_QUERY, val));
                    return this;
                }

                public SalesChannelRequest FilterByRetailGroupIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.SalesChannel.__TeaqlFields.RETAIL_GROUP_PROPERTY_QUERY, vals));
                    return this;
                }

                public SalesChannelRequest WithRetailGroupIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.SalesChannel.__TeaqlFields.RETAIL_GROUP_PROPERTY_QUERY));
                    return this;
                }

                public SalesChannelRequest WithRetailGroupIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.SalesChannel.__TeaqlFields.RETAIL_GROUP_PROPERTY_QUERY));
                    return this;
                }

                public SalesChannelRequest WithIdIs(object val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.SalesChannel.__TeaqlFields.ID_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesChannelRequest WithIdIsNot(object val)
                {
                    _query.AndFilter(Expr.Ne(global::Generated.Models.SalesChannel.__TeaqlFields.ID_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesChannelRequest WithIdIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.SalesChannel.__TeaqlFields.ID_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public SalesChannelRequest WithIdNotIn(params object[] vals)
                {
                    _query.AndFilter(Expr.NotIn(global::Generated.Models.SalesChannel.__TeaqlFields.ID_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public SalesChannelRequest WithIdGreaterThan(object val)
                {
                    _query.AndFilter(Expr.Gt(global::Generated.Models.SalesChannel.__TeaqlFields.ID_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesChannelRequest WithIdGreaterThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Gte(global::Generated.Models.SalesChannel.__TeaqlFields.ID_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesChannelRequest WithIdLessThan(object val)
                {
                    _query.AndFilter(Expr.Lt(global::Generated.Models.SalesChannel.__TeaqlFields.ID_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesChannelRequest WithIdLessThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Lte(global::Generated.Models.SalesChannel.__TeaqlFields.ID_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesChannelRequest WithIdBetween(object lower, object upper)
                {
                    _query.AndFilter(Expr.Between(global::Generated.Models.SalesChannel.__TeaqlFields.ID_PROPERTY_QUERY, TeaqlQueryValue(lower), TeaqlQueryValue(upper)));
                    return this;
                }

                public SalesChannelRequest WithIdIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.SalesChannel.__TeaqlFields.ID_PROPERTY_QUERY));
                    return this;
                }

                public SalesChannelRequest WithIdIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.SalesChannel.__TeaqlFields.ID_PROPERTY_QUERY));
                    return this;
                }

                public SalesChannelRequest WithNameContaining(string val)
                {
                    _query.AndFilter(Expr.Contain(global::Generated.Models.SalesChannel.__TeaqlFields.NAME_PROPERTY_QUERY, val));
                    return this;
                }

                public SalesChannelRequest WithNameIs(string val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.SalesChannel.__TeaqlFields.NAME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }
                public SalesChannelRequest WithNameIsNot(object val)
                {
                    _query.AndFilter(Expr.Ne(global::Generated.Models.SalesChannel.__TeaqlFields.NAME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesChannelRequest WithNameIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.SalesChannel.__TeaqlFields.NAME_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public SalesChannelRequest WithNameNotIn(params object[] vals)
                {
                    _query.AndFilter(Expr.NotIn(global::Generated.Models.SalesChannel.__TeaqlFields.NAME_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public SalesChannelRequest WithNameGreaterThan(object val)
                {
                    _query.AndFilter(Expr.Gt(global::Generated.Models.SalesChannel.__TeaqlFields.NAME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesChannelRequest WithNameGreaterThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Gte(global::Generated.Models.SalesChannel.__TeaqlFields.NAME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesChannelRequest WithNameLessThan(object val)
                {
                    _query.AndFilter(Expr.Lt(global::Generated.Models.SalesChannel.__TeaqlFields.NAME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesChannelRequest WithNameLessThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Lte(global::Generated.Models.SalesChannel.__TeaqlFields.NAME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesChannelRequest WithNameBetween(object lower, object upper)
                {
                    _query.AndFilter(Expr.Between(global::Generated.Models.SalesChannel.__TeaqlFields.NAME_PROPERTY_QUERY, TeaqlQueryValue(lower), TeaqlQueryValue(upper)));
                    return this;
                }

                public SalesChannelRequest WithNameIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.SalesChannel.__TeaqlFields.NAME_PROPERTY_QUERY));
                    return this;
                }

                public SalesChannelRequest WithNameIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.SalesChannel.__TeaqlFields.NAME_PROPERTY_QUERY));
                    return this;
                }
                public SalesChannelRequest WithNameNotContaining(string val)
                {
                    _query.AndFilter(Expr.NotContain(global::Generated.Models.SalesChannel.__TeaqlFields.NAME_PROPERTY_QUERY, val));
                    return this;
                }

                public SalesChannelRequest WithNameStartingWith(string val)
                {
                    _query.AndFilter(Expr.BeginWith(global::Generated.Models.SalesChannel.__TeaqlFields.NAME_PROPERTY_QUERY, val));
                    return this;
                }

                public SalesChannelRequest WithNameNotStartingWith(string val)
                {
                    _query.AndFilter(Expr.NotBeginWith(global::Generated.Models.SalesChannel.__TeaqlFields.NAME_PROPERTY_QUERY, val));
                    return this;
                }

                public SalesChannelRequest WithNameEndingWith(string val)
                {
                    _query.AndFilter(Expr.EndWith(global::Generated.Models.SalesChannel.__TeaqlFields.NAME_PROPERTY_QUERY, val));
                    return this;
                }

                public SalesChannelRequest WithNameNotEndingWith(string val)
                {
                    _query.AndFilter(Expr.NotEndWith(global::Generated.Models.SalesChannel.__TeaqlFields.NAME_PROPERTY_QUERY, val));
                    return this;
                }

                public SalesChannelRequest WithNameSoundingLike(string val)
                {
                    _query.AndFilter(Expr.SoundLike(global::Generated.Models.SalesChannel.__TeaqlFields.NAME_PROPERTY_QUERY, val));
                    return this;
                }

                public SalesChannelRequest WithCodeContaining(string val)
                {
                    _query.AndFilter(Expr.Contain(global::Generated.Models.SalesChannel.__TeaqlFields.CODE_PROPERTY_QUERY, val));
                    return this;
                }

                public SalesChannelRequest WithCodeIs(string val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.SalesChannel.__TeaqlFields.CODE_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }
                public SalesChannelRequest WithCodeIsNot(object val)
                {
                    _query.AndFilter(Expr.Ne(global::Generated.Models.SalesChannel.__TeaqlFields.CODE_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesChannelRequest WithCodeIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.SalesChannel.__TeaqlFields.CODE_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public SalesChannelRequest WithCodeNotIn(params object[] vals)
                {
                    _query.AndFilter(Expr.NotIn(global::Generated.Models.SalesChannel.__TeaqlFields.CODE_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public SalesChannelRequest WithCodeGreaterThan(object val)
                {
                    _query.AndFilter(Expr.Gt(global::Generated.Models.SalesChannel.__TeaqlFields.CODE_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesChannelRequest WithCodeGreaterThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Gte(global::Generated.Models.SalesChannel.__TeaqlFields.CODE_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesChannelRequest WithCodeLessThan(object val)
                {
                    _query.AndFilter(Expr.Lt(global::Generated.Models.SalesChannel.__TeaqlFields.CODE_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesChannelRequest WithCodeLessThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Lte(global::Generated.Models.SalesChannel.__TeaqlFields.CODE_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesChannelRequest WithCodeBetween(object lower, object upper)
                {
                    _query.AndFilter(Expr.Between(global::Generated.Models.SalesChannel.__TeaqlFields.CODE_PROPERTY_QUERY, TeaqlQueryValue(lower), TeaqlQueryValue(upper)));
                    return this;
                }

                public SalesChannelRequest WithCodeIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.SalesChannel.__TeaqlFields.CODE_PROPERTY_QUERY));
                    return this;
                }

                public SalesChannelRequest WithCodeIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.SalesChannel.__TeaqlFields.CODE_PROPERTY_QUERY));
                    return this;
                }
                public SalesChannelRequest WithCodeNotContaining(string val)
                {
                    _query.AndFilter(Expr.NotContain(global::Generated.Models.SalesChannel.__TeaqlFields.CODE_PROPERTY_QUERY, val));
                    return this;
                }

                public SalesChannelRequest WithCodeStartingWith(string val)
                {
                    _query.AndFilter(Expr.BeginWith(global::Generated.Models.SalesChannel.__TeaqlFields.CODE_PROPERTY_QUERY, val));
                    return this;
                }

                public SalesChannelRequest WithCodeNotStartingWith(string val)
                {
                    _query.AndFilter(Expr.NotBeginWith(global::Generated.Models.SalesChannel.__TeaqlFields.CODE_PROPERTY_QUERY, val));
                    return this;
                }

                public SalesChannelRequest WithCodeEndingWith(string val)
                {
                    _query.AndFilter(Expr.EndWith(global::Generated.Models.SalesChannel.__TeaqlFields.CODE_PROPERTY_QUERY, val));
                    return this;
                }

                public SalesChannelRequest WithCodeNotEndingWith(string val)
                {
                    _query.AndFilter(Expr.NotEndWith(global::Generated.Models.SalesChannel.__TeaqlFields.CODE_PROPERTY_QUERY, val));
                    return this;
                }

                public SalesChannelRequest WithCodeSoundingLike(string val)
                {
                    _query.AndFilter(Expr.SoundLike(global::Generated.Models.SalesChannel.__TeaqlFields.CODE_PROPERTY_QUERY, val));
                    return this;
                }

                public SalesChannelRequest WithColorContaining(string val)
                {
                    _query.AndFilter(Expr.Contain(global::Generated.Models.SalesChannel.__TeaqlFields.COLOR_PROPERTY_QUERY, val));
                    return this;
                }

                public SalesChannelRequest WithColorIs(string val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.SalesChannel.__TeaqlFields.COLOR_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }
                public SalesChannelRequest WithColorIsNot(object val)
                {
                    _query.AndFilter(Expr.Ne(global::Generated.Models.SalesChannel.__TeaqlFields.COLOR_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesChannelRequest WithColorIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.SalesChannel.__TeaqlFields.COLOR_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public SalesChannelRequest WithColorNotIn(params object[] vals)
                {
                    _query.AndFilter(Expr.NotIn(global::Generated.Models.SalesChannel.__TeaqlFields.COLOR_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public SalesChannelRequest WithColorGreaterThan(object val)
                {
                    _query.AndFilter(Expr.Gt(global::Generated.Models.SalesChannel.__TeaqlFields.COLOR_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesChannelRequest WithColorGreaterThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Gte(global::Generated.Models.SalesChannel.__TeaqlFields.COLOR_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesChannelRequest WithColorLessThan(object val)
                {
                    _query.AndFilter(Expr.Lt(global::Generated.Models.SalesChannel.__TeaqlFields.COLOR_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesChannelRequest WithColorLessThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Lte(global::Generated.Models.SalesChannel.__TeaqlFields.COLOR_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesChannelRequest WithColorBetween(object lower, object upper)
                {
                    _query.AndFilter(Expr.Between(global::Generated.Models.SalesChannel.__TeaqlFields.COLOR_PROPERTY_QUERY, TeaqlQueryValue(lower), TeaqlQueryValue(upper)));
                    return this;
                }

                public SalesChannelRequest WithColorIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.SalesChannel.__TeaqlFields.COLOR_PROPERTY_QUERY));
                    return this;
                }

                public SalesChannelRequest WithColorIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.SalesChannel.__TeaqlFields.COLOR_PROPERTY_QUERY));
                    return this;
                }
                public SalesChannelRequest WithColorNotContaining(string val)
                {
                    _query.AndFilter(Expr.NotContain(global::Generated.Models.SalesChannel.__TeaqlFields.COLOR_PROPERTY_QUERY, val));
                    return this;
                }

                public SalesChannelRequest WithColorStartingWith(string val)
                {
                    _query.AndFilter(Expr.BeginWith(global::Generated.Models.SalesChannel.__TeaqlFields.COLOR_PROPERTY_QUERY, val));
                    return this;
                }

                public SalesChannelRequest WithColorNotStartingWith(string val)
                {
                    _query.AndFilter(Expr.NotBeginWith(global::Generated.Models.SalesChannel.__TeaqlFields.COLOR_PROPERTY_QUERY, val));
                    return this;
                }

                public SalesChannelRequest WithColorEndingWith(string val)
                {
                    _query.AndFilter(Expr.EndWith(global::Generated.Models.SalesChannel.__TeaqlFields.COLOR_PROPERTY_QUERY, val));
                    return this;
                }

                public SalesChannelRequest WithColorNotEndingWith(string val)
                {
                    _query.AndFilter(Expr.NotEndWith(global::Generated.Models.SalesChannel.__TeaqlFields.COLOR_PROPERTY_QUERY, val));
                    return this;
                }

                public SalesChannelRequest WithColorSoundingLike(string val)
                {
                    _query.AndFilter(Expr.SoundLike(global::Generated.Models.SalesChannel.__TeaqlFields.COLOR_PROPERTY_QUERY, val));
                    return this;
                }

                public SalesChannelRequest WithDisplayOrderIs(object val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.SalesChannel.__TeaqlFields.DISPLAY_ORDER_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesChannelRequest WithDisplayOrderIsNot(object val)
                {
                    _query.AndFilter(Expr.Ne(global::Generated.Models.SalesChannel.__TeaqlFields.DISPLAY_ORDER_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesChannelRequest WithDisplayOrderIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.SalesChannel.__TeaqlFields.DISPLAY_ORDER_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public SalesChannelRequest WithDisplayOrderNotIn(params object[] vals)
                {
                    _query.AndFilter(Expr.NotIn(global::Generated.Models.SalesChannel.__TeaqlFields.DISPLAY_ORDER_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public SalesChannelRequest WithDisplayOrderGreaterThan(object val)
                {
                    _query.AndFilter(Expr.Gt(global::Generated.Models.SalesChannel.__TeaqlFields.DISPLAY_ORDER_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesChannelRequest WithDisplayOrderGreaterThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Gte(global::Generated.Models.SalesChannel.__TeaqlFields.DISPLAY_ORDER_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesChannelRequest WithDisplayOrderLessThan(object val)
                {
                    _query.AndFilter(Expr.Lt(global::Generated.Models.SalesChannel.__TeaqlFields.DISPLAY_ORDER_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesChannelRequest WithDisplayOrderLessThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Lte(global::Generated.Models.SalesChannel.__TeaqlFields.DISPLAY_ORDER_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesChannelRequest WithDisplayOrderBetween(object lower, object upper)
                {
                    _query.AndFilter(Expr.Between(global::Generated.Models.SalesChannel.__TeaqlFields.DISPLAY_ORDER_PROPERTY_QUERY, TeaqlQueryValue(lower), TeaqlQueryValue(upper)));
                    return this;
                }

                public SalesChannelRequest WithDisplayOrderIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.SalesChannel.__TeaqlFields.DISPLAY_ORDER_PROPERTY_QUERY));
                    return this;
                }

                public SalesChannelRequest WithDisplayOrderIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.SalesChannel.__TeaqlFields.DISPLAY_ORDER_PROPERTY_QUERY));
                    return this;
                }

                public SalesChannelRequest WithProgressIs(object val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.SalesChannel.__TeaqlFields.PROGRESS_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesChannelRequest WithProgressIsNot(object val)
                {
                    _query.AndFilter(Expr.Ne(global::Generated.Models.SalesChannel.__TeaqlFields.PROGRESS_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesChannelRequest WithProgressIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.SalesChannel.__TeaqlFields.PROGRESS_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public SalesChannelRequest WithProgressNotIn(params object[] vals)
                {
                    _query.AndFilter(Expr.NotIn(global::Generated.Models.SalesChannel.__TeaqlFields.PROGRESS_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public SalesChannelRequest WithProgressGreaterThan(object val)
                {
                    _query.AndFilter(Expr.Gt(global::Generated.Models.SalesChannel.__TeaqlFields.PROGRESS_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesChannelRequest WithProgressGreaterThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Gte(global::Generated.Models.SalesChannel.__TeaqlFields.PROGRESS_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesChannelRequest WithProgressLessThan(object val)
                {
                    _query.AndFilter(Expr.Lt(global::Generated.Models.SalesChannel.__TeaqlFields.PROGRESS_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesChannelRequest WithProgressLessThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Lte(global::Generated.Models.SalesChannel.__TeaqlFields.PROGRESS_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesChannelRequest WithProgressBetween(object lower, object upper)
                {
                    _query.AndFilter(Expr.Between(global::Generated.Models.SalesChannel.__TeaqlFields.PROGRESS_PROPERTY_QUERY, TeaqlQueryValue(lower), TeaqlQueryValue(upper)));
                    return this;
                }

                public SalesChannelRequest WithProgressIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.SalesChannel.__TeaqlFields.PROGRESS_PROPERTY_QUERY));
                    return this;
                }

                public SalesChannelRequest WithProgressIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.SalesChannel.__TeaqlFields.PROGRESS_PROPERTY_QUERY));
                    return this;
                }

                public SalesChannelRequest WithVersionIs(object val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.SalesChannel.__TeaqlFields.VERSION_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesChannelRequest WithVersionIsNot(object val)
                {
                    _query.AndFilter(Expr.Ne(global::Generated.Models.SalesChannel.__TeaqlFields.VERSION_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesChannelRequest WithVersionIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.SalesChannel.__TeaqlFields.VERSION_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public SalesChannelRequest WithVersionNotIn(params object[] vals)
                {
                    _query.AndFilter(Expr.NotIn(global::Generated.Models.SalesChannel.__TeaqlFields.VERSION_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public SalesChannelRequest WithVersionGreaterThan(object val)
                {
                    _query.AndFilter(Expr.Gt(global::Generated.Models.SalesChannel.__TeaqlFields.VERSION_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesChannelRequest WithVersionGreaterThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Gte(global::Generated.Models.SalesChannel.__TeaqlFields.VERSION_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesChannelRequest WithVersionLessThan(object val)
                {
                    _query.AndFilter(Expr.Lt(global::Generated.Models.SalesChannel.__TeaqlFields.VERSION_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesChannelRequest WithVersionLessThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Lte(global::Generated.Models.SalesChannel.__TeaqlFields.VERSION_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesChannelRequest WithVersionBetween(object lower, object upper)
                {
                    _query.AndFilter(Expr.Between(global::Generated.Models.SalesChannel.__TeaqlFields.VERSION_PROPERTY_QUERY, TeaqlQueryValue(lower), TeaqlQueryValue(upper)));
                    return this;
                }

                public SalesChannelRequest WithVersionIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.SalesChannel.__TeaqlFields.VERSION_PROPERTY_QUERY));
                    return this;
                }

                public SalesChannelRequest WithVersionIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.SalesChannel.__TeaqlFields.VERSION_PROPERTY_QUERY));
                    return this;
                }

                public SalesChannelRequest OrderByIdAscending()
                {
                    _query.OrderBy(global::Generated.Models.SalesChannel.__TeaqlFields.ID_PROPERTY_QUERY, "asc");
                    return this;
                }

                public SalesChannelRequest OrderByIdDescending()
                {
                    _query.OrderBy(global::Generated.Models.SalesChannel.__TeaqlFields.ID_PROPERTY_QUERY, "desc");
                    return this;
                }

                public SalesChannelRequest OrderByNameAscending()
                {
                    _query.OrderBy(global::Generated.Models.SalesChannel.__TeaqlFields.NAME_PROPERTY_QUERY, "asc");
                    return this;
                }

                public SalesChannelRequest OrderByNameDescending()
                {
                    _query.OrderBy(global::Generated.Models.SalesChannel.__TeaqlFields.NAME_PROPERTY_QUERY, "desc");
                    return this;
                }

                public SalesChannelRequest OrderByCodeAscending()
                {
                    _query.OrderBy(global::Generated.Models.SalesChannel.__TeaqlFields.CODE_PROPERTY_QUERY, "asc");
                    return this;
                }

                public SalesChannelRequest OrderByCodeDescending()
                {
                    _query.OrderBy(global::Generated.Models.SalesChannel.__TeaqlFields.CODE_PROPERTY_QUERY, "desc");
                    return this;
                }

                public SalesChannelRequest OrderByColorAscending()
                {
                    _query.OrderBy(global::Generated.Models.SalesChannel.__TeaqlFields.COLOR_PROPERTY_QUERY, "asc");
                    return this;
                }

                public SalesChannelRequest OrderByColorDescending()
                {
                    _query.OrderBy(global::Generated.Models.SalesChannel.__TeaqlFields.COLOR_PROPERTY_QUERY, "desc");
                    return this;
                }

                public SalesChannelRequest OrderByDisplayOrderAscending()
                {
                    _query.OrderBy(global::Generated.Models.SalesChannel.__TeaqlFields.DISPLAY_ORDER_PROPERTY_QUERY, "asc");
                    return this;
                }

                public SalesChannelRequest OrderByDisplayOrderDescending()
                {
                    _query.OrderBy(global::Generated.Models.SalesChannel.__TeaqlFields.DISPLAY_ORDER_PROPERTY_QUERY, "desc");
                    return this;
                }

                public SalesChannelRequest OrderByProgressAscending()
                {
                    _query.OrderBy(global::Generated.Models.SalesChannel.__TeaqlFields.PROGRESS_PROPERTY_QUERY, "asc");
                    return this;
                }

                public SalesChannelRequest OrderByProgressDescending()
                {
                    _query.OrderBy(global::Generated.Models.SalesChannel.__TeaqlFields.PROGRESS_PROPERTY_QUERY, "desc");
                    return this;
                }

                public SalesChannelRequest OrderByVersionAscending()
                {
                    _query.OrderBy(global::Generated.Models.SalesChannel.__TeaqlFields.VERSION_PROPERTY_QUERY, "asc");
                    return this;
                }

                public SalesChannelRequest OrderByVersionDescending()
                {
                    _query.OrderBy(global::Generated.Models.SalesChannel.__TeaqlFields.VERSION_PROPERTY_QUERY, "desc");
                    return this;
                }


        public SalesChannelRequest Count()
        {
            return CountAs("count");
        }

        public SalesChannelRequest CountAs(string retName)
        {
            _countRequested = true;
            _query.Aggregate("Count", "id", retName);
            _query.PageCountOperation = new QueryOperation("count", "CountAs", retName);
            return this;
        }

                public SalesChannelRequest MinDisplayOrder()
                {
                    return MinDisplayOrderAs("minOfDisplayOrder");
                }

                public SalesChannelRequest MinDisplayOrderAs(string retName)
                {
                    _query.Aggregate("min", global::Generated.Models.SalesChannel.__TeaqlFields.DISPLAY_ORDER_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesChannelRequest MaxDisplayOrder()
                {
                    return MaxDisplayOrderAs("maxOfDisplayOrder");
                }

                public SalesChannelRequest MaxDisplayOrderAs(string retName)
                {
                    _query.Aggregate("max", global::Generated.Models.SalesChannel.__TeaqlFields.DISPLAY_ORDER_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesChannelRequest SumDisplayOrder()
                {
                    return SumDisplayOrderAs("sumOfDisplayOrder");
                }

                public SalesChannelRequest SumDisplayOrderAs(string retName)
                {
                    _query.Aggregate("sum", global::Generated.Models.SalesChannel.__TeaqlFields.DISPLAY_ORDER_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesChannelRequest AvgDisplayOrder()
                {
                    return AvgDisplayOrderAs("avgOfDisplayOrder");
                }

                public SalesChannelRequest AvgDisplayOrderAs(string retName)
                {
                    _query.Aggregate("avg", global::Generated.Models.SalesChannel.__TeaqlFields.DISPLAY_ORDER_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesChannelRequest StandardDeviationDisplayOrder()
                {
                    return StandardDeviationDisplayOrderAs("standardDeviationOfDisplayOrder");
                }

                public SalesChannelRequest StandardDeviationDisplayOrderAs(string retName)
                {
                    _query.Aggregate("stddev", global::Generated.Models.SalesChannel.__TeaqlFields.DISPLAY_ORDER_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesChannelRequest SquareRootOfPopulationStandardDeviationDisplayOrder()
                {
                    return SquareRootOfPopulationStandardDeviationDisplayOrderAs("squareRootOfPopulationStandardDeviationOfDisplayOrder");
                }

                public SalesChannelRequest SquareRootOfPopulationStandardDeviationDisplayOrderAs(string retName)
                {
                    _query.Aggregate("stddev_pop", global::Generated.Models.SalesChannel.__TeaqlFields.DISPLAY_ORDER_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesChannelRequest SampleVarianceDisplayOrder()
                {
                    return SampleVarianceDisplayOrderAs("sampleVarianceOfDisplayOrder");
                }

                public SalesChannelRequest SampleVarianceDisplayOrderAs(string retName)
                {
                    _query.Aggregate("var_samp", global::Generated.Models.SalesChannel.__TeaqlFields.DISPLAY_ORDER_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesChannelRequest SamplePopulationVarianceDisplayOrder()
                {
                    return SamplePopulationVarianceDisplayOrderAs("samplePopulationVarianceOfDisplayOrder");
                }

                public SalesChannelRequest SamplePopulationVarianceDisplayOrderAs(string retName)
                {
                    _query.Aggregate("var_pop", global::Generated.Models.SalesChannel.__TeaqlFields.DISPLAY_ORDER_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesChannelRequest MinProgress()
                {
                    return MinProgressAs("minOfProgress");
                }

                public SalesChannelRequest MinProgressAs(string retName)
                {
                    _query.Aggregate("min", global::Generated.Models.SalesChannel.__TeaqlFields.PROGRESS_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesChannelRequest MaxProgress()
                {
                    return MaxProgressAs("maxOfProgress");
                }

                public SalesChannelRequest MaxProgressAs(string retName)
                {
                    _query.Aggregate("max", global::Generated.Models.SalesChannel.__TeaqlFields.PROGRESS_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesChannelRequest SumProgress()
                {
                    return SumProgressAs("sumOfProgress");
                }

                public SalesChannelRequest SumProgressAs(string retName)
                {
                    _query.Aggregate("sum", global::Generated.Models.SalesChannel.__TeaqlFields.PROGRESS_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesChannelRequest AvgProgress()
                {
                    return AvgProgressAs("avgOfProgress");
                }

                public SalesChannelRequest AvgProgressAs(string retName)
                {
                    _query.Aggregate("avg", global::Generated.Models.SalesChannel.__TeaqlFields.PROGRESS_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesChannelRequest StandardDeviationProgress()
                {
                    return StandardDeviationProgressAs("standardDeviationOfProgress");
                }

                public SalesChannelRequest StandardDeviationProgressAs(string retName)
                {
                    _query.Aggregate("stddev", global::Generated.Models.SalesChannel.__TeaqlFields.PROGRESS_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesChannelRequest SquareRootOfPopulationStandardDeviationProgress()
                {
                    return SquareRootOfPopulationStandardDeviationProgressAs("squareRootOfPopulationStandardDeviationOfProgress");
                }

                public SalesChannelRequest SquareRootOfPopulationStandardDeviationProgressAs(string retName)
                {
                    _query.Aggregate("stddev_pop", global::Generated.Models.SalesChannel.__TeaqlFields.PROGRESS_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesChannelRequest SampleVarianceProgress()
                {
                    return SampleVarianceProgressAs("sampleVarianceOfProgress");
                }

                public SalesChannelRequest SampleVarianceProgressAs(string retName)
                {
                    _query.Aggregate("var_samp", global::Generated.Models.SalesChannel.__TeaqlFields.PROGRESS_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesChannelRequest SamplePopulationVarianceProgress()
                {
                    return SamplePopulationVarianceProgressAs("samplePopulationVarianceOfProgress");
                }

                public SalesChannelRequest SamplePopulationVarianceProgressAs(string retName)
                {
                    _query.Aggregate("var_pop", global::Generated.Models.SalesChannel.__TeaqlFields.PROGRESS_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesChannelRequest GroupByRetailGroup()
                {
                    _query.GroupBy(global::Generated.Models.SalesChannel.__TeaqlFields.RETAIL_GROUP_PROPERTY_QUERY);
                    return this;
                }

                public SalesChannelRequest GroupByRetailGroupAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.SalesChannel.__TeaqlFields.RETAIL_GROUP_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesChannelRequest GroupById()
                {
                    _query.GroupBy(global::Generated.Models.SalesChannel.__TeaqlFields.ID_PROPERTY_QUERY);
                    return this;
                }

                public SalesChannelRequest GroupByIdAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.SalesChannel.__TeaqlFields.ID_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesChannelRequest GroupByName()
                {
                    _query.GroupBy(global::Generated.Models.SalesChannel.__TeaqlFields.NAME_PROPERTY_QUERY);
                    return this;
                }

                public SalesChannelRequest GroupByNameAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.SalesChannel.__TeaqlFields.NAME_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesChannelRequest GroupByCode()
                {
                    _query.GroupBy(global::Generated.Models.SalesChannel.__TeaqlFields.CODE_PROPERTY_QUERY);
                    return this;
                }

                public SalesChannelRequest GroupByCodeAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.SalesChannel.__TeaqlFields.CODE_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesChannelRequest GroupByColor()
                {
                    _query.GroupBy(global::Generated.Models.SalesChannel.__TeaqlFields.COLOR_PROPERTY_QUERY);
                    return this;
                }

                public SalesChannelRequest GroupByColorAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.SalesChannel.__TeaqlFields.COLOR_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesChannelRequest GroupByDisplayOrder()
                {
                    _query.GroupBy(global::Generated.Models.SalesChannel.__TeaqlFields.DISPLAY_ORDER_PROPERTY_QUERY);
                    return this;
                }

                public SalesChannelRequest GroupByDisplayOrderAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.SalesChannel.__TeaqlFields.DISPLAY_ORDER_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesChannelRequest GroupByProgress()
                {
                    _query.GroupBy(global::Generated.Models.SalesChannel.__TeaqlFields.PROGRESS_PROPERTY_QUERY);
                    return this;
                }

                public SalesChannelRequest GroupByProgressAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.SalesChannel.__TeaqlFields.PROGRESS_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesChannelRequest GroupByVersion()
                {
                    _query.GroupBy(global::Generated.Models.SalesChannel.__TeaqlFields.VERSION_PROPERTY_QUERY);
                    return this;
                }

                public SalesChannelRequest GroupByVersionAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.SalesChannel.__TeaqlFields.VERSION_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesChannelRequest SelectSalesOrderList()
                {
                    return SelectSalesOrderListWith(new SalesOrderRequest());
                }

                public SalesChannelRequest SelectSalesOrderListWith(SalesOrderRequest child)
                {
                    _query.RelationQuery("SalesOrderList", "SalesOrder", "sales_channel", true, child.GetQuery());
                    _query.RelationLoads[^1] = _query.RelationLoads[^1] with {
                        Operation = new QueryOperation("relation", "SelectSalesOrderListWith", Relation: "SalesOrderList")
                    };
                    return this;
                }
                public SalesChannelRequest HaveSalesOrders()
                    => WithSalesOrderListMatching(new SalesOrderRequest());

                public SalesChannelRequest HaveNoSalesOrders()
                    => WithoutSalesOrderListMatching(new SalesOrderRequest());

                public SalesChannelRequest WithSalesOrderListMatching(SalesOrderRequest child)
                {
                    _query.AndFilter(Expr.InSubquery("id", GeneratedRuntimeModule.Module.Metadata.GetEntity("SalesOrder")!, child.GetQuery(), "sales_channel"));
                    return this;
                }

                public SalesChannelRequest WithoutSalesOrderListMatching(SalesOrderRequest child)
                {
                    _query.AndFilter(Expr.NotInSubquery("id", GeneratedRuntimeModule.Module.Metadata.GetEntity("SalesOrder")!, child.GetQuery(), "sales_channel"));
                    return this;
                }
                public SalesChannelRequest CountSalesOrders()
                    => CountSalesOrdersAs("countSalesOrders");

                public SalesChannelRequest CountSalesOrdersAs(string alias)
                {
                    CountSalesOrdersWith(alias, new SalesOrderRequest());
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("count", "CountSalesOrdersAs", alias, "SalesOrderList")
                    };
                    return this;
                }

                public SalesChannelRequest CountSalesOrdersWith(string alias, SalesOrderRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.CountField("id", alias);
                    _query.RelationAggregate("SalesOrderList", "SalesOrder", "sales_channel", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("count", "CountSalesOrdersWith", alias, "SalesOrderList")
                    };
                    return this;
                }

                public SalesChannelRequest MinTotalMinorOfSalesOrders()
                    => MinTotalMinorOfSalesOrdersAs("minOfTotalMinorOfSalesOrders", new SalesOrderRequest());

                public SalesChannelRequest MinTotalMinorOfSalesOrdersAs(string alias, SalesOrderRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("min", "total_minor", alias);
                    _query.RelationAggregate("SalesOrderList", "SalesOrder", "sales_channel", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "MinTotalMinorOfSalesOrdersAs", alias, "SalesOrderList")
                    };
                    return this;
                }
                public SalesChannelRequest MaxTotalMinorOfSalesOrders()
                    => MaxTotalMinorOfSalesOrdersAs("maxOfTotalMinorOfSalesOrders", new SalesOrderRequest());

                public SalesChannelRequest MaxTotalMinorOfSalesOrdersAs(string alias, SalesOrderRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("max", "total_minor", alias);
                    _query.RelationAggregate("SalesOrderList", "SalesOrder", "sales_channel", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "MaxTotalMinorOfSalesOrdersAs", alias, "SalesOrderList")
                    };
                    return this;
                }
                public SalesChannelRequest SumTotalMinorOfSalesOrders()
                    => SumTotalMinorOfSalesOrdersAs("sumOfTotalMinorOfSalesOrders", new SalesOrderRequest());

                public SalesChannelRequest SumTotalMinorOfSalesOrdersAs(string alias, SalesOrderRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("sum", "total_minor", alias);
                    _query.RelationAggregate("SalesOrderList", "SalesOrder", "sales_channel", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SumTotalMinorOfSalesOrdersAs", alias, "SalesOrderList")
                    };
                    return this;
                }
                public SalesChannelRequest AvgTotalMinorOfSalesOrders()
                    => AvgTotalMinorOfSalesOrdersAs("avgOfTotalMinorOfSalesOrders", new SalesOrderRequest());

                public SalesChannelRequest AvgTotalMinorOfSalesOrdersAs(string alias, SalesOrderRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("avg", "total_minor", alias);
                    _query.RelationAggregate("SalesOrderList", "SalesOrder", "sales_channel", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "AvgTotalMinorOfSalesOrdersAs", alias, "SalesOrderList")
                    };
                    return this;
                }
                public SalesChannelRequest StandardDeviationTotalMinorOfSalesOrders()
                    => StandardDeviationTotalMinorOfSalesOrdersAs("standardDeviationOfTotalMinorOfSalesOrders", new SalesOrderRequest());

                public SalesChannelRequest StandardDeviationTotalMinorOfSalesOrdersAs(string alias, SalesOrderRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("stddev", "total_minor", alias);
                    _query.RelationAggregate("SalesOrderList", "SalesOrder", "sales_channel", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "StandardDeviationTotalMinorOfSalesOrdersAs", alias, "SalesOrderList")
                    };
                    return this;
                }
                public SalesChannelRequest SquareRootOfPopulationStandardDeviationTotalMinorOfSalesOrders()
                    => SquareRootOfPopulationStandardDeviationTotalMinorOfSalesOrdersAs("squareRootOfPopulationStandardDeviationOfTotalMinorOfSalesOrders", new SalesOrderRequest());

                public SalesChannelRequest SquareRootOfPopulationStandardDeviationTotalMinorOfSalesOrdersAs(string alias, SalesOrderRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("stddev_pop", "total_minor", alias);
                    _query.RelationAggregate("SalesOrderList", "SalesOrder", "sales_channel", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SquareRootOfPopulationStandardDeviationTotalMinorOfSalesOrdersAs", alias, "SalesOrderList")
                    };
                    return this;
                }
                public SalesChannelRequest SampleVarianceTotalMinorOfSalesOrders()
                    => SampleVarianceTotalMinorOfSalesOrdersAs("sampleVarianceOfTotalMinorOfSalesOrders", new SalesOrderRequest());

                public SalesChannelRequest SampleVarianceTotalMinorOfSalesOrdersAs(string alias, SalesOrderRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("var_samp", "total_minor", alias);
                    _query.RelationAggregate("SalesOrderList", "SalesOrder", "sales_channel", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SampleVarianceTotalMinorOfSalesOrdersAs", alias, "SalesOrderList")
                    };
                    return this;
                }
                public SalesChannelRequest SamplePopulationVarianceTotalMinorOfSalesOrders()
                    => SamplePopulationVarianceTotalMinorOfSalesOrdersAs("samplePopulationVarianceOfTotalMinorOfSalesOrders", new SalesOrderRequest());

                public SalesChannelRequest SamplePopulationVarianceTotalMinorOfSalesOrdersAs(string alias, SalesOrderRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("var_pop", "total_minor", alias);
                    _query.RelationAggregate("SalesOrderList", "SalesOrder", "sales_channel", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SamplePopulationVarianceTotalMinorOfSalesOrdersAs", alias, "SalesOrderList")
                    };
                    return this;
                }
                public SalesChannelRequest MinCostMinorOfSalesOrders()
                    => MinCostMinorOfSalesOrdersAs("minOfCostMinorOfSalesOrders", new SalesOrderRequest());

                public SalesChannelRequest MinCostMinorOfSalesOrdersAs(string alias, SalesOrderRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("min", "cost_minor", alias);
                    _query.RelationAggregate("SalesOrderList", "SalesOrder", "sales_channel", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "MinCostMinorOfSalesOrdersAs", alias, "SalesOrderList")
                    };
                    return this;
                }
                public SalesChannelRequest MaxCostMinorOfSalesOrders()
                    => MaxCostMinorOfSalesOrdersAs("maxOfCostMinorOfSalesOrders", new SalesOrderRequest());

                public SalesChannelRequest MaxCostMinorOfSalesOrdersAs(string alias, SalesOrderRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("max", "cost_minor", alias);
                    _query.RelationAggregate("SalesOrderList", "SalesOrder", "sales_channel", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "MaxCostMinorOfSalesOrdersAs", alias, "SalesOrderList")
                    };
                    return this;
                }
                public SalesChannelRequest SumCostMinorOfSalesOrders()
                    => SumCostMinorOfSalesOrdersAs("sumOfCostMinorOfSalesOrders", new SalesOrderRequest());

                public SalesChannelRequest SumCostMinorOfSalesOrdersAs(string alias, SalesOrderRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("sum", "cost_minor", alias);
                    _query.RelationAggregate("SalesOrderList", "SalesOrder", "sales_channel", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SumCostMinorOfSalesOrdersAs", alias, "SalesOrderList")
                    };
                    return this;
                }
                public SalesChannelRequest AvgCostMinorOfSalesOrders()
                    => AvgCostMinorOfSalesOrdersAs("avgOfCostMinorOfSalesOrders", new SalesOrderRequest());

                public SalesChannelRequest AvgCostMinorOfSalesOrdersAs(string alias, SalesOrderRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("avg", "cost_minor", alias);
                    _query.RelationAggregate("SalesOrderList", "SalesOrder", "sales_channel", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "AvgCostMinorOfSalesOrdersAs", alias, "SalesOrderList")
                    };
                    return this;
                }
                public SalesChannelRequest StandardDeviationCostMinorOfSalesOrders()
                    => StandardDeviationCostMinorOfSalesOrdersAs("standardDeviationOfCostMinorOfSalesOrders", new SalesOrderRequest());

                public SalesChannelRequest StandardDeviationCostMinorOfSalesOrdersAs(string alias, SalesOrderRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("stddev", "cost_minor", alias);
                    _query.RelationAggregate("SalesOrderList", "SalesOrder", "sales_channel", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "StandardDeviationCostMinorOfSalesOrdersAs", alias, "SalesOrderList")
                    };
                    return this;
                }
                public SalesChannelRequest SquareRootOfPopulationStandardDeviationCostMinorOfSalesOrders()
                    => SquareRootOfPopulationStandardDeviationCostMinorOfSalesOrdersAs("squareRootOfPopulationStandardDeviationOfCostMinorOfSalesOrders", new SalesOrderRequest());

                public SalesChannelRequest SquareRootOfPopulationStandardDeviationCostMinorOfSalesOrdersAs(string alias, SalesOrderRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("stddev_pop", "cost_minor", alias);
                    _query.RelationAggregate("SalesOrderList", "SalesOrder", "sales_channel", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SquareRootOfPopulationStandardDeviationCostMinorOfSalesOrdersAs", alias, "SalesOrderList")
                    };
                    return this;
                }
                public SalesChannelRequest SampleVarianceCostMinorOfSalesOrders()
                    => SampleVarianceCostMinorOfSalesOrdersAs("sampleVarianceOfCostMinorOfSalesOrders", new SalesOrderRequest());

                public SalesChannelRequest SampleVarianceCostMinorOfSalesOrdersAs(string alias, SalesOrderRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("var_samp", "cost_minor", alias);
                    _query.RelationAggregate("SalesOrderList", "SalesOrder", "sales_channel", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SampleVarianceCostMinorOfSalesOrdersAs", alias, "SalesOrderList")
                    };
                    return this;
                }
                public SalesChannelRequest SamplePopulationVarianceCostMinorOfSalesOrders()
                    => SamplePopulationVarianceCostMinorOfSalesOrdersAs("samplePopulationVarianceOfCostMinorOfSalesOrders", new SalesOrderRequest());

                public SalesChannelRequest SamplePopulationVarianceCostMinorOfSalesOrdersAs(string alias, SalesOrderRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("var_pop", "cost_minor", alias);
                    _query.RelationAggregate("SalesOrderList", "SalesOrder", "sales_channel", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SamplePopulationVarianceCostMinorOfSalesOrdersAs", alias, "SalesOrderList")
                    };
                    return this;
                }
                public SalesChannelRequest StatsFromSalesOrders(SalesOrderRequest child)
                    => StatsFromSalesOrdersAs("refinements", child);

                public SalesChannelRequest StatsFromSalesOrdersAs(string alias, SalesOrderRequest child, bool singleResult = false)
                {
                    _query.StatsFrom("SalesOrderList", alias, child.GetQuery(), singleResult,
                        new QueryOperation("aggregate", "StatsFromSalesOrdersAs", alias, "SalesOrderList"));
                    return this;
                }
                public SalesChannelRequest FacetByRetailGroupAs(
                    string name, RetailGroupRequest request,
                    bool includeAllFacets = true)
                {
                    _query.Facets.Add(new FacetRequest(
                        name, global::Generated.Models.SalesChannel.__TeaqlFields.RETAIL_GROUP_PROPERTY_MEMBER, request.GetQuery(), includeAllFacets) {
                        Operation = new QueryOperation("facet", "FacetByRetailGroupAs", name, global::Generated.Models.SalesChannel.__TeaqlFields.RETAIL_GROUP_PROPERTY_QUERY)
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

        private async Task<Generated.Models.SalesChannel?> ExecuteForOneInternalAsync(UserContext context)
        {
            var entities = await ExecuteTypedListInternalAsync(context, true);
            return entities.Count == 0 ? null : entities[0];
        }

        private Task<SmartList<Generated.Models.SalesChannel>> ExecuteForListWithMetadataInternalAsync(UserContext context)
            => ExecuteTypedListInternalAsync(context, false);

        private async Task<SmartList<Generated.Models.SalesChannel>> ExecuteTypedListInternalAsync(UserContext context, bool limitOne)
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
            var entities = new SmartList<Generated.Models.SalesChannel>() {
                TotalCount = result.TotalCount, Aggregations = result.Aggregations,
                Summary = result.Summary, Facets = result.Facets
            };
            foreach (var row in result)
                entities.Add(Generated.Models.SalesChannel.FromRecord(row, new EntityRoot()));
            global::TeaQL.Runtime.EntityQueryProperties.CaptureList(entities, request.Query);
            return entities;
        }

        private IAsyncEnumerable<Generated.Models.SalesChannel> ExecuteForStreamInternalAsync(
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
                    Generated.Models.SalesChannel.FromRecord(row, new EntityRoot()), request.Query),
                chunkSize, cancellationToken);
        }

        private void EnsureIntent()
        {
            _ = new QueryIntent(_comment, _purpose);
        }

    }

    public sealed class ExecutableSalesChannelRequest
    {
        private readonly Func<UserContext, Task<QueryResult>> _executeForRows;
        private readonly Func<UserContext, Task<Generated.Models.SalesChannel?>> _executeForOne;
        private readonly Func<UserContext, Task<SmartList<Generated.Models.SalesChannel>>> _executeForList;
        private readonly Func<UserContext, int, CancellationToken, IAsyncEnumerable<Generated.Models.SalesChannel>> _executeForStream;
        private readonly Action<string> _comment;
        private readonly Action _ensureIntent;

        internal ExecutableSalesChannelRequest(
            Func<UserContext, Task<QueryResult>> executeForRows,
            Func<UserContext, Task<Generated.Models.SalesChannel?>> executeForOne,
            Func<UserContext, Task<SmartList<Generated.Models.SalesChannel>>> executeForList,
            Func<UserContext, int, CancellationToken, IAsyncEnumerable<Generated.Models.SalesChannel>> executeForStream,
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

        public ExecutableSalesChannelRequest Comment(string c)
        {
            _comment(c);
            return this;
        }

        public async Task<Generated.Models.SalesChannel> NewEntityAsync(UserContext context)
        {
            _ensureIntent();
            ArgumentNullException.ThrowIfNull(context);
            var identity = checked((long)await context.NextIdAsync("SalesChannel").ConfigureAwait(false));
            return context.InitializeEntity("SalesChannel", Generated.Models.SalesChannel.TeaqlNewWithReservedId(identity),
                entity => entity.TeaqlValidateReservedIdentity(identity));
        }
        public Task<QueryResult> ExecuteForRowsAsync(UserContext context)
            => _executeForRows(context);

        public Task<SmartList<Generated.Models.SalesChannel>> ExecuteForListAsync(UserContext context)
            => _executeForList(context);

        public IAsyncEnumerable<Generated.Models.SalesChannel> ExecuteForStreamAsync(
            UserContext context,
            int chunkSize = 1000,
            CancellationToken cancellationToken = default)
            => _executeForStream(context, chunkSize, cancellationToken);

        public Task<Generated.Models.SalesChannel?> ExecuteForOneAsync(
            UserContext context)
            => _executeForOne(context);
    }

}