<!-- The Singularity Workshop moniker -->
<p align="center">
  <a href="https://github.com/TrentBest">
    <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop — animated workshop moniker" width="720" />
  </a>
</p>

# Initial agent turns and resumability

HeadlessAi's agent-turn contracts provide a provider-neutral, unnumbered initial record for one bounded model exchange. They preserve task identity, repository and commit provenance, CI evidence references, request fingerprints, raw provider output, and normalized proposals.

They do **not** create an autonomous agent loop. The host remains responsible for conversation storage, scheduling, retries, provider selection, authorization, repository operations, workflow state, and every consequential action.

## The boundary

| Contract | Responsibility |
|---|---|
| `HeadlessAiAgentTurnEnvelope` | Host-supplied task, conversation, repository, branch, commit, prompt, expiry, limits, and evidence references |
| `HeadlessAiAgentTurnRequest` | Validated immutable canonical request shared across provider calls, with a SHA-256 request fingerprint; optionally carries an opaque, host-accepted CiAi report context |
| `HeadlessAiAcceptedCiReportContext` | Exact bounded UTF-8 report bytes, digest, report identity, run/attempt, and candidate binding supplied by the trusted host |
| `HeadlessAiAgentTurnExecutor` | Exactly one provider invocation through a configured `HeadlessAiAgentTemplate` and host-owned `HttpClient` |
| `HeadlessAiAgentTurnResult` | Provider-attributed result, raw response, normalized untrusted proposal, timestamps, and provenance |
| `HeadlessAiAgentOperationProposal` | A bounded structured operation request (operation name, summary, rationale, JSON arguments); it is still untrusted data and grants no authority |
| `HeadlessAiAgentTurnComparison` | Validated collection of independent provider results and explicitly attributed assessments/relationships |
| `HeadlessAiAgentTurnComparisonSnapshot` | Immutable canonical comparison snapshot and fingerprint |
| `HeadlessAiAgentTurnBinaryCodec` | Unnumbered binary framing for request and comparison snapshots over `FSM_Serialization.IBinaryStream` |

A model may return up to 16 structured operation proposals. Each proposal contains a bounded operation identifier, summary, rationale, and JSON-object arguments. The host must compare the operation against its own closed vocabulary and policy; unknown or unauthorized proposals are rejected or escalated. The model cannot set an approval flag, grant itself a capability, or choose its own authority.

The envelope is data, not authority. `AuthorizedBranch` must be a short local branch name with valid Git ref syntax; full Git refs, remote-tracking aliases, malformed names (for example empty path components, `..`, `.lock` suffixes, whitespace, and ref metacharacters), and `master` / `development` are rejected. The host must still verify that the branch exists and is authorized for the task. CI evidence is treated as untrusted, provenance-bearing input; HeadlessAi does not independently verify a CI provider's verdict.

The isolated authorized branch is a **host-managed candidate ref**, not a permanent repository branch. A host may create it for one bounded agent turn or review cycle and discard it after integration or rejection. The repository's maintained branch policy can therefore remain exactly `master` and `development`; HeadlessAi neither creates candidate branches nor decides their retention or deletion. The host must enforce the repository's branch-creation and cleanup policy.

## One provider turn

Create the envelope in the host, validate and snapshot it once, then pass that same request snapshot to each provider executor. Sharing the request guarantees that every provider receives identical canonical input and the same request fingerprint.

```csharp
using System;
using System.Collections.Generic;
using System.Net.Http;
using TheSingularityWorkshop.HeadlessAi;

var now = DateTimeOffset.UtcNow;
var envelope = new HeadlessAiAgentTurnEnvelope
{
    TaskId = "task-42",
    ConversationId = "conversation-7",
    TaskVersion = "implementation-v1",
    CorrelationId = "correlation-42",
    Repository = "owner/repository",
    AuthorizedBranch = "agent/task-42",
    BaseCommitSha = "0123456789abcdef0123456789abcdef01234567",
    Role = "implementation",
    Instructions = "Inspect the supplied task and return a bounded proposal.",
    CanonicalPrompt = "Describe the requested change and any uncertainty.",
    ExpiresAt = now.AddMinutes(30)
};

var request = HeadlessAiAgentTurnRequest.Create(envelope, now);

using var httpClient = new HttpClient();
var profile = new HeadlessAiProfile(
    id: "provider-profile",
    endpoint: new Uri("https://api.openai.com/v1/responses"),
    settings: new Dictionary<string, string> { ["model"] = "configured-model" });

var template = new HeadlessAiAgentTemplate(profile, new OpenAiResponsesAdapter());
var executor = new HeadlessAiAgentTurnExecutor(template, httpClient);
var result = await executor.ExecuteAsync(request);
```

