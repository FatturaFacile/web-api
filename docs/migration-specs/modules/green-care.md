# Modulo: GREEN CARE

Totale endpoint: **47**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/green-care/contracts` | `green-care.contracts.index` | `Modules\GreenCare\Http\Controllers\ContractController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care` |
| `POST` | `/api/v1/green-care/contracts` | `green-care.contracts.store` | `Modules\GreenCare\Http\Controllers\ContractController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care` |
| `GET|HEAD` | `/api/v1/green-care/contracts/{id}` | `green-care.contracts.show` | `Modules\GreenCare\Http\Controllers\ContractController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care` |
| `PUT` | `/api/v1/green-care/contracts/{id}` | `green-care.contracts.update` | `Modules\GreenCare\Http\Controllers\ContractController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care` |
| `DELETE` | `/api/v1/green-care/contracts/{id}` | `green-care.contracts.destroy` | `Modules\GreenCare\Http\Controllers\ContractController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care` |
| `POST` | `/api/v1/green-care/contracts/{id}/activate` | `green-care.contracts.activate` | `Modules\GreenCare\Http\Controllers\ContractController@activate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care` |
| `POST` | `/api/v1/green-care/contracts/{id}/billing-preview` | `green-care.contracts.billing-preview` | `Modules\GreenCare\Http\Controllers\ContractController@billingPreview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care` |
| `POST` | `/api/v1/green-care/contracts/{id}/generate-invoice` | `green-care.contracts.generate-invoice` | `Modules\GreenCare\Http\Controllers\ContractController@generateInvoice` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care` |
| `POST` | `/api/v1/green-care/contracts/{id}/suspend` | `green-care.contracts.suspend` | `Modules\GreenCare\Http\Controllers\ContractController@suspend` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care` |
| `GET|HEAD` | `/api/v1/green-care/crews` | `green-care.crews.index` | `Modules\GreenCare\Http\Controllers\CrewController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care` |
| `POST` | `/api/v1/green-care/crews` | `green-care.crews.store` | `Modules\GreenCare\Http\Controllers\CrewController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care` |
| `GET|HEAD` | `/api/v1/green-care/crews/{id}` | `green-care.crews.show` | `Modules\GreenCare\Http\Controllers\CrewController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care` |
| `PUT` | `/api/v1/green-care/crews/{id}` | `green-care.crews.update` | `Modules\GreenCare\Http\Controllers\CrewController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care` |
| `DELETE` | `/api/v1/green-care/crews/{id}` | `green-care.crews.destroy` | `Modules\GreenCare\Http\Controllers\CrewController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care` |
| `GET|HEAD` | `/api/v1/green-care/dashboard` | `green-care.dashboard` | `Modules\GreenCare\Http\Controllers\DashboardController@dashboard` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care` |
| `GET|HEAD` | `/api/v1/green-care/licenses` | `green-care.licenses.index` | `Modules\GreenCare\Http\Controllers\LicenseController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care` |
| `POST` | `/api/v1/green-care/licenses` | `green-care.licenses.store` | `Modules\GreenCare\Http\Controllers\LicenseController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care` |
| `PUT` | `/api/v1/green-care/licenses/{id}` | `green-care.licenses.update` | `Modules\GreenCare\Http\Controllers\LicenseController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care` |
| `DELETE` | `/api/v1/green-care/licenses/{id}` | `green-care.licenses.destroy` | `Modules\GreenCare\Http\Controllers\LicenseController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care` |
| `GET|HEAD` | `/api/v1/green-care/reference` | `green-care.reference` | `Modules\GreenCare\Http\Controllers\DashboardController@reference` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care` |
| `POST` | `/api/v1/green-care/route-stops/{id}/intervention` | `green-care.stops.intervention` | `Modules\GreenCare\Http\Controllers\StopController@intervention` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care` |
| `POST` | `/api/v1/green-care/route-stops/{id}/photos` | `green-care.stops.photos.upload` | `Modules\GreenCare\Http\Controllers\StopController@uploadPhotos` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care` |
| `GET|HEAD` | `/api/v1/green-care/route-stops/{id}/photos/{type}/{index}` | `green-care.stops.photos.download` | `Modules\GreenCare\Http\Controllers\StopController@downloadPhoto` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care` |
| `GET|HEAD` | `/api/v1/green-care/routes` | `green-care.routes.index` | `Modules\GreenCare\Http\Controllers\RouteController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care` |
| `POST` | `/api/v1/green-care/routes` | `green-care.routes.store` | `Modules\GreenCare\Http\Controllers\RouteController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care` |
| `POST` | `/api/v1/green-care/routes/auto-reschedule-weather` | `green-care.routes.auto-reschedule-weather` | `Modules\GreenCare\Http\Controllers\RouteController@autoRescheduleWeather` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care` |
| `POST` | `/api/v1/green-care/routes/optimize` | `green-care.routes.optimize` | `Modules\GreenCare\Http\Controllers\RouteController@optimize` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care` |
| `GET|HEAD` | `/api/v1/green-care/routes/{id}` | `green-care.routes.show` | `Modules\GreenCare\Http\Controllers\RouteController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care` |
| `PUT` | `/api/v1/green-care/routes/{id}` | `green-care.routes.update` | `Modules\GreenCare\Http\Controllers\RouteController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care` |
| `DELETE` | `/api/v1/green-care/routes/{id}` | `green-care.routes.destroy` | `Modules\GreenCare\Http\Controllers\RouteController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care` |
| `POST` | `/api/v1/green-care/routes/{id}/refresh-weather` | `green-care.routes.refresh-weather` | `Modules\GreenCare\Http\Controllers\RouteController@refreshWeather` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care` |
| `GET|HEAD` | `/api/v1/green-care/sites` | `green-care.sites.index` | `Modules\GreenCare\Http\Controllers\SiteController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care` |
| `POST` | `/api/v1/green-care/sites` | `green-care.sites.store` | `Modules\GreenCare\Http\Controllers\SiteController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care` |
| `GET|HEAD` | `/api/v1/green-care/sites/{id}` | `green-care.sites.show` | `Modules\GreenCare\Http\Controllers\SiteController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care` |
| `PUT` | `/api/v1/green-care/sites/{id}` | `green-care.sites.update` | `Modules\GreenCare\Http\Controllers\SiteController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care` |
| `DELETE` | `/api/v1/green-care/sites/{id}` | `green-care.sites.destroy` | `Modules\GreenCare\Http\Controllers\SiteController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care` |
| `GET|HEAD` | `/api/v1/green-care/slips` | `green-care.slips.index` | `Modules\GreenCare\Http\Controllers\WasteSlipController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care` |
| `POST` | `/api/v1/green-care/slips` | `green-care.slips.store` | `Modules\GreenCare\Http\Controllers\WasteSlipController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care` |
| `GET|HEAD` | `/api/v1/green-care/slips/summary` | `green-care.slips.summary` | `Modules\GreenCare\Http\Controllers\WasteSlipController@summary` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care` |
| `GET|HEAD` | `/api/v1/green-care/slips/{id}` | `green-care.slips.show` | `Modules\GreenCare\Http\Controllers\WasteSlipController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care` |
| `PUT` | `/api/v1/green-care/slips/{id}` | `green-care.slips.update` | `Modules\GreenCare\Http\Controllers\WasteSlipController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care` |
| `DELETE` | `/api/v1/green-care/slips/{id}` | `green-care.slips.destroy` | `Modules\GreenCare\Http\Controllers\WasteSlipController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care` |
| `GET|HEAD` | `/api/v1/green-care/treatments` | `green-care.treatments.index` | `Modules\GreenCare\Http\Controllers\TreatmentController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care` |
| `POST` | `/api/v1/green-care/treatments` | `green-care.treatments.store` | `Modules\GreenCare\Http\Controllers\TreatmentController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care` |
| `GET|HEAD` | `/api/v1/green-care/treatments/export-pdf` | `green-care.treatments.export-pdf` | `Modules\GreenCare\Http\Controllers\TreatmentController@exportPdf` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care` |
| `POST` | `/api/v1/green-care/treatments/validate-license` | `green-care.treatments.validate-license` | `Modules\GreenCare\Http\Controllers\TreatmentController@validateLicense` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care` |
| `GET|HEAD` | `/api/v1/green-care/treatments/{id}` | `green-care.treatments.show` | `Modules\GreenCare\Http\Controllers\TreatmentController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/green-care/contracts`

- **Route Name**: `green-care.contracts.index`
- **Action**: `Modules\GreenCare\Http\Controllers\ContractController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care`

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

### `POST /api/v1/green-care/contracts`

- **Route Name**: `green-care.contracts.store`
- **Action**: `Modules\GreenCare\Http\Controllers\ContractController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GreenCare\Http\Requests\SaveContractRequest`
  - **Regole**:
    - `contract_number`: `['sometimes', 'nullable', 'string', 'max:40', $this->uniqueInTenant('seasonal_maintenance_contracts', 'contract_number', is_string($id) ? $id : null)]`
    - `site_id`: `['required', 'uuid', $this->inTenant('green_space_sites')]`
    - `customer_id`: `['required', 'uuid', $this->inTenant('contacts')]`
    - `condominium_administrator_id`: `['nullable', 'uuid', $this->inTenant('contacts')]`
    - `season_start_date`: `['required', 'date']`
    - `season_end_date`: `['required', 'date', 'after:season_start_date']`
    - `billing_mode`: `['required', Rule::in(BillingMode::values())]`
    - `included_passages_count`: `['nullable', 'integer', 'min:0', 'max:1000']`
    - `extra_passage_unit_price`: `['nullable', 'numeric', 'min:0', 'max:9999999']`
    - `fixed_fee_amount`: `['nullable', 'numeric', 'min:0', 'max:99999999']`
    - `installment_frequency`: `['nullable', Rule::in(InstallmentFrequency::values())]`
    - `time_and_material_hourly_rate`: `['nullable', 'numeric', 'min:0', 'max:99999']`
    - `snow_removal_standby_fee`: `['nullable', 'numeric', 'min:0', 'max:99999999']`
    - `snow_trigger_threshold_cm`: `['nullable', 'numeric', 'min:0', 'max:1000', 'required_with:snow_removal_standby_fee']`
    - `included_services`: `['nullable', 'array']`
    - `included_services.*`: `['string', Rule::in(array_map(static fn(ServiceType $type): string => $type->value, ServiceType::cases()))]`
    - `auto_bill_extra_passages`: `['sometimes', 'boolean']`
    - `apply_condominium_withholding`: `['sometimes', 'boolean']`
    - `is_condominium`: `['sometimes', 'boolean']`
    - `condominium_fiscal_code`: `['nullable', 'string', 'max:20', 'required_if:is_condominium,true']`
    - `vat_rate`: `['nullable', 'numeric', 'min:0', 'max:100']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\GreenCare\Http\Resources\ContractResource`
  - `id`: `$this->id`
  - `contract_number`: `$this->contract_number`
  - `site_id`: `$this->site_id`
  - `site_name`: `$this->site->name ?? null`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `ContactName::of($this->customer)`
  - `condominium_administrator_id`: `$this->condominium_administrator_id`
  - `condominium_administrator_name`: `ContactName::of($this->condominiumAdministrator)`
  - `season_start_date`: `$this->season_start_date->format('Y-m-d')`
  - `season_end_date`: `$this->season_end_date->format('Y-m-d')`
  - `billing_mode`: `$this->billing_mode->value`
  - `included_passages_count`: `$this->included_passages_count`
  - `completed_passages_count`: `$this->completed_passages_count`
  - `extra_passages_count`: `$this->extraPassagesCount()`
  - `extra_passage_unit_price`: `(float) $this->extra_passage_unit_price`
  - `fixed_fee_amount`: `(float) $this->fixed_fee_amount`
  - `installment_frequency`: `$this->installment_frequency->value`
  - `installments_billed`: `$this->installments_billed`
  - `time_and_material_hourly_rate`: `(float) $this->time_and_material_hourly_rate`
  - `snow_removal_standby_fee`: `$this->snow_removal_standby_fee === null ? null : (float) $this->snow_removal_standby_fee`
  - `snow_trigger_threshold_cm`: `$this->snow_trigger_threshold_cm === null ? null : (float) $this->snow_trigger_threshold_cm`
  - `included_services`: `$this->included_services ?? []`
  - `auto_bill_extra_passages`: `$this->auto_bill_extra_passages`
  - `apply_condominium_withholding`: `$this->apply_condominium_withholding`
  - `is_condominium`: `$this->is_condominium`
  - `condominium_fiscal_code`: `$this->condominium_fiscal_code`
  - `vat_rate`: `(float) $this->vat_rate`
  - `jurisdiction`: `$this->jurisdiction`
  - `status`: `$this->status->value`
  - `passage_counter`: `app(PassageTracker::class)->counter($this->resource)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/green-care/contracts/{id}`

