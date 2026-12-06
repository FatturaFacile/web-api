# Modulo: FRANCHISE NETWORK

Totale endpoint: **60**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/franchise-network/agreements` | `franchise-network.agreements.index` | `Modules\FranchiseNetwork\Http\Controllers\AgreementController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network` |
| `POST` | `/api/v1/franchise-network/agreements` | `franchise-network.agreements.store` | `Modules\FranchiseNetwork\Http\Controllers\AgreementController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network` |
| `GET|HEAD` | `/api/v1/franchise-network/agreements/alerts` | `franchise-network.agreements.alerts` | `Modules\FranchiseNetwork\Http\Controllers\AgreementController@alerts` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network` |
| `GET|HEAD` | `/api/v1/franchise-network/agreements/{id}` | `franchise-network.agreements.show` | `Modules\FranchiseNetwork\Http\Controllers\AgreementController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network` |
| `PUT` | `/api/v1/franchise-network/agreements/{id}` | `franchise-network.agreements.update` | `Modules\FranchiseNetwork\Http\Controllers\AgreementController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network` |
| `DELETE` | `/api/v1/franchise-network/agreements/{id}` | `franchise-network.agreements.destroy` | `Modules\FranchiseNetwork\Http\Controllers\AgreementController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network` |
| `POST` | `/api/v1/franchise-network/agreements/{id}/activate` | `franchise-network.agreements.activate` | `Modules\FranchiseNetwork\Http\Controllers\AgreementController@activate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network` |
| `POST` | `/api/v1/franchise-network/agreements/{id}/renew` | `franchise-network.agreements.renew` | `Modules\FranchiseNetwork\Http\Controllers\AgreementController@renew` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network` |
| `POST` | `/api/v1/franchise-network/agreements/{id}/terminate` | `franchise-network.agreements.terminate` | `Modules\FranchiseNetwork\Http\Controllers\AgreementController@terminate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network` |
| `GET|HEAD` | `/api/v1/franchise-network/audit-actions` | `franchise-network.audit-actions.index` | `Modules\FranchiseNetwork\Http\Controllers\AuditController@actions` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network` |
| `POST` | `/api/v1/franchise-network/audit-actions/{id}/complete` | `franchise-network.audit-actions.complete` | `Modules\FranchiseNetwork\Http\Controllers\AuditController@completeAction` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network` |
| `GET|HEAD` | `/api/v1/franchise-network/audits` | `franchise-network.audits.index` | `Modules\FranchiseNetwork\Http\Controllers\AuditController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network` |
| `POST` | `/api/v1/franchise-network/audits` | `franchise-network.audits.store` | `Modules\FranchiseNetwork\Http\Controllers\AuditController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network` |
| `GET|HEAD` | `/api/v1/franchise-network/audits/{id}` | `franchise-network.audits.show` | `Modules\FranchiseNetwork\Http\Controllers\AuditController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network` |
| `PUT` | `/api/v1/franchise-network/audits/{id}/answers` | `franchise-network.audits.answers` | `Modules\FranchiseNetwork\Http\Controllers\AuditController@answers` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network` |
| `POST` | `/api/v1/franchise-network/audits/{id}/photos` | `franchise-network.audits.photos.store` | `Modules\FranchiseNetwork\Http\Controllers\AuditController@addPhoto` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network` |
| `GET|HEAD` | `/api/v1/franchise-network/audits/{id}/photos/{photoId}` | `franchise-network.audits.photos.show` | `Modules\FranchiseNetwork\Http\Controllers\AuditController@photo` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network` |
| `DELETE` | `/api/v1/franchise-network/audits/{id}/photos/{photoId}` | `franchise-network.audits.photos.destroy` | `Modules\FranchiseNetwork\Http\Controllers\AuditController@removePhoto` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network` |
| `POST` | `/api/v1/franchise-network/audits/{id}/submit` | `franchise-network.audits.submit` | `Modules\FranchiseNetwork\Http\Controllers\AuditController@submit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network` |
| `POST` | `/api/v1/franchise-network/benchmark/snapshot` | `franchise-network.benchmark.snapshot` | `Modules\FranchiseNetwork\Http\Controllers\NetworkController@snapshot` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network` |
| `GET|HEAD` | `/api/v1/franchise-network/benchmark/stats` | `franchise-network.benchmark.stats` | `Modules\FranchiseNetwork\Http\Controllers\NetworkController@stats` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network` |
| `GET|HEAD` | `/api/v1/franchise-network/dashboard` | `franchise-network.dashboard` | `Modules\FranchiseNetwork\Http\Controllers\NetworkController@dashboard` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network` |
| `GET|HEAD` | `/api/v1/franchise-network/formulas` | `franchise-network.formulas.index` | `Modules\FranchiseNetwork\Http\Controllers\FormulaController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network` |
| `POST` | `/api/v1/franchise-network/formulas` | `franchise-network.formulas.store` | `Modules\FranchiseNetwork\Http\Controllers\FormulaController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network` |
| `PUT` | `/api/v1/franchise-network/formulas/{id}` | `franchise-network.formulas.update` | `Modules\FranchiseNetwork\Http\Controllers\FormulaController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network` |
| `DELETE` | `/api/v1/franchise-network/formulas/{id}` | `franchise-network.formulas.destroy` | `Modules\FranchiseNetwork\Http\Controllers\FormulaController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network` |
| `POST` | `/api/v1/franchise-network/formulas/{id}/clone` | `franchise-network.formulas.clone` | `Modules\FranchiseNetwork\Http\Controllers\FormulaController@duplicate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network` |
| `POST` | `/api/v1/franchise-network/formulas/{id}/simulate` | `franchise-network.formulas.simulate` | `Modules\FranchiseNetwork\Http\Controllers\FormulaController@simulate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network` |
| `GET|HEAD` | `/api/v1/franchise-network/lookups` | `franchise-network.lookups` | `Modules\FranchiseNetwork\Http\Controllers\LookupController@lookups` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network` |
| `GET|HEAD` | `/api/v1/franchise-network/loyalty/settlement` | `franchise-network.loyalty.settlement` | `Modules\FranchiseNetwork\Http\Controllers\OperationsController@loyaltySettlement` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network` |
| `GET|HEAD` | `/api/v1/franchise-network/loyalty/transactions` | `franchise-network.loyalty.index` | `Modules\FranchiseNetwork\Http\Controllers\OperationsController@loyaltyIndex` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network` |
| `POST` | `/api/v1/franchise-network/loyalty/transactions` | `franchise-network.loyalty.store` | `Modules\FranchiseNetwork\Http\Controllers\OperationsController@loyaltyStore` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network` |
| `GET|HEAD` | `/api/v1/franchise-network/portal/benchmark` | `franchise-network.portal.benchmark` | `Modules\FranchiseNetwork\Http\Controllers\PortalController@benchmark` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network` |
| `GET|HEAD` | `/api/v1/franchise-network/portal/contract` | `franchise-network.portal.contract` | `Modules\FranchiseNetwork\Http\Controllers\PortalController@contract` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network` |
| `POST` | `/api/v1/franchise-network/portal/link` | `franchise-network.portal.link` | `Modules\FranchiseNetwork\Http\Controllers\PortalController@link` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network` |
| `GET|HEAD` | `/api/v1/franchise-network/portal/me` | `franchise-network.portal.me` | `Modules\FranchiseNetwork\Http\Controllers\PortalController@me` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network` |
| `GET|HEAD` | `/api/v1/franchise-network/portal/statements` | `franchise-network.portal.statements` | `Modules\FranchiseNetwork\Http\Controllers\PortalController@statements` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network` |
| `GET|HEAD` | `/api/v1/franchise-network/portal/syncs` | `franchise-network.portal.syncs` | `Modules\FranchiseNetwork\Http\Controllers\PortalController@syncs` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network` |
| `POST` | `/api/v1/franchise-network/portal/syncs/{id}/acknowledge` | `franchise-network.portal.acknowledge` | `Modules\FranchiseNetwork\Http\Controllers\PortalController@acknowledge` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network` |
| `GET|HEAD` | `/api/v1/franchise-network/purchases` | `franchise-network.purchases.index` | `Modules\FranchiseNetwork\Http\Controllers\OperationsController@purchasesIndex` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network` |
| `GET|HEAD` | `/api/v1/franchise-network/pushes` | `franchise-network.pushes.index` | `Modules\FranchiseNetwork\Http\Controllers\CatalogPushController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network` |
| `POST` | `/api/v1/franchise-network/pushes` | `franchise-network.pushes.store` | `Modules\FranchiseNetwork\Http\Controllers\CatalogPushController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network` |
| `GET|HEAD` | `/api/v1/franchise-network/pushes/{id}` | `franchise-network.pushes.show` | `Modules\FranchiseNetwork\Http\Controllers\CatalogPushController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network` |
| `POST` | `/api/v1/franchise-network/pushes/{id}/dispatch` | `franchise-network.pushes.dispatch` | `Modules\FranchiseNetwork\Http\Controllers\CatalogPushController@deliver` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network` |
| `POST` | `/api/v1/franchise-network/pushes/{id}/retry` | `franchise-network.pushes.retry` | `Modules\FranchiseNetwork\Http\Controllers\CatalogPushController@retry` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network` |
| `GET|HEAD` | `/api/v1/franchise-network/royalty-runs` | `franchise-network.runs.index` | `Modules\FranchiseNetwork\Http\Controllers\RoyaltyRunController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network` |
| `POST` | `/api/v1/franchise-network/royalty-runs` | `franchise-network.runs.calculate` | `Modules\FranchiseNetwork\Http\Controllers\RoyaltyRunController@calculate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network` |
| `GET|HEAD` | `/api/v1/franchise-network/royalty-runs/{id}` | `franchise-network.runs.show` | `Modules\FranchiseNetwork\Http\Controllers\RoyaltyRunController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network` |
| `GET|HEAD` | `/api/v1/franchise-network/royalty-runs/{id}/batches` | `franchise-network.runs.batches` | `Modules\FranchiseNetwork\Http\Controllers\RoyaltyRunController@batches` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network` |
| `POST` | `/api/v1/franchise-network/royalty-runs/{id}/invoice` | `franchise-network.runs.invoice` | `Modules\FranchiseNetwork\Http\Controllers\RoyaltyRunController@invoice` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network` |
| `GET|HEAD` | `/api/v1/franchise-network/sell-out` | `franchise-network.sell-out.index` | `Modules\FranchiseNetwork\Http\Controllers\OperationsController@sellOutIndex` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network` |
| `POST` | `/api/v1/franchise-network/sell-out/import` | `franchise-network.sell-out.import` | `Modules\FranchiseNetwork\Http\Controllers\OperationsController@sellOutImport` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network` |
| `GET|HEAD` | `/api/v1/franchise-network/stores` | `franchise-network.stores.index` | `Modules\FranchiseNetwork\Http\Controllers\StoreController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network` |
| `POST` | `/api/v1/franchise-network/stores` | `franchise-network.stores.store` | `Modules\FranchiseNetwork\Http\Controllers\StoreController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network` |
| `GET|HEAD` | `/api/v1/franchise-network/stores/{id}` | `franchise-network.stores.show` | `Modules\FranchiseNetwork\Http\Controllers\StoreController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network` |
| `PUT` | `/api/v1/franchise-network/stores/{id}` | `franchise-network.stores.update` | `Modules\FranchiseNetwork\Http\Controllers\StoreController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network` |
| `DELETE` | `/api/v1/franchise-network/stores/{id}` | `franchise-network.stores.destroy` | `Modules\FranchiseNetwork\Http\Controllers\StoreController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network` |
| `POST` | `/api/v1/franchise-network/stores/{id}/link-code` | `franchise-network.stores.link-code` | `Modules\FranchiseNetwork\Http\Controllers\StoreController@linkCode` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network` |
| `PUT` | `/api/v1/franchise-network/stores/{id}/purchases/{period}` | `franchise-network.purchases.save` | `Modules\FranchiseNetwork\Http\Controllers\OperationsController@purchasesSave` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network` |
| `PUT` | `/api/v1/franchise-network/stores/{id}/sell-out/{period}` | `franchise-network.sell-out.save` | `Modules\FranchiseNetwork\Http\Controllers\OperationsController@sellOutSave` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/franchise-network/agreements`

- **Route Name**: `franchise-network.agreements.index`
- **Action**: `Modules\FranchiseNetwork\Http\Controllers\AgreementController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `status`
  - `store_id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FranchiseNetwork\Http\Requests\ListFiltersRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `q`: `['sometimes', 'nullable', 'string', 'max:100']`
    - `status`: `['sometimes', 'nullable', 'string', 'max:30']`
    - `store_id`: `['sometimes', 'nullable', 'uuid']`
    - `period`: `['sometimes', 'nullable', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/']`
    - `per_page`: `['sometimes', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\FranchiseNetwork\Http\Resources\AgreementResource`
  - `id`: `$this->id`
  - `store_id`: `$this->store_id`
  - `store_code`: `$this->store?->code`
  - `store_name`: `$this->store?->name`
  - `formula_id`: `$this->formula_id`
  - `agreement_number`: `$this->agreement_number`
  - `status`: `$this->status->value`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `disclosure_delivered_on`: `$this->disclosure_delivered_on?->toDateString()`
  - `signed_on`: `$this->signed_on?->toDateString()`
  - `start_date`: `$this->start_date->toDateString()`
  - `end_date`: `$this->end_date->toDateString()`
  - `term_months`: `$this->term_months`
  - `auto_renew`: `$this->auto_renew`
  - `renewal_notice_days`: `$this->renewal_notice_days`
  - `exclusivity_zone`: `$this->exclusivity_zone`
  - `entry_fee`: `$this->entry_fee`
  - `entry_fee_deferral_months`: `$this->entry_fee_deferral_months`
  - `min_purchase_amount`: `$this->min_purchase_amount`
  - `min_purchase_source`: `$this->min_purchase_source`
  - `approved_supplier_ids`: `$this->approved_supplier_ids`
  - `guarantee_type`: `$this->guarantee_type->value`
  - `guarantee_amount`: `$this->guarantee_amount`
  - `guarantee_reference`: `$this->guarantee_reference`
  - `guarantee_expires_on`: `$this->guarantee_expires_on?->toDateString()`
  - `payment_method`: `$this->payment_method->value`
  - `mandate_reference`: `$this->mandate_reference`
  - `mandate_signed_on`: `$this->mandate_signed_on?->toDateString()`
  - `currency`: `$this->currency`
  - `non_binding_pricing`: `$this->non_binding_pricing`
  - `notes`: `$this->when(!$request->routeIs('franchise-network.portal.*'), $this->notes)`
  - `findings`: `$this->findings`
  - `alerts`: `$this->alerts`
  - `deferrals`: `DeferralResource::collection($this->whenLoaded('deferrals'))`
  - **Nested Resource `Modules\FranchiseNetwork\Http\Resources\DeferralResource`**:
    - `period`: `$this->period`
    - `amount`: `$this->amount`
    - `recognized`: `$this->recognized_at !== null`
    - `recognized_at`: `$this->recognized_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'store'`
- **Service / Action Calls**: `$this->agreements->findings()`, `$this->agreements->alerts()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/franchise-network/agreements`

- **Route Name**: `franchise-network.agreements.store`
- **Action**: `Modules\FranchiseNetwork\Http\Controllers\AgreementController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FranchiseNetwork\Http\Requests\SaveAgreementRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `store_id`: `[$required, 'uuid', $this->tenantExists('frn_stores')]`
    - `formula_id`: `['nullable', 'uuid', $this->tenantOrGlobalExists('frn_formulas')]`
    - `agreement_number`: `['sometimes', 'string', 'max:40', $this->tenantUnique('frn_agreements', 'agreement_number')->ignore($this->route('id'))]`
    - `jurisdiction`: `['sometimes', Rule::in(Jurisdiction::values())]`
    - `disclosure_delivered_on`: `['nullable', 'date']`
    - `signed_on`: `['nullable', 'date']`
    - `start_date`: `[$required, 'date']`
    - `end_date`: `[$required, 'date']`
    - `auto_renew`: `['sometimes', 'boolean']`
    - `renewal_notice_days`: `['sometimes', 'integer', 'min:0', 'max:730']`
    - `exclusivity_zone`: `['nullable', 'array']`
    - `exclusivity_zone.label`: `['nullable', 'string', 'max:200']`
    - `exclusivity_zone.postal_codes`: `['nullable', 'array', 'max:200']`
    - `exclusivity_zone.postal_codes.*`: `['string', 'max:12']`
    - `exclusivity_zone.radius_km`: `['nullable', 'numeric', 'min:0', 'max:500']`
    - `entry_fee`: `['sometimes', 'numeric', 'min:0']`
    - `entry_fee_deferral_months`: `['sometimes', 'integer', 'min:0', 'max:120']`
    - `min_purchase_amount`: `['sometimes', 'numeric', 'min:0']`
    - `min_purchase_source`: `['sometimes', Rule::in(['central_warehouse', 'approved_suppliers'])]`
    - `approved_supplier_ids`: `['nullable', 'array']`
    - `approved_supplier_ids.*`: `['uuid']`
    - `guarantee_type`: `['sometimes', Rule::in(GuaranteeType::values())]`
    - `guarantee_amount`: `['sometimes', 'numeric', 'min:0']`
    - `guarantee_reference`: `['nullable', 'string', 'max:80']`
    - `guarantee_expires_on`: `['nullable', 'date']`
    - `payment_method`: `['sometimes', Rule::in(PaymentMethod::values())]`
    - `mandate_reference`: `['nullable', 'string', 'max:60']`
    - `mandate_signed_on`: `['nullable', 'date']`
    - `currency`: `['sometimes', Rule::in(['EUR', 'CHF'])]`
    - `non_binding_pricing`: `['sometimes', 'boolean']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `successResponse($this->resource($agreement->load(['store', 'deferrals'])), $this->message('saved'), 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['store', 'deferrals']`
- **Service / Action Calls**: `$this->agreements->save()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/franchise-network/agreements/alerts`

- **Route Name**: `franchise-network.agreements.alerts`
- **Action**: `Modules\FranchiseNetwork\Http\Controllers\AgreementController@alerts`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\FranchiseNetwork\Http\Resources\AgreementResource`
  - `id`: `$this->id`
  - `store_id`: `$this->store_id`
  - `store_code`: `$this->store?->code`
  - `store_name`: `$this->store?->name`
  - `formula_id`: `$this->formula_id`
  - `agreement_number`: `$this->agreement_number`
  - `status`: `$this->status->value`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `disclosure_delivered_on`: `$this->disclosure_delivered_on?->toDateString()`
  - `signed_on`: `$this->signed_on?->toDateString()`
  - `start_date`: `$this->start_date->toDateString()`
  - `end_date`: `$this->end_date->toDateString()`
  - `term_months`: `$this->term_months`
  - `auto_renew`: `$this->auto_renew`
  - `renewal_notice_days`: `$this->renewal_notice_days`
  - `exclusivity_zone`: `$this->exclusivity_zone`
  - `entry_fee`: `$this->entry_fee`
  - `entry_fee_deferral_months`: `$this->entry_fee_deferral_months`
  - `min_purchase_amount`: `$this->min_purchase_amount`
  - `min_purchase_source`: `$this->min_purchase_source`
  - `approved_supplier_ids`: `$this->approved_supplier_ids`
  - `guarantee_type`: `$this->guarantee_type->value`
  - `guarantee_amount`: `$this->guarantee_amount`
  - `guarantee_reference`: `$this->guarantee_reference`
  - `guarantee_expires_on`: `$this->guarantee_expires_on?->toDateString()`
  - `payment_method`: `$this->payment_method->value`
  - `mandate_reference`: `$this->mandate_reference`
  - `mandate_signed_on`: `$this->mandate_signed_on?->toDateString()`
  - `currency`: `$this->currency`
  - `non_binding_pricing`: `$this->non_binding_pricing`
  - `notes`: `$this->when(!$request->routeIs('franchise-network.portal.*'), $this->notes)`
  - `findings`: `$this->findings`
  - `alerts`: `$this->alerts`
  - `deferrals`: `DeferralResource::collection($this->whenLoaded('deferrals'))`
  - **Nested Resource `Modules\FranchiseNetwork\Http\Resources\DeferralResource`**:
    - `period`: `$this->period`
    - `amount`: `$this->amount`
    - `recognized`: `$this->recognized_at !== null`
    - `recognized_at`: `$this->recognized_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->agreements->findings()`, `$this->agreements->attentionList()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/franchise-network/agreements/{id}`

- **Route Name**: `franchise-network.agreements.show`
- **Action**: `Modules\FranchiseNetwork\Http\Controllers\AgreementController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($this->resource($agreement), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['store', 'deferrals']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/franchise-network/agreements/{id}`

- **Route Name**: `franchise-network.agreements.update`
- **Action**: `Modules\FranchiseNetwork\Http\Controllers\AgreementController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FranchiseNetwork\Http\Requests\SaveAgreementRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `store_id`: `[$required, 'uuid', $this->tenantExists('frn_stores')]`
    - `formula_id`: `['nullable', 'uuid', $this->tenantOrGlobalExists('frn_formulas')]`
    - `agreement_number`: `['sometimes', 'string', 'max:40', $this->tenantUnique('frn_agreements', 'agreement_number')->ignore($this->route('id'))]`
    - `jurisdiction`: `['sometimes', Rule::in(Jurisdiction::values())]`
    - `disclosure_delivered_on`: `['nullable', 'date']`
    - `signed_on`: `['nullable', 'date']`
    - `start_date`: `[$required, 'date']`
    - `end_date`: `[$required, 'date']`
    - `auto_renew`: `['sometimes', 'boolean']`
    - `renewal_notice_days`: `['sometimes', 'integer', 'min:0', 'max:730']`
    - `exclusivity_zone`: `['nullable', 'array']`
    - `exclusivity_zone.label`: `['nullable', 'string', 'max:200']`
    - `exclusivity_zone.postal_codes`: `['nullable', 'array', 'max:200']`
    - `exclusivity_zone.postal_codes.*`: `['string', 'max:12']`
    - `exclusivity_zone.radius_km`: `['nullable', 'numeric', 'min:0', 'max:500']`
    - `entry_fee`: `['sometimes', 'numeric', 'min:0']`
    - `entry_fee_deferral_months`: `['sometimes', 'integer', 'min:0', 'max:120']`
    - `min_purchase_amount`: `['sometimes', 'numeric', 'min:0']`
    - `min_purchase_source`: `['sometimes', Rule::in(['central_warehouse', 'approved_suppliers'])]`
    - `approved_supplier_ids`: `['nullable', 'array']`
    - `approved_supplier_ids.*`: `['uuid']`
    - `guarantee_type`: `['sometimes', Rule::in(GuaranteeType::values())]`
    - `guarantee_amount`: `['sometimes', 'numeric', 'min:0']`
    - `guarantee_reference`: `['nullable', 'string', 'max:80']`
    - `guarantee_expires_on`: `['nullable', 'date']`
    - `payment_method`: `['sometimes', Rule::in(PaymentMethod::values())]`
    - `mandate_reference`: `['nullable', 'string', 'max:60']`
    - `mandate_signed_on`: `['nullable', 'date']`
    - `currency`: `['sometimes', Rule::in(['EUR', 'CHF'])]`
    - `non_binding_pricing`: `['sometimes', 'boolean']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($this->resource($agreement->load(['store', 'deferrals'])), $this->message('saved'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['store', 'deferrals']`
- **Service / Action Calls**: `$this->agreements->save()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/franchise-network/agreements/{id}`

- **Route Name**: `franchise-network.agreements.destroy`
- **Action**: `Modules\FranchiseNetwork\Http\Controllers\AgreementController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404, 409)
- **Inline Response**: `successResponse(null, $this->message('deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($agreement->status !== AgreementStatus::Draft)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/franchise-network/agreements/{id}/activate`

- **Route Name**: `franchise-network.agreements.activate`
- **Action**: `Modules\FranchiseNetwork\Http\Controllers\AgreementController@activate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($this->resource($this->agreements->activate($agreement, $this->userId())->load(['store', 'deferrals'])), $this->message('agreement_activated'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['store', 'deferrals']`
- **Service / Action Calls**: `$this->agreements->activate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/franchise-network/agreements/{id}/renew`

- **Route Name**: `franchise-network.agreements.renew`
- **Action**: `Modules\FranchiseNetwork\Http\Controllers\AgreementController@renew`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FranchiseNetwork\Http\Requests\RenewAgreementRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `end_date`: `['required', 'date']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **Inline Response**: `successResponse($this->resource($this->agreements->renew($agreement, (string) $request->validated('end_date'), $this->userId())->load('store')), $this->message('agreement_renewed'), 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'store'`
- **Service / Action Calls**: `$this->agreements->renew()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/franchise-network/agreements/{id}/terminate`

- **Route Name**: `franchise-network.agreements.terminate`
- **Action**: `Modules\FranchiseNetwork\Http\Controllers\AgreementController@terminate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($this->resource($this->agreements->terminate($agreement, $this->userId())->load('store')), $this->message('agreement_terminated'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'store'`
- **Service / Action Calls**: `$this->agreements->terminate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/franchise-network/audit-actions`

- **Route Name**: `franchise-network.audit-actions.index`
- **Action**: `Modules\FranchiseNetwork\Http\Controllers\AuditController@actions`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `status`
  - `store_id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FranchiseNetwork\Http\Requests\ListFiltersRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `q`: `['sometimes', 'nullable', 'string', 'max:100']`
    - `status`: `['sometimes', 'nullable', 'string', 'max:30']`
    - `store_id`: `['sometimes', 'nullable', 'uuid']`
    - `period`: `['sometimes', 'nullable', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/']`
    - `per_page`: `['sometimes', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/franchise-network/audit-actions/{id}/complete`

- **Route Name**: `franchise-network.audit-actions.complete`
- **Action**: `Modules\FranchiseNetwork\Http\Controllers\AuditController@completeAction`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FranchiseNetwork\Http\Requests\CompleteActionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `completion_note`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\FranchiseNetwork\Http\Resources\AuditActionResource`
  - `id`: `$this->id`
  - `audit_id`: `$this->audit_id`
  - `store_id`: `$this->store_id`
  - `criterion_code`: `$this->criterion_code`
  - `description`: `$this->description`
  - `due_date`: `$this->due_date->toDateString()`
  - `status`: `$this->status->value`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `completion_note`: `$this->completion_note`
  - `overdue`: `$this->status->value === 'open' && $this->due_date->isPast()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->audits->completeAction()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/franchise-network/audits`

- **Route Name**: `franchise-network.audits.index`
- **Action**: `Modules\FranchiseNetwork\Http\Controllers\AuditController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `store_id`
  - `status`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FranchiseNetwork\Http\Requests\ListFiltersRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `q`: `['sometimes', 'nullable', 'string', 'max:100']`
    - `status`: `['sometimes', 'nullable', 'string', 'max:30']`
    - `store_id`: `['sometimes', 'nullable', 'uuid']`
    - `period`: `['sometimes', 'nullable', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/']`
    - `per_page`: `['sometimes', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['store', 'template']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/franchise-network/audits`

- **Route Name**: `franchise-network.audits.store`
- **Action**: `Modules\FranchiseNetwork\Http\Controllers\AuditController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FranchiseNetwork\Http\Requests\StartAuditRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `store_id`: `['required', 'uuid', $this->tenantExists('frn_stores')]`
    - `template_id`: `['required', 'uuid', $this->tenantOrGlobalExists('frn_audit_templates')]`
    - `audited_on`: `['nullable', 'date']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\FranchiseNetwork\Http\Resources\AuditResource`
  - `id`: `$this->id`
  - `store_id`: `$this->store_id`
  - `store_code`: `$this->store?->code`
  - `store_name`: `$this->store?->name`
  - `template_id`: `$this->template_id`
  - `template_code`: `$this->template?->code`
  - `auditor_id`: `$this->auditor_id`
  - `status`: `$this->status->value`
  - `audited_on`: `$this->audited_on->toDateString()`
  - `score`: `$this->score`
  - `max_score`: `$this->max_score`
  - `score_percent`: `$this->score_percent`
  - `passed`: `$this->passed`
  - `notes`: `$this->notes`
  - `answers`: `$this->answers ?? []`
  - `photos`: `array_map(static fn(array $photo): array => ['id' => $photo['id'], 'original_name' => $photo['original_name'], 'mime' => $photo['mime'], 'size' => $photo['size'], 'criterion_code' => $photo['criterion_code'] ?? null, 'caption' => $photo['caption'] ?? null, 'taken_at' => $photo['taken_at']], $this->photos ?? [])`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `actions`: `AuditActionResource::collection($this->whenLoaded('actions'))`
  - **Nested Resource `Modules\FranchiseNetwork\Http\Resources\AuditActionResource`**:
    - `id`: `$this->id`
    - `audit_id`: `$this->audit_id`
    - `store_id`: `$this->store_id`
    - `criterion_code`: `$this->criterion_code`
    - `description`: `$this->description`
    - `due_date`: `$this->due_date->toDateString()`
    - `status`: `$this->status->value`
    - `completed_at`: `$this->completed_at?->toIso8601String()`
    - `completion_note`: `$this->completion_note`
    - `overdue`: `$this->status->value === 'open' && $this->due_date->isPast()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['store', 'template']`
- **Service / Action Calls**: `$this->audits->start()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/franchise-network/audits/{id}`

- **Route Name**: `franchise-network.audits.show`
- **Action**: `Modules\FranchiseNetwork\Http\Controllers\AuditController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\FranchiseNetwork\Http\Resources\AuditResource`
  - `id`: `$this->id`
  - `store_id`: `$this->store_id`
  - `store_code`: `$this->store?->code`
  - `store_name`: `$this->store?->name`
  - `template_id`: `$this->template_id`
  - `template_code`: `$this->template?->code`
  - `auditor_id`: `$this->auditor_id`
  - `status`: `$this->status->value`
  - `audited_on`: `$this->audited_on->toDateString()`
  - `score`: `$this->score`
  - `max_score`: `$this->max_score`
  - `score_percent`: `$this->score_percent`
  - `passed`: `$this->passed`
  - `notes`: `$this->notes`
  - `answers`: `$this->answers ?? []`
  - `photos`: `array_map(static fn(array $photo): array => ['id' => $photo['id'], 'original_name' => $photo['original_name'], 'mime' => $photo['mime'], 'size' => $photo['size'], 'criterion_code' => $photo['criterion_code'] ?? null, 'caption' => $photo['caption'] ?? null, 'taken_at' => $photo['taken_at']], $this->photos ?? [])`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `actions`: `AuditActionResource::collection($this->whenLoaded('actions'))`
  - **Nested Resource `Modules\FranchiseNetwork\Http\Resources\AuditActionResource`**:
    - `id`: `$this->id`
    - `audit_id`: `$this->audit_id`
    - `store_id`: `$this->store_id`
    - `criterion_code`: `$this->criterion_code`
    - `description`: `$this->description`
    - `due_date`: `$this->due_date->toDateString()`
    - `status`: `$this->status->value`
    - `completed_at`: `$this->completed_at?->toIso8601String()`
    - `completion_note`: `$this->completion_note`
    - `overdue`: `$this->status->value === 'open' && $this->due_date->isPast()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['store', 'template', 'actions']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/franchise-network/audits/{id}/answers`

- **Route Name**: `franchise-network.audits.answers`
- **Action**: `Modules\FranchiseNetwork\Http\Controllers\AuditController@answers`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FranchiseNetwork\Http\Requests\AuditAnswersRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `answers`: `['required', 'array', 'min:1', 'max:200']`
    - `answers.*.criterion_code`: `['required', 'string', 'max:60']`
    - `answers.*.score`: `['required', 'numeric', 'min:0', 'max:100']`
    - `answers.*.notes`: `['nullable', 'string', 'max:2000']`
    - `notes`: `['nullable', 'string', 'max:5000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\FranchiseNetwork\Http\Resources\AuditResource`
  - `id`: `$this->id`
  - `store_id`: `$this->store_id`
  - `store_code`: `$this->store?->code`
  - `store_name`: `$this->store?->name`
  - `template_id`: `$this->template_id`
  - `template_code`: `$this->template?->code`
  - `auditor_id`: `$this->auditor_id`
  - `status`: `$this->status->value`
  - `audited_on`: `$this->audited_on->toDateString()`
  - `score`: `$this->score`
  - `max_score`: `$this->max_score`
  - `score_percent`: `$this->score_percent`
  - `passed`: `$this->passed`
  - `notes`: `$this->notes`
  - `answers`: `$this->answers ?? []`
  - `photos`: `array_map(static fn(array $photo): array => ['id' => $photo['id'], 'original_name' => $photo['original_name'], 'mime' => $photo['mime'], 'size' => $photo['size'], 'criterion_code' => $photo['criterion_code'] ?? null, 'caption' => $photo['caption'] ?? null, 'taken_at' => $photo['taken_at']], $this->photos ?? [])`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `actions`: `AuditActionResource::collection($this->whenLoaded('actions'))`
  - **Nested Resource `Modules\FranchiseNetwork\Http\Resources\AuditActionResource`**:
    - `id`: `$this->id`
    - `audit_id`: `$this->audit_id`
    - `store_id`: `$this->store_id`
    - `criterion_code`: `$this->criterion_code`
    - `description`: `$this->description`
    - `due_date`: `$this->due_date->toDateString()`
    - `status`: `$this->status->value`
    - `completed_at`: `$this->completed_at?->toIso8601String()`
    - `completion_note`: `$this->completion_note`
    - `overdue`: `$this->status->value === 'open' && $this->due_date->isPast()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['store', 'template']`
- **Service / Action Calls**: `$this->audits->saveAnswers()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/franchise-network/audits/{id}/photos`

- **Route Name**: `franchise-network.audits.photos.store`
- **Action**: `Modules\FranchiseNetwork\Http\Controllers\AuditController@addPhoto`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FranchiseNetwork\Http\Requests\AuditPhotoRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `photo`: `['required', 'file', 'image', 'max:' . config('franchise_network.audit.photo_max_kb')]`
    - `criterion_code`: `['nullable', 'string', 'max:60']`
    - `caption`: `['nullable', 'string', 'max:200']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\FranchiseNetwork\Http\Resources\AuditResource`
  - `id`: `$this->id`
  - `store_id`: `$this->store_id`
  - `store_code`: `$this->store?->code`
  - `store_name`: `$this->store?->name`
  - `template_id`: `$this->template_id`
  - `template_code`: `$this->template?->code`
  - `auditor_id`: `$this->auditor_id`
  - `status`: `$this->status->value`
  - `audited_on`: `$this->audited_on->toDateString()`
  - `score`: `$this->score`
  - `max_score`: `$this->max_score`
  - `score_percent`: `$this->score_percent`
  - `passed`: `$this->passed`
  - `notes`: `$this->notes`
  - `answers`: `$this->answers ?? []`
  - `photos`: `array_map(static fn(array $photo): array => ['id' => $photo['id'], 'original_name' => $photo['original_name'], 'mime' => $photo['mime'], 'size' => $photo['size'], 'criterion_code' => $photo['criterion_code'] ?? null, 'caption' => $photo['caption'] ?? null, 'taken_at' => $photo['taken_at']], $this->photos ?? [])`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `actions`: `AuditActionResource::collection($this->whenLoaded('actions'))`
  - **Nested Resource `Modules\FranchiseNetwork\Http\Resources\AuditActionResource`**:
    - `id`: `$this->id`
    - `audit_id`: `$this->audit_id`
    - `store_id`: `$this->store_id`
    - `criterion_code`: `$this->criterion_code`
    - `description`: `$this->description`
    - `due_date`: `$this->due_date->toDateString()`
    - `status`: `$this->status->value`
    - `completed_at`: `$this->completed_at?->toIso8601String()`
    - `completion_note`: `$this->completion_note`
    - `overdue`: `$this->status->value === 'open' && $this->due_date->isPast()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['store', 'template']`
- **Service / Action Calls**: `$this->audits->addPhoto()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/franchise-network/audits/{id}/photos/{photoId}`

- **Route Name**: `franchise-network.audits.photos.show`
- **Action**: `Modules\FranchiseNetwork\Http\Controllers\AuditController@photo`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network`

#### Parametri di Route e Query String
- **Route Params**: `id`, `photoId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->audits->photo()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/franchise-network/audits/{id}/photos/{photoId}`

- **Route Name**: `franchise-network.audits.photos.destroy`
- **Action**: `Modules\FranchiseNetwork\Http\Controllers\AuditController@removePhoto`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network`

#### Parametri di Route e Query String
- **Route Params**: `id`, `photoId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\FranchiseNetwork\Http\Resources\AuditResource`
  - `id`: `$this->id`
  - `store_id`: `$this->store_id`
  - `store_code`: `$this->store?->code`
  - `store_name`: `$this->store?->name`
  - `template_id`: `$this->template_id`
  - `template_code`: `$this->template?->code`
  - `auditor_id`: `$this->auditor_id`
  - `status`: `$this->status->value`
  - `audited_on`: `$this->audited_on->toDateString()`
  - `score`: `$this->score`
  - `max_score`: `$this->max_score`
  - `score_percent`: `$this->score_percent`
  - `passed`: `$this->passed`
  - `notes`: `$this->notes`
  - `answers`: `$this->answers ?? []`
  - `photos`: `array_map(static fn(array $photo): array => ['id' => $photo['id'], 'original_name' => $photo['original_name'], 'mime' => $photo['mime'], 'size' => $photo['size'], 'criterion_code' => $photo['criterion_code'] ?? null, 'caption' => $photo['caption'] ?? null, 'taken_at' => $photo['taken_at']], $this->photos ?? [])`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `actions`: `AuditActionResource::collection($this->whenLoaded('actions'))`
  - **Nested Resource `Modules\FranchiseNetwork\Http\Resources\AuditActionResource`**:
    - `id`: `$this->id`
    - `audit_id`: `$this->audit_id`
    - `store_id`: `$this->store_id`
    - `criterion_code`: `$this->criterion_code`
    - `description`: `$this->description`
    - `due_date`: `$this->due_date->toDateString()`
    - `status`: `$this->status->value`
    - `completed_at`: `$this->completed_at?->toIso8601String()`
    - `completion_note`: `$this->completion_note`
    - `overdue`: `$this->status->value === 'open' && $this->due_date->isPast()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['store', 'template']`
- **Service / Action Calls**: `$this->audits->removePhoto()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/franchise-network/audits/{id}/submit`

- **Route Name**: `franchise-network.audits.submit`
- **Action**: `Modules\FranchiseNetwork\Http\Controllers\AuditController@submit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\FranchiseNetwork\Http\Resources\AuditResource`
  - `id`: `$this->id`
  - `store_id`: `$this->store_id`
  - `store_code`: `$this->store?->code`
  - `store_name`: `$this->store?->name`
  - `template_id`: `$this->template_id`
  - `template_code`: `$this->template?->code`
  - `auditor_id`: `$this->auditor_id`
  - `status`: `$this->status->value`
  - `audited_on`: `$this->audited_on->toDateString()`
  - `score`: `$this->score`
  - `max_score`: `$this->max_score`
  - `score_percent`: `$this->score_percent`
  - `passed`: `$this->passed`
  - `notes`: `$this->notes`
  - `answers`: `$this->answers ?? []`
  - `photos`: `array_map(static fn(array $photo): array => ['id' => $photo['id'], 'original_name' => $photo['original_name'], 'mime' => $photo['mime'], 'size' => $photo['size'], 'criterion_code' => $photo['criterion_code'] ?? null, 'caption' => $photo['caption'] ?? null, 'taken_at' => $photo['taken_at']], $this->photos ?? [])`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `actions`: `AuditActionResource::collection($this->whenLoaded('actions'))`
  - **Nested Resource `Modules\FranchiseNetwork\Http\Resources\AuditActionResource`**:
    - `id`: `$this->id`
    - `audit_id`: `$this->audit_id`
    - `store_id`: `$this->store_id`
    - `criterion_code`: `$this->criterion_code`
    - `description`: `$this->description`
    - `due_date`: `$this->due_date->toDateString()`
    - `status`: `$this->status->value`
    - `completed_at`: `$this->completed_at?->toIso8601String()`
    - `completion_note`: `$this->completion_note`
    - `overdue`: `$this->status->value === 'open' && $this->due_date->isPast()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['store', 'template', 'actions']`
- **Service / Action Calls**: `$this->audits->submit()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/franchise-network/benchmark/snapshot`

- **Route Name**: `franchise-network.benchmark.snapshot`
- **Action**: `Modules\FranchiseNetwork\Http\Controllers\NetworkController@snapshot`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FranchiseNetwork\Http\Requests\PeriodRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `period`: `['required', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($this->benchmark->snapshot((string) $request->validated('period')), $this->message('benchmark_computed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->benchmark->snapshot()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/franchise-network/benchmark/stats`

- **Route Name**: `franchise-network.benchmark.stats`
- **Action**: `Modules\FranchiseNetwork\Http\Controllers\NetworkController@stats`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['period' => $this->period(), 'rows' => BenchmarkNetworkStat::query()->where('period', $this->period())->orderBy('cluster')->get()->map(static fn(BenchmarkNetworkStat $stat): array => ['cluster' => $stat->cluster, 'metric' => $stat->metric, 'label' => LocalizedText::pick($dimensions->get($stat->metric)?->labels, $locale), 'average' => $stat->average, 'median' => $stat->median, 'p75' => $stat->p75, 'sample_size' => $stat->sample_size])->all()], $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/franchise-network/dashboard`

- **Route Name**: `franchise-network.dashboard`
- **Action**: `Modules\FranchiseNetwork\Http\Controllers\NetworkController@dashboard`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($this->dashboard->overview($this->period()), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->dashboard->overview()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/franchise-network/formulas`

- **Route Name**: `franchise-network.formulas.index`
- **Action**: `Modules\FranchiseNetwork\Http\Controllers\FormulaController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\FranchiseNetwork\Http\Resources\FormulaResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `label`: `LocalizedText::pick($this->labels, app()->getLocale())`
  - `labels`: `$this->labels`
  - `description`: `LocalizedText::pick($this->descriptions, app()->getLocale())`
  - `descriptions`: `$this->descriptions`
  - `is_preset`: `$this->is_preset`
  - `royalty_tiers`: `$this->royalty_tiers`
  - `marketing_tiers`: `$this->marketing_tiers`
  - `minimum_guarantee`: `$this->minimum_guarantee`
  - `startup_months`: `$this->startup_months`
  - `startup_mode`: `$this->startup_mode->value`
  - `startup_reduction_percent`: `$this->startup_reduction_percent`
  - `ramp_start_percent`: `$this->ramp_start_percent`
  - `startup_applies_to_marketing`: `$this->startup_applies_to_marketing`
  - `currency`: `$this->currency`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/franchise-network/formulas`

- **Route Name**: `franchise-network.formulas.store`
- **Action**: `Modules\FranchiseNetwork\Http\Controllers\FormulaController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FranchiseNetwork\Http\Requests\SaveFormulaRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$required, 'string', 'max:40', $this->tenantUnique('frn_formulas', 'code')->ignore($this->route('id'))]`
    - `labels`: `[$required, 'array']`
    - `labels.*`: `['string', 'max:160']`
    - `descriptions`: `['nullable', 'array']`
    - `descriptions.*`: `['string', 'max:500']`
    - `royalty_tiers`: `[$required, 'array', 'min:1', 'max:12']`
    - `royalty_tiers.*.from`: `['required', 'numeric', 'min:0']`
    - `royalty_tiers.*.to`: `['nullable', 'numeric', 'gt:royalty_tiers.*.from']`
    - `royalty_tiers.*.rate`: `['required', 'numeric', 'min:0', 'max:100']`
    - `marketing_tiers`: `[$required, 'array', 'min:1', 'max:12']`
    - `marketing_tiers.*.from`: `['required', 'numeric', 'min:0']`
    - `marketing_tiers.*.to`: `['nullable', 'numeric', 'gt:marketing_tiers.*.from']`
    - `marketing_tiers.*.rate`: `['required', 'numeric', 'min:0', 'max:100']`
    - `minimum_guarantee`: `['sometimes', 'numeric', 'min:0']`
    - `startup_months`: `['sometimes', 'integer', 'min:0', 'max:36']`
    - `startup_mode`: `['sometimes', Rule::in(StartupMode::values())]`
    - `startup_reduction_percent`: `['sometimes', 'numeric', 'min:0', 'max:100']`
    - `ramp_start_percent`: `['sometimes', 'numeric', 'min:0', 'max:100']`
    - `startup_applies_to_marketing`: `['sometimes', 'boolean']`
    - `currency`: `['sometimes', 'string', Rule::in(['EUR', 'CHF'])]`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\FranchiseNetwork\Http\Resources\FormulaResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `label`: `LocalizedText::pick($this->labels, app()->getLocale())`
  - `labels`: `$this->labels`
  - `description`: `LocalizedText::pick($this->descriptions, app()->getLocale())`
  - `descriptions`: `$this->descriptions`
  - `is_preset`: `$this->is_preset`
  - `royalty_tiers`: `$this->royalty_tiers`
  - `marketing_tiers`: `$this->marketing_tiers`
  - `minimum_guarantee`: `$this->minimum_guarantee`
  - `startup_months`: `$this->startup_months`
  - `startup_mode`: `$this->startup_mode->value`
  - `startup_reduction_percent`: `$this->startup_reduction_percent`
  - `ramp_start_percent`: `$this->ramp_start_percent`
  - `startup_applies_to_marketing`: `$this->startup_applies_to_marketing`
  - `currency`: `$this->currency`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->formulas->save()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/franchise-network/formulas/{id}`

- **Route Name**: `franchise-network.formulas.update`
- **Action**: `Modules\FranchiseNetwork\Http\Controllers\FormulaController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FranchiseNetwork\Http\Requests\SaveFormulaRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$required, 'string', 'max:40', $this->tenantUnique('frn_formulas', 'code')->ignore($this->route('id'))]`
    - `labels`: `[$required, 'array']`
    - `labels.*`: `['string', 'max:160']`
    - `descriptions`: `['nullable', 'array']`
    - `descriptions.*`: `['string', 'max:500']`
    - `royalty_tiers`: `[$required, 'array', 'min:1', 'max:12']`
    - `royalty_tiers.*.from`: `['required', 'numeric', 'min:0']`
    - `royalty_tiers.*.to`: `['nullable', 'numeric', 'gt:royalty_tiers.*.from']`
    - `royalty_tiers.*.rate`: `['required', 'numeric', 'min:0', 'max:100']`
    - `marketing_tiers`: `[$required, 'array', 'min:1', 'max:12']`
    - `marketing_tiers.*.from`: `['required', 'numeric', 'min:0']`
    - `marketing_tiers.*.to`: `['nullable', 'numeric', 'gt:marketing_tiers.*.from']`
    - `marketing_tiers.*.rate`: `['required', 'numeric', 'min:0', 'max:100']`
    - `minimum_guarantee`: `['sometimes', 'numeric', 'min:0']`
    - `startup_months`: `['sometimes', 'integer', 'min:0', 'max:36']`
    - `startup_mode`: `['sometimes', Rule::in(StartupMode::values())]`
    - `startup_reduction_percent`: `['sometimes', 'numeric', 'min:0', 'max:100']`
    - `ramp_start_percent`: `['sometimes', 'numeric', 'min:0', 'max:100']`
    - `startup_applies_to_marketing`: `['sometimes', 'boolean']`
    - `currency`: `['sometimes', 'string', Rule::in(['EUR', 'CHF'])]`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\FranchiseNetwork\Http\Resources\FormulaResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `label`: `LocalizedText::pick($this->labels, app()->getLocale())`
  - `labels`: `$this->labels`
  - `description`: `LocalizedText::pick($this->descriptions, app()->getLocale())`
  - `descriptions`: `$this->descriptions`
  - `is_preset`: `$this->is_preset`
  - `royalty_tiers`: `$this->royalty_tiers`
  - `marketing_tiers`: `$this->marketing_tiers`
  - `minimum_guarantee`: `$this->minimum_guarantee`
  - `startup_months`: `$this->startup_months`
  - `startup_mode`: `$this->startup_mode->value`
  - `startup_reduction_percent`: `$this->startup_reduction_percent`
  - `ramp_start_percent`: `$this->ramp_start_percent`
  - `startup_applies_to_marketing`: `$this->startup_applies_to_marketing`
  - `currency`: `$this->currency`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->formulas->save()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/franchise-network/formulas/{id}`

- **Route Name**: `franchise-network.formulas.destroy`
- **Action**: `Modules\FranchiseNetwork\Http\Controllers\FormulaController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404, 409)
- **Inline Response**: `successResponse(null, $this->message('deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (FranchiseAgreement::query()->where('formula_id', $formula->id)->exists())`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/franchise-network/formulas/{id}/clone`

- **Route Name**: `franchise-network.formulas.clone`
- **Action**: `Modules\FranchiseNetwork\Http\Controllers\FormulaController@duplicate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FranchiseNetwork\Http\Requests\CloneFormulaRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `['required', 'string', 'max:40', $this->tenantUnique('frn_formulas', 'code')]`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\FranchiseNetwork\Http\Resources\FormulaResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `label`: `LocalizedText::pick($this->labels, app()->getLocale())`
  - `labels`: `$this->labels`
  - `description`: `LocalizedText::pick($this->descriptions, app()->getLocale())`
  - `descriptions`: `$this->descriptions`
  - `is_preset`: `$this->is_preset`
  - `royalty_tiers`: `$this->royalty_tiers`
  - `marketing_tiers`: `$this->marketing_tiers`
  - `minimum_guarantee`: `$this->minimum_guarantee`
  - `startup_months`: `$this->startup_months`
  - `startup_mode`: `$this->startup_mode->value`
  - `startup_reduction_percent`: `$this->startup_reduction_percent`
  - `ramp_start_percent`: `$this->ramp_start_percent`
  - `startup_applies_to_marketing`: `$this->startup_applies_to_marketing`
  - `currency`: `$this->currency`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->formulas->cloneFrom()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/franchise-network/formulas/{id}/simulate`

- **Route Name**: `franchise-network.formulas.simulate`
- **Action**: `Modules\FranchiseNetwork\Http\Controllers\FormulaController@simulate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FranchiseNetwork\Http\Requests\SimulateFormulaRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `net_sales`: `['required', 'numeric', 'min:0']`
    - `opened_on`: `['nullable', 'date']`
    - `period`: `['required', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($this->formulas->simulate($formula, (string) $data['net_sales'], $data['opened_on'] ?? null, $data['period']), $this->message('simulated'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->formulas->simulate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/franchise-network/lookups`

- **Route Name**: `franchise-network.lookups`
- **Action**: `Modules\FranchiseNetwork\Http\Controllers\LookupController@lookups`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\FranchiseNetwork\Http\Resources\FormulaResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `label`: `LocalizedText::pick($this->labels, app()->getLocale())`
  - `labels`: `$this->labels`
  - `description`: `LocalizedText::pick($this->descriptions, app()->getLocale())`
  - `descriptions`: `$this->descriptions`
  - `is_preset`: `$this->is_preset`
  - `royalty_tiers`: `$this->royalty_tiers`
  - `marketing_tiers`: `$this->marketing_tiers`
  - `minimum_guarantee`: `$this->minimum_guarantee`
  - `startup_months`: `$this->startup_months`
  - `startup_mode`: `$this->startup_mode->value`
  - `startup_reduction_percent`: `$this->startup_reduction_percent`
  - `ramp_start_percent`: `$this->ramp_start_percent`
  - `startup_applies_to_marketing`: `$this->startup_applies_to_marketing`
  - `currency`: `$this->currency`
  - `is_active`: `$this->is_active`
- **JsonResource**: `Modules\FranchiseNetwork\Http\Resources\TemplateResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `label`: `LocalizedText::pick($this->labels, app()->getLocale())`
  - `is_preset`: `$this->tenant_id === null`
  - `pass_threshold_percent`: `$this->pass_threshold_percent`
  - `is_active`: `$this->is_active`
  - `criteria`: `array_map(static fn(array $criterion): array => ['code' => $criterion['code'], 'category' => $criterion['category'], 'label' => LocalizedText::pick($criterion['labels'] ?? [], app()->getLocale()), 'hint' => LocalizedText::pick($criterion['hints'] ?? [], app()->getLocale()), 'weight' => $criterion['weight'] ?? 1, 'max_score' => $criterion['max_score'] ?? 5, 'critical' => (bool) ($criterion['critical'] ?? false)], $this->criteria)`
- **JsonResource**: `Modules\FranchiseNetwork\Http\Resources\StoreResource`
  - `id`: `$this->id`
  - `franchisee_tenant_id`: `$this->franchisee_tenant_id`
  - `linked`: `$this->franchisee_tenant_id !== null`
  - `contact_id`: `$this->contact_id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `store_type`: `$this->store_type->value`
  - `status`: `$this->status->value`
  - `country`: `$this->country`
  - `city`: `$this->city`
  - `address`: `$this->address`
  - `postal_code`: `$this->postal_code`
  - `size_cluster`: `$this->size_cluster->value`
  - `opened_on`: `$this->opened_on?->toDateString()`
  - `area_manager_user_id`: `$this->area_manager_user_id`
  - `vat_number`: `$this->vat_number`
  - `uid_number`: `$this->uid_number`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/franchise-network/loyalty/settlement`

- **Route Name**: `franchise-network.loyalty.settlement`
- **Action**: `Modules\FranchiseNetwork\Http\Controllers\OperationsController@loyaltySettlement`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($rows, $this->message('listed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->loyalty->positions()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/franchise-network/loyalty/transactions`

- **Route Name**: `franchise-network.loyalty.index`
- **Action**: `Modules\FranchiseNetwork\Http\Controllers\OperationsController@loyaltyIndex`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `period`
  - `store_id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FranchiseNetwork\Http\Requests\ListFiltersRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `q`: `['sometimes', 'nullable', 'string', 'max:100']`
    - `status`: `['sometimes', 'nullable', 'string', 'max:30']`
    - `store_id`: `['sometimes', 'nullable', 'uuid']`
    - `period`: `['sometimes', 'nullable', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/']`
    - `per_page`: `['sometimes', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/franchise-network/loyalty/transactions`

- **Route Name**: `franchise-network.loyalty.store`
- **Action**: `Modules\FranchiseNetwork\Http\Controllers\OperationsController@loyaltyStore`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FranchiseNetwork\Http\Requests\LoyaltyTransactionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `store_id`: `['required', 'uuid', $this->tenantExists('frn_stores')]`
    - `earned_store_id`: `['nullable', 'uuid', $this->tenantExists('frn_stores')]`
    - `customer_ref`: `['required', 'string', 'max:64']`
    - `type`: `['required', Rule::in(LoyaltyType::values())]`
    - `points`: `['required', 'integer', 'min:1', 'max:1000000']`
    - `occurred_at`: `['nullable', 'date']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\FranchiseNetwork\Http\Resources\LoyaltyTransactionResource`
  - `id`: `$this->id`
  - `store_id`: `$this->store_id`
  - `earned_store_id`: `$this->earned_store_id`
  - `customer_ref`: `$this->customer_ref`
  - `type`: `$this->type->value`
  - `points`: `$this->points`
  - `value_amount`: `$this->value_amount`
  - `occurred_at`: `$this->occurred_at->toIso8601String()`
  - `period`: `$this->period`
  - `settled`: `$this->settled_run_id !== null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->loyalty->record()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/franchise-network/portal/benchmark`

- **Route Name**: `franchise-network.portal.benchmark`
- **Action**: `Modules\FranchiseNetwork\Http\Controllers\PortalController@benchmark`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['period' => null, 'cluster' => $store->size_cluster->value, 'cluster_hidden' => false, 'rows' => []], $this->message('loaded'))`
- **Inline Response**: `successResponse($comparison, $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->access->portalStore()`, `$this->benchmark->latestPeriod()`, `$this->benchmark->comparison()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($period === null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/franchise-network/portal/contract`

- **Route Name**: `franchise-network.portal.contract`
- **Action**: `Modules\FranchiseNetwork\Http\Controllers\PortalController@contract`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\FranchiseNetwork\Http\Resources\PurchaseRecordResource`
  - `id`: `$this->id`
  - `store_id`: `$this->store_id`
  - `period`: `$this->period`
  - `purchased_amount`: `$this->purchased_amount`
  - `required_amount`: `$this->required_amount`
  - `compliant`: `$this->compliant`
- **JsonResource**: `Modules\FranchiseNetwork\Http\Resources\StoreResource`
  - `id`: `$this->id`
  - `franchisee_tenant_id`: `$this->franchisee_tenant_id`
  - `linked`: `$this->franchisee_tenant_id !== null`
  - `contact_id`: `$this->contact_id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `store_type`: `$this->store_type->value`
  - `status`: `$this->status->value`
  - `country`: `$this->country`
  - `city`: `$this->city`
  - `address`: `$this->address`
  - `postal_code`: `$this->postal_code`
  - `size_cluster`: `$this->size_cluster->value`
  - `opened_on`: `$this->opened_on?->toDateString()`
  - `area_manager_user_id`: `$this->area_manager_user_id`
  - `vat_number`: `$this->vat_number`
  - `uid_number`: `$this->uid_number`
- **JsonResource**: `Modules\FranchiseNetwork\Http\Resources\AgreementResource`
  - `id`: `$this->id`
  - `store_id`: `$this->store_id`
  - `store_code`: `$this->store?->code`
  - `store_name`: `$this->store?->name`
  - `formula_id`: `$this->formula_id`
  - `agreement_number`: `$this->agreement_number`
  - `status`: `$this->status->value`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `disclosure_delivered_on`: `$this->disclosure_delivered_on?->toDateString()`
  - `signed_on`: `$this->signed_on?->toDateString()`
  - `start_date`: `$this->start_date->toDateString()`
  - `end_date`: `$this->end_date->toDateString()`
  - `term_months`: `$this->term_months`
  - `auto_renew`: `$this->auto_renew`
  - `renewal_notice_days`: `$this->renewal_notice_days`
  - `exclusivity_zone`: `$this->exclusivity_zone`
  - `entry_fee`: `$this->entry_fee`
  - `entry_fee_deferral_months`: `$this->entry_fee_deferral_months`
  - `min_purchase_amount`: `$this->min_purchase_amount`
  - `min_purchase_source`: `$this->min_purchase_source`
  - `approved_supplier_ids`: `$this->approved_supplier_ids`
  - `guarantee_type`: `$this->guarantee_type->value`
  - `guarantee_amount`: `$this->guarantee_amount`
  - `guarantee_reference`: `$this->guarantee_reference`
  - `guarantee_expires_on`: `$this->guarantee_expires_on?->toDateString()`
  - `payment_method`: `$this->payment_method->value`
  - `mandate_reference`: `$this->mandate_reference`
  - `mandate_signed_on`: `$this->mandate_signed_on?->toDateString()`
  - `currency`: `$this->currency`
  - `non_binding_pricing`: `$this->non_binding_pricing`
  - `notes`: `$this->when(!$request->routeIs('franchise-network.portal.*'), $this->notes)`
  - `findings`: `$this->findings`
  - `alerts`: `$this->alerts`
  - `deferrals`: `DeferralResource::collection($this->whenLoaded('deferrals'))`
  - **Nested Resource `Modules\FranchiseNetwork\Http\Resources\DeferralResource`**:
    - `period`: `$this->period`
    - `amount`: `$this->amount`
    - `recognized`: `$this->recognized_at !== null`
    - `recognized_at`: `$this->recognized_at?->toIso8601String()`
- **JsonResource**: `Modules\FranchiseNetwork\Http\Resources\FormulaResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `label`: `LocalizedText::pick($this->labels, app()->getLocale())`
  - `labels`: `$this->labels`
  - `description`: `LocalizedText::pick($this->descriptions, app()->getLocale())`
  - `descriptions`: `$this->descriptions`
  - `is_preset`: `$this->is_preset`
  - `royalty_tiers`: `$this->royalty_tiers`
  - `marketing_tiers`: `$this->marketing_tiers`
  - `minimum_guarantee`: `$this->minimum_guarantee`
  - `startup_months`: `$this->startup_months`
  - `startup_mode`: `$this->startup_mode->value`
  - `startup_reduction_percent`: `$this->startup_reduction_percent`
  - `ramp_start_percent`: `$this->ramp_start_percent`
  - `startup_applies_to_marketing`: `$this->startup_applies_to_marketing`
  - `currency`: `$this->currency`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->access->portalStore()`, `$this->queries->agreement()`, `$this->queries->formula()`, `$this->queries->purchases()`, `$this->agreements->findings()`, `$this->agreements->alerts()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($agreement === null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/franchise-network/portal/link`

- **Route Name**: `franchise-network.portal.link`
- **Action**: `Modules\FranchiseNetwork\Http\Controllers\PortalController@link`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FranchiseNetwork\Http\Requests\RedeemLinkCodeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `['required', 'string', 'max:40']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\FranchiseNetwork\Http\Resources\StoreResource`
  - `id`: `$this->id`
  - `franchisee_tenant_id`: `$this->franchisee_tenant_id`
  - `linked`: `$this->franchisee_tenant_id !== null`
  - `contact_id`: `$this->contact_id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `store_type`: `$this->store_type->value`
  - `status`: `$this->status->value`
  - `country`: `$this->country`
  - `city`: `$this->city`
  - `address`: `$this->address`
  - `postal_code`: `$this->postal_code`
  - `size_cluster`: `$this->size_cluster->value`
  - `opened_on`: `$this->opened_on?->toDateString()`
  - `area_manager_user_id`: `$this->area_manager_user_id`
  - `vat_number`: `$this->vat_number`
  - `uid_number`: `$this->uid_number`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->stores->redeemLinkCode()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/franchise-network/portal/me`

- **Route Name**: `franchise-network.portal.me`
- **Action**: `Modules\FranchiseNetwork\Http\Controllers\PortalController@me`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\FranchiseNetwork\Http\Resources\StoreResource`
  - `id`: `$this->id`
  - `franchisee_tenant_id`: `$this->franchisee_tenant_id`
  - `linked`: `$this->franchisee_tenant_id !== null`
  - `contact_id`: `$this->contact_id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `store_type`: `$this->store_type->value`
  - `status`: `$this->status->value`
  - `country`: `$this->country`
  - `city`: `$this->city`
  - `address`: `$this->address`
  - `postal_code`: `$this->postal_code`
  - `size_cluster`: `$this->size_cluster->value`
  - `opened_on`: `$this->opened_on?->toDateString()`
  - `area_manager_user_id`: `$this->area_manager_user_id`
  - `vat_number`: `$this->vat_number`
  - `uid_number`: `$this->uid_number`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->access->portalStores()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/franchise-network/portal/statements`

- **Route Name**: `franchise-network.portal.statements`
- **Action**: `Modules\FranchiseNetwork\Http\Controllers\PortalController@statements`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\FranchiseNetwork\Http\Resources\StatementResource`
  - `id`: `$this->id`
  - `run_id`: `$this->run_id`
  - `store_id`: `$this->store_id`
  - `store_code`: `$this->store?->code`
  - `store_name`: `$this->store?->name`
  - `period`: `$this->period`
  - `status`: `$this->status->value`
  - `skip_reason`: `$this->skip_reason`
  - `net_sales`: `$this->net_sales`
  - `royalty_gross`: `$this->royalty_gross`
  - `startup_factor`: `$this->startup_factor`
  - `royalty_after_startup`: `$this->royalty_after_startup`
  - `minimum_guarantee_applied`: `$this->minimum_guarantee_applied`
  - `minimum_adjustment`: `$this->minimum_adjustment`
  - `royalty_charged`: `$this->royalty_charged`
  - `marketing_fund`: `$this->marketing_fund`
  - `loyalty_settlement`: `$this->loyalty_settlement`
  - `total_net`: `$this->total_net`
  - `breakdown`: `$this->breakdown`
  - `invoice_id`: `$this->invoice_id`
- **JsonResource**: `Modules\FranchiseNetwork\Http\Resources\SellOutResource`
  - `id`: `$this->id`
  - `store_id`: `$this->store_id`
  - `period`: `$this->period`
  - `gross_sales`: `$this->gross_sales`
  - `returns`: `$this->returns`
  - `discounts`: `$this->discounts`
  - `net_sales`: `$this->net_sales`
  - `tickets_count`: `$this->tickets_count`
  - `visitors_count`: `$this->visitors_count`
  - `cost_of_goods_sold`: `$this->cost_of_goods_sold`
  - `average_inventory_value`: `$this->average_inventory_value`
  - `source`: `$this->source->value`
  - `pos_reference`: `$this->pos_reference`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->access->portalStore()`, `$this->queries->statements()`, `$this->queries->sellOut()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/franchise-network/portal/syncs`

- **Route Name**: `franchise-network.portal.syncs`
- **Action**: `Modules\FranchiseNetwork\Http\Controllers\PortalController@syncs`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($this->queries->syncs($store)->map(fn($target): array => ['id' => $target->id, 'status' => $target->status->value, 'synced_at' => $target->synced_at?->toIso8601String(), 'acknowledged_at' => $target->acknowledged_at?->toIso8601String(), 'push' => $target->catalogPush === null ? null : ['id' => $target->catalogPush->id, 'push_type' => $target->catalogPush->push_type->value, 'title' => $target->catalogPush->title, 'effective_from' => $target->catalogPush->effective_from?->toDateString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->access->portalStore()`, `$this->queries->syncs()`, `$this->pushes->payloadFor()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/franchise-network/portal/syncs/{id}/acknowledge`

- **Route Name**: `franchise-network.portal.acknowledge`
- **Action**: `Modules\FranchiseNetwork\Http\Controllers\PortalController@acknowledge`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(['id' => $target->id, 'status' => $target->status->value, 'acknowledged_at' => $target->acknowledged_at?->toIso8601String()], $this->message('push_acknowledged'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->access->portalStore()`, `$this->pushes->acknowledge()`, `$this->queries->target()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/franchise-network/purchases`

- **Route Name**: `franchise-network.purchases.index`
- **Action**: `Modules\FranchiseNetwork\Http\Controllers\OperationsController@purchasesIndex`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `period`
  - `store_id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FranchiseNetwork\Http\Requests\ListFiltersRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `q`: `['sometimes', 'nullable', 'string', 'max:100']`
    - `status`: `['sometimes', 'nullable', 'string', 'max:30']`
    - `store_id`: `['sometimes', 'nullable', 'uuid']`
    - `period`: `['sometimes', 'nullable', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/']`
    - `per_page`: `['sometimes', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/franchise-network/pushes`

- **Route Name**: `franchise-network.pushes.index`
- **Action**: `Modules\FranchiseNetwork\Http\Controllers\CatalogPushController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `status`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FranchiseNetwork\Http\Requests\ListFiltersRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `q`: `['sometimes', 'nullable', 'string', 'max:100']`
    - `status`: `['sometimes', 'nullable', 'string', 'max:30']`
    - `store_id`: `['sometimes', 'nullable', 'uuid']`
    - `period`: `['sometimes', 'nullable', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/']`
    - `per_page`: `['sometimes', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['targets.store']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/franchise-network/pushes`

- **Route Name**: `franchise-network.pushes.store`
- **Action**: `Modules\FranchiseNetwork\Http\Controllers\CatalogPushController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `dispatch` (default: `true`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FranchiseNetwork\Http\Requests\CatalogPushRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `push_type`: `['required', Rule::in(PushType::values())]`
    - `title`: `['required', 'string', 'max:200']`
    - `target_mode`: `['required', Rule::in(['all', 'selected'])]`
    - `store_ids`: `['required_if:target_mode,selected', 'nullable', 'array', 'min:1']`
    - `store_ids.*`: `['uuid', $this->tenantExists('frn_stores')]`
    - `effective_from`: `['nullable', 'date']`
    - `dispatch`: `['sometimes', 'boolean']`
    - `payload`: `['required', 'array']`
    - `payload.items`: `['required_if:push_type,catalog', 'array', 'min:1', 'max:5000']`
    - `payload.items.*.sku`: `['required_with:payload.items', 'string', 'max:60']`
    - `payload.items.*.name`: `['required_with:payload.items', 'string', 'max:200']`
    - `payload.items.*.price`: `['nullable', 'numeric', 'min:0']`
    - `payload.items.*.price_type`: `['nullable', Rule::in(PriceType::values())]`
    - `payload.items.*.variants`: `['nullable', 'array']`
    - `payload.items.*.images`: `['nullable', 'array']`
    - `payload.items.*.recipe`: `['nullable', 'array']`
    - `payload.prices`: `['required_if:push_type,price_list', 'array', 'min:1', 'max:5000']`
    - `payload.prices.*.sku`: `['required_with:payload.prices', 'string', 'max:60']`
    - `payload.prices.*.price`: `['required_with:payload.prices', 'numeric', 'min:0']`
    - `payload.prices.*.price_type`: `['nullable', Rule::in(PriceType::values())]`
    - `payload.promotion`: `['required_if:push_type,promotion', 'array']`
    - `payload.promotion.name`: `['required_with:payload.promotion', 'string', 'max:200']`
    - `payload.promotion.valid_from`: `['required_with:payload.promotion', 'date']`
    - `payload.promotion.valid_to`: `['required_with:payload.promotion', 'date', 'after_or_equal:payload.promotion.valid_from']`
    - `payload.promotion.discount_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `payload.loyalty`: `['required_if:push_type,loyalty_campaign', 'array']`
    - `payload.loyalty.name`: `['required_with:payload.loyalty', 'string', 'max:200']`
    - `payload.loyalty.points_multiplier`: `['required_with:payload.loyalty', 'numeric', 'min:0', 'max:100']`
    - `payload.loyalty.valid_from`: `['nullable', 'date']`
    - `payload.loyalty.valid_to`: `['nullable', 'date']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\FranchiseNetwork\Http\Resources\PushResource`
  - `id`: `$this->id`
  - `push_type`: `$this->push_type->value`
  - `title`: `$this->title`
  - `target_mode`: `$this->target_mode`
  - `status`: `$this->status->value`
  - `effective_from`: `$this->effective_from?->toDateString()`
  - `dispatched_at`: `$this->dispatched_at?->toIso8601String()`
  - `payload`: `$this->when($request->routeIs('franchise-network.pushes.show'), $this->payload)`
  - `targets`: `TargetResource::collection($this->whenLoaded('targets'))`
  - `targets_total`: `$this->whenCounted('targets')`
  - **Nested Resource `Modules\FranchiseNetwork\Http\Resources\TargetResource`**:
    - `id`: `$this->id`
    - `push_id`: `$this->push_id`
    - `store_id`: `$this->store_id`
    - `store_code`: `$this->store?->code`
    - `store_name`: `$this->store?->name`
    - `status`: `$this->status->value`
    - `attempts`: `$this->attempts`
    - `last_error`: `$this->last_error`
    - `synced_at`: `$this->synced_at?->toIso8601String()`
    - `acknowledged_at`: `$this->acknowledged_at?->toIso8601String()`
    - `next_retry_at`: `$this->next_retry_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'targets.store'`
- **Service / Action Calls**: `$this->pushes->create()`, `$this->pushes->dispatch()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->boolean('dispatch', true))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/franchise-network/pushes/{id}`

- **Route Name**: `franchise-network.pushes.show`
- **Action**: `Modules\FranchiseNetwork\Http\Controllers\CatalogPushController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\FranchiseNetwork\Http\Resources\PushResource`
  - `id`: `$this->id`
  - `push_type`: `$this->push_type->value`
  - `title`: `$this->title`
  - `target_mode`: `$this->target_mode`
  - `status`: `$this->status->value`
  - `effective_from`: `$this->effective_from?->toDateString()`
  - `dispatched_at`: `$this->dispatched_at?->toIso8601String()`
  - `payload`: `$this->when($request->routeIs('franchise-network.pushes.show'), $this->payload)`
  - `targets`: `TargetResource::collection($this->whenLoaded('targets'))`
  - `targets_total`: `$this->whenCounted('targets')`
  - **Nested Resource `Modules\FranchiseNetwork\Http\Resources\TargetResource`**:
    - `id`: `$this->id`
    - `push_id`: `$this->push_id`
    - `store_id`: `$this->store_id`
    - `store_code`: `$this->store?->code`
    - `store_name`: `$this->store?->name`
    - `status`: `$this->status->value`
    - `attempts`: `$this->attempts`
    - `last_error`: `$this->last_error`
    - `synced_at`: `$this->synced_at?->toIso8601String()`
    - `acknowledged_at`: `$this->acknowledged_at?->toIso8601String()`
    - `next_retry_at`: `$this->next_retry_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'targets.store'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/franchise-network/pushes/{id}/dispatch`

- **Route Name**: `franchise-network.pushes.dispatch`
- **Action**: `Modules\FranchiseNetwork\Http\Controllers\CatalogPushController@deliver`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\FranchiseNetwork\Http\Resources\PushResource`
  - `id`: `$this->id`
  - `push_type`: `$this->push_type->value`
  - `title`: `$this->title`
  - `target_mode`: `$this->target_mode`
  - `status`: `$this->status->value`
  - `effective_from`: `$this->effective_from?->toDateString()`
  - `dispatched_at`: `$this->dispatched_at?->toIso8601String()`
  - `payload`: `$this->when($request->routeIs('franchise-network.pushes.show'), $this->payload)`
  - `targets`: `TargetResource::collection($this->whenLoaded('targets'))`
  - `targets_total`: `$this->whenCounted('targets')`
  - **Nested Resource `Modules\FranchiseNetwork\Http\Resources\TargetResource`**:
    - `id`: `$this->id`
    - `push_id`: `$this->push_id`
    - `store_id`: `$this->store_id`
    - `store_code`: `$this->store?->code`
    - `store_name`: `$this->store?->name`
    - `status`: `$this->status->value`
    - `attempts`: `$this->attempts`
    - `last_error`: `$this->last_error`
    - `synced_at`: `$this->synced_at?->toIso8601String()`
    - `acknowledged_at`: `$this->acknowledged_at?->toIso8601String()`
    - `next_retry_at`: `$this->next_retry_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'targets.store'`
- **Service / Action Calls**: `$this->pushes->dispatch()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/franchise-network/pushes/{id}/retry`

- **Route Name**: `franchise-network.pushes.retry`
- **Action**: `Modules\FranchiseNetwork\Http\Controllers\CatalogPushController@retry`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\FranchiseNetwork\Http\Resources\PushResource`
  - `id`: `$this->id`
  - `push_type`: `$this->push_type->value`
  - `title`: `$this->title`
  - `target_mode`: `$this->target_mode`
  - `status`: `$this->status->value`
  - `effective_from`: `$this->effective_from?->toDateString()`
  - `dispatched_at`: `$this->dispatched_at?->toIso8601String()`
  - `payload`: `$this->when($request->routeIs('franchise-network.pushes.show'), $this->payload)`
  - `targets`: `TargetResource::collection($this->whenLoaded('targets'))`
  - `targets_total`: `$this->whenCounted('targets')`
  - **Nested Resource `Modules\FranchiseNetwork\Http\Resources\TargetResource`**:
    - `id`: `$this->id`
    - `push_id`: `$this->push_id`
    - `store_id`: `$this->store_id`
    - `store_code`: `$this->store?->code`
    - `store_name`: `$this->store?->name`
    - `status`: `$this->status->value`
    - `attempts`: `$this->attempts`
    - `last_error`: `$this->last_error`
    - `synced_at`: `$this->synced_at?->toIso8601String()`
    - `acknowledged_at`: `$this->acknowledged_at?->toIso8601String()`
    - `next_retry_at`: `$this->next_retry_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'targets.store'`
- **Service / Action Calls**: `$this->pushes->retryFailed()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/franchise-network/royalty-runs`

- **Route Name**: `franchise-network.runs.index`
- **Action**: `Modules\FranchiseNetwork\Http\Controllers\RoyaltyRunController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FranchiseNetwork\Http\Requests\ListFiltersRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `q`: `['sometimes', 'nullable', 'string', 'max:100']`
    - `status`: `['sometimes', 'nullable', 'string', 'max:30']`
    - `store_id`: `['sometimes', 'nullable', 'uuid']`
    - `period`: `['sometimes', 'nullable', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/']`
    - `per_page`: `['sometimes', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/franchise-network/royalty-runs`

- **Route Name**: `franchise-network.runs.calculate`
- **Action**: `Modules\FranchiseNetwork\Http\Controllers\RoyaltyRunController@calculate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FranchiseNetwork\Http\Requests\PeriodRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `period`: `['required', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\FranchiseNetwork\Http\Resources\RunResource`
  - `id`: `$this->id`
  - `period`: `$this->period`
  - `status`: `$this->status->value`
  - `stores_count`: `$this->stores_count`
  - `total_royalty`: `$this->total_royalty`
  - `total_marketing`: `$this->total_marketing`
  - `total_minimum_adjustment`: `$this->total_minimum_adjustment`
  - `total_loyalty_settlement`: `$this->total_loyalty_settlement`
  - `total_net`: `$this->total_net`
  - `currency`: `$this->currency`
  - `calculated_at`: `$this->calculated_at?->toIso8601String()`
  - `invoiced_at`: `$this->invoiced_at?->toIso8601String()`
  - `statements`: `StatementResource::collection($this->whenLoaded('statements'))`
  - `batches`: `CollectionBatchResource::collection($this->whenLoaded('batches'))`
  - **Nested Resource `Modules\FranchiseNetwork\Http\Resources\StatementResource`**:
    - `id`: `$this->id`
    - `run_id`: `$this->run_id`
    - `store_id`: `$this->store_id`
    - `store_code`: `$this->store?->code`
    - `store_name`: `$this->store?->name`
    - `period`: `$this->period`
    - `status`: `$this->status->value`
    - `skip_reason`: `$this->skip_reason`
    - `net_sales`: `$this->net_sales`
    - `royalty_gross`: `$this->royalty_gross`
    - `startup_factor`: `$this->startup_factor`
    - `royalty_after_startup`: `$this->royalty_after_startup`
    - `minimum_guarantee_applied`: `$this->minimum_guarantee_applied`
    - `minimum_adjustment`: `$this->minimum_adjustment`
    - `royalty_charged`: `$this->royalty_charged`
    - `marketing_fund`: `$this->marketing_fund`
    - `loyalty_settlement`: `$this->loyalty_settlement`
    - `total_net`: `$this->total_net`
    - `breakdown`: `$this->breakdown`
    - `invoice_id`: `$this->invoice_id`
  - **Nested Resource `Modules\FranchiseNetwork\Http\Resources\CollectionBatchResource`**:
    - `id`: `$this->id`
    - `run_id`: `$this->run_id`
    - `scheme`: `$this->scheme->value`
    - `status`: `$this->status`
    - `total_amount`: `$this->total_amount`
    - `currency`: `$this->currency`
    - `collection_date`: `$this->collection_date->toDateString()`
    - `items`: `$this->items`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['statements.store', 'batches']`
- **Service / Action Calls**: `$this->billing->calculate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/franchise-network/royalty-runs/{id}`

- **Route Name**: `franchise-network.runs.show`
- **Action**: `Modules\FranchiseNetwork\Http\Controllers\RoyaltyRunController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\FranchiseNetwork\Http\Resources\RunResource`
  - `id`: `$this->id`
  - `period`: `$this->period`
  - `status`: `$this->status->value`
  - `stores_count`: `$this->stores_count`
  - `total_royalty`: `$this->total_royalty`
  - `total_marketing`: `$this->total_marketing`
  - `total_minimum_adjustment`: `$this->total_minimum_adjustment`
  - `total_loyalty_settlement`: `$this->total_loyalty_settlement`
  - `total_net`: `$this->total_net`
  - `currency`: `$this->currency`
  - `calculated_at`: `$this->calculated_at?->toIso8601String()`
  - `invoiced_at`: `$this->invoiced_at?->toIso8601String()`
  - `statements`: `StatementResource::collection($this->whenLoaded('statements'))`
  - `batches`: `CollectionBatchResource::collection($this->whenLoaded('batches'))`
  - **Nested Resource `Modules\FranchiseNetwork\Http\Resources\StatementResource`**:
    - `id`: `$this->id`
    - `run_id`: `$this->run_id`
    - `store_id`: `$this->store_id`
    - `store_code`: `$this->store?->code`
    - `store_name`: `$this->store?->name`
    - `period`: `$this->period`
    - `status`: `$this->status->value`
    - `skip_reason`: `$this->skip_reason`
    - `net_sales`: `$this->net_sales`
    - `royalty_gross`: `$this->royalty_gross`
    - `startup_factor`: `$this->startup_factor`
    - `royalty_after_startup`: `$this->royalty_after_startup`
    - `minimum_guarantee_applied`: `$this->minimum_guarantee_applied`
    - `minimum_adjustment`: `$this->minimum_adjustment`
    - `royalty_charged`: `$this->royalty_charged`
    - `marketing_fund`: `$this->marketing_fund`
    - `loyalty_settlement`: `$this->loyalty_settlement`
    - `total_net`: `$this->total_net`
    - `breakdown`: `$this->breakdown`
    - `invoice_id`: `$this->invoice_id`
  - **Nested Resource `Modules\FranchiseNetwork\Http\Resources\CollectionBatchResource`**:
    - `id`: `$this->id`
    - `run_id`: `$this->run_id`
    - `scheme`: `$this->scheme->value`
    - `status`: `$this->status`
    - `total_amount`: `$this->total_amount`
    - `currency`: `$this->currency`
    - `collection_date`: `$this->collection_date->toDateString()`
    - `items`: `$this->items`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['statements.store', 'batches']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/franchise-network/royalty-runs/{id}/batches`

- **Route Name**: `franchise-network.runs.batches`
- **Action**: `Modules\FranchiseNetwork\Http\Controllers\RoyaltyRunController@batches`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\FranchiseNetwork\Http\Resources\CollectionBatchResource`
  - `id`: `$this->id`
  - `run_id`: `$this->run_id`
  - `scheme`: `$this->scheme->value`
  - `status`: `$this->status`
  - `total_amount`: `$this->total_amount`
  - `currency`: `$this->currency`
  - `collection_date`: `$this->collection_date->toDateString()`
  - `items`: `$this->items`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'batches'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/franchise-network/royalty-runs/{id}/invoice`

- **Route Name**: `franchise-network.runs.invoice`
- **Action**: `Modules\FranchiseNetwork\Http\Controllers\RoyaltyRunController@invoice`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\FranchiseNetwork\Http\Resources\RunResource`
  - `id`: `$this->id`
  - `period`: `$this->period`
  - `status`: `$this->status->value`
  - `stores_count`: `$this->stores_count`
  - `total_royalty`: `$this->total_royalty`
  - `total_marketing`: `$this->total_marketing`
  - `total_minimum_adjustment`: `$this->total_minimum_adjustment`
  - `total_loyalty_settlement`: `$this->total_loyalty_settlement`
  - `total_net`: `$this->total_net`
  - `currency`: `$this->currency`
  - `calculated_at`: `$this->calculated_at?->toIso8601String()`
  - `invoiced_at`: `$this->invoiced_at?->toIso8601String()`
  - `statements`: `StatementResource::collection($this->whenLoaded('statements'))`
  - `batches`: `CollectionBatchResource::collection($this->whenLoaded('batches'))`
  - **Nested Resource `Modules\FranchiseNetwork\Http\Resources\StatementResource`**:
    - `id`: `$this->id`
    - `run_id`: `$this->run_id`
    - `store_id`: `$this->store_id`
    - `store_code`: `$this->store?->code`
    - `store_name`: `$this->store?->name`
    - `period`: `$this->period`
    - `status`: `$this->status->value`
    - `skip_reason`: `$this->skip_reason`
    - `net_sales`: `$this->net_sales`
    - `royalty_gross`: `$this->royalty_gross`
    - `startup_factor`: `$this->startup_factor`
    - `royalty_after_startup`: `$this->royalty_after_startup`
    - `minimum_guarantee_applied`: `$this->minimum_guarantee_applied`
    - `minimum_adjustment`: `$this->minimum_adjustment`
    - `royalty_charged`: `$this->royalty_charged`
    - `marketing_fund`: `$this->marketing_fund`
    - `loyalty_settlement`: `$this->loyalty_settlement`
    - `total_net`: `$this->total_net`
    - `breakdown`: `$this->breakdown`
    - `invoice_id`: `$this->invoice_id`
  - **Nested Resource `Modules\FranchiseNetwork\Http\Resources\CollectionBatchResource`**:
    - `id`: `$this->id`
    - `run_id`: `$this->run_id`
    - `scheme`: `$this->scheme->value`
    - `status`: `$this->status`
    - `total_amount`: `$this->total_amount`
    - `currency`: `$this->currency`
    - `collection_date`: `$this->collection_date->toDateString()`
    - `items`: `$this->items`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['statements.store', 'batches']`
- **Service / Action Calls**: `$this->billing->invoice()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/franchise-network/sell-out`

- **Route Name**: `franchise-network.sell-out.index`
- **Action**: `Modules\FranchiseNetwork\Http\Controllers\OperationsController@sellOutIndex`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `period`
  - `store_id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FranchiseNetwork\Http\Requests\ListFiltersRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `q`: `['sometimes', 'nullable', 'string', 'max:100']`
    - `status`: `['sometimes', 'nullable', 'string', 'max:30']`
    - `store_id`: `['sometimes', 'nullable', 'uuid']`
    - `period`: `['sometimes', 'nullable', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/']`
    - `per_page`: `['sometimes', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/franchise-network/sell-out/import`

- **Route Name**: `franchise-network.sell-out.import`
- **Action**: `Modules\FranchiseNetwork\Http\Controllers\OperationsController@sellOutImport`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FranchiseNetwork\Http\Requests\ImportSellOutRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `period`: `['required', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/']`
    - `rows`: `['required', 'array', 'min:1', 'max:1000']`
    - `rows.*.store_code`: `['required', 'string', 'max:30']`
    - `rows.*.gross_sales`: `['required', 'numeric', 'min:0']`
    - `rows.*.returns`: `['sometimes', 'numeric', 'min:0']`
    - `rows.*.discounts`: `['sometimes', 'numeric', 'min:0']`
    - `rows.*.tickets_count`: `['sometimes', 'integer', 'min:0']`
    - `rows.*.visitors_count`: `['sometimes', 'integer', 'min:0']`
    - `rows.*.cost_of_goods_sold`: `['sometimes', 'numeric', 'min:0']`
    - `rows.*.average_inventory_value`: `['sometimes', 'numeric', 'min:0']`
    - `rows.*.source`: `['sometimes', Rule::in(SellOutSource::values())]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($this->sellOut->import((string) $request->validated('period'), $request->validated('rows'), $this->userId()), $this->message('sell_out_imported'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->sellOut->import()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/franchise-network/stores`

- **Route Name**: `franchise-network.stores.index`
- **Action**: `Modules\FranchiseNetwork\Http\Controllers\StoreController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `q`
  - `status`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FranchiseNetwork\Http\Requests\ListFiltersRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `q`: `['sometimes', 'nullable', 'string', 'max:100']`
    - `status`: `['sometimes', 'nullable', 'string', 'max:30']`
    - `store_id`: `['sometimes', 'nullable', 'uuid']`
    - `period`: `['sometimes', 'nullable', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/']`
    - `per_page`: `['sometimes', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/franchise-network/stores`

- **Route Name**: `franchise-network.stores.store`
- **Action**: `Modules\FranchiseNetwork\Http\Controllers\StoreController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FranchiseNetwork\Http\Requests\SaveStoreRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$required, 'string', 'max:30', $this->tenantUnique('frn_stores', 'code')->ignore($this->route('id'))]`
    - `name`: `[$required, 'string', 'max:160']`
    - `store_type`: `[$required, Rule::in(StoreType::values())]`
    - `status`: `['sometimes', Rule::in(StoreStatus::values())]`
    - `country`: `[$required, 'string', Rule::in(['IT', 'CH'])]`
    - `city`: `['nullable', 'string', 'max:120']`
    - `address`: `['nullable', 'string', 'max:255']`
    - `postal_code`: `['nullable', 'string', 'max:12']`
    - `size_cluster`: `['sometimes', Rule::in(SizeCluster::values())]`
    - `opened_on`: `['nullable', 'date']`
    - `area_manager_user_id`: `['nullable', 'uuid', Rule::exists('tenant_user', 'user_id')->where('tenant_id', app(TenantContext::class)->getTenantId())]`
    - `vat_number`: `['nullable', 'string', 'max:30']`
    - `uid_number`: `['nullable', 'string', 'max:30']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\FranchiseNetwork\Http\Resources\StoreResource`
  - `id`: `$this->id`
  - `franchisee_tenant_id`: `$this->franchisee_tenant_id`
  - `linked`: `$this->franchisee_tenant_id !== null`
  - `contact_id`: `$this->contact_id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `store_type`: `$this->store_type->value`
  - `status`: `$this->status->value`
  - `country`: `$this->country`
  - `city`: `$this->city`
  - `address`: `$this->address`
  - `postal_code`: `$this->postal_code`
  - `size_cluster`: `$this->size_cluster->value`
  - `opened_on`: `$this->opened_on?->toDateString()`
  - `area_manager_user_id`: `$this->area_manager_user_id`
  - `vat_number`: `$this->vat_number`
  - `uid_number`: `$this->uid_number`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->stores->save()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/franchise-network/stores/{id}`

- **Route Name**: `franchise-network.stores.show`
- **Action**: `Modules\FranchiseNetwork\Http\Controllers\StoreController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\FranchiseNetwork\Http\Resources\StoreResource`
  - `id`: `$this->id`
  - `franchisee_tenant_id`: `$this->franchisee_tenant_id`
  - `linked`: `$this->franchisee_tenant_id !== null`
  - `contact_id`: `$this->contact_id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `store_type`: `$this->store_type->value`
  - `status`: `$this->status->value`
  - `country`: `$this->country`
  - `city`: `$this->city`
  - `address`: `$this->address`
  - `postal_code`: `$this->postal_code`
  - `size_cluster`: `$this->size_cluster->value`
  - `opened_on`: `$this->opened_on?->toDateString()`
  - `area_manager_user_id`: `$this->area_manager_user_id`
  - `vat_number`: `$this->vat_number`
  - `uid_number`: `$this->uid_number`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/franchise-network/stores/{id}`

- **Route Name**: `franchise-network.stores.update`
- **Action**: `Modules\FranchiseNetwork\Http\Controllers\StoreController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FranchiseNetwork\Http\Requests\SaveStoreRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$required, 'string', 'max:30', $this->tenantUnique('frn_stores', 'code')->ignore($this->route('id'))]`
    - `name`: `[$required, 'string', 'max:160']`
    - `store_type`: `[$required, Rule::in(StoreType::values())]`
    - `status`: `['sometimes', Rule::in(StoreStatus::values())]`
    - `country`: `[$required, 'string', Rule::in(['IT', 'CH'])]`
    - `city`: `['nullable', 'string', 'max:120']`
    - `address`: `['nullable', 'string', 'max:255']`
    - `postal_code`: `['nullable', 'string', 'max:12']`
    - `size_cluster`: `['sometimes', Rule::in(SizeCluster::values())]`
    - `opened_on`: `['nullable', 'date']`
    - `area_manager_user_id`: `['nullable', 'uuid', Rule::exists('tenant_user', 'user_id')->where('tenant_id', app(TenantContext::class)->getTenantId())]`
    - `vat_number`: `['nullable', 'string', 'max:30']`
    - `uid_number`: `['nullable', 'string', 'max:30']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\FranchiseNetwork\Http\Resources\StoreResource`
  - `id`: `$this->id`
  - `franchisee_tenant_id`: `$this->franchisee_tenant_id`
  - `linked`: `$this->franchisee_tenant_id !== null`
  - `contact_id`: `$this->contact_id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `store_type`: `$this->store_type->value`
  - `status`: `$this->status->value`
  - `country`: `$this->country`
  - `city`: `$this->city`
  - `address`: `$this->address`
  - `postal_code`: `$this->postal_code`
  - `size_cluster`: `$this->size_cluster->value`
  - `opened_on`: `$this->opened_on?->toDateString()`
  - `area_manager_user_id`: `$this->area_manager_user_id`
  - `vat_number`: `$this->vat_number`
  - `uid_number`: `$this->uid_number`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->stores->save()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/franchise-network/stores/{id}`

- **Route Name**: `franchise-network.stores.destroy`
- **Action**: `Modules\FranchiseNetwork\Http\Controllers\StoreController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->stores->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/franchise-network/stores/{id}/link-code`

- **Route Name**: `franchise-network.stores.link-code`
- **Action**: `Modules\FranchiseNetwork\Http\Controllers\StoreController@linkCode`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(['code' => $this->stores->issueLinkCode($store)], $this->message('link_code_issued'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->stores->issueLinkCode()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/franchise-network/stores/{id}/purchases/{period}`

- **Route Name**: `franchise-network.purchases.save`
- **Action**: `Modules\FranchiseNetwork\Http\Controllers\OperationsController@purchasesSave`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network`

#### Parametri di Route e Query String
- **Route Params**: `id`, `period`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FranchiseNetwork\Http\Requests\SavePurchaseRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `purchased_amount`: `['required', 'numeric', 'min:0']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\FranchiseNetwork\Http\Resources\PurchaseRecordResource`
  - `id`: `$this->id`
  - `store_id`: `$this->store_id`
  - `period`: `$this->period`
  - `purchased_amount`: `$this->purchased_amount`
  - `required_amount`: `$this->required_amount`
  - `compliant`: `$this->compliant`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->purchases->record()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/franchise-network/stores/{id}/sell-out/{period}`

- **Route Name**: `franchise-network.sell-out.save`
- **Action**: `Modules\FranchiseNetwork\Http\Controllers\OperationsController@sellOutSave`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:franchise_network`

#### Parametri di Route e Query String
- **Route Params**: `id`, `period`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FranchiseNetwork\Http\Requests\SaveSellOutRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `gross_sales`: `['required', 'numeric', 'min:0']`
    - `returns`: `['sometimes', 'numeric', 'min:0']`
    - `discounts`: `['sometimes', 'numeric', 'min:0']`
    - `tickets_count`: `['sometimes', 'integer', 'min:0']`
    - `visitors_count`: `['sometimes', 'integer', 'min:0']`
    - `cost_of_goods_sold`: `['sometimes', 'numeric', 'min:0']`
    - `average_inventory_value`: `['sometimes', 'numeric', 'min:0']`
    - `source`: `['sometimes', Rule::in(SellOutSource::values())]`
    - `pos_reference`: `['nullable', 'string', 'max:80']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\FranchiseNetwork\Http\Resources\SellOutResource`
  - `id`: `$this->id`
  - `store_id`: `$this->store_id`
  - `period`: `$this->period`
  - `gross_sales`: `$this->gross_sales`
  - `returns`: `$this->returns`
  - `discounts`: `$this->discounts`
  - `net_sales`: `$this->net_sales`
  - `tickets_count`: `$this->tickets_count`
  - `visitors_count`: `$this->visitors_count`
  - `cost_of_goods_sold`: `$this->cost_of_goods_sold`
  - `average_inventory_value`: `$this->average_inventory_value`
  - `source`: `$this->source->value`
  - `pos_reference`: `$this->pos_reference`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->sellOut->upsert()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

