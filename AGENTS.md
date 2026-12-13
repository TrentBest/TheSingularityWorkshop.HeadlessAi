<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# HeadlessAi — repository instructions for AI agents

## Before changing code or documentation

1. Read the [FSM_COS Documentation Standard](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/blob/development/DOCUMENTATION_STANDARD.md). It is the normative Workshop standard; do not create a competing local standard.
2. Read this repository's README, documentation index, problem-domain and theory/architecture documents where present.
3. Inspect the current `development` head, open pull requests, relevant source, tests, and CI before making assumptions.
4. Read implementation and tests before changing public contracts. Trace documentation claims to the exact source and test evidence.
5. Keep this file aligned with the actual package boundary. If a behavior is proposed but not implemented, label it as intended or future work.

## Branch and release policy

The permanent branch model is exactly:
- `development` — active work and the next release candidate.
- `master` — the previously released baseline until the owner-authorized release operation replaces it.

Work directly on `development`. Do not create persistent feature or handoff branches. Do not delete branches or rewrite refs. Preserve and inspect existing branch/PR work; do not blindly merge stale snapshots. Do not publish to NuGet unless the owner explicitly authorizes that specific package/version release. Keep publication disabled by default in CI.

## Workshop documentation requirements

- Teach the reader from a recognizable problem to the concept, rationale, diagram/example, implementation, verification, limitations, and next reading.
- Provide end-user guidance and theory that explains why the boundary exists; do not substitute marketing copy for explanation.
- Keep README, quickstarts, type guides, UML/use cases, examples, tests, and source consistent.
- Inventory applicable documentation views and mark not-applicable views with a reason. Do not claim repository-wide generated UML, AST coverage, or runtime evidence unless implemented and verified.
- Identify diagrams as source-derived, human-authored, conceptual, or runtime-captured. Include scope and limitations.
- Mark examples **Verified**, **Source-checked**, or **Conceptual** according to actual evidence.
- Every edited Markdown document must retain the animated moniker at the top and the exact canonical Workshop PNG footer:
  `https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png`
- Never substitute Avatar.jpg, a personal avatar, or an SVG moniker for the footer.

## HeadlessAi-specific boundary

HeadlessAi is the configured endpoint invocation and provider-protocol adapter layer. In the Workshop Autonomous Development Pipeline (ADP), CiAi is the development-pipeline authority and assigns/oversees repository work; HeadlessAi supplies the bounded LLM invocation and, when implemented, resumable one-shot turn contracts. The authenticated host and FSM_Execution retain task lifecycle, evidence acceptance, scheduling, authorization, repository operations, and consequential execution. Preserve the host-owned boundary: the host supplies task intent and credentials and decides what returned content means and what happens next. Do not add a durable conversation store, workflow scheduler, autonomous retry loop, tool execution, repository mutation, permission system, or action executor unless the owner explicitly changes the architecture and the implementation is designed and verified accordingly.

Treat provider responses, metadata, error bodies, and model-produced content as untrusted input. Keep request/response bounds, cancellation, timeout, credential handling, diagnostic redaction, and provider-specific protocol behavior explicit. Do not claim exactly-once invocation or durable idempotency: those policies belong to the host/orchestrator unless a verified contract says otherwise.

## Cross-package and trust boundaries

- ProtocolAi owns application-defined vocabulary and symbol identity.
- GrammarAi owns grammar structure and composition over externally owned protocol references.
- CommandAi owns the generic versioned command-proposal representation and its codec; HeadlessAi must not create a competing operation-proposal schema or codec.
- HeadlessAi owns configured AI endpoint request/response communication and bounded provider-turn invocation contracts when those contracts are implemented and verified.
- The consuming host owns interpretation, trust decisions, policy, authorization, approval, memory/state, and execution.

Do not add sibling package dependencies merely because capabilities compose. Verify the actual public contracts and dependency direction first. Never imply that a valid identity, grammar, proposal, or model response grants authority or executes an action.

## Verification and reporting

- Run the narrowest relevant tests first, then the full repository verification workflow when practical.
- Report exact commit, commands/workflows, pass/fail outcomes, and remaining coverage gaps.
- A build is not proof of release readiness; a green badge is not an explanation of test scope.
- Do not claim live-provider interoperability unless it was actually exercised with the relevant provider and safe test credentials.
- CiAi is the authority overseeing the Workshop ADP. Coordinate HeadlessAi's assigned LLM-turn capability with CiAi's current acceptance criteria and CommandAi's proposal contract. Do not implement CiAi policy, provider-evidence acceptance, host authorization, or workflow lifecycle inside HeadlessAi. Report exact-source evidence to CiAi; a successful provider call is not an ADP acceptance verdict.

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>


## Package-aware release branch semantics — mandatory

Branch meaning depends on whether this package has actually been published, not merely on the existence or name of a branch.

- **Never published:** `development` is the authoritative source of truth. `master` is pre-release scaffolding, not a released-package baseline, and may be identical to `development`. Before the first release, the owner may replace/reset the pre-release `master` tree to the verified, approved `development` candidate. Do not preserve artificial pre-release history as though it represented a NuGet release.
- **Previously published:** `master` must represent the exact source commit corresponding to the latest successfully published NuGet package. `development` remains the active forward-moving source. Do not move `master` merely to make it match newer development work.
- **First release transition:** after the exact candidate has passed its release gates and the owner explicitly authorizes publication, publish that approved candidate. Establish `master` at the exact released source commit. Afterward, development may advance independently.
- **Classification evidence:** verify publication history from the authoritative NuGet feed and release/publish evidence. Do not infer that a package was published from a project file, version string, tag, successful pack job, skipped publish job, or branch name.
- **Branch count:** the permanent target remains exactly `master` and `development`. For an unreleased package, equality is normal and desirable; for a released package, divergence is normal after subsequent development.
- **Authorization boundary:** this policy describes the intended release model; it is not blanket permission to publish, force-push, replace a branch, merge, delete branches, or deploy. Obtain explicit owner authorization for the specific operation. Never publish NuGet packages without explicit authorization.

When auditing, record the package's verified publication state as `never-published` or `published`, the latest published version and source SHA when applicable, both branch SHAs, and the evidence used to classify it. If publication state cannot be verified, mark it `unknown` and preserve both refs until clarified.
