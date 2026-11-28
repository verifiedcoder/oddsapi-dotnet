using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http;
using Microsoft.Extensions.Logging;
using OddsApi.Extensions;
using System.Collections.Concurrent;
using System.Net;
using System.Text;

namespace OddsApi.Tests.Unit.Extensions;

public sealed class OddsApiHttpClientExtensionsTests
{
    [Fact]
    public void AddOddsHttpClient_WithMissingApiKey_ShouldFailFast()
    {
        // Arrange
        var services = new ServiceCollection();

        // Act & Assert
        var exception = Should.Throw<InvalidOperationException>(() =>
            services.AddOddsHttpClient(config => config.BaseAddress = new Uri("https://api.the-odds-api.com")));

        exception.Message.ShouldContain("ApiKey");
    }

    [Fact]
    public void AddOddsHttpClient_WithMissingBaseAddress_ShouldFailFast()
    {
        // Arrange
        var services = new ServiceCollection();

        // Act & Assert
        var exception = Should.Throw<InvalidOperationException>(() =>
            services.AddOddsHttpClient(config => config.ApiKey = "test-key"));

        exception.Message.ShouldContain("BaseAddress");
    }

    [Fact]
    public void AddOddsHttpClient_WithPlainHttpBaseAddress_ShouldFailFast()
    {
        // Arrange: the API key travels in the query string, so plaintext transport must be rejected.
        var services = new ServiceCollection();

        // Act & Assert
        var exception = Should.Throw<InvalidOperationException>(() =>
            services.AddOddsHttpClient(config =>
            {
                config.ApiKey = "test-key";
                config.BaseAddress = new Uri("http://api.the-odds-api.com");
            }));

        exception.Message.ShouldContain("https");
    }

    [Theory]
    [InlineData("http://localhost:8080")]
    [InlineData("http://127.0.0.1:8080")]
    [InlineData("https://api.the-odds-api.com")]
    public void AddOddsHttpClient_WithHttpsOrLoopbackBaseAddress_ShouldRegisterClient(string baseAddress)
    {
        // Arrange
        var services = new ServiceCollection().AddLogging();

        // Act
        services.AddOddsHttpClient(config =>
        {
            config.ApiKey = "test-key";
            config.BaseAddress = new Uri(baseAddress);
        });

        // Assert
        using var provider = services.BuildServiceProvider();

        provider.GetRequiredService<IOddsApiHttpClient>().ShouldNotBeNull();
    }

    [Fact]
    public async Task HttpClientPipeline_AtAllLogLevels_NeverLogsTheApiKey()
    {
        // Arrange: run a real request through the full registered pipeline (only the socket handler is
        // stubbed) with every log level enabled, then prove no log line contains the credential.
        const string apiKey = "super-secret-key-8d3f";

        var loggerProvider = new CapturingLoggerProvider();

        var services = new ServiceCollection()
            .AddLogging(builder => builder.AddProvider(loggerProvider).SetMinimumLevel(LogLevel.Trace));

        services.AddOddsHttpClient(config =>
        {
            config.ApiKey = apiKey;
            config.BaseAddress = new Uri("https://api.the-odds-api.com");
        });

        services.Configure<HttpClientFactoryOptions>(
            OddsApiHttpClientExtensions.HttpClient,
            options => options.HttpMessageHandlerBuilderActions.Add(builder => builder.PrimaryHandler = new EmptyArrayHandler()));

        await using var provider = services.BuildServiceProvider();

        var client = provider.GetRequiredService<IOddsApiHttpClient>();

        // Act
        await client.GetSportsAsync(new GetSportsRequest(), TestContext.Current.CancellationToken);

        // Assert
        loggerProvider.Messages.ShouldNotBeEmpty();
        loggerProvider.Messages.ShouldAllBe(message => !message.Contains(apiKey));
        loggerProvider.Messages.ShouldContain(message => message.Contains("apiKey=***"));
    }

    private sealed class EmptyArrayHandler : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            => Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("[]", Encoding.UTF8, "application/json"),
                RequestMessage = request
            });
    }

    private sealed class CapturingLoggerProvider : ILoggerProvider
    {
        public ConcurrentQueue<string> Messages { get; } = [];

        public ILogger CreateLogger(string categoryName) => new CapturingLogger(Messages);

        public void Dispose()
        {
        }

        private sealed class CapturingLogger(ConcurrentQueue<string> messages) : ILogger
        {
            public IDisposable? BeginScope<TState>(TState state)
                where TState : notnull
                => null;

            public bool IsEnabled(LogLevel logLevel) => true;

            public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
                => messages.Enqueue(formatter(state, exception));
        }
    }
}
