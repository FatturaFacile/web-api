# Production Deployment Runbook — .NET 11 API Cutover (`api.fatturafacile.eu`)

Runbook for replacing the legacy PHP/Laravel stack (`v1-laravel-legacy`) on `api.fatturafacile.eu` / `app.fatturafacile.eu` with the `.NET 11` API (`FatturaFacile/FatturaFacile#701`).

> **Safety rule:** Never run `migrate:fresh`, `docker compose down -v`, or delete any legacy `apifatturafacileeu_*` / `erp_*` Docker volumes. Keep the legacy PHP database volume (`apifatturafacileeu_pg_data`) and storage volume (`apifatturafacileeu_app_storage`) intact until rollback is no longer needed.

---

## 1. Target Architecture

Production files live in `~/api.fatturafacile.eu/` on the VPS (Compose project name: `apifatturafacileeu`).

| Service | Container | Image | Purpose |
| :--- | :--- | :--- | :--- |
| `reverse-proxy` | `erp_nginx` | `nginx:1.29-alpine` | TLS termination, SPA static files (`/srv/fe`), reverse proxy for `app.fatturafacile.eu`, `api.fatturafacile.eu`, and existing `dev.conf` routes (`dev.fatturafacile.eu`, `dev-api.fatturafacile.eu`, `inglorious.fatturafacile.eu`). Fixed IP `172.28.0.10` on `apifatturafacileeu_erp_network`. |
| `certbot` | `erp_certbot` | `certbot/certbot:latest` | Renews Let's Encrypt certificates stored in `certbot_conf` / `certbot_www`. |
| `app` | `erp_app` | `ghcr.io/fatturafacile/web-api:<tag>` | `.NET 11` API (`ASPNETCORE_HTTP_PORTS=8080`, non-root `$APP_UID`). Persists `/app/App_Data` (`app_data`) and `/home/app/.aspnet` (`app_keys`). Runs `Persistence__Initialization=Migrate` on startup. |
| `postgres` | `erp_postgres` | `postgres:16-alpine` | Dedicated `.NET` PostgreSQL data volume `pg_data_dotnet` with `max_locks_per_transaction=256`. |

Removed PHP-only services: `php-fpm`, `queue_worker`, `scheduler`, and `redis`. Background jobs run in-process as ASP.NET Core `IHostedService` workers inside `erp_app`.

### Important Routing & Cookie Requirement

The `.NET` API issues:
- `__Host-fatturafacile_session` (`HttpOnly`, `Secure`, `SameSite=Lax`, host-only, `Path=/`)
- `__Host-fatturafacile_csrf` (`HttpOnly`, `Secure`, `SameSite=Strict`, host-only)
- `XSRF-TOKEN` (JS-readable double-submit token echoed as `X-XSRF-TOKEN`)

Because of the `__Host-` prefix and `SameSite=Strict` CSRF cookie, the production Angular SPA **must** be served same-origin with `/api/v1` on `https://app.fatturafacile.eu` (static files in `~/api.fatturafacile.eu/fe`, proxied by `deploy/prod/nginx.conf`). The dedicated `https://api.fatturafacile.eu` hostname serves bearer-token clients, mobile apps, and external webhooks (SDI, eBill, eCommerce, PagoPA).

---

## 2. Mandatory Pre-Cutover Backups

Run these on the VPS **before** stopping any legacy containers or modifying network/Nginx config:

```bash
BACKUP_DIR=~/backups/pre-dotnet-cutover-$(date -u +%Y%m%dT%H%M%SZ)
mkdir -p "$BACKUP_DIR"

# 1. PostgreSQL custom-format dump of the legacy PHP database + integrity check
docker exec erp_postgres sh -c 'pg_dump -U "$POSTGRES_USER" -d "$POSTGRES_DB" -Fc' \
  > "$BACKUP_DIR/legacy_postgres.dump"
docker exec -i erp_postgres pg_restore --list < "$BACKUP_DIR/legacy_postgres.dump" > /dev/null

# 2. Archive legacy PHP storage volume (attachments, uploaded documents)
docker run --rm \
  -v apifatturafacileeu_app_storage:/source:ro \
  -v "$BACKUP_DIR":/backup \
  alpine:3.21 tar -czf /backup/legacy_app_storage.tar.gz -C /source .

# 3. Snapshot legacy Compose, env, and Nginx configs
cp -a ~/api.fatturafacile.eu/.env "$BACKUP_DIR/legacy.env"
cp -a ~/api.fatturafacile.eu/docker-compose.yml "$BACKUP_DIR/legacy-docker-compose.yml"
cp -a ~/api.fatturafacile.eu/nginx/conf.d "$BACKUP_DIR/legacy-nginx-conf.d"

chmod -R 600 "$BACKUP_DIR/legacy.env"
ls -lh "$BACKUP_DIR"
```

