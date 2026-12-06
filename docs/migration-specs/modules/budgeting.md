# Modulo: BUDGETING

Totale endpoint: **57**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/budgeting/actual-volumes` | `api.v1.budgeting.actual-volumes.index` | `Modules\Budgeting\Http\Controllers\ActualVolumeController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting` |
| `POST` | `/api/v1/budgeting/actual-volumes` | `api.v1.budgeting.actual-volumes.store` | `Modules\Budgeting\Http\Controllers\ActualVolumeController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting` |
| `DELETE` | `/api/v1/budgeting/actual-volumes/{id}` | `api.v1.budgeting.actual-volumes.destroy` | `Modules\Budgeting\Http\Controllers\ActualVolumeController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting` |
| `GET|HEAD` | `/api/v1/budgeting/dashboard` | `api.v1.budgeting.dashboard` | `Modules\Budgeting\Http\Controllers\DashboardController@summary` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting` |
| `PUT` | `/api/v1/budgeting/drivers/{id}` | `api.v1.budgeting.drivers.update` | `Modules\Budgeting\Http\Controllers\DriverController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting` |
| `DELETE` | `/api/v1/budgeting/drivers/{id}` | `api.v1.budgeting.drivers.destroy` | `Modules\Budgeting\Http\Controllers\DriverController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting` |
| `POST` | `/api/v1/budgeting/drivers/{id}/generate` | `api.v1.budgeting.drivers.generate` | `Modules\Budgeting\Http\Controllers\DriverController@generate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting` |
| `PUT` | `/api/v1/budgeting/lines/{id}` | `api.v1.budgeting.lines.update` | `Modules\Budgeting\Http\Controllers\LineController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting` |
| `DELETE` | `/api/v1/budgeting/lines/{id}` | `api.v1.budgeting.lines.destroy` | `Modules\Budgeting\Http\Controllers\LineController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting` |
| `GET|HEAD` | `/api/v1/budgeting/spend-control/availability` | `api.v1.budgeting.spend-control.availability` | `Modules\Budgeting\Http\Controllers\SpendControlController@availability` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting` |
| `POST` | `/api/v1/budgeting/spend-control/check` | `api.v1.budgeting.spend-control.check` | `Modules\Budgeting\Http\Controllers\SpendControlController@check` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting` |
| `GET|HEAD` | `/api/v1/budgeting/spend-control/checks` | `api.v1.budgeting.spend-control.checks` | `Modules\Budgeting\Http\Controllers\SpendControlController@checks` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting` |
| `GET|HEAD` | `/api/v1/budgeting/spend-control/commitments` | `api.v1.budgeting.spend-control.commitments` | `Modules\Budgeting\Http\Controllers\SpendControlController@commitments` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting` |
| `GET|HEAD` | `/api/v1/budgeting/spend-control/overrides` | `api.v1.budgeting.spend-control.overrides.index` | `Modules\Budgeting\Http\Controllers\OverrideController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting` |
| `POST` | `/api/v1/budgeting/spend-control/overrides` | `api.v1.budgeting.spend-control.overrides.store` | `Modules\Budgeting\Http\Controllers\OverrideController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting` |
| `GET|HEAD` | `/api/v1/budgeting/spend-control/overrides/{id}` | `api.v1.budgeting.spend-control.overrides.show` | `Modules\Budgeting\Http\Controllers\OverrideController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting` |
| `POST` | `/api/v1/budgeting/spend-control/overrides/{id}/approve` | `api.v1.budgeting.spend-control.overrides.approve` | `Modules\Budgeting\Http\Controllers\OverrideController@approve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting` |
| `POST` | `/api/v1/budgeting/spend-control/overrides/{id}/cancel` | `api.v1.budgeting.spend-control.overrides.cancel` | `Modules\Budgeting\Http\Controllers\OverrideController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting` |
| `GET|HEAD` | `/api/v1/budgeting/spend-control/overrides/{id}/history` | `api.v1.budgeting.spend-control.overrides.history` | `Modules\Budgeting\Http\Controllers\OverrideController@history` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting` |
| `POST` | `/api/v1/budgeting/spend-control/overrides/{id}/reject` | `api.v1.budgeting.spend-control.overrides.reject` | `Modules\Budgeting\Http\Controllers\OverrideController@reject` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting` |
| `GET|HEAD` | `/api/v1/budgeting/spend-control/rules` | `api.v1.budgeting.spend-control.rules.index` | `Modules\Budgeting\Http\Controllers\SpendRuleController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting` |
| `POST` | `/api/v1/budgeting/spend-control/rules` | `api.v1.budgeting.spend-control.rules.store` | `Modules\Budgeting\Http\Controllers\SpendRuleController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting` |
| `PUT` | `/api/v1/budgeting/spend-control/rules/{id}` | `api.v1.budgeting.spend-control.rules.update` | `Modules\Budgeting\Http\Controllers\SpendRuleController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting` |
| `DELETE` | `/api/v1/budgeting/spend-control/rules/{id}` | `api.v1.budgeting.spend-control.rules.destroy` | `Modules\Budgeting\Http\Controllers\SpendRuleController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting` |
| `GET|HEAD` | `/api/v1/budgeting/spend-control/settings` | `api.v1.budgeting.spend-control.settings.show` | `Modules\Budgeting\Http\Controllers\SpendControlController@showSettings` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting` |
| `PUT` | `/api/v1/budgeting/spend-control/settings` | `api.v1.budgeting.spend-control.settings.update` | `Modules\Budgeting\Http\Controllers\SpendControlController@updateSettings` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting` |
| `GET|HEAD` | `/api/v1/budgeting/versions` | `api.v1.budgeting.versions.index` | `Modules\Budgeting\Http\Controllers\VersionController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting` |
| `POST` | `/api/v1/budgeting/versions` | `api.v1.budgeting.versions.store` | `Modules\Budgeting\Http\Controllers\VersionController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting` |
| `GET|HEAD` | `/api/v1/budgeting/versions/{id}` | `api.v1.budgeting.versions.show` | `Modules\Budgeting\Http\Controllers\VersionController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting` |
| `PUT` | `/api/v1/budgeting/versions/{id}` | `api.v1.budgeting.versions.update` | `Modules\Budgeting\Http\Controllers\VersionController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting` |
| `DELETE` | `/api/v1/budgeting/versions/{id}` | `api.v1.budgeting.versions.destroy` | `Modules\Budgeting\Http\Controllers\VersionController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting` |
| `POST` | `/api/v1/budgeting/versions/{id}/approve` | `api.v1.budgeting.versions.approve` | `Modules\Budgeting\Http\Controllers\ApprovalController@approve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting` |
| `GET|HEAD` | `/api/v1/budgeting/versions/{id}/audit` | `api.v1.budgeting.versions.audit` | `Modules\Budgeting\Http\Controllers\GridController@audit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting` |
| `GET|HEAD` | `/api/v1/budgeting/versions/{id}/compare` | `api.v1.budgeting.versions.compare` | `Modules\Budgeting\Http\Controllers\VarianceController@compare` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting` |
| `POST` | `/api/v1/budgeting/versions/{id}/copy` | `api.v1.budgeting.versions.copy` | `Modules\Budgeting\Http\Controllers\VersionController@copy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting` |
| `GET|HEAD` | `/api/v1/budgeting/versions/{id}/drivers` | `api.v1.budgeting.drivers.index` | `Modules\Budgeting\Http\Controllers\DriverController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting` |
| `POST` | `/api/v1/budgeting/versions/{id}/drivers` | `api.v1.budgeting.drivers.store` | `Modules\Budgeting\Http\Controllers\DriverController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting` |
| `GET|HEAD` | `/api/v1/budgeting/versions/{id}/executive-pack` | `api.v1.budgeting.versions.executive-pack` | `Modules\Budgeting\Http\Controllers\ExchangeController@executivePack` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting` |
| `POST` | `/api/v1/budgeting/versions/{id}/generate-drivers` | `api.v1.budgeting.drivers.generate-all` | `Modules\Budgeting\Http\Controllers\DriverController@generateAll` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting` |
| `GET|HEAD` | `/api/v1/budgeting/versions/{id}/grid` | `api.v1.budgeting.versions.grid` | `Modules\Budgeting\Http\Controllers\GridController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting` |
| `PUT` | `/api/v1/budgeting/versions/{id}/grid` | `api.v1.budgeting.versions.grid.save` | `Modules\Budgeting\Http\Controllers\GridController@save` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting` |
| `POST` | `/api/v1/budgeting/versions/{id}/import` | `api.v1.budgeting.versions.import` | `Modules\Budgeting\Http\Controllers\ExchangeController@import` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting` |
| `GET|HEAD` | `/api/v1/budgeting/versions/{id}/import-template` | `api.v1.budgeting.versions.import-template` | `Modules\Budgeting\Http\Controllers\ExchangeController@template` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting` |
| `GET|HEAD` | `/api/v1/budgeting/versions/{id}/imports` | `api.v1.budgeting.versions.imports` | `Modules\Budgeting\Http\Controllers\ExchangeController@imports` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting` |
| `GET|HEAD` | `/api/v1/budgeting/versions/{id}/lines` | `api.v1.budgeting.lines.index` | `Modules\Budgeting\Http\Controllers\LineController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting` |
| `POST` | `/api/v1/budgeting/versions/{id}/lines` | `api.v1.budgeting.lines.store` | `Modules\Budgeting\Http\Controllers\LineController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting` |
| `POST` | `/api/v1/budgeting/versions/{id}/lock` | `api.v1.budgeting.versions.lock` | `Modules\Budgeting\Http\Controllers\ApprovalController@lock` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting` |
| `POST` | `/api/v1/budgeting/versions/{id}/reforecast` | `api.v1.budgeting.versions.reforecast` | `Modules\Budgeting\Http\Controllers\VersionController@reforecast` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting` |
| `POST` | `/api/v1/budgeting/versions/{id}/reject` | `api.v1.budgeting.versions.reject` | `Modules\Budgeting\Http\Controllers\ApprovalController@reject` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting` |
| `POST` | `/api/v1/budgeting/versions/{id}/revise` | `api.v1.budgeting.versions.revise` | `Modules\Budgeting\Http\Controllers\GridController@revise` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting` |
| `POST` | `/api/v1/budgeting/versions/{id}/roll-forward` | `api.v1.budgeting.versions.roll-forward` | `Modules\Budgeting\Http\Controllers\GridController@rollForward` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting` |
| `POST` | `/api/v1/budgeting/versions/{id}/scenario` | `api.v1.budgeting.versions.scenario` | `Modules\Budgeting\Http\Controllers\GridController@scenario` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting` |
| `POST` | `/api/v1/budgeting/versions/{id}/spread` | `api.v1.budgeting.lines.spread` | `Modules\Budgeting\Http\Controllers\LineController@spread` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting` |
| `POST` | `/api/v1/budgeting/versions/{id}/submit` | `api.v1.budgeting.versions.submit` | `Modules\Budgeting\Http\Controllers\ApprovalController@submit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting` |
| `POST` | `/api/v1/budgeting/versions/{id}/transfer` | `api.v1.budgeting.versions.transfer` | `Modules\Budgeting\Http\Controllers\GridController@transfer` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting` |
| `GET|HEAD` | `/api/v1/budgeting/versions/{id}/variance` | `api.v1.budgeting.versions.variance` | `Modules\Budgeting\Http\Controllers\VarianceController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting` |
| `GET|HEAD` | `/api/v1/budgeting/versions/{id}/variance/decomposition` | `api.v1.budgeting.versions.variance.decomposition` | `Modules\Budgeting\Http\Controllers\VarianceController@decomposition` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/budgeting/actual-volumes`

