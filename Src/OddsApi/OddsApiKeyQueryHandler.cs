namespace OddsApi;

/// <summary>
///     A <see cref="DelegatingHandler" /> that appends the configured <c>apiKey</c> query-string parameter to every
///     outgoing request. A blank key is left untouched.
/// </summary>
/// <param name="apiKey">The Odds API subscription key to append.</param>
internal sealed class OddsApiKeyQueryHandler(string apiKey) : DelegatingHandler
{
    /// <inheritdoc />
    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        if (!string.IsNullOrWhiteSpace(apiKey) && request.RequestUri is not null)
        {
            request.RequestUri = new Uri(QueryStringBuilder.Append(request.RequestUri.ToString(), "apiKey", apiKey));
        }

        return base.SendAsync(request, cancellationToken);
    }
}
