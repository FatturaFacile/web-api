# Modulo: INDUSTRIAL LAUNDRY

Totale endpoint: **30**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `POST` | `/api/v1/industrial-laundry/billing-previews` | `industrial-laundry.billing-previews` | `Modules\IndustrialLaundry\Http\Controllers\BillingController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_laundry` |
| `GET|HEAD` | `/api/v1/industrial-laundry/billing-runs` | `industrial-laundry.billing-runs.index` | `Modules\IndustrialLaundry\Http\Controllers\BillingController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_laundry` |
| `POST` | `/api/v1/industrial-laundry/billing-runs` | `industrial-laundry.billing-runs.store` | `Modules\IndustrialLaundry\Http\Controllers\BillingController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_laundry` |
| `GET|HEAD` | `/api/v1/industrial-laundry/billing-runs/{id}` | `industrial-laundry.billing-runs.show` | `Modules\IndustrialLaundry\Http\Controllers\BillingController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_laundry` |
| `POST` | `/api/v1/industrial-laundry/billing-runs/{id}/invoice` | `industrial-laundry.billing-runs.invoice` | `Modules\IndustrialLaundry\Http\Controllers\BillingController@invoice` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_laundry` |
| `GET|HEAD` | `/api/v1/industrial-laundry/dormant-garments` | `industrial-laundry.dormant-garments` | `Modules\IndustrialLaundry\Http\Controllers\MonitorController@dormant` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_laundry` |
| `GET|HEAD` | `/api/v1/industrial-laundry/garments` | `industrial-laundry.garments.index` | `Modules\IndustrialLaundry\Http\Controllers\GarmentController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_laundry` |
| `POST` | `/api/v1/industrial-laundry/garments` | `industrial-laundry.garments.store` | `Modules\IndustrialLaundry\Http\Controllers\GarmentController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_laundry` |
| `GET|HEAD` | `/api/v1/industrial-laundry/garments/{id}` | `industrial-laundry.garments.show` | `Modules\IndustrialLaundry\Http\Controllers\GarmentController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_laundry` |
| `PUT` | `/api/v1/industrial-laundry/garments/{id}` | `industrial-laundry.garments.update` | `Modules\IndustrialLaundry\Http\Controllers\GarmentController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_laundry` |
| `POST` | `/api/v1/industrial-laundry/garments/{id}/locker` | `industrial-laundry.garments.locker` | `Modules\IndustrialLaundry\Http\Controllers\MonitorController@assignLocker` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_laundry` |
| `POST` | `/api/v1/industrial-laundry/garments/{id}/ppe-decision` | `industrial-laundry.garments.ppe-decision` | `Modules\IndustrialLaundry\Http\Controllers\MonitorController@ppeDecision` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_laundry` |
| `GET|HEAD` | `/api/v1/industrial-laundry/lockers` | `industrial-laundry.lockers` | `Modules\IndustrialLaundry\Http\Controllers\MonitorController@lockers` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_laundry` |
| `GET|HEAD` | `/api/v1/industrial-laundry/lookups` | `industrial-laundry.lookups` | `Modules\IndustrialLaundry\Http\Controllers\LookupController@lookups` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_laundry` |
| `GET|HEAD` | `/api/v1/industrial-laundry/par-contracts` | `industrial-laundry.par-contracts.index` | `Modules\IndustrialLaundry\Http\Controllers\ParContractController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_laundry` |
| `POST` | `/api/v1/industrial-laundry/par-contracts` | `industrial-laundry.par-contracts.store` | `Modules\IndustrialLaundry\Http\Controllers\ParContractController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_laundry` |
| `GET|HEAD` | `/api/v1/industrial-laundry/par-contracts/{id}` | `industrial-laundry.par-contracts.show` | `Modules\IndustrialLaundry\Http\Controllers\ParContractController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_laundry` |
| `PUT` | `/api/v1/industrial-laundry/par-contracts/{id}` | `industrial-laundry.par-contracts.update` | `Modules\IndustrialLaundry\Http\Controllers\ParContractController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_laundry` |
| `GET|HEAD` | `/api/v1/industrial-laundry/par-stock` | `industrial-laundry.par-stock` | `Modules\IndustrialLaundry\Http\Controllers\MonitorController@parStock` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_laundry` |
| `GET|HEAD` | `/api/v1/industrial-laundry/ppe-alerts` | `industrial-laundry.ppe-alerts` | `Modules\IndustrialLaundry\Http\Controllers\MonitorController@ppeAlerts` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_laundry` |
| `GET|HEAD` | `/api/v1/industrial-laundry/roll-cages` | `industrial-laundry.roll-cages.index` | `Modules\IndustrialLaundry\Http\Controllers\RollCageController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_laundry` |
| `POST` | `/api/v1/industrial-laundry/roll-cages` | `industrial-laundry.roll-cages.store` | `Modules\IndustrialLaundry\Http\Controllers\RollCageController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_laundry` |
| `PUT` | `/api/v1/industrial-laundry/roll-cages/{id}` | `industrial-laundry.roll-cages.update` | `Modules\IndustrialLaundry\Http\Controllers\RollCageController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_laundry` |
| `GET|HEAD` | `/api/v1/industrial-laundry/scans` | `industrial-laundry.scans.index` | `Modules\IndustrialLaundry\Http\Controllers\ScanController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_laundry` |
| `POST` | `/api/v1/industrial-laundry/scans` | `industrial-laundry.scans.store` | `Modules\IndustrialLaundry\Http\Controllers\ScanController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_laundry` |
| `GET|HEAD` | `/api/v1/industrial-laundry/scans/{id}` | `industrial-laundry.scans.show` | `Modules\IndustrialLaundry\Http\Controllers\ScanController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_laundry` |
| `GET|HEAD` | `/api/v1/industrial-laundry/wash-batches` | `industrial-laundry.wash-batches.index` | `Modules\IndustrialLaundry\Http\Controllers\WashBatchController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_laundry` |
| `POST` | `/api/v1/industrial-laundry/wash-batches` | `industrial-laundry.wash-batches.store` | `Modules\IndustrialLaundry\Http\Controllers\WashBatchController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_laundry` |
| `GET|HEAD` | `/api/v1/industrial-laundry/wash-batches/{id}` | `industrial-laundry.wash-batches.show` | `Modules\IndustrialLaundry\Http\Controllers\WashBatchController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_laundry` |
| `POST` | `/api/v1/industrial-laundry/wash-batches/{id}/certify` | `industrial-laundry.wash-batches.certify` | `Modules\IndustrialLaundry\Http\Controllers\WashBatchController@certify` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_laundry` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `POST /api/v1/industrial-laundry/billing-previews`

- **Route Name**: `industrial-laundry.billing-previews`
- **Action**: `Modules\IndustrialLaundry\Http\Controllers\BillingController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_laundry`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IndustrialLaundry\Http\Requests\BillingPeriodRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `contract_id`: `['required', 'uuid']`
    - `period_start`: `['required', 'date']`
    - `period_end`: `['required', 'date', 'after_or_equal:period_start']`
    - `create_invoice`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($handler->handle(new PreviewMonthlyBillingQuery((string) $data['contract_id'], (string) $data['period_start'], (string) $data['period_end'])), $this->message('listed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/industrial-laundry/billing-runs`

