using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json.Nodes;
using Generated.Models;
using TeaQL.ObjectReference;
using TeaQL.Runtime;

var quantity = 5;
if (args.Length > 1 || (args.Length == 1 &&
    (!int.TryParse(args[0], NumberStyles.None, CultureInfo.InvariantCulture, out quantity) || quantity < 1)))
{
    Console.Error.WriteLine("Supply a quantity between 1 and 2147483647.");
    return 2;
}

const string keyName = "TEAQL_SECURE_DOC_REF_KEY";
if (Environment.GetEnvironmentVariable(keyName) is null)
    Environment.SetEnvironmentVariable(keyName, Convert.ToBase64String(RandomNumberGenerator.GetBytes(32)));

var context = new ObjectReferenceRuntimeBuilder().EnableObjectReferences().Build().BindContext(new UserContext());
var binding = new ProtectedEntityJson(context);
var stored = OrderItem.FromJson("""{"id":"8172","version":"3","quantity":2}""");
var response = binding.Write(stored);
Console.WriteLine($"Loaded: {response}");

var form = JsonNode.Parse(response)!.AsObject();
form["quantity"] = quantity;
var request = form.ToJsonString();
Console.WriteLine($"Submitted: {request}");
SaveOrderLine(binding, stored, request);
Console.WriteLine($"Saved: {binding.Write(stored)}");
return 0;

static void SaveOrderLine(ProtectedEntityJson binding, OrderItem current, string request)
{
    var schema = ((IEntityJsonDocument)current).EntityJsonSchema;
    var edit = OrderItem.FromRecord(binding.Read(schema, request));
    if (edit.Id != current.Id || edit.Version != current.Version)
        throw new InvalidOperationException("The order line has changed. Reload it before editing.");
    if (edit.Quantity is null or < 1 or > int.MaxValue)
        throw new ArgumentException("Quantity must be a positive 32-bit integer.");
    current.Quantity = edit.Quantity;
    current.Version++;
}
