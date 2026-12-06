# Modulo: SALES BOUNDED CONTEXT

Totale endpoint: **47**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/sales-bounded-context/commissions` | `api.v1.sales-bounded-context.commissions.index` | `Modules\SalesBoundedContext\Http\Controllers\DdtCommissionPortalController@commissionsIndex` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context` |
| `POST` | `/api/v1/sales-bounded-context/commissions` | `api.v1.sales-bounded-context.commissions.store` | `Modules\SalesBoundedContext\Http\Controllers\DdtCommissionPortalController@commissionsStore` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context` |
| `GET|HEAD` | `/api/v1/sales-bounded-context/config` | `api.v1.sales-bounded-context.config` | `Modules\SalesBoundedContext\Http\Controllers\SalesBoundedContextConfigController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context` |
| `GET|HEAD` | `/api/v1/sales-bounded-context/cpq-configurations` | `api.v1.sales-bounded-context.cpq-configurations.index` | `Modules\SalesBoundedContext\Http\Controllers\MarketingTenderCpqController@cpqConfigsIndex` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context` |
| `POST` | `/api/v1/sales-bounded-context/cpq-configurations` | `api.v1.sales-bounded-context.cpq-configurations.store` | `Modules\SalesBoundedContext\Http\Controllers\MarketingTenderCpqController@cpqConfigsStore` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context` |
| `GET|HEAD` | `/api/v1/sales-bounded-context/ddt-invoices` | `api.v1.sales-bounded-context.ddt-invoices.index` | `Modules\SalesBoundedContext\Http\Controllers\DdtCommissionPortalController@ddtInvoicesIndex` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context` |
| `POST` | `/api/v1/sales-bounded-context/ddt-invoices` | `api.v1.sales-bounded-context.ddt-invoices.store` | `Modules\SalesBoundedContext\Http\Controllers\DdtCommissionPortalController@ddtInvoicesStore` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context` |
| `GET|HEAD` | `/api/v1/sales-bounded-context/dossiers` | `api.v1.sales-bounded-context.dossiers.index` | `Modules\SalesBoundedContext\Http\Controllers\Customer360DossierController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context` |
| `POST` | `/api/v1/sales-bounded-context/dossiers` | `api.v1.sales-bounded-context.dossiers.store` | `Modules\SalesBoundedContext\Http\Controllers\Customer360DossierController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context` |
| `GET|HEAD` | `/api/v1/sales-bounded-context/dossiers/{id}/summary` | `api.v1.sales-bounded-context.dossiers.summary` | `Modules\SalesBoundedContext\Http\Controllers\Customer360DossierController@summary` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context` |
| `GET|HEAD` | `/api/v1/sales-bounded-context/franchising-affiliates` | `api.v1.sales-bounded-context.franchising-affiliates.index` | `Modules\SalesBoundedContext\Http\Controllers\FranchiseSurveyWelfareController@affiliatesIndex` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context` |
| `POST` | `/api/v1/sales-bounded-context/franchising-affiliates` | `api.v1.sales-bounded-context.franchising-affiliates.store` | `Modules\SalesBoundedContext\Http\Controllers\FranchiseSurveyWelfareController@affiliatesStore` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context` |
| `GET|HEAD` | `/api/v1/sales-bounded-context/gdo-rebates` | `api.v1.sales-bounded-context.gdo-rebates.index` | `Modules\SalesBoundedContext\Http\Controllers\RebateReturnVanController@rebatesIndex` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context` |
| `POST` | `/api/v1/sales-bounded-context/gdo-rebates` | `api.v1.sales-bounded-context.gdo-rebates.store` | `Modules\SalesBoundedContext\Http\Controllers\RebateReturnVanController@rebatesStore` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context` |
| `POST` | `/api/v1/sales-bounded-context/gdo-rebates/{id}/settle-credit-note` | `api.v1.sales-bounded-context.gdo-rebates.settle-credit-note` | `Modules\SalesBoundedContext\Http\Controllers\RebateReturnVanController@rebatesSettleCreditNote` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context` |
| `GET|HEAD` | `/api/v1/sales-bounded-context/leads` | `api.v1.sales-bounded-context.leads.index` | `Modules\SalesBoundedContext\Http\Controllers\LeadPipelineController@leadsIndex` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context` |
| `POST` | `/api/v1/sales-bounded-context/leads` | `api.v1.sales-bounded-context.leads.store` | `Modules\SalesBoundedContext\Http\Controllers\LeadPipelineController@leadsStore` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context` |
| `GET|HEAD` | `/api/v1/sales-bounded-context/marketing-campaigns` | `api.v1.sales-bounded-context.marketing-campaigns.index` | `Modules\SalesBoundedContext\Http\Controllers\MarketingTenderCpqController@campaignsIndex` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context` |
| `POST` | `/api/v1/sales-bounded-context/marketing-campaigns` | `api.v1.sales-bounded-context.marketing-campaigns.store` | `Modules\SalesBoundedContext\Http\Controllers\MarketingTenderCpqController@campaignsStore` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context` |
| `GET|HEAD` | `/api/v1/sales-bounded-context/opportunities` | `api.v1.sales-bounded-context.opportunities.index` | `Modules\SalesBoundedContext\Http\Controllers\LeadPipelineController@opportunitiesIndex` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context` |
| `POST` | `/api/v1/sales-bounded-context/opportunities` | `api.v1.sales-bounded-context.opportunities.store` | `Modules\SalesBoundedContext\Http\Controllers\LeadPipelineController@opportunitiesStore` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context` |
| `GET|HEAD` | `/api/v1/sales-bounded-context/orders` | `api.v1.sales-bounded-context.orders.index` | `Modules\SalesBoundedContext\Http\Controllers\CpqQuoteAndOrderController@ordersIndex` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context` |
| `POST` | `/api/v1/sales-bounded-context/orders` | `api.v1.sales-bounded-context.orders.store` | `Modules\SalesBoundedContext\Http\Controllers\CpqQuoteAndOrderController@ordersStore` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context` |
| `GET|HEAD` | `/api/v1/sales-bounded-context/overview` | `api.v1.sales-bounded-context.overview` | `Modules\SalesBoundedContext\Http\Controllers\SalesBoundedContextConfigController@overview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context` |
| `GET|HEAD` | `/api/v1/sales-bounded-context/portal-transactions` | `api.v1.sales-bounded-context.portal-transactions.index` | `Modules\SalesBoundedContext\Http\Controllers\DdtCommissionPortalController@portalIndex` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context` |
| `POST` | `/api/v1/sales-bounded-context/portal-transactions` | `api.v1.sales-bounded-context.portal-transactions.store` | `Modules\SalesBoundedContext\Http\Controllers\DdtCommissionPortalController@portalStore` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context` |
| `GET|HEAD` | `/api/v1/sales-bounded-context/pricing-guardrails` | `api.v1.sales-bounded-context.pricing-guardrails.index` | `Modules\SalesBoundedContext\Http\Controllers\PricingAndSubscriptionController@pricingIndex` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context` |
| `POST` | `/api/v1/sales-bounded-context/pricing-guardrails` | `api.v1.sales-bounded-context.pricing-guardrails.store` | `Modules\SalesBoundedContext\Http\Controllers\PricingAndSubscriptionController@pricingStore` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context` |
| `POST` | `/api/v1/sales-bounded-context/pricing-guardrails/{id}/approve-override` | `api.v1.sales-bounded-context.pricing-guardrails.approve-override` | `Modules\SalesBoundedContext\Http\Controllers\PricingAndSubscriptionController@pricingApproveOverride` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context` |
| `GET|HEAD` | `/api/v1/sales-bounded-context/quotes` | `api.v1.sales-bounded-context.quotes.index` | `Modules\SalesBoundedContext\Http\Controllers\CpqQuoteAndOrderController@quotesIndex` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context` |
| `POST` | `/api/v1/sales-bounded-context/quotes` | `api.v1.sales-bounded-context.quotes.store` | `Modules\SalesBoundedContext\Http\Controllers\CpqQuoteAndOrderController@quotesStore` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context` |
| `POST` | `/api/v1/sales-bounded-context/quotes/{id}/convert-to-order` | `api.v1.sales-bounded-context.quotes.convert-to-order` | `Modules\SalesBoundedContext\Http\Controllers\CpqQuoteAndOrderController@quotesConvertToOrder` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context` |
| `POST` | `/api/v1/sales-bounded-context/quotes/{id}/sign` | `api.v1.sales-bounded-context.quotes.sign` | `Modules\SalesBoundedContext\Http\Controllers\CpqQuoteAndOrderController@quotesSign` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context` |
| `GET|HEAD` | `/api/v1/sales-bounded-context/reverse-returns` | `api.v1.sales-bounded-context.reverse-returns.index` | `Modules\SalesBoundedContext\Http\Controllers\RebateReturnVanController@returnsIndex` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context` |
| `POST` | `/api/v1/sales-bounded-context/reverse-returns` | `api.v1.sales-bounded-context.reverse-returns.store` | `Modules\SalesBoundedContext\Http\Controllers\RebateReturnVanController@returnsStore` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context` |
| `GET|HEAD` | `/api/v1/sales-bounded-context/subscriptions` | `api.v1.sales-bounded-context.subscriptions.index` | `Modules\SalesBoundedContext\Http\Controllers\PricingAndSubscriptionController@subscriptionsIndex` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context` |
| `POST` | `/api/v1/sales-bounded-context/subscriptions` | `api.v1.sales-bounded-context.subscriptions.store` | `Modules\SalesBoundedContext\Http\Controllers\PricingAndSubscriptionController@subscriptionsStore` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context` |
| `POST` | `/api/v1/sales-bounded-context/subscriptions/{id}/transition` | `api.v1.sales-bounded-context.subscriptions.transition` | `Modules\SalesBoundedContext\Http\Controllers\PricingAndSubscriptionController@subscriptionsTransition` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context` |
| `GET|HEAD` | `/api/v1/sales-bounded-context/surveys` | `api.v1.sales-bounded-context.surveys.index` | `Modules\SalesBoundedContext\Http\Controllers\FranchiseSurveyWelfareController@surveysIndex` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context` |
| `POST` | `/api/v1/sales-bounded-context/surveys` | `api.v1.sales-bounded-context.surveys.store` | `Modules\SalesBoundedContext\Http\Controllers\FranchiseSurveyWelfareController@surveysStore` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context` |
| `GET|HEAD` | `/api/v1/sales-bounded-context/tenders` | `api.v1.sales-bounded-context.tenders.index` | `Modules\SalesBoundedContext\Http\Controllers\MarketingTenderCpqController@tendersIndex` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context` |
| `POST` | `/api/v1/sales-bounded-context/tenders` | `api.v1.sales-bounded-context.tenders.store` | `Modules\SalesBoundedContext\Http\Controllers\MarketingTenderCpqController@tendersStore` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context` |
| `POST` | `/api/v1/sales-bounded-context/tenders/{id}/convert-contract` | `api.v1.sales-bounded-context.tenders.convert-contract` | `Modules\SalesBoundedContext\Http\Controllers\MarketingTenderCpqController@tendersConvertContract` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context` |
| `GET|HEAD` | `/api/v1/sales-bounded-context/van-routes` | `api.v1.sales-bounded-context.van-routes.index` | `Modules\SalesBoundedContext\Http\Controllers\RebateReturnVanController@vanRoutesIndex` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context` |
| `POST` | `/api/v1/sales-bounded-context/van-routes` | `api.v1.sales-bounded-context.van-routes.store` | `Modules\SalesBoundedContext\Http\Controllers\RebateReturnVanController@vanRoutesStore` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context` |
| `GET|HEAD` | `/api/v1/sales-bounded-context/welfare-conventions` | `api.v1.sales-bounded-context.welfare-conventions.index` | `Modules\SalesBoundedContext\Http\Controllers\FranchiseSurveyWelfareController@welfareIndex` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context` |
| `POST` | `/api/v1/sales-bounded-context/welfare-conventions` | `api.v1.sales-bounded-context.welfare-conventions.store` | `Modules\SalesBoundedContext\Http\Controllers\FranchiseSurveyWelfareController@welfareStore` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/sales-bounded-context/commissions`

