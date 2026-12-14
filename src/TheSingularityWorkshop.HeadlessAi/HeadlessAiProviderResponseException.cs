namespace TheSingularityWorkshop.HeadlessAi;

/// <summary>
/// Represents a successful-HTTP provider response that could not be parsed or normalized.
/// The exception exposes a stable provider-neutral classification and never retains the raw
/// response body, which may contain credentials or other sensitive material.
/// </summary>
public sealed class HeadlessAiProviderResponseException : Exception
{
    /// <summary>Stable code for a response body that is not valid JSON.</summary>
    public const string MalformedJsonErrorCode = "malformed_provider_json";

    /// <summary>Stable code for valid JSON that violates the adapter's response contract.</summary>
    public const string InvalidResponseErrorCode = "invalid_provider_response";

    internal HeadlessAiProviderResponseException(string errorCode)
        : base("The provider returned a response that could not be normalized.")
    {
        if (errorCode is not (MalformedJsonErrorCode or InvalidResponseErrorCode))
            throw new ArgumentOutOfRangeException(nameof(errorCode), "The provider response error code is not supported.");

        ErrorCode = errorCode;
    }

    /// <summary>Gets the stable provider-neutral failure classification.</summary>
    public string ErrorCode { get; }
}
