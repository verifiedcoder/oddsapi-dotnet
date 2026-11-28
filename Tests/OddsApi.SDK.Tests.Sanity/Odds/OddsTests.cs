using OddsApi.SDK.Tests.Sanity.Setup;

namespace OddsApi.SDK.Tests.Sanity.Odds;

[Collection(Constants.SanityTests)]
public sealed class OddsTests(OddsApiTestFixture fixture, ITestOutputHelper logger) : IntegrationTestBase(fixture, logger)
{
    [Fact]
    public async Task ClientCanGetOdds()
    {
        // Arrange
        var request = new GetOddsRequest
        {
            Sport = "upcoming",
            Regions = "us",
            Markets = "h2h",
            OddsFormat = OddsFormat.American
        };

        // Act
        var response = await ExecuteClientRequestAsync(request, Client.GetOddsAsync, TestContext.Current.CancellationToken);

        // Assert
        response.ShouldNotBeNull();
        response.Data.ShouldNotBeNull();
    }
}
