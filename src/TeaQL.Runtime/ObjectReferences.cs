using System.Text.Json;
using TeaQL.Core;

namespace TeaQL.Runtime;

public interface IObjectReferenceIdentity { long Id { get; } long Version { get; } }
public interface IObjectReferenceCodec
{
    string Protect(UserContext context, string objectType, IObjectReferenceIdentity identity);
    IObjectReferenceIdentity Restore(UserContext context, string reference, string expectedObjectType);
}

public sealed class ObjectReferenceException(string code) : Exception(code)
{
    public string Code { get; } = code;
}

public partial class UserContext
{
    private IObjectReferenceCodec? objectReferenceCodec;
    public IObjectReferenceCodec? ObjectReferenceCodec => Volatile.Read(ref objectReferenceCodec);

    public UserContext WithObjectReferenceCodec(IObjectReferenceCodec codec)
    {
        ArgumentNullException.ThrowIfNull(codec);
        var existing = Interlocked.CompareExchange(ref objectReferenceCodec, codec, null);
        if (existing != null && !ReferenceEquals(existing, codec))
            throw new ObjectReferenceException("REFERENCE_CONFIGURATION");
        return this;
    }

    public string ProtectObjectReference(string type, IObjectReferenceIdentity identity)
    {
        var codec = ObjectReferenceCodec ?? throw new ObjectReferenceException("REFERENCE_UNAVAILABLE");
        try {
            var token = codec.Protect(this, type, identity);
            if (!string.IsNullOrEmpty(token)) return token;
        } catch (ObjectReferenceException) { throw; }
        catch (Exception) { /* Keep implementation diagnostics private. */ }
        throw new ObjectReferenceException("REFERENCE_PROTECT_FAILED");
    }

    public IObjectReferenceIdentity RestoreObjectReference(string token, string type)
    {
        var codec = ObjectReferenceCodec ?? throw new ObjectReferenceException("REFERENCE_UNAVAILABLE");
        try { return codec.Restore(this, token, type) ?? throw new ObjectReferenceException("REFERENCE_RESTORE_FAILED"); }
        catch (ObjectReferenceException) { throw; }
        catch (Exception) { throw new ObjectReferenceException("REFERENCE_RESTORE_FAILED"); }
    }
}

/// <summary>Call-scoped hook for model-aware identity mapping, independent of any crypto package.</summary>
public interface IEntityJsonIdentityBinding
{
    string ReservedName { get; }
    string? Protect(EntityJsonSchema schema, IEntityJsonDocument document, IReadOnlyList<KeyValuePair<string,object?>> fields,
        ObjectLocation location);
    void WarnIncomplete(EntityJsonSchema schema, ObjectLocation location);
    IObjectReferenceIdentity? Restore(EntityJsonSchema schema, JsonElement element,
        IReadOnlyDictionary<string,EntityJsonField> names, ObjectLocation location);
}
