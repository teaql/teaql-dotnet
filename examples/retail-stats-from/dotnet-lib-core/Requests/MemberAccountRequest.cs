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
    public class MemberAccountRequest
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

        public MemberAccountRequest()
        {
            _query = new SelectQuery("MemberAccount");
            _query.Project("id");
            _query.Project("version");
            _query.AndFilter(new FilterExpression { Operator = "gt", Field = "version", Expected = 0L });
        }

        public SelectQuery GetQuery() => _query;

        public MemberAccountRequest FilterByJson(string source, Action<DynamicSearchWarning>? warn = null)
        {
            var result = DynamicSearch.MergeGeneratedScalar(_query, source, GeneratedSearchModels.Models, warn);
            _query = result.Query;
            _dynamicSearchWarnings.AddRange(result.Warnings);
            return this;
        }

        public IReadOnlyList<DynamicSearchWarning> DynamicSearchWarnings => _dynamicSearchWarnings.ToArray();

        public MemberAccountRequest WithDeletedRows()
        {
            _query.Filters.RemoveAll(filter => filter.Field == "version" && filter.Operator == "gt");
            return this;
        }

        public MemberAccountRequest DeletedRowsOnly()
        {
            WithDeletedRows();
            _query.AndFilter(new FilterExpression { Operator = "lt", Field = "version", Expected = 0L });
            return this;
        }

        public MemberAccountRequest Comment(string c)
        {
            _query.Comment(c);
            _comment = c;
            return this;
        }

        public ExecutableMemberAccountRequest Purpose(string p)
        {
            p = QueryIntent.RequirePurpose(p);
            _query.Purpose(p);
            _purpose = p;
            return new ExecutableMemberAccountRequest(
                ExecuteForListInternalAsync,
                ExecuteForOneInternalAsync,
                ExecuteForListWithMetadataInternalAsync,
                ExecuteForStreamInternalAsync,
                c => Comment(c),
                EnsureIntent);
        }

        public MemberAccountRequest OptimizeForContinuousPageFetch()
        {
            _query.OptimizeForContinuousPageFetch();
            return this;
        }

        public MemberAccountRequest OptimizeForContinuousPageFetchWith(string namespaceName, int ttlSeconds)
        {
            _query.OptimizeForContinuousPageFetchWith(namespaceName, ttlSeconds);
            return this;
        }

        public MemberAccountRequest OptimizePaginationWithIdSet()
        {
            _query.OptimizePaginationWithIdSet();
            return this;
        }

        public MemberAccountRequest OptimizePaginationWithIdSet(string namespaceName, int ttlSeconds, int maxIds)
        {
            _query.OptimizePaginationWithIdSet(namespaceName, ttlSeconds, maxIds);
            return this;
        }

        public MemberAccountRequest TopNProbeParentThreshold(int threshold)
        {
            _query.TopNProbeParentThreshold(threshold);
            return this;
        }

        public MemberAccountRequest Limit(int n)
        {
            _query.Limit(n);
            return this;
        }

        public MemberAccountRequest Offset(int n)
        {
            _query.Offset(n);
            return this;
        }

        public MemberAccountRequest SelectSelfFields()
        {
            _query.Project(global::Generated.Models.MemberAccount.__TeaqlFields.ID_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.MemberAccount.__TeaqlFields.RETAIL_GROUP_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.MemberAccount.__TeaqlFields.MEMBER_CODE_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.MemberAccount.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.MemberAccount.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.MemberAccount.__TeaqlFields.VERSION_PROPERTY_QUERY);
            return this;
        }

                public MemberAccountRequest SelectId()
                {
                    _query.Project(global::Generated.Models.MemberAccount.__TeaqlFields.ID_PROPERTY_QUERY);
                    return this;
                }


                public MemberAccountRequest SelectMemberCode()
                {
                    _query.Project(global::Generated.Models.MemberAccount.__TeaqlFields.MEMBER_CODE_PROPERTY_QUERY);
                    return this;
                }

                public MemberAccountRequest SelectCreateTime()
                {
                    _query.Project(global::Generated.Models.MemberAccount.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY);
                    return this;
                }

                public MemberAccountRequest SelectUpdateTime()
                {
                    _query.Project(global::Generated.Models.MemberAccount.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY);
                    return this;
                }

                public MemberAccountRequest SelectVersion()
                {
                    _query.Project(global::Generated.Models.MemberAccount.__TeaqlFields.VERSION_PROPERTY_QUERY);
                    return this;
                }

                public MemberAccountRequest SelectRetailGroup()
                {
                    return SelectRetailGroupWith(new RetailGroupRequest());
                }

                public MemberAccountRequest SelectRetailGroupWith(RetailGroupRequest related)
                {
                    _query.Project(global::Generated.Models.MemberAccount.__TeaqlFields.RETAIL_GROUP_PROPERTY_QUERY);
                    _query.ForwardRelationQuery(global::Generated.Models.MemberAccount.__TeaqlFields.RETAIL_GROUP_PROPERTY_MEMBER, "RetailGroup", global::Generated.Models.MemberAccount.__TeaqlFields.RETAIL_GROUP_PROPERTY_QUERY, related.GetQuery());
                    _query.RelationLoads[^1] = _query.RelationLoads[^1] with {
                        Operation = new QueryOperation("relation", "SelectRetailGroupWith", Relation: global::Generated.Models.MemberAccount.__TeaqlFields.RETAIL_GROUP_PROPERTY_MEMBER)
                    };
                    return this;
                }
                public MemberAccountRequest WithRetailGroupMatching(RetailGroupRequest related)
                {
                    _query.AndFilter(Expr.InSubquery(global::Generated.Models.MemberAccount.__TeaqlFields.RETAIL_GROUP_PROPERTY_QUERY, GeneratedRuntimeModule.Module.Metadata.GetEntity("RetailGroup")!, related.GetQuery(), "id"));
                    return this;
                }

                public MemberAccountRequest WithoutRetailGroupMatching(RetailGroupRequest related)
                {
                    _query.AndFilter(Expr.NotInSubquery(global::Generated.Models.MemberAccount.__TeaqlFields.RETAIL_GROUP_PROPERTY_QUERY, GeneratedRuntimeModule.Module.Metadata.GetEntity("RetailGroup")!, related.GetQuery(), "id"));
                    return this;
                }

                public MemberAccountRequest WithIdIs(object val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.MemberAccount.__TeaqlFields.ID_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public MemberAccountRequest WithIdIsNot(object val)
                {
                    _query.AndFilter(Expr.Ne(global::Generated.Models.MemberAccount.__TeaqlFields.ID_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public MemberAccountRequest WithIdIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.MemberAccount.__TeaqlFields.ID_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public MemberAccountRequest WithIdNotIn(params object[] vals)
                {
                    _query.AndFilter(Expr.NotIn(global::Generated.Models.MemberAccount.__TeaqlFields.ID_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public MemberAccountRequest WithIdGreaterThan(object val)
                {
                    _query.AndFilter(Expr.Gt(global::Generated.Models.MemberAccount.__TeaqlFields.ID_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public MemberAccountRequest WithIdGreaterThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Gte(global::Generated.Models.MemberAccount.__TeaqlFields.ID_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public MemberAccountRequest WithIdLessThan(object val)
                {
                    _query.AndFilter(Expr.Lt(global::Generated.Models.MemberAccount.__TeaqlFields.ID_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public MemberAccountRequest WithIdLessThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Lte(global::Generated.Models.MemberAccount.__TeaqlFields.ID_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public MemberAccountRequest WithIdBetween(object lower, object upper)
                {
                    _query.AndFilter(Expr.Between(global::Generated.Models.MemberAccount.__TeaqlFields.ID_PROPERTY_QUERY, TeaqlQueryValue(lower), TeaqlQueryValue(upper)));
                    return this;
                }

                public MemberAccountRequest WithIdIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.MemberAccount.__TeaqlFields.ID_PROPERTY_QUERY));
                    return this;
                }

                public MemberAccountRequest WithIdIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.MemberAccount.__TeaqlFields.ID_PROPERTY_QUERY));
                    return this;
                }

                public MemberAccountRequest FilterByRetailGroup(object val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.MemberAccount.__TeaqlFields.RETAIL_GROUP_PROPERTY_QUERY, val));
                    return this;
                }

                public MemberAccountRequest FilterByRetailGroupIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.MemberAccount.__TeaqlFields.RETAIL_GROUP_PROPERTY_QUERY, vals));
                    return this;
                }

                public MemberAccountRequest WithRetailGroupIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.MemberAccount.__TeaqlFields.RETAIL_GROUP_PROPERTY_QUERY));
                    return this;
                }

                public MemberAccountRequest WithRetailGroupIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.MemberAccount.__TeaqlFields.RETAIL_GROUP_PROPERTY_QUERY));
                    return this;
                }

                public MemberAccountRequest WithMemberCodeContaining(string val)
                {
                    _query.AndFilter(Expr.Contain(global::Generated.Models.MemberAccount.__TeaqlFields.MEMBER_CODE_PROPERTY_QUERY, val));
                    return this;
                }

                public MemberAccountRequest WithMemberCodeIs(string val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.MemberAccount.__TeaqlFields.MEMBER_CODE_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }
                public MemberAccountRequest WithMemberCodeIsNot(object val)
                {
                    _query.AndFilter(Expr.Ne(global::Generated.Models.MemberAccount.__TeaqlFields.MEMBER_CODE_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public MemberAccountRequest WithMemberCodeIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.MemberAccount.__TeaqlFields.MEMBER_CODE_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public MemberAccountRequest WithMemberCodeNotIn(params object[] vals)
                {
                    _query.AndFilter(Expr.NotIn(global::Generated.Models.MemberAccount.__TeaqlFields.MEMBER_CODE_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public MemberAccountRequest WithMemberCodeGreaterThan(object val)
                {
                    _query.AndFilter(Expr.Gt(global::Generated.Models.MemberAccount.__TeaqlFields.MEMBER_CODE_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public MemberAccountRequest WithMemberCodeGreaterThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Gte(global::Generated.Models.MemberAccount.__TeaqlFields.MEMBER_CODE_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public MemberAccountRequest WithMemberCodeLessThan(object val)
                {
                    _query.AndFilter(Expr.Lt(global::Generated.Models.MemberAccount.__TeaqlFields.MEMBER_CODE_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public MemberAccountRequest WithMemberCodeLessThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Lte(global::Generated.Models.MemberAccount.__TeaqlFields.MEMBER_CODE_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public MemberAccountRequest WithMemberCodeBetween(object lower, object upper)
                {
                    _query.AndFilter(Expr.Between(global::Generated.Models.MemberAccount.__TeaqlFields.MEMBER_CODE_PROPERTY_QUERY, TeaqlQueryValue(lower), TeaqlQueryValue(upper)));
                    return this;
                }

                public MemberAccountRequest WithMemberCodeIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.MemberAccount.__TeaqlFields.MEMBER_CODE_PROPERTY_QUERY));
                    return this;
                }

                public MemberAccountRequest WithMemberCodeIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.MemberAccount.__TeaqlFields.MEMBER_CODE_PROPERTY_QUERY));
                    return this;
                }
                public MemberAccountRequest WithMemberCodeNotContaining(string val)
                {
                    _query.AndFilter(Expr.NotContain(global::Generated.Models.MemberAccount.__TeaqlFields.MEMBER_CODE_PROPERTY_QUERY, val));
                    return this;
                }

                public MemberAccountRequest WithMemberCodeStartingWith(string val)
                {
                    _query.AndFilter(Expr.BeginWith(global::Generated.Models.MemberAccount.__TeaqlFields.MEMBER_CODE_PROPERTY_QUERY, val));
                    return this;
                }

                public MemberAccountRequest WithMemberCodeNotStartingWith(string val)
                {
                    _query.AndFilter(Expr.NotBeginWith(global::Generated.Models.MemberAccount.__TeaqlFields.MEMBER_CODE_PROPERTY_QUERY, val));
                    return this;
                }

                public MemberAccountRequest WithMemberCodeEndingWith(string val)
                {
                    _query.AndFilter(Expr.EndWith(global::Generated.Models.MemberAccount.__TeaqlFields.MEMBER_CODE_PROPERTY_QUERY, val));
                    return this;
                }

                public MemberAccountRequest WithMemberCodeNotEndingWith(string val)
                {
                    _query.AndFilter(Expr.NotEndWith(global::Generated.Models.MemberAccount.__TeaqlFields.MEMBER_CODE_PROPERTY_QUERY, val));
                    return this;
                }

                public MemberAccountRequest WithMemberCodeSoundingLike(string val)
                {
                    _query.AndFilter(Expr.SoundLike(global::Generated.Models.MemberAccount.__TeaqlFields.MEMBER_CODE_PROPERTY_QUERY, val));
                    return this;
                }

                public MemberAccountRequest WithCreateTimeIs(object val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.MemberAccount.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public MemberAccountRequest WithCreateTimeIsNot(object val)
                {
                    _query.AndFilter(Expr.Ne(global::Generated.Models.MemberAccount.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public MemberAccountRequest WithCreateTimeIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.MemberAccount.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public MemberAccountRequest WithCreateTimeNotIn(params object[] vals)
                {
                    _query.AndFilter(Expr.NotIn(global::Generated.Models.MemberAccount.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public MemberAccountRequest WithCreateTimeGreaterThan(object val)
                {
                    _query.AndFilter(Expr.Gt(global::Generated.Models.MemberAccount.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public MemberAccountRequest WithCreateTimeGreaterThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Gte(global::Generated.Models.MemberAccount.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public MemberAccountRequest WithCreateTimeLessThan(object val)
                {
                    _query.AndFilter(Expr.Lt(global::Generated.Models.MemberAccount.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public MemberAccountRequest WithCreateTimeLessThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Lte(global::Generated.Models.MemberAccount.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public MemberAccountRequest WithCreateTimeBetween(object lower, object upper)
                {
                    _query.AndFilter(Expr.Between(global::Generated.Models.MemberAccount.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(lower), TeaqlQueryValue(upper)));
                    return this;
                }

                public MemberAccountRequest WithCreateTimeIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.MemberAccount.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY));
                    return this;
                }

                public MemberAccountRequest WithCreateTimeIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.MemberAccount.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY));
                    return this;
                }

                public MemberAccountRequest WithUpdateTimeIs(object val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.MemberAccount.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public MemberAccountRequest WithUpdateTimeIsNot(object val)
                {
                    _query.AndFilter(Expr.Ne(global::Generated.Models.MemberAccount.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public MemberAccountRequest WithUpdateTimeIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.MemberAccount.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public MemberAccountRequest WithUpdateTimeNotIn(params object[] vals)
                {
                    _query.AndFilter(Expr.NotIn(global::Generated.Models.MemberAccount.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public MemberAccountRequest WithUpdateTimeGreaterThan(object val)
                {
                    _query.AndFilter(Expr.Gt(global::Generated.Models.MemberAccount.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public MemberAccountRequest WithUpdateTimeGreaterThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Gte(global::Generated.Models.MemberAccount.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public MemberAccountRequest WithUpdateTimeLessThan(object val)
                {
                    _query.AndFilter(Expr.Lt(global::Generated.Models.MemberAccount.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public MemberAccountRequest WithUpdateTimeLessThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Lte(global::Generated.Models.MemberAccount.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public MemberAccountRequest WithUpdateTimeBetween(object lower, object upper)
                {
                    _query.AndFilter(Expr.Between(global::Generated.Models.MemberAccount.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(lower), TeaqlQueryValue(upper)));
                    return this;
                }

                public MemberAccountRequest WithUpdateTimeIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.MemberAccount.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY));
                    return this;
                }

                public MemberAccountRequest WithUpdateTimeIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.MemberAccount.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY));
                    return this;
                }

                public MemberAccountRequest WithVersionIs(object val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.MemberAccount.__TeaqlFields.VERSION_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public MemberAccountRequest WithVersionIsNot(object val)
                {
                    _query.AndFilter(Expr.Ne(global::Generated.Models.MemberAccount.__TeaqlFields.VERSION_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public MemberAccountRequest WithVersionIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.MemberAccount.__TeaqlFields.VERSION_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public MemberAccountRequest WithVersionNotIn(params object[] vals)
                {
                    _query.AndFilter(Expr.NotIn(global::Generated.Models.MemberAccount.__TeaqlFields.VERSION_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public MemberAccountRequest WithVersionGreaterThan(object val)
                {
                    _query.AndFilter(Expr.Gt(global::Generated.Models.MemberAccount.__TeaqlFields.VERSION_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public MemberAccountRequest WithVersionGreaterThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Gte(global::Generated.Models.MemberAccount.__TeaqlFields.VERSION_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public MemberAccountRequest WithVersionLessThan(object val)
                {
                    _query.AndFilter(Expr.Lt(global::Generated.Models.MemberAccount.__TeaqlFields.VERSION_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public MemberAccountRequest WithVersionLessThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Lte(global::Generated.Models.MemberAccount.__TeaqlFields.VERSION_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public MemberAccountRequest WithVersionBetween(object lower, object upper)
                {
                    _query.AndFilter(Expr.Between(global::Generated.Models.MemberAccount.__TeaqlFields.VERSION_PROPERTY_QUERY, TeaqlQueryValue(lower), TeaqlQueryValue(upper)));
                    return this;
                }

                public MemberAccountRequest WithVersionIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.MemberAccount.__TeaqlFields.VERSION_PROPERTY_QUERY));
                    return this;
                }

                public MemberAccountRequest WithVersionIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.MemberAccount.__TeaqlFields.VERSION_PROPERTY_QUERY));
                    return this;
                }

                public MemberAccountRequest OrderByIdAscending()
                {
                    _query.OrderBy(global::Generated.Models.MemberAccount.__TeaqlFields.ID_PROPERTY_QUERY, "asc");
                    return this;
                }

                public MemberAccountRequest OrderByIdDescending()
                {
                    _query.OrderBy(global::Generated.Models.MemberAccount.__TeaqlFields.ID_PROPERTY_QUERY, "desc");
                    return this;
                }


                public MemberAccountRequest OrderByMemberCodeAscending()
                {
                    _query.OrderBy(global::Generated.Models.MemberAccount.__TeaqlFields.MEMBER_CODE_PROPERTY_QUERY, "asc");
                    return this;
                }

                public MemberAccountRequest OrderByMemberCodeDescending()
                {
                    _query.OrderBy(global::Generated.Models.MemberAccount.__TeaqlFields.MEMBER_CODE_PROPERTY_QUERY, "desc");
                    return this;
                }

                public MemberAccountRequest OrderByCreateTimeAscending()
                {
                    _query.OrderBy(global::Generated.Models.MemberAccount.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, "asc");
                    return this;
                }

                public MemberAccountRequest OrderByCreateTimeDescending()
                {
                    _query.OrderBy(global::Generated.Models.MemberAccount.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, "desc");
                    return this;
                }

                public MemberAccountRequest OrderByUpdateTimeAscending()
                {
                    _query.OrderBy(global::Generated.Models.MemberAccount.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, "asc");
                    return this;
                }

                public MemberAccountRequest OrderByUpdateTimeDescending()
                {
                    _query.OrderBy(global::Generated.Models.MemberAccount.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, "desc");
                    return this;
                }

                public MemberAccountRequest OrderByVersionAscending()
                {
                    _query.OrderBy(global::Generated.Models.MemberAccount.__TeaqlFields.VERSION_PROPERTY_QUERY, "asc");
                    return this;
                }

                public MemberAccountRequest OrderByVersionDescending()
                {
                    _query.OrderBy(global::Generated.Models.MemberAccount.__TeaqlFields.VERSION_PROPERTY_QUERY, "desc");
                    return this;
                }


        public MemberAccountRequest Count()
        {
            return CountAs("count");
        }

        public MemberAccountRequest CountAs(string retName)
        {
            _countRequested = true;
            _query.Aggregate("Count", "id", retName);
            _query.PageCountOperation = new QueryOperation("count", "CountAs", retName);
            return this;
        }

                public MemberAccountRequest GroupById()
                {
                    _query.GroupBy(global::Generated.Models.MemberAccount.__TeaqlFields.ID_PROPERTY_QUERY);
                    return this;
                }

                public MemberAccountRequest GroupByIdAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.MemberAccount.__TeaqlFields.ID_PROPERTY_QUERY, retName);
                    return this;
                }
                public MemberAccountRequest GroupByRetailGroup()
                {
                    _query.GroupBy(global::Generated.Models.MemberAccount.__TeaqlFields.RETAIL_GROUP_PROPERTY_QUERY);
                    return this;
                }

                public MemberAccountRequest GroupByRetailGroupAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.MemberAccount.__TeaqlFields.RETAIL_GROUP_PROPERTY_QUERY, retName);
                    return this;
                }
                public MemberAccountRequest GroupByMemberCode()
                {
                    _query.GroupBy(global::Generated.Models.MemberAccount.__TeaqlFields.MEMBER_CODE_PROPERTY_QUERY);
                    return this;
                }

                public MemberAccountRequest GroupByMemberCodeAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.MemberAccount.__TeaqlFields.MEMBER_CODE_PROPERTY_QUERY, retName);
                    return this;
                }
                public MemberAccountRequest GroupByCreateTime()
                {
                    _query.GroupBy(global::Generated.Models.MemberAccount.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY);
                    return this;
                }

                public MemberAccountRequest GroupByCreateTimeAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.MemberAccount.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, retName);
                    return this;
                }
                public MemberAccountRequest GroupByUpdateTime()
                {
                    _query.GroupBy(global::Generated.Models.MemberAccount.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY);
                    return this;
                }

                public MemberAccountRequest GroupByUpdateTimeAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.MemberAccount.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, retName);
                    return this;
                }
                public MemberAccountRequest GroupByVersion()
                {
                    _query.GroupBy(global::Generated.Models.MemberAccount.__TeaqlFields.VERSION_PROPERTY_QUERY);
                    return this;
                }

                public MemberAccountRequest GroupByVersionAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.MemberAccount.__TeaqlFields.VERSION_PROPERTY_QUERY, retName);
                    return this;
                }
                public MemberAccountRequest SelectSalesOrderList()
                {
                    return SelectSalesOrderListWith(new SalesOrderRequest());
                }

                public MemberAccountRequest SelectSalesOrderListWith(SalesOrderRequest child)
                {
                    _query.RelationQuery("SalesOrderList", "SalesOrder", "member_account", true, child.GetQuery());
                    _query.RelationLoads[^1] = _query.RelationLoads[^1] with {
                        Operation = new QueryOperation("relation", "SelectSalesOrderListWith", Relation: "SalesOrderList")
                    };
                    return this;
                }
                public MemberAccountRequest HaveSalesOrders()
                    => WithSalesOrderListMatching(new SalesOrderRequest());

                public MemberAccountRequest HaveNoSalesOrders()
                    => WithoutSalesOrderListMatching(new SalesOrderRequest());

                public MemberAccountRequest WithSalesOrderListMatching(SalesOrderRequest child)
                {
                    _query.AndFilter(Expr.InSubquery("id", GeneratedRuntimeModule.Module.Metadata.GetEntity("SalesOrder")!, child.GetQuery(), "member_account"));
                    return this;
                }

                public MemberAccountRequest WithoutSalesOrderListMatching(SalesOrderRequest child)
                {
                    _query.AndFilter(Expr.NotInSubquery("id", GeneratedRuntimeModule.Module.Metadata.GetEntity("SalesOrder")!, child.GetQuery(), "member_account"));
                    return this;
                }
                public MemberAccountRequest CountSalesOrders()
                    => CountSalesOrdersAs("countSalesOrders");

                public MemberAccountRequest CountSalesOrdersAs(string alias)
                {
                    CountSalesOrdersWith(alias, new SalesOrderRequest());
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("count", "CountSalesOrdersAs", alias, "SalesOrderList")
                    };
                    return this;
                }

                public MemberAccountRequest CountSalesOrdersWith(string alias, SalesOrderRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.CountField("id", alias);
                    _query.RelationAggregate("SalesOrderList", "SalesOrder", "member_account", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("count", "CountSalesOrdersWith", alias, "SalesOrderList")
                    };
                    return this;
                }

                public MemberAccountRequest MinTotalMinorOfSalesOrders()
                    => MinTotalMinorOfSalesOrdersAs("minOfTotalMinorOfSalesOrders", new SalesOrderRequest());

                public MemberAccountRequest MinTotalMinorOfSalesOrdersAs(string alias, SalesOrderRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("min", "total_minor", alias);
                    _query.RelationAggregate("SalesOrderList", "SalesOrder", "member_account", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "MinTotalMinorOfSalesOrdersAs", alias, "SalesOrderList")
                    };
                    return this;
                }
                public MemberAccountRequest MaxTotalMinorOfSalesOrders()
                    => MaxTotalMinorOfSalesOrdersAs("maxOfTotalMinorOfSalesOrders", new SalesOrderRequest());

                public MemberAccountRequest MaxTotalMinorOfSalesOrdersAs(string alias, SalesOrderRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("max", "total_minor", alias);
                    _query.RelationAggregate("SalesOrderList", "SalesOrder", "member_account", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "MaxTotalMinorOfSalesOrdersAs", alias, "SalesOrderList")
                    };
                    return this;
                }
                public MemberAccountRequest SumTotalMinorOfSalesOrders()
                    => SumTotalMinorOfSalesOrdersAs("sumOfTotalMinorOfSalesOrders", new SalesOrderRequest());

                public MemberAccountRequest SumTotalMinorOfSalesOrdersAs(string alias, SalesOrderRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("sum", "total_minor", alias);
                    _query.RelationAggregate("SalesOrderList", "SalesOrder", "member_account", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SumTotalMinorOfSalesOrdersAs", alias, "SalesOrderList")
                    };
                    return this;
                }
                public MemberAccountRequest AvgTotalMinorOfSalesOrders()
                    => AvgTotalMinorOfSalesOrdersAs("avgOfTotalMinorOfSalesOrders", new SalesOrderRequest());

                public MemberAccountRequest AvgTotalMinorOfSalesOrdersAs(string alias, SalesOrderRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("avg", "total_minor", alias);
                    _query.RelationAggregate("SalesOrderList", "SalesOrder", "member_account", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "AvgTotalMinorOfSalesOrdersAs", alias, "SalesOrderList")
                    };
                    return this;
                }
                public MemberAccountRequest StandardDeviationTotalMinorOfSalesOrders()
                    => StandardDeviationTotalMinorOfSalesOrdersAs("standardDeviationOfTotalMinorOfSalesOrders", new SalesOrderRequest());

                public MemberAccountRequest StandardDeviationTotalMinorOfSalesOrdersAs(string alias, SalesOrderRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("stddev", "total_minor", alias);
                    _query.RelationAggregate("SalesOrderList", "SalesOrder", "member_account", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "StandardDeviationTotalMinorOfSalesOrdersAs", alias, "SalesOrderList")
                    };
                    return this;
                }
                public MemberAccountRequest SquareRootOfPopulationStandardDeviationTotalMinorOfSalesOrders()
                    => SquareRootOfPopulationStandardDeviationTotalMinorOfSalesOrdersAs("squareRootOfPopulationStandardDeviationOfTotalMinorOfSalesOrders", new SalesOrderRequest());

                public MemberAccountRequest SquareRootOfPopulationStandardDeviationTotalMinorOfSalesOrdersAs(string alias, SalesOrderRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("stddev_pop", "total_minor", alias);
                    _query.RelationAggregate("SalesOrderList", "SalesOrder", "member_account", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SquareRootOfPopulationStandardDeviationTotalMinorOfSalesOrdersAs", alias, "SalesOrderList")
                    };
                    return this;
                }
                public MemberAccountRequest SampleVarianceTotalMinorOfSalesOrders()
                    => SampleVarianceTotalMinorOfSalesOrdersAs("sampleVarianceOfTotalMinorOfSalesOrders", new SalesOrderRequest());

                public MemberAccountRequest SampleVarianceTotalMinorOfSalesOrdersAs(string alias, SalesOrderRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("var_samp", "total_minor", alias);
                    _query.RelationAggregate("SalesOrderList", "SalesOrder", "member_account", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SampleVarianceTotalMinorOfSalesOrdersAs", alias, "SalesOrderList")
                    };
                    return this;
                }
                public MemberAccountRequest SamplePopulationVarianceTotalMinorOfSalesOrders()
                    => SamplePopulationVarianceTotalMinorOfSalesOrdersAs("samplePopulationVarianceOfTotalMinorOfSalesOrders", new SalesOrderRequest());

                public MemberAccountRequest SamplePopulationVarianceTotalMinorOfSalesOrdersAs(string alias, SalesOrderRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("var_pop", "total_minor", alias);
                    _query.RelationAggregate("SalesOrderList", "SalesOrder", "member_account", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SamplePopulationVarianceTotalMinorOfSalesOrdersAs", alias, "SalesOrderList")
                    };
                    return this;
                }
                public MemberAccountRequest MinCostMinorOfSalesOrders()
                    => MinCostMinorOfSalesOrdersAs("minOfCostMinorOfSalesOrders", new SalesOrderRequest());

                public MemberAccountRequest MinCostMinorOfSalesOrdersAs(string alias, SalesOrderRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("min", "cost_minor", alias);
                    _query.RelationAggregate("SalesOrderList", "SalesOrder", "member_account", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "MinCostMinorOfSalesOrdersAs", alias, "SalesOrderList")
                    };
                    return this;
                }
                public MemberAccountRequest MaxCostMinorOfSalesOrders()
                    => MaxCostMinorOfSalesOrdersAs("maxOfCostMinorOfSalesOrders", new SalesOrderRequest());

                public MemberAccountRequest MaxCostMinorOfSalesOrdersAs(string alias, SalesOrderRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("max", "cost_minor", alias);
                    _query.RelationAggregate("SalesOrderList", "SalesOrder", "member_account", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "MaxCostMinorOfSalesOrdersAs", alias, "SalesOrderList")
                    };
                    return this;
                }
                public MemberAccountRequest SumCostMinorOfSalesOrders()
                    => SumCostMinorOfSalesOrdersAs("sumOfCostMinorOfSalesOrders", new SalesOrderRequest());

                public MemberAccountRequest SumCostMinorOfSalesOrdersAs(string alias, SalesOrderRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("sum", "cost_minor", alias);
                    _query.RelationAggregate("SalesOrderList", "SalesOrder", "member_account", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SumCostMinorOfSalesOrdersAs", alias, "SalesOrderList")
                    };
                    return this;
                }
                public MemberAccountRequest AvgCostMinorOfSalesOrders()
                    => AvgCostMinorOfSalesOrdersAs("avgOfCostMinorOfSalesOrders", new SalesOrderRequest());

                public MemberAccountRequest AvgCostMinorOfSalesOrdersAs(string alias, SalesOrderRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("avg", "cost_minor", alias);
                    _query.RelationAggregate("SalesOrderList", "SalesOrder", "member_account", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "AvgCostMinorOfSalesOrdersAs", alias, "SalesOrderList")
                    };
                    return this;
                }
                public MemberAccountRequest StandardDeviationCostMinorOfSalesOrders()
                    => StandardDeviationCostMinorOfSalesOrdersAs("standardDeviationOfCostMinorOfSalesOrders", new SalesOrderRequest());

                public MemberAccountRequest StandardDeviationCostMinorOfSalesOrdersAs(string alias, SalesOrderRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("stddev", "cost_minor", alias);
                    _query.RelationAggregate("SalesOrderList", "SalesOrder", "member_account", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "StandardDeviationCostMinorOfSalesOrdersAs", alias, "SalesOrderList")
                    };
                    return this;
                }
                public MemberAccountRequest SquareRootOfPopulationStandardDeviationCostMinorOfSalesOrders()
                    => SquareRootOfPopulationStandardDeviationCostMinorOfSalesOrdersAs("squareRootOfPopulationStandardDeviationOfCostMinorOfSalesOrders", new SalesOrderRequest());

                public MemberAccountRequest SquareRootOfPopulationStandardDeviationCostMinorOfSalesOrdersAs(string alias, SalesOrderRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("stddev_pop", "cost_minor", alias);
                    _query.RelationAggregate("SalesOrderList", "SalesOrder", "member_account", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SquareRootOfPopulationStandardDeviationCostMinorOfSalesOrdersAs", alias, "SalesOrderList")
                    };
                    return this;
                }
                public MemberAccountRequest SampleVarianceCostMinorOfSalesOrders()
                    => SampleVarianceCostMinorOfSalesOrdersAs("sampleVarianceOfCostMinorOfSalesOrders", new SalesOrderRequest());

                public MemberAccountRequest SampleVarianceCostMinorOfSalesOrdersAs(string alias, SalesOrderRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("var_samp", "cost_minor", alias);
                    _query.RelationAggregate("SalesOrderList", "SalesOrder", "member_account", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SampleVarianceCostMinorOfSalesOrdersAs", alias, "SalesOrderList")
                    };
                    return this;
                }
                public MemberAccountRequest SamplePopulationVarianceCostMinorOfSalesOrders()
                    => SamplePopulationVarianceCostMinorOfSalesOrdersAs("samplePopulationVarianceOfCostMinorOfSalesOrders", new SalesOrderRequest());

                public MemberAccountRequest SamplePopulationVarianceCostMinorOfSalesOrdersAs(string alias, SalesOrderRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("var_pop", "cost_minor", alias);
                    _query.RelationAggregate("SalesOrderList", "SalesOrder", "member_account", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SamplePopulationVarianceCostMinorOfSalesOrdersAs", alias, "SalesOrderList")
                    };
                    return this;
                }
                public MemberAccountRequest StatsFromSalesOrders(SalesOrderRequest child)
                    => StatsFromSalesOrdersAs("refinements", child);

                public MemberAccountRequest StatsFromSalesOrdersAs(string alias, SalesOrderRequest child, bool singleResult = false)
                {
                    _query.StatsFrom("SalesOrderList", alias, child.GetQuery(), singleResult,
                        new QueryOperation("aggregate", "StatsFromSalesOrdersAs", alias, "SalesOrderList"));
                    return this;
                }
                public MemberAccountRequest FacetByRetailGroupAs(
                    string name, RetailGroupRequest request,
                    bool includeAllFacets = true)
                {
                    _query.Facets.Add(new FacetRequest(
                        name, global::Generated.Models.MemberAccount.__TeaqlFields.RETAIL_GROUP_PROPERTY_MEMBER, request.GetQuery(), includeAllFacets) {
                        Operation = new QueryOperation("facet", "FacetByRetailGroupAs", name, global::Generated.Models.MemberAccount.__TeaqlFields.RETAIL_GROUP_PROPERTY_QUERY)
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

        private async Task<Generated.Models.MemberAccount?> ExecuteForOneInternalAsync(UserContext context)
        {
            var entities = await ExecuteTypedListInternalAsync(context, true);
            return entities.Count == 0 ? null : entities[0];
        }

        private Task<SmartList<Generated.Models.MemberAccount>> ExecuteForListWithMetadataInternalAsync(UserContext context)
            => ExecuteTypedListInternalAsync(context, false);

        private async Task<SmartList<Generated.Models.MemberAccount>> ExecuteTypedListInternalAsync(UserContext context, bool limitOne)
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
            var entities = new SmartList<Generated.Models.MemberAccount>() {
                TotalCount = result.TotalCount, Aggregations = result.Aggregations,
                Summary = result.Summary, Facets = result.Facets
            };
            foreach (var row in result)
                entities.Add(Generated.Models.MemberAccount.FromRecord(row, new EntityRoot()));
            global::TeaQL.Runtime.EntityQueryProperties.CaptureList(entities, request.Query);
            return entities;
        }

        private IAsyncEnumerable<Generated.Models.MemberAccount> ExecuteForStreamInternalAsync(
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
                    Generated.Models.MemberAccount.FromRecord(row, new EntityRoot()), request.Query),
                chunkSize, cancellationToken);
        }

        private void EnsureIntent()
        {
            _ = new QueryIntent(_comment, _purpose);
        }

    }

    public sealed class ExecutableMemberAccountRequest
    {
        private readonly Func<UserContext, Task<QueryResult>> _executeForRows;
        private readonly Func<UserContext, Task<Generated.Models.MemberAccount?>> _executeForOne;
        private readonly Func<UserContext, Task<SmartList<Generated.Models.MemberAccount>>> _executeForList;
        private readonly Func<UserContext, int, CancellationToken, IAsyncEnumerable<Generated.Models.MemberAccount>> _executeForStream;
        private readonly Action<string> _comment;
        private readonly Action _ensureIntent;

        internal ExecutableMemberAccountRequest(
            Func<UserContext, Task<QueryResult>> executeForRows,
            Func<UserContext, Task<Generated.Models.MemberAccount?>> executeForOne,
            Func<UserContext, Task<SmartList<Generated.Models.MemberAccount>>> executeForList,
            Func<UserContext, int, CancellationToken, IAsyncEnumerable<Generated.Models.MemberAccount>> executeForStream,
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

        public ExecutableMemberAccountRequest Comment(string c)
        {
            _comment(c);
            return this;
        }

        public async Task<Generated.Models.MemberAccount> NewEntityAsync(UserContext context)
        {
            _ensureIntent();
            ArgumentNullException.ThrowIfNull(context);
            var identity = checked((long)await context.NextIdAsync("MemberAccount").ConfigureAwait(false));
            return context.InitializeEntity("MemberAccount", Generated.Models.MemberAccount.TeaqlNewWithReservedId(identity),
                entity => entity.TeaqlValidateReservedIdentity(identity));
        }
        public Task<QueryResult> ExecuteForRowsAsync(UserContext context)
            => _executeForRows(context);

        public Task<SmartList<Generated.Models.MemberAccount>> ExecuteForListAsync(UserContext context)
            => _executeForList(context);

        public IAsyncEnumerable<Generated.Models.MemberAccount> ExecuteForStreamAsync(
            UserContext context,
            int chunkSize = 1000,
            CancellationToken cancellationToken = default)
            => _executeForStream(context, chunkSize, cancellationToken);

        public Task<Generated.Models.MemberAccount?> ExecuteForOneAsync(
            UserContext context)
            => _executeForOne(context);
    }

}