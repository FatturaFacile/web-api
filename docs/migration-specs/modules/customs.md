# Modulo: CUSTOMS

Totale endpoint: **87**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/customs/assessment-decisions` | `api.v1.customs.assessments.index` | `Modules\Customs\Http\Controllers\AssessmentDecisionController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs` |
| `GET|HEAD` | `/api/v1/customs/assessment-decisions/control-list` | `api.v1.customs.assessments.control-list` | `Modules\Customs\Http\Controllers\AssessmentDecisionController@controlList` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs` |
| `GET|HEAD` | `/api/v1/customs/assessment-decisions/retrieval-runs` | `api.v1.customs.assessments.retrieval-runs` | `Modules\Customs\Http\Controllers\AssessmentDecisionController@retrievalRuns` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs` |
| `POST` | `/api/v1/customs/assessment-decisions/retrieve` | `api.v1.customs.assessments.retrieve` | `Modules\Customs\Http\Controllers\AssessmentDecisionController@retrieve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs` |
| `GET|HEAD` | `/api/v1/customs/assessment-decisions/statistics` | `api.v1.customs.assessments.statistics` | `Modules\Customs\Http\Controllers\AssessmentDecisionController@statistics` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs` |
| `POST` | `/api/v1/customs/assessment-decisions/upload` | `api.v1.customs.assessments.upload` | `Modules\Customs\Http\Controllers\AssessmentDecisionController@upload` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs` |
| `GET|HEAD` | `/api/v1/customs/assessment-decisions/{id}` | `api.v1.customs.assessments.show` | `Modules\Customs\Http\Controllers\AssessmentDecisionController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs` |
| `GET|HEAD` | `/api/v1/customs/assessment-decisions/{id}/integrity` | `api.v1.customs.assessments.integrity` | `Modules\Customs\Http\Controllers\AssessmentDecisionController@integrity` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs` |
| `GET|HEAD` | `/api/v1/customs/assessment-decisions/{id}/pdf` | `api.v1.customs.assessments.pdf` | `Modules\Customs\Http\Controllers\AssessmentDecisionController@pdf` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs` |
| `POST` | `/api/v1/customs/assessment-decisions/{id}/post` | `api.v1.customs.assessments.post` | `Modules\Customs\Http\Controllers\CustomsLedgerController@post` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs` |
| `GET|HEAD` | `/api/v1/customs/assessment-decisions/{id}/xml` | `api.v1.customs.assessments.xml` | `Modules\Customs\Http\Controllers\AssessmentDecisionController@xml` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs` |
| `GET|HEAD` | `/api/v1/customs/consolidations` | `api.v1.customs.consolidations.index` | `Modules\Customs\Http\Controllers\ConsolidationController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs` |
| `POST` | `/api/v1/customs/consolidations` | `api.v1.customs.consolidations.store` | `Modules\Customs\Http\Controllers\ConsolidationController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs` |
| `POST` | `/api/v1/customs/consolidations/{id}/allocate` | `api.v1.customs.consolidations.allocate` | `Modules\Customs\Http\Controllers\ConsolidationController@allocate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs` |
| `POST` | `/api/v1/customs/consolidations/{id}/dossiers/{dossierId}` | `api.v1.customs.consolidations.attach` | `Modules\Customs\Http\Controllers\ConsolidationController@attach` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs` |
| `GET|HEAD` | `/api/v1/customs/declarations` | `api.v1.customs.declarations.index` | `Modules\Customs\Http\Controllers\DeclarationController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs` |
| `POST` | `/api/v1/customs/declarations` | `api.v1.customs.declarations.store` | `Modules\Customs\Http\Controllers\DeclarationController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs` |
| `POST` | `/api/v1/customs/declarations/from-delivery-note` | `api.v1.customs.declarations.from-delivery-note` | `Modules\Customs\Http\Controllers\DeclarationController@fromDeliveryNote` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs` |
| `GET|HEAD` | `/api/v1/customs/declarations/{id}` | `api.v1.customs.declarations.show` | `Modules\Customs\Http\Controllers\DeclarationController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs` |
| `PUT` | `/api/v1/customs/declarations/{id}` | `api.v1.customs.declarations.update` | `Modules\Customs\Http\Controllers\DeclarationController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs` |
| `DELETE` | `/api/v1/customs/declarations/{id}` | `api.v1.customs.declarations.destroy` | `Modules\Customs\Http\Controllers\DeclarationController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs` |
| `POST` | `/api/v1/customs/declarations/{id}/cancel` | `api.v1.customs.declarations.cancel` | `Modules\Customs\Http\Controllers\DeclarationController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs` |
| `GET|HEAD` | `/api/v1/customs/declarations/{id}/export-proof` | `api.v1.customs.declarations.export-proof` | `Modules\Customs\Http\Controllers\TradeComplianceController@exportProof` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs` |
| `POST` | `/api/v1/customs/declarations/{id}/invoices` | `api.v1.customs.declarations.invoices.link` | `Modules\Customs\Http\Controllers\TradeComplianceController@linkInvoices` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs` |
| `POST` | `/api/v1/customs/declarations/{id}/invoices/auto-link` | `api.v1.customs.declarations.invoices.auto-link` | `Modules\Customs\Http\Controllers\TradeComplianceController@autoLink` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs` |
| `POST` | `/api/v1/customs/declarations/{id}/items/reuse/{itemId}` | `api.v1.customs.declarations.items.reuse` | `Modules\Customs\Http\Controllers\DeclarationController@reuseItem` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs` |
| `GET|HEAD` | `/api/v1/customs/declarations/{id}/message` | `api.v1.customs.declarations.message` | `Modules\Customs\Http\Controllers\DeclarationController@message` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs` |
| `POST` | `/api/v1/customs/declarations/{id}/mrn` | `api.v1.customs.declarations.mrn` | `Modules\Customs\Http\Controllers\TradeComplianceController@assignMrn` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs` |
| `GET|HEAD` | `/api/v1/customs/declarations/{id}/packing-list` | `api.v1.customs.declarations.packing-list` | `Modules\Customs\Http\Controllers\TradeComplianceController@packingList` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs` |
| `GET|HEAD` | `/api/v1/customs/declarations/{id}/pdf` | `api.v1.customs.declarations.pdf` | `Modules\Customs\Http\Controllers\DeclarationController@pdf` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs` |
| `GET|HEAD` | `/api/v1/customs/declarations/{id}/pro-forma` | `api.v1.customs.declarations.pro-forma` | `Modules\Customs\Http\Controllers\TradeComplianceController@proForma` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs` |
| `POST` | `/api/v1/customs/declarations/{id}/submit` | `api.v1.customs.declarations.submit` | `Modules\Customs\Http\Controllers\DeclarationController@submit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs` |
| `POST` | `/api/v1/customs/declarations/{id}/transit-discharge` | `api.v1.customs.declarations.transit-discharge` | `Modules\Customs\Http\Controllers\TradeComplianceController@dischargeTransit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs` |
| `GET|HEAD` | `/api/v1/customs/declarations/{id}/transit-sheet` | `api.v1.customs.declarations.transit-sheet` | `Modules\Customs\Http\Controllers\TradeComplianceController@transitSheet` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs` |
| `POST` | `/api/v1/customs/declarations/{id}/validate` | `api.v1.customs.declarations.validate` | `Modules\Customs\Http\Controllers\DeclarationController@validateDeclaration` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs` |
| `GET|HEAD` | `/api/v1/customs/dossiers` | `api.v1.customs.dossiers.index` | `Modules\Customs\Http\Controllers\DossierController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs` |
| `POST` | `/api/v1/customs/dossiers` | `api.v1.customs.dossiers.store` | `Modules\Customs\Http\Controllers\DossierController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs` |
| `GET|HEAD` | `/api/v1/customs/dossiers/monthly-summary` | `api.v1.customs.dossiers.monthly-summary` | `Modules\Customs\Http\Controllers\DossierController@monthlySummary` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs` |
| `GET|HEAD` | `/api/v1/customs/dossiers/{id}` | `api.v1.customs.dossiers.show` | `Modules\Customs\Http\Controllers\DossierController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs` |
| `PUT` | `/api/v1/customs/dossiers/{id}` | `api.v1.customs.dossiers.update` | `Modules\Customs\Http\Controllers\DossierController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs` |
| `GET|HEAD` | `/api/v1/customs/dossiers/{id}/assessment-check` | `api.v1.customs.dossiers.assessment-check` | `Modules\Customs\Http\Controllers\DossierController@assessmentCheck` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs` |
| `POST` | `/api/v1/customs/dossiers/{id}/charges` | `api.v1.customs.dossiers.charges.store` | `Modules\Customs\Http\Controllers\DossierController@addCharge` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs` |
| `POST` | `/api/v1/customs/dossiers/{id}/deliveries` | `api.v1.customs.dossiers.deliveries.store` | `Modules\Customs\Http\Controllers\DossierController@addDelivery` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs` |
| `POST` | `/api/v1/customs/dossiers/{id}/documents` | `api.v1.customs.dossiers.documents.store` | `Modules\Customs\Http\Controllers\DossierController@storeDocument` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs` |
| `POST` | `/api/v1/customs/dossiers/{id}/import-assessments` | `api.v1.customs.dossiers.import-assessments` | `Modules\Customs\Http\Controllers\DossierController@importAssessments` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs` |
| `POST` | `/api/v1/customs/dossiers/{id}/invoice` | `api.v1.customs.dossiers.invoice` | `Modules\Customs\Http\Controllers\DossierController@invoice` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs` |
| `GET|HEAD` | `/api/v1/customs/dossiers/{id}/profitability` | `api.v1.customs.dossiers.profitability` | `Modules\Customs\Http\Controllers\DossierController@profitability` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs` |
| `GET|HEAD` | `/api/v1/customs/dossiers/{id}/quotes` | `api.v1.customs.dossiers.quotes.index` | `Modules\Customs\Http\Controllers\QuoteController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs` |
| `POST` | `/api/v1/customs/dossiers/{id}/quotes/from-grid` | `api.v1.customs.dossiers.quotes.from-grid` | `Modules\Customs\Http\Controllers\QuoteController@fromGrid` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs` |
| `POST` | `/api/v1/customs/dossiers/{id}/quotes/spot` | `api.v1.customs.dossiers.quotes.spot` | `Modules\Customs\Http\Controllers\QuoteController@spot` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs` |
| `GET|HEAD` | `/api/v1/customs/import-bills` | `api.v1.customs.import-bills.index` | `Modules\Customs\Http\Controllers\ImportBillController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs` |
| `POST` | `/api/v1/customs/import-bills` | `api.v1.customs.import-bills.store` | `Modules\Customs\Http\Controllers\ImportBillController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs` |
| `GET|HEAD` | `/api/v1/customs/import-bills/{id}` | `api.v1.customs.import-bills.show` | `Modules\Customs\Http\Controllers\ImportBillController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs` |
| `POST` | `/api/v1/customs/import-bills/{id}/post` | `api.v1.customs.import-bills.post` | `Modules\Customs\Http\Controllers\ImportBillController@post` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs` |
| `GET|HEAD` | `/api/v1/customs/import-bills/{id}/reconciliation` | `api.v1.customs.import-bills.reconciliation` | `Modules\Customs\Http\Controllers\ImportBillController@reconciliation` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs` |
| `GET|HEAD` | `/api/v1/customs/ledger/reconciliation` | `api.v1.customs.ledger.reconciliation` | `Modules\Customs\Http\Controllers\CustomsLedgerController@reconciliation` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs` |
| `GET|HEAD` | `/api/v1/customs/master-data/{type}` | `api.v1.customs.master-data.index` | `Modules\Customs\Http\Controllers\MasterDataController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs` |
| `POST` | `/api/v1/customs/master-data/{type}` | `api.v1.customs.master-data.store` | `Modules\Customs\Http\Controllers\MasterDataController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs` |
| `PUT` | `/api/v1/customs/master-data/{type}/{id}` | `api.v1.customs.master-data.update` | `Modules\Customs\Http\Controllers\MasterDataController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs` |
| `DELETE` | `/api/v1/customs/master-data/{type}/{id}` | `api.v1.customs.master-data.destroy` | `Modules\Customs\Http\Controllers\MasterDataController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs` |
| `GET|HEAD` | `/api/v1/customs/origin-certificates` | `api.v1.customs.origin-certificates.index` | `Modules\Customs\Http\Controllers\OriginCertificateController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs` |
| `POST` | `/api/v1/customs/origin-certificates` | `api.v1.customs.origin-certificates.store` | `Modules\Customs\Http\Controllers\OriginCertificateController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs` |
| `GET|HEAD` | `/api/v1/customs/origin-certificates/eligibility` | `api.v1.customs.origin-certificates.eligibility` | `Modules\Customs\Http\Controllers\OriginCertificateController@eligibility` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs` |
| `GET|HEAD` | `/api/v1/customs/origin-certificates/{id}` | `api.v1.customs.origin-certificates.show` | `Modules\Customs\Http\Controllers\OriginCertificateController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs` |
| `POST` | `/api/v1/customs/origin-certificates/{id}/cancel` | `api.v1.customs.origin-certificates.cancel` | `Modules\Customs\Http\Controllers\OriginCertificateController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs` |
| `GET|HEAD` | `/api/v1/customs/origin-certificates/{id}/pdf` | `api.v1.customs.origin-certificates.pdf` | `Modules\Customs\Http\Controllers\OriginCertificateController@pdf` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs` |
| `POST` | `/api/v1/customs/origin-certificates/{id}/replace` | `api.v1.customs.origin-certificates.replace` | `Modules\Customs\Http\Controllers\OriginCertificateController@replace` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs` |
| `POST` | `/api/v1/customs/quotes/{id}/status` | `api.v1.customs.quotes.status` | `Modules\Customs\Http\Controllers\QuoteController@status` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs` |
| `GET|HEAD` | `/api/v1/customs/service-discounts` | `api.v1.customs.service-discounts.index` | `Modules\Customs\Http\Controllers\TariffGridController@discounts` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs` |
| `PUT` | `/api/v1/customs/service-discounts` | `api.v1.customs.service-discounts.save` | `Modules\Customs\Http\Controllers\TariffGridController@saveDiscount` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs` |
| `GET|HEAD` | `/api/v1/customs/settings` | `api.v1.customs.settings.show` | `Modules\Customs\Http\Controllers\CustomsSettingsController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs` |
| `PUT` | `/api/v1/customs/settings` | `api.v1.customs.settings.update` | `Modules\Customs\Http\Controllers\CustomsSettingsController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs` |
| `GET|HEAD` | `/api/v1/customs/shipment-requests` | `api.v1.customs.shipment-requests.index` | `Modules\Customs\Http\Controllers\ShipmentRequestController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs` |
| `POST` | `/api/v1/customs/shipment-requests/{id}/accept` | `api.v1.customs.shipment-requests.accept` | `Modules\Customs\Http\Controllers\ShipmentRequestController@accept` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs` |
| `POST` | `/api/v1/customs/shipment-requests/{id}/refuse` | `api.v1.customs.shipment-requests.refuse` | `Modules\Customs\Http\Controllers\ShipmentRequestController@refuse` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs` |
| `GET|HEAD` | `/api/v1/customs/tariff-grids` | `api.v1.customs.tariff-grids.index` | `Modules\Customs\Http\Controllers\TariffGridController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs` |
| `POST` | `/api/v1/customs/tariff-grids` | `api.v1.customs.tariff-grids.store` | `Modules\Customs\Http\Controllers\TariffGridController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs` |
| `GET|HEAD` | `/api/v1/customs/tariff-grids/{id}` | `api.v1.customs.tariff-grids.show` | `Modules\Customs\Http\Controllers\TariffGridController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs` |
| `PUT` | `/api/v1/customs/tariff-grids/{id}` | `api.v1.customs.tariff-grids.update` | `Modules\Customs\Http\Controllers\TariffGridController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs` |
| `DELETE` | `/api/v1/customs/tariff-grids/{id}` | `api.v1.customs.tariff-grids.destroy` | `Modules\Customs\Http\Controllers\TariffGridController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs` |
| `POST` | `/api/v1/customs/tariff-grids/{id}/rates` | `api.v1.customs.tariff-grids.rates.store` | `Modules\Customs\Http\Controllers\TariffGridController@storeRate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs` |
| `DELETE` | `/api/v1/customs/tariff-grids/{id}/rates/{rateId}` | `api.v1.customs.tariff-grids.rates.destroy` | `Modules\Customs\Http\Controllers\TariffGridController@destroyRate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs` |
| `GET|HEAD` | `/api/v1/customs/tariff-history` | `api.v1.customs.tariff-history` | `Modules\Customs\Http\Controllers\DeclarationController@tariffHistory` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs` |
| `GET|HEAD` | `/api/v1/customs/trade-compliance/dashboard` | `api.v1.customs.trade-compliance.dashboard` | `Modules\Customs\Http\Controllers\TradeComplianceController@dashboard` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs` |
| `GET|HEAD` | `/api/v1/portal/customs/{token}/dossiers` | `api.v1.portal.customs.dossiers` | `Modules\Customs\Http\Controllers\CustomsPortalController@dossiers` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1` |
| `GET|HEAD` | `/api/v1/portal/customs/{token}/shipment-requests` | `api.v1.portal.customs.shipment-requests.index` | `Modules\Customs\Http\Controllers\CustomsPortalController@requests` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1` |
| `POST` | `/api/v1/portal/customs/{token}/shipment-requests` | `api.v1.portal.customs.shipment-requests.store` | `Modules\Customs\Http\Controllers\CustomsPortalController@storeRequest` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/customs/assessment-decisions`

