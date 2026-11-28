using OddsApi.DTOs;

namespace OddsApi;

internal partial class OddsApiHttpClient
{
    /// <inheritdoc />
    public async Task<GetHistoricalOddsResponse> GetHistoricalOddsAsync(GetHistoricalOddsRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var endpoint = string.Format(Endpoint.HistoricalOdds.GetHistoricalOdds, PathSegmentBuilder.Required(request.Sport, nameof(request.Sport)));

        var queryParams = new Dictionary<string, string?>
        {
            ["regions"] = request.Regions,
            ["markets"] = request.Markets,
            ["date"] = ApiDateFormatter.Format(request.Date)
        };

        if (request.DateFormat is { } dateFormat)
        {
            queryParams["dateFormat"] = dateFormat.ToString().ToLowerInvariant();
        }

        if (request.OddsFormat is { } oddsFormat)
        {
            queryParams["oddsFormat"] = oddsFormat.ToString().ToLowerInvariant();
        }

        if (!string.IsNullOrWhiteSpace(request.EventIds))
        {
            queryParams["eventIds"] = request.EventIds;
        }

        if (!string.IsNullOrWhiteSpace(request.Bookmakers))
        {
            queryParams["bookmakers"] = request.Bookmakers;
        }

        if (request.CommenceTimeFrom is { } commenceTimeFrom)
        {
            queryParams["commenceTimeFrom"] = ApiDateFormatter.Format(commenceTimeFrom);
        }

        if (request.CommenceTimeTo is { } commenceTimeTo)
        {
            queryParams["commenceTimeTo"] = ApiDateFormatter.Format(commenceTimeTo);
        }

        if (request.IncludeLinks is true)
        {
            queryParams["includeLinks"] = "true";
        }

        if (request.IncludeSids is true)
        {
            queryParams["includeSids"] = "true";
        }

        if (request.IncludeBetLimits is true)
        {
            queryParams["includeBetLimits"] = "true";
        }

        endpoint = QueryStringBuilder.Append(endpoint, queryParams);

        using var responseMessage = await GetAsync(endpoint, cancellationToken).ConfigureAwait(false);

        var headers = HttpResponseHeaderReader.Read(responseMessage);

        var snapshot = await httpResponseMessageProcessor.ProcessResponseMessage<HistoricalSnapshot<IReadOnlyList<SportingEvent>>>(responseMessage, cancellationToken).ConfigureAwait(false);

        return new GetHistoricalOddsResponse(snapshot, headers);
    }
}
