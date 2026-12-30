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
    public class ReturnCreditRequest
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

        public ReturnCreditRequest()
        {
            _query = new SelectQuery("ReturnCredit");
            _query.Project("id");
            _query.Project("version");
            _query.AndFilter(new FilterExpression { Operator = "gt", Field = "version", Expected = 0L });
        }

        public SelectQuery GetQuery() => _query;

        public ReturnCreditRequest FilterByJson(string source, Action<DynamicSearchWarning>? warn = null)
        {
            var result = DynamicSearch.MergeGeneratedScalar(_query, source, GeneratedSearchModels.Models, warn);
            _query = result.Query;
            _dynamicSearchWarnings.AddRange(result.Warnings);
            return this;
        }

        public IReadOnlyList<DynamicSearchWarning> DynamicSearchWarnings => _dynamicSearchWarnings.ToArray();

        public ReturnCreditRequest WithDeletedRows()
        {
            _query.Filters.RemoveAll(filter => filter.Field == "version" && filter.Operator == "gt");
            return this;
        }

        public ReturnCreditRequest DeletedRowsOnly()
        {
            WithDeletedRows();
            _query.AndFilter(new FilterExpression { Operator = "lt", Field = "version", Expected = 0L });
            return this;
        }

        public ReturnCreditRequest Comment(string c)
        {
            _query.Comment(c);
            _comment = c;
            return this;
        }

        public ExecutableReturnCreditRequest Purpose(string p)
        {
            p = QueryIntent.RequirePurpose(p);
            _query.Purpose(p);
            _purpose = p;
            return new ExecutableReturnCreditRequest(
                ExecuteForListInternalAsync,
                ExecuteForOneInternalAsync,
                ExecuteForListWithMetadataInternalAsync,
                ExecuteForStreamInternalAsync,
                c => Comment(c),
                EnsureIntent);
        }

        public ReturnCreditRequest OptimizeForContinuousPageFetch()
        {
            _query.OptimizeForContinuousPageFetch();
            return this;
        }

        public ReturnCreditRequest OptimizeForContinuousPageFetchWith(string namespaceName, int ttlSeconds)
        {
            _query.OptimizeForContinuousPageFetchWith(namespaceName, ttlSeconds);
            return this;
        }

        public ReturnCreditRequest OptimizePaginationWithIdSet()
        {
            _query.OptimizePaginationWithIdSet();
            return this;
        }

        public ReturnCreditRequest OptimizePaginationWithIdSet(string namespaceName, int ttlSeconds, int maxIds)
        {
            _query.OptimizePaginationWithIdSet(namespaceName, ttlSeconds, maxIds);
            return this;
        }

        public ReturnCreditRequest TopNProbeParentThreshold(int threshold)
        {
            _query.TopNProbeParentThreshold(threshold);
            return this;
        }

        public ReturnCreditRequest Limit(int n)
        {
            _query.Limit(n);
            return this;
        }

        public ReturnCreditRequest Offset(int n)
        {
            _query.Offset(n);
            return this;
        }

        public ReturnCreditRequest SelectSelfFields()
        {
            _query.Project(global::Generated.Models.ReturnCredit.__TeaqlFields.ID_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.ReturnCredit.__TeaqlFields.SALES_LINE_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.ReturnCredit.__TeaqlFields.REFUND_STATUS_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.ReturnCredit.__TeaqlFields.CREDIT_NUMBER_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.ReturnCredit.__TeaqlFields.CREDIT_DATE_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.ReturnCredit.__TeaqlFields.RETURNED_UNITS_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.ReturnCredit.__TeaqlFields.REFUND_MINOR_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.ReturnCredit.__TeaqlFields.RECOVERED_COST_MINOR_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.ReturnCredit.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.ReturnCredit.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY);
            _query.Project(global::Generated.Models.ReturnCredit.__TeaqlFields.VERSION_PROPERTY_QUERY);
            return this;
        }

                public ReturnCreditRequest SelectId()
                {
                    _query.Project(global::Generated.Models.ReturnCredit.__TeaqlFields.ID_PROPERTY_QUERY);
                    return this;
                }



                public ReturnCreditRequest SelectCreditNumber()
                {
                    _query.Project(global::Generated.Models.ReturnCredit.__TeaqlFields.CREDIT_NUMBER_PROPERTY_QUERY);
                    return this;
                }

                public ReturnCreditRequest SelectCreditDate()
                {
                    _query.Project(global::Generated.Models.ReturnCredit.__TeaqlFields.CREDIT_DATE_PROPERTY_QUERY);
                    return this;
                }

                public ReturnCreditRequest SelectReturnedUnits()
                {
                    _query.Project(global::Generated.Models.ReturnCredit.__TeaqlFields.RETURNED_UNITS_PROPERTY_QUERY);
                    return this;
                }

                public ReturnCreditRequest SelectRefundMinor()
                {
                    _query.Project(global::Generated.Models.ReturnCredit.__TeaqlFields.REFUND_MINOR_PROPERTY_QUERY);
                    return this;
                }

                public ReturnCreditRequest SelectRecoveredCostMinor()
                {
                    _query.Project(global::Generated.Models.ReturnCredit.__TeaqlFields.RECOVERED_COST_MINOR_PROPERTY_QUERY);
                    return this;
                }

                public ReturnCreditRequest SelectCreateTime()
                {
                    _query.Project(global::Generated.Models.ReturnCredit.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY);
                    return this;
                }

                public ReturnCreditRequest SelectUpdateTime()
                {
                    _query.Project(global::Generated.Models.ReturnCredit.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY);
                    return this;
                }

                public ReturnCreditRequest SelectVersion()
                {
                    _query.Project(global::Generated.Models.ReturnCredit.__TeaqlFields.VERSION_PROPERTY_QUERY);
                    return this;
                }

                public ReturnCreditRequest SelectSalesLine()
                {
                    return SelectSalesLineWith(new SalesLineRequest());
                }

                public ReturnCreditRequest SelectSalesLineWith(SalesLineRequest related)
                {
                    _query.Project(global::Generated.Models.ReturnCredit.__TeaqlFields.SALES_LINE_PROPERTY_QUERY);
                    _query.ForwardRelationQuery(global::Generated.Models.ReturnCredit.__TeaqlFields.SALES_LINE_PROPERTY_MEMBER, "SalesLine", global::Generated.Models.ReturnCredit.__TeaqlFields.SALES_LINE_PROPERTY_QUERY, related.GetQuery());
                    _query.RelationLoads[^1] = _query.RelationLoads[^1] with {
                        Operation = new QueryOperation("relation", "SelectSalesLineWith", Relation: global::Generated.Models.ReturnCredit.__TeaqlFields.SALES_LINE_PROPERTY_MEMBER)
                    };
                    return this;
                }
                public ReturnCreditRequest SelectRefundStatus()
                {
                    return SelectRefundStatusWith(new RefundStatusRequest());
                }

                public ReturnCreditRequest SelectRefundStatusWith(RefundStatusRequest related)
                {
                    _query.Project(global::Generated.Models.ReturnCredit.__TeaqlFields.REFUND_STATUS_PROPERTY_QUERY);
                    _query.ForwardRelationQuery(global::Generated.Models.ReturnCredit.__TeaqlFields.REFUND_STATUS_PROPERTY_MEMBER, "RefundStatus", global::Generated.Models.ReturnCredit.__TeaqlFields.REFUND_STATUS_PROPERTY_QUERY, related.GetQuery());
                    _query.RelationLoads[^1] = _query.RelationLoads[^1] with {
                        Operation = new QueryOperation("relation", "SelectRefundStatusWith", Relation: global::Generated.Models.ReturnCredit.__TeaqlFields.REFUND_STATUS_PROPERTY_MEMBER)
                    };
                    return this;
                }
                public ReturnCreditRequest WithSalesLineMatching(SalesLineRequest related)
                {
                    _query.AndFilter(Expr.InSubquery(global::Generated.Models.ReturnCredit.__TeaqlFields.SALES_LINE_PROPERTY_QUERY, GeneratedRuntimeModule.Module.Metadata.GetEntity("SalesLine")!, related.GetQuery(), "id"));
                    return this;
                }

                public ReturnCreditRequest WithoutSalesLineMatching(SalesLineRequest related)
                {
                    _query.AndFilter(Expr.NotInSubquery(global::Generated.Models.ReturnCredit.__TeaqlFields.SALES_LINE_PROPERTY_QUERY, GeneratedRuntimeModule.Module.Metadata.GetEntity("SalesLine")!, related.GetQuery(), "id"));
                    return this;
                }
                public ReturnCreditRequest WithRefundStatusMatching(RefundStatusRequest related)
                {
                    _query.AndFilter(Expr.InSubquery(global::Generated.Models.ReturnCredit.__TeaqlFields.REFUND_STATUS_PROPERTY_QUERY, GeneratedRuntimeModule.Module.Metadata.GetEntity("RefundStatus")!, related.GetQuery(), "id"));
                    return this;
                }

                public ReturnCreditRequest WithoutRefundStatusMatching(RefundStatusRequest related)
                {
                    _query.AndFilter(Expr.NotInSubquery(global::Generated.Models.ReturnCredit.__TeaqlFields.REFUND_STATUS_PROPERTY_QUERY, GeneratedRuntimeModule.Module.Metadata.GetEntity("RefundStatus")!, related.GetQuery(), "id"));
                    return this;
                }

                public ReturnCreditRequest WithIdIs(object val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.ReturnCredit.__TeaqlFields.ID_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ReturnCreditRequest WithIdIsNot(object val)
                {
                    _query.AndFilter(Expr.Ne(global::Generated.Models.ReturnCredit.__TeaqlFields.ID_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ReturnCreditRequest WithIdIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.ReturnCredit.__TeaqlFields.ID_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public ReturnCreditRequest WithIdNotIn(params object[] vals)
                {
                    _query.AndFilter(Expr.NotIn(global::Generated.Models.ReturnCredit.__TeaqlFields.ID_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public ReturnCreditRequest WithIdGreaterThan(object val)
                {
                    _query.AndFilter(Expr.Gt(global::Generated.Models.ReturnCredit.__TeaqlFields.ID_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ReturnCreditRequest WithIdGreaterThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Gte(global::Generated.Models.ReturnCredit.__TeaqlFields.ID_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ReturnCreditRequest WithIdLessThan(object val)
                {
                    _query.AndFilter(Expr.Lt(global::Generated.Models.ReturnCredit.__TeaqlFields.ID_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ReturnCreditRequest WithIdLessThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Lte(global::Generated.Models.ReturnCredit.__TeaqlFields.ID_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ReturnCreditRequest WithIdBetween(object lower, object upper)
                {
                    _query.AndFilter(Expr.Between(global::Generated.Models.ReturnCredit.__TeaqlFields.ID_PROPERTY_QUERY, TeaqlQueryValue(lower), TeaqlQueryValue(upper)));
                    return this;
                }

                public ReturnCreditRequest WithIdIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.ReturnCredit.__TeaqlFields.ID_PROPERTY_QUERY));
                    return this;
                }

                public ReturnCreditRequest WithIdIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.ReturnCredit.__TeaqlFields.ID_PROPERTY_QUERY));
                    return this;
                }

                public ReturnCreditRequest FilterBySalesLine(object val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.ReturnCredit.__TeaqlFields.SALES_LINE_PROPERTY_QUERY, val));
                    return this;
                }

                public ReturnCreditRequest FilterBySalesLineIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.ReturnCredit.__TeaqlFields.SALES_LINE_PROPERTY_QUERY, vals));
                    return this;
                }

                public ReturnCreditRequest WithSalesLineIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.ReturnCredit.__TeaqlFields.SALES_LINE_PROPERTY_QUERY));
                    return this;
                }

                public ReturnCreditRequest WithSalesLineIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.ReturnCredit.__TeaqlFields.SALES_LINE_PROPERTY_QUERY));
                    return this;
                }

                public ReturnCreditRequest FilterByRefundStatus(object val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.ReturnCredit.__TeaqlFields.REFUND_STATUS_PROPERTY_QUERY, val));
                    return this;
                }

                public ReturnCreditRequest FilterByRefundStatusIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.ReturnCredit.__TeaqlFields.REFUND_STATUS_PROPERTY_QUERY, vals));
                    return this;
                }

                public ReturnCreditRequest WithRefundStatusIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.ReturnCredit.__TeaqlFields.REFUND_STATUS_PROPERTY_QUERY));
                    return this;
                }

                public ReturnCreditRequest WithRefundStatusIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.ReturnCredit.__TeaqlFields.REFUND_STATUS_PROPERTY_QUERY));
                    return this;
                }
                public ReturnCreditRequest WithRefundStatusIsRequested()
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.ReturnCredit.__TeaqlFields.REFUND_STATUS_PROPERTY_QUERY, 1001L));
                    return this;
                }

                public ReturnCreditRequest WithRefundStatusIsSettled()
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.ReturnCredit.__TeaqlFields.REFUND_STATUS_PROPERTY_QUERY, 1002L));
                    return this;
                }

                public ReturnCreditRequest WithRefundStatusIsRejected()
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.ReturnCredit.__TeaqlFields.REFUND_STATUS_PROPERTY_QUERY, 1003L));
                    return this;
                }


                public ReturnCreditRequest WithCreditNumberContaining(string val)
                {
                    _query.AndFilter(Expr.Contain(global::Generated.Models.ReturnCredit.__TeaqlFields.CREDIT_NUMBER_PROPERTY_QUERY, val));
                    return this;
                }

                public ReturnCreditRequest WithCreditNumberIs(string val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.ReturnCredit.__TeaqlFields.CREDIT_NUMBER_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }
                public ReturnCreditRequest WithCreditNumberIsNot(object val)
                {
                    _query.AndFilter(Expr.Ne(global::Generated.Models.ReturnCredit.__TeaqlFields.CREDIT_NUMBER_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ReturnCreditRequest WithCreditNumberIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.ReturnCredit.__TeaqlFields.CREDIT_NUMBER_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public ReturnCreditRequest WithCreditNumberNotIn(params object[] vals)
                {
                    _query.AndFilter(Expr.NotIn(global::Generated.Models.ReturnCredit.__TeaqlFields.CREDIT_NUMBER_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public ReturnCreditRequest WithCreditNumberGreaterThan(object val)
                {
                    _query.AndFilter(Expr.Gt(global::Generated.Models.ReturnCredit.__TeaqlFields.CREDIT_NUMBER_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ReturnCreditRequest WithCreditNumberGreaterThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Gte(global::Generated.Models.ReturnCredit.__TeaqlFields.CREDIT_NUMBER_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ReturnCreditRequest WithCreditNumberLessThan(object val)
                {
                    _query.AndFilter(Expr.Lt(global::Generated.Models.ReturnCredit.__TeaqlFields.CREDIT_NUMBER_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ReturnCreditRequest WithCreditNumberLessThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Lte(global::Generated.Models.ReturnCredit.__TeaqlFields.CREDIT_NUMBER_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ReturnCreditRequest WithCreditNumberBetween(object lower, object upper)
                {
                    _query.AndFilter(Expr.Between(global::Generated.Models.ReturnCredit.__TeaqlFields.CREDIT_NUMBER_PROPERTY_QUERY, TeaqlQueryValue(lower), TeaqlQueryValue(upper)));
                    return this;
                }

                public ReturnCreditRequest WithCreditNumberIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.ReturnCredit.__TeaqlFields.CREDIT_NUMBER_PROPERTY_QUERY));
                    return this;
                }

                public ReturnCreditRequest WithCreditNumberIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.ReturnCredit.__TeaqlFields.CREDIT_NUMBER_PROPERTY_QUERY));
                    return this;
                }
                public ReturnCreditRequest WithCreditNumberNotContaining(string val)
                {
                    _query.AndFilter(Expr.NotContain(global::Generated.Models.ReturnCredit.__TeaqlFields.CREDIT_NUMBER_PROPERTY_QUERY, val));
                    return this;
                }

                public ReturnCreditRequest WithCreditNumberStartingWith(string val)
                {
                    _query.AndFilter(Expr.BeginWith(global::Generated.Models.ReturnCredit.__TeaqlFields.CREDIT_NUMBER_PROPERTY_QUERY, val));
                    return this;
                }

                public ReturnCreditRequest WithCreditNumberNotStartingWith(string val)
                {
                    _query.AndFilter(Expr.NotBeginWith(global::Generated.Models.ReturnCredit.__TeaqlFields.CREDIT_NUMBER_PROPERTY_QUERY, val));
                    return this;
                }

                public ReturnCreditRequest WithCreditNumberEndingWith(string val)
                {
                    _query.AndFilter(Expr.EndWith(global::Generated.Models.ReturnCredit.__TeaqlFields.CREDIT_NUMBER_PROPERTY_QUERY, val));
                    return this;
                }

                public ReturnCreditRequest WithCreditNumberNotEndingWith(string val)
                {
                    _query.AndFilter(Expr.NotEndWith(global::Generated.Models.ReturnCredit.__TeaqlFields.CREDIT_NUMBER_PROPERTY_QUERY, val));
                    return this;
                }

                public ReturnCreditRequest WithCreditNumberSoundingLike(string val)
                {
                    _query.AndFilter(Expr.SoundLike(global::Generated.Models.ReturnCredit.__TeaqlFields.CREDIT_NUMBER_PROPERTY_QUERY, val));
                    return this;
                }

                public ReturnCreditRequest WithCreditDateIs(object val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.ReturnCredit.__TeaqlFields.CREDIT_DATE_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ReturnCreditRequest WithCreditDateIsNot(object val)
                {
                    _query.AndFilter(Expr.Ne(global::Generated.Models.ReturnCredit.__TeaqlFields.CREDIT_DATE_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ReturnCreditRequest WithCreditDateIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.ReturnCredit.__TeaqlFields.CREDIT_DATE_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public ReturnCreditRequest WithCreditDateNotIn(params object[] vals)
                {
                    _query.AndFilter(Expr.NotIn(global::Generated.Models.ReturnCredit.__TeaqlFields.CREDIT_DATE_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public ReturnCreditRequest WithCreditDateGreaterThan(object val)
                {
                    _query.AndFilter(Expr.Gt(global::Generated.Models.ReturnCredit.__TeaqlFields.CREDIT_DATE_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ReturnCreditRequest WithCreditDateGreaterThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Gte(global::Generated.Models.ReturnCredit.__TeaqlFields.CREDIT_DATE_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ReturnCreditRequest WithCreditDateLessThan(object val)
                {
                    _query.AndFilter(Expr.Lt(global::Generated.Models.ReturnCredit.__TeaqlFields.CREDIT_DATE_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ReturnCreditRequest WithCreditDateLessThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Lte(global::Generated.Models.ReturnCredit.__TeaqlFields.CREDIT_DATE_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ReturnCreditRequest WithCreditDateBetween(object lower, object upper)
                {
                    _query.AndFilter(Expr.Between(global::Generated.Models.ReturnCredit.__TeaqlFields.CREDIT_DATE_PROPERTY_QUERY, TeaqlQueryValue(lower), TeaqlQueryValue(upper)));
                    return this;
                }

                public ReturnCreditRequest WithCreditDateIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.ReturnCredit.__TeaqlFields.CREDIT_DATE_PROPERTY_QUERY));
                    return this;
                }

                public ReturnCreditRequest WithCreditDateIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.ReturnCredit.__TeaqlFields.CREDIT_DATE_PROPERTY_QUERY));
                    return this;
                }

                public ReturnCreditRequest WithReturnedUnitsIs(object val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.ReturnCredit.__TeaqlFields.RETURNED_UNITS_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ReturnCreditRequest WithReturnedUnitsIsNot(object val)
                {
                    _query.AndFilter(Expr.Ne(global::Generated.Models.ReturnCredit.__TeaqlFields.RETURNED_UNITS_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ReturnCreditRequest WithReturnedUnitsIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.ReturnCredit.__TeaqlFields.RETURNED_UNITS_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public ReturnCreditRequest WithReturnedUnitsNotIn(params object[] vals)
                {
                    _query.AndFilter(Expr.NotIn(global::Generated.Models.ReturnCredit.__TeaqlFields.RETURNED_UNITS_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public ReturnCreditRequest WithReturnedUnitsGreaterThan(object val)
                {
                    _query.AndFilter(Expr.Gt(global::Generated.Models.ReturnCredit.__TeaqlFields.RETURNED_UNITS_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ReturnCreditRequest WithReturnedUnitsGreaterThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Gte(global::Generated.Models.ReturnCredit.__TeaqlFields.RETURNED_UNITS_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ReturnCreditRequest WithReturnedUnitsLessThan(object val)
                {
                    _query.AndFilter(Expr.Lt(global::Generated.Models.ReturnCredit.__TeaqlFields.RETURNED_UNITS_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ReturnCreditRequest WithReturnedUnitsLessThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Lte(global::Generated.Models.ReturnCredit.__TeaqlFields.RETURNED_UNITS_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ReturnCreditRequest WithReturnedUnitsBetween(object lower, object upper)
                {
                    _query.AndFilter(Expr.Between(global::Generated.Models.ReturnCredit.__TeaqlFields.RETURNED_UNITS_PROPERTY_QUERY, TeaqlQueryValue(lower), TeaqlQueryValue(upper)));
                    return this;
                }

                public ReturnCreditRequest WithReturnedUnitsIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.ReturnCredit.__TeaqlFields.RETURNED_UNITS_PROPERTY_QUERY));
                    return this;
                }

                public ReturnCreditRequest WithReturnedUnitsIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.ReturnCredit.__TeaqlFields.RETURNED_UNITS_PROPERTY_QUERY));
                    return this;
                }

                public ReturnCreditRequest WithRefundMinorIs(object val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.ReturnCredit.__TeaqlFields.REFUND_MINOR_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ReturnCreditRequest WithRefundMinorIsNot(object val)
                {
                    _query.AndFilter(Expr.Ne(global::Generated.Models.ReturnCredit.__TeaqlFields.REFUND_MINOR_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ReturnCreditRequest WithRefundMinorIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.ReturnCredit.__TeaqlFields.REFUND_MINOR_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public ReturnCreditRequest WithRefundMinorNotIn(params object[] vals)
                {
                    _query.AndFilter(Expr.NotIn(global::Generated.Models.ReturnCredit.__TeaqlFields.REFUND_MINOR_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public ReturnCreditRequest WithRefundMinorGreaterThan(object val)
                {
                    _query.AndFilter(Expr.Gt(global::Generated.Models.ReturnCredit.__TeaqlFields.REFUND_MINOR_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ReturnCreditRequest WithRefundMinorGreaterThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Gte(global::Generated.Models.ReturnCredit.__TeaqlFields.REFUND_MINOR_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ReturnCreditRequest WithRefundMinorLessThan(object val)
                {
                    _query.AndFilter(Expr.Lt(global::Generated.Models.ReturnCredit.__TeaqlFields.REFUND_MINOR_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ReturnCreditRequest WithRefundMinorLessThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Lte(global::Generated.Models.ReturnCredit.__TeaqlFields.REFUND_MINOR_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ReturnCreditRequest WithRefundMinorBetween(object lower, object upper)
                {
                    _query.AndFilter(Expr.Between(global::Generated.Models.ReturnCredit.__TeaqlFields.REFUND_MINOR_PROPERTY_QUERY, TeaqlQueryValue(lower), TeaqlQueryValue(upper)));
                    return this;
                }

                public ReturnCreditRequest WithRefundMinorIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.ReturnCredit.__TeaqlFields.REFUND_MINOR_PROPERTY_QUERY));
                    return this;
                }

                public ReturnCreditRequest WithRefundMinorIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.ReturnCredit.__TeaqlFields.REFUND_MINOR_PROPERTY_QUERY));
                    return this;
                }

                public ReturnCreditRequest WithRecoveredCostMinorIs(object val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.ReturnCredit.__TeaqlFields.RECOVERED_COST_MINOR_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ReturnCreditRequest WithRecoveredCostMinorIsNot(object val)
                {
                    _query.AndFilter(Expr.Ne(global::Generated.Models.ReturnCredit.__TeaqlFields.RECOVERED_COST_MINOR_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ReturnCreditRequest WithRecoveredCostMinorIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.ReturnCredit.__TeaqlFields.RECOVERED_COST_MINOR_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public ReturnCreditRequest WithRecoveredCostMinorNotIn(params object[] vals)
                {
                    _query.AndFilter(Expr.NotIn(global::Generated.Models.ReturnCredit.__TeaqlFields.RECOVERED_COST_MINOR_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public ReturnCreditRequest WithRecoveredCostMinorGreaterThan(object val)
                {
                    _query.AndFilter(Expr.Gt(global::Generated.Models.ReturnCredit.__TeaqlFields.RECOVERED_COST_MINOR_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ReturnCreditRequest WithRecoveredCostMinorGreaterThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Gte(global::Generated.Models.ReturnCredit.__TeaqlFields.RECOVERED_COST_MINOR_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ReturnCreditRequest WithRecoveredCostMinorLessThan(object val)
                {
                    _query.AndFilter(Expr.Lt(global::Generated.Models.ReturnCredit.__TeaqlFields.RECOVERED_COST_MINOR_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ReturnCreditRequest WithRecoveredCostMinorLessThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Lte(global::Generated.Models.ReturnCredit.__TeaqlFields.RECOVERED_COST_MINOR_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ReturnCreditRequest WithRecoveredCostMinorBetween(object lower, object upper)
                {
                    _query.AndFilter(Expr.Between(global::Generated.Models.ReturnCredit.__TeaqlFields.RECOVERED_COST_MINOR_PROPERTY_QUERY, TeaqlQueryValue(lower), TeaqlQueryValue(upper)));
                    return this;
                }

                public ReturnCreditRequest WithRecoveredCostMinorIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.ReturnCredit.__TeaqlFields.RECOVERED_COST_MINOR_PROPERTY_QUERY));
                    return this;
                }

                public ReturnCreditRequest WithRecoveredCostMinorIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.ReturnCredit.__TeaqlFields.RECOVERED_COST_MINOR_PROPERTY_QUERY));
                    return this;
                }

                public ReturnCreditRequest WithCreateTimeIs(object val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.ReturnCredit.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ReturnCreditRequest WithCreateTimeIsNot(object val)
                {
                    _query.AndFilter(Expr.Ne(global::Generated.Models.ReturnCredit.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ReturnCreditRequest WithCreateTimeIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.ReturnCredit.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public ReturnCreditRequest WithCreateTimeNotIn(params object[] vals)
                {
                    _query.AndFilter(Expr.NotIn(global::Generated.Models.ReturnCredit.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public ReturnCreditRequest WithCreateTimeGreaterThan(object val)
                {
                    _query.AndFilter(Expr.Gt(global::Generated.Models.ReturnCredit.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ReturnCreditRequest WithCreateTimeGreaterThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Gte(global::Generated.Models.ReturnCredit.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ReturnCreditRequest WithCreateTimeLessThan(object val)
                {
                    _query.AndFilter(Expr.Lt(global::Generated.Models.ReturnCredit.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ReturnCreditRequest WithCreateTimeLessThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Lte(global::Generated.Models.ReturnCredit.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ReturnCreditRequest WithCreateTimeBetween(object lower, object upper)
                {
                    _query.AndFilter(Expr.Between(global::Generated.Models.ReturnCredit.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(lower), TeaqlQueryValue(upper)));
                    return this;
                }

                public ReturnCreditRequest WithCreateTimeIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.ReturnCredit.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY));
                    return this;
                }

                public ReturnCreditRequest WithCreateTimeIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.ReturnCredit.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY));
                    return this;
                }

                public ReturnCreditRequest WithUpdateTimeIs(object val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.ReturnCredit.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ReturnCreditRequest WithUpdateTimeIsNot(object val)
                {
                    _query.AndFilter(Expr.Ne(global::Generated.Models.ReturnCredit.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ReturnCreditRequest WithUpdateTimeIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.ReturnCredit.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public ReturnCreditRequest WithUpdateTimeNotIn(params object[] vals)
                {
                    _query.AndFilter(Expr.NotIn(global::Generated.Models.ReturnCredit.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public ReturnCreditRequest WithUpdateTimeGreaterThan(object val)
                {
                    _query.AndFilter(Expr.Gt(global::Generated.Models.ReturnCredit.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ReturnCreditRequest WithUpdateTimeGreaterThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Gte(global::Generated.Models.ReturnCredit.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ReturnCreditRequest WithUpdateTimeLessThan(object val)
                {
                    _query.AndFilter(Expr.Lt(global::Generated.Models.ReturnCredit.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ReturnCreditRequest WithUpdateTimeLessThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Lte(global::Generated.Models.ReturnCredit.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ReturnCreditRequest WithUpdateTimeBetween(object lower, object upper)
                {
                    _query.AndFilter(Expr.Between(global::Generated.Models.ReturnCredit.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, TeaqlQueryValue(lower), TeaqlQueryValue(upper)));
                    return this;
                }

                public ReturnCreditRequest WithUpdateTimeIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.ReturnCredit.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY));
                    return this;
                }

                public ReturnCreditRequest WithUpdateTimeIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.ReturnCredit.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY));
                    return this;
                }

                public ReturnCreditRequest WithVersionIs(object val)
                {
                    _query.AndFilter(Expr.Eq(global::Generated.Models.ReturnCredit.__TeaqlFields.VERSION_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ReturnCreditRequest WithVersionIsNot(object val)
                {
                    _query.AndFilter(Expr.Ne(global::Generated.Models.ReturnCredit.__TeaqlFields.VERSION_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ReturnCreditRequest WithVersionIn(params object[] vals)
                {
                    _query.AndFilter(Expr.In(global::Generated.Models.ReturnCredit.__TeaqlFields.VERSION_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public ReturnCreditRequest WithVersionNotIn(params object[] vals)
                {
                    _query.AndFilter(Expr.NotIn(global::Generated.Models.ReturnCredit.__TeaqlFields.VERSION_PROPERTY_QUERY, vals.Select(TeaqlQueryValue).ToArray()));
                    return this;
                }

                public ReturnCreditRequest WithVersionGreaterThan(object val)
                {
                    _query.AndFilter(Expr.Gt(global::Generated.Models.ReturnCredit.__TeaqlFields.VERSION_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ReturnCreditRequest WithVersionGreaterThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Gte(global::Generated.Models.ReturnCredit.__TeaqlFields.VERSION_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ReturnCreditRequest WithVersionLessThan(object val)
                {
                    _query.AndFilter(Expr.Lt(global::Generated.Models.ReturnCredit.__TeaqlFields.VERSION_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ReturnCreditRequest WithVersionLessThanOrEqualTo(object val)
                {
                    _query.AndFilter(Expr.Lte(global::Generated.Models.ReturnCredit.__TeaqlFields.VERSION_PROPERTY_QUERY, TeaqlQueryValue(val)));
                    return this;
                }

                public ReturnCreditRequest WithVersionBetween(object lower, object upper)
                {
                    _query.AndFilter(Expr.Between(global::Generated.Models.ReturnCredit.__TeaqlFields.VERSION_PROPERTY_QUERY, TeaqlQueryValue(lower), TeaqlQueryValue(upper)));
                    return this;
                }

                public ReturnCreditRequest WithVersionIsKnown()
                {
                    _query.AndFilter(Expr.IsNotNull(global::Generated.Models.ReturnCredit.__TeaqlFields.VERSION_PROPERTY_QUERY));
                    return this;
                }

                public ReturnCreditRequest WithVersionIsUnknown()
                {
                    _query.AndFilter(Expr.IsNull(global::Generated.Models.ReturnCredit.__TeaqlFields.VERSION_PROPERTY_QUERY));
                    return this;
                }

                public ReturnCreditRequest OrderByIdAscending()
                {
                    _query.OrderBy(global::Generated.Models.ReturnCredit.__TeaqlFields.ID_PROPERTY_QUERY, "asc");
                    return this;
                }

                public ReturnCreditRequest OrderByIdDescending()
                {
                    _query.OrderBy(global::Generated.Models.ReturnCredit.__TeaqlFields.ID_PROPERTY_QUERY, "desc");
                    return this;
                }



                public ReturnCreditRequest OrderByCreditNumberAscending()
                {
                    _query.OrderBy(global::Generated.Models.ReturnCredit.__TeaqlFields.CREDIT_NUMBER_PROPERTY_QUERY, "asc");
                    return this;
                }

                public ReturnCreditRequest OrderByCreditNumberDescending()
                {
                    _query.OrderBy(global::Generated.Models.ReturnCredit.__TeaqlFields.CREDIT_NUMBER_PROPERTY_QUERY, "desc");
                    return this;
                }

                public ReturnCreditRequest OrderByCreditDateAscending()
                {
                    _query.OrderBy(global::Generated.Models.ReturnCredit.__TeaqlFields.CREDIT_DATE_PROPERTY_QUERY, "asc");
                    return this;
                }

                public ReturnCreditRequest OrderByCreditDateDescending()
                {
                    _query.OrderBy(global::Generated.Models.ReturnCredit.__TeaqlFields.CREDIT_DATE_PROPERTY_QUERY, "desc");
                    return this;
                }

                public ReturnCreditRequest OrderByReturnedUnitsAscending()
                {
                    _query.OrderBy(global::Generated.Models.ReturnCredit.__TeaqlFields.RETURNED_UNITS_PROPERTY_QUERY, "asc");
                    return this;
                }

                public ReturnCreditRequest OrderByReturnedUnitsDescending()
                {
                    _query.OrderBy(global::Generated.Models.ReturnCredit.__TeaqlFields.RETURNED_UNITS_PROPERTY_QUERY, "desc");
                    return this;
                }

                public ReturnCreditRequest OrderByRefundMinorAscending()
                {
                    _query.OrderBy(global::Generated.Models.ReturnCredit.__TeaqlFields.REFUND_MINOR_PROPERTY_QUERY, "asc");
                    return this;
                }

                public ReturnCreditRequest OrderByRefundMinorDescending()
                {
                    _query.OrderBy(global::Generated.Models.ReturnCredit.__TeaqlFields.REFUND_MINOR_PROPERTY_QUERY, "desc");
                    return this;
                }

                public ReturnCreditRequest OrderByRecoveredCostMinorAscending()
                {
                    _query.OrderBy(global::Generated.Models.ReturnCredit.__TeaqlFields.RECOVERED_COST_MINOR_PROPERTY_QUERY, "asc");
                    return this;
                }

                public ReturnCreditRequest OrderByRecoveredCostMinorDescending()
                {
                    _query.OrderBy(global::Generated.Models.ReturnCredit.__TeaqlFields.RECOVERED_COST_MINOR_PROPERTY_QUERY, "desc");
                    return this;
                }

                public ReturnCreditRequest OrderByCreateTimeAscending()
                {
                    _query.OrderBy(global::Generated.Models.ReturnCredit.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, "asc");
                    return this;
                }

                public ReturnCreditRequest OrderByCreateTimeDescending()
                {
                    _query.OrderBy(global::Generated.Models.ReturnCredit.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, "desc");
                    return this;
                }

                public ReturnCreditRequest OrderByUpdateTimeAscending()
                {
                    _query.OrderBy(global::Generated.Models.ReturnCredit.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, "asc");
                    return this;
                }

                public ReturnCreditRequest OrderByUpdateTimeDescending()
                {
                    _query.OrderBy(global::Generated.Models.ReturnCredit.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, "desc");
                    return this;
                }

                public ReturnCreditRequest OrderByVersionAscending()
                {
                    _query.OrderBy(global::Generated.Models.ReturnCredit.__TeaqlFields.VERSION_PROPERTY_QUERY, "asc");
                    return this;
                }

                public ReturnCreditRequest OrderByVersionDescending()
                {
                    _query.OrderBy(global::Generated.Models.ReturnCredit.__TeaqlFields.VERSION_PROPERTY_QUERY, "desc");
                    return this;
                }


        public ReturnCreditRequest Count()
        {
            return CountAs("count");
        }

        public ReturnCreditRequest CountAs(string retName)
        {
            _countRequested = true;
            _query.Aggregate("Count", "id", retName);
            _query.PageCountOperation = new QueryOperation("count", "CountAs", retName);
            return this;
        }

                public ReturnCreditRequest MinReturnedUnits()
                {
                    return MinReturnedUnitsAs("minOfReturnedUnits");
                }

                public ReturnCreditRequest MinReturnedUnitsAs(string retName)
                {
                    _query.Aggregate("min", global::Generated.Models.ReturnCredit.__TeaqlFields.RETURNED_UNITS_PROPERTY_QUERY, retName);
                    return this;
                }
                public ReturnCreditRequest MaxReturnedUnits()
                {
                    return MaxReturnedUnitsAs("maxOfReturnedUnits");
                }

                public ReturnCreditRequest MaxReturnedUnitsAs(string retName)
                {
                    _query.Aggregate("max", global::Generated.Models.ReturnCredit.__TeaqlFields.RETURNED_UNITS_PROPERTY_QUERY, retName);
                    return this;
                }
                public ReturnCreditRequest SumReturnedUnits()
                {
                    return SumReturnedUnitsAs("sumOfReturnedUnits");
                }

                public ReturnCreditRequest SumReturnedUnitsAs(string retName)
                {
                    _query.Aggregate("sum", global::Generated.Models.ReturnCredit.__TeaqlFields.RETURNED_UNITS_PROPERTY_QUERY, retName);
                    return this;
                }
                public ReturnCreditRequest AvgReturnedUnits()
                {
                    return AvgReturnedUnitsAs("avgOfReturnedUnits");
                }

                public ReturnCreditRequest AvgReturnedUnitsAs(string retName)
                {
                    _query.Aggregate("avg", global::Generated.Models.ReturnCredit.__TeaqlFields.RETURNED_UNITS_PROPERTY_QUERY, retName);
                    return this;
                }
                public ReturnCreditRequest StandardDeviationReturnedUnits()
                {
                    return StandardDeviationReturnedUnitsAs("standardDeviationOfReturnedUnits");
                }

                public ReturnCreditRequest StandardDeviationReturnedUnitsAs(string retName)
                {
                    _query.Aggregate("stddev", global::Generated.Models.ReturnCredit.__TeaqlFields.RETURNED_UNITS_PROPERTY_QUERY, retName);
                    return this;
                }
                public ReturnCreditRequest SquareRootOfPopulationStandardDeviationReturnedUnits()
                {
                    return SquareRootOfPopulationStandardDeviationReturnedUnitsAs("squareRootOfPopulationStandardDeviationOfReturnedUnits");
                }

                public ReturnCreditRequest SquareRootOfPopulationStandardDeviationReturnedUnitsAs(string retName)
                {
                    _query.Aggregate("stddev_pop", global::Generated.Models.ReturnCredit.__TeaqlFields.RETURNED_UNITS_PROPERTY_QUERY, retName);
                    return this;
                }
                public ReturnCreditRequest SampleVarianceReturnedUnits()
                {
                    return SampleVarianceReturnedUnitsAs("sampleVarianceOfReturnedUnits");
                }

                public ReturnCreditRequest SampleVarianceReturnedUnitsAs(string retName)
                {
                    _query.Aggregate("var_samp", global::Generated.Models.ReturnCredit.__TeaqlFields.RETURNED_UNITS_PROPERTY_QUERY, retName);
                    return this;
                }
                public ReturnCreditRequest SamplePopulationVarianceReturnedUnits()
                {
                    return SamplePopulationVarianceReturnedUnitsAs("samplePopulationVarianceOfReturnedUnits");
                }

                public ReturnCreditRequest SamplePopulationVarianceReturnedUnitsAs(string retName)
                {
                    _query.Aggregate("var_pop", global::Generated.Models.ReturnCredit.__TeaqlFields.RETURNED_UNITS_PROPERTY_QUERY, retName);
                    return this;
                }
                public ReturnCreditRequest MinRefundMinor()
                {
                    return MinRefundMinorAs("minOfRefundMinor");
                }

                public ReturnCreditRequest MinRefundMinorAs(string retName)
                {
                    _query.Aggregate("min", global::Generated.Models.ReturnCredit.__TeaqlFields.REFUND_MINOR_PROPERTY_QUERY, retName);
                    return this;
                }
                public ReturnCreditRequest MaxRefundMinor()
                {
                    return MaxRefundMinorAs("maxOfRefundMinor");
                }

                public ReturnCreditRequest MaxRefundMinorAs(string retName)
                {
                    _query.Aggregate("max", global::Generated.Models.ReturnCredit.__TeaqlFields.REFUND_MINOR_PROPERTY_QUERY, retName);
                    return this;
                }
                public ReturnCreditRequest SumRefundMinor()
                {
                    return SumRefundMinorAs("sumOfRefundMinor");
                }

                public ReturnCreditRequest SumRefundMinorAs(string retName)
                {
                    _query.Aggregate("sum", global::Generated.Models.ReturnCredit.__TeaqlFields.REFUND_MINOR_PROPERTY_QUERY, retName);
                    return this;
                }
                public ReturnCreditRequest AvgRefundMinor()
                {
                    return AvgRefundMinorAs("avgOfRefundMinor");
                }

                public ReturnCreditRequest AvgRefundMinorAs(string retName)
                {
                    _query.Aggregate("avg", global::Generated.Models.ReturnCredit.__TeaqlFields.REFUND_MINOR_PROPERTY_QUERY, retName);
                    return this;
                }
                public ReturnCreditRequest StandardDeviationRefundMinor()
                {
                    return StandardDeviationRefundMinorAs("standardDeviationOfRefundMinor");
                }

                public ReturnCreditRequest StandardDeviationRefundMinorAs(string retName)
                {
                    _query.Aggregate("stddev", global::Generated.Models.ReturnCredit.__TeaqlFields.REFUND_MINOR_PROPERTY_QUERY, retName);
                    return this;
                }
                public ReturnCreditRequest SquareRootOfPopulationStandardDeviationRefundMinor()
                {
                    return SquareRootOfPopulationStandardDeviationRefundMinorAs("squareRootOfPopulationStandardDeviationOfRefundMinor");
                }

                public ReturnCreditRequest SquareRootOfPopulationStandardDeviationRefundMinorAs(string retName)
                {
                    _query.Aggregate("stddev_pop", global::Generated.Models.ReturnCredit.__TeaqlFields.REFUND_MINOR_PROPERTY_QUERY, retName);
                    return this;
                }
                public ReturnCreditRequest SampleVarianceRefundMinor()
                {
                    return SampleVarianceRefundMinorAs("sampleVarianceOfRefundMinor");
                }

                public ReturnCreditRequest SampleVarianceRefundMinorAs(string retName)
                {
                    _query.Aggregate("var_samp", global::Generated.Models.ReturnCredit.__TeaqlFields.REFUND_MINOR_PROPERTY_QUERY, retName);
                    return this;
                }
                public ReturnCreditRequest SamplePopulationVarianceRefundMinor()
                {
                    return SamplePopulationVarianceRefundMinorAs("samplePopulationVarianceOfRefundMinor");
                }

                public ReturnCreditRequest SamplePopulationVarianceRefundMinorAs(string retName)
                {
                    _query.Aggregate("var_pop", global::Generated.Models.ReturnCredit.__TeaqlFields.REFUND_MINOR_PROPERTY_QUERY, retName);
                    return this;
                }
                public ReturnCreditRequest MinRecoveredCostMinor()
                {
                    return MinRecoveredCostMinorAs("minOfRecoveredCostMinor");
                }

                public ReturnCreditRequest MinRecoveredCostMinorAs(string retName)
                {
                    _query.Aggregate("min", global::Generated.Models.ReturnCredit.__TeaqlFields.RECOVERED_COST_MINOR_PROPERTY_QUERY, retName);
                    return this;
                }
                public ReturnCreditRequest MaxRecoveredCostMinor()
                {
                    return MaxRecoveredCostMinorAs("maxOfRecoveredCostMinor");
                }

                public ReturnCreditRequest MaxRecoveredCostMinorAs(string retName)
                {
                    _query.Aggregate("max", global::Generated.Models.ReturnCredit.__TeaqlFields.RECOVERED_COST_MINOR_PROPERTY_QUERY, retName);
                    return this;
                }
                public ReturnCreditRequest SumRecoveredCostMinor()
                {
                    return SumRecoveredCostMinorAs("sumOfRecoveredCostMinor");
                }

                public ReturnCreditRequest SumRecoveredCostMinorAs(string retName)
                {
                    _query.Aggregate("sum", global::Generated.Models.ReturnCredit.__TeaqlFields.RECOVERED_COST_MINOR_PROPERTY_QUERY, retName);
                    return this;
                }
                public ReturnCreditRequest AvgRecoveredCostMinor()
                {
                    return AvgRecoveredCostMinorAs("avgOfRecoveredCostMinor");
                }

                public ReturnCreditRequest AvgRecoveredCostMinorAs(string retName)
                {
                    _query.Aggregate("avg", global::Generated.Models.ReturnCredit.__TeaqlFields.RECOVERED_COST_MINOR_PROPERTY_QUERY, retName);
                    return this;
                }
                public ReturnCreditRequest StandardDeviationRecoveredCostMinor()
                {
                    return StandardDeviationRecoveredCostMinorAs("standardDeviationOfRecoveredCostMinor");
                }

                public ReturnCreditRequest StandardDeviationRecoveredCostMinorAs(string retName)
                {
                    _query.Aggregate("stddev", global::Generated.Models.ReturnCredit.__TeaqlFields.RECOVERED_COST_MINOR_PROPERTY_QUERY, retName);
                    return this;
                }
                public ReturnCreditRequest SquareRootOfPopulationStandardDeviationRecoveredCostMinor()
                {
                    return SquareRootOfPopulationStandardDeviationRecoveredCostMinorAs("squareRootOfPopulationStandardDeviationOfRecoveredCostMinor");
                }

                public ReturnCreditRequest SquareRootOfPopulationStandardDeviationRecoveredCostMinorAs(string retName)
                {
                    _query.Aggregate("stddev_pop", global::Generated.Models.ReturnCredit.__TeaqlFields.RECOVERED_COST_MINOR_PROPERTY_QUERY, retName);
                    return this;
                }
                public ReturnCreditRequest SampleVarianceRecoveredCostMinor()
                {
                    return SampleVarianceRecoveredCostMinorAs("sampleVarianceOfRecoveredCostMinor");
                }

                public ReturnCreditRequest SampleVarianceRecoveredCostMinorAs(string retName)
                {
                    _query.Aggregate("var_samp", global::Generated.Models.ReturnCredit.__TeaqlFields.RECOVERED_COST_MINOR_PROPERTY_QUERY, retName);
                    return this;
                }
                public ReturnCreditRequest SamplePopulationVarianceRecoveredCostMinor()
                {
                    return SamplePopulationVarianceRecoveredCostMinorAs("samplePopulationVarianceOfRecoveredCostMinor");
                }

                public ReturnCreditRequest SamplePopulationVarianceRecoveredCostMinorAs(string retName)
                {
                    _query.Aggregate("var_pop", global::Generated.Models.ReturnCredit.__TeaqlFields.RECOVERED_COST_MINOR_PROPERTY_QUERY, retName);
                    return this;
                }
                public ReturnCreditRequest GroupById()
                {
                    _query.GroupBy(global::Generated.Models.ReturnCredit.__TeaqlFields.ID_PROPERTY_QUERY);
                    return this;
                }

                public ReturnCreditRequest GroupByIdAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.ReturnCredit.__TeaqlFields.ID_PROPERTY_QUERY, retName);
                    return this;
                }
                public ReturnCreditRequest GroupBySalesLine()
                {
                    _query.GroupBy(global::Generated.Models.ReturnCredit.__TeaqlFields.SALES_LINE_PROPERTY_QUERY);
                    return this;
                }

                public ReturnCreditRequest GroupBySalesLineAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.ReturnCredit.__TeaqlFields.SALES_LINE_PROPERTY_QUERY, retName);
                    return this;
                }
                public ReturnCreditRequest GroupByRefundStatus()
                {
                    _query.GroupBy(global::Generated.Models.ReturnCredit.__TeaqlFields.REFUND_STATUS_PROPERTY_QUERY);
                    return this;
                }

                public ReturnCreditRequest GroupByRefundStatusAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.ReturnCredit.__TeaqlFields.REFUND_STATUS_PROPERTY_QUERY, retName);
                    return this;
                }
                public ReturnCreditRequest GroupByCreditNumber()
                {
                    _query.GroupBy(global::Generated.Models.ReturnCredit.__TeaqlFields.CREDIT_NUMBER_PROPERTY_QUERY);
                    return this;
                }

                public ReturnCreditRequest GroupByCreditNumberAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.ReturnCredit.__TeaqlFields.CREDIT_NUMBER_PROPERTY_QUERY, retName);
                    return this;
                }
                public ReturnCreditRequest GroupByCreditDate()
                {
                    _query.GroupBy(global::Generated.Models.ReturnCredit.__TeaqlFields.CREDIT_DATE_PROPERTY_QUERY);
                    return this;
                }

                public ReturnCreditRequest GroupByCreditDateAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.ReturnCredit.__TeaqlFields.CREDIT_DATE_PROPERTY_QUERY, retName);
                    return this;
                }
                public ReturnCreditRequest GroupByReturnedUnits()
                {
                    _query.GroupBy(global::Generated.Models.ReturnCredit.__TeaqlFields.RETURNED_UNITS_PROPERTY_QUERY);
                    return this;
                }

                public ReturnCreditRequest GroupByReturnedUnitsAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.ReturnCredit.__TeaqlFields.RETURNED_UNITS_PROPERTY_QUERY, retName);
                    return this;
                }
                public ReturnCreditRequest GroupByRefundMinor()
                {
                    _query.GroupBy(global::Generated.Models.ReturnCredit.__TeaqlFields.REFUND_MINOR_PROPERTY_QUERY);
                    return this;
                }

                public ReturnCreditRequest GroupByRefundMinorAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.ReturnCredit.__TeaqlFields.REFUND_MINOR_PROPERTY_QUERY, retName);
                    return this;
                }
                public ReturnCreditRequest GroupByRecoveredCostMinor()
                {
                    _query.GroupBy(global::Generated.Models.ReturnCredit.__TeaqlFields.RECOVERED_COST_MINOR_PROPERTY_QUERY);
                    return this;
                }

                public ReturnCreditRequest GroupByRecoveredCostMinorAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.ReturnCredit.__TeaqlFields.RECOVERED_COST_MINOR_PROPERTY_QUERY, retName);
                    return this;
                }
                public ReturnCreditRequest GroupByCreateTime()
                {
                    _query.GroupBy(global::Generated.Models.ReturnCredit.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY);
                    return this;
                }

                public ReturnCreditRequest GroupByCreateTimeAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.ReturnCredit.__TeaqlFields.CREATE_TIME_PROPERTY_QUERY, retName);
                    return this;
                }
                public ReturnCreditRequest GroupByUpdateTime()
                {
                    _query.GroupBy(global::Generated.Models.ReturnCredit.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY);
                    return this;
                }

                public ReturnCreditRequest GroupByUpdateTimeAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.ReturnCredit.__TeaqlFields.UPDATE_TIME_PROPERTY_QUERY, retName);
                    return this;
                }
                public ReturnCreditRequest GroupByVersion()
                {
                    _query.GroupBy(global::Generated.Models.ReturnCredit.__TeaqlFields.VERSION_PROPERTY_QUERY);
                    return this;
                }

                public ReturnCreditRequest GroupByVersionAs(string retName)
                {
                    _query.GroupBy(global::Generated.Models.ReturnCredit.__TeaqlFields.VERSION_PROPERTY_QUERY, retName);
                    return this;
                }
                public ReturnCreditRequest FacetBySalesLineAs(
                    string name, SalesLineRequest request,
                    bool includeAllFacets = true)
                {
                    _query.Facets.Add(new FacetRequest(
                        name, global::Generated.Models.ReturnCredit.__TeaqlFields.SALES_LINE_PROPERTY_MEMBER, request.GetQuery(), includeAllFacets) {
                        Operation = new QueryOperation("facet", "FacetBySalesLineAs", name, global::Generated.Models.ReturnCredit.__TeaqlFields.SALES_LINE_PROPERTY_QUERY)
                    });
                    return this;
                }

                public ReturnCreditRequest FacetByRefundStatusAs(
                    string name, RefundStatusRequest request,
                    bool includeAllFacets = true)
                {
                    _query.Facets.Add(new FacetRequest(
                        name, global::Generated.Models.ReturnCredit.__TeaqlFields.REFUND_STATUS_PROPERTY_MEMBER, request.GetQuery(), includeAllFacets) {
                        Operation = new QueryOperation("facet", "FacetByRefundStatusAs", name, global::Generated.Models.ReturnCredit.__TeaqlFields.REFUND_STATUS_PROPERTY_QUERY)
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

        private async Task<Generated.Models.ReturnCredit?> ExecuteForOneInternalAsync(UserContext context)
        {
            var entities = await ExecuteTypedListInternalAsync(context, true);
            return entities.Count == 0 ? null : entities[0];
        }

        private Task<SmartList<Generated.Models.ReturnCredit>> ExecuteForListWithMetadataInternalAsync(UserContext context)
            => ExecuteTypedListInternalAsync(context, false);

        private async Task<SmartList<Generated.Models.ReturnCredit>> ExecuteTypedListInternalAsync(UserContext context, bool limitOne)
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
            var entities = new SmartList<Generated.Models.ReturnCredit>() {
                TotalCount = result.TotalCount, Aggregations = result.Aggregations,
                Summary = result.Summary, Facets = result.Facets
            };
            foreach (var row in result)
                entities.Add(Generated.Models.ReturnCredit.FromRecord(row, new EntityRoot()));
            global::TeaQL.Runtime.EntityQueryProperties.CaptureList(entities, request.Query);
            return entities;
        }

        private IAsyncEnumerable<Generated.Models.ReturnCredit> ExecuteForStreamInternalAsync(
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
                    Generated.Models.ReturnCredit.FromRecord(row, new EntityRoot()), request.Query),
                chunkSize, cancellationToken);
        }

        private void EnsureIntent()
        {
            _ = new QueryIntent(_comment, _purpose);
        }

    }

    public sealed class ExecutableReturnCreditRequest
    {
        private readonly Func<UserContext, Task<QueryResult>> _executeForRows;
        private readonly Func<UserContext, Task<Generated.Models.ReturnCredit?>> _executeForOne;
        private readonly Func<UserContext, Task<SmartList<Generated.Models.ReturnCredit>>> _executeForList;
        private readonly Func<UserContext, int, CancellationToken, IAsyncEnumerable<Generated.Models.ReturnCredit>> _executeForStream;
        private readonly Action<string> _comment;
        private readonly Action _ensureIntent;

        internal ExecutableReturnCreditRequest(
            Func<UserContext, Task<QueryResult>> executeForRows,
            Func<UserContext, Task<Generated.Models.ReturnCredit?>> executeForOne,
            Func<UserContext, Task<SmartList<Generated.Models.ReturnCredit>>> executeForList,
            Func<UserContext, int, CancellationToken, IAsyncEnumerable<Generated.Models.ReturnCredit>> executeForStream,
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

        public ExecutableReturnCreditRequest Comment(string c)
        {
            _comment(c);
            return this;
        }

        public async Task<Generated.Models.ReturnCredit> NewEntityAsync(UserContext context)
        {
            _ensureIntent();
            ArgumentNullException.ThrowIfNull(context);
            var identity = checked((long)await context.NextIdAsync("ReturnCredit").ConfigureAwait(false));
            return context.InitializeEntity("ReturnCredit", Generated.Models.ReturnCredit.TeaqlNewWithReservedId(identity),
                entity => entity.TeaqlValidateReservedIdentity(identity));
        }
        public Task<QueryResult> ExecuteForRowsAsync(UserContext context)
            => _executeForRows(context);

        public Task<SmartList<Generated.Models.ReturnCredit>> ExecuteForListAsync(UserContext context)
            => _executeForList(context);

        public IAsyncEnumerable<Generated.Models.ReturnCredit> ExecuteForStreamAsync(
            UserContext context,
            int chunkSize = 1000,
            CancellationToken cancellationToken = default)
            => _executeForStream(context, chunkSize, cancellationToken);

        public Task<Generated.Models.ReturnCredit?> ExecuteForOneAsync(
            UserContext context)
            => _executeForOne(context);
    }

}