- **Route Name**: `industrial-laundry.billing-runs.index`
- **Action**: `Modules\IndustrialLaundry\Http\Controllers\BillingController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_laundry`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `customer_id`
  - `status`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IndustrialLaundry\Http\Requests\ListFiltersRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `q`: `['nullable', 'string', 'max:80']`
    - `state`: `['nullable', Rule::in(LifecycleState::values())]`
    - `article_type`: `['nullable', Rule::in(ArticleType::values())]`
    - `customer_id`: `['nullable', 'uuid']`
    - `contact_id`: `['nullable', 'uuid']`
    - `segment`: `['nullable', Rule::in(CustomerSegment::values())]`
    - `direction`: `['nullable', Rule::in(ScanDirection::values())]`
    - `status`: `['nullable', 'string', Rule::in([...CertificationStatus::values(), 'drafted', 'invoiced'])]`
    - `active`: `['nullable', 'boolean']`
    - `days`: `['nullable', 'integer', 'between:1,3650']`
    - `as_of`: `['nullable', 'date']`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date']`
    - `barcode`: `['nullable', 'string', 'max:60']`
    - `limit_reached_only`: `['nullable', 'boolean']`
    - `with_preview`: `['nullable', 'boolean']`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'between:1,100']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/industrial-laundry/billing-runs`

- **Route Name**: `industrial-laundry.billing-runs.store`
- **Action**: `Modules\IndustrialLaundry\Http\Controllers\BillingController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_laundry`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IndustrialLaundry\Http\Requests\BillingPeriodRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `contract_id`: `['required', 'uuid']`
    - `period_start`: `['required', 'date']`
    - `period_end`: `['required', 'date', 'after_or_equal:period_start']`
    - `create_invoice`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\IndustrialLaundry\Http\Resources\BillingRunResource`
  - `id`: `$this->id`
  - `contract_id`: `$this->contract_id`
  - `contract_code`: `$this->relationLoaded('contract') ? $this->contract?->code : null`
  - `customer_id`: `$this->customer_id`
  - `customer`: `$this->relationLoaded('customer') ? ContactName::summary($this->customer) : null`
  - `period_start`: `$this->period_start->toDateString()`
  - `period_end`: `$this->period_end->toDateString()`
  - `status`: `$this->status->value`
  - `billing_model`: `$this->billing_model->value`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `currency`: `$this->currency`
  - `washed_pieces`: `$this->washed_pieces`
  - `net_weight_kg`: `(string) $this->net_weight_kg`
  - `wash_amount`: `(string) $this->wash_amount`
  - `minimum_top_up_amount`: `(string) $this->minimum_top_up_amount`
  - `rental_amount`: `(string) $this->rental_amount`
  - `unreturned_amount`: `(string) $this->unreturned_amount`
  - `subtotal`: `(string) $this->subtotal`
  - `tax_rate`: `(string) $this->tax_rate`
  - `tax_amount`: `(string) $this->tax_amount`
  - `total`: `(string) $this->total`
  - `invoice_id`: `$this->invoice_id`
  - `invoice_number`: `$this->invoice_number`
  - `compliance_report`: `$this->compliance_report`
  - `lines`: `$this->relationLoaded('lines') ? $this->lines->map(static fn(BillingRunLine $line): array => ['id' => (string) $line->id, 'position' => $line->position, 'kind' => $line->kind->value, 'article_type' => $line->article_type?->value, 'quantity' => (string) $line->quantity, 'uom' => $line->uom, 'unit_price' => (string) $line->unit_price, 'amount' => (string) $line->amount, 'detail' => $line->detail])->values()->all() : null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['customer', 'contract']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/industrial-laundry/billing-runs/{id}`

