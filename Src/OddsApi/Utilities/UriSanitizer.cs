using System.Text.RegularExpressions;

namespace OddsApi.Utilities;

/// <summary>
///     Masks the <c>apiKey</c> query-string value in request URIs before they are logged. The Odds API
///     authenticates via a query parameter, so any handler that logs the final request URI would otherwise
///     write the credential to the consumer's logs.
/// </summary>
internal static partial class UriSanitizer
{
    private const string Mask = "$1***";

    /// <summary>
    ///     Returns <paramref name="uri" /> as a string with any <c>apiKey</c> query value replaced by <c>***</c>.
    /// </summary>
    public static string MaskApiKey(Uri? uri)
        => uri is null ? "" : ApiKeyQueryValue().Replace(uri.ToString(), Mask);

    [GeneratedRegex(@"([?&]apiKey=)[^&#]*", RegexOptions.IgnoreCase)]
    private static partial Regex ApiKeyQueryValue();
}
