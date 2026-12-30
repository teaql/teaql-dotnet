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
    public class StockItemRequest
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

        public StockItemRequest()
        {
            _query = new SelectQuery("StockItem");
            _query.Project("id");
            _query.Project("version");
            _query.AndFilter(new FilterExpression { Operator = "gt", Field = "version", Expected = 0L });
        }

        public SelectQuery GetQuery() => _query;

        public StockItemRequest FilterByJson(string source, Action<DynamicSearchWarning>? warn = null)
        {
            var result = DynamicSearch.MergeGeneratedScalar(_query, source, GeneratedSearchModels.Models, warn);
            _query = result.Query;
            _dynamicSearchWarnings.AddRange(result.Warnings);
            return this;
        }

        public IReadOnlyList<DynamicSearchWarning> DynamicSearchWarnings => _dynamicSearchWarnings.ToArray();

        public StockItemRequest WithDeletedRows()
        {
            _query.Filters.RemoveAll(filter => filter.Field == "version" && filter.Operator == "gt");
            return this;
        }

        public StockItemRequest DeletedRowsOnly()
        {
            WithDeletedRows();
            _query.AndFilter(new FilterExpression { Operator = "lt", Field = "version", Expected = 0L });
            return this;
        }

        public StockItemRequest Comment(string c)
        {
            _query.Comment(c);
            _comment = c;
            return this;
        }

        public ExecutableStockItemRequest Purpose(string p)
        {
            p = QueryIntent.RequirePurpose(p);
            _query.Purpose(p);
            _purpose = p;
            return new ExecutableStockItemRequest(
                ExecuteForListInternalAsync,
                ExecuteForOneInternalAsync,
                ExecuteForListWithMetadataInternalAsync,
                ExecuteForStreamInternalAsync,
                c => Comment(c),
                EnsureIntent);
        }

        public StockItemRequest OptimizeForContinuousPageFetch()
        {
            _query.OptimizeForContinuousPageFetch();
            return this;
        }

        public StockItemRequest OptimizeForContinuousPageFetchWith(string namespaceName, int ttlSeconds)
        {
            _query.OptimizeForContinuousPageFetchWith(namespaceName, ttlSeconds);
            return this;
        }

        public StockItemRequest OptimizePaginationWithIdSet()
        {
            _query.OptimizePaginationWithIdSet();
            return this;
        }

        public StockItemRequest OptimizePaginationWithIdSet(string namespaceName, int ttlSeconds, int maxIds)
        {
            _query.OptimizePaginationWithIdSet(namespaceName, ttlSeconds, maxIds);
            return this;
        }

        public StockItemRequest TopNProbeParentThreshold(int threshold)
        {
            _query.TopNProbeParentThreshold(threshold);
            return this;
        }

        public StockItemRequest Limit(int n)
        {
            _query.Limit(n);
            return this;
        }

        public StockItemRequest Offset(int n)
        {
            _query.Offset(n);
            return this;
        }

        public StockItemRequest SelectSelfFields()
        {
            _query.Project(global::Generated.Models.StockItem.__TeaqlFields.ID_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.StockItem.__TeaqlFields.PRODUCT_CATEGORY_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.StockItem.__TeaqlFields.SKU_CODE_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.StockItem.__TeaqlFields.NAME_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.StockItem.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.StockItem.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.StockItem.__TeaqlFields.VERSION_PROPERTY_QUERY);
            return this;
        }

                public StockItemRequest SelectId()
                {
                    _query.Project(global::Generated.Models.StockItem.__TeaqlFields.ID_PROPERTY_QUERY);
                    return this;
                }


                public StockItemRequest SelectSkuCode()
                {
                    _query.Project(global::Generated.Models.StockItem.__TeaqlFields.SKU_CODE_PROPERTY_QUERY);
                    return this;
                }

                public StockItemRequest SelectName()
                {
                    _query.Project(global::Generated.Models.StockItem.__TeaqlFields.NAME_PROPERTY_QUERY);
                    return this;
                }

                public StockItemRequest SelectCreateTime()
                {
                    _query.Project(global::Generated.Models.StockItem.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY);
                    return this;
                }

                public StockItemRequest SelectUpdateTime()
                {
                    _query.Project(global::Generated.Models.StockItem.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY);
                    return this;
                }

                public StockItemRequest SelectVersion()
                {
                    _query.Project(global::Generated.Models.StockItem.__TeaqlFields.VERSION_PROPERTY_QUERY);
                    return this;
                }

                public StockItemRequest SelectProductCategory()
                {
                    return SelectProductCategoryWith(new ProductCategoryRequest());
                }

                public StockItemRequest SelectProductCategoryWith(ProductCategoryRequest related)
                {
                    _query.Project(global::Generated.Models.StockItem.__TeaqlFields.PRODUCT_CATEGORY_PROPERTY_QUERY);
                    _query.ForwardRelationQuery(global::Generated.Models.StockItem.__TeaqlFields.PRODUCT_CATEGORY_PROPERTY_MEMBER, "ProductCategory", global::Generated.Models.StockItem.__TeaqlFields.PRODUCT_CATEGORY_PROPERTY_QUERY, related.GetQuery());
                    _query.RelationLoads[^1] = _query.RelationLoads[^1] with {
                        Operation = new QueryOperation("relation", "SelectProductCategoryWith", Relation: global::Generated.Models.StockItem.__TeaqlFields.PRODUCT_CATEGORY_PROPERTY_MEMBER)
                    };
                    return this;
                }
                public StockItemRequest WithProductCategoryMatching(ProductCategoryRequest related)
                {
                    _query.AndFilter(Expr.InSubquery(global::Generated.Models.StockItem.__TeaqlFields.PRODUCT_CATEGORY_PROPERTY_QUERY, GeneratedRuntimeModule.Module.Metadata.GetEntity("ProductCategory")!, related.GetQuery(), "id"));
                    return this;
                }

                public StockItemRequest WithoutProductCategoryMatching(ProductCategoryRequest related)
                {
                    _query.AndFilter(Expr.NotInSubquery(global::Generated.Models.StockItem.__TeaqlFields.PRODUCT_CATEGORY_PROPERTY_QUERY, GeneratedRuntimeModule.Module.Metadata.GetEntity("ProductCategory")!, related.GetQuery(), "id"));
                    return this;
                }

                public StockItemRequest WithIdIs(object val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.StockItem.__TeaqlFields.ID_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public StockItemRequest WithIdIsNot(object val)
                {
                    _query.AndFilter(Expr.Ne(global::Generated.Models.StockItem.__TeaqlFields.ID_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public StockItemRequest WithIdIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.StockItem.__TeaqlFields.ID_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public StockItemRequest WithIdNotIn(params object[] vals)
                {
                    _query.AndFilter(Expr.NotIn(global::Generated.Models.StockItem.__TeaqlFields.ID_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public StockItemRequest WithIdGreaterThan(object val)
                {
                    _query.AndFilter(Expr.Gt(global::Generated.Models.StockItem.__TeaqlFields.ID_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public StockItemRequest WithIdGreaterThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Gte(global::Generated.Models.StockItem.__TeaqlFields.ID_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public StockItemRequest WithIdLessThan(object val)
                {
                    _query.AndFilter(Expr.Lt(global::Generated.Models.StockItem.__TeaqlFields.ID_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public StockItemRequest WithIdLessThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Lte(global::Generated.Models.StockItem.__TeaqlFields.ID_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public StockItemRequest WithIdBetween(object lower, object upper)
                {
                    _query.AndFilter(Expr.Between(global::Generated.Models.StockItem.__TeaqlFields.ID_PROPERTY_QUERY, TeaqlQueryValue(lower), TeaqlQueryValue(upper)));
                    return this;
                }

                public StockItemRequest WithIdIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.StockItem.__TeaqlFields.ID_PROPERTY_QUERY));
                    return this;
                }

                public StockItemRequest WithIdIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.StockItem.__TeaqlFields.ID_PROPERTY_QUERY));
                    return this;
                }

                public StockItemRequest FilterByProductCategory(object val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.StockItem.__TeaqlFields.PRODUCT_CATEGORY_PROPERTY_QUERY, val));
                    return this;
                }

                public StockItemRequest FilterByProductCategoryIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.StockItem.__TeaqlFields.PRODUCT_CATEGORY_PROPERTY_QUERY, vals));
                    return this;
                }

                public StockItemRequest WithProductCategoryIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.StockItem.__TeaqlFields.PRODUCT_CATEGORY_PROPERTY_QUERY));
                    return this;
                }

                public StockItemRequest WithProductCategoryIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.StockItem.__TeaqlFields.PRODUCT_CATEGORY_PROPERTY_QUERY));
                    return this;
                }

                public StockItemRequest WithSkuCodeContaining(string val)
                {
                    _query.AndFilter(Expr.Contain(global::Generated.Models.StockItem.__TeaqlFields.SKU_CODE_PROPERTY_QUERY, val));
                    return this;
                }

                public StockItemRequest WithSkuCodeIs(string val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.StockItem.__TeaqlFields.SKU_CODE_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }
                public StockItemRequest WithSkuCodeIsNot(object val)
                {
                    _query.AndFilter(Expr.Ne(global::Generated.Models.StockItem.__TeaqlFields.SKU_CODE_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public StockItemRequest WithSkuCodeIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.StockItem.__TeaqlFields.SKU_CODE_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public StockItemRequest WithSkuCodeNotIn(params object[] vals)
                {
                    _query.AndFilter(Expr.NotIn(global::Generated.Models.StockItem.__TeaqlFields.SKU_CODE_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public StockItemRequest WithSkuCodeGreaterThan(object val)
                {
                    _query.AndFilter(Expr.Gt(global::Generated.Models.StockItem.__TeaqlFields.SKU_CODE_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public StockItemRequest WithSkuCodeGreaterThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Gte(global::Generated.Models.StockItem.__TeaqlFields.SKU_CODE_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public StockItemRequest WithSkuCodeLessThan(object val)
                {
                    _query.AndFilter(Expr.Lt(global::Generated.Models.StockItem.__TeaqlFields.SKU_CODE_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public StockItemRequest WithSkuCodeLessThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Lte(global::Generated.Models.StockItem.__TeaqlFields.SKU_CODE_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public StockItemRequest WithSkuCodeBetween(object lower, object upper)
                {
                    _query.AndFilter(Expr.Between(global::Generated.Models.StockItem.__TeaqlFields.SKU_CODE_PROPERTY_QUERY, TeaqlQueryValue(lower), TeaqlQueryValue(upper)));
                    return this;
                }

                public StockItemRequest WithSkuCodeIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.StockItem.__TeaqlFields.SKU_CODE_PROPERTY_QUERY));
                    return this;
                }

                public StockItemRequest WithSkuCodeIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.StockItem.__TeaqlFields.SKU_CODE_PROPERTY_QUERY));
                    return this;
                }
                public StockItemRequest WithSkuCodeNotContaining(string val)
                {
                    _query.AndFilter(Expr.NotContain(global::Generated.Models.StockItem.__TeaqlFields.SKU_CODE_PROPERTY_QUERY, val));
                    return this;
                }

                public StockItemRequest WithSkuCodeStartingWith(string val)
                {
                    _query.AndFilter(Expr.BeginWith(global::Generated.Models.StockItem.__TeaqlFields.SKU_CODE_PROPERTY_QUERY, val));
                    return this;
                }

                public StockItemRequest WithSkuCodeNotStartingWith(string val)
                {
                    _query.AndFilter(Expr.NotBeginWith(global::Generated.Models.StockItem.__TeaqlFields.SKU_CODE_PROPERTY_QUERY, val));
                    return this;
                }

                public StockItemRequest WithSkuCodeEndingWith(string val)
                {
                    _query.AndFilter(Expr.EndWith(global::Generated.Models.StockItem.__TeaqlFields.SKU_CODE_PROPERTY_QUERY, val));
                    return this;
                }

                public StockItemRequest WithSkuCodeNotEndingWith(string val)
                {
                    _query.AndFilter(Expr.NotEndWith(global::Generated.Models.StockItem.__TeaqlFields.SKU_CODE_PROPERTY_QUERY, val));
                    return this;
                }

                public StockItemRequest WithSkuCodeSoundingLike(string val)
                {
                    _query.AndFilter(Expr.SoundLike(global::Generated.Models.StockItem.__TeaqlFields.SKU_CODE_PROPERTY_QUERY, val));
                    return this;
                }

                public StockItemRequest WithNameContaining(string val)
                {
                    _query.AndFilter(Expr.Contain(global::Generated.Models.StockItem.__TeaqlFields.NAME_PROPERTY_QUERY, val));
                    return this;
                }

                public StockItemRequest WithNameIs(string val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.StockItem.__TeaqlFields.NAME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }
                public StockItemRequest WithNameIsNot(object val)
                {
                    _query.AndFilter(Expr.Ne(global::Generated.Models.StockItem.__TeaqlFields.NAME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public StockItemRequest WithNameIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.StockItem.__TeaqlFields.NAME_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public StockItemRequest WithNameNotIn(params object[] vals)
                {
                    _query.AndFilter(Expr.NotIn(global::Generated.Models.StockItem.__TeaqlFields.NAME_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public StockItemRequest WithNameGreaterThan(object val)
                {
                    _query.AndFilter(Expr.Gt(global::Generated.Models.StockItem.__TeaqlFields.NAME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public StockItemRequest WithNameGreaterThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Gte(global::Generated.Models.StockItem.__TeaqlFields.NAME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public StockItemRequest WithNameLessThan(object val)
                {
                    _query.AndFilter(Expr.Lt(global::Generated.Models.StockItem.__TeaqlFields.NAME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public StockItemRequest WithNameLessThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Lte(global::Generated.Models.StockItem.__TeaqlFields.NAME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public StockItemRequest WithNameBetween(object lower, object upper)
                {
                    _query.AndFilter(Expr.Between(global::Generated.Models.StockItem.__TeaqlFields.NAME_PROPERTY_QUERY, TeaqlQueryValue(lower), TeaqlQueryValue(upper)));
                    return this;
                }

                public StockItemRequest WithNameIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.StockItem.__TeaqlFields.NAME_PROPERTY_QUERY));
                    return this;
                }

                public StockItemRequest WithNameIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.StockItem.__TeaqlFields.NAME_PROPERTY_QUERY));
                    return this;
                }
                public StockItemRequest WithNameNotContaining(string val)
                {
                    _query.AndFilter(Expr.NotContain(global::Generated.Models.StockItem.__TeaqlFields.NAME_PROPERTY_QUERY, val));
                    return this;
                }

                public StockItemRequest WithNameStartingWith(string val)
                {
                    _query.AndFilter(Expr.BeginWith(global::Generated.Models.StockItem.__TeaqlFields.NAME_PROPERTY_QUERY, val));
                    return this;
                }

                public StockItemRequest WithNameNotStartingWith(string val)
                {
                    _query.AndFilter(Expr.NotBeginWith(global::Generated.Models.StockItem.__TeaqlFields.NAME_PROPERTY_QUERY, val));
                    return this;
                }

                public StockItemRequest WithNameEndingWith(string val)
                {
                    _query.AndFilter(Expr.EndWith(global::Generated.Models.StockItem.__TeaqlFields.NAME_PROPERTY_QUERY, val));
                    return this;
                }

                public StockItemRequest WithNameNotEndingWith(string val)
                {
                    _query.AndFilter(Expr.NotEndWith(global::Generated.Models.StockItem.__TeaqlFields.NAME_PROPERTY_QUERY, val));
                    return this;
                }

                public StockItemRequest WithNameSoundingLike(string val)
                {
                    _query.AndFilter(Expr.SoundLike(global::Generated.Models.StockItem.__TeaqlFields.NAME_PROPERTY_QUERY, val));
                    return this;
                }

                public StockItemRequest WithCreateTimeIs(object val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.StockItem.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public StockItemRequest WithCreateTimeIsNot(object val)
                {
                    _query.AndFilter(Expr.Ne(global::Generated.Models.StockItem.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public StockItemRequest WithCreateTimeIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.StockItem.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public StockItemRequest WithCreateTimeNotIn(params object[] vals)
                {
                    _query.AndFilter(Expr.NotIn(global::Generated.Models.StockItem.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public StockItemRequest WithCreateTimeGreaterThan(object val)
                {
                    _query.AndFilter(Expr.Gt(global::Generated.Models.StockItem.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public StockItemRequest WithCreateTimeGreaterThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Gte(global::Generated.Models.StockItem.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public StockItemRequest WithCreateTimeLessThan(object val)
                {
                    _query.AndFilter(Expr.Lt(global::Generated.Models.StockItem.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public StockItemRequest WithCreateTimeLessThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Lte(global::Generated.Models.StockItem.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public StockItemRequest WithCreateTimeBetween(object lower, object upper)
                {
                    _query.AndFilter(Expr.Between(global::Generated.Models.StockItem.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(lower), TeaqlQueryValue(upper)));
                    return this;
                }

                public StockItemRequest WithCreateTimeIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.StockItem.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY));
                    return this;
                }

                public StockItemRequest WithCreateTimeIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.StockItem.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY));
                    return this;
                }

                public StockItemRequest WithUpdateTimeIs(object val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.StockItem.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public StockItemRequest WithUpdateTimeIsNot(object val)
                {
                    _query.AndFilter(Expr.Ne(global::Generated.Models.StockItem.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public StockItemRequest WithUpdateTimeIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.StockItem.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public StockItemRequest WithUpdateTimeNotIn(params object[] vals)
                {
                    _query.AndFilter(Expr.NotIn(global::Generated.Models.StockItem.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public StockItemRequest WithUpdateTimeGreaterThan(object val)
                {
                    _query.AndFilter(Expr.Gt(global::Generated.Models.StockItem.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public StockItemRequest WithUpdateTimeGreaterThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Gte(global::Generated.Models.StockItem.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public StockItemRequest WithUpdateTimeLessThan(object val)
                {
                    _query.AndFilter(Expr.Lt(global::Generated.Models.StockItem.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public StockItemRequest WithUpdateTimeLessThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Lte(global::Generated.Models.StockItem.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public StockItemRequest WithUpdateTimeBetween(object lower, object upper)
                {
                    _query.AndFilter(Expr.Between(global::Generated.Models.StockItem.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(lower), TeaqlQueryValue(upper)));
                    return this;
                }

                public StockItemRequest WithUpdateTimeIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.StockItem.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY));
                    return this;
                }

                public StockItemRequest WithUpdateTimeIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.StockItem.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY));
                    return this;
                }

                public StockItemRequest WithVersionIs(object val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.StockItem.__TeaqlFields.VERSION_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public StockItemRequest WithVersionIsNot(object val)
                {
                    _query.AndFilter(Expr.Ne(global::Generated.Models.StockItem.__TeaqlFields.VERSION_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public StockItemRequest WithVersionIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.StockItem.__TeaqlFields.VERSION_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public StockItemRequest WithVersionNotIn(params object[] vals)
                {
                    _query.AndFilter(Expr.NotIn(global::Generated.Models.StockItem.__TeaqlFields.VERSION_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public StockItemRequest WithVersionGreaterThan(object val)
                {
                    _query.AndFilter(Expr.Gt(global::Generated.Models.StockItem.__TeaqlFields.VERSION_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public StockItemRequest WithVersionGreaterThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Gte(global::Generated.Models.StockItem.__TeaqlFields.VERSION_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public StockItemRequest WithVersionLessThan(object val)
                {
                    _query.AndFilter(Expr.Lt(global::Generated.Models.StockItem.__TeaqlFields.VERSION_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public StockItemRequest WithVersionLessThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Lte(global::Generated.Models.StockItem.__TeaqlFields.VERSION_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public StockItemRequest WithVersionBetween(object lower, object upper)
                {
                    _query.AndFilter(Expr.Between(global::Generated.Models.StockItem.__TeaqlFields.VERSION_PROPERTY_QUERY, TeaqlQueryValue(lower), TeaqlQueryValue(upper)));
                    return this;
                }

                public StockItemRequest WithVersionIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.StockItem.__TeaqlFields.VERSION_PROPERTY_QUERY));
                    return this;
                }

                public StockItemRequest WithVersionIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.StockItem.__TeaqlFields.VERSION_PROPERTY_QUERY));
                    return this;
                }

                public StockItemRequest OrderByIdAscending()
                {
                    _query.OrderBy(global::Generated.Models.StockItem.__TeaqlFields.ID_PROPERTY_QUERY, "asc");
                    return this;
                }

                public StockItemRequest OrderByIdDescending()
                {
                    _query.OrderBy(global::Generated.Models.StockItem.__TeaqlFields.ID_PROPERTY_QUERY, "desc");
                    return this;
                }


                public StockItemRequest OrderBySkuCodeAscending()
                {
                    _query.OrderBy(global::Generated.Models.StockItem.__TeaqlFields.SKU_CODE_PROPERTY_QUERY, "asc");
                    return this;
                }

                public StockItemRequest OrderBySkuCodeDescending()
                {
                    _query.OrderBy(global::Generated.Models.StockItem.__TeaqlFields.SKU_CODE_PROPERTY_QUERY, "desc");
                    return this;
                }

                public StockItemRequest OrderByNameAscending()
                {
                    _query.OrderBy(global::Generated.Models.StockItem.__TeaqlFields.NAME_PROPERTY_QUERY, "asc");
                    return this;
                }

                public StockItemRequest OrderByNameDescending()
                {
                    _query.OrderBy(global::Generated.Models.StockItem.__TeaqlFields.NAME_PROPERTY_QUERY, "desc");
                    return this;
                }

                public StockItemRequest OrderByCreateTimeAscending()
                {
                    _query.OrderBy(global::Generated.Models.StockItem.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, "asc");
                    return this;
                }

                public StockItemRequest OrderByCreateTimeDescending()
                {
                    _query.OrderBy(global::Generated.Models.StockItem.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, "desc");
                    return this;
                }

                public StockItemRequest OrderByUpdateTimeAscending()
                {
                    _query.OrderBy(global::Generated.Models.StockItem.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, "asc");
                    return this;
                }

                public StockItemRequest OrderByUpdateTimeDescending()
                {
                    _query.OrderBy(global::Generated.Models.StockItem.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, "desc");
                    return this;
                }

                public StockItemRequest OrderByVersionAscending()
                {
                    _query.OrderBy(global::Generated.Models.StockItem.__TeaqlFields.VERSION_PROPERTY_QUERY, "asc");
                    return this;
                }

                public StockItemRequest OrderByVersionDescending()
                {
                    _query.OrderBy(global::Generated.Models.StockItem.__TeaqlFields.VERSION_PROPERTY_QUERY, "desc");
                    return this;
                }


        public StockItemRequest Count()
        {
            return CountAs("count");
        }

        public StockItemRequest CountAs(string retName)
        {
            _countRequested = true;
            _query.Aggregate("Count", "id", retName);
            _query.PageCountOperation = new QueryOperation("count", "CountAs", retName);
            return this;
        }

                public StockItemRequest GroupById()
                {
                    _query.GroupBy(global::Generated.Models.StockItem.__TeaqlFields.ID_PROPERTY_QUERY);
                    return this;
                }

                public StockItemRequest GroupByIdAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.StockItem.__TeaqlFields.ID_PROPERTY_QUERY, retName);
                    return this;
                }
                public StockItemRequest GroupByProductCategory()
                {
                    _query.GroupBy(global::Generated.Models.StockItem.__TeaqlFields.PRODUCT_CATEGORY_PROPERTY_QUERY);
                    return this;
                }

                public StockItemRequest GroupByProductCategoryAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.StockItem.__TeaqlFields.PRODUCT_CATEGORY_PROPERTY_QUERY, retName);
                    return this;
                }
                public StockItemRequest GroupBySkuCode()
                {
                    _query.GroupBy(global::Generated.Models.StockItem.__TeaqlFields.SKU_CODE_PROPERTY_QUERY);
                    return this;
                }

                public StockItemRequest GroupBySkuCodeAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.StockItem.__TeaqlFields.SKU_CODE_PROPERTY_QUERY, retName);
                    return this;
                }
                public StockItemRequest GroupByName()
                {
                    _query.GroupBy(global::Generated.Models.StockItem.__TeaqlFields.NAME_PROPERTY_QUERY);
                    return this;
                }

                public StockItemRequest GroupByNameAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.StockItem.__TeaqlFields.NAME_PROPERTY_QUERY, retName);
                    return this;
                }
                public StockItemRequest GroupByCreateTime()
                {
                    _query.GroupBy(global::Generated.Models.StockItem.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY);
                    return this;
                }

                public StockItemRequest GroupByCreateTimeAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.StockItem.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, retName);
                    return this;
                }
                public StockItemRequest GroupByUpdateTime()
                {
                    _query.GroupBy(global::Generated.Models.StockItem.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY);
                    return this;
                }

                public StockItemRequest GroupByUpdateTimeAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.StockItem.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, retName);
                    return this;
                }
                public StockItemRequest GroupByVersion()
                {
                    _query.GroupBy(global::Generated.Models.StockItem.__TeaqlFields.VERSION_PROPERTY_QUERY);
                    return this;
                }

                public StockItemRequest GroupByVersionAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.StockItem.__TeaqlFields.VERSION_PROPERTY_QUERY, retName);
                    return this;
                }
                public StockItemRequest SelectSalesLineList()
                {
                    return SelectSalesLineListWith(new SalesLineRequest());
                }

                public StockItemRequest SelectSalesLineListWith(SalesLineRequest child)
                {
                    _query.RelationQuery("SalesLineList", "SalesLine", "stock_item", true, child.GetQuery());
                    _query.RelationLoads[^1] = _query.RelationLoads[^1] with {
                        Operation = new QueryOperation("relation", "SelectSalesLineListWith", Relation: "SalesLineList")
                    };
                    return this;
                }
                public StockItemRequest HaveSalesLines()
                    => WithSalesLineListMatching(new SalesLineRequest());

                public StockItemRequest HaveNoSalesLines()
                    => WithoutSalesLineListMatching(new SalesLineRequest());

                public StockItemRequest WithSalesLineListMatching(SalesLineRequest child)
                {
                    _query.AndFilter(Expr.InSubquery("id", GeneratedRuntimeModule.Module.Metadata.GetEntity("SalesLine")!, child.GetQuery(), "stock_item"));
                    return this;
                }

                public StockItemRequest WithoutSalesLineListMatching(SalesLineRequest child)
                {
                    _query.AndFilter(Expr.NotInSubquery("id", GeneratedRuntimeModule.Module.Metadata.GetEntity("SalesLine")!, child.GetQuery(), "stock_item"));
                    return this;
                }
                public StockItemRequest CountSalesLines()
                    => CountSalesLinesAs("countSalesLines");

                public StockItemRequest CountSalesLinesAs(string alias)
                {
                    CountSalesLinesWith(alias, new SalesLineRequest());
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("count", "CountSalesLinesAs", alias, "SalesLineList")
                    };
                    return this;
                }

                public StockItemRequest CountSalesLinesWith(string alias, SalesLineRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.CountField("id", alias);
                    _query.RelationAggregate("SalesLineList", "SalesLine", "stock_item", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("count", "CountSalesLinesWith", alias, "SalesLineList")
                    };
                    return this;
                }

                public StockItemRequest MinQuantityOfSalesLines()
                    => MinQuantityOfSalesLinesAs("minOfQuantityOfSalesLines", new SalesLineRequest());

                public StockItemRequest MinQuantityOfSalesLinesAs(string alias, SalesLineRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("min", "quantity", alias);
                    _query.RelationAggregate("SalesLineList", "SalesLine", "stock_item", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "MinQuantityOfSalesLinesAs", alias, "SalesLineList")
                    };
                    return this;
                }
                public StockItemRequest MaxQuantityOfSalesLines()
                    => MaxQuantityOfSalesLinesAs("maxOfQuantityOfSalesLines", new SalesLineRequest());

                public StockItemRequest MaxQuantityOfSalesLinesAs(string alias, SalesLineRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("max", "quantity", alias);
                    _query.RelationAggregate("SalesLineList", "SalesLine", "stock_item", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "MaxQuantityOfSalesLinesAs", alias, "SalesLineList")
                    };
                    return this;
                }
                public StockItemRequest SumQuantityOfSalesLines()
                    => SumQuantityOfSalesLinesAs("sumOfQuantityOfSalesLines", new SalesLineRequest());

                public StockItemRequest SumQuantityOfSalesLinesAs(string alias, SalesLineRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("sum", "quantity", alias);
                    _query.RelationAggregate("SalesLineList", "SalesLine", "stock_item", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SumQuantityOfSalesLinesAs", alias, "SalesLineList")
                    };
                    return this;
                }
                public StockItemRequest AvgQuantityOfSalesLines()
                    => AvgQuantityOfSalesLinesAs("avgOfQuantityOfSalesLines", new SalesLineRequest());

                public StockItemRequest AvgQuantityOfSalesLinesAs(string alias, SalesLineRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("avg", "quantity", alias);
                    _query.RelationAggregate("SalesLineList", "SalesLine", "stock_item", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "AvgQuantityOfSalesLinesAs", alias, "SalesLineList")
                    };
                    return this;
                }
                public StockItemRequest StandardDeviationQuantityOfSalesLines()
                    => StandardDeviationQuantityOfSalesLinesAs("standardDeviationOfQuantityOfSalesLines", new SalesLineRequest());

                public StockItemRequest StandardDeviationQuantityOfSalesLinesAs(string alias, SalesLineRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("stddev", "quantity", alias);
                    _query.RelationAggregate("SalesLineList", "SalesLine", "stock_item", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "StandardDeviationQuantityOfSalesLinesAs", alias, "SalesLineList")
                    };
                    return this;
                }
                public StockItemRequest SquareRootOfPopulationStandardDeviationQuantityOfSalesLines()
                    => SquareRootOfPopulationStandardDeviationQuantityOfSalesLinesAs("squareRootOfPopulationStandardDeviationOfQuantityOfSalesLines", new SalesLineRequest());

                public StockItemRequest SquareRootOfPopulationStandardDeviationQuantityOfSalesLinesAs(string alias, SalesLineRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("stddev_pop", "quantity", alias);
                    _query.RelationAggregate("SalesLineList", "SalesLine", "stock_item", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SquareRootOfPopulationStandardDeviationQuantityOfSalesLinesAs", alias, "SalesLineList")
                    };
                    return this;
                }
                public StockItemRequest SampleVarianceQuantityOfSalesLines()
                    => SampleVarianceQuantityOfSalesLinesAs("sampleVarianceOfQuantityOfSalesLines", new SalesLineRequest());

                public StockItemRequest SampleVarianceQuantityOfSalesLinesAs(string alias, SalesLineRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("var_samp", "quantity", alias);
                    _query.RelationAggregate("SalesLineList", "SalesLine", "stock_item", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SampleVarianceQuantityOfSalesLinesAs", alias, "SalesLineList")
                    };
                    return this;
                }
                public StockItemRequest SamplePopulationVarianceQuantityOfSalesLines()
                    => SamplePopulationVarianceQuantityOfSalesLinesAs("samplePopulationVarianceOfQuantityOfSalesLines", new SalesLineRequest());

                public StockItemRequest SamplePopulationVarianceQuantityOfSalesLinesAs(string alias, SalesLineRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("var_pop", "quantity", alias);
                    _query.RelationAggregate("SalesLineList", "SalesLine", "stock_item", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SamplePopulationVarianceQuantityOfSalesLinesAs", alias, "SalesLineList")
                    };
                    return this;
                }
                public StockItemRequest MinUnitPriceMinorOfSalesLines()
                    => MinUnitPriceMinorOfSalesLinesAs("minOfUnitPriceMinorOfSalesLines", new SalesLineRequest());

                public StockItemRequest MinUnitPriceMinorOfSalesLinesAs(string alias, SalesLineRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("min", "unit_price_minor", alias);
                    _query.RelationAggregate("SalesLineList", "SalesLine", "stock_item", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "MinUnitPriceMinorOfSalesLinesAs", alias, "SalesLineList")
                    };
                    return this;
                }
                public StockItemRequest MaxUnitPriceMinorOfSalesLines()
                    => MaxUnitPriceMinorOfSalesLinesAs("maxOfUnitPriceMinorOfSalesLines", new SalesLineRequest());

                public StockItemRequest MaxUnitPriceMinorOfSalesLinesAs(string alias, SalesLineRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("max", "unit_price_minor", alias);
                    _query.RelationAggregate("SalesLineList", "SalesLine", "stock_item", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "MaxUnitPriceMinorOfSalesLinesAs", alias, "SalesLineList")
                    };
                    return this;
                }
                public StockItemRequest SumUnitPriceMinorOfSalesLines()
                    => SumUnitPriceMinorOfSalesLinesAs("sumOfUnitPriceMinorOfSalesLines", new SalesLineRequest());

                public StockItemRequest SumUnitPriceMinorOfSalesLinesAs(string alias, SalesLineRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("sum", "unit_price_minor", alias);
                    _query.RelationAggregate("SalesLineList", "SalesLine", "stock_item", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SumUnitPriceMinorOfSalesLinesAs", alias, "SalesLineList")
                    };
                    return this;
                }
                public StockItemRequest AvgUnitPriceMinorOfSalesLines()
                    => AvgUnitPriceMinorOfSalesLinesAs("avgOfUnitPriceMinorOfSalesLines", new SalesLineRequest());

                public StockItemRequest AvgUnitPriceMinorOfSalesLinesAs(string alias, SalesLineRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("avg", "unit_price_minor", alias);
                    _query.RelationAggregate("SalesLineList", "SalesLine", "stock_item", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "AvgUnitPriceMinorOfSalesLinesAs", alias, "SalesLineList")
                    };
                    return this;
                }
                public StockItemRequest StandardDeviationUnitPriceMinorOfSalesLines()
                    => StandardDeviationUnitPriceMinorOfSalesLinesAs("standardDeviationOfUnitPriceMinorOfSalesLines", new SalesLineRequest());

                public StockItemRequest StandardDeviationUnitPriceMinorOfSalesLinesAs(string alias, SalesLineRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("stddev", "unit_price_minor", alias);
                    _query.RelationAggregate("SalesLineList", "SalesLine", "stock_item", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "StandardDeviationUnitPriceMinorOfSalesLinesAs", alias, "SalesLineList")
                    };
                    return this;
                }
                public StockItemRequest SquareRootOfPopulationStandardDeviationUnitPriceMinorOfSalesLines()
                    => SquareRootOfPopulationStandardDeviationUnitPriceMinorOfSalesLinesAs("squareRootOfPopulationStandardDeviationOfUnitPriceMinorOfSalesLines", new SalesLineRequest());

                public StockItemRequest SquareRootOfPopulationStandardDeviationUnitPriceMinorOfSalesLinesAs(string alias, SalesLineRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("stddev_pop", "unit_price_minor", alias);
                    _query.RelationAggregate("SalesLineList", "SalesLine", "stock_item", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SquareRootOfPopulationStandardDeviationUnitPriceMinorOfSalesLinesAs", alias, "SalesLineList")
                    };
                    return this;
                }
                public StockItemRequest SampleVarianceUnitPriceMinorOfSalesLines()
                    => SampleVarianceUnitPriceMinorOfSalesLinesAs("sampleVarianceOfUnitPriceMinorOfSalesLines", new SalesLineRequest());

                public StockItemRequest SampleVarianceUnitPriceMinorOfSalesLinesAs(string alias, SalesLineRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("var_samp", "unit_price_minor", alias);
                    _query.RelationAggregate("SalesLineList", "SalesLine", "stock_item", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SampleVarianceUnitPriceMinorOfSalesLinesAs", alias, "SalesLineList")
                    };
                    return this;
                }
                public StockItemRequest SamplePopulationVarianceUnitPriceMinorOfSalesLines()
                    => SamplePopulationVarianceUnitPriceMinorOfSalesLinesAs("samplePopulationVarianceOfUnitPriceMinorOfSalesLines", new SalesLineRequest());

                public StockItemRequest SamplePopulationVarianceUnitPriceMinorOfSalesLinesAs(string alias, SalesLineRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("var_pop", "unit_price_minor", alias);
                    _query.RelationAggregate("SalesLineList", "SalesLine", "stock_item", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SamplePopulationVarianceUnitPriceMinorOfSalesLinesAs", alias, "SalesLineList")
                    };
                    return this;
                }
                public StockItemRequest MinDiscountMinorOfSalesLines()
                    => MinDiscountMinorOfSalesLinesAs("minOfDiscountMinorOfSalesLines", new SalesLineRequest());

                public StockItemRequest MinDiscountMinorOfSalesLinesAs(string alias, SalesLineRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("min", "discount_minor", alias);
                    _query.RelationAggregate("SalesLineList", "SalesLine", "stock_item", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "MinDiscountMinorOfSalesLinesAs", alias, "SalesLineList")
                    };
                    return this;
                }
                public StockItemRequest MaxDiscountMinorOfSalesLines()
                    => MaxDiscountMinorOfSalesLinesAs("maxOfDiscountMinorOfSalesLines", new SalesLineRequest());

                public StockItemRequest MaxDiscountMinorOfSalesLinesAs(string alias, SalesLineRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("max", "discount_minor", alias);
                    _query.RelationAggregate("SalesLineList", "SalesLine", "stock_item", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "MaxDiscountMinorOfSalesLinesAs", alias, "SalesLineList")
                    };
                    return this;
                }
                public StockItemRequest SumDiscountMinorOfSalesLines()
                    => SumDiscountMinorOfSalesLinesAs("sumOfDiscountMinorOfSalesLines", new SalesLineRequest());

                public StockItemRequest SumDiscountMinorOfSalesLinesAs(string alias, SalesLineRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("sum", "discount_minor", alias);
                    _query.RelationAggregate("SalesLineList", "SalesLine", "stock_item", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SumDiscountMinorOfSalesLinesAs", alias, "SalesLineList")
                    };
                    return this;
                }
                public StockItemRequest AvgDiscountMinorOfSalesLines()
                    => AvgDiscountMinorOfSalesLinesAs("avgOfDiscountMinorOfSalesLines", new SalesLineRequest());

                public StockItemRequest AvgDiscountMinorOfSalesLinesAs(string alias, SalesLineRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("avg", "discount_minor", alias);
                    _query.RelationAggregate("SalesLineList", "SalesLine", "stock_item", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "AvgDiscountMinorOfSalesLinesAs", alias, "SalesLineList")
                    };
                    return this;
                }
                public StockItemRequest StandardDeviationDiscountMinorOfSalesLines()
                    => StandardDeviationDiscountMinorOfSalesLinesAs("standardDeviationOfDiscountMinorOfSalesLines", new SalesLineRequest());

                public StockItemRequest StandardDeviationDiscountMinorOfSalesLinesAs(string alias, SalesLineRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("stddev", "discount_minor", alias);
                    _query.RelationAggregate("SalesLineList", "SalesLine", "stock_item", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "StandardDeviationDiscountMinorOfSalesLinesAs", alias, "SalesLineList")
                    };
                    return this;
                }
                public StockItemRequest SquareRootOfPopulationStandardDeviationDiscountMinorOfSalesLines()
                    => SquareRootOfPopulationStandardDeviationDiscountMinorOfSalesLinesAs("squareRootOfPopulationStandardDeviationOfDiscountMinorOfSalesLines", new SalesLineRequest());

                public StockItemRequest SquareRootOfPopulationStandardDeviationDiscountMinorOfSalesLinesAs(string alias, SalesLineRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("stddev_pop", "discount_minor", alias);
                    _query.RelationAggregate("SalesLineList", "SalesLine", "stock_item", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SquareRootOfPopulationStandardDeviationDiscountMinorOfSalesLinesAs", alias, "SalesLineList")
                    };
                    return this;
                }
                public StockItemRequest SampleVarianceDiscountMinorOfSalesLines()
                    => SampleVarianceDiscountMinorOfSalesLinesAs("sampleVarianceOfDiscountMinorOfSalesLines", new SalesLineRequest());

                public StockItemRequest SampleVarianceDiscountMinorOfSalesLinesAs(string alias, SalesLineRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("var_samp", "discount_minor", alias);
                    _query.RelationAggregate("SalesLineList", "SalesLine", "stock_item", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SampleVarianceDiscountMinorOfSalesLinesAs", alias, "SalesLineList")
                    };
                    return this;
                }
                public StockItemRequest SamplePopulationVarianceDiscountMinorOfSalesLines()
                    => SamplePopulationVarianceDiscountMinorOfSalesLinesAs("samplePopulationVarianceOfDiscountMinorOfSalesLines", new SalesLineRequest());

                public StockItemRequest SamplePopulationVarianceDiscountMinorOfSalesLinesAs(string alias, SalesLineRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("var_pop", "discount_minor", alias);
                    _query.RelationAggregate("SalesLineList", "SalesLine", "stock_item", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SamplePopulationVarianceDiscountMinorOfSalesLinesAs", alias, "SalesLineList")
                    };
                    return this;
                }
                public StockItemRequest MinLineAmountMinorOfSalesLines()
                    => MinLineAmountMinorOfSalesLinesAs("minOfLineAmountMinorOfSalesLines", new SalesLineRequest());

                public StockItemRequest MinLineAmountMinorOfSalesLinesAs(string alias, SalesLineRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("min", "line_amount_minor", alias);
                    _query.RelationAggregate("SalesLineList", "SalesLine", "stock_item", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "MinLineAmountMinorOfSalesLinesAs", alias, "SalesLineList")
                    };
                    return this;
                }
                public StockItemRequest MaxLineAmountMinorOfSalesLines()
                    => MaxLineAmountMinorOfSalesLinesAs("maxOfLineAmountMinorOfSalesLines", new SalesLineRequest());

                public StockItemRequest MaxLineAmountMinorOfSalesLinesAs(string alias, SalesLineRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("max", "line_amount_minor", alias);
                    _query.RelationAggregate("SalesLineList", "SalesLine", "stock_item", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "MaxLineAmountMinorOfSalesLinesAs", alias, "SalesLineList")
                    };
                    return this;
                }
                public StockItemRequest SumLineAmountMinorOfSalesLines()
                    => SumLineAmountMinorOfSalesLinesAs("sumOfLineAmountMinorOfSalesLines", new SalesLineRequest());

                public StockItemRequest SumLineAmountMinorOfSalesLinesAs(string alias, SalesLineRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("sum", "line_amount_minor", alias);
                    _query.RelationAggregate("SalesLineList", "SalesLine", "stock_item", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SumLineAmountMinorOfSalesLinesAs", alias, "SalesLineList")
                    };
                    return this;
                }
                public StockItemRequest AvgLineAmountMinorOfSalesLines()
                    => AvgLineAmountMinorOfSalesLinesAs("avgOfLineAmountMinorOfSalesLines", new SalesLineRequest());

                public StockItemRequest AvgLineAmountMinorOfSalesLinesAs(string alias, SalesLineRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("avg", "line_amount_minor", alias);
                    _query.RelationAggregate("SalesLineList", "SalesLine", "stock_item", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "AvgLineAmountMinorOfSalesLinesAs", alias, "SalesLineList")
                    };
                    return this;
                }
                public StockItemRequest StandardDeviationLineAmountMinorOfSalesLines()
                    => StandardDeviationLineAmountMinorOfSalesLinesAs("standardDeviationOfLineAmountMinorOfSalesLines", new SalesLineRequest());

                public StockItemRequest StandardDeviationLineAmountMinorOfSalesLinesAs(string alias, SalesLineRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("stddev", "line_amount_minor", alias);
                    _query.RelationAggregate("SalesLineList", "SalesLine", "stock_item", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "StandardDeviationLineAmountMinorOfSalesLinesAs", alias, "SalesLineList")
                    };
                    return this;
                }
                public StockItemRequest SquareRootOfPopulationStandardDeviationLineAmountMinorOfSalesLines()
                    => SquareRootOfPopulationStandardDeviationLineAmountMinorOfSalesLinesAs("squareRootOfPopulationStandardDeviationOfLineAmountMinorOfSalesLines", new SalesLineRequest());

                public StockItemRequest SquareRootOfPopulationStandardDeviationLineAmountMinorOfSalesLinesAs(string alias, SalesLineRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("stddev_pop", "line_amount_minor", alias);
                    _query.RelationAggregate("SalesLineList", "SalesLine", "stock_item", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SquareRootOfPopulationStandardDeviationLineAmountMinorOfSalesLinesAs", alias, "SalesLineList")
                    };
                    return this;
                }
                public StockItemRequest SampleVarianceLineAmountMinorOfSalesLines()
                    => SampleVarianceLineAmountMinorOfSalesLinesAs("sampleVarianceOfLineAmountMinorOfSalesLines", new SalesLineRequest());

                public StockItemRequest SampleVarianceLineAmountMinorOfSalesLinesAs(string alias, SalesLineRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("var_samp", "line_amount_minor", alias);
                    _query.RelationAggregate("SalesLineList", "SalesLine", "stock_item", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SampleVarianceLineAmountMinorOfSalesLinesAs", alias, "SalesLineList")
                    };
                    return this;
                }
                public StockItemRequest SamplePopulationVarianceLineAmountMinorOfSalesLines()
                    => SamplePopulationVarianceLineAmountMinorOfSalesLinesAs("samplePopulationVarianceOfLineAmountMinorOfSalesLines", new SalesLineRequest());

                public StockItemRequest SamplePopulationVarianceLineAmountMinorOfSalesLinesAs(string alias, SalesLineRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("var_pop", "line_amount_minor", alias);
                    _query.RelationAggregate("SalesLineList", "SalesLine", "stock_item", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SamplePopulationVarianceLineAmountMinorOfSalesLinesAs", alias, "SalesLineList")
                    };
                    return this;
                }
                public StockItemRequest MinUnitCostMinorOfSalesLines()
                    => MinUnitCostMinorOfSalesLinesAs("minOfUnitCostMinorOfSalesLines", new SalesLineRequest());

                public StockItemRequest MinUnitCostMinorOfSalesLinesAs(string alias, SalesLineRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("min", "unit_cost_minor", alias);
                    _query.RelationAggregate("SalesLineList", "SalesLine", "stock_item", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "MinUnitCostMinorOfSalesLinesAs", alias, "SalesLineList")
                    };
                    return this;
                }
                public StockItemRequest MaxUnitCostMinorOfSalesLines()
                    => MaxUnitCostMinorOfSalesLinesAs("maxOfUnitCostMinorOfSalesLines", new SalesLineRequest());

                public StockItemRequest MaxUnitCostMinorOfSalesLinesAs(string alias, SalesLineRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("max", "unit_cost_minor", alias);
                    _query.RelationAggregate("SalesLineList", "SalesLine", "stock_item", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "MaxUnitCostMinorOfSalesLinesAs", alias, "SalesLineList")
                    };
                    return this;
                }
                public StockItemRequest SumUnitCostMinorOfSalesLines()
                    => SumUnitCostMinorOfSalesLinesAs("sumOfUnitCostMinorOfSalesLines", new SalesLineRequest());

                public StockItemRequest SumUnitCostMinorOfSalesLinesAs(string alias, SalesLineRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("sum", "unit_cost_minor", alias);
                    _query.RelationAggregate("SalesLineList", "SalesLine", "stock_item", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SumUnitCostMinorOfSalesLinesAs", alias, "SalesLineList")
                    };
                    return this;
                }
                public StockItemRequest AvgUnitCostMinorOfSalesLines()
                    => AvgUnitCostMinorOfSalesLinesAs("avgOfUnitCostMinorOfSalesLines", new SalesLineRequest());

                public StockItemRequest AvgUnitCostMinorOfSalesLinesAs(string alias, SalesLineRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("avg", "unit_cost_minor", alias);
                    _query.RelationAggregate("SalesLineList", "SalesLine", "stock_item", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "AvgUnitCostMinorOfSalesLinesAs", alias, "SalesLineList")
                    };
                    return this;
                }
                public StockItemRequest StandardDeviationUnitCostMinorOfSalesLines()
                    => StandardDeviationUnitCostMinorOfSalesLinesAs("standardDeviationOfUnitCostMinorOfSalesLines", new SalesLineRequest());

                public StockItemRequest StandardDeviationUnitCostMinorOfSalesLinesAs(string alias, SalesLineRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("stddev", "unit_cost_minor", alias);
                    _query.RelationAggregate("SalesLineList", "SalesLine", "stock_item", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "StandardDeviationUnitCostMinorOfSalesLinesAs", alias, "SalesLineList")
                    };
                    return this;
                }
                public StockItemRequest SquareRootOfPopulationStandardDeviationUnitCostMinorOfSalesLines()
                    => SquareRootOfPopulationStandardDeviationUnitCostMinorOfSalesLinesAs("squareRootOfPopulationStandardDeviationOfUnitCostMinorOfSalesLines", new SalesLineRequest());

                public StockItemRequest SquareRootOfPopulationStandardDeviationUnitCostMinorOfSalesLinesAs(string alias, SalesLineRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("stddev_pop", "unit_cost_minor", alias);
                    _query.RelationAggregate("SalesLineList", "SalesLine", "stock_item", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SquareRootOfPopulationStandardDeviationUnitCostMinorOfSalesLinesAs", alias, "SalesLineList")
                    };
                    return this;
                }
                public StockItemRequest SampleVarianceUnitCostMinorOfSalesLines()
                    => SampleVarianceUnitCostMinorOfSalesLinesAs("sampleVarianceOfUnitCostMinorOfSalesLines", new SalesLineRequest());

                public StockItemRequest SampleVarianceUnitCostMinorOfSalesLinesAs(string alias, SalesLineRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("var_samp", "unit_cost_minor", alias);
                    _query.RelationAggregate("SalesLineList", "SalesLine", "stock_item", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SampleVarianceUnitCostMinorOfSalesLinesAs", alias, "SalesLineList")
                    };
                    return this;
                }
                public StockItemRequest SamplePopulationVarianceUnitCostMinorOfSalesLines()
                    => SamplePopulationVarianceUnitCostMinorOfSalesLinesAs("samplePopulationVarianceOfUnitCostMinorOfSalesLines", new SalesLineRequest());

                public StockItemRequest SamplePopulationVarianceUnitCostMinorOfSalesLinesAs(string alias, SalesLineRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("var_pop", "unit_cost_minor", alias);
                    _query.RelationAggregate("SalesLineList", "SalesLine", "stock_item", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SamplePopulationVarianceUnitCostMinorOfSalesLinesAs", alias, "SalesLineList")
                    };
                    return this;
                }
                public StockItemRequest StatsFromSalesLines(SalesLineRequest child)
                    => StatsFromSalesLinesAs("refinements", child);

                public StockItemRequest StatsFromSalesLinesAs(string alias, SalesLineRequest child, bool singleResult = false)
                {
                    _query.StatsFrom("SalesLineList", alias, child.GetQuery(), singleResult,
                        new QueryOperation("aggregate", "StatsFromSalesLinesAs", alias, "SalesLineList"));
                    return this;
                }
                public StockItemRequest FacetByProductCategoryAs(
                    string name, ProductCategoryRequest request,
                    bool includeAllFacets = true)
                {
                    _query.Facets.Add(new FacetRequest(
                        name, global::Generated.Models.StockItem.__TeaqlFields.PRODUCT_CATEGORY_PROPERTY_MEMBER, request.GetQuery(), includeAllFacets) {
                        Operation = new QueryOperation("facet", "FacetByProductCategoryAs", name, global::Generated.Models.StockItem.__TeaqlFields.PRODUCT_CATEGORY_PROPERTY_QUERY)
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

        private async Task<Generated.Models.StockItem?> ExecuteForOneInternalAsync(UserContext context)
        {
            var entities = await ExecuteTypedListInternalAsync(context, true);
            return entities.Count == 0 ? null : entities[0];
        }

        private Task<SmartList<Generated.Models.StockItem>> ExecuteForListWithMetadataInternalAsync(UserContext context)
            => ExecuteTypedListInternalAsync(context, false);

        private async Task<SmartList<Generated.Models.StockItem>> ExecuteTypedListInternalAsync(UserContext context, bool limitOne)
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
            var entities = new SmartList<Generated.Models.StockItem>() {
                TotalCount = result.TotalCount, Aggregations = result.Aggregations,
                Summary = result.Summary, Facets = result.Facets
            };
            foreach (var row in result)
                entities.Add(Generated.Models.StockItem.FromRecord(row, new EntityRoot()));
            global::TeaQL.Runtime.EntityQueryProperties.CaptureList(entities, request.Query);
            return entities;
        }

        private IAsyncEnumerable<Generated.Models.StockItem> ExecuteForStreamInternalAsync(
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
                    Generated.Models.StockItem.FromRecord(row, new EntityRoot()), request.Query),
                chunkSize, cancellationToken);
        }

        private void EnsureIntent()
        {
            _ = new QueryIntent(_comment, _purpose);
        }

    }

    public sealed class ExecutableStockItemRequest
    {
        private readonly Func<UserContext, Task<QueryResult>> _executeForRows;
        private readonly Func<UserContext, Task<Generated.Models.StockItem?>> _executeForOne;
        private readonly Func<UserContext, Task<SmartList<Generated.Models.StockItem>>> _executeForList;
        private readonly Func<UserContext, int, CancellationToken, IAsyncEnumerable<Generated.Models.StockItem>> _executeForStream;
        private readonly Action<string> _comment;
        private readonly Action _ensureIntent;

        internal ExecutableStockItemRequest(
            Func<UserContext, Task<QueryResult>> executeForRows,
            Func<UserContext, Task<Generated.Models.StockItem?>> executeForOne,
            Func<UserContext, Task<SmartList<Generated.Models.StockItem>>> executeForList,
            Func<UserContext, int, CancellationToken, IAsyncEnumerable<Generated.Models.StockItem>> executeForStream,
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

        public ExecutableStockItemRequest Comment(string c)
        {
            _comment(c);
            return this;
        }

        public async Task<Generated.Models.StockItem> NewEntityAsync(UserContext context)
        {
            _ensureIntent();
            ArgumentNullException.ThrowIfNull(context);
            var identity = checked((long)await context.NextIdAsync("StockItem").ConfigureAwait(false));
            return context.InitializeEntity("StockItem", Generated.Models.StockItem.TeaqlNewWithReservedId(identity),
                entity => entity.TeaqlValidateReservedIdentity(identity));
        }
        public Task<QueryResult> ExecuteForRowsAsync(UserContext context)
            => _executeForRows(context);

        public Task<SmartList<Generated.Models.StockItem>> ExecuteForListAsync(UserContext context)
            => _executeForList(context);

        public IAsyncEnumerable<Generated.Models.StockItem> ExecuteForStreamAsync(
            UserContext context,
            int chunkSize = 1000,
            CancellationToken cancellationToken = default)
            => _executeForStream(context, chunkSize, cancellationToken);

        public Task<Generated.Models.StockItem?> ExecuteForOneAsync(
            UserContext context)
            => _executeForOne(context);
    }

}