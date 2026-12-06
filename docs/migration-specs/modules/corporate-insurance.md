# Modulo: CORPORATE INSURANCE

Totale endpoint: **41**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/corporate-insurance/claims` | `corporate-insurance.claims.index` | `Modules\CorporateInsurance\Http\Controllers\ClaimController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_insurance` |
| `POST` | `/api/v1/corporate-insurance/claims` | `corporate-insurance.claims.store` | `Modules\CorporateInsurance\Http\Controllers\ClaimController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_insurance` |
| `GET|HEAD` | `/api/v1/corporate-insurance/claims/{id}` | `corporate-insurance.claims.show` | `Modules\CorporateInsurance\Http\Controllers\ClaimController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_insurance` |
| `PUT` | `/api/v1/corporate-insurance/claims/{id}` | `corporate-insurance.claims.update` | `Modules\CorporateInsurance\Http\Controllers\ClaimController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_insurance` |
| `DELETE` | `/api/v1/corporate-insurance/claims/{id}` | `corporate-insurance.claims.destroy` | `Modules\CorporateInsurance\Http\Controllers\ClaimController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_insurance` |
| `POST` | `/api/v1/corporate-insurance/claims/{id}/appraisal` | `corporate-insurance.claims.appraisal` | `Modules\CorporateInsurance\Http\Controllers\ClaimController@appraise` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_insurance` |
| `POST` | `/api/v1/corporate-insurance/claims/{id}/approve` | `corporate-insurance.claims.approve` | `Modules\CorporateInsurance\Http\Controllers\ClaimController@approve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_insurance` |
| `POST` | `/api/v1/corporate-insurance/claims/{id}/attachments` | `corporate-insurance.claims.attachments.store` | `Modules\CorporateInsurance\Http\Controllers\ClaimController@upload` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_insurance` |
| `GET|HEAD` | `/api/v1/corporate-insurance/claims/{id}/attachments/{attachmentId}` | `corporate-insurance.claims.attachments.download` | `Modules\CorporateInsurance\Http\Controllers\ClaimController@download` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_insurance` |
| `DELETE` | `/api/v1/corporate-insurance/claims/{id}/attachments/{attachmentId}` | `corporate-insurance.claims.attachments.destroy` | `Modules\CorporateInsurance\Http\Controllers\ClaimController@removeAttachment` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_insurance` |
| `GET|HEAD` | `/api/v1/corporate-insurance/claims/{id}/costs` | `corporate-insurance.claims.costs.index` | `Modules\CorporateInsurance\Http\Controllers\ClaimController@costs` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_insurance` |
| `POST` | `/api/v1/corporate-insurance/claims/{id}/costs` | `corporate-insurance.claims.costs.store` | `Modules\CorporateInsurance\Http\Controllers\ClaimController@addCost` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_insurance` |
| `DELETE` | `/api/v1/corporate-insurance/claims/{id}/costs/{costId}` | `corporate-insurance.claims.costs.destroy` | `Modules\CorporateInsurance\Http\Controllers\ClaimController@removeCost` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_insurance` |
| `POST` | `/api/v1/corporate-insurance/claims/{id}/reject` | `corporate-insurance.claims.reject` | `Modules\CorporateInsurance\Http\Controllers\ClaimController@reject` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_insurance` |
| `POST` | `/api/v1/corporate-insurance/claims/{id}/settle-indemnity` | `corporate-insurance.claims.settle` | `Modules\CorporateInsurance\Http\Controllers\ClaimController@settle` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_insurance` |
| `GET|HEAD` | `/api/v1/corporate-insurance/claims/{id}/settlement-breakdown` | `corporate-insurance.claims.breakdown` | `Modules\CorporateInsurance\Http\Controllers\ClaimController@breakdown` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_insurance` |
| `GET|HEAD` | `/api/v1/corporate-insurance/dashboard` | `corporate-insurance.dashboard` | `Modules\CorporateInsurance\Http\Controllers\PolicyController@dashboard` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_insurance` |
| `POST` | `/api/v1/corporate-insurance/deferrals/post-accounting-entries` | `corporate-insurance.deferrals.post` | `Modules\CorporateInsurance\Http\Controllers\DeferralController@post` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_insurance` |
| `GET|HEAD` | `/api/v1/corporate-insurance/dictionaries` | `corporate-insurance.dictionaries` | `Modules\CorporateInsurance\Http\Controllers\DictionaryController@dictionaries` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_insurance` |
| `GET|HEAD` | `/api/v1/corporate-insurance/policies` | `corporate-insurance.policies.index` | `Modules\CorporateInsurance\Http\Controllers\PolicyController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_insurance` |
| `POST` | `/api/v1/corporate-insurance/policies` | `corporate-insurance.policies.store` | `Modules\CorporateInsurance\Http\Controllers\PolicyController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_insurance` |
| `GET|HEAD` | `/api/v1/corporate-insurance/policies/expiring-alerts` | `corporate-insurance.policies.expiring-alerts` | `Modules\CorporateInsurance\Http\Controllers\PolicyController@expiringAlerts` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_insurance` |
| `GET|HEAD` | `/api/v1/corporate-insurance/policies/uncovered-assets-gap` | `corporate-insurance.policies.uncovered-assets-gap` | `Modules\CorporateInsurance\Http\Controllers\CoverageController@gaps` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_insurance` |
| `GET|HEAD` | `/api/v1/corporate-insurance/policies/{id}` | `corporate-insurance.policies.show` | `Modules\CorporateInsurance\Http\Controllers\PolicyController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_insurance` |
| `PUT` | `/api/v1/corporate-insurance/policies/{id}` | `corporate-insurance.policies.update` | `Modules\CorporateInsurance\Http\Controllers\PolicyController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_insurance` |
| `DELETE` | `/api/v1/corporate-insurance/policies/{id}` | `corporate-insurance.policies.destroy` | `Modules\CorporateInsurance\Http\Controllers\PolicyController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_insurance` |
| `GET|HEAD` | `/api/v1/corporate-insurance/policies/{id}/assets` | `corporate-insurance.policies.assets.index` | `Modules\CorporateInsurance\Http\Controllers\CoverageController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_insurance` |
| `POST` | `/api/v1/corporate-insurance/policies/{id}/assets` | `corporate-insurance.policies.assets.attach` | `Modules\CorporateInsurance\Http\Controllers\CoverageController@attach` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_insurance` |
| `DELETE` | `/api/v1/corporate-insurance/policies/{id}/assets/{linkId}` | `corporate-insurance.policies.assets.detach` | `Modules\CorporateInsurance\Http\Controllers\CoverageController@detach` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_insurance` |
| `GET|HEAD` | `/api/v1/corporate-insurance/policies/{id}/deferrals` | `corporate-insurance.policies.deferrals.index` | `Modules\CorporateInsurance\Http\Controllers\DeferralController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_insurance` |
| `POST` | `/api/v1/corporate-insurance/policies/{id}/generate-deferral-schedule` | `corporate-insurance.policies.deferrals.generate` | `Modules\CorporateInsurance\Http\Controllers\DeferralController@generate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_insurance` |
| `GET|HEAD` | `/api/v1/corporate-insurance/premium-adjustments` | `corporate-insurance.premium-adjustments.index` | `Modules\CorporateInsurance\Http\Controllers\PremiumAdjustmentController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_insurance` |
| `POST` | `/api/v1/corporate-insurance/premium-adjustments` | `corporate-insurance.premium-adjustments.store` | `Modules\CorporateInsurance\Http\Controllers\PremiumAdjustmentController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_insurance` |
| `POST` | `/api/v1/corporate-insurance/premium-adjustments/extract-certified-data` | `corporate-insurance.premium-adjustments.extract` | `Modules\CorporateInsurance\Http\Controllers\PremiumAdjustmentController@extract` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_insurance` |
| `GET|HEAD` | `/api/v1/corporate-insurance/premium-adjustments/{id}` | `corporate-insurance.premium-adjustments.show` | `Modules\CorporateInsurance\Http\Controllers\PremiumAdjustmentController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_insurance` |
| `PUT` | `/api/v1/corporate-insurance/premium-adjustments/{id}` | `corporate-insurance.premium-adjustments.update` | `Modules\CorporateInsurance\Http\Controllers\PremiumAdjustmentController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_insurance` |
| `DELETE` | `/api/v1/corporate-insurance/premium-adjustments/{id}` | `corporate-insurance.premium-adjustments.destroy` | `Modules\CorporateInsurance\Http\Controllers\PremiumAdjustmentController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_insurance` |
| `POST` | `/api/v1/corporate-insurance/premium-adjustments/{id}/certify` | `corporate-insurance.premium-adjustments.certify` | `Modules\CorporateInsurance\Http\Controllers\PremiumAdjustmentController@certify` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_insurance` |
| `POST` | `/api/v1/corporate-insurance/premium-adjustments/{id}/post-accrual` | `corporate-insurance.premium-adjustments.post-accrual` | `Modules\CorporateInsurance\Http\Controllers\PremiumAdjustmentController@postAccrual` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_insurance` |
| `POST` | `/api/v1/corporate-insurance/premium-adjustments/{id}/settle` | `corporate-insurance.premium-adjustments.settle` | `Modules\CorporateInsurance\Http\Controllers\PremiumAdjustmentController@settle` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_insurance` |
| `POST` | `/api/v1/corporate-insurance/premium-adjustments/{id}/submit` | `corporate-insurance.premium-adjustments.submit` | `Modules\CorporateInsurance\Http\Controllers\PremiumAdjustmentController@submit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_insurance` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/corporate-insurance/claims`

- **Route Name**: `corporate-insurance.claims.index`
- **Action**: `Modules\CorporateInsurance\Http\Controllers\ClaimController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_insurance`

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

### `POST /api/v1/corporate-insurance/claims`

- **Route Name**: `corporate-insurance.claims.store`
- **Action**: `Modules\CorporateInsurance\Http\Controllers\ClaimController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_insurance`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CorporateInsurance\Http\Requests\SaveClaimRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `policy_id`: `[$this->isCreate() ? 'required' : 'prohibited', 'uuid', $this->inTenant('corporate_policies')]`
    - `direction`: `[$this->isCreate() ? 'required' : 'prohibited', Rule::enum(ClaimDirection::class)]`
    - `claim_number`: `['nullable', 'string', 'max:80']`
    - `asset_type`: `['nullable', 'required_with:asset_id', Rule::enum(CoveredAssetType::class)]`
    - `asset_id`: `['nullable', 'required_with:asset_type', 'uuid']`
    - `event_date`: `[$required, 'date', 'before_or_equal:today']`
    - `notified_at`: `['nullable', 'date', 'after_or_equal:event_date', 'before_or_equal:today']`
    - `description`: `[$required, 'string', 'max:4000']`
    - `location`: `['nullable', 'string', 'max:200']`
    - `authority_report`: `['nullable', 'array']`
    - `authority_report.authority`: `['nullable', 'string', 'max:160']`
    - `authority_report.number`: `['nullable', 'string', 'max:80']`
    - `authority_report.date`: `['nullable', 'date']`
    - `currency`: `['nullable', 'string', Rule::in(['CHF', 'EUR'])]`
    - `initial_damage_estimate`: `[$required, 'numeric', 'min:0', 'max:1000000000']`
    - `cost_center_id`: `['nullable', 'uuid', $this->inTenant('cost_centers')]`
    - `repair_order_reference`: `['nullable', 'string', 'max:80']`
    - `loss_adjuster_name`: `['nullable', 'string', 'max:160']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\CorporateInsurance\Http\Resources\ClaimResource`
  - `id`: `$this->id`
  - `policy_id`: `$this->policy_id`
  - `claim_number`: `$this->claim_number`
  - `dossier_code`: `$this->dossier_code`
  - `direction`: `$this->direction->value`
  - `status`: `$this->status->value`
  - `asset_type`: `$this->asset_type?->value`
  - `asset_id`: `$this->asset_id`
  - `asset_label`: `$this->asset_label`
  - `event_date`: `$this->event_date->toDateString()`
  - `notified_at`: `$this->notified_at?->toDateString()`
  - `description`: `$this->description`
  - `location`: `$this->location`
  - `authority_report`: `$this->authority_report ?? []`
  - `attachments`: `array_map(static fn(array $item): array => array_diff_key($item, ['path' => 1]), $this->attachments ?? [])`
  - `currency`: `$this->currency`
  - `initial_damage_estimate`: `(float) $this->initial_damage_estimate`
  - `cost_center_id`: `$this->cost_center_id`
  - `repair_order_reference`: `$this->repair_order_reference`
  - `appraisal_recognized_amount`: `$this->appraisal_recognized_amount === null ? null : (float) $this->appraisal_recognized_amount`
  - `appraisal_date`: `$this->appraisal_date?->toDateString()`
  - `loss_adjuster_name`: `$this->loss_adjuster_name`
  - `deductible_applied`: `(float) $this->deductible_applied`
  - `uncovered_applied`: `(float) $this->uncovered_applied`
  - `net_indemnity_expected`: `(float) $this->net_indemnity_expected`
  - `indemnity_collected`: `(float) $this->indemnity_collected`
  - `indemnity_outstanding`: `(float) $outstanding`
  - `repair_cost_total`: `(float) ($this->repair_cost_total ?? 0)`
  - `appraisal_fee_total`: `(float) ($this->appraisal_fee_total ?? 0)`
  - `receivable_journal_entry_id`: `$this->receivable_journal_entry_id`
  - `approved_at`: `$this->approved_at?->toDateString()`
  - `closed_at`: `$this->closed_at?->toDateString()`
  - `rejection_reason`: `$this->rejection_reason`
  - `policy`: `$this->whenLoaded('policy', fn(): array => ['id' => (string) $this->policy->id, 'policy_number' => $this->policy->policy_number, 'insurer_name' => $this->policy->insurer_name, 'category' => $this->policy->category->value])`
  - `costs`: `ClaimCostResource::collection($this->whenLoaded('costs'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\CorporateInsurance\Http\Resources\ClaimCostResource`**:
    - `id`: `$this->id`
    - `claim_id`: `$this->claim_id`
    - `cost_type`: `$this->cost_type->value`
    - `description`: `$this->description`
    - `cost_date`: `$this->cost_date->toDateString()`
    - `amount`: `(float) $this->amount`
    - `supplier_id`: `$this->supplier_id`
    - `cost_center_id`: `$this->cost_center_id`
    - `document_reference`: `$this->document_reference`
    - `journal_entry_id`: `$this->journal_entry_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/corporate-insurance/claims/{id}`

- **Route Name**: `corporate-insurance.claims.show`
- **Action**: `Modules\CorporateInsurance\Http\Controllers\ClaimController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_insurance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\CorporateInsurance\Http\Resources\ClaimResource`
  - `id`: `$this->id`
  - `policy_id`: `$this->policy_id`
  - `claim_number`: `$this->claim_number`
  - `dossier_code`: `$this->dossier_code`
  - `direction`: `$this->direction->value`
  - `status`: `$this->status->value`
  - `asset_type`: `$this->asset_type?->value`
  - `asset_id`: `$this->asset_id`
  - `asset_label`: `$this->asset_label`
  - `event_date`: `$this->event_date->toDateString()`
  - `notified_at`: `$this->notified_at?->toDateString()`
  - `description`: `$this->description`
  - `location`: `$this->location`
  - `authority_report`: `$this->authority_report ?? []`
  - `attachments`: `array_map(static fn(array $item): array => array_diff_key($item, ['path' => 1]), $this->attachments ?? [])`
  - `currency`: `$this->currency`
  - `initial_damage_estimate`: `(float) $this->initial_damage_estimate`
  - `cost_center_id`: `$this->cost_center_id`
  - `repair_order_reference`: `$this->repair_order_reference`
  - `appraisal_recognized_amount`: `$this->appraisal_recognized_amount === null ? null : (float) $this->appraisal_recognized_amount`
  - `appraisal_date`: `$this->appraisal_date?->toDateString()`
  - `loss_adjuster_name`: `$this->loss_adjuster_name`
  - `deductible_applied`: `(float) $this->deductible_applied`
  - `uncovered_applied`: `(float) $this->uncovered_applied`
  - `net_indemnity_expected`: `(float) $this->net_indemnity_expected`
  - `indemnity_collected`: `(float) $this->indemnity_collected`
  - `indemnity_outstanding`: `(float) $outstanding`
  - `repair_cost_total`: `(float) ($this->repair_cost_total ?? 0)`
  - `appraisal_fee_total`: `(float) ($this->appraisal_fee_total ?? 0)`
  - `receivable_journal_entry_id`: `$this->receivable_journal_entry_id`
  - `approved_at`: `$this->approved_at?->toDateString()`
  - `closed_at`: `$this->closed_at?->toDateString()`
  - `rejection_reason`: `$this->rejection_reason`
  - `policy`: `$this->whenLoaded('policy', fn(): array => ['id' => (string) $this->policy->id, 'policy_number' => $this->policy->policy_number, 'insurer_name' => $this->policy->insurer_name, 'category' => $this->policy->category->value])`
  - `costs`: `ClaimCostResource::collection($this->whenLoaded('costs'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\CorporateInsurance\Http\Resources\ClaimCostResource`**:
    - `id`: `$this->id`
    - `claim_id`: `$this->claim_id`
    - `cost_type`: `$this->cost_type->value`
    - `description`: `$this->description`
    - `cost_date`: `$this->cost_date->toDateString()`
    - `amount`: `(float) $this->amount`
    - `supplier_id`: `$this->supplier_id`
    - `cost_center_id`: `$this->cost_center_id`
    - `document_reference`: `$this->document_reference`
    - `journal_entry_id`: `$this->journal_entry_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/corporate-insurance/claims/{id}`

- **Route Name**: `corporate-insurance.claims.update`
- **Action**: `Modules\CorporateInsurance\Http\Controllers\ClaimController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_insurance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CorporateInsurance\Http\Requests\SaveClaimRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `policy_id`: `[$this->isCreate() ? 'required' : 'prohibited', 'uuid', $this->inTenant('corporate_policies')]`
    - `direction`: `[$this->isCreate() ? 'required' : 'prohibited', Rule::enum(ClaimDirection::class)]`
    - `claim_number`: `['nullable', 'string', 'max:80']`
    - `asset_type`: `['nullable', 'required_with:asset_id', Rule::enum(CoveredAssetType::class)]`
    - `asset_id`: `['nullable', 'required_with:asset_type', 'uuid']`
    - `event_date`: `[$required, 'date', 'before_or_equal:today']`
    - `notified_at`: `['nullable', 'date', 'after_or_equal:event_date', 'before_or_equal:today']`
    - `description`: `[$required, 'string', 'max:4000']`
    - `location`: `['nullable', 'string', 'max:200']`
    - `authority_report`: `['nullable', 'array']`
    - `authority_report.authority`: `['nullable', 'string', 'max:160']`
    - `authority_report.number`: `['nullable', 'string', 'max:80']`
    - `authority_report.date`: `['nullable', 'date']`
    - `currency`: `['nullable', 'string', Rule::in(['CHF', 'EUR'])]`
    - `initial_damage_estimate`: `[$required, 'numeric', 'min:0', 'max:1000000000']`
    - `cost_center_id`: `['nullable', 'uuid', $this->inTenant('cost_centers')]`
    - `repair_order_reference`: `['nullable', 'string', 'max:80']`
    - `loss_adjuster_name`: `['nullable', 'string', 'max:160']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\CorporateInsurance\Http\Resources\ClaimResource`
  - `id`: `$this->id`
  - `policy_id`: `$this->policy_id`
  - `claim_number`: `$this->claim_number`
  - `dossier_code`: `$this->dossier_code`
  - `direction`: `$this->direction->value`
  - `status`: `$this->status->value`
  - `asset_type`: `$this->asset_type?->value`
  - `asset_id`: `$this->asset_id`
  - `asset_label`: `$this->asset_label`
  - `event_date`: `$this->event_date->toDateString()`
  - `notified_at`: `$this->notified_at?->toDateString()`
  - `description`: `$this->description`
  - `location`: `$this->location`
  - `authority_report`: `$this->authority_report ?? []`
  - `attachments`: `array_map(static fn(array $item): array => array_diff_key($item, ['path' => 1]), $this->attachments ?? [])`
  - `currency`: `$this->currency`
  - `initial_damage_estimate`: `(float) $this->initial_damage_estimate`
  - `cost_center_id`: `$this->cost_center_id`
  - `repair_order_reference`: `$this->repair_order_reference`
  - `appraisal_recognized_amount`: `$this->appraisal_recognized_amount === null ? null : (float) $this->appraisal_recognized_amount`
  - `appraisal_date`: `$this->appraisal_date?->toDateString()`
  - `loss_adjuster_name`: `$this->loss_adjuster_name`
  - `deductible_applied`: `(float) $this->deductible_applied`
  - `uncovered_applied`: `(float) $this->uncovered_applied`
  - `net_indemnity_expected`: `(float) $this->net_indemnity_expected`
  - `indemnity_collected`: `(float) $this->indemnity_collected`
  - `indemnity_outstanding`: `(float) $outstanding`
  - `repair_cost_total`: `(float) ($this->repair_cost_total ?? 0)`
  - `appraisal_fee_total`: `(float) ($this->appraisal_fee_total ?? 0)`
  - `receivable_journal_entry_id`: `$this->receivable_journal_entry_id`
  - `approved_at`: `$this->approved_at?->toDateString()`
  - `closed_at`: `$this->closed_at?->toDateString()`
  - `rejection_reason`: `$this->rejection_reason`
  - `policy`: `$this->whenLoaded('policy', fn(): array => ['id' => (string) $this->policy->id, 'policy_number' => $this->policy->policy_number, 'insurer_name' => $this->policy->insurer_name, 'category' => $this->policy->category->value])`
  - `costs`: `ClaimCostResource::collection($this->whenLoaded('costs'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\CorporateInsurance\Http\Resources\ClaimCostResource`**:
    - `id`: `$this->id`
    - `claim_id`: `$this->claim_id`
    - `cost_type`: `$this->cost_type->value`
    - `description`: `$this->description`
    - `cost_date`: `$this->cost_date->toDateString()`
    - `amount`: `(float) $this->amount`
    - `supplier_id`: `$this->supplier_id`
    - `cost_center_id`: `$this->cost_center_id`
    - `document_reference`: `$this->document_reference`
    - `journal_entry_id`: `$this->journal_entry_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/corporate-insurance/claims/{id}`

- **Route Name**: `corporate-insurance.claims.destroy`
- **Action**: `Modules\CorporateInsurance\Http\Controllers\ClaimController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_insurance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('claim_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/corporate-insurance/claims/{id}/appraisal`

- **Route Name**: `corporate-insurance.claims.appraisal`
- **Action**: `Modules\CorporateInsurance\Http\Controllers\ClaimController@appraise`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_insurance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CorporateInsurance\Http\Requests\AppraiseClaimRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `recognized_amount`: `['required', 'numeric', 'min:0', 'max:1000000000']`
    - `appraisal_date`: `['nullable', 'date', 'before_or_equal:today']`
    - `loss_adjuster_name`: `['nullable', 'string', 'max:160']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\CorporateInsurance\Http\Resources\ClaimResource`
  - `id`: `$this->id`
  - `policy_id`: `$this->policy_id`
  - `claim_number`: `$this->claim_number`
  - `dossier_code`: `$this->dossier_code`
  - `direction`: `$this->direction->value`
  - `status`: `$this->status->value`
  - `asset_type`: `$this->asset_type?->value`
  - `asset_id`: `$this->asset_id`
  - `asset_label`: `$this->asset_label`
  - `event_date`: `$this->event_date->toDateString()`
  - `notified_at`: `$this->notified_at?->toDateString()`
  - `description`: `$this->description`
  - `location`: `$this->location`
  - `authority_report`: `$this->authority_report ?? []`
  - `attachments`: `array_map(static fn(array $item): array => array_diff_key($item, ['path' => 1]), $this->attachments ?? [])`
  - `currency`: `$this->currency`
  - `initial_damage_estimate`: `(float) $this->initial_damage_estimate`
  - `cost_center_id`: `$this->cost_center_id`
  - `repair_order_reference`: `$this->repair_order_reference`
  - `appraisal_recognized_amount`: `$this->appraisal_recognized_amount === null ? null : (float) $this->appraisal_recognized_amount`
  - `appraisal_date`: `$this->appraisal_date?->toDateString()`
  - `loss_adjuster_name`: `$this->loss_adjuster_name`
  - `deductible_applied`: `(float) $this->deductible_applied`
  - `uncovered_applied`: `(float) $this->uncovered_applied`
  - `net_indemnity_expected`: `(float) $this->net_indemnity_expected`
  - `indemnity_collected`: `(float) $this->indemnity_collected`
  - `indemnity_outstanding`: `(float) $outstanding`
  - `repair_cost_total`: `(float) ($this->repair_cost_total ?? 0)`
  - `appraisal_fee_total`: `(float) ($this->appraisal_fee_total ?? 0)`
  - `receivable_journal_entry_id`: `$this->receivable_journal_entry_id`
  - `approved_at`: `$this->approved_at?->toDateString()`
  - `closed_at`: `$this->closed_at?->toDateString()`
  - `rejection_reason`: `$this->rejection_reason`
  - `policy`: `$this->whenLoaded('policy', fn(): array => ['id' => (string) $this->policy->id, 'policy_number' => $this->policy->policy_number, 'insurer_name' => $this->policy->insurer_name, 'category' => $this->policy->category->value])`
  - `costs`: `ClaimCostResource::collection($this->whenLoaded('costs'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\CorporateInsurance\Http\Resources\ClaimCostResource`**:
    - `id`: `$this->id`
    - `claim_id`: `$this->claim_id`
    - `cost_type`: `$this->cost_type->value`
    - `description`: `$this->description`
    - `cost_date`: `$this->cost_date->toDateString()`
    - `amount`: `(float) $this->amount`
    - `supplier_id`: `$this->supplier_id`
    - `cost_center_id`: `$this->cost_center_id`
    - `document_reference`: `$this->document_reference`
    - `journal_entry_id`: `$this->journal_entry_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/corporate-insurance/claims/{id}/approve`

- **Route Name**: `corporate-insurance.claims.approve`
- **Action**: `Modules\CorporateInsurance\Http\Controllers\ClaimController@approve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_insurance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CorporateInsurance\Http\Requests\ClaimDecisionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `approved_on`: `['nullable', 'date', 'before_or_equal:today']`
    - `rejection_reason`: `[$this->routeIs('corporate-insurance.claims.reject') ? 'required' : 'nullable', 'string', 'max:255']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\CorporateInsurance\Http\Resources\ClaimResource`
  - `id`: `$this->id`
  - `policy_id`: `$this->policy_id`
  - `claim_number`: `$this->claim_number`
  - `dossier_code`: `$this->dossier_code`
  - `direction`: `$this->direction->value`
  - `status`: `$this->status->value`
  - `asset_type`: `$this->asset_type?->value`
  - `asset_id`: `$this->asset_id`
  - `asset_label`: `$this->asset_label`
  - `event_date`: `$this->event_date->toDateString()`
  - `notified_at`: `$this->notified_at?->toDateString()`
  - `description`: `$this->description`
  - `location`: `$this->location`
  - `authority_report`: `$this->authority_report ?? []`
  - `attachments`: `array_map(static fn(array $item): array => array_diff_key($item, ['path' => 1]), $this->attachments ?? [])`
  - `currency`: `$this->currency`
  - `initial_damage_estimate`: `(float) $this->initial_damage_estimate`
  - `cost_center_id`: `$this->cost_center_id`
  - `repair_order_reference`: `$this->repair_order_reference`
  - `appraisal_recognized_amount`: `$this->appraisal_recognized_amount === null ? null : (float) $this->appraisal_recognized_amount`
  - `appraisal_date`: `$this->appraisal_date?->toDateString()`
  - `loss_adjuster_name`: `$this->loss_adjuster_name`
  - `deductible_applied`: `(float) $this->deductible_applied`
  - `uncovered_applied`: `(float) $this->uncovered_applied`
  - `net_indemnity_expected`: `(float) $this->net_indemnity_expected`
  - `indemnity_collected`: `(float) $this->indemnity_collected`
  - `indemnity_outstanding`: `(float) $outstanding`
  - `repair_cost_total`: `(float) ($this->repair_cost_total ?? 0)`
  - `appraisal_fee_total`: `(float) ($this->appraisal_fee_total ?? 0)`
  - `receivable_journal_entry_id`: `$this->receivable_journal_entry_id`
  - `approved_at`: `$this->approved_at?->toDateString()`
  - `closed_at`: `$this->closed_at?->toDateString()`
  - `rejection_reason`: `$this->rejection_reason`
  - `policy`: `$this->whenLoaded('policy', fn(): array => ['id' => (string) $this->policy->id, 'policy_number' => $this->policy->policy_number, 'insurer_name' => $this->policy->insurer_name, 'category' => $this->policy->category->value])`
  - `costs`: `ClaimCostResource::collection($this->whenLoaded('costs'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\CorporateInsurance\Http\Resources\ClaimCostResource`**:
    - `id`: `$this->id`
    - `claim_id`: `$this->claim_id`
    - `cost_type`: `$this->cost_type->value`
    - `description`: `$this->description`
    - `cost_date`: `$this->cost_date->toDateString()`
    - `amount`: `(float) $this->amount`
    - `supplier_id`: `$this->supplier_id`
    - `cost_center_id`: `$this->cost_center_id`
    - `document_reference`: `$this->document_reference`
    - `journal_entry_id`: `$this->journal_entry_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/corporate-insurance/claims/{id}/attachments`

- **Route Name**: `corporate-insurance.claims.attachments.store`
- **Action**: `Modules\CorporateInsurance\Http\Controllers\ClaimController@upload`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_insurance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CorporateInsurance\Http\Requests\UploadClaimAttachmentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `file`: `['required', 'file', 'max:' . (int) config('corporate_insurance.claim_attachment_max_kb'), 'mimes:jpg,jpeg,png,webp,heic,pdf,doc,docx,xls,xlsx,csv,txt']`
    - `kind`: `['required', 'string', Rule::in((array) config('corporate_insurance.claim_attachment_kinds'))]`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **Inline Response**: `createdResponse(array_diff_key($meta, ['path' => 1]), $this->message('attachment_saved'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/corporate-insurance/claims/{id}/attachments/{attachmentId}`

- **Route Name**: `corporate-insurance.claims.attachments.download`
- **Action**: `Modules\CorporateInsurance\Http\Controllers\ClaimController@download`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_insurance`

#### Parametri di Route e Query String
- **Route Params**: `id`, `attachmentId`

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

### `DELETE /api/v1/corporate-insurance/claims/{id}/attachments/{attachmentId}`

- **Route Name**: `corporate-insurance.claims.attachments.destroy`
- **Action**: `Modules\CorporateInsurance\Http\Controllers\ClaimController@removeAttachment`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_insurance`

#### Parametri di Route e Query String
- **Route Params**: `id`, `attachmentId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('attachment_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/corporate-insurance/claims/{id}/costs`

- **Route Name**: `corporate-insurance.claims.costs.index`
- **Action**: `Modules\CorporateInsurance\Http\Controllers\ClaimController@costs`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_insurance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\CorporateInsurance\Http\Resources\ClaimCostResource`
  - `id`: `$this->id`
  - `claim_id`: `$this->claim_id`
  - `cost_type`: `$this->cost_type->value`
  - `description`: `$this->description`
  - `cost_date`: `$this->cost_date->toDateString()`
  - `amount`: `(float) $this->amount`
  - `supplier_id`: `$this->supplier_id`
  - `cost_center_id`: `$this->cost_center_id`
  - `document_reference`: `$this->document_reference`
  - `journal_entry_id`: `$this->journal_entry_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/corporate-insurance/claims/{id}/costs`

- **Route Name**: `corporate-insurance.claims.costs.store`
- **Action**: `Modules\CorporateInsurance\Http\Controllers\ClaimController@addCost`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_insurance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CorporateInsurance\Http\Requests\SaveClaimCostRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `cost_type`: `['required', Rule::enum(ClaimCostType::class)->except(ClaimCostType::SettlementReceipt)]`
    - `description`: `['required', 'string', 'max:255']`
    - `cost_date`: `['required', 'date']`
    - `amount`: `['required', 'numeric', 'gt:0', 'max:1000000000']`
    - `supplier_id`: `['nullable', 'uuid', $this->inTenant('contacts')]`
    - `cost_center_id`: `['nullable', 'uuid', $this->inTenant('cost_centers')]`
    - `document_reference`: `['nullable', 'string', 'max:80']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\CorporateInsurance\Http\Resources\ClaimCostResource`
  - `id`: `$this->id`
  - `claim_id`: `$this->claim_id`
  - `cost_type`: `$this->cost_type->value`
  - `description`: `$this->description`
  - `cost_date`: `$this->cost_date->toDateString()`
  - `amount`: `(float) $this->amount`
  - `supplier_id`: `$this->supplier_id`
  - `cost_center_id`: `$this->cost_center_id`
  - `document_reference`: `$this->document_reference`
  - `journal_entry_id`: `$this->journal_entry_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `DELETE /api/v1/corporate-insurance/claims/{id}/costs/{costId}`

- **Route Name**: `corporate-insurance.claims.costs.destroy`
- **Action**: `Modules\CorporateInsurance\Http\Controllers\ClaimController@removeCost`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_insurance`

#### Parametri di Route e Query String
- **Route Params**: `id`, `costId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('cost_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/corporate-insurance/claims/{id}/reject`

- **Route Name**: `corporate-insurance.claims.reject`
- **Action**: `Modules\CorporateInsurance\Http\Controllers\ClaimController@reject`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_insurance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CorporateInsurance\Http\Requests\ClaimDecisionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `approved_on`: `['nullable', 'date', 'before_or_equal:today']`
    - `rejection_reason`: `[$this->routeIs('corporate-insurance.claims.reject') ? 'required' : 'nullable', 'string', 'max:255']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\CorporateInsurance\Http\Resources\ClaimResource`
  - `id`: `$this->id`
  - `policy_id`: `$this->policy_id`
  - `claim_number`: `$this->claim_number`
  - `dossier_code`: `$this->dossier_code`
  - `direction`: `$this->direction->value`
  - `status`: `$this->status->value`
  - `asset_type`: `$this->asset_type?->value`
  - `asset_id`: `$this->asset_id`
  - `asset_label`: `$this->asset_label`
  - `event_date`: `$this->event_date->toDateString()`
  - `notified_at`: `$this->notified_at?->toDateString()`
  - `description`: `$this->description`
  - `location`: `$this->location`
  - `authority_report`: `$this->authority_report ?? []`
  - `attachments`: `array_map(static fn(array $item): array => array_diff_key($item, ['path' => 1]), $this->attachments ?? [])`
  - `currency`: `$this->currency`
  - `initial_damage_estimate`: `(float) $this->initial_damage_estimate`
  - `cost_center_id`: `$this->cost_center_id`
  - `repair_order_reference`: `$this->repair_order_reference`
  - `appraisal_recognized_amount`: `$this->appraisal_recognized_amount === null ? null : (float) $this->appraisal_recognized_amount`
  - `appraisal_date`: `$this->appraisal_date?->toDateString()`
  - `loss_adjuster_name`: `$this->loss_adjuster_name`
  - `deductible_applied`: `(float) $this->deductible_applied`
  - `uncovered_applied`: `(float) $this->uncovered_applied`
  - `net_indemnity_expected`: `(float) $this->net_indemnity_expected`
  - `indemnity_collected`: `(float) $this->indemnity_collected`
  - `indemnity_outstanding`: `(float) $outstanding`
  - `repair_cost_total`: `(float) ($this->repair_cost_total ?? 0)`
  - `appraisal_fee_total`: `(float) ($this->appraisal_fee_total ?? 0)`
  - `receivable_journal_entry_id`: `$this->receivable_journal_entry_id`
  - `approved_at`: `$this->approved_at?->toDateString()`
  - `closed_at`: `$this->closed_at?->toDateString()`
  - `rejection_reason`: `$this->rejection_reason`
  - `policy`: `$this->whenLoaded('policy', fn(): array => ['id' => (string) $this->policy->id, 'policy_number' => $this->policy->policy_number, 'insurer_name' => $this->policy->insurer_name, 'category' => $this->policy->category->value])`
  - `costs`: `ClaimCostResource::collection($this->whenLoaded('costs'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\CorporateInsurance\Http\Resources\ClaimCostResource`**:
    - `id`: `$this->id`
    - `claim_id`: `$this->claim_id`
    - `cost_type`: `$this->cost_type->value`
    - `description`: `$this->description`
    - `cost_date`: `$this->cost_date->toDateString()`
    - `amount`: `(float) $this->amount`
    - `supplier_id`: `$this->supplier_id`
    - `cost_center_id`: `$this->cost_center_id`
    - `document_reference`: `$this->document_reference`
    - `journal_entry_id`: `$this->journal_entry_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/corporate-insurance/claims/{id}/settle-indemnity`

- **Route Name**: `corporate-insurance.claims.settle`
- **Action**: `Modules\CorporateInsurance\Http\Controllers\ClaimController@settle`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_insurance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CorporateInsurance\Http\Requests\SettleIndemnityRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `amount`: `['required', 'numeric', 'gt:0', 'max:1000000000']`
    - `received_date`: `['nullable', 'date', 'before_or_equal:today']`
    - `bank_account_id`: `['nullable', 'uuid', $this->inTenant('bank_accounts')]`
    - `document_reference`: `['nullable', 'string', 'max:80']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\CorporateInsurance\Http\Resources\ClaimResource`
  - `id`: `$this->id`
  - `policy_id`: `$this->policy_id`
  - `claim_number`: `$this->claim_number`
  - `dossier_code`: `$this->dossier_code`
  - `direction`: `$this->direction->value`
  - `status`: `$this->status->value`
  - `asset_type`: `$this->asset_type?->value`
  - `asset_id`: `$this->asset_id`
  - `asset_label`: `$this->asset_label`
  - `event_date`: `$this->event_date->toDateString()`
  - `notified_at`: `$this->notified_at?->toDateString()`
  - `description`: `$this->description`
  - `location`: `$this->location`
  - `authority_report`: `$this->authority_report ?? []`
  - `attachments`: `array_map(static fn(array $item): array => array_diff_key($item, ['path' => 1]), $this->attachments ?? [])`
  - `currency`: `$this->currency`
  - `initial_damage_estimate`: `(float) $this->initial_damage_estimate`
  - `cost_center_id`: `$this->cost_center_id`
  - `repair_order_reference`: `$this->repair_order_reference`
  - `appraisal_recognized_amount`: `$this->appraisal_recognized_amount === null ? null : (float) $this->appraisal_recognized_amount`
  - `appraisal_date`: `$this->appraisal_date?->toDateString()`
  - `loss_adjuster_name`: `$this->loss_adjuster_name`
  - `deductible_applied`: `(float) $this->deductible_applied`
  - `uncovered_applied`: `(float) $this->uncovered_applied`
  - `net_indemnity_expected`: `(float) $this->net_indemnity_expected`
  - `indemnity_collected`: `(float) $this->indemnity_collected`
  - `indemnity_outstanding`: `(float) $outstanding`
  - `repair_cost_total`: `(float) ($this->repair_cost_total ?? 0)`
  - `appraisal_fee_total`: `(float) ($this->appraisal_fee_total ?? 0)`
  - `receivable_journal_entry_id`: `$this->receivable_journal_entry_id`
  - `approved_at`: `$this->approved_at?->toDateString()`
  - `closed_at`: `$this->closed_at?->toDateString()`
  - `rejection_reason`: `$this->rejection_reason`
  - `policy`: `$this->whenLoaded('policy', fn(): array => ['id' => (string) $this->policy->id, 'policy_number' => $this->policy->policy_number, 'insurer_name' => $this->policy->insurer_name, 'category' => $this->policy->category->value])`
  - `costs`: `ClaimCostResource::collection($this->whenLoaded('costs'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\CorporateInsurance\Http\Resources\ClaimCostResource`**:
    - `id`: `$this->id`
    - `claim_id`: `$this->claim_id`
    - `cost_type`: `$this->cost_type->value`
    - `description`: `$this->description`
    - `cost_date`: `$this->cost_date->toDateString()`
    - `amount`: `(float) $this->amount`
    - `supplier_id`: `$this->supplier_id`
    - `cost_center_id`: `$this->cost_center_id`
    - `document_reference`: `$this->document_reference`
    - `journal_entry_id`: `$this->journal_entry_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/corporate-insurance/claims/{id}/settlement-breakdown`

- **Route Name**: `corporate-insurance.claims.breakdown`
- **Action**: `Modules\CorporateInsurance\Http\Controllers\ClaimController@breakdown`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_insurance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($service->breakdown($id), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/corporate-insurance/dashboard`

- **Route Name**: `corporate-insurance.dashboard`
- **Action**: `Modules\CorporateInsurance\Http\Controllers\PolicyController@dashboard`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_insurance`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($dashboard->summary(), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/corporate-insurance/deferrals/post-accounting-entries`

- **Route Name**: `corporate-insurance.deferrals.post`
- **Action**: `Modules\CorporateInsurance\Http\Controllers\DeferralController@post`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_insurance`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CorporateInsurance\Http\Requests\PostDeferralsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `as_of`: `['nullable', 'date']`
    - `policy_id`: `['nullable', 'uuid', $this->inTenant('corporate_policies')]`
    - `fiscal_year`: `['nullable', 'integer', 'min:2000', 'max:2100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($result, $this->message('deferrals_posted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/corporate-insurance/dictionaries`

- **Route Name**: `corporate-insurance.dictionaries`
- **Action**: `Modules\CorporateInsurance\Http\Controllers\DictionaryController@dictionaries`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_insurance`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['locale' => $locale, 'texts' => $dictionary->texts($locale), 'catalogs' => $dictionary->catalogs($locale)], $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/corporate-insurance/policies`

- **Route Name**: `corporate-insurance.policies.index`
- **Action**: `Modules\CorporateInsurance\Http\Controllers\PolicyController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_insurance`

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

### `POST /api/v1/corporate-insurance/policies`

- **Route Name**: `corporate-insurance.policies.store`
- **Action**: `Modules\CorporateInsurance\Http\Controllers\PolicyController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_insurance`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CorporateInsurance\Http\Requests\SavePolicyRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `policy_number`: `[$required, 'string', 'max:80', $this->uniqueInTenant('corporate_policies', 'policy_number', (string) $this->route('id'))]`
    - `category`: `[$required, Rule::enum(PolicyCategory::class)]`
    - `status`: `['nullable', Rule::enum(PolicyStatus::class)]`
    - `insurer_id`: `['nullable', 'uuid', $this->inTenant('contacts')]`
    - `insurer_name`: `[$required, 'string', 'max:160']`
    - `broker_id`: `['nullable', 'uuid', $this->inTenant('contacts')]`
    - `broker_name`: `['nullable', 'string', 'max:160']`
    - `broker_email`: `['nullable', 'email', 'max:160']`
    - `broker_phone`: `['nullable', 'string', 'max:40']`
    - `effective_date`: `[$required, 'date']`
    - `expiration_date`: `[$required, 'date', 'after:effective_date']`
    - `tacit_renewal`: `['nullable', 'boolean']`
    - `cancellation_notice_days`: `['nullable', 'integer', 'min:0', 'max:365']`
    - `alert_thresholds`: `['nullable', 'array', 'max:6']`
    - `alert_thresholds.*`: `['integer', 'min:1', 'max:365']`
    - `provisional_premium`: `[$required, 'numeric', 'min:0', 'max:100000000']`
    - `payment_frequency`: `['nullable', Rule::enum(PaymentFrequency::class)]`
    - `currency`: `[$required, 'string', Rule::in(['CHF', 'EUR'])]`
    - `fiscal_jurisdiction`: `[$required, Rule::enum(Jurisdiction::class)]`
    - `tax_rate`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `ceiling_amount`: `['nullable', 'numeric', 'min:0']`
    - `sub_limits`: `['nullable', 'array', 'max:50']`
    - `sub_limits.*.label`: `['required_with:sub_limits', 'string', 'max:160']`
    - `sub_limits.*.amount`: `['required_with:sub_limits', 'numeric', 'min:0']`
    - `deductible_fixed`: `['nullable', 'numeric', 'min:0']`
    - `uncovered_percentage`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `uncovered_min`: `['nullable', 'numeric', 'min:0']`
    - `uncovered_max`: `['nullable', 'numeric', 'min:0', Rule::when($this->filled('uncovered_min'), 'gte:uncovered_min')]`
    - `is_adjustable`: `['nullable', 'boolean']`
    - `adjustment_basis`: `['nullable', 'required_if:is_adjustable,true', Rule::enum(AdjustmentBasis::class)]`
    - `adjustment_rate_per_mille`: `['nullable', 'required_if:is_adjustable,true', 'numeric', 'min:0', 'max:1000']`
    - `adjustment_rate_overrides`: `['nullable', 'array', 'max:20']`
    - `adjustment_rate_overrides.*`: `['numeric', 'min:0', 'max:1000']`
    - `minimum_guaranteed_premium`: `['nullable', 'numeric', 'min:0']`
    - `notes`: `['nullable', 'string', 'max:4000']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\CorporateInsurance\Http\Resources\PolicyResource`
  - `id`: `$this->id`
  - `policy_number`: `$this->policy_number`
  - `internal_protocol`: `$this->internal_protocol`
  - `category`: `$this->category->value`
  - `status`: `$this->status->value`
  - `insurer_id`: `$this->insurer_id`
  - `insurer_name`: `$this->insurer_name`
  - `broker_id`: `$this->broker_id`
  - `broker_name`: `$this->broker_name`
  - `broker_email`: `$this->broker_email`
  - `broker_phone`: `$this->broker_phone`
  - `effective_date`: `$this->effective_date->toDateString()`
  - `expiration_date`: `$this->expiration_date->toDateString()`
  - `tacit_renewal`: `(bool) $this->tacit_renewal`
  - `cancellation_notice_days`: `(int) $this->cancellation_notice_days`
  - `alert_thresholds`: `$this->alert_thresholds ?? (array) config('corporate_insurance.alert_thresholds')`
  - `renewal`: `app(PolicyService::class)->evaluate($this->resource)`
  - `provisional_premium`: `(float) $this->provisional_premium`
  - `payment_frequency`: `$this->payment_frequency->value`
  - `currency`: `$this->currency`
  - `fiscal_jurisdiction`: `$this->fiscal_jurisdiction->value`
  - `tax_kind`: `config('corporate_insurance.tax_kind.' . $this->fiscal_jurisdiction->value)`
  - `tax_rate`: `(float) $this->tax_rate`
  - `tax_amount`: `(float) $this->tax_amount`
  - `gross_premium`: `(float) $this->gross_premium`
  - `vat_exemption_code`: `$this->vat_exemption_code`
  - `ceiling_amount`: `$this->ceiling_amount === null ? null : (float) $this->ceiling_amount`
  - `sub_limits`: `$this->sub_limits ?? []`
  - `deductible_fixed`: `(float) $this->deductible_fixed`
  - `uncovered_percentage`: `(float) $this->uncovered_percentage`
  - `uncovered_min`: `(float) $this->uncovered_min`
  - `uncovered_max`: `$this->uncovered_max === null ? null : (float) $this->uncovered_max`
  - `is_adjustable`: `(bool) $this->is_adjustable`
  - `adjustment_basis`: `$this->adjustment_basis?->value`
  - `adjustment_rate_per_mille`: `$this->adjustment_rate_per_mille === null ? null : (float) $this->adjustment_rate_per_mille`
  - `adjustment_rate_overrides`: `$this->adjustment_rate_overrides ?? []`
  - `minimum_guaranteed_premium`: `$this->minimum_guaranteed_premium === null ? null : (float) $this->minimum_guaranteed_premium`
  - `inception_journal_entry_id`: `$this->inception_journal_entry_id`
  - `notes`: `$this->notes`
  - `assets_count`: `$this->whenCounted('assets')`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/corporate-insurance/policies/expiring-alerts`

- **Route Name**: `corporate-insurance.policies.expiring-alerts`
- **Action**: `Modules\CorporateInsurance\Http\Controllers\PolicyController@expiringAlerts`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_insurance`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\CorporateInsurance\Http\Resources\PolicyResource`
  - `id`: `$this->id`
  - `policy_number`: `$this->policy_number`
  - `internal_protocol`: `$this->internal_protocol`
  - `category`: `$this->category->value`
  - `status`: `$this->status->value`
  - `insurer_id`: `$this->insurer_id`
  - `insurer_name`: `$this->insurer_name`
  - `broker_id`: `$this->broker_id`
  - `broker_name`: `$this->broker_name`
  - `broker_email`: `$this->broker_email`
  - `broker_phone`: `$this->broker_phone`
  - `effective_date`: `$this->effective_date->toDateString()`
  - `expiration_date`: `$this->expiration_date->toDateString()`
  - `tacit_renewal`: `(bool) $this->tacit_renewal`
  - `cancellation_notice_days`: `(int) $this->cancellation_notice_days`
  - `alert_thresholds`: `$this->alert_thresholds ?? (array) config('corporate_insurance.alert_thresholds')`
  - `renewal`: `app(PolicyService::class)->evaluate($this->resource)`
  - `provisional_premium`: `(float) $this->provisional_premium`
  - `payment_frequency`: `$this->payment_frequency->value`
  - `currency`: `$this->currency`
  - `fiscal_jurisdiction`: `$this->fiscal_jurisdiction->value`
  - `tax_kind`: `config('corporate_insurance.tax_kind.' . $this->fiscal_jurisdiction->value)`
  - `tax_rate`: `(float) $this->tax_rate`
  - `tax_amount`: `(float) $this->tax_amount`
  - `gross_premium`: `(float) $this->gross_premium`
  - `vat_exemption_code`: `$this->vat_exemption_code`
  - `ceiling_amount`: `$this->ceiling_amount === null ? null : (float) $this->ceiling_amount`
  - `sub_limits`: `$this->sub_limits ?? []`
  - `deductible_fixed`: `(float) $this->deductible_fixed`
  - `uncovered_percentage`: `(float) $this->uncovered_percentage`
  - `uncovered_min`: `(float) $this->uncovered_min`
  - `uncovered_max`: `$this->uncovered_max === null ? null : (float) $this->uncovered_max`
  - `is_adjustable`: `(bool) $this->is_adjustable`
  - `adjustment_basis`: `$this->adjustment_basis?->value`
  - `adjustment_rate_per_mille`: `$this->adjustment_rate_per_mille === null ? null : (float) $this->adjustment_rate_per_mille`
  - `adjustment_rate_overrides`: `$this->adjustment_rate_overrides ?? []`
  - `minimum_guaranteed_premium`: `$this->minimum_guaranteed_premium === null ? null : (float) $this->minimum_guaranteed_premium`
  - `inception_journal_entry_id`: `$this->inception_journal_entry_id`
  - `notes`: `$this->notes`
  - `assets_count`: `$this->whenCounted('assets')`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/corporate-insurance/policies/uncovered-assets-gap`

- **Route Name**: `corporate-insurance.policies.uncovered-assets-gap`
- **Action**: `Modules\CorporateInsurance\Http\Controllers\CoverageController@gaps`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_insurance`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($service->gaps(null, (bool) request()->boolean('include_sites')), $this->message('listed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/corporate-insurance/policies/{id}`

- **Route Name**: `corporate-insurance.policies.show`
- **Action**: `Modules\CorporateInsurance\Http\Controllers\PolicyController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_insurance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\CorporateInsurance\Http\Resources\PolicyResource`
  - `id`: `$this->id`
  - `policy_number`: `$this->policy_number`
  - `internal_protocol`: `$this->internal_protocol`
  - `category`: `$this->category->value`
  - `status`: `$this->status->value`
  - `insurer_id`: `$this->insurer_id`
  - `insurer_name`: `$this->insurer_name`
  - `broker_id`: `$this->broker_id`
  - `broker_name`: `$this->broker_name`
  - `broker_email`: `$this->broker_email`
  - `broker_phone`: `$this->broker_phone`
  - `effective_date`: `$this->effective_date->toDateString()`
  - `expiration_date`: `$this->expiration_date->toDateString()`
  - `tacit_renewal`: `(bool) $this->tacit_renewal`
  - `cancellation_notice_days`: `(int) $this->cancellation_notice_days`
  - `alert_thresholds`: `$this->alert_thresholds ?? (array) config('corporate_insurance.alert_thresholds')`
  - `renewal`: `app(PolicyService::class)->evaluate($this->resource)`
  - `provisional_premium`: `(float) $this->provisional_premium`
  - `payment_frequency`: `$this->payment_frequency->value`
  - `currency`: `$this->currency`
  - `fiscal_jurisdiction`: `$this->fiscal_jurisdiction->value`
  - `tax_kind`: `config('corporate_insurance.tax_kind.' . $this->fiscal_jurisdiction->value)`
  - `tax_rate`: `(float) $this->tax_rate`
  - `tax_amount`: `(float) $this->tax_amount`
  - `gross_premium`: `(float) $this->gross_premium`
  - `vat_exemption_code`: `$this->vat_exemption_code`
  - `ceiling_amount`: `$this->ceiling_amount === null ? null : (float) $this->ceiling_amount`
  - `sub_limits`: `$this->sub_limits ?? []`
  - `deductible_fixed`: `(float) $this->deductible_fixed`
  - `uncovered_percentage`: `(float) $this->uncovered_percentage`
  - `uncovered_min`: `(float) $this->uncovered_min`
  - `uncovered_max`: `$this->uncovered_max === null ? null : (float) $this->uncovered_max`
  - `is_adjustable`: `(bool) $this->is_adjustable`
  - `adjustment_basis`: `$this->adjustment_basis?->value`
  - `adjustment_rate_per_mille`: `$this->adjustment_rate_per_mille === null ? null : (float) $this->adjustment_rate_per_mille`
  - `adjustment_rate_overrides`: `$this->adjustment_rate_overrides ?? []`
  - `minimum_guaranteed_premium`: `$this->minimum_guaranteed_premium === null ? null : (float) $this->minimum_guaranteed_premium`
  - `inception_journal_entry_id`: `$this->inception_journal_entry_id`
  - `notes`: `$this->notes`
  - `assets_count`: `$this->whenCounted('assets')`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/corporate-insurance/policies/{id}`

- **Route Name**: `corporate-insurance.policies.update`
- **Action**: `Modules\CorporateInsurance\Http\Controllers\PolicyController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_insurance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CorporateInsurance\Http\Requests\SavePolicyRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `policy_number`: `[$required, 'string', 'max:80', $this->uniqueInTenant('corporate_policies', 'policy_number', (string) $this->route('id'))]`
    - `category`: `[$required, Rule::enum(PolicyCategory::class)]`
    - `status`: `['nullable', Rule::enum(PolicyStatus::class)]`
    - `insurer_id`: `['nullable', 'uuid', $this->inTenant('contacts')]`
    - `insurer_name`: `[$required, 'string', 'max:160']`
    - `broker_id`: `['nullable', 'uuid', $this->inTenant('contacts')]`
    - `broker_name`: `['nullable', 'string', 'max:160']`
    - `broker_email`: `['nullable', 'email', 'max:160']`
    - `broker_phone`: `['nullable', 'string', 'max:40']`
    - `effective_date`: `[$required, 'date']`
    - `expiration_date`: `[$required, 'date', 'after:effective_date']`
    - `tacit_renewal`: `['nullable', 'boolean']`
    - `cancellation_notice_days`: `['nullable', 'integer', 'min:0', 'max:365']`
    - `alert_thresholds`: `['nullable', 'array', 'max:6']`
    - `alert_thresholds.*`: `['integer', 'min:1', 'max:365']`
    - `provisional_premium`: `[$required, 'numeric', 'min:0', 'max:100000000']`
    - `payment_frequency`: `['nullable', Rule::enum(PaymentFrequency::class)]`
    - `currency`: `[$required, 'string', Rule::in(['CHF', 'EUR'])]`
    - `fiscal_jurisdiction`: `[$required, Rule::enum(Jurisdiction::class)]`
    - `tax_rate`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `ceiling_amount`: `['nullable', 'numeric', 'min:0']`
    - `sub_limits`: `['nullable', 'array', 'max:50']`
    - `sub_limits.*.label`: `['required_with:sub_limits', 'string', 'max:160']`
    - `sub_limits.*.amount`: `['required_with:sub_limits', 'numeric', 'min:0']`
    - `deductible_fixed`: `['nullable', 'numeric', 'min:0']`
    - `uncovered_percentage`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `uncovered_min`: `['nullable', 'numeric', 'min:0']`
    - `uncovered_max`: `['nullable', 'numeric', 'min:0', Rule::when($this->filled('uncovered_min'), 'gte:uncovered_min')]`
    - `is_adjustable`: `['nullable', 'boolean']`
    - `adjustment_basis`: `['nullable', 'required_if:is_adjustable,true', Rule::enum(AdjustmentBasis::class)]`
    - `adjustment_rate_per_mille`: `['nullable', 'required_if:is_adjustable,true', 'numeric', 'min:0', 'max:1000']`
    - `adjustment_rate_overrides`: `['nullable', 'array', 'max:20']`
    - `adjustment_rate_overrides.*`: `['numeric', 'min:0', 'max:1000']`
    - `minimum_guaranteed_premium`: `['nullable', 'numeric', 'min:0']`
    - `notes`: `['nullable', 'string', 'max:4000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\CorporateInsurance\Http\Resources\PolicyResource`
  - `id`: `$this->id`
  - `policy_number`: `$this->policy_number`
  - `internal_protocol`: `$this->internal_protocol`
  - `category`: `$this->category->value`
  - `status`: `$this->status->value`
  - `insurer_id`: `$this->insurer_id`
  - `insurer_name`: `$this->insurer_name`
  - `broker_id`: `$this->broker_id`
  - `broker_name`: `$this->broker_name`
  - `broker_email`: `$this->broker_email`
  - `broker_phone`: `$this->broker_phone`
  - `effective_date`: `$this->effective_date->toDateString()`
  - `expiration_date`: `$this->expiration_date->toDateString()`
  - `tacit_renewal`: `(bool) $this->tacit_renewal`
  - `cancellation_notice_days`: `(int) $this->cancellation_notice_days`
  - `alert_thresholds`: `$this->alert_thresholds ?? (array) config('corporate_insurance.alert_thresholds')`
  - `renewal`: `app(PolicyService::class)->evaluate($this->resource)`
  - `provisional_premium`: `(float) $this->provisional_premium`
  - `payment_frequency`: `$this->payment_frequency->value`
  - `currency`: `$this->currency`
  - `fiscal_jurisdiction`: `$this->fiscal_jurisdiction->value`
  - `tax_kind`: `config('corporate_insurance.tax_kind.' . $this->fiscal_jurisdiction->value)`
  - `tax_rate`: `(float) $this->tax_rate`
  - `tax_amount`: `(float) $this->tax_amount`
  - `gross_premium`: `(float) $this->gross_premium`
  - `vat_exemption_code`: `$this->vat_exemption_code`
  - `ceiling_amount`: `$this->ceiling_amount === null ? null : (float) $this->ceiling_amount`
  - `sub_limits`: `$this->sub_limits ?? []`
  - `deductible_fixed`: `(float) $this->deductible_fixed`
  - `uncovered_percentage`: `(float) $this->uncovered_percentage`
  - `uncovered_min`: `(float) $this->uncovered_min`
  - `uncovered_max`: `$this->uncovered_max === null ? null : (float) $this->uncovered_max`
  - `is_adjustable`: `(bool) $this->is_adjustable`
  - `adjustment_basis`: `$this->adjustment_basis?->value`
  - `adjustment_rate_per_mille`: `$this->adjustment_rate_per_mille === null ? null : (float) $this->adjustment_rate_per_mille`
  - `adjustment_rate_overrides`: `$this->adjustment_rate_overrides ?? []`
  - `minimum_guaranteed_premium`: `$this->minimum_guaranteed_premium === null ? null : (float) $this->minimum_guaranteed_premium`
  - `inception_journal_entry_id`: `$this->inception_journal_entry_id`
  - `notes`: `$this->notes`
  - `assets_count`: `$this->whenCounted('assets')`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/corporate-insurance/policies/{id}`

- **Route Name**: `corporate-insurance.policies.destroy`
- **Action**: `Modules\CorporateInsurance\Http\Controllers\PolicyController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_insurance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('policy_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/corporate-insurance/policies/{id}/assets`

- **Route Name**: `corporate-insurance.policies.assets.index`
- **Action**: `Modules\CorporateInsurance\Http\Controllers\CoverageController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_insurance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\CorporateInsurance\Http\Resources\CoveredAssetResource`
  - `id`: `$this->id`
  - `policy_id`: `$this->policy_id`
  - `asset_type`: `$this->asset_type->value`
  - `asset_id`: `$this->asset_id`
  - `asset_label`: `$this->asset_label`
  - `declared_value`: `(float) $this->declared_value`
  - `sub_limit`: `$this->sub_limit === null ? null : (float) $this->sub_limit`
  - `coverage_start`: `$this->coverage_start->toDateString()`
  - `coverage_end`: `$this->coverage_end?->toDateString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/corporate-insurance/policies/{id}/assets`

- **Route Name**: `corporate-insurance.policies.assets.attach`
- **Action**: `Modules\CorporateInsurance\Http\Controllers\CoverageController@attach`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_insurance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CorporateInsurance\Http\Requests\AttachAssetsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `assets`: `['required', 'array', 'min:1', 'max:200']`
    - `assets.*.asset_type`: `['required', Rule::enum(CoveredAssetType::class)]`
    - `assets.*.asset_id`: `['required', 'uuid', 'distinct:strict']`
    - `assets.*.declared_value`: `['nullable', 'numeric', 'min:0']`
    - `assets.*.sub_limit`: `['nullable', 'numeric', 'min:0']`
    - `assets.*.coverage_start`: `['nullable', 'required_with:assets.*.coverage_end', 'date']`
    - `assets.*.coverage_end`: `['nullable', 'date', 'after_or_equal:assets.*.coverage_start']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\CorporateInsurance\Http\Resources\CoveredAssetResource`
  - `id`: `$this->id`
  - `policy_id`: `$this->policy_id`
  - `asset_type`: `$this->asset_type->value`
  - `asset_id`: `$this->asset_id`
  - `asset_label`: `$this->asset_label`
  - `declared_value`: `(float) $this->declared_value`
  - `sub_limit`: `$this->sub_limit === null ? null : (float) $this->sub_limit`
  - `coverage_start`: `$this->coverage_start->toDateString()`
  - `coverage_end`: `$this->coverage_end?->toDateString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `DELETE /api/v1/corporate-insurance/policies/{id}/assets/{linkId}`

- **Route Name**: `corporate-insurance.policies.assets.detach`
- **Action**: `Modules\CorporateInsurance\Http\Controllers\CoverageController@detach`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_insurance`

#### Parametri di Route e Query String
- **Route Params**: `id`, `linkId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('asset_detached'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/corporate-insurance/policies/{id}/deferrals`

- **Route Name**: `corporate-insurance.policies.deferrals.index`
- **Action**: `Modules\CorporateInsurance\Http\Controllers\DeferralController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_insurance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\CorporateInsurance\Http\Resources\DeferralScheduleResource`
  - `id`: `$this->id`
  - `policy_id`: `$this->policy_id`
  - `period_start`: `$this->period_start->toDateString()`
  - `period_end`: `$this->period_end->toDateString()`
  - `fiscal_year`: `(int) $this->fiscal_year`
  - `days`: `(int) $this->days`
  - `total_days`: `(int) $this->total_days`
  - `amount`: `(float) $this->amount`
  - `status`: `$this->status->value`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `posted_at`: `$this->posted_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/corporate-insurance/policies/{id}/generate-deferral-schedule`

- **Route Name**: `corporate-insurance.policies.deferrals.generate`
- **Action**: `Modules\CorporateInsurance\Http\Controllers\DeferralController@generate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_insurance`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `regenerate`
  - `book_inception`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CorporateInsurance\Http\Requests\GenerateDeferralRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `total_cost`: `['nullable', 'numeric', 'gt:0', 'max:1000000000']`
    - `regenerate`: `['nullable', 'boolean']`
    - `book_inception`: `['nullable', 'boolean']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\CorporateInsurance\Http\Resources\DeferralScheduleResource`
  - `id`: `$this->id`
  - `policy_id`: `$this->policy_id`
  - `period_start`: `$this->period_start->toDateString()`
  - `period_end`: `$this->period_end->toDateString()`
  - `fiscal_year`: `(int) $this->fiscal_year`
  - `days`: `(int) $this->days`
  - `total_days`: `(int) $this->total_days`
  - `amount`: `(float) $this->amount`
  - `status`: `$this->status->value`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `posted_at`: `$this->posted_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/corporate-insurance/premium-adjustments`

- **Route Name**: `corporate-insurance.premium-adjustments.index`
- **Action**: `Modules\CorporateInsurance\Http\Controllers\PremiumAdjustmentController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_insurance`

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

### `POST /api/v1/corporate-insurance/premium-adjustments`

- **Route Name**: `corporate-insurance.premium-adjustments.store`
- **Action**: `Modules\CorporateInsurance\Http\Controllers\PremiumAdjustmentController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_insurance`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CorporateInsurance\Http\Requests\SavePremiumAdjustmentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `policy_id`: `[$this->isCreate() ? 'required' : 'prohibited', 'uuid', $this->inTenant('corporate_policies')]`
    - `fiscal_year`: `[$this->isCreate() ? 'required' : 'prohibited', 'integer', 'min:2000', 'max:2100']`
    - `manual_overrides`: `['nullable', 'array', 'max:20']`
    - `manual_overrides.*`: `['nullable', 'numeric', 'min:0']`
    - `override_notes`: `['nullable', 'string', 'max:2000']`
    - `provisional_premium_paid`: `['nullable', 'numeric', 'min:0']`
    - `re_extract`: `['nullable', 'boolean']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\CorporateInsurance\Http\Resources\PremiumAdjustmentResource`
  - `id`: `$this->id`
  - `policy_id`: `$this->policy_id`
  - `fiscal_year`: `(int) $this->fiscal_year`
  - `status`: `$this->status->value`
  - `extracted_data`: `$this->extracted_data`
  - `manual_overrides`: `$this->manual_overrides ?? []`
  - `override_notes`: `$this->override_notes`
  - `components`: `$this->components ?? []`
  - `declared_base`: `(float) $this->declared_base`
  - `computed_premium`: `(float) $this->computed_premium`
  - `minimum_applied`: `(bool) $this->minimum_applied`
  - `final_premium`: `(float) $this->final_premium`
  - `provisional_premium_paid`: `(float) $this->provisional_premium_paid`
  - `adjustment_delta`: `(float) $this->adjustment_delta`
  - `tax_rate`: `(float) $this->tax_rate`
  - `tax_amount`: `(float) $this->tax_amount`
  - `gross_delta`: `(float) $this->gross_delta`
  - `direction`: `$this->direction`
  - `currency`: `$this->currency`
  - `extracted_at`: `$this->extracted_at?->toIso8601String()`
  - `certified_at`: `$this->certified_at?->toIso8601String()`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `settled_at`: `$this->settled_at?->toIso8601String()`
  - `settlement_reference`: `$this->settlement_reference`
  - `accrual_journal_entry_id`: `$this->accrual_journal_entry_id`
  - `accrual_posting_date`: `$this->accrual_posting_date?->toDateString()`
  - `accrual_posted_at`: `$this->accrual_posted_at?->toIso8601String()`
  - `policy`: `$this->whenLoaded('policy', fn(): array => ['id' => (string) $this->policy->id, 'policy_number' => $this->policy->policy_number, 'insurer_name' => $this->policy->insurer_name, 'category' => $this->policy->category->value, 'fiscal_jurisdiction' => $this->policy->fiscal_jurisdiction->value, 'adjustment_basis' => $this->policy->adjustment_basis?->value])`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'policy'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/corporate-insurance/premium-adjustments/extract-certified-data`

- **Route Name**: `corporate-insurance.premium-adjustments.extract`
- **Action**: `Modules\CorporateInsurance\Http\Controllers\PremiumAdjustmentController@extract`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_insurance`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CorporateInsurance\Http\Requests\ExtractCertifiedDataRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `policy_id`: `['required', 'uuid', $this->inTenant('corporate_policies')]`
    - `fiscal_year`: `['required', 'integer', 'min:2000', 'max:2100']`
    - `manual_overrides`: `['nullable', 'array', 'max:20']`
    - `manual_overrides.*`: `['nullable', 'numeric', 'min:0']`
    - `provisional_premium_paid`: `['nullable', 'numeric', 'min:0']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($service->preview((string) $data['policy_id'], (int) $data['fiscal_year'], array_map('strval', $overrides), isset($data['provisional_premium_paid']) ? (string) $data['provisional_premium_paid'] : null), $this->message('extracted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/corporate-insurance/premium-adjustments/{id}`

- **Route Name**: `corporate-insurance.premium-adjustments.show`
- **Action**: `Modules\CorporateInsurance\Http\Controllers\PremiumAdjustmentController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_insurance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\CorporateInsurance\Http\Resources\PremiumAdjustmentResource`
  - `id`: `$this->id`
  - `policy_id`: `$this->policy_id`
  - `fiscal_year`: `(int) $this->fiscal_year`
  - `status`: `$this->status->value`
  - `extracted_data`: `$this->extracted_data`
  - `manual_overrides`: `$this->manual_overrides ?? []`
  - `override_notes`: `$this->override_notes`
  - `components`: `$this->components ?? []`
  - `declared_base`: `(float) $this->declared_base`
  - `computed_premium`: `(float) $this->computed_premium`
  - `minimum_applied`: `(bool) $this->minimum_applied`
  - `final_premium`: `(float) $this->final_premium`
  - `provisional_premium_paid`: `(float) $this->provisional_premium_paid`
  - `adjustment_delta`: `(float) $this->adjustment_delta`
  - `tax_rate`: `(float) $this->tax_rate`
  - `tax_amount`: `(float) $this->tax_amount`
  - `gross_delta`: `(float) $this->gross_delta`
  - `direction`: `$this->direction`
  - `currency`: `$this->currency`
  - `extracted_at`: `$this->extracted_at?->toIso8601String()`
  - `certified_at`: `$this->certified_at?->toIso8601String()`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `settled_at`: `$this->settled_at?->toIso8601String()`
  - `settlement_reference`: `$this->settlement_reference`
  - `accrual_journal_entry_id`: `$this->accrual_journal_entry_id`
  - `accrual_posting_date`: `$this->accrual_posting_date?->toDateString()`
  - `accrual_posted_at`: `$this->accrual_posted_at?->toIso8601String()`
  - `policy`: `$this->whenLoaded('policy', fn(): array => ['id' => (string) $this->policy->id, 'policy_number' => $this->policy->policy_number, 'insurer_name' => $this->policy->insurer_name, 'category' => $this->policy->category->value, 'fiscal_jurisdiction' => $this->policy->fiscal_jurisdiction->value, 'adjustment_basis' => $this->policy->adjustment_basis?->value])`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/corporate-insurance/premium-adjustments/{id}`

- **Route Name**: `corporate-insurance.premium-adjustments.update`
- **Action**: `Modules\CorporateInsurance\Http\Controllers\PremiumAdjustmentController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_insurance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CorporateInsurance\Http\Requests\SavePremiumAdjustmentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `policy_id`: `[$this->isCreate() ? 'required' : 'prohibited', 'uuid', $this->inTenant('corporate_policies')]`
    - `fiscal_year`: `[$this->isCreate() ? 'required' : 'prohibited', 'integer', 'min:2000', 'max:2100']`
    - `manual_overrides`: `['nullable', 'array', 'max:20']`
    - `manual_overrides.*`: `['nullable', 'numeric', 'min:0']`
    - `override_notes`: `['nullable', 'string', 'max:2000']`
    - `provisional_premium_paid`: `['nullable', 'numeric', 'min:0']`
    - `re_extract`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\CorporateInsurance\Http\Resources\PremiumAdjustmentResource`
  - `id`: `$this->id`
  - `policy_id`: `$this->policy_id`
  - `fiscal_year`: `(int) $this->fiscal_year`
  - `status`: `$this->status->value`
  - `extracted_data`: `$this->extracted_data`
  - `manual_overrides`: `$this->manual_overrides ?? []`
  - `override_notes`: `$this->override_notes`
  - `components`: `$this->components ?? []`
  - `declared_base`: `(float) $this->declared_base`
  - `computed_premium`: `(float) $this->computed_premium`
  - `minimum_applied`: `(bool) $this->minimum_applied`
  - `final_premium`: `(float) $this->final_premium`
  - `provisional_premium_paid`: `(float) $this->provisional_premium_paid`
  - `adjustment_delta`: `(float) $this->adjustment_delta`
  - `tax_rate`: `(float) $this->tax_rate`
  - `tax_amount`: `(float) $this->tax_amount`
  - `gross_delta`: `(float) $this->gross_delta`
  - `direction`: `$this->direction`
  - `currency`: `$this->currency`
  - `extracted_at`: `$this->extracted_at?->toIso8601String()`
  - `certified_at`: `$this->certified_at?->toIso8601String()`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `settled_at`: `$this->settled_at?->toIso8601String()`
  - `settlement_reference`: `$this->settlement_reference`
  - `accrual_journal_entry_id`: `$this->accrual_journal_entry_id`
  - `accrual_posting_date`: `$this->accrual_posting_date?->toDateString()`
  - `accrual_posted_at`: `$this->accrual_posted_at?->toIso8601String()`
  - `policy`: `$this->whenLoaded('policy', fn(): array => ['id' => (string) $this->policy->id, 'policy_number' => $this->policy->policy_number, 'insurer_name' => $this->policy->insurer_name, 'category' => $this->policy->category->value, 'fiscal_jurisdiction' => $this->policy->fiscal_jurisdiction->value, 'adjustment_basis' => $this->policy->adjustment_basis?->value])`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'policy'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/corporate-insurance/premium-adjustments/{id}`

- **Route Name**: `corporate-insurance.premium-adjustments.destroy`
- **Action**: `Modules\CorporateInsurance\Http\Controllers\PremiumAdjustmentController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_insurance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('adjustment_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/corporate-insurance/premium-adjustments/{id}/certify`

- **Route Name**: `corporate-insurance.premium-adjustments.certify`
- **Action**: `Modules\CorporateInsurance\Http\Controllers\PremiumAdjustmentController@certify`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_insurance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\CorporateInsurance\Http\Resources\PremiumAdjustmentResource`
  - `id`: `$this->id`
  - `policy_id`: `$this->policy_id`
  - `fiscal_year`: `(int) $this->fiscal_year`
  - `status`: `$this->status->value`
  - `extracted_data`: `$this->extracted_data`
  - `manual_overrides`: `$this->manual_overrides ?? []`
  - `override_notes`: `$this->override_notes`
  - `components`: `$this->components ?? []`
  - `declared_base`: `(float) $this->declared_base`
  - `computed_premium`: `(float) $this->computed_premium`
  - `minimum_applied`: `(bool) $this->minimum_applied`
  - `final_premium`: `(float) $this->final_premium`
  - `provisional_premium_paid`: `(float) $this->provisional_premium_paid`
  - `adjustment_delta`: `(float) $this->adjustment_delta`
  - `tax_rate`: `(float) $this->tax_rate`
  - `tax_amount`: `(float) $this->tax_amount`
  - `gross_delta`: `(float) $this->gross_delta`
  - `direction`: `$this->direction`
  - `currency`: `$this->currency`
  - `extracted_at`: `$this->extracted_at?->toIso8601String()`
  - `certified_at`: `$this->certified_at?->toIso8601String()`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `settled_at`: `$this->settled_at?->toIso8601String()`
  - `settlement_reference`: `$this->settlement_reference`
  - `accrual_journal_entry_id`: `$this->accrual_journal_entry_id`
  - `accrual_posting_date`: `$this->accrual_posting_date?->toDateString()`
  - `accrual_posted_at`: `$this->accrual_posted_at?->toIso8601String()`
  - `policy`: `$this->whenLoaded('policy', fn(): array => ['id' => (string) $this->policy->id, 'policy_number' => $this->policy->policy_number, 'insurer_name' => $this->policy->insurer_name, 'category' => $this->policy->category->value, 'fiscal_jurisdiction' => $this->policy->fiscal_jurisdiction->value, 'adjustment_basis' => $this->policy->adjustment_basis?->value])`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/corporate-insurance/premium-adjustments/{id}/post-accrual`

- **Route Name**: `corporate-insurance.premium-adjustments.post-accrual`
- **Action**: `Modules\CorporateInsurance\Http\Controllers\PremiumAdjustmentController@postAccrual`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_insurance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CorporateInsurance\Http\Requests\AdjustmentStepRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `settlement_reference`: `['nullable', 'string', 'max:80']`
    - `posting_date`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\CorporateInsurance\Http\Resources\PremiumAdjustmentResource`
  - `id`: `$this->id`
  - `policy_id`: `$this->policy_id`
  - `fiscal_year`: `(int) $this->fiscal_year`
  - `status`: `$this->status->value`
  - `extracted_data`: `$this->extracted_data`
  - `manual_overrides`: `$this->manual_overrides ?? []`
  - `override_notes`: `$this->override_notes`
  - `components`: `$this->components ?? []`
  - `declared_base`: `(float) $this->declared_base`
  - `computed_premium`: `(float) $this->computed_premium`
  - `minimum_applied`: `(bool) $this->minimum_applied`
  - `final_premium`: `(float) $this->final_premium`
  - `provisional_premium_paid`: `(float) $this->provisional_premium_paid`
  - `adjustment_delta`: `(float) $this->adjustment_delta`
  - `tax_rate`: `(float) $this->tax_rate`
  - `tax_amount`: `(float) $this->tax_amount`
  - `gross_delta`: `(float) $this->gross_delta`
  - `direction`: `$this->direction`
  - `currency`: `$this->currency`
  - `extracted_at`: `$this->extracted_at?->toIso8601String()`
  - `certified_at`: `$this->certified_at?->toIso8601String()`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `settled_at`: `$this->settled_at?->toIso8601String()`
  - `settlement_reference`: `$this->settlement_reference`
  - `accrual_journal_entry_id`: `$this->accrual_journal_entry_id`
  - `accrual_posting_date`: `$this->accrual_posting_date?->toDateString()`
  - `accrual_posted_at`: `$this->accrual_posted_at?->toIso8601String()`
  - `policy`: `$this->whenLoaded('policy', fn(): array => ['id' => (string) $this->policy->id, 'policy_number' => $this->policy->policy_number, 'insurer_name' => $this->policy->insurer_name, 'category' => $this->policy->category->value, 'fiscal_jurisdiction' => $this->policy->fiscal_jurisdiction->value, 'adjustment_basis' => $this->policy->adjustment_basis?->value])`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/corporate-insurance/premium-adjustments/{id}/settle`

- **Route Name**: `corporate-insurance.premium-adjustments.settle`
- **Action**: `Modules\CorporateInsurance\Http\Controllers\PremiumAdjustmentController@settle`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_insurance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CorporateInsurance\Http\Requests\AdjustmentStepRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `settlement_reference`: `['nullable', 'string', 'max:80']`
    - `posting_date`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\CorporateInsurance\Http\Resources\PremiumAdjustmentResource`
  - `id`: `$this->id`
  - `policy_id`: `$this->policy_id`
  - `fiscal_year`: `(int) $this->fiscal_year`
  - `status`: `$this->status->value`
  - `extracted_data`: `$this->extracted_data`
  - `manual_overrides`: `$this->manual_overrides ?? []`
  - `override_notes`: `$this->override_notes`
  - `components`: `$this->components ?? []`
  - `declared_base`: `(float) $this->declared_base`
  - `computed_premium`: `(float) $this->computed_premium`
  - `minimum_applied`: `(bool) $this->minimum_applied`
  - `final_premium`: `(float) $this->final_premium`
  - `provisional_premium_paid`: `(float) $this->provisional_premium_paid`
  - `adjustment_delta`: `(float) $this->adjustment_delta`
  - `tax_rate`: `(float) $this->tax_rate`
  - `tax_amount`: `(float) $this->tax_amount`
  - `gross_delta`: `(float) $this->gross_delta`
  - `direction`: `$this->direction`
  - `currency`: `$this->currency`
  - `extracted_at`: `$this->extracted_at?->toIso8601String()`
  - `certified_at`: `$this->certified_at?->toIso8601String()`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `settled_at`: `$this->settled_at?->toIso8601String()`
  - `settlement_reference`: `$this->settlement_reference`
  - `accrual_journal_entry_id`: `$this->accrual_journal_entry_id`
  - `accrual_posting_date`: `$this->accrual_posting_date?->toDateString()`
  - `accrual_posted_at`: `$this->accrual_posted_at?->toIso8601String()`
  - `policy`: `$this->whenLoaded('policy', fn(): array => ['id' => (string) $this->policy->id, 'policy_number' => $this->policy->policy_number, 'insurer_name' => $this->policy->insurer_name, 'category' => $this->policy->category->value, 'fiscal_jurisdiction' => $this->policy->fiscal_jurisdiction->value, 'adjustment_basis' => $this->policy->adjustment_basis?->value])`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/corporate-insurance/premium-adjustments/{id}/submit`

- **Route Name**: `corporate-insurance.premium-adjustments.submit`
- **Action**: `Modules\CorporateInsurance\Http\Controllers\PremiumAdjustmentController@submit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:corporate_insurance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\CorporateInsurance\Http\Resources\PremiumAdjustmentResource`
  - `id`: `$this->id`
  - `policy_id`: `$this->policy_id`
  - `fiscal_year`: `(int) $this->fiscal_year`
  - `status`: `$this->status->value`
  - `extracted_data`: `$this->extracted_data`
  - `manual_overrides`: `$this->manual_overrides ?? []`
  - `override_notes`: `$this->override_notes`
  - `components`: `$this->components ?? []`
  - `declared_base`: `(float) $this->declared_base`
  - `computed_premium`: `(float) $this->computed_premium`
  - `minimum_applied`: `(bool) $this->minimum_applied`
  - `final_premium`: `(float) $this->final_premium`
  - `provisional_premium_paid`: `(float) $this->provisional_premium_paid`
  - `adjustment_delta`: `(float) $this->adjustment_delta`
  - `tax_rate`: `(float) $this->tax_rate`
  - `tax_amount`: `(float) $this->tax_amount`
  - `gross_delta`: `(float) $this->gross_delta`
  - `direction`: `$this->direction`
  - `currency`: `$this->currency`
  - `extracted_at`: `$this->extracted_at?->toIso8601String()`
  - `certified_at`: `$this->certified_at?->toIso8601String()`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `settled_at`: `$this->settled_at?->toIso8601String()`
  - `settlement_reference`: `$this->settlement_reference`
  - `accrual_journal_entry_id`: `$this->accrual_journal_entry_id`
  - `accrual_posting_date`: `$this->accrual_posting_date?->toDateString()`
  - `accrual_posted_at`: `$this->accrual_posted_at?->toIso8601String()`
  - `policy`: `$this->whenLoaded('policy', fn(): array => ['id' => (string) $this->policy->id, 'policy_number' => $this->policy->policy_number, 'insurer_name' => $this->policy->insurer_name, 'category' => $this->policy->category->value, 'fiscal_jurisdiction' => $this->policy->fiscal_jurisdiction->value, 'adjustment_basis' => $this->policy->adjustment_basis?->value])`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

