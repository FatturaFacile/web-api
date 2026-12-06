# Modulo: SOLAR OM

Totale endpoint: **40**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/solar-om/campaigns` | `solar-om.campaigns.index` | `Modules\SolarOm\Http\Controllers\CampaignController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:solar_om` |
| `POST` | `/api/v1/solar-om/campaigns/{campaignId}/certify` | `solar-om.campaigns.certify` | `Modules\SolarOm\Http\Controllers\CampaignController@certify` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:solar_om` |
| `POST` | `/api/v1/solar-om/campaigns/{campaignId}/execute` | `solar-om.campaigns.execute` | `Modules\SolarOm\Http\Controllers\CampaignController@execute` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:solar_om` |
| `POST` | `/api/v1/solar-om/campaigns/{campaignId}/plan` | `solar-om.campaigns.plan` | `Modules\SolarOm\Http\Controllers\CampaignController@plan` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:solar_om` |
| `GET|HEAD` | `/api/v1/solar-om/compliance` | `solar-om.compliance.index` | `Modules\SolarOm\Http\Controllers\ComplianceController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:solar_om` |
| `POST` | `/api/v1/solar-om/compliance/{scheduleId}/complete` | `solar-om.compliance.complete` | `Modules\SolarOm\Http\Controllers\ComplianceController@complete` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:solar_om` |
| `POST` | `/api/v1/solar-om/compliance/{scheduleId}/submit` | `solar-om.compliance.submit` | `Modules\SolarOm\Http\Controllers\ComplianceController@submit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:solar_om` |
| `GET|HEAD` | `/api/v1/solar-om/defects/{defectId}` | `solar-om.defects.show` | `Modules\SolarOm\Http\Controllers\ThermographyController@defect` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:solar_om` |
| `POST` | `/api/v1/solar-om/defects/{defectId}/rma-dossier` | `solar-om.defects.rma` | `Modules\SolarOm\Http\Controllers\ThermographyController@rma` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:solar_om` |
| `POST` | `/api/v1/solar-om/defects/{defectId}/work-order` | `solar-om.defects.work-order` | `Modules\SolarOm\Http\Controllers\ThermographyController@workOrder` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:solar_om` |
| `POST` | `/api/v1/solar-om/elements/{elementId}/status` | `solar-om.elements.status` | `Modules\SolarOm\Http\Controllers\TwinController@elementStatus` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:solar_om` |
| `GET|HEAD` | `/api/v1/solar-om/lookups` | `solar-om.lookups` | `Modules\SolarOm\Http\Controllers\PortfolioController@lookups` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:solar_om` |
| `GET|HEAD` | `/api/v1/solar-om/plants` | `solar-om.plants.index` | `Modules\SolarOm\Http\Controllers\PlantController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:solar_om` |
| `POST` | `/api/v1/solar-om/plants` | `solar-om.plants.store` | `Modules\SolarOm\Http\Controllers\PlantController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:solar_om` |
| `GET|HEAD` | `/api/v1/solar-om/plants/{id}` | `solar-om.plants.show` | `Modules\SolarOm\Http\Controllers\PlantController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:solar_om` |
| `PUT` | `/api/v1/solar-om/plants/{id}` | `solar-om.plants.update` | `Modules\SolarOm\Http\Controllers\PlantController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:solar_om` |
| `DELETE` | `/api/v1/solar-om/plants/{id}` | `solar-om.plants.destroy` | `Modules\SolarOm\Http\Controllers\PlantController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:solar_om` |
| `POST` | `/api/v1/solar-om/plants/{id}/campaigns` | `solar-om.campaigns.store` | `Modules\SolarOm\Http\Controllers\CampaignController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:solar_om` |
| `GET|HEAD` | `/api/v1/solar-om/plants/{id}/compliance/adm-declaration` | `solar-om.compliance.adm` | `Modules\SolarOm\Http\Controllers\ComplianceController@admDeclaration` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:solar_om` |
| `GET|HEAD` | `/api/v1/solar-om/plants/{id}/compliance/adm-declaration/csv` | `solar-om.compliance.adm-csv` | `Modules\SolarOm\Http\Controllers\ComplianceController@admDeclarationCsv` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:solar_om` |
| `POST` | `/api/v1/solar-om/plants/{id}/compliance/generate` | `solar-om.compliance.generate` | `Modules\SolarOm\Http\Controllers\ComplianceController@generate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:solar_om` |
| `POST` | `/api/v1/solar-om/plants/{id}/compute` | `solar-om.compute` | `Modules\SolarOm\Http\Controllers\MetricsController@compute` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:solar_om` |
| `POST` | `/api/v1/solar-om/plants/{id}/elements` | `solar-om.elements.store` | `Modules\SolarOm\Http\Controllers\TwinController@storeElement` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:solar_om` |
| `GET|HEAD` | `/api/v1/solar-om/plants/{id}/inspections` | `solar-om.inspections.index` | `Modules\SolarOm\Http\Controllers\ThermographyController@inspections` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:solar_om` |
| `POST` | `/api/v1/solar-om/plants/{id}/inspections/import` | `solar-om.inspections.import` | `Modules\SolarOm\Http\Controllers\ThermographyController@import` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:solar_om` |
| `GET|HEAD` | `/api/v1/solar-om/plants/{id}/invoices` | `solar-om.invoices.index` | `Modules\SolarOm\Http\Controllers\BillingController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:solar_om` |
| `POST` | `/api/v1/solar-om/plants/{id}/invoices` | `solar-om.invoices.store` | `Modules\SolarOm\Http\Controllers\BillingController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:solar_om` |
| `GET|HEAD` | `/api/v1/solar-om/plants/{id}/live-loss` | `solar-om.live-loss` | `Modules\SolarOm\Http\Controllers\MetricsController@liveLoss` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:solar_om` |
| `POST` | `/api/v1/solar-om/plants/{id}/nodes` | `solar-om.nodes.store` | `Modules\SolarOm\Http\Controllers\TwinController@storeNode` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:solar_om` |
| `GET|HEAD` | `/api/v1/solar-om/plants/{id}/series` | `solar-om.series` | `Modules\SolarOm\Http\Controllers\MetricsController@series` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:solar_om` |
| `GET|HEAD` | `/api/v1/solar-om/plants/{id}/sla` | `solar-om.sla` | `Modules\SolarOm\Http\Controllers\MetricsController@sla` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:solar_om` |
| `GET|HEAD` | `/api/v1/solar-om/plants/{id}/soiling` | `solar-om.soiling` | `Modules\SolarOm\Http\Controllers\CampaignController@soiling` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:solar_om` |
| `POST` | `/api/v1/solar-om/plants/{id}/telemetry` | `solar-om.telemetry` | `Modules\SolarOm\Http\Controllers\MetricsController@telemetry` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:solar_om` |
| `GET|HEAD` | `/api/v1/solar-om/plants/{id}/thermography-map` | `solar-om.thermography-map` | `Modules\SolarOm\Http\Controllers\ThermographyController@map` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:solar_om` |
| `GET|HEAD` | `/api/v1/solar-om/plants/{id}/twin` | `solar-om.twin.show` | `Modules\SolarOm\Http\Controllers\TwinController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:solar_om` |
| `GET|HEAD` | `/api/v1/solar-om/portfolio` | `solar-om.portfolio` | `Modules\SolarOm\Http\Controllers\PortfolioController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:solar_om` |
| `GET|HEAD` | `/api/v1/solar-om/strings/{stringId}/modules` | `solar-om.modules.index` | `Modules\SolarOm\Http\Controllers\TwinController@modules` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:solar_om` |
| `POST` | `/api/v1/solar-om/strings/{stringId}/modules` | `solar-om.modules.store` | `Modules\SolarOm\Http\Controllers\TwinController@storeModules` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:solar_om` |
| `GET|HEAD` | `/api/v1/solar-om/work-orders` | `solar-om.work-orders.index` | `Modules\SolarOm\Http\Controllers\WorkOrderController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:solar_om` |
| `POST` | `/api/v1/solar-om/work-orders/{workOrderId}/status` | `solar-om.work-orders.status` | `Modules\SolarOm\Http\Controllers\WorkOrderController@status` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:solar_om` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/solar-om/campaigns`

- **Route Name**: `solar-om.campaigns.index`
- **Action**: `Modules\SolarOm\Http\Controllers\CampaignController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:solar_om`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\SolarOm\Http\Resources\CampaignResource`
  - `id`: `$this->id`
  - `plant_id`: `$this->plant_id`
  - `code`: `$this->code`
  - `campaign_type`: `$this->campaign_type`
  - `cleaning_method`: `$this->cleaning_method`
  - `status`: `$this->status`
  - `proposal_reason`: `$this->proposal_reason`
  - `scheduled_date`: `$this->scheduled_date?->toDateString()`
  - `executed_on`: `$this->executed_on?->toDateString()`
  - `water_conductivity_us_cm`: `$this->water_conductivity_us_cm`
  - `water_quality_ok`: `$this->water_quality_ok`
  - `cost`: `$this->cost`
  - `currency`: `$this->currency`
  - `pr_7d_pre_cleaning`: `$this->pr_7d_pre_cleaning`
  - `pr_7d_post_cleaning`: `$this->pr_7d_post_cleaning`
  - `pr_gain_percent`: `$this->pr_gain_percent`
  - `recovered_kwh`: `$this->recovered_kwh`
  - `roi_payback_days`: `$this->roi_payback_days`
  - `certification`: `$this->certification`
  - `certified_at`: `$this->certified_at?->toIso8601String()`
  - `invoice_id`: `$this->invoice_id`
  - `notes`: `$this->notes`
  - `plant`: `$this->whenLoaded('plant', fn(): array => ['id' => $this->plant->id, 'code' => $this->plant->code, 'name' => $this->plant->name])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'plant'`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->query($filter) !== null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/solar-om/campaigns/{campaignId}/certify`

- **Route Name**: `solar-om.campaigns.certify`
- **Action**: `Modules\SolarOm\Http\Controllers\CampaignController@certify`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:solar_om`

