# Modulo: OBSERVABILITY

Totale endpoint: **35**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/admin/observability/alert-rules` | `admin.observability.alert-rules.index` | `Modules\Observability\Http\Controllers\AlertRuleController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsurePlatformAdmin, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/admin/observability/alert-rules` | `admin.observability.alert-rules.store` | `Modules\Observability\Http\Controllers\AlertRuleController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsurePlatformAdmin, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/admin/observability/alert-rules/{id}` | `admin.observability.alert-rules.show` | `Modules\Observability\Http\Controllers\AlertRuleController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsurePlatformAdmin, App\Http\Middleware\SetLocale` |
| `PUT` | `/api/v1/admin/observability/alert-rules/{id}` | `admin.observability.alert-rules.update` | `Modules\Observability\Http\Controllers\AlertRuleController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsurePlatformAdmin, App\Http\Middleware\SetLocale` |
| `DELETE` | `/api/v1/admin/observability/alert-rules/{id}` | `admin.observability.alert-rules.destroy` | `Modules\Observability\Http\Controllers\AlertRuleController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsurePlatformAdmin, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/admin/observability/connectors` | `admin.observability.connectors.index` | `Modules\Observability\Http\Controllers\ConnectorController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsurePlatformAdmin, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/admin/observability/connectors/probe` | `admin.observability.connectors.probe` | `Modules\Observability\Http\Controllers\ConnectorController@probe` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsurePlatformAdmin, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/admin/observability/connectors/{key}/history` | `admin.observability.connectors.history` | `Modules\Observability\Http\Controllers\ConnectorController@history` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsurePlatformAdmin, App\Http\Middleware\SetLocale` |
| `PUT` | `/api/v1/admin/observability/connectors/{key}/maintenance` | `admin.observability.connectors.maintenance` | `Modules\Observability\Http\Controllers\ConnectorController@maintenance` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsurePlatformAdmin, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/admin/observability/explorer` | `admin.observability.explorer` | `Modules\Observability\Http\Controllers\SignalsController@explorer` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsurePlatformAdmin, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/admin/observability/golden-signals` | `admin.observability.golden-signals` | `Modules\Observability\Http\Controllers\SignalsController@goldenSignals` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsurePlatformAdmin, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/admin/observability/incidents` | `admin.observability.incidents.index` | `Modules\Observability\Http\Controllers\IncidentController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsurePlatformAdmin, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/admin/observability/incidents/{id}/acknowledge` | `admin.observability.incidents.acknowledge` | `Modules\Observability\Http\Controllers\IncidentController@acknowledge` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsurePlatformAdmin, App\Http\Middleware\SetLocale` |
| `PUT` | `/api/v1/admin/observability/incidents/{id}/publication` | `admin.observability.incidents.publish` | `Modules\Observability\Http\Controllers\IncidentController@publish` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsurePlatformAdmin, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/admin/observability/incidents/{id}/resolve` | `admin.observability.incidents.resolve` | `Modules\Observability\Http\Controllers\IncidentController@resolve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsurePlatformAdmin, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/admin/observability/maintenance-windows` | `admin.observability.maintenance.index` | `Modules\Observability\Http\Controllers\MaintenanceController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsurePlatformAdmin, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/admin/observability/maintenance-windows` | `admin.observability.maintenance.store` | `Modules\Observability\Http\Controllers\MaintenanceController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsurePlatformAdmin, App\Http\Middleware\SetLocale` |
| `PUT` | `/api/v1/admin/observability/maintenance-windows/{id}` | `admin.observability.maintenance.update` | `Modules\Observability\Http\Controllers\MaintenanceController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsurePlatformAdmin, App\Http\Middleware\SetLocale` |
| `DELETE` | `/api/v1/admin/observability/maintenance-windows/{id}` | `admin.observability.maintenance.destroy` | `Modules\Observability\Http\Controllers\MaintenanceController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsurePlatformAdmin, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/admin/observability/profiler/noisy-neighbors` | `admin.observability.profiler.noisy-neighbors` | `Modules\Observability\Http\Controllers\ProfilerController@noisyNeighbors` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsurePlatformAdmin, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/admin/observability/profiler/settings` | `admin.observability.profiler.settings.show` | `Modules\Observability\Http\Controllers\ProfilerController@showSettings` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsurePlatformAdmin, App\Http\Middleware\SetLocale` |
| `PUT` | `/api/v1/admin/observability/profiler/settings` | `admin.observability.profiler.settings.update` | `Modules\Observability\Http\Controllers\ProfilerController@updateSettings` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsurePlatformAdmin, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/admin/observability/profiler/slow-endpoints` | `admin.observability.profiler.slow-endpoints` | `Modules\Observability\Http\Controllers\ProfilerController@slowEndpoints` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsurePlatformAdmin, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/admin/observability/profiler/slow-queries` | `admin.observability.profiler.slow-queries` | `Modules\Observability\Http\Controllers\ProfilerController@slowQueries` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsurePlatformAdmin, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/admin/observability/profiler/statements` | `admin.observability.profiler.statements` | `Modules\Observability\Http\Controllers\ProfilerController@statements` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsurePlatformAdmin, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/admin/observability/runbooks` | `admin.observability.runbooks.index` | `Modules\Observability\Http\Controllers\RunbookController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsurePlatformAdmin, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/admin/observability/runbooks` | `admin.observability.runbooks.store` | `Modules\Observability\Http\Controllers\RunbookController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsurePlatformAdmin, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/admin/observability/runbooks/{id}` | `admin.observability.runbooks.show` | `Modules\Observability\Http\Controllers\RunbookController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsurePlatformAdmin, App\Http\Middleware\SetLocale` |
| `PUT` | `/api/v1/admin/observability/runbooks/{id}` | `admin.observability.runbooks.update` | `Modules\Observability\Http\Controllers\RunbookController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsurePlatformAdmin, App\Http\Middleware\SetLocale` |
| `DELETE` | `/api/v1/admin/observability/runbooks/{id}` | `admin.observability.runbooks.destroy` | `Modules\Observability\Http\Controllers\RunbookController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsurePlatformAdmin, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/admin/observability/slo` | `admin.observability.slo.index` | `Modules\Observability\Http\Controllers\SignalsController@slo` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsurePlatformAdmin, App\Http\Middleware\SetLocale` |
| `PUT` | `/api/v1/admin/observability/slo/{component}` | `admin.observability.slo.update` | `Modules\Observability\Http\Controllers\SignalsController@updateSlo` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsurePlatformAdmin, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/public/status` | `public.status` | `Modules\Observability\Http\Controllers\StatusPageController@show` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/system/connector-status` | `system.connector-status` | `Modules\Observability\Http\Controllers\ConnectorController@summary` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/metrics` | `observability.metrics` | `Modules\Observability\Http\Controllers\MetricsController` | `Illuminate\Routing\Middleware\ThrottleRequests:120,1, Modules\Observability\Http\Middleware\AuthenticateMetricsScrape` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/admin/observability/alert-rules`

- **Route Name**: `admin.observability.alert-rules.index`
- **Action**: `Modules\Observability\Http\Controllers\AlertRuleController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsurePlatformAdmin`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Observability\Http\Requests\NoInputRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 422)
- **JsonResource**: `Modules\Observability\Http\Resources\PayloadResource`
  - `__raw__`: `$payload`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/admin/observability/alert-rules`