Configure authentication through the host's request-time header provider before running this example. The adapter and endpoint shown target the OpenAI Responses API; the sample omits the credential provider for brevity.

The executor performs one invocation. It does not retry automatically. Host cancellation propagates; the envelope's timeout bounds the invocation. Transport and provider failures are normalized into result data where defined. A malformed or invalid model proposal remains non-actionable; consumers must validate all output independently.

## Supplying an accepted CiAi report

For a CI repair turn, the host may create a `HeadlessAiAcceptedCiReportContext` **only after Foundry has authenticated the delivery, verified the provider artifact and exact run mapping, and accepted the report for the task/candidate**. The report content is carried as opaque UTF-8 JSON text. HeadlessAi does not deserialize the report body, interpret diagnostics, verify a CI verdict, or decide whether the report is trusted.

The host supplies the exact canonical report bytes, their lowercase SHA-256 digest, and the derived report identity separately from the task envelope. The identity must be exactly `sha256:` followed by that lowercase digest; the digest is computed over the complete canonical UTF-8 bytes, not an indented display representation. The context is explicitly limited to the canonical `ciai.test-results.v1` wire schema (distinct from the `ciai.test-results` capability identifier) and also carries the trusted run/attempt/candidate binding from Foundry's acceptance record. The request factory verifies both the digest and its identity derivation over the exact UTF-8 bytes, applies a one-megabyte report-content limit, a 1.5-million UTF-16-character aggregate request limit, and a separate 2,000,000-byte UTF-8 aggregate request limit by default. A host may lower the byte limit for request creation; that local guard is deliberately excluded from the canonical provider payload so it does not change request identity, and requires the candidate SHA to match the current or prior candidate in the envelope. The composite canonical provider request includes both the normal turn envelope and the unchanged report text; the request fingerprint therefore binds both.

```csharp
using System.Security.Cryptography;
using System.Text;

// These values come from Foundry's authenticated, persisted acceptance record.
// reportJson is the exact UTF-8 JSON body returned by CiAi; do not parse/re-serialize it.
var acceptedCiReport = new HeadlessAiAcceptedCiReportContext
{
    // Must equal "sha256:" + the lowercase ReportSha256 value.
    ReportIdentity = hostAcceptedReportIdentity,
    CanonicalReportJson = reportJson,
    ReportSha256 = Convert.ToHexString(
        SHA256.HashData(Encoding.UTF8.GetBytes(reportJson))).ToLowerInvariant(),
    WorkflowRunId = hostAcceptedRunId,
    RunAttempt = hostAcceptedRunAttempt,
    CandidateCommitSha = hostAcceptedCandidateSha
};

var repairRequest = HeadlessAiAgentTurnRequest.Create(
    repairEnvelope, acceptedCiReport, DateTimeOffset.UtcNow);
var repairResult = await executor.ExecuteAsync(repairRequest);
```

The executor attaches the accepted report identity, digest, run/attempt, and candidate SHA to both the normalized proposal and result after parsing the provider response. A model cannot replace these values by echoing forged lineage fields. The proposal remains untrusted and non-executable; Foundry must still validate task/correlation and apply its own authorization and approval policy.

This API verifies byte integrity and consistency with the supplied envelope; it **cannot authenticate that the host actually accepted the report**. Only the Foundry host may construct this context after completing its trust checks. Do not pass raw TRX, an unaccepted artifact, or a caller-asserted verdict. Accepted-report requests are persisted by the binary codec with the report bytes and lineage intact; the frame's request payload limit is two million bytes.