- **Route Name**: `industrial-laundry.billing-runs.show`
- **Action**: `Modules\IndustrialLaundry\Http\Controllers\BillingController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_laundry`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\IndustrialLaundry\Http\Resources\BillingRunResource`
  - `id`: `$this->id`
  - `contract_id`: `$this->contract_id`
  - `contract_code`: `$this->relationLoaded('contract') ? $this->contract?->code : null`
  - `customer_id`: `$this->customer_id`
  - `customer`: `$this->relationLoaded('customer') ? ContactName::summary($this->customer) : null`
  - `period_start`: `$this->period_start->toDateString()`
  - `period_end`: `$this->period_end->toDateString()`
  - `status`: `$this->status->value`
  - `billing_model`: `$this->billing_model->value`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `currency`: `$this->currency`
  - `washed_pieces`: `$this->washed_pieces`
  - `net_weight_kg`: `(string) $this->net_weight_kg`
  - `wash_amount`: `(string) $this->wash_amount`
  - `minimum_top_up_amount`: `(string) $this->minimum_top_up_amount`
  - `rental_amount`: `(string) $this->rental_amount`
  - `unreturned_amount`: `(string) $this->unreturned_amount`
  - `subtotal`: `(string) $this->subtotal`
  - `tax_rate`: `(string) $this->tax_rate`
  - `tax_amount`: `(string) $this->tax_amount`
  - `total`: `(string) $this->total`
  - `invoice_id`: `$this->invoice_id`
  - `invoice_number`: `$this->invoice_number`
  - `compliance_report`: `$this->compliance_report`
  - `lines`: `$this->relationLoaded('lines') ? $this->lines->map(static fn(BillingRunLine $line): array => ['id' => (string) $line->id, 'position' => $line->position, 'kind' => $line->kind->value, 'article_type' => $line->article_type?->value, 'quantity' => (string) $line->quantity, 'uom' => $line->uom, 'unit_price' => (string) $line->unit_price, 'amount' => (string) $line->amount, 'detail' => $line->detail])->values()->all() : null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/industrial-laundry/billing-runs/{id}/invoice`

- **Route Name**: `industrial-laundry.billing-runs.invoice`
- **Action**: `Modules\IndustrialLaundry\Http\Controllers\BillingController@invoice`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_laundry`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\IndustrialLaundry\Http\Resources\BillingRunResource`
  - `id`: `$this->id`
  - `contract_id`: `$this->contract_id`
  - `contract_code`: `$this->relationLoaded('contract') ? $this->contract?->code : null`
  - `customer_id`: `$this->customer_id`
  - `customer`: `$this->relationLoaded('customer') ? ContactName::summary($this->customer) : null`
  - `period_start`: `$this->period_start->toDateString()`
  - `period_end`: `$this->period_end->toDateString()`
  - `status`: `$this->status->value`
  - `billing_model`: `$this->billing_model->value`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `currency`: `$this->currency`
  - `washed_pieces`: `$this->washed_pieces`
  - `net_weight_kg`: `(string) $this->net_weight_kg`
  - `wash_amount`: `(string) $this->wash_amount`
  - `minimum_top_up_amount`: `(string) $this->minimum_top_up_amount`
  - `rental_amount`: `(string) $this->rental_amount`
  - `unreturned_amount`: `(string) $this->unreturned_amount`
  - `subtotal`: `(string) $this->subtotal`
  - `tax_rate`: `(string) $this->tax_rate`
  - `tax_amount`: `(string) $this->tax_amount`
  - `total`: `(string) $this->total`
  - `invoice_id`: `$this->invoice_id`
  - `invoice_number`: `$this->invoice_number`
  - `compliance_report`: `$this->compliance_report`
  - `lines`: `$this->relationLoaded('lines') ? $this->lines->map(static fn(BillingRunLine $line): array => ['id' => (string) $line->id, 'position' => $line->position, 'kind' => $line->kind->value, 'article_type' => $line->article_type?->value, 'quantity' => (string) $line->quantity, 'uom' => $line->uom, 'unit_price' => (string) $line->unit_price, 'amount' => (string) $line->amount, 'detail' => $line->detail])->values()->all() : null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['customer', 'contract']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/industrial-laundry/dormant-garments`

- **Route Name**: `industrial-laundry.dormant-garments`
- **Action**: `Modules\IndustrialLaundry\Http\Controllers\MonitorController@dormant`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_laundry`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `customer_id`
  - `days`
  - `as_of`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IndustrialLaundry\Http\Requests\ListFiltersRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `q`: `['nullable', 'string', 'max:80']`
    - `state`: `['nullable', Rule::in(LifecycleState::values())]`
    - `article_type`: `['nullable', Rule::in(ArticleType::values())]`
    - `customer_id`: `['nullable', 'uuid']`
    - `contact_id`: `['nullable', 'uuid']`
    - `segment`: `['nullable', Rule::in(CustomerSegment::values())]`
    - `direction`: `['nullable', Rule::in(ScanDirection::values())]`
    - `status`: `['nullable', 'string', Rule::in([...CertificationStatus::values(), 'drafted', 'invoiced'])]`
    - `active`: `['nullable', 'boolean']`
    - `days`: `['nullable', 'integer', 'between:1,3650']`
    - `as_of`: `['nullable', 'date']`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date']`
    - `barcode`: `['nullable', 'string', 'max:60']`
    - `limit_reached_only`: `['nullable', 'boolean']`
    - `with_preview`: `['nullable', 'boolean']`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'between:1,100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($handler->handle(new GetDormantGarmentsQuery(customerId: $request->input('customer_id'), days: $request->filled('days') ? (int) $request->input('days') : null, asOf: $request->input('as_of'))), $this->message('listed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/industrial-laundry/garments`

- **Route Name**: `industrial-laundry.garments.index`
- **Action**: `Modules\IndustrialLaundry\Http\Controllers\GarmentController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_laundry`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `state`
  - `article_type`
  - `customer_id`
  - `q`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IndustrialLaundry\Http\Requests\ListFiltersRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `q`: `['nullable', 'string', 'max:80']`
    - `state`: `['nullable', Rule::in(LifecycleState::values())]`
    - `article_type`: `['nullable', Rule::in(ArticleType::values())]`
    - `customer_id`: `['nullable', 'uuid']`
    - `contact_id`: `['nullable', 'uuid']`
    - `segment`: `['nullable', Rule::in(CustomerSegment::values())]`
    - `direction`: `['nullable', Rule::in(ScanDirection::values())]`
    - `status`: `['nullable', 'string', Rule::in([...CertificationStatus::values(), 'drafted', 'invoiced'])]`
    - `active`: `['nullable', 'boolean']`
    - `days`: `['nullable', 'integer', 'between:1,3650']`
    - `as_of`: `['nullable', 'date']`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date']`
    - `barcode`: `['nullable', 'string', 'max:60']`
    - `limit_reached_only`: `['nullable', 'boolean']`
    - `with_preview`: `['nullable', 'boolean']`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'between:1,100']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/industrial-laundry/garments`

- **Route Name**: `industrial-laundry.garments.store`
- **Action**: `Modules\IndustrialLaundry\Http\Controllers\GarmentController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_laundry`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IndustrialLaundry\Http\Requests\SaveGarmentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `epc_uid_rfid_hex`: `[$this->isMethod('POST') ? 'required' : 'prohibited', 'string', 'max:80']`
    - `thermal_barcode`: `['nullable', 'string', 'max:60']`
    - `article_type`: `[$required, Rule::in(ArticleType::values())]`
    - `product_id`: `['nullable', 'uuid']`
    - `description`: `['nullable', 'string', 'max:160']`
    - `assigned_customer_id`: `['nullable', 'uuid']`
    - `max_certified_wash_cycles_limit`: `['nullable', 'integer', 'min:1', 'max:5000']`
    - `ppe_certification_standard`: `['nullable', 'string', 'max:60']`
    - `ppe_category`: `['nullable', 'integer', 'between:1,3']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\IndustrialLaundry\Http\Resources\GarmentResource`
  - `id`: `$this->id`
  - `epc_uid_rfid_hex`: `$this->epc_uid_rfid_hex`
  - `thermal_barcode`: `$this->thermal_barcode`
  - `article_type`: `$this->article_type->value`
  - `product_id`: `$this->product_id`
  - `description`: `$this->description`
  - `assigned_customer_id`: `$this->assigned_customer_id`
  - `customer`: `$this->relationLoaded('customer') ? ContactName::summary($this->customer) : null`
  - `assigned_wearer_employee_name`: `$this->assigned_wearer_employee_name`
  - `assigned_locker_code`: `$this->assigned_locker_code`
  - `wash_cycles_count`: `$this->wash_cycles_count`
  - `max_certified_wash_cycles_limit`: `$this->max_certified_wash_cycles_limit`
  - `remaining_washes`: `$this->remainingWashes()`
  - `ppe_certification_standard`: `$this->ppe_certification_standard`
  - `ppe_category`: `$this->ppe_category`
  - `current_lifecycle_state`: `$this->current_lifecycle_state->value`
  - `is_reissue_blocked`: `$this->is_reissue_blocked`
  - `last_scanned_at`: `$this->last_scanned_at?->toIso8601String()`
  - `last_delivered_at`: `$this->last_delivered_at?->toIso8601String()`
  - `last_soiled_at`: `$this->last_soiled_at?->toIso8601String()`
  - `condemned_at`: `$this->condemned_at?->toIso8601String()`
  - `mending_or_condemn_reason`: `$this->mending_or_condemn_reason`
  - `events`: `$this->relationLoaded('events') ? $this->events->map(static fn($event): array => ['id' => (string) $event->id, 'event_type' => $event->event_type->value, 'from_state' => $event->from_state?->value, 'to_state' => $event->to_state?->value, 'wash_cycles_count' => $event->wash_cycles_count, 'note' => $event->note, 'occurred_at' => $event->occurred_at->toIso8601String()])->values()->all() : null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/industrial-laundry/garments/{id}`

- **Route Name**: `industrial-laundry.garments.show`
- **Action**: `Modules\IndustrialLaundry\Http\Controllers\GarmentController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_laundry`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\IndustrialLaundry\Http\Resources\GarmentResource`
  - `id`: `$this->id`
  - `epc_uid_rfid_hex`: `$this->epc_uid_rfid_hex`
  - `thermal_barcode`: `$this->thermal_barcode`
  - `article_type`: `$this->article_type->value`
  - `product_id`: `$this->product_id`
  - `description`: `$this->description`
  - `assigned_customer_id`: `$this->assigned_customer_id`
  - `customer`: `$this->relationLoaded('customer') ? ContactName::summary($this->customer) : null`
  - `assigned_wearer_employee_name`: `$this->assigned_wearer_employee_name`
  - `assigned_locker_code`: `$this->assigned_locker_code`
  - `wash_cycles_count`: `$this->wash_cycles_count`
  - `max_certified_wash_cycles_limit`: `$this->max_certified_wash_cycles_limit`
  - `remaining_washes`: `$this->remainingWashes()`
  - `ppe_certification_standard`: `$this->ppe_certification_standard`
  - `ppe_category`: `$this->ppe_category`
  - `current_lifecycle_state`: `$this->current_lifecycle_state->value`
  - `is_reissue_blocked`: `$this->is_reissue_blocked`
  - `last_scanned_at`: `$this->last_scanned_at?->toIso8601String()`
  - `last_delivered_at`: `$this->last_delivered_at?->toIso8601String()`
  - `last_soiled_at`: `$this->last_soiled_at?->toIso8601String()`
  - `condemned_at`: `$this->condemned_at?->toIso8601String()`
  - `mending_or_condemn_reason`: `$this->mending_or_condemn_reason`
  - `events`: `$this->relationLoaded('events') ? $this->events->map(static fn($event): array => ['id' => (string) $event->id, 'event_type' => $event->event_type->value, 'from_state' => $event->from_state?->value, 'to_state' => $event->to_state?->value, 'wash_cycles_count' => $event->wash_cycles_count, 'note' => $event->note, 'occurred_at' => $event->occurred_at->toIso8601String()])->values()->all() : null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/industrial-laundry/garments/{id}`

- **Route Name**: `industrial-laundry.garments.update`
- **Action**: `Modules\IndustrialLaundry\Http\Controllers\GarmentController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_laundry`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IndustrialLaundry\Http\Requests\SaveGarmentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `epc_uid_rfid_hex`: `[$this->isMethod('POST') ? 'required' : 'prohibited', 'string', 'max:80']`
    - `thermal_barcode`: `['nullable', 'string', 'max:60']`
    - `article_type`: `[$required, Rule::in(ArticleType::values())]`
    - `product_id`: `['nullable', 'uuid']`
    - `description`: `['nullable', 'string', 'max:160']`
    - `assigned_customer_id`: `['nullable', 'uuid']`
    - `max_certified_wash_cycles_limit`: `['nullable', 'integer', 'min:1', 'max:5000']`
    - `ppe_certification_standard`: `['nullable', 'string', 'max:60']`
    - `ppe_category`: `['nullable', 'integer', 'between:1,3']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\IndustrialLaundry\Http\Resources\GarmentResource`
  - `id`: `$this->id`
  - `epc_uid_rfid_hex`: `$this->epc_uid_rfid_hex`
  - `thermal_barcode`: `$this->thermal_barcode`
  - `article_type`: `$this->article_type->value`
  - `product_id`: `$this->product_id`
  - `description`: `$this->description`
  - `assigned_customer_id`: `$this->assigned_customer_id`
  - `customer`: `$this->relationLoaded('customer') ? ContactName::summary($this->customer) : null`
  - `assigned_wearer_employee_name`: `$this->assigned_wearer_employee_name`
  - `assigned_locker_code`: `$this->assigned_locker_code`
  - `wash_cycles_count`: `$this->wash_cycles_count`
  - `max_certified_wash_cycles_limit`: `$this->max_certified_wash_cycles_limit`
  - `remaining_washes`: `$this->remainingWashes()`
  - `ppe_certification_standard`: `$this->ppe_certification_standard`
  - `ppe_category`: `$this->ppe_category`
  - `current_lifecycle_state`: `$this->current_lifecycle_state->value`
  - `is_reissue_blocked`: `$this->is_reissue_blocked`
  - `last_scanned_at`: `$this->last_scanned_at?->toIso8601String()`
  - `last_delivered_at`: `$this->last_delivered_at?->toIso8601String()`
  - `last_soiled_at`: `$this->last_soiled_at?->toIso8601String()`
  - `condemned_at`: `$this->condemned_at?->toIso8601String()`
  - `mending_or_condemn_reason`: `$this->mending_or_condemn_reason`
  - `events`: `$this->relationLoaded('events') ? $this->events->map(static fn($event): array => ['id' => (string) $event->id, 'event_type' => $event->event_type->value, 'from_state' => $event->from_state?->value, 'to_state' => $event->to_state?->value, 'wash_cycles_count' => $event->wash_cycles_count, 'note' => $event->note, 'occurred_at' => $event->occurred_at->toIso8601String()])->values()->all() : null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/industrial-laundry/garments/{id}/locker`

