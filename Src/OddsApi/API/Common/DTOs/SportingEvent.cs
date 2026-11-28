namespace OddsApi.DTOs;

/// <summary>
///     Represents a sporting event. Shared across the odds, events, event odds, event markets and historical endpoints.
///     <see cref="Bookmakers" /> is populated only for the odds/markets responses and is absent for the plain events
///     listing.
/// </summary>
public class SportingEvent
{
    /// <summary>
    ///     Gets or sets the unique event id.
    /// </summary>
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    /// <summary>
    ///     Gets or sets the sport key the event belongs to (e.g. <c>americanfootball_nfl</c>).
    /// </summary>
    [JsonPropertyName("sport_key")]
    public string? SportKey { get; set; }

    /// <summary>
    ///     Gets or sets the human-readable sport title.
    /// </summary>
    [JsonPropertyName("sport_title")]
    public string? SportTitle { get; set; }

    /// <summary>
    ///     Gets or sets the scheduled start time of the event.
    /// </summary>
    [JsonPropertyName("commence_time")]
    public DateTimeOffset? CommenceTime { get; set; }

    /// <summary>
    ///     Gets or sets the home team.
    /// </summary>
    [JsonPropertyName("home_team")]
    public string? HomeTeam { get; set; }

    /// <summary>
    ///     Gets or sets the away team.
    /// </summary>
    [JsonPropertyName("away_team")]
    public string? AwayTeam { get; set; }

    /// <summary>
    ///     Gets or sets the bookmakers and their odds. Populated for odds/markets responses; <c>null</c> for the plain events
    ///     listing.
    /// </summary>
    [JsonPropertyName("bookmakers")]
    public IReadOnlyList<Bookmaker>? Bookmakers { get; set; }

    /// <summary>
    ///     Gets additional response fields returned by optional include flags or newer API versions.
    /// </summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalData { get; set; }
}