- **Route Name**: `admin.observability.alert-rules.store`
- **Action**: `Modules\Observability\Http\Controllers\AlertRuleController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsurePlatformAdmin`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Observability\Http\Requests\SaveAlertRuleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `['required', 'string', 'max:160']`
    - `metric`: `['required', Rule::in(AlertMetric::values())]`
    - `component`: `['nullable', Rule::in(StatusComponent::values())]`
    - `operator`: `['required', Rule::in(['>', '>=', '<', '<=', '='])]`
    - `threshold`: `['required', 'numeric', 'min:0', 'max:1000000000']`
    - `window_minutes`: `['required', 'integer', 'min:1', 'max:1440']`
    - `severity`: `['required', Rule::in(AlertSeverity::values())]`
    - `cooldown_minutes`: `['required', 'integer', 'min:0', 'max:10080']`
    - `consecutive_breaches`: `['sometimes', 'integer', 'min:1', 'max:60']`
    - `enabled`: `['sometimes', 'boolean']`
    - `runbook_id`: `['nullable', 'uuid', Rule::exists('observability_runbooks', 'id')->whereNull('deleted_at')]`
    - `tenant_id`: `['nullable', 'uuid', Rule::exists('tenants', 'id')]`
    - `channels`: `['sometimes', 'array', 'max:10']`
    - `channels.*.type`: `['required', Rule::in(NotificationChannelType::values())]`
    - `channels.*.target`: `['required', 'string', 'max:500']`

