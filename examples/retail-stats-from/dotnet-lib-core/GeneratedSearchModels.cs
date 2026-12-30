using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using TeaQL.Core;

namespace Generated;

// Generated naming/type metadata. Execution and authorization remain in the runtime.
internal static class GeneratedSearchModels
{
    internal static readonly IReadOnlyDictionary<string, GeneratedSearchModel> Models =
        new ReadOnlyDictionary<string, GeneratedSearchModel>(new Dictionary<string, GeneratedSearchModel>(StringComparer.Ordinal)
        {
            ["RetailGroup"] = new GeneratedSearchModel(
                new SearchModel(
                    new ReadOnlyDictionary<string, string>(new Dictionary<string, string>(StringComparer.Ordinal)
                    {
                       ["id"] = "integer",
                       ["name"] = "string",
                       ["create_time"] = "timestamp",
                       ["createTime"] = "timestamp",
                       ["update_time"] = "timestamp",
                       ["updateTime"] = "timestamp",
                       ["version"] = "integer",
                    }),
                    new ReadOnlyDictionary<string, string>(new Dictionary<string, string>(StringComparer.Ordinal)
                    {
                        ["salesRegionList"] = "SalesRegion",
                        ["memberAccountList"] = "MemberAccount",
                        ["productCategoryList"] = "ProductCategory",
                        ["salesChannelList"] = "SalesChannel",
                        ["orderStatusList"] = "OrderStatus",
                        ["refundStatusList"] = "RefundStatus",
                    })),
                new ReadOnlyDictionary<string, string>(new Dictionary<string, string>(StringComparer.Ordinal)
                {
                   ["id"] = "id",
                   ["name"] = "name",
                   ["create_time"] = "create_time",
                   ["createTime"] = "create_time",
                   ["update_time"] = "update_time",
                   ["updateTime"] = "update_time",
                   ["version"] = "version",
                })),
            ["SalesRegion"] = new GeneratedSearchModel(
                new SearchModel(
                    new ReadOnlyDictionary<string, string>(new Dictionary<string, string>(StringComparer.Ordinal)
                    {
                       ["id"] = "integer",
                       ["retail_group"] = "integer",
                       ["retailGroup"] = "integer",
                       ["region_code"] = "string",
                       ["regionCode"] = "string",
                       ["name"] = "string",
                       ["create_time"] = "timestamp",
                       ["createTime"] = "timestamp",
                       ["update_time"] = "timestamp",
                       ["updateTime"] = "timestamp",
                       ["version"] = "integer",
                    }),
                    new ReadOnlyDictionary<string, string>(new Dictionary<string, string>(StringComparer.Ordinal)
                    {
                       ["retail_group"] = "RetailGroup",
                       ["retailGroup"] = "RetailGroup",
                        ["retailStoreList"] = "RetailStore",
                    })),
                new ReadOnlyDictionary<string, string>(new Dictionary<string, string>(StringComparer.Ordinal)
                {
                   ["id"] = "id",
                   ["retail_group"] = "retail_group",
                   ["retailGroup"] = "retail_group",
                   ["region_code"] = "region_code",
                   ["regionCode"] = "region_code",
                   ["name"] = "name",
                   ["create_time"] = "create_time",
                   ["createTime"] = "create_time",
                   ["update_time"] = "update_time",
                   ["updateTime"] = "update_time",
                   ["version"] = "version",
                })),
            ["RetailStore"] = new GeneratedSearchModel(
                new SearchModel(
                    new ReadOnlyDictionary<string, string>(new Dictionary<string, string>(StringComparer.Ordinal)
                    {
                       ["id"] = "integer",
                       ["sales_region"] = "integer",
                       ["salesRegion"] = "integer",
                       ["store_code"] = "string",
                       ["storeCode"] = "string",
                       ["name"] = "string",
                       ["floor_sqm"] = "integer",
                       ["floorSqm"] = "integer",
                       ["create_time"] = "timestamp",
                       ["createTime"] = "timestamp",
                       ["update_time"] = "timestamp",
                       ["updateTime"] = "timestamp",
                       ["version"] = "integer",
                    }),
                    new ReadOnlyDictionary<string, string>(new Dictionary<string, string>(StringComparer.Ordinal)
                    {
                       ["sales_region"] = "SalesRegion",
                       ["salesRegion"] = "SalesRegion",
                        ["salesOrderList"] = "SalesOrder",
                    })),
                new ReadOnlyDictionary<string, string>(new Dictionary<string, string>(StringComparer.Ordinal)
                {
                   ["id"] = "id",
                   ["sales_region"] = "sales_region",
                   ["salesRegion"] = "sales_region",
                   ["store_code"] = "store_code",
                   ["storeCode"] = "store_code",
                   ["name"] = "name",
                   ["floor_sqm"] = "floor_sqm",
                   ["floorSqm"] = "floor_sqm",
                   ["create_time"] = "create_time",
                   ["createTime"] = "create_time",
                   ["update_time"] = "update_time",
                   ["updateTime"] = "update_time",
                   ["version"] = "version",
                })),
            ["MemberAccount"] = new GeneratedSearchModel(
                new SearchModel(
                    new ReadOnlyDictionary<string, string>(new Dictionary<string, string>(StringComparer.Ordinal)
                    {
                       ["id"] = "integer",
                       ["retail_group"] = "integer",
                       ["retailGroup"] = "integer",
                       ["member_code"] = "string",
                       ["memberCode"] = "string",
                       ["create_time"] = "timestamp",
                       ["createTime"] = "timestamp",
                       ["update_time"] = "timestamp",
                       ["updateTime"] = "timestamp",
                       ["version"] = "integer",
                    }),
                    new ReadOnlyDictionary<string, string>(new Dictionary<string, string>(StringComparer.Ordinal)
                    {
                       ["retail_group"] = "RetailGroup",
                       ["retailGroup"] = "RetailGroup",
                        ["salesOrderList"] = "SalesOrder",
                    })),
                new ReadOnlyDictionary<string, string>(new Dictionary<string, string>(StringComparer.Ordinal)
                {
                   ["id"] = "id",
                   ["retail_group"] = "retail_group",
                   ["retailGroup"] = "retail_group",
                   ["member_code"] = "member_code",
                   ["memberCode"] = "member_code",
                   ["create_time"] = "create_time",
                   ["createTime"] = "create_time",
                   ["update_time"] = "update_time",
                   ["updateTime"] = "update_time",
                   ["version"] = "version",
                })),
            ["ProductCategory"] = new GeneratedSearchModel(
                new SearchModel(
                    new ReadOnlyDictionary<string, string>(new Dictionary<string, string>(StringComparer.Ordinal)
                    {
                       ["id"] = "integer",
                       ["retail_group"] = "integer",
                       ["retailGroup"] = "integer",
                       ["name"] = "string",
                       ["category_code"] = "string",
                       ["categoryCode"] = "string",
                       ["create_time"] = "timestamp",
                       ["createTime"] = "timestamp",
                       ["update_time"] = "timestamp",
                       ["updateTime"] = "timestamp",
                       ["version"] = "integer",
                    }),
                    new ReadOnlyDictionary<string, string>(new Dictionary<string, string>(StringComparer.Ordinal)
                    {
                       ["retail_group"] = "RetailGroup",
                       ["retailGroup"] = "RetailGroup",
                        ["stockItemList"] = "StockItem",
                    })),
                new ReadOnlyDictionary<string, string>(new Dictionary<string, string>(StringComparer.Ordinal)
                {
                   ["id"] = "id",
                   ["retail_group"] = "retail_group",
                   ["retailGroup"] = "retail_group",
                   ["name"] = "name",
                   ["category_code"] = "category_code",
                   ["categoryCode"] = "category_code",
                   ["create_time"] = "create_time",
                   ["createTime"] = "create_time",
                   ["update_time"] = "update_time",
                   ["updateTime"] = "update_time",
                   ["version"] = "version",
                })),
            ["StockItem"] = new GeneratedSearchModel(
                new SearchModel(
                    new ReadOnlyDictionary<string, string>(new Dictionary<string, string>(StringComparer.Ordinal)
                    {
                       ["id"] = "integer",
                       ["product_category"] = "integer",
                       ["productCategory"] = "integer",
                       ["sku_code"] = "string",
                       ["skuCode"] = "string",
                       ["name"] = "string",
                       ["create_time"] = "timestamp",
                       ["createTime"] = "timestamp",
                       ["update_time"] = "timestamp",
                       ["updateTime"] = "timestamp",
                       ["version"] = "integer",
                    }),
                    new ReadOnlyDictionary<string, string>(new Dictionary<string, string>(StringComparer.Ordinal)
                    {
                       ["product_category"] = "ProductCategory",
                       ["productCategory"] = "ProductCategory",
                        ["salesLineList"] = "SalesLine",
                    })),
                new ReadOnlyDictionary<string, string>(new Dictionary<string, string>(StringComparer.Ordinal)
                {
                   ["id"] = "id",
                   ["product_category"] = "product_category",
                   ["productCategory"] = "product_category",
                   ["sku_code"] = "sku_code",
                   ["skuCode"] = "sku_code",
                   ["name"] = "name",
                   ["create_time"] = "create_time",
                   ["createTime"] = "create_time",
                   ["update_time"] = "update_time",
                   ["updateTime"] = "update_time",
                   ["version"] = "version",
                })),
            ["SalesChannel"] = new GeneratedSearchModel(
                new SearchModel(
                    new ReadOnlyDictionary<string, string>(new Dictionary<string, string>(StringComparer.Ordinal)
                    {
                       ["retail_group"] = "integer",
                       ["retailGroup"] = "integer",
                       ["id"] = "integer",
                       ["name"] = "string",
                       ["code"] = "string",
                       ["color"] = "string",
                       ["display_order"] = "decimal",
                       ["displayOrder"] = "decimal",
                       ["progress"] = "decimal",
                       ["version"] = "integer",
                    }),
                    new ReadOnlyDictionary<string, string>(new Dictionary<string, string>(StringComparer.Ordinal)
                    {
                       ["retail_group"] = "RetailGroup",
                       ["retailGroup"] = "RetailGroup",
                        ["salesOrderList"] = "SalesOrder",
                    })),
                new ReadOnlyDictionary<string, string>(new Dictionary<string, string>(StringComparer.Ordinal)
                {
                   ["retail_group"] = "retail_group",
                   ["retailGroup"] = "retail_group",
                   ["id"] = "id",
                   ["name"] = "name",
                   ["code"] = "code",
                   ["color"] = "color",
                   ["display_order"] = "display_order",
                   ["displayOrder"] = "display_order",
                   ["progress"] = "progress",
                   ["version"] = "version",
                })),
            ["OrderStatus"] = new GeneratedSearchModel(
                new SearchModel(
                    new ReadOnlyDictionary<string, string>(new Dictionary<string, string>(StringComparer.Ordinal)
                    {
                       ["retail_group"] = "integer",
                       ["retailGroup"] = "integer",
                       ["id"] = "integer",
                       ["name"] = "string",
                       ["code"] = "string",
                       ["color"] = "string",
                       ["display_order"] = "decimal",
                       ["displayOrder"] = "decimal",
                       ["progress"] = "decimal",
                       ["version"] = "integer",
                    }),
                    new ReadOnlyDictionary<string, string>(new Dictionary<string, string>(StringComparer.Ordinal)
                    {
                       ["retail_group"] = "RetailGroup",
                       ["retailGroup"] = "RetailGroup",
                        ["salesOrderList"] = "SalesOrder",
                    })),
                new ReadOnlyDictionary<string, string>(new Dictionary<string, string>(StringComparer.Ordinal)
                {
                   ["retail_group"] = "retail_group",
                   ["retailGroup"] = "retail_group",
                   ["id"] = "id",
                   ["name"] = "name",
                   ["code"] = "code",
                   ["color"] = "color",
                   ["display_order"] = "display_order",
                   ["displayOrder"] = "display_order",
                   ["progress"] = "progress",
                   ["version"] = "version",
                })),
            ["SalesOrder"] = new GeneratedSearchModel(
                new SearchModel(
                    new ReadOnlyDictionary<string, string>(new Dictionary<string, string>(StringComparer.Ordinal)
                    {
                       ["id"] = "integer",
                       ["retail_store"] = "integer",
                       ["retailStore"] = "integer",
                       ["member_account"] = "integer",
                       ["memberAccount"] = "integer",
                       ["sales_channel"] = "integer",
                       ["salesChannel"] = "integer",
                       ["order_status"] = "integer",
                       ["orderStatus"] = "integer",
                       ["order_number"] = "string",
                       ["orderNumber"] = "string",
                       ["business_date"] = "date",
                       ["businessDate"] = "date",
                       ["currency_code"] = "string",
                       ["currencyCode"] = "string",
                       ["total_minor"] = "integer",
                       ["totalMinor"] = "integer",
                       ["cost_minor"] = "integer",
                       ["costMinor"] = "integer",
                       ["create_time"] = "timestamp",
                       ["createTime"] = "timestamp",
                       ["update_time"] = "timestamp",
                       ["updateTime"] = "timestamp",
                       ["version"] = "integer",
                    }),
                    new ReadOnlyDictionary<string, string>(new Dictionary<string, string>(StringComparer.Ordinal)
                    {
                       ["retail_store"] = "RetailStore",
                       ["retailStore"] = "RetailStore",
                       ["member_account"] = "MemberAccount",
                       ["memberAccount"] = "MemberAccount",
                       ["sales_channel"] = "SalesChannel",
                       ["salesChannel"] = "SalesChannel",
                       ["order_status"] = "OrderStatus",
                       ["orderStatus"] = "OrderStatus",
                        ["salesLineList"] = "SalesLine",
                    })),
                new ReadOnlyDictionary<string, string>(new Dictionary<string, string>(StringComparer.Ordinal)
                {
                   ["id"] = "id",
                   ["retail_store"] = "retail_store",
                   ["retailStore"] = "retail_store",
                   ["member_account"] = "member_account",
                   ["memberAccount"] = "member_account",
                   ["sales_channel"] = "sales_channel",
                   ["salesChannel"] = "sales_channel",
                   ["order_status"] = "order_status",
                   ["orderStatus"] = "order_status",
                   ["order_number"] = "order_number",
                   ["orderNumber"] = "order_number",
                   ["business_date"] = "business_date",
                   ["businessDate"] = "business_date",
                   ["currency_code"] = "currency_code",
                   ["currencyCode"] = "currency_code",
                   ["total_minor"] = "total_minor",
                   ["totalMinor"] = "total_minor",
                   ["cost_minor"] = "cost_minor",
                   ["costMinor"] = "cost_minor",
                   ["create_time"] = "create_time",
                   ["createTime"] = "create_time",
                   ["update_time"] = "update_time",
                   ["updateTime"] = "update_time",
                   ["version"] = "version",
                })),
            ["SalesLine"] = new GeneratedSearchModel(
                new SearchModel(
                    new ReadOnlyDictionary<string, string>(new Dictionary<string, string>(StringComparer.Ordinal)
                    {
                       ["id"] = "integer",
                       ["sales_order"] = "integer",
                       ["salesOrder"] = "integer",
                       ["stock_item"] = "integer",
                       ["stockItem"] = "integer",
                       ["quantity"] = "integer",
                       ["unit_price_minor"] = "integer",
                       ["unitPriceMinor"] = "integer",
                       ["discount_minor"] = "integer",
                       ["discountMinor"] = "integer",
                       ["line_amount_minor"] = "integer",
                       ["lineAmountMinor"] = "integer",
                       ["unit_cost_minor"] = "integer",
                       ["unitCostMinor"] = "integer",
                       ["create_time"] = "timestamp",
                       ["createTime"] = "timestamp",
                       ["update_time"] = "timestamp",
                       ["updateTime"] = "timestamp",
                       ["version"] = "integer",
                    }),
                    new ReadOnlyDictionary<string, string>(new Dictionary<string, string>(StringComparer.Ordinal)
                    {
                       ["sales_order"] = "SalesOrder",
                       ["salesOrder"] = "SalesOrder",
                       ["stock_item"] = "StockItem",
                       ["stockItem"] = "StockItem",
                        ["returnCreditList"] = "ReturnCredit",
                    })),
                new ReadOnlyDictionary<string, string>(new Dictionary<string, string>(StringComparer.Ordinal)
                {
                   ["id"] = "id",
                   ["sales_order"] = "sales_order",
                   ["salesOrder"] = "sales_order",
                   ["stock_item"] = "stock_item",
                   ["stockItem"] = "stock_item",
                   ["quantity"] = "quantity",
                   ["unit_price_minor"] = "unit_price_minor",
                   ["unitPriceMinor"] = "unit_price_minor",
                   ["discount_minor"] = "discount_minor",
                   ["discountMinor"] = "discount_minor",
                   ["line_amount_minor"] = "line_amount_minor",
                   ["lineAmountMinor"] = "line_amount_minor",
                   ["unit_cost_minor"] = "unit_cost_minor",
                   ["unitCostMinor"] = "unit_cost_minor",
                   ["create_time"] = "create_time",
                   ["createTime"] = "create_time",
                   ["update_time"] = "update_time",
                   ["updateTime"] = "update_time",
                   ["version"] = "version",
                })),
            ["RefundStatus"] = new GeneratedSearchModel(
                new SearchModel(
                    new ReadOnlyDictionary<string, string>(new Dictionary<string, string>(StringComparer.Ordinal)
                    {
                       ["retail_group"] = "integer",
                       ["retailGroup"] = "integer",
                       ["id"] = "integer",
                       ["name"] = "string",
                       ["code"] = "string",
                       ["color"] = "string",
                       ["display_order"] = "decimal",
                       ["displayOrder"] = "decimal",
                       ["progress"] = "decimal",
                       ["version"] = "integer",
                    }),
                    new ReadOnlyDictionary<string, string>(new Dictionary<string, string>(StringComparer.Ordinal)
                    {
                       ["retail_group"] = "RetailGroup",
                       ["retailGroup"] = "RetailGroup",
                        ["returnCreditList"] = "ReturnCredit",
                    })),
                new ReadOnlyDictionary<string, string>(new Dictionary<string, string>(StringComparer.Ordinal)
                {
                   ["retail_group"] = "retail_group",
                   ["retailGroup"] = "retail_group",
                   ["id"] = "id",
                   ["name"] = "name",
                   ["code"] = "code",
                   ["color"] = "color",
                   ["display_order"] = "display_order",
                   ["displayOrder"] = "display_order",
                   ["progress"] = "progress",
                   ["version"] = "version",
                })),
            ["ReturnCredit"] = new GeneratedSearchModel(
                new SearchModel(
                    new ReadOnlyDictionary<string, string>(new Dictionary<string, string>(StringComparer.Ordinal)
                    {
                       ["id"] = "integer",
                       ["sales_line"] = "integer",
                       ["salesLine"] = "integer",
                       ["refund_status"] = "integer",
                       ["refundStatus"] = "integer",
                       ["credit_number"] = "string",
                       ["creditNumber"] = "string",
                       ["credit_date"] = "date",
                       ["creditDate"] = "date",
                       ["returned_units"] = "integer",
                       ["returnedUnits"] = "integer",
                       ["refund_minor"] = "integer",
                       ["refundMinor"] = "integer",
                       ["recovered_cost_minor"] = "integer",
                       ["recoveredCostMinor"] = "integer",
                       ["create_time"] = "timestamp",
                       ["createTime"] = "timestamp",
                       ["update_time"] = "timestamp",
                       ["updateTime"] = "timestamp",
                       ["version"] = "integer",
                    }),
                    new ReadOnlyDictionary<string, string>(new Dictionary<string, string>(StringComparer.Ordinal)
                    {
                       ["sales_line"] = "SalesLine",
                       ["salesLine"] = "SalesLine",
                       ["refund_status"] = "RefundStatus",
                       ["refundStatus"] = "RefundStatus",
                    })),
                new ReadOnlyDictionary<string, string>(new Dictionary<string, string>(StringComparer.Ordinal)
                {
                   ["id"] = "id",
                   ["sales_line"] = "sales_line",
                   ["salesLine"] = "sales_line",
                   ["refund_status"] = "refund_status",
                   ["refundStatus"] = "refund_status",
                   ["credit_number"] = "credit_number",
                   ["creditNumber"] = "credit_number",
                   ["credit_date"] = "credit_date",
                   ["creditDate"] = "credit_date",
                   ["returned_units"] = "returned_units",
                   ["returnedUnits"] = "returned_units",
                   ["refund_minor"] = "refund_minor",
                   ["refundMinor"] = "refund_minor",
                   ["recovered_cost_minor"] = "recovered_cost_minor",
                   ["recoveredCostMinor"] = "recovered_cost_minor",
                   ["create_time"] = "create_time",
                   ["createTime"] = "create_time",
                   ["update_time"] = "update_time",
                   ["updateTime"] = "update_time",
                   ["version"] = "version",
                })),
        });
}