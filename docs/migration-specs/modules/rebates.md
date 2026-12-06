# Modulo: REBATES

Totale endpoint: **32**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `POST` | `/api/v1/rebates/accrual-runs/{id}/reverse` | `api.v1.rebates.accrual-runs.reverse` | `Modules\Rebates\Http\Controllers\SupplierProgramController@reverseRun` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rebates` |
| `GET|HEAD` | `/api/v1/rebates/agreements` | `api.v1.rebates.agreements.index` | `Modules\Rebates\Http\Controllers\AgreementController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rebates` |
| `POST` | `/api/v1/rebates/agreements` | `api.v1.rebates.agreements.store` | `Modules\Rebates\Http\Controllers\AgreementController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rebates` |
| `GET|HEAD` | `/api/v1/rebates/agreements/{id}` | `api.v1.rebates.agreements.show` | `Modules\Rebates\Http\Controllers\AgreementController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rebates` |
| `PUT` | `/api/v1/rebates/agreements/{id}` | `api.v1.rebates.agreements.update` | `Modules\Rebates\Http\Controllers\AgreementController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rebates` |
| `DELETE` | `/api/v1/rebates/agreements/{id}` | `api.v1.rebates.agreements.destroy` | `Modules\Rebates\Http\Controllers\AgreementController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rebates` |
| `GET|HEAD` | `/api/v1/rebates/agreements/{id}/accrual-runs` | `api.v1.rebates.agreements.accrual-runs.index` | `Modules\Rebates\Http\Controllers\SupplierProgramController@runs` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rebates` |
| `POST` | `/api/v1/rebates/agreements/{id}/accrual-runs` | `api.v1.rebates.agreements.accrual-runs.store` | `Modules\Rebates\Http\Controllers\SupplierProgramController@createRun` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rebates` |
| `GET|HEAD` | `/api/v1/rebates/agreements/{id}/accruals` | `api.v1.rebates.agreements.accruals` | `Modules\Rebates\Http\Controllers\AgreementController@accruals` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rebates` |
| `POST` | `/api/v1/rebates/agreements/{id}/activate` | `api.v1.rebates.agreements.activate` | `Modules\Rebates\Http\Controllers\AgreementController@activate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rebates` |
| `POST` | `/api/v1/rebates/agreements/{id}/calculate` | `api.v1.rebates.agreements.calculate` | `Modules\Rebates\Http\Controllers\AgreementController@calculate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rebates` |
| `POST` | `/api/v1/rebates/agreements/{id}/close` | `api.v1.rebates.agreements.close` | `Modules\Rebates\Http\Controllers\AgreementController@close` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rebates` |
| `GET|HEAD` | `/api/v1/rebates/agreements/{id}/contributions` | `api.v1.rebates.agreements.contributions.index` | `Modules\Rebates\Http\Controllers\SupplierProgramController@contributions` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rebates` |
| `POST` | `/api/v1/rebates/agreements/{id}/contributions` | `api.v1.rebates.agreements.contributions.store` | `Modules\Rebates\Http\Controllers\SupplierProgramController@storeContribution` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rebates` |
| `GET|HEAD` | `/api/v1/rebates/agreements/{id}/progress` | `api.v1.rebates.agreements.progress` | `Modules\Rebates\Http\Controllers\SupplierProgramController@progress` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rebates` |
| `POST` | `/api/v1/rebates/agreements/{id}/settle` | `api.v1.rebates.agreements.settle` | `Modules\Rebates\Http\Controllers\AgreementController@settle` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rebates` |
| `POST` | `/api/v1/rebates/agreements/{id}/settlement-proposals` | `api.v1.rebates.agreements.settlement-proposals.store` | `Modules\Rebates\Http\Controllers\SettlementProposalController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rebates` |
| `PUT` | `/api/v1/rebates/contributions/{id}` | `api.v1.rebates.contributions.update` | `Modules\Rebates\Http\Controllers\SupplierProgramController@updateContribution` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rebates` |
| `DELETE` | `/api/v1/rebates/contributions/{id}` | `api.v1.rebates.contributions.destroy` | `Modules\Rebates\Http\Controllers\SupplierProgramController@destroyContribution` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rebates` |
| `GET|HEAD` | `/api/v1/rebates/dashboard` | `api.v1.rebates.dashboard` | `Modules\Rebates\Http\Controllers\SettlementController@summary` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rebates` |
| `GET|HEAD` | `/api/v1/rebates/promotions` | `api.v1.rebates.promotions.index` | `Modules\Rebates\Http\Controllers\PromotionController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rebates` |
| `POST` | `/api/v1/rebates/promotions` | `api.v1.rebates.promotions.store` | `Modules\Rebates\Http\Controllers\PromotionController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rebates` |
| `GET|HEAD` | `/api/v1/rebates/promotions/{id}` | `api.v1.rebates.promotions.show` | `Modules\Rebates\Http\Controllers\PromotionController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rebates` |
| `PUT` | `/api/v1/rebates/promotions/{id}` | `api.v1.rebates.promotions.update` | `Modules\Rebates\Http\Controllers\PromotionController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rebates` |
| `DELETE` | `/api/v1/rebates/promotions/{id}` | `api.v1.rebates.promotions.destroy` | `Modules\Rebates\Http\Controllers\PromotionController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rebates` |
| `GET|HEAD` | `/api/v1/rebates/settlement-proposals` | `api.v1.rebates.settlement-proposals.index` | `Modules\Rebates\Http\Controllers\SettlementProposalController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rebates` |
| `GET|HEAD` | `/api/v1/rebates/settlement-proposals/{id}` | `api.v1.rebates.settlement-proposals.show` | `Modules\Rebates\Http\Controllers\SettlementProposalController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rebates` |
| `POST` | `/api/v1/rebates/settlement-proposals/{id}/approve` | `api.v1.rebates.settlement-proposals.approve` | `Modules\Rebates\Http\Controllers\SettlementProposalController@approve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rebates` |
| `POST` | `/api/v1/rebates/settlement-proposals/{id}/cancel` | `api.v1.rebates.settlement-proposals.cancel` | `Modules\Rebates\Http\Controllers\SettlementProposalController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rebates` |
| `POST` | `/api/v1/rebates/settlement-proposals/{id}/execute` | `api.v1.rebates.settlement-proposals.execute` | `Modules\Rebates\Http\Controllers\SettlementProposalController@execute` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rebates` |
| `POST` | `/api/v1/rebates/settlement-proposals/{id}/submit` | `api.v1.rebates.settlement-proposals.submit` | `Modules\Rebates\Http\Controllers\SettlementProposalController@submit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rebates` |
| `GET|HEAD` | `/api/v1/rebates/settlements` | `api.v1.rebates.settlements.index` | `Modules\Rebates\Http\Controllers\SettlementController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rebates` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `POST /api/v1/rebates/accrual-runs/{id}/reverse`

- **Route Name**: `api.v1.rebates.accrual-runs.reverse`
- **Action**: `Modules\Rebates\Http\Controllers\SupplierProgramController@reverseRun`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rebates`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Rebates\Http\Requests\ReverseRunRequest`
  - **Regole**:
    - `reason`: `['required', 'string', 'max:200']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Rebates\Http\Resources\AccrualRunResource`
  - `id`: `$this->id`
  - `agreement_id`: `$this->agreement_id`
  - `period_start`: `$this->period_start->toDateString()`
  - `period_end`: `$this->period_end->toDateString()`
  - `status`: `$this->status`
  - `base_amount`: `$this->base_amount`
  - `cumulative_rebate`: `$this->cumulative_rebate`
  - `delta_amount`: `$this->delta_amount`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `reversal_journal_entry_id`: `$this->reversal_journal_entry_id`
  - `reversed_at`: `$this->reversed_at?->toIso8601String()`
  - `reversal_reason`: `$this->reversal_reason`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(static fn($line): array => ['passive_invoice_id' => $line->passive_invoice_id, 'invoice_number' => $line->invoice_number, 'document_type' => $line->document_type, 'invoice_date' => $line->invoice_date?->toDateString(), 'net_amount' => $line->net_amount])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $run`
- **Service / Action Calls**: `$this->runs->reverse()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/rebates/agreements`

