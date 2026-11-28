namespace OddsApi.Utilities;

/// <summary>
///     Provides functionality to sanitize sensitive data from content before logging.
/// </summary>
internal interface ISensitiveDataSanitizer
{
    /// <summary>
    ///     Sanitizes sensitive data from the provided content.
    /// </summary>
    /// <param name="content">The content to sanitize.</param>
    /// <returns>The sanitized content with sensitive data removed or masked.</returns>
    string Sanitize(string content);
}
