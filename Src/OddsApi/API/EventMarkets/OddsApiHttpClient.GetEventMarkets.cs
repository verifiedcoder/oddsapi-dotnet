using OddsApi.DTOs;

namespace OddsApi;

internal partial class OddsApiHttpClient
{
    /// <inheritdoc />
    public async Task<GetEventMarketsResponse> GetEventMarketsAsync(GetEventMarketsRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var endpoint = string.Format(Endpoint.EventMarkets.GetEventMarkets, PathSegmentBuilder.Required(request.Sport, nameof(request.Sport)), PathSegmentBuilder.Required(request.EventId, nameof(request.EventId)));

        var queryParams = new Dictionary<string, string?>
        {
            ["regions"] = request.Regions
        };

        if (!string.IsNullOrWhiteSpace(request.Bookmakers))
        {
            queryParams["bookmakers"] = request.Bookmakers;
        }

        if (request.DateFormat is { } dateFormat)
        {
            queryParams["dateFormat"] = dateFormat.ToString().ToLowerInvariant();
        }

        endpoint = QueryStringBuilder.Append(endpoint, queryParams);

        using var responseMessage = await GetAsync(endpoint, cancellationToken).ConfigureAwait(false);

        var headers = HttpResponseHeaderReader.Read(responseMessage);

        var sportingEvent = await httpResponseMessageProcessor.ProcessResponseMessage<SportingEvent>(responseMessage, cancellationToken).ConfigureAwait(false);

        return new GetEventMarketsResponse(sportingEvent, headers);
    }
}
