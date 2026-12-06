# Modulo: CREDIT MANAGEMENT

Totale endpoint: **56**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/credit-management/aging` | `api.v1.credit-management.aging` | `Modules\CreditManagement\Http\Controllers\ExposureController@aging` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management` |
| `GET|HEAD` | `/api/v1/credit-management/cases` | `api.v1.credit-management.cases.index` | `Modules\CreditManagement\Http\Controllers\CollectionCaseController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management` |
| `POST` | `/api/v1/credit-management/cases` | `api.v1.credit-management.cases.store` | `Modules\CreditManagement\Http\Controllers\CollectionCaseController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management` |
| `GET|HEAD` | `/api/v1/credit-management/cases/{id}` | `api.v1.credit-management.cases.show` | `Modules\CreditManagement\Http\Controllers\CollectionCaseController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management` |
| `PUT` | `/api/v1/credit-management/cases/{id}` | `api.v1.credit-management.cases.update` | `Modules\CreditManagement\Http\Controllers\CollectionCaseController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management` |
| `POST` | `/api/v1/credit-management/cases/{id}/actions` | `api.v1.credit-management.cases.actions.store` | `Modules\CreditManagement\Http\Controllers\CollectionCaseController@storeAction` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management` |
| `POST` | `/api/v1/credit-management/cases/{id}/advance` | `api.v1.credit-management.cases.advance` | `Modules\CreditManagement\Http\Controllers\CollectionCaseController@advance` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management` |
| `POST` | `/api/v1/credit-management/cases/{id}/assign` | `api.v1.credit-management.cases.assign` | `Modules\CreditManagement\Http\Controllers\CollectionCaseController@assign` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management` |
| `POST` | `/api/v1/credit-management/cases/{id}/close` | `api.v1.credit-management.cases.close` | `Modules\CreditManagement\Http\Controllers\CollectionCaseController@close` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management` |
| `POST` | `/api/v1/credit-management/cases/{id}/refresh` | `api.v1.credit-management.cases.refresh` | `Modules\CreditManagement\Http\Controllers\CollectionCaseController@refresh` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management` |
| `GET|HEAD` | `/api/v1/credit-management/customers/{customerId}/exposure` | `api.v1.credit-management.customers.exposure` | `Modules\CreditManagement\Http\Controllers\ExposureController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management` |
| `GET|HEAD` | `/api/v1/credit-management/customers/{customerId}/limit-proposal` | `api.v1.credit-management.customers.limit-proposal` | `Modules\CreditManagement\Http\Controllers\ScoreController@proposal` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management` |
| `GET|HEAD` | `/api/v1/credit-management/dashboard` | `api.v1.credit-management.dashboard` | `Modules\CreditManagement\Http\Controllers\DashboardController@summary` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management` |
| `GET|HEAD` | `/api/v1/credit-management/disputes` | `api.v1.credit-management.disputes.index` | `Modules\CreditManagement\Http\Controllers\DisputeController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management` |
| `POST` | `/api/v1/credit-management/disputes` | `api.v1.credit-management.disputes.store` | `Modules\CreditManagement\Http\Controllers\DisputeController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management` |
| `GET|HEAD` | `/api/v1/credit-management/disputes/{id}` | `api.v1.credit-management.disputes.show` | `Modules\CreditManagement\Http\Controllers\DisputeController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management` |
| `POST` | `/api/v1/credit-management/disputes/{id}/resolve` | `api.v1.credit-management.disputes.resolve` | `Modules\CreditManagement\Http\Controllers\DisputeController@resolve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management` |
| `POST` | `/api/v1/credit-management/disputes/{id}/review` | `api.v1.credit-management.disputes.review` | `Modules\CreditManagement\Http\Controllers\DisputeController@review` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management` |
| `GET|HEAD` | `/api/v1/credit-management/dunning-strategies` | `api.v1.credit-management.dunning-strategies.index` | `Modules\CreditManagement\Http\Controllers\DunningStrategyController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management` |
| `POST` | `/api/v1/credit-management/dunning-strategies` | `api.v1.credit-management.dunning-strategies.store` | `Modules\CreditManagement\Http\Controllers\DunningStrategyController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management` |
| `GET|HEAD` | `/api/v1/credit-management/dunning-strategies/{id}` | `api.v1.credit-management.dunning-strategies.show` | `Modules\CreditManagement\Http\Controllers\DunningStrategyController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management` |
| `PUT` | `/api/v1/credit-management/dunning-strategies/{id}` | `api.v1.credit-management.dunning-strategies.update` | `Modules\CreditManagement\Http\Controllers\DunningStrategyController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management` |
| `DELETE` | `/api/v1/credit-management/dunning-strategies/{id}` | `api.v1.credit-management.dunning-strategies.destroy` | `Modules\CreditManagement\Http\Controllers\DunningStrategyController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management` |
| `GET|HEAD` | `/api/v1/credit-management/exposures` | `api.v1.credit-management.exposures.index` | `Modules\CreditManagement\Http\Controllers\ExposureController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management` |
| `GET|HEAD` | `/api/v1/credit-management/insurance-covers` | `api.v1.credit-management.insurance-covers.index` | `Modules\CreditManagement\Http\Controllers\InsuranceController@covers` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management` |
| `PUT` | `/api/v1/credit-management/insurance-covers/{id}` | `api.v1.credit-management.insurance-covers.update` | `Modules\CreditManagement\Http\Controllers\InsuranceController@updateCover` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management` |
| `DELETE` | `/api/v1/credit-management/insurance-covers/{id}` | `api.v1.credit-management.insurance-covers.destroy` | `Modules\CreditManagement\Http\Controllers\InsuranceController@destroyCover` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management` |
| `GET|HEAD` | `/api/v1/credit-management/insurance-policies` | `api.v1.credit-management.insurance-policies.index` | `Modules\CreditManagement\Http\Controllers\InsuranceController@policies` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management` |
| `POST` | `/api/v1/credit-management/insurance-policies` | `api.v1.credit-management.insurance-policies.store` | `Modules\CreditManagement\Http\Controllers\InsuranceController@storePolicy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management` |
| `GET|HEAD` | `/api/v1/credit-management/insurance-policies/{id}` | `api.v1.credit-management.insurance-policies.show` | `Modules\CreditManagement\Http\Controllers\InsuranceController@showPolicy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management` |
| `PUT` | `/api/v1/credit-management/insurance-policies/{id}` | `api.v1.credit-management.insurance-policies.update` | `Modules\CreditManagement\Http\Controllers\InsuranceController@updatePolicy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management` |
| `DELETE` | `/api/v1/credit-management/insurance-policies/{id}` | `api.v1.credit-management.insurance-policies.destroy` | `Modules\CreditManagement\Http\Controllers\InsuranceController@destroyPolicy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management` |
| `POST` | `/api/v1/credit-management/insurance-policies/{id}/covers` | `api.v1.credit-management.insurance-policies.covers.store` | `Modules\CreditManagement\Http\Controllers\InsuranceController@storeCover` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management` |
| `GET|HEAD` | `/api/v1/credit-management/limit-requests` | `api.v1.credit-management.limit-requests.index` | `Modules\CreditManagement\Http\Controllers\LimitRequestController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management` |
| `POST` | `/api/v1/credit-management/limit-requests` | `api.v1.credit-management.limit-requests.store` | `Modules\CreditManagement\Http\Controllers\LimitRequestController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management` |
| `GET|HEAD` | `/api/v1/credit-management/limit-requests/{id}` | `api.v1.credit-management.limit-requests.show` | `Modules\CreditManagement\Http\Controllers\LimitRequestController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management` |
| `POST` | `/api/v1/credit-management/limit-requests/{id}/approve` | `api.v1.credit-management.limit-requests.approve` | `Modules\CreditManagement\Http\Controllers\LimitRequestController@approve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management` |
| `POST` | `/api/v1/credit-management/limit-requests/{id}/cancel` | `api.v1.credit-management.limit-requests.cancel` | `Modules\CreditManagement\Http\Controllers\LimitRequestController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management` |
| `POST` | `/api/v1/credit-management/limit-requests/{id}/reject` | `api.v1.credit-management.limit-requests.reject` | `Modules\CreditManagement\Http\Controllers\LimitRequestController@reject` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management` |
| `GET|HEAD` | `/api/v1/credit-management/promises` | `api.v1.credit-management.promises.index` | `Modules\CreditManagement\Http\Controllers\PromiseToPayController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management` |
| `POST` | `/api/v1/credit-management/promises` | `api.v1.credit-management.promises.store` | `Modules\CreditManagement\Http\Controllers\PromiseToPayController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management` |
| `POST` | `/api/v1/credit-management/promises/mark-broken` | `api.v1.credit-management.promises.mark-broken` | `Modules\CreditManagement\Http\Controllers\PromiseToPayController@markBroken` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management` |
| `POST` | `/api/v1/credit-management/promises/{id}/resolve` | `api.v1.credit-management.promises.resolve` | `Modules\CreditManagement\Http\Controllers\PromiseToPayController@resolve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management` |
| `GET|HEAD` | `/api/v1/credit-management/scorecard/bands` | `api.v1.credit-management.bands.index` | `Modules\CreditManagement\Http\Controllers\ScorecardController@bands` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management` |
| `POST` | `/api/v1/credit-management/scorecard/bands` | `api.v1.credit-management.bands.store` | `Modules\CreditManagement\Http\Controllers\ScorecardController@storeBand` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management` |
| `PUT` | `/api/v1/credit-management/scorecard/bands/{id}` | `api.v1.credit-management.bands.update` | `Modules\CreditManagement\Http\Controllers\ScorecardController@updateBand` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management` |
| `DELETE` | `/api/v1/credit-management/scorecard/bands/{id}` | `api.v1.credit-management.bands.destroy` | `Modules\CreditManagement\Http\Controllers\ScorecardController@destroyBand` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management` |
| `POST` | `/api/v1/credit-management/scorecard/defaults` | `api.v1.credit-management.scorecard.defaults` | `Modules\CreditManagement\Http\Controllers\ScorecardController@defaults` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management` |
| `GET|HEAD` | `/api/v1/credit-management/scorecard/factors` | `api.v1.credit-management.factors.index` | `Modules\CreditManagement\Http\Controllers\ScorecardController@factors` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management` |
| `POST` | `/api/v1/credit-management/scorecard/factors` | `api.v1.credit-management.factors.store` | `Modules\CreditManagement\Http\Controllers\ScorecardController@storeFactor` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management` |
| `PUT` | `/api/v1/credit-management/scorecard/factors/{id}` | `api.v1.credit-management.factors.update` | `Modules\CreditManagement\Http\Controllers\ScorecardController@updateFactor` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management` |
| `DELETE` | `/api/v1/credit-management/scorecard/factors/{id}` | `api.v1.credit-management.factors.destroy` | `Modules\CreditManagement\Http\Controllers\ScorecardController@destroyFactor` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management` |
| `GET|HEAD` | `/api/v1/credit-management/scores` | `api.v1.credit-management.scores.index` | `Modules\CreditManagement\Http\Controllers\ScoreController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management` |
| `POST` | `/api/v1/credit-management/scores` | `api.v1.credit-management.scores.store` | `Modules\CreditManagement\Http\Controllers\ScoreController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management` |
| `GET|HEAD` | `/api/v1/credit-management/scores/{id}` | `api.v1.credit-management.scores.show` | `Modules\CreditManagement\Http\Controllers\ScoreController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management` |
| `GET|HEAD` | `/api/v1/credit-management/worklist` | `api.v1.credit-management.worklist` | `Modules\CreditManagement\Http\Controllers\DashboardController@worklist` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/credit-management/aging`

- **Route Name**: `api.v1.credit-management.aging`
- **Action**: `Modules\CreditManagement\Http\Controllers\ExposureController@aging`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `customer_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->exposures->aging($this->tenantId(), Carbon::today(), $filters['customer_id'] ?? null)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', CreditScore::class`
- **Service / Action Calls**: `$this->exposures->aging()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/credit-management/cases`

