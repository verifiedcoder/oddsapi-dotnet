using Microsoft.Extensions.Logging;
using NSubstitute;
using OddsApi.Handlers;
using OddsApi.Serialization;
using OddsApi.Utilities;
using System.Net;
using System.Net.Mime;
using System.Text;
using System.Text.Json;

namespace OddsApi.Tests.Unit;

/// <summary>
///     Offline tests for the per-endpoint URL / query-string construction. A stub
///     <see cref="IHttpClientFactory" /> feeds the client an <see cref="HttpClient" /> backed by a
///     capturing handler, so the outgoing request URI can be asserted without any network call.
/// </summary>
public sealed class OddsApiHttpClientUrlTests
{
    [Fact]
    public async Task GetOdds_BuildsPathAndQueryFromRequest()
    {
        // Arrange
        var handler = new CapturingHandler("[]");
        var client = CreateOddsApiClient(handler);

        // Act
        await client.GetOddsAsync(new GetOddsRequest
        {
            Sport = "americanfootball_nfl",
            Regions = "us",
            Markets = "h2h",
            OddsFormat = OddsFormat.American,
            DateFormat = DateFormat.Iso,
            IncludeLinks = true
        }, TestContext.Current.CancellationToken);

        // Assert
        var uri = handler.RequestUri.ShouldNotBeNull();

        uri.AbsolutePath.ShouldBe("/v4/sports/americanfootball_nfl/odds");
        uri.Query.ShouldContain("regions=us");
        uri.Query.ShouldContain("markets=h2h");
        uri.Query.ShouldContain("oddsFormat=american");
        uri.Query.ShouldContain("dateFormat=iso");
        uri.Query.ShouldContain("includeLinks=true");
    }

    [Fact]
    public async Task GetOdds_OmitsUnsetOptionalParameters()
    {
        // Arrange
        var handler = new CapturingHandler("[]");
        var client = CreateOddsApiClient(handler);

        // Act
        await client.GetOddsAsync(new GetOddsRequest { Sport = "s", Regions = "us" }, TestContext.Current.CancellationToken);

        // Assert
        var query = handler.RequestUri.ShouldNotBeNull().Query;

        query.ShouldContain("regions=us");
        query.ShouldNotContain("markets");
        query.ShouldNotContain("oddsFormat");
        query.ShouldNotContain("includeLinks");
    }

    [Fact]
    public async Task GetEventOdds_PutsSportAndEventIdInPath()
    {
        // Arrange
        var handler = new CapturingHandler("{}");
        var client = CreateOddsApiClient(handler);

        // Act
        await client.GetEventOddsAsync(new GetEventOddsRequest
        {
            Sport = "americanfootball_nfl",
            EventId = "abc123",
            Regions = "us",
            Markets = "h2h"
        }, TestContext.Current.CancellationToken);

        // Assert
        handler.RequestUri.ShouldNotBeNull().AbsolutePath.ShouldBe("/v4/sports/americanfootball_nfl/events/abc123/odds");
    }

    [Fact]
    public async Task GetSports_WithAll_AppendsAllTrue()
    {
        // Arrange
        var handler = new CapturingHandler("[]");
        var client = CreateOddsApiClient(handler);

        // Act
        await client.GetSportsAsync(new GetSportsRequest { All = true }, TestContext.Current.CancellationToken);

        // Assert
        handler.RequestUri.ShouldNotBeNull().Query.ShouldContain("all=true");
    }

    [Fact]
    public async Task GetSports_WithoutAll_OmitsAllParameter()
    {
        // Arrange
        var handler = new CapturingHandler("[]");
        var client = CreateOddsApiClient(handler);

        // Act
        await client.GetSportsAsync(new GetSportsRequest(), TestContext.Current.CancellationToken);

        // Assert
        handler.RequestUri.ShouldNotBeNull().Query.ShouldNotContain("all");
    }

    [Fact]
    public async Task GetHistoricalOdds_IncludesRequiredDateParameter()
    {
        // Arrange
        var handler = new CapturingHandler("""{"timestamp":"2023-11-29T22:40:00Z","data":[]}""");
        var client = CreateOddsApiClient(handler);

        // Act
        await client.GetHistoricalOddsAsync(new GetHistoricalOddsRequest
        {
            Sport = "americanfootball_nfl",
            Regions = "us",
            Markets = "h2h",
            Date = new DateTimeOffset(2023, 11, 29, 22, 42, 0, TimeSpan.Zero)
        }, TestContext.Current.CancellationToken);

        // Assert
        var uri = handler.RequestUri.ShouldNotBeNull();

        uri.AbsolutePath.ShouldBe("/v4/historical/sports/americanfootball_nfl/odds");

        // The ':' in the timestamp is URL-encoded by the query builder.
        uri.Query.ShouldContain("date=2023-11-29T22%3A42%3A00Z");
    }

