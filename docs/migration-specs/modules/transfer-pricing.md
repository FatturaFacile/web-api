# Modulo: TRANSFER PRICING

Totale endpoint: **47**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/responsibility-centers` | `responsibility-centers.index` | `Modules\TransferPricing\Http\Controllers\ResponsibilityCenterController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:responsibility_centers` |
| `POST` | `/api/v1/responsibility-centers` | `responsibility-centers.store` | `Modules\TransferPricing\Http\Controllers\ResponsibilityCenterController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:responsibility_centers` |
| `GET|HEAD` | `/api/v1/responsibility-centers/dictionary` | `responsibility-centers.dictionary` | `Modules\TransferPricing\Http\Controllers\LookupController@responsibilityCenters` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:responsibility_centers` |
| `GET|HEAD` | `/api/v1/responsibility-centers/internal-transfers` | `responsibility-centers.transfers.index` | `Modules\TransferPricing\Http\Controllers\ResponsibilityCenterController@transfers` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:responsibility_centers` |
| `POST` | `/api/v1/responsibility-centers/internal-transfers` | `responsibility-centers.transfers.store` | `Modules\TransferPricing\Http\Controllers\ResponsibilityCenterController@storeTransfer` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:responsibility_centers` |
| `DELETE` | `/api/v1/responsibility-centers/internal-transfers/{id}` | `responsibility-centers.transfers.destroy` | `Modules\TransferPricing\Http\Controllers\ResponsibilityCenterController@destroyTransfer` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:responsibility_centers` |
| `GET|HEAD` | `/api/v1/responsibility-centers/pnl-overview` | `responsibility-centers.pnl-overview` | `Modules\TransferPricing\Http\Controllers\ResponsibilityCenterController@overview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:responsibility_centers` |
| `GET|HEAD` | `/api/v1/responsibility-centers/tree` | `responsibility-centers.tree` | `Modules\TransferPricing\Http\Controllers\ResponsibilityCenterController@tree` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:responsibility_centers` |
| `GET|HEAD` | `/api/v1/responsibility-centers/{id}` | `responsibility-centers.show` | `Modules\TransferPricing\Http\Controllers\ResponsibilityCenterController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:responsibility_centers` |
| `PUT` | `/api/v1/responsibility-centers/{id}` | `responsibility-centers.update` | `Modules\TransferPricing\Http\Controllers\ResponsibilityCenterController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:responsibility_centers` |
| `DELETE` | `/api/v1/responsibility-centers/{id}` | `responsibility-centers.destroy` | `Modules\TransferPricing\Http\Controllers\ResponsibilityCenterController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:responsibility_centers` |
| `GET|HEAD` | `/api/v1/responsibility-centers/{id}/pnl` | `responsibility-centers.pnl` | `Modules\TransferPricing\Http\Controllers\ResponsibilityCenterController@pnl` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:responsibility_centers` |
| `GET|HEAD` | `/api/v1/transfer-pricing/agreements` | `transfer-pricing.agreements.index` | `Modules\TransferPricing\Http\Controllers\AgreementController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transfer_pricing` |
| `POST` | `/api/v1/transfer-pricing/agreements` | `transfer-pricing.agreements.store` | `Modules\TransferPricing\Http\Controllers\AgreementController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transfer_pricing` |
| `GET|HEAD` | `/api/v1/transfer-pricing/agreements/{id}` | `transfer-pricing.agreements.show` | `Modules\TransferPricing\Http\Controllers\AgreementController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transfer_pricing` |
| `PUT` | `/api/v1/transfer-pricing/agreements/{id}` | `transfer-pricing.agreements.update` | `Modules\TransferPricing\Http\Controllers\AgreementController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transfer_pricing` |
| `DELETE` | `/api/v1/transfer-pricing/agreements/{id}` | `transfer-pricing.agreements.destroy` | `Modules\TransferPricing\Http\Controllers\AgreementController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transfer_pricing` |
| `POST` | `/api/v1/transfer-pricing/agreements/{id}/activate` | `transfer-pricing.agreements.activate` | `Modules\TransferPricing\Http\Controllers\AgreementController@activate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transfer_pricing` |
| `POST` | `/api/v1/transfer-pricing/agreements/{id}/attachment` | `transfer-pricing.agreements.attach` | `Modules\TransferPricing\Http\Controllers\AgreementController@attach` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transfer_pricing` |
| `GET|HEAD` | `/api/v1/transfer-pricing/agreements/{id}/attachment` | `transfer-pricing.agreements.attachment` | `Modules\TransferPricing\Http\Controllers\AgreementController@attachment` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transfer_pricing` |
| `POST` | `/api/v1/transfer-pricing/agreements/{id}/benefit-test` | `transfer-pricing.agreements.benefit-test` | `Modules\TransferPricing\Http\Controllers\AgreementController@benefitTest` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transfer_pricing` |
| `POST` | `/api/v1/transfer-pricing/agreements/{id}/suspend` | `transfer-pricing.agreements.suspend` | `Modules\TransferPricing\Http\Controllers\AgreementController@suspend` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transfer_pricing` |
| `POST` | `/api/v1/transfer-pricing/agreements/{id}/year-end-adjustment` | `transfer-pricing.year-end.store` | `Modules\TransferPricing\Http\Controllers\CorridorController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transfer_pricing` |
| `POST` | `/api/v1/transfer-pricing/agreements/{id}/year-end-adjustment/preview` | `transfer-pricing.year-end.preview` | `Modules\TransferPricing\Http\Controllers\CorridorController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transfer_pricing` |
| `GET|HEAD` | `/api/v1/transfer-pricing/benchmarks` | `transfer-pricing.benchmarks.index` | `Modules\TransferPricing\Http\Controllers\BenchmarkController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transfer_pricing` |
| `POST` | `/api/v1/transfer-pricing/benchmarks` | `transfer-pricing.benchmarks.store` | `Modules\TransferPricing\Http\Controllers\BenchmarkController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transfer_pricing` |
| `PUT` | `/api/v1/transfer-pricing/benchmarks/{id}` | `transfer-pricing.benchmarks.update` | `Modules\TransferPricing\Http\Controllers\BenchmarkController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transfer_pricing` |
| `DELETE` | `/api/v1/transfer-pricing/benchmarks/{id}` | `transfer-pricing.benchmarks.destroy` | `Modules\TransferPricing\Http\Controllers\BenchmarkController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transfer_pricing` |
| `GET|HEAD` | `/api/v1/transfer-pricing/corridor-monitor` | `transfer-pricing.corridor-monitor` | `Modules\TransferPricing\Http\Controllers\CorridorController@monitor` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transfer_pricing` |
| `GET|HEAD` | `/api/v1/transfer-pricing/dictionary` | `transfer-pricing.dictionary` | `Modules\TransferPricing\Http\Controllers\LookupController@transferPricing` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transfer_pricing` |
| `GET|HEAD` | `/api/v1/transfer-pricing/dossiers` | `transfer-pricing.dossiers.index` | `Modules\TransferPricing\Http\Controllers\DossierController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transfer_pricing` |
| `GET|HEAD` | `/api/v1/transfer-pricing/dossiers/fiscal-year/{year}` | `transfer-pricing.dossiers.fiscal-year` | `Modules\TransferPricing\Http\Controllers\DossierController@fiscalYear` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transfer_pricing` |
| `POST` | `/api/v1/transfer-pricing/dossiers/fiscal-year/{year}/generate` | `transfer-pricing.dossiers.fiscal-year.generate` | `Modules\TransferPricing\Http\Controllers\DossierController@generateFiscalYear` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transfer_pricing` |
| `GET|HEAD` | `/api/v1/transfer-pricing/dossiers/{id}` | `transfer-pricing.dossiers.show` | `Modules\TransferPricing\Http\Controllers\DossierController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transfer_pricing` |
| `GET|HEAD` | `/api/v1/transfer-pricing/dossiers/{id}/export` | `transfer-pricing.dossiers.export` | `Modules\TransferPricing\Http\Controllers\DossierController@export` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transfer_pricing` |
| `POST` | `/api/v1/transfer-pricing/dossiers/{id}/verify` | `transfer-pricing.dossiers.verify` | `Modules\TransferPricing\Http\Controllers\DossierController@verify` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transfer_pricing` |
| `GET|HEAD` | `/api/v1/transfer-pricing/runs` | `transfer-pricing.runs.index` | `Modules\TransferPricing\Http\Controllers\RunController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transfer_pricing` |
| `POST` | `/api/v1/transfer-pricing/runs` | `transfer-pricing.runs.store` | `Modules\TransferPricing\Http\Controllers\RunController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transfer_pricing` |
| `POST` | `/api/v1/transfer-pricing/runs/preview` | `transfer-pricing.runs.preview` | `Modules\TransferPricing\Http\Controllers\RunController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transfer_pricing` |
| `GET|HEAD` | `/api/v1/transfer-pricing/runs/{id}` | `transfer-pricing.runs.show` | `Modules\TransferPricing\Http\Controllers\RunController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transfer_pricing` |
| `POST` | `/api/v1/transfer-pricing/runs/{id}/approve` | `transfer-pricing.runs.approve` | `Modules\TransferPricing\Http\Controllers\RunController@approve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transfer_pricing` |
| `GET|HEAD` | `/api/v1/transfer-pricing/runs/{id}/dossier` | `transfer-pricing.runs.dossier` | `Modules\TransferPricing\Http\Controllers\DossierController@forRun` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transfer_pricing` |
| `POST` | `/api/v1/transfer-pricing/runs/{id}/dossier/generate` | `transfer-pricing.runs.dossier.generate` | `Modules\TransferPricing\Http\Controllers\DossierController@generateForRun` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transfer_pricing` |
| `GET|HEAD` | `/api/v1/transfer-pricing/runs/{id}/lines` | `transfer-pricing.runs.lines` | `Modules\TransferPricing\Http\Controllers\RunController@lines` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transfer_pricing` |
| `PUT` | `/api/v1/transfer-pricing/runs/{id}/lines/reclassify` | `transfer-pricing.runs.reclassify` | `Modules\TransferPricing\Http\Controllers\RunController@reclassify` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transfer_pricing` |
| `POST` | `/api/v1/transfer-pricing/runs/{id}/recalculate` | `transfer-pricing.runs.recalculate` | `Modules\TransferPricing\Http\Controllers\RunController@recalculate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transfer_pricing` |
| `POST` | `/api/v1/transfer-pricing/runs/{id}/reverse` | `transfer-pricing.runs.reverse` | `Modules\TransferPricing\Http\Controllers\RunController@reverse` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transfer_pricing` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/responsibility-centers`

- **Route Name**: `responsibility-centers.index`
- **Action**: `Modules\TransferPricing\Http\Controllers\ResponsibilityCenterController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:responsibility_centers`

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

### `POST /api/v1/responsibility-centers`

- **Route Name**: `responsibility-centers.store`
- **Action**: `Modules\TransferPricing\Http\Controllers\ResponsibilityCenterController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:responsibility_centers`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TransferPricing\Http\Requests\SaveResponsibilityCenterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `parent_id`: `['nullable', 'uuid']`
    - `company_id`: `['nullable', 'uuid']`
    - `analytical_cost_center_id`: `['nullable', 'uuid']`
    - `code`: `[$required, 'string', 'max:40', Rule::unique('rc_responsibility_centers', 'code')->where('tenant_id', $tenantId)->whereNull('deleted_at')->ignore($this->route('id'))]`
    - `name`: `[$required, 'string', 'max:160']`
    - `description`: `['nullable', 'string', 'max:5000']`
    - `center_type`: `[$required, Rule::enum(CenterType::class)]`
    - `manager_user_id`: `['nullable', 'uuid']`
    - `manager_name`: `['nullable', 'string', 'max:160']`
    - `currency`: `['nullable', Rule::in(['CHF', 'EUR'])]`
    - `invested_capital`: `['nullable', 'numeric', 'min:0', 'max:999999999999']`
    - `internal_transfer_pricing_rule`: `['nullable', Rule::enum(InternalPricingRule::class)]`
    - `internal_markup_pct`: `['nullable', 'numeric', 'min:0', 'max:1000']`
    - `is_active`: `['nullable', 'boolean']`
    - `valid_from`: `['nullable', 'date']`
    - `valid_to`: `['nullable', 'date', 'after_or_equal:valid_from']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\TransferPricing\Http\Resources\CenterResource`
  - `id`: `(string) $this->getKey()`
  - `parent_id`: `$this->parent_id`
  - `company_id`: `$this->company_id`
  - `analytical_cost_center_id`: `$this->analytical_cost_center_id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `center_type`: `$this->center_type->value`
  - `manager_user_id`: `$this->manager_user_id`
  - `manager_name`: `$this->manager_name`
  - `currency`: `$this->currency`
  - `invested_capital`: `(string) $this->invested_capital`
  - `internal_transfer_pricing_rule`: `$this->internal_transfer_pricing_rule->value`
  - `internal_markup_pct`: `(string) $this->internal_markup_pct`
  - `is_active`: `$this->is_active`
  - `valid_from`: `$this->valid_from?->toDateString()`
  - `valid_to`: `$this->valid_to?->toDateString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/responsibility-centers/dictionary`

