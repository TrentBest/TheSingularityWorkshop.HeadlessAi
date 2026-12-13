using System.Net;
using TheSingularityWorkshop.HeadlessAi;
using Xunit;

namespace TheSingularityWorkshop.HeadlessAi.Tests;

public sealed class FluentConfigurationTests
{
    [Fact]
    public void Configure_BuildTemplate_ComposesValidatedProfile()
    {
        var headerProvider = new FixtureHeaderProvider();
        var template = HeadlessAi.Configure("fixture", new Uri("https://example.test/invoke"), new FixtureAdapter())
            .WithHttpMethod(HttpMethod.Put)
            .WithDefaultHeader("x-client", "fixture")
            .WithSetting("model", "fixture-model")
            .WithTimeout(TimeSpan.FromSeconds(12))
            .WithMaxResponseBytes(4096)
            .WithHeaderProvider(headerProvider)
            .BuildTemplate();

        Assert.Equal("fixture", template.Profile.Id);
        Assert.Equal(HttpMethod.Put, template.Profile.Method);
        Assert.Equal("fixture", template.Profile.Headers["x-client"]);
        Assert.Equal("fixture-model", template.Profile.Settings["model"]);
        Assert.Equal(TimeSpan.FromSeconds(12), template.Profile.Timeout);
        Assert.Equal(4096, template.Profile.MaxResponseBytes);
        Assert.Same(headerProvider, template.HeaderProvider);
        Assert.Equal("fixture-adapter", template.Adapter.Id);
    }

    [Fact]
    public void Configure_Build_UsesInjectedTransportAndPreservesExistingApi()
    {
        using var client = new HttpClient(new FixtureHandler());
        var agent = HeadlessAi.Configure("fixture", new Uri("https://example.test/invoke"), new FixtureAdapter())
            .Build(client);

        Assert.Equal("fixture", agent.ProfileId);
        Assert.Equal("fixture-adapter", agent.AdapterId);
    }

    [Fact]
    public void Configure_RequiresExplicitOptInForLocalHttp()
    {
        var builder = HeadlessAi.Configure("local", new Uri("http://localhost:8080/invoke"), new FixtureAdapter());

        Assert.Throws<ArgumentException>(() => builder.BuildTemplate());

        var template = builder.AllowInsecureHttp().BuildTemplate();
        Assert.Equal("http://localhost:8080/invoke", template.Profile.Endpoint.AbsoluteUri);
    }

    [Fact]
    public void Configure_RejectsDuplicateHeadersWithoutCaseSensitivity()
    {
        var builder = HeadlessAi.Configure("fixture", new Uri("https://example.test/invoke"), new FixtureAdapter())
            .WithDefaultHeader("X-Client", "one");

        Assert.Throws<ArgumentException>(() => builder.WithDefaultHeader("x-client", "two"));
    }

    private sealed class FixtureAdapter : IHeadlessAiAdapter
    {
        public string Id => "fixture-adapter";
        public HttpRequestMessage CreateRequest(HeadlessAiProfile profile, HeadlessAiInput input)
            => new(HttpMethod.Post, profile.Endpoint) { Content = new StringContent(input.Content) };
        public ValueTask<HeadlessAiOutput> ReadResponseAsync(HttpResponseMessage response, CancellationToken cancellationToken = default)
            => ValueTask.FromResult(new HeadlessAiOutput("fixture", HttpStatusCode.OK, "text/plain"));
    }

    private sealed class FixtureHeaderProvider : IHeadlessAiRequestHeaderProvider
    {
        public ValueTask<IReadOnlyDictionary<string, string>> GetHeadersAsync(
            HeadlessAiProfile profile, CancellationToken cancellationToken = default)
            => ValueTask.FromResult<IReadOnlyDictionary<string, string>>(new Dictionary<string, string>
            {
                ["Authorization"] = "Bearer fixture"
            });
    }

    private sealed class FixtureHandler : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            => Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK));
    }
}