#### Response Schema (Status: 201, 401, 422)
- **JsonResource**: `Modules\Observability\Http\Resources\PayloadResource`
  - `__raw__`: `$payload`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/admin/observability/alert-rules/{id}`

- **Route Name**: `admin.observability.alert-rules.show`
- **Action**: `Modules\Observability\Http\Controllers\AlertRuleController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsurePlatformAdmin`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Observability\Http\Requests\NoInputRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 404, 422)
- **JsonResource**: `Modules\Observability\Http\Resources\PayloadResource`
  - `__raw__`: `$payload`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/admin/observability/alert-rules/{id}`

- **Route Name**: `admin.observability.alert-rules.update`
- **Action**: `Modules\Observability\Http\Controllers\AlertRuleController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsurePlatformAdmin`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Observability\Http\Requests\SaveAlertRuleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `['required', 'string', 'max:160']`
    - `metric`: `['required', Rule::in(AlertMetric::values())]`
    - `component`: `['nullable', Rule::in(StatusComponent::values())]`
    - `operator`: `['required', Rule::in(['>', '>=', '<', '<=', '='])]`
    - `threshold`: `['required', 'numeric', 'min:0', 'max:1000000000']`
    - `window_minutes`: `['required', 'integer', 'min:1', 'max:1440']`
    - `severity`: `['required', Rule::in(AlertSeverity::values())]`
    - `cooldown_minutes`: `['required', 'integer', 'min:0', 'max:10080']`
    - `consecutive_breaches`: `['sometimes', 'integer', 'min:1', 'max:60']`
    - `enabled`: `['sometimes', 'boolean']`
    - `runbook_id`: `['nullable', 'uuid', Rule::exists('observability_runbooks', 'id')->whereNull('deleted_at')]`
    - `tenant_id`: `['nullable', 'uuid', Rule::exists('tenants', 'id')]`
    - `channels`: `['sometimes', 'array', 'max:10']`
    - `channels.*.type`: `['required', Rule::in(NotificationChannelType::values())]`
    - `channels.*.target`: `['required', 'string', 'max:500']`

#### Response Schema (Status: 200, 401, 404, 422)
- **JsonResource**: `Modules\Observability\Http\Resources\PayloadResource`
  - `__raw__`: `$payload`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($handler->handle(new SaveAlertRuleCommand($id, $request->validated())) === null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/admin/observability/alert-rules/{id}`

- **Route Name**: `admin.observability.alert-rules.destroy`
- **Action**: `Modules\Observability\Http\Controllers\AlertRuleController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsurePlatformAdmin`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Observability\Http\Requests\NoInputRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 404, 422)
- **Inline Response**: `successResponse(null, __('observability.messages.deleted')) : $this->notFound()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/admin/observability/connectors`

- **Route Name**: `admin.observability.connectors.index`
- **Action**: `Modules\Observability\Http\Controllers\ConnectorController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsurePlatformAdmin`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Observability\Http\Requests\NoInputRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 422)
- **JsonResource**: `Modules\Observability\Http\Resources\ConnectorResource`
  - `key`: `$row['key']`
  - `name_code`: `$row['name_code']`
  - `country`: `$row['country']`
  - `group`: `$row['group']`
  - `status`: `$row['status']`
  - `uptime_24h`: `$row['uptime_24h']`
  - `uptime_7d`: `$row['uptime_7d']`
  - `avg_latency_ms`: `$row['avg_latency_ms']`
  - `last_latency_ms`: `$row['last_latency_ms']`
  - `last_checked_at`: `$row['last_checked_at']`
  - `last_error`: `$row['last_error']`
  - `tls_days_remaining`: `$row['tls_days_remaining']`
  - `maintenance_message`: `$row['maintenance_message']`
  - `history`: `$row['history']`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/admin/observability/connectors/probe`

- **Route Name**: `admin.observability.connectors.probe`
- **Action**: `Modules\Observability\Http\Controllers\ConnectorController@probe`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsurePlatformAdmin`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Observability\Http\Requests\ProbeConnectorsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `key`: `['sometimes', 'nullable', 'string', Rule::in(app(ConnectorCatalog::class)->keys())]`

#### Response Schema (Status: 200, 401, 422)
- **JsonResource**: `Modules\Observability\Http\Resources\ConnectorResource`
  - `key`: `$row['key']`
  - `name_code`: `$row['name_code']`
  - `country`: `$row['country']`
  - `group`: `$row['group']`
  - `status`: `$row['status']`
  - `uptime_24h`: `$row['uptime_24h']`
  - `uptime_7d`: `$row['uptime_7d']`
  - `avg_latency_ms`: `$row['avg_latency_ms']`
  - `last_latency_ms`: `$row['last_latency_ms']`
  - `last_checked_at`: `$row['last_checked_at']`
  - `last_error`: `$row['last_error']`
  - `tls_days_remaining`: `$row['tls_days_remaining']`
  - `maintenance_message`: `$row['maintenance_message']`
  - `history`: `$row['history']`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/admin/observability/connectors/{key}/history`

- **Route Name**: `admin.observability.connectors.history`
- **Action**: `Modules\Observability\Http\Controllers\ConnectorController@history`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsurePlatformAdmin`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `key`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Observability\Http\Requests\WindowRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `hours`: `['sometimes', 'integer', 'min:1', 'max:720']`
    - `limit`: `['sometimes', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 404, 422)
- **JsonResource**: `Modules\Observability\Http\Resources\ConnectorResource`
  - `key`: `$row['key']`
  - `name_code`: `$row['name_code']`
  - `country`: `$row['country']`
  - `group`: `$row['group']`
  - `status`: `$row['status']`
  - `uptime_24h`: `$row['uptime_24h']`
  - `uptime_7d`: `$row['uptime_7d']`
  - `avg_latency_ms`: `$row['avg_latency_ms']`
  - `last_latency_ms`: `$row['last_latency_ms']`
  - `last_checked_at`: `$row['last_checked_at']`
  - `last_error`: `$row['last_error']`
  - `tls_days_remaining`: `$row['tls_days_remaining']`
  - `maintenance_message`: `$row['maintenance_message']`
  - `history`: `$row['history']`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!$catalog->has($key))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/admin/observability/connectors/{key}/maintenance`

- **Route Name**: `admin.observability.connectors.maintenance`
- **Action**: `Modules\Observability\Http\Controllers\ConnectorController@maintenance`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsurePlatformAdmin`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `key`
- **Query/Input Estratti**:
  - `maintenance`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Observability\Http\Requests\SetMaintenanceRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `maintenance`: `['required', 'boolean']`
    - `message`: `['sometimes', 'nullable', 'string', 'max:255']`