- **Route Name**: `industrial-laundry.garments.locker`
- **Action**: `Modules\IndustrialLaundry\Http\Controllers\MonitorController@assignLocker`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_laundry`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IndustrialLaundry\Http\Requests\AssignLockerRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `employee_name`: `['nullable', 'string', 'max:160']`
    - `locker_code`: `['nullable', 'required_with:employee_name', 'string', 'max:40']`
    - `customer_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\IndustrialLaundry\Http\Resources\GarmentResource`
  - `id`: `$this->id`
  - `epc_uid_rfid_hex`: `$this->epc_uid_rfid_hex`
  - `thermal_barcode`: `$this->thermal_barcode`
  - `article_type`: `$this->article_type->value`
  - `product_id`: `$this->product_id`
  - `description`: `$this->description`
  - `assigned_customer_id`: `$this->assigned_customer_id`
  - `customer`: `$this->relationLoaded('customer') ? ContactName::summary($this->customer) : null`
  - `assigned_wearer_employee_name`: `$this->assigned_wearer_employee_name`
  - `assigned_locker_code`: `$this->assigned_locker_code`
  - `wash_cycles_count`: `$this->wash_cycles_count`
  - `max_certified_wash_cycles_limit`: `$this->max_certified_wash_cycles_limit`
  - `remaining_washes`: `$this->remainingWashes()`
  - `ppe_certification_standard`: `$this->ppe_certification_standard`
  - `ppe_category`: `$this->ppe_category`
  - `current_lifecycle_state`: `$this->current_lifecycle_state->value`
  - `is_reissue_blocked`: `$this->is_reissue_blocked`
  - `last_scanned_at`: `$this->last_scanned_at?->toIso8601String()`
  - `last_delivered_at`: `$this->last_delivered_at?->toIso8601String()`
  - `last_soiled_at`: `$this->last_soiled_at?->toIso8601String()`
  - `condemned_at`: `$this->condemned_at?->toIso8601String()`
  - `mending_or_condemn_reason`: `$this->mending_or_condemn_reason`
  - `events`: `$this->relationLoaded('events') ? $this->events->map(static fn($event): array => ['id' => (string) $event->id, 'event_type' => $event->event_type->value, 'from_state' => $event->from_state?->value, 'to_state' => $event->to_state?->value, 'wash_cycles_count' => $event->wash_cycles_count, 'note' => $event->note, 'occurred_at' => $event->occurred_at->toIso8601String()])->values()->all() : null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/industrial-laundry/garments/{id}/ppe-decision`

- **Route Name**: `industrial-laundry.garments.ppe-decision`
- **Action**: `Modules\IndustrialLaundry\Http\Controllers\MonitorController@ppeDecision`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_laundry`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IndustrialLaundry\Http\Requests\ResolvePpeAlertRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `action`: `['required', 'string', Rule::in([...PpeAction::values(), 'complete_mending'])]`
    - `replacement_epc`: `['nullable', 'required_if:action,replace', 'string', 'max:80']`
    - `reason`: `['nullable', 'string', 'max:60']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\IndustrialLaundry\Http\Resources\GarmentResource`
  - `id`: `$this->id`
  - `epc_uid_rfid_hex`: `$this->epc_uid_rfid_hex`
  - `thermal_barcode`: `$this->thermal_barcode`
  - `article_type`: `$this->article_type->value`
  - `product_id`: `$this->product_id`
  - `description`: `$this->description`
  - `assigned_customer_id`: `$this->assigned_customer_id`
  - `customer`: `$this->relationLoaded('customer') ? ContactName::summary($this->customer) : null`
  - `assigned_wearer_employee_name`: `$this->assigned_wearer_employee_name`
  - `assigned_locker_code`: `$this->assigned_locker_code`
  - `wash_cycles_count`: `$this->wash_cycles_count`
  - `max_certified_wash_cycles_limit`: `$this->max_certified_wash_cycles_limit`
  - `remaining_washes`: `$this->remainingWashes()`
  - `ppe_certification_standard`: `$this->ppe_certification_standard`
  - `ppe_category`: `$this->ppe_category`
  - `current_lifecycle_state`: `$this->current_lifecycle_state->value`
  - `is_reissue_blocked`: `$this->is_reissue_blocked`
  - `last_scanned_at`: `$this->last_scanned_at?->toIso8601String()`
  - `last_delivered_at`: `$this->last_delivered_at?->toIso8601String()`
  - `last_soiled_at`: `$this->last_soiled_at?->toIso8601String()`
  - `condemned_at`: `$this->condemned_at?->toIso8601String()`
  - `mending_or_condemn_reason`: `$this->mending_or_condemn_reason`
  - `events`: `$this->relationLoaded('events') ? $this->events->map(static fn($event): array => ['id' => (string) $event->id, 'event_type' => $event->event_type->value, 'from_state' => $event->from_state?->value, 'to_state' => $event->to_state?->value, 'wash_cycles_count' => $event->wash_cycles_count, 'note' => $event->note, 'occurred_at' => $event->occurred_at->toIso8601String()])->values()->all() : null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/industrial-laundry/lockers`

