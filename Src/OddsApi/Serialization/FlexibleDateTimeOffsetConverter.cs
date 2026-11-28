using System.Globalization;

namespace OddsApi.Serialization;

/// <summary>
///     Reads API timestamps returned either as ISO 8601 strings or Unix epoch seconds.
/// </summary>
internal sealed class FlexibleDateTimeOffsetConverter : JsonConverter<DateTimeOffset>
{
    public override DateTimeOffset Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        // ReSharper disable once SwitchExpressionHandlesSomeKnownEnumValuesWithExceptionInDefault as intentionally accepting only two JSON shapes
        return reader.TokenType switch
        {
            JsonTokenType.String => ReadString(reader.GetString()),
            JsonTokenType.Number => ReadNumber(ref reader),
            _                    => throw new JsonException($"Unexpected token parsing {nameof(DateTimeOffset)}. Token: {reader.TokenType}.")
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        DateTimeOffset value,
        JsonSerializerOptions options)
        => writer.WriteStringValue(value.ToString("O", CultureInfo.InvariantCulture));

    private static DateTimeOffset ReadString(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new JsonException("Cannot parse an empty timestamp.");
        }

        if (long.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var unixSeconds))
        {
            return FromUnixSeconds(unixSeconds);
        }

        return DateTimeOffset.TryParse(
            value,
            CultureInfo.InvariantCulture,
            DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal,
            out var parsed)
            ? parsed
            : throw new JsonException($"Cannot parse timestamp value '{value}'.");
    }

    private static DateTimeOffset ReadNumber(ref Utf8JsonReader reader)
    {
        if (reader.TryGetInt64(out var unixSeconds))
        {
            return FromUnixSeconds(unixSeconds);
        }

        var unixSecondsWithFraction = reader.GetDouble();

        try
        {
            var wholeSeconds = (long)Math.Truncate(unixSecondsWithFraction);
            var fractionalSeconds = unixSecondsWithFraction - wholeSeconds;

            return DateTimeOffset.FromUnixTimeSeconds(wholeSeconds)
                                 .AddTicks((long)(fractionalSeconds * TimeSpan.TicksPerSecond));
        }
        catch (Exception exception) when (exception is ArgumentOutOfRangeException or OverflowException)
        {
            // Keep converter faults inside the JsonException contract so callers only ever see
            // OddsApiException from the response pipeline (which wraps JsonException).
            throw new JsonException($"Timestamp value '{unixSecondsWithFraction}' is outside the representable range.", exception);
        }
    }

    private static DateTimeOffset FromUnixSeconds(long unixSeconds)
    {
        try
        {
            return DateTimeOffset.FromUnixTimeSeconds(unixSeconds);
        }
        catch (ArgumentOutOfRangeException exception)
        {
            throw new JsonException($"Timestamp value '{unixSeconds}' is outside the representable range.", exception);
        }
    }
}
