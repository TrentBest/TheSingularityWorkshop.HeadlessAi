namespace TheSingularityWorkshop.HeadlessAi;

/// <summary>Features an adapter can faithfully represent through its public request/response contract.</summary>
/// <remarks>These flags describe adapter behavior, not every feature offered by a provider or model. A missing optional capability declaration means unknown, not unsupported.</remarks>
[Flags]
public enum HeadlessAiAdapterCapabilities
{
    /// <summary>No capabilities are declared.</summary>
    None = 0,
    /// <summary>The adapter accepts normalized text input.</summary>
    TextInput = 1 << 0,
    /// <summary>The adapter returns normalized text output.</summary>
    TextOutput = 1 << 1,
    /// <summary>The adapter exposes incremental response streaming with documented partial-result semantics.</summary>
    StreamingResponse = 1 << 2,
    /// <summary>The adapter can represent non-text input such as images, audio, or video.</summary>
    MultimodalInput = 1 << 3,
    /// <summary>The adapter can preserve non-text provider output.</summary>
    MultimodalOutput = 1 << 4,
    /// <summary>The adapter can preserve structured output without flattening it into text.</summary>
    StructuredOutput = 1 << 5,
    /// <summary>The adapter can preserve provider-native tool-call payloads as untrusted data; this never means tools are executed.</summary>
    NativeToolCalls = 1 << 6
}

/// <summary>Optional capability declaration for an <see cref="IHeadlessAiAdapter"/>.</summary>
/// <remarks>Adapters that do not implement this interface have unknown capabilities. Declarations do not guarantee that a particular model, endpoint, or configuration enables a feature.</remarks>
public interface IHeadlessAiAdapterCapabilities
{
    /// <summary>Gets the capabilities this adapter can faithfully represent.</summary>
    HeadlessAiAdapterCapabilities Capabilities { get; }
}