Verify that `legacy_postgres.dump` and `legacy_app_storage.tar.gz` are non-empty and copy the directory off-server (object storage / secondary host) before continuing.

---

## 3. Database Transition Strategy

The `.NET 11` API uses separate EF Core migration sets per provider:
- **PostgreSQL (production/CI):** `src/FatturaFacile.Migrations.PostgreSql/Migrations/`
- **SQLite (local dev/tests):** `src/FatturaFacile.Infrastructure/Persistence/Migrations/`

Production sets `Persistence__Initialization=Migrate` (`appsettings.Production.json` and `.env`). Never use `EnsureCreated` or destructive reset modes in production.

### Option A — Fresh Production PostgreSQL Database (Clean Start)

Recommended if production has no live customer data that must be carried over from Laravel:

1. `deploy/prod/compose.yml` mounts a **new empty volume** (`pg_data_dotnet`), leaving legacy `pg_data` untouched.
2. On first boot, `erp_app` applies all PostgreSQL EF Core migrations (`InitialCreate` through the latest migration) and runs all idempotent reference and 5-locale i18n seeders (`it-CH`, `de-CH`, `fr-CH`, `en`, `it-IT`). First startup can take up to 5 minutes (`deploy/prod/deploy.sh` polls up to 300s).
3. Set `Bootstrap__Secret` in `.env` temporarily to create the initial support/admin account, then remove/clear `Bootstrap__Secret` and restart `erp_app`.

### Option B — Migrate Data from the Legacy PHP PostgreSQL Database

Required if live tenants, users, invoices, or attachments from `v1-laravel-legacy` must be preserved. Schema mapping references `docs/migration-specs/01-database-schema.md` and `src/FatturaFacile.Infrastructure/Persistence/IdentityTables.cs`:

| Legacy PHP Table / Asset | `.NET 11` Target | Key Migration Notes |
| :--- | :--- | :--- |
| `users` (`id`, `name`, `email`, `password`, `locale`, `is_active`, `email_verified_at`, `is_platform_admin`, timestamps) | `users` (`ApplicationUser`) | Map UUID strings to `uuid`. Populate `normalized_email = UPPER(email)`, `normalized_user_name = UPPER(email)`, `user_name = email`, `email_confirmed = (email_verified_at IS NOT NULL)`, `security_stamp = gen_random_uuid()::text`, `concurrency_stamp = gen_random_uuid()::text`. **Password hashes:** Laravel bcrypt `$2y$` hashes can be copied directly into `password_hash`; `HybridPasswordHasher` verifies `$2y$`/`$2a$`/`$2b$` and automatically upgrades users to ASP.NET Identity PBKDF2 on their next successful login (`SuccessRehashNeeded`). **2FA secrets:** legacy `two_factor_secret`, `two_factor_recovery_codes`, and `two_factor_sms_phone` are encrypted with Laravel `APP_KEY` and cannot be read by ASP.NET Data Protection — either re-encrypt offline with the target key or require users to re-enroll 2FA. |
| `tenants` | `tenants` | Map UUIDs, fiscal codes, VAT/UID numbers, country, currency, IBAN/QR-IBAN, SDI code, PEC email, status, and timestamps. Legacy `APP_KEY`-encrypted columns (`sdi_pec_password`, `sdi_api_credentials`, `sdi_webhook_secret`) must be decrypted with Laravel `APP_KEY` and re-encrypted with ASP.NET Data Protection (or re-entered in tenant settings post-cutover). |
| `tenant_user` | `tenant_user` | Preserve `tenant_id`, `user_id`, `role`, `permissions`, `custom_role_id`, `approval_limit`, `suspended_at`, and audit/soft-delete columns. |
| `attachments` + `apifatturafacileeu_app_storage` | `attachments` + `/app/App_Data` (`app_data`) | Copy physical files from `legacy_app_storage.tar.gz` into the `app_data` volume matching each module's `FileSystem*Store` root path under `/app/App_Data`, preserving ownership for the non-root `$APP_UID` container user. |

**Execution rule for Option B:** Always rehearse the ETL script on a staging copy of `legacy_postgres.dump` loaded into a fresh database already migrated by the `.NET` API (`Persistence__Initialization=Migrate`), verify row counts and login with a real `$2y$` hash, and only then run against `pg_data_dotnet` during the cutover window.

---

## 4. Pre-Cutover Checklist

### 4.1 Release Branch Flow (`dev` -> `main` -> `vX.Y.Z`)

1. Ensure `Enterprise ERP CI Pipeline` is green on `dev` (format, Release build, unit + 12 integration shards, Coverlet >= 90%, `postgres-migrations` boot check on both `Migrate` and `EnsureCreated`).
2. Open a Pull Request from `dev` into `main`. Verify:
   - `main-source` check passes (only `dev` may merge into `main`).
   - Blocking `Enterprise ERP CI Pipeline` passes against `main`.
