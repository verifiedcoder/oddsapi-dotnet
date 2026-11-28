# Sanity tests

These tests exercise the full SDK pipeline against recorded live API responses. They run entirely offline, need no API key, cost no quota, and are safe to include in the default solution test run and CI.

## How it works

- `TestData/` holds one fixture per endpoint: `{name}.json` (a real response body captured from the live v4 API) plus `{name}.meta.json` (the recorded HTTP status and `x-requests-*` quota headers).
- `Setup/RecordedResponseHandler.cs` replaces only the named client's *primary* (socket) handler and replays fixtures matched by route shape; sport keys and event ids are wildcards. Everything else runs exactly as in production.
- `historical-*.json` snapshots were synthesized (documented v4 envelope wrapping captured live payloads) because the capture key was on a free plan; `historical-unavailable.json` is the *real* free-plan 401 body, replayed for the sentinel sport `Constants.FreePlanSport` to keep the plan-restriction error path covered.

## Refreshing fixtures

Run the capture script with a live key (costs a handful of quota credits):

```sh
ODDS_API_KEY=<your-key> ./capture-fixtures.sh
```

The script picks an in-season sport with upcoming events; if it selects a different sport than the current fixtures, update `Constants.Sport` to match. On a paid plan it captures real historical snapshots; on a free plan it preserves the 401 fixture and re-synthesizes the snapshots.
