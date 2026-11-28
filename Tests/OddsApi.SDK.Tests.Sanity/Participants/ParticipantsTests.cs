using OddsApi.SDK.Tests.Sanity.Setup;

namespace OddsApi.SDK.Tests.Sanity.Participants;

[Collection(Constants.SanityTests)]
public sealed class ParticipantsTests(OddsApiTestFixture fixture, ITestOutputHelper logger) : IntegrationTestBase(fixture, logger)
{
    [Fact]
    public async Task ClientCanGetParticipants()
    {
        // Arrange
        var request = new GetParticipantsRequest
        {
            Sport = Constants.Sport
        };

        // Act
        var response = await ExecuteClientRequestAsync(request, Client.GetParticipantsAsync, TestContext.Current.CancellationToken);

        // Assert
        response.ShouldNotBeNull();
        response.Data.ShouldNotBeNull();
    }
}