- **Route Name**: `api.v1.budgeting.actual-volumes.index`
- **Action**: `Modules\Budgeting\Http\Controllers\ActualVolumeController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `account_id`: `['nullable', 'uuid']`
  - `cost_center_id`: `['nullable', 'uuid']`
  - `project_id`: `['nullable', 'uuid']`
  - `month`: `['nullable', 'date_format:Y-m']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Budgeting\Http\Resources\ActualVolumeResource`
  - `id`: `$this->id`
  - `account_id`: `$this->account_id`
  - `cost_center_id`: `$this->cost_center_id`
  - `project_id`: `$this->project_id`
  - `month`: `$this->month`
  - `quantity`: `$this->quantity`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', BudgetActualVolume::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/budgeting/actual-volumes`

- **Route Name**: `api.v1.budgeting.actual-volumes.store`
- **Action**: `Modules\Budgeting\Http\Controllers\ActualVolumeController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Budgeting\Http\Requests\ActualVolumeRequest`
  - **Regole**:
    - `account_id`: `['required', 'uuid']`
    - `cost_center_id`: `['nullable', 'uuid']`
    - `project_id`: `['nullable', 'uuid']`
    - `month`: `['required', 'date_format:Y-m']`
    - `quantity`: `['required', 'numeric', 'min:0', 'max:999999999999']`
    - `notes`: `['nullable', 'string', 'max:500']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Budgeting\Http\Resources\ActualVolumeResource`
  - `id`: `$this->id`
  - `account_id`: `$this->account_id`
  - `cost_center_id`: `$this->cost_center_id`
  - `project_id`: `$this->project_id`
  - `month`: `$this->month`
  - `quantity`: `$this->quantity`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manageControl', new BudgetActualVolume(['tenant_id' => $tenantId]`
- **Service / Action Calls**: `$this->ledger->accounts()`, `$this->ledger->costCenters()`, `$this->ledger->projects()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($this->ledger->accounts($tenantId, [$data['account_id']]) === [])`
  - Branch: `if (!empty($data['cost_center_id']) && $this->ledger->costCenters($tenantId, [$data['cost_center_id']]) === [])`
  - Branch: `if (!empty($data['project_id']) && $this->ledger->projects($tenantId, [$data['project_id']]) === [])`
  - Branch: `if ($existing !== null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `DELETE /api/v1/budgeting/actual-volumes/{id}`

- **Route Name**: `api.v1.budgeting.actual-volumes.destroy`
- **Action**: `Modules\Budgeting\Http\Controllers\ActualVolumeController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manageControl', $volume`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/budgeting/dashboard`

- **Route Name**: `api.v1.budgeting.dashboard`
- **Action**: `Modules\Budgeting\Http\Controllers\DashboardController@summary`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `version_id`: `['nullable', 'uuid', Rule::exists('budget_versions', 'id')->where('tenant_id', $this->tenantId())->whereNull('deleted_at')]`
  - `through_period`: `['nullable', 'integer', 'min:0', 'max:12']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->dashboard->summary($this->tenantId(), $filters['version_id'] ?? null, isset($filters['through_period']) ? (int) $filters['through_period'] : null)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', BudgetVersion::class`
- **Service / Action Calls**: `$this->dashboard->summary()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/budgeting/drivers/{id}`

- **Route Name**: `api.v1.budgeting.drivers.update`
- **Action**: `Modules\Budgeting\Http\Controllers\DriverController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Budgeting\Http\Requests\DriverRequest`
  - **Regole**:
    - `__raw__`: `return $this->forMethod(['name' => ['required', 'string', 'max:160'], 'account_id' => ['required', 'uuid'], 'cost_center_id' => ['nullable', 'uuid'], 'project_id' => ['nullable', 'uuid'], 'quantity' => ['required', 'numeric', 'min:0', 'max:999999999999'], 'rate' => ['required', 'numeric', 'min:0', 'max:999999999999'], 'spread_method' => ['required', Rule::in(BudgetDriver::SpreadMethods)], 'percentages' => ['nullable', 'array', 'max:12'], 'percentages.*' => ['required', 'numeric', 'min:0', 'max:100'], 'start_period' => ['required', 'integer', 'min:1', 'max:12'], 'end_period' => ['required', 'integer', 'min:1', 'max:12'], 'is_active' => ['sometimes', 'boolean']]);`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Budgeting\Http\Resources\DriverResource`
  - `id`: `$this->id`
  - `version_id`: `$this->version_id`
  - `name`: `$this->name`
  - `account_id`: `$this->account_id`
  - `cost_center_id`: `$this->cost_center_id`
  - `project_id`: `$this->project_id`
  - `quantity`: `$this->quantity`
  - `rate`: `$this->rate`
  - `total_amount`: `bcround(bcmul((string) $this->quantity, (string) $this->rate, 6), 2)`
  - `spread_method`: `$this->spread_method`
  - `percentages`: `$this->percentages`
  - `start_period`: `$this->start_period`
  - `end_period`: `$this->end_period`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $driver`
- **Service / Action Calls**: `$this->drivers->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/budgeting/drivers/{id}`

- **Route Name**: `api.v1.budgeting.drivers.destroy`
- **Action**: `Modules\Budgeting\Http\Controllers\DriverController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $driver`
- **Service / Action Calls**: `$this->drivers->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `POST /api/v1/budgeting/drivers/{id}/generate`

- **Route Name**: `api.v1.budgeting.drivers.generate`
- **Action**: `Modules\Budgeting\Http\Controllers\DriverController@generate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Budgeting\Http\Resources\LineResource`
  - `id`: `$this->id`
  - `version_id`: `$this->version_id`
  - `account_id`: `$this->account_id`
  - `cost_center_id`: `$this->cost_center_id`
  - `project_id`: `$this->project_id`
  - `period`: `$this->period`
  - `amount`: `$this->amount`
  - `quantity`: `$this->quantity`
  - `unit_price`: `$this->unit_price`
  - `source`: `$this->source`
  - `driver_id`: `$this->driver_id`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $driver`
- **Service / Action Calls**: `$this->drivers->generate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/budgeting/lines/{id}`

- **Route Name**: `api.v1.budgeting.lines.update`
- **Action**: `Modules\Budgeting\Http\Controllers\LineController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Budgeting\Http\Requests\LineRequest`
  - **Regole**:
    - `__raw__`: `return $this->forMethod(['account_id' => ['required', 'uuid'], 'cost_center_id' => ['nullable', 'uuid'], 'project_id' => ['nullable', 'uuid'], 'period' => ['required', 'integer', 'min:1', 'max:12'], 'amount' => ['required', 'numeric', 'min:0', 'max:9999999999999'], 'quantity' => ['nullable', 'numeric', 'min:0', 'max:999999999999'], 'unit_price' => ['nullable', 'numeric', 'min:0', 'max:999999999999'], 'notes' => ['nullable', 'string', 'max:500']]);`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Budgeting\Http\Resources\LineResource`
  - `id`: `$this->id`
  - `version_id`: `$this->version_id`
  - `account_id`: `$this->account_id`
  - `cost_center_id`: `$this->cost_center_id`
  - `project_id`: `$this->project_id`
  - `period`: `$this->period`
  - `amount`: `$this->amount`
  - `quantity`: `$this->quantity`
  - `unit_price`: `$this->unit_price`
  - `source`: `$this->source`
  - `driver_id`: `$this->driver_id`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $line`
- **Service / Action Calls**: `$this->lines->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/budgeting/lines/{id}`

- **Route Name**: `api.v1.budgeting.lines.destroy`
- **Action**: `Modules\Budgeting\Http\Controllers\LineController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $line`
- **Service / Action Calls**: `$this->lines->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/budgeting/spend-control/availability`

