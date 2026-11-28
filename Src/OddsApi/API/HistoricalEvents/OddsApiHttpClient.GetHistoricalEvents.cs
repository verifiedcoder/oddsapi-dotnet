using OddsApi.DTOs;

namespace OddsApi;

internal partial class OddsApiHttpClient
{
    /// <inheritdoc />
    public async Task<GetHistoricalEventsResponse> GetHistoricalEventsAsync(GetHistoricalEventsRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var endpoint = string.Format(Endpoint.HistoricalEvents.GetHistoricalEvents, PathSegmentBuilder.Required(request.Sport, nameof(request.Sport)));

        var queryParams = new Dictionary<string, string?>
        {
            ["date"] = ApiDateFormatter.Format(request.Date)
        };

        if (request.DateFormat is { } dateFormat)
        {
            queryParams["dateFormat"] = dateFormat.ToString().ToLowerInvariant();
        }

        if (!string.IsNullOrWhiteSpace(request.EventIds))
        {
            queryParams["eventIds"] = request.EventIds;
        }

        if (request.CommenceTimeFrom is { } commenceTimeFrom)
        {
            queryParams["commenceTimeFrom"] = ApiDateFormatter.Format(commenceTimeFrom);
        }

        if (request.CommenceTimeTo is { } commenceTimeTo)
        {
            queryParams["commenceTimeTo"] = ApiDateFormatter.Format(commenceTimeTo);
        }

        if (request.IncludeRotationNumbers is true)
        {
            queryParams["includeRotationNumbers"] = "true";
        }

        endpoint = QueryStringBuilder.Append(endpoint, queryParams);

        using var responseMessage = await GetAsync(endpoint, cancellationToken).ConfigureAwait(false);

        var headers = HttpResponseHeaderReader.Read(responseMessage);

        var snapshot = await httpResponseMessageProcessor.ProcessResponseMessage<HistoricalSnapshot<IReadOnlyList<SportingEvent>>>(responseMessage, cancellationToken).ConfigureAwait(false);

        return new GetHistoricalEventsResponse(snapshot, headers);
    }
}
