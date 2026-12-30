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
    public class SalesRegionRequest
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

        public SalesRegionRequest()
        {
            _query = new SelectQuery("SalesRegion");
            _query.Project("id");
            _query.Project("version");
            _query.AndFilter(new FilterExpression { Operator = "gt", Field = "version", Expected = 0L });
        }

        public SelectQuery GetQuery() => _query;

        public SalesRegionRequest FilterByJson(string source, Action<DynamicSearchWarning>? warn = null)
        {
            var result = DynamicSearch.MergeGeneratedScalar(_query, source, GeneratedSearchModels.Models, warn);
            _query = result.Query;
            _dynamicSearchWarnings.AddRange(result.Warnings);
            return this;
        }

        public IReadOnlyList<DynamicSearchWarning> DynamicSearchWarnings => _dynamicSearchWarnings.ToArray();

        public SalesRegionRequest WithDeletedRows()
        {
            _query.Filters.RemoveAll(filter => filter.Field == "version" && filter.Operator == "gt");
            return this;
        }

        public SalesRegionRequest DeletedRowsOnly()
        {
            WithDeletedRows();
            _query.AndFilter(new FilterExpression { Operator = "lt", Field = "version", Expected = 0L });
            return this;
        }

        public SalesRegionRequest Comment(string c)
        {
            _query.Comment(c);
            _comment = c;
            return this;
        }

        public ExecutableSalesRegionRequest Purpose(string p)
        {
            p = QueryIntent.RequirePurpose(p);
            _query.Purpose(p);
            _purpose = p;
            return new ExecutableSalesRegionRequest(
                ExecuteForListInternalAsync,
                ExecuteForOneInternalAsync,
                ExecuteForListWithMetadataInternalAsync,
                ExecuteForStreamInternalAsync,
                c => Comment(c),
                EnsureIntent);
        }

        public SalesRegionRequest OptimizeForContinuousPageFetch()
        {
            _query.OptimizeForContinuousPageFetch();
            return this;
        }

        public SalesRegionRequest OptimizeForContinuousPageFetchWith(string namespaceName, int ttlSeconds)
        {
            _query.OptimizeForContinuousPageFetchWith(namespaceName, ttlSeconds);
            return this;
        }

        public SalesRegionRequest OptimizePaginationWithIdSet()
        {
            _query.OptimizePaginationWithIdSet();
            return this;
        }

        public SalesRegionRequest OptimizePaginationWithIdSet(string namespaceName, int ttlSeconds, int maxIds)
        {
            _query.OptimizePaginationWithIdSet(namespaceName, ttlSeconds, maxIds);
            return this;
        }

        public SalesRegionRequest TopNProbeParentThreshold(int threshold)
        {
            _query.TopNProbeParentThreshold(threshold);
            return this;
        }

        public SalesRegionRequest Limit(int n)
        {
            _query.Limit(n);
            return this;
        }

        public SalesRegionRequest Offset(int n)
        {
            _query.Offset(n);
            return this;
        }

        public SalesRegionRequest SelectSelfFields()
        {
            _query.Project(global::Generated.Models.SalesRegion.__TeaqlFields.ID_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.SalesRegion.__TeaqlFields.RETAIL_GROUP_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.SalesRegion.__TeaqlFields.REGION_CODE_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.SalesRegion.__TeaqlFields.NAME_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.SalesRegion.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.SalesRegion.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.SalesRegion.__TeaqlFields.VERSION_PROPERTY_QUERY);
            return this;
        }

                public SalesRegionRequest SelectId()
                {
                    _query.Project(global::Generated.Models.SalesRegion.__TeaqlFields.ID_PROPERTY_QUERY);
                    return this;
                }


                public SalesRegionRequest SelectRegionCode()
                {
                    _query.Project(global::Generated.Models.SalesRegion.__TeaqlFields.REGION_CODE_PROPERTY_QUERY);
                    return this;
                }

                public SalesRegionRequest SelectName()
                {
                    _query.Project(global::Generated.Models.SalesRegion.__TeaqlFields.NAME_PROPERTY_QUERY);
                    return this;
                }

                public SalesRegionRequest SelectCreateTime()
                {
                    _query.Project(global::Generated.Models.SalesRegion.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY);
                    return this;
                }

                public SalesRegionRequest SelectUpdateTime()
                {
                    _query.Project(global::Generated.Models.SalesRegion.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY);
                    return this;
                }

                public SalesRegionRequest SelectVersion()
                {
                    _query.Project(global::Generated.Models.SalesRegion.__TeaqlFields.VERSION_PROPERTY_QUERY);
                    return this;
                }

                public SalesRegionRequest SelectRetailGroup()
                {
                    return SelectRetailGroupWith(new RetailGroupRequest());
                }

                public SalesRegionRequest SelectRetailGroupWith(RetailGroupRequest related)
                {
                    _query.Project(global::Generated.Models.SalesRegion.__TeaqlFields.RETAIL_GROUP_PROPERTY_QUERY);
                    _query.ForwardRelationQuery(global::Generated.Models.SalesRegion.__TeaqlFields.RETAIL_GROUP_PROPERTY_MEMBER, "RetailGroup", global::Generated.Models.SalesRegion.__TeaqlFields.RETAIL_GROUP_PROPERTY_QUERY, related.GetQuery());
                    _query.RelationLoads[^1] = _query.RelationLoads[^1] with {
                        Operation = new QueryOperation("relation", "SelectRetailGroupWith", Relation: global::Generated.Models.SalesRegion.__TeaqlFields.RETAIL_GROUP_PROPERTY_MEMBER)
                    };
                    return this;
                }
                public SalesRegionRequest WithRetailGroupMatching(RetailGroupRequest related)
                {
                    _query.AndFilter(Expr.InSubquery(global::Generated.Models.SalesRegion.__TeaqlFields.RETAIL_GROUP_PROPERTY_QUERY, GeneratedRuntimeModule.Module.Metadata.GetEntity("RetailGroup")!, related.GetQuery(), "id"));
                    return this;
                }

                public SalesRegionRequest WithoutRetailGroupMatching(RetailGroupRequest related)
                {
                    _query.AndFilter(Expr.NotInSubquery(global::Generated.Models.SalesRegion.__TeaqlFields.RETAIL_GROUP_PROPERTY_QUERY, GeneratedRuntimeModule.Module.Metadata.GetEntity("RetailGroup")!, related.GetQuery(), "id"));
                    return this;
                }

                public SalesRegionRequest WithIdIs(object val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.SalesRegion.__TeaqlFields.ID_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesRegionRequest WithIdIsNot(object val)
                {
                    _query.AndFilter(Expr.Ne(global::Generated.Models.SalesRegion.__TeaqlFields.ID_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesRegionRequest WithIdIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.SalesRegion.__TeaqlFields.ID_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public SalesRegionRequest WithIdNotIn(params object[] vals)
                {
                    _query.AndFilter(Expr.NotIn(global::Generated.Models.SalesRegion.__TeaqlFields.ID_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public SalesRegionRequest WithIdGreaterThan(object val)
                {
                    _query.AndFilter(Expr.Gt(global::Generated.Models.SalesRegion.__TeaqlFields.ID_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesRegionRequest WithIdGreaterThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Gte(global::Generated.Models.SalesRegion.__TeaqlFields.ID_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesRegionRequest WithIdLessThan(object val)
                {
                    _query.AndFilter(Expr.Lt(global::Generated.Models.SalesRegion.__TeaqlFields.ID_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesRegionRequest WithIdLessThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Lte(global::Generated.Models.SalesRegion.__TeaqlFields.ID_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesRegionRequest WithIdBetween(object lower, object upper)
                {
                    _query.AndFilter(Expr.Between(global::Generated.Models.SalesRegion.__TeaqlFields.ID_PROPERTY_QUERY, TeaqlQueryValue(lower), TeaqlQueryValue(upper)));
                    return this;
                }

                public SalesRegionRequest WithIdIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.SalesRegion.__TeaqlFields.ID_PROPERTY_QUERY));
                    return this;
                }

                public SalesRegionRequest WithIdIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.SalesRegion.__TeaqlFields.ID_PROPERTY_QUERY));
                    return this;
                }

                public SalesRegionRequest FilterByRetailGroup(object val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.SalesRegion.__TeaqlFields.RETAIL_GROUP_PROPERTY_QUERY, val));
                    return this;
                }

                public SalesRegionRequest FilterByRetailGroupIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.SalesRegion.__TeaqlFields.RETAIL_GROUP_PROPERTY_QUERY, vals));
                    return this;
                }

                public SalesRegionRequest WithRetailGroupIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.SalesRegion.__TeaqlFields.RETAIL_GROUP_PROPERTY_QUERY));
                    return this;
                }

                public SalesRegionRequest WithRetailGroupIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.SalesRegion.__TeaqlFields.RETAIL_GROUP_PROPERTY_QUERY));
                    return this;
                }

                public SalesRegionRequest WithRegionCodeContaining(string val)
                {
                    _query.AndFilter(Expr.Contain(global::Generated.Models.SalesRegion.__TeaqlFields.REGION_CODE_PROPERTY_QUERY, val));
                    return this;
                }

                public SalesRegionRequest WithRegionCodeIs(string val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.SalesRegion.__TeaqlFields.REGION_CODE_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }
                public SalesRegionRequest WithRegionCodeIsNot(object val)
                {
                    _query.AndFilter(Expr.Ne(global::Generated.Models.SalesRegion.__TeaqlFields.REGION_CODE_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesRegionRequest WithRegionCodeIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.SalesRegion.__TeaqlFields.REGION_CODE_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public SalesRegionRequest WithRegionCodeNotIn(params object[] vals)
                {
                    _query.AndFilter(Expr.NotIn(global::Generated.Models.SalesRegion.__TeaqlFields.REGION_CODE_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public SalesRegionRequest WithRegionCodeGreaterThan(object val)
                {
                    _query.AndFilter(Expr.Gt(global::Generated.Models.SalesRegion.__TeaqlFields.REGION_CODE_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesRegionRequest WithRegionCodeGreaterThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Gte(global::Generated.Models.SalesRegion.__TeaqlFields.REGION_CODE_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesRegionRequest WithRegionCodeLessThan(object val)
                {
                    _query.AndFilter(Expr.Lt(global::Generated.Models.SalesRegion.__TeaqlFields.REGION_CODE_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesRegionRequest WithRegionCodeLessThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Lte(global::Generated.Models.SalesRegion.__TeaqlFields.REGION_CODE_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesRegionRequest WithRegionCodeBetween(object lower, object upper)
                {
                    _query.AndFilter(Expr.Between(global::Generated.Models.SalesRegion.__TeaqlFields.REGION_CODE_PROPERTY_QUERY, TeaqlQueryValue(lower), TeaqlQueryValue(upper)));
                    return this;
                }

                public SalesRegionRequest WithRegionCodeIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.SalesRegion.__TeaqlFields.REGION_CODE_PROPERTY_QUERY));
                    return this;
                }

                public SalesRegionRequest WithRegionCodeIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.SalesRegion.__TeaqlFields.REGION_CODE_PROPERTY_QUERY));
                    return this;
                }
                public SalesRegionRequest WithRegionCodeNotContaining(string val)
                {
                    _query.AndFilter(Expr.NotContain(global::Generated.Models.SalesRegion.__TeaqlFields.REGION_CODE_PROPERTY_QUERY, val));
                    return this;
                }

                public SalesRegionRequest WithRegionCodeStartingWith(string val)
                {
                    _query.AndFilter(Expr.BeginWith(global::Generated.Models.SalesRegion.__TeaqlFields.REGION_CODE_PROPERTY_QUERY, val));
                    return this;
                }

                public SalesRegionRequest WithRegionCodeNotStartingWith(string val)
                {
                    _query.AndFilter(Expr.NotBeginWith(global::Generated.Models.SalesRegion.__TeaqlFields.REGION_CODE_PROPERTY_QUERY, val));
                    return this;
                }

                public SalesRegionRequest WithRegionCodeEndingWith(string val)
                {
                    _query.AndFilter(Expr.EndWith(global::Generated.Models.SalesRegion.__TeaqlFields.REGION_CODE_PROPERTY_QUERY, val));
                    return this;
                }

                public SalesRegionRequest WithRegionCodeNotEndingWith(string val)
                {
                    _query.AndFilter(Expr.NotEndWith(global::Generated.Models.SalesRegion.__TeaqlFields.REGION_CODE_PROPERTY_QUERY, val));
                    return this;
                }

                public SalesRegionRequest WithRegionCodeSoundingLike(string val)
                {
                    _query.AndFilter(Expr.SoundLike(global::Generated.Models.SalesRegion.__TeaqlFields.REGION_CODE_PROPERTY_QUERY, val));
                    return this;
                }

                public SalesRegionRequest WithNameContaining(string val)
                {
                    _query.AndFilter(Expr.Contain(global::Generated.Models.SalesRegion.__TeaqlFields.NAME_PROPERTY_QUERY, val));
                    return this;
                }

                public SalesRegionRequest WithNameIs(string val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.SalesRegion.__TeaqlFields.NAME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }
                public SalesRegionRequest WithNameIsNot(object val)
                {
                    _query.AndFilter(Expr.Ne(global::Generated.Models.SalesRegion.__TeaqlFields.NAME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesRegionRequest WithNameIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.SalesRegion.__TeaqlFields.NAME_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public SalesRegionRequest WithNameNotIn(params object[] vals)
                {
                    _query.AndFilter(Expr.NotIn(global::Generated.Models.SalesRegion.__TeaqlFields.NAME_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public SalesRegionRequest WithNameGreaterThan(object val)
                {
                    _query.AndFilter(Expr.Gt(global::Generated.Models.SalesRegion.__TeaqlFields.NAME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesRegionRequest WithNameGreaterThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Gte(global::Generated.Models.SalesRegion.__TeaqlFields.NAME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesRegionRequest WithNameLessThan(object val)
                {
                    _query.AndFilter(Expr.Lt(global::Generated.Models.SalesRegion.__TeaqlFields.NAME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesRegionRequest WithNameLessThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Lte(global::Generated.Models.SalesRegion.__TeaqlFields.NAME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesRegionRequest WithNameBetween(object lower, object upper)
                {
                    _query.AndFilter(Expr.Between(global::Generated.Models.SalesRegion.__TeaqlFields.NAME_PROPERTY_QUERY, TeaqlQueryValue(lower), TeaqlQueryValue(upper)));
                    return this;
                }

                public SalesRegionRequest WithNameIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.SalesRegion.__TeaqlFields.NAME_PROPERTY_QUERY));
                    return this;
                }

                public SalesRegionRequest WithNameIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.SalesRegion.__TeaqlFields.NAME_PROPERTY_QUERY));
                    return this;
                }
                public SalesRegionRequest WithNameNotContaining(string val)
                {
                    _query.AndFilter(Expr.NotContain(global::Generated.Models.SalesRegion.__TeaqlFields.NAME_PROPERTY_QUERY, val));
                    return this;
                }

                public SalesRegionRequest WithNameStartingWith(string val)
                {
                    _query.AndFilter(Expr.BeginWith(global::Generated.Models.SalesRegion.__TeaqlFields.NAME_PROPERTY_QUERY, val));
                    return this;
                }

                public SalesRegionRequest WithNameNotStartingWith(string val)
                {
                    _query.AndFilter(Expr.NotBeginWith(global::Generated.Models.SalesRegion.__TeaqlFields.NAME_PROPERTY_QUERY, val));
                    return this;
                }

                public SalesRegionRequest WithNameEndingWith(string val)
                {
                    _query.AndFilter(Expr.EndWith(global::Generated.Models.SalesRegion.__TeaqlFields.NAME_PROPERTY_QUERY, val));
                    return this;
                }

                public SalesRegionRequest WithNameNotEndingWith(string val)
                {
                    _query.AndFilter(Expr.NotEndWith(global::Generated.Models.SalesRegion.__TeaqlFields.NAME_PROPERTY_QUERY, val));
                    return this;
                }

                public SalesRegionRequest WithNameSoundingLike(string val)
                {
                    _query.AndFilter(Expr.SoundLike(global::Generated.Models.SalesRegion.__TeaqlFields.NAME_PROPERTY_QUERY, val));
                    return this;
                }

                public SalesRegionRequest WithCreateTimeIs(object val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.SalesRegion.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesRegionRequest WithCreateTimeIsNot(object val)
                {
                    _query.AndFilter(Expr.Ne(global::Generated.Models.SalesRegion.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesRegionRequest WithCreateTimeIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.SalesRegion.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public SalesRegionRequest WithCreateTimeNotIn(params object[] vals)
                {
                    _query.AndFilter(Expr.NotIn(global::Generated.Models.SalesRegion.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public SalesRegionRequest WithCreateTimeGreaterThan(object val)
                {
                    _query.AndFilter(Expr.Gt(global::Generated.Models.SalesRegion.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesRegionRequest WithCreateTimeGreaterThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Gte(global::Generated.Models.SalesRegion.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesRegionRequest WithCreateTimeLessThan(object val)
                {
                    _query.AndFilter(Expr.Lt(global::Generated.Models.SalesRegion.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesRegionRequest WithCreateTimeLessThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Lte(global::Generated.Models.SalesRegion.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesRegionRequest WithCreateTimeBetween(object lower, object upper)
                {
                    _query.AndFilter(Expr.Between(global::Generated.Models.SalesRegion.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(lower), TeaqlQueryValue(upper)));
                    return this;
                }

                public SalesRegionRequest WithCreateTimeIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.SalesRegion.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY));
                    return this;
                }

                public SalesRegionRequest WithCreateTimeIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.SalesRegion.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY));
                    return this;
                }

                public SalesRegionRequest WithUpdateTimeIs(object val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.SalesRegion.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesRegionRequest WithUpdateTimeIsNot(object val)
                {
                    _query.AndFilter(Expr.Ne(global::Generated.Models.SalesRegion.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesRegionRequest WithUpdateTimeIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.SalesRegion.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public SalesRegionRequest WithUpdateTimeNotIn(params object[] vals)
                {
                    _query.AndFilter(Expr.NotIn(global::Generated.Models.SalesRegion.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public SalesRegionRequest WithUpdateTimeGreaterThan(object val)
                {
                    _query.AndFilter(Expr.Gt(global::Generated.Models.SalesRegion.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesRegionRequest WithUpdateTimeGreaterThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Gte(global::Generated.Models.SalesRegion.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesRegionRequest WithUpdateTimeLessThan(object val)
                {
                    _query.AndFilter(Expr.Lt(global::Generated.Models.SalesRegion.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesRegionRequest WithUpdateTimeLessThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Lte(global::Generated.Models.SalesRegion.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesRegionRequest WithUpdateTimeBetween(object lower, object upper)
                {
                    _query.AndFilter(Expr.Between(global::Generated.Models.SalesRegion.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(lower), TeaqlQueryValue(upper)));
                    return this;
                }

                public SalesRegionRequest WithUpdateTimeIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.SalesRegion.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY));
                    return this;
                }

                public SalesRegionRequest WithUpdateTimeIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.SalesRegion.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY));
                    return this;
                }

                public SalesRegionRequest WithVersionIs(object val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.SalesRegion.__TeaqlFields.VERSION_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesRegionRequest WithVersionIsNot(object val)
                {
                    _query.AndFilter(Expr.Ne(global::Generated.Models.SalesRegion.__TeaqlFields.VERSION_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesRegionRequest WithVersionIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.SalesRegion.__TeaqlFields.VERSION_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public SalesRegionRequest WithVersionNotIn(params object[] vals)
                {
                    _query.AndFilter(Expr.NotIn(global::Generated.Models.SalesRegion.__TeaqlFields.VERSION_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public SalesRegionRequest WithVersionGreaterThan(object val)
                {
                    _query.AndFilter(Expr.Gt(global::Generated.Models.SalesRegion.__TeaqlFields.VERSION_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesRegionRequest WithVersionGreaterThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Gte(global::Generated.Models.SalesRegion.__TeaqlFields.VERSION_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesRegionRequest WithVersionLessThan(object val)
                {
                    _query.AndFilter(Expr.Lt(global::Generated.Models.SalesRegion.__TeaqlFields.VERSION_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesRegionRequest WithVersionLessThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Lte(global::Generated.Models.SalesRegion.__TeaqlFields.VERSION_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public SalesRegionRequest WithVersionBetween(object lower, object upper)
                {
                    _query.AndFilter(Expr.Between(global::Generated.Models.SalesRegion.__TeaqlFields.VERSION_PROPERTY_QUERY, TeaqlQueryValue(lower), TeaqlQueryValue(upper)));
                    return this;
                }

                public SalesRegionRequest WithVersionIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.SalesRegion.__TeaqlFields.VERSION_PROPERTY_QUERY));
                    return this;
                }

                public SalesRegionRequest WithVersionIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.SalesRegion.__TeaqlFields.VERSION_PROPERTY_QUERY));
                    return this;
                }

                public SalesRegionRequest OrderByIdAscending()
                {
                    _query.OrderBy(global::Generated.Models.SalesRegion.__TeaqlFields.ID_PROPERTY_QUERY, "asc");
                    return this;
                }

                public SalesRegionRequest OrderByIdDescending()
                {
                    _query.OrderBy(global::Generated.Models.SalesRegion.__TeaqlFields.ID_PROPERTY_QUERY, "desc");
                    return this;
                }


                public SalesRegionRequest OrderByRegionCodeAscending()
                {
                    _query.OrderBy(global::Generated.Models.SalesRegion.__TeaqlFields.REGION_CODE_PROPERTY_QUERY, "asc");
                    return this;
                }

                public SalesRegionRequest OrderByRegionCodeDescending()
                {
                    _query.OrderBy(global::Generated.Models.SalesRegion.__TeaqlFields.REGION_CODE_PROPERTY_QUERY, "desc");
                    return this;
                }

                public SalesRegionRequest OrderByNameAscending()
                {
                    _query.OrderBy(global::Generated.Models.SalesRegion.__TeaqlFields.NAME_PROPERTY_QUERY, "asc");
                    return this;
                }

                public SalesRegionRequest OrderByNameDescending()
                {
                    _query.OrderBy(global::Generated.Models.SalesRegion.__TeaqlFields.NAME_PROPERTY_QUERY, "desc");
                    return this;
                }

                public SalesRegionRequest OrderByCreateTimeAscending()
                {
                    _query.OrderBy(global::Generated.Models.SalesRegion.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, "asc");
                    return this;
                }

                public SalesRegionRequest OrderByCreateTimeDescending()
                {
                    _query.OrderBy(global::Generated.Models.SalesRegion.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, "desc");
                    return this;
                }

                public SalesRegionRequest OrderByUpdateTimeAscending()
                {
                    _query.OrderBy(global::Generated.Models.SalesRegion.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, "asc");
                    return this;
                }

                public SalesRegionRequest OrderByUpdateTimeDescending()
                {
                    _query.OrderBy(global::Generated.Models.SalesRegion.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, "desc");
                    return this;
                }

                public SalesRegionRequest OrderByVersionAscending()
                {
                    _query.OrderBy(global::Generated.Models.SalesRegion.__TeaqlFields.VERSION_PROPERTY_QUERY, "asc");
                    return this;
                }

                public SalesRegionRequest OrderByVersionDescending()
                {
                    _query.OrderBy(global::Generated.Models.SalesRegion.__TeaqlFields.VERSION_PROPERTY_QUERY, "desc");
                    return this;
                }


        public SalesRegionRequest Count()
        {
            return CountAs("count");
        }

        public SalesRegionRequest CountAs(string retName)
        {
            _countRequested = true;
            _query.Aggregate("Count", "id", retName);
            _query.PageCountOperation = new QueryOperation("count", "CountAs", retName);
            return this;
        }

                public SalesRegionRequest GroupById()
                {
                    _query.GroupBy(global::Generated.Models.SalesRegion.__TeaqlFields.ID_PROPERTY_QUERY);
                    return this;
                }

                public SalesRegionRequest GroupByIdAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.SalesRegion.__TeaqlFields.ID_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesRegionRequest GroupByRetailGroup()
                {
                    _query.GroupBy(global::Generated.Models.SalesRegion.__TeaqlFields.RETAIL_GROUP_PROPERTY_QUERY);
                    return this;
                }

                public SalesRegionRequest GroupByRetailGroupAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.SalesRegion.__TeaqlFields.RETAIL_GROUP_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesRegionRequest GroupByRegionCode()
                {
                    _query.GroupBy(global::Generated.Models.SalesRegion.__TeaqlFields.REGION_CODE_PROPERTY_QUERY);
                    return this;
                }

                public SalesRegionRequest GroupByRegionCodeAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.SalesRegion.__TeaqlFields.REGION_CODE_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesRegionRequest GroupByName()
                {
                    _query.GroupBy(global::Generated.Models.SalesRegion.__TeaqlFields.NAME_PROPERTY_QUERY);
                    return this;
                }

                public SalesRegionRequest GroupByNameAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.SalesRegion.__TeaqlFields.NAME_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesRegionRequest GroupByCreateTime()
                {
                    _query.GroupBy(global::Generated.Models.SalesRegion.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY);
                    return this;
                }

                public SalesRegionRequest GroupByCreateTimeAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.SalesRegion.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesRegionRequest GroupByUpdateTime()
                {
                    _query.GroupBy(global::Generated.Models.SalesRegion.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY);
                    return this;
                }

                public SalesRegionRequest GroupByUpdateTimeAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.SalesRegion.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesRegionRequest GroupByVersion()
                {
                    _query.GroupBy(global::Generated.Models.SalesRegion.__TeaqlFields.VERSION_PROPERTY_QUERY);
                    return this;
                }

                public SalesRegionRequest GroupByVersionAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.SalesRegion.__TeaqlFields.VERSION_PROPERTY_QUERY, retName);
                    return this;
                }
                public SalesRegionRequest SelectRetailStoreList()
                {
                    return SelectRetailStoreListWith(new RetailStoreRequest());
                }

                public SalesRegionRequest SelectRetailStoreListWith(RetailStoreRequest child)
                {
                    _query.RelationQuery("RetailStoreList", "RetailStore", "sales_region", true, child.GetQuery());
                    _query.RelationLoads[^1] = _query.RelationLoads[^1] with {
                        Operation = new QueryOperation("relation", "SelectRetailStoreListWith", Relation: "RetailStoreList")
                    };
                    return this;
                }
                public SalesRegionRequest HaveRetailStores()
                    => WithRetailStoreListMatching(new RetailStoreRequest());

                public SalesRegionRequest HaveNoRetailStores()
                    => WithoutRetailStoreListMatching(new RetailStoreRequest());

                public SalesRegionRequest WithRetailStoreListMatching(RetailStoreRequest child)
                {
                    _query.AndFilter(Expr.InSubquery("id", GeneratedRuntimeModule.Module.Metadata.GetEntity("RetailStore")!, child.GetQuery(), "sales_region"));
                    return this;
                }

                public SalesRegionRequest WithoutRetailStoreListMatching(RetailStoreRequest child)
                {
                    _query.AndFilter(Expr.NotInSubquery("id", GeneratedRuntimeModule.Module.Metadata.GetEntity("RetailStore")!, child.GetQuery(), "sales_region"));
                    return this;
                }
                public SalesRegionRequest CountRetailStores()
                    => CountRetailStoresAs("countRetailStores");

                public SalesRegionRequest CountRetailStoresAs(string alias)
                {
                    CountRetailStoresWith(alias, new RetailStoreRequest());
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("count", "CountRetailStoresAs", alias, "RetailStoreList")
                    };
                    return this;
                }

                public SalesRegionRequest CountRetailStoresWith(string alias, RetailStoreRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.CountField("id", alias);
                    _query.RelationAggregate("RetailStoreList", "RetailStore", "sales_region", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("count", "CountRetailStoresWith", alias, "RetailStoreList")
                    };
                    return this;
                }

                public SalesRegionRequest MinFloorSqmOfRetailStores()
                    => MinFloorSqmOfRetailStoresAs("minOfFloorSqmOfRetailStores", new RetailStoreRequest());

                public SalesRegionRequest MinFloorSqmOfRetailStoresAs(string alias, RetailStoreRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("min", "floor_sqm", alias);
                    _query.RelationAggregate("RetailStoreList", "RetailStore", "sales_region", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "MinFloorSqmOfRetailStoresAs", alias, "RetailStoreList")
                    };
                    return this;
                }
                public SalesRegionRequest MaxFloorSqmOfRetailStores()
                    => MaxFloorSqmOfRetailStoresAs("maxOfFloorSqmOfRetailStores", new RetailStoreRequest());

                public SalesRegionRequest MaxFloorSqmOfRetailStoresAs(string alias, RetailStoreRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("max", "floor_sqm", alias);
                    _query.RelationAggregate("RetailStoreList", "RetailStore", "sales_region", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "MaxFloorSqmOfRetailStoresAs", alias, "RetailStoreList")
                    };
                    return this;
                }
                public SalesRegionRequest SumFloorSqmOfRetailStores()
                    => SumFloorSqmOfRetailStoresAs("sumOfFloorSqmOfRetailStores", new RetailStoreRequest());

                public SalesRegionRequest SumFloorSqmOfRetailStoresAs(string alias, RetailStoreRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("sum", "floor_sqm", alias);
                    _query.RelationAggregate("RetailStoreList", "RetailStore", "sales_region", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SumFloorSqmOfRetailStoresAs", alias, "RetailStoreList")
                    };
                    return this;
                }
                public SalesRegionRequest AvgFloorSqmOfRetailStores()
                    => AvgFloorSqmOfRetailStoresAs("avgOfFloorSqmOfRetailStores", new RetailStoreRequest());

                public SalesRegionRequest AvgFloorSqmOfRetailStoresAs(string alias, RetailStoreRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("avg", "floor_sqm", alias);
                    _query.RelationAggregate("RetailStoreList", "RetailStore", "sales_region", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "AvgFloorSqmOfRetailStoresAs", alias, "RetailStoreList")
                    };
                    return this;
                }
                public SalesRegionRequest StandardDeviationFloorSqmOfRetailStores()
                    => StandardDeviationFloorSqmOfRetailStoresAs("standardDeviationOfFloorSqmOfRetailStores", new RetailStoreRequest());

                public SalesRegionRequest StandardDeviationFloorSqmOfRetailStoresAs(string alias, RetailStoreRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("stddev", "floor_sqm", alias);
                    _query.RelationAggregate("RetailStoreList", "RetailStore", "sales_region", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "StandardDeviationFloorSqmOfRetailStoresAs", alias, "RetailStoreList")
                    };
                    return this;
                }
                public SalesRegionRequest SquareRootOfPopulationStandardDeviationFloorSqmOfRetailStores()
                    => SquareRootOfPopulationStandardDeviationFloorSqmOfRetailStoresAs("squareRootOfPopulationStandardDeviationOfFloorSqmOfRetailStores", new RetailStoreRequest());

                public SalesRegionRequest SquareRootOfPopulationStandardDeviationFloorSqmOfRetailStoresAs(string alias, RetailStoreRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("stddev_pop", "floor_sqm", alias);
                    _query.RelationAggregate("RetailStoreList", "RetailStore", "sales_region", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SquareRootOfPopulationStandardDeviationFloorSqmOfRetailStoresAs", alias, "RetailStoreList")
                    };
                    return this;
                }
                public SalesRegionRequest SampleVarianceFloorSqmOfRetailStores()
                    => SampleVarianceFloorSqmOfRetailStoresAs("sampleVarianceOfFloorSqmOfRetailStores", new RetailStoreRequest());

                public SalesRegionRequest SampleVarianceFloorSqmOfRetailStoresAs(string alias, RetailStoreRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("var_samp", "floor_sqm", alias);
                    _query.RelationAggregate("RetailStoreList", "RetailStore", "sales_region", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SampleVarianceFloorSqmOfRetailStoresAs", alias, "RetailStoreList")
                    };
                    return this;
                }
                public SalesRegionRequest SamplePopulationVarianceFloorSqmOfRetailStores()
                    => SamplePopulationVarianceFloorSqmOfRetailStoresAs("samplePopulationVarianceOfFloorSqmOfRetailStores", new RetailStoreRequest());

                public SalesRegionRequest SamplePopulationVarianceFloorSqmOfRetailStoresAs(string alias, RetailStoreRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("var_pop", "floor_sqm", alias);
                    _query.RelationAggregate("RetailStoreList", "RetailStore", "sales_region", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SamplePopulationVarianceFloorSqmOfRetailStoresAs", alias, "RetailStoreList")
                    };
                    return this;
                }
                public SalesRegionRequest StatsFromRetailStores(RetailStoreRequest child)
                    => StatsFromRetailStoresAs("refinements", child);

                public SalesRegionRequest StatsFromRetailStoresAs(string alias, RetailStoreRequest child, bool singleResult = false)
                {
                    _query.StatsFrom("RetailStoreList", alias, child.GetQuery(), singleResult,
                        new QueryOperation("aggregate", "StatsFromRetailStoresAs", alias, "RetailStoreList"));
                    return this;
                }
                public SalesRegionRequest FacetByRetailGroupAs(
                    string name, RetailGroupRequest request,
                    bool includeAllFacets = true)
                {
                    _query.Facets.Add(new FacetRequest(
                        name, global::Generated.Models.SalesRegion.__TeaqlFields.RETAIL_GROUP_PROPERTY_MEMBER, request.GetQuery(), includeAllFacets) {
                        Operation = new QueryOperation("facet", "FacetByRetailGroupAs", name, global::Generated.Models.SalesRegion.__TeaqlFields.RETAIL_GROUP_PROPERTY_QUERY)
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

        private async Task<Generated.Models.SalesRegion?> ExecuteForOneInternalAsync(UserContext context)
        {
            var entities = await ExecuteTypedListInternalAsync(context, true);
            return entities.Count == 0 ? null : entities[0];
        }

        private Task<SmartList<Generated.Models.SalesRegion>> ExecuteForListWithMetadataInternalAsync(UserContext context)
            => ExecuteTypedListInternalAsync(context, false);

        private async Task<SmartList<Generated.Models.SalesRegion>> ExecuteTypedListInternalAsync(UserContext context, bool limitOne)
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
            var entities = new SmartList<Generated.Models.SalesRegion>() {
                TotalCount = result.TotalCount, Aggregations = result.Aggregations,
                Summary = result.Summary, Facets = result.Facets
            };
            foreach (var row in result)
                entities.Add(Generated.Models.SalesRegion.FromRecord(row, new EntityRoot()));
            global::TeaQL.Runtime.EntityQueryProperties.CaptureList(entities, request.Query);
            return entities;
        }

        private IAsyncEnumerable<Generated.Models.SalesRegion> ExecuteForStreamInternalAsync(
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
                    Generated.Models.SalesRegion.FromRecord(row, new EntityRoot()), request.Query),
                chunkSize, cancellationToken);
        }

        private void EnsureIntent()
        {
            _ = new QueryIntent(_comment, _purpose);
        }

    }

    public sealed class ExecutableSalesRegionRequest
    {
        private readonly Func<UserContext, Task<QueryResult>> _executeForRows;
        private readonly Func<UserContext, Task<Generated.Models.SalesRegion?>> _executeForOne;
        private readonly Func<UserContext, Task<SmartList<Generated.Models.SalesRegion>>> _executeForList;
        private readonly Func<UserContext, int, CancellationToken, IAsyncEnumerable<Generated.Models.SalesRegion>> _executeForStream;
        private readonly Action<string> _comment;
        private readonly Action _ensureIntent;

        internal ExecutableSalesRegionRequest(
            Func<UserContext, Task<QueryResult>> executeForRows,
            Func<UserContext, Task<Generated.Models.SalesRegion?>> executeForOne,
            Func<UserContext, Task<SmartList<Generated.Models.SalesRegion>>> executeForList,
            Func<UserContext, int, CancellationToken, IAsyncEnumerable<Generated.Models.SalesRegion>> executeForStream,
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

        public ExecutableSalesRegionRequest Comment(string c)
        {
            _comment(c);
            return this;
        }

        public async Task<Generated.Models.SalesRegion> NewEntityAsync(UserContext context)
        {
            _ensureIntent();
            ArgumentNullException.ThrowIfNull(context);
            var identity = checked((long)await context.NextIdAsync("SalesRegion").ConfigureAwait(false));
            return context.InitializeEntity("SalesRegion", Generated.Models.SalesRegion.TeaqlNewWithReservedId(identity),
                entity => entity.TeaqlValidateReservedIdentity(identity));
        }
        public Task<QueryResult> ExecuteForRowsAsync(UserContext context)
            => _executeForRows(context);

        public Task<SmartList<Generated.Models.SalesRegion>> ExecuteForListAsync(UserContext context)
            => _executeForList(context);

        public IAsyncEnumerable<Generated.Models.SalesRegion> ExecuteForStreamAsync(
            UserContext context,
            int chunkSize = 1000,
            CancellationToken cancellationToken = default)
            => _executeForStream(context, chunkSize, cancellationToken);

        public Task<Generated.Models.SalesRegion?> ExecuteForOneAsync(
            UserContext context)
            => _executeForOne(context);
    }

}