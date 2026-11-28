using System.Globalization;

namespace OddsApi.Utilities;

/// <summary>
///     Formats timestamps for Odds API query parameters. The API requires ISO 8601 UTC at second
///     precision (e.g. <c>2023-11-29T22:42:00Z</c>); fractional seconds are rejected, so values are
///     normalized to UTC and truncated to whole seconds.
/// </summary>
internal static class ApiDateFormatter
{
    /// <summary>
    ///     Formats <paramref name="value" /> as ISO 8601 UTC with second precision.
    /// </summary>
    public static string Format(DateTimeOffset value)
        => value.UtcDateTime.ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", CultureInfo.InvariantCulture);
}