#### Response Schema (Status: 200, 401, 404, 422)
- **JsonResource**: `Modules\Observability\Http\Resources\ConnectorResource`
  - `key`: `$row['key']`
  - `name_code`: `$row['name_code']`
  - `country`: `$row['country']`
  - `group`: `$row['group']`
  - `status`: `$row['status']`
  - `uptime_24h`: `$row['uptime_24h']`
  - `uptime_7d`: `$row['uptime_7d']`
  - `avg_latency_ms`: `$row['avg_latency_ms']`
  - `last_latency_ms`: `$row['last_latency_ms']`
  - `last_checked_at`: `$row['last_checked_at']`
  - `last_error`: `$row['last_error']`
  - `tls_days_remaining`: `$row['tls_days_remaining']`
  - `maintenance_message`: `$row['maintenance_message']`
  - `history`: `$row['history']`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!$catalog->has($key))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/admin/observability/explorer`

- **Route Name**: `admin.observability.explorer`
- **Action**: `Modules\Observability\Http\Controllers\SignalsController@explorer`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsurePlatformAdmin`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Observability\Http\Requests\TraceExplorerRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `correlation_id`: `['sometimes', 'nullable', 'string', 'max:64']`
    - `trace_id`: `['sometimes', 'nullable', 'string', 'regex:/^[0-9a-f]{32}$/i']`
    - `tenant_id`: `['sometimes', 'nullable', 'uuid']`
    - `status`: `['sometimes', 'nullable', 'regex:/^([2-5]xx|[1-5][0-9]{2})$/']`
    - `route`: `['sometimes', 'nullable', 'string', 'max:190']`
    - `from`: `['sometimes', 'nullable', 'date']`
    - `to`: `['sometimes', 'nullable', 'date', 'after_or_equal:from']`
    - `limit`: `['sometimes', 'integer', 'min:1', 'max:200']`

#### Response Schema (Status: 200, 401, 422)
- **JsonResource**: `Modules\Observability\Http\Resources\PayloadResource`
  - `__raw__`: `$payload`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/admin/observability/golden-signals`

- **Route Name**: `admin.observability.golden-signals`
- **Action**: `Modules\Observability\Http\Controllers\SignalsController@goldenSignals`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsurePlatformAdmin`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Observability\Http\Requests\GoldenSignalsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `window_minutes`: `['sometimes', 'integer', 'min:5', 'max:1440']`
    - `points`: `['sometimes', 'integer', 'min:5', 'max:120']`

