#!/usr/bin/env bash
# Starts the built API against a PostgreSQL database of the CI job and waits until it answers.
# Usage: boot-api.sh <database> <EnsureCreated|Migrate>
set -uo pipefail

export ASPNETCORE_ENVIRONMENT=Staging
export ASPNETCORE_URLS=http://127.0.0.1:5077
export Persistence__Provider=PostgreSql
export Persistence__ConnectionString="Host=localhost;Database=$1;Username=postgres;Password=ci"
export Persistence__Initialization="$2"

log="${RUNNER_TEMP:-/tmp}/boot-$1.log"
cd src/FatturaFacile.Api || exit 1
dotnet bin/Debug/net11.0/FatturaFacile.Api.dll > "$log" 2>&1 &
pid=$!

start=$SECONDS
while kill -0 "$pid" 2>/dev/null && (( SECONDS - start < 300 )); do
  if curl --silent --fail --output /dev/null --max-time 3 http://127.0.0.1:5077/health/live; then
    echo "::notice title=API started ($2)::Ready in $(( SECONDS - start )) s"
    kill "$pid"
    wait "$pid" 2>/dev/null
    exit 0
  fi
  sleep 2
done

cat "$log"
# One annotation with the first errors, readable without signing in: the database is empty and thrown away with the job
message=$(grep -E -A12 "\[[0-9:]+ (ERR|FTL)\]|Unhandled exception" "$log" | head -c 3500)
message=${message:-$(tail -n 30 "$log")}
message=${message//'%'/'%25'}
echo "::error title=API did not start ($2)::${message//$'\n'/'%0A'}"
kill "$pid" 2>/dev/null
exit 1
