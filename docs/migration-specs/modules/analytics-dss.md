# Modulo: ANALYTICS DSS

Totale endpoint: **9**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `POST` | `/api/v1/analytics/dss/admin/consolidate` | `analytics.dss.admin.consolidate` | `Modules\AnalyticsDss\Presentation\Http\Controllers\DssAdminController@consolidate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bi_dss_admin` |
| `GET|HEAD` | `/api/v1/analytics/dss/admin/reconciliation` | `analytics.dss.admin.reconciliation` | `Modules\AnalyticsDss\Presentation\Http\Controllers\DssAdminController@reconciliation` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bi_dss_admin` |
| `GET|HEAD` | `/api/v1/analytics/dss/drill-down` | `analytics.dss.drill-down` | `Modules\AnalyticsDss\Presentation\Http\Controllers\ExecutiveDssController@drillDown` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bi_dss` |
| `POST` | `/api/v1/analytics/dss/export-board-pack` | `analytics.dss.export-board-pack` | `Modules\AnalyticsDss\Presentation\Http\Controllers\ExecutiveDssController@exportBoardPack` | `api, Illuminate\Routing\Middleware\ThrottleRequests:20,1, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bi_dss_export` |
| `GET|HEAD` | `/api/v1/analytics/dss/legal-entities` | `analytics.dss.legal-entities` | `Modules\AnalyticsDss\Presentation\Http\Controllers\DssAdminController@legalEntities` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bi_dss` |
| `GET|HEAD` | `/api/v1/analytics/dss/overview` | `analytics.dss.overview` | `Modules\AnalyticsDss\Presentation\Http\Controllers\ExecutiveDssController@overview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bi_dss` |
| `GET|HEAD` | `/api/v1/analytics/dss/profitability-matrix` | `analytics.dss.profitability-matrix` | `Modules\AnalyticsDss\Presentation\Http\Controllers\ExecutiveDssController@profitabilityMatrix` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bi_dss` |
| `POST` | `/api/v1/analytics/dss/simulate` | `analytics.dss.simulate` | `Modules\AnalyticsDss\Presentation\Http\Controllers\ExecutiveDssController@simulate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bi_dss_simulate` |
| `GET|HEAD` | `/api/v1/analytics/dss/variance-bridge` | `analytics.dss.variance-bridge` | `Modules\AnalyticsDss\Presentation\Http\Controllers\ExecutiveDssController@varianceBridge` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bi_dss` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `POST /api/v1/analytics/dss/admin/consolidate`

- **Route Name**: `analytics.dss.admin.consolidate`
- **Action**: `Modules\AnalyticsDss\Presentation\Http\Controllers\DssAdminController@consolidate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bi_dss_admin`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['documents_projected' => $documents, 'reconciliation' => $reconciler->reconcile($this->tenantId())], 'Data mart consolidated', Response::HTTP_OK)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/analytics/dss/admin/reconciliation`

- **Route Name**: `analytics.dss.admin.reconciliation`
- **Action**: `Modules\AnalyticsDss\Presentation\Http\Controllers\DssAdminController@reconciliation`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bi_dss_admin`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($reconciler->reconcile($this->tenantId()))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/analytics/dss/drill-down`

- **Route Name**: `analytics.dss.drill-down`
- **Action**: `Modules\AnalyticsDss\Presentation\Http\Controllers\ExecutiveDssController@drillDown`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bi_dss`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AnalyticsDss\Presentation\Http\Requests\DrillDownRequest`
  - **Regole**:
    - `metric`: `['required', Rule::in(GetDssDrillDownHandler::Metrics)]`
    - `entity_type`: `['nullable', 'required_with:entity_id', Rule::in(GetDssDrillDownHandler::EntityTypes)]`
    - `entity_id`: `['nullable', 'required_with:entity_type', 'uuid']`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'between:1,200']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($handler->handle(new GetDssDrillDownQuery($request->toFilter($this->tenantId()), (string) $data['metric'], $data['entity_type'] ?? null, $data['entity_id'] ?? null, (int) ($data['page'] ?? 1), (int) ($data['per_page'] ?? 50))))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/analytics/dss/export-board-pack`

- **Route Name**: `analytics.dss.export-board-pack`
- **Action**: `Modules\AnalyticsDss\Presentation\Http\Controllers\ExecutiveDssController@exportBoardPack`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:20,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bi_dss_export`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AnalyticsDss\Presentation\Http\Requests\ExportBoardPackRequest`
  - **Regole**:
    - `format`: `['nullable', Rule::in(['pdf', 'xlsx'])]`
    - `locale`: `['nullable', Rule::in(['it-CH', 'de-CH', 'fr-CH', 'en', 'it-IT'])]`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/analytics/dss/legal-entities`

