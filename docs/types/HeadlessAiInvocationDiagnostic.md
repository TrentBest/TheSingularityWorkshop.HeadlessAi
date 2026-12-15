<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# HeadlessAiInvocationDiagnostic

## Purpose

A content-free observation of one completed `HeadlessAiAgent.SendAsync` attempt. The record is emitted through the optional `IHeadlessAiDiagnostics` observer.

## Contract

- **Correlation:** a fresh `Guid` identifies each local invocation attempt.
- **Identity:** profile and adapter IDs identify the configured caller.
- **Outcome:** `HeadlessAiInvocationOutcome` distinguishes success, HTTP failure, provider-response failure, timeout, caller cancellation, transport failure, and other invocation failure.
- **Timing:** elapsed duration is measured around the invocation.
- **Protocol status:** HTTP status is included when a response was received.
- **Failure classification:** stable codes are used; provider-response failures preserve the public adapter error code.

## Privacy boundary

The diagnostic record excludes prompts, normalized output, provider response excerpts, endpoint URIs, request headers, credentials, and exception messages. Observer exceptions are suppressed and cannot replace the invocation result.

The observer is not an audit authority or a proof of provider execution. A correlation ID identifies a local attempt only. Hosts own observer thread safety, persistence, retention, access control, and any broader audit policy.

## Configuration

Use the optional constructor parameter, pass the observer through `HeadlessAiAgentTemplate`, or configure it with `HeadlessAi.Configure(...).WithDiagnostics(observer)`.

## Verification

Focused deterministic coverage is in [HeadlessAiInvocationDiagnosticTests.cs](../../tests/TheSingularityWorkshop.HeadlessAi.Tests/HeadlessAiInvocationDiagnosticTests.cs). Exact-head [Build/Test/Coverage/Pack run #1228](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/49490885307) passed on source `5f51978009c5958a09117096eb01d55bb7d6fd40`, including the diagnostics regression suite.

---
<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>
