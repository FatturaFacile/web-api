#!/bin/sh
# Deploys the production .NET 11 API stack. Run on the VPS from ~/api.fatturafacile.eu by .github/workflows/deploy.yml.
# API_TAG selects the image (default: latest). The schema is migrated by the API at startup
# (Persistence__Initialization=Migrate).
set -eu
cd "$(dirname "$0")"

# The workflow reports the last stage reached when the deploy fails.
stage() {
  echo "STAGE $1"
}

stage configuration
[ -f .env ] || { echo "ERROR: .env missing in $(pwd)" >&2; exit 1; }

mkdir -p fe nginx/conf.d

# Previous .NET image tag, kept for automatic rollback (ignore legacy PHP images).
PREV_IMAGE=$(docker inspect --format '{{.Config.Image}}' erp_app 2>/dev/null || true)
PREV_TAG=""
case "$PREV_IMAGE" in
  ghcr.io/fatturafacile/web-api:*)
    PREV_TAG=${PREV_IMAGE##*:}
    ;;
esac

stage pull
echo "Pulling new API image (API_TAG=${API_TAG:-latest})..."
docker compose pull app

rollback() {
  echo "HEALTHCHECK FAILED! Initiating automatic rollback..." >&2
  docker compose logs --tail=80 app >&2 || true
  if [ -n "$PREV_TAG" ]; then
    echo "Rolling back app to ghcr.io/fatturafacile/web-api:$PREV_TAG..." >&2
    # Exported so the final `up -d` in the EXIT trap keeps the previous image instead of undoing the rollback.
    export API_TAG="$PREV_TAG"
    docker compose up -d --remove-orphans app || true
    docker compose exec -T reverse-proxy nginx -s reload || true
  fi
  exit 1
}

diagnose() {
  echo "Deploy failed with exit code $1" >&2
  docker compose ps -a >&2 || true
  docker compose logs --tail=80 app reverse-proxy >&2 || true
}

trap 'rc=$?; [ $rc -ne 0 ] && diagnose $rc; docker compose up -d postgres app reverse-proxy certbot >/dev/null 2>&1 || true; docker compose exec -T reverse-proxy nginx -s reload >/dev/null 2>&1 || true; exit $rc' EXIT

# Refuse to silently tear down apifatturafacileeu_erp_network because ffdev_web may be attached to it as an external network.
stage network
if docker network inspect apifatturafacileeu_erp_network >/dev/null 2>&1 &&
  ! docker network inspect --format '{{range .IPAM.Config}}{{.Subnet}} {{end}}' apifatturafacileeu_erp_network | grep -qF '172.28.0.0/24'; then
  echo "ERROR: apifatturafacileeu_erp_network exists without subnet 172.28.0.0/24." >&2
  echo "Perform the one-time cutover network migration (disconnect ffdev_web, recreate network, reconnect ffdev_web)." >&2
  echo "See docs/runbooks/production-deploy-dotnet.md." >&2
  exit 1
fi

stage database
docker compose up -d postgres
RETRIES=30
until docker compose exec -T postgres pg_isready -h localhost >/dev/null 2>&1 || [ "$RETRIES" -eq 0 ]; do
  echo "Awaiting PostgreSQL readiness ($RETRIES retries remaining)..."
  sleep 2
  RETRIES=$((RETRIES - 1))
done
if [ "$RETRIES" -eq 0 ]; then
  echo "ERROR: PostgreSQL service did not become healthy in time." >&2
  exit 1
fi

stage containers
docker compose up -d --remove-orphans app reverse-proxy certbot
docker compose exec -T reverse-proxy nginx -s reload || true

stage health
echo "Polling /health/live and /health/ready..."
HEALTH_OK=0
# Allow five minutes for first-time EF Core Migrate and reference/i18n seeding.
for _ in $(seq 1 150); do
  if docker compose exec -T reverse-proxy wget -q -O /dev/null --header 'Host: api.fatturafacile.eu' http://127.0.0.1/health/live \
    && docker compose exec -T reverse-proxy wget -q -O /dev/null --header 'Host: api.fatturafacile.eu' http://127.0.0.1/health/ready; then
    HEALTH_OK=1
    break
  fi
  sleep 2
done

[ "$HEALTH_OK" -eq 1 ] || rollback

docker image prune -af --filter "until=24h"
echo "Production deploy OK (${API_TAG:-latest})"
