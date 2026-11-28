namespace OddsApi;

/// <summary>
///     Base response type for Odds API endpoint responses, including response headers and quota metadata.
/// </summary>
public abstract class OddsApiResponse(IReadOnlyDictionary<string, IEnumerable<string>>? headers = null)
{
    /// <summary>
    ///     Gets the response and content headers returned by the API.
    /// </summary>
    public IReadOnlyDictionary<string, IEnumerable<string>> Headers { get; }
        = headers ?? new Dictionary<string, IEnumerable<string>>(StringComparer.OrdinalIgnoreCase);

    /// <summary>
    ///     Gets the number of API requests remaining, when the API returns the <c>x-requests-remaining</c> header.
    /// </summary>
    public int? RequestsRemaining => GetIntHeader("x-requests-remaining");

    /// <summary>
    ///     Gets the number of API requests used, when the API returns the <c>x-requests-used</c> header.
    /// </summary>
    public int? RequestsUsed => GetIntHeader("x-requests-used");

    /// <summary>
    ///     Gets the request cost of the last API call, when the API returns the <c>x-requests-last</c> header.
    /// </summary>
    public int? RequestsLast => GetIntHeader("x-requests-last");

    private int? GetIntHeader(string name)
    {
        if (!Headers.TryGetValue(name, out var values))
        {
            return null;
        }

        var value = values.FirstOrDefault();

        return int.TryParse(value, out var parsed)
            ? parsed
            : null;
    }
}