- **Route Name**: `green-care.contracts.show`
- **Action**: `Modules\GreenCare\Http\Controllers\ContractController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\GreenCare\Http\Resources\ContractResource`
  - `id`: `$this->id`
  - `contract_number`: `$this->contract_number`
  - `site_id`: `$this->site_id`
  - `site_name`: `$this->site->name ?? null`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `ContactName::of($this->customer)`
  - `condominium_administrator_id`: `$this->condominium_administrator_id`
  - `condominium_administrator_name`: `ContactName::of($this->condominiumAdministrator)`
  - `season_start_date`: `$this->season_start_date->format('Y-m-d')`
  - `season_end_date`: `$this->season_end_date->format('Y-m-d')`
  - `billing_mode`: `$this->billing_mode->value`
  - `included_passages_count`: `$this->included_passages_count`
  - `completed_passages_count`: `$this->completed_passages_count`
  - `extra_passages_count`: `$this->extraPassagesCount()`
  - `extra_passage_unit_price`: `(float) $this->extra_passage_unit_price`
  - `fixed_fee_amount`: `(float) $this->fixed_fee_amount`
  - `installment_frequency`: `$this->installment_frequency->value`
  - `installments_billed`: `$this->installments_billed`
  - `time_and_material_hourly_rate`: `(float) $this->time_and_material_hourly_rate`
  - `snow_removal_standby_fee`: `$this->snow_removal_standby_fee === null ? null : (float) $this->snow_removal_standby_fee`
  - `snow_trigger_threshold_cm`: `$this->snow_trigger_threshold_cm === null ? null : (float) $this->snow_trigger_threshold_cm`
  - `included_services`: `$this->included_services ?? []`
  - `auto_bill_extra_passages`: `$this->auto_bill_extra_passages`
  - `apply_condominium_withholding`: `$this->apply_condominium_withholding`
  - `is_condominium`: `$this->is_condominium`
  - `condominium_fiscal_code`: `$this->condominium_fiscal_code`
  - `vat_rate`: `(float) $this->vat_rate`
  - `jurisdiction`: `$this->jurisdiction`
  - `status`: `$this->status->value`
  - `passage_counter`: `app(PassageTracker::class)->counter($this->resource)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/green-care/contracts/{id}`

- **Route Name**: `green-care.contracts.update`
- **Action**: `Modules\GreenCare\Http\Controllers\ContractController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GreenCare\Http\Requests\SaveContractRequest`
  - **Regole**:
    - `contract_number`: `['sometimes', 'nullable', 'string', 'max:40', $this->uniqueInTenant('seasonal_maintenance_contracts', 'contract_number', is_string($id) ? $id : null)]`
    - `site_id`: `['required', 'uuid', $this->inTenant('green_space_sites')]`
    - `customer_id`: `['required', 'uuid', $this->inTenant('contacts')]`
    - `condominium_administrator_id`: `['nullable', 'uuid', $this->inTenant('contacts')]`
    - `season_start_date`: `['required', 'date']`
    - `season_end_date`: `['required', 'date', 'after:season_start_date']`
    - `billing_mode`: `['required', Rule::in(BillingMode::values())]`
    - `included_passages_count`: `['nullable', 'integer', 'min:0', 'max:1000']`
    - `extra_passage_unit_price`: `['nullable', 'numeric', 'min:0', 'max:9999999']`
    - `fixed_fee_amount`: `['nullable', 'numeric', 'min:0', 'max:99999999']`
    - `installment_frequency`: `['nullable', Rule::in(InstallmentFrequency::values())]`
    - `time_and_material_hourly_rate`: `['nullable', 'numeric', 'min:0', 'max:99999']`
    - `snow_removal_standby_fee`: `['nullable', 'numeric', 'min:0', 'max:99999999']`
    - `snow_trigger_threshold_cm`: `['nullable', 'numeric', 'min:0', 'max:1000', 'required_with:snow_removal_standby_fee']`
    - `included_services`: `['nullable', 'array']`
    - `included_services.*`: `['string', Rule::in(array_map(static fn(ServiceType $type): string => $type->value, ServiceType::cases()))]`
    - `auto_bill_extra_passages`: `['sometimes', 'boolean']`
    - `apply_condominium_withholding`: `['sometimes', 'boolean']`
    - `is_condominium`: `['sometimes', 'boolean']`
    - `condominium_fiscal_code`: `['nullable', 'string', 'max:20', 'required_if:is_condominium,true']`
    - `vat_rate`: `['nullable', 'numeric', 'min:0', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\GreenCare\Http\Resources\ContractResource`
  - `id`: `$this->id`
  - `contract_number`: `$this->contract_number`
  - `site_id`: `$this->site_id`
  - `site_name`: `$this->site->name ?? null`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `ContactName::of($this->customer)`
  - `condominium_administrator_id`: `$this->condominium_administrator_id`
  - `condominium_administrator_name`: `ContactName::of($this->condominiumAdministrator)`
  - `season_start_date`: `$this->season_start_date->format('Y-m-d')`
  - `season_end_date`: `$this->season_end_date->format('Y-m-d')`
  - `billing_mode`: `$this->billing_mode->value`
  - `included_passages_count`: `$this->included_passages_count`
  - `completed_passages_count`: `$this->completed_passages_count`
  - `extra_passages_count`: `$this->extraPassagesCount()`
  - `extra_passage_unit_price`: `(float) $this->extra_passage_unit_price`
  - `fixed_fee_amount`: `(float) $this->fixed_fee_amount`
  - `installment_frequency`: `$this->installment_frequency->value`
  - `installments_billed`: `$this->installments_billed`
  - `time_and_material_hourly_rate`: `(float) $this->time_and_material_hourly_rate`
  - `snow_removal_standby_fee`: `$this->snow_removal_standby_fee === null ? null : (float) $this->snow_removal_standby_fee`
  - `snow_trigger_threshold_cm`: `$this->snow_trigger_threshold_cm === null ? null : (float) $this->snow_trigger_threshold_cm`
  - `included_services`: `$this->included_services ?? []`
  - `auto_bill_extra_passages`: `$this->auto_bill_extra_passages`
  - `apply_condominium_withholding`: `$this->apply_condominium_withholding`
  - `is_condominium`: `$this->is_condominium`
  - `condominium_fiscal_code`: `$this->condominium_fiscal_code`
  - `vat_rate`: `(float) $this->vat_rate`
  - `jurisdiction`: `$this->jurisdiction`
  - `status`: `$this->status->value`
  - `passage_counter`: `app(PassageTracker::class)->counter($this->resource)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/green-care/contracts/{id}`

- **Route Name**: `green-care.contracts.destroy`
- **Action**: `Modules\GreenCare\Http\Controllers\ContractController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('contract_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/green-care/contracts/{id}/activate`

- **Route Name**: `green-care.contracts.activate`
- **Action**: `Modules\GreenCare\Http\Controllers\ContractController@activate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GreenCare\Http\Requests\NoInputRequest`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\GreenCare\Http\Resources\ContractResource`
  - `id`: `$this->id`
  - `contract_number`: `$this->contract_number`
  - `site_id`: `$this->site_id`
  - `site_name`: `$this->site->name ?? null`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `ContactName::of($this->customer)`
  - `condominium_administrator_id`: `$this->condominium_administrator_id`
  - `condominium_administrator_name`: `ContactName::of($this->condominiumAdministrator)`
  - `season_start_date`: `$this->season_start_date->format('Y-m-d')`
  - `season_end_date`: `$this->season_end_date->format('Y-m-d')`
  - `billing_mode`: `$this->billing_mode->value`
  - `included_passages_count`: `$this->included_passages_count`
  - `completed_passages_count`: `$this->completed_passages_count`
  - `extra_passages_count`: `$this->extraPassagesCount()`
  - `extra_passage_unit_price`: `(float) $this->extra_passage_unit_price`
  - `fixed_fee_amount`: `(float) $this->fixed_fee_amount`
  - `installment_frequency`: `$this->installment_frequency->value`
  - `installments_billed`: `$this->installments_billed`
  - `time_and_material_hourly_rate`: `(float) $this->time_and_material_hourly_rate`
  - `snow_removal_standby_fee`: `$this->snow_removal_standby_fee === null ? null : (float) $this->snow_removal_standby_fee`
  - `snow_trigger_threshold_cm`: `$this->snow_trigger_threshold_cm === null ? null : (float) $this->snow_trigger_threshold_cm`
  - `included_services`: `$this->included_services ?? []`
  - `auto_bill_extra_passages`: `$this->auto_bill_extra_passages`
  - `apply_condominium_withholding`: `$this->apply_condominium_withholding`
  - `is_condominium`: `$this->is_condominium`
  - `condominium_fiscal_code`: `$this->condominium_fiscal_code`
  - `vat_rate`: `(float) $this->vat_rate`
  - `jurisdiction`: `$this->jurisdiction`
  - `status`: `$this->status->value`
  - `passage_counter`: `app(PassageTracker::class)->counter($this->resource)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/green-care/contracts/{id}/billing-preview`

- **Route Name**: `green-care.contracts.billing-preview`
- **Action**: `Modules\GreenCare\Http\Controllers\ContractController@billingPreview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GreenCare\Http\Requests\BillingRequest`
  - **Regole**:
    - `period_start`: `['nullable', 'date']`
    - `period_end`: `['nullable', 'date', 'after_or_equal:period_start']`
    - `include_installment`: `['sometimes', 'boolean']`
    - `include_snow_standby`: `['sometimes', 'boolean']`
    - `include_extra_passages`: `['sometimes', 'boolean']`
    - `include_time_and_material`: `['sometimes', 'boolean']`
    - `include_waste`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($handler->handle($this->command($request, $contract->id, true)), $this->message('billing_previewed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/green-care/contracts/{id}/generate-invoice`

- **Route Name**: `green-care.contracts.generate-invoice`
- **Action**: `Modules\GreenCare\Http\Controllers\ContractController@generateInvoice`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GreenCare\Http\Requests\BillingRequest`
  - **Regole**:
    - `period_start`: `['nullable', 'date']`
    - `period_end`: `['nullable', 'date', 'after_or_equal:period_start']`
    - `include_installment`: `['sometimes', 'boolean']`
    - `include_snow_standby`: `['sometimes', 'boolean']`
    - `include_extra_passages`: `['sometimes', 'boolean']`
    - `include_time_and_material`: `['sometimes', 'boolean']`
    - `include_waste`: `['sometimes', 'boolean']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **Inline Response**: `createdResponse($handler->handle($this->command($request, $contract->id, false)), $this->message('invoice_generated'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/green-care/contracts/{id}/suspend`

