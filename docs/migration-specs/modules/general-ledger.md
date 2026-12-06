# Modulo: GENERAL LEDGER

Totale endpoint: **220**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/general-ledger/account-mappings` | `-` | `Modules\GeneralLedger\Http\Controllers\AccountMappingController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `POST` | `/api/v1/general-ledger/account-mappings` | `-` | `Modules\GeneralLedger\Http\Controllers\AccountMappingController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `POST` | `/api/v1/general-ledger/account-mappings/seed-defaults` | `-` | `Modules\GeneralLedger\Http\Controllers\AccountMappingController@seedDefaults` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `PUT` | `/api/v1/general-ledger/account-mappings/{mapping}` | `-` | `Modules\GeneralLedger\Http\Controllers\AccountMappingController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `PATCH` | `/api/v1/general-ledger/account-mappings/{mapping}` | `-` | `Modules\GeneralLedger\Http\Controllers\AccountMappingController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `DELETE` | `/api/v1/general-ledger/account-mappings/{mapping}` | `-` | `Modules\GeneralLedger\Http\Controllers\AccountMappingController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/account-templates` | `-` | `Modules\GeneralLedger\Http\Controllers\ChartTemplateController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `POST` | `/api/v1/general-ledger/account-templates/{template}/import` | `-` | `Modules\GeneralLedger\Http\Controllers\ChartTemplateController@import` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/accounting-templates` | `-` | `Modules\GeneralLedger\Http\Controllers\AccountingTemplateController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `POST` | `/api/v1/general-ledger/accounting-templates` | `-` | `Modules\GeneralLedger\Http\Controllers\AccountingTemplateController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/accounting-templates/{id}` | `-` | `Modules\GeneralLedger\Http\Controllers\AccountingTemplateController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `PUT` | `/api/v1/general-ledger/accounting-templates/{id}` | `-` | `Modules\GeneralLedger\Http\Controllers\AccountingTemplateController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `DELETE` | `/api/v1/general-ledger/accounting-templates/{id}` | `-` | `Modules\GeneralLedger\Http\Controllers\AccountingTemplateController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `POST` | `/api/v1/general-ledger/accounting-templates/{id}/post` | `-` | `Modules\GeneralLedger\Http\Controllers\AccountingTemplateController@post` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `POST` | `/api/v1/general-ledger/accounting-templates/{id}/preview` | `-` | `Modules\GeneralLedger\Http\Controllers\AccountingTemplateController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/accounts` | `accounts.index` | `Modules\GeneralLedger\Http\Controllers\ChartOfAccountController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `POST` | `/api/v1/general-ledger/accounts` | `accounts.store` | `Modules\GeneralLedger\Http\Controllers\ChartOfAccountController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/accounts-tree` | `-` | `Modules\GeneralLedger\Http\Controllers\ChartOfAccountController@hierarchy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/accounts/export` | `-` | `Modules\GeneralLedger\Http\Controllers\ChartOfAccountController@export` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/accounts/{account}` | `accounts.show` | `Modules\GeneralLedger\Http\Controllers\ChartOfAccountController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `PUT|PATCH` | `/api/v1/general-ledger/accounts/{account}` | `accounts.update` | `Modules\GeneralLedger\Http\Controllers\ChartOfAccountController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `DELETE` | `/api/v1/general-ledger/accounts/{account}` | `accounts.destroy` | `Modules\GeneralLedger\Http\Controllers\ChartOfAccountController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `POST` | `/api/v1/general-ledger/accounts/{account}/move` | `-` | `Modules\GeneralLedger\Http\Controllers\ChartOfAccountController@move` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/accruals` | `-` | `Modules\GeneralLedger\Http\Controllers\AccrualController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `POST` | `/api/v1/general-ledger/accruals` | `-` | `Modules\GeneralLedger\Http\Controllers\AccrualController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `POST` | `/api/v1/general-ledger/accruals/closing-entries` | `-` | `Modules\GeneralLedger\Http\Controllers\AccrualController@generateClosingEntries` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `POST` | `/api/v1/general-ledger/accruals/preview` | `-` | `Modules\GeneralLedger\Http\Controllers\AccrualController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/accruals/reconciliation-export` | `-` | `Modules\GeneralLedger\Http\Controllers\AccrualController@exportReconciliation` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `POST` | `/api/v1/general-ledger/accruals/reversals` | `-` | `Modules\GeneralLedger\Http\Controllers\AccrualController@generateReversals` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/accruals/summary` | `-` | `Modules\GeneralLedger\Http\Controllers\AccrualController@summary` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/accruals/{id}` | `-` | `Modules\GeneralLedger\Http\Controllers\AccrualController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/audit-trail/export` | `-` | `Modules\GeneralLedger\Http\Controllers\LedgerReportController@auditTrail` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/budgets` | `-` | `Modules\GeneralLedger\Http\Controllers\LedgerBudgetController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `POST` | `/api/v1/general-ledger/budgets` | `-` | `Modules\GeneralLedger\Http\Controllers\LedgerBudgetController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/budgets/{id}` | `-` | `Modules\GeneralLedger\Http\Controllers\LedgerBudgetController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `POST` | `/api/v1/general-ledger/budgets/{id}/approve` | `-` | `Modules\GeneralLedger\Http\Controllers\LedgerBudgetController@approve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `PUT` | `/api/v1/general-ledger/budgets/{id}/lines` | `-` | `Modules\GeneralLedger\Http\Controllers\LedgerBudgetController@setLines` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `POST` | `/api/v1/general-ledger/budgets/{id}/new-version` | `-` | `Modules\GeneralLedger\Http\Controllers\LedgerBudgetController@newVersion` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/budgets/{id}/rolling-forecast` | `-` | `Modules\GeneralLedger\Http\Controllers\LedgerBudgetController@rollingForecast` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/budgets/{id}/variance` | `-` | `Modules\GeneralLedger\Http\Controllers\LedgerBudgetController@variance` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `DELETE` | `/api/v1/general-ledger/consolidation/account-mappings/{mappingId}` | `-` | `Modules\GeneralLedger\Http\Controllers\ConsolidationInputController@destroyAccountMapping` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `DELETE` | `/api/v1/general-ledger/consolidation/acquisitions/{acquisitionId}` | `-` | `Modules\GeneralLedger\Http\Controllers\ConsolidationInputController@destroyAcquisition` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `POST` | `/api/v1/general-ledger/consolidation/acquisitions/{acquisitionId}/impairments` | `-` | `Modules\GeneralLedger\Http\Controllers\ConsolidationInputController@storeImpairment` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/consolidation/groups` | `-` | `Modules\GeneralLedger\Http\Controllers\ConsolidationGroupController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `POST` | `/api/v1/general-ledger/consolidation/groups` | `-` | `Modules\GeneralLedger\Http\Controllers\ConsolidationGroupController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/consolidation/groups/{id}` | `-` | `Modules\GeneralLedger\Http\Controllers\ConsolidationGroupController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `PUT` | `/api/v1/general-ledger/consolidation/groups/{id}` | `-` | `Modules\GeneralLedger\Http\Controllers\ConsolidationGroupController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `DELETE` | `/api/v1/general-ledger/consolidation/groups/{id}` | `-` | `Modules\GeneralLedger\Http\Controllers\ConsolidationGroupController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/consolidation/groups/{id}/account-mappings` | `-` | `Modules\GeneralLedger\Http\Controllers\ConsolidationInputController@indexAccountMappings` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `POST` | `/api/v1/general-ledger/consolidation/groups/{id}/account-mappings` | `-` | `Modules\GeneralLedger\Http\Controllers\ConsolidationInputController@storeAccountMapping` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/consolidation/groups/{id}/acquisitions` | `-` | `Modules\GeneralLedger\Http\Controllers\ConsolidationInputController@indexAcquisitions` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `POST` | `/api/v1/general-ledger/consolidation/groups/{id}/acquisitions` | `-` | `Modules\GeneralLedger\Http\Controllers\ConsolidationInputController@storeAcquisition` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/consolidation/groups/{id}/intercompany-reconciliation` | `-` | `Modules\GeneralLedger\Http\Controllers\ConsolidationRunController@reconciliation` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/consolidation/groups/{id}/intragroup-dividends` | `-` | `Modules\GeneralLedger\Http\Controllers\ConsolidationInputController@indexDividends` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `POST` | `/api/v1/general-ledger/consolidation/groups/{id}/intragroup-dividends` | `-` | `Modules\GeneralLedger\Http\Controllers\ConsolidationInputController@storeDividend` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/consolidation/groups/{id}/intragroup-transactions` | `-` | `Modules\GeneralLedger\Http\Controllers\ConsolidationInputController@indexTransactions` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `POST` | `/api/v1/general-ledger/consolidation/groups/{id}/intragroup-transactions` | `-` | `Modules\GeneralLedger\Http\Controllers\ConsolidationInputController@storeTransaction` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `POST` | `/api/v1/general-ledger/consolidation/groups/{id}/members` | `-` | `Modules\GeneralLedger\Http\Controllers\ConsolidationGroupController@addMember` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `PUT` | `/api/v1/general-ledger/consolidation/groups/{id}/members/{memberId}` | `-` | `Modules\GeneralLedger\Http\Controllers\ConsolidationGroupController@updateMember` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `DELETE` | `/api/v1/general-ledger/consolidation/groups/{id}/members/{memberId}` | `-` | `Modules\GeneralLedger\Http\Controllers\ConsolidationGroupController@removeMember` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `POST` | `/api/v1/general-ledger/consolidation/groups/{id}/relations` | `-` | `Modules\GeneralLedger\Http\Controllers\ConsolidationGroupController@storeRelation` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/consolidation/groups/{id}/runs` | `-` | `Modules\GeneralLedger\Http\Controllers\ConsolidationRunController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `POST` | `/api/v1/general-ledger/consolidation/groups/{id}/runs` | `-` | `Modules\GeneralLedger\Http\Controllers\ConsolidationRunController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `DELETE` | `/api/v1/general-ledger/consolidation/intragroup-dividends/{dividendId}` | `-` | `Modules\GeneralLedger\Http\Controllers\ConsolidationInputController@destroyDividend` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `DELETE` | `/api/v1/general-ledger/consolidation/intragroup-transactions/{transactionId}` | `-` | `Modules\GeneralLedger\Http\Controllers\ConsolidationInputController@destroyTransaction` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `DELETE` | `/api/v1/general-ledger/consolidation/mappings/{mappingId}` | `-` | `Modules\GeneralLedger\Http\Controllers\ConsolidationGroupController@destroyMapping` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `DELETE` | `/api/v1/general-ledger/consolidation/relations/{relationId}` | `-` | `Modules\GeneralLedger\Http\Controllers\ConsolidationGroupController@destroyRelation` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `POST` | `/api/v1/general-ledger/consolidation/relations/{relationId}/mappings` | `-` | `Modules\GeneralLedger\Http\Controllers\ConsolidationGroupController@storeMapping` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/consolidation/runs/{runId}` | `-` | `Modules\GeneralLedger\Http\Controllers\ConsolidationRunController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `DELETE` | `/api/v1/general-ledger/consolidation/runs/{runId}` | `-` | `Modules\GeneralLedger\Http\Controllers\ConsolidationRunController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/consolidation/runs/{runId}/balance-sheet` | `-` | `Modules\GeneralLedger\Http\Controllers\ConsolidationRunController@balanceSheet` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/consolidation/runs/{runId}/goodwill-schedule` | `-` | `Modules\GeneralLedger\Http\Controllers\ConsolidationRunController@goodwillSchedule` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/consolidation/runs/{runId}/income-statement` | `-` | `Modules\GeneralLedger\Http\Controllers\ConsolidationRunController@incomeStatement` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `POST` | `/api/v1/general-ledger/consolidation/runs/{runId}/lock` | `-` | `Modules\GeneralLedger\Http\Controllers\ConsolidationRunController@lock` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/consolidation/runs/{runId}/reclassified` | `-` | `Modules\GeneralLedger\Http\Controllers\ConsolidationRunController@reclassified` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/consolidation/runs/{runId}/trial-balance` | `-` | `Modules\GeneralLedger\Http\Controllers\ConsolidationRunController@trialBalance` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/consolidation/runs/{runId}/verify` | `-` | `Modules\GeneralLedger\Http\Controllers\ConsolidationRunController@verify` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/cost-centers` | `-` | `Modules\GeneralLedger\Http\Controllers\DimensionController@indexCostCenters` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `POST` | `/api/v1/general-ledger/cost-centers` | `-` | `Modules\GeneralLedger\Http\Controllers\DimensionController@storeCostCenter` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `PUT` | `/api/v1/general-ledger/cost-centers/{id}` | `-` | `Modules\GeneralLedger\Http\Controllers\DimensionController@updateCostCenter` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/de/datev/export` | `-` | `Modules\GeneralLedger\Http\Controllers\CountryVatReturnController@datev` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/de/ustva` | `-` | `Modules\GeneralLedger\Http\Controllers\CountryVatReturnController@ustva` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/de/ustva/export` | `-` | `Modules\GeneralLedger\Http\Controllers\CountryVatReturnController@ustvaExport` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/enasarco/parameters` | `-` | `Modules\GeneralLedger\Http\Controllers\EnasarcoController@parameters` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `PUT` | `/api/v1/general-ledger/enasarco/parameters` | `-` | `Modules\GeneralLedger\Http\Controllers\EnasarcoController@saveParameter` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/enasarco/principal-statements` | `-` | `Modules\GeneralLedger\Http\Controllers\EnasarcoController@principalStatements` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `POST` | `/api/v1/general-ledger/enasarco/principal-statements` | `-` | `Modules\GeneralLedger\Http\Controllers\EnasarcoController@generatePrincipalStatement` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/enasarco/summary` | `-` | `Modules\GeneralLedger\Http\Controllers\EnasarcoController@summary` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/es/modelo-303` | `-` | `Modules\GeneralLedger\Http\Controllers\CountryVatReturnController@modelo303` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/es/modelo-303/export` | `-` | `Modules\GeneralLedger\Http\Controllers\CountryVatReturnController@modelo303Export` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/es/modelo-390` | `-` | `Modules\GeneralLedger\Http\Controllers\CountryVatReturnController@modelo390` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/fec/export` | `-` | `Modules\GeneralLedger\Http\Controllers\LocalizationPackController@fec` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/financial-statements/balance-sheet` | `-` | `Modules\GeneralLedger\Http\Controllers\FinancialStatementController@balanceSheet` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/financial-statements/cash-flow` | `-` | `Modules\GeneralLedger\Http\Controllers\FinancialStatementController@cashFlow` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/financial-statements/cash-flow-statement` | `-` | `Modules\GeneralLedger\Http\Controllers\FinancialAnalysisController@cashFlow` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/financial-statements/comparative` | `-` | `Modules\GeneralLedger\Http\Controllers\FinancialAnalysisController@comparative` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/financial-statements/income-statement` | `-` | `Modules\GeneralLedger\Http\Controllers\FinancialStatementController@incomeStatement` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/financial-statements/ratios` | `-` | `Modules\GeneralLedger\Http\Controllers\FinancialAnalysisController@ratios` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/financial-statements/reclassified` | `-` | `Modules\GeneralLedger\Http\Controllers\FinancialAnalysisController@reclassified` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/financial-statements/swiss-anhang/{fiscalYearId}` | `-` | `Modules\GeneralLedger\Http\Controllers\FinancialStatementController@swissAnhang` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `PUT` | `/api/v1/general-ledger/financial-statements/swiss-anhang/{fiscalYearId}` | `-` | `Modules\GeneralLedger\Http\Controllers\FinancialStatementController@updateSwissAnhang` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/financial-statements/trial-balance` | `-` | `Modules\GeneralLedger\Http\Controllers\FinancialStatementController@trialBalance` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/fiscal-periods` | `fiscal-periods.index` | `Modules\GeneralLedger\Http\Controllers\FiscalPeriodController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `POST` | `/api/v1/general-ledger/fiscal-periods` | `fiscal-periods.store` | `Modules\GeneralLedger\Http\Controllers\FiscalPeriodController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/fiscal-periods/{fiscal_period}` | `fiscal-periods.show` | `Modules\GeneralLedger\Http\Controllers\FiscalPeriodController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `POST` | `/api/v1/general-ledger/fiscal-periods/{id}/close` | `-` | `Modules\GeneralLedger\Http\Controllers\FiscalPeriodController@closePeriod` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/fiscal-periods/{id}/close-checklist` | `-` | `Modules\GeneralLedger\Http\Controllers\PeriodCloseController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `POST` | `/api/v1/general-ledger/fiscal-periods/{id}/close-tasks` | `-` | `Modules\GeneralLedger\Http\Controllers\PeriodCloseController@storeTask` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `POST` | `/api/v1/general-ledger/fiscal-periods/{id}/close-tasks/{taskId}/status` | `-` | `Modules\GeneralLedger\Http\Controllers\PeriodCloseController@updateTaskStatus` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `POST` | `/api/v1/general-ledger/fiscal-periods/{id}/reopen` | `-` | `Modules\GeneralLedger\Http\Controllers\FiscalPeriodController@reopenPeriod` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/fiscal-years` | `fiscal-years.index` | `Modules\GeneralLedger\Http\Controllers\FiscalYearController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `POST` | `/api/v1/general-ledger/fiscal-years` | `fiscal-years.store` | `Modules\GeneralLedger\Http\Controllers\FiscalYearController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/fiscal-years/{fiscal_year}` | `fiscal-years.show` | `Modules\GeneralLedger\Http\Controllers\FiscalYearController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `POST` | `/api/v1/general-ledger/fiscal-years/{id}/approve-agm` | `-` | `Modules\GeneralLedger\Http\Controllers\FiscalYearController@approveAgm` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `POST` | `/api/v1/general-ledger/fiscal-years/{id}/carry-forward` | `-` | `Modules\GeneralLedger\Http\Controllers\FinancialAnalysisController@carryForward` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `POST` | `/api/v1/general-ledger/fiscal-years/{id}/close` | `-` | `Modules\GeneralLedger\Http\Controllers\FiscalYearController@closeYear` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/fiscal-years/{id}/closing-workflow` | `-` | `Modules\GeneralLedger\Http\Controllers\YearEndClosingWorkflowController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `POST` | `/api/v1/general-ledger/fiscal-years/{id}/closing-workflow/stages/{stage}` | `-` | `Modules\GeneralLedger\Http\Controllers\YearEndClosingWorkflowController@run` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `POST` | `/api/v1/general-ledger/fiscal-years/{id}/reopen` | `-` | `Modules\GeneralLedger\Http\Controllers\FiscalYearController@reopenYear` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/fr/ca3` | `-` | `Modules\GeneralLedger\Http\Controllers\CountryVatReturnController@ca3` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/fr/ca3/export` | `-` | `Modules\GeneralLedger\Http\Controllers\CountryVatReturnController@ca3Export` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/fx-revaluations` | `-` | `Modules\GeneralLedger\Http\Controllers\OpenItemFxRevaluationController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `POST` | `/api/v1/general-ledger/fx-revaluations` | `-` | `Modules\GeneralLedger\Http\Controllers\OpenItemFxRevaluationController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/journal-book/export` | `general-ledger.journal-book.export` | `Modules\GeneralLedger\Http\Controllers\JournalBookController@export` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/journals` | `journals.index` | `Modules\GeneralLedger\Http\Controllers\JournalEntryController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `POST` | `/api/v1/general-ledger/journals` | `journals.store` | `Modules\GeneralLedger\Http\Controllers\JournalEntryController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `POST` | `/api/v1/general-ledger/journals/validate-balance` | `-` | `Modules\GeneralLedger\Http\Controllers\JournalEntryController@validateBalance` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `POST` | `/api/v1/general-ledger/journals/{id}/approve` | `-` | `Modules\GeneralLedger\Http\Controllers\JournalEntryController@approve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `POST` | `/api/v1/general-ledger/journals/{id}/post` | `-` | `Modules\GeneralLedger\Http\Controllers\JournalEntryController@post` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `POST` | `/api/v1/general-ledger/journals/{id}/reject` | `-` | `Modules\GeneralLedger\Http\Controllers\JournalEntryController@reject` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `POST` | `/api/v1/general-ledger/journals/{id}/reverse` | `-` | `Modules\GeneralLedger\Http\Controllers\JournalEntryController@reverse` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `POST` | `/api/v1/general-ledger/journals/{id}/submit` | `-` | `Modules\GeneralLedger\Http\Controllers\JournalEntryController@submit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/journals/{journal}` | `journals.show` | `Modules\GeneralLedger\Http\Controllers\JournalEntryController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/letterings` | `-` | `Modules\GeneralLedger\Http\Controllers\JournalLetteringController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `POST` | `/api/v1/general-ledger/letterings` | `-` | `Modules\GeneralLedger\Http\Controllers\JournalLetteringController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `DELETE` | `/api/v1/general-ledger/letterings/{code}` | `-` | `Modules\GeneralLedger\Http\Controllers\JournalLetteringController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/payroll-postings` | `-` | `Modules\GeneralLedger\Http\Controllers\PayrollLedgerController@postings` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `POST` | `/api/v1/general-ledger/payroll-postings/{runId}/post` | `-` | `Modules\GeneralLedger\Http\Controllers\PayrollLedgerController@post` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/payroll-settings` | `-` | `Modules\GeneralLedger\Http\Controllers\PayrollLedgerController@showSettings` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `PUT` | `/api/v1/general-ledger/payroll-settings` | `-` | `Modules\GeneralLedger\Http\Controllers\PayrollLedgerController@updateSettings` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/profit-centers` | `-` | `Modules\GeneralLedger\Http\Controllers\DimensionController@indexProfitCenters` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `POST` | `/api/v1/general-ledger/profit-centers` | `-` | `Modules\GeneralLedger\Http\Controllers\DimensionController@storeProfitCenter` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `PUT` | `/api/v1/general-ledger/profit-centers/{id}` | `-` | `Modules\GeneralLedger\Http\Controllers\DimensionController@updateProfitCenter` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/reconciliations` | `reconciliations.index` | `Modules\GeneralLedger\Http\Controllers\ReconciliationController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `POST` | `/api/v1/general-ledger/reconciliations` | `reconciliations.store` | `Modules\GeneralLedger\Http\Controllers\ReconciliationController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/reconciliations/{reconciliation}` | `reconciliations.show` | `Modules\GeneralLedger\Http\Controllers\ReconciliationController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/recurring-journals` | `-` | `Modules\GeneralLedger\Http\Controllers\RecurringJournalController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `POST` | `/api/v1/general-ledger/recurring-journals` | `-` | `Modules\GeneralLedger\Http\Controllers\RecurringJournalController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/recurring-journals/{id}` | `-` | `Modules\GeneralLedger\Http\Controllers\RecurringJournalController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `POST` | `/api/v1/general-ledger/recurring-journals/{id}/run` | `-` | `Modules\GeneralLedger\Http\Controllers\RecurringJournalController@run` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `POST` | `/api/v1/general-ledger/recurring-journals/{id}/status` | `-` | `Modules\GeneralLedger\Http\Controllers\RecurringJournalController@changeStatus` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/reports/account-ledger` | `-` | `Modules\GeneralLedger\Http\Controllers\LedgerReportController@accountLedger` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/reports/balance-sheet` | `-` | `Modules\GeneralLedger\Http\Controllers\LedgerReportController@balanceSheet` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/reports/dimensions` | `-` | `Modules\GeneralLedger\Http\Controllers\LedgerReportController@dimensions` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/reports/income-statement` | `-` | `Modules\GeneralLedger\Http\Controllers\LedgerReportController@incomeStatement` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/reports/trial-balance` | `-` | `Modules\GeneralLedger\Http\Controllers\LedgerReportController@trialBalance` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `POST` | `/api/v1/general-ledger/scheduled-journals/run` | `-` | `Modules\GeneralLedger\Http\Controllers\RecurringJournalController@runScheduled` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/settings` | `-` | `Modules\GeneralLedger\Http\Controllers\LedgerSettingsController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `PUT` | `/api/v1/general-ledger/settings` | `-` | `Modules\GeneralLedger\Http\Controllers\LedgerSettingsController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/sii/{type}/export` | `-` | `Modules\GeneralLedger\Http\Controllers\LocalizationPackController@sii` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/statement-schemes` | `-` | `Modules\GeneralLedger\Http\Controllers\StatementSchemeController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `POST` | `/api/v1/general-ledger/statement-schemes` | `-` | `Modules\GeneralLedger\Http\Controllers\StatementSchemeController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `DELETE` | `/api/v1/general-ledger/statement-schemes/{id}` | `-` | `Modules\GeneralLedger\Http\Controllers\StatementSchemeController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/subledgers/customers` | `-` | `Modules\GeneralLedger\Http\Controllers\SubledgerController@customerLedger` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/subledgers/suppliers` | `-` | `Modules\GeneralLedger\Http\Controllers\SubledgerController@supplierLedger` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/tax-settings` | `-` | `Modules\GeneralLedger\Http\Controllers\VatTaxSettingController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `PUT` | `/api/v1/general-ledger/tax-settings` | `-` | `Modules\GeneralLedger\Http\Controllers\VatTaxSettingController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/tax-settlements` | `-` | `Modules\GeneralLedger\Http\Controllers\TaxSettlementController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `POST` | `/api/v1/general-ledger/tax-settlements/calculate` | `-` | `Modules\GeneralLedger\Http\Controllers\TaxSettlementController@calculate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/tax-settlements/{id}` | `-` | `Modules\GeneralLedger\Http\Controllers\TaxSettlementController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/tax-settlements/{id}/f24` | `-` | `Modules\GeneralLedger\Http\Controllers\TaxSettlementController@f24` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/tax-settlements/{id}/lipe` | `-` | `Modules\GeneralLedger\Http\Controllers\TaxSettlementController@lipe` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `POST` | `/api/v1/general-ledger/tax-settlements/{id}/pay` | `-` | `Modules\GeneralLedger\Http\Controllers\TaxSettlementController@pay` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `POST` | `/api/v1/general-ledger/tax-settlements/{id}/post` | `-` | `Modules\GeneralLedger\Http\Controllers\TaxSettlementController@post` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/tax-settlements/{id}/statement` | `-` | `Modules\GeneralLedger\Http\Controllers\TaxSettlementController@statement` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/tax-settlements/{id}/swiss-xml` | `-` | `Modules\GeneralLedger\Http\Controllers\TaxSettlementController@swissXml` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/us-1099/payments` | `-` | `Modules\GeneralLedger\Http\Controllers\Us1099Controller@payments` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `POST` | `/api/v1/general-ledger/us-1099/payments` | `-` | `Modules\GeneralLedger\Http\Controllers\Us1099Controller@storePayment` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `PUT` | `/api/v1/general-ledger/us-1099/payments/{id}` | `-` | `Modules\GeneralLedger\Http\Controllers\Us1099Controller@updatePayment` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `DELETE` | `/api/v1/general-ledger/us-1099/payments/{id}` | `-` | `Modules\GeneralLedger\Http\Controllers\Us1099Controller@destroyPayment` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/us-1099/recipients` | `-` | `Modules\GeneralLedger\Http\Controllers\Us1099Controller@recipients` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `POST` | `/api/v1/general-ledger/us-1099/recipients` | `-` | `Modules\GeneralLedger\Http\Controllers\Us1099Controller@storeRecipient` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `PUT` | `/api/v1/general-ledger/us-1099/recipients/{id}` | `-` | `Modules\GeneralLedger\Http\Controllers\Us1099Controller@updateRecipient` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `DELETE` | `/api/v1/general-ledger/us-1099/recipients/{id}` | `-` | `Modules\GeneralLedger\Http\Controllers\Us1099Controller@destroyRecipient` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/us-1099/summary` | `-` | `Modules\GeneralLedger\Http\Controllers\Us1099Controller@summary` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/us-1099/supplier-payments` | `-` | `Modules\GeneralLedger\Http\Controllers\Us1099Controller@supplierPayments` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `POST` | `/api/v1/general-ledger/us-tax/calculate` | `-` | `Modules\GeneralLedger\Http\Controllers\UsTaxController@calculate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/us-tax/exemption-certificates` | `-` | `Modules\GeneralLedger\Http\Controllers\UsTaxExemptionCertificateController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `POST` | `/api/v1/general-ledger/us-tax/exemption-certificates` | `-` | `Modules\GeneralLedger\Http\Controllers\UsTaxExemptionCertificateController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `PUT` | `/api/v1/general-ledger/us-tax/exemption-certificates/{id}` | `-` | `Modules\GeneralLedger\Http\Controllers\UsTaxExemptionCertificateController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `DELETE` | `/api/v1/general-ledger/us-tax/exemption-certificates/{id}` | `-` | `Modules\GeneralLedger\Http\Controllers\UsTaxExemptionCertificateController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/us-tax/jurisdictions` | `-` | `Modules\GeneralLedger\Http\Controllers\UsTaxController@jurisdictions` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `POST` | `/api/v1/general-ledger/us-tax/jurisdictions` | `-` | `Modules\GeneralLedger\Http\Controllers\UsTaxController@storeJurisdiction` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `PUT` | `/api/v1/general-ledger/us-tax/jurisdictions/{id}` | `-` | `Modules\GeneralLedger\Http\Controllers\UsTaxController@updateJurisdiction` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `DELETE` | `/api/v1/general-ledger/us-tax/jurisdictions/{id}` | `-` | `Modules\GeneralLedger\Http\Controllers\UsTaxController@destroyJurisdiction` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `POST` | `/api/v1/general-ledger/us-tax/jurisdictions/{id}/rates` | `-` | `Modules\GeneralLedger\Http\Controllers\UsTaxController@storeRate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/us-tax/lookup` | `-` | `Modules\GeneralLedger\Http\Controllers\UsTaxController@lookup` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/us-tax/nexus` | `-` | `Modules\GeneralLedger\Http\Controllers\UsTaxController@nexus` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `POST` | `/api/v1/general-ledger/us-tax/nexus` | `-` | `Modules\GeneralLedger\Http\Controllers\UsTaxController@storeNexus` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `PUT` | `/api/v1/general-ledger/us-tax/nexus/{id}` | `-` | `Modules\GeneralLedger\Http\Controllers\UsTaxController@updateNexus` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `DELETE` | `/api/v1/general-ledger/us-tax/nexus/{id}` | `-` | `Modules\GeneralLedger\Http\Controllers\UsTaxController@destroyNexus` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `POST` | `/api/v1/general-ledger/us-tax/preload` | `-` | `Modules\GeneralLedger\Http\Controllers\UsTaxController@preload` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `PUT` | `/api/v1/general-ledger/us-tax/rates/{id}` | `-` | `Modules\GeneralLedger\Http\Controllers\UsTaxController@updateRate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `DELETE` | `/api/v1/general-ledger/us-tax/rates/{id}` | `-` | `Modules\GeneralLedger\Http\Controllers\UsTaxController@destroyRate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/vat-annual-reconciliation` | `-` | `Modules\GeneralLedger\Http\Controllers\TaxSettlementController@annualReconciliation` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/vat-code-packs` | `-` | `Modules\GeneralLedger\Http\Controllers\LocalizationPackController@vatCodePacks` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `POST` | `/api/v1/general-ledger/vat-code-packs/{country}/import` | `-` | `Modules\GeneralLedger\Http\Controllers\LocalizationPackController@importVatCodePack` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/vat-registers/{type}` | `-` | `Modules\GeneralLedger\Http\Controllers\VatRegisterController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/withholding-settlements` | `-` | `Modules\GeneralLedger\Http\Controllers\WithholdingSettlementController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `POST` | `/api/v1/general-ledger/withholding-settlements/calculate` | `-` | `Modules\GeneralLedger\Http\Controllers\WithholdingSettlementController@calculate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/withholding-settlements/certification-export` | `-` | `Modules\GeneralLedger\Http\Controllers\WithholdingSettlementController@certificationExport` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/withholding-settlements/{id}` | `-` | `Modules\GeneralLedger\Http\Controllers\WithholdingSettlementController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/general-ledger/withholding-settlements/{id}/f24` | `-` | `Modules\GeneralLedger\Http\Controllers\WithholdingSettlementController@f24` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `POST` | `/api/v1/general-ledger/withholding-settlements/{id}/pay` | `-` | `Modules\GeneralLedger\Http\Controllers\WithholdingSettlementController@pay` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/vat/settlements` | `vat.settlements.index` | `Modules\GeneralLedger\Http\Controllers\VatPeriodSettlementController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `POST` | `/api/v1/vat/settlements` | `vat.settlements.store` | `Modules\GeneralLedger\Http\Controllers\VatPeriodSettlementController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `POST` | `/api/v1/vat/settlements/preview` | `vat.settlements.preview` | `Modules\GeneralLedger\Http\Controllers\VatPeriodSettlementController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/vat/settlements/{settlement}` | `vat.settlements.show` | `Modules\GeneralLedger\Http\Controllers\VatPeriodSettlementController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/vat/settlements/{settlement}/export-pdf` | `vat.settlements.export-pdf` | `Modules\GeneralLedger\Http\Controllers\VatPeriodSettlementController@exportPdf` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/vat/settlements/{settlement}/export-xml` | `vat.settlements.export-xml` | `Modules\GeneralLedger\Http\Controllers\VatPeriodSettlementController@exportXml` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/general-ledger/account-mappings`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\AccountMappingController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `source_account_id`
  - `source_standard`
  - `target_standard`
  - `active`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\GeneralLedger\Http\Resources\AccountMappingResource`
  - `id`: `(string) $this->id`
  - `tenant_id`: `$this->tenant_id !== null ? (string) $this->tenant_id : null`
  - `company_id`: `$this->company_id !== null ? (string) $this->company_id : null`
  - `source_account_id`: `(string) $this->source_account_id`
  - `source_account_code`: `$this->whenLoaded('sourceAccount', fn() => $this->sourceAccount?->account_code)`
  - `source_account_name`: `$this->whenLoaded('sourceAccount', fn() => $this->sourceAccount?->name)`
  - `target_account_id`: `$this->target_account_id !== null ? (string) $this->target_account_id : null`
  - `source_standard`: `$this->source_standard`
  - `target_standard`: `$this->target_standard`
  - `target_account_code`: `$this->target_account_code`
  - `target_account_name`: `$this->target_account_name`
  - `mapping_type`: `$this->mapping_type`
  - `is_bidirectional`: `(bool) $this->is_bidirectional`
  - `allocation_percentage`: `(float) $this->allocation_percentage`
  - `notes`: `$this->notes`
  - `is_active`: `(bool) $this->is_active`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', ChartOfAccount::class`
