# Modulo: INTERCOMPANY

Totale endpoint: **46**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/intercompany/groups/{groupId}/netting` | `intercompany.netting.index` | `Modules\Intercompany\Http\Controllers\NettingController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany` |
| `POST` | `/api/v1/intercompany/groups/{groupId}/netting` | `intercompany.netting.store` | `Modules\Intercompany\Http\Controllers\NettingController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany` |
| `GET|HEAD` | `/api/v1/intercompany/groups/{groupId}/party-links` | `intercompany.party-links.index` | `Modules\Intercompany\Http\Controllers\GroupConfigController@partyLinks` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany` |
| `POST` | `/api/v1/intercompany/groups/{groupId}/party-links` | `intercompany.party-links.store` | `Modules\Intercompany\Http\Controllers\GroupConfigController@storePartyLink` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany` |
| `GET|HEAD` | `/api/v1/intercompany/groups/{groupId}/period-rates` | `intercompany.period-rates.index` | `Modules\Intercompany\Http\Controllers\PeriodRateController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany` |
| `POST` | `/api/v1/intercompany/groups/{groupId}/period-rates` | `intercompany.period-rates.store` | `Modules\Intercompany\Http\Controllers\PeriodRateController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany` |
| `GET|HEAD` | `/api/v1/intercompany/groups/{groupId}/reconciliation/batches` | `intercompany.reconciliation.batches` | `Modules\Intercompany\Http\Controllers\ReconciliationController@batches` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany` |
| `POST` | `/api/v1/intercompany/groups/{groupId}/reconciliation/batches` | `intercompany.reconciliation.run` | `Modules\Intercompany\Http\Controllers\ReconciliationController@run` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany` |
| `GET|HEAD` | `/api/v1/intercompany/groups/{groupId}/reconciliation/matrix` | `intercompany.reconciliation.matrix` | `Modules\Intercompany\Http\Controllers\ReconciliationController@matrix` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany` |
| `GET|HEAD` | `/api/v1/intercompany/groups/{groupId}/scope-validation` | `intercompany.scope-validation` | `Modules\Intercompany\Http\Controllers\GroupConfigController@scopeValidation` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany` |
| `GET|HEAD` | `/api/v1/intercompany/groups/{groupId}/settings` | `intercompany.settings.show` | `Modules\Intercompany\Http\Controllers\GroupConfigController@showSettings` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany` |
| `PUT` | `/api/v1/intercompany/groups/{groupId}/settings` | `intercompany.settings.update` | `Modules\Intercompany\Http\Controllers\GroupConfigController@updateSettings` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany` |
| `GET|HEAD` | `/api/v1/intercompany/groups/{groupId}/transactions` | `intercompany.transactions.index` | `Modules\Intercompany\Http\Controllers\TransactionController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany` |
| `POST` | `/api/v1/intercompany/groups/{groupId}/transactions/scan` | `intercompany.transactions.scan` | `Modules\Intercompany\Http\Controllers\TransactionController@scan` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany` |
| `GET|HEAD` | `/api/v1/intercompany/lookups` | `intercompany.lookups` | `Modules\Intercompany\Http\Controllers\GroupConfigController@lookups` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany` |
| `DELETE` | `/api/v1/intercompany/manual-adjustments/{id}` | `intercompany.manual-adjustments.void` | `Modules\Intercompany\Http\Controllers\RunController@voidManualAdjustment` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany` |
| `GET|HEAD` | `/api/v1/intercompany/netting/{id}` | `intercompany.netting.show` | `Modules\Intercompany\Http\Controllers\NettingController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany` |
| `POST` | `/api/v1/intercompany/netting/{id}/cancel` | `intercompany.netting.cancel` | `Modules\Intercompany\Http\Controllers\NettingController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany` |
| `POST` | `/api/v1/intercompany/netting/{id}/confirm` | `intercompany.netting.confirm` | `Modules\Intercompany\Http\Controllers\NettingController@confirm` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany` |
| `GET|HEAD` | `/api/v1/intercompany/packages/{id}` | `intercompany.packages.show` | `Modules\Intercompany\Http\Controllers\RunController@showPackage` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany` |
| `GET|HEAD` | `/api/v1/intercompany/packages/{id}/download` | `intercompany.packages.download` | `Modules\Intercompany\Http\Controllers\RunController@downloadPackage` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany` |
| `DELETE` | `/api/v1/intercompany/party-links/{id}` | `intercompany.party-links.destroy` | `Modules\Intercompany\Http\Controllers\GroupConfigController@destroyPartyLink` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany` |
| `DELETE` | `/api/v1/intercompany/period-rates/{id}` | `intercompany.period-rates.destroy` | `Modules\Intercompany\Http\Controllers\PeriodRateController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany` |
| `GET|HEAD` | `/api/v1/intercompany/reconciliation/batches/{id}` | `intercompany.reconciliation.show` | `Modules\Intercompany\Http\Controllers\ReconciliationController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany` |
| `POST` | `/api/v1/intercompany/reconciliation/items/{id}/adjust` | `intercompany.reconciliation.adjust` | `Modules\Intercompany\Http\Controllers\ReconciliationController@adjust` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany` |
| `POST` | `/api/v1/intercompany/reconciliation/items/{id}/dispute` | `intercompany.reconciliation.dispute` | `Modules\Intercompany\Http\Controllers\ReconciliationController@dispute` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany` |
| `POST` | `/api/v1/intercompany/reconciliation/items/{id}/match` | `intercompany.reconciliation.match` | `Modules\Intercompany\Http\Controllers\ReconciliationController@match` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany` |
| `POST` | `/api/v1/intercompany/reconciliation/items/{id}/unmatch` | `intercompany.reconciliation.unmatch` | `Modules\Intercompany\Http\Controllers\ReconciliationController@unmatch` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany` |
| `POST` | `/api/v1/intercompany/reconciliation/items/{id}/write-off` | `intercompany.reconciliation.write-off` | `Modules\Intercompany\Http\Controllers\ReconciliationController@writeOff` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany` |
| `GET|HEAD` | `/api/v1/intercompany/runs/{runId}/cash-flow` | `intercompany.runs.cash-flow` | `Modules\Intercompany\Http\Controllers\RunController@cashFlow` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany` |
| `GET|HEAD` | `/api/v1/intercompany/runs/{runId}/elimination-ledger` | `intercompany.runs.elimination-ledger` | `Modules\Intercompany\Http\Controllers\RunController@eliminationLedger` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany` |
| `GET|HEAD` | `/api/v1/intercompany/runs/{runId}/manual-adjustments` | `intercompany.runs.manual-adjustments.index` | `Modules\Intercompany\Http\Controllers\RunController@manualAdjustments` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany` |
| `POST` | `/api/v1/intercompany/runs/{runId}/manual-adjustments` | `intercompany.runs.manual-adjustments.store` | `Modules\Intercompany\Http\Controllers\RunController@storeManualAdjustment` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany` |
| `GET|HEAD` | `/api/v1/intercompany/runs/{runId}/nci-schedule` | `intercompany.runs.nci` | `Modules\Intercompany\Http\Controllers\RunController@nci` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany` |
| `GET|HEAD` | `/api/v1/intercompany/runs/{runId}/packages` | `intercompany.runs.packages.index` | `Modules\Intercompany\Http\Controllers\RunController@packages` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany` |
| `POST` | `/api/v1/intercompany/runs/{runId}/packages` | `intercompany.runs.packages.store` | `Modules\Intercompany\Http\Controllers\RunController@generatePackage` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany` |
| `POST` | `/api/v1/intercompany/runs/{runId}/reopen` | `intercompany.runs.reopen` | `Modules\Intercompany\Http\Controllers\RunController@reopen` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany` |
| `GET|HEAD` | `/api/v1/intercompany/runs/{runId}/shareholdings` | `intercompany.runs.shareholdings` | `Modules\Intercompany\Http\Controllers\RunController@shareholdings` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany` |
| `GET|HEAD` | `/api/v1/intercompany/runs/{runId}/statements` | `intercompany.runs.statements` | `Modules\Intercompany\Http\Controllers\RunController@statements` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany` |
| `GET|HEAD` | `/api/v1/intercompany/runs/{runId}/workflow` | `intercompany.runs.workflow` | `Modules\Intercompany\Http\Controllers\RunController@workflow` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany` |
| `POST` | `/api/v1/intercompany/runs/{runId}/workflow/advance` | `intercompany.runs.advance` | `Modules\Intercompany\Http\Controllers\RunController@advance` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany` |
| `GET|HEAD` | `/api/v1/intercompany/transactions/{id}` | `intercompany.transactions.show` | `Modules\Intercompany\Http\Controllers\TransactionController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany` |
| `POST` | `/api/v1/intercompany/transactions/{id}/confirm` | `intercompany.transactions.confirm` | `Modules\Intercompany\Http\Controllers\TransactionController@confirm` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany` |
| `POST` | `/api/v1/intercompany/transactions/{id}/mirror` | `intercompany.transactions.mirror` | `Modules\Intercompany\Http\Controllers\TransactionController@mirror` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany` |
| `POST` | `/api/v1/intercompany/transactions/{id}/reverse` | `intercompany.transactions.reverse` | `Modules\Intercompany\Http\Controllers\TransactionController@reverse` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany` |
| `POST` | `/api/v1/intercompany/transactions/{id}/sync-payment` | `intercompany.transactions.sync-payment` | `Modules\Intercompany\Http\Controllers\TransactionController@syncPayment` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/intercompany/groups/{groupId}/netting`

- **Route Name**: `intercompany.netting.index`
- **Action**: `Modules\Intercompany\Http\Controllers\NettingController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany`

#### Parametri di Route e Query String
- **Route Params**: `groupId`
- **Query/Input Estratti**:
  - `status`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Intercompany\Http\Resources\NettingRunResource`
  - `id`: `(string) $this->id`
  - `group_id`: `(string) $this->group_id`
  - `entity_a_tenant_id`: `(string) $this->entity_a_tenant_id`
  - `entity_b_tenant_id`: `(string) $this->entity_b_tenant_id`
  - `as_of_date`: `$this->as_of_date->toDateString()`
  - `currency`: `$this->currency`
  - `status`: `$this->status`
  - `receivable_total`: `(string) $this->receivable_total`
  - `payable_total`: `(string) $this->payable_total`
  - `net_amount`: `(string) $this->net_amount`
  - `net_direction`: `$this->net_direction`
  - `fx_variance`: `(string) $this->fx_variance`
  - `amount_variance`: `(string) $this->amount_variance`
  - `cancel_reason`: `$this->cancel_reason`
  - `version`: `(int) $this->version`
  - `items`: `NettingItemResource::collection($items)->resolve($request)`
  - **Nested Resource `Modules\Intercompany\Http\Resources\NettingItemResource`**:
    - `id`: `(string) $this->id`
    - `transaction_id`: `$this->transaction_id`
    - `side`: `$this->side`
    - `document_number`: `$this->document_number`
    - `currency`: `$this->currency`
    - `open_amount`: `(string) $this->open_amount`
    - `applied_amount`: `(string) $this->applied_amount`
    - `fx_rate`: `(string) $this->fx_rate`
    - `variance`: `(string) $this->variance`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->scope->group()`, `$this->scope->assertReadable()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/intercompany/groups/{groupId}/netting`

- **Route Name**: `intercompany.netting.store`
- **Action**: `Modules\Intercompany\Http\Controllers\NettingController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany`

#### Parametri di Route e Query String
- **Route Params**: `groupId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Intercompany\Http\Requests\ProposeNettingRequest`
  - `authorize()`: `return Gate::allows('intercompany.manage');`
  - **Regole**:
    - `entity_a_tenant_id`: `['required', 'uuid']`
    - `entity_b_tenant_id`: `['required', 'uuid', 'different:entity_a_tenant_id']`
    - `as_of_date`: `['required', 'date']`
    - `currency`: `['nullable', 'string', 'size:3']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Intercompany\Http\Resources\NettingRunResource`
  - `id`: `(string) $this->id`
  - `group_id`: `(string) $this->group_id`
  - `entity_a_tenant_id`: `(string) $this->entity_a_tenant_id`
  - `entity_b_tenant_id`: `(string) $this->entity_b_tenant_id`
  - `as_of_date`: `$this->as_of_date->toDateString()`
  - `currency`: `$this->currency`
  - `status`: `$this->status`
  - `receivable_total`: `(string) $this->receivable_total`
  - `payable_total`: `(string) $this->payable_total`
  - `net_amount`: `(string) $this->net_amount`
  - `net_direction`: `$this->net_direction`
  - `fx_variance`: `(string) $this->fx_variance`
  - `amount_variance`: `(string) $this->amount_variance`
  - `cancel_reason`: `$this->cancel_reason`
  - `version`: `(int) $this->version`
  - `items`: `NettingItemResource::collection($items)->resolve($request)`
  - **Nested Resource `Modules\Intercompany\Http\Resources\NettingItemResource`**:
    - `id`: `(string) $this->id`
    - `transaction_id`: `$this->transaction_id`
    - `side`: `$this->side`
    - `document_number`: `$this->document_number`
    - `currency`: `$this->currency`
    - `open_amount`: `(string) $this->open_amount`
    - `applied_amount`: `(string) $this->applied_amount`
    - `fx_rate`: `(string) $this->fx_rate`
    - `variance`: `(string) $this->variance`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->scope->group()`, `$this->netting->propose()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/intercompany/groups/{groupId}/party-links`