- **Route Name**: `api.v1.sales-bounded-context.commissions.index`
- **Action**: `Modules\SalesBoundedContext\Http\Controllers\DdtCommissionPortalController@commissionsIndex`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\SalesBoundedContext\Http\Resources\SbcRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', SbcCommissionStatement::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sales-bounded-context/commissions`

- **Route Name**: `api.v1.sales-bounded-context.commissions.store`
- **Action**: `Modules\SalesBoundedContext\Http\Controllers\DdtCommissionPortalController@commissionsStore`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SalesBoundedContext\Http\Requests\CalculateCommissionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `statement_number`: `['nullable', 'string', 'max:40']`
    - `agent_name`: `['required', 'string', 'max:160']`
    - `agent_jurisdiction`: `['required', Rule::in(['IT', 'CH'])]`
    - `accrual_basis`: `['required', Rule::in(CommissionAccrualBasis::values())]`
    - `period_label`: `['nullable', 'string', 'max:24']`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `commissionable_base`: `['required', 'numeric', 'min:0']`
    - `tier_rules`: `['nullable', 'array']`
    - `split_override_pct`: `['nullable', 'numeric', 'min:0', 'max:100']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\SalesBoundedContext\Http\Resources\SbcRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', SbcCommissionStatement::class`
- **Service / Action Calls**: `$this->commissionHandler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sales-bounded-context/config`