- **Service / Action Calls**: `$this->getMappings->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/general-ledger/account-mappings`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\AccountMappingController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GeneralLedger\Http\Requests\StoreAccountMappingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `source_account_id`: `['required', 'uuid', $this->tenantExists('chart_of_accounts')]`
    - `target_account_id`: `['nullable', 'uuid', $this->tenantExists('chart_of_accounts')]`
    - `source_standard`: `['nullable', 'string', 'max:50']`
    - `target_standard`: `['required', 'string', 'max:50']`
    - `target_account_code`: `['required', 'string', 'max:50']`
    - `target_account_name`: `['required', 'string', 'max:255']`
    - `mapping_type`: `['nullable', 'string', 'in:direct,split,aggregation,reclassification']`
    - `is_bidirectional`: `['nullable', 'boolean']`
    - `allocation_percentage`: `['nullable', 'numeric', 'min:0.01', 'max:100']`
    - `notes`: `['nullable', 'string', 'max:2000']`
    - `is_active`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\GeneralLedger\Http\Resources\AccountMappingResource`
  - `id`: `(string) $this->id`
  - `tenant_id`: `$this->tenant_id !== null ? (string) $this->tenant_id : null`
  - `company_id`: `$this->company_id !== null ? (string) $this->company_id : null`
  - `source_account_id`: `(string) $this->source_account_id`
  - `source_account_code`: `$this->whenLoaded('sourceAccount', fn() => $this->sourceAccount?->account_code)`
  - `source_account_name`: `$this->whenLoaded('sourceAccount', fn() => $this->sourceAccount?->name)`
  - `target_account_id`: `$this->target_account_id !== null ? (string) $this->target_account_id : null`
  - `source_standard`: `$this->source_standard`
  - `target_standard`: `$this->target_standard`
  - `target_account_code`: `$this->target_account_code`
  - `target_account_name`: `$this->target_account_name`
  - `mapping_type`: `$this->mapping_type`
  - `is_bidirectional`: `(bool) $this->is_bidirectional`
  - `allocation_percentage`: `(float) $this->allocation_percentage`
  - `notes`: `$this->notes`
  - `is_active`: `(bool) $this->is_active`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', ChartOfAccount::class`
- **Service / Action Calls**: `$this->saveMapping->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/general-ledger/account-mappings/seed-defaults`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\AccountMappingController@seedDefaults`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `source_standard`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['message' => 'Default account mappings seeded successfully', 'data' => ['created' => $created]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', ChartOfAccount::class`
- **Service / Action Calls**: `$this->seedDefaultsHandler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/general-ledger/account-mappings/{mapping}`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\AccountMappingController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `mapping`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GeneralLedger\Http\Requests\StoreAccountMappingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `source_account_id`: `['required', 'uuid', $this->tenantExists('chart_of_accounts')]`
    - `target_account_id`: `['nullable', 'uuid', $this->tenantExists('chart_of_accounts')]`
    - `source_standard`: `['nullable', 'string', 'max:50']`
    - `target_standard`: `['required', 'string', 'max:50']`
    - `target_account_code`: `['required', 'string', 'max:50']`
    - `target_account_name`: `['required', 'string', 'max:255']`
    - `mapping_type`: `['nullable', 'string', 'in:direct,split,aggregation,reclassification']`
    - `is_bidirectional`: `['nullable', 'boolean']`
    - `allocation_percentage`: `['nullable', 'numeric', 'min:0.01', 'max:100']`
    - `notes`: `['nullable', 'string', 'max:2000']`
    - `is_active`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\GeneralLedger\Http\Resources\AccountMappingResource`
  - `id`: `(string) $this->id`
  - `tenant_id`: `$this->tenant_id !== null ? (string) $this->tenant_id : null`
  - `company_id`: `$this->company_id !== null ? (string) $this->company_id : null`
  - `source_account_id`: `(string) $this->source_account_id`
  - `source_account_code`: `$this->whenLoaded('sourceAccount', fn() => $this->sourceAccount?->account_code)`
  - `source_account_name`: `$this->whenLoaded('sourceAccount', fn() => $this->sourceAccount?->name)`
  - `target_account_id`: `$this->target_account_id !== null ? (string) $this->target_account_id : null`
  - `source_standard`: `$this->source_standard`
  - `target_standard`: `$this->target_standard`
  - `target_account_code`: `$this->target_account_code`
  - `target_account_name`: `$this->target_account_name`
  - `mapping_type`: `$this->mapping_type`
  - `is_bidirectional`: `(bool) $this->is_bidirectional`
  - `allocation_percentage`: `(float) $this->allocation_percentage`
  - `notes`: `$this->notes`
  - `is_active`: `(bool) $this->is_active`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $record`
- **Service / Action Calls**: `$this->saveMapping->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PATCH /api/v1/general-ledger/account-mappings/{mapping}`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\AccountMappingController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `mapping`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GeneralLedger\Http\Requests\StoreAccountMappingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `source_account_id`: `['required', 'uuid', $this->tenantExists('chart_of_accounts')]`
    - `target_account_id`: `['nullable', 'uuid', $this->tenantExists('chart_of_accounts')]`
    - `source_standard`: `['nullable', 'string', 'max:50']`
    - `target_standard`: `['required', 'string', 'max:50']`
    - `target_account_code`: `['required', 'string', 'max:50']`
    - `target_account_name`: `['required', 'string', 'max:255']`
    - `mapping_type`: `['nullable', 'string', 'in:direct,split,aggregation,reclassification']`
    - `is_bidirectional`: `['nullable', 'boolean']`
    - `allocation_percentage`: `['nullable', 'numeric', 'min:0.01', 'max:100']`
    - `notes`: `['nullable', 'string', 'max:2000']`
    - `is_active`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\GeneralLedger\Http\Resources\AccountMappingResource`
  - `id`: `(string) $this->id`
  - `tenant_id`: `$this->tenant_id !== null ? (string) $this->tenant_id : null`
  - `company_id`: `$this->company_id !== null ? (string) $this->company_id : null`
  - `source_account_id`: `(string) $this->source_account_id`
  - `source_account_code`: `$this->whenLoaded('sourceAccount', fn() => $this->sourceAccount?->account_code)`
  - `source_account_name`: `$this->whenLoaded('sourceAccount', fn() => $this->sourceAccount?->name)`
  - `target_account_id`: `$this->target_account_id !== null ? (string) $this->target_account_id : null`
  - `source_standard`: `$this->source_standard`
  - `target_standard`: `$this->target_standard`
  - `target_account_code`: `$this->target_account_code`
  - `target_account_name`: `$this->target_account_name`
  - `mapping_type`: `$this->mapping_type`
  - `is_bidirectional`: `(bool) $this->is_bidirectional`
  - `allocation_percentage`: `(float) $this->allocation_percentage`
  - `notes`: `$this->notes`
  - `is_active`: `(bool) $this->is_active`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $record`
- **Service / Action Calls**: `$this->saveMapping->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/general-ledger/account-mappings/{mapping}`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\AccountMappingController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `mapping`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['message' => 'Account mapping deleted successfully'])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $record`
- **Service / Action Calls**: `$this->deleteMapping->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/account-templates`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\ChartTemplateController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $data, 'ui_copy' => $result['ui_copy']])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', ChartOfAccount::class`
- **Service / Action Calls**: `$this->listTemplates->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/general-ledger/account-templates/{template}/import`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\ChartTemplateController@import`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `template`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GeneralLedger\Http\Requests\ProvisionChartTemplateRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `include_default_mappings`: `['nullable', 'boolean']`
    - `locale`: `['nullable', 'string', 'in:it,en,de,fr']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => ['template' => $result['template'], 'created' => $result['created_count'], 'skipped' => $result['skipped_count'], 'mappings_created' => $result['mappings_created']]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', ChartOfAccount::class`
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`, `$this->provisionTemplate->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/accounting-templates`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\AccountingTemplateController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `category`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\GeneralLedger\Http\Resources\AccountingTemplateResource`
  - `id`: `(string) $this->id`
  - `code`: `$this->code`
  - `category`: `$this->category`
  - `journal_type`: `$this->journal_type`
  - `ledger_type`: `$this->ledger_type`
  - `name`: `$this->localizedName($locale)`
  - `names`: `$this->names`
  - `description`: `$this->descriptions[$locale] ?? $this->descriptions['en'] ?? null`
  - `descriptions`: `$this->descriptions`
  - `parameters`: `$this->parameters`
  - `lines`: `$this->lines`
  - `is_system`: `$this->is_system`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', JournalEntry::class`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled('category'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/general-ledger/accounting-templates`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\AccountingTemplateController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GeneralLedger\Http\Requests\StoreAccountingTemplateRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$required, 'string', 'max:50', 'regex:/^[A-Z0-9_\-]+$/', $unique]`
    - `category`: `['nullable', 'string', 'in:general,payroll,interest,self_invoice,advance,expense,revenue,vat,tax']`
    - `journal_type`: `['nullable', 'string', 'in:standard,adjusting']`
    - `ledger_type`: `['nullable', 'string', 'in:statutory,tax,ifrs']`
    - `names`: `[$required, 'array']`
    - `names.it`: `['required_with:names', 'string', 'max:255']`
    - `names.de`: `['required_with:names', 'string', 'max:255']`
    - `names.fr`: `['required_with:names', 'string', 'max:255']`
    - `names.en`: `['required_with:names', 'string', 'max:255']`
    - `descriptions`: `['nullable', 'array']`
    - `descriptions.*`: `['nullable', 'string', 'max:500']`
    - `parameters`: `[$required, 'array']`
    - `parameters.*.key`: `['required', 'string', 'max:50', 'regex:/^[a-z][a-z0-9_]*$/']`
    - `parameters.*.type`: `['required', 'string', 'in:account,amount,rate']`
    - `lines`: `[$required, 'array', 'min:2']`
    - `lines.*.account`: `['required', 'string', 'max:60']`
    - `lines.*.side`: `['required', 'string', 'in:debit,credit']`
    - `lines.*.amount`: `['required', 'string', 'in:amount,tax,gross']`
    - `lines.*.description`: `['nullable', 'string', 'max:255']`
    - `is_active`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\GeneralLedger\Http\Resources\AccountingTemplateResource`
  - `id`: `(string) $this->id`
  - `code`: `$this->code`
  - `category`: `$this->category`
  - `journal_type`: `$this->journal_type`
  - `ledger_type`: `$this->ledger_type`
  - `name`: `$this->localizedName($locale)`
  - `names`: `$this->names`
  - `description`: `$this->descriptions[$locale] ?? $this->descriptions['en'] ?? null`
  - `descriptions`: `$this->descriptions`
  - `parameters`: `$this->parameters`
  - `lines`: `$this->lines`
  - `is_system`: `$this->is_system`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', JournalEntry::class`
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/accounting-templates/{id}`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\AccountingTemplateController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\GeneralLedger\Http\Resources\AccountingTemplateResource`
  - `id`: `(string) $this->id`
  - `code`: `$this->code`
  - `category`: `$this->category`
  - `journal_type`: `$this->journal_type`
  - `ledger_type`: `$this->ledger_type`
  - `name`: `$this->localizedName($locale)`
  - `names`: `$this->names`
  - `description`: `$this->descriptions[$locale] ?? $this->descriptions['en'] ?? null`
  - `descriptions`: `$this->descriptions`
  - `parameters`: `$this->parameters`
  - `lines`: `$this->lines`
  - `is_system`: `$this->is_system`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', JournalEntry::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/general-ledger/accounting-templates/{id}`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\AccountingTemplateController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GeneralLedger\Http\Requests\StoreAccountingTemplateRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$required, 'string', 'max:50', 'regex:/^[A-Z0-9_\-]+$/', $unique]`
    - `category`: `['nullable', 'string', 'in:general,payroll,interest,self_invoice,advance,expense,revenue,vat,tax']`
    - `journal_type`: `['nullable', 'string', 'in:standard,adjusting']`
    - `ledger_type`: `['nullable', 'string', 'in:statutory,tax,ifrs']`
    - `names`: `[$required, 'array']`
    - `names.it`: `['required_with:names', 'string', 'max:255']`
    - `names.de`: `['required_with:names', 'string', 'max:255']`
    - `names.fr`: `['required_with:names', 'string', 'max:255']`
    - `names.en`: `['required_with:names', 'string', 'max:255']`
    - `descriptions`: `['nullable', 'array']`
    - `descriptions.*`: `['nullable', 'string', 'max:500']`
    - `parameters`: `[$required, 'array']`
    - `parameters.*.key`: `['required', 'string', 'max:50', 'regex:/^[a-z][a-z0-9_]*$/']`
    - `parameters.*.type`: `['required', 'string', 'in:account,amount,rate']`
    - `lines`: `[$required, 'array', 'min:2']`
    - `lines.*.account`: `['required', 'string', 'max:60']`
    - `lines.*.side`: `['required', 'string', 'in:debit,credit']`
    - `lines.*.amount`: `['required', 'string', 'in:amount,tax,gross']`
    - `lines.*.description`: `['nullable', 'string', 'max:255']`
    - `is_active`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\GeneralLedger\Http\Resources\AccountingTemplateResource`
  - `id`: `(string) $this->id`
  - `code`: `$this->code`
  - `category`: `$this->category`
  - `journal_type`: `$this->journal_type`
  - `ledger_type`: `$this->ledger_type`
  - `name`: `$this->localizedName($locale)`
  - `names`: `$this->names`
  - `description`: `$this->descriptions[$locale] ?? $this->descriptions['en'] ?? null`
  - `descriptions`: `$this->descriptions`
  - `parameters`: `$this->parameters`
  - `lines`: `$this->lines`
  - `is_system`: `$this->is_system`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', JournalEntry::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/general-ledger/accounting-templates/{id}`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\AccountingTemplateController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', JournalEntry::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/general-ledger/accounting-templates/{id}/post`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\AccountingTemplateController@post`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GeneralLedger\Http\Requests\InstantiateAccountingTemplateRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `amount`: `['required', 'numeric', 'gt:0']`
    - `tax_rate`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `accounts`: `['nullable', 'array']`
    - `accounts.*`: `['string', 'max:60']`
    - `cost_center_id`: `['nullable', 'uuid', $this->tenantOwns('cost_centers')]`
    - `posting_date`: `['required', 'date']`
    - `fiscal_period_id`: `['nullable', 'uuid', $this->tenantExists('fiscal_periods')]`
    - `description`: `['nullable', 'string', 'max:500']`
    - `status`: `['nullable', 'string', 'in:draft,posted']`
    - `post_to_ledgers`: `['nullable', 'array', 'max:3']`
    - `post_to_ledgers.*`: `['string', Rule::in(LedgerBook::accepted())]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\GeneralLedger\Http\Resources\JournalEntryResource`
  - `id`: `(string) $this->id`
  - `tenant_id`: `(string) $this->tenant_id`
  - `fiscal_period_id`: `(string) $this->fiscal_period_id`
  - `batch_id`: `$this->batch_id ? (string) $this->batch_id : null`
  - `entry_number`: `$this->entry_number`
  - `journal_number`: `$this->journal_number`
  - `fiscal_year_id`: `$this->fiscal_year_id`
  - `posting_date`: `$this->posting_date?->toDateString()`
  - `document_date`: `$this->document_date?->toDateString()`
  - `ledger_type`: `$this->ledger_type`
  - `journal_type`: `$this->journal_type`
  - `description`: `$this->description`
  - `source_document_type`: `$this->source_document_type`
  - `source_document_id`: `$this->source_document_id ? (string) $this->source_document_id : null`
  - `status`: `$this->status`
  - `total_amount`: `(string) ($this->total_amount ?? '0.0000')`
  - `posted_at`: `$this->posted_at?->toIso8601String()`
  - `reversed_at`: `$this->reversed_at?->toIso8601String()`
  - `reversal_journal_entry_id`: `$this->reversal_journal_entry_id ? (string) $this->reversal_journal_entry_id : null`
  - `auto_reverse_on`: `LedgerDateFormat::day($this->resource->getAttribute('auto_reverse_on'))`
  - `created_by`: `$this->resource->getAttribute('created_by')`
  - `submitted_by`: `$this->resource->getAttribute('submitted_by')`
  - `submitted_at`: `LedgerDateFormat::instant($this->resource->getAttribute('submitted_at'))`
  - `approved_by`: `$this->resource->getAttribute('approved_by')`
  - `approved_at`: `LedgerDateFormat::instant($this->resource->getAttribute('approved_at'))`
  - `rejected_by`: `$this->resource->getAttribute('rejected_by')`
  - `rejected_at`: `LedgerDateFormat::instant($this->resource->getAttribute('rejected_at'))`
  - `rejection_reason`: `$this->resource->getAttribute('rejection_reason')`
  - `recurring_journal_id`: `$this->resource->getAttribute('recurring_journal_id')`
  - `fiduciary_verified`: `(bool) ($this->resource->getAttribute('fiduciary_verified') ?? false)`
  - `fiduciary_verified_at`: `LedgerDateFormat::instant($this->resource->getAttribute('fiduciary_verified_at'))`
  - `fiduciary_verified_by`: `$this->resource->getAttribute('fiduciary_verified_by')`
  - `fiduciary_verification_note`: `$this->resource->getAttribute('fiduciary_verification_note')`
  - `open_notes_count`: `$this->whenCounted('fiduciaryNotes')`
  - `lines`: `JournalLineResource::collection($this->whenLoaded('lines'))`
  - **Nested Resource `Modules\GeneralLedger\Http\Resources\JournalLineResource`**:
    - `id`: `(string) $this->id`
    - `line_number`: `(int) $this->line_number`
    - `account_id`: `(string) $this->account_id`
    - `cost_center_id`: `$this->cost_center_id ? (string) $this->cost_center_id : null`
    - `profit_center_id`: `$this->profit_center_id ? (string) $this->profit_center_id : null`
    - `project_id`: `$this->project_id ? (string) $this->project_id : null`
    - `partner_type`: `$this->partner_type`
    - `partner_id`: `$this->partner_id ? (string) $this->partner_id : null`
    - `description`: `$this->description`
    - `debit_amount`: `(float) $this->debit_amount`
    - `credit_amount`: `(float) $this->credit_amount`
    - `currency`: `$this->currency`
    - `exchange_rate`: `(float) $this->exchange_rate`
    - `amount_in_functional_currency`: `(float) $this->amount_in_functional_currency`
    - `functional_debit`: `$this->functional_debit !== null ? (float) $this->functional_debit : null`
    - `functional_credit`: `$this->functional_credit !== null ? (float) $this->functional_credit : null`
    - `competence_start_date`: `$this->competence_start_date?->toDateString()`
    - `competence_end_date`: `$this->competence_end_date?->toDateString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', JournalEntry::class`
- **Service / Action Calls**: `$this->periods->forDate()`, `$this->templates->instantiate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/general-ledger/accounting-templates/{id}/preview`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\AccountingTemplateController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GeneralLedger\Http\Requests\PreviewAccountingTemplateRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `amount`: `['required', 'numeric', 'gt:0']`
    - `tax_rate`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `accounts`: `['nullable', 'array']`
    - `accounts.*`: `['string', 'max:60']`
    - `cost_center_id`: `['nullable', 'uuid', $this->tenantOwns('cost_centers')]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($this->templates->preview($template, $this->tenantId(), $request->validated()))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', JournalEntry::class`
- **Service / Action Calls**: `$this->templates->preview()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/accounts`

