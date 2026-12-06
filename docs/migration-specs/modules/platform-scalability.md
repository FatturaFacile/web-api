# Modulo: PLATFORM SCALABILITY

Totale endpoint: **14**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/health` | `platform.health` | `Modules\PlatformScalability\Http\Controllers\HealthController@health` | `api, Illuminate\Routing\Middleware\ThrottleRequests:health` |
| `GET|HEAD` | `/api/readiness` | `platform.readiness` | `Modules\PlatformScalability\Http\Controllers\HealthController@readiness` | `api, Illuminate\Routing\Middleware\ThrottleRequests:health` |
| `GET|HEAD` | `/api/v1/platform/dashboard-kpis` | `platform.kpis` | `Modules\PlatformScalability\Http\Controllers\LimitsController@kpis` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:platform_scale` |
| `GET|HEAD` | `/api/v1/platform/data-sources` | `platform.data.sources` | `Modules\PlatformScalability\Http\Controllers\DataController@sources` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:platform_scale` |
| `GET|HEAD` | `/api/v1/platform/data/{resource}` | `platform.data.index` | `Modules\PlatformScalability\Http\Controllers\DataController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:platform_scale` |
| `GET|HEAD` | `/api/v1/platform/data/{resource}/stream` | `platform.data.stream` | `Modules\PlatformScalability\Http\Controllers\DataController@stream` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:platform_scale` |
| `POST` | `/api/v1/platform/exports` | `platform.exports.start` | `Modules\PlatformScalability\Http\Controllers\TaskController@export` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:platform_scale` |
| `POST` | `/api/v1/platform/imports` | `platform.imports.start` | `Modules\PlatformScalability\Http\Controllers\TaskController@import` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:platform_scale` |
| `GET|HEAD` | `/api/v1/platform/limits` | `platform.limits` | `Modules\PlatformScalability\Http\Controllers\LimitsController@limits` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:platform_scale` |
| `GET|HEAD` | `/api/v1/platform/tasks` | `platform.tasks.index` | `Modules\PlatformScalability\Http\Controllers\TaskController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:platform_scale` |
| `GET|HEAD` | `/api/v1/platform/tasks/{task}` | `platform.tasks.show` | `Modules\PlatformScalability\Http\Controllers\TaskController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:platform_scale` |
| `POST` | `/api/v1/platform/tasks/{task}/cancel` | `platform.tasks.cancel` | `Modules\PlatformScalability\Http\Controllers\TaskController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:platform_scale` |
| `GET|HEAD` | `/api/v1/platform/tasks/{task}/download` | `platform.tasks.download` | `Modules\PlatformScalability\Http\Controllers\TaskController@download` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:platform_scale` |
| `GET|HEAD` | `/api/v1/platform/tasks/{task}/errors` | `platform.tasks.errors` | `Modules\PlatformScalability\Http\Controllers\TaskController@errors` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:platform_scale` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/health`

