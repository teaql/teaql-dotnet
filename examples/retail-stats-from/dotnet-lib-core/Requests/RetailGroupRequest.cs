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
    public class RetailGroupRequest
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

        public RetailGroupRequest()
        {
            _query = new SelectQuery("RetailGroup");
            _query.Project("id");
            _query.Project("version");
            _query.AndFilter(new FilterExpression { Operator = "gt", Field = "version", Expected = 0L });
        }

        public SelectQuery GetQuery() => _query;

        public RetailGroupRequest FilterByJson(string source, Action<DynamicSearchWarning>? warn = null)
        {
            var result = DynamicSearch.MergeGeneratedScalar(_query, source, GeneratedSearchModels.Models, warn);
            _query = result.Query;
            _dynamicSearchWarnings.AddRange(result.Warnings);
            return this;
        }

        public IReadOnlyList<DynamicSearchWarning> DynamicSearchWarnings => _dynamicSearchWarnings.ToArray();

        public RetailGroupRequest WithDeletedRows()
        {
            _query.Filters.RemoveAll(filter => filter.Field == "version" && filter.Operator == "gt");
            return this;
        }

        public RetailGroupRequest DeletedRowsOnly()
        {
            WithDeletedRows();
            _query.AndFilter(new FilterExpression { Operator = "lt", Field = "version", Expected = 0L });
            return this;
        }

        public RetailGroupRequest Comment(string c)
        {
            _query.Comment(c);
            _comment = c;
            return this;
        }

        public ExecutableRetailGroupRequest Purpose(string p)
        {
            p = QueryIntent.RequirePurpose(p);
            _query.Purpose(p);
            _purpose = p;
            return new ExecutableRetailGroupRequest(
                ExecuteForListInternalAsync,
                ExecuteForOneInternalAsync,
                ExecuteForListWithMetadataInternalAsync,
                ExecuteForStreamInternalAsync,
                c => Comment(c),
                EnsureIntent);
        }

        public RetailGroupRequest OptimizeForContinuousPageFetch()
        {
            _query.OptimizeForContinuousPageFetch();
            return this;
        }

        public RetailGroupRequest OptimizeForContinuousPageFetchWith(string namespaceName, int ttlSeconds)
        {
            _query.OptimizeForContinuousPageFetchWith(namespaceName, ttlSeconds);
            return this;
        }

        public RetailGroupRequest OptimizePaginationWithIdSet()
        {
            _query.OptimizePaginationWithIdSet();
            return this;
        }

        public RetailGroupRequest OptimizePaginationWithIdSet(string namespaceName, int ttlSeconds, int maxIds)
        {
            _query.OptimizePaginationWithIdSet(namespaceName, ttlSeconds, maxIds);
            return this;
        }

        public RetailGroupRequest TopNProbeParentThreshold(int threshold)
        {
            _query.TopNProbeParentThreshold(threshold);
            return this;
        }

        public RetailGroupRequest Limit(int n)
        {
            _query.Limit(n);
            return this;
        }

        public RetailGroupRequest Offset(int n)
        {
            _query.Offset(n);
            return this;
        }

        public RetailGroupRequest SelectSelfFields()
        {
            _query.Project(global::Generated.Models.RetailGroup.__TeaqlFields.ID_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.RetailGroup.__TeaqlFields.NAME_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.RetailGroup.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.RetailGroup.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.RetailGroup.__TeaqlFields.VERSION_PROPERTY_QUERY);
            return this;
        }

                public RetailGroupRequest SelectId()
                {
                    _query.Project(global::Generated.Models.RetailGroup.__TeaqlFields.ID_PROPERTY_QUERY);
                    return this;
                }

                public RetailGroupRequest SelectName()
                {
                    _query.Project(global::Generated.Models.RetailGroup.__TeaqlFields.NAME_PROPERTY_QUERY);
                    return this;
                }

                public RetailGroupRequest SelectCreateTime()
                {
                    _query.Project(global::Generated.Models.RetailGroup.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY);
                    return this;
                }

                public RetailGroupRequest SelectUpdateTime()
                {
                    _query.Project(global::Generated.Models.RetailGroup.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY);
                    return this;
                }

                public RetailGroupRequest SelectVersion()
                {
                    _query.Project(global::Generated.Models.RetailGroup.__TeaqlFields.VERSION_PROPERTY_QUERY);
                    return this;
                }


                public RetailGroupRequest WithIdIs(object val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.RetailGroup.__TeaqlFields.ID_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RetailGroupRequest WithIdIsNot(object val)
                {
                    _query.AndFilter(Expr.Ne(global::Generated.Models.RetailGroup.__TeaqlFields.ID_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RetailGroupRequest WithIdIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.RetailGroup.__TeaqlFields.ID_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public RetailGroupRequest WithIdNotIn(params object[] vals)
                {
                    _query.AndFilter(Expr.NotIn(global::Generated.Models.RetailGroup.__TeaqlFields.ID_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public RetailGroupRequest WithIdGreaterThan(object val)
                {
                    _query.AndFilter(Expr.Gt(global::Generated.Models.RetailGroup.__TeaqlFields.ID_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RetailGroupRequest WithIdGreaterThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Gte(global::Generated.Models.RetailGroup.__TeaqlFields.ID_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RetailGroupRequest WithIdLessThan(object val)
                {
                    _query.AndFilter(Expr.Lt(global::Generated.Models.RetailGroup.__TeaqlFields.ID_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RetailGroupRequest WithIdLessThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Lte(global::Generated.Models.RetailGroup.__TeaqlFields.ID_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RetailGroupRequest WithIdBetween(object lower, object upper)
                {
                    _query.AndFilter(Expr.Between(global::Generated.Models.RetailGroup.__TeaqlFields.ID_PROPERTY_QUERY, TeaqlQueryValue(lower), TeaqlQueryValue(upper)));
                    return this;
                }

                public RetailGroupRequest WithIdIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.RetailGroup.__TeaqlFields.ID_PROPERTY_QUERY));
                    return this;
                }

                public RetailGroupRequest WithIdIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.RetailGroup.__TeaqlFields.ID_PROPERTY_QUERY));
                    return this;
                }

                public RetailGroupRequest WithNameContaining(string val)
                {
                    _query.AndFilter(Expr.Contain(global::Generated.Models.RetailGroup.__TeaqlFields.NAME_PROPERTY_QUERY, val));
                    return this;
                }

                public RetailGroupRequest WithNameIs(string val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.RetailGroup.__TeaqlFields.NAME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }
                public RetailGroupRequest WithNameIsNot(object val)
                {
                    _query.AndFilter(Expr.Ne(global::Generated.Models.RetailGroup.__TeaqlFields.NAME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RetailGroupRequest WithNameIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.RetailGroup.__TeaqlFields.NAME_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public RetailGroupRequest WithNameNotIn(params object[] vals)
                {
                    _query.AndFilter(Expr.NotIn(global::Generated.Models.RetailGroup.__TeaqlFields.NAME_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public RetailGroupRequest WithNameGreaterThan(object val)
                {
                    _query.AndFilter(Expr.Gt(global::Generated.Models.RetailGroup.__TeaqlFields.NAME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RetailGroupRequest WithNameGreaterThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Gte(global::Generated.Models.RetailGroup.__TeaqlFields.NAME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RetailGroupRequest WithNameLessThan(object val)
                {
                    _query.AndFilter(Expr.Lt(global::Generated.Models.RetailGroup.__TeaqlFields.NAME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RetailGroupRequest WithNameLessThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Lte(global::Generated.Models.RetailGroup.__TeaqlFields.NAME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RetailGroupRequest WithNameBetween(object lower, object upper)
                {
                    _query.AndFilter(Expr.Between(global::Generated.Models.RetailGroup.__TeaqlFields.NAME_PROPERTY_QUERY, TeaqlQueryValue(lower), TeaqlQueryValue(upper)));
                    return this;
                }

                public RetailGroupRequest WithNameIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.RetailGroup.__TeaqlFields.NAME_PROPERTY_QUERY));
                    return this;
                }

                public RetailGroupRequest WithNameIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.RetailGroup.__TeaqlFields.NAME_PROPERTY_QUERY));
                    return this;
                }
                public RetailGroupRequest WithNameNotContaining(string val)
                {
                    _query.AndFilter(Expr.NotContain(global::Generated.Models.RetailGroup.__TeaqlFields.NAME_PROPERTY_QUERY, val));
                    return this;
                }

                public RetailGroupRequest WithNameStartingWith(string val)
                {
                    _query.AndFilter(Expr.BeginWith(global::Generated.Models.RetailGroup.__TeaqlFields.NAME_PROPERTY_QUERY, val));
                    return this;
                }

                public RetailGroupRequest WithNameNotStartingWith(string val)
                {
                    _query.AndFilter(Expr.NotBeginWith(global::Generated.Models.RetailGroup.__TeaqlFields.NAME_PROPERTY_QUERY, val));
                    return this;
                }

                public RetailGroupRequest WithNameEndingWith(string val)
                {
                    _query.AndFilter(Expr.EndWith(global::Generated.Models.RetailGroup.__TeaqlFields.NAME_PROPERTY_QUERY, val));
                    return this;
                }

                public RetailGroupRequest WithNameNotEndingWith(string val)
                {
                    _query.AndFilter(Expr.NotEndWith(global::Generated.Models.RetailGroup.__TeaqlFields.NAME_PROPERTY_QUERY, val));
                    return this;
                }

                public RetailGroupRequest WithNameSoundingLike(string val)
                {
                    _query.AndFilter(Expr.SoundLike(global::Generated.Models.RetailGroup.__TeaqlFields.NAME_PROPERTY_QUERY, val));
                    return this;
                }

                public RetailGroupRequest WithCreateTimeIs(object val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.RetailGroup.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RetailGroupRequest WithCreateTimeIsNot(object val)
                {
                    _query.AndFilter(Expr.Ne(global::Generated.Models.RetailGroup.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RetailGroupRequest WithCreateTimeIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.RetailGroup.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public RetailGroupRequest WithCreateTimeNotIn(params object[] vals)
                {
                    _query.AndFilter(Expr.NotIn(global::Generated.Models.RetailGroup.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public RetailGroupRequest WithCreateTimeGreaterThan(object val)
                {
                    _query.AndFilter(Expr.Gt(global::Generated.Models.RetailGroup.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RetailGroupRequest WithCreateTimeGreaterThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Gte(global::Generated.Models.RetailGroup.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RetailGroupRequest WithCreateTimeLessThan(object val)
                {
                    _query.AndFilter(Expr.Lt(global::Generated.Models.RetailGroup.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RetailGroupRequest WithCreateTimeLessThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Lte(global::Generated.Models.RetailGroup.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RetailGroupRequest WithCreateTimeBetween(object lower, object upper)
                {
                    _query.AndFilter(Expr.Between(global::Generated.Models.RetailGroup.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(lower), TeaqlQueryValue(upper)));
                    return this;
                }

                public RetailGroupRequest WithCreateTimeIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.RetailGroup.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY));
                    return this;
                }

                public RetailGroupRequest WithCreateTimeIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.RetailGroup.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY));
                    return this;
                }

                public RetailGroupRequest WithUpdateTimeIs(object val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.RetailGroup.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RetailGroupRequest WithUpdateTimeIsNot(object val)
                {
                    _query.AndFilter(Expr.Ne(global::Generated.Models.RetailGroup.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RetailGroupRequest WithUpdateTimeIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.RetailGroup.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public RetailGroupRequest WithUpdateTimeNotIn(params object[] vals)
                {
                    _query.AndFilter(Expr.NotIn(global::Generated.Models.RetailGroup.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public RetailGroupRequest WithUpdateTimeGreaterThan(object val)
                {
                    _query.AndFilter(Expr.Gt(global::Generated.Models.RetailGroup.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RetailGroupRequest WithUpdateTimeGreaterThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Gte(global::Generated.Models.RetailGroup.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RetailGroupRequest WithUpdateTimeLessThan(object val)
                {
                    _query.AndFilter(Expr.Lt(global::Generated.Models.RetailGroup.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RetailGroupRequest WithUpdateTimeLessThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Lte(global::Generated.Models.RetailGroup.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RetailGroupRequest WithUpdateTimeBetween(object lower, object upper)
                {
                    _query.AndFilter(Expr.Between(global::Generated.Models.RetailGroup.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(lower), TeaqlQueryValue(upper)));
                    return this;
                }

                public RetailGroupRequest WithUpdateTimeIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.RetailGroup.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY));
                    return this;
                }

                public RetailGroupRequest WithUpdateTimeIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.RetailGroup.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY));
                    return this;
                }

                public RetailGroupRequest WithVersionIs(object val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.RetailGroup.__TeaqlFields.VERSION_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RetailGroupRequest WithVersionIsNot(object val)
                {
                    _query.AndFilter(Expr.Ne(global::Generated.Models.RetailGroup.__TeaqlFields.VERSION_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RetailGroupRequest WithVersionIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.RetailGroup.__TeaqlFields.VERSION_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public RetailGroupRequest WithVersionNotIn(params object[] vals)
                {
                    _query.AndFilter(Expr.NotIn(global::Generated.Models.RetailGroup.__TeaqlFields.VERSION_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public RetailGroupRequest WithVersionGreaterThan(object val)
                {
                    _query.AndFilter(Expr.Gt(global::Generated.Models.RetailGroup.__TeaqlFields.VERSION_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RetailGroupRequest WithVersionGreaterThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Gte(global::Generated.Models.RetailGroup.__TeaqlFields.VERSION_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RetailGroupRequest WithVersionLessThan(object val)
                {
                    _query.AndFilter(Expr.Lt(global::Generated.Models.RetailGroup.__TeaqlFields.VERSION_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RetailGroupRequest WithVersionLessThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Lte(global::Generated.Models.RetailGroup.__TeaqlFields.VERSION_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RetailGroupRequest WithVersionBetween(object lower, object upper)
                {
                    _query.AndFilter(Expr.Between(global::Generated.Models.RetailGroup.__TeaqlFields.VERSION_PROPERTY_QUERY, TeaqlQueryValue(lower), TeaqlQueryValue(upper)));
                    return this;
                }

                public RetailGroupRequest WithVersionIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.RetailGroup.__TeaqlFields.VERSION_PROPERTY_QUERY));
                    return this;
                }

                public RetailGroupRequest WithVersionIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.RetailGroup.__TeaqlFields.VERSION_PROPERTY_QUERY));
                    return this;
                }

                public RetailGroupRequest OrderByIdAscending()
                {
                    _query.OrderBy(global::Generated.Models.RetailGroup.__TeaqlFields.ID_PROPERTY_QUERY, "asc");
                    return this;
                }

                public RetailGroupRequest OrderByIdDescending()
                {
                    _query.OrderBy(global::Generated.Models.RetailGroup.__TeaqlFields.ID_PROPERTY_QUERY, "desc");
                    return this;
                }

                public RetailGroupRequest OrderByNameAscending()
                {
                    _query.OrderBy(global::Generated.Models.RetailGroup.__TeaqlFields.NAME_PROPERTY_QUERY, "asc");
                    return this;
                }

                public RetailGroupRequest OrderByNameDescending()
                {
                    _query.OrderBy(global::Generated.Models.RetailGroup.__TeaqlFields.NAME_PROPERTY_QUERY, "desc");
                    return this;
                }

                public RetailGroupRequest OrderByCreateTimeAscending()
                {
                    _query.OrderBy(global::Generated.Models.RetailGroup.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, "asc");
                    return this;
                }

                public RetailGroupRequest OrderByCreateTimeDescending()
                {
                    _query.OrderBy(global::Generated.Models.RetailGroup.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, "desc");
                    return this;
                }

                public RetailGroupRequest OrderByUpdateTimeAscending()
                {
                    _query.OrderBy(global::Generated.Models.RetailGroup.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, "asc");
                    return this;
                }

                public RetailGroupRequest OrderByUpdateTimeDescending()
                {
                    _query.OrderBy(global::Generated.Models.RetailGroup.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, "desc");
                    return this;
                }

                public RetailGroupRequest OrderByVersionAscending()
                {
                    _query.OrderBy(global::Generated.Models.RetailGroup.__TeaqlFields.VERSION_PROPERTY_QUERY, "asc");
                    return this;
                }

                public RetailGroupRequest OrderByVersionDescending()
                {
                    _query.OrderBy(global::Generated.Models.RetailGroup.__TeaqlFields.VERSION_PROPERTY_QUERY, "desc");
                    return this;
                }


        public RetailGroupRequest Count()
        {
            return CountAs("count");
        }

        public RetailGroupRequest CountAs(string retName)
        {
            _countRequested = true;
            _query.Aggregate("Count", "id", retName);
            _query.PageCountOperation = new QueryOperation("count", "CountAs", retName);
            return this;
        }

                public RetailGroupRequest GroupById()
                {
                    _query.GroupBy(global::Generated.Models.RetailGroup.__TeaqlFields.ID_PROPERTY_QUERY);
                    return this;
                }

                public RetailGroupRequest GroupByIdAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.RetailGroup.__TeaqlFields.ID_PROPERTY_QUERY, retName);
                    return this;
                }
                public RetailGroupRequest GroupByName()
                {
                    _query.GroupBy(global::Generated.Models.RetailGroup.__TeaqlFields.NAME_PROPERTY_QUERY);
                    return this;
                }

                public RetailGroupRequest GroupByNameAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.RetailGroup.__TeaqlFields.NAME_PROPERTY_QUERY, retName);
                    return this;
                }
                public RetailGroupRequest GroupByCreateTime()
                {
                    _query.GroupBy(global::Generated.Models.RetailGroup.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY);
                    return this;
                }

                public RetailGroupRequest GroupByCreateTimeAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.RetailGroup.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, retName);
                    return this;
                }
                public RetailGroupRequest GroupByUpdateTime()
                {
                    _query.GroupBy(global::Generated.Models.RetailGroup.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY);
                    return this;
                }

                public RetailGroupRequest GroupByUpdateTimeAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.RetailGroup.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, retName);
                    return this;
                }
                public RetailGroupRequest GroupByVersion()
                {
                    _query.GroupBy(global::Generated.Models.RetailGroup.__TeaqlFields.VERSION_PROPERTY_QUERY);
                    return this;
                }

                public RetailGroupRequest GroupByVersionAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.RetailGroup.__TeaqlFields.VERSION_PROPERTY_QUERY, retName);
                    return this;
                }
                public RetailGroupRequest SelectSalesRegionList()
                {
                    return SelectSalesRegionListWith(new SalesRegionRequest());
                }

                public RetailGroupRequest SelectSalesRegionListWith(SalesRegionRequest child)
                {
                    _query.RelationQuery("SalesRegionList", "SalesRegion", "retail_group", true, child.GetQuery());
                    _query.RelationLoads[^1] = _query.RelationLoads[^1] with {
                        Operation = new QueryOperation("relation", "SelectSalesRegionListWith", Relation: "SalesRegionList")
                    };
                    return this;
                }
                public RetailGroupRequest SelectMemberAccountList()
                {
                    return SelectMemberAccountListWith(new MemberAccountRequest());
                }

                public RetailGroupRequest SelectMemberAccountListWith(MemberAccountRequest child)
                {
                    _query.RelationQuery("MemberAccountList", "MemberAccount", "retail_group", true, child.GetQuery());
                    _query.RelationLoads[^1] = _query.RelationLoads[^1] with {
                        Operation = new QueryOperation("relation", "SelectMemberAccountListWith", Relation: "MemberAccountList")
                    };
                    return this;
                }
                public RetailGroupRequest SelectProductCategoryList()
                {
                    return SelectProductCategoryListWith(new ProductCategoryRequest());
                }

                public RetailGroupRequest SelectProductCategoryListWith(ProductCategoryRequest child)
                {
                    _query.RelationQuery("ProductCategoryList", "ProductCategory", "retail_group", true, child.GetQuery());
                    _query.RelationLoads[^1] = _query.RelationLoads[^1] with {
                        Operation = new QueryOperation("relation", "SelectProductCategoryListWith", Relation: "ProductCategoryList")
                    };
                    return this;
                }
                public RetailGroupRequest SelectSalesChannelList()
                {
                    return SelectSalesChannelListWith(new SalesChannelRequest());
                }

                public RetailGroupRequest SelectSalesChannelListWith(SalesChannelRequest child)
                {
                    _query.RelationQuery("SalesChannelList", "SalesChannel", "retail_group", true, child.GetQuery());
                    _query.RelationLoads[^1] = _query.RelationLoads[^1] with {
                        Operation = new QueryOperation("relation", "SelectSalesChannelListWith", Relation: "SalesChannelList")
                    };
                    return this;
                }
                public RetailGroupRequest SelectOrderStatusList()
                {
                    return SelectOrderStatusListWith(new OrderStatusRequest());
                }

                public RetailGroupRequest SelectOrderStatusListWith(OrderStatusRequest child)
                {
                    _query.RelationQuery("OrderStatusList", "OrderStatus", "retail_group", true, child.GetQuery());
                    _query.RelationLoads[^1] = _query.RelationLoads[^1] with {
                        Operation = new QueryOperation("relation", "SelectOrderStatusListWith", Relation: "OrderStatusList")
                    };
                    return this;
                }
                public RetailGroupRequest SelectRefundStatusList()
                {
                    return SelectRefundStatusListWith(new RefundStatusRequest());
                }

                public RetailGroupRequest SelectRefundStatusListWith(RefundStatusRequest child)
                {
                    _query.RelationQuery("RefundStatusList", "RefundStatus", "retail_group", true, child.GetQuery());
                    _query.RelationLoads[^1] = _query.RelationLoads[^1] with {
                        Operation = new QueryOperation("relation", "SelectRefundStatusListWith", Relation: "RefundStatusList")
                    };
                    return this;
                }
                public RetailGroupRequest HaveSalesRegions()
                    => WithSalesRegionListMatching(new SalesRegionRequest());

                public RetailGroupRequest HaveNoSalesRegions()
                    => WithoutSalesRegionListMatching(new SalesRegionRequest());

                public RetailGroupRequest WithSalesRegionListMatching(SalesRegionRequest child)
                {
                    _query.AndFilter(Expr.InSubquery("id", GeneratedRuntimeModule.Module.Metadata.GetEntity("SalesRegion")!, child.GetQuery(), "retail_group"));
                    return this;
                }

                public RetailGroupRequest WithoutSalesRegionListMatching(SalesRegionRequest child)
                {
                    _query.AndFilter(Expr.NotInSubquery("id", GeneratedRuntimeModule.Module.Metadata.GetEntity("SalesRegion")!, child.GetQuery(), "retail_group"));
                    return this;
                }
                public RetailGroupRequest HaveMemberAccounts()
                    => WithMemberAccountListMatching(new MemberAccountRequest());

                public RetailGroupRequest HaveNoMemberAccounts()
                    => WithoutMemberAccountListMatching(new MemberAccountRequest());

                public RetailGroupRequest WithMemberAccountListMatching(MemberAccountRequest child)
                {
                    _query.AndFilter(Expr.InSubquery("id", GeneratedRuntimeModule.Module.Metadata.GetEntity("MemberAccount")!, child.GetQuery(), "retail_group"));
                    return this;
                }

                public RetailGroupRequest WithoutMemberAccountListMatching(MemberAccountRequest child)
                {
                    _query.AndFilter(Expr.NotInSubquery("id", GeneratedRuntimeModule.Module.Metadata.GetEntity("MemberAccount")!, child.GetQuery(), "retail_group"));
                    return this;
                }
                public RetailGroupRequest HaveProductCategories()
                    => WithProductCategoryListMatching(new ProductCategoryRequest());

                public RetailGroupRequest HaveNoProductCategories()
                    => WithoutProductCategoryListMatching(new ProductCategoryRequest());

                public RetailGroupRequest WithProductCategoryListMatching(ProductCategoryRequest child)
                {
                    _query.AndFilter(Expr.InSubquery("id", GeneratedRuntimeModule.Module.Metadata.GetEntity("ProductCategory")!, child.GetQuery(), "retail_group"));
                    return this;
                }

                public RetailGroupRequest WithoutProductCategoryListMatching(ProductCategoryRequest child)
                {
                    _query.AndFilter(Expr.NotInSubquery("id", GeneratedRuntimeModule.Module.Metadata.GetEntity("ProductCategory")!, child.GetQuery(), "retail_group"));
                    return this;
                }
                public RetailGroupRequest HaveSalesChannels()
                    => WithSalesChannelListMatching(new SalesChannelRequest());

                public RetailGroupRequest HaveNoSalesChannels()
                    => WithoutSalesChannelListMatching(new SalesChannelRequest());

                public RetailGroupRequest WithSalesChannelListMatching(SalesChannelRequest child)
                {
                    _query.AndFilter(Expr.InSubquery("id", GeneratedRuntimeModule.Module.Metadata.GetEntity("SalesChannel")!, child.GetQuery(), "retail_group"));
                    return this;
                }

                public RetailGroupRequest WithoutSalesChannelListMatching(SalesChannelRequest child)
                {
                    _query.AndFilter(Expr.NotInSubquery("id", GeneratedRuntimeModule.Module.Metadata.GetEntity("SalesChannel")!, child.GetQuery(), "retail_group"));
                    return this;
                }
                public RetailGroupRequest HaveOrderStatuses()
                    => WithOrderStatusListMatching(new OrderStatusRequest());

                public RetailGroupRequest HaveNoOrderStatuses()
                    => WithoutOrderStatusListMatching(new OrderStatusRequest());

                public RetailGroupRequest WithOrderStatusListMatching(OrderStatusRequest child)
                {
                    _query.AndFilter(Expr.InSubquery("id", GeneratedRuntimeModule.Module.Metadata.GetEntity("OrderStatus")!, child.GetQuery(), "retail_group"));
                    return this;
                }

                public RetailGroupRequest WithoutOrderStatusListMatching(OrderStatusRequest child)
                {
                    _query.AndFilter(Expr.NotInSubquery("id", GeneratedRuntimeModule.Module.Metadata.GetEntity("OrderStatus")!, child.GetQuery(), "retail_group"));
                    return this;
                }
                public RetailGroupRequest HaveRefundStatuses()
                    => WithRefundStatusListMatching(new RefundStatusRequest());

                public RetailGroupRequest HaveNoRefundStatuses()
                    => WithoutRefundStatusListMatching(new RefundStatusRequest());

                public RetailGroupRequest WithRefundStatusListMatching(RefundStatusRequest child)
                {
                    _query.AndFilter(Expr.InSubquery("id", GeneratedRuntimeModule.Module.Metadata.GetEntity("RefundStatus")!, child.GetQuery(), "retail_group"));
                    return this;
                }

                public RetailGroupRequest WithoutRefundStatusListMatching(RefundStatusRequest child)
                {
                    _query.AndFilter(Expr.NotInSubquery("id", GeneratedRuntimeModule.Module.Metadata.GetEntity("RefundStatus")!, child.GetQuery(), "retail_group"));
                    return this;
                }
                public RetailGroupRequest CountSalesRegions()
                    => CountSalesRegionsAs("countSalesRegions");

                public RetailGroupRequest CountSalesRegionsAs(string alias)
                {
                    CountSalesRegionsWith(alias, new SalesRegionRequest());
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("count", "CountSalesRegionsAs", alias, "SalesRegionList")
                    };
                    return this;
                }

                public RetailGroupRequest CountSalesRegionsWith(string alias, SalesRegionRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.CountField("id", alias);
                    _query.RelationAggregate("SalesRegionList", "SalesRegion", "retail_group", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("count", "CountSalesRegionsWith", alias, "SalesRegionList")
                    };
                    return this;
                }


                public RetailGroupRequest CountMemberAccounts()
                    => CountMemberAccountsAs("countMemberAccounts");

                public RetailGroupRequest CountMemberAccountsAs(string alias)
                {
                    CountMemberAccountsWith(alias, new MemberAccountRequest());
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("count", "CountMemberAccountsAs", alias, "MemberAccountList")
                    };
                    return this;
                }

                public RetailGroupRequest CountMemberAccountsWith(string alias, MemberAccountRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.CountField("id", alias);
                    _query.RelationAggregate("MemberAccountList", "MemberAccount", "retail_group", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("count", "CountMemberAccountsWith", alias, "MemberAccountList")
                    };
                    return this;
                }


                public RetailGroupRequest CountProductCategories()
                    => CountProductCategoriesAs("countProductCategories");

                public RetailGroupRequest CountProductCategoriesAs(string alias)
                {
                    CountProductCategoriesWith(alias, new ProductCategoryRequest());
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("count", "CountProductCategoriesAs", alias, "ProductCategoryList")
                    };
                    return this;
                }

                public RetailGroupRequest CountProductCategoriesWith(string alias, ProductCategoryRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.CountField("id", alias);
                    _query.RelationAggregate("ProductCategoryList", "ProductCategory", "retail_group", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("count", "CountProductCategoriesWith", alias, "ProductCategoryList")
                    };
                    return this;
                }


                public RetailGroupRequest CountSalesChannels()
                    => CountSalesChannelsAs("countSalesChannels");

                public RetailGroupRequest CountSalesChannelsAs(string alias)
                {
                    CountSalesChannelsWith(alias, new SalesChannelRequest());
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("count", "CountSalesChannelsAs", alias, "SalesChannelList")
                    };
                    return this;
                }

                public RetailGroupRequest CountSalesChannelsWith(string alias, SalesChannelRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.CountField("id", alias);
                    _query.RelationAggregate("SalesChannelList", "SalesChannel", "retail_group", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("count", "CountSalesChannelsWith", alias, "SalesChannelList")
                    };
                    return this;
                }

                public RetailGroupRequest MinDisplayOrderOfSalesChannels()
                    => MinDisplayOrderOfSalesChannelsAs("minOfDisplayOrderOfSalesChannels", new SalesChannelRequest());

                public RetailGroupRequest MinDisplayOrderOfSalesChannelsAs(string alias, SalesChannelRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("min", "display_order", alias);
                    _query.RelationAggregate("SalesChannelList", "SalesChannel", "retail_group", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "MinDisplayOrderOfSalesChannelsAs", alias, "SalesChannelList")
                    };
                    return this;
                }
                public RetailGroupRequest MaxDisplayOrderOfSalesChannels()
                    => MaxDisplayOrderOfSalesChannelsAs("maxOfDisplayOrderOfSalesChannels", new SalesChannelRequest());

                public RetailGroupRequest MaxDisplayOrderOfSalesChannelsAs(string alias, SalesChannelRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("max", "display_order", alias);
                    _query.RelationAggregate("SalesChannelList", "SalesChannel", "retail_group", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "MaxDisplayOrderOfSalesChannelsAs", alias, "SalesChannelList")
                    };
                    return this;
                }
                public RetailGroupRequest SumDisplayOrderOfSalesChannels()
                    => SumDisplayOrderOfSalesChannelsAs("sumOfDisplayOrderOfSalesChannels", new SalesChannelRequest());

                public RetailGroupRequest SumDisplayOrderOfSalesChannelsAs(string alias, SalesChannelRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("sum", "display_order", alias);
                    _query.RelationAggregate("SalesChannelList", "SalesChannel", "retail_group", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SumDisplayOrderOfSalesChannelsAs", alias, "SalesChannelList")
                    };
                    return this;
                }
                public RetailGroupRequest AvgDisplayOrderOfSalesChannels()
                    => AvgDisplayOrderOfSalesChannelsAs("avgOfDisplayOrderOfSalesChannels", new SalesChannelRequest());

                public RetailGroupRequest AvgDisplayOrderOfSalesChannelsAs(string alias, SalesChannelRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("avg", "display_order", alias);
                    _query.RelationAggregate("SalesChannelList", "SalesChannel", "retail_group", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "AvgDisplayOrderOfSalesChannelsAs", alias, "SalesChannelList")
                    };
                    return this;
                }
                public RetailGroupRequest StandardDeviationDisplayOrderOfSalesChannels()
                    => StandardDeviationDisplayOrderOfSalesChannelsAs("standardDeviationOfDisplayOrderOfSalesChannels", new SalesChannelRequest());

                public RetailGroupRequest StandardDeviationDisplayOrderOfSalesChannelsAs(string alias, SalesChannelRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("stddev", "display_order", alias);
                    _query.RelationAggregate("SalesChannelList", "SalesChannel", "retail_group", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "StandardDeviationDisplayOrderOfSalesChannelsAs", alias, "SalesChannelList")
                    };
                    return this;
                }
                public RetailGroupRequest SquareRootOfPopulationStandardDeviationDisplayOrderOfSalesChannels()
                    => SquareRootOfPopulationStandardDeviationDisplayOrderOfSalesChannelsAs("squareRootOfPopulationStandardDeviationOfDisplayOrderOfSalesChannels", new SalesChannelRequest());

                public RetailGroupRequest SquareRootOfPopulationStandardDeviationDisplayOrderOfSalesChannelsAs(string alias, SalesChannelRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("stddev_pop", "display_order", alias);
                    _query.RelationAggregate("SalesChannelList", "SalesChannel", "retail_group", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SquareRootOfPopulationStandardDeviationDisplayOrderOfSalesChannelsAs", alias, "SalesChannelList")
                    };
                    return this;
                }
                public RetailGroupRequest SampleVarianceDisplayOrderOfSalesChannels()
                    => SampleVarianceDisplayOrderOfSalesChannelsAs("sampleVarianceOfDisplayOrderOfSalesChannels", new SalesChannelRequest());

                public RetailGroupRequest SampleVarianceDisplayOrderOfSalesChannelsAs(string alias, SalesChannelRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("var_samp", "display_order", alias);
                    _query.RelationAggregate("SalesChannelList", "SalesChannel", "retail_group", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SampleVarianceDisplayOrderOfSalesChannelsAs", alias, "SalesChannelList")
                    };
                    return this;
                }
                public RetailGroupRequest SamplePopulationVarianceDisplayOrderOfSalesChannels()
                    => SamplePopulationVarianceDisplayOrderOfSalesChannelsAs("samplePopulationVarianceOfDisplayOrderOfSalesChannels", new SalesChannelRequest());

                public RetailGroupRequest SamplePopulationVarianceDisplayOrderOfSalesChannelsAs(string alias, SalesChannelRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("var_pop", "display_order", alias);
                    _query.RelationAggregate("SalesChannelList", "SalesChannel", "retail_group", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SamplePopulationVarianceDisplayOrderOfSalesChannelsAs", alias, "SalesChannelList")
                    };
                    return this;
                }
                public RetailGroupRequest MinProgressOfSalesChannels()
                    => MinProgressOfSalesChannelsAs("minOfProgressOfSalesChannels", new SalesChannelRequest());

                public RetailGroupRequest MinProgressOfSalesChannelsAs(string alias, SalesChannelRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("min", "progress", alias);
                    _query.RelationAggregate("SalesChannelList", "SalesChannel", "retail_group", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "MinProgressOfSalesChannelsAs", alias, "SalesChannelList")
                    };
                    return this;
                }
                public RetailGroupRequest MaxProgressOfSalesChannels()
                    => MaxProgressOfSalesChannelsAs("maxOfProgressOfSalesChannels", new SalesChannelRequest());

                public RetailGroupRequest MaxProgressOfSalesChannelsAs(string alias, SalesChannelRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("max", "progress", alias);
                    _query.RelationAggregate("SalesChannelList", "SalesChannel", "retail_group", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "MaxProgressOfSalesChannelsAs", alias, "SalesChannelList")
                    };
                    return this;
                }
                public RetailGroupRequest SumProgressOfSalesChannels()
                    => SumProgressOfSalesChannelsAs("sumOfProgressOfSalesChannels", new SalesChannelRequest());

                public RetailGroupRequest SumProgressOfSalesChannelsAs(string alias, SalesChannelRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("sum", "progress", alias);
                    _query.RelationAggregate("SalesChannelList", "SalesChannel", "retail_group", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SumProgressOfSalesChannelsAs", alias, "SalesChannelList")
                    };
                    return this;
                }
                public RetailGroupRequest AvgProgressOfSalesChannels()
                    => AvgProgressOfSalesChannelsAs("avgOfProgressOfSalesChannels", new SalesChannelRequest());

                public RetailGroupRequest AvgProgressOfSalesChannelsAs(string alias, SalesChannelRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("avg", "progress", alias);
                    _query.RelationAggregate("SalesChannelList", "SalesChannel", "retail_group", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "AvgProgressOfSalesChannelsAs", alias, "SalesChannelList")
                    };
                    return this;
                }
                public RetailGroupRequest StandardDeviationProgressOfSalesChannels()
                    => StandardDeviationProgressOfSalesChannelsAs("standardDeviationOfProgressOfSalesChannels", new SalesChannelRequest());

                public RetailGroupRequest StandardDeviationProgressOfSalesChannelsAs(string alias, SalesChannelRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("stddev", "progress", alias);
                    _query.RelationAggregate("SalesChannelList", "SalesChannel", "retail_group", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "StandardDeviationProgressOfSalesChannelsAs", alias, "SalesChannelList")
                    };
                    return this;
                }
                public RetailGroupRequest SquareRootOfPopulationStandardDeviationProgressOfSalesChannels()
                    => SquareRootOfPopulationStandardDeviationProgressOfSalesChannelsAs("squareRootOfPopulationStandardDeviationOfProgressOfSalesChannels", new SalesChannelRequest());

                public RetailGroupRequest SquareRootOfPopulationStandardDeviationProgressOfSalesChannelsAs(string alias, SalesChannelRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("stddev_pop", "progress", alias);
                    _query.RelationAggregate("SalesChannelList", "SalesChannel", "retail_group", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SquareRootOfPopulationStandardDeviationProgressOfSalesChannelsAs", alias, "SalesChannelList")
                    };
                    return this;
                }
                public RetailGroupRequest SampleVarianceProgressOfSalesChannels()
                    => SampleVarianceProgressOfSalesChannelsAs("sampleVarianceOfProgressOfSalesChannels", new SalesChannelRequest());

                public RetailGroupRequest SampleVarianceProgressOfSalesChannelsAs(string alias, SalesChannelRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("var_samp", "progress", alias);
                    _query.RelationAggregate("SalesChannelList", "SalesChannel", "retail_group", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SampleVarianceProgressOfSalesChannelsAs", alias, "SalesChannelList")
                    };
                    return this;
                }
                public RetailGroupRequest SamplePopulationVarianceProgressOfSalesChannels()
                    => SamplePopulationVarianceProgressOfSalesChannelsAs("samplePopulationVarianceOfProgressOfSalesChannels", new SalesChannelRequest());

                public RetailGroupRequest SamplePopulationVarianceProgressOfSalesChannelsAs(string alias, SalesChannelRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("var_pop", "progress", alias);
                    _query.RelationAggregate("SalesChannelList", "SalesChannel", "retail_group", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SamplePopulationVarianceProgressOfSalesChannelsAs", alias, "SalesChannelList")
                    };
                    return this;
                }
                public RetailGroupRequest CountOrderStatuses()
                    => CountOrderStatusesAs("countOrderStatuses");

                public RetailGroupRequest CountOrderStatusesAs(string alias)
                {
                    CountOrderStatusesWith(alias, new OrderStatusRequest());
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("count", "CountOrderStatusesAs", alias, "OrderStatusList")
                    };
                    return this;
                }

                public RetailGroupRequest CountOrderStatusesWith(string alias, OrderStatusRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.CountField("id", alias);
                    _query.RelationAggregate("OrderStatusList", "OrderStatus", "retail_group", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("count", "CountOrderStatusesWith", alias, "OrderStatusList")
                    };
                    return this;
                }

                public RetailGroupRequest MinDisplayOrderOfOrderStatuses()
                    => MinDisplayOrderOfOrderStatusesAs("minOfDisplayOrderOfOrderStatuses", new OrderStatusRequest());

                public RetailGroupRequest MinDisplayOrderOfOrderStatusesAs(string alias, OrderStatusRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("min", "display_order", alias);
                    _query.RelationAggregate("OrderStatusList", "OrderStatus", "retail_group", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "MinDisplayOrderOfOrderStatusesAs", alias, "OrderStatusList")
                    };
                    return this;
                }
                public RetailGroupRequest MaxDisplayOrderOfOrderStatuses()
                    => MaxDisplayOrderOfOrderStatusesAs("maxOfDisplayOrderOfOrderStatuses", new OrderStatusRequest());

                public RetailGroupRequest MaxDisplayOrderOfOrderStatusesAs(string alias, OrderStatusRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("max", "display_order", alias);
                    _query.RelationAggregate("OrderStatusList", "OrderStatus", "retail_group", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "MaxDisplayOrderOfOrderStatusesAs", alias, "OrderStatusList")
                    };
                    return this;
                }
                public RetailGroupRequest SumDisplayOrderOfOrderStatuses()
                    => SumDisplayOrderOfOrderStatusesAs("sumOfDisplayOrderOfOrderStatuses", new OrderStatusRequest());

                public RetailGroupRequest SumDisplayOrderOfOrderStatusesAs(string alias, OrderStatusRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("sum", "display_order", alias);
                    _query.RelationAggregate("OrderStatusList", "OrderStatus", "retail_group", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SumDisplayOrderOfOrderStatusesAs", alias, "OrderStatusList")
                    };
                    return this;
                }
                public RetailGroupRequest AvgDisplayOrderOfOrderStatuses()
                    => AvgDisplayOrderOfOrderStatusesAs("avgOfDisplayOrderOfOrderStatuses", new OrderStatusRequest());

                public RetailGroupRequest AvgDisplayOrderOfOrderStatusesAs(string alias, OrderStatusRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("avg", "display_order", alias);
                    _query.RelationAggregate("OrderStatusList", "OrderStatus", "retail_group", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "AvgDisplayOrderOfOrderStatusesAs", alias, "OrderStatusList")
                    };
                    return this;
                }
                public RetailGroupRequest StandardDeviationDisplayOrderOfOrderStatuses()
                    => StandardDeviationDisplayOrderOfOrderStatusesAs("standardDeviationOfDisplayOrderOfOrderStatuses", new OrderStatusRequest());

                public RetailGroupRequest StandardDeviationDisplayOrderOfOrderStatusesAs(string alias, OrderStatusRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("stddev", "display_order", alias);
                    _query.RelationAggregate("OrderStatusList", "OrderStatus", "retail_group", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "StandardDeviationDisplayOrderOfOrderStatusesAs", alias, "OrderStatusList")
                    };
                    return this;
                }
                public RetailGroupRequest SquareRootOfPopulationStandardDeviationDisplayOrderOfOrderStatuses()
                    => SquareRootOfPopulationStandardDeviationDisplayOrderOfOrderStatusesAs("squareRootOfPopulationStandardDeviationOfDisplayOrderOfOrderStatuses", new OrderStatusRequest());

                public RetailGroupRequest SquareRootOfPopulationStandardDeviationDisplayOrderOfOrderStatusesAs(string alias, OrderStatusRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("stddev_pop", "display_order", alias);
                    _query.RelationAggregate("OrderStatusList", "OrderStatus", "retail_group", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SquareRootOfPopulationStandardDeviationDisplayOrderOfOrderStatusesAs", alias, "OrderStatusList")
                    };
                    return this;
                }
                public RetailGroupRequest SampleVarianceDisplayOrderOfOrderStatuses()
                    => SampleVarianceDisplayOrderOfOrderStatusesAs("sampleVarianceOfDisplayOrderOfOrderStatuses", new OrderStatusRequest());

                public RetailGroupRequest SampleVarianceDisplayOrderOfOrderStatusesAs(string alias, OrderStatusRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("var_samp", "display_order", alias);
                    _query.RelationAggregate("OrderStatusList", "OrderStatus", "retail_group", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SampleVarianceDisplayOrderOfOrderStatusesAs", alias, "OrderStatusList")
                    };
                    return this;
                }
                public RetailGroupRequest SamplePopulationVarianceDisplayOrderOfOrderStatuses()
                    => SamplePopulationVarianceDisplayOrderOfOrderStatusesAs("samplePopulationVarianceOfDisplayOrderOfOrderStatuses", new OrderStatusRequest());

                public RetailGroupRequest SamplePopulationVarianceDisplayOrderOfOrderStatusesAs(string alias, OrderStatusRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("var_pop", "display_order", alias);
                    _query.RelationAggregate("OrderStatusList", "OrderStatus", "retail_group", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SamplePopulationVarianceDisplayOrderOfOrderStatusesAs", alias, "OrderStatusList")
                    };
                    return this;
                }
                public RetailGroupRequest MinProgressOfOrderStatuses()
                    => MinProgressOfOrderStatusesAs("minOfProgressOfOrderStatuses", new OrderStatusRequest());

                public RetailGroupRequest MinProgressOfOrderStatusesAs(string alias, OrderStatusRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("min", "progress", alias);
                    _query.RelationAggregate("OrderStatusList", "OrderStatus", "retail_group", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "MinProgressOfOrderStatusesAs", alias, "OrderStatusList")
                    };
                    return this;
                }
                public RetailGroupRequest MaxProgressOfOrderStatuses()
                    => MaxProgressOfOrderStatusesAs("maxOfProgressOfOrderStatuses", new OrderStatusRequest());

                public RetailGroupRequest MaxProgressOfOrderStatusesAs(string alias, OrderStatusRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("max", "progress", alias);
                    _query.RelationAggregate("OrderStatusList", "OrderStatus", "retail_group", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "MaxProgressOfOrderStatusesAs", alias, "OrderStatusList")
                    };
                    return this;
                }
                public RetailGroupRequest SumProgressOfOrderStatuses()
                    => SumProgressOfOrderStatusesAs("sumOfProgressOfOrderStatuses", new OrderStatusRequest());

                public RetailGroupRequest SumProgressOfOrderStatusesAs(string alias, OrderStatusRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("sum", "progress", alias);
                    _query.RelationAggregate("OrderStatusList", "OrderStatus", "retail_group", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SumProgressOfOrderStatusesAs", alias, "OrderStatusList")
                    };
                    return this;
                }
                public RetailGroupRequest AvgProgressOfOrderStatuses()
                    => AvgProgressOfOrderStatusesAs("avgOfProgressOfOrderStatuses", new OrderStatusRequest());

                public RetailGroupRequest AvgProgressOfOrderStatusesAs(string alias, OrderStatusRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("avg", "progress", alias);
                    _query.RelationAggregate("OrderStatusList", "OrderStatus", "retail_group", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "AvgProgressOfOrderStatusesAs", alias, "OrderStatusList")
                    };
                    return this;
                }
                public RetailGroupRequest StandardDeviationProgressOfOrderStatuses()
                    => StandardDeviationProgressOfOrderStatusesAs("standardDeviationOfProgressOfOrderStatuses", new OrderStatusRequest());

                public RetailGroupRequest StandardDeviationProgressOfOrderStatusesAs(string alias, OrderStatusRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("stddev", "progress", alias);
                    _query.RelationAggregate("OrderStatusList", "OrderStatus", "retail_group", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "StandardDeviationProgressOfOrderStatusesAs", alias, "OrderStatusList")
                    };
                    return this;
                }
                public RetailGroupRequest SquareRootOfPopulationStandardDeviationProgressOfOrderStatuses()
                    => SquareRootOfPopulationStandardDeviationProgressOfOrderStatusesAs("squareRootOfPopulationStandardDeviationOfProgressOfOrderStatuses", new OrderStatusRequest());

                public RetailGroupRequest SquareRootOfPopulationStandardDeviationProgressOfOrderStatusesAs(string alias, OrderStatusRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("stddev_pop", "progress", alias);
                    _query.RelationAggregate("OrderStatusList", "OrderStatus", "retail_group", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SquareRootOfPopulationStandardDeviationProgressOfOrderStatusesAs", alias, "OrderStatusList")
                    };
                    return this;
                }
                public RetailGroupRequest SampleVarianceProgressOfOrderStatuses()
                    => SampleVarianceProgressOfOrderStatusesAs("sampleVarianceOfProgressOfOrderStatuses", new OrderStatusRequest());

                public RetailGroupRequest SampleVarianceProgressOfOrderStatusesAs(string alias, OrderStatusRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("var_samp", "progress", alias);
                    _query.RelationAggregate("OrderStatusList", "OrderStatus", "retail_group", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SampleVarianceProgressOfOrderStatusesAs", alias, "OrderStatusList")
                    };
                    return this;
                }
                public RetailGroupRequest SamplePopulationVarianceProgressOfOrderStatuses()
                    => SamplePopulationVarianceProgressOfOrderStatusesAs("samplePopulationVarianceOfProgressOfOrderStatuses", new OrderStatusRequest());

                public RetailGroupRequest SamplePopulationVarianceProgressOfOrderStatusesAs(string alias, OrderStatusRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("var_pop", "progress", alias);
                    _query.RelationAggregate("OrderStatusList", "OrderStatus", "retail_group", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SamplePopulationVarianceProgressOfOrderStatusesAs", alias, "OrderStatusList")
                    };
                    return this;
                }
                public RetailGroupRequest CountRefundStatuses()
                    => CountRefundStatusesAs("countRefundStatuses");

                public RetailGroupRequest CountRefundStatusesAs(string alias)
                {
                    CountRefundStatusesWith(alias, new RefundStatusRequest());
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("count", "CountRefundStatusesAs", alias, "RefundStatusList")
                    };
                    return this;
                }

                public RetailGroupRequest CountRefundStatusesWith(string alias, RefundStatusRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.CountField("id", alias);
                    _query.RelationAggregate("RefundStatusList", "RefundStatus", "retail_group", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("count", "CountRefundStatusesWith", alias, "RefundStatusList")
                    };
                    return this;
                }

                public RetailGroupRequest MinDisplayOrderOfRefundStatuses()
                    => MinDisplayOrderOfRefundStatusesAs("minOfDisplayOrderOfRefundStatuses", new RefundStatusRequest());

                public RetailGroupRequest MinDisplayOrderOfRefundStatusesAs(string alias, RefundStatusRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("min", "display_order", alias);
                    _query.RelationAggregate("RefundStatusList", "RefundStatus", "retail_group", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "MinDisplayOrderOfRefundStatusesAs", alias, "RefundStatusList")
                    };
                    return this;
                }
                public RetailGroupRequest MaxDisplayOrderOfRefundStatuses()
                    => MaxDisplayOrderOfRefundStatusesAs("maxOfDisplayOrderOfRefundStatuses", new RefundStatusRequest());

                public RetailGroupRequest MaxDisplayOrderOfRefundStatusesAs(string alias, RefundStatusRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("max", "display_order", alias);
                    _query.RelationAggregate("RefundStatusList", "RefundStatus", "retail_group", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "MaxDisplayOrderOfRefundStatusesAs", alias, "RefundStatusList")
                    };
                    return this;
                }
                public RetailGroupRequest SumDisplayOrderOfRefundStatuses()
                    => SumDisplayOrderOfRefundStatusesAs("sumOfDisplayOrderOfRefundStatuses", new RefundStatusRequest());

                public RetailGroupRequest SumDisplayOrderOfRefundStatusesAs(string alias, RefundStatusRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("sum", "display_order", alias);
                    _query.RelationAggregate("RefundStatusList", "RefundStatus", "retail_group", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SumDisplayOrderOfRefundStatusesAs", alias, "RefundStatusList")
                    };
                    return this;
                }
                public RetailGroupRequest AvgDisplayOrderOfRefundStatuses()
                    => AvgDisplayOrderOfRefundStatusesAs("avgOfDisplayOrderOfRefundStatuses", new RefundStatusRequest());

                public RetailGroupRequest AvgDisplayOrderOfRefundStatusesAs(string alias, RefundStatusRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("avg", "display_order", alias);
                    _query.RelationAggregate("RefundStatusList", "RefundStatus", "retail_group", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "AvgDisplayOrderOfRefundStatusesAs", alias, "RefundStatusList")
                    };
                    return this;
                }
                public RetailGroupRequest StandardDeviationDisplayOrderOfRefundStatuses()
                    => StandardDeviationDisplayOrderOfRefundStatusesAs("standardDeviationOfDisplayOrderOfRefundStatuses", new RefundStatusRequest());

                public RetailGroupRequest StandardDeviationDisplayOrderOfRefundStatusesAs(string alias, RefundStatusRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("stddev", "display_order", alias);
                    _query.RelationAggregate("RefundStatusList", "RefundStatus", "retail_group", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "StandardDeviationDisplayOrderOfRefundStatusesAs", alias, "RefundStatusList")
                    };
                    return this;
                }
                public RetailGroupRequest SquareRootOfPopulationStandardDeviationDisplayOrderOfRefundStatuses()
                    => SquareRootOfPopulationStandardDeviationDisplayOrderOfRefundStatusesAs("squareRootOfPopulationStandardDeviationOfDisplayOrderOfRefundStatuses", new RefundStatusRequest());

                public RetailGroupRequest SquareRootOfPopulationStandardDeviationDisplayOrderOfRefundStatusesAs(string alias, RefundStatusRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("stddev_pop", "display_order", alias);
                    _query.RelationAggregate("RefundStatusList", "RefundStatus", "retail_group", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SquareRootOfPopulationStandardDeviationDisplayOrderOfRefundStatusesAs", alias, "RefundStatusList")
                    };
                    return this;
                }
                public RetailGroupRequest SampleVarianceDisplayOrderOfRefundStatuses()
                    => SampleVarianceDisplayOrderOfRefundStatusesAs("sampleVarianceOfDisplayOrderOfRefundStatuses", new RefundStatusRequest());

                public RetailGroupRequest SampleVarianceDisplayOrderOfRefundStatusesAs(string alias, RefundStatusRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("var_samp", "display_order", alias);
                    _query.RelationAggregate("RefundStatusList", "RefundStatus", "retail_group", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SampleVarianceDisplayOrderOfRefundStatusesAs", alias, "RefundStatusList")
                    };
                    return this;
                }
                public RetailGroupRequest SamplePopulationVarianceDisplayOrderOfRefundStatuses()
                    => SamplePopulationVarianceDisplayOrderOfRefundStatusesAs("samplePopulationVarianceOfDisplayOrderOfRefundStatuses", new RefundStatusRequest());

                public RetailGroupRequest SamplePopulationVarianceDisplayOrderOfRefundStatusesAs(string alias, RefundStatusRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("var_pop", "display_order", alias);
                    _query.RelationAggregate("RefundStatusList", "RefundStatus", "retail_group", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SamplePopulationVarianceDisplayOrderOfRefundStatusesAs", alias, "RefundStatusList")
                    };
                    return this;
                }
                public RetailGroupRequest MinProgressOfRefundStatuses()
                    => MinProgressOfRefundStatusesAs("minOfProgressOfRefundStatuses", new RefundStatusRequest());

                public RetailGroupRequest MinProgressOfRefundStatusesAs(string alias, RefundStatusRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("min", "progress", alias);
                    _query.RelationAggregate("RefundStatusList", "RefundStatus", "retail_group", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "MinProgressOfRefundStatusesAs", alias, "RefundStatusList")
                    };
                    return this;
                }
                public RetailGroupRequest MaxProgressOfRefundStatuses()
                    => MaxProgressOfRefundStatusesAs("maxOfProgressOfRefundStatuses", new RefundStatusRequest());

                public RetailGroupRequest MaxProgressOfRefundStatusesAs(string alias, RefundStatusRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("max", "progress", alias);
                    _query.RelationAggregate("RefundStatusList", "RefundStatus", "retail_group", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "MaxProgressOfRefundStatusesAs", alias, "RefundStatusList")
                    };
                    return this;
                }
                public RetailGroupRequest SumProgressOfRefundStatuses()
                    => SumProgressOfRefundStatusesAs("sumOfProgressOfRefundStatuses", new RefundStatusRequest());

                public RetailGroupRequest SumProgressOfRefundStatusesAs(string alias, RefundStatusRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("sum", "progress", alias);
                    _query.RelationAggregate("RefundStatusList", "RefundStatus", "retail_group", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SumProgressOfRefundStatusesAs", alias, "RefundStatusList")
                    };
                    return this;
                }
                public RetailGroupRequest AvgProgressOfRefundStatuses()
                    => AvgProgressOfRefundStatusesAs("avgOfProgressOfRefundStatuses", new RefundStatusRequest());

                public RetailGroupRequest AvgProgressOfRefundStatusesAs(string alias, RefundStatusRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("avg", "progress", alias);
                    _query.RelationAggregate("RefundStatusList", "RefundStatus", "retail_group", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "AvgProgressOfRefundStatusesAs", alias, "RefundStatusList")
                    };
                    return this;
                }
                public RetailGroupRequest StandardDeviationProgressOfRefundStatuses()
                    => StandardDeviationProgressOfRefundStatusesAs("standardDeviationOfProgressOfRefundStatuses", new RefundStatusRequest());

                public RetailGroupRequest StandardDeviationProgressOfRefundStatusesAs(string alias, RefundStatusRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("stddev", "progress", alias);
                    _query.RelationAggregate("RefundStatusList", "RefundStatus", "retail_group", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "StandardDeviationProgressOfRefundStatusesAs", alias, "RefundStatusList")
                    };
                    return this;
                }
                public RetailGroupRequest SquareRootOfPopulationStandardDeviationProgressOfRefundStatuses()
                    => SquareRootOfPopulationStandardDeviationProgressOfRefundStatusesAs("squareRootOfPopulationStandardDeviationOfProgressOfRefundStatuses", new RefundStatusRequest());

                public RetailGroupRequest SquareRootOfPopulationStandardDeviationProgressOfRefundStatusesAs(string alias, RefundStatusRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("stddev_pop", "progress", alias);
                    _query.RelationAggregate("RefundStatusList", "RefundStatus", "retail_group", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SquareRootOfPopulationStandardDeviationProgressOfRefundStatusesAs", alias, "RefundStatusList")
                    };
                    return this;
                }
                public RetailGroupRequest SampleVarianceProgressOfRefundStatuses()
                    => SampleVarianceProgressOfRefundStatusesAs("sampleVarianceOfProgressOfRefundStatuses", new RefundStatusRequest());

                public RetailGroupRequest SampleVarianceProgressOfRefundStatusesAs(string alias, RefundStatusRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("var_samp", "progress", alias);
                    _query.RelationAggregate("RefundStatusList", "RefundStatus", "retail_group", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SampleVarianceProgressOfRefundStatusesAs", alias, "RefundStatusList")
                    };
                    return this;
                }
                public RetailGroupRequest SamplePopulationVarianceProgressOfRefundStatuses()
                    => SamplePopulationVarianceProgressOfRefundStatusesAs("samplePopulationVarianceOfProgressOfRefundStatuses", new RefundStatusRequest());

                public RetailGroupRequest SamplePopulationVarianceProgressOfRefundStatusesAs(string alias, RefundStatusRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("var_pop", "progress", alias);
                    _query.RelationAggregate("RefundStatusList", "RefundStatus", "retail_group", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SamplePopulationVarianceProgressOfRefundStatusesAs", alias, "RefundStatusList")
                    };
                    return this;
                }
                public RetailGroupRequest StatsFromSalesRegions(SalesRegionRequest child)
                    => StatsFromSalesRegionsAs("refinements", child);

                public RetailGroupRequest StatsFromSalesRegionsAs(string alias, SalesRegionRequest child, bool singleResult = false)
                {
                    _query.StatsFrom("SalesRegionList", alias, child.GetQuery(), singleResult,
                        new QueryOperation("aggregate", "StatsFromSalesRegionsAs", alias, "SalesRegionList"));
                    return this;
                }
                public RetailGroupRequest StatsFromMemberAccounts(MemberAccountRequest child)
                    => StatsFromMemberAccountsAs("refinements", child);

                public RetailGroupRequest StatsFromMemberAccountsAs(string alias, MemberAccountRequest child, bool singleResult = false)
                {
                    _query.StatsFrom("MemberAccountList", alias, child.GetQuery(), singleResult,
                        new QueryOperation("aggregate", "StatsFromMemberAccountsAs", alias, "MemberAccountList"));
                    return this;
                }
                public RetailGroupRequest StatsFromProductCategories(ProductCategoryRequest child)
                    => StatsFromProductCategoriesAs("refinements", child);

                public RetailGroupRequest StatsFromProductCategoriesAs(string alias, ProductCategoryRequest child, bool singleResult = false)
                {
                    _query.StatsFrom("ProductCategoryList", alias, child.GetQuery(), singleResult,
                        new QueryOperation("aggregate", "StatsFromProductCategoriesAs", alias, "ProductCategoryList"));
                    return this;
                }
                public RetailGroupRequest StatsFromSalesChannels(SalesChannelRequest child)
                    => StatsFromSalesChannelsAs("refinements", child);

                public RetailGroupRequest StatsFromSalesChannelsAs(string alias, SalesChannelRequest child, bool singleResult = false)
                {
                    _query.StatsFrom("SalesChannelList", alias, child.GetQuery(), singleResult,
                        new QueryOperation("aggregate", "StatsFromSalesChannelsAs", alias, "SalesChannelList"));
                    return this;
                }
                public RetailGroupRequest StatsFromOrderStatuses(OrderStatusRequest child)
                    => StatsFromOrderStatusesAs("refinements", child);

                public RetailGroupRequest StatsFromOrderStatusesAs(string alias, OrderStatusRequest child, bool singleResult = false)
                {
                    _query.StatsFrom("OrderStatusList", alias, child.GetQuery(), singleResult,
                        new QueryOperation("aggregate", "StatsFromOrderStatusesAs", alias, "OrderStatusList"));
                    return this;
                }
                public RetailGroupRequest StatsFromRefundStatuses(RefundStatusRequest child)
                    => StatsFromRefundStatusesAs("refinements", child);

                public RetailGroupRequest StatsFromRefundStatusesAs(string alias, RefundStatusRequest child, bool singleResult = false)
                {
                    _query.StatsFrom("RefundStatusList", alias, child.GetQuery(), singleResult,
                        new QueryOperation("aggregate", "StatsFromRefundStatusesAs", alias, "RefundStatusList"));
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

        private async Task<Generated.Models.RetailGroup?> ExecuteForOneInternalAsync(UserContext context)
        {
            var entities = await ExecuteTypedListInternalAsync(context, true);
            return entities.Count == 0 ? null : entities[0];
        }

        private Task<SmartList<Generated.Models.RetailGroup>> ExecuteForListWithMetadataInternalAsync(UserContext context)
            => ExecuteTypedListInternalAsync(context, false);

        private async Task<SmartList<Generated.Models.RetailGroup>> ExecuteTypedListInternalAsync(UserContext context, bool limitOne)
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
            var entities = new SmartList<Generated.Models.RetailGroup>() {
                TotalCount = result.TotalCount, Aggregations = result.Aggregations,
                Summary = result.Summary, Facets = result.Facets
            };
            foreach (var row in result)
                entities.Add(Generated.Models.RetailGroup.FromRecord(row, new EntityRoot()));
            global::TeaQL.Runtime.EntityQueryProperties.CaptureList(entities, request.Query);
            return entities;
        }

        private IAsyncEnumerable<Generated.Models.RetailGroup> ExecuteForStreamInternalAsync(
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
                    Generated.Models.RetailGroup.FromRecord(row, new EntityRoot()), request.Query),
                chunkSize, cancellationToken);
        }

        private void EnsureIntent()
        {
            _ = new QueryIntent(_comment, _purpose);
        }

    }

    public sealed class ExecutableRetailGroupRequest
    {
        private readonly Func<UserContext, Task<QueryResult>> _executeForRows;
        private readonly Func<UserContext, Task<Generated.Models.RetailGroup?>> _executeForOne;
        private readonly Func<UserContext, Task<SmartList<Generated.Models.RetailGroup>>> _executeForList;
        private readonly Func<UserContext, int, CancellationToken, IAsyncEnumerable<Generated.Models.RetailGroup>> _executeForStream;
        private readonly Action<string> _comment;
        private readonly Action _ensureIntent;

        internal ExecutableRetailGroupRequest(
            Func<UserContext, Task<QueryResult>> executeForRows,
            Func<UserContext, Task<Generated.Models.RetailGroup?>> executeForOne,
            Func<UserContext, Task<SmartList<Generated.Models.RetailGroup>>> executeForList,
            Func<UserContext, int, CancellationToken, IAsyncEnumerable<Generated.Models.RetailGroup>> executeForStream,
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

        public ExecutableRetailGroupRequest Comment(string c)
        {
            _comment(c);
            return this;
        }

        public async Task<Generated.Models.RetailGroup> NewEntityAsync(UserContext context)
        {
            _ensureIntent();
            ArgumentNullException.ThrowIfNull(context);
            var identity = checked((long)await context.NextIdAsync("RetailGroup").ConfigureAwait(false));
            return context.InitializeEntity("RetailGroup", Generated.Models.RetailGroup.TeaqlNewWithReservedId(identity),
                entity => entity.TeaqlValidateReservedIdentity(identity));
        }
        public Task<QueryResult> ExecuteForRowsAsync(UserContext context)
            => _executeForRows(context);

        public Task<SmartList<Generated.Models.RetailGroup>> ExecuteForListAsync(UserContext context)
            => _executeForList(context);

        public IAsyncEnumerable<Generated.Models.RetailGroup> ExecuteForStreamAsync(
            UserContext context,
            int chunkSize = 1000,
            CancellationToken cancellationToken = default)
            => _executeForStream(context, chunkSize, cancellationToken);

        public Task<Generated.Models.RetailGroup?> ExecuteForOneAsync(
            UserContext context)
            => _executeForOne(context);
    }

}