- **Route Name**: `api.v1.customs.assessments.index`
- **Action**: `Modules\Customs\Http\Controllers\AssessmentDecisionController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `mrn`: `['sometimes', 'string', 'max:30']`
  - `document_type`: `['sometimes', 'string', 'max:40']`
  - `direction`: `['sometimes', Rule::in(['import', 'export'])]`
  - `date_from`: `['sometimes', 'date']`
  - `date_to`: `['sometimes', 'date']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Customs\Http\Resources\CustomsRecordResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', CustomsAssessmentDecision::class`
- **Eager Loading (`with`/`load`)**: `'ledgerPosting'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/customs/assessment-decisions/control-list`

- **Route Name**: `api.v1.customs.assessments.control-list`
- **Action**: `Modules\Customs\Http\Controllers\AssessmentDecisionController@controlList`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `date`: `['sometimes', 'date']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->reporting->controlList($date)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', CustomsAssessmentDecision::class`
- **Service / Action Calls**: `$this->reporting->controlList()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/customs/assessment-decisions/retrieval-runs`

- **Route Name**: `api.v1.customs.assessments.retrieval-runs`
- **Action**: `Modules\Customs\Http\Controllers\AssessmentDecisionController@retrievalRuns`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Customs\Http\Resources\CustomsRecordResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', CustomsRetrievalRun::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/customs/assessment-decisions/retrieve`

- **Route Name**: `api.v1.customs.assessments.retrieve`
- **Action**: `Modules\Customs\Http\Controllers\AssessmentDecisionController@retrieve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Customs\Http\Requests\RetrieveAssessmentsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `date_from`: `['required', 'date']`
    - `date_to`: `['required', 'date', 'after_or_equal:date_from']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Customs\Http\Resources\CustomsRecordResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', CustomsAssessmentDecision::class`
- **Service / Action Calls**: `$this->retrieval->run()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/customs/assessment-decisions/statistics`

- **Route Name**: `api.v1.customs.assessments.statistics`
- **Action**: `Modules\Customs\Http\Controllers\AssessmentDecisionController@statistics`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `date_from`: `['required', 'date']`
  - `date_to`: `['required', 'date', 'after_or_equal:date_from']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->reporting->statistics($period['date_from'], $period['date_to'])])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', CustomsAssessmentDecision::class`
- **Service / Action Calls**: `$this->reporting->statistics()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/customs/assessment-decisions/upload`

- **Route Name**: `api.v1.customs.assessments.upload`
- **Action**: `Modules\Customs\Http\Controllers\AssessmentDecisionController@upload`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Customs\Http\Requests\UploadAssessmentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `xml`: `['required', 'file', 'max:4096']`
    - `pdf`: `['sometimes', 'file', 'mimes:pdf', 'max:20480']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Customs\Http\Resources\CustomsRecordResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', CustomsAssessmentDecision::class`
- **Service / Action Calls**: `$this->soap->bodyOf()`, `$this->archive->store()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (CustomsGatewayException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/customs/assessment-decisions/{id}`

- **Route Name**: `api.v1.customs.assessments.show`
- **Action**: `Modules\Customs\Http\Controllers\AssessmentDecisionController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Customs\Http\Resources\CustomsRecordResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $decision`
- **Eager Loading (`with`/`load`)**: `'ledgerPosting'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/customs/assessment-decisions/{id}/integrity`

