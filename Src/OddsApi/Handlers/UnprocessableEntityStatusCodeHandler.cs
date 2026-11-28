namespace OddsApi.Handlers;

/// <summary>
///     Handles HTTP status code 422 (Unprocessable Entity), parameter validation errors such as <c>INVALID_MARKET</c>,
///     <c>INVALID_REGION</c>, or <c>INVALID_SPORT</c>. This class cannot be inherited.
/// </summary>
internal sealed class UnprocessableEntityStatusCodeHandler : ErrorStatusCodeHandlerBase
{
    /// <inheritdoc />
    protected override int StatusCode => 422;

    /// <inheritdoc />
    protected override string DefaultMessage => "Unprocessable Entity";
}
