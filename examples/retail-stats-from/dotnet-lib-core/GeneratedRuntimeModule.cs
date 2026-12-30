using TeaQL.Core;

namespace Generated;

internal sealed class RetailGroupChecker : IEntityChecker
{
    public IReadOnlyList<CheckResult> CheckAndFix(UserContext context, MutationRequest request, DateTimeOffset now)
    {
        var values = request is InsertMutationRequest insert ? insert.Command.Values
            : request is UpdateMutationRequest update ? update.Command.Values : new Record();
        var creating = request is InsertMutationRequest;
        var updating = request is UpdateMutationRequest;
        var results = new List<CheckResult>();
        if (creating && (!values.TryGetValue("create_time", out var createCreateTime) || createCreateTime is Value.NullValue)) {
            ContextFix.Apply(context, request, now, "create_time", "now", [], "create_time");
        }

        if (creating && (!values.TryGetValue("update_time", out var createUpdateTime) || createUpdateTime is Value.NullValue)) {
            ContextFix.Apply(context, request, now, "update_time", "now", [], "update_time");
        }
        if (updating) {
            ContextFix.Apply(context, request, now, "update_time", "now", [], "update_time");
        }


        if ((creating && !values.ContainsKey("name")) || (values.TryGetValue("name", out var checkName) && checkName is Value.NullValue)) results.Add(new CheckResult { RuleId = "required", EntityType = "RetailGroup", Location = ObjectLocation.Property("name") });
        if (values.TryGetValue("name", out var maxLenName) && maxLenName.Raw?.ToString()?.Length > 100) results.Add(new CheckResult { RuleId = "max_length", EntityType = "RetailGroup", Location = ObjectLocation.Property("name"), SystemValue = 100 });

        if ((creating && !values.ContainsKey("create_time")) || (values.TryGetValue("create_time", out var checkCreateTime) && checkCreateTime is Value.NullValue)) results.Add(new CheckResult { RuleId = "required", EntityType = "RetailGroup", Location = ObjectLocation.Property("create_time") });

        if ((creating && !values.ContainsKey("update_time")) || (values.TryGetValue("update_time", out var checkUpdateTime) && checkUpdateTime is Value.NullValue)) results.Add(new CheckResult { RuleId = "required", EntityType = "RetailGroup", Location = ObjectLocation.Property("update_time") });


        return results;
    }
}

internal sealed class SalesRegionChecker : IEntityChecker
{
    public IReadOnlyList<CheckResult> CheckAndFix(UserContext context, MutationRequest request, DateTimeOffset now)
    {
        var values = request is InsertMutationRequest insert ? insert.Command.Values
            : request is UpdateMutationRequest update ? update.Command.Values : new Record();
        var creating = request is InsertMutationRequest;
        var updating = request is UpdateMutationRequest;
        var results = new List<CheckResult>();
        if (creating && (!values.TryGetValue("create_time", out var createCreateTime) || createCreateTime is Value.NullValue)) {
            ContextFix.Apply(context, request, now, "create_time", "now", [], "create_time");
        }

        if (creating && (!values.TryGetValue("update_time", out var createUpdateTime) || createUpdateTime is Value.NullValue)) {
            ContextFix.Apply(context, request, now, "update_time", "now", [], "update_time");
        }
        if (updating) {
            ContextFix.Apply(context, request, now, "update_time", "now", [], "update_time");
        }


        if ((creating && !values.ContainsKey("retail_group")) || (values.TryGetValue("retail_group", out var checkRetailGroup) && checkRetailGroup is Value.NullValue)) results.Add(new CheckResult { RuleId = "required", EntityType = "SalesRegion", Location = ObjectLocation.Property("retail_group") });

        if ((creating && !values.ContainsKey("region_code")) || (values.TryGetValue("region_code", out var checkRegionCode) && checkRegionCode is Value.NullValue)) results.Add(new CheckResult { RuleId = "required", EntityType = "SalesRegion", Location = ObjectLocation.Property("region_code") });
        if (values.TryGetValue("region_code", out var maxLenRegionCode) && maxLenRegionCode.Raw?.ToString()?.Length > 100) results.Add(new CheckResult { RuleId = "max_length", EntityType = "SalesRegion", Location = ObjectLocation.Property("region_code"), SystemValue = 100 });

        if ((creating && !values.ContainsKey("name")) || (values.TryGetValue("name", out var checkName) && checkName is Value.NullValue)) results.Add(new CheckResult { RuleId = "required", EntityType = "SalesRegion", Location = ObjectLocation.Property("name") });
        if (values.TryGetValue("name", out var maxLenName) && maxLenName.Raw?.ToString()?.Length > 100) results.Add(new CheckResult { RuleId = "max_length", EntityType = "SalesRegion", Location = ObjectLocation.Property("name"), SystemValue = 100 });

        if ((creating && !values.ContainsKey("create_time")) || (values.TryGetValue("create_time", out var checkCreateTime) && checkCreateTime is Value.NullValue)) results.Add(new CheckResult { RuleId = "required", EntityType = "SalesRegion", Location = ObjectLocation.Property("create_time") });

        if ((creating && !values.ContainsKey("update_time")) || (values.TryGetValue("update_time", out var checkUpdateTime) && checkUpdateTime is Value.NullValue)) results.Add(new CheckResult { RuleId = "required", EntityType = "SalesRegion", Location = ObjectLocation.Property("update_time") });


        return results;
    }
}

internal sealed class RetailStoreChecker : IEntityChecker
{
    public IReadOnlyList<CheckResult> CheckAndFix(UserContext context, MutationRequest request, DateTimeOffset now)
    {
        var values = request is InsertMutationRequest insert ? insert.Command.Values
            : request is UpdateMutationRequest update ? update.Command.Values : new Record();
        var creating = request is InsertMutationRequest;
        var updating = request is UpdateMutationRequest;
        var results = new List<CheckResult>();
        if (creating && (!values.TryGetValue("create_time", out var createCreateTime) || createCreateTime is Value.NullValue)) {
            ContextFix.Apply(context, request, now, "create_time", "now", [], "create_time");
        }

        if (creating && (!values.TryGetValue("update_time", out var createUpdateTime) || createUpdateTime is Value.NullValue)) {
            ContextFix.Apply(context, request, now, "update_time", "now", [], "update_time");
        }
        if (updating) {
            ContextFix.Apply(context, request, now, "update_time", "now", [], "update_time");
        }


        if ((creating && !values.ContainsKey("sales_region")) || (values.TryGetValue("sales_region", out var checkSalesRegion) && checkSalesRegion is Value.NullValue)) results.Add(new CheckResult { RuleId = "required", EntityType = "RetailStore", Location = ObjectLocation.Property("sales_region") });

        if ((creating && !values.ContainsKey("store_code")) || (values.TryGetValue("store_code", out var checkStoreCode) && checkStoreCode is Value.NullValue)) results.Add(new CheckResult { RuleId = "required", EntityType = "RetailStore", Location = ObjectLocation.Property("store_code") });
        if (values.TryGetValue("store_code", out var maxLenStoreCode) && maxLenStoreCode.Raw?.ToString()?.Length > 100) results.Add(new CheckResult { RuleId = "max_length", EntityType = "RetailStore", Location = ObjectLocation.Property("store_code"), SystemValue = 100 });

        if ((creating && !values.ContainsKey("name")) || (values.TryGetValue("name", out var checkName) && checkName is Value.NullValue)) results.Add(new CheckResult { RuleId = "required", EntityType = "RetailStore", Location = ObjectLocation.Property("name") });
        if (values.TryGetValue("name", out var maxLenName) && maxLenName.Raw?.ToString()?.Length > 100) results.Add(new CheckResult { RuleId = "max_length", EntityType = "RetailStore", Location = ObjectLocation.Property("name"), SystemValue = 100 });

        if ((creating && !values.ContainsKey("floor_sqm")) || (values.TryGetValue("floor_sqm", out var checkFloorSqm) && checkFloorSqm is Value.NullValue)) results.Add(new CheckResult { RuleId = "required", EntityType = "RetailStore", Location = ObjectLocation.Property("floor_sqm") });

        if ((creating && !values.ContainsKey("create_time")) || (values.TryGetValue("create_time", out var checkCreateTime) && checkCreateTime is Value.NullValue)) results.Add(new CheckResult { RuleId = "required", EntityType = "RetailStore", Location = ObjectLocation.Property("create_time") });

        if ((creating && !values.ContainsKey("update_time")) || (values.TryGetValue("update_time", out var checkUpdateTime) && checkUpdateTime is Value.NullValue)) results.Add(new CheckResult { RuleId = "required", EntityType = "RetailStore", Location = ObjectLocation.Property("update_time") });


        return results;
    }
}

internal sealed class MemberAccountChecker : IEntityChecker
{
    public IReadOnlyList<CheckResult> CheckAndFix(UserContext context, MutationRequest request, DateTimeOffset now)
    {
        var values = request is InsertMutationRequest insert ? insert.Command.Values
            : request is UpdateMutationRequest update ? update.Command.Values : new Record();
        var creating = request is InsertMutationRequest;
        var updating = request is UpdateMutationRequest;
        var results = new List<CheckResult>();
        if (creating && (!values.TryGetValue("create_time", out var createCreateTime) || createCreateTime is Value.NullValue)) {
            ContextFix.Apply(context, request, now, "create_time", "now", [], "create_time");
        }

        if (creating && (!values.TryGetValue("update_time", out var createUpdateTime) || createUpdateTime is Value.NullValue)) {
            ContextFix.Apply(context, request, now, "update_time", "now", [], "update_time");
        }
        if (updating) {
            ContextFix.Apply(context, request, now, "update_time", "now", [], "update_time");
        }


        if ((creating && !values.ContainsKey("retail_group")) || (values.TryGetValue("retail_group", out var checkRetailGroup) && checkRetailGroup is Value.NullValue)) results.Add(new CheckResult { RuleId = "required", EntityType = "MemberAccount", Location = ObjectLocation.Property("retail_group") });

        if ((creating && !values.ContainsKey("member_code")) || (values.TryGetValue("member_code", out var checkMemberCode) && checkMemberCode is Value.NullValue)) results.Add(new CheckResult { RuleId = "required", EntityType = "MemberAccount", Location = ObjectLocation.Property("member_code") });
        if (values.TryGetValue("member_code", out var maxLenMemberCode) && maxLenMemberCode.Raw?.ToString()?.Length > 100) results.Add(new CheckResult { RuleId = "max_length", EntityType = "MemberAccount", Location = ObjectLocation.Property("member_code"), SystemValue = 100 });

        if ((creating && !values.ContainsKey("create_time")) || (values.TryGetValue("create_time", out var checkCreateTime) && checkCreateTime is Value.NullValue)) results.Add(new CheckResult { RuleId = "required", EntityType = "MemberAccount", Location = ObjectLocation.Property("create_time") });

        if ((creating && !values.ContainsKey("update_time")) || (values.TryGetValue("update_time", out var checkUpdateTime) && checkUpdateTime is Value.NullValue)) results.Add(new CheckResult { RuleId = "required", EntityType = "MemberAccount", Location = ObjectLocation.Property("update_time") });


        return results;
    }
}

internal sealed class ProductCategoryChecker : IEntityChecker
{
    public IReadOnlyList<CheckResult> CheckAndFix(UserContext context, MutationRequest request, DateTimeOffset now)
    {
        var values = request is InsertMutationRequest insert ? insert.Command.Values
            : request is UpdateMutationRequest update ? update.Command.Values : new Record();
        var creating = request is InsertMutationRequest;
        var updating = request is UpdateMutationRequest;
        var results = new List<CheckResult>();
        if (creating && (!values.TryGetValue("create_time", out var createCreateTime) || createCreateTime is Value.NullValue)) {
            ContextFix.Apply(context, request, now, "create_time", "now", [], "create_time");
        }

        if (creating && (!values.TryGetValue("update_time", out var createUpdateTime) || createUpdateTime is Value.NullValue)) {
            ContextFix.Apply(context, request, now, "update_time", "now", [], "update_time");
        }
        if (updating) {
            ContextFix.Apply(context, request, now, "update_time", "now", [], "update_time");
        }


        if ((creating && !values.ContainsKey("retail_group")) || (values.TryGetValue("retail_group", out var checkRetailGroup) && checkRetailGroup is Value.NullValue)) results.Add(new CheckResult { RuleId = "required", EntityType = "ProductCategory", Location = ObjectLocation.Property("retail_group") });

        if ((creating && !values.ContainsKey("name")) || (values.TryGetValue("name", out var checkName) && checkName is Value.NullValue)) results.Add(new CheckResult { RuleId = "required", EntityType = "ProductCategory", Location = ObjectLocation.Property("name") });
        if (values.TryGetValue("name", out var maxLenName) && maxLenName.Raw?.ToString()?.Length > 100) results.Add(new CheckResult { RuleId = "max_length", EntityType = "ProductCategory", Location = ObjectLocation.Property("name"), SystemValue = 100 });

        if ((creating && !values.ContainsKey("category_code")) || (values.TryGetValue("category_code", out var checkCategoryCode) && checkCategoryCode is Value.NullValue)) results.Add(new CheckResult { RuleId = "required", EntityType = "ProductCategory", Location = ObjectLocation.Property("category_code") });
        if (values.TryGetValue("category_code", out var maxLenCategoryCode) && maxLenCategoryCode.Raw?.ToString()?.Length > 100) results.Add(new CheckResult { RuleId = "max_length", EntityType = "ProductCategory", Location = ObjectLocation.Property("category_code"), SystemValue = 100 });

        if ((creating && !values.ContainsKey("create_time")) || (values.TryGetValue("create_time", out var checkCreateTime) && checkCreateTime is Value.NullValue)) results.Add(new CheckResult { RuleId = "required", EntityType = "ProductCategory", Location = ObjectLocation.Property("create_time") });

        if ((creating && !values.ContainsKey("update_time")) || (values.TryGetValue("update_time", out var checkUpdateTime) && checkUpdateTime is Value.NullValue)) results.Add(new CheckResult { RuleId = "required", EntityType = "ProductCategory", Location = ObjectLocation.Property("update_time") });


        return results;
    }
}

