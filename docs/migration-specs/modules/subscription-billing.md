# Modulo: SUBSCRIPTION BILLING

Totale endpoint: **41**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/portal/subscriptions/{token}` | `portal.subscriptions.list` | `Modules\SubscriptionBilling\Http\Controllers\PortalSubscriptionController@index` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1` |
| `GET|HEAD` | `/api/v1/sub/contracts` | `sub.contracts.index` | `Modules\SubscriptionBilling\Http\Controllers\SubscriptionController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions` |
| `POST` | `/api/v1/sub/contracts` | `sub.contracts.store` | `Modules\SubscriptionBilling\Http\Controllers\SubscriptionController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions` |
| `GET|HEAD` | `/api/v1/sub/contracts/{id}` | `sub.contracts.show` | `Modules\SubscriptionBilling\Http\Controllers\SubscriptionController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions` |
| `POST` | `/api/v1/sub/contracts/{id}/activate` | `sub.contracts.activate` | `Modules\SubscriptionBilling\Http\Controllers\SubscriptionController@activate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions` |
| `POST` | `/api/v1/sub/contracts/{id}/bill` | `sub.contracts.bill` | `Modules\SubscriptionBilling\Http\Controllers\SubscriptionController@bill` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions` |
| `POST` | `/api/v1/sub/contracts/{id}/cancel` | `sub.contracts.cancel` | `Modules\SubscriptionBilling\Http\Controllers\SubscriptionController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions` |
| `POST` | `/api/v1/sub/contracts/{id}/collection-failures` | `sub.contracts.collection-failures` | `Modules\SubscriptionBilling\Http\Controllers\SubscriptionController@collectionFailure` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions` |
| `POST` | `/api/v1/sub/contracts/{id}/downgrade` | `sub.contracts.downgrade` | `Modules\SubscriptionBilling\Http\Controllers\SubscriptionController@downgrade` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions` |
| `GET|HEAD` | `/api/v1/sub/contracts/{id}/dunning` | `sub.contracts.dunning` | `Modules\SubscriptionBilling\Http\Controllers\SubscriptionController@dunning` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions` |
| `PUT` | `/api/v1/sub/contracts/{id}/indexation` | `sub.contracts.indexation.configure` | `Modules\SubscriptionBilling\Http\Controllers\IndexationController@configure` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions` |
| `POST` | `/api/v1/sub/contracts/{id}/indexation/apply` | `sub.contracts.indexation.apply` | `Modules\SubscriptionBilling\Http\Controllers\IndexationController@apply` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions` |
| `GET|HEAD` | `/api/v1/sub/contracts/{id}/indexation/preview` | `sub.contracts.indexation.preview` | `Modules\SubscriptionBilling\Http\Controllers\IndexationController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions` |
| `GET|HEAD` | `/api/v1/sub/contracts/{id}/invoices` | `sub.contracts.invoices` | `Modules\SubscriptionBilling\Http\Controllers\SubscriptionController@invoices` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions` |
| `POST` | `/api/v1/sub/contracts/{id}/pause` | `sub.contracts.pause` | `Modules\SubscriptionBilling\Http\Controllers\SubscriptionController@pause` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions` |
| `GET|HEAD` | `/api/v1/sub/contracts/{id}/proration-preview` | `sub.contracts.proration-preview` | `Modules\SubscriptionBilling\Http\Controllers\SubscriptionController@prorationPreview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions` |
| `POST` | `/api/v1/sub/contracts/{id}/quantity` | `sub.contracts.quantity` | `Modules\SubscriptionBilling\Http\Controllers\SubscriptionController@quantity` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions` |
| `POST` | `/api/v1/sub/contracts/{id}/reactivate` | `sub.contracts.reactivate` | `Modules\SubscriptionBilling\Http\Controllers\SubscriptionController@reactivate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions` |
| `POST` | `/api/v1/sub/contracts/{id}/suspend` | `sub.contracts.suspend` | `Modules\SubscriptionBilling\Http\Controllers\SubscriptionController@suspend` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions` |
| `POST` | `/api/v1/sub/contracts/{id}/upgrade` | `sub.contracts.upgrade` | `Modules\SubscriptionBilling\Http\Controllers\SubscriptionController@upgrade` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions` |
| `GET|HEAD` | `/api/v1/subscriptions/billing-runs` | `subscriptions.billing-runs.index` | `Modules\SubscriptionBilling\Http\Controllers\UsageBillingController@listBillingRuns` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions` |
| `POST` | `/api/v1/subscriptions/billing-runs` | `subscriptions.billing-runs.execute` | `Modules\SubscriptionBilling\Http\Controllers\UsageBillingController@executeBillingRun` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions` |
| `GET|HEAD` | `/api/v1/subscriptions/billing-runs/{id}` | `subscriptions.billing-runs.show` | `Modules\SubscriptionBilling\Http\Controllers\UsageBillingController@showBillingRun` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions` |
| `GET|HEAD` | `/api/v1/subscriptions/dunning-policy` | `subscriptions.dunning-policy.show` | `Modules\SubscriptionBilling\Http\Controllers\DunningController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions` |
| `PUT` | `/api/v1/subscriptions/dunning-policy` | `subscriptions.dunning-policy.update` | `Modules\SubscriptionBilling\Http\Controllers\DunningController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions` |
| `POST` | `/api/v1/subscriptions/dunning/run` | `subscriptions.dunning.run` | `Modules\SubscriptionBilling\Http\Controllers\DunningController@run` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions` |
| `GET|HEAD` | `/api/v1/subscriptions/forecast` | `subscriptions.forecast` | `Modules\SubscriptionBilling\Http\Controllers\MetricsController@forecast` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions` |
| `GET|HEAD` | `/api/v1/subscriptions/indexation/adjustments` | `subscriptions.indexation.adjustments` | `Modules\SubscriptionBilling\Http\Controllers\IndexationController@adjustments` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions` |
| `GET|HEAD` | `/api/v1/subscriptions/indexation/indices` | `subscriptions.indexation.indices` | `Modules\SubscriptionBilling\Http\Controllers\IndexationController@indices` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions` |
| `POST` | `/api/v1/subscriptions/indexation/indices` | `subscriptions.indexation.indices.store` | `Modules\SubscriptionBilling\Http\Controllers\IndexationController@recordIndex` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions` |
| `POST` | `/api/v1/subscriptions/indexation/process` | `subscriptions.indexation.process` | `Modules\SubscriptionBilling\Http\Controllers\IndexationController@process` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions` |
| `GET|HEAD` | `/api/v1/subscriptions/metrics` | `subscriptions.metrics` | `Modules\SubscriptionBilling\Http\Controllers\MetricsController@metrics` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions` |
| `GET|HEAD` | `/api/v1/subscriptions/plans` | `subscriptions.plans.index` | `Modules\SubscriptionBilling\Http\Controllers\PlanController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions` |
| `POST` | `/api/v1/subscriptions/plans` | `subscriptions.plans.store` | `Modules\SubscriptionBilling\Http\Controllers\PlanController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions` |
| `GET|HEAD` | `/api/v1/subscriptions/plans/{id}` | `subscriptions.plans.show` | `Modules\SubscriptionBilling\Http\Controllers\PlanController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions` |
| `PUT` | `/api/v1/subscriptions/plans/{id}` | `subscriptions.plans.update` | `Modules\SubscriptionBilling\Http\Controllers\PlanController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions` |
| `GET|HEAD` | `/api/v1/subscriptions/revenue-contracts` | `subscriptions.revenue-contracts.index` | `Modules\SubscriptionBilling\Http\Controllers\RevenueRecognitionController@listContracts` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions` |
| `GET|HEAD` | `/api/v1/subscriptions/revenue-contracts/{id}` | `subscriptions.revenue-contracts.show` | `Modules\SubscriptionBilling\Http\Controllers\RevenueRecognitionController@showContract` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions` |
| `POST` | `/api/v1/subscriptions/revenue-recognition/recognize` | `subscriptions.revenue-recognition.recognize` | `Modules\SubscriptionBilling\Http\Controllers\RevenueRecognitionController@recognizeBatch` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions` |
| `POST` | `/api/v1/subscriptions/usage` | `subscriptions.usage.record` | `Modules\SubscriptionBilling\Http\Controllers\UsageBillingController@recordUsage` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions` |
| `GET|HEAD` | `/api/v1/subscriptions/usage` | `subscriptions.usage.index` | `Modules\SubscriptionBilling\Http\Controllers\UsageBillingController@listUsageEvents` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/portal/subscriptions/{token}`

