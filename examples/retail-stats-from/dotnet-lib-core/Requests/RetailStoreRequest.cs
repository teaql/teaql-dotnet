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
    public class RetailStoreRequest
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

        public RetailStoreRequest()
        {
            _query = new SelectQuery("RetailStore");
            _query.Project("id");
            _query.Project("version");
            _query.AndFilter(new FilterExpression { Operator = "gt", Field = "version", Expected = 0L });
        }

        public SelectQuery GetQuery() => _query;

        public RetailStoreRequest FilterByJson(string source, Action<DynamicSearchWarning>? warn = null)
        {
            var result = DynamicSearch.MergeGeneratedScalar(_query, source, GeneratedSearchModels.Models, warn);
            _query = result.Query;
            _dynamicSearchWarnings.AddRange(result.Warnings);
            return this;
        }

        public IReadOnlyList<DynamicSearchWarning> DynamicSearchWarnings => _dynamicSearchWarnings.ToArray();

        public RetailStoreRequest WithDeletedRows()
        {
            _query.Filters.RemoveAll(filter => filter.Field == "version" && filter.Operator == "gt");
            return this;
        }

        public RetailStoreRequest DeletedRowsOnly()
        {
            WithDeletedRows();
            _query.AndFilter(new FilterExpression { Operator = "lt", Field = "version", Expected = 0L });
            return this;
        }

        public RetailStoreRequest Comment(string c)
        {
            _query.Comment(c);
            _comment = c;
            return this;
        }

        public ExecutableRetailStoreRequest Purpose(string p)
        {
            p = QueryIntent.RequirePurpose(p);
            _query.Purpose(p);
            _purpose = p;
            return new ExecutableRetailStoreRequest(
                ExecuteForListInternalAsync,
                ExecuteForOneInternalAsync,
                ExecuteForListWithMetadataInternalAsync,
                ExecuteForStreamInternalAsync,
                c => Comment(c),
                EnsureIntent);
        }

        public RetailStoreRequest OptimizeForContinuousPageFetch()
        {
            _query.OptimizeForContinuousPageFetch();
            return this;
        }

        public RetailStoreRequest OptimizeForContinuousPageFetchWith(string namespaceName, int ttlSeconds)
        {
            _query.OptimizeForContinuousPageFetchWith(namespaceName, ttlSeconds);
            return this;
        }

        public RetailStoreRequest OptimizePaginationWithIdSet()
        {
            _query.OptimizePaginationWithIdSet();
            return this;
        }

        public RetailStoreRequest OptimizePaginationWithIdSet(string namespaceName, int ttlSeconds, int maxIds)
        {
            _query.OptimizePaginationWithIdSet(namespaceName, ttlSeconds, maxIds);
            return this;
        }

        public RetailStoreRequest TopNProbeParentThreshold(int threshold)
        {
            _query.TopNProbeParentThreshold(threshold);
            return this;
        }

        public RetailStoreRequest Limit(int n)
        {
            _query.Limit(n);
            return this;
        }

        public RetailStoreRequest Offset(int n)
        {
            _query.Offset(n);
            return this;
        }

        public RetailStoreRequest SelectSelfFields()
        {
            _query.Project(global::Generated.Models.RetailStore.__TeaqlFields.ID_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.RetailStore.__TeaqlFields.SALES_REGION_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.RetailStore.__TeaqlFields.STORE_CODE_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.RetailStore.__TeaqlFields.NAME_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.RetailStore.__TeaqlFields.FLOOR_SQM_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.RetailStore.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.RetailStore.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.RetailStore.__TeaqlFields.VERSION_PROPERTY_QUERY);
            return this;
        }

                public RetailStoreRequest SelectId()
                {
                    _query.Project(global::Generated.Models.RetailStore.__TeaqlFields.ID_PROPERTY_QUERY);
                    return this;
                }


                public RetailStoreRequest SelectStoreCode()
                {
                    _query.Project(global::Generated.Models.RetailStore.__TeaqlFields.STORE_CODE_PROPERTY_QUERY);
                    return this;
                }

                public RetailStoreRequest SelectName()
                {
                    _query.Project(global::Generated.Models.RetailStore.__TeaqlFields.NAME_PROPERTY_QUERY);
                    return this;
                }

                public RetailStoreRequest SelectFloorSqm()
                {
                    _query.Project(global::Generated.Models.RetailStore.__TeaqlFields.FLOOR_SQM_PROPERTY_QUERY);
                    return this;
                }

                public RetailStoreRequest SelectCreateTime()
                {
                    _query.Project(global::Generated.Models.RetailStore.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY);
                    return this;
                }

                public RetailStoreRequest SelectUpdateTime()
                {
                    _query.Project(global::Generated.Models.RetailStore.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY);
                    return this;
                }

                public RetailStoreRequest SelectVersion()
                {
                    _query.Project(global::Generated.Models.RetailStore.__TeaqlFields.VERSION_PROPERTY_QUERY);
                    return this;
                }

                public RetailStoreRequest SelectSalesRegion()
                {
                    return SelectSalesRegionWith(new SalesRegionRequest());
                }

                public RetailStoreRequest SelectSalesRegionWith(SalesRegionRequest related)
                {
                    _query.Project(global::Generated.Models.RetailStore.__TeaqlFields.SALES_REGION_PROPERTY_QUERY);
                    _query.ForwardRelationQuery(global::Generated.Models.RetailStore.__TeaqlFields.SALES_REGION_PROPERTY_MEMBER, "SalesRegion", global::Generated.Models.RetailStore.__TeaqlFields.SALES_REGION_PROPERTY_QUERY, related.GetQuery());
                    _query.RelationLoads[^1] = _query.RelationLoads[^1] with {
                        Operation = new QueryOperation("relation", "SelectSalesRegionWith", Relation: global::Generated.Models.RetailStore.__TeaqlFields.SALES_REGION_PROPERTY_MEMBER)
                    };
                    return this;
                }
                public RetailStoreRequest WithSalesRegionMatching(SalesRegionRequest related)
                {
                    _query.AndFilter(Expr.InSubquery(global::Generated.Models.RetailStore.__TeaqlFields.SALES_REGION_PROPERTY_QUERY, GeneratedRuntimeModule.Module.Metadata.GetEntity("SalesRegion")!, related.GetQuery(), "id"));
                    return this;
                }

                public RetailStoreRequest WithoutSalesRegionMatching(SalesRegionRequest related)
                {
                    _query.AndFilter(Expr.NotInSubquery(global::Generated.Models.RetailStore.__TeaqlFields.SALES_REGION_PROPERTY_QUERY, GeneratedRuntimeModule.Module.Metadata.GetEntity("SalesRegion")!, related.GetQuery(), "id"));
                    return this;
                }

                public RetailStoreRequest WithIdIs(object val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.RetailStore.__TeaqlFields.ID_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RetailStoreRequest WithIdIsNot(object val)
                {
                    _query.AndFilter(Expr.Ne(global::Generated.Models.RetailStore.__TeaqlFields.ID_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RetailStoreRequest WithIdIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.RetailStore.__TeaqlFields.ID_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public RetailStoreRequest WithIdNotIn(params object[] vals)
                {
                    _query.AndFilter(Expr.NotIn(global::Generated.Models.RetailStore.__TeaqlFields.ID_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public RetailStoreRequest WithIdGreaterThan(object val)
                {
                    _query.AndFilter(Expr.Gt(global::Generated.Models.RetailStore.__TeaqlFields.ID_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RetailStoreRequest WithIdGreaterThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Gte(global::Generated.Models.RetailStore.__TeaqlFields.ID_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RetailStoreRequest WithIdLessThan(object val)
                {
                    _query.AndFilter(Expr.Lt(global::Generated.Models.RetailStore.__TeaqlFields.ID_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RetailStoreRequest WithIdLessThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Lte(global::Generated.Models.RetailStore.__TeaqlFields.ID_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RetailStoreRequest WithIdBetween(object lower, object upper)
                {
                    _query.AndFilter(Expr.Between(global::Generated.Models.RetailStore.__TeaqlFields.ID_PROPERTY_QUERY, TeaqlQueryValue(lower), TeaqlQueryValue(upper)));
                    return this;
                }

                public RetailStoreRequest WithIdIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.RetailStore.__TeaqlFields.ID_PROPERTY_QUERY));
                    return this;
                }

                public RetailStoreRequest WithIdIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.RetailStore.__TeaqlFields.ID_PROPERTY_QUERY));
                    return this;
                }

                public RetailStoreRequest FilterBySalesRegion(object val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.RetailStore.__TeaqlFields.SALES_REGION_PROPERTY_QUERY, val));
                    return this;
                }

                public RetailStoreRequest FilterBySalesRegionIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.RetailStore.__TeaqlFields.SALES_REGION_PROPERTY_QUERY, vals));
                    return this;
                }

                public RetailStoreRequest WithSalesRegionIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.RetailStore.__TeaqlFields.SALES_REGION_PROPERTY_QUERY));
                    return this;
                }

                public RetailStoreRequest WithSalesRegionIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.RetailStore.__TeaqlFields.SALES_REGION_PROPERTY_QUERY));
                    return this;
                }

                public RetailStoreRequest WithStoreCodeContaining(string val)
                {
                    _query.AndFilter(Expr.Contain(global::Generated.Models.RetailStore.__TeaqlFields.STORE_CODE_PROPERTY_QUERY, val));
                    return this;
                }

                public RetailStoreRequest WithStoreCodeIs(string val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.RetailStore.__TeaqlFields.STORE_CODE_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }
                public RetailStoreRequest WithStoreCodeIsNot(object val)
                {
                    _query.AndFilter(Expr.Ne(global::Generated.Models.RetailStore.__TeaqlFields.STORE_CODE_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RetailStoreRequest WithStoreCodeIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.RetailStore.__TeaqlFields.STORE_CODE_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public RetailStoreRequest WithStoreCodeNotIn(params object[] vals)
                {
                    _query.AndFilter(Expr.NotIn(global::Generated.Models.RetailStore.__TeaqlFields.STORE_CODE_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public RetailStoreRequest WithStoreCodeGreaterThan(object val)
                {
                    _query.AndFilter(Expr.Gt(global::Generated.Models.RetailStore.__TeaqlFields.STORE_CODE_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RetailStoreRequest WithStoreCodeGreaterThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Gte(global::Generated.Models.RetailStore.__TeaqlFields.STORE_CODE_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RetailStoreRequest WithStoreCodeLessThan(object val)
                {
                    _query.AndFilter(Expr.Lt(global::Generated.Models.RetailStore.__TeaqlFields.STORE_CODE_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RetailStoreRequest WithStoreCodeLessThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Lte(global::Generated.Models.RetailStore.__TeaqlFields.STORE_CODE_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RetailStoreRequest WithStoreCodeBetween(object lower, object upper)
                {
                    _query.AndFilter(Expr.Between(global::Generated.Models.RetailStore.__TeaqlFields.STORE_CODE_PROPERTY_QUERY, TeaqlQueryValue(lower), TeaqlQueryValue(upper)));
                    return this;
                }

                public RetailStoreRequest WithStoreCodeIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.RetailStore.__TeaqlFields.STORE_CODE_PROPERTY_QUERY));
                    return this;
                }

                public RetailStoreRequest WithStoreCodeIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.RetailStore.__TeaqlFields.STORE_CODE_PROPERTY_QUERY));
                    return this;
                }
                public RetailStoreRequest WithStoreCodeNotContaining(string val)
                {
                    _query.AndFilter(Expr.NotContain(global::Generated.Models.RetailStore.__TeaqlFields.STORE_CODE_PROPERTY_QUERY, val));
                    return this;
                }

                public RetailStoreRequest WithStoreCodeStartingWith(string val)
                {
                    _query.AndFilter(Expr.BeginWith(global::Generated.Models.RetailStore.__TeaqlFields.STORE_CODE_PROPERTY_QUERY, val));
                    return this;
                }

                public RetailStoreRequest WithStoreCodeNotStartingWith(string val)
                {
                    _query.AndFilter(Expr.NotBeginWith(global::Generated.Models.RetailStore.__TeaqlFields.STORE_CODE_PROPERTY_QUERY, val));
                    return this;
                }

                public RetailStoreRequest WithStoreCodeEndingWith(string val)
                {
                    _query.AndFilter(Expr.EndWith(global::Generated.Models.RetailStore.__TeaqlFields.STORE_CODE_PROPERTY_QUERY, val));
                    return this;
                }

                public RetailStoreRequest WithStoreCodeNotEndingWith(string val)
                {
                    _query.AndFilter(Expr.NotEndWith(global::Generated.Models.RetailStore.__TeaqlFields.STORE_CODE_PROPERTY_QUERY, val));
                    return this;
                }

                public RetailStoreRequest WithStoreCodeSoundingLike(string val)
                {
                    _query.AndFilter(Expr.SoundLike(global::Generated.Models.RetailStore.__TeaqlFields.STORE_CODE_PROPERTY_QUERY, val));
                    return this;
                }

                public RetailStoreRequest WithNameContaining(string val)
                {
                    _query.AndFilter(Expr.Contain(global::Generated.Models.RetailStore.__TeaqlFields.NAME_PROPERTY_QUERY, val));
                    return this;
                }

                public RetailStoreRequest WithNameIs(string val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.RetailStore.__TeaqlFields.NAME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }
                public RetailStoreRequest WithNameIsNot(object val)
                {
                    _query.AndFilter(Expr.Ne(global::Generated.Models.RetailStore.__TeaqlFields.NAME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RetailStoreRequest WithNameIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.RetailStore.__TeaqlFields.NAME_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public RetailStoreRequest WithNameNotIn(params object[] vals)
                {
                    _query.AndFilter(Expr.NotIn(global::Generated.Models.RetailStore.__TeaqlFields.NAME_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public RetailStoreRequest WithNameGreaterThan(object val)
                {
                    _query.AndFilter(Expr.Gt(global::Generated.Models.RetailStore.__TeaqlFields.NAME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RetailStoreRequest WithNameGreaterThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Gte(global::Generated.Models.RetailStore.__TeaqlFields.NAME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RetailStoreRequest WithNameLessThan(object val)
                {
                    _query.AndFilter(Expr.Lt(global::Generated.Models.RetailStore.__TeaqlFields.NAME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RetailStoreRequest WithNameLessThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Lte(global::Generated.Models.RetailStore.__TeaqlFields.NAME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RetailStoreRequest WithNameBetween(object lower, object upper)
                {
                    _query.AndFilter(Expr.Between(global::Generated.Models.RetailStore.__TeaqlFields.NAME_PROPERTY_QUERY, TeaqlQueryValue(lower), TeaqlQueryValue(upper)));
                    return this;
                }

                public RetailStoreRequest WithNameIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.RetailStore.__TeaqlFields.NAME_PROPERTY_QUERY));
                    return this;
                }

                public RetailStoreRequest WithNameIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.RetailStore.__TeaqlFields.NAME_PROPERTY_QUERY));
                    return this;
                }
                public RetailStoreRequest WithNameNotContaining(string val)
                {
                    _query.AndFilter(Expr.NotContain(global::Generated.Models.RetailStore.__TeaqlFields.NAME_PROPERTY_QUERY, val));
                    return this;
                }

                public RetailStoreRequest WithNameStartingWith(string val)
                {
                    _query.AndFilter(Expr.BeginWith(global::Generated.Models.RetailStore.__TeaqlFields.NAME_PROPERTY_QUERY, val));
                    return this;
                }

                public RetailStoreRequest WithNameNotStartingWith(string val)
                {
                    _query.AndFilter(Expr.NotBeginWith(global::Generated.Models.RetailStore.__TeaqlFields.NAME_PROPERTY_QUERY, val));
                    return this;
                }

                public RetailStoreRequest WithNameEndingWith(string val)
                {
                    _query.AndFilter(Expr.EndWith(global::Generated.Models.RetailStore.__TeaqlFields.NAME_PROPERTY_QUERY, val));
                    return this;
                }

                public RetailStoreRequest WithNameNotEndingWith(string val)
                {
                    _query.AndFilter(Expr.NotEndWith(global::Generated.Models.RetailStore.__TeaqlFields.NAME_PROPERTY_QUERY, val));
                    return this;
                }

                public RetailStoreRequest WithNameSoundingLike(string val)
                {
                    _query.AndFilter(Expr.SoundLike(global::Generated.Models.RetailStore.__TeaqlFields.NAME_PROPERTY_QUERY, val));
                    return this;
                }

                public RetailStoreRequest WithFloorSqmIs(object val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.RetailStore.__TeaqlFields.FLOOR_SQM_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RetailStoreRequest WithFloorSqmIsNot(object val)
                {
                    _query.AndFilter(Expr.Ne(global::Generated.Models.RetailStore.__TeaqlFields.FLOOR_SQM_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RetailStoreRequest WithFloorSqmIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.RetailStore.__TeaqlFields.FLOOR_SQM_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public RetailStoreRequest WithFloorSqmNotIn(params object[] vals)
                {
                    _query.AndFilter(Expr.NotIn(global::Generated.Models.RetailStore.__TeaqlFields.FLOOR_SQM_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public RetailStoreRequest WithFloorSqmGreaterThan(object val)
                {
                    _query.AndFilter(Expr.Gt(global::Generated.Models.RetailStore.__TeaqlFields.FLOOR_SQM_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RetailStoreRequest WithFloorSqmGreaterThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Gte(global::Generated.Models.RetailStore.__TeaqlFields.FLOOR_SQM_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RetailStoreRequest WithFloorSqmLessThan(object val)
                {
                    _query.AndFilter(Expr.Lt(global::Generated.Models.RetailStore.__TeaqlFields.FLOOR_SQM_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RetailStoreRequest WithFloorSqmLessThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Lte(global::Generated.Models.RetailStore.__TeaqlFields.FLOOR_SQM_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RetailStoreRequest WithFloorSqmBetween(object lower, object upper)
                {
                    _query.AndFilter(Expr.Between(global::Generated.Models.RetailStore.__TeaqlFields.FLOOR_SQM_PROPERTY_QUERY, TeaqlQueryValue(lower), TeaqlQueryValue(upper)));
                    return this;
                }

                public RetailStoreRequest WithFloorSqmIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.RetailStore.__TeaqlFields.FLOOR_SQM_PROPERTY_QUERY));
                    return this;
                }

                public RetailStoreRequest WithFloorSqmIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.RetailStore.__TeaqlFields.FLOOR_SQM_PROPERTY_QUERY));
                    return this;
                }

                public RetailStoreRequest WithCreateTimeIs(object val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.RetailStore.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RetailStoreRequest WithCreateTimeIsNot(object val)
                {
                    _query.AndFilter(Expr.Ne(global::Generated.Models.RetailStore.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RetailStoreRequest WithCreateTimeIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.RetailStore.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public RetailStoreRequest WithCreateTimeNotIn(params object[] vals)
                {
                    _query.AndFilter(Expr.NotIn(global::Generated.Models.RetailStore.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public RetailStoreRequest WithCreateTimeGreaterThan(object val)
                {
                    _query.AndFilter(Expr.Gt(global::Generated.Models.RetailStore.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RetailStoreRequest WithCreateTimeGreaterThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Gte(global::Generated.Models.RetailStore.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RetailStoreRequest WithCreateTimeLessThan(object val)
                {
                    _query.AndFilter(Expr.Lt(global::Generated.Models.RetailStore.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RetailStoreRequest WithCreateTimeLessThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Lte(global::Generated.Models.RetailStore.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RetailStoreRequest WithCreateTimeBetween(object lower, object upper)
                {
                    _query.AndFilter(Expr.Between(global::Generated.Models.RetailStore.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(lower), TeaqlQueryValue(upper)));
                    return this;
                }

                public RetailStoreRequest WithCreateTimeIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.RetailStore.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY));
                    return this;
                }

                public RetailStoreRequest WithCreateTimeIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.RetailStore.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY));
                    return this;
                }

                public RetailStoreRequest WithUpdateTimeIs(object val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.RetailStore.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RetailStoreRequest WithUpdateTimeIsNot(object val)
                {
                    _query.AndFilter(Expr.Ne(global::Generated.Models.RetailStore.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RetailStoreRequest WithUpdateTimeIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.RetailStore.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public RetailStoreRequest WithUpdateTimeNotIn(params object[] vals)
                {
                    _query.AndFilter(Expr.NotIn(global::Generated.Models.RetailStore.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public RetailStoreRequest WithUpdateTimeGreaterThan(object val)
                {
                    _query.AndFilter(Expr.Gt(global::Generated.Models.RetailStore.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RetailStoreRequest WithUpdateTimeGreaterThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Gte(global::Generated.Models.RetailStore.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RetailStoreRequest WithUpdateTimeLessThan(object val)
                {
                    _query.AndFilter(Expr.Lt(global::Generated.Models.RetailStore.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RetailStoreRequest WithUpdateTimeLessThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Lte(global::Generated.Models.RetailStore.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RetailStoreRequest WithUpdateTimeBetween(object lower, object upper)
                {
                    _query.AndFilter(Expr.Between(global::Generated.Models.RetailStore.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(lower), TeaqlQueryValue(upper)));
                    return this;
                }

                public RetailStoreRequest WithUpdateTimeIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.RetailStore.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY));
                    return this;
                }

                public RetailStoreRequest WithUpdateTimeIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.RetailStore.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY));
                    return this;
                }

                public RetailStoreRequest WithVersionIs(object val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.RetailStore.__TeaqlFields.VERSION_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RetailStoreRequest WithVersionIsNot(object val)
                {
                    _query.AndFilter(Expr.Ne(global::Generated.Models.RetailStore.__TeaqlFields.VERSION_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RetailStoreRequest WithVersionIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.RetailStore.__TeaqlFields.VERSION_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public RetailStoreRequest WithVersionNotIn(params object[] vals)
                {
                    _query.AndFilter(Expr.NotIn(global::Generated.Models.RetailStore.__TeaqlFields.VERSION_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public RetailStoreRequest WithVersionGreaterThan(object val)
                {
                    _query.AndFilter(Expr.Gt(global::Generated.Models.RetailStore.__TeaqlFields.VERSION_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RetailStoreRequest WithVersionGreaterThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Gte(global::Generated.Models.RetailStore.__TeaqlFields.VERSION_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RetailStoreRequest WithVersionLessThan(object val)
                {
                    _query.AndFilter(Expr.Lt(global::Generated.Models.RetailStore.__TeaqlFields.VERSION_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RetailStoreRequest WithVersionLessThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Lte(global::Generated.Models.RetailStore.__TeaqlFields.VERSION_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public RetailStoreRequest WithVersionBetween(object lower, object upper)
                {
                    _query.AndFilter(Expr.Between(global::Generated.Models.RetailStore.__TeaqlFields.VERSION_PROPERTY_QUERY, TeaqlQueryValue(lower), TeaqlQueryValue(upper)));
                    return this;
                }

                public RetailStoreRequest WithVersionIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.RetailStore.__TeaqlFields.VERSION_PROPERTY_QUERY));
                    return this;
                }

                public RetailStoreRequest WithVersionIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.RetailStore.__TeaqlFields.VERSION_PROPERTY_QUERY));
                    return this;
                }

                public RetailStoreRequest OrderByIdAscending()
                {
                    _query.OrderBy(global::Generated.Models.RetailStore.__TeaqlFields.ID_PROPERTY_QUERY, "asc");
                    return this;
                }

                public RetailStoreRequest OrderByIdDescending()
                {
                    _query.OrderBy(global::Generated.Models.RetailStore.__TeaqlFields.ID_PROPERTY_QUERY, "desc");
                    return this;
                }


                public RetailStoreRequest OrderByStoreCodeAscending()
                {
                    _query.OrderBy(global::Generated.Models.RetailStore.__TeaqlFields.STORE_CODE_PROPERTY_QUERY, "asc");
                    return this;
                }

                public RetailStoreRequest OrderByStoreCodeDescending()
                {
                    _query.OrderBy(global::Generated.Models.RetailStore.__TeaqlFields.STORE_CODE_PROPERTY_QUERY, "desc");
                    return this;
                }

                public RetailStoreRequest OrderByNameAscending()
                {
                    _query.OrderBy(global::Generated.Models.RetailStore.__TeaqlFields.NAME_PROPERTY_QUERY, "asc");
                    return this;
                }

                public RetailStoreRequest OrderByNameDescending()
                {
                    _query.OrderBy(global::Generated.Models.RetailStore.__TeaqlFields.NAME_PROPERTY_QUERY, "desc");
                    return this;
                }

                public RetailStoreRequest OrderByFloorSqmAscending()
                {
                    _query.OrderBy(global::Generated.Models.RetailStore.__TeaqlFields.FLOOR_SQM_PROPERTY_QUERY, "asc");
                    return this;
                }

                public RetailStoreRequest OrderByFloorSqmDescending()
                {
                    _query.OrderBy(global::Generated.Models.RetailStore.__TeaqlFields.FLOOR_SQM_PROPERTY_QUERY, "desc");
                    return this;
                }

                public RetailStoreRequest OrderByCreateTimeAscending()
                {
                    _query.OrderBy(global::Generated.Models.RetailStore.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, "asc");
                    return this;
                }

                public RetailStoreRequest OrderByCreateTimeDescending()
                {
                    _query.OrderBy(global::Generated.Models.RetailStore.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, "desc");
                    return this;
                }

                public RetailStoreRequest OrderByUpdateTimeAscending()
                {
                    _query.OrderBy(global::Generated.Models.RetailStore.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, "asc");
                    return this;
                }

                public RetailStoreRequest OrderByUpdateTimeDescending()
                {
                    _query.OrderBy(global::Generated.Models.RetailStore.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, "desc");
                    return this;
                }

                public RetailStoreRequest OrderByVersionAscending()
                {
                    _query.OrderBy(global::Generated.Models.RetailStore.__TeaqlFields.VERSION_PROPERTY_QUERY, "asc");
                    return this;
                }

                public RetailStoreRequest OrderByVersionDescending()
                {
                    _query.OrderBy(global::Generated.Models.RetailStore.__TeaqlFields.VERSION_PROPERTY_QUERY, "desc");
                    return this;
                }


        public RetailStoreRequest Count()
        {
            return CountAs("count");
        }

        public RetailStoreRequest CountAs(string retName)
        {
            _countRequested = true;
            _query.Aggregate("Count", "id", retName);
            _query.PageCountOperation = new QueryOperation("count", "CountAs", retName);
            return this;
        }

                public RetailStoreRequest MinFloorSqm()
                {
                    return MinFloorSqmAs("minOfFloorSqm");
                }

                public RetailStoreRequest MinFloorSqmAs(string retName)
                {
                    _query.Aggregate("min", global::Generated.Models.RetailStore.__TeaqlFields.FLOOR_SQM_PROPERTY_QUERY, retName);
                    return this;
                }
                public RetailStoreRequest MaxFloorSqm()
                {
                    return MaxFloorSqmAs("maxOfFloorSqm");
                }

                public RetailStoreRequest MaxFloorSqmAs(string retName)
                {
                    _query.Aggregate("max", global::Generated.Models.RetailStore.__TeaqlFields.FLOOR_SQM_PROPERTY_QUERY, retName);
                    return this;
                }
                public RetailStoreRequest SumFloorSqm()
                {
                    return SumFloorSqmAs("sumOfFloorSqm");
                }

                public RetailStoreRequest SumFloorSqmAs(string retName)
                {
                    _query.Aggregate("sum", global::Generated.Models.RetailStore.__TeaqlFields.FLOOR_SQM_PROPERTY_QUERY, retName);
                    return this;
                }
                public RetailStoreRequest AvgFloorSqm()
                {
                    return AvgFloorSqmAs("avgOfFloorSqm");
                }

                public RetailStoreRequest AvgFloorSqmAs(string retName)
                {
                    _query.Aggregate("avg", global::Generated.Models.RetailStore.__TeaqlFields.FLOOR_SQM_PROPERTY_QUERY, retName);
                    return this;
                }
                public RetailStoreRequest StandardDeviationFloorSqm()
                {
                    return StandardDeviationFloorSqmAs("standardDeviationOfFloorSqm");
                }

                public RetailStoreRequest StandardDeviationFloorSqmAs(string retName)
                {
                    _query.Aggregate("stddev", global::Generated.Models.RetailStore.__TeaqlFields.FLOOR_SQM_PROPERTY_QUERY, retName);
                    return this;
                }
                public RetailStoreRequest SquareRootOfPopulationStandardDeviationFloorSqm()
                {
                    return SquareRootOfPopulationStandardDeviationFloorSqmAs("squareRootOfPopulationStandardDeviationOfFloorSqm");
                }

                public RetailStoreRequest SquareRootOfPopulationStandardDeviationFloorSqmAs(string retName)
                {
                    _query.Aggregate("stddev_pop", global::Generated.Models.RetailStore.__TeaqlFields.FLOOR_SQM_PROPERTY_QUERY, retName);
                    return this;
                }
                public RetailStoreRequest SampleVarianceFloorSqm()
                {
                    return SampleVarianceFloorSqmAs("sampleVarianceOfFloorSqm");
                }

                public RetailStoreRequest SampleVarianceFloorSqmAs(string retName)
                {
                    _query.Aggregate("var_samp", global::Generated.Models.RetailStore.__TeaqlFields.FLOOR_SQM_PROPERTY_QUERY, retName);
                    return this;
                }
                public RetailStoreRequest SamplePopulationVarianceFloorSqm()
                {
                    return SamplePopulationVarianceFloorSqmAs("samplePopulationVarianceOfFloorSqm");
                }

                public RetailStoreRequest SamplePopulationVarianceFloorSqmAs(string retName)
                {
                    _query.Aggregate("var_pop", global::Generated.Models.RetailStore.__TeaqlFields.FLOOR_SQM_PROPERTY_QUERY, retName);
                    return this;
                }
                public RetailStoreRequest GroupById()
                {
                    _query.GroupBy(global::Generated.Models.RetailStore.__TeaqlFields.ID_PROPERTY_QUERY);
                    return this;
                }

                public RetailStoreRequest GroupByIdAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.RetailStore.__TeaqlFields.ID_PROPERTY_QUERY, retName);
                    return this;
                }
                public RetailStoreRequest GroupBySalesRegion()
                {
                    _query.GroupBy(global::Generated.Models.RetailStore.__TeaqlFields.SALES_REGION_PROPERTY_QUERY);
                    return this;
                }

                public RetailStoreRequest GroupBySalesRegionAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.RetailStore.__TeaqlFields.SALES_REGION_PROPERTY_QUERY, retName);
                    return this;
                }
                public RetailStoreRequest GroupByStoreCode()
                {
                    _query.GroupBy(global::Generated.Models.RetailStore.__TeaqlFields.STORE_CODE_PROPERTY_QUERY);
                    return this;
                }

                public RetailStoreRequest GroupByStoreCodeAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.RetailStore.__TeaqlFields.STORE_CODE_PROPERTY_QUERY, retName);
                    return this;
                }
                public RetailStoreRequest GroupByName()
                {
                    _query.GroupBy(global::Generated.Models.RetailStore.__TeaqlFields.NAME_PROPERTY_QUERY);
                    return this;
                }

                public RetailStoreRequest GroupByNameAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.RetailStore.__TeaqlFields.NAME_PROPERTY_QUERY, retName);
                    return this;
                }
                public RetailStoreRequest GroupByFloorSqm()
                {
                    _query.GroupBy(global::Generated.Models.RetailStore.__TeaqlFields.FLOOR_SQM_PROPERTY_QUERY);
                    return this;
                }

                public RetailStoreRequest GroupByFloorSqmAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.RetailStore.__TeaqlFields.FLOOR_SQM_PROPERTY_QUERY, retName);
                    return this;
                }
                public RetailStoreRequest GroupByCreateTime()
                {
                    _query.GroupBy(global::Generated.Models.RetailStore.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY);
                    return this;
                }

                public RetailStoreRequest GroupByCreateTimeAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.RetailStore.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, retName);
                    return this;
                }
                public RetailStoreRequest GroupByUpdateTime()
                {
                    _query.GroupBy(global::Generated.Models.RetailStore.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY);
                    return this;
                }

                public RetailStoreRequest GroupByUpdateTimeAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.RetailStore.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, retName);
                    return this;
                }
                public RetailStoreRequest GroupByVersion()
                {
                    _query.GroupBy(global::Generated.Models.RetailStore.__TeaqlFields.VERSION_PROPERTY_QUERY);
                    return this;
                }

                public RetailStoreRequest GroupByVersionAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.RetailStore.__TeaqlFields.VERSION_PROPERTY_QUERY, retName);
                    return this;
                }
                public RetailStoreRequest SelectSalesOrderList()
                {
                    return SelectSalesOrderListWith(new SalesOrderRequest());
                }

                public RetailStoreRequest SelectSalesOrderListWith(SalesOrderRequest child)
                {
                    _query.RelationQuery("SalesOrderList", "SalesOrder", "retail_store", true, child.GetQuery());
                    _query.RelationLoads[^1] = _query.RelationLoads[^1] with {
                        Operation = new QueryOperation("relation", "SelectSalesOrderListWith", Relation: "SalesOrderList")
                    };
                    return this;
                }
                public RetailStoreRequest HaveSalesOrders()
                    => WithSalesOrderListMatching(new SalesOrderRequest());

                public RetailStoreRequest HaveNoSalesOrders()
                    => WithoutSalesOrderListMatching(new SalesOrderRequest());

                public RetailStoreRequest WithSalesOrderListMatching(SalesOrderRequest child)
                {
                    _query.AndFilter(Expr.InSubquery("id", GeneratedRuntimeModule.Module.Metadata.GetEntity("SalesOrder")!, child.GetQuery(), "retail_store"));
                    return this;
                }

                public RetailStoreRequest WithoutSalesOrderListMatching(SalesOrderRequest child)
                {
                    _query.AndFilter(Expr.NotInSubquery("id", GeneratedRuntimeModule.Module.Metadata.GetEntity("SalesOrder")!, child.GetQuery(), "retail_store"));
                    return this;
                }
                public RetailStoreRequest CountSalesOrders()
                    => CountSalesOrdersAs("countSalesOrders");

                public RetailStoreRequest CountSalesOrdersAs(string alias)
                {
                    CountSalesOrdersWith(alias, new SalesOrderRequest());
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("count", "CountSalesOrdersAs", alias, "SalesOrderList")
                    };
                    return this;
                }

                public RetailStoreRequest CountSalesOrdersWith(string alias, SalesOrderRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.CountField("id", alias);
                    _query.RelationAggregate("SalesOrderList", "SalesOrder", "retail_store", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("count", "CountSalesOrdersWith", alias, "SalesOrderList")
                    };
                    return this;
                }

                public RetailStoreRequest MinTotalMinorOfSalesOrders()
                    => MinTotalMinorOfSalesOrdersAs("minOfTotalMinorOfSalesOrders", new SalesOrderRequest());

                public RetailStoreRequest MinTotalMinorOfSalesOrdersAs(string alias, SalesOrderRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("min", "total_minor", alias);
                    _query.RelationAggregate("SalesOrderList", "SalesOrder", "retail_store", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "MinTotalMinorOfSalesOrdersAs", alias, "SalesOrderList")
                    };
                    return this;
                }
                public RetailStoreRequest MaxTotalMinorOfSalesOrders()
                    => MaxTotalMinorOfSalesOrdersAs("maxOfTotalMinorOfSalesOrders", new SalesOrderRequest());

                public RetailStoreRequest MaxTotalMinorOfSalesOrdersAs(string alias, SalesOrderRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("max", "total_minor", alias);
                    _query.RelationAggregate("SalesOrderList", "SalesOrder", "retail_store", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "MaxTotalMinorOfSalesOrdersAs", alias, "SalesOrderList")
                    };
                    return this;
                }
                public RetailStoreRequest SumTotalMinorOfSalesOrders()
                    => SumTotalMinorOfSalesOrdersAs("sumOfTotalMinorOfSalesOrders", new SalesOrderRequest());

                public RetailStoreRequest SumTotalMinorOfSalesOrdersAs(string alias, SalesOrderRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("sum", "total_minor", alias);
                    _query.RelationAggregate("SalesOrderList", "SalesOrder", "retail_store", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SumTotalMinorOfSalesOrdersAs", alias, "SalesOrderList")
                    };
                    return this;
                }
                public RetailStoreRequest AvgTotalMinorOfSalesOrders()
                    => AvgTotalMinorOfSalesOrdersAs("avgOfTotalMinorOfSalesOrders", new SalesOrderRequest());

                public RetailStoreRequest AvgTotalMinorOfSalesOrdersAs(string alias, SalesOrderRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("avg", "total_minor", alias);
                    _query.RelationAggregate("SalesOrderList", "SalesOrder", "retail_store", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "AvgTotalMinorOfSalesOrdersAs", alias, "SalesOrderList")
                    };
                    return this;
                }
                public RetailStoreRequest StandardDeviationTotalMinorOfSalesOrders()
                    => StandardDeviationTotalMinorOfSalesOrdersAs("standardDeviationOfTotalMinorOfSalesOrders", new SalesOrderRequest());

                public RetailStoreRequest StandardDeviationTotalMinorOfSalesOrdersAs(string alias, SalesOrderRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("stddev", "total_minor", alias);
                    _query.RelationAggregate("SalesOrderList", "SalesOrder", "retail_store", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "StandardDeviationTotalMinorOfSalesOrdersAs", alias, "SalesOrderList")
                    };
                    return this;
                }
                public RetailStoreRequest SquareRootOfPopulationStandardDeviationTotalMinorOfSalesOrders()
                    => SquareRootOfPopulationStandardDeviationTotalMinorOfSalesOrdersAs("squareRootOfPopulationStandardDeviationOfTotalMinorOfSalesOrders", new SalesOrderRequest());

                public RetailStoreRequest SquareRootOfPopulationStandardDeviationTotalMinorOfSalesOrdersAs(string alias, SalesOrderRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("stddev_pop", "total_minor", alias);
                    _query.RelationAggregate("SalesOrderList", "SalesOrder", "retail_store", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SquareRootOfPopulationStandardDeviationTotalMinorOfSalesOrdersAs", alias, "SalesOrderList")
                    };
                    return this;
                }
                public RetailStoreRequest SampleVarianceTotalMinorOfSalesOrders()
                    => SampleVarianceTotalMinorOfSalesOrdersAs("sampleVarianceOfTotalMinorOfSalesOrders", new SalesOrderRequest());

                public RetailStoreRequest SampleVarianceTotalMinorOfSalesOrdersAs(string alias, SalesOrderRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("var_samp", "total_minor", alias);
                    _query.RelationAggregate("SalesOrderList", "SalesOrder", "retail_store", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SampleVarianceTotalMinorOfSalesOrdersAs", alias, "SalesOrderList")
                    };
                    return this;
                }
                public RetailStoreRequest SamplePopulationVarianceTotalMinorOfSalesOrders()
                    => SamplePopulationVarianceTotalMinorOfSalesOrdersAs("samplePopulationVarianceOfTotalMinorOfSalesOrders", new SalesOrderRequest());

                public RetailStoreRequest SamplePopulationVarianceTotalMinorOfSalesOrdersAs(string alias, SalesOrderRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("var_pop", "total_minor", alias);
                    _query.RelationAggregate("SalesOrderList", "SalesOrder", "retail_store", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SamplePopulationVarianceTotalMinorOfSalesOrdersAs", alias, "SalesOrderList")
                    };
                    return this;
                }
                public RetailStoreRequest MinCostMinorOfSalesOrders()
                    => MinCostMinorOfSalesOrdersAs("minOfCostMinorOfSalesOrders", new SalesOrderRequest());

                public RetailStoreRequest MinCostMinorOfSalesOrdersAs(string alias, SalesOrderRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("min", "cost_minor", alias);
                    _query.RelationAggregate("SalesOrderList", "SalesOrder", "retail_store", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "MinCostMinorOfSalesOrdersAs", alias, "SalesOrderList")
                    };
                    return this;
                }
                public RetailStoreRequest MaxCostMinorOfSalesOrders()
                    => MaxCostMinorOfSalesOrdersAs("maxOfCostMinorOfSalesOrders", new SalesOrderRequest());

                public RetailStoreRequest MaxCostMinorOfSalesOrdersAs(string alias, SalesOrderRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("max", "cost_minor", alias);
                    _query.RelationAggregate("SalesOrderList", "SalesOrder", "retail_store", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "MaxCostMinorOfSalesOrdersAs", alias, "SalesOrderList")
                    };
                    return this;
                }
                public RetailStoreRequest SumCostMinorOfSalesOrders()
                    => SumCostMinorOfSalesOrdersAs("sumOfCostMinorOfSalesOrders", new SalesOrderRequest());

                public RetailStoreRequest SumCostMinorOfSalesOrdersAs(string alias, SalesOrderRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("sum", "cost_minor", alias);
                    _query.RelationAggregate("SalesOrderList", "SalesOrder", "retail_store", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SumCostMinorOfSalesOrdersAs", alias, "SalesOrderList")
                    };
                    return this;
                }
                public RetailStoreRequest AvgCostMinorOfSalesOrders()
                    => AvgCostMinorOfSalesOrdersAs("avgOfCostMinorOfSalesOrders", new SalesOrderRequest());

                public RetailStoreRequest AvgCostMinorOfSalesOrdersAs(string alias, SalesOrderRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("avg", "cost_minor", alias);
                    _query.RelationAggregate("SalesOrderList", "SalesOrder", "retail_store", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "AvgCostMinorOfSalesOrdersAs", alias, "SalesOrderList")
                    };
                    return this;
                }
                public RetailStoreRequest StandardDeviationCostMinorOfSalesOrders()
                    => StandardDeviationCostMinorOfSalesOrdersAs("standardDeviationOfCostMinorOfSalesOrders", new SalesOrderRequest());

                public RetailStoreRequest StandardDeviationCostMinorOfSalesOrdersAs(string alias, SalesOrderRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("stddev", "cost_minor", alias);
                    _query.RelationAggregate("SalesOrderList", "SalesOrder", "retail_store", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "StandardDeviationCostMinorOfSalesOrdersAs", alias, "SalesOrderList")
                    };
                    return this;
                }
                public RetailStoreRequest SquareRootOfPopulationStandardDeviationCostMinorOfSalesOrders()
                    => SquareRootOfPopulationStandardDeviationCostMinorOfSalesOrdersAs("squareRootOfPopulationStandardDeviationOfCostMinorOfSalesOrders", new SalesOrderRequest());

                public RetailStoreRequest SquareRootOfPopulationStandardDeviationCostMinorOfSalesOrdersAs(string alias, SalesOrderRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("stddev_pop", "cost_minor", alias);
                    _query.RelationAggregate("SalesOrderList", "SalesOrder", "retail_store", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SquareRootOfPopulationStandardDeviationCostMinorOfSalesOrdersAs", alias, "SalesOrderList")
                    };
                    return this;
                }
                public RetailStoreRequest SampleVarianceCostMinorOfSalesOrders()
                    => SampleVarianceCostMinorOfSalesOrdersAs("sampleVarianceOfCostMinorOfSalesOrders", new SalesOrderRequest());

                public RetailStoreRequest SampleVarianceCostMinorOfSalesOrdersAs(string alias, SalesOrderRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("var_samp", "cost_minor", alias);
                    _query.RelationAggregate("SalesOrderList", "SalesOrder", "retail_store", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SampleVarianceCostMinorOfSalesOrdersAs", alias, "SalesOrderList")
                    };
                    return this;
                }
                public RetailStoreRequest SamplePopulationVarianceCostMinorOfSalesOrders()
                    => SamplePopulationVarianceCostMinorOfSalesOrdersAs("samplePopulationVarianceOfCostMinorOfSalesOrders", new SalesOrderRequest());

                public RetailStoreRequest SamplePopulationVarianceCostMinorOfSalesOrdersAs(string alias, SalesOrderRequest child)
                {
                    var query = child.GetQuery().CloneForExecution();
                    query.AggregateItems.Clear(); query.Aggregate("var_pop", "cost_minor", alias);
                    _query.RelationAggregate("SalesOrderList", "SalesOrder", "retail_store", alias, query, true);
                    _query.RelationAggregates[^1] = _query.RelationAggregates[^1] with {
                        Operation = new QueryOperation("aggregate", "SamplePopulationVarianceCostMinorOfSalesOrdersAs", alias, "SalesOrderList")
                    };
                    return this;
                }
                public RetailStoreRequest StatsFromSalesOrders(SalesOrderRequest child)
                    => StatsFromSalesOrdersAs("refinements", child);

                public RetailStoreRequest StatsFromSalesOrdersAs(string alias, SalesOrderRequest child, bool singleResult = false)
                {
                    _query.StatsFrom("SalesOrderList", alias, child.GetQuery(), singleResult,
                        new QueryOperation("aggregate", "StatsFromSalesOrdersAs", alias, "SalesOrderList"));
                    return this;
                }
                public RetailStoreRequest FacetBySalesRegionAs(
                    string name, SalesRegionRequest request,
                    bool includeAllFacets = true)
                {
                    _query.Facets.Add(new FacetRequest(
                        name, global::Generated.Models.RetailStore.__TeaqlFields.SALES_REGION_PROPERTY_MEMBER, request.GetQuery(), includeAllFacets) {
                        Operation = new QueryOperation("facet", "FacetBySalesRegionAs", name, global::Generated.Models.RetailStore.__TeaqlFields.SALES_REGION_PROPERTY_QUERY)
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

        private async Task<Generated.Models.RetailStore?> ExecuteForOneInternalAsync(UserContext context)
        {
            var entities = await ExecuteTypedListInternalAsync(context, true);
            return entities.Count == 0 ? null : entities[0];
        }

        private Task<SmartList<Generated.Models.RetailStore>> ExecuteForListWithMetadataInternalAsync(UserContext context)
            => ExecuteTypedListInternalAsync(context, false);

        private async Task<SmartList<Generated.Models.RetailStore>> ExecuteTypedListInternalAsync(UserContext context, bool limitOne)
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
            var entities = new SmartList<Generated.Models.RetailStore>() {
                TotalCount = result.TotalCount, Aggregations = result.Aggregations,
                Summary = result.Summary, Facets = result.Facets
            };
            foreach (var row in result)
                entities.Add(Generated.Models.RetailStore.FromRecord(row, new EntityRoot()));
            global::TeaQL.Runtime.EntityQueryProperties.CaptureList(entities, request.Query);
            return entities;
        }

        private IAsyncEnumerable<Generated.Models.RetailStore> ExecuteForStreamInternalAsync(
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
                    Generated.Models.RetailStore.FromRecord(row, new EntityRoot()), request.Query),
                chunkSize, cancellationToken);
        }

        private void EnsureIntent()
        {
            _ = new QueryIntent(_comment, _purpose);
        }

    }

    public sealed class ExecutableRetailStoreRequest
    {
        private readonly Func<UserContext, Task<QueryResult>> _executeForRows;
        private readonly Func<UserContext, Task<Generated.Models.RetailStore?>> _executeForOne;
        private readonly Func<UserContext, Task<SmartList<Generated.Models.RetailStore>>> _executeForList;
        private readonly Func<UserContext, int, CancellationToken, IAsyncEnumerable<Generated.Models.RetailStore>> _executeForStream;
        private readonly Action<string> _comment;
        private readonly Action _ensureIntent;

        internal ExecutableRetailStoreRequest(
            Func<UserContext, Task<QueryResult>> executeForRows,
            Func<UserContext, Task<Generated.Models.RetailStore?>> executeForOne,
            Func<UserContext, Task<SmartList<Generated.Models.RetailStore>>> executeForList,
            Func<UserContext, int, CancellationToken, IAsyncEnumerable<Generated.Models.RetailStore>> executeForStream,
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

        public ExecutableRetailStoreRequest Comment(string c)
        {
            _comment(c);
            return this;
        }

        public async Task<Generated.Models.RetailStore> NewEntityAsync(UserContext context)
        {
            _ensureIntent();
            ArgumentNullException.ThrowIfNull(context);
            var identity = checked((long)await context.NextIdAsync("RetailStore").ConfigureAwait(false));
            return context.InitializeEntity("RetailStore", Generated.Models.RetailStore.TeaqlNewWithReservedId(identity),
                entity => entity.TeaqlValidateReservedIdentity(identity));
        }
        public Task<QueryResult> ExecuteForRowsAsync(UserContext context)
            => _executeForRows(context);

        public Task<SmartList<Generated.Models.RetailStore>> ExecuteForListAsync(UserContext context)
            => _executeForList(context);

        public IAsyncEnumerable<Generated.Models.RetailStore> ExecuteForStreamAsync(
            UserContext context,
            int chunkSize = 1000,
            CancellationToken cancellationToken = default)
            => _executeForStream(context, chunkSize, cancellationToken);

        public Task<Generated.Models.RetailStore?> ExecuteForOneAsync(
            UserContext context)
            => _executeForOne(context);
    }

}