- **Route Name**: `accounts.index`
- **Action**: `Modules\GeneralLedger\Http\Controllers\ChartOfAccountController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `type`
  - `active`
  - `postable`
  - `template_code`
  - `search`
  - `per_page` (default: `50`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\GeneralLedger\Http\Resources\ChartOfAccountResource`
  - `id`: `(string) $this->id`
  - `tenant_id`: `(string) $this->tenant_id`
  - `company_id`: `$model->company_id !== null ? (string) $model->company_id : null`
  - `account_code`: `$accountCode`
  - `name`: `$displayName`
  - `account_name`: `$displayName`
  - `description`: `$model->description`
  - `account_class`: `$this->account_class`
  - `account_type`: `$this->account_type`
  - `normal_balance`: `$this->normal_balance`
  - `parent_account_id`: `$model->parent_account_id !== null ? (string) $model->parent_account_id : null`
  - `level`: `(int) $model->level`
  - `hierarchy_path`: `$model->hierarchy_path ?? $accountCode`
  - `currency`: `$this->currency`
  - `vat_code_id`: `$model->vat_code_id !== null ? (string) $model->vat_code_id : null`
  - `vat_code`: `$this->whenLoaded('vatCode', fn() => $model->vatCode?->getAttribute('code'))`
  - `default_cost_center_id`: `$model->default_cost_center_id !== null ? (string) $model->default_cost_center_id : null`
  - `default_cost_center_code`: `$this->whenLoaded('defaultCostCenter', fn() => $model->defaultCostCenter?->getAttribute('code'))`
  - `open_items_enabled`: `(bool) $model->open_items_enabled`
  - `allowed_currencies`: `$model->allowed_currencies ?? []`
  - `is_postable`: `(bool) $model->is_postable`
  - `is_reconciliation_account`: `(bool) $this->is_reconciliation_account`
  - `reconciliation_type`: `$this->reconciliation_type`
  - `allows_manual_posting`: `(bool) $this->allows_manual_posting`
  - `is_cost_center_mandatory`: `(bool) $this->is_cost_center_mandatory`
  - `is_system`: `(bool) $model->is_system`
  - `is_active`: `(bool) $this->is_active`
  - `template_code`: `$model->template_code`
  - `statutory_code`: `$model->statutory_code`
  - `reporting_class`: `$this->reporting_class`
  - `outgoing_mappings`: `AccountMappingResource::collection($this->whenLoaded('outgoingMappings'))`
  - `incoming_mappings`: `AccountMappingResource::collection($this->whenLoaded('incomingMappings'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\GeneralLedger\Http\Resources\AccountMappingResource`**:
    - `id`: `(string) $this->id`
    - `tenant_id`: `$this->tenant_id !== null ? (string) $this->tenant_id : null`
    - `company_id`: `$this->company_id !== null ? (string) $this->company_id : null`
    - `source_account_id`: `(string) $this->source_account_id`
    - `source_account_code`: `$this->whenLoaded('sourceAccount', fn() => $this->sourceAccount?->account_code)`
    - `source_account_name`: `$this->whenLoaded('sourceAccount', fn() => $this->sourceAccount?->name)`
    - `target_account_id`: `$this->target_account_id !== null ? (string) $this->target_account_id : null`
    - `source_standard`: `$this->source_standard`
    - `target_standard`: `$this->target_standard`
    - `target_account_code`: `$this->target_account_code`
    - `target_account_name`: `$this->target_account_name`
    - `mapping_type`: `$this->mapping_type`
    - `is_bidirectional`: `(bool) $this->is_bidirectional`
    - `allocation_percentage`: `(float) $this->allocation_percentage`
    - `notes`: `$this->notes`
    - `is_active`: `(bool) $this->is_active`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->listAccounts->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/general-ledger/accounts`

- **Route Name**: `accounts.store`
- **Action**: `Modules\GeneralLedger\Http\Controllers\ChartOfAccountController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GeneralLedger\Http\Requests\StoreChartOfAccountRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `account_code`: `['required', 'string', 'max:50', Rule::unique('chart_of_accounts', 'account_code')->where('tenant_id', app(TenantContext::class)->getTenantId())->whereNull('deleted_at')->ignore($this->route('account'))]`
    - `name`: `['required_without:account_name', 'nullable', 'string', 'max:255']`
    - `account_name`: `['nullable', 'string', 'max:255']`
    - `description`: `['nullable', 'string', 'max:2000']`
    - `account_class`: `['nullable', 'string', 'max:30']`
    - `account_type`: `['required', 'string', 'in:asset,liability,equity,revenue,expense,cogs,wip,memo,statistical']`
    - `normal_balance`: `['required', 'string', 'in:debit,credit']`
    - `parent_account_id`: `['nullable', 'uuid', $this->tenantExists('chart_of_accounts')]`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `vat_code_id`: `['nullable', 'uuid', 'exists:vat_codes,id']`
    - `default_cost_center_id`: `['nullable', 'uuid', $this->tenantExists('cost_centers')]`
    - `open_items_enabled`: `['nullable', 'boolean']`
    - `allowed_currencies`: `['nullable', 'array']`
    - `allowed_currencies.*`: `['string', 'size:3', 'regex:/^[A-Za-z]{3}$/']`
    - `is_postable`: `['nullable', 'boolean']`
    - `is_reconciliation_account`: `['nullable', 'boolean']`
    - `reconciliation_type`: `['nullable', 'string', 'max:20']`
    - `allows_manual_posting`: `['nullable', 'boolean']`
    - `is_cost_center_mandatory`: `['nullable', 'boolean']`
    - `is_active`: `['nullable', 'boolean']`
    - `template_code`: `['nullable', 'string', 'max:50']`
    - `statutory_code`: `['nullable', 'string', 'max:50']`
    - `reporting_class`: `['nullable', Rule::enum(ReportingClass::class)]`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\GeneralLedger\Http\Resources\ChartOfAccountResource`
  - `id`: `(string) $this->id`
  - `tenant_id`: `(string) $this->tenant_id`
  - `company_id`: `$model->company_id !== null ? (string) $model->company_id : null`
  - `account_code`: `$accountCode`
  - `name`: `$displayName`
  - `account_name`: `$displayName`
  - `description`: `$model->description`
  - `account_class`: `$this->account_class`
  - `account_type`: `$this->account_type`
  - `normal_balance`: `$this->normal_balance`
  - `parent_account_id`: `$model->parent_account_id !== null ? (string) $model->parent_account_id : null`
  - `level`: `(int) $model->level`
  - `hierarchy_path`: `$model->hierarchy_path ?? $accountCode`
  - `currency`: `$this->currency`
  - `vat_code_id`: `$model->vat_code_id !== null ? (string) $model->vat_code_id : null`
  - `vat_code`: `$this->whenLoaded('vatCode', fn() => $model->vatCode?->getAttribute('code'))`
  - `default_cost_center_id`: `$model->default_cost_center_id !== null ? (string) $model->default_cost_center_id : null`
  - `default_cost_center_code`: `$this->whenLoaded('defaultCostCenter', fn() => $model->defaultCostCenter?->getAttribute('code'))`
  - `open_items_enabled`: `(bool) $model->open_items_enabled`
  - `allowed_currencies`: `$model->allowed_currencies ?? []`
  - `is_postable`: `(bool) $model->is_postable`
  - `is_reconciliation_account`: `(bool) $this->is_reconciliation_account`
  - `reconciliation_type`: `$this->reconciliation_type`
  - `allows_manual_posting`: `(bool) $this->allows_manual_posting`
  - `is_cost_center_mandatory`: `(bool) $this->is_cost_center_mandatory`
  - `is_system`: `(bool) $model->is_system`
  - `is_active`: `(bool) $this->is_active`
  - `template_code`: `$model->template_code`
  - `statutory_code`: `$model->statutory_code`
  - `reporting_class`: `$this->reporting_class`
  - `outgoing_mappings`: `AccountMappingResource::collection($this->whenLoaded('outgoingMappings'))`
  - `incoming_mappings`: `AccountMappingResource::collection($this->whenLoaded('incomingMappings'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\GeneralLedger\Http\Resources\AccountMappingResource`**:
    - `id`: `(string) $this->id`
    - `tenant_id`: `$this->tenant_id !== null ? (string) $this->tenant_id : null`
    - `company_id`: `$this->company_id !== null ? (string) $this->company_id : null`
    - `source_account_id`: `(string) $this->source_account_id`
    - `source_account_code`: `$this->whenLoaded('sourceAccount', fn() => $this->sourceAccount?->account_code)`
    - `source_account_name`: `$this->whenLoaded('sourceAccount', fn() => $this->sourceAccount?->name)`
    - `target_account_id`: `$this->target_account_id !== null ? (string) $this->target_account_id : null`
    - `source_standard`: `$this->source_standard`
    - `target_standard`: `$this->target_standard`
    - `target_account_code`: `$this->target_account_code`
    - `target_account_name`: `$this->target_account_name`
    - `mapping_type`: `$this->mapping_type`
    - `is_bidirectional`: `(bool) $this->is_bidirectional`
    - `allocation_percentage`: `(float) $this->allocation_percentage`
    - `notes`: `$this->notes`
    - `is_active`: `(bool) $this->is_active`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', ChartOfAccount::class`
- **Service / Action Calls**: `$this->createAccount->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/accounts-tree`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\ChartOfAccountController@hierarchy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `template_code`
  - `type`
  - `active`
  - `search`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json($this->getAccountTree->handle(new GetAccountTreeQuery(tenantId: $tenantId, templateCode: $request->query('template_code') !== null ? (string) $request->query('template_code') : null, accountType: $request->query('type') !== null ? (string) $request->query('type') : null, isActive: $request->query('active') !== null ? filter_var($request->query('active'), FILTER_VALIDATE_BOOLEAN, FILTER_NULL_ON_FAILURE) : null, search: $request->query('search') !== null ? (string) $request->query('search') : null, locale: app()->getLocale())))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->getAccountTree->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/accounts/export`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\ChartOfAccountController@export`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `format` (default: `'xlsx'`)
  - `template_code`
  - `active`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', ChartOfAccount::class`
- **Service / Action Calls**: `$this->exportAccounts->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!in_array($format, ['xlsx', 'csv', 'xml'], true))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/accounts/{account}`

- **Route Name**: `accounts.show`
- **Action**: `Modules\GeneralLedger\Http\Controllers\ChartOfAccountController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `account`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\GeneralLedger\Http\Resources\ChartOfAccountResource`
  - `id`: `(string) $this->id`
  - `tenant_id`: `(string) $this->tenant_id`
  - `company_id`: `$model->company_id !== null ? (string) $model->company_id : null`
  - `account_code`: `$accountCode`
  - `name`: `$displayName`
  - `account_name`: `$displayName`
  - `description`: `$model->description`
  - `account_class`: `$this->account_class`
  - `account_type`: `$this->account_type`
  - `normal_balance`: `$this->normal_balance`
  - `parent_account_id`: `$model->parent_account_id !== null ? (string) $model->parent_account_id : null`
  - `level`: `(int) $model->level`
  - `hierarchy_path`: `$model->hierarchy_path ?? $accountCode`
  - `currency`: `$this->currency`
  - `vat_code_id`: `$model->vat_code_id !== null ? (string) $model->vat_code_id : null`
  - `vat_code`: `$this->whenLoaded('vatCode', fn() => $model->vatCode?->getAttribute('code'))`
  - `default_cost_center_id`: `$model->default_cost_center_id !== null ? (string) $model->default_cost_center_id : null`
  - `default_cost_center_code`: `$this->whenLoaded('defaultCostCenter', fn() => $model->defaultCostCenter?->getAttribute('code'))`
  - `open_items_enabled`: `(bool) $model->open_items_enabled`
  - `allowed_currencies`: `$model->allowed_currencies ?? []`
  - `is_postable`: `(bool) $model->is_postable`
  - `is_reconciliation_account`: `(bool) $this->is_reconciliation_account`
  - `reconciliation_type`: `$this->reconciliation_type`
  - `allows_manual_posting`: `(bool) $this->allows_manual_posting`
  - `is_cost_center_mandatory`: `(bool) $this->is_cost_center_mandatory`
  - `is_system`: `(bool) $model->is_system`
  - `is_active`: `(bool) $this->is_active`
  - `template_code`: `$model->template_code`
  - `statutory_code`: `$model->statutory_code`
  - `reporting_class`: `$this->reporting_class`
  - `outgoing_mappings`: `AccountMappingResource::collection($this->whenLoaded('outgoingMappings'))`
  - `incoming_mappings`: `AccountMappingResource::collection($this->whenLoaded('incomingMappings'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\GeneralLedger\Http\Resources\AccountMappingResource`**:
    - `id`: `(string) $this->id`
    - `tenant_id`: `$this->tenant_id !== null ? (string) $this->tenant_id : null`
    - `company_id`: `$this->company_id !== null ? (string) $this->company_id : null`
    - `source_account_id`: `(string) $this->source_account_id`
    - `source_account_code`: `$this->whenLoaded('sourceAccount', fn() => $this->sourceAccount?->account_code)`
    - `source_account_name`: `$this->whenLoaded('sourceAccount', fn() => $this->sourceAccount?->name)`
    - `target_account_id`: `$this->target_account_id !== null ? (string) $this->target_account_id : null`
    - `source_standard`: `$this->source_standard`
    - `target_standard`: `$this->target_standard`
    - `target_account_code`: `$this->target_account_code`
    - `target_account_name`: `$this->target_account_name`
    - `mapping_type`: `$this->mapping_type`
    - `is_bidirectional`: `(bool) $this->is_bidirectional`
    - `allocation_percentage`: `(float) $this->allocation_percentage`
    - `notes`: `$this->notes`
    - `is_active`: `(bool) $this->is_active`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $detail['account']`
- **Service / Action Calls**: `$this->getAccountDetail->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT|PATCH /api/v1/general-ledger/accounts/{account}`

- **Route Name**: `accounts.update`
- **Action**: `Modules\GeneralLedger\Http\Controllers\ChartOfAccountController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `account`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GeneralLedger\Http\Requests\StoreChartOfAccountRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `account_code`: `['required', 'string', 'max:50', Rule::unique('chart_of_accounts', 'account_code')->where('tenant_id', app(TenantContext::class)->getTenantId())->whereNull('deleted_at')->ignore($this->route('account'))]`
    - `name`: `['required_without:account_name', 'nullable', 'string', 'max:255']`
    - `account_name`: `['nullable', 'string', 'max:255']`
    - `description`: `['nullable', 'string', 'max:2000']`
    - `account_class`: `['nullable', 'string', 'max:30']`
    - `account_type`: `['required', 'string', 'in:asset,liability,equity,revenue,expense,cogs,wip,memo,statistical']`
    - `normal_balance`: `['required', 'string', 'in:debit,credit']`
    - `parent_account_id`: `['nullable', 'uuid', $this->tenantExists('chart_of_accounts')]`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `vat_code_id`: `['nullable', 'uuid', 'exists:vat_codes,id']`
    - `default_cost_center_id`: `['nullable', 'uuid', $this->tenantExists('cost_centers')]`
    - `open_items_enabled`: `['nullable', 'boolean']`
    - `allowed_currencies`: `['nullable', 'array']`
    - `allowed_currencies.*`: `['string', 'size:3', 'regex:/^[A-Za-z]{3}$/']`
    - `is_postable`: `['nullable', 'boolean']`
    - `is_reconciliation_account`: `['nullable', 'boolean']`
    - `reconciliation_type`: `['nullable', 'string', 'max:20']`
    - `allows_manual_posting`: `['nullable', 'boolean']`
    - `is_cost_center_mandatory`: `['nullable', 'boolean']`
    - `is_active`: `['nullable', 'boolean']`
    - `template_code`: `['nullable', 'string', 'max:50']`
    - `statutory_code`: `['nullable', 'string', 'max:50']`
    - `reporting_class`: `['nullable', Rule::enum(ReportingClass::class)]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\GeneralLedger\Http\Resources\ChartOfAccountResource`
  - `id`: `(string) $this->id`
  - `tenant_id`: `(string) $this->tenant_id`
  - `company_id`: `$model->company_id !== null ? (string) $model->company_id : null`
  - `account_code`: `$accountCode`
  - `name`: `$displayName`
  - `account_name`: `$displayName`
  - `description`: `$model->description`
  - `account_class`: `$this->account_class`
  - `account_type`: `$this->account_type`
  - `normal_balance`: `$this->normal_balance`
  - `parent_account_id`: `$model->parent_account_id !== null ? (string) $model->parent_account_id : null`
  - `level`: `(int) $model->level`
  - `hierarchy_path`: `$model->hierarchy_path ?? $accountCode`
  - `currency`: `$this->currency`
  - `vat_code_id`: `$model->vat_code_id !== null ? (string) $model->vat_code_id : null`
  - `vat_code`: `$this->whenLoaded('vatCode', fn() => $model->vatCode?->getAttribute('code'))`
  - `default_cost_center_id`: `$model->default_cost_center_id !== null ? (string) $model->default_cost_center_id : null`
  - `default_cost_center_code`: `$this->whenLoaded('defaultCostCenter', fn() => $model->defaultCostCenter?->getAttribute('code'))`
  - `open_items_enabled`: `(bool) $model->open_items_enabled`
  - `allowed_currencies`: `$model->allowed_currencies ?? []`
  - `is_postable`: `(bool) $model->is_postable`
  - `is_reconciliation_account`: `(bool) $this->is_reconciliation_account`
  - `reconciliation_type`: `$this->reconciliation_type`
  - `allows_manual_posting`: `(bool) $this->allows_manual_posting`
  - `is_cost_center_mandatory`: `(bool) $this->is_cost_center_mandatory`
  - `is_system`: `(bool) $model->is_system`
  - `is_active`: `(bool) $this->is_active`
  - `template_code`: `$model->template_code`
  - `statutory_code`: `$model->statutory_code`
  - `reporting_class`: `$this->reporting_class`
  - `outgoing_mappings`: `AccountMappingResource::collection($this->whenLoaded('outgoingMappings'))`
  - `incoming_mappings`: `AccountMappingResource::collection($this->whenLoaded('incomingMappings'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\GeneralLedger\Http\Resources\AccountMappingResource`**:
    - `id`: `(string) $this->id`
    - `tenant_id`: `$this->tenant_id !== null ? (string) $this->tenant_id : null`
    - `company_id`: `$this->company_id !== null ? (string) $this->company_id : null`
    - `source_account_id`: `(string) $this->source_account_id`
    - `source_account_code`: `$this->whenLoaded('sourceAccount', fn() => $this->sourceAccount?->account_code)`
    - `source_account_name`: `$this->whenLoaded('sourceAccount', fn() => $this->sourceAccount?->name)`
    - `target_account_id`: `$this->target_account_id !== null ? (string) $this->target_account_id : null`
    - `source_standard`: `$this->source_standard`
    - `target_standard`: `$this->target_standard`
    - `target_account_code`: `$this->target_account_code`
    - `target_account_name`: `$this->target_account_name`
    - `mapping_type`: `$this->mapping_type`
    - `is_bidirectional`: `(bool) $this->is_bidirectional`
    - `allocation_percentage`: `(float) $this->allocation_percentage`
    - `notes`: `$this->notes`
    - `is_active`: `(bool) $this->is_active`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $account`
- **Service / Action Calls**: `$this->updateAccount->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/general-ledger/accounts/{account}`

- **Route Name**: `accounts.destroy`
- **Action**: `Modules\GeneralLedger\Http\Controllers\ChartOfAccountController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `account`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['message' => 'Account deleted successfully'])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $account`
- **Service / Action Calls**: `$this->deleteAccount->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/general-ledger/accounts/{account}/move`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\ChartOfAccountController@move`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `account`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GeneralLedger\Http\Requests\MoveChartOfAccountRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `parent_account_id`: `['nullable', 'uuid', $this->tenantExists('chart_of_accounts')]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\GeneralLedger\Http\Resources\ChartOfAccountResource`
  - `id`: `(string) $this->id`
  - `tenant_id`: `(string) $this->tenant_id`
  - `company_id`: `$model->company_id !== null ? (string) $model->company_id : null`
  - `account_code`: `$accountCode`
  - `name`: `$displayName`
  - `account_name`: `$displayName`
  - `description`: `$model->description`
  - `account_class`: `$this->account_class`
  - `account_type`: `$this->account_type`
  - `normal_balance`: `$this->normal_balance`
  - `parent_account_id`: `$model->parent_account_id !== null ? (string) $model->parent_account_id : null`
  - `level`: `(int) $model->level`
  - `hierarchy_path`: `$model->hierarchy_path ?? $accountCode`
  - `currency`: `$this->currency`
  - `vat_code_id`: `$model->vat_code_id !== null ? (string) $model->vat_code_id : null`
  - `vat_code`: `$this->whenLoaded('vatCode', fn() => $model->vatCode?->getAttribute('code'))`
  - `default_cost_center_id`: `$model->default_cost_center_id !== null ? (string) $model->default_cost_center_id : null`
  - `default_cost_center_code`: `$this->whenLoaded('defaultCostCenter', fn() => $model->defaultCostCenter?->getAttribute('code'))`
  - `open_items_enabled`: `(bool) $model->open_items_enabled`
  - `allowed_currencies`: `$model->allowed_currencies ?? []`
  - `is_postable`: `(bool) $model->is_postable`
  - `is_reconciliation_account`: `(bool) $this->is_reconciliation_account`
  - `reconciliation_type`: `$this->reconciliation_type`
  - `allows_manual_posting`: `(bool) $this->allows_manual_posting`
  - `is_cost_center_mandatory`: `(bool) $this->is_cost_center_mandatory`
  - `is_system`: `(bool) $model->is_system`
  - `is_active`: `(bool) $this->is_active`
  - `template_code`: `$model->template_code`
  - `statutory_code`: `$model->statutory_code`
  - `reporting_class`: `$this->reporting_class`
  - `outgoing_mappings`: `AccountMappingResource::collection($this->whenLoaded('outgoingMappings'))`
  - `incoming_mappings`: `AccountMappingResource::collection($this->whenLoaded('incomingMappings'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\GeneralLedger\Http\Resources\AccountMappingResource`**:
    - `id`: `(string) $this->id`
    - `tenant_id`: `$this->tenant_id !== null ? (string) $this->tenant_id : null`
    - `company_id`: `$this->company_id !== null ? (string) $this->company_id : null`
    - `source_account_id`: `(string) $this->source_account_id`
    - `source_account_code`: `$this->whenLoaded('sourceAccount', fn() => $this->sourceAccount?->account_code)`
    - `source_account_name`: `$this->whenLoaded('sourceAccount', fn() => $this->sourceAccount?->name)`
    - `target_account_id`: `$this->target_account_id !== null ? (string) $this->target_account_id : null`
    - `source_standard`: `$this->source_standard`
    - `target_standard`: `$this->target_standard`
    - `target_account_code`: `$this->target_account_code`
    - `target_account_name`: `$this->target_account_name`
    - `mapping_type`: `$this->mapping_type`
    - `is_bidirectional`: `(bool) $this->is_bidirectional`
    - `allocation_percentage`: `(float) $this->allocation_percentage`
    - `notes`: `$this->notes`
    - `is_active`: `(bool) $this->is_active`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $account`
- **Service / Action Calls**: `$this->moveAccount->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/accruals`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\AccrualController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `accrual_type`
  - `cutoff_date`
  - `per_page` (default: `1000`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\GeneralLedger\Http\Resources\AccrualResource`
  - `id`: `(string) $this->id`
  - `fiscal_year_id`: `$this->getAttribute('fiscal_year_id')`
  - `accrual_type`: `$this->accrual_type`
  - `source_type`: `$this->getAttribute('source_type') ?? 'manual'`
  - `source_document_type`: `$this->getAttribute('source_document_type')`
  - `source_document_id`: `$this->getAttribute('source_document_id')`
  - `source_line_id`: `$this->getAttribute('source_line_id')`
  - `source_document_number`: `$this->getAttribute('source_document_number')`
  - `currency`: `$this->getAttribute('currency')`
  - `description`: `$this->description`
  - `total_amount`: `(string) $this->total_amount`
  - `coverage_start`: `LedgerDateFormat::day($this->coverage_start)`
  - `coverage_end`: `LedgerDateFormat::day($this->coverage_end)`
  - `cutoff_date`: `LedgerDateFormat::day($this->cutoff_date)`
  - `coverage_days`: `$this->coverage_days`
  - `accrued_days`: `$this->accrued_days`
  - `period_days`: `$this->getAttribute('period_days')`
  - `recognized_amount`: `$this->getAttribute('recognized_amount') !== null ? (string) $this->getAttribute('recognized_amount') : null`
  - `amount`: `(string) $this->amount`
  - `income_statement_account_id`: `(string) $this->income_statement_account_id`
  - `balance_sheet_account_id`: `(string) $this->balance_sheet_account_id`
  - `cost_center_id`: `$this->cost_center_id`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `journal_status`: `$entry?->status`
  - `reversal_date`: `LedgerDateFormat::day($this->reversal_date)`
  - `reversal_journal_entry_id`: `$resolvedReversalId`
  - `created_by`: `$this->created_by`
  - `created_at`: `LedgerDateFormat::instant($this->created_at)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/general-ledger/accruals`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\AccrualController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GeneralLedger\Http\Requests\StoreAccrualRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `accrual_type`: `['required', Rule::in(Accrual::Types)]`
    - `description`: `['required', 'string', 'max:255']`
    - `total_amount`: `['required', 'numeric', 'gt:0', 'max:99999999999']`
    - `coverage_start`: `['required', 'date']`
    - `coverage_end`: `['required', 'date', 'after:coverage_start']`
    - `cutoff_date`: `['required', 'date']`
    - `income_statement_account_id`: `['required', 'uuid', $this->tenantOwns('chart_of_accounts')]`
    - `balance_sheet_account_id`: `['required', 'uuid', $this->tenantOwns('chart_of_accounts')]`
    - `cost_center_id`: `['nullable', 'uuid', $this->tenantOwns('cost_centers')]`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\GeneralLedger\Http\Resources\AccrualResource`
  - `id`: `(string) $this->id`
  - `fiscal_year_id`: `$this->getAttribute('fiscal_year_id')`
  - `accrual_type`: `$this->accrual_type`
  - `source_type`: `$this->getAttribute('source_type') ?? 'manual'`
  - `source_document_type`: `$this->getAttribute('source_document_type')`
  - `source_document_id`: `$this->getAttribute('source_document_id')`
  - `source_line_id`: `$this->getAttribute('source_line_id')`
  - `source_document_number`: `$this->getAttribute('source_document_number')`
  - `currency`: `$this->getAttribute('currency')`
  - `description`: `$this->description`
  - `total_amount`: `(string) $this->total_amount`
  - `coverage_start`: `LedgerDateFormat::day($this->coverage_start)`
  - `coverage_end`: `LedgerDateFormat::day($this->coverage_end)`
  - `cutoff_date`: `LedgerDateFormat::day($this->cutoff_date)`
  - `coverage_days`: `$this->coverage_days`
  - `accrued_days`: `$this->accrued_days`
  - `period_days`: `$this->getAttribute('period_days')`
  - `recognized_amount`: `$this->getAttribute('recognized_amount') !== null ? (string) $this->getAttribute('recognized_amount') : null`
  - `amount`: `(string) $this->amount`
  - `income_statement_account_id`: `(string) $this->income_statement_account_id`
  - `balance_sheet_account_id`: `(string) $this->balance_sheet_account_id`
  - `cost_center_id`: `$this->cost_center_id`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `journal_status`: `$entry?->status`
  - `reversal_date`: `LedgerDateFormat::day($this->reversal_date)`
  - `reversal_journal_entry_id`: `$resolvedReversalId`
  - `created_by`: `$this->created_by`
  - `created_at`: `LedgerDateFormat::instant($this->created_at)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->accruals->create()`, `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/general-ledger/accruals/closing-entries`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\AccrualController@generateClosingEntries`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GeneralLedger\Http\Requests\GenerateAccrualClosingEntriesRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$rules = ['fiscal_year_id' => ['nullable', 'uuid', $this->tenantOwns('fiscal_years')], 'year' => ['nullable', 'integer', 'min:1900', 'max:2100'], 'item_keys' => ['nullable', 'array'], 'item_keys.*.source_type' => ['required_with:item_keys', 'string', Rule::in(Accrual::SourceTypes)], 'item_keys.*.source_line_id' => ['required_with:item_keys', 'uuid'], 'balance_sheet_accounts' => ['nullable', 'array:' . implode(',', Accrual::Types)], 'auto_generate_reversals' => ['nullable', 'boolean']];
foreach (Accrual::Types as $type) {
    $rules["balance_sheet_accounts.{$type}"] = ['nullable', 'uuid', $this->tenantOwns('chart_of_accounts')];
}
return $rules;`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($result, 'Year-end accrual closing entries processed')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->closing->generateClosingEntries()`, `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/general-ledger/accruals/preview`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\AccrualController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GeneralLedger\Http\Requests\PreviewAccrualRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `total_amount`: `['required', 'numeric', 'gt:0', 'max:99999999999']`
    - `competence_start_date`: `['required', 'date']`
    - `competence_end_date`: `['required', 'date', 'after_or_equal:competence_start_date']`
    - `direction`: `['nullable', 'string', Rule::in(['cost', 'revenue'])]`
    - `accrual_type`: `['nullable', 'string', Rule::in(Accrual::Types)]`
    - `document_date`: `['nullable', 'date']`
    - `fiscal_year_id`: `['nullable', 'uuid', $this->tenantOwns('fiscal_years')]`
    - `year`: `['nullable', 'integer', 'min:1900', 'max:2100']`
    - `cutoff_date`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($result)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`, `$this->schedule->resolveFiscalWindow()`, `$this->calculator->calculate()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($fyEnd->lessThan($fyStart))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/accruals/reconciliation-export`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\AccrualController@exportReconciliation`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GeneralLedger\Http\Requests\AccrualReconciliationExportRequest`
  - **Regole**:
    - `__raw__`: `return parent::rules() + ['format' => ['nullable', 'string', Rule::in(AccrualReconciliationExporter::Formats)]];`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->exporter->export()`, `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/general-ledger/accruals/reversals`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\AccrualController@generateReversals`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GeneralLedger\Http\Requests\GenerateAccrualReversalsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `fiscal_year_id`: `['nullable', 'uuid', $this->tenantOwns('fiscal_years')]`
    - `year`: `['nullable', 'integer', 'min:1900', 'max:2100']`
    - `accrual_ids`: `['nullable', 'array']`
    - `accrual_ids.*`: `['uuid', $this->tenantOwns('gl_accruals')]`
    - `reversal_date`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($result, 'Accrual reversal entries processed')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->closing->generateReversals()`, `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/accruals/summary`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\AccrualController@summary`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GeneralLedger\Http\Requests\AccrualSummaryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `fiscal_year_id`: `['nullable', 'uuid', $this->tenantOwns('fiscal_years')]`
    - `year`: `['nullable', 'integer', 'min:1900', 'max:2100']`
    - `accrual_type`: `['nullable', 'string', Rule::in(Accrual::Types)]`
    - `account_id`: `['nullable', 'uuid', $this->tenantOwns('chart_of_accounts')]`
    - `source_type`: `['nullable', 'string', Rule::in(Accrual::SourceTypes)]`
    - `status`: `['nullable', 'string', Rule::in(['calculated', 'closing_posted', 'reversal_posted'])]`
    - `competence_from`: `['nullable', 'date']`
    - `competence_to`: `['nullable', 'date', 'after_or_equal:competence_from']`
    - `search`: `['nullable', 'string', 'max:120']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($this->schedule->summary($tenantId, $request->validated()))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`, `$this->schedule->summary()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/accruals/{id}`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\AccrualController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\GeneralLedger\Http\Resources\AccrualResource`
  - `id`: `(string) $this->id`
  - `fiscal_year_id`: `$this->getAttribute('fiscal_year_id')`
  - `accrual_type`: `$this->accrual_type`
  - `source_type`: `$this->getAttribute('source_type') ?? 'manual'`
  - `source_document_type`: `$this->getAttribute('source_document_type')`
  - `source_document_id`: `$this->getAttribute('source_document_id')`
  - `source_line_id`: `$this->getAttribute('source_line_id')`
  - `source_document_number`: `$this->getAttribute('source_document_number')`
  - `currency`: `$this->getAttribute('currency')`
  - `description`: `$this->description`
  - `total_amount`: `(string) $this->total_amount`
  - `coverage_start`: `LedgerDateFormat::day($this->coverage_start)`
  - `coverage_end`: `LedgerDateFormat::day($this->coverage_end)`
  - `cutoff_date`: `LedgerDateFormat::day($this->cutoff_date)`
  - `coverage_days`: `$this->coverage_days`
  - `accrued_days`: `$this->accrued_days`
  - `period_days`: `$this->getAttribute('period_days')`
  - `recognized_amount`: `$this->getAttribute('recognized_amount') !== null ? (string) $this->getAttribute('recognized_amount') : null`
  - `amount`: `(string) $this->amount`
  - `income_statement_account_id`: `(string) $this->income_statement_account_id`
  - `balance_sheet_account_id`: `(string) $this->balance_sheet_account_id`
  - `cost_center_id`: `$this->cost_center_id`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `journal_status`: `$entry?->status`
  - `reversal_date`: `LedgerDateFormat::day($this->reversal_date)`
  - `reversal_journal_entry_id`: `$resolvedReversalId`
  - `created_by`: `$this->created_by`
  - `created_at`: `LedgerDateFormat::instant($this->created_at)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/audit-trail/export`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\LedgerReportController@auditTrail`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GeneralLedger\Http\Requests\AuditTrailExportRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `from`: `['required', 'date']`
    - `to`: `['required', 'date', 'after_or_equal:from']`
    - `format`: `['nullable', 'in:csv,json']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(iterator_to_array($this->auditTrail->rows($tenantId, $from, $to), false))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->auditTrail->rows()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->validated('format') === 'json')`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/budgets`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\LedgerBudgetController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `fiscal_year_id`
  - `per_page` (default: `1000`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\GeneralLedger\Http\Resources\LedgerBudgetResource`
  - `id`: `(string) $this->id`
  - `fiscal_year_id`: `(string) $this->fiscal_year_id`
  - `name`: `$this->name`
  - `version`: `(int) $this->version`
  - `status`: `$this->status`
  - `notes`: `$this->notes`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(static fn(LedgerBudgetLine $line): array => ['account_id' => (string) $line->account_id, 'cost_center_id' => $line->cost_center_id, 'period_number' => (int) $line->period_number, 'amount' => (string) $line->amount])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/general-ledger/budgets`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\LedgerBudgetController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GeneralLedger\Http\Requests\StoreLedgerBudgetRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `fiscal_year_id`: `['required', 'uuid', Rule::exists('fiscal_years', 'id')->where(static fn(Builder $query): Builder => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))]`
    - `name`: `['required', 'string', 'max:190', Rule::unique('gl_budgets', 'name')->where(fn(Builder $query): Builder => $query->where('tenant_id', $tenantId)->where('fiscal_year_id', $this->input('fiscal_year_id')))]`
    - `notes`: `['nullable', 'string', 'max:5000']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\GeneralLedger\Http\Resources\LedgerBudgetResource`
  - `id`: `(string) $this->id`
  - `fiscal_year_id`: `(string) $this->fiscal_year_id`
  - `name`: `$this->name`
  - `version`: `(int) $this->version`
  - `status`: `$this->status`
  - `notes`: `$this->notes`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(static fn(LedgerBudgetLine $line): array => ['account_id' => (string) $line->account_id, 'cost_center_id' => $line->cost_center_id, 'period_number' => (int) $line->period_number, 'amount' => (string) $line->amount])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->budgets->create()`, `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/budgets/{id}`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\LedgerBudgetController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\GeneralLedger\Http\Resources\LedgerBudgetResource`
  - `id`: `(string) $this->id`
  - `fiscal_year_id`: `(string) $this->fiscal_year_id`
  - `name`: `$this->name`
  - `version`: `(int) $this->version`
  - `status`: `$this->status`
  - `notes`: `$this->notes`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(static fn(LedgerBudgetLine $line): array => ['account_id' => (string) $line->account_id, 'cost_center_id' => $line->cost_center_id, 'period_number' => (int) $line->period_number, 'amount' => (string) $line->amount])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'lines'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/general-ledger/budgets/{id}/approve`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\LedgerBudgetController@approve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\GeneralLedger\Http\Resources\LedgerBudgetResource`
  - `id`: `(string) $this->id`
  - `fiscal_year_id`: `(string) $this->fiscal_year_id`
  - `name`: `$this->name`
  - `version`: `(int) $this->version`
  - `status`: `$this->status`
  - `notes`: `$this->notes`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(static fn(LedgerBudgetLine $line): array => ['account_id' => (string) $line->account_id, 'cost_center_id' => $line->cost_center_id, 'period_number' => (int) $line->period_number, 'amount' => (string) $line->amount])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->budgets->approve()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/general-ledger/budgets/{id}/lines`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\LedgerBudgetController@setLines`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GeneralLedger\Http\Requests\SetLedgerBudgetLinesRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `lines`: `['required', 'array', 'min:1', 'max:5000']`
    - `lines.*.account_id`: `['required', 'uuid', $inTenant('chart_of_accounts')]`
    - `lines.*.cost_center_id`: `['nullable', 'uuid', $inTenant('cost_centers')]`
    - `lines.*.period_number`: `['required', 'integer', 'min:1', 'max:12']`
    - `lines.*.amount`: `['required', 'decimal:0,4']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\GeneralLedger\Http\Resources\LedgerBudgetResource`
  - `id`: `(string) $this->id`
  - `fiscal_year_id`: `(string) $this->fiscal_year_id`
  - `name`: `$this->name`
  - `version`: `(int) $this->version`
  - `status`: `$this->status`
  - `notes`: `$this->notes`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(static fn(LedgerBudgetLine $line): array => ['account_id' => (string) $line->account_id, 'cost_center_id' => $line->cost_center_id, 'period_number' => (int) $line->period_number, 'amount' => (string) $line->amount])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'lines'`
- **Service / Action Calls**: `$this->budgets->setLines()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/general-ledger/budgets/{id}/new-version`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\LedgerBudgetController@newVersion`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 201, 401, 403, 404)
- **JsonResource**: `Modules\GeneralLedger\Http\Resources\LedgerBudgetResource`
  - `id`: `(string) $this->id`
  - `fiscal_year_id`: `(string) $this->fiscal_year_id`
  - `name`: `$this->name`
  - `version`: `(int) $this->version`
  - `status`: `$this->status`
  - `notes`: `$this->notes`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(static fn(LedgerBudgetLine $line): array => ['account_id' => (string) $line->account_id, 'cost_center_id' => $line->cost_center_id, 'period_number' => (int) $line->period_number, 'amount' => (string) $line->amount])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'lines'`
- **Service / Action Calls**: `$this->budgets->newVersion()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/budgets/{id}/rolling-forecast`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\LedgerBudgetController@rollingForecast`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `method`
  - `as_of_period` (default: `now(`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($this->budgets->rollingForecast($budget, max(0, min(12, (int) $request->query('as_of_period', now()->month))), $method))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'lines'`
- **Service / Action Calls**: `$this->budgets->rollingForecast()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/budgets/{id}/variance`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\LedgerBudgetController@variance`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `period_from` (default: `1`)
  - `period_to` (default: `12`)
  - `cost_center_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($this->budgets->variance($budget, max(1, (int) $request->query('period_from', 1)), min(12, (int) $request->query('period_to', 12)), $request->query('cost_center_id')))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'lines'`
- **Service / Action Calls**: `$this->budgets->variance()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/general-ledger/consolidation/account-mappings/{mappingId}`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\ConsolidationInputController@destroyAccountMapping`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `mappingId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, 'Account mapping deleted')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/general-ledger/consolidation/acquisitions/{acquisitionId}`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\ConsolidationInputController@destroyAcquisition`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `acquisitionId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, 'Acquisition deleted')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->inputs->deleteAcquisition()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/general-ledger/consolidation/acquisitions/{acquisitionId}/impairments`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\ConsolidationInputController@storeImpairment`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `acquisitionId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GeneralLedger\Http\Requests\StoreGoodwillImpairmentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `fiscal_year`: `['required', 'integer', 'between:1900,2200']`
    - `amount`: `['required', 'numeric', 'gt:0', 'decimal:0,4']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\GeneralLedger\Http\Resources\ConsolidationInputResource`
  - `__raw__`: `array_diff_key($this->resource->toArray(), array_flip(['tenant_id', 'deleted_at', 'created_at', 'updated_at']))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->inputs->addImpairment()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/consolidation/groups`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\ConsolidationGroupController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\GeneralLedger\Http\Resources\ConsolidationGroupResource`
  - `id`: `(string) $this->id`
  - `name`: `$this->name`
  - `group_currency`: `$this->group_currency`
  - `translation_reserve_code`: `$this->translation_reserve_code`
  - `consolidation_difference_code`: `$this->consolidation_difference_code`
  - `equity_method_result_code`: `$this->equity_method_result_code`
  - `equity_method_reserve_code`: `$this->equity_method_reserve_code`
  - `elimination_difference_policy`: `$this->elimination_difference_policy`
  - `goodwill_method`: `$this->goodwill_method`
  - `goodwill_amortisation_years`: `$this->goodwill_amortisation_years`
  - `require_account_mapping`: `(bool) $this->require_account_mapping`
  - `deferred_tax_on_unrealised_profit`: `(bool) $this->deferred_tax_on_unrealised_profit`
  - `unrealised_profit_tax_rate`: `$this->unrealised_profit_tax_rate`
  - `fair_value_first_year_rule`: `$this->fair_value_first_year_rule`
  - `goodwill_translation`: `$this->goodwill_translation`
  - `negative_goodwill_treatment`: `$this->negative_goodwill_treatment`
  - `synthetic_accounts`: `collect(ConsolidationGroup::SyntheticDefaults)->map(fn(string $default, string $role): string => $this->resource->syntheticCode($role))->all()`
  - `is_active`: `(bool) $this->is_active`
  - `notes`: `$this->notes`
  - `members`: `$this->whenLoaded('members', fn(): array => $this->members->map(static fn(ConsolidationMember $member): array => ['id' => (string) $member->id, 'member_tenant_id' => (string) $member->member_tenant_id, 'name' => $member->memberTenant->name, 'ownership_percentage' => (string) $member->ownership_percentage, 'consolidation_method' => $member->consolidation_method->value, 'is_parent' => (bool) $member->is_parent, 'holder_tenant_id' => $member->holder_tenant_id, 'fiscal_year_offset_months' => (int) $member->fiscal_year_offset_months, 'tax_rate' => $member->tax_rate, 'consolidation_basis' => $member->consolidation_basis])->all())`
  - `relations`: `IntercompanyRelationResource::collection($this->whenLoaded('relations'))`
  - **Nested Resource `Modules\GeneralLedger\Http\Resources\IntercompanyRelationResource`**:
    - `id`: `(string) $this->id`
    - `group_id`: `(string) $this->group_id`
    - `entity_a_tenant_id`: `(string) $this->entity_a_tenant_id`
    - `entity_b_tenant_id`: `(string) $this->entity_b_tenant_id`
    - `tolerance_amount`: `(string) $this->tolerance_amount`
    - `currency`: `$this->currency`
    - `description`: `$this->description`
    - `mappings`: `$this->whenLoaded('mappings', fn(): array => $this->mappings->map(static fn(IntercompanyAccountMapping $mapping): array => ['id' => (string) $mapping->id, 'mapping_type' => $mapping->mapping_type->value, 'account_a_id' => (string) $mapping->account_a_id, 'account_b_id' => $mapping->account_b_id === null ? null : (string) $mapping->account_b_id])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'members.memberTenant'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/general-ledger/consolidation/groups`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\ConsolidationGroupController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GeneralLedger\Http\Requests\StoreConsolidationGroupRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `['required', 'string', 'max:190', Rule::unique('gl_consolidation_groups', 'name')->where(static fn(Builder $query): Builder => $query->where('tenant_id', $tenantId)->whereNull('deleted_at'))]`
    - `group_currency`: `['required', 'string', 'size:3', 'alpha']`
    - `translation_reserve_code`: `['nullable', 'string', 'max:40']`
    - `consolidation_difference_code`: `['nullable', 'string', 'max:40']`
    - `equity_method_result_code`: `['nullable', 'string', 'max:40']`
    - `equity_method_reserve_code`: `['nullable', 'string', 'max:40']`
    - `elimination_difference_policy`: `['nullable', Rule::in(['keep_difference', 'post_to_difference_account'])]`
    - `goodwill_method`: `['nullable', Rule::in(['none', 'straight_line', 'impairment_only'])]`
    - `goodwill_amortisation_years`: `['nullable', 'integer', 'between:1,100']`
    - `require_account_mapping`: `['nullable', 'boolean']`
    - `synthetic_accounts`: `['nullable', 'array']`
    - `deferred_tax_on_unrealised_profit`: `['nullable', 'boolean']`
    - `unrealised_profit_tax_rate`: `['nullable', 'numeric', 'min:0', 'max:100', 'decimal:0,4']`
    - `fair_value_first_year_rule`: `['nullable', Rule::in(['pro_rata', 'full_year'])]`
    - `negative_goodwill_treatment`: `['nullable', Rule::in(['consolidation_reserve', 'immediate_income'])]`
    - `goodwill_translation`: `['nullable', Rule::in(['historical', 'closing'])]`
    - `synthetic_accounts.*`: `['string', 'max:40']`
    - `notes`: `['nullable', 'string', 'max:5000']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\GeneralLedger\Http\Resources\ConsolidationGroupResource`
  - `id`: `(string) $this->id`
  - `name`: `$this->name`
  - `group_currency`: `$this->group_currency`
  - `translation_reserve_code`: `$this->translation_reserve_code`
  - `consolidation_difference_code`: `$this->consolidation_difference_code`
  - `equity_method_result_code`: `$this->equity_method_result_code`
  - `equity_method_reserve_code`: `$this->equity_method_reserve_code`
  - `elimination_difference_policy`: `$this->elimination_difference_policy`
  - `goodwill_method`: `$this->goodwill_method`
  - `goodwill_amortisation_years`: `$this->goodwill_amortisation_years`
  - `require_account_mapping`: `(bool) $this->require_account_mapping`
  - `deferred_tax_on_unrealised_profit`: `(bool) $this->deferred_tax_on_unrealised_profit`
  - `unrealised_profit_tax_rate`: `$this->unrealised_profit_tax_rate`
  - `fair_value_first_year_rule`: `$this->fair_value_first_year_rule`
  - `goodwill_translation`: `$this->goodwill_translation`
  - `negative_goodwill_treatment`: `$this->negative_goodwill_treatment`
  - `synthetic_accounts`: `collect(ConsolidationGroup::SyntheticDefaults)->map(fn(string $default, string $role): string => $this->resource->syntheticCode($role))->all()`
  - `is_active`: `(bool) $this->is_active`
  - `notes`: `$this->notes`
  - `members`: `$this->whenLoaded('members', fn(): array => $this->members->map(static fn(ConsolidationMember $member): array => ['id' => (string) $member->id, 'member_tenant_id' => (string) $member->member_tenant_id, 'name' => $member->memberTenant->name, 'ownership_percentage' => (string) $member->ownership_percentage, 'consolidation_method' => $member->consolidation_method->value, 'is_parent' => (bool) $member->is_parent, 'holder_tenant_id' => $member->holder_tenant_id, 'fiscal_year_offset_months' => (int) $member->fiscal_year_offset_months, 'tax_rate' => $member->tax_rate, 'consolidation_basis' => $member->consolidation_basis])->all())`
  - `relations`: `IntercompanyRelationResource::collection($this->whenLoaded('relations'))`
  - **Nested Resource `Modules\GeneralLedger\Http\Resources\IntercompanyRelationResource`**:
    - `id`: `(string) $this->id`
    - `group_id`: `(string) $this->group_id`
    - `entity_a_tenant_id`: `(string) $this->entity_a_tenant_id`
    - `entity_b_tenant_id`: `(string) $this->entity_b_tenant_id`
    - `tolerance_amount`: `(string) $this->tolerance_amount`
    - `currency`: `$this->currency`
    - `description`: `$this->description`
    - `mappings`: `$this->whenLoaded('mappings', fn(): array => $this->mappings->map(static fn(IntercompanyAccountMapping $mapping): array => ['id' => (string) $mapping->id, 'mapping_type' => $mapping->mapping_type->value, 'account_a_id' => (string) $mapping->account_a_id, 'account_b_id' => $mapping->account_b_id === null ? null : (string) $mapping->account_b_id])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'members.memberTenant'`
- **Service / Action Calls**: `$this->groups->createGroup()`, `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/consolidation/groups/{id}`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\ConsolidationGroupController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\GeneralLedger\Http\Resources\ConsolidationGroupResource`
  - `id`: `(string) $this->id`
  - `name`: `$this->name`
  - `group_currency`: `$this->group_currency`
  - `translation_reserve_code`: `$this->translation_reserve_code`
  - `consolidation_difference_code`: `$this->consolidation_difference_code`
  - `equity_method_result_code`: `$this->equity_method_result_code`
  - `equity_method_reserve_code`: `$this->equity_method_reserve_code`
  - `elimination_difference_policy`: `$this->elimination_difference_policy`
  - `goodwill_method`: `$this->goodwill_method`
  - `goodwill_amortisation_years`: `$this->goodwill_amortisation_years`
  - `require_account_mapping`: `(bool) $this->require_account_mapping`
  - `deferred_tax_on_unrealised_profit`: `(bool) $this->deferred_tax_on_unrealised_profit`
  - `unrealised_profit_tax_rate`: `$this->unrealised_profit_tax_rate`
  - `fair_value_first_year_rule`: `$this->fair_value_first_year_rule`
  - `goodwill_translation`: `$this->goodwill_translation`
  - `negative_goodwill_treatment`: `$this->negative_goodwill_treatment`
  - `synthetic_accounts`: `collect(ConsolidationGroup::SyntheticDefaults)->map(fn(string $default, string $role): string => $this->resource->syntheticCode($role))->all()`
  - `is_active`: `(bool) $this->is_active`
  - `notes`: `$this->notes`
  - `members`: `$this->whenLoaded('members', fn(): array => $this->members->map(static fn(ConsolidationMember $member): array => ['id' => (string) $member->id, 'member_tenant_id' => (string) $member->member_tenant_id, 'name' => $member->memberTenant->name, 'ownership_percentage' => (string) $member->ownership_percentage, 'consolidation_method' => $member->consolidation_method->value, 'is_parent' => (bool) $member->is_parent, 'holder_tenant_id' => $member->holder_tenant_id, 'fiscal_year_offset_months' => (int) $member->fiscal_year_offset_months, 'tax_rate' => $member->tax_rate, 'consolidation_basis' => $member->consolidation_basis])->all())`
  - `relations`: `IntercompanyRelationResource::collection($this->whenLoaded('relations'))`
  - **Nested Resource `Modules\GeneralLedger\Http\Resources\IntercompanyRelationResource`**:
    - `id`: `(string) $this->id`
    - `group_id`: `(string) $this->group_id`
    - `entity_a_tenant_id`: `(string) $this->entity_a_tenant_id`
    - `entity_b_tenant_id`: `(string) $this->entity_b_tenant_id`
    - `tolerance_amount`: `(string) $this->tolerance_amount`
    - `currency`: `$this->currency`
    - `description`: `$this->description`
    - `mappings`: `$this->whenLoaded('mappings', fn(): array => $this->mappings->map(static fn(IntercompanyAccountMapping $mapping): array => ['id' => (string) $mapping->id, 'mapping_type' => $mapping->mapping_type->value, 'account_a_id' => (string) $mapping->account_a_id, 'account_b_id' => $mapping->account_b_id === null ? null : (string) $mapping->account_b_id])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['members.memberTenant', 'relations.mappings']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/general-ledger/consolidation/groups/{id}`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\ConsolidationGroupController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GeneralLedger\Http\Requests\UpdateConsolidationGroupRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `['sometimes', 'string', 'max:190', Rule::unique('gl_consolidation_groups', 'name')->ignore($this->route('id'))->where(static fn(Builder $query): Builder => $query->where('tenant_id', $tenantId)->whereNull('deleted_at'))]`
    - `group_currency`: `['sometimes', 'string', 'size:3', 'alpha']`
    - `translation_reserve_code`: `['sometimes', 'string', 'max:40']`
    - `consolidation_difference_code`: `['sometimes', 'string', 'max:40']`
    - `equity_method_result_code`: `['sometimes', 'string', 'max:40']`
    - `equity_method_reserve_code`: `['sometimes', 'string', 'max:40']`
    - `is_active`: `['sometimes', 'boolean']`
    - `elimination_difference_policy`: `['sometimes', Rule::in(['keep_difference', 'post_to_difference_account'])]`
    - `goodwill_method`: `['sometimes', Rule::in(['none', 'straight_line', 'impairment_only'])]`
    - `goodwill_amortisation_years`: `['nullable', 'integer', 'between:1,100']`
    - `require_account_mapping`: `['sometimes', 'boolean']`
    - `synthetic_accounts`: `['sometimes', 'array']`
    - `deferred_tax_on_unrealised_profit`: `['sometimes', 'boolean']`
    - `unrealised_profit_tax_rate`: `['nullable', 'numeric', 'min:0', 'max:100', 'decimal:0,4']`
    - `fair_value_first_year_rule`: `['sometimes', Rule::in(['pro_rata', 'full_year'])]`
    - `negative_goodwill_treatment`: `['sometimes', Rule::in(['consolidation_reserve', 'immediate_income'])]`
    - `goodwill_translation`: `['sometimes', Rule::in(['historical', 'closing'])]`
    - `synthetic_accounts.*`: `['string', 'max:40']`
    - `notes`: `['sometimes', 'nullable', 'string', 'max:5000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\GeneralLedger\Http\Resources\ConsolidationGroupResource`
  - `id`: `(string) $this->id`
  - `name`: `$this->name`
  - `group_currency`: `$this->group_currency`
  - `translation_reserve_code`: `$this->translation_reserve_code`
  - `consolidation_difference_code`: `$this->consolidation_difference_code`
  - `equity_method_result_code`: `$this->equity_method_result_code`
  - `equity_method_reserve_code`: `$this->equity_method_reserve_code`
  - `elimination_difference_policy`: `$this->elimination_difference_policy`
  - `goodwill_method`: `$this->goodwill_method`
  - `goodwill_amortisation_years`: `$this->goodwill_amortisation_years`
  - `require_account_mapping`: `(bool) $this->require_account_mapping`
  - `deferred_tax_on_unrealised_profit`: `(bool) $this->deferred_tax_on_unrealised_profit`
  - `unrealised_profit_tax_rate`: `$this->unrealised_profit_tax_rate`
  - `fair_value_first_year_rule`: `$this->fair_value_first_year_rule`
  - `goodwill_translation`: `$this->goodwill_translation`
  - `negative_goodwill_treatment`: `$this->negative_goodwill_treatment`
  - `synthetic_accounts`: `collect(ConsolidationGroup::SyntheticDefaults)->map(fn(string $default, string $role): string => $this->resource->syntheticCode($role))->all()`
  - `is_active`: `(bool) $this->is_active`
  - `notes`: `$this->notes`
  - `members`: `$this->whenLoaded('members', fn(): array => $this->members->map(static fn(ConsolidationMember $member): array => ['id' => (string) $member->id, 'member_tenant_id' => (string) $member->member_tenant_id, 'name' => $member->memberTenant->name, 'ownership_percentage' => (string) $member->ownership_percentage, 'consolidation_method' => $member->consolidation_method->value, 'is_parent' => (bool) $member->is_parent, 'holder_tenant_id' => $member->holder_tenant_id, 'fiscal_year_offset_months' => (int) $member->fiscal_year_offset_months, 'tax_rate' => $member->tax_rate, 'consolidation_basis' => $member->consolidation_basis])->all())`
  - `relations`: `IntercompanyRelationResource::collection($this->whenLoaded('relations'))`
  - **Nested Resource `Modules\GeneralLedger\Http\Resources\IntercompanyRelationResource`**:
    - `id`: `(string) $this->id`
    - `group_id`: `(string) $this->group_id`
    - `entity_a_tenant_id`: `(string) $this->entity_a_tenant_id`
    - `entity_b_tenant_id`: `(string) $this->entity_b_tenant_id`
    - `tolerance_amount`: `(string) $this->tolerance_amount`
    - `currency`: `$this->currency`
    - `description`: `$this->description`
    - `mappings`: `$this->whenLoaded('mappings', fn(): array => $this->mappings->map(static fn(IntercompanyAccountMapping $mapping): array => ['id' => (string) $mapping->id, 'mapping_type' => $mapping->mapping_type->value, 'account_a_id' => (string) $mapping->account_a_id, 'account_b_id' => $mapping->account_b_id === null ? null : (string) $mapping->account_b_id])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'members.memberTenant'`
- **Service / Action Calls**: `$this->groups->updateGroup()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/general-ledger/consolidation/groups/{id}`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\ConsolidationGroupController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, 'Consolidation group deleted')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->groups->deleteGroup()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/consolidation/groups/{id}/account-mappings`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\ConsolidationInputController@indexAccountMappings`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\GeneralLedger\Http\Resources\ConsolidationInputResource`
  - `__raw__`: `array_diff_key($this->resource->toArray(), array_flip(['tenant_id', 'deleted_at', 'created_at', 'updated_at']))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/general-ledger/consolidation/groups/{id}/account-mappings`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\ConsolidationInputController@storeAccountMapping`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GeneralLedger\Http\Requests\StoreConsolidationAccountMappingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `member_tenant_id`: `['required', 'uuid']`
    - `account_id`: `['required', 'uuid']`
    - `group_account_code`: `['required', 'string', 'max:40']`
    - `group_account_name`: `['nullable', 'string', 'max:255']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\GeneralLedger\Http\Resources\ConsolidationInputResource`
  - `__raw__`: `array_diff_key($this->resource->toArray(), array_flip(['tenant_id', 'deleted_at', 'created_at', 'updated_at']))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->inputs->addAccountMapping()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/consolidation/groups/{id}/acquisitions`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\ConsolidationInputController@indexAcquisitions`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\GeneralLedger\Http\Resources\ConsolidationInputResource`
  - `__raw__`: `array_diff_key($this->resource->toArray(), array_flip(['tenant_id', 'deleted_at', 'created_at', 'updated_at']))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['fairValueAdjustments', 'impairments']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/general-ledger/consolidation/groups/{id}/acquisitions`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\ConsolidationInputController@storeAcquisition`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GeneralLedger\Http\Requests\StoreConsolidationAcquisitionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `member_tenant_id`: `['required', 'uuid']`
    - `acquisition_date`: `['required', 'date']`
    - `cost`: `['nullable', 'numeric', 'decimal:0,4']`
    - `net_assets_at_acquisition`: `['required', 'numeric', 'decimal:0,4']`
    - `acquired_percentage`: `['nullable', 'numeric', 'gt:0', 'lte:100', 'decimal:0,4']`
    - `expected_future_charges`: `['nullable', 'numeric', 'gt:0', 'decimal:0,4']`
    - `provision_release_years`: `['nullable', 'integer', 'between:1,100', 'required_with:expected_future_charges']`
    - `input_currency`: `['nullable', 'string', 'size:3', 'alpha']`
    - `recognise_deferred_tax`: `['nullable', 'boolean']`
    - `deferred_tax_rate`: `['nullable', 'numeric', 'min:0', 'max:100', 'decimal:0,4']`
    - `fair_value_adjustments`: `['nullable', 'array', 'max:200']`
    - `fair_value_adjustments.*.account_code`: `['required', 'string', 'max:40']`
    - `fair_value_adjustments.*.account_name`: `['nullable', 'string', 'max:255']`
    - `fair_value_adjustments.*.account_type`: `['required', Rule::in(['asset', 'liability'])]`
    - `fair_value_adjustments.*.amount`: `['required', 'numeric', 'decimal:0,4']`
    - `fair_value_adjustments.*.useful_life_years`: `['nullable', 'integer', 'between:1,100']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\GeneralLedger\Http\Resources\ConsolidationInputResource`
  - `__raw__`: `array_diff_key($this->resource->toArray(), array_flip(['tenant_id', 'deleted_at', 'created_at', 'updated_at']))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->inputs->addAcquisition()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/consolidation/groups/{id}/intercompany-reconciliation`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\ConsolidationRunController@reconciliation`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GeneralLedger\Http\Requests\RunConsolidationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `fiscal_period_id`: `['required', 'uuid', Rule::exists('fiscal_periods', 'id')->where(static fn(Builder $query): Builder => $query->where('tenant_id', $tenantId)->whereNull('deleted_at'))]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($this->reconciliation->report($request->user(), $group, $period))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->reconciliation->report()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/consolidation/groups/{id}/intragroup-dividends`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\ConsolidationInputController@indexDividends`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\GeneralLedger\Http\Resources\ConsolidationInputResource`
  - `__raw__`: `array_diff_key($this->resource->toArray(), array_flip(['tenant_id', 'deleted_at', 'created_at', 'updated_at']))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/general-ledger/consolidation/groups/{id}/intragroup-dividends`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\ConsolidationInputController@storeDividend`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GeneralLedger\Http\Requests\StoreIntragroupDividendRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `payer_tenant_id`: `['required', 'uuid']`
    - `receiver_tenant_id`: `['required', 'uuid', 'different:payer_tenant_id']`
    - `dividend_date`: `['required', 'date']`
    - `amount`: `['required', 'numeric', 'gt:0', 'decimal:0,4']`
    - `income_account_id`: `['required', 'uuid']`
    - `equity_account_id`: `['required', 'uuid']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\GeneralLedger\Http\Resources\ConsolidationInputResource`
  - `__raw__`: `array_diff_key($this->resource->toArray(), array_flip(['tenant_id', 'deleted_at', 'created_at', 'updated_at']))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->inputs->addDividend()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/consolidation/groups/{id}/intragroup-transactions`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\ConsolidationInputController@indexTransactions`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\GeneralLedger\Http\Resources\ConsolidationInputResource`
  - `__raw__`: `array_diff_key($this->resource->toArray(), array_flip(['tenant_id', 'deleted_at', 'created_at', 'updated_at']))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/general-ledger/consolidation/groups/{id}/intragroup-transactions`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\ConsolidationInputController@storeTransaction`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GeneralLedger\Http\Requests\StoreIntragroupTransactionRequest`
  - `authorize()`: `return true;`
  - `prepareForValidation()`: `if (is_string($this->input('currency'))) {
    $this->merge(['currency' => strtoupper(trim($this->input('currency')))]);
}`
  - **Regole**:
    - `relation_id`: `['nullable', 'uuid']`
    - `seller_tenant_id`: `['required', 'uuid']`
    - `buyer_tenant_id`: `['required', 'uuid', 'different:seller_tenant_id']`
    - `asset_type`: `['required', Rule::in(['inventory', 'fixed_asset'])]`
    - `description`: `['nullable', 'string', 'max:255']`
    - `transaction_date`: `['required', 'date']`
    - `currency`: `['nullable', 'string', 'regex:/^[A-Z]{3}$/']`
    - `sale_price`: `['nullable', 'numeric', 'decimal:0,4']`
    - `seller_cost`: `['nullable', 'numeric', 'decimal:0,4']`
    - `margin_amount`: `['nullable', 'numeric', 'decimal:0,4']`
    - `remaining_percentage`: `['nullable', 'numeric', 'between:0,100', 'decimal:0,4']`
    - `opening_remaining_percentage`: `['nullable', 'numeric', 'between:0,100', 'decimal:0,4']`
    - `useful_life_years`: `['nullable', 'integer', 'between:1,100']`
    - `asset_account_id`: `['required', 'uuid']`
    - `profit_account_id`: `['required', 'uuid']`
    - `depreciation_account_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\GeneralLedger\Http\Resources\ConsolidationInputResource`
  - `__raw__`: `array_diff_key($this->resource->toArray(), array_flip(['tenant_id', 'deleted_at', 'created_at', 'updated_at']))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->inputs->addTransaction()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/general-ledger/consolidation/groups/{id}/members`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\ConsolidationGroupController@addMember`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GeneralLedger\Http\Requests\StoreConsolidationMemberRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `member_tenant_id`: `[$this->isMethod('POST') ? 'required' : 'prohibited', 'uuid']`
    - `ownership_percentage`: `['required', 'numeric', 'gt:0', 'lte:100', 'decimal:0,4']`
    - `consolidation_method`: `['required', Rule::enum(ConsolidationMethod::class)]`
    - `holder_tenant_id`: `['nullable', 'uuid']`
    - `fiscal_year_offset_months`: `['nullable', 'integer', 'between:-11,11']`
    - `consolidation_basis`: `['nullable', Rule::in(['own_year', 'interim_twelve_months'])]`
    - `tax_rate`: `['nullable', 'numeric', 'min:0', 'max:100', 'decimal:0,4']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\GeneralLedger\Http\Resources\ConsolidationGroupResource`
  - `id`: `(string) $this->id`
  - `name`: `$this->name`
  - `group_currency`: `$this->group_currency`
  - `translation_reserve_code`: `$this->translation_reserve_code`
  - `consolidation_difference_code`: `$this->consolidation_difference_code`
  - `equity_method_result_code`: `$this->equity_method_result_code`
  - `equity_method_reserve_code`: `$this->equity_method_reserve_code`
  - `elimination_difference_policy`: `$this->elimination_difference_policy`
  - `goodwill_method`: `$this->goodwill_method`
  - `goodwill_amortisation_years`: `$this->goodwill_amortisation_years`
  - `require_account_mapping`: `(bool) $this->require_account_mapping`
  - `deferred_tax_on_unrealised_profit`: `(bool) $this->deferred_tax_on_unrealised_profit`
  - `unrealised_profit_tax_rate`: `$this->unrealised_profit_tax_rate`
  - `fair_value_first_year_rule`: `$this->fair_value_first_year_rule`
  - `goodwill_translation`: `$this->goodwill_translation`
  - `negative_goodwill_treatment`: `$this->negative_goodwill_treatment`
  - `synthetic_accounts`: `collect(ConsolidationGroup::SyntheticDefaults)->map(fn(string $default, string $role): string => $this->resource->syntheticCode($role))->all()`
  - `is_active`: `(bool) $this->is_active`
  - `notes`: `$this->notes`
  - `members`: `$this->whenLoaded('members', fn(): array => $this->members->map(static fn(ConsolidationMember $member): array => ['id' => (string) $member->id, 'member_tenant_id' => (string) $member->member_tenant_id, 'name' => $member->memberTenant->name, 'ownership_percentage' => (string) $member->ownership_percentage, 'consolidation_method' => $member->consolidation_method->value, 'is_parent' => (bool) $member->is_parent, 'holder_tenant_id' => $member->holder_tenant_id, 'fiscal_year_offset_months' => (int) $member->fiscal_year_offset_months, 'tax_rate' => $member->tax_rate, 'consolidation_basis' => $member->consolidation_basis])->all())`
  - `relations`: `IntercompanyRelationResource::collection($this->whenLoaded('relations'))`
  - **Nested Resource `Modules\GeneralLedger\Http\Resources\IntercompanyRelationResource`**:
    - `id`: `(string) $this->id`
    - `group_id`: `(string) $this->group_id`
    - `entity_a_tenant_id`: `(string) $this->entity_a_tenant_id`
    - `entity_b_tenant_id`: `(string) $this->entity_b_tenant_id`
    - `tolerance_amount`: `(string) $this->tolerance_amount`
    - `currency`: `$this->currency`
    - `description`: `$this->description`
    - `mappings`: `$this->whenLoaded('mappings', fn(): array => $this->mappings->map(static fn(IntercompanyAccountMapping $mapping): array => ['id' => (string) $mapping->id, 'mapping_type' => $mapping->mapping_type->value, 'account_a_id' => (string) $mapping->account_a_id, 'account_b_id' => $mapping->account_b_id === null ? null : (string) $mapping->account_b_id])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'members.memberTenant'`
- **Service / Action Calls**: `$this->groups->addMember()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/general-ledger/consolidation/groups/{id}/members/{memberId}`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\ConsolidationGroupController@updateMember`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `id`, `memberId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GeneralLedger\Http\Requests\StoreConsolidationMemberRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `member_tenant_id`: `[$this->isMethod('POST') ? 'required' : 'prohibited', 'uuid']`
    - `ownership_percentage`: `['required', 'numeric', 'gt:0', 'lte:100', 'decimal:0,4']`
    - `consolidation_method`: `['required', Rule::enum(ConsolidationMethod::class)]`
    - `holder_tenant_id`: `['nullable', 'uuid']`
    - `fiscal_year_offset_months`: `['nullable', 'integer', 'between:-11,11']`
    - `consolidation_basis`: `['nullable', Rule::in(['own_year', 'interim_twelve_months'])]`
    - `tax_rate`: `['nullable', 'numeric', 'min:0', 'max:100', 'decimal:0,4']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\GeneralLedger\Http\Resources\ConsolidationGroupResource`
  - `id`: `(string) $this->id`
  - `name`: `$this->name`
  - `group_currency`: `$this->group_currency`
  - `translation_reserve_code`: `$this->translation_reserve_code`
  - `consolidation_difference_code`: `$this->consolidation_difference_code`
  - `equity_method_result_code`: `$this->equity_method_result_code`
  - `equity_method_reserve_code`: `$this->equity_method_reserve_code`
  - `elimination_difference_policy`: `$this->elimination_difference_policy`
  - `goodwill_method`: `$this->goodwill_method`
  - `goodwill_amortisation_years`: `$this->goodwill_amortisation_years`
  - `require_account_mapping`: `(bool) $this->require_account_mapping`
  - `deferred_tax_on_unrealised_profit`: `(bool) $this->deferred_tax_on_unrealised_profit`
  - `unrealised_profit_tax_rate`: `$this->unrealised_profit_tax_rate`
  - `fair_value_first_year_rule`: `$this->fair_value_first_year_rule`
  - `goodwill_translation`: `$this->goodwill_translation`
  - `negative_goodwill_treatment`: `$this->negative_goodwill_treatment`
  - `synthetic_accounts`: `collect(ConsolidationGroup::SyntheticDefaults)->map(fn(string $default, string $role): string => $this->resource->syntheticCode($role))->all()`
  - `is_active`: `(bool) $this->is_active`
  - `notes`: `$this->notes`
  - `members`: `$this->whenLoaded('members', fn(): array => $this->members->map(static fn(ConsolidationMember $member): array => ['id' => (string) $member->id, 'member_tenant_id' => (string) $member->member_tenant_id, 'name' => $member->memberTenant->name, 'ownership_percentage' => (string) $member->ownership_percentage, 'consolidation_method' => $member->consolidation_method->value, 'is_parent' => (bool) $member->is_parent, 'holder_tenant_id' => $member->holder_tenant_id, 'fiscal_year_offset_months' => (int) $member->fiscal_year_offset_months, 'tax_rate' => $member->tax_rate, 'consolidation_basis' => $member->consolidation_basis])->all())`
  - `relations`: `IntercompanyRelationResource::collection($this->whenLoaded('relations'))`
  - **Nested Resource `Modules\GeneralLedger\Http\Resources\IntercompanyRelationResource`**:
    - `id`: `(string) $this->id`
    - `group_id`: `(string) $this->group_id`
    - `entity_a_tenant_id`: `(string) $this->entity_a_tenant_id`
    - `entity_b_tenant_id`: `(string) $this->entity_b_tenant_id`
    - `tolerance_amount`: `(string) $this->tolerance_amount`
    - `currency`: `$this->currency`
    - `description`: `$this->description`
    - `mappings`: `$this->whenLoaded('mappings', fn(): array => $this->mappings->map(static fn(IntercompanyAccountMapping $mapping): array => ['id' => (string) $mapping->id, 'mapping_type' => $mapping->mapping_type->value, 'account_a_id' => (string) $mapping->account_a_id, 'account_b_id' => $mapping->account_b_id === null ? null : (string) $mapping->account_b_id])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'members.memberTenant'`
- **Service / Action Calls**: `$this->groups->updateMember()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/general-ledger/consolidation/groups/{id}/members/{memberId}`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\ConsolidationGroupController@removeMember`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `id`, `memberId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, 'Member removed')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->groups->removeMember()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/general-ledger/consolidation/groups/{id}/relations`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\ConsolidationGroupController@storeRelation`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GeneralLedger\Http\Requests\StoreIntercompanyRelationRequest`
  - `authorize()`: `return true;`
  - `prepareForValidation()`: `if (is_string($this->input('currency'))) {
    $this->merge(['currency' => strtoupper(trim($this->input('currency')))]);
}`
  - **Regole**:
    - `entity_a_tenant_id`: `['required', 'uuid']`
    - `entity_b_tenant_id`: `['required', 'uuid', 'different:entity_a_tenant_id']`
    - `tolerance_amount`: `['nullable', 'numeric', 'min:0', 'decimal:0,4']`
    - `currency`: `['nullable', 'string', 'regex:/^[A-Z]{3}$/']`
    - `description`: `['nullable', 'string', 'max:5000']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\GeneralLedger\Http\Resources\IntercompanyRelationResource`
  - `id`: `(string) $this->id`
  - `group_id`: `(string) $this->group_id`
  - `entity_a_tenant_id`: `(string) $this->entity_a_tenant_id`
  - `entity_b_tenant_id`: `(string) $this->entity_b_tenant_id`
  - `tolerance_amount`: `(string) $this->tolerance_amount`
  - `currency`: `$this->currency`
  - `description`: `$this->description`
  - `mappings`: `$this->whenLoaded('mappings', fn(): array => $this->mappings->map(static fn(IntercompanyAccountMapping $mapping): array => ['id' => (string) $mapping->id, 'mapping_type' => $mapping->mapping_type->value, 'account_a_id' => (string) $mapping->account_a_id, 'account_b_id' => $mapping->account_b_id === null ? null : (string) $mapping->account_b_id])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'mappings'`
- **Service / Action Calls**: `$this->groups->createRelation()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/consolidation/groups/{id}/runs`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\ConsolidationRunController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `fiscal_period_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\GeneralLedger\Http\Resources\ConsolidationRunResource`
  - `id`: `(string) $this->id`
  - `group_id`: `(string) $this->group_id`
  - `fiscal_period_id`: `(string) $this->fiscal_period_id`
  - `version`: `(int) $this->version`
  - `status`: `$this->status`
  - `group_currency`: `$this->group_currency`
  - `year_start`: `$this->year_start->toDateString()`
  - `period_start`: `$this->period_start->toDateString()`
  - `period_end`: `$this->period_end->toDateString()`
  - `input_fingerprint`: `$this->input_fingerprint`
  - `members`: `$this->members_snapshot`
  - `rates`: `$this->rates`
  - `warnings`: `$this->warnings`
  - `totals`: `$this->totals`
  - `locked_at`: `$this->locked_at?->toIso8601String()`
  - `locked_by`: `$this->locked_by`
  - `created_by`: `$this->created_by`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `adjustments`: `$this->whenLoaded('adjustments', fn(): array => $this->adjustments->map(static fn(ConsolidationAdjustment $adjustment): array => ['id' => (string) $adjustment->id, 'adjustment_type' => $adjustment->adjustment_type->value, 'relation_id' => $adjustment->relation_id, 'member_tenant_id' => $adjustment->member_tenant_id, 'description' => $adjustment->description, 'amount' => (string) $adjustment->amount, 'lines' => $adjustment->lines->map(static fn(ConsolidationAdjustmentLine $line): array => ['entity_tenant_id' => $line->entity_tenant_id, 'account_code' => $line->account_code, 'account_name' => $line->account_name, 'account_type' => $line->account_type, 'debit' => (string) $line->debit, 'credit' => (string) $line->credit])->all()])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->consolidation->assertCanRead()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/general-ledger/consolidation/groups/{id}/runs`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\ConsolidationRunController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GeneralLedger\Http\Requests\RunConsolidationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `fiscal_period_id`: `['required', 'uuid', Rule::exists('fiscal_periods', 'id')->where(static fn(Builder $query): Builder => $query->where('tenant_id', $tenantId)->whereNull('deleted_at'))]`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\GeneralLedger\Http\Resources\ConsolidationRunResource`
  - `id`: `(string) $this->id`
  - `group_id`: `(string) $this->group_id`
  - `fiscal_period_id`: `(string) $this->fiscal_period_id`
  - `version`: `(int) $this->version`
  - `status`: `$this->status`
  - `group_currency`: `$this->group_currency`
  - `year_start`: `$this->year_start->toDateString()`
  - `period_start`: `$this->period_start->toDateString()`
  - `period_end`: `$this->period_end->toDateString()`
  - `input_fingerprint`: `$this->input_fingerprint`
  - `members`: `$this->members_snapshot`
  - `rates`: `$this->rates`
  - `warnings`: `$this->warnings`
  - `totals`: `$this->totals`
  - `locked_at`: `$this->locked_at?->toIso8601String()`
  - `locked_by`: `$this->locked_by`
  - `created_by`: `$this->created_by`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `adjustments`: `$this->whenLoaded('adjustments', fn(): array => $this->adjustments->map(static fn(ConsolidationAdjustment $adjustment): array => ['id' => (string) $adjustment->id, 'adjustment_type' => $adjustment->adjustment_type->value, 'relation_id' => $adjustment->relation_id, 'member_tenant_id' => $adjustment->member_tenant_id, 'description' => $adjustment->description, 'amount' => (string) $adjustment->amount, 'lines' => $adjustment->lines->map(static fn(ConsolidationAdjustmentLine $line): array => ['entity_tenant_id' => $line->entity_tenant_id, 'account_code' => $line->account_code, 'account_name' => $line->account_name, 'account_type' => $line->account_type, 'debit' => (string) $line->debit, 'credit' => (string) $line->credit])->all()])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'adjustments.lines'`
- **Service / Action Calls**: `$this->consolidation->run()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/general-ledger/consolidation/intragroup-dividends/{dividendId}`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\ConsolidationInputController@destroyDividend`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `dividendId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, 'Intragroup dividend deleted')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/general-ledger/consolidation/intragroup-transactions/{transactionId}`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\ConsolidationInputController@destroyTransaction`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `transactionId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, 'Intragroup transaction deleted')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/general-ledger/consolidation/mappings/{mappingId}`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\ConsolidationGroupController@destroyMapping`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `mappingId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, 'Mapping deleted')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->groups->deleteMapping()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/general-ledger/consolidation/relations/{relationId}`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\ConsolidationGroupController@destroyRelation`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `relationId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, 'Intercompany relation deleted')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->groups->deleteRelation()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/general-ledger/consolidation/relations/{relationId}/mappings`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\ConsolidationGroupController@storeMapping`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `relationId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GeneralLedger\Http\Requests\StoreIntercompanyMappingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `mapping_type`: `['required', Rule::enum(IntercompanyMappingType::class)]`
    - `account_a_id`: `['required', 'uuid']`
    - `account_b_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\GeneralLedger\Http\Resources\IntercompanyRelationResource`
  - `id`: `(string) $this->id`
  - `group_id`: `(string) $this->group_id`
  - `entity_a_tenant_id`: `(string) $this->entity_a_tenant_id`
  - `entity_b_tenant_id`: `(string) $this->entity_b_tenant_id`
  - `tolerance_amount`: `(string) $this->tolerance_amount`
  - `currency`: `$this->currency`
  - `description`: `$this->description`
  - `mappings`: `$this->whenLoaded('mappings', fn(): array => $this->mappings->map(static fn(IntercompanyAccountMapping $mapping): array => ['id' => (string) $mapping->id, 'mapping_type' => $mapping->mapping_type->value, 'account_a_id' => (string) $mapping->account_a_id, 'account_b_id' => $mapping->account_b_id === null ? null : (string) $mapping->account_b_id])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'mappings'`
