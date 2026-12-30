using Generated;
using Generated.Models;
using Generated.Requests;
using Microsoft.Data.Sqlite;
using TeaQL.Core;
using TeaQL.DataService;
using TeaQL.Provider.Sqlite;
using TeaQL.Runtime;
using TeaQL.Sql;

await using var db = new SqliteConnection("Data Source=:memory:");
await db.OpenAsync();
var module = GeneratedRuntimeModule.Module;
var service = new SqlDataServiceExecutor(new SqliteDialect(), new SqliteTransport(db),
    new MetadataSchemaProvider(module.Metadata.GetEntity));
var context = module.IntoContext().WithDataService(service);
await context.EnsureSchemaAsync();
var (a, b) = await Seed.CreateAsync(context);

static SalesOrderRequest OctoberOrders() => Q.SalesOrdersWithMinimalFields()
    .WithBusinessDateGreaterThanOrEqualTo(new DateOnly(2026, 10, 1))
    .WithBusinessDateLessThan(new DateOnly(2026, 11, 1))
    .WithCurrencyCodeIs("CNY")
    .CountAs("orders").SumTotalMinorAs("amount");

static SalesOrderRequest Paid() => OctoberOrders().WithOrderStatusIsPaid();

// One typed parent query. Every child groups, counts and sums in SQLite.
var stores = await Q.RetailStoresWithMinimalFields()
    .SelectStoreCode().OrderByStoreCodeAscending().Limit(20)
    .StatsFromSalesOrdersAs("byStatus", OctoberOrders().GroupByOrderStatusAs("status"))
    .StatsFromSalesOrdersAs("byChannel", Paid().GroupBySalesChannelAs("channel"))
    .StatsFromSalesOrdersAs("byMember", Paid().GroupByMemberAccountAs("member"))
    .StatsFromSalesOrdersAs("byDay", Paid().GroupByBusinessDateAs("day"))
    .Comment("Compare October orders by store")
    .Purpose("Track conversion and paid demand by channel, member and day")
    .ExecuteForListAsync(context);

static void Check(RetailStore store, string alias, string dimension,
    params (string Key, long Orders, long Amount)[] expected)
{
    if (store.DynamicProperties.Get(alias) is not Value.ListValue list || list.Values.Count != expected.Length)
        throw new InvalidOperationException($"{store.StoreCode} {alias} did not return {expected.Length} groups");
    Console.WriteLine($"{store.StoreCode} {alias} ({list.Values.Count} groups)");
    for (int i = 0; i < expected.Length; i++)
    {
        var row = ((Value.ObjectValue)list.Values[i]).Value;
        var key = row[dimension] switch
        {
            Value.TextValue text => text.Value,
            Value.DateValue day => day.Value.ToString("yyyy-MM-dd"),
            var id => id.TryI64().ToString()
        };
        var orders = row["orders"].TryI64();
        var amount = row["amount"].TryI64();
        if (row.Count != 3 || (key, orders, amount) != expected[i])
            throw new InvalidOperationException($"Unexpected {dimension}={key}, orders={orders}, amount={amount}");
        Console.WriteLine($"  {dimension}={key} orders={orders} amount={amount}");
    }
}

if (stores.Count != 3) throw new InvalidOperationException("Expected three stores");
Check(stores[0], "byStatus", "status", ("1001", 1, 10000), ("1003", 1, 20000));
Check(stores[0], "byChannel", "channel", ("1001", 1, 20000));
Check(stores[0], "byMember", "member", (a.ToString(), 1, 20000));
Check(stores[0], "byDay", "day", ("2026-10-02", 1, 20000));
Check(stores[1], "byStatus", "status", ("1003", 2, 120000));
Check(stores[1], "byChannel", "channel", ("1001", 1, 30000), ("1002", 1, 90000));
Check(stores[1], "byMember", "member", (a.ToString(), 1, 90000), (b.ToString(), 1, 30000));
Check(stores[1], "byDay", "day", ("2026-10-03", 1, 30000), ("2026-10-04", 1, 90000));
foreach (var alias in new[] { "byStatus", "byChannel", "byMember", "byDay" })
    Check(stores[2], alias, "");
Console.WriteLine("PASS Case 008 · 3 stores · 4 dimensions");
