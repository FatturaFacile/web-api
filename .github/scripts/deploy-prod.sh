#!/usr/bin/env bash
# Uploads the production stack files to the VPS and runs deploy/prod/deploy.sh there.
# Never overwrites ~/api.fatturafacile.eu/.env or ~/api.fatturafacile.eu/nginx/conf.d/.
# Needs TARGET, ACTOR, GHCR_TOKEN and API_TAG, and SSH already configured (optional PORT, default 22).
set -uo pipefail

port="${PORT:-22}"
log=$(mktemp)

# The steps are chained with && because `set -e` does not apply inside a function whose result is tested.
deploy() {
  echo "STAGE upload" &&
    ssh -p "$port" "$TARGET" 'mkdir -p ~/api.fatturafacile.eu' &&
    scp -P "$port" deploy/prod/compose.yml deploy/prod/deploy.sh "$TARGET":api.fatturafacile.eu/ &&
    echo "STAGE registry-login" &&
    echo "$GHCR_TOKEN" | ssh -p "$port" "$TARGET" "docker login ghcr.io -u '$ACTOR' --password-stdin" &&
    echo "STAGE script" &&
    ssh -p "$port" "$TARGET" "API_TAG='$API_TAG' sh ~/api.fatturafacile.eu/deploy.sh"
}

deploy 2>&1 | tee "$log" && exit 0

# Annotations are public: only the stage and fixed cause names are published, never raw server output.
stage=$(grep -E '^STAGE [a-z-]+$' "$log" | tail -n 1 | cut -d' ' -f2)
causes=""
cause() {
  if grep -qiE "$1" "$log"; then causes="$causes $2"; fi
}
cause 'without subnet 172\.28\.0\.0/24' network-subnet-migration-required
cause 'user specified IP address' static-ip-without-subnet
cause 'network .* (declared as external, but could not be found|not found)' network-missing
cause 'pool overlaps' subnet-in-use
cause 'required variable .* is missing' env-variable-missing
cause '\.env missing' env-file-missing
cause 'permission denied \(publickey' ssh-key-rejected
cause 'permission denied' permission-denied
cause 'unauthorized|denied: ' registry-access-denied
cause 'manifest unknown' image-missing
cause 'no space left' disk-full
cause 'port is already allocated' port-in-use
cause 'container name .* already in use' container-name-conflict
cause 'PostgreSQL service did not become healthy' database-unhealthy
cause 'HEALTHCHECK FAILED' api-not-healthy
echo "::error title=Production deploy failed::stage=${stage:-unknown} causes=${causes:- unrecognised}"
exit 1
