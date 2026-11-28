using OddsApi.DTOs;

namespace OddsApi;

internal partial class OddsApiHttpClient
{
    /// <inheritdoc />
    public async Task<GetHistoricalEventOddsResponse> GetHistoricalEventOddsAsync(GetHistoricalEventOddsRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var endpoint = string.Format(Endpoint.HistoricalEventOdds.GetHistoricalEventOdds, PathSegmentBuilder.Required(request.Sport, nameof(request.Sport)), PathSegmentBuilder.Required(request.EventId, nameof(request.EventId)));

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

        if (!string.IsNullOrWhiteSpace(request.Bookmakers))
        {
            queryParams["bookmakers"] = request.Bookmakers;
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

        if (request.IncludeMultipliers is true)
        {
            queryParams["includeMultipliers"] = "true";
        }

        endpoint = QueryStringBuilder.Append(endpoint, queryParams);

        using var responseMessage = await GetAsync(endpoint, cancellationToken).ConfigureAwait(false);

        var headers = HttpResponseHeaderReader.Read(responseMessage);

        var snapshot = await httpResponseMessageProcessor.ProcessResponseMessage<HistoricalSnapshot<SportingEvent>>(responseMessage, cancellationToken).ConfigureAwait(false);

        return new GetHistoricalEventOddsResponse(snapshot, headers);
    }
}
