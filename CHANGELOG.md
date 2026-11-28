# Changelog

All notable changes to this project will be documented in this file.
The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Changed
- Targets `net10.0` and `net11.0` (dropped `net8.0`, which is out of support); builds with the .NET 11 SDK and C# 15.
- Updated `Microsoft.Extensions.*` packages to 11.0.0, `Microsoft.SourceLink.GitHub` to 11.0.100 and `xunit.v3` to 4.0.3.

## [0.1.0]

Initial release.

### Added
- Typed clients for all ten Odds API v4 endpoints: `GetSports`, `GetOdds`, `GetScores`, `GetEvents`, `GetEventOdds`, `GetEventMarkets`, `GetParticipants`, `GetHistoricalOdds`, `GetHistoricalEvents`, `GetHistoricalEventOdds`.
- Automatic API-key injection, with the key masked in all SDK log output.
- Resilience pipeline: per-attempt timeouts, retries with `Retry-After` support (capped, jittered exponential backoff fallback), and a circuit breaker.
- Typed error surface via `OddsApiException` (`StatusCode`, `ErrorCode`, `Error`, capped `ResponseText`, `Headers`).
- Quota helpers on every response (`RequestsRemaining`, `RequestsUsed`, `RequestsLast`).
- Timestamps accepted as `DateTimeOffset` and formatted for the API automatically (ISO 8601 UTC, second precision); responses parse both ISO and Unix formats.
- Targets `net8.0` and `net10.0`.
