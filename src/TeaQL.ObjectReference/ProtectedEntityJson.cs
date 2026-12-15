using System.Collections.Concurrent;
using System.Diagnostics;
using System.Reflection;
using System.Text.Json;
using TeaQL.Core;
using TeaQL.Runtime;

namespace TeaQL.ObjectReference;

public enum ReferenceInputMode { ExistingOnly, CreateOnly, CreateOrExisting }

public sealed class ProtectedEntityJson : IEntityJsonIdentityBinding
{
    public string ReservedName => "_secureDocRef";
    // Released generated classes expose their lifecycle to same-assembly save code via
    // this internal, read-only property. Hosts can supply a native accessor for AOT.
    private static readonly ConcurrentDictionary<Type,Func<IEntityJsonDocument,bool>> Lifecycle = new();
    private readonly Func<IEntityJsonDocument,bool> isNew;
    private readonly UserContext context;
    private readonly Func<ObjectLocation,ReferenceInputMode> modeAt;
    private readonly Action<string,ObjectLocation> warn;

    public ProtectedEntityJson(UserContext context, Func<ObjectLocation,ReferenceInputMode>? modeAt = null,
        Action<string,ObjectLocation>? warn = null, Func<IEntityJsonDocument,bool>? isNew = null)
    {
        if (context?.ObjectReferenceCodec == null) throw new ObjectReferenceException("REFERENCE_UNAVAILABLE");
        this.context = context;
        this.isNew = isNew ?? (document => document is IEntity entity ? entity.IsNew() :
            Lifecycle.GetOrAdd(document.GetType(), type => {
                var flag = type.GetProperty("TeaqlCreationIntent", BindingFlags.Instance | BindingFlags.NonPublic);
                if (flag?.PropertyType != typeof(bool) || flag.GetMethod == null) return _ => false;
                return value => (bool)flag.GetValue(value)!;
            })(document));
        this.modeAt = modeAt ?? (_ => ReferenceInputMode.ExistingOnly);
        this.warn = warn ?? ((type, path) => Trace.TraceWarning("Incomplete object reference for {0} at {1}",type,path.ModelPath));
    }

    public string Write(IEntityJsonDocument entity, JsonFieldNamingProfile? profile = null, ObjectLocation? at = null)
        => entity.EntityJsonSchema.Serialize(entity, profile, this, at);
    public Record Read(EntityJsonSchema schema, string json, JsonFieldNamingProfile? profile = null, ObjectLocation? at = null)
        => schema.Parse(json, profile, this, at);
    public string WriteList(EntityJsonSchema schema, IEnumerable<IEntityJsonDocument> entities, JsonFieldNamingProfile? profile = null, ObjectLocation? at = null)
        => schema.SerializeList(entities, profile, this, at);
    public IReadOnlyList<Record> ReadList(EntityJsonSchema schema, string json, JsonFieldNamingProfile? profile = null, ObjectLocation? at = null)
        => schema.ParseList(json, profile, this, at);

    public void WarnIncomplete(EntityJsonSchema schema, ObjectLocation location) => warn(schema.KsmlType,location);

    public string? Protect(EntityJsonSchema schema, IEntityJsonDocument document,
        IReadOnlyList<KeyValuePair<string,object?>> fields, ObjectLocation location)
    {
        if (isNew(document)) return null;
        long? Read(EntityJsonKind kind)
        {
            var definition = schema.Fields.SingleOrDefault(f => f.Kind == kind);
            if (definition == null) return null;
            var value = fields.FirstOrDefault(p => p.Key == (definition.RecordName ?? definition.CanonicalName)).Value;
            return value switch {
                null => null, long n => n, int n => n, ulong n when n <= long.MaxValue => (long)n,
                _ => throw new ObjectReferenceException("REFERENCE_PROTECT_FAILED")
            };
        }
        var id = Read(EntityJsonKind.Id); var version = Read(EntityJsonKind.Version);
        if (id == null || version == null) { WarnIncomplete(schema,location); return null; }
        return context.ProtectObjectReference(schema.KsmlType, document as IObjectReferenceIdentity ?? new ObjectIdentity(id.Value,version.Value));
    }

    public IObjectReferenceIdentity? Restore(EntityJsonSchema schema, JsonElement element,
        IReadOnlyDictionary<string,EntityJsonField> names, ObjectLocation location)
    {
        JsonElement? token = null;
        var raw = new HashSet<EntityJsonKind>();
        foreach (var field in element.EnumerateObject())
        {
            if (field.NameEquals(ReservedName))
            {
                if (token.HasValue) throw new ObjectReferenceException("REFERENCE_DUPLICATE_MEMBER");
                token = field.Value;
                continue;
            }
            if (names.TryGetValue(field.Name,out var def) && def.Kind is (EntityJsonKind.Id or EntityJsonKind.Version))
            {
                if (!raw.Add(def.Kind)) throw new ObjectReferenceException("REFERENCE_DUPLICATE_MEMBER");
            }
        }
        if (raw.Count != 0) throw new ObjectReferenceException("REFERENCE_RAW_IDENTITY");
        var mode = modeAt(location);
        if (!Enum.IsDefined(mode)) throw new ObjectReferenceException("REFERENCE_INPUT_MODE");
        if (!token.HasValue)
        {
            if (mode == ReferenceInputMode.ExistingOnly) throw new ObjectReferenceException("REFERENCE_REQUIRED");
            return null;
        }
        if (token.Value.ValueKind != JsonValueKind.String || string.IsNullOrEmpty(token.Value.GetString()))
            throw new ObjectReferenceException("REFERENCE_INVALID");
        if (mode == ReferenceInputMode.CreateOnly) throw new ObjectReferenceException("REFERENCE_INPUT_MODE");
        return context.RestoreObjectReference(token.Value.GetString()!, schema.KsmlType);
    }
}