- **Route Name**: `platform.health`
- **Action**: `Modules\PlatformScalability\Http\Controllers\HealthController@health`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:health`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200)
- **Inline Response**: `response()->json(['status' => 'ok', 'time' => now()->toIso8601String()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/readiness`

- **Route Name**: `platform.readiness`
- **Action**: `Modules\PlatformScalability\Http\Controllers\HealthController@readiness`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:health`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200)
- **Inline Response**: `response()->json($report, $report['status'] === 'ok' ? 200 : 503, ['Cache-Control' => 'no-store'])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/platform/dashboard-kpis`

- **Route Name**: `platform.kpis`
- **Action**: `Modules\PlatformScalability\Http\Controllers\LimitsController@kpis`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:platform_scale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($aggregates->dashboardKpis((string) $tenants->getTenantId()), (string) __('scalability.messages.kpis_loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/platform/data-sources`

- **Route Name**: `platform.data.sources`
- **Action**: `Modules\PlatformScalability\Http\Controllers\DataController@sources`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:platform_scale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['sources' => $items, 'formats' => RowWriters::FORMATS], (string) __('scalability.messages.sources_loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($user instanceof User && $gate->allows($user, $tenants->getTenantId(), $source->module, 'read'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/platform/data/{resource}`

- **Route Name**: `platform.data.index`
- **Action**: `Modules\PlatformScalability\Http\Controllers\DataController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:platform_scale`

#### Parametri di Route e Query String
- **Route Params**: `resource`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PlatformScalability\Http\Requests\ListDataRequest`
  - `authorize()`: `$source = app(DataSources::class)->get((string) $this->route('resource'));
$user = $this->user();
return $user instanceof User && app(ModuleAccessGate::class)->allows($user, app(TenantContext::class)->getTenantId(), $source->module, 'read');`
  - **Regole**:
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:' . (int) config('scalability.streaming.max_page_size', 200)]`
    - `pagination`: `['nullable', 'in:offset,cursor']`
    - `cursor`: `['nullable', 'string', 'max:500']`
    - `total`: `['nullable', 'boolean']`
    - `sort`: `['nullable', 'string', 'max:60']`
    - `direction`: `['nullable', 'in:asc,desc']`
    - `search`: `['nullable', 'string', 'max:120']`
    - `filter`: `['nullable', 'array']`
    - `filter.*`: `['nullable', 'string', 'max:120']`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date']`
    - `format`: `['nullable', 'in:csv,json,ndjson,xml']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($page['items'], (string) __('scalability.messages.data_loaded'), 200, $page['meta'])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/platform/data/{resource}/stream`

- **Route Name**: `platform.data.stream`
- **Action**: `Modules\PlatformScalability\Http\Controllers\DataController@stream`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:platform_scale`

#### Parametri di Route e Query String
- **Route Params**: `resource`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PlatformScalability\Http\Requests\ListDataRequest`
  - `authorize()`: `$source = app(DataSources::class)->get((string) $this->route('resource'));
$user = $this->user();
return $user instanceof User && app(ModuleAccessGate::class)->allows($user, app(TenantContext::class)->getTenantId(), $source->module, 'read');`
  - **Regole**:
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:' . (int) config('scalability.streaming.max_page_size', 200)]`
    - `pagination`: `['nullable', 'in:offset,cursor']`
    - `cursor`: `['nullable', 'string', 'max:500']`
    - `total`: `['nullable', 'boolean']`
    - `sort`: `['nullable', 'string', 'max:60']`
    - `direction`: `['nullable', 'in:asc,desc']`
    - `search`: `['nullable', 'string', 'max:120']`
    - `filter`: `['nullable', 'array']`
    - `filter.*`: `['nullable', 'string', 'max:120']`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date']`
    - `format`: `['nullable', 'in:csv,json,ndjson,xml']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/platform/exports`

- **Route Name**: `platform.exports.start`
- **Action**: `Modules\PlatformScalability\Http\Controllers\TaskController@export`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:platform_scale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PlatformScalability\Http\Requests\StartExportRequest`
  - `authorize()`: `$resource = (string) $this->input('resource');
$sources = app(DataSources::class)->all();
$user = $this->user();
// An unknown resource fails validation (422) instead of authorization.
return !isset($sources[$resource]) || $user instanceof User && app(ModuleAccessGate::class)->allows($user, app(TenantContext::class)->getTenantId(), $sources[$resource]->module, 'read');`
  - **Regole**:
    - `resource`: `['required', 'string', Rule::in(array_keys(app(DataSources::class)->all()))]`
    - `format`: `['required', 'string', Rule::in(RowWriters::FORMATS)]`
    - `search`: `['nullable', 'string', 'max:120']`
    - `filter`: `['nullable', 'array']`
    - `filter.*`: `['nullable', 'string', 'max:120']`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\PlatformScalability\Http\Resources\BackgroundTaskResource`
  - `id`: `$this->getKey()`
  - `type`: `$this->type`
  - `queue`: `$this->queue`
  - `status`: `$this->status->value`
  - `is_final`: `$this->status->isFinal()`
  - `title`: `$this->title`
  - `progress`: `$this->progress`
  - `total_rows`: `$this->total_rows`
  - `processed_rows`: `$this->processed_rows`
  - `failed_rows`: `$this->failed_rows`
  - `attempts`: `$this->attempts`
  - `summary`: `$this->result`
  - `error_code`: `$this->error_code`
  - `error_message`: `$this->error_message`
  - `has_artifact`: `$this->hasArtifact()`
  - `artifact_name`: `$this->artifact_name`
  - `has_error_report`: `$this->error_report_path !== null`
  - `cancel_requested`: `$this->cancel_requested_at !== null`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `finished_at`: `$this->finished_at?->toIso8601String()`
  - `expires_at`: `$this->expires_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/platform/imports`

- **Route Name**: `platform.imports.start`
- **Action**: `Modules\PlatformScalability\Http\Controllers\TaskController@import`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:platform_scale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PlatformScalability\Http\Requests\StartImportRequest`
  - `authorize()`: `$module = self::TARGETS[(string) $this->input('target')] ?? null;
$user = $this->user();
return $module === null || $user instanceof User && app(ModuleAccessGate::class)->allows($user, app(TenantContext::class)->getTenantId(), $module, 'write');`
  - **Regole**:
    - `target`: `['required', 'string', 'in:' . implode(',', array_keys(self::TARGETS))]`
    - `file`: `['required', 'file', 'mimes:csv,txt', 'max:' . (int) config('scalability.tasks.max_upload_kb', 51200)]`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\PlatformScalability\Http\Resources\BackgroundTaskResource`
  - `id`: `$this->getKey()`
  - `type`: `$this->type`
  - `queue`: `$this->queue`
  - `status`: `$this->status->value`
  - `is_final`: `$this->status->isFinal()`
  - `title`: `$this->title`
  - `progress`: `$this->progress`
  - `total_rows`: `$this->total_rows`
  - `processed_rows`: `$this->processed_rows`
  - `failed_rows`: `$this->failed_rows`
  - `attempts`: `$this->attempts`
  - `summary`: `$this->result`
  - `error_code`: `$this->error_code`
  - `error_message`: `$this->error_message`
  - `has_artifact`: `$this->hasArtifact()`
  - `artifact_name`: `$this->artifact_name`
  - `has_error_report`: `$this->error_report_path !== null`
  - `cancel_requested`: `$this->cancel_requested_at !== null`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `finished_at`: `$this->finished_at?->toIso8601String()`
  - `expires_at`: `$this->expires_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($file === null)`
  - Branch: `if (!is_string($path))`
  - Branch: `if (!$outcome['created'])`
  - Branch: `catch (ScalabilityException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/platform/limits`

- **Route Name**: `platform.limits`
- **Action**: `Modules\PlatformScalability\Http\Controllers\LimitsController@limits`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:platform_scale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['limits' => $plan, 'usage' => ['running_tasks' => $tracker->countFor($tenantId, [TaskStatus::Processing->value]), 'queued_tasks' => $tracker->countFor($tenantId, [TaskStatus::Pending->value]), 'api_requests_remaining' => RateLimiter::remaining('scale:t:' . $tenantId, $plan['api_requests_per_minute'])]], (string) __('scalability.messages.limits_loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/platform/tasks`

- **Route Name**: `platform.tasks.index`
- **Action**: `Modules\PlatformScalability\Http\Controllers\TaskController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:platform_scale`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `per_page` (default: `20`)
  - `status`
  - `type`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\PlatformScalability\Http\Resources\BackgroundTaskResource`
  - `id`: `$this->getKey()`
  - `type`: `$this->type`
  - `queue`: `$this->queue`
  - `status`: `$this->status->value`
  - `is_final`: `$this->status->isFinal()`
  - `title`: `$this->title`
  - `progress`: `$this->progress`
  - `total_rows`: `$this->total_rows`
  - `processed_rows`: `$this->processed_rows`
  - `failed_rows`: `$this->failed_rows`
  - `attempts`: `$this->attempts`
  - `summary`: `$this->result`
  - `error_code`: `$this->error_code`
  - `error_message`: `$this->error_message`
  - `has_artifact`: `$this->hasArtifact()`
  - `artifact_name`: `$this->artifact_name`
  - `has_error_report`: `$this->error_report_path !== null`
  - `cancel_requested`: `$this->cancel_requested_at !== null`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `finished_at`: `$this->finished_at?->toIso8601String()`
  - `expires_at`: `$this->expires_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (in_array($request->query('status'), array_column(TaskStatus::cases(), 'value'), true))`
  - Branch: `if (is_string($request->query('type')) && $request->query('type') !== '')`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/platform/tasks/{task}`

- **Route Name**: `platform.tasks.show`
- **Action**: `Modules\PlatformScalability\Http\Controllers\TaskController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:platform_scale`

#### Parametri di Route e Query String
- **Route Params**: `task`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\PlatformScalability\Http\Resources\BackgroundTaskResource`
  - `id`: `$this->getKey()`
  - `type`: `$this->type`
  - `queue`: `$this->queue`
  - `status`: `$this->status->value`
  - `is_final`: `$this->status->isFinal()`
  - `title`: `$this->title`
  - `progress`: `$this->progress`
  - `total_rows`: `$this->total_rows`
  - `processed_rows`: `$this->processed_rows`
  - `failed_rows`: `$this->failed_rows`
  - `attempts`: `$this->attempts`
  - `summary`: `$this->result`
  - `error_code`: `$this->error_code`
  - `error_message`: `$this->error_message`
  - `has_artifact`: `$this->hasArtifact()`
  - `artifact_name`: `$this->artifact_name`
  - `has_error_report`: `$this->error_report_path !== null`
  - `cancel_requested`: `$this->cancel_requested_at !== null`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `finished_at`: `$this->finished_at?->toIso8601String()`
  - `expires_at`: `$this->expires_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/platform/tasks/{task}/cancel`

- **Route Name**: `platform.tasks.cancel`
- **Action**: `Modules\PlatformScalability\Http\Controllers\TaskController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:platform_scale`

#### Parametri di Route e Query String
- **Route Params**: `task`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\PlatformScalability\Http\Resources\BackgroundTaskResource`
  - `id`: `$this->getKey()`
  - `type`: `$this->type`
  - `queue`: `$this->queue`
  - `status`: `$this->status->value`
  - `is_final`: `$this->status->isFinal()`
  - `title`: `$this->title`
  - `progress`: `$this->progress`
  - `total_rows`: `$this->total_rows`
  - `processed_rows`: `$this->processed_rows`
  - `failed_rows`: `$this->failed_rows`
  - `attempts`: `$this->attempts`
  - `summary`: `$this->result`
  - `error_code`: `$this->error_code`
  - `error_message`: `$this->error_message`
  - `has_artifact`: `$this->hasArtifact()`
  - `artifact_name`: `$this->artifact_name`
  - `has_error_report`: `$this->error_report_path !== null`
  - `cancel_requested`: `$this->cancel_requested_at !== null`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `finished_at`: `$this->finished_at?->toIso8601String()`
  - `expires_at`: `$this->expires_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!$record->status->isFinal())`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/platform/tasks/{task}/download`

- **Route Name**: `platform.tasks.download`
- **Action**: `Modules\PlatformScalability\Http\Controllers\TaskController@download`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:platform_scale`

#### Parametri di Route e Query String
- **Route Params**: `task`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($record->status !== TaskStatus::Completed || !$record->hasArtifact())`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/platform/tasks/{task}/errors`

- **Route Name**: `platform.tasks.errors`
- **Action**: `Modules\PlatformScalability\Http\Controllers\TaskController@errors`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:platform_scale`

#### Parametri di Route e Query String
- **Route Params**: `task`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($record->error_report_path === null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