- **Service / Action Calls**: `$this->groups->addMapping()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/consolidation/runs/{runId}`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\ConsolidationRunController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `runId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\GeneralLedger\Http\Resources\ConsolidationRunResource`
  - `id`: `(string) $this->id`
  - `group_id`: `(string) $this->group_id`
  - `fiscal_period_id`: `(string) $this->fiscal_period_id`
  - `version`: `(int) $this->version`
  - `status`: `$this->status`
  - `group_currency`: `$this->group_currency`
  - `year_start`: `$this->year_start->toDateString()`
  - `period_start`: `$this->period_start->toDateString()`
  - `period_end`: `$this->period_end->toDateString()`
  - `input_fingerprint`: `$this->input_fingerprint`
  - `members`: `$this->members_snapshot`
  - `rates`: `$this->rates`
  - `warnings`: `$this->warnings`
  - `totals`: `$this->totals`
  - `locked_at`: `$this->locked_at?->toIso8601String()`
  - `locked_by`: `$this->locked_by`
  - `created_by`: `$this->created_by`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `adjustments`: `$this->whenLoaded('adjustments', fn(): array => $this->adjustments->map(static fn(ConsolidationAdjustment $adjustment): array => ['id' => (string) $adjustment->id, 'adjustment_type' => $adjustment->adjustment_type->value, 'relation_id' => $adjustment->relation_id, 'member_tenant_id' => $adjustment->member_tenant_id, 'description' => $adjustment->description, 'amount' => (string) $adjustment->amount, 'lines' => $adjustment->lines->map(static fn(ConsolidationAdjustmentLine $line): array => ['entity_tenant_id' => $line->entity_tenant_id, 'account_code' => $line->account_code, 'account_name' => $line->account_name, 'account_type' => $line->account_type, 'debit' => (string) $line->debit, 'credit' => (string) $line->credit])->all()])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'adjustments.lines'`
- **Service / Action Calls**: `$this->consolidation->assertCanReadRun()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/general-ledger/consolidation/runs/{runId}`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\ConsolidationRunController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `runId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, 'Consolidation run deleted')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->consolidation->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/consolidation/runs/{runId}/balance-sheet`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\ConsolidationRunController@balanceSheet`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `runId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($this->statements->balanceSheet($request->user(), ConsolidationRun::query()->findOrFail($runId)))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->statements->balanceSheet()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/consolidation/runs/{runId}/goodwill-schedule`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\ConsolidationRunController@goodwillSchedule`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `runId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($this->goodwillSchedule->forRun($request->user(), ConsolidationRun::query()->findOrFail($runId)))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->goodwillSchedule->forRun()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/consolidation/runs/{runId}/income-statement`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\ConsolidationRunController@incomeStatement`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `runId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($this->statements->incomeStatement($request->user(), ConsolidationRun::query()->findOrFail($runId)))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->statements->incomeStatement()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/general-ledger/consolidation/runs/{runId}/lock`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\ConsolidationRunController@lock`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `runId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\GeneralLedger\Http\Resources\ConsolidationRunResource`
  - `id`: `(string) $this->id`
  - `group_id`: `(string) $this->group_id`
  - `fiscal_period_id`: `(string) $this->fiscal_period_id`
  - `version`: `(int) $this->version`
  - `status`: `$this->status`
  - `group_currency`: `$this->group_currency`
  - `year_start`: `$this->year_start->toDateString()`
  - `period_start`: `$this->period_start->toDateString()`
  - `period_end`: `$this->period_end->toDateString()`
  - `input_fingerprint`: `$this->input_fingerprint`
  - `members`: `$this->members_snapshot`
  - `rates`: `$this->rates`
  - `warnings`: `$this->warnings`
  - `totals`: `$this->totals`
  - `locked_at`: `$this->locked_at?->toIso8601String()`
  - `locked_by`: `$this->locked_by`
  - `created_by`: `$this->created_by`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `adjustments`: `$this->whenLoaded('adjustments', fn(): array => $this->adjustments->map(static fn(ConsolidationAdjustment $adjustment): array => ['id' => (string) $adjustment->id, 'adjustment_type' => $adjustment->adjustment_type->value, 'relation_id' => $adjustment->relation_id, 'member_tenant_id' => $adjustment->member_tenant_id, 'description' => $adjustment->description, 'amount' => (string) $adjustment->amount, 'lines' => $adjustment->lines->map(static fn(ConsolidationAdjustmentLine $line): array => ['entity_tenant_id' => $line->entity_tenant_id, 'account_code' => $line->account_code, 'account_name' => $line->account_name, 'account_type' => $line->account_type, 'debit' => (string) $line->debit, 'credit' => (string) $line->credit])->all()])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->consolidation->lock()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/consolidation/runs/{runId}/reclassified`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\ConsolidationRunController@reclassified`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `runId`
- **Query/Input Estratti**:
  - `scheme_id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `scheme_id`: `['required', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($this->statements->reclassified($request->user(), ConsolidationRun::query()->findOrFail($runId), $scheme))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->statements->reclassified()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/consolidation/runs/{runId}/trial-balance`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\ConsolidationRunController@trialBalance`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `runId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($this->statements->trialBalance($request->user(), ConsolidationRun::query()->findOrFail($runId)))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->statements->trialBalance()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/consolidation/runs/{runId}/verify`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\ConsolidationRunController@verify`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\GeneralLedger\Http\Middleware\RejectApiKeyAccess`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `runId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($this->consolidation->verify($request->user(), ConsolidationRun::query()->findOrFail($runId)))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->consolidation->verify()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/cost-centers`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\DimensionController@indexCostCenters`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno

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

