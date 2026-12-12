using System.Globalization;
using System.Text.Json;
using TeaQL.Core;
using TeaQL.Runtime;
using TeaQL.ObjectReference;

try
{
    var context = new ObjectReferenceRuntimeBuilder().EnableObjectReferences().Build().BindContext(new UserContext());
    var binding = new ProtectedEntityJson(context);
    switch (args[0])
    {
        case "issue":
            Console.WriteLine(context.ProtectObjectReference(args[1], new ObjectIdentity(long.Parse(args[2],CultureInfo.InvariantCulture),long.Parse(args[3],CultureInfo.InvariantCulture))));
            break;
        case "restore":
            var identity = context.RestoreObjectReference(Console.ReadLine()!,args[1]);
            Console.WriteLine($"{identity.Id} {identity.Version}");
            break;
        case "write-json":
            Console.WriteLine(binding.Write(OrderItem.From(OrderItem.Schema.Parse(Console.In.ReadToEnd()))));
            break;
        case "read-json":
            var item = OrderItem.From(binding.Read(OrderItem.Schema, Console.In.ReadToEnd()));
            Console.WriteLine(OrderItem.Schema.Serialize(item));
            break;
        default: return 1;
    }
    return 0;
}
catch (ObjectReferenceException error) { Console.Error.WriteLine(error.Code); return 2; }
catch (EntityJsonException error) { Console.Error.WriteLine(error.Code); return 2; }

sealed class OrderItem : IEntityJsonDocument
{
    public static readonly EntityJsonSchema Schema = new("order_item",
        [new("id",EntityJsonKind.Id),new("version",EntityJsonKind.Version),new("quantity",EntityJsonKind.Integer)]);
    public EntityJsonSchema EntityJsonSchema => Schema;
    private readonly Dictionary<string,object?> fields = new();
    public static OrderItem From(Record values)
    {
        var entity = new OrderItem();
        foreach (var (name,value) in values) entity.fields[name] = value.Raw;
        return entity;
    }
    public IEnumerable<KeyValuePair<string,object?>> LoadedJsonFields() => fields;
}
