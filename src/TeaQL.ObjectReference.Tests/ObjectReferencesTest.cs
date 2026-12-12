using System.Text.Json;
using TeaQL.Core;
using TeaQL.Runtime;
using TeaQL.ObjectReference;
using Xunit;

namespace TeaQL.ObjectReference.Tests;

public sealed class ObjectReferencesTest
{
    const string Key = "AAECAwQFBgcICQoLDA0ODxAREhMUFRYXGBkaGxwdHh8=";
    const string Vector = "tsr1.8PHy8_T19vf4-fr76QZDAHw60nTgCAhlcbWdSWjcDqGnUXUWqz3eO19VtUE";
    sealed class Doc : IEntityJsonDocument
    {
        public static readonly EntityJsonSchema Schema = new("OrderItem", [
            new("id",EntityJsonKind.Id),new("version",EntityJsonKind.Version), new("quantity",EntityJsonKind.Integer),
            new("child",EntityJsonKind.Reference,TargetSchema: () => Schema!),
            new("items",EntityJsonKind.Many,TargetSchema: () => Schema!) ]);
        public bool New { get; set; }
        public EntityJsonSchema EntityJsonSchema => Schema;
        public Dictionary<string,object?> Fields { get; } = new();
        public IEnumerable<KeyValuePair<string,object?>> LoadedJsonFields() => Fields;
    }

    sealed class Codec : IObjectReferenceCodec
    {
        public int Calls;
        public UserContext? Caller;
        public IObjectReferenceIdentity Pair = new ObjectIdentity(3, -2);
        public string Protect(UserContext ctx, string type, IObjectReferenceIdentity id)
        { Calls++; Caller=ctx; Pair=id; return "opaque"; }
        public IObjectReferenceIdentity Restore(UserContext ctx,string token,string type)
        { Calls++; Caller=ctx; if (token != "opaque") throw new ObjectReferenceException("REFERENCE_INVALID"); return Pair; }
    }

    [Fact]
    public void AuthenticatedWireVectorAndMalformedConfiguration()
    {
        const string variable = "TEAQL_SECURE_DOC_REF_KEY";
        var original = Environment.GetEnvironmentVariable(variable);
        try {
            foreach (var invalid in new string?[] { null, "", Key.TrimEnd('='), Key.Replace("8=","9="), Key+" " }) {
                Environment.SetEnvironmentVariable(variable,invalid);
                Assert.Equal("REFERENCE_CONFIGURATION",Assert.Throws<ObjectReferenceException>(() =>
                    new ObjectReferenceRuntimeBuilder().EnableObjectReferences().Build()).Code);
            }
            Environment.SetEnvironmentVariable(variable,Key);
            var host = new ObjectReferenceRuntimeBuilder().EnableObjectReferences().Build();
            var a = host.BindContext(new UserContext()); var b=host.BindContext(new UserContext());
            Assert.Same(a.ObjectReferenceCodec,b.ObjectReferenceCodec);
            var identity = b.RestoreObjectReference(Vector,"order_item");
            Assert.Equal(long.MinValue,identity.Id); Assert.Equal(long.MaxValue,identity.Version);
            string first = a.ProtectObjectReference("order_item",identity);
            Assert.Equal(64,first.Length); Assert.NotEqual(first,a.ProtectObjectReference("order_item",identity));
            Assert.Equal(identity.Id,b.RestoreObjectReference(first,"order_item").Id);
            Assert.Throws<ObjectReferenceException>(()=>a.RestoreObjectReference(first,"OrderItem"));
            foreach (var bad in new[] { Vector+"=", Vector.Replace("tsr1.","tqd1."), Vector[..^1]+"F", Vector.Replace('_','/'),Vector[..^2] })
                Assert.Equal("REFERENCE_INVALID",Assert.Throws<ObjectReferenceException>(()=>a.RestoreObjectReference(bad,"order_item")).Code);
        } finally { Environment.SetEnvironmentVariable(variable,original); }
    }

