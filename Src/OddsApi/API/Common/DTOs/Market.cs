namespace OddsApi.DTOs;

/// <summary>
///     A betting market offered by a <see cref="Bookmaker" /> (e.g. <c>h2h</c>, <c>spreads</c>, <c>totals</c>).
/// </summary>
public class Market
{
    /// <summary>
    ///     Gets or sets the market key (e.g. <c>h2h</c>, <c>spreads</c>, <c>totals</c>).
    /// </summary>
    [JsonPropertyName("key")]
    public string? Key { get; set; }

    /// <summary>
    ///     Gets or sets when the market was last updated. Present on event-level responses (event odds / event markets);
    ///     absent on the bulk
    ///     odds endpoint.
    /// </summary>
    [JsonPropertyName("last_update")]
    public DateTimeOffset? LastUpdate { get; set; }

    /// <summary>
    ///     Gets or sets the available outcomes. Absent on the event markets endpoint, which lists markets without outcomes.
    /// </summary>
    [JsonPropertyName("outcomes")]
    public IReadOnlyList<Outcome>? Outcomes { get; set; }

    /// <summary>
    ///     Gets additional response fields returned by optional include flags or newer API versions.
    /// </summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalData { get; set; }
}
