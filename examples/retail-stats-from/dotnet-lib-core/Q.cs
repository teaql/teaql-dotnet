using Generated.Models;
using TeaQL.Core;
using Generated.Requests;

namespace Generated.Requests
{
    // Older runtimes can still compile and run ordinary requests. Instance methods
    // take precedence over these fallbacks when the runtime provides the feature.
    internal static class StatisticsCompatibility
    {
        internal static void StatsFrom(this SelectQuery parent, string relation, string alias, SelectQuery child, bool singleResult, QueryOperation operation)
            => throw new System.NotSupportedException("Use a TeaQL runtime with SelectQuery.StatsFrom");
        internal static void GroupBy(this SelectQuery query, string field, string alias)
            => throw new System.NotSupportedException("Use a TeaQL runtime with named group keys");
    }
}

namespace Generated
{
    public static class Q
    {
                public static RetailGroupRequest RetailGroups()
                {
                    return new RetailGroupRequest().SelectSelfFields();
                }

                public static RetailGroupRequest RetailGroupsWithMinimalFields()
                {
                    return new RetailGroupRequest();
                }
                public static SalesRegionRequest SalesRegions()
                {
                    return new SalesRegionRequest().SelectSelfFields();
                }

                public static SalesRegionRequest SalesRegionsWithMinimalFields()
                {
                    return new SalesRegionRequest();
                }
                public static RetailStoreRequest RetailStores()
                {
                    return new RetailStoreRequest().SelectSelfFields();
                }

                public static RetailStoreRequest RetailStoresWithMinimalFields()
                {
                    return new RetailStoreRequest();
                }
                public static MemberAccountRequest MemberAccounts()
                {
                    return new MemberAccountRequest().SelectSelfFields();
                }

                public static MemberAccountRequest MemberAccountsWithMinimalFields()
                {
                    return new MemberAccountRequest();
                }
                public static ProductCategoryRequest ProductCategories()
                {
                    return new ProductCategoryRequest().SelectSelfFields();
                }

                public static ProductCategoryRequest ProductCategoriesWithMinimalFields()
                {
                    return new ProductCategoryRequest();
                }
                public static StockItemRequest StockItems()
                {
                    return new StockItemRequest().SelectSelfFields();
                }

                public static StockItemRequest StockItemsWithMinimalFields()
                {
                    return new StockItemRequest();
                }
                public static SalesChannelRequest SalesChannels()
                {
                    return new SalesChannelRequest().SelectSelfFields();
                }

                public static SalesChannelRequest SalesChannelsWithMinimalFields()
                {
                    return new SalesChannelRequest();
                }
                public static OrderStatusRequest OrderStatuses()
                {
                    return new OrderStatusRequest().SelectSelfFields();
                }

                public static OrderStatusRequest OrderStatusesWithMinimalFields()
                {
                    return new OrderStatusRequest();
                }
                public static SalesOrderRequest SalesOrders()
                {
                    return new SalesOrderRequest().SelectSelfFields();
                }

                public static SalesOrderRequest SalesOrdersWithMinimalFields()
                {
                    return new SalesOrderRequest();
                }
                public static SalesLineRequest SalesLines()
                {
                    return new SalesLineRequest().SelectSelfFields();
                }

                public static SalesLineRequest SalesLinesWithMinimalFields()
                {
                    return new SalesLineRequest();
                }
                public static RefundStatusRequest RefundStatuses()
                {
                    return new RefundStatusRequest().SelectSelfFields();
                }

                public static RefundStatusRequest RefundStatusesWithMinimalFields()
                {
                    return new RefundStatusRequest();
                }
                public static ReturnCreditRequest ReturnCredits()
                {
                    return new ReturnCreditRequest().SelectSelfFields();
                }

                public static ReturnCreditRequest ReturnCreditsWithMinimalFields()
                {
                    return new ReturnCreditRequest();
                }
    }
}