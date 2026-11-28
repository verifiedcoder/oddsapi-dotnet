using OddsApi.SDK.Tests.Sanity.Setup;

namespace OddsApi.SDK.Tests.Sanity.HistoricalOdds;

[Collection(Constants.SanityTests)]
public sealed class HistoricalOddsTests(OddsApiTestFixture fixture, ITestOutputHelper logger) : IntegrationTestBase(fixture, logger)
{
    // Historical data is only available on paid usage plans; the test is skipped on a free-tier key.
    [Fact]
    public async Task ClientCanGetHistoricalOdds()
    {
        // Arrange
        var request = new GetHistoricalOddsRequest
        {
            Sport = Constants.Sport,
            Regions = "us",
            Markets = "h2h",
            Date = new DateTimeOffset(2023, 11, 29, 22, 42, 0, TimeSpan.Zero),
            OddsFormat = OddsFormat.American
        };

        // Act
        var response = await ExecuteSkippableClientRequestAsync(request, Client.GetHistoricalOddsAsync, TestContext.Current.CancellationToken);

        // Assert
        response.ShouldNotBeNull();
        response.Data.ShouldNotBeNull();
    }
}
