#!/usr/bin/env bash
# Refreshes the recorded API fixtures in TestData/ from the live Odds API.
# Usage: ODDS_API_KEY=<your-key> ./capture-fixtures.sh
# Costs a handful of quota credits (~8 on a free plan; historical snapshots on a paid plan cost 10 each).
set -u

OUT="$(cd "$(dirname "$0")" && pwd)/TestData"
BASE="https://api.the-odds-api.com"
KEY="${ODDS_API_KEY:-}"

if [ -z "$KEY" ]; then echo "FATAL: set the ODDS_API_KEY environment variable"; exit 1; fi
mkdir -p "$OUT"

# capture <name> <path-and-query-without-key>
capture() {
  local name="$1" pathq="$2" sep hdrs status
  case "$pathq" in *\?*) sep="&";; *) sep="?";; esac
  hdrs=$(mktemp)
  status=$(curl -sS -o "$OUT/$name.json" -D "$hdrs" -w "%{http_code}" "$BASE${pathq}${sep}apiKey=${KEY}")
  # meta: status + quota headers only (never persist anything else from the exchange)
  {
    echo "{"
    echo "  \"status\": $status,"
    echo "  \"headers\": {"
    local first=1
    while IFS=': ' read -r k v; do
      k=$(echo "$k" | tr -d '\r' | tr '[:upper:]' '[:lower:]')
      v=$(echo "$v" | tr -d '\r')
      case "$k" in
        x-requests-remaining|x-requests-used|x-requests-last)
          [ $first -eq 0 ] && echo ","
          printf '    "%s": "%s"' "$k" "$v"
          first=0
          ;;
      esac
    done < "$hdrs"
    echo ""
    echo "  }"
    echo "}"
  } > "$OUT/$name.meta.json"
  rm -f "$hdrs"
  echo "captured $name: HTTP $status ($(wc -c < "$OUT/$name.json") bytes)"
}

# 1. Sports catalogue (free)
capture "sports" "/v4/sports?all=true"

# 2. Find an in-season sport with upcoming events (events endpoint is free).
#    IMPORTANT: if this picks a different sport than before, update Constants.Sport to match.
SPORT=""
for candidate in baseball_mlb americanfootball_nfl basketball_nba mma_mixed_martial_arts soccer_epl; do
  body=$(curl -sS "$BASE/v4/sports/$candidate/events?apiKey=$KEY")
  if echo "$body" | grep -q '"id"'; then SPORT="$candidate"; break; fi
done
if [ -z "$SPORT" ]; then echo "FATAL: no in-season sport found"; exit 1; fi
echo "in-season sport: $SPORT (Constants.Sport must match)"

# 3. Events for the chosen sport (free)
capture "events" "/v4/sports/$SPORT/events"

# 4. First event id from the captured events payload (matches Data[0].Id used by the chained tests)
EVENT_ID=$(grep -o '"id": *"[a-f0-9]*"' "$OUT/events.json" | head -1 | grep -o '[a-f0-9]\{32\}')
if [ -z "$EVENT_ID" ]; then echo "FATAL: no event id extracted"; exit 1; fi
echo "event id: $EVENT_ID"

# 5. Remaining endpoints, mirroring the test request parameters
capture "odds" "/v4/sports/upcoming/odds?regions=us&markets=h2h&oddsFormat=american"
capture "scores" "/v4/sports/$SPORT/scores?daysFrom=3"
capture "event-odds" "/v4/sports/$SPORT/events/$EVENT_ID/odds?regions=us&markets=h2h&oddsFormat=american"
capture "event-markets" "/v4/sports/$SPORT/events/$EVENT_ID/markets?regions=us"
capture "participants" "/v4/sports/$SPORT/participants"

# 6. Historical. On a paid plan these are real snapshots; on a free plan they 401, in which case the
#    401 body is preserved for the plan-restriction test and snapshots are synthesized from the live
#    payloads captured above (envelope shape per the v4 docs).
capture "historical-odds" "/v4/historical/sports/$SPORT/odds?regions=us&markets=h2h&oddsFormat=american&date=2023-11-29T22:42:00Z"
if grep -q 'HISTORICAL_UNAVAILABLE' "$OUT/historical-odds.json"; then
  echo "free plan: preserving 401 fixture and synthesizing historical snapshots"
  cp "$OUT/historical-odds.json" "$OUT/historical-unavailable.json"
  cp "$OUT/historical-odds.meta.json" "$OUT/historical-unavailable.meta.json"
  TS='"timestamp":"2023-11-29T22:40:39Z","previous_timestamp":"2023-11-29T22:35:39Z","next_timestamp":"2023-11-29T22:45:40Z"'
  printf '{%s,"data":%s}' "$TS" "$(cat "$OUT/odds.json")"       > "$OUT/historical-odds.json"
  printf '{%s,"data":%s}' "$TS" "$(cat "$OUT/events.json")"     > "$OUT/historical-events.json"
  printf '{%s,"data":%s}' "$TS" "$(cat "$OUT/event-odds.json")" > "$OUT/historical-event-odds.json"
  META='{"status": 200,"headers": {"x-requests-remaining": "441","x-requests-last": "10","x-requests-used": "59"}}'
  echo "$META" > "$OUT/historical-odds.meta.json"
  echo "$META" > "$OUT/historical-events.meta.json"
  echo "$META" > "$OUT/historical-event-odds.meta.json"
else
  capture "historical-events" "/v4/historical/sports/$SPORT/events?date=2023-11-29T22:42:00Z"
  HIST_EVENT_ID=$(grep -o '"id": *"[a-f0-9]*"' "$OUT/historical-events.json" | head -1 | grep -o '[a-f0-9]\{32\}')
  [ -z "$HIST_EVENT_ID" ] && HIST_EVENT_ID="$EVENT_ID"
  capture "historical-event-odds" "/v4/historical/sports/$SPORT/events/$HIST_EVENT_ID/odds?regions=us&markets=h2h&oddsFormat=american&date=2023-11-29T22:42:00Z"
  echo "NOTE: paid plan detected - historical-unavailable.json was not refreshed; capture it with a free key if needed."
fi

# Safety: ensure the key never leaked into any fixture
if grep -rl "$KEY" "$OUT"; then echo "FATAL: API key found in fixtures above!"; exit 1; fi
echo "OK: no key echo in fixtures"