    [Fact]
    public void SparseGraphKeepsStructureAndUsesScopedCodec()
    {
        var codec = new Codec();
        var ctx = new ObjectReferenceRuntimeBuilder().ObjectReferenceCodec(codec).EnableObjectReferences().Build().BindContext(new());
        var warnings = new List<string>();
        var binding = new ProtectedEntityJson(ctx, p => p.Segments.Count > 0 ? ReferenceInputMode.CreateOrExisting : ReferenceInputMode.ExistingOnly,
            (_,p)=>warnings.Add(p.ModelPath), e=>((Doc)e).New);
        var partial = new Doc { Fields={ ["id"]=4L } };
        var created = new Doc { New=true, Fields={ ["id"]=45L,["version"]=0L,["quantity"]=8 } };
        var root = new Doc { Fields={ ["id"]=2L,["version"]=-3L,["child"]=partial,["items"]=new[]{created} } };
        var json=binding.Write(root);
        using var doc=JsonDocument.Parse(json);
        Assert.Equal("{}",doc.RootElement.GetProperty("child").GetRawText());
        Assert.Equal(8, doc.RootElement.GetProperty("items")[0].GetProperty("quantity").GetInt32());
        Assert.False(doc.RootElement.GetProperty("items")[0].TryGetProperty("_secureDocRef",out _));
        Assert.Equal(new[]{ "child" },warnings);
        Assert.Equal(1,codec.Calls); Assert.Same(ctx,codec.Caller);
        var row=binding.Read(Doc.Schema,json); Assert.Equal(-3L,row["version"].Raw);
        Assert.Equal(2,codec.Calls);
        root.Fields["child"]=2L;
        Assert.Contains("\"child\":{}", binding.Write(root));
        Assert.Contains("\"items\":[]",binding.Write(new Doc {New=true, Fields={["items"]=Array.Empty<Doc>()}}));
    }

    [Theory]
    [InlineData("{\"id\":null}","REFERENCE_RAW_IDENTITY")]
    [InlineData("{\"version\":0,\"_secureDocRef\":\"opaque\"}","REFERENCE_RAW_IDENTITY")]
    [InlineData("{\"_secureDocRef\":\"opaque\",\"_secureDocRef\":\"opaque\"}","REFERENCE_DUPLICATE_MEMBER")]
    [InlineData("{\"id\":1,\"id\":2}","REFERENCE_DUPLICATE_MEMBER")]
    [InlineData("{}","REFERENCE_REQUIRED")]
    [InlineData("{\"_secureDocRef\":null}","REFERENCE_INVALID")]
    [InlineData("{\"_secureDocRef\":\"\"}","REFERENCE_INVALID")]
    [InlineData("{\"_secureDocRef\":42}","REFERENCE_INVALID")]
    public void RawMissingAndMalformedRejectedBeforeCodec(string input,string expected)
    {
        var codec=new Codec(); var p=new ProtectedEntityJson(new UserContext().WithObjectReferenceCodec(codec));
        Assert.Equal(expected,Assert.Throws<EntityJsonException>(()=>p.Read(Doc.Schema,input)).Code);
        Assert.Equal(0,codec.Calls);
    }

    [Fact] public void TypedDtoMemberUsesItsAbsoluteLocationAndPreservesDuplicateMembers()
    {
        var p = new ProtectedEntityJson(new UserContext().WithObjectReferenceCodec(new Codec()),
            at => at.ModelPath == "payload" ? ReferenceInputMode.CreateOnly : ReferenceInputMode.ExistingOnly);
        using var dto = JsonDocument.Parse("""{"extra":{"id":1},"payload":{"quantity":4},"rows":[{"_secureDocRef":"a","_secureDocRef":"b"}]}""");
        Assert.Equal(4L, p.Read(Doc.Schema, dto.RootElement.GetProperty("payload").GetRawText(),
            at:ObjectLocation.Property("payload"))["quantity"].Raw);
        var error = Assert.Throws<EntityJsonException>(() => p.ReadList(Doc.Schema,
            dto.RootElement.GetProperty("rows").GetRawText(), at:ObjectLocation.Property("rows")));
        Assert.Equal("REFERENCE_DUPLICATE_MEMBER",error.Code); Assert.Equal("/rows/0",error.InstancePath);
    }

    [Fact] public void BindingFollowsNestedModeAndValidatesList()
    {
        var p=new ProtectedEntityJson(new UserContext().WithObjectReferenceCodec(new Codec()), loc =>
            loc.Segments.Count == 1 ? ReferenceInputMode.ExistingOnly : ReferenceInputMode.CreateOnly);
        var result=p.ReadList(Doc.Schema,"[{\"_secureDocRef\":\"opaque\",\"child\":{}}]");
        Assert.True(result[0].ContainsKey("child"));
        var e=Assert.Throws<EntityJsonException>(()=>p.ReadList(Doc.Schema,"[{\"_secureDocRef\":\"opaque\",\"child\":\"13\"}]"));
        Assert.Equal("/0/child",e.InstancePath);Assert.Equal("REFERENCE_RAW_IDENTITY",e.Code);
        Assert.Throws<ObjectReferenceException>(()=>new ProtectedEntityJson(new UserContext()));
    }
}