- **Route Name**: `api.v1.sales-bounded-context.config`
- **Action**: `Modules\SalesBoundedContext\Http\Controllers\SalesBoundedContextConfigController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => ['ui_copy' => is_array($ui) ? $ui : [], 'presets' => is_array($presets) ? $presets : [], 'hierarchy_roles' => $this->mapOptions(CustomerHierarchyRole::values(), is_array($statuses) ? $statuses : []), 'insolvency_statuses' => $this->mapOptions(InsolvencyRiskStatus::values(), is_array($statuses) ? $statuses : []), 'lead_stages' => $this->mapOptions(LeadLifecycleStage::values(), is_array($statuses) ? $statuses : []), 'forecast_categories' => $this->mapOptions(ForecastCategory::values(), is_array($statuses) ? $statuses : [])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', SbcCustomerDossier::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sales-bounded-context/cpq-configurations`

- **Route Name**: `api.v1.sales-bounded-context.cpq-configurations.index`
- **Action**: `Modules\SalesBoundedContext\Http\Controllers\MarketingTenderCpqController@cpqConfigsIndex`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\SalesBoundedContext\Http\Resources\SbcRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', SbcCpqConfiguration::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sales-bounded-context/cpq-configurations`

- **Route Name**: `api.v1.sales-bounded-context.cpq-configurations.store`
- **Action**: `Modules\SalesBoundedContext\Http\Controllers\MarketingTenderCpqController@cpqConfigsStore`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SalesBoundedContext\Http\Requests\ConfigureTechnicalCpqBomRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `dossier_id`: `['nullable', 'uuid']`
    - `quote_id`: `['nullable', 'uuid']`
    - `configuration_code`: `['nullable', 'string', 'max:40']`
    - `product_family`: `['required', 'string', 'max:120']`
    - `selected_options`: `['nullable', 'array']`
    - `super_bom_items`: `['nullable', 'array']`
    - `routing_operations`: `['nullable', 'array']`
    - `discount_pct`: `['nullable', 'numeric', 'min:0', 'max:50']`
    - `currency`: `['nullable', 'string', 'size:3']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\SalesBoundedContext\Http\Resources\SbcRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', SbcCpqConfiguration::class`
- **Service / Action Calls**: `$this->cpqBomHandler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sales-bounded-context/ddt-invoices`

- **Route Name**: `api.v1.sales-bounded-context.ddt-invoices.index`
- **Action**: `Modules\SalesBoundedContext\Http\Controllers\DdtCommissionPortalController@ddtInvoicesIndex`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\SalesBoundedContext\Http\Resources\SbcRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', SbcDdtInvoice::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sales-bounded-context/ddt-invoices`

- **Route Name**: `api.v1.sales-bounded-context.ddt-invoices.store`
- **Action**: `Modules\SalesBoundedContext\Http\Controllers\DdtCommissionPortalController@ddtInvoicesStore`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SalesBoundedContext\Http\Requests\IssueDdtInvoiceRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `dossier_id`: `['nullable', 'uuid']`
    - `sales_order_id`: `['nullable', 'uuid']`
    - `related_document_id`: `['nullable', 'uuid']`
    - `document_kind`: `['required', Rule::in(['ddt_it', 'lieferschein_ch', 'immediate_invoice', 'deferred_summary_invoice', 'credit_note', 'debit_note'])]`
    - `document_number`: `['nullable', 'string', 'max:40']`
    - `grouped_ddt_numbers`: `['nullable', 'array']`
    - `grouped_ddt_numbers.*`: `['string', 'max:40']`
    - `is_drop_shipping`: `['nullable', 'boolean']`
    - `drop_ship_supplier_name`: `['nullable', 'string', 'max:160']`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `total_net`: `['nullable', 'numeric', 'min:0']`
    - `total_tax`: `['nullable', 'numeric', 'min:0']`
    - `tax_rate`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `issue_date`: `['nullable', 'date']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\SalesBoundedContext\Http\Resources\SbcRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', SbcDdtInvoice::class`
- **Service / Action Calls**: `$this->ddtInvoiceHandler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sales-bounded-context/dossiers`

- **Route Name**: `api.v1.sales-bounded-context.dossiers.index`
- **Action**: `Modules\SalesBoundedContext\Http\Controllers\Customer360DossierController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\SalesBoundedContext\Http\Resources\SbcRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', SbcCustomerDossier::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sales-bounded-context/dossiers`