- **Route Name**: `api.v1.customs.assessments.integrity`
- **Action**: `Modules\Customs\Http\Controllers\AssessmentDecisionController@integrity`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->archive->verifyIntegrity($decision)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $decision`
- **Service / Action Calls**: `$this->archive->verifyIntegrity()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/customs/assessment-decisions/{id}/pdf`

- **Route Name**: `api.v1.customs.assessments.pdf`
- **Action**: `Modules\Customs\Http\Controllers\AssessmentDecisionController@pdf`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $decision`
- **Service / Action Calls**: `$this->archive->contents()`, `$this->pdfGenerator->render()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/customs/assessment-decisions/{id}/post`

- **Route Name**: `api.v1.customs.assessments.post`
- **Action**: `Modules\Customs\Http\Controllers\CustomsLedgerController@post`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Customs\Http\Resources\CustomsRecordResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'post', $decision`
- **Service / Action Calls**: `$this->ledger->post()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/customs/assessment-decisions/{id}/xml`

- **Route Name**: `api.v1.customs.assessments.xml`
- **Action**: `Modules\Customs\Http\Controllers\AssessmentDecisionController@xml`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `signed`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $decision`
- **Service / Action Calls**: `$this->archive->contents()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/customs/consolidations`

- **Route Name**: `api.v1.customs.consolidations.index`
- **Action**: `Modules\Customs\Http\Controllers\ConsolidationController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Customs\Http\Resources\CustomsRecordResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', CustomsConsolidation::class`
- **Eager Loading (`with`/`load`)**: `'dossiers'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/customs/consolidations`

- **Route Name**: `api.v1.customs.consolidations.store`
- **Action**: `Modules\Customs\Http\Controllers\ConsolidationController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Customs\Http\Requests\SaveConsolidationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reference`: `['required', 'string', 'max:40']`
    - `carrier_name`: `['sometimes', 'nullable', 'string', 'max:120']`
    - `departure_on`: `['sometimes', 'nullable', 'date']`
    - `freight_cost`: `['required', 'numeric', 'min:0']`
    - `currency`: `['required', 'string', 'size:3']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Customs\Http\Resources\CustomsRecordResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', CustomsConsolidation::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/customs/consolidations/{id}/allocate`

- **Route Name**: `api.v1.customs.consolidations.allocate`
- **Action**: `Modules\Customs\Http\Controllers\ConsolidationController@allocate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->dossiers->allocateConsolidation($consolidation)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $consolidation`
- **Service / Action Calls**: `$this->dossiers->allocateConsolidation()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/customs/consolidations/{id}/dossiers/{dossierId}`

- **Route Name**: `api.v1.customs.consolidations.attach`
- **Action**: `Modules\Customs\Http\Controllers\ConsolidationController@attach`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs`

#### Parametri di Route e Query String
- **Route Params**: `id`, `dossierId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Customs\Http\Resources\CustomsRecordResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $consolidation`; `'update', $dossier`
- **Service / Action Calls**: `$this->dossiers->attachToConsolidation()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/customs/declarations`

- **Route Name**: `api.v1.customs.declarations.index`
- **Action**: `Modules\Customs\Http\Controllers\DeclarationController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `declaration_type`
  - `status`
  - `mrn`
  - `customs_regime`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Customs\Http\Resources\CustomsRecordResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', CustomsDeclaration::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/customs/declarations`

- **Route Name**: `api.v1.customs.declarations.store`
- **Action**: `Modules\Customs\Http\Controllers\DeclarationController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Customs\Http\Requests\SaveDeclarationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `declaration_type`: `[$isCreate ? 'required' : 'prohibited', Rule::enum(DeclarationType::class)]`
    - `trader_declaration_number`: `['sometimes', 'string', 'between:1,22', 'regex:/^[^\/:"?*|\\\\]*$/']`
    - `trader_reference`: `['sometimes', 'nullable', 'string', 'max:35']`
    - `dossier_id`: `['sometimes', 'nullable', 'uuid', CustomsRules::exists('customs_dossiers')]`
    - `delivery_note_id`: `['sometimes', 'nullable', 'uuid', CustomsRules::exists('delivery_notes')]`
    - `consignor_contact_id`: `['sometimes', 'nullable', 'uuid', CustomsRules::exists('contacts')]`
    - `consignee_contact_id`: `['sometimes', 'nullable', 'uuid', CustomsRules::exists('contacts')]`
    - `importer_contact_id`: `['sometimes', 'nullable', 'uuid', CustomsRules::exists('contacts')]`
    - `clearance_location`: `['sometimes', 'nullable', 'integer', 'between:0,9']`
    - `declaration_time`: `['sometimes', 'nullable', 'integer', 'between:0,99']`
    - `declaration_kind`: `['sometimes', 'nullable', 'integer', 'between:0,99']`
    - `language`: `['sometimes', 'string', 'in:de,fr,it,en']`
    - `customs_office_number`: `['sometimes', 'nullable', 'string', 'max:8']`
    - `dispatch_country`: `['sometimes', 'nullable', ...CustomsRules::country()]`
    - `destination_country`: `['sometimes', 'nullable', ...CustomsRules::country()]`
    - `transport_mode`: `['sometimes', 'nullable', 'integer', 'between:0,99']`
    - `transportation_type`: `['sometimes', 'nullable', 'integer', 'between:0,99']`
    - `transportation_country`: `['sometimes', 'nullable', ...CustomsRules::country()]`
    - `transportation_number`: `['sometimes', 'nullable', 'string', 'max:27']`
    - `transport_in_container`: `['sometimes', 'boolean']`
    - `container_numbers`: `['sometimes', 'nullable', 'array', 'max:99']`
    - `container_numbers.*`: `['string', 'between:1,17']`
    - `incoterms`: `['sometimes', 'nullable', Rule::enum(Incoterm::class)]`
    - `invoice_currency_type`: `['sometimes', 'nullable', 'integer', 'between:0,99']`
    - `declared_on`: `['sometimes', 'nullable', 'date']`
    - `customs_regime`: `['sometimes', Rule::enum(CustomsRegime::class)]`
    - `transit_document_type`: `['sometimes', Rule::enum(TransitDocumentType::class)]`
    - `transit_guarantee_reference`: `['sometimes', 'nullable', 'string', 'max:35']`
    - `transit_departure_office`: `['sometimes', 'nullable', 'string', 'max:8']`
    - `transit_destination_office`: `['sometimes', 'nullable', 'string', 'max:8']`
    - `transit_deadline_on`: `['sometimes', 'nullable', 'date']`
    - `border_crossing`: `['sometimes', 'nullable', 'string', 'max:60']`
    - `items`: `['sometimes', 'array', 'max:999']`
    - `items.*.product_id`: `['nullable', 'uuid', CustomsRules::exists('products')]`
    - `items.*.trader_item_id`: `['nullable', 'string', 'between:1,16']`
    - `items.*.description`: `['required', 'string', 'between:1,280']`
    - `items.*.commodity_code`: `['required', 'string', 'between:1,10']`
    - `items.*.statistical_code`: `['nullable', 'integer', 'between:0,999']`
    - `items.*.gross_mass`: `['nullable', 'numeric', 'min:0', 'max:999999999.999']`
    - `items.*.net_mass`: `['nullable', 'numeric', 'min:0', 'max:999999999.999']`
    - `items.*.additional_unit`: `['nullable', 'numeric', 'min:0', 'max:999999999.9']`
    - `items.*.permit_obligation`: `['nullable', 'integer', 'between:0,9']`
    - `items.*.non_customs_law_obligation`: `['nullable', 'integer', 'between:0,9']`
    - `items.*.is_repair`: `['nullable', 'boolean']`
    - `items.*.customs_clearance_type`: `['nullable', 'integer', 'between:0,99']`
    - `items.*.commercial_good`: `['nullable', 'integer', 'in:1,2']`
    - `items.*.statistical_value`: `['nullable', 'numeric', 'min:0', 'max:9999999999']`
    - `items.*.vat_value`: `['nullable', 'numeric', 'min:0', 'max:9999999999']`
    - `items.*.vat_code`: `['nullable', 'integer', 'between:0,99']`
    - `items.*.duty_rate`: `['nullable', 'numeric', 'min:0', 'max:9999999.99']`
    - `items.*.origin_country`: `['nullable', ...CustomsRules::country()]`
    - `items.*.preference`: `['nullable', 'boolean']`
    - `items.*.packaging_type`: `['nullable', 'string', 'between:1,3']`
    - `items.*.package_quantity`: `['nullable', 'integer', 'between:0,99999']`
    - `items.*.packaging_reference`: `['nullable', 'string', 'max:42']`
    - `items.*.produced_documents`: `['nullable', 'array', 'max:99']`
    - `items.*.produced_documents.*.document_type`: `['required', 'string', 'between:1,4']`
    - `items.*.produced_documents.*.reference`: `['nullable', 'string', 'max:35']`
    - `items.*.produced_documents.*.issue_date`: `['nullable', 'date_format:Y-m-d']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Customs\Http\Resources\CustomsRecordResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', CustomsDeclaration::class`
- **Service / Action Calls**: `$this->declarations->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/customs/declarations/from-delivery-note`

- **Route Name**: `api.v1.customs.declarations.from-delivery-note`
- **Action**: `Modules\Customs\Http\Controllers\DeclarationController@fromDeliveryNote`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Customs\Http\Requests\FromDeliveryNoteRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `delivery_note_id`: `['required', 'uuid', CustomsRules::exists('delivery_notes')]`
    - `declaration_type`: `['required', Rule::enum(DeclarationType::class)]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Customs\Http\Resources\CustomsRecordResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', CustomsDeclaration::class`
- **Service / Action Calls**: `$this->declarations->createFromDeliveryNote()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/customs/declarations/{id}`

- **Route Name**: `api.v1.customs.declarations.show`
- **Action**: `Modules\Customs\Http\Controllers\DeclarationController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Customs\Http\Resources\CustomsRecordResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $declaration`
- **Eager Loading (`with`/`load`)**: `'items'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/customs/declarations/{id}`

