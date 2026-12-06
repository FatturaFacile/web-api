# Modulo: TREASURY

Totale endpoint: **165**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/accounting/fx-revaluations` | `accounting.fx-revaluations.index` | `Modules\Treasury\Currency\Http\Controllers\FxRevaluationController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `POST` | `/api/v1/accounting/fx-revaluations` | `accounting.fx-revaluations.store` | `Modules\Treasury\Currency\Http\Controllers\FxRevaluationController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/accounting/fx-revaluations/{id}` | `accounting.fx-revaluations.show` | `Modules\Treasury\Currency\Http\Controllers\FxRevaluationController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `POST` | `/api/v1/accounting/fx-revaluations/{id}/post` | `accounting.fx-revaluations.post` | `Modules\Treasury\Currency\Http\Controllers\FxRevaluationController@post` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `POST` | `/api/v1/accounting/fx-revaluations/{id}/reverse` | `accounting.fx-revaluations.reverse` | `Modules\Treasury\Currency\Http\Controllers\FxRevaluationController@reverse` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/currencies/exposure` | `currencies.exposure` | `Modules\Treasury\Currency\Http\Controllers\CurrencyExposureController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:currencies` |
| `GET|HEAD` | `/api/v1/currencies/rates` | `currencies.rates.index` | `Modules\Treasury\Currency\Http\Controllers\CurrencyRateController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:currencies` |
| `POST` | `/api/v1/currencies/rates` | `currencies.rates.store` | `Modules\Treasury\Currency\Http\Controllers\CurrencyRateController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:currencies` |
| `GET|HEAD` | `/api/v1/currencies/rates/export` | `currencies.rates.export` | `Modules\Treasury\Currency\Http\Controllers\CurrencyRateController@export` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:currencies` |
| `GET|HEAD` | `/api/v1/currencies/rates/resolve` | `currencies.rates.resolve` | `Modules\Treasury\Currency\Http\Controllers\CurrencyRateController@resolve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:currencies` |
| `POST` | `/api/v1/currencies/rates/sync` | `currencies.rates.sync` | `Modules\Treasury\Currency\Http\Controllers\CurrencySyncController@sync` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:currencies` |
| `GET|HEAD` | `/api/v1/currencies/sync-runs` | `currencies.sync-runs.index` | `Modules\Treasury\Currency\Http\Controllers\CurrencySyncController@runs` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:currencies` |
| `GET|HEAD` | `/api/v1/settings/currencies` | `settings.currencies.show` | `Modules\Treasury\Currency\Http\Controllers\CurrencySettingsController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:currencies` |
| `PUT` | `/api/v1/settings/currencies` | `settings.currencies.update` | `Modules\Treasury\Currency\Http\Controllers\CurrencySettingsController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:currencies` |
| `GET|HEAD` | `/api/v1/treasury/balances` | `treasury.balances` | `Modules\Treasury\Http\Controllers\TreasuryBalanceController@balances` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/treasury/bank-accounts` | `bank-accounts.index` | `Modules\Treasury\Http\Controllers\BankAccountController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/treasury/bank-accounts` | `bank-accounts.store` | `Modules\Treasury\Http\Controllers\BankAccountController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/treasury/bank-accounts/{bank_account}` | `bank-accounts.show` | `Modules\Treasury\Http\Controllers\BankAccountController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury, App\Http\Middleware\AuditSensitiveAccess:BankAccount,VIEWED,,bank_account` |
| `PUT|PATCH` | `/api/v1/treasury/bank-accounts/{bank_account}` | `bank-accounts.update` | `Modules\Treasury\Http\Controllers\BankAccountController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `DELETE` | `/api/v1/treasury/bank-accounts/{bank_account}` | `bank-accounts.destroy` | `Modules\Treasury\Http\Controllers\BankAccountController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/treasury/bank-accounts/{id}/balances` | `treasury.bank-accounts.balances` | `Modules\Treasury\Http\Controllers\TreasuryBalanceController@history` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/treasury/bank-accounts/{id}/charges` | `treasury.bank-accounts.charges` | `Modules\Treasury\Http\Controllers\TreasuryMovementController@charge` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/treasury/cash-forecasts` | `-` | `Modules\Treasury\Http\Controllers\CashForecastController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/treasury/cash-forecasts/generate` | `-` | `Modules\Treasury\Http\Controllers\CashForecastController@generate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/treasury/cash-forecasts/{id}` | `-` | `Modules\Treasury\Http\Controllers\CashForecastController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/treasury/cash-forecasts/{id}/evaluate-deficits` | `-` | `Modules\Treasury\Http\Controllers\CashForecastController@evaluateDeficits` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/treasury/cash-registers` | `treasury.cash-registers.index` | `Modules\Treasury\Http\Controllers\CashRegisterController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/treasury/cash-registers` | `treasury.cash-registers.store` | `Modules\Treasury\Http\Controllers\CashRegisterController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/treasury/cash-registers/{id}` | `treasury.cash-registers.show` | `Modules\Treasury\Http\Controllers\CashRegisterController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/treasury/cash-registers/{id}/close` | `treasury.cash-registers.close` | `Modules\Treasury\Http\Controllers\CashRegisterController@close` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/treasury/cash-registers/{id}/closings` | `treasury.cash-registers.closings` | `Modules\Treasury\Http\Controllers\CashRegisterController@closings` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/treasury/cash-registers/{id}/movements` | `treasury.cash-registers.movements.index` | `Modules\Treasury\Http\Controllers\CashRegisterController@movements` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/treasury/cash-registers/{id}/movements` | `treasury.cash-registers.movements.store` | `Modules\Treasury\Http\Controllers\CashRegisterController@storeMovement` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/treasury/collections` | `collections.index` | `Modules\Treasury\Http\Controllers\ReceivableCollectionController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/treasury/collections/aging` | `-` | `Modules\Treasury\Http\Controllers\ReceivableCollectionController@aging` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/treasury/collections/dunning-readiness` | `-` | `Modules\Treasury\Http\Controllers\ReceivableCollectionController@evaluateDunning` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/treasury/collections/{id}/record` | `-` | `Modules\Treasury\Http\Controllers\ReceivableCollectionController@recordCollection` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/treasury/csv-profiles` | `treasury.csv-profiles.index` | `Modules\Treasury\Http\Controllers\StatementImportController@profiles` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/treasury/csv-profiles` | `treasury.csv-profiles.store` | `Modules\Treasury\Http\Controllers\StatementImportController@storeProfile` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `DELETE` | `/api/v1/treasury/csv-profiles/{id}` | `treasury.csv-profiles.destroy` | `Modules\Treasury\Http\Controllers\StatementImportController@destroyProfile` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/treasury/f24/deadlines` | `treasury.f24.deadlines` | `Modules\Treasury\Http\Controllers\F24CalendarController@deadlines` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/treasury/f24/delegations` | `treasury.f24.index` | `Modules\Treasury\Http\Controllers\F24DelegationController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/treasury/f24/delegations` | `treasury.f24.store` | `Modules\Treasury\Http\Controllers\F24DelegationController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/treasury/f24/delegations/{id}` | `treasury.f24.show` | `Modules\Treasury\Http\Controllers\F24DelegationController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `PUT` | `/api/v1/treasury/f24/delegations/{id}` | `treasury.f24.update` | `Modules\Treasury\Http\Controllers\F24DelegationController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `DELETE` | `/api/v1/treasury/f24/delegations/{id}` | `treasury.f24.destroy` | `Modules\Treasury\Http\Controllers\F24DelegationController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/treasury/f24/delegations/{id}/download` | `treasury.f24.download` | `Modules\Treasury\Http\Controllers\F24DelegationController@download` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/treasury/f24/delegations/{id}/export-entratel` | `treasury.f24.export-entratel` | `Modules\Treasury\Http\Controllers\F24FlowController@exportEntratel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/treasury/f24/delegations/{id}/generate` | `treasury.f24.generate` | `Modules\Treasury\Http\Controllers\F24DelegationController@generate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/treasury/f24/delegations/{id}/mark-paid` | `treasury.f24.mark-paid` | `Modules\Treasury\Http\Controllers\F24DelegationController@markPaid` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/treasury/f24/delegations/{id}/pdf` | `treasury.f24.pdf` | `Modules\Treasury\Http\Controllers\F24CalendarController@summaryPdf` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/treasury/f24/delegations/{id}/quietanza` | `treasury.f24.quietanza` | `Modules\Treasury\Http\Controllers\F24FlowController@quietanza` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/treasury/f24/delegations/{id}/quietanza/download` | `treasury.f24.quietanza.download` | `Modules\Treasury\Http\Controllers\F24FlowController@downloadQuietanza` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/treasury/f24/delegations/{id}/reject` | `treasury.f24.reject` | `Modules\Treasury\Http\Controllers\F24FlowController@reject` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/treasury/f24/delegations/{id}/reopen` | `treasury.f24.reopen` | `Modules\Treasury\Http\Controllers\F24FlowController@reopen` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/treasury/f24/delegations/{id}/submit` | `treasury.f24.submit` | `Modules\Treasury\Http\Controllers\F24FlowController@submit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/treasury/f24/delegations/{id}/validate` | `treasury.f24.validate` | `Modules\Treasury\Http\Controllers\F24DelegationController@validateDelegation` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/treasury/f24/prefill` | `treasury.f24.prefill` | `Modules\Treasury\Http\Controllers\F24FlowController@prefillMonth` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/treasury/f24/ravvedimento` | `treasury.f24.ravvedimento` | `Modules\Treasury\Http\Controllers\F24FlowController@ravvedimento` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/treasury/f24/tax-codes` | `treasury.f24.tax-codes` | `Modules\Treasury\Http\Controllers\F24DelegationController@taxCodes` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/treasury/f24/tax-credits` | `treasury.f24.tax-credits.index` | `Modules\Treasury\Http\Controllers\F24FlowController@taxCredits` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `PUT` | `/api/v1/treasury/f24/tax-credits` | `treasury.f24.tax-credits.save` | `Modules\Treasury\Http\Controllers\F24FlowController@saveCredit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/treasury/forecast-scenarios` | `treasury.forecast-scenarios.index` | `Modules\Treasury\Http\Controllers\LiquidityForecastController@scenarios` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/treasury/forecast-scenarios` | `treasury.forecast-scenarios.store` | `Modules\Treasury\Http\Controllers\LiquidityForecastController@storeScenario` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/treasury/fx/exposure` | `-` | `Modules\Treasury\Http\Controllers\FxRiskController@exposure` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/treasury/fx/revalue` | `-` | `Modules\Treasury\Http\Controllers\FxRiskController@revalue` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/treasury/iban/check` | `-` | `Modules\Treasury\Http\Controllers\OpenBankingController@checkIban` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/treasury/kpis` | `treasury.kpis` | `Modules\Treasury\Http\Controllers\TreasuryKpiController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/treasury/liquidity/forecast` | `treasury.liquidity.forecast` | `Modules\Treasury\Http\Controllers\LiquidityForecastController@forecast` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/treasury/liquidity/intercompany-transfer` | `-` | `Modules\Treasury\Http\Controllers\LiquidityController@intercompanyTransfer` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/treasury/liquidity/pools/{poolId}/sweep` | `-` | `Modules\Treasury\Http\Controllers\LiquidityController@sweepPool` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/treasury/liquidity/working-capital` | `-` | `Modules\Treasury\Http\Controllers\LiquidityController@workingCapital` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/treasury/movements` | `treasury.movements.index` | `Modules\Treasury\Http\Controllers\TreasuryMovementController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury, App\Http\Middleware\AuditSensitiveAccess:BankTransaction,VIEWED` |
| `POST` | `/api/v1/treasury/open-banking/consents` | `-` | `Modules\Treasury\Http\Controllers\OpenBankingController@storeConsent` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/treasury/open-banking/consents` | `treasury.open-banking.consents.index` | `Modules\Treasury\Http\Controllers\OpenBankingSyncController@consents` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/treasury/open-banking/consents/{id}/account` | `-` | `Modules\Treasury\Http\Controllers\OpenBankingController@account` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/treasury/open-banking/consents/{id}/sync` | `treasury.open-banking.sync` | `Modules\Treasury\Http\Controllers\OpenBankingSyncController@sync` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/treasury/open-banking/payments` | `-` | `Modules\Treasury\Http\Controllers\OpenBankingController@initiatePayment` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/treasury/open-banking/payments/{id}` | `-` | `Modules\Treasury\Http\Controllers\OpenBankingController@showPayment` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/treasury/open-banking/status` | `treasury.open-banking.status` | `Modules\Treasury\Http\Controllers\OpenBankingSyncController@status` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/treasury/open-banking/sync-runs` | `treasury.open-banking.sync-runs` | `Modules\Treasury\Http\Controllers\OpenBankingSyncController@runs` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/treasury/pagopa-notices` | `treasury.pagopa-notices.index` | `Modules\Treasury\Http\Controllers\PagoPaNoticeController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/treasury/pagopa-notices` | `treasury.pagopa-notices.store` | `Modules\Treasury\Http\Controllers\PagoPaNoticeController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/treasury/pagopa-notices/{id}` | `treasury.pagopa-notices.show` | `Modules\Treasury\Http\Controllers\PagoPaNoticeController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/treasury/pagopa-notices/{id}/cancel` | `treasury.pagopa-notices.cancel` | `Modules\Treasury\Http\Controllers\PagoPaNoticeController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/treasury/pagopa-notices/{id}/mark-paid` | `treasury.pagopa-notices.mark-paid` | `Modules\Treasury\Http\Controllers\PagoPaNoticeController@markPaid` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/treasury/pagopa-notices/{id}/qr-payload` | `treasury.pagopa-notices.qr-payload` | `Modules\Treasury\Http\Controllers\PagoPaNoticeController@qrPayload` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/treasury/payment-batches` | `payment-batches.index` | `Modules\Treasury\Http\Controllers\PaymentBatchController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/treasury/payment-batches` | `payment-batches.store` | `Modules\Treasury\Http\Controllers\PaymentBatchController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/treasury/payment-batches/{id}/approve` | `-` | `Modules\Treasury\Http\Controllers\PaymentBatchController@approve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/treasury/payment-batches/{id}/cancel` | `-` | `Modules\Treasury\Http\Controllers\PaymentBatchController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/treasury/payment-batches/{id}/confirm` | `-` | `Modules\Treasury\Http\Controllers\PaymentBatchController@confirm` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/treasury/payment-batches/{id}/download-xml` | `-` | `Modules\Treasury\Http\Controllers\PaymentBatchController@downloadXml` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/treasury/payment-batches/{id}/execute` | `-` | `Modules\Treasury\Http\Controllers\PaymentBatchController@execute` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/treasury/payment-batches/{id}/export` | `-` | `Modules\Treasury\Http\Controllers\PaymentBatchController@export` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/treasury/payment-batches/{id}/pain002` | `-` | `Modules\Treasury\Http\Controllers\PaymentBatchController@importPain002` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/treasury/payment-batches/{id}/submit-approval` | `-` | `Modules\Treasury\Http\Controllers\PaymentBatchController@submitApproval` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/treasury/payment-batches/{payment_batch}` | `payment-batches.show` | `Modules\Treasury\Http\Controllers\PaymentBatchController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/treasury/payment-flows` | `treasury.payment-flows.index` | `Modules\Treasury\Http\Controllers\PaymentFlowController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/treasury/payment-flows/batches` | `treasury.payment-flows.batches` | `Modules\Treasury\Http\Controllers\PaymentFlowController@storeBatch` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/treasury/payment-flows/payables` | `treasury.payment-flows.payables` | `Modules\Treasury\Http\Controllers\PaymentFlowController@payables` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/treasury/payment-flows/preview` | `treasury.payment-flows.preview` | `Modules\Treasury\Http\Controllers\PaymentFlowController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/treasury/payment-proposals` | `treasury.payment-proposals.index` | `Modules\Treasury\Http\Controllers\PaymentProposalController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/treasury/payment-proposals` | `treasury.payment-proposals.store` | `Modules\Treasury\Http\Controllers\PaymentProposalController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/treasury/payment-proposals/{id}` | `treasury.payment-proposals.show` | `Modules\Treasury\Http\Controllers\PaymentProposalController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/treasury/payment-proposals/{id}/approve` | `treasury.payment-proposals.approve` | `Modules\Treasury\Http\Controllers\PaymentProposalController@approve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/treasury/payment-proposals/{id}/reject` | `treasury.payment-proposals.reject` | `Modules\Treasury\Http\Controllers\PaymentProposalController@reject` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/treasury/positions/buffer` | `-` | `Modules\Treasury\Http\Controllers\CashPositionController@liquidityBuffer` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/treasury/positions/cash` | `treasury.positions.cash` | `Modules\Treasury\Http\Controllers\TreasuryBalanceController@position` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/treasury/positions/intraday` | `-` | `Modules\Treasury\Http\Controllers\CashPositionController@intraday` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/treasury/reconciliations` | `-` | `Modules\Treasury\Http\Controllers\BankReconciliationController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/treasury/reconciliations/auto-reconcile` | `-` | `Modules\Treasury\Http\Controllers\BankReconciliationController@runAutoReconciliation` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/treasury/reconciliations/lines/{lineId}/match` | `-` | `Modules\Treasury\Http\Controllers\BankReconciliationController@matchManually` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/treasury/reconciliations/{id}/approve` | `-` | `Modules\Treasury\Http\Controllers\BankReconciliationController@approve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/treasury/recurring-items` | `treasury.recurring-items.index` | `Modules\Treasury\Http\Controllers\LiquidityForecastController@recurringItems` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/treasury/recurring-items` | `treasury.recurring-items.store` | `Modules\Treasury\Http\Controllers\LiquidityForecastController@storeRecurringItem` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `DELETE` | `/api/v1/treasury/recurring-items/{id}` | `treasury.recurring-items.destroy` | `Modules\Treasury\Http\Controllers\LiquidityForecastController@destroyRecurringItem` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/treasury/riba/batches` | `treasury.riba.index` | `Modules\Treasury\Http\Controllers\RibaPortfolioController@batches` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/treasury/riba/batches` | `treasury.riba.store` | `Modules\Treasury\Http\Controllers\RibaController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/treasury/riba/batches/{id}` | `treasury.riba.show` | `Modules\Treasury\Http\Controllers\RibaController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/treasury/riba/batches/{id}/export` | `treasury.riba.export` | `Modules\Treasury\Http\Controllers\RibaController@export` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/treasury/riba/batches/{id}/file` | `treasury.riba.file` | `Modules\Treasury\Http\Controllers\RibaController@file` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/treasury/riba/portfolio` | `treasury.riba.portfolio` | `Modules\Treasury\Http\Controllers\RibaPortfolioController@portfolio` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/treasury/riba/receipts/{id}/paid` | `treasury.riba.paid` | `Modules\Treasury\Http\Controllers\RibaController@paid` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/treasury/riba/receipts/{id}/unpaid` | `treasury.riba.unpaid` | `Modules\Treasury\Http\Controllers\RibaController@unpaid` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/treasury/scadenzario` | `treasury.scadenzario` | `Modules\Treasury\Http\Controllers\ScadenzarioController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/treasury/sdd/batches` | `treasury.sdd.batches.index` | `Modules\Treasury\Http\Controllers\SddCollectionController@listBatches` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/treasury/sdd/batches` | `treasury.sdd.batches.store` | `Modules\Treasury\Http\Controllers\SddCollectionController@storeBatch` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/treasury/sdd/batches/{id}` | `treasury.sdd.batches.show` | `Modules\Treasury\Http\Controllers\SddCollectionController@showBatch` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/treasury/sdd/batches/{id}/cancel` | `treasury.sdd.batches.cancel` | `Modules\Treasury\Http\Controllers\SddCollectionController@cancelBatch` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/treasury/sdd/batches/{id}/download` | `treasury.sdd.batches.download` | `Modules\Treasury\Http\Controllers\SddCollectionController@downloadBatch` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/treasury/sdd/batches/{id}/export` | `treasury.sdd.batches.export` | `Modules\Treasury\Http\Controllers\SddCollectionController@exportBatch` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/treasury/sdd/batches/{id}/settle` | `treasury.sdd.batches.settle` | `Modules\Treasury\Http\Controllers\SddCollectionController@settleBatch` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/treasury/sdd/batches/{id}/submit` | `treasury.sdd.batches.submit` | `Modules\Treasury\Http\Controllers\SddCollectionController@submitBatch` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/treasury/sdd/candidates` | `treasury.sdd.candidates` | `Modules\Treasury\Http\Controllers\SddCollectionController@candidates` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/treasury/sdd/mandates` | `treasury.sdd.mandates.index` | `Modules\Treasury\Http\Controllers\SddMandateController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/treasury/sdd/mandates` | `treasury.sdd.mandates.store` | `Modules\Treasury\Http\Controllers\SddMandateController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/treasury/sdd/mandates/expire` | `treasury.sdd.mandates.expire` | `Modules\Treasury\Http\Controllers\SddMandateController@expire` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/treasury/sdd/mandates/{id}` | `treasury.sdd.mandates.show` | `Modules\Treasury\Http\Controllers\SddMandateController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `PUT` | `/api/v1/treasury/sdd/mandates/{id}` | `treasury.sdd.mandates.update` | `Modules\Treasury\Http\Controllers\SddMandateController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/treasury/sdd/mandates/{id}/document` | `treasury.sdd.mandates.document.store` | `Modules\Treasury\Http\Controllers\SddMandateController@attachDocument` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/treasury/sdd/mandates/{id}/document` | `treasury.sdd.mandates.document.show` | `Modules\Treasury\Http\Controllers\SddMandateController@document` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/treasury/sdd/mandates/{id}/reactivate` | `treasury.sdd.mandates.reactivate` | `Modules\Treasury\Http\Controllers\SddMandateController@reactivate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/treasury/sdd/mandates/{id}/revoke` | `treasury.sdd.mandates.revoke` | `Modules\Treasury\Http\Controllers\SddMandateController@revoke` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/treasury/sdd/mandates/{id}/seda` | `treasury.sdd.mandates.seda` | `Modules\Treasury\Http\Controllers\SddMandateController@requestSeda` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/treasury/sdd/mandates/{id}/suspend` | `treasury.sdd.mandates.suspend` | `Modules\Treasury\Http\Controllers\SddMandateController@suspend` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/treasury/sdd/prenotifications` | `treasury.sdd.prenotifications.index` | `Modules\Treasury\Http\Controllers\SddCollectionController@prenotifications` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/treasury/sdd/prenotifications` | `treasury.sdd.prenotifications.store` | `Modules\Treasury\Http\Controllers\SddCollectionController@notify` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/treasury/sdd/prenotifications/generate` | `treasury.sdd.prenotifications.generate` | `Modules\Treasury\Http\Controllers\SddCollectionController@generateNotifications` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/treasury/sdd/returns` | `treasury.sdd.returns.index` | `Modules\Treasury\Http\Controllers\SddCollectionController@listReturns` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/treasury/sdd/returns` | `treasury.sdd.returns.store` | `Modules\Treasury\Http\Controllers\SddCollectionController@storeReturn` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/treasury/sdd/returns/import` | `treasury.sdd.returns.import` | `Modules\Treasury\Http\Controllers\SddCollectionController@importReturns` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/treasury/sdd/seda-messages` | `treasury.sdd.seda-messages.index` | `Modules\Treasury\Http\Controllers\SddMandateController@sedaMessages` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/treasury/sdd/seda-messages/{id}/download` | `treasury.sdd.seda-messages.download` | `Modules\Treasury\Http\Controllers\SddMandateController@downloadSeda` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/treasury/sdd/seda-responses` | `treasury.sdd.seda-responses` | `Modules\Treasury\Http\Controllers\SddMandateController@importSedaResponse` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/treasury/smart-reconciliation/lines` | `treasury.smart-reconciliation.lines` | `Modules\Treasury\Http\Controllers\SmartReconciliationController@lines` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/treasury/smart-reconciliation/lines/{id}/refresh` | `treasury.smart-reconciliation.refresh` | `Modules\Treasury\Http\Controllers\SmartReconciliationController@refresh` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/treasury/smart-reconciliation/lines/{id}/unmatch` | `treasury.smart-reconciliation.unmatch` | `Modules\Treasury\Http\Controllers\SmartReconciliationController@unmatch` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/treasury/smart-reconciliation/proposals/{id}/apply` | `treasury.smart-reconciliation.apply` | `Modules\Treasury\Http\Controllers\SmartReconciliationController@apply` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/treasury/smart-reconciliation/proposals/{id}/reject` | `treasury.smart-reconciliation.reject` | `Modules\Treasury\Http\Controllers\SmartReconciliationController@reject` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/treasury/smart-reconciliation/run` | `treasury.smart-reconciliation.run` | `Modules\Treasury\Http\Controllers\SmartReconciliationController@run` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/treasury/smart-reconciliation/summary` | `treasury.smart-reconciliation.summary` | `Modules\Treasury\Http\Controllers\SmartReconciliationController@summary` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/treasury/statement-imports` | `treasury.statement-imports.store` | `Modules\Treasury\Http\Controllers\StatementImportController@import` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/treasury/statements/import` | `-` | `Modules\Treasury\Http\Controllers\BankReconciliationController@importStatement` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/treasury/transfers` | `treasury.transfers.store` | `Modules\Treasury\Http\Controllers\TreasuryMovementController@transfer` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/accounting/fx-revaluations`

- **Route Name**: `accounting.fx-revaluations.index`
- **Action**: `Modules\Treasury\Currency\Http\Controllers\FxRevaluationController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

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

### `POST /api/v1/accounting/fx-revaluations`