### `POST /api/v1/general-ledger/cost-centers`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\DimensionController@storeCostCenter`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GeneralLedger\Http\Requests\StoreDimensionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$required, 'string', 'max:50', Rule::unique($table, 'code')->where('tenant_id', app(TenantContext::class)->getTenantId())->whereNull('deleted_at')->ignore($id)]`
    - `name`: `[$required, 'string', 'max:255']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/general-ledger/cost-centers/{id}`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\DimensionController@updateCostCenter`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GeneralLedger\Http\Requests\StoreDimensionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$required, 'string', 'max:50', Rule::unique($table, 'code')->where('tenant_id', app(TenantContext::class)->getTenantId())->whereNull('deleted_at')->ignore($id)]`
    - `name`: `[$required, 'string', 'max:255']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/de/datev/export`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\CountryVatReturnController@datev`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `from`: `['required', 'date_format:Y-m-d']`
  - `to`: `['required', 'date_format:Y-m-d', 'after_or_equal:from']`
  - `consultant_number`: `['nullable', 'integer', 'min:1', 'max:9999999']`
  - `client_number`: `['nullable', 'integer', 'min:1', 'max:99999']`
  - `account_length`: `['nullable', 'integer', 'min:4', 'max:8']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewReturns', VatSettlement::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/de/ustva`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\CountryVatReturnController@ustva`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $this->returns->ustva($this->tenantId(), $from, $to)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->returns->ustva()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/de/ustva/export`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\CountryVatReturnController@ustvaExport`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->returns->ustva()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/enasarco/parameters`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\EnasarcoController@parameters`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $parameters])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewRegisters', VatSettlement::class`
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/general-ledger/enasarco/parameters`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\EnasarcoController@saveParameter`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `year`: `['required', 'integer', 'min:2000', 'max:2100']`
  - `agent_type`: `['required', Rule::in(EnasarcoParameter::AGENT_TYPES)]`
  - `rate_percent`: `['required', 'numeric', 'gt:0', 'max:100']`
  - `agent_share_percent`: `['required', 'numeric', 'gt:0', 'max:100']`
  - `annual_ceiling`: `['required', 'numeric', 'gt:0']`
  - `minimum_contribution`: `['sometimes', 'numeric', 'min:0']`
  - `source`: `['required', 'string', 'max:255']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $parameter])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'calculate', VatSettlement::class`
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/enasarco/principal-statements`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\EnasarcoController@principalStatements`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `year`: `['required', 'integer', 'min:2000', 'max:2100']`
  - `quarter`: `['required', 'integer', 'min:1', 'max:4']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewRegisters', VatSettlement::class`
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/general-ledger/enasarco/principal-statements`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\EnasarcoController@generatePrincipalStatement`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `year`: `['required', 'integer', 'min:2000', 'max:2100']`
  - `quarter`: `['required', 'integer', 'min:1', 'max:4']`
  - `agent_type`: `['required', Rule::in(EnasarcoParameter::AGENT_TYPES)]`
  - `agent_types`: `['sometimes', 'array']`
  - `agent_types.*`: `['required', Rule::in(EnasarcoParameter::AGENT_TYPES)]`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'calculate', VatSettlement::class`
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (FiscalPeriodException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/enasarco/summary`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\EnasarcoController@summary`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `year`: `['required', 'integer', 'min:2000', 'max:2100']`
  - `quarter`: `['nullable', 'integer', 'min:1', 'max:4']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->summaries->summary((string) $this->tenantContext->getTenantId(), (int) $validated['year'], isset($validated['quarter']) ? (int) $validated['quarter'] : null)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewRegisters', VatSettlement::class`
- **Service / Action Calls**: `$this->summaries->summary()`, `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/es/modelo-303`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\CountryVatReturnController@modelo303`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $this->returns->modelo303($this->tenantId(), $from, $to, $credit)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->returns->modelo303()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/es/modelo-303/export`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\CountryVatReturnController@modelo303Export`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->returns->modelo303()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/es/modelo-390`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\CountryVatReturnController@modelo390`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `year`: `['required', 'integer', 'min:2000', 'max:2100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->returns->modelo390($this->tenantId(), (int) $validated['year'])])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewReturns', VatSettlement::class`
- **Service / Action Calls**: `$this->returns->modelo390()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/fec/export`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\LocalizationPackController@fec`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `fiscal_year_id`: `['required', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewRegisters', VatSettlement::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/financial-statements/balance-sheet`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\FinancialStatementController@balanceSheet`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `fiscal_period_id`
  - `presentation_currency`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $data])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`, `$this->statementService->generateBalanceSheet()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!$tenantId)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/financial-statements/cash-flow`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\FinancialStatementController@cashFlow`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `fiscal_period_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $data])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`, `$this->statementService->generateCashFlowPreparation()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!$tenantId)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/financial-statements/cash-flow-statement`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\FinancialAnalysisController@cashFlow`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `fiscal_year_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($this->statements->cashFlowStatement($this->tenantId(), (string) $request->query('fiscal_year_id')))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->statements->cashFlowStatement()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/financial-statements/comparative`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\FinancialAnalysisController@comparative`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `fiscal_year_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($this->statements->comparativeStatements($this->tenantId(), (string) $request->query('fiscal_year_id')))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->statements->comparativeStatements()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/financial-statements/income-statement`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\FinancialStatementController@incomeStatement`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `fiscal_period_id`
  - `presentation_currency`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $data])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`, `$this->statementService->generateIncomeStatement()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!$tenantId)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/financial-statements/ratios`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\FinancialAnalysisController@ratios`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `fiscal_year_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($this->statements->financialRatios($this->tenantId(), (string) $request->query('fiscal_year_id')))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->statements->financialRatios()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/financial-statements/reclassified`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\FinancialAnalysisController@reclassified`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `scheme_id`
  - `fiscal_year_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($this->statements->reclassifiedStatement($this->tenantId(), (string) $request->query('scheme_id'), (string) $request->query('fiscal_year_id')))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->statements->reclassifiedStatement()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/financial-statements/swiss-anhang/{fiscalYearId}`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\FinancialStatementController@swissAnhang`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `fiscalYearId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['success' => true, 'data' => $this->swissAnhangService->getForFiscalYear((string) $tenantId, $fiscalYearId)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`, `$this->swissAnhangService->getForFiscalYear()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!$tenantId)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/general-ledger/financial-statements/swiss-anhang/{fiscalYearId}`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\FinancialStatementController@updateSwissAnhang`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `fiscalYearId`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `fte_band`: `['sometimes', 'nullable', 'string', 'in:' . implode(',', SwissAnhangService::ALLOWED_FTE_BANDS)]`
  - `valuation_principles`: `['sometimes', 'nullable']`
  - `pledged_assets_amount`: `['sometimes', 'nullable', 'numeric', 'min:0']`
  - `pledged_assets_details`: `['sometimes', 'nullable', 'string', 'max:5000']`
  - `leasing_commitments_amount`: `['sometimes', 'nullable', 'numeric', 'min:0']`
  - `leasing_commitments_details`: `['sometimes', 'nullable', 'string', 'max:5000']`
  - `pension_fund_liabilities_amount`: `['sometimes', 'nullable', 'numeric', 'min:0']`
  - `pension_fund_liabilities_details`: `['sometimes', 'nullable', 'string', 'max:5000']`
  - `fire_insurance_values`: `['sometimes', 'nullable', 'array']`
  - `subsequent_events`: `['sometimes', 'nullable', 'string', 'max:10000']`
  - `auditor_fees_audit`: `['sometimes', 'nullable', 'numeric', 'min:0']`
  - `auditor_fees_other`: `['sometimes', 'nullable', 'numeric', 'min:0']`
  - `extra_disclosures`: `['sometimes', 'nullable', 'array']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['success' => true, 'data' => $this->swissAnhangService->upsertForFiscalYear((string) $tenantId, $fiscalYearId, $validated, $request->user()?->id !== null ? (string) $request->user()->id : null)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`, `$this->swissAnhangService->upsertForFiscalYear()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!$tenantId)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/financial-statements/trial-balance`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\FinancialStatementController@trialBalance`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `fiscal_period_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $data])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`, `$this->statementService->generateTrialBalance()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!$tenantId)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/fiscal-periods`

- **Route Name**: `fiscal-periods.index`
- **Action**: `Modules\GeneralLedger\Http\Controllers\FiscalPeriodController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `fiscal_year_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\GeneralLedger\Http\Resources\FiscalPeriodResource`
  - `id`: `(string) $this->id`
  - `tenant_id`: `(string) $this->tenant_id`
  - `fiscal_year_id`: `(string) $this->fiscal_year_id`
  - `period_number`: `(int) $this->period_number`
  - `period_name`: `$this->period_name`
  - `start_date`: `$this->start_date?->toDateString()`
  - `end_date`: `$this->end_date?->toDateString()`
  - `status`: `$this->status`
  - `is_fiduciary_locked`: `$this->status === 'locked_by_fiduciary' || $this->fiduciary_locked_at !== null`
  - `fiduciary_locked_at`: `LedgerDateFormat::instant($this->resource->getAttribute('fiduciary_locked_at'))`
  - `fiduciary_locked_by`: `$this->resource->getAttribute('fiduciary_locked_by')`
  - `fiduciary_lock_reason`: `$this->resource->getAttribute('fiduciary_lock_reason')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!$tenantId)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/general-ledger/fiscal-periods`

- **Route Name**: `fiscal-periods.store`
- **Action**: `Modules\GeneralLedger\Http\Controllers\FiscalPeriodController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GeneralLedger\Http\Requests\StoreFiscalPeriodRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `fiscal_year_id`: `['required', 'uuid', $this->tenantExists('fiscal_years')]`
    - `period_number`: `['required', 'integer', 'between:1,13']`
    - `period_name`: `['required', 'string', 'max:100']`
    - `start_date`: `['required', 'date']`
    - `end_date`: `['required', 'date', 'after:start_date']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\GeneralLedger\Http\Resources\FiscalPeriodResource`
  - `id`: `(string) $this->id`
  - `tenant_id`: `(string) $this->tenant_id`
  - `fiscal_year_id`: `(string) $this->fiscal_year_id`
  - `period_number`: `(int) $this->period_number`
  - `period_name`: `$this->period_name`
  - `start_date`: `$this->start_date?->toDateString()`
  - `end_date`: `$this->end_date?->toDateString()`
  - `status`: `$this->status`
  - `is_fiduciary_locked`: `$this->status === 'locked_by_fiduciary' || $this->fiduciary_locked_at !== null`
  - `fiduciary_locked_at`: `LedgerDateFormat::instant($this->resource->getAttribute('fiduciary_locked_at'))`
  - `fiduciary_locked_by`: `$this->resource->getAttribute('fiduciary_locked_by')`
  - `fiduciary_lock_reason`: `$this->resource->getAttribute('fiduciary_lock_reason')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', FiscalPeriod::class`
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!$tenantId)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/fiscal-periods/{fiscal_period}`

- **Route Name**: `fiscal-periods.show`
- **Action**: `Modules\GeneralLedger\Http\Controllers\FiscalPeriodController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `fiscal_period`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\GeneralLedger\Http\Resources\FiscalPeriodResource`
  - `id`: `(string) $this->id`
  - `tenant_id`: `(string) $this->tenant_id`
  - `fiscal_year_id`: `(string) $this->fiscal_year_id`
  - `period_number`: `(int) $this->period_number`
  - `period_name`: `$this->period_name`
  - `start_date`: `$this->start_date?->toDateString()`
  - `end_date`: `$this->end_date?->toDateString()`
  - `status`: `$this->status`
  - `is_fiduciary_locked`: `$this->status === 'locked_by_fiduciary' || $this->fiduciary_locked_at !== null`
  - `fiduciary_locked_at`: `LedgerDateFormat::instant($this->resource->getAttribute('fiduciary_locked_at'))`
  - `fiduciary_locked_by`: `$this->resource->getAttribute('fiduciary_locked_by')`
  - `fiduciary_lock_reason`: `$this->resource->getAttribute('fiduciary_lock_reason')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $period`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/general-ledger/fiscal-periods/{id}/close`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\FiscalPeriodController@closePeriod`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\GeneralLedger\Http\Resources\FiscalPeriodResource`
  - `id`: `(string) $this->id`
  - `tenant_id`: `(string) $this->tenant_id`
  - `fiscal_year_id`: `(string) $this->fiscal_year_id`
  - `period_number`: `(int) $this->period_number`
  - `period_name`: `$this->period_name`
  - `start_date`: `$this->start_date?->toDateString()`
  - `end_date`: `$this->end_date?->toDateString()`
  - `status`: `$this->status`
  - `is_fiduciary_locked`: `$this->status === 'locked_by_fiduciary' || $this->fiduciary_locked_at !== null`
  - `fiduciary_locked_at`: `LedgerDateFormat::instant($this->resource->getAttribute('fiduciary_locked_at'))`
  - `fiduciary_locked_by`: `$this->resource->getAttribute('fiduciary_locked_by')`
  - `fiduciary_lock_reason`: `$this->resource->getAttribute('fiduciary_lock_reason')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $period`
- **Service / Action Calls**: `$this->closingService->closePeriod()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!$user)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/fiscal-periods/{id}/close-checklist`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\PeriodCloseController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($checklist)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->checklist->checklist()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/general-ledger/fiscal-periods/{id}/close-tasks`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\PeriodCloseController@storeTask`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GeneralLedger\Http\Requests\StorePeriodCloseTaskRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `title`: `['required', 'string', 'max:190']`
    - `description`: `['nullable', 'string', 'max:1000']`
    - `is_blocking`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **Inline Response**: `successResponse($this->task($task), 'Close task added', Response::HTTP_CREATED)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->checklist->addTask()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/general-ledger/fiscal-periods/{id}/close-tasks/{taskId}/status`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\PeriodCloseController@updateTaskStatus`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `id`, `taskId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GeneralLedger\Http\Requests\UpdatePeriodCloseTaskStatusRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `status`: `['required', 'in:open,done,waived']`
    - `note`: `['nullable', 'required_if:status,waived', 'string', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($this->task($task), 'Close task updated')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->checklist->setTaskStatus()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/general-ledger/fiscal-periods/{id}/reopen`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\FiscalPeriodController@reopenPeriod`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\GeneralLedger\Http\Resources\FiscalPeriodResource`
  - `id`: `(string) $this->id`
  - `tenant_id`: `(string) $this->tenant_id`
  - `fiscal_year_id`: `(string) $this->fiscal_year_id`
  - `period_number`: `(int) $this->period_number`
  - `period_name`: `$this->period_name`
  - `start_date`: `$this->start_date?->toDateString()`
  - `end_date`: `$this->end_date?->toDateString()`
  - `status`: `$this->status`
  - `is_fiduciary_locked`: `$this->status === 'locked_by_fiduciary' || $this->fiduciary_locked_at !== null`
  - `fiduciary_locked_at`: `LedgerDateFormat::instant($this->resource->getAttribute('fiduciary_locked_at'))`
  - `fiduciary_locked_by`: `$this->resource->getAttribute('fiduciary_locked_by')`
  - `fiduciary_lock_reason`: `$this->resource->getAttribute('fiduciary_lock_reason')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $period`
- **Service / Action Calls**: `$this->closingService->reopenPeriod()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!$user)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/fiscal-years`

