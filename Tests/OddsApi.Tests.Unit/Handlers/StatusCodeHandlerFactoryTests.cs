using OddsApi.Handlers;

namespace OddsApi.Tests.Unit.Handlers;

public sealed class StatusCodeHandlerFactoryTests
{
    [Theory]
    [InlineData(200, typeof(SuccessStatusCodeHandler))]
    [InlineData(400, typeof(BadRequestStatusCodeHandler))]
    [InlineData(401, typeof(UnauthorizedStatusCodeHandler))]
    [InlineData(403, typeof(ForbiddenStatusCodeHandler))]
    [InlineData(404, typeof(NotFoundStatusCodeHandler))]
    [InlineData(422, typeof(UnprocessableEntityStatusCodeHandler))]
    [InlineData(429, typeof(TooManyRequestsStatusCodeHandler))]
    [InlineData(500, typeof(ErrorStatusCodeHandler))]
    [InlineData(502, typeof(ErrorStatusCodeHandler))]
    [InlineData(503, typeof(ErrorStatusCodeHandler))]
    [InlineData(504, typeof(ErrorStatusCodeHandler))]
    [InlineData(418, typeof(DefaultStatusCodeHandler))]
    [InlineData(302, typeof(DefaultStatusCodeHandler))]
    public void GetHandler_ReturnsExpectedHandlerForStatusCode(int statusCode, Type expectedHandler)
    {
        // Arrange
        var factory = new StatusCodeHandlerFactory();

        // Act
        var handler = factory.GetHandler(statusCode);

        // Assert
        handler.ShouldBeOfType(expectedHandler);
    }
}
