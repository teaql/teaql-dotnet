using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text;
using TeaQL.Runtime;

namespace TeaQL.ObjectReference;

public sealed class ObjectIdentity(long id, long version) : IObjectReferenceIdentity
{
    public long Id { get; } = id;
    public long Version { get; } = version;
}

public sealed class EnvironmentAesGcmObjectReferenceCodec : IObjectReferenceCodec
{
    private static readonly UTF8Encoding Utf8 = new(false, true);
    private readonly byte[] key;
    public EnvironmentAesGcmObjectReferenceCodec()
    {
        var text = Environment.GetEnvironmentVariable("TEAQL_SECURE_DOC_REF_KEY");
        if (text?.Length == 44)
        {
            try {
                var raw = Convert.FromBase64String(text);
                if (raw.Length == 32 && Convert.ToBase64String(raw) == text) { key = raw; return; }
            } catch (FormatException) { }
        }
        throw new ObjectReferenceException("REFERENCE_CONFIGURATION");
    }

    private static byte[] Aad(string type)
    {
        if (string.IsNullOrEmpty(type)) throw new ArgumentException();
        return Utf8.GetBytes("teaql.secure-doc-ref.tsr1\0" + type);
    }

    private static string Format(byte[] envelope) =>
        "tsr1." + Convert.ToBase64String(envelope).TrimEnd('=').Replace('+','-').Replace('/','_');

    public string Protect(UserContext context, string type, IObjectReferenceIdentity identity)
    {
        Span<byte> plain = stackalloc byte[16];
        try {
            var envelope = new byte[44];
            RandomNumberGenerator.Fill(envelope.AsSpan(0,12));
            BinaryPrimitives.WriteInt64BigEndian(plain, identity.Id);
            BinaryPrimitives.WriteInt64BigEndian(plain[8..], identity.Version);
            using var aes = new AesGcm(key,16);
            aes.Encrypt(envelope.AsSpan(0,12), plain, envelope.AsSpan(12,16), envelope.AsSpan(28,16), Aad(type));
            return Format(envelope);
        } catch (Exception) { throw new ObjectReferenceException("REFERENCE_PROTECT_FAILED"); }
        finally { CryptographicOperations.ZeroMemory(plain); }
    }

    public IObjectReferenceIdentity Restore(UserContext context, string token, string type)
    {
        Span<byte> plain = stackalloc byte[16];
        try {
            if (token?.Length != 64 || !token.StartsWith("tsr1.",StringComparison.Ordinal)) throw new FormatException();
            var envelope = Convert.FromBase64String(token[5..].Replace('-','+').Replace('_','/') + "=");
            if (envelope.Length != 44 || Format(envelope) != token) throw new FormatException();
            using var aes = new AesGcm(key,16);
            aes.Decrypt(envelope.AsSpan(0,12), envelope.AsSpan(12,16), envelope.AsSpan(28,16), plain, Aad(type));
            return new ObjectIdentity(BinaryPrimitives.ReadInt64BigEndian(plain), BinaryPrimitives.ReadInt64BigEndian(plain[8..]));
        } catch (Exception) { throw new ObjectReferenceException("REFERENCE_INVALID"); }
        finally { CryptographicOperations.ZeroMemory(plain); }
    }
}

public sealed class ObjectReferenceRuntimeBuilder
{
    private IObjectReferenceCodec? custom;
    private bool enabled;
    public ObjectReferenceRuntimeBuilder EnableObjectReferences() { enabled = true; return this; }
    public ObjectReferenceRuntimeBuilder ObjectReferenceCodec(IObjectReferenceCodec codec)
    { custom = codec ?? throw new ArgumentNullException(nameof(codec)); return this; }
    public ObjectReferenceRuntime Build() => new(custom ?? (enabled ? new EnvironmentAesGcmObjectReferenceCodec() : null));
}

public sealed class ObjectReferenceRuntime(IObjectReferenceCodec? codec)
{
    public UserContext BindContext(UserContext context) => codec == null ? context : context.WithObjectReferenceCodec(codec);
}