    [Fact]
    public async Task GetOdds_FormatsCommenceTimeFiltersAsUtcSecondPrecision()
    {
        // Arrange
        var handler = new CapturingHandler("[]");
        var client = CreateOddsApiClient(handler);

        // Act: milliseconds must be truncated (the API rejects them) and offsets normalized to UTC.
        await client.GetOddsAsync(new GetOddsRequest
        {
            Sport = "americanfootball_nfl",
            Regions = "us",
            CommenceTimeFrom = new DateTimeOffset(2023, 9, 10, 0, 0, 0, 123, TimeSpan.Zero),
            CommenceTimeTo = new DateTimeOffset(2023, 9, 11, 5, 30, 0, TimeSpan.FromHours(2))
        }, TestContext.Current.CancellationToken);

        // Assert
        var query = handler.RequestUri.ShouldNotBeNull().Query;

        query.ShouldContain("commenceTimeFrom=2023-09-10T00%3A00%3A00Z");
        query.ShouldContain("commenceTimeTo=2023-09-11T03%3A30%3A00Z");
    }

    [Fact]
    public async Task GetSports_ReturnsHeadersAndQuotaMetadata()
    {
        // Arrange
        var handler = new CapturingHandler(
            "[]",
            new Dictionary<string, string>
            {
                ["x-requests-remaining"] = "123",
                ["x-requests-used"] = "7",
                ["x-requests-last"] = "1"
            });
        var client = CreateOddsApiClient(handler);

        // Act
        var response = await client.GetSportsAsync(new GetSportsRequest(), TestContext.Current.CancellationToken);

        // Assert
        response.Headers["x-requests-remaining"].Single().ShouldBe("123");
        response.RequestsRemaining.ShouldBe(123);
        response.RequestsUsed.ShouldBe(7);
        response.RequestsLast.ShouldBe(1);
    }

    [Fact]
    public async Task GetEventOdds_EscapesPathSegments()
    {
        // Arrange
        var handler = new CapturingHandler("{}");
        var client = CreateOddsApiClient(handler);

        // Act
        await client.GetEventOddsAsync(new GetEventOddsRequest
        {
            Sport = "sport/key",
            EventId = "event/123",
            Regions = "us",
            Markets = "h2h"
        }, TestContext.Current.CancellationToken);

        // Assert
        handler.RequestUri.ShouldNotBeNull().AbsolutePath.ShouldBe("/v4/sports/sport%2Fkey/events/event%2F123/odds");
    }