#### Response Schema (Status: 200, 401, 422)
- **JsonResource**: `Modules\Observability\Http\Resources\PayloadResource`
  - `__raw__`: `$payload`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/admin/observability/incidents`

- **Route Name**: `admin.observability.incidents.index`
- **Action**: `Modules\Observability\Http\Controllers\IncidentController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsurePlatformAdmin`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `status`
  - `severity`
  - `tenant_id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Observability\Http\Requests\NoInputRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 422)
- **JsonResource**: `Modules\Observability\Http\Resources\PayloadResource`
  - `__raw__`: `$payload`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/admin/observability/incidents/{id}/acknowledge`

- **Route Name**: `admin.observability.incidents.acknowledge`
- **Action**: `Modules\Observability\Http\Controllers\IncidentController@acknowledge`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsurePlatformAdmin`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Observability\Http\Requests\NoInputRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/admin/observability/incidents/{id}/publication`

- **Route Name**: `admin.observability.incidents.publish`
- **Action**: `Modules\Observability\Http\Controllers\IncidentController@publish`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsurePlatformAdmin`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `public`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Observability\Http\Requests\PublishIncidentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `public`: `['required', 'boolean']`
    - `title`: `['nullable', 'string', 'max:190', 'required_if:public,true']`
    - `message`: `['nullable', 'string', 'max:4000']`

#### Response Schema (Status: 200, 401, 404, 409, 422)
- **JsonResource**: `Modules\Observability\Http\Resources\PayloadResource`
  - `__raw__`: `$payload`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!$handler->handle(new PublishIncidentCommand($id, $request->boolean('public'), is_string($title) ? $title : null, is_string($message) ? $message : null)))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/admin/observability/incidents/{id}/resolve`

- **Route Name**: `admin.observability.incidents.resolve`
- **Action**: `Modules\Observability\Http\Controllers\IncidentController@resolve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsurePlatformAdmin`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Observability\Http\Requests\NoInputRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/admin/observability/maintenance-windows`

- **Route Name**: `admin.observability.maintenance.index`
- **Action**: `Modules\Observability\Http\Controllers\MaintenanceController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsurePlatformAdmin`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Observability\Http\Requests\NoInputRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 422)
- **JsonResource**: `Modules\Observability\Http\Resources\PayloadResource`
  - `__raw__`: `$payload`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/admin/observability/maintenance-windows`

- **Route Name**: `admin.observability.maintenance.store`
- **Action**: `Modules\Observability\Http\Controllers\MaintenanceController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsurePlatformAdmin`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Observability\Http\Requests\SaveMaintenanceWindowRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `title`: `['required', 'string', 'max:190']`
    - `message`: `['nullable', 'string', 'max:4000']`
    - `components`: `['sometimes', 'array', 'max:5']`
    - `components.*`: `['string', Rule::in(StatusComponent::values())]`
    - `starts_at`: `['required', 'date']`
    - `ends_at`: `['required', 'date', 'after:starts_at']`

#### Response Schema (Status: 201, 401, 422)
- **JsonResource**: `Modules\Observability\Http\Resources\PayloadResource`
  - `__raw__`: `$payload`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `PUT /api/v1/admin/observability/maintenance-windows/{id}`

- **Route Name**: `admin.observability.maintenance.update`
- **Action**: `Modules\Observability\Http\Controllers\MaintenanceController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsurePlatformAdmin`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Observability\Http\Requests\SaveMaintenanceWindowRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `title`: `['required', 'string', 'max:190']`
    - `message`: `['nullable', 'string', 'max:4000']`
    - `components`: `['sometimes', 'array', 'max:5']`
    - `components.*`: `['string', Rule::in(StatusComponent::values())]`
    - `starts_at`: `['required', 'date']`
    - `ends_at`: `['required', 'date', 'after:starts_at']`

#### Response Schema (Status: 200, 401, 404, 422)
- **JsonResource**: `Modules\Observability\Http\Resources\PayloadResource`
  - `__raw__`: `$payload`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($handler->handle(new SaveMaintenanceWindowCommand($id, $request->validated())) === null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/admin/observability/maintenance-windows/{id}`

- **Route Name**: `admin.observability.maintenance.destroy`
- **Action**: `Modules\Observability\Http\Controllers\MaintenanceController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsurePlatformAdmin`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Observability\Http\Requests\NoInputRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 404, 422)
- **Inline Response**: `successResponse(null, __('observability.messages.deleted')) : $this->notFound()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/admin/observability/profiler/noisy-neighbors`

- **Route Name**: `admin.observability.profiler.noisy-neighbors`
- **Action**: `Modules\Observability\Http\Controllers\ProfilerController@noisyNeighbors`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsurePlatformAdmin`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Observability\Http\Requests\WindowRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `hours`: `['sometimes', 'integer', 'min:1', 'max:720']`
    - `limit`: `['sometimes', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 422)
