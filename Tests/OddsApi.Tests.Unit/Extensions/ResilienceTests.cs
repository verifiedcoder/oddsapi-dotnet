using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http;
using OddsApi.Extensions;
using Polly;
using System.Diagnostics;
using System.Net;
using System.Net.Http.Headers;
using System.Text;

namespace OddsApi.Tests.Unit.Extensions;

public sealed class ResilienceTests
{
    [Fact]
    public async Task RateLimitedRequest_WithRetryAfter_IsRetriedAfterTheAdvertisedDelay()
    {
        // Arrange: first attempt gets a 429 with Retry-After: 1, second attempt succeeds.
        var handler = new ScriptedHandler(
        [
            _ => Task.FromResult(Respond(HttpStatusCode.TooManyRequests, retryAfterSeconds: 1)),
            _ => Task.FromResult(Respond(HttpStatusCode.OK, "[]"))
        ]);

        var client = CreateClient(handler, 1);
        var stopwatch = Stopwatch.StartNew();

        // Act
        var response = await client.GetSportsAsync(new GetSportsRequest(), TestContext.Current.CancellationToken);

        // Assert
        response.ShouldNotBeNull();
        handler.CallCount.ShouldBe(2);
        stopwatch.Elapsed.ShouldBeGreaterThanOrEqualTo(TimeSpan.FromMilliseconds(900));
    }

    [Fact]
    public async Task SlowAttempt_ExceedingPerAttemptTimeout_IsRetried()
    {
        // Arrange: first attempt hangs past the 1s per-attempt timeout; the retry succeeds. Under the
        // old single global timeout this call would have failed outright.
        var handler = new ScriptedHandler(
        [
            async ct =>
            {
                await Task.Delay(TimeSpan.FromSeconds(5), ct);

                return Respond(HttpStatusCode.OK, "[]");
            },
            _ => Task.FromResult(Respond(HttpStatusCode.OK, "[]"))
        ]);

        var client = CreateClient(handler, 1, 1);

        // Act
        var response = await client.GetSportsAsync(new GetSportsRequest(), TestContext.Current.CancellationToken);

        // Assert
        response.ShouldNotBeNull();
        handler.CallCount.ShouldBe(2);
    }

    [Fact]
    public async Task SlowAttempts_ExhaustingAllRetries_SurfaceAsOddsApiException408()
    {
        // Arrange: every attempt hangs; the Polly TimeoutRejectedException must not leak.
        var handler = new ScriptedHandler(
        [
            async ct =>
            {
                await Task.Delay(TimeSpan.FromSeconds(5), ct);

                return Respond(HttpStatusCode.OK, "[]");
            }
        ], true);

        var client = CreateClient(handler, 1, 1);

        // Act
        var exception = await Should.ThrowAsync<OddsApiException>(() => client.GetSportsAsync(new GetSportsRequest(), TestContext.Current.CancellationToken));

        // Assert
        exception.StatusCode.ShouldBe(408);
        handler.CallCount.ShouldBe(2);
    }

    [Fact]
    public void GetRetryDelay_WithRetryAfterDelta_HonorsTheDelta()
    {
        // Arrange
        var response = Respond(HttpStatusCode.TooManyRequests, retryAfterSeconds: 7);

        // Act & Assert
        OddsApiHttpClientExtensions.GetRetryDelay(new DelegateResult<HttpResponseMessage>(response), 1)
                                   .ShouldBe(TimeSpan.FromSeconds(7));
    }

    [Fact]
    public void GetRetryDelay_WithExcessiveRetryAfter_IsCappedAtSixtySeconds()
    {
        // Arrange
        var response = Respond(HttpStatusCode.TooManyRequests, retryAfterSeconds: 3600);

        // Act & Assert
        OddsApiHttpClientExtensions.GetRetryDelay(new DelegateResult<HttpResponseMessage>(response), 1)
                                   .ShouldBe(TimeSpan.FromSeconds(60));
    }

