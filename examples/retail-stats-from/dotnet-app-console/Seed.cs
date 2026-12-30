using Generated;
using TeaQL.Runtime;

internal static class Seed
{
    public static async Task<(long A, long B)> CreateAsync(UserContext context)
    {
        const string reason = "Seed case 008 in a fresh in-memory database";
        const string purpose = "Verify store statistics";
        var region = await Q.SalesRegions().Comment(reason).Purpose(purpose).NewEntityAsync(context);
        region.UpdateRetailGroup(1).UpdateRegionCode("EAST").UpdateName("East District");
        await region.AuditAs(reason).SaveAsync(context);

        async Task<long> Store(string code)
        {
            var store = await Q.RetailStores().Comment(reason).Purpose(purpose).NewEntityAsync(context);
            store.UpdateSalesRegion(region.Id!.Value).UpdateStoreCode(code).UpdateName(code).UpdateFloorSqm(800);
            await store.AuditAs(reason).SaveAsync(context);
            return store.Id!.Value;
        }

        async Task<long> Member(string code)
        {
            var member = await Q.MemberAccounts().Comment(reason).Purpose(purpose).NewEntityAsync(context);
            member.UpdateRetailGroup(1).UpdateMemberCode(code);
            await member.AuditAs(reason).SaveAsync(context);
            return member.Id!.Value;
        }

        async Task Order(string no, DateTime date, long store, long member, bool online, bool paid,
                         long amount, string currency = "CNY")
        {
            var order = await Q.SalesOrders().Comment(reason).Purpose(purpose).NewEntityAsync(context);
            order.UpdateRetailStore(store).UpdateMemberAccount(member).UpdateOrderNumber(no)
                .UpdateBusinessDate(date).UpdateCurrencyCode(currency)
                .UpdateTotalMinor(amount).UpdateCostMinor(amount / 2);
            if (online) order.UpdateSalesChannelToOnline(); else order.UpdateSalesChannelToCounter();
            if (paid) order.UpdateOrderStatusToPaid(); else order.UpdateOrderStatusToDraft();
            await order.AuditAs(reason).SaveAsync(context);
        }

        long e1 = await Store("E1"), e2 = await Store("E2");
        await Store("E3");
        long a = await Member("A"), b = await Member("B");
        await Order("O1", new(2026, 10, 2), e1, a, true, true, 20000);
        await Order("O2", new(2026, 10, 2), e1, a, true, false, 10000);
        await Order("O3", new(2026, 10, 3), e2, b, true, true, 30000);
        await Order("O4", new(2026, 10, 4), e2, a, false, true, 90000);
        await Order("O5", new(2026, 11, 1), e1, a, false, true, 70000);
        await Order("O6", new(2026, 10, 4), e2, b, false, true, 60000, "USD");
        return (a, b);
    }
}
