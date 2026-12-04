# Mod 105 — Tenant sandbox and demo provisioning (Issue #351)

Module `modules/112_SandboxProvisioning`, namespace `Modules\SandboxProvisioning`. Every endpoint answers with the `{success, message, data, meta}` envelope; errors are RFC 7807
problem details (`application/problem+json`). All localized texts live in the table `demo_ui_contents` (seeder `database/seeders/SandboxProvisioning/DemoUiContentCatalog.php`,
keys `group.name`) and in `demo_seed_blueprints`; the frontend keeps none of them. `locale` is `it|en|de|fr` (query string `locale`, default `it`).

## Public endpoints (no authentication, throttled)

### `GET /api/v1/demo/catalog?locale=it`
```json
{ "data": {
  "locale": "it",
  "ttl_hours": 24,
  "blueprints": [
    { "code": "ch-ticino-precision", "environment_type": "public_evaluator_demo_ch", "badge_code": "DEMO_CH", "country_code": "CH",
      "default_locale": "it-CH", "title": "Svizzera — Ticino Precision SA (CH)", "description": "...",
      "company": {"name": "Ticino Precision SA", "city": "Lugano"},
      "personas": [ {"code": "CEO", "role": "owner", "icon": "crown", "label": "CEO", "description": "..."} ] }
  ],
  "texts": { "launcher.title": "Prova la Demo Live (CH / IT)", "progress.cloning_snapshot": "...", "...": "..." }
} }
```
Blueprint codes: `ch-ticino-precision`, `it-meccanica-lombarda`, `holding-ch-it`. `texts` holds every key of the catalog for the locale (launcher.*, progress.*, banner.*, reset.*, sinkhole.*, admin.*).

### `POST /api/v1/demo/environments`   body `{ "blueprint_code": "ch-ticino-precision", "locale": "it" }`  → `202`
`data` is a **status payload** (below) plus `access_token` (plain, shown once; send it back as header `X-Demo-Access-Token`).

### `GET /api/v1/demo/environments/{id}?locale=it`   header `X-Demo-Access-Token`
Returns the **status payload**. Poll every ~1 s until `status` is `ready` (or `failed`).

### `POST /api/v1/demo/environments/{id}/session`   header `X-Demo-Access-Token`   body `{ "persona": "CEO" }` (optional, default `CEO`)
Opens the session of the persona (same login mechanism as the password login: Sanctum cookie session, `token_mode` supported) and answers like `POST /auth/login`:
`data = { auth_mode, user, active_tenant, available_tenants, ... }` plus `data.sandbox` (status payload). Only when the environment is `ready`.

## Authenticated endpoints (cookie session + `X-Tenant-Id` + `X-User-Id` like every other call)

### `GET /api/v1/sandbox/current?locale=it`
Not a sandbox tenant: `data = { "is_sandbox": false }`. Sandbox tenant: the **status payload** with `is_sandbox: true`. The SPA calls it after login and on tenant switch.

### `POST /api/v1/sandbox/current/persona`   body `{ "persona": "CFO" }`
Switches the session to the persona user of the same sandbox without logging out (new session, same tenant). Answers like the login payload (`user`, `active_tenant`, ...) plus
`data.sandbox`. Refused (403) in a tenant that is not a sandbox. After it the SPA reloads permissions, navigation and the current user from the answer.

### `POST /api/v1/sandbox/current/reset`
Restores the sandbox to its clean seed state; the session stays valid. Answers the status payload.

### `GET /api/v1/sandbox/current/sinkhole-logs?channel=email&per_page=25&page=1`
Page of intercepted outbound traffic: `data = [ {id, channel, destination, subject, payload, occurred_at} ]`, `meta = {current_page, last_page, per_page, total}`.

## Tenant administration endpoints (module `sandbox_admin`: owner and admin of the production tenant)

| Method and path | Purpose |
| --- | --- |
| `GET /api/v1/sandbox/environments?locale=it` | sandboxes cloned from the active tenant (list of status payloads) |
| `POST /api/v1/sandbox/environments/clone` body `{ "mask_pii_on_clone": true, "ttl_hours": 72 }` | creates a masked clone (202, status payload; poll it) |
| `GET /api/v1/sandbox/environments/{id}` | status payload |
| `POST /api/v1/sandbox/environments/{id}/reset` | reset to the clean clone |
| `DELETE /api/v1/sandbox/environments/{id}` | purge now |
| `GET /api/v1/sandbox/environments/{id}/sinkhole-logs` | same shape as the current-sandbox logs |

The requesting admin is added to the sandbox as owner, so the SPA opens it by switching `X-Tenant-Id` to `sandbox_tenant_id`.

## Status payload
```json
{
  "id": "uuid", "is_sandbox": true, "status": "provisioning|ready|expired_purged|failed",
  "progress_percent": 40, "progress_step": "cloning_snapshot", "progress_label": "Copia dei dati di 12 mesi", "failure_reason": null,
  "environment_type": "public_evaluator_demo_ch", "badge_code": "DEMO_CH", "badge_label": "DEMO CH", "banner_message": "Stai usando dati fittizi...",
  "seed_profile_code": "ch-ticino-precision", "mask_pii_on_clone": false,
  "created_at": "ISO", "expires_at": "ISO|null", "seconds_remaining": 86000, "can_reset": true, "provisioning_duration_ms": 6200,
  "sandbox_tenant_id": "uuid", "linked_tenants": [ {"tenant_id": "uuid", "name": "Ticino Precision SA", "country": "CH"} ],
  "sinkhole": { "active": true, "intercepted_count": 3, "last_intercepted_at": "ISO|null" },
  "active_persona": "CEO|null",
  "personas": [ {"code": "CEO", "role": "owner", "icon": "crown", "label": "CEO", "description": "..."} ],
  "texts": { "banner.title": "...", "reset.title": "...", "sinkhole.title": "..." },
  "locale": "it"
}
```

## Domain seeders (template build)

A demo is built once per blueprint into a hidden template tenant (artisan `sandbox:build-snapshots`, or lazily on first launch) by running the `DemoDomainSeeder`s of
`Seeding/Domains/DomainSeederCatalog.php` in order; every launch clones the template (id remapping, bulk inserts), which keeps provisioning under 15 seconds.
