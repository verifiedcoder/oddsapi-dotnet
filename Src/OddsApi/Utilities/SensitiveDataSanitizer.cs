using System.Text.Encodings.Web;
using System.Text.RegularExpressions;

namespace OddsApi.Utilities;

/// <summary>
///     Provides functionality to sanitize sensitive data from JSON content and other formats before logging.
/// </summary>
[UsedImplicitly]
internal class SensitiveDataSanitizer(
    string[]? sensitiveFields = null,
    string maskValue = "***") : ISensitiveDataSanitizer
{
    // Note: bare "key" is deliberately NOT in this list. The Odds API uses "key" as the identifier
    // field for sports, bookmakers and markets, so masking it would corrupt otherwise-useful
    // diagnostics; the credential-bearing variants (apikey, api_key, privatekey, ...) are covered.
    private static readonly string[] DefaultSensitiveFields =
    [
        "password", "apikey", "api_key", "token", "secret", "authorization",
        "auth", "credential", "privatekey", "private_key", "accesstoken",
        "access_token", "refreshtoken", "refresh_token", "sessionid", "session_id"
    ];

    private readonly string[] _sensitiveFields = sensitiveFields ?? DefaultSensitiveFields;

    /// <summary>
    ///     Sanitizes sensitive data from the provided content.
    /// </summary>
    /// <param name="content">The content to sanitize.</param>
    /// <returns>The sanitized content with sensitive data removed or masked.</returns>
    public string Sanitize(string content)
    {
        if (string.IsNullOrWhiteSpace(content))
        {
            return content;
        }

        try
        {
            // Try to parse as JSON first
            var json = IsJson(content)
                ? SanitizeJson(content)
                : SanitizeWithRegex(content);

            return json;
        }
        catch
        {
            // If sanitization fails, fall back to regex approach
            return SanitizeWithRegex(content);
        }
    }

    private static bool IsJson(string content)
    {
        content = content.Trim();

        return (content.StartsWith('{') && content.EndsWith('}')) ||
               (content.StartsWith('[') && content.EndsWith(']'));
    }

    private string SanitizeJson(string jsonContent)
    {
        using var document = JsonDocument.Parse(jsonContent);

        using var ms = new MemoryStream();
        var writerOptions = new JsonWriterOptions
        {
            Indented = false,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        using (var writer = new Utf8JsonWriter(ms, writerOptions))
        {
            WriteElement(writer, document.RootElement);
        }

        return Encoding.UTF8.GetString(ms.ToArray());
    }

    private void WriteElement(Utf8JsonWriter writer, JsonElement element)
    {
        // ReSharper disable once SwitchStatementHandlesSomeKnownEnumValuesWithDefault as handled by default case
        switch (element.ValueKind)
        {
            case JsonValueKind.Object:

                writer.WriteStartObject();

                foreach (var prop in element.EnumerateObject())
                {
                    var key = prop.Name;
                    var isSensitive = _sensitiveFields.Any(field => string.Equals(field, key, StringComparison.OrdinalIgnoreCase));

                    if (isSensitive)
                    {
                        writer.WriteString(key, maskValue);

                        continue;
                    }

                    writer.WritePropertyName(key);
                    WriteElement(writer, prop.Value);
                }

                writer.WriteEndObject();

                break;

            case JsonValueKind.Array:

                writer.WriteStartArray();

                foreach (var item in element.EnumerateArray())
                {
                    WriteElement(writer, item);
                }

                writer.WriteEndArray();

                break;

            case JsonValueKind.String:

                writer.WriteStringValue(element.GetString());

                break;

            case JsonValueKind.Number:

                // Try to preserve integer/decimal where possible
                if (element.TryGetInt32(out var i32))
                {
                    writer.WriteNumberValue(i32);
                }
                else if (element.TryGetInt64(out var i64))
                {
                    writer.WriteNumberValue(i64);
                }
                else if (element.TryGetDecimal(out var dec))
                {
                    writer.WriteNumberValue(dec);
                }
                else
                {
                    writer.WriteNumberValue(element.GetDouble());
                }

                break;

            case JsonValueKind.True:
            case JsonValueKind.False:

                writer.WriteBooleanValue(element.GetBoolean());

                break;

            case JsonValueKind.Null:

                writer.WriteNullValue();

                break;

            // JsonValueKind.Undefined
            default:

                // Fallback: write raw text as string
                writer.WriteStringValue(element.GetRawText());

                break;
        }
    }

    private string SanitizeWithRegex(string content)
    {
        // Build a regex pattern per field in a normal (non-raw) string form to avoid escaping mistakes.
        return _sensitiveFields
               .Select(field =>
               {
                   // Match optional single or double quotes around the field name, then a colon or equals,
                   // then an optional quoted value (stops at commas, braces, whitespace or quotes). The \b
                   // prevents substring hits inside longer identifiers (e.g. "monkey" must not match "key").
                   var escaped = Regex.Escape(field);
                   var pattern = "([\"']?\\b" + escaped + "[\"']?)\\s*[:=]\\s*[\"']?([^,\\s\\n\\r}\\\"']+)[\"']?";

                   return pattern;
               })
               .Aggregate(content, (current, pattern) => Regex.Replace(current, pattern, $"$1: \"{maskValue}\"", RegexOptions.IgnoreCase));
    }
}