- **Route Name**: `green-care.contracts.suspend`
- **Action**: `Modules\GreenCare\Http\Controllers\ContractController@suspend`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GreenCare\Http\Requests\NoInputRequest`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\GreenCare\Http\Resources\ContractResource`
  - `id`: `$this->id`
  - `contract_number`: `$this->contract_number`
  - `site_id`: `$this->site_id`
  - `site_name`: `$this->site->name ?? null`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `ContactName::of($this->customer)`
  - `condominium_administrator_id`: `$this->condominium_administrator_id`
  - `condominium_administrator_name`: `ContactName::of($this->condominiumAdministrator)`
  - `season_start_date`: `$this->season_start_date->format('Y-m-d')`
  - `season_end_date`: `$this->season_end_date->format('Y-m-d')`
  - `billing_mode`: `$this->billing_mode->value`
  - `included_passages_count`: `$this->included_passages_count`
  - `completed_passages_count`: `$this->completed_passages_count`
  - `extra_passages_count`: `$this->extraPassagesCount()`
  - `extra_passage_unit_price`: `(float) $this->extra_passage_unit_price`
  - `fixed_fee_amount`: `(float) $this->fixed_fee_amount`
  - `installment_frequency`: `$this->installment_frequency->value`
  - `installments_billed`: `$this->installments_billed`
  - `time_and_material_hourly_rate`: `(float) $this->time_and_material_hourly_rate`
  - `snow_removal_standby_fee`: `$this->snow_removal_standby_fee === null ? null : (float) $this->snow_removal_standby_fee`
  - `snow_trigger_threshold_cm`: `$this->snow_trigger_threshold_cm === null ? null : (float) $this->snow_trigger_threshold_cm`
  - `included_services`: `$this->included_services ?? []`
  - `auto_bill_extra_passages`: `$this->auto_bill_extra_passages`
  - `apply_condominium_withholding`: `$this->apply_condominium_withholding`
  - `is_condominium`: `$this->is_condominium`
  - `condominium_fiscal_code`: `$this->condominium_fiscal_code`
  - `vat_rate`: `(float) $this->vat_rate`
  - `jurisdiction`: `$this->jurisdiction`
  - `status`: `$this->status->value`
  - `passage_counter`: `app(PassageTracker::class)->counter($this->resource)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/green-care/crews`

- **Route Name**: `green-care.crews.index`
- **Action**: `Modules\GreenCare\Http\Controllers\CrewController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'members.licenses'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/green-care/crews`

- **Route Name**: `green-care.crews.store`
- **Action**: `Modules\GreenCare\Http\Controllers\CrewController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GreenCare\Http\Requests\SaveCrewRequest`
  - **Regole**:
    - `__raw__`: `$id = $this->route('id');
$rules = ['code' => ['required', 'string', 'max:40', $this->uniqueInTenant('crew_teams', 'code', is_string($id) ? $id : null)], 'name' => ['required', 'string', 'max:190'], 'default_vehicle_plate' => ['nullable', 'string', 'max:20'], 'default_trailer_plate' => ['nullable', 'string', 'max:20'], 'equipment' => ['nullable', 'array'], 'daily_capacity_minutes' => ['nullable', 'integer', 'min:30', 'max:1440'], 'depot_latitude' => ['nullable', 'numeric', 'between:-90,90', 'required_with:depot_longitude'], 'depot_longitude' => ['nullable', 'numeric', 'between:-180,180', 'required_with:depot_latitude'], 'is_active' => ['sometimes', 'boolean'], 'members' => ['sometimes', 'array', 'max:50'], 'members.*.id' => ['nullable', 'uuid', $this->inTenant('crew_team_members')], 'members.*.name' => ['required', 'string', 'max:190'], 'members.*.user_id' => ['nullable', 'uuid'], 'members.*.role' => ['nullable', 'string', 'max:60'], 'members.*.hourly_rate' => ['nullable', 'numeric', 'min:0', 'max:99999']];
foreach (EquipmentType::cases() as $type) {
    $rules['equipment.' . $type->value] = ['nullable', 'integer', 'min:0', 'max:1000'];
}
return $rules;`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\GreenCare\Http\Resources\CrewResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `code`: `$this->code`
  - `default_vehicle_plate`: `$this->default_vehicle_plate`
  - `default_trailer_plate`: `$this->default_trailer_plate`
  - `equipment`: `RoutePlanner::normalizeEquipment($this->equipment)`
  - `daily_capacity_minutes`: `$this->daily_capacity_minutes`
  - `depot_latitude`: `$this->depot_latitude === null ? null : (float) $this->depot_latitude`
  - `depot_longitude`: `$this->depot_longitude === null ? null : (float) $this->depot_longitude`
  - `is_active`: `$this->is_active`
  - `members`: `$this->members->map(static fn(CrewTeamMember $member): array => ['id' => $member->id, 'name' => $member->name, 'user_id' => $member->user_id, 'role' => $member->role, 'hourly_rate' => (float) $member->hourly_rate, 'licenses' => LicenseResource::collection($member->licenses->each(static fn($license) => $license->setRelation('operator', $member)))->resolve()])->values()->all()`
  - **Nested Resource `Modules\GreenCare\Http\Resources\LicenseResource`**:
    - `id`: `$this->id`
    - `crew_team_member_id`: `$this->crew_team_member_id`
    - `operator_name`: `$this->operator->name ?? null`
    - `license_type`: `$this->license_type->value`
    - `jurisdiction`: `$this->jurisdiction`
    - `license_number`: `$this->license_number`
    - `issuing_authority`: `$this->issuing_authority`
    - `issue_date`: `$this->issue_date->format('Y-m-d')`
    - `expiry_date`: `$this->expiry_date->format('Y-m-d')`
    - `is_active`: `$this->is_active`
    - `is_valid`: `$this->isValidOn($today)`
    - `days_to_expiry`: `(int) $today->diffInDays($this->expiry_date, false)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/green-care/crews/{id}`

- **Route Name**: `green-care.crews.show`
- **Action**: `Modules\GreenCare\Http\Controllers\CrewController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\GreenCare\Http\Resources\CrewResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `code`: `$this->code`
  - `default_vehicle_plate`: `$this->default_vehicle_plate`
  - `default_trailer_plate`: `$this->default_trailer_plate`
  - `equipment`: `RoutePlanner::normalizeEquipment($this->equipment)`
  - `daily_capacity_minutes`: `$this->daily_capacity_minutes`
  - `depot_latitude`: `$this->depot_latitude === null ? null : (float) $this->depot_latitude`
  - `depot_longitude`: `$this->depot_longitude === null ? null : (float) $this->depot_longitude`
  - `is_active`: `$this->is_active`
  - `members`: `$this->members->map(static fn(CrewTeamMember $member): array => ['id' => $member->id, 'name' => $member->name, 'user_id' => $member->user_id, 'role' => $member->role, 'hourly_rate' => (float) $member->hourly_rate, 'licenses' => LicenseResource::collection($member->licenses->each(static fn($license) => $license->setRelation('operator', $member)))->resolve()])->values()->all()`
  - **Nested Resource `Modules\GreenCare\Http\Resources\LicenseResource`**:
    - `id`: `$this->id`
    - `crew_team_member_id`: `$this->crew_team_member_id`
    - `operator_name`: `$this->operator->name ?? null`
    - `license_type`: `$this->license_type->value`
    - `jurisdiction`: `$this->jurisdiction`
    - `license_number`: `$this->license_number`
    - `issuing_authority`: `$this->issuing_authority`
    - `issue_date`: `$this->issue_date->format('Y-m-d')`
    - `expiry_date`: `$this->expiry_date->format('Y-m-d')`
    - `is_active`: `$this->is_active`
    - `is_valid`: `$this->isValidOn($today)`
    - `days_to_expiry`: `(int) $today->diffInDays($this->expiry_date, false)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'members.licenses'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/green-care/crews/{id}`

- **Route Name**: `green-care.crews.update`
- **Action**: `Modules\GreenCare\Http\Controllers\CrewController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GreenCare\Http\Requests\SaveCrewRequest`
  - **Regole**:
    - `__raw__`: `$id = $this->route('id');
$rules = ['code' => ['required', 'string', 'max:40', $this->uniqueInTenant('crew_teams', 'code', is_string($id) ? $id : null)], 'name' => ['required', 'string', 'max:190'], 'default_vehicle_plate' => ['nullable', 'string', 'max:20'], 'default_trailer_plate' => ['nullable', 'string', 'max:20'], 'equipment' => ['nullable', 'array'], 'daily_capacity_minutes' => ['nullable', 'integer', 'min:30', 'max:1440'], 'depot_latitude' => ['nullable', 'numeric', 'between:-90,90', 'required_with:depot_longitude'], 'depot_longitude' => ['nullable', 'numeric', 'between:-180,180', 'required_with:depot_latitude'], 'is_active' => ['sometimes', 'boolean'], 'members' => ['sometimes', 'array', 'max:50'], 'members.*.id' => ['nullable', 'uuid', $this->inTenant('crew_team_members')], 'members.*.name' => ['required', 'string', 'max:190'], 'members.*.user_id' => ['nullable', 'uuid'], 'members.*.role' => ['nullable', 'string', 'max:60'], 'members.*.hourly_rate' => ['nullable', 'numeric', 'min:0', 'max:99999']];
foreach (EquipmentType::cases() as $type) {
    $rules['equipment.' . $type->value] = ['nullable', 'integer', 'min:0', 'max:1000'];
}
return $rules;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\GreenCare\Http\Resources\CrewResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `code`: `$this->code`
  - `default_vehicle_plate`: `$this->default_vehicle_plate`
  - `default_trailer_plate`: `$this->default_trailer_plate`
  - `equipment`: `RoutePlanner::normalizeEquipment($this->equipment)`
  - `daily_capacity_minutes`: `$this->daily_capacity_minutes`
  - `depot_latitude`: `$this->depot_latitude === null ? null : (float) $this->depot_latitude`
  - `depot_longitude`: `$this->depot_longitude === null ? null : (float) $this->depot_longitude`
  - `is_active`: `$this->is_active`
  - `members`: `$this->members->map(static fn(CrewTeamMember $member): array => ['id' => $member->id, 'name' => $member->name, 'user_id' => $member->user_id, 'role' => $member->role, 'hourly_rate' => (float) $member->hourly_rate, 'licenses' => LicenseResource::collection($member->licenses->each(static fn($license) => $license->setRelation('operator', $member)))->resolve()])->values()->all()`
  - **Nested Resource `Modules\GreenCare\Http\Resources\LicenseResource`**:
    - `id`: `$this->id`
    - `crew_team_member_id`: `$this->crew_team_member_id`
    - `operator_name`: `$this->operator->name ?? null`
    - `license_type`: `$this->license_type->value`
    - `jurisdiction`: `$this->jurisdiction`
    - `license_number`: `$this->license_number`
    - `issuing_authority`: `$this->issuing_authority`
    - `issue_date`: `$this->issue_date->format('Y-m-d')`
    - `expiry_date`: `$this->expiry_date->format('Y-m-d')`
    - `is_active`: `$this->is_active`
    - `is_valid`: `$this->isValidOn($today)`
    - `days_to_expiry`: `(int) $today->diffInDays($this->expiry_date, false)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/green-care/crews/{id}`

