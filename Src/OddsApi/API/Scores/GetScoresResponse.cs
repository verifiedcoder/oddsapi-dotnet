using OddsApi.DTOs;

namespace OddsApi;

/// <summary>
///     The response from the scores endpoint.
/// </summary>
public class GetScoresResponse(IReadOnlyList<ScoreEvent> data, IReadOnlyDictionary<string, IEnumerable<string>>? headers = null) : OddsApiResponse(headers)
{
    /// <summary>
    ///     Gets the games and their scores.
    /// </summary>
    public IReadOnlyList<ScoreEvent> Data { get; init; } = data;
}