- **Route Name**: `industrial-laundry.lockers`
- **Action**: `Modules\IndustrialLaundry\Http\Controllers\MonitorController@lockers`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_laundry`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `customer_id`
  - `q`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IndustrialLaundry\Http\Requests\ListFiltersRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `q`: `['nullable', 'string', 'max:80']`
    - `state`: `['nullable', Rule::in(LifecycleState::values())]`
    - `article_type`: `['nullable', Rule::in(ArticleType::values())]`
    - `customer_id`: `['nullable', 'uuid']`
    - `contact_id`: `['nullable', 'uuid']`
    - `segment`: `['nullable', Rule::in(CustomerSegment::values())]`
    - `direction`: `['nullable', Rule::in(ScanDirection::values())]`
    - `status`: `['nullable', 'string', Rule::in([...CertificationStatus::values(), 'drafted', 'invoiced'])]`
    - `active`: `['nullable', 'boolean']`
    - `days`: `['nullable', 'integer', 'between:1,3650']`
    - `as_of`: `['nullable', 'date']`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date']`
    - `barcode`: `['nullable', 'string', 'max:60']`
    - `limit_reached_only`: `['nullable', 'boolean']`
    - `with_preview`: `['nullable', 'boolean']`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'between:1,100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($handler->handle(new GetLockerAssignmentsQuery($request->input('customer_id'), $request->input('q'))), $this->message('listed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/industrial-laundry/lookups`

- **Route Name**: `industrial-laundry.lookups`
- **Action**: `Modules\IndustrialLaundry\Http\Controllers\LookupController@lookups`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_laundry`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($lookups->reference($this->tenantId()))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/industrial-laundry/par-contracts`

- **Route Name**: `industrial-laundry.par-contracts.index`
- **Action**: `Modules\IndustrialLaundry\Http\Controllers\ParContractController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_laundry`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `customer_id`
  - `segment`
  - `active`
  - `q`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IndustrialLaundry\Http\Requests\ListFiltersRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `q`: `['nullable', 'string', 'max:80']`
    - `state`: `['nullable', Rule::in(LifecycleState::values())]`
    - `article_type`: `['nullable', Rule::in(ArticleType::values())]`
    - `customer_id`: `['nullable', 'uuid']`
    - `contact_id`: `['nullable', 'uuid']`
    - `segment`: `['nullable', Rule::in(CustomerSegment::values())]`
    - `direction`: `['nullable', Rule::in(ScanDirection::values())]`
    - `status`: `['nullable', 'string', Rule::in([...CertificationStatus::values(), 'drafted', 'invoiced'])]`
    - `active`: `['nullable', 'boolean']`
    - `days`: `['nullable', 'integer', 'between:1,3650']`
    - `as_of`: `['nullable', 'date']`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date']`
    - `barcode`: `['nullable', 'string', 'max:60']`
    - `limit_reached_only`: `['nullable', 'boolean']`
    - `with_preview`: `['nullable', 'boolean']`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'between:1,100']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/industrial-laundry/par-contracts`

- **Route Name**: `industrial-laundry.par-contracts.store`
- **Action**: `Modules\IndustrialLaundry\Http\Controllers\ParContractController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_laundry`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IndustrialLaundry\Http\Requests\SaveParContractRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$required, 'string', 'max:40', Rule::unique('ilr_par_contracts', 'code')->where(fn($query) => $query->where('tenant_id', $tenantId)->whereNull('deleted_at'))->ignore($this->route('id'))]`
    - `customer_id`: `[$required, 'uuid']`
    - `customer_segment`: `['nullable', Rule::in(CustomerSegment::values())]`
    - `valid_from`: `[$required, 'date']`
    - `valid_to`: `['nullable', 'date', 'after_or_equal:valid_from']`
    - `is_active`: `['sometimes', 'boolean']`
    - `billing_model`: `['nullable', Rule::in(BillingModel::values())]`
    - `kg_basis`: `['nullable', Rule::in(KgBasis::values())]`
    - `unreturned_garment_replacement_price`: `['nullable', 'numeric', 'min:0', 'max:1000000']`
    - `unreturned_threshold_days`: `['nullable', 'integer', 'between:1,3650']`
    - `jurisdiction`: `['nullable', Rule::in(Jurisdiction::values())]`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `tax_rate`: `['nullable', 'numeric', 'between:0,100']`
    - `notes`: `['nullable', 'string', 'max:2000']`
    - `lines`: `['sometimes', 'array', 'max:20']`
    - `lines.*.article_type`: `['required', Rule::in(ArticleType::values()), 'distinct']`
    - `lines.*.product_id`: `['nullable', 'uuid']`
    - `lines.*.label`: `['nullable', 'string', 'max:160']`
    - `lines.*.circulating_stock_qty`: `['required', 'integer', 'min:0', 'max:10000000']`
    - `lines.*.weekly_min_billing_percentage`: `['nullable', 'numeric', 'between:0,100']`
    - `lines.*.seasonal_min_billing_percentage`: `['nullable', 'numeric', 'between:0,100']`
    - `lines.*.season_start_month`: `['nullable', 'integer', 'between:1,12']`
    - `lines.*.season_end_month`: `['nullable', 'integer', 'between:1,12']`
    - `lines.*.unit_wash_price`: `['nullable', 'numeric', 'min:0', 'max:1000000']`
    - `lines.*.price_per_kg`: `['nullable', 'numeric', 'min:0', 'max:1000000']`
    - `lines.*.rental_price`: `['nullable', 'numeric', 'min:0', 'max:1000000']`
    - `lines.*.replacement_price`: `['nullable', 'numeric', 'min:0', 'max:1000000']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\IndustrialLaundry\Http\Resources\ParContractResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `customer_id`: `$this->customer_id`
  - `customer`: `$this->relationLoaded('customer') ? ContactName::summary($this->customer) : null`
  - `customer_segment`: `$this->customer_segment->value`
  - `valid_from`: `$this->valid_from->toDateString()`
  - `valid_to`: `$this->valid_to?->toDateString()`
  - `is_active`: `$this->is_active`
  - `billing_model`: `$this->billing_model->value`
  - `kg_basis`: `$this->kg_basis->value`
  - `unreturned_garment_replacement_price`: `(string) $this->unreturned_garment_replacement_price`
  - `unreturned_threshold_days`: `$this->unreturned_threshold_days`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `currency`: `$this->currency`
  - `tax_rate`: `(string) $this->tax_rate`
  - `notes`: `$this->notes`
  - `lines`: `$this->relationLoaded('lines') ? $this->lines->sortBy(fn(ParContractLine $line): string => $line->article_type->value)->map(static fn(ParContractLine $line): array => ['id' => (string) $line->id, 'article_type' => $line->article_type->value, 'product_id' => $line->product_id, 'label' => $line->label, 'circulating_stock_qty' => $line->circulating_stock_qty, 'weekly_min_billing_percentage' => (string) $line->weekly_min_billing_percentage, 'seasonal_min_billing_percentage' => $line->seasonal_min_billing_percentage !== null ? (string) $line->seasonal_min_billing_percentage : null, 'season_start_month' => $line->season_start_month, 'season_end_month' => $line->season_end_month, 'unit_wash_price' => (string) $line->unit_wash_price, 'price_per_kg' => (string) $line->price_per_kg, 'rental_price' => (string) $line->rental_price, 'replacement_price' => (string) $line->replacement_price])->values()->all() : null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'customer'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/industrial-laundry/par-contracts/{id}`

- **Route Name**: `industrial-laundry.par-contracts.show`
- **Action**: `Modules\IndustrialLaundry\Http\Controllers\ParContractController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_laundry`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\IndustrialLaundry\Http\Resources\ParContractResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `customer_id`: `$this->customer_id`
  - `customer`: `$this->relationLoaded('customer') ? ContactName::summary($this->customer) : null`
  - `customer_segment`: `$this->customer_segment->value`
  - `valid_from`: `$this->valid_from->toDateString()`
  - `valid_to`: `$this->valid_to?->toDateString()`
  - `is_active`: `$this->is_active`
  - `billing_model`: `$this->billing_model->value`
  - `kg_basis`: `$this->kg_basis->value`
  - `unreturned_garment_replacement_price`: `(string) $this->unreturned_garment_replacement_price`
  - `unreturned_threshold_days`: `$this->unreturned_threshold_days`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `currency`: `$this->currency`
  - `tax_rate`: `(string) $this->tax_rate`
  - `notes`: `$this->notes`
  - `lines`: `$this->relationLoaded('lines') ? $this->lines->sortBy(fn(ParContractLine $line): string => $line->article_type->value)->map(static fn(ParContractLine $line): array => ['id' => (string) $line->id, 'article_type' => $line->article_type->value, 'product_id' => $line->product_id, 'label' => $line->label, 'circulating_stock_qty' => $line->circulating_stock_qty, 'weekly_min_billing_percentage' => (string) $line->weekly_min_billing_percentage, 'seasonal_min_billing_percentage' => $line->seasonal_min_billing_percentage !== null ? (string) $line->seasonal_min_billing_percentage : null, 'season_start_month' => $line->season_start_month, 'season_end_month' => $line->season_end_month, 'unit_wash_price' => (string) $line->unit_wash_price, 'price_per_kg' => (string) $line->price_per_kg, 'rental_price' => (string) $line->rental_price, 'replacement_price' => (string) $line->replacement_price])->values()->all() : null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/industrial-laundry/par-contracts/{id}`

- **Route Name**: `industrial-laundry.par-contracts.update`
- **Action**: `Modules\IndustrialLaundry\Http\Controllers\ParContractController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_laundry`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IndustrialLaundry\Http\Requests\SaveParContractRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$required, 'string', 'max:40', Rule::unique('ilr_par_contracts', 'code')->where(fn($query) => $query->where('tenant_id', $tenantId)->whereNull('deleted_at'))->ignore($this->route('id'))]`
    - `customer_id`: `[$required, 'uuid']`
    - `customer_segment`: `['nullable', Rule::in(CustomerSegment::values())]`
    - `valid_from`: `[$required, 'date']`
    - `valid_to`: `['nullable', 'date', 'after_or_equal:valid_from']`
    - `is_active`: `['sometimes', 'boolean']`
    - `billing_model`: `['nullable', Rule::in(BillingModel::values())]`
    - `kg_basis`: `['nullable', Rule::in(KgBasis::values())]`
    - `unreturned_garment_replacement_price`: `['nullable', 'numeric', 'min:0', 'max:1000000']`
    - `unreturned_threshold_days`: `['nullable', 'integer', 'between:1,3650']`
    - `jurisdiction`: `['nullable', Rule::in(Jurisdiction::values())]`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `tax_rate`: `['nullable', 'numeric', 'between:0,100']`
    - `notes`: `['nullable', 'string', 'max:2000']`
    - `lines`: `['sometimes', 'array', 'max:20']`
    - `lines.*.article_type`: `['required', Rule::in(ArticleType::values()), 'distinct']`
    - `lines.*.product_id`: `['nullable', 'uuid']`
    - `lines.*.label`: `['nullable', 'string', 'max:160']`
    - `lines.*.circulating_stock_qty`: `['required', 'integer', 'min:0', 'max:10000000']`
    - `lines.*.weekly_min_billing_percentage`: `['nullable', 'numeric', 'between:0,100']`
    - `lines.*.seasonal_min_billing_percentage`: `['nullable', 'numeric', 'between:0,100']`
    - `lines.*.season_start_month`: `['nullable', 'integer', 'between:1,12']`
    - `lines.*.season_end_month`: `['nullable', 'integer', 'between:1,12']`
    - `lines.*.unit_wash_price`: `['nullable', 'numeric', 'min:0', 'max:1000000']`
    - `lines.*.price_per_kg`: `['nullable', 'numeric', 'min:0', 'max:1000000']`
    - `lines.*.rental_price`: `['nullable', 'numeric', 'min:0', 'max:1000000']`
    - `lines.*.replacement_price`: `['nullable', 'numeric', 'min:0', 'max:1000000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\IndustrialLaundry\Http\Resources\ParContractResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `customer_id`: `$this->customer_id`
  - `customer`: `$this->relationLoaded('customer') ? ContactName::summary($this->customer) : null`
  - `customer_segment`: `$this->customer_segment->value`
  - `valid_from`: `$this->valid_from->toDateString()`
  - `valid_to`: `$this->valid_to?->toDateString()`
  - `is_active`: `$this->is_active`
  - `billing_model`: `$this->billing_model->value`
  - `kg_basis`: `$this->kg_basis->value`
  - `unreturned_garment_replacement_price`: `(string) $this->unreturned_garment_replacement_price`
  - `unreturned_threshold_days`: `$this->unreturned_threshold_days`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `currency`: `$this->currency`
  - `tax_rate`: `(string) $this->tax_rate`
  - `notes`: `$this->notes`
  - `lines`: `$this->relationLoaded('lines') ? $this->lines->sortBy(fn(ParContractLine $line): string => $line->article_type->value)->map(static fn(ParContractLine $line): array => ['id' => (string) $line->id, 'article_type' => $line->article_type->value, 'product_id' => $line->product_id, 'label' => $line->label, 'circulating_stock_qty' => $line->circulating_stock_qty, 'weekly_min_billing_percentage' => (string) $line->weekly_min_billing_percentage, 'seasonal_min_billing_percentage' => $line->seasonal_min_billing_percentage !== null ? (string) $line->seasonal_min_billing_percentage : null, 'season_start_month' => $line->season_start_month, 'season_end_month' => $line->season_end_month, 'unit_wash_price' => (string) $line->unit_wash_price, 'price_per_kg' => (string) $line->price_per_kg, 'rental_price' => (string) $line->rental_price, 'replacement_price' => (string) $line->replacement_price])->values()->all() : null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'customer'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/industrial-laundry/par-stock`

- **Route Name**: `industrial-laundry.par-stock`
- **Action**: `Modules\IndustrialLaundry\Http\Controllers\MonitorController@parStock`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_laundry`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `segment`
  - `customer_id`
  - `as_of`
  - `with_preview`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IndustrialLaundry\Http\Requests\ListFiltersRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `q`: `['nullable', 'string', 'max:80']`
    - `state`: `['nullable', Rule::in(LifecycleState::values())]`
    - `article_type`: `['nullable', Rule::in(ArticleType::values())]`
    - `customer_id`: `['nullable', 'uuid']`
    - `contact_id`: `['nullable', 'uuid']`
    - `segment`: `['nullable', Rule::in(CustomerSegment::values())]`
    - `direction`: `['nullable', Rule::in(ScanDirection::values())]`
    - `status`: `['nullable', 'string', Rule::in([...CertificationStatus::values(), 'drafted', 'invoiced'])]`
    - `active`: `['nullable', 'boolean']`
    - `days`: `['nullable', 'integer', 'between:1,3650']`
    - `as_of`: `['nullable', 'date']`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date']`
    - `barcode`: `['nullable', 'string', 'max:60']`
    - `limit_reached_only`: `['nullable', 'boolean']`
    - `with_preview`: `['nullable', 'boolean']`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'between:1,100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($handler->handle(new GetParStockDashboardQuery(segment: $request->input('segment'), customerId: $request->input('customer_id'), asOf: $request->input('as_of'), withPreview: $request->has('with_preview') ? $request->boolean('with_preview') : true)), $this->message('listed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/industrial-laundry/ppe-alerts`

- **Route Name**: `industrial-laundry.ppe-alerts`
- **Action**: `Modules\IndustrialLaundry\Http\Controllers\MonitorController@ppeAlerts`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_laundry`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `customer_id`
  - `limit_reached_only`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IndustrialLaundry\Http\Requests\ListFiltersRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `q`: `['nullable', 'string', 'max:80']`
    - `state`: `['nullable', Rule::in(LifecycleState::values())]`
    - `article_type`: `['nullable', Rule::in(ArticleType::values())]`
    - `customer_id`: `['nullable', 'uuid']`
    - `contact_id`: `['nullable', 'uuid']`
    - `segment`: `['nullable', Rule::in(CustomerSegment::values())]`
    - `direction`: `['nullable', Rule::in(ScanDirection::values())]`
    - `status`: `['nullable', 'string', Rule::in([...CertificationStatus::values(), 'drafted', 'invoiced'])]`
    - `active`: `['nullable', 'boolean']`
    - `days`: `['nullable', 'integer', 'between:1,3650']`
    - `as_of`: `['nullable', 'date']`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date']`
    - `barcode`: `['nullable', 'string', 'max:60']`
    - `limit_reached_only`: `['nullable', 'boolean']`
    - `with_preview`: `['nullable', 'boolean']`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'between:1,100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($handler->handle(new GetPpeWashLimitAlertsQuery($request->input('customer_id'), $request->boolean('limit_reached_only'))), $this->message('listed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/industrial-laundry/roll-cages`

- **Route Name**: `industrial-laundry.roll-cages.index`
- **Action**: `Modules\IndustrialLaundry\Http\Controllers\RollCageController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_laundry`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `q`
  - `barcode`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IndustrialLaundry\Http\Requests\ListFiltersRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `q`: `['nullable', 'string', 'max:80']`
    - `state`: `['nullable', Rule::in(LifecycleState::values())]`
    - `article_type`: `['nullable', Rule::in(ArticleType::values())]`
    - `customer_id`: `['nullable', 'uuid']`
    - `contact_id`: `['nullable', 'uuid']`
    - `segment`: `['nullable', Rule::in(CustomerSegment::values())]`
    - `direction`: `['nullable', Rule::in(ScanDirection::values())]`
    - `status`: `['nullable', 'string', Rule::in([...CertificationStatus::values(), 'drafted', 'invoiced'])]`
    - `active`: `['nullable', 'boolean']`
    - `days`: `['nullable', 'integer', 'between:1,3650']`
    - `as_of`: `['nullable', 'date']`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date']`
    - `barcode`: `['nullable', 'string', 'max:60']`
    - `limit_reached_only`: `['nullable', 'boolean']`
    - `with_preview`: `['nullable', 'boolean']`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'between:1,100']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/industrial-laundry/roll-cages`

- **Route Name**: `industrial-laundry.roll-cages.store`
- **Action**: `Modules\IndustrialLaundry\Http\Controllers\RollCageController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_laundry`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IndustrialLaundry\Http\Requests\SaveRollCageRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `barcode`: `[$required, 'string', 'max:60', Rule::unique('ilr_roll_cages', 'barcode')->where(fn($query) => $query->where('tenant_id', $tenantId)->whereNull('deleted_at'))->ignore($this->route('id'))]`
    - `label`: `['nullable', 'string', 'max:160']`
    - `tare_weight_kg`: `[$required, 'numeric', 'min:0', 'max:100000']`
    - `max_gross_weight_kg`: `['nullable', 'numeric', 'min:0', 'max:100000']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\IndustrialLaundry\Http\Resources\RollCageResource`
  - `id`: `$this->id`
  - `barcode`: `$this->barcode`
  - `label`: `$this->label`
  - `tare_weight_kg`: `(string) $this->tare_weight_kg`
  - `max_gross_weight_kg`: `$this->max_gross_weight_kg !== null ? (string) $this->max_gross_weight_kg : null`
  - `is_active`: `$this->is_active`
  - `holder_contact_id`: `$this->holder_contact_id`
  - `holder`: `$this->relationLoaded('holder') ? ContactName::summary($this->holder) : null`
  - `last_scanned_at`: `$this->last_scanned_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/industrial-laundry/roll-cages/{id}`

- **Route Name**: `industrial-laundry.roll-cages.update`
- **Action**: `Modules\IndustrialLaundry\Http\Controllers\RollCageController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_laundry`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IndustrialLaundry\Http\Requests\SaveRollCageRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `barcode`: `[$required, 'string', 'max:60', Rule::unique('ilr_roll_cages', 'barcode')->where(fn($query) => $query->where('tenant_id', $tenantId)->whereNull('deleted_at'))->ignore($this->route('id'))]`
    - `label`: `['nullable', 'string', 'max:160']`
    - `tare_weight_kg`: `[$required, 'numeric', 'min:0', 'max:100000']`
    - `max_gross_weight_kg`: `['nullable', 'numeric', 'min:0', 'max:100000']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\IndustrialLaundry\Http\Resources\RollCageResource`
  - `id`: `$this->id`
  - `barcode`: `$this->barcode`
  - `label`: `$this->label`
  - `tare_weight_kg`: `(string) $this->tare_weight_kg`
  - `max_gross_weight_kg`: `$this->max_gross_weight_kg !== null ? (string) $this->max_gross_weight_kg : null`
  - `is_active`: `$this->is_active`
  - `holder_contact_id`: `$this->holder_contact_id`
  - `holder`: `$this->relationLoaded('holder') ? ContactName::summary($this->holder) : null`
  - `last_scanned_at`: `$this->last_scanned_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/industrial-laundry/scans`

- **Route Name**: `industrial-laundry.scans.index`
- **Action**: `Modules\IndustrialLaundry\Http\Controllers\ScanController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_laundry`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `direction`
  - `contact_id`
  - `from`
  - `to`
  - `barcode`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IndustrialLaundry\Http\Requests\ListFiltersRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `q`: `['nullable', 'string', 'max:80']`
    - `state`: `['nullable', Rule::in(LifecycleState::values())]`
    - `article_type`: `['nullable', Rule::in(ArticleType::values())]`
    - `customer_id`: `['nullable', 'uuid']`
    - `contact_id`: `['nullable', 'uuid']`
    - `segment`: `['nullable', Rule::in(CustomerSegment::values())]`
    - `direction`: `['nullable', Rule::in(ScanDirection::values())]`
    - `status`: `['nullable', 'string', Rule::in([...CertificationStatus::values(), 'drafted', 'invoiced'])]`
    - `active`: `['nullable', 'boolean']`
    - `days`: `['nullable', 'integer', 'between:1,3650']`
    - `as_of`: `['nullable', 'date']`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date']`
    - `barcode`: `['nullable', 'string', 'max:60']`
    - `limit_reached_only`: `['nullable', 'boolean']`
    - `with_preview`: `['nullable', 'boolean']`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'between:1,100']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/industrial-laundry/scans`

- **Route Name**: `industrial-laundry.scans.store`
- **Action**: `Modules\IndustrialLaundry\Http\Controllers\ScanController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_laundry`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IndustrialLaundry\Http\Requests\ScanRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `gate_antenna_id`: `['required', 'string', 'max:60']`
    - `roll_cage_barcode`: `['required', 'string', 'max:60']`
    - `direction`: `['required', Rule::in(ScanDirection::values())]`
    - `reads`: `['present', 'array', 'max:5000']`
    - `reads.*.epc`: `['required', 'string', 'max:80']`
    - `reads.*.rssi`: `['nullable', 'numeric', 'between:-120,20']`
    - `reads.*.antenna_id`: `['nullable', 'string', 'max:60']`
    - `reads.*.seen_at`: `['nullable', 'date']`
    - `gross_weight_kg`: `['nullable', 'numeric', 'min:0', 'max:100000']`
    - `roll_cage_tare_weight_kg`: `['nullable', 'numeric', 'min:0', 'max:100000']`
    - `contact_id`: `['nullable', 'uuid']`
    - `external_scan_id`: `['nullable', 'string', 'max:80']`
    - `scanned_at`: `['nullable', 'date']`
    - `generate_ddt`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\IndustrialLaundry\Http\Resources\ScanSessionResource`
  - `id`: `$this->id`
  - `external_scan_id`: `$this->external_scan_id`
  - `gate_antenna_id`: `$this->gate_antenna_id`
  - `roll_cage_id`: `$this->roll_cage_id`
  - `roll_cage_barcode`: `$this->roll_cage_barcode`
  - `roll_cage_tare_weight_kg`: `(string) $this->roll_cage_tare_weight_kg`
  - `gross_weight_kg`: `$this->gross_weight_kg !== null ? (string) $this->gross_weight_kg : null`
  - `net_weight_kg`: `$this->net_weight_kg !== null ? (string) $this->net_weight_kg : null`
  - `direction`: `$this->direction->value`
  - `contact_id`: `$this->contact_id`
  - `customer`: `$this->relationLoaded('customer') ? ContactName::summary($this->customer) : null`
  - `read_epc_tags_list`: `$this->read_epc_tags_list`
  - `accepted_epc_tags`: `$this->accepted_epc_tags ?? []`
  - `rejected_reads`: `$this->rejected_reads ?? []`
  - `alerts`: `$this->alerts ?? []`
  - `raw_reads_count`: `$this->raw_reads_count`
  - `accepted_count`: `$this->accepted_count`
  - `rejected_count`: `$this->rejected_count`
  - `generated_ddt_id`: `$this->generated_ddt_id`
  - `generated_ddt_number`: `$this->generated_ddt_number`
  - `scanned_at`: `$this->scanned_at->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'customer'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/industrial-laundry/scans/{id}`

