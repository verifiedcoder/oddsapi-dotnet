namespace OddsApi.Handlers;

/// <summary>
///     Handles HTTP status code 404 (Not Found). This class cannot be inherited.
/// </summary>
internal sealed class NotFoundStatusCodeHandler : ErrorStatusCodeHandlerBase
{
    /// <inheritdoc />
    protected override int StatusCode => 404;

    /// <inheritdoc />
    protected override string DefaultMessage => "Not Found";
}
