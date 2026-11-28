namespace OddsApi.DTOs;

/// <summary>
///     A bookmaker offering odds for a <see cref="SportingEvent" />, along with its markets.
/// </summary>
public class Bookmaker
{
    /// <summary>
    ///     Gets or sets the bookmaker key (e.g. <c>draftkings</c>).
    /// </summary>
    [JsonPropertyName("key")]
    public string? Key { get; set; }

    /// <summary>
    ///     Gets or sets the bookmaker's display title.
    /// </summary>
    [JsonPropertyName("title")]
    public string? Title { get; set; }

    /// <summary>
    ///     Gets or sets when this bookmaker's odds were last updated.
    /// </summary>
    [JsonPropertyName("last_update")]
    public DateTimeOffset? LastUpdate { get; set; }

    /// <summary>
    ///     Gets or sets the markets this bookmaker offers for the event.
    /// </summary>
    [JsonPropertyName("markets")]
    public IReadOnlyList<Market>? Markets { get; set; }

    /// <summary>
    ///     Gets additional response fields returned by optional include flags or newer API versions.
    /// </summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalData { get; set; }
}