- **Route Name**: `responsibility-centers.dictionary`
- **Action**: `Modules\TransferPricing\Http\Controllers\LookupController@responsibilityCenters`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:responsibility_centers`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($dictionary->responsibilityCenters(), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/responsibility-centers/internal-transfers`

- **Route Name**: `responsibility-centers.transfers.index`
- **Action**: `Modules\TransferPricing\Http\Controllers\ResponsibilityCenterController@transfers`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:responsibility_centers`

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

### `POST /api/v1/responsibility-centers/internal-transfers`

- **Route Name**: `responsibility-centers.transfers.store`
- **Action**: `Modules\TransferPricing\Http\Controllers\ResponsibilityCenterController@storeTransfer`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:responsibility_centers`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TransferPricing\Http\Requests\SaveInternalTransferRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `from_center_id`: `['required', 'uuid']`
    - `to_center_id`: `['required', 'uuid', 'different:from_center_id']`
    - `transfer_date`: `['required', 'date']`
    - `description`: `['required', 'string', 'max:255']`
    - `quantity`: `['nullable', 'numeric', 'gt:0', 'max:999999999']`
    - `unit_cost`: `['required', 'numeric', 'min:0', 'max:999999999']`
    - `pricing_rule`: `['nullable', Rule::enum(InternalPricingRule::class)]`
    - `markup_pct`: `['nullable', 'numeric', 'min:0', 'max:1000']`
    - `transfer_price`: `['nullable', 'numeric', 'min:0', 'max:999999999']`
    - `reference`: `['nullable', 'string', 'max:120']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\TransferPricing\Http\Resources\TransferResource`
  - `id`: `(string) $this->getKey()`
  - `from_center_id`: `(string) $this->from_center_id`
  - `from_center_code`: `$this->fromCenter?->code`
  - `from_center_name`: `$this->fromCenter?->name`
  - `to_center_id`: `(string) $this->to_center_id`
  - `to_center_code`: `$this->toCenter?->code`
  - `to_center_name`: `$this->toCenter?->name`
  - `transfer_date`: `$this->transfer_date->toDateString()`
  - `description`: `$this->description`
  - `quantity`: `(string) $this->quantity`
  - `unit_cost`: `(string) $this->unit_cost`
  - `pricing_rule`: `$this->pricing_rule->value`
  - `markup_pct`: `(string) $this->markup_pct`
  - `standard_cost_amount`: `(string) $this->standard_cost_amount`
  - `amount`: `(string) $this->amount`
  - `currency`: `$this->currency`
  - `reference`: `$this->reference`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `DELETE /api/v1/responsibility-centers/internal-transfers/{id}`

- **Route Name**: `responsibility-centers.transfers.destroy`
- **Action**: `Modules\TransferPricing\Http\Controllers\ResponsibilityCenterController@destroyTransfer`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:responsibility_centers`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TransferPricing\Http\Requests\ActionRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse(null, $this->message('transfer_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/responsibility-centers/pnl-overview`