- **Route Name**: `api.v1.rebates.agreements.index`
- **Action**: `Modules\Rebates\Http\Controllers\AgreementController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rebates`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `direction`: `['nullable', 'in:' . implode(',', RebateAgreement::Directions)]`
  - `status`: `['nullable', 'in:' . implode(',', RebateAgreement::Statuses)]`
  - `contact_id`: `['nullable', 'uuid']`
  - `search`: `['nullable', 'string', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Rebates\Http\Resources\AgreementResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `direction`: `$this->direction`
  - `contact_id`: `$this->contact_id`
  - `contact_name`: `$this->whenLoaded('contact', fn(): ?string => $this->contact === null ? null : $this->contactName())`
  - `tier_mode`: `$this->tier_mode`
  - `starts_on`: `$this->starts_on->toDateString()`
  - `ends_on`: `$this->ends_on->toDateString()`
  - `currency`: `$this->currency`
  - `status`: `$this->status`
  - `notes`: `$this->notes`
  - `rebate_type`: `$this->rebate_type`
  - `supplier_contract_id`: `$this->supplier_contract_id`
  - `fixed_bonus_target`: `$this->fixed_bonus_target`
  - `fixed_bonus_amount`: `$this->fixed_bonus_amount`
  - `accrual_frequency`: `$this->accrual_frequency`
  - `accrual_account_id`: `$this->accrual_account_id`
  - `income_account_id`: `$this->income_account_id`
  - `version`: `$this->version`
  - `contributions`: `ContributionResource::collection($this->whenLoaded('contributions'))`
  - `tiers`: `TierResource::collection($this->whenLoaded('tiers'))`
  - `open_rebate`: `$this->when(array_key_exists('open_rebate_sum', $this->resource->getAttributes()), fn(): string => number_format((float) $this->resource->getAttribute('open_rebate_sum'), 2, '.', ''))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Rebates\Http\Resources\ContributionResource`**:
    - `id`: `$this->id`
    - `agreement_id`: `$this->agreement_id`
    - `kind`: `$this->kind`
    - `description`: `$this->description`
    - `amount`: `$this->amount`
    - `due_on`: `$this->due_on->toDateString()`
    - `status`: `$this->status`
    - `accrual_id`: `$this->accrual_id`
  - **Nested Resource `Modules\Rebates\Http\Resources\TierResource`**:
    - `id`: `$this->id`
    - `threshold_amount`: `$this->threshold_amount`
    - `rate_percent`: `$this->rate_percent`
    - `flat_amount`: `$this->flat_amount`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', RebateAgreement::class`
- **Eager Loading (`with`/`load`)**: `['tiers', 'contact']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/rebates/agreements`

- **Route Name**: `api.v1.rebates.agreements.store`
- **Action**: `Modules\Rebates\Http\Controllers\AgreementController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rebates`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Rebates\Http\Requests\AgreementRequest`
  - **Regole**:
    - `__raw__`: `$rules = $this->forMethod(['code' => ['required', 'string', 'max:40'], 'name' => ['required', 'string', 'max:160'], 'direction' => ['required', Rule::in(RebateAgreement::Directions)], 'contact_id' => ['required', 'uuid', $this->ownRow('contacts')], 'tier_mode' => ['sometimes', Rule::in(RebateAgreement::TierModes)], 'starts_on' => ['required', 'date_format:Y-m-d'], 'ends_on' => ['required', 'date_format:Y-m-d'], 'currency' => ['sometimes', 'string', 'size:3'], 'notes' => ['nullable', 'string', 'max:2000'], 'rebate_type' => ['sometimes', Rule::in(RebateAgreement::RebateTypes)], 'supplier_contract_id' => ['nullable', 'uuid', $this->ownRow('supplier_contracts')], 'fixed_bonus_target' => ['nullable', 'numeric', 'min:0', 'max:9999999999999'], 'fixed_bonus_amount' => ['nullable', 'numeric', 'min:0', 'max:9999999999999'], 'accrual_frequency' => ['sometimes', Rule::in(RebateAgreement::AccrualFrequencies)], 'accrual_account_id' => ['nullable', 'uuid'], 'income_account_id' => ['nullable', 'uuid'], 'version' => ['sometimes', 'integer', 'min:1'], 'tiers' => [Rule::requiredIf(fn(): bool => $this->input('rebate_type', RebateAgreement::TieredVolume) === RebateAgreement::TieredVolume), 'array', 'max:20'], 'tiers.*.threshold_amount' => ['required', 'numeric', 'min:0', 'max:9999999999999'], 'tiers.*.rate_percent' => ['required', 'numeric', 'min:0', 'max:100'], 'tiers.*.flat_amount' => ['nullable', 'numeric', 'min:0', 'max:9999999999999']]);
return $this->isMethod('POST') ? [...$rules, 'ends_on' => ['required', 'date_format:Y-m-d', 'after_or_equal:starts_on']] : $rules;`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Rebates\Http\Resources\AgreementResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `direction`: `$this->direction`
  - `contact_id`: `$this->contact_id`
  - `contact_name`: `$this->whenLoaded('contact', fn(): ?string => $this->contact === null ? null : $this->contactName())`
  - `tier_mode`: `$this->tier_mode`
  - `starts_on`: `$this->starts_on->toDateString()`
  - `ends_on`: `$this->ends_on->toDateString()`
  - `currency`: `$this->currency`
  - `status`: `$this->status`
  - `notes`: `$this->notes`
  - `rebate_type`: `$this->rebate_type`
  - `supplier_contract_id`: `$this->supplier_contract_id`
  - `fixed_bonus_target`: `$this->fixed_bonus_target`
  - `fixed_bonus_amount`: `$this->fixed_bonus_amount`
  - `accrual_frequency`: `$this->accrual_frequency`
  - `accrual_account_id`: `$this->accrual_account_id`
  - `income_account_id`: `$this->income_account_id`
  - `version`: `$this->version`
  - `contributions`: `ContributionResource::collection($this->whenLoaded('contributions'))`
  - `tiers`: `TierResource::collection($this->whenLoaded('tiers'))`
  - `open_rebate`: `$this->when(array_key_exists('open_rebate_sum', $this->resource->getAttributes()), fn(): string => number_format((float) $this->resource->getAttribute('open_rebate_sum'), 2, '.', ''))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Rebates\Http\Resources\ContributionResource`**:
    - `id`: `$this->id`
    - `agreement_id`: `$this->agreement_id`
    - `kind`: `$this->kind`
    - `description`: `$this->description`
    - `amount`: `$this->amount`
    - `due_on`: `$this->due_on->toDateString()`
    - `status`: `$this->status`
    - `accrual_id`: `$this->accrual_id`
  - **Nested Resource `Modules\Rebates\Http\Resources\TierResource`**:
    - `id`: `$this->id`
    - `threshold_amount`: `$this->threshold_amount`
    - `rate_percent`: `$this->rate_percent`
    - `flat_amount`: `$this->flat_amount`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', RebateAgreement::class`
- **Eager Loading (`with`/`load`)**: `'contact'`
- **Service / Action Calls**: `$this->agreements->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/rebates/agreements/{id}`