- **JsonResource**: `Modules\Observability\Http\Resources\NoisyNeighborResource`
  - `tenant_id`: `$row['tenant_id']`
  - `tenant_name`: `$row['tenant_name']`
  - `requests`: `$row['requests']`
  - `db_ms`: `$row['db_ms']`
  - `share_pct`: `$row['share_pct']`
  - `flagged`: `$row['flagged']`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/admin/observability/profiler/settings`

- **Route Name**: `admin.observability.profiler.settings.show`
- **Action**: `Modules\Observability\Http\Controllers\ProfilerController@showSettings`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsurePlatformAdmin`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Observability\Http\Requests\NoInputRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 422)
- **JsonResource**: `Modules\Observability\Http\Resources\ProfilerSettingsResource`
  - `slow_query_threshold_ms`: `$row['slow_query_threshold_ms']`
  - `n_plus_one_threshold`: `$row['n_plus_one_threshold']`
  - `explain_enabled`: `$row['explain_enabled']`
  - `alert_endpoint_p95_ms`: `$row['alert_endpoint_p95_ms']`
  - `alert_tenant_share_pct`: `$row['alert_tenant_share_pct']`
  - `alert_connector_latency_ms`: `$row['alert_connector_latency_ms']`
  - `retention_days`: `$row['retention_days']`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/admin/observability/profiler/settings`

- **Route Name**: `admin.observability.profiler.settings.update`
- **Action**: `Modules\Observability\Http\Controllers\ProfilerController@updateSettings`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsurePlatformAdmin`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Observability\Http\Requests\UpdateProfilerSettingsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `slow_query_threshold_ms`: `['sometimes', 'integer', 'min:1', 'max:600000']`
    - `n_plus_one_threshold`: `['sometimes', 'integer', 'min:2', 'max:10000']`
    - `explain_enabled`: `['sometimes', 'boolean']`
    - `alert_endpoint_p95_ms`: `['sometimes', 'integer', 'min:1', 'max:600000']`
    - `alert_tenant_share_pct`: `['sometimes', 'numeric', 'min:1', 'max:100']`
    - `alert_connector_latency_ms`: `['sometimes', 'integer', 'min:1', 'max:600000']`
    - `retention_days`: `['sometimes', 'integer', 'min:1', 'max:365']`

#### Response Schema (Status: 200, 401, 422)
- **JsonResource**: `Modules\Observability\Http\Resources\ProfilerSettingsResource`
  - `slow_query_threshold_ms`: `$row['slow_query_threshold_ms']`
  - `n_plus_one_threshold`: `$row['n_plus_one_threshold']`
  - `explain_enabled`: `$row['explain_enabled']`
  - `alert_endpoint_p95_ms`: `$row['alert_endpoint_p95_ms']`
  - `alert_tenant_share_pct`: `$row['alert_tenant_share_pct']`
  - `alert_connector_latency_ms`: `$row['alert_connector_latency_ms']`
  - `retention_days`: `$row['retention_days']`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/admin/observability/profiler/slow-endpoints`

- **Route Name**: `admin.observability.profiler.slow-endpoints`
- **Action**: `Modules\Observability\Http\Controllers\ProfilerController@slowEndpoints`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsurePlatformAdmin`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Observability\Http\Requests\WindowRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `hours`: `['sometimes', 'integer', 'min:1', 'max:720']`
    - `limit`: `['sometimes', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 422)
- **JsonResource**: `Modules\Observability\Http\Resources\SlowEndpointResource`
  - `method`: `$row['method']`
  - `route`: `$row['route']`
  - `requests`: `$row['requests']`
  - `avg_ms`: `$row['avg_ms']`
  - `p50_ms`: `$row['p50_ms']`
  - `p95_ms`: `$row['p95_ms']`
  - `p99_ms`: `$row['p99_ms']`
  - `avg_db_queries`: `$row['avg_db_queries']`
  - `avg_db_ms`: `$row['avg_db_ms']`
  - `error_rate`: `$row['error_rate']`
  - `last_trace_id`: `$row['last_trace_id']`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/admin/observability/profiler/slow-queries`

- **Route Name**: `admin.observability.profiler.slow-queries`
- **Action**: `Modules\Observability\Http\Controllers\ProfilerController@slowQueries`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsurePlatformAdmin`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Observability\Http\Requests\WindowRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `hours`: `['sometimes', 'integer', 'min:1', 'max:720']`
    - `limit`: `['sometimes', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 422)