- **Route Name**: `api.v1.customs.declarations.update`
- **Action**: `Modules\Customs\Http\Controllers\DeclarationController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Customs\Http\Requests\SaveDeclarationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `declaration_type`: `[$isCreate ? 'required' : 'prohibited', Rule::enum(DeclarationType::class)]`
    - `trader_declaration_number`: `['sometimes', 'string', 'between:1,22', 'regex:/^[^\/:"?*|\\\\]*$/']`
    - `trader_reference`: `['sometimes', 'nullable', 'string', 'max:35']`
    - `dossier_id`: `['sometimes', 'nullable', 'uuid', CustomsRules::exists('customs_dossiers')]`
    - `delivery_note_id`: `['sometimes', 'nullable', 'uuid', CustomsRules::exists('delivery_notes')]`
    - `consignor_contact_id`: `['sometimes', 'nullable', 'uuid', CustomsRules::exists('contacts')]`
    - `consignee_contact_id`: `['sometimes', 'nullable', 'uuid', CustomsRules::exists('contacts')]`
    - `importer_contact_id`: `['sometimes', 'nullable', 'uuid', CustomsRules::exists('contacts')]`
    - `clearance_location`: `['sometimes', 'nullable', 'integer', 'between:0,9']`
    - `declaration_time`: `['sometimes', 'nullable', 'integer', 'between:0,99']`
    - `declaration_kind`: `['sometimes', 'nullable', 'integer', 'between:0,99']`
    - `language`: `['sometimes', 'string', 'in:de,fr,it,en']`
    - `customs_office_number`: `['sometimes', 'nullable', 'string', 'max:8']`
    - `dispatch_country`: `['sometimes', 'nullable', ...CustomsRules::country()]`
    - `destination_country`: `['sometimes', 'nullable', ...CustomsRules::country()]`
    - `transport_mode`: `['sometimes', 'nullable', 'integer', 'between:0,99']`
    - `transportation_type`: `['sometimes', 'nullable', 'integer', 'between:0,99']`
    - `transportation_country`: `['sometimes', 'nullable', ...CustomsRules::country()]`
    - `transportation_number`: `['sometimes', 'nullable', 'string', 'max:27']`
    - `transport_in_container`: `['sometimes', 'boolean']`
    - `container_numbers`: `['sometimes', 'nullable', 'array', 'max:99']`
    - `container_numbers.*`: `['string', 'between:1,17']`
    - `incoterms`: `['sometimes', 'nullable', Rule::enum(Incoterm::class)]`
    - `invoice_currency_type`: `['sometimes', 'nullable', 'integer', 'between:0,99']`
    - `declared_on`: `['sometimes', 'nullable', 'date']`
    - `customs_regime`: `['sometimes', Rule::enum(CustomsRegime::class)]`
    - `transit_document_type`: `['sometimes', Rule::enum(TransitDocumentType::class)]`
    - `transit_guarantee_reference`: `['sometimes', 'nullable', 'string', 'max:35']`
    - `transit_departure_office`: `['sometimes', 'nullable', 'string', 'max:8']`
    - `transit_destination_office`: `['sometimes', 'nullable', 'string', 'max:8']`
    - `transit_deadline_on`: `['sometimes', 'nullable', 'date']`
    - `border_crossing`: `['sometimes', 'nullable', 'string', 'max:60']`
    - `items`: `['sometimes', 'array', 'max:999']`
    - `items.*.product_id`: `['nullable', 'uuid', CustomsRules::exists('products')]`
    - `items.*.trader_item_id`: `['nullable', 'string', 'between:1,16']`
    - `items.*.description`: `['required', 'string', 'between:1,280']`
    - `items.*.commodity_code`: `['required', 'string', 'between:1,10']`
    - `items.*.statistical_code`: `['nullable', 'integer', 'between:0,999']`
    - `items.*.gross_mass`: `['nullable', 'numeric', 'min:0', 'max:999999999.999']`
    - `items.*.net_mass`: `['nullable', 'numeric', 'min:0', 'max:999999999.999']`
    - `items.*.additional_unit`: `['nullable', 'numeric', 'min:0', 'max:999999999.9']`
    - `items.*.permit_obligation`: `['nullable', 'integer', 'between:0,9']`
    - `items.*.non_customs_law_obligation`: `['nullable', 'integer', 'between:0,9']`
    - `items.*.is_repair`: `['nullable', 'boolean']`
    - `items.*.customs_clearance_type`: `['nullable', 'integer', 'between:0,99']`
    - `items.*.commercial_good`: `['nullable', 'integer', 'in:1,2']`
    - `items.*.statistical_value`: `['nullable', 'numeric', 'min:0', 'max:9999999999']`
    - `items.*.vat_value`: `['nullable', 'numeric', 'min:0', 'max:9999999999']`
    - `items.*.vat_code`: `['nullable', 'integer', 'between:0,99']`
    - `items.*.duty_rate`: `['nullable', 'numeric', 'min:0', 'max:9999999.99']`
    - `items.*.origin_country`: `['nullable', ...CustomsRules::country()]`
    - `items.*.preference`: `['nullable', 'boolean']`
    - `items.*.packaging_type`: `['nullable', 'string', 'between:1,3']`
    - `items.*.package_quantity`: `['nullable', 'integer', 'between:0,99999']`
    - `items.*.packaging_reference`: `['nullable', 'string', 'max:42']`
    - `items.*.produced_documents`: `['nullable', 'array', 'max:99']`
    - `items.*.produced_documents.*.document_type`: `['required', 'string', 'between:1,4']`
    - `items.*.produced_documents.*.reference`: `['nullable', 'string', 'max:35']`
    - `items.*.produced_documents.*.issue_date`: `['nullable', 'date_format:Y-m-d']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Customs\Http\Resources\CustomsRecordResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $declaration`
- **Service / Action Calls**: `$this->declarations->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/customs/declarations/{id}`

- **Route Name**: `api.v1.customs.declarations.destroy`
- **Action**: `Modules\Customs\Http\Controllers\DeclarationController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $declaration`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($declaration->submitted_at !== null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `POST /api/v1/customs/declarations/{id}/cancel`

- **Route Name**: `api.v1.customs.declarations.cancel`
- **Action**: `Modules\Customs\Http\Controllers\DeclarationController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Customs\Http\Resources\CustomsRecordResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $declaration`
- **Service / Action Calls**: `$this->declarations->cancel()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/customs/declarations/{id}/export-proof`

- **Route Name**: `api.v1.customs.declarations.export-proof`
- **Action**: `Modules\Customs\Http\Controllers\TradeComplianceController@exportProof`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Customs\Http\Resources\CustomsRecordResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $declaration`
- **Service / Action Calls**: `$this->proof->decisionFor()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/customs/declarations/{id}/invoices`

- **Route Name**: `api.v1.customs.declarations.invoices.link`
- **Action**: `Modules\Customs\Http\Controllers\TradeComplianceController@linkInvoices`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Customs\Http\Requests\LinkInvoicesRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `invoice_ids`: `['required', 'array', 'min:1', 'max:200']`
    - `invoice_ids.*`: `['uuid', CustomsRules::exists('invoices')]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Customs\Http\Resources\CustomsRecordResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $declaration`
- **Service / Action Calls**: `$this->proof->link()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/customs/declarations/{id}/invoices/auto-link`

- **Route Name**: `api.v1.customs.declarations.invoices.auto-link`
- **Action**: `Modules\Customs\Http\Controllers\TradeComplianceController@autoLink`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => ['linked' => $this->proof->autoLink($declaration)]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $declaration`
- **Service / Action Calls**: `$this->proof->autoLink()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/customs/declarations/{id}/items/reuse/{itemId}`

- **Route Name**: `api.v1.customs.declarations.items.reuse`
- **Action**: `Modules\Customs\Http\Controllers\DeclarationController@reuseItem`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs`

#### Parametri di Route e Query String
- **Route Params**: `id`, `itemId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Customs\Http\Resources\CustomsRecordResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $declaration`
- **Service / Action Calls**: `$this->declarations->reuseItem()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/customs/declarations/{id}/message`

- **Route Name**: `api.v1.customs.declarations.message`
- **Action**: `Modules\Customs\Http\Controllers\DeclarationController@message`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $declaration`
- **Service / Action Calls**: `$this->declarations->message()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/customs/declarations/{id}/mrn`

- **Route Name**: `api.v1.customs.declarations.mrn`
- **Action**: `Modules\Customs\Http\Controllers\TradeComplianceController@assignMrn`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Customs\Http\Requests\AssignMrnRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `mrn`: `['required', 'string', function (string $attribute, mixed $value, \Closure $fail): void {
    if (!is_string($value) || !Mrn::isValid($value)) {
        $fail('The MRN must have 18 to 21 letters and digits (18 for a Union MRN: year, country, 14 characters).');
        return;
    }
    $taken = CustomsDeclaration::query()->where('mrn', Mrn::normalize($value))->whereKeyNot((string) $this->route('id'))->exists();
    if ($taken) {
        $fail('Another declaration already holds this MRN.');
    }
}]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Customs\Http\Resources\CustomsRecordResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $declaration`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/customs/declarations/{id}/packing-list`

- **Route Name**: `api.v1.customs.declarations.packing-list`
- **Action**: `Modules\Customs\Http\Controllers\TradeComplianceController@packingList`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Customs\Http\Requests\CustomsDocumentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `language`: `['sometimes', Rule::in(array_keys(CustomsDocumentService::LanguagePairs))]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $declaration`
- **Service / Action Calls**: `$this->documents->renderPackingList()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/customs/declarations/{id}/pdf`

- **Route Name**: `api.v1.customs.declarations.pdf`
- **Action**: `Modules\Customs\Http\Controllers\DeclarationController@pdf`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $declaration`
- **Service / Action Calls**: `$this->declarations->renderPdf()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/customs/declarations/{id}/pro-forma`

- **Route Name**: `api.v1.customs.declarations.pro-forma`
- **Action**: `Modules\Customs\Http\Controllers\TradeComplianceController@proForma`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Customs\Http\Requests\CustomsDocumentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `language`: `['sometimes', Rule::in(array_keys(CustomsDocumentService::LanguagePairs))]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $declaration`
- **Service / Action Calls**: `$this->documents->renderProForma()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/customs/declarations/{id}/submit`

- **Route Name**: `api.v1.customs.declarations.submit`
- **Action**: `Modules\Customs\Http\Controllers\DeclarationController@submit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Customs\Http\Resources\CustomsRecordResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $declaration`
- **Eager Loading (`with`/`load`)**: `'items'`
- **Service / Action Calls**: `$this->declarations->submit()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/customs/declarations/{id}/transit-discharge`

- **Route Name**: `api.v1.customs.declarations.transit-discharge`
- **Action**: `Modules\Customs\Http\Controllers\TradeComplianceController@dischargeTransit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Customs\Http\Resources\CustomsRecordResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $declaration`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!$declaration->transit_document_type->isTransit())`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/customs/declarations/{id}/transit-sheet`

- **Route Name**: `api.v1.customs.declarations.transit-sheet`
- **Action**: `Modules\Customs\Http\Controllers\TradeComplianceController@transitSheet`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Customs\Http\Requests\CustomsDocumentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `language`: `['sometimes', Rule::in(array_keys(CustomsDocumentService::LanguagePairs))]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $declaration`
- **Service / Action Calls**: `$this->documents->renderTransitSheet()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/customs/declarations/{id}/validate`

- **Route Name**: `api.v1.customs.declarations.validate`
- **Action**: `Modules\Customs\Http\Controllers\DeclarationController@validateDeclaration`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->declarations->validate($declaration)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $declaration`
- **Service / Action Calls**: `$this->declarations->validate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/customs/dossiers`

