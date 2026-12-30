using System;
using System.Collections.Generic;
using TeaQL.Runtime;

namespace Generated
{
    public sealed class ValueExpression<T>
    {
        private readonly T _value;
        private readonly bool _hasValue;
        private readonly TeaQLNotLoadedException? _notLoaded;

        public bool HasValue
        {
            get
            {
                if (_notLoaded != null) throw _notLoaded.Terminal("HasValue");
                return _hasValue;
            }
        }

        public ValueExpression(T value, bool hasValue = true, TeaQLNotLoadedException? notLoaded = null)
        {
            _value = value;
            _hasValue = hasValue;
            _notLoaded = notLoaded;
        }

        public T Eval()
        {
            if (_notLoaded != null) throw _notLoaded.Terminal("Eval()");
            return _value;
        }

        public T OrIfNull(T fallback)
        {
            if (_notLoaded != null) throw _notLoaded.Terminal("OrIfNull(<fallback>)");
            var value = _value;
            return _hasValue && value is not null ? value : fallback;
        }

        public static ValueExpression<T> Missing() => new(default!, false);
        public static ValueExpression<T> NotLoaded(TeaQLNotLoadedException error) => new(default!, false, error);
    }

    public sealed class RetailGroupExpression
    {
        private readonly Generated.Models.RetailGroup? _value;
        private readonly string _root;
        private readonly ExpressionPath _path;
        private readonly TeaQLNotLoadedException? _notLoaded;

        public RetailGroupExpression(
            Generated.Models.RetailGroup? value,
            string root = "RetailGroup(null)",
            ExpressionPath? path = null,
            TeaQLNotLoadedException? notLoaded = null)
        {
            _value = value;
            _root = root;
            _path = path ?? ExpressionPath.Root("E.RetailGroup(<root>)", JsonFieldNamingProfiles.Parse("camelCase"));
            _notLoaded = notLoaded;
        }

        public Generated.Models.RetailGroup? Eval()
        {
            if (_notLoaded != null) throw _notLoaded.Terminal("Eval()");
            return _value;
        }

