namespace OddsApi.Utilities;

internal static class PathSegmentBuilder
{
    public static string Required(string? value, string parameterName)
        => string.IsNullOrWhiteSpace(value)
            ? throw new ArgumentException("A non-empty path segment is required.", parameterName)
            : Uri.EscapeDataString(value);
}