- **Route Name**: `industrial-laundry.scans.show`
- **Action**: `Modules\IndustrialLaundry\Http\Controllers\ScanController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_laundry`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\IndustrialLaundry\Http\Resources\ScanSessionResource`
  - `id`: `$this->id`
  - `external_scan_id`: `$this->external_scan_id`
  - `gate_antenna_id`: `$this->gate_antenna_id`
  - `roll_cage_id`: `$this->roll_cage_id`
  - `roll_cage_barcode`: `$this->roll_cage_barcode`
  - `roll_cage_tare_weight_kg`: `(string) $this->roll_cage_tare_weight_kg`
  - `gross_weight_kg`: `$this->gross_weight_kg !== null ? (string) $this->gross_weight_kg : null`
  - `net_weight_kg`: `$this->net_weight_kg !== null ? (string) $this->net_weight_kg : null`
  - `direction`: `$this->direction->value`
  - `contact_id`: `$this->contact_id`
  - `customer`: `$this->relationLoaded('customer') ? ContactName::summary($this->customer) : null`
  - `read_epc_tags_list`: `$this->read_epc_tags_list`
  - `accepted_epc_tags`: `$this->accepted_epc_tags ?? []`
  - `rejected_reads`: `$this->rejected_reads ?? []`
  - `alerts`: `$this->alerts ?? []`
  - `raw_reads_count`: `$this->raw_reads_count`
  - `accepted_count`: `$this->accepted_count`
  - `rejected_count`: `$this->rejected_count`
  - `generated_ddt_id`: `$this->generated_ddt_id`
  - `generated_ddt_number`: `$this->generated_ddt_number`
  - `scanned_at`: `$this->scanned_at->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/industrial-laundry/wash-batches`

- **Route Name**: `industrial-laundry.wash-batches.index`
- **Action**: `Modules\IndustrialLaundry\Http\Controllers\WashBatchController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_laundry`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `status`
  - `from`
  - `to`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IndustrialLaundry\Http\Requests\ListFiltersRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `q`: `['nullable', 'string', 'max:80']`
    - `state`: `['nullable', Rule::in(LifecycleState::values())]`
    - `article_type`: `['nullable', Rule::in(ArticleType::values())]`
    - `customer_id`: `['nullable', 'uuid']`
    - `contact_id`: `['nullable', 'uuid']`
    - `segment`: `['nullable', Rule::in(CustomerSegment::values())]`
    - `direction`: `['nullable', Rule::in(ScanDirection::values())]`
    - `status`: `['nullable', 'string', Rule::in([...CertificationStatus::values(), 'drafted', 'invoiced'])]`
    - `active`: `['nullable', 'boolean']`
    - `days`: `['nullable', 'integer', 'between:1,3650']`
    - `as_of`: `['nullable', 'date']`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date']`
    - `barcode`: `['nullable', 'string', 'max:60']`
    - `limit_reached_only`: `['nullable', 'boolean']`
    - `with_preview`: `['nullable', 'boolean']`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'between:1,100']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/industrial-laundry/wash-batches`

- **Route Name**: `industrial-laundry.wash-batches.store`
- **Action**: `Modules\IndustrialLaundry\Http\Controllers\WashBatchController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_laundry`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IndustrialLaundry\Http\Requests\CreateWashBatchRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `batch_code`: `['nullable', 'string', 'max:60']`
    - `program_code`: `['required', 'string', 'max:40']`
    - `rabc_risk_zone`: `['nullable', Rule::in(RabcRiskZone::values())]`
    - `scan_session_ids`: `['required', 'array', 'min:1', 'max:200']`
    - `scan_session_ids.*`: `['uuid', 'distinct']`
    - `operator_name`: `['nullable', 'string', 'max:160']`
    - `washed_at`: `['nullable', 'date']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\IndustrialLaundry\Http\Resources\WashBatchResource`
  - `id`: `$this->id`
  - `batch_code`: `$this->batch_code`
  - `disinfection_thermal_chem_program_code`: `$this->disinfection_thermal_chem_program_code`
  - `rabc_risk_zone`: `$this->rabc_risk_zone->value`
  - `rabc_control_status`: `$this->rabc_control_status->value`
  - `target_temperature_c`: `(string) $this->target_temperature_c`
  - `target_hold_minutes`: `$this->target_hold_minutes`
  - `target_chemical_dosing_ml_per_kg`: `$this->target_chemical_dosing_ml_per_kg !== null ? (string) $this->target_chemical_dosing_ml_per_kg : null`
  - `measured_temperature_c`: `$this->measured_temperature_c !== null ? (string) $this->measured_temperature_c : null`
  - `measured_hold_minutes`: `$this->measured_hold_minutes`
  - `measured_chemical_dosing_ml_per_kg`: `$this->measured_chemical_dosing_ml_per_kg !== null ? (string) $this->measured_chemical_dosing_ml_per_kg : null`
  - `microbiological_cfu_per_25cm2`: `$this->microbiological_cfu_per_25cm2 !== null ? (string) $this->microbiological_cfu_per_25cm2 : null`
  - `load_net_weight_kg`: `(string) $this->load_net_weight_kg`
  - `garments_count`: `$this->garments_count`
  - `operator_name`: `$this->operator_name`
  - `verifier_name`: `$this->verifier_name`
  - `violations`: `$this->violations ?? []`
  - `washed_at`: `$this->washed_at?->toIso8601String()`
  - `certified_at`: `$this->certified_at?->toIso8601String()`
  - `scan_session_ids`: `$this->relationLoaded('sessions') ? $this->sessions->pluck('id')->map(static fn($id): string => (string) $id)->values()->all() : null`
  - `garment_ids`: `$this->relationLoaded('garments') ? $this->garments->pluck('id')->map(static fn($id): string => (string) $id)->values()->all() : null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/industrial-laundry/wash-batches/{id}`

- **Route Name**: `industrial-laundry.wash-batches.show`
- **Action**: `Modules\IndustrialLaundry\Http\Controllers\WashBatchController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_laundry`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\IndustrialLaundry\Http\Resources\WashBatchResource`
  - `id`: `$this->id`
  - `batch_code`: `$this->batch_code`
  - `disinfection_thermal_chem_program_code`: `$this->disinfection_thermal_chem_program_code`
  - `rabc_risk_zone`: `$this->rabc_risk_zone->value`
  - `rabc_control_status`: `$this->rabc_control_status->value`
  - `target_temperature_c`: `(string) $this->target_temperature_c`
  - `target_hold_minutes`: `$this->target_hold_minutes`
  - `target_chemical_dosing_ml_per_kg`: `$this->target_chemical_dosing_ml_per_kg !== null ? (string) $this->target_chemical_dosing_ml_per_kg : null`
  - `measured_temperature_c`: `$this->measured_temperature_c !== null ? (string) $this->measured_temperature_c : null`
  - `measured_hold_minutes`: `$this->measured_hold_minutes`
  - `measured_chemical_dosing_ml_per_kg`: `$this->measured_chemical_dosing_ml_per_kg !== null ? (string) $this->measured_chemical_dosing_ml_per_kg : null`
  - `microbiological_cfu_per_25cm2`: `$this->microbiological_cfu_per_25cm2 !== null ? (string) $this->microbiological_cfu_per_25cm2 : null`
  - `load_net_weight_kg`: `(string) $this->load_net_weight_kg`
  - `garments_count`: `$this->garments_count`
  - `operator_name`: `$this->operator_name`
  - `verifier_name`: `$this->verifier_name`
  - `violations`: `$this->violations ?? []`
  - `washed_at`: `$this->washed_at?->toIso8601String()`
  - `certified_at`: `$this->certified_at?->toIso8601String()`
  - `scan_session_ids`: `$this->relationLoaded('sessions') ? $this->sessions->pluck('id')->map(static fn($id): string => (string) $id)->values()->all() : null`
  - `garment_ids`: `$this->relationLoaded('garments') ? $this->garments->pluck('id')->map(static fn($id): string => (string) $id)->values()->all() : null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/industrial-laundry/wash-batches/{id}/certify`

