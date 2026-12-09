using System.Collections.ObjectModel;
using System.Text.RegularExpressions;
using System.Text.Json.Serialization;

namespace TheSingularityWorkshop.HeadlessAi;

/// <summary>
/// A self-describing model turn with one unnumbered initial schema. This is a data contract only: it does not authorize
/// tools, repository writes, workflow transitions, or any other operation.
/// </summary>
public sealed record HeadlessAiAgentTurnEnvelope
{
    /// <summary>Initial turn-envelope schema identity.</summary>
    public const string CurrentSchema = "headlessai.agent-turn";

    /// <summary>Stable task identifier owned by the host.</summary>
    public required string TaskId { get; init; }
    /// <summary>Optional host-owned conversation identity for this resumable participant.</summary>
    public string? ConversationId { get; init; }
    /// <summary>Optional host-owned version of the task definition, distinct from the envelope schema version.</summary>
    public string? TaskVersion { get; init; }
    /// <summary>Correlation identifier shared by all exchanges in one task.</summary>
    public required string CorrelationId { get; init; }
    /// <summary>Repository identity in owner/name form.</summary>
    public required string Repository { get; init; }
    /// <summary>Feature branch authorized by the host for the candidate.</summary>
    public required string AuthorizedBranch { get; init; }
    /// <summary>Full commit SHA from which the authorized branch was based.</summary>
    public required string BaseCommitSha { get; init; }
    /// <summary>Current candidate SHA, when a candidate already exists.</summary>
    public string? CandidateCommitSha { get; init; }
    /// <summary>Optional issue URL associated with the task.</summary>
    public string? IssueUrl { get; init; }
    /// <summary>Optional pull request URL associated with the task.</summary>
    public string? PullRequestUrl { get; init; }
    /// <summary>Requested model role label; it does not grant authority.</summary>
    public required string Role { get; init; }
    /// <summary>Task instructions supplied by the host.</summary>
    public required string Instructions { get; init; }
    /// <summary>Canonical prompt shared by providers in a comparison.</summary>
    public required string CanonicalPrompt { get; init; }
    /// <summary>Optional expected response schema description.</summary>
    public string? ResponseSchema { get; init; }
    /// <summary>Absolute expiry after which the host must reject this turn.</summary>
    public required DateTimeOffset ExpiresAt { get; init; }
    /// <summary>Prior turn identifier for a resumable exchange.</summary>
    public string? PriorTurnId { get; init; }
    /// <summary>Prior candidate SHA whose CI result is being continued.</summary>
    public string? PriorCandidateCommitSha { get; init; }
    /// <summary>Host-generated idempotency key for duplicate-delivery protection.</summary>
    public string? IdempotencyKey { get; init; }
    /// <summary>Envelope schema identity.</summary>
    public string Schema { get; init; } = CurrentSchema;
    /// <summary>Resource, retry, concurrency, and timeout bounds.</summary>
    public HeadlessAiAgentTurnLimits Limits { get; init; } = new();
    /// <summary>Untrusted CI evidence references with preserved provenance.</summary>
    public IReadOnlyList<HeadlessAiEvidenceReference> Evidence { get; init; } = Array.Empty<HeadlessAiEvidenceReference>();
    /// <summary>Bounded external context references; content retrieval remains host-owned.</summary>
    public IReadOnlyList<string> ContextReferences { get; init; } = Array.Empty<string>();