- **JsonResource**: `Modules\Observability\Http\Resources\SlowQueryResource`
  - `fingerprint`: `$row['fingerprint']`
  - `sql`: `$row['sql']`
  - `kind`: `$row['kind']`
  - `executions`: `$row['executions']`
  - `avg_ms`: `$row['avg_ms']`
  - `max_ms`: `$row['max_ms']`
  - `last_captured_at`: `$row['last_captured_at']`
  - `tenant_id`: `$row['tenant_id']`
  - `trace_id`: `$row['trace_id']`
  - `origin_type`: `$row['origin_type']`
  - `origin`: `$row['origin']`
  - `n_plus_one`: `$row['n_plus_one']`
  - `n_plus_one_count`: `$row['n_plus_one_count']`
  - `plan_status`: `$row['plan_status']`
  - `plan`: `$row['plan']`
  - `suggested_indexes`: `$row['suggested_indexes']`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/admin/observability/profiler/statements`

- **Route Name**: `admin.observability.profiler.statements`
- **Action**: `Modules\Observability\Http\Controllers\ProfilerController@statements`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsurePlatformAdmin`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Observability\Http\Requests\NoInputRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 422)
- **Inline Response**: `successResponse($statements->top(20), __('observability.messages.loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/admin/observability/runbooks`

- **Route Name**: `admin.observability.runbooks.index`
- **Action**: `Modules\Observability\Http\Controllers\RunbookController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsurePlatformAdmin`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Observability\Http\Requests\NoInputRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 422)
- **JsonResource**: `Modules\Observability\Http\Resources\PayloadResource`
  - `__raw__`: `$payload`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/admin/observability/runbooks`

- **Route Name**: `admin.observability.runbooks.store`
- **Action**: `Modules\Observability\Http\Controllers\RunbookController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsurePlatformAdmin`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Observability\Http\Requests\SaveRunbookRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `title`: `['required', 'string', 'max:160']`
    - `summary`: `['nullable', 'string', 'max:2000']`
    - `tenant_id`: `['nullable', 'uuid', Rule::exists('tenants', 'id')]`
    - `steps`: `['required', 'array', 'min:1', 'max:50']`
    - `steps.*.title`: `['required', 'string', 'max:200']`
    - `steps.*.detail`: `['nullable', 'string', 'max:4000']`
    - `diagnostics`: `['sometimes', 'array', 'max:30']`
    - `diagnostics.*.label`: `['required', 'string', 'max:200']`
    - `diagnostics.*.command`: `['nullable', 'string', 'max:1000']`
    - `escalation`: `['sometimes', 'array', 'max:10']`
    - `escalation.*.level`: `['required', 'integer', 'min:1', 'max:10']`
    - `escalation.*.contact`: `['required', 'string', 'max:200']`
    - `escalation.*.after_minutes`: `['required', 'integer', 'min:0', 'max:10080']`
    - `oncall`: `['sometimes', 'array']`
    - `oncall.rotation`: `['nullable', 'string', 'max:200']`
    - `oncall.timezone`: `['nullable', 'timezone:all']`
    - `oncall.handoff`: `['nullable', 'string', 'max:200']`
    - `oncall.members`: `['sometimes', 'array', 'max:30']`
    - `oncall.members.*.name`: `['required', 'string', 'max:160']`
    - `oncall.members.*.contact`: `['nullable', 'string', 'max:200']`

#### Response Schema (Status: 201, 401, 422)
- **JsonResource**: `Modules\Observability\Http\Resources\PayloadResource`
  - `__raw__`: `$payload`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/admin/observability/runbooks/{id}`

