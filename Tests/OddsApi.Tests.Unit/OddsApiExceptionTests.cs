namespace OddsApi.Tests.Unit;

public sealed class OddsApiExceptionTests
{
    [Fact]
    public void ResponseText_UnderTheCap_IsRetainedVerbatim()
    {
        // Arrange & Act
        var exception = new OddsApiException("Bad Request", 400, "short body");

        // Assert
        exception.ResponseText.ShouldBe("short body");
    }

    [Fact]
    public void ResponseText_OverTheCap_IsTruncated()
    {
        // Arrange
        var hugeBody = new string('x', 100_000);

        // Act
        var exception = new OddsApiException("Bad Request", 400, hugeBody);

        // Assert
        exception.ResponseText.ShouldNotBeNull();
        exception.ResponseText.Length.ShouldBeLessThan(10_000);
        exception.ResponseText.ShouldEndWith("... (truncated)");
    }

    [Fact]
    public void Message_ContainsStatusCode()
    {
        // Arrange & Act
        var exception = new OddsApiException("Unauthorized", 401);

        // Assert
        exception.Message.ShouldContain("Unauthorized");
        exception.Message.ShouldContain("401");
        exception.StatusCode.ShouldBe(401);
    }
}
