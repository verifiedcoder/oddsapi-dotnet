using OddsApi.DTOs;
using System.Globalization;

namespace OddsApi;

internal partial class OddsApiHttpClient
{
    /// <inheritdoc />
    public async Task<GetScoresResponse> GetScoresAsync(GetScoresRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var endpoint = string.Format(Endpoint.Scores.GetScores, PathSegmentBuilder.Required(request.Sport, nameof(request.Sport)));

        var queryParams = new Dictionary<string, string?>();

        if (request.DaysFrom is { } daysFrom)
        {
            // The API accepts 1-3; fail here with a clear message instead of an opaque server-side 422.
            ArgumentOutOfRangeException.ThrowIfLessThan(daysFrom, 1, nameof(request.DaysFrom));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(daysFrom, 3, nameof(request.DaysFrom));

            queryParams["daysFrom"] = daysFrom.ToString(CultureInfo.InvariantCulture);
        }

        if (request.DateFormat is { } dateFormat)
        {
            queryParams["dateFormat"] = dateFormat.ToString().ToLowerInvariant();
        }

        if (!string.IsNullOrWhiteSpace(request.EventIds))
        {
            queryParams["eventIds"] = request.EventIds;
        }

        if (queryParams.Count > 0)
        {
            endpoint = QueryStringBuilder.Append(endpoint, queryParams);
        }

        using var responseMessage = await GetAsync(endpoint, cancellationToken).ConfigureAwait(false);

        var headers = HttpResponseHeaderReader.Read(responseMessage);

        var scores = await httpResponseMessageProcessor.ProcessResponseMessage<IReadOnlyList<ScoreEvent>>(responseMessage, cancellationToken).ConfigureAwait(false);

        return new GetScoresResponse(scores, headers);
    }
}
