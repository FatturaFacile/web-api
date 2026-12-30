#!/usr/bin/env bash
# Uploads the dev stack to the server and runs deploy/dev/deploy.sh there.
# Needs TARGET, ACTOR, GHCR_TOKEN and API_TAG, and SSH already set up.
set -uo pipefail

log=$(mktemp)

# The steps are chained with && because `set -e` does not apply inside a function whose result is tested
deploy() {
  echo "STAGE upload" &&
    ssh "$TARGET" 'mkdir -p ~/fatturafacile-dev' &&
    scp deploy/dev/compose.yml deploy/dev/nginx.conf deploy/dev/deploy.sh "$TARGET":fatturafacile-dev/ &&
    echo "STAGE registry-login" &&
    echo "$GHCR_TOKEN" | ssh "$TARGET" "docker login ghcr.io -u '$ACTOR' --password-stdin" &&
    echo "STAGE script" &&
    ssh "$TARGET" "API_TAG='$API_TAG' sh ~/fatturafacile-dev/deploy.sh"
}

deploy 2>&1 | tee "$log" && exit 0

# Annotations are public: only the stage and fixed cause names are published, never the output of the server
stage=$(grep -E '^STAGE [a-z-]+$' "$log" | tail -n 1 | cut -d' ' -f2)
causes=""
cause() {
  if grep -qiE "$1" "$log"; then causes="$causes $2"; fi
}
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
cause 'is unhealthy' database-unhealthy
cause 'HEALTHCHECK FAILED' api-not-healthy
echo "::error title=Deploy failed::stage=${stage:-unknown} causes=${causes:- unrecognised}"
exit 1
