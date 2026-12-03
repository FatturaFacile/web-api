# Performance, caching, queues and scalability (Mod 264 / Issue #264)

Module `modules/110_PlatformScalability` (namespace `Modules\PlatformScalability`), config `config/scalability.php`.

## Performance budgets

Defined in `config/scalability.php` → `budgets.classes`. The class of a request is the `perf_class` default of its route (`read`, `write`, `cached`, `report`);
without one the HTTP method decides.

| Class    | p95 target | Hard limit (flagged) | Max SQL statements |
|----------|-----------:|---------------------:|-------------------:|
| `read`   |     300 ms |               800 ms |                 30 |
| `write`  |     600 ms |              1500 ms |                 60 |
| `cached` |      80 ms |               250 ms |                  6 |
| `report` |    2500 ms |              6000 ms |                120 |

`MonitorPerformanceBudget` (prepended to the `api` group) sends `Server-Timing`, `X-Perf-Queries` and `X-Perf-Budget: ok|exceeded` on every response and logs a
`performance budget exceeded` warning (route, tenant, duration, queries) for a request over the hard limit or the query ceiling. Set `PERF_BUDGET_ENABLED=false`
to switch it off and `PERF_BUDGET_LOG_CHANNEL` to send the warnings to a dedicated channel.

## Repeatable load and benchmark

1. Load enterprise sized data into a tenant (never in production): `php artisan scalability:seed-volume --tenant=<id> --contacts=20000 --products=10000`
   (`--purge` removes the rows again).
2. In-process benchmark of the endpoints of `benchmark.endpoints`, p95 and query counts against the budgets, exit code 1 when over budget:
   `php artisan scalability:benchmark --tenant=<id> --user=<id> --iterations=30`.
3. External load with k6 against a running instance: `k6 run -e API_BASE_URL=https://localhost:8000 -e TOKEN=<sanctum token> -e TENANT=<id> tests/Load/tenant-scalability.k6.js`
   (thresholds mirror the p95 budgets and fail the run when exceeded).

## Cache

`TenantCache` keys every entry by tenant, group and a version token (no cache tags: every store works, Redis in production). `invalidate()` writes a new token,
so a group is stale in one write. A rebuild goes through an atomic lock (stampede protection). Groups and TTLs: `cache.groups`. Writes on the models of
`cache.invalidate_on` invalidate the groups they feed after the transaction commits (`CacheInvalidationObserver`); rows without tenant invalidate every tenant.

## Queues

Queues: `default`, `reports`, `imports`, `notifications-dispatch`, `fiscal-transmissions` (`deploy/supervisor/erp-workers.conf`, one pool per queue).
`RunTrackedTaskJob` gives exponential backoff (`backoff_seconds`), a bounded number of failures, no overlap, tenant context in the worker and a terminal state in
`background_tasks`. Other modules add a task type with `TaskRegistry::register()` and a `TaskHandler`.

API (all under `/api/v1/platform`, every member of the tenant): `GET tasks`, `GET tasks/{id}`, `POST tasks/{id}/cancel`, `GET tasks/{id}/download`,
`GET tasks/{id}/errors`, `POST exports`, `POST imports`, `GET data-sources`, `GET data/{resource}`, `GET data/{resource}/stream`, `GET limits`,
`GET dashboard-kpis`. Probes (no auth): `GET /api/health`, `GET /api/readiness`.

## Limits per tenant plan

`scale_plans` (seeded by `ScalePlansSeeder`, global rows per plan code; a row of a tenant overrides its plan): API requests per minute (per tenant and per user),
concurrent heavy jobs, batch rows, payload KB, export rows. Refusals are RFC 7807 problems with localized text (`lang/*/scalability.php`).

## Stateless

`php artisan scalability:stateless-audit [--strict]` lists session, cache, queue and file storage drivers and fails in production when one is bound to the
container (`file`, `array`, `sync`, local disk). Generated artifacts and uploads use `SCALABILITY_TASK_DISK`.
