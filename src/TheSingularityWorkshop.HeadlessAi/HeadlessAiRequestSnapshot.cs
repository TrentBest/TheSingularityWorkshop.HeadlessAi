using System.Buffers;
using System.Security.Cryptography;
using System.Text.Json;

namespace TheSingularityWorkshop.HeadlessAi;

/// <summary>
/// Immutable, provider-neutral snapshot of one normalized request and its deterministic identity.
/// The fingerprint identifies the canonical request bytes; it is not authentication, authorization,
/// provider-payload identity, or proof that a request was executed.
/// </summary>
public sealed class HeadlessAiRequestSnapshot
{
    /// <summary>Stable schema identity for the canonical request representation.</summary>
    public const string CurrentSchema = "headlessai.request-snapshot";

    /// <summary>Version of the canonical JSON representation.</summary>
    public const int CurrentVersion = 1;

    private readonly HeadlessAiInput _input;
    private readonly byte[] _canonicalBytes;

    private HeadlessAiRequestSnapshot(HeadlessAiInput input, byte[] canonicalBytes)
    {
        _input = input;
        _canonicalBytes = canonicalBytes;
        Fingerprint = "sha256:" + Convert.ToHexString(SHA256.HashData(canonicalBytes)).ToLowerInvariant();
    }

    /// <summary>The immutable normalized input represented by this snapshot.</summary>
    public HeadlessAiInput Input => _input;

    /// <summary>SHA-256 fingerprint of the exact canonical UTF-8 representation, prefixed with <c>sha256:</c>.</summary>
    public string Fingerprint { get; }

    /// <summary>Returns a defensive copy of the canonical UTF-8 JSON bytes.</summary>
    public byte[] GetCanonicalBytes() => _canonicalBytes.ToArray();

    /// <summary>Creates a canonical snapshot from an already bounded and immutable input.</summary>
    /// <param name="input">Provider-neutral input to snapshot.</param>
    /// <exception cref="ArgumentNullException"><paramref name="input"/> is null.</exception>
    public static HeadlessAiRequestSnapshot Create(HeadlessAiInput input)
    {
        ArgumentNullException.ThrowIfNull(input);

        var buffer = new ArrayBufferWriter<byte>();
        using (var writer = new Utf8JsonWriter(buffer))
        {
            writer.WriteStartObject();
            writer.WriteString("schema", CurrentSchema);
            writer.WriteNumber("version", CurrentVersion);
            writer.WriteString("content", input.Content);
            writer.WriteStartObject("metadata");
            foreach (var pair in input.Metadata.OrderBy(pair => pair.Key, StringComparer.Ordinal))
                writer.WriteString(pair.Key, pair.Value);
            writer.WriteEndObject();
            writer.WriteEndObject();
            writer.Flush();
        }

        return new HeadlessAiRequestSnapshot(input, buffer.WrittenSpan.ToArray());
    }
}
