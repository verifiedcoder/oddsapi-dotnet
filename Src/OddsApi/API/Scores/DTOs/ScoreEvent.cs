namespace OddsApi.DTOs;

/// <summary>
///     A game returned by the scores endpoint, including live/completed scores where available.
/// </summary>
public class ScoreEvent
{
    /// <summary>
    ///     Gets or sets the unique event id.
    /// </summary>
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    /// <summary>
    ///     Gets or sets the sport key the game belongs to.
    /// </summary>
    [JsonPropertyName("sport_key")]
    public string? SportKey { get; set; }

    /// <summary>
    ///     Gets or sets the human-readable sport title.
    /// </summary>
    [JsonPropertyName("sport_title")]
    public string? SportTitle { get; set; }

    /// <summary>
    ///     Gets or sets the scheduled start time of the game.
    /// </summary>
    [JsonPropertyName("commence_time")]
    public DateTimeOffset? CommenceTime { get; set; }

    /// <summary>
    ///     Gets or sets whether the game has finished.
    /// </summary>
    [JsonPropertyName("completed")]
    public bool? Completed { get; set; }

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
    ///     Gets or sets the per-team scores. <c>null</c> for games that have not started; populated for live and completed
    ///     games.
    /// </summary>
    [JsonPropertyName("scores")]
    public IReadOnlyList<Score>? Scores { get; set; }

    /// <summary>
    ///     Gets or sets when the scores were last updated.
    /// </summary>
    [JsonPropertyName("last_update")]
    public DateTimeOffset? LastUpdate { get; set; }

    /// <summary>
    ///     Gets additional response fields returned by optional include flags or newer API versions.
    /// </summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalData { get; set; }
}