- **Route Name**: `api.v1.sales-bounded-context.dossiers.store`
- **Action**: `Modules\SalesBoundedContext\Http\Controllers\Customer360DossierController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SalesBoundedContext\Http\Requests\UpsertCustomerDossierRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `parent_dossier_id`: `['nullable', 'uuid']`
    - `contact_id`: `['nullable', 'uuid']`
    - `customer_code`: `['nullable', 'string', 'max:40']`
    - `company_name`: `['required', 'string', 'max:180']`
    - `hierarchy_role`: `['nullable', Rule::in(CustomerHierarchyRole::values())]`
    - `country`: `['required', 'string', 'size:2']`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `uid_number`: `['nullable', 'string', 'max:32']`
    - `vat_number`: `['nullable', 'string', 'max:32']`
    - `fiscal_code`: `['nullable', 'string', 'max:32']`
    - `sdi_code`: `['nullable', 'string', 'max:16']`
    - `pec_email`: `['nullable', 'email', 'max:180']`
    - `qr_iban`: `['nullable', 'string', 'max:34']`
    - `addresses`: `['nullable', 'array']`
    - `contacts`: `['nullable', 'array']`
    - `credit_limit`: `['nullable', 'numeric', 'min:0']`
    - `current_exposure`: `['nullable', 'numeric', 'min:0']`
    - `overdue_balance`: `['nullable', 'numeric', 'min:0']`
    - `insolvency_status`: `['nullable', Rule::in(InsolvencyRiskStatus::values())]`
    - `risk_score`: `['nullable', 'integer', 'min:0', 'max:100']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\SalesBoundedContext\Http\Resources\SbcRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', SbcCustomerDossier::class`
- **Service / Action Calls**: `$this->upsertHandler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sales-bounded-context/dossiers/{id}/summary`

- **Route Name**: `api.v1.sales-bounded-context.dossiers.summary`
- **Action**: `Modules\SalesBoundedContext\Http\Controllers\Customer360DossierController@summary`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->summaryHandler->handle(new GetCustomer360SummaryQuery($this->tenantId(), $id))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $dossier`
- **Service / Action Calls**: `$this->summaryHandler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sales-bounded-context/franchising-affiliates`

- **Route Name**: `api.v1.sales-bounded-context.franchising-affiliates.index`
- **Action**: `Modules\SalesBoundedContext\Http\Controllers\FranchiseSurveyWelfareController@affiliatesIndex`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\SalesBoundedContext\Http\Resources\SbcRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', SbcFranchisingAffiliate::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sales-bounded-context/franchising-affiliates`

- **Route Name**: `api.v1.sales-bounded-context.franchising-affiliates.store`
- **Action**: `Modules\SalesBoundedContext\Http\Controllers\FranchiseSurveyWelfareController@affiliatesStore`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SalesBoundedContext\Http\Requests\CalculateFranchisingRoyaltyRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `dossier_id`: `['nullable', 'uuid']`
    - `affiliate_code`: `['nullable', 'string', 'max:40']`
    - `franchisor_brand`: `['nullable', 'string', 'max:120']`
    - `store_name`: `['required', 'string', 'max:160']`
    - `country`: `['nullable', 'string', 'size:2']`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `sell_out_turnover`: `['required', 'numeric', 'min:0']`
    - `royalty_rate_pct`: `['nullable', 'numeric', 'min:0', 'max:30']`
    - `marketing_fund_rate_pct`: `['nullable', 'numeric', 'min:0', 'max:15']`
    - `pushed_price_list_version`: `['nullable', 'string', 'max:40']`
    - `network_avg_turnover`: `['nullable', 'numeric', 'min:1']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\SalesBoundedContext\Http\Resources\SbcRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', SbcFranchisingAffiliate::class`
- **Service / Action Calls**: `$this->franchisingHandler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sales-bounded-context/gdo-rebates`

- **Route Name**: `api.v1.sales-bounded-context.gdo-rebates.index`
- **Action**: `Modules\SalesBoundedContext\Http\Controllers\RebateReturnVanController@rebatesIndex`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\SalesBoundedContext\Http\Resources\SbcRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', SbcGdoRebateAgreement::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sales-bounded-context/gdo-rebates`

- **Route Name**: `api.v1.sales-bounded-context.gdo-rebates.store`
- **Action**: `Modules\SalesBoundedContext\Http\Controllers\RebateReturnVanController@rebatesStore`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SalesBoundedContext\Http\Requests\StoreGdoRebateAgreementRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `dossier_id`: `['nullable', 'uuid']`
    - `agreement_code`: `['nullable', 'string', 'max:40']`
    - `gdo_chain_name`: `['required', 'string', 'max:160']`
    - `contract_year`: `['nullable', 'integer', 'min:2020', 'max:2099']`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `tier_brackets`: `['nullable', 'array']`
    - `sell_in_volume_amount`: `['required', 'numeric', 'min:0']`
    - `sell_out_promo_contribution`: `['nullable', 'numeric', 'min:0']`
    - `accrued_months_count`: `['nullable', 'integer', 'min:1', 'max:12']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\SalesBoundedContext\Http\Resources\SbcRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', SbcGdoRebateAgreement::class`
- **Service / Action Calls**: `$this->rebateHandler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/sales-bounded-context/gdo-rebates/{id}/settle-credit-note`

- **Route Name**: `api.v1.sales-bounded-context.gdo-rebates.settle-credit-note`
- **Action**: `Modules\SalesBoundedContext\Http\Controllers\RebateReturnVanController@rebatesSettleCreditNote`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\SalesBoundedContext\Http\Resources\SbcRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $agreement`
- **Service / Action Calls**: `$this->rebateHandler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sales-bounded-context/leads`

- **Route Name**: `api.v1.sales-bounded-context.leads.index`
- **Action**: `Modules\SalesBoundedContext\Http\Controllers\LeadPipelineController@leadsIndex`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\SalesBoundedContext\Http\Resources\SbcRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', SbcOmnichannelLead::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sales-bounded-context/leads`

- **Route Name**: `api.v1.sales-bounded-context.leads.store`
- **Action**: `Modules\SalesBoundedContext\Http\Controllers\LeadPipelineController@leadsStore`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SalesBoundedContext\Http\Requests\CaptureLeadRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `lead_code`: `['nullable', 'string', 'max:40']`
    - `source_channel`: `['nullable', 'string', 'max:64']`
    - `full_name`: `['required', 'string', 'max:160']`
    - `company_name`: `['nullable', 'string', 'max:180']`
    - `email`: `['nullable', 'email', 'max:180']`
    - `phone`: `['nullable', 'string', 'max:48']`
    - `country`: `['nullable', 'string', 'size:2']`
    - `fiscal_identifier`: `['nullable', 'string', 'max:40']`
    - `demographic_score`: `['nullable', 'integer', 'min:0', 'max:100']`
    - `behavioral_score`: `['nullable', 'integer', 'min:0', 'max:100']`
    - `firmographic_score`: `['nullable', 'integer', 'min:0', 'max:100']`
    - `lifecycle_stage`: `['nullable', Rule::in(LeadLifecycleStage::values())]`
    - `assigned_rep_name`: `['nullable', 'string', 'max:120']`
    - `assigned_territory`: `['nullable', 'string', 'max:80']`
    - `utm_metadata`: `['nullable', 'array']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\SalesBoundedContext\Http\Resources\SbcRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', SbcOmnichannelLead::class`
