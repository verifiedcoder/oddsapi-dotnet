namespace OddsApi.DTOs;

/// <summary>
///     The structured error body returned by the Odds API on a failed request, e.g.
///     <c>{ "message": "...", "error_code": "INVALID_MARKET", "details_url": "..." }</c>.
/// </summary>
public class ApiError
{
    /// <summary>
    ///     Gets or sets a human-readable description of the error.
    /// </summary>
    [JsonPropertyName("message")]
    public string? Message { get; set; }

    /// <summary>
    ///     Gets or sets the machine-readable error code (e.g. <c>INVALID_KEY</c>, <c>INVALID_MARKET</c>).
    /// </summary>
    [JsonPropertyName("error_code")]
    public string? ErrorCode { get; set; }

    /// <summary>
    ///     Gets or sets a link to documentation describing the error, when provided.
    /// </summary>
    [JsonPropertyName("details_url")]
    public string? DetailsUrl { get; set; }
}