- **Route Name**: `api.v1.rebates.agreements.show`
- **Action**: `Modules\Rebates\Http\Controllers\AgreementController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rebates`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Rebates\Http\Resources\AgreementResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `direction`: `$this->direction`
  - `contact_id`: `$this->contact_id`
  - `contact_name`: `$this->whenLoaded('contact', fn(): ?string => $this->contact === null ? null : $this->contactName())`
  - `tier_mode`: `$this->tier_mode`
  - `starts_on`: `$this->starts_on->toDateString()`
  - `ends_on`: `$this->ends_on->toDateString()`
  - `currency`: `$this->currency`
  - `status`: `$this->status`
  - `notes`: `$this->notes`
  - `rebate_type`: `$this->rebate_type`
  - `supplier_contract_id`: `$this->supplier_contract_id`
  - `fixed_bonus_target`: `$this->fixed_bonus_target`
  - `fixed_bonus_amount`: `$this->fixed_bonus_amount`
  - `accrual_frequency`: `$this->accrual_frequency`
  - `accrual_account_id`: `$this->accrual_account_id`
  - `income_account_id`: `$this->income_account_id`
  - `version`: `$this->version`
  - `contributions`: `ContributionResource::collection($this->whenLoaded('contributions'))`
  - `tiers`: `TierResource::collection($this->whenLoaded('tiers'))`
  - `open_rebate`: `$this->when(array_key_exists('open_rebate_sum', $this->resource->getAttributes()), fn(): string => number_format((float) $this->resource->getAttribute('open_rebate_sum'), 2, '.', ''))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Rebates\Http\Resources\ContributionResource`**:
    - `id`: `$this->id`
    - `agreement_id`: `$this->agreement_id`
    - `kind`: `$this->kind`
    - `description`: `$this->description`
    - `amount`: `$this->amount`
    - `due_on`: `$this->due_on->toDateString()`
    - `status`: `$this->status`
    - `accrual_id`: `$this->accrual_id`
  - **Nested Resource `Modules\Rebates\Http\Resources\TierResource`**:
    - `id`: `$this->id`
    - `threshold_amount`: `$this->threshold_amount`
    - `rate_percent`: `$this->rate_percent`
    - `flat_amount`: `$this->flat_amount`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $agreement`
- **Eager Loading (`with`/`load`)**: `['tiers', 'contact', 'contributions']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/rebates/agreements/{id}`

- **Route Name**: `api.v1.rebates.agreements.update`
- **Action**: `Modules\Rebates\Http\Controllers\AgreementController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rebates`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Rebates\Http\Requests\AgreementRequest`
  - **Regole**:
    - `__raw__`: `$rules = $this->forMethod(['code' => ['required', 'string', 'max:40'], 'name' => ['required', 'string', 'max:160'], 'direction' => ['required', Rule::in(RebateAgreement::Directions)], 'contact_id' => ['required', 'uuid', $this->ownRow('contacts')], 'tier_mode' => ['sometimes', Rule::in(RebateAgreement::TierModes)], 'starts_on' => ['required', 'date_format:Y-m-d'], 'ends_on' => ['required', 'date_format:Y-m-d'], 'currency' => ['sometimes', 'string', 'size:3'], 'notes' => ['nullable', 'string', 'max:2000'], 'rebate_type' => ['sometimes', Rule::in(RebateAgreement::RebateTypes)], 'supplier_contract_id' => ['nullable', 'uuid', $this->ownRow('supplier_contracts')], 'fixed_bonus_target' => ['nullable', 'numeric', 'min:0', 'max:9999999999999'], 'fixed_bonus_amount' => ['nullable', 'numeric', 'min:0', 'max:9999999999999'], 'accrual_frequency' => ['sometimes', Rule::in(RebateAgreement::AccrualFrequencies)], 'accrual_account_id' => ['nullable', 'uuid'], 'income_account_id' => ['nullable', 'uuid'], 'version' => ['sometimes', 'integer', 'min:1'], 'tiers' => [Rule::requiredIf(fn(): bool => $this->input('rebate_type', RebateAgreement::TieredVolume) === RebateAgreement::TieredVolume), 'array', 'max:20'], 'tiers.*.threshold_amount' => ['required', 'numeric', 'min:0', 'max:9999999999999'], 'tiers.*.rate_percent' => ['required', 'numeric', 'min:0', 'max:100'], 'tiers.*.flat_amount' => ['nullable', 'numeric', 'min:0', 'max:9999999999999']]);
return $this->isMethod('POST') ? [...$rules, 'ends_on' => ['required', 'date_format:Y-m-d', 'after_or_equal:starts_on']] : $rules;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Rebates\Http\Resources\AgreementResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `direction`: `$this->direction`
  - `contact_id`: `$this->contact_id`
  - `contact_name`: `$this->whenLoaded('contact', fn(): ?string => $this->contact === null ? null : $this->contactName())`
  - `tier_mode`: `$this->tier_mode`
  - `starts_on`: `$this->starts_on->toDateString()`
  - `ends_on`: `$this->ends_on->toDateString()`
  - `currency`: `$this->currency`
  - `status`: `$this->status`
  - `notes`: `$this->notes`
  - `rebate_type`: `$this->rebate_type`
  - `supplier_contract_id`: `$this->supplier_contract_id`
  - `fixed_bonus_target`: `$this->fixed_bonus_target`
  - `fixed_bonus_amount`: `$this->fixed_bonus_amount`
  - `accrual_frequency`: `$this->accrual_frequency`
  - `accrual_account_id`: `$this->accrual_account_id`
  - `income_account_id`: `$this->income_account_id`
  - `version`: `$this->version`
  - `contributions`: `ContributionResource::collection($this->whenLoaded('contributions'))`
  - `tiers`: `TierResource::collection($this->whenLoaded('tiers'))`
  - `open_rebate`: `$this->when(array_key_exists('open_rebate_sum', $this->resource->getAttributes()), fn(): string => number_format((float) $this->resource->getAttribute('open_rebate_sum'), 2, '.', ''))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Rebates\Http\Resources\ContributionResource`**:
    - `id`: `$this->id`
    - `agreement_id`: `$this->agreement_id`
    - `kind`: `$this->kind`
    - `description`: `$this->description`
    - `amount`: `$this->amount`
    - `due_on`: `$this->due_on->toDateString()`
    - `status`: `$this->status`
    - `accrual_id`: `$this->accrual_id`
  - **Nested Resource `Modules\Rebates\Http\Resources\TierResource`**:
    - `id`: `$this->id`
    - `threshold_amount`: `$this->threshold_amount`
    - `rate_percent`: `$this->rate_percent`
    - `flat_amount`: `$this->flat_amount`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $agreement`
- **Eager Loading (`with`/`load`)**: `'contact'`
- **Service / Action Calls**: `$this->agreements->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/rebates/agreements/{id}`

- **Route Name**: `api.v1.rebates.agreements.destroy`
- **Action**: `Modules\Rebates\Http\Controllers\AgreementController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rebates`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $agreement`
- **Service / Action Calls**: `$this->agreements->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/rebates/agreements/{id}/accrual-runs`

- **Route Name**: `api.v1.rebates.agreements.accrual-runs.index`
- **Action**: `Modules\Rebates\Http\Controllers\SupplierProgramController@runs`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rebates`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Rebates\Http\Resources\AccrualRunResource`
  - `id`: `$this->id`
  - `agreement_id`: `$this->agreement_id`
  - `period_start`: `$this->period_start->toDateString()`
  - `period_end`: `$this->period_end->toDateString()`
  - `status`: `$this->status`
  - `base_amount`: `$this->base_amount`
  - `cumulative_rebate`: `$this->cumulative_rebate`
  - `delta_amount`: `$this->delta_amount`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `reversal_journal_entry_id`: `$this->reversal_journal_entry_id`
  - `reversed_at`: `$this->reversed_at?->toIso8601String()`
  - `reversal_reason`: `$this->reversal_reason`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(static fn($line): array => ['passive_invoice_id' => $line->passive_invoice_id, 'invoice_number' => $line->invoice_number, 'document_type' => $line->document_type, 'invoice_date' => $line->invoice_date?->toDateString(), 'net_amount' => $line->net_amount])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $agreement`
- **Eager Loading (`with`/`load`)**: `'lines'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/rebates/agreements/{id}/accrual-runs`