- **Route Name**: `api.v1.credit-management.cases.index`
- **Action**: `Modules\CreditManagement\Http\Controllers\CollectionCaseController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `status`: `['nullable', Rule::in(CreditCollectionCase::Statuses)]`
  - `customer_id`: `['nullable', 'uuid']`
  - `collector_id`: `['nullable', 'uuid']`
  - `priority`: `['nullable', Rule::in(CreditCollectionCase::Priorities)]`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\CreditManagement\Http\Resources\CollectionCaseResource`
  - `id`: `$this->id`
  - `case_number`: `$this->case_number`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `$this->customer_name ?? null`
  - `status`: `$this->status`
  - `priority`: `$this->priority`
  - `collector_id`: `$this->collector_id`
  - `strategy_id`: `$this->strategy_id`
  - `current_step_order`: `$this->current_step_order`
  - `outstanding_amount`: `$this->outstanding_amount`
  - `currency`: `$this->currency`
  - `opened_on`: `$this->opened_on->toDateString()`
  - `next_action_on`: `$this->next_action_on?->toDateString()`
  - `closed_on`: `$this->closed_on?->toDateString()`
  - `notes`: `$this->notes`
  - `strategy`: `new DunningStrategyResource($this->whenLoaded('strategy'))`
  - `invoices`: `CaseInvoiceResource::collection($this->whenLoaded('invoices'))`
  - `actions`: `CaseActionResource::collection($this->whenLoaded('actions'))`
  - `promises`: `PromiseToPayResource::collection($this->whenLoaded('promises'))`
  - `disputes`: `DisputeResource::collection($this->whenLoaded('disputes'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\CreditManagement\Http\Resources\DunningStrategyResource`**:
    - `id`: `$this->id`
    - `name`: `$this->name`
    - `description`: `$this->description`
    - `is_default`: `$this->is_default`
    - `is_active`: `$this->is_active`
    - `steps`: `DunningStepResource::collection($this->whenLoaded('steps'))`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\CreditManagement\Http\Resources\CaseInvoiceResource`**:
    - `id`: `$this->id`
    - `invoice_id`: `$this->invoice_id`
    - `invoice_number`: `$this->invoice_number`
    - `due_on`: `$this->due_on?->toDateString()`
    - `outstanding_amount`: `$this->outstanding_amount`
  - **Nested Resource `Modules\CreditManagement\Http\Resources\CaseActionResource`**:
    - `id`: `$this->id`
    - `case_id`: `$this->case_id`
    - `step_id`: `$this->step_id`
    - `action_type`: `$this->action_type`
    - `channel`: `$this->channel`
    - `performed_on`: `$this->performed_on->toDateString()`
    - `performed_by`: `$this->performed_by`
    - `fee_amount`: `$this->fee_amount`
    - `outcome`: `$this->outcome`
    - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\CreditManagement\Http\Resources\PromiseToPayResource`**:
    - `id`: `$this->id`
    - `case_id`: `$this->case_id`
    - `promised_amount`: `$this->promised_amount`
    - `promised_on`: `$this->promised_on->toDateString()`
    - `status`: `$this->status`
    - `paid_amount`: `$this->paid_amount`
    - `resolved_on`: `$this->resolved_on?->toDateString()`
    - `recorded_by`: `$this->recorded_by`
    - `notes`: `$this->notes`
    - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\CreditManagement\Http\Resources\DisputeResource`**:
    - `id`: `$this->id`
    - `customer_id`: `$this->customer_id`
    - `case_id`: `$this->case_id`
    - `invoice_id`: `$this->invoice_id`
    - `disputed_amount`: `$this->disputed_amount`
    - `reason_code`: `$this->reason_code`
    - `status`: `$this->status`
    - `opened_on`: `$this->opened_on->toDateString()`
    - `resolved_on`: `$this->resolved_on?->toDateString()`
    - `credited_amount`: `$this->credited_amount`
    - `description`: `$this->description`
    - `resolution_note`: `$this->resolution_note`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`
    - `customer_name`: `$this->customer_name ?? null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', CreditCollectionCase::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/credit-management/cases`