        public ValueExpression<long?> Id()
        {
            var path = _path.Member("id", "Id");
            if (_notLoaded != null) return ValueExpression<long?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<long?>.Missing();
            if (!_value.IsLoaded("Id"))
                return ValueExpression<long?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "id"));
            return new ValueExpression<long?>(_value.Id);
        }

        public ValueExpression<string?> Name()
        {
            var path = _path.Member("name", "Name");
            if (_notLoaded != null) return ValueExpression<string?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<string?>.Missing();
            if (!_value.IsLoaded("Name"))
                return ValueExpression<string?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "name"));
            return new ValueExpression<string?>(_value.Name);
        }

        public ValueExpression<System.DateTime?> CreateTime()
        {
            var path = _path.Member("create_time", "CreateTime");
            if (_notLoaded != null) return ValueExpression<System.DateTime?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<System.DateTime?>.Missing();
            if (!_value.IsLoaded("CreateTime"))
                return ValueExpression<System.DateTime?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "create_time"));
            return new ValueExpression<System.DateTime?>(_value.CreateTime);
        }

        public ValueExpression<System.DateTime?> UpdateTime()
        {
            var path = _path.Member("update_time", "UpdateTime");
            if (_notLoaded != null) return ValueExpression<System.DateTime?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<System.DateTime?>.Missing();
            if (!_value.IsLoaded("UpdateTime"))
                return ValueExpression<System.DateTime?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "update_time"));
            return new ValueExpression<System.DateTime?>(_value.UpdateTime);
        }

        public ValueExpression<long?> Version()
        {
            var path = _path.Member("version", "Version");
            if (_notLoaded != null) return ValueExpression<long?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<long?>.Missing();
            if (!_value.IsLoaded("Version"))
                return ValueExpression<long?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "version"));
            return new ValueExpression<long?>(_value.Version);
        }



        public SalesRegionListExpression SalesRegionList()
        {
            var path = _path.Member("sales_region_list", "SalesRegionList");
            if (_notLoaded != null) return new SalesRegionListExpression(null, _root, path, false, _notLoaded.WithPath(path));
            if (_value is null) return SalesRegionListExpression.Missing(_root, path);
            if (!_value.IsLoaded("SalesRegionList"))
                return new SalesRegionListExpression(null, _root, path, false,
                    new TeaQLNotLoadedException(path.MarkMissing(), "sales_region_list"));
            return new SalesRegionListExpression(_value.SalesRegionList, _root, path);
        }

        public MemberAccountListExpression MemberAccountList()
        {
            var path = _path.Member("member_account_list", "MemberAccountList");
            if (_notLoaded != null) return new MemberAccountListExpression(null, _root, path, false, _notLoaded.WithPath(path));
            if (_value is null) return MemberAccountListExpression.Missing(_root, path);
            if (!_value.IsLoaded("MemberAccountList"))
                return new MemberAccountListExpression(null, _root, path, false,
                    new TeaQLNotLoadedException(path.MarkMissing(), "member_account_list"));
            return new MemberAccountListExpression(_value.MemberAccountList, _root, path);
        }

        public ProductCategoryListExpression ProductCategoryList()
        {
            var path = _path.Member("product_category_list", "ProductCategoryList");
            if (_notLoaded != null) return new ProductCategoryListExpression(null, _root, path, false, _notLoaded.WithPath(path));
            if (_value is null) return ProductCategoryListExpression.Missing(_root, path);
            if (!_value.IsLoaded("ProductCategoryList"))
                return new ProductCategoryListExpression(null, _root, path, false,
                    new TeaQLNotLoadedException(path.MarkMissing(), "product_category_list"));
            return new ProductCategoryListExpression(_value.ProductCategoryList, _root, path);
        }

        public SalesChannelListExpression SalesChannelList()
        {
            var path = _path.Member("sales_channel_list", "SalesChannelList");
            if (_notLoaded != null) return new SalesChannelListExpression(null, _root, path, false, _notLoaded.WithPath(path));
            if (_value is null) return SalesChannelListExpression.Missing(_root, path);
            if (!_value.IsLoaded("SalesChannelList"))
                return new SalesChannelListExpression(null, _root, path, false,
                    new TeaQLNotLoadedException(path.MarkMissing(), "sales_channel_list"));
            return new SalesChannelListExpression(_value.SalesChannelList, _root, path);
        }

        public OrderStatusListExpression OrderStatusList()
        {
            var path = _path.Member("order_status_list", "OrderStatusList");
            if (_notLoaded != null) return new OrderStatusListExpression(null, _root, path, false, _notLoaded.WithPath(path));
            if (_value is null) return OrderStatusListExpression.Missing(_root, path);
            if (!_value.IsLoaded("OrderStatusList"))
                return new OrderStatusListExpression(null, _root, path, false,
                    new TeaQLNotLoadedException(path.MarkMissing(), "order_status_list"));
            return new OrderStatusListExpression(_value.OrderStatusList, _root, path);
        }

        public RefundStatusListExpression RefundStatusList()
        {
            var path = _path.Member("refund_status_list", "RefundStatusList");
            if (_notLoaded != null) return new RefundStatusListExpression(null, _root, path, false, _notLoaded.WithPath(path));
            if (_value is null) return RefundStatusListExpression.Missing(_root, path);
            if (!_value.IsLoaded("RefundStatusList"))
                return new RefundStatusListExpression(null, _root, path, false,
                    new TeaQLNotLoadedException(path.MarkMissing(), "refund_status_list"));
            return new RefundStatusListExpression(_value.RefundStatusList, _root, path);
        }
    }

    public sealed class SalesRegionExpression
    {
        private readonly Generated.Models.SalesRegion? _value;
        private readonly string _root;
        private readonly ExpressionPath _path;
        private readonly TeaQLNotLoadedException? _notLoaded;

        public SalesRegionExpression(
            Generated.Models.SalesRegion? value,
            string root = "SalesRegion(null)",
            ExpressionPath? path = null,
            TeaQLNotLoadedException? notLoaded = null)
        {
            _value = value;
            _root = root;
            _path = path ?? ExpressionPath.Root("E.SalesRegion(<root>)", JsonFieldNamingProfiles.Parse("camelCase"));
            _notLoaded = notLoaded;
        }

        public Generated.Models.SalesRegion? Eval()
        {
            if (_notLoaded != null) throw _notLoaded.Terminal("Eval()");
            return _value;
        }

        public ValueExpression<long?> Id()
        {
            var path = _path.Member("id", "Id");
            if (_notLoaded != null) return ValueExpression<long?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<long?>.Missing();
            if (!_value.IsLoaded("Id"))
                return ValueExpression<long?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "id"));
            return new ValueExpression<long?>(_value.Id);
        }

        public ValueExpression<string?> RegionCode()
        {
            var path = _path.Member("region_code", "RegionCode");
            if (_notLoaded != null) return ValueExpression<string?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<string?>.Missing();
            if (!_value.IsLoaded("RegionCode"))
                return ValueExpression<string?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "region_code"));
            return new ValueExpression<string?>(_value.RegionCode);
        }

        public ValueExpression<string?> Name()
        {
            var path = _path.Member("name", "Name");
            if (_notLoaded != null) return ValueExpression<string?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<string?>.Missing();
            if (!_value.IsLoaded("Name"))
                return ValueExpression<string?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "name"));
            return new ValueExpression<string?>(_value.Name);
        }

        public ValueExpression<System.DateTime?> CreateTime()
        {
            var path = _path.Member("create_time", "CreateTime");
            if (_notLoaded != null) return ValueExpression<System.DateTime?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<System.DateTime?>.Missing();
            if (!_value.IsLoaded("CreateTime"))
                return ValueExpression<System.DateTime?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "create_time"));
            return new ValueExpression<System.DateTime?>(_value.CreateTime);
        }

        public ValueExpression<System.DateTime?> UpdateTime()
        {
            var path = _path.Member("update_time", "UpdateTime");
            if (_notLoaded != null) return ValueExpression<System.DateTime?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<System.DateTime?>.Missing();
            if (!_value.IsLoaded("UpdateTime"))
                return ValueExpression<System.DateTime?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "update_time"));
            return new ValueExpression<System.DateTime?>(_value.UpdateTime);
        }

        public ValueExpression<long?> Version()
        {
            var path = _path.Member("version", "Version");
            if (_notLoaded != null) return ValueExpression<long?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<long?>.Missing();
            if (!_value.IsLoaded("Version"))
                return ValueExpression<long?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "version"));
            return new ValueExpression<long?>(_value.Version);
        }

        public ValueExpression<long?> RetailGroupId()
        {
            var path = _path.Member("retail_group", "RetailGroupId");
            if (_notLoaded != null) return ValueExpression<long?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<long?>.Missing();
            if (!_value.IsLoaded("RetailGroup"))
                return ValueExpression<long?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "retail_group"));
            return new ValueExpression<long?>(_value.RetailGroup);
        }

        public RetailGroupExpression RetailGroup()
        {
            var path = _path.Member("retail_group", "RetailGroup");
            if (_notLoaded != null) return new RetailGroupExpression(null, _root, path, _notLoaded.WithPath(path));
            if (_value is null) return new RetailGroupExpression(null, _root, path);
            if (!_value.IsLoaded("RetailGroup"))
                return new RetailGroupExpression(null, _root, path,
                    new TeaQLNotLoadedException(path.MarkMissing(), "retail_group"));
            if (_value.RetailGroup is null) return new RetailGroupExpression(null, _root, path);
            if (!_value.IsLoaded("RetailGroupEntity") || _value.RetailGroupEntity is null
                || _value.RetailGroupEntity.Id != _value.RetailGroup)
                return new RetailGroupExpression(null, _root, path,
                    new TeaQLNotLoadedException(path.MarkMissing(), "retail_group"));
            return new RetailGroupExpression(_value.RetailGroupEntity, _root, path);
        }

        public RetailStoreListExpression RetailStoreList()
        {
            var path = _path.Member("retail_store_list", "RetailStoreList");
            if (_notLoaded != null) return new RetailStoreListExpression(null, _root, path, false, _notLoaded.WithPath(path));
            if (_value is null) return RetailStoreListExpression.Missing(_root, path);
            if (!_value.IsLoaded("RetailStoreList"))
                return new RetailStoreListExpression(null, _root, path, false,
                    new TeaQLNotLoadedException(path.MarkMissing(), "retail_store_list"));
            return new RetailStoreListExpression(_value.RetailStoreList, _root, path);
        }
    }

    public sealed class RetailStoreExpression
    {
        private readonly Generated.Models.RetailStore? _value;
        private readonly string _root;
        private readonly ExpressionPath _path;
        private readonly TeaQLNotLoadedException? _notLoaded;

        public RetailStoreExpression(
            Generated.Models.RetailStore? value,
            string root = "RetailStore(null)",
            ExpressionPath? path = null,
            TeaQLNotLoadedException? notLoaded = null)
        {
            _value = value;
            _root = root;
            _path = path ?? ExpressionPath.Root("E.RetailStore(<root>)", JsonFieldNamingProfiles.Parse("camelCase"));
            _notLoaded = notLoaded;
        }

        public Generated.Models.RetailStore? Eval()
        {
            if (_notLoaded != null) throw _notLoaded.Terminal("Eval()");
            return _value;
        }

        public ValueExpression<long?> Id()
        {
            var path = _path.Member("id", "Id");
            if (_notLoaded != null) return ValueExpression<long?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<long?>.Missing();
            if (!_value.IsLoaded("Id"))
                return ValueExpression<long?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "id"));
            return new ValueExpression<long?>(_value.Id);
        }

        public ValueExpression<string?> StoreCode()
        {
            var path = _path.Member("store_code", "StoreCode");
            if (_notLoaded != null) return ValueExpression<string?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<string?>.Missing();
            if (!_value.IsLoaded("StoreCode"))
                return ValueExpression<string?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "store_code"));
            return new ValueExpression<string?>(_value.StoreCode);
        }

        public ValueExpression<string?> Name()
        {
            var path = _path.Member("name", "Name");
            if (_notLoaded != null) return ValueExpression<string?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<string?>.Missing();
            if (!_value.IsLoaded("Name"))
                return ValueExpression<string?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "name"));
            return new ValueExpression<string?>(_value.Name);
        }

        public ValueExpression<long?> FloorSqm()
        {
            var path = _path.Member("floor_sqm", "FloorSqm");
            if (_notLoaded != null) return ValueExpression<long?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<long?>.Missing();
            if (!_value.IsLoaded("FloorSqm"))
                return ValueExpression<long?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "floor_sqm"));
            return new ValueExpression<long?>(_value.FloorSqm);
        }

        public ValueExpression<System.DateTime?> CreateTime()
        {
            var path = _path.Member("create_time", "CreateTime");
            if (_notLoaded != null) return ValueExpression<System.DateTime?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<System.DateTime?>.Missing();
            if (!_value.IsLoaded("CreateTime"))
                return ValueExpression<System.DateTime?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "create_time"));
            return new ValueExpression<System.DateTime?>(_value.CreateTime);
        }

        public ValueExpression<System.DateTime?> UpdateTime()
        {
            var path = _path.Member("update_time", "UpdateTime");
            if (_notLoaded != null) return ValueExpression<System.DateTime?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<System.DateTime?>.Missing();
            if (!_value.IsLoaded("UpdateTime"))
                return ValueExpression<System.DateTime?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "update_time"));
            return new ValueExpression<System.DateTime?>(_value.UpdateTime);
        }

        public ValueExpression<long?> Version()
        {
            var path = _path.Member("version", "Version");
            if (_notLoaded != null) return ValueExpression<long?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<long?>.Missing();
            if (!_value.IsLoaded("Version"))
                return ValueExpression<long?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "version"));
            return new ValueExpression<long?>(_value.Version);
        }

        public ValueExpression<long?> SalesRegionId()
        {
            var path = _path.Member("sales_region", "SalesRegionId");
            if (_notLoaded != null) return ValueExpression<long?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<long?>.Missing();
            if (!_value.IsLoaded("SalesRegion"))
                return ValueExpression<long?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "sales_region"));
            return new ValueExpression<long?>(_value.SalesRegion);
        }

        public SalesRegionExpression SalesRegion()
        {
            var path = _path.Member("sales_region", "SalesRegion");
            if (_notLoaded != null) return new SalesRegionExpression(null, _root, path, _notLoaded.WithPath(path));
            if (_value is null) return new SalesRegionExpression(null, _root, path);
            if (!_value.IsLoaded("SalesRegion"))
                return new SalesRegionExpression(null, _root, path,
                    new TeaQLNotLoadedException(path.MarkMissing(), "sales_region"));
            if (_value.SalesRegion is null) return new SalesRegionExpression(null, _root, path);
            if (!_value.IsLoaded("SalesRegionEntity") || _value.SalesRegionEntity is null
                || _value.SalesRegionEntity.Id != _value.SalesRegion)
                return new SalesRegionExpression(null, _root, path,
                    new TeaQLNotLoadedException(path.MarkMissing(), "sales_region"));
            return new SalesRegionExpression(_value.SalesRegionEntity, _root, path);
        }

        public SalesOrderListExpression SalesOrderList()
        {
            var path = _path.Member("sales_order_list", "SalesOrderList");
            if (_notLoaded != null) return new SalesOrderListExpression(null, _root, path, false, _notLoaded.WithPath(path));
            if (_value is null) return SalesOrderListExpression.Missing(_root, path);
            if (!_value.IsLoaded("SalesOrderList"))
                return new SalesOrderListExpression(null, _root, path, false,
                    new TeaQLNotLoadedException(path.MarkMissing(), "sales_order_list"));
            return new SalesOrderListExpression(_value.SalesOrderList, _root, path);
        }
    }

    public sealed class MemberAccountExpression
    {
        private readonly Generated.Models.MemberAccount? _value;
        private readonly string _root;
        private readonly ExpressionPath _path;
        private readonly TeaQLNotLoadedException? _notLoaded;

        public MemberAccountExpression(
            Generated.Models.MemberAccount? value,
            string root = "MemberAccount(null)",
            ExpressionPath? path = null,
            TeaQLNotLoadedException? notLoaded = null)
        {
            _value = value;
            _root = root;
            _path = path ?? ExpressionPath.Root("E.MemberAccount(<root>)", JsonFieldNamingProfiles.Parse("camelCase"));
            _notLoaded = notLoaded;
        }

        public Generated.Models.MemberAccount? Eval()
        {
            if (_notLoaded != null) throw _notLoaded.Terminal("Eval()");
            return _value;
        }

        public ValueExpression<long?> Id()
        {
            var path = _path.Member("id", "Id");
            if (_notLoaded != null) return ValueExpression<long?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<long?>.Missing();
            if (!_value.IsLoaded("Id"))
                return ValueExpression<long?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "id"));
            return new ValueExpression<long?>(_value.Id);
        }

        public ValueExpression<string?> MemberCode()
        {
            var path = _path.Member("member_code", "MemberCode");
            if (_notLoaded != null) return ValueExpression<string?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<string?>.Missing();
            if (!_value.IsLoaded("MemberCode"))
                return ValueExpression<string?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "member_code"));
            return new ValueExpression<string?>(_value.MemberCode);
        }

        public ValueExpression<System.DateTime?> CreateTime()
        {
            var path = _path.Member("create_time", "CreateTime");
            if (_notLoaded != null) return ValueExpression<System.DateTime?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<System.DateTime?>.Missing();
            if (!_value.IsLoaded("CreateTime"))
                return ValueExpression<System.DateTime?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "create_time"));
            return new ValueExpression<System.DateTime?>(_value.CreateTime);
        }

        public ValueExpression<System.DateTime?> UpdateTime()
        {
            var path = _path.Member("update_time", "UpdateTime");
            if (_notLoaded != null) return ValueExpression<System.DateTime?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<System.DateTime?>.Missing();
            if (!_value.IsLoaded("UpdateTime"))
                return ValueExpression<System.DateTime?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "update_time"));
            return new ValueExpression<System.DateTime?>(_value.UpdateTime);
        }

        public ValueExpression<long?> Version()
        {
            var path = _path.Member("version", "Version");
            if (_notLoaded != null) return ValueExpression<long?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<long?>.Missing();
            if (!_value.IsLoaded("Version"))
                return ValueExpression<long?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "version"));
            return new ValueExpression<long?>(_value.Version);
        }

        public ValueExpression<long?> RetailGroupId()
        {
            var path = _path.Member("retail_group", "RetailGroupId");
            if (_notLoaded != null) return ValueExpression<long?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<long?>.Missing();
            if (!_value.IsLoaded("RetailGroup"))
                return ValueExpression<long?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "retail_group"));
            return new ValueExpression<long?>(_value.RetailGroup);
        }

        public RetailGroupExpression RetailGroup()
        {
            var path = _path.Member("retail_group", "RetailGroup");
            if (_notLoaded != null) return new RetailGroupExpression(null, _root, path, _notLoaded.WithPath(path));
            if (_value is null) return new RetailGroupExpression(null, _root, path);
            if (!_value.IsLoaded("RetailGroup"))
                return new RetailGroupExpression(null, _root, path,
                    new TeaQLNotLoadedException(path.MarkMissing(), "retail_group"));
            if (_value.RetailGroup is null) return new RetailGroupExpression(null, _root, path);
            if (!_value.IsLoaded("RetailGroupEntity") || _value.RetailGroupEntity is null
                || _value.RetailGroupEntity.Id != _value.RetailGroup)
                return new RetailGroupExpression(null, _root, path,
                    new TeaQLNotLoadedException(path.MarkMissing(), "retail_group"));
            return new RetailGroupExpression(_value.RetailGroupEntity, _root, path);
        }

        public SalesOrderListExpression SalesOrderList()
        {
            var path = _path.Member("sales_order_list", "SalesOrderList");
            if (_notLoaded != null) return new SalesOrderListExpression(null, _root, path, false, _notLoaded.WithPath(path));
            if (_value is null) return SalesOrderListExpression.Missing(_root, path);
            if (!_value.IsLoaded("SalesOrderList"))
                return new SalesOrderListExpression(null, _root, path, false,
                    new TeaQLNotLoadedException(path.MarkMissing(), "sales_order_list"));
            return new SalesOrderListExpression(_value.SalesOrderList, _root, path);
        }
    }

    public sealed class ProductCategoryExpression
    {
        private readonly Generated.Models.ProductCategory? _value;
        private readonly string _root;
        private readonly ExpressionPath _path;
        private readonly TeaQLNotLoadedException? _notLoaded;

        public ProductCategoryExpression(
            Generated.Models.ProductCategory? value,
            string root = "ProductCategory(null)",
            ExpressionPath? path = null,
            TeaQLNotLoadedException? notLoaded = null)
        {
            _value = value;
            _root = root;
            _path = path ?? ExpressionPath.Root("E.ProductCategory(<root>)", JsonFieldNamingProfiles.Parse("camelCase"));
            _notLoaded = notLoaded;
        }

        public Generated.Models.ProductCategory? Eval()
        {
            if (_notLoaded != null) throw _notLoaded.Terminal("Eval()");
            return _value;
        }

        public ValueExpression<long?> Id()
        {
            var path = _path.Member("id", "Id");
            if (_notLoaded != null) return ValueExpression<long?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<long?>.Missing();
            if (!_value.IsLoaded("Id"))
                return ValueExpression<long?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "id"));
            return new ValueExpression<long?>(_value.Id);
        }

        public ValueExpression<string?> Name()
        {
            var path = _path.Member("name", "Name");
            if (_notLoaded != null) return ValueExpression<string?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<string?>.Missing();
            if (!_value.IsLoaded("Name"))
                return ValueExpression<string?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "name"));
            return new ValueExpression<string?>(_value.Name);
        }

        public ValueExpression<string?> CategoryCode()
        {
            var path = _path.Member("category_code", "CategoryCode");
            if (_notLoaded != null) return ValueExpression<string?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<string?>.Missing();
            if (!_value.IsLoaded("CategoryCode"))
                return ValueExpression<string?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "category_code"));
            return new ValueExpression<string?>(_value.CategoryCode);
        }

        public ValueExpression<System.DateTime?> CreateTime()
        {
            var path = _path.Member("create_time", "CreateTime");
            if (_notLoaded != null) return ValueExpression<System.DateTime?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<System.DateTime?>.Missing();
            if (!_value.IsLoaded("CreateTime"))
                return ValueExpression<System.DateTime?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "create_time"));
            return new ValueExpression<System.DateTime?>(_value.CreateTime);
        }

        public ValueExpression<System.DateTime?> UpdateTime()
        {
            var path = _path.Member("update_time", "UpdateTime");
            if (_notLoaded != null) return ValueExpression<System.DateTime?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<System.DateTime?>.Missing();
            if (!_value.IsLoaded("UpdateTime"))
                return ValueExpression<System.DateTime?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "update_time"));
            return new ValueExpression<System.DateTime?>(_value.UpdateTime);
        }

        public ValueExpression<long?> Version()
        {
            var path = _path.Member("version", "Version");
            if (_notLoaded != null) return ValueExpression<long?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<long?>.Missing();
            if (!_value.IsLoaded("Version"))
                return ValueExpression<long?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "version"));
            return new ValueExpression<long?>(_value.Version);
        }

        public ValueExpression<long?> RetailGroupId()
        {
            var path = _path.Member("retail_group", "RetailGroupId");
            if (_notLoaded != null) return ValueExpression<long?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<long?>.Missing();
            if (!_value.IsLoaded("RetailGroup"))
                return ValueExpression<long?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "retail_group"));
            return new ValueExpression<long?>(_value.RetailGroup);
        }

        public RetailGroupExpression RetailGroup()
        {
            var path = _path.Member("retail_group", "RetailGroup");
            if (_notLoaded != null) return new RetailGroupExpression(null, _root, path, _notLoaded.WithPath(path));
            if (_value is null) return new RetailGroupExpression(null, _root, path);
            if (!_value.IsLoaded("RetailGroup"))
                return new RetailGroupExpression(null, _root, path,
                    new TeaQLNotLoadedException(path.MarkMissing(), "retail_group"));
            if (_value.RetailGroup is null) return new RetailGroupExpression(null, _root, path);
            if (!_value.IsLoaded("RetailGroupEntity") || _value.RetailGroupEntity is null
                || _value.RetailGroupEntity.Id != _value.RetailGroup)
                return new RetailGroupExpression(null, _root, path,
                    new TeaQLNotLoadedException(path.MarkMissing(), "retail_group"));
            return new RetailGroupExpression(_value.RetailGroupEntity, _root, path);
        }

        public StockItemListExpression StockItemList()
        {
            var path = _path.Member("stock_item_list", "StockItemList");
            if (_notLoaded != null) return new StockItemListExpression(null, _root, path, false, _notLoaded.WithPath(path));
            if (_value is null) return StockItemListExpression.Missing(_root, path);
            if (!_value.IsLoaded("StockItemList"))
                return new StockItemListExpression(null, _root, path, false,
                    new TeaQLNotLoadedException(path.MarkMissing(), "stock_item_list"));
            return new StockItemListExpression(_value.StockItemList, _root, path);
        }
    }

    public sealed class StockItemExpression
    {
        private readonly Generated.Models.StockItem? _value;
        private readonly string _root;
        private readonly ExpressionPath _path;
        private readonly TeaQLNotLoadedException? _notLoaded;

        public StockItemExpression(
            Generated.Models.StockItem? value,
            string root = "StockItem(null)",
            ExpressionPath? path = null,
            TeaQLNotLoadedException? notLoaded = null)
        {
            _value = value;
            _root = root;
            _path = path ?? ExpressionPath.Root("E.StockItem(<root>)", JsonFieldNamingProfiles.Parse("camelCase"));
            _notLoaded = notLoaded;
        }

        public Generated.Models.StockItem? Eval()
        {
            if (_notLoaded != null) throw _notLoaded.Terminal("Eval()");
            return _value;
        }

        public ValueExpression<long?> Id()
        {
            var path = _path.Member("id", "Id");
            if (_notLoaded != null) return ValueExpression<long?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<long?>.Missing();
            if (!_value.IsLoaded("Id"))
                return ValueExpression<long?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "id"));
            return new ValueExpression<long?>(_value.Id);
        }

        public ValueExpression<string?> SkuCode()
        {
            var path = _path.Member("sku_code", "SkuCode");
            if (_notLoaded != null) return ValueExpression<string?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<string?>.Missing();
            if (!_value.IsLoaded("SkuCode"))
                return ValueExpression<string?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "sku_code"));
            return new ValueExpression<string?>(_value.SkuCode);
        }

        public ValueExpression<string?> Name()
        {
            var path = _path.Member("name", "Name");
            if (_notLoaded != null) return ValueExpression<string?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<string?>.Missing();
            if (!_value.IsLoaded("Name"))
                return ValueExpression<string?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "name"));
            return new ValueExpression<string?>(_value.Name);
        }

        public ValueExpression<System.DateTime?> CreateTime()
        {
            var path = _path.Member("create_time", "CreateTime");
            if (_notLoaded != null) return ValueExpression<System.DateTime?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<System.DateTime?>.Missing();
            if (!_value.IsLoaded("CreateTime"))
                return ValueExpression<System.DateTime?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "create_time"));
            return new ValueExpression<System.DateTime?>(_value.CreateTime);
        }

        public ValueExpression<System.DateTime?> UpdateTime()
        {
            var path = _path.Member("update_time", "UpdateTime");
            if (_notLoaded != null) return ValueExpression<System.DateTime?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<System.DateTime?>.Missing();
            if (!_value.IsLoaded("UpdateTime"))
                return ValueExpression<System.DateTime?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "update_time"));
            return new ValueExpression<System.DateTime?>(_value.UpdateTime);
        }

        public ValueExpression<long?> Version()
        {
            var path = _path.Member("version", "Version");
            if (_notLoaded != null) return ValueExpression<long?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<long?>.Missing();
            if (!_value.IsLoaded("Version"))
                return ValueExpression<long?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "version"));
            return new ValueExpression<long?>(_value.Version);
        }

        public ValueExpression<long?> ProductCategoryId()
        {
            var path = _path.Member("product_category", "ProductCategoryId");
            if (_notLoaded != null) return ValueExpression<long?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<long?>.Missing();
            if (!_value.IsLoaded("ProductCategory"))
                return ValueExpression<long?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "product_category"));
            return new ValueExpression<long?>(_value.ProductCategory);
        }

        public ProductCategoryExpression ProductCategory()
        {
            var path = _path.Member("product_category", "ProductCategory");
            if (_notLoaded != null) return new ProductCategoryExpression(null, _root, path, _notLoaded.WithPath(path));
            if (_value is null) return new ProductCategoryExpression(null, _root, path);
            if (!_value.IsLoaded("ProductCategory"))
                return new ProductCategoryExpression(null, _root, path,
                    new TeaQLNotLoadedException(path.MarkMissing(), "product_category"));
            if (_value.ProductCategory is null) return new ProductCategoryExpression(null, _root, path);
            if (!_value.IsLoaded("ProductCategoryEntity") || _value.ProductCategoryEntity is null
                || _value.ProductCategoryEntity.Id != _value.ProductCategory)
                return new ProductCategoryExpression(null, _root, path,
                    new TeaQLNotLoadedException(path.MarkMissing(), "product_category"));
            return new ProductCategoryExpression(_value.ProductCategoryEntity, _root, path);
        }

        public SalesLineListExpression SalesLineList()
        {
            var path = _path.Member("sales_line_list", "SalesLineList");
            if (_notLoaded != null) return new SalesLineListExpression(null, _root, path, false, _notLoaded.WithPath(path));
            if (_value is null) return SalesLineListExpression.Missing(_root, path);
            if (!_value.IsLoaded("SalesLineList"))
                return new SalesLineListExpression(null, _root, path, false,
                    new TeaQLNotLoadedException(path.MarkMissing(), "sales_line_list"));
            return new SalesLineListExpression(_value.SalesLineList, _root, path);
        }
    }

    public sealed class SalesChannelExpression
    {
        private readonly Generated.Models.SalesChannel? _value;
        private readonly string _root;
        private readonly ExpressionPath _path;
        private readonly TeaQLNotLoadedException? _notLoaded;

        public SalesChannelExpression(
            Generated.Models.SalesChannel? value,
            string root = "SalesChannel(null)",
            ExpressionPath? path = null,
            TeaQLNotLoadedException? notLoaded = null)
        {
            _value = value;
            _root = root;
            _path = path ?? ExpressionPath.Root("E.SalesChannel(<root>)", JsonFieldNamingProfiles.Parse("camelCase"));
            _notLoaded = notLoaded;
        }

        public Generated.Models.SalesChannel? Eval()
        {
            if (_notLoaded != null) throw _notLoaded.Terminal("Eval()");
            return _value;
        }

        public ValueExpression<long?> Id()
        {
            var path = _path.Member("id", "Id");
            if (_notLoaded != null) return ValueExpression<long?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<long?>.Missing();
            if (!_value.IsLoaded("Id"))
                return ValueExpression<long?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "id"));
            return new ValueExpression<long?>(_value.Id);
        }

        public ValueExpression<string?> Name()
        {
            var path = _path.Member("name", "Name");
            if (_notLoaded != null) return ValueExpression<string?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<string?>.Missing();
            if (!_value.IsLoaded("Name"))
                return ValueExpression<string?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "name"));
            return new ValueExpression<string?>(_value.Name);
        }

        public ValueExpression<string?> Code()
        {
            var path = _path.Member("code", "Code");
            if (_notLoaded != null) return ValueExpression<string?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<string?>.Missing();
            if (!_value.IsLoaded("Code"))
                return ValueExpression<string?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "code"));
            return new ValueExpression<string?>(_value.Code);
        }

        public ValueExpression<string?> Color()
        {
            var path = _path.Member("color", "Color");
            if (_notLoaded != null) return ValueExpression<string?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<string?>.Missing();
            if (!_value.IsLoaded("Color"))
                return ValueExpression<string?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "color"));
            return new ValueExpression<string?>(_value.Color);
        }

        public ValueExpression<decimal?> DisplayOrder()
        {
            var path = _path.Member("display_order", "DisplayOrder");
            if (_notLoaded != null) return ValueExpression<decimal?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<decimal?>.Missing();
            if (!_value.IsLoaded("DisplayOrder"))
                return ValueExpression<decimal?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "display_order"));
            return new ValueExpression<decimal?>(_value.DisplayOrder);
        }

        public ValueExpression<decimal?> Progress()
        {
            var path = _path.Member("progress", "Progress");
            if (_notLoaded != null) return ValueExpression<decimal?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<decimal?>.Missing();
            if (!_value.IsLoaded("Progress"))
                return ValueExpression<decimal?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "progress"));
            return new ValueExpression<decimal?>(_value.Progress);
        }

        public ValueExpression<long?> Version()
        {
            var path = _path.Member("version", "Version");
            if (_notLoaded != null) return ValueExpression<long?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<long?>.Missing();
            if (!_value.IsLoaded("Version"))
                return ValueExpression<long?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "version"));
            return new ValueExpression<long?>(_value.Version);
        }

        public ValueExpression<long?> RetailGroupId()
        {
            var path = _path.Member("retail_group", "RetailGroupId");
            if (_notLoaded != null) return ValueExpression<long?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<long?>.Missing();
            if (!_value.IsLoaded("RetailGroup"))
                return ValueExpression<long?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "retail_group"));
            return new ValueExpression<long?>(_value.RetailGroup);
        }

        public RetailGroupExpression RetailGroup()
        {
            var path = _path.Member("retail_group", "RetailGroup");
            if (_notLoaded != null) return new RetailGroupExpression(null, _root, path, _notLoaded.WithPath(path));
            if (_value is null) return new RetailGroupExpression(null, _root, path);
            if (!_value.IsLoaded("RetailGroup"))
                return new RetailGroupExpression(null, _root, path,
                    new TeaQLNotLoadedException(path.MarkMissing(), "retail_group"));
            if (_value.RetailGroup is null) return new RetailGroupExpression(null, _root, path);
            if (!_value.IsLoaded("RetailGroupEntity") || _value.RetailGroupEntity is null
                || _value.RetailGroupEntity.Id != _value.RetailGroup)
                return new RetailGroupExpression(null, _root, path,
                    new TeaQLNotLoadedException(path.MarkMissing(), "retail_group"));
            return new RetailGroupExpression(_value.RetailGroupEntity, _root, path);
        }

        public SalesOrderListExpression SalesOrderList()
        {
            var path = _path.Member("sales_order_list", "SalesOrderList");
            if (_notLoaded != null) return new SalesOrderListExpression(null, _root, path, false, _notLoaded.WithPath(path));
            if (_value is null) return SalesOrderListExpression.Missing(_root, path);
            if (!_value.IsLoaded("SalesOrderList"))
                return new SalesOrderListExpression(null, _root, path, false,
                    new TeaQLNotLoadedException(path.MarkMissing(), "sales_order_list"));
            return new SalesOrderListExpression(_value.SalesOrderList, _root, path);
        }
    }

    public sealed class OrderStatusExpression
    {
        private readonly Generated.Models.OrderStatus? _value;
        private readonly string _root;
        private readonly ExpressionPath _path;
        private readonly TeaQLNotLoadedException? _notLoaded;

        public OrderStatusExpression(
            Generated.Models.OrderStatus? value,
            string root = "OrderStatus(null)",
            ExpressionPath? path = null,
            TeaQLNotLoadedException? notLoaded = null)
        {
            _value = value;
            _root = root;
            _path = path ?? ExpressionPath.Root("E.OrderStatus(<root>)", JsonFieldNamingProfiles.Parse("camelCase"));
            _notLoaded = notLoaded;
        }

        public Generated.Models.OrderStatus? Eval()
        {
            if (_notLoaded != null) throw _notLoaded.Terminal("Eval()");
            return _value;
        }

        public ValueExpression<long?> Id()
        {
            var path = _path.Member("id", "Id");
            if (_notLoaded != null) return ValueExpression<long?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<long?>.Missing();
            if (!_value.IsLoaded("Id"))
                return ValueExpression<long?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "id"));
            return new ValueExpression<long?>(_value.Id);
        }

        public ValueExpression<string?> Name()
        {
            var path = _path.Member("name", "Name");
            if (_notLoaded != null) return ValueExpression<string?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<string?>.Missing();
            if (!_value.IsLoaded("Name"))
                return ValueExpression<string?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "name"));
            return new ValueExpression<string?>(_value.Name);
        }

        public ValueExpression<string?> Code()
        {
            var path = _path.Member("code", "Code");
            if (_notLoaded != null) return ValueExpression<string?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<string?>.Missing();
            if (!_value.IsLoaded("Code"))
                return ValueExpression<string?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "code"));
            return new ValueExpression<string?>(_value.Code);
        }

        public ValueExpression<string?> Color()
        {
            var path = _path.Member("color", "Color");
            if (_notLoaded != null) return ValueExpression<string?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<string?>.Missing();
            if (!_value.IsLoaded("Color"))
                return ValueExpression<string?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "color"));
            return new ValueExpression<string?>(_value.Color);
        }

        public ValueExpression<decimal?> DisplayOrder()
        {
            var path = _path.Member("display_order", "DisplayOrder");
            if (_notLoaded != null) return ValueExpression<decimal?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<decimal?>.Missing();
            if (!_value.IsLoaded("DisplayOrder"))
                return ValueExpression<decimal?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "display_order"));
            return new ValueExpression<decimal?>(_value.DisplayOrder);
        }

        public ValueExpression<decimal?> Progress()
        {
            var path = _path.Member("progress", "Progress");
            if (_notLoaded != null) return ValueExpression<decimal?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<decimal?>.Missing();
            if (!_value.IsLoaded("Progress"))
                return ValueExpression<decimal?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "progress"));
            return new ValueExpression<decimal?>(_value.Progress);
        }

        public ValueExpression<long?> Version()
        {
            var path = _path.Member("version", "Version");
            if (_notLoaded != null) return ValueExpression<long?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<long?>.Missing();
            if (!_value.IsLoaded("Version"))
                return ValueExpression<long?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "version"));
            return new ValueExpression<long?>(_value.Version);
        }

        public ValueExpression<long?> RetailGroupId()
        {
            var path = _path.Member("retail_group", "RetailGroupId");
            if (_notLoaded != null) return ValueExpression<long?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<long?>.Missing();
            if (!_value.IsLoaded("RetailGroup"))
                return ValueExpression<long?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "retail_group"));
            return new ValueExpression<long?>(_value.RetailGroup);
        }

        public RetailGroupExpression RetailGroup()
        {
            var path = _path.Member("retail_group", "RetailGroup");
            if (_notLoaded != null) return new RetailGroupExpression(null, _root, path, _notLoaded.WithPath(path));
            if (_value is null) return new RetailGroupExpression(null, _root, path);
            if (!_value.IsLoaded("RetailGroup"))
                return new RetailGroupExpression(null, _root, path,
                    new TeaQLNotLoadedException(path.MarkMissing(), "retail_group"));
            if (_value.RetailGroup is null) return new RetailGroupExpression(null, _root, path);
            if (!_value.IsLoaded("RetailGroupEntity") || _value.RetailGroupEntity is null
                || _value.RetailGroupEntity.Id != _value.RetailGroup)
                return new RetailGroupExpression(null, _root, path,
                    new TeaQLNotLoadedException(path.MarkMissing(), "retail_group"));
            return new RetailGroupExpression(_value.RetailGroupEntity, _root, path);
        }

        public SalesOrderListExpression SalesOrderList()
        {
            var path = _path.Member("sales_order_list", "SalesOrderList");
            if (_notLoaded != null) return new SalesOrderListExpression(null, _root, path, false, _notLoaded.WithPath(path));
            if (_value is null) return SalesOrderListExpression.Missing(_root, path);
            if (!_value.IsLoaded("SalesOrderList"))
                return new SalesOrderListExpression(null, _root, path, false,
                    new TeaQLNotLoadedException(path.MarkMissing(), "sales_order_list"));
            return new SalesOrderListExpression(_value.SalesOrderList, _root, path);
        }
    }

    public sealed class SalesOrderExpression
    {
        private readonly Generated.Models.SalesOrder? _value;
        private readonly string _root;
        private readonly ExpressionPath _path;
        private readonly TeaQLNotLoadedException? _notLoaded;

        public SalesOrderExpression(
            Generated.Models.SalesOrder? value,
            string root = "SalesOrder(null)",
            ExpressionPath? path = null,
            TeaQLNotLoadedException? notLoaded = null)
        {
            _value = value;
            _root = root;
            _path = path ?? ExpressionPath.Root("E.SalesOrder(<root>)", JsonFieldNamingProfiles.Parse("camelCase"));
            _notLoaded = notLoaded;
        }

        public Generated.Models.SalesOrder? Eval()
        {
            if (_notLoaded != null) throw _notLoaded.Terminal("Eval()");
            return _value;
        }

        public ValueExpression<long?> Id()
        {
            var path = _path.Member("id", "Id");
            if (_notLoaded != null) return ValueExpression<long?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<long?>.Missing();
            if (!_value.IsLoaded("Id"))
                return ValueExpression<long?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "id"));
            return new ValueExpression<long?>(_value.Id);
        }

        public ValueExpression<string?> OrderNumber()
        {
            var path = _path.Member("order_number", "OrderNumber");
            if (_notLoaded != null) return ValueExpression<string?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<string?>.Missing();
            if (!_value.IsLoaded("OrderNumber"))
                return ValueExpression<string?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "order_number"));
            return new ValueExpression<string?>(_value.OrderNumber);
        }

        public ValueExpression<System.DateTime?> BusinessDate()
        {
            var path = _path.Member("business_date", "BusinessDate");
            if (_notLoaded != null) return ValueExpression<System.DateTime?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<System.DateTime?>.Missing();
            if (!_value.IsLoaded("BusinessDate"))
                return ValueExpression<System.DateTime?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "business_date"));
            return new ValueExpression<System.DateTime?>(_value.BusinessDate);
        }

        public ValueExpression<string?> CurrencyCode()
        {
            var path = _path.Member("currency_code", "CurrencyCode");
            if (_notLoaded != null) return ValueExpression<string?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<string?>.Missing();
            if (!_value.IsLoaded("CurrencyCode"))
                return ValueExpression<string?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "currency_code"));
            return new ValueExpression<string?>(_value.CurrencyCode);
        }

        public ValueExpression<long?> TotalMinor()
        {
            var path = _path.Member("total_minor", "TotalMinor");
            if (_notLoaded != null) return ValueExpression<long?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<long?>.Missing();
            if (!_value.IsLoaded("TotalMinor"))
                return ValueExpression<long?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "total_minor"));
            return new ValueExpression<long?>(_value.TotalMinor);
        }

        public ValueExpression<long?> CostMinor()
        {
            var path = _path.Member("cost_minor", "CostMinor");
            if (_notLoaded != null) return ValueExpression<long?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<long?>.Missing();
            if (!_value.IsLoaded("CostMinor"))
                return ValueExpression<long?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "cost_minor"));
            return new ValueExpression<long?>(_value.CostMinor);
        }

        public ValueExpression<System.DateTime?> CreateTime()
        {
            var path = _path.Member("create_time", "CreateTime");
            if (_notLoaded != null) return ValueExpression<System.DateTime?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<System.DateTime?>.Missing();
            if (!_value.IsLoaded("CreateTime"))
                return ValueExpression<System.DateTime?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "create_time"));
            return new ValueExpression<System.DateTime?>(_value.CreateTime);
        }

        public ValueExpression<System.DateTime?> UpdateTime()
        {
            var path = _path.Member("update_time", "UpdateTime");
            if (_notLoaded != null) return ValueExpression<System.DateTime?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<System.DateTime?>.Missing();
            if (!_value.IsLoaded("UpdateTime"))
                return ValueExpression<System.DateTime?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "update_time"));
            return new ValueExpression<System.DateTime?>(_value.UpdateTime);
        }

        public ValueExpression<long?> Version()
        {
            var path = _path.Member("version", "Version");
            if (_notLoaded != null) return ValueExpression<long?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<long?>.Missing();
            if (!_value.IsLoaded("Version"))
                return ValueExpression<long?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "version"));
            return new ValueExpression<long?>(_value.Version);
        }

        public ValueExpression<long?> RetailStoreId()
        {
            var path = _path.Member("retail_store", "RetailStoreId");
            if (_notLoaded != null) return ValueExpression<long?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<long?>.Missing();
            if (!_value.IsLoaded("RetailStore"))
                return ValueExpression<long?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "retail_store"));
            return new ValueExpression<long?>(_value.RetailStore);
        }

        public ValueExpression<long?> MemberAccountId()
        {
            var path = _path.Member("member_account", "MemberAccountId");
            if (_notLoaded != null) return ValueExpression<long?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<long?>.Missing();
            if (!_value.IsLoaded("MemberAccount"))
                return ValueExpression<long?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "member_account"));
            return new ValueExpression<long?>(_value.MemberAccount);
        }

        public ValueExpression<long?> SalesChannelId()
        {
            var path = _path.Member("sales_channel", "SalesChannelId");
            if (_notLoaded != null) return ValueExpression<long?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<long?>.Missing();
            if (!_value.IsLoaded("SalesChannel"))
                return ValueExpression<long?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "sales_channel"));
            return new ValueExpression<long?>(_value.SalesChannel);
        }

        public ValueExpression<long?> OrderStatusId()
        {
            var path = _path.Member("order_status", "OrderStatusId");
            if (_notLoaded != null) return ValueExpression<long?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<long?>.Missing();
            if (!_value.IsLoaded("OrderStatus"))
                return ValueExpression<long?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "order_status"));
            return new ValueExpression<long?>(_value.OrderStatus);
        }

        public RetailStoreExpression RetailStore()
        {
            var path = _path.Member("retail_store", "RetailStore");
            if (_notLoaded != null) return new RetailStoreExpression(null, _root, path, _notLoaded.WithPath(path));
            if (_value is null) return new RetailStoreExpression(null, _root, path);
            if (!_value.IsLoaded("RetailStore"))
                return new RetailStoreExpression(null, _root, path,
                    new TeaQLNotLoadedException(path.MarkMissing(), "retail_store"));
            if (_value.RetailStore is null) return new RetailStoreExpression(null, _root, path);
            if (!_value.IsLoaded("RetailStoreEntity") || _value.RetailStoreEntity is null
                || _value.RetailStoreEntity.Id != _value.RetailStore)
                return new RetailStoreExpression(null, _root, path,
                    new TeaQLNotLoadedException(path.MarkMissing(), "retail_store"));
            return new RetailStoreExpression(_value.RetailStoreEntity, _root, path);
        }

        public MemberAccountExpression MemberAccount()
        {
            var path = _path.Member("member_account", "MemberAccount");
            if (_notLoaded != null) return new MemberAccountExpression(null, _root, path, _notLoaded.WithPath(path));
            if (_value is null) return new MemberAccountExpression(null, _root, path);
            if (!_value.IsLoaded("MemberAccount"))
                return new MemberAccountExpression(null, _root, path,
                    new TeaQLNotLoadedException(path.MarkMissing(), "member_account"));
            if (_value.MemberAccount is null) return new MemberAccountExpression(null, _root, path);
            if (!_value.IsLoaded("MemberAccountEntity") || _value.MemberAccountEntity is null
                || _value.MemberAccountEntity.Id != _value.MemberAccount)
                return new MemberAccountExpression(null, _root, path,
                    new TeaQLNotLoadedException(path.MarkMissing(), "member_account"));
            return new MemberAccountExpression(_value.MemberAccountEntity, _root, path);
        }

        public SalesChannelExpression SalesChannel()
        {
            var path = _path.Member("sales_channel", "SalesChannel");
            if (_notLoaded != null) return new SalesChannelExpression(null, _root, path, _notLoaded.WithPath(path));
            if (_value is null) return new SalesChannelExpression(null, _root, path);
            if (!_value.IsLoaded("SalesChannel"))
                return new SalesChannelExpression(null, _root, path,
                    new TeaQLNotLoadedException(path.MarkMissing(), "sales_channel"));
            if (_value.SalesChannel is null) return new SalesChannelExpression(null, _root, path);
            if (!_value.IsLoaded("SalesChannelEntity") || _value.SalesChannelEntity is null
                || _value.SalesChannelEntity.Id != _value.SalesChannel)
                return new SalesChannelExpression(null, _root, path,
                    new TeaQLNotLoadedException(path.MarkMissing(), "sales_channel"));
            return new SalesChannelExpression(_value.SalesChannelEntity, _root, path);
        }

        public OrderStatusExpression OrderStatus()
        {
            var path = _path.Member("order_status", "OrderStatus");
            if (_notLoaded != null) return new OrderStatusExpression(null, _root, path, _notLoaded.WithPath(path));
            if (_value is null) return new OrderStatusExpression(null, _root, path);
            if (!_value.IsLoaded("OrderStatus"))
                return new OrderStatusExpression(null, _root, path,
                    new TeaQLNotLoadedException(path.MarkMissing(), "order_status"));
            if (_value.OrderStatus is null) return new OrderStatusExpression(null, _root, path);
            if (!_value.IsLoaded("OrderStatusEntity") || _value.OrderStatusEntity is null
                || _value.OrderStatusEntity.Id != _value.OrderStatus)
                return new OrderStatusExpression(null, _root, path,
                    new TeaQLNotLoadedException(path.MarkMissing(), "order_status"));
            return new OrderStatusExpression(_value.OrderStatusEntity, _root, path);
        }

        public SalesLineListExpression SalesLineList()
        {
            var path = _path.Member("sales_line_list", "SalesLineList");
            if (_notLoaded != null) return new SalesLineListExpression(null, _root, path, false, _notLoaded.WithPath(path));
            if (_value is null) return SalesLineListExpression.Missing(_root, path);
            if (!_value.IsLoaded("SalesLineList"))
                return new SalesLineListExpression(null, _root, path, false,
                    new TeaQLNotLoadedException(path.MarkMissing(), "sales_line_list"));
            return new SalesLineListExpression(_value.SalesLineList, _root, path);
        }
    }

    public sealed class SalesLineExpression
    {
        private readonly Generated.Models.SalesLine? _value;
        private readonly string _root;
        private readonly ExpressionPath _path;
        private readonly TeaQLNotLoadedException? _notLoaded;

        public SalesLineExpression(
            Generated.Models.SalesLine? value,
            string root = "SalesLine(null)",
            ExpressionPath? path = null,
            TeaQLNotLoadedException? notLoaded = null)
        {
            _value = value;
            _root = root;
            _path = path ?? ExpressionPath.Root("E.SalesLine(<root>)", JsonFieldNamingProfiles.Parse("camelCase"));
            _notLoaded = notLoaded;
        }

        public Generated.Models.SalesLine? Eval()
        {
            if (_notLoaded != null) throw _notLoaded.Terminal("Eval()");
            return _value;
        }

        public ValueExpression<long?> Id()
        {
            var path = _path.Member("id", "Id");
            if (_notLoaded != null) return ValueExpression<long?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<long?>.Missing();
            if (!_value.IsLoaded("Id"))
                return ValueExpression<long?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "id"));
            return new ValueExpression<long?>(_value.Id);
        }

        public ValueExpression<long?> Quantity()
        {
            var path = _path.Member("quantity", "Quantity");
            if (_notLoaded != null) return ValueExpression<long?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<long?>.Missing();
            if (!_value.IsLoaded("Quantity"))
                return ValueExpression<long?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "quantity"));
            return new ValueExpression<long?>(_value.Quantity);
        }

        public ValueExpression<long?> UnitPriceMinor()
        {
            var path = _path.Member("unit_price_minor", "UnitPriceMinor");
            if (_notLoaded != null) return ValueExpression<long?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<long?>.Missing();
            if (!_value.IsLoaded("UnitPriceMinor"))
                return ValueExpression<long?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "unit_price_minor"));
            return new ValueExpression<long?>(_value.UnitPriceMinor);
        }

        public ValueExpression<long?> DiscountMinor()
        {
            var path = _path.Member("discount_minor", "DiscountMinor");
            if (_notLoaded != null) return ValueExpression<long?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<long?>.Missing();
            if (!_value.IsLoaded("DiscountMinor"))
                return ValueExpression<long?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "discount_minor"));
            return new ValueExpression<long?>(_value.DiscountMinor);
        }

        public ValueExpression<long?> LineAmountMinor()
        {
            var path = _path.Member("line_amount_minor", "LineAmountMinor");
            if (_notLoaded != null) return ValueExpression<long?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<long?>.Missing();
            if (!_value.IsLoaded("LineAmountMinor"))
                return ValueExpression<long?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "line_amount_minor"));
            return new ValueExpression<long?>(_value.LineAmountMinor);
        }

        public ValueExpression<long?> UnitCostMinor()
        {
            var path = _path.Member("unit_cost_minor", "UnitCostMinor");
            if (_notLoaded != null) return ValueExpression<long?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<long?>.Missing();
            if (!_value.IsLoaded("UnitCostMinor"))
                return ValueExpression<long?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "unit_cost_minor"));
            return new ValueExpression<long?>(_value.UnitCostMinor);
        }

        public ValueExpression<System.DateTime?> CreateTime()
        {
            var path = _path.Member("create_time", "CreateTime");
            if (_notLoaded != null) return ValueExpression<System.DateTime?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<System.DateTime?>.Missing();
            if (!_value.IsLoaded("CreateTime"))
                return ValueExpression<System.DateTime?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "create_time"));
            return new ValueExpression<System.DateTime?>(_value.CreateTime);
        }

        public ValueExpression<System.DateTime?> UpdateTime()
        {
            var path = _path.Member("update_time", "UpdateTime");
            if (_notLoaded != null) return ValueExpression<System.DateTime?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<System.DateTime?>.Missing();
            if (!_value.IsLoaded("UpdateTime"))
                return ValueExpression<System.DateTime?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "update_time"));
            return new ValueExpression<System.DateTime?>(_value.UpdateTime);
        }

        public ValueExpression<long?> Version()
        {
            var path = _path.Member("version", "Version");
            if (_notLoaded != null) return ValueExpression<long?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<long?>.Missing();
            if (!_value.IsLoaded("Version"))
                return ValueExpression<long?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "version"));
            return new ValueExpression<long?>(_value.Version);
        }

        public ValueExpression<long?> SalesOrderId()
        {
            var path = _path.Member("sales_order", "SalesOrderId");
            if (_notLoaded != null) return ValueExpression<long?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<long?>.Missing();
            if (!_value.IsLoaded("SalesOrder"))
                return ValueExpression<long?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "sales_order"));
            return new ValueExpression<long?>(_value.SalesOrder);
        }

        public ValueExpression<long?> StockItemId()
        {
            var path = _path.Member("stock_item", "StockItemId");
            if (_notLoaded != null) return ValueExpression<long?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<long?>.Missing();
            if (!_value.IsLoaded("StockItem"))
                return ValueExpression<long?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "stock_item"));
            return new ValueExpression<long?>(_value.StockItem);
        }

        public SalesOrderExpression SalesOrder()
        {
            var path = _path.Member("sales_order", "SalesOrder");
            if (_notLoaded != null) return new SalesOrderExpression(null, _root, path, _notLoaded.WithPath(path));
            if (_value is null) return new SalesOrderExpression(null, _root, path);
            if (!_value.IsLoaded("SalesOrder"))
                return new SalesOrderExpression(null, _root, path,
                    new TeaQLNotLoadedException(path.MarkMissing(), "sales_order"));
            if (_value.SalesOrder is null) return new SalesOrderExpression(null, _root, path);
            if (!_value.IsLoaded("SalesOrderEntity") || _value.SalesOrderEntity is null
                || _value.SalesOrderEntity.Id != _value.SalesOrder)
                return new SalesOrderExpression(null, _root, path,
                    new TeaQLNotLoadedException(path.MarkMissing(), "sales_order"));
            return new SalesOrderExpression(_value.SalesOrderEntity, _root, path);
        }

        public StockItemExpression StockItem()
        {
            var path = _path.Member("stock_item", "StockItem");
            if (_notLoaded != null) return new StockItemExpression(null, _root, path, _notLoaded.WithPath(path));
            if (_value is null) return new StockItemExpression(null, _root, path);
            if (!_value.IsLoaded("StockItem"))
                return new StockItemExpression(null, _root, path,
                    new TeaQLNotLoadedException(path.MarkMissing(), "stock_item"));
            if (_value.StockItem is null) return new StockItemExpression(null, _root, path);
            if (!_value.IsLoaded("StockItemEntity") || _value.StockItemEntity is null
                || _value.StockItemEntity.Id != _value.StockItem)
                return new StockItemExpression(null, _root, path,
                    new TeaQLNotLoadedException(path.MarkMissing(), "stock_item"));
            return new StockItemExpression(_value.StockItemEntity, _root, path);
        }

        public ReturnCreditListExpression ReturnCreditList()
        {
            var path = _path.Member("return_credit_list", "ReturnCreditList");
            if (_notLoaded != null) return new ReturnCreditListExpression(null, _root, path, false, _notLoaded.WithPath(path));
            if (_value is null) return ReturnCreditListExpression.Missing(_root, path);
            if (!_value.IsLoaded("ReturnCreditList"))
                return new ReturnCreditListExpression(null, _root, path, false,
                    new TeaQLNotLoadedException(path.MarkMissing(), "return_credit_list"));
            return new ReturnCreditListExpression(_value.ReturnCreditList, _root, path);
        }
    }

    public sealed class RefundStatusExpression
    {
        private readonly Generated.Models.RefundStatus? _value;
        private readonly string _root;
        private readonly ExpressionPath _path;
        private readonly TeaQLNotLoadedException? _notLoaded;

        public RefundStatusExpression(
            Generated.Models.RefundStatus? value,
            string root = "RefundStatus(null)",
            ExpressionPath? path = null,
            TeaQLNotLoadedException? notLoaded = null)
        {
            _value = value;
            _root = root;
            _path = path ?? ExpressionPath.Root("E.RefundStatus(<root>)", JsonFieldNamingProfiles.Parse("camelCase"));
            _notLoaded = notLoaded;
        }

        public Generated.Models.RefundStatus? Eval()
        {
            if (_notLoaded != null) throw _notLoaded.Terminal("Eval()");
            return _value;
        }

        public ValueExpression<long?> Id()
        {
            var path = _path.Member("id", "Id");
            if (_notLoaded != null) return ValueExpression<long?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<long?>.Missing();
            if (!_value.IsLoaded("Id"))
                return ValueExpression<long?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "id"));
            return new ValueExpression<long?>(_value.Id);
        }

        public ValueExpression<string?> Name()
        {
            var path = _path.Member("name", "Name");
            if (_notLoaded != null) return ValueExpression<string?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<string?>.Missing();
            if (!_value.IsLoaded("Name"))
                return ValueExpression<string?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "name"));
            return new ValueExpression<string?>(_value.Name);
        }

        public ValueExpression<string?> Code()
        {
            var path = _path.Member("code", "Code");
            if (_notLoaded != null) return ValueExpression<string?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<string?>.Missing();
            if (!_value.IsLoaded("Code"))
                return ValueExpression<string?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "code"));
            return new ValueExpression<string?>(_value.Code);
        }

        public ValueExpression<string?> Color()
        {
            var path = _path.Member("color", "Color");
            if (_notLoaded != null) return ValueExpression<string?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<string?>.Missing();
            if (!_value.IsLoaded("Color"))
                return ValueExpression<string?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "color"));
            return new ValueExpression<string?>(_value.Color);
        }

        public ValueExpression<decimal?> DisplayOrder()
        {
            var path = _path.Member("display_order", "DisplayOrder");
            if (_notLoaded != null) return ValueExpression<decimal?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<decimal?>.Missing();
            if (!_value.IsLoaded("DisplayOrder"))
                return ValueExpression<decimal?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "display_order"));
            return new ValueExpression<decimal?>(_value.DisplayOrder);
        }

        public ValueExpression<decimal?> Progress()
        {
            var path = _path.Member("progress", "Progress");
            if (_notLoaded != null) return ValueExpression<decimal?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<decimal?>.Missing();
            if (!_value.IsLoaded("Progress"))
                return ValueExpression<decimal?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "progress"));
            return new ValueExpression<decimal?>(_value.Progress);
        }

        public ValueExpression<long?> Version()
        {
            var path = _path.Member("version", "Version");
            if (_notLoaded != null) return ValueExpression<long?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<long?>.Missing();
            if (!_value.IsLoaded("Version"))
                return ValueExpression<long?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "version"));
            return new ValueExpression<long?>(_value.Version);
        }

        public ValueExpression<long?> RetailGroupId()
        {
            var path = _path.Member("retail_group", "RetailGroupId");
            if (_notLoaded != null) return ValueExpression<long?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<long?>.Missing();
            if (!_value.IsLoaded("RetailGroup"))
                return ValueExpression<long?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "retail_group"));
            return new ValueExpression<long?>(_value.RetailGroup);
        }

        public RetailGroupExpression RetailGroup()
        {
            var path = _path.Member("retail_group", "RetailGroup");
            if (_notLoaded != null) return new RetailGroupExpression(null, _root, path, _notLoaded.WithPath(path));
            if (_value is null) return new RetailGroupExpression(null, _root, path);
            if (!_value.IsLoaded("RetailGroup"))
                return new RetailGroupExpression(null, _root, path,
                    new TeaQLNotLoadedException(path.MarkMissing(), "retail_group"));
            if (_value.RetailGroup is null) return new RetailGroupExpression(null, _root, path);
            if (!_value.IsLoaded("RetailGroupEntity") || _value.RetailGroupEntity is null
                || _value.RetailGroupEntity.Id != _value.RetailGroup)
                return new RetailGroupExpression(null, _root, path,
                    new TeaQLNotLoadedException(path.MarkMissing(), "retail_group"));
            return new RetailGroupExpression(_value.RetailGroupEntity, _root, path);
        }

        public ReturnCreditListExpression ReturnCreditList()
        {
            var path = _path.Member("return_credit_list", "ReturnCreditList");
            if (_notLoaded != null) return new ReturnCreditListExpression(null, _root, path, false, _notLoaded.WithPath(path));
            if (_value is null) return ReturnCreditListExpression.Missing(_root, path);
            if (!_value.IsLoaded("ReturnCreditList"))
                return new ReturnCreditListExpression(null, _root, path, false,
                    new TeaQLNotLoadedException(path.MarkMissing(), "return_credit_list"));
            return new ReturnCreditListExpression(_value.ReturnCreditList, _root, path);
        }
    }

    public sealed class ReturnCreditExpression
    {
        private readonly Generated.Models.ReturnCredit? _value;
        private readonly string _root;
        private readonly ExpressionPath _path;
        private readonly TeaQLNotLoadedException? _notLoaded;

        public ReturnCreditExpression(
            Generated.Models.ReturnCredit? value,
            string root = "ReturnCredit(null)",
            ExpressionPath? path = null,
            TeaQLNotLoadedException? notLoaded = null)
        {
            _value = value;
            _root = root;
            _path = path ?? ExpressionPath.Root("E.ReturnCredit(<root>)", JsonFieldNamingProfiles.Parse("camelCase"));
            _notLoaded = notLoaded;
        }

        public Generated.Models.ReturnCredit? Eval()
        {
            if (_notLoaded != null) throw _notLoaded.Terminal("Eval()");
            return _value;
        }

        public ValueExpression<long?> Id()
        {
            var path = _path.Member("id", "Id");
            if (_notLoaded != null) return ValueExpression<long?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<long?>.Missing();
            if (!_value.IsLoaded("Id"))
                return ValueExpression<long?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "id"));
            return new ValueExpression<long?>(_value.Id);
        }

        public ValueExpression<string?> CreditNumber()
        {
            var path = _path.Member("credit_number", "CreditNumber");
            if (_notLoaded != null) return ValueExpression<string?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<string?>.Missing();
            if (!_value.IsLoaded("CreditNumber"))
                return ValueExpression<string?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "credit_number"));
            return new ValueExpression<string?>(_value.CreditNumber);
        }

        public ValueExpression<System.DateTime?> CreditDate()
        {
            var path = _path.Member("credit_date", "CreditDate");
            if (_notLoaded != null) return ValueExpression<System.DateTime?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<System.DateTime?>.Missing();
            if (!_value.IsLoaded("CreditDate"))
                return ValueExpression<System.DateTime?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "credit_date"));
            return new ValueExpression<System.DateTime?>(_value.CreditDate);
        }

        public ValueExpression<long?> ReturnedUnits()
        {
            var path = _path.Member("returned_units", "ReturnedUnits");
            if (_notLoaded != null) return ValueExpression<long?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<long?>.Missing();
            if (!_value.IsLoaded("ReturnedUnits"))
                return ValueExpression<long?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "returned_units"));
            return new ValueExpression<long?>(_value.ReturnedUnits);
        }

        public ValueExpression<long?> RefundMinor()
        {
            var path = _path.Member("refund_minor", "RefundMinor");
            if (_notLoaded != null) return ValueExpression<long?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<long?>.Missing();
            if (!_value.IsLoaded("RefundMinor"))
                return ValueExpression<long?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "refund_minor"));
            return new ValueExpression<long?>(_value.RefundMinor);
        }

        public ValueExpression<long?> RecoveredCostMinor()
        {
            var path = _path.Member("recovered_cost_minor", "RecoveredCostMinor");
            if (_notLoaded != null) return ValueExpression<long?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<long?>.Missing();
            if (!_value.IsLoaded("RecoveredCostMinor"))
                return ValueExpression<long?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "recovered_cost_minor"));
            return new ValueExpression<long?>(_value.RecoveredCostMinor);
        }

        public ValueExpression<System.DateTime?> CreateTime()
        {
            var path = _path.Member("create_time", "CreateTime");
            if (_notLoaded != null) return ValueExpression<System.DateTime?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<System.DateTime?>.Missing();
            if (!_value.IsLoaded("CreateTime"))
                return ValueExpression<System.DateTime?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "create_time"));
            return new ValueExpression<System.DateTime?>(_value.CreateTime);
        }

        public ValueExpression<System.DateTime?> UpdateTime()
        {
            var path = _path.Member("update_time", "UpdateTime");
            if (_notLoaded != null) return ValueExpression<System.DateTime?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<System.DateTime?>.Missing();
            if (!_value.IsLoaded("UpdateTime"))
                return ValueExpression<System.DateTime?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "update_time"));
            return new ValueExpression<System.DateTime?>(_value.UpdateTime);
        }

        public ValueExpression<long?> Version()
        {
            var path = _path.Member("version", "Version");
            if (_notLoaded != null) return ValueExpression<long?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<long?>.Missing();
            if (!_value.IsLoaded("Version"))
                return ValueExpression<long?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "version"));
            return new ValueExpression<long?>(_value.Version);
        }

        public ValueExpression<long?> SalesLineId()
        {
            var path = _path.Member("sales_line", "SalesLineId");
            if (_notLoaded != null) return ValueExpression<long?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<long?>.Missing();
            if (!_value.IsLoaded("SalesLine"))
                return ValueExpression<long?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "sales_line"));
            return new ValueExpression<long?>(_value.SalesLine);
        }

        public ValueExpression<long?> RefundStatusId()
        {
            var path = _path.Member("refund_status", "RefundStatusId");
            if (_notLoaded != null) return ValueExpression<long?>.NotLoaded(_notLoaded.WithPath(path));
            if (_value is null) return ValueExpression<long?>.Missing();
            if (!_value.IsLoaded("RefundStatus"))
                return ValueExpression<long?>.NotLoaded(new TeaQLNotLoadedException(path.MarkMissing(), "refund_status"));
            return new ValueExpression<long?>(_value.RefundStatus);
        }

        public SalesLineExpression SalesLine()
        {
            var path = _path.Member("sales_line", "SalesLine");
            if (_notLoaded != null) return new SalesLineExpression(null, _root, path, _notLoaded.WithPath(path));
            if (_value is null) return new SalesLineExpression(null, _root, path);
            if (!_value.IsLoaded("SalesLine"))
                return new SalesLineExpression(null, _root, path,
                    new TeaQLNotLoadedException(path.MarkMissing(), "sales_line"));
            if (_value.SalesLine is null) return new SalesLineExpression(null, _root, path);
            if (!_value.IsLoaded("SalesLineEntity") || _value.SalesLineEntity is null
                || _value.SalesLineEntity.Id != _value.SalesLine)
                return new SalesLineExpression(null, _root, path,
                    new TeaQLNotLoadedException(path.MarkMissing(), "sales_line"));
            return new SalesLineExpression(_value.SalesLineEntity, _root, path);
        }

        public RefundStatusExpression RefundStatus()
        {
            var path = _path.Member("refund_status", "RefundStatus");
            if (_notLoaded != null) return new RefundStatusExpression(null, _root, path, _notLoaded.WithPath(path));
            if (_value is null) return new RefundStatusExpression(null, _root, path);
            if (!_value.IsLoaded("RefundStatus"))
                return new RefundStatusExpression(null, _root, path,
                    new TeaQLNotLoadedException(path.MarkMissing(), "refund_status"));
            if (_value.RefundStatus is null) return new RefundStatusExpression(null, _root, path);
            if (!_value.IsLoaded("RefundStatusEntity") || _value.RefundStatusEntity is null
                || _value.RefundStatusEntity.Id != _value.RefundStatus)
                return new RefundStatusExpression(null, _root, path,
                    new TeaQLNotLoadedException(path.MarkMissing(), "refund_status"));
            return new RefundStatusExpression(_value.RefundStatusEntity, _root, path);
        }

    }

    public sealed class RetailGroupListExpression
    {
        private readonly IReadOnlyList<Generated.Models.RetailGroup> _items;
        private readonly string _root;
        private readonly ExpressionPath _path;
        private readonly bool _present;
        private readonly TeaQLNotLoadedException? _notLoaded;

        public RetailGroupListExpression(
            IReadOnlyList<Generated.Models.RetailGroup>? items,
            string? root = "RetailGroup(null)",
            ExpressionPath? path = null,
            bool present = true,
            TeaQLNotLoadedException? notLoaded = null)
        {
            _items = items ?? new List<Generated.Models.RetailGroup>();
            _root = root ?? "RetailGroup(null)";
            _path = path ?? ExpressionPath.Root("E.entity(<root>)", JsonFieldNamingProfiles.Parse("camelCase"));
            _present = present;
            _notLoaded = notLoaded;
        }

        public static RetailGroupListExpression Missing(string? root = null, ExpressionPath? path = null) =>
            new(new List<Generated.Models.RetailGroup>(), root, path, false);

        public ValueExpression<int> Size()
        {
            if (_notLoaded != null) return ValueExpression<int>.NotLoaded(_notLoaded.WithPath(_path.Operation("Size()")));
            return _present ? new ValueExpression<int>(_items.Count) : ValueExpression<int>.Missing();
        }

        public RetailGroupExpression First() => Item(0, true);

        public RetailGroupExpression Get(int index)
        {
            return Item(index, false);
        }

        private RetailGroupExpression Item(int index, bool first)
        {
            var itemPath = _path.At(index, first);
            if (_notLoaded != null) return new RetailGroupExpression(null, _root, itemPath, _notLoaded.WithPath(itemPath));
            return !_present || index < 0 || index >= _items.Count
                ? new RetailGroupExpression(null, _root, itemPath)
                : new RetailGroupExpression(_items[index], _root, itemPath);
        }
    }

    public sealed class SalesRegionListExpression
    {
        private readonly IReadOnlyList<Generated.Models.SalesRegion> _items;
        private readonly string _root;
        private readonly ExpressionPath _path;
        private readonly bool _present;
        private readonly TeaQLNotLoadedException? _notLoaded;

        public SalesRegionListExpression(
            IReadOnlyList<Generated.Models.SalesRegion>? items,
            string? root = "SalesRegion(null)",
            ExpressionPath? path = null,
            bool present = true,
            TeaQLNotLoadedException? notLoaded = null)
        {
            _items = items ?? new List<Generated.Models.SalesRegion>();
            _root = root ?? "SalesRegion(null)";
            _path = path ?? ExpressionPath.Root("E.entity(<root>)", JsonFieldNamingProfiles.Parse("camelCase"));
            _present = present;
            _notLoaded = notLoaded;
        }

        public static SalesRegionListExpression Missing(string? root = null, ExpressionPath? path = null) =>
            new(new List<Generated.Models.SalesRegion>(), root, path, false);

        public ValueExpression<int> Size()
        {
            if (_notLoaded != null) return ValueExpression<int>.NotLoaded(_notLoaded.WithPath(_path.Operation("Size()")));
            return _present ? new ValueExpression<int>(_items.Count) : ValueExpression<int>.Missing();
        }

        public SalesRegionExpression First() => Item(0, true);

        public SalesRegionExpression Get(int index)
        {
            return Item(index, false);
        }

        private SalesRegionExpression Item(int index, bool first)
        {
            var itemPath = _path.At(index, first);
            if (_notLoaded != null) return new SalesRegionExpression(null, _root, itemPath, _notLoaded.WithPath(itemPath));
            return !_present || index < 0 || index >= _items.Count
                ? new SalesRegionExpression(null, _root, itemPath)
                : new SalesRegionExpression(_items[index], _root, itemPath);
        }
    }

    public sealed class RetailStoreListExpression
    {
        private readonly IReadOnlyList<Generated.Models.RetailStore> _items;
        private readonly string _root;
        private readonly ExpressionPath _path;
        private readonly bool _present;
        private readonly TeaQLNotLoadedException? _notLoaded;

        public RetailStoreListExpression(
            IReadOnlyList<Generated.Models.RetailStore>? items,
            string? root = "RetailStore(null)",
            ExpressionPath? path = null,
            bool present = true,
            TeaQLNotLoadedException? notLoaded = null)
        {
            _items = items ?? new List<Generated.Models.RetailStore>();
            _root = root ?? "RetailStore(null)";
            _path = path ?? ExpressionPath.Root("E.entity(<root>)", JsonFieldNamingProfiles.Parse("camelCase"));
            _present = present;
            _notLoaded = notLoaded;
        }

        public static RetailStoreListExpression Missing(string? root = null, ExpressionPath? path = null) =>
            new(new List<Generated.Models.RetailStore>(), root, path, false);

        public ValueExpression<int> Size()
        {
            if (_notLoaded != null) return ValueExpression<int>.NotLoaded(_notLoaded.WithPath(_path.Operation("Size()")));
            return _present ? new ValueExpression<int>(_items.Count) : ValueExpression<int>.Missing();
        }

        public RetailStoreExpression First() => Item(0, true);

        public RetailStoreExpression Get(int index)
        {
            return Item(index, false);
        }

        private RetailStoreExpression Item(int index, bool first)
        {
            var itemPath = _path.At(index, first);
            if (_notLoaded != null) return new RetailStoreExpression(null, _root, itemPath, _notLoaded.WithPath(itemPath));
            return !_present || index < 0 || index >= _items.Count
                ? new RetailStoreExpression(null, _root, itemPath)
                : new RetailStoreExpression(_items[index], _root, itemPath);
        }
    }

    public sealed class MemberAccountListExpression
    {
        private readonly IReadOnlyList<Generated.Models.MemberAccount> _items;
        private readonly string _root;
        private readonly ExpressionPath _path;
        private readonly bool _present;
        private readonly TeaQLNotLoadedException? _notLoaded;

        public MemberAccountListExpression(
            IReadOnlyList<Generated.Models.MemberAccount>? items,
            string? root = "MemberAccount(null)",
            ExpressionPath? path = null,
            bool present = true,
            TeaQLNotLoadedException? notLoaded = null)
        {
            _items = items ?? new List<Generated.Models.MemberAccount>();
            _root = root ?? "MemberAccount(null)";
            _path = path ?? ExpressionPath.Root("E.entity(<root>)", JsonFieldNamingProfiles.Parse("camelCase"));
            _present = present;
            _notLoaded = notLoaded;
        }

        public static MemberAccountListExpression Missing(string? root = null, ExpressionPath? path = null) =>
            new(new List<Generated.Models.MemberAccount>(), root, path, false);

        public ValueExpression<int> Size()
        {
            if (_notLoaded != null) return ValueExpression<int>.NotLoaded(_notLoaded.WithPath(_path.Operation("Size()")));
            return _present ? new ValueExpression<int>(_items.Count) : ValueExpression<int>.Missing();
        }

        public MemberAccountExpression First() => Item(0, true);

        public MemberAccountExpression Get(int index)
        {
            return Item(index, false);
        }

        private MemberAccountExpression Item(int index, bool first)
        {
            var itemPath = _path.At(index, first);
            if (_notLoaded != null) return new MemberAccountExpression(null, _root, itemPath, _notLoaded.WithPath(itemPath));
            return !_present || index < 0 || index >= _items.Count
                ? new MemberAccountExpression(null, _root, itemPath)
                : new MemberAccountExpression(_items[index], _root, itemPath);
        }
    }

    public sealed class ProductCategoryListExpression
    {
        private readonly IReadOnlyList<Generated.Models.ProductCategory> _items;
        private readonly string _root;
        private readonly ExpressionPath _path;
        private readonly bool _present;
        private readonly TeaQLNotLoadedException? _notLoaded;

        public ProductCategoryListExpression(
            IReadOnlyList<Generated.Models.ProductCategory>? items,
            string? root = "ProductCategory(null)",
            ExpressionPath? path = null,
            bool present = true,
            TeaQLNotLoadedException? notLoaded = null)
        {
            _items = items ?? new List<Generated.Models.ProductCategory>();
            _root = root ?? "ProductCategory(null)";
            _path = path ?? ExpressionPath.Root("E.entity(<root>)", JsonFieldNamingProfiles.Parse("camelCase"));
            _present = present;
            _notLoaded = notLoaded;
        }

        public static ProductCategoryListExpression Missing(string? root = null, ExpressionPath? path = null) =>
            new(new List<Generated.Models.ProductCategory>(), root, path, false);

        public ValueExpression<int> Size()
        {
            if (_notLoaded != null) return ValueExpression<int>.NotLoaded(_notLoaded.WithPath(_path.Operation("Size()")));
            return _present ? new ValueExpression<int>(_items.Count) : ValueExpression<int>.Missing();
        }

        public ProductCategoryExpression First() => Item(0, true);

        public ProductCategoryExpression Get(int index)
        {
            return Item(index, false);
        }

        private ProductCategoryExpression Item(int index, bool first)
        {
            var itemPath = _path.At(index, first);
            if (_notLoaded != null) return new ProductCategoryExpression(null, _root, itemPath, _notLoaded.WithPath(itemPath));
            return !_present || index < 0 || index >= _items.Count
                ? new ProductCategoryExpression(null, _root, itemPath)
                : new ProductCategoryExpression(_items[index], _root, itemPath);
        }
    }

    public sealed class StockItemListExpression
    {
        private readonly IReadOnlyList<Generated.Models.StockItem> _items;
        private readonly string _root;
        private readonly ExpressionPath _path;
        private readonly bool _present;
        private readonly TeaQLNotLoadedException? _notLoaded;

        public StockItemListExpression(
            IReadOnlyList<Generated.Models.StockItem>? items,
            string? root = "StockItem(null)",
            ExpressionPath? path = null,
            bool present = true,
            TeaQLNotLoadedException? notLoaded = null)
        {
            _items = items ?? new List<Generated.Models.StockItem>();
            _root = root ?? "StockItem(null)";
            _path = path ?? ExpressionPath.Root("E.entity(<root>)", JsonFieldNamingProfiles.Parse("camelCase"));
            _present = present;
            _notLoaded = notLoaded;
        }

        public static StockItemListExpression Missing(string? root = null, ExpressionPath? path = null) =>
            new(new List<Generated.Models.StockItem>(), root, path, false);

        public ValueExpression<int> Size()
        {
            if (_notLoaded != null) return ValueExpression<int>.NotLoaded(_notLoaded.WithPath(_path.Operation("Size()")));
            return _present ? new ValueExpression<int>(_items.Count) : ValueExpression<int>.Missing();
        }

        public StockItemExpression First() => Item(0, true);

        public StockItemExpression Get(int index)
        {
            return Item(index, false);
        }

        private StockItemExpression Item(int index, bool first)
        {
            var itemPath = _path.At(index, first);
            if (_notLoaded != null) return new StockItemExpression(null, _root, itemPath, _notLoaded.WithPath(itemPath));
            return !_present || index < 0 || index >= _items.Count
                ? new StockItemExpression(null, _root, itemPath)
                : new StockItemExpression(_items[index], _root, itemPath);
        }
    }

    public sealed class SalesChannelListExpression
    {
        private readonly IReadOnlyList<Generated.Models.SalesChannel> _items;
        private readonly string _root;
        private readonly ExpressionPath _path;
        private readonly bool _present;
        private readonly TeaQLNotLoadedException? _notLoaded;

        public SalesChannelListExpression(
            IReadOnlyList<Generated.Models.SalesChannel>? items,
            string? root = "SalesChannel(null)",
            ExpressionPath? path = null,
            bool present = true,
            TeaQLNotLoadedException? notLoaded = null)
        {
            _items = items ?? new List<Generated.Models.SalesChannel>();
            _root = root ?? "SalesChannel(null)";
            _path = path ?? ExpressionPath.Root("E.entity(<root>)", JsonFieldNamingProfiles.Parse("camelCase"));
            _present = present;
            _notLoaded = notLoaded;
        }

        public static SalesChannelListExpression Missing(string? root = null, ExpressionPath? path = null) =>
            new(new List<Generated.Models.SalesChannel>(), root, path, false);

        public ValueExpression<int> Size()
        {
            if (_notLoaded != null) return ValueExpression<int>.NotLoaded(_notLoaded.WithPath(_path.Operation("Size()")));
            return _present ? new ValueExpression<int>(_items.Count) : ValueExpression<int>.Missing();
        }

        public SalesChannelExpression First() => Item(0, true);

        public SalesChannelExpression Get(int index)
        {
            return Item(index, false);
        }

        private SalesChannelExpression Item(int index, bool first)
        {
            var itemPath = _path.At(index, first);
            if (_notLoaded != null) return new SalesChannelExpression(null, _root, itemPath, _notLoaded.WithPath(itemPath));
            return !_present || index < 0 || index >= _items.Count
                ? new SalesChannelExpression(null, _root, itemPath)
                : new SalesChannelExpression(_items[index], _root, itemPath);
        }
    }

    public sealed class OrderStatusListExpression
    {
        private readonly IReadOnlyList<Generated.Models.OrderStatus> _items;
        private readonly string _root;
        private readonly ExpressionPath _path;
        private readonly bool _present;
        private readonly TeaQLNotLoadedException? _notLoaded;

        public OrderStatusListExpression(
            IReadOnlyList<Generated.Models.OrderStatus>? items,
            string? root = "OrderStatus(null)",
            ExpressionPath? path = null,
            bool present = true,
            TeaQLNotLoadedException? notLoaded = null)
        {
            _items = items ?? new List<Generated.Models.OrderStatus>();
            _root = root ?? "OrderStatus(null)";
            _path = path ?? ExpressionPath.Root("E.entity(<root>)", JsonFieldNamingProfiles.Parse("camelCase"));
            _present = present;
            _notLoaded = notLoaded;
        }

        public static OrderStatusListExpression Missing(string? root = null, ExpressionPath? path = null) =>
            new(new List<Generated.Models.OrderStatus>(), root, path, false);

        public ValueExpression<int> Size()
        {
            if (_notLoaded != null) return ValueExpression<int>.NotLoaded(_notLoaded.WithPath(_path.Operation("Size()")));
            return _present ? new ValueExpression<int>(_items.Count) : ValueExpression<int>.Missing();
        }

        public OrderStatusExpression First() => Item(0, true);

        public OrderStatusExpression Get(int index)
        {
            return Item(index, false);
        }

        private OrderStatusExpression Item(int index, bool first)
        {
            var itemPath = _path.At(index, first);
            if (_notLoaded != null) return new OrderStatusExpression(null, _root, itemPath, _notLoaded.WithPath(itemPath));
            return !_present || index < 0 || index >= _items.Count
                ? new OrderStatusExpression(null, _root, itemPath)
                : new OrderStatusExpression(_items[index], _root, itemPath);
        }
    }

    public sealed class SalesOrderListExpression
    {
        private readonly IReadOnlyList<Generated.Models.SalesOrder> _items;
        private readonly string _root;
        private readonly ExpressionPath _path;
        private readonly bool _present;
        private readonly TeaQLNotLoadedException? _notLoaded;

        public SalesOrderListExpression(
            IReadOnlyList<Generated.Models.SalesOrder>? items,
            string? root = "SalesOrder(null)",
            ExpressionPath? path = null,
            bool present = true,
            TeaQLNotLoadedException? notLoaded = null)
        {
            _items = items ?? new List<Generated.Models.SalesOrder>();
            _root = root ?? "SalesOrder(null)";
            _path = path ?? ExpressionPath.Root("E.entity(<root>)", JsonFieldNamingProfiles.Parse("camelCase"));
            _present = present;
            _notLoaded = notLoaded;
        }

        public static SalesOrderListExpression Missing(string? root = null, ExpressionPath? path = null) =>
            new(new List<Generated.Models.SalesOrder>(), root, path, false);

        public ValueExpression<int> Size()
        {
            if (_notLoaded != null) return ValueExpression<int>.NotLoaded(_notLoaded.WithPath(_path.Operation("Size()")));
            return _present ? new ValueExpression<int>(_items.Count) : ValueExpression<int>.Missing();
        }

        public SalesOrderExpression First() => Item(0, true);

        public SalesOrderExpression Get(int index)
        {
            return Item(index, false);
        }

        private SalesOrderExpression Item(int index, bool first)
        {
            var itemPath = _path.At(index, first);
            if (_notLoaded != null) return new SalesOrderExpression(null, _root, itemPath, _notLoaded.WithPath(itemPath));
            return !_present || index < 0 || index >= _items.Count
                ? new SalesOrderExpression(null, _root, itemPath)
                : new SalesOrderExpression(_items[index], _root, itemPath);
        }
    }

    public sealed class SalesLineListExpression
    {
        private readonly IReadOnlyList<Generated.Models.SalesLine> _items;
        private readonly string _root;
        private readonly ExpressionPath _path;
        private readonly bool _present;
        private readonly TeaQLNotLoadedException? _notLoaded;

        public SalesLineListExpression(
            IReadOnlyList<Generated.Models.SalesLine>? items,
            string? root = "SalesLine(null)",
            ExpressionPath? path = null,
            bool present = true,
            TeaQLNotLoadedException? notLoaded = null)
        {
            _items = items ?? new List<Generated.Models.SalesLine>();
            _root = root ?? "SalesLine(null)";
            _path = path ?? ExpressionPath.Root("E.entity(<root>)", JsonFieldNamingProfiles.Parse("camelCase"));
            _present = present;
            _notLoaded = notLoaded;
        }

        public static SalesLineListExpression Missing(string? root = null, ExpressionPath? path = null) =>
            new(new List<Generated.Models.SalesLine>(), root, path, false);

        public ValueExpression<int> Size()
        {
            if (_notLoaded != null) return ValueExpression<int>.NotLoaded(_notLoaded.WithPath(_path.Operation("Size()")));
            return _present ? new ValueExpression<int>(_items.Count) : ValueExpression<int>.Missing();
        }

        public SalesLineExpression First() => Item(0, true);

        public SalesLineExpression Get(int index)
        {
            return Item(index, false);
        }

        private SalesLineExpression Item(int index, bool first)
        {
            var itemPath = _path.At(index, first);
            if (_notLoaded != null) return new SalesLineExpression(null, _root, itemPath, _notLoaded.WithPath(itemPath));
            return !_present || index < 0 || index >= _items.Count
                ? new SalesLineExpression(null, _root, itemPath)
                : new SalesLineExpression(_items[index], _root, itemPath);
        }
    }

    public sealed class RefundStatusListExpression
    {
        private readonly IReadOnlyList<Generated.Models.RefundStatus> _items;
        private readonly string _root;
        private readonly ExpressionPath _path;
        private readonly bool _present;
        private readonly TeaQLNotLoadedException? _notLoaded;

        public RefundStatusListExpression(
            IReadOnlyList<Generated.Models.RefundStatus>? items,
            string? root = "RefundStatus(null)",
            ExpressionPath? path = null,
            bool present = true,
            TeaQLNotLoadedException? notLoaded = null)
        {
            _items = items ?? new List<Generated.Models.RefundStatus>();
            _root = root ?? "RefundStatus(null)";
            _path = path ?? ExpressionPath.Root("E.entity(<root>)", JsonFieldNamingProfiles.Parse("camelCase"));
            _present = present;
            _notLoaded = notLoaded;
        }

        public static RefundStatusListExpression Missing(string? root = null, ExpressionPath? path = null) =>
            new(new List<Generated.Models.RefundStatus>(), root, path, false);

        public ValueExpression<int> Size()
        {
            if (_notLoaded != null) return ValueExpression<int>.NotLoaded(_notLoaded.WithPath(_path.Operation("Size()")));
            return _present ? new ValueExpression<int>(_items.Count) : ValueExpression<int>.Missing();
        }

        public RefundStatusExpression First() => Item(0, true);

        public RefundStatusExpression Get(int index)
        {
            return Item(index, false);
        }

        private RefundStatusExpression Item(int index, bool first)
        {
            var itemPath = _path.At(index, first);
            if (_notLoaded != null) return new RefundStatusExpression(null, _root, itemPath, _notLoaded.WithPath(itemPath));
            return !_present || index < 0 || index >= _items.Count
                ? new RefundStatusExpression(null, _root, itemPath)
                : new RefundStatusExpression(_items[index], _root, itemPath);
        }
    }

    public sealed class ReturnCreditListExpression
    {
        private readonly IReadOnlyList<Generated.Models.ReturnCredit> _items;
        private readonly string _root;
        private readonly ExpressionPath _path;
        private readonly bool _present;
        private readonly TeaQLNotLoadedException? _notLoaded;

        public ReturnCreditListExpression(
            IReadOnlyList<Generated.Models.ReturnCredit>? items,
            string? root = "ReturnCredit(null)",
            ExpressionPath? path = null,
            bool present = true,
            TeaQLNotLoadedException? notLoaded = null)
        {
            _items = items ?? new List<Generated.Models.ReturnCredit>();
            _root = root ?? "ReturnCredit(null)";
            _path = path ?? ExpressionPath.Root("E.entity(<root>)", JsonFieldNamingProfiles.Parse("camelCase"));
            _present = present;
            _notLoaded = notLoaded;
        }

        public static ReturnCreditListExpression Missing(string? root = null, ExpressionPath? path = null) =>
            new(new List<Generated.Models.ReturnCredit>(), root, path, false);

        public ValueExpression<int> Size()
        {
            if (_notLoaded != null) return ValueExpression<int>.NotLoaded(_notLoaded.WithPath(_path.Operation("Size()")));
            return _present ? new ValueExpression<int>(_items.Count) : ValueExpression<int>.Missing();
        }

        public ReturnCreditExpression First() => Item(0, true);

        public ReturnCreditExpression Get(int index)
        {
            return Item(index, false);
        }

        private ReturnCreditExpression Item(int index, bool first)
        {
            var itemPath = _path.At(index, first);
            if (_notLoaded != null) return new ReturnCreditExpression(null, _root, itemPath, _notLoaded.WithPath(itemPath));
            return !_present || index < 0 || index >= _items.Count
                ? new ReturnCreditExpression(null, _root, itemPath)
                : new ReturnCreditExpression(_items[index], _root, itemPath);
        }
    }

    public static class E
    {
        public static RetailGroupExpression RetailGroup(Generated.Models.RetailGroup? value)
        {
            return new RetailGroupExpression(value, "RetailGroup");
        }

        public static SalesRegionExpression SalesRegion(Generated.Models.SalesRegion? value)
        {
            return new SalesRegionExpression(value, "SalesRegion");
        }

        public static RetailStoreExpression RetailStore(Generated.Models.RetailStore? value)
        {
            return new RetailStoreExpression(value, "RetailStore");
        }

        public static MemberAccountExpression MemberAccount(Generated.Models.MemberAccount? value)
        {
            return new MemberAccountExpression(value, "MemberAccount");
        }

        public static ProductCategoryExpression ProductCategory(Generated.Models.ProductCategory? value)
        {
            return new ProductCategoryExpression(value, "ProductCategory");
        }

        public static StockItemExpression StockItem(Generated.Models.StockItem? value)
        {
            return new StockItemExpression(value, "StockItem");
        }

        public static SalesChannelExpression SalesChannel(Generated.Models.SalesChannel? value)
        {
            return new SalesChannelExpression(value, "SalesChannel");
        }

        public static OrderStatusExpression OrderStatus(Generated.Models.OrderStatus? value)
        {
            return new OrderStatusExpression(value, "OrderStatus");
        }

        public static SalesOrderExpression SalesOrder(Generated.Models.SalesOrder? value)
        {
            return new SalesOrderExpression(value, "SalesOrder");
        }

        public static SalesLineExpression SalesLine(Generated.Models.SalesLine? value)
        {
            return new SalesLineExpression(value, "SalesLine");
        }

        public static RefundStatusExpression RefundStatus(Generated.Models.RefundStatus? value)
        {
            return new RefundStatusExpression(value, "RefundStatus");
        }

        public static ReturnCreditExpression ReturnCredit(Generated.Models.ReturnCredit? value)
        {
            return new ReturnCreditExpression(value, "ReturnCredit");
        }
    }
}