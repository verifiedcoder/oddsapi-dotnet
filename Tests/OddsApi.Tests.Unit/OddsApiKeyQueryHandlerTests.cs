using System.Net;

namespace OddsApi.Tests.Unit;

public sealed class OddsApiKeyQueryHandlerTests
{
    [Fact]
    public async Task SendAsync_AppendsApiKeyToQuery()
    {
        // Arrange
        var inner = new CapturingHandler();
        using var handler = new OddsApiKeyQueryHandler("secret-key");

        handler.InnerHandler = inner;

        using var invoker = new HttpMessageInvoker(handler);
        using var request = new HttpRequestMessage(HttpMethod.Get, "https://api.the-odds-api.com/v4/sports?regions=us");

        // Act
        await invoker.SendAsync(request, TestContext.Current.CancellationToken);

        // Assert
        inner.RequestUri.ShouldNotBeNull();
        inner.RequestUri!.Query.ShouldContain("apiKey=secret-key");
        inner.RequestUri.Query.ShouldContain("regions=us");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task SendAsync_WithBlankKey_DoesNotAppendApiKey(string apiKey)
    {
        // Arrange
        var inner = new CapturingHandler();
        using var handler = new OddsApiKeyQueryHandler(apiKey);

        handler.InnerHandler = inner;

        using var invoker = new HttpMessageInvoker(handler);
        using var request = new HttpRequestMessage(HttpMethod.Get, "https://api.the-odds-api.com/v4/sports");

        // Act
        await invoker.SendAsync(request, TestContext.Current.CancellationToken);

        // Assert
        inner.RequestUri.ShouldNotBeNull();
        inner.RequestUri!.Query.ShouldNotContain("apiKey");
    }

    private sealed class CapturingHandler : HttpMessageHandler
    {
        public Uri? RequestUri { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            RequestUri = request.RequestUri;

            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK));
        }
    }
}
