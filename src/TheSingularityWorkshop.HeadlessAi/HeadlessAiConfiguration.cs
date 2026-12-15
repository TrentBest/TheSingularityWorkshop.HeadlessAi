namespace TheSingularityWorkshop.HeadlessAi;

/// <summary>Convenient entry point for composing a HeadlessAi endpoint caller.</summary>
/// <remarks>The fluent API is a configuration facade over the existing profile, adapter, template, and transport contracts. It does not own credentials, HTTP transport, or agent lifecycle.</remarks>
public static class HeadlessAi
{
    /// <summary>Begins configuring one explicit endpoint and protocol.</summary>
    /// <param name="profileId">Stable identifier for the endpoint profile.</param>
    /// <param name="endpoint">Absolute endpoint URI.</param>
    /// <param name="adapter">Explicit protocol adapter for the endpoint.</param>
    /// <returns>A builder that produces a reusable agent template or a caller using a host-owned transport.</returns>
    public static HeadlessAiConfigurationBuilder Configure(
        string profileId, Uri endpoint, IHeadlessAiAdapter adapter)
        => new(profileId, endpoint, adapter);
}

/// <summary>Builds a validated HeadlessAi profile and reusable agent template.</summary>
/// <remarks>This builder is mutable and intended for single-threaded configuration. Each build creates a fresh validated profile snapshot.</remarks>
public sealed class HeadlessAiConfigurationBuilder
{
    private readonly string _profileId;
    private readonly Uri _endpoint;
    private readonly IHeadlessAiAdapter _adapter;
    private readonly Dictionary<string, string> _headers = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, string> _settings = new(StringComparer.OrdinalIgnoreCase);
    private HttpMethod _method = HttpMethod.Post;
    private TimeSpan? _timeout;
    private int _maxResponseBytes = 4 * 1024 * 1024;
    private bool _allowInsecureHttp;
    private IHeadlessAiRequestHeaderProvider? _headerProvider;
    private IHeadlessAiDiagnostics? _diagnostics;

    internal HeadlessAiConfigurationBuilder(string profileId, Uri endpoint, IHeadlessAiAdapter adapter)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(profileId);
        ArgumentNullException.ThrowIfNull(endpoint);
        ArgumentNullException.ThrowIfNull(adapter);
        ArgumentException.ThrowIfNullOrWhiteSpace(adapter.Id);
        _profileId = profileId;
        _endpoint = endpoint;
        _adapter = adapter;
    }

    /// <summary>Sets the HTTP method. Defaults to POST.</summary>
    public HeadlessAiConfigurationBuilder WithHttpMethod(HttpMethod method)
    {
        _method = method ?? throw new ArgumentNullException(nameof(method));
        return this;
    }

    /// <summary>Adds a non-secret default request header.</summary>
    /// <remarks>Use <see cref="WithHeaderProvider"/> for credentials or values that rotate. Header values are copied into the profile.</remarks>
    public HeadlessAiConfigurationBuilder WithDefaultHeader(string name, string value)
    {
        AddUnique(_headers, name, value, nameof(name));
        return this;
    }

    /// <summary>Adds a provider-specific non-secret setting.</summary>
    public HeadlessAiConfigurationBuilder WithSetting(string name, string value)
    {
        AddUnique(_settings, name, value, nameof(name));
        return this;
    }

    /// <summary>Sets the request-time header provider, commonly backed by host-managed secret storage.</summary>
    public HeadlessAiConfigurationBuilder WithHeaderProvider(IHeadlessAiRequestHeaderProvider headerProvider)
    {
        _headerProvider = headerProvider ?? throw new ArgumentNullException(nameof(headerProvider));
        return this;
    }

    /// <summary>Sets the optional observer for content-free invocation diagnostics.</summary>
    public HeadlessAiConfigurationBuilder WithDiagnostics(IHeadlessAiDiagnostics diagnostics)
    {
        _diagnostics = diagnostics ?? throw new ArgumentNullException(nameof(diagnostics));
        return this;
    }

    /// <summary>Sets the per-request timeout. Infinite is permitted explicitly.</summary>
    public HeadlessAiConfigurationBuilder WithTimeout(TimeSpan timeout)
    {
        _timeout = timeout;
        return this;
    }

    /// <summary>Sets the maximum buffered response size in bytes.</summary>
    public HeadlessAiConfigurationBuilder WithMaxResponseBytes(int maxResponseBytes)
    {
        _maxResponseBytes = maxResponseBytes;
        return this;
    }

    /// <summary>Explicitly permits an HTTP endpoint, intended for trusted local or test services.</summary>
    public HeadlessAiConfigurationBuilder AllowInsecureHttp()
    {
        _allowInsecureHttp = true;
        return this;
    }

    /// <summary>Builds a reusable template with a fresh validated profile snapshot.</summary>
    public HeadlessAiAgentTemplate BuildTemplate()
    {
        var profile = new HeadlessAiProfile(_profileId, _endpoint, _method, _headers,
            _timeout, _allowInsecureHttp, _settings, _maxResponseBytes);
        return new HeadlessAiAgentTemplate(profile, _adapter, _headerProvider, _diagnostics);
    }

    /// <summary>Builds a lightweight caller using the supplied host-owned HTTP transport.</summary>
    /// <param name="httpClient">Reusable HTTP transport owned and disposed by the host.</param>
    public HeadlessAiAgent Build(HttpClient httpClient)
        => BuildTemplate().CreateAgent(httpClient);

    private static void AddUnique(Dictionary<string, string> target, string name, string value, string parameterName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name, parameterName);
        ArgumentNullException.ThrowIfNull(value, parameterName);
        if (!target.TryAdd(name, value))
            throw new ArgumentException($"Configuration already contains '{name}' (case-insensitive).", parameterName);
    }
}