- **Route Name**: `api.v1.rebates.agreements.accrual-runs.store`
- **Action**: `Modules\Rebates\Http\Controllers\SupplierProgramController@createRun`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rebates`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Rebates\Http\Requests\AccrualRunRequest`
  - **Regole**:
    - `period_end`: `['nullable', 'date_format:Y-m-d']`
    - `period_start`: `['nullable', 'date_format:Y-m-d', 'before_or_equal:period_end']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Rebates\Http\Resources\AccrualRunResource`
  - `id`: `$this->id`
  - `agreement_id`: `$this->agreement_id`
  - `period_start`: `$this->period_start->toDateString()`
  - `period_end`: `$this->period_end->toDateString()`
  - `status`: `$this->status`
  - `base_amount`: `$this->base_amount`
  - `cumulative_rebate`: `$this->cumulative_rebate`
  - `delta_amount`: `$this->delta_amount`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `reversal_journal_entry_id`: `$this->reversal_journal_entry_id`
  - `reversed_at`: `$this->reversed_at?->toIso8601String()`
  - `reversal_reason`: `$this->reversal_reason`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(static fn($line): array => ['passive_invoice_id' => $line->passive_invoice_id, 'invoice_number' => $line->invoice_number, 'document_type' => $line->document_type, 'invoice_date' => $line->invoice_date?->toDateString(), 'net_amount' => $line->net_amount])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $agreement`
- **Eager Loading (`with`/`load`)**: `'tiers'`
- **Service / Action Calls**: `$this->runs->run()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/rebates/agreements/{id}/accruals`

- **Route Name**: `api.v1.rebates.agreements.accruals`
- **Action**: `Modules\Rebates\Http\Controllers\AgreementController@accruals`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rebates`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Rebates\Http\Resources\AccrualResource`
  - `id`: `$this->id`
  - `agreement_id`: `$this->agreement_id`
  - `as_of`: `$this->as_of->toDateString()`
  - `base_amount`: `$this->base_amount`
  - `cumulative_rebate`: `$this->cumulative_rebate`
  - `rebate_amount`: `$this->rebate_amount`
  - `applied_rate_percent`: `$this->applied_rate_percent`
  - `status`: `$this->status`
  - `settlement_id`: `$this->settlement_id`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $agreement`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/rebates/agreements/{id}/activate`

- **Route Name**: `api.v1.rebates.agreements.activate`
- **Action**: `Modules\Rebates\Http\Controllers\AgreementController@activate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rebates`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Rebates\Http\Resources\AgreementResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `direction`: `$this->direction`
  - `contact_id`: `$this->contact_id`
  - `contact_name`: `$this->whenLoaded('contact', fn(): ?string => $this->contact === null ? null : $this->contactName())`
  - `tier_mode`: `$this->tier_mode`
  - `starts_on`: `$this->starts_on->toDateString()`
  - `ends_on`: `$this->ends_on->toDateString()`
  - `currency`: `$this->currency`
  - `status`: `$this->status`
  - `notes`: `$this->notes`
  - `rebate_type`: `$this->rebate_type`
  - `supplier_contract_id`: `$this->supplier_contract_id`
  - `fixed_bonus_target`: `$this->fixed_bonus_target`
  - `fixed_bonus_amount`: `$this->fixed_bonus_amount`
  - `accrual_frequency`: `$this->accrual_frequency`
  - `accrual_account_id`: `$this->accrual_account_id`
  - `income_account_id`: `$this->income_account_id`
  - `version`: `$this->version`
  - `contributions`: `ContributionResource::collection($this->whenLoaded('contributions'))`
  - `tiers`: `TierResource::collection($this->whenLoaded('tiers'))`
  - `open_rebate`: `$this->when(array_key_exists('open_rebate_sum', $this->resource->getAttributes()), fn(): string => number_format((float) $this->resource->getAttribute('open_rebate_sum'), 2, '.', ''))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Rebates\Http\Resources\ContributionResource`**:
    - `id`: `$this->id`
    - `agreement_id`: `$this->agreement_id`
    - `kind`: `$this->kind`
    - `description`: `$this->description`
    - `amount`: `$this->amount`
    - `due_on`: `$this->due_on->toDateString()`
    - `status`: `$this->status`
    - `accrual_id`: `$this->accrual_id`
  - **Nested Resource `Modules\Rebates\Http\Resources\TierResource`**:
    - `id`: `$this->id`
    - `threshold_amount`: `$this->threshold_amount`
    - `rate_percent`: `$this->rate_percent`
    - `flat_amount`: `$this->flat_amount`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $agreement`
- **Service / Action Calls**: `$this->agreements->activate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/rebates/agreements/{id}/calculate`

- **Route Name**: `api.v1.rebates.agreements.calculate`
- **Action**: `Modules\Rebates\Http\Controllers\AgreementController@calculate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rebates`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Rebates\Http\Requests\CalculateRequest`
  - **Regole**:
    - `as_of`: `['nullable', 'date_format:Y-m-d']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Rebates\Http\Resources\AccrualResource`
  - `id`: `$this->id`
  - `agreement_id`: `$this->agreement_id`
  - `as_of`: `$this->as_of->toDateString()`
  - `base_amount`: `$this->base_amount`
  - `cumulative_rebate`: `$this->cumulative_rebate`
  - `rebate_amount`: `$this->rebate_amount`
  - `applied_rate_percent`: `$this->applied_rate_percent`
  - `status`: `$this->status`
  - `settlement_id`: `$this->settlement_id`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $agreement`
- **Service / Action Calls**: `$this->accruals->calculate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/rebates/agreements/{id}/close`

- **Route Name**: `api.v1.rebates.agreements.close`
- **Action**: `Modules\Rebates\Http\Controllers\AgreementController@close`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rebates`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Rebates\Http\Resources\AgreementResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `direction`: `$this->direction`
  - `contact_id`: `$this->contact_id`
  - `contact_name`: `$this->whenLoaded('contact', fn(): ?string => $this->contact === null ? null : $this->contactName())`
  - `tier_mode`: `$this->tier_mode`
  - `starts_on`: `$this->starts_on->toDateString()`
  - `ends_on`: `$this->ends_on->toDateString()`
  - `currency`: `$this->currency`
  - `status`: `$this->status`
  - `notes`: `$this->notes`
  - `rebate_type`: `$this->rebate_type`
  - `supplier_contract_id`: `$this->supplier_contract_id`
  - `fixed_bonus_target`: `$this->fixed_bonus_target`
  - `fixed_bonus_amount`: `$this->fixed_bonus_amount`
  - `accrual_frequency`: `$this->accrual_frequency`
  - `accrual_account_id`: `$this->accrual_account_id`
  - `income_account_id`: `$this->income_account_id`
  - `version`: `$this->version`
  - `contributions`: `ContributionResource::collection($this->whenLoaded('contributions'))`
  - `tiers`: `TierResource::collection($this->whenLoaded('tiers'))`
  - `open_rebate`: `$this->when(array_key_exists('open_rebate_sum', $this->resource->getAttributes()), fn(): string => number_format((float) $this->resource->getAttribute('open_rebate_sum'), 2, '.', ''))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Rebates\Http\Resources\ContributionResource`**:
    - `id`: `$this->id`
    - `agreement_id`: `$this->agreement_id`
    - `kind`: `$this->kind`
    - `description`: `$this->description`
    - `amount`: `$this->amount`
    - `due_on`: `$this->due_on->toDateString()`
    - `status`: `$this->status`
    - `accrual_id`: `$this->accrual_id`
  - **Nested Resource `Modules\Rebates\Http\Resources\TierResource`**:
    - `id`: `$this->id`
    - `threshold_amount`: `$this->threshold_amount`
    - `rate_percent`: `$this->rate_percent`
    - `flat_amount`: `$this->flat_amount`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $agreement`
- **Service / Action Calls**: `$this->agreements->close()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/rebates/agreements/{id}/contributions`

- **Route Name**: `api.v1.rebates.agreements.contributions.index`
- **Action**: `Modules\Rebates\Http\Controllers\SupplierProgramController@contributions`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rebates`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Rebates\Http\Resources\ContributionResource`
  - `id`: `$this->id`
  - `agreement_id`: `$this->agreement_id`
  - `kind`: `$this->kind`
  - `description`: `$this->description`
  - `amount`: `$this->amount`
  - `due_on`: `$this->due_on->toDateString()`
  - `status`: `$this->status`
  - `accrual_id`: `$this->accrual_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $agreement`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/rebates/agreements/{id}/contributions`

- **Route Name**: `api.v1.rebates.agreements.contributions.store`
- **Action**: `Modules\Rebates\Http\Controllers\SupplierProgramController@storeContribution`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rebates`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Rebates\Http\Requests\ContributionRequest`
  - **Regole**:
    - `__raw__`: `return $this->forMethod(['kind' => ['required', Rule::in(RebateContribution::Kinds)], 'description' => ['required', 'string', 'max:200'], 'amount' => ['required', 'numeric', 'gt:0', 'max:9999999999999'], 'due_on' => ['required', 'date_format:Y-m-d']]);`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Rebates\Http\Resources\ContributionResource`
  - `id`: `$this->id`
  - `agreement_id`: `$this->agreement_id`
  - `kind`: `$this->kind`
  - `description`: `$this->description`
  - `amount`: `$this->amount`
  - `due_on`: `$this->due_on->toDateString()`
  - `status`: `$this->status`
  - `accrual_id`: `$this->accrual_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $agreement`
