namespace OddsApi;

/// <summary>
///     Parameters for the participants endpoint.
/// </summary>
public sealed class GetParticipantsRequest
{
    /// <summary>
    ///     Gets or sets the sport key (from the sports endpoint).
    /// </summary>
    /// <remarks>Required.</remarks>
    public required string Sport { get; set; }
}