    /// <summary>Validates structural bounds and provenance shape before an envelope is sent.</summary>
    public void Validate(DateTimeOffset now)
    {
        ArgumentNullException.ThrowIfNull(Limits);
        ArgumentNullException.ThrowIfNull(Evidence);
        ArgumentNullException.ThrowIfNull(ContextReferences);
        Limits.Validate();
        if (!string.Equals(Schema, CurrentSchema, StringComparison.Ordinal))
            throw new ArgumentException("Unsupported turn envelope schema.", nameof(Schema));
        Require(TaskId, nameof(TaskId), 128);
        if (ConversationId is not null) Require(ConversationId, nameof(ConversationId), 128);
        if (TaskVersion is not null) Require(TaskVersion, nameof(TaskVersion), 128);
        Require(CorrelationId, nameof(CorrelationId), 128);
        Require(Repository, nameof(Repository), 256);
        var repositorySeparator = Repository.IndexOf('/');
        if (repositorySeparator <= 0 || repositorySeparator != Repository.LastIndexOf('/') || repositorySeparator == Repository.Length - 1)
            throw new ArgumentException("Repository must use exactly owner/name form.", nameof(Repository));
        ValidateAuthorizedBranch(AuthorizedBranch, nameof(AuthorizedBranch));
        ValidateSha(BaseCommitSha, nameof(BaseCommitSha));
        if (CandidateCommitSha is not null) ValidateSha(CandidateCommitSha, nameof(CandidateCommitSha));
        if (PriorCandidateCommitSha is not null) ValidateSha(PriorCandidateCommitSha, nameof(PriorCandidateCommitSha));
        if ((PriorTurnId is null) != (PriorCandidateCommitSha is null))
            throw new ArgumentException("Resumable turns must supply both the prior turn ID and prior candidate SHA.");
        Require(Role, nameof(Role), 128);
        Require(Instructions, nameof(Instructions), Limits.MaxInstructionCharacters);
        Require(CanonicalPrompt, nameof(CanonicalPrompt), Limits.MaxPromptCharacters);
        RejectCredentialLikeText(Instructions, nameof(Instructions));
        RejectCredentialLikeText(CanonicalPrompt, nameof(CanonicalPrompt));
        if (ResponseSchema is not null)
        {
            Require(ResponseSchema, nameof(ResponseSchema), 16_384);
            RejectCredentialLikeText(ResponseSchema, nameof(ResponseSchema));
        }
        if (ExpiresAt <= now) throw new ArgumentException("The turn envelope has expired.", nameof(ExpiresAt));
        if (ExpiresAt - now > Limits.MaxLifetime)
            throw new ArgumentException("The turn expiry exceeds the configured maximum lifetime.", nameof(ExpiresAt));
        if (Evidence.Count > Limits.MaxEvidenceItems)
            throw new ArgumentException("Evidence item count exceeds the configured limit.", nameof(Evidence));
        if (ContextReferences.Count > Limits.MaxContextReferences)
            throw new ArgumentException("Context reference count exceeds the configured limit.", nameof(ContextReferences));
        foreach (var item in Evidence)
        {
            ArgumentNullException.ThrowIfNull(item);
            item.Validate(Repository);
            var matchesCurrent = CandidateCommitSha is not null &&
                string.Equals(item.CommitSha, CandidateCommitSha, StringComparison.OrdinalIgnoreCase);
            var matchesPrior = PriorCandidateCommitSha is not null &&
                string.Equals(item.CommitSha, PriorCandidateCommitSha, StringComparison.OrdinalIgnoreCase);
            if (!matchesCurrent && !matchesPrior)
                throw new ArgumentException("CI evidence must be bound to the current or prior candidate SHA.", nameof(Evidence));
        }
        foreach (var reference in ContextReferences)
        {
            Require(reference, nameof(ContextReferences), Limits.MaxReferenceCharacters);
            RejectCredentialLikeText(reference, nameof(ContextReferences));
        }
        if (IssueUrl is not null) ValidateHttpsUrl(IssueUrl, nameof(IssueUrl));
        if (PullRequestUrl is not null) ValidateHttpsUrl(PullRequestUrl, nameof(PullRequestUrl));
        foreach (var item in Evidence)
            if (item.BoundedSummary is not null) RejectCredentialLikeText(item.BoundedSummary, nameof(Evidence));
        if (PriorTurnId is not null) Require(PriorTurnId, nameof(PriorTurnId), 128);
        if (IdempotencyKey is not null) Require(IdempotencyKey, nameof(IdempotencyKey), 256);
    }

    internal static void ValidateAcceptedReportLineage(
        string? identity, string? digest, string? runId, int? attempt, string? candidateSha)
    {
        var any = identity is not null || digest is not null || runId is not null || attempt is not null || candidateSha is not null;
        if (!any) return;
        if (string.IsNullOrWhiteSpace(identity) || identity.Length > 256 ||
            !Regex.IsMatch(digest ?? string.Empty, "^[0-9a-fA-F]{64}$", RegexOptions.CultureInvariant) ||
            !string.Equals(identity, "sha256:" + digest, StringComparison.Ordinal) ||
            string.IsNullOrWhiteSpace(runId) || runId.Length > 128 || attempt is null or < 1 ||
            !Regex.IsMatch(candidateSha ?? string.Empty, "^[0-9a-fA-F]{40}$", RegexOptions.CultureInvariant))
            throw new ArgumentException("Accepted report lineage must be complete, bounded, and bind identity to its SHA-256 digest.");
    }

