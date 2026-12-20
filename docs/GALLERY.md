<!-- The Singularity Workshop moniker -->
<p align="center">
  <a href="https://github.com/TrentBest">
    <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop — animated workshop moniker" width="720" />
  </a>
</p>

# HeadlessAi Gallery

HeadlessAi provides provider-neutral HTTP invocation primitives with explicit endpoint-specific adapters. This gallery separates the explanatory architecture picture from deterministic fixtures that verify request mapping and failure behavior.

## Pages experience — Signal Laboratory

The repository Pages entrypoint is a first-person 3D arrival into the **Signal Laboratory**. A silent six-beat opening leads into four interactive domain relays, three provider-specific protocol pylons, and a gated host-authority threshold. The generated `experience.json` publishes StoryBuilder's stable destination identity and exact source revision. The instrument is intentionally offline: no provider credentials, no live network request, and no .NET assembly execution occur in the browser. Every verified push to `development` deploys the packaged Pages artifact through CiAi; pull requests and `master` do not deploy.

The Signal Laboratory is an offline first-person teaching environment, not a live provider console or a trace of an actual request. It does not call providers, request credentials, or execute the .NET assembly.

The page carries the shared Workshop **👐 JAZZ HANDS** signature, linking visitors back to the StoryBuilder experience and respecting reduced-motion preferences. The Pages packaging workflow validates the 3D scene markers, first-person controls, accessibility guide, pinned renderer, six-beat declaration, and embedded module syntax. It generates `build.json` and StoryBuilder `experience.json` with the exact repository, source SHA, run ID/attempt, and run URL. The page reads that manifest to display its artifact provenance. This identifies the source and workflow that produced an artifact; it does not prove browser/device acceptance or live runtime behavior.

The current Pages experience is deliberately offline and first-person. Visitors activate four spatial relays—including the canonical request snapshot—inspect provider-specific pylons, experience a cinematic content-free diagnostics beat, and cross the host-authority gate. The pinned Three.js module renders the browser scene; no Renderer or Visualize runtime integration is claimed. The three provider pylons are deterministic examples; no provider credentials or live network calls are used. Verified `development` pushes deploy automatically after the full build and Pages packaging gates pass; the browser renderer remains a temporary teaching instrument, not production Workshop rendering.

### Latest verified artifact — run #1228

