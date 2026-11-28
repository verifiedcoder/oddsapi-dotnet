# OddsApi: A .NET SDK for The Odds API

A resilient .NET client for [The Odds API](https://the-odds-api.com/): sports, odds, scores, events, event odds/markets, participants, and historical data. Handles API-key injection, retries with circuit-breaking, and rate limiting out of the box.

## Install

```sh
dotnet add package OddsApi.NET
```

## Configure

Add an `OddsApi` section to your configuration (e.g. `appsettings.json`). The section name must be `OddsApi`. A ready-made template is in [`appsettings.example.json`](appsettings.example.json); copy it to `appsettings.json` and fill in your key (`appsettings.json` is git-ignored so the key is never committed):

```json
{
  "OddsApi": {
    "ApiKey": "<your-the-odds-api-key>",
    "BaseAddress": "https://api.the-odds-api.com",
    "TimeoutSeconds": 30,
    "MaxRetryAttempts": 3,
    "EnableRequestLogging": false,
    "UserAgentName": "MyApp",
    "UserAgentVersion": "1.0.0"
  }
}
```

`BaseAddress` must be `https` (the API key travels as a query parameter). `TimeoutSeconds` applies to each request attempt; a timed-out attempt is retried up to `MaxRetryAttempts` times. `EnableRequestLogging` opts in to Trace-level response payload logging (payloads are sanitized first); it is off by default. The API key itself is masked in all SDK log output. `UserAgentName` and `UserAgentVersion` are sent as a `User-Agent` header of the form `MyApp/1.0.0` (no spaces or angle brackets); leave either empty to omit the header.

Register the client with dependency injection, passing in the configuration:

```csharp
services.AddOddsHttpClient(configuration);
```

Call `AddOddsHttpClient` once per service collection. A second call stacks a duplicate handler pipeline on the same client.

Or configure it in code, without a configuration section:

```csharp
services.AddOddsHttpClient(config =>
{
    config.ApiKey = Environment.GetEnvironmentVariable("ODDS_API_KEY")!;
    config.BaseAddress = new Uri("https://api.the-odds-api.com");
});
```

## Use

Inject `IOddsApiHttpClient` and call any endpoint. Every call returns a `Get<Op>Response` whose payload is on its `Data` property. Responses also expose API response headers and quota helpers such as `RequestsRemaining`, `RequestsUsed`, and `RequestsLast`.

```csharp
public sealed class MyService(IOddsApiHttpClient client)
{
    public async Task PrintUpcomingNflOddsAsync(CancellationToken ct)
    {
        var sports = await client.GetSportsAsync(new GetSportsRequest(), ct);
        foreach (var sport in sports.Data)
        {
            Console.WriteLine($"{sport.Key} - {sport.Title}");
        }

        var odds = await client.GetOddsAsync(new GetOddsRequest
        {
            Sport = "americanfootball_nfl",
            Regions = OddsApiRegions.Us,
            Markets = OddsApiMarkets.HeadToHead,
            OddsFormat = OddsFormat.American,
        }, ct);

        foreach (var game in odds.Data)
        {
            Console.WriteLine($"{game.AwayTeam} @ {game.HomeTeam}");
        }
    }
}
```

### Endpoints

`GetSports`, `GetOdds`, `GetScores`, `GetEvents`, `GetEventOdds`, `GetEventMarkets`, `GetParticipants`, `GetHistoricalOdds`, `GetHistoricalEvents`, `GetHistoricalEventOdds`.

**Note**: Historical endpoints require a paid usage plan; on other plans they fail with a 401 `OddsApiException` whose `ErrorCode` is `HISTORICAL_UNAVAILABLE_ON_FREE_USAGE_PLAN`, even with a valid API key.

To get started with calling the endpoints, take a look at the sanity tests (they run offline against recorded API responses, so they double as executable examples). This package has been designed to make it as simple as possible to reliably make API requests to the Odds API.

### Discoverable Parameters

- `OddsApiRegions`: `Us`, `Us2`, `Uk`, `Au`, `Eu` (comma-join for multiple).
- `OddsApiMarkets`: common market keys such as `HeadToHead` (`h2h`), `Spreads`, `Totals`, `Outrights`.
- `DateFormat`: `Iso` (default), `Unix`. Timestamp response properties are exposed as `DateTimeOffset?` and support both API formats. Timestamp request parameters (`CommenceTimeFrom`/`CommenceTimeTo` and the historical `Date`) are `DateTimeOffset` values and are formatted for the API automatically (ISO 8601 UTC, second precision).
- `OddsFormat`: `Decimal` (default), `American`.

`Regions` and `Markets` remain plain strings so any value the API supports can be passed.

## Errors

Failed calls throw `OddsApiException` with `StatusCode`, `ResponseText`, `Headers`. A success status with no body (204) is treated as a failure too, so `Data` is never null on the non-historical responses. When the API returns a structured error body, a typed `Error` (`ApiError`) and `ErrorCode` (e.g. `INVALID_MARKET`, `INVALID_KEY`) are also returned.

Rate-limited responses are retried per the Odds API `Retry-After` header (capped at 60 seconds, with jittered exponential backoff, also capped at 60 seconds, as the fallback). When every attempt exceeds the per-attempt timeout, the call fails with an `OddsApiException` with status 408.

A circuit breaker shared by all endpoints opens after `MaxRetryAttempts + 2` consecutive failed attempts (5xx, 408, network faults or timeouts) and stays open for 30 seconds. While it is open, calls fail immediately with an `OddsApiException` with status 503 and no request is sent.

Two failures are not wrapped: a network fault that survives the retries surfaces as `HttpRequestException`, and cancelling the `CancellationToken` you pass surfaces as `OperationCanceledException`.

## Target frameworks

`net10.0` and `net11.0`.

## Build and test

Install the .NET 11 SDK (11.0.100 or a later stable .NET 11 SDK, as configured in `global.json`) and the .NET 10 runtime to run both target frameworks.

```sh
dotnet build OddsAPI.NET.slnx -c Release
dotnet test --solution OddsAPI.NET.slnx --no-build -c Release
```

The tests use xUnit.net v3 with Microsoft Testing Platform (MTP), selected in `global.json`. Both the unit and sanity suites run offline without an API key. `dotnet test` from the repository root also builds and runs both suites for both target frameworks.

To collect Cobertura coverage reports using the MTP coverage extension:

```sh
dotnet test --solution OddsAPI.NET.slnx --no-build -c Release --coverage --coverage-output-format cobertura --results-directory ./coverage
```

MTP uses `--solution` or `--project` to select what to test and `--coverage` for coverage collection. The old VSTest `--collect:"XPlat Code Coverage"` option is no longer used. IDE test runners must support xUnit.net v3 and MTP.
