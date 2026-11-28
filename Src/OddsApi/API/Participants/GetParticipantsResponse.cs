using OddsApi.DTOs;

namespace OddsApi;

/// <summary>
///     The response from the participants endpoint.
/// </summary>
public class GetParticipantsResponse(IReadOnlyList<Participant> data, IReadOnlyDictionary<string, IEnumerable<string>>? headers = null) : OddsApiResponse(headers)
{
    /// <summary>
    ///     Gets the teams or players for the sport.
    /// </summary>
    public IReadOnlyList<Participant> Data { get; init; } = data;
}