3. Merge `dev` -> `main` and tag the release:
   ```bash
   git checkout main && git pull --ff-only
   git tag -a vX.Y.Z -m "Release vX.Y.Z — .NET 11 production cutover"
   git push origin vX.Y.Z
   ```
   Tagging triggers `erp-release.yml` (Docker release image + GitHub Release) and `publish-nuget.yml`.

### 4.2 Coordinated Frontend Release (`web-frontend`)

1. Verify `web-frontend` CI is green on `dev` and `main` (especially `Frontend Quality & Merge Gates` and `E2E Layout & Full CRUD Verification`).
2. Update `web-frontend/env/production.env` before the cutover build:
   - Change `API_BASE_URL=https://api.fatturafacile.eu/api/v1` to `API_BASE_URL=/api/v1` so cookie auth (`__Host-fatturafacile_session`) and CSRF (`__Host-fatturafacile_csrf`, `SameSite=Strict`) operate same-origin on `https://app.fatturafacile.eu`.
3. Build the production SPA (`pnpm run build --configuration production`) and deploy the static bundle into `~/api.fatturafacile.eu/fe` on the VPS atomically (upload to `fe.new`, swap into `fe`, remove `fe.new`).

### 4.3 VPS Preparation (One-Time Cutover Steps)

1. **Populate `~/api.fatturafacile.eu/.env`** (`chmod 600`) using `deploy/prod/env.example`:
   - `DB_DATABASE`, `DB_USERNAME`, `DB_PASSWORD`
   - `AuditLedger__ActiveKeyVersion=1`, `AuditLedger__MasterKeys__1=base64:<openssl rand -base64 32>`, `AuditLedger__AllowDevelopmentFallbackKey=false`
   - `Passkeys__RelyingPartyId=fatturafacile.eu`, `Passkeys__Origins__0=https://app.fatturafacile.eu`
   - `Cors__AllowedOrigins__0=https://app.fatturafacile.eu`
   - `ForwardedHeaders__KnownProxies__0=172.28.0.10`
   - `Bootstrap__Secret` (Option A only; clear after initial admin setup)
   - `Application__MediatRLicenseKey`, `Application__AutoMapperLicenseKey`
   - Mail server: `Mail__Host`, `Mail__Port`, `Mail__Security`, `Mail__Username`, `Mail__Password`, `Mail__FromAddress`, `Mail__FromName`, `Mail__FrontendUrl` (see the README). Without `Mail__Host` no mail leaves the installation.
   - SMS (`ISmsSender`) has no transport yet: `LoggingSmsSender` only logs and discards the messages.
2. **Verify GitHub Environment `production` secrets:** `SERVER_HOST`, `SERVER_USER`, `SERVER_SSH_KEY`, `SERVER_PORT` (optional, default `22`), and `SERVER_SSH_KNOWN_HOSTS` (recommended to pin host key verification). Confirm required reviewers are enabled on the `production` Environment.
3. **One-time Docker network subnet migration (`172.28.0.0/24`):**
   If `apifatturafacileeu_erp_network` already exists without subnet `172.28.0.0/24`, `deploy/prod/deploy.sh` will refuse to tear it down while `ffdev_web` is attached. Run once during the maintenance window:
   ```bash
   # Check current subnet
   docker network inspect --format '{{range .IPAM.Config}}{{.Subnet}} {{end}}' apifatturafacileeu_erp_network

   # Stop legacy production stack (volumes are kept!) and detach ffdev_web temporarily
   cd ~/api.fatturafacile.eu
   docker compose stop
   docker network disconnect apifatturafacileeu_erp_network ffdev_web || true
   docker network rm apifatturafacileeu_erp_network

   # Recreate with the fixed subnet expected by compose.yml
   docker network create --subnet=172.28.0.0/24 apifatturafacileeu_erp_network
   docker network connect apifatturafacileeu_erp_network ffdev_web || true
   ```
   *(If `docker compose` later warns that `apifatturafacileeu_erp_network` was not created by Compose, add the Compose labels or let `docker compose -f compose.yml up -d --no-start` recreate it once `ffdev_web` is detached.)*
4. **Stage `deploy/prod/nginx.conf`:**
   - Verify TLS certificate paths exist in `certbot_conf` for both `app.fatturafacile.eu` and `api.fatturafacile.eu` (adjust `ssl_certificate` in `nginx.conf` if they share a single SAN cert).
   - Replace the legacy PHP site file inside `~/api.fatturafacile.eu/nginx/conf.d/` with `deploy/prod/nginx.conf`.
   - Confirm `~/api.fatturafacile.eu/nginx/conf.d/dev.conf` is untouched.

---

## 5. Cutover Execution