- **Service / Action Calls**: `$this->contributions->add()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/rebates/agreements/{id}/progress`

- **Route Name**: `api.v1.rebates.agreements.progress`
- **Action**: `Modules\Rebates\Http\Controllers\SupplierProgramController@progress`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rebates`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `as_of`: `['nullable', 'date_format:Y-m-d']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $this->progress->progress($agreement, Carbon::parse((string) ($filters['as_of'] ?? now()->toDateString())))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $agreement`
- **Eager Loading (`with`/`load`)**: `'tiers'`
- **Service / Action Calls**: `$this->progress->progress()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/rebates/agreements/{id}/settle`

- **Route Name**: `api.v1.rebates.agreements.settle`
- **Action**: `Modules\Rebates\Http\Controllers\AgreementController@settle`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rebates`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Rebates\Http\Requests\SettleRequest`
  - **Regole**:
    - `tax_rate`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `settled_on`: `['nullable', 'date_format:Y-m-d']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Rebates\Http\Resources\SettlementResource`
  - `id`: `$this->id`
  - `agreement_id`: `$this->agreement_id`
  - `agreement`: `$this->whenLoaded('agreement', fn(): array => ['id' => $this->agreement->id, 'code' => $this->agreement->code, 'name' => $this->agreement->name, 'direction' => $this->agreement->direction])`
  - `amount`: `$this->amount`
  - `currency`: `$this->currency`
  - `settlement_type`: `$this->settlement_type`
  - `credit_note_id`: `$this->credit_note_id`
  - `settled_on`: `$this->settled_on->toDateString()`
  - `notes`: `$this->notes`
  - `status`: `$this->status ?? RebateSettlement::Settled`
  - `execution_mode`: `$this->execution_mode`
  - `gross_amount`: `$this->gross_amount`
  - `tax_rate`: `$this->tax_rate`
  - `tax_amount`: `$this->tax_amount`
  - `document_id`: `$this->credit_note_id`
  - `passive_invoice_id`: `$this->passive_invoice_id`
  - `set_off_amount`: `$this->set_off_amount`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `version`: `$this->version ?? 1`
  - `lines`: `SettlementLineResource::collection($this->whenLoaded('lines'))`
  - `accruals`: `AccrualResource::collection($this->whenLoaded('accruals'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\Rebates\Http\Resources\SettlementLineResource`**:
    - `id`: `$this->id`
    - `line_type`: `$this->line_type`
    - `passive_invoice_id`: `$this->passive_invoice_id`
    - `reference`: `$this->reference`
    - `reference_date`: `$this->reference_date?->toDateString()`
    - `net_amount`: `$this->net_amount`
    - `rebate_amount`: `$this->rebate_amount`
  - **Nested Resource `Modules\Rebates\Http\Resources\AccrualResource`**:
    - `id`: `$this->id`
    - `agreement_id`: `$this->agreement_id`
    - `as_of`: `$this->as_of->toDateString()`
    - `base_amount`: `$this->base_amount`
    - `cumulative_rebate`: `$this->cumulative_rebate`
    - `rebate_amount`: `$this->rebate_amount`
    - `applied_rate_percent`: `$this->applied_rate_percent`
    - `status`: `$this->status`
    - `settlement_id`: `$this->settlement_id`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $agreement`
- **Eager Loading (`with`/`load`)**: `'agreement'`
- **Service / Action Calls**: `$this->accruals->settle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/rebates/agreements/{id}/settlement-proposals`

- **Route Name**: `api.v1.rebates.agreements.settlement-proposals.store`
- **Action**: `Modules\Rebates\Http\Controllers\SettlementProposalController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rebates`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Rebates\Http\Requests\ProposalRequest`
  - **Regole**:
    - `execution_mode`: `['required', Rule::in(RebateSettlement::ExecutionModes)]`
    - `tax_rate`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `passive_invoice_id`: `['nullable', 'uuid', Rule::requiredIf(fn(): bool => $this->input('execution_mode') === RebateSettlement::ApSetOff), $this->ownRow('passive_invoices')]`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Rebates\Http\Resources\SettlementResource`
  - `id`: `$this->id`
  - `agreement_id`: `$this->agreement_id`
  - `agreement`: `$this->whenLoaded('agreement', fn(): array => ['id' => $this->agreement->id, 'code' => $this->agreement->code, 'name' => $this->agreement->name, 'direction' => $this->agreement->direction])`
  - `amount`: `$this->amount`
  - `currency`: `$this->currency`
  - `settlement_type`: `$this->settlement_type`
  - `credit_note_id`: `$this->credit_note_id`
  - `settled_on`: `$this->settled_on->toDateString()`
  - `notes`: `$this->notes`
  - `status`: `$this->status ?? RebateSettlement::Settled`
  - `execution_mode`: `$this->execution_mode`
  - `gross_amount`: `$this->gross_amount`
  - `tax_rate`: `$this->tax_rate`
  - `tax_amount`: `$this->tax_amount`
  - `document_id`: `$this->credit_note_id`
  - `passive_invoice_id`: `$this->passive_invoice_id`
  - `set_off_amount`: `$this->set_off_amount`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `version`: `$this->version ?? 1`
  - `lines`: `SettlementLineResource::collection($this->whenLoaded('lines'))`
  - `accruals`: `AccrualResource::collection($this->whenLoaded('accruals'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\Rebates\Http\Resources\SettlementLineResource`**:
    - `id`: `$this->id`
    - `line_type`: `$this->line_type`
    - `passive_invoice_id`: `$this->passive_invoice_id`
    - `reference`: `$this->reference`
    - `reference_date`: `$this->reference_date?->toDateString()`
    - `net_amount`: `$this->net_amount`
    - `rebate_amount`: `$this->rebate_amount`
  - **Nested Resource `Modules\Rebates\Http\Resources\AccrualResource`**:
    - `id`: `$this->id`
    - `agreement_id`: `$this->agreement_id`
    - `as_of`: `$this->as_of->toDateString()`
    - `base_amount`: `$this->base_amount`
    - `cumulative_rebate`: `$this->cumulative_rebate`
    - `rebate_amount`: `$this->rebate_amount`
    - `applied_rate_percent`: `$this->applied_rate_percent`
    - `status`: `$this->status`
    - `settlement_id`: `$this->settlement_id`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $agreement`
- **Service / Action Calls**: `$this->proposals->propose()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `PUT /api/v1/rebates/contributions/{id}`

- **Route Name**: `api.v1.rebates.contributions.update`
- **Action**: `Modules\Rebates\Http\Controllers\SupplierProgramController@updateContribution`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rebates`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Rebates\Http\Requests\ContributionRequest`
  - **Regole**:
    - `__raw__`: `return $this->forMethod(['kind' => ['required', Rule::in(RebateContribution::Kinds)], 'description' => ['required', 'string', 'max:200'], 'amount' => ['required', 'numeric', 'gt:0', 'max:9999999999999'], 'due_on' => ['required', 'date_format:Y-m-d']]);`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Rebates\Http\Resources\ContributionResource`
  - `id`: `$this->id`
  - `agreement_id`: `$this->agreement_id`
  - `kind`: `$this->kind`
  - `description`: `$this->description`
  - `amount`: `$this->amount`
  - `due_on`: `$this->due_on->toDateString()`
  - `status`: `$this->status`
  - `accrual_id`: `$this->accrual_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $contribution`
- **Service / Action Calls**: `$this->contributions->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/rebates/contributions/{id}`

- **Route Name**: `api.v1.rebates.contributions.destroy`
- **Action**: `Modules\Rebates\Http\Controllers\SupplierProgramController@destroyContribution`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rebates`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $contribution`
- **Service / Action Calls**: `$this->contributions->remove()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/rebates/dashboard`

- **Route Name**: `api.v1.rebates.dashboard`
- **Action**: `Modules\Rebates\Http\Controllers\SettlementController@summary`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rebates`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $this->dashboard->summary($this->tenantId(), Carbon::today())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', RebateAgreement::class`
- **Service / Action Calls**: `$this->dashboard->summary()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/rebates/promotions`

- **Route Name**: `api.v1.rebates.promotions.index`
- **Action**: `Modules\Rebates\Http\Controllers\PromotionController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rebates`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `state`: `['nullable', 'in:active,scheduled,expired,inactive']`
  - `on`: `['nullable', 'date_format:Y-m-d']`
  - `product_id`: `['nullable', 'uuid']`
  - `contact_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Rebates\Http\Resources\PromotionResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `discount_type`: `$this->discount_type`
  - `discount_value`: `$this->discount_value`
  - `product_id`: `$this->product_id`
  - `contact_id`: `$this->contact_id`
  - `min_quantity`: `$this->min_quantity`
  - `starts_on`: `$this->starts_on->toDateString()`
  - `ends_on`: `$this->ends_on->toDateString()`
  - `is_active`: `$this->is_active`
  - `state`: `$this->stateOn(Carbon::today())`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', RebatePromotion::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/rebates/promotions`

- **Route Name**: `api.v1.rebates.promotions.store`
- **Action**: `Modules\Rebates\Http\Controllers\PromotionController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rebates`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Rebates\Http\Requests\PromotionRequest`
  - **Regole**:
    - `__raw__`: `$rules = $this->forMethod(['code' => ['required', 'string', 'max:40'], 'name' => ['required', 'string', 'max:160'], 'discount_type' => ['required', Rule::in(RebatePromotion::DiscountTypes)], 'discount_value' => ['required', 'numeric', 'gt:0', 'max:9999999999'], 'product_id' => ['nullable', 'uuid', $this->ownRow('products')], 'contact_id' => ['nullable', 'uuid', $this->ownRow('contacts')], 'min_quantity' => ['nullable', 'numeric', 'gt:0', 'max:99999999'], 'starts_on' => ['required', 'date_format:Y-m-d'], 'ends_on' => ['required', 'date_format:Y-m-d'], 'is_active' => ['sometimes', 'boolean'], 'notes' => ['nullable', 'string', 'max:2000']]);
return $this->isMethod('POST') ? [...$rules, 'ends_on' => ['required', 'date_format:Y-m-d', 'after_or_equal:starts_on']] : $rules;`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Rebates\Http\Resources\PromotionResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `discount_type`: `$this->discount_type`
  - `discount_value`: `$this->discount_value`
  - `product_id`: `$this->product_id`
  - `contact_id`: `$this->contact_id`
  - `min_quantity`: `$this->min_quantity`
  - `starts_on`: `$this->starts_on->toDateString()`
  - `ends_on`: `$this->ends_on->toDateString()`
  - `is_active`: `$this->is_active`
  - `state`: `$this->stateOn(Carbon::today())`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', RebatePromotion::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/rebates/promotions/{id}`

- **Route Name**: `api.v1.rebates.promotions.show`
- **Action**: `Modules\Rebates\Http\Controllers\PromotionController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rebates`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Rebates\Http\Resources\PromotionResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `discount_type`: `$this->discount_type`
  - `discount_value`: `$this->discount_value`
  - `product_id`: `$this->product_id`
  - `contact_id`: `$this->contact_id`
  - `min_quantity`: `$this->min_quantity`
  - `starts_on`: `$this->starts_on->toDateString()`
  - `ends_on`: `$this->ends_on->toDateString()`
  - `is_active`: `$this->is_active`
  - `state`: `$this->stateOn(Carbon::today())`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $promotion`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/rebates/promotions/{id}`

- **Route Name**: `api.v1.rebates.promotions.update`
- **Action**: `Modules\Rebates\Http\Controllers\PromotionController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rebates`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Rebates\Http\Requests\PromotionRequest`
  - **Regole**:
    - `__raw__`: `$rules = $this->forMethod(['code' => ['required', 'string', 'max:40'], 'name' => ['required', 'string', 'max:160'], 'discount_type' => ['required', Rule::in(RebatePromotion::DiscountTypes)], 'discount_value' => ['required', 'numeric', 'gt:0', 'max:9999999999'], 'product_id' => ['nullable', 'uuid', $this->ownRow('products')], 'contact_id' => ['nullable', 'uuid', $this->ownRow('contacts')], 'min_quantity' => ['nullable', 'numeric', 'gt:0', 'max:99999999'], 'starts_on' => ['required', 'date_format:Y-m-d'], 'ends_on' => ['required', 'date_format:Y-m-d'], 'is_active' => ['sometimes', 'boolean'], 'notes' => ['nullable', 'string', 'max:2000']]);
return $this->isMethod('POST') ? [...$rules, 'ends_on' => ['required', 'date_format:Y-m-d', 'after_or_equal:starts_on']] : $rules;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Rebates\Http\Resources\PromotionResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `discount_type`: `$this->discount_type`
  - `discount_value`: `$this->discount_value`
  - `product_id`: `$this->product_id`
  - `contact_id`: `$this->contact_id`
  - `min_quantity`: `$this->min_quantity`
  - `starts_on`: `$this->starts_on->toDateString()`
  - `ends_on`: `$this->ends_on->toDateString()`
  - `is_active`: `$this->is_active`
  - `state`: `$this->stateOn(Carbon::today())`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $promotion`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (isset($data['code']))`
  - Branch: `if ($promotion->ends_on->lt($promotion->starts_on))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/rebates/promotions/{id}`

- **Route Name**: `api.v1.rebates.promotions.destroy`
- **Action**: `Modules\Rebates\Http\Controllers\PromotionController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rebates`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $promotion`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/rebates/settlement-proposals`

- **Route Name**: `api.v1.rebates.settlement-proposals.index`
- **Action**: `Modules\Rebates\Http\Controllers\SettlementProposalController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rebates`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `agreement_id`: `['nullable', 'uuid']`
  - `status`: `['nullable', 'in:' . implode(',', RebateSettlement::Statuses)]`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Rebates\Http\Resources\SettlementResource`
  - `id`: `$this->id`
  - `agreement_id`: `$this->agreement_id`
  - `agreement`: `$this->whenLoaded('agreement', fn(): array => ['id' => $this->agreement->id, 'code' => $this->agreement->code, 'name' => $this->agreement->name, 'direction' => $this->agreement->direction])`
  - `amount`: `$this->amount`
  - `currency`: `$this->currency`
  - `settlement_type`: `$this->settlement_type`
  - `credit_note_id`: `$this->credit_note_id`
  - `settled_on`: `$this->settled_on->toDateString()`
  - `notes`: `$this->notes`
  - `status`: `$this->status ?? RebateSettlement::Settled`
  - `execution_mode`: `$this->execution_mode`
  - `gross_amount`: `$this->gross_amount`
  - `tax_rate`: `$this->tax_rate`
  - `tax_amount`: `$this->tax_amount`
  - `document_id`: `$this->credit_note_id`
  - `passive_invoice_id`: `$this->passive_invoice_id`
  - `set_off_amount`: `$this->set_off_amount`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `version`: `$this->version ?? 1`
  - `lines`: `SettlementLineResource::collection($this->whenLoaded('lines'))`
  - `accruals`: `AccrualResource::collection($this->whenLoaded('accruals'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\Rebates\Http\Resources\SettlementLineResource`**:
    - `id`: `$this->id`
    - `line_type`: `$this->line_type`
    - `passive_invoice_id`: `$this->passive_invoice_id`
    - `reference`: `$this->reference`
    - `reference_date`: `$this->reference_date?->toDateString()`
    - `net_amount`: `$this->net_amount`
    - `rebate_amount`: `$this->rebate_amount`
  - **Nested Resource `Modules\Rebates\Http\Resources\AccrualResource`**:
    - `id`: `$this->id`
    - `agreement_id`: `$this->agreement_id`
    - `as_of`: `$this->as_of->toDateString()`
    - `base_amount`: `$this->base_amount`
    - `cumulative_rebate`: `$this->cumulative_rebate`
    - `rebate_amount`: `$this->rebate_amount`
    - `applied_rate_percent`: `$this->applied_rate_percent`
    - `status`: `$this->status`
    - `settlement_id`: `$this->settlement_id`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', RebateSettlement::class`
- **Eager Loading (`with`/`load`)**: `['agreement', 'lines']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/rebates/settlement-proposals/{id}`

- **Route Name**: `api.v1.rebates.settlement-proposals.show`
- **Action**: `Modules\Rebates\Http\Controllers\SettlementProposalController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rebates`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Rebates\Http\Resources\SettlementResource`
  - `id`: `$this->id`
  - `agreement_id`: `$this->agreement_id`
  - `agreement`: `$this->whenLoaded('agreement', fn(): array => ['id' => $this->agreement->id, 'code' => $this->agreement->code, 'name' => $this->agreement->name, 'direction' => $this->agreement->direction])`
  - `amount`: `$this->amount`
  - `currency`: `$this->currency`
  - `settlement_type`: `$this->settlement_type`
  - `credit_note_id`: `$this->credit_note_id`
  - `settled_on`: `$this->settled_on->toDateString()`
  - `notes`: `$this->notes`
  - `status`: `$this->status ?? RebateSettlement::Settled`
  - `execution_mode`: `$this->execution_mode`
  - `gross_amount`: `$this->gross_amount`
  - `tax_rate`: `$this->tax_rate`
  - `tax_amount`: `$this->tax_amount`
  - `document_id`: `$this->credit_note_id`
  - `passive_invoice_id`: `$this->passive_invoice_id`
  - `set_off_amount`: `$this->set_off_amount`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `version`: `$this->version ?? 1`
  - `lines`: `SettlementLineResource::collection($this->whenLoaded('lines'))`
  - `accruals`: `AccrualResource::collection($this->whenLoaded('accruals'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\Rebates\Http\Resources\SettlementLineResource`**:
    - `id`: `$this->id`
    - `line_type`: `$this->line_type`
    - `passive_invoice_id`: `$this->passive_invoice_id`
    - `reference`: `$this->reference`
    - `reference_date`: `$this->reference_date?->toDateString()`
    - `net_amount`: `$this->net_amount`
    - `rebate_amount`: `$this->rebate_amount`
  - **Nested Resource `Modules\Rebates\Http\Resources\AccrualResource`**:
    - `id`: `$this->id`
    - `agreement_id`: `$this->agreement_id`
    - `as_of`: `$this->as_of->toDateString()`
    - `base_amount`: `$this->base_amount`
    - `cumulative_rebate`: `$this->cumulative_rebate`
    - `rebate_amount`: `$this->rebate_amount`
    - `applied_rate_percent`: `$this->applied_rate_percent`
    - `status`: `$this->status`
    - `settlement_id`: `$this->settlement_id`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $settlement`
- **Eager Loading (`with`/`load`)**: `['agreement', 'lines', 'accruals']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/rebates/settlement-proposals/{id}/approve`

- **Route Name**: `api.v1.rebates.settlement-proposals.approve`
- **Action**: `Modules\Rebates\Http\Controllers\SettlementProposalController@approve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rebates`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Rebates\Http\Requests\SettlementTransitionRequest`
  - **Regole**:
    - `version`: `['nullable', 'integer', 'min:1']`
    - `executed_on`: `['nullable', 'date_format:Y-m-d']`
    - `payables_account_id`: `['nullable', 'uuid']`
    - `vat_account_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Rebates\Http\Resources\SettlementResource`
  - `id`: `$this->id`
  - `agreement_id`: `$this->agreement_id`
  - `agreement`: `$this->whenLoaded('agreement', fn(): array => ['id' => $this->agreement->id, 'code' => $this->agreement->code, 'name' => $this->agreement->name, 'direction' => $this->agreement->direction])`
  - `amount`: `$this->amount`
  - `currency`: `$this->currency`
  - `settlement_type`: `$this->settlement_type`
  - `credit_note_id`: `$this->credit_note_id`
  - `settled_on`: `$this->settled_on->toDateString()`
  - `notes`: `$this->notes`
  - `status`: `$this->status ?? RebateSettlement::Settled`
  - `execution_mode`: `$this->execution_mode`
  - `gross_amount`: `$this->gross_amount`
  - `tax_rate`: `$this->tax_rate`
  - `tax_amount`: `$this->tax_amount`
  - `document_id`: `$this->credit_note_id`
  - `passive_invoice_id`: `$this->passive_invoice_id`
  - `set_off_amount`: `$this->set_off_amount`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `version`: `$this->version ?? 1`
  - `lines`: `SettlementLineResource::collection($this->whenLoaded('lines'))`
  - `accruals`: `AccrualResource::collection($this->whenLoaded('accruals'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\Rebates\Http\Resources\SettlementLineResource`**:
    - `id`: `$this->id`
    - `line_type`: `$this->line_type`
    - `passive_invoice_id`: `$this->passive_invoice_id`
    - `reference`: `$this->reference`
    - `reference_date`: `$this->reference_date?->toDateString()`
    - `net_amount`: `$this->net_amount`
    - `rebate_amount`: `$this->rebate_amount`
  - **Nested Resource `Modules\Rebates\Http\Resources\AccrualResource`**:
    - `id`: `$this->id`
    - `agreement_id`: `$this->agreement_id`
    - `as_of`: `$this->as_of->toDateString()`
    - `base_amount`: `$this->base_amount`
    - `cumulative_rebate`: `$this->cumulative_rebate`
    - `rebate_amount`: `$this->rebate_amount`
    - `applied_rate_percent`: `$this->applied_rate_percent`
    - `status`: `$this->status`
    - `settlement_id`: `$this->settlement_id`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $settlement`
- **Service / Action Calls**: `$this->proposals->approve()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/rebates/settlement-proposals/{id}/cancel`

- **Route Name**: `api.v1.rebates.settlement-proposals.cancel`
- **Action**: `Modules\Rebates\Http\Controllers\SettlementProposalController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rebates`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Rebates\Http\Requests\SettlementTransitionRequest`
  - **Regole**:
    - `version`: `['nullable', 'integer', 'min:1']`
    - `executed_on`: `['nullable', 'date_format:Y-m-d']`
    - `payables_account_id`: `['nullable', 'uuid']`
    - `vat_account_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Rebates\Http\Resources\SettlementResource`
  - `id`: `$this->id`
  - `agreement_id`: `$this->agreement_id`
  - `agreement`: `$this->whenLoaded('agreement', fn(): array => ['id' => $this->agreement->id, 'code' => $this->agreement->code, 'name' => $this->agreement->name, 'direction' => $this->agreement->direction])`
  - `amount`: `$this->amount`
  - `currency`: `$this->currency`
  - `settlement_type`: `$this->settlement_type`
  - `credit_note_id`: `$this->credit_note_id`
  - `settled_on`: `$this->settled_on->toDateString()`
  - `notes`: `$this->notes`
  - `status`: `$this->status ?? RebateSettlement::Settled`
  - `execution_mode`: `$this->execution_mode`
  - `gross_amount`: `$this->gross_amount`
  - `tax_rate`: `$this->tax_rate`
  - `tax_amount`: `$this->tax_amount`
  - `document_id`: `$this->credit_note_id`
  - `passive_invoice_id`: `$this->passive_invoice_id`
  - `set_off_amount`: `$this->set_off_amount`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `version`: `$this->version ?? 1`
  - `lines`: `SettlementLineResource::collection($this->whenLoaded('lines'))`
  - `accruals`: `AccrualResource::collection($this->whenLoaded('accruals'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\Rebates\Http\Resources\SettlementLineResource`**:
    - `id`: `$this->id`
    - `line_type`: `$this->line_type`
    - `passive_invoice_id`: `$this->passive_invoice_id`
    - `reference`: `$this->reference`
    - `reference_date`: `$this->reference_date?->toDateString()`
    - `net_amount`: `$this->net_amount`
    - `rebate_amount`: `$this->rebate_amount`
  - **Nested Resource `Modules\Rebates\Http\Resources\AccrualResource`**:
    - `id`: `$this->id`
    - `agreement_id`: `$this->agreement_id`
    - `as_of`: `$this->as_of->toDateString()`
    - `base_amount`: `$this->base_amount`
    - `cumulative_rebate`: `$this->cumulative_rebate`
    - `rebate_amount`: `$this->rebate_amount`
    - `applied_rate_percent`: `$this->applied_rate_percent`
    - `status`: `$this->status`
    - `settlement_id`: `$this->settlement_id`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $settlement`
- **Service / Action Calls**: `$this->proposals->cancel()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/rebates/settlement-proposals/{id}/execute`

- **Route Name**: `api.v1.rebates.settlement-proposals.execute`
- **Action**: `Modules\Rebates\Http\Controllers\SettlementProposalController@execute`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rebates`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Rebates\Http\Requests\SettlementTransitionRequest`
  - **Regole**:
    - `version`: `['nullable', 'integer', 'min:1']`
    - `executed_on`: `['nullable', 'date_format:Y-m-d']`
    - `payables_account_id`: `['nullable', 'uuid']`
    - `vat_account_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Rebates\Http\Resources\SettlementResource`
  - `id`: `$this->id`
  - `agreement_id`: `$this->agreement_id`
  - `agreement`: `$this->whenLoaded('agreement', fn(): array => ['id' => $this->agreement->id, 'code' => $this->agreement->code, 'name' => $this->agreement->name, 'direction' => $this->agreement->direction])`
  - `amount`: `$this->amount`
  - `currency`: `$this->currency`
  - `settlement_type`: `$this->settlement_type`
  - `credit_note_id`: `$this->credit_note_id`
  - `settled_on`: `$this->settled_on->toDateString()`
  - `notes`: `$this->notes`
  - `status`: `$this->status ?? RebateSettlement::Settled`
  - `execution_mode`: `$this->execution_mode`
  - `gross_amount`: `$this->gross_amount`
  - `tax_rate`: `$this->tax_rate`
  - `tax_amount`: `$this->tax_amount`
  - `document_id`: `$this->credit_note_id`
  - `passive_invoice_id`: `$this->passive_invoice_id`
  - `set_off_amount`: `$this->set_off_amount`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `version`: `$this->version ?? 1`
  - `lines`: `SettlementLineResource::collection($this->whenLoaded('lines'))`
  - `accruals`: `AccrualResource::collection($this->whenLoaded('accruals'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\Rebates\Http\Resources\SettlementLineResource`**:
    - `id`: `$this->id`
    - `line_type`: `$this->line_type`
    - `passive_invoice_id`: `$this->passive_invoice_id`
    - `reference`: `$this->reference`
    - `reference_date`: `$this->reference_date?->toDateString()`
    - `net_amount`: `$this->net_amount`
    - `rebate_amount`: `$this->rebate_amount`
  - **Nested Resource `Modules\Rebates\Http\Resources\AccrualResource`**:
    - `id`: `$this->id`
    - `agreement_id`: `$this->agreement_id`
    - `as_of`: `$this->as_of->toDateString()`
    - `base_amount`: `$this->base_amount`
    - `cumulative_rebate`: `$this->cumulative_rebate`
    - `rebate_amount`: `$this->rebate_amount`
    - `applied_rate_percent`: `$this->applied_rate_percent`
    - `status`: `$this->status`
    - `settlement_id`: `$this->settlement_id`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $settlement`
- **Service / Action Calls**: `$this->proposals->execute()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/rebates/settlement-proposals/{id}/submit`

- **Route Name**: `api.v1.rebates.settlement-proposals.submit`
- **Action**: `Modules\Rebates\Http\Controllers\SettlementProposalController@submit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rebates`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Rebates\Http\Requests\SettlementTransitionRequest`
  - **Regole**:
    - `version`: `['nullable', 'integer', 'min:1']`
    - `executed_on`: `['nullable', 'date_format:Y-m-d']`
    - `payables_account_id`: `['nullable', 'uuid']`
    - `vat_account_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Rebates\Http\Resources\SettlementResource`
  - `id`: `$this->id`
  - `agreement_id`: `$this->agreement_id`
  - `agreement`: `$this->whenLoaded('agreement', fn(): array => ['id' => $this->agreement->id, 'code' => $this->agreement->code, 'name' => $this->agreement->name, 'direction' => $this->agreement->direction])`
  - `amount`: `$this->amount`
  - `currency`: `$this->currency`
  - `settlement_type`: `$this->settlement_type`
  - `credit_note_id`: `$this->credit_note_id`
  - `settled_on`: `$this->settled_on->toDateString()`
  - `notes`: `$this->notes`
  - `status`: `$this->status ?? RebateSettlement::Settled`
  - `execution_mode`: `$this->execution_mode`
  - `gross_amount`: `$this->gross_amount`
  - `tax_rate`: `$this->tax_rate`
  - `tax_amount`: `$this->tax_amount`
  - `document_id`: `$this->credit_note_id`
  - `passive_invoice_id`: `$this->passive_invoice_id`
  - `set_off_amount`: `$this->set_off_amount`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `version`: `$this->version ?? 1`
  - `lines`: `SettlementLineResource::collection($this->whenLoaded('lines'))`
  - `accruals`: `AccrualResource::collection($this->whenLoaded('accruals'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\Rebates\Http\Resources\SettlementLineResource`**:
    - `id`: `$this->id`
    - `line_type`: `$this->line_type`
    - `passive_invoice_id`: `$this->passive_invoice_id`
    - `reference`: `$this->reference`
    - `reference_date`: `$this->reference_date?->toDateString()`
    - `net_amount`: `$this->net_amount`
    - `rebate_amount`: `$this->rebate_amount`
  - **Nested Resource `Modules\Rebates\Http\Resources\AccrualResource`**:
    - `id`: `$this->id`
    - `agreement_id`: `$this->agreement_id`
    - `as_of`: `$this->as_of->toDateString()`
    - `base_amount`: `$this->base_amount`
    - `cumulative_rebate`: `$this->cumulative_rebate`
    - `rebate_amount`: `$this->rebate_amount`
    - `applied_rate_percent`: `$this->applied_rate_percent`
    - `status`: `$this->status`
    - `settlement_id`: `$this->settlement_id`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $settlement`
- **Service / Action Calls**: `$this->proposals->submit()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/rebates/settlements`

- **Route Name**: `api.v1.rebates.settlements.index`
- **Action**: `Modules\Rebates\Http\Controllers\SettlementController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:rebates`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `agreement_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Rebates\Http\Resources\SettlementResource`
  - `id`: `$this->id`
  - `agreement_id`: `$this->agreement_id`
  - `agreement`: `$this->whenLoaded('agreement', fn(): array => ['id' => $this->agreement->id, 'code' => $this->agreement->code, 'name' => $this->agreement->name, 'direction' => $this->agreement->direction])`
  - `amount`: `$this->amount`
  - `currency`: `$this->currency`
  - `settlement_type`: `$this->settlement_type`
  - `credit_note_id`: `$this->credit_note_id`
  - `settled_on`: `$this->settled_on->toDateString()`
  - `notes`: `$this->notes`
  - `status`: `$this->status ?? RebateSettlement::Settled`
  - `execution_mode`: `$this->execution_mode`
  - `gross_amount`: `$this->gross_amount`
  - `tax_rate`: `$this->tax_rate`
  - `tax_amount`: `$this->tax_amount`
  - `document_id`: `$this->credit_note_id`
  - `passive_invoice_id`: `$this->passive_invoice_id`
  - `set_off_amount`: `$this->set_off_amount`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `version`: `$this->version ?? 1`
  - `lines`: `SettlementLineResource::collection($this->whenLoaded('lines'))`
  - `accruals`: `AccrualResource::collection($this->whenLoaded('accruals'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\Rebates\Http\Resources\SettlementLineResource`**:
    - `id`: `$this->id`
    - `line_type`: `$this->line_type`
    - `passive_invoice_id`: `$this->passive_invoice_id`
    - `reference`: `$this->reference`
    - `reference_date`: `$this->reference_date?->toDateString()`
    - `net_amount`: `$this->net_amount`
    - `rebate_amount`: `$this->rebate_amount`
  - **Nested Resource `Modules\Rebates\Http\Resources\AccrualResource`**:
    - `id`: `$this->id`
    - `agreement_id`: `$this->agreement_id`
    - `as_of`: `$this->as_of->toDateString()`
    - `base_amount`: `$this->base_amount`
    - `cumulative_rebate`: `$this->cumulative_rebate`
    - `rebate_amount`: `$this->rebate_amount`
    - `applied_rate_percent`: `$this->applied_rate_percent`
    - `status`: `$this->status`
    - `settlement_id`: `$this->settlement_id`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', RebateSettlement::class`
- **Eager Loading (`with`/`load`)**: `'agreement'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

