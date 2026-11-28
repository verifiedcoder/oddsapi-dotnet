namespace OddsApi.DTOs;

/// <summary>
///     A sport (or competition) available from the sports endpoint.
/// </summary>
public class Sport
{
    /// <summary>
    ///     Gets or sets the sport key used in other requests (e.g. <c>americanfootball_nfl</c>).
    /// </summary>
    [JsonPropertyName("key")]
    public string? Key { get; set; }

    /// <summary>
    ///     Gets or sets the group the sport belongs to (e.g. <c>American Football</c>).
    /// </summary>
    [JsonPropertyName("group")]
    public string? Group { get; set; }

    /// <summary>
    ///     Gets or sets the human-readable title (e.g. <c>NFL</c>).
    /// </summary>
    [JsonPropertyName("title")]
    public string? Title { get; set; }

    /// <summary>
    ///     Gets or sets a short description of the sport.
    /// </summary>
    [JsonPropertyName("description")]
    public string? Description { get; set; }

    /// <summary>
    ///     Gets or sets whether the sport is currently in season / active.
    /// </summary>
    [JsonPropertyName("active")]
    public bool? Active { get; set; }

    /// <summary>
    ///     Gets or sets whether the sport is an outrights/futures market rather than head-to-head games.
    /// </summary>
    [JsonPropertyName("has_outrights")]
    public bool? HasOutrights { get; set; }

    /// <summary>
    ///     Gets additional response fields returned by optional include flags or newer API versions.
    /// </summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalData { get; set; }
}
