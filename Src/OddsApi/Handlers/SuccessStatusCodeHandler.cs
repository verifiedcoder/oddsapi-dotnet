using System.Net;

namespace OddsApi.Handlers;

/// <summary>
///     Handles successful HTTP status codes (2xx). This class cannot be inherited.
/// </summary>
internal sealed class SuccessStatusCodeHandler : IStatusCodeHandler
{
    /// <inheritdoc />
    public bool CanHandle(int statusCode) => statusCode is >= 200 and <= 299;

    /// <inheritdoc />
    public async Task<T> HandleAsync<T>(
        HttpResponseMessage responseMessage,
        IReadOnlyDictionary<string, IEnumerable<string>> headers,
        IHttpResponseMessageProcessor processor,
        CancellationToken cancellationToken)
    {
        // Every endpoint returns a body, so a 204 is as unusable as a null body: fail through the
        // documented exception rather than handing callers a null result.
        if (responseMessage.StatusCode == HttpStatusCode.NoContent)
        {
            throw new OddsApiException("No Content - the API returned a success status without the expected response body.", 204, headers: headers);
        }

        var objectResponse = await processor.ReadObjectResponseAsync<T>(responseMessage, headers, cancellationToken)
                                            .ConfigureAwait(false);

        return objectResponse.Object;
    }
}