- **Route Name**: `api.v1.customs.dossiers.index`
- **Action**: `Modules\Customs\Http\Controllers\DossierController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `status`
  - `customer_contact_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Customs\Http\Resources\CustomsRecordResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', CustomsDossier::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/customs/dossiers`

- **Route Name**: `api.v1.customs.dossiers.store`
- **Action**: `Modules\Customs\Http\Controllers\DossierController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Customs\Http\Requests\SaveDossierRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `customer_contact_id`: `[$required, 'uuid', CustomsRules::exists('contacts')]`
    - `service_type`: `[$required, 'string', 'max:40']`
    - `direction`: `[$required, ...CustomsRules::direction()]`
    - `currency`: `[$required, 'string', 'size:3']`
    - `status`: `[$this->isMethod('post') ? 'prohibited' : 'sometimes', Rule::enum(DossierStatus::class)]`
    - `origin_country`: `['sometimes', 'nullable', ...CustomsRules::country()]`
    - `destination_country`: `['sometimes', 'nullable', ...CustomsRules::country()]`
    - `incoterms`: `['sometimes', 'nullable', Rule::enum(Incoterm::class)]`
    - `gross_weight_kg`: `['sometimes', 'numeric', 'min:0']`
    - `volume_m3`: `['sometimes', 'numeric', 'min:0']`
    - `packages`: `['sometimes', 'integer', 'min:0']`
    - `notes`: `['sometimes', 'nullable', 'string']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Customs\Http\Resources\CustomsRecordResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', CustomsDossier::class`
- **Service / Action Calls**: `$this->dossiers->open()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/customs/dossiers/monthly-summary`

- **Route Name**: `api.v1.customs.dossiers.monthly-summary`
- **Action**: `Modules\Customs\Http\Controllers\DossierController@monthlySummary`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Customs\Http\Requests\MonthlySummaryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `contact_id`: `['required', 'uuid', CustomsRules::exists('contacts')]`
    - `year`: `['required', 'integer', 'between:2000,2100']`
    - `month`: `['required', 'integer', 'between:1,12']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $summary])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', CustomsDossier::class`
- **Service / Action Calls**: `$this->dossiers->monthlySummary()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (Gate::denies('viewProfitability', CustomsDossier::class))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/customs/dossiers/{id}`

- **Route Name**: `api.v1.customs.dossiers.show`
- **Action**: `Modules\Customs\Http\Controllers\DossierController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Customs\Http\Resources\CustomsRecordResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $dossier`
- **Eager Loading (`with`/`load`)**: `['charges', 'quotes.lines', 'documents', 'deliveries', 'declarations']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/customs/dossiers/{id}`

- **Route Name**: `api.v1.customs.dossiers.update`
- **Action**: `Modules\Customs\Http\Controllers\DossierController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Customs\Http\Requests\SaveDossierRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `customer_contact_id`: `[$required, 'uuid', CustomsRules::exists('contacts')]`
    - `service_type`: `[$required, 'string', 'max:40']`
    - `direction`: `[$required, ...CustomsRules::direction()]`
    - `currency`: `[$required, 'string', 'size:3']`
    - `status`: `[$this->isMethod('post') ? 'prohibited' : 'sometimes', Rule::enum(DossierStatus::class)]`
    - `origin_country`: `['sometimes', 'nullable', ...CustomsRules::country()]`
    - `destination_country`: `['sometimes', 'nullable', ...CustomsRules::country()]`
    - `incoterms`: `['sometimes', 'nullable', Rule::enum(Incoterm::class)]`
    - `gross_weight_kg`: `['sometimes', 'numeric', 'min:0']`
    - `volume_m3`: `['sometimes', 'numeric', 'min:0']`
    - `packages`: `['sometimes', 'integer', 'min:0']`
    - `notes`: `['sometimes', 'nullable', 'string']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Customs\Http\Resources\CustomsRecordResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $dossier`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/customs/dossiers/{id}/assessment-check`

- **Route Name**: `api.v1.customs.dossiers.assessment-check`
- **Action**: `Modules\Customs\Http\Controllers\DossierController@assessmentCheck`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->dossiers->assessmentBillingCheck($dossier)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $dossier`
- **Service / Action Calls**: `$this->dossiers->assessmentBillingCheck()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/customs/dossiers/{id}/charges`

- **Route Name**: `api.v1.customs.dossiers.charges.store`
- **Action**: `Modules\Customs\Http\Controllers\DossierController@addCharge`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Customs\Http\Requests\SaveChargeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `kind`: `['required', Rule::enum(ChargeKind::class)]`
    - `category`: `['required', Rule::enum(ChargeCategory::class)]`
    - `is_direct`: `['sometimes', 'boolean']`
    - `description`: `['required', 'string', 'max:255']`
    - `amount`: `['required', 'numeric', 'between:-999999999999,999999999999']`
    - `tax_rate`: `['sometimes', 'nullable', 'numeric', 'between:0,100']`
    - `supplier_contact_id`: `['sometimes', 'nullable', 'uuid', CustomsRules::exists('contacts')]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Customs\Http\Resources\CustomsRecordResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $dossier`
- **Service / Action Calls**: `$this->dossiers->addCharge()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/customs/dossiers/{id}/deliveries`

- **Route Name**: `api.v1.customs.dossiers.deliveries.store`
- **Action**: `Modules\Customs\Http\Controllers\DossierController@addDelivery`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Customs\Http\Requests\SaveDeliveryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `delivery_note_id`: `['sometimes', 'nullable', 'uuid', CustomsRules::exists('delivery_notes')]`
    - `packages`: `['required', 'integer', 'min:1']`
    - `gross_weight_kg`: `['sometimes', 'numeric', 'min:0']`
    - `delivered_on`: `['sometimes', 'nullable', 'date']`
    - `recipient`: `['sometimes', 'nullable', 'string', 'max:120']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Customs\Http\Resources\CustomsRecordResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $dossier`
- **Service / Action Calls**: `$this->dossiers->addDelivery()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/customs/dossiers/{id}/documents`

- **Route Name**: `api.v1.customs.dossiers.documents.store`
- **Action**: `Modules\Customs\Http\Controllers\DossierController@storeDocument`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Customs\Http\Requests\StoreDossierDocumentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `file`: `['required', 'file', 'mimes:pdf,xml,jpg,jpeg,png,eml,msg,txt,xlsx,docx', 'max:20480']`
    - `document_kind`: `['required', 'string', 'in:invoice,delivery_note,loading_list,email,other']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Customs\Http\Resources\CustomsRecordResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $dossier`
- **Service / Action Calls**: `$this->dossiers->storeDocument()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/customs/dossiers/{id}/import-assessments`

- **Route Name**: `api.v1.customs.dossiers.import-assessments`
- **Action**: `Modules\Customs\Http\Controllers\DossierController@importAssessments`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Customs\Http\Resources\CustomsRecordResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $dossier`
- **Service / Action Calls**: `$this->dossiers->importAssessments()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/customs/dossiers/{id}/invoice`

- **Route Name**: `api.v1.customs.dossiers.invoice`
- **Action**: `Modules\Customs\Http\Controllers\DossierController@invoice`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Customs\Http\Requests\InvoiceDossierRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `date`: `['required', 'date']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $this->dossiers->invoice($dossier, $request->validated('date'))], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $dossier`
- **Service / Action Calls**: `$this->dossiers->invoice()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/customs/dossiers/{id}/profitability`

- **Route Name**: `api.v1.customs.dossiers.profitability`
- **Action**: `Modules\Customs\Http\Controllers\DossierController@profitability`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->dossiers->profitability($dossier)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $dossier`; `'viewProfitability', $dossier`
- **Service / Action Calls**: `$this->dossiers->profitability()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/customs/dossiers/{id}/quotes`

- **Route Name**: `api.v1.customs.dossiers.quotes.index`
- **Action**: `Modules\Customs\Http\Controllers\QuoteController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Customs\Http\Resources\CustomsRecordResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $dossier`
- **Eager Loading (`with`/`load`)**: `'lines'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/customs/dossiers/{id}/quotes/from-grid`

- **Route Name**: `api.v1.customs.dossiers.quotes.from-grid`
- **Action**: `Modules\Customs\Http\Controllers\QuoteController@fromGrid`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Customs\Http\Requests\GridQuoteRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `tariff_grid_id`: `['sometimes', 'nullable', 'uuid', CustomsRules::exists('customs_tariff_grids')]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Customs\Http\Resources\CustomsRecordResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $dossier`
- **Service / Action Calls**: `$this->pricing->quoteFromGrid()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/customs/dossiers/{id}/quotes/spot`

- **Route Name**: `api.v1.customs.dossiers.quotes.spot`
- **Action**: `Modules\Customs\Http\Controllers\QuoteController@spot`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Customs\Http\Requests\SpotQuoteRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `valid_until`: `['sometimes', 'nullable', 'date']`
    - `lines`: `['required', 'array', 'min:1']`
    - `lines.*.description`: `['required', 'string', 'max:255']`
    - `lines.*.quantity`: `['required', 'numeric', 'gt:0']`
    - `lines.*.unit_price`: `['required', 'numeric', 'min:0']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Customs\Http\Resources\CustomsRecordResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $dossier`
- **Service / Action Calls**: `$this->pricing->spotQuote()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/customs/import-bills`

- **Route Name**: `api.v1.customs.import-bills.index`
- **Action**: `Modules\Customs\Http\Controllers\ImportBillController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Customs\Http\Resources\CustomsRecordResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', CustomsImportBill::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/customs/import-bills`

- **Route Name**: `api.v1.customs.import-bills.store`
- **Action**: `Modules\Customs\Http\Controllers\ImportBillController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Customs\Http\Requests\SaveImportBillRequest`
  - `authorize()`: `return true;`
  - `prepareForValidation()`: `if (is_string($this->input('currency'))) {
    $this->merge(['currency' => strtoupper($this->input('currency'))]);
}`
  - **Regole**:
    - `bill_number`: `['required', 'string', 'max:40', Rule::unique('customs_import_bills', 'bill_number')->where('tenant_id', app(TenantContext::class)->getTenantId())]`
    - `bill_date`: `['required', 'date']`
    - `declaration_id`: `['nullable', 'uuid', CustomsRules::exists('customs_goods_declarations')]`
    - `passive_invoice_id`: `['nullable', 'uuid', CustomsRules::exists('passive_invoices')]`
    - `broker_invoice_reference`: `['nullable', 'string', 'max:50']`
    - `currency`: `['required', 'string', 'size:3', 'alpha']`
    - `customs_value`: `['required', 'numeric', 'min:0', 'max:9999999999999']`
    - `duty_amount`: `['required', 'numeric', 'min:0', 'max:9999999999999']`
    - `ancillary_costs`: `['nullable', 'numeric', 'min:0', 'max:9999999999999']`
    - `vat_rate`: `['required', 'numeric', 'min:0', 'max:100']`
    - `import_vat_amount`: `['nullable', 'numeric', 'min:0', 'max:9999999999999']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Customs\Http\Resources\CustomsRecordResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', CustomsImportBill::class`
