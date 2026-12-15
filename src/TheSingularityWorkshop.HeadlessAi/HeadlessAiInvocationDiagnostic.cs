namespace TheSingularityWorkshop.HeadlessAi;

/// <summary>Outcome category for one HeadlessAi HTTP invocation.</summary>
public enum HeadlessAiInvocationOutcome
{
    /// <summary>The adapter returned a normalized output.</summary>
    Succeeded,
    /// <summary>The endpoint returned a non-success HTTP status.</summary>
    HttpError,
    /// <summary>The successful HTTP response violated the adapter's provider-response contract.</summary>
    ProviderResponseError,
    /// <summary>The configured profile timeout elapsed before caller cancellation.</summary>
    TimedOut,
    /// <summary>The caller cancelled the invocation.</summary>
    Cancelled,
    /// <summary>The HTTP transport failed before a response was normalized.</summary>
    TransportError,
    /// <summary>Configuration, request construction, header resolution, or another invocation step failed.</summary>
    InvocationFailed
}

/// <summary>Content-free metadata describing one completed invocation attempt.</summary>
/// <remarks>
/// This record deliberately excludes prompts, response content, headers, endpoint URIs, credentials,
/// exception messages, and provider bodies. Correlation IDs identify an attempt; they do not prove
/// provider execution, response correctness, or authorization.
/// </remarks>
public sealed record HeadlessAiInvocationDiagnostic(
    Guid CorrelationId,
    string ProfileId,
    string AdapterId,
    HeadlessAiInvocationOutcome Outcome,
    TimeSpan Duration,
    System.Net.HttpStatusCode? StatusCode,
    string? ErrorCode);

/// <summary>Receives content-free diagnostics after each invocation attempt.</summary>
/// <remarks>
/// Implementations should be thread-safe. Observer exceptions are suppressed and never replace
/// the invocation result. Hosts own persistence, retention, access control, and correlation policy.
/// </remarks>
public interface IHeadlessAiDiagnostics
{
    /// <summary>Observes a completed invocation attempt. This callback is made once per SendAsync call.</summary>
    void OnInvocationCompleted(HeadlessAiInvocationDiagnostic diagnostic);
}
