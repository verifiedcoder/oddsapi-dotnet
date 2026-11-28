using OddsApi.DTOs;

namespace OddsApi;

internal partial class OddsApiHttpClient
{
    /// <inheritdoc />
    public async Task<GetEventsResponse> GetEventsAsync(GetEventsRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var endpoint = string.Format(Endpoint.Events.GetEvents, PathSegmentBuilder.Required(request.Sport, nameof(request.Sport)));

        var queryParams = new Dictionary<string, string?>();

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

        if (queryParams.Count > 0)
        {
            endpoint = QueryStringBuilder.Append(endpoint, queryParams);
        }

        using var responseMessage = await GetAsync(endpoint, cancellationToken).ConfigureAwait(false);

        var headers = HttpResponseHeaderReader.Read(responseMessage);

        var sportingEvents = await httpResponseMessageProcessor.ProcessResponseMessage<IReadOnlyList<SportingEvent>>(responseMessage, cancellationToken).ConfigureAwait(false);

        return new GetEventsResponse(sportingEvents, headers);
    }
}
