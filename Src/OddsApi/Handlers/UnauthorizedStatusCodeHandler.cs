namespace OddsApi.Handlers;

/// <summary>
///     Handles HTTP status code 401 (Unauthorized), typically a missing or invalid API key (error codes <c>MISSING_KEY</c>
///     / <c>INVALID_KEY</c>), or a plan restriction. This class cannot be inherited.
/// </summary>
internal sealed class UnauthorizedStatusCodeHandler : ErrorStatusCodeHandlerBase
{
    /// <inheritdoc />
    protected override int StatusCode => 401;

    /// <inheritdoc />
    protected override string DefaultMessage => "Unauthorized";
}
