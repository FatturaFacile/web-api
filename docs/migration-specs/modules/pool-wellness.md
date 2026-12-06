# Modulo: POOL WELLNESS

Totale endpoint: **35**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `PUT` | `/api/v1/verticals/pool-wellness/assets/{id}` | `pool-wellness.assets.update` | `Modules\PoolWellness\Http\Controllers\AssetController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pool_wellness` |
| `DELETE` | `/api/v1/verticals/pool-wellness/assets/{id}` | `pool-wellness.assets.destroy` | `Modules\PoolWellness\Http\Controllers\AssetController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pool_wellness` |
| `GET|HEAD` | `/api/v1/verticals/pool-wellness/billing/pending-lines` | `pool-wellness.billing.pending-lines` | `Modules\PoolWellness\Http\Controllers\DashboardController@pendingLines` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pool_wellness` |
| `POST` | `/api/v1/verticals/pool-wellness/campaigns` | `pool-wellness.campaigns.store` | `Modules\PoolWellness\Http\Controllers\CampaignController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pool_wellness` |
| `POST` | `/api/v1/verticals/pool-wellness/campaigns/preview` | `pool-wellness.campaigns.preview` | `Modules\PoolWellness\Http\Controllers\CampaignController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pool_wellness` |
| `POST` | `/api/v1/verticals/pool-wellness/chemistry/evaluate` | `pool-wellness.chemistry.evaluate` | `Modules\PoolWellness\Http\Controllers\ChemistryController@evaluate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pool_wellness` |
| `POST` | `/api/v1/verticals/pool-wellness/chemistry/ingest` | `pool-wellness.chemistry.ingest` | `Modules\PoolWellness\Http\Controllers\ChemistryController@ingest` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pool_wellness` |
| `GET|HEAD` | `/api/v1/verticals/pool-wellness/chemistry/logs` | `pool-wellness.chemistry.logs.index` | `Modules\PoolWellness\Http\Controllers\ChemistryController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pool_wellness` |
| `POST` | `/api/v1/verticals/pool-wellness/chemistry/logs` | `pool-wellness.chemistry.logs.store` | `Modules\PoolWellness\Http\Controllers\ChemistryController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pool_wellness` |
| `GET|HEAD` | `/api/v1/verticals/pool-wellness/contracts` | `pool-wellness.contracts.index` | `Modules\PoolWellness\Http\Controllers\ContractController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pool_wellness` |
| `POST` | `/api/v1/verticals/pool-wellness/contracts` | `pool-wellness.contracts.store` | `Modules\PoolWellness\Http\Controllers\ContractController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pool_wellness` |
| `GET|HEAD` | `/api/v1/verticals/pool-wellness/contracts/{id}` | `pool-wellness.contracts.show` | `Modules\PoolWellness\Http\Controllers\ContractController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pool_wellness` |
| `PUT` | `/api/v1/verticals/pool-wellness/contracts/{id}` | `pool-wellness.contracts.update` | `Modules\PoolWellness\Http\Controllers\ContractController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pool_wellness` |
| `GET|HEAD` | `/api/v1/verticals/pool-wellness/dashboard` | `pool-wellness.dashboard` | `Modules\PoolWellness\Http\Controllers\DashboardController@dashboard` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pool_wellness` |
| `GET|HEAD` | `/api/v1/verticals/pool-wellness/dictionary` | `pool-wellness.dictionary` | `Modules\PoolWellness\Http\Controllers\DictionaryController@dictionary` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pool_wellness` |
| `GET|HEAD` | `/api/v1/verticals/pool-wellness/dosing-rules` | `pool-wellness.dosing-rules.index` | `Modules\PoolWellness\Http\Controllers\ContractController@rules` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pool_wellness` |
| `POST` | `/api/v1/verticals/pool-wellness/dosing-rules` | `pool-wellness.dosing-rules.store` | `Modules\PoolWellness\Http\Controllers\ContractController@storeRule` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pool_wellness` |
| `PUT` | `/api/v1/verticals/pool-wellness/dosing-rules/{id}` | `pool-wellness.dosing-rules.update` | `Modules\PoolWellness\Http\Controllers\ContractController@updateRule` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pool_wellness` |
| `GET|HEAD` | `/api/v1/verticals/pool-wellness/installations` | `pool-wellness.installations.index` | `Modules\PoolWellness\Http\Controllers\InstallationController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pool_wellness` |
| `POST` | `/api/v1/verticals/pool-wellness/installations` | `pool-wellness.installations.store` | `Modules\PoolWellness\Http\Controllers\InstallationController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pool_wellness` |
| `GET|HEAD` | `/api/v1/verticals/pool-wellness/installations/{id}` | `pool-wellness.installations.show` | `Modules\PoolWellness\Http\Controllers\InstallationController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pool_wellness` |
| `PUT` | `/api/v1/verticals/pool-wellness/installations/{id}` | `pool-wellness.installations.update` | `Modules\PoolWellness\Http\Controllers\InstallationController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pool_wellness` |
| `DELETE` | `/api/v1/verticals/pool-wellness/installations/{id}` | `pool-wellness.installations.destroy` | `Modules\PoolWellness\Http\Controllers\InstallationController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pool_wellness` |
| `GET|HEAD` | `/api/v1/verticals/pool-wellness/installations/{id}/assets` | `pool-wellness.assets.index` | `Modules\PoolWellness\Http\Controllers\InstallationController@assets` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pool_wellness` |
| `POST` | `/api/v1/verticals/pool-wellness/installations/{id}/assets` | `pool-wellness.assets.store` | `Modules\PoolWellness\Http\Controllers\InstallationController@storeAsset` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pool_wellness` |
| `GET|HEAD` | `/api/v1/verticals/pool-wellness/register` | `pool-wellness.register.index` | `Modules\PoolWellness\Http\Controllers\RegisterController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pool_wellness` |
| `POST` | `/api/v1/verticals/pool-wellness/register/entries` | `pool-wellness.register.entries.store` | `Modules\PoolWellness\Http\Controllers\RegisterController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pool_wellness` |
| `GET|HEAD` | `/api/v1/verticals/pool-wellness/register/export` | `pool-wellness.register.export` | `Modules\PoolWellness\Http\Controllers\RegisterController@export` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pool_wellness` |
| `GET|HEAD` | `/api/v1/verticals/pool-wellness/routes/weekly` | `pool-wellness.routes.weekly` | `Modules\PoolWellness\Http\Controllers\CampaignController@weekly` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pool_wellness` |
| `GET|HEAD` | `/api/v1/verticals/pool-wellness/visits` | `pool-wellness.visits.index` | `Modules\PoolWellness\Http\Controllers\VisitController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pool_wellness` |
| `GET|HEAD` | `/api/v1/verticals/pool-wellness/visits/{id}` | `pool-wellness.visits.show` | `Modules\PoolWellness\Http\Controllers\VisitController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pool_wellness` |
| `PATCH` | `/api/v1/verticals/pool-wellness/visits/{id}` | `pool-wellness.visits.update` | `Modules\PoolWellness\Http\Controllers\VisitController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pool_wellness` |
| `POST` | `/api/v1/verticals/pool-wellness/visits/{id}/complete` | `pool-wellness.visits.complete` | `Modules\PoolWellness\Http\Controllers\VisitController@complete` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pool_wellness` |
| `GET|HEAD` | `/api/v1/verticals/pool-wellness/visits/{id}/report` | `pool-wellness.visits.report` | `Modules\PoolWellness\Http\Controllers\VisitController@report` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pool_wellness` |
| `GET|HEAD` | `/api/v1/verticals/pool-wellness/visits/{id}/report/print` | `pool-wellness.visits.report.print` | `Modules\PoolWellness\Http\Controllers\VisitController@print` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pool_wellness` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `PUT /api/v1/verticals/pool-wellness/assets/{id}`

- **Route Name**: `pool-wellness.assets.update`
- **Action**: `Modules\PoolWellness\Http\Controllers\AssetController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pool_wellness`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PoolWellness\Http\Requests\SaveAssetRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `asset_type`: `['required', Rule::enum(AssetType::class)]`
    - `name`: `['required', 'string', 'max:160']`
    - `manufacturer`: `['nullable', 'string', 'max:120']`
    - `model`: `['nullable', 'string', 'max:120']`
    - `serial_number`: `['nullable', 'string', 'max:80']`
    - `installed_on`: `['nullable', 'date']`
    - `warranty_expires_on`: `['nullable', 'date', 'after_or_equal:installed_on']`
    - `maintenance_interval_months`: `['nullable', 'integer', 'between:1,240']`
    - `next_maintenance_due`: `['nullable', 'date']`
    - `replacement_interval_months`: `['nullable', 'integer', 'between:1,600']`
    - `replacement_due_on`: `['nullable', 'date']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\PoolWellness\Http\Resources\AssetResource`
  - `id`: `$this->id`
  - `installation_id`: `$this->installation_id`
  - `asset_type`: `$this->asset_type->value`
  - `name`: `$this->name`
  - `manufacturer`: `$this->manufacturer`
  - `model`: `$this->model`
  - `serial_number`: `$this->serial_number`
  - `installed_on`: `$this->installed_on?->toDateString()`
  - `warranty_expires_on`: `$this->warranty_expires_on?->toDateString()`
  - `maintenance_interval_months`: `$this->maintenance_interval_months`
  - `next_maintenance_due`: `$this->next_maintenance_due?->toDateString()`
  - `replacement_interval_months`: `$this->replacement_interval_months`
  - `replacement_due_on`: `$this->replacement_due_on?->toDateString()`
  - `notes`: `$this->notes`
  - `warranty_active`: `$this->warranty_expires_on !== null && $this->warranty_expires_on->copy()->endOfDay()->isFuture()`
  - `maintenance_overdue`: `$this->next_maintenance_due !== null && $this->next_maintenance_due->copy()->endOfDay()->isPast()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/verticals/pool-wellness/assets/{id}`

