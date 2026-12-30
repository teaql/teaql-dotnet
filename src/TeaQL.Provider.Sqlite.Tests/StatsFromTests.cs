using Microsoft.Data.Sqlite;
using TeaQL.Core;
using TeaQL.DataService;
using TeaQL.Runtime;
using TeaQL.Sql;
using Xunit;
using Record = TeaQL.Core.Record;

namespace TeaQL.Provider.Sqlite.Tests;

public sealed class StatsFromTests
{
    [Fact]
    public async Task KeepsAllMeasuresPerParentAndSlicesGroupsWithinEachParent()
    {
        await using var db = new SqliteConnection("Data Source=:memory:");
        await db.OpenAsync();
        var store = EntityDescriptor.New("Store").TableName("store")
            .Property(PropertyDescriptor.New("id", DataType.I64).Id())
            .Relation(RelationDescriptor.New("orders", "Order").ForeignKey("store").Many());
        var order = EntityDescriptor.New("Order").TableName("order_data")
            .Property(PropertyDescriptor.New("id", DataType.I64).Id())
            .Property(PropertyDescriptor.New("store", DataType.I64))
            .Property(PropertyDescriptor.New("status", DataType.I64))
            .Property(PropertyDescriptor.New("amount", DataType.I64));
        var module = new RuntimeModule().Entity(store).Entity(order);
        var transport = new SqliteTransport(db);
        var executor = new SqlDataServiceExecutor(new SqliteDialect(), transport,
            new MetadataSchemaProvider(module.Metadata.GetEntity));
        await module.IntoContext().WithDataService(executor).EnsureSchemaAsync();
        await transport.ExecuteSqlAsync(new CompiledQuery("INSERT INTO store(id) VALUES(1),(2),(3)", []));
        await transport.ExecuteSqlAsync(new CompiledQuery(
            "INSERT INTO order_data(id,store,status,amount) VALUES(1,1,1,5),(2,1,2,6),(3,1,2,7),(4,2,1,8),(5,2,2,9)", []));

        var child = new SelectQuery("Order").GroupBy("status", "code")
            .Count("orders").Sum("amount", "total").OrderDesc("status");
        var parent = new SelectQuery("Store").OrderAsc("id").Limit(3)
            .StatsFrom("orders", "all", child)
            .StatsFrom("orders", "second", child.Limit(1).Offset(1))
            .StatsFrom("orders", "count", new SelectQuery("Order"), singleResult: true);
        var response = await executor.QueryAsync(new QueryRequest(parent,
            new QueryIntent("inspect store groups", "verify statsFrom parent partitioning")));

        static List<Value> Groups(Record record, string key) => Assert.IsType<Value.ListValue>(record[key]).Values;
        static void Group(Value value, long code, long orders, long total)
        {
            var row = Assert.IsType<Value.ObjectValue>(value).Value;
            Assert.Equal(3, row.Count);
            Assert.Equal(code, row["code"].TryI64());
            Assert.Equal(orders, row["orders"].TryI64());
            Assert.Equal(total, row["total"].TryI64());
        }

        Assert.Equal(3, response.Rows.Count);
        var first = response.Rows[0];
        Assert.Collection(Groups(first, "all"), row => Group(row, 2, 2, 13), row => Group(row, 1, 1, 5));
        Group(Assert.Single(Groups(first, "second")), 1, 1, 5);
        Group(Assert.Single(Groups(response.Rows[1], "second")), 1, 1, 8);
        Assert.Equal(3L, first["count"].TryI64());
        Assert.Empty(Groups(response.Rows[2], "all"));
        Assert.Empty(Groups(response.Rows[2], "second"));
        Assert.Equal(0L, response.Rows[2]["count"].TryI64());
        Assert.Single(child.GroupByItems);
        Assert.Single(child.GroupByAliases);
    }

    [Fact]
    public void RejectsAmbiguousAliasesAndLossyScalarProjections()
    {
        var query = new SelectQuery("Store");
        var orders = new SelectQuery("Order").Count("count");
        query.StatsFrom("orders", "byDay", orders);
        Assert.Throws<ArgumentException>(() => query.StatsFrom("orders", "byDay", orders));
        Assert.Throws<ArgumentException>(() => query.StatsFrom("orders", "one", orders.GroupBy("day"), true));
        Assert.Throws<ArgumentException>(() => query.StatsFrom("orders", "one",
            new SelectQuery("Order").Count("n").Sum("amount", "total"), true));
        var date = new DateOnly(2026, 10, 1);
        Assert.Equal(new Value.DateValue(new DateTime(2026, 10, 1)), Value.FromObject(date));
    }
}
