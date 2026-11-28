using System.Net;
using System.Text;
using System.Text.Json;

namespace OddsApi.SDK.Tests.Sanity.Setup;

/// <summary>
///     Replays recorded Odds API responses from the <c>TestData</c> folder instead of hitting the live API. Requests are
///     matched by route shape (sport keys and event ids are wildcards), so the full production pipeline runs unchanged
///     against deterministic fixtures. Each fixture pairs a body with recorded status and quota headers. Re-capture
///     fixtures with the script referenced in <c>ReadMe.md</c>.
/// </summary>
internal sealed class RecordedResponseHandler : HttpMessageHandler
{
    private static readonly string TestDataPath = Path.Combine(AppContext.BaseDirectory, "TestData");

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var fixtureName = ResolveFixtureName(request.RequestUri
                                             ?? throw new InvalidOperationException("The request has no URI to match a fixture against."));

        var body = await File.ReadAllTextAsync(Path.Combine(TestDataPath, $"{fixtureName}.json"), cancellationToken);
        var metaText = await File.ReadAllTextAsync(Path.Combine(TestDataPath, $"{fixtureName}.meta.json"), cancellationToken);

        using var meta = JsonDocument.Parse(metaText);

        var response = new HttpResponseMessage((HttpStatusCode)meta.RootElement.GetProperty("status").GetInt32())
        {
            Content = new StringContent(body, Encoding.UTF8, "application/json"),
            RequestMessage = request
        };

        foreach (var header in meta.RootElement.GetProperty("headers").EnumerateObject())
        {
            response.Headers.TryAddWithoutValidation(header.Name, header.Value.GetString());
        }

        return response;
    }

    private static string ResolveFixtureName(Uri uri)
    {
        var segments = uri.AbsolutePath.Trim('/').Split('/');

        return segments switch
        {
            // v4/sports
            ["v4", "sports"] => "sports",

            // v4/sports/{sport}/{leaf}
            ["v4", "sports", _, "odds"]         => "odds",
            ["v4", "sports", _, "scores"]       => "scores",
            ["v4", "sports", _, "events"]       => "events",
            ["v4", "sports", _, "participants"] => "participants",

            // v4/sports/{sport}/events/{eventId}/{leaf}
            ["v4", "sports", _, "events", _, "odds"]    => "event-odds",
            ["v4", "sports", _, "events", _, "markets"] => "event-markets",

            // v4/historical/... the sentinel sport replays the live free-plan 401 for the skip-path test.
            ["v4", "historical", "sports", Constants.FreePlanSport, ..] => "historical-unavailable",
            ["v4", "historical", "sports", _, "odds"]                   => "historical-odds",
            ["v4", "historical", "sports", _, "events"]                 => "historical-events",
            ["v4", "historical", "sports", _, "events", _, "odds"]      => "historical-event-odds",

            _ => throw new InvalidOperationException($"No recorded fixture matches request path '{uri.AbsolutePath}'.")
        };
    }
}
