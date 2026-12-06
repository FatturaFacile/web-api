# Modulo: INDUSTRIAL IOT

Totale endpoint: **23**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/iot/analytics/downtime-pareto` | `iot.analytics.downtime-pareto` | `Modules\IndustrialIot\Http\Controllers\AnalyticsController@downtimePareto` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_iot` |
| `GET|HEAD` | `/api/v1/iot/analytics/energy-consumption` | `iot.analytics.energy-consumption` | `Modules\IndustrialIot\Http\Controllers\AnalyticsController@energyConsumption` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_iot` |
| `GET|HEAD` | `/api/v1/iot/andon-board` | `iot.andon-board` | `Modules\IndustrialIot\Http\Controllers\AnalyticsController@andonBoard` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_iot` |
| `POST` | `/api/v1/iot/collector/downlinks/{id}/ack` | `iot.collector.ack` | `Modules\IndustrialIot\Http\Controllers\CollectorController@acknowledge` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_iot` |
| `POST` | `/api/v1/iot/collector/heartbeat` | `iot.collector.heartbeat` | `Modules\IndustrialIot\Http\Controllers\CollectorController@heartbeat` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_iot` |
| `GET|HEAD` | `/api/v1/iot/collector/pending-downlinks` | `iot.collector.pending` | `Modules\IndustrialIot\Http\Controllers\CollectorController@pending` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_iot` |
| `GET|HEAD` | `/api/v1/iot/compliance/report` | `iot.compliance.report` | `Modules\IndustrialIot\Http\Controllers\ComplianceController@report` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_iot` |
| `GET|HEAD` | `/api/v1/iot/dictionary` | `iot.dictionary` | `Modules\IndustrialIot\Http\Controllers\ComplianceController@dictionary` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_iot` |
| `GET|HEAD` | `/api/v1/iot/gateways` | `iot.gateways.index` | `Modules\IndustrialIot\Http\Controllers\GatewayController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_iot` |
| `POST` | `/api/v1/iot/gateways` | `iot.gateways.store` | `Modules\IndustrialIot\Http\Controllers\GatewayController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_iot` |
| `POST` | `/api/v1/iot/gateways/validate-mappings` | `iot.gateways.validate-mappings` | `Modules\IndustrialIot\Http\Controllers\GatewayController@validateMappings` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_iot` |
| `POST` | `/api/v1/iot/gateways/{gateway}/dispatch-recipe` | `iot.gateways.dispatch-recipe` | `Modules\IndustrialIot\Http\Controllers\GatewayController@dispatchRecipe` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_iot` |
| `GET|HEAD` | `/api/v1/iot/gateways/{id}` | `iot.gateways.show` | `Modules\IndustrialIot\Http\Controllers\GatewayController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_iot` |
| `PUT` | `/api/v1/iot/gateways/{id}` | `iot.gateways.update` | `Modules\IndustrialIot\Http\Controllers\GatewayController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_iot` |
| `DELETE` | `/api/v1/iot/gateways/{id}` | `iot.gateways.destroy` | `Modules\IndustrialIot\Http\Controllers\GatewayController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_iot` |
| `GET|HEAD` | `/api/v1/iot/gateways/{id}/dispatches` | `iot.gateways.dispatches` | `Modules\IndustrialIot\Http\Controllers\GatewayController@dispatches` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_iot` |
| `GET|HEAD` | `/api/v1/iot/gateways/{id}/logs` | `iot.gateways.logs` | `Modules\IndustrialIot\Http\Controllers\GatewayController@logs` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_iot` |
| `POST` | `/api/v1/iot/gateways/{id}/test-connection` | `iot.gateways.test-connection` | `Modules\IndustrialIot\Http\Controllers\GatewayController@testConnection` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_iot` |
| `GET|HEAD` | `/api/v1/iot/lookups` | `iot.lookups` | `Modules\IndustrialIot\Http\Controllers\ComplianceController@lookups` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_iot` |
| `GET|HEAD` | `/api/v1/iot/stop-events` | `iot.stop-events.index` | `Modules\IndustrialIot\Http\Controllers\StopEventController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_iot` |
| `PATCH` | `/api/v1/iot/stop-events/{stopEvent}/reason` | `iot.stop-events.reason` | `Modules\IndustrialIot\Http\Controllers\StopEventController@reason` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_iot` |
| `POST` | `/api/v1/iot/telemetry/ingest` | `iot.telemetry.ingest` | `Modules\IndustrialIot\Http\Controllers\TelemetryController@ingest` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_iot` |
| `POST` | `/api/v1/iot/telemetry/ingest-batch` | `iot.telemetry.ingest-batch` | `Modules\IndustrialIot\Http\Controllers\TelemetryController@ingestBatch` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_iot` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/iot/analytics/downtime-pareto`

- **Route Name**: `iot.analytics.downtime-pareto`
- **Action**: `Modules\IndustrialIot\Http\Controllers\AnalyticsController@downtimePareto`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_iot`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IndustrialIot\Http\Requests\PeriodRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`
    - `work_center_id`: `['nullable', 'uuid']`
    - `work_order_id`: `['nullable', 'uuid']`
    - `shift_id`: `['nullable', 'uuid']`
    - `format`: `['nullable', 'in:json,csv,pdf']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($query->pareto($request->from(), $request->to(), $request->filter('work_center_id'), $request->filter('shift_id')), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/iot/analytics/energy-consumption`

- **Route Name**: `iot.analytics.energy-consumption`
- **Action**: `Modules\IndustrialIot\Http\Controllers\AnalyticsController@energyConsumption`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_iot`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IndustrialIot\Http\Requests\PeriodRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`
    - `work_center_id`: `['nullable', 'uuid']`
    - `work_order_id`: `['nullable', 'uuid']`
    - `shift_id`: `['nullable', 'uuid']`
    - `format`: `['nullable', 'in:json,csv,pdf']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(['period' => ['from' => $from->toIso8601String(), 'to' => $to->toIso8601String()], 'totals' => $query->totals($from, $to, $order, $center), 'work_orders' => $query->perWorkOrder($from, $to, $order, $center), 'load_trend' => $query->loadTrend($from, $to, $order, $center), 'baseline' => $query->baseline($from, $to, $center)], $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/iot/andon-board`

- **Route Name**: `iot.andon-board`
- **Action**: `Modules\IndustrialIot\Http\Controllers\AnalyticsController@andonBoard`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_iot`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($query->board(), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/iot/collector/downlinks/{id}/ack`

- **Route Name**: `iot.collector.ack`
- **Action**: `Modules\IndustrialIot\Http\Controllers\CollectorController@acknowledge`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_iot`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IndustrialIot\Http\Requests\CollectorRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `gateway_id`: `['nullable', 'uuid']`
    - `gateway_code`: `['nullable', 'string', 'max:60']`
    - `success`: `['sometimes', 'boolean']`
    - `machine_ack_payload`: `['sometimes', 'nullable', 'array']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\IndustrialIot\Http\Resources\DispatchResource`
  - `id`: `$this->id`
  - `gateway_id`: `$this->gateway_id`
  - `work_order_id`: `$this->work_order_id`
  - `work_order_phase_id`: `$this->work_order_phase_id`
  - `dispatched_by_user_id`: `$this->dispatched_by_user_id`
  - `part_program_code`: `$this->part_program_code`
  - `recipe_parameters`: `$this->recipe_parameters ?? []`
  - `target_quantity`: `(string) $this->target_quantity`
  - `protocol_used`: `$this->protocol_used->value`
  - `dispatch_status`: `$this->dispatch_status->value`
  - `machine_ack_payload`: `$this->machine_ack_payload`
  - `dispatched_at`: `$this->dispatched_at->toIso8601String()`
  - `acknowledged_at`: `$this->acknowledged_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/iot/collector/heartbeat`

- **Route Name**: `iot.collector.heartbeat`
- **Action**: `Modules\IndustrialIot\Http\Controllers\CollectorController@heartbeat`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_iot`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IndustrialIot\Http\Requests\CollectorRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `gateway_id`: `['nullable', 'uuid']`
    - `gateway_code`: `['nullable', 'string', 'max:60']`
    - `success`: `['sometimes', 'boolean']`
    - `machine_ack_payload`: `['sometimes', 'nullable', 'array']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(['gateway_id' => $gateway->id, 'heartbeat_status' => $gateway->heartbeat_status->value, 'last_heartbeat_at' => $gateway->last_heartbeat_at?->toIso8601String()], $this->message('heartbeat_recorded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/iot/collector/pending-downlinks`

- **Route Name**: `iot.collector.pending`
- **Action**: `Modules\IndustrialIot\Http\Controllers\CollectorController@pending`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_iot`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `gateway_id`
  - `limit` (default: `50`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\IndustrialIot\Http\Resources\CollectorCommandResource`
  - `id`: `$this->id`
  - `gateway_id`: `$this->gateway_id`
  - `protocol_used`: `$this->protocol_used->value`
  - `part_program_code`: `$this->part_program_code`
  - `command_payload`: `$this->command_payload`
  - `dispatched_at`: `$this->dispatched_at->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/iot/compliance/report`

- **Route Name**: `iot.compliance.report`
- **Action**: `Modules\IndustrialIot\Http\Controllers\ComplianceController@report`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_iot`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IndustrialIot\Http\Requests\PeriodRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`
    - `work_center_id`: `['nullable', 'uuid']`
    - `work_order_id`: `['nullable', 'uuid']`
    - `shift_id`: `['nullable', 'uuid']`
    - `format`: `['nullable', 'in:json,csv,pdf']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($report, $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `match ($format) => 'csv'`
  - Branch: `match ($format) => 'pdf'`
  - Branch: `match ($format) => default`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/iot/dictionary`

- **Route Name**: `iot.dictionary`
- **Action**: `Modules\IndustrialIot\Http\Controllers\ComplianceController@dictionary`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_iot`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($queries->dictionary(), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/iot/gateways`

- **Route Name**: `iot.gateways.index`
- **Action**: `Modules\IndustrialIot\Http\Controllers\GatewayController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_iot`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `search`
  - `protocol_type`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/iot/gateways`

- **Route Name**: `iot.gateways.store`
- **Action**: `Modules\IndustrialIot\Http\Controllers\GatewayController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_iot`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IndustrialIot\Http\Requests\GatewayRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$tenantId = (string) app(TenantContext::class)->getTenantId();
$current = $this->route('id');
return ['name' => ['required', 'string', 'max:255'], 'code' => ['required', 'string', 'max:60', 'regex:~^[A-Za-z0-9_.\-]+$~', Rule::unique('industrial_machine_iot_gateways', 'code')->where('tenant_id', $tenantId)->whereNull('deleted_at')->ignore(is_string($current) ? $current : null)], 'work_center_id' => ['nullable', 'uuid', $this->tenantExists('mfg_work_centers')], 'asset_id' => ['nullable', 'uuid'], 'protocol_type' => $this->protocolRule(), 'endpoint_url_or_topic' => ['required', 'string', 'max:500'], 'micro_stop_threshold_seconds' => ['required', 'integer', 'min:1', 'max:86400'], 'nominal_cycle_time_seconds' => ['required', 'numeric', 'min:0', 'max:999999'], 'kwh_unit_cost_rate' => ['required', 'numeric', 'min:0', 'max:9999'], 'is_active' => ['sometimes', 'boolean'], 'auth_config' => ['sometimes', 'nullable', 'array'], 'auth_config.username' => ['nullable', 'string', 'max:255'], 'auth_config.secret' => ['nullable', 'string', 'max:2000'], 'auth_config.certificate' => ['nullable', 'string', 'max:10000']] + $this->mappingRules();`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\IndustrialIot\Http\Resources\GatewayResource`
  - `id`: `$this->id`
  - `work_center_id`: `$this->work_center_id`
  - `work_center`: `$this->workCenter === null ? null : ['id' => $this->workCenter->id, 'code' => $this->workCenter->work_center_code, 'name' => $this->workCenter->name]`
  - `asset_id`: `$this->asset_id`
  - `name`: `$this->name`
  - `code`: `$this->code`
  - `protocol_type`: `$this->protocol_type->value`
  - `endpoint_url_or_topic`: `$this->endpoint_url_or_topic`
  - `node_mappings`: `$mappings`
  - `has_auth_config`: `$this->hasAuthConfig()`
  - `micro_stop_threshold_seconds`: `$this->micro_stop_threshold_seconds`
  - `nominal_cycle_time_seconds`: `(string) $this->nominal_cycle_time_seconds`
  - `kwh_unit_cost_rate`: `(string) $this->kwh_unit_cost_rate`
  - `heartbeat_status`: `$this->heartbeat_status->value`
  - `last_heartbeat_at`: `$this->last_heartbeat_at?->toIso8601String()`
  - `is_active`: `$this->is_active`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/iot/gateways/validate-mappings`

- **Route Name**: `iot.gateways.validate-mappings`
- **Action**: `Modules\IndustrialIot\Http\Controllers\GatewayController@validateMappings`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_iot`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IndustrialIot\Http\Requests\ValidateMappingsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `return ['protocol_type' => $this->protocolRule()] + $this->mappingRules();`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($service->validateMappings(ProtocolType::from((string) $request->validated('protocol_type')), $mappings), $this->message('mappings_validated'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/iot/gateways/{gateway}/dispatch-recipe`

- **Route Name**: `iot.gateways.dispatch-recipe`
- **Action**: `Modules\IndustrialIot\Http\Controllers\GatewayController@dispatchRecipe`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_iot`

#### Parametri di Route e Query String
- **Route Params**: `gateway`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IndustrialIot\Http\Requests\DispatchRecipeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `work_order_id`: `['required', 'uuid', $this->tenantExists('mfg_production_orders')]`
    - `work_order_phase_id`: `['nullable', 'uuid', $this->tenantExists('mfg_production_order_operations')]`
    - `part_program_code`: `['required', 'string', 'max:120']`
    - `target_quantity`: `['required', 'numeric', 'gt:0', 'max:999999999']`
    - `recipe_parameters`: `['nullable', 'array', 'max:200']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\IndustrialIot\Http\Resources\DispatchResource`
  - `id`: `$this->id`
  - `gateway_id`: `$this->gateway_id`
  - `work_order_id`: `$this->work_order_id`
  - `work_order_phase_id`: `$this->work_order_phase_id`
  - `dispatched_by_user_id`: `$this->dispatched_by_user_id`
  - `part_program_code`: `$this->part_program_code`
  - `recipe_parameters`: `$this->recipe_parameters ?? []`
  - `target_quantity`: `(string) $this->target_quantity`
  - `protocol_used`: `$this->protocol_used->value`
  - `dispatch_status`: `$this->dispatch_status->value`
  - `machine_ack_payload`: `$this->machine_ack_payload`
  - `dispatched_at`: `$this->dispatched_at->toIso8601String()`
  - `acknowledged_at`: `$this->acknowledged_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/iot/gateways/{id}`

- **Route Name**: `iot.gateways.show`
- **Action**: `Modules\IndustrialIot\Http\Controllers\GatewayController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_iot`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\IndustrialIot\Http\Resources\GatewayResource`
  - `id`: `$this->id`
  - `work_center_id`: `$this->work_center_id`
  - `work_center`: `$this->workCenter === null ? null : ['id' => $this->workCenter->id, 'code' => $this->workCenter->work_center_code, 'name' => $this->workCenter->name]`
  - `asset_id`: `$this->asset_id`
  - `name`: `$this->name`
  - `code`: `$this->code`
  - `protocol_type`: `$this->protocol_type->value`
  - `endpoint_url_or_topic`: `$this->endpoint_url_or_topic`
  - `node_mappings`: `$mappings`
  - `has_auth_config`: `$this->hasAuthConfig()`
  - `micro_stop_threshold_seconds`: `$this->micro_stop_threshold_seconds`
  - `nominal_cycle_time_seconds`: `(string) $this->nominal_cycle_time_seconds`
  - `kwh_unit_cost_rate`: `(string) $this->kwh_unit_cost_rate`
  - `heartbeat_status`: `$this->heartbeat_status->value`
  - `last_heartbeat_at`: `$this->last_heartbeat_at?->toIso8601String()`
  - `is_active`: `$this->is_active`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/iot/gateways/{id}`

- **Route Name**: `iot.gateways.update`
- **Action**: `Modules\IndustrialIot\Http\Controllers\GatewayController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_iot`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IndustrialIot\Http\Requests\GatewayRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$tenantId = (string) app(TenantContext::class)->getTenantId();
$current = $this->route('id');
return ['name' => ['required', 'string', 'max:255'], 'code' => ['required', 'string', 'max:60', 'regex:~^[A-Za-z0-9_.\-]+$~', Rule::unique('industrial_machine_iot_gateways', 'code')->where('tenant_id', $tenantId)->whereNull('deleted_at')->ignore(is_string($current) ? $current : null)], 'work_center_id' => ['nullable', 'uuid', $this->tenantExists('mfg_work_centers')], 'asset_id' => ['nullable', 'uuid'], 'protocol_type' => $this->protocolRule(), 'endpoint_url_or_topic' => ['required', 'string', 'max:500'], 'micro_stop_threshold_seconds' => ['required', 'integer', 'min:1', 'max:86400'], 'nominal_cycle_time_seconds' => ['required', 'numeric', 'min:0', 'max:999999'], 'kwh_unit_cost_rate' => ['required', 'numeric', 'min:0', 'max:9999'], 'is_active' => ['sometimes', 'boolean'], 'auth_config' => ['sometimes', 'nullable', 'array'], 'auth_config.username' => ['nullable', 'string', 'max:255'], 'auth_config.secret' => ['nullable', 'string', 'max:2000'], 'auth_config.certificate' => ['nullable', 'string', 'max:10000']] + $this->mappingRules();`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\IndustrialIot\Http\Resources\GatewayResource`
  - `id`: `$this->id`
  - `work_center_id`: `$this->work_center_id`
  - `work_center`: `$this->workCenter === null ? null : ['id' => $this->workCenter->id, 'code' => $this->workCenter->work_center_code, 'name' => $this->workCenter->name]`
  - `asset_id`: `$this->asset_id`
  - `name`: `$this->name`
  - `code`: `$this->code`
  - `protocol_type`: `$this->protocol_type->value`
  - `endpoint_url_or_topic`: `$this->endpoint_url_or_topic`
  - `node_mappings`: `$mappings`
  - `has_auth_config`: `$this->hasAuthConfig()`
  - `micro_stop_threshold_seconds`: `$this->micro_stop_threshold_seconds`
  - `nominal_cycle_time_seconds`: `(string) $this->nominal_cycle_time_seconds`
  - `kwh_unit_cost_rate`: `(string) $this->kwh_unit_cost_rate`
  - `heartbeat_status`: `$this->heartbeat_status->value`
  - `last_heartbeat_at`: `$this->last_heartbeat_at?->toIso8601String()`
  - `is_active`: `$this->is_active`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/iot/gateways/{id}`

- **Route Name**: `iot.gateways.destroy`
- **Action**: `Modules\IndustrialIot\Http\Controllers\GatewayController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_iot`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('gateway_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/iot/gateways/{id}/dispatches`

- **Route Name**: `iot.gateways.dispatches`
- **Action**: `Modules\IndustrialIot\Http\Controllers\GatewayController@dispatches`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_iot`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/iot/gateways/{id}/logs`

- **Route Name**: `iot.gateways.logs`
- **Action**: `Modules\IndustrialIot\Http\Controllers\GatewayController@logs`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_iot`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\IndustrialIot\Http\Resources\DispatchResource`
  - `id`: `$this->id`
  - `gateway_id`: `$this->gateway_id`
  - `work_order_id`: `$this->work_order_id`
  - `work_order_phase_id`: `$this->work_order_phase_id`
  - `dispatched_by_user_id`: `$this->dispatched_by_user_id`
  - `part_program_code`: `$this->part_program_code`
  - `recipe_parameters`: `$this->recipe_parameters ?? []`
  - `target_quantity`: `(string) $this->target_quantity`
  - `protocol_used`: `$this->protocol_used->value`
  - `dispatch_status`: `$this->dispatch_status->value`
  - `machine_ack_payload`: `$this->machine_ack_payload`
  - `dispatched_at`: `$this->dispatched_at->toIso8601String()`
  - `acknowledged_at`: `$this->acknowledged_at?->toIso8601String()`
- **JsonResource**: `Modules\IndustrialIot\Http\Resources\UplinkSampleResource`
  - `id`: `$this->id`
  - `recorded_at`: `$this->recorded_at->toIso8601String()`
  - `machine_status`: `$this->machine_status->value`
  - `good_parts_delta`: `(string) $this->good_parts_delta`
  - `scrap_parts_delta`: `(string) $this->scrap_parts_delta`
  - `instant_power_kw`: `$this->instant_power_kw === null ? null : (string) $this->instant_power_kw`
  - `energy_delta_kwh`: `(string) $this->energy_delta_kwh`
  - `alarm_code`: `$this->alarm_code`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/iot/gateways/{id}/test-connection`

- **Route Name**: `iot.gateways.test-connection`
- **Action**: `Modules\IndustrialIot\Http\Controllers\GatewayController@testConnection`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_iot`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($service->testConnection($id), $this->message('connection_tested'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/iot/lookups`

- **Route Name**: `iot.lookups`
- **Action**: `Modules\IndustrialIot\Http\Controllers\ComplianceController@lookups`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_iot`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($queries->lookups(), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/iot/stop-events`

- **Route Name**: `iot.stop-events.index`
- **Action**: `Modules\IndustrialIot\Http\Controllers\StopEventController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_iot`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PATCH /api/v1/iot/stop-events/{stopEvent}/reason`

- **Route Name**: `iot.stop-events.reason`
- **Action**: `Modules\IndustrialIot\Http\Controllers\StopEventController@reason`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_iot`

#### Parametri di Route e Query String
- **Route Params**: `stopEvent`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IndustrialIot\Http\Requests\StopReasonRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `operator_reason_code`: `$this->reasonRule()`
    - `operator_notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\IndustrialIot\Http\Resources\StopEventResource`
  - `id`: `$this->id`
  - `gateway_id`: `$this->gateway_id`
  - `gateway_name`: `$this->gateway?->name`
  - `work_center_id`: `$this->work_center_id`
  - `work_order_id`: `$this->work_order_id`
  - `started_at`: `$this->started_at->toIso8601String()`
  - `ended_at`: `$this->ended_at?->toIso8601String()`
  - `duration_seconds`: `$this->ended_at === null ? max($this->duration_seconds, (int) $this->started_at->diffInSeconds(now(), true)) : $this->duration_seconds`
  - `is_micro_stop`: `$this->is_micro_stop`
  - `stop_category`: `$this->stop_category->value`
  - `operator_reason_code`: `$this->operator_reason_code`
  - `operator_notes`: `$this->operator_notes`
  - `requires_operator_reason`: `$this->requires_operator_reason`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/iot/telemetry/ingest`

- **Route Name**: `iot.telemetry.ingest`
- **Action**: `Modules\IndustrialIot\Http\Controllers\TelemetryController@ingest`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_iot`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IndustrialIot\Http\Requests\IngestTelemetryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$gateway = ['gateway_id' => ['required_without:gateway_code', 'nullable', 'uuid'], 'gateway_code' => ['required_without:gateway_id', 'nullable', 'string', 'max:60']];
if (!$this->isBatch()) {
    return $gateway + self::SAMPLE_RULES;
}
$rules = $gateway + ['samples' => ['required', 'array', 'min:1', 'max:5000']];
foreach (self::SAMPLE_RULES as $field => $rule) {
    $rules['samples.*.' . $field] = $rule;
}
return $rules;`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/iot/telemetry/ingest-batch`

- **Route Name**: `iot.telemetry.ingest-batch`
- **Action**: `Modules\IndustrialIot\Http\Controllers\TelemetryController@ingestBatch`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_iot`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IndustrialIot\Http\Requests\IngestTelemetryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$gateway = ['gateway_id' => ['required_without:gateway_code', 'nullable', 'uuid'], 'gateway_code' => ['required_without:gateway_id', 'nullable', 'string', 'max:60']];
if (!$this->isBatch()) {
    return $gateway + self::SAMPLE_RULES;
}
$rules = $gateway + ['samples' => ['required', 'array', 'min:1', 'max:5000']];
foreach (self::SAMPLE_RULES as $field => $rule) {
    $rules['samples.*.' . $field] = $rule;
}
return $rules;`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

