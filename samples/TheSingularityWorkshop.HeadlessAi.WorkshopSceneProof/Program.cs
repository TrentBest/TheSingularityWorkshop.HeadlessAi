using System.Numerics;
using System.Text.Json;
using TheSingularityWorkshop.Renderer;
using TheSingularityWorkshop.Renderer.VisualizeAdapter;
using TheSingularityWorkshop.Visualize;

const long sourceRevision = 1;
const string sourceId = "headlessai.signal-laboratory";
const string observerId = "headlessai.pages-host";
const string coordinateFrame = "headlessai.signal-laboratory.world";
const string spatialUnit = "metre";

var outputPath = args.Length > 0
    ? Path.GetFullPath(args[0])
    : Path.GetFullPath("artifacts/headlessai-workshop-scene.json");
Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

var observerPosition = new Vector3(0, 2, -8);
var view = new RenderView(
    observerPosition,
    Matrix4x4.CreateLookAt(observerPosition, new Vector3(0, 1, 5), Vector3.UnitY),
    Matrix4x4.CreatePerspectiveFieldOfView(MathF.PI / 3, 16f / 9f, 0.1f, 100f));

var horizons = new[]
{
    new RepresentationHorizonRule(new EventHorizon("Interactive", 3, 12), RepresentationTarget.Interactive),
    new RepresentationHorizonRule(new EventHorizon("Near", 6, 8), RepresentationTarget.Near),
    new RepresentationHorizonRule(new EventHorizon("Distant", 12, 4), RepresentationTarget.Distant),
    new RepresentationHorizonRule(new EventHorizon("Aggregate", 24, 2), RepresentationTarget.Aggregate),
    new RepresentationHorizonRule(new EventHorizon("Semantic", 100, 1), RepresentationTarget.Semantic)
};
var policy = new ObserverRepresentationPolicy(horizons);

var relays = new[]
{
    new Relay("Composition", new Vector3(-3, 0, -4), new Vector4(0.18f, 0.78f, 0.92f, 1)),
    new Relay("Canonical Request Identity", new Vector3(-1, 0, -1), new Vector4(0.38f, 0.86f, 0.62f, 1)),
    new Relay("Protocol Gallery", new Vector3(1, 0, 4), new Vector4(0.94f, 0.66f, 0.24f, 1)),
    new Relay("Host Authority", new Vector3(3, 0, 12), new Vector4(0.76f, 0.52f, 0.94f, 1))
};

var catalog = new VisualizerResourceCatalog();
var geometryId = new RenderResourceId(101);
var geometry = CreateRelayGeometry();
catalog.SetGeometry(new VisualizerResourceId(geometryId.Value), geometry);

var entities = new List<RenderSceneEntity>();
var resources = new List<RenderSceneResource>
{
    new(geometryId, RenderSceneResourceKind.Geometry, sourceRevision)
};
var decisions = new List<object>();

for (var index = 0; index < relays.Length; index++)
{
    var relay = relays[index];
    var materialId = new RenderResourceId((ulong)(201 + index));
    var entityId = new RenderEntityId((ulong)(301 + index));
    catalog.SetMaterial(new VisualizerResourceId(materialId.Value),
        new VisualizerMaterial(1, relay.Color));
    resources.Add(new RenderSceneResource(materialId, RenderSceneResourceKind.Material, sourceRevision));

    var distance = Vector3.Distance(observerPosition, relay.Position);
    var decision = policy.Select(distance);

    // Renderer policy chooses the horizon; the Workshop FSM advances the corresponding
    // computational representation before the accepted scene snapshot is created.
    using var machine = new RendererComputationMachine(
        new RendererComputationContext($"headlessai-{relay.Name}", decision.Representation));
    var selected = machine.Advance();
    var representation = Enum.Parse<RendererRepresentation>(selected.ToString());

    entities.Add(new RenderSceneEntity(
        entityId,
        relay.Name,
        Matrix4x4.CreateScale(1, 1.6f, 1) * Matrix4x4.CreateTranslation(relay.Position),
        geometryId,
        materialId,
        geometry.Indices.Count,
        firstIndex: 0,
        baseVertex: 0,
        representation));

    decisions.Add(new
    {
        relay = relay.Name,
        entityId = entityId.Value,
        distance,
        eventHorizon = decision.Horizon.Name,
        preferredUpdatesPerSecond = decision.UpdatesPerSecond,
        selectedRepresentation = selected.ToString()
    });
}