- **Route Name**: `accounting.fx-revaluations.store`
- **Action**: `Modules\Treasury\Currency\Http\Controllers\FxRevaluationController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Treasury\Currency\Http\Requests\SimulateRevaluationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `period_end`: `['required', 'date_format:Y-m-d']`
    - `period_type`: `['required', 'string', Rule::enum(RevaluationPeriodType::class)]`
    - `currencies`: `['sometimes', 'nullable', 'array']`
    - `currencies.*`: `['string', 'size:3', 'alpha']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Treasury\Currency\Http\Resources\FxRevaluationResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (CurrencyDomainException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/accounting/fx-revaluations/{id}`

- **Route Name**: `accounting.fx-revaluations.show`
- **Action**: `Modules\Treasury\Currency\Http\Controllers\FxRevaluationController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Treasury\Currency\Http\Resources\FxRevaluationResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (CurrencyDomainException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/accounting/fx-revaluations/{id}/post`

- **Route Name**: `accounting.fx-revaluations.post`
- **Action**: `Modules\Treasury\Currency\Http\Controllers\FxRevaluationController@post`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Treasury\Currency\Http\Requests\PostRevaluationRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Treasury\Currency\Http\Resources\FxRevaluationResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($key === null)`
  - Branch: `catch (CurrencyDomainException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/accounting/fx-revaluations/{id}/reverse`

- **Route Name**: `accounting.fx-revaluations.reverse`
- **Action**: `Modules\Treasury\Currency\Http\Controllers\FxRevaluationController@reverse`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Treasury\Currency\Http\Requests\ReverseRevaluationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reversal_date`: `['sometimes', 'nullable', 'date_format:Y-m-d']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Treasury\Currency\Http\Resources\FxRevaluationResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (CurrencyDomainException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/currencies/exposure`

- **Route Name**: `currencies.exposure`
- **Action**: `Modules\Treasury\Currency\Http\Controllers\CurrencyExposureController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:currencies`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Treasury\Currency\Http\Requests\ExposureRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `as_of`: `['sometimes', 'nullable', 'date_format:Y-m-d']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($handler->handle(new GetCurrencyExposureQuery($this->tenantId(), $asOf)), $this->message('exposure'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/currencies/rates`

- **Route Name**: `currencies.rates.index`
- **Action**: `Modules\Treasury\Currency\Http\Controllers\CurrencyRateController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:currencies`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Treasury\Currency\Http\Requests\ListRatesRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `base`: `['sometimes', 'nullable', 'string', 'size:3', 'alpha']`
    - `quote`: `['sometimes', 'nullable', 'string', 'size:3', 'alpha']`
    - `rate_type`: `['sometimes', 'nullable', 'string', Rule::in(RateType::values())]`
    - `from`: `['sometimes', 'nullable', 'date_format:Y-m-d']`
    - `to`: `['sometimes', 'nullable', 'date_format:Y-m-d', 'after_or_equal:from']`
    - `per_page`: `['sometimes', 'integer', 'min:1', 'max:366']`
    - `page`: `['sometimes', 'integer', 'min:1']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/currencies/rates`

- **Route Name**: `currencies.rates.store`
- **Action**: `Modules\Treasury\Currency\Http\Controllers\CurrencyRateController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:currencies`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Treasury\Currency\Http\Requests\StoreManualRateRequest`
  - `authorize()`: `return true;`
  - `prepareForValidation()`: `$this->merge(['base' => is_string($this->input('base')) ? strtoupper(trim($this->input('base'))) : $this->input('base'), 'quote' => is_string($this->input('quote')) ? strtoupper(trim($this->input('quote'))) : $this->input('quote'), 'rate' => is_int($this->input('rate')) || is_float($this->input('rate')) ? (string) $this->input('rate') : $this->input('rate')]);`
  - **Regole**:
    - `base`: `['required', 'string', 'size:3', 'alpha']`
    - `quote`: `['required', 'string', 'size:3', 'alpha', 'different:base']`
    - `rate`: `['required', 'regex:/^\d{1,10}(\.\d{1,6})?$/', 'not_in:0,0.0,0.00,0.000,0.0000,0.00000,0.000000']`
    - `valid_on`: `['required', 'date_format:Y-m-d']`
    - `rate_type`: `['sometimes', 'string', Rule::in(RateType::values())]`
    - `reason`: `['required_if:rate_type,contract', 'nullable', 'string', 'max:500']`
    - `contract_reference`: `['nullable', 'string', 'max:80']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Treasury\Currency\Http\Resources\ExchangeRateResource`
  - `id`: `(string) $this->resource->getKey()`
  - `base`: `$this->resource->source`
  - `quote`: `$this->resource->target`
  - `rate`: `(string) $this->resource->rate`
  - `rate_type`: `$this->resource->rate_type`
  - `source`: `$this->resource->rate_source`
  - `valid_on`: `ExchangeRateMapper::day($this->resource->getRawOriginal('effective_date'))`
  - `is_derived`: `(bool) $this->resource->is_derived`
  - `is_contract`: `$this->resource->rate_type === RateType::Contract->value`
  - `version`: `(int) $this->resource->version`
  - `superseded_by`: `$this->resource->superseded_by`
  - `tenant_id`: `$this->resource->tenant_id`
  - `reason`: `$this->resource->reason`
  - `contract_reference`: `$this->resource->contract_reference`
  - `created_at`: `$this->resource->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (CurrencyDomainException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/currencies/rates/export`

- **Route Name**: `currencies.rates.export`
- **Action**: `Modules\Treasury\Currency\Http\Controllers\CurrencyRateController@export`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:currencies`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Treasury\Currency\Http\Requests\ExportRatesRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `from`: `['required', 'date_format:Y-m-d']`
    - `to`: `['required', 'date_format:Y-m-d', 'after_or_equal:from']`
    - `format`: `['sometimes', 'string', Rule::in(['csv', 'xlsx'])]`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/currencies/rates/resolve`

- **Route Name**: `currencies.rates.resolve`
- **Action**: `Modules\Treasury\Currency\Http\Controllers\CurrencyRateController@resolve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:currencies`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Treasury\Currency\Http\Requests\ResolveRateRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `base`: `['required', 'string', 'size:3', 'alpha']`
    - `quote`: `['required', 'string', 'size:3', 'alpha']`
    - `date`: `['required', 'date_format:Y-m-d']`
    - `rate_type`: `['sometimes', 'string', Rule::in(RateType::values())]`
    - `contract_reference`: `['nullable', 'string', 'max:80']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($rate->toArray(), $this->message('resolved'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (CurrencyDomainException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/currencies/rates/sync`

- **Route Name**: `currencies.rates.sync`
- **Action**: `Modules\Treasury\Currency\Http\Controllers\CurrencySyncController@sync`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:currencies`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Treasury\Currency\Http\Requests\SyncRatesRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `providers`: `['sometimes', 'array', 'min:1']`
    - `providers.*`: `['string', Rule::in([RateSource::Ecb->value, RateSource::Snb->value, RateSource::Estv->value])]`
- **FormRequest**: `Modules\Treasury\Currency\Application\Handlers\RequestExchangeRateSyncHandler`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Treasury\Currency\Http\Resources\SyncRunResource`
  - `id`: `(string) $this->resource->getKey()`
  - `provider`: `$this->resource->provider`
  - `status`: `$this->resource->status->value`
  - `trigger`: `$this->resource->trigger->value`
  - `started_at`: `$this->resource->started_at?->toIso8601String()`
  - `finished_at`: `$this->resource->finished_at?->toIso8601String()`
  - `rates_count`: `(int) $this->resource->rates_count`
  - `derived_count`: `(int) $this->resource->derived_count`
  - `latest_rate_date`: `$this->resource->latest_rate_date?->toDateString()`
  - `error_message`: `$this->resource->error_message`
  - `created_at`: `$this->resource->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (CurrencyDomainException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/currencies/sync-runs`

- **Route Name**: `currencies.sync-runs.index`
- **Action**: `Modules\Treasury\Currency\Http\Controllers\CurrencySyncController@runs`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:currencies`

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

### `GET|HEAD /api/v1/settings/currencies`

- **Route Name**: `settings.currencies.show`
- **Action**: `Modules\Treasury\Currency\Http\Controllers\CurrencySettingsController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:currencies`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Treasury\Currency\Http\Resources\CurrencySettingsResource`
  - `__raw__`: `$this->resource->toArray()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/settings/currencies`

- **Route Name**: `settings.currencies.update`
- **Action**: `Modules\Treasury\Currency\Http\Controllers\CurrencySettingsController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:currencies`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Treasury\Currency\Http\Requests\UpdateCurrencySettingsRequest`
  - `authorize()`: `return true;`
  - `prepareForValidation()`: `$threshold = $this->input('alert_threshold_percent');
if (is_int($threshold) || is_float($threshold)) {
    $this->merge(['alert_threshold_percent' => (string) $threshold]);
}`
  - **Regole**:
    - `active_currencies`: `['required', 'array', 'min:1']`
    - `active_currencies.*`: `['string', 'size:3', 'alpha']`
    - `alert_threshold_percent`: `['nullable', 'regex:/^\d{1,3}(\.\d{1,2})?$/']`
    - `unrealized_gain_treatment`: `['required', 'string', Rule::enum(UnrealizedGainTreatment::class)]`
    - `vat_rate_method`: `['sometimes', 'nullable', 'string', Rule::enum(VatRateMethod::class)]`
    - `revaluation_accounts`: `['sometimes', 'nullable', 'array']`
    - `revaluation_accounts.unrealized_gain`: `['nullable', 'uuid']`
    - `revaluation_accounts.unrealized_loss`: `['nullable', 'uuid']`
    - `revaluation_accounts.unrealized_gain_provision`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Treasury\Currency\Http\Resources\CurrencySettingsResource`
  - `__raw__`: `$this->resource->toArray()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (CurrencyDomainException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/treasury/balances`

- **Route Name**: `treasury.balances`
- **Action**: `Modules\Treasury\Http\Controllers\TreasuryBalanceController@balances`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `date`: `['nullable', 'date_format:Y-m-d']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($this->balances->balancesAt((string) $tenantContext->getTenantId(), $date), 'Bank balances')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->balances->balancesAt()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/treasury/bank-accounts`

- **Route Name**: `bank-accounts.index`
- **Action**: `Modules\Treasury\Http\Controllers\BankAccountController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `currency`
  - `is_active`
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Treasury\Http\Resources\BankAccountResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `company_id`: `$this->company_id`
  - `bank_name`: `$this->bank_name`
  - `branch_name`: `$this->branch_name`
  - `iban`: `$this->iban`
  - `bic_swift`: `$this->bic_swift`
  - `qr_iban`: `$this->qr_iban`
  - `qr_iid`: `$this->qr_iid`
  - `besr_id`: `$this->besr_id`
  - `preferred_pain_version`: `$this->preferred_pain_version`
  - `reconciliation_tolerance`: `$this->reconciliation_tolerance === null ? null : (float) $this->reconciliation_tolerance`
  - `reconciliation_max_fee`: `$this->reconciliation_max_fee === null ? null : (float) $this->reconciliation_max_fee`
  - `currency`: `$this->currency`
  - `account_type`: `$this->account_type`
  - `current_balance`: `(float) $this->current_balance`
  - `available_balance`: `(float) $this->available_balance`
  - `overdraft_limit`: `(float) $this->overdraft_limit`
  - `is_default`: `(bool) $this->is_default`
  - `is_active`: `(bool) $this->is_active`
  - `is_pool_header`: `(bool) $this->is_pool_header`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->has('currency'))`
  - Branch: `if ($request->has('is_active'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/treasury/bank-accounts`

- **Route Name**: `bank-accounts.store`
- **Action**: `Modules\Treasury\Http\Controllers\BankAccountController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Treasury\Http\Requests\StoreBankAccountRequest`
  - `authorize()`: `return true;`
  - `prepareForValidation()`: `$this->merge(array_filter(['iban' => $this->has('iban') ? strtoupper(str_replace(' ', '', (string) $this->input('iban'))) : null, 'currency' => $this->has('currency') ? strtoupper((string) $this->input('currency')) : null], static fn(?string $value): bool => $value !== null));`
  - **Regole**:
    - `bank_name`: `[$isUpdate ? 'sometimes' : 'required', 'string', 'max:150']`
    - `branch_name`: `['nullable', 'string', 'max:150']`
    - `iban`: `$isUpdate ? ['prohibited'] : ['required', 'string', 'max:34', new ValidIban(), Rule::unique('bank_accounts', 'iban')->where('tenant_id', $tenantId)->whereNull('deleted_at')]`
    - `bic_swift`: `['nullable', 'string', 'regex:/^[A-Za-z]{6}[A-Za-z0-9]{2}([A-Za-z0-9]{3})?$/']`
    - `qr_iban`: `['nullable', 'string', 'regex:/^(CH|LI)\d{2}3[01]\d{3}[0-9A-Z]{12}$/']`
    - `qr_iid`: `['nullable', 'string', 'regex:/^3[01]\d{3}$/']`
    - `besr_id`: `['nullable', 'string', 'regex:/^\d{6,9}$/']`
    - `preferred_pain_version`: `['nullable', 'string', 'in:03,09']`
    - `reconciliation_tolerance`: `['nullable', 'numeric', 'min:0', 'max:1000', 'decimal:0,2']`
    - `reconciliation_max_fee`: `['nullable', 'numeric', 'min:0', 'max:1000', 'decimal:0,2']`
    - `account_number`: `['nullable', 'string', 'max:50']`
    - `currency`: `$isUpdate ? ['prohibited'] : ['required', 'string', 'size:3', 'alpha']`
    - `account_type`: `['nullable', 'string', 'in:checking,savings,escrow,credit_line,cash_pool_header']`
    - `gl_account_id`: `['nullable', 'uuid', $this->tenantOwns('chart_of_accounts')]`
    - `overdraft_limit`: `['nullable', 'numeric', 'min:0', 'decimal:0,2']`
    - `credit_line_limit`: `['nullable', 'numeric', 'min:0', 'decimal:0,2']`
    - `opening_balance`: `$isUpdate ? ['prohibited'] : ['nullable', 'numeric', 'decimal:0,2']`
    - `is_default`: `['nullable', 'boolean']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Treasury\Http\Resources\BankAccountResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `company_id`: `$this->company_id`
  - `bank_name`: `$this->bank_name`
  - `branch_name`: `$this->branch_name`
  - `iban`: `$this->iban`
  - `bic_swift`: `$this->bic_swift`
  - `qr_iban`: `$this->qr_iban`
  - `qr_iid`: `$this->qr_iid`
  - `besr_id`: `$this->besr_id`
  - `preferred_pain_version`: `$this->preferred_pain_version`
  - `reconciliation_tolerance`: `$this->reconciliation_tolerance === null ? null : (float) $this->reconciliation_tolerance`
  - `reconciliation_max_fee`: `$this->reconciliation_max_fee === null ? null : (float) $this->reconciliation_max_fee`
  - `currency`: `$this->currency`
  - `account_type`: `$this->account_type`
  - `current_balance`: `(float) $this->current_balance`
  - `available_balance`: `(float) $this->available_balance`
  - `overdraft_limit`: `(float) $this->overdraft_limit`
  - `is_default`: `(bool) $this->is_default`
  - `is_active`: `(bool) $this->is_active`
  - `is_pool_header`: `(bool) $this->is_pool_header`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/treasury/bank-accounts/{bank_account}`

- **Route Name**: `bank-accounts.show`
- **Action**: `Modules\Treasury\Http\Controllers\BankAccountController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`, `App\Http\Middleware\AuditSensitiveAccess:BankAccount,VIEWED,,bank_account`

#### Parametri di Route e Query String
- **Route Params**: `bank_account`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Treasury\Http\Resources\BankAccountResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `company_id`: `$this->company_id`
  - `bank_name`: `$this->bank_name`
  - `branch_name`: `$this->branch_name`
  - `iban`: `$this->iban`
  - `bic_swift`: `$this->bic_swift`
  - `qr_iban`: `$this->qr_iban`
  - `qr_iid`: `$this->qr_iid`
  - `besr_id`: `$this->besr_id`
  - `preferred_pain_version`: `$this->preferred_pain_version`
  - `reconciliation_tolerance`: `$this->reconciliation_tolerance === null ? null : (float) $this->reconciliation_tolerance`
  - `reconciliation_max_fee`: `$this->reconciliation_max_fee === null ? null : (float) $this->reconciliation_max_fee`
  - `currency`: `$this->currency`
  - `account_type`: `$this->account_type`
  - `current_balance`: `(float) $this->current_balance`
  - `available_balance`: `(float) $this->available_balance`
  - `overdraft_limit`: `(float) $this->overdraft_limit`
  - `is_default`: `(bool) $this->is_default`
  - `is_active`: `(bool) $this->is_active`
  - `is_pool_header`: `(bool) $this->is_pool_header`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT|PATCH /api/v1/treasury/bank-accounts/{bank_account}`

- **Route Name**: `bank-accounts.update`
- **Action**: `Modules\Treasury\Http\Controllers\BankAccountController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `bank_account`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Treasury\Http\Requests\StoreBankAccountRequest`
  - `authorize()`: `return true;`
  - `prepareForValidation()`: `$this->merge(array_filter(['iban' => $this->has('iban') ? strtoupper(str_replace(' ', '', (string) $this->input('iban'))) : null, 'currency' => $this->has('currency') ? strtoupper((string) $this->input('currency')) : null], static fn(?string $value): bool => $value !== null));`
  - **Regole**:
    - `bank_name`: `[$isUpdate ? 'sometimes' : 'required', 'string', 'max:150']`
    - `branch_name`: `['nullable', 'string', 'max:150']`
    - `iban`: `$isUpdate ? ['prohibited'] : ['required', 'string', 'max:34', new ValidIban(), Rule::unique('bank_accounts', 'iban')->where('tenant_id', $tenantId)->whereNull('deleted_at')]`
    - `bic_swift`: `['nullable', 'string', 'regex:/^[A-Za-z]{6}[A-Za-z0-9]{2}([A-Za-z0-9]{3})?$/']`
    - `qr_iban`: `['nullable', 'string', 'regex:/^(CH|LI)\d{2}3[01]\d{3}[0-9A-Z]{12}$/']`
    - `qr_iid`: `['nullable', 'string', 'regex:/^3[01]\d{3}$/']`
    - `besr_id`: `['nullable', 'string', 'regex:/^\d{6,9}$/']`
    - `preferred_pain_version`: `['nullable', 'string', 'in:03,09']`
    - `reconciliation_tolerance`: `['nullable', 'numeric', 'min:0', 'max:1000', 'decimal:0,2']`
    - `reconciliation_max_fee`: `['nullable', 'numeric', 'min:0', 'max:1000', 'decimal:0,2']`
    - `account_number`: `['nullable', 'string', 'max:50']`
    - `currency`: `$isUpdate ? ['prohibited'] : ['required', 'string', 'size:3', 'alpha']`
    - `account_type`: `['nullable', 'string', 'in:checking,savings,escrow,credit_line,cash_pool_header']`
    - `gl_account_id`: `['nullable', 'uuid', $this->tenantOwns('chart_of_accounts')]`
    - `overdraft_limit`: `['nullable', 'numeric', 'min:0', 'decimal:0,2']`
    - `credit_line_limit`: `['nullable', 'numeric', 'min:0', 'decimal:0,2']`
    - `opening_balance`: `$isUpdate ? ['prohibited'] : ['nullable', 'numeric', 'decimal:0,2']`
    - `is_default`: `['nullable', 'boolean']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Treasury\Http\Resources\BankAccountResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `company_id`: `$this->company_id`
  - `bank_name`: `$this->bank_name`
  - `branch_name`: `$this->branch_name`
  - `iban`: `$this->iban`
  - `bic_swift`: `$this->bic_swift`
  - `qr_iban`: `$this->qr_iban`
  - `qr_iid`: `$this->qr_iid`
  - `besr_id`: `$this->besr_id`
  - `preferred_pain_version`: `$this->preferred_pain_version`
  - `reconciliation_tolerance`: `$this->reconciliation_tolerance === null ? null : (float) $this->reconciliation_tolerance`
  - `reconciliation_max_fee`: `$this->reconciliation_max_fee === null ? null : (float) $this->reconciliation_max_fee`
  - `currency`: `$this->currency`
  - `account_type`: `$this->account_type`
  - `current_balance`: `(float) $this->current_balance`
  - `available_balance`: `(float) $this->available_balance`
  - `overdraft_limit`: `(float) $this->overdraft_limit`
  - `is_default`: `(bool) $this->is_default`
  - `is_active`: `(bool) $this->is_active`
  - `is_pool_header`: `(bool) $this->is_pool_header`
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

### `DELETE /api/v1/treasury/bank-accounts/{bank_account}`

- **Route Name**: `bank-accounts.destroy`
- **Action**: `Modules\Treasury\Http\Controllers\BankAccountController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `bank_account`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['message' => 'Bank account soft deleted successfully.'])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/treasury/bank-accounts/{id}/balances`

- **Route Name**: `treasury.bank-accounts.balances`
- **Action**: `Modules\Treasury\Http\Controllers\TreasuryBalanceController@history`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `from_date`: `['nullable', 'date_format:Y-m-d']`
  - `to_date`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:from_date']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['message' => 'The period is at most one year.', 'errors' => ['to_date' => ['The period is at most one year.']]], 422)`
- **Inline Response**: `successResponse(['bank_account_id' => $account->id, 'currency' => $account->currency, 'from_date' => $from->toDateString(), 'to_date' => $to->toDateString(), ...$this->balances->history($tenantId, $account, $from, $to), 'at_end' => $this->balances->balanceOf($tenantId, $account, $to)], 'Bank account balance history')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->balances->history()`, `$this->balances->balanceOf()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($to->greaterThanOrEqualTo($from->addYear()))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/treasury/bank-accounts/{id}/charges`

- **Route Name**: `treasury.bank-accounts.charges`
- **Action**: `Modules\Treasury\Http\Controllers\TreasuryMovementController@charge`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Treasury\Http\Requests\StoreBankChargeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `movement_type`: `['required', Rule::in(TreasuryBankMovement::ChargeTypes)]`
    - `amount`: `['required', 'numeric', 'gt:0', 'max:9999999999999', 'decimal:0,2']`
    - `movement_date`: `['required', 'date_format:Y-m-d']`
    - `description`: `['nullable', 'string', 'max:255']`
    - `idempotency_key`: `['required', 'string', 'max:100']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Treasury\Http\Resources\TreasuryBankMovementResource`
  - `id`: `$this->id`
  - `movement_type`: `$this->movement_type`
  - `bank_account_id`: `$this->bank_account_id`
  - `counter_bank_account_id`: `$this->counter_bank_account_id`
  - `amount`: `(string) $this->amount`
  - `currency`: `$this->currency`
  - `movement_date`: `$this->movement_date->toDateString()`
  - `description`: `$this->description`
  - `idempotency_key`: `$this->idempotency_key`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->movements->charge()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/treasury/cash-forecasts`

- **Route Name**: `-`
- **Action**: `Modules\Treasury\Http\Controllers\CashForecastController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Treasury\Http\Resources\CashForecastResource`
  - `id`: `$this->id`
  - `forecast_number`: `$this->forecast_number`
  - `calculation_date`: `$this->calculation_date?->toDateString()`
  - `horizon_days`: `(int) $this->horizon_days`
  - `opening_cash_balance`: `(float) $this->opening_cash_balance`
  - `projected_inflows`: `(float) $this->projected_inflows`
  - `projected_outflows`: `(float) $this->projected_outflows`
  - `closing_cash_balance`: `(float) $this->closing_cash_balance`
  - `min_liquidity_threshold`: `(float) $this->min_liquidity_threshold`
  - `deficit_detected`: `(bool) $this->deficit_detected`
  - `deficit_date`: `$this->deficit_date?->toDateString()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/treasury/cash-forecasts/generate`

- **Route Name**: `-`
- **Action**: `Modules\Treasury\Http\Controllers\CashForecastController@generate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `scenario_code` (default: `'BASELINE'`)
  - `horizon_days` (default: `90`)
  - `calculation_date` (default: `now(`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Treasury\Http\Requests\GenerateForecastRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `scenario_code`: `['nullable', 'string', 'max:50']`
    - `horizon_days`: `['nullable', 'integer', 'in:30,60,90,180,360']`
    - `calculation_date`: `['nullable', 'date']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Treasury\Http\Resources\CashForecastResource`
  - `id`: `$this->id`
  - `forecast_number`: `$this->forecast_number`
  - `calculation_date`: `$this->calculation_date?->toDateString()`
  - `horizon_days`: `(int) $this->horizon_days`
  - `opening_cash_balance`: `(float) $this->opening_cash_balance`
  - `projected_inflows`: `(float) $this->projected_inflows`
  - `projected_outflows`: `(float) $this->projected_outflows`
  - `closing_cash_balance`: `(float) $this->closing_cash_balance`
  - `min_liquidity_threshold`: `(float) $this->min_liquidity_threshold`
  - `deficit_detected`: `(bool) $this->deficit_detected`
  - `deficit_date`: `$this->deficit_date?->toDateString()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->generateAction->execute()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/treasury/cash-forecasts/{id}`

- **Route Name**: `-`
- **Action**: `Modules\Treasury\Http\Controllers\CashForecastController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Treasury\Http\Resources\CashForecastResource`
  - `id`: `$this->id`
  - `forecast_number`: `$this->forecast_number`
  - `calculation_date`: `$this->calculation_date?->toDateString()`
  - `horizon_days`: `(int) $this->horizon_days`
  - `opening_cash_balance`: `(float) $this->opening_cash_balance`
  - `projected_inflows`: `(float) $this->projected_inflows`
  - `projected_outflows`: `(float) $this->projected_outflows`
  - `closing_cash_balance`: `(float) $this->closing_cash_balance`
  - `min_liquidity_threshold`: `(float) $this->min_liquidity_threshold`
  - `deficit_detected`: `(bool) $this->deficit_detected`
  - `deficit_date`: `$this->deficit_date?->toDateString()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/treasury/cash-forecasts/{id}/evaluate-deficits`

- **Route Name**: `-`
- **Action**: `Modules\Treasury\Http\Controllers\CashForecastController@evaluateDeficits`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json($evaluation)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->forecastService->evaluateDeficits()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/treasury/cash-registers`

- **Route Name**: `treasury.cash-registers.index`
- **Action**: `Modules\Treasury\Http\Controllers\CashRegisterController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Treasury\Http\Resources\CashRegisterResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `currency`: `$this->currency`
  - `gl_account_id`: `$this->gl_account_id`
  - `opening_balance`: `(string) $this->opening_balance`
  - `current_balance`: `(string) $this->current_balance`
  - `last_closed_date`: `$this->last_closed_date?->toDateString()`
  - `is_active`: `(bool) $this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/treasury/cash-registers`

- **Route Name**: `treasury.cash-registers.store`
- **Action**: `Modules\Treasury\Http\Controllers\CashRegisterController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Treasury\Http\Requests\StoreCashRegisterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `['required', 'string', 'max:30', Rule::unique('treasury_cash_registers', 'code')->where('tenant_id', app(TenantContext::class)->getTenantId())->whereNull('deleted_at')]`
    - `name`: `['required', 'string', 'max:150']`
    - `currency`: `['required', 'string', 'size:3', 'alpha']`
    - `gl_account_id`: `['required', 'uuid', $this->tenantOwns('chart_of_accounts')]`
    - `opening_balance`: `['nullable', 'numeric', 'min:0', 'max:9999999999999', 'decimal:0,2']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Treasury\Http\Resources\CashRegisterResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `currency`: `$this->currency`
  - `gl_account_id`: `$this->gl_account_id`
  - `opening_balance`: `(string) $this->opening_balance`
  - `current_balance`: `(string) $this->current_balance`
  - `last_closed_date`: `$this->last_closed_date?->toDateString()`
  - `is_active`: `(bool) $this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->cash->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/treasury/cash-registers/{id}`

- **Route Name**: `treasury.cash-registers.show`
- **Action**: `Modules\Treasury\Http\Controllers\CashRegisterController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Treasury\Http\Resources\CashRegisterResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `currency`: `$this->currency`
  - `gl_account_id`: `$this->gl_account_id`
  - `opening_balance`: `(string) $this->opening_balance`
  - `current_balance`: `(string) $this->current_balance`
  - `last_closed_date`: `$this->last_closed_date?->toDateString()`
  - `is_active`: `(bool) $this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/treasury/cash-registers/{id}/close`

- **Route Name**: `treasury.cash-registers.close`
- **Action**: `Modules\Treasury\Http\Controllers\CashRegisterController@close`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Treasury\Http\Requests\CloseCashRegisterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `closing_date`: `['required', 'date_format:Y-m-d', 'before_or_equal:today']`
    - `counted_balance`: `['required', 'numeric', 'min:0', 'max:9999999999999', 'decimal:0,2']`
    - `notes`: `['nullable', 'string', 'max:1000']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Treasury\Http\Resources\CashClosingResource`
  - `id`: `$this->id`
  - `cash_register_id`: `$this->cash_register_id`
  - `closing_date`: `$this->closing_date->toDateString()`
  - `opening_balance`: `(string) $this->opening_balance`
  - `total_in`: `(string) $this->total_in`
  - `total_out`: `(string) $this->total_out`
  - `expected_balance`: `(string) $this->expected_balance`
  - `counted_balance`: `(string) $this->counted_balance`
  - `difference`: `(string) $this->difference`
  - `difference_journal_entry_id`: `$this->difference_journal_entry_id`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->cash->close()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/treasury/cash-registers/{id}/closings`

- **Route Name**: `treasury.cash-registers.closings`
- **Action**: `Modules\Treasury\Http\Controllers\CashRegisterController@closings`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Treasury\Http\Resources\CashClosingResource`
  - `id`: `$this->id`
  - `cash_register_id`: `$this->cash_register_id`
  - `closing_date`: `$this->closing_date->toDateString()`
  - `opening_balance`: `(string) $this->opening_balance`
  - `total_in`: `(string) $this->total_in`
  - `total_out`: `(string) $this->total_out`
  - `expected_balance`: `(string) $this->expected_balance`
  - `counted_balance`: `(string) $this->counted_balance`
  - `difference`: `(string) $this->difference`
  - `difference_journal_entry_id`: `$this->difference_journal_entry_id`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/treasury/cash-registers/{id}/movements`

- **Route Name**: `treasury.cash-registers.movements.index`
- **Action**: `Modules\Treasury\Http\Controllers\CashRegisterController@movements`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Treasury\Http\Resources\CashMovementResource`
  - `id`: `$this->id`
  - `cash_register_id`: `$this->cash_register_id`
  - `movement_date`: `$this->movement_date->toDateString()`
  - `direction`: `$this->direction`
  - `payment_method`: `$this->payment_method`
  - `amount`: `(string) $this->amount`
  - `counter_account_id`: `$this->counter_account_id`
  - `description`: `$this->description`
  - `reference`: `$this->reference`
  - `journal_entry_id`: `$this->journal_entry_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/treasury/cash-registers/{id}/movements`

- **Route Name**: `treasury.cash-registers.movements.store`
- **Action**: `Modules\Treasury\Http\Controllers\CashRegisterController@storeMovement`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Treasury\Http\Requests\StoreCashMovementRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `movement_date`: `['required', 'date_format:Y-m-d', 'before_or_equal:today']`
    - `direction`: `['required', Rule::in([CashMovement::In, CashMovement::Out])]`
    - `payment_method`: `['nullable', Rule::in(['cash', 'cheque'])]`
    - `amount`: `['required', 'numeric', 'gt:0', 'max:9999999999999', 'decimal:0,2']`
    - `counter_account_id`: `['required', 'uuid', $this->tenantOwns('chart_of_accounts')]`
    - `description`: `['required', 'string', 'max:255']`
    - `reference`: `['nullable', 'string', 'max:100']`
    - `idempotency_key`: `['required', 'string', 'max:100']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Treasury\Http\Resources\CashMovementResource`
  - `id`: `$this->id`
  - `cash_register_id`: `$this->cash_register_id`
  - `movement_date`: `$this->movement_date->toDateString()`
  - `direction`: `$this->direction`
  - `payment_method`: `$this->payment_method`
  - `amount`: `(string) $this->amount`
  - `counter_account_id`: `$this->counter_account_id`
  - `description`: `$this->description`
  - `reference`: `$this->reference`
  - `journal_entry_id`: `$this->journal_entry_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->cash->recordMovement()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/treasury/collections`

- **Route Name**: `collections.index`
- **Action**: `Modules\Treasury\Http\Controllers\ReceivableCollectionController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `status`
  - `customer_id`
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Treasury\Http\Resources\ReceivableCollectionResource`
  - `id`: `$this->id`
  - `customer_id`: `$this->customer_id`
  - `invoice_id`: `$this->invoice_id`
  - `expected_amount`: `(float) $this->expected_amount`
  - `collected_amount`: `(float) $this->collected_amount`
  - `due_date`: `$this->due_date?->toDateString()`
  - `collection_date`: `$this->collection_date?->toDateString()`
  - `payment_method`: `$this->payment_method`
  - `status`: `$this->status`
  - `aging_bucket`: `$this->aging_bucket`
  - `dunning_level`: `(int) $this->dunning_level`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->has('status'))`
  - Branch: `if ($request->has('customer_id'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/treasury/collections/aging`

- **Route Name**: `-`
- **Action**: `Modules\Treasury\Http\Controllers\ReceivableCollectionController@aging`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `company_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json($aging)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->collectionService->getCustomerAging()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/treasury/collections/dunning-readiness`

- **Route Name**: `-`
- **Action**: `Modules\Treasury\Http\Controllers\ReceivableCollectionController@evaluateDunning`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Treasury\Http\Resources\ReceivableCollectionResource`
  - `id`: `$this->id`
  - `customer_id`: `$this->customer_id`
  - `invoice_id`: `$this->invoice_id`
  - `expected_amount`: `(float) $this->expected_amount`
  - `collected_amount`: `(float) $this->collected_amount`
  - `due_date`: `$this->due_date?->toDateString()`
  - `collection_date`: `$this->collection_date?->toDateString()`
  - `payment_method`: `$this->payment_method`
  - `status`: `$this->status`
  - `aging_bucket`: `$this->aging_bucket`
  - `dunning_level`: `(int) $this->dunning_level`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->collectionService->evaluateDunningReadiness()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/treasury/collections/{id}/record`

- **Route Name**: `-`
- **Action**: `Modules\Treasury\Http\Controllers\ReceivableCollectionController@recordCollection`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `collection_date` (default: `now(`)
  - `amount`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `amount`: `['required', 'numeric', 'gt:0']`
  - `collection_date`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Treasury\Http\Resources\ReceivableCollectionResource`
  - `id`: `$this->id`
  - `customer_id`: `$this->customer_id`
  - `invoice_id`: `$this->invoice_id`
  - `expected_amount`: `(float) $this->expected_amount`
  - `collected_amount`: `(float) $this->collected_amount`
  - `due_date`: `$this->due_date?->toDateString()`
  - `collection_date`: `$this->collection_date?->toDateString()`
  - `payment_method`: `$this->payment_method`
  - `status`: `$this->status`
  - `aging_bucket`: `$this->aging_bucket`
  - `dunning_level`: `(int) $this->dunning_level`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->collectionService->recordCollectionReceived()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/treasury/csv-profiles`

- **Route Name**: `treasury.csv-profiles.index`
- **Action**: `Modules\Treasury\Http\Controllers\StatementImportController@profiles`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(StatementCsvProfile::query()->orderBy('name')->get()->map(fn(StatementCsvProfile $profile): array => $this->presentProfile($profile))->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/treasury/csv-profiles`

- **Route Name**: `treasury.csv-profiles.store`
- **Action**: `Modules\Treasury\Http\Controllers\StatementImportController@storeProfile`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Treasury\Http\Requests\StoreCsvProfileRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `['required', 'string', 'max:120', Rule::unique('statement_csv_profiles', 'name')->where('tenant_id', (string) app(TenantContext::class)->getTenantId())->whereNull('deleted_at')]`
    - `account_iban`: `['nullable', 'string', 'max:34']`
    - `currency`: `['required', 'string', 'size:3']`
    - `delimiter`: `['required', 'string', 'size:1']`
    - `has_header`: `['required', 'boolean']`
    - `date_format`: `['required', 'string', 'max:30']`
    - `decimal_separator`: `['required', 'string', 'size:1']`
    - `thousands_separator`: `['nullable', 'string', 'max:1']`
    - `columns`: `['required', 'array']`
    - `columns.booking_date`: `['required']`
    - `columns.*`: `['nullable']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `successResponse($this->presentProfile($profile), __('treasury_flows.messages.csv_profile_saved'), Response::HTTP_CREATED)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/treasury/csv-profiles/{id}`

- **Route Name**: `treasury.csv-profiles.destroy`
- **Action**: `Modules\Treasury\Http\Controllers\StatementImportController@destroyProfile`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, __('treasury_flows.messages.csv_profile_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/treasury/f24/deadlines`

- **Route Name**: `treasury.f24.deadlines`
- **Action**: `Modules\Treasury\Http\Controllers\F24CalendarController@deadlines`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Treasury\Http\Requests\F24DeadlinesRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `year`: `['nullable', 'integer', 'min:2000', 'max:2100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($deadlines, __('f24_deadlines.messages.listed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->calendar->forYear()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/treasury/f24/delegations`

- **Route Name**: `treasury.f24.index`
- **Action**: `Modules\Treasury\Http\Controllers\F24DelegationController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `status`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Treasury\Http\Resources\F24DelegationResource`
  - `id`: `$this->id`
  - `bank_account_id`: `$this->bank_account_id`
  - `taxpayer_fiscal_code`: `$this->taxpayer_fiscal_code`
  - `taxpayer_name`: `$this->taxpayer_name`
  - `taxpayer_first_name`: `$this->taxpayer_first_name`
  - `taxpayer_birth_date`: `$this->taxpayer_birth_date?->toDateString()`
  - `taxpayer_birth_place`: `$this->taxpayer_birth_place`
  - `taxpayer_birth_province`: `$this->taxpayer_birth_province`
  - `taxpayer_gender`: `$this->taxpayer_gender`
  - `payment_date`: `$this->payment_date->toDateString()`
  - `status`: `$this->status`
  - `total_debit`: `(string) $this->total_debit`
  - `total_credit`: `(string) $this->total_credit`
  - `total_payable`: `(string) $this->total_payable`
  - `file_name`: `$this->file_name`
  - `file_hash`: `$this->file_hash`
  - `validated_at`: `$this->validated_at?->toIso8601String()`
  - `generated_at`: `$this->generated_at?->toIso8601String()`
  - `has_compliance_visto`: `(bool) $this->has_compliance_visto`
  - `export_format`: `$this->export_format`
  - `entratel_file_name`: `$this->entratel_file_name`
  - `entratel_hash`: `$this->entratel_hash`
  - `exported_at`: `$this->exported_at?->toIso8601String()`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `submission_reference`: `$this->submission_reference`
  - `settled_at`: `$this->settled_at?->toIso8601String()`
  - `rejected_at`: `$this->rejected_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `quietanza_date`: `$this->quietanza_date?->toDateString()`
  - `quietanza_protocol`: `$this->quietanza_protocol`
  - `quietanza_bank_reference`: `$this->quietanza_bank_reference`
  - `quietanza_file_name`: `$this->quietanza_file_name`
  - `settlement_journal_id`: `$this->settlement_journal_id`
  - `compensation_journal_id`: `$this->compensation_journal_id`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn($line): array => ['id' => $line->id, 'section' => $line->section, 'tax_code' => $line->tax_code, 'institution_code' => $line->institution_code, 'reference_number' => $line->reference_number, 'installment' => $line->installment, 'reference_period' => $line->reference_period, 'reference_year' => $line->reference_year, 'debit_amount' => (string) $line->debit_amount, 'credit_amount' => (string) $line->credit_amount, 'reference_period_to' => $line->reference_period_to, 'line_kind' => $line->line_kind, 'source_type' => $line->source_type, 'source_id' => $line->source_id, 'imu_flags' => $line->imu_flags, 'description' => $line->description])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->delegations->list()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/treasury/f24/delegations`

- **Route Name**: `treasury.f24.store`
- **Action**: `Modules\Treasury\Http\Controllers\F24DelegationController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Treasury\Http\Requests\F24DelegationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `bank_account_id`: `['nullable', 'uuid']`
    - `has_compliance_visto`: `['nullable', 'boolean']`
    - `taxpayer_fiscal_code`: `['required', 'string', 'min:11', 'max:16']`
    - `taxpayer_name`: `['required', 'string', 'max:60']`
    - `taxpayer_first_name`: `['nullable', 'string', 'max:60']`
    - `taxpayer_birth_date`: `['nullable', 'date']`
    - `taxpayer_birth_place`: `['nullable', 'string', 'max:40']`
    - `taxpayer_birth_province`: `['nullable', 'string', 'size:2']`
    - `taxpayer_gender`: `['nullable', 'string', Rule::in(['M', 'F', 'm', 'f'])]`
    - `payment_date`: `['required', 'date']`
    - `lines`: `['required', 'array', 'min:1', 'max:200']`
    - `lines.*.section`: `['required', 'string', Rule::in(F24DelegationLine::SECTIONS)]`
    - `lines.*.tax_code`: `['required', 'string', 'max:12']`
    - `lines.*.institution_code`: `['nullable', 'string', 'max:20']`
    - `lines.*.reference_number`: `['nullable', 'string', 'max:20']`
    - `lines.*.installment`: `['nullable', 'string', 'max:8']`
    - `lines.*.reference_period`: `['nullable', 'string', 'max:8']`
    - `lines.*.reference_year`: `['nullable', 'string', 'max:4']`
    - `lines.*.debit_amount`: `['nullable', 'numeric', 'min:0']`
    - `lines.*.credit_amount`: `['nullable', 'numeric', 'min:0']`
    - `lines.*.reference_period_to`: `['nullable', 'string', 'max:8']`
    - `lines.*.line_kind`: `['nullable', 'string', Rule::in(F24DelegationLine::KINDS)]`
    - `lines.*.source_type`: `['nullable', 'string', Rule::in(['vat_settlement', 'withholding_settlement', 'payroll_period'])]`
    - `lines.*.source_id`: `['nullable', 'uuid']`
    - `lines.*.description`: `['nullable', 'string', 'max:255']`
    - `lines.*.imu_flags`: `['nullable', 'array']`
    - `lines.*.imu_flags.ravvedimento`: `['nullable', 'boolean']`
    - `lines.*.imu_flags.changed_properties`: `['nullable', 'boolean']`
    - `lines.*.imu_flags.advance`: `['nullable', 'boolean']`
    - `lines.*.imu_flags.balance`: `['nullable', 'boolean']`
    - `lines.*.imu_flags.properties_count`: `['nullable', 'integer', 'min:0', 'max:999']`
    - `lines.*.imu_flags.deduction`: `['nullable', 'numeric', 'min:0']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Treasury\Http\Resources\F24DelegationResource`
  - `id`: `$this->id`
  - `bank_account_id`: `$this->bank_account_id`
  - `taxpayer_fiscal_code`: `$this->taxpayer_fiscal_code`
  - `taxpayer_name`: `$this->taxpayer_name`
  - `taxpayer_first_name`: `$this->taxpayer_first_name`
  - `taxpayer_birth_date`: `$this->taxpayer_birth_date?->toDateString()`
  - `taxpayer_birth_place`: `$this->taxpayer_birth_place`
  - `taxpayer_birth_province`: `$this->taxpayer_birth_province`
  - `taxpayer_gender`: `$this->taxpayer_gender`
  - `payment_date`: `$this->payment_date->toDateString()`
  - `status`: `$this->status`
  - `total_debit`: `(string) $this->total_debit`
  - `total_credit`: `(string) $this->total_credit`
  - `total_payable`: `(string) $this->total_payable`
  - `file_name`: `$this->file_name`
  - `file_hash`: `$this->file_hash`
  - `validated_at`: `$this->validated_at?->toIso8601String()`
  - `generated_at`: `$this->generated_at?->toIso8601String()`
  - `has_compliance_visto`: `(bool) $this->has_compliance_visto`
  - `export_format`: `$this->export_format`
  - `entratel_file_name`: `$this->entratel_file_name`
  - `entratel_hash`: `$this->entratel_hash`
  - `exported_at`: `$this->exported_at?->toIso8601String()`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `submission_reference`: `$this->submission_reference`
  - `settled_at`: `$this->settled_at?->toIso8601String()`
  - `rejected_at`: `$this->rejected_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `quietanza_date`: `$this->quietanza_date?->toDateString()`
  - `quietanza_protocol`: `$this->quietanza_protocol`
  - `quietanza_bank_reference`: `$this->quietanza_bank_reference`
  - `quietanza_file_name`: `$this->quietanza_file_name`
  - `settlement_journal_id`: `$this->settlement_journal_id`
  - `compensation_journal_id`: `$this->compensation_journal_id`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn($line): array => ['id' => $line->id, 'section' => $line->section, 'tax_code' => $line->tax_code, 'institution_code' => $line->institution_code, 'reference_number' => $line->reference_number, 'installment' => $line->installment, 'reference_period' => $line->reference_period, 'reference_year' => $line->reference_year, 'debit_amount' => (string) $line->debit_amount, 'credit_amount' => (string) $line->credit_amount, 'reference_period_to' => $line->reference_period_to, 'line_kind' => $line->line_kind, 'source_type' => $line->source_type, 'source_id' => $line->source_id, 'imu_flags' => $line->imu_flags, 'description' => $line->description])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->delegations->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/treasury/f24/delegations/{id}`

- **Route Name**: `treasury.f24.show`
- **Action**: `Modules\Treasury\Http\Controllers\F24DelegationController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Treasury\Http\Resources\F24DelegationResource`
  - `id`: `$this->id`
  - `bank_account_id`: `$this->bank_account_id`
  - `taxpayer_fiscal_code`: `$this->taxpayer_fiscal_code`
  - `taxpayer_name`: `$this->taxpayer_name`
  - `taxpayer_first_name`: `$this->taxpayer_first_name`
  - `taxpayer_birth_date`: `$this->taxpayer_birth_date?->toDateString()`
  - `taxpayer_birth_place`: `$this->taxpayer_birth_place`
  - `taxpayer_birth_province`: `$this->taxpayer_birth_province`
  - `taxpayer_gender`: `$this->taxpayer_gender`
  - `payment_date`: `$this->payment_date->toDateString()`
  - `status`: `$this->status`
  - `total_debit`: `(string) $this->total_debit`
  - `total_credit`: `(string) $this->total_credit`
  - `total_payable`: `(string) $this->total_payable`
  - `file_name`: `$this->file_name`
  - `file_hash`: `$this->file_hash`
  - `validated_at`: `$this->validated_at?->toIso8601String()`
  - `generated_at`: `$this->generated_at?->toIso8601String()`
  - `has_compliance_visto`: `(bool) $this->has_compliance_visto`
  - `export_format`: `$this->export_format`
  - `entratel_file_name`: `$this->entratel_file_name`
  - `entratel_hash`: `$this->entratel_hash`
  - `exported_at`: `$this->exported_at?->toIso8601String()`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `submission_reference`: `$this->submission_reference`
  - `settled_at`: `$this->settled_at?->toIso8601String()`
  - `rejected_at`: `$this->rejected_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `quietanza_date`: `$this->quietanza_date?->toDateString()`
  - `quietanza_protocol`: `$this->quietanza_protocol`
  - `quietanza_bank_reference`: `$this->quietanza_bank_reference`
  - `quietanza_file_name`: `$this->quietanza_file_name`
  - `settlement_journal_id`: `$this->settlement_journal_id`
  - `compensation_journal_id`: `$this->compensation_journal_id`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn($line): array => ['id' => $line->id, 'section' => $line->section, 'tax_code' => $line->tax_code, 'institution_code' => $line->institution_code, 'reference_number' => $line->reference_number, 'installment' => $line->installment, 'reference_period' => $line->reference_period, 'reference_year' => $line->reference_year, 'debit_amount' => (string) $line->debit_amount, 'credit_amount' => (string) $line->credit_amount, 'reference_period_to' => $line->reference_period_to, 'line_kind' => $line->line_kind, 'source_type' => $line->source_type, 'source_id' => $line->source_id, 'imu_flags' => $line->imu_flags, 'description' => $line->description])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'lines'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/treasury/f24/delegations/{id}`

- **Route Name**: `treasury.f24.update`
- **Action**: `Modules\Treasury\Http\Controllers\F24DelegationController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Treasury\Http\Requests\F24DelegationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `bank_account_id`: `['nullable', 'uuid']`
    - `has_compliance_visto`: `['nullable', 'boolean']`
    - `taxpayer_fiscal_code`: `['required', 'string', 'min:11', 'max:16']`
    - `taxpayer_name`: `['required', 'string', 'max:60']`
    - `taxpayer_first_name`: `['nullable', 'string', 'max:60']`
    - `taxpayer_birth_date`: `['nullable', 'date']`
    - `taxpayer_birth_place`: `['nullable', 'string', 'max:40']`
    - `taxpayer_birth_province`: `['nullable', 'string', 'size:2']`
    - `taxpayer_gender`: `['nullable', 'string', Rule::in(['M', 'F', 'm', 'f'])]`
    - `payment_date`: `['required', 'date']`
    - `lines`: `['required', 'array', 'min:1', 'max:200']`
    - `lines.*.section`: `['required', 'string', Rule::in(F24DelegationLine::SECTIONS)]`
    - `lines.*.tax_code`: `['required', 'string', 'max:12']`
    - `lines.*.institution_code`: `['nullable', 'string', 'max:20']`
    - `lines.*.reference_number`: `['nullable', 'string', 'max:20']`
    - `lines.*.installment`: `['nullable', 'string', 'max:8']`
    - `lines.*.reference_period`: `['nullable', 'string', 'max:8']`
    - `lines.*.reference_year`: `['nullable', 'string', 'max:4']`
    - `lines.*.debit_amount`: `['nullable', 'numeric', 'min:0']`
    - `lines.*.credit_amount`: `['nullable', 'numeric', 'min:0']`
    - `lines.*.reference_period_to`: `['nullable', 'string', 'max:8']`
    - `lines.*.line_kind`: `['nullable', 'string', Rule::in(F24DelegationLine::KINDS)]`
    - `lines.*.source_type`: `['nullable', 'string', Rule::in(['vat_settlement', 'withholding_settlement', 'payroll_period'])]`
    - `lines.*.source_id`: `['nullable', 'uuid']`
    - `lines.*.description`: `['nullable', 'string', 'max:255']`
    - `lines.*.imu_flags`: `['nullable', 'array']`
    - `lines.*.imu_flags.ravvedimento`: `['nullable', 'boolean']`
    - `lines.*.imu_flags.changed_properties`: `['nullable', 'boolean']`
    - `lines.*.imu_flags.advance`: `['nullable', 'boolean']`
    - `lines.*.imu_flags.balance`: `['nullable', 'boolean']`
    - `lines.*.imu_flags.properties_count`: `['nullable', 'integer', 'min:0', 'max:999']`
    - `lines.*.imu_flags.deduction`: `['nullable', 'numeric', 'min:0']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Treasury\Http\Resources\F24DelegationResource`
  - `id`: `$this->id`
  - `bank_account_id`: `$this->bank_account_id`
  - `taxpayer_fiscal_code`: `$this->taxpayer_fiscal_code`
  - `taxpayer_name`: `$this->taxpayer_name`
  - `taxpayer_first_name`: `$this->taxpayer_first_name`
  - `taxpayer_birth_date`: `$this->taxpayer_birth_date?->toDateString()`
  - `taxpayer_birth_place`: `$this->taxpayer_birth_place`
  - `taxpayer_birth_province`: `$this->taxpayer_birth_province`
  - `taxpayer_gender`: `$this->taxpayer_gender`
  - `payment_date`: `$this->payment_date->toDateString()`
  - `status`: `$this->status`
  - `total_debit`: `(string) $this->total_debit`
  - `total_credit`: `(string) $this->total_credit`
  - `total_payable`: `(string) $this->total_payable`
  - `file_name`: `$this->file_name`
  - `file_hash`: `$this->file_hash`
  - `validated_at`: `$this->validated_at?->toIso8601String()`
  - `generated_at`: `$this->generated_at?->toIso8601String()`
  - `has_compliance_visto`: `(bool) $this->has_compliance_visto`
  - `export_format`: `$this->export_format`
  - `entratel_file_name`: `$this->entratel_file_name`
  - `entratel_hash`: `$this->entratel_hash`
  - `exported_at`: `$this->exported_at?->toIso8601String()`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `submission_reference`: `$this->submission_reference`
  - `settled_at`: `$this->settled_at?->toIso8601String()`
  - `rejected_at`: `$this->rejected_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `quietanza_date`: `$this->quietanza_date?->toDateString()`
  - `quietanza_protocol`: `$this->quietanza_protocol`
  - `quietanza_bank_reference`: `$this->quietanza_bank_reference`
  - `quietanza_file_name`: `$this->quietanza_file_name`
  - `settlement_journal_id`: `$this->settlement_journal_id`
  - `compensation_journal_id`: `$this->compensation_journal_id`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn($line): array => ['id' => $line->id, 'section' => $line->section, 'tax_code' => $line->tax_code, 'institution_code' => $line->institution_code, 'reference_number' => $line->reference_number, 'installment' => $line->installment, 'reference_period' => $line->reference_period, 'reference_year' => $line->reference_year, 'debit_amount' => (string) $line->debit_amount, 'credit_amount' => (string) $line->credit_amount, 'reference_period_to' => $line->reference_period_to, 'line_kind' => $line->line_kind, 'source_type' => $line->source_type, 'source_id' => $line->source_id, 'imu_flags' => $line->imu_flags, 'description' => $line->description])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->delegations->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/treasury/f24/delegations/{id}`

- **Route Name**: `treasury.f24.destroy`
- **Action**: `Modules\Treasury\Http\Controllers\F24DelegationController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, __('treasury_flows.messages.f24_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->delegations->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/treasury/f24/delegations/{id}/download`

- **Route Name**: `treasury.f24.download`
- **Action**: `Modules\Treasury\Http\Controllers\F24DelegationController@download`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($content === null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/treasury/f24/delegations/{id}/export-entratel`

- **Route Name**: `treasury.f24.export-entratel`
- **Action**: `Modules\Treasury\Http\Controllers\F24FlowController@exportEntratel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Treasury\Http\Resources\F24DelegationResource`
  - `id`: `$this->id`
  - `bank_account_id`: `$this->bank_account_id`
  - `taxpayer_fiscal_code`: `$this->taxpayer_fiscal_code`
  - `taxpayer_name`: `$this->taxpayer_name`
  - `taxpayer_first_name`: `$this->taxpayer_first_name`
  - `taxpayer_birth_date`: `$this->taxpayer_birth_date?->toDateString()`
  - `taxpayer_birth_place`: `$this->taxpayer_birth_place`
  - `taxpayer_birth_province`: `$this->taxpayer_birth_province`
  - `taxpayer_gender`: `$this->taxpayer_gender`
  - `payment_date`: `$this->payment_date->toDateString()`
  - `status`: `$this->status`
  - `total_debit`: `(string) $this->total_debit`
  - `total_credit`: `(string) $this->total_credit`
  - `total_payable`: `(string) $this->total_payable`
  - `file_name`: `$this->file_name`
  - `file_hash`: `$this->file_hash`
  - `validated_at`: `$this->validated_at?->toIso8601String()`
  - `generated_at`: `$this->generated_at?->toIso8601String()`
  - `has_compliance_visto`: `(bool) $this->has_compliance_visto`
  - `export_format`: `$this->export_format`
  - `entratel_file_name`: `$this->entratel_file_name`
  - `entratel_hash`: `$this->entratel_hash`
  - `exported_at`: `$this->exported_at?->toIso8601String()`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `submission_reference`: `$this->submission_reference`
  - `settled_at`: `$this->settled_at?->toIso8601String()`
  - `rejected_at`: `$this->rejected_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `quietanza_date`: `$this->quietanza_date?->toDateString()`
  - `quietanza_protocol`: `$this->quietanza_protocol`
  - `quietanza_bank_reference`: `$this->quietanza_bank_reference`
  - `quietanza_file_name`: `$this->quietanza_file_name`
  - `settlement_journal_id`: `$this->settlement_journal_id`
  - `compensation_journal_id`: `$this->compensation_journal_id`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn($line): array => ['id' => $line->id, 'section' => $line->section, 'tax_code' => $line->tax_code, 'institution_code' => $line->institution_code, 'reference_number' => $line->reference_number, 'installment' => $line->installment, 'reference_period' => $line->reference_period, 'reference_year' => $line->reference_year, 'debit_amount' => (string) $line->debit_amount, 'credit_amount' => (string) $line->credit_amount, 'reference_period_to' => $line->reference_period_to, 'line_kind' => $line->line_kind, 'source_type' => $line->source_type, 'source_id' => $line->source_id, 'imu_flags' => $line->imu_flags, 'description' => $line->description])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->workflow->export()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/treasury/f24/delegations/{id}/generate`

- **Route Name**: `treasury.f24.generate`
- **Action**: `Modules\Treasury\Http\Controllers\F24DelegationController@generate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Treasury\Http\Resources\F24DelegationResource`
  - `id`: `$this->id`
  - `bank_account_id`: `$this->bank_account_id`
  - `taxpayer_fiscal_code`: `$this->taxpayer_fiscal_code`
  - `taxpayer_name`: `$this->taxpayer_name`
  - `taxpayer_first_name`: `$this->taxpayer_first_name`
  - `taxpayer_birth_date`: `$this->taxpayer_birth_date?->toDateString()`
  - `taxpayer_birth_place`: `$this->taxpayer_birth_place`
  - `taxpayer_birth_province`: `$this->taxpayer_birth_province`
  - `taxpayer_gender`: `$this->taxpayer_gender`
  - `payment_date`: `$this->payment_date->toDateString()`
  - `status`: `$this->status`
  - `total_debit`: `(string) $this->total_debit`
  - `total_credit`: `(string) $this->total_credit`
  - `total_payable`: `(string) $this->total_payable`
  - `file_name`: `$this->file_name`
  - `file_hash`: `$this->file_hash`
  - `validated_at`: `$this->validated_at?->toIso8601String()`
  - `generated_at`: `$this->generated_at?->toIso8601String()`
  - `has_compliance_visto`: `(bool) $this->has_compliance_visto`
  - `export_format`: `$this->export_format`
  - `entratel_file_name`: `$this->entratel_file_name`
  - `entratel_hash`: `$this->entratel_hash`
  - `exported_at`: `$this->exported_at?->toIso8601String()`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `submission_reference`: `$this->submission_reference`
  - `settled_at`: `$this->settled_at?->toIso8601String()`
  - `rejected_at`: `$this->rejected_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `quietanza_date`: `$this->quietanza_date?->toDateString()`
  - `quietanza_protocol`: `$this->quietanza_protocol`
  - `quietanza_bank_reference`: `$this->quietanza_bank_reference`
  - `quietanza_file_name`: `$this->quietanza_file_name`
  - `settlement_journal_id`: `$this->settlement_journal_id`
  - `compensation_journal_id`: `$this->compensation_journal_id`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn($line): array => ['id' => $line->id, 'section' => $line->section, 'tax_code' => $line->tax_code, 'institution_code' => $line->institution_code, 'reference_number' => $line->reference_number, 'installment' => $line->installment, 'reference_period' => $line->reference_period, 'reference_year' => $line->reference_year, 'debit_amount' => (string) $line->debit_amount, 'credit_amount' => (string) $line->credit_amount, 'reference_period_to' => $line->reference_period_to, 'line_kind' => $line->line_kind, 'source_type' => $line->source_type, 'source_id' => $line->source_id, 'imu_flags' => $line->imu_flags, 'description' => $line->description])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->delegations->generate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/treasury/f24/delegations/{id}/mark-paid`

- **Route Name**: `treasury.f24.mark-paid`
- **Action**: `Modules\Treasury\Http\Controllers\F24DelegationController@markPaid`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Treasury\Http\Resources\F24DelegationResource`
  - `id`: `$this->id`
  - `bank_account_id`: `$this->bank_account_id`
  - `taxpayer_fiscal_code`: `$this->taxpayer_fiscal_code`
  - `taxpayer_name`: `$this->taxpayer_name`
  - `taxpayer_first_name`: `$this->taxpayer_first_name`
  - `taxpayer_birth_date`: `$this->taxpayer_birth_date?->toDateString()`
  - `taxpayer_birth_place`: `$this->taxpayer_birth_place`
  - `taxpayer_birth_province`: `$this->taxpayer_birth_province`
  - `taxpayer_gender`: `$this->taxpayer_gender`
  - `payment_date`: `$this->payment_date->toDateString()`
  - `status`: `$this->status`
  - `total_debit`: `(string) $this->total_debit`
  - `total_credit`: `(string) $this->total_credit`
  - `total_payable`: `(string) $this->total_payable`
  - `file_name`: `$this->file_name`
  - `file_hash`: `$this->file_hash`
  - `validated_at`: `$this->validated_at?->toIso8601String()`
  - `generated_at`: `$this->generated_at?->toIso8601String()`
  - `has_compliance_visto`: `(bool) $this->has_compliance_visto`
  - `export_format`: `$this->export_format`
  - `entratel_file_name`: `$this->entratel_file_name`
  - `entratel_hash`: `$this->entratel_hash`
  - `exported_at`: `$this->exported_at?->toIso8601String()`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `submission_reference`: `$this->submission_reference`
  - `settled_at`: `$this->settled_at?->toIso8601String()`
  - `rejected_at`: `$this->rejected_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `quietanza_date`: `$this->quietanza_date?->toDateString()`
  - `quietanza_protocol`: `$this->quietanza_protocol`
  - `quietanza_bank_reference`: `$this->quietanza_bank_reference`
  - `quietanza_file_name`: `$this->quietanza_file_name`
  - `settlement_journal_id`: `$this->settlement_journal_id`
  - `compensation_journal_id`: `$this->compensation_journal_id`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn($line): array => ['id' => $line->id, 'section' => $line->section, 'tax_code' => $line->tax_code, 'institution_code' => $line->institution_code, 'reference_number' => $line->reference_number, 'installment' => $line->installment, 'reference_period' => $line->reference_period, 'reference_year' => $line->reference_year, 'debit_amount' => (string) $line->debit_amount, 'credit_amount' => (string) $line->credit_amount, 'reference_period_to' => $line->reference_period_to, 'line_kind' => $line->line_kind, 'source_type' => $line->source_type, 'source_id' => $line->source_id, 'imu_flags' => $line->imu_flags, 'description' => $line->description])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->delegations->markPaid()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/treasury/f24/delegations/{id}/pdf`

- **Route Name**: `treasury.f24.pdf`
- **Action**: `Modules\Treasury\Http\Controllers\F24CalendarController@summaryPdf`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->summaries->render()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/treasury/f24/delegations/{id}/quietanza`

- **Route Name**: `treasury.f24.quietanza`
- **Action**: `Modules\Treasury\Http\Controllers\F24FlowController@quietanza`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Treasury\Http\Requests\F24QuietanzaRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `quietanza_date`: `['required', 'date', 'before_or_equal:today']`
    - `quietanza_protocol`: `['required', 'string', 'max:40']`
    - `quietanza_bank_reference`: `['nullable', 'string', 'max:60']`
    - `receipt`: `['nullable', 'file', 'mimes:pdf,xml', 'max:10240']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Treasury\Http\Resources\F24DelegationResource`
  - `id`: `$this->id`
  - `bank_account_id`: `$this->bank_account_id`
  - `taxpayer_fiscal_code`: `$this->taxpayer_fiscal_code`
  - `taxpayer_name`: `$this->taxpayer_name`
  - `taxpayer_first_name`: `$this->taxpayer_first_name`
  - `taxpayer_birth_date`: `$this->taxpayer_birth_date?->toDateString()`
  - `taxpayer_birth_place`: `$this->taxpayer_birth_place`
  - `taxpayer_birth_province`: `$this->taxpayer_birth_province`
  - `taxpayer_gender`: `$this->taxpayer_gender`
  - `payment_date`: `$this->payment_date->toDateString()`
  - `status`: `$this->status`
  - `total_debit`: `(string) $this->total_debit`
  - `total_credit`: `(string) $this->total_credit`
  - `total_payable`: `(string) $this->total_payable`
  - `file_name`: `$this->file_name`
  - `file_hash`: `$this->file_hash`
  - `validated_at`: `$this->validated_at?->toIso8601String()`
  - `generated_at`: `$this->generated_at?->toIso8601String()`
  - `has_compliance_visto`: `(bool) $this->has_compliance_visto`
  - `export_format`: `$this->export_format`
  - `entratel_file_name`: `$this->entratel_file_name`
  - `entratel_hash`: `$this->entratel_hash`
  - `exported_at`: `$this->exported_at?->toIso8601String()`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `submission_reference`: `$this->submission_reference`
  - `settled_at`: `$this->settled_at?->toIso8601String()`
  - `rejected_at`: `$this->rejected_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `quietanza_date`: `$this->quietanza_date?->toDateString()`
  - `quietanza_protocol`: `$this->quietanza_protocol`
  - `quietanza_bank_reference`: `$this->quietanza_bank_reference`
  - `quietanza_file_name`: `$this->quietanza_file_name`
  - `settlement_journal_id`: `$this->settlement_journal_id`
  - `compensation_journal_id`: `$this->compensation_journal_id`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn($line): array => ['id' => $line->id, 'section' => $line->section, 'tax_code' => $line->tax_code, 'institution_code' => $line->institution_code, 'reference_number' => $line->reference_number, 'installment' => $line->installment, 'reference_period' => $line->reference_period, 'reference_year' => $line->reference_year, 'debit_amount' => (string) $line->debit_amount, 'credit_amount' => (string) $line->credit_amount, 'reference_period_to' => $line->reference_period_to, 'line_kind' => $line->line_kind, 'source_type' => $line->source_type, 'source_id' => $line->source_id, 'imu_flags' => $line->imu_flags, 'description' => $line->description])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->workflow->registerQuietanza()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/treasury/f24/delegations/{id}/quietanza/download`

- **Route Name**: `treasury.f24.quietanza.download`
- **Action**: `Modules\Treasury\Http\Controllers\F24FlowController@downloadQuietanza`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->workflow->receiptPath()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($path === null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/treasury/f24/delegations/{id}/reject`

- **Route Name**: `treasury.f24.reject`
- **Action**: `Modules\Treasury\Http\Controllers\F24FlowController@reject`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Treasury\Http\Requests\F24RejectRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['required', 'string', 'max:500']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Treasury\Http\Resources\F24DelegationResource`
  - `id`: `$this->id`
  - `bank_account_id`: `$this->bank_account_id`
  - `taxpayer_fiscal_code`: `$this->taxpayer_fiscal_code`
  - `taxpayer_name`: `$this->taxpayer_name`
  - `taxpayer_first_name`: `$this->taxpayer_first_name`
  - `taxpayer_birth_date`: `$this->taxpayer_birth_date?->toDateString()`
  - `taxpayer_birth_place`: `$this->taxpayer_birth_place`
  - `taxpayer_birth_province`: `$this->taxpayer_birth_province`
  - `taxpayer_gender`: `$this->taxpayer_gender`
  - `payment_date`: `$this->payment_date->toDateString()`
  - `status`: `$this->status`
  - `total_debit`: `(string) $this->total_debit`
  - `total_credit`: `(string) $this->total_credit`
  - `total_payable`: `(string) $this->total_payable`
  - `file_name`: `$this->file_name`
  - `file_hash`: `$this->file_hash`
  - `validated_at`: `$this->validated_at?->toIso8601String()`
  - `generated_at`: `$this->generated_at?->toIso8601String()`
  - `has_compliance_visto`: `(bool) $this->has_compliance_visto`
  - `export_format`: `$this->export_format`
  - `entratel_file_name`: `$this->entratel_file_name`
  - `entratel_hash`: `$this->entratel_hash`
  - `exported_at`: `$this->exported_at?->toIso8601String()`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `submission_reference`: `$this->submission_reference`
  - `settled_at`: `$this->settled_at?->toIso8601String()`
  - `rejected_at`: `$this->rejected_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `quietanza_date`: `$this->quietanza_date?->toDateString()`
  - `quietanza_protocol`: `$this->quietanza_protocol`
  - `quietanza_bank_reference`: `$this->quietanza_bank_reference`
  - `quietanza_file_name`: `$this->quietanza_file_name`
  - `settlement_journal_id`: `$this->settlement_journal_id`
  - `compensation_journal_id`: `$this->compensation_journal_id`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn($line): array => ['id' => $line->id, 'section' => $line->section, 'tax_code' => $line->tax_code, 'institution_code' => $line->institution_code, 'reference_number' => $line->reference_number, 'installment' => $line->installment, 'reference_period' => $line->reference_period, 'reference_year' => $line->reference_year, 'debit_amount' => (string) $line->debit_amount, 'credit_amount' => (string) $line->credit_amount, 'reference_period_to' => $line->reference_period_to, 'line_kind' => $line->line_kind, 'source_type' => $line->source_type, 'source_id' => $line->source_id, 'imu_flags' => $line->imu_flags, 'description' => $line->description])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->workflow->reject()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/treasury/f24/delegations/{id}/reopen`

- **Route Name**: `treasury.f24.reopen`
- **Action**: `Modules\Treasury\Http\Controllers\F24FlowController@reopen`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Treasury\Http\Resources\F24DelegationResource`
  - `id`: `$this->id`
  - `bank_account_id`: `$this->bank_account_id`
  - `taxpayer_fiscal_code`: `$this->taxpayer_fiscal_code`
  - `taxpayer_name`: `$this->taxpayer_name`
  - `taxpayer_first_name`: `$this->taxpayer_first_name`
  - `taxpayer_birth_date`: `$this->taxpayer_birth_date?->toDateString()`
  - `taxpayer_birth_place`: `$this->taxpayer_birth_place`
  - `taxpayer_birth_province`: `$this->taxpayer_birth_province`
  - `taxpayer_gender`: `$this->taxpayer_gender`
  - `payment_date`: `$this->payment_date->toDateString()`
  - `status`: `$this->status`
  - `total_debit`: `(string) $this->total_debit`
  - `total_credit`: `(string) $this->total_credit`
  - `total_payable`: `(string) $this->total_payable`
  - `file_name`: `$this->file_name`
  - `file_hash`: `$this->file_hash`
  - `validated_at`: `$this->validated_at?->toIso8601String()`
  - `generated_at`: `$this->generated_at?->toIso8601String()`
  - `has_compliance_visto`: `(bool) $this->has_compliance_visto`
  - `export_format`: `$this->export_format`
  - `entratel_file_name`: `$this->entratel_file_name`
  - `entratel_hash`: `$this->entratel_hash`
  - `exported_at`: `$this->exported_at?->toIso8601String()`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `submission_reference`: `$this->submission_reference`
  - `settled_at`: `$this->settled_at?->toIso8601String()`
  - `rejected_at`: `$this->rejected_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `quietanza_date`: `$this->quietanza_date?->toDateString()`
  - `quietanza_protocol`: `$this->quietanza_protocol`
  - `quietanza_bank_reference`: `$this->quietanza_bank_reference`
  - `quietanza_file_name`: `$this->quietanza_file_name`
  - `settlement_journal_id`: `$this->settlement_journal_id`
  - `compensation_journal_id`: `$this->compensation_journal_id`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn($line): array => ['id' => $line->id, 'section' => $line->section, 'tax_code' => $line->tax_code, 'institution_code' => $line->institution_code, 'reference_number' => $line->reference_number, 'installment' => $line->installment, 'reference_period' => $line->reference_period, 'reference_year' => $line->reference_year, 'debit_amount' => (string) $line->debit_amount, 'credit_amount' => (string) $line->credit_amount, 'reference_period_to' => $line->reference_period_to, 'line_kind' => $line->line_kind, 'source_type' => $line->source_type, 'source_id' => $line->source_id, 'imu_flags' => $line->imu_flags, 'description' => $line->description])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->workflow->reopen()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/treasury/f24/delegations/{id}/submit`

- **Route Name**: `treasury.f24.submit`
- **Action**: `Modules\Treasury\Http\Controllers\F24FlowController@submit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Treasury\Http\Requests\F24SubmitRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reference`: `['nullable', 'string', 'max:60']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Treasury\Http\Resources\F24DelegationResource`
  - `id`: `$this->id`
  - `bank_account_id`: `$this->bank_account_id`
  - `taxpayer_fiscal_code`: `$this->taxpayer_fiscal_code`
  - `taxpayer_name`: `$this->taxpayer_name`
  - `taxpayer_first_name`: `$this->taxpayer_first_name`
  - `taxpayer_birth_date`: `$this->taxpayer_birth_date?->toDateString()`
  - `taxpayer_birth_place`: `$this->taxpayer_birth_place`
  - `taxpayer_birth_province`: `$this->taxpayer_birth_province`
  - `taxpayer_gender`: `$this->taxpayer_gender`
  - `payment_date`: `$this->payment_date->toDateString()`
  - `status`: `$this->status`
  - `total_debit`: `(string) $this->total_debit`
  - `total_credit`: `(string) $this->total_credit`
  - `total_payable`: `(string) $this->total_payable`
  - `file_name`: `$this->file_name`
  - `file_hash`: `$this->file_hash`
  - `validated_at`: `$this->validated_at?->toIso8601String()`
  - `generated_at`: `$this->generated_at?->toIso8601String()`
  - `has_compliance_visto`: `(bool) $this->has_compliance_visto`
  - `export_format`: `$this->export_format`
  - `entratel_file_name`: `$this->entratel_file_name`
  - `entratel_hash`: `$this->entratel_hash`
  - `exported_at`: `$this->exported_at?->toIso8601String()`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `submission_reference`: `$this->submission_reference`
  - `settled_at`: `$this->settled_at?->toIso8601String()`
  - `rejected_at`: `$this->rejected_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `quietanza_date`: `$this->quietanza_date?->toDateString()`
  - `quietanza_protocol`: `$this->quietanza_protocol`
  - `quietanza_bank_reference`: `$this->quietanza_bank_reference`
  - `quietanza_file_name`: `$this->quietanza_file_name`
  - `settlement_journal_id`: `$this->settlement_journal_id`
  - `compensation_journal_id`: `$this->compensation_journal_id`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn($line): array => ['id' => $line->id, 'section' => $line->section, 'tax_code' => $line->tax_code, 'institution_code' => $line->institution_code, 'reference_number' => $line->reference_number, 'installment' => $line->installment, 'reference_period' => $line->reference_period, 'reference_year' => $line->reference_year, 'debit_amount' => (string) $line->debit_amount, 'credit_amount' => (string) $line->credit_amount, 'reference_period_to' => $line->reference_period_to, 'line_kind' => $line->line_kind, 'source_type' => $line->source_type, 'source_id' => $line->source_id, 'imu_flags' => $line->imu_flags, 'description' => $line->description])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->workflow->submit()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/treasury/f24/delegations/{id}/validate`

- **Route Name**: `treasury.f24.validate`
- **Action**: `Modules\Treasury\Http\Controllers\F24DelegationController@validateDelegation`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `format`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Treasury\Http\Resources\F24DelegationResource`
  - `id`: `$this->id`
  - `bank_account_id`: `$this->bank_account_id`
  - `taxpayer_fiscal_code`: `$this->taxpayer_fiscal_code`
  - `taxpayer_name`: `$this->taxpayer_name`
  - `taxpayer_first_name`: `$this->taxpayer_first_name`
  - `taxpayer_birth_date`: `$this->taxpayer_birth_date?->toDateString()`
  - `taxpayer_birth_place`: `$this->taxpayer_birth_place`
  - `taxpayer_birth_province`: `$this->taxpayer_birth_province`
  - `taxpayer_gender`: `$this->taxpayer_gender`
  - `payment_date`: `$this->payment_date->toDateString()`
  - `status`: `$this->status`
  - `total_debit`: `(string) $this->total_debit`
  - `total_credit`: `(string) $this->total_credit`
  - `total_payable`: `(string) $this->total_payable`
  - `file_name`: `$this->file_name`
  - `file_hash`: `$this->file_hash`
  - `validated_at`: `$this->validated_at?->toIso8601String()`
  - `generated_at`: `$this->generated_at?->toIso8601String()`
  - `has_compliance_visto`: `(bool) $this->has_compliance_visto`
  - `export_format`: `$this->export_format`
  - `entratel_file_name`: `$this->entratel_file_name`
  - `entratel_hash`: `$this->entratel_hash`
  - `exported_at`: `$this->exported_at?->toIso8601String()`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `submission_reference`: `$this->submission_reference`
  - `settled_at`: `$this->settled_at?->toIso8601String()`
  - `rejected_at`: `$this->rejected_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `quietanza_date`: `$this->quietanza_date?->toDateString()`
  - `quietanza_protocol`: `$this->quietanza_protocol`
  - `quietanza_bank_reference`: `$this->quietanza_bank_reference`
  - `quietanza_file_name`: `$this->quietanza_file_name`
  - `settlement_journal_id`: `$this->settlement_journal_id`
  - `compensation_journal_id`: `$this->compensation_journal_id`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn($line): array => ['id' => $line->id, 'section' => $line->section, 'tax_code' => $line->tax_code, 'institution_code' => $line->institution_code, 'reference_number' => $line->reference_number, 'installment' => $line->installment, 'reference_period' => $line->reference_period, 'reference_year' => $line->reference_year, 'debit_amount' => (string) $line->debit_amount, 'credit_amount' => (string) $line->credit_amount, 'reference_period_to' => $line->reference_period_to, 'line_kind' => $line->line_kind, 'source_type' => $line->source_type, 'source_id' => $line->source_id, 'imu_flags' => $line->imu_flags, 'description' => $line->description])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->delegations->validate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/treasury/f24/prefill`

- **Route Name**: `treasury.f24.prefill`
- **Action**: `Modules\Treasury\Http\Controllers\F24FlowController@prefillMonth`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Treasury\Http\Requests\F24PrefillRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `year`: `['required', 'integer', 'min:2000', 'max:2100']`
    - `month`: `['required', 'integer', 'between:1,12']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($this->prefill->forMonth((int) $request->validated('year'), (int) $request->validated('month')))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->prefill->forMonth()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/treasury/f24/ravvedimento`

- **Route Name**: `treasury.f24.ravvedimento`
- **Action**: `Modules\Treasury\Http\Controllers\F24FlowController@ravvedimento`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Treasury\Http\Requests\F24RavvedimentoRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `section`: `['required', 'string', Rule::in(F24DelegationLine::SECTIONS)]`
    - `tax_code`: `['required', 'string', 'max:12']`
    - `installment`: `['nullable', 'string', 'max:8']`
    - `reference_year`: `['nullable', 'string', 'max:4']`
    - `amount`: `['required', 'numeric', 'gt:0']`
    - `due_date`: `['required', 'date']`
    - `payment_date`: `['required', 'date', 'after_or_equal:due_date']`
    - `legal_interest_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(['legal_interest_percent' => (string) $rate, 'lines' => $this->ravvedimento->lines($line, CarbonImmutable::parse($data['due_date']), CarbonImmutable::parse($data['payment_date']), (string) $rate)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`, `$this->ravvedimento->lines()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/treasury/f24/tax-codes`

- **Route Name**: `treasury.f24.tax-codes`
- **Action**: `Modules\Treasury\Http\Controllers\F24DelegationController@taxCodes`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `section`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($codes)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/treasury/f24/tax-credits`

- **Route Name**: `treasury.f24.tax-credits.index`
- **Action**: `Modules\Treasury\Http\Controllers\F24FlowController@taxCredits`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($this->credits->list()->map(static fn($credit): array => ['id' => $credit->id, 'tax_code' => $credit->tax_code, 'reference_year' => $credit->reference_year, 'available_amount' => (string) $credit->available_amount, 'used_amount' => (string) $credit->used_amount, 'remaining_amount' => $credit->remaining(), 'origin' => $credit->origin])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->credits->list()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/treasury/f24/tax-credits`

- **Route Name**: `treasury.f24.tax-credits.save`
- **Action**: `Modules\Treasury\Http\Controllers\F24FlowController@saveCredit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Treasury\Http\Requests\F24TaxCreditRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `tax_code`: `['required', 'string', 'max:12']`
    - `reference_year`: `['required', 'string', 'regex:/^(19|20)\d{2}$/']`
    - `available_amount`: `['required', 'numeric', 'min:0']`
    - `origin`: `['nullable', 'string', 'max:120']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(['id' => $credit->id, 'tax_code' => $credit->tax_code, 'reference_year' => $credit->reference_year, 'available_amount' => (string) $credit->available_amount, 'used_amount' => (string) $credit->used_amount, 'remaining_amount' => $credit->remaining(), 'origin' => $credit->origin])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->credits->upsert()`, `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/treasury/forecast-scenarios`

- **Route Name**: `treasury.forecast-scenarios.index`
- **Action**: `Modules\Treasury\Http\Controllers\LiquidityForecastController@scenarios`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Treasury\Http\Resources\ForecastScenarioResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `collection_delay_days`: `(int) $this->collection_delay_days`
  - `disbursement_acceleration_days`: `(int) $this->disbursement_acceleration_days`
  - `sales_growth_factor`: `(string) $this->sales_growth_factor`
  - `is_active`: `(bool) $this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/treasury/forecast-scenarios`

- **Route Name**: `treasury.forecast-scenarios.store`
- **Action**: `Modules\Treasury\Http\Controllers\LiquidityForecastController@storeScenario`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Treasury\Http\Requests\StoreForecastScenarioRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `['required', 'string', 'max:50', 'regex:/^[A-Z0-9_]+$/', Rule::unique('forecast_scenarios', 'code')->where('tenant_id', app(TenantContext::class)->getTenantId())->whereNull('deleted_at')]`
    - `name`: `['required', 'string', 'max:150']`
    - `description`: `['nullable', 'string', 'max:2000']`
    - `collection_delay_days`: `['sometimes', 'integer', 'between:-365,365']`
    - `disbursement_acceleration_days`: `['sometimes', 'integer', 'between:-365,365']`
    - `sales_growth_factor`: `['sometimes', 'numeric', 'between:0,5', 'decimal:0,4']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Treasury\Http\Resources\ForecastScenarioResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `collection_delay_days`: `(int) $this->collection_delay_days`
  - `disbursement_acceleration_days`: `(int) $this->disbursement_acceleration_days`
  - `sales_growth_factor`: `(string) $this->sales_growth_factor`
  - `is_active`: `(bool) $this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/treasury/fx/exposure`

- **Route Name**: `-`
- **Action**: `Modules\Treasury\Http\Controllers\FxRiskController@exposure`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `as_of_date` (default: `now(`)
  - `company_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json($positions)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->fxService->computeCurrencyExposure()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/treasury/fx/revalue`

- **Route Name**: `-`
- **Action**: `Modules\Treasury\Http\Controllers\FxRiskController@revalue`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `period_end_date`: `['required', 'date_format:Y-m-d']`
  - `currency`: `['nullable', 'string', 'size:3', 'alpha']`
  - `spot_rate`: `['prohibited']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Treasury\Http\Resources\FxRevaluationResource`
  - `id`: `$this->id`
  - `bank_account_id`: `$this->bank_account_id`
  - `period_end_date`: `CarbonImmutable::parse($this->period_end_date)->toDateString()`
  - `currency`: `$this->currency`
  - `closing_rate`: `$this->closing_rate === null ? null : (string) $this->closing_rate`
  - `foreign_amount`: `(string) $this->foreign_amount`
  - `book_value_base`: `(string) $this->book_value_base`
  - `revalued_market_base`: `(string) $this->revalued_market_base`
  - `unrealized_gain_loss`: `(string) $this->unrealized_gain_loss`
  - `gl_journal_entry_id`: `$this->gl_journal_entry_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/treasury/iban/check`

- **Route Name**: `-`
- **Action**: `Modules\Treasury\Http\Controllers\OpenBankingController@checkIban`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Treasury\Http\Requests\CheckIbanRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `iban`: `['required', 'string', 'max:64']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($this->ibans->check($request->validated('iban')))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->ibans->check()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/treasury/kpis`

- **Route Name**: `treasury.kpis`
- **Action**: `Modules\Treasury\Http\Controllers\TreasuryKpiController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `as_of_date`: `['nullable', 'date_format:Y-m-d']`
  - `period_days`: `['nullable', 'integer', 'min:7', 'max:730']`
  - `currency`: `['nullable', 'string', 'size:3', 'alpha']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($this->kpis->kpis((string) $tenantContext->getTenantId(), $asOf, (int) ($data['period_days'] ?? 365), $data['currency'] ?? null), 'Treasury KPIs')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->kpis->kpis()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/treasury/liquidity/forecast`

- **Route Name**: `treasury.liquidity.forecast`
- **Action**: `Modules\Treasury\Http\Controllers\LiquidityForecastController@forecast`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `horizon_days`: `['nullable', 'integer', 'min:1', 'max:730']`
  - `scenarios`: `['nullable', 'array', 'max:5']`
  - `scenarios.*`: `['string', 'max:50']`
  - `currency`: `['nullable', 'string', 'size:3', 'alpha']`
  - `minimum_balance`: `['nullable', 'numeric', 'decimal:0,2']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($this->forecasts->forecast((string) $tenantContext->getTenantId(), (int) ($data['horizon_days'] ?? 90), array_values($data['scenarios'] ?? []), $data['currency'] ?? null, isset($data['minimum_balance']) ? (string) $data['minimum_balance'] : null, CarbonImmutable::today()), 'Liquidity forecast')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->forecasts->forecast()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/treasury/liquidity/intercompany-transfer`

- **Route Name**: `-`
- **Action**: `Modules\Treasury\Http\Controllers\LiquidityController@intercompanyTransfer`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `source_bank_account_id`
  - `destination_bank_account_id`
  - `amount`
  - `transfer_date` (default: `now(`)
  - `intercompany_interest_rate` (default: `0.025`)
  - `cash_pool_id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Treasury\Http\Requests\IntercompanyTransferRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `source_bank_account_id`: `['required', 'uuid', $this->tenantOwns('bank_accounts')]`
    - `destination_bank_account_id`: `['required', 'uuid', 'different:source_bank_account_id', $this->tenantOwns('bank_accounts')]`
    - `amount`: `['required', 'numeric', 'gt:0', 'decimal:0,2']`
    - `transfer_date`: `['nullable', 'date']`
    - `intercompany_interest_rate`: `['nullable', 'numeric', 'min:0', 'max:1']`
    - `cash_pool_id`: `['nullable', 'uuid', $this->tenantOwns('cash_pools')]`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `response()->json($transfer, 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->liquidityService->transferIntercompanyFunds()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/treasury/liquidity/pools/{poolId}/sweep`

- **Route Name**: `-`
- **Action**: `Modules\Treasury\Http\Controllers\LiquidityController@sweepPool`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `poolId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['message' => 'Cash pool concentration sweep executed successfully.', 'transfers_count' => count($transfers), 'transfers' => $transfers])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->sweepAction->execute()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/treasury/liquidity/working-capital`

- **Route Name**: `-`
- **Action**: `Modules\Treasury\Http\Controllers\LiquidityController@workingCapital`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `metric_date` (default: `now(`)
  - `company_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json($metric)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->wcAction->execute()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/treasury/movements`

- **Route Name**: `treasury.movements.index`
- **Action**: `Modules\Treasury\Http\Controllers\TreasuryMovementController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`, `App\Http\Middleware\AuditSensitiveAccess:BankTransaction,VIEWED`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `movement_type`: `['nullable', Rule::in([TreasuryBankMovement::TypeTransfer, ...TreasuryBankMovement::ChargeTypes])]`
  - `bank_account_id`: `['nullable', 'uuid']`
  - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Treasury\Http\Resources\TreasuryBankMovementResource`
  - `id`: `$this->id`
  - `movement_type`: `$this->movement_type`
  - `bank_account_id`: `$this->bank_account_id`
  - `counter_bank_account_id`: `$this->counter_bank_account_id`
  - `amount`: `(string) $this->amount`
  - `currency`: `$this->currency`
  - `movement_date`: `$this->movement_date->toDateString()`
  - `description`: `$this->description`
  - `idempotency_key`: `$this->idempotency_key`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/treasury/open-banking/consents`

- **Route Name**: `-`
- **Action**: `Modules\Treasury\Http\Controllers\OpenBankingController@storeConsent`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Treasury\Http\Requests\StoreOpenBankingConsentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `iban`: `['required', 'string', new ValidIban()]`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `successResponse($this->presentConsent($this->openBanking->createConsent($request->validated('iban'), (string) $request->user()->id)), 'Consent stored', Response::HTTP_CREATED))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->openBanking->createConsent()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/treasury/open-banking/consents`

- **Route Name**: `treasury.open-banking.consents.index`
- **Action**: `Modules\Treasury\Http\Controllers\OpenBankingSyncController@consents`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(OpenBankingConsent::query()->orderByDesc('created_at')->get()->map(fn(OpenBankingConsent $consent): array => ['id' => $consent->id, 'driver' => $consent->driver, 'iban' => $consent->iban, 'status' => $consent->status, 'is_active' => $consent->isActive(), 'expires_at' => $consent->expires_at?->toIso8601String(), 'last_sync' => ($run = $latest->get($consent->id)?->first()) ? $this->presentRun($run) : null])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/treasury/open-banking/consents/{id}/account`

- **Route Name**: `-`
- **Action**: `Modules\Treasury\Http\Controllers\OpenBankingController@account`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `from` (default: `now(`)
  - `to` (default: `now(`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($this->openBanking->accountInformation($consent, $from, $to)))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->openBanking->accountInformation()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/treasury/open-banking/consents/{id}/sync`

- **Route Name**: `treasury.open-banking.sync`
- **Action**: `Modules\Treasury\Http\Controllers\OpenBankingSyncController@sync`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `auto_reconcile` (default: `true`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Treasury\Http\Requests\OpenBankingSyncRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `from`: `['nullable', 'date', 'before_or_equal:today']`
    - `to`: `['nullable', 'date', 'after_or_equal:from', 'before_or_equal:today']`
    - `auto_reconcile`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($this->presentRun($run), __('treasury_flows.messages.sync_completed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->sync->sync()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (OpenBankingUnavailableException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/treasury/open-banking/payments`

- **Route Name**: `-`
- **Action**: `Modules\Treasury\Http\Controllers\OpenBankingController@initiatePayment`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Treasury\Http\Requests\InitiateOpenBankingPaymentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `consent_id`: `['required', 'uuid', Rule::exists('open_banking_consents', 'id')->where(static fn(Builder $query): Builder => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))]`
    - `creditor_iban`: `['required', 'string', new ValidIban()]`
    - `creditor_name`: `['required', 'string', 'max:140']`
    - `amount`: `['required', 'decimal:0,2', 'gt:0']`
    - `currency`: `['required', 'string', 'size:3']`
    - `remittance_information`: `['nullable', 'string', 'max:140']`
    - `passive_invoice_id`: `['nullable', 'uuid', Rule::exists('passive_invoices', 'id')->where(static fn(Builder $query): Builder => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))]`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **Inline Response**: `successResponse($this->presentPayment($payment), 'Payment initiated', Response::HTTP_CREATED)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->openBanking->initiatePayment()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/treasury/open-banking/payments/{id}`

- **Route Name**: `-`
- **Action**: `Modules\Treasury\Http\Controllers\OpenBankingController@showPayment`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($this->presentPayment($payment))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->openBanking->gateway()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/treasury/open-banking/status`

- **Route Name**: `treasury.open-banking.status`
- **Action**: `Modules\Treasury\Http\Controllers\OpenBankingSyncController@status`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['driver' => $gateway->name(), 'available' => $gateway->isAvailable()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->openBanking->gateway()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/treasury/open-banking/sync-runs`

- **Route Name**: `treasury.open-banking.sync-runs`
- **Action**: `Modules\Treasury\Http\Controllers\OpenBankingSyncController@runs`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(OpenBankingSyncRun::query()->orderByDesc('started_at')->limit(50)->get()->map(fn(OpenBankingSyncRun $run): array => $this->presentRun($run))->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/treasury/pagopa-notices`

- **Route Name**: `treasury.pagopa-notices.index`
- **Action**: `Modules\Treasury\Http\Controllers\PagoPaNoticeController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `status`: `['nullable', 'in:pending,paid,expired,cancelled']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Treasury\Http\Resources\PagoPaNoticeResource`
  - `id`: `$this->id`
  - `invoice_id`: `$this->invoice_id`
  - `reference_type`: `$this->reference_type`
  - `reference_id`: `$this->reference_id`
  - `debtor_name`: `$this->debtor_name`
  - `debtor_fiscal_code`: `$this->debtor_fiscal_code`
  - `amount`: `(string) $this->amount`
  - `currency`: `$this->currency`
  - `due_date`: `$this->due_date->toDateString()`
  - `causale`: `$this->causale`
  - `iuv`: `$this->iuv`
  - `notice_code`: `$this->notice_code`
  - `creditor_fiscal_code`: `$this->creditor_fiscal_code`
  - `status`: `$this->status`
  - `paid_at`: `$this->paid_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/treasury/pagopa-notices`

- **Route Name**: `treasury.pagopa-notices.store`
- **Action**: `Modules\Treasury\Http\Controllers\PagoPaNoticeController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Treasury\Http\Requests\StorePagoPaNoticeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `invoice_id`: `['nullable', 'uuid']`
    - `reference_type`: `['nullable', 'string', 'max:100', 'required_with:reference_id']`
    - `reference_id`: `['nullable', 'uuid', 'required_with:reference_type']`
    - `debtor_name`: `['required', 'string', 'max:150']`
    - `debtor_fiscal_code`: `['nullable', 'string', 'alpha_num', 'min:11', 'max:16']`
    - `amount`: `['required', 'numeric', 'gt:0', 'max:9999999999999', 'decimal:0,2']`
    - `currency`: `['nullable', 'string', 'in:EUR']`
    - `due_date`: `['required', 'date_format:Y-m-d']`
    - `causale`: `['required', 'string', 'max:140']`
    - `creditor_fiscal_code`: `['required', 'string', 'regex:/^[0-9]{11}$/']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Treasury\Http\Resources\PagoPaNoticeResource`
  - `id`: `$this->id`
  - `invoice_id`: `$this->invoice_id`
  - `reference_type`: `$this->reference_type`
  - `reference_id`: `$this->reference_id`
  - `debtor_name`: `$this->debtor_name`
  - `debtor_fiscal_code`: `$this->debtor_fiscal_code`
  - `amount`: `(string) $this->amount`
  - `currency`: `$this->currency`
  - `due_date`: `$this->due_date->toDateString()`
  - `causale`: `$this->causale`
  - `iuv`: `$this->iuv`
  - `notice_code`: `$this->notice_code`
  - `creditor_fiscal_code`: `$this->creditor_fiscal_code`
  - `status`: `$this->status`
  - `paid_at`: `$this->paid_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->notices->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/treasury/pagopa-notices/{id}`

- **Route Name**: `treasury.pagopa-notices.show`
- **Action**: `Modules\Treasury\Http\Controllers\PagoPaNoticeController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Treasury\Http\Resources\PagoPaNoticeResource`
  - `id`: `$this->id`
  - `invoice_id`: `$this->invoice_id`
  - `reference_type`: `$this->reference_type`
  - `reference_id`: `$this->reference_id`
  - `debtor_name`: `$this->debtor_name`
  - `debtor_fiscal_code`: `$this->debtor_fiscal_code`
  - `amount`: `(string) $this->amount`
  - `currency`: `$this->currency`
  - `due_date`: `$this->due_date->toDateString()`
  - `causale`: `$this->causale`
  - `iuv`: `$this->iuv`
  - `notice_code`: `$this->notice_code`
  - `creditor_fiscal_code`: `$this->creditor_fiscal_code`
  - `status`: `$this->status`
  - `paid_at`: `$this->paid_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/treasury/pagopa-notices/{id}/cancel`

- **Route Name**: `treasury.pagopa-notices.cancel`
- **Action**: `Modules\Treasury\Http\Controllers\PagoPaNoticeController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Treasury\Http\Resources\PagoPaNoticeResource`
  - `id`: `$this->id`
  - `invoice_id`: `$this->invoice_id`
  - `reference_type`: `$this->reference_type`
  - `reference_id`: `$this->reference_id`
  - `debtor_name`: `$this->debtor_name`
  - `debtor_fiscal_code`: `$this->debtor_fiscal_code`
  - `amount`: `(string) $this->amount`
  - `currency`: `$this->currency`
  - `due_date`: `$this->due_date->toDateString()`
  - `causale`: `$this->causale`
  - `iuv`: `$this->iuv`
  - `notice_code`: `$this->notice_code`
  - `creditor_fiscal_code`: `$this->creditor_fiscal_code`
  - `status`: `$this->status`
  - `paid_at`: `$this->paid_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->notices->cancel()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/treasury/pagopa-notices/{id}/mark-paid`

- **Route Name**: `treasury.pagopa-notices.mark-paid`
- **Action**: `Modules\Treasury\Http\Controllers\PagoPaNoticeController@markPaid`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Treasury\Http\Resources\PagoPaNoticeResource`
  - `id`: `$this->id`
  - `invoice_id`: `$this->invoice_id`
  - `reference_type`: `$this->reference_type`
  - `reference_id`: `$this->reference_id`
  - `debtor_name`: `$this->debtor_name`
  - `debtor_fiscal_code`: `$this->debtor_fiscal_code`
  - `amount`: `(string) $this->amount`
  - `currency`: `$this->currency`
  - `due_date`: `$this->due_date->toDateString()`
  - `causale`: `$this->causale`
  - `iuv`: `$this->iuv`
  - `notice_code`: `$this->notice_code`
  - `creditor_fiscal_code`: `$this->creditor_fiscal_code`
  - `status`: `$this->status`
  - `paid_at`: `$this->paid_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->notices->markPaid()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/treasury/pagopa-notices/{id}/qr-payload`

- **Route Name**: `treasury.pagopa-notices.qr-payload`
- **Action**: `Modules\Treasury\Http\Controllers\PagoPaNoticeController@qrPayload`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(['payload' => $this->notices->qrPayload($notice)], 'pagoPA QR payload')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->notices->qrPayload()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/treasury/payment-batches`

- **Route Name**: `payment-batches.index`
- **Action**: `Modules\Treasury\Http\Controllers\PaymentBatchController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `status`
  - `bank_account_id`
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Treasury\Http\Resources\PaymentBatchResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `company_id`: `$this->company_id`
  - `bank_account_id`: `$this->bank_account_id`
  - `batch_reference`: `$this->batch_reference`
  - `payment_method`: `$this->payment_method`
  - `execution_date`: `$this->execution_date?->toDateString()`
  - `total_amount`: `(float) $this->total_amount`
  - `currency`: `$this->currency`
  - `item_count`: `(int) $this->item_count`
  - `status`: `$this->status`
  - `category_purpose`: `$this->category_purpose`
  - `charge_bearer`: `$this->charge_bearer`
  - `lines`: `PaymentLineResource::collection($this->whenLoaded('lines'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Treasury\Http\Resources\PaymentLineResource`**:
    - `id`: `$this->id`
    - `payment_batch_id`: `$this->payment_batch_id`
    - `line_number`: `(int) $this->line_number`
    - `recipient_type`: `$this->recipient_type`
    - `recipient_name`: `$this->recipient_name`
    - `recipient_iban`: `$this->recipient_iban`
    - `recipient_bic`: `$this->recipient_bic`
    - `amount`: `(float) $this->amount`
    - `currency`: `$this->currency`
    - `remittance_reference`: `$this->remittance_reference`
    - `status`: `$this->status`
    - `error_code`: `$this->error_code`
    - `error_message`: `$this->error_message`
    - `execution_date`: `$this->execution_date?->toDateString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'lines'`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->has('status'))`
  - Branch: `if ($request->has('bank_account_id'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/treasury/payment-batches`

- **Route Name**: `payment-batches.store`
- **Action**: `Modules\Treasury\Http\Controllers\PaymentBatchController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Treasury\Http\Requests\StorePaymentBatchRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `bank_account_id`: `['required', 'uuid']`
    - `batch_reference`: `['nullable', 'string', 'max:50']`
    - `payment_method`: `['nullable', 'string', 'in:sepa_credit_transfer,sepa_instant,sepa_direct_debit,swiss_qr_pain001,riba,f24']`
    - `execution_date`: `['nullable', 'date']`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `lines`: `['required', 'array', 'min:1']`
    - `lines.*.recipient_name`: `['required', 'string', 'max:255']`
    - `lines.*.recipient_iban`: `['required', 'string', 'max:42', new ValidIban()]`
    - `lines.*.recipient_bic`: `['nullable', 'string', 'max:11']`
    - `lines.*.amount`: `['required', 'numeric', 'gt:0']`
    - `lines.*.currency`: `['nullable', 'string', 'size:3']`
    - `lines.*.remittance_reference`: `['nullable', 'string', 'max:140']`
    - `lines.*.invoice_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Treasury\Http\Resources\PaymentBatchResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `company_id`: `$this->company_id`
  - `bank_account_id`: `$this->bank_account_id`
  - `batch_reference`: `$this->batch_reference`
  - `payment_method`: `$this->payment_method`
  - `execution_date`: `$this->execution_date?->toDateString()`
  - `total_amount`: `(float) $this->total_amount`
  - `currency`: `$this->currency`
  - `item_count`: `(int) $this->item_count`
  - `status`: `$this->status`
  - `category_purpose`: `$this->category_purpose`
  - `charge_bearer`: `$this->charge_bearer`
  - `lines`: `PaymentLineResource::collection($this->whenLoaded('lines'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Treasury\Http\Resources\PaymentLineResource`**:
    - `id`: `$this->id`
    - `payment_batch_id`: `$this->payment_batch_id`
    - `line_number`: `(int) $this->line_number`
    - `recipient_type`: `$this->recipient_type`
    - `recipient_name`: `$this->recipient_name`
    - `recipient_iban`: `$this->recipient_iban`
    - `recipient_bic`: `$this->recipient_bic`
    - `amount`: `(float) $this->amount`
    - `currency`: `$this->currency`
    - `remittance_reference`: `$this->remittance_reference`
    - `status`: `$this->status`
    - `error_code`: `$this->error_code`
    - `error_message`: `$this->error_message`
    - `execution_date`: `$this->execution_date?->toDateString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->createAction->execute()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/treasury/payment-batches/{id}/approve`

- **Route Name**: `-`
- **Action**: `Modules\Treasury\Http\Controllers\PaymentBatchController@approve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->paymentFactory->approveBatch()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/treasury/payment-batches/{id}/cancel`

- **Route Name**: `-`
- **Action**: `Modules\Treasury\Http\Controllers\PaymentBatchController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `reason` (default: `'Cancelled by Treasury operator'`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Treasury\Http\Resources\PaymentBatchResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `company_id`: `$this->company_id`
  - `bank_account_id`: `$this->bank_account_id`
  - `batch_reference`: `$this->batch_reference`
  - `payment_method`: `$this->payment_method`
  - `execution_date`: `$this->execution_date?->toDateString()`
  - `total_amount`: `(float) $this->total_amount`
  - `currency`: `$this->currency`
  - `item_count`: `(int) $this->item_count`
  - `status`: `$this->status`
  - `category_purpose`: `$this->category_purpose`
  - `charge_bearer`: `$this->charge_bearer`
  - `lines`: `PaymentLineResource::collection($this->whenLoaded('lines'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Treasury\Http\Resources\PaymentLineResource`**:
    - `id`: `$this->id`
    - `payment_batch_id`: `$this->payment_batch_id`
    - `line_number`: `(int) $this->line_number`
    - `recipient_type`: `$this->recipient_type`
    - `recipient_name`: `$this->recipient_name`
    - `recipient_iban`: `$this->recipient_iban`
    - `recipient_bic`: `$this->recipient_bic`
    - `amount`: `(float) $this->amount`
    - `currency`: `$this->currency`
    - `remittance_reference`: `$this->remittance_reference`
    - `status`: `$this->status`
    - `error_code`: `$this->error_code`
    - `error_message`: `$this->error_message`
    - `execution_date`: `$this->execution_date?->toDateString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->paymentFactory->cancelBatch()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/treasury/payment-batches/{id}/confirm`

- **Route Name**: `-`
- **Action**: `Modules\Treasury\Http\Controllers\PaymentBatchController@confirm`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `bank_reference`: `['required', 'string', 'max:100']`
  - `value_date`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->paymentFactory->confirmBatch()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/treasury/payment-batches/{id}/download-xml`

- **Route Name**: `-`
- **Action**: `Modules\Treasury\Http\Controllers\PaymentBatchController@downloadXml`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->paymentFactory->generatePain001Xml()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/treasury/payment-batches/{id}/execute`

- **Route Name**: `-`
- **Action**: `Modules\Treasury\Http\Controllers\PaymentBatchController@execute`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `protocol` (default: `'sepa_pain001'`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['success' => false, 'message' => $e->getMessage()], 422)`
- **Inline Response**: `response()->json(['message' => 'pain.001 file generated: it must be sent to the bank, and the outcome confirmed.', 'execution_id' => $execution->id, 'status' => 'exported'])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->executeAction->execute()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (InvalidArgumentException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/treasury/payment-batches/{id}/export`

- **Route Name**: `-`
- **Action**: `Modules\Treasury\Http\Controllers\PaymentBatchController@export`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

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

### `POST /api/v1/treasury/payment-batches/{id}/pain002`

- **Route Name**: `-`
- **Action**: `Modules\Treasury\Http\Controllers\PaymentBatchController@importPain002`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `xml`: `['required', 'string']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->paymentFactory->importPain002()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/treasury/payment-batches/{id}/submit-approval`

- **Route Name**: `-`
- **Action**: `Modules\Treasury\Http\Controllers\PaymentBatchController@submitApproval`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Treasury\Http\Resources\PaymentBatchResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `company_id`: `$this->company_id`
  - `bank_account_id`: `$this->bank_account_id`
  - `batch_reference`: `$this->batch_reference`
  - `payment_method`: `$this->payment_method`
  - `execution_date`: `$this->execution_date?->toDateString()`
  - `total_amount`: `(float) $this->total_amount`
  - `currency`: `$this->currency`
  - `item_count`: `(int) $this->item_count`
  - `status`: `$this->status`
  - `category_purpose`: `$this->category_purpose`
  - `charge_bearer`: `$this->charge_bearer`
  - `lines`: `PaymentLineResource::collection($this->whenLoaded('lines'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Treasury\Http\Resources\PaymentLineResource`**:
    - `id`: `$this->id`
    - `payment_batch_id`: `$this->payment_batch_id`
    - `line_number`: `(int) $this->line_number`
    - `recipient_type`: `$this->recipient_type`
    - `recipient_name`: `$this->recipient_name`
    - `recipient_iban`: `$this->recipient_iban`
    - `recipient_bic`: `$this->recipient_bic`
    - `amount`: `(float) $this->amount`
    - `currency`: `$this->currency`
    - `remittance_reference`: `$this->remittance_reference`
    - `status`: `$this->status`
    - `error_code`: `$this->error_code`
    - `error_message`: `$this->error_message`
    - `execution_date`: `$this->execution_date?->toDateString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->paymentFactory->submitForApproval()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/treasury/payment-batches/{payment_batch}`

- **Route Name**: `payment-batches.show`
- **Action**: `Modules\Treasury\Http\Controllers\PaymentBatchController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `payment_batch`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Treasury\Http\Resources\PaymentBatchResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `company_id`: `$this->company_id`
  - `bank_account_id`: `$this->bank_account_id`
  - `batch_reference`: `$this->batch_reference`
  - `payment_method`: `$this->payment_method`
  - `execution_date`: `$this->execution_date?->toDateString()`
  - `total_amount`: `(float) $this->total_amount`
  - `currency`: `$this->currency`
  - `item_count`: `(int) $this->item_count`
  - `status`: `$this->status`
  - `category_purpose`: `$this->category_purpose`
  - `charge_bearer`: `$this->charge_bearer`
  - `lines`: `PaymentLineResource::collection($this->whenLoaded('lines'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Treasury\Http\Resources\PaymentLineResource`**:
    - `id`: `$this->id`
    - `payment_batch_id`: `$this->payment_batch_id`
    - `line_number`: `(int) $this->line_number`
    - `recipient_type`: `$this->recipient_type`
    - `recipient_name`: `$this->recipient_name`
    - `recipient_iban`: `$this->recipient_iban`
    - `recipient_bic`: `$this->recipient_bic`
    - `amount`: `(float) $this->amount`
    - `currency`: `$this->currency`
    - `remittance_reference`: `$this->remittance_reference`
    - `status`: `$this->status`
    - `error_code`: `$this->error_code`
    - `error_message`: `$this->error_message`
    - `execution_date`: `$this->execution_date?->toDateString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/treasury/payment-flows`

- **Route Name**: `treasury.payment-flows.index`
- **Action**: `Modules\Treasury\Http\Controllers\PaymentFlowController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(array_map(static fn(PaymentFlow $flow): array => ['flow' => $flow->value, 'pain_version' => $flow->version()->value, 'currencies' => $flow->currencies(), 'requires_cuc' => $flow->requiresCuc(), 'is_sepa' => $flow->isSepa()], PaymentFlow::cases()))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/treasury/payment-flows/batches`

- **Route Name**: `treasury.payment-flows.batches`
- **Action**: `Modules\Treasury\Http\Controllers\PaymentFlowController@storeBatch`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Treasury\Http\Requests\PaymentFlowRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `flow`: `['required', Rule::enum(PaymentFlow::class)]`
    - `bank_account_id`: `['required', 'uuid', Rule::exists('bank_accounts', 'id')->where('tenant_id', $tenantId)]`
    - `execution_date`: `['required', 'date', 'after_or_equal:today']`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `cuc`: `['nullable', 'string', 'max:8']`
    - `category_purpose`: `['nullable', Rule::enum(Pain001CategoryPurpose::class)]`
    - `charge_bearer`: `['nullable', Rule::enum(Pain001ChargeBearer::class)]`
    - `lines`: `['required', 'array', 'min:1', 'max:1000']`
    - `lines.*.recipient_name`: `['required', 'string', 'max:140']`
    - `lines.*.recipient_iban`: `['required', 'string', 'max:42']`
    - `lines.*.recipient_bic`: `['nullable', 'string', 'max:11']`
    - `lines.*.amount`: `['required', 'numeric', 'gt:0']`
    - `lines.*.currency`: `['nullable', 'string', 'size:3']`
    - `lines.*.remittance_reference`: `['nullable', 'string', 'max:200']`
    - `lines.*.structured_creditor_ref`: `['nullable', 'string', 'max:35']`
    - `lines.*.end_to_end_id`: `['nullable', 'string', 'max:35']`
    - `lines.*.invoice_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Treasury\Http\Resources\PaymentBatchResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `company_id`: `$this->company_id`
  - `bank_account_id`: `$this->bank_account_id`
  - `batch_reference`: `$this->batch_reference`
  - `payment_method`: `$this->payment_method`
  - `execution_date`: `$this->execution_date?->toDateString()`
  - `total_amount`: `(float) $this->total_amount`
  - `currency`: `$this->currency`
  - `item_count`: `(int) $this->item_count`
  - `status`: `$this->status`
  - `category_purpose`: `$this->category_purpose`
  - `charge_bearer`: `$this->charge_bearer`
  - `lines`: `PaymentLineResource::collection($this->whenLoaded('lines'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Treasury\Http\Resources\PaymentLineResource`**:
    - `id`: `$this->id`
    - `payment_batch_id`: `$this->payment_batch_id`
    - `line_number`: `(int) $this->line_number`
    - `recipient_type`: `$this->recipient_type`
    - `recipient_name`: `$this->recipient_name`
    - `recipient_iban`: `$this->recipient_iban`
    - `recipient_bic`: `$this->recipient_bic`
    - `amount`: `(float) $this->amount`
    - `currency`: `$this->currency`
    - `remittance_reference`: `$this->remittance_reference`
    - `status`: `$this->status`
    - `error_code`: `$this->error_code`
    - `error_message`: `$this->error_message`
    - `execution_date`: `$this->execution_date?->toDateString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->flows->createBatch()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/treasury/payment-flows/payables`

- **Route Name**: `treasury.payment-flows.payables`
- **Action**: `Modules\Treasury\Http\Controllers\PaymentFlowController@payables`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `currency`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($this->proposals->openPayables((string) $this->tenantContext->getTenantId(), $currency))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->proposals->openPayables()`, `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/treasury/payment-flows/preview`

- **Route Name**: `treasury.payment-flows.preview`
- **Action**: `Modules\Treasury\Http\Controllers\PaymentFlowController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Treasury\Http\Requests\PaymentFlowRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `flow`: `['required', Rule::enum(PaymentFlow::class)]`
    - `bank_account_id`: `['required', 'uuid', Rule::exists('bank_accounts', 'id')->where('tenant_id', $tenantId)]`
    - `execution_date`: `['required', 'date', 'after_or_equal:today']`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `cuc`: `['nullable', 'string', 'max:8']`
    - `category_purpose`: `['nullable', Rule::enum(Pain001CategoryPurpose::class)]`
    - `charge_bearer`: `['nullable', Rule::enum(Pain001ChargeBearer::class)]`
    - `lines`: `['required', 'array', 'min:1', 'max:1000']`
    - `lines.*.recipient_name`: `['required', 'string', 'max:140']`
    - `lines.*.recipient_iban`: `['required', 'string', 'max:42']`
    - `lines.*.recipient_bic`: `['nullable', 'string', 'max:11']`
    - `lines.*.amount`: `['required', 'numeric', 'gt:0']`
    - `lines.*.currency`: `['nullable', 'string', 'size:3']`
    - `lines.*.remittance_reference`: `['nullable', 'string', 'max:200']`
    - `lines.*.structured_creditor_ref`: `['nullable', 'string', 'max:35']`
    - `lines.*.end_to_end_id`: `['nullable', 'string', 'max:35']`
    - `lines.*.invoice_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($generated->toArray())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->flows->generate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/treasury/payment-proposals`

- **Route Name**: `treasury.payment-proposals.index`
- **Action**: `Modules\Treasury\Http\Controllers\PaymentProposalController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `status`: `['nullable', 'in:draft,converted,rejected']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Treasury\Http\Resources\PaymentProposalResource`
  - `id`: `$this->id`
  - `proposal_number`: `$this->proposal_number`
  - `status`: `$this->status`
  - `bank_account_id`: `$this->bank_account_id`
  - `format`: `$this->format`
  - `execution_date`: `$this->execution_date->toDateString()`
  - `due_until`: `$this->due_until->toDateString()`
  - `include_discounts`: `(bool) $this->include_discounts`
  - `currency`: `$this->currency`
  - `total_amount`: `(string) $this->total_amount`
  - `total_discount`: `(string) $this->total_discount`
  - `item_count`: `(int) $this->item_count`
  - `created_by`: `$this->created_by`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `payment_batch_id`: `$this->payment_batch_id`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn(PaymentProposalLine $line): array => ['passive_invoice_id' => $line->passive_invoice_id, 'supplier_id' => $line->supplier_id, 'selection_reason' => $line->selection_reason, 'due_date' => $line->due_date?->toDateString(), 'discount_deadline' => $line->discount_deadline?->toDateString(), 'open_amount' => (string) $line->open_amount, 'discount_amount' => (string) $line->discount_amount, 'amount' => (string) $line->amount])->values()->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/treasury/payment-proposals`

- **Route Name**: `treasury.payment-proposals.store`
- **Action**: `Modules\Treasury\Http\Controllers\PaymentProposalController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Treasury\Http\Requests\StorePaymentProposalRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `bank_account_id`: `['required', 'uuid', $this->tenantOwns('bank_accounts')]`
    - `execution_date`: `['required', 'date_format:Y-m-d', 'after_or_equal:today']`
    - `due_until`: `['required', 'date_format:Y-m-d']`
    - `include_discounts`: `['sometimes', 'boolean']`
    - `format`: `['required', Rule::in(array_keys(PaymentProposalService::Formats))]`
    - `supplier_ids`: `['nullable', 'array', 'max:500']`
    - `supplier_ids.*`: `['uuid', $this->tenantOwns('contacts')]`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Treasury\Http\Resources\PaymentProposalResource`
  - `id`: `$this->id`
  - `proposal_number`: `$this->proposal_number`
  - `status`: `$this->status`
  - `bank_account_id`: `$this->bank_account_id`
  - `format`: `$this->format`
  - `execution_date`: `$this->execution_date->toDateString()`
  - `due_until`: `$this->due_until->toDateString()`
  - `include_discounts`: `(bool) $this->include_discounts`
  - `currency`: `$this->currency`
  - `total_amount`: `(string) $this->total_amount`
  - `total_discount`: `(string) $this->total_discount`
  - `item_count`: `(int) $this->item_count`
  - `created_by`: `$this->created_by`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `payment_batch_id`: `$this->payment_batch_id`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn(PaymentProposalLine $line): array => ['passive_invoice_id' => $line->passive_invoice_id, 'supplier_id' => $line->supplier_id, 'selection_reason' => $line->selection_reason, 'due_date' => $line->due_date?->toDateString(), 'discount_deadline' => $line->discount_deadline?->toDateString(), 'open_amount' => (string) $line->open_amount, 'discount_amount' => (string) $line->discount_amount, 'amount' => (string) $line->amount])->values()->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->proposals->propose()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/treasury/payment-proposals/{id}`

- **Route Name**: `treasury.payment-proposals.show`
- **Action**: `Modules\Treasury\Http\Controllers\PaymentProposalController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Treasury\Http\Resources\PaymentProposalResource`
  - `id`: `$this->id`
  - `proposal_number`: `$this->proposal_number`
  - `status`: `$this->status`
  - `bank_account_id`: `$this->bank_account_id`
  - `format`: `$this->format`
  - `execution_date`: `$this->execution_date->toDateString()`
  - `due_until`: `$this->due_until->toDateString()`
  - `include_discounts`: `(bool) $this->include_discounts`
  - `currency`: `$this->currency`
  - `total_amount`: `(string) $this->total_amount`
  - `total_discount`: `(string) $this->total_discount`
  - `item_count`: `(int) $this->item_count`
  - `created_by`: `$this->created_by`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `payment_batch_id`: `$this->payment_batch_id`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn(PaymentProposalLine $line): array => ['passive_invoice_id' => $line->passive_invoice_id, 'supplier_id' => $line->supplier_id, 'selection_reason' => $line->selection_reason, 'due_date' => $line->due_date?->toDateString(), 'discount_deadline' => $line->discount_deadline?->toDateString(), 'open_amount' => (string) $line->open_amount, 'discount_amount' => (string) $line->discount_amount, 'amount' => (string) $line->amount])->values()->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'lines'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/treasury/payment-proposals/{id}/approve`

- **Route Name**: `treasury.payment-proposals.approve`
- **Action**: `Modules\Treasury\Http\Controllers\PaymentProposalController@approve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Treasury\Http\Resources\PaymentProposalResource`
  - `id`: `$this->id`
  - `proposal_number`: `$this->proposal_number`
  - `status`: `$this->status`
  - `bank_account_id`: `$this->bank_account_id`
  - `format`: `$this->format`
  - `execution_date`: `$this->execution_date->toDateString()`
  - `due_until`: `$this->due_until->toDateString()`
  - `include_discounts`: `(bool) $this->include_discounts`
  - `currency`: `$this->currency`
  - `total_amount`: `(string) $this->total_amount`
  - `total_discount`: `(string) $this->total_discount`
  - `item_count`: `(int) $this->item_count`
  - `created_by`: `$this->created_by`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `payment_batch_id`: `$this->payment_batch_id`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn(PaymentProposalLine $line): array => ['passive_invoice_id' => $line->passive_invoice_id, 'supplier_id' => $line->supplier_id, 'selection_reason' => $line->selection_reason, 'due_date' => $line->due_date?->toDateString(), 'discount_deadline' => $line->discount_deadline?->toDateString(), 'open_amount' => (string) $line->open_amount, 'discount_amount' => (string) $line->discount_amount, 'amount' => (string) $line->amount])->values()->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->proposals->approve()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/treasury/payment-proposals/{id}/reject`

- **Route Name**: `treasury.payment-proposals.reject`
- **Action**: `Modules\Treasury\Http\Controllers\PaymentProposalController@reject`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `reason`: `['required', 'string', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Treasury\Http\Resources\PaymentProposalResource`
  - `id`: `$this->id`
  - `proposal_number`: `$this->proposal_number`
  - `status`: `$this->status`
  - `bank_account_id`: `$this->bank_account_id`
  - `format`: `$this->format`
  - `execution_date`: `$this->execution_date->toDateString()`
  - `due_until`: `$this->due_until->toDateString()`
  - `include_discounts`: `(bool) $this->include_discounts`
  - `currency`: `$this->currency`
  - `total_amount`: `(string) $this->total_amount`
  - `total_discount`: `(string) $this->total_discount`
  - `item_count`: `(int) $this->item_count`
  - `created_by`: `$this->created_by`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `payment_batch_id`: `$this->payment_batch_id`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn(PaymentProposalLine $line): array => ['passive_invoice_id' => $line->passive_invoice_id, 'supplier_id' => $line->supplier_id, 'selection_reason' => $line->selection_reason, 'due_date' => $line->due_date?->toDateString(), 'discount_deadline' => $line->discount_deadline?->toDateString(), 'open_amount' => (string) $line->open_amount, 'discount_amount' => (string) $line->discount_amount, 'amount' => (string) $line->amount])->values()->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->proposals->reject()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/treasury/positions/buffer`

- **Route Name**: `-`
- **Action**: `Modules\Treasury\Http\Controllers\CashPositionController@liquidityBuffer`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `company_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json($buffer)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->positionService->calculateLiquidityBuffer()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/treasury/positions/cash`

- **Route Name**: `treasury.positions.cash`
- **Action**: `Modules\Treasury\Http\Controllers\TreasuryBalanceController@position`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($this->liquidity->position(), 'Cash position')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->liquidity->position()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/treasury/positions/intraday`

- **Route Name**: `-`
- **Action**: `Modules\Treasury\Http\Controllers\CashPositionController@intraday`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `company_id`
  - `currency`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json($position)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->positionService->getIntradayPosition()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/treasury/reconciliations`

- **Route Name**: `-`
- **Action**: `Modules\Treasury\Http\Controllers\BankReconciliationController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Treasury\Http\Resources\BankReconciliationResource`
  - `id`: `$this->id`
  - `bank_account_id`: `$this->bank_account_id`
  - `reconciliation_number`: `$this->reconciliation_number`
  - `period_start_date`: `$this->period_start_date?->toDateString()`
  - `period_end_date`: `$this->period_end_date?->toDateString()`
  - `bank_statement_balance`: `(float) $this->bank_statement_balance`
  - `gl_book_balance`: `(float) $this->gl_book_balance`
  - `difference_amount`: `(float) $this->difference_amount`
  - `status`: `$this->status`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/treasury/reconciliations/auto-reconcile`

- **Route Name**: `-`
- **Action**: `Modules\Treasury\Http\Controllers\BankReconciliationController@runAutoReconciliation`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `bank_statement_id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Treasury\Http\Requests\RunReconciliationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `bank_statement_id`: `['required', 'uuid', $this->tenantOwns('bank_statements')]`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Treasury\Http\Resources\BankReconciliationResource`
  - `id`: `$this->id`
  - `bank_account_id`: `$this->bank_account_id`
  - `reconciliation_number`: `$this->reconciliation_number`
  - `period_start_date`: `$this->period_start_date?->toDateString()`
  - `period_end_date`: `$this->period_end_date?->toDateString()`
  - `bank_statement_balance`: `(float) $this->bank_statement_balance`
  - `gl_book_balance`: `(float) $this->gl_book_balance`
  - `difference_amount`: `(float) $this->difference_amount`
  - `status`: `$this->status`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->reconcileAction->execute()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/treasury/reconciliations/lines/{lineId}/match`

- **Route Name**: `-`
- **Action**: `Modules\Treasury\Http\Controllers\BankReconciliationController@matchManually`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `lineId`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `bank_reconciliation_id`: `['required', 'uuid']`
  - `matched_entity_type`: `['required', 'string']`
  - `matched_entity_id`: `['required', 'uuid']`
  - `allocated_amount`: `['nullable', 'numeric']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['message' => 'Statement line matched successfully.'])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->reconciliationService->matchManually()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/treasury/reconciliations/{id}/approve`

- **Route Name**: `-`
- **Action**: `Modules\Treasury\Http\Controllers\BankReconciliationController@approve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Treasury\Http\Resources\BankReconciliationResource`
  - `id`: `$this->id`
  - `bank_account_id`: `$this->bank_account_id`
  - `reconciliation_number`: `$this->reconciliation_number`
  - `period_start_date`: `$this->period_start_date?->toDateString()`
  - `period_end_date`: `$this->period_end_date?->toDateString()`
  - `bank_statement_balance`: `(float) $this->bank_statement_balance`
  - `gl_book_balance`: `(float) $this->gl_book_balance`
  - `difference_amount`: `(float) $this->difference_amount`
  - `status`: `$this->status`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->reconciliationService->approveReconciliation()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/treasury/recurring-items`

- **Route Name**: `treasury.recurring-items.index`
- **Action**: `Modules\Treasury\Http\Controllers\LiquidityForecastController@recurringItems`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Treasury\Http\Resources\RecurringCashItemResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `category`: `$this->category`
  - `direction`: `$this->direction`
  - `amount`: `(string) $this->amount`
  - `currency`: `$this->currency`
  - `frequency`: `$this->frequency`
  - `next_date`: `$this->next_date->toDateString()`
  - `end_date`: `$this->end_date?->toDateString()`
  - `is_active`: `(bool) $this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/treasury/recurring-items`

- **Route Name**: `treasury.recurring-items.store`
- **Action**: `Modules\Treasury\Http\Controllers\LiquidityForecastController@storeRecurringItem`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Treasury\Http\Requests\StoreRecurringCashItemRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `['required', 'string', 'max:150']`
    - `category`: `['sometimes', 'string', 'max:50']`
    - `direction`: `['required', Rule::in(['inflow', 'outflow'])]`
    - `amount`: `['required', 'numeric', 'gt:0', 'max:9999999999999', 'decimal:0,2']`
    - `currency`: `['required', 'string', 'size:3', 'alpha']`
    - `frequency`: `['required', Rule::in(RecurringCashItem::Frequencies)]`
    - `next_date`: `['required', 'date_format:Y-m-d']`
    - `end_date`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:next_date']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Treasury\Http\Resources\RecurringCashItemResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `category`: `$this->category`
  - `direction`: `$this->direction`
  - `amount`: `(string) $this->amount`
  - `currency`: `$this->currency`
  - `frequency`: `$this->frequency`
  - `next_date`: `$this->next_date->toDateString()`
  - `end_date`: `$this->end_date?->toDateString()`
  - `is_active`: `(bool) $this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/treasury/recurring-items/{id}`

- **Route Name**: `treasury.recurring-items.destroy`
- **Action**: `Modules\Treasury\Http\Controllers\LiquidityForecastController@destroyRecurringItem`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, 'Recurring cash item deleted')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/treasury/riba/batches`

- **Route Name**: `treasury.riba.index`
- **Action**: `Modules\Treasury\Http\Controllers\RibaPortfolioController@batches`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `status`: `['nullable', 'string', 'max:30']`
  - `bank_account_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($batches->values()->all(), 'Ri.Ba. batches', meta: ['total' => $page->total(), 'current_page' => $page->currentPage(), 'last_page' => $page->lastPage()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/treasury/riba/batches`

- **Route Name**: `treasury.riba.store`
- **Action**: `Modules\Treasury\Http\Controllers\RibaController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `bank_account_id`: `['required', 'uuid', $inTenant('bank_accounts')]`
  - `sia_code`: `['required', 'string', 'regex:/^[0-9A-Za-z]{5}$/']`
  - `batch_reference`: `['nullable', 'string', 'max:20']`
  - `receipts`: `['required', 'array', 'min:1']`
  - `receipts.*.invoice_id`: `['required', 'uuid', 'distinct', $inTenant('invoices')]`
  - `receipts.*.due_date`: `['required', 'date_format:Y-m-d']`
  - `receipts.*.amount`: `['nullable', 'numeric', 'gt:0']`
  - `receipts.*.debtor_abi`: `['nullable', 'regex:/^\d{5}$/']`
  - `receipts.*.debtor_cab`: `['nullable', 'regex:/^\d{5}$/']`

#### Response Schema (Status: 201, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->riba->createBatch()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/treasury/riba/batches/{id}`

- **Route Name**: `treasury.riba.show`
- **Action**: `Modules\Treasury\Http\Controllers\RibaController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($this->presentationOf($id)->load(['receipts', 'paymentBatch']), 'Ri.Ba. batch retrieved')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['receipts', 'paymentBatch']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/treasury/riba/batches/{id}/export`

- **Route Name**: `treasury.riba.export`
- **Action**: `Modules\Treasury\Http\Controllers\RibaController@export`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->riba->export()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/treasury/riba/batches/{id}/file`

- **Route Name**: `treasury.riba.file`
- **Action**: `Modules\Treasury\Http\Controllers\RibaController@file`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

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

### `GET|HEAD /api/v1/treasury/riba/portfolio`

- **Route Name**: `treasury.riba.portfolio`
- **Action**: `Modules\Treasury\Http\Controllers\RibaPortfolioController@portfolio`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `bank_account_id`: `['nullable', 'uuid']`
  - `due_from`: `['nullable', 'date_format:Y-m-d']`
  - `due_to`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:due_from']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(['by_status' => $byStatus, 'open_receipts' => $receipts->whereIn('status', ['pending', 'presented'])->map(static fn(RibaReceipt $receipt): array => ['id' => $receipt->id, 'payment_batch_id' => $receipt->payment_batch_id, 'invoice_id' => $receipt->invoice_id, 'receipt_number' => (int) $receipt->receipt_number, 'debtor_name' => $receipt->debtor_name, 'due_date' => CarbonImmutable::parse($receipt->due_date)->toDateString(), 'amount' => Decimal::round2((string) $receipt->amount)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/treasury/riba/receipts/{id}/paid`

- **Route Name**: `treasury.riba.paid`
- **Action**: `Modules\Treasury\Http\Controllers\RibaController@paid`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `paid_at`: `['required', 'date_format:Y-m-d']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->riba->markPaid()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/treasury/riba/receipts/{id}/unpaid`

- **Route Name**: `treasury.riba.unpaid`
- **Action**: `Modules\Treasury\Http\Controllers\RibaController@unpaid`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `reason`: `['required', 'string', 'max:255']`
  - `unpaid_at`: `['required', 'date_format:Y-m-d']`
  - `fee`: `['nullable', 'numeric', 'min:0']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->riba->markUnpaid()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/treasury/scadenzario`

- **Route Name**: `treasury.scadenzario`
- **Action**: `Modules\Treasury\Http\Controllers\ScadenzarioController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Treasury\Http\Requests\ScadenzarioRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `from`: `['nullable', 'date_format:Y-m-d']`
    - `to`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:from']`
    - `sources`: `['nullable', 'array']`
    - `sources.*`: `['string', Rule::in(self::Sources)]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($result['entries'], __('scadenzario.messages.listed'), meta: ['from' => $request->from()->toDateString(), 'to' => $request->to()->toDateString(), 'summary' => $result['summary'], 'truncated' => $result['truncated']])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->scadenzario->between()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/treasury/sdd/batches`

- **Route Name**: `treasury.sdd.batches.index`
- **Action**: `Modules\Treasury\Http\Controllers\SddCollectionController@listBatches`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `status`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Treasury\Http\Resources\SddCollectionBatchResource`
  - `id`: `$this->id`
  - `bank_account_id`: `$this->bank_account_id`
  - `batch_reference`: `$this->batch_reference`
  - `scheme`: `$this->scheme`
  - `collection_date`: `$this->collection_date->toDateString()`
  - `creditor_identifier`: `$this->creditor_identifier`
  - `cbi_cuc`: `$this->cbi_cuc`
  - `status`: `$this->status`
  - `currency`: `$this->currency`
  - `items_count`: `$this->items_count`
  - `total_amount`: `(string) $this->total_amount`
  - `message_id`: `$this->message_id`
  - `xml_sha256`: `$this->xml_sha256`
  - `prenotification_waived`: `$this->prenotification_waived`
  - `exported_at`: `$this->exported_at?->toIso8601String()`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `items`: `$this->whenLoaded('items', fn() => $this->items->map(static fn($item): array => ['id' => $item->id, 'mandate_id' => $item->mandate_id, 'receivable_item_id' => $item->receivable_item_id, 'amount' => (string) $item->amount, 'sequence_type' => $item->sequence_type, 'end_to_end_id' => $item->end_to_end_id, 'remittance_info' => $item->remittance_info, 'status' => $item->status, 'return_reason_code' => $item->return_reason_code, 'returned_at' => $item->returned_at?->toIso8601String()])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->batches->list()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/treasury/sdd/batches`

- **Route Name**: `treasury.sdd.batches.store`
- **Action**: `Modules\Treasury\Http\Controllers\SddCollectionController@storeBatch`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Treasury\Http\Requests\StoreSddBatchRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `bank_account_id`: `['required', 'uuid']`
    - `scheme`: `['required', 'string', Rule::in(SddMandate::SCHEMES)]`
    - `collection_date`: `['required', 'date']`
    - `receivable_item_ids`: `['required', 'array', 'min:1', 'max:5000']`
    - `receivable_item_ids.*`: `['required', 'uuid', 'distinct']`
    - `creditor_identifier`: `['nullable', 'string', 'max:35']`
    - `cbi_cuc`: `['nullable', 'string', 'size:8', 'alpha_num']`
    - `waive_prenotification`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Treasury\Http\Resources\SddCollectionBatchResource`
  - `id`: `$this->id`
  - `bank_account_id`: `$this->bank_account_id`
  - `batch_reference`: `$this->batch_reference`
  - `scheme`: `$this->scheme`
  - `collection_date`: `$this->collection_date->toDateString()`
  - `creditor_identifier`: `$this->creditor_identifier`
  - `cbi_cuc`: `$this->cbi_cuc`
  - `status`: `$this->status`
  - `currency`: `$this->currency`
  - `items_count`: `$this->items_count`
  - `total_amount`: `(string) $this->total_amount`
  - `message_id`: `$this->message_id`
  - `xml_sha256`: `$this->xml_sha256`
  - `prenotification_waived`: `$this->prenotification_waived`
  - `exported_at`: `$this->exported_at?->toIso8601String()`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `items`: `$this->whenLoaded('items', fn() => $this->items->map(static fn($item): array => ['id' => $item->id, 'mandate_id' => $item->mandate_id, 'receivable_item_id' => $item->receivable_item_id, 'amount' => (string) $item->amount, 'sequence_type' => $item->sequence_type, 'end_to_end_id' => $item->end_to_end_id, 'remittance_info' => $item->remittance_info, 'status' => $item->status, 'return_reason_code' => $item->return_reason_code, 'returned_at' => $item->returned_at?->toIso8601String()])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->batches->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/treasury/sdd/batches/{id}`

- **Route Name**: `treasury.sdd.batches.show`
- **Action**: `Modules\Treasury\Http\Controllers\SddCollectionController@showBatch`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Treasury\Http\Resources\SddCollectionBatchResource`
  - `id`: `$this->id`
  - `bank_account_id`: `$this->bank_account_id`
  - `batch_reference`: `$this->batch_reference`
  - `scheme`: `$this->scheme`
  - `collection_date`: `$this->collection_date->toDateString()`
  - `creditor_identifier`: `$this->creditor_identifier`
  - `cbi_cuc`: `$this->cbi_cuc`
  - `status`: `$this->status`
  - `currency`: `$this->currency`
  - `items_count`: `$this->items_count`
  - `total_amount`: `(string) $this->total_amount`
  - `message_id`: `$this->message_id`
  - `xml_sha256`: `$this->xml_sha256`
  - `prenotification_waived`: `$this->prenotification_waived`
  - `exported_at`: `$this->exported_at?->toIso8601String()`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `items`: `$this->whenLoaded('items', fn() => $this->items->map(static fn($item): array => ['id' => $item->id, 'mandate_id' => $item->mandate_id, 'receivable_item_id' => $item->receivable_item_id, 'amount' => (string) $item->amount, 'sequence_type' => $item->sequence_type, 'end_to_end_id' => $item->end_to_end_id, 'remittance_info' => $item->remittance_info, 'status' => $item->status, 'return_reason_code' => $item->return_reason_code, 'returned_at' => $item->returned_at?->toIso8601String()])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'items'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/treasury/sdd/batches/{id}/cancel`

- **Route Name**: `treasury.sdd.batches.cancel`
- **Action**: `Modules\Treasury\Http\Controllers\SddCollectionController@cancelBatch`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Treasury\Http\Resources\SddCollectionBatchResource`
  - `id`: `$this->id`
  - `bank_account_id`: `$this->bank_account_id`
  - `batch_reference`: `$this->batch_reference`
  - `scheme`: `$this->scheme`
  - `collection_date`: `$this->collection_date->toDateString()`
  - `creditor_identifier`: `$this->creditor_identifier`
  - `cbi_cuc`: `$this->cbi_cuc`
  - `status`: `$this->status`
  - `currency`: `$this->currency`
  - `items_count`: `$this->items_count`
  - `total_amount`: `(string) $this->total_amount`
  - `message_id`: `$this->message_id`
  - `xml_sha256`: `$this->xml_sha256`
  - `prenotification_waived`: `$this->prenotification_waived`
  - `exported_at`: `$this->exported_at?->toIso8601String()`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `items`: `$this->whenLoaded('items', fn() => $this->items->map(static fn($item): array => ['id' => $item->id, 'mandate_id' => $item->mandate_id, 'receivable_item_id' => $item->receivable_item_id, 'amount' => (string) $item->amount, 'sequence_type' => $item->sequence_type, 'end_to_end_id' => $item->end_to_end_id, 'remittance_info' => $item->remittance_info, 'status' => $item->status, 'return_reason_code' => $item->return_reason_code, 'returned_at' => $item->returned_at?->toIso8601String()])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->batches->cancel()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/treasury/sdd/batches/{id}/download`

- **Route Name**: `treasury.sdd.batches.download`
- **Action**: `Modules\Treasury\Http\Controllers\SddCollectionController@downloadBatch`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($batch->xml_content === null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/treasury/sdd/batches/{id}/export`

- **Route Name**: `treasury.sdd.batches.export`
- **Action**: `Modules\Treasury\Http\Controllers\SddCollectionController@exportBatch`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Treasury\Http\Resources\SddCollectionBatchResource`
  - `id`: `$this->id`
  - `bank_account_id`: `$this->bank_account_id`
  - `batch_reference`: `$this->batch_reference`
  - `scheme`: `$this->scheme`
  - `collection_date`: `$this->collection_date->toDateString()`
  - `creditor_identifier`: `$this->creditor_identifier`
  - `cbi_cuc`: `$this->cbi_cuc`
  - `status`: `$this->status`
  - `currency`: `$this->currency`
  - `items_count`: `$this->items_count`
  - `total_amount`: `(string) $this->total_amount`
  - `message_id`: `$this->message_id`
  - `xml_sha256`: `$this->xml_sha256`
  - `prenotification_waived`: `$this->prenotification_waived`
  - `exported_at`: `$this->exported_at?->toIso8601String()`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `items`: `$this->whenLoaded('items', fn() => $this->items->map(static fn($item): array => ['id' => $item->id, 'mandate_id' => $item->mandate_id, 'receivable_item_id' => $item->receivable_item_id, 'amount' => (string) $item->amount, 'sequence_type' => $item->sequence_type, 'end_to_end_id' => $item->end_to_end_id, 'remittance_info' => $item->remittance_info, 'status' => $item->status, 'return_reason_code' => $item->return_reason_code, 'returned_at' => $item->returned_at?->toIso8601String()])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->batches->export()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/treasury/sdd/batches/{id}/settle`

- **Route Name**: `treasury.sdd.batches.settle`
- **Action**: `Modules\Treasury\Http\Controllers\SddCollectionController@settleBatch`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Treasury\Http\Requests\SddSettleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `value_date`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Treasury\Http\Resources\SddCollectionBatchResource`
  - `id`: `$this->id`
  - `bank_account_id`: `$this->bank_account_id`
  - `batch_reference`: `$this->batch_reference`
  - `scheme`: `$this->scheme`
  - `collection_date`: `$this->collection_date->toDateString()`
  - `creditor_identifier`: `$this->creditor_identifier`
  - `cbi_cuc`: `$this->cbi_cuc`
  - `status`: `$this->status`
  - `currency`: `$this->currency`
  - `items_count`: `$this->items_count`
  - `total_amount`: `(string) $this->total_amount`
  - `message_id`: `$this->message_id`
  - `xml_sha256`: `$this->xml_sha256`
  - `prenotification_waived`: `$this->prenotification_waived`
  - `exported_at`: `$this->exported_at?->toIso8601String()`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `items`: `$this->whenLoaded('items', fn() => $this->items->map(static fn($item): array => ['id' => $item->id, 'mandate_id' => $item->mandate_id, 'receivable_item_id' => $item->receivable_item_id, 'amount' => (string) $item->amount, 'sequence_type' => $item->sequence_type, 'end_to_end_id' => $item->end_to_end_id, 'remittance_info' => $item->remittance_info, 'status' => $item->status, 'return_reason_code' => $item->return_reason_code, 'returned_at' => $item->returned_at?->toIso8601String()])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->batches->settle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/treasury/sdd/batches/{id}/submit`

- **Route Name**: `treasury.sdd.batches.submit`
- **Action**: `Modules\Treasury\Http\Controllers\SddCollectionController@submitBatch`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Treasury\Http\Resources\SddCollectionBatchResource`
  - `id`: `$this->id`
  - `bank_account_id`: `$this->bank_account_id`
  - `batch_reference`: `$this->batch_reference`
  - `scheme`: `$this->scheme`
  - `collection_date`: `$this->collection_date->toDateString()`
  - `creditor_identifier`: `$this->creditor_identifier`
  - `cbi_cuc`: `$this->cbi_cuc`
  - `status`: `$this->status`
  - `currency`: `$this->currency`
  - `items_count`: `$this->items_count`
  - `total_amount`: `(string) $this->total_amount`
  - `message_id`: `$this->message_id`
  - `xml_sha256`: `$this->xml_sha256`
  - `prenotification_waived`: `$this->prenotification_waived`
  - `exported_at`: `$this->exported_at?->toIso8601String()`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `items`: `$this->whenLoaded('items', fn() => $this->items->map(static fn($item): array => ['id' => $item->id, 'mandate_id' => $item->mandate_id, 'receivable_item_id' => $item->receivable_item_id, 'amount' => (string) $item->amount, 'sequence_type' => $item->sequence_type, 'end_to_end_id' => $item->end_to_end_id, 'remittance_info' => $item->remittance_info, 'status' => $item->status, 'return_reason_code' => $item->return_reason_code, 'returned_at' => $item->returned_at?->toIso8601String()])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->batches->submit()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/treasury/sdd/candidates`

- **Route Name**: `treasury.sdd.candidates`
- **Action**: `Modules\Treasury\Http\Controllers\SddCollectionController@candidates`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Treasury\Http\Requests\SddCandidatesRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `collection_date`: `['required', 'date']`
    - `scheme`: `['required', 'string', Rule::in(SddMandate::SCHEMES)]`
    - `customer_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(array_map(static fn(array $row): array => ['receivable_item_id' => $row['receivable']->id, 'customer_id' => $row['receivable']->customer_id, 'document_number' => $row['receivable']->document_number, 'due_date' => $row['receivable']->due_date->toDateString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->notifications->candidates()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/treasury/sdd/mandates`

- **Route Name**: `treasury.sdd.mandates.index`
- **Action**: `Modules\Treasury\Http\Controllers\SddMandateController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `status`
  - `scheme`
  - `customer_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Treasury\Http\Resources\SddMandateResource`
  - `id`: `$this->id`
  - `customer_id`: `$this->customer_id`
  - `bank_account_id`: `$this->bank_account_id`
  - `mandate_reference`: `$this->mandate_reference`
  - `scheme`: `$this->scheme`
  - `sequence_mode`: `$this->sequence_mode`
  - `next_sequence_type`: `(new SddSequenceResolver())->resolve($this->resource)`
  - `status`: `$this->status`
  - `signature_date`: `$this->signature_date->toDateString()`
  - `valid_until`: `$this->valid_until?->toDateString()`
  - `debtor_name`: `$this->debtor_name`
  - `debtor_iban`: `$this->debtor_iban`
  - `debtor_bic`: `$this->debtor_bic`
  - `creditor_identifier`: `$this->creditor_identifier`
  - `notice_days`: `$this->notice_days`
  - `collections_count`: `$this->collections_count`
  - `first_submitted_at`: `$this->first_submitted_at?->toIso8601String()`
  - `last_collection_date`: `$this->last_collection_date?->toDateString()`
  - `previous_mandate_reference`: `$this->previous_mandate_reference`
  - `previous_debtor_iban`: `$this->previous_debtor_iban`
  - `amendment_count`: `$this->amendment_count`
  - `seda_status`: `$this->seda_status`
  - `document_name`: `$this->document_name`
  - `has_document`: `$this->document_path !== null`
  - `suspended_at`: `$this->suspended_at?->toIso8601String()`
  - `revoked_at`: `$this->revoked_at?->toIso8601String()`
  - `revocation_reason`: `$this->revocation_reason`
  - `events`: `$this->whenLoaded('events', fn() => $this->events->map(static fn($event): array => ['id' => $event->id, 'event' => $event->event, 'payload' => $event->payload, 'actor_id' => $event->actor_id, 'occurred_at' => $event->occurred_at->toIso8601String()])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->mandates->list()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/treasury/sdd/mandates`

- **Route Name**: `treasury.sdd.mandates.store`
- **Action**: `Modules\Treasury\Http\Controllers\SddMandateController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Treasury\Http\Requests\StoreSddMandateRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `customer_id`: `['required', 'uuid']`
    - `bank_account_id`: `['nullable', 'uuid']`
    - `mandate_reference`: `['required', 'string', 'max:35', 'regex:/^[A-Za-z0-9+?\/\-:().,\' ]+$/']`
    - `scheme`: `['required', 'string', Rule::in(SddMandate::SCHEMES)]`
    - `sequence_mode`: `['nullable', 'string', Rule::in([SddMandate::RECURRENT, SddMandate::ONE_OFF])]`
    - `signature_date`: `['required', 'date', 'before_or_equal:today']`
    - `valid_until`: `['nullable', 'date', 'after:signature_date']`
    - `debtor_name`: `['required', 'string', 'max:70']`
    - `debtor_iban`: `['required', 'string', 'max:42']`
    - `debtor_bic`: `['nullable', 'string', 'regex:/^[A-Za-z]{6}[A-Za-z2-9][A-Na-np-z0-9]([A-Za-z0-9]{3})?$/']`
    - `creditor_identifier`: `['nullable', 'string', 'max:35']`
    - `notice_days`: `['nullable', 'integer', 'between:1,60']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Treasury\Http\Resources\SddMandateResource`
  - `id`: `$this->id`
  - `customer_id`: `$this->customer_id`
  - `bank_account_id`: `$this->bank_account_id`
  - `mandate_reference`: `$this->mandate_reference`
  - `scheme`: `$this->scheme`
  - `sequence_mode`: `$this->sequence_mode`
  - `next_sequence_type`: `(new SddSequenceResolver())->resolve($this->resource)`
  - `status`: `$this->status`
  - `signature_date`: `$this->signature_date->toDateString()`
  - `valid_until`: `$this->valid_until?->toDateString()`
  - `debtor_name`: `$this->debtor_name`
  - `debtor_iban`: `$this->debtor_iban`
  - `debtor_bic`: `$this->debtor_bic`
  - `creditor_identifier`: `$this->creditor_identifier`
  - `notice_days`: `$this->notice_days`
  - `collections_count`: `$this->collections_count`
  - `first_submitted_at`: `$this->first_submitted_at?->toIso8601String()`
  - `last_collection_date`: `$this->last_collection_date?->toDateString()`
  - `previous_mandate_reference`: `$this->previous_mandate_reference`
  - `previous_debtor_iban`: `$this->previous_debtor_iban`
  - `amendment_count`: `$this->amendment_count`
  - `seda_status`: `$this->seda_status`
  - `document_name`: `$this->document_name`
  - `has_document`: `$this->document_path !== null`
  - `suspended_at`: `$this->suspended_at?->toIso8601String()`
  - `revoked_at`: `$this->revoked_at?->toIso8601String()`
  - `revocation_reason`: `$this->revocation_reason`
  - `events`: `$this->whenLoaded('events', fn() => $this->events->map(static fn($event): array => ['id' => $event->id, 'event' => $event->event, 'payload' => $event->payload, 'actor_id' => $event->actor_id, 'occurred_at' => $event->occurred_at->toIso8601String()])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->mandates->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/treasury/sdd/mandates/expire`

- **Route Name**: `treasury.sdd.mandates.expire`
- **Action**: `Modules\Treasury\Http\Controllers\SddMandateController@expire`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['expired' => $this->mandates->expireStale()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->mandates->expireStale()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/treasury/sdd/mandates/{id}`

- **Route Name**: `treasury.sdd.mandates.show`
- **Action**: `Modules\Treasury\Http\Controllers\SddMandateController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Treasury\Http\Resources\SddMandateResource`
  - `id`: `$this->id`
  - `customer_id`: `$this->customer_id`
  - `bank_account_id`: `$this->bank_account_id`
  - `mandate_reference`: `$this->mandate_reference`
  - `scheme`: `$this->scheme`
  - `sequence_mode`: `$this->sequence_mode`
  - `next_sequence_type`: `(new SddSequenceResolver())->resolve($this->resource)`
  - `status`: `$this->status`
  - `signature_date`: `$this->signature_date->toDateString()`
  - `valid_until`: `$this->valid_until?->toDateString()`
  - `debtor_name`: `$this->debtor_name`
  - `debtor_iban`: `$this->debtor_iban`
  - `debtor_bic`: `$this->debtor_bic`
  - `creditor_identifier`: `$this->creditor_identifier`
  - `notice_days`: `$this->notice_days`
  - `collections_count`: `$this->collections_count`
  - `first_submitted_at`: `$this->first_submitted_at?->toIso8601String()`
  - `last_collection_date`: `$this->last_collection_date?->toDateString()`
  - `previous_mandate_reference`: `$this->previous_mandate_reference`
  - `previous_debtor_iban`: `$this->previous_debtor_iban`
  - `amendment_count`: `$this->amendment_count`
  - `seda_status`: `$this->seda_status`
  - `document_name`: `$this->document_name`
  - `has_document`: `$this->document_path !== null`
  - `suspended_at`: `$this->suspended_at?->toIso8601String()`
  - `revoked_at`: `$this->revoked_at?->toIso8601String()`
  - `revocation_reason`: `$this->revocation_reason`
  - `events`: `$this->whenLoaded('events', fn() => $this->events->map(static fn($event): array => ['id' => $event->id, 'event' => $event->event, 'payload' => $event->payload, 'actor_id' => $event->actor_id, 'occurred_at' => $event->occurred_at->toIso8601String()])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'events'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/treasury/sdd/mandates/{id}`

- **Route Name**: `treasury.sdd.mandates.update`
- **Action**: `Modules\Treasury\Http\Controllers\SddMandateController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Treasury\Http\Requests\AmendSddMandateRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `mandate_reference`: `['nullable', 'string', 'max:35', 'regex:/^[A-Za-z0-9+?\/\-:().,\' ]+$/']`
    - `debtor_name`: `['nullable', 'string', 'max:70']`
    - `debtor_iban`: `['nullable', 'string', 'max:42']`
    - `debtor_bic`: `['nullable', 'string', 'regex:/^[A-Za-z]{6}[A-Za-z2-9][A-Na-np-z0-9]([A-Za-z0-9]{3})?$/']`
    - `notice_days`: `['nullable', 'integer', 'between:1,60']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Treasury\Http\Resources\SddMandateResource`
  - `id`: `$this->id`
  - `customer_id`: `$this->customer_id`
  - `bank_account_id`: `$this->bank_account_id`
  - `mandate_reference`: `$this->mandate_reference`
  - `scheme`: `$this->scheme`
  - `sequence_mode`: `$this->sequence_mode`
  - `next_sequence_type`: `(new SddSequenceResolver())->resolve($this->resource)`
  - `status`: `$this->status`
  - `signature_date`: `$this->signature_date->toDateString()`
  - `valid_until`: `$this->valid_until?->toDateString()`
  - `debtor_name`: `$this->debtor_name`
  - `debtor_iban`: `$this->debtor_iban`
  - `debtor_bic`: `$this->debtor_bic`
  - `creditor_identifier`: `$this->creditor_identifier`
  - `notice_days`: `$this->notice_days`
  - `collections_count`: `$this->collections_count`
  - `first_submitted_at`: `$this->first_submitted_at?->toIso8601String()`
  - `last_collection_date`: `$this->last_collection_date?->toDateString()`
  - `previous_mandate_reference`: `$this->previous_mandate_reference`
  - `previous_debtor_iban`: `$this->previous_debtor_iban`
  - `amendment_count`: `$this->amendment_count`
  - `seda_status`: `$this->seda_status`
  - `document_name`: `$this->document_name`
  - `has_document`: `$this->document_path !== null`
  - `suspended_at`: `$this->suspended_at?->toIso8601String()`
  - `revoked_at`: `$this->revoked_at?->toIso8601String()`
  - `revocation_reason`: `$this->revocation_reason`
  - `events`: `$this->whenLoaded('events', fn() => $this->events->map(static fn($event): array => ['id' => $event->id, 'event' => $event->event, 'payload' => $event->payload, 'actor_id' => $event->actor_id, 'occurred_at' => $event->occurred_at->toIso8601String()])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'events'`
- **Service / Action Calls**: `$this->mandates->amend()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/treasury/sdd/mandates/{id}/document`

- **Route Name**: `treasury.sdd.mandates.document.store`
- **Action**: `Modules\Treasury\Http\Controllers\SddMandateController@attachDocument`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Treasury\Http\Requests\SddMandateDocumentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `document`: `['required', 'file', 'mimes:pdf,png,jpg,jpeg', 'max:10240']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Treasury\Http\Resources\SddMandateResource`
  - `id`: `$this->id`
  - `customer_id`: `$this->customer_id`
  - `bank_account_id`: `$this->bank_account_id`
  - `mandate_reference`: `$this->mandate_reference`
  - `scheme`: `$this->scheme`
  - `sequence_mode`: `$this->sequence_mode`
  - `next_sequence_type`: `(new SddSequenceResolver())->resolve($this->resource)`
  - `status`: `$this->status`
  - `signature_date`: `$this->signature_date->toDateString()`
  - `valid_until`: `$this->valid_until?->toDateString()`
  - `debtor_name`: `$this->debtor_name`
  - `debtor_iban`: `$this->debtor_iban`
  - `debtor_bic`: `$this->debtor_bic`
  - `creditor_identifier`: `$this->creditor_identifier`
  - `notice_days`: `$this->notice_days`
  - `collections_count`: `$this->collections_count`
  - `first_submitted_at`: `$this->first_submitted_at?->toIso8601String()`
  - `last_collection_date`: `$this->last_collection_date?->toDateString()`
  - `previous_mandate_reference`: `$this->previous_mandate_reference`
  - `previous_debtor_iban`: `$this->previous_debtor_iban`
  - `amendment_count`: `$this->amendment_count`
  - `seda_status`: `$this->seda_status`
  - `document_name`: `$this->document_name`
  - `has_document`: `$this->document_path !== null`
  - `suspended_at`: `$this->suspended_at?->toIso8601String()`
  - `revoked_at`: `$this->revoked_at?->toIso8601String()`
  - `revocation_reason`: `$this->revocation_reason`
  - `events`: `$this->whenLoaded('events', fn() => $this->events->map(static fn($event): array => ['id' => $event->id, 'event' => $event->event, 'payload' => $event->payload, 'actor_id' => $event->actor_id, 'occurred_at' => $event->occurred_at->toIso8601String()])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'events'`
- **Service / Action Calls**: `$this->mandates->attachDocument()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/treasury/sdd/mandates/{id}/document`

- **Route Name**: `treasury.sdd.mandates.document.show`
- **Action**: `Modules\Treasury\Http\Controllers\SddMandateController@document`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($mandate->document_path === null || !Storage::disk('local')->exists($mandate->document_path))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/treasury/sdd/mandates/{id}/reactivate`

- **Route Name**: `treasury.sdd.mandates.reactivate`
- **Action**: `Modules\Treasury\Http\Controllers\SddMandateController@reactivate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Treasury\Http\Resources\SddMandateResource`
  - `id`: `$this->id`
  - `customer_id`: `$this->customer_id`
  - `bank_account_id`: `$this->bank_account_id`
  - `mandate_reference`: `$this->mandate_reference`
  - `scheme`: `$this->scheme`
  - `sequence_mode`: `$this->sequence_mode`
  - `next_sequence_type`: `(new SddSequenceResolver())->resolve($this->resource)`
  - `status`: `$this->status`
  - `signature_date`: `$this->signature_date->toDateString()`
  - `valid_until`: `$this->valid_until?->toDateString()`
  - `debtor_name`: `$this->debtor_name`
  - `debtor_iban`: `$this->debtor_iban`
  - `debtor_bic`: `$this->debtor_bic`
  - `creditor_identifier`: `$this->creditor_identifier`
  - `notice_days`: `$this->notice_days`
  - `collections_count`: `$this->collections_count`
  - `first_submitted_at`: `$this->first_submitted_at?->toIso8601String()`
  - `last_collection_date`: `$this->last_collection_date?->toDateString()`
  - `previous_mandate_reference`: `$this->previous_mandate_reference`
  - `previous_debtor_iban`: `$this->previous_debtor_iban`
  - `amendment_count`: `$this->amendment_count`
  - `seda_status`: `$this->seda_status`
  - `document_name`: `$this->document_name`
  - `has_document`: `$this->document_path !== null`
  - `suspended_at`: `$this->suspended_at?->toIso8601String()`
  - `revoked_at`: `$this->revoked_at?->toIso8601String()`
  - `revocation_reason`: `$this->revocation_reason`
  - `events`: `$this->whenLoaded('events', fn() => $this->events->map(static fn($event): array => ['id' => $event->id, 'event' => $event->event, 'payload' => $event->payload, 'actor_id' => $event->actor_id, 'occurred_at' => $event->occurred_at->toIso8601String()])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'events'`
- **Service / Action Calls**: `$this->mandates->reactivate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/treasury/sdd/mandates/{id}/revoke`

- **Route Name**: `treasury.sdd.mandates.revoke`
- **Action**: `Modules\Treasury\Http\Controllers\SddMandateController@revoke`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Treasury\Http\Requests\SddReasonRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['required', 'string', 'max:255']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Treasury\Http\Resources\SddMandateResource`
  - `id`: `$this->id`
  - `customer_id`: `$this->customer_id`
  - `bank_account_id`: `$this->bank_account_id`
  - `mandate_reference`: `$this->mandate_reference`
  - `scheme`: `$this->scheme`
  - `sequence_mode`: `$this->sequence_mode`
  - `next_sequence_type`: `(new SddSequenceResolver())->resolve($this->resource)`
  - `status`: `$this->status`
  - `signature_date`: `$this->signature_date->toDateString()`
  - `valid_until`: `$this->valid_until?->toDateString()`
  - `debtor_name`: `$this->debtor_name`
  - `debtor_iban`: `$this->debtor_iban`
  - `debtor_bic`: `$this->debtor_bic`
  - `creditor_identifier`: `$this->creditor_identifier`
  - `notice_days`: `$this->notice_days`
  - `collections_count`: `$this->collections_count`
  - `first_submitted_at`: `$this->first_submitted_at?->toIso8601String()`
  - `last_collection_date`: `$this->last_collection_date?->toDateString()`
  - `previous_mandate_reference`: `$this->previous_mandate_reference`
  - `previous_debtor_iban`: `$this->previous_debtor_iban`
  - `amendment_count`: `$this->amendment_count`
  - `seda_status`: `$this->seda_status`
  - `document_name`: `$this->document_name`
  - `has_document`: `$this->document_path !== null`
  - `suspended_at`: `$this->suspended_at?->toIso8601String()`
  - `revoked_at`: `$this->revoked_at?->toIso8601String()`
  - `revocation_reason`: `$this->revocation_reason`
  - `events`: `$this->whenLoaded('events', fn() => $this->events->map(static fn($event): array => ['id' => $event->id, 'event' => $event->event, 'payload' => $event->payload, 'actor_id' => $event->actor_id, 'occurred_at' => $event->occurred_at->toIso8601String()])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'events'`
- **Service / Action Calls**: `$this->mandates->revoke()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/treasury/sdd/mandates/{id}/seda`

- **Route Name**: `treasury.sdd.mandates.seda`
- **Action**: `Modules\Treasury\Http\Controllers\SddMandateController@requestSeda`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Treasury\Http\Requests\SddSedaRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `type`: `['required', 'string', Rule::in([SedaMessage::ACTIVATION, SedaMessage::MODIFICATION, SedaMessage::CANCELLATION])]`
    - `reason`: `['nullable', 'string', 'max:105']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Treasury\Http\Resources\SedaMessageResource`
  - `id`: `$this->id`
  - `mandate_id`: `$this->mandate_id`
  - `direction`: `$this->direction`
  - `message_type`: `$this->message_type`
  - `status`: `$this->status`
  - `reference`: `$this->reference`
  - `response_code`: `$this->response_code`
  - `processed_at`: `$this->processed_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->seda->request()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/treasury/sdd/mandates/{id}/suspend`

- **Route Name**: `treasury.sdd.mandates.suspend`
- **Action**: `Modules\Treasury\Http\Controllers\SddMandateController@suspend`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Treasury\Http\Requests\SddReasonRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['required', 'string', 'max:255']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Treasury\Http\Resources\SddMandateResource`
  - `id`: `$this->id`
  - `customer_id`: `$this->customer_id`
  - `bank_account_id`: `$this->bank_account_id`
  - `mandate_reference`: `$this->mandate_reference`
  - `scheme`: `$this->scheme`
  - `sequence_mode`: `$this->sequence_mode`
  - `next_sequence_type`: `(new SddSequenceResolver())->resolve($this->resource)`
  - `status`: `$this->status`
  - `signature_date`: `$this->signature_date->toDateString()`
  - `valid_until`: `$this->valid_until?->toDateString()`
  - `debtor_name`: `$this->debtor_name`
  - `debtor_iban`: `$this->debtor_iban`
  - `debtor_bic`: `$this->debtor_bic`
  - `creditor_identifier`: `$this->creditor_identifier`
  - `notice_days`: `$this->notice_days`
  - `collections_count`: `$this->collections_count`
  - `first_submitted_at`: `$this->first_submitted_at?->toIso8601String()`
  - `last_collection_date`: `$this->last_collection_date?->toDateString()`
  - `previous_mandate_reference`: `$this->previous_mandate_reference`
  - `previous_debtor_iban`: `$this->previous_debtor_iban`
  - `amendment_count`: `$this->amendment_count`
  - `seda_status`: `$this->seda_status`
  - `document_name`: `$this->document_name`
  - `has_document`: `$this->document_path !== null`
  - `suspended_at`: `$this->suspended_at?->toIso8601String()`
  - `revoked_at`: `$this->revoked_at?->toIso8601String()`
  - `revocation_reason`: `$this->revocation_reason`
  - `events`: `$this->whenLoaded('events', fn() => $this->events->map(static fn($event): array => ['id' => $event->id, 'event' => $event->event, 'payload' => $event->payload, 'actor_id' => $event->actor_id, 'occurred_at' => $event->occurred_at->toIso8601String()])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'events'`
- **Service / Action Calls**: `$this->mandates->suspend()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/treasury/sdd/prenotifications`

- **Route Name**: `treasury.sdd.prenotifications.index`
- **Action**: `Modules\Treasury\Http\Controllers\SddCollectionController@prenotifications`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `mandate_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Treasury\Http\Resources\SddPreNotificationResource`
  - `id`: `$this->id`
  - `mandate_id`: `$this->mandate_id`
  - `receivable_item_id`: `$this->receivable_item_id`
  - `mandate_reference`: `$this->mandate_reference`
  - `amount`: `(string) $this->amount`
  - `currency`: `$this->currency`
  - `collection_date`: `$this->collection_date->toDateString()`
  - `channel`: `$this->channel`
  - `recipient`: `$this->recipient`
  - `status`: `$this->status`
  - `notice_days`: `$this->notice_days`
  - `error`: `$this->error`
  - `notified_at`: `$this->notified_at->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->notifications->history()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/treasury/sdd/prenotifications`

- **Route Name**: `treasury.sdd.prenotifications.store`
- **Action**: `Modules\Treasury\Http\Controllers\SddCollectionController@notify`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Treasury\Http\Requests\StoreSddPreNotificationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `receivable_item_id`: `['required', 'uuid']`
    - `collection_date`: `['required', 'date', 'after:today']`
    - `channel`: `['nullable', 'string', Rule::in([SddPreNotification::CHANNEL_EMAIL, SddPreNotification::CHANNEL_DOCUMENT])]`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Treasury\Http\Resources\SddPreNotificationResource`
  - `id`: `$this->id`
  - `mandate_id`: `$this->mandate_id`
  - `receivable_item_id`: `$this->receivable_item_id`
  - `mandate_reference`: `$this->mandate_reference`
  - `amount`: `(string) $this->amount`
  - `currency`: `$this->currency`
  - `collection_date`: `$this->collection_date->toDateString()`
  - `channel`: `$this->channel`
  - `recipient`: `$this->recipient`
  - `status`: `$this->status`
  - `notice_days`: `$this->notice_days`
  - `error`: `$this->error`
  - `notified_at`: `$this->notified_at->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->notifications->notifyReceivable()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/treasury/sdd/prenotifications/generate`

- **Route Name**: `treasury.sdd.prenotifications.generate`
- **Action**: `Modules\Treasury\Http\Controllers\SddCollectionController@generateNotifications`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Treasury\Http\Requests\GenerateSddPreNotificationsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `collection_date`: `['required', 'date', 'after:today']`
    - `scheme`: `['required', 'string', Rule::in(SddMandate::SCHEMES)]`
    - `channel`: `['nullable', 'string', Rule::in([SddPreNotification::CHANNEL_EMAIL, SddPreNotification::CHANNEL_DOCUMENT])]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($result, __('treasury_sdd.messages.prenotifications_generated'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->notifications->notifyAll()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/treasury/sdd/returns`

- **Route Name**: `treasury.sdd.returns.index`
- **Action**: `Modules\Treasury\Http\Controllers\SddCollectionController@listReturns`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Treasury\Http\Resources\SddReturnEventResource`
  - `id`: `$this->id`
  - `collection_item_id`: `$this->sdd_collection_item_id`
  - `mandate_id`: `$this->mandate_id`
  - `receivable_item_id`: `$this->receivable_item_id`
  - `reason_code`: `$this->reason_code`
  - `reason_description`: `$this->reason_description`
  - `amount`: `(string) $this->amount`
  - `bank_fee`: `(string) $this->bank_fee`
  - `source_file`: `$this->source_file`
  - `mandate_action`: `$this->mandate_action`
  - `reversal_journal_id`: `$this->reversal_journal_id`
  - `processed_at`: `$this->processed_at->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/treasury/sdd/returns`

- **Route Name**: `treasury.sdd.returns.store`
- **Action**: `Modules\Treasury\Http\Controllers\SddCollectionController@storeReturn`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Treasury\Http\Requests\StoreSddReturnRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `collection_item_id`: `['required', 'uuid']`
    - `reason_code`: `['required', 'string', 'regex:/^[A-Z]{2}\d{2}$/']`
    - `description`: `['nullable', 'string', 'max:255']`
    - `bank_fee`: `['nullable', 'numeric', 'min:0']`
    - `value_date`: `['nullable', 'date']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Treasury\Http\Resources\SddReturnEventResource`
  - `id`: `$this->id`
  - `collection_item_id`: `$this->sdd_collection_item_id`
  - `mandate_id`: `$this->mandate_id`
  - `receivable_item_id`: `$this->receivable_item_id`
  - `reason_code`: `$this->reason_code`
  - `reason_description`: `$this->reason_description`
  - `amount`: `(string) $this->amount`
  - `bank_fee`: `(string) $this->bank_fee`
  - `source_file`: `$this->source_file`
  - `mandate_action`: `$this->mandate_action`
  - `reversal_journal_id`: `$this->reversal_journal_id`
  - `processed_at`: `$this->processed_at->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->returns->record()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/treasury/sdd/returns/import`

- **Route Name**: `treasury.sdd.returns.import`
- **Action**: `Modules\Treasury\Http\Controllers\SddCollectionController@importReturns`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Treasury\Http\Requests\SddReturnImportRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `file`: `['required', 'file', 'mimes:xml,txt', 'max:10240']`
    - `bank_fee`: `['nullable', 'numeric', 'min:0']`
    - `value_date`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Treasury\Http\Resources\SddReturnEventResource`
  - `id`: `$this->id`
  - `collection_item_id`: `$this->sdd_collection_item_id`
  - `mandate_id`: `$this->mandate_id`
  - `receivable_item_id`: `$this->receivable_item_id`
  - `reason_code`: `$this->reason_code`
  - `reason_description`: `$this->reason_description`
  - `amount`: `(string) $this->amount`
  - `bank_fee`: `(string) $this->bank_fee`
  - `source_file`: `$this->source_file`
  - `mandate_action`: `$this->mandate_action`
  - `reversal_journal_id`: `$this->reversal_journal_id`
  - `processed_at`: `$this->processed_at->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->returns->import()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/treasury/sdd/seda-messages`

- **Route Name**: `treasury.sdd.seda-messages.index`
- **Action**: `Modules\Treasury\Http\Controllers\SddMandateController@sedaMessages`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `mandate_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Treasury\Http\Resources\SedaMessageResource`
  - `id`: `$this->id`
  - `mandate_id`: `$this->mandate_id`
  - `direction`: `$this->direction`
  - `message_type`: `$this->message_type`
  - `status`: `$this->status`
  - `reference`: `$this->reference`
  - `response_code`: `$this->response_code`
  - `processed_at`: `$this->processed_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->seda->history()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/treasury/sdd/seda-messages/{id}/download`

- **Route Name**: `treasury.sdd.seda-messages.download`
- **Action**: `Modules\Treasury\Http\Controllers\SddMandateController@downloadSeda`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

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

### `POST /api/v1/treasury/sdd/seda-responses`

- **Route Name**: `treasury.sdd.seda-responses`
- **Action**: `Modules\Treasury\Http\Controllers\SddMandateController@importSedaResponse`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Treasury\Http\Requests\SddSedaResponseRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `file`: `['required_without:message_id', 'nullable', 'file', 'mimes:xml,txt', 'max:10240']`
    - `message_id`: `['required_without:file', 'nullable', 'uuid']`
    - `accepted`: `['required_with:message_id', 'boolean']`
    - `code`: `['nullable', 'string', 'max:8']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Treasury\Http\Resources\SedaMessageResource`
  - `id`: `$this->id`
  - `mandate_id`: `$this->mandate_id`
  - `direction`: `$this->direction`
  - `message_type`: `$this->message_type`
  - `status`: `$this->status`
  - `reference`: `$this->reference`
  - `response_code`: `$this->response_code`
  - `processed_at`: `$this->processed_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->seda->importResponse()`, `$this->seda->settle()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->hasFile('file'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/treasury/smart-reconciliation/lines`

- **Route Name**: `treasury.smart-reconciliation.lines`
- **Action**: `Modules\Treasury\Http\Controllers\SmartReconciliationController@lines`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `with_proposals`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Treasury\Http\Requests\SmartReconciliationLinesRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `status`: `['sometimes', Rule::in(['open', 'reconciled', 'all'])]`
    - `direction`: `['sometimes', Rule::in(['credit', 'debit'])]`
    - `statement_id`: `['sometimes', 'uuid']`
    - `search`: `['sometimes', 'string', 'max:100']`
    - `min_confidence`: `['sometimes', 'integer', 'between:0,100']`
    - `with_proposals`: `['sometimes', 'boolean']`
    - `per_page`: `['sometimes', 'integer', 'between:1,100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(data: $page->getCollection()->map(fn(BankStatementLine $line): array => $this->presentLine($line, $byLine->get($line->id, collect())))->values(), message: __('banking.messages.listed'), meta: ['current_page' => $page->currentPage(), 'last_page' => $page->lastPage(), 'per_page' => $page->perPage(), 'total' => $page->total()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/treasury/smart-reconciliation/lines/{id}/refresh`

- **Route Name**: `treasury.smart-reconciliation.refresh`
- **Action**: `Modules\Treasury\Http\Controllers\SmartReconciliationController@refresh`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($this->presentLine($line, $this->proposals->refresh($line)))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->proposals->refresh()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/treasury/smart-reconciliation/lines/{id}/unmatch`

- **Route Name**: `treasury.smart-reconciliation.unmatch`
- **Action**: `Modules\Treasury\Http\Controllers\SmartReconciliationController@unmatch`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($this->presentLine($line, collect()), __('treasury_flows.messages.reconciliation_undone'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->proposals->unmatch()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/treasury/smart-reconciliation/proposals/{id}/apply`

- **Route Name**: `treasury.smart-reconciliation.apply`
- **Action**: `Modules\Treasury\Http\Controllers\SmartReconciliationController@apply`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($this->presentLine($line, ReconciliationProposal::query()->where('bank_statement_line_id', $line->id)->where('status', ReconciliationProposal::APPLIED)->get()), __('treasury_flows.messages.proposal_applied'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->proposals->apply()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/treasury/smart-reconciliation/proposals/{id}/reject`

- **Route Name**: `treasury.smart-reconciliation.reject`
- **Action**: `Modules\Treasury\Http\Controllers\SmartReconciliationController@reject`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Treasury\Http\Resources\ReconciliationProposalResource`
  - `id`: `$this->id`
  - `bank_statement_line_id`: `$this->bank_statement_line_id`
  - `document_type`: `$this->document_type`
  - `document_id`: `$this->document_id`
  - `document_number`: `$this->evidence['document_number'] ?? null`
  - `rule`: `$this->rule`
  - `confidence`: `(int) $this->confidence`
  - `kind`: `$this->evidence['kind'] ?? null`
  - `reasons`: `$this->evidence['reasons'] ?? []`
  - `matched_amount`: `(string) $this->matched_amount`
  - `fee_amount`: `(string) $this->fee_amount`
  - `fx_difference`: `(string) $this->fx_difference`
  - `residual_amount`: `(string) $this->residual_amount`
  - `currency`: `$this->currency`
  - `status`: `$this->status`
  - `applied_at`: `$this->applied_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->proposals->reject()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/treasury/smart-reconciliation/run`

- **Route Name**: `treasury.smart-reconciliation.run`
- **Action**: `Modules\Treasury\Http\Controllers\SmartReconciliationController@run`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `auto_apply`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Treasury\Http\Requests\RunSmartReconciliationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `statement_id`: `['required', 'uuid']`
    - `auto_apply`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($this->proposals->run($statement, $request->boolean('auto_apply')), __('treasury_flows.messages.reconciliation_run'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->proposals->run()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/treasury/smart-reconciliation/summary`

- **Route Name**: `treasury.smart-reconciliation.summary`
- **Action**: `Modules\Treasury\Http\Controllers\SmartReconciliationController@summary`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['open_lines' => BankStatementLine::query()->where('reconciled', false)->count(), 'reconciled_lines' => BankStatementLine::query()->where('reconciled', true)->count(), 'lines_with_proposals' => (clone $pending)->distinct()->count('bank_statement_line_id'), 'high_confidence' => (clone $pending)->where('confidence', '>=', 95)->distinct()->count('bank_statement_line_id'), 'applied_proposals' => ReconciliationProposal::query()->where('status', ReconciliationProposal::APPLIED)->count()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/treasury/statement-imports`

- **Route Name**: `treasury.statement-imports.store`
- **Action**: `Modules\Treasury\Http\Controllers\StatementImportController@import`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `format`
  - `auto_reconcile` (default: `true`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Treasury\Http\Requests\StatementImportRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `file`: `['required', 'file', 'max:10240', 'extensions:xml,txt,cbi,csv,dat']`
    - `format`: `['required', Rule::in(['auto', 'camt053', 'camt054', 'cbi', 'csv'])]`
    - `auto_reconcile`: `['sometimes', 'boolean']`
    - `csv_profile_id`: `['nullable', 'uuid']`
    - `csv`: `['nullable', 'array']`
    - `csv.account_iban`: `[Rule::requiredIf(fn(): bool => $csv() && !$this->filled('csv_profile_id')), 'string', 'max:34']`
    - `csv.currency`: `['nullable', 'string', 'size:3']`
    - `csv.delimiter`: `['nullable', 'string', 'size:1']`
    - `csv.has_header`: `['nullable', 'boolean']`
    - `csv.date_format`: `['nullable', 'string', 'max:30']`
    - `csv.decimal_separator`: `['nullable', 'string', 'size:1']`
    - `csv.thousands_separator`: `['nullable', 'string', 'max:1']`
    - `csv.columns`: `[Rule::requiredIf(fn(): bool => $csv() && !$this->filled('csv_profile_id')), 'array']`
    - `csv.columns.*`: `['nullable']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `successResponse(['statement_id' => $statement->id, 'format' => $statement->source_format, 'account_iban' => $statement->account_iban, 'currency' => $statement->currency, 'statement_date' => CarbonImmutable::parse($statement->statement_date)->toDateString(), 'opening_balance' => $statement->opening_balance !== null ? (float) $statement->opening_balance : null, 'closing_balance' => $statement->closing_balance !== null ? (float) $statement->closing_balance : null, 'entries' => (int)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->import->execute()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (BankStatementException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/treasury/statements/import`

- **Route Name**: `-`
- **Action**: `Modules\Treasury\Http\Controllers\BankReconciliationController@importStatement`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Treasury\Http\Requests\ImportStatementRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `bank_account_id`: `['required', 'uuid', $this->tenantOwns('bank_accounts')]`
    - `statement_number`: `['nullable', 'string', 'max:50']`
    - `statement_date`: `['nullable', 'date']`
    - `format`: `['nullable', 'string', 'in:CAMT_053,CAMT_052,MT940,MT942,CSV']`
    - `opening_balance`: `['nullable', 'numeric']`
    - `closing_balance`: `['nullable', 'numeric']`
    - `lines`: `['required', 'array', 'min:1']`
    - `lines.*.booking_date`: `['nullable', 'date']`
    - `lines.*.value_date`: `['nullable', 'date']`
    - `lines.*.amount`: `['required', 'numeric']`
    - `lines.*.bank_reference`: `['nullable', 'string', 'max:100']`
    - `lines.*.customer_reference`: `['nullable', 'string', 'max:100']`
    - `lines.*.counterparty_name`: `['nullable', 'string', 'max:255']`
    - `lines.*.counterparty_iban`: `['nullable', 'string', 'max:34']`
    - `lines.*.remittance_information`: `['nullable', 'string']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Treasury\Http\Resources\BankStatementResource`
  - `id`: `$this->id`
  - `bank_account_id`: `$this->bank_account_id`
  - `statement_number`: `$this->statement_number`
  - `statement_date`: `$this->statement_date?->toDateString()`
  - `format`: `$this->format`
  - `opening_balance`: `(float) $this->opening_balance`
  - `closing_balance`: `(float) $this->closing_balance`
  - `total_debits`: `(float) $this->total_debits`
  - `total_credits`: `(float) $this->total_credits`
  - `lines_count`: `(int) $this->lines_count`
  - `reconciliation_status`: `$this->reconciliation_status`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->importAction->execute()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/treasury/transfers`

- **Route Name**: `treasury.transfers.store`
- **Action**: `Modules\Treasury\Http\Controllers\TreasuryMovementController@transfer`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Treasury\Http\Requests\StoreTransferRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `from_bank_account_id`: `['required', 'uuid', $this->tenantOwns('bank_accounts')]`
    - `to_bank_account_id`: `['required', 'uuid', 'different:from_bank_account_id', $this->tenantOwns('bank_accounts')]`
    - `amount`: `['required', 'numeric', 'gt:0', 'max:9999999999999', 'decimal:0,2']`
    - `transfer_date`: `['required', 'date_format:Y-m-d']`
    - `description`: `['nullable', 'string', 'max:255']`
    - `idempotency_key`: `['required', 'string', 'max:100']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Treasury\Http\Resources\TreasuryBankMovementResource`
  - `id`: `$this->id`
  - `movement_type`: `$this->movement_type`
  - `bank_account_id`: `$this->bank_account_id`
  - `counter_bank_account_id`: `$this->counter_bank_account_id`
  - `amount`: `(string) $this->amount`
  - `currency`: `$this->currency`
  - `movement_date`: `$this->movement_date->toDateString()`
  - `description`: `$this->description`
  - `idempotency_key`: `$this->idempotency_key`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->movements->transfer()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

