<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# HeadlessAiAdapterCapabilities and IHeadlessAiAdapterCapabilities

## Purpose

An optional, additive capability declaration lets a host discover what an adapter can faithfully represent without assuming that every provider or model exposes the same feature set.

## Contract

- `HeadlessAiAdapterCapabilities` is a flags enum covering text input/output, streaming response, multimodal input/output, structured output, and provider-native tool-call representation.
- `IHeadlessAiAdapterCapabilities` is optional. An adapter that does not implement it has unknown capabilities; absence is not equivalent to `None`.
- The built-in raw-text, JSON, OpenAI Responses, Gemini generateContent, and Anthropic Messages adapters currently declare only `TextInput | TextOutput`.
- `DelegateHeadlessAiAdapter` leaves the declaration unknown because its behavior is supplied by host code.
- `NativeToolCalls` describes preservation of provider-native tool-call payloads as untrusted data. It never authorizes or executes a tool.
- A declaration describes the adapter's public contract, not the feature availability of every model, endpoint, or configuration.

## Ownership

HeadlessAi describes adapter behavior. The host still owns endpoint selection, credentials, provider/model compatibility checks, policy, validation, tool mediation, authorization, and execution.

## Verification

See [HeadlessAiAdapterCapabilityTests](../../tests/TheSingularityWorkshop.HeadlessAi.Tests/HeadlessAiAdapterCapabilityTests.cs) and [Provider adapters](../provider-adapters.md). The tests assert that all built-in text adapters declare only the capabilities they currently implement and that the delegate adapter does not guess.

## Related documentation

- [IHeadlessAiAdapter](IHeadlessAiAdapter.md)
- [Provider adapters](../provider-adapters.md)
- [Architecture boundaries](../architecture-boundaries.md)

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>
