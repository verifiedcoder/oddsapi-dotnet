using OddsApi.SDK.Tests.Sanity.Setup;

namespace OddsApi.SDK.Tests.Sanity.EventOdds;

[Collection(Constants.SanityTests)]
public sealed class EventOddsTests(OddsApiTestFixture fixture, ITestOutputHelper logger) : IntegrationTestBase(fixture, logger)
{
    private const string Sport = Constants.Sport;

    [Fact]
    public async Task ClientCanGetEventOdds()
    {
        // Arrange
        // The event odds endpoint requires a concrete event id, so first fetch a live event.
        var eventsResponse = await ExecuteClientRequestAsync(new GetEventsRequest { Sport = Sport }, Client.GetEventsAsync, TestContext.Current.CancellationToken);

        eventsResponse.ShouldNotBeNull();
        eventsResponse.Data.ShouldNotBeNull();
        eventsResponse.Data.ShouldNotBeEmpty();

        var eventId = eventsResponse.Data[0].Id;
        eventId.ShouldNotBeNull();

        var request = new GetEventOddsRequest
        {
            Sport = Sport,
            EventId = eventId,
            Regions = "us",
            Markets = "h2h",
            OddsFormat = OddsFormat.American
        };

        // Act
        var response = await ExecuteClientRequestAsync(request, Client.GetEventOddsAsync, TestContext.Current.CancellationToken);

        // Assert
        response.ShouldNotBeNull();
        response.Data.ShouldNotBeNull();
    }
}