#### Parametri di Route e Query String
- **Route Params**: `campaignId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SolarOm\Http\Requests\ActionRequest`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SolarOm\Http\Resources\CampaignResource`
  - `id`: `$this->id`
  - `plant_id`: `$this->plant_id`
  - `code`: `$this->code`
  - `campaign_type`: `$this->campaign_type`
  - `cleaning_method`: `$this->cleaning_method`
  - `status`: `$this->status`
  - `proposal_reason`: `$this->proposal_reason`
  - `scheduled_date`: `$this->scheduled_date?->toDateString()`
  - `executed_on`: `$this->executed_on?->toDateString()`
  - `water_conductivity_us_cm`: `$this->water_conductivity_us_cm`
  - `water_quality_ok`: `$this->water_quality_ok`
  - `cost`: `$this->cost`
  - `currency`: `$this->currency`
  - `pr_7d_pre_cleaning`: `$this->pr_7d_pre_cleaning`
  - `pr_7d_post_cleaning`: `$this->pr_7d_post_cleaning`
  - `pr_gain_percent`: `$this->pr_gain_percent`
  - `recovered_kwh`: `$this->recovered_kwh`
  - `roi_payback_days`: `$this->roi_payback_days`
  - `certification`: `$this->certification`
  - `certified_at`: `$this->certified_at?->toIso8601String()`
  - `invoice_id`: `$this->invoice_id`
  - `notes`: `$this->notes`
  - `plant`: `$this->whenLoaded('plant', fn(): array => ['id' => $this->plant->id, 'code' => $this->plant->code, 'name' => $this->plant->name])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->campaigns->certify()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/solar-om/campaigns/{campaignId}/execute`

- **Route Name**: `solar-om.campaigns.execute`
- **Action**: `Modules\SolarOm\Http\Controllers\CampaignController@execute`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:solar_om`

#### Parametri di Route e Query String
- **Route Params**: `campaignId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SolarOm\Http\Requests\ExecuteCampaignRequest`
  - **Regole**:
    - `executed_on`: `['required', 'date', 'before_or_equal:today']`
    - `cleaning_method`: `['nullable', Rule::enum(CleaningMethod::class)]`
    - `water_conductivity_us_cm`: `['nullable', 'numeric', 'min:0', 'max:5000']`
    - `cost`: `['nullable', 'numeric', 'min:0', 'max:99999999']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SolarOm\Http\Resources\CampaignResource`
  - `id`: `$this->id`
  - `plant_id`: `$this->plant_id`
  - `code`: `$this->code`
  - `campaign_type`: `$this->campaign_type`
  - `cleaning_method`: `$this->cleaning_method`
  - `status`: `$this->status`
  - `proposal_reason`: `$this->proposal_reason`
  - `scheduled_date`: `$this->scheduled_date?->toDateString()`
  - `executed_on`: `$this->executed_on?->toDateString()`
  - `water_conductivity_us_cm`: `$this->water_conductivity_us_cm`
  - `water_quality_ok`: `$this->water_quality_ok`
  - `cost`: `$this->cost`
  - `currency`: `$this->currency`
  - `pr_7d_pre_cleaning`: `$this->pr_7d_pre_cleaning`
  - `pr_7d_post_cleaning`: `$this->pr_7d_post_cleaning`
  - `pr_gain_percent`: `$this->pr_gain_percent`
  - `recovered_kwh`: `$this->recovered_kwh`
  - `roi_payback_days`: `$this->roi_payback_days`
  - `certification`: `$this->certification`
  - `certified_at`: `$this->certified_at?->toIso8601String()`
  - `invoice_id`: `$this->invoice_id`
  - `notes`: `$this->notes`
  - `plant`: `$this->whenLoaded('plant', fn(): array => ['id' => $this->plant->id, 'code' => $this->plant->code, 'name' => $this->plant->name])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->campaigns->execute()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/solar-om/campaigns/{campaignId}/plan`

