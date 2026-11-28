using OddsApi.SDK.Tests.Sanity.Setup;

namespace OddsApi.SDK.Tests.Sanity.Sports;

[Collection(Constants.SanityTests)]
public sealed class SportsTests(OddsApiTestFixture fixture, ITestOutputHelper logger) : IntegrationTestBase(fixture, logger)
{
    [Fact]
    public async Task ClientCanGetSports()
    {
        // Arrange
        var request = new GetSportsRequest();

        // Act
        var response = await ExecuteClientRequestAsync(request, Client.GetSportsAsync, TestContext.Current.CancellationToken);

        // Assert
        response.ShouldNotBeNull();
        response.Data.ShouldNotBeEmpty();
    }
}
