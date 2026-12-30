#!/usr/bin/env bash
# Runs deploy/dev/deploy.sh on the CI runner as it runs on the server: same files, an external network in place of the
# production one, the network left by the former stack and a throwaway .env. Needs API_TAG and a registry login.
set -uo pipefail

docker network create apifatturafacileeu_erp_network >/dev/null

# What the former stack left behind: its project network, without a fixed subnet
former=$(mktemp -d)
printf 'name: ffdev\nservices:\n  web:\n    image: nginx:1.29-alpine\n    networks: [ ffdev ]\nnetworks:\n  ffdev:\n' \
  > "$former/compose.yml"
docker compose -f "$former/compose.yml" up -d || exit 1

cd deploy/dev || exit 1
# A server that only kept the database settings: every other value comes from the defaults of compose.yml
printf 'DB_DATABASE=ffdev\nDB_USERNAME=ffdev\nDB_PASSWORD=ci-rehearsal\n' > .env

log=$(mktemp)
if sh deploy.sh > "$log" 2>&1; then
  cat "$log"
  exit 0
fi

cat "$log"
# Everything here is throwaway, so the errors can be published, readable without signing in
message=$(grep -E -A8 "\[[0-9:]+ (ERR|FTL)\]|Unhandled exception|rror response|STAGE" "$log" | head -c 3500)
message=${message:-$(tail -n 30 "$log")}
message=${message//'%'/'%25'}
echo "::error title=Deploy rehearsal failed::${message//$'\n'/'%0A'}"
exit 1