- **Route Name**: `intercompany.party-links.index`
- **Action**: `Modules\Intercompany\Http\Controllers\GroupConfigController@partyLinks`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany`

#### Parametri di Route e Query String
- **Route Params**: `groupId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Intercompany\Http\Resources\PartyLinkResource`
  - `id`: `(string) $this->id`
  - `group_id`: `(string) $this->group_id`
  - `entity_tenant_id`: `(string) $this->entity_tenant_id`
  - `counterparty_tenant_id`: `(string) $this->counterparty_tenant_id`
  - `contact_id`: `(string) $this->contact_id`
  - `role`: `$this->role`
  - `entity_name`: `TenantNames::of((string) $this->entity_tenant_id)`
  - `counterparty_name`: `TenantNames::of((string) $this->counterparty_tenant_id)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->scope->group()`, `$this->scope->assertReadable()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/intercompany/groups/{groupId}/party-links`

- **Route Name**: `intercompany.party-links.store`
- **Action**: `Modules\Intercompany\Http\Controllers\GroupConfigController@storePartyLink`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany`

#### Parametri di Route e Query String
- **Route Params**: `groupId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Intercompany\Http\Requests\StorePartyLinkRequest`
  - `authorize()`: `return Gate::allows('intercompany.manage');`
  - **Regole**:
    - `entity_tenant_id`: `['required', 'uuid']`
    - `counterparty_tenant_id`: `['required', 'uuid', 'different:entity_tenant_id']`
    - `contact_id`: `['required', 'uuid']`
    - `role`: `['required', Rule::in(['customer', 'supplier'])]`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Intercompany\Http\Resources\PartyLinkResource`
  - `id`: `(string) $this->id`
  - `group_id`: `(string) $this->group_id`
  - `entity_tenant_id`: `(string) $this->entity_tenant_id`
  - `counterparty_tenant_id`: `(string) $this->counterparty_tenant_id`
  - `contact_id`: `(string) $this->contact_id`
  - `role`: `$this->role`
  - `entity_name`: `TenantNames::of((string) $this->entity_tenant_id)`
  - `counterparty_name`: `TenantNames::of((string) $this->counterparty_tenant_id)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->scope->group()`, `$this->scope->assertReadable()`, `$this->scope->assertEntities()`, `$this->scope->runAs()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($exists)`
  - Branch: `if ($removed !== null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/intercompany/groups/{groupId}/period-rates`

- **Route Name**: `intercompany.period-rates.index`
- **Action**: `Modules\Intercompany\Http\Controllers\PeriodRateController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany`

#### Parametri di Route e Query String
- **Route Params**: `groupId`
- **Query/Input Estratti**:
  - `currency`
  - `rate_type`
  - `period_end`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Intercompany\Http\Resources\PeriodRateResource`
  - `id`: `(string) $this->id`
  - `group_id`: `$this->group_id`
  - `currency`: `$this->currency`
  - `group_currency`: `$this->group_currency`
  - `rate_type`: `$this->rate_type`
  - `period_end`: `$this->period_end->toDateString()`
  - `rate`: `(string) $this->rate`
  - `note`: `$this->note`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->scope->group()`, `$this->rates->list()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/intercompany/groups/{groupId}/period-rates`

- **Route Name**: `intercompany.period-rates.store`
- **Action**: `Modules\Intercompany\Http\Controllers\PeriodRateController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany`

#### Parametri di Route e Query String
- **Route Params**: `groupId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Intercompany\Http\Requests\StorePeriodRateRequest`
  - `authorize()`: `return Gate::allows('intercompany.manage');`
  - **Regole**:
    - `currency`: `['required', 'string', 'size:3', 'alpha']`
    - `rate_type`: `['required', Rule::in(['closing', 'average', 'historical'])]`
    - `period_end`: `['required', 'date']`
    - `rate`: `['required', 'numeric', 'gt:0', 'max:100000']`
    - `note`: `['nullable', 'string', 'max:500']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Intercompany\Http\Resources\PeriodRateResource`
  - `id`: `(string) $this->id`
  - `group_id`: `$this->group_id`
  - `currency`: `$this->currency`
  - `group_currency`: `$this->group_currency`
  - `rate_type`: `$this->rate_type`
  - `period_end`: `$this->period_end->toDateString()`
  - `rate`: `(string) $this->rate`
  - `note`: `$this->note`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->scope->group()`, `$this->rates->upsert()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/intercompany/groups/{groupId}/reconciliation/batches`

- **Route Name**: `intercompany.reconciliation.batches`
- **Action**: `Modules\Intercompany\Http\Controllers\ReconciliationController@batches`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany`

#### Parametri di Route e Query String
- **Route Params**: `groupId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Intercompany\Http\Resources\ReconciliationBatchResource`
  - `id`: `(string) $this->id`
  - `group_id`: `(string) $this->group_id`
  - `as_of_date`: `$this->as_of_date->toDateString()`
  - `status`: `$this->status`
  - `totals`: `$this->totals ?? []`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->scope->group()`, `$this->scope->assertReadable()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/intercompany/groups/{groupId}/reconciliation/batches`

- **Route Name**: `intercompany.reconciliation.run`
- **Action**: `Modules\Intercompany\Http\Controllers\ReconciliationController@run`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany`

#### Parametri di Route e Query String
- **Route Params**: `groupId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Intercompany\Http\Requests\RunReconciliationRequest`
  - `authorize()`: `return Gate::allows('intercompany.manage');`
  - **Regole**:
    - `as_of_date`: `['required', 'date']`
    - `auto_match`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Intercompany\Http\Resources\ReconciliationBatchResource`
  - `id`: `(string) $this->id`
  - `group_id`: `(string) $this->group_id`
  - `as_of_date`: `$this->as_of_date->toDateString()`
  - `status`: `$this->status`
  - `totals`: `$this->totals ?? []`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->scope->group()`, `$this->engine->run()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/intercompany/groups/{groupId}/reconciliation/matrix`

- **Route Name**: `intercompany.reconciliation.matrix`
- **Action**: `Modules\Intercompany\Http\Controllers\ReconciliationController@matrix`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany`

#### Parametri di Route e Query String
- **Route Params**: `groupId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Intercompany\Http\Requests\AsOfDateRequest`
  - `authorize()`: `return Gate::allows('intercompany.view');`
  - **Regole**:
    - `as_of_date`: `['nullable', 'date']`
    - `fiscal_period_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($this->engine->matrix($request->user(), $group, $date), 'Quadrature matrix')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->scope->group()`, `$this->engine->matrix()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/intercompany/groups/{groupId}/scope-validation`

- **Route Name**: `intercompany.scope-validation`
- **Action**: `Modules\Intercompany\Http\Controllers\GroupConfigController@scopeValidation`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany`

#### Parametri di Route e Query String
- **Route Params**: `groupId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Intercompany\Http\Requests\AsOfDateRequest`
  - `authorize()`: `return Gate::allows('intercompany.view');`
  - **Regole**:
    - `as_of_date`: `['nullable', 'date']`
    - `fiscal_period_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($this->validation->validate($request->user(), $group, $periodId), 'Scope validation')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->scope->group()`, `$this->validation->validate()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($periodId === '')`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/intercompany/groups/{groupId}/settings`

- **Route Name**: `intercompany.settings.show`
- **Action**: `Modules\Intercompany\Http\Controllers\GroupConfigController@showSettings`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany`

#### Parametri di Route e Query String
- **Route Params**: `groupId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Intercompany\Http\Resources\SettingsResource`
  - `id`: `(string) $this->id`
  - `group_id`: `(string) $this->group_id`
  - `mirror_mode`: `$this->mirror_mode`
  - `auto_mirror`: `(bool) $this->auto_mirror`
  - `sync_payments`: `(bool) $this->sync_payments`
  - `netting_enabled`: `(bool) $this->netting_enabled`
  - `amount_tolerance`: `(string) $this->amount_tolerance`
  - `date_tolerance_days`: `(int) $this->date_tolerance_days`
  - `default_standard`: `$this->default_standard`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->scope->group()`, `$this->scope->assertReadable()`, `$this->settings->forGroup()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/intercompany/groups/{groupId}/settings`

- **Route Name**: `intercompany.settings.update`
- **Action**: `Modules\Intercompany\Http\Controllers\GroupConfigController@updateSettings`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany`

#### Parametri di Route e Query String
- **Route Params**: `groupId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Intercompany\Http\Requests\UpdateSettingsRequest`
  - `authorize()`: `return Gate::allows('intercompany.manage');`
  - **Regole**:
    - `mirror_mode`: `['required', Rule::in(['draft', 'confirmed'])]`
    - `auto_mirror`: `['required', 'boolean']`
    - `sync_payments`: `['required', 'boolean']`
    - `netting_enabled`: `['required', 'boolean']`
    - `amount_tolerance`: `['required', 'numeric', 'min:0', 'max:1000000']`
    - `date_tolerance_days`: `['required', 'integer', 'min:0', 'max:90']`
    - `default_standard`: `['required', Rule::in(['fer30', 'ifrs10', 'oic17'])]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Intercompany\Http\Resources\SettingsResource`
  - `id`: `(string) $this->id`
  - `group_id`: `(string) $this->group_id`
  - `mirror_mode`: `$this->mirror_mode`
  - `auto_mirror`: `(bool) $this->auto_mirror`
  - `sync_payments`: `(bool) $this->sync_payments`
  - `netting_enabled`: `(bool) $this->netting_enabled`
  - `amount_tolerance`: `(string) $this->amount_tolerance`
  - `date_tolerance_days`: `(int) $this->date_tolerance_days`
  - `default_standard`: `$this->default_standard`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->scope->group()`, `$this->scope->assertReadable()`, `$this->settings->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/intercompany/groups/{groupId}/transactions`

- **Route Name**: `intercompany.transactions.index`
- **Action**: `Modules\Intercompany\Http\Controllers\TransactionController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany`

#### Parametri di Route e Query String
- **Route Params**: `groupId`
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `status`
  - `payment_status`
  - `source_tenant_id`
  - `mirror_tenant_id`
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Intercompany\Http\Resources\TransactionResource`
  - `id`: `(string) $this->id`
  - `pair_id`: `(string) $this->pair_id`
  - `group_id`: `(string) $this->group_id`
  - `document_type`: `$this->document_type`
  - `source_tenant_id`: `(string) $this->source_tenant_id`
  - `source_tenant_name`: `TenantNames::of((string) $this->source_tenant_id)`
  - `source_document_id`: `(string) $this->source_document_id`
  - `source_document_number`: `$this->source_document_number`
  - `mirror_tenant_id`: `(string) $this->mirror_tenant_id`
  - `mirror_tenant_name`: `TenantNames::of((string) $this->mirror_tenant_id)`
  - `mirror_document_id`: `$this->mirror_document_id`
  - `mirror_document_number`: `$this->mirror_document_number`
  - `mirror_status`: `$this->mirror_status`
  - `status`: `$this->status`
  - `currency`: `$this->currency`
  - `net_amount`: `(string) $this->net_amount`
  - `tax_amount`: `(string) $this->tax_amount`
  - `gross_amount`: `(string) $this->gross_amount`
  - `payment_status`: `$this->payment_status`
  - `synced_paid_amount`: `(string) $this->synced_paid_amount`
  - `paid_variance`: `(string) $this->paid_variance`
  - `document_date`: `$this->document_date->toDateString()`
  - `error_message`: `$this->error_message`
  - `version`: `(int) $this->version`
  - `idempotency_key`: `$this->idempotency_key`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->scope->group()`, `$this->scope->assertReadable()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/intercompany/groups/{groupId}/transactions/scan`

- **Route Name**: `intercompany.transactions.scan`
- **Action**: `Modules\Intercompany\Http\Controllers\TransactionController@scan`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany`

#### Parametri di Route e Query String
- **Route Params**: `groupId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Intercompany\Http\Requests\ScanTransactionsRequest`
  - `authorize()`: `return Gate::allows('intercompany.manage');`
  - **Regole**:
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Intercompany\Http\Resources\TransactionResource`
  - `id`: `(string) $this->id`
  - `pair_id`: `(string) $this->pair_id`
  - `group_id`: `(string) $this->group_id`
  - `document_type`: `$this->document_type`
  - `source_tenant_id`: `(string) $this->source_tenant_id`
  - `source_tenant_name`: `TenantNames::of((string) $this->source_tenant_id)`
  - `source_document_id`: `(string) $this->source_document_id`
  - `source_document_number`: `$this->source_document_number`
  - `mirror_tenant_id`: `(string) $this->mirror_tenant_id`
  - `mirror_tenant_name`: `TenantNames::of((string) $this->mirror_tenant_id)`
  - `mirror_document_id`: `$this->mirror_document_id`
  - `mirror_document_number`: `$this->mirror_document_number`
  - `mirror_status`: `$this->mirror_status`
  - `status`: `$this->status`
  - `currency`: `$this->currency`
  - `net_amount`: `(string) $this->net_amount`
  - `tax_amount`: `(string) $this->tax_amount`
  - `gross_amount`: `(string) $this->gross_amount`
  - `payment_status`: `$this->payment_status`
  - `synced_paid_amount`: `(string) $this->synced_paid_amount`
  - `paid_variance`: `(string) $this->paid_variance`
  - `document_date`: `$this->document_date->toDateString()`
  - `error_message`: `$this->error_message`
  - `version`: `(int) $this->version`
  - `idempotency_key`: `$this->idempotency_key`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->scope->group()`, `$this->mirror->scan()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/intercompany/lookups`

- **Route Name**: `intercompany.lookups`
- **Action**: `Modules\Intercompany\Http\Controllers\GroupConfigController@lookups`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['enums' => $enums, 'standards' => $standards], 'Lookups')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/intercompany/manual-adjustments/{id}`

- **Route Name**: `intercompany.manual-adjustments.void`
- **Action**: `Modules\Intercompany\Http\Controllers\RunController@voidManualAdjustment`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Intercompany\Http\Resources\ManualAdjustmentResource`
  - `id`: `(string) $this->id`
  - `run_id`: `(string) $this->run_id`
  - `reference`: `$this->reference`
  - `reason`: `$this->reason`
  - `status`: `$this->status`
  - `amount`: `(string) $this->amount`
  - `lines`: `$this->lines`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->manual->void()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/intercompany/netting/{id}`

- **Route Name**: `intercompany.netting.show`
- **Action**: `Modules\Intercompany\Http\Controllers\NettingController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Intercompany\Http\Resources\NettingRunResource`
  - `id`: `(string) $this->id`
  - `group_id`: `(string) $this->group_id`
  - `entity_a_tenant_id`: `(string) $this->entity_a_tenant_id`
  - `entity_b_tenant_id`: `(string) $this->entity_b_tenant_id`
  - `as_of_date`: `$this->as_of_date->toDateString()`
  - `currency`: `$this->currency`
  - `status`: `$this->status`
  - `receivable_total`: `(string) $this->receivable_total`
  - `payable_total`: `(string) $this->payable_total`
  - `net_amount`: `(string) $this->net_amount`
  - `net_direction`: `$this->net_direction`
  - `fx_variance`: `(string) $this->fx_variance`
  - `amount_variance`: `(string) $this->amount_variance`
  - `cancel_reason`: `$this->cancel_reason`
  - `version`: `(int) $this->version`
  - `items`: `NettingItemResource::collection($items)->resolve($request)`
  - **Nested Resource `Modules\Intercompany\Http\Resources\NettingItemResource`**:
    - `id`: `(string) $this->id`
    - `transaction_id`: `$this->transaction_id`
    - `side`: `$this->side`
    - `document_number`: `$this->document_number`
    - `currency`: `$this->currency`
    - `open_amount`: `(string) $this->open_amount`
    - `applied_amount`: `(string) $this->applied_amount`
    - `fx_rate`: `(string) $this->fx_rate`
    - `variance`: `(string) $this->variance`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->scope->assertReadable()`, `$this->scope->group()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/intercompany/netting/{id}/cancel`

- **Route Name**: `intercompany.netting.cancel`
- **Action**: `Modules\Intercompany\Http\Controllers\NettingController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `expected_version`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Intercompany\Http\Requests\CancelNettingRequest`
  - `authorize()`: `return Gate::allows('intercompany.manage');`
  - **Regole**:
    - `reason`: `['required', 'string', 'min:5', 'max:500']`
    - `expected_version`: `['nullable', 'integer', 'min:1']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Intercompany\Http\Resources\NettingRunResource`
  - `id`: `(string) $this->id`
  - `group_id`: `(string) $this->group_id`
  - `entity_a_tenant_id`: `(string) $this->entity_a_tenant_id`
  - `entity_b_tenant_id`: `(string) $this->entity_b_tenant_id`
  - `as_of_date`: `$this->as_of_date->toDateString()`
  - `currency`: `$this->currency`
  - `status`: `$this->status`
  - `receivable_total`: `(string) $this->receivable_total`
  - `payable_total`: `(string) $this->payable_total`
  - `net_amount`: `(string) $this->net_amount`
  - `net_direction`: `$this->net_direction`
  - `fx_variance`: `(string) $this->fx_variance`
  - `amount_variance`: `(string) $this->amount_variance`
  - `cancel_reason`: `$this->cancel_reason`
  - `version`: `(int) $this->version`
  - `items`: `NettingItemResource::collection($items)->resolve($request)`
  - **Nested Resource `Modules\Intercompany\Http\Resources\NettingItemResource`**:
    - `id`: `(string) $this->id`
    - `transaction_id`: `$this->transaction_id`
    - `side`: `$this->side`
    - `document_number`: `$this->document_number`
    - `currency`: `$this->currency`
    - `open_amount`: `(string) $this->open_amount`
    - `applied_amount`: `(string) $this->applied_amount`
    - `fx_rate`: `(string) $this->fx_rate`
    - `variance`: `(string) $this->variance`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->scope->group()`, `$this->netting->cancel()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/intercompany/netting/{id}/confirm`

- **Route Name**: `intercompany.netting.confirm`
- **Action**: `Modules\Intercompany\Http\Controllers\NettingController@confirm`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `expected_version`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Intercompany\Http\Requests\VersionedRequest`
  - `authorize()`: `return Gate::allows('intercompany.manage');`
  - **Regole**:
    - `expected_version`: `['nullable', 'integer', 'min:1']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Intercompany\Http\Resources\NettingRunResource`
  - `id`: `(string) $this->id`
  - `group_id`: `(string) $this->group_id`
  - `entity_a_tenant_id`: `(string) $this->entity_a_tenant_id`
  - `entity_b_tenant_id`: `(string) $this->entity_b_tenant_id`
  - `as_of_date`: `$this->as_of_date->toDateString()`
  - `currency`: `$this->currency`
  - `status`: `$this->status`
  - `receivable_total`: `(string) $this->receivable_total`
  - `payable_total`: `(string) $this->payable_total`
  - `net_amount`: `(string) $this->net_amount`
  - `net_direction`: `$this->net_direction`
  - `fx_variance`: `(string) $this->fx_variance`
  - `amount_variance`: `(string) $this->amount_variance`
  - `cancel_reason`: `$this->cancel_reason`
  - `version`: `(int) $this->version`
  - `items`: `NettingItemResource::collection($items)->resolve($request)`
  - **Nested Resource `Modules\Intercompany\Http\Resources\NettingItemResource`**:
    - `id`: `(string) $this->id`
    - `transaction_id`: `$this->transaction_id`
    - `side`: `$this->side`
    - `document_number`: `$this->document_number`
    - `currency`: `$this->currency`
    - `open_amount`: `(string) $this->open_amount`
    - `applied_amount`: `(string) $this->applied_amount`
    - `fx_rate`: `(string) $this->fx_rate`
    - `variance`: `(string) $this->variance`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->scope->group()`, `$this->netting->confirm()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/intercompany/packages/{id}`

- **Route Name**: `intercompany.packages.show`
- **Action**: `Modules\Intercompany\Http\Controllers\RunController@showPackage`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Intercompany\Http\Resources\PackageResource`
  - `id`: `(string) $this->id`
  - `run_id`: `(string) $this->run_id`
  - `standard`: `$this->standard`
  - `checksum`: `$this->checksum`
  - `generated_at`: `$this->generated_at->toIso8601String()`
  - `sections`: `array_values(array_diff(array_keys($payload), ['meta']))`
  - `payload`: `$this->withPayload ? $payload : null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/intercompany/packages/{id}/download`

- **Route Name**: `intercompany.packages.download`
- **Action**: `Modules\Intercompany\Http\Controllers\RunController@downloadPackage`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `format`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->packages->toCsv()`, `$this->packages->toXlsx()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `match ($format) => 'csv'`
  - Branch: `match ($format) => 'xlsx'`
  - Branch: `match ($format) => default`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/intercompany/party-links/{id}`

- **Route Name**: `intercompany.party-links.destroy`
- **Action**: `Modules\Intercompany\Http\Controllers\GroupConfigController@destroyPartyLink`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, 'Party link removed')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->scope->assertReadable()`, `$this->scope->group()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/intercompany/period-rates/{id}`

- **Route Name**: `intercompany.period-rates.destroy`
- **Action**: `Modules\Intercompany\Http\Controllers\PeriodRateController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, 'Period rate removed')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->rates->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/intercompany/reconciliation/batches/{id}`

- **Route Name**: `intercompany.reconciliation.show`
- **Action**: `Modules\Intercompany\Http\Controllers\ReconciliationController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `anomaly_type`
  - `status`
  - `entity_a_tenant_id`
  - `entity_b_tenant_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Intercompany\Http\Resources\ReconciliationItemResource`
  - `id`: `(string) $this->id`
  - `batch_id`: `(string) $this->batch_id`
  - `entity_a_tenant_id`: `(string) $this->entity_a_tenant_id`
  - `entity_a_name`: `TenantNames::of((string) $this->entity_a_tenant_id)`
  - `entity_b_tenant_id`: `(string) $this->entity_b_tenant_id`
  - `entity_b_name`: `TenantNames::of((string) $this->entity_b_tenant_id)`
  - `a_document_id`: `$this->a_document_id`
  - `a_document_number`: `$this->a_document_number`
  - `a_document_date`: `$this->a_document_date?->toDateString()`
  - `a_currency`: `$this->a_currency`
  - `a_amount`: `$this->a_amount === null ? null : (string) $this->a_amount`
  - `a_tax`: `$this->a_tax === null ? null : (string) $this->a_tax`
  - `b_document_id`: `$this->b_document_id`
  - `b_document_number`: `$this->b_document_number`
  - `b_document_date`: `$this->b_document_date?->toDateString()`
  - `b_currency`: `$this->b_currency`
  - `b_amount`: `$this->b_amount === null ? null : (string) $this->b_amount`
  - `b_tax`: `$this->b_tax === null ? null : (string) $this->b_tax`
  - `difference`: `(string) $this->difference`
  - `difference_group_currency`: `(string) $this->difference_group_currency`
  - `status`: `$this->status`
  - `anomaly_type`: `$this->anomaly_type`
  - `anomaly_reason`: `$this->anomaly_reason`
  - `match_kind`: `$this->match_kind`
  - `resolution_reason`: `$this->resolution_reason`
  - `adjustment_amount`: `$this->adjustment_amount === null ? null : (string) $this->adjustment_amount`
  - `resolved_by`: `$this->resolved_by`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
