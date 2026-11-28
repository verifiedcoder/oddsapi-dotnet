using OddsApi.SDK.Tests.Sanity.Setup;

namespace OddsApi.SDK.Tests.Sanity.HistoricalEventOdds;

[Collection(Constants.SanityTests)]
public sealed class HistoricalEventOddsTests(OddsApiTestFixture fixture, ITestOutputHelper logger) : IntegrationTestBase(fixture, logger)
{
    private const string Sport = Constants.Sport;
    private static readonly DateTimeOffset Date = new(2023, 11, 29, 22, 42, 0, TimeSpan.Zero);

    // Historical data is only available on paid usage plans; the test is skipped on a free-tier key.
    [Fact]
    public async Task ClientCanGetHistoricalEventOdds()
    {
        // Arrange
        // The historical event odds endpoint requires a concrete event id,
        // so first fetch ahistorical event for the same snapshot date.
        var eventsResponse = await ExecuteSkippableClientRequestAsync(
            new GetHistoricalEventsRequest { Sport = Sport, Date = Date },
            Client.GetHistoricalEventsAsync,
            TestContext.Current.CancellationToken);

        eventsResponse.ShouldNotBeNull();
        eventsResponse.Data.ShouldNotBeNull();
        eventsResponse.Data.ShouldNotBeEmpty();

        var eventId = eventsResponse.Data[0].Id;
        eventId.ShouldNotBeNull();

        var request = new GetHistoricalEventOddsRequest
        {
            Sport = Sport,
            EventId = eventId,
            Regions = "us",
            Markets = "h2h",
            Date = Date,
            OddsFormat = OddsFormat.American
        };

        // Act
        var response = await ExecuteSkippableClientRequestAsync(request, Client.GetHistoricalEventOddsAsync, TestContext.Current.CancellationToken);

        // Assert
        response.ShouldNotBeNull();
        response.Data.ShouldNotBeNull();
    }
}