    [Fact]
    public async Task GetOdds_WithBlankSport_ShouldThrowArgumentException()
    {
        // Arrange
        var handler = new CapturingHandler("[]");
        var client = CreateOddsApiClient(handler);

        // Act & Assert
        await Should.ThrowAsync<ArgumentException>(() => client.GetOddsAsync(new GetOddsRequest { Sport = "   ", Regions = "us" }, TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task GetScores_BuildsExpectedPathAndQuery()
    {
        // Arrange
        var handler = new CapturingHandler("[]");
        var client = CreateOddsApiClient(handler);

        // Act
        await client.GetScoresAsync(new GetScoresRequest { Sport = "baseball_mlb", DaysFrom = 3, EventIds = "abc,def" }, TestContext.Current.CancellationToken);

        // Assert
        var uri = handler.RequestUri.ShouldNotBeNull();

        uri.AbsolutePath.ShouldBe("/v4/sports/baseball_mlb/scores");
        uri.Query.ShouldContain("daysFrom=3");
        uri.Query.ShouldContain("eventIds=abc%2Cdef");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(4)]
    public async Task GetScores_WithOutOfRangeDaysFrom_ShouldThrow(int daysFrom)
    {
        // Arrange
        var client = CreateOddsApiClient(new CapturingHandler("[]"));

        // Act & Assert
        await Should.ThrowAsync<ArgumentOutOfRangeException>(() => client.GetScoresAsync(new GetScoresRequest { Sport = "baseball_mlb", DaysFrom = daysFrom }, TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task GetEvents_BuildsExpectedPathAndQuery()
    {
        // Arrange
        var handler = new CapturingHandler("[]");
        var client = CreateOddsApiClient(handler);

        // Act
        await client.GetEventsAsync(new GetEventsRequest
        {
            Sport = "baseball_mlb",
            CommenceTimeFrom = new DateTimeOffset(2023, 9, 10, 0, 0, 0, TimeSpan.Zero),
            IncludeRotationNumbers = true
        }, TestContext.Current.CancellationToken);

        // Assert
        var uri = handler.RequestUri.ShouldNotBeNull();

        uri.AbsolutePath.ShouldBe("/v4/sports/baseball_mlb/events");
        uri.Query.ShouldContain("commenceTimeFrom=2023-09-10T00%3A00%3A00Z");
        uri.Query.ShouldContain("includeRotationNumbers=true");
    }

    [Fact]
    public async Task GetEventMarkets_BuildsExpectedPathAndQuery()
    {
        // Arrange
        var handler = new CapturingHandler("{}");
        var client = CreateOddsApiClient(handler);

        // Act
        await client.GetEventMarketsAsync(new GetEventMarketsRequest
        {
            Sport = "baseball_mlb",
            EventId = "0123456789abcdef",
            Regions = "us,uk"
        }, TestContext.Current.CancellationToken);

        // Assert
        var uri = handler.RequestUri.ShouldNotBeNull();

        uri.AbsolutePath.ShouldBe("/v4/sports/baseball_mlb/events/0123456789abcdef/markets");
        uri.Query.ShouldContain("regions=us%2Cuk");
    }

    [Fact]
    public async Task GetParticipants_BuildsExpectedPath()
    {
        // Arrange
        var handler = new CapturingHandler("[]");
        var client = CreateOddsApiClient(handler);

        // Act
        await client.GetParticipantsAsync(new GetParticipantsRequest { Sport = "baseball_mlb" }, TestContext.Current.CancellationToken);

        // Assert
        handler.RequestUri.ShouldNotBeNull().AbsolutePath.ShouldBe("/v4/sports/baseball_mlb/participants");
    }

    [Fact]
    public async Task GetHistoricalEvents_BuildsExpectedPathAndQuery()
    {
        // Arrange
        var handler = new CapturingHandler("""{"timestamp":"2023-11-29T22:40:00Z","data":[]}""");
        var client = CreateOddsApiClient(handler);

        // Act
        await client.GetHistoricalEventsAsync(new GetHistoricalEventsRequest
        {
            Sport = "americanfootball_nfl",
            Date = new DateTimeOffset(2023, 11, 29, 22, 42, 0, TimeSpan.Zero)
        }, TestContext.Current.CancellationToken);

        // Assert
        var uri = handler.RequestUri.ShouldNotBeNull();

        uri.AbsolutePath.ShouldBe("/v4/historical/sports/americanfootball_nfl/events");
        uri.Query.ShouldContain("date=2023-11-29T22%3A42%3A00Z");
    }

    [Fact]
    public async Task GetHistoricalEventOdds_BuildsExpectedPathAndQuery()
    {
        // Arrange
        var handler = new CapturingHandler("""{"timestamp":"2023-11-29T22:40:00Z","data":{}}""");
        var client = CreateOddsApiClient(handler);

        // Act
        await client.GetHistoricalEventOddsAsync(new GetHistoricalEventOddsRequest
        {
            Sport = "americanfootball_nfl",
            EventId = "0123456789abcdef",
            Regions = "us",
            Markets = "h2h",
            Date = new DateTimeOffset(2023, 11, 29, 22, 42, 0, TimeSpan.Zero),
            IncludeMultipliers = true
        }, TestContext.Current.CancellationToken);

        // Assert
        var uri = handler.RequestUri.ShouldNotBeNull();

        uri.AbsolutePath.ShouldBe("/v4/historical/sports/americanfootball_nfl/events/0123456789abcdef/odds");
        uri.Query.ShouldContain("date=2023-11-29T22%3A42%3A00Z");
        uri.Query.ShouldContain("regions=us");
        uri.Query.ShouldContain("markets=h2h");
        uri.Query.ShouldContain("includeMultipliers=true");
    }

    [Fact]
    public async Task GetSports_WithNullRequest_ShouldThrowArgumentNullException()
    {
        // Arrange
        var handler = new CapturingHandler("[]");
        var client = CreateOddsApiClient(handler);

        // Act & Assert
        await Should.ThrowAsync<ArgumentNullException>(() => client.GetSportsAsync(null!, TestContext.Current.CancellationToken));
    }

    private static OddsApiHttpClient CreateOddsApiClient(HttpMessageHandler handler)
    {
        var factory = new StubHttpClientFactory(handler);

        var processor = new HttpResponseMessageProcessor(
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true, Converters = { new FlexibleDateTimeOffsetConverter() } },
            new StatusCodeHandlerFactory(),
            Substitute.For<ISensitiveDataSanitizer>(),
            false,
            Substitute.For<ILogger<HttpResponseMessageProcessor>>());

        return new OddsApiHttpClient(
            factory,
            processor,
            Substitute.For<ILogger<OddsApiHttpClient>>());
    }

    private sealed class StubHttpClientFactory(HttpMessageHandler handler) : IHttpClientFactory
    {
        public HttpClient CreateClient(string name)
            => new(handler, false) { BaseAddress = new Uri("https://api.the-odds-api.com") };
    }

    private sealed class CapturingHandler(string body, IReadOnlyDictionary<string, string>? headers = null) : HttpMessageHandler
    {
        public Uri? RequestUri { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            RequestUri = request.RequestUri;

            var response = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(body, Encoding.UTF8, MediaTypeNames.Application.Json)
            };

            if (headers is not null)
            {
                foreach (var (key, value) in headers)
                {
                    response.Headers.TryAddWithoutValidation(key, value);
                }
            }

            return Task.FromResult(response);
        }
    }
}
