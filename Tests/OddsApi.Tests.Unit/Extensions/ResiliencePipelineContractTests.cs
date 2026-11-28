using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http;
using OddsApi.Extensions;
using Polly;
using System.Net;
using System.Text;

namespace OddsApi.Tests.Unit.Extensions;

/// <summary>
///     Pins the pipeline's failure contract: resilience outcomes surface as an
///     <see cref="OddsApiException" /> and response bodies are bounded by the per-attempt timeout.
/// </summary>
public sealed class ResiliencePipelineContractTests
{
    [Fact]
    public async Task StalledResponseBody_IsBoundedByThePerAttemptTimeout()
    {
        // Arrange: headers arrive immediately but the body never completes. No caller token is supplied,
        // so only the SDK's own timeout can end the call.
        var handler = new StubHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StreamContent(new StalledStream())
        });

        var client = CreateClient(handler, 0, 1);

        // Act
        var call = client.GetSportsAsync(new GetSportsRequest(), CancellationToken.None);
        var completed = await Task.WhenAny(call, Task.Delay(TimeSpan.FromSeconds(10), TestContext.Current.CancellationToken));

        // Assert
        completed.ShouldBe(call, "the call hung on a stalled response body");

        var exception = await Should.ThrowAsync<OddsApiException>(() => call);

        exception.StatusCode.ShouldBe(408);
    }

    [Fact]
    public async Task OpenCircuit_SurfacesAsOddsApiException503()
    {
        // Arrange: with no retries the breaker threshold is two consecutive failures.
        var handler = new StubHandler(_ => Respond(HttpStatusCode.InternalServerError));
        var client = CreateClient(handler, 0);

        for (var i = 0; i < 2; i++)
        {
            var failure = await Should.ThrowAsync<OddsApiException>(() => client.GetSportsAsync(new GetSportsRequest(), TestContext.Current.CancellationToken));

            failure.StatusCode.ShouldBe(500);
        }

        // Act: the circuit is now open, so this call is rejected without reaching the handler.
        var exception = await Should.ThrowAsync<OddsApiException>(() => client.GetSportsAsync(new GetSportsRequest(), TestContext.Current.CancellationToken));

        // Assert
        exception.StatusCode.ShouldBe(503);
        handler.CallCount.ShouldBe(2);
    }

    [Fact]
    public async Task NoContentResponse_SurfacesAsOddsApiException()
    {
        // Arrange: previously this returned null and the snapshot endpoints threw NullReferenceException.
        var handler = new StubHandler(_ => new HttpResponseMessage(HttpStatusCode.NoContent));
        var client = CreateClient(handler, 0);

        var request = new GetHistoricalEventsRequest
        {
            Sport = "baseball_mlb",
            Date = new DateTimeOffset(2023, 11, 29, 22, 42, 0, TimeSpan.Zero)
        };

        // Act
        var exception = await Should.ThrowAsync<OddsApiException>(() => client.GetHistoricalEventsAsync(request, TestContext.Current.CancellationToken));

        // Assert
        exception.StatusCode.ShouldBe(204);
    }

    [Theory]
    [InlineData(7)]
    [InlineData(10)]
    [InlineData(2000)]
    public void GetRetryDelay_WithoutRetryAfter_IsCappedAtSixtySeconds(int retryAttempt)
    {
        // Arrange
        var response = Respond(HttpStatusCode.InternalServerError);

        // Act
        var delay = OddsApiHttpClientExtensions.GetRetryDelay(new DelegateResult<HttpResponseMessage>(response), retryAttempt);

        // Assert
        delay.ShouldBeLessThanOrEqualTo(TimeSpan.FromSeconds(60));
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

    private static HttpResponseMessage Respond(HttpStatusCode statusCode, string body = "{}")
        => new(statusCode)
        {
            Content = new StringContent(body, Encoding.UTF8, "application/json")
        };

    private sealed class StubHandler(Func<HttpRequestMessage, HttpResponseMessage> respond) : HttpMessageHandler
    {
        private int _callCount;

        public int CallCount => _callCount;

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Interlocked.Increment(ref _callCount);

            var response = respond(request);

            response.RequestMessage = request;

            return Task.FromResult(response);
        }
    }

    private sealed class StalledStream : Stream
    {
        public override bool CanRead => true;

        public override bool CanSeek => false;

        public override bool CanWrite => false;

        public override long Length => throw new NotSupportedException();

        public override long Position
        {
            get => throw new NotSupportedException();
            set => throw new NotSupportedException();
        }

        public override async ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default)
        {
            await Task.Delay(Timeout.InfiniteTimeSpan, cancellationToken);

            return 0;
        }

        public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
            => ReadAsync(buffer.AsMemory(offset, count), cancellationToken).AsTask();

        public override int Read(byte[] buffer, int offset, int count) => throw new NotSupportedException();

        public override void Flush()
        {
        }

        public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();

        public override void SetLength(long value) => throw new NotSupportedException();

        public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();
    }
}
