using JetBrains.Annotations;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http;
using OddsApi.Extensions;

namespace OddsApi.SDK.Tests.Sanity.Setup;

[UsedImplicitly]
public sealed class OddsApiTestFixture : IAsyncLifetime
{
    private ServiceProvider? _serviceProvider;

    public IOddsApiHttpClient Client { get; private set; } = null!;

    public ValueTask InitializeAsync()
    {
        var services = new ServiceCollection()
                       .AddLogging()
                       .AddOddsHttpClient(config =>
                       {
                           // The suite runs entirely offline against recorded fixtures; no real key is needed.
                           config.ApiKey = "sanity-test-key";
                           config.BaseAddress = new Uri("https://api.the-odds-api.com");
                       });

        // Swap the named client's primary (socket) handler for the fixture-replaying stub. Everything
        // else in the production pipeline: api-key handler, retry/circuit-breaker policies, status-code
        // handling and deserialization, still runs exactly as it does against the live API.
        services.Configure<HttpClientFactoryOptions>(
            OddsApiHttpClientExtensions.HttpClient,
            options => options.HttpMessageHandlerBuilderActions.Add(builder => builder.PrimaryHandler = new RecordedResponseHandler()));

        _serviceProvider = services.BuildServiceProvider();
        Client = _serviceProvider.GetRequiredService<IOddsApiHttpClient>();

        return ValueTask.CompletedTask;
    }

    public ValueTask DisposeAsync()
        => _serviceProvider?.DisposeAsync() ?? ValueTask.CompletedTask;
}
