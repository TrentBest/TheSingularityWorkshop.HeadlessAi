using System.Text.Json.Nodes;
using Xunit;

namespace TheSingularityWorkshop.HeadlessAi.Tests;

public sealed class HeadlessAiAdapterCapabilityTests
{
    public static TheoryData<IHeadlessAiAdapter> BuiltInAdapters => new()
    {
        new RawTextHeadlessAiAdapter(),
        new JsonHeadlessAiAdapter("json-fixture", (_, _) => new JsonObject(), _ => "reply"),
        new OpenAiResponsesAdapter(),
        new GeminiGenerateContentAdapter(),
        new AnthropicMessagesAdapter()
    };

    [Theory]
    [MemberData(nameof(BuiltInAdapters))]
    public void BuiltInTextAdaptersDeclareOnlyTheirImplementedCapabilities(IHeadlessAiAdapter adapter)
    {
        var declaration = Assert.IsAssignableFrom<IHeadlessAiAdapterCapabilities>(adapter);

        Assert.Equal(
            HeadlessAiAdapterCapabilities.TextInput | HeadlessAiAdapterCapabilities.TextOutput,
            declaration.Capabilities);
    }

    [Fact]
    public void DelegateAdapterLeavesCapabilitiesUnknownRatherThanGuessing()
    {
        var adapter = new DelegateHeadlessAiAdapter(
            "custom",
            (_, _) => new HttpRequestMessage(),
            (_, _) => ValueTask.FromResult(
                new HeadlessAiOutput("reply", System.Net.HttpStatusCode.OK, "text/plain")));

        Assert.IsNotAssignableFrom<IHeadlessAiAdapterCapabilities>(adapter);
    }
}