- **Route Name**: `analytics.dss.legal-entities`
- **Action**: `Modules\AnalyticsDss\Presentation\Http\Controllers\DssAdminController@legalEntities`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bi_dss`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($reader->legalEntities($this->tenantId()))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/analytics/dss/overview`

- **Route Name**: `analytics.dss.overview`
- **Action**: `Modules\AnalyticsDss\Presentation\Http\Controllers\ExecutiveDssController@overview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bi_dss`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AnalyticsDss\Presentation\Http\Requests\DssFilterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `legal_entity_ids`: `['nullable', 'array', 'max:50']`
    - `legal_entity_ids.*`: `['uuid', Rule::exists('companies', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')]`
    - `cost_center_ids`: `['nullable', 'array', 'max:200']`
    - `cost_center_ids.*`: `['uuid', Rule::exists('cost_centers', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')]`
    - `currency`: `['nullable', Rule::in(['CHF', 'EUR'])]`
    - `period_preset`: `['nullable', Rule::in(DssFilter::Presets)]`
    - `date_from`: `['nullable', 'date_format:Y-m-d', 'required_if:period_preset,CUSTOM']`
    - `date_to`: `['nullable', 'date_format:Y-m-d', 'required_if:period_preset,CUSTOM', 'after_or_equal:date_from']`
    - `comparison_baseline`: `['nullable', Rule::in(DssFilter::Baselines)]`
    - `as_of`: `['nullable', 'date_format:Y-m-d']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($handler->handle(new GetExecutiveDssOverviewQuery($request->toFilter($this->tenantId()))))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/analytics/dss/profitability-matrix`

- **Route Name**: `analytics.dss.profitability-matrix`
- **Action**: `Modules\AnalyticsDss\Presentation\Http\Controllers\ExecutiveDssController@profitabilityMatrix`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bi_dss`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AnalyticsDss\Presentation\Http\Requests\ProfitabilityMatrixRequest`
  - **Regole**:
    - `dimension`: `['nullable', Rule::in(GetProfitabilityMatrixHandler::Dimensions)]`
    - `limit`: `['nullable', 'integer', 'between:1,500']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($handler->handle(new GetProfitabilityMatrixQuery($request->toFilter($this->tenantId()), (string) ($data['dimension'] ?? 'customer'), (int) ($data['limit'] ?? 500))))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/analytics/dss/simulate`

- **Route Name**: `analytics.dss.simulate`
- **Action**: `Modules\AnalyticsDss\Presentation\Http\Controllers\ExecutiveDssController@simulate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bi_dss_simulate`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AnalyticsDss\Presentation\Http\Requests\SimulateScenarioRequest`
  - **Regole**:
    - `scenario`: `['required', 'array']`
    - `scenario.price_pct`: `['nullable', 'numeric', 'between:-100,500']`
    - `scenario.cogs_pct`: `['nullable', 'numeric', 'between:-100,500']`
    - `scenario.opex_pct`: `['nullable', 'numeric', 'between:-100,500']`
    - `scenario.dso_days_delta`: `['nullable', 'numeric', 'between:-365,365']`
    - `scenario.fx_shift_pct`: `['nullable', 'numeric', 'between:-50,50']`
    - `scenario.fte_delta`: `['nullable', 'numeric', 'between:-1000,1000']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($handler->handle(new SimulateStrategicScenarioQuery($request->toFilter($this->tenantId()), array_map('floatval', $data['scenario']))))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/analytics/dss/variance-bridge`

- **Route Name**: `analytics.dss.variance-bridge`
- **Action**: `Modules\AnalyticsDss\Presentation\Http\Controllers\ExecutiveDssController@varianceBridge`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bi_dss`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AnalyticsDss\Presentation\Http\Requests\DssFilterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `legal_entity_ids`: `['nullable', 'array', 'max:50']`
    - `legal_entity_ids.*`: `['uuid', Rule::exists('companies', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')]`
    - `cost_center_ids`: `['nullable', 'array', 'max:200']`
    - `cost_center_ids.*`: `['uuid', Rule::exists('cost_centers', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')]`
    - `currency`: `['nullable', Rule::in(['CHF', 'EUR'])]`
    - `period_preset`: `['nullable', Rule::in(DssFilter::Presets)]`
    - `date_from`: `['nullable', 'date_format:Y-m-d', 'required_if:period_preset,CUSTOM']`
    - `date_to`: `['nullable', 'date_format:Y-m-d', 'required_if:period_preset,CUSTOM', 'after_or_equal:date_from']`
    - `comparison_baseline`: `['nullable', Rule::in(DssFilter::Baselines)]`
    - `as_of`: `['nullable', 'date_format:Y-m-d']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($handler->handle(new GetVarianceBridgeQuery($request->toFilter($this->tenantId()))))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