- **Route Name**: `industrial-laundry.wash-batches.certify`
- **Action**: `Modules\IndustrialLaundry\Http\Controllers\WashBatchController@certify`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_laundry`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IndustrialLaundry\Http\Requests\CertifyWashBatchRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `measured_temperature_c`: `['nullable', 'numeric', 'between:0,150']`
    - `measured_hold_minutes`: `['nullable', 'integer', 'between:0,1440']`
    - `measured_chemical_dosing_ml_per_kg`: `['nullable', 'numeric', 'min:0', 'max:10000']`
    - `microbiological_cfu_per_25cm2`: `['nullable', 'numeric', 'min:0', 'max:1000000']`
    - `verifier_name`: `['required', 'string', 'max:160']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\IndustrialLaundry\Http\Resources\WashBatchResource`
  - `id`: `$this->id`
  - `batch_code`: `$this->batch_code`
  - `disinfection_thermal_chem_program_code`: `$this->disinfection_thermal_chem_program_code`
  - `rabc_risk_zone`: `$this->rabc_risk_zone->value`
  - `rabc_control_status`: `$this->rabc_control_status->value`
  - `target_temperature_c`: `(string) $this->target_temperature_c`
  - `target_hold_minutes`: `$this->target_hold_minutes`
  - `target_chemical_dosing_ml_per_kg`: `$this->target_chemical_dosing_ml_per_kg !== null ? (string) $this->target_chemical_dosing_ml_per_kg : null`
  - `measured_temperature_c`: `$this->measured_temperature_c !== null ? (string) $this->measured_temperature_c : null`
  - `measured_hold_minutes`: `$this->measured_hold_minutes`
  - `measured_chemical_dosing_ml_per_kg`: `$this->measured_chemical_dosing_ml_per_kg !== null ? (string) $this->measured_chemical_dosing_ml_per_kg : null`
  - `microbiological_cfu_per_25cm2`: `$this->microbiological_cfu_per_25cm2 !== null ? (string) $this->microbiological_cfu_per_25cm2 : null`
  - `load_net_weight_kg`: `(string) $this->load_net_weight_kg`
  - `garments_count`: `$this->garments_count`
  - `operator_name`: `$this->operator_name`
  - `verifier_name`: `$this->verifier_name`
  - `violations`: `$this->violations ?? []`
  - `washed_at`: `$this->washed_at?->toIso8601String()`
  - `certified_at`: `$this->certified_at?->toIso8601String()`
  - `scan_session_ids`: `$this->relationLoaded('sessions') ? $this->sessions->pluck('id')->map(static fn($id): string => (string) $id)->values()->all() : null`
  - `garment_ids`: `$this->relationLoaded('garments') ? $this->garments->pluck('id')->map(static fn($id): string => (string) $id)->values()->all() : null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

