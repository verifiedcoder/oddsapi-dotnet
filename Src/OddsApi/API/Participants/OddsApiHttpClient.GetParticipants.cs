using OddsApi.DTOs;

namespace OddsApi;

internal partial class OddsApiHttpClient
{
    /// <inheritdoc />
    public async Task<GetParticipantsResponse> GetParticipantsAsync(GetParticipantsRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var endpoint = string.Format(Endpoint.Participants.GetParticipants, PathSegmentBuilder.Required(request.Sport, nameof(request.Sport)));

        using var responseMessage = await GetAsync(endpoint, cancellationToken).ConfigureAwait(false);

        var headers = HttpResponseHeaderReader.Read(responseMessage);

        var participants = await httpResponseMessageProcessor.ProcessResponseMessage<IReadOnlyList<Participant>>(responseMessage, cancellationToken).ConfigureAwait(false);

        return new GetParticipantsResponse(participants, headers);
    }
}