var snapshot = new RenderSceneSnapshot(
    sourceId,
    sourceRevision,
    coordinateFrame,
    spatialUnit,
    entities,
    resources,
    sourceRevisionId: "headlessai-signal-laboratory-r1");

var envelope = RendererFrameSubmissionExporter.ExportSnapshot(
    snapshot,
    view,
    observerId,
    observerRevision: 1,
    catalog);

using (var document = JsonDocument.Parse(envelope))
{
    var root = document.RootElement;
    if (root.GetProperty("schema").GetString() != "visualize.browser-submission.v1")
        throw new InvalidOperationException("Unexpected Visualize browser submission schema.");
    if (root.GetProperty("source").GetProperty("sourceId").GetString() != sourceId)
        throw new InvalidOperationException("The exported source identity changed.");
    if (root.GetProperty("source").GetProperty("coordinateFrame").GetString() != coordinateFrame ||
        root.GetProperty("source").GetProperty("spatialUnit").GetString() != spatialUnit)
        throw new InvalidOperationException("Spatial provenance was not preserved.");
    if (root.GetProperty("observer").GetProperty("observerId").GetString() != observerId ||
        root.GetProperty("observer").GetProperty("observerRevision").GetInt64() != 1)
        throw new InvalidOperationException("Host observer provenance was not preserved.");
    if (root.GetProperty("commands").GetArrayLength() != relays.Length)
        throw new InvalidOperationException("The exported frame does not contain every semantic relay.");
    if (root.GetProperty("geometries").GetArrayLength() != 1 ||
        root.GetProperty("materials").GetArrayLength() != relays.Length)
        throw new InvalidOperationException("The exported resource catalog is incomplete.");
}

using var artifactDocument = JsonDocument.Parse(envelope);
var artifact = new
{
    schema = "headlessai.workshop-scene-proof.v1",
    producer = sourceId,
    rendererSource = "TheSingularityWorkshop.Renderer",
    visualizeTransport = "visualize.browser-submission.v1",
    decisions,
    submission = artifactDocument.RootElement.Clone()
};
await File.WriteAllTextAsync(outputPath,
    JsonSerializer.Serialize(artifact, new JsonSerializerOptions { WriteIndented = true }));

Console.WriteLine($"PASS: {entities.Count} HeadlessAi semantic relays selected through Renderer + FSM.");
Console.WriteLine("PASS: exact source, observer, coordinate-frame, and spatial-unit provenance preserved.");
Console.WriteLine("PASS: Visualize resolved one geometry and all four material resources.");
Console.WriteLine($"Browser v1 submission: {outputPath}");

static VisualizerGeometry CreateRelayGeometry()
{
    Vector3[] positions =
    [
        new(-0.55f, 0, -0.55f), new(0.55f, 0, -0.55f),
        new(0.55f, 0, 0.55f), new(-0.55f, 0, 0.55f),
        new(-0.30f, 1.4f, -0.30f), new(0.30f, 1.4f, -0.30f),
        new(0.30f, 1.4f, 0.30f), new(-0.30f, 1.4f, 0.30f)
    ];
    var vertices = positions.Select(position =>
        new VisualizerVertex(position, Vector3.Normalize(position + new Vector3(0, 0.2f, 0)),
            Vector2.Zero, Vector4.One)).ToArray();
    uint[] indices =
    [
        0, 2, 1, 0, 3, 2,
        0, 1, 5, 0, 5, 4,
        1, 2, 6, 1, 6, 5,
        2, 3, 7, 2, 7, 6,
        3, 0, 4, 3, 4, 7,
        4, 5, 6, 4, 6, 7
    ];
    return new VisualizerGeometry(1, vertices, indices);
}

sealed record Relay(string Name, Vector3 Position, Vector4 Color);
