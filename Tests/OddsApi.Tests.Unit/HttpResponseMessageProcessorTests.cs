using Microsoft.Extensions.Logging;
using NSubstitute;
using OddsApi.DTOs;
using OddsApi.Handlers;
using OddsApi.Serialization;
using OddsApi.Utilities;
using System.Net;
using System.Net.Mime;
using System.Text;
using System.Text.Json;

namespace OddsApi.Tests.Unit;

public sealed class HttpResponseMessageProcessorTests
{
    private readonly JsonSerializerOptions _jsonSerializerOptions;
    private readonly HttpResponseMessageProcessor _processor;

    public HttpResponseMessageProcessorTests()
    {
        // Arrange
        _jsonSerializerOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            PropertyNameCaseInsensitive = true,
            Converters = { new FlexibleDateTimeOffsetConverter() }
        };

        var logger = Substitute.For<ILogger<HttpResponseMessageProcessor>>();
        var statusCodeHandlerFactory = new StatusCodeHandlerFactory();

        _processor = new HttpResponseMessageProcessor(_jsonSerializerOptions, statusCodeHandlerFactory, new SensitiveDataSanitizer(), true, logger);
    }

    [Fact]
    public async Task ProcessResponseMessage_WithSuccessfulResponse_ShouldReturnDeserializedObject()
    {
        // Arrange
        var expectedObject = new TestModel { Id = 1, Name = "Test" };
        var jsonContent = JsonSerializer.Serialize(expectedObject, _jsonSerializerOptions);
        var responseMessage = CreateHttpResponseMessage(HttpStatusCode.OK, jsonContent);
        var cancellationToken = CancellationToken.None;

        // Act
        var result = await _processor.ProcessResponseMessage<TestModel>(responseMessage, cancellationToken);

        // Assert
        result.ShouldNotBeNull();
        result.Id.ShouldBe(expectedObject.Id);
        result.Name.ShouldBe(expectedObject.Name);
    }

    [Fact]
    public async Task ProcessResponseMessage_WithUnixTimestamp_ShouldReturnDateTimeOffset()
    {
        // Arrange
        const string body = """{"commence_time":1700000000}""";
        var responseMessage = CreateHttpResponseMessage(HttpStatusCode.OK, body);

        // Act
        var result = await _processor.ProcessResponseMessage<SportingEvent>(responseMessage, CancellationToken.None);

        // Assert
        result.CommenceTime.ShouldBe(DateTimeOffset.FromUnixTimeSeconds(1700000000));
    }

    [Fact]
    public async Task ProcessResponseMessage_WithIsoTimestamp_ShouldReturnDateTimeOffset()
    {
        // Arrange
        const string body = """{"commence_time":"2023-11-29T22:40:00Z"}""";
        var responseMessage = CreateHttpResponseMessage(HttpStatusCode.OK, body);

        // Act
        var result = await _processor.ProcessResponseMessage<SportingEvent>(responseMessage, CancellationToken.None);

        // Assert
        result.CommenceTime.ShouldBe(new DateTimeOffset(2023, 11, 29, 22, 40, 0, TimeSpan.Zero));
    }

    [Fact]
    public async Task ProcessResponseMessage_WithNoContent_ShouldThrowOddsApiException()
    {
        // Arrange: every endpoint returns a body, so a 204 must fail through the documented exception
        // rather than hand callers a null result.
        var responseMessage = new HttpResponseMessage(HttpStatusCode.NoContent);

        // Act
        var exception = await Should.ThrowAsync<OddsApiException>(() => _processor.ProcessResponseMessage<SportingEvent>(responseMessage, CancellationToken.None));

        // Assert
        exception.StatusCode.ShouldBe(204);
    }

    [Fact]
    public async Task ProcessResponseMessage_WithOutOfRangeUnixTimestamp_ShouldThrowOddsApiException()
    {
        // Arrange: an epoch value beyond DateTimeOffset's range must stay inside the documented
        // OddsApiException contract instead of leaking ArgumentOutOfRangeException.
        const string body = """{"commence_time":99999999999999999}""";
        var responseMessage = CreateHttpResponseMessage(HttpStatusCode.OK, body);

        // Act
        var exception = await Should.ThrowAsync<OddsApiException>(() => _processor.ProcessResponseMessage<SportingEvent>(responseMessage, CancellationToken.None));

        // Assert
        exception.InnerException.ShouldBeOfType<JsonException>();
    }

    [Fact]
    public async Task ProcessResponseMessage_WithOptionalFields_ShouldPreserveAdditionalData()
    {
        // Arrange
        const string body = """{"id":"evt","rotation_number":"101","bookmakers":[{"key":"book","sid":"book-sid","markets":[{"key":"h2h","outcomes":[{"name":"A","price":1.5,"bet_limit":25}]}]}]}""";
        var responseMessage = CreateHttpResponseMessage(HttpStatusCode.OK, body);

        // Act
        var result = await _processor.ProcessResponseMessage<SportingEvent>(responseMessage, CancellationToken.None);

        // Assert
        result.AdditionalData.ShouldNotBeNull();
        result.AdditionalData.ShouldContainKey("rotation_number");
        var bookmaker = result.Bookmakers.ShouldNotBeNull().Single();
        bookmaker.AdditionalData.ShouldNotBeNull();
        bookmaker.AdditionalData.ShouldContainKey("sid");
        var market = bookmaker.Markets.ShouldNotBeNull().Single();
        var outcome = market.Outcomes.ShouldNotBeNull().Single();
        outcome.AdditionalData.ShouldNotBeNull();
        outcome.AdditionalData.ShouldContainKey("bet_limit");
    }

    [Fact]
    public async Task ProcessResponseMessage_WithBadRequestResponse_ShouldThrowOddsApiExceptionWithCorrectMessage()
    {
        // Arrange
        const string errorContent = "Invalid request data";

        var responseMessage = CreateHttpResponseMessage(HttpStatusCode.BadRequest, errorContent);
        var cancellationToken = CancellationToken.None;

        // Act & Assert
        var exception = await Should.ThrowAsync<OddsApiException>(() => _processor.ProcessResponseMessage<TestModel>(responseMessage, cancellationToken));

        exception.StatusCode.ShouldBe(400);
        exception.Message.ShouldContain("Bad Request");
        exception.ResponseText.ShouldBe(errorContent);
        exception.Headers.ShouldNotBeNull();
    }

    [Fact]
    public async Task ProcessResponseMessage_WithNotFoundResponse_ShouldThrowOddsApiExceptionWithCorrectMessage()
    {
        // Arrange
        const string errorContent = "Resource not found";

        var responseMessage = CreateHttpResponseMessage(HttpStatusCode.NotFound, errorContent);
        var cancellationToken = CancellationToken.None;

        // Act & Assert
        var exception = await Should.ThrowAsync<OddsApiException>(() => _processor.ProcessResponseMessage<TestModel>(responseMessage, cancellationToken));

        exception.StatusCode.ShouldBe(404);
        exception.Message.ShouldContain("Not Found");
        exception.ResponseText.ShouldBe(errorContent);
        exception.Headers.ShouldNotBeNull();
    }

    [Fact]
    public async Task ProcessResponseMessage_WithInternalServerErrorResponse_ShouldThrowOddsApiExceptionWithCorrectMessage()
    {
        // Arrange
        const string errorContent = "Internal server error occurred";

        var responseMessage = CreateHttpResponseMessage(HttpStatusCode.InternalServerError, errorContent);
        var cancellationToken = CancellationToken.None;

        // Act & Assert
        var exception = await Should.ThrowAsync<OddsApiException>(() => _processor.ProcessResponseMessage<TestModel>(responseMessage, cancellationToken));

        exception.StatusCode.ShouldBe(500);
        exception.Message.ShouldContain("Internal Server Error");
        exception.ResponseText.ShouldBe(errorContent);
        exception.Headers.ShouldNotBeNull();
    }

    [Theory]
    [InlineData(HttpStatusCode.BadGateway)]
    [InlineData(HttpStatusCode.ServiceUnavailable)]
    [InlineData(HttpStatusCode.GatewayTimeout)]
    public async Task ProcessResponseMessage_WithNon500ServerError_ShouldThrowServerError(HttpStatusCode statusCode)
    {
        // Arrange
        const string errorContent = "server error occurred";
        var responseMessage = CreateHttpResponseMessage(statusCode, errorContent);

        // Act & Assert
        var exception = await Should.ThrowAsync<OddsApiException>(() => _processor.ProcessResponseMessage<TestModel>(responseMessage, CancellationToken.None));

        exception.StatusCode.ShouldBe((int)statusCode);
        exception.Message.ShouldContain("Server Error");
        exception.ResponseText.ShouldBe(errorContent);
        exception.Headers.ShouldNotBeNull();
    }

    [Theory]
    [InlineData(HttpStatusCode.Conflict)]
    [InlineData(HttpStatusCode.MethodNotAllowed)]
    public async Task ProcessResponseMessage_WithUnhandledStatusCode_ShouldThrowOddsApiExceptionWithUnprocessableResponseMessage(HttpStatusCode statusCode)
    {
        // Arrange
        const string responseContent = "Unhandled error response";

        var responseMessage = CreateHttpResponseMessage(statusCode, responseContent);
        var cancellationToken = CancellationToken.None;

        // Act & Assert
        var exception = await Should.ThrowAsync<OddsApiException>(() => _processor.ProcessResponseMessage<TestModel>(responseMessage, cancellationToken));

        exception.StatusCode.ShouldBe((int)statusCode);
        exception.Message.ShouldContain("Unprocessable Response");
        exception.ResponseText.ShouldBe(responseContent);
        exception.Headers.ShouldNotBeNull();
    }

    [Theory]
    [InlineData(HttpStatusCode.Unauthorized, "Unauthorized")]
    [InlineData(HttpStatusCode.Forbidden, "Forbidden")]
    [InlineData(HttpStatusCode.UnprocessableEntity, "Unprocessable Entity")]
    public async Task ProcessResponseMessage_WithHandledClientError_ShouldThrowWithSpecificMessage(HttpStatusCode statusCode, string expectedMessage)
    {
        // Arrange
        const string responseContent = "client error response";

        var responseMessage = CreateHttpResponseMessage(statusCode, responseContent);
        var cancellationToken = CancellationToken.None;

        // Act & Assert
        var exception = await Should.ThrowAsync<OddsApiException>(() => _processor.ProcessResponseMessage<TestModel>(responseMessage, cancellationToken));

        exception.StatusCode.ShouldBe((int)statusCode);
        exception.Message.ShouldContain(expectedMessage);
        exception.ResponseText.ShouldBe(responseContent);
        exception.Headers.ShouldNotBeNull();
    }

    [Fact]
    public async Task ProcessResponseMessage_WithStructuredErrorBody_ShouldPopulateErrorCodeAndError()
    {
        // Arrange
        const string body = """{"message":"Invalid market","error_code":"INVALID_MARKET","details_url":"https://the-odds-api.com/errors"}""";

        var responseMessage = CreateHttpResponseMessage(HttpStatusCode.UnprocessableEntity, body);
        var cancellationToken = CancellationToken.None;

        // Act & Assert
        var exception = await Should.ThrowAsync<OddsApiException>(() => _processor.ProcessResponseMessage<TestModel>(responseMessage, cancellationToken));

        exception.ErrorCode.ShouldBe("INVALID_MARKET");
        exception.Error.ShouldNotBeNull();
        exception.Error!.Message.ShouldBe("Invalid market");
        exception.Error.DetailsUrl.ShouldBe("https://the-odds-api.com/errors");
    }

    [Fact]
    public async Task ReadObjectResponseAsync_WithValidJsonContent_ShouldReturnObjectResponseResult()
    {
        // Arrange
        var expectedObject = new TestModel { Id = 42, Name = "TestObject" };
        var jsonContent = JsonSerializer.Serialize(expectedObject, _jsonSerializerOptions);
        var responseMessage = CreateHttpResponseMessage(HttpStatusCode.OK, jsonContent);
        var cancellationToken = CancellationToken.None;

        // Act
        var result = await _processor.ReadObjectResponseAsync<TestModel>(responseMessage, new Dictionary<string, IEnumerable<string>>(), cancellationToken);

        // Assert
        result.Object.ShouldNotBeNull();
        result.Object.Id.ShouldBe(expectedObject.Id);
        result.Object.Name.ShouldBe(expectedObject.Name);
        result.Text.ShouldBe(jsonContent);
    }

    [Fact]
    public async Task ReadObjectResponseAsync_WithNullResponseMessage_ShouldThrowArgumentNullException()
    {
        // Arrange
        HttpResponseMessage? responseMessage = null;

        var cancellationToken = CancellationToken.None;

        // Act & Assert
        await Should.ThrowAsync<ArgumentNullException>(() => _processor.ReadObjectResponseAsync<TestModel>(responseMessage, new Dictionary<string, IEnumerable<string>>(), cancellationToken));
    }

    [Fact]
    public async Task ReadObjectResponseAsync_WithInvalidJsonContent_ShouldThrowOddsApiException()
    {
        // Arrange
        const string invalidJson = "{ invalid json content }";

        var responseMessage = CreateHttpResponseMessage(HttpStatusCode.OK, invalidJson);
        var cancellationToken = CancellationToken.None;

        // Act & Assert
        var exception = await Should.ThrowAsync<OddsApiException>(() => _processor.ReadObjectResponseAsync<TestModel>(responseMessage, new Dictionary<string, IEnumerable<string>>(), cancellationToken));

        exception.Message.ShouldContain($"Could not deserialize the response body string as '{typeof(TestModel).FullName}'");
        exception.ResponseText.ShouldBe(invalidJson);
        exception.InnerException.ShouldBeOfType<JsonException>();
    }

    [Fact]
    public async Task ReadObjectResponseAsync_WithNullDeserializationResult_ShouldThrowOddsApiException()
    {
        // Arrange
        const string nullJson = "null";

        var responseMessage = CreateHttpResponseMessage(HttpStatusCode.OK, nullJson);
        var cancellationToken = CancellationToken.None;

        // Act & Assert
        var exception = await Should.ThrowAsync<OddsApiException>(() => _processor.ReadObjectResponseAsync<TestModel>(responseMessage, new Dictionary<string, IEnumerable<string>>(), cancellationToken));

        exception.Message.ShouldContain($"The response body string could not be deserialized as '{typeof(TestModel).FullName}'. Null deserialized response text.");
        exception.ResponseText.ShouldBe(nullJson);
    }

    [Fact]
    public async Task DeserializeResponseText_WithValidResponse_ShouldReturnResponseContent()
    {
        // Arrange
        const string expectedContent = "Test response content";

        var responseMessage = CreateHttpResponseMessage(HttpStatusCode.OK, expectedContent);
        var cancellationToken = CancellationToken.None;

        // Act
        var result = await _processor.DeserializeResponseText(responseMessage, cancellationToken);

        // Assert
        result.ShouldBe(expectedContent);
    }

    [Fact]
    public async Task DeserializeResponseText_WithEmptyResponse_ShouldReturnEmptyString()
    {
        // Arrange
        var responseMessage = CreateHttpResponseMessage(HttpStatusCode.OK, string.Empty);
        var cancellationToken = CancellationToken.None;

        // Act
        var result = await _processor.DeserializeResponseText(responseMessage, cancellationToken);

        // Assert
        result.ShouldBe(string.Empty);
    }

    [Fact]
    public async Task ProcessResponseMessage_WithCancellationToken_ShouldRespectCancellation()
    {
        // Arrange
        var responseMessage = CreateHttpResponseMessage(HttpStatusCode.OK, "{}");

        using var cts = new CancellationTokenSource();

        await cts.CancelAsync();

        // Act & Assert
        await Should.ThrowAsync<OperationCanceledException>(() => _processor.ProcessResponseMessage<TestModel>(responseMessage, cts.Token));
    }

    private static HttpResponseMessage CreateHttpResponseMessage(HttpStatusCode statusCode, string content)
    {
        var responseMessage = new HttpResponseMessage(statusCode)
        {
            Content = new StringContent(content, Encoding.UTF8, MediaTypeNames.Application.Json)
        };

        return responseMessage;
    }

    private sealed class TestModel
    {
        public int Id { get; init; }

        public string Name { get; init; } = "";
    }
}