- **Route Name**: `responsibility-centers.pnl-overview`
- **Action**: `Modules\TransferPricing\Http\Controllers\ResponsibilityCenterController@overview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:responsibility_centers`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `from`
  - `to`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($ledger->overview($from, $to), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/responsibility-centers/tree`

- **Route Name**: `responsibility-centers.tree`
- **Action**: `Modules\TransferPricing\Http\Controllers\ResponsibilityCenterController@tree`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:responsibility_centers`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($this->nest($service->tree()), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/responsibility-centers/{id}`

- **Route Name**: `responsibility-centers.show`
- **Action**: `Modules\TransferPricing\Http\Controllers\ResponsibilityCenterController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:responsibility_centers`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\TransferPricing\Http\Resources\CenterResource`
  - `id`: `(string) $this->getKey()`
  - `parent_id`: `$this->parent_id`
  - `company_id`: `$this->company_id`
  - `analytical_cost_center_id`: `$this->analytical_cost_center_id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `center_type`: `$this->center_type->value`
  - `manager_user_id`: `$this->manager_user_id`
  - `manager_name`: `$this->manager_name`
  - `currency`: `$this->currency`
  - `invested_capital`: `(string) $this->invested_capital`
  - `internal_transfer_pricing_rule`: `$this->internal_transfer_pricing_rule->value`
  - `internal_markup_pct`: `(string) $this->internal_markup_pct`
  - `is_active`: `$this->is_active`
  - `valid_from`: `$this->valid_from?->toDateString()`
  - `valid_to`: `$this->valid_to?->toDateString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/responsibility-centers/{id}`

- **Route Name**: `responsibility-centers.update`
- **Action**: `Modules\TransferPricing\Http\Controllers\ResponsibilityCenterController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:responsibility_centers`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TransferPricing\Http\Requests\SaveResponsibilityCenterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `parent_id`: `['nullable', 'uuid']`
    - `company_id`: `['nullable', 'uuid']`
    - `analytical_cost_center_id`: `['nullable', 'uuid']`
    - `code`: `[$required, 'string', 'max:40', Rule::unique('rc_responsibility_centers', 'code')->where('tenant_id', $tenantId)->whereNull('deleted_at')->ignore($this->route('id'))]`
    - `name`: `[$required, 'string', 'max:160']`
    - `description`: `['nullable', 'string', 'max:5000']`
    - `center_type`: `[$required, Rule::enum(CenterType::class)]`
    - `manager_user_id`: `['nullable', 'uuid']`
    - `manager_name`: `['nullable', 'string', 'max:160']`
    - `currency`: `['nullable', Rule::in(['CHF', 'EUR'])]`
    - `invested_capital`: `['nullable', 'numeric', 'min:0', 'max:999999999999']`
    - `internal_transfer_pricing_rule`: `['nullable', Rule::enum(InternalPricingRule::class)]`
    - `internal_markup_pct`: `['nullable', 'numeric', 'min:0', 'max:1000']`
    - `is_active`: `['nullable', 'boolean']`
    - `valid_from`: `['nullable', 'date']`
    - `valid_to`: `['nullable', 'date', 'after_or_equal:valid_from']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\TransferPricing\Http\Resources\CenterResource`
  - `id`: `(string) $this->getKey()`
  - `parent_id`: `$this->parent_id`
  - `company_id`: `$this->company_id`
  - `analytical_cost_center_id`: `$this->analytical_cost_center_id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `center_type`: `$this->center_type->value`
  - `manager_user_id`: `$this->manager_user_id`
  - `manager_name`: `$this->manager_name`
  - `currency`: `$this->currency`
  - `invested_capital`: `(string) $this->invested_capital`
  - `internal_transfer_pricing_rule`: `$this->internal_transfer_pricing_rule->value`
  - `internal_markup_pct`: `(string) $this->internal_markup_pct`
  - `is_active`: `$this->is_active`
  - `valid_from`: `$this->valid_from?->toDateString()`
  - `valid_to`: `$this->valid_to?->toDateString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/responsibility-centers/{id}`

- **Route Name**: `responsibility-centers.destroy`
- **Action**: `Modules\TransferPricing\Http\Controllers\ResponsibilityCenterController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:responsibility_centers`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TransferPricing\Http\Requests\ActionRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse(null, $this->message('center_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/responsibility-centers/{id}/pnl`

- **Route Name**: `responsibility-centers.pnl`
- **Action**: `Modules\TransferPricing\Http\Controllers\ResponsibilityCenterController@pnl`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:responsibility_centers`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `from`
  - `to`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($ledger->pnl($id, $from, $to), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/transfer-pricing/agreements`

- **Route Name**: `transfer-pricing.agreements.index`
- **Action**: `Modules\TransferPricing\Http\Controllers\AgreementController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transfer_pricing`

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

### `POST /api/v1/transfer-pricing/agreements`

- **Route Name**: `transfer-pricing.agreements.store`
- **Action**: `Modules\TransferPricing\Http\Controllers\AgreementController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transfer_pricing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TransferPricing\Http\Requests\SaveAgreementRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `group_id`: `['nullable', 'uuid']`
    - `provider_company_id`: `['nullable', 'uuid']`
    - `recipient_company_id`: `['nullable', 'uuid']`
    - `recipient_tenant_id`: `[$required, 'uuid', 'exists:tenants,id', Rule::notIn([(string) $tenantId])]`
    - `recipient_contact_id`: `['nullable', 'uuid']`
    - `contract_code`: `[$required, 'string', 'max:40', Rule::unique('tp_intercompany_agreements', 'contract_code')->where('tenant_id', $tenantId)->whereNull('deleted_at')->ignore($this->route('id'))]`
    - `title`: `[$required, 'string', 'max:200']`
    - `service_category`: `[$required, Rule::enum(ServiceCategory::class)]`
    - `tp_method`: `[$required, Rule::enum(TpMethod::class)]`
    - `markup_percentage`: `[$required, 'numeric', 'min:0', 'max:100']`
    - `allocation_driver`: `[$required, Rule::enum(AllocationDriver::class)]`
    - `driver_certified_values`: `['nullable', 'array']`
    - `driver_certified_values.value`: `['nullable', 'numeric', 'min:0']`
    - `driver_certified_values.certified_by`: `['nullable', 'string', 'max:160']`
    - `driver_certified_values.certified_at`: `['nullable', 'date']`
    - `driver_certified_values.period`: `['nullable', 'string', 'max:60']`
    - `driver_certified_values.source`: `['nullable', 'string', 'max:255']`
    - `benefit_test_description`: `['nullable', 'string', 'max:5000']`
    - `shared_cost_center_ids`: `['nullable', 'array']`
    - `shared_cost_center_ids.*`: `['uuid']`
    - `classification_rules`: `['nullable', 'array', 'max:50']`
    - `classification_rules.*.classification`: `['required', Rule::enum(CostClassification::class)]`
    - `classification_rules.*.match`: `['required', 'array', 'min:1']`
    - `classification_rules.*.match.cost_center_id`: `['nullable', 'uuid']`
    - `classification_rules.*.match.nature_type`: `['nullable', 'string', 'max:40']`
    - `classification_rules.*.match.source_type`: `['nullable', 'string', 'max:40']`
    - `classification_rules.*.match.account_code`: `['nullable', 'string', 'max:40']`
    - `classification_rules.*.match.keyword`: `['nullable', 'string', 'max:120']`
    - `currency`: `['nullable', Rule::in(['CHF', 'EUR'])]`
    - `vat_rate`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `jurisdiction_axis`: `['nullable', Rule::enum(JurisdictionAxis::class)]`
    - `effective_from`: `[$required, 'date']`
    - `effective_to`: `['nullable', 'date', 'after_or_equal:effective_from']`
    - `notes`: `['nullable', 'string', 'max:5000']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\TransferPricing\Http\Resources\AgreementResource`
  - `id`: `(string) $this->getKey()`
  - `group_id`: `$this->group_id`
  - `provider_company_id`: `$this->provider_company_id`
  - `provider_tenant_id`: `(string) $this->provider_tenant_id`
  - `provider_name`: `$this->entityName((string) $this->provider_tenant_id)`
  - `recipient_company_id`: `$this->recipient_company_id`
  - `recipient_tenant_id`: `(string) $this->recipient_tenant_id`
  - `recipient_name`: `$this->entityName((string) $this->recipient_tenant_id)`
  - `recipient_contact_id`: `$this->recipient_contact_id`
  - `contract_code`: `$this->contract_code`
  - `title`: `$this->title`
  - `service_category`: `$this->service_category->value`
  - `tp_method`: `$this->tp_method->value`
  - `markup_percentage`: `(string) $this->markup_percentage`
  - `allocation_driver`: `$this->allocation_driver->value`
  - `driver_certified_values`: `$this->driver_certified_values`
  - `benefit_test_description`: `$this->benefit_test_description`
  - `benefit_test_verified`: `$this->benefit_test_verified`
  - `benefit_test_checklist`: `$this->benefit_test_checklist`
  - `shared_cost_center_ids`: `$this->shared_cost_center_ids ?? []`
  - `classification_rules`: `$this->classification_rules`
  - `currency`: `$this->currency`
  - `vat_rate`: `(string) $this->vat_rate`
  - `jurisdiction_axis`: `$this->jurisdiction_axis->value`
  - `effective_from`: `$this->effective_from->toDateString()`
  - `effective_to`: `$this->effective_to?->toDateString()`
  - `status`: `$this->status->value`
  - `contract_attachment_path`: `$this->contract_attachment_path`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/transfer-pricing/agreements/{id}`

- **Route Name**: `transfer-pricing.agreements.show`
- **Action**: `Modules\TransferPricing\Http\Controllers\AgreementController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transfer_pricing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\TransferPricing\Http\Resources\AgreementResource`
  - `id`: `(string) $this->getKey()`
  - `group_id`: `$this->group_id`
  - `provider_company_id`: `$this->provider_company_id`
  - `provider_tenant_id`: `(string) $this->provider_tenant_id`
  - `provider_name`: `$this->entityName((string) $this->provider_tenant_id)`
  - `recipient_company_id`: `$this->recipient_company_id`
  - `recipient_tenant_id`: `(string) $this->recipient_tenant_id`
  - `recipient_name`: `$this->entityName((string) $this->recipient_tenant_id)`
  - `recipient_contact_id`: `$this->recipient_contact_id`
  - `contract_code`: `$this->contract_code`
  - `title`: `$this->title`
  - `service_category`: `$this->service_category->value`
  - `tp_method`: `$this->tp_method->value`
  - `markup_percentage`: `(string) $this->markup_percentage`
  - `allocation_driver`: `$this->allocation_driver->value`
  - `driver_certified_values`: `$this->driver_certified_values`
  - `benefit_test_description`: `$this->benefit_test_description`
  - `benefit_test_verified`: `$this->benefit_test_verified`
  - `benefit_test_checklist`: `$this->benefit_test_checklist`
  - `shared_cost_center_ids`: `$this->shared_cost_center_ids ?? []`
  - `classification_rules`: `$this->classification_rules`
  - `currency`: `$this->currency`
  - `vat_rate`: `(string) $this->vat_rate`
  - `jurisdiction_axis`: `$this->jurisdiction_axis->value`
  - `effective_from`: `$this->effective_from->toDateString()`
  - `effective_to`: `$this->effective_to?->toDateString()`
  - `status`: `$this->status->value`
  - `contract_attachment_path`: `$this->contract_attachment_path`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/transfer-pricing/agreements/{id}`

- **Route Name**: `transfer-pricing.agreements.update`
- **Action**: `Modules\TransferPricing\Http\Controllers\AgreementController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transfer_pricing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TransferPricing\Http\Requests\SaveAgreementRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `group_id`: `['nullable', 'uuid']`
    - `provider_company_id`: `['nullable', 'uuid']`
    - `recipient_company_id`: `['nullable', 'uuid']`
    - `recipient_tenant_id`: `[$required, 'uuid', 'exists:tenants,id', Rule::notIn([(string) $tenantId])]`
    - `recipient_contact_id`: `['nullable', 'uuid']`
    - `contract_code`: `[$required, 'string', 'max:40', Rule::unique('tp_intercompany_agreements', 'contract_code')->where('tenant_id', $tenantId)->whereNull('deleted_at')->ignore($this->route('id'))]`
    - `title`: `[$required, 'string', 'max:200']`
    - `service_category`: `[$required, Rule::enum(ServiceCategory::class)]`
    - `tp_method`: `[$required, Rule::enum(TpMethod::class)]`
    - `markup_percentage`: `[$required, 'numeric', 'min:0', 'max:100']`
    - `allocation_driver`: `[$required, Rule::enum(AllocationDriver::class)]`
    - `driver_certified_values`: `['nullable', 'array']`
    - `driver_certified_values.value`: `['nullable', 'numeric', 'min:0']`
    - `driver_certified_values.certified_by`: `['nullable', 'string', 'max:160']`
    - `driver_certified_values.certified_at`: `['nullable', 'date']`
    - `driver_certified_values.period`: `['nullable', 'string', 'max:60']`
    - `driver_certified_values.source`: `['nullable', 'string', 'max:255']`
    - `benefit_test_description`: `['nullable', 'string', 'max:5000']`
    - `shared_cost_center_ids`: `['nullable', 'array']`
    - `shared_cost_center_ids.*`: `['uuid']`
    - `classification_rules`: `['nullable', 'array', 'max:50']`
    - `classification_rules.*.classification`: `['required', Rule::enum(CostClassification::class)]`
    - `classification_rules.*.match`: `['required', 'array', 'min:1']`
    - `classification_rules.*.match.cost_center_id`: `['nullable', 'uuid']`
    - `classification_rules.*.match.nature_type`: `['nullable', 'string', 'max:40']`
    - `classification_rules.*.match.source_type`: `['nullable', 'string', 'max:40']`
    - `classification_rules.*.match.account_code`: `['nullable', 'string', 'max:40']`
    - `classification_rules.*.match.keyword`: `['nullable', 'string', 'max:120']`
    - `currency`: `['nullable', Rule::in(['CHF', 'EUR'])]`
    - `vat_rate`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `jurisdiction_axis`: `['nullable', Rule::enum(JurisdictionAxis::class)]`
    - `effective_from`: `[$required, 'date']`
    - `effective_to`: `['nullable', 'date', 'after_or_equal:effective_from']`
    - `notes`: `['nullable', 'string', 'max:5000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\TransferPricing\Http\Resources\AgreementResource`
  - `id`: `(string) $this->getKey()`
  - `group_id`: `$this->group_id`
  - `provider_company_id`: `$this->provider_company_id`
  - `provider_tenant_id`: `(string) $this->provider_tenant_id`
  - `provider_name`: `$this->entityName((string) $this->provider_tenant_id)`
  - `recipient_company_id`: `$this->recipient_company_id`
  - `recipient_tenant_id`: `(string) $this->recipient_tenant_id`
  - `recipient_name`: `$this->entityName((string) $this->recipient_tenant_id)`
  - `recipient_contact_id`: `$this->recipient_contact_id`
  - `contract_code`: `$this->contract_code`
  - `title`: `$this->title`
  - `service_category`: `$this->service_category->value`
  - `tp_method`: `$this->tp_method->value`
  - `markup_percentage`: `(string) $this->markup_percentage`
  - `allocation_driver`: `$this->allocation_driver->value`
  - `driver_certified_values`: `$this->driver_certified_values`
  - `benefit_test_description`: `$this->benefit_test_description`
  - `benefit_test_verified`: `$this->benefit_test_verified`
  - `benefit_test_checklist`: `$this->benefit_test_checklist`
  - `shared_cost_center_ids`: `$this->shared_cost_center_ids ?? []`
  - `classification_rules`: `$this->classification_rules`
  - `currency`: `$this->currency`
  - `vat_rate`: `(string) $this->vat_rate`
  - `jurisdiction_axis`: `$this->jurisdiction_axis->value`
  - `effective_from`: `$this->effective_from->toDateString()`
  - `effective_to`: `$this->effective_to?->toDateString()`
  - `status`: `$this->status->value`
  - `contract_attachment_path`: `$this->contract_attachment_path`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/transfer-pricing/agreements/{id}`

- **Route Name**: `transfer-pricing.agreements.destroy`
- **Action**: `Modules\TransferPricing\Http\Controllers\AgreementController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transfer_pricing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TransferPricing\Http\Requests\ActionRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse(null, $this->message('agreement_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/transfer-pricing/agreements/{id}/activate`

- **Route Name**: `transfer-pricing.agreements.activate`
- **Action**: `Modules\TransferPricing\Http\Controllers\AgreementController@activate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transfer_pricing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TransferPricing\Http\Requests\ActionRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\TransferPricing\Http\Resources\AgreementResource`
  - `id`: `(string) $this->getKey()`
  - `group_id`: `$this->group_id`
  - `provider_company_id`: `$this->provider_company_id`
  - `provider_tenant_id`: `(string) $this->provider_tenant_id`
  - `provider_name`: `$this->entityName((string) $this->provider_tenant_id)`
  - `recipient_company_id`: `$this->recipient_company_id`
  - `recipient_tenant_id`: `(string) $this->recipient_tenant_id`
  - `recipient_name`: `$this->entityName((string) $this->recipient_tenant_id)`
  - `recipient_contact_id`: `$this->recipient_contact_id`
  - `contract_code`: `$this->contract_code`
  - `title`: `$this->title`
  - `service_category`: `$this->service_category->value`
  - `tp_method`: `$this->tp_method->value`
  - `markup_percentage`: `(string) $this->markup_percentage`
  - `allocation_driver`: `$this->allocation_driver->value`
  - `driver_certified_values`: `$this->driver_certified_values`
  - `benefit_test_description`: `$this->benefit_test_description`
  - `benefit_test_verified`: `$this->benefit_test_verified`
  - `benefit_test_checklist`: `$this->benefit_test_checklist`
  - `shared_cost_center_ids`: `$this->shared_cost_center_ids ?? []`
  - `classification_rules`: `$this->classification_rules`
  - `currency`: `$this->currency`
  - `vat_rate`: `(string) $this->vat_rate`
  - `jurisdiction_axis`: `$this->jurisdiction_axis->value`
  - `effective_from`: `$this->effective_from->toDateString()`
  - `effective_to`: `$this->effective_to?->toDateString()`
  - `status`: `$this->status->value`
  - `contract_attachment_path`: `$this->contract_attachment_path`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/transfer-pricing/agreements/{id}/attachment`

- **Route Name**: `transfer-pricing.agreements.attach`
- **Action**: `Modules\TransferPricing\Http\Controllers\AgreementController@attach`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transfer_pricing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TransferPricing\Http\Requests\AgreementAttachmentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `file`: `['required', 'file', 'mimes:pdf,png,jpg,jpeg,doc,docx', 'max:20480']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\TransferPricing\Http\Resources\AgreementResource`
  - `id`: `(string) $this->getKey()`
  - `group_id`: `$this->group_id`
  - `provider_company_id`: `$this->provider_company_id`
  - `provider_tenant_id`: `(string) $this->provider_tenant_id`
  - `provider_name`: `$this->entityName((string) $this->provider_tenant_id)`
  - `recipient_company_id`: `$this->recipient_company_id`
  - `recipient_tenant_id`: `(string) $this->recipient_tenant_id`
  - `recipient_name`: `$this->entityName((string) $this->recipient_tenant_id)`
  - `recipient_contact_id`: `$this->recipient_contact_id`
  - `contract_code`: `$this->contract_code`
  - `title`: `$this->title`
  - `service_category`: `$this->service_category->value`
  - `tp_method`: `$this->tp_method->value`
  - `markup_percentage`: `(string) $this->markup_percentage`
  - `allocation_driver`: `$this->allocation_driver->value`
  - `driver_certified_values`: `$this->driver_certified_values`
  - `benefit_test_description`: `$this->benefit_test_description`
  - `benefit_test_verified`: `$this->benefit_test_verified`
  - `benefit_test_checklist`: `$this->benefit_test_checklist`
  - `shared_cost_center_ids`: `$this->shared_cost_center_ids ?? []`
  - `classification_rules`: `$this->classification_rules`
  - `currency`: `$this->currency`
  - `vat_rate`: `(string) $this->vat_rate`
  - `jurisdiction_axis`: `$this->jurisdiction_axis->value`
  - `effective_from`: `$this->effective_from->toDateString()`
  - `effective_to`: `$this->effective_to?->toDateString()`
  - `status`: `$this->status->value`
  - `contract_attachment_path`: `$this->contract_attachment_path`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/transfer-pricing/agreements/{id}/attachment`

- **Route Name**: `transfer-pricing.agreements.attachment`
- **Action**: `Modules\TransferPricing\Http\Controllers\AgreementController@attachment`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transfer_pricing`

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

### `POST /api/v1/transfer-pricing/agreements/{id}/benefit-test`

- **Route Name**: `transfer-pricing.agreements.benefit-test`
- **Action**: `Modules\TransferPricing\Http\Controllers\AgreementController@benefitTest`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transfer_pricing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TransferPricing\Http\Requests\BenefitTestRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `verified`: `['required', 'boolean']`
    - `description`: `['nullable', 'string', 'max:5000']`
    - `checklist`: `['nullable', 'array']`
    - `checklist.*.key`: `['required', 'string', Rule::in(AgreementService::BENEFIT_CHECKLIST)]`
    - `checklist.*.checked`: `['required', 'boolean']`
    - `checklist.*.evidence_note`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\TransferPricing\Http\Resources\AgreementResource`
  - `id`: `(string) $this->getKey()`
  - `group_id`: `$this->group_id`
  - `provider_company_id`: `$this->provider_company_id`
  - `provider_tenant_id`: `(string) $this->provider_tenant_id`
  - `provider_name`: `$this->entityName((string) $this->provider_tenant_id)`
  - `recipient_company_id`: `$this->recipient_company_id`
  - `recipient_tenant_id`: `(string) $this->recipient_tenant_id`
  - `recipient_name`: `$this->entityName((string) $this->recipient_tenant_id)`
  - `recipient_contact_id`: `$this->recipient_contact_id`
  - `contract_code`: `$this->contract_code`
  - `title`: `$this->title`
  - `service_category`: `$this->service_category->value`
  - `tp_method`: `$this->tp_method->value`
  - `markup_percentage`: `(string) $this->markup_percentage`
  - `allocation_driver`: `$this->allocation_driver->value`
  - `driver_certified_values`: `$this->driver_certified_values`
  - `benefit_test_description`: `$this->benefit_test_description`
  - `benefit_test_verified`: `$this->benefit_test_verified`
  - `benefit_test_checklist`: `$this->benefit_test_checklist`
  - `shared_cost_center_ids`: `$this->shared_cost_center_ids ?? []`
  - `classification_rules`: `$this->classification_rules`
  - `currency`: `$this->currency`
  - `vat_rate`: `(string) $this->vat_rate`
  - `jurisdiction_axis`: `$this->jurisdiction_axis->value`
  - `effective_from`: `$this->effective_from->toDateString()`
  - `effective_to`: `$this->effective_to?->toDateString()`
  - `status`: `$this->status->value`
  - `contract_attachment_path`: `$this->contract_attachment_path`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/transfer-pricing/agreements/{id}/suspend`

- **Route Name**: `transfer-pricing.agreements.suspend`
- **Action**: `Modules\TransferPricing\Http\Controllers\AgreementController@suspend`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transfer_pricing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TransferPricing\Http\Requests\ActionRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\TransferPricing\Http\Resources\AgreementResource`
  - `id`: `(string) $this->getKey()`
  - `group_id`: `$this->group_id`
  - `provider_company_id`: `$this->provider_company_id`
  - `provider_tenant_id`: `(string) $this->provider_tenant_id`
  - `provider_name`: `$this->entityName((string) $this->provider_tenant_id)`
  - `recipient_company_id`: `$this->recipient_company_id`
  - `recipient_tenant_id`: `(string) $this->recipient_tenant_id`
  - `recipient_name`: `$this->entityName((string) $this->recipient_tenant_id)`
  - `recipient_contact_id`: `$this->recipient_contact_id`
  - `contract_code`: `$this->contract_code`
  - `title`: `$this->title`
  - `service_category`: `$this->service_category->value`
  - `tp_method`: `$this->tp_method->value`
  - `markup_percentage`: `(string) $this->markup_percentage`
  - `allocation_driver`: `$this->allocation_driver->value`
  - `driver_certified_values`: `$this->driver_certified_values`
  - `benefit_test_description`: `$this->benefit_test_description`
  - `benefit_test_verified`: `$this->benefit_test_verified`
  - `benefit_test_checklist`: `$this->benefit_test_checklist`
  - `shared_cost_center_ids`: `$this->shared_cost_center_ids ?? []`
  - `classification_rules`: `$this->classification_rules`
  - `currency`: `$this->currency`
  - `vat_rate`: `(string) $this->vat_rate`
  - `jurisdiction_axis`: `$this->jurisdiction_axis->value`
  - `effective_from`: `$this->effective_from->toDateString()`
  - `effective_to`: `$this->effective_to?->toDateString()`
  - `status`: `$this->status->value`
  - `contract_attachment_path`: `$this->contract_attachment_path`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/transfer-pricing/agreements/{id}/year-end-adjustment`

- **Route Name**: `transfer-pricing.year-end.store`
- **Action**: `Modules\TransferPricing\Http\Controllers\CorridorController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transfer_pricing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TransferPricing\Http\Requests\YearEndAdjustmentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `fiscal_year`: `['required', 'integer', 'min:2000', 'max:2100']`
    - `indicator`: `['nullable', Rule::enum(ProfitLevelIndicator::class)]`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\TransferPricing\Http\Resources\RunInvoiceResource`
  - `id`: `(string) $this->getKey()`
  - `run_id`: `(string) $this->run_id`
  - `agreement_id`: `(string) $this->agreement_id`
  - `recipient_tenant_id`: `(string) $this->recipient_tenant_id`
  - `recipient_name`: `$this->entityName((string) $this->recipient_tenant_id)`
  - `active_invoice_id`: `$this->active_invoice_id`
  - `active_invoice_number`: `$this->active_invoice_number`
  - `passive_invoice_id`: `$this->passive_invoice_id`
  - `transaction_link_id`: `$this->transaction_link_id`
  - `credit_note_id`: `$this->credit_note_id`
  - `status`: `$this->status->value`
  - `net_amount`: `(string) $this->net_amount`
  - `currency`: `$this->currency`
  - `error_message`: `$this->error_message`
- **JsonResource**: `Modules\TransferPricing\Http\Resources\RunResource`
  - `id`: `(string) $this->getKey()`
  - `run_code`: `$this->run_code`
  - `period_start`: `$this->period_start->toDateString()`
  - `period_end`: `$this->period_end->toDateString()`
  - `fiscal_year`: `$this->fiscal_year`
  - `period_kind`: `$this->period_kind`
  - `run_type`: `$this->run_type->value`
  - `status`: `$this->status->value`
  - `agreement_ids`: `$this->agreement_ids`
  - `provider_tenant_id`: `(string) $this->provider_tenant_id`
  - `total_raw_costs`: `(string) $this->total_raw_costs`
  - `excluded_shareholder_costs`: `(string) $this->excluded_shareholder_costs`
  - `passthrough_costs`: `(string) $this->passthrough_costs`
  - `eligible_cost_base`: `(string) $this->eligible_cost_base`
  - `applied_markup_amount`: `(string) $this->applied_markup_amount`
  - `total_recharge_amount`: `(string) $this->total_recharge_amount`
  - `currency`: `$this->currency`
  - `exchange_rate`: `(string) $this->exchange_rate`
  - `notes`: `$this->notes`
  - `reversal_reason`: `$this->reversal_reason`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
- **JsonResource**: `Modules\TransferPricing\Http\Resources\DossierResource`
  - `id`: `$this->exists ? (string) $this->getKey() : null`
  - `run_id`: `$this->run_id`
  - `run_code`: `$this->runCode($this->run_id)`
  - `fiscal_year`: `$this->fiscal_year`
  - `scope`: `$this->scope->value`
  - `status`: `$this->status->value`
  - `it_country_file`: `$this->it_country_file`
  - `ch_estv_dossier`: `$this->ch_estv_dossier`
  - `cost_base_reconciliation`: `$this->cost_base_reconciliation`
  - `benefit_test_evidence`: `$this->benefit_test_evidence`
  - `checksum`: `$this->checksum`
  - `generated_at`: `$this->generated_at->toIso8601String()`
  - `verified_by`: `$this->verified_by`
  - `verified_at`: `$this->verified_at?->toIso8601String()`
  - `verification_note`: `$this->verification_note`
  - `locked_at`: `$this->locked_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/transfer-pricing/agreements/{id}/year-end-adjustment/preview`

- **Route Name**: `transfer-pricing.year-end.preview`
- **Action**: `Modules\TransferPricing\Http\Controllers\CorridorController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transfer_pricing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TransferPricing\Http\Requests\YearEndAdjustmentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `fiscal_year`: `['required', 'integer', 'min:2000', 'max:2100']`
    - `indicator`: `['nullable', Rule::enum(ProfitLevelIndicator::class)]`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($service->adjustment($agreement, (int) $data['fiscal_year'], $this->indicator($data)), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/transfer-pricing/benchmarks`

- **Route Name**: `transfer-pricing.benchmarks.index`
- **Action**: `Modules\TransferPricing\Http\Controllers\BenchmarkController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transfer_pricing`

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

### `POST /api/v1/transfer-pricing/benchmarks`

- **Route Name**: `transfer-pricing.benchmarks.store`
- **Action**: `Modules\TransferPricing\Http\Controllers\BenchmarkController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transfer_pricing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TransferPricing\Http\Requests\SaveBenchmarkRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `service_category`: `[$required, Rule::enum(ServiceCategory::class)]`
    - `tp_method`: `[$required, Rule::enum(TpMethod::class)]`
    - `profit_level_indicator`: `[$required, Rule::enum(ProfitLevelIndicator::class)]`
    - `fiscal_year`: `[$required, 'integer', 'min:2000', 'max:2100']`
    - `jurisdiction_axis`: `[$required, Rule::enum(JurisdictionAxis::class)]`
    - `study_reference`: `[$required, 'string', 'max:255']`
    - `sample_size`: `['nullable', 'integer', 'min:0', 'max:100000']`
    - `min_value`: `[$required, 'numeric', 'min:-1000', 'max:100000']`
    - `q1_value`: `[$required, 'numeric', 'gte:min_value', 'max:100000']`
    - `median_value`: `[$required, 'numeric', 'gte:q1_value', 'max:100000']`
    - `q3_value`: `[$required, 'numeric', 'gte:median_value', 'max:100000']`
    - `max_value`: `[$required, 'numeric', 'gte:q3_value', 'max:100000']`
    - `notes`: `['nullable', 'string', 'max:5000']`
    - `is_active`: `['nullable', 'boolean']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\TransferPricing\Http\Resources\BenchmarkResource`
  - `id`: `(string) $this->getKey()`
  - `is_global`: `$this->isGlobal()`
  - `service_category`: `$this->service_category->value`
  - `tp_method`: `$this->tp_method->value`
  - `profit_level_indicator`: `$this->profit_level_indicator->value`
  - `fiscal_year`: `$this->fiscal_year`
  - `jurisdiction_axis`: `$this->jurisdiction_axis->value`
  - `study_reference`: `$this->study_reference`
  - `sample_size`: `$this->sample_size`
  - `min_value`: `(float) $this->min_value`
  - `q1_value`: `(float) $this->q1_value`
  - `median_value`: `(float) $this->median_value`
  - `q3_value`: `(float) $this->q3_value`
  - `max_value`: `(float) $this->max_value`
  - `notes`: `$this->notes`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `PUT /api/v1/transfer-pricing/benchmarks/{id}`

- **Route Name**: `transfer-pricing.benchmarks.update`
- **Action**: `Modules\TransferPricing\Http\Controllers\BenchmarkController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transfer_pricing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TransferPricing\Http\Requests\SaveBenchmarkRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `service_category`: `[$required, Rule::enum(ServiceCategory::class)]`
    - `tp_method`: `[$required, Rule::enum(TpMethod::class)]`
    - `profit_level_indicator`: `[$required, Rule::enum(ProfitLevelIndicator::class)]`
    - `fiscal_year`: `[$required, 'integer', 'min:2000', 'max:2100']`
    - `jurisdiction_axis`: `[$required, Rule::enum(JurisdictionAxis::class)]`
    - `study_reference`: `[$required, 'string', 'max:255']`
    - `sample_size`: `['nullable', 'integer', 'min:0', 'max:100000']`
    - `min_value`: `[$required, 'numeric', 'min:-1000', 'max:100000']`
    - `q1_value`: `[$required, 'numeric', 'gte:min_value', 'max:100000']`
    - `median_value`: `[$required, 'numeric', 'gte:q1_value', 'max:100000']`
    - `q3_value`: `[$required, 'numeric', 'gte:median_value', 'max:100000']`
    - `max_value`: `[$required, 'numeric', 'gte:q3_value', 'max:100000']`
    - `notes`: `['nullable', 'string', 'max:5000']`
    - `is_active`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\TransferPricing\Http\Resources\BenchmarkResource`
  - `id`: `(string) $this->getKey()`
  - `is_global`: `$this->isGlobal()`
  - `service_category`: `$this->service_category->value`
  - `tp_method`: `$this->tp_method->value`
  - `profit_level_indicator`: `$this->profit_level_indicator->value`
  - `fiscal_year`: `$this->fiscal_year`
  - `jurisdiction_axis`: `$this->jurisdiction_axis->value`
  - `study_reference`: `$this->study_reference`
  - `sample_size`: `$this->sample_size`
  - `min_value`: `(float) $this->min_value`
  - `q1_value`: `(float) $this->q1_value`
  - `median_value`: `(float) $this->median_value`
  - `q3_value`: `(float) $this->q3_value`
  - `max_value`: `(float) $this->max_value`
  - `notes`: `$this->notes`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/transfer-pricing/benchmarks/{id}`

- **Route Name**: `transfer-pricing.benchmarks.destroy`
- **Action**: `Modules\TransferPricing\Http\Controllers\BenchmarkController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transfer_pricing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TransferPricing\Http\Requests\ActionRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse(null, $this->message('benchmark_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/transfer-pricing/corridor-monitor`

- **Route Name**: `transfer-pricing.corridor-monitor`
- **Action**: `Modules\TransferPricing\Http\Controllers\CorridorController@monitor`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transfer_pricing`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `fiscal_year` (default: `(string`)
  - `as_of`
  - `buffer_pct`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($service->monitor($year, $asOf, $buffer), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/transfer-pricing/dictionary`

- **Route Name**: `transfer-pricing.dictionary`
- **Action**: `Modules\TransferPricing\Http\Controllers\LookupController@transferPricing`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transfer_pricing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($dictionary->transferPricing(), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/transfer-pricing/dossiers`

- **Route Name**: `transfer-pricing.dossiers.index`
- **Action**: `Modules\TransferPricing\Http\Controllers\DossierController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transfer_pricing`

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

### `GET|HEAD /api/v1/transfer-pricing/dossiers/fiscal-year/{year}`

- **Route Name**: `transfer-pricing.dossiers.fiscal-year`
- **Action**: `Modules\TransferPricing\Http\Controllers\DossierController@fiscalYear`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transfer_pricing`

#### Parametri di Route e Query String
- **Route Params**: `year`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\TransferPricing\Http\Resources\DossierResource`
  - `id`: `$this->exists ? (string) $this->getKey() : null`
  - `run_id`: `$this->run_id`
  - `run_code`: `$this->runCode($this->run_id)`
  - `fiscal_year`: `$this->fiscal_year`
  - `scope`: `$this->scope->value`
  - `status`: `$this->status->value`
  - `it_country_file`: `$this->it_country_file`
  - `ch_estv_dossier`: `$this->ch_estv_dossier`
  - `cost_base_reconciliation`: `$this->cost_base_reconciliation`
  - `benefit_test_evidence`: `$this->benefit_test_evidence`
  - `checksum`: `$this->checksum`
  - `generated_at`: `$this->generated_at->toIso8601String()`
  - `verified_by`: `$this->verified_by`
  - `verified_at`: `$this->verified_at?->toIso8601String()`
  - `verification_note`: `$this->verification_note`
  - `locked_at`: `$this->locked_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/transfer-pricing/dossiers/fiscal-year/{year}/generate`

- **Route Name**: `transfer-pricing.dossiers.fiscal-year.generate`
- **Action**: `Modules\TransferPricing\Http\Controllers\DossierController@generateFiscalYear`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transfer_pricing`

#### Parametri di Route e Query String
- **Route Params**: `year`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TransferPricing\Http\Requests\ActionRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\TransferPricing\Http\Resources\DossierResource`
  - `id`: `$this->exists ? (string) $this->getKey() : null`
  - `run_id`: `$this->run_id`
  - `run_code`: `$this->runCode($this->run_id)`
  - `fiscal_year`: `$this->fiscal_year`
  - `scope`: `$this->scope->value`
  - `status`: `$this->status->value`
  - `it_country_file`: `$this->it_country_file`
  - `ch_estv_dossier`: `$this->ch_estv_dossier`
  - `cost_base_reconciliation`: `$this->cost_base_reconciliation`
  - `benefit_test_evidence`: `$this->benefit_test_evidence`
  - `checksum`: `$this->checksum`
  - `generated_at`: `$this->generated_at->toIso8601String()`
  - `verified_by`: `$this->verified_by`
  - `verified_at`: `$this->verified_at?->toIso8601String()`
  - `verification_note`: `$this->verification_note`
  - `locked_at`: `$this->locked_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/transfer-pricing/dossiers/{id}`

- **Route Name**: `transfer-pricing.dossiers.show`
- **Action**: `Modules\TransferPricing\Http\Controllers\DossierController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transfer_pricing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\TransferPricing\Http\Resources\DossierResource`
  - `id`: `$this->exists ? (string) $this->getKey() : null`
  - `run_id`: `$this->run_id`
  - `run_code`: `$this->runCode($this->run_id)`
  - `fiscal_year`: `$this->fiscal_year`
  - `scope`: `$this->scope->value`
  - `status`: `$this->status->value`
  - `it_country_file`: `$this->it_country_file`
  - `ch_estv_dossier`: `$this->ch_estv_dossier`
  - `cost_base_reconciliation`: `$this->cost_base_reconciliation`
  - `benefit_test_evidence`: `$this->benefit_test_evidence`
  - `checksum`: `$this->checksum`
  - `generated_at`: `$this->generated_at->toIso8601String()`
  - `verified_by`: `$this->verified_by`
  - `verified_at`: `$this->verified_at?->toIso8601String()`
  - `verification_note`: `$this->verification_note`
  - `locked_at`: `$this->locked_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/transfer-pricing/dossiers/{id}/export`

- **Route Name**: `transfer-pricing.dossiers.export`
- **Action**: `Modules\TransferPricing\Http\Controllers\DossierController@export`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transfer_pricing`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `format` (default: `'pdf'`)
  - `section` (default: `'all'`)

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

### `POST /api/v1/transfer-pricing/dossiers/{id}/verify`

- **Route Name**: `transfer-pricing.dossiers.verify`
- **Action**: `Modules\TransferPricing\Http\Controllers\DossierController@verify`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transfer_pricing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TransferPricing\Http\Requests\VerifyDossierRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `note`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\TransferPricing\Http\Resources\DossierResource`
  - `id`: `$this->exists ? (string) $this->getKey() : null`
  - `run_id`: `$this->run_id`
  - `run_code`: `$this->runCode($this->run_id)`
  - `fiscal_year`: `$this->fiscal_year`
  - `scope`: `$this->scope->value`
  - `status`: `$this->status->value`
  - `it_country_file`: `$this->it_country_file`
  - `ch_estv_dossier`: `$this->ch_estv_dossier`
  - `cost_base_reconciliation`: `$this->cost_base_reconciliation`
  - `benefit_test_evidence`: `$this->benefit_test_evidence`
  - `checksum`: `$this->checksum`
  - `generated_at`: `$this->generated_at->toIso8601String()`
  - `verified_by`: `$this->verified_by`
  - `verified_at`: `$this->verified_at?->toIso8601String()`
  - `verification_note`: `$this->verification_note`
  - `locked_at`: `$this->locked_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/transfer-pricing/runs`

- **Route Name**: `transfer-pricing.runs.index`
- **Action**: `Modules\TransferPricing\Http\Controllers\RunController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transfer_pricing`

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

### `POST /api/v1/transfer-pricing/runs`

- **Route Name**: `transfer-pricing.runs.store`
- **Action**: `Modules\TransferPricing\Http\Controllers\RunController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transfer_pricing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TransferPricing\Http\Requests\RunRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `period_start`: `['required', 'date']`
    - `period_end`: `['required', 'date', 'after_or_equal:period_start']`
    - `period_kind`: `['nullable', Rule::in(['MONTHLY', 'QUARTERLY', 'ANNUAL', 'YEAR_END'])]`
    - `agreement_ids`: `['required', 'array', 'min:1']`
    - `agreement_ids.*`: `['uuid']`
    - `exchange_rate`: `['nullable', 'numeric', 'gt:0', 'max:100000']`
    - `currency`: `['nullable', Rule::in(['CHF', 'EUR'])]`
    - `notes`: `['nullable', 'string', 'max:2000']`
    - `overrides`: `['nullable', 'array', 'max:500']`
    - `overrides.*.source_reference_id`: `['required', 'string', 'max:64']`
    - `overrides.*.classification`: `['required', Rule::enum(CostClassification::class)]`
    - `overrides.*.note`: `['required', 'string', 'min:3', 'max:1000']`

#### Response Schema (Status: 201, 401, 403, 422)
- **Inline Response**: `createdResponse($this->payload($run, $service), $this->message('run_created'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/transfer-pricing/runs/preview`

- **Route Name**: `transfer-pricing.runs.preview`
- **Action**: `Modules\TransferPricing\Http\Controllers\RunController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transfer_pricing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TransferPricing\Http\Requests\RunRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `period_start`: `['required', 'date']`
    - `period_end`: `['required', 'date', 'after_or_equal:period_start']`
    - `period_kind`: `['nullable', Rule::in(['MONTHLY', 'QUARTERLY', 'ANNUAL', 'YEAR_END'])]`
    - `agreement_ids`: `['required', 'array', 'min:1']`
    - `agreement_ids.*`: `['uuid']`
    - `exchange_rate`: `['nullable', 'numeric', 'gt:0', 'max:100000']`
    - `currency`: `['nullable', Rule::in(['CHF', 'EUR'])]`
    - `notes`: `['nullable', 'string', 'max:2000']`
    - `overrides`: `['nullable', 'array', 'max:500']`
    - `overrides.*.source_reference_id`: `['required', 'string', 'max:64']`
    - `overrides.*.classification`: `['required', Rule::enum(CostClassification::class)]`
    - `overrides.*.note`: `['required', 'string', 'min:3', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($service->preview($request->validated()), $this->message('simulated'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/transfer-pricing/runs/{id}`

- **Route Name**: `transfer-pricing.runs.show`
- **Action**: `Modules\TransferPricing\Http\Controllers\RunController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transfer_pricing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($this->payload($run, $service), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/transfer-pricing/runs/{id}/approve`

- **Route Name**: `transfer-pricing.runs.approve`
- **Action**: `Modules\TransferPricing\Http\Controllers\RunController@approve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transfer_pricing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TransferPricing\Http\Requests\ActionRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($this->payload($service->approve($id, $this->requiredUserId()), $service), $this->message('run_approved'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/transfer-pricing/runs/{id}/dossier`

- **Route Name**: `transfer-pricing.runs.dossier`
- **Action**: `Modules\TransferPricing\Http\Controllers\DossierController@forRun`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transfer_pricing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\TransferPricing\Http\Resources\DossierResource`
  - `id`: `$this->exists ? (string) $this->getKey() : null`
  - `run_id`: `$this->run_id`
  - `run_code`: `$this->runCode($this->run_id)`
  - `fiscal_year`: `$this->fiscal_year`
  - `scope`: `$this->scope->value`
  - `status`: `$this->status->value`
  - `it_country_file`: `$this->it_country_file`
  - `ch_estv_dossier`: `$this->ch_estv_dossier`
  - `cost_base_reconciliation`: `$this->cost_base_reconciliation`
  - `benefit_test_evidence`: `$this->benefit_test_evidence`
  - `checksum`: `$this->checksum`
  - `generated_at`: `$this->generated_at->toIso8601String()`
  - `verified_by`: `$this->verified_by`
  - `verified_at`: `$this->verified_at?->toIso8601String()`
  - `verification_note`: `$this->verification_note`
  - `locked_at`: `$this->locked_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/transfer-pricing/runs/{id}/dossier/generate`

- **Route Name**: `transfer-pricing.runs.dossier.generate`
- **Action**: `Modules\TransferPricing\Http\Controllers\DossierController@generateForRun`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transfer_pricing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TransferPricing\Http\Requests\ActionRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\TransferPricing\Http\Resources\DossierResource`
  - `id`: `$this->exists ? (string) $this->getKey() : null`
  - `run_id`: `$this->run_id`
  - `run_code`: `$this->runCode($this->run_id)`
  - `fiscal_year`: `$this->fiscal_year`
  - `scope`: `$this->scope->value`
  - `status`: `$this->status->value`
  - `it_country_file`: `$this->it_country_file`
  - `ch_estv_dossier`: `$this->ch_estv_dossier`
  - `cost_base_reconciliation`: `$this->cost_base_reconciliation`
  - `benefit_test_evidence`: `$this->benefit_test_evidence`
  - `checksum`: `$this->checksum`
  - `generated_at`: `$this->generated_at->toIso8601String()`
  - `verified_by`: `$this->verified_by`
  - `verified_at`: `$this->verified_at?->toIso8601String()`
  - `verification_note`: `$this->verification_note`
  - `locked_at`: `$this->locked_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/transfer-pricing/runs/{id}/lines`

- **Route Name**: `transfer-pricing.runs.lines`
- **Action**: `Modules\TransferPricing\Http\Controllers\RunController@lines`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transfer_pricing`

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

### `PUT /api/v1/transfer-pricing/runs/{id}/lines/reclassify`

- **Route Name**: `transfer-pricing.runs.reclassify`
- **Action**: `Modules\TransferPricing\Http\Controllers\RunController@reclassify`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transfer_pricing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TransferPricing\Http\Requests\ReclassifyRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `source_reference_id`: `['required', 'string', 'max:64']`
    - `classification`: `['required', Rule::enum(CostClassification::class)]`
    - `note`: `['required', 'string', 'min:3', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($this->payload($run, $service), $this->message('run_recalculated'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/transfer-pricing/runs/{id}/recalculate`

- **Route Name**: `transfer-pricing.runs.recalculate`
- **Action**: `Modules\TransferPricing\Http\Controllers\RunController@recalculate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transfer_pricing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TransferPricing\Http\Requests\ActionRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($this->payload($service->recalculate($id, $this->userId()), $service), $this->message('run_recalculated'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/transfer-pricing/runs/{id}/reverse`

- **Route Name**: `transfer-pricing.runs.reverse`
- **Action**: `Modules\TransferPricing\Http\Controllers\RunController@reverse`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:transfer_pricing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\TransferPricing\Http\Requests\ReverseRunRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['required', 'string', 'min:3', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($this->payload($service->reverse($id, (string) $request->validated('reason'), $this->requiredUserId()), $service), $this->message('run_reversed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