- **Route Name**: `api.v1.budgeting.spend-control.availability`
- **Action**: `Modules\Budgeting\Http\Controllers\SpendControlController@availability`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `date`: `['nullable', 'date_format:Y-m-d']`
  - `account_id`: `['nullable', 'uuid']`
  - `cost_center_id`: `['nullable', 'uuid']`
  - `project_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $availability->toArray()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', BudgetCommitment::class`
- **Service / Action Calls**: `$this->availability->forScope()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/budgeting/spend-control/check`

- **Route Name**: `api.v1.budgeting.spend-control.check`
- **Action**: `Modules\Budgeting\Http\Controllers\SpendControlController@check`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Budgeting\Http\Requests\SpendCheckRequest`
  - **Regole**:
    - `source_type`: `['required', Rule::in([BudgetCommitment::Requisition, BudgetCommitment::PurchaseOrder])]`
    - `stage`: `['nullable', Rule::in(BudgetSpendRule::Stages)]`
    - `amount`: `['required', 'numeric', 'min:0', 'max:9999999999999']`
    - `account_id`: `['nullable', 'uuid']`
    - `cost_center_id`: `['nullable', 'uuid']`
    - `project_id`: `['nullable', 'uuid']`
    - `date`: `['nullable', 'date_format:Y-m-d']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $decision->toArray()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', BudgetCommitment::class`
- **Service / Action Calls**: `$this->control->evaluate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/budgeting/spend-control/checks`

- **Route Name**: `api.v1.budgeting.spend-control.checks`
- **Action**: `Modules\Budgeting\Http\Controllers\SpendControlController@checks`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `outcome`: `['nullable', Rule::in([BudgetSpendCheck::Warning, BudgetSpendCheck::Blocked, BudgetSpendCheck::Overridden])]`
  - `source_type`: `['nullable', Rule::in([BudgetCommitment::Requisition, BudgetCommitment::PurchaseOrder])]`
  - `source_id`: `['nullable', 'uuid']`
  - `cost_center_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Budgeting\Http\Resources\SpendCheckResource`
  - `id`: `$this->id`
  - `source_type`: `$this->source_type`
  - `source_id`: `$this->source_id`
  - `source_number`: `$this->source_number`
  - `stage`: `$this->stage`
  - `outcome`: `$this->outcome`
  - `rule_id`: `$this->rule_id`
  - `override_id`: `$this->override_id`
  - `account_id`: `$this->account_id`
  - `cost_center_id`: `$this->cost_center_id`
  - `project_id`: `$this->project_id`
  - `fiscal_year`: `$this->fiscal_year`
  - `budget_amount`: `$this->budget_amount`
  - `actual_amount`: `$this->actual_amount`
  - `committed_amount`: `$this->committed_amount`
  - `requested_amount`: `$this->requested_amount`
  - `available_amount`: `$this->available_amount`
  - `projected_percent`: `$this->projected_percent`
  - `user_id`: `$this->user_id`
  - `message`: `$this->message`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', BudgetSpendCheck::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/budgeting/spend-control/commitments`

- **Route Name**: `api.v1.budgeting.spend-control.commitments`
- **Action**: `Modules\Budgeting\Http\Controllers\SpendControlController@commitments`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `status`: `['nullable', Rule::in([BudgetCommitment::Open, BudgetCommitment::Closed, BudgetCommitment::Released])]`
  - `source_type`: `['nullable', Rule::in([BudgetCommitment::Requisition, BudgetCommitment::PurchaseOrder])]`
  - `fiscal_year`: `['nullable', 'integer']`
  - `cost_center_id`: `['nullable', 'uuid']`
  - `project_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Budgeting\Http\Resources\CommitmentResource`
  - `id`: `$this->id`
  - `source_type`: `$this->source_type`
  - `source_id`: `$this->source_id`
  - `source_number`: `$this->source_number`
  - `parent_source_id`: `$this->parent_source_id`
  - `account_id`: `$this->account_id`
  - `cost_center_id`: `$this->cost_center_id`
  - `project_id`: `$this->project_id`
  - `fiscal_year`: `$this->fiscal_year`
  - `period`: `$this->period`
  - `commitment_date`: `$this->commitment_date->toDateString()`
  - `currency`: `$this->currency`
  - `amount`: `$this->amount`
  - `consumed_amount`: `$this->consumed_amount`
  - `released_amount`: `$this->released_amount`
  - `open_amount`: `$this->openAmount()`
  - `status`: `$this->status`
  - `release_reason`: `$this->release_reason`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', BudgetCommitment::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/budgeting/spend-control/overrides`

- **Route Name**: `api.v1.budgeting.spend-control.overrides.index`
- **Action**: `Modules\Budgeting\Http\Controllers\OverrideController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `status`: `['nullable', Rule::in(BudgetOverride::Statuses)]`
  - `scope`: `['nullable', Rule::in(BudgetOverride::Scopes)]`
  - `source_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Budgeting\Http\Resources\OverrideResource`
  - `id`: `$this->id`
  - `scope`: `$this->scope`
  - `source_type`: `$this->source_type`
  - `source_id`: `$this->source_id`
  - `source_number`: `$this->source_number`
  - `account_id`: `$this->account_id`
  - `cost_center_id`: `$this->cost_center_id`
  - `project_id`: `$this->project_id`
  - `fiscal_year`: `$this->fiscal_year`
  - `requested_amount`: `$this->requested_amount`
  - `shortfall_amount`: `$this->shortfall_amount`
  - `approved_amount`: `$this->approved_amount`
  - `consumed_amount`: `$this->consumed_amount`
  - `remaining_amount`: `$this->status === BudgetOverride::Approved ? $this->remaining() : '0.00'`
  - `reason`: `$this->reason`
  - `status`: `$this->status`
  - `is_expired`: `$this->status === BudgetOverride::Approved && $this->isExpired()`
  - `requested_by`: `$this->requested_by`
  - `decided_by`: `$this->decided_by`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `decision_comment`: `$this->decision_comment`
  - `valid_until`: `$this->valid_until?->toDateString()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', BudgetOverride::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/budgeting/spend-control/overrides`

- **Route Name**: `api.v1.budgeting.spend-control.overrides.store`
- **Action**: `Modules\Budgeting\Http\Controllers\OverrideController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Budgeting\Http\Requests\OverrideRequest`
  - **Regole**:
    - `scope`: `['nullable', Rule::in(BudgetOverride::Scopes)]`
    - `source_type`: `['required_if:scope,document', 'nullable', Rule::in([BudgetCommitment::Requisition, BudgetCommitment::PurchaseOrder])]`
    - `source_id`: `['required_if:scope,document', 'nullable', 'uuid']`
    - `source_number`: `['nullable', 'string', 'max:60']`
    - `account_id`: `['nullable', 'uuid']`
    - `cost_center_id`: `['nullable', 'uuid']`
    - `project_id`: `['nullable', 'uuid']`
    - `requested_amount`: `['required', 'numeric', 'gt:0', 'max:9999999999999']`
    - `reason`: `['required', 'string', 'min:5', 'max:2000']`
    - `valid_until`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:today']`
    - `date`: `['nullable', 'date_format:Y-m-d']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Budgeting\Http\Resources\OverrideResource`
  - `id`: `$this->id`
  - `scope`: `$this->scope`
  - `source_type`: `$this->source_type`
  - `source_id`: `$this->source_id`
  - `source_number`: `$this->source_number`
  - `account_id`: `$this->account_id`
  - `cost_center_id`: `$this->cost_center_id`
  - `project_id`: `$this->project_id`
  - `fiscal_year`: `$this->fiscal_year`
  - `requested_amount`: `$this->requested_amount`
  - `shortfall_amount`: `$this->shortfall_amount`
  - `approved_amount`: `$this->approved_amount`
  - `consumed_amount`: `$this->consumed_amount`
  - `remaining_amount`: `$this->status === BudgetOverride::Approved ? $this->remaining() : '0.00'`
  - `reason`: `$this->reason`
  - `status`: `$this->status`
  - `is_expired`: `$this->status === BudgetOverride::Approved && $this->isExpired()`
  - `requested_by`: `$this->requested_by`
  - `decided_by`: `$this->decided_by`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `decision_comment`: `$this->decision_comment`
  - `valid_until`: `$this->valid_until?->toDateString()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', BudgetOverride::class`
- **Service / Action Calls**: `$this->overrides->request()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/budgeting/spend-control/overrides/{id}`

