namespace OddsApi.Handlers;

/// <summary>
///     Handles HTTP status code 400 (Bad Request). This class cannot be inherited.
/// </summary>
internal sealed class BadRequestStatusCodeHandler : ErrorStatusCodeHandlerBase
{
    /// <inheritdoc />
    protected override int StatusCode => 400;

    /// <inheritdoc />
    protected override string DefaultMessage => "Bad Request";
}
