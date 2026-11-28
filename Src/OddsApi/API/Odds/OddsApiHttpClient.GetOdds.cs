using OddsApi.DTOs;

namespace OddsApi;

internal partial class OddsApiHttpClient
{
    /// <inheritdoc />
    public async Task<GetOddsResponse> GetOddsAsync(GetOddsRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var endpoint = string.Format(Endpoint.Odds.GetOdds, PathSegmentBuilder.Required(request.Sport, nameof(request.Sport)));

        var queryParams = new Dictionary<string, string?>
        {
            ["regions"] = request.Regions
        };

        if (!string.IsNullOrWhiteSpace(request.Markets))
        {
            queryParams["markets"] = request.Markets;
        }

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

        if (request.IncludeRotationNumbers is true)
        {
            queryParams["includeRotationNumbers"] = "true";
        }

        endpoint = QueryStringBuilder.Append(endpoint, queryParams);

        using var responseMessage = await GetAsync(endpoint, cancellationToken).ConfigureAwait(false);

        var headers = HttpResponseHeaderReader.Read(responseMessage);

        var sportingEvents = await httpResponseMessageProcessor.ProcessResponseMessage<IReadOnlyList<SportingEvent>>(responseMessage, cancellationToken).ConfigureAwait(false);

        return new GetOddsResponse(sportingEvents, headers);
    }
}
