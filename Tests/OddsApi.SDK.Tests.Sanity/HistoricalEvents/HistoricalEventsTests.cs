using OddsApi.SDK.Tests.Sanity.Setup;

namespace OddsApi.SDK.Tests.Sanity.HistoricalEvents;

[Collection(Constants.SanityTests)]
public sealed class HistoricalEventsTests(OddsApiTestFixture fixture, ITestOutputHelper logger) : IntegrationTestBase(fixture, logger)
{
    // Historical data is only available on paid usage plans; the test is skipped on a free-tier key.
    [Fact]
    public async Task ClientCanGetHistoricalEvents()
    {
        // Arrange
        var request = new GetHistoricalEventsRequest
        {
            Sport = Constants.Sport,
            Date = new DateTimeOffset(2023, 11, 29, 22, 42, 0, TimeSpan.Zero)
        };

        // Act
        var response = await ExecuteSkippableClientRequestAsync(request, Client.GetHistoricalEventsAsync, TestContext.Current.CancellationToken);

        // Assert
        response.ShouldNotBeNull();
        response.Data.ShouldNotBeNull();
    }
}
