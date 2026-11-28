namespace OddsApi;

/// <summary>
///     Reads the whole response body before the response leaves the resilience pipeline. This handler is
///     registered innermost, so the body read is bounded by the per-attempt timeout and a body that stalls
///     or fails mid-stream is retried like any other transient fault, instead of hanging the caller after
///     the policies have already completed.
/// </summary>
internal sealed class ResponseBufferingHandler : DelegatingHandler
{
    /// <inheritdoc />
    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        var response = await base.SendAsync(request, cancellationToken).ConfigureAwait(false);

        try
        {
#if NET9_0_OR_GREATER
            await response.Content.LoadIntoBufferAsync(cancellationToken).ConfigureAwait(false);
#else
            // Buffers the content in place; LoadIntoBufferAsync has no cancellable overload before .NET 9.
            _ = await response.Content.ReadAsByteArrayAsync(cancellationToken).ConfigureAwait(false);
#endif

            return response;
        }
        catch
        {
            response.Dispose();

            throw;
        }
    }
}
