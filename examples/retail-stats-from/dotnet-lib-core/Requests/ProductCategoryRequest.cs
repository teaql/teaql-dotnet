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
    public class ProductCategoryRequest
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

        public ProductCategoryRequest()
        {
            _query = new SelectQuery("ProductCategory");
            _query.Project("id");
            _query.Project("version");
            _query.AndFilter(new FilterExpression { Operator = "gt", Field = "version", Expected = 0L });
        }

        public SelectQuery GetQuery() => _query;

        public ProductCategoryRequest FilterByJson(string source, Action<DynamicSearchWarning>? warn = null)
        {
            var result = DynamicSearch.MergeGeneratedScalar(_query, source, GeneratedSearchModels.Models, warn);
            _query = result.Query;
            _dynamicSearchWarnings.AddRange(result.Warnings);
            return this;
        }

        public IReadOnlyList<DynamicSearchWarning> DynamicSearchWarnings => _dynamicSearchWarnings.ToArray();

        public ProductCategoryRequest WithDeletedRows()
        {
            _query.Filters.RemoveAll(filter => filter.Field == "version" && filter.Operator == "gt");
            return this;
        }

        public ProductCategoryRequest DeletedRowsOnly()
        {
            WithDeletedRows();
            _query.AndFilter(new FilterExpression { Operator = "lt", Field = "version", Expected = 0L });
            return this;
        }

        public ProductCategoryRequest Comment(string c)
        {
            _query.Comment(c);
            _comment = c;
            return this;
        }

        public ExecutableProductCategoryRequest Purpose(string p)
        {
            p = QueryIntent.RequirePurpose(p);
            _query.Purpose(p);
            _purpose = p;
            return new ExecutableProductCategoryRequest(
                ExecuteForListInternalAsync,
                ExecuteForOneInternalAsync,
                ExecuteForListWithMetadataInternalAsync,
                ExecuteForStreamInternalAsync,
                c => Comment(c),
                EnsureIntent);
        }

        public ProductCategoryRequest OptimizeForContinuousPageFetch()
        {
            _query.OptimizeForContinuousPageFetch();
            return this;
        }

        public ProductCategoryRequest OptimizeForContinuousPageFetchWith(string namespaceName, int ttlSeconds)
        {
            _query.OptimizeForContinuousPageFetchWith(namespaceName, ttlSeconds);
            return this;
        }

        public ProductCategoryRequest OptimizePaginationWithIdSet()
        {
            _query.OptimizePaginationWithIdSet();
            return this;
        }

        public ProductCategoryRequest OptimizePaginationWithIdSet(string namespaceName, int ttlSeconds, int maxIds)
        {
            _query.OptimizePaginationWithIdSet(namespaceName, ttlSeconds, maxIds);
            return this;
        }

        public ProductCategoryRequest TopNProbeParentThreshold(int threshold)
        {
            _query.TopNProbeParentThreshold(threshold);
            return this;
        }

        public ProductCategoryRequest Limit(int n)
        {
            _query.Limit(n);
            return this;
        }

        public ProductCategoryRequest Offset(int n)
        {
            _query.Offset(n);
            return this;
        }

        public ProductCategoryRequest SelectSelfFields()
        {
            _query.Project(global::Generated.Models.ProductCategory.__TeaqlFields.ID_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.ProductCategory.__TeaqlFields.RETAIL_GROUP_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.ProductCategory.__TeaqlFields.NAME_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.ProductCategory.__TeaqlFields.CATEGORY_CODE_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.ProductCategory.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.ProductCategory.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.ProductCategory.__TeaqlFields.VERSION_PROPERTY_QUERY);
            return this;
        }

                public ProductCategoryRequest SelectId()
                {
                    _query.Project(global::Generated.Models.ProductCategory.__TeaqlFields.ID_PROPERTY_QUERY);
                    return this;
                }


                public ProductCategoryRequest SelectName()
                {
                    _query.Project(global::Generated.Models.ProductCategory.__TeaqlFields.NAME_PROPERTY_QUERY);
                    return this;
                }

                public ProductCategoryRequest SelectCategoryCode()
                {
                    _query.Project(global::Generated.Models.ProductCategory.__TeaqlFields.CATEGORY_CODE_PROPERTY_QUERY);
                    return this;
                }

                public ProductCategoryRequest SelectCreateTime()
                {
                    _query.Project(global::Generated.Models.ProductCategory.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY);
                    return this;
                }

                public ProductCategoryRequest SelectUpdateTime()
                {
                    _query.Project(global::Generated.Models.ProductCategory.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY);
                    return this;
                }

                public ProductCategoryRequest SelectVersion()
                {
                    _query.Project(global::Generated.Models.ProductCategory.__TeaqlFields.VERSION_PROPERTY_QUERY);
                    return this;
                }

                public ProductCategoryRequest SelectRetailGroup()
                {
                    return SelectRetailGroupWith(new RetailGroupRequest());
                }

                public ProductCategoryRequest SelectRetailGroupWith(RetailGroupRequest related)
                {
                    _query.Project(global::Generated.Models.ProductCategory.__TeaqlFields.RETAIL_GROUP_PROPERTY_QUERY);
                    _query.ForwardRelationQuery(global::Generated.Models.ProductCategory.__TeaqlFields.RETAIL_GROUP_PROPERTY_MEMBER, "RetailGroup", global::Generated.Models.ProductCategory.__TeaqlFields.RETAIL_GROUP_PROPERTY_QUERY, related.GetQuery());
                    _query.RelationLoads[^1] = _query.RelationLoads[^1] with {
                        Operation = new QueryOperation("relation", "SelectRetailGroupWith", Relation: global::Generated.Models.ProductCategory.__TeaqlFields.RETAIL_GROUP_PROPERTY_MEMBER)
                    };
                    return this;
                }
                public ProductCategoryRequest WithRetailGroupMatching(RetailGroupRequest related)
                {
                    _query.AndFilter(Expr.InSubquery(global::Generated.Models.ProductCategory.__TeaqlFields.RETAIL_GROUP_PROPERTY_QUERY, GeneratedRuntimeModule.Module.Metadata.GetEntity("RetailGroup")!, related.GetQuery(), "id"));
                    return this;
                }

                public ProductCategoryRequest WithoutRetailGroupMatching(RetailGroupRequest related)
                {
                    _query.AndFilter(Expr.NotInSubquery(global::Generated.Models.ProductCategory.__TeaqlFields.RETAIL_GROUP_PROPERTY_QUERY, GeneratedRuntimeModule.Module.Metadata.GetEntity("RetailGroup")!, related.GetQuery(), "id"));
                    return this;
                }

                public ProductCategoryRequest WithIdIs(object val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.ProductCategory.__TeaqlFields.ID_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ProductCategoryRequest WithIdIsNot(object val)
                {
                    _query.AndFilter(Expr.Ne(global::Generated.Models.ProductCategory.__TeaqlFields.ID_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ProductCategoryRequest WithIdIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.ProductCategory.__TeaqlFields.ID_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public ProductCategoryRequest WithIdNotIn(params object[] vals)
                {
                    _query.AndFilter(Expr.NotIn(global::Generated.Models.ProductCategory.__TeaqlFields.ID_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public ProductCategoryRequest WithIdGreaterThan(object val)
                {
                    _query.AndFilter(Expr.Gt(global::Generated.Models.ProductCategory.__TeaqlFields.ID_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ProductCategoryRequest WithIdGreaterThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Gte(global::Generated.Models.ProductCategory.__TeaqlFields.ID_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ProductCategoryRequest WithIdLessThan(object val)
                {
                    _query.AndFilter(Expr.Lt(global::Generated.Models.ProductCategory.__TeaqlFields.ID_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ProductCategoryRequest WithIdLessThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Lte(global::Generated.Models.ProductCategory.__TeaqlFields.ID_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ProductCategoryRequest WithIdBetween(object lower, object upper)
                {
                    _query.AndFilter(Expr.Between(global::Generated.Models.ProductCategory.__TeaqlFields.ID_PROPERTY_QUERY, TeaqlQueryValue(lower), TeaqlQueryValue(upper)));
                    return this;
                }

                public ProductCategoryRequest WithIdIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.ProductCategory.__TeaqlFields.ID_PROPERTY_QUERY));
                    return this;
                }

                public ProductCategoryRequest WithIdIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.ProductCategory.__TeaqlFields.ID_PROPERTY_QUERY));
                    return this;
                }

                public ProductCategoryRequest FilterByRetailGroup(object val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.ProductCategory.__TeaqlFields.RETAIL_GROUP_PROPERTY_QUERY, val));
                    return this;
                }

                public ProductCategoryRequest FilterByRetailGroupIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.ProductCategory.__TeaqlFields.RETAIL_GROUP_PROPERTY_QUERY, vals));
                    return this;
                }

                public ProductCategoryRequest WithRetailGroupIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.ProductCategory.__TeaqlFields.RETAIL_GROUP_PROPERTY_QUERY));
                    return this;
                }

                public ProductCategoryRequest WithRetailGroupIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.ProductCategory.__TeaqlFields.RETAIL_GROUP_PROPERTY_QUERY));
                    return this;
                }

                public ProductCategoryRequest WithNameContaining(string val)
                {
                    _query.AndFilter(Expr.Contain(global::Generated.Models.ProductCategory.__TeaqlFields.NAME_PROPERTY_QUERY, val));
                    return this;
                }

                public ProductCategoryRequest WithNameIs(string val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.ProductCategory.__TeaqlFields.NAME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }
                public ProductCategoryRequest WithNameIsNot(object val)
                {
                    _query.AndFilter(Expr.Ne(global::Generated.Models.ProductCategory.__TeaqlFields.NAME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ProductCategoryRequest WithNameIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.ProductCategory.__TeaqlFields.NAME_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public ProductCategoryRequest WithNameNotIn(params object[] vals)
                {
                    _query.AndFilter(Expr.NotIn(global::Generated.Models.ProductCategory.__TeaqlFields.NAME_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public ProductCategoryRequest WithNameGreaterThan(object val)
                {
                    _query.AndFilter(Expr.Gt(global::Generated.Models.ProductCategory.__TeaqlFields.NAME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ProductCategoryRequest WithNameGreaterThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Gte(global::Generated.Models.ProductCategory.__TeaqlFields.NAME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ProductCategoryRequest WithNameLessThan(object val)
                {
                    _query.AndFilter(Expr.Lt(global::Generated.Models.ProductCategory.__TeaqlFields.NAME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ProductCategoryRequest WithNameLessThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Lte(global::Generated.Models.ProductCategory.__TeaqlFields.NAME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ProductCategoryRequest WithNameBetween(object lower, object upper)
                {
                    _query.AndFilter(Expr.Between(global::Generated.Models.ProductCategory.__TeaqlFields.NAME_PROPERTY_QUERY, TeaqlQueryValue(lower), TeaqlQueryValue(upper)));
                    return this;
                }

                public ProductCategoryRequest WithNameIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.ProductCategory.__TeaqlFields.NAME_PROPERTY_QUERY));
                    return this;
                }

                public ProductCategoryRequest WithNameIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.ProductCategory.__TeaqlFields.NAME_PROPERTY_QUERY));
                    return this;
                }
                public ProductCategoryRequest WithNameNotContaining(string val)
                {
                    _query.AndFilter(Expr.NotContain(global::Generated.Models.ProductCategory.__TeaqlFields.NAME_PROPERTY_QUERY, val));
                    return this;
                }

                public ProductCategoryRequest WithNameStartingWith(string val)
                {
                    _query.AndFilter(Expr.BeginWith(global::Generated.Models.ProductCategory.__TeaqlFields.NAME_PROPERTY_QUERY, val));
                    return this;
                }

                public ProductCategoryRequest WithNameNotStartingWith(string val)
                {
                    _query.AndFilter(Expr.NotBeginWith(global::Generated.Models.ProductCategory.__TeaqlFields.NAME_PROPERTY_QUERY, val));
                    return this;
                }

                public ProductCategoryRequest WithNameEndingWith(string val)
                {
                    _query.AndFilter(Expr.EndWith(global::Generated.Models.ProductCategory.__TeaqlFields.NAME_PROPERTY_QUERY, val));
                    return this;
                }

                public ProductCategoryRequest WithNameNotEndingWith(string val)
                {
                    _query.AndFilter(Expr.NotEndWith(global::Generated.Models.ProductCategory.__TeaqlFields.NAME_PROPERTY_QUERY, val));
                    return this;
                }

                public ProductCategoryRequest WithNameSoundingLike(string val)
                {
                    _query.AndFilter(Expr.SoundLike(global::Generated.Models.ProductCategory.__TeaqlFields.NAME_PROPERTY_QUERY, val));
                    return this;
                }

                public ProductCategoryRequest WithCategoryCodeContaining(string val)
                {
                    _query.AndFilter(Expr.Contain(global::Generated.Models.ProductCategory.__TeaqlFields.CATEGORY_CODE_PROPERTY_QUERY, val));
                    return this;
                }

                public ProductCategoryRequest WithCategoryCodeIs(string val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.ProductCategory.__TeaqlFields.CATEGORY_CODE_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }
                public ProductCategoryRequest WithCategoryCodeIsNot(object val)
                {
                    _query.AndFilter(Expr.Ne(global::Generated.Models.ProductCategory.__TeaqlFields.CATEGORY_CODE_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ProductCategoryRequest WithCategoryCodeIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.ProductCategory.__TeaqlFields.CATEGORY_CODE_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public ProductCategoryRequest WithCategoryCodeNotIn(params object[] vals)
                {
                    _query.AndFilter(Expr.NotIn(global::Generated.Models.ProductCategory.__TeaqlFields.CATEGORY_CODE_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public ProductCategoryRequest WithCategoryCodeGreaterThan(object val)
                {
                    _query.AndFilter(Expr.Gt(global::Generated.Models.ProductCategory.__TeaqlFields.CATEGORY_CODE_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ProductCategoryRequest WithCategoryCodeGreaterThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Gte(global::Generated.Models.ProductCategory.__TeaqlFields.CATEGORY_CODE_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ProductCategoryRequest WithCategoryCodeLessThan(object val)
                {
                    _query.AndFilter(Expr.Lt(global::Generated.Models.ProductCategory.__TeaqlFields.CATEGORY_CODE_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ProductCategoryRequest WithCategoryCodeLessThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Lte(global::Generated.Models.ProductCategory.__TeaqlFields.CATEGORY_CODE_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ProductCategoryRequest WithCategoryCodeBetween(object lower, object upper)
                {
                    _query.AndFilter(Expr.Between(global::Generated.Models.ProductCategory.__TeaqlFields.CATEGORY_CODE_PROPERTY_QUERY, TeaqlQueryValue(lower), TeaqlQueryValue(upper)));
                    return this;
                }

                public ProductCategoryRequest WithCategoryCodeIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.ProductCategory.__TeaqlFields.CATEGORY_CODE_PROPERTY_QUERY));
                    return this;
                }

                public ProductCategoryRequest WithCategoryCodeIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.ProductCategory.__TeaqlFields.CATEGORY_CODE_PROPERTY_QUERY));
                    return this;
                }
                public ProductCategoryRequest WithCategoryCodeNotContaining(string val)
                {
                    _query.AndFilter(Expr.NotContain(global::Generated.Models.ProductCategory.__TeaqlFields.CATEGORY_CODE_PROPERTY_QUERY, val));
                    return this;
                }

                public ProductCategoryRequest WithCategoryCodeStartingWith(string val)
                {
                    _query.AndFilter(Expr.BeginWith(global::Generated.Models.ProductCategory.__TeaqlFields.CATEGORY_CODE_PROPERTY_QUERY, val));
                    return this;
                }

                public ProductCategoryRequest WithCategoryCodeNotStartingWith(string val)
                {
                    _query.AndFilter(Expr.NotBeginWith(global::Generated.Models.ProductCategory.__TeaqlFields.CATEGORY_CODE_PROPERTY_QUERY, val));
                    return this;
                }

                public ProductCategoryRequest WithCategoryCodeEndingWith(string val)
                {
                    _query.AndFilter(Expr.EndWith(global::Generated.Models.ProductCategory.__TeaqlFields.CATEGORY_CODE_PROPERTY_QUERY, val));
                    return this;
                }

                public ProductCategoryRequest WithCategoryCodeNotEndingWith(string val)
                {
                    _query.AndFilter(Expr.NotEndWith(global::Generated.Models.ProductCategory.__TeaqlFields.CATEGORY_CODE_PROPERTY_QUERY, val));
                    return this;
                }

                public ProductCategoryRequest WithCategoryCodeSoundingLike(string val)
                {
                    _query.AndFilter(Expr.SoundLike(global::Generated.Models.ProductCategory.__TeaqlFields.CATEGORY_CODE_PROPERTY_QUERY, val));
                    return this;
                }

                public ProductCategoryRequest WithCreateTimeIs(object val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.ProductCategory.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ProductCategoryRequest WithCreateTimeIsNot(object val)
                {
                    _query.AndFilter(Expr.Ne(global::Generated.Models.ProductCategory.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ProductCategoryRequest WithCreateTimeIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.ProductCategory.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public ProductCategoryRequest WithCreateTimeNotIn(params object[] vals)
                {
                    _query.AndFilter(Expr.NotIn(global::Generated.Models.ProductCategory.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public ProductCategoryRequest WithCreateTimeGreaterThan(object val)
                {
                    _query.AndFilter(Expr.Gt(global::Generated.Models.ProductCategory.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ProductCategoryRequest WithCreateTimeGreaterThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Gte(global::Generated.Models.ProductCategory.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ProductCategoryRequest WithCreateTimeLessThan(object val)
                {
                    _query.AndFilter(Expr.Lt(global::Generated.Models.ProductCategory.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ProductCategoryRequest WithCreateTimeLessThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Lte(global::Generated.Models.ProductCategory.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ProductCategoryRequest WithCreateTimeBetween(object lower, object upper)
                {
                    _query.AndFilter(Expr.Between(global::Generated.Models.ProductCategory.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(lower), TeaqlQueryValue(upper)));
                    return this;
                }

                public ProductCategoryRequest WithCreateTimeIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.ProductCategory.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY));
                    return this;
                }

                public ProductCategoryRequest WithCreateTimeIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.ProductCategory.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY));
                    return this;
                }

                public ProductCategoryRequest WithUpdateTimeIs(object val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.ProductCategory.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ProductCategoryRequest WithUpdateTimeIsNot(object val)
                {
                    _query.AndFilter(Expr.Ne(global::Generated.Models.ProductCategory.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ProductCategoryRequest WithUpdateTimeIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.ProductCategory.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public ProductCategoryRequest WithUpdateTimeNotIn(params object[] vals)
                {
                    _query.AndFilter(Expr.NotIn(global::Generated.Models.ProductCategory.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public ProductCategoryRequest WithUpdateTimeGreaterThan(object val)
                {
                    _query.AndFilter(Expr.Gt(global::Generated.Models.ProductCategory.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ProductCategoryRequest WithUpdateTimeGreaterThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Gte(global::Generated.Models.ProductCategory.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ProductCategoryRequest WithUpdateTimeLessThan(object val)
                {
                    _query.AndFilter(Expr.Lt(global::Generated.Models.ProductCategory.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ProductCategoryRequest WithUpdateTimeLessThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Lte(global::Generated.Models.ProductCategory.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ProductCategoryRequest WithUpdateTimeBetween(object lower, object upper)
                {
                    _query.AndFilter(Expr.Between(global::Generated.Models.ProductCategory.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(lower), TeaqlQueryValue(upper)));
                    return this;
                }

                public ProductCategoryRequest WithUpdateTimeIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.ProductCategory.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY));
                    return this;
                }

                public ProductCategoryRequest WithUpdateTimeIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.ProductCategory.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY));
                    return this;
                }

                public ProductCategoryRequest WithVersionIs(object val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.ProductCategory.__TeaqlFields.VERSION_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ProductCategoryRequest WithVersionIsNot(object val)
                {
                    _query.AndFilter(Expr.Ne(global::Generated.Models.ProductCategory.__TeaqlFields.VERSION_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ProductCategoryRequest WithVersionIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.ProductCategory.__TeaqlFields.VERSION_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public ProductCategoryRequest WithVersionNotIn(params object[] vals)
                {
                    _query.AndFilter(Expr.NotIn(global::Generated.Models.ProductCategory.__TeaqlFields.VERSION_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public ProductCategoryRequest WithVersionGreaterThan(object val)
                {
                    _query.AndFilter(Expr.Gt(global::Generated.Models.ProductCategory.__TeaqlFields.VERSION_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ProductCategoryRequest WithVersionGreaterThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Gte(global::Generated.Models.ProductCategory.__TeaqlFields.VERSION_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ProductCategoryRequest WithVersionLessThan(object val)
                {
                    _query.AndFilter(Expr.Lt(global::Generated.Models.ProductCategory.__TeaqlFields.VERSION_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ProductCategoryRequest WithVersionLessThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Lte(global::Generated.Models.ProductCategory.__TeaqlFields.VERSION_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ProductCategoryRequest WithVersionBetween(object lower, object upper)
                {
                    _query.AndFilter(Expr.Between(global::Generated.Models.ProductCategory.__TeaqlFields.VERSION_PROPERTY_QUERY, TeaqlQueryValue(lower), TeaqlQueryValue(upper)));
                    return this;
                }

                public ProductCategoryRequest WithVersionIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.ProductCategory.__TeaqlFields.VERSION_PROPERTY_QUERY));
                    return this;
                }

                public ProductCategoryRequest WithVersionIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.ProductCategory.__TeaqlFields.VERSION_PROPERTY_QUERY));
                    return this;
                }

                public ProductCategoryRequest OrderByIdAscending()
                {
                    _query.OrderBy(global::Generated.Models.ProductCategory.__TeaqlFields.ID_PROPERTY_QUERY, "asc");
                    return this;
                }

                public ProductCategoryRequest OrderByIdDescending()
                {
                    _query.OrderBy(global::Generated.Models.ProductCategory.__TeaqlFields.ID_PROPERTY_QUERY, "desc");
                    return this;
                }


                public ProductCategoryRequest OrderByNameAscending()
                {
                    _query.OrderBy(global::Generated.Models.ProductCategory.__TeaqlFields.NAME_PROPERTY_QUERY, "asc");
                    return this;
                }

                public ProductCategoryRequest OrderByNameDescending()
                {
                    _query.OrderBy(global::Generated.Models.ProductCategory.__TeaqlFields.NAME_PROPERTY_QUERY, "desc");
                    return this;
                }

                public ProductCategoryRequest OrderByCategoryCodeAscending()
                {
                    _query.OrderBy(global::Generated.Models.ProductCategory.__TeaqlFields.CATEGORY_CODE_PROPERTY_QUERY, "asc");
                    return this;
                }

                public ProductCategoryRequest OrderByCategoryCodeDescending()
                {
                    _query.OrderBy(global::Generated.Models.ProductCategory.__TeaqlFields.CATEGORY_CODE_PROPERTY_QUERY, "desc");
                    return this;
                }

                public ProductCategoryRequest OrderByCreateTimeAscending()
                {
                    _query.OrderBy(global::Generated.Models.ProductCategory.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, "asc");
                    return this;
                }

                public ProductCategoryRequest OrderByCreateTimeDescending()
                {
                    _query.OrderBy(global::Generated.Models.ProductCategory.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, "desc");
                    return this;
                }

                public ProductCategoryRequest OrderByUpdateTimeAscending()
                {
                    _query.OrderBy(global::Generated.Models.ProductCategory.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, "asc");
                    return this;
                }

                public ProductCategoryRequest OrderByUpdateTimeDescending()
                {
                    _query.OrderBy(global::Generated.Models.ProductCategory.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, "desc");
                    return this;
                }

                public ProductCategoryRequest OrderByVersionAscending()
                {
                    _query.OrderBy(global::Generated.Models.ProductCategory.__TeaqlFields.VERSION_PROPERTY_QUERY, "asc");
                    return this;
                }

                public ProductCategoryRequest OrderByVersionDescending()
                {
                    _query.OrderBy(global::Generated.Models.ProductCategory.__TeaqlFields.VERSION_PROPERTY_QUERY, "desc");
                    return this;
                }


        public ProductCategoryRequest Count()
        {
            return CountAs("count");
        }

        public ProductCategoryRequest CountAs(string retName)
        {
            _countRequested = true;
            _query.Aggregate("Count", "id", retName);
            _query.PageCountOperation = new QueryOperation("count", "CountAs", retName);
            return this;
        }

                public ProductCategoryRequest GroupById()
                {
                    _query.GroupBy(global::Generated.Models.ProductCategory.__TeaqlFields.ID_PROPERTY_QUERY);
                    return this;
                }

                public ProductCategoryRequest GroupByIdAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.ProductCategory.__TeaqlFields.ID_PROPERTY_QUERY, retName);
                    return this;
                }
                public ProductCategoryRequest GroupByRetailGroup()
                {
                    _query.GroupBy(global::Generated.Models.ProductCategory.__TeaqlFields.RETAIL_GROUP_PROPERTY_QUERY);
                    return this;
                }

                public ProductCategoryRequest GroupByRetailGroupAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.ProductCategory.__TeaqlFields.RETAIL_GROUP_PROPERTY_QUERY, retName);
                    return this;
                }
                public ProductCategoryRequest GroupByName()
                {
                    _query.GroupBy(global::Generated.Models.ProductCategory.__TeaqlFields.NAME_PROPERTY_QUERY);
                    return this;
                }

                public ProductCategoryRequest GroupByNameAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.ProductCategory.__TeaqlFields.NAME_PROPERTY_QUERY, retName);
                    return this;
                }
                public ProductCategoryRequest GroupByCategoryCode()
                {
                    _query.GroupBy(global::Generated.Models.ProductCategory.__TeaqlFields.CATEGORY_CODE_PROPERTY_QUERY);
                    return this;
                }

                public ProductCategoryRequest GroupByCategoryCodeAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.ProductCategory.__TeaqlFields.CATEGORY_CODE_PROPERTY_QUERY, retName);
                    return this;
                }
                public ProductCategoryRequest GroupByCreateTime()
                {
                    _query.GroupBy(global::Generated.Models.ProductCategory.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY);
                    return this;
                }

                public ProductCategoryRequest GroupByCreateTimeAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.ProductCategory.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, retName);
                    return this;
                }
                public ProductCategoryRequest GroupByUpdateTime()
                {
                    _query.GroupBy(global::Generated.Models.ProductCategory.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY);
                    return this;
                }

                public ProductCategoryRequest GroupByUpdateTimeAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.ProductCategory.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, retName);
                    return this;
                }
                public ProductCategoryRequest GroupByVersion()
                {
                    _query.GroupBy(global::Generated.Models.ProductCategory.__TeaqlFields.VERSION_PROPERTY_QUERY);
                    return this;
                }

                public ProductCategoryRequest GroupByVersionAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.ProductCategory.__TeaqlFields.VERSION_PROPERTY_QUERY, retName);
                    return this;
                }
                public ProductCategoryRequest SelectStockItemList()
                {
                    return SelectStockItemListWith(new StockItemRequest());
                }

                public ProductCategoryRequest SelectStockItemListWith(StockItemRequest child)
                {
                    _query.RelationQuery("StockItemList", "StockItem", "product_category", true, child.GetQuery());
                    _query.RelationLoads[^1] = _query.RelationLoads[^1] with {
                        Operation = new QueryOperation("relation", "SelectStockItemListWith", Relation: "StockItemList")
                    };
                    return this;
                }
                public ProductCategoryRequest HaveStockItems()
                    => WithStockItemListMatching(new StockItemRequest());

                public ProductCategoryRequest HaveNoStockItems()
                    => WithoutStockItemListMatching(new StockItemRequest());

                public ProductCategoryRequest WithStockItemListMatching(StockItemRequest child)
                {
                    _query.AndFilter(Expr.InSubquery("id", GeneratedRuntimeModule.Module.Metadata.GetEntity("StockItem")!, child.GetQuery(), "product_category"));
                    return this;
                }

                public ProductCategoryRequest WithoutStockItemListMatching(StockItemRequest child)
                {
                    _query.AndFilter(Expr.NotInSubquery("id", GeneratedRuntimeModule.Module.Metadata.GetEntity("StockItem")!, child.GetQuery(), "product_category"));
                    return this;
                }
                public ProductCategoryRequest CountStockItems()
                    => CountStockItemsAs("countStockItems");

                public ProductCategoryRequest CountStockItemsAs(string alias)
                {
                    CountStockItemsWith(alias, new StockItemRequest());
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("count", "CountStockItemsAs", alias, "StockItemList")
                    };
                    return this;
                }

                public ProductCategoryRequest CountStockItemsWith(string alias, StockItemRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.CountField("id", alias);
                    _query.RelationAggregate("StockItemList", "StockItem", "product_category", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("count", "CountStockItemsWith", alias, "StockItemList")
                    };
                    return this;
                }


                public ProductCategoryRequest StatsFromStockItems(StockItemRequest child)
                    => StatsFromStockItemsAs("refinements", child);

                public ProductCategoryRequest StatsFromStockItemsAs(string alias, StockItemRequest child, bool singleResult = false)
                {
                    _query.StatsFrom("StockItemList", alias, child.GetQuery(), singleResult,
                        new QueryOperation("aggregate", "StatsFromStockItemsAs", alias, "StockItemList"));
                    return this;
                }
                public ProductCategoryRequest FacetByRetailGroupAs(
                    string name, RetailGroupRequest request,
                    bool includeAllFacets = true)
                {
                    _query.Facets.Add(new FacetRequest(
                        name, global::Generated.Models.ProductCategory.__TeaqlFields.RETAIL_GROUP_PROPERTY_MEMBER, request.GetQuery(), includeAllFacets) {
                        Operation = new QueryOperation("facet", "FacetByRetailGroupAs", name, global::Generated.Models.ProductCategory.__TeaqlFields.RETAIL_GROUP_PROPERTY_QUERY)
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

        private async Task<Generated.Models.ProductCategory?> ExecuteForOneInternalAsync(UserContext context)
        {
            var entities = await ExecuteTypedListInternalAsync(context, true);
            return entities.Count == 0 ? null : entities[0];
        }

        private Task<SmartList<Generated.Models.ProductCategory>> ExecuteForListWithMetadataInternalAsync(UserContext context)
            => ExecuteTypedListInternalAsync(context, false);

        private async Task<SmartList<Generated.Models.ProductCategory>> ExecuteTypedListInternalAsync(UserContext context, bool limitOne)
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
            var entities = new SmartList<Generated.Models.ProductCategory>() {
                TotalCount = result.TotalCount, Aggregations = result.Aggregations,
                Summary = result.Summary, Facets = result.Facets
            };
            foreach (var row in result)
                entities.Add(Generated.Models.ProductCategory.FromRecord(row, new EntityRoot()));
            global::TeaQL.Runtime.EntityQueryProperties.CaptureList(entities, request.Query);
            return entities;
        }

        private IAsyncEnumerable<Generated.Models.ProductCategory> ExecuteForStreamInternalAsync(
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
                    Generated.Models.ProductCategory.FromRecord(row, new EntityRoot()), request.Query),
                chunkSize, cancellationToken);
        }

        private void EnsureIntent()
        {
            _ = new QueryIntent(_comment, _purpose);
        }

    }

    public sealed class ExecutableProductCategoryRequest
    {
        private readonly Func<UserContext, Task<QueryResult>> _executeForRows;
        private readonly Func<UserContext, Task<Generated.Models.ProductCategory?>> _executeForOne;
        private readonly Func<UserContext, Task<SmartList<Generated.Models.ProductCategory>>> _executeForList;
        private readonly Func<UserContext, int, CancellationToken, IAsyncEnumerable<Generated.Models.ProductCategory>> _executeForStream;
        private readonly Action<string> _comment;
        private readonly Action _ensureIntent;

        internal ExecutableProductCategoryRequest(
            Func<UserContext, Task<QueryResult>> executeForRows,
            Func<UserContext, Task<Generated.Models.ProductCategory?>> executeForOne,
            Func<UserContext, Task<SmartList<Generated.Models.ProductCategory>>> executeForList,
            Func<UserContext, int, CancellationToken, IAsyncEnumerable<Generated.Models.ProductCategory>> executeForStream,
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

        public ExecutableProductCategoryRequest Comment(string c)
        {
            _comment(c);
            return this;
        }

        public async Task<Generated.Models.ProductCategory> NewEntityAsync(UserContext context)
        {
            _ensureIntent();
            ArgumentNullException.ThrowIfNull(context);
            var identity = checked((long)await context.NextIdAsync("ProductCategory").ConfigureAwait(false));
            return context.InitializeEntity("ProductCategory", Generated.Models.ProductCategory.TeaqlNewWithReservedId(identity),
                entity => entity.TeaqlValidateReservedIdentity(identity));
        }
        public Task<QueryResult> ExecuteForRowsAsync(UserContext context)
            => _executeForRows(context);

        public Task<SmartList<Generated.Models.ProductCategory>> ExecuteForListAsync(UserContext context)
            => _executeForList(context);

        public IAsyncEnumerable<Generated.Models.ProductCategory> ExecuteForStreamAsync(
            UserContext context,
            int chunkSize = 1000,
            CancellationToken cancellationToken = default)
            => _executeForStream(context, chunkSize, cancellationToken);

        public Task<Generated.Models.ProductCategory?> ExecuteForOneAsync(
            UserContext context)
            => _executeForOne(context);
    }

}