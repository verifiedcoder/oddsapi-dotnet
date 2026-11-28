using OddsApi.DTOs;

namespace OddsApi;

internal partial class OddsApiHttpClient
{
    /// <inheritdoc />
    public async Task<GetSportsResponse> GetSportsAsync(GetSportsRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var endpoint = Endpoint.Sports.GetSports;

        if (request.All)
        {
            var queryParams = new Dictionary<string, string?>
            {
                ["all"] = "true"
            };

            endpoint = QueryStringBuilder.Append(endpoint, queryParams);
        }

        using var responseMessage = await GetAsync(endpoint, cancellationToken).ConfigureAwait(false);

        var headers = HttpResponseHeaderReader.Read(responseMessage);

        var sports = await httpResponseMessageProcessor.ProcessResponseMessage<IReadOnlyList<Sport>>(responseMessage, cancellationToken).ConfigureAwait(false);

        return new GetSportsResponse(sports, headers);
    }
}