- **Route Name**: `fiscal-years.index`
- **Action**: `Modules\GeneralLedger\Http\Controllers\FiscalYearController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `per_page` (default: `1000`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\GeneralLedger\Http\Resources\FiscalYearResource`
  - `id`: `(string) $this->id`
  - `tenant_id`: `(string) $this->tenant_id`
  - `year_code`: `$this->year_code`
  - `start_date`: `$this->start_date?->toDateString()`
  - `end_date`: `$this->end_date?->toDateString()`
  - `status`: `$this->status`
  - `is_locked`: `(bool) $this->is_locked`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `reopened_at`: `$this->reopened_at?->toIso8601String()`
  - `reopened_by`: `$this->reopened_by`
  - `reopen_reason`: `$this->reopen_reason`
  - `agm_approved_at`: `$this->agm_approved_at?->toIso8601String()`
  - `agm_approved_by`: `$this->agm_approved_by`
  - `agm_resolution_reference`: `$this->agm_resolution_reference`
  - `periods`: `FiscalPeriodResource::collection($this->whenLoaded('periods'))`
  - **Nested Resource `Modules\GeneralLedger\Http\Resources\FiscalPeriodResource`**:
    - `id`: `(string) $this->id`
    - `tenant_id`: `(string) $this->tenant_id`
    - `fiscal_year_id`: `(string) $this->fiscal_year_id`
    - `period_number`: `(int) $this->period_number`
    - `period_name`: `$this->period_name`
    - `start_date`: `$this->start_date?->toDateString()`
    - `end_date`: `$this->end_date?->toDateString()`
    - `status`: `$this->status`
    - `is_fiduciary_locked`: `$this->status === 'locked_by_fiduciary' || $this->fiduciary_locked_at !== null`
    - `fiduciary_locked_at`: `LedgerDateFormat::instant($this->resource->getAttribute('fiduciary_locked_at'))`
    - `fiduciary_locked_by`: `$this->resource->getAttribute('fiduciary_locked_by')`
    - `fiduciary_lock_reason`: `$this->resource->getAttribute('fiduciary_lock_reason')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'periods'`
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!$tenantId)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/general-ledger/fiscal-years`

- **Route Name**: `fiscal-years.store`
- **Action**: `Modules\GeneralLedger\Http\Controllers\FiscalYearController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GeneralLedger\Http\Requests\StoreFiscalYearRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `year_code`: `['required', 'string', 'max:20']`
    - `start_date`: `['required', 'date']`
    - `end_date`: `['required', 'date', 'after:start_date']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\GeneralLedger\Http\Resources\FiscalYearResource`
  - `id`: `(string) $this->id`
  - `tenant_id`: `(string) $this->tenant_id`
  - `year_code`: `$this->year_code`
  - `start_date`: `$this->start_date?->toDateString()`
  - `end_date`: `$this->end_date?->toDateString()`
  - `status`: `$this->status`
  - `is_locked`: `(bool) $this->is_locked`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `reopened_at`: `$this->reopened_at?->toIso8601String()`
  - `reopened_by`: `$this->reopened_by`
  - `reopen_reason`: `$this->reopen_reason`
  - `agm_approved_at`: `$this->agm_approved_at?->toIso8601String()`
  - `agm_approved_by`: `$this->agm_approved_by`
  - `agm_resolution_reference`: `$this->agm_resolution_reference`
  - `periods`: `FiscalPeriodResource::collection($this->whenLoaded('periods'))`
  - **Nested Resource `Modules\GeneralLedger\Http\Resources\FiscalPeriodResource`**:
    - `id`: `(string) $this->id`
    - `tenant_id`: `(string) $this->tenant_id`
    - `fiscal_year_id`: `(string) $this->fiscal_year_id`
    - `period_number`: `(int) $this->period_number`
    - `period_name`: `$this->period_name`
    - `start_date`: `$this->start_date?->toDateString()`
    - `end_date`: `$this->end_date?->toDateString()`
    - `status`: `$this->status`
    - `is_fiduciary_locked`: `$this->status === 'locked_by_fiduciary' || $this->fiduciary_locked_at !== null`
    - `fiduciary_locked_at`: `LedgerDateFormat::instant($this->resource->getAttribute('fiduciary_locked_at'))`
    - `fiduciary_locked_by`: `$this->resource->getAttribute('fiduciary_locked_by')`
    - `fiduciary_lock_reason`: `$this->resource->getAttribute('fiduciary_lock_reason')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', FiscalYear::class`
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!$tenantId)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/fiscal-years/{fiscal_year}`

- **Route Name**: `fiscal-years.show`
- **Action**: `Modules\GeneralLedger\Http\Controllers\FiscalYearController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `fiscal_year`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\GeneralLedger\Http\Resources\FiscalYearResource`
  - `id`: `(string) $this->id`
  - `tenant_id`: `(string) $this->tenant_id`
  - `year_code`: `$this->year_code`
  - `start_date`: `$this->start_date?->toDateString()`
  - `end_date`: `$this->end_date?->toDateString()`
  - `status`: `$this->status`
  - `is_locked`: `(bool) $this->is_locked`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `reopened_at`: `$this->reopened_at?->toIso8601String()`
  - `reopened_by`: `$this->reopened_by`
  - `reopen_reason`: `$this->reopen_reason`
  - `agm_approved_at`: `$this->agm_approved_at?->toIso8601String()`
  - `agm_approved_by`: `$this->agm_approved_by`
  - `agm_resolution_reference`: `$this->agm_resolution_reference`
  - `periods`: `FiscalPeriodResource::collection($this->whenLoaded('periods'))`
  - **Nested Resource `Modules\GeneralLedger\Http\Resources\FiscalPeriodResource`**:
    - `id`: `(string) $this->id`
    - `tenant_id`: `(string) $this->tenant_id`
    - `fiscal_year_id`: `(string) $this->fiscal_year_id`
    - `period_number`: `(int) $this->period_number`
    - `period_name`: `$this->period_name`
    - `start_date`: `$this->start_date?->toDateString()`
    - `end_date`: `$this->end_date?->toDateString()`
    - `status`: `$this->status`
    - `is_fiduciary_locked`: `$this->status === 'locked_by_fiduciary' || $this->fiduciary_locked_at !== null`
    - `fiduciary_locked_at`: `LedgerDateFormat::instant($this->resource->getAttribute('fiduciary_locked_at'))`
    - `fiduciary_locked_by`: `$this->resource->getAttribute('fiduciary_locked_by')`
    - `fiduciary_lock_reason`: `$this->resource->getAttribute('fiduciary_lock_reason')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $year`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/general-ledger/fiscal-years/{id}/approve-agm`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\FiscalYearController@approveAgm`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `resolution_reference`: `['nullable', 'string', 'max:190']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\GeneralLedger\Http\Resources\FiscalYearResource`
  - `id`: `(string) $this->id`
  - `tenant_id`: `(string) $this->tenant_id`
  - `year_code`: `$this->year_code`
  - `start_date`: `$this->start_date?->toDateString()`
  - `end_date`: `$this->end_date?->toDateString()`
  - `status`: `$this->status`
  - `is_locked`: `(bool) $this->is_locked`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `reopened_at`: `$this->reopened_at?->toIso8601String()`
  - `reopened_by`: `$this->reopened_by`
  - `reopen_reason`: `$this->reopen_reason`
  - `agm_approved_at`: `$this->agm_approved_at?->toIso8601String()`
  - `agm_approved_by`: `$this->agm_approved_by`
  - `agm_resolution_reference`: `$this->agm_resolution_reference`
  - `periods`: `FiscalPeriodResource::collection($this->whenLoaded('periods'))`
  - **Nested Resource `Modules\GeneralLedger\Http\Resources\FiscalPeriodResource`**:
    - `id`: `(string) $this->id`
    - `tenant_id`: `(string) $this->tenant_id`
    - `fiscal_year_id`: `(string) $this->fiscal_year_id`
    - `period_number`: `(int) $this->period_number`
    - `period_name`: `$this->period_name`
    - `start_date`: `$this->start_date?->toDateString()`
    - `end_date`: `$this->end_date?->toDateString()`
    - `status`: `$this->status`
    - `is_fiduciary_locked`: `$this->status === 'locked_by_fiduciary' || $this->fiduciary_locked_at !== null`
    - `fiduciary_locked_at`: `LedgerDateFormat::instant($this->resource->getAttribute('fiduciary_locked_at'))`
    - `fiduciary_locked_by`: `$this->resource->getAttribute('fiduciary_locked_by')`
    - `fiduciary_lock_reason`: `$this->resource->getAttribute('fiduciary_lock_reason')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $year`
- **Service / Action Calls**: `$this->closingService->approveFiscalYearAtAgm()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($user === null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/general-ledger/fiscal-years/{id}/carry-forward`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\FinancialAnalysisController@carryForward`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(['journal_entry_id' => $entry?->id, 'entry_number' => $entry?->entry_number])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->closing->carryForwardOpeningBalances()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (InvalidArgumentException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/general-ledger/fiscal-years/{id}/close`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\FiscalYearController@closeYear`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['message' => 'Fiscal Year closed successfully', 'data' => $run])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $year`
- **Service / Action Calls**: `$this->closingService->closeFiscalYear()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!$user)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/fiscal-years/{id}/closing-workflow`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\YearEndClosingWorkflowController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GeneralLedger\Http\Requests\ClosingWorkflowRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `ledger`: `['nullable', 'string', Rule::in(LedgerBook::accepted())]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($this->workflow->status($year, $request->book()))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $year`
- **Service / Action Calls**: `$this->workflow->status()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/general-ledger/fiscal-years/{id}/closing-workflow/stages/{stage}`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\YearEndClosingWorkflowController@run`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `id`, `stage`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GeneralLedger\Http\Requests\ClosingWorkflowRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `ledger`: `['nullable', 'string', Rule::in(LedgerBook::accepted())]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($this->workflow->execute((string) $year->id, $request->book(), $stage, (string) $request->user()?->id))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $year`
- **Service / Action Calls**: `$this->workflow->execute()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/general-ledger/fiscal-years/{id}/reopen`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\FiscalYearController@reopenYear`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `reason`: `['required', 'string', 'min:3', 'max:500']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\GeneralLedger\Http\Resources\FiscalYearResource`
  - `id`: `(string) $this->id`
  - `tenant_id`: `(string) $this->tenant_id`
  - `year_code`: `$this->year_code`
  - `start_date`: `$this->start_date?->toDateString()`
  - `end_date`: `$this->end_date?->toDateString()`
  - `status`: `$this->status`
  - `is_locked`: `(bool) $this->is_locked`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `reopened_at`: `$this->reopened_at?->toIso8601String()`
  - `reopened_by`: `$this->reopened_by`
  - `reopen_reason`: `$this->reopen_reason`
  - `agm_approved_at`: `$this->agm_approved_at?->toIso8601String()`
  - `agm_approved_by`: `$this->agm_approved_by`
  - `agm_resolution_reference`: `$this->agm_resolution_reference`
  - `periods`: `FiscalPeriodResource::collection($this->whenLoaded('periods'))`
  - **Nested Resource `Modules\GeneralLedger\Http\Resources\FiscalPeriodResource`**:
    - `id`: `(string) $this->id`
    - `tenant_id`: `(string) $this->tenant_id`
    - `fiscal_year_id`: `(string) $this->fiscal_year_id`
    - `period_number`: `(int) $this->period_number`
    - `period_name`: `$this->period_name`
    - `start_date`: `$this->start_date?->toDateString()`
    - `end_date`: `$this->end_date?->toDateString()`
    - `status`: `$this->status`
    - `is_fiduciary_locked`: `$this->status === 'locked_by_fiduciary' || $this->fiduciary_locked_at !== null`
    - `fiduciary_locked_at`: `LedgerDateFormat::instant($this->resource->getAttribute('fiduciary_locked_at'))`
    - `fiduciary_locked_by`: `$this->resource->getAttribute('fiduciary_locked_by')`
    - `fiduciary_lock_reason`: `$this->resource->getAttribute('fiduciary_lock_reason')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $year`
- **Service / Action Calls**: `$this->closingService->reopenFiscalYear()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($user === null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/fr/ca3`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\CountryVatReturnController@ca3`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $this->returns->ca3($this->tenantId(), $from, $to, $credit)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->returns->ca3()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/fr/ca3/export`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\CountryVatReturnController@ca3Export`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->returns->ca3()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/fx-revaluations`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\OpenItemFxRevaluationController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `revaluation_date`
  - `per_page` (default: `1000`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(data: $rows->getCollection()->map(fn(FxRevaluation $row): array => $this->present($row))->values(), meta: ['current_page' => $rows->currentPage(), 'last_page' => $rows->lastPage(), 'per_page' => $rows->perPage(), 'total' => $rows->total()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/general-ledger/fx-revaluations`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\OpenItemFxRevaluationController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GeneralLedger\Http\Requests\StoreFxRevaluationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `revaluation_date`: `['required', 'date']`
    - `currency`: `['nullable', 'string', 'size:3', 'alpha']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `successResponse(array_map(fn(FxRevaluation $row): array => $this->present($row), $rows), 'Open items revalued', Response::HTTP_CREATED)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->revaluations->revalue()`, `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/journal-book/export`

- **Route Name**: `general-ledger.journal-book.export`
- **Action**: `Modules\GeneralLedger\Http\Controllers\JournalBookController@export`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `fiscal_year_id`: `['required', 'uuid']`
  - `from`: `['nullable', 'date_format:Y-m-d']`
  - `to`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:from']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/journals`

- **Route Name**: `journals.index`
- **Action**: `Modules\GeneralLedger\Http\Controllers\JournalEntryController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `status`
  - `fiscal_period_id`
  - `fiscal_year_id`
  - `fiduciary_verified`
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\GeneralLedger\Http\Resources\JournalEntryResource`
  - `id`: `(string) $this->id`
  - `tenant_id`: `(string) $this->tenant_id`
  - `fiscal_period_id`: `(string) $this->fiscal_period_id`
  - `batch_id`: `$this->batch_id ? (string) $this->batch_id : null`
  - `entry_number`: `$this->entry_number`
  - `journal_number`: `$this->journal_number`
  - `fiscal_year_id`: `$this->fiscal_year_id`
  - `posting_date`: `$this->posting_date?->toDateString()`
  - `document_date`: `$this->document_date?->toDateString()`
  - `ledger_type`: `$this->ledger_type`
  - `journal_type`: `$this->journal_type`
  - `description`: `$this->description`
  - `source_document_type`: `$this->source_document_type`
  - `source_document_id`: `$this->source_document_id ? (string) $this->source_document_id : null`
  - `status`: `$this->status`
  - `total_amount`: `(string) ($this->total_amount ?? '0.0000')`
  - `posted_at`: `$this->posted_at?->toIso8601String()`
  - `reversed_at`: `$this->reversed_at?->toIso8601String()`
  - `reversal_journal_entry_id`: `$this->reversal_journal_entry_id ? (string) $this->reversal_journal_entry_id : null`
  - `auto_reverse_on`: `LedgerDateFormat::day($this->resource->getAttribute('auto_reverse_on'))`
  - `created_by`: `$this->resource->getAttribute('created_by')`
  - `submitted_by`: `$this->resource->getAttribute('submitted_by')`
  - `submitted_at`: `LedgerDateFormat::instant($this->resource->getAttribute('submitted_at'))`
  - `approved_by`: `$this->resource->getAttribute('approved_by')`
  - `approved_at`: `LedgerDateFormat::instant($this->resource->getAttribute('approved_at'))`
  - `rejected_by`: `$this->resource->getAttribute('rejected_by')`
  - `rejected_at`: `LedgerDateFormat::instant($this->resource->getAttribute('rejected_at'))`
  - `rejection_reason`: `$this->resource->getAttribute('rejection_reason')`
  - `recurring_journal_id`: `$this->resource->getAttribute('recurring_journal_id')`
  - `fiduciary_verified`: `(bool) ($this->resource->getAttribute('fiduciary_verified') ?? false)`
  - `fiduciary_verified_at`: `LedgerDateFormat::instant($this->resource->getAttribute('fiduciary_verified_at'))`
  - `fiduciary_verified_by`: `$this->resource->getAttribute('fiduciary_verified_by')`
  - `fiduciary_verification_note`: `$this->resource->getAttribute('fiduciary_verification_note')`
  - `open_notes_count`: `$this->whenCounted('fiduciaryNotes')`
  - `lines`: `JournalLineResource::collection($this->whenLoaded('lines'))`
  - **Nested Resource `Modules\GeneralLedger\Http\Resources\JournalLineResource`**:
    - `id`: `(string) $this->id`
    - `line_number`: `(int) $this->line_number`
    - `account_id`: `(string) $this->account_id`
    - `cost_center_id`: `$this->cost_center_id ? (string) $this->cost_center_id : null`
    - `profit_center_id`: `$this->profit_center_id ? (string) $this->profit_center_id : null`
    - `project_id`: `$this->project_id ? (string) $this->project_id : null`
    - `partner_type`: `$this->partner_type`
    - `partner_id`: `$this->partner_id ? (string) $this->partner_id : null`
    - `description`: `$this->description`
    - `debit_amount`: `(float) $this->debit_amount`
    - `credit_amount`: `(float) $this->credit_amount`
    - `currency`: `$this->currency`
    - `exchange_rate`: `(float) $this->exchange_rate`
    - `amount_in_functional_currency`: `(float) $this->amount_in_functional_currency`
    - `functional_debit`: `$this->functional_debit !== null ? (float) $this->functional_debit : null`
    - `functional_credit`: `$this->functional_credit !== null ? (float) $this->functional_credit : null`
    - `competence_start_date`: `$this->competence_start_date?->toDateString()`
    - `competence_end_date`: `$this->competence_end_date?->toDateString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'lines'`
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!$tenantId)`
  - Branch: `if ($verified !== null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/general-ledger/journals`

- **Route Name**: `journals.store`
- **Action**: `Modules\GeneralLedger\Http\Controllers\JournalEntryController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GeneralLedger\Http\Requests\StoreJournalEntryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `fiscal_period_id`: `['nullable', 'uuid', $this->tenantExists('fiscal_periods')]`
    - `batch_id`: `['nullable', 'uuid', $this->tenantExists('journal_batches')]`
    - `posting_date`: `['required', 'date']`
    - `document_date`: `['nullable', 'date']`
    - `auto_reverse_on`: `['nullable', 'date', 'after:posting_date']`
    - `ledger_type`: `['nullable', 'string', 'in:statutory,tax,ifrs,management']`
    - `post_to_ledgers`: `['nullable', 'array', 'max:3']`
    - `post_to_ledgers.*`: `['string', Rule::in(LedgerBook::accepted())]`
    - `journal_type`: `['nullable', 'string', 'in:standard,reversing,opening,recurring,adjusting']`
    - `description`: `['required', 'string', 'max:500']`
    - `source_document_type`: `['nullable', 'string', 'max:50', Rule::notIn(self::SYSTEM_DOCUMENT_TYPES)]`
    - `source_document_id`: `['nullable', 'uuid']`
    - `status`: `['nullable', 'string', 'in:draft,posted']`
    - `lines`: `['required', 'array', 'min:2']`
    - `lines.*.account_id`: `['required', 'uuid', $this->tenantExists('chart_of_accounts')]`
    - `lines.*.debit_amount`: `['required_without:lines.*.credit_amount', 'numeric', 'min:0']`
    - `lines.*.credit_amount`: `['required_without:lines.*.debit_amount', 'numeric', 'min:0']`
    - `lines.*.description`: `['nullable', 'string', 'max:255']`
    - `lines.*.cost_center_id`: `['nullable', 'uuid', $this->tenantExists('cost_centers')]`
    - `lines.*.profit_center_id`: `['nullable', 'uuid', $this->tenantExists('profit_centers')]`
    - `lines.*.partner_type`: `['nullable', 'string', 'in:customer,supplier,employee']`
    - `lines.*.partner_id`: `['nullable', 'uuid']`
    - `lines.*.project_id`: `['nullable', 'uuid', $this->tenantOwns('projects')]`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\GeneralLedger\Http\Resources\JournalEntryResource`
  - `id`: `(string) $this->id`
  - `tenant_id`: `(string) $this->tenant_id`
  - `fiscal_period_id`: `(string) $this->fiscal_period_id`
  - `batch_id`: `$this->batch_id ? (string) $this->batch_id : null`
  - `entry_number`: `$this->entry_number`
  - `journal_number`: `$this->journal_number`
  - `fiscal_year_id`: `$this->fiscal_year_id`
  - `posting_date`: `$this->posting_date?->toDateString()`
  - `document_date`: `$this->document_date?->toDateString()`
  - `ledger_type`: `$this->ledger_type`
  - `journal_type`: `$this->journal_type`
  - `description`: `$this->description`
  - `source_document_type`: `$this->source_document_type`
  - `source_document_id`: `$this->source_document_id ? (string) $this->source_document_id : null`
  - `status`: `$this->status`
  - `total_amount`: `(string) ($this->total_amount ?? '0.0000')`
  - `posted_at`: `$this->posted_at?->toIso8601String()`
  - `reversed_at`: `$this->reversed_at?->toIso8601String()`
  - `reversal_journal_entry_id`: `$this->reversal_journal_entry_id ? (string) $this->reversal_journal_entry_id : null`
  - `auto_reverse_on`: `LedgerDateFormat::day($this->resource->getAttribute('auto_reverse_on'))`
  - `created_by`: `$this->resource->getAttribute('created_by')`
  - `submitted_by`: `$this->resource->getAttribute('submitted_by')`
  - `submitted_at`: `LedgerDateFormat::instant($this->resource->getAttribute('submitted_at'))`
  - `approved_by`: `$this->resource->getAttribute('approved_by')`
  - `approved_at`: `LedgerDateFormat::instant($this->resource->getAttribute('approved_at'))`
  - `rejected_by`: `$this->resource->getAttribute('rejected_by')`
  - `rejected_at`: `LedgerDateFormat::instant($this->resource->getAttribute('rejected_at'))`
  - `rejection_reason`: `$this->resource->getAttribute('rejection_reason')`
  - `recurring_journal_id`: `$this->resource->getAttribute('recurring_journal_id')`
  - `fiduciary_verified`: `(bool) ($this->resource->getAttribute('fiduciary_verified') ?? false)`
  - `fiduciary_verified_at`: `LedgerDateFormat::instant($this->resource->getAttribute('fiduciary_verified_at'))`
  - `fiduciary_verified_by`: `$this->resource->getAttribute('fiduciary_verified_by')`
  - `fiduciary_verification_note`: `$this->resource->getAttribute('fiduciary_verification_note')`
  - `open_notes_count`: `$this->whenCounted('fiduciaryNotes')`
  - `lines`: `JournalLineResource::collection($this->whenLoaded('lines'))`
  - **Nested Resource `Modules\GeneralLedger\Http\Resources\JournalLineResource`**:
    - `id`: `(string) $this->id`
    - `line_number`: `(int) $this->line_number`
    - `account_id`: `(string) $this->account_id`
    - `cost_center_id`: `$this->cost_center_id ? (string) $this->cost_center_id : null`
    - `profit_center_id`: `$this->profit_center_id ? (string) $this->profit_center_id : null`
    - `project_id`: `$this->project_id ? (string) $this->project_id : null`
    - `partner_type`: `$this->partner_type`
    - `partner_id`: `$this->partner_id ? (string) $this->partner_id : null`
    - `description`: `$this->description`
    - `debit_amount`: `(float) $this->debit_amount`
    - `credit_amount`: `(float) $this->credit_amount`
    - `currency`: `$this->currency`
    - `exchange_rate`: `(float) $this->exchange_rate`
    - `amount_in_functional_currency`: `(float) $this->amount_in_functional_currency`
    - `functional_debit`: `$this->functional_debit !== null ? (float) $this->functional_debit : null`
    - `functional_credit`: `$this->functional_credit !== null ? (float) $this->functional_credit : null`
    - `competence_start_date`: `$this->competence_start_date?->toDateString()`
    - `competence_end_date`: `$this->competence_end_date?->toDateString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', JournalEntry::class`
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`, `$this->periods->forDate()`, `$this->manualJournals->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!$tenantId)`
  - Branch: `if (!$user)`
  - Branch: `if (empty($payload['fiscal_period_id']))`
  - Branch: `match ($entry->status) => 'pending_approval'`
  - Branch: `match ($entry->status) => 'draft'`
  - Branch: `match ($entry->status) => default`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/general-ledger/journals/validate-balance`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\JournalEntryController@validateBalance`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `lines` (default: `[]`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['is_balanced' => $isValid])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->postingService->validateBalance()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/general-ledger/journals/{id}/approve`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\JournalEntryController@approve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\GeneralLedger\Http\Resources\JournalEntryResource`
  - `id`: `(string) $this->id`
  - `tenant_id`: `(string) $this->tenant_id`
  - `fiscal_period_id`: `(string) $this->fiscal_period_id`
  - `batch_id`: `$this->batch_id ? (string) $this->batch_id : null`
  - `entry_number`: `$this->entry_number`
  - `journal_number`: `$this->journal_number`
  - `fiscal_year_id`: `$this->fiscal_year_id`
  - `posting_date`: `$this->posting_date?->toDateString()`
  - `document_date`: `$this->document_date?->toDateString()`
  - `ledger_type`: `$this->ledger_type`
  - `journal_type`: `$this->journal_type`
  - `description`: `$this->description`
  - `source_document_type`: `$this->source_document_type`
  - `source_document_id`: `$this->source_document_id ? (string) $this->source_document_id : null`
  - `status`: `$this->status`
  - `total_amount`: `(string) ($this->total_amount ?? '0.0000')`
  - `posted_at`: `$this->posted_at?->toIso8601String()`
  - `reversed_at`: `$this->reversed_at?->toIso8601String()`
  - `reversal_journal_entry_id`: `$this->reversal_journal_entry_id ? (string) $this->reversal_journal_entry_id : null`
  - `auto_reverse_on`: `LedgerDateFormat::day($this->resource->getAttribute('auto_reverse_on'))`
  - `created_by`: `$this->resource->getAttribute('created_by')`
  - `submitted_by`: `$this->resource->getAttribute('submitted_by')`
  - `submitted_at`: `LedgerDateFormat::instant($this->resource->getAttribute('submitted_at'))`
  - `approved_by`: `$this->resource->getAttribute('approved_by')`
  - `approved_at`: `LedgerDateFormat::instant($this->resource->getAttribute('approved_at'))`
  - `rejected_by`: `$this->resource->getAttribute('rejected_by')`
  - `rejected_at`: `LedgerDateFormat::instant($this->resource->getAttribute('rejected_at'))`
  - `rejection_reason`: `$this->resource->getAttribute('rejection_reason')`
  - `recurring_journal_id`: `$this->resource->getAttribute('recurring_journal_id')`
  - `fiduciary_verified`: `(bool) ($this->resource->getAttribute('fiduciary_verified') ?? false)`
  - `fiduciary_verified_at`: `LedgerDateFormat::instant($this->resource->getAttribute('fiduciary_verified_at'))`
  - `fiduciary_verified_by`: `$this->resource->getAttribute('fiduciary_verified_by')`
  - `fiduciary_verification_note`: `$this->resource->getAttribute('fiduciary_verification_note')`
  - `open_notes_count`: `$this->whenCounted('fiduciaryNotes')`
  - `lines`: `JournalLineResource::collection($this->whenLoaded('lines'))`
  - **Nested Resource `Modules\GeneralLedger\Http\Resources\JournalLineResource`**:
    - `id`: `(string) $this->id`
    - `line_number`: `(int) $this->line_number`
    - `account_id`: `(string) $this->account_id`
    - `cost_center_id`: `$this->cost_center_id ? (string) $this->cost_center_id : null`
    - `profit_center_id`: `$this->profit_center_id ? (string) $this->profit_center_id : null`
    - `project_id`: `$this->project_id ? (string) $this->project_id : null`
    - `partner_type`: `$this->partner_type`
    - `partner_id`: `$this->partner_id ? (string) $this->partner_id : null`
    - `description`: `$this->description`
    - `debit_amount`: `(float) $this->debit_amount`
    - `credit_amount`: `(float) $this->credit_amount`
    - `currency`: `$this->currency`
    - `exchange_rate`: `(float) $this->exchange_rate`
    - `amount_in_functional_currency`: `(float) $this->amount_in_functional_currency`
    - `functional_debit`: `$this->functional_debit !== null ? (float) $this->functional_debit : null`
    - `functional_credit`: `$this->functional_credit !== null ? (float) $this->functional_credit : null`
    - `competence_start_date`: `$this->competence_start_date?->toDateString()`
    - `competence_end_date`: `$this->competence_end_date?->toDateString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'process', JournalEntry::findOrFail($id`
- **Service / Action Calls**: `$this->manualJournals->approve()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/general-ledger/journals/{id}/post`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\JournalEntryController@post`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\GeneralLedger\Http\Resources\JournalEntryResource`
  - `id`: `(string) $this->id`
  - `tenant_id`: `(string) $this->tenant_id`
  - `fiscal_period_id`: `(string) $this->fiscal_period_id`
  - `batch_id`: `$this->batch_id ? (string) $this->batch_id : null`
  - `entry_number`: `$this->entry_number`
  - `journal_number`: `$this->journal_number`
  - `fiscal_year_id`: `$this->fiscal_year_id`
  - `posting_date`: `$this->posting_date?->toDateString()`
  - `document_date`: `$this->document_date?->toDateString()`
  - `ledger_type`: `$this->ledger_type`
  - `journal_type`: `$this->journal_type`
  - `description`: `$this->description`
  - `source_document_type`: `$this->source_document_type`
  - `source_document_id`: `$this->source_document_id ? (string) $this->source_document_id : null`
  - `status`: `$this->status`
  - `total_amount`: `(string) ($this->total_amount ?? '0.0000')`
  - `posted_at`: `$this->posted_at?->toIso8601String()`
  - `reversed_at`: `$this->reversed_at?->toIso8601String()`
  - `reversal_journal_entry_id`: `$this->reversal_journal_entry_id ? (string) $this->reversal_journal_entry_id : null`
  - `auto_reverse_on`: `LedgerDateFormat::day($this->resource->getAttribute('auto_reverse_on'))`
  - `created_by`: `$this->resource->getAttribute('created_by')`
  - `submitted_by`: `$this->resource->getAttribute('submitted_by')`
  - `submitted_at`: `LedgerDateFormat::instant($this->resource->getAttribute('submitted_at'))`
  - `approved_by`: `$this->resource->getAttribute('approved_by')`
  - `approved_at`: `LedgerDateFormat::instant($this->resource->getAttribute('approved_at'))`
  - `rejected_by`: `$this->resource->getAttribute('rejected_by')`
  - `rejected_at`: `LedgerDateFormat::instant($this->resource->getAttribute('rejected_at'))`
  - `rejection_reason`: `$this->resource->getAttribute('rejection_reason')`
  - `recurring_journal_id`: `$this->resource->getAttribute('recurring_journal_id')`
  - `fiduciary_verified`: `(bool) ($this->resource->getAttribute('fiduciary_verified') ?? false)`
  - `fiduciary_verified_at`: `LedgerDateFormat::instant($this->resource->getAttribute('fiduciary_verified_at'))`
  - `fiduciary_verified_by`: `$this->resource->getAttribute('fiduciary_verified_by')`
  - `fiduciary_verification_note`: `$this->resource->getAttribute('fiduciary_verification_note')`
  - `open_notes_count`: `$this->whenCounted('fiduciaryNotes')`
  - `lines`: `JournalLineResource::collection($this->whenLoaded('lines'))`
  - **Nested Resource `Modules\GeneralLedger\Http\Resources\JournalLineResource`**:
    - `id`: `(string) $this->id`
    - `line_number`: `(int) $this->line_number`
    - `account_id`: `(string) $this->account_id`
    - `cost_center_id`: `$this->cost_center_id ? (string) $this->cost_center_id : null`
    - `profit_center_id`: `$this->profit_center_id ? (string) $this->profit_center_id : null`
    - `project_id`: `$this->project_id ? (string) $this->project_id : null`
    - `partner_type`: `$this->partner_type`
    - `partner_id`: `$this->partner_id ? (string) $this->partner_id : null`
    - `description`: `$this->description`
    - `debit_amount`: `(float) $this->debit_amount`
    - `credit_amount`: `(float) $this->credit_amount`
    - `currency`: `$this->currency`
    - `exchange_rate`: `(float) $this->exchange_rate`
    - `amount_in_functional_currency`: `(float) $this->amount_in_functional_currency`
    - `functional_debit`: `$this->functional_debit !== null ? (float) $this->functional_debit : null`
    - `functional_credit`: `$this->functional_credit !== null ? (float) $this->functional_credit : null`
    - `competence_start_date`: `$this->competence_start_date?->toDateString()`
    - `competence_end_date`: `$this->competence_end_date?->toDateString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'process', $entry`
- **Service / Action Calls**: `$this->manualJournals->postDraft()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!$user)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/general-ledger/journals/{id}/reject`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\JournalEntryController@reject`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GeneralLedger\Http\Requests\RejectJournalEntryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['required', 'string', 'max:500']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\GeneralLedger\Http\Resources\JournalEntryResource`
  - `id`: `(string) $this->id`
  - `tenant_id`: `(string) $this->tenant_id`
  - `fiscal_period_id`: `(string) $this->fiscal_period_id`
  - `batch_id`: `$this->batch_id ? (string) $this->batch_id : null`
  - `entry_number`: `$this->entry_number`
  - `journal_number`: `$this->journal_number`
  - `fiscal_year_id`: `$this->fiscal_year_id`
  - `posting_date`: `$this->posting_date?->toDateString()`
  - `document_date`: `$this->document_date?->toDateString()`
  - `ledger_type`: `$this->ledger_type`
  - `journal_type`: `$this->journal_type`
  - `description`: `$this->description`
  - `source_document_type`: `$this->source_document_type`
  - `source_document_id`: `$this->source_document_id ? (string) $this->source_document_id : null`
  - `status`: `$this->status`
  - `total_amount`: `(string) ($this->total_amount ?? '0.0000')`
  - `posted_at`: `$this->posted_at?->toIso8601String()`
  - `reversed_at`: `$this->reversed_at?->toIso8601String()`
  - `reversal_journal_entry_id`: `$this->reversal_journal_entry_id ? (string) $this->reversal_journal_entry_id : null`
  - `auto_reverse_on`: `LedgerDateFormat::day($this->resource->getAttribute('auto_reverse_on'))`
  - `created_by`: `$this->resource->getAttribute('created_by')`
  - `submitted_by`: `$this->resource->getAttribute('submitted_by')`
  - `submitted_at`: `LedgerDateFormat::instant($this->resource->getAttribute('submitted_at'))`
  - `approved_by`: `$this->resource->getAttribute('approved_by')`
  - `approved_at`: `LedgerDateFormat::instant($this->resource->getAttribute('approved_at'))`
  - `rejected_by`: `$this->resource->getAttribute('rejected_by')`
  - `rejected_at`: `LedgerDateFormat::instant($this->resource->getAttribute('rejected_at'))`
  - `rejection_reason`: `$this->resource->getAttribute('rejection_reason')`
  - `recurring_journal_id`: `$this->resource->getAttribute('recurring_journal_id')`
  - `fiduciary_verified`: `(bool) ($this->resource->getAttribute('fiduciary_verified') ?? false)`
  - `fiduciary_verified_at`: `LedgerDateFormat::instant($this->resource->getAttribute('fiduciary_verified_at'))`
  - `fiduciary_verified_by`: `$this->resource->getAttribute('fiduciary_verified_by')`
  - `fiduciary_verification_note`: `$this->resource->getAttribute('fiduciary_verification_note')`
  - `open_notes_count`: `$this->whenCounted('fiduciaryNotes')`
  - `lines`: `JournalLineResource::collection($this->whenLoaded('lines'))`
  - **Nested Resource `Modules\GeneralLedger\Http\Resources\JournalLineResource`**:
    - `id`: `(string) $this->id`
    - `line_number`: `(int) $this->line_number`
    - `account_id`: `(string) $this->account_id`
    - `cost_center_id`: `$this->cost_center_id ? (string) $this->cost_center_id : null`
    - `profit_center_id`: `$this->profit_center_id ? (string) $this->profit_center_id : null`
    - `project_id`: `$this->project_id ? (string) $this->project_id : null`
    - `partner_type`: `$this->partner_type`
    - `partner_id`: `$this->partner_id ? (string) $this->partner_id : null`
    - `description`: `$this->description`
    - `debit_amount`: `(float) $this->debit_amount`
    - `credit_amount`: `(float) $this->credit_amount`
    - `currency`: `$this->currency`
    - `exchange_rate`: `(float) $this->exchange_rate`
    - `amount_in_functional_currency`: `(float) $this->amount_in_functional_currency`
    - `functional_debit`: `$this->functional_debit !== null ? (float) $this->functional_debit : null`
    - `functional_credit`: `$this->functional_credit !== null ? (float) $this->functional_credit : null`
    - `competence_start_date`: `$this->competence_start_date?->toDateString()`
    - `competence_end_date`: `$this->competence_end_date?->toDateString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'process', JournalEntry::findOrFail($id`
- **Service / Action Calls**: `$this->manualJournals->reject()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/general-ledger/journals/{id}/reverse`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\JournalEntryController@reverse`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GeneralLedger\Http\Requests\ReverseJournalEntryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reversal_date`: `['required', 'date']`
    - `reason`: `['nullable', 'string', 'max:255']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\GeneralLedger\Http\Resources\JournalEntryResource`
  - `id`: `(string) $this->id`
  - `tenant_id`: `(string) $this->tenant_id`
  - `fiscal_period_id`: `(string) $this->fiscal_period_id`
  - `batch_id`: `$this->batch_id ? (string) $this->batch_id : null`
  - `entry_number`: `$this->entry_number`
  - `journal_number`: `$this->journal_number`
  - `fiscal_year_id`: `$this->fiscal_year_id`
  - `posting_date`: `$this->posting_date?->toDateString()`
  - `document_date`: `$this->document_date?->toDateString()`
  - `ledger_type`: `$this->ledger_type`
  - `journal_type`: `$this->journal_type`
  - `description`: `$this->description`
  - `source_document_type`: `$this->source_document_type`
  - `source_document_id`: `$this->source_document_id ? (string) $this->source_document_id : null`
  - `status`: `$this->status`
  - `total_amount`: `(string) ($this->total_amount ?? '0.0000')`
  - `posted_at`: `$this->posted_at?->toIso8601String()`
  - `reversed_at`: `$this->reversed_at?->toIso8601String()`
  - `reversal_journal_entry_id`: `$this->reversal_journal_entry_id ? (string) $this->reversal_journal_entry_id : null`
  - `auto_reverse_on`: `LedgerDateFormat::day($this->resource->getAttribute('auto_reverse_on'))`
  - `created_by`: `$this->resource->getAttribute('created_by')`
  - `submitted_by`: `$this->resource->getAttribute('submitted_by')`
  - `submitted_at`: `LedgerDateFormat::instant($this->resource->getAttribute('submitted_at'))`
  - `approved_by`: `$this->resource->getAttribute('approved_by')`
  - `approved_at`: `LedgerDateFormat::instant($this->resource->getAttribute('approved_at'))`
  - `rejected_by`: `$this->resource->getAttribute('rejected_by')`
  - `rejected_at`: `LedgerDateFormat::instant($this->resource->getAttribute('rejected_at'))`
  - `rejection_reason`: `$this->resource->getAttribute('rejection_reason')`
  - `recurring_journal_id`: `$this->resource->getAttribute('recurring_journal_id')`
  - `fiduciary_verified`: `(bool) ($this->resource->getAttribute('fiduciary_verified') ?? false)`
  - `fiduciary_verified_at`: `LedgerDateFormat::instant($this->resource->getAttribute('fiduciary_verified_at'))`
  - `fiduciary_verified_by`: `$this->resource->getAttribute('fiduciary_verified_by')`
  - `fiduciary_verification_note`: `$this->resource->getAttribute('fiduciary_verification_note')`
  - `open_notes_count`: `$this->whenCounted('fiduciaryNotes')`
  - `lines`: `JournalLineResource::collection($this->whenLoaded('lines'))`
  - **Nested Resource `Modules\GeneralLedger\Http\Resources\JournalLineResource`**:
    - `id`: `(string) $this->id`
    - `line_number`: `(int) $this->line_number`
    - `account_id`: `(string) $this->account_id`
    - `cost_center_id`: `$this->cost_center_id ? (string) $this->cost_center_id : null`
    - `profit_center_id`: `$this->profit_center_id ? (string) $this->profit_center_id : null`
    - `project_id`: `$this->project_id ? (string) $this->project_id : null`
    - `partner_type`: `$this->partner_type`
    - `partner_id`: `$this->partner_id ? (string) $this->partner_id : null`
    - `description`: `$this->description`
    - `debit_amount`: `(float) $this->debit_amount`
    - `credit_amount`: `(float) $this->credit_amount`
    - `currency`: `$this->currency`
    - `exchange_rate`: `(float) $this->exchange_rate`
    - `amount_in_functional_currency`: `(float) $this->amount_in_functional_currency`
    - `functional_debit`: `$this->functional_debit !== null ? (float) $this->functional_debit : null`
    - `functional_credit`: `$this->functional_credit !== null ? (float) $this->functional_credit : null`
    - `competence_start_date`: `$this->competence_start_date?->toDateString()`
    - `competence_end_date`: `$this->competence_end_date?->toDateString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'process', $entry`
- **Service / Action Calls**: `$this->postingService->reverseJournal()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!$user)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/general-ledger/journals/{id}/submit`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\JournalEntryController@submit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\GeneralLedger\Http\Resources\JournalEntryResource`
  - `id`: `(string) $this->id`
  - `tenant_id`: `(string) $this->tenant_id`
  - `fiscal_period_id`: `(string) $this->fiscal_period_id`
  - `batch_id`: `$this->batch_id ? (string) $this->batch_id : null`
  - `entry_number`: `$this->entry_number`
  - `journal_number`: `$this->journal_number`
  - `fiscal_year_id`: `$this->fiscal_year_id`
  - `posting_date`: `$this->posting_date?->toDateString()`
  - `document_date`: `$this->document_date?->toDateString()`
  - `ledger_type`: `$this->ledger_type`
  - `journal_type`: `$this->journal_type`
  - `description`: `$this->description`
  - `source_document_type`: `$this->source_document_type`
  - `source_document_id`: `$this->source_document_id ? (string) $this->source_document_id : null`
  - `status`: `$this->status`
  - `total_amount`: `(string) ($this->total_amount ?? '0.0000')`
  - `posted_at`: `$this->posted_at?->toIso8601String()`
  - `reversed_at`: `$this->reversed_at?->toIso8601String()`
  - `reversal_journal_entry_id`: `$this->reversal_journal_entry_id ? (string) $this->reversal_journal_entry_id : null`
  - `auto_reverse_on`: `LedgerDateFormat::day($this->resource->getAttribute('auto_reverse_on'))`
  - `created_by`: `$this->resource->getAttribute('created_by')`
  - `submitted_by`: `$this->resource->getAttribute('submitted_by')`
  - `submitted_at`: `LedgerDateFormat::instant($this->resource->getAttribute('submitted_at'))`
  - `approved_by`: `$this->resource->getAttribute('approved_by')`
  - `approved_at`: `LedgerDateFormat::instant($this->resource->getAttribute('approved_at'))`
  - `rejected_by`: `$this->resource->getAttribute('rejected_by')`
  - `rejected_at`: `LedgerDateFormat::instant($this->resource->getAttribute('rejected_at'))`
  - `rejection_reason`: `$this->resource->getAttribute('rejection_reason')`
  - `recurring_journal_id`: `$this->resource->getAttribute('recurring_journal_id')`
  - `fiduciary_verified`: `(bool) ($this->resource->getAttribute('fiduciary_verified') ?? false)`
  - `fiduciary_verified_at`: `LedgerDateFormat::instant($this->resource->getAttribute('fiduciary_verified_at'))`
  - `fiduciary_verified_by`: `$this->resource->getAttribute('fiduciary_verified_by')`
  - `fiduciary_verification_note`: `$this->resource->getAttribute('fiduciary_verification_note')`
  - `open_notes_count`: `$this->whenCounted('fiduciaryNotes')`
  - `lines`: `JournalLineResource::collection($this->whenLoaded('lines'))`
  - **Nested Resource `Modules\GeneralLedger\Http\Resources\JournalLineResource`**:
    - `id`: `(string) $this->id`
    - `line_number`: `(int) $this->line_number`
    - `account_id`: `(string) $this->account_id`
    - `cost_center_id`: `$this->cost_center_id ? (string) $this->cost_center_id : null`
    - `profit_center_id`: `$this->profit_center_id ? (string) $this->profit_center_id : null`
    - `project_id`: `$this->project_id ? (string) $this->project_id : null`
    - `partner_type`: `$this->partner_type`
    - `partner_id`: `$this->partner_id ? (string) $this->partner_id : null`
    - `description`: `$this->description`
    - `debit_amount`: `(float) $this->debit_amount`
    - `credit_amount`: `(float) $this->credit_amount`
    - `currency`: `$this->currency`
    - `exchange_rate`: `(float) $this->exchange_rate`
    - `amount_in_functional_currency`: `(float) $this->amount_in_functional_currency`
    - `functional_debit`: `$this->functional_debit !== null ? (float) $this->functional_debit : null`
    - `functional_credit`: `$this->functional_credit !== null ? (float) $this->functional_credit : null`
    - `competence_start_date`: `$this->competence_start_date?->toDateString()`
    - `competence_end_date`: `$this->competence_end_date?->toDateString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'process', JournalEntry::findOrFail($id`
- **Service / Action Calls**: `$this->manualJournals->submit()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/journals/{journal}`

- **Route Name**: `journals.show`
- **Action**: `Modules\GeneralLedger\Http\Controllers\JournalEntryController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `journal`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\GeneralLedger\Http\Resources\JournalEntryResource`
  - `id`: `(string) $this->id`
  - `tenant_id`: `(string) $this->tenant_id`
  - `fiscal_period_id`: `(string) $this->fiscal_period_id`
  - `batch_id`: `$this->batch_id ? (string) $this->batch_id : null`
  - `entry_number`: `$this->entry_number`
  - `journal_number`: `$this->journal_number`
  - `fiscal_year_id`: `$this->fiscal_year_id`
  - `posting_date`: `$this->posting_date?->toDateString()`
  - `document_date`: `$this->document_date?->toDateString()`
  - `ledger_type`: `$this->ledger_type`
  - `journal_type`: `$this->journal_type`
  - `description`: `$this->description`
  - `source_document_type`: `$this->source_document_type`
  - `source_document_id`: `$this->source_document_id ? (string) $this->source_document_id : null`
  - `status`: `$this->status`
  - `total_amount`: `(string) ($this->total_amount ?? '0.0000')`
  - `posted_at`: `$this->posted_at?->toIso8601String()`
  - `reversed_at`: `$this->reversed_at?->toIso8601String()`
  - `reversal_journal_entry_id`: `$this->reversal_journal_entry_id ? (string) $this->reversal_journal_entry_id : null`
  - `auto_reverse_on`: `LedgerDateFormat::day($this->resource->getAttribute('auto_reverse_on'))`
  - `created_by`: `$this->resource->getAttribute('created_by')`
  - `submitted_by`: `$this->resource->getAttribute('submitted_by')`
  - `submitted_at`: `LedgerDateFormat::instant($this->resource->getAttribute('submitted_at'))`
  - `approved_by`: `$this->resource->getAttribute('approved_by')`
  - `approved_at`: `LedgerDateFormat::instant($this->resource->getAttribute('approved_at'))`
  - `rejected_by`: `$this->resource->getAttribute('rejected_by')`
  - `rejected_at`: `LedgerDateFormat::instant($this->resource->getAttribute('rejected_at'))`
  - `rejection_reason`: `$this->resource->getAttribute('rejection_reason')`
  - `recurring_journal_id`: `$this->resource->getAttribute('recurring_journal_id')`
  - `fiduciary_verified`: `(bool) ($this->resource->getAttribute('fiduciary_verified') ?? false)`
  - `fiduciary_verified_at`: `LedgerDateFormat::instant($this->resource->getAttribute('fiduciary_verified_at'))`
  - `fiduciary_verified_by`: `$this->resource->getAttribute('fiduciary_verified_by')`
  - `fiduciary_verification_note`: `$this->resource->getAttribute('fiduciary_verification_note')`
  - `open_notes_count`: `$this->whenCounted('fiduciaryNotes')`
  - `lines`: `JournalLineResource::collection($this->whenLoaded('lines'))`
  - **Nested Resource `Modules\GeneralLedger\Http\Resources\JournalLineResource`**:
    - `id`: `(string) $this->id`
    - `line_number`: `(int) $this->line_number`
    - `account_id`: `(string) $this->account_id`
    - `cost_center_id`: `$this->cost_center_id ? (string) $this->cost_center_id : null`
    - `profit_center_id`: `$this->profit_center_id ? (string) $this->profit_center_id : null`
    - `project_id`: `$this->project_id ? (string) $this->project_id : null`
    - `partner_type`: `$this->partner_type`
    - `partner_id`: `$this->partner_id ? (string) $this->partner_id : null`
    - `description`: `$this->description`
    - `debit_amount`: `(float) $this->debit_amount`
    - `credit_amount`: `(float) $this->credit_amount`
    - `currency`: `$this->currency`
    - `exchange_rate`: `(float) $this->exchange_rate`
    - `amount_in_functional_currency`: `(float) $this->amount_in_functional_currency`
    - `functional_debit`: `$this->functional_debit !== null ? (float) $this->functional_debit : null`
    - `functional_credit`: `$this->functional_credit !== null ? (float) $this->functional_credit : null`
    - `competence_start_date`: `$this->competence_start_date?->toDateString()`
    - `competence_end_date`: `$this->competence_end_date?->toDateString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $entry`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/letterings`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\JournalLetteringController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `account_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->letterings->list($this->tenantId(), $validated['account_id'] ?? null)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewRegisters', VatSettlement::class`
- **Service / Action Calls**: `$this->letterings->list()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/general-ledger/letterings`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\JournalLetteringController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `journal_line_ids`: `['required', 'array', 'min:2', 'max:200']`
  - `journal_line_ids.*`: `['uuid', 'distinct']`
  - `lettered_on`: `['nullable', 'date_format:Y-m-d']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->letterings->letter($this->tenantId(), $validated['journal_line_ids'], $validated['lettered_on'] ?? now()->toDateString())], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manageSettings', VatSettlement::class`
- **Service / Action Calls**: `$this->letterings->letter()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/general-ledger/letterings/{code}`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\JournalLetteringController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `code`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manageSettings', VatSettlement::class`
- **Service / Action Calls**: `$this->letterings->unletter()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/payroll-postings`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\PayrollLedgerController@postings`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `status`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $postings])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manageSettings', VatSettlement::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/general-ledger/payroll-postings/{runId}/post`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\PayrollLedgerController@post`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `runId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $this->ledger->retry($posting)])`
- **Inline Response**: `response()->json(['success' => false, 'message' => $e->getMessage()], 422)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manageSettings', VatSettlement::class`
- **Service / Action Calls**: `$this->ledger->retry()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (FiscalPeriodException|PayrollPostingException)`
  - Branch: `catch (InvalidArgumentException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/payroll-settings`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\PayrollLedgerController@showSettings`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $this->settings()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manageSettings', VatSettlement::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/general-ledger/payroll-settings`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\PayrollLedgerController@updateSettings`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GeneralLedger\Http\Requests\UpdatePayrollLedgerSettingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `salary_expense_account_id`: `$account`
    - `employer_cost_account_id`: `$account`
    - `expense_allowance_account_id`: `$account`
    - `employee_payable_account_id`: `$account`
    - `social_payable_account_id`: `$account`
    - `tax_payable_account_id`: `$account`
    - `non_cash_benefit_account_id`: `$account`
    - `rounding_account_id`: `$account`
    - `wage_type_accounts`: `['nullable', 'array']`
    - `wage_type_accounts.*`: `['uuid', $this->tenantAccount()]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $settings])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manageSettings', VatSettlement::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/profit-centers`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\DimensionController@indexProfitCenters`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno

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

### `POST /api/v1/general-ledger/profit-centers`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\DimensionController@storeProfitCenter`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GeneralLedger\Http\Requests\StoreDimensionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$required, 'string', 'max:50', Rule::unique($table, 'code')->where('tenant_id', app(TenantContext::class)->getTenantId())->whereNull('deleted_at')->ignore($id)]`
    - `name`: `[$required, 'string', 'max:255']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/general-ledger/profit-centers/{id}`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\DimensionController@updateProfitCenter`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GeneralLedger\Http\Requests\StoreDimensionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$required, 'string', 'max:50', Rule::unique($table, 'code')->where('tenant_id', app(TenantContext::class)->getTenantId())->whereNull('deleted_at')->ignore($id)]`
    - `name`: `[$required, 'string', 'max:255']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/reconciliations`

- **Route Name**: `reconciliations.index`
- **Action**: `Modules\GeneralLedger\Http\Controllers\ReconciliationController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\GeneralLedger\Http\Resources\ReconciliationRunResource`
  - `id`: `(string) $this->id`
  - `tenant_id`: `(string) $this->tenant_id`
  - `reconciliation_type`: `$this->reconciliation_type`
  - `period_id`: `$this->period_id ? (string) $this->period_id : null`
  - `account_id`: `(string) $this->account_id`
  - `status`: `$this->status`
  - `gl_balance`: `(float) $this->gl_balance`
  - `subledger_balance`: `(float) $this->subledger_balance`
  - `variance_amount`: `(float) $this->variance_amount`
  - `reconciled_at`: `$this->reconciled_at?->toIso8601String()`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'items'`
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!$tenantId)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/general-ledger/reconciliations`