- **JsonResource**: `Modules\Intercompany\Http\Resources\ReconciliationBatchResource`
  - `id`: `(string) $this->id`
  - `group_id`: `(string) $this->group_id`
  - `as_of_date`: `$this->as_of_date->toDateString()`
  - `status`: `$this->status`
  - `totals`: `$this->totals ?? []`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->scope->assertReadable()`, `$this->scope->group()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/intercompany/reconciliation/items/{id}/adjust`

- **Route Name**: `intercompany.reconciliation.adjust`
- **Action**: `Modules\Intercompany\Http\Controllers\ReconciliationController@adjust`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Intercompany\Http\Requests\AdjustItemRequest`
  - `authorize()`: `return Gate::allows('intercompany.manage');`
  - **Regole**:
    - `reason`: `['required', 'string', 'min:5', 'max:500']`
    - `adjustment_amount`: `['required', 'numeric', 'min:-1000000000', 'max:1000000000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Intercompany\Http\Resources\ReconciliationItemResource`
  - `id`: `(string) $this->id`
  - `batch_id`: `(string) $this->batch_id`
  - `entity_a_tenant_id`: `(string) $this->entity_a_tenant_id`
  - `entity_a_name`: `TenantNames::of((string) $this->entity_a_tenant_id)`
  - `entity_b_tenant_id`: `(string) $this->entity_b_tenant_id`
  - `entity_b_name`: `TenantNames::of((string) $this->entity_b_tenant_id)`
  - `a_document_id`: `$this->a_document_id`
  - `a_document_number`: `$this->a_document_number`
  - `a_document_date`: `$this->a_document_date?->toDateString()`
  - `a_currency`: `$this->a_currency`
  - `a_amount`: `$this->a_amount === null ? null : (string) $this->a_amount`
  - `a_tax`: `$this->a_tax === null ? null : (string) $this->a_tax`
  - `b_document_id`: `$this->b_document_id`
  - `b_document_number`: `$this->b_document_number`
  - `b_document_date`: `$this->b_document_date?->toDateString()`
  - `b_currency`: `$this->b_currency`
  - `b_amount`: `$this->b_amount === null ? null : (string) $this->b_amount`
  - `b_tax`: `$this->b_tax === null ? null : (string) $this->b_tax`
  - `difference`: `(string) $this->difference`
  - `difference_group_currency`: `(string) $this->difference_group_currency`
  - `status`: `$this->status`
  - `anomaly_type`: `$this->anomaly_type`
  - `anomaly_reason`: `$this->anomaly_reason`
  - `match_kind`: `$this->match_kind`
  - `resolution_reason`: `$this->resolution_reason`
  - `adjustment_amount`: `$this->adjustment_amount === null ? null : (string) $this->adjustment_amount`
  - `resolved_by`: `$this->resolved_by`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->engine->adjust()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/intercompany/reconciliation/items/{id}/dispute`

- **Route Name**: `intercompany.reconciliation.dispute`
- **Action**: `Modules\Intercompany\Http\Controllers\ReconciliationController@dispute`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Intercompany\Http\Requests\ReasonRequest`
  - `authorize()`: `return Gate::allows('intercompany.manage');`
  - **Regole**:
    - `reason`: `['required', 'string', 'min:5', 'max:500']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Intercompany\Http\Resources\ReconciliationItemResource`
  - `id`: `(string) $this->id`
  - `batch_id`: `(string) $this->batch_id`
  - `entity_a_tenant_id`: `(string) $this->entity_a_tenant_id`
  - `entity_a_name`: `TenantNames::of((string) $this->entity_a_tenant_id)`
  - `entity_b_tenant_id`: `(string) $this->entity_b_tenant_id`
  - `entity_b_name`: `TenantNames::of((string) $this->entity_b_tenant_id)`
  - `a_document_id`: `$this->a_document_id`
  - `a_document_number`: `$this->a_document_number`
  - `a_document_date`: `$this->a_document_date?->toDateString()`
  - `a_currency`: `$this->a_currency`
  - `a_amount`: `$this->a_amount === null ? null : (string) $this->a_amount`
  - `a_tax`: `$this->a_tax === null ? null : (string) $this->a_tax`
  - `b_document_id`: `$this->b_document_id`
  - `b_document_number`: `$this->b_document_number`
  - `b_document_date`: `$this->b_document_date?->toDateString()`
  - `b_currency`: `$this->b_currency`
  - `b_amount`: `$this->b_amount === null ? null : (string) $this->b_amount`
  - `b_tax`: `$this->b_tax === null ? null : (string) $this->b_tax`
  - `difference`: `(string) $this->difference`
  - `difference_group_currency`: `(string) $this->difference_group_currency`
  - `status`: `$this->status`
  - `anomaly_type`: `$this->anomaly_type`
  - `anomaly_reason`: `$this->anomaly_reason`
  - `match_kind`: `$this->match_kind`
  - `resolution_reason`: `$this->resolution_reason`
  - `adjustment_amount`: `$this->adjustment_amount === null ? null : (string) $this->adjustment_amount`
  - `resolved_by`: `$this->resolved_by`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->engine->dispute()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/intercompany/reconciliation/items/{id}/match`

- **Route Name**: `intercompany.reconciliation.match`
- **Action**: `Modules\Intercompany\Http\Controllers\ReconciliationController@match`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Intercompany\Http\Requests\MatchItemRequest`
  - `authorize()`: `return Gate::allows('intercompany.manage');`
  - **Regole**:
    - `counterpart_document_id`: `['required', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Intercompany\Http\Resources\ReconciliationItemResource`
  - `id`: `(string) $this->id`
  - `batch_id`: `(string) $this->batch_id`
  - `entity_a_tenant_id`: `(string) $this->entity_a_tenant_id`
  - `entity_a_name`: `TenantNames::of((string) $this->entity_a_tenant_id)`
  - `entity_b_tenant_id`: `(string) $this->entity_b_tenant_id`
  - `entity_b_name`: `TenantNames::of((string) $this->entity_b_tenant_id)`
  - `a_document_id`: `$this->a_document_id`
  - `a_document_number`: `$this->a_document_number`
  - `a_document_date`: `$this->a_document_date?->toDateString()`
  - `a_currency`: `$this->a_currency`
  - `a_amount`: `$this->a_amount === null ? null : (string) $this->a_amount`
  - `a_tax`: `$this->a_tax === null ? null : (string) $this->a_tax`
  - `b_document_id`: `$this->b_document_id`
  - `b_document_number`: `$this->b_document_number`
  - `b_document_date`: `$this->b_document_date?->toDateString()`
  - `b_currency`: `$this->b_currency`
  - `b_amount`: `$this->b_amount === null ? null : (string) $this->b_amount`
  - `b_tax`: `$this->b_tax === null ? null : (string) $this->b_tax`
  - `difference`: `(string) $this->difference`
  - `difference_group_currency`: `(string) $this->difference_group_currency`
  - `status`: `$this->status`
  - `anomaly_type`: `$this->anomaly_type`
  - `anomaly_reason`: `$this->anomaly_reason`
  - `match_kind`: `$this->match_kind`
  - `resolution_reason`: `$this->resolution_reason`
  - `adjustment_amount`: `$this->adjustment_amount === null ? null : (string) $this->adjustment_amount`
  - `resolved_by`: `$this->resolved_by`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->engine->match()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/intercompany/reconciliation/items/{id}/unmatch`

- **Route Name**: `intercompany.reconciliation.unmatch`
- **Action**: `Modules\Intercompany\Http\Controllers\ReconciliationController@unmatch`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Intercompany\Http\Resources\ReconciliationItemResource`
  - `id`: `(string) $this->id`
  - `batch_id`: `(string) $this->batch_id`
  - `entity_a_tenant_id`: `(string) $this->entity_a_tenant_id`
  - `entity_a_name`: `TenantNames::of((string) $this->entity_a_tenant_id)`
  - `entity_b_tenant_id`: `(string) $this->entity_b_tenant_id`
  - `entity_b_name`: `TenantNames::of((string) $this->entity_b_tenant_id)`
  - `a_document_id`: `$this->a_document_id`
  - `a_document_number`: `$this->a_document_number`
  - `a_document_date`: `$this->a_document_date?->toDateString()`
  - `a_currency`: `$this->a_currency`
  - `a_amount`: `$this->a_amount === null ? null : (string) $this->a_amount`
  - `a_tax`: `$this->a_tax === null ? null : (string) $this->a_tax`
  - `b_document_id`: `$this->b_document_id`
  - `b_document_number`: `$this->b_document_number`
  - `b_document_date`: `$this->b_document_date?->toDateString()`
  - `b_currency`: `$this->b_currency`
  - `b_amount`: `$this->b_amount === null ? null : (string) $this->b_amount`
  - `b_tax`: `$this->b_tax === null ? null : (string) $this->b_tax`
  - `difference`: `(string) $this->difference`
  - `difference_group_currency`: `(string) $this->difference_group_currency`
  - `status`: `$this->status`
  - `anomaly_type`: `$this->anomaly_type`
  - `anomaly_reason`: `$this->anomaly_reason`
  - `match_kind`: `$this->match_kind`
  - `resolution_reason`: `$this->resolution_reason`
  - `adjustment_amount`: `$this->adjustment_amount === null ? null : (string) $this->adjustment_amount`
  - `resolved_by`: `$this->resolved_by`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->engine->unmatch()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/intercompany/reconciliation/items/{id}/write-off`

- **Route Name**: `intercompany.reconciliation.write-off`
- **Action**: `Modules\Intercompany\Http\Controllers\ReconciliationController@writeOff`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Intercompany\Http\Requests\ReasonRequest`
  - `authorize()`: `return Gate::allows('intercompany.manage');`
  - **Regole**:
    - `reason`: `['required', 'string', 'min:5', 'max:500']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Intercompany\Http\Resources\ReconciliationItemResource`
  - `id`: `(string) $this->id`
  - `batch_id`: `(string) $this->batch_id`
  - `entity_a_tenant_id`: `(string) $this->entity_a_tenant_id`
  - `entity_a_name`: `TenantNames::of((string) $this->entity_a_tenant_id)`
  - `entity_b_tenant_id`: `(string) $this->entity_b_tenant_id`
  - `entity_b_name`: `TenantNames::of((string) $this->entity_b_tenant_id)`
  - `a_document_id`: `$this->a_document_id`
  - `a_document_number`: `$this->a_document_number`
  - `a_document_date`: `$this->a_document_date?->toDateString()`
  - `a_currency`: `$this->a_currency`
  - `a_amount`: `$this->a_amount === null ? null : (string) $this->a_amount`
  - `a_tax`: `$this->a_tax === null ? null : (string) $this->a_tax`
  - `b_document_id`: `$this->b_document_id`
  - `b_document_number`: `$this->b_document_number`
  - `b_document_date`: `$this->b_document_date?->toDateString()`
  - `b_currency`: `$this->b_currency`
  - `b_amount`: `$this->b_amount === null ? null : (string) $this->b_amount`
  - `b_tax`: `$this->b_tax === null ? null : (string) $this->b_tax`
  - `difference`: `(string) $this->difference`
  - `difference_group_currency`: `(string) $this->difference_group_currency`
  - `status`: `$this->status`
  - `anomaly_type`: `$this->anomaly_type`
  - `anomaly_reason`: `$this->anomaly_reason`
  - `match_kind`: `$this->match_kind`
  - `resolution_reason`: `$this->resolution_reason`
  - `adjustment_amount`: `$this->adjustment_amount === null ? null : (string) $this->adjustment_amount`
  - `resolved_by`: `$this->resolved_by`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->engine->writeOff()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/intercompany/runs/{runId}/cash-flow`

- **Route Name**: `intercompany.runs.cash-flow`
- **Action**: `Modules\Intercompany\Http\Controllers\RunController@cashFlow`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany`

