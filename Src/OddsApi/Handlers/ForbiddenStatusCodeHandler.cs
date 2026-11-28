namespace OddsApi.Handlers;

/// <summary>
///     Handles HTTP status code 403 (Forbidden). This class cannot be inherited.
/// </summary>
internal sealed class ForbiddenStatusCodeHandler : ErrorStatusCodeHandlerBase
{
    /// <inheritdoc />
    protected override int StatusCode => 403;

    /// <inheritdoc />
    protected override string DefaultMessage => "Forbidden";
}