- **Service / Action Calls**: `$this->leadHandler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sales-bounded-context/marketing-campaigns`

- **Route Name**: `api.v1.sales-bounded-context.marketing-campaigns.index`
- **Action**: `Modules\SalesBoundedContext\Http\Controllers\MarketingTenderCpqController@campaignsIndex`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\SalesBoundedContext\Http\Resources\SbcRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', SbcMarketingCampaign::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sales-bounded-context/marketing-campaigns`

- **Route Name**: `api.v1.sales-bounded-context.marketing-campaigns.store`
- **Action**: `Modules\SalesBoundedContext\Http\Controllers\MarketingTenderCpqController@campaignsStore`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SalesBoundedContext\Http\Requests\ExecuteMarketingCampaignRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `dossier_id`: `['nullable', 'uuid']`
    - `campaign_code`: `['nullable', 'string', 'max:40']`
    - `name`: `['required', 'string', 'max:180']`
    - `channel`: `['nullable', 'string', 'in:dem_email,sms,whatsapp,omnichannel']`
    - `rfm_recency_score`: `['nullable', 'integer', 'min:1', 'max:5']`
    - `rfm_frequency_score`: `['nullable', 'integer', 'min:1', 'max:5']`
    - `rfm_monetary_score`: `['nullable', 'integer', 'min:1', 'max:5']`
    - `rfm_segment`: `['nullable', Rule::in(RfmSegmentCode::values())]`
    - `journey_definition`: `['nullable', 'array']`
    - `exclude_insolvent_overdue`: `['nullable', 'boolean']`
    - `gdpr_nlpd_lcsl_consent_verified`: `['nullable', 'boolean']`
    - `target_audience_count`: `['nullable', 'integer', 'min:1']`
    - `opted_out_suppressed_count`: `['nullable', 'integer', 'min:0']`
    - `campaign_cost`: `['nullable', 'numeric', 'min:0']`
    - `attributed_revenue`: `['nullable', 'numeric', 'min:0']`
    - `currency`: `['nullable', 'string', 'size:3']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\SalesBoundedContext\Http\Resources\SbcRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', SbcMarketingCampaign::class`
- **Service / Action Calls**: `$this->marketingHandler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sales-bounded-context/opportunities`

- **Route Name**: `api.v1.sales-bounded-context.opportunities.index`
- **Action**: `Modules\SalesBoundedContext\Http\Controllers\LeadPipelineController@opportunitiesIndex`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\SalesBoundedContext\Http\Resources\SbcRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', SbcOpportunityForecast::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sales-bounded-context/opportunities`

- **Route Name**: `api.v1.sales-bounded-context.opportunities.store`
- **Action**: `Modules\SalesBoundedContext\Http\Controllers\LeadPipelineController@opportunitiesStore`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SalesBoundedContext\Http\Requests\StoreOpportunityForecastRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `dossier_id`: `['nullable', 'uuid']`
    - `lead_id`: `['nullable', 'uuid']`
    - `opportunity_code`: `['nullable', 'string', 'max:40']`
    - `title`: `['required', 'string', 'max:180']`
    - `kanban_stage`: `['required', 'string', 'max:40']`
    - `win_probability_pct`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `gross_amount`: `['required', 'numeric', 'min:0']`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `forecast_category`: `['nullable', Rule::in(ForecastCategory::values())]`
    - `sales_quota_target`: `['nullable', 'numeric', 'min:0']`
    - `owner_name`: `['nullable', 'string', 'max:120']`
    - `expected_close_date`: `['nullable', 'date']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\SalesBoundedContext\Http\Resources\SbcRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', SbcOpportunityForecast::class`
- **Service / Action Calls**: `$this->opportunityHandler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sales-bounded-context/orders`

- **Route Name**: `api.v1.sales-bounded-context.orders.index`
- **Action**: `Modules\SalesBoundedContext\Http\Controllers\CpqQuoteAndOrderController@ordersIndex`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\SalesBoundedContext\Http\Resources\SbcRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', SbcFrameworkOrder::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sales-bounded-context/orders`

- **Route Name**: `api.v1.sales-bounded-context.orders.store`
- **Action**: `Modules\SalesBoundedContext\Http\Controllers\CpqQuoteAndOrderController@ordersStore`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SalesBoundedContext\Http\Requests\StoreFrameworkOrderRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `order_kind`: `['required', Rule::in(['framework_agreement', 'sales_order'])]`
    - `framework_order_id`: `['nullable', 'uuid']`
    - `dossier_id`: `['nullable', 'uuid']`
    - `quote_id`: `['nullable', 'uuid']`
    - `order_number`: `['nullable', 'string', 'max:40']`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `ceiling_amount`: `['nullable', 'numeric', 'min:0']`
    - `valid_from`: `['nullable', 'date']`
    - `valid_to`: `['nullable', 'date']`
    - `atp_qty`: `['nullable', 'numeric', 'min:0']`
    - `ctp_qty`: `['nullable', 'numeric', 'min:0']`
    - `requested_qty`: `['nullable', 'numeric', 'min:0']`
    - `shipped_qty`: `['nullable', 'numeric', 'min:0']`
    - `total_amount`: `['nullable', 'numeric', 'min:0']`
    - `lines`: `['nullable', 'array']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\SalesBoundedContext\Http\Resources\SbcRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', SbcFrameworkOrder::class`
- **Service / Action Calls**: `$this->orderHandler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sales-bounded-context/overview`

- **Route Name**: `api.v1.sales-bounded-context.overview`
- **Action**: `Modules\SalesBoundedContext\Http\Controllers\SalesBoundedContextConfigController@overview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $this->overviewHandler->handle(new GetOmnichannelPipelineOverviewQuery($this->tenantId()))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', SbcCustomerDossier::class`
- **Service / Action Calls**: `$this->overviewHandler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sales-bounded-context/portal-transactions`

