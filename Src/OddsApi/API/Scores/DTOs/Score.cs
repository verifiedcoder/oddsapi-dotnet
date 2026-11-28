namespace OddsApi.DTOs;

/// <summary>
///     A single participant's score within a <see cref="ScoreEvent" />.
/// </summary>
public class Score
{
    /// <summary>
    ///     Gets or sets the participant (team) name.
    /// </summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    /// <summary>
    ///     Gets or sets the score, returned as a string by the API (e.g. <c>"20"</c>).
    /// </summary>
    [JsonPropertyName("score")]
    public string? Points { get; set; }

    /// <summary>
    ///     Gets additional response fields returned by optional include flags or newer API versions.
    /// </summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalData { get; set; }
}