- **Route Name**: `pool-wellness.assets.destroy`
- **Action**: `Modules\PoolWellness\Http\Controllers\AssetController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pool_wellness`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('asset_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/verticals/pool-wellness/billing/pending-lines`

- **Route Name**: `pool-wellness.billing.pending-lines`
- **Action**: `Modules\PoolWellness\Http\Controllers\DashboardController@pendingLines`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pool_wellness`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($queries->pendingLines(), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/verticals/pool-wellness/campaigns`

- **Route Name**: `pool-wellness.campaigns.store`
- **Action**: `Modules\PoolWellness\Http\Controllers\CampaignController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pool_wellness`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PoolWellness\Http\Requests\CampaignRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `campaign_type`: `['required', Rule::enum(CampaignType::class)]`
    - `from`: `['required', 'date']`
    - `to`: `['required', 'date', 'after_or_equal:from']`
    - `zones`: `['nullable', 'array', 'max:200']`
    - `zones.*`: `['string', 'max:80']`
    - `postal_codes`: `['nullable', 'array', 'max:500']`
    - `postal_codes.*`: `['string', 'max:12']`
    - `technician_ids`: `['nullable', 'array', 'max:100']`
    - `technician_ids.*`: `['uuid']`
    - `crew_label`: `['nullable', 'string', 'max:60']`
    - `contract_tiers`: `['nullable', 'array', 'max:3']`
    - `contract_tiers.*`: `[Rule::enum(ContractTier::class)]`
    - `assign_technician_id`: `['nullable', 'uuid']`
    - `assign_crew_label`: `['nullable', 'string', 'max:60']`

#### Response Schema (Status: 201, 401, 403, 422)
- **Inline Response**: `createdResponse($action->execute($this->command($request)), $this->message('campaign_created'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/verticals/pool-wellness/campaigns/preview`

- **Route Name**: `pool-wellness.campaigns.preview`
- **Action**: `Modules\PoolWellness\Http\Controllers\CampaignController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pool_wellness`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PoolWellness\Http\Requests\CampaignRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `campaign_type`: `['required', Rule::enum(CampaignType::class)]`
    - `from`: `['required', 'date']`
    - `to`: `['required', 'date', 'after_or_equal:from']`
    - `zones`: `['nullable', 'array', 'max:200']`
    - `zones.*`: `['string', 'max:80']`
    - `postal_codes`: `['nullable', 'array', 'max:500']`
    - `postal_codes.*`: `['string', 'max:12']`
    - `technician_ids`: `['nullable', 'array', 'max:100']`
    - `technician_ids.*`: `['uuid']`
    - `crew_label`: `['nullable', 'string', 'max:60']`
    - `contract_tiers`: `['nullable', 'array', 'max:3']`
    - `contract_tiers.*`: `[Rule::enum(ContractTier::class)]`
    - `assign_technician_id`: `['nullable', 'uuid']`
    - `assign_crew_label`: `['nullable', 'string', 'max:60']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($action->preview($this->command($request)), $this->message('campaign_previewed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/verticals/pool-wellness/chemistry/evaluate`

- **Route Name**: `pool-wellness.chemistry.evaluate`
- **Action**: `Modules\PoolWellness\Http\Controllers\ChemistryController@evaluate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pool_wellness`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PoolWellness\Http\Requests\EvaluateWaterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `return $this->evaluationRules();`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($action->execute(new EvaluateWaterChemistryCommand($data['installation_id'] ?? null, isset($data['volume_cubic_meters']) ? (float) $data['volume_cubic_meters'] : null, $data['standard_profile'] ?? null, $data['disinfection_system'] ?? null, (array) $data['readings'], array_values((array) ($data['treatments'] ?? [])))), $this->message('evaluated'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/verticals/pool-wellness/chemistry/ingest`

- **Route Name**: `pool-wellness.chemistry.ingest`
- **Action**: `Modules\PoolWellness\Http\Controllers\ChemistryController@ingest`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pool_wellness`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PoolWellness\Http\Requests\IngestPhotometerRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `installation_id`: `['required', 'uuid', $this->inTenant('pool_installations')]`
    - `device`: `['required', Rule::in((array) config('pool_wellness.ingestion.devices'))]`
    - `device_id`: `['nullable', 'string', 'max:80']`
    - `payload`: `['required', 'array']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\PoolWellness\Http\Resources\ChemistryLogResource`
  - `id`: `$this->id`
  - `installation_id`: `$this->installation_id`
  - `installation_name`: `$this->relationLoaded('installation') ? $this->installation->name : null`
  - `visit_id`: `$this->visit_id`
  - `logged_at`: `$this->logged_at->toIso8601String()`
  - `source`: `$this->source->value`
  - `device_id`: `$this->device_id`
  - `notes`: `$this->notes`
  - `readings`: `$this->readings()`
  - `lsi`: `$this->lsi_value === null ? null : ['value' => (float) $this->lsi_value, 'ph_saturation' => (float) $this->ph_saturation, 'state' => $this->lsi_state?->value, 'factors' => $this->evaluation['lsi']['factors'] ?? null]`
  - `compliance_status`: `$this->compliance_status?->value`
  - `evaluation`: `$this->withEvaluation ? $this->evaluation : null`
  - `operator_name`: `$this->operatorName`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/verticals/pool-wellness/chemistry/logs`

- **Route Name**: `pool-wellness.chemistry.logs.index`
- **Action**: `Modules\PoolWellness\Http\Controllers\ChemistryController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pool_wellness`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\PoolWellness\Http\Resources\ChemistryLogResource`
  - `id`: `$this->id`
  - `installation_id`: `$this->installation_id`
  - `installation_name`: `$this->relationLoaded('installation') ? $this->installation->name : null`
  - `visit_id`: `$this->visit_id`
  - `logged_at`: `$this->logged_at->toIso8601String()`
  - `source`: `$this->source->value`
  - `device_id`: `$this->device_id`
  - `notes`: `$this->notes`
  - `readings`: `$this->readings()`
  - `lsi`: `$this->lsi_value === null ? null : ['value' => (float) $this->lsi_value, 'ph_saturation' => (float) $this->ph_saturation, 'state' => $this->lsi_state?->value, 'factors' => $this->evaluation['lsi']['factors'] ?? null]`
  - `compliance_status`: `$this->compliance_status?->value`
  - `evaluation`: `$this->withEvaluation ? $this->evaluation : null`
  - `operator_name`: `$this->operatorName`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/verticals/pool-wellness/chemistry/logs`

- **Route Name**: `pool-wellness.chemistry.logs.store`
- **Action**: `Modules\PoolWellness\Http\Controllers\ChemistryController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pool_wellness`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PoolWellness\Http\Requests\LogWaterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `return array_merge($this->evaluationRules(), ['installation_id' => ['required', 'uuid', $this->inTenant('pool_installations')], 'visit_id' => ['nullable', 'uuid', $this->inTenant('pool_service_visits')], 'logged_at' => ['nullable', 'date'], 'source' => ['required', Rule::enum(ReadingSource::class)], 'device_id' => ['nullable', 'string', 'max:80'], 'notes' => ['nullable', 'string', 'max:2000']]);`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\PoolWellness\Http\Resources\ChemistryLogResource`
  - `id`: `$this->id`
  - `installation_id`: `$this->installation_id`
  - `installation_name`: `$this->relationLoaded('installation') ? $this->installation->name : null`
  - `visit_id`: `$this->visit_id`
  - `logged_at`: `$this->logged_at->toIso8601String()`
  - `source`: `$this->source->value`
  - `device_id`: `$this->device_id`
  - `notes`: `$this->notes`
  - `readings`: `$this->readings()`
  - `lsi`: `$this->lsi_value === null ? null : ['value' => (float) $this->lsi_value, 'ph_saturation' => (float) $this->ph_saturation, 'state' => $this->lsi_state?->value, 'factors' => $this->evaluation['lsi']['factors'] ?? null]`
  - `compliance_status`: `$this->compliance_status?->value`
  - `evaluation`: `$this->withEvaluation ? $this->evaluation : null`
  - `operator_name`: `$this->operatorName`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/verticals/pool-wellness/contracts`

- **Route Name**: `pool-wellness.contracts.index`
- **Action**: `Modules\PoolWellness\Http\Controllers\ContractController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pool_wellness`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\PoolWellness\Http\Resources\ContractResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `installation_id`: `$this->installation_id`
  - `installation_name`: `$this->relationLoaded('installation') ? $this->installation->name : null`
  - `customer_id`: `$this->customer_id`
  - `contract_type`: `$this->contract_type->value`
  - `contract_tier`: `$this->contract_tier->value`
  - `status`: `$this->status->value`
  - `season_year`: `$this->season_year`
  - `starts_on`: `$this->starts_on->toDateString()`
  - `ends_on`: `$this->ends_on->toDateString()`
  - `price_net`: `(float) $this->price_net`
  - `vat_rate`: `(float) $this->vat_rate`
  - `currency`: `$this->currency`
  - `includes_opening`: `$this->includes_opening`
  - `includes_winterizing`: `$this->includes_winterizing`
  - `weekly_visits_count`: `$this->weekly_visits_count`
  - `visit_frequency`: `$this->visit_frequency->value`
  - `shock_treatments_included`: `$this->shock_treatments_included`
  - `chemicals_included`: `$this->chemicals_included`
  - `bills_extra_consumables`: `$this->bills_extra_consumables`
  - `notes`: `$this->notes`
  - `visits_planned`: `(int) ($this->visits_planned_count ?? 0)`
  - `visits_completed`: `(int) ($this->visits_completed_count ?? 0)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/verticals/pool-wellness/contracts`

- **Route Name**: `pool-wellness.contracts.store`
- **Action**: `Modules\PoolWellness\Http\Controllers\ContractController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pool_wellness`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PoolWellness\Http\Requests\SaveContractRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `installation_id`: `['required', 'uuid', $this->inTenant('pool_installations')]`
    - `customer_id`: `['nullable', 'uuid', $this->inTenant('contacts')]`
    - `contract_type`: `['required', Rule::enum(ContractType::class)]`
    - `contract_tier`: `['required', Rule::enum(ContractTier::class)]`
    - `status`: `['required', Rule::enum(ContractStatus::class)]`
    - `season_year`: `['required', 'integer', 'between:2000,2100']`
    - `starts_on`: `['required', 'date']`
    - `ends_on`: `['required', 'date', 'after_or_equal:starts_on']`
    - `price_net`: `['required', 'numeric', 'min:0', 'max:99999999']`
    - `vat_rate`: `['nullable', 'numeric', 'between:0,100']`
    - `currency`: `['nullable', Rule::in(['EUR', 'CHF'])]`
    - `includes_opening`: `['nullable', 'boolean']`
    - `includes_winterizing`: `['nullable', 'boolean']`
    - `weekly_visits_count`: `['nullable', 'integer', 'between:0,200']`
    - `visit_frequency`: `['nullable', Rule::enum(VisitFrequency::class)]`
    - `shock_treatments_included`: `['nullable', 'integer', 'between:0,50']`
    - `chemicals_included`: `['nullable', 'boolean']`
    - `bills_extra_consumables`: `['nullable', 'boolean']`
    - `notes`: `['nullable', 'string', 'max:4000']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\PoolWellness\Http\Resources\ContractResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `installation_id`: `$this->installation_id`
  - `installation_name`: `$this->relationLoaded('installation') ? $this->installation->name : null`
  - `customer_id`: `$this->customer_id`
  - `contract_type`: `$this->contract_type->value`
  - `contract_tier`: `$this->contract_tier->value`
  - `status`: `$this->status->value`
  - `season_year`: `$this->season_year`
  - `starts_on`: `$this->starts_on->toDateString()`
  - `ends_on`: `$this->ends_on->toDateString()`
  - `price_net`: `(float) $this->price_net`
  - `vat_rate`: `(float) $this->vat_rate`
  - `currency`: `$this->currency`
  - `includes_opening`: `$this->includes_opening`
  - `includes_winterizing`: `$this->includes_winterizing`
  - `weekly_visits_count`: `$this->weekly_visits_count`
  - `visit_frequency`: `$this->visit_frequency->value`
  - `shock_treatments_included`: `$this->shock_treatments_included`
  - `chemicals_included`: `$this->chemicals_included`
  - `bills_extra_consumables`: `$this->bills_extra_consumables`
  - `notes`: `$this->notes`
  - `visits_planned`: `(int) ($this->visits_planned_count ?? 0)`
  - `visits_completed`: `(int) ($this->visits_completed_count ?? 0)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/verticals/pool-wellness/contracts/{id}`

- **Route Name**: `pool-wellness.contracts.show`
- **Action**: `Modules\PoolWellness\Http\Controllers\ContractController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pool_wellness`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\PoolWellness\Http\Resources\ContractResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `installation_id`: `$this->installation_id`
  - `installation_name`: `$this->relationLoaded('installation') ? $this->installation->name : null`
  - `customer_id`: `$this->customer_id`
  - `contract_type`: `$this->contract_type->value`
  - `contract_tier`: `$this->contract_tier->value`
  - `status`: `$this->status->value`
  - `season_year`: `$this->season_year`
  - `starts_on`: `$this->starts_on->toDateString()`
  - `ends_on`: `$this->ends_on->toDateString()`
  - `price_net`: `(float) $this->price_net`
  - `vat_rate`: `(float) $this->vat_rate`
  - `currency`: `$this->currency`
  - `includes_opening`: `$this->includes_opening`
  - `includes_winterizing`: `$this->includes_winterizing`
  - `weekly_visits_count`: `$this->weekly_visits_count`
  - `visit_frequency`: `$this->visit_frequency->value`
  - `shock_treatments_included`: `$this->shock_treatments_included`
  - `chemicals_included`: `$this->chemicals_included`
  - `bills_extra_consumables`: `$this->bills_extra_consumables`
  - `notes`: `$this->notes`
  - `visits_planned`: `(int) ($this->visits_planned_count ?? 0)`
  - `visits_completed`: `(int) ($this->visits_completed_count ?? 0)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/verticals/pool-wellness/contracts/{id}`

- **Route Name**: `pool-wellness.contracts.update`
- **Action**: `Modules\PoolWellness\Http\Controllers\ContractController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pool_wellness`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PoolWellness\Http\Requests\SaveContractRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `installation_id`: `['required', 'uuid', $this->inTenant('pool_installations')]`
    - `customer_id`: `['nullable', 'uuid', $this->inTenant('contacts')]`
    - `contract_type`: `['required', Rule::enum(ContractType::class)]`
    - `contract_tier`: `['required', Rule::enum(ContractTier::class)]`
    - `status`: `['required', Rule::enum(ContractStatus::class)]`
    - `season_year`: `['required', 'integer', 'between:2000,2100']`
    - `starts_on`: `['required', 'date']`
    - `ends_on`: `['required', 'date', 'after_or_equal:starts_on']`
    - `price_net`: `['required', 'numeric', 'min:0', 'max:99999999']`
    - `vat_rate`: `['nullable', 'numeric', 'between:0,100']`
    - `currency`: `['nullable', Rule::in(['EUR', 'CHF'])]`
    - `includes_opening`: `['nullable', 'boolean']`
    - `includes_winterizing`: `['nullable', 'boolean']`
    - `weekly_visits_count`: `['nullable', 'integer', 'between:0,200']`
    - `visit_frequency`: `['nullable', Rule::enum(VisitFrequency::class)]`
    - `shock_treatments_included`: `['nullable', 'integer', 'between:0,50']`
    - `chemicals_included`: `['nullable', 'boolean']`
    - `bills_extra_consumables`: `['nullable', 'boolean']`
    - `notes`: `['nullable', 'string', 'max:4000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\PoolWellness\Http\Resources\ContractResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `installation_id`: `$this->installation_id`
  - `installation_name`: `$this->relationLoaded('installation') ? $this->installation->name : null`
  - `customer_id`: `$this->customer_id`
  - `contract_type`: `$this->contract_type->value`
  - `contract_tier`: `$this->contract_tier->value`
  - `status`: `$this->status->value`
  - `season_year`: `$this->season_year`
  - `starts_on`: `$this->starts_on->toDateString()`
  - `ends_on`: `$this->ends_on->toDateString()`
  - `price_net`: `(float) $this->price_net`
  - `vat_rate`: `(float) $this->vat_rate`
  - `currency`: `$this->currency`
  - `includes_opening`: `$this->includes_opening`
  - `includes_winterizing`: `$this->includes_winterizing`
  - `weekly_visits_count`: `$this->weekly_visits_count`
  - `visit_frequency`: `$this->visit_frequency->value`
  - `shock_treatments_included`: `$this->shock_treatments_included`
  - `chemicals_included`: `$this->chemicals_included`
  - `bills_extra_consumables`: `$this->bills_extra_consumables`
  - `notes`: `$this->notes`
  - `visits_planned`: `(int) ($this->visits_planned_count ?? 0)`
  - `visits_completed`: `(int) ($this->visits_completed_count ?? 0)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/verticals/pool-wellness/dashboard`

- **Route Name**: `pool-wellness.dashboard`
- **Action**: `Modules\PoolWellness\Http\Controllers\DashboardController@dashboard`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pool_wellness`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($queries->summary(), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/verticals/pool-wellness/dictionary`

- **Route Name**: `pool-wellness.dictionary`
- **Action**: `Modules\PoolWellness\Http\Controllers\DictionaryController@dictionary`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pool_wellness`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['locale' => $texts->locale(), 'texts' => $texts->all(), 'catalogs' => $catalog->catalogs()], $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/verticals/pool-wellness/dosing-rules`

- **Route Name**: `pool-wellness.dosing-rules.index`
- **Action**: `Modules\PoolWellness\Http\Controllers\ContractController@rules`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pool_wellness`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\PoolWellness\Http\Resources\DosingRuleResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `chemical_code`: `$this->chemical_code->value`
  - `product_id`: `$this->product_id`
  - `product_name`: `$this->product_name`
  - `concentration_percent`: `(float) $this->concentration_percent`
  - `target`: `$this->target->value`
  - `calculation_mode`: `$this->calculation_mode->value`
  - `amount_per_m3`: `(float) $this->amount_per_m3`
  - `per_delta`: `(float) $this->per_delta`
  - `unit`: `$this->unit`
  - `priority`: `$this->priority`
  - `is_active`: `$this->is_active`
  - `is_global`: `$this->tenant_id === null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/verticals/pool-wellness/dosing-rules`

- **Route Name**: `pool-wellness.dosing-rules.store`
- **Action**: `Modules\PoolWellness\Http\Controllers\ContractController@storeRule`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pool_wellness`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PoolWellness\Http\Requests\SaveDosingRuleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `['required', 'string', 'max:60', 'regex:/^[A-Z0-9_]+$/', Rule::unique('pool_chemical_dosing_rules', 'code')->where('tenant_id', $this->tenantId())->ignore($this->route('id'))]`
    - `chemical_code`: `['required', Rule::enum(ChemicalCode::class)]`
    - `product_id`: `['nullable', 'uuid', $this->inTenant('products')]`
    - `product_name`: `['nullable', 'string', 'max:160']`
    - `concentration_percent`: `['required', 'numeric', 'gt:0', 'max:100']`
    - `target`: `['required', Rule::enum(DosingTarget::class)]`
    - `calculation_mode`: `['required', Rule::enum(CalculationMode::class)]`
    - `amount_per_m3`: `['required', 'numeric', 'min:0', 'max:100000']`
    - `per_delta`: `['required', 'numeric', 'gt:0', 'max:1000']`
    - `unit`: `['required', Rule::in(['G', 'ML'])]`
    - `priority`: `['nullable', 'integer', 'between:1,9999']`
    - `is_active`: `['nullable', 'boolean']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\PoolWellness\Http\Resources\DosingRuleResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `chemical_code`: `$this->chemical_code->value`
  - `product_id`: `$this->product_id`
  - `product_name`: `$this->product_name`
  - `concentration_percent`: `(float) $this->concentration_percent`
  - `target`: `$this->target->value`
  - `calculation_mode`: `$this->calculation_mode->value`
  - `amount_per_m3`: `(float) $this->amount_per_m3`
  - `per_delta`: `(float) $this->per_delta`
  - `unit`: `$this->unit`
  - `priority`: `$this->priority`
  - `is_active`: `$this->is_active`
  - `is_global`: `$this->tenant_id === null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `PUT /api/v1/verticals/pool-wellness/dosing-rules/{id}`

- **Route Name**: `pool-wellness.dosing-rules.update`
- **Action**: `Modules\PoolWellness\Http\Controllers\ContractController@updateRule`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pool_wellness`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PoolWellness\Http\Requests\SaveDosingRuleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `['required', 'string', 'max:60', 'regex:/^[A-Z0-9_]+$/', Rule::unique('pool_chemical_dosing_rules', 'code')->where('tenant_id', $this->tenantId())->ignore($this->route('id'))]`
    - `chemical_code`: `['required', Rule::enum(ChemicalCode::class)]`
    - `product_id`: `['nullable', 'uuid', $this->inTenant('products')]`
    - `product_name`: `['nullable', 'string', 'max:160']`
    - `concentration_percent`: `['required', 'numeric', 'gt:0', 'max:100']`
    - `target`: `['required', Rule::enum(DosingTarget::class)]`
    - `calculation_mode`: `['required', Rule::enum(CalculationMode::class)]`
    - `amount_per_m3`: `['required', 'numeric', 'min:0', 'max:100000']`
    - `per_delta`: `['required', 'numeric', 'gt:0', 'max:1000']`
    - `unit`: `['required', Rule::in(['G', 'ML'])]`
    - `priority`: `['nullable', 'integer', 'between:1,9999']`
    - `is_active`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\PoolWellness\Http\Resources\DosingRuleResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `chemical_code`: `$this->chemical_code->value`
  - `product_id`: `$this->product_id`
  - `product_name`: `$this->product_name`
  - `concentration_percent`: `(float) $this->concentration_percent`
  - `target`: `$this->target->value`
  - `calculation_mode`: `$this->calculation_mode->value`
  - `amount_per_m3`: `(float) $this->amount_per_m3`
  - `per_delta`: `(float) $this->per_delta`
  - `unit`: `$this->unit`
  - `priority`: `$this->priority`
  - `is_active`: `$this->is_active`
  - `is_global`: `$this->tenant_id === null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/verticals/pool-wellness/installations`

- **Route Name**: `pool-wellness.installations.index`
- **Action**: `Modules\PoolWellness\Http\Controllers\InstallationController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pool_wellness`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\PoolWellness\Http\Resources\InstallationResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `installation_type`: `$this->installation_type->value`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `$this->relationLoaded('customer') ? ContactName::of($this->customer) : null`
  - `address_line`: `$this->address_line`
  - `postal_code`: `$this->postal_code`
  - `municipality`: `$this->municipality`
  - `province_or_canton`: `$this->province_or_canton`
  - `country`: `$this->country`
  - `zone`: `$this->zone`
  - `latitude`: `$float($this->latitude)`
  - `longitude`: `$float($this->longitude)`
  - `default_technician_id`: `$this->default_technician_id`
  - `crew_label`: `$this->crew_label`
  - `volume_cubic_meters`: `(float) $this->volume_cubic_meters`
  - `surface_square_meters`: `$float($this->surface_square_meters)`
  - `min_depth_m`: `$float($this->min_depth_m)`
  - `max_depth_m`: `$float($this->max_depth_m)`
  - `target_water_temperature_celsius`: `$float($this->target_water_temperature_celsius)`
  - `lining_type`: `$this->lining_type?->value`
  - `circulation_type`: `$this->circulation_type?->value`
  - `spa_features`: `$this->spa_features ?? []`
  - `filter_diameter_mm`: `$this->filter_diameter_mm`
  - `filter_media`: `$this->filter_media?->value`
  - `filter_media_replacement_due`: `$this->filter_media_replacement_due?->toDateString()`
  - `pump_flow_rate_m3h`: `$float($this->pump_flow_rate_m3h)`
  - `turnover_hours`: `$this->turnoverHours()`
  - `disinfection_system`: `$this->disinfection_system?->value`
  - `has_heat_pump`: `$this->has_heat_pump`
  - `has_winter_cover`: `$this->has_winter_cover`
  - `has_dosing_control_unit`: `$this->has_dosing_control_unit`
  - `dosing_controller_metadata`: `$this->dosing_controller_metadata`
  - `standard_profile`: `$this->standard_profile->value`
  - `is_active`: `$this->is_active`
  - `notes`: `$this->notes`
  - `assets_count`: `(int) ($this->assets_count ?? 0)`
  - `last_log`: `$log === null ? null : ['logged_at' => $log->logged_at->toIso8601String(), 'compliance_status' => $log->compliance_status?->value, 'lsi_state' => $log->lsi_state?->value]`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/verticals/pool-wellness/installations`

- **Route Name**: `pool-wellness.installations.store`
- **Action**: `Modules\PoolWellness\Http\Controllers\InstallationController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pool_wellness`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PoolWellness\Http\Requests\SaveInstallationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `['nullable', 'string', 'max:40', Rule::unique('pool_installations', 'code')->where('tenant_id', $this->tenantId())->ignore($this->route('id'))]`
    - `name`: `['required', 'string', 'max:160']`
    - `installation_type`: `['required', Rule::enum(InstallationType::class)]`
    - `customer_id`: `['nullable', 'uuid', $this->inTenant('contacts')]`
    - `address_line`: `['nullable', 'string', 'max:200']`
    - `postal_code`: `['nullable', 'string', 'max:12']`
    - `municipality`: `['nullable', 'string', 'max:120']`
    - `province_or_canton`: `['nullable', 'string', 'max:60']`
    - `country`: `['required', Rule::in(['IT', 'CH'])]`
    - `zone`: `['nullable', 'string', 'max:80']`
    - `latitude`: `['nullable', 'numeric', 'between:-90,90']`
    - `longitude`: `['nullable', 'numeric', 'between:-180,180']`
    - `default_technician_id`: `['nullable', 'uuid']`
    - `crew_label`: `['nullable', 'string', 'max:60']`
    - `volume_cubic_meters`: `['required', 'numeric', 'gt:0', 'max:9999999']`
    - `surface_square_meters`: `['nullable', 'numeric', 'gt:0', 'max:9999999']`
    - `min_depth_m`: `['nullable', 'numeric', 'min:0', 'max:99']`
    - `max_depth_m`: `['nullable', 'numeric', 'min:0', 'max:99', 'gte:min_depth_m']`
    - `target_water_temperature_celsius`: `['nullable', 'numeric', 'between:0,60']`
    - `lining_type`: `['nullable', Rule::enum(LiningType::class)]`
    - `circulation_type`: `['nullable', Rule::enum(CirculationType::class)]`
    - `spa_features`: `['nullable', 'array']`
    - `spa_features.*`: `[Rule::enum(SpaFeature::class)]`
    - `filter_diameter_mm`: `['nullable', 'integer', 'between:1,5000']`
    - `filter_media`: `['nullable', Rule::enum(FilterMedia::class)]`
    - `filter_media_replacement_due`: `['nullable', 'date']`
    - `pump_flow_rate_m3h`: `['nullable', 'numeric', 'gt:0', 'max:99999']`
    - `disinfection_system`: `['nullable', Rule::enum(DisinfectionSystem::class)]`
    - `has_heat_pump`: `['nullable', 'boolean']`
    - `has_winter_cover`: `['nullable', 'boolean']`
    - `has_dosing_control_unit`: `['nullable', 'boolean']`
    - `dosing_controller_metadata`: `['nullable', 'array']`
    - `dosing_controller_metadata.controller_model`: `['nullable', 'string', 'max:120']`
    - `dosing_controller_metadata.redox_probe`: `['nullable', 'string', 'max:120']`
    - `dosing_controller_metadata.ph_probe`: `['nullable', 'string', 'max:120']`
    - `dosing_controller_metadata.amperometric_probe`: `['nullable', 'string', 'max:120']`
    - `dosing_controller_metadata.telemetry_endpoint`: `['nullable', 'string', 'max:255']`
    - `standard_profile`: `['required', Rule::enum(StandardProfile::class)]`
    - `is_active`: `['nullable', 'boolean']`
    - `notes`: `['nullable', 'string', 'max:4000']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\PoolWellness\Http\Resources\InstallationResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `installation_type`: `$this->installation_type->value`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `$this->relationLoaded('customer') ? ContactName::of($this->customer) : null`
  - `address_line`: `$this->address_line`
  - `postal_code`: `$this->postal_code`
  - `municipality`: `$this->municipality`
  - `province_or_canton`: `$this->province_or_canton`
  - `country`: `$this->country`
  - `zone`: `$this->zone`
  - `latitude`: `$float($this->latitude)`
  - `longitude`: `$float($this->longitude)`
  - `default_technician_id`: `$this->default_technician_id`
  - `crew_label`: `$this->crew_label`
  - `volume_cubic_meters`: `(float) $this->volume_cubic_meters`
  - `surface_square_meters`: `$float($this->surface_square_meters)`
  - `min_depth_m`: `$float($this->min_depth_m)`
  - `max_depth_m`: `$float($this->max_depth_m)`
  - `target_water_temperature_celsius`: `$float($this->target_water_temperature_celsius)`
  - `lining_type`: `$this->lining_type?->value`
  - `circulation_type`: `$this->circulation_type?->value`
  - `spa_features`: `$this->spa_features ?? []`
  - `filter_diameter_mm`: `$this->filter_diameter_mm`
  - `filter_media`: `$this->filter_media?->value`
  - `filter_media_replacement_due`: `$this->filter_media_replacement_due?->toDateString()`
  - `pump_flow_rate_m3h`: `$float($this->pump_flow_rate_m3h)`
  - `turnover_hours`: `$this->turnoverHours()`
  - `disinfection_system`: `$this->disinfection_system?->value`
  - `has_heat_pump`: `$this->has_heat_pump`
  - `has_winter_cover`: `$this->has_winter_cover`
  - `has_dosing_control_unit`: `$this->has_dosing_control_unit`
  - `dosing_controller_metadata`: `$this->dosing_controller_metadata`
  - `standard_profile`: `$this->standard_profile->value`
  - `is_active`: `$this->is_active`
  - `notes`: `$this->notes`
  - `assets_count`: `(int) ($this->assets_count ?? 0)`
  - `last_log`: `$log === null ? null : ['logged_at' => $log->logged_at->toIso8601String(), 'compliance_status' => $log->compliance_status?->value, 'lsi_state' => $log->lsi_state?->value]`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/verticals/pool-wellness/installations/{id}`

- **Route Name**: `pool-wellness.installations.show`
- **Action**: `Modules\PoolWellness\Http\Controllers\InstallationController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pool_wellness`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\PoolWellness\Http\Resources\InstallationResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `installation_type`: `$this->installation_type->value`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `$this->relationLoaded('customer') ? ContactName::of($this->customer) : null`
  - `address_line`: `$this->address_line`
  - `postal_code`: `$this->postal_code`
  - `municipality`: `$this->municipality`
  - `province_or_canton`: `$this->province_or_canton`
  - `country`: `$this->country`
  - `zone`: `$this->zone`
  - `latitude`: `$float($this->latitude)`
  - `longitude`: `$float($this->longitude)`
  - `default_technician_id`: `$this->default_technician_id`
  - `crew_label`: `$this->crew_label`
  - `volume_cubic_meters`: `(float) $this->volume_cubic_meters`
  - `surface_square_meters`: `$float($this->surface_square_meters)`
  - `min_depth_m`: `$float($this->min_depth_m)`
  - `max_depth_m`: `$float($this->max_depth_m)`
  - `target_water_temperature_celsius`: `$float($this->target_water_temperature_celsius)`
  - `lining_type`: `$this->lining_type?->value`
  - `circulation_type`: `$this->circulation_type?->value`
  - `spa_features`: `$this->spa_features ?? []`
  - `filter_diameter_mm`: `$this->filter_diameter_mm`
  - `filter_media`: `$this->filter_media?->value`
  - `filter_media_replacement_due`: `$this->filter_media_replacement_due?->toDateString()`
  - `pump_flow_rate_m3h`: `$float($this->pump_flow_rate_m3h)`
  - `turnover_hours`: `$this->turnoverHours()`
  - `disinfection_system`: `$this->disinfection_system?->value`
  - `has_heat_pump`: `$this->has_heat_pump`
  - `has_winter_cover`: `$this->has_winter_cover`
  - `has_dosing_control_unit`: `$this->has_dosing_control_unit`
  - `dosing_controller_metadata`: `$this->dosing_controller_metadata`
  - `standard_profile`: `$this->standard_profile->value`
  - `is_active`: `$this->is_active`
  - `notes`: `$this->notes`
  - `assets_count`: `(int) ($this->assets_count ?? 0)`
  - `last_log`: `$log === null ? null : ['logged_at' => $log->logged_at->toIso8601String(), 'compliance_status' => $log->compliance_status?->value, 'lsi_state' => $log->lsi_state?->value]`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/verticals/pool-wellness/installations/{id}`

- **Route Name**: `pool-wellness.installations.update`
- **Action**: `Modules\PoolWellness\Http\Controllers\InstallationController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pool_wellness`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PoolWellness\Http\Requests\SaveInstallationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `['nullable', 'string', 'max:40', Rule::unique('pool_installations', 'code')->where('tenant_id', $this->tenantId())->ignore($this->route('id'))]`
    - `name`: `['required', 'string', 'max:160']`
    - `installation_type`: `['required', Rule::enum(InstallationType::class)]`
    - `customer_id`: `['nullable', 'uuid', $this->inTenant('contacts')]`
    - `address_line`: `['nullable', 'string', 'max:200']`
    - `postal_code`: `['nullable', 'string', 'max:12']`
    - `municipality`: `['nullable', 'string', 'max:120']`
    - `province_or_canton`: `['nullable', 'string', 'max:60']`
    - `country`: `['required', Rule::in(['IT', 'CH'])]`
    - `zone`: `['nullable', 'string', 'max:80']`
    - `latitude`: `['nullable', 'numeric', 'between:-90,90']`
    - `longitude`: `['nullable', 'numeric', 'between:-180,180']`
    - `default_technician_id`: `['nullable', 'uuid']`
    - `crew_label`: `['nullable', 'string', 'max:60']`
    - `volume_cubic_meters`: `['required', 'numeric', 'gt:0', 'max:9999999']`
    - `surface_square_meters`: `['nullable', 'numeric', 'gt:0', 'max:9999999']`
    - `min_depth_m`: `['nullable', 'numeric', 'min:0', 'max:99']`
    - `max_depth_m`: `['nullable', 'numeric', 'min:0', 'max:99', 'gte:min_depth_m']`
    - `target_water_temperature_celsius`: `['nullable', 'numeric', 'between:0,60']`
    - `lining_type`: `['nullable', Rule::enum(LiningType::class)]`
    - `circulation_type`: `['nullable', Rule::enum(CirculationType::class)]`
    - `spa_features`: `['nullable', 'array']`
    - `spa_features.*`: `[Rule::enum(SpaFeature::class)]`
    - `filter_diameter_mm`: `['nullable', 'integer', 'between:1,5000']`
    - `filter_media`: `['nullable', Rule::enum(FilterMedia::class)]`
    - `filter_media_replacement_due`: `['nullable', 'date']`
    - `pump_flow_rate_m3h`: `['nullable', 'numeric', 'gt:0', 'max:99999']`
    - `disinfection_system`: `['nullable', Rule::enum(DisinfectionSystem::class)]`
    - `has_heat_pump`: `['nullable', 'boolean']`
    - `has_winter_cover`: `['nullable', 'boolean']`
    - `has_dosing_control_unit`: `['nullable', 'boolean']`
    - `dosing_controller_metadata`: `['nullable', 'array']`
    - `dosing_controller_metadata.controller_model`: `['nullable', 'string', 'max:120']`
    - `dosing_controller_metadata.redox_probe`: `['nullable', 'string', 'max:120']`
    - `dosing_controller_metadata.ph_probe`: `['nullable', 'string', 'max:120']`
    - `dosing_controller_metadata.amperometric_probe`: `['nullable', 'string', 'max:120']`
    - `dosing_controller_metadata.telemetry_endpoint`: `['nullable', 'string', 'max:255']`
    - `standard_profile`: `['required', Rule::enum(StandardProfile::class)]`
    - `is_active`: `['nullable', 'boolean']`
    - `notes`: `['nullable', 'string', 'max:4000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\PoolWellness\Http\Resources\InstallationResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `installation_type`: `$this->installation_type->value`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `$this->relationLoaded('customer') ? ContactName::of($this->customer) : null`
  - `address_line`: `$this->address_line`
  - `postal_code`: `$this->postal_code`
  - `municipality`: `$this->municipality`
  - `province_or_canton`: `$this->province_or_canton`
  - `country`: `$this->country`
  - `zone`: `$this->zone`
  - `latitude`: `$float($this->latitude)`
  - `longitude`: `$float($this->longitude)`
  - `default_technician_id`: `$this->default_technician_id`
  - `crew_label`: `$this->crew_label`
  - `volume_cubic_meters`: `(float) $this->volume_cubic_meters`
  - `surface_square_meters`: `$float($this->surface_square_meters)`
  - `min_depth_m`: `$float($this->min_depth_m)`
  - `max_depth_m`: `$float($this->max_depth_m)`
  - `target_water_temperature_celsius`: `$float($this->target_water_temperature_celsius)`
  - `lining_type`: `$this->lining_type?->value`
  - `circulation_type`: `$this->circulation_type?->value`
  - `spa_features`: `$this->spa_features ?? []`
  - `filter_diameter_mm`: `$this->filter_diameter_mm`
  - `filter_media`: `$this->filter_media?->value`
  - `filter_media_replacement_due`: `$this->filter_media_replacement_due?->toDateString()`
  - `pump_flow_rate_m3h`: `$float($this->pump_flow_rate_m3h)`
  - `turnover_hours`: `$this->turnoverHours()`
  - `disinfection_system`: `$this->disinfection_system?->value`
  - `has_heat_pump`: `$this->has_heat_pump`
  - `has_winter_cover`: `$this->has_winter_cover`
  - `has_dosing_control_unit`: `$this->has_dosing_control_unit`
  - `dosing_controller_metadata`: `$this->dosing_controller_metadata`
  - `standard_profile`: `$this->standard_profile->value`
  - `is_active`: `$this->is_active`
  - `notes`: `$this->notes`
  - `assets_count`: `(int) ($this->assets_count ?? 0)`
  - `last_log`: `$log === null ? null : ['logged_at' => $log->logged_at->toIso8601String(), 'compliance_status' => $log->compliance_status?->value, 'lsi_state' => $log->lsi_state?->value]`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/verticals/pool-wellness/installations/{id}`

- **Route Name**: `pool-wellness.installations.destroy`
- **Action**: `Modules\PoolWellness\Http\Controllers\InstallationController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pool_wellness`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('installation_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/verticals/pool-wellness/installations/{id}/assets`

- **Route Name**: `pool-wellness.assets.index`
- **Action**: `Modules\PoolWellness\Http\Controllers\InstallationController@assets`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pool_wellness`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\PoolWellness\Http\Resources\AssetResource`
  - `id`: `$this->id`
  - `installation_id`: `$this->installation_id`
  - `asset_type`: `$this->asset_type->value`
  - `name`: `$this->name`
  - `manufacturer`: `$this->manufacturer`
  - `model`: `$this->model`
  - `serial_number`: `$this->serial_number`
  - `installed_on`: `$this->installed_on?->toDateString()`
  - `warranty_expires_on`: `$this->warranty_expires_on?->toDateString()`
  - `maintenance_interval_months`: `$this->maintenance_interval_months`
  - `next_maintenance_due`: `$this->next_maintenance_due?->toDateString()`
  - `replacement_interval_months`: `$this->replacement_interval_months`
  - `replacement_due_on`: `$this->replacement_due_on?->toDateString()`
  - `notes`: `$this->notes`
  - `warranty_active`: `$this->warranty_expires_on !== null && $this->warranty_expires_on->copy()->endOfDay()->isFuture()`
  - `maintenance_overdue`: `$this->next_maintenance_due !== null && $this->next_maintenance_due->copy()->endOfDay()->isPast()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/verticals/pool-wellness/installations/{id}/assets`

- **Route Name**: `pool-wellness.assets.store`
- **Action**: `Modules\PoolWellness\Http\Controllers\InstallationController@storeAsset`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pool_wellness`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PoolWellness\Http\Requests\SaveAssetRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `asset_type`: `['required', Rule::enum(AssetType::class)]`
    - `name`: `['required', 'string', 'max:160']`
    - `manufacturer`: `['nullable', 'string', 'max:120']`
    - `model`: `['nullable', 'string', 'max:120']`
    - `serial_number`: `['nullable', 'string', 'max:80']`
    - `installed_on`: `['nullable', 'date']`
    - `warranty_expires_on`: `['nullable', 'date', 'after_or_equal:installed_on']`
    - `maintenance_interval_months`: `['nullable', 'integer', 'between:1,240']`
    - `next_maintenance_due`: `['nullable', 'date']`
    - `replacement_interval_months`: `['nullable', 'integer', 'between:1,600']`
    - `replacement_due_on`: `['nullable', 'date']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\PoolWellness\Http\Resources\AssetResource`
  - `id`: `$this->id`
  - `installation_id`: `$this->installation_id`
  - `asset_type`: `$this->asset_type->value`
  - `name`: `$this->name`
  - `manufacturer`: `$this->manufacturer`
  - `model`: `$this->model`
  - `serial_number`: `$this->serial_number`
  - `installed_on`: `$this->installed_on?->toDateString()`
  - `warranty_expires_on`: `$this->warranty_expires_on?->toDateString()`
  - `maintenance_interval_months`: `$this->maintenance_interval_months`
  - `next_maintenance_due`: `$this->next_maintenance_due?->toDateString()`
  - `replacement_interval_months`: `$this->replacement_interval_months`
  - `replacement_due_on`: `$this->replacement_due_on?->toDateString()`
  - `notes`: `$this->notes`
  - `warranty_active`: `$this->warranty_expires_on !== null && $this->warranty_expires_on->copy()->endOfDay()->isFuture()`
  - `maintenance_overdue`: `$this->next_maintenance_due !== null && $this->next_maintenance_due->copy()->endOfDay()->isPast()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/verticals/pool-wellness/register`

- **Route Name**: `pool-wellness.register.index`
- **Action**: `Modules\PoolWellness\Http\Controllers\RegisterController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pool_wellness`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['summary' => $register['summary'], 'entries' => $register['entries']], $this->message('listed'), 200, ['current_page' => $page, 'per_page' => $perPage, 'total' => $register['total'], 'last_page' => max(1, (int) ceil($register['total'] / $perPage))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/verticals/pool-wellness/register/entries`

- **Route Name**: `pool-wellness.register.entries.store`
- **Action**: `Modules\PoolWellness\Http\Controllers\RegisterController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pool_wellness`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PoolWellness\Http\Requests\RegisterEntryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `installation_id`: `['required', 'uuid', $this->inTenant('pool_installations')]`
    - `entry_type`: `['required', Rule::enum(RegisterEntryType::class)->except([RegisterEntryType::WATER_TEST])]`
    - `recorded_at`: `['required', 'date']`
    - `quantity_m3`: `['nullable', 'required_if:entry_type,' . RegisterEntryType::WATER_MAKEUP->value, 'numeric', 'gt:0', 'max:100000']`
    - `notes`: `['nullable', 'string', 'max:2000']`
    - `corrective_action_code`: `['nullable', Rule::enum(CorrectiveAction::class)]`

#### Response Schema (Status: 201, 401, 403, 422)
- **Inline Response**: `createdResponse($row, $this->message('entry_saved'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/verticals/pool-wellness/register/export`

- **Route Name**: `pool-wellness.register.export`
- **Action**: `Modules\PoolWellness\Http\Controllers\RegisterController@export`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pool_wellness`

#### Parametri di Route e Query String
- **Route Params**: nessuno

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

### `GET|HEAD /api/v1/verticals/pool-wellness/routes/weekly`

- **Route Name**: `pool-wellness.routes.weekly`
- **Action**: `Modules\PoolWellness\Http\Controllers\CampaignController@weekly`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pool_wellness`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `week_start`
  - `technician_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\PoolWellness\Http\Resources\VisitResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `installation_id`: `$this->installation_id`
  - `installation_name`: `$installation?->name`
  - `zone`: `$installation?->zone`
  - `municipality`: `$installation?->municipality`
  - `postal_code`: `$installation?->postal_code`
  - `contract_id`: `$this->contract_id`
  - `visit_type`: `$this->visit_type->value`
  - `status`: `$this->status->value`
  - `scheduled_date`: `$this->scheduled_date->toDateString()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `technician_id`: `$this->technician_id`
  - `technician_name`: `$this->technician_id === null ? null : $this->technicians[$this->technician_id] ?? null`
  - `crew_label`: `$this->crew_label`
  - `checklist`: `$this->checklist ?? []`
  - `technician_notes`: `$this->technician_notes`
  - `backwash_performed`: `$this->backwash_performed`
  - `water_makeup_m3`: `$this->water_makeup_m3 === null ? null : (float) $this->water_makeup_m3`
  - `photos`: `$this->photos ?? []`
  - `consumables`: `$this->relationLoaded('consumables') ? ConsumableResource::collection($this->consumables)->resolve() : []`
  - `chemistry_log`: `$log === null ? null : (new ChemistryLogResource($log, true))->resolve()`
  - **Nested Resource `Modules\PoolWellness\Http\Resources\ConsumableResource`**:
    - `id`: `$this->id`
    - `description`: `$this->description`
    - `chemical_code`: `$this->chemical_code?->value`
    - `product_id`: `$this->product_id`
    - `quantity`: `(float) $this->quantity`
    - `unit`: `$this->unit`
    - `unit_price`: `(float) $this->unit_price`
    - `total_net`: `(float) $this->total_net`
    - `from_van_stock`: `$this->from_van_stock`
    - `billing_status`: `$this->billing_status->value`
  - **Nested Resource `Modules\PoolWellness\Http\Resources\ChemistryLogResource`**:
    - `id`: `$this->id`
    - `installation_id`: `$this->installation_id`
    - `installation_name`: `$this->relationLoaded('installation') ? $this->installation->name : null`
    - `visit_id`: `$this->visit_id`
    - `logged_at`: `$this->logged_at->toIso8601String()`
    - `source`: `$this->source->value`
    - `device_id`: `$this->device_id`
    - `notes`: `$this->notes`
    - `readings`: `$this->readings()`
    - `lsi`: `$this->lsi_value === null ? null : ['value' => (float) $this->lsi_value, 'ph_saturation' => (float) $this->ph_saturation, 'state' => $this->lsi_state?->value, 'factors' => $this->evaluation['lsi']['factors'] ?? null]`
    - `compliance_status`: `$this->compliance_status?->value`
    - `evaluation`: `$this->withEvaluation ? $this->evaluation : null`
    - `operator_name`: `$this->operatorName`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/verticals/pool-wellness/visits`

- **Route Name**: `pool-wellness.visits.index`
- **Action**: `Modules\PoolWellness\Http\Controllers\VisitController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pool_wellness`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\PoolWellness\Http\Resources\VisitResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `installation_id`: `$this->installation_id`
  - `installation_name`: `$installation?->name`
  - `zone`: `$installation?->zone`
  - `municipality`: `$installation?->municipality`
  - `postal_code`: `$installation?->postal_code`
  - `contract_id`: `$this->contract_id`
  - `visit_type`: `$this->visit_type->value`
  - `status`: `$this->status->value`
  - `scheduled_date`: `$this->scheduled_date->toDateString()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `technician_id`: `$this->technician_id`
  - `technician_name`: `$this->technician_id === null ? null : $this->technicians[$this->technician_id] ?? null`
  - `crew_label`: `$this->crew_label`
  - `checklist`: `$this->checklist ?? []`
  - `technician_notes`: `$this->technician_notes`
  - `backwash_performed`: `$this->backwash_performed`
  - `water_makeup_m3`: `$this->water_makeup_m3 === null ? null : (float) $this->water_makeup_m3`
  - `photos`: `$this->photos ?? []`
  - `consumables`: `$this->relationLoaded('consumables') ? ConsumableResource::collection($this->consumables)->resolve() : []`
  - `chemistry_log`: `$log === null ? null : (new ChemistryLogResource($log, true))->resolve()`
  - **Nested Resource `Modules\PoolWellness\Http\Resources\ConsumableResource`**:
    - `id`: `$this->id`
    - `description`: `$this->description`
    - `chemical_code`: `$this->chemical_code?->value`
    - `product_id`: `$this->product_id`
    - `quantity`: `(float) $this->quantity`
    - `unit`: `$this->unit`
    - `unit_price`: `(float) $this->unit_price`
    - `total_net`: `(float) $this->total_net`
    - `from_van_stock`: `$this->from_van_stock`
    - `billing_status`: `$this->billing_status->value`
  - **Nested Resource `Modules\PoolWellness\Http\Resources\ChemistryLogResource`**:
    - `id`: `$this->id`
    - `installation_id`: `$this->installation_id`
    - `installation_name`: `$this->relationLoaded('installation') ? $this->installation->name : null`
    - `visit_id`: `$this->visit_id`
    - `logged_at`: `$this->logged_at->toIso8601String()`
    - `source`: `$this->source->value`
    - `device_id`: `$this->device_id`
    - `notes`: `$this->notes`
    - `readings`: `$this->readings()`
    - `lsi`: `$this->lsi_value === null ? null : ['value' => (float) $this->lsi_value, 'ph_saturation' => (float) $this->ph_saturation, 'state' => $this->lsi_state?->value, 'factors' => $this->evaluation['lsi']['factors'] ?? null]`
    - `compliance_status`: `$this->compliance_status?->value`
    - `evaluation`: `$this->withEvaluation ? $this->evaluation : null`
    - `operator_name`: `$this->operatorName`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/verticals/pool-wellness/visits/{id}`

- **Route Name**: `pool-wellness.visits.show`
- **Action**: `Modules\PoolWellness\Http\Controllers\VisitController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pool_wellness`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\PoolWellness\Http\Resources\VisitResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `installation_id`: `$this->installation_id`
  - `installation_name`: `$installation?->name`
  - `zone`: `$installation?->zone`
  - `municipality`: `$installation?->municipality`
  - `postal_code`: `$installation?->postal_code`
  - `contract_id`: `$this->contract_id`
  - `visit_type`: `$this->visit_type->value`
  - `status`: `$this->status->value`
  - `scheduled_date`: `$this->scheduled_date->toDateString()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `technician_id`: `$this->technician_id`
  - `technician_name`: `$this->technician_id === null ? null : $this->technicians[$this->technician_id] ?? null`
  - `crew_label`: `$this->crew_label`
  - `checklist`: `$this->checklist ?? []`
  - `technician_notes`: `$this->technician_notes`
  - `backwash_performed`: `$this->backwash_performed`
  - `water_makeup_m3`: `$this->water_makeup_m3 === null ? null : (float) $this->water_makeup_m3`
  - `photos`: `$this->photos ?? []`
  - `consumables`: `$this->relationLoaded('consumables') ? ConsumableResource::collection($this->consumables)->resolve() : []`
  - `chemistry_log`: `$log === null ? null : (new ChemistryLogResource($log, true))->resolve()`
  - **Nested Resource `Modules\PoolWellness\Http\Resources\ConsumableResource`**:
    - `id`: `$this->id`
    - `description`: `$this->description`
    - `chemical_code`: `$this->chemical_code?->value`
    - `product_id`: `$this->product_id`
    - `quantity`: `(float) $this->quantity`
    - `unit`: `$this->unit`
    - `unit_price`: `(float) $this->unit_price`
    - `total_net`: `(float) $this->total_net`
    - `from_van_stock`: `$this->from_van_stock`
    - `billing_status`: `$this->billing_status->value`
  - **Nested Resource `Modules\PoolWellness\Http\Resources\ChemistryLogResource`**:
    - `id`: `$this->id`
    - `installation_id`: `$this->installation_id`
    - `installation_name`: `$this->relationLoaded('installation') ? $this->installation->name : null`
    - `visit_id`: `$this->visit_id`
    - `logged_at`: `$this->logged_at->toIso8601String()`
    - `source`: `$this->source->value`
    - `device_id`: `$this->device_id`
    - `notes`: `$this->notes`
    - `readings`: `$this->readings()`
    - `lsi`: `$this->lsi_value === null ? null : ['value' => (float) $this->lsi_value, 'ph_saturation' => (float) $this->ph_saturation, 'state' => $this->lsi_state?->value, 'factors' => $this->evaluation['lsi']['factors'] ?? null]`
    - `compliance_status`: `$this->compliance_status?->value`
    - `evaluation`: `$this->withEvaluation ? $this->evaluation : null`
    - `operator_name`: `$this->operatorName`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PATCH /api/v1/verticals/pool-wellness/visits/{id}`

- **Route Name**: `pool-wellness.visits.update`
- **Action**: `Modules\PoolWellness\Http\Controllers\VisitController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pool_wellness`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PoolWellness\Http\Requests\UpdateVisitRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `scheduled_date`: `['nullable', 'date']`
    - `technician_id`: `['nullable', 'uuid']`
    - `crew_label`: `['nullable', 'string', 'max:60']`
    - `status`: `['nullable', Rule::in([VisitStatus::CANCELLED->value])]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\PoolWellness\Http\Resources\VisitResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `installation_id`: `$this->installation_id`
  - `installation_name`: `$installation?->name`
  - `zone`: `$installation?->zone`
  - `municipality`: `$installation?->municipality`
  - `postal_code`: `$installation?->postal_code`
  - `contract_id`: `$this->contract_id`
  - `visit_type`: `$this->visit_type->value`
  - `status`: `$this->status->value`
  - `scheduled_date`: `$this->scheduled_date->toDateString()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `technician_id`: `$this->technician_id`
  - `technician_name`: `$this->technician_id === null ? null : $this->technicians[$this->technician_id] ?? null`
  - `crew_label`: `$this->crew_label`
  - `checklist`: `$this->checklist ?? []`
  - `technician_notes`: `$this->technician_notes`
  - `backwash_performed`: `$this->backwash_performed`
  - `water_makeup_m3`: `$this->water_makeup_m3 === null ? null : (float) $this->water_makeup_m3`
  - `photos`: `$this->photos ?? []`
  - `consumables`: `$this->relationLoaded('consumables') ? ConsumableResource::collection($this->consumables)->resolve() : []`
  - `chemistry_log`: `$log === null ? null : (new ChemistryLogResource($log, true))->resolve()`
  - **Nested Resource `Modules\PoolWellness\Http\Resources\ConsumableResource`**:
    - `id`: `$this->id`
    - `description`: `$this->description`
    - `chemical_code`: `$this->chemical_code?->value`
    - `product_id`: `$this->product_id`
    - `quantity`: `(float) $this->quantity`
    - `unit`: `$this->unit`
    - `unit_price`: `(float) $this->unit_price`
    - `total_net`: `(float) $this->total_net`
    - `from_van_stock`: `$this->from_van_stock`
    - `billing_status`: `$this->billing_status->value`
  - **Nested Resource `Modules\PoolWellness\Http\Resources\ChemistryLogResource`**:
    - `id`: `$this->id`
    - `installation_id`: `$this->installation_id`
    - `installation_name`: `$this->relationLoaded('installation') ? $this->installation->name : null`
    - `visit_id`: `$this->visit_id`
    - `logged_at`: `$this->logged_at->toIso8601String()`
    - `source`: `$this->source->value`
    - `device_id`: `$this->device_id`
    - `notes`: `$this->notes`
    - `readings`: `$this->readings()`
    - `lsi`: `$this->lsi_value === null ? null : ['value' => (float) $this->lsi_value, 'ph_saturation' => (float) $this->ph_saturation, 'state' => $this->lsi_state?->value, 'factors' => $this->evaluation['lsi']['factors'] ?? null]`
    - `compliance_status`: `$this->compliance_status?->value`
    - `evaluation`: `$this->withEvaluation ? $this->evaluation : null`
    - `operator_name`: `$this->operatorName`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/verticals/pool-wellness/visits/{id}/complete`

- **Route Name**: `pool-wellness.visits.complete`
- **Action**: `Modules\PoolWellness\Http\Controllers\VisitController@complete`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pool_wellness`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PoolWellness\Http\Requests\CompleteVisitRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$photoLimit = (int) config('pool_wellness.visit.photo_max_kilobytes') * 1400;
return array_merge(['completed_at' => ['nullable', 'date'], 'checklist' => ['nullable', 'array', 'max:40'], 'checklist.*.code' => ['required', Rule::enum(ChecklistStep::class)], 'checklist.*.done' => ['required', 'boolean'], 'checklist.*.note' => ['nullable', 'string', 'max:500'], 'consumables' => ['nullable', 'array', 'max:60'], 'consumables.*.product_id' => ['nullable', 'uuid', $this->inTenant('products')], 'consumables.*.chemical_code' => ['nullable', Rule::enum(ChemicalCode::class)], 'consumables.*.description' => ['required', 'string', 'max:200'], 'consumables.*.quantity' => ['required', 'numeric', 'gt:0', 'max:10000000'], 'consumables.*.unit' => ['required', Rule::in(['G', 'ML', 'KG', 'L', 'PCS'])], 'consumables.*.unit_price' => ['nullable', 'numeric', 'min:0', 'max:1000000'], 'consumables.*.from_van_stock' => ['nullable', 'boolean'], 'van_warehouse_id' => ['nullable', 'uuid', $this->inTenant('warehouses')], 'photos' => ['nullable', 'array', 'max:8'], 'photos.*.kind' => ['required', Rule::enum(PhotoKind::class)], 'photos.*.data_url' => ['required', 'string', 'max:' . $photoLimit], 'technician_notes' => ['nullable', 'string', 'max:4000'], 'backwash_performed' => ['nullable', 'boolean'], 'water_makeup_m3' => ['nullable', 'numeric', 'min:0', 'max:100000']], $this->readingRules('readings', true, true));`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\PoolWellness\Http\Resources\VisitResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `installation_id`: `$this->installation_id`
  - `installation_name`: `$installation?->name`
  - `zone`: `$installation?->zone`
  - `municipality`: `$installation?->municipality`
  - `postal_code`: `$installation?->postal_code`
  - `contract_id`: `$this->contract_id`
  - `visit_type`: `$this->visit_type->value`
  - `status`: `$this->status->value`
  - `scheduled_date`: `$this->scheduled_date->toDateString()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `technician_id`: `$this->technician_id`
  - `technician_name`: `$this->technician_id === null ? null : $this->technicians[$this->technician_id] ?? null`
  - `crew_label`: `$this->crew_label`
  - `checklist`: `$this->checklist ?? []`
  - `technician_notes`: `$this->technician_notes`
  - `backwash_performed`: `$this->backwash_performed`
  - `water_makeup_m3`: `$this->water_makeup_m3 === null ? null : (float) $this->water_makeup_m3`
  - `photos`: `$this->photos ?? []`
  - `consumables`: `$this->relationLoaded('consumables') ? ConsumableResource::collection($this->consumables)->resolve() : []`
  - `chemistry_log`: `$log === null ? null : (new ChemistryLogResource($log, true))->resolve()`
  - **Nested Resource `Modules\PoolWellness\Http\Resources\ConsumableResource`**:
    - `id`: `$this->id`
    - `description`: `$this->description`
    - `chemical_code`: `$this->chemical_code?->value`
    - `product_id`: `$this->product_id`
    - `quantity`: `(float) $this->quantity`
    - `unit`: `$this->unit`
    - `unit_price`: `(float) $this->unit_price`
    - `total_net`: `(float) $this->total_net`
    - `from_van_stock`: `$this->from_van_stock`
    - `billing_status`: `$this->billing_status->value`
  - **Nested Resource `Modules\PoolWellness\Http\Resources\ChemistryLogResource`**:
    - `id`: `$this->id`
    - `installation_id`: `$this->installation_id`
    - `installation_name`: `$this->relationLoaded('installation') ? $this->installation->name : null`
    - `visit_id`: `$this->visit_id`
    - `logged_at`: `$this->logged_at->toIso8601String()`
    - `source`: `$this->source->value`
    - `device_id`: `$this->device_id`
    - `notes`: `$this->notes`
    - `readings`: `$this->readings()`
    - `lsi`: `$this->lsi_value === null ? null : ['value' => (float) $this->lsi_value, 'ph_saturation' => (float) $this->ph_saturation, 'state' => $this->lsi_state?->value, 'factors' => $this->evaluation['lsi']['factors'] ?? null]`
    - `compliance_status`: `$this->compliance_status?->value`
    - `evaluation`: `$this->withEvaluation ? $this->evaluation : null`
    - `operator_name`: `$this->operatorName`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/verticals/pool-wellness/visits/{id}/report`

- **Route Name**: `pool-wellness.visits.report`
- **Action**: `Modules\PoolWellness\Http\Controllers\VisitController@report`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pool_wellness`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($reports->build($queries->find($id)), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/verticals/pool-wellness/visits/{id}/report/print`

- **Route Name**: `pool-wellness.visits.report.print`
- **Action**: `Modules\PoolWellness\Http\Controllers\VisitController@print`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pool_wellness`

#### Parametri di Route e Query String
- **Route Params**: `id`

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

