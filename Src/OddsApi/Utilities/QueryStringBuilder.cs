namespace OddsApi.Utilities;

/// <summary>
///     Appends URL-encoded query-string parameters to a URI. A tiny internal replacement for
///     <c>Microsoft.AspNetCore.WebUtilities.QueryHelpers.AddQueryString</c> so the SDK does not take a dependency on
///     ASP.NET Core.
/// </summary>
internal static class QueryStringBuilder
{
    /// <summary>
    ///     Appends the supplied parameters to <paramref name="uri" />. Entries with a <c>null</c> value are skipped; keys and
    ///     values are URL-encoded. Chooses <c>?</c> or <c>&amp;</c> based on whether the URI already contains a query.
    /// </summary>
    public static string Append(string uri, IReadOnlyDictionary<string, string?> parameters)
    {
        if (parameters.Count == 0)
        {
            return uri;
        }

        var builder = new StringBuilder(uri);
        var hasQuery = uri.Contains('?');

        foreach (var (key, value) in parameters)
        {
            if (value is null)
            {
                continue;
            }

            builder.Append(hasQuery ? '&' : '?');
            hasQuery = true;
            builder.Append(Uri.EscapeDataString(key));
            builder.Append('=');
            builder.Append(Uri.EscapeDataString(value));
        }

        return builder.ToString();
    }

    /// <summary>
    ///     Appends a single URL-encoded <paramref name="key" />/<paramref name="value" /> parameter to <paramref name="uri" />
    ///     .
    /// </summary>
    public static string Append(string uri, string key, string value)
        => Append(uri, new Dictionary<string, string?> { [key] = value });
}