- **Route Name**: `api.v1.budgeting.spend-control.overrides.show`
- **Action**: `Modules\Budgeting\Http\Controllers\OverrideController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Budgeting\Http\Resources\OverrideResource`
  - `id`: `$this->id`
  - `scope`: `$this->scope`
  - `source_type`: `$this->source_type`
  - `source_id`: `$this->source_id`
  - `source_number`: `$this->source_number`
  - `account_id`: `$this->account_id`
  - `cost_center_id`: `$this->cost_center_id`
  - `project_id`: `$this->project_id`
  - `fiscal_year`: `$this->fiscal_year`
  - `requested_amount`: `$this->requested_amount`
  - `shortfall_amount`: `$this->shortfall_amount`
  - `approved_amount`: `$this->approved_amount`
  - `consumed_amount`: `$this->consumed_amount`
  - `remaining_amount`: `$this->status === BudgetOverride::Approved ? $this->remaining() : '0.00'`
  - `reason`: `$this->reason`
  - `status`: `$this->status`
  - `is_expired`: `$this->status === BudgetOverride::Approved && $this->isExpired()`
  - `requested_by`: `$this->requested_by`
  - `decided_by`: `$this->decided_by`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `decision_comment`: `$this->decision_comment`
  - `valid_until`: `$this->valid_until?->toDateString()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $override`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/budgeting/spend-control/overrides/{id}/approve`

- **Route Name**: `api.v1.budgeting.spend-control.overrides.approve`
- **Action**: `Modules\Budgeting\Http\Controllers\OverrideController@approve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Budgeting\Http\Requests\OverrideDecisionRequest`
  - **Regole**:
    - `comment`: `['nullable', 'string', 'max:1000']`
    - `approved_amount`: `['nullable', 'numeric', 'gt:0', 'max:9999999999999']`
    - `valid_until`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:today']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Budgeting\Http\Resources\OverrideResource`
  - `id`: `$this->id`
  - `scope`: `$this->scope`
  - `source_type`: `$this->source_type`
  - `source_id`: `$this->source_id`
  - `source_number`: `$this->source_number`
  - `account_id`: `$this->account_id`
  - `cost_center_id`: `$this->cost_center_id`
  - `project_id`: `$this->project_id`
  - `fiscal_year`: `$this->fiscal_year`
  - `requested_amount`: `$this->requested_amount`
  - `shortfall_amount`: `$this->shortfall_amount`
  - `approved_amount`: `$this->approved_amount`
  - `consumed_amount`: `$this->consumed_amount`
  - `remaining_amount`: `$this->status === BudgetOverride::Approved ? $this->remaining() : '0.00'`
  - `reason`: `$this->reason`
  - `status`: `$this->status`
  - `is_expired`: `$this->status === BudgetOverride::Approved && $this->isExpired()`
  - `requested_by`: `$this->requested_by`
  - `decided_by`: `$this->decided_by`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `decision_comment`: `$this->decision_comment`
  - `valid_until`: `$this->valid_until?->toDateString()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'decideOverride', $override`
- **Service / Action Calls**: `$this->overrides->approve()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/budgeting/spend-control/overrides/{id}/cancel`

- **Route Name**: `api.v1.budgeting.spend-control.overrides.cancel`
- **Action**: `Modules\Budgeting\Http\Controllers\OverrideController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Budgeting\Http\Requests\OverrideDecisionRequest`
  - **Regole**:
    - `comment`: `['nullable', 'string', 'max:1000']`
    - `approved_amount`: `['nullable', 'numeric', 'gt:0', 'max:9999999999999']`
    - `valid_until`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:today']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Budgeting\Http\Resources\OverrideResource`
  - `id`: `$this->id`
  - `scope`: `$this->scope`
  - `source_type`: `$this->source_type`
  - `source_id`: `$this->source_id`
  - `source_number`: `$this->source_number`
  - `account_id`: `$this->account_id`
  - `cost_center_id`: `$this->cost_center_id`
  - `project_id`: `$this->project_id`
  - `fiscal_year`: `$this->fiscal_year`
  - `requested_amount`: `$this->requested_amount`
  - `shortfall_amount`: `$this->shortfall_amount`
  - `approved_amount`: `$this->approved_amount`
  - `consumed_amount`: `$this->consumed_amount`
  - `remaining_amount`: `$this->status === BudgetOverride::Approved ? $this->remaining() : '0.00'`
  - `reason`: `$this->reason`
  - `status`: `$this->status`
  - `is_expired`: `$this->status === BudgetOverride::Approved && $this->isExpired()`
  - `requested_by`: `$this->requested_by`
  - `decided_by`: `$this->decided_by`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `decision_comment`: `$this->decision_comment`
  - `valid_until`: `$this->valid_until?->toDateString()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $override`
- **Service / Action Calls**: `$this->overrides->cancel()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/budgeting/spend-control/overrides/{id}/history`

- **Route Name**: `api.v1.budgeting.spend-control.overrides.history`
- **Action**: `Modules\Budgeting\Http\Controllers\OverrideController@history`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Budgeting\Http\Resources\AuditEventResource`
  - `id`: `$this->id`
  - `subject_type`: `$this->subject_type`
  - `subject_id`: `$this->subject_id`
  - `action`: `$this->action`
  - `from_status`: `$this->from_status`
  - `to_status`: `$this->to_status`
  - `user_id`: `$this->user_id`
  - `comment`: `$this->comment`
  - `payload`: `$this->payload`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $override`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/budgeting/spend-control/overrides/{id}/reject`

- **Route Name**: `api.v1.budgeting.spend-control.overrides.reject`
- **Action**: `Modules\Budgeting\Http\Controllers\OverrideController@reject`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Budgeting\Http\Requests\OverrideDecisionRequest`
  - **Regole**:
    - `comment`: `['nullable', 'string', 'max:1000']`
    - `approved_amount`: `['nullable', 'numeric', 'gt:0', 'max:9999999999999']`
    - `valid_until`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:today']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Budgeting\Http\Resources\OverrideResource`
  - `id`: `$this->id`
  - `scope`: `$this->scope`
  - `source_type`: `$this->source_type`
  - `source_id`: `$this->source_id`
  - `source_number`: `$this->source_number`
  - `account_id`: `$this->account_id`
  - `cost_center_id`: `$this->cost_center_id`
  - `project_id`: `$this->project_id`
  - `fiscal_year`: `$this->fiscal_year`
  - `requested_amount`: `$this->requested_amount`
  - `shortfall_amount`: `$this->shortfall_amount`
  - `approved_amount`: `$this->approved_amount`
  - `consumed_amount`: `$this->consumed_amount`
  - `remaining_amount`: `$this->status === BudgetOverride::Approved ? $this->remaining() : '0.00'`
  - `reason`: `$this->reason`
  - `status`: `$this->status`
  - `is_expired`: `$this->status === BudgetOverride::Approved && $this->isExpired()`
  - `requested_by`: `$this->requested_by`
  - `decided_by`: `$this->decided_by`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `decision_comment`: `$this->decision_comment`
  - `valid_until`: `$this->valid_until?->toDateString()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'decideOverride', $override`
- **Service / Action Calls**: `$this->overrides->reject()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/budgeting/spend-control/rules`

- **Route Name**: `api.v1.budgeting.spend-control.rules.index`
- **Action**: `Modules\Budgeting\Http\Controllers\SpendRuleController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Budgeting\Http\Resources\SpendRuleResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `account_id`: `$this->account_id`
  - `cost_center_id`: `$this->cost_center_id`
  - `project_id`: `$this->project_id`
  - `mode`: `$this->mode`
  - `threshold_percent`: `$this->threshold_percent`
  - `document_types`: `$this->document_types`
  - `stages`: `$this->stages`
  - `enforce_without_budget`: `$this->enforce_without_budget`
  - `priority`: `$this->priority`
  - `is_active`: `$this->is_active`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', BudgetSpendRule::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/budgeting/spend-control/rules`

- **Route Name**: `api.v1.budgeting.spend-control.rules.store`
- **Action**: `Modules\Budgeting\Http\Controllers\SpendRuleController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Budgeting\Http\Requests\SpendRuleRequest`
  - **Regole**:
    - `__raw__`: `return $this->forMethod(['name' => ['required', 'string', 'max:160'], 'account_id' => ['nullable', 'uuid'], 'cost_center_id' => ['nullable', 'uuid'], 'project_id' => ['nullable', 'uuid'], 'mode' => ['required', Rule::in(BudgetSpendRule::Modes)], 'threshold_percent' => ['required', 'numeric', 'min:0', 'max:1000'], 'document_types' => ['required', 'array', 'min:1'], 'document_types.*' => ['required', Rule::in(BudgetSpendRule::DocumentTypes)], 'stages' => ['required', 'array', 'min:1'], 'stages.*' => ['required', Rule::in(BudgetSpendRule::Stages)], 'enforce_without_budget' => ['nullable', 'boolean'], 'priority' => ['nullable', 'integer', 'min:-100', 'max:100'], 'is_active' => ['nullable', 'boolean']]);`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Budgeting\Http\Resources\SpendRuleResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `account_id`: `$this->account_id`
  - `cost_center_id`: `$this->cost_center_id`
  - `project_id`: `$this->project_id`
  - `mode`: `$this->mode`
  - `threshold_percent`: `$this->threshold_percent`
  - `document_types`: `$this->document_types`
  - `stages`: `$this->stages`
  - `enforce_without_budget`: `$this->enforce_without_budget`
  - `priority`: `$this->priority`
  - `is_active`: `$this->is_active`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manageControl', new BudgetSpendRule(['tenant_id' => $this->tenantId(`
- **Service / Action Calls**: `$this->rules->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `PUT /api/v1/budgeting/spend-control/rules/{id}`

- **Route Name**: `api.v1.budgeting.spend-control.rules.update`
- **Action**: `Modules\Budgeting\Http\Controllers\SpendRuleController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Budgeting\Http\Requests\SpendRuleRequest`
  - **Regole**:
    - `__raw__`: `return $this->forMethod(['name' => ['required', 'string', 'max:160'], 'account_id' => ['nullable', 'uuid'], 'cost_center_id' => ['nullable', 'uuid'], 'project_id' => ['nullable', 'uuid'], 'mode' => ['required', Rule::in(BudgetSpendRule::Modes)], 'threshold_percent' => ['required', 'numeric', 'min:0', 'max:1000'], 'document_types' => ['required', 'array', 'min:1'], 'document_types.*' => ['required', Rule::in(BudgetSpendRule::DocumentTypes)], 'stages' => ['required', 'array', 'min:1'], 'stages.*' => ['required', Rule::in(BudgetSpendRule::Stages)], 'enforce_without_budget' => ['nullable', 'boolean'], 'priority' => ['nullable', 'integer', 'min:-100', 'max:100'], 'is_active' => ['nullable', 'boolean']]);`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Budgeting\Http\Resources\SpendRuleResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `account_id`: `$this->account_id`
  - `cost_center_id`: `$this->cost_center_id`
  - `project_id`: `$this->project_id`
  - `mode`: `$this->mode`
  - `threshold_percent`: `$this->threshold_percent`
  - `document_types`: `$this->document_types`
  - `stages`: `$this->stages`
  - `enforce_without_budget`: `$this->enforce_without_budget`
  - `priority`: `$this->priority`
  - `is_active`: `$this->is_active`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manageControl', $rule`