[Build/Test/Coverage/Pack run #1228](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/49490885307) passed on source `5f51978009c5958a09117096eb01d55bb7d6fd40`. The verified package artifact is `headlessai-package` ID `16855078537` (168,278 bytes); the six-beat diagnostics-enhanced Pages artifact is `github-pages` ID `16854893657` (14,644 bytes). Both `verify` and `pages-package` passed. NuGet publication and Pages deployment were skipped. The artifact is available for offline review only; it does not establish browser/device acceptance or a public route.

### Exact artifact checkpoint

The packaged artifact from [Build/Test/Coverage/Pack run #1083](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/49189426487) was downloaded and inspected. GitHub artifact `github-pages` ID `16707796654` is 13,766 bytes with SHA-256 `31120d9c545774b777d5269fdf426683914680feff8c85fba6290bb35606536a`. Its embedded `build.json` matches repository `TrentBest/TheSingularityWorkshop.HeadlessAi`, ref `refs/heads/development`, source SHA `bcd92858004dbe6e93ba469713aa4b83f1f2d1af`, run ID `49189426487`, attempt 1, and the exact workflow URL. The artifact contains the first-person scene, exact build manifest, and generated StoryBuilder `experience.json`; its embedded module passes Node syntax validation. Browser/device acceptance remains pending; the artifact record alone is not evidence of public-route availability.

The verified source includes [canonical request snapshots](request-snapshots.md), the [HeadlessAiRequestSnapshot type guide](types/HeadlessAiRequestSnapshot.md), and its [UML/use-case page](UML/HeadlessAiRequestSnapshotUML.md). It also includes stable [provider response failure codes](types/HeadlessAiProviderResponseException.md) and the corresponding [UML](UML/HeadlessAiProviderResponseExceptionUML.md). Package metadata is 1.0.0; publication remains gated.

## Visual tour

### The endpoint invocation boundary

![HeadlessAi architecture and trust boundaries](assets/headless-ai-architecture.svg)

This authored architecture diagram shows the responsibility split: the host owns intent, permissions, memory, and validation; HeadlessAi maps normalized input to an endpoint protocol and bounds the HTTP response; the provider owns its API and inference. ProtocolAi and GrammarAi are optional host-side helpers, not required dependencies of HeadlessAi's core.

The picture is explanatory artwork—not a live request trace, generated UML, or proof that a remote provider was contacted.

### README journey markers

The SVGs in [section-dividers](assets/section-dividers/) are navigation artwork for the six-part README journey, not implementation diagrams.

### Follow one invocation from intent to decision

![Animated HeadlessAi invocation lifecycle showing host preparation, endpoint adaptation, bounded HTTP transport, response or failure, and host-owned acceptance gates](assets/headless-ai-invocation-lifecycle.svg)

Read the flow from top to bottom:

1. The host chooses the task, endpoint profile, credentials, cancellation policy, and what the result may be used for.
2. HeadlessAi uses the selected adapter to map the endpoint-specific request and extract response content around a bounded HTTP invocation.
3. A call can return content or fail through timeout, transport/HTTP errors, malformed responses, or configured limits. These outcomes must be handled explicitly.
4. The host applies the checks that determine whether the result is structurally acceptable, semantically appropriate, and authorized for any consequential action.

The animation is an authored conceptual walkthrough, not a live trace or a claim that every endpoint has identical failure semantics. The adapter and endpoint contract determine the concrete request and response details.

## See actual behavior

From the repository root:

```bash
dotnet test tests/TheSingularityWorkshop.HeadlessAi.Tests/TheSingularityWorkshop.HeadlessAi.Tests.csproj --configuration Release
dotnet pack src/TheSingularityWorkshop.HeadlessAi/TheSingularityWorkshop.HeadlessAi.csproj --configuration Release
```

The tests use deterministic HTTP fixtures; they do not require paid live-provider calls. They cover adapter request/response behavior, completed versus incomplete provider outcomes, refusal and tool-action rejection, malformed response shapes and JSON, empty responses, timeout and response-size boundaries, and invalid settings. A successful fixture test is not proof of compatibility with every provider API variant.

## Detailed recipe

Start with [Usage](usage.md), then read [Provider Adapters](provider-adapters.md), [Provider Failure Contract](provider-failure-contract.md), [Security Model](security.md), [Architecture Boundaries](architecture-boundaries.md), and [Alpha Readiness](ALPHA_READINESS.md).

---

<p align="center">
  <a href="https://github.com/TrentBest">
    <img src="https://github.com/TrentBest.png?size=200" alt="The Singularity Workshop on GitHub" width="200">
  </a>
</p>

<p align="center">
  <a href="https://github.com/TrentBest">GitHub</a> ·
  <a href="https://coderlegion.com/">Coder Legion</a> ·
  <a href="https://www.patreon.com/c/TheSingularityWorkshop">Patreon</a> ·
  <a href="https://www.paypal.com/donate/?hosted_button_id=3Z7263LCQMV9J">PayPal</a>
  <br>
  <a href="https://github.com/TrentBest/FSM_API">FSM_API</a> ·
  <a href="https://github.com/TrentBest/TheSingularityWorkshop.FSM_Serialization">FSM_Serialization</a> ·
  <a href="https://github.com/TrentBest/WebPage">WebPage</a>
</p>

<p align="center"><em>The Singularity Workshop — Tools for the curious, the bold, and the systemically inclined.</em><br><strong>Because state shouldn't be a mess.</strong><br><em>And because static boundaries are invitations to cause trouble.</em></p>

## Phone-first release review

Start with the [Usage Guide](usage.md) to configure a profile and adapter, send a request, and handle the response. Use [What is HeadlessAi?](WHAT_IS_HEADLESSAI.md) for the core idea and [Architecture Boundaries](architecture-boundaries.md) for the host-owned responsibilities.


<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