internal sealed class StockItemChecker : IEntityChecker
{
    public IReadOnlyList<CheckResult> CheckAndFix(UserContext context, MutationRequest request, DateTimeOffset now)
    {
        var values = request is InsertMutationRequest insert ? insert.Command.Values
            : request is UpdateMutationRequest update ? update.Command.Values : new Record();
        var creating = request is InsertMutationRequest;
        var updating = request is UpdateMutationRequest;
        var results = new List<CheckResult>();
        if (creating && (!values.TryGetValue("create_time", out var createCreateTime) || createCreateTime is Value.NullValue)) {
            ContextFix.Apply(context, request, now, "create_time", "now", [], "create_time");
        }

        if (creating && (!values.TryGetValue("update_time", out var createUpdateTime) || createUpdateTime is Value.NullValue)) {
            ContextFix.Apply(context, request, now, "update_time", "now", [], "update_time");
        }
        if (updating) {
            ContextFix.Apply(context, request, now, "update_time", "now", [], "update_time");
        }


        if ((creating && !values.ContainsKey("product_category")) || (values.TryGetValue("product_category", out var checkProductCategory) && checkProductCategory is Value.NullValue)) results.Add(new CheckResult { RuleId = "required", EntityType = "StockItem", Location = ObjectLocation.Property("product_category") });

        if ((creating && !values.ContainsKey("sku_code")) || (values.TryGetValue("sku_code", out var checkSkuCode) && checkSkuCode is Value.NullValue)) results.Add(new CheckResult { RuleId = "required", EntityType = "StockItem", Location = ObjectLocation.Property("sku_code") });
        if (values.TryGetValue("sku_code", out var maxLenSkuCode) && maxLenSkuCode.Raw?.ToString()?.Length > 100) results.Add(new CheckResult { RuleId = "max_length", EntityType = "StockItem", Location = ObjectLocation.Property("sku_code"), SystemValue = 100 });

        if ((creating && !values.ContainsKey("name")) || (values.TryGetValue("name", out var checkName) && checkName is Value.NullValue)) results.Add(new CheckResult { RuleId = "required", EntityType = "StockItem", Location = ObjectLocation.Property("name") });
        if (values.TryGetValue("name", out var maxLenName) && maxLenName.Raw?.ToString()?.Length > 100) results.Add(new CheckResult { RuleId = "max_length", EntityType = "StockItem", Location = ObjectLocation.Property("name"), SystemValue = 100 });

        if ((creating && !values.ContainsKey("create_time")) || (values.TryGetValue("create_time", out var checkCreateTime) && checkCreateTime is Value.NullValue)) results.Add(new CheckResult { RuleId = "required", EntityType = "StockItem", Location = ObjectLocation.Property("create_time") });

        if ((creating && !values.ContainsKey("update_time")) || (values.TryGetValue("update_time", out var checkUpdateTime) && checkUpdateTime is Value.NullValue)) results.Add(new CheckResult { RuleId = "required", EntityType = "StockItem", Location = ObjectLocation.Property("update_time") });


        return results;
    }
}

internal sealed class SalesChannelChecker : IEntityChecker
{
    public IReadOnlyList<CheckResult> CheckAndFix(UserContext context, MutationRequest request, DateTimeOffset now)
    {
        var values = request is InsertMutationRequest insert ? insert.Command.Values
            : request is UpdateMutationRequest update ? update.Command.Values : new Record();
        var creating = request is InsertMutationRequest;
        var updating = request is UpdateMutationRequest;
        var results = new List<CheckResult>();
        if ((creating && !values.ContainsKey("retail_group")) || (values.TryGetValue("retail_group", out var checkRetailGroup) && checkRetailGroup is Value.NullValue)) results.Add(new CheckResult { RuleId = "required", EntityType = "SalesChannel", Location = ObjectLocation.Property("retail_group") });


        if ((creating && !values.ContainsKey("name")) || (values.TryGetValue("name", out var checkName) && checkName is Value.NullValue)) results.Add(new CheckResult { RuleId = "required", EntityType = "SalesChannel", Location = ObjectLocation.Property("name") });
        if (values.TryGetValue("name", out var maxLenName) && maxLenName.Raw?.ToString()?.Length > 100) results.Add(new CheckResult { RuleId = "max_length", EntityType = "SalesChannel", Location = ObjectLocation.Property("name"), SystemValue = 100 });

        if ((creating && !values.ContainsKey("code")) || (values.TryGetValue("code", out var checkCode) && checkCode is Value.NullValue)) results.Add(new CheckResult { RuleId = "required", EntityType = "SalesChannel", Location = ObjectLocation.Property("code") });
        if (values.TryGetValue("code", out var maxLenCode) && maxLenCode.Raw?.ToString()?.Length > 100) results.Add(new CheckResult { RuleId = "max_length", EntityType = "SalesChannel", Location = ObjectLocation.Property("code"), SystemValue = 100 });

        if ((creating && !values.ContainsKey("color")) || (values.TryGetValue("color", out var checkColor) && checkColor is Value.NullValue)) results.Add(new CheckResult { RuleId = "required", EntityType = "SalesChannel", Location = ObjectLocation.Property("color") });
        if (values.TryGetValue("color", out var maxLenColor) && maxLenColor.Raw?.ToString()?.Length > 100) results.Add(new CheckResult { RuleId = "max_length", EntityType = "SalesChannel", Location = ObjectLocation.Property("color"), SystemValue = 100 });

        if ((creating && !values.ContainsKey("display_order")) || (values.TryGetValue("display_order", out var checkDisplayOrder) && checkDisplayOrder is Value.NullValue)) results.Add(new CheckResult { RuleId = "required", EntityType = "SalesChannel", Location = ObjectLocation.Property("display_order") });

        if ((creating && !values.ContainsKey("progress")) || (values.TryGetValue("progress", out var checkProgress) && checkProgress is Value.NullValue)) results.Add(new CheckResult { RuleId = "required", EntityType = "SalesChannel", Location = ObjectLocation.Property("progress") });


        return results;
    }
}

internal sealed class OrderStatusChecker : IEntityChecker
{
    public IReadOnlyList<CheckResult> CheckAndFix(UserContext context, MutationRequest request, DateTimeOffset now)
    {
        var values = request is InsertMutationRequest insert ? insert.Command.Values
            : request is UpdateMutationRequest update ? update.Command.Values : new Record();
        var creating = request is InsertMutationRequest;
        var updating = request is UpdateMutationRequest;
        var results = new List<CheckResult>();
        if ((creating && !values.ContainsKey("retail_group")) || (values.TryGetValue("retail_group", out var checkRetailGroup) && checkRetailGroup is Value.NullValue)) results.Add(new CheckResult { RuleId = "required", EntityType = "OrderStatus", Location = ObjectLocation.Property("retail_group") });


        if ((creating && !values.ContainsKey("name")) || (values.TryGetValue("name", out var checkName) && checkName is Value.NullValue)) results.Add(new CheckResult { RuleId = "required", EntityType = "OrderStatus", Location = ObjectLocation.Property("name") });
        if (values.TryGetValue("name", out var maxLenName) && maxLenName.Raw?.ToString()?.Length > 100) results.Add(new CheckResult { RuleId = "max_length", EntityType = "OrderStatus", Location = ObjectLocation.Property("name"), SystemValue = 100 });

        if ((creating && !values.ContainsKey("code")) || (values.TryGetValue("code", out var checkCode) && checkCode is Value.NullValue)) results.Add(new CheckResult { RuleId = "required", EntityType = "OrderStatus", Location = ObjectLocation.Property("code") });
        if (values.TryGetValue("code", out var maxLenCode) && maxLenCode.Raw?.ToString()?.Length > 100) results.Add(new CheckResult { RuleId = "max_length", EntityType = "OrderStatus", Location = ObjectLocation.Property("code"), SystemValue = 100 });

        if ((creating && !values.ContainsKey("color")) || (values.TryGetValue("color", out var checkColor) && checkColor is Value.NullValue)) results.Add(new CheckResult { RuleId = "required", EntityType = "OrderStatus", Location = ObjectLocation.Property("color") });
        if (values.TryGetValue("color", out var maxLenColor) && maxLenColor.Raw?.ToString()?.Length > 100) results.Add(new CheckResult { RuleId = "max_length", EntityType = "OrderStatus", Location = ObjectLocation.Property("color"), SystemValue = 100 });

        if ((creating && !values.ContainsKey("display_order")) || (values.TryGetValue("display_order", out var checkDisplayOrder) && checkDisplayOrder is Value.NullValue)) results.Add(new CheckResult { RuleId = "required", EntityType = "OrderStatus", Location = ObjectLocation.Property("display_order") });

        if ((creating && !values.ContainsKey("progress")) || (values.TryGetValue("progress", out var checkProgress) && checkProgress is Value.NullValue)) results.Add(new CheckResult { RuleId = "required", EntityType = "OrderStatus", Location = ObjectLocation.Property("progress") });


        return results;
    }
}

internal sealed class SalesOrderChecker : IEntityChecker
{
    public IReadOnlyList<CheckResult> CheckAndFix(UserContext context, MutationRequest request, DateTimeOffset now)
    {
        var values = request is InsertMutationRequest insert ? insert.Command.Values
            : request is UpdateMutationRequest update ? update.Command.Values : new Record();
        var creating = request is InsertMutationRequest;
        var updating = request is UpdateMutationRequest;
        var results = new List<CheckResult>();
        if (creating && (!values.TryGetValue("create_time", out var createCreateTime) || createCreateTime is Value.NullValue)) {
            ContextFix.Apply(context, request, now, "create_time", "now", [], "create_time");
        }

        if (creating && (!values.TryGetValue("update_time", out var createUpdateTime) || createUpdateTime is Value.NullValue)) {
            ContextFix.Apply(context, request, now, "update_time", "now", [], "update_time");
        }
        if (updating) {
            ContextFix.Apply(context, request, now, "update_time", "now", [], "update_time");
        }


        if ((creating && !values.ContainsKey("retail_store")) || (values.TryGetValue("retail_store", out var checkRetailStore) && checkRetailStore is Value.NullValue)) results.Add(new CheckResult { RuleId = "required", EntityType = "SalesOrder", Location = ObjectLocation.Property("retail_store") });

        if ((creating && !values.ContainsKey("member_account")) || (values.TryGetValue("member_account", out var checkMemberAccount) && checkMemberAccount is Value.NullValue)) results.Add(new CheckResult { RuleId = "required", EntityType = "SalesOrder", Location = ObjectLocation.Property("member_account") });

        if ((creating && !values.ContainsKey("sales_channel")) || (values.TryGetValue("sales_channel", out var checkSalesChannel) && checkSalesChannel is Value.NullValue)) results.Add(new CheckResult { RuleId = "required", EntityType = "SalesOrder", Location = ObjectLocation.Property("sales_channel") });

        if ((creating && !values.ContainsKey("order_status")) || (values.TryGetValue("order_status", out var checkOrderStatus) && checkOrderStatus is Value.NullValue)) results.Add(new CheckResult { RuleId = "required", EntityType = "SalesOrder", Location = ObjectLocation.Property("order_status") });

        if ((creating && !values.ContainsKey("order_number")) || (values.TryGetValue("order_number", out var checkOrderNumber) && checkOrderNumber is Value.NullValue)) results.Add(new CheckResult { RuleId = "required", EntityType = "SalesOrder", Location = ObjectLocation.Property("order_number") });
        if (values.TryGetValue("order_number", out var maxLenOrderNumber) && maxLenOrderNumber.Raw?.ToString()?.Length > 100) results.Add(new CheckResult { RuleId = "max_length", EntityType = "SalesOrder", Location = ObjectLocation.Property("order_number"), SystemValue = 100 });

        if ((creating && !values.ContainsKey("business_date")) || (values.TryGetValue("business_date", out var checkBusinessDate) && checkBusinessDate is Value.NullValue)) results.Add(new CheckResult { RuleId = "required", EntityType = "SalesOrder", Location = ObjectLocation.Property("business_date") });

        if ((creating && !values.ContainsKey("currency_code")) || (values.TryGetValue("currency_code", out var checkCurrencyCode) && checkCurrencyCode is Value.NullValue)) results.Add(new CheckResult { RuleId = "required", EntityType = "SalesOrder", Location = ObjectLocation.Property("currency_code") });
        if (values.TryGetValue("currency_code", out var maxLenCurrencyCode) && maxLenCurrencyCode.Raw?.ToString()?.Length > 100) results.Add(new CheckResult { RuleId = "max_length", EntityType = "SalesOrder", Location = ObjectLocation.Property("currency_code"), SystemValue = 100 });

        if ((creating && !values.ContainsKey("total_minor")) || (values.TryGetValue("total_minor", out var checkTotalMinor) && checkTotalMinor is Value.NullValue)) results.Add(new CheckResult { RuleId = "required", EntityType = "SalesOrder", Location = ObjectLocation.Property("total_minor") });

        if ((creating && !values.ContainsKey("cost_minor")) || (values.TryGetValue("cost_minor", out var checkCostMinor) && checkCostMinor is Value.NullValue)) results.Add(new CheckResult { RuleId = "required", EntityType = "SalesOrder", Location = ObjectLocation.Property("cost_minor") });

        if ((creating && !values.ContainsKey("create_time")) || (values.TryGetValue("create_time", out var checkCreateTime) && checkCreateTime is Value.NullValue)) results.Add(new CheckResult { RuleId = "required", EntityType = "SalesOrder", Location = ObjectLocation.Property("create_time") });

        if ((creating && !values.ContainsKey("update_time")) || (values.TryGetValue("update_time", out var checkUpdateTime) && checkUpdateTime is Value.NullValue)) results.Add(new CheckResult { RuleId = "required", EntityType = "SalesOrder", Location = ObjectLocation.Property("update_time") });


        return results;
    }
}