#### Parametri di Route e Query String
- **Route Params**: `runId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Intercompany\Http\Requests\StatementsQueryRequest`
  - `authorize()`: `return Gate::allows('intercompany.view');`
  - **Regole**:
    - `standard`: `['nullable', Rule::in(['fer30', 'ifrs10', 'oic17'])]`
    - `statement`: `['nullable', Rule::in(['all', 'balance_sheet', 'income_statement', 'cash_flow'])]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($this->cashFlow->cashFlow($request->user(), $this->scope->run($runId)), 'Consolidated cash flow')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->cashFlow->cashFlow()`, `$this->scope->run()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/intercompany/runs/{runId}/elimination-ledger`

- **Route Name**: `intercompany.runs.elimination-ledger`
- **Action**: `Modules\Intercompany\Http\Controllers\RunController@eliminationLedger`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany`

#### Parametri di Route e Query String
- **Route Params**: `runId`
- **Query/Input Estratti**:
  - `type`
  - `entity_tenant_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($this->ledger->ledger($request->user(), $this->scope->run($runId), $request->query('type'), $request->query('entity_tenant_id')), 'Elimination ledger')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->ledger->ledger()`, `$this->scope->run()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/intercompany/runs/{runId}/manual-adjustments`

- **Route Name**: `intercompany.runs.manual-adjustments.index`
- **Action**: `Modules\Intercompany\Http\Controllers\RunController@manualAdjustments`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany`