- **Route Name**: `api.v1.sales-bounded-context.portal-transactions.index`
- **Action**: `Modules\SalesBoundedContext\Http\Controllers\DdtCommissionPortalController@portalIndex`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\SalesBoundedContext\Http\Resources\SbcRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', SbcPortalTransaction::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sales-bounded-context/portal-transactions`

- **Route Name**: `api.v1.sales-bounded-context.portal-transactions.store`
- **Action**: `Modules\SalesBoundedContext\Http\Controllers\DdtCommissionPortalController@portalStore`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SalesBoundedContext\Http\Requests\PortalSelfServiceActionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `dossier_id`: `['nullable', 'uuid']`
    - `ddt_invoice_id`: `['nullable', 'uuid']`
    - `transaction_code`: `['nullable', 'string', 'max:40']`
    - `transaction_type`: `['required', Rule::in(['online_payment', 'qr_bill_download', 'support_ticket'])]`
    - `payment_provider`: `['nullable', Rule::in(PortalPaymentProvider::values())]`
    - `amount`: `['nullable', 'numeric', 'min:0']`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `support_subject`: `['nullable', 'string', 'max:180']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\SalesBoundedContext\Http\Resources\SbcRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', SbcPortalTransaction::class`
- **Service / Action Calls**: `$this->portalHandler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sales-bounded-context/pricing-guardrails`

- **Route Name**: `api.v1.sales-bounded-context.pricing-guardrails.index`
- **Action**: `Modules\SalesBoundedContext\Http\Controllers\PricingAndSubscriptionController@pricingIndex`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\SalesBoundedContext\Http\Resources\SbcRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', SbcPricingGuardrail::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sales-bounded-context/pricing-guardrails`

- **Route Name**: `api.v1.sales-bounded-context.pricing-guardrails.store`
- **Action**: `Modules\SalesBoundedContext\Http\Controllers\PricingAndSubscriptionController@pricingStore`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SalesBoundedContext\Http\Requests\EvaluatePricingGuardrailRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `rule_code`: `['nullable', 'string', 'max:40']`
    - `name`: `['required', 'string', 'max:160']`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `customer_segment`: `['nullable', 'string', 'max:64']`
    - `base_unit_price`: `['required', 'numeric', 'min:0']`
    - `unit_cost`: `['required', 'numeric', 'min:0']`
    - `cascading_discounts`: `['nullable', 'array']`
    - `cascading_discounts.*`: `['numeric', 'min:0', 'max:100']`
    - `tier_breaks`: `['nullable', 'array']`
    - `promo_code`: `['nullable', 'string', 'max:40']`
    - `promo_discount_pct`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `min_margin_pct`: `['nullable', 'numeric', 'min:0', 'max:100']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\SalesBoundedContext\Http\Resources\SbcRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', SbcPricingGuardrail::class`
- **Service / Action Calls**: `$this->pricingHandler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/sales-bounded-context/pricing-guardrails/{id}/approve-override`

