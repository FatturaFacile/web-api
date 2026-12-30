#!/bin/sh
# Deploys the dev stack. Run on the VPS from ~/fatturafacile-dev by .github/workflows/deploy-dev.yml.
# API_TAG selects the image (default: dev). The schema is created or migrated by the API at startup
# (Persistence__Initialization in .env).
set -eu
cd "$(dirname "$0")"

# The workflow reports the last stage reached when the deploy fails
stage() {
  echo "STAGE $1"
}

stage configuration
[ -f .env ] || { echo "ERROR: .env missing in $(pwd)" >&2; exit 1; }

mkdir -p fe inglorious

# Previous image tag, kept for the automatic rollback
PREV_IMAGE=$(docker inspect --format '{{.Config.Image}}' ffdev_app 2>/dev/null || true)
PREV_TAG=${PREV_IMAGE##*:}

stage pull
echo "Pulling new images (API_TAG=${API_TAG:-dev})..."
docker compose pull app

rollback() {
  echo "HEALTHCHECK FAILED! Initiating automatic rollback..." >&2
  docker compose logs --tail=80 app >&2 || true
  if [ -n "$PREV_TAG" ]; then
    echo "Rolling back app to $PREV_TAG..." >&2
    # Exported, so that the final `up -d` of the EXIT trap keeps the previous image instead of undoing the rollback
    export API_TAG="$PREV_TAG"
    docker compose up -d --remove-orphans app || true
    docker compose exec -T web nginx -s reload || true
  fi
  exit 1
}

# Whatever happens, leave the services running (up -d is idempotent) and keep the exit status
diagnose() {
  echo "Deploy failed with exit code $1" >&2
  docker compose ps -a >&2 || true
  docker compose logs --tail=80 app web >&2 || true
}

trap 'rc=$?; [ $rc -ne 0 ] && diagnose $rc; docker compose up -d app web >/dev/null 2>&1 || true; docker compose exec -T web nginx -s reload >/dev/null 2>&1 || true; exit $rc' EXIT

# A network created by the former stack has no fixed subnet, so Docker refuses the fixed address of the proxy. The
# stack is recreated once: containers and networks only, volumes are kept.
stage network
if docker network inspect ffdev_ffdev >/dev/null 2>&1 &&
  ! docker network inspect --format '{{range .IPAM.Config}}{{.Subnet}} {{end}}' ffdev_ffdev | grep -qF '172.29.250.0/24'; then
  echo "Recreating the stack: its network has no fixed subnet"
  docker compose down --remove-orphans
fi

stage database
docker compose up -d postgres
stage containers
docker compose up -d --remove-orphans app web

# Reload nginx to resolve the updated container address. A failure here must still reach the health check below
docker compose exec -T web nginx -s reload || true

stage health
echo "Running health check on /health/live..."
HEALTH_OK=0
# The first start of a release creates or migrates the schema and seeds it: allow five minutes
for _ in $(seq 1 150); do
  if docker compose exec -T web wget -q -O /dev/null --header 'Host: dev-api.fatturafacile.eu' http://127.0.0.1/health/live; then
    HEALTH_OK=1
    break
  fi
  sleep 2
done

[ "$HEALTH_OK" -eq 1 ] || rollback

echo "dev deploy OK (${API_TAG:-dev})"