- **Route Name**: `green-care.crews.destroy`
- **Action**: `Modules\GreenCare\Http\Controllers\CrewController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('crew_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/green-care/dashboard`

- **Route Name**: `green-care.dashboard`
- **Action**: `Modules\GreenCare\Http\Controllers\DashboardController@dashboard`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($dashboard->summary((int) request()->query('year', (string) now()->year)), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/green-care/licenses`

- **Route Name**: `green-care.licenses.index`
- **Action**: `Modules\GreenCare\Http\Controllers\LicenseController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'operator'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/green-care/licenses`

- **Route Name**: `green-care.licenses.store`
- **Action**: `Modules\GreenCare\Http\Controllers\LicenseController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GreenCare\Http\Requests\SaveLicenseRequest`
  - **Regole**:
    - `crew_team_member_id`: `['required', 'uuid', $this->inTenant('crew_team_members')]`
    - `license_type`: `['required', Rule::in(LicenseType::values())]`
    - `license_number`: `['required', 'string', 'max:80']`
    - `issuing_authority`: `['nullable', 'string', 'max:190']`
    - `issue_date`: `['required', 'date']`
    - `expiry_date`: `['required', 'date', 'after:issue_date']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\GreenCare\Http\Resources\LicenseResource`
  - `id`: `$this->id`
  - `crew_team_member_id`: `$this->crew_team_member_id`
  - `operator_name`: `$this->operator->name ?? null`
  - `license_type`: `$this->license_type->value`
  - `jurisdiction`: `$this->jurisdiction`
  - `license_number`: `$this->license_number`
  - `issuing_authority`: `$this->issuing_authority`
  - `issue_date`: `$this->issue_date->format('Y-m-d')`
  - `expiry_date`: `$this->expiry_date->format('Y-m-d')`
  - `is_active`: `$this->is_active`
  - `is_valid`: `$this->isValidOn($today)`
  - `days_to_expiry`: `(int) $today->diffInDays($this->expiry_date, false)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'operator'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `PUT /api/v1/green-care/licenses/{id}`

- **Route Name**: `green-care.licenses.update`
- **Action**: `Modules\GreenCare\Http\Controllers\LicenseController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GreenCare\Http\Requests\SaveLicenseRequest`
  - **Regole**:
    - `crew_team_member_id`: `['required', 'uuid', $this->inTenant('crew_team_members')]`
    - `license_type`: `['required', Rule::in(LicenseType::values())]`
    - `license_number`: `['required', 'string', 'max:80']`
    - `issuing_authority`: `['nullable', 'string', 'max:190']`
    - `issue_date`: `['required', 'date']`
    - `expiry_date`: `['required', 'date', 'after:issue_date']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\GreenCare\Http\Resources\LicenseResource`
  - `id`: `$this->id`
  - `crew_team_member_id`: `$this->crew_team_member_id`
  - `operator_name`: `$this->operator->name ?? null`
  - `license_type`: `$this->license_type->value`
  - `jurisdiction`: `$this->jurisdiction`
  - `license_number`: `$this->license_number`
  - `issuing_authority`: `$this->issuing_authority`
  - `issue_date`: `$this->issue_date->format('Y-m-d')`
  - `expiry_date`: `$this->expiry_date->format('Y-m-d')`
  - `is_active`: `$this->is_active`
  - `is_valid`: `$this->isValidOn($today)`
  - `days_to_expiry`: `(int) $today->diffInDays($this->expiry_date, false)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'operator'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/green-care/licenses/{id}`

- **Route Name**: `green-care.licenses.destroy`
- **Action**: `Modules\GreenCare\Http\Controllers\LicenseController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('license_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/green-care/reference`

- **Route Name**: `green-care.reference`
- **Action**: `Modules\GreenCare\Http\Controllers\DashboardController@reference`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['jurisdictions' => ComplianceStrategyResolver::JURISDICTIONS, 'billing_modes' => BillingMode::values(), 'installment_frequencies' => InstallmentFrequency::values(), 'contract_statuses' => ContractStatus::values(), 'route_statuses' => RouteStatus::values(), 'weather_alert_statuses' => WeatherAlertStatus::values(), 'billing_statuses' => BillingStatus::values(), 'license_types' => $licenseTypes, 'dosage_units' => DosageUnit::values(), 'equipment_types' => EquipmentType::values(), 'services' => ServiceType::values()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/green-care/route-stops/{id}/intervention`

- **Route Name**: `green-care.stops.intervention`
- **Action**: `Modules\GreenCare\Http\Controllers\StopController@intervention`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GreenCare\Http\Requests\InterventionRequest`
  - **Regole**:
    - `checkin_at`: `['nullable', 'date']`
    - `checkout_at`: `['nullable', 'date', 'after_or_equal:checkin_at']`
    - `checkin_gps`: `['nullable', 'array']`
    - `checkin_gps.lat`: `['required_with:checkin_gps', 'numeric', 'between:-90,90']`
    - `checkin_gps.lng`: `['required_with:checkin_gps', 'numeric', 'between:-180,180']`
    - `checkin_gps.accuracy`: `['nullable', 'numeric', 'min:0']`
    - `checkout_gps`: `['nullable', 'array']`
    - `checkout_gps.lat`: `['required_with:checkout_gps', 'numeric', 'between:-90,90']`
    - `checkout_gps.lng`: `['required_with:checkout_gps', 'numeric', 'between:-180,180']`
    - `checkout_gps.accuracy`: `['nullable', 'numeric', 'min:0']`
    - `crew_hours`: `['nullable', 'array', 'max:50']`
    - `crew_hours.*.member_id`: `['required', 'uuid', $this->inTenant('crew_team_members')]`
    - `crew_hours.*.hours`: `['required', 'numeric', 'min:0', 'max:24']`
    - `machinery_hours`: `['nullable', 'array', 'max:50']`
    - `machinery_hours.*.machine`: `['required', 'string', 'max:120']`
    - `machinery_hours.*.hours`: `['required', 'numeric', 'min:0', 'max:24']`
    - `materials`: `['nullable', 'array', 'max:200']`
    - `materials.*.product_id`: `['required', 'uuid', $this->inTenant('products')]`
    - `materials.*.quantity`: `['required', 'numeric', 'gt:0', 'max:9999999']`
    - `materials.*.warehouse_id`: `['nullable', 'uuid', $this->inTenant('warehouses')]`
    - `counts_toward_contract_passage`: `['sometimes', 'boolean']`
    - `green_waste_weight_kg`: `['nullable', 'numeric', 'min:0', 'max:9999999']`
    - `waste_code`: `['nullable', 'string', 'max:30']`
    - `compost_facility_id`: `['nullable', 'uuid', $this->inTenant('contacts')]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\GreenCare\Http\Resources\StopResource`
  - `id`: `$this->id`
  - `route_schedule_id`: `$this->route_schedule_id`
  - `site_id`: `$this->site_id`
  - `site_name`: `$site->name ?? null`
  - `site_address`: `$site->address ?? null`
  - `latitude`: `$site?->latitude === null ? null : (float) $site->latitude`
  - `longitude`: `$site?->longitude === null ? null : (float) $site->longitude`
  - `contract_id`: `$this->contract_id`
  - `contract_number`: `$this->contract->contract_number ?? null`
  - `stop_order`: `$this->stop_order`
  - `planned_activities`: `$this->planned_activities ?? []`
  - `estimated_duration_minutes`: `$this->estimated_duration_minutes`
  - `actual_checkin_at`: `$this->actual_checkin_at?->toIso8601String()`
  - `actual_checkout_at`: `$this->actual_checkout_at?->toIso8601String()`
  - `checkin_gps`: `$this->checkin_gps`
  - `checkout_gps`: `$this->checkout_gps`
  - `crew_hours_logged`: `$this->crew_hours_logged ?? ['members' => [], 'total' => 0]`
  - `machinery_hours_logged`: `$this->machinery_hours_logged ?? []`
  - `materials_and_plants_used`: `$this->materials_and_plants_used ?? []`
  - `before_photos`: `$this->photoUrls('before', $this->before_photos)`
  - `after_photos`: `$this->photoUrls('after', $this->after_photos)`
  - `counts_toward_contract_passage`: `$this->counts_toward_contract_passage`
  - `is_extra_passage`: `$this->is_extra_passage`
  - `billing_status`: `$this->billing_status->value`
  - `invoice_id`: `$this->invoice_id`
  - `passage_number`: `$this->passage_number`
  - `passage_included`: `$this->contract?->included_passages_count`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/green-care/route-stops/{id}/photos`

- **Route Name**: `green-care.stops.photos.upload`
- **Action**: `Modules\GreenCare\Http\Controllers\StopController@uploadPhotos`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GreenCare\Http\Requests\UploadPhotosRequest`
  - **Regole**:
    - `type`: `['required', 'in:before,after']`
    - `files`: `['required', 'array', 'min:1', 'max:20']`
    - `files.*`: `['file', 'mimes:jpg,jpeg,png,webp,heic', 'max:' . (int) config('green_care.max_photo_kb', 10240)]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\GreenCare\Http\Resources\StopResource`
  - `id`: `$this->id`
  - `route_schedule_id`: `$this->route_schedule_id`
  - `site_id`: `$this->site_id`
  - `site_name`: `$site->name ?? null`
  - `site_address`: `$site->address ?? null`
  - `latitude`: `$site?->latitude === null ? null : (float) $site->latitude`
  - `longitude`: `$site?->longitude === null ? null : (float) $site->longitude`
  - `contract_id`: `$this->contract_id`
  - `contract_number`: `$this->contract->contract_number ?? null`
  - `stop_order`: `$this->stop_order`
  - `planned_activities`: `$this->planned_activities ?? []`
  - `estimated_duration_minutes`: `$this->estimated_duration_minutes`
  - `actual_checkin_at`: `$this->actual_checkin_at?->toIso8601String()`
  - `actual_checkout_at`: `$this->actual_checkout_at?->toIso8601String()`
  - `checkin_gps`: `$this->checkin_gps`
  - `checkout_gps`: `$this->checkout_gps`
  - `crew_hours_logged`: `$this->crew_hours_logged ?? ['members' => [], 'total' => 0]`
  - `machinery_hours_logged`: `$this->machinery_hours_logged ?? []`
  - `materials_and_plants_used`: `$this->materials_and_plants_used ?? []`
  - `before_photos`: `$this->photoUrls('before', $this->before_photos)`
  - `after_photos`: `$this->photoUrls('after', $this->after_photos)`
  - `counts_toward_contract_passage`: `$this->counts_toward_contract_passage`
  - `is_extra_passage`: `$this->is_extra_passage`
  - `billing_status`: `$this->billing_status->value`
  - `invoice_id`: `$this->invoice_id`
  - `passage_number`: `$this->passage_number`
  - `passage_included`: `$this->contract?->included_passages_count`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/green-care/route-stops/{id}/photos/{type}/{index}`

- **Route Name**: `green-care.stops.photos.download`
- **Action**: `Modules\GreenCare\Http\Controllers\StopController@downloadPhoto`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care`

#### Parametri di Route e Query String
- **Route Params**: `id`, `type`, `index`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($path === null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/green-care/routes`

- **Route Name**: `green-care.routes.index`
- **Action**: `Modules\GreenCare\Http\Controllers\RouteController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\GreenCare\Http\Resources\RouteResource`
  - `id`: `$this->id`
  - `schedule_date`: `$this->schedule_date->format('Y-m-d')`
  - `crew_team_id`: `$this->crew_team_id`
  - `crew_name`: `$this->crew->name ?? null`
  - `assigned_vehicle_plate`: `$this->assigned_vehicle_plate`
  - `assigned_trailer_plate`: `$this->assigned_trailer_plate`
  - `equipment_list`: `RoutePlanner::normalizeEquipment($this->equipment_list)`
  - `weather_alert_status`: `$this->weather_alert_status->value`
  - `weather_forecast_summary`: `$this->weather_forecast_summary`
  - `route_optimization_metadata`: `$this->route_optimization_metadata`
  - `status`: `$this->status->value`
  - `stops`: `StopResource::collection($this->whenLoaded('stops'))->resolve()`
  - **Nested Resource `Modules\GreenCare\Http\Resources\StopResource`**:
    - `id`: `$this->id`
    - `route_schedule_id`: `$this->route_schedule_id`
    - `site_id`: `$this->site_id`
    - `site_name`: `$site->name ?? null`
    - `site_address`: `$site->address ?? null`
    - `latitude`: `$site?->latitude === null ? null : (float) $site->latitude`
    - `longitude`: `$site?->longitude === null ? null : (float) $site->longitude`
    - `contract_id`: `$this->contract_id`
    - `contract_number`: `$this->contract->contract_number ?? null`
    - `stop_order`: `$this->stop_order`
    - `planned_activities`: `$this->planned_activities ?? []`
    - `estimated_duration_minutes`: `$this->estimated_duration_minutes`
    - `actual_checkin_at`: `$this->actual_checkin_at?->toIso8601String()`
    - `actual_checkout_at`: `$this->actual_checkout_at?->toIso8601String()`
    - `checkin_gps`: `$this->checkin_gps`
    - `checkout_gps`: `$this->checkout_gps`
    - `crew_hours_logged`: `$this->crew_hours_logged ?? ['members' => [], 'total' => 0]`
    - `machinery_hours_logged`: `$this->machinery_hours_logged ?? []`
    - `materials_and_plants_used`: `$this->materials_and_plants_used ?? []`
    - `before_photos`: `$this->photoUrls('before', $this->before_photos)`
    - `after_photos`: `$this->photoUrls('after', $this->after_photos)`
    - `counts_toward_contract_passage`: `$this->counts_toward_contract_passage`
    - `is_extra_passage`: `$this->is_extra_passage`
    - `billing_status`: `$this->billing_status->value`
    - `invoice_id`: `$this->invoice_id`
    - `passage_number`: `$this->passage_number`
    - `passage_included`: `$this->contract?->included_passages_count`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/green-care/routes`

- **Route Name**: `green-care.routes.store`
- **Action**: `Modules\GreenCare\Http\Controllers\RouteController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GreenCare\Http\Requests\SaveRouteRequest`
  - **Regole**:
    - `schedule_date`: `[$creating ? 'required' : 'sometimes', 'date']`
    - `crew_team_id`: `[$creating ? 'required' : 'sometimes', 'uuid', $this->inTenant('crew_teams')]`
    - `assigned_vehicle_plate`: `['nullable', 'string', 'max:20']`
    - `assigned_trailer_plate`: `['nullable', 'string', 'max:20']`
    - `equipment_list`: `['nullable', 'array']`
    - `status`: `['sometimes', Rule::in(RouteStatus::values())]`
    - `stops`: `[$creating ? 'sometimes' : 'prohibited', 'array', 'max:100']`
    - `stops.*.site_id`: `['required', 'uuid', $this->inTenant('green_space_sites')]`
    - `stops.*.contract_id`: `['nullable', 'uuid', $this->inTenant('seasonal_maintenance_contracts')]`
    - `stops.*.planned_activities`: `['nullable', 'array']`
    - `stops.*.planned_activities.*`: `['string', Rule::in(array_map(static fn(ServiceType $type): string => $type->value, ServiceType::cases()))]`
    - `stops.*.estimated_duration_minutes`: `['nullable', 'integer', 'min:5', 'max:720']`
    - `stop_order`: `['sometimes', 'array', 'max:100']`
    - `stop_order.*`: `['uuid', $this->inTenant('crew_route_stops')]`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\GreenCare\Http\Resources\RouteResource`
  - `id`: `$this->id`
  - `schedule_date`: `$this->schedule_date->format('Y-m-d')`
  - `crew_team_id`: `$this->crew_team_id`
  - `crew_name`: `$this->crew->name ?? null`
  - `assigned_vehicle_plate`: `$this->assigned_vehicle_plate`
  - `assigned_trailer_plate`: `$this->assigned_trailer_plate`
  - `equipment_list`: `RoutePlanner::normalizeEquipment($this->equipment_list)`
  - `weather_alert_status`: `$this->weather_alert_status->value`
  - `weather_forecast_summary`: `$this->weather_forecast_summary`
  - `route_optimization_metadata`: `$this->route_optimization_metadata`
  - `status`: `$this->status->value`
  - `stops`: `StopResource::collection($this->whenLoaded('stops'))->resolve()`
  - **Nested Resource `Modules\GreenCare\Http\Resources\StopResource`**:
    - `id`: `$this->id`
    - `route_schedule_id`: `$this->route_schedule_id`
    - `site_id`: `$this->site_id`
    - `site_name`: `$site->name ?? null`
    - `site_address`: `$site->address ?? null`
    - `latitude`: `$site?->latitude === null ? null : (float) $site->latitude`
    - `longitude`: `$site?->longitude === null ? null : (float) $site->longitude`
    - `contract_id`: `$this->contract_id`
    - `contract_number`: `$this->contract->contract_number ?? null`
    - `stop_order`: `$this->stop_order`
    - `planned_activities`: `$this->planned_activities ?? []`
    - `estimated_duration_minutes`: `$this->estimated_duration_minutes`
    - `actual_checkin_at`: `$this->actual_checkin_at?->toIso8601String()`
    - `actual_checkout_at`: `$this->actual_checkout_at?->toIso8601String()`
    - `checkin_gps`: `$this->checkin_gps`
    - `checkout_gps`: `$this->checkout_gps`
    - `crew_hours_logged`: `$this->crew_hours_logged ?? ['members' => [], 'total' => 0]`
    - `machinery_hours_logged`: `$this->machinery_hours_logged ?? []`
    - `materials_and_plants_used`: `$this->materials_and_plants_used ?? []`
    - `before_photos`: `$this->photoUrls('before', $this->before_photos)`
    - `after_photos`: `$this->photoUrls('after', $this->after_photos)`
    - `counts_toward_contract_passage`: `$this->counts_toward_contract_passage`
    - `is_extra_passage`: `$this->is_extra_passage`
    - `billing_status`: `$this->billing_status->value`
    - `invoice_id`: `$this->invoice_id`
    - `passage_number`: `$this->passage_number`
    - `passage_included`: `$this->contract?->included_passages_count`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/green-care/routes/auto-reschedule-weather`

- **Route Name**: `green-care.routes.auto-reschedule-weather`
- **Action**: `Modules\GreenCare\Http\Controllers\RouteController@autoRescheduleWeather`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GreenCare\Http\Requests\RescheduleWeatherRequest`
  - **Regole**:
    - `from`: `['required', 'date_format:Y-m-d']`
    - `to`: `['required', 'date_format:Y-m-d', 'after_or_equal:from']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\GreenCare\Http\Resources\RouteResource`
  - `id`: `$this->id`
  - `schedule_date`: `$this->schedule_date->format('Y-m-d')`
  - `crew_team_id`: `$this->crew_team_id`
  - `crew_name`: `$this->crew->name ?? null`
  - `assigned_vehicle_plate`: `$this->assigned_vehicle_plate`
  - `assigned_trailer_plate`: `$this->assigned_trailer_plate`
  - `equipment_list`: `RoutePlanner::normalizeEquipment($this->equipment_list)`
  - `weather_alert_status`: `$this->weather_alert_status->value`
  - `weather_forecast_summary`: `$this->weather_forecast_summary`
  - `route_optimization_metadata`: `$this->route_optimization_metadata`
  - `status`: `$this->status->value`
  - `stops`: `StopResource::collection($this->whenLoaded('stops'))->resolve()`
  - **Nested Resource `Modules\GreenCare\Http\Resources\StopResource`**:
    - `id`: `$this->id`
    - `route_schedule_id`: `$this->route_schedule_id`
    - `site_id`: `$this->site_id`
    - `site_name`: `$site->name ?? null`
    - `site_address`: `$site->address ?? null`
    - `latitude`: `$site?->latitude === null ? null : (float) $site->latitude`
    - `longitude`: `$site?->longitude === null ? null : (float) $site->longitude`
    - `contract_id`: `$this->contract_id`
    - `contract_number`: `$this->contract->contract_number ?? null`
    - `stop_order`: `$this->stop_order`
    - `planned_activities`: `$this->planned_activities ?? []`
    - `estimated_duration_minutes`: `$this->estimated_duration_minutes`
    - `actual_checkin_at`: `$this->actual_checkin_at?->toIso8601String()`
    - `actual_checkout_at`: `$this->actual_checkout_at?->toIso8601String()`
    - `checkin_gps`: `$this->checkin_gps`
    - `checkout_gps`: `$this->checkout_gps`
    - `crew_hours_logged`: `$this->crew_hours_logged ?? ['members' => [], 'total' => 0]`
    - `machinery_hours_logged`: `$this->machinery_hours_logged ?? []`
    - `materials_and_plants_used`: `$this->materials_and_plants_used ?? []`
    - `before_photos`: `$this->photoUrls('before', $this->before_photos)`
    - `after_photos`: `$this->photoUrls('after', $this->after_photos)`
    - `counts_toward_contract_passage`: `$this->counts_toward_contract_passage`
    - `is_extra_passage`: `$this->is_extra_passage`
    - `billing_status`: `$this->billing_status->value`
    - `invoice_id`: `$this->invoice_id`
    - `passage_number`: `$this->passage_number`
    - `passage_included`: `$this->contract?->included_passages_count`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/green-care/routes/optimize`

- **Route Name**: `green-care.routes.optimize`
- **Action**: `Modules\GreenCare\Http\Controllers\RouteController@optimize`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GreenCare\Http\Requests\OptimizeRoutesRequest`
  - **Regole**:
    - `week_start`: `['required', 'date_format:Y-m-d']`
    - `crew_team_ids`: `['nullable', 'array', 'max:50']`
    - `crew_team_ids.*`: `['uuid', $this->inTenant('crew_teams')]`
    - `refresh_weather`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\GreenCare\Http\Resources\RouteResource`
  - `id`: `$this->id`
  - `schedule_date`: `$this->schedule_date->format('Y-m-d')`
  - `crew_team_id`: `$this->crew_team_id`
  - `crew_name`: `$this->crew->name ?? null`
  - `assigned_vehicle_plate`: `$this->assigned_vehicle_plate`
  - `assigned_trailer_plate`: `$this->assigned_trailer_plate`
  - `equipment_list`: `RoutePlanner::normalizeEquipment($this->equipment_list)`
  - `weather_alert_status`: `$this->weather_alert_status->value`
  - `weather_forecast_summary`: `$this->weather_forecast_summary`
  - `route_optimization_metadata`: `$this->route_optimization_metadata`
  - `status`: `$this->status->value`
  - `stops`: `StopResource::collection($this->whenLoaded('stops'))->resolve()`
  - **Nested Resource `Modules\GreenCare\Http\Resources\StopResource`**:
    - `id`: `$this->id`
    - `route_schedule_id`: `$this->route_schedule_id`
    - `site_id`: `$this->site_id`
    - `site_name`: `$site->name ?? null`
    - `site_address`: `$site->address ?? null`
    - `latitude`: `$site?->latitude === null ? null : (float) $site->latitude`
    - `longitude`: `$site?->longitude === null ? null : (float) $site->longitude`
    - `contract_id`: `$this->contract_id`
    - `contract_number`: `$this->contract->contract_number ?? null`
    - `stop_order`: `$this->stop_order`
    - `planned_activities`: `$this->planned_activities ?? []`
    - `estimated_duration_minutes`: `$this->estimated_duration_minutes`
    - `actual_checkin_at`: `$this->actual_checkin_at?->toIso8601String()`
    - `actual_checkout_at`: `$this->actual_checkout_at?->toIso8601String()`
    - `checkin_gps`: `$this->checkin_gps`
    - `checkout_gps`: `$this->checkout_gps`
    - `crew_hours_logged`: `$this->crew_hours_logged ?? ['members' => [], 'total' => 0]`
    - `machinery_hours_logged`: `$this->machinery_hours_logged ?? []`
    - `materials_and_plants_used`: `$this->materials_and_plants_used ?? []`
    - `before_photos`: `$this->photoUrls('before', $this->before_photos)`
    - `after_photos`: `$this->photoUrls('after', $this->after_photos)`
    - `counts_toward_contract_passage`: `$this->counts_toward_contract_passage`
    - `is_extra_passage`: `$this->is_extra_passage`
    - `billing_status`: `$this->billing_status->value`
    - `invoice_id`: `$this->invoice_id`
    - `passage_number`: `$this->passage_number`
    - `passage_included`: `$this->contract?->included_passages_count`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/green-care/routes/{id}`

- **Route Name**: `green-care.routes.show`
- **Action**: `Modules\GreenCare\Http\Controllers\RouteController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\GreenCare\Http\Resources\RouteResource`
  - `id`: `$this->id`
  - `schedule_date`: `$this->schedule_date->format('Y-m-d')`
  - `crew_team_id`: `$this->crew_team_id`
  - `crew_name`: `$this->crew->name ?? null`
  - `assigned_vehicle_plate`: `$this->assigned_vehicle_plate`
  - `assigned_trailer_plate`: `$this->assigned_trailer_plate`
  - `equipment_list`: `RoutePlanner::normalizeEquipment($this->equipment_list)`
  - `weather_alert_status`: `$this->weather_alert_status->value`
  - `weather_forecast_summary`: `$this->weather_forecast_summary`
  - `route_optimization_metadata`: `$this->route_optimization_metadata`
  - `status`: `$this->status->value`
  - `stops`: `StopResource::collection($this->whenLoaded('stops'))->resolve()`
  - **Nested Resource `Modules\GreenCare\Http\Resources\StopResource`**:
    - `id`: `$this->id`
    - `route_schedule_id`: `$this->route_schedule_id`
    - `site_id`: `$this->site_id`
    - `site_name`: `$site->name ?? null`
    - `site_address`: `$site->address ?? null`
    - `latitude`: `$site?->latitude === null ? null : (float) $site->latitude`
    - `longitude`: `$site?->longitude === null ? null : (float) $site->longitude`
    - `contract_id`: `$this->contract_id`
    - `contract_number`: `$this->contract->contract_number ?? null`
    - `stop_order`: `$this->stop_order`
    - `planned_activities`: `$this->planned_activities ?? []`
    - `estimated_duration_minutes`: `$this->estimated_duration_minutes`
    - `actual_checkin_at`: `$this->actual_checkin_at?->toIso8601String()`
    - `actual_checkout_at`: `$this->actual_checkout_at?->toIso8601String()`
    - `checkin_gps`: `$this->checkin_gps`
    - `checkout_gps`: `$this->checkout_gps`
    - `crew_hours_logged`: `$this->crew_hours_logged ?? ['members' => [], 'total' => 0]`
    - `machinery_hours_logged`: `$this->machinery_hours_logged ?? []`
    - `materials_and_plants_used`: `$this->materials_and_plants_used ?? []`
    - `before_photos`: `$this->photoUrls('before', $this->before_photos)`
    - `after_photos`: `$this->photoUrls('after', $this->after_photos)`
    - `counts_toward_contract_passage`: `$this->counts_toward_contract_passage`
    - `is_extra_passage`: `$this->is_extra_passage`
    - `billing_status`: `$this->billing_status->value`
    - `invoice_id`: `$this->invoice_id`
    - `passage_number`: `$this->passage_number`
    - `passage_included`: `$this->contract?->included_passages_count`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/green-care/routes/{id}`

- **Route Name**: `green-care.routes.update`
- **Action**: `Modules\GreenCare\Http\Controllers\RouteController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GreenCare\Http\Requests\SaveRouteRequest`
  - **Regole**:
    - `schedule_date`: `[$creating ? 'required' : 'sometimes', 'date']`
    - `crew_team_id`: `[$creating ? 'required' : 'sometimes', 'uuid', $this->inTenant('crew_teams')]`
    - `assigned_vehicle_plate`: `['nullable', 'string', 'max:20']`
    - `assigned_trailer_plate`: `['nullable', 'string', 'max:20']`
    - `equipment_list`: `['nullable', 'array']`
    - `status`: `['sometimes', Rule::in(RouteStatus::values())]`
    - `stops`: `[$creating ? 'sometimes' : 'prohibited', 'array', 'max:100']`
    - `stops.*.site_id`: `['required', 'uuid', $this->inTenant('green_space_sites')]`
    - `stops.*.contract_id`: `['nullable', 'uuid', $this->inTenant('seasonal_maintenance_contracts')]`
    - `stops.*.planned_activities`: `['nullable', 'array']`
    - `stops.*.planned_activities.*`: `['string', Rule::in(array_map(static fn(ServiceType $type): string => $type->value, ServiceType::cases()))]`
    - `stops.*.estimated_duration_minutes`: `['nullable', 'integer', 'min:5', 'max:720']`
    - `stop_order`: `['sometimes', 'array', 'max:100']`
    - `stop_order.*`: `['uuid', $this->inTenant('crew_route_stops')]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\GreenCare\Http\Resources\RouteResource`
  - `id`: `$this->id`
  - `schedule_date`: `$this->schedule_date->format('Y-m-d')`
  - `crew_team_id`: `$this->crew_team_id`
  - `crew_name`: `$this->crew->name ?? null`
  - `assigned_vehicle_plate`: `$this->assigned_vehicle_plate`
  - `assigned_trailer_plate`: `$this->assigned_trailer_plate`
  - `equipment_list`: `RoutePlanner::normalizeEquipment($this->equipment_list)`
  - `weather_alert_status`: `$this->weather_alert_status->value`
  - `weather_forecast_summary`: `$this->weather_forecast_summary`
  - `route_optimization_metadata`: `$this->route_optimization_metadata`
  - `status`: `$this->status->value`
  - `stops`: `StopResource::collection($this->whenLoaded('stops'))->resolve()`
  - **Nested Resource `Modules\GreenCare\Http\Resources\StopResource`**:
    - `id`: `$this->id`
    - `route_schedule_id`: `$this->route_schedule_id`
    - `site_id`: `$this->site_id`
    - `site_name`: `$site->name ?? null`
    - `site_address`: `$site->address ?? null`
    - `latitude`: `$site?->latitude === null ? null : (float) $site->latitude`
    - `longitude`: `$site?->longitude === null ? null : (float) $site->longitude`
    - `contract_id`: `$this->contract_id`
    - `contract_number`: `$this->contract->contract_number ?? null`
    - `stop_order`: `$this->stop_order`
    - `planned_activities`: `$this->planned_activities ?? []`
    - `estimated_duration_minutes`: `$this->estimated_duration_minutes`
    - `actual_checkin_at`: `$this->actual_checkin_at?->toIso8601String()`
    - `actual_checkout_at`: `$this->actual_checkout_at?->toIso8601String()`
    - `checkin_gps`: `$this->checkin_gps`
    - `checkout_gps`: `$this->checkout_gps`
    - `crew_hours_logged`: `$this->crew_hours_logged ?? ['members' => [], 'total' => 0]`
    - `machinery_hours_logged`: `$this->machinery_hours_logged ?? []`
    - `materials_and_plants_used`: `$this->materials_and_plants_used ?? []`
    - `before_photos`: `$this->photoUrls('before', $this->before_photos)`
    - `after_photos`: `$this->photoUrls('after', $this->after_photos)`
    - `counts_toward_contract_passage`: `$this->counts_toward_contract_passage`
    - `is_extra_passage`: `$this->is_extra_passage`
    - `billing_status`: `$this->billing_status->value`
    - `invoice_id`: `$this->invoice_id`
    - `passage_number`: `$this->passage_number`
    - `passage_included`: `$this->contract?->included_passages_count`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/green-care/routes/{id}`

- **Route Name**: `green-care.routes.destroy`
- **Action**: `Modules\GreenCare\Http\Controllers\RouteController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('route_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/green-care/routes/{id}/refresh-weather`

- **Route Name**: `green-care.routes.refresh-weather`
- **Action**: `Modules\GreenCare\Http\Controllers\RouteController@refreshWeather`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GreenCare\Http\Requests\NoInputRequest`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\GreenCare\Http\Resources\RouteResource`
  - `id`: `$this->id`
  - `schedule_date`: `$this->schedule_date->format('Y-m-d')`
  - `crew_team_id`: `$this->crew_team_id`
  - `crew_name`: `$this->crew->name ?? null`
  - `assigned_vehicle_plate`: `$this->assigned_vehicle_plate`
  - `assigned_trailer_plate`: `$this->assigned_trailer_plate`
  - `equipment_list`: `RoutePlanner::normalizeEquipment($this->equipment_list)`
  - `weather_alert_status`: `$this->weather_alert_status->value`
  - `weather_forecast_summary`: `$this->weather_forecast_summary`
  - `route_optimization_metadata`: `$this->route_optimization_metadata`
  - `status`: `$this->status->value`
  - `stops`: `StopResource::collection($this->whenLoaded('stops'))->resolve()`
  - **Nested Resource `Modules\GreenCare\Http\Resources\StopResource`**:
    - `id`: `$this->id`
    - `route_schedule_id`: `$this->route_schedule_id`
    - `site_id`: `$this->site_id`
    - `site_name`: `$site->name ?? null`
    - `site_address`: `$site->address ?? null`
    - `latitude`: `$site?->latitude === null ? null : (float) $site->latitude`
    - `longitude`: `$site?->longitude === null ? null : (float) $site->longitude`
    - `contract_id`: `$this->contract_id`
    - `contract_number`: `$this->contract->contract_number ?? null`
    - `stop_order`: `$this->stop_order`
    - `planned_activities`: `$this->planned_activities ?? []`
    - `estimated_duration_minutes`: `$this->estimated_duration_minutes`
    - `actual_checkin_at`: `$this->actual_checkin_at?->toIso8601String()`
    - `actual_checkout_at`: `$this->actual_checkout_at?->toIso8601String()`
    - `checkin_gps`: `$this->checkin_gps`
    - `checkout_gps`: `$this->checkout_gps`
    - `crew_hours_logged`: `$this->crew_hours_logged ?? ['members' => [], 'total' => 0]`
    - `machinery_hours_logged`: `$this->machinery_hours_logged ?? []`
    - `materials_and_plants_used`: `$this->materials_and_plants_used ?? []`
    - `before_photos`: `$this->photoUrls('before', $this->before_photos)`
    - `after_photos`: `$this->photoUrls('after', $this->after_photos)`
    - `counts_toward_contract_passage`: `$this->counts_toward_contract_passage`
    - `is_extra_passage`: `$this->is_extra_passage`
    - `billing_status`: `$this->billing_status->value`
    - `invoice_id`: `$this->invoice_id`
    - `passage_number`: `$this->passage_number`
    - `passage_included`: `$this->contract?->included_passages_count`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($forecast !== null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/green-care/sites`

- **Route Name**: `green-care.sites.index`
- **Action**: `Modules\GreenCare\Http\Controllers\SiteController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['customer', 'condominiumAdministrator']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/green-care/sites`

- **Route Name**: `green-care.sites.store`
- **Action**: `Modules\GreenCare\Http\Controllers\SiteController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GreenCare\Http\Requests\SaveSiteRequest`
  - **Regole**:
    - `code`: `['required', 'string', 'max:40', $this->uniqueInTenant('green_space_sites', 'code', is_string($id) ? $id : null)]`
    - `name`: `['required', 'string', 'max:190']`
    - `customer_id`: `['required', 'uuid', $this->inTenant('contacts')]`
    - `condominium_administrator_id`: `['nullable', 'uuid', $this->inTenant('contacts')]`
    - `jurisdiction`: `['sometimes', 'string', 'in:IT,CH']`
    - `address`: `['nullable', 'string', 'max:255']`
    - `latitude`: `['nullable', 'numeric', 'between:-90,90', 'required_with:longitude']`
    - `longitude`: `['nullable', 'numeric', 'between:-180,180', 'required_with:latitude']`
    - `geo_polygon_coordinates`: `['nullable', 'array', $this->polygonRule()]`
    - `lawn_area_sqm`: `['nullable', 'numeric', 'min:0', 'max:99999999']`
    - `hedge_length_meters`: `['nullable', 'numeric', 'min:0', 'max:99999999']`
    - `tree_count`: `['nullable', 'integer', 'min:0', 'max:1000000']`
    - `irrigation_system_specs`: `['nullable', 'array']`
    - `irrigation_system_specs.zones`: `['nullable', 'integer', 'min:0', 'max:500']`
    - `irrigation_system_specs.controller_type`: `['nullable', 'string', 'max:120']`
    - `irrigation_system_specs.winterized`: `['nullable', 'boolean']`
    - `irrigation_system_specs.notes`: `['nullable', 'string', 'max:2000']`
    - `access_gate_code`: `['nullable', 'string', 'max:120']`
    - `access_notes`: `['nullable', 'string', 'max:2000']`
    - `botanical_inventory`: `['nullable', 'array', 'max:500']`
    - `botanical_inventory.*.species`: `['required_with:botanical_inventory', 'string', 'max:190']`
    - `botanical_inventory.*.planting_date`: `['nullable', 'date']`
    - `botanical_inventory.*.pruning_schedule`: `['nullable', 'string', 'max:190']`
    - `botanical_inventory.*.phytosanitary_notes`: `['nullable', 'string', 'max:1000']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\GreenCare\Http\Resources\SiteResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `ContactName::of($this->customer)`
  - `condominium_administrator_id`: `$this->condominium_administrator_id`
  - `condominium_administrator_name`: `ContactName::of($this->condominiumAdministrator)`
  - `jurisdiction`: `$this->jurisdiction`
  - `address`: `$this->address`
  - `latitude`: `$this->latitude === null ? null : (float) $this->latitude`
  - `longitude`: `$this->longitude === null ? null : (float) $this->longitude`
  - `geo_polygon_coordinates`: `$this->geo_polygon_coordinates`
  - `lawn_area_sqm`: `(float) $this->lawn_area_sqm`
  - `hedge_length_meters`: `(float) $this->hedge_length_meters`
  - `tree_count`: `$this->tree_count`
  - `irrigation_system_specs`: `$this->irrigation_system_specs ?? ['zones' => null, 'controller_type' => null, 'winterized' => false, 'notes' => null]`
  - `access_gate_code`: `$this->access_gate_code`
  - `access_notes`: `$this->access_notes`
  - `botanical_inventory`: `$this->botanical_inventory ?? []`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['customer', 'condominiumAdministrator']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/green-care/sites/{id}`

- **Route Name**: `green-care.sites.show`
- **Action**: `Modules\GreenCare\Http\Controllers\SiteController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\GreenCare\Http\Resources\SiteResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `ContactName::of($this->customer)`
  - `condominium_administrator_id`: `$this->condominium_administrator_id`
  - `condominium_administrator_name`: `ContactName::of($this->condominiumAdministrator)`
  - `jurisdiction`: `$this->jurisdiction`
  - `address`: `$this->address`
  - `latitude`: `$this->latitude === null ? null : (float) $this->latitude`
  - `longitude`: `$this->longitude === null ? null : (float) $this->longitude`
  - `geo_polygon_coordinates`: `$this->geo_polygon_coordinates`
  - `lawn_area_sqm`: `(float) $this->lawn_area_sqm`
  - `hedge_length_meters`: `(float) $this->hedge_length_meters`
  - `tree_count`: `$this->tree_count`
  - `irrigation_system_specs`: `$this->irrigation_system_specs ?? ['zones' => null, 'controller_type' => null, 'winterized' => false, 'notes' => null]`
  - `access_gate_code`: `$this->access_gate_code`
  - `access_notes`: `$this->access_notes`
  - `botanical_inventory`: `$this->botanical_inventory ?? []`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['customer', 'condominiumAdministrator']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/green-care/sites/{id}`

- **Route Name**: `green-care.sites.update`
- **Action**: `Modules\GreenCare\Http\Controllers\SiteController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GreenCare\Http\Requests\SaveSiteRequest`
  - **Regole**:
    - `code`: `['required', 'string', 'max:40', $this->uniqueInTenant('green_space_sites', 'code', is_string($id) ? $id : null)]`
    - `name`: `['required', 'string', 'max:190']`
    - `customer_id`: `['required', 'uuid', $this->inTenant('contacts')]`
    - `condominium_administrator_id`: `['nullable', 'uuid', $this->inTenant('contacts')]`
    - `jurisdiction`: `['sometimes', 'string', 'in:IT,CH']`
    - `address`: `['nullable', 'string', 'max:255']`
    - `latitude`: `['nullable', 'numeric', 'between:-90,90', 'required_with:longitude']`
    - `longitude`: `['nullable', 'numeric', 'between:-180,180', 'required_with:latitude']`
    - `geo_polygon_coordinates`: `['nullable', 'array', $this->polygonRule()]`
    - `lawn_area_sqm`: `['nullable', 'numeric', 'min:0', 'max:99999999']`
    - `hedge_length_meters`: `['nullable', 'numeric', 'min:0', 'max:99999999']`
    - `tree_count`: `['nullable', 'integer', 'min:0', 'max:1000000']`
    - `irrigation_system_specs`: `['nullable', 'array']`
    - `irrigation_system_specs.zones`: `['nullable', 'integer', 'min:0', 'max:500']`
    - `irrigation_system_specs.controller_type`: `['nullable', 'string', 'max:120']`
    - `irrigation_system_specs.winterized`: `['nullable', 'boolean']`
    - `irrigation_system_specs.notes`: `['nullable', 'string', 'max:2000']`
    - `access_gate_code`: `['nullable', 'string', 'max:120']`
    - `access_notes`: `['nullable', 'string', 'max:2000']`
    - `botanical_inventory`: `['nullable', 'array', 'max:500']`
    - `botanical_inventory.*.species`: `['required_with:botanical_inventory', 'string', 'max:190']`
    - `botanical_inventory.*.planting_date`: `['nullable', 'date']`
    - `botanical_inventory.*.pruning_schedule`: `['nullable', 'string', 'max:190']`
    - `botanical_inventory.*.phytosanitary_notes`: `['nullable', 'string', 'max:1000']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\GreenCare\Http\Resources\SiteResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `ContactName::of($this->customer)`
  - `condominium_administrator_id`: `$this->condominium_administrator_id`
  - `condominium_administrator_name`: `ContactName::of($this->condominiumAdministrator)`
  - `jurisdiction`: `$this->jurisdiction`
  - `address`: `$this->address`
  - `latitude`: `$this->latitude === null ? null : (float) $this->latitude`
  - `longitude`: `$this->longitude === null ? null : (float) $this->longitude`
  - `geo_polygon_coordinates`: `$this->geo_polygon_coordinates`
  - `lawn_area_sqm`: `(float) $this->lawn_area_sqm`
  - `hedge_length_meters`: `(float) $this->hedge_length_meters`
  - `tree_count`: `$this->tree_count`
  - `irrigation_system_specs`: `$this->irrigation_system_specs ?? ['zones' => null, 'controller_type' => null, 'winterized' => false, 'notes' => null]`
  - `access_gate_code`: `$this->access_gate_code`
  - `access_notes`: `$this->access_notes`
  - `botanical_inventory`: `$this->botanical_inventory ?? []`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['customer', 'condominiumAdministrator']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/green-care/sites/{id}`

- **Route Name**: `green-care.sites.destroy`
- **Action**: `Modules\GreenCare\Http\Controllers\SiteController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('site_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/green-care/slips`

- **Route Name**: `green-care.slips.index`
- **Action**: `Modules\GreenCare\Http\Controllers\WasteSlipController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care`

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

### `POST /api/v1/green-care/slips`

- **Route Name**: `green-care.slips.store`
- **Action**: `Modules\GreenCare\Http\Controllers\WasteSlipController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GreenCare\Http\Requests\SaveWasteSlipRequest`
  - **Regole**:
    - `slip_number`: `['sometimes', 'nullable', 'string', 'max:60', $this->uniqueInTenant('green_waste_slips', 'slip_number', is_string($id) ? $id : null)]`
    - `site_id`: `['nullable', 'uuid', $this->inTenant('green_space_sites')]`
    - `route_schedule_id`: `['nullable', 'uuid', $this->inTenant('crew_route_schedules')]`
    - `disposal_date`: `['required', 'date']`
    - `waste_code`: `['required', 'string', 'max:30', $this->wasteCodeRule()]`
    - `waste_description`: `['nullable', 'string', 'max:255']`
    - `green_waste_weight_kg`: `['required', 'numeric', 'gt:0', 'max:99999999']`
    - `compost_facility_id`: `['nullable', 'uuid', $this->inTenant('contacts')]`
    - `transporter_vehicle_plate`: `['nullable', 'string', 'max:20']`
    - `document_reference`: `['nullable', 'string', 'max:80']`
    - `disposal_cost`: `['nullable', 'numeric', 'min:0', 'max:99999999']`
    - `is_billable_to_customer`: `['sometimes', 'boolean']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\GreenCare\Http\Resources\WasteSlipResource`
  - `id`: `$this->id`
  - `slip_number`: `$this->slip_number`
  - `site_id`: `$this->site_id`
  - `site_name`: `$this->site->name ?? null`
  - `route_schedule_id`: `$this->route_schedule_id`
  - `disposal_date`: `$this->disposal_date->format('Y-m-d')`
  - `waste_code`: `$this->waste_code`
  - `waste_description`: `$this->waste_description`
  - `green_waste_weight_kg`: `(float) $this->green_waste_weight_kg`
  - `compost_facility_id`: `$this->compost_facility_id`
  - `compost_facility_name`: `ContactName::of($this->compostFacility)`
  - `transporter_vehicle_plate`: `$this->transporter_vehicle_plate`
  - `document_reference`: `$this->document_reference`
  - `disposal_cost`: `(float) $this->disposal_cost`
  - `is_billable_to_customer`: `$this->is_billable_to_customer`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/green-care/slips/summary`

- **Route Name**: `green-care.slips.summary`
- **Action**: `Modules\GreenCare\Http\Controllers\WasteSlipController@summary`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['total_kg' => round((float) $slips->sum('green_waste_weight_kg'), 2), 'billable_cost' => round((float) $slips->where('is_billable_to_customer', true)->sum('disposal_cost'), 2), 'by_waste_code' => $slips->groupBy('waste_code')->map(static fn($group, $code): array => ['waste_code' => (string) $code, 'kg' => round((float) $group->sum('green_waste_weight_kg'), 2), 'slips' => $group->count()])->values()->all(), 'by_facility' => $slips->groupBy(static fn(GreenWasteSlip $slip): string => (string) $slip->compost_facility_id)->map(static fn($group): array => ['compost_facility_id' => $group->first()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'compostFacility'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/green-care/slips/{id}`

- **Route Name**: `green-care.slips.show`
- **Action**: `Modules\GreenCare\Http\Controllers\WasteSlipController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\GreenCare\Http\Resources\WasteSlipResource`
  - `id`: `$this->id`
  - `slip_number`: `$this->slip_number`
  - `site_id`: `$this->site_id`
  - `site_name`: `$this->site->name ?? null`
  - `route_schedule_id`: `$this->route_schedule_id`
  - `disposal_date`: `$this->disposal_date->format('Y-m-d')`
  - `waste_code`: `$this->waste_code`
  - `waste_description`: `$this->waste_description`
  - `green_waste_weight_kg`: `(float) $this->green_waste_weight_kg`
  - `compost_facility_id`: `$this->compost_facility_id`
  - `compost_facility_name`: `ContactName::of($this->compostFacility)`
  - `transporter_vehicle_plate`: `$this->transporter_vehicle_plate`
  - `document_reference`: `$this->document_reference`
  - `disposal_cost`: `(float) $this->disposal_cost`
  - `is_billable_to_customer`: `$this->is_billable_to_customer`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/green-care/slips/{id}`

- **Route Name**: `green-care.slips.update`
- **Action**: `Modules\GreenCare\Http\Controllers\WasteSlipController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GreenCare\Http\Requests\SaveWasteSlipRequest`
  - **Regole**:
    - `slip_number`: `['sometimes', 'nullable', 'string', 'max:60', $this->uniqueInTenant('green_waste_slips', 'slip_number', is_string($id) ? $id : null)]`
    - `site_id`: `['nullable', 'uuid', $this->inTenant('green_space_sites')]`
    - `route_schedule_id`: `['nullable', 'uuid', $this->inTenant('crew_route_schedules')]`
    - `disposal_date`: `['required', 'date']`
    - `waste_code`: `['required', 'string', 'max:30', $this->wasteCodeRule()]`
    - `waste_description`: `['nullable', 'string', 'max:255']`
    - `green_waste_weight_kg`: `['required', 'numeric', 'gt:0', 'max:99999999']`
    - `compost_facility_id`: `['nullable', 'uuid', $this->inTenant('contacts')]`
    - `transporter_vehicle_plate`: `['nullable', 'string', 'max:20']`
    - `document_reference`: `['nullable', 'string', 'max:80']`
    - `disposal_cost`: `['nullable', 'numeric', 'min:0', 'max:99999999']`
    - `is_billable_to_customer`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\GreenCare\Http\Resources\WasteSlipResource`
  - `id`: `$this->id`
  - `slip_number`: `$this->slip_number`
  - `site_id`: `$this->site_id`
  - `site_name`: `$this->site->name ?? null`
  - `route_schedule_id`: `$this->route_schedule_id`
  - `disposal_date`: `$this->disposal_date->format('Y-m-d')`
  - `waste_code`: `$this->waste_code`
  - `waste_description`: `$this->waste_description`
  - `green_waste_weight_kg`: `(float) $this->green_waste_weight_kg`
  - `compost_facility_id`: `$this->compost_facility_id`
  - `compost_facility_name`: `ContactName::of($this->compostFacility)`
  - `transporter_vehicle_plate`: `$this->transporter_vehicle_plate`
  - `document_reference`: `$this->document_reference`
  - `disposal_cost`: `(float) $this->disposal_cost`
  - `is_billable_to_customer`: `$this->is_billable_to_customer`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (empty($data['slip_number']))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/green-care/slips/{id}`

- **Route Name**: `green-care.slips.destroy`
- **Action**: `Modules\GreenCare\Http\Controllers\WasteSlipController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('slip_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/green-care/treatments`

- **Route Name**: `green-care.treatments.index`
- **Action**: `Modules\GreenCare\Http\Controllers\TreatmentController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care`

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

### `POST /api/v1/green-care/treatments`

- **Route Name**: `green-care.treatments.store`
- **Action**: `Modules\GreenCare\Http\Controllers\TreatmentController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GreenCare\Http\Requests\StoreTreatmentRequest`
  - **Regole**:
    - `site_id`: `['required', 'uuid', $this->inTenant('green_space_sites')]`
    - `route_stop_id`: `['nullable', 'uuid', $this->inTenant('crew_route_stops')]`
    - `treatment_date`: `['required', 'date', 'before_or_equal:today']`
    - `target_pest_or_weed`: `['required', 'string', 'max:190']`
    - `treated_crop_or_surface`: `['required', 'string', 'max:190']`
    - `treated_area_sqm`: `['required', 'numeric', 'gt:0', 'max:99999999']`
    - `commercial_product_name`: `['required', 'string', 'max:190']`
    - `registration_number`: `['required', 'string', 'max:60']`
    - `active_ingredient`: `['required', 'string', 'max:190']`
    - `dosage_used`: `['required', 'numeric', 'gt:0', 'max:99999999']`
    - `dosage_unit`: `['required', Rule::in(DosageUnit::values())]`
    - `water_volume_liters`: `[$needsWater ? 'required' : 'nullable', 'numeric', 'gt:0', 'max:99999999']`
    - `warehouse_product_id`: `['nullable', 'uuid', $this->inTenant('products')]`
    - `warehouse_id`: `['nullable', 'uuid', $this->inTenant('warehouses')]`
    - `operator_id`: `['required', 'uuid', $this->inTenant('crew_team_members')]`
    - `re_entry_interval_hours`: `['nullable', 'integer', 'min:0', 'max:8760']`
    - `weather_conditions_at_application`: `['nullable', 'array']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\GreenCare\Http\Resources\TreatmentResource`
  - `id`: `$this->id`
  - `site_id`: `$this->site_id`
  - `site_name`: `$this->site->name ?? null`
  - `route_stop_id`: `$this->route_stop_id`
  - `treatment_date`: `$this->treatment_date->format('Y-m-d')`
  - `target_pest_or_weed`: `$this->target_pest_or_weed`
  - `treated_crop_or_surface`: `$this->treated_crop_or_surface`
  - `treated_area_sqm`: `(float) $this->treated_area_sqm`
  - `commercial_product_name`: `$this->commercial_product_name`
  - `registration_number`: `$this->registration_number`
  - `active_ingredient`: `$this->active_ingredient`
  - `dosage_used`: `(float) $this->dosage_used`
  - `dosage_unit`: `$this->dosage_unit->value`
  - `water_volume_liters`: `$this->water_volume_liters === null ? null : (float) $this->water_volume_liters`
  - `warehouse_product_id`: `$this->warehouse_product_id`
  - `warehouse_id`: `$this->warehouse_id`
  - `quantity_deducted`: `(float) $this->quantity_deducted`
  - `operator_id`: `$this->operator_id`
  - `operator_name`: `$this->operator->name ?? null`
  - `operator_license_id`: `$this->operator_license_id`
  - `operator_license_type`: `$this->license->license_type->value ?? null`
  - `re_entry_interval_hours`: `$this->re_entry_interval_hours`
  - `re_entry_until`: `$this->treatment_date->copy()->startOfDay()->addHours($this->re_entry_interval_hours)->toIso8601String()`
  - `weather_conditions_at_application`: `$this->weather_conditions_at_application`
  - `notes`: `$this->notes`
  - `jurisdiction`: `$this->jurisdiction`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/green-care/treatments/export-pdf`

- **Route Name**: `green-care.treatments.export-pdf`
- **Action**: `Modules\GreenCare\Http\Controllers\TreatmentController@exportPdf`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GreenCare\Http\Requests\TreatmentExportRequest`
  - **Regole**:
    - `from`: `['nullable', 'date_format:Y-m-d']`
    - `to`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:from']`
    - `site_id`: `['nullable', 'uuid', $this->inTenant('green_space_sites')]`
    - `operator_id`: `['nullable', 'uuid', $this->inTenant('crew_team_members')]`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/green-care/treatments/validate-license`

- **Route Name**: `green-care.treatments.validate-license`
- **Action**: `Modules\GreenCare\Http\Controllers\TreatmentController@validateLicense`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GreenCare\Http\Requests\ValidateLicenseRequest`
  - **Regole**:
    - `operator_id`: `['required', 'uuid', $this->inTenant('crew_team_members')]`
    - `treatment_date`: `['required', 'date']`
    - `site_id`: `['nullable', 'uuid', $this->inTenant('green_space_sites')]`
    - `jurisdiction`: `['nullable', 'in:IT,CH']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\GreenCare\Http\Resources\LicenseResource`
  - `id`: `$this->id`
  - `crew_team_member_id`: `$this->crew_team_member_id`
  - `operator_name`: `$this->operator->name ?? null`
  - `license_type`: `$this->license_type->value`
  - `jurisdiction`: `$this->jurisdiction`
  - `license_number`: `$this->license_number`
  - `issuing_authority`: `$this->issuing_authority`
  - `issue_date`: `$this->issue_date->format('Y-m-d')`
  - `expiry_date`: `$this->expiry_date->format('Y-m-d')`
  - `is_active`: `$this->is_active`
  - `is_valid`: `$this->isValidOn($today)`
  - `days_to_expiry`: `(int) $today->diffInDays($this->expiry_date, false)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($result['license'] !== null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/green-care/treatments/{id}`

- **Route Name**: `green-care.treatments.show`
- **Action**: `Modules\GreenCare\Http\Controllers\TreatmentController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:green_care`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\GreenCare\Http\Resources\TreatmentResource`
  - `id`: `$this->id`
  - `site_id`: `$this->site_id`
  - `site_name`: `$this->site->name ?? null`
  - `route_stop_id`: `$this->route_stop_id`
  - `treatment_date`: `$this->treatment_date->format('Y-m-d')`
  - `target_pest_or_weed`: `$this->target_pest_or_weed`
  - `treated_crop_or_surface`: `$this->treated_crop_or_surface`
  - `treated_area_sqm`: `(float) $this->treated_area_sqm`
  - `commercial_product_name`: `$this->commercial_product_name`
  - `registration_number`: `$this->registration_number`
  - `active_ingredient`: `$this->active_ingredient`
  - `dosage_used`: `(float) $this->dosage_used`
  - `dosage_unit`: `$this->dosage_unit->value`
  - `water_volume_liters`: `$this->water_volume_liters === null ? null : (float) $this->water_volume_liters`
  - `warehouse_product_id`: `$this->warehouse_product_id`
  - `warehouse_id`: `$this->warehouse_id`
  - `quantity_deducted`: `(float) $this->quantity_deducted`
  - `operator_id`: `$this->operator_id`
  - `operator_name`: `$this->operator->name ?? null`
  - `operator_license_id`: `$this->operator_license_id`
  - `operator_license_type`: `$this->license->license_type->value ?? null`
  - `re_entry_interval_hours`: `$this->re_entry_interval_hours`
  - `re_entry_until`: `$this->treatment_date->copy()->startOfDay()->addHours($this->re_entry_interval_hours)->toIso8601String()`
  - `weather_conditions_at_application`: `$this->weather_conditions_at_application`
  - `notes`: `$this->notes`
  - `jurisdiction`: `$this->jurisdiction`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