    internal static void ValidateAuthorizedBranch(string branch, string name)
    {
        Require(branch, name, 256);
        if (branch.StartsWith("refs/", StringComparison.OrdinalIgnoreCase) ||
            branch.StartsWith("origin/", StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("AuthorizedBranch must be a short local branch name, not a Git ref or remote-tracking name.", name);
        if (string.Equals(branch, "master", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(branch, "development", StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Agent turns must target an isolated feature branch, never master or development.", name);

        // Apply the structural rules from git-check-ref-format to the short local name.
        // The host still verifies that the branch exists and is authorized for this task.
        var components = branch.Split('/');
        var invalid = branch.StartsWith('/') || branch.EndsWith('/') ||
            branch.Contains("//", StringComparison.Ordinal) ||
            branch.Contains("..", StringComparison.Ordinal) ||
            branch.Contains("@{", StringComparison.Ordinal) ||
            branch.EndsWith('.') ||
            string.Equals(branch, "@", StringComparison.Ordinal) ||
            branch.Any(character => char.IsControl(character) || char.IsWhiteSpace(character) ||
                character is '~' or '^' or ':' or '?' or '*' or '[' or '\\') ||
            components.Any(component => component.StartsWith('.') ||
                component.EndsWith(".lock", StringComparison.OrdinalIgnoreCase));
        if (invalid)
            throw new ArgumentException("AuthorizedBranch must use valid short Git branch-name syntax.", name);
    }

    private static void Require(string value, string name, int max)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Length > max)
            throw new ArgumentException($"{name} must contain between 1 and {max} characters.", name);
    }

    internal static void RejectCredentialLikeText(string value, string name)
    {
        if (ContainsCredentialLikeMaterial(value))
            throw new ArgumentException("Prompt and evidence payloads must not contain credentials; use the host-managed header provider.", name);
    }

    internal static bool ContainsCredentialLikeMaterial(string value)
    {
        if (string.IsNullOrEmpty(value)) return false;

        string[] patterns =
        [
            @"(?i)\bBearer\s+\S{12,}",
            @"(?i)(?:^|[^A-Za-z0-9])(?:x[_-]?api[_-]?key|api[_-]?token|auth[_-]?token|id[_-]?token|session[_-]?token|access[_-]?token|refresh[_-]?token|client[_-]?secret|private[_-]?key|secret[_-]?key|x-amz-credential|x-amz-security-token|x-amz-signature|authorization|credential|password|token|key|signature|sig|jwt|sas|secret)\s*[:=]\s*['"" ]?[^\s,'"" ]{8,}",
            @"(?i)['""](?:authorization|api[_-]?key|access[_-]?token|refresh[_-]?token|client[_-]?secret|private[_-]?key|secret[_-]?key|password|credential|secret|x-amz-credential|x-amz-security-token|x-amz-signature)['""]\s*:",
            @"\b(?:gh[pousr]_[A-Za-z0-9]{20,}|sk-[A-Za-z0-9]{20,})\b"
        ];
        if (patterns.Any(pattern => Regex.IsMatch(value, pattern, RegexOptions.CultureInvariant)))
            return true;

        // Free-text fields can contain URLs. Apply the same URI-level user-info and
        // query-name checks used for the dedicated IssueUrl/PullRequestUrl/SourceUrl fields.
        foreach (Match match in Regex.Matches(value, @"https?://[^\s<>""']+", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant))
        {
            var candidate = match.Value.TrimEnd('.', ',', ';', ':', '!', '?', ')', ']', '}');
            if (Uri.TryCreate(candidate, UriKind.Absolute, out var uri) &&
                (!string.IsNullOrEmpty(uri.UserInfo) || HasCredentialQueryParameter(uri)))
                return true;
        }

        return false;
    }

    internal static bool IsCredentialFieldName(string key)
    {
        if (string.IsNullOrWhiteSpace(key)) return false;
        var normalized = Regex.Replace(key, "[^A-Za-z0-9]", string.Empty);
        string[] aliases =
        [
            "authorization", "apikey", "accesstoken", "refreshtoken", "authtoken",
            "apitoken", "idtoken", "sessiontoken", "securitytoken", "clientsecret",
            "privatekey", "secretkey", "credential", "password", "secret",
            "signature", "xamzcredential", "xamzsignature", "xamzsecuritytoken"
        ];

        return aliases.Any(alias => normalized.Contains(alias, StringComparison.OrdinalIgnoreCase)) ||
            normalized.Equals("token", StringComparison.OrdinalIgnoreCase) ||
            normalized.Equals("key", StringComparison.OrdinalIgnoreCase) ||
            normalized.Equals("sig", StringComparison.OrdinalIgnoreCase) ||
            normalized.Equals("jwt", StringComparison.OrdinalIgnoreCase) ||
            normalized.Equals("sas", StringComparison.OrdinalIgnoreCase);
    }

    private static void ValidateSha(string sha, string name)
    {
        if (sha is null || !Regex.IsMatch(sha, "^[0-9a-fA-F]{40}$", RegexOptions.CultureInvariant))
            throw new ArgumentException($"{name} must be a full 40-character commit SHA.", name);
    }

    internal static void ValidateHttpsUrl(string value, string name)
    {
        if (value.Length > 2_048 ||
            !Uri.TryCreate(value, UriKind.Absolute, out var uri) ||
            uri.Scheme != Uri.UriSchemeHttps)
            throw new ArgumentException($"{name} must be an absolute HTTPS URL limited to 2048 characters.", name);

        if (!string.IsNullOrEmpty(uri.UserInfo) || HasCredentialQueryParameter(uri))
            throw new ArgumentException($"{name} must not contain embedded credentials or credential-bearing query parameters.", name);
    }

    private static bool HasCredentialQueryParameter(Uri uri)
    {
        string[] credentialNames =
        [
            "apikey", "xapikey", "key", "token", "apitoken", "authtoken",
            "accesstoken", "refreshtoken", "idtoken", "sessiontoken", "securitytoken",
            "accesskey", "privatekey", "secretkey", "clientsecret",
            "password", "secret", "authorization", "bearer", "jwt",
            "credential", "signature", "sig", "sas",
            "xamzcredential", "xamzsecuritytoken", "xamzsignature"
        ];

        foreach (var pair in uri.Query.TrimStart('?').Split('&', StringSplitOptions.RemoveEmptyEntries))
        {
            var separator = pair.IndexOf('=');
            var rawName = separator < 0 ? pair : pair[..separator];
            var name = Uri.UnescapeDataString(rawName).Replace("_", string.Empty).Replace("-", string.Empty);
            if (credentialNames.Contains(name, StringComparer.OrdinalIgnoreCase))
                return true;
        }

        return false;
    }
}

/// <summary>Explicit resource and time bounds for a single model turn.</summary>
public sealed record HeadlessAiAgentTurnLimits
{
    /// <summary>Maximum instruction text length.</summary>
    public int MaxInstructionCharacters { get; init; } = 16_384;
    /// <summary>Maximum canonical prompt length.</summary>
    public int MaxPromptCharacters { get; init; } = 64_000;
    /// <summary>Maximum number of evidence references.</summary>
    public int MaxEvidenceItems { get; init; } = 64;
    /// <summary>Maximum number of context references.</summary>
    public int MaxContextReferences { get; init; } = 128;
    /// <summary>Maximum length of each context reference.</summary>
    public int MaxReferenceCharacters { get; init; } = 2_048;
    /// <summary>Maximum serialized envelope length in UTF-16 characters before transport.</summary>
    public int MaxSerializedEnvelopeCharacters { get; init; } = 1_500_000;
    /// <summary>Host-local maximum serialized envelope length in UTF-8 bytes; cannot exceed the binary request-frame limit.</summary>
    [JsonIgnore]
    public int MaxSerializedEnvelopeBytes { get; init; } = HeadlessAiAgentTurnBinaryCodec.MaxRequestPayloadBytes;
    /// <summary>Maximum allowed envelope lifetime from validation time.</summary>
    public TimeSpan MaxLifetime { get; init; } = TimeSpan.FromHours(2);
    /// <summary>Per-provider invocation timeout.</summary>
    public TimeSpan Timeout { get; init; } = TimeSpan.FromMinutes(2);
    /// <summary>Maximum provider attempts permitted by the host policy.</summary>
    public int MaxProviderAttempts { get; init; } = 1;
    /// <summary>Maximum provider fan-out concurrency permitted by the host policy.</summary>
    public int MaxConcurrentProviders { get; init; } = 4;

    internal void Validate()
    {
        if (MaxInstructionCharacters <= 0 || MaxPromptCharacters <= 0 || MaxEvidenceItems < 0 ||
            MaxContextReferences < 0 || MaxReferenceCharacters <= 0 || MaxSerializedEnvelopeCharacters <= 0 ||
            MaxSerializedEnvelopeBytes <= 0 || MaxSerializedEnvelopeBytes > HeadlessAiAgentTurnBinaryCodec.MaxRequestPayloadBytes || MaxLifetime <= TimeSpan.Zero ||
            Timeout <= TimeSpan.Zero || Timeout > TimeSpan.FromMilliseconds(uint.MaxValue - 1d) ||
            MaxProviderAttempts < 1 || MaxConcurrentProviders < 1)
            throw new ArgumentOutOfRangeException(nameof(HeadlessAiAgentTurnLimits), "Turn limits must be positive (counts may be zero where documented).");
    }
}

/// <summary>
/// A provenance-bearing reference to CI evidence. Evidence content is untrusted input and is never
/// interpreted as authorization or as a verified CI verdict by HeadlessAi.
/// </summary>
public sealed record HeadlessAiEvidenceReference
{
    /// <summary>Repository identity reported by the CI evidence source.</summary>
    public required string Repository { get; init; }
    /// <summary>Full SHA to which this evidence applies.</summary>
    public required string CommitSha { get; init; }
    /// <summary>CI provider's workflow run identifier.</summary>
    public required string WorkflowRunId { get; init; }
    /// <summary>Workflow run attempt number.</summary>
    public required int Attempt { get; init; }
    /// <summary>Workflow display name.</summary>
    public required string WorkflowName { get; init; }
    /// <summary>Optional job name within the workflow.</summary>
    public string? JobName { get; init; }
    /// <summary>Optional step name within the job.</summary>
    public string? StepName { get; init; }
    /// <summary>CI-reported conclusion, preserved as untrusted source data.</summary>
    public required string Conclusion { get; init; }
    /// <summary>HTTPS URL of the source evidence.</summary>
    public required string SourceUrl { get; init; }
    /// <summary>Time at which the host observed this evidence.</summary>
    public required DateTimeOffset ObservedAt { get; init; }
    /// <summary>Optional bounded evidence excerpt; may contain untrusted text.</summary>
    public string? BoundedSummary { get; init; }

    internal void Validate(string expectedRepository)
    {
        if (!string.Equals(Repository, expectedRepository, StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Evidence repository does not match the turn repository.", nameof(Repository));
        if (!Regex.IsMatch(CommitSha ?? string.Empty, "^[0-9a-fA-F]{40}$", RegexOptions.CultureInvariant))
            throw new ArgumentException("Evidence must identify a full commit SHA.", nameof(CommitSha));
        if (string.IsNullOrWhiteSpace(WorkflowRunId) || WorkflowRunId.Length > 128)
            throw new ArgumentException("Workflow run ID is required and bounded.", nameof(WorkflowRunId));
        if (Attempt < 1) throw new ArgumentOutOfRangeException(nameof(Attempt));
        if (string.IsNullOrWhiteSpace(WorkflowName) || WorkflowName.Length > 256)
            throw new ArgumentException("Workflow name is required and bounded.", nameof(WorkflowName));
        if (JobName?.Length > 256)
            throw new ArgumentException("Job name exceeds 256 characters.", nameof(JobName));
        if (StepName?.Length > 256)
            throw new ArgumentException("Step name exceeds 256 characters.", nameof(StepName));
        if (string.IsNullOrWhiteSpace(Conclusion) || Conclusion.Length > 64)
            throw new ArgumentException("Conclusion is required and bounded.", nameof(Conclusion));
        if (string.IsNullOrWhiteSpace(SourceUrl))
            throw new ArgumentException("Evidence source must be an absolute HTTPS URL limited to 2048 characters.", nameof(SourceUrl));
        HeadlessAiAgentTurnEnvelope.ValidateHttpsUrl(SourceUrl, nameof(SourceUrl));
        if (BoundedSummary?.Length > 16_384)
            throw new ArgumentException("Evidence summary exceeds 16384 characters.", nameof(BoundedSummary));
    }
}

/// <summary>
/// A normalized model proposal. Every field remains untrusted data; consumers must independently
/// validate it and apply host-owned authorization before taking any action.
/// </summary>
public sealed record HeadlessAiAgentTurnProposal
{
    /// <summary>Model-proposed diagnosis; not a verified fact.</summary>
    public string? Diagnosis { get; init; }
    /// <summary>Model-proposed patch intent; not an executable patch.</summary>
    public string? PatchIntent { get; init; }
    /// <summary>Questions the model proposes asking the host or owner.</summary>
    public IReadOnlyList<string> Questions { get; init; } = Array.Empty<string>();
    /// <summary>Structured, untrusted operation proposals for the host to classify and authorize.</summary>
    public IReadOnlyList<HeadlessAiAgentOperationProposal> Operations { get; init; } = Array.Empty<HeadlessAiAgentOperationProposal>();
    /// <summary>Model-reported confidence in the proposal, from zero to one.</summary>
    public double? Confidence { get; init; }
    /// <summary>Model-reported uncertainty and missing information.</summary>
    public string? Uncertainty { get; init; }
    /// <summary>Reason to stop or request human intervention.</summary>
    public string? StopOrEscalateReason { get; init; }
    /// <summary>Suggested operational status for the host to evaluate; it does not change workflow state.</summary>
    public string? OperationalStatus { get; init; }
    /// <summary>Concise description of the work currently being performed or proposed by the agent.</summary>
    public string? CurrentAction { get; init; }
    /// <summary>Current blocker reported by the model; it is not independently verified.</summary>
    public string? Blocker { get; init; }
    /// <summary>When or under what condition the host should next update the operational status.</summary>
    public string? NextExpectedUpdate { get; init; }
    /// <summary>Human decision or authorization requested by the model.</summary>
    public string? HumanDecisionRequired { get; init; }
    /// <summary>Canonical accepted report schema identifier attached by the host boundary.</summary>
    public string? AcceptedReportSchema { get; init; }
    /// <summary>Host-bound accepted report identity attached after provider normalization; never trusted from model output.</summary>
    public string? AcceptedReportIdentity { get; init; }
    /// <summary>Fingerprint of the authenticated outer notice and durable receipt, distinct from report bytes.</summary>
    public string? AcceptedReportNoticeIdentitySha256 { get; init; }
    /// <summary>Digest of the exact accepted report bytes supplied to this turn.</summary>
    public string? AcceptedReportSha256 { get; init; }
    /// <summary>Accepted report workflow run identity supplied by the host.</summary>
    public string? AcceptedReportWorkflowRunId { get; init; }
    /// <summary>Accepted report workflow attempt supplied by the host.</summary>
    public int? AcceptedReportRunAttempt { get; init; }
    /// <summary>Candidate SHA to which the accepted report is bound.</summary>
    public string? AcceptedReportCandidateCommitSha { get; init; }
    /// <summary>Host-accepted CI verdict attached after provider normalization.</summary>
    public string? AcceptedReportVerdict { get; init; }
    /// <summary>Fingerprint of the independently observed nested TRX source artifact.</summary>
    public string? AcceptedReportSourceArtifactIdentitySha256 { get; init; }
    /// <summary>Digest of the authoritative workflow-evidence v2 packet that gated repair.</summary>
    public string? AcceptedReportAuthoritativeWorkflowEvidenceSha256 { get; init; }

    /// <summary>Validates proposal bounds without treating any field as trusted or executable.</summary>
    public void Validate()
    {
        ArgumentNullException.ThrowIfNull(Questions);
        ArgumentNullException.ThrowIfNull(Operations);
        if (Operations.Count > 16 || Operations.Any(operation => operation is null))
            throw new ArgumentException("At most 16 non-null operation proposals are supported.", nameof(Operations));
        foreach (var operation in Operations)
            operation.Validate();
        if (Confidence is < 0 or > 1 || (Confidence.HasValue && double.IsNaN(Confidence.Value)))
            throw new ArgumentOutOfRangeException(nameof(Confidence), "Confidence must be between zero and one.");
        if (Questions.Count > 64 || Questions.Any(q => string.IsNullOrWhiteSpace(q) || q.Length > 2_048))
            throw new ArgumentException("Questions must be non-empty and limited to 2048 characters each (maximum 64).", nameof(Questions));
        Check(Diagnosis, 16_384, nameof(Diagnosis));
        Check(PatchIntent, 16_384, nameof(PatchIntent));
        Check(Uncertainty, 4_096, nameof(Uncertainty));
        Check(StopOrEscalateReason, 4_096, nameof(StopOrEscalateReason));
        Check(OperationalStatus, 2_048, nameof(OperationalStatus));
        Check(CurrentAction, 2_048, nameof(CurrentAction));
        Check(Blocker, 4_096, nameof(Blocker));
        Check(NextExpectedUpdate, 2_048, nameof(NextExpectedUpdate));
        Check(HumanDecisionRequired, 4_096, nameof(HumanDecisionRequired));
        if ((AcceptedReportSchema is null) != (AcceptedReportIdentity is null) ||
            (AcceptedReportSchema is not null && AcceptedReportSchema != HeadlessAiAcceptedCiReportContext.RequiredSchema))
            throw new ArgumentException("Accepted report schema is not supported.", nameof(AcceptedReportSchema));
        HeadlessAiAgentTurnEnvelope.ValidateAcceptedReportLineage(AcceptedReportIdentity, AcceptedReportSha256,
            AcceptedReportWorkflowRunId, AcceptedReportRunAttempt, AcceptedReportCandidateCommitSha);
        ValidateAcceptedReportProvenance(AcceptedReportSchema, AcceptedReportVerdict,
            AcceptedReportSourceArtifactIdentitySha256, AcceptedReportNoticeIdentitySha256,
            AcceptedReportAuthoritativeWorkflowEvidenceSha256);
    }

    internal static void ValidateAcceptedReportProvenance(string? schemaVersion, string? verdict,
        string? sourceIdentity, string? noticeIdentity, string? authoritativeWorkflowEvidenceSha256)
    {
        if (schemaVersion is null)
        {
            if (verdict is not null || sourceIdentity is not null || noticeIdentity is not null ||
                authoritativeWorkflowEvidenceSha256 is not null)
                throw new ArgumentException("Accepted report provenance requires an accepted report schema.");
            return;
        }
        if (noticeIdentity is not { Length: 64 } || !noticeIdentity.All(Uri.IsHexDigit) ||
            !string.Equals(noticeIdentity, noticeIdentity.ToLowerInvariant(), StringComparison.Ordinal))
            throw new ArgumentException("Accepted outer notice identity must be a lowercase SHA-256 fingerprint.", nameof(noticeIdentity));
        if (!Regex.IsMatch(authoritativeWorkflowEvidenceSha256 ?? string.Empty, "^[0-9a-f]{64}$", RegexOptions.CultureInvariant))
            throw new ArgumentException("Authoritative workflow-evidence v2 digest must be a lowercase SHA-256 fingerprint.", nameof(authoritativeWorkflowEvidenceSha256));
        if (verdict is not ("CompletePass" or "ActionableFailure" or "NonActionableFailure" or "IncompleteOrUntrusted"))
            throw new ArgumentException("Accepted report verdict is unknown.", nameof(verdict));
        if (sourceIdentity is not null &&
            (sourceIdentity.Length != 64 || !sourceIdentity.All(Uri.IsHexDigit)))
            throw new ArgumentException("Accepted report source identity must be a SHA-256 fingerprint.", nameof(sourceIdentity));
        if ((verdict is "CompletePass" or "ActionableFailure" or "NonActionableFailure") && sourceIdentity is null)
            throw new ArgumentException("Complete accepted reports require nested source-artifact identity.", nameof(sourceIdentity));
    }

    private static void Check(string? value, int max, string name)
    {
        if (value?.Length > max) throw new ArgumentException($"{name} exceeds {max} characters.", name);
    }
}

/// <summary>
/// A completed exchange with explicit provenance. Raw provider output and provider facts remain
/// separate from the normalized proposal; neither is an executable instruction.
/// </summary>
public sealed record HeadlessAiAgentTurnResult
{
    /// <summary>Unique identifier for this exchange turn.</summary>
    public required string TurnId { get; init; }
    /// <summary>Host-owned task identifier.</summary>
    public required string TaskId { get; init; }
    /// <summary>Host-owned conversation identity carried by the originating request, when supplied.</summary>
    public string? ConversationId { get; init; }
    /// <summary>Host-owned task-definition version carried by the originating request.</summary>
    public string? TaskVersion { get; init; }
    /// <summary>Correlation identifier shared by resumable turns.</summary>
    public required string CorrelationId { get; init; }
    /// <summary>Schema identity of the envelope that produced this result.</summary>
    public string EnvelopeSchema { get; init; } = HeadlessAiAgentTurnEnvelope.CurrentSchema;
    /// <summary>Repository identity in owner/name form.</summary>
    public required string Repository { get; init; }
    /// <summary>Authorized isolated feature branch for the exchange.</summary>
    public required string AuthorizedBranch { get; init; }
    /// <summary>Full base commit SHA for the task.</summary>
    public required string BaseCommitSha { get; init; }
    /// <summary>Current candidate commit SHA, when supplied.</summary>
    public string? CandidateCommitSha { get; init; }
    /// <summary>Prior turn identifier for a resumed exchange.</summary>
    public string? PriorTurnId { get; init; }
    /// <summary>Prior candidate SHA for a resumed exchange.</summary>
    public string? PriorCandidateCommitSha { get; init; }
    /// <summary>Host-generated idempotency key for this exchange.</summary>
    public string? IdempotencyKey { get; init; }
    /// <summary>Issue URL associated with the task, when supplied.</summary>
    public string? IssueUrl { get; init; }
    /// <summary>Pull request URL associated with the task, when supplied.</summary>
    public string? PullRequestUrl { get; init; }
    /// <summary>CI evidence references carried by the originating envelope.</summary>
    public IReadOnlyList<HeadlessAiEvidenceReference> Evidence { get; init; } = Array.Empty<HeadlessAiEvidenceReference>();
    /// <summary>Canonical accepted report schema identifier attached by the host boundary.</summary>
    public string? AcceptedReportSchema { get; init; }
    /// <summary>Host-bound accepted report identity attached after provider normalization; never trusted from model output.</summary>
    public string? AcceptedReportIdentity { get; init; }
    /// <summary>Fingerprint of the authenticated outer notice and durable receipt, distinct from report bytes.</summary>
    public string? AcceptedReportNoticeIdentitySha256 { get; init; }
    /// <summary>Digest of the exact accepted report bytes supplied to this turn.</summary>
    public string? AcceptedReportSha256 { get; init; }
    /// <summary>Accepted report workflow run identity supplied by the host.</summary>
    public string? AcceptedReportWorkflowRunId { get; init; }
    /// <summary>Accepted report workflow attempt supplied by the host.</summary>
    public int? AcceptedReportRunAttempt { get; init; }
    /// <summary>Candidate SHA to which the accepted report is bound.</summary>
    public string? AcceptedReportCandidateCommitSha { get; init; }
    /// <summary>Host-accepted CI verdict attached after provider normalization.</summary>
    public string? AcceptedReportVerdict { get; init; }
    /// <summary>Fingerprint of the independently observed nested TRX source artifact.</summary>
    public string? AcceptedReportSourceArtifactIdentitySha256 { get; init; }
    /// <summary>Digest of the authoritative workflow-evidence v2 packet that gated repair.</summary>
    public string? AcceptedReportAuthoritativeWorkflowEvidenceSha256 { get; init; }
    /// <summary>Provider adapter identity.</summary>
    public required string ProviderId { get; init; }
    /// <summary>Provider model identifier.</summary>
    public required string ModelId { get; init; }
    /// <summary>Host configuration/profile identity used for this invocation; excludes settings and credentials.</summary>
    public string? ConfigurationId { get; init; }
    /// <summary>Optional provider or API version.</summary>
    public string? ProviderVersion { get; init; }
    /// <summary>Stable fingerprint of the canonical request package.</summary>
    public required string RequestFingerprint { get; init; }
    /// <summary>Invocation start timestamp.</summary>
    public required DateTimeOffset StartedAt { get; init; }
    /// <summary>Invocation completion timestamp.</summary>
    public required DateTimeOffset CompletedAt { get; init; }
    /// <summary>Original raw provider response, retained separately from normalized fields.</summary>
    public required string RawResponse { get; init; }
    /// <summary>Normalized, untrusted proposal derived from the raw response.</summary>
    public required HeadlessAiAgentTurnProposal Proposal { get; init; }
    /// <summary>Provider-reported metadata preserved without reinterpretation.</summary>
    public IReadOnlyDictionary<string, string> ProviderMetadata { get; init; } =
        new ReadOnlyDictionary<string, string>(new Dictionary<string, string>());
    /// <summary>Provider-reported finish or stop reason.</summary>
    public string? FinishReason { get; init; }
    /// <summary>Optional diagnostic text for the exchange.</summary>
    public string? Diagnostic { get; init; }
    /// <summary>Optional provider-neutral error code.</summary>
    public string? ErrorCode { get; init; }
    /// <summary>Provider-reported input token count, when available.</summary>
    public long? InputTokens { get; init; }
    /// <summary>Provider-reported output token count, when available.</summary>
    public long? OutputTokens { get; init; }

    /// <summary>Validates exchange identity, timing, metadata bounds, and normalized proposal.</summary>
    public void Validate()
    {
        ArgumentNullException.ThrowIfNull(ProviderMetadata);
        ArgumentNullException.ThrowIfNull(Proposal);
        Require(TurnId, nameof(TurnId), 128);
        Require(TaskId, nameof(TaskId), 128);
        Require(CorrelationId, nameof(CorrelationId), 128);
        Require(ProviderId, nameof(ProviderId), 128);
        Require(ModelId, nameof(ModelId), 256);
        if (string.IsNullOrWhiteSpace(RequestFingerprint))
            throw new ArgumentException("Request fingerprint is required.", nameof(RequestFingerprint));
        if (!Regex.IsMatch(RequestFingerprint, "^[0-9a-fA-F]{64}$", RegexOptions.CultureInvariant))
            throw new ArgumentException("Request fingerprint must be a full 64-character SHA-256 value.", nameof(RequestFingerprint));
        if (ConfigurationId is not null &&
            (string.IsNullOrWhiteSpace(ConfigurationId) || ConfigurationId.Length > 128))
            throw new ArgumentException("Configuration identity must be non-empty and limited to 128 characters.", nameof(ConfigurationId));
        CheckOptionalText(ProviderVersion, 128, nameof(ProviderVersion));
        if (CompletedAt < StartedAt) throw new ArgumentException("Completion cannot precede start.");
        ValidateOptionalHttpsUrl(IssueUrl, nameof(IssueUrl));
        ValidateOptionalHttpsUrl(PullRequestUrl, nameof(PullRequestUrl));
        if (ConversationId is not null && (string.IsNullOrWhiteSpace(ConversationId) || ConversationId.Length > 128))
            throw new ArgumentException("Conversation identity must be non-empty and limited to 128 characters.", nameof(ConversationId));
        if (TaskVersion is not null && (string.IsNullOrWhiteSpace(TaskVersion) || TaskVersion.Length > 128))
            throw new ArgumentException("Task version must be non-empty and limited to 128 characters.", nameof(TaskVersion));
        if (!string.Equals(EnvelopeSchema, HeadlessAiAgentTurnEnvelope.CurrentSchema, StringComparison.Ordinal))
            throw new ArgumentException("Result envelope schema is not supported.", nameof(EnvelopeSchema));
        var resultRepositorySeparator = Repository?.IndexOf('/') ?? -1;
        if (string.IsNullOrWhiteSpace(Repository) || Repository.Length > 256 || resultRepositorySeparator <= 0 ||
            resultRepositorySeparator != Repository.LastIndexOf('/') || resultRepositorySeparator == Repository.Length - 1 ||
            !Regex.IsMatch(BaseCommitSha ?? string.Empty, "^[0-9a-fA-F]{40}$", RegexOptions.CultureInvariant))
            throw new ArgumentException("Result repository and base commit provenance are required and bounded.");
        HeadlessAiAgentTurnEnvelope.ValidateAuthorizedBranch(AuthorizedBranch, nameof(AuthorizedBranch));
        if (CandidateCommitSha is not null && !Regex.IsMatch(CandidateCommitSha, "^[0-9a-fA-F]{40}$", RegexOptions.CultureInvariant))
            throw new ArgumentException("Candidate commit SHA must be a full SHA.", nameof(CandidateCommitSha));
        if ((PriorTurnId is null) != (PriorCandidateCommitSha is null))
            throw new ArgumentException("Prior turn ID and prior candidate SHA must be supplied together.");
        if (PriorTurnId is not null) Require(PriorTurnId, nameof(PriorTurnId), 128);
        if (IdempotencyKey is not null) Require(IdempotencyKey, nameof(IdempotencyKey), 256);
        if (PriorCandidateCommitSha is not null && !Regex.IsMatch(PriorCandidateCommitSha, "^[0-9a-fA-F]{40}$", RegexOptions.CultureInvariant))
            throw new ArgumentException("Prior candidate commit SHA must be a full SHA.", nameof(PriorCandidateCommitSha));
        if ((AcceptedReportSchema is null) != (AcceptedReportIdentity is null) ||
            (AcceptedReportSchema is not null && AcceptedReportSchema != HeadlessAiAcceptedCiReportContext.RequiredSchema))
            throw new ArgumentException("Accepted report schema version is not supported.", nameof(AcceptedReportSchema));
        HeadlessAiAgentTurnEnvelope.ValidateAcceptedReportLineage(AcceptedReportIdentity, AcceptedReportSha256,
            AcceptedReportWorkflowRunId, AcceptedReportRunAttempt, AcceptedReportCandidateCommitSha);
        HeadlessAiAgentTurnProposal.ValidateAcceptedReportProvenance(
            AcceptedReportSchema, AcceptedReportVerdict, AcceptedReportSourceArtifactIdentitySha256,
            AcceptedReportNoticeIdentitySha256, AcceptedReportAuthoritativeWorkflowEvidenceSha256);
        if (AcceptedReportCandidateCommitSha is not null &&
            !(CandidateCommitSha is not null && string.Equals(AcceptedReportCandidateCommitSha, CandidateCommitSha, StringComparison.OrdinalIgnoreCase)) &&
            !(PriorCandidateCommitSha is not null && string.Equals(AcceptedReportCandidateCommitSha, PriorCandidateCommitSha, StringComparison.OrdinalIgnoreCase)))
            throw new ArgumentException("Accepted report candidate must match the current or prior result candidate.", nameof(AcceptedReportCandidateCommitSha));
        ArgumentNullException.ThrowIfNull(Evidence);
        if (Evidence.Count > 64)
            throw new ArgumentException("Result evidence is limited to 64 items.", nameof(Evidence));
        foreach (var item in Evidence)
        {
            ArgumentNullException.ThrowIfNull(item);
            item.Validate(Repository);
            if (!(CandidateCommitSha is not null && string.Equals(item.CommitSha, CandidateCommitSha, StringComparison.OrdinalIgnoreCase)) &&
                !(PriorCandidateCommitSha is not null && string.Equals(item.CommitSha, PriorCandidateCommitSha, StringComparison.OrdinalIgnoreCase)))
                throw new ArgumentException("Result evidence must remain bound to the current or prior candidate SHA.", nameof(Evidence));
        }
        if (InputTokens is < 0 || OutputTokens is < 0) throw new ArgumentOutOfRangeException(nameof(InputTokens));
        if (RawResponse is null || RawResponse.Length > 1_000_000)
            throw new ArgumentException("Raw provider response is required and limited to one million characters.", nameof(RawResponse));
        CheckOptionalText(FinishReason, 256, nameof(FinishReason));
        CheckOptionalText(Diagnostic, 4_096, nameof(Diagnostic));
        CheckOptionalText(ErrorCode, 128, nameof(ErrorCode));
        if (ProviderMetadata.Count > 128 || ProviderMetadata.Any(p =>
                string.IsNullOrWhiteSpace(p.Key) || p.Key.Length > 128 || p.Value is null || p.Value.Length > 4_096))
            throw new ArgumentException("Provider metadata keys and values must be non-empty and within the allowed bounds.", nameof(ProviderMetadata));
        Proposal.Validate();
        if (Proposal.AcceptedReportSchema != AcceptedReportSchema ||
            Proposal.AcceptedReportIdentity != AcceptedReportIdentity ||
            Proposal.AcceptedReportSha256 != AcceptedReportSha256 ||
            Proposal.AcceptedReportWorkflowRunId != AcceptedReportWorkflowRunId ||
            Proposal.AcceptedReportRunAttempt != AcceptedReportRunAttempt ||
            Proposal.AcceptedReportCandidateCommitSha != AcceptedReportCandidateCommitSha ||
            Proposal.AcceptedReportVerdict != AcceptedReportVerdict ||
            Proposal.AcceptedReportNoticeIdentitySha256 != AcceptedReportNoticeIdentitySha256 ||
            Proposal.AcceptedReportSourceArtifactIdentitySha256 != AcceptedReportSourceArtifactIdentitySha256)
            throw new ArgumentException("Proposal accepted-report lineage must exactly match the host-bound result lineage.", nameof(Proposal));
    }

    private static void ValidateOptionalHttpsUrl(string? value, string name)
    {
        if (value is not null)
            HeadlessAiAgentTurnEnvelope.ValidateHttpsUrl(value, name);
    }

    private static void Require(string value, string name, int max)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Length > max)
            throw new ArgumentException($"{name} must contain between 1 and {max} characters.", name);
    }

    private static void CheckOptionalText(string? value, int max, string name)
    {
        if (value?.Length > max)
            throw new ArgumentException($"{name} exceeds {max} characters.", name);
    }
}
