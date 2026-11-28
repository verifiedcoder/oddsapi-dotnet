using OddsApi.SDK.Tests.Sanity.Setup;

namespace OddsApi.SDK.Tests.Sanity.Scores;

[Collection(Constants.SanityTests)]
public sealed class ScoresTests(OddsApiTestFixture fixture, ITestOutputHelper logger) : IntegrationTestBase(fixture, logger)
{
    [Fact]
    public async Task ClientCanGetScores()
    {
        // Arrange
        var request = new GetScoresRequest
        {
            Sport = Constants.Sport,
            DaysFrom = 3
        };

        // Act
        var response = await ExecuteClientRequestAsync(request, Client.GetScoresAsync, TestContext.Current.CancellationToken);

        // Assert
        response.ShouldNotBeNull();
        response.Data.ShouldNotBeNull();
    }
}
