using OddsApi.SDK.Tests.Sanity.Setup;

namespace OddsApi.SDK.Tests.Sanity.Events;

[Collection(Constants.SanityTests)]
public sealed class EventsTests(OddsApiTestFixture fixture, ITestOutputHelper logger) : IntegrationTestBase(fixture, logger)
{
    [Fact]
    public async Task ClientCanGetEvents()
    {
        // Arrange
        var request = new GetEventsRequest
        {
            Sport = Constants.Sport
        };

        // Act
        var response = await ExecuteClientRequestAsync(request, Client.GetEventsAsync, TestContext.Current.CancellationToken);

        // Assert
        response.ShouldNotBeNull();
        response.Data.ShouldNotBeNull();
    }
}