- **Route Name**: `reconciliations.store`
- **Action**: `Modules\GeneralLedger\Http\Controllers\ReconciliationController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GeneralLedger\Http\Requests\RunReconciliationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reconciliation_type`: `['required', 'string', 'in:subledger_ar,subledger_ap,gr_ir,inventory,project']`
    - `fiscal_period_id`: `['required', 'uuid', $this->tenantExists('fiscal_periods')]`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\GeneralLedger\Http\Resources\ReconciliationRunResource`
  - `id`: `(string) $this->id`
  - `tenant_id`: `(string) $this->tenant_id`
  - `reconciliation_type`: `$this->reconciliation_type`
  - `period_id`: `$this->period_id ? (string) $this->period_id : null`
  - `account_id`: `(string) $this->account_id`
  - `status`: `$this->status`
  - `gl_balance`: `(float) $this->gl_balance`
  - `subledger_balance`: `(float) $this->subledger_balance`
  - `variance_amount`: `(float) $this->variance_amount`
  - `reconciled_at`: `$this->reconciled_at?->toIso8601String()`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', ReconciliationRun::class`
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`, `$this->reconciliationService->reconcileGrIr()`, `$this->reconciliationService->reconcileSubledger()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!$tenantId)`
  - Branch: `if (!$user)`
  - Branch: `if ($type === 'gr_ir')`
  - Branch: `else (ramo negativo di `$type === 'gr_ir'`)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/reconciliations/{reconciliation}`

- **Route Name**: `reconciliations.show`
- **Action**: `Modules\GeneralLedger\Http\Controllers\ReconciliationController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `reconciliation`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\GeneralLedger\Http\Resources\ReconciliationRunResource`
  - `id`: `(string) $this->id`
  - `tenant_id`: `(string) $this->tenant_id`
  - `reconciliation_type`: `$this->reconciliation_type`
  - `period_id`: `$this->period_id ? (string) $this->period_id : null`
  - `account_id`: `(string) $this->account_id`
  - `status`: `$this->status`
  - `gl_balance`: `(float) $this->gl_balance`
  - `subledger_balance`: `(float) $this->subledger_balance`
  - `variance_amount`: `(float) $this->variance_amount`
  - `reconciled_at`: `$this->reconciled_at?->toIso8601String()`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $run`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/recurring-journals`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\RecurringJournalController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `status`
  - `per_page` (default: `1000`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\GeneralLedger\Http\Resources\RecurringJournalResource`
  - `id`: `(string) $this->id`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `frequency`: `$this->frequency`
  - `start_date`: `LedgerDateFormat::day($this->start_date)`
  - `end_date`: `LedgerDateFormat::day($this->end_date)`
  - `next_run_date`: `LedgerDateFormat::day($this->next_run_date)`
  - `last_run_date`: `LedgerDateFormat::day($this->last_run_date)`
  - `reverse_next_day`: `(bool) $this->reverse_next_day`
  - `status`: `$this->status`
  - `lines`: `$this->lines`
  - `runs`: `$this->whenLoaded('runs', fn(): array => $this->runs->map(static fn($run): array => ['run_date' => LedgerDateFormat::day($run->run_date), 'journal_entry_id' => (string) $run->journal_entry_id])->all())`
  - `created_by`: `$this->created_by`
  - `created_at`: `LedgerDateFormat::instant($this->created_at)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/general-ledger/recurring-journals`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\RecurringJournalController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GeneralLedger\Http\Requests\StoreRecurringJournalRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `['required', 'string', 'max:190']`
    - `description`: `['required', 'string', 'max:450']`
    - `frequency`: `['required', Rule::in(RecurringJournal::Frequencies)]`
    - `start_date`: `['required', 'date']`
    - `end_date`: `['nullable', 'date', 'after_or_equal:start_date']`
    - `reverse_next_day`: `['nullable', 'boolean']`
    - `lines`: `['required', 'array', 'min:2', 'max:200']`
    - `lines.*.account_id`: `['required', 'uuid', $this->tenantOwns('chart_of_accounts')]`
    - `lines.*.debit_amount`: `['required_without:lines.*.credit_amount', 'nullable', 'numeric', 'min:0']`
    - `lines.*.credit_amount`: `['required_without:lines.*.debit_amount', 'nullable', 'numeric', 'min:0']`
    - `lines.*.description`: `['nullable', 'string', 'max:255']`
    - `lines.*.cost_center_id`: `['nullable', 'uuid', $this->tenantOwns('cost_centers')]`
    - `lines.*.profit_center_id`: `['nullable', 'uuid', $this->tenantOwns('profit_centers')]`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\GeneralLedger\Http\Resources\RecurringJournalResource`
  - `id`: `(string) $this->id`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `frequency`: `$this->frequency`
  - `start_date`: `LedgerDateFormat::day($this->start_date)`
  - `end_date`: `LedgerDateFormat::day($this->end_date)`
  - `next_run_date`: `LedgerDateFormat::day($this->next_run_date)`
  - `last_run_date`: `LedgerDateFormat::day($this->last_run_date)`
  - `reverse_next_day`: `(bool) $this->reverse_next_day`
  - `status`: `$this->status`
  - `lines`: `$this->lines`
  - `runs`: `$this->whenLoaded('runs', fn(): array => $this->runs->map(static fn($run): array => ['run_date' => LedgerDateFormat::day($run->run_date), 'journal_entry_id' => (string) $run->journal_entry_id])->all())`
  - `created_by`: `$this->created_by`
  - `created_at`: `LedgerDateFormat::instant($this->created_at)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->recurring->create()`, `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/recurring-journals/{id}`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\RecurringJournalController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\GeneralLedger\Http\Resources\RecurringJournalResource`
  - `id`: `(string) $this->id`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `frequency`: `$this->frequency`
  - `start_date`: `LedgerDateFormat::day($this->start_date)`
  - `end_date`: `LedgerDateFormat::day($this->end_date)`
  - `next_run_date`: `LedgerDateFormat::day($this->next_run_date)`
  - `last_run_date`: `LedgerDateFormat::day($this->last_run_date)`
  - `reverse_next_day`: `(bool) $this->reverse_next_day`
  - `status`: `$this->status`
  - `lines`: `$this->lines`
  - `runs`: `$this->whenLoaded('runs', fn(): array => $this->runs->map(static fn($run): array => ['run_date' => LedgerDateFormat::day($run->run_date), 'journal_entry_id' => (string) $run->journal_entry_id])->all())`
  - `created_by`: `$this->created_by`
  - `created_at`: `LedgerDateFormat::instant($this->created_at)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/general-ledger/recurring-journals/{id}/run`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\RecurringJournalController@run`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GeneralLedger\Http\Requests\LedgerAsOfRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `as_of`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\GeneralLedger\Http\Resources\JournalEntryResource`
  - `id`: `(string) $this->id`
  - `tenant_id`: `(string) $this->tenant_id`
  - `fiscal_period_id`: `(string) $this->fiscal_period_id`
  - `batch_id`: `$this->batch_id ? (string) $this->batch_id : null`
  - `entry_number`: `$this->entry_number`
  - `journal_number`: `$this->journal_number`
  - `fiscal_year_id`: `$this->fiscal_year_id`
  - `posting_date`: `$this->posting_date?->toDateString()`
  - `document_date`: `$this->document_date?->toDateString()`
  - `ledger_type`: `$this->ledger_type`
  - `journal_type`: `$this->journal_type`
  - `description`: `$this->description`
  - `source_document_type`: `$this->source_document_type`
  - `source_document_id`: `$this->source_document_id ? (string) $this->source_document_id : null`
  - `status`: `$this->status`
  - `total_amount`: `(string) ($this->total_amount ?? '0.0000')`
  - `posted_at`: `$this->posted_at?->toIso8601String()`
  - `reversed_at`: `$this->reversed_at?->toIso8601String()`
  - `reversal_journal_entry_id`: `$this->reversal_journal_entry_id ? (string) $this->reversal_journal_entry_id : null`
  - `auto_reverse_on`: `LedgerDateFormat::day($this->resource->getAttribute('auto_reverse_on'))`
  - `created_by`: `$this->resource->getAttribute('created_by')`
  - `submitted_by`: `$this->resource->getAttribute('submitted_by')`
  - `submitted_at`: `LedgerDateFormat::instant($this->resource->getAttribute('submitted_at'))`
  - `approved_by`: `$this->resource->getAttribute('approved_by')`
  - `approved_at`: `LedgerDateFormat::instant($this->resource->getAttribute('approved_at'))`
  - `rejected_by`: `$this->resource->getAttribute('rejected_by')`
  - `rejected_at`: `LedgerDateFormat::instant($this->resource->getAttribute('rejected_at'))`
  - `rejection_reason`: `$this->resource->getAttribute('rejection_reason')`
  - `recurring_journal_id`: `$this->resource->getAttribute('recurring_journal_id')`
  - `fiduciary_verified`: `(bool) ($this->resource->getAttribute('fiduciary_verified') ?? false)`
  - `fiduciary_verified_at`: `LedgerDateFormat::instant($this->resource->getAttribute('fiduciary_verified_at'))`
  - `fiduciary_verified_by`: `$this->resource->getAttribute('fiduciary_verified_by')`
  - `fiduciary_verification_note`: `$this->resource->getAttribute('fiduciary_verification_note')`
  - `open_notes_count`: `$this->whenCounted('fiduciaryNotes')`
  - `lines`: `JournalLineResource::collection($this->whenLoaded('lines'))`
  - **Nested Resource `Modules\GeneralLedger\Http\Resources\JournalLineResource`**:
    - `id`: `(string) $this->id`
    - `line_number`: `(int) $this->line_number`
    - `account_id`: `(string) $this->account_id`
    - `cost_center_id`: `$this->cost_center_id ? (string) $this->cost_center_id : null`
    - `profit_center_id`: `$this->profit_center_id ? (string) $this->profit_center_id : null`
    - `project_id`: `$this->project_id ? (string) $this->project_id : null`
    - `partner_type`: `$this->partner_type`
    - `partner_id`: `$this->partner_id ? (string) $this->partner_id : null`
    - `description`: `$this->description`
    - `debit_amount`: `(float) $this->debit_amount`
    - `credit_amount`: `(float) $this->credit_amount`
    - `currency`: `$this->currency`
    - `exchange_rate`: `(float) $this->exchange_rate`
    - `amount_in_functional_currency`: `(float) $this->amount_in_functional_currency`
    - `functional_debit`: `$this->functional_debit !== null ? (float) $this->functional_debit : null`
    - `functional_credit`: `$this->functional_credit !== null ? (float) $this->functional_credit : null`
    - `competence_start_date`: `$this->competence_start_date?->toDateString()`
    - `competence_end_date`: `$this->competence_end_date?->toDateString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'lines'`
- **Service / Action Calls**: `$this->recurring->runNext()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/general-ledger/recurring-journals/{id}/status`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\RecurringJournalController@changeStatus`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GeneralLedger\Http\Requests\ChangeRecurringJournalStatusRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `status`: `['required', 'in:active,paused,ended']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\GeneralLedger\Http\Resources\RecurringJournalResource`
  - `id`: `(string) $this->id`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `frequency`: `$this->frequency`
  - `start_date`: `LedgerDateFormat::day($this->start_date)`
  - `end_date`: `LedgerDateFormat::day($this->end_date)`
  - `next_run_date`: `LedgerDateFormat::day($this->next_run_date)`
  - `last_run_date`: `LedgerDateFormat::day($this->last_run_date)`
  - `reverse_next_day`: `(bool) $this->reverse_next_day`
  - `status`: `$this->status`
  - `lines`: `$this->lines`
  - `runs`: `$this->whenLoaded('runs', fn(): array => $this->runs->map(static fn($run): array => ['run_date' => LedgerDateFormat::day($run->run_date), 'journal_entry_id' => (string) $run->journal_entry_id])->all())`
  - `created_by`: `$this->created_by`
  - `created_at`: `LedgerDateFormat::instant($this->created_at)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->recurring->changeStatus()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/reports/account-ledger`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\LedgerReportController@accountLedger`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GeneralLedger\Http\Requests\AccountLedgerReportRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `account_id`: `['required', 'uuid']`
    - `from`: `['required', 'date']`
    - `to`: `['required', 'date', 'after_or_equal:from']`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:500']`
    - `cost_center_id`: `['nullable', 'uuid', $this->tenantOwns('cost_centers')]`
    - `profit_center_id`: `['nullable', 'uuid', $this->tenantOwns('profit_centers')]`
    - `project_id`: `['nullable', 'uuid', $this->tenantOwns('projects')]`
    - `ledger`: `['nullable', 'string', Rule::in(LedgerBook::accepted())]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($this->reports->accountLedger($this->tenantId(), $account, CarbonImmutable::parse((string) $request->validated('from')), CarbonImmutable::parse((string) $request->validated('to')), (int) ($request->validated('page') ?? 1), (int) ($request->validated('per_page') ?? 100), $request->dimensions(), $request->ledgerType()))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->reports->accountLedger()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/reports/balance-sheet`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\LedgerReportController@balanceSheet`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GeneralLedger\Http\Requests\BalanceSheetReportRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `as_of`: `['required', 'date']`
    - `compare_as_of`: `['nullable', 'date']`
    - `presentation_currency`: `['nullable', 'string', 'size:3']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($this->reports->balanceSheet($this->tenantId(), CarbonImmutable::parse((string) $request->validated('as_of')), $compare !== null ? CarbonImmutable::parse((string) $compare) : null, is_string($presentationCurrency) ? $presentationCurrency : null))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->reports->balanceSheet()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/reports/dimensions`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\LedgerReportController@dimensions`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GeneralLedger\Http\Requests\DimensionReportRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `dimension`: `['required', 'in:cost_center,profit_center,project']`
    - `from`: `['required', 'date']`
    - `to`: `['required', 'date', 'after_or_equal:from']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($this->reports->dimensionAnalysis($this->tenantId(), (string) $request->validated('dimension'), CarbonImmutable::parse((string) $request->validated('from')), CarbonImmutable::parse((string) $request->validated('to'))))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->reports->dimensionAnalysis()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/reports/income-statement`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\LedgerReportController@incomeStatement`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GeneralLedger\Http\Requests\LedgerRangeReportRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `from`: `['required', 'date']`
    - `to`: `['required', 'date', 'after_or_equal:from']`
    - `compare_from`: `['nullable', 'required_with:compare_to', 'date']`
    - `compare_to`: `['nullable', 'required_with:compare_from', 'date', 'after_or_equal:compare_from']`
    - `cost_center_id`: `['nullable', 'uuid', $this->tenantOwns('cost_centers')]`
    - `profit_center_id`: `['nullable', 'uuid', $this->tenantOwns('profit_centers')]`
    - `project_id`: `['nullable', 'uuid', $this->tenantOwns('projects')]`
    - `ledger`: `['nullable', 'string', Rule::in(LedgerBook::accepted())]`
    - `columns`: `['nullable', 'integer', 'in:2,4']`
    - `presentation_currency`: `['nullable', 'string', 'size:3']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($this->reports->incomeStatement($this->tenantId(), $from, $to, $compareFrom, $compareTo, $request->dimensions(), is_string($presentationCurrency) ? $presentationCurrency : null))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->reports->incomeStatement()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/reports/trial-balance`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\LedgerReportController@trialBalance`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GeneralLedger\Http\Requests\LedgerRangeReportRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `from`: `['required', 'date']`
    - `to`: `['required', 'date', 'after_or_equal:from']`
    - `compare_from`: `['nullable', 'required_with:compare_to', 'date']`
    - `compare_to`: `['nullable', 'required_with:compare_from', 'date', 'after_or_equal:compare_from']`
    - `cost_center_id`: `['nullable', 'uuid', $this->tenantOwns('cost_centers')]`
    - `profit_center_id`: `['nullable', 'uuid', $this->tenantOwns('profit_centers')]`
    - `project_id`: `['nullable', 'uuid', $this->tenantOwns('projects')]`
    - `ledger`: `['nullable', 'string', Rule::in(LedgerBook::accepted())]`
    - `columns`: `['nullable', 'integer', 'in:2,4']`
    - `presentation_currency`: `['nullable', 'string', 'size:3']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse((int) $request->validated('columns', 4) === 2 ? $this->reports->twoColumnTrialBalance($report) : $report)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->reports->trialBalance()`, `$this->reports->twoColumnTrialBalance()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/general-ledger/scheduled-journals/run`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\RecurringJournalController@runScheduled`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GeneralLedger\Http\Requests\LedgerAsOfRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `as_of`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(['as_of' => $asOf->toDateString(), 'recurring' => $this->recurring->runDue($tenantId, $asOf, $actorId), 'reversals' => $this->reversals->processDue($tenantId, $asOf, $actorId)], 'Scheduled journals processed')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`, `$this->recurring->runDue()`, `$this->reversals->processDue()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/settings`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\LedgerSettingsController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($this->settings->show((string) $this->tenantContext->getTenantId()))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->settings->show()`, `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/general-ledger/settings`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\LedgerSettingsController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GeneralLedger\Http\Requests\UpdateLedgerSettingsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$rules = ['posting_accounts' => ['sometimes', 'array:' . implode(',', PostingAccountRole::values())], 'manual_journal_approval_required' => ['sometimes', 'boolean'], 'manual_journal_approval_threshold' => ['sometimes', 'nullable', 'numeric', 'min:0', 'max:99999999999'], 'fx_unrealised_gain_provision_account_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('chart_of_accounts')], 'enforce_swiss_imparity_principle' => ['sometimes', 'boolean'], 'unrealised_gain_treatment' => ['sometimes', 'nullable', 'string', 'in:provision,suppress,recognise']];
foreach (PostingAccountRole::values() as $role) {
    $rules["posting_accounts.{$role}"] = ['sometimes', 'nullable', 'uuid', $this->tenantOwns('chart_of_accounts')];
}
return $rules;`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($this->settings->update((string) $this->tenantContext->getTenantId(), $request->validated()), 'Ledger settings updated')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->settings->update()`, `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/sii/{type}/export`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\LocalizationPackController@sii`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `type`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `from`: `['required', 'date_format:Y-m-d']`
  - `to`: `['required', 'date_format:Y-m-d', 'after_or_equal:from']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewRegisters', VatSettlement::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/statement-schemes`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\StatementSchemeController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\GeneralLedger\Http\Resources\StatementSchemeResource`
  - `id`: `(string) $this->id`
  - `name`: `$this->name`
  - `statement_type`: `$this->statement_type`
  - `description`: `$this->description`
  - `is_active`: `(bool) $this->is_active`
  - `rows`: `$this->rows->map(static fn(StatementSchemeRow $row): array => ['code' => $row->code, 'label' => $row->label, 'row_type' => $row->row_type, 'sign' => (int) $row->sign, 'account_prefixes' => $row->account_prefixes ?? [], 'formula' => $row->formula ?? []])->all()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'rows'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/general-ledger/statement-schemes`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\StatementSchemeController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GeneralLedger\Http\Requests\StoreStatementSchemeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `['required', 'string', 'max:190']`
    - `statement_type`: `['required', 'string', 'in:income_statement,balance_sheet']`
    - `description`: `['nullable', 'string', 'max:5000']`
    - `rows`: `['required', 'array', 'min:1', 'max:500']`
    - `rows.*.code`: `['required', 'string', 'max:40', 'distinct']`
    - `rows.*.label`: `['required', 'string', 'max:255']`
    - `rows.*.row_type`: `['required', 'string', 'in:heading,accounts,subtotal']`
    - `rows.*.sign`: `['nullable', 'integer', 'in:1,-1']`
    - `rows.*.account_prefixes`: `['required_if:rows.*.row_type,accounts', 'array']`
    - `rows.*.account_prefixes.*`: `['string', 'max:50']`
    - `rows.*.formula`: `['required_if:rows.*.row_type,subtotal', 'array']`
    - `rows.*.formula.*.row`: `['required', 'string', 'max:40']`
    - `rows.*.formula.*.sign`: `['nullable', 'integer', 'in:1,-1']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\GeneralLedger\Http\Resources\StatementSchemeResource`
  - `id`: `(string) $this->id`
  - `name`: `$this->name`
  - `statement_type`: `$this->statement_type`
  - `description`: `$this->description`
  - `is_active`: `(bool) $this->is_active`
  - `rows`: `$this->rows->map(static fn(StatementSchemeRow $row): array => ['code' => $row->code, 'label' => $row->label, 'row_type' => $row->row_type, 'sign' => (int) $row->sign, 'account_prefixes' => $row->account_prefixes ?? [], 'formula' => $row->formula ?? []])->all()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: Sì (`DB::transaction`)
- **Eager Loading (`with`/`load`)**: `'rows'`
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/general-ledger/statement-schemes/{id}`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\StatementSchemeController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, 'Scheme deleted')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/subledgers/customers`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\SubledgerController@customerLedger`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `customer_id`
  - `status`
  - `per_page` (default: `50`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $items])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!$tenantId)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/subledgers/suppliers`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\SubledgerController@supplierLedger`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `supplier_id`
  - `status`
  - `per_page` (default: `50`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $items])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!$tenantId)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/tax-settings`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\VatTaxSettingController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\GeneralLedger\Http\Resources\VatTaxSettingResource`
  - `periodicity`: `$this->periodicity`
  - `regime`: `$this->regime ?? 'effective'`
  - `sss_rate_1`: `$this->sss_rate_1 !== null ? (string) $this->sss_rate_1 : null`
  - `sss_rate_2`: `$this->sss_rate_2 !== null ? (string) $this->sss_rate_2 : null`
  - `flat_tax_rates`: `$this->flat_tax_rates ?? []`
  - `flat_rate_adjustment_account_id`: `$this->flat_rate_adjustment_account_id`
  - `acquisition_tax_account_id`: `$this->acquisition_tax_account_id`
  - `output_vat_account_ids`: `$this->output_vat_account_ids ?? []`
  - `input_vat_account_ids`: `$this->input_vat_account_ids ?? []`
  - `settlement_account_id`: `$this->settlement_account_id`
  - `interest_expense_account_id`: `$this->interest_expense_account_id`
  - `declarant_tax_code`: `$this->declarant_tax_code`
  - `declarant_role_code`: `$this->declarant_role_code`
  - `carry_over_below_minimum`: `(bool) ($this->carry_over_below_minimum ?? true)`
  - `mwst_basis`: `$this->mwst_basis ?? 'agreed'`
  - `lipe_prorata_percent`: `(string) ($this->lipe_prorata_percent ?? '100.00')`
  - `lipe_advance_amount`: `(string) ($this->lipe_advance_amount ?? '0.00')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manageSettings', VatSettlement::class`
- **Service / Action Calls**: `$this->accountResolver->settingsOf()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/general-ledger/tax-settings`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\VatTaxSettingController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GeneralLedger\Http\Requests\UpdateVatTaxSettingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `periodicity`: `['nullable', Rule::in([VatPeriod::MONTHLY, VatPeriod::QUARTERLY, VatPeriod::SEMIANNUAL])]`
    - `regime`: `['nullable', Rule::in(['effective', 'net_tax_rate', 'flat_tax_rate'])]`
    - `sss_rate_1`: `['nullable', 'numeric', 'min:0', 'max:20']`
    - `sss_rate_2`: `['nullable', 'numeric', 'min:0', 'max:20']`
    - `flat_tax_rates`: `['nullable', 'array']`
    - `flat_tax_rates.*`: `['numeric', 'min:0', 'max:20']`
    - `flat_rate_adjustment_account_id`: `['nullable', 'uuid', $this->tenantAccount()]`
    - `acquisition_tax_account_id`: `['nullable', 'uuid', $this->tenantAccount()]`
    - `output_vat_account_ids`: `['nullable', 'array']`
    - `output_vat_account_ids.*`: `['uuid', $this->tenantAccount()]`
    - `input_vat_account_ids`: `['nullable', 'array']`
    - `input_vat_account_ids.*`: `['uuid', $this->tenantAccount()]`
    - `settlement_account_id`: `['nullable', 'uuid', $this->tenantAccount()]`
    - `interest_expense_account_id`: `['nullable', 'uuid', $this->tenantAccount()]`
    - `declarant_tax_code`: `['nullable', 'string', 'max:16', 'alpha_num']`
    - `declarant_role_code`: `['nullable', 'string', 'max:2']`
    - `carry_over_below_minimum`: `['sometimes', 'boolean']`
    - `mwst_basis`: `['nullable', Rule::in(['agreed', 'received'])]`
    - `lipe_prorata_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `lipe_advance_amount`: `['nullable', 'numeric', 'min:0']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\GeneralLedger\Http\Resources\VatTaxSettingResource`
  - `periodicity`: `$this->periodicity`
  - `regime`: `$this->regime ?? 'effective'`
  - `sss_rate_1`: `$this->sss_rate_1 !== null ? (string) $this->sss_rate_1 : null`
  - `sss_rate_2`: `$this->sss_rate_2 !== null ? (string) $this->sss_rate_2 : null`
  - `flat_tax_rates`: `$this->flat_tax_rates ?? []`
  - `flat_rate_adjustment_account_id`: `$this->flat_rate_adjustment_account_id`
  - `acquisition_tax_account_id`: `$this->acquisition_tax_account_id`
  - `output_vat_account_ids`: `$this->output_vat_account_ids ?? []`
  - `input_vat_account_ids`: `$this->input_vat_account_ids ?? []`
  - `settlement_account_id`: `$this->settlement_account_id`
  - `interest_expense_account_id`: `$this->interest_expense_account_id`
  - `declarant_tax_code`: `$this->declarant_tax_code`
  - `declarant_role_code`: `$this->declarant_role_code`
  - `carry_over_below_minimum`: `(bool) ($this->carry_over_below_minimum ?? true)`
  - `mwst_basis`: `$this->mwst_basis ?? 'agreed'`
  - `lipe_prorata_percent`: `(string) ($this->lipe_prorata_percent ?? '100.00')`
  - `lipe_advance_amount`: `(string) ($this->lipe_advance_amount ?? '0.00')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manageSettings', VatSettlement::class`