## Resuming a conversation

The host persists the turn result and decides when a later turn is appropriate. To continue a prior exchange, supply both `PriorTurnId` and `PriorCandidateCommitSha` on the next envelope. The pair is validated together; evidence must be bound to the current candidate SHA or the prior candidate SHA.

The host should also supply a new expiry, a host-generated idempotency key where duplicate delivery is possible, and the exact task/conversation version it intends to continue. HeadlessAi does not load history, infer the next task, decide whether a previous result is still acceptable, or prevent duplicate external actions. Those remain host responsibilities.

A request snapshot is immutable after creation. Its canonical JSON payload and fingerprint are the shared input identity; they are not a provider-specific conversation store. Persist the host's conversation history and the returned turn records in the host's chosen storage system.

## Comparing providers

A comparison records independent provider results for one shared task and request fingerprint. It checks that repository, branch, commit, resume, idempotency, issue/PR, and CI evidence provenance agree across results. Provider assessments and finding relationships must identify the included provider turns and findings.

A comparison does not calculate a winner, infer consensus, or convert a model statement into a verified fact. Failed providers may have no assessment. The host interprets disagreement and decides whether to ask another provider, gather evidence, stop, or request human review.

Use `HeadlessAiAgentTurnComparisonSnapshot.Create(comparison)` to validate and capture an immutable canonical snapshot. The snapshot bounds serialized output at 40,000,000 bytes and computes a SHA-256 fingerprint over its canonical payload.

## Binary persistence boundary

The binary codec uses `TheSingularityWorkshop.FSM_Serialization`'s `IBinaryStream` abstraction. During development, HeadlessAi references the sibling `FSM_Serialization` repository's `development` branch source project; it does not consume a published NuGet package. Release packaging may opt into an exact dependency version already published on NuGet.org only after the release gates pass. HeadlessAi does not define a competing stream abstraction or take ownership of the host's storage system.

Each frame contains:

| Field | Size |
|---|---:|
| Magic (`HAIB`) | 4 bytes |
| Frame kind (request or comparison) | 1 byte |
| Frame version (little-endian) | 2 bytes |
| Payload length (signed little-endian) | 4 bytes |
| SHA-256 payload digest | 32 bytes |
| Canonical JSON payload | bounded |

The fixed header is 43 bytes. Request payloads are limited to 2,000,000 bytes; the request factory enforces this same UTF-8 byte ceiling before provider invocation, alongside its separate 1.5-million-character bound. The configurable lower byte ceiling is a host-local creation guard and is not serialized into the canonical provider payload. Comparison payloads are limited to 40,000,000 bytes. Readers validate the magic, kind, version, length, digest, strict UTF-8, schema, provenance, and canonical representation. Partial stream reads are supported.

`PackRequest` / `UnpackRequest` and `PackComparison` / `UnpackComparison` operate on caller-supplied streams. The host owns stream lifetime, storage location, encryption at rest, access control, retention, and concurrency. The SHA-256 digest detects accidental corruption; it is **not a signature or authentication mechanism**. Do not treat a frame from an untrusted source as authentic merely because its digest matches.

Request unpacking requires the caller to supply the current time and revalidates expiry. An expired request cannot be resumed by simply deserializing its bytes. Comparison unpacking reconstructs and validates the snapshot before returning it.

## Limits and security responsibilities

- Keep API keys and other credentials in the host's secret provider, never in prompts, evidence summaries, context references, or persisted turn payloads.
- Treat evidence references, raw provider responses, provider metadata, assessments, and proposals as untrusted data.
- Never execute model-generated commands, patches, URLs, or tool instructions directly.
- Enforce repository permissions and branch authorization in the host; a branch name inside an envelope is a validated claim, not a GitHub permission grant.
- Apply storage encryption, retention, and authorization outside HeadlessAi.
- Configure provider-specific HTTP behavior, endpoint allowlists, and redirect policy on the host-owned transport.
- Do not infer a successful CI or workflow outcome from a model assessment.

For the existing endpoint/profile API, credentials, provider adapters, and transport guidance, see the [Usage Guide](usage.md) and [Security Model](security.md).

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