- **Route Name**: `solar-om.campaigns.plan`
- **Action**: `Modules\SolarOm\Http\Controllers\CampaignController@plan`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:solar_om`

#### Parametri di Route e Query String
- **Route Params**: `campaignId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SolarOm\Http\Requests\ScheduleCampaignRequest`
  - **Regole**:
    - `campaign_type`: `[$this->route('campaignId') === null ? 'required' : 'sometimes', Rule::enum(CampaignType::class)]`
    - `cleaning_method`: `['nullable', Rule::enum(CleaningMethod::class)]`
    - `scheduled_date`: `['required', 'date']`
    - `cost`: `['nullable', 'numeric', 'min:0', 'max:99999999']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SolarOm\Http\Resources\CampaignResource`
  - `id`: `$this->id`
  - `plant_id`: `$this->plant_id`
  - `code`: `$this->code`
  - `campaign_type`: `$this->campaign_type`
  - `cleaning_method`: `$this->cleaning_method`
  - `status`: `$this->status`
  - `proposal_reason`: `$this->proposal_reason`
  - `scheduled_date`: `$this->scheduled_date?->toDateString()`
  - `executed_on`: `$this->executed_on?->toDateString()`
  - `water_conductivity_us_cm`: `$this->water_conductivity_us_cm`
  - `water_quality_ok`: `$this->water_quality_ok`
  - `cost`: `$this->cost`
  - `currency`: `$this->currency`
  - `pr_7d_pre_cleaning`: `$this->pr_7d_pre_cleaning`
  - `pr_7d_post_cleaning`: `$this->pr_7d_post_cleaning`
  - `pr_gain_percent`: `$this->pr_gain_percent`
  - `recovered_kwh`: `$this->recovered_kwh`
  - `roi_payback_days`: `$this->roi_payback_days`
  - `certification`: `$this->certification`
  - `certified_at`: `$this->certified_at?->toIso8601String()`
  - `invoice_id`: `$this->invoice_id`
  - `notes`: `$this->notes`
  - `plant`: `$this->whenLoaded('plant', fn(): array => ['id' => $this->plant->id, 'code' => $this->plant->code, 'name' => $this->plant->name])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->campaigns->plan()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/solar-om/compliance`

- **Route Name**: `solar-om.compliance.index`
- **Action**: `Modules\SolarOm\Http\Controllers\ComplianceController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:solar_om`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `plant_id`
  - `include_completed`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\SolarOm\Http\Resources\ComplianceResource`
  - `id`: `$this->id`
  - `plant_id`: `$this->plant_id`
  - `compliance_type`: `$this->compliance_type`
  - `due_date`: `$this->due_date->toDateString()`
  - `days_left`: `app(ComplianceCalendar::class)->daysLeft(CarbonImmutable::parse($this->due_date), CarbonImmutable::today())`
  - `last_completed_date`: `$this->last_completed_date?->toDateString()`
  - `completed_on`: `$this->completed_on?->toDateString()`
  - `certificate_number`: `$this->certificate_number`
  - `assigned_technician`: `$this->assigned_technician`
  - `work_order_id`: `$this->work_order_id`
  - `status`: `$this->status`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `portal_reference`: `$this->portal_reference`
  - `invoice_id`: `$this->invoice_id`
  - `notes`: `$this->notes`
  - `plant`: `$this->whenLoaded('plant', fn(): array => ['id' => $this->plant->id, 'code' => $this->plant->code, 'name' => $this->plant->name, 'country' => $this->plant->country])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'plant'`
- **Service / Action Calls**: `$this->compliance->refresh()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->query($filter) !== null)`
  - Branch: `if (!$request->boolean('include_completed'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/solar-om/compliance/{scheduleId}/complete`

- **Route Name**: `solar-om.compliance.complete`
- **Action**: `Modules\SolarOm\Http\Controllers\ComplianceController@complete`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:solar_om`

#### Parametri di Route e Query String
- **Route Params**: `scheduleId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SolarOm\Http\Requests\CompleteComplianceRequest`
  - **Regole**:
    - `completed_on`: `['required', 'date', 'before_or_equal:today']`
    - `certificate_number`: `['required', 'string', 'max:120']`
    - `assigned_technician`: `['nullable', 'string', 'max:160']`
    - `work_order_id`: `['nullable', 'uuid', $this->existsInTenant('solar_work_orders')]`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SolarOm\Http\Resources\ComplianceResource`
  - `id`: `$this->id`
  - `plant_id`: `$this->plant_id`
  - `compliance_type`: `$this->compliance_type`
  - `due_date`: `$this->due_date->toDateString()`
  - `days_left`: `app(ComplianceCalendar::class)->daysLeft(CarbonImmutable::parse($this->due_date), CarbonImmutable::today())`
  - `last_completed_date`: `$this->last_completed_date?->toDateString()`
  - `completed_on`: `$this->completed_on?->toDateString()`
  - `certificate_number`: `$this->certificate_number`
  - `assigned_technician`: `$this->assigned_technician`
  - `work_order_id`: `$this->work_order_id`
  - `status`: `$this->status`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `portal_reference`: `$this->portal_reference`
  - `invoice_id`: `$this->invoice_id`
  - `notes`: `$this->notes`
  - `plant`: `$this->whenLoaded('plant', fn(): array => ['id' => $this->plant->id, 'code' => $this->plant->code, 'name' => $this->plant->name, 'country' => $this->plant->country])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->compliance->complete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/solar-om/compliance/{scheduleId}/submit`

- **Route Name**: `solar-om.compliance.submit`
- **Action**: `Modules\SolarOm\Http\Controllers\ComplianceController@submit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:solar_om`

#### Parametri di Route e Query String
- **Route Params**: `scheduleId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SolarOm\Http\Requests\SubmitComplianceRequest`
  - **Regole**:
    - `portal_reference`: `['nullable', 'string', 'max:160']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SolarOm\Http\Resources\ComplianceResource`
  - `id`: `$this->id`
  - `plant_id`: `$this->plant_id`
  - `compliance_type`: `$this->compliance_type`
  - `due_date`: `$this->due_date->toDateString()`
  - `days_left`: `app(ComplianceCalendar::class)->daysLeft(CarbonImmutable::parse($this->due_date), CarbonImmutable::today())`
  - `last_completed_date`: `$this->last_completed_date?->toDateString()`
  - `completed_on`: `$this->completed_on?->toDateString()`
  - `certificate_number`: `$this->certificate_number`
  - `assigned_technician`: `$this->assigned_technician`
  - `work_order_id`: `$this->work_order_id`
  - `status`: `$this->status`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `portal_reference`: `$this->portal_reference`
  - `invoice_id`: `$this->invoice_id`
  - `notes`: `$this->notes`
  - `plant`: `$this->whenLoaded('plant', fn(): array => ['id' => $this->plant->id, 'code' => $this->plant->code, 'name' => $this->plant->name, 'country' => $this->plant->country])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->compliance->submit()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/solar-om/defects/{defectId}`

- **Route Name**: `solar-om.defects.show`
- **Action**: `Modules\SolarOm\Http\Controllers\ThermographyController@defect`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:solar_om`

#### Parametri di Route e Query String
- **Route Params**: `defectId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($this->queries->defect(Defect::query()->findOrFail($defectId)))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->queries->defect()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/solar-om/defects/{defectId}/rma-dossier`

- **Route Name**: `solar-om.defects.rma`
- **Action**: `Modules\SolarOm\Http\Controllers\ThermographyController@rma`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:solar_om`

