namespace OddsApi.Handlers;

/// <summary>
///     Factory for creating appropriate status code handlers based on the HTTP status code.
/// </summary>
internal class StatusCodeHandlerFactory
{
    // Ordered from specific to general. DefaultStatusCodeHandler is the catch-all and MUST stay last,
    // since GetHandler returns the first handler whose CanHandle matches.
    private readonly IStatusCodeHandler[] _handlers =
    [
        new SuccessStatusCodeHandler(),
        new BadRequestStatusCodeHandler(),
        new UnauthorizedStatusCodeHandler(),
        new ForbiddenStatusCodeHandler(),
        new NotFoundStatusCodeHandler(),
        new UnprocessableEntityStatusCodeHandler(),
        new TooManyRequestsStatusCodeHandler(),
        new ErrorStatusCodeHandler(),
        new DefaultStatusCodeHandler() // Keep as last handler since it handles all status codes
    ];

    /// <summary>
    ///     Gets the appropriate status code handler for the specified status code.
    /// </summary>
    /// <param name="statusCode">The HTTP status code.</param>
    /// <returns>The status code handler that can handle the specified status code.</returns>
    public IStatusCodeHandler GetHandler(int statusCode)
        => _handlers.First(handler => handler.CanHandle(statusCode));
}