- **Route Name**: `api.v1.sales-bounded-context.pricing-guardrails.approve-override`
- **Action**: `Modules\SalesBoundedContext\Http\Controllers\PricingAndSubscriptionController@pricingApproveOverride`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `reason` (default: `'Approved'`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\SalesBoundedContext\Http\Resources\SbcRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'approveMarginOverride', $rule`
- **Service / Action Calls**: `$this->pricingHandler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sales-bounded-context/quotes`

- **Route Name**: `api.v1.sales-bounded-context.quotes.index`
- **Action**: `Modules\SalesBoundedContext\Http\Controllers\CpqQuoteAndOrderController@quotesIndex`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\SalesBoundedContext\Http\Resources\SbcRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', SbcCpqQuote::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sales-bounded-context/quotes`

- **Route Name**: `api.v1.sales-bounded-context.quotes.store`
- **Action**: `Modules\SalesBoundedContext\Http\Controllers\CpqQuoteAndOrderController@quotesStore`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SalesBoundedContext\Http\Requests\StoreCpqQuoteRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `dossier_id`: `['nullable', 'uuid']`
    - `opportunity_id`: `['nullable', 'uuid']`
    - `quote_number`: `['nullable', 'string', 'max:40']`
    - `title`: `['required', 'string', 'max:180']`
    - `valid_until`: `['nullable', 'date']`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `payment_terms_code`: `['nullable', 'string', 'max:40']`
    - `signature_standard`: `['nullable', Rule::in(ElectronicSignatureStandard::values())]`
    - `lines`: `['required', 'array', 'min:1']`
    - `lines.*.description`: `['required', 'string', 'max:200']`
    - `lines.*.quantity`: `['required', 'numeric', 'min:0.001']`
    - `lines.*.unit_price`: `['required', 'numeric', 'min:0']`
    - `lines.*.discount_pct`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `lines.*.tax_rate`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `lines.*.is_optional`: `['nullable', 'boolean']`
    - `lines.*.is_selected`: `['nullable', 'boolean']`
    - `lines.*.is_bundle`: `['nullable', 'boolean']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\SalesBoundedContext\Http\Resources\SbcRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', SbcCpqQuote::class`
- **Service / Action Calls**: `$this->quoteHandler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/sales-bounded-context/quotes/{id}/convert-to-order`

- **Route Name**: `api.v1.sales-bounded-context.quotes.convert-to-order`
- **Action**: `Modules\SalesBoundedContext\Http\Controllers\CpqQuoteAndOrderController@quotesConvertToOrder`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\SalesBoundedContext\Http\Resources\SbcRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $quote`
- **Service / Action Calls**: `$this->quoteHandler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sales-bounded-context/quotes/{id}/sign`

- **Route Name**: `api.v1.sales-bounded-context.quotes.sign`
- **Action**: `Modules\SalesBoundedContext\Http\Controllers\CpqQuoteAndOrderController@quotesSign`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SalesBoundedContext\Http\Requests\SignCpqQuoteRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `signature_standard`: `['nullable', Rule::in(ElectronicSignatureStandard::values())]`
    - `signer_name`: `['required', 'string', 'max:120']`
    - `signer_email`: `['required', 'email', 'max:180']`
    - `certificate_serial`: `['nullable', 'string', 'max:80']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SalesBoundedContext\Http\Resources\SbcRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $quote`
- **Service / Action Calls**: `$this->quoteHandler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sales-bounded-context/reverse-returns`

- **Route Name**: `api.v1.sales-bounded-context.reverse-returns.index`
- **Action**: `Modules\SalesBoundedContext\Http\Controllers\RebateReturnVanController@returnsIndex`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\SalesBoundedContext\Http\Resources\SbcRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', SbcReverseLogisticsReturn::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sales-bounded-context/reverse-returns`

- **Route Name**: `api.v1.sales-bounded-context.reverse-returns.store`
- **Action**: `Modules\SalesBoundedContext\Http\Controllers\RebateReturnVanController@returnsStore`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SalesBoundedContext\Http\Requests\ProcessReverseLogisticsReturnRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `dossier_id`: `['nullable', 'uuid']`
    - `original_invoice_id`: `['nullable', 'uuid']`
    - `rma_number`: `['nullable', 'string', 'max:40']`
    - `return_reason`: `['required', 'string', 'max:120']`
    - `is_advance_cross_shipping`: `['nullable', 'boolean']`
    - `replacement_shipment_ref`: `['nullable', 'string', 'max:64']`
    - `b_stock_grade`: `['required', Rule::in(BStockConditionGrade::values())]`
    - `inventory_disposition`: `['nullable', 'string', 'in:restock_a,b_stock_outlet,supplier_claim,scrap']`
    - `original_invoice_date`: `['nullable', 'date']`
    - `return_net_amount`: `['required', 'numeric', 'min:0']`
    - `vat_rate_pct`: `['nullable', 'numeric', 'min:0', 'max:30']`
    - `currency`: `['nullable', 'string', 'size:3']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\SalesBoundedContext\Http\Resources\SbcRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', SbcReverseLogisticsReturn::class`
- **Service / Action Calls**: `$this->returnHandler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sales-bounded-context/subscriptions`

- **Route Name**: `api.v1.sales-bounded-context.subscriptions.index`
- **Action**: `Modules\SalesBoundedContext\Http\Controllers\PricingAndSubscriptionController@subscriptionsIndex`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\SalesBoundedContext\Http\Resources\SbcRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', SbcRecurringSubscription::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sales-bounded-context/subscriptions`

- **Route Name**: `api.v1.sales-bounded-context.subscriptions.store`
- **Action**: `Modules\SalesBoundedContext\Http\Controllers\PricingAndSubscriptionController@subscriptionsStore`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SalesBoundedContext\Http\Requests\SubscriptionActionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `dossier_id`: `['nullable', 'uuid']`
    - `contract_code`: `['nullable', 'string', 'max:40']`
    - `plan_name`: `['nullable', 'string', 'max:160']`
    - `billing_cycle`: `['nullable', Rule::in(['monthly', 'quarterly', 'annual'])]`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `base_recurring_amount`: `['nullable', 'numeric', 'min:0']`
    - `pro_rata_active_days`: `['nullable', 'integer', 'min:0', 'max:366']`
    - `pro_rata_period_days`: `['nullable', 'integer', 'min:1', 'max:366']`
    - `indexation_type`: `['nullable', Rule::in(['ISTAT_FOI', 'SWISS_LIK'])]`
    - `action`: `['nullable', Rule::in(SubscriptionLifecycleAction::values())]`
    - `new_amount`: `['nullable', 'numeric', 'min:0']`
    - `index_rate_pct`: `['nullable', 'numeric', 'min:-50', 'max:100']`
    - `churn_reason`: `['nullable', 'string', 'max:160']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\SalesBoundedContext\Http\Resources\SbcRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', SbcRecurringSubscription::class`
- **Service / Action Calls**: `$this->subscriptionHandler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/sales-bounded-context/subscriptions/{id}/transition`

- **Route Name**: `api.v1.sales-bounded-context.subscriptions.transition`
- **Action**: `Modules\SalesBoundedContext\Http\Controllers\PricingAndSubscriptionController@subscriptionsTransition`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SalesBoundedContext\Http\Requests\SubscriptionActionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `dossier_id`: `['nullable', 'uuid']`
    - `contract_code`: `['nullable', 'string', 'max:40']`
    - `plan_name`: `['nullable', 'string', 'max:160']`
    - `billing_cycle`: `['nullable', Rule::in(['monthly', 'quarterly', 'annual'])]`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `base_recurring_amount`: `['nullable', 'numeric', 'min:0']`
    - `pro_rata_active_days`: `['nullable', 'integer', 'min:0', 'max:366']`
    - `pro_rata_period_days`: `['nullable', 'integer', 'min:1', 'max:366']`
    - `indexation_type`: `['nullable', Rule::in(['ISTAT_FOI', 'SWISS_LIK'])]`
    - `action`: `['nullable', Rule::in(SubscriptionLifecycleAction::values())]`
    - `new_amount`: `['nullable', 'numeric', 'min:0']`
    - `index_rate_pct`: `['nullable', 'numeric', 'min:-50', 'max:100']`
    - `churn_reason`: `['nullable', 'string', 'max:160']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SalesBoundedContext\Http\Resources\SbcRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $sub`
- **Service / Action Calls**: `$this->subscriptionHandler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sales-bounded-context/surveys`

- **Route Name**: `api.v1.sales-bounded-context.surveys.index`
- **Action**: `Modules\SalesBoundedContext\Http\Controllers\FranchiseSurveyWelfareController@surveysIndex`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\SalesBoundedContext\Http\Resources\SbcRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', SbcPostDeliverySurvey::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sales-bounded-context/surveys`

- **Route Name**: `api.v1.sales-bounded-context.surveys.store`
- **Action**: `Modules\SalesBoundedContext\Http\Controllers\FranchiseSurveyWelfareController@surveysStore`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SalesBoundedContext\Http\Requests\RecordPostDeliverySurveyRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `dossier_id`: `['nullable', 'uuid']`
    - `ddt_invoice_id`: `['nullable', 'uuid']`
    - `survey_code`: `['nullable', 'string', 'max:40']`
    - `trigger_event`: `['nullable', 'string', 'in:post_delivery_ddt,post_support_ticket,post_onboarding']`
    - `nps_score`: `['required', 'integer', 'min:0', 'max:10']`
    - `csat_score`: `['required', 'integer', 'min:1', 'max:5']`
    - `ces_score`: `['nullable', 'integer', 'min:1', 'max:7']`
    - `recovery_action_owner`: `['nullable', 'string', 'max:120']`
    - `iso9001_clause_ref`: `['nullable', 'string', 'max:40']`
    - `verbatim_feedback`: `['nullable', 'string', 'max:1000']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\SalesBoundedContext\Http\Resources\SbcRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', SbcPostDeliverySurvey::class`
- **Service / Action Calls**: `$this->surveyHandler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sales-bounded-context/tenders`

- **Route Name**: `api.v1.sales-bounded-context.tenders.index`
- **Action**: `Modules\SalesBoundedContext\Http\Controllers\MarketingTenderCpqController@tendersIndex`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\SalesBoundedContext\Http\Resources\SbcRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', SbcPublicPrivateTender::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sales-bounded-context/tenders`

- **Route Name**: `api.v1.sales-bounded-context.tenders.store`
- **Action**: `Modules\SalesBoundedContext\Http\Controllers\MarketingTenderCpqController@tendersStore`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SalesBoundedContext\Http\Requests\StorePublicPrivateTenderRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `dossier_id`: `['nullable', 'uuid']`
    - `tender_code`: `['nullable', 'string', 'max:40']`
    - `title`: `['required', 'string', 'max:180']`
    - `procurement_framework`: `['required', Rule::in(TenderProcurementFramework::values())]`
    - `contracting_authority`: `['required', 'string', 'max:180']`
    - `cig_code`: `['nullable', 'string', 'max:24']`
    - `cup_code`: `['nullable', 'string', 'max:24']`
    - `soa_category`: `['nullable', 'string', 'max:32']`
    - `edgue_status`: `['nullable', 'string', 'max:32']`
    - `fvoe_passoe_ref`: `['nullable', 'string', 'max:64']`
    - `qualification_vault`: `['nullable', 'array']`
    - `admin_envelope_status`: `['nullable', 'string', 'max:32']`
    - `technical_envelope_score`: `['nullable', 'numeric', 'min:0', 'max:70']`
    - `economic_envelope_score`: `['nullable', 'numeric', 'min:0', 'max:30']`
    - `bid_amount`: `['required', 'numeric', 'min:0']`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `pipeline_stage`: `['nullable', 'string', 'in:scouted,submitted,awarded,contract_converted,lost']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\SalesBoundedContext\Http\Resources\SbcRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', SbcPublicPrivateTender::class`
- **Service / Action Calls**: `$this->tenderHandler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/sales-bounded-context/tenders/{id}/convert-contract`

- **Route Name**: `api.v1.sales-bounded-context.tenders.convert-contract`
- **Action**: `Modules\SalesBoundedContext\Http\Controllers\MarketingTenderCpqController@tendersConvertContract`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\SalesBoundedContext\Http\Resources\SbcRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $tender`
- **Service / Action Calls**: `$this->tenderHandler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sales-bounded-context/van-routes`

- **Route Name**: `api.v1.sales-bounded-context.van-routes.index`
- **Action**: `Modules\SalesBoundedContext\Http\Controllers\RebateReturnVanController@vanRoutesIndex`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\SalesBoundedContext\Http\Resources\SbcRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', SbcVanSellingRoute::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sales-bounded-context/van-routes`

- **Route Name**: `api.v1.sales-bounded-context.van-routes.store`
- **Action**: `Modules\SalesBoundedContext\Http\Controllers\RebateReturnVanController@vanRoutesStore`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SalesBoundedContext\Http\Requests\ReconcileVanSellingRouteRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `route_code`: `['nullable', 'string', 'max:40']`
    - `driver_agent_name`: `['required', 'string', 'max:120']`
    - `vehicle_plate`: `['required', 'string', 'max:32']`
    - `traveling_warehouse_code`: `['nullable', 'string', 'max:40']`
    - `document_series_sezionale`: `['nullable', 'string', 'max:24']`
    - `loaded_stock_qty`: `['required', 'numeric', 'min:0']`
    - `sold_stock_qty`: `['required', 'numeric', 'min:0']`
    - `returned_unsold_qty`: `['required', 'numeric', 'min:0']`
    - `expected_cash_amount`: `['required', 'numeric', 'min:0']`
    - `collected_cash_amount`: `['required', 'numeric', 'min:0']`
    - `electronic_payment_amount`: `['nullable', 'numeric', 'min:0']`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `offline_sync_batch_id`: `['nullable', 'string', 'max:64']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\SalesBoundedContext\Http\Resources\SbcRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', SbcVanSellingRoute::class`
- **Service / Action Calls**: `$this->vanHandler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sales-bounded-context/welfare-conventions`

- **Route Name**: `api.v1.sales-bounded-context.welfare-conventions.index`
- **Action**: `Modules\SalesBoundedContext\Http\Controllers\FranchiseSurveyWelfareController@welfareIndex`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\SalesBoundedContext\Http\Resources\SbcRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', SbcCorporateWelfareConvention::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sales-bounded-context/welfare-conventions`

- **Route Name**: `api.v1.sales-bounded-context.welfare-conventions.store`
- **Action**: `Modules\SalesBoundedContext\Http\Controllers\FranchiseSurveyWelfareController@welfareStore`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sales_bounded_context`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SalesBoundedContext\Http\Requests\ProcessCorporateWelfareSplitBillingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `partner_dossier_id`: `['nullable', 'uuid']`
    - `convention_code`: `['nullable', 'string', 'max:40']`
    - `partner_company_name`: `['required', 'string', 'max:160']`
    - `corporate_email_domain`: `['required', 'string', 'max:120']`
    - `employee_email`: `['required', 'email', 'max:180']`
    - `cral_badge_number`: `['required', 'string', 'max:64']`
    - `welfare_regime`: `['required', Rule::in(WelfareFiscalRegime::values())]`
    - `voucher_provider`: `['nullable', 'string', 'max:64']`
    - `gross_basket_amount`: `['required', 'numeric', 'min:0']`
    - `convention_discount_pct`: `['nullable', 'numeric', 'min:0', 'max:60']`
    - `employer_welfare_split_pct`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `regime_annual_limit`: `['nullable', 'numeric', 'min:0']`
    - `currency`: `['nullable', 'string', 'size:3']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\SalesBoundedContext\Http\Resources\SbcRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', SbcCorporateWelfareConvention::class`
- **Service / Action Calls**: `$this->welfareHandler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