- **Service / Action Calls**: `$this->bills->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/customs/import-bills/{id}`

- **Route Name**: `api.v1.customs.import-bills.show`
- **Action**: `Modules\Customs\Http\Controllers\ImportBillController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Customs\Http\Resources\CustomsRecordResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $bill`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/customs/import-bills/{id}/post`

- **Route Name**: `api.v1.customs.import-bills.post`
- **Action**: `Modules\Customs\Http\Controllers\ImportBillController@post`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Customs\Http\Resources\CustomsRecordResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'post', $bill`
- **Service / Action Calls**: `$this->bills->post()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/customs/import-bills/{id}/reconciliation`

- **Route Name**: `api.v1.customs.import-bills.reconciliation`
- **Action**: `Modules\Customs\Http\Controllers\ImportBillController@reconciliation`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->bills->reconcile($bill)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $bill`
- **Service / Action Calls**: `$this->bills->reconcile()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/customs/ledger/reconciliation`

- **Route Name**: `api.v1.customs.ledger.reconciliation`
- **Action**: `Modules\Customs\Http\Controllers\CustomsLedgerController@reconciliation`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `date_from`: `['required', 'date']`
  - `date_to`: `['required', 'date', 'after_or_equal:date_from']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->reconciliation->forPeriod($this->tenant()->id, $period['date_from'], $period['date_to'])])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'reconcile', CustomsLedgerPosting::class`
- **Service / Action Calls**: `$this->reconciliation->forPeriod()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/customs/master-data/{type}`

- **Route Name**: `api.v1.customs.master-data.index`
- **Action**: `Modules\Customs\Http\Controllers\MasterDataController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs`

#### Parametri di Route e Query String
- **Route Params**: `type`
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `search`
  - `valid_on`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Customs\Http\Resources\CustomsRecordResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', $model`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/customs/master-data/{type}`

- **Route Name**: `api.v1.customs.master-data.store`
- **Action**: `Modules\Customs\Http\Controllers\MasterDataController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs`

#### Parametri di Route e Query String
- **Route Params**: `type`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Customs\Http\Requests\SaveMasterDataRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$required, 'string', 'max:12']`
    - `tariff_code`: `[$this->route('type') === 'statistical-keys' ? $required : 'prohibited', 'string', 'max:12']`
    - `name_de`: `['sometimes', 'nullable', 'string', 'max:500']`
    - `name_fr`: `['sometimes', 'nullable', 'string', 'max:500']`
    - `name_it`: `['sometimes', 'nullable', 'string', 'max:500']`
    - `name_en`: `['sometimes', 'nullable', 'string', 'max:500']`
    - `valid_from`: `['sometimes', 'nullable', 'date']`
    - `valid_to`: `['sometimes', 'nullable', 'date', 'after_or_equal:valid_from']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Customs\Http\Resources\CustomsRecordResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', $model`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/customs/master-data/{type}/{id}`

- **Route Name**: `api.v1.customs.master-data.update`
- **Action**: `Modules\Customs\Http\Controllers\MasterDataController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs`

#### Parametri di Route e Query String
- **Route Params**: `type`, `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Customs\Http\Requests\SaveMasterDataRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$required, 'string', 'max:12']`
    - `tariff_code`: `[$this->route('type') === 'statistical-keys' ? $required : 'prohibited', 'string', 'max:12']`
    - `name_de`: `['sometimes', 'nullable', 'string', 'max:500']`
    - `name_fr`: `['sometimes', 'nullable', 'string', 'max:500']`
    - `name_it`: `['sometimes', 'nullable', 'string', 'max:500']`
    - `name_en`: `['sometimes', 'nullable', 'string', 'max:500']`
    - `valid_from`: `['sometimes', 'nullable', 'date']`
    - `valid_to`: `['sometimes', 'nullable', 'date', 'after_or_equal:valid_from']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Customs\Http\Resources\CustomsRecordResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $record`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/customs/master-data/{type}/{id}`

- **Route Name**: `api.v1.customs.master-data.destroy`
- **Action**: `Modules\Customs\Http\Controllers\MasterDataController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs`

#### Parametri di Route e Query String
- **Route Params**: `type`, `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $record`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/customs/origin-certificates`

- **Route Name**: `api.v1.customs.origin-certificates.index`
- **Action**: `Modules\Customs\Http\Controllers\OriginCertificateController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `status`: `['nullable', Rule::in(OriginCertificateStatus::values())]`
  - `certificate_type`: `['nullable', Rule::in(OriginCertificateType::values())]`
  - `invoice_id`: `['nullable', 'uuid']`
  - `search`: `['nullable', 'string', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Customs\Http\Resources\OriginCertificateResource`
  - `id`: `$this->id`
  - `certificate_type`: `$this->certificate_type`
  - `certificate_number`: `$this->certificate_number`
  - `status`: `$this->status`
  - `is_expired`: `$this->isExpired()`
  - `invoice_id`: `$this->invoice_id`
  - `declaration_id`: `$this->declaration_id`
  - `free_trade_agreement_id`: `$this->free_trade_agreement_id`
  - `agreement_code`: `$this->agreement_code`
  - `exporter_name`: `$this->exporter_name`
  - `exporter_address`: `$this->exporter_address`
  - `exporter_country`: `$this->exporter_country`
  - `exporter_identifier`: `$this->exporter_identifier`
  - `consignee_name`: `$this->consignee_name`
  - `consignee_address`: `$this->consignee_address`
  - `consignee_country`: `$this->consignee_country`
  - `origin_country`: `$this->origin_country`
  - `destination_country`: `$this->destination_country`
  - `transport_details`: `$this->transport_details`
  - `remarks`: `$this->remarks`
  - `invoice_number`: `$this->invoice_number`
  - `invoice_date`: `$this->invoice_date?->toDateString()`
  - `currency`: `$this->currency`
  - `issuing_authority`: `$this->issuing_authority`
  - `issuing_place`: `$this->issuing_place`
  - `issued_on`: `$this->issued_on->toDateString()`
  - `valid_from`: `$this->valid_from->toDateString()`
  - `valid_until`: `$this->valid_until->toDateString()`
  - `evaluation`: `$this->evaluation`
  - `cancelled_at`: `$this->cancelled_at?->toIso8601String()`
  - `cancellation_reason`: `$this->cancellation_reason`
  - `replaces_id`: `$this->replaces_id`
  - `replaced_by_id`: `$this->replaced_by_id`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(static fn(CustomsOriginCertificateLine $line): array => ['id' => $line->id, 'line_number' => $line->line_number, 'invoice_item_id' => $line->invoice_item_id, 'description' => $line->description, 'hs_code' => $line->hs_code, 'origin_criterion' => $line->origin_criterion, 'origin_criterion_detail' => $line->origin_criterion_detail, 'country_of_origin' => $line->country_of_origin, 'quantity' => $line->quantity, 'unit' => $line->unit, 'gross_weight_kg' => $line->gross_weight_kg, 'value' => $line->value])->all())`
  - `lines_count`: `$this->whenCounted('lines')`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', CustomsOriginCertificate::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/customs/origin-certificates`