- **Service / Action Calls**: `$this->rules->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/budgeting/spend-control/rules/{id}`

- **Route Name**: `api.v1.budgeting.spend-control.rules.destroy`
- **Action**: `Modules\Budgeting\Http\Controllers\SpendRuleController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manageControl', $rule`
- **Service / Action Calls**: `$this->rules->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/budgeting/spend-control/settings`

- **Route Name**: `api.v1.budgeting.spend-control.settings.show`
- **Action**: `Modules\Budgeting\Http\Controllers\SpendControlController@showSettings`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Budgeting\Http\Resources\SettingsResource`
  - `amber_threshold_percent`: `$this->amber_threshold_percent`
  - `red_threshold_percent`: `$this->red_threshold_percent`
  - `override_validity_days`: `$this->override_validity_days`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', BudgetSetting::class`
- **Service / Action Calls**: `$this->settings->get()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/budgeting/spend-control/settings`

- **Route Name**: `api.v1.budgeting.spend-control.settings.update`
- **Action**: `Modules\Budgeting\Http\Controllers\SpendControlController@updateSettings`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Budgeting\Http\Requests\SettingsRequest`
  - **Regole**:
    - `amber_threshold_percent`: `['sometimes', 'numeric', 'min:0', 'max:1000']`
    - `red_threshold_percent`: `['sometimes', 'numeric', 'min:0', 'max:1000']`
    - `override_validity_days`: `['sometimes', 'integer', 'min:1', 'max:366']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Budgeting\Http\Resources\SettingsResource`
  - `amber_threshold_percent`: `$this->amber_threshold_percent`
  - `red_threshold_percent`: `$this->red_threshold_percent`
  - `override_validity_days`: `$this->override_validity_days`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manageControl', BudgetSetting::forTenant($this->tenantId(`
- **Service / Action Calls**: `$this->settings->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/budgeting/versions`

