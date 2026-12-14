#!/bin/sh
# Deploys the production .NET 11 API stack. Run on the VPS from ~/api.fatturafacile.eu by .github/workflows/deploy.yml.
# API_TAG selects the image (default: latest).
set -eu
cd "$(dirname "$0")"

[ -f .env ] || { echo "ERROR: .env missing in $(pwd)" >&2; exit 1; }

mkdir -p fe nginx/conf.d nginx/certs

PREV_IMAGE=$(docker compose images app --format '{{.Repository}}:{{.Tag}}' 2>/dev/null | head -n 1 || true)

echo "Pulling new API image (API_TAG=${API_TAG:-latest})..."
docker compose pull app

rollback() {
  echo "HEALTHCHECK FAILED! Initiating automatic rollback..." >&2
  docker compose logs --tail=80 app >&2 || true
  if [ -n "$PREV_IMAGE" ]; then
    echo "Rolling back app to $PREV_IMAGE..." >&2
    API_TAG="${PREV_IMAGE##*:}" docker compose up -d --remove-orphans app || true
    docker compose exec -T reverse-proxy nginx -s reload || true
  fi
  exit 1
}

trap 'rc=$?; [ $rc -ne 0 ] && echo "Deploy failed with exit code $rc" >&2; docker compose up -d postgres app reverse-proxy >/dev/null 2>&1 || true; exit $rc' EXIT

docker compose up -d postgres
docker compose up -d --remove-orphans app reverse-proxy
docker compose exec -T reverse-proxy nginx -s reload

echo "Polling /health/live and /health/ready..."
HEALTH_OK=0
for _ in $(seq 1 30); do
  LIVE=$(docker compose exec -T reverse-proxy curl -sk -o /dev/null -w '%{http_code}' \
    --resolve api.fatturafacile.eu:443:127.0.0.1 https://api.fatturafacile.eu/health/live || true)
  READY=$(docker compose exec -T reverse-proxy curl -sk -o /dev/null -w '%{http_code}' \
    --resolve api.fatturafacile.eu:443:127.0.0.1 https://api.fatturafacile.eu/health/ready || true)
  if [ "$LIVE" = "200" ] && [ "$READY" = "200" ]; then
    HEALTH_OK=1
    break
  fi
  sleep 2
done

[ "$HEALTH_OK" -eq 1 ] || rollback

docker image prune -af --filter "until=24h"
echo "Production deploy OK (${API_TAG:-latest})"