internal sealed class SalesLineChecker : IEntityChecker
{
    public IReadOnlyList<CheckResult> CheckAndFix(UserContext context, MutationRequest request, DateTimeOffset now)
    {
        var values = request is InsertMutationRequest insert ? insert.Command.Values
            : request is UpdateMutationRequest update ? update.Command.Values : new Record();
        var creating = request is InsertMutationRequest;
        var updating = request is UpdateMutationRequest;
        var results = new List<CheckResult>();
        if (creating && (!values.TryGetValue("create_time", out var createCreateTime) || createCreateTime is Value.NullValue)) {
            ContextFix.Apply(context, request, now, "create_time", "now", [], "create_time");
        }

        if (creating && (!values.TryGetValue("update_time", out var createUpdateTime) || createUpdateTime is Value.NullValue)) {
            ContextFix.Apply(context, request, now, "update_time", "now", [], "update_time");
        }
        if (updating) {
            ContextFix.Apply(context, request, now, "update_time", "now", [], "update_time");
        }


        if ((creating && !values.ContainsKey("sales_order")) || (values.TryGetValue("sales_order", out var checkSalesOrder) && checkSalesOrder is Value.NullValue)) results.Add(new CheckResult { RuleId = "required", EntityType = "SalesLine", Location = ObjectLocation.Property("sales_order") });

        if ((creating && !values.ContainsKey("stock_item")) || (values.TryGetValue("stock_item", out var checkStockItem) && checkStockItem is Value.NullValue)) results.Add(new CheckResult { RuleId = "required", EntityType = "SalesLine", Location = ObjectLocation.Property("stock_item") });

        if ((creating && !values.ContainsKey("quantity")) || (values.TryGetValue("quantity", out var checkQuantity) && checkQuantity is Value.NullValue)) results.Add(new CheckResult { RuleId = "required", EntityType = "SalesLine", Location = ObjectLocation.Property("quantity") });

        if ((creating && !values.ContainsKey("unit_price_minor")) || (values.TryGetValue("unit_price_minor", out var checkUnitPriceMinor) && checkUnitPriceMinor is Value.NullValue)) results.Add(new CheckResult { RuleId = "required", EntityType = "SalesLine", Location = ObjectLocation.Property("unit_price_minor") });

        if ((creating && !values.ContainsKey("discount_minor")) || (values.TryGetValue("discount_minor", out var checkDiscountMinor) && checkDiscountMinor is Value.NullValue)) results.Add(new CheckResult { RuleId = "required", EntityType = "SalesLine", Location = ObjectLocation.Property("discount_minor") });

        if ((creating && !values.ContainsKey("line_amount_minor")) || (values.TryGetValue("line_amount_minor", out var checkLineAmountMinor) && checkLineAmountMinor is Value.NullValue)) results.Add(new CheckResult { RuleId = "required", EntityType = "SalesLine", Location = ObjectLocation.Property("line_amount_minor") });

        if ((creating && !values.ContainsKey("unit_cost_minor")) || (values.TryGetValue("unit_cost_minor", out var checkUnitCostMinor) && checkUnitCostMinor is Value.NullValue)) results.Add(new CheckResult { RuleId = "required", EntityType = "SalesLine", Location = ObjectLocation.Property("unit_cost_minor") });

        if ((creating && !values.ContainsKey("create_time")) || (values.TryGetValue("create_time", out var checkCreateTime) && checkCreateTime is Value.NullValue)) results.Add(new CheckResult { RuleId = "required", EntityType = "SalesLine", Location = ObjectLocation.Property("create_time") });

        if ((creating && !values.ContainsKey("update_time")) || (values.TryGetValue("update_time", out var checkUpdateTime) && checkUpdateTime is Value.NullValue)) results.Add(new CheckResult { RuleId = "required", EntityType = "SalesLine", Location = ObjectLocation.Property("update_time") });


        return results;
    }
}

internal sealed class RefundStatusChecker : IEntityChecker
{
    public IReadOnlyList<CheckResult> CheckAndFix(UserContext context, MutationRequest request, DateTimeOffset now)
    {
        var values = request is InsertMutationRequest insert ? insert.Command.Values
            : request is UpdateMutationRequest update ? update.Command.Values : new Record();
        var creating = request is InsertMutationRequest;
        var updating = request is UpdateMutationRequest;
        var results = new List<CheckResult>();
        if ((creating && !values.ContainsKey("retail_group")) || (values.TryGetValue("retail_group", out var checkRetailGroup) && checkRetailGroup is Value.NullValue)) results.Add(new CheckResult { RuleId = "required", EntityType = "RefundStatus", Location = ObjectLocation.Property("retail_group") });


        if ((creating && !values.ContainsKey("name")) || (values.TryGetValue("name", out var checkName) && checkName is Value.NullValue)) results.Add(new CheckResult { RuleId = "required", EntityType = "RefundStatus", Location = ObjectLocation.Property("name") });
        if (values.TryGetValue("name", out var maxLenName) && maxLenName.Raw?.ToString()?.Length > 100) results.Add(new CheckResult { RuleId = "max_length", EntityType = "RefundStatus", Location = ObjectLocation.Property("name"), SystemValue = 100 });

        if ((creating && !values.ContainsKey("code")) || (values.TryGetValue("code", out var checkCode) && checkCode is Value.NullValue)) results.Add(new CheckResult { RuleId = "required", EntityType = "RefundStatus", Location = ObjectLocation.Property("code") });
        if (values.TryGetValue("code", out var maxLenCode) && maxLenCode.Raw?.ToString()?.Length > 100) results.Add(new CheckResult { RuleId = "max_length", EntityType = "RefundStatus", Location = ObjectLocation.Property("code"), SystemValue = 100 });

        if ((creating && !values.ContainsKey("color")) || (values.TryGetValue("color", out var checkColor) && checkColor is Value.NullValue)) results.Add(new CheckResult { RuleId = "required", EntityType = "RefundStatus", Location = ObjectLocation.Property("color") });
        if (values.TryGetValue("color", out var maxLenColor) && maxLenColor.Raw?.ToString()?.Length > 100) results.Add(new CheckResult { RuleId = "max_length", EntityType = "RefundStatus", Location = ObjectLocation.Property("color"), SystemValue = 100 });

        if ((creating && !values.ContainsKey("display_order")) || (values.TryGetValue("display_order", out var checkDisplayOrder) && checkDisplayOrder is Value.NullValue)) results.Add(new CheckResult { RuleId = "required", EntityType = "RefundStatus", Location = ObjectLocation.Property("display_order") });

        if ((creating && !values.ContainsKey("progress")) || (values.TryGetValue("progress", out var checkProgress) && checkProgress is Value.NullValue)) results.Add(new CheckResult { RuleId = "required", EntityType = "RefundStatus", Location = ObjectLocation.Property("progress") });


        return results;
    }
}

internal sealed class ReturnCreditChecker : IEntityChecker
{
    public IReadOnlyList<CheckResult> CheckAndFix(UserContext context, MutationRequest request, DateTimeOffset now)
    {
        var values = request is InsertMutationRequest insert ? insert.Command.Values
            : request is UpdateMutationRequest update ? update.Command.Values : new Record();
        var creating = request is InsertMutationRequest;
        var updating = request is UpdateMutationRequest;
        var results = new List<CheckResult>();
        if (creating && (!values.TryGetValue("create_time", out var createCreateTime) || createCreateTime is Value.NullValue)) {
            ContextFix.Apply(context, request, now, "create_time", "now", [], "create_time");
        }

        if (creating && (!values.TryGetValue("update_time", out var createUpdateTime) || createUpdateTime is Value.NullValue)) {
            ContextFix.Apply(context, request, now, "update_time", "now", [], "update_time");
        }
        if (updating) {
            ContextFix.Apply(context, request, now, "update_time", "now", [], "update_time");
        }


        if ((creating && !values.ContainsKey("sales_line")) || (values.TryGetValue("sales_line", out var checkSalesLine) && checkSalesLine is Value.NullValue)) results.Add(new CheckResult { RuleId = "required", EntityType = "ReturnCredit", Location = ObjectLocation.Property("sales_line") });

        if ((creating && !values.ContainsKey("refund_status")) || (values.TryGetValue("refund_status", out var checkRefundStatus) && checkRefundStatus is Value.NullValue)) results.Add(new CheckResult { RuleId = "required", EntityType = "ReturnCredit", Location = ObjectLocation.Property("refund_status") });

        if ((creating && !values.ContainsKey("credit_number")) || (values.TryGetValue("credit_number", out var checkCreditNumber) && checkCreditNumber is Value.NullValue)) results.Add(new CheckResult { RuleId = "required", EntityType = "ReturnCredit", Location = ObjectLocation.Property("credit_number") });
        if (values.TryGetValue("credit_number", out var maxLenCreditNumber) && maxLenCreditNumber.Raw?.ToString()?.Length > 100) results.Add(new CheckResult { RuleId = "max_length", EntityType = "ReturnCredit", Location = ObjectLocation.Property("credit_number"), SystemValue = 100 });

        if ((creating && !values.ContainsKey("credit_date")) || (values.TryGetValue("credit_date", out var checkCreditDate) && checkCreditDate is Value.NullValue)) results.Add(new CheckResult { RuleId = "required", EntityType = "ReturnCredit", Location = ObjectLocation.Property("credit_date") });

        if ((creating && !values.ContainsKey("returned_units")) || (values.TryGetValue("returned_units", out var checkReturnedUnits) && checkReturnedUnits is Value.NullValue)) results.Add(new CheckResult { RuleId = "required", EntityType = "ReturnCredit", Location = ObjectLocation.Property("returned_units") });

        if ((creating && !values.ContainsKey("refund_minor")) || (values.TryGetValue("refund_minor", out var checkRefundMinor) && checkRefundMinor is Value.NullValue)) results.Add(new CheckResult { RuleId = "required", EntityType = "ReturnCredit", Location = ObjectLocation.Property("refund_minor") });

        if ((creating && !values.ContainsKey("recovered_cost_minor")) || (values.TryGetValue("recovered_cost_minor", out var checkRecoveredCostMinor) && checkRecoveredCostMinor is Value.NullValue)) results.Add(new CheckResult { RuleId = "required", EntityType = "ReturnCredit", Location = ObjectLocation.Property("recovered_cost_minor") });

        if ((creating && !values.ContainsKey("create_time")) || (values.TryGetValue("create_time", out var checkCreateTime) && checkCreateTime is Value.NullValue)) results.Add(new CheckResult { RuleId = "required", EntityType = "ReturnCredit", Location = ObjectLocation.Property("create_time") });

        if ((creating && !values.ContainsKey("update_time")) || (values.TryGetValue("update_time", out var checkUpdateTime) && checkUpdateTime is Value.NullValue)) results.Add(new CheckResult { RuleId = "required", EntityType = "ReturnCredit", Location = ObjectLocation.Property("update_time") });


        return results;
    }
}

