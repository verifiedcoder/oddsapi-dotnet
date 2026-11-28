namespace OddsApi;

internal static class HttpResponseHeaderReader
{
    public static IReadOnlyDictionary<string, IEnumerable<string>> Read(HttpResponseMessage responseMessage)
    {
        var headers = new Dictionary<string, IEnumerable<string>>(StringComparer.OrdinalIgnoreCase);

        foreach (var header in responseMessage.Headers)
        {
            headers[header.Key] = header.Value;
        }

        if (!responseMessage.Content.Headers.Any())
        {
            return headers;
        }

        foreach (var header in responseMessage.Content.Headers)
        {
            headers[header.Key] = header.Value;
        }

        return headers;
    }
}
