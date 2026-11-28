using OddsApi.SDK.Tests.Sanity.Setup;

namespace OddsApi.SDK.Tests.Sanity.EventMarkets;

[Collection(Constants.SanityTests)]
public sealed class EventMarketsTests(OddsApiTestFixture fixture, ITestOutputHelper logger) : IntegrationTestBase(fixture, logger)
{
    private const string Sport = Constants.Sport;

    [Fact]
    public async Task ClientCanGetEventMarkets()
    {
        // Arrange
        // The event markets endpoint requires a concrete event id, so first fetch a live event.
        var eventsResponse = await ExecuteClientRequestAsync(new GetEventsRequest { Sport = Sport }, Client.GetEventsAsync, TestContext.Current.CancellationToken);

        eventsResponse.ShouldNotBeNull();
        eventsResponse.Data.ShouldNotBeNull();
        eventsResponse.Data.ShouldNotBeEmpty();

        var eventId = eventsResponse.Data[0].Id;

        eventId.ShouldNotBeNull();

        var request = new GetEventMarketsRequest
        {
            Sport = Sport,
            EventId = eventId,
            Regions = "us"
        };

        // Act
        var response = await ExecuteClientRequestAsync(request, Client.GetEventMarketsAsync, TestContext.Current.CancellationToken);

        // Assert
        response.ShouldNotBeNull();
        response.Data.ShouldNotBeNull();
    }
}