// Passive generated manifest. EnsureSchemaAsync remains an explicit application action.
public static class GeneratedRuntimeModule
{
    public static RuntimeModule Module { get; } = new RuntimeModule(new[]
    {
       "RetailGroup",
       "SalesRegion",
       "RetailStore",
       "MemberAccount",
       "ProductCategory",
       "StockItem",
       "SalesChannel",
       "OrderStatus",
       "SalesOrder",
       "SalesLine",
       "RefundStatus",
       "ReturnCredit"
    }, new Dictionary<string, IEntityChecker>
    {
       ["RetailGroup"] = new RetailGroupChecker(),
       ["SalesRegion"] = new SalesRegionChecker(),
       ["RetailStore"] = new RetailStoreChecker(),
       ["MemberAccount"] = new MemberAccountChecker(),
       ["ProductCategory"] = new ProductCategoryChecker(),
       ["StockItem"] = new StockItemChecker(),
       ["SalesChannel"] = new SalesChannelChecker(),
       ["OrderStatus"] = new OrderStatusChecker(),
       ["SalesOrder"] = new SalesOrderChecker(),
       ["SalesLine"] = new SalesLineChecker(),
       ["RefundStatus"] = new RefundStatusChecker(),
       ["ReturnCredit"] = new ReturnCreditChecker()
    }, new Dictionary<string, Record>
    {
       ["RetailGroup"] = new Record {
            ["id"] = new Value.I64Value(0),
            ["name"] = new Value.TextValue(""),
            ["create_time"] = new Value.TimestampValue(0),
            ["update_time"] = new Value.TimestampValue(0),
            ["version"] = new Value.I64Value(0)
        },
       ["SalesRegion"] = new Record {
            ["id"] = new Value.I64Value(0),
            ["retail_group"] = new Value.I64Value(0),
            ["region_code"] = new Value.TextValue(""),
            ["name"] = new Value.TextValue(""),
            ["create_time"] = new Value.TimestampValue(0),
            ["update_time"] = new Value.TimestampValue(0),
            ["version"] = new Value.I64Value(0)
        },
       ["RetailStore"] = new Record {
            ["id"] = new Value.I64Value(0),
            ["sales_region"] = new Value.I64Value(0),
            ["store_code"] = new Value.TextValue(""),
            ["name"] = new Value.TextValue(""),
            ["floor_sqm"] = new Value.I64Value(0),
            ["create_time"] = new Value.TimestampValue(0),
            ["update_time"] = new Value.TimestampValue(0),
            ["version"] = new Value.I64Value(0)
        },
       ["MemberAccount"] = new Record {
            ["id"] = new Value.I64Value(0),
            ["retail_group"] = new Value.I64Value(0),
            ["member_code"] = new Value.TextValue(""),
            ["create_time"] = new Value.TimestampValue(0),
            ["update_time"] = new Value.TimestampValue(0),
            ["version"] = new Value.I64Value(0)
        },
       ["ProductCategory"] = new Record {
            ["id"] = new Value.I64Value(0),
            ["retail_group"] = new Value.I64Value(0),
            ["name"] = new Value.TextValue(""),
            ["category_code"] = new Value.TextValue(""),
            ["create_time"] = new Value.TimestampValue(0),
            ["update_time"] = new Value.TimestampValue(0),
            ["version"] = new Value.I64Value(0)
        },
       ["StockItem"] = new Record {
            ["id"] = new Value.I64Value(0),
            ["product_category"] = new Value.I64Value(0),
            ["sku_code"] = new Value.TextValue(""),
            ["name"] = new Value.TextValue(""),
            ["create_time"] = new Value.TimestampValue(0),
            ["update_time"] = new Value.TimestampValue(0),
            ["version"] = new Value.I64Value(0)
        },
       ["SalesChannel"] = new Record {
            ["retail_group"] = new Value.I64Value(0),
            ["id"] = new Value.I64Value(0),
            ["name"] = new Value.TextValue(""),
            ["code"] = new Value.TextValue(""),
            ["color"] = new Value.TextValue(""),
            ["display_order"] = new Value.DecimalValue(0),
            ["progress"] = new Value.DecimalValue(0),
            ["version"] = new Value.I64Value(0)
        },
       ["OrderStatus"] = new Record {
            ["retail_group"] = new Value.I64Value(0),
            ["id"] = new Value.I64Value(0),
            ["name"] = new Value.TextValue(""),
            ["code"] = new Value.TextValue(""),
            ["color"] = new Value.TextValue(""),
            ["display_order"] = new Value.DecimalValue(0),
            ["progress"] = new Value.DecimalValue(0),
            ["version"] = new Value.I64Value(0)
        },
       ["SalesOrder"] = new Record {
            ["id"] = new Value.I64Value(0),
            ["retail_store"] = new Value.I64Value(0),
            ["member_account"] = new Value.I64Value(0),
            ["sales_channel"] = new Value.I64Value(0),
            ["order_status"] = new Value.I64Value(0),
            ["order_number"] = new Value.TextValue(""),
            ["business_date"] = new Value.DateValue(DateTime.UnixEpoch),
            ["currency_code"] = new Value.TextValue(""),
            ["total_minor"] = new Value.I64Value(0),
            ["cost_minor"] = new Value.I64Value(0),
            ["create_time"] = new Value.TimestampValue(0),
            ["update_time"] = new Value.TimestampValue(0),
            ["version"] = new Value.I64Value(0)
        },
       ["SalesLine"] = new Record {
            ["id"] = new Value.I64Value(0),
            ["sales_order"] = new Value.I64Value(0),
            ["stock_item"] = new Value.I64Value(0),
            ["quantity"] = new Value.I64Value(0),
            ["unit_price_minor"] = new Value.I64Value(0),
            ["discount_minor"] = new Value.I64Value(0),
            ["line_amount_minor"] = new Value.I64Value(0),
            ["unit_cost_minor"] = new Value.I64Value(0),
            ["create_time"] = new Value.TimestampValue(0),
            ["update_time"] = new Value.TimestampValue(0),
            ["version"] = new Value.I64Value(0)
        },
       ["RefundStatus"] = new Record {
            ["retail_group"] = new Value.I64Value(0),
            ["id"] = new Value.I64Value(0),
            ["name"] = new Value.TextValue(""),
            ["code"] = new Value.TextValue(""),
            ["color"] = new Value.TextValue(""),
            ["display_order"] = new Value.DecimalValue(0),
            ["progress"] = new Value.DecimalValue(0),
            ["version"] = new Value.I64Value(0)
        },
       ["ReturnCredit"] = new Record {
            ["id"] = new Value.I64Value(0),
            ["sales_line"] = new Value.I64Value(0),
            ["refund_status"] = new Value.I64Value(0),
            ["credit_number"] = new Value.TextValue(""),
            ["credit_date"] = new Value.DateValue(DateTime.UnixEpoch),
            ["returned_units"] = new Value.I64Value(0),
            ["refund_minor"] = new Value.I64Value(0),
            ["recovered_cost_minor"] = new Value.I64Value(0),
            ["create_time"] = new Value.TimestampValue(0),
            ["update_time"] = new Value.TimestampValue(0),
            ["version"] = new Value.I64Value(0)
        }
    }, new Dictionary<string, IReadOnlyDictionary<string, bool>>
    {
       ["RetailGroup"] = new Dictionary<string, bool> {
           ["id"] = true,
           ["name"] = true,
           ["create_time"] = true,
           ["update_time"] = true,
           ["version"] = true
        },
       ["SalesRegion"] = new Dictionary<string, bool> {
           ["id"] = true,
           ["retail_group"] = true,
           ["region_code"] = true,
           ["name"] = true,
           ["create_time"] = true,
           ["update_time"] = true,
           ["version"] = true
        },
       ["RetailStore"] = new Dictionary<string, bool> {
           ["id"] = true,
           ["sales_region"] = true,
           ["store_code"] = true,
           ["name"] = true,
           ["floor_sqm"] = true,
           ["create_time"] = true,
           ["update_time"] = true,
           ["version"] = true
        },
       ["MemberAccount"] = new Dictionary<string, bool> {
           ["id"] = true,
           ["retail_group"] = true,
           ["member_code"] = true,
           ["create_time"] = true,
           ["update_time"] = true,
           ["version"] = true
        },
       ["ProductCategory"] = new Dictionary<string, bool> {
           ["id"] = true,
           ["retail_group"] = true,
           ["name"] = true,
           ["category_code"] = true,
           ["create_time"] = true,
           ["update_time"] = true,
           ["version"] = true
        },
       ["StockItem"] = new Dictionary<string, bool> {
           ["id"] = true,
           ["product_category"] = true,
           ["sku_code"] = true,
           ["name"] = true,
           ["create_time"] = true,
           ["update_time"] = true,
           ["version"] = true
        },
       ["SalesChannel"] = new Dictionary<string, bool> {
           ["retail_group"] = true,
           ["id"] = true,
           ["name"] = true,
           ["code"] = true,
           ["color"] = true,
           ["display_order"] = true,
           ["progress"] = true,
           ["version"] = true
        },
       ["OrderStatus"] = new Dictionary<string, bool> {
           ["retail_group"] = true,
           ["id"] = true,
           ["name"] = true,
           ["code"] = true,
           ["color"] = true,
           ["display_order"] = true,
           ["progress"] = true,
           ["version"] = true
        },
       ["SalesOrder"] = new Dictionary<string, bool> {
           ["id"] = true,
           ["retail_store"] = true,
           ["member_account"] = true,
           ["sales_channel"] = true,
           ["order_status"] = true,
           ["order_number"] = true,
           ["business_date"] = true,
           ["currency_code"] = true,
           ["total_minor"] = true,
           ["cost_minor"] = true,
           ["create_time"] = true,
           ["update_time"] = true,
           ["version"] = true
        },
       ["SalesLine"] = new Dictionary<string, bool> {
           ["id"] = true,
           ["sales_order"] = true,
           ["stock_item"] = true,
           ["quantity"] = true,
           ["unit_price_minor"] = true,
           ["discount_minor"] = true,
           ["line_amount_minor"] = true,
           ["unit_cost_minor"] = true,
           ["create_time"] = true,
           ["update_time"] = true,
           ["version"] = true
        },
       ["RefundStatus"] = new Dictionary<string, bool> {
           ["retail_group"] = true,
           ["id"] = true,
           ["name"] = true,
           ["code"] = true,
           ["color"] = true,
           ["display_order"] = true,
           ["progress"] = true,
           ["version"] = true
        },
       ["ReturnCredit"] = new Dictionary<string, bool> {
           ["id"] = true,
           ["sales_line"] = true,
           ["refund_status"] = true,
           ["credit_number"] = true,
           ["credit_date"] = true,
           ["returned_units"] = true,
           ["refund_minor"] = true,
           ["recovered_cost_minor"] = true,
           ["create_time"] = true,
           ["update_time"] = true,
           ["version"] = true
        }
    }, new Dictionary<string, IReadOnlyList<RelationDescriptor>>
    {
       ["RetailGroup"] = new List<RelationDescriptor> {
            RelationDescriptor.New("SalesRegionList", "SalesRegion").LocalKey("id").ForeignKey("retail_group").Many(),
            RelationDescriptor.New("MemberAccountList", "MemberAccount").LocalKey("id").ForeignKey("retail_group").Many(),
            RelationDescriptor.New("ProductCategoryList", "ProductCategory").LocalKey("id").ForeignKey("retail_group").Many(),
            RelationDescriptor.New("SalesChannelList", "SalesChannel").LocalKey("id").ForeignKey("retail_group").Many(),
            RelationDescriptor.New("OrderStatusList", "OrderStatus").LocalKey("id").ForeignKey("retail_group").Many(),
            RelationDescriptor.New("RefundStatusList", "RefundStatus").LocalKey("id").ForeignKey("retail_group").Many()
        },
       ["SalesRegion"] = new List<RelationDescriptor> {
            RelationDescriptor.New("RetailGroup", "RetailGroup").LocalKey("retail_group").ForeignKey("id"),
            RelationDescriptor.New("RetailStoreList", "RetailStore").LocalKey("id").ForeignKey("sales_region").Many()
        },
       ["RetailStore"] = new List<RelationDescriptor> {
            RelationDescriptor.New("SalesRegion", "SalesRegion").LocalKey("sales_region").ForeignKey("id"),
            RelationDescriptor.New("SalesOrderList", "SalesOrder").LocalKey("id").ForeignKey("retail_store").Many()
        },
       ["MemberAccount"] = new List<RelationDescriptor> {
            RelationDescriptor.New("RetailGroup", "RetailGroup").LocalKey("retail_group").ForeignKey("id"),
            RelationDescriptor.New("SalesOrderList", "SalesOrder").LocalKey("id").ForeignKey("member_account").Many()
        },
       ["ProductCategory"] = new List<RelationDescriptor> {
            RelationDescriptor.New("RetailGroup", "RetailGroup").LocalKey("retail_group").ForeignKey("id"),
            RelationDescriptor.New("StockItemList", "StockItem").LocalKey("id").ForeignKey("product_category").Many()
        },
       ["StockItem"] = new List<RelationDescriptor> {
            RelationDescriptor.New("ProductCategory", "ProductCategory").LocalKey("product_category").ForeignKey("id"),
            RelationDescriptor.New("SalesLineList", "SalesLine").LocalKey("id").ForeignKey("stock_item").Many()
        },
       ["SalesChannel"] = new List<RelationDescriptor> {
            RelationDescriptor.New("RetailGroup", "RetailGroup").LocalKey("retail_group").ForeignKey("id"),
            RelationDescriptor.New("SalesOrderList", "SalesOrder").LocalKey("id").ForeignKey("sales_channel").Many()
        },
       ["OrderStatus"] = new List<RelationDescriptor> {
            RelationDescriptor.New("RetailGroup", "RetailGroup").LocalKey("retail_group").ForeignKey("id"),
            RelationDescriptor.New("SalesOrderList", "SalesOrder").LocalKey("id").ForeignKey("order_status").Many()
        },
       ["SalesOrder"] = new List<RelationDescriptor> {
            RelationDescriptor.New("RetailStore", "RetailStore").LocalKey("retail_store").ForeignKey("id"),
            RelationDescriptor.New("MemberAccount", "MemberAccount").LocalKey("member_account").ForeignKey("id"),
            RelationDescriptor.New("SalesChannel", "SalesChannel").LocalKey("sales_channel").ForeignKey("id"),
            RelationDescriptor.New("OrderStatus", "OrderStatus").LocalKey("order_status").ForeignKey("id"),
            RelationDescriptor.New("SalesLineList", "SalesLine").LocalKey("id").ForeignKey("sales_order").Many()
        },
       ["SalesLine"] = new List<RelationDescriptor> {
            RelationDescriptor.New("SalesOrder", "SalesOrder").LocalKey("sales_order").ForeignKey("id"),
            RelationDescriptor.New("StockItem", "StockItem").LocalKey("stock_item").ForeignKey("id"),
            RelationDescriptor.New("ReturnCreditList", "ReturnCredit").LocalKey("id").ForeignKey("sales_line").Many()
        },
       ["RefundStatus"] = new List<RelationDescriptor> {
            RelationDescriptor.New("RetailGroup", "RetailGroup").LocalKey("retail_group").ForeignKey("id"),
            RelationDescriptor.New("ReturnCreditList", "ReturnCredit").LocalKey("id").ForeignKey("refund_status").Many()
        },
       ["ReturnCredit"] = new List<RelationDescriptor> {
            RelationDescriptor.New("SalesLine", "SalesLine").LocalKey("sales_line").ForeignKey("id"),
            RelationDescriptor.New("RefundStatus", "RefundStatus").LocalKey("refund_status").ForeignKey("id")
        }
    }, new Dictionary<string, string>
    {
       ["RetailGroup"] = "retail_group_data",
       ["SalesRegion"] = "sales_region_data",
       ["RetailStore"] = "retail_store_data",
       ["MemberAccount"] = "member_account_data",
       ["ProductCategory"] = "product_category_data",
       ["StockItem"] = "stock_item_data",
       ["SalesChannel"] = "sales_channel_data",
       ["OrderStatus"] = "order_status_data",
       ["SalesOrder"] = "sales_order_data",
       ["SalesLine"] = "sales_line_data",
       ["RefundStatus"] = "refund_status_data",
       ["ReturnCredit"] = "return_credit_data"
    }, integer32Fields: new Dictionary<string, IReadOnlyList<string>>
    {
       ["RetailGroup"] = new List<string> {
        },
       ["SalesRegion"] = new List<string> {
        },
       ["RetailStore"] = new List<string> {
            "floor_sqm",

        },
       ["MemberAccount"] = new List<string> {
        },
       ["ProductCategory"] = new List<string> {
        },
       ["StockItem"] = new List<string> {
        },
       ["SalesChannel"] = new List<string> {
        },
       ["OrderStatus"] = new List<string> {
        },
       ["SalesOrder"] = new List<string> {
            "total_minor",
            "cost_minor",

        },
       ["SalesLine"] = new List<string> {
            "quantity",
            "unit_price_minor",
            "discount_minor",
            "line_amount_minor",
            "unit_cost_minor",

        },
       ["RefundStatus"] = new List<string> {
        },
       ["ReturnCredit"] = new List<string> {
            "returned_units",
            "refund_minor",
            "recovered_cost_minor",

        }
    }).ContextField("RetailGroup", "create_time", create: "now").ContextField("RetailGroup", "update_time", create: "now", update: "now").ContextField("SalesRegion", "create_time", create: "now").ContextField("SalesRegion", "update_time", create: "now", update: "now").ContextField("RetailStore", "create_time", create: "now").ContextField("RetailStore", "update_time", create: "now", update: "now").ContextField("MemberAccount", "create_time", create: "now").ContextField("MemberAccount", "update_time", create: "now", update: "now").ContextField("ProductCategory", "create_time", create: "now").ContextField("ProductCategory", "update_time", create: "now", update: "now").ContextField("StockItem", "create_time", create: "now").ContextField("StockItem", "update_time", create: "now", update: "now").ContextField("SalesOrder", "create_time", create: "now").ContextField("SalesOrder", "update_time", create: "now", update: "now").ContextField("SalesLine", "create_time", create: "now").ContextField("SalesLine", "update_time", create: "now", update: "now").ContextField("ReturnCredit", "create_time", create: "now").ContextField("ReturnCredit", "update_time", create: "now", update: "now").WireEntity(WireFields.CreateMetadata("RetailGroup", ["id", "name", "create_time", "update_time", "version"], profile: JsonFieldNamingProfiles.Parse("camelCase"), aliases: new Dictionary<string, IReadOnlyList<string>> { ["id"] = ["id"], ["name"] = ["name"], ["create_time"] = ["create_time"], ["update_time"] = ["update_time"], ["version"] = ["version"] })).WireEntity(WireFields.CreateMetadata("SalesRegion", ["id", "retail_group", "region_code", "name", "create_time", "update_time", "version"], profile: JsonFieldNamingProfiles.Parse("camelCase"), aliases: new Dictionary<string, IReadOnlyList<string>> { ["id"] = ["id"], ["retail_group"] = ["retail_group"], ["region_code"] = ["region_code"], ["name"] = ["name"], ["create_time"] = ["create_time"], ["update_time"] = ["update_time"], ["version"] = ["version"] })).WireEntity(WireFields.CreateMetadata("RetailStore", ["id", "sales_region", "store_code", "name", "floor_sqm", "create_time", "update_time", "version"], profile: JsonFieldNamingProfiles.Parse("camelCase"), aliases: new Dictionary<string, IReadOnlyList<string>> { ["id"] = ["id"], ["sales_region"] = ["sales_region"], ["store_code"] = ["store_code"], ["name"] = ["name"], ["floor_sqm"] = ["floor_sqm"], ["create_time"] = ["create_time"], ["update_time"] = ["update_time"], ["version"] = ["version"] })).WireEntity(WireFields.CreateMetadata("MemberAccount", ["id", "retail_group", "member_code", "create_time", "update_time", "version"], profile: JsonFieldNamingProfiles.Parse("camelCase"), aliases: new Dictionary<string, IReadOnlyList<string>> { ["id"] = ["id"], ["retail_group"] = ["retail_group"], ["member_code"] = ["member_code"], ["create_time"] = ["create_time"], ["update_time"] = ["update_time"], ["version"] = ["version"] })).WireEntity(WireFields.CreateMetadata("ProductCategory", ["id", "retail_group", "name", "category_code", "create_time", "update_time", "version"], profile: JsonFieldNamingProfiles.Parse("camelCase"), aliases: new Dictionary<string, IReadOnlyList<string>> { ["id"] = ["id"], ["retail_group"] = ["retail_group"], ["name"] = ["name"], ["category_code"] = ["category_code"], ["create_time"] = ["create_time"], ["update_time"] = ["update_time"], ["version"] = ["version"] })).WireEntity(WireFields.CreateMetadata("StockItem", ["id", "product_category", "sku_code", "name", "create_time", "update_time", "version"], profile: JsonFieldNamingProfiles.Parse("camelCase"), aliases: new Dictionary<string, IReadOnlyList<string>> { ["id"] = ["id"], ["product_category"] = ["product_category"], ["sku_code"] = ["sku_code"], ["name"] = ["name"], ["create_time"] = ["create_time"], ["update_time"] = ["update_time"], ["version"] = ["version"] })).WireEntity(WireFields.CreateMetadata("SalesChannel", ["retail_group", "id", "name", "code", "color", "display_order", "progress", "version"], profile: JsonFieldNamingProfiles.Parse("camelCase"), aliases: new Dictionary<string, IReadOnlyList<string>> { ["retail_group"] = ["retail_group"], ["id"] = ["id"], ["name"] = ["name"], ["code"] = ["code"], ["color"] = ["color"], ["display_order"] = ["display_order"], ["progress"] = ["progress"], ["version"] = ["version"] })).WireEntity(WireFields.CreateMetadata("OrderStatus", ["retail_group", "id", "name", "code", "color", "display_order", "progress", "version"], profile: JsonFieldNamingProfiles.Parse("camelCase"), aliases: new Dictionary<string, IReadOnlyList<string>> { ["retail_group"] = ["retail_group"], ["id"] = ["id"], ["name"] = ["name"], ["code"] = ["code"], ["color"] = ["color"], ["display_order"] = ["display_order"], ["progress"] = ["progress"], ["version"] = ["version"] })).WireEntity(WireFields.CreateMetadata("SalesOrder", ["id", "retail_store", "member_account", "sales_channel", "order_status", "order_number", "business_date", "currency_code", "total_minor", "cost_minor", "create_time", "update_time", "version"], profile: JsonFieldNamingProfiles.Parse("camelCase"), aliases: new Dictionary<string, IReadOnlyList<string>> { ["id"] = ["id"], ["retail_store"] = ["retail_store"], ["member_account"] = ["member_account"], ["sales_channel"] = ["sales_channel"], ["order_status"] = ["order_status"], ["order_number"] = ["order_number"], ["business_date"] = ["business_date"], ["currency_code"] = ["currency_code"], ["total_minor"] = ["total_minor"], ["cost_minor"] = ["cost_minor"], ["create_time"] = ["create_time"], ["update_time"] = ["update_time"], ["version"] = ["version"] })).WireEntity(WireFields.CreateMetadata("SalesLine", ["id", "sales_order", "stock_item", "quantity", "unit_price_minor", "discount_minor", "line_amount_minor", "unit_cost_minor", "create_time", "update_time", "version"], profile: JsonFieldNamingProfiles.Parse("camelCase"), aliases: new Dictionary<string, IReadOnlyList<string>> { ["id"] = ["id"], ["sales_order"] = ["sales_order"], ["stock_item"] = ["stock_item"], ["quantity"] = ["quantity"], ["unit_price_minor"] = ["unit_price_minor"], ["discount_minor"] = ["discount_minor"], ["line_amount_minor"] = ["line_amount_minor"], ["unit_cost_minor"] = ["unit_cost_minor"], ["create_time"] = ["create_time"], ["update_time"] = ["update_time"], ["version"] = ["version"] })).WireEntity(WireFields.CreateMetadata("RefundStatus", ["retail_group", "id", "name", "code", "color", "display_order", "progress", "version"], profile: JsonFieldNamingProfiles.Parse("camelCase"), aliases: new Dictionary<string, IReadOnlyList<string>> { ["retail_group"] = ["retail_group"], ["id"] = ["id"], ["name"] = ["name"], ["code"] = ["code"], ["color"] = ["color"], ["display_order"] = ["display_order"], ["progress"] = ["progress"], ["version"] = ["version"] })).WireEntity(WireFields.CreateMetadata("ReturnCredit", ["id", "sales_line", "refund_status", "credit_number", "credit_date", "returned_units", "refund_minor", "recovered_cost_minor", "create_time", "update_time", "version"], profile: JsonFieldNamingProfiles.Parse("camelCase"), aliases: new Dictionary<string, IReadOnlyList<string>> { ["id"] = ["id"], ["sales_line"] = ["sales_line"], ["refund_status"] = ["refund_status"], ["credit_number"] = ["credit_number"], ["credit_date"] = ["credit_date"], ["returned_units"] = ["returned_units"], ["refund_minor"] = ["refund_minor"], ["recovered_cost_minor"] = ["recovered_cost_minor"], ["create_time"] = ["create_time"], ["update_time"] = ["update_time"], ["version"] = ["version"] })).CheckerPresentation(CheckerPresentationModel.FromJson("{\"schema\":\"teaql.checker-model/v1\",\"revision\":\"sha256:6b0a3c5861f021904a5f426b0fc5ddc65ca7b5c2ad340b452a03f9500211aab9\",\"entities\":{\"MemberAccount\":{\"labels\":{\"en\":\"Member Account\"},\"fields\":[{\"name\":\"create_time\",\"labels\":{\"en\":\"create time\"},\"aliases\":[\"CreateTime\",\"createTime\"]},{\"name\":\"id\",\"labels\":{\"en\":\"id\"},\"aliases\":[\"Id\"]},{\"name\":\"member_code\",\"labels\":{\"en\":\"member code\"},\"aliases\":[\"MemberCode\",\"memberCode\"]},{\"name\":\"retail_group\",\"targetType\":\"RetailGroup\",\"labels\":{\"en\":\"Retail Group\"},\"aliases\":[\"RetailGroup\",\"retailGroup\"]},{\"name\":\"sales_order_list\",\"targetType\":\"SalesOrder\",\"labels\":{\"en\":\"Sales Order\"},\"aliases\":[\"SalesOrderList\",\"salesOrderList\"]},{\"name\":\"update_time\",\"labels\":{\"en\":\"update time\"},\"aliases\":[\"UpdateTime\",\"updateTime\"]},{\"name\":\"version\",\"labels\":{\"en\":\"version\"},\"aliases\":[\"Version\"]}]},\"OrderStatus\":{\"labels\":{\"en\":\"Order Status\"},\"fields\":[{\"name\":\"code\",\"labels\":{\"en\":\"code\"},\"aliases\":[\"Code\"]},{\"name\":\"color\",\"labels\":{\"en\":\"color\"},\"aliases\":[\"Color\"]},{\"name\":\"display_order\",\"labels\":{\"en\":\"display order\"},\"aliases\":[\"DisplayOrder\",\"displayOrder\"]},{\"name\":\"id\",\"labels\":{\"en\":\"id\"},\"aliases\":[\"Id\"]},{\"name\":\"name\",\"labels\":{\"en\":\"name\"},\"aliases\":[\"Name\"]},{\"name\":\"progress\",\"labels\":{\"en\":\"progress\"},\"aliases\":[\"Progress\"]},{\"name\":\"retail_group\",\"targetType\":\"RetailGroup\",\"labels\":{\"en\":\"Retail Group\"},\"aliases\":[\"RetailGroup\",\"retailGroup\"]},{\"name\":\"sales_order_list\",\"targetType\":\"SalesOrder\",\"labels\":{\"en\":\"Sales Order\"},\"aliases\":[\"SalesOrderList\",\"salesOrderList\"]},{\"name\":\"version\",\"labels\":{\"en\":\"version\"},\"aliases\":[\"Version\"]}]},\"ProductCategory\":{\"labels\":{\"en\":\"Product Category\"},\"fields\":[{\"name\":\"category_code\",\"labels\":{\"en\":\"category code\"},\"aliases\":[\"CategoryCode\",\"categoryCode\"]},{\"name\":\"create_time\",\"labels\":{\"en\":\"create time\"},\"aliases\":[\"CreateTime\",\"createTime\"]},{\"name\":\"id\",\"labels\":{\"en\":\"id\"},\"aliases\":[\"Id\"]},{\"name\":\"name\",\"labels\":{\"en\":\"name\"},\"aliases\":[\"Name\"]},{\"name\":\"retail_group\",\"targetType\":\"RetailGroup\",\"labels\":{\"en\":\"Retail Group\"},\"aliases\":[\"RetailGroup\",\"retailGroup\"]},{\"name\":\"stock_item_list\",\"targetType\":\"StockItem\",\"labels\":{\"en\":\"Stock Item\"},\"aliases\":[\"StockItemList\",\"stockItemList\"]},{\"name\":\"update_time\",\"labels\":{\"en\":\"update time\"},\"aliases\":[\"UpdateTime\",\"updateTime\"]},{\"name\":\"version\",\"labels\":{\"en\":\"version\"},\"aliases\":[\"Version\"]}]},\"RefundStatus\":{\"labels\":{\"en\":\"Refund Status\"},\"fields\":[{\"name\":\"code\",\"labels\":{\"en\":\"code\"},\"aliases\":[\"Code\"]},{\"name\":\"color\",\"labels\":{\"en\":\"color\"},\"aliases\":[\"Color\"]},{\"name\":\"display_order\",\"labels\":{\"en\":\"display order\"},\"aliases\":[\"DisplayOrder\",\"displayOrder\"]},{\"name\":\"id\",\"labels\":{\"en\":\"id\"},\"aliases\":[\"Id\"]},{\"name\":\"name\",\"labels\":{\"en\":\"name\"},\"aliases\":[\"Name\"]},{\"name\":\"progress\",\"labels\":{\"en\":\"progress\"},\"aliases\":[\"Progress\"]},{\"name\":\"retail_group\",\"targetType\":\"RetailGroup\",\"labels\":{\"en\":\"Retail Group\"},\"aliases\":[\"RetailGroup\",\"retailGroup\"]},{\"name\":\"return_credit_list\",\"targetType\":\"ReturnCredit\",\"labels\":{\"en\":\"Return Credit\"},\"aliases\":[\"ReturnCreditList\",\"returnCreditList\"]},{\"name\":\"version\",\"labels\":{\"en\":\"version\"},\"aliases\":[\"Version\"]}]},\"RetailGroup\":{\"labels\":{\"en\":\"Retail Group\"},\"fields\":[{\"name\":\"create_time\",\"labels\":{\"en\":\"create time\"},\"aliases\":[\"CreateTime\",\"createTime\"]},{\"name\":\"id\",\"labels\":{\"en\":\"id\"},\"aliases\":[\"Id\"]},{\"name\":\"member_account_list\",\"targetType\":\"MemberAccount\",\"labels\":{\"en\":\"Member Account\"},\"aliases\":[\"MemberAccountList\",\"memberAccountList\"]},{\"name\":\"name\",\"labels\":{\"en\":\"name\"},\"aliases\":[\"Name\"]},{\"name\":\"order_status_list\",\"targetType\":\"OrderStatus\",\"labels\":{\"en\":\"Order Status\"},\"aliases\":[\"OrderStatusList\",\"orderStatusList\"]},{\"name\":\"product_category_list\",\"targetType\":\"ProductCategory\",\"labels\":{\"en\":\"Product Category\"},\"aliases\":[\"ProductCategoryList\",\"productCategoryList\"]},{\"name\":\"refund_status_list\",\"targetType\":\"RefundStatus\",\"labels\":{\"en\":\"Refund Status\"},\"aliases\":[\"RefundStatusList\",\"refundStatusList\"]},{\"name\":\"sales_channel_list\",\"targetType\":\"SalesChannel\",\"labels\":{\"en\":\"Sales Channel\"},\"aliases\":[\"SalesChannelList\",\"salesChannelList\"]},{\"name\":\"sales_region_list\",\"targetType\":\"SalesRegion\",\"labels\":{\"en\":\"Sales Region\"},\"aliases\":[\"SalesRegionList\",\"salesRegionList\"]},{\"name\":\"update_time\",\"labels\":{\"en\":\"update time\"},\"aliases\":[\"UpdateTime\",\"updateTime\"]},{\"name\":\"version\",\"labels\":{\"en\":\"version\"},\"aliases\":[\"Version\"]}]},\"RetailStore\":{\"labels\":{\"en\":\"Retail Store\"},\"fields\":[{\"name\":\"create_time\",\"labels\":{\"en\":\"create time\"},\"aliases\":[\"CreateTime\",\"createTime\"]},{\"name\":\"floor_sqm\",\"labels\":{\"en\":\"floor sqm\"},\"aliases\":[\"FloorSqm\",\"floorSqm\"]},{\"name\":\"id\",\"labels\":{\"en\":\"id\"},\"aliases\":[\"Id\"]},{\"name\":\"name\",\"labels\":{\"en\":\"name\"},\"aliases\":[\"Name\"]},{\"name\":\"sales_order_list\",\"targetType\":\"SalesOrder\",\"labels\":{\"en\":\"Sales Order\"},\"aliases\":[\"SalesOrderList\",\"salesOrderList\"]},{\"name\":\"sales_region\",\"targetType\":\"SalesRegion\",\"labels\":{\"en\":\"Sales Region\"},\"aliases\":[\"SalesRegion\",\"salesRegion\"]},{\"name\":\"store_code\",\"labels\":{\"en\":\"store code\"},\"aliases\":[\"StoreCode\",\"storeCode\"]},{\"name\":\"update_time\",\"labels\":{\"en\":\"update time\"},\"aliases\":[\"UpdateTime\",\"updateTime\"]},{\"name\":\"version\",\"labels\":{\"en\":\"version\"},\"aliases\":[\"Version\"]}]},\"ReturnCredit\":{\"labels\":{\"en\":\"Return Credit\"},\"fields\":[{\"name\":\"create_time\",\"labels\":{\"en\":\"create time\"},\"aliases\":[\"CreateTime\",\"createTime\"]},{\"name\":\"credit_date\",\"labels\":{\"en\":\"credit date\"},\"aliases\":[\"CreditDate\",\"creditDate\"]},{\"name\":\"credit_number\",\"labels\":{\"en\":\"credit number\"},\"aliases\":[\"CreditNumber\",\"creditNumber\"]},{\"name\":\"id\",\"labels\":{\"en\":\"id\"},\"aliases\":[\"Id\"]},{\"name\":\"recovered_cost_minor\",\"labels\":{\"en\":\"recovered cost minor\"},\"aliases\":[\"RecoveredCostMinor\",\"recoveredCostMinor\"]},{\"name\":\"refund_minor\",\"labels\":{\"en\":\"refund minor\"},\"aliases\":[\"RefundMinor\",\"refundMinor\"]},{\"name\":\"refund_status\",\"targetType\":\"RefundStatus\",\"labels\":{\"en\":\"Refund Status\"},\"aliases\":[\"RefundStatus\",\"refundStatus\"]},{\"name\":\"returned_units\",\"labels\":{\"en\":\"returned units\"},\"aliases\":[\"ReturnedUnits\",\"returnedUnits\"]},{\"name\":\"sales_line\",\"targetType\":\"SalesLine\",\"labels\":{\"en\":\"Sales Line\"},\"aliases\":[\"SalesLine\",\"salesLine\"]},{\"name\":\"update_time\",\"labels\":{\"en\":\"update time\"},\"aliases\":[\"UpdateTime\",\"updateTime\"]},{\"name\":\"version\",\"labels\":{\"en\":\"version\"},\"aliases\":[\"Version\"]}]},\"SalesChannel\":{\"labels\":{\"en\":\"Sales Channel\"},\"fields\":[{\"name\":\"code\",\"labels\":{\"en\":\"code\"},\"aliases\":[\"Code\"]},{\"name\":\"color\",\"labels\":{\"en\":\"color\"},\"aliases\":[\"Color\"]},{\"name\":\"display_order\",\"labels\":{\"en\":\"display order\"},\"aliases\":[\"DisplayOrder\",\"displayOrder\"]},{\"name\":\"id\",\"labels\":{\"en\":\"id\"},\"aliases\":[\"Id\"]},{\"name\":\"name\",\"labels\":{\"en\":\"name\"},\"aliases\":[\"Name\"]},{\"name\":\"progress\",\"labels\":{\"en\":\"progress\"},\"aliases\":[\"Progress\"]},{\"name\":\"retail_group\",\"targetType\":\"RetailGroup\",\"labels\":{\"en\":\"Retail Group\"},\"aliases\":[\"RetailGroup\",\"retailGroup\"]},{\"name\":\"sales_order_list\",\"targetType\":\"SalesOrder\",\"labels\":{\"en\":\"Sales Order\"},\"aliases\":[\"SalesOrderList\",\"salesOrderList\"]},{\"name\":\"version\",\"labels\":{\"en\":\"version\"},\"aliases\":[\"Version\"]}]},\"SalesLine\":{\"labels\":{\"en\":\"Sales Line\"},\"fields\":[{\"name\":\"create_time\",\"labels\":{\"en\":\"create time\"},\"aliases\":[\"CreateTime\",\"createTime\"]},{\"name\":\"discount_minor\",\"labels\":{\"en\":\"discount minor\"},\"aliases\":[\"DiscountMinor\",\"discountMinor\"]},{\"name\":\"id\",\"labels\":{\"en\":\"id\"},\"aliases\":[\"Id\"]},{\"name\":\"line_amount_minor\",\"labels\":{\"en\":\"line amount minor\"},\"aliases\":[\"LineAmountMinor\",\"lineAmountMinor\"]},{\"name\":\"quantity\",\"labels\":{\"en\":\"quantity\"},\"aliases\":[\"Quantity\"]},{\"name\":\"return_credit_list\",\"targetType\":\"ReturnCredit\",\"labels\":{\"en\":\"Return Credit\"},\"aliases\":[\"ReturnCreditList\",\"returnCreditList\"]},{\"name\":\"sales_order\",\"targetType\":\"SalesOrder\",\"labels\":{\"en\":\"Sales Order\"},\"aliases\":[\"SalesOrder\",\"salesOrder\"]},{\"name\":\"stock_item\",\"targetType\":\"StockItem\",\"labels\":{\"en\":\"Stock Item\"},\"aliases\":[\"StockItem\",\"stockItem\"]},{\"name\":\"unit_cost_minor\",\"labels\":{\"en\":\"unit cost minor\"},\"aliases\":[\"UnitCostMinor\",\"unitCostMinor\"]},{\"name\":\"unit_price_minor\",\"labels\":{\"en\":\"unit price minor\"},\"aliases\":[\"UnitPriceMinor\",\"unitPriceMinor\"]},{\"name\":\"update_time\",\"labels\":{\"en\":\"update time\"},\"aliases\":[\"UpdateTime\",\"updateTime\"]},{\"name\":\"version\",\"labels\":{\"en\":\"version\"},\"aliases\":[\"Version\"]}]},\"SalesOrder\":{\"labels\":{\"en\":\"Sales Order\"},\"fields\":[{\"name\":\"business_date\",\"labels\":{\"en\":\"business date\"},\"aliases\":[\"BusinessDate\",\"businessDate\"]},{\"name\":\"cost_minor\",\"labels\":{\"en\":\"cost minor\"},\"aliases\":[\"CostMinor\",\"costMinor\"]},{\"name\":\"create_time\",\"labels\":{\"en\":\"create time\"},\"aliases\":[\"CreateTime\",\"createTime\"]},{\"name\":\"currency_code\",\"labels\":{\"en\":\"currency code\"},\"aliases\":[\"CurrencyCode\",\"currencyCode\"]},{\"name\":\"id\",\"labels\":{\"en\":\"id\"},\"aliases\":[\"Id\"]},{\"name\":\"member_account\",\"targetType\":\"MemberAccount\",\"labels\":{\"en\":\"Member Account\"},\"aliases\":[\"MemberAccount\",\"memberAccount\"]},{\"name\":\"order_number\",\"labels\":{\"en\":\"order number\"},\"aliases\":[\"OrderNumber\",\"orderNumber\"]},{\"name\":\"order_status\",\"targetType\":\"OrderStatus\",\"labels\":{\"en\":\"Order Status\"},\"aliases\":[\"OrderStatus\",\"orderStatus\"]},{\"name\":\"retail_store\",\"targetType\":\"RetailStore\",\"labels\":{\"en\":\"Retail Store\"},\"aliases\":[\"RetailStore\",\"retailStore\"]},{\"name\":\"sales_channel\",\"targetType\":\"SalesChannel\",\"labels\":{\"en\":\"Sales Channel\"},\"aliases\":[\"SalesChannel\",\"salesChannel\"]},{\"name\":\"sales_line_list\",\"targetType\":\"SalesLine\",\"labels\":{\"en\":\"Sales Line\"},\"aliases\":[\"SalesLineList\",\"salesLineList\"]},{\"name\":\"total_minor\",\"labels\":{\"en\":\"total minor\"},\"aliases\":[\"TotalMinor\",\"totalMinor\"]},{\"name\":\"update_time\",\"labels\":{\"en\":\"update time\"},\"aliases\":[\"UpdateTime\",\"updateTime\"]},{\"name\":\"version\",\"labels\":{\"en\":\"version\"},\"aliases\":[\"Version\"]}]},\"SalesRegion\":{\"labels\":{\"en\":\"Sales Region\"},\"fields\":[{\"name\":\"create_time\",\"labels\":{\"en\":\"create time\"},\"aliases\":[\"CreateTime\",\"createTime\"]},{\"name\":\"id\",\"labels\":{\"en\":\"id\"},\"aliases\":[\"Id\"]},{\"name\":\"name\",\"labels\":{\"en\":\"name\"},\"aliases\":[\"Name\"]},{\"name\":\"region_code\",\"labels\":{\"en\":\"region code\"},\"aliases\":[\"RegionCode\",\"regionCode\"]},{\"name\":\"retail_group\",\"targetType\":\"RetailGroup\",\"labels\":{\"en\":\"Retail Group\"},\"aliases\":[\"RetailGroup\",\"retailGroup\"]},{\"name\":\"retail_store_list\",\"targetType\":\"RetailStore\",\"labels\":{\"en\":\"Retail Store\"},\"aliases\":[\"RetailStoreList\",\"retailStoreList\"]},{\"name\":\"update_time\",\"labels\":{\"en\":\"update time\"},\"aliases\":[\"UpdateTime\",\"updateTime\"]},{\"name\":\"version\",\"labels\":{\"en\":\"version\"},\"aliases\":[\"Version\"]}]},\"StockItem\":{\"labels\":{\"en\":\"Stock Item\"},\"fields\":[{\"name\":\"create_time\",\"labels\":{\"en\":\"create time\"},\"aliases\":[\"CreateTime\",\"createTime\"]},{\"name\":\"id\",\"labels\":{\"en\":\"id\"},\"aliases\":[\"Id\"]},{\"name\":\"name\",\"labels\":{\"en\":\"name\"},\"aliases\":[\"Name\"]},{\"name\":\"product_category\",\"targetType\":\"ProductCategory\",\"labels\":{\"en\":\"Product Category\"},\"aliases\":[\"ProductCategory\",\"productCategory\"]},{\"name\":\"sales_line_list\",\"targetType\":\"SalesLine\",\"labels\":{\"en\":\"Sales Line\"},\"aliases\":[\"SalesLineList\",\"salesLineList\"]},{\"name\":\"sku_code\",\"labels\":{\"en\":\"sku code\"},\"aliases\":[\"SkuCode\",\"skuCode\"]},{\"name\":\"update_time\",\"labels\":{\"en\":\"update time\"},\"aliases\":[\"UpdateTime\",\"updateTime\"]},{\"name\":\"version\",\"labels\":{\"en\":\"version\"},\"aliases\":[\"Version\"]}]}}}")).GeneratedBootstrap(EnsureGeneratedBootstrapAsync);