#### Parametri di Route e Query String
- **Route Params**: `runId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Intercompany\Http\Resources\ManualAdjustmentResource`
  - `id`: `(string) $this->id`
  - `run_id`: `(string) $this->run_id`
  - `reference`: `$this->reference`
  - `reason`: `$this->reason`
  - `status`: `$this->status`
  - `amount`: `(string) $this->amount`
  - `lines`: `$this->lines`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->scope->run()`, `$this->scope->assertReadable()`, `$this->scope->groupOfRun()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/intercompany/runs/{runId}/manual-adjustments`

- **Route Name**: `intercompany.runs.manual-adjustments.store`
- **Action**: `Modules\Intercompany\Http\Controllers\RunController@storeManualAdjustment`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany`

#### Parametri di Route e Query String
- **Route Params**: `runId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Intercompany\Http\Requests\StoreManualAdjustmentRequest`
  - `authorize()`: `return Gate::allows('intercompany.manage');`
  - **Regole**:
    - `reference`: `['required', 'string', 'min:2', 'max:120']`
    - `reason`: `['required', 'string', 'min:10', 'max:500']`
    - `lines`: `['required', 'array', 'min:2', 'max:100']`
    - `lines.*.entity_tenant_id`: `['nullable', 'uuid']`
    - `lines.*.account_code`: `['required', 'string', 'max:40']`
    - `lines.*.account_name`: `['nullable', 'string', 'max:190']`
    - `lines.*.account_type`: `['required', Rule::in(['asset', 'wip', 'liability', 'equity', 'revenue', 'cogs', 'expense'])]`
    - `lines.*.debit`: `['nullable', 'numeric', 'min:0']`
    - `lines.*.credit`: `['nullable', 'numeric', 'min:0']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Intercompany\Http\Resources\ManualAdjustmentResource`
  - `id`: `(string) $this->id`
  - `run_id`: `(string) $this->run_id`
  - `reference`: `$this->reference`
  - `reason`: `$this->reason`
  - `status`: `$this->status`
  - `amount`: `(string) $this->amount`
  - `lines`: `$this->lines`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->manual->create()`, `$this->scope->run()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/intercompany/runs/{runId}/nci-schedule`

- **Route Name**: `intercompany.runs.nci`
- **Action**: `Modules\Intercompany\Http\Controllers\RunController@nci`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany`