- **Route Name**: `admin.observability.runbooks.show`
- **Action**: `Modules\Observability\Http\Controllers\RunbookController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsurePlatformAdmin`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Observability\Http\Requests\NoInputRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 404, 422)
- **JsonResource**: `Modules\Observability\Http\Resources\PayloadResource`
  - `__raw__`: `$payload`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/admin/observability/runbooks/{id}`

- **Route Name**: `admin.observability.runbooks.update`
- **Action**: `Modules\Observability\Http\Controllers\RunbookController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsurePlatformAdmin`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Observability\Http\Requests\SaveRunbookRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `title`: `['required', 'string', 'max:160']`
    - `summary`: `['nullable', 'string', 'max:2000']`
    - `tenant_id`: `['nullable', 'uuid', Rule::exists('tenants', 'id')]`
    - `steps`: `['required', 'array', 'min:1', 'max:50']`
    - `steps.*.title`: `['required', 'string', 'max:200']`
    - `steps.*.detail`: `['nullable', 'string', 'max:4000']`
    - `diagnostics`: `['sometimes', 'array', 'max:30']`
    - `diagnostics.*.label`: `['required', 'string', 'max:200']`
    - `diagnostics.*.command`: `['nullable', 'string', 'max:1000']`
    - `escalation`: `['sometimes', 'array', 'max:10']`
    - `escalation.*.level`: `['required', 'integer', 'min:1', 'max:10']`
    - `escalation.*.contact`: `['required', 'string', 'max:200']`
    - `escalation.*.after_minutes`: `['required', 'integer', 'min:0', 'max:10080']`
    - `oncall`: `['sometimes', 'array']`
    - `oncall.rotation`: `['nullable', 'string', 'max:200']`
    - `oncall.timezone`: `['nullable', 'timezone:all']`
    - `oncall.handoff`: `['nullable', 'string', 'max:200']`
    - `oncall.members`: `['sometimes', 'array', 'max:30']`
    - `oncall.members.*.name`: `['required', 'string', 'max:160']`
    - `oncall.members.*.contact`: `['nullable', 'string', 'max:200']`

#### Response Schema (Status: 200, 401, 404, 422)
- **JsonResource**: `Modules\Observability\Http\Resources\PayloadResource`
  - `__raw__`: `$payload`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($handler->handle(new SaveRunbookCommand($id, $request->validated())) === null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/admin/observability/runbooks/{id}`

- **Route Name**: `admin.observability.runbooks.destroy`
- **Action**: `Modules\Observability\Http\Controllers\RunbookController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsurePlatformAdmin`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Observability\Http\Requests\NoInputRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 404, 422)
- **Inline Response**: `successResponse(null, __('observability.messages.deleted')) : $this->notFound()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/admin/observability/slo`

- **Route Name**: `admin.observability.slo.index`
- **Action**: `Modules\Observability\Http\Controllers\SignalsController@slo`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsurePlatformAdmin`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Observability\Http\Requests\NoInputRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 422)
- **JsonResource**: `Modules\Observability\Http\Resources\PayloadResource`
  - `__raw__`: `$payload`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/admin/observability/slo/{component}`

- **Route Name**: `admin.observability.slo.update`
- **Action**: `Modules\Observability\Http\Controllers\SignalsController@updateSlo`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsurePlatformAdmin`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `component`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Observability\Http\Requests\UpdateSloObjectiveRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `availability_target`: `['required', 'numeric', 'min:50', 'max:100']`
    - `latency_target_ms`: `['required', 'integer', 'min:1', 'max:600000']`
    - `latency_compliance_target`: `['required', 'numeric', 'min:50', 'max:100']`
    - `window_days`: `['required', 'integer', 'min:1', 'max:90']`

#### Response Schema (Status: 200, 401, 404, 422)
- **JsonResource**: `Modules\Observability\Http\Resources\PayloadResource`
  - `__raw__`: `$payload`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($enum === null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/public/status`

- **Route Name**: `public.status`
- **Action**: `Modules\Observability\Http\Controllers\StatusPageController@show`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Observability\Http\Requests\NoInputRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 422)
- **JsonResource**: `Modules\Observability\Http\Resources\PayloadResource`
  - `__raw__`: `$payload`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/system/connector-status`

- **Route Name**: `system.connector-status`
- **Action**: `Modules\Observability\Http\Controllers\ConnectorController@summary`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Observability\Http\Requests\NoInputRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Observability\Http\Resources\ConnectorResource`
  - `key`: `$row['key']`
  - `name_code`: `$row['name_code']`
  - `country`: `$row['country']`
  - `group`: `$row['group']`
  - `status`: `$row['status']`
  - `uptime_24h`: `$row['uptime_24h']`
  - `uptime_7d`: `$row['uptime_7d']`
  - `avg_latency_ms`: `$row['avg_latency_ms']`
  - `last_latency_ms`: `$row['last_latency_ms']`
  - `last_checked_at`: `$row['last_checked_at']`
  - `last_error`: `$row['last_error']`
  - `tls_days_remaining`: `$row['tls_days_remaining']`
  - `maintenance_message`: `$row['maintenance_message']`
  - `history`: `$row['history']`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /metrics`

- **Route Name**: `observability.metrics`
- **Action**: `Modules\Observability\Http\Controllers\MetricsController`
- **Middleware**: `Illuminate\Routing\Middleware\ThrottleRequests:120,1`, `Modules\Observability\Http\Middleware\AuthenticateMetricsScrape`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