    private static async Task EnsureGeneratedBootstrapAsync(UserContext context)
    {
        Exception? lastError = null;
        for (var attempt = 0; attempt < 5; attempt++)
        {
            try { await EnsureGeneratedBootstrapOnceAsync(context); return; }
            catch (Exception error) { lastError = error; if (attempt < 4) await Task.Delay((attempt + 1) * 10); }
        }
        throw lastError!;
    }

    private static async Task EnsureGeneratedBootstrapOnceAsync(UserContext context)
    {
        {
            using var bootstrapScope = context.EnterGeneratedBootstrap("RetailGroup", 1);
        var domainRoot = await Q.RetailGroups().WithIdIs(1).Comment("what: locate generated Domain Root").Purpose("why: idempotent runtime bootstrap").ExecuteForOneAsync(context);
        if (domainRoot == null)
        {
            var created = Generated.Models.RetailGroup.TeaqlNewWithFixedId(1);
            created.UpdateName("Summit Retail");
            try { domainRoot = await created.AuditAs("create generated Domain Root RetailGroup").SaveAsync(context); }
            catch { domainRoot = await Q.RetailGroups().WithIdIs(1).Comment("what: recover concurrent Domain Root bootstrap").Purpose("why: make bootstrap idempotent").ExecuteForOneAsync(context); if (domainRoot == null) throw; }
        }
        var constantSalesChannel1001 = await Q.SalesChannels().WithIdIs(1001).Comment("what: locate generated constant").Purpose("why: idempotent runtime bootstrap").ExecuteForOneAsync(context);
        if (constantSalesChannel1001 == null)
        {
            var created = Generated.Models.SalesChannel.TeaqlNewWithFixedId(1001);
            created.UpdateRetailGroup(domainRoot.Id);
            created.UpdateName("Online");
            created.UpdateCode("ONLINE");
            created.UpdateColor("#156A78");
            created.UpdateDisplayOrder(decimal.Parse("1", System.Globalization.CultureInfo.InvariantCulture));
            created.UpdateProgress(decimal.Parse("0", System.Globalization.CultureInfo.InvariantCulture));
            try { constantSalesChannel1001 = await created.AuditAs("create model constant SalesChannel(1001)").SaveAsync(context); }
            catch { constantSalesChannel1001 = await Q.SalesChannels().WithIdIs(1001).Comment("what: recover concurrent constant bootstrap").Purpose("why: make bootstrap idempotent").ExecuteForOneAsync(context); if (constantSalesChannel1001 == null) throw; }
        }
        else
        {
            var changed = false;
            if (!object.Equals(constantSalesChannel1001.RetailGroup, domainRoot.Id))
            {
                constantSalesChannel1001.UpdateRetailGroup(domainRoot.Id);
                changed = true;
            }
            if (!object.Equals(constantSalesChannel1001.Name, "Online"))
            {
                constantSalesChannel1001.UpdateName("Online");
                changed = true;
            }
            if (!object.Equals(constantSalesChannel1001.Code, "ONLINE"))
            {
                constantSalesChannel1001.UpdateCode("ONLINE");
                changed = true;
            }
            if (!object.Equals(constantSalesChannel1001.Color, "#156A78"))
            {
                constantSalesChannel1001.UpdateColor("#156A78");
                changed = true;
            }
            if (!object.Equals(constantSalesChannel1001.DisplayOrder, decimal.Parse("1", System.Globalization.CultureInfo.InvariantCulture)))
            {
                constantSalesChannel1001.UpdateDisplayOrder(decimal.Parse("1", System.Globalization.CultureInfo.InvariantCulture));
                changed = true;
            }
            if (!object.Equals(constantSalesChannel1001.Progress, decimal.Parse("0", System.Globalization.CultureInfo.InvariantCulture)))
            {
                constantSalesChannel1001.UpdateProgress(decimal.Parse("0", System.Globalization.CultureInfo.InvariantCulture));
                changed = true;
            }
            if (changed) constantSalesChannel1001 = await constantSalesChannel1001.AuditAs("reconcile model constant SalesChannel(1001)").SaveAsync(context);
        }
        var constantSalesChannel1002 = await Q.SalesChannels().WithIdIs(1002).Comment("what: locate generated constant").Purpose("why: idempotent runtime bootstrap").ExecuteForOneAsync(context);
        if (constantSalesChannel1002 == null)
        {
            var created = Generated.Models.SalesChannel.TeaqlNewWithFixedId(1002);
            created.UpdateRetailGroup(domainRoot.Id);
            created.UpdateName("Counter");
            created.UpdateCode("COUNTER");
            created.UpdateColor("#B75F28");
            created.UpdateDisplayOrder(decimal.Parse("2", System.Globalization.CultureInfo.InvariantCulture));
            created.UpdateProgress(decimal.Parse("0", System.Globalization.CultureInfo.InvariantCulture));
            try { constantSalesChannel1002 = await created.AuditAs("create model constant SalesChannel(1002)").SaveAsync(context); }
            catch { constantSalesChannel1002 = await Q.SalesChannels().WithIdIs(1002).Comment("what: recover concurrent constant bootstrap").Purpose("why: make bootstrap idempotent").ExecuteForOneAsync(context); if (constantSalesChannel1002 == null) throw; }
        }
        else
        {
            var changed = false;
            if (!object.Equals(constantSalesChannel1002.RetailGroup, domainRoot.Id))
            {
                constantSalesChannel1002.UpdateRetailGroup(domainRoot.Id);
                changed = true;
            }
            if (!object.Equals(constantSalesChannel1002.Name, "Counter"))
            {
                constantSalesChannel1002.UpdateName("Counter");
                changed = true;
            }
            if (!object.Equals(constantSalesChannel1002.Code, "COUNTER"))
            {
                constantSalesChannel1002.UpdateCode("COUNTER");
                changed = true;
            }
            if (!object.Equals(constantSalesChannel1002.Color, "#B75F28"))
            {
                constantSalesChannel1002.UpdateColor("#B75F28");
                changed = true;
            }
            if (!object.Equals(constantSalesChannel1002.DisplayOrder, decimal.Parse("2", System.Globalization.CultureInfo.InvariantCulture)))
            {
                constantSalesChannel1002.UpdateDisplayOrder(decimal.Parse("2", System.Globalization.CultureInfo.InvariantCulture));
                changed = true;
            }
            if (!object.Equals(constantSalesChannel1002.Progress, decimal.Parse("0", System.Globalization.CultureInfo.InvariantCulture)))
            {
                constantSalesChannel1002.UpdateProgress(decimal.Parse("0", System.Globalization.CultureInfo.InvariantCulture));
                changed = true;
            }
            if (changed) constantSalesChannel1002 = await constantSalesChannel1002.AuditAs("reconcile model constant SalesChannel(1002)").SaveAsync(context);
        }
        var constantOrderStatus1001 = await Q.OrderStatuses().WithIdIs(1001).Comment("what: locate generated constant").Purpose("why: idempotent runtime bootstrap").ExecuteForOneAsync(context);
        if (constantOrderStatus1001 == null)
        {
            var created = Generated.Models.OrderStatus.TeaqlNewWithFixedId(1001);
            created.UpdateRetailGroup(domainRoot.Id);
            created.UpdateName("Draft");
            created.UpdateCode("DRAFT");
            created.UpdateColor("#687386");
            created.UpdateDisplayOrder(decimal.Parse("1", System.Globalization.CultureInfo.InvariantCulture));
            created.UpdateProgress(decimal.Parse("0", System.Globalization.CultureInfo.InvariantCulture));
            try { constantOrderStatus1001 = await created.AuditAs("create model constant OrderStatus(1001)").SaveAsync(context); }
            catch { constantOrderStatus1001 = await Q.OrderStatuses().WithIdIs(1001).Comment("what: recover concurrent constant bootstrap").Purpose("why: make bootstrap idempotent").ExecuteForOneAsync(context); if (constantOrderStatus1001 == null) throw; }
        }
        else
        {
            var changed = false;
            if (!object.Equals(constantOrderStatus1001.RetailGroup, domainRoot.Id))
            {
                constantOrderStatus1001.UpdateRetailGroup(domainRoot.Id);
                changed = true;
            }
            if (!object.Equals(constantOrderStatus1001.Name, "Draft"))
            {
                constantOrderStatus1001.UpdateName("Draft");
                changed = true;
            }
            if (!object.Equals(constantOrderStatus1001.Code, "DRAFT"))
            {
                constantOrderStatus1001.UpdateCode("DRAFT");
                changed = true;
            }
            if (!object.Equals(constantOrderStatus1001.Color, "#687386"))
            {
                constantOrderStatus1001.UpdateColor("#687386");
                changed = true;
            }
            if (!object.Equals(constantOrderStatus1001.DisplayOrder, decimal.Parse("1", System.Globalization.CultureInfo.InvariantCulture)))
            {
                constantOrderStatus1001.UpdateDisplayOrder(decimal.Parse("1", System.Globalization.CultureInfo.InvariantCulture));
                changed = true;
            }
            if (!object.Equals(constantOrderStatus1001.Progress, decimal.Parse("0", System.Globalization.CultureInfo.InvariantCulture)))
            {
                constantOrderStatus1001.UpdateProgress(decimal.Parse("0", System.Globalization.CultureInfo.InvariantCulture));
                changed = true;
            }
            if (changed) constantOrderStatus1001 = await constantOrderStatus1001.AuditAs("reconcile model constant OrderStatus(1001)").SaveAsync(context);
        }
        var constantOrderStatus1002 = await Q.OrderStatuses().WithIdIs(1002).Comment("what: locate generated constant").Purpose("why: idempotent runtime bootstrap").ExecuteForOneAsync(context);
        if (constantOrderStatus1002 == null)
        {
            var created = Generated.Models.OrderStatus.TeaqlNewWithFixedId(1002);
            created.UpdateRetailGroup(domainRoot.Id);
            created.UpdateName("Confirmed");
            created.UpdateCode("CONFIRMED");
            created.UpdateColor("#415DC5");
            created.UpdateDisplayOrder(decimal.Parse("2", System.Globalization.CultureInfo.InvariantCulture));
            created.UpdateProgress(decimal.Parse("50", System.Globalization.CultureInfo.InvariantCulture));
            try { constantOrderStatus1002 = await created.AuditAs("create model constant OrderStatus(1002)").SaveAsync(context); }
            catch { constantOrderStatus1002 = await Q.OrderStatuses().WithIdIs(1002).Comment("what: recover concurrent constant bootstrap").Purpose("why: make bootstrap idempotent").ExecuteForOneAsync(context); if (constantOrderStatus1002 == null) throw; }
        }
        else
        {
            var changed = false;
            if (!object.Equals(constantOrderStatus1002.RetailGroup, domainRoot.Id))
            {
                constantOrderStatus1002.UpdateRetailGroup(domainRoot.Id);
                changed = true;
            }
            if (!object.Equals(constantOrderStatus1002.Name, "Confirmed"))
            {
                constantOrderStatus1002.UpdateName("Confirmed");
                changed = true;
            }
            if (!object.Equals(constantOrderStatus1002.Code, "CONFIRMED"))
            {
                constantOrderStatus1002.UpdateCode("CONFIRMED");
                changed = true;
            }
            if (!object.Equals(constantOrderStatus1002.Color, "#415DC5"))
            {
                constantOrderStatus1002.UpdateColor("#415DC5");
                changed = true;
            }
            if (!object.Equals(constantOrderStatus1002.DisplayOrder, decimal.Parse("2", System.Globalization.CultureInfo.InvariantCulture)))
            {
                constantOrderStatus1002.UpdateDisplayOrder(decimal.Parse("2", System.Globalization.CultureInfo.InvariantCulture));
                changed = true;
            }
            if (!object.Equals(constantOrderStatus1002.Progress, decimal.Parse("50", System.Globalization.CultureInfo.InvariantCulture)))
            {
                constantOrderStatus1002.UpdateProgress(decimal.Parse("50", System.Globalization.CultureInfo.InvariantCulture));
                changed = true;
            }
            if (changed) constantOrderStatus1002 = await constantOrderStatus1002.AuditAs("reconcile model constant OrderStatus(1002)").SaveAsync(context);
        }
        var constantOrderStatus1003 = await Q.OrderStatuses().WithIdIs(1003).Comment("what: locate generated constant").Purpose("why: idempotent runtime bootstrap").ExecuteForOneAsync(context);
        if (constantOrderStatus1003 == null)
        {
            var created = Generated.Models.OrderStatus.TeaqlNewWithFixedId(1003);
            created.UpdateRetailGroup(domainRoot.Id);
            created.UpdateName("Paid");
            created.UpdateCode("PAID");
            created.UpdateColor("#11744E");
            created.UpdateDisplayOrder(decimal.Parse("3", System.Globalization.CultureInfo.InvariantCulture));
            created.UpdateProgress(decimal.Parse("100", System.Globalization.CultureInfo.InvariantCulture));
            try { constantOrderStatus1003 = await created.AuditAs("create model constant OrderStatus(1003)").SaveAsync(context); }
            catch { constantOrderStatus1003 = await Q.OrderStatuses().WithIdIs(1003).Comment("what: recover concurrent constant bootstrap").Purpose("why: make bootstrap idempotent").ExecuteForOneAsync(context); if (constantOrderStatus1003 == null) throw; }
        }
        else
        {
            var changed = false;
            if (!object.Equals(constantOrderStatus1003.RetailGroup, domainRoot.Id))
            {
                constantOrderStatus1003.UpdateRetailGroup(domainRoot.Id);
                changed = true;
            }
            if (!object.Equals(constantOrderStatus1003.Name, "Paid"))
            {
                constantOrderStatus1003.UpdateName("Paid");
                changed = true;
            }
            if (!object.Equals(constantOrderStatus1003.Code, "PAID"))
            {
                constantOrderStatus1003.UpdateCode("PAID");
                changed = true;
            }
            if (!object.Equals(constantOrderStatus1003.Color, "#11744E"))
            {
                constantOrderStatus1003.UpdateColor("#11744E");
                changed = true;
            }
            if (!object.Equals(constantOrderStatus1003.DisplayOrder, decimal.Parse("3", System.Globalization.CultureInfo.InvariantCulture)))
            {
                constantOrderStatus1003.UpdateDisplayOrder(decimal.Parse("3", System.Globalization.CultureInfo.InvariantCulture));
                changed = true;
            }
            if (!object.Equals(constantOrderStatus1003.Progress, decimal.Parse("100", System.Globalization.CultureInfo.InvariantCulture)))
            {
                constantOrderStatus1003.UpdateProgress(decimal.Parse("100", System.Globalization.CultureInfo.InvariantCulture));
                changed = true;
            }
            if (changed) constantOrderStatus1003 = await constantOrderStatus1003.AuditAs("reconcile model constant OrderStatus(1003)").SaveAsync(context);
        }
        var constantOrderStatus1004 = await Q.OrderStatuses().WithIdIs(1004).Comment("what: locate generated constant").Purpose("why: idempotent runtime bootstrap").ExecuteForOneAsync(context);
        if (constantOrderStatus1004 == null)
        {
            var created = Generated.Models.OrderStatus.TeaqlNewWithFixedId(1004);
            created.UpdateRetailGroup(domainRoot.Id);
            created.UpdateName("Cancelled");
            created.UpdateCode("CANCELLED");
            created.UpdateColor("#A04B36");
            created.UpdateDisplayOrder(decimal.Parse("4", System.Globalization.CultureInfo.InvariantCulture));
            created.UpdateProgress(decimal.Parse("0", System.Globalization.CultureInfo.InvariantCulture));
            try { constantOrderStatus1004 = await created.AuditAs("create model constant OrderStatus(1004)").SaveAsync(context); }
            catch { constantOrderStatus1004 = await Q.OrderStatuses().WithIdIs(1004).Comment("what: recover concurrent constant bootstrap").Purpose("why: make bootstrap idempotent").ExecuteForOneAsync(context); if (constantOrderStatus1004 == null) throw; }
        }
        else
        {
            var changed = false;
            if (!object.Equals(constantOrderStatus1004.RetailGroup, domainRoot.Id))
            {
                constantOrderStatus1004.UpdateRetailGroup(domainRoot.Id);
                changed = true;
            }
            if (!object.Equals(constantOrderStatus1004.Name, "Cancelled"))
            {
                constantOrderStatus1004.UpdateName("Cancelled");
                changed = true;
            }
            if (!object.Equals(constantOrderStatus1004.Code, "CANCELLED"))
            {
                constantOrderStatus1004.UpdateCode("CANCELLED");
                changed = true;
            }
            if (!object.Equals(constantOrderStatus1004.Color, "#A04B36"))
            {
                constantOrderStatus1004.UpdateColor("#A04B36");
                changed = true;
            }
            if (!object.Equals(constantOrderStatus1004.DisplayOrder, decimal.Parse("4", System.Globalization.CultureInfo.InvariantCulture)))
            {
                constantOrderStatus1004.UpdateDisplayOrder(decimal.Parse("4", System.Globalization.CultureInfo.InvariantCulture));
                changed = true;
            }
            if (!object.Equals(constantOrderStatus1004.Progress, decimal.Parse("0", System.Globalization.CultureInfo.InvariantCulture)))
            {
                constantOrderStatus1004.UpdateProgress(decimal.Parse("0", System.Globalization.CultureInfo.InvariantCulture));
                changed = true;
            }
            if (changed) constantOrderStatus1004 = await constantOrderStatus1004.AuditAs("reconcile model constant OrderStatus(1004)").SaveAsync(context);
        }
        var constantRefundStatus1001 = await Q.RefundStatuses().WithIdIs(1001).Comment("what: locate generated constant").Purpose("why: idempotent runtime bootstrap").ExecuteForOneAsync(context);
        if (constantRefundStatus1001 == null)
        {
            var created = Generated.Models.RefundStatus.TeaqlNewWithFixedId(1001);
            created.UpdateRetailGroup(domainRoot.Id);
            created.UpdateName("Requested");
            created.UpdateCode("REQUESTED");
            created.UpdateColor("#687386");
            created.UpdateDisplayOrder(decimal.Parse("1", System.Globalization.CultureInfo.InvariantCulture));
            created.UpdateProgress(decimal.Parse("0", System.Globalization.CultureInfo.InvariantCulture));
            try { constantRefundStatus1001 = await created.AuditAs("create model constant RefundStatus(1001)").SaveAsync(context); }
            catch { constantRefundStatus1001 = await Q.RefundStatuses().WithIdIs(1001).Comment("what: recover concurrent constant bootstrap").Purpose("why: make bootstrap idempotent").ExecuteForOneAsync(context); if (constantRefundStatus1001 == null) throw; }
        }
        else
        {
            var changed = false;
            if (!object.Equals(constantRefundStatus1001.RetailGroup, domainRoot.Id))
            {
                constantRefundStatus1001.UpdateRetailGroup(domainRoot.Id);
                changed = true;
            }
            if (!object.Equals(constantRefundStatus1001.Name, "Requested"))
            {
                constantRefundStatus1001.UpdateName("Requested");
                changed = true;
            }
            if (!object.Equals(constantRefundStatus1001.Code, "REQUESTED"))
            {
                constantRefundStatus1001.UpdateCode("REQUESTED");
                changed = true;
            }
            if (!object.Equals(constantRefundStatus1001.Color, "#687386"))
            {
                constantRefundStatus1001.UpdateColor("#687386");
                changed = true;
            }
            if (!object.Equals(constantRefundStatus1001.DisplayOrder, decimal.Parse("1", System.Globalization.CultureInfo.InvariantCulture)))
            {
                constantRefundStatus1001.UpdateDisplayOrder(decimal.Parse("1", System.Globalization.CultureInfo.InvariantCulture));
                changed = true;
            }
            if (!object.Equals(constantRefundStatus1001.Progress, decimal.Parse("0", System.Globalization.CultureInfo.InvariantCulture)))
            {
                constantRefundStatus1001.UpdateProgress(decimal.Parse("0", System.Globalization.CultureInfo.InvariantCulture));
                changed = true;
            }
            if (changed) constantRefundStatus1001 = await constantRefundStatus1001.AuditAs("reconcile model constant RefundStatus(1001)").SaveAsync(context);
        }
        var constantRefundStatus1002 = await Q.RefundStatuses().WithIdIs(1002).Comment("what: locate generated constant").Purpose("why: idempotent runtime bootstrap").ExecuteForOneAsync(context);
        if (constantRefundStatus1002 == null)
        {
            var created = Generated.Models.RefundStatus.TeaqlNewWithFixedId(1002);
            created.UpdateRetailGroup(domainRoot.Id);
            created.UpdateName("Settled");
            created.UpdateCode("SETTLED");
            created.UpdateColor("#11744E");
            created.UpdateDisplayOrder(decimal.Parse("2", System.Globalization.CultureInfo.InvariantCulture));
            created.UpdateProgress(decimal.Parse("100", System.Globalization.CultureInfo.InvariantCulture));
            try { constantRefundStatus1002 = await created.AuditAs("create model constant RefundStatus(1002)").SaveAsync(context); }
            catch { constantRefundStatus1002 = await Q.RefundStatuses().WithIdIs(1002).Comment("what: recover concurrent constant bootstrap").Purpose("why: make bootstrap idempotent").ExecuteForOneAsync(context); if (constantRefundStatus1002 == null) throw; }
        }
        else
        {
            var changed = false;
            if (!object.Equals(constantRefundStatus1002.RetailGroup, domainRoot.Id))
            {
                constantRefundStatus1002.UpdateRetailGroup(domainRoot.Id);
                changed = true;
            }
            if (!object.Equals(constantRefundStatus1002.Name, "Settled"))
            {
                constantRefundStatus1002.UpdateName("Settled");
                changed = true;
            }
            if (!object.Equals(constantRefundStatus1002.Code, "SETTLED"))
            {
                constantRefundStatus1002.UpdateCode("SETTLED");
                changed = true;
            }
            if (!object.Equals(constantRefundStatus1002.Color, "#11744E"))
            {
                constantRefundStatus1002.UpdateColor("#11744E");
                changed = true;
            }
            if (!object.Equals(constantRefundStatus1002.DisplayOrder, decimal.Parse("2", System.Globalization.CultureInfo.InvariantCulture)))
            {
                constantRefundStatus1002.UpdateDisplayOrder(decimal.Parse("2", System.Globalization.CultureInfo.InvariantCulture));
                changed = true;
            }
            if (!object.Equals(constantRefundStatus1002.Progress, decimal.Parse("100", System.Globalization.CultureInfo.InvariantCulture)))
            {
                constantRefundStatus1002.UpdateProgress(decimal.Parse("100", System.Globalization.CultureInfo.InvariantCulture));
                changed = true;
            }
            if (changed) constantRefundStatus1002 = await constantRefundStatus1002.AuditAs("reconcile model constant RefundStatus(1002)").SaveAsync(context);
        }
        var constantRefundStatus1003 = await Q.RefundStatuses().WithIdIs(1003).Comment("what: locate generated constant").Purpose("why: idempotent runtime bootstrap").ExecuteForOneAsync(context);
        if (constantRefundStatus1003 == null)
        {
            var created = Generated.Models.RefundStatus.TeaqlNewWithFixedId(1003);
            created.UpdateRetailGroup(domainRoot.Id);
            created.UpdateName("Rejected");
            created.UpdateCode("REJECTED");
            created.UpdateColor("#A04B36");
            created.UpdateDisplayOrder(decimal.Parse("3", System.Globalization.CultureInfo.InvariantCulture));
            created.UpdateProgress(decimal.Parse("0", System.Globalization.CultureInfo.InvariantCulture));
            try { constantRefundStatus1003 = await created.AuditAs("create model constant RefundStatus(1003)").SaveAsync(context); }
            catch { constantRefundStatus1003 = await Q.RefundStatuses().WithIdIs(1003).Comment("what: recover concurrent constant bootstrap").Purpose("why: make bootstrap idempotent").ExecuteForOneAsync(context); if (constantRefundStatus1003 == null) throw; }
        }
        else
        {
            var changed = false;
            if (!object.Equals(constantRefundStatus1003.RetailGroup, domainRoot.Id))
            {
                constantRefundStatus1003.UpdateRetailGroup(domainRoot.Id);
                changed = true;
            }
            if (!object.Equals(constantRefundStatus1003.Name, "Rejected"))
            {
                constantRefundStatus1003.UpdateName("Rejected");
                changed = true;
            }
            if (!object.Equals(constantRefundStatus1003.Code, "REJECTED"))
            {
                constantRefundStatus1003.UpdateCode("REJECTED");
                changed = true;
            }
            if (!object.Equals(constantRefundStatus1003.Color, "#A04B36"))
            {
                constantRefundStatus1003.UpdateColor("#A04B36");
                changed = true;
            }
            if (!object.Equals(constantRefundStatus1003.DisplayOrder, decimal.Parse("3", System.Globalization.CultureInfo.InvariantCulture)))
            {
                constantRefundStatus1003.UpdateDisplayOrder(decimal.Parse("3", System.Globalization.CultureInfo.InvariantCulture));
                changed = true;
            }
            if (!object.Equals(constantRefundStatus1003.Progress, decimal.Parse("0", System.Globalization.CultureInfo.InvariantCulture)))
            {
                constantRefundStatus1003.UpdateProgress(decimal.Parse("0", System.Globalization.CultureInfo.InvariantCulture));
                changed = true;
            }
            if (changed) constantRefundStatus1003 = await constantRefundStatus1003.AuditAs("reconcile model constant RefundStatus(1003)").SaveAsync(context);
        }
        }
        context.WithActiveRoot("RetailGroup", 1);
    }