- **Route Name**: `api.v1.customs.origin-certificates.store`
- **Action**: `Modules\Customs\Http\Controllers\OriginCertificateController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Customs\Http\Requests\IssueOriginCertificateRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `invoice_id`: `['required', 'uuid', Rule::exists('invoices', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')]`
    - `certificate_type`: `['required', Rule::in(OriginCertificateType::values())]`
    - `declaration_id`: `['nullable', 'uuid', CustomsRules::exists('customs_goods_declarations')]`
    - `certificate_number`: `['nullable', 'string', 'max:40', Rule::unique('customs_origin_certificates', 'certificate_number')->where('tenant_id', $tenantId)]`
    - `issuing_authority`: `['required', 'string', 'max:160']`
    - `issuing_place`: `['nullable', 'string', 'max:120']`
    - `issued_on`: `['nullable', 'date']`
    - `transport_details`: `['nullable', 'string', 'max:2000']`
    - `remarks`: `['nullable', 'string', 'max:2000']`
    - `lines`: `['nullable', 'array', 'max:500']`
    - `lines.*.invoice_item_id`: `['required', 'uuid', 'distinct']`
    - `lines.*.hs_code`: `['nullable', 'string', 'max:12']`
    - `lines.*.origin_criterion`: `['nullable', Rule::in(OriginCriterion::values())]`
    - `lines.*.origin_criterion_detail`: `['nullable', 'string', 'max:120']`
    - `lines.*.gross_weight_kg`: `['nullable', 'numeric', 'min:0', 'max:999999999']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Customs\Http\Resources\OriginCertificateResource`
  - `id`: `$this->id`
  - `certificate_type`: `$this->certificate_type`
  - `certificate_number`: `$this->certificate_number`
  - `status`: `$this->status`
  - `is_expired`: `$this->isExpired()`
  - `invoice_id`: `$this->invoice_id`
  - `declaration_id`: `$this->declaration_id`
  - `free_trade_agreement_id`: `$this->free_trade_agreement_id`
  - `agreement_code`: `$this->agreement_code`
  - `exporter_name`: `$this->exporter_name`
  - `exporter_address`: `$this->exporter_address`
  - `exporter_country`: `$this->exporter_country`
  - `exporter_identifier`: `$this->exporter_identifier`
  - `consignee_name`: `$this->consignee_name`
  - `consignee_address`: `$this->consignee_address`
  - `consignee_country`: `$this->consignee_country`
  - `origin_country`: `$this->origin_country`
  - `destination_country`: `$this->destination_country`
  - `transport_details`: `$this->transport_details`
  - `remarks`: `$this->remarks`
  - `invoice_number`: `$this->invoice_number`
  - `invoice_date`: `$this->invoice_date?->toDateString()`
  - `currency`: `$this->currency`
  - `issuing_authority`: `$this->issuing_authority`
  - `issuing_place`: `$this->issuing_place`
  - `issued_on`: `$this->issued_on->toDateString()`
  - `valid_from`: `$this->valid_from->toDateString()`
  - `valid_until`: `$this->valid_until->toDateString()`
  - `evaluation`: `$this->evaluation`
  - `cancelled_at`: `$this->cancelled_at?->toIso8601String()`
  - `cancellation_reason`: `$this->cancellation_reason`
  - `replaces_id`: `$this->replaces_id`
  - `replaced_by_id`: `$this->replaced_by_id`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(static fn(CustomsOriginCertificateLine $line): array => ['id' => $line->id, 'line_number' => $line->line_number, 'invoice_item_id' => $line->invoice_item_id, 'description' => $line->description, 'hs_code' => $line->hs_code, 'origin_criterion' => $line->origin_criterion, 'origin_criterion_detail' => $line->origin_criterion_detail, 'country_of_origin' => $line->country_of_origin, 'quantity' => $line->quantity, 'unit' => $line->unit, 'gross_weight_kg' => $line->gross_weight_kg, 'value' => $line->value])->all())`
  - `lines_count`: `$this->whenCounted('lines')`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', CustomsOriginCertificate::class`
- **Service / Action Calls**: `$this->certificates->issue()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/customs/origin-certificates/eligibility`

- **Route Name**: `api.v1.customs.origin-certificates.eligibility`
- **Action**: `Modules\Customs\Http\Controllers\OriginCertificateController@eligibility`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Customs\Http\Requests\EvaluateOriginCertificateRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `invoice_id`: `['required', 'uuid', Rule::exists('invoices', 'id')->where('tenant_id', app(TenantContext::class)->getTenantId())->whereNull('deleted_at')]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $this->certificates->eligibility($invoice)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', CustomsOriginCertificate::class`
- **Eager Loading (`with`/`load`)**: `'items'`
- **Service / Action Calls**: `$this->certificates->eligibility()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/customs/origin-certificates/{id}`

- **Route Name**: `api.v1.customs.origin-certificates.show`
- **Action**: `Modules\Customs\Http\Controllers\OriginCertificateController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Customs\Http\Resources\OriginCertificateResource`
  - `id`: `$this->id`
  - `certificate_type`: `$this->certificate_type`
  - `certificate_number`: `$this->certificate_number`
  - `status`: `$this->status`
  - `is_expired`: `$this->isExpired()`
  - `invoice_id`: `$this->invoice_id`
  - `declaration_id`: `$this->declaration_id`
  - `free_trade_agreement_id`: `$this->free_trade_agreement_id`
  - `agreement_code`: `$this->agreement_code`
  - `exporter_name`: `$this->exporter_name`
  - `exporter_address`: `$this->exporter_address`
  - `exporter_country`: `$this->exporter_country`
  - `exporter_identifier`: `$this->exporter_identifier`
  - `consignee_name`: `$this->consignee_name`
  - `consignee_address`: `$this->consignee_address`
  - `consignee_country`: `$this->consignee_country`
  - `origin_country`: `$this->origin_country`
  - `destination_country`: `$this->destination_country`
  - `transport_details`: `$this->transport_details`
  - `remarks`: `$this->remarks`
  - `invoice_number`: `$this->invoice_number`
  - `invoice_date`: `$this->invoice_date?->toDateString()`
  - `currency`: `$this->currency`
  - `issuing_authority`: `$this->issuing_authority`
  - `issuing_place`: `$this->issuing_place`
  - `issued_on`: `$this->issued_on->toDateString()`
  - `valid_from`: `$this->valid_from->toDateString()`
  - `valid_until`: `$this->valid_until->toDateString()`
  - `evaluation`: `$this->evaluation`
  - `cancelled_at`: `$this->cancelled_at?->toIso8601String()`
  - `cancellation_reason`: `$this->cancellation_reason`
  - `replaces_id`: `$this->replaces_id`
  - `replaced_by_id`: `$this->replaced_by_id`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(static fn(CustomsOriginCertificateLine $line): array => ['id' => $line->id, 'line_number' => $line->line_number, 'invoice_item_id' => $line->invoice_item_id, 'description' => $line->description, 'hs_code' => $line->hs_code, 'origin_criterion' => $line->origin_criterion, 'origin_criterion_detail' => $line->origin_criterion_detail, 'country_of_origin' => $line->country_of_origin, 'quantity' => $line->quantity, 'unit' => $line->unit, 'gross_weight_kg' => $line->gross_weight_kg, 'value' => $line->value])->all())`
  - `lines_count`: `$this->whenCounted('lines')`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $certificate`
- **Eager Loading (`with`/`load`)**: `'lines'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/customs/origin-certificates/{id}/cancel`

- **Route Name**: `api.v1.customs.origin-certificates.cancel`
- **Action**: `Modules\Customs\Http\Controllers\OriginCertificateController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Customs\Http\Requests\CancelOriginCertificateRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['required', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Customs\Http\Resources\OriginCertificateResource`
  - `id`: `$this->id`
  - `certificate_type`: `$this->certificate_type`
  - `certificate_number`: `$this->certificate_number`
  - `status`: `$this->status`
  - `is_expired`: `$this->isExpired()`
  - `invoice_id`: `$this->invoice_id`
  - `declaration_id`: `$this->declaration_id`
  - `free_trade_agreement_id`: `$this->free_trade_agreement_id`
  - `agreement_code`: `$this->agreement_code`
  - `exporter_name`: `$this->exporter_name`
  - `exporter_address`: `$this->exporter_address`
  - `exporter_country`: `$this->exporter_country`
  - `exporter_identifier`: `$this->exporter_identifier`
  - `consignee_name`: `$this->consignee_name`
  - `consignee_address`: `$this->consignee_address`
  - `consignee_country`: `$this->consignee_country`
  - `origin_country`: `$this->origin_country`
  - `destination_country`: `$this->destination_country`
  - `transport_details`: `$this->transport_details`
  - `remarks`: `$this->remarks`
  - `invoice_number`: `$this->invoice_number`
  - `invoice_date`: `$this->invoice_date?->toDateString()`
  - `currency`: `$this->currency`
  - `issuing_authority`: `$this->issuing_authority`
  - `issuing_place`: `$this->issuing_place`
  - `issued_on`: `$this->issued_on->toDateString()`
  - `valid_from`: `$this->valid_from->toDateString()`
  - `valid_until`: `$this->valid_until->toDateString()`
  - `evaluation`: `$this->evaluation`
  - `cancelled_at`: `$this->cancelled_at?->toIso8601String()`
  - `cancellation_reason`: `$this->cancellation_reason`
  - `replaces_id`: `$this->replaces_id`
  - `replaced_by_id`: `$this->replaced_by_id`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(static fn(CustomsOriginCertificateLine $line): array => ['id' => $line->id, 'line_number' => $line->line_number, 'invoice_item_id' => $line->invoice_item_id, 'description' => $line->description, 'hs_code' => $line->hs_code, 'origin_criterion' => $line->origin_criterion, 'origin_criterion_detail' => $line->origin_criterion_detail, 'country_of_origin' => $line->country_of_origin, 'quantity' => $line->quantity, 'unit' => $line->unit, 'gross_weight_kg' => $line->gross_weight_kg, 'value' => $line->value])->all())`
  - `lines_count`: `$this->whenCounted('lines')`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $certificate`
- **Service / Action Calls**: `$this->certificates->cancel()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/customs/origin-certificates/{id}/pdf`

- **Route Name**: `api.v1.customs.origin-certificates.pdf`
- **Action**: `Modules\Customs\Http\Controllers\OriginCertificateController@pdf`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Customs\Http\Requests\CustomsDocumentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `language`: `['sometimes', Rule::in(array_keys(CustomsDocumentService::LanguagePairs))]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $certificate`
- **Service / Action Calls**: `$this->documents->render()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/customs/origin-certificates/{id}/replace`

- **Route Name**: `api.v1.customs.origin-certificates.replace`
- **Action**: `Modules\Customs\Http\Controllers\OriginCertificateController@replace`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Customs\Http\Requests\ReplaceOriginCertificateRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['required', 'string', 'max:2000']`
    - `issuing_authority`: `['sometimes', 'string', 'max:160']`
    - `issuing_place`: `['nullable', 'string', 'max:120']`
    - `issued_on`: `['nullable', 'date']`
    - `transport_details`: `['nullable', 'string', 'max:2000']`
    - `remarks`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Customs\Http\Resources\OriginCertificateResource`
  - `id`: `$this->id`
  - `certificate_type`: `$this->certificate_type`
  - `certificate_number`: `$this->certificate_number`
  - `status`: `$this->status`
  - `is_expired`: `$this->isExpired()`
  - `invoice_id`: `$this->invoice_id`
  - `declaration_id`: `$this->declaration_id`
  - `free_trade_agreement_id`: `$this->free_trade_agreement_id`
  - `agreement_code`: `$this->agreement_code`
  - `exporter_name`: `$this->exporter_name`
  - `exporter_address`: `$this->exporter_address`
  - `exporter_country`: `$this->exporter_country`
  - `exporter_identifier`: `$this->exporter_identifier`
  - `consignee_name`: `$this->consignee_name`
  - `consignee_address`: `$this->consignee_address`
  - `consignee_country`: `$this->consignee_country`
  - `origin_country`: `$this->origin_country`
  - `destination_country`: `$this->destination_country`
  - `transport_details`: `$this->transport_details`
  - `remarks`: `$this->remarks`
  - `invoice_number`: `$this->invoice_number`
  - `invoice_date`: `$this->invoice_date?->toDateString()`
  - `currency`: `$this->currency`
  - `issuing_authority`: `$this->issuing_authority`
  - `issuing_place`: `$this->issuing_place`
  - `issued_on`: `$this->issued_on->toDateString()`
  - `valid_from`: `$this->valid_from->toDateString()`
  - `valid_until`: `$this->valid_until->toDateString()`
  - `evaluation`: `$this->evaluation`
  - `cancelled_at`: `$this->cancelled_at?->toIso8601String()`
  - `cancellation_reason`: `$this->cancellation_reason`
  - `replaces_id`: `$this->replaces_id`
  - `replaced_by_id`: `$this->replaced_by_id`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(static fn(CustomsOriginCertificateLine $line): array => ['id' => $line->id, 'line_number' => $line->line_number, 'invoice_item_id' => $line->invoice_item_id, 'description' => $line->description, 'hs_code' => $line->hs_code, 'origin_criterion' => $line->origin_criterion, 'origin_criterion_detail' => $line->origin_criterion_detail, 'country_of_origin' => $line->country_of_origin, 'quantity' => $line->quantity, 'unit' => $line->unit, 'gross_weight_kg' => $line->gross_weight_kg, 'value' => $line->value])->all())`
  - `lines_count`: `$this->whenCounted('lines')`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $certificate`