#### Parametri di Route e Query String
- **Route Params**: `runId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($this->schedules->nci($request->user(), $this->scope->run($runId)), 'Non-controlling interests')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->schedules->nci()`, `$this->scope->run()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/intercompany/runs/{runId}/packages`

- **Route Name**: `intercompany.runs.packages.index`
- **Action**: `Modules\Intercompany\Http\Controllers\RunController@packages`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany`

#### Parametri di Route e Query String
- **Route Params**: `runId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Intercompany\Http\Resources\PackageResource`
  - `id`: `(string) $this->id`
  - `run_id`: `(string) $this->run_id`
  - `standard`: `$this->standard`
  - `checksum`: `$this->checksum`
  - `generated_at`: `$this->generated_at->toIso8601String()`
  - `sections`: `array_values(array_diff(array_keys($payload), ['meta']))`
  - `payload`: `$this->withPayload ? $payload : null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->scope->run()`, `$this->scope->assertReadable()`, `$this->scope->groupOfRun()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/intercompany/runs/{runId}/packages`

- **Route Name**: `intercompany.runs.packages.store`
- **Action**: `Modules\Intercompany\Http\Controllers\RunController@generatePackage`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany`

#### Parametri di Route e Query String
- **Route Params**: `runId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Intercompany\Http\Requests\StorePackageRequest`
  - `authorize()`: `return Gate::allows('intercompany.manage');`
  - **Regole**:
    - `standard`: `['required', Rule::in(['fer30', 'ifrs10', 'oic17'])]`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Intercompany\Http\Resources\PackageResource`
  - `id`: `(string) $this->id`
  - `run_id`: `(string) $this->run_id`
  - `standard`: `$this->standard`
  - `checksum`: `$this->checksum`
  - `generated_at`: `$this->generated_at->toIso8601String()`
  - `sections`: `array_values(array_diff(array_keys($payload), ['meta']))`
  - `payload`: `$this->withPayload ? $payload : null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->packages->generate()`, `$this->scope->run()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/intercompany/runs/{runId}/reopen`

- **Route Name**: `intercompany.runs.reopen`
- **Action**: `Modules\Intercompany\Http\Controllers\RunController@reopen`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany`

