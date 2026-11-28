using OddsApi.Utilities;
using System.Text.Json;

namespace OddsApi.Tests.Unit.Utilities;

public sealed class SensitiveDataSanitizerTests
{
    [Fact]
    public void Constructor_WithDefaultParameters_ShouldUseDefaultValues()
    {
        // Arrange
        var sanitizer = new SensitiveDataSanitizer();

        // Act
        var result = sanitizer.Sanitize("""{"password": "secret123"}""");

        // Assert
        result.ShouldContain("***");
        result.ShouldNotContain("secret123");
    }

    [Fact]
    public void Constructor_WithCustomMaskValue_ShouldUseCustomMask()
    {
        // Arrange
        const string customMask = "[REDACTED]";

        var sanitizer = new SensitiveDataSanitizer(maskValue: customMask);

        // Act
        var result = sanitizer.Sanitize("""{"password": "secret123"}""");

        // Assert
        result.ShouldContain(customMask);
        result.ShouldNotContain("secret123");
        result.ShouldNotContain("***");
    }

    [Fact]
    public void Constructor_WithCustomSensitiveFields_ShouldUseCustomFields()
    {
        // Arrange
        string[] customFields = ["customSecret", "myPrivateKey"];

        var sanitizer = new SensitiveDataSanitizer(customFields);

        // Act
        var result = sanitizer.Sanitize("""{"customSecret": "value1", "password": "value2"}""");

        // Assert
        result.ShouldContain("***");    // customSecret should be masked
        result.ShouldContain("value2"); // password should NOT be masked (not in custom fields)
        result.ShouldNotContain("value1");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Sanitize_WithNullOrWhitespaceContent_ShouldReturnOriginalContent(string content)
    {
        // Arrange
        var sanitizer = new SensitiveDataSanitizer();

        // Act
        var result = sanitizer.Sanitize(content);

        // Assert
        result.ShouldBe(content);
    }

    [Fact]
    public void Sanitize_WithValidJsonObject_ShouldMaskSensitiveFields()
    {
        // Arrange
        const string json = """
            {
                "username": "john.doe",
                "password": "secret123",
                "email": "john@example.com",
                "apiKey": "abc123xyz",
                "role": "admin"
            }
            """;

        var sanitizer = new SensitiveDataSanitizer();

        // Act
        var result = sanitizer.Sanitize(json);

        // Assert
        result.ShouldContain("john.doe");         // username should remain
        result.ShouldContain("john@example.com"); // email should remain
        result.ShouldContain("admin");            // role should remain
        result.ShouldNotContain("secret123");     // password should be masked
        result.ShouldNotContain("abc123xyz");     // apiKey should be masked
        result.ShouldContain("***");
    }

    [Fact]
    public void Sanitize_WithNestedJsonObject_ShouldMaskSensitiveFieldsRecursively()
    {
        // Arrange
        const string json = """
            {
                "user": {
                    "name": "John",
                    "credentials": {
                        "password": "secret123",
                        "token": "xyz789"
                    }
                },
                "settings": {
                    "theme": "dark",
                    "apiKey": "key123"
                }
            }
            """;

        var sanitizer = new SensitiveDataSanitizer();

        // Act
        var result = sanitizer.Sanitize(json);

        // Assert
        result.ShouldContain("John");
        result.ShouldContain("dark");
        result.ShouldNotContain("secret123");
        result.ShouldNotContain("xyz789");
        result.ShouldNotContain("key123");
        result.ShouldContain("***");
    }

    [Fact]
    public void Sanitize_WithJsonArray_ShouldMaskSensitiveFieldsInAllElements()
    {
        // Arrange
        const string json = """
            [
                {
                    "id": 1,
                    "name": "User1",
                    "password": "pass1"
                },
                {
                    "id": 2,
                    "name": "User2", 
                    "secret": "secret2"
                }
            ]
            """;

        var sanitizer = new SensitiveDataSanitizer();

        // Act
        var result = sanitizer.Sanitize(json);

        // Assert
        result.ShouldContain("User1");
        result.ShouldContain("User2");
        result.ShouldNotContain("pass1");
        result.ShouldNotContain("secret2");
        result.ShouldContain("***");
    }

    [Theory]
    [InlineData("password", true)]
    [InlineData("PASSWORD", true)]
    [InlineData("Password", true)]
    [InlineData("api_key", true)]
    [InlineData("API_KEY", true)]
    [InlineData("ApiKey", true)]
    [InlineData("username", false)]
    [InlineData("email", false)]
    [InlineData("id", false)]
    public void Sanitize_WithCaseInsensitiveFields_ShouldHandleCaseCorrectly(string fieldName, bool shouldBeMasked)
    {
        // Arrange
        var sanitizer = new SensitiveDataSanitizer();
        var json = $$"""{"{{fieldName}}": "testValue"}""";

        // Act
        var result = sanitizer.Sanitize(json);

        // Assert
        if (shouldBeMasked)
        {
            result.ShouldNotContain("testValue");
            result.ShouldContain("***");
        }
        else
        {
            result.ShouldContain("testValue");
        }
    }

    [Fact]
    public void Sanitize_WithInvalidJson_ShouldFallbackToRegexSanitization()
    {
        // Arrange
        const string invalidJson = "{\"password\": \"secret123\", \"incomplete\": \""; // Invalid JSON
        var sanitizer = new SensitiveDataSanitizer();

        // Act
        var result = sanitizer.Sanitize(invalidJson);

        // Assert
        result.ShouldNotContain("secret123");
        result.ShouldContain("***");
    }

    [Fact]
    public void Sanitize_WithKeyValuePairsInText_ShouldMaskSensitiveValues()
    {
        // Arrange
        const string input = "username: john\npassword: secret123\nemail: john@test.com\ntoken = bearer_token_123";
        var sanitizer = new SensitiveDataSanitizer();

        // Act
        var result = sanitizer.Sanitize(input);

        // Assert
        result.ShouldNotContain("secret123");
        result.ShouldContain("***");
    }

    [Fact]
    public void Sanitize_WithNonJsonContent_ShouldUseRegexSanitization()
    {
        // Arrange
        const string input = "User logged in with password=secret123 and apiKey=abc789";
        var sanitizer = new SensitiveDataSanitizer();

        // Act
        var result = sanitizer.Sanitize(input);

        // Assert
        result.ShouldNotContain("secret123");
        result.ShouldNotContain("abc789");
        result.ShouldContain("***");
    }

    [Fact]
    public void Sanitize_WithQuotedValues_ShouldMaskCorrectly()
    {
        // Arrange
        const string input = "password: \"secret123\", token='abc789', apikey=xyz999";
        var sanitizer = new SensitiveDataSanitizer();

        // Act
        var result = sanitizer.Sanitize(input);

        // Assert
        result.ShouldNotContain("secret123");
        result.ShouldNotContain("abc789");
        result.ShouldContain("***");
    }

    [Fact]
    public void Sanitize_InvalidJsonWithQuotedKeys_RedactsValues()
    {
        // Arrange
        const string input = "{\"password\": \"secret123\", \"incomplete\": \"";
        var sanitizer = new SensitiveDataSanitizer();

        // Act
        var result = sanitizer.Sanitize(input);

        // Assert
        result.ShouldNotContain("secret123");
        result.ShouldContain("***");
    }

    [Fact]
    public void Sanitize_NestedJson_RedactsNestedFields()
    {
        // Arrange
        const string input = "{\"user\": {\"credentials\": {\"password\": \"p1\"}, \"tokens\": [ {\"token\": \"t1\"} ] } }";
        var sanitizer = new SensitiveDataSanitizer();

        // Act
        var result = sanitizer.Sanitize(input);

        // Assert
        result.ShouldNotContain("p1");
        result.ShouldNotContain("t1");
        result.ShouldContain("***");
    }

    [Fact]
    public void Sanitize_KeyValueVariants_RedactsValues()
    {
        // Arrange
        const string input = "username: john\npassword=secret123\napiKey:abc123";
        var sanitizer = new SensitiveDataSanitizer();

        // Act
        var result = sanitizer.Sanitize(input);

        // Assert
        result.ShouldNotContain("secret123");
        result.ShouldNotContain("abc123");
        result.ShouldContain("***");
    }

    [Fact]
    public void Sanitize_QuotedValuesWithSpecialChars_RedactsValues()
    {
        // Arrange
        const string input = "password: \"sec,ret\\n123\"\napi_key='a\\'b\\'c'";
        var sanitizer = new SensitiveDataSanitizer();

        // Act
        var result = sanitizer.Sanitize(input);

        // Assert
        result.ShouldNotContain("sec,ret");
        result.ShouldNotContain("a'b'c");
        result.ShouldContain("***");
    }

    [Fact]
    public void Sanitize_LargePayloadAndNonAscii_RedactsValues()
    {
        // Arrange
        var longSecret = new string('x', 5000);
        var input = $"{{\"password\": \"{longSecret}\", \"note\": \"välmö\"}}";
        var sanitizer = new SensitiveDataSanitizer();

        // Act
        var result = sanitizer.Sanitize(input);

        // Assert
        result.ShouldNotContain(longSecret);
        result.ShouldContain("välmö");
        result.ShouldContain("***");
    }

    [Fact]
    public void Sanitize_WithAllDefaultSensitiveFields_ShouldMaskAllFields()
    {
        // Arrange
        const string json = """
            {
                "password": "pass1",
                "apikey": "key1", 
                "api_key": "key2",
                "token": "token1",
                "secret": "secret1",
                "authorization": "auth1",
                "auth": "auth2",
                "credential": "cred1",
                "privatekey": "privkey1",
                "private_key": "privkey2",
                "accesstoken": "access1",
                "access_token": "access2",
                "refreshtoken": "refresh1",
                "refresh_token": "refresh2",
                "sessionid": "session1",
                "session_id": "session2"
            }
            """;

        var sanitizer = new SensitiveDataSanitizer();

        // Act
        var result = sanitizer.Sanitize(json);

        // Assert
        var sensitiveValues = new[]
        {
            "pass1", "key1", "key2", "token1", "secret1", "auth1", "auth2",
            "cred1", "privkey1", "privkey2", "access1", "access2",
            "refresh1", "refresh2", "session1", "session2"
        };

        foreach (var value in sensitiveValues)
        {
            result.ShouldNotContain(value);
        }

        // Should contain multiple instances of the mask
        var maskCount = result.Split("***").Length - 1;

        maskCount.ShouldBe(16); // One for each sensitive field
    }

    [Fact]
    public void Sanitize_FieldsMerelyEndingInSensitiveToken_ShouldNotBeMasked()
    {
        // Arrange: "monkey" must not be mangled by the "…key" fields in the regex path.
        const string input = "monkey=Bonobo donkey: Eeyore apikey=secret123";
        var sanitizer = new SensitiveDataSanitizer();

        // Act
        var result = sanitizer.Sanitize(input);

        // Assert
        result.ShouldContain("Bonobo");
        result.ShouldContain("Eeyore");
        result.ShouldNotContain("secret123");
    }

    [Fact]
    public void Sanitize_BareKeyField_ShouldNotBeMasked()
    {
        // Arrange: The Odds API uses "key" for sport/bookmaker/market identifiers; masking it would
        // corrupt diagnostics, so bare "key" is deliberately not a default sensitive field.
        const string json = """{"key": "fanduel", "apiKey": "secret123"}""";
        var sanitizer = new SensitiveDataSanitizer();

        // Act
        var result = sanitizer.Sanitize(json);

        // Assert
        result.ShouldContain("fanduel");
        result.ShouldNotContain("secret123");
    }

    [Fact]
    public void Sanitize_WithEmptyJsonObject_ShouldReturnValidEmptyObject()
    {
        // Arrange
        const string json = "{}";

        var sanitizer = new SensitiveDataSanitizer();

        // Act
        var result = sanitizer.Sanitize(json);

        // Assert
        result.ShouldNotBeNull();

        JsonDocument.Parse(result); // Should not throw
    }

    [Fact]
    public void Sanitize_WithEmptyJsonArray_ShouldReturnValidEmptyArray()
    {
        // Arrange
        const string json = "[]";

        var sanitizer = new SensitiveDataSanitizer();

        // Act
        var result = sanitizer.Sanitize(json);

        // Assert
        result.ShouldNotBeNull();

        JsonDocument.Parse(result); // Should not throw
    }
}