#### Parametri di Route e Query String
- **Route Params**: `defectId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SolarOm\Http\Requests\ActionRequest`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($this->followUp->prepareRma($defect, $this->plant((string) $defect->plant_id)), $this->message('rma_generated'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->followUp->prepareRma()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/solar-om/defects/{defectId}/work-order`

- **Route Name**: `solar-om.defects.work-order`
- **Action**: `Modules\SolarOm\Http\Controllers\ThermographyController@workOrder`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:solar_om`

#### Parametri di Route e Query String
- **Route Params**: `defectId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SolarOm\Http\Requests\DefectWorkOrderRequest`
  - **Regole**:
    - `assigned_to`: `['nullable', 'string', 'max:160']`
    - `due_date`: `['nullable', 'date']`
    - `priority`: `['nullable', Rule::enum(WorkOrderPriority::class)]`

#### Response Schema (Status: 200, 201, 401, 403, 404, 409, 422)
- **JsonResource**: `Modules\SolarOm\Http\Resources\WorkOrderResource`
  - `id`: `$this->id`
  - `plant_id`: `$this->plant_id`
  - `code`: `$this->code`
  - `work_order_type`: `$this->work_order_type`
  - `priority`: `$this->priority`
  - `status`: `$this->status`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `defect_id`: `$this->defect_id`
  - `module_id`: `$this->module_id`
  - `string_id`: `$this->string_id`
  - `due_date`: `$this->due_date?->toDateString()`
  - `assigned_to`: `$this->assigned_to`
  - `completed_at`: `$this->completed_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->followUp->openWorkOrder()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($defect->work_order_id !== null)`
  - Branch: `if ($changes !== [])`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/solar-om/elements/{elementId}/status`

- **Route Name**: `solar-om.elements.status`
- **Action**: `Modules\SolarOm\Http\Controllers\TwinController@elementStatus`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:solar_om`

#### Parametri di Route e Query String
- **Route Params**: `elementId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SolarOm\Http\Requests\UpdateElementStatusRequest`
  - **Regole**:
    - `status`: `['required', Rule::enum(ElementStatus::class)]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse(['id' => (string) $element->id, 'status' => $element->status], $this->message('saved'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/solar-om/lookups`

- **Route Name**: `solar-om.lookups`
- **Action**: `Modules\SolarOm\Http\Controllers\PortfolioController@lookups`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:solar_om`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['country' => Country::values(), 'plant_type' => PlantType::values(), 'tracker_type' => TrackerType::values(), 'node_type' => NodeType::values(), 'element_kind' => ElementKind::values(), 'element_status' => ElementStatus::values(), 'defect_type' => DefectType::values(), 'iec_class' => IecClass::values(), 'rma_status' => RmaStatus::values(), 'campaign_type' => CampaignType::values(), 'cleaning_method' => CleaningMethod::values(), 'campaign_status' => CampaignStatus::values(), 'compliance_type' => ComplianceType::values(), 'compliance_status' => ComplianceStatus::values()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/solar-om/plants`

- **Route Name**: `solar-om.plants.index`
- **Action**: `Modules\SolarOm\Http\Controllers\PlantController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:solar_om`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\SolarOm\Http\Resources\PlantResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `country`: `$this->country`
  - `plant_type`: `$this->plant_type`
  - `municipality`: `$this->municipality`
  - `province_canton`: `$this->province_canton`
  - `nominal_power_kwp`: `$this->nominal_power_kwp`
  - `nominal_power_kw`: `$this->nominal_power_kw`
  - `bess_capacity_kwh`: `$this->bess_capacity_kwh`
  - `bess_power_kw`: `$this->bess_power_kw`
  - `latitude`: `$this->latitude`
  - `longitude`: `$this->longitude`
  - `polygon_geojson`: `$this->polygon_geojson`
  - `tilt_deg`: `$this->tilt_deg`
  - `azimuth_deg`: `$this->azimuth_deg`
  - `tracker_type`: `$this->tracker_type`
  - `commissioning_date`: `$this->commissioning_date?->toDateString()`
  - `design_pr_percent`: `$this->design_pr_percent`
  - `guaranteed_availability_percent`: `$this->guaranteed_availability_percent`
  - `irradiance_threshold_wm2`: `$this->irradiance_threshold_wm2`
  - `energy_tariff`: `$this->energy_tariff`
  - `currency`: `$this->currency`
  - `sla_penalty_multiplier`: `$this->sla_penalty_multiplier`
  - `sla_bonus_multiplier`: `$this->sla_bonus_multiplier`
  - `sla_bonus_threshold_percent`: `$this->sla_bonus_threshold_percent`
  - `liquidated_damages_formula`: `$this->liquidated_damages_formula`
  - `washing_cost_per_kwp`: `$this->washing_cost_per_kwp`
  - `om_monthly_fee`: `$this->om_monthly_fee`
  - `adm_officina_elettrica`: `$this->adm_officina_elettrica`
  - `customer_contact_id`: `$this->customer_contact_id`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/solar-om/plants`

- **Route Name**: `solar-om.plants.store`
- **Action**: `Modules\SolarOm\Http\Controllers\PlantController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:solar_om`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SolarOm\Http\Requests\SavePlantRequest`
  - **Regole**:
    - `code`: `[$required, 'string', 'max:40', $code]`
    - `name`: `[$required, 'string', 'max:200']`
    - `country`: `[$required, Rule::enum(Country::class)]`
    - `plant_type`: `['sometimes', Rule::enum(PlantType::class)]`
    - `municipality`: `['nullable', 'string', 'max:120']`
    - `province_canton`: `['nullable', 'string', 'max:4']`
    - `nominal_power_kwp`: `[$required, 'numeric', 'min:0', 'max:9999999']`
    - `nominal_power_kw`: `['nullable', 'numeric', 'min:0', 'max:9999999']`
    - `bess_capacity_kwh`: `['nullable', 'numeric', 'min:0', 'max:9999999']`
    - `bess_power_kw`: `['nullable', 'numeric', 'min:0', 'max:9999999']`
    - `latitude`: `['nullable', 'numeric', 'between:-90,90', 'required_with:longitude']`
    - `longitude`: `['nullable', 'numeric', 'between:-180,180', 'required_with:latitude']`
    - `polygon_geojson`: `['nullable', 'string', 'max:20000']`
    - `tilt_deg`: `['nullable', 'numeric', 'between:0,90']`
    - `azimuth_deg`: `['nullable', 'numeric', 'between:0,360']`
    - `tracker_type`: `['sometimes', Rule::enum(TrackerType::class)]`
    - `commissioning_date`: `['nullable', 'date']`
    - `design_pr_percent`: `['sometimes', 'numeric', 'between:40,100']`
    - `guaranteed_availability_percent`: `['sometimes', 'numeric', 'between:50,100']`
    - `irradiance_threshold_wm2`: `['sometimes', 'integer', 'between:0,500']`
    - `energy_tariff`: `['sometimes', 'numeric', 'min:0', 'max:10']`
    - `currency`: `['sometimes', Rule::in(['EUR', 'CHF'])]`
    - `sla_penalty_multiplier`: `['sometimes', 'numeric', 'between:0,100']`
    - `sla_bonus_multiplier`: `['sometimes', 'numeric', 'between:0,100']`
    - `sla_bonus_threshold_percent`: `['nullable', 'numeric', 'between:50,100']`
    - `liquidated_damages_formula`: `['nullable', 'string', 'max:2000']`
    - `washing_cost_per_kwp`: `['sometimes', 'numeric', 'min:0', 'max:1000']`
    - `om_monthly_fee`: `['sometimes', 'numeric', 'min:0', 'max:99999999']`
    - `adm_officina_elettrica`: `['sometimes', 'boolean']`
    - `customer_contact_id`: `['nullable', 'uuid', $this->existsInTenant('contacts')]`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\SolarOm\Http\Resources\PlantResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `country`: `$this->country`
  - `plant_type`: `$this->plant_type`
  - `municipality`: `$this->municipality`
  - `province_canton`: `$this->province_canton`
  - `nominal_power_kwp`: `$this->nominal_power_kwp`
  - `nominal_power_kw`: `$this->nominal_power_kw`
  - `bess_capacity_kwh`: `$this->bess_capacity_kwh`
  - `bess_power_kw`: `$this->bess_power_kw`
  - `latitude`: `$this->latitude`
  - `longitude`: `$this->longitude`
  - `polygon_geojson`: `$this->polygon_geojson`
  - `tilt_deg`: `$this->tilt_deg`
  - `azimuth_deg`: `$this->azimuth_deg`
  - `tracker_type`: `$this->tracker_type`
  - `commissioning_date`: `$this->commissioning_date?->toDateString()`
  - `design_pr_percent`: `$this->design_pr_percent`
  - `guaranteed_availability_percent`: `$this->guaranteed_availability_percent`
  - `irradiance_threshold_wm2`: `$this->irradiance_threshold_wm2`
  - `energy_tariff`: `$this->energy_tariff`
  - `currency`: `$this->currency`
  - `sla_penalty_multiplier`: `$this->sla_penalty_multiplier`
  - `sla_bonus_multiplier`: `$this->sla_bonus_multiplier`
  - `sla_bonus_threshold_percent`: `$this->sla_bonus_threshold_percent`
  - `liquidated_damages_formula`: `$this->liquidated_damages_formula`
  - `washing_cost_per_kwp`: `$this->washing_cost_per_kwp`
  - `om_monthly_fee`: `$this->om_monthly_fee`
  - `adm_officina_elettrica`: `$this->adm_officina_elettrica`
  - `customer_contact_id`: `$this->customer_contact_id`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/solar-om/plants/{id}`

- **Route Name**: `solar-om.plants.show`
- **Action**: `Modules\SolarOm\Http\Controllers\PlantController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:solar_om`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\SolarOm\Http\Resources\PlantResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `country`: `$this->country`
  - `plant_type`: `$this->plant_type`
  - `municipality`: `$this->municipality`
  - `province_canton`: `$this->province_canton`
  - `nominal_power_kwp`: `$this->nominal_power_kwp`
  - `nominal_power_kw`: `$this->nominal_power_kw`
  - `bess_capacity_kwh`: `$this->bess_capacity_kwh`
  - `bess_power_kw`: `$this->bess_power_kw`
  - `latitude`: `$this->latitude`
  - `longitude`: `$this->longitude`
  - `polygon_geojson`: `$this->polygon_geojson`
  - `tilt_deg`: `$this->tilt_deg`
  - `azimuth_deg`: `$this->azimuth_deg`
  - `tracker_type`: `$this->tracker_type`
  - `commissioning_date`: `$this->commissioning_date?->toDateString()`
  - `design_pr_percent`: `$this->design_pr_percent`
  - `guaranteed_availability_percent`: `$this->guaranteed_availability_percent`
  - `irradiance_threshold_wm2`: `$this->irradiance_threshold_wm2`
  - `energy_tariff`: `$this->energy_tariff`
  - `currency`: `$this->currency`
  - `sla_penalty_multiplier`: `$this->sla_penalty_multiplier`
  - `sla_bonus_multiplier`: `$this->sla_bonus_multiplier`
  - `sla_bonus_threshold_percent`: `$this->sla_bonus_threshold_percent`
  - `liquidated_damages_formula`: `$this->liquidated_damages_formula`
  - `washing_cost_per_kwp`: `$this->washing_cost_per_kwp`
  - `om_monthly_fee`: `$this->om_monthly_fee`
  - `adm_officina_elettrica`: `$this->adm_officina_elettrica`
  - `customer_contact_id`: `$this->customer_contact_id`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/solar-om/plants/{id}`

- **Route Name**: `solar-om.plants.update`
- **Action**: `Modules\SolarOm\Http\Controllers\PlantController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:solar_om`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SolarOm\Http\Requests\SavePlantRequest`
  - **Regole**:
    - `code`: `[$required, 'string', 'max:40', $code]`
    - `name`: `[$required, 'string', 'max:200']`
    - `country`: `[$required, Rule::enum(Country::class)]`
    - `plant_type`: `['sometimes', Rule::enum(PlantType::class)]`
    - `municipality`: `['nullable', 'string', 'max:120']`
    - `province_canton`: `['nullable', 'string', 'max:4']`
    - `nominal_power_kwp`: `[$required, 'numeric', 'min:0', 'max:9999999']`
    - `nominal_power_kw`: `['nullable', 'numeric', 'min:0', 'max:9999999']`
    - `bess_capacity_kwh`: `['nullable', 'numeric', 'min:0', 'max:9999999']`
    - `bess_power_kw`: `['nullable', 'numeric', 'min:0', 'max:9999999']`
    - `latitude`: `['nullable', 'numeric', 'between:-90,90', 'required_with:longitude']`
    - `longitude`: `['nullable', 'numeric', 'between:-180,180', 'required_with:latitude']`
    - `polygon_geojson`: `['nullable', 'string', 'max:20000']`
    - `tilt_deg`: `['nullable', 'numeric', 'between:0,90']`
    - `azimuth_deg`: `['nullable', 'numeric', 'between:0,360']`
    - `tracker_type`: `['sometimes', Rule::enum(TrackerType::class)]`
    - `commissioning_date`: `['nullable', 'date']`
    - `design_pr_percent`: `['sometimes', 'numeric', 'between:40,100']`
    - `guaranteed_availability_percent`: `['sometimes', 'numeric', 'between:50,100']`
    - `irradiance_threshold_wm2`: `['sometimes', 'integer', 'between:0,500']`
    - `energy_tariff`: `['sometimes', 'numeric', 'min:0', 'max:10']`
    - `currency`: `['sometimes', Rule::in(['EUR', 'CHF'])]`
    - `sla_penalty_multiplier`: `['sometimes', 'numeric', 'between:0,100']`
    - `sla_bonus_multiplier`: `['sometimes', 'numeric', 'between:0,100']`
    - `sla_bonus_threshold_percent`: `['nullable', 'numeric', 'between:50,100']`
    - `liquidated_damages_formula`: `['nullable', 'string', 'max:2000']`
    - `washing_cost_per_kwp`: `['sometimes', 'numeric', 'min:0', 'max:1000']`
    - `om_monthly_fee`: `['sometimes', 'numeric', 'min:0', 'max:99999999']`
    - `adm_officina_elettrica`: `['sometimes', 'boolean']`
    - `customer_contact_id`: `['nullable', 'uuid', $this->existsInTenant('contacts')]`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SolarOm\Http\Resources\PlantResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `country`: `$this->country`
  - `plant_type`: `$this->plant_type`
  - `municipality`: `$this->municipality`
  - `province_canton`: `$this->province_canton`
  - `nominal_power_kwp`: `$this->nominal_power_kwp`
  - `nominal_power_kw`: `$this->nominal_power_kw`
  - `bess_capacity_kwh`: `$this->bess_capacity_kwh`
  - `bess_power_kw`: `$this->bess_power_kw`
  - `latitude`: `$this->latitude`
  - `longitude`: `$this->longitude`
  - `polygon_geojson`: `$this->polygon_geojson`
  - `tilt_deg`: `$this->tilt_deg`
  - `azimuth_deg`: `$this->azimuth_deg`
  - `tracker_type`: `$this->tracker_type`
  - `commissioning_date`: `$this->commissioning_date?->toDateString()`
  - `design_pr_percent`: `$this->design_pr_percent`
  - `guaranteed_availability_percent`: `$this->guaranteed_availability_percent`
  - `irradiance_threshold_wm2`: `$this->irradiance_threshold_wm2`
  - `energy_tariff`: `$this->energy_tariff`
  - `currency`: `$this->currency`
  - `sla_penalty_multiplier`: `$this->sla_penalty_multiplier`
  - `sla_bonus_multiplier`: `$this->sla_bonus_multiplier`
  - `sla_bonus_threshold_percent`: `$this->sla_bonus_threshold_percent`
  - `liquidated_damages_formula`: `$this->liquidated_damages_formula`
  - `washing_cost_per_kwp`: `$this->washing_cost_per_kwp`
  - `om_monthly_fee`: `$this->om_monthly_fee`
  - `adm_officina_elettrica`: `$this->adm_officina_elettrica`
  - `customer_contact_id`: `$this->customer_contact_id`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/solar-om/plants/{id}`

- **Route Name**: `solar-om.plants.destroy`
- **Action**: `Modules\SolarOm\Http\Controllers\PlantController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:solar_om`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/solar-om/plants/{id}/campaigns`

- **Route Name**: `solar-om.campaigns.store`
- **Action**: `Modules\SolarOm\Http\Controllers\CampaignController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:solar_om`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SolarOm\Http\Requests\ScheduleCampaignRequest`
  - **Regole**:
    - `campaign_type`: `[$this->route('campaignId') === null ? 'required' : 'sometimes', Rule::enum(CampaignType::class)]`
    - `cleaning_method`: `['nullable', Rule::enum(CleaningMethod::class)]`
    - `scheduled_date`: `['required', 'date']`
    - `cost`: `['nullable', 'numeric', 'min:0', 'max:99999999']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\SolarOm\Http\Resources\CampaignResource`
  - `id`: `$this->id`
  - `plant_id`: `$this->plant_id`
  - `code`: `$this->code`
  - `campaign_type`: `$this->campaign_type`
  - `cleaning_method`: `$this->cleaning_method`
  - `status`: `$this->status`
  - `proposal_reason`: `$this->proposal_reason`
  - `scheduled_date`: `$this->scheduled_date?->toDateString()`
  - `executed_on`: `$this->executed_on?->toDateString()`
  - `water_conductivity_us_cm`: `$this->water_conductivity_us_cm`
  - `water_quality_ok`: `$this->water_quality_ok`
  - `cost`: `$this->cost`
  - `currency`: `$this->currency`
  - `pr_7d_pre_cleaning`: `$this->pr_7d_pre_cleaning`
  - `pr_7d_post_cleaning`: `$this->pr_7d_post_cleaning`
  - `pr_gain_percent`: `$this->pr_gain_percent`
  - `recovered_kwh`: `$this->recovered_kwh`
  - `roi_payback_days`: `$this->roi_payback_days`
  - `certification`: `$this->certification`
  - `certified_at`: `$this->certified_at?->toIso8601String()`
  - `invoice_id`: `$this->invoice_id`
  - `notes`: `$this->notes`
  - `plant`: `$this->whenLoaded('plant', fn(): array => ['id' => $this->plant->id, 'code' => $this->plant->code, 'name' => $this->plant->name])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->campaigns->schedule()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/solar-om/plants/{id}/compliance/adm-declaration`

- **Route Name**: `solar-om.compliance.adm`
- **Action**: `Modules\SolarOm\Http\Controllers\ComplianceController@admDeclaration`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:solar_om`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($this->compliance->admDeclaration($id, $this->year($request)))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->compliance->admDeclaration()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/solar-om/plants/{id}/compliance/adm-declaration/csv`

- **Route Name**: `solar-om.compliance.adm-csv`
- **Action**: `Modules\SolarOm\Http\Controllers\ComplianceController@admDeclarationCsv`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:solar_om`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->compliance->admDeclaration()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/solar-om/plants/{id}/compliance/generate`

- **Route Name**: `solar-om.compliance.generate`
- **Action**: `Modules\SolarOm\Http\Controllers\ComplianceController@generate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:solar_om`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SolarOm\Http\Requests\ActionRequest`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse(['created' => $created], $this->message('compliance_generated'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->compliance->generate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/solar-om/plants/{id}/compute`

- **Route Name**: `solar-om.compute`
- **Action**: `Modules\SolarOm\Http\Controllers\MetricsController@compute`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:solar_om`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SolarOm\Http\Requests\ComputeMetricsRequest`
  - **Regole**:
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($this->compute->handle($command), $this->message('computed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->compute->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/solar-om/plants/{id}/elements`

- **Route Name**: `solar-om.elements.store`
- **Action**: `Modules\SolarOm\Http\Controllers\TwinController@storeElement`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:solar_om`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SolarOm\Http\Requests\SaveElementRequest`
  - **Regole**:
    - `element_kind`: `['required', Rule::enum(ElementKind::class)]`
    - `node_id`: `['nullable', 'uuid', $this->existsInTenant('solar_plant_subfields_and_substations')]`
    - `parent_id`: `['nullable', 'uuid', $this->existsInTenant('solar_inverters_and_strings')]`
    - `code`: `['required', 'string', 'max:40', $code]`
    - `name`: `['nullable', 'string', 'max:200']`
    - `manufacturer`: `['nullable', 'string', 'max:120']`
    - `model`: `['nullable', 'string', 'max:120']`
    - `rated_power_kw`: `['nullable', 'numeric', 'min:0']`
    - `tracker_group`: `['nullable', 'string', 'max:40']`
    - `modules_count`: `['sometimes', 'integer', 'min:0', 'max:1000']`
    - `string_kwp`: `['nullable', 'numeric', 'min:0']`
    - `expected_isc_a`: `['nullable', 'numeric', 'min:0']`
    - `expected_impp_a`: `['nullable', 'numeric', 'min:0']`
    - `status`: `['sometimes', Rule::enum(ElementStatus::class)]`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **Inline Response**: `successResponse(['id' => (string) $element->id, 'code' => $element->code], $this->message('saved'), 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/solar-om/plants/{id}/inspections`

- **Route Name**: `solar-om.inspections.index`
- **Action**: `Modules\SolarOm\Http\Controllers\ThermographyController@inspections`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:solar_om`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(Inspection::query()->where('plant_id', $plant->id)->orderByDesc('inspected_on')->get()->map(static fn(Inspection $inspection): array => ['id' => (string) $inspection->id, 'code' => $inspection->code, 'inspected_on' => $inspection->inspected_on->toDateString(), 'standard' => $inspection->standard, 'operator' => $inspection->operator, 'drone_model' => $inspection->drone_model, 'defects_count' => $inspection->defects_count, 'mapped_count' => $inspection->mapped_count, 'work_orders_count' => $inspection->work_orders_count, 'summary' => $inspection->summary])->values())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/solar-om/plants/{id}/inspections/import`

- **Route Name**: `solar-om.inspections.import`
- **Action**: `Modules\SolarOm\Http\Controllers\ThermographyController@import`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:solar_om`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SolarOm\Http\Requests\ImportThermographyRequest`
  - **Regole**:
    - `inspected_on`: `['required', 'date']`
    - `code`: `['nullable', 'string', 'max:60', Rule::unique('solar_drone_thermography_inspections', 'code')->where('tenant_id', $this->tenantId())->whereNull('deleted_at')]`
    - `operator`: `['nullable', 'string', 'max:160']`
    - `drone_model`: `['nullable', 'string', 'max:120']`
    - `report_reference`: `['nullable', 'string', 'max:160']`
    - `defects`: `['required_without:csv', 'nullable', 'array', 'max:5000']`
    - `defects.*.string_code`: `['nullable', 'string', 'max:40']`
    - `defects.*.table_code`: `['nullable', 'string', 'max:30']`
    - `defects.*.module_position_number`: `['nullable', 'integer', 'min:1']`
    - `defects.*.serial_number`: `['nullable', 'string', 'max:80']`
    - `defects.*.defect_type`: `['required', Rule::enum(DefectType::class)]`
    - `defects.*.max_temp_c`: `['nullable', 'numeric', 'between:-40,400']`
    - `defects.*.delta_t_c`: `['nullable', 'numeric', 'between:0,300']`
    - `defects.*.latitude`: `['nullable', 'numeric', 'between:-90,90']`
    - `defects.*.longitude`: `['nullable', 'numeric', 'between:-180,180']`
    - `defects.*.thermal_image_url`: `['nullable', 'string', 'max:500']`
    - `defects.*.rgb_image_url`: `['nullable', 'string', 'max:500']`
    - `csv`: `['required_without:defects', 'nullable', 'string', 'max:2000000']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **Inline Response**: `successResponse($this->import->handle(new ImportDroneThermographyAndCreateModuleReplacementOrdersCommand($id, $meta, $rows, $this->userId($request))), $this->message('thermography_imported'), 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->parser->parse()`, `$this->import->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/solar-om/plants/{id}/invoices`

- **Route Name**: `solar-om.invoices.index`
- **Action**: `Modules\SolarOm\Http\Controllers\BillingController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:solar_om`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(OmInvoice::query()->where('plant_id', $plant->id)->orderByDesc('created_at')->get()->map(static fn(OmInvoice $invoice): array => ['id' => (string) $invoice->id, 'source_type' => $invoice->source_type, 'source_id' => $invoice->source_id, 'period_from' => $invoice->period_from?->toDateString(), 'period_to' => $invoice->period_to?->toDateString(), 'kind' => $invoice->kind, 'amount' => $invoice->amount, 'currency' => $invoice->currency, 'jurisdiction' => $invoice->jurisdiction, 'invoice_id' => $invoice->invoice_id])->values())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/solar-om/plants/{id}/invoices`

- **Route Name**: `solar-om.invoices.store`
- **Action**: `Modules\SolarOm\Http\Controllers\BillingController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:solar_om`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SolarOm\Http\Requests\InvoiceRequest`
  - `authorize()`: `return Gate::allows('bill', PlantTwin::class);`
  - **Regole**:
    - `source`: `['required', Rule::enum(BillingSource::class)]`
    - `contact_id`: `['nullable', 'uuid', $this->existsInTenant('contacts')]`
    - `source_id`: `['nullable', 'uuid']`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`
    - `months`: `['nullable', 'integer', 'between:1,12']`
    - `amount`: `['nullable', 'numeric', 'min:0.01', 'max:99999999']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **Inline Response**: `successResponse($this->billing->invoice($id, $request->validated(), $this->userId($request)), $this->message('invoice_created'), 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->billing->invoice()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/solar-om/plants/{id}/live-loss`

- **Route Name**: `solar-om.live-loss`
- **Action**: `Modules\SolarOm\Http\Controllers\MetricsController@liveLoss`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:solar_om`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($this->liveLoss->forPlant($this->plant($id)))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->liveLoss->forPlant()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/solar-om/plants/{id}/nodes`

- **Route Name**: `solar-om.nodes.store`
- **Action**: `Modules\SolarOm\Http\Controllers\TwinController@storeNode`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:solar_om`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SolarOm\Http\Requests\SaveNodeRequest`
  - **Regole**:
    - `node_type`: `['required', Rule::enum(NodeType::class)]`
    - `parent_id`: `['nullable', 'uuid', $this->existsInTenant('solar_plant_subfields_and_substations')]`
    - `code`: `['required', 'string', 'max:40', $code]`
    - `name`: `['required', 'string', 'max:200']`
    - `sort_order`: `['sometimes', 'integer', 'min:0']`
    - `voltage_kv`: `['nullable', 'numeric', 'min:0', 'max:1000']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **Inline Response**: `successResponse(['id' => (string) $node->id, 'code' => $node->code], $this->message('saved'), 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/solar-om/plants/{id}/series`

- **Route Name**: `solar-om.series`
- **Action**: `Modules\SolarOm\Http\Controllers\MetricsController@series`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:solar_om`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($this->queries->series($this->plant($id), $this->date($request, 'from', $to->subDays(59)), $to))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->queries->series()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/solar-om/plants/{id}/sla`

- **Route Name**: `solar-om.sla`
- **Action**: `Modules\SolarOm\Http\Controllers\MetricsController@sla`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:solar_om`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($this->sla->forPeriod($this->plant($id), $this->date($request, 'from', $to->startOfMonth()), $to))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->sla->forPeriod()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/solar-om/plants/{id}/soiling`

- **Route Name**: `solar-om.soiling`
- **Action**: `Modules\SolarOm\Http\Controllers\CampaignController@soiling`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:solar_om`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(['since' => $status['since'], 'last_washing' => $status['last_washing']] + $status['analysis'])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->soiling->status()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/solar-om/plants/{id}/telemetry`

- **Route Name**: `solar-om.telemetry`
- **Action**: `Modules\SolarOm\Http\Controllers\MetricsController@telemetry`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:solar_om`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SolarOm\Http\Requests\IngestTelemetryRequest`
  - **Regole**:
    - `days`: `['present', 'array', 'max:400']`
    - `days.*.metric_date`: `['required', 'date']`
    - `days.*.h_poa_kwh_m2`: `['required', 'numeric', 'min:0', 'max:15']`
    - `days.*.g_poa_wm2`: `['nullable', 'numeric', 'min:0', 'max:1800']`
    - `days.*.module_temp_c`: `['nullable', 'numeric', 'between:-40,120']`
    - `days.*.ambient_temp_c`: `['nullable', 'numeric', 'between:-50,60']`
    - `days.*.actual_ac_energy_kwh`: `['required', 'numeric', 'min:0']`
    - `days.*.self_consumed_kwh`: `['nullable', 'numeric', 'min:0']`
    - `days.*.grid_injected_kwh`: `['nullable', 'numeric', 'min:0']`
    - `days.*.bess_charged_kwh`: `['nullable', 'numeric', 'min:0']`
    - `days.*.bess_discharged_kwh`: `['nullable', 'numeric', 'min:0']`
    - `days.*.bess_soh_percent`: `['nullable', 'numeric', 'between:0,100']`
    - `days.*.total_sunlight_hours`: `['required', 'numeric', 'between:0,24']`
    - `days.*.forced_outage_hours`: `['nullable', 'numeric', 'between:0,24']`
    - `days.*.dso_curtailment_hours`: `['nullable', 'numeric', 'between:0,24']`
    - `days.*.force_majeure_hours`: `['nullable', 'numeric', 'between:0,24']`
    - `strings`: `['sometimes', 'array', 'max:5000']`
    - `strings.*.code`: `['required', 'string', 'max:40']`
    - `strings.*.current_a`: `['nullable', 'numeric', 'min:0', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($this->ingest->handle($id, (array) $data['days'], (array) ($data['strings'] ?? []), $this->userId($request)), $this->message('telemetry_ingested'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->ingest->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/solar-om/plants/{id}/thermography-map`

- **Route Name**: `solar-om.thermography-map`
- **Action**: `Modules\SolarOm\Http\Controllers\ThermographyController@map`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:solar_om`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `inspection_id`
  - `inverter_id`
  - `string_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($this->queries->thermographyMap($this->plant($id), $request->query('inspection_id') !== null ? (string) $request->query('inspection_id') : null, $request->query('inverter_id') !== null ? (string) $request->query('inverter_id') : null, $request->query('string_id') !== null ? (string) $request->query('string_id') : null))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->queries->thermographyMap()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/solar-om/plants/{id}/twin`

- **Route Name**: `solar-om.twin.show`
- **Action**: `Modules\SolarOm\Http\Controllers\TwinController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:solar_om`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($this->queries->twin($this->plant($id)))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->queries->twin()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/solar-om/portfolio`

- **Route Name**: `solar-om.portfolio`
- **Action**: `Modules\SolarOm\Http\Controllers\PortfolioController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:solar_om`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `country`
  - `plant_type`
  - `sla_status`
  - `soiling_alert`
  - `days` (default: `30`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($this->portfolio->overview($filters, max(1, min(365, (int) $request->query('days', 30)))))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->portfolio->overview()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/solar-om/strings/{stringId}/modules`

- **Route Name**: `solar-om.modules.index`
- **Action**: `Modules\SolarOm\Http\Controllers\TwinController@modules`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:solar_om`

#### Parametri di Route e Query String
- **Route Params**: `stringId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(ModuleSerial::query()->where('string_id', $string->id)->orderBy('table_code')->orderBy('module_position_number')->get()->map(static fn(ModuleSerial $module): array => $module->only(['id', 'table_code', 'row_index', 'col_index', 'module_position_number', 'serial_number', 'manufacturer', 'model', 'flash_test_pmax_wp', 'flash_test_voc', 'flash_test_isc', 'flash_test_vmpp', 'flash_test_impp', 'temperature_coeff_pmax', 'installation_date', 'warranty_years', 'rma_status']))->values())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/solar-om/strings/{stringId}/modules`

- **Route Name**: `solar-om.modules.store`
- **Action**: `Modules\SolarOm\Http\Controllers\TwinController@storeModules`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:solar_om`

#### Parametri di Route e Query String
- **Route Params**: `stringId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SolarOm\Http\Requests\SaveModulesRequest`
  - **Regole**:
    - `modules`: `['required', 'array', 'min:1', 'max:200']`
    - `modules.*.table_code`: `['required', 'string', 'max:30']`
    - `modules.*.row_index`: `['sometimes', 'integer', 'min:0']`
    - `modules.*.col_index`: `['sometimes', 'integer', 'min:0']`
    - `modules.*.module_position_number`: `['required', 'integer', 'min:1']`
    - `modules.*.serial_number`: `['required', 'string', 'max:80', 'distinct', Rule::unique('solar_module_serial_flashtests', 'serial_number')->where('tenant_id', $this->tenantId())->whereNull('deleted_at')]`
    - `modules.*.manufacturer`: `['nullable', 'string', 'max:120']`
    - `modules.*.model`: `['nullable', 'string', 'max:120']`
    - `modules.*.flash_test_pmax_wp`: `['nullable', 'numeric', 'min:0']`
    - `modules.*.flash_test_voc`: `['nullable', 'numeric', 'min:0']`
    - `modules.*.flash_test_isc`: `['nullable', 'numeric', 'min:0']`
    - `modules.*.flash_test_vmpp`: `['nullable', 'numeric', 'min:0']`
    - `modules.*.flash_test_impp`: `['nullable', 'numeric', 'min:0']`
    - `modules.*.temperature_coeff_pmax`: `['nullable', 'numeric', 'between:-2,0']`
    - `modules.*.installation_date`: `['nullable', 'date']`
    - `modules.*.warranty_years`: `['nullable', 'integer', 'between:1,40']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **Inline Response**: `successResponse(['registered' => $registered], $this->message('saved'), 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->registry->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/solar-om/work-orders`

- **Route Name**: `solar-om.work-orders.index`
- **Action**: `Modules\SolarOm\Http\Controllers\WorkOrderController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:solar_om`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `plant_id`
  - `status`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\SolarOm\Http\Resources\WorkOrderResource`
  - `id`: `$this->id`
  - `plant_id`: `$this->plant_id`
  - `code`: `$this->code`
  - `work_order_type`: `$this->work_order_type`
  - `priority`: `$this->priority`
  - `status`: `$this->status`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `defect_id`: `$this->defect_id`
  - `module_id`: `$this->module_id`
  - `string_id`: `$this->string_id`
  - `due_date`: `$this->due_date?->toDateString()`
  - `assigned_to`: `$this->assigned_to`
  - `completed_at`: `$this->completed_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->query('plant_id') !== null)`
  - Branch: `if ($request->query('status') !== null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/solar-om/work-orders/{workOrderId}/status`

- **Route Name**: `solar-om.work-orders.status`
- **Action**: `Modules\SolarOm\Http\Controllers\WorkOrderController@status`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:solar_om`

#### Parametri di Route e Query String
- **Route Params**: `workOrderId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SolarOm\Http\Requests\WorkOrderStatusRequest`
  - **Regole**:
    - `status`: `['required', Rule::enum(WorkOrderStatus::class)]`
    - `assigned_to`: `['nullable', 'string', 'max:160']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SolarOm\Http\Resources\WorkOrderResource`
  - `id`: `$this->id`
  - `plant_id`: `$this->plant_id`
  - `code`: `$this->code`
  - `work_order_type`: `$this->work_order_type`
  - `priority`: `$this->priority`
  - `status`: `$this->status`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `defect_id`: `$this->defect_id`
  - `module_id`: `$this->module_id`
  - `string_id`: `$this->string_id`
  - `due_date`: `$this->due_date?->toDateString()`
  - `assigned_to`: `$this->assigned_to`
  - `completed_at`: `$this->completed_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