1. Trigger **Build, Publish and Deploy** (`.github/workflows/deploy.yml`) manually via `workflow_dispatch` on `main`.
2. Approve the deployment gate in the **`production`** GitHub Environment.
3. The workflow builds and pushes `ghcr.io/fatturafacile/web-api:sha-<short>` and `:latest`, uploads `deploy/prod/compose.yml` and `deploy/prod/deploy.sh` (without overwriting `.env` or `nginx/conf.d/`), starts PostgreSQL and the `.NET 11` stack, reloads `erp_nginx`, and polls `/health/live` and `/health/ready` for up to 300s.
4. Once production is verified stable, activate automatic CI-gated deployments on `main` by uncommenting the 4-line `workflow_run:` block in `.github/workflows/deploy.yml` (maintainer approval on the `production` GitHub Environment stays active).

---

## 6. Post-Cutover Verification Checklist

- [ ] **Health endpoints:**
  ```bash
  curl -fsS https://api.fatturafacile.eu/health/live
  curl -fsS https://api.fatturafacile.eu/health/ready
  curl -fsS https://app.fatturafacile.eu/health/ready
  ```
  Both return HTTP `200` with JSON `"status":"Healthy"`.
- [ ] **Login flow (cookie auth + CSRF):** Sign in on `https://app.fatturafacile.eu`; verify browser receives `__Host-fatturafacile_session`, `__Host-fatturafacile_csrf`, and `XSRF-TOKEN`, and a mutating `POST`/`PATCH` succeeds with `X-XSRF-TOKEN`.
- [ ] **Tenant with data:** Select a tenant (`X-Tenant-Id`), confirm dashboard, master data, and historical/migrated records load without `401`/`403`/`500`.
- [ ] **Invoice creation end-to-end:** Create a test invoice in a verification tenant, verify calculation, numbering, PDF/QR-bill (CH) or FatturaPA XML (IT) export, and SignalR notifications (`/api/v1/realtime`).
- [ ] **Dev stack unaffected:** Confirm `https://dev.fatturafacile.eu/` and `https://dev-api.fatturafacile.eu/health/live` still respond `200` via `erp_nginx`.
- [ ] **Backups running & restorable:** Trigger a tenant backup (`POST /api/v1/system/backups`), confirm archive is written inside `app_data` (`/app/App_Data/backups`), and verify the scheduled host `pg_dump` cron targets `erp_postgres` (`pg_data_dotnet`).
- [ ] **Uptime monitoring:** Switch external probes from legacy `/up` to `https://api.fatturafacile.eu/health/live` and `https://api.fatturafacile.eu/health/ready`.
- [ ] **Secret cleanup (Option A):** Clear `Bootstrap__Secret` from `.env` and restart `erp_app` after the initial support/admin account is created.
- [ ] **Logs:** Confirm `docker compose logs --tail=100 app` shows no startup errors, missing `AuditLedger` keys, or untrusted `X-Forwarded-*` proxy warnings.

---

## 7. Rollback Plan (Return to `v1-laravel-legacy`)

Because legacy volumes (`apifatturafacileeu_pg_data` and `apifatturafacileeu_app_storage`) and the pre-cutover backup directory are preserved untouched, rollback is fast and non-destructive:

```bash
BACKUP_DIR=~/backups/pre-dotnet-cutover-<TIMESTAMP>
cd ~/api.fatturafacile.eu

# 1. Stop the .NET production containers (DO NOT pass -v!)
docker compose stop app postgres reverse-proxy certbot

# 2. Restore legacy Compose, env, and Nginx configs
cp -a "$BACKUP_DIR/legacy.env" .env
cp -a "$BACKUP_DIR/legacy-docker-compose.yml" docker-compose.yml
rm -f nginx/conf.d/*.conf
cp -a "$BACKUP_DIR/legacy-nginx-conf.d/"*.conf nginx/conf.d/

# 3. Start the legacy PHP stack (uses untouched pg_data and app_storage volumes)
docker compose -f docker-compose.yml up -d postgres redis
docker compose -f docker-compose.yml up -d app queue_worker scheduler reverse-proxy certbot
docker compose -f docker-compose.yml exec -T reverse-proxy nginx -s reload

# 4. Verify legacy health endpoint returns 200
curl -fsS -o /dev/null -w '%{http_code}\n' https://api.fatturafacile.eu/up
```

If the legacy PostgreSQL volume itself ever needs restoring from backup:

```bash
docker exec -i erp_postgres sh -c 'pg_restore -U "$POSTGRES_USER" -d "$POSTGRES_DB" --clean --if-exists' \
  < "$BACKUP_DIR/legacy_postgres.dump"
```

After rolling back the API, re-point the production frontend release and uptime monitoring back to the `v1-laravel-legacy` SPA build and `/up`.
