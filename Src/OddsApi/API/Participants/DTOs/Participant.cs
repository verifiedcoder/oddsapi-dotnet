namespace OddsApi.DTOs;

/// <summary>
///     A team or player (participant) in a sport, from the participants endpoint.
/// </summary>
public class Participant
{
    /// <summary>
    ///     Gets or sets the unique participant id.
    /// </summary>
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    /// <summary>
    ///     Gets or sets the participant's full name.
    /// </summary>
    [JsonPropertyName("full_name")]
    public string? FullName { get; set; }

    /// <summary>
    ///     Gets additional response fields returned by optional include flags or newer API versions.
    /// </summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalData { get; set; }
}
