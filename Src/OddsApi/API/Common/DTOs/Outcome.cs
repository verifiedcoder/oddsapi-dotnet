namespace OddsApi.DTOs;

/// <summary>
///     A single selectable outcome within a <see cref="Market" /> (e.g. a team to win, or an over/under line).
/// </summary>
public class Outcome
{
    /// <summary>
    ///     Gets or sets the outcome name (typically a team name, or <c>Over</c>/<c>Under</c>).
    /// </summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    /// <summary>
    ///     Gets or sets a further description, present for player-prop / participant-level markets.
    /// </summary>
    /// <remarks>Optional</remarks>
    [JsonPropertyName("description")]
    public string? Description { get; set; }

    /// <summary>
    ///     Gets or sets the odds price for this outcome, in the requested odds format.
    /// </summary>
    [JsonPropertyName("price")]
    public double? Price { get; set; }

    /// <summary>
    ///     Gets or sets the handicap or total line (e.g. for spreads / totals markets).
    /// </summary>
    /// <remarks>Optional.</remarks>
    [JsonPropertyName("point")]
    public double? Point { get; set; }

    /// <summary>
    ///     Gets additional response fields returned by optional include flags or newer API versions.
    /// </summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalData { get; set; }
}