#### Parametri di Route e Query String
- **Route Params**: `runId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Intercompany\Http\Requests\ReopenRunRequest`
  - `authorize()`: `return Gate::allows('intercompany.manage');`
  - **Regole**:
    - `reason`: `['required', 'string', 'min:10', 'max:500']`
    - `expected_version`: `['required', 'integer', 'min:1']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($this->workflowPayload($request, $runId), 'Run reopened')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->scope->run()`, `$this->workflow->reopen()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/intercompany/runs/{runId}/shareholdings`

- **Route Name**: `intercompany.runs.shareholdings`
- **Action**: `Modules\Intercompany\Http\Controllers\RunController@shareholdings`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany`

#### Parametri di Route e Query String
- **Route Params**: `runId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($this->schedules->shareholdings($request->user(), $this->scope->run($runId)), 'Shareholdings')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->schedules->shareholdings()`, `$this->scope->run()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/intercompany/runs/{runId}/statements`

- **Route Name**: `intercompany.runs.statements`
- **Action**: `Modules\Intercompany\Http\Controllers\RunController@statements`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany`

#### Parametri di Route e Query String
- **Route Params**: `runId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Intercompany\Http\Requests\StatementsQueryRequest`
  - `authorize()`: `return Gate::allows('intercompany.view');`
  - **Regole**:
    - `standard`: `['nullable', Rule::in(['fer30', 'ifrs10', 'oic17'])]`
    - `statement`: `['nullable', Rule::in(['all', 'balance_sheet', 'income_statement', 'cash_flow'])]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($this->statements->statements($request->user(), $run, $standard, (string) ($request->validated('statement') ?? 'all')), 'Consolidated statements')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->scope->run()`, `$this->settings->forGroup()`, `$this->scope->groupOfRun()`, `$this->statements->statements()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/intercompany/runs/{runId}/workflow`

- **Route Name**: `intercompany.runs.workflow`
- **Action**: `Modules\Intercompany\Http\Controllers\RunController@workflow`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany`

#### Parametri di Route e Query String
- **Route Params**: `runId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($this->workflowPayload($request, $runId), 'Run workflow')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/intercompany/runs/{runId}/workflow/advance`

- **Route Name**: `intercompany.runs.advance`
- **Action**: `Modules\Intercompany\Http\Controllers\RunController@advance`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany`

#### Parametri di Route e Query String
- **Route Params**: `runId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Intercompany\Http\Requests\AdvanceRunRequest`
  - `authorize()`: `return Gate::allows('intercompany.manage');`
  - **Regole**:
    - `to`: `['required', Rule::in(['calculating', 'review', 'locked', 'posted', 'draft'])]`
    - `expected_version`: `['required', 'integer', 'min:1']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($this->workflowPayload($request, $runId), 'Run workflow updated')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->scope->run()`, `$this->workflow->advance()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/intercompany/transactions/{id}`

- **Route Name**: `intercompany.transactions.show`
- **Action**: `Modules\Intercompany\Http\Controllers\TransactionController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Intercompany\Http\Resources\SyncEventResource`
  - `id`: `(string) $this->id`
  - `transaction_id`: `$this->transaction_id`
  - `event`: `$this->event`
  - `message_key`: `$this->message_key`
  - `context`: `$this->context ?? []`
  - `amount`: `$this->amount === null ? null : (string) $this->amount`
  - `occurred_at`: `$this->occurred_at->toIso8601String()`
  - `user_id`: `$this->user_id`