    [Fact]
    public void GetRetryDelay_WithRetryAfterDate_HonorsTheDateCapped()
    {
        // Arrange
        var response = new HttpResponseMessage(HttpStatusCode.TooManyRequests);

        response.Headers.RetryAfter = new RetryConditionHeaderValue(DateTimeOffset.UtcNow.AddSeconds(10));

        // Act
        var delay = OddsApiHttpClientExtensions.GetRetryDelay(new DelegateResult<HttpResponseMessage>(response), 1);

        // Assert
        delay.ShouldBeGreaterThan(TimeSpan.FromSeconds(8));
        delay.ShouldBeLessThanOrEqualTo(TimeSpan.FromSeconds(60));
    }

    [Theory]
    [InlineData(1, 2, 3.5)]
    [InlineData(2, 4, 5.5)]
    [InlineData(3, 8, 9.5)]
    public void GetRetryDelay_WithoutRetryAfter_UsesJitteredExponentialBackoff(int retryAttempt, double minSeconds, double maxSeconds)
    {
        // Arrange
        var response = Respond(HttpStatusCode.InternalServerError);

        // Act
        var delay = OddsApiHttpClientExtensions.GetRetryDelay(new DelegateResult<HttpResponseMessage>(response), retryAttempt);

        // Assert
        delay.ShouldBeGreaterThanOrEqualTo(TimeSpan.FromSeconds(minSeconds));
        delay.ShouldBeLessThan(TimeSpan.FromSeconds(maxSeconds));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void AddOddsHttpClient_WithNonPositiveTimeout_ShouldFailFast(int timeoutSeconds)
    {
        // Arrange & Act & Assert
        var exception = Should.Throw<InvalidOperationException>(() => new ServiceCollection().AddOddsHttpClient(config =>
        {
            config.ApiKey = "test-key";
            config.BaseAddress = new Uri("https://api.the-odds-api.com");
            config.TimeoutSeconds = timeoutSeconds;
        }));

        exception.Message.ShouldContain("TimeoutSeconds");
    }

    [Fact]
    public void AddOddsHttpClient_WithNegativeRetryAttempts_ShouldFailFast()
    {
        // Arrange & Act & Assert
        var exception = Should.Throw<InvalidOperationException>(() => new ServiceCollection().AddOddsHttpClient(config =>
        {
            config.ApiKey = "test-key";
            config.BaseAddress = new Uri("https://api.the-odds-api.com");
            config.MaxRetryAttempts = -1;
        }));

        exception.Message.ShouldContain("MaxRetryAttempts");
    }

    private static IOddsApiHttpClient CreateClient(HttpMessageHandler primaryHandler, int maxRetryAttempts = 3, int timeoutSeconds = 30)
    {
        var services = new ServiceCollection().AddLogging();

        services.AddOddsHttpClient(config =>
        {
            config.ApiKey = "test-key";
            config.BaseAddress = new Uri("https://api.the-odds-api.com");
            config.MaxRetryAttempts = maxRetryAttempts;
            config.TimeoutSeconds = timeoutSeconds;
        });

        services.Configure<HttpClientFactoryOptions>(
            OddsApiHttpClientExtensions.HttpClient,
            options => options.HttpMessageHandlerBuilderActions.Add(builder => builder.PrimaryHandler = primaryHandler));

        return services.BuildServiceProvider().GetRequiredService<IOddsApiHttpClient>();
    }

    private static HttpResponseMessage Respond(HttpStatusCode statusCode, string body = "{}", int? retryAfterSeconds = null)
    {
        var response = new HttpResponseMessage(statusCode)
        {
            Content = new StringContent(body, Encoding.UTF8, "application/json")
        };

        if (retryAfterSeconds is { } seconds)
        {
            response.Headers.RetryAfter = new RetryConditionHeaderValue(TimeSpan.FromSeconds(seconds));
        }

        return response;
    }

    private sealed class ScriptedHandler(
        Func<CancellationToken, Task<HttpResponseMessage>>[] script,
        bool repeatLast = false) : HttpMessageHandler
    {
        private int _callCount;

        public int CallCount => _callCount;

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var index = Interlocked.Increment(ref _callCount) - 1;

            if (index >= script.Length)
            {
                index = repeatLast ? script.Length - 1 : throw new InvalidOperationException("Scripted handler exhausted.");
            }

            var response = await script[index](cancellationToken);

            response.RequestMessage = request;

            return response;
        }
    }
}