- **Route Name**: `api.v1.budgeting.versions.index`
- **Action**: `Modules\Budgeting\Http\Controllers\VersionController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `fiscal_year`: `['nullable', 'integer']`
  - `status`: `['nullable', Rule::in(BudgetVersion::Statuses)]`
  - `version_type`: `['nullable', Rule::in(BudgetVersion::Types)]`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Budgeting\Http\Resources\VersionResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `fiscal_year`: `$this->fiscal_year`
  - `year_start`: `$this->year_start->toDateString()`
  - `version_type`: `$this->version_type`
  - `scenario_kind`: `$this->scenario_kind`
  - `granularity`: `$this->granularity`
  - `revision_number`: `$this->revision_number`
  - `revision_reason`: `$this->revision_reason`
  - `rolling_horizon_months`: `$this->rolling_horizon_months`
  - `is_formal`: `$this->isFormalBudget()`
  - `status`: `$this->status`
  - `currency`: `$this->currency`
  - `base_version_id`: `$this->base_version_id`
  - `reforecast_from_period`: `$this->reforecast_from_period`
  - `seasonal_weights`: `$this->seasonal_weights`
  - `submitted_by`: `$this->submitted_by`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `locked_by`: `$this->locked_by`
  - `locked_at`: `$this->locked_at?->toIso8601String()`
  - `lines_count`: `$this->whenCounted('lines')`
  - `drivers_count`: `$this->whenCounted('drivers')`
  - `total_amount`: `$this->when(isset($this->resource->lines_sum_amount), fn(): string => bcadd((string) $this->resource->lines_sum_amount, '0', 2))`
  - `approvals`: `ApprovalResource::collection($this->whenLoaded('approvals'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Budgeting\Http\Resources\ApprovalResource`**:
    - `id`: `$this->id`
    - `version_id`: `$this->version_id`
    - `action`: `$this->action`
    - `from_status`: `$this->from_status`
    - `to_status`: `$this->to_status`
    - `user_id`: `$this->user_id`
    - `comment`: `$this->comment`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', BudgetVersion::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/budgeting/versions`

- **Route Name**: `api.v1.budgeting.versions.store`
- **Action**: `Modules\Budgeting\Http\Controllers\VersionController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Budgeting\Http\Requests\VersionRequest`
  - **Regole**:
    - `__raw__`: `return $this->forMethod(['name' => ['required', 'string', 'max:160'], 'description' => ['nullable', 'string', 'max:2000'], 'fiscal_year' => ['required', 'integer', 'min:2000', 'max:2100'], 'year_start' => ['nullable', 'date_format:Y-m-d'], 'version_type' => ['required', Rule::in(BudgetVersion::Types)], 'scenario_kind' => ['nullable', 'required_if:version_type,scenario', Rule::in(BudgetVersion::ScenarioKinds)], 'granularity' => ['nullable', Rule::in(BudgetVersion::Granularities)], 'currency' => ['required', 'string', 'size:3'], 'seasonal_weights' => ['nullable', 'array', 'size:12'], 'seasonal_weights.*' => ['required', 'numeric', 'min:0', 'max:1000000']]);`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Budgeting\Http\Resources\VersionResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `fiscal_year`: `$this->fiscal_year`
  - `year_start`: `$this->year_start->toDateString()`
  - `version_type`: `$this->version_type`
  - `scenario_kind`: `$this->scenario_kind`
  - `granularity`: `$this->granularity`
  - `revision_number`: `$this->revision_number`
  - `revision_reason`: `$this->revision_reason`
  - `rolling_horizon_months`: `$this->rolling_horizon_months`
  - `is_formal`: `$this->isFormalBudget()`
  - `status`: `$this->status`
  - `currency`: `$this->currency`
  - `base_version_id`: `$this->base_version_id`
  - `reforecast_from_period`: `$this->reforecast_from_period`
  - `seasonal_weights`: `$this->seasonal_weights`
  - `submitted_by`: `$this->submitted_by`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `locked_by`: `$this->locked_by`
  - `locked_at`: `$this->locked_at?->toIso8601String()`
  - `lines_count`: `$this->whenCounted('lines')`
  - `drivers_count`: `$this->whenCounted('drivers')`
  - `total_amount`: `$this->when(isset($this->resource->lines_sum_amount), fn(): string => bcadd((string) $this->resource->lines_sum_amount, '0', 2))`
  - `approvals`: `ApprovalResource::collection($this->whenLoaded('approvals'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Budgeting\Http\Resources\ApprovalResource`**:
    - `id`: `$this->id`
    - `version_id`: `$this->version_id`
    - `action`: `$this->action`
    - `from_status`: `$this->from_status`
    - `to_status`: `$this->to_status`
    - `user_id`: `$this->user_id`
    - `comment`: `$this->comment`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', BudgetVersion::class`
- **Service / Action Calls**: `$this->versions->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/budgeting/versions/{id}`

- **Route Name**: `api.v1.budgeting.versions.show`
- **Action**: `Modules\Budgeting\Http\Controllers\VersionController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Budgeting\Http\Resources\VersionResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `fiscal_year`: `$this->fiscal_year`
  - `year_start`: `$this->year_start->toDateString()`
  - `version_type`: `$this->version_type`
  - `scenario_kind`: `$this->scenario_kind`
  - `granularity`: `$this->granularity`
  - `revision_number`: `$this->revision_number`
  - `revision_reason`: `$this->revision_reason`
  - `rolling_horizon_months`: `$this->rolling_horizon_months`
  - `is_formal`: `$this->isFormalBudget()`
  - `status`: `$this->status`
  - `currency`: `$this->currency`
  - `base_version_id`: `$this->base_version_id`
  - `reforecast_from_period`: `$this->reforecast_from_period`
  - `seasonal_weights`: `$this->seasonal_weights`
  - `submitted_by`: `$this->submitted_by`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `locked_by`: `$this->locked_by`
  - `locked_at`: `$this->locked_at?->toIso8601String()`
  - `lines_count`: `$this->whenCounted('lines')`
  - `drivers_count`: `$this->whenCounted('drivers')`
  - `total_amount`: `$this->when(isset($this->resource->lines_sum_amount), fn(): string => bcadd((string) $this->resource->lines_sum_amount, '0', 2))`
  - `approvals`: `ApprovalResource::collection($this->whenLoaded('approvals'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Budgeting\Http\Resources\ApprovalResource`**:
    - `id`: `$this->id`
    - `version_id`: `$this->version_id`
    - `action`: `$this->action`
    - `from_status`: `$this->from_status`
    - `to_status`: `$this->to_status`
    - `user_id`: `$this->user_id`
    - `comment`: `$this->comment`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $version`
- **Eager Loading (`with`/`load`)**: `'approvals'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/budgeting/versions/{id}`

- **Route Name**: `api.v1.budgeting.versions.update`
- **Action**: `Modules\Budgeting\Http\Controllers\VersionController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Budgeting\Http\Requests\VersionRequest`
  - **Regole**:
    - `__raw__`: `return $this->forMethod(['name' => ['required', 'string', 'max:160'], 'description' => ['nullable', 'string', 'max:2000'], 'fiscal_year' => ['required', 'integer', 'min:2000', 'max:2100'], 'year_start' => ['nullable', 'date_format:Y-m-d'], 'version_type' => ['required', Rule::in(BudgetVersion::Types)], 'scenario_kind' => ['nullable', 'required_if:version_type,scenario', Rule::in(BudgetVersion::ScenarioKinds)], 'granularity' => ['nullable', Rule::in(BudgetVersion::Granularities)], 'currency' => ['required', 'string', 'size:3'], 'seasonal_weights' => ['nullable', 'array', 'size:12'], 'seasonal_weights.*' => ['required', 'numeric', 'min:0', 'max:1000000']]);`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Budgeting\Http\Resources\VersionResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `fiscal_year`: `$this->fiscal_year`
  - `year_start`: `$this->year_start->toDateString()`
  - `version_type`: `$this->version_type`
  - `scenario_kind`: `$this->scenario_kind`
  - `granularity`: `$this->granularity`
  - `revision_number`: `$this->revision_number`
  - `revision_reason`: `$this->revision_reason`
  - `rolling_horizon_months`: `$this->rolling_horizon_months`
  - `is_formal`: `$this->isFormalBudget()`
  - `status`: `$this->status`
  - `currency`: `$this->currency`
  - `base_version_id`: `$this->base_version_id`
  - `reforecast_from_period`: `$this->reforecast_from_period`
  - `seasonal_weights`: `$this->seasonal_weights`
  - `submitted_by`: `$this->submitted_by`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `locked_by`: `$this->locked_by`
  - `locked_at`: `$this->locked_at?->toIso8601String()`
  - `lines_count`: `$this->whenCounted('lines')`
  - `drivers_count`: `$this->whenCounted('drivers')`
  - `total_amount`: `$this->when(isset($this->resource->lines_sum_amount), fn(): string => bcadd((string) $this->resource->lines_sum_amount, '0', 2))`
  - `approvals`: `ApprovalResource::collection($this->whenLoaded('approvals'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Budgeting\Http\Resources\ApprovalResource`**:
    - `id`: `$this->id`
    - `version_id`: `$this->version_id`
    - `action`: `$this->action`
    - `from_status`: `$this->from_status`
    - `to_status`: `$this->to_status`
    - `user_id`: `$this->user_id`
    - `comment`: `$this->comment`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $version`
- **Service / Action Calls**: `$this->versions->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/budgeting/versions/{id}`

- **Route Name**: `api.v1.budgeting.versions.destroy`
- **Action**: `Modules\Budgeting\Http\Controllers\VersionController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $version`
- **Service / Action Calls**: `$this->versions->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `POST /api/v1/budgeting/versions/{id}/approve`

- **Route Name**: `api.v1.budgeting.versions.approve`
- **Action**: `Modules\Budgeting\Http\Controllers\ApprovalController@approve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Budgeting\Http\Requests\ApprovalDecisionRequest`
  - **Regole**:
    - `comment`: `['nullable', 'string', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'approve', $version`
- **Service / Action Calls**: `$this->approvals->approve()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/budgeting/versions/{id}/audit`

- **Route Name**: `api.v1.budgeting.versions.audit`
- **Action**: `Modules\Budgeting\Http\Controllers\GridController@audit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Budgeting\Http\Resources\AuditEventResource`
  - `id`: `$this->id`
  - `subject_type`: `$this->subject_type`
  - `subject_id`: `$this->subject_id`
  - `action`: `$this->action`
  - `from_status`: `$this->from_status`
  - `to_status`: `$this->to_status`
  - `user_id`: `$this->user_id`
  - `comment`: `$this->comment`
  - `payload`: `$this->payload`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $version`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/budgeting/versions/{id}/compare`

- **Route Name**: `api.v1.budgeting.versions.compare`
- **Action**: `Modules\Budgeting\Http\Controllers\VarianceController@compare`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `with`: `['required', 'uuid', 'not_in:' . $id]`
  - `through_period`: `['nullable', 'integer', 'min:1', 'max:12']`
  - `group_by`: `['nullable', Rule::in(VarianceService::GroupBy)]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $scenarios->compare($base, $scenario, (int) ($filters['through_period'] ?? BudgetPeriods::Count), (string) ($filters['group_by'] ?? 'account'))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $base`; `'view', $scenario`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/budgeting/versions/{id}/copy`

- **Route Name**: `api.v1.budgeting.versions.copy`
- **Action**: `Modules\Budgeting\Http\Controllers\VersionController@copy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Budgeting\Http\Requests\VersionCopyRequest`
  - **Regole**:
    - `name`: `['required', 'string', 'max:160']`
    - `description`: `['nullable', 'string', 'max:2000']`
    - `version_type`: `['sometimes', Rule::in([BudgetVersion::Budget, BudgetVersion::Forecast])]`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Budgeting\Http\Resources\VersionResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `fiscal_year`: `$this->fiscal_year`
  - `year_start`: `$this->year_start->toDateString()`
  - `version_type`: `$this->version_type`
  - `scenario_kind`: `$this->scenario_kind`
  - `granularity`: `$this->granularity`
  - `revision_number`: `$this->revision_number`
  - `revision_reason`: `$this->revision_reason`
  - `rolling_horizon_months`: `$this->rolling_horizon_months`
  - `is_formal`: `$this->isFormalBudget()`
  - `status`: `$this->status`
  - `currency`: `$this->currency`
  - `base_version_id`: `$this->base_version_id`
  - `reforecast_from_period`: `$this->reforecast_from_period`
  - `seasonal_weights`: `$this->seasonal_weights`
  - `submitted_by`: `$this->submitted_by`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `locked_by`: `$this->locked_by`
  - `locked_at`: `$this->locked_at?->toIso8601String()`
  - `lines_count`: `$this->whenCounted('lines')`
  - `drivers_count`: `$this->whenCounted('drivers')`
  - `total_amount`: `$this->when(isset($this->resource->lines_sum_amount), fn(): string => bcadd((string) $this->resource->lines_sum_amount, '0', 2))`
  - `approvals`: `ApprovalResource::collection($this->whenLoaded('approvals'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Budgeting\Http\Resources\ApprovalResource`**:
    - `id`: `$this->id`
    - `version_id`: `$this->version_id`
    - `action`: `$this->action`
    - `from_status`: `$this->from_status`
    - `to_status`: `$this->to_status`
    - `user_id`: `$this->user_id`
    - `comment`: `$this->comment`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $source`; `'create', BudgetVersion::class`
- **Service / Action Calls**: `$this->versions->copy()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/budgeting/versions/{id}/drivers`

- **Route Name**: `api.v1.budgeting.drivers.index`
- **Action**: `Modules\Budgeting\Http\Controllers\DriverController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Budgeting\Http\Resources\DriverResource`
  - `id`: `$this->id`
  - `version_id`: `$this->version_id`
  - `name`: `$this->name`
  - `account_id`: `$this->account_id`
  - `cost_center_id`: `$this->cost_center_id`
  - `project_id`: `$this->project_id`
  - `quantity`: `$this->quantity`
  - `rate`: `$this->rate`
  - `total_amount`: `bcround(bcmul((string) $this->quantity, (string) $this->rate, 6), 2)`
  - `spread_method`: `$this->spread_method`
  - `percentages`: `$this->percentages`
  - `start_period`: `$this->start_period`
  - `end_period`: `$this->end_period`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $version`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/budgeting/versions/{id}/drivers`

- **Route Name**: `api.v1.budgeting.drivers.store`
- **Action**: `Modules\Budgeting\Http\Controllers\DriverController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Budgeting\Http\Requests\DriverRequest`
  - **Regole**:
    - `__raw__`: `return $this->forMethod(['name' => ['required', 'string', 'max:160'], 'account_id' => ['required', 'uuid'], 'cost_center_id' => ['nullable', 'uuid'], 'project_id' => ['nullable', 'uuid'], 'quantity' => ['required', 'numeric', 'min:0', 'max:999999999999'], 'rate' => ['required', 'numeric', 'min:0', 'max:999999999999'], 'spread_method' => ['required', Rule::in(BudgetDriver::SpreadMethods)], 'percentages' => ['nullable', 'array', 'max:12'], 'percentages.*' => ['required', 'numeric', 'min:0', 'max:100'], 'start_period' => ['required', 'integer', 'min:1', 'max:12'], 'end_period' => ['required', 'integer', 'min:1', 'max:12'], 'is_active' => ['sometimes', 'boolean']]);`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Budgeting\Http\Resources\DriverResource`
  - `id`: `$this->id`
  - `version_id`: `$this->version_id`
  - `name`: `$this->name`
  - `account_id`: `$this->account_id`
  - `cost_center_id`: `$this->cost_center_id`
  - `project_id`: `$this->project_id`
  - `quantity`: `$this->quantity`
  - `rate`: `$this->rate`
  - `total_amount`: `bcround(bcmul((string) $this->quantity, (string) $this->rate, 6), 2)`
  - `spread_method`: `$this->spread_method`
  - `percentages`: `$this->percentages`
  - `start_period`: `$this->start_period`
  - `end_period`: `$this->end_period`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $version`
- **Service / Action Calls**: `$this->drivers->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/budgeting/versions/{id}/executive-pack`

- **Route Name**: `api.v1.budgeting.versions.executive-pack`
- **Action**: `Modules\Budgeting\Http\Controllers\ExchangeController@executivePack`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `through_period`: `['nullable', 'integer', 'min:1', 'max:12']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $version`
- **Service / Action Calls**: `$this->pack->build()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/budgeting/versions/{id}/generate-drivers`

- **Route Name**: `api.v1.budgeting.drivers.generate-all`
- **Action**: `Modules\Budgeting\Http\Controllers\DriverController@generateAll`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->drivers->generateAll($version)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $version`
- **Service / Action Calls**: `$this->drivers->generateAll()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/budgeting/versions/{id}/grid`

- **Route Name**: `api.v1.budgeting.versions.grid`
- **Action**: `Modules\Budgeting\Http\Controllers\GridController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->grid->grid($version)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $version`
- **Service / Action Calls**: `$this->grid->grid()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/budgeting/versions/{id}/grid`

- **Route Name**: `api.v1.budgeting.versions.grid.save`
- **Action**: `Modules\Budgeting\Http\Controllers\GridController@save`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Budgeting\Http\Requests\GridSaveRequest`
  - **Regole**:
    - `cells`: `['required', 'array', 'min:1', 'max:1000']`
    - `cells.*.account_id`: `['required', 'uuid']`
    - `cells.*.cost_center_id`: `['nullable', 'uuid']`
    - `cells.*.project_id`: `['nullable', 'uuid']`
    - `cells.*.slot`: `['required', 'integer', 'min:1', 'max:12']`
    - `cells.*.amount`: `['required', 'numeric', 'min:0', 'max:9999999999999']`
    - `cells.*.quantity`: `['nullable', 'numeric', 'min:0', 'max:999999999999']`
    - `cells.*.unit_price`: `['nullable', 'numeric', 'min:0', 'max:999999999999']`
    - `cells.*.notes`: `['nullable', 'string', 'max:500']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $this->grid->save($version, $request->validated()['cells'], $this->userId())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $version`
- **Service / Action Calls**: `$this->grid->save()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/budgeting/versions/{id}/import`

- **Route Name**: `api.v1.budgeting.versions.import`
- **Action**: `Modules\Budgeting\Http\Controllers\ExchangeController@import`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Budgeting\Http\Requests\ImportRequest`
  - **Regole**:
    - `file`: `['required', 'file', 'max:10240', 'extensions:xlsx,xls,csv']`
    - `mode`: `['nullable', Rule::in(BudgetImport::Modes)]`
    - `validate_only`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Budgeting\Http\Resources\ImportResource`
  - `id`: `$this->id`
  - `version_id`: `$this->version_id`
  - `file_name`: `$this->file_name`
  - `format`: `$this->format`
  - `mode`: `$this->mode`
  - `status`: `$this->status`
  - `total_rows`: `$this->total_rows`
  - `imported_rows`: `$this->imported_rows`
  - `error_rows`: `$this->error_rows`
  - `errors`: `$this->errors ?? []`
  - `user_id`: `$this->user_id`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $version`
- **Service / Action Calls**: `$this->imports->import()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/budgeting/versions/{id}/import-template`

- **Route Name**: `api.v1.budgeting.versions.import-template`
- **Action**: `Modules\Budgeting\Http\Controllers\ExchangeController@template`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $version`
- **Service / Action Calls**: `$this->imports->template()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/budgeting/versions/{id}/imports`

- **Route Name**: `api.v1.budgeting.versions.imports`
- **Action**: `Modules\Budgeting\Http\Controllers\ExchangeController@imports`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Budgeting\Http\Resources\ImportResource`
  - `id`: `$this->id`
  - `version_id`: `$this->version_id`
  - `file_name`: `$this->file_name`
  - `format`: `$this->format`
  - `mode`: `$this->mode`
  - `status`: `$this->status`
  - `total_rows`: `$this->total_rows`
  - `imported_rows`: `$this->imported_rows`
  - `error_rows`: `$this->error_rows`
  - `errors`: `$this->errors ?? []`
  - `user_id`: `$this->user_id`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $version`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/budgeting/versions/{id}/lines`

- **Route Name**: `api.v1.budgeting.lines.index`
- **Action**: `Modules\Budgeting\Http\Controllers\LineController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `account_id`: `['nullable', 'uuid']`
  - `cost_center_id`: `['nullable', 'uuid']`
  - `project_id`: `['nullable', 'uuid']`
  - `period`: `['nullable', 'integer', 'min:1', 'max:12']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Budgeting\Http\Resources\LineResource`
  - `id`: `$this->id`
  - `version_id`: `$this->version_id`
  - `account_id`: `$this->account_id`
  - `cost_center_id`: `$this->cost_center_id`
  - `project_id`: `$this->project_id`
  - `period`: `$this->period`
  - `amount`: `$this->amount`
  - `quantity`: `$this->quantity`
  - `unit_price`: `$this->unit_price`
  - `source`: `$this->source`
  - `driver_id`: `$this->driver_id`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $version`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/budgeting/versions/{id}/lines`

- **Route Name**: `api.v1.budgeting.lines.store`
- **Action**: `Modules\Budgeting\Http\Controllers\LineController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Budgeting\Http\Requests\LineRequest`
  - **Regole**:
    - `__raw__`: `return $this->forMethod(['account_id' => ['required', 'uuid'], 'cost_center_id' => ['nullable', 'uuid'], 'project_id' => ['nullable', 'uuid'], 'period' => ['required', 'integer', 'min:1', 'max:12'], 'amount' => ['required', 'numeric', 'min:0', 'max:9999999999999'], 'quantity' => ['nullable', 'numeric', 'min:0', 'max:999999999999'], 'unit_price' => ['nullable', 'numeric', 'min:0', 'max:999999999999'], 'notes' => ['nullable', 'string', 'max:500']]);`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Budgeting\Http\Resources\LineResource`
  - `id`: `$this->id`
  - `version_id`: `$this->version_id`
  - `account_id`: `$this->account_id`
  - `cost_center_id`: `$this->cost_center_id`
  - `project_id`: `$this->project_id`
  - `period`: `$this->period`
  - `amount`: `$this->amount`
  - `quantity`: `$this->quantity`
  - `unit_price`: `$this->unit_price`
  - `source`: `$this->source`
  - `driver_id`: `$this->driver_id`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $version`
- **Service / Action Calls**: `$this->lines->save()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/budgeting/versions/{id}/lock`

- **Route Name**: `api.v1.budgeting.versions.lock`
- **Action**: `Modules\Budgeting\Http\Controllers\ApprovalController@lock`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Budgeting\Http\Requests\ApprovalDecisionRequest`
  - **Regole**:
    - `comment`: `['nullable', 'string', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'approve', $version`
- **Service / Action Calls**: `$this->approvals->lock()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/budgeting/versions/{id}/reforecast`

- **Route Name**: `api.v1.budgeting.versions.reforecast`
- **Action**: `Modules\Budgeting\Http\Controllers\VersionController@reforecast`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Budgeting\Http\Requests\ReforecastRequest`
  - **Regole**:
    - `name`: `['required', 'string', 'max:160']`
    - `description`: `['nullable', 'string', 'max:2000']`
    - `from_period`: `['required', 'integer', 'min:1', 'max:12']`
    - `mode`: `['sometimes', Rule::in(ReforecastService::Modes)]`
    - `adjustment_percent`: `['nullable', 'numeric', 'min:-100', 'max:1000']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Budgeting\Http\Resources\VersionResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `fiscal_year`: `$this->fiscal_year`
  - `year_start`: `$this->year_start->toDateString()`
  - `version_type`: `$this->version_type`
  - `scenario_kind`: `$this->scenario_kind`
  - `granularity`: `$this->granularity`
  - `revision_number`: `$this->revision_number`
  - `revision_reason`: `$this->revision_reason`
  - `rolling_horizon_months`: `$this->rolling_horizon_months`
  - `is_formal`: `$this->isFormalBudget()`
  - `status`: `$this->status`
  - `currency`: `$this->currency`
  - `base_version_id`: `$this->base_version_id`
  - `reforecast_from_period`: `$this->reforecast_from_period`
  - `seasonal_weights`: `$this->seasonal_weights`
  - `submitted_by`: `$this->submitted_by`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `locked_by`: `$this->locked_by`
  - `locked_at`: `$this->locked_at?->toIso8601String()`
  - `lines_count`: `$this->whenCounted('lines')`
  - `drivers_count`: `$this->whenCounted('drivers')`
  - `total_amount`: `$this->when(isset($this->resource->lines_sum_amount), fn(): string => bcadd((string) $this->resource->lines_sum_amount, '0', 2))`
  - `approvals`: `ApprovalResource::collection($this->whenLoaded('approvals'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Budgeting\Http\Resources\ApprovalResource`**:
    - `id`: `$this->id`
    - `version_id`: `$this->version_id`
    - `action`: `$this->action`
    - `from_status`: `$this->from_status`
    - `to_status`: `$this->to_status`
    - `user_id`: `$this->user_id`
    - `comment`: `$this->comment`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $base`; `'create', BudgetVersion::class`
- **Service / Action Calls**: `$this->reforecasts->reforecast()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/budgeting/versions/{id}/reject`

- **Route Name**: `api.v1.budgeting.versions.reject`
- **Action**: `Modules\Budgeting\Http\Controllers\ApprovalController@reject`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Budgeting\Http\Requests\ApprovalDecisionRequest`
  - **Regole**:
    - `comment`: `['nullable', 'string', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'approve', $version`
- **Service / Action Calls**: `$this->approvals->reject()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/budgeting/versions/{id}/revise`

- **Route Name**: `api.v1.budgeting.versions.revise`
- **Action**: `Modules\Budgeting\Http\Controllers\GridController@revise`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Budgeting\Http\Requests\ReviseRequest`
  - **Regole**:
    - `name`: `['nullable', 'string', 'max:160']`
    - `description`: `['nullable', 'string', 'max:2000']`
    - `reason`: `['required', 'string', 'max:1000']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Budgeting\Http\Resources\VersionResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `fiscal_year`: `$this->fiscal_year`
  - `year_start`: `$this->year_start->toDateString()`
  - `version_type`: `$this->version_type`
  - `scenario_kind`: `$this->scenario_kind`
  - `granularity`: `$this->granularity`
  - `revision_number`: `$this->revision_number`
  - `revision_reason`: `$this->revision_reason`
  - `rolling_horizon_months`: `$this->rolling_horizon_months`
  - `is_formal`: `$this->isFormalBudget()`
  - `status`: `$this->status`
  - `currency`: `$this->currency`
  - `base_version_id`: `$this->base_version_id`
  - `reforecast_from_period`: `$this->reforecast_from_period`
  - `seasonal_weights`: `$this->seasonal_weights`
  - `submitted_by`: `$this->submitted_by`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `locked_by`: `$this->locked_by`
  - `locked_at`: `$this->locked_at?->toIso8601String()`
  - `lines_count`: `$this->whenCounted('lines')`
  - `drivers_count`: `$this->whenCounted('drivers')`
  - `total_amount`: `$this->when(isset($this->resource->lines_sum_amount), fn(): string => bcadd((string) $this->resource->lines_sum_amount, '0', 2))`
  - `approvals`: `ApprovalResource::collection($this->whenLoaded('approvals'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Budgeting\Http\Resources\ApprovalResource`**:
    - `id`: `$this->id`
    - `version_id`: `$this->version_id`
    - `action`: `$this->action`
    - `from_status`: `$this->from_status`
    - `to_status`: `$this->to_status`
    - `user_id`: `$this->user_id`
    - `comment`: `$this->comment`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $baseline`; `'create', BudgetVersion::class`
- **Service / Action Calls**: `$this->revisions->revise()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/budgeting/versions/{id}/roll-forward`

- **Route Name**: `api.v1.budgeting.versions.roll-forward`
- **Action**: `Modules\Budgeting\Http\Controllers\GridController@rollForward`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Budgeting\Http\Requests\RollForwardRequest`
  - **Regole**:
    - `name`: `['nullable', 'string', 'max:160']`
    - `shift_months`: `['nullable', 'integer', 'min:1', 'max:12']`
    - `adjustment_percent`: `['nullable', 'numeric', 'min:-100', 'max:1000']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Budgeting\Http\Resources\VersionResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `fiscal_year`: `$this->fiscal_year`
  - `year_start`: `$this->year_start->toDateString()`
  - `version_type`: `$this->version_type`
  - `scenario_kind`: `$this->scenario_kind`
  - `granularity`: `$this->granularity`
  - `revision_number`: `$this->revision_number`
  - `revision_reason`: `$this->revision_reason`
  - `rolling_horizon_months`: `$this->rolling_horizon_months`
  - `is_formal`: `$this->isFormalBudget()`
  - `status`: `$this->status`
  - `currency`: `$this->currency`
  - `base_version_id`: `$this->base_version_id`
  - `reforecast_from_period`: `$this->reforecast_from_period`
  - `seasonal_weights`: `$this->seasonal_weights`
  - `submitted_by`: `$this->submitted_by`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `locked_by`: `$this->locked_by`
  - `locked_at`: `$this->locked_at?->toIso8601String()`
  - `lines_count`: `$this->whenCounted('lines')`
  - `drivers_count`: `$this->whenCounted('drivers')`
  - `total_amount`: `$this->when(isset($this->resource->lines_sum_amount), fn(): string => bcadd((string) $this->resource->lines_sum_amount, '0', 2))`
  - `approvals`: `ApprovalResource::collection($this->whenLoaded('approvals'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Budgeting\Http\Resources\ApprovalResource`**:
    - `id`: `$this->id`
    - `version_id`: `$this->version_id`
    - `action`: `$this->action`
    - `from_status`: `$this->from_status`
    - `to_status`: `$this->to_status`
    - `user_id`: `$this->user_id`
    - `comment`: `$this->comment`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $base`; `'create', BudgetVersion::class`
- **Service / Action Calls**: `$this->revisions->rollForward()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/budgeting/versions/{id}/scenario`

- **Route Name**: `api.v1.budgeting.versions.scenario`
- **Action**: `Modules\Budgeting\Http\Controllers\GridController@scenario`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Budgeting\Http\Requests\ScenarioRequest`
  - **Regole**:
    - `name`: `['required', 'string', 'max:160']`
    - `description`: `['nullable', 'string', 'max:2000']`
    - `scenario_kind`: `['required', Rule::in(BudgetVersion::ScenarioKinds)]`
    - `adjustment_percent`: `['nullable', 'numeric', 'min:-100', 'max:1000']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Budgeting\Http\Resources\VersionResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `fiscal_year`: `$this->fiscal_year`
  - `year_start`: `$this->year_start->toDateString()`
  - `version_type`: `$this->version_type`
  - `scenario_kind`: `$this->scenario_kind`
  - `granularity`: `$this->granularity`
  - `revision_number`: `$this->revision_number`
  - `revision_reason`: `$this->revision_reason`
  - `rolling_horizon_months`: `$this->rolling_horizon_months`
  - `is_formal`: `$this->isFormalBudget()`
  - `status`: `$this->status`
  - `currency`: `$this->currency`
  - `base_version_id`: `$this->base_version_id`
  - `reforecast_from_period`: `$this->reforecast_from_period`
  - `seasonal_weights`: `$this->seasonal_weights`
  - `submitted_by`: `$this->submitted_by`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `locked_by`: `$this->locked_by`
  - `locked_at`: `$this->locked_at?->toIso8601String()`
  - `lines_count`: `$this->whenCounted('lines')`
  - `drivers_count`: `$this->whenCounted('drivers')`
  - `total_amount`: `$this->when(isset($this->resource->lines_sum_amount), fn(): string => bcadd((string) $this->resource->lines_sum_amount, '0', 2))`
  - `approvals`: `ApprovalResource::collection($this->whenLoaded('approvals'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Budgeting\Http\Resources\ApprovalResource`**:
    - `id`: `$this->id`
    - `version_id`: `$this->version_id`
    - `action`: `$this->action`
    - `from_status`: `$this->from_status`
    - `to_status`: `$this->to_status`
    - `user_id`: `$this->user_id`
    - `comment`: `$this->comment`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $base`; `'create', BudgetVersion::class`
- **Service / Action Calls**: `$this->revisions->scenario()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/budgeting/versions/{id}/spread`

- **Route Name**: `api.v1.budgeting.lines.spread`
- **Action**: `Modules\Budgeting\Http\Controllers\LineController@spread`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Budgeting\Http\Requests\SpreadRequest`
  - **Regole**:
    - `account_id`: `['required', 'uuid']`
    - `cost_center_id`: `['nullable', 'uuid']`
    - `project_id`: `['nullable', 'uuid']`
    - `total_amount`: `['required', 'numeric', 'min:0', 'max:9999999999999']`
    - `method`: `['required', Rule::in(BudgetDriver::SpreadMethods)]`
    - `start_period`: `['required', 'integer', 'min:1', 'max:12']`
    - `end_period`: `['required', 'integer', 'min:1', 'max:12', 'gte:start_period']`
    - `percentages`: `['nullable', 'array', 'max:12']`
    - `percentages.*`: `['required', 'numeric', 'min:0', 'max:100']`
    - `notes`: `['nullable', 'string', 'max:500']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Budgeting\Http\Resources\LineResource`
  - `id`: `$this->id`
  - `version_id`: `$this->version_id`
  - `account_id`: `$this->account_id`
  - `cost_center_id`: `$this->cost_center_id`
  - `project_id`: `$this->project_id`
  - `period`: `$this->period`
  - `amount`: `$this->amount`
  - `quantity`: `$this->quantity`
  - `unit_price`: `$this->unit_price`
  - `source`: `$this->source`
  - `driver_id`: `$this->driver_id`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $version`
- **Service / Action Calls**: `$this->lines->spread()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/budgeting/versions/{id}/submit`

- **Route Name**: `api.v1.budgeting.versions.submit`
- **Action**: `Modules\Budgeting\Http\Controllers\ApprovalController@submit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Budgeting\Http\Requests\ApprovalDecisionRequest`
  - **Regole**:
    - `comment`: `['nullable', 'string', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $version`
- **Service / Action Calls**: `$this->approvals->submit()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/budgeting/versions/{id}/transfer`

- **Route Name**: `api.v1.budgeting.versions.transfer`
- **Action**: `Modules\Budgeting\Http\Controllers\GridController@transfer`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Budgeting\Http\Requests\TransferRequest`
  - **Regole**:
    - `from`: `['required', 'array']`
    - `from.account_id`: `['required', 'uuid']`
    - `from.cost_center_id`: `['nullable', 'uuid']`
    - `from.project_id`: `['nullable', 'uuid']`
    - `to`: `['required', 'array']`
    - `to.account_id`: `['required', 'uuid']`
    - `to.cost_center_id`: `['nullable', 'uuid']`
    - `to.project_id`: `['nullable', 'uuid']`
    - `period`: `['required', 'integer', 'min:1', 'max:12']`
    - `amount`: `['required', 'numeric', 'gt:0', 'max:9999999999999']`
    - `comment`: `['nullable', 'string', 'max:1000']`

#### Response Schema (Status: 204, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $version`
- **Service / Action Calls**: `$this->revisions->transfer()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/budgeting/versions/{id}/variance`

- **Route Name**: `api.v1.budgeting.versions.variance`
- **Action**: `Modules\Budgeting\Http\Controllers\VarianceController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `through_period`: `['nullable', 'integer', 'min:1', 'max:12']`
  - `group_by`: `['nullable', Rule::in(VarianceService::GroupBy)]`
  - `account_id`: `['nullable', 'uuid']`
  - `cost_center_id`: `['nullable', 'uuid']`
  - `project_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $this->variance->variance($version, (int) ($filters['through_period'] ?? BudgetPeriods::Count), (string) ($filters['group_by'] ?? 'account'), $filters)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $version`
- **Service / Action Calls**: `$this->variance->variance()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/budgeting/versions/{id}/variance/decomposition`

- **Route Name**: `api.v1.budgeting.versions.variance.decomposition`
- **Action**: `Modules\Budgeting\Http\Controllers\VarianceController@decomposition`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:budgeting`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `through_period`: `['nullable', 'integer', 'min:1', 'max:12']`
  - `group_by`: `['nullable', Rule::in(VolumePriceVarianceService::GroupBy)]`
  - `account_id`: `['nullable', 'uuid']`
  - `cost_center_id`: `['nullable', 'uuid']`
  - `project_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $this->volumePrice->decompose($version, (int) ($filters['through_period'] ?? BudgetPeriods::Count), (string) ($filters['group_by'] ?? 'account'), $filters)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $version`
- **Service / Action Calls**: `$this->volumePrice->decompose()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