- **Route Name**: `api.v1.credit-management.cases.store`
- **Action**: `Modules\CreditManagement\Http\Controllers\CollectionCaseController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CreditManagement\Http\Requests\CollectionCaseRequest`
  - **Regole**:
    - `customer_id`: `['required', 'uuid', $this->ownRow('contacts')]`
    - `invoice_ids`: `['nullable', 'array', 'max:500']`
    - `invoice_ids.*`: `['uuid', 'distinct']`
    - `strategy_id`: `['nullable', 'uuid', $this->ownRow('credit_dunning_strategies')]`
    - `collector_id`: `['nullable', 'uuid', $this->tenantUser()]`
    - `priority`: `['nullable', Rule::in(CreditCollectionCase::Priorities)]`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\CreditManagement\Http\Resources\CollectionCaseResource`
  - `id`: `$this->id`
  - `case_number`: `$this->case_number`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `$this->customer_name ?? null`
  - `status`: `$this->status`
  - `priority`: `$this->priority`
  - `collector_id`: `$this->collector_id`
  - `strategy_id`: `$this->strategy_id`
  - `current_step_order`: `$this->current_step_order`
  - `outstanding_amount`: `$this->outstanding_amount`
  - `currency`: `$this->currency`
  - `opened_on`: `$this->opened_on->toDateString()`
  - `next_action_on`: `$this->next_action_on?->toDateString()`
  - `closed_on`: `$this->closed_on?->toDateString()`
  - `notes`: `$this->notes`
  - `strategy`: `new DunningStrategyResource($this->whenLoaded('strategy'))`
  - `invoices`: `CaseInvoiceResource::collection($this->whenLoaded('invoices'))`
  - `actions`: `CaseActionResource::collection($this->whenLoaded('actions'))`
  - `promises`: `PromiseToPayResource::collection($this->whenLoaded('promises'))`
  - `disputes`: `DisputeResource::collection($this->whenLoaded('disputes'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\CreditManagement\Http\Resources\DunningStrategyResource`**:
    - `id`: `$this->id`
    - `name`: `$this->name`
    - `description`: `$this->description`
    - `is_default`: `$this->is_default`
    - `is_active`: `$this->is_active`
    - `steps`: `DunningStepResource::collection($this->whenLoaded('steps'))`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\CreditManagement\Http\Resources\CaseInvoiceResource`**:
    - `id`: `$this->id`
    - `invoice_id`: `$this->invoice_id`
    - `invoice_number`: `$this->invoice_number`
    - `due_on`: `$this->due_on?->toDateString()`
    - `outstanding_amount`: `$this->outstanding_amount`
  - **Nested Resource `Modules\CreditManagement\Http\Resources\CaseActionResource`**:
    - `id`: `$this->id`
    - `case_id`: `$this->case_id`
    - `step_id`: `$this->step_id`
    - `action_type`: `$this->action_type`
    - `channel`: `$this->channel`
    - `performed_on`: `$this->performed_on->toDateString()`
    - `performed_by`: `$this->performed_by`
    - `fee_amount`: `$this->fee_amount`
    - `outcome`: `$this->outcome`
    - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\CreditManagement\Http\Resources\PromiseToPayResource`**:
    - `id`: `$this->id`
    - `case_id`: `$this->case_id`
    - `promised_amount`: `$this->promised_amount`
    - `promised_on`: `$this->promised_on->toDateString()`
    - `status`: `$this->status`
    - `paid_amount`: `$this->paid_amount`
    - `resolved_on`: `$this->resolved_on?->toDateString()`
    - `recorded_by`: `$this->recorded_by`
    - `notes`: `$this->notes`
    - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\CreditManagement\Http\Resources\DisputeResource`**:
    - `id`: `$this->id`
    - `customer_id`: `$this->customer_id`
    - `case_id`: `$this->case_id`
    - `invoice_id`: `$this->invoice_id`
    - `disputed_amount`: `$this->disputed_amount`
    - `reason_code`: `$this->reason_code`
    - `status`: `$this->status`
    - `opened_on`: `$this->opened_on->toDateString()`
    - `resolved_on`: `$this->resolved_on?->toDateString()`
    - `credited_amount`: `$this->credited_amount`
    - `description`: `$this->description`
    - `resolution_note`: `$this->resolution_note`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`
    - `customer_name`: `$this->customer_name ?? null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', CreditCollectionCase::class`
- **Eager Loading (`with`/`load`)**: `['invoices', 'strategy.steps', 'actions', 'promises', 'disputes']`
- **Service / Action Calls**: `$this->cases->open()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/credit-management/cases/{id}`

- **Route Name**: `api.v1.credit-management.cases.show`
- **Action**: `Modules\CreditManagement\Http\Controllers\CollectionCaseController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\CreditManagement\Http\Resources\CollectionCaseResource`
  - `id`: `$this->id`
  - `case_number`: `$this->case_number`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `$this->customer_name ?? null`
  - `status`: `$this->status`
  - `priority`: `$this->priority`
  - `collector_id`: `$this->collector_id`
  - `strategy_id`: `$this->strategy_id`
  - `current_step_order`: `$this->current_step_order`
  - `outstanding_amount`: `$this->outstanding_amount`
  - `currency`: `$this->currency`
  - `opened_on`: `$this->opened_on->toDateString()`
  - `next_action_on`: `$this->next_action_on?->toDateString()`
  - `closed_on`: `$this->closed_on?->toDateString()`
  - `notes`: `$this->notes`
  - `strategy`: `new DunningStrategyResource($this->whenLoaded('strategy'))`
  - `invoices`: `CaseInvoiceResource::collection($this->whenLoaded('invoices'))`
  - `actions`: `CaseActionResource::collection($this->whenLoaded('actions'))`
  - `promises`: `PromiseToPayResource::collection($this->whenLoaded('promises'))`
  - `disputes`: `DisputeResource::collection($this->whenLoaded('disputes'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\CreditManagement\Http\Resources\DunningStrategyResource`**:
    - `id`: `$this->id`
    - `name`: `$this->name`
    - `description`: `$this->description`
    - `is_default`: `$this->is_default`
    - `is_active`: `$this->is_active`
    - `steps`: `DunningStepResource::collection($this->whenLoaded('steps'))`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\CreditManagement\Http\Resources\CaseInvoiceResource`**:
    - `id`: `$this->id`
    - `invoice_id`: `$this->invoice_id`
    - `invoice_number`: `$this->invoice_number`
    - `due_on`: `$this->due_on?->toDateString()`
    - `outstanding_amount`: `$this->outstanding_amount`
  - **Nested Resource `Modules\CreditManagement\Http\Resources\CaseActionResource`**:
    - `id`: `$this->id`
    - `case_id`: `$this->case_id`
    - `step_id`: `$this->step_id`
    - `action_type`: `$this->action_type`
    - `channel`: `$this->channel`
    - `performed_on`: `$this->performed_on->toDateString()`
    - `performed_by`: `$this->performed_by`
    - `fee_amount`: `$this->fee_amount`
    - `outcome`: `$this->outcome`
    - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\CreditManagement\Http\Resources\PromiseToPayResource`**:
    - `id`: `$this->id`
    - `case_id`: `$this->case_id`
    - `promised_amount`: `$this->promised_amount`
    - `promised_on`: `$this->promised_on->toDateString()`
    - `status`: `$this->status`
    - `paid_amount`: `$this->paid_amount`
    - `resolved_on`: `$this->resolved_on?->toDateString()`
    - `recorded_by`: `$this->recorded_by`
    - `notes`: `$this->notes`
    - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\CreditManagement\Http\Resources\DisputeResource`**:
    - `id`: `$this->id`
    - `customer_id`: `$this->customer_id`
    - `case_id`: `$this->case_id`
    - `invoice_id`: `$this->invoice_id`
    - `disputed_amount`: `$this->disputed_amount`
    - `reason_code`: `$this->reason_code`
    - `status`: `$this->status`
    - `opened_on`: `$this->opened_on->toDateString()`
    - `resolved_on`: `$this->resolved_on?->toDateString()`
    - `credited_amount`: `$this->credited_amount`
    - `description`: `$this->description`
    - `resolution_note`: `$this->resolution_note`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`
    - `customer_name`: `$this->customer_name ?? null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $case`
- **Eager Loading (`with`/`load`)**: `['invoices', 'strategy.steps', 'actions', 'promises', 'disputes']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/credit-management/cases/{id}`

- **Route Name**: `api.v1.credit-management.cases.update`
- **Action**: `Modules\CreditManagement\Http\Controllers\CollectionCaseController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CreditManagement\Http\Requests\CollectionCaseUpdateRequest`
  - **Regole**:
    - `priority`: `['sometimes', Rule::in(CreditCollectionCase::Priorities)]`
    - `notes`: `['sometimes', 'nullable', 'string', 'max:2000']`
    - `collector_id`: `['sometimes', 'nullable', 'uuid', $this->tenantUser()]`
    - `next_action_on`: `['sometimes', 'nullable', 'date_format:Y-m-d']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\CreditManagement\Http\Resources\CollectionCaseResource`
  - `id`: `$this->id`
  - `case_number`: `$this->case_number`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `$this->customer_name ?? null`
  - `status`: `$this->status`
  - `priority`: `$this->priority`
  - `collector_id`: `$this->collector_id`
  - `strategy_id`: `$this->strategy_id`
  - `current_step_order`: `$this->current_step_order`
  - `outstanding_amount`: `$this->outstanding_amount`
  - `currency`: `$this->currency`
  - `opened_on`: `$this->opened_on->toDateString()`
  - `next_action_on`: `$this->next_action_on?->toDateString()`
  - `closed_on`: `$this->closed_on?->toDateString()`
  - `notes`: `$this->notes`
  - `strategy`: `new DunningStrategyResource($this->whenLoaded('strategy'))`
  - `invoices`: `CaseInvoiceResource::collection($this->whenLoaded('invoices'))`
  - `actions`: `CaseActionResource::collection($this->whenLoaded('actions'))`
  - `promises`: `PromiseToPayResource::collection($this->whenLoaded('promises'))`
  - `disputes`: `DisputeResource::collection($this->whenLoaded('disputes'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\CreditManagement\Http\Resources\DunningStrategyResource`**:
    - `id`: `$this->id`
    - `name`: `$this->name`
    - `description`: `$this->description`
    - `is_default`: `$this->is_default`
    - `is_active`: `$this->is_active`
    - `steps`: `DunningStepResource::collection($this->whenLoaded('steps'))`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\CreditManagement\Http\Resources\CaseInvoiceResource`**:
    - `id`: `$this->id`
    - `invoice_id`: `$this->invoice_id`
    - `invoice_number`: `$this->invoice_number`
    - `due_on`: `$this->due_on?->toDateString()`
    - `outstanding_amount`: `$this->outstanding_amount`
  - **Nested Resource `Modules\CreditManagement\Http\Resources\CaseActionResource`**:
    - `id`: `$this->id`
    - `case_id`: `$this->case_id`
    - `step_id`: `$this->step_id`
    - `action_type`: `$this->action_type`
    - `channel`: `$this->channel`
    - `performed_on`: `$this->performed_on->toDateString()`
    - `performed_by`: `$this->performed_by`
    - `fee_amount`: `$this->fee_amount`
    - `outcome`: `$this->outcome`
    - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\CreditManagement\Http\Resources\PromiseToPayResource`**:
    - `id`: `$this->id`
    - `case_id`: `$this->case_id`
    - `promised_amount`: `$this->promised_amount`
    - `promised_on`: `$this->promised_on->toDateString()`
    - `status`: `$this->status`
    - `paid_amount`: `$this->paid_amount`
    - `resolved_on`: `$this->resolved_on?->toDateString()`
    - `recorded_by`: `$this->recorded_by`
    - `notes`: `$this->notes`
    - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\CreditManagement\Http\Resources\DisputeResource`**:
    - `id`: `$this->id`
    - `customer_id`: `$this->customer_id`
    - `case_id`: `$this->case_id`
    - `invoice_id`: `$this->invoice_id`
    - `disputed_amount`: `$this->disputed_amount`
    - `reason_code`: `$this->reason_code`
    - `status`: `$this->status`
    - `opened_on`: `$this->opened_on->toDateString()`
    - `resolved_on`: `$this->resolved_on?->toDateString()`
    - `credited_amount`: `$this->credited_amount`
    - `description`: `$this->description`
    - `resolution_note`: `$this->resolution_note`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`
    - `customer_name`: `$this->customer_name ?? null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $case`
- **Eager Loading (`with`/`load`)**: `['invoices', 'strategy.steps', 'actions', 'promises', 'disputes']`
- **Service / Action Calls**: `$this->cases->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/credit-management/cases/{id}/actions`

- **Route Name**: `api.v1.credit-management.cases.actions.store`
- **Action**: `Modules\CreditManagement\Http\Controllers\CollectionCaseController@storeAction`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CreditManagement\Http\Requests\CaseActionRequest`
  - **Regole**:
    - `action_type`: `['required', Rule::in(array_values(array_diff(CreditCollectionAction::Types, ['dunning_step'])))]`
    - `channel`: `['nullable', 'string', 'max:30']`
    - `performed_on`: `['nullable', 'date_format:Y-m-d']`
    - `outcome`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\CreditManagement\Http\Resources\CaseActionResource`
  - `id`: `$this->id`
  - `case_id`: `$this->case_id`
  - `step_id`: `$this->step_id`
  - `action_type`: `$this->action_type`
  - `channel`: `$this->channel`
  - `performed_on`: `$this->performed_on->toDateString()`
  - `performed_by`: `$this->performed_by`
  - `fee_amount`: `$this->fee_amount`
  - `outcome`: `$this->outcome`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $case`
- **Service / Action Calls**: `$this->cases->addAction()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/credit-management/cases/{id}/advance`

- **Route Name**: `api.v1.credit-management.cases.advance`
- **Action**: `Modules\CreditManagement\Http\Controllers\CollectionCaseController@advance`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CreditManagement\Http\Requests\AdvanceCaseRequest`
  - **Regole**:
    - `outcome`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\CreditManagement\Http\Resources\CollectionCaseResource`
  - `id`: `$this->id`
  - `case_number`: `$this->case_number`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `$this->customer_name ?? null`
  - `status`: `$this->status`
  - `priority`: `$this->priority`
  - `collector_id`: `$this->collector_id`
  - `strategy_id`: `$this->strategy_id`
  - `current_step_order`: `$this->current_step_order`
  - `outstanding_amount`: `$this->outstanding_amount`
  - `currency`: `$this->currency`
  - `opened_on`: `$this->opened_on->toDateString()`
  - `next_action_on`: `$this->next_action_on?->toDateString()`
  - `closed_on`: `$this->closed_on?->toDateString()`
  - `notes`: `$this->notes`
  - `strategy`: `new DunningStrategyResource($this->whenLoaded('strategy'))`
  - `invoices`: `CaseInvoiceResource::collection($this->whenLoaded('invoices'))`
  - `actions`: `CaseActionResource::collection($this->whenLoaded('actions'))`
  - `promises`: `PromiseToPayResource::collection($this->whenLoaded('promises'))`
  - `disputes`: `DisputeResource::collection($this->whenLoaded('disputes'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\CreditManagement\Http\Resources\DunningStrategyResource`**:
    - `id`: `$this->id`
    - `name`: `$this->name`
    - `description`: `$this->description`
    - `is_default`: `$this->is_default`
    - `is_active`: `$this->is_active`
    - `steps`: `DunningStepResource::collection($this->whenLoaded('steps'))`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\CreditManagement\Http\Resources\CaseInvoiceResource`**:
    - `id`: `$this->id`
    - `invoice_id`: `$this->invoice_id`
    - `invoice_number`: `$this->invoice_number`
    - `due_on`: `$this->due_on?->toDateString()`
    - `outstanding_amount`: `$this->outstanding_amount`
  - **Nested Resource `Modules\CreditManagement\Http\Resources\CaseActionResource`**:
    - `id`: `$this->id`
    - `case_id`: `$this->case_id`
    - `step_id`: `$this->step_id`
    - `action_type`: `$this->action_type`
    - `channel`: `$this->channel`
    - `performed_on`: `$this->performed_on->toDateString()`
    - `performed_by`: `$this->performed_by`
    - `fee_amount`: `$this->fee_amount`
    - `outcome`: `$this->outcome`
    - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\CreditManagement\Http\Resources\PromiseToPayResource`**:
    - `id`: `$this->id`
    - `case_id`: `$this->case_id`
    - `promised_amount`: `$this->promised_amount`
    - `promised_on`: `$this->promised_on->toDateString()`
    - `status`: `$this->status`
    - `paid_amount`: `$this->paid_amount`
    - `resolved_on`: `$this->resolved_on?->toDateString()`
    - `recorded_by`: `$this->recorded_by`
    - `notes`: `$this->notes`
    - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\CreditManagement\Http\Resources\DisputeResource`**:
    - `id`: `$this->id`
    - `customer_id`: `$this->customer_id`
    - `case_id`: `$this->case_id`
    - `invoice_id`: `$this->invoice_id`
    - `disputed_amount`: `$this->disputed_amount`
    - `reason_code`: `$this->reason_code`
    - `status`: `$this->status`
    - `opened_on`: `$this->opened_on->toDateString()`
    - `resolved_on`: `$this->resolved_on?->toDateString()`
    - `credited_amount`: `$this->credited_amount`
    - `description`: `$this->description`
    - `resolution_note`: `$this->resolution_note`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`
    - `customer_name`: `$this->customer_name ?? null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $case`
- **Service / Action Calls**: `$this->cases->advance()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/credit-management/cases/{id}/assign`

- **Route Name**: `api.v1.credit-management.cases.assign`
- **Action**: `Modules\CreditManagement\Http\Controllers\CollectionCaseController@assign`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CreditManagement\Http\Requests\AssignCaseRequest`
  - **Regole**:
    - `collector_id`: `['present', 'nullable', 'uuid', $this->tenantUser()]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\CreditManagement\Http\Resources\CollectionCaseResource`
  - `id`: `$this->id`
  - `case_number`: `$this->case_number`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `$this->customer_name ?? null`
  - `status`: `$this->status`
  - `priority`: `$this->priority`
  - `collector_id`: `$this->collector_id`
  - `strategy_id`: `$this->strategy_id`
  - `current_step_order`: `$this->current_step_order`
  - `outstanding_amount`: `$this->outstanding_amount`
  - `currency`: `$this->currency`
  - `opened_on`: `$this->opened_on->toDateString()`
  - `next_action_on`: `$this->next_action_on?->toDateString()`
  - `closed_on`: `$this->closed_on?->toDateString()`
  - `notes`: `$this->notes`
  - `strategy`: `new DunningStrategyResource($this->whenLoaded('strategy'))`
  - `invoices`: `CaseInvoiceResource::collection($this->whenLoaded('invoices'))`
  - `actions`: `CaseActionResource::collection($this->whenLoaded('actions'))`
  - `promises`: `PromiseToPayResource::collection($this->whenLoaded('promises'))`
  - `disputes`: `DisputeResource::collection($this->whenLoaded('disputes'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\CreditManagement\Http\Resources\DunningStrategyResource`**:
    - `id`: `$this->id`
    - `name`: `$this->name`
    - `description`: `$this->description`
    - `is_default`: `$this->is_default`
    - `is_active`: `$this->is_active`
    - `steps`: `DunningStepResource::collection($this->whenLoaded('steps'))`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\CreditManagement\Http\Resources\CaseInvoiceResource`**:
    - `id`: `$this->id`
    - `invoice_id`: `$this->invoice_id`
    - `invoice_number`: `$this->invoice_number`
    - `due_on`: `$this->due_on?->toDateString()`
    - `outstanding_amount`: `$this->outstanding_amount`
  - **Nested Resource `Modules\CreditManagement\Http\Resources\CaseActionResource`**:
    - `id`: `$this->id`
    - `case_id`: `$this->case_id`
    - `step_id`: `$this->step_id`
    - `action_type`: `$this->action_type`
    - `channel`: `$this->channel`
    - `performed_on`: `$this->performed_on->toDateString()`
    - `performed_by`: `$this->performed_by`
    - `fee_amount`: `$this->fee_amount`
    - `outcome`: `$this->outcome`
    - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\CreditManagement\Http\Resources\PromiseToPayResource`**:
    - `id`: `$this->id`
    - `case_id`: `$this->case_id`
    - `promised_amount`: `$this->promised_amount`
    - `promised_on`: `$this->promised_on->toDateString()`
    - `status`: `$this->status`
    - `paid_amount`: `$this->paid_amount`
    - `resolved_on`: `$this->resolved_on?->toDateString()`
    - `recorded_by`: `$this->recorded_by`
    - `notes`: `$this->notes`
    - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\CreditManagement\Http\Resources\DisputeResource`**:
    - `id`: `$this->id`
    - `customer_id`: `$this->customer_id`
    - `case_id`: `$this->case_id`
    - `invoice_id`: `$this->invoice_id`
    - `disputed_amount`: `$this->disputed_amount`
    - `reason_code`: `$this->reason_code`
    - `status`: `$this->status`
    - `opened_on`: `$this->opened_on->toDateString()`
    - `resolved_on`: `$this->resolved_on?->toDateString()`
    - `credited_amount`: `$this->credited_amount`
    - `description`: `$this->description`
    - `resolution_note`: `$this->resolution_note`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`
    - `customer_name`: `$this->customer_name ?? null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $case`
- **Eager Loading (`with`/`load`)**: `['invoices', 'strategy.steps', 'actions', 'promises', 'disputes']`
- **Service / Action Calls**: `$this->cases->assign()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/credit-management/cases/{id}/close`

- **Route Name**: `api.v1.credit-management.cases.close`
- **Action**: `Modules\CreditManagement\Http\Controllers\CollectionCaseController@close`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CreditManagement\Http\Requests\CloseCaseRequest`
  - **Regole**:
    - `outcome`: `['required', Rule::in(['resolved', 'written_off'])]`
    - `note`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\CreditManagement\Http\Resources\CollectionCaseResource`
  - `id`: `$this->id`
  - `case_number`: `$this->case_number`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `$this->customer_name ?? null`
  - `status`: `$this->status`
  - `priority`: `$this->priority`
  - `collector_id`: `$this->collector_id`
  - `strategy_id`: `$this->strategy_id`
  - `current_step_order`: `$this->current_step_order`
  - `outstanding_amount`: `$this->outstanding_amount`
  - `currency`: `$this->currency`
  - `opened_on`: `$this->opened_on->toDateString()`
  - `next_action_on`: `$this->next_action_on?->toDateString()`
  - `closed_on`: `$this->closed_on?->toDateString()`
  - `notes`: `$this->notes`
  - `strategy`: `new DunningStrategyResource($this->whenLoaded('strategy'))`
  - `invoices`: `CaseInvoiceResource::collection($this->whenLoaded('invoices'))`
  - `actions`: `CaseActionResource::collection($this->whenLoaded('actions'))`
  - `promises`: `PromiseToPayResource::collection($this->whenLoaded('promises'))`
  - `disputes`: `DisputeResource::collection($this->whenLoaded('disputes'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\CreditManagement\Http\Resources\DunningStrategyResource`**:
    - `id`: `$this->id`
    - `name`: `$this->name`
    - `description`: `$this->description`
    - `is_default`: `$this->is_default`
    - `is_active`: `$this->is_active`
    - `steps`: `DunningStepResource::collection($this->whenLoaded('steps'))`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\CreditManagement\Http\Resources\CaseInvoiceResource`**:
    - `id`: `$this->id`
    - `invoice_id`: `$this->invoice_id`
    - `invoice_number`: `$this->invoice_number`
    - `due_on`: `$this->due_on?->toDateString()`
    - `outstanding_amount`: `$this->outstanding_amount`
  - **Nested Resource `Modules\CreditManagement\Http\Resources\CaseActionResource`**:
    - `id`: `$this->id`
    - `case_id`: `$this->case_id`
    - `step_id`: `$this->step_id`
    - `action_type`: `$this->action_type`
    - `channel`: `$this->channel`
    - `performed_on`: `$this->performed_on->toDateString()`
    - `performed_by`: `$this->performed_by`
    - `fee_amount`: `$this->fee_amount`
    - `outcome`: `$this->outcome`
    - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\CreditManagement\Http\Resources\PromiseToPayResource`**:
    - `id`: `$this->id`
    - `case_id`: `$this->case_id`
    - `promised_amount`: `$this->promised_amount`
    - `promised_on`: `$this->promised_on->toDateString()`
    - `status`: `$this->status`
    - `paid_amount`: `$this->paid_amount`
    - `resolved_on`: `$this->resolved_on?->toDateString()`
    - `recorded_by`: `$this->recorded_by`
    - `notes`: `$this->notes`
    - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\CreditManagement\Http\Resources\DisputeResource`**:
    - `id`: `$this->id`
    - `customer_id`: `$this->customer_id`
    - `case_id`: `$this->case_id`
    - `invoice_id`: `$this->invoice_id`
    - `disputed_amount`: `$this->disputed_amount`
    - `reason_code`: `$this->reason_code`
    - `status`: `$this->status`
    - `opened_on`: `$this->opened_on->toDateString()`
    - `resolved_on`: `$this->resolved_on?->toDateString()`
    - `credited_amount`: `$this->credited_amount`
    - `description`: `$this->description`
    - `resolution_note`: `$this->resolution_note`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`
    - `customer_name`: `$this->customer_name ?? null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `$request->validated('outcome'`
- **Service / Action Calls**: `$this->cases->close()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/credit-management/cases/{id}/refresh`

- **Route Name**: `api.v1.credit-management.cases.refresh`
- **Action**: `Modules\CreditManagement\Http\Controllers\CollectionCaseController@refresh`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\CreditManagement\Http\Resources\CollectionCaseResource`
  - `id`: `$this->id`
  - `case_number`: `$this->case_number`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `$this->customer_name ?? null`
  - `status`: `$this->status`
  - `priority`: `$this->priority`
  - `collector_id`: `$this->collector_id`
  - `strategy_id`: `$this->strategy_id`
  - `current_step_order`: `$this->current_step_order`
  - `outstanding_amount`: `$this->outstanding_amount`
  - `currency`: `$this->currency`
  - `opened_on`: `$this->opened_on->toDateString()`
  - `next_action_on`: `$this->next_action_on?->toDateString()`
  - `closed_on`: `$this->closed_on?->toDateString()`
  - `notes`: `$this->notes`
  - `strategy`: `new DunningStrategyResource($this->whenLoaded('strategy'))`
  - `invoices`: `CaseInvoiceResource::collection($this->whenLoaded('invoices'))`
  - `actions`: `CaseActionResource::collection($this->whenLoaded('actions'))`
  - `promises`: `PromiseToPayResource::collection($this->whenLoaded('promises'))`
  - `disputes`: `DisputeResource::collection($this->whenLoaded('disputes'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\CreditManagement\Http\Resources\DunningStrategyResource`**:
    - `id`: `$this->id`
    - `name`: `$this->name`
    - `description`: `$this->description`
    - `is_default`: `$this->is_default`
    - `is_active`: `$this->is_active`
    - `steps`: `DunningStepResource::collection($this->whenLoaded('steps'))`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\CreditManagement\Http\Resources\CaseInvoiceResource`**:
    - `id`: `$this->id`
    - `invoice_id`: `$this->invoice_id`
    - `invoice_number`: `$this->invoice_number`
    - `due_on`: `$this->due_on?->toDateString()`
    - `outstanding_amount`: `$this->outstanding_amount`
  - **Nested Resource `Modules\CreditManagement\Http\Resources\CaseActionResource`**:
    - `id`: `$this->id`
    - `case_id`: `$this->case_id`
    - `step_id`: `$this->step_id`
    - `action_type`: `$this->action_type`
    - `channel`: `$this->channel`
    - `performed_on`: `$this->performed_on->toDateString()`
    - `performed_by`: `$this->performed_by`
    - `fee_amount`: `$this->fee_amount`
    - `outcome`: `$this->outcome`
    - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\CreditManagement\Http\Resources\PromiseToPayResource`**:
    - `id`: `$this->id`
    - `case_id`: `$this->case_id`
    - `promised_amount`: `$this->promised_amount`
    - `promised_on`: `$this->promised_on->toDateString()`
    - `status`: `$this->status`
    - `paid_amount`: `$this->paid_amount`
    - `resolved_on`: `$this->resolved_on?->toDateString()`
    - `recorded_by`: `$this->recorded_by`
    - `notes`: `$this->notes`
    - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\CreditManagement\Http\Resources\DisputeResource`**:
    - `id`: `$this->id`
    - `customer_id`: `$this->customer_id`
    - `case_id`: `$this->case_id`
    - `invoice_id`: `$this->invoice_id`
    - `disputed_amount`: `$this->disputed_amount`
    - `reason_code`: `$this->reason_code`
    - `status`: `$this->status`
    - `opened_on`: `$this->opened_on->toDateString()`
    - `resolved_on`: `$this->resolved_on?->toDateString()`
    - `credited_amount`: `$this->credited_amount`
    - `description`: `$this->description`
    - `resolution_note`: `$this->resolution_note`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`
    - `customer_name`: `$this->customer_name ?? null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $case`
- **Eager Loading (`with`/`load`)**: `['invoices', 'strategy.steps', 'actions', 'promises', 'disputes']`
- **Service / Action Calls**: `$this->cases->refresh()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/credit-management/customers/{customerId}/exposure`

- **Route Name**: `api.v1.credit-management.customers.exposure`
- **Action**: `Modules\CreditManagement\Http\Controllers\ExposureController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management`

#### Parametri di Route e Query String
- **Route Params**: `customerId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->exposures->forCustomer($this->tenantId(), $customerId, Carbon::today())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', CreditScore::class`
- **Service / Action Calls**: `$this->exposures->forCustomer()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/credit-management/customers/{customerId}/limit-proposal`

- **Route Name**: `api.v1.credit-management.customers.limit-proposal`
- **Action**: `Modules\CreditManagement\Http\Controllers\ScoreController@proposal`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management`

#### Parametri di Route e Query String
- **Route Params**: `customerId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->scoring->proposeLimit($this->tenantId(), $customerId)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', CreditScore::class`
- **Service / Action Calls**: `$this->scoring->proposeLimit()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/credit-management/dashboard`

- **Route Name**: `api.v1.credit-management.dashboard`
- **Action**: `Modules\CreditManagement\Http\Controllers\DashboardController@summary`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $this->dashboard->summary($this->tenantId(), Carbon::today())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', CreditCollectionCase::class`
- **Service / Action Calls**: `$this->dashboard->summary()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/credit-management/disputes`

- **Route Name**: `api.v1.credit-management.disputes.index`
- **Action**: `Modules\CreditManagement\Http\Controllers\DisputeController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `status`: `['nullable', Rule::in(CreditDispute::Statuses)]`
  - `customer_id`: `['nullable', 'uuid']`
  - `case_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\CreditManagement\Http\Resources\DisputeResource`
  - `id`: `$this->id`
  - `customer_id`: `$this->customer_id`
  - `case_id`: `$this->case_id`
  - `invoice_id`: `$this->invoice_id`
  - `disputed_amount`: `$this->disputed_amount`
  - `reason_code`: `$this->reason_code`
  - `status`: `$this->status`
  - `opened_on`: `$this->opened_on->toDateString()`
  - `resolved_on`: `$this->resolved_on?->toDateString()`
  - `credited_amount`: `$this->credited_amount`
  - `description`: `$this->description`
  - `resolution_note`: `$this->resolution_note`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - `customer_name`: `$this->customer_name ?? null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', CreditDispute::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/credit-management/disputes`

- **Route Name**: `api.v1.credit-management.disputes.store`
- **Action**: `Modules\CreditManagement\Http\Controllers\DisputeController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CreditManagement\Http\Requests\DisputeRequest`
  - **Regole**:
    - `customer_id`: `['required', 'uuid', $this->ownRow('contacts')]`
    - `invoice_id`: `['nullable', 'uuid']`
    - `case_id`: `['nullable', 'uuid', $this->ownRow('credit_collection_cases')]`
    - `disputed_amount`: `['required', 'numeric', 'gt:0', 'max:999999999999']`
    - `reason_code`: `['required', Rule::in(CreditDispute::ReasonCodes)]`
    - `description`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\CreditManagement\Http\Resources\DisputeResource`
  - `id`: `$this->id`
  - `customer_id`: `$this->customer_id`
  - `case_id`: `$this->case_id`
  - `invoice_id`: `$this->invoice_id`
  - `disputed_amount`: `$this->disputed_amount`
  - `reason_code`: `$this->reason_code`
  - `status`: `$this->status`
  - `opened_on`: `$this->opened_on->toDateString()`
  - `resolved_on`: `$this->resolved_on?->toDateString()`
  - `credited_amount`: `$this->credited_amount`
  - `description`: `$this->description`
  - `resolution_note`: `$this->resolution_note`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - `customer_name`: `$this->customer_name ?? null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', CreditDispute::class`
- **Service / Action Calls**: `$this->disputes->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/credit-management/disputes/{id}`

- **Route Name**: `api.v1.credit-management.disputes.show`
- **Action**: `Modules\CreditManagement\Http\Controllers\DisputeController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\CreditManagement\Http\Resources\DisputeResource`
  - `id`: `$this->id`
  - `customer_id`: `$this->customer_id`
  - `case_id`: `$this->case_id`
  - `invoice_id`: `$this->invoice_id`
  - `disputed_amount`: `$this->disputed_amount`
  - `reason_code`: `$this->reason_code`
  - `status`: `$this->status`
  - `opened_on`: `$this->opened_on->toDateString()`
  - `resolved_on`: `$this->resolved_on?->toDateString()`
  - `credited_amount`: `$this->credited_amount`
  - `description`: `$this->description`
  - `resolution_note`: `$this->resolution_note`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - `customer_name`: `$this->customer_name ?? null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $dispute`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/credit-management/disputes/{id}/resolve`

- **Route Name**: `api.v1.credit-management.disputes.resolve`
- **Action**: `Modules\CreditManagement\Http\Controllers\DisputeController@resolve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CreditManagement\Http\Requests\ResolveDisputeRequest`
  - **Regole**:
    - `outcome`: `['required', Rule::in([CreditDispute::Upheld, CreditDispute::Rejected])]`
    - `credited_amount`: `['nullable', 'numeric', 'min:0', 'max:999999999999']`
    - `resolution_note`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\CreditManagement\Http\Resources\DisputeResource`
  - `id`: `$this->id`
  - `customer_id`: `$this->customer_id`
  - `case_id`: `$this->case_id`
  - `invoice_id`: `$this->invoice_id`
  - `disputed_amount`: `$this->disputed_amount`
  - `reason_code`: `$this->reason_code`
  - `status`: `$this->status`
  - `opened_on`: `$this->opened_on->toDateString()`
  - `resolved_on`: `$this->resolved_on?->toDateString()`
  - `credited_amount`: `$this->credited_amount`
  - `description`: `$this->description`
  - `resolution_note`: `$this->resolution_note`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - `customer_name`: `$this->customer_name ?? null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $dispute`
- **Service / Action Calls**: `$this->disputes->resolve()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/credit-management/disputes/{id}/review`

- **Route Name**: `api.v1.credit-management.disputes.review`
- **Action**: `Modules\CreditManagement\Http\Controllers\DisputeController@review`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\CreditManagement\Http\Resources\DisputeResource`
  - `id`: `$this->id`
  - `customer_id`: `$this->customer_id`
  - `case_id`: `$this->case_id`
  - `invoice_id`: `$this->invoice_id`
  - `disputed_amount`: `$this->disputed_amount`
  - `reason_code`: `$this->reason_code`
  - `status`: `$this->status`
  - `opened_on`: `$this->opened_on->toDateString()`
  - `resolved_on`: `$this->resolved_on?->toDateString()`
  - `credited_amount`: `$this->credited_amount`
  - `description`: `$this->description`
  - `resolution_note`: `$this->resolution_note`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - `customer_name`: `$this->customer_name ?? null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $dispute`
- **Service / Action Calls**: `$this->disputes->startReview()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/credit-management/dunning-strategies`

- **Route Name**: `api.v1.credit-management.dunning-strategies.index`
- **Action**: `Modules\CreditManagement\Http\Controllers\DunningStrategyController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\CreditManagement\Http\Resources\DunningStrategyResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `is_default`: `$this->is_default`
  - `is_active`: `$this->is_active`
  - `steps`: `DunningStepResource::collection($this->whenLoaded('steps'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\CreditManagement\Http\Resources\DunningStepResource`**:
    - `id`: `$this->id`
    - `step_order`: `$this->step_order`
    - `name`: `$this->name`
    - `days_after_due`: `$this->days_after_due`
    - `channel`: `$this->channel`
    - `template_key`: `$this->template_key`
    - `fee_amount`: `$this->fee_amount`
    - `escalates`: `$this->escalates`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', CreditDunningStrategy::class`
- **Eager Loading (`with`/`load`)**: `'steps'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/credit-management/dunning-strategies`

- **Route Name**: `api.v1.credit-management.dunning-strategies.store`
- **Action**: `Modules\CreditManagement\Http\Controllers\DunningStrategyController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CreditManagement\Http\Requests\DunningStrategyRequest`
  - **Regole**:
    - `__raw__`: `return $this->forMethod(['name' => ['required', 'string', 'max:120'], 'description' => ['nullable', 'string', 'max:2000'], 'is_default' => ['boolean'], 'is_active' => ['boolean'], 'steps' => ['required', 'array', 'min:1', 'max:20'], 'steps.*.name' => ['required', 'string', 'max:120'], 'steps.*.days_after_due' => ['required', 'integer', 'min:0', 'max:3650'], 'steps.*.channel' => ['required', Rule::in(CreditDunningStep::Channels)], 'steps.*.template_key' => ['nullable', 'string', 'max:120'], 'steps.*.fee_amount' => ['nullable', 'numeric', 'min:0', 'max:999999999'], 'steps.*.escalates' => ['boolean']]);`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\CreditManagement\Http\Resources\DunningStrategyResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `is_default`: `$this->is_default`
  - `is_active`: `$this->is_active`
  - `steps`: `DunningStepResource::collection($this->whenLoaded('steps'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\CreditManagement\Http\Resources\DunningStepResource`**:
    - `id`: `$this->id`
    - `step_order`: `$this->step_order`
    - `name`: `$this->name`
    - `days_after_due`: `$this->days_after_due`
    - `channel`: `$this->channel`
    - `template_key`: `$this->template_key`
    - `fee_amount`: `$this->fee_amount`
    - `escalates`: `$this->escalates`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', CreditDunningStrategy::class`
- **Service / Action Calls**: `$this->strategies->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/credit-management/dunning-strategies/{id}`

- **Route Name**: `api.v1.credit-management.dunning-strategies.show`
- **Action**: `Modules\CreditManagement\Http\Controllers\DunningStrategyController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\CreditManagement\Http\Resources\DunningStrategyResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `is_default`: `$this->is_default`
  - `is_active`: `$this->is_active`
  - `steps`: `DunningStepResource::collection($this->whenLoaded('steps'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\CreditManagement\Http\Resources\DunningStepResource`**:
    - `id`: `$this->id`
    - `step_order`: `$this->step_order`
    - `name`: `$this->name`
    - `days_after_due`: `$this->days_after_due`
    - `channel`: `$this->channel`
    - `template_key`: `$this->template_key`
    - `fee_amount`: `$this->fee_amount`
    - `escalates`: `$this->escalates`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $strategy`
- **Eager Loading (`with`/`load`)**: `'steps'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/credit-management/dunning-strategies/{id}`

- **Route Name**: `api.v1.credit-management.dunning-strategies.update`
- **Action**: `Modules\CreditManagement\Http\Controllers\DunningStrategyController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CreditManagement\Http\Requests\DunningStrategyRequest`
  - **Regole**:
    - `__raw__`: `return $this->forMethod(['name' => ['required', 'string', 'max:120'], 'description' => ['nullable', 'string', 'max:2000'], 'is_default' => ['boolean'], 'is_active' => ['boolean'], 'steps' => ['required', 'array', 'min:1', 'max:20'], 'steps.*.name' => ['required', 'string', 'max:120'], 'steps.*.days_after_due' => ['required', 'integer', 'min:0', 'max:3650'], 'steps.*.channel' => ['required', Rule::in(CreditDunningStep::Channels)], 'steps.*.template_key' => ['nullable', 'string', 'max:120'], 'steps.*.fee_amount' => ['nullable', 'numeric', 'min:0', 'max:999999999'], 'steps.*.escalates' => ['boolean']]);`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\CreditManagement\Http\Resources\DunningStrategyResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `is_default`: `$this->is_default`
  - `is_active`: `$this->is_active`
  - `steps`: `DunningStepResource::collection($this->whenLoaded('steps'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\CreditManagement\Http\Resources\DunningStepResource`**:
    - `id`: `$this->id`
    - `step_order`: `$this->step_order`
    - `name`: `$this->name`
    - `days_after_due`: `$this->days_after_due`
    - `channel`: `$this->channel`
    - `template_key`: `$this->template_key`
    - `fee_amount`: `$this->fee_amount`
    - `escalates`: `$this->escalates`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $strategy`
- **Service / Action Calls**: `$this->strategies->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/credit-management/dunning-strategies/{id}`

- **Route Name**: `api.v1.credit-management.dunning-strategies.destroy`
- **Action**: `Modules\CreditManagement\Http\Controllers\DunningStrategyController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $strategy`
- **Service / Action Calls**: `$this->strategies->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/credit-management/exposures`

- **Route Name**: `api.v1.credit-management.exposures.index`
- **Action**: `Modules\CreditManagement\Http\Controllers\ExposureController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `over_limit_only`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->exposures->listing($this->tenantId(), Carbon::today(), (bool) ($filters['over_limit_only'] ?? false))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', CreditScore::class`
- **Service / Action Calls**: `$this->exposures->listing()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/credit-management/insurance-covers`

- **Route Name**: `api.v1.credit-management.insurance-covers.index`
- **Action**: `Modules\CreditManagement\Http\Controllers\InsuranceController@covers`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `policy_id`: `['nullable', 'uuid']`
  - `customer_id`: `['nullable', 'uuid']`
  - `status`: `['nullable', Rule::in(CreditInsuranceCover::Statuses)]`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\CreditManagement\Http\Resources\InsuranceCoverResource`
  - `id`: `$this->id`
  - `policy_id`: `$this->policy_id`
  - `customer_id`: `$this->customer_id`
  - `insured_limit`: `$this->insured_limit`
  - `status`: `$this->status`
  - `granted_on`: `$this->granted_on?->toDateString()`
  - `expires_on`: `$this->expires_on?->toDateString()`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - `customer_name`: `$this->customer_name ?? null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', CreditInsuranceCover::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/credit-management/insurance-covers/{id}`

- **Route Name**: `api.v1.credit-management.insurance-covers.update`
- **Action**: `Modules\CreditManagement\Http\Controllers\InsuranceController@updateCover`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CreditManagement\Http\Requests\InsuranceCoverRequest`
  - **Regole**:
    - `__raw__`: `return $this->forMethod(['customer_id' => $this->isMethod('PUT') ? ['prohibited'] : ['required', 'uuid', $this->ownRow('contacts')], 'insured_limit' => ['required', 'numeric', 'gt:0', 'max:999999999999'], 'status' => ['nullable', Rule::in(CreditInsuranceCover::Statuses)], 'granted_on' => ['nullable', 'date_format:Y-m-d'], 'expires_on' => ['nullable', 'date_format:Y-m-d'], 'notes' => ['nullable', 'string', 'max:2000']]);`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\CreditManagement\Http\Resources\InsuranceCoverResource`
  - `id`: `$this->id`
  - `policy_id`: `$this->policy_id`
  - `customer_id`: `$this->customer_id`
  - `insured_limit`: `$this->insured_limit`
  - `status`: `$this->status`
  - `granted_on`: `$this->granted_on?->toDateString()`
  - `expires_on`: `$this->expires_on?->toDateString()`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - `customer_name`: `$this->customer_name ?? null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $cover`
- **Service / Action Calls**: `$this->insurance->updateCover()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/credit-management/insurance-covers/{id}`

- **Route Name**: `api.v1.credit-management.insurance-covers.destroy`
- **Action**: `Modules\CreditManagement\Http\Controllers\InsuranceController@destroyCover`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $cover`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/credit-management/insurance-policies`

- **Route Name**: `api.v1.credit-management.insurance-policies.index`
- **Action**: `Modules\CreditManagement\Http\Controllers\InsuranceController@policies`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `status`: `['nullable', Rule::in(CreditInsurancePolicy::Statuses)]`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\CreditManagement\Http\Resources\InsurancePolicyResource`
  - `id`: `$this->id`
  - `insurer`: `$this->insurer`
  - `policy_number`: `$this->policy_number`
  - `starts_on`: `$this->starts_on->toDateString()`
  - `ends_on`: `$this->ends_on->toDateString()`
  - `currency`: `$this->currency`
  - `coverage_percentage`: `$this->coverage_percentage`
  - `max_total_cover`: `$this->max_total_cover`
  - `status`: `$this->status`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - `granted_total`: `number_format((float) ($this->granted_total ?? 0), 2, '.', '')`
  - `is_in_force`: `$this->isInForceOn(Carbon::today())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', CreditInsurancePolicy::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/credit-management/insurance-policies`

- **Route Name**: `api.v1.credit-management.insurance-policies.store`
- **Action**: `Modules\CreditManagement\Http\Controllers\InsuranceController@storePolicy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CreditManagement\Http\Requests\InsurancePolicyRequest`
  - **Regole**:
    - `__raw__`: `return $this->forMethod(['insurer' => ['required', 'string', 'max:160'], 'policy_number' => ['required', 'string', 'max:80'], 'starts_on' => ['required', 'date_format:Y-m-d'], 'ends_on' => ['required', 'date_format:Y-m-d'], 'currency' => ['required', 'string', 'size:3'], 'coverage_percentage' => ['required', 'numeric', 'gt:0', 'max:100'], 'max_total_cover' => ['nullable', 'numeric', 'gt:0', 'max:999999999999'], 'status' => [Rule::in(CreditInsurancePolicy::Statuses)], 'notes' => ['nullable', 'string', 'max:2000']]);`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\CreditManagement\Http\Resources\InsurancePolicyResource`
  - `id`: `$this->id`
  - `insurer`: `$this->insurer`
  - `policy_number`: `$this->policy_number`
  - `starts_on`: `$this->starts_on->toDateString()`
  - `ends_on`: `$this->ends_on->toDateString()`
  - `currency`: `$this->currency`
  - `coverage_percentage`: `$this->coverage_percentage`
  - `max_total_cover`: `$this->max_total_cover`
  - `status`: `$this->status`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - `granted_total`: `number_format((float) ($this->granted_total ?? 0), 2, '.', '')`
  - `is_in_force`: `$this->isInForceOn(Carbon::today())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', CreditInsurancePolicy::class`
- **Service / Action Calls**: `$this->insurance->createPolicy()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/credit-management/insurance-policies/{id}`

- **Route Name**: `api.v1.credit-management.insurance-policies.show`
- **Action**: `Modules\CreditManagement\Http\Controllers\InsuranceController@showPolicy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\CreditManagement\Http\Resources\InsurancePolicyResource`
  - `id`: `$this->id`
  - `insurer`: `$this->insurer`
  - `policy_number`: `$this->policy_number`
  - `starts_on`: `$this->starts_on->toDateString()`
  - `ends_on`: `$this->ends_on->toDateString()`
  - `currency`: `$this->currency`
  - `coverage_percentage`: `$this->coverage_percentage`
  - `max_total_cover`: `$this->max_total_cover`
  - `status`: `$this->status`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - `granted_total`: `number_format((float) ($this->granted_total ?? 0), 2, '.', '')`
  - `is_in_force`: `$this->isInForceOn(Carbon::today())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $policy`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/credit-management/insurance-policies/{id}`

- **Route Name**: `api.v1.credit-management.insurance-policies.update`
- **Action**: `Modules\CreditManagement\Http\Controllers\InsuranceController@updatePolicy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CreditManagement\Http\Requests\InsurancePolicyRequest`
  - **Regole**:
    - `__raw__`: `return $this->forMethod(['insurer' => ['required', 'string', 'max:160'], 'policy_number' => ['required', 'string', 'max:80'], 'starts_on' => ['required', 'date_format:Y-m-d'], 'ends_on' => ['required', 'date_format:Y-m-d'], 'currency' => ['required', 'string', 'size:3'], 'coverage_percentage' => ['required', 'numeric', 'gt:0', 'max:100'], 'max_total_cover' => ['nullable', 'numeric', 'gt:0', 'max:999999999999'], 'status' => [Rule::in(CreditInsurancePolicy::Statuses)], 'notes' => ['nullable', 'string', 'max:2000']]);`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\CreditManagement\Http\Resources\InsurancePolicyResource`
  - `id`: `$this->id`
  - `insurer`: `$this->insurer`
  - `policy_number`: `$this->policy_number`
  - `starts_on`: `$this->starts_on->toDateString()`
  - `ends_on`: `$this->ends_on->toDateString()`
  - `currency`: `$this->currency`
  - `coverage_percentage`: `$this->coverage_percentage`
  - `max_total_cover`: `$this->max_total_cover`
  - `status`: `$this->status`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - `granted_total`: `number_format((float) ($this->granted_total ?? 0), 2, '.', '')`
  - `is_in_force`: `$this->isInForceOn(Carbon::today())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $policy`
- **Service / Action Calls**: `$this->insurance->updatePolicy()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/credit-management/insurance-policies/{id}`

- **Route Name**: `api.v1.credit-management.insurance-policies.destroy`
- **Action**: `Modules\CreditManagement\Http\Controllers\InsuranceController@destroyPolicy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $policy`
- **Service / Action Calls**: `$this->insurance->deletePolicy()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `POST /api/v1/credit-management/insurance-policies/{id}/covers`

- **Route Name**: `api.v1.credit-management.insurance-policies.covers.store`
- **Action**: `Modules\CreditManagement\Http\Controllers\InsuranceController@storeCover`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CreditManagement\Http\Requests\InsuranceCoverRequest`
  - **Regole**:
    - `__raw__`: `return $this->forMethod(['customer_id' => $this->isMethod('PUT') ? ['prohibited'] : ['required', 'uuid', $this->ownRow('contacts')], 'insured_limit' => ['required', 'numeric', 'gt:0', 'max:999999999999'], 'status' => ['nullable', Rule::in(CreditInsuranceCover::Statuses)], 'granted_on' => ['nullable', 'date_format:Y-m-d'], 'expires_on' => ['nullable', 'date_format:Y-m-d'], 'notes' => ['nullable', 'string', 'max:2000']]);`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\CreditManagement\Http\Resources\InsuranceCoverResource`
  - `id`: `$this->id`
  - `policy_id`: `$this->policy_id`
  - `customer_id`: `$this->customer_id`
  - `insured_limit`: `$this->insured_limit`
  - `status`: `$this->status`
  - `granted_on`: `$this->granted_on?->toDateString()`
  - `expires_on`: `$this->expires_on?->toDateString()`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - `customer_name`: `$this->customer_name ?? null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $policy`
- **Service / Action Calls**: `$this->insurance->createCover()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/credit-management/limit-requests`

- **Route Name**: `api.v1.credit-management.limit-requests.index`
- **Action**: `Modules\CreditManagement\Http\Controllers\LimitRequestController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `customer_id`: `['nullable', 'uuid']`
  - `status`: `['nullable', Rule::in(CreditLimitRequest::Statuses)]`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\CreditManagement\Http\Resources\LimitRequestResource`
  - `id`: `$this->id`
  - `customer_id`: `$this->customer_id`
  - `current_limit`: `$this->current_limit`
  - `requested_limit`: `$this->requested_limit`
  - `proposed_limit`: `$this->proposed_limit`
  - `approved_limit`: `$this->approved_limit`
  - `currency`: `$this->currency`
  - `status`: `$this->status`
  - `score_id`: `$this->score_id`
  - `reason`: `$this->reason`
  - `requested_by`: `$this->requested_by`
  - `decided_by`: `$this->decided_by`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `decision_note`: `$this->decision_note`
  - `valid_until`: `$this->valid_until?->toDateString()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - `customer_name`: `$this->customer_name ?? null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', CreditLimitRequest::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/credit-management/limit-requests`

- **Route Name**: `api.v1.credit-management.limit-requests.store`
- **Action**: `Modules\CreditManagement\Http\Controllers\LimitRequestController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CreditManagement\Http\Requests\LimitRequestRequest`
  - **Regole**:
    - `customer_id`: `['required', 'uuid', $this->ownRow('contacts')]`
    - `requested_limit`: `['nullable', 'numeric', 'min:0', 'max:999999999999']`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `reason`: `['nullable', 'string', 'max:2000']`
    - `valid_until`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:today']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\CreditManagement\Http\Resources\LimitRequestResource`
  - `id`: `$this->id`
  - `customer_id`: `$this->customer_id`
  - `current_limit`: `$this->current_limit`
  - `requested_limit`: `$this->requested_limit`
  - `proposed_limit`: `$this->proposed_limit`
  - `approved_limit`: `$this->approved_limit`
  - `currency`: `$this->currency`
  - `status`: `$this->status`
  - `score_id`: `$this->score_id`
  - `reason`: `$this->reason`
  - `requested_by`: `$this->requested_by`
  - `decided_by`: `$this->decided_by`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `decision_note`: `$this->decision_note`
  - `valid_until`: `$this->valid_until?->toDateString()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - `customer_name`: `$this->customer_name ?? null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', CreditLimitRequest::class`
- **Service / Action Calls**: `$this->requests->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/credit-management/limit-requests/{id}`

- **Route Name**: `api.v1.credit-management.limit-requests.show`
- **Action**: `Modules\CreditManagement\Http\Controllers\LimitRequestController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\CreditManagement\Http\Resources\LimitRequestResource`
  - `id`: `$this->id`
  - `customer_id`: `$this->customer_id`
  - `current_limit`: `$this->current_limit`
  - `requested_limit`: `$this->requested_limit`
  - `proposed_limit`: `$this->proposed_limit`
  - `approved_limit`: `$this->approved_limit`
  - `currency`: `$this->currency`
  - `status`: `$this->status`
  - `score_id`: `$this->score_id`
  - `reason`: `$this->reason`
  - `requested_by`: `$this->requested_by`
  - `decided_by`: `$this->decided_by`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `decision_note`: `$this->decision_note`
  - `valid_until`: `$this->valid_until?->toDateString()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - `customer_name`: `$this->customer_name ?? null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $limitRequest`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/credit-management/limit-requests/{id}/approve`

- **Route Name**: `api.v1.credit-management.limit-requests.approve`
- **Action**: `Modules\CreditManagement\Http\Controllers\LimitRequestController@approve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CreditManagement\Http\Requests\ApproveLimitRequestRequest`
  - **Regole**:
    - `approved_limit`: `['nullable', 'numeric', 'min:0', 'max:999999999999']`
    - `decision_note`: `['nullable', 'string', 'max:2000']`
    - `valid_until`: `['nullable', 'date_format:Y-m-d']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\CreditManagement\Http\Resources\LimitRequestResource`
  - `id`: `$this->id`
  - `customer_id`: `$this->customer_id`
  - `current_limit`: `$this->current_limit`
  - `requested_limit`: `$this->requested_limit`
  - `proposed_limit`: `$this->proposed_limit`
  - `approved_limit`: `$this->approved_limit`
  - `currency`: `$this->currency`
  - `status`: `$this->status`
  - `score_id`: `$this->score_id`
  - `reason`: `$this->reason`
  - `requested_by`: `$this->requested_by`
  - `decided_by`: `$this->decided_by`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `decision_note`: `$this->decision_note`
  - `valid_until`: `$this->valid_until?->toDateString()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - `customer_name`: `$this->customer_name ?? null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'approve', $limitRequest`
- **Service / Action Calls**: `$this->requests->approve()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/credit-management/limit-requests/{id}/cancel`

- **Route Name**: `api.v1.credit-management.limit-requests.cancel`
- **Action**: `Modules\CreditManagement\Http\Controllers\LimitRequestController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\CreditManagement\Http\Resources\LimitRequestResource`
  - `id`: `$this->id`
  - `customer_id`: `$this->customer_id`
  - `current_limit`: `$this->current_limit`
  - `requested_limit`: `$this->requested_limit`
  - `proposed_limit`: `$this->proposed_limit`
  - `approved_limit`: `$this->approved_limit`
  - `currency`: `$this->currency`
  - `status`: `$this->status`
  - `score_id`: `$this->score_id`
  - `reason`: `$this->reason`
  - `requested_by`: `$this->requested_by`
  - `decided_by`: `$this->decided_by`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `decision_note`: `$this->decision_note`
  - `valid_until`: `$this->valid_until?->toDateString()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - `customer_name`: `$this->customer_name ?? null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $limitRequest`
- **Service / Action Calls**: `$this->requests->cancel()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/credit-management/limit-requests/{id}/reject`

- **Route Name**: `api.v1.credit-management.limit-requests.reject`
- **Action**: `Modules\CreditManagement\Http\Controllers\LimitRequestController@reject`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CreditManagement\Http\Requests\RejectLimitRequestRequest`
  - **Regole**:
    - `decision_note`: `['required', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\CreditManagement\Http\Resources\LimitRequestResource`
  - `id`: `$this->id`
  - `customer_id`: `$this->customer_id`
  - `current_limit`: `$this->current_limit`
  - `requested_limit`: `$this->requested_limit`
  - `proposed_limit`: `$this->proposed_limit`
  - `approved_limit`: `$this->approved_limit`
  - `currency`: `$this->currency`
  - `status`: `$this->status`
  - `score_id`: `$this->score_id`
  - `reason`: `$this->reason`
  - `requested_by`: `$this->requested_by`
  - `decided_by`: `$this->decided_by`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `decision_note`: `$this->decision_note`
  - `valid_until`: `$this->valid_until?->toDateString()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - `customer_name`: `$this->customer_name ?? null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'approve', $limitRequest`
- **Service / Action Calls**: `$this->requests->reject()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/credit-management/promises`

- **Route Name**: `api.v1.credit-management.promises.index`
- **Action**: `Modules\CreditManagement\Http\Controllers\PromiseToPayController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `case_id`: `['nullable', 'uuid']`
  - `status`: `['nullable', Rule::in(CreditPromiseToPay::Statuses)]`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\CreditManagement\Http\Resources\PromiseToPayResource`
  - `id`: `$this->id`
  - `case_id`: `$this->case_id`
  - `promised_amount`: `$this->promised_amount`
  - `promised_on`: `$this->promised_on->toDateString()`
  - `status`: `$this->status`
  - `paid_amount`: `$this->paid_amount`
  - `resolved_on`: `$this->resolved_on?->toDateString()`
  - `recorded_by`: `$this->recorded_by`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', CreditPromiseToPay::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/credit-management/promises`

- **Route Name**: `api.v1.credit-management.promises.store`
- **Action**: `Modules\CreditManagement\Http\Controllers\PromiseToPayController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CreditManagement\Http\Requests\PromiseToPayRequest`
  - **Regole**:
    - `case_id`: `['required', 'uuid', $this->ownRow('credit_collection_cases')]`
    - `promised_amount`: `['required', 'numeric', 'gt:0', 'max:999999999999']`
    - `promised_on`: `['required', 'date_format:Y-m-d']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\CreditManagement\Http\Resources\PromiseToPayResource`
  - `id`: `$this->id`
  - `case_id`: `$this->case_id`
  - `promised_amount`: `$this->promised_amount`
  - `promised_on`: `$this->promised_on->toDateString()`
  - `status`: `$this->status`
  - `paid_amount`: `$this->paid_amount`
  - `resolved_on`: `$this->resolved_on?->toDateString()`
  - `recorded_by`: `$this->recorded_by`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', CreditPromiseToPay::class`; `'update', $case`
- **Service / Action Calls**: `$this->promises->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/credit-management/promises/mark-broken`

- **Route Name**: `api.v1.credit-management.promises.mark-broken`
- **Action**: `Modules\CreditManagement\Http\Controllers\PromiseToPayController@markBroken`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => ['marked' => $this->promises->markBroken($this->tenantId(), Carbon::today())]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', new CreditPromiseToPay(['tenant_id' => $this->tenantId(`
- **Service / Action Calls**: `$this->promises->markBroken()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/credit-management/promises/{id}/resolve`

- **Route Name**: `api.v1.credit-management.promises.resolve`
- **Action**: `Modules\CreditManagement\Http\Controllers\PromiseToPayController@resolve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CreditManagement\Http\Requests\ResolvePromiseRequest`
  - **Regole**:
    - `outcome`: `['required', Rule::in([CreditPromiseToPay::Kept, CreditPromiseToPay::Broken, CreditPromiseToPay::Cancelled])]`
    - `paid_amount`: `['nullable', 'numeric', 'min:0', 'max:999999999999']`
    - `resolved_on`: `['nullable', 'date_format:Y-m-d']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\CreditManagement\Http\Resources\PromiseToPayResource`
  - `id`: `$this->id`
  - `case_id`: `$this->case_id`
  - `promised_amount`: `$this->promised_amount`
  - `promised_on`: `$this->promised_on->toDateString()`
  - `status`: `$this->status`
  - `paid_amount`: `$this->paid_amount`
  - `resolved_on`: `$this->resolved_on?->toDateString()`
  - `recorded_by`: `$this->recorded_by`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $promise`
- **Service / Action Calls**: `$this->promises->resolve()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/credit-management/scorecard/bands`

- **Route Name**: `api.v1.credit-management.bands.index`
- **Action**: `Modules\CreditManagement\Http\Controllers\ScorecardController@bands`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\CreditManagement\Http\Resources\RatingBandResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `min_score`: `$this->min_score`
  - `max_score`: `$this->max_score`
  - `risk_level`: `$this->risk_level`
  - `limit_multiplier`: `$this->limit_multiplier`
  - `limit_ceiling`: `$this->limit_ceiling`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', CreditRatingBand::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/credit-management/scorecard/bands`

- **Route Name**: `api.v1.credit-management.bands.store`
- **Action**: `Modules\CreditManagement\Http\Controllers\ScorecardController@storeBand`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CreditManagement\Http\Requests\RatingBandRequest`
  - **Regole**:
    - `__raw__`: `return $this->forMethod(['code' => ['required', 'string', 'max:10'], 'name' => ['required', 'string', 'max:120'], 'min_score' => ['required', 'numeric', 'min:0', 'max:100'], 'max_score' => ['required', 'numeric', 'min:0', 'max:100', 'gte:min_score'], 'risk_level' => ['required', Rule::in(CreditRatingBand::RiskLevels)], 'limit_multiplier' => ['required', 'numeric', 'min:0', 'max:100'], 'limit_ceiling' => ['required', 'numeric', 'min:0', 'max:999999999999']]);`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\CreditManagement\Http\Resources\RatingBandResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `min_score`: `$this->min_score`
  - `max_score`: `$this->max_score`
  - `risk_level`: `$this->risk_level`
  - `limit_multiplier`: `$this->limit_multiplier`
  - `limit_ceiling`: `$this->limit_ceiling`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', CreditRatingBand::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `PUT /api/v1/credit-management/scorecard/bands/{id}`

- **Route Name**: `api.v1.credit-management.bands.update`
- **Action**: `Modules\CreditManagement\Http\Controllers\ScorecardController@updateBand`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CreditManagement\Http\Requests\RatingBandRequest`
  - **Regole**:
    - `__raw__`: `return $this->forMethod(['code' => ['required', 'string', 'max:10'], 'name' => ['required', 'string', 'max:120'], 'min_score' => ['required', 'numeric', 'min:0', 'max:100'], 'max_score' => ['required', 'numeric', 'min:0', 'max:100', 'gte:min_score'], 'risk_level' => ['required', Rule::in(CreditRatingBand::RiskLevels)], 'limit_multiplier' => ['required', 'numeric', 'min:0', 'max:100'], 'limit_ceiling' => ['required', 'numeric', 'min:0', 'max:999999999999']]);`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\CreditManagement\Http\Resources\RatingBandResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `min_score`: `$this->min_score`
  - `max_score`: `$this->max_score`
  - `risk_level`: `$this->risk_level`
  - `limit_multiplier`: `$this->limit_multiplier`
  - `limit_ceiling`: `$this->limit_ceiling`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $band`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/credit-management/scorecard/bands/{id}`

- **Route Name**: `api.v1.credit-management.bands.destroy`
- **Action**: `Modules\CreditManagement\Http\Controllers\ScorecardController@destroyBand`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $band`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `POST /api/v1/credit-management/scorecard/defaults`

- **Route Name**: `api.v1.credit-management.scorecard.defaults`
- **Action**: `Modules\CreditManagement\Http\Controllers\ScorecardController@defaults`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 201, 401, 403)
- **Inline Response**: `response()->json(['data' => $this->scoring->seedDefaults($this->tenantId())], Response::HTTP_CREATED)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', CreditScorecardFactor::class`
- **Service / Action Calls**: `$this->scoring->seedDefaults()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/credit-management/scorecard/factors`

- **Route Name**: `api.v1.credit-management.factors.index`
- **Action**: `Modules\CreditManagement\Http\Controllers\ScorecardController@factors`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\CreditManagement\Http\Resources\ScorecardFactorResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `source`: `$this->source`
  - `weight`: `$this->weight`
  - `is_active`: `$this->is_active`
  - `sort_order`: `$this->sort_order`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', CreditScorecardFactor::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/credit-management/scorecard/factors`

- **Route Name**: `api.v1.credit-management.factors.store`
- **Action**: `Modules\CreditManagement\Http\Controllers\ScorecardController@storeFactor`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CreditManagement\Http\Requests\ScorecardFactorRequest`
  - **Regole**:
    - `__raw__`: `$id = $this->route('id');
$tenantId = (string) app(TenantContext::class)->getTenantId();
return $this->forMethod(['code' => ['required', 'string', 'max:40', 'regex:/^[a-z][a-z0-9_]*$/', Rule::unique('credit_scorecard_factors', 'code')->where('tenant_id', $tenantId)->whereNull('deleted_at')->ignore($id)], 'name' => ['required', 'string', 'max:120'], 'source' => ['required', Rule::in(CreditScorecardFactor::Sources)], 'weight' => ['required', 'numeric', 'gt:0', 'max:100'], 'is_active' => ['boolean'], 'sort_order' => ['integer', 'min:0', 'max:65000']]);`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\CreditManagement\Http\Resources\ScorecardFactorResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `source`: `$this->source`
  - `weight`: `$this->weight`
  - `is_active`: `$this->is_active`
  - `sort_order`: `$this->sort_order`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', CreditScorecardFactor::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `PUT /api/v1/credit-management/scorecard/factors/{id}`

- **Route Name**: `api.v1.credit-management.factors.update`
- **Action**: `Modules\CreditManagement\Http\Controllers\ScorecardController@updateFactor`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CreditManagement\Http\Requests\ScorecardFactorRequest`
  - **Regole**:
    - `__raw__`: `$id = $this->route('id');
$tenantId = (string) app(TenantContext::class)->getTenantId();
return $this->forMethod(['code' => ['required', 'string', 'max:40', 'regex:/^[a-z][a-z0-9_]*$/', Rule::unique('credit_scorecard_factors', 'code')->where('tenant_id', $tenantId)->whereNull('deleted_at')->ignore($id)], 'name' => ['required', 'string', 'max:120'], 'source' => ['required', Rule::in(CreditScorecardFactor::Sources)], 'weight' => ['required', 'numeric', 'gt:0', 'max:100'], 'is_active' => ['boolean'], 'sort_order' => ['integer', 'min:0', 'max:65000']]);`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\CreditManagement\Http\Resources\ScorecardFactorResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `source`: `$this->source`
  - `weight`: `$this->weight`
  - `is_active`: `$this->is_active`
  - `sort_order`: `$this->sort_order`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $factor`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/credit-management/scorecard/factors/{id}`

- **Route Name**: `api.v1.credit-management.factors.destroy`
- **Action**: `Modules\CreditManagement\Http\Controllers\ScorecardController@destroyFactor`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $factor`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/credit-management/scores`

- **Route Name**: `api.v1.credit-management.scores.index`
- **Action**: `Modules\CreditManagement\Http\Controllers\ScoreController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `customer_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\CreditManagement\Http\Resources\ScoreResource`
  - `id`: `$this->id`
  - `customer_id`: `$this->customer_id`
  - `score`: `$this->score`
  - `rating_band_id`: `$this->rating_band_id`
  - `rating`: `$this->rating`
  - `risk_level`: `$this->risk_level`
  - `breakdown`: `$this->breakdown`
  - `scored_on`: `$this->scored_on->toDateString()`
  - `scored_by`: `$this->scored_by`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `customer_name`: `$this->customer_name ?? null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', CreditScore::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/credit-management/scores`

- **Route Name**: `api.v1.credit-management.scores.store`
- **Action**: `Modules\CreditManagement\Http\Controllers\ScoreController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CreditManagement\Http\Requests\ScoreRequest`
  - **Regole**:
    - `customer_id`: `['required', 'uuid', $this->ownRow('contacts')]`
    - `manual_inputs`: `['nullable', 'array']`
    - `manual_inputs.*`: `['numeric', 'min:0', 'max:100']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\CreditManagement\Http\Resources\ScoreResource`
  - `id`: `$this->id`
  - `customer_id`: `$this->customer_id`
  - `score`: `$this->score`
  - `rating_band_id`: `$this->rating_band_id`
  - `rating`: `$this->rating`
  - `risk_level`: `$this->risk_level`
  - `breakdown`: `$this->breakdown`
  - `scored_on`: `$this->scored_on->toDateString()`
  - `scored_by`: `$this->scored_by`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `customer_name`: `$this->customer_name ?? null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', CreditScore::class`
- **Service / Action Calls**: `$this->scoring->score()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/credit-management/scores/{id}`

- **Route Name**: `api.v1.credit-management.scores.show`
- **Action**: `Modules\CreditManagement\Http\Controllers\ScoreController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\CreditManagement\Http\Resources\ScoreResource`
  - `id`: `$this->id`
  - `customer_id`: `$this->customer_id`
  - `score`: `$this->score`
  - `rating_band_id`: `$this->rating_band_id`
  - `rating`: `$this->rating`
  - `risk_level`: `$this->risk_level`
  - `breakdown`: `$this->breakdown`
  - `scored_on`: `$this->scored_on->toDateString()`
  - `scored_by`: `$this->scored_by`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `customer_name`: `$this->customer_name ?? null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $score`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/credit-management/worklist`

- **Route Name**: `api.v1.credit-management.worklist`
- **Action**: `Modules\CreditManagement\Http\Controllers\DashboardController@worklist`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:credit-management`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `mine`: `['nullable', 'boolean']`
  - `collector_id`: `['nullable', 'uuid']`
  - `due_only`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->dashboard->worklist($this->tenantId(), Carbon::today(), $collector, (bool) ($filters['due_only'] ?? false))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', CreditCollectionCase::class`
- **Service / Action Calls**: `$this->dashboard->worklist()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