- **JsonResource**: `Modules\Intercompany\Http\Resources\TransactionResource`
  - `id`: `(string) $this->id`
  - `pair_id`: `(string) $this->pair_id`
  - `group_id`: `(string) $this->group_id`
  - `document_type`: `$this->document_type`
  - `source_tenant_id`: `(string) $this->source_tenant_id`
  - `source_tenant_name`: `TenantNames::of((string) $this->source_tenant_id)`
  - `source_document_id`: `(string) $this->source_document_id`
  - `source_document_number`: `$this->source_document_number`
  - `mirror_tenant_id`: `(string) $this->mirror_tenant_id`
  - `mirror_tenant_name`: `TenantNames::of((string) $this->mirror_tenant_id)`
  - `mirror_document_id`: `$this->mirror_document_id`
  - `mirror_document_number`: `$this->mirror_document_number`
  - `mirror_status`: `$this->mirror_status`
  - `status`: `$this->status`
  - `currency`: `$this->currency`
  - `net_amount`: `(string) $this->net_amount`
  - `tax_amount`: `(string) $this->tax_amount`
  - `gross_amount`: `(string) $this->gross_amount`
  - `payment_status`: `$this->payment_status`
  - `synced_paid_amount`: `(string) $this->synced_paid_amount`
  - `paid_variance`: `(string) $this->paid_variance`
  - `document_date`: `$this->document_date->toDateString()`
  - `error_message`: `$this->error_message`
  - `version`: `(int) $this->version`
  - `idempotency_key`: `$this->idempotency_key`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/intercompany/transactions/{id}/confirm`

- **Route Name**: `intercompany.transactions.confirm`
- **Action**: `Modules\Intercompany\Http\Controllers\TransactionController@confirm`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `expected_version`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Intercompany\Http\Requests\VersionedRequest`
  - `authorize()`: `return Gate::allows('intercompany.manage');`
  - **Regole**:
    - `expected_version`: `['nullable', 'integer', 'min:1']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Intercompany\Http\Resources\TransactionResource`
  - `id`: `(string) $this->id`
  - `pair_id`: `(string) $this->pair_id`
  - `group_id`: `(string) $this->group_id`
  - `document_type`: `$this->document_type`
  - `source_tenant_id`: `(string) $this->source_tenant_id`
  - `source_tenant_name`: `TenantNames::of((string) $this->source_tenant_id)`
  - `source_document_id`: `(string) $this->source_document_id`
  - `source_document_number`: `$this->source_document_number`
  - `mirror_tenant_id`: `(string) $this->mirror_tenant_id`
  - `mirror_tenant_name`: `TenantNames::of((string) $this->mirror_tenant_id)`
  - `mirror_document_id`: `$this->mirror_document_id`
  - `mirror_document_number`: `$this->mirror_document_number`
  - `mirror_status`: `$this->mirror_status`
  - `status`: `$this->status`
  - `currency`: `$this->currency`
  - `net_amount`: `(string) $this->net_amount`
  - `tax_amount`: `(string) $this->tax_amount`
  - `gross_amount`: `(string) $this->gross_amount`
  - `payment_status`: `$this->payment_status`
  - `synced_paid_amount`: `(string) $this->synced_paid_amount`
  - `paid_variance`: `(string) $this->paid_variance`
  - `document_date`: `$this->document_date->toDateString()`
  - `error_message`: `$this->error_message`
  - `version`: `(int) $this->version`
  - `idempotency_key`: `$this->idempotency_key`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->mirror->confirm()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/intercompany/transactions/{id}/mirror`

- **Route Name**: `intercompany.transactions.mirror`
- **Action**: `Modules\Intercompany\Http\Controllers\TransactionController@mirror`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `expected_version`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Intercompany\Http\Requests\MirrorTransactionRequest`
  - `authorize()`: `return Gate::allows('intercompany.manage');`
  - **Regole**:
    - `mode`: `['nullable', Rule::in(['draft', 'confirmed'])]`
    - `expected_version`: `['nullable', 'integer', 'min:1']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Intercompany\Http\Resources\TransactionResource`
  - `id`: `(string) $this->id`
  - `pair_id`: `(string) $this->pair_id`
  - `group_id`: `(string) $this->group_id`
  - `document_type`: `$this->document_type`
  - `source_tenant_id`: `(string) $this->source_tenant_id`
  - `source_tenant_name`: `TenantNames::of((string) $this->source_tenant_id)`
  - `source_document_id`: `(string) $this->source_document_id`
  - `source_document_number`: `$this->source_document_number`
  - `mirror_tenant_id`: `(string) $this->mirror_tenant_id`
  - `mirror_tenant_name`: `TenantNames::of((string) $this->mirror_tenant_id)`
  - `mirror_document_id`: `$this->mirror_document_id`
  - `mirror_document_number`: `$this->mirror_document_number`
  - `mirror_status`: `$this->mirror_status`
  - `status`: `$this->status`
  - `currency`: `$this->currency`
  - `net_amount`: `(string) $this->net_amount`
  - `tax_amount`: `(string) $this->tax_amount`
  - `gross_amount`: `(string) $this->gross_amount`
  - `payment_status`: `$this->payment_status`
  - `synced_paid_amount`: `(string) $this->synced_paid_amount`
  - `paid_variance`: `(string) $this->paid_variance`
  - `document_date`: `$this->document_date->toDateString()`
  - `error_message`: `$this->error_message`
  - `version`: `(int) $this->version`
  - `idempotency_key`: `$this->idempotency_key`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->mirror->mirror()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/intercompany/transactions/{id}/reverse`

- **Route Name**: `intercompany.transactions.reverse`
- **Action**: `Modules\Intercompany\Http\Controllers\TransactionController@reverse`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `expected_version`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Intercompany\Http\Requests\ReverseTransactionRequest`
  - `authorize()`: `return Gate::allows('intercompany.manage');`
  - **Regole**:
    - `reason`: `['required', 'string', 'min:5', 'max:500']`
    - `expected_version`: `['nullable', 'integer', 'min:1']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Intercompany\Http\Resources\TransactionResource`
  - `id`: `(string) $this->id`
  - `pair_id`: `(string) $this->pair_id`
  - `group_id`: `(string) $this->group_id`
  - `document_type`: `$this->document_type`
  - `source_tenant_id`: `(string) $this->source_tenant_id`
  - `source_tenant_name`: `TenantNames::of((string) $this->source_tenant_id)`
  - `source_document_id`: `(string) $this->source_document_id`
  - `source_document_number`: `$this->source_document_number`
  - `mirror_tenant_id`: `(string) $this->mirror_tenant_id`
  - `mirror_tenant_name`: `TenantNames::of((string) $this->mirror_tenant_id)`
  - `mirror_document_id`: `$this->mirror_document_id`
  - `mirror_document_number`: `$this->mirror_document_number`
  - `mirror_status`: `$this->mirror_status`
  - `status`: `$this->status`
  - `currency`: `$this->currency`
  - `net_amount`: `(string) $this->net_amount`
  - `tax_amount`: `(string) $this->tax_amount`
  - `gross_amount`: `(string) $this->gross_amount`
  - `payment_status`: `$this->payment_status`
  - `synced_paid_amount`: `(string) $this->synced_paid_amount`
  - `paid_variance`: `(string) $this->paid_variance`
  - `document_date`: `$this->document_date->toDateString()`
  - `error_message`: `$this->error_message`
  - `version`: `(int) $this->version`
  - `idempotency_key`: `$this->idempotency_key`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->mirror->reverse()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/intercompany/transactions/{id}/sync-payment`

- **Route Name**: `intercompany.transactions.sync-payment`
- **Action**: `Modules\Intercompany\Http\Controllers\TransactionController@syncPayment`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:intercompany`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Intercompany\Http\Requests\VersionedRequest`
  - `authorize()`: `return Gate::allows('intercompany.manage');`
  - **Regole**:
    - `expected_version`: `['nullable', 'integer', 'min:1']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Intercompany\Http\Resources\TransactionResource`
  - `id`: `(string) $this->id`
  - `pair_id`: `(string) $this->pair_id`
  - `group_id`: `(string) $this->group_id`
  - `document_type`: `$this->document_type`
  - `source_tenant_id`: `(string) $this->source_tenant_id`
  - `source_tenant_name`: `TenantNames::of((string) $this->source_tenant_id)`
  - `source_document_id`: `(string) $this->source_document_id`
  - `source_document_number`: `$this->source_document_number`
  - `mirror_tenant_id`: `(string) $this->mirror_tenant_id`
  - `mirror_tenant_name`: `TenantNames::of((string) $this->mirror_tenant_id)`
  - `mirror_document_id`: `$this->mirror_document_id`
  - `mirror_document_number`: `$this->mirror_document_number`
  - `mirror_status`: `$this->mirror_status`
  - `status`: `$this->status`
  - `currency`: `$this->currency`
  - `net_amount`: `(string) $this->net_amount`
  - `tax_amount`: `(string) $this->tax_amount`
  - `gross_amount`: `(string) $this->gross_amount`
  - `payment_status`: `$this->payment_status`
  - `synced_paid_amount`: `(string) $this->synced_paid_amount`
  - `paid_variance`: `(string) $this->paid_variance`
  - `document_date`: `$this->document_date->toDateString()`
  - `error_message`: `$this->error_message`
  - `version`: `(int) $this->version`
  - `idempotency_key`: `$this->idempotency_key`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->payments->sync()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