- **Service / Action Calls**: `$this->accountResolver->settingsOf()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/tax-settlements`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\TaxSettlementController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `status`
  - `year`
  - `per_page` (default: `50`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\GeneralLedger\Http\Resources\VatSettlementResource`
  - `id`: `(string) $this->id`
  - `tenant_id`: `(string) $this->tenant_id`
  - `fiscal_period_id`: `(string) $this->fiscal_period_id`
  - `settlement_period`: `$this->settlement_period`
  - `output_vat_amount`: `(float) $this->output_vat_amount`
  - `input_vat_amount`: `(float) $this->input_vat_amount`
  - `net_vat_payable`: `(float) $this->net_vat_payable`
  - `net_vat_credit`: `(float) $this->net_vat_credit`
  - `status`: `$this->status`
  - `settlement_journal_id`: `$this->settlement_journal_id ? (string) $this->settlement_journal_id : null`
  - `period_type`: `$this->period_type`
  - `year`: `$this->year`
  - `period`: `$this->period`
  - `period_from`: `$this->period_from?->toDateString()`
  - `period_to`: `$this->period_to?->toDateString()`
  - `country`: `$this->country`
  - `currency`: `$this->currency`
  - `regime`: `$this->regime ?? 'effective'`
  - `turnover`: `(string) $this->turnover`
  - `taxable_turnover`: `(string) $this->taxable_turnover`
  - `gross_turnover`: `(string) ($this->gross_turnover ?? '0.00')`
  - `exempt_turnover`: `(string) ($this->exempt_turnover ?? '0.00')`
  - `acquisition_tax_base`: `(string) ($this->acquisition_tax_base ?? '0.00')`
  - `acquisition_tax_amount`: `(string) ($this->acquisition_tax_amount ?? '0.0000')`
  - `gross_input_vat_forfeited`: `(string) ($this->gross_input_vat_forfeited ?? '0.0000')`
  - `flat_rate_adjustment_amount`: `(string) ($this->flat_rate_adjustment_amount ?? '0.0000')`
  - `passive_operations`: `(string) $this->passive_operations`
  - `previous_credit`: `bcadd((string) $this->prior_credit_used, '0', 2)`
  - `previous_debit`: `(string) $this->previous_debit`
  - `interest_amount`: `(string) $this->interest_amount`
  - `payable_amount`: `(string) $this->payable_amount`
  - `below_minimum_payment`: `(bool) $this->below_minimum_payment`
  - `rate_breakdown`: `$this->rate_breakdown ?? []`
  - `estv_boxes`: `$this->estv_boxes ?? []`
  - `warnings`: `$this->warnings ?? []`
  - `details`: `$this->details`
  - `posted_at`: `$this->posted_at?->toIso8601String()`
  - `paid_at`: `$this->paid_at?->toIso8601String()`
  - `payment_date`: `$this->payment_date?->toDateString()`
  - `payment_journal_id`: `$this->payment_journal_id ? (string) $this->payment_journal_id : null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', VatSettlement::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/general-ledger/tax-settlements/calculate`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\TaxSettlementController@calculate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GeneralLedger\Http\Requests\CalculateTaxSettlementRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `fiscal_period_id`: `['nullable', 'uuid', 'required_without_all:year,period']`
    - `period_type`: `['nullable', Rule::in([VatPeriod::MONTHLY, VatPeriod::QUARTERLY, VatPeriod::SEMIANNUAL])]`
    - `year`: `['nullable', 'integer', 'between:2000,2100', 'required_without:fiscal_period_id']`
    - `period`: `['nullable', 'integer', 'between:1,12', 'required_without:fiscal_period_id']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\GeneralLedger\Http\Resources\VatSettlementResource`
  - `id`: `(string) $this->id`
  - `tenant_id`: `(string) $this->tenant_id`
  - `fiscal_period_id`: `(string) $this->fiscal_period_id`
  - `settlement_period`: `$this->settlement_period`
  - `output_vat_amount`: `(float) $this->output_vat_amount`
  - `input_vat_amount`: `(float) $this->input_vat_amount`
  - `net_vat_payable`: `(float) $this->net_vat_payable`
  - `net_vat_credit`: `(float) $this->net_vat_credit`
  - `status`: `$this->status`
  - `settlement_journal_id`: `$this->settlement_journal_id ? (string) $this->settlement_journal_id : null`
  - `period_type`: `$this->period_type`
  - `year`: `$this->year`
  - `period`: `$this->period`
  - `period_from`: `$this->period_from?->toDateString()`
  - `period_to`: `$this->period_to?->toDateString()`
  - `country`: `$this->country`
  - `currency`: `$this->currency`
  - `regime`: `$this->regime ?? 'effective'`
  - `turnover`: `(string) $this->turnover`
  - `taxable_turnover`: `(string) $this->taxable_turnover`
  - `gross_turnover`: `(string) ($this->gross_turnover ?? '0.00')`
  - `exempt_turnover`: `(string) ($this->exempt_turnover ?? '0.00')`
  - `acquisition_tax_base`: `(string) ($this->acquisition_tax_base ?? '0.00')`
  - `acquisition_tax_amount`: `(string) ($this->acquisition_tax_amount ?? '0.0000')`
  - `gross_input_vat_forfeited`: `(string) ($this->gross_input_vat_forfeited ?? '0.0000')`
  - `flat_rate_adjustment_amount`: `(string) ($this->flat_rate_adjustment_amount ?? '0.0000')`
  - `passive_operations`: `(string) $this->passive_operations`
  - `previous_credit`: `bcadd((string) $this->prior_credit_used, '0', 2)`
  - `previous_debit`: `(string) $this->previous_debit`
  - `interest_amount`: `(string) $this->interest_amount`
  - `payable_amount`: `(string) $this->payable_amount`
  - `below_minimum_payment`: `(bool) $this->below_minimum_payment`
  - `rate_breakdown`: `$this->rate_breakdown ?? []`
  - `estv_boxes`: `$this->estv_boxes ?? []`
  - `warnings`: `$this->warnings ?? []`
  - `details`: `$this->details`
  - `posted_at`: `$this->posted_at?->toIso8601String()`
  - `paid_at`: `$this->paid_at?->toIso8601String()`
  - `payment_date`: `$this->payment_date?->toDateString()`
  - `payment_journal_id`: `$this->payment_journal_id ? (string) $this->payment_journal_id : null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'calculate', VatSettlement::class`
- **Service / Action Calls**: `$this->settlementService->calculateForFiscalPeriod()`, `$this->settlementService->calculate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/tax-settlements/{id}`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\TaxSettlementController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\GeneralLedger\Http\Resources\VatSettlementResource`
  - `id`: `(string) $this->id`
  - `tenant_id`: `(string) $this->tenant_id`
  - `fiscal_period_id`: `(string) $this->fiscal_period_id`
  - `settlement_period`: `$this->settlement_period`
  - `output_vat_amount`: `(float) $this->output_vat_amount`
  - `input_vat_amount`: `(float) $this->input_vat_amount`
  - `net_vat_payable`: `(float) $this->net_vat_payable`
  - `net_vat_credit`: `(float) $this->net_vat_credit`
  - `status`: `$this->status`
  - `settlement_journal_id`: `$this->settlement_journal_id ? (string) $this->settlement_journal_id : null`
  - `period_type`: `$this->period_type`
  - `year`: `$this->year`
  - `period`: `$this->period`
  - `period_from`: `$this->period_from?->toDateString()`
  - `period_to`: `$this->period_to?->toDateString()`
  - `country`: `$this->country`
  - `currency`: `$this->currency`
  - `regime`: `$this->regime ?? 'effective'`
  - `turnover`: `(string) $this->turnover`
  - `taxable_turnover`: `(string) $this->taxable_turnover`
  - `gross_turnover`: `(string) ($this->gross_turnover ?? '0.00')`
  - `exempt_turnover`: `(string) ($this->exempt_turnover ?? '0.00')`
  - `acquisition_tax_base`: `(string) ($this->acquisition_tax_base ?? '0.00')`
  - `acquisition_tax_amount`: `(string) ($this->acquisition_tax_amount ?? '0.0000')`
  - `gross_input_vat_forfeited`: `(string) ($this->gross_input_vat_forfeited ?? '0.0000')`
  - `flat_rate_adjustment_amount`: `(string) ($this->flat_rate_adjustment_amount ?? '0.0000')`
  - `passive_operations`: `(string) $this->passive_operations`
  - `previous_credit`: `bcadd((string) $this->prior_credit_used, '0', 2)`
  - `previous_debit`: `(string) $this->previous_debit`
  - `interest_amount`: `(string) $this->interest_amount`
  - `payable_amount`: `(string) $this->payable_amount`
  - `below_minimum_payment`: `(bool) $this->below_minimum_payment`
  - `rate_breakdown`: `$this->rate_breakdown ?? []`
  - `estv_boxes`: `$this->estv_boxes ?? []`
  - `warnings`: `$this->warnings ?? []`
  - `details`: `$this->details`
  - `posted_at`: `$this->posted_at?->toIso8601String()`
  - `paid_at`: `$this->paid_at?->toIso8601String()`
  - `payment_date`: `$this->payment_date?->toDateString()`
  - `payment_journal_id`: `$this->payment_journal_id ? (string) $this->payment_journal_id : null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $settlement`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/tax-settlements/{id}/f24`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\TaxSettlementController@f24`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->exportService->f24($settlement)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'export', $settlement`
- **Service / Action Calls**: `$this->exportService->f24()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/tax-settlements/{id}/lipe`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\TaxSettlementController@lipe`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'export', $settlement`
- **Service / Action Calls**: `$this->exportService->lipe()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/general-ledger/tax-settlements/{id}/pay`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\TaxSettlementController@pay`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GeneralLedger\Http\Requests\PayTaxSettlementRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `payment_date`: `['required', 'date_format:Y-m-d']`
    - `bank_account_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\GeneralLedger\Http\Resources\VatSettlementResource`
  - `id`: `(string) $this->id`
  - `tenant_id`: `(string) $this->tenant_id`
  - `fiscal_period_id`: `(string) $this->fiscal_period_id`
  - `settlement_period`: `$this->settlement_period`
  - `output_vat_amount`: `(float) $this->output_vat_amount`
  - `input_vat_amount`: `(float) $this->input_vat_amount`
  - `net_vat_payable`: `(float) $this->net_vat_payable`
  - `net_vat_credit`: `(float) $this->net_vat_credit`
  - `status`: `$this->status`
  - `settlement_journal_id`: `$this->settlement_journal_id ? (string) $this->settlement_journal_id : null`
  - `period_type`: `$this->period_type`
  - `year`: `$this->year`
  - `period`: `$this->period`
  - `period_from`: `$this->period_from?->toDateString()`
  - `period_to`: `$this->period_to?->toDateString()`
  - `country`: `$this->country`
  - `currency`: `$this->currency`
  - `regime`: `$this->regime ?? 'effective'`
  - `turnover`: `(string) $this->turnover`
  - `taxable_turnover`: `(string) $this->taxable_turnover`
  - `gross_turnover`: `(string) ($this->gross_turnover ?? '0.00')`
  - `exempt_turnover`: `(string) ($this->exempt_turnover ?? '0.00')`
  - `acquisition_tax_base`: `(string) ($this->acquisition_tax_base ?? '0.00')`
  - `acquisition_tax_amount`: `(string) ($this->acquisition_tax_amount ?? '0.0000')`
  - `gross_input_vat_forfeited`: `(string) ($this->gross_input_vat_forfeited ?? '0.0000')`
  - `flat_rate_adjustment_amount`: `(string) ($this->flat_rate_adjustment_amount ?? '0.0000')`
  - `passive_operations`: `(string) $this->passive_operations`
  - `previous_credit`: `bcadd((string) $this->prior_credit_used, '0', 2)`
  - `previous_debit`: `(string) $this->previous_debit`
  - `interest_amount`: `(string) $this->interest_amount`
  - `payable_amount`: `(string) $this->payable_amount`
  - `below_minimum_payment`: `(bool) $this->below_minimum_payment`
  - `rate_breakdown`: `$this->rate_breakdown ?? []`
  - `estv_boxes`: `$this->estv_boxes ?? []`
  - `warnings`: `$this->warnings ?? []`
  - `details`: `$this->details`
  - `posted_at`: `$this->posted_at?->toIso8601String()`
  - `paid_at`: `$this->paid_at?->toIso8601String()`
  - `payment_date`: `$this->payment_date?->toDateString()`
  - `payment_journal_id`: `$this->payment_journal_id ? (string) $this->payment_journal_id : null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'pay', $settlement`
- **Service / Action Calls**: `$this->settlementService->markPaid()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/general-ledger/tax-settlements/{id}/post`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\TaxSettlementController@post`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\GeneralLedger\Http\Resources\JournalEntryResource`
  - `id`: `(string) $this->id`
  - `tenant_id`: `(string) $this->tenant_id`
  - `fiscal_period_id`: `(string) $this->fiscal_period_id`
  - `batch_id`: `$this->batch_id ? (string) $this->batch_id : null`
  - `entry_number`: `$this->entry_number`
  - `journal_number`: `$this->journal_number`
  - `fiscal_year_id`: `$this->fiscal_year_id`
  - `posting_date`: `$this->posting_date?->toDateString()`
  - `document_date`: `$this->document_date?->toDateString()`
  - `ledger_type`: `$this->ledger_type`
  - `journal_type`: `$this->journal_type`
  - `description`: `$this->description`
  - `source_document_type`: `$this->source_document_type`
  - `source_document_id`: `$this->source_document_id ? (string) $this->source_document_id : null`
  - `status`: `$this->status`
  - `total_amount`: `(string) ($this->total_amount ?? '0.0000')`
  - `posted_at`: `$this->posted_at?->toIso8601String()`
  - `reversed_at`: `$this->reversed_at?->toIso8601String()`
  - `reversal_journal_entry_id`: `$this->reversal_journal_entry_id ? (string) $this->reversal_journal_entry_id : null`
  - `auto_reverse_on`: `LedgerDateFormat::day($this->resource->getAttribute('auto_reverse_on'))`
  - `created_by`: `$this->resource->getAttribute('created_by')`
  - `submitted_by`: `$this->resource->getAttribute('submitted_by')`
  - `submitted_at`: `LedgerDateFormat::instant($this->resource->getAttribute('submitted_at'))`
  - `approved_by`: `$this->resource->getAttribute('approved_by')`
  - `approved_at`: `LedgerDateFormat::instant($this->resource->getAttribute('approved_at'))`
  - `rejected_by`: `$this->resource->getAttribute('rejected_by')`
  - `rejected_at`: `LedgerDateFormat::instant($this->resource->getAttribute('rejected_at'))`
  - `rejection_reason`: `$this->resource->getAttribute('rejection_reason')`
  - `recurring_journal_id`: `$this->resource->getAttribute('recurring_journal_id')`
  - `fiduciary_verified`: `(bool) ($this->resource->getAttribute('fiduciary_verified') ?? false)`
  - `fiduciary_verified_at`: `LedgerDateFormat::instant($this->resource->getAttribute('fiduciary_verified_at'))`
  - `fiduciary_verified_by`: `$this->resource->getAttribute('fiduciary_verified_by')`
  - `fiduciary_verification_note`: `$this->resource->getAttribute('fiduciary_verification_note')`
  - `open_notes_count`: `$this->whenCounted('fiduciaryNotes')`
  - `lines`: `JournalLineResource::collection($this->whenLoaded('lines'))`
  - **Nested Resource `Modules\GeneralLedger\Http\Resources\JournalLineResource`**:
    - `id`: `(string) $this->id`
    - `line_number`: `(int) $this->line_number`
    - `account_id`: `(string) $this->account_id`
    - `cost_center_id`: `$this->cost_center_id ? (string) $this->cost_center_id : null`
    - `profit_center_id`: `$this->profit_center_id ? (string) $this->profit_center_id : null`
    - `project_id`: `$this->project_id ? (string) $this->project_id : null`
    - `partner_type`: `$this->partner_type`
    - `partner_id`: `$this->partner_id ? (string) $this->partner_id : null`
    - `description`: `$this->description`
    - `debit_amount`: `(float) $this->debit_amount`
    - `credit_amount`: `(float) $this->credit_amount`
    - `currency`: `$this->currency`
    - `exchange_rate`: `(float) $this->exchange_rate`
    - `amount_in_functional_currency`: `(float) $this->amount_in_functional_currency`
    - `functional_debit`: `$this->functional_debit !== null ? (float) $this->functional_debit : null`
    - `functional_credit`: `$this->functional_credit !== null ? (float) $this->functional_credit : null`
    - `competence_start_date`: `$this->competence_start_date?->toDateString()`
    - `competence_end_date`: `$this->competence_end_date?->toDateString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'post', $settlement`
- **Service / Action Calls**: `$this->settlementService->post()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/tax-settlements/{id}/statement`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\TaxSettlementController@statement`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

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
- **Policy / Authorize**: `'export', $settlement`
- **Service / Action Calls**: `$this->exportService->swissStatementPdf()`, `$this->exportService->swissStatementCsv()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->query('format') === 'pdf')`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/tax-settlements/{id}/swiss-xml`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\TaxSettlementController@swissXml`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'export', $settlement`
- **Service / Action Calls**: `$this->exportService->swissEstvXml()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/us-1099/payments`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\Us1099Controller@payments`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `year`: `['nullable', 'integer', 'min:2000', 'max:2100']`
  - `recipient_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => Us1099Payment::query()->where('tenant_id', $this->tenantId())->when(isset($validated['year']), static fn($query) => $query->whereBetween('paid_on', ["{$validated['year']}-01-01", "{$validated['year']}-12-31"]))->when(isset($validated['recipient_id']), static fn($query) => $query->where('recipient_id', $validated['recipient_id']))->orderByDesc('paid_on')->get()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewRegisters', VatSettlement::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/general-ledger/us-1099/payments`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\Us1099Controller@storePayment`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `recipient_id`: `['required', 'uuid', Rule::exists('us_1099_recipients', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')]`
  - `supplier_payment_id`: `['nullable', 'uuid', Rule::exists('supplier_payments', 'id')->where('tenant_id', $tenantId), Rule::unique('us_1099_payments', 'supplier_payment_id')->where('tenant_id', $tenantId)->whereNull('deleted_at')]`
  - `paid_on`: `['required_without:supplier_payment_id', 'nullable', 'date_format:Y-m-d']`
  - `amount`: `['required_without:supplier_payment_id', 'nullable', 'numeric', 'gt:0']`
  - `form_type`: `['required', Rule::in(Us1099Recipient::Forms)]`
  - `box`: `['required', 'string', 'max:10']`
  - `payment_method`: `['nullable', 'string', 'max:20']`
  - `reference`: `['nullable', 'string', 'max:120']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => Us1099Payment::create([...$validated, 'currency' => 'USD', 'tenant_id' => $tenantId])], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manageSettings', VatSettlement::class`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!in_array($validated['box'], Us1099Payment::Boxes[$validated['form_type']], true))`
  - Branch: `if (isset($validated['supplier_payment_id']))`
  - Branch: `if ($supplierPayment->type !== 'payment' || strtoupper((string) $supplierPayment->currency) !== 'USD')`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/general-ledger/us-1099/payments/{id}`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\Us1099Controller@updatePayment`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `paid_on`: `['sometimes', 'required', 'date_format:Y-m-d']`
  - `amount`: `['sometimes', 'required', 'numeric', 'gt:0']`
  - `form_type`: `['sometimes', 'required', Rule::in(Us1099Recipient::Forms)]`
  - `box`: `['sometimes', 'required', 'string', 'max:10']`
  - `payment_method`: `['nullable', 'string', 'max:20']`
  - `reference`: `['nullable', 'string', 'max:120']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $payment->fresh()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manageSettings', VatSettlement::class`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!in_array($box, Us1099Payment::Boxes[$form], true))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/general-ledger/us-1099/payments/{id}`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\Us1099Controller@destroyPayment`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manageSettings', VatSettlement::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/us-1099/recipients`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\Us1099Controller@recipients`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => Us1099Recipient::query()->where('tenant_id', $this->tenantId())->orderBy('name')->get()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewRegisters', VatSettlement::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/general-ledger/us-1099/recipients`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\Us1099Controller@storeRecipient`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `name`: `['required', 'string', 'max:190']`
  - `business_name`: `['nullable', 'string', 'max:190']`
  - `contact_id`: `['nullable', 'uuid']`
  - `tin_type`: `['sometimes', Rule::in(Us1099Recipient::TinTypes)]`
  - `tin`: `['nullable', 'string', 'regex:/^\d{2}-?\d{7}$|^\d{3}-?\d{2}-?\d{4}$/']`
  - `address_line`: `['nullable', 'string', 'max:190']`
  - `city`: `['nullable', 'string', 'max:80']`
  - `state`: `['nullable', 'string', 'size:2', 'alpha']`
  - `zip`: `['nullable', 'string', 'max:10']`
  - `default_form`: `['sometimes', Rule::in(Us1099Recipient::Forms)]`
  - `is_exempt`: `['sometimes', 'boolean']`
  - `w9_received_on`: `['nullable', 'date_format:Y-m-d']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $recipient], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manageSettings', VatSettlement::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/general-ledger/us-1099/recipients/{id}`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\Us1099Controller@updateRecipient`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `name`: `['sometimes', 'required', 'string', 'max:190']`
  - `business_name`: `['nullable', 'string', 'max:190']`
  - `tin_type`: `['sometimes', Rule::in(Us1099Recipient::TinTypes)]`
  - `tin`: `['nullable', 'string', 'regex:/^\d{2}-?\d{7}$|^\d{3}-?\d{2}-?\d{4}$/']`
  - `address_line`: `['nullable', 'string', 'max:190']`
  - `city`: `['nullable', 'string', 'max:80']`
  - `state`: `['nullable', 'string', 'size:2', 'alpha']`
  - `zip`: `['nullable', 'string', 'max:10']`
  - `default_form`: `['sometimes', Rule::in(Us1099Recipient::Forms)]`
  - `is_exempt`: `['sometimes', 'boolean']`
  - `w9_received_on`: `['nullable', 'date_format:Y-m-d']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $recipient->fresh()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manageSettings', VatSettlement::class`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (array_key_exists('state', $validated) && $validated['state'] !== null)`
  - Branch: `if (array_key_exists('tin', $validated))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/general-ledger/us-1099/recipients/{id}`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\Us1099Controller@destroyRecipient`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manageSettings', VatSettlement::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/us-1099/summary`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\Us1099Controller@summary`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `year`: `['required', 'integer', 'min:2000', 'max:2100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->summaries->summary($this->tenantId(), (int) $validated['year'])])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewRegisters', VatSettlement::class`
- **Service / Action Calls**: `$this->summaries->summary()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/us-1099/supplier-payments`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\Us1099Controller@supplierPayments`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `year`: `['nullable', 'integer', 'min:2000', 'max:2100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => SupplierPayment::query()->with('passiveInvoice:id,invoice_number')->where('tenant_id', $tenantId)->where('type', 'payment')->whereNotIn('id', $linked)->when(isset($validated['year']), static fn($query) => $query->whereBetween('paid_at', ["{$validated['year']}-01-01", "{$validated['year']}-12-31"]))->orderByDesc('paid_at')->limit(500)->get()->map(static fn(SupplierPayment $payment): array => ['id' => $payment->id, 'passive_invoice_id' => $payment->passive_invoice_id, 'invoice_number' => $payment->passiveInvoice?->invoice_number, 'paid_at' => $payment->paid_at->toDateString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewRegisters', VatSettlement::class`
- **Eager Loading (`with`/`load`)**: `'passiveInvoice:id,invoice_number'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/general-ledger/us-tax/calculate`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\UsTaxController@calculate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `state`: `['required', 'string', 'size:2', 'alpha']`
  - `date`: `['nullable', 'date_format:Y-m-d']`
  - `taxable_amount`: `['required', 'numeric', 'min:0']`
  - `shipping_amount`: `['nullable', 'numeric', 'min:0']`
  - `county`: `['nullable', 'string', 'max:80']`
  - `city`: `['nullable', 'string', 'max:80']`
  - `zip`: `['nullable', 'string', 'max:10']`
  - `customer_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->salesTax->calculate($this->tenantId(), $validated['state'], $validated['date'] ?? now()->toDateString(), (string) $validated['taxable_amount'], (string) ($validated['shipping_amount'] ?? '0'), $validated['county'] ?? null, $validated['city'] ?? null, $validated['zip'] ?? null, $validated['customer_id'] ?? null)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewRegisters', VatSettlement::class`
- **Service / Action Calls**: `$this->salesTax->calculate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/us-tax/exemption-certificates`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\UsTaxExemptionCertificateController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `contact_id`
  - `state`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => UsTaxExemptionCertificate::query()->where('tenant_id', $this->tenantId())->when($request->filled('contact_id'), static fn($query) => $query->where('contact_id', (string) $request->query('contact_id')))->when($request->filled('state'), static fn($query) => $query->where('state', strtoupper((string) $request->query('state'))))->orderBy('state')->orderBy('issued_on')->get()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewRegisters', VatSettlement::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/general-ledger/us-tax/exemption-certificates`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\UsTaxExemptionCertificateController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `contact_id`: `['required', 'uuid', Rule::exists('contacts', 'id')->where('tenant_id', $tenantId)]`
  - `state`: `['required', 'string', 'size:2', 'alpha']`
  - `jurisdiction_id`: `['nullable', 'uuid', Rule::exists('us_tax_jurisdictions', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')]`
  - `certificate_number`: `['required', 'string', 'max:60']`
  - `reason`: `['sometimes', Rule::in(UsTaxExemptionCertificate::Reasons)]`
  - `issued_on`: `['required', 'date_format:Y-m-d']`
  - `expires_on`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:issued_on']`
  - `is_active`: `['sometimes', 'boolean']`
  - `notes`: `['nullable', 'string', 'max:255']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => UsTaxExemptionCertificate::create([...$validated, 'tenant_id' => $tenantId])], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manageSettings', VatSettlement::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/general-ledger/us-tax/exemption-certificates/{id}`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\UsTaxExemptionCertificateController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `jurisdiction_id`: `['nullable', 'uuid', Rule::exists('us_tax_jurisdictions', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')]`
  - `certificate_number`: `['sometimes', 'required', 'string', 'max:60']`
  - `reason`: `['sometimes', Rule::in(UsTaxExemptionCertificate::Reasons)]`
  - `issued_on`: `['sometimes', 'required', 'date_format:Y-m-d']`
  - `expires_on`: `['nullable', 'date_format:Y-m-d']`
  - `is_active`: `['sometimes', 'boolean']`
  - `notes`: `['nullable', 'string', 'max:255']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $certificate->fresh()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manageSettings', VatSettlement::class`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($expires !== null && $expires < $issued)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/general-ledger/us-tax/exemption-certificates/{id}`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\UsTaxExemptionCertificateController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manageSettings', VatSettlement::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/us-tax/jurisdictions`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\UsTaxController@jurisdictions`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `state`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => UsTaxJurisdiction::query()->where('tenant_id', $this->tenantId())->when($request->filled('state'), static fn($query) => $query->where('state', strtoupper((string) $request->query('state'))))->with('rates')->orderBy('state')->orderBy('code')->get()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewRegisters', VatSettlement::class`
- **Eager Loading (`with`/`load`)**: `'rates'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/general-ledger/us-tax/jurisdictions`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\UsTaxController@storeJurisdiction`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `code`: `['required', 'string', 'max:40', Rule::unique('us_tax_jurisdictions', 'code')->where('tenant_id', $tenantId)]`
  - `name`: `['required', 'string', 'max:160']`
  - `state`: `['required', 'string', 'size:2', 'alpha']`
  - `level`: `['required', Rule::in(UsTaxJurisdiction::Levels)]`
  - `county`: `['nullable', 'string', 'max:80', 'required_if:level,county']`
  - `city`: `['nullable', 'string', 'max:80', 'required_if:level,city']`
  - `zip_prefix`: `['nullable', 'string', 'max:10', 'required_if:level,special']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $jurisdiction], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manageSettings', VatSettlement::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/general-ledger/us-tax/jurisdictions/{id}`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\UsTaxController@updateJurisdiction`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `code`: `['sometimes', 'required', 'string', 'max:40', Rule::unique('us_tax_jurisdictions', 'code')->where('tenant_id', $tenantId)->whereNull('deleted_at')->ignore($jurisdiction->id)]`
  - `name`: `['sometimes', 'required', 'string', 'max:160']`
  - `county`: `['nullable', 'string', 'max:80']`
  - `city`: `['nullable', 'string', 'max:80']`
  - `zip_prefix`: `['nullable', 'string', 'max:10']`
  - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $jurisdiction->fresh('rates')])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manageSettings', VatSettlement::class`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($jurisdiction->level === $level && blank($merged[$field] ?? null))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/general-ledger/us-tax/jurisdictions/{id}`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\UsTaxController@destroyJurisdiction`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manageSettings', VatSettlement::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `POST /api/v1/general-ledger/us-tax/jurisdictions/{id}/rates`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\UsTaxController@storeRate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `rate_percent`: `['required', 'numeric', 'min:0', 'max:25']`
  - `effective_from`: `['required', 'date_format:Y-m-d']`
  - `effective_to`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:effective_from']`
  - `applies_to_shipping`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $rate], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manageSettings', VatSettlement::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/us-tax/lookup`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\UsTaxController@lookup`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `state`: `['nullable', 'string', 'size:2', 'alpha', 'required_without:zip']`
  - `zip`: `['nullable', 'string', 'max:10', 'required_without:state']`
  - `county`: `['nullable', 'string', 'max:80']`
  - `city`: `['nullable', 'string', 'max:80']`
  - `date`: `['nullable', 'date_format:Y-m-d']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => [...$this->salesTax->lookup($this->tenantId(), $state, $validated['date'] ?? now()->toDateString(), $validated['county'] ?? null, $validated['city'] ?? null, $validated['zip'] ?? null), 'zip' => $validated['zip'] ?? null]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewRegisters', VatSettlement::class`
- **Service / Action Calls**: `$this->salesTax->lookup()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($state === null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/us-tax/nexus`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\UsTaxController@nexus`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => UsTaxNexus::query()->where('tenant_id', $this->tenantId())->orderBy('state')->orderBy('established_on')->get()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewRegisters', VatSettlement::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/general-ledger/us-tax/nexus`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\UsTaxController@storeNexus`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `state`: `['required', 'string', 'size:2', 'alpha']`
  - `nexus_type`: `['required', Rule::in(UsTaxNexus::Types)]`
  - `established_on`: `['required', 'date_format:Y-m-d']`
  - `ended_on`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:established_on']`
  - `registration_number`: `['nullable', 'string', 'max:60']`
  - `sales_threshold`: `['nullable', 'numeric', 'min:0']`
  - `transactions_threshold`: `['nullable', 'integer', 'min:0']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => UsTaxNexus::create([...$validated, 'state' => strtoupper($validated['state']), 'tenant_id' => $this->tenantId()])], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manageSettings', VatSettlement::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/general-ledger/us-tax/nexus/{id}`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\UsTaxController@updateNexus`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `nexus_type`: `['sometimes', 'required', Rule::in(UsTaxNexus::Types)]`
  - `established_on`: `['sometimes', 'required', 'date_format:Y-m-d']`
  - `ended_on`: `['nullable', 'date_format:Y-m-d']`
  - `registration_number`: `['nullable', 'string', 'max:60']`
  - `sales_threshold`: `['nullable', 'numeric', 'min:0']`
  - `transactions_threshold`: `['nullable', 'integer', 'min:0']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $nexus->fresh()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manageSettings', VatSettlement::class`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($to !== null && $to < $from)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/general-ledger/us-tax/nexus/{id}`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\UsTaxController@destroyNexus`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manageSettings', VatSettlement::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `POST /api/v1/general-ledger/us-tax/preload`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\UsTaxController@preload`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `states`: `['nullable', 'array']`
  - `states.*`: `['string', 'size:2', Rule::in(array_keys(UsSalesTaxRateCatalog::states()))]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->salesTax->preload($this->tenantId(), $validated['states'] ?? null)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manageSettings', VatSettlement::class`
- **Service / Action Calls**: `$this->salesTax->preload()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/general-ledger/us-tax/rates/{id}`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\UsTaxController@updateRate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `rate_percent`: `['sometimes', 'required', 'numeric', 'min:0', 'max:25']`
  - `effective_from`: `['sometimes', 'required', 'date_format:Y-m-d']`
  - `effective_to`: `['nullable', 'date_format:Y-m-d']`
  - `applies_to_shipping`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $rate->fresh()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manageSettings', VatSettlement::class`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($to !== null && $to < $from)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/general-ledger/us-tax/rates/{id}`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\UsTaxController@destroyRate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manageSettings', VatSettlement::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/vat-annual-reconciliation`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\TaxSettlementController@annualReconciliation`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `year`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $this->annualReconciliationService->reconcileYear($this->tenantId($request), $year)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', VatSettlement::class`
- **Service / Action Calls**: `$this->annualReconciliationService->reconcileYear()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/vat-code-packs`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\LocalizationPackController@vatCodePacks`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $this->vatCodes->packs()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewRegisters', VatSettlement::class`
- **Service / Action Calls**: `$this->vatCodes->packs()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/general-ledger/vat-code-packs/{country}/import`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\LocalizationPackController@importVatCodePack`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `country`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->vatCodes->import($country)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manageSettings', VatSettlement::class`
- **Service / Action Calls**: `$this->vatCodes->import()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/vat-registers/{type}`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\VatRegisterController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `type`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GeneralLedger\Http\Requests\VatRegisterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `from`: `['required', 'date_format:Y-m-d']`
    - `to`: `['required', 'date_format:Y-m-d', 'after_or_equal:from']`
    - `format`: `['nullable', 'in:json,csv']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $register['lines'], 'totals' => $register['totals']])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewRegisters', VatSettlement::class`
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`, `$this->registerService->linesOf()`, `$this->exportService->registerCsv()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!$tenantId)`
  - Branch: `if ($request->validated('format') === 'csv')`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/withholding-settlements`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\WithholdingSettlementController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `year`
  - `status`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\GeneralLedger\Http\Resources\WithholdingSettlementResource`
  - `id`: `(string) $this->id`
  - `year`: `$this->year`
  - `month`: `$this->month`
  - `currency`: `$this->currency`
  - `total_withheld`: `(string) $this->total_withheld`
  - `total_f24`: `(string) $this->total_f24`
  - `due_date`: `$this->due_date?->toDateString()`
  - `status`: `$this->status`
  - `payment_date`: `$this->payment_date?->toDateString()`
  - `payment_journal_id`: `$this->payment_journal_id`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(fn($line): array => ['passive_invoice_id' => (string) $line->passive_invoice_id, 'supplier_payment_id' => (string) $line->supplier_payment_id, 'supplier_id' => (string) $line->supplier_id, 'invoice_number' => $line->invoice_number, 'paid_at' => $line->paid_at?->toDateString(), 'withholding_type' => $line->withholding_type, 'reason' => $line->reason, 'f24_code' => $line->f24_code, 'gross_paid' => (string) $line->gross_paid, 'taxable_amount' => (string) $line->taxable_amount, 'rate_percent' => $line->rate_percent !== null ? (string) $line->rate_percent : null, 'withheld_amount' => (string) $line->withheld_amount, 'detail_assumed' => (bool) $line->detail_assumed])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewRegisters', VatSettlement::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/general-ledger/withholding-settlements/calculate`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\WithholdingSettlementController@calculate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GeneralLedger\Http\Requests\CalculateWithholdingSettlementRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `year`: `['required', 'integer', 'min:2000', 'max:2100']`
    - `month`: `['required', 'integer', 'min:1', 'max:12']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\GeneralLedger\Http\Resources\WithholdingSettlementResource`
  - `id`: `(string) $this->id`
  - `year`: `$this->year`
  - `month`: `$this->month`
  - `currency`: `$this->currency`
  - `total_withheld`: `(string) $this->total_withheld`
  - `total_f24`: `(string) $this->total_f24`
  - `due_date`: `$this->due_date?->toDateString()`
  - `status`: `$this->status`
  - `payment_date`: `$this->payment_date?->toDateString()`
  - `payment_journal_id`: `$this->payment_journal_id`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(fn($line): array => ['passive_invoice_id' => (string) $line->passive_invoice_id, 'supplier_payment_id' => (string) $line->supplier_payment_id, 'supplier_id' => (string) $line->supplier_id, 'invoice_number' => $line->invoice_number, 'paid_at' => $line->paid_at?->toDateString(), 'withholding_type' => $line->withholding_type, 'reason' => $line->reason, 'f24_code' => $line->f24_code, 'gross_paid' => (string) $line->gross_paid, 'taxable_amount' => (string) $line->taxable_amount, 'rate_percent' => $line->rate_percent !== null ? (string) $line->rate_percent : null, 'withheld_amount' => (string) $line->withheld_amount, 'detail_assumed' => (bool) $line->detail_assumed])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'calculate', VatSettlement::class`
- **Service / Action Calls**: `$this->settlements->calculate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/withholding-settlements/certification-export`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\WithholdingSettlementController@certificationExport`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `year`: `['required', 'integer', 'min:2000', 'max:2100']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewRegisters', VatSettlement::class`
- **Service / Action Calls**: `$this->settlements->certificationExport()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/withholding-settlements/{id}`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\WithholdingSettlementController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\GeneralLedger\Http\Resources\WithholdingSettlementResource`
  - `id`: `(string) $this->id`
  - `year`: `$this->year`
  - `month`: `$this->month`
  - `currency`: `$this->currency`
  - `total_withheld`: `(string) $this->total_withheld`
  - `total_f24`: `(string) $this->total_f24`
  - `due_date`: `$this->due_date?->toDateString()`
  - `status`: `$this->status`
  - `payment_date`: `$this->payment_date?->toDateString()`
  - `payment_journal_id`: `$this->payment_journal_id`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(fn($line): array => ['passive_invoice_id' => (string) $line->passive_invoice_id, 'supplier_payment_id' => (string) $line->supplier_payment_id, 'supplier_id' => (string) $line->supplier_id, 'invoice_number' => $line->invoice_number, 'paid_at' => $line->paid_at?->toDateString(), 'withholding_type' => $line->withholding_type, 'reason' => $line->reason, 'f24_code' => $line->f24_code, 'gross_paid' => (string) $line->gross_paid, 'taxable_amount' => (string) $line->taxable_amount, 'rate_percent' => $line->rate_percent !== null ? (string) $line->rate_percent : null, 'withheld_amount' => (string) $line->withheld_amount, 'detail_assumed' => (bool) $line->detail_assumed])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewRegisters', VatSettlement::class`
- **Eager Loading (`with`/`load`)**: `'lines'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/general-ledger/withholding-settlements/{id}/f24`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\WithholdingSettlementController@f24`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->settlements->f24($this->settlementOf($request, $id)->load('lines'))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewRegisters', VatSettlement::class`
- **Eager Loading (`with`/`load`)**: `'lines'`
- **Service / Action Calls**: `$this->settlements->f24()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/general-ledger/withholding-settlements/{id}/pay`

- **Route Name**: `-`
- **Action**: `Modules\GeneralLedger\Http\Controllers\WithholdingSettlementController@pay`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GeneralLedger\Http\Requests\PayTaxSettlementRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `payment_date`: `['required', 'date_format:Y-m-d']`
    - `bank_account_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\GeneralLedger\Http\Resources\WithholdingSettlementResource`
  - `id`: `(string) $this->id`
  - `year`: `$this->year`
  - `month`: `$this->month`
  - `currency`: `$this->currency`
  - `total_withheld`: `(string) $this->total_withheld`
  - `total_f24`: `(string) $this->total_f24`
  - `due_date`: `$this->due_date?->toDateString()`
  - `status`: `$this->status`
  - `payment_date`: `$this->payment_date?->toDateString()`
  - `payment_journal_id`: `$this->payment_journal_id`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(fn($line): array => ['passive_invoice_id' => (string) $line->passive_invoice_id, 'supplier_payment_id' => (string) $line->supplier_payment_id, 'supplier_id' => (string) $line->supplier_id, 'invoice_number' => $line->invoice_number, 'paid_at' => $line->paid_at?->toDateString(), 'withholding_type' => $line->withholding_type, 'reason' => $line->reason, 'f24_code' => $line->f24_code, 'gross_paid' => (string) $line->gross_paid, 'taxable_amount' => (string) $line->taxable_amount, 'rate_percent' => $line->rate_percent !== null ? (string) $line->rate_percent : null, 'withheld_amount' => (string) $line->withheld_amount, 'detail_assumed' => (bool) $line->detail_assumed])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'calculate', VatSettlement::class`
- **Service / Action Calls**: `$this->settlements->markPaid()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/vat/settlements`

- **Route Name**: `vat.settlements.index`
- **Action**: `Modules\GeneralLedger\Http\Controllers\VatPeriodSettlementController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $periods->map(fn(VatSettlementPeriod $period): array => $this->present($period, false))->values()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', VatSettlement::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/vat/settlements`

- **Route Name**: `vat.settlements.store`
- **Action**: `Modules\GeneralLedger\Http\Controllers\VatPeriodSettlementController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GeneralLedger\Http\Requests\PreviewVatSettlementPeriodRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `period_type`: `['required', Rule::in([VatPeriod::MONTHLY, VatPeriod::QUARTERLY, VatPeriod::SEMIANNUAL])]`
    - `year`: `['required', 'integer', 'between:2000,2100']`
    - `period`: `['required', 'integer', 'between:1,12']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->present($period, true)], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'calculate', VatSettlement::class`
- **Service / Action Calls**: `$this->service->lock()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/vat/settlements/preview`

- **Route Name**: `vat.settlements.preview`
- **Action**: `Modules\GeneralLedger\Http\Controllers\VatPeriodSettlementController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GeneralLedger\Http\Requests\PreviewVatSettlementPeriodRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `period_type`: `['required', Rule::in([VatPeriod::MONTHLY, VatPeriod::QUARTERLY, VatPeriod::SEMIANNUAL])]`
    - `year`: `['required', 'integer', 'between:2000,2100']`
    - `period`: `['required', 'integer', 'between:1,12']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->service->preview($this->tenantId($request), $this->period($request))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'calculate', VatSettlement::class`
- **Service / Action Calls**: `$this->service->preview()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/vat/settlements/{settlement}`

- **Route Name**: `vat.settlements.show`
- **Action**: `Modules\GeneralLedger\Http\Controllers\VatPeriodSettlementController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `settlement`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->present($this->periodOf($request, $settlement), true)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', VatSettlement::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/vat/settlements/{settlement}/export-pdf`

- **Route Name**: `vat.settlements.export-pdf`
- **Action**: `Modules\GeneralLedger\Http\Controllers\VatPeriodSettlementController@exportPdf`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `settlement`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', VatSettlement::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/vat/settlements/{settlement}/export-xml`

- **Route Name**: `vat.settlements.export-xml`
- **Action**: `Modules\GeneralLedger\Http\Controllers\VatPeriodSettlementController@exportXml`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `settlement`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', VatSettlement::class`
- **Service / Action Calls**: `$this->service->exportXml()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