    static GeneratedRuntimeModule()
    {
        Module.Entity(Module.Metadata.GetEntity("RetailGroup")!.AuditMaskFields(new List<string> {  }));
        Module.Entity(Module.Metadata.GetEntity("SalesRegion")!.AuditMaskFields(new List<string> {  }));
        Module.Entity(Module.Metadata.GetEntity("RetailStore")!.AuditMaskFields(new List<string> {  }));
        Module.Entity(Module.Metadata.GetEntity("MemberAccount")!.AuditMaskFields(new List<string> { "member_code" }));
        Module.Entity(Module.Metadata.GetEntity("ProductCategory")!.AuditMaskFields(new List<string> {  }));
        Module.Entity(Module.Metadata.GetEntity("StockItem")!.AuditMaskFields(new List<string> {  }));
        Module.Entity(Module.Metadata.GetEntity("SalesChannel")!.AuditMaskFields(new List<string> {  }));
        Module.Entity(Module.Metadata.GetEntity("OrderStatus")!.AuditMaskFields(new List<string> {  }));
        Module.Entity(Module.Metadata.GetEntity("SalesOrder")!.AuditMaskFields(new List<string> {  }));
        Module.Entity(Module.Metadata.GetEntity("SalesLine")!.AuditMaskFields(new List<string> {  }));
        Module.Entity(Module.Metadata.GetEntity("RefundStatus")!.AuditMaskFields(new List<string> {  }));
        Module.Entity(Module.Metadata.GetEntity("ReturnCredit")!.AuditMaskFields(new List<string> {  }));
    }
}