- **Service / Action Calls**: `$this->certificates->replace()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/customs/quotes/{id}/status`

- **Route Name**: `api.v1.customs.quotes.status`
- **Action**: `Modules\Customs\Http\Controllers\QuoteController@status`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Customs\Http\Requests\QuoteStatusRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `status`: `['required', 'string', 'in:sent,accepted,rejected']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Customs\Http\Resources\CustomsRecordResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $quote`
- **Service / Action Calls**: `$this->pricing->setStatus()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/customs/service-discounts`

- **Route Name**: `api.v1.customs.service-discounts.index`
- **Action**: `Modules\Customs\Http\Controllers\TariffGridController@discounts`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Customs\Http\Resources\CustomsRecordResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', CustomsServiceDiscount::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/customs/service-discounts`

- **Route Name**: `api.v1.customs.service-discounts.save`
- **Action**: `Modules\Customs\Http\Controllers\TariffGridController@saveDiscount`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Customs\Http\Requests\SaveServiceDiscountRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `contact_id`: `['required', 'uuid', CustomsRules::exists('contacts')]`
    - `service_type`: `['required', 'string', 'max:40']`
    - `discount_percent`: `['required', 'numeric', 'between:0,100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Customs\Http\Resources\CustomsRecordResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', CustomsServiceDiscount::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/customs/settings`

- **Route Name**: `api.v1.customs.settings.show`
- **Action**: `Modules\Customs\Http\Controllers\CustomsSettingsController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Customs\Http\Resources\CustomsRecordResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', CustomsSettings::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/customs/settings`

- **Route Name**: `api.v1.customs.settings.update`
- **Action**: `Modules\Customs\Http\Controllers\CustomsSettingsController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Customs\Http\Requests\SaveCustomsSettingsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `channel`: `['sometimes', Rule::enum(CustomsChannel::class)]`
    - `auto_retrieve`: `['sometimes', 'boolean']`
    - `trader_identification_number`: `['sometimes', 'nullable', 'string', 'max:17']`
    - `declarant_number`: `['sometimes', 'nullable', 'integer', 'between:0,999999']`
    - `declarant_name`: `['sometimes', 'nullable', 'string', 'max:35']`
    - `declarant_street`: `['sometimes', 'nullable', 'string', 'max:35']`
    - `declarant_postal_code`: `['sometimes', 'nullable', 'string', 'max:9']`
    - `declarant_city`: `['sometimes', 'nullable', 'string', 'max:35']`
    - `declarant_country`: `['sometimes', 'nullable', ...CustomsRules::country()]`
    - `customs_account`: `['sometimes', 'nullable', 'digits_between:1,8']`
    - `vat_account`: `['sometimes', 'nullable', 'digits_between:1,8']`
    - `vat_number`: `['sometimes', 'nullable', 'string', 'max:12']`
    - `receipt_role`: `['sometimes', 'nullable', 'integer', 'in:0,1,2']`
    - `duty_expense_account_id`: `['sometimes', 'nullable', 'uuid', CustomsRules::exists('chart_of_accounts')]`
    - `customs_payable_account_id`: `['sometimes', 'nullable', 'uuid', CustomsRules::exists('chart_of_accounts')]`
    - `import_vat_account_id`: `['sometimes', 'nullable', 'uuid', CustomsRules::exists('chart_of_accounts')]`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Customs\Http\Resources\CustomsRecordResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', CustomsSettings::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/customs/shipment-requests`

- **Route Name**: `api.v1.customs.shipment-requests.index`
- **Action**: `Modules\Customs\Http\Controllers\ShipmentRequestController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `status`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Customs\Http\Resources\CustomsRecordResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', CustomsShipmentRequest::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/customs/shipment-requests/{id}/accept`

- **Route Name**: `api.v1.customs.shipment-requests.accept`
- **Action**: `Modules\Customs\Http\Controllers\ShipmentRequestController@accept`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Customs\Http\Requests\AcceptShipmentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `currency`: `['required', 'string', 'size:3']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Customs\Http\Resources\CustomsRecordResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $shipment`
- **Service / Action Calls**: `$this->dossiers->acceptRequest()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/customs/shipment-requests/{id}/refuse`

- **Route Name**: `api.v1.customs.shipment-requests.refuse`
- **Action**: `Modules\Customs\Http\Controllers\ShipmentRequestController@refuse`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Customs\Http\Resources\CustomsRecordResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $shipment`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($shipment->status !== ShipmentRequestStatus::Pending)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/customs/tariff-grids`

- **Route Name**: `api.v1.customs.tariff-grids.index`
- **Action**: `Modules\Customs\Http\Controllers\TariffGridController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Customs\Http\Resources\CustomsRecordResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', CustomsTariffGrid::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/customs/tariff-grids`

- **Route Name**: `api.v1.customs.tariff-grids.store`
- **Action**: `Modules\Customs\Http\Controllers\TariffGridController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Customs\Http\Requests\SaveTariffGridRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `[$required, 'string', 'max:120']`
    - `service_type`: `[$required, 'string', 'max:40']`
    - `currency`: `[$required, 'string', 'size:3']`
    - `valid_from`: `['sometimes', 'nullable', 'date']`
    - `valid_to`: `['sometimes', 'nullable', 'date', 'after_or_equal:valid_from']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Customs\Http\Resources\CustomsRecordResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', CustomsTariffGrid::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/customs/tariff-grids/{id}`

- **Route Name**: `api.v1.customs.tariff-grids.show`
- **Action**: `Modules\Customs\Http\Controllers\TariffGridController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Customs\Http\Resources\CustomsRecordResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $grid`
- **Eager Loading (`with`/`load`)**: `'rates'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/customs/tariff-grids/{id}`

- **Route Name**: `api.v1.customs.tariff-grids.update`
- **Action**: `Modules\Customs\Http\Controllers\TariffGridController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Customs\Http\Requests\SaveTariffGridRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `[$required, 'string', 'max:120']`
    - `service_type`: `[$required, 'string', 'max:40']`
    - `currency`: `[$required, 'string', 'size:3']`
    - `valid_from`: `['sometimes', 'nullable', 'date']`
    - `valid_to`: `['sometimes', 'nullable', 'date', 'after_or_equal:valid_from']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Customs\Http\Resources\CustomsRecordResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $grid`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/customs/tariff-grids/{id}`

- **Route Name**: `api.v1.customs.tariff-grids.destroy`
- **Action**: `Modules\Customs\Http\Controllers\TariffGridController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $grid`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `POST /api/v1/customs/tariff-grids/{id}/rates`

- **Route Name**: `api.v1.customs.tariff-grids.rates.store`
- **Action**: `Modules\Customs\Http\Controllers\TariffGridController@storeRate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Customs\Http\Requests\SaveTariffRateRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `destination_country`: `['sometimes', 'nullable', ...CustomsRules::country()]`
    - `min_weight_kg`: `['sometimes', 'numeric', 'min:0']`
    - `max_weight_kg`: `['sometimes', 'nullable', 'numeric', 'gte:min_weight_kg']`
    - `min_volume_m3`: `['sometimes', 'numeric', 'min:0']`
    - `max_volume_m3`: `['sometimes', 'nullable', 'numeric', 'gte:min_volume_m3']`
    - `basis`: `['required', Rule::enum(RateBasis::class)]`
    - `rate`: `['required', 'numeric', 'min:0']`
    - `minimum_charge`: `['sometimes', 'numeric', 'min:0']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Customs\Http\Resources\CustomsRecordResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $grid`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/customs/tariff-grids/{id}/rates/{rateId}`

- **Route Name**: `api.v1.customs.tariff-grids.rates.destroy`
- **Action**: `Modules\Customs\Http\Controllers\TariffGridController@destroyRate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs`

#### Parametri di Route e Query String
- **Route Params**: `id`, `rateId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $grid`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/customs/tariff-history`

- **Route Name**: `api.v1.customs.tariff-history`
- **Action**: `Modules\Customs\Http\Controllers\DeclarationController@tariffHistory`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $page->items(), 'meta' => ['total' => $page->total(), 'current_page' => $page->currentPage(), 'last_page' => $page->lastPage()]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', CustomsDeclaration::class`
- **Service / Action Calls**: `$this->declarations->tariffHistory()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/customs/trade-compliance/dashboard`

- **Route Name**: `api.v1.customs.trade-compliance.dashboard`
- **Action**: `Modules\Customs\Http\Controllers\TradeComplianceController@dashboard`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $this->proof->dashboard()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', CustomsDeclaration::class`
- **Service / Action Calls**: `$this->proof->dashboard()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/portal/customs/{token}/dossiers`

- **Route Name**: `api.v1.portal.customs.dossiers`
- **Action**: `Modules\Customs\Http\Controllers\CustomsPortalController@dossiers`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`

#### Parametri di Route e Query String
- **Route Params**: `token`
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **Inline Response**: `response()->json(['data' => $dossiers->items(), 'meta' => ['current_page' => $dossiers->currentPage(), 'last_page' => $dossiers->lastPage(), 'per_page' => $dossiers->perPage(), 'total' => $dossiers->total()]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tokens->logActivity()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/portal/customs/{token}/shipment-requests`

- **Route Name**: `api.v1.portal.customs.shipment-requests.index`
- **Action**: `Modules\Customs\Http\Controllers\CustomsPortalController@requests`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`

#### Parametri di Route e Query String
- **Route Params**: `token`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **Inline Response**: `response()->json(['data' => CustomsShipmentRequest::query()->where('contact_id', $access->contact_id)->latest()->limit(100)->get()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/portal/customs/{token}/shipment-requests`

- **Route Name**: `api.v1.portal.customs.shipment-requests.store`
- **Action**: `Modules\Customs\Http\Controllers\CustomsPortalController@storeRequest`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`

#### Parametri di Route e Query String
- **Route Params**: `token`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Customs\Http\Requests\PortalShipmentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `service_type`: `['required', 'string', 'max:40']`
    - `direction`: `['required', ...CustomsRules::direction()]`
    - `origin_country`: `['required', ...CustomsRules::country()]`
    - `destination_country`: `['required', ...CustomsRules::country()]`
    - `gross_weight_kg`: `['required', 'numeric', 'gt:0']`
    - `volume_m3`: `['sometimes', 'numeric', 'min:0']`
    - `packages`: `['required', 'integer', 'min:1']`
    - `pickup_on`: `['sometimes', 'nullable', 'date']`
    - `notes`: `['sometimes', 'nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 201, 404, 422)
- **Inline Response**: `response()->json(['data' => $shipment->refresh()], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tokens->logActivity()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

