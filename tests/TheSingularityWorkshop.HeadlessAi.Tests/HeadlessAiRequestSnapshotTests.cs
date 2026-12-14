using System.Text.Json;
using Xunit;

namespace TheSingularityWorkshop.HeadlessAi.Tests;

public sealed class HeadlessAiRequestSnapshotTests
{
    [Fact]
    public void EquivalentInputsWithDifferentMetadataInsertionOrderHaveSameCanonicalBytesAndFingerprint()
    {
        var first = new HeadlessAiInput("summarize this",
            new Dictionary<string, string> { ["zeta"] = "last", ["alpha"] = "first" });
        var second = new HeadlessAiInput("summarize this",
            new Dictionary<string, string> { ["alpha"] = "first", ["zeta"] = "last" });

        var firstSnapshot = HeadlessAiRequestSnapshot.Create(first);
        var secondSnapshot = HeadlessAiRequestSnapshot.Create(second);

        Assert.Equal(firstSnapshot.Fingerprint, secondSnapshot.Fingerprint);
        Assert.Equal(firstSnapshot.GetCanonicalBytes(), secondSnapshot.GetCanonicalBytes());
        Assert.StartsWith("sha256:", firstSnapshot.Fingerprint, StringComparison.Ordinal);
    }

    [Fact]
    public void ContentAndMetadataChangesProduceDifferentFingerprints()
    {
        var baseline = HeadlessAiRequestSnapshot.Create(new HeadlessAiInput("one",
            new Dictionary<string, string> { ["role"] = "reviewer" }));
        var changedContent = HeadlessAiRequestSnapshot.Create(new HeadlessAiInput("two",
            new Dictionary<string, string> { ["role"] = "reviewer" }));
        var changedMetadata = HeadlessAiRequestSnapshot.Create(new HeadlessAiInput("one",
            new Dictionary<string, string> { ["role"] = "implementer" }));

        Assert.NotEqual(baseline.Fingerprint, changedContent.Fingerprint);
        Assert.NotEqual(baseline.Fingerprint, changedMetadata.Fingerprint);
    }

    [Fact]
    public void CanonicalRepresentationMatchesTheVersionOneGoldenVector()
    {
        var snapshot = HeadlessAiRequestSnapshot.Create(new HeadlessAiInput("prompt",
            new Dictionary<string, string> { ["z"] = "2", ["a"] = "1" }));
        const string canonicalJson = "{\\"schema\\":\\"headlessai.request-snapshot\\",\\"version\\":1,\\"content\\":\\"prompt\\",\\"metadata\\":{\\"a\\":\\"1\\",\\"z\\":\\"2\\"}}";

        Assert.Equal(System.Text.Encoding.UTF8.GetBytes(canonicalJson), snapshot.GetCanonicalBytes());
        Assert.Equal("sha256:173042f2b1bb3548f79965edc6d24b0db1d0c20a650412eba45f1eb68bb4ebd0", snapshot.Fingerprint);
    }

    [Fact]
    public void CanonicalRepresentationHasExplicitSchemaVersionAndSortedMetadata()
    {
        var snapshot = HeadlessAiRequestSnapshot.Create(new HeadlessAiInput("prompt",
            new Dictionary<string, string> { ["z"] = "2", ["a"] = "1" }));

        using var document = JsonDocument.Parse(snapshot.GetCanonicalBytes());
        var root = document.RootElement;
        var metadataNames = root.GetProperty("metadata").EnumerateObject().Select(property => property.Name).ToArray();

        Assert.Equal(HeadlessAiRequestSnapshot.CurrentSchema, root.GetProperty("schema").GetString());
        Assert.Equal(HeadlessAiRequestSnapshot.CurrentVersion, root.GetProperty("version").GetInt32());
        Assert.Equal(new[] { "a", "z" }, metadataNames);
    }

    [Fact]
    public void CanonicalBytesAreReturnedAsDefensiveCopies()
    {
        var snapshot = HeadlessAiRequestSnapshot.Create(new HeadlessAiInput("unchanged"));
        var originalFingerprint = snapshot.Fingerprint;
        var firstCopy = snapshot.GetCanonicalBytes();
        firstCopy[0] ^= 0xff;

        Assert.Equal(originalFingerprint, snapshot.Fingerprint);
        Assert.NotEqual(firstCopy, snapshot.GetCanonicalBytes());
    }

    [Fact]
    public void SnapshotRetainsTheImmutableNormalizedInput()
    {
        var sourceMetadata = new Dictionary<string, string> { ["purpose"] = "test" };
        var input = new HeadlessAiInput("prompt", sourceMetadata);
        var snapshot = HeadlessAiRequestSnapshot.Create(input);
        sourceMetadata["purpose"] = "mutated";

        Assert.Same(input, snapshot.Input);
        Assert.Equal("test", snapshot.Input.Metadata["purpose"]);
    }

    [Fact]
    public void CreateRejectsNullInput()
    {
        Assert.Throws<ArgumentNullException>(() => HeadlessAiRequestSnapshot.Create(null!));
    }
}