- **Route Name**: `portal.subscriptions.list`
- **Action**: `Modules\SubscriptionBilling\Http\Controllers\PortalSubscriptionController@index`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`

#### Parametri di Route e Query String
- **Route Params**: `token`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 403, 404)
- **Inline Response**: `response()->json(['data' => $data])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['plan' => fn($query) => $query->withoutGlobalScopes()]`
- **Service / Action Calls**: `$this->tokens->resolveToken()`, `$this->tokens->logActivity()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sub/contracts`

- **Route Name**: `sub.contracts.index`
- **Action**: `Modules\SubscriptionBilling\Http\Controllers\SubscriptionController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `search`
  - `status`
  - `customer_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\SubscriptionBilling\Http\Resources\SubscriptionResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `subscription_number`: `$this->subscription_number`
  - `name`: `$this->name`
  - `customer_id`: `$this->customer_id`
  - `plan_id`: `$this->plan_id`
  - `plan`: `new PlanResource($this->whenLoaded('plan'))`
  - `plan_name`: `$this->whenLoaded('plan', fn(): ?string => $this->plan?->name)`
  - `customer_name`: `$this->whenLoaded('customer', fn(): ?string => $this->customer?->company_name ?: (trim(($this->customer->first_name ?? '') . ' ' . ($this->customer->last_name ?? '')) ?: null))`
  - `status`: `$this->status`
  - `start_date`: `$this->start_date?->toDateString()`
  - `trial_end_date`: `$this->trial_end_date?->toDateString()`
  - `billing_alignment`: `$this->billing_alignment`
  - `current_period_start`: `$this->current_period_start?->toDateString()`
  - `current_period_end`: `$this->current_period_end?->toDateString()`
  - `next_billing_date`: `$this->isCancelled() ? null : $this->current_period_start?->toDateString()`
  - `term_end_date`: `$this->term_end_date?->toDateString()`
  - `contract_term_months`: `(int) $this->contract_term_months`
  - `auto_renew`: `(bool) $this->auto_renew`
  - `renewal_notice_days`: `(int) $this->renewal_notice_days`
  - `cancellation_notice_days`: `(int) $this->cancellation_notice_days`
  - `renewal_price_increase_percent`: `$this->getRawOriginal('renewal_price_increase_percent')`
  - `cancel_at_period_end`: `(bool) $this->cancel_at_period_end`
  - `indexation_type`: `$this->indexation_type`
  - `indexation_ratio_pct`: `$this->indexation_type !== null ? Money::round2((string) $this->getRawOriginal('indexation_ratio_pct')) : null`
  - `indexation_cap_pct`: `$this->getRawOriginal('indexation_cap_pct') !== null ? Money::round((string) $this->getRawOriginal('indexation_cap_pct'), 3) : null`
  - `next_indexation_date`: `$this->next_indexation_date?->toDateString()`
  - `cancellation_type`: `$this->cancellation_type`
  - `cancellation_reason_code`: `$this->cancellation_reason_code`
  - `cancellation_reason`: `$this->cancellation_reason`
  - `cancellation_effective_date`: `$this->cancellation_effective_date?->toDateString()`
  - `paused_at`: `$this->paused_at?->toIso8601String()`
  - `resume_on`: `$this->resume_on?->toDateString()`
  - `payment_terms_days`: `(int) $this->payment_terms_days`
  - `payment_method`: `$this->payment_method`
  - `currency`: `$this->currency`
  - `mrr`: `(string) $this->mrr`
  - `arr`: `(string) $this->arr`
  - `is_locked`: `(bool) $this->is_locked`
  - `items`: `$this->whenLoaded('items', fn(): array => $this->items->map(fn(SubscriptionItem $item): array => ['id' => $item->id, 'item_type' => $item->item_type, 'description' => $item->description, 'quantity' => (string) $item->quantity, 'unit_price' => (string) $item->unit_price, 'discount_percentage' => (string) $item->discount_percentage, 'tax_rate' => $item->getRawOriginal('tax_rate'), 'price_factor' => (string) $item->price_factor, 'subtotal_recurring' => (string) $item->subtotal_recurring, 'metric_id' => $item->metric_id])->values()->all())`
  - `versions`: `$this->whenLoaded('versions', fn(): array => $this->versions->map(fn(SubscriptionVersion $version): array => ['version_number' => (int) $version->version_number, 'change_type' => $version->change_type, 'effective_date' => $version->effective_date?->toDateString(), 'mrr_before' => (string) $version->mrr_before, 'mrr_after' => (string) $version->mrr_after, 'proration_amount' => (string) $version->proration_amount, 'change_reason' => $version->change_reason])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\SubscriptionBilling\Http\Resources\PlanResource`**:
    - `id`: `$this->id`
    - `tenant_id`: `$this->tenant_id`
    - `plan_code`: `$this->plan_code`
    - `name`: `$this->name`
    - `description`: `$this->description`
    - `billing_interval`: `$this->billing_interval`
    - `interval_count`: `(int) $this->interval_count`
    - `billing_alignment`: `$this->billing_alignment`
    - `pricing_model`: `$this->pricing_model`
    - `currency`: `$this->currency`
    - `setup_fee`: `(string) $this->setup_fee`
    - `base_price`: `(string) $this->base_price`
    - `tax_rate`: `$this->getRawOriginal('tax_rate')`
    - `trial_period_days`: `(int) $this->trial_period_days`
    - `renewal_price_increase_percent`: `(string) $this->renewal_price_increase_percent`
    - `revenue_account_id`: `$this->revenue_account_id`
    - `deferred_revenue_account_id`: `$this->deferred_revenue_account_id`
    - `is_active`: `(bool) $this->is_active`
    - `tiers`: `$this->whenLoaded('pricingTiers', fn(): array => $this->pricingTiers->map(fn(PricingTier $tier): array => ['tier_number' => (int) $tier->tier_number, 'from_quantity' => (string) $tier->from_quantity, 'to_quantity' => $tier->getRawOriginal('to_quantity'), 'unit_price' => (string) $tier->unit_price, 'flat_fee' => (string) $tier->flat_fee])->values()->all())`
    - `features`: `$this->whenLoaded('features', fn(): array => $this->features->map(fn(PlanFeature $feature): array => ['feature_code' => $feature->feature_code, 'name' => $feature->name, 'metric_type' => $feature->metric_type, 'included_quantity' => (string) $feature->included_quantity, 'overage_unit_price' => (string) $feature->overage_unit_price])->values()->all())`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['plan', 'customer']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sub/contracts`

- **Route Name**: `sub.contracts.store`
- **Action**: `Modules\SubscriptionBilling\Http\Controllers\SubscriptionController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SubscriptionBilling\Http\Requests\CreateSubscriptionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `customer_id`: `['required', 'uuid', $this->existsInTenant('contacts')]`
    - `plan_id`: `['required', 'uuid', $this->existsInTenant('sub_plans')->where('is_active', true)]`
    - `name`: `['nullable', 'string', 'max:255']`
    - `start_date`: `['required', 'date']`
    - `quantity`: `['nullable', 'numeric', 'gt:0', 'max:1000000']`
    - `trial_days`: `['nullable', 'integer', 'min:0', 'max:730']`
    - `billing_alignment`: `['nullable', 'string', 'in:anniversary,calendar']`
    - `contract_term_months`: `['nullable', 'integer', 'min:1', 'max:120']`
    - `auto_renew`: `['nullable', 'boolean']`
    - `renewal_notice_days`: `['nullable', 'integer', 'min:0', 'max:365']`
    - `cancellation_notice_days`: `['nullable', 'integer', 'min:0', 'max:365']`
    - `renewal_price_increase_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `billing_day_of_month`: `['nullable', 'integer', 'between:1,31']`
    - `payment_terms_days`: `['nullable', 'integer', 'min:0', 'max:365']`
    - `payment_method`: `['nullable', 'string', 'in:sepa_direct_debit,bank_transfer,credit_card,qr_bill,cash']`
    - `indexation_type`: `['nullable', 'string', 'in:istat_foi,lik']`
    - `indexation_ratio_pct`: `['nullable', 'numeric', 'between:0,100']`
    - `indexation_cap_pct`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `indexation_base_month`: `['nullable', 'date_format:Y-m']`
    - `bank_account_id`: `['nullable', 'uuid', $this->existsInTenant('bank_accounts')]`
    - `notes`: `['nullable', 'string', 'max:2000']`
    - `items`: `['nullable', 'array', 'max:50']`
    - `items.*.item_type`: `['nullable', 'string', 'in:addon,support_retainer,hardware_lease,charge,usage_meter']`
    - `items.*.description`: `['required_with:items', 'string', 'max:255']`
    - `items.*.quantity`: `['nullable', 'numeric', 'min:0', 'max:1000000']`
    - `items.*.unit_price`: `['nullable', 'numeric', 'min:0', 'max:999999999']`
    - `items.*.discount_percentage`: `['nullable', 'numeric', 'between:0,100']`
    - `items.*.tax_rate`: `['nullable', 'numeric', 'between:0,100']`
    - `items.*.metric_id`: `['nullable', 'uuid', $this->existsInTenant('sub_usage_metrics')]`
    - `metadata`: `['nullable', 'array']`

#### Response Schema (Status: 201, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`, `$this->lifecycle->createSubscription()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sub/contracts/{id}`

- **Route Name**: `sub.contracts.show`
- **Action**: `Modules\SubscriptionBilling\Http\Controllers\SubscriptionController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions`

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

### `POST /api/v1/sub/contracts/{id}/activate`

- **Route Name**: `sub.contracts.activate`
- **Action**: `Modules\SubscriptionBilling\Http\Controllers\SubscriptionController@activate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->lifecycle->activateSubscription()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sub/contracts/{id}/bill`

- **Route Name**: `sub.contracts.bill`
- **Action**: `Modules\SubscriptionBilling\Http\Controllers\SubscriptionController@bill`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\SubscriptionBilling\Http\Resources\InvoiceScheduleResource`
  - `id`: `$this->id`
  - `subscription_id`: `$this->subscription_id`
  - `billing_kind`: `$this->billing_kind`
  - `status`: `$this->status`
  - `service_period_start`: `$this->service_period_start?->toDateString()`
  - `service_period_end`: `$this->service_period_end?->toDateString()`
  - `scheduled_billing_date`: `$this->scheduled_billing_date?->toDateString()`
  - `net_amount`: `(string) $this->net_amount`
  - `gross_amount`: `(string) $this->estimated_amount`
  - `invoice_id`: `$this->invoice_id`
  - `invoice_number`: `$this->whenLoaded('invoice', fn(): ?string => $this->invoice?->invoice_number)`
  - `invoice_status`: `$this->whenLoaded('invoice', fn(): ?string => $this->invoice?->status)`
  - `payment_status`: `$this->whenLoaded('invoice', fn(): ?string => $this->invoice?->payment_status)`
  - `credit_note_id`: `$this->credit_note_id`
  - `billing_run_id`: `$this->billing_run_id`
  - `error`: `$this->error`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->billing->billSubscription()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sub/contracts/{id}/cancel`

- **Route Name**: `sub.contracts.cancel`
- **Action**: `Modules\SubscriptionBilling\Http\Controllers\SubscriptionController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SubscriptionBilling\Http\Requests\CancelSubscriptionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['required', 'string', 'max:255']`
    - `reason_code`: `['nullable', 'string', 'in:' . implode(',', CancelSubscriptionDTO::REASON_CODES)]`
    - `cancellation_type`: `['nullable', 'string', 'in:' . implode(',', CancelSubscriptionDTO::TYPES)]`
    - `cancellation_date`: `['nullable', 'date', 'prohibited_if:cancellation_type,end_of_term']`
    - `refund`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->lifecycle->cancelSubscription()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sub/contracts/{id}/collection-failures`

- **Route Name**: `sub.contracts.collection-failures`
- **Action**: `Modules\SubscriptionBilling\Http\Controllers\SubscriptionController@collectionFailure`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SubscriptionBilling\Http\Requests\CollectionFailureRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `invoice_id`: `['required', 'uuid', $this->existsInTenant('invoices')]`
    - `reason`: `['nullable', 'string', 'max:255']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\SubscriptionBilling\Http\Resources\DunningRecordResource`
  - `id`: `$this->id`
  - `subscription_id`: `$this->subscription_id`
  - `invoice_id`: `$this->invoice_id`
  - `dunning_level`: `(int) $this->dunning_level`
  - `status`: `$this->status`
  - `action_taken`: `$this->action_taken`
  - `retry_count`: `(int) $this->retry_count`
  - `next_retry_at`: `$this->next_retry_at?->toIso8601String()`
  - `last_failure_reason`: `$this->last_failure_reason`
  - `days_overdue`: `(int) $this->days_overdue`
  - `communications_log`: `$this->communications_log ?? []`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->dunning->recordCollectionFailure()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sub/contracts/{id}/downgrade`

- **Route Name**: `sub.contracts.downgrade`
- **Action**: `Modules\SubscriptionBilling\Http\Controllers\SubscriptionController@downgrade`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SubscriptionBilling\Http\Requests\ChangePlanRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `new_plan_id`: `['required', 'uuid', $this->existsInTenant('sub_plans')->where('is_active', true)]`
    - `quantity`: `['nullable', 'numeric', 'gt:0', 'max:1000000']`
    - `effective_date`: `['nullable', 'date']`
    - `change_reason`: `['nullable', 'string', 'max:255']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->lifecycle->downgradeSubscription()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sub/contracts/{id}/dunning`

- **Route Name**: `sub.contracts.dunning`
- **Action**: `Modules\SubscriptionBilling\Http\Controllers\SubscriptionController@dunning`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\SubscriptionBilling\Http\Resources\DunningRecordResource`
  - `id`: `$this->id`
  - `subscription_id`: `$this->subscription_id`
  - `invoice_id`: `$this->invoice_id`
  - `dunning_level`: `(int) $this->dunning_level`
  - `status`: `$this->status`
  - `action_taken`: `$this->action_taken`
  - `retry_count`: `(int) $this->retry_count`
  - `next_retry_at`: `$this->next_retry_at?->toIso8601String()`
  - `last_failure_reason`: `$this->last_failure_reason`
  - `days_overdue`: `(int) $this->days_overdue`
  - `communications_log`: `$this->communications_log ?? []`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/sub/contracts/{id}/indexation`

- **Route Name**: `sub.contracts.indexation.configure`
- **Action**: `Modules\SubscriptionBilling\Http\Controllers\IndexationController@configure`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `indexation_type`: `['present', 'nullable', Rule::in(InflationIndex::TYPES)]`
  - `indexation_ratio_pct`: `['nullable', 'numeric', 'between:0,100']`
  - `indexation_cap_pct`: `['nullable', 'numeric', 'min:0', 'max:100']`
  - `indexation_base_month`: `['nullable', 'date_format:Y-m']`
  - `next_indexation_date`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['message' => 'Indexation clause saved', 'data' => ['id' => (string) $subscription->id, 'indexation_type' => $subscription->indexation_type, 'indexation_ratio_pct' => Money::round2((string) $subscription->getRawOriginal('indexation_ratio_pct')), 'indexation_cap_pct' => $subscription->getRawOriginal('indexation_cap_pct') !== null ? Money::round((string) $subscription->getRawOriginal('indexation_cap_pct'), 3) : null, 'indexation_base_month' => $subscription->indexation_base_month?->toDateString(), 'next_indexation_date' => $subscription->next_indexation_date?->toDateString()]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->indexation->configure()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sub/contracts/{id}/indexation/apply`

- **Route Name**: `sub.contracts.indexation.apply`
- **Action**: `Modules\SubscriptionBilling\Http\Controllers\IndexationController@apply`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `effective_date`: `['nullable', 'date']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['message' => $e->getMessage()], 422)`
- **Inline Response**: `response()->json(['message' => 'Indexation applied', 'data' => $this->adjustmentRow($adjustment)], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->indexation->apply()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (InvalidArgumentException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sub/contracts/{id}/indexation/preview`

- **Route Name**: `sub.contracts.indexation.preview`
- **Action**: `Modules\SubscriptionBilling\Http\Controllers\IndexationController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `effective_date`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['message' => $e->getMessage()], 422)`
- **Inline Response**: `response()->json(['data' => $sheet])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->indexation->preview()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (InvalidArgumentException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sub/contracts/{id}/invoices`

- **Route Name**: `sub.contracts.invoices`
- **Action**: `Modules\SubscriptionBilling\Http\Controllers\SubscriptionController@invoices`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\SubscriptionBilling\Http\Resources\InvoiceScheduleResource`
  - `id`: `$this->id`
  - `subscription_id`: `$this->subscription_id`
  - `billing_kind`: `$this->billing_kind`
  - `status`: `$this->status`
  - `service_period_start`: `$this->service_period_start?->toDateString()`
  - `service_period_end`: `$this->service_period_end?->toDateString()`
  - `scheduled_billing_date`: `$this->scheduled_billing_date?->toDateString()`
  - `net_amount`: `(string) $this->net_amount`
  - `gross_amount`: `(string) $this->estimated_amount`
  - `invoice_id`: `$this->invoice_id`
  - `invoice_number`: `$this->whenLoaded('invoice', fn(): ?string => $this->invoice?->invoice_number)`
  - `invoice_status`: `$this->whenLoaded('invoice', fn(): ?string => $this->invoice?->status)`
  - `payment_status`: `$this->whenLoaded('invoice', fn(): ?string => $this->invoice?->payment_status)`
  - `credit_note_id`: `$this->credit_note_id`
  - `billing_run_id`: `$this->billing_run_id`
  - `error`: `$this->error`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'invoice'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sub/contracts/{id}/pause`

- **Route Name**: `sub.contracts.pause`
- **Action**: `Modules\SubscriptionBilling\Http\Controllers\SubscriptionController@pause`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SubscriptionBilling\Http\Requests\PauseSubscriptionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['nullable', 'string', 'max:255']`
    - `resume_on`: `['nullable', 'date', 'after:today']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->lifecycle->pauseSubscription()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sub/contracts/{id}/proration-preview`

- **Route Name**: `sub.contracts.proration-preview`
- **Action**: `Modules\SubscriptionBilling\Http\Controllers\SubscriptionController@prorationPreview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `new_plan_id`: `['nullable', 'uuid', Rule::exists('sub_plans', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId))]`
  - `quantity`: `['nullable', 'numeric', 'gt:0']`
  - `effective_date`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $this->lifecycle->calculateProration($subscription, $plan, $effective, isset($data['quantity']) ? (string) $data['quantity'] : null)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`, `$this->lifecycle->calculateProration()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sub/contracts/{id}/quantity`

- **Route Name**: `sub.contracts.quantity`
- **Action**: `Modules\SubscriptionBilling\Http\Controllers\SubscriptionController@quantity`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SubscriptionBilling\Http\Requests\ChangeQuantityRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `quantity`: `['required', 'numeric', 'gt:0', 'max:1000000']`
    - `effective_date`: `['nullable', 'date']`
    - `reason`: `['nullable', 'string', 'max:255']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->lifecycle->changeQuantity()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sub/contracts/{id}/reactivate`

- **Route Name**: `sub.contracts.reactivate`
- **Action**: `Modules\SubscriptionBilling\Http\Controllers\SubscriptionController@reactivate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->lifecycle->reactivateSubscription()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sub/contracts/{id}/suspend`

- **Route Name**: `sub.contracts.suspend`
- **Action**: `Modules\SubscriptionBilling\Http\Controllers\SubscriptionController@suspend`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SubscriptionBilling\Http\Requests\PauseSubscriptionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['nullable', 'string', 'max:255']`
    - `resume_on`: `['nullable', 'date', 'after:today']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->lifecycle->suspendSubscription()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sub/contracts/{id}/upgrade`

- **Route Name**: `sub.contracts.upgrade`
- **Action**: `Modules\SubscriptionBilling\Http\Controllers\SubscriptionController@upgrade`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SubscriptionBilling\Http\Requests\ChangePlanRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `new_plan_id`: `['required', 'uuid', $this->existsInTenant('sub_plans')->where('is_active', true)]`
    - `quantity`: `['nullable', 'numeric', 'gt:0', 'max:1000000']`
    - `effective_date`: `['nullable', 'date']`
    - `change_reason`: `['nullable', 'string', 'max:255']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->lifecycle->upgradeSubscription()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/subscriptions/billing-runs`

- **Route Name**: `subscriptions.billing-runs.index`
- **Action**: `Modules\SubscriptionBilling\Http\Controllers\UsageBillingController@listBillingRuns`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\SubscriptionBilling\Http\Resources\BillingRunResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `run_number`: `$this->run_number`
  - `period_start`: `$this->period_start?->toDateString()`
  - `period_end`: `$this->period_end?->toDateString()`
  - `execution_date`: `$this->execution_date?->toDateString()`
  - `total_subscriptions_evaluated`: `(int) $this->total_subscriptions_evaluated`
  - `successful_invoices_count`: `(int) $this->successful_invoices_count`
  - `failed_invoices_count`: `(int) $this->failed_invoices_count`
  - `total_invoiced_amount`: `(string) $this->total_invoiced_amount`
  - `status`: `$this->status`
  - `errors_log`: `$this->errors_log`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/subscriptions/billing-runs`

- **Route Name**: `subscriptions.billing-runs.execute`
- **Action**: `Modules\SubscriptionBilling\Http\Controllers\UsageBillingController@executeBillingRun`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SubscriptionBilling\Http\Requests\ExecuteBillingRunRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `run_date`: `['nullable', 'date', 'before_or_equal:today']`
    - `lookahead_days`: `['nullable', 'integer', 'min:0', 'max:90']`
    - `subscription_id`: `['nullable', 'uuid', $this->existsInTenant('sub_subscriptions')]`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\SubscriptionBilling\Http\Resources\BillingRunResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `run_number`: `$this->run_number`
  - `period_start`: `$this->period_start?->toDateString()`
  - `period_end`: `$this->period_end?->toDateString()`
  - `execution_date`: `$this->execution_date?->toDateString()`
  - `total_subscriptions_evaluated`: `(int) $this->total_subscriptions_evaluated`
  - `successful_invoices_count`: `(int) $this->successful_invoices_count`
  - `failed_invoices_count`: `(int) $this->failed_invoices_count`
  - `total_invoiced_amount`: `(string) $this->total_invoiced_amount`
  - `status`: `$this->status`
  - `errors_log`: `$this->errors_log`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`, `$this->billing->executeBillingRun()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/subscriptions/billing-runs/{id}`

- **Route Name**: `subscriptions.billing-runs.show`
- **Action**: `Modules\SubscriptionBilling\Http\Controllers\UsageBillingController@showBillingRun`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\SubscriptionBilling\Http\Resources\BillingRunResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `run_number`: `$this->run_number`
  - `period_start`: `$this->period_start?->toDateString()`
  - `period_end`: `$this->period_end?->toDateString()`
  - `execution_date`: `$this->execution_date?->toDateString()`
  - `total_subscriptions_evaluated`: `(int) $this->total_subscriptions_evaluated`
  - `successful_invoices_count`: `(int) $this->successful_invoices_count`
  - `failed_invoices_count`: `(int) $this->failed_invoices_count`
  - `total_invoiced_amount`: `(string) $this->total_invoiced_amount`
  - `status`: `$this->status`
  - `errors_log`: `$this->errors_log`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/subscriptions/dunning-policy`

- **Route Name**: `subscriptions.dunning-policy.show`
- **Action**: `Modules\SubscriptionBilling\Http\Controllers\DunningController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $this->dunning->policy((string) $this->tenantContext->getTenantId())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->dunning->policy()`, `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/subscriptions/dunning-policy`

- **Route Name**: `subscriptions.dunning-policy.update`
- **Action**: `Modules\SubscriptionBilling\Http\Controllers\DunningController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SubscriptionBilling\Http\Requests\DunningPolicyRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `policy_name`: `['required', 'string', 'max:100']`
    - `soft_reminder_days`: `['required', 'integer', 'min:0', 'max:365']`
    - `formal_notice_days`: `['required', 'integer', 'gt:soft_reminder_days', 'max:365']`
    - `suspension_days`: `['required', 'integer', 'gt:formal_notice_days', 'max:730']`
    - `termination_days`: `['required', 'integer', 'gt:suspension_days', 'max:1095']`
    - `max_collection_retries`: `['nullable', 'integer', 'min:0', 'max:10']`
    - `retry_interval_days`: `['nullable', 'integer', 'min:1', 'max:30']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\SubscriptionBilling\Http\Resources\DunningPolicyResource`
  - `id`: `$this->id`
  - `policy_name`: `$this->policy_name`
  - `is_default`: `(bool) $this->is_default`
  - `soft_reminder_days`: `(int) $this->soft_reminder_days`
  - `formal_notice_days`: `(int) $this->formal_notice_days`
  - `suspension_days`: `(int) $this->suspension_days`
  - `termination_days`: `(int) $this->termination_days`
  - `max_collection_retries`: `(int) $this->max_collection_retries`
  - `retry_interval_days`: `(int) $this->retry_interval_days`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/subscriptions/dunning/run`

- **Route Name**: `subscriptions.dunning.run`
- **Action**: `Modules\SubscriptionBilling\Http\Controllers\DunningController@run`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['message' => 'Dunning executed', 'data' => $this->dunning->processDunning((string) $this->tenantContext->getTenantId())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->dunning->processDunning()`, `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/subscriptions/forecast`

- **Route Name**: `subscriptions.forecast`
- **Action**: `Modules\SubscriptionBilling\Http\Controllers\MetricsController@forecast`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `months`: `['nullable', 'integer', 'min:1', 'max:36']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->forecasting->generateCashForecast((string) $this->tenantContext->getTenantId(), (int) ($data['months'] ?? 12))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->forecasting->generateCashForecast()`, `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/subscriptions/indexation/adjustments`

- **Route Name**: `subscriptions.indexation.adjustments`
- **Action**: `Modules\SubscriptionBilling\Http\Controllers\IndexationController@adjustments`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `subscription_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => IndexationAdjustment::query()->when(isset($data['subscription_id']), fn($query) => $query->where('subscription_id', $data['subscription_id']))->orderByDesc('effective_date')->limit(200)->get()->map(fn(IndexationAdjustment $adjustment): array => $this->adjustmentRow($adjustment))->all()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/subscriptions/indexation/indices`

- **Route Name**: `subscriptions.indexation.indices`
- **Action**: `Modules\SubscriptionBilling\Http\Controllers\IndexationController@indices`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `index_type`: `['nullable', Rule::in(InflationIndex::TYPES)]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => InflationIndex::query()->when(isset($data['index_type']), fn($query) => $query->where('index_type', $data['index_type']))->orderByDesc('reference_month')->limit(240)->get()->map(fn(InflationIndex $index): array => $this->indexRow($index))->all()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/subscriptions/indexation/indices`

- **Route Name**: `subscriptions.indexation.indices.store`
- **Action**: `Modules\SubscriptionBilling\Http\Controllers\IndexationController@recordIndex`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `index_type`: `['required', Rule::in(InflationIndex::TYPES)]`
  - `reference_month`: `['required', 'date_format:Y-m']`
  - `index_value`: `['required', 'numeric', 'gt:0', 'max:1000000']`
  - `base_period`: `['nullable', 'string', 'max:30']`
  - `source`: `['nullable', 'string', 'max:120']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `response()->json(['message' => 'Index recorded', 'data' => $this->indexRow($index)], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->indexation->recordIndex()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/subscriptions/indexation/process`

- **Route Name**: `subscriptions.indexation.process`
- **Action**: `Modules\SubscriptionBilling\Http\Controllers\IndexationController@process`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `as_of`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->indexation->processDue((string) $this->tenantContext->getTenantId(), isset($data['as_of']) ? CarbonImmutable::parse($data['as_of']) : null)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->indexation->processDue()`, `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/subscriptions/metrics`

- **Route Name**: `subscriptions.metrics`
- **Action**: `Modules\SubscriptionBilling\Http\Controllers\MetricsController@metrics`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `as_of`: `['nullable', 'date']`
  - `window_days`: `['nullable', 'integer', 'min:1', 'max:366']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->metrics->metrics((string) $this->tenantContext->getTenantId(), $asOf, (int) ($data['window_days'] ?? 30))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->metrics->metrics()`, `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/subscriptions/plans`

- **Route Name**: `subscriptions.plans.index`
- **Action**: `Modules\SubscriptionBilling\Http\Controllers\PlanController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `interval`
  - `is_active`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\SubscriptionBilling\Http\Resources\PlanResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `plan_code`: `$this->plan_code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `billing_interval`: `$this->billing_interval`
  - `interval_count`: `(int) $this->interval_count`
  - `billing_alignment`: `$this->billing_alignment`
  - `pricing_model`: `$this->pricing_model`
  - `currency`: `$this->currency`
  - `setup_fee`: `(string) $this->setup_fee`
  - `base_price`: `(string) $this->base_price`
  - `tax_rate`: `$this->getRawOriginal('tax_rate')`
  - `trial_period_days`: `(int) $this->trial_period_days`
  - `renewal_price_increase_percent`: `(string) $this->renewal_price_increase_percent`
  - `revenue_account_id`: `$this->revenue_account_id`
  - `deferred_revenue_account_id`: `$this->deferred_revenue_account_id`
  - `is_active`: `(bool) $this->is_active`
  - `tiers`: `$this->whenLoaded('pricingTiers', fn(): array => $this->pricingTiers->map(fn(PricingTier $tier): array => ['tier_number' => (int) $tier->tier_number, 'from_quantity' => (string) $tier->from_quantity, 'to_quantity' => $tier->getRawOriginal('to_quantity'), 'unit_price' => (string) $tier->unit_price, 'flat_fee' => (string) $tier->flat_fee])->values()->all())`
  - `features`: `$this->whenLoaded('features', fn(): array => $this->features->map(fn(PlanFeature $feature): array => ['feature_code' => $feature->feature_code, 'name' => $feature->name, 'metric_type' => $feature->metric_type, 'included_quantity' => (string) $feature->included_quantity, 'overage_unit_price' => (string) $feature->overage_unit_price])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['pricingTiers', 'features']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/subscriptions/plans`

- **Route Name**: `subscriptions.plans.store`
- **Action**: `Modules\SubscriptionBilling\Http\Controllers\PlanController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SubscriptionBilling\Http\Requests\CreatePlanRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `plan_code`: `['required', 'string', 'max:50', $this->uniqueInTenant('sub_plans', 'plan_code')]`
    - `name`: `['required', 'string', 'max:150']`
    - `description`: `['nullable', 'string', 'max:5000']`
    - `product_id`: `['nullable', 'uuid', $this->existsInTenant('sub_products')]`
    - `billing_interval`: `['required', 'string', 'in:' . implode(',', BillingCalendar::intervals())]`
    - `interval_count`: `['nullable', 'integer', 'min:1', 'max:12']`
    - `billing_alignment`: `['nullable', 'string', 'in:anniversary,calendar']`
    - `pricing_model`: `['nullable', 'string', 'in:' . implode(',', PricingCalculator::MODELS)]`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `setup_fee`: `['nullable', 'numeric', 'min:0', 'max:999999999']`
    - `base_price`: `['required', 'numeric', 'min:0', 'max:999999999']`
    - `tax_rate`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `trial_period_days`: `['nullable', 'integer', 'min:0', 'max:730']`
    - `min_commitment_cycles`: `['nullable', 'integer', 'min:1', 'max:120']`
    - `renewal_price_increase_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `revenue_account_id`: `['nullable', 'uuid', $this->existsInTenant('chart_of_accounts')]`
    - `deferred_revenue_account_id`: `['nullable', 'uuid', $this->existsInTenant('chart_of_accounts')]`
    - `tiers`: `['nullable', 'array', 'max:50']`
    - `tiers.*.from_quantity`: `['required', 'numeric', 'min:0']`
    - `tiers.*.to_quantity`: `['nullable', 'numeric', 'gt:0']`
    - `tiers.*.unit_price`: `['required', 'numeric', 'min:0']`
    - `tiers.*.flat_fee`: `['nullable', 'numeric', 'min:0']`
    - `features`: `['nullable', 'array', 'max:50']`
    - `features.*.feature_code`: `['required', 'string', 'max:50', 'distinct']`
    - `features.*.name`: `['required', 'string', 'max:150']`
    - `features.*.metric_type`: `['nullable', 'string', 'in:boolean,metered_quota,unlimited']`
    - `features.*.included_quantity`: `['nullable', 'numeric', 'min:0']`
    - `features.*.overage_unit_price`: `['nullable', 'numeric', 'min:0']`
    - `translations`: `['nullable', 'array']`
    - `metadata`: `['nullable', 'array']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\SubscriptionBilling\Http\Resources\PlanResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `plan_code`: `$this->plan_code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `billing_interval`: `$this->billing_interval`
  - `interval_count`: `(int) $this->interval_count`
  - `billing_alignment`: `$this->billing_alignment`
  - `pricing_model`: `$this->pricing_model`
  - `currency`: `$this->currency`
  - `setup_fee`: `(string) $this->setup_fee`
  - `base_price`: `(string) $this->base_price`
  - `tax_rate`: `$this->getRawOriginal('tax_rate')`
  - `trial_period_days`: `(int) $this->trial_period_days`
  - `renewal_price_increase_percent`: `(string) $this->renewal_price_increase_percent`
  - `revenue_account_id`: `$this->revenue_account_id`
  - `deferred_revenue_account_id`: `$this->deferred_revenue_account_id`
  - `is_active`: `(bool) $this->is_active`
  - `tiers`: `$this->whenLoaded('pricingTiers', fn(): array => $this->pricingTiers->map(fn(PricingTier $tier): array => ['tier_number' => (int) $tier->tier_number, 'from_quantity' => (string) $tier->from_quantity, 'to_quantity' => $tier->getRawOriginal('to_quantity'), 'unit_price' => (string) $tier->unit_price, 'flat_fee' => (string) $tier->flat_fee])->values()->all())`
  - `features`: `$this->whenLoaded('features', fn(): array => $this->features->map(fn(PlanFeature $feature): array => ['feature_code' => $feature->feature_code, 'name' => $feature->name, 'metric_type' => $feature->metric_type, 'included_quantity' => (string) $feature->included_quantity, 'overage_unit_price' => (string) $feature->overage_unit_price])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: Sì (`DB::transaction`)
- **Eager Loading (`with`/`load`)**: `['pricingTiers', 'features']`
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/subscriptions/plans/{id}`

- **Route Name**: `subscriptions.plans.show`
- **Action**: `Modules\SubscriptionBilling\Http\Controllers\PlanController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\SubscriptionBilling\Http\Resources\PlanResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `plan_code`: `$this->plan_code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `billing_interval`: `$this->billing_interval`
  - `interval_count`: `(int) $this->interval_count`
  - `billing_alignment`: `$this->billing_alignment`
  - `pricing_model`: `$this->pricing_model`
  - `currency`: `$this->currency`
  - `setup_fee`: `(string) $this->setup_fee`
  - `base_price`: `(string) $this->base_price`
  - `tax_rate`: `$this->getRawOriginal('tax_rate')`
  - `trial_period_days`: `(int) $this->trial_period_days`
  - `renewal_price_increase_percent`: `(string) $this->renewal_price_increase_percent`
  - `revenue_account_id`: `$this->revenue_account_id`
  - `deferred_revenue_account_id`: `$this->deferred_revenue_account_id`
  - `is_active`: `(bool) $this->is_active`
  - `tiers`: `$this->whenLoaded('pricingTiers', fn(): array => $this->pricingTiers->map(fn(PricingTier $tier): array => ['tier_number' => (int) $tier->tier_number, 'from_quantity' => (string) $tier->from_quantity, 'to_quantity' => $tier->getRawOriginal('to_quantity'), 'unit_price' => (string) $tier->unit_price, 'flat_fee' => (string) $tier->flat_fee])->values()->all())`
  - `features`: `$this->whenLoaded('features', fn(): array => $this->features->map(fn(PlanFeature $feature): array => ['feature_code' => $feature->feature_code, 'name' => $feature->name, 'metric_type' => $feature->metric_type, 'included_quantity' => (string) $feature->included_quantity, 'overage_unit_price' => (string) $feature->overage_unit_price])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['pricingTiers', 'features']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/subscriptions/plans/{id}`

- **Route Name**: `subscriptions.plans.update`
- **Action**: `Modules\SubscriptionBilling\Http\Controllers\PlanController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SubscriptionBilling\Http\Requests\UpdatePlanRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `['sometimes', 'string', 'max:150']`
    - `description`: `['sometimes', 'nullable', 'string', 'max:5000']`
    - `is_active`: `['sometimes', 'boolean']`
    - `tax_rate`: `['sometimes', 'nullable', 'numeric', 'min:0', 'max:100']`
    - `trial_period_days`: `['sometimes', 'integer', 'min:0', 'max:730']`
    - `renewal_price_increase_percent`: `['sometimes', 'numeric', 'min:0', 'max:100']`
    - `revenue_account_id`: `['sometimes', 'nullable', 'uuid', $this->existsInTenant('chart_of_accounts')]`
    - `deferred_revenue_account_id`: `['sometimes', 'nullable', 'uuid', $this->existsInTenant('chart_of_accounts')]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SubscriptionBilling\Http\Resources\PlanResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `plan_code`: `$this->plan_code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `billing_interval`: `$this->billing_interval`
  - `interval_count`: `(int) $this->interval_count`
  - `billing_alignment`: `$this->billing_alignment`
  - `pricing_model`: `$this->pricing_model`
  - `currency`: `$this->currency`
  - `setup_fee`: `(string) $this->setup_fee`
  - `base_price`: `(string) $this->base_price`
  - `tax_rate`: `$this->getRawOriginal('tax_rate')`
  - `trial_period_days`: `(int) $this->trial_period_days`
  - `renewal_price_increase_percent`: `(string) $this->renewal_price_increase_percent`
  - `revenue_account_id`: `$this->revenue_account_id`
  - `deferred_revenue_account_id`: `$this->deferred_revenue_account_id`
  - `is_active`: `(bool) $this->is_active`
  - `tiers`: `$this->whenLoaded('pricingTiers', fn(): array => $this->pricingTiers->map(fn(PricingTier $tier): array => ['tier_number' => (int) $tier->tier_number, 'from_quantity' => (string) $tier->from_quantity, 'to_quantity' => $tier->getRawOriginal('to_quantity'), 'unit_price' => (string) $tier->unit_price, 'flat_fee' => (string) $tier->flat_fee])->values()->all())`
  - `features`: `$this->whenLoaded('features', fn(): array => $this->features->map(fn(PlanFeature $feature): array => ['feature_code' => $feature->feature_code, 'name' => $feature->name, 'metric_type' => $feature->metric_type, 'included_quantity' => (string) $feature->included_quantity, 'overage_unit_price' => (string) $feature->overage_unit_price])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['pricingTiers', 'features']`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (array_key_exists($field, $data) && $data[$field] !== null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/subscriptions/revenue-contracts`

- **Route Name**: `subscriptions.revenue-contracts.index`
- **Action**: `Modules\SubscriptionBilling\Http\Controllers\RevenueRecognitionController@listContracts`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `status`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\SubscriptionBilling\Http\Resources\RevenueContractResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `contract_number`: `$this->contract_number`
  - `subscription_id`: `$this->subscription_id`
  - `total_transaction_price`: `(string) $this->total_transaction_price`
  - `currency`: `$this->currency`
  - `inception_date`: `$this->inception_date?->toDateString()`
  - `termination_date`: `$this->termination_date?->toDateString()`
  - `status`: `$this->status`
  - `performance_obligations`: `$this->whenLoaded('performanceObligations', fn(): array => $this->performanceObligations->map(fn(PerformanceObligation $pob): array => ['id' => $pob->id, 'pob_code' => $pob->pob_code, 'description' => $pob->description, 'recognition_method' => $pob->recognition_method, 'source_document_type' => $pob->source_document_type, 'source_document_id' => $pob->source_document_id, 'allocated_transaction_price' => (string) $pob->allocated_transaction_price, 'recognized_revenue_to_date' => (string) $pob->recognized_revenue_to_date, 'deferred_revenue_balance' => (string) $pob->deferred_revenue_balance, 'start_date' => $pob->start_date?->toDateString(), 'end_date' => $pob->end_date?->toDateString(), 'status' => $pob->status, 'schedules' => $pob->relationLoaded('revenueSchedules') ? RevenueScheduleResource::collection($pob->revenueSchedules)->resolve() : []])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\SubscriptionBilling\Http\Resources\RevenueScheduleResource`**:
    - `id`: `$this->id`
    - `performance_obligation_id`: `$this->performance_obligation_id`
    - `period_date`: `$this->period_date?->toDateString()`
    - `scheduled_amount`: `(string) $this->scheduled_amount`
    - `recognized_amount`: `(string) $this->recognized_amount`
    - `is_recognized`: `(bool) $this->is_recognized`
    - `recognized_at`: `$this->recognized_at?->toIso8601String()`
    - `journal_entry_id`: `$this->journal_entry_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/subscriptions/revenue-contracts/{id}`

- **Route Name**: `subscriptions.revenue-contracts.show`
- **Action**: `Modules\SubscriptionBilling\Http\Controllers\RevenueRecognitionController@showContract`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\SubscriptionBilling\Http\Resources\RevenueContractResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `contract_number`: `$this->contract_number`
  - `subscription_id`: `$this->subscription_id`
  - `total_transaction_price`: `(string) $this->total_transaction_price`
  - `currency`: `$this->currency`
  - `inception_date`: `$this->inception_date?->toDateString()`
  - `termination_date`: `$this->termination_date?->toDateString()`
  - `status`: `$this->status`
  - `performance_obligations`: `$this->whenLoaded('performanceObligations', fn(): array => $this->performanceObligations->map(fn(PerformanceObligation $pob): array => ['id' => $pob->id, 'pob_code' => $pob->pob_code, 'description' => $pob->description, 'recognition_method' => $pob->recognition_method, 'source_document_type' => $pob->source_document_type, 'source_document_id' => $pob->source_document_id, 'allocated_transaction_price' => (string) $pob->allocated_transaction_price, 'recognized_revenue_to_date' => (string) $pob->recognized_revenue_to_date, 'deferred_revenue_balance' => (string) $pob->deferred_revenue_balance, 'start_date' => $pob->start_date?->toDateString(), 'end_date' => $pob->end_date?->toDateString(), 'status' => $pob->status, 'schedules' => $pob->relationLoaded('revenueSchedules') ? RevenueScheduleResource::collection($pob->revenueSchedules)->resolve() : []])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\SubscriptionBilling\Http\Resources\RevenueScheduleResource`**:
    - `id`: `$this->id`
    - `performance_obligation_id`: `$this->performance_obligation_id`
    - `period_date`: `$this->period_date?->toDateString()`
    - `scheduled_amount`: `(string) $this->scheduled_amount`
    - `recognized_amount`: `(string) $this->recognized_amount`
    - `is_recognized`: `(bool) $this->is_recognized`
    - `recognized_at`: `$this->recognized_at?->toIso8601String()`
    - `journal_entry_id`: `$this->journal_entry_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['performanceObligations.revenueSchedules']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/subscriptions/revenue-recognition/recognize`

- **Route Name**: `subscriptions.revenue-recognition.recognize`
- **Action**: `Modules\SubscriptionBilling\Http\Controllers\RevenueRecognitionController@recognizeBatch`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SubscriptionBilling\Http\Requests\RecognizeRevenueRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `period_date`: `['nullable', 'date', 'before_or_equal:today']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['message' => 'Revenue recognized', 'data' => $result])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`, `$this->revenue->recognizeRevenue()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/subscriptions/usage`

- **Route Name**: `subscriptions.usage.record`
- **Action**: `Modules\SubscriptionBilling\Http\Controllers\UsageBillingController@recordUsage`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SubscriptionBilling\Http\Requests\RecordUsageRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `subscription_item_id`: `['required', 'uuid', $this->existsInTenant('sub_subscription_items')]`
    - `metric_code`: `['required', 'string', 'max:50']`
    - `quantity`: `['required', 'numeric', 'min:0', 'max:999999999']`
    - `event_timestamp`: `['nullable', 'date', 'before_or_equal:now']`
    - `idempotency_key`: `['nullable', 'string', 'max:120']`
    - `metadata`: `['nullable', 'array']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\SubscriptionBilling\Http\Resources\UsageEventResource`
  - `id`: `$this->id`
  - `subscription_id`: `$this->subscription_id`
  - `subscription_item_id`: `$this->subscription_item_id`
  - `metric_code`: `$this->metric_code`
  - `idempotency_key`: `$this->idempotency_key`
  - `quantity`: `(string) $this->quantity`
  - `event_timestamp`: `$this->event_timestamp?->toIso8601String()`
  - `is_processed`: `(bool) $this->is_processed`
  - `processed_at`: `$this->processed_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`, `$this->usage->recordUsage()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/subscriptions/usage`

- **Route Name**: `subscriptions.usage.index`
- **Action**: `Modules\SubscriptionBilling\Http\Controllers\UsageBillingController@listUsageEvents`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `subscription_id`
  - `metric_code`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\SubscriptionBilling\Http\Resources\UsageEventResource`
  - `id`: `$this->id`
  - `subscription_id`: `$this->subscription_id`
  - `subscription_item_id`: `$this->subscription_item_id`
  - `metric_code`: `$this->metric_code`
  - `idempotency_key`: `$this->idempotency_key`
  - `quantity`: `(string) $this->quantity`
  - `event_timestamp`: `$this->event_timestamp?->toIso8601String()`
  - `is_processed`: `(bool) $this->is_processed`
  - `processed_at`: `$this->processed_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

