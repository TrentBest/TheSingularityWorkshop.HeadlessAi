<!-- The Singularity Workshop moniker -->
<p align="center">
  <a href="https://github.com/TrentBest">
    <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop — animated workshop moniker" width="720" />
  </a>
</p>

# HeadlessAi Gallery

HeadlessAi provides provider-neutral HTTP invocation primitives with explicit endpoint-specific adapters. This gallery separates the explanatory architecture picture from deterministic fixtures that verify request mapping and failure behavior.

## Pages experience — Signal Laboratory

The repository Pages entrypoint is designed as a short cinematic arrival into the **Signal Laboratory**. It presents an animated host → protocol adapter → endpoint path, an interactive three-adapter fixture viewer that pairs illustrative request bodies with accepted response envelopes and provider-specific completion gates, the trust/authority boundary, and links to implementation evidence. The instrument is intentionally offline: no provider credentials, no live network request, and no .NET assembly execution occur in the browser. Public deployment is owner-triggered; CI packaging is not publication.

The Signal Laboratory is an interactive teaching instrument, not a live provider console or a trace of an actual request.

The page carries the shared Workshop **👐 JAZZ HANDS** signature, linking visitors back to the StoryBuilder experience and respecting reduced-motion preferences. The Pages packaging workflow validates the visible marker, return link, and reduced-motion support. It also stamps the artifact with a `build.json` manifest containing the repository, source ref and SHA, workflow, run ID/attempt, and exact run URL. The page reads that manifest to display its artifact provenance. This identifies the source and workflow that produced an artifact; it does not prove public deployment or live runtime behavior.

The current Pages experience is deliberately offline and first-person. Visitors activate three relays, inspect provider-specific pylons, and cross the host-authority gate. The pinned Three.js module renders the browser scene; no Renderer or Visualize runtime integration is claimed. The three provider pylons are deterministic examples; no provider credentials or live network calls are used. Pages deployment remains a separate, explicit owner-triggered action.

### Exact artifact checkpoint

The packaged artifact from [Build/Test/Coverage/Pack run #1076](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/49187976678) was downloaded and inspected. GitHub artifact `github-pages` ID `16707047601` is 13,524 bytes with SHA-256 `b332ef3323bb243bdccb90e995cdb877ed1d08e5515ad90161983b3debe4a9aa`. Its embedded `build.json` matches repository `TrentBest/TheSingularityWorkshop.HeadlessAi`, ref `refs/heads/development`, source SHA `b8f3139da16ab45318f67b9b29dbd0caf16a5f58`, run ID `49187976678`, attempt 1, and the exact workflow URL. The artifact contains the static entrypoint and provenance manifest; it is not a public deployment.

The same verified source includes [canonical request snapshots](request-snapshots.md): a provider-neutral immutable input snapshot with deterministic canonical JSON and SHA-256 identity. The current development head has since added a dedicated [type guide](types/HeadlessAiRequestSnapshot.md) and [UML/use-case page](UML/HeadlessAiRequestSnapshotUML.md); those follow-on documentation and visitor-link changes are awaiting exact-head CI and a refreshed Pages artifact.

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
