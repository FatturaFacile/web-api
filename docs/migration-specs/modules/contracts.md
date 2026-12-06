# Modulo: CONTRACTS

Totale endpoint: **81**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/clm/clause-templates` | `api.v1.clm.clause-templates.index` | `Modules\Contracts\Http\Controllers\Clm\ClmClauseTemplateController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts` |
| `POST` | `/api/v1/clm/clause-templates` | `api.v1.clm.clause-templates.store` | `Modules\Contracts\Http\Controllers\Clm\ClmClauseTemplateController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts` |
| `PUT` | `/api/v1/clm/clause-templates/{id}` | `api.v1.clm.clause-templates.update` | `Modules\Contracts\Http\Controllers\Clm\ClmClauseTemplateController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts` |
| `DELETE` | `/api/v1/clm/clause-templates/{id}` | `api.v1.clm.clause-templates.destroy` | `Modules\Contracts\Http\Controllers\Clm\ClmClauseTemplateController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts` |
| `GET|HEAD` | `/api/v1/clm/contracts` | `api.v1.clm.contracts.index` | `Modules\Contracts\Http\Controllers\Clm\ClmContractController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts` |
| `POST` | `/api/v1/clm/contracts` | `api.v1.clm.contracts.store` | `Modules\Contracts\Http\Controllers\Clm\ClmContractController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts` |
| `GET|HEAD` | `/api/v1/clm/contracts/cancellation-radar` | `api.v1.clm.contracts.cancellation-radar` | `Modules\Contracts\Http\Controllers\Clm\ClmContractController@cancellationRadar` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts` |
| `GET|HEAD` | `/api/v1/clm/contracts/{id}` | `api.v1.clm.contracts.show` | `Modules\Contracts\Http\Controllers\Clm\ClmContractController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts` |
| `PUT` | `/api/v1/clm/contracts/{id}` | `api.v1.clm.contracts.update` | `Modules\Contracts\Http\Controllers\Clm\ClmContractController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts` |
| `POST` | `/api/v1/clm/contracts/{id}/links` | `api.v1.clm.links.store` | `Modules\Contracts\Http\Controllers\Clm\ClmLinkedRecordController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts` |
| `DELETE` | `/api/v1/clm/contracts/{id}/links/{linkId}` | `api.v1.clm.links.destroy` | `Modules\Contracts\Http\Controllers\Clm\ClmLinkedRecordController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts` |
| `POST` | `/api/v1/clm/contracts/{id}/obligations` | `api.v1.clm.obligations.store` | `Modules\Contracts\Http\Controllers\Clm\ClmObligationController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts` |
| `POST` | `/api/v1/clm/contracts/{id}/renew-index` | `api.v1.clm.contracts.renew-index` | `Modules\Contracts\Http\Controllers\Clm\ClmContractController@renewAndIndex` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts` |
| `POST` | `/api/v1/clm/contracts/{id}/send-signature` | `api.v1.clm.contracts.send-signature` | `Modules\Contracts\Http\Controllers\Clm\ClmContractController@sendForSignature` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts` |
| `POST` | `/api/v1/clm/contracts/{id}/signatures/double-art-1341` | `api.v1.clm.contracts.signatures.double-art-1341` | `Modules\Contracts\Http\Controllers\Clm\ClmContractController@signDoubleArt1341` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts` |
| `POST` | `/api/v1/clm/contracts/{id}/signatures/primary` | `api.v1.clm.contracts.signatures.primary` | `Modules\Contracts\Http\Controllers\Clm\ClmContractController@signPrimary` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts` |
| `POST` | `/api/v1/clm/contracts/{id}/termination-notice` | `api.v1.clm.contracts.termination-notice` | `Modules\Contracts\Http\Controllers\Clm\ClmContractController@recordTerminationNotice` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts` |
| `POST` | `/api/v1/clm/contracts/{id}/versions` | `api.v1.clm.contracts.versions.store` | `Modules\Contracts\Http\Controllers\Clm\ClmContractController@storeVersion` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts` |
| `GET|HEAD` | `/api/v1/clm/obligations/compliance` | `api.v1.clm.obligations.compliance` | `Modules\Contracts\Http\Controllers\Clm\ClmObligationController@compliance` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts` |
| `PUT` | `/api/v1/clm/obligations/{obligationId}` | `api.v1.clm.obligations.update` | `Modules\Contracts\Http\Controllers\Clm\ClmObligationController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts` |
| `POST` | `/api/v1/clm/obligations/{obligationId}/complete` | `api.v1.clm.obligations.complete` | `Modules\Contracts\Http\Controllers\Clm\ClmObligationController@complete` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts` |
| `POST` | `/api/v1/clm/obligations/{obligationId}/waive` | `api.v1.clm.obligations.waive` | `Modules\Contracts\Http\Controllers\Clm\ClmObligationController@waive` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts` |
| `GET|HEAD` | `/api/v1/contract-authoring/clauses` | `api.v1.contract-authoring.clauses.index` | `Modules\Contracts\Http\Controllers\ClauseController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts` |
| `POST` | `/api/v1/contract-authoring/clauses` | `api.v1.contract-authoring.clauses.store` | `Modules\Contracts\Http\Controllers\ClauseController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts` |
| `GET|HEAD` | `/api/v1/contract-authoring/clauses/{id}` | `api.v1.contract-authoring.clauses.show` | `Modules\Contracts\Http\Controllers\ClauseController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts` |
| `PUT` | `/api/v1/contract-authoring/clauses/{id}` | `api.v1.contract-authoring.clauses.update` | `Modules\Contracts\Http\Controllers\ClauseController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts` |
| `POST` | `/api/v1/contract-authoring/clauses/{id}/fallbacks` | `api.v1.contract-authoring.clauses.fallbacks.store` | `Modules\Contracts\Http\Controllers\ClauseController@addFallback` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts` |
| `DELETE` | `/api/v1/contract-authoring/clauses/{id}/fallbacks/{fallbackId}` | `api.v1.contract-authoring.clauses.fallbacks.destroy` | `Modules\Contracts\Http\Controllers\ClauseController@destroyFallback` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts` |
| `POST` | `/api/v1/contract-authoring/clauses/{id}/status` | `api.v1.contract-authoring.clauses.status` | `Modules\Contracts\Http\Controllers\ClauseController@transition` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts` |
| `POST` | `/api/v1/contract-authoring/clauses/{id}/versions` | `api.v1.contract-authoring.clauses.versions.store` | `Modules\Contracts\Http\Controllers\ClauseController@addVersion` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts` |
| `POST` | `/api/v1/contract-authoring/contract-comments/{id}/resolve` | `api.v1.contract-authoring.comments.resolve` | `Modules\Contracts\Http\Controllers\DocumentVersionController@resolveComment` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts` |
| `GET|HEAD` | `/api/v1/contract-authoring/contracts/{kind}/{id}/rounds` | `api.v1.contract-authoring.rounds.index` | `Modules\Contracts\Http\Controllers\NegotiationRoundController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts` |
| `POST` | `/api/v1/contract-authoring/contracts/{kind}/{id}/rounds` | `api.v1.contract-authoring.rounds.store` | `Modules\Contracts\Http\Controllers\NegotiationRoundController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts` |
| `GET|HEAD` | `/api/v1/contract-authoring/contracts/{kind}/{id}/signature-requests` | `api.v1.contract-authoring.signature-requests.index` | `Modules\Contracts\Http\Controllers\SignatureRequestController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts` |
| `POST` | `/api/v1/contract-authoring/contracts/{kind}/{id}/signature-requests` | `api.v1.contract-authoring.signature-requests.store` | `Modules\Contracts\Http\Controllers\SignatureRequestController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts` |
| `GET|HEAD` | `/api/v1/contract-authoring/contracts/{kind}/{id}/versions` | `api.v1.contract-authoring.versions.index` | `Modules\Contracts\Http\Controllers\DocumentVersionController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts` |
| `POST` | `/api/v1/contract-authoring/contracts/{kind}/{id}/versions` | `api.v1.contract-authoring.versions.store` | `Modules\Contracts\Http\Controllers\DocumentVersionController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts` |
| `GET|HEAD` | `/api/v1/contract-authoring/contracts/{kind}/{id}/versions/compare` | `api.v1.contract-authoring.versions.compare` | `Modules\Contracts\Http\Controllers\DocumentVersionController@compare` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts` |
| `POST` | `/api/v1/contract-authoring/contracts/{kind}/{id}/versions/from-template` | `api.v1.contract-authoring.versions.from-template` | `Modules\Contracts\Http\Controllers\DocumentVersionController@fromTemplate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts` |
| `GET|HEAD` | `/api/v1/contract-authoring/document-versions/{id}` | `api.v1.contract-authoring.versions.show` | `Modules\Contracts\Http\Controllers\DocumentVersionController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts` |
| `GET|HEAD` | `/api/v1/contract-authoring/document-versions/{id}/comments` | `api.v1.contract-authoring.comments.index` | `Modules\Contracts\Http\Controllers\DocumentVersionController@comments` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts` |
| `POST` | `/api/v1/contract-authoring/document-versions/{id}/comments` | `api.v1.contract-authoring.comments.store` | `Modules\Contracts\Http\Controllers\DocumentVersionController@addComment` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts` |
| `POST` | `/api/v1/contract-authoring/negotiation-rounds/{id}/close` | `api.v1.contract-authoring.rounds.close` | `Modules\Contracts\Http\Controllers\NegotiationRoundController@close` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts` |
| `GET|HEAD` | `/api/v1/contract-authoring/signature-providers` | `api.v1.contract-authoring.signature-providers.index` | `Modules\Contracts\Http\Controllers\SignatureRequestController@providers` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts` |
| `GET|HEAD` | `/api/v1/contract-authoring/signature-requests/{id}` | `api.v1.contract-authoring.signature-requests.show` | `Modules\Contracts\Http\Controllers\SignatureRequestController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts` |
| `POST` | `/api/v1/contract-authoring/signature-requests/{id}/cancel` | `api.v1.contract-authoring.signature-requests.cancel` | `Modules\Contracts\Http\Controllers\SignatureRequestController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts` |
| `POST` | `/api/v1/contract-authoring/signature-requests/{id}/decline` | `api.v1.contract-authoring.signature-requests.decline` | `Modules\Contracts\Http\Controllers\SignatureRequestController@decline` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts` |
| `POST` | `/api/v1/contract-authoring/signature-requests/{id}/send` | `api.v1.contract-authoring.signature-requests.send` | `Modules\Contracts\Http\Controllers\SignatureRequestController@send` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts` |
| `POST` | `/api/v1/contract-authoring/signature-requests/{id}/sign` | `api.v1.contract-authoring.signature-requests.sign` | `Modules\Contracts\Http\Controllers\SignatureRequestController@sign` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts` |
| `GET|HEAD` | `/api/v1/contract-authoring/templates` | `api.v1.contract-authoring.templates.index` | `Modules\Contracts\Http\Controllers\ContractTemplateController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts` |
| `POST` | `/api/v1/contract-authoring/templates` | `api.v1.contract-authoring.templates.store` | `Modules\Contracts\Http\Controllers\ContractTemplateController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts` |
| `GET|HEAD` | `/api/v1/contract-authoring/templates/{id}` | `api.v1.contract-authoring.templates.show` | `Modules\Contracts\Http\Controllers\ContractTemplateController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts` |
| `PUT` | `/api/v1/contract-authoring/templates/{id}` | `api.v1.contract-authoring.templates.update` | `Modules\Contracts\Http\Controllers\ContractTemplateController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts` |
| `DELETE` | `/api/v1/contract-authoring/templates/{id}` | `api.v1.contract-authoring.templates.destroy` | `Modules\Contracts\Http\Controllers\ContractTemplateController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts` |
| `POST` | `/api/v1/contract-authoring/templates/{id}/preview` | `api.v1.contract-authoring.templates.preview` | `Modules\Contracts\Http\Controllers\ContractTemplateController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts` |
| `GET|HEAD` | `/api/v1/contract-register` | `contracts.index` | `Modules\Contracts\Http\Controllers\ContractRegisterController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts` |
| `POST` | `/api/v1/contract-register` | `contracts.store` | `Modules\Contracts\Http\Controllers\ContractRegisterController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts` |
| `GET|HEAD` | `/api/v1/contract-register/alerts` | `contracts.alerts` | `Modules\Contracts\Http\Controllers\ContractRegisterController@alerts` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts` |
| `POST` | `/api/v1/contract-register/alerts/{id}/acknowledge` | `contracts.alerts.acknowledge` | `Modules\Contracts\Http\Controllers\ContractRegisterController@acknowledgeAlert` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts` |
| `GET|HEAD` | `/api/v1/contract-register/obligations` | `contracts.obligations.index` | `Modules\Contracts\Http\Controllers\ContractObligationController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts` |
| `PUT` | `/api/v1/contract-register/obligations/{obligationId}` | `contracts.obligations.update` | `Modules\Contracts\Http\Controllers\ContractObligationController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts` |
| `DELETE` | `/api/v1/contract-register/obligations/{obligationId}` | `contracts.obligations.destroy` | `Modules\Contracts\Http\Controllers\ContractObligationController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts` |
| `POST` | `/api/v1/contract-register/obligations/{obligationId}/complete` | `contracts.obligations.complete` | `Modules\Contracts\Http\Controllers\ContractObligationController@complete` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts` |
| `POST` | `/api/v1/contract-register/obligations/{obligationId}/waive` | `contracts.obligations.waive` | `Modules\Contracts\Http\Controllers\ContractObligationController@waive` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts` |
| `GET|HEAD` | `/api/v1/contract-register/{kind}/{id}` | `contracts.show` | `Modules\Contracts\Http\Controllers\ContractRegisterController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts` |
| `GET|HEAD` | `/api/v1/contract-register/{kind}/{id}/documents` | `contracts.documents.index` | `Modules\Contracts\Http\Controllers\ContractDocumentController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts` |
| `POST` | `/api/v1/contract-register/{kind}/{id}/documents` | `contracts.documents.store` | `Modules\Contracts\Http\Controllers\ContractDocumentController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts` |
| `DELETE` | `/api/v1/contract-register/{kind}/{id}/documents/{documentId}` | `contracts.documents.destroy` | `Modules\Contracts\Http\Controllers\ContractDocumentController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts` |
| `GET|HEAD` | `/api/v1/contract-register/{kind}/{id}/history` | `contracts.history` | `Modules\Contracts\Http\Controllers\ContractLifecycleController@history` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts` |
| `POST` | `/api/v1/contract-register/{kind}/{id}/notice` | `contracts.notice` | `Modules\Contracts\Http\Controllers\ContractRegisterController@giveNotice` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts` |
| `GET|HEAD` | `/api/v1/contract-register/{kind}/{id}/obligations` | `contracts.obligations.contract` | `Modules\Contracts\Http\Controllers\ContractObligationController@forContract` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts` |
| `POST` | `/api/v1/contract-register/{kind}/{id}/obligations` | `contracts.obligations.store` | `Modules\Contracts\Http\Controllers\ContractObligationController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts` |
| `GET|HEAD` | `/api/v1/contract-register/{kind}/{id}/parties` | `contracts.parties.index` | `Modules\Contracts\Http\Controllers\ContractPartyController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts` |
| `POST` | `/api/v1/contract-register/{kind}/{id}/parties` | `contracts.parties.store` | `Modules\Contracts\Http\Controllers\ContractPartyController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts` |
| `DELETE` | `/api/v1/contract-register/{kind}/{id}/parties/{partyId}` | `contracts.parties.destroy` | `Modules\Contracts\Http\Controllers\ContractPartyController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts` |
| `POST` | `/api/v1/contract-register/{kind}/{id}/renew` | `contracts.renew` | `Modules\Contracts\Http\Controllers\ContractRegisterController@renew` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts` |
| `PUT` | `/api/v1/contract-register/{kind}/{id}/terms` | `contracts.terms` | `Modules\Contracts\Http\Controllers\ContractRegisterController@updateTerms` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts` |
| `POST` | `/api/v1/contract-register/{kind}/{id}/transition` | `contracts.transition` | `Modules\Contracts\Http\Controllers\ContractLifecycleController@transition` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts` |
| `GET|HEAD` | `/api/v1/public/contract-signing/{token}` | `api.v1.public.contract-signing.show` | `Modules\Contracts\Http\Controllers\PublicSigningController@show` | `api, Illuminate\Routing\Middleware\ThrottleRequests:30,1` |
| `POST` | `/api/v1/public/contract-signing/{token}/decline` | `api.v1.public.contract-signing.decline` | `Modules\Contracts\Http\Controllers\PublicSigningController@decline` | `api, Illuminate\Routing\Middleware\ThrottleRequests:30,1` |
| `POST` | `/api/v1/public/contract-signing/{token}/sign` | `api.v1.public.contract-signing.sign` | `Modules\Contracts\Http\Controllers\PublicSigningController@sign` | `api, Illuminate\Routing\Middleware\ThrottleRequests:30,1` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/clm/clause-templates`

- **Route Name**: `api.v1.clm.clause-templates.index`
- **Action**: `Modules\Contracts\Http\Controllers\Clm\ClmClauseTemplateController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `category`
  - `governing_law`
  - `is_onerous_art_1341`
  - `search`
  - `active_only`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Contracts\Http\Resources\Clm\ClmClauseTemplateResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `is_global`: `$this->tenant_id === null`
  - `code`: `$this->code`
  - `category`: `$this->category->value`
  - `title`: `$this->localizedTitle($locale)`
  - `title_translations`: `$this->title_translations`
  - `body`: `$this->localizedBody($locale)`
  - `body_translations`: `$this->body_translations`
  - `is_onerous_art_1341`: `(bool) $this->is_onerous_art_1341`
  - `governing_law`: `$this->governing_law->value`
  - `version`: `$this->version`
  - `is_active`: `(bool) $this->is_active`
  - `sort_order`: `$this->sort_order`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', ContractClauseTemplate::class`
- **Service / Action Calls**: `$this->queryHandler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/clm/clause-templates`

- **Route Name**: `api.v1.clm.clause-templates.store`
- **Action**: `Modules\Contracts\Http\Controllers\Clm\ClmClauseTemplateController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Contracts\Http\Requests\Clm\SaveClmClauseTemplateRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$isUpdate ? 'sometimes' : 'required', 'string', 'max:64']`
    - `category`: `[$isUpdate ? 'sometimes' : 'required', 'string', Rule::in(ClauseCategory::values())]`
    - `title`: `[$isUpdate ? 'sometimes' : 'required', 'string', 'max:255']`
    - `title_translations`: `['nullable', 'array']`
    - `title_translations.it`: `['nullable', 'string', 'max:255']`
    - `title_translations.en`: `['nullable', 'string', 'max:255']`
    - `title_translations.de`: `['nullable', 'string', 'max:255']`
    - `title_translations.fr`: `['nullable', 'string', 'max:255']`
    - `body`: `[$isUpdate ? 'sometimes' : 'required', 'string']`
    - `body_translations`: `['nullable', 'array']`
    - `body_translations.it`: `['nullable', 'string']`
    - `body_translations.en`: `['nullable', 'string']`
    - `body_translations.de`: `['nullable', 'string']`
    - `body_translations.fr`: `['nullable', 'string']`
    - `is_onerous_art_1341`: `['sometimes', 'boolean']`
    - `governing_law`: `['sometimes', 'string', Rule::in(GoverningLaw::values())]`
    - `is_active`: `['sometimes', 'boolean']`
    - `sort_order`: `['sometimes', 'integer', 'min:0', 'max:65535']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Contracts\Http\Resources\Clm\ClmClauseTemplateResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `is_global`: `$this->tenant_id === null`
  - `code`: `$this->code`
  - `category`: `$this->category->value`
  - `title`: `$this->localizedTitle($locale)`
  - `title_translations`: `$this->title_translations`
  - `body`: `$this->localizedBody($locale)`
  - `body_translations`: `$this->body_translations`
  - `is_onerous_art_1341`: `(bool) $this->is_onerous_art_1341`
  - `governing_law`: `$this->governing_law->value`
  - `version`: `$this->version`
  - `is_active`: `(bool) $this->is_active`
  - `sort_order`: `$this->sort_order`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', ContractClauseTemplate::class`
- **Service / Action Calls**: `$this->commandHandler->handle()`, `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/clm/clause-templates/{id}`

- **Route Name**: `api.v1.clm.clause-templates.update`
- **Action**: `Modules\Contracts\Http\Controllers\Clm\ClmClauseTemplateController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Contracts\Http\Requests\Clm\SaveClmClauseTemplateRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$isUpdate ? 'sometimes' : 'required', 'string', 'max:64']`
    - `category`: `[$isUpdate ? 'sometimes' : 'required', 'string', Rule::in(ClauseCategory::values())]`
    - `title`: `[$isUpdate ? 'sometimes' : 'required', 'string', 'max:255']`
    - `title_translations`: `['nullable', 'array']`
    - `title_translations.it`: `['nullable', 'string', 'max:255']`
    - `title_translations.en`: `['nullable', 'string', 'max:255']`
    - `title_translations.de`: `['nullable', 'string', 'max:255']`
    - `title_translations.fr`: `['nullable', 'string', 'max:255']`
    - `body`: `[$isUpdate ? 'sometimes' : 'required', 'string']`
    - `body_translations`: `['nullable', 'array']`
    - `body_translations.it`: `['nullable', 'string']`
    - `body_translations.en`: `['nullable', 'string']`
    - `body_translations.de`: `['nullable', 'string']`
    - `body_translations.fr`: `['nullable', 'string']`
    - `is_onerous_art_1341`: `['sometimes', 'boolean']`
    - `governing_law`: `['sometimes', 'string', Rule::in(GoverningLaw::values())]`
    - `is_active`: `['sometimes', 'boolean']`
    - `sort_order`: `['sometimes', 'integer', 'min:0', 'max:65535']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Contracts\Http\Resources\Clm\ClmClauseTemplateResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `is_global`: `$this->tenant_id === null`
  - `code`: `$this->code`
  - `category`: `$this->category->value`
  - `title`: `$this->localizedTitle($locale)`
  - `title_translations`: `$this->title_translations`
  - `body`: `$this->localizedBody($locale)`
  - `body_translations`: `$this->body_translations`
  - `is_onerous_art_1341`: `(bool) $this->is_onerous_art_1341`
  - `governing_law`: `$this->governing_law->value`
  - `version`: `$this->version`
  - `is_active`: `(bool) $this->is_active`
  - `sort_order`: `$this->sort_order`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $model`
- **Service / Action Calls**: `$this->commandHandler->handle()`, `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/clm/clause-templates/{id}`

- **Route Name**: `api.v1.clm.clause-templates.destroy`
- **Action**: `Modules\Contracts\Http\Controllers\Clm\ClmClauseTemplateController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, 'Clause template deleted')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $model`
- **Service / Action Calls**: `$this->commandHandler->handle()`, `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/clm/contracts`

- **Route Name**: `api.v1.clm.contracts.index`
- **Action**: `Modules\Contracts\Http\Controllers\Clm\ClmContractController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `status`
  - `category`
  - `counterparty_type`
  - `counterparty_id`
  - `legal_entity_id`
  - `currency`
  - `indexation_rule`
  - `governing_law`
  - `radar_bucket`
  - `deadline_within_days`
  - `requires_double_signature_art_1341`
  - `search`
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Contracts\Http\Resources\Clm\ClmContractResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `legal_entity_id`: `$this->legal_entity_id`
  - `contract_number`: `$this->contract_number`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `counterparty_type`: `$this->counterparty_type->value`
  - `counterparty_id`: `$this->counterparty_id`
  - `counterparty_name`: `$this->counterparty_name`
  - `category`: `$this->category->value`
  - `effective_date`: `$this->effective_date->toDateString()`
  - `initial_end_date`: `$this->initial_end_date?->toDateString()`
  - `renewal_type`: `$this->renewal_type->value`
  - `renewal_term_months`: `$this->renewal_term_months`
  - `termination_notice_days`: `$this->termination_notice_days`
  - `last_valid_cancellation_date`: `$this->last_valid_cancellation_date?->toDateString()`
  - `days_until_cancellation_deadline`: `$daysLeft`
  - `radar_bucket`: `$bucket`
  - `total_contract_value`: `(string) $this->total_contract_value`
  - `consumed_contract_value`: `(string) $this->consumed_contract_value`
  - `remaining_value`: `$this->remainingValue()`
  - `burn_down_percentage`: `$this->burnDownPercentage()`
  - `currency`: `$this->currency`
  - `indexation_rule`: `$this->indexation_rule->value`
  - `indexation_percentage`: `$this->indexation_percentage !== null ? (string) $this->indexation_percentage : null`
  - `last_indexed_at`: `$this->last_indexed_at?->toIso8601String()`
  - `next_indexation_date`: `$this->next_indexation_date?->toDateString()`
  - `status`: `$this->status->value`
  - `requires_double_signature_art_1341`: `(bool) $this->requires_double_signature_art_1341`
  - `governing_law`: `$this->governing_law->value`
  - `owner_user_id`: `$this->owner_user_id`
  - `owner_name`: `$this->whenLoaded('owner', fn(): ?string => $this->owner?->name)`
  - `dms_document_id`: `$this->dms_document_id`
  - `signature_envelope_id`: `$this->signature_envelope_id`
  - `primary_signed_at`: `$this->primary_signed_at?->toIso8601String()`
  - `double_signature_art_1341_signed_at`: `$this->double_signature_art_1341_signed_at?->toIso8601String()`
  - `notice_sent_date`: `$this->notice_sent_date?->toDateString()`
  - `notice_method`: `$this->notice_method`
  - `notice_protocol_reference`: `$this->notice_protocol_reference`
  - `notice_attachment_id`: `$this->notice_attachment_id`
  - `notice_is_late`: `(bool) $this->notice_is_late`
  - `current_version_number`: `$this->current_version_number`
  - `obligations_count`: `$this->whenCounted('obligations')`
  - `clauses_count`: `$this->whenCounted('clauses')`
  - `linked_records_count`: `$this->whenCounted('linkedRecords')`
  - `clauses`: `ClmContractClauseResource::collection($this->whenLoaded('clauses'))`
  - `obligations`: `ClmObligationResource::collection($this->whenLoaded('obligations'))`
  - `versions`: `ClmVersionResource::collection($this->whenLoaded('versions'))`
  - `linked_records`: `ClmLinkedRecordResource::collection($this->whenLoaded('linkedRecords'))`
  - `signature_workflows`: `ClmSignatureWorkflowResource::collection($this->whenLoaded('signatureWorkflows'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Contracts\Http\Resources\Clm\ClmContractClauseResource`**:
    - `id`: `$this->id`
    - `contract_id`: `$this->contract_id`
    - `clause_template_id`: `$this->clause_template_id`
    - `clause_code`: `$this->clause_code`
    - `category`: `$this->category->value`
    - `title`: `$this->title`
    - `body`: `$this->body`
    - `is_onerous_art_1341`: `(bool) $this->is_onerous_art_1341`
    - `is_custom_override`: `(bool) $this->is_custom_override`
    - `clause_version`: `$this->clause_version`
    - `sort_order`: `$this->sort_order`
    - `art_1341_acknowledged_at`: `$this->art_1341_acknowledged_at?->toIso8601String()`
    - `art_1341_acknowledged_by`: `$this->art_1341_acknowledged_by`
  - **Nested Resource `Modules\Contracts\Http\Resources\Clm\ClmObligationResource`**:
    - `id`: `$this->id`
    - `contract_id`: `$this->contract_id`
    - `contract_number`: `$this->whenLoaded('contract', fn(): ?string => $this->contract?->contract_number)`
    - `contract_title`: `$this->whenLoaded('contract', fn(): ?string => $this->contract?->title)`
    - `title`: `$this->title`
    - `description`: `$this->description`
    - `obligation_type`: `$this->obligation_type->value`
    - `owner_user_id`: `$this->owner_user_id`
    - `owner_name`: `$this->whenLoaded('owner', fn(): ?string => $this->owner?->name)`
    - `due_date`: `$this->due_date->toDateString()`
    - `recurrence_rule`: `$this->recurrence_rule`
    - `status`: `$this->status->value`
    - `completed_at`: `$this->completed_at?->toIso8601String()`
    - `completed_by_user_id`: `$this->completed_by_user_id`
    - `evidence_document_id`: `$this->evidence_document_id`
    - `completion_notes`: `$this->completion_notes`
    - `parent_obligation_id`: `$this->parent_obligation_id`
  - **Nested Resource `Modules\Contracts\Http\Resources\Clm\ClmVersionResource`**:
    - `id`: `$this->id`
    - `contract_id`: `$this->contract_id`
    - `version_number`: `$this->version_number`
    - `change_summary`: `$this->change_summary`
    - `diff_payload`: `$this->diff_payload`
    - `snapshot_payload`: `$this->snapshot_payload`
    - `document_file_id`: `$this->document_file_id`
    - `content_hash`: `$this->content_hash`
    - `created_by`: `$this->created_by`
    - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\Contracts\Http\Resources\Clm\ClmLinkedRecordResource`**:
    - `id`: `$this->id`
    - `contract_id`: `$this->contract_id`
    - `module_code`: `$this->module_code->value`
    - `linked_entity_type`: `$this->linked_entity_type`
    - `linked_entity_id`: `$this->linked_entity_id`
    - `external_reference`: `$this->external_reference`
    - `committed_amount`: `(string) $this->committed_amount`
    - `consumed_amount`: `(string) $this->consumed_amount`
    - `currency`: `$this->currency`
    - `sync_indexation`: `(bool) $this->sync_indexation`
    - `last_synced_at`: `$this->last_synced_at?->toIso8601String()`
  - **Nested Resource `Modules\Contracts\Http\Resources\Clm\ClmSignatureWorkflowResource`**:
    - `id`: `$this->id`
    - `contract_id`: `$this->contract_id`
    - `contract_version_id`: `$this->contract_version_id`
    - `envelope_id`: `$this->envelope_id`
    - `governing_law`: `$this->governing_law->value`
    - `jurisdiction`: `$this->jurisdiction`
    - `requires_double_signature_art_1341`: `(bool) $this->requires_double_signature_art_1341`
    - `onerous_clause_ids`: `$this->onerous_clause_ids ?? []`
    - `onerous_clause_summary`: `$this->onerous_clause_summary ?? []`
    - `status`: `$this->status`
    - `signer_name`: `$this->signer_name`
    - `signer_email`: `$this->signer_email`
    - `primary_signature_signed_at`: `$this->primary_signature_signed_at?->toIso8601String()`
    - `primary_signature_hash`: `$this->primary_signature_hash`
    - `double_signature_signed_at`: `$this->double_signature_signed_at?->toIso8601String()`
    - `double_signature_hash`: `$this->double_signature_hash`
    - `double_signature_acknowledgment_text`: `$this->double_signature_acknowledgment_text`
    - `sent_at`: `$this->sent_at?->toIso8601String()`
    - `completed_at`: `$this->completed_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', ContractAgreement::class`
- **Service / Action Calls**: `$this->listHandler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/clm/contracts`

- **Route Name**: `api.v1.clm.contracts.store`
- **Action**: `Modules\Contracts\Http\Controllers\Clm\ClmContractController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Contracts\Http\Requests\Clm\DraftClmContractRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `legal_entity_id`: `['nullable', 'uuid']`
    - `contract_number`: `['nullable', 'string', 'max:64']`
    - `title`: `['required', 'string', 'max:255']`
    - `description`: `['nullable', 'string', 'max:5000']`
    - `counterparty_type`: `['required', 'string', Rule::in(CounterpartyType::values())]`
    - `counterparty_id`: `['nullable', 'uuid']`
    - `counterparty_name`: `['nullable', 'string', 'max:255']`
    - `category`: `['required', 'string', Rule::in(ContractCategory::values())]`
    - `effective_date`: `['required', 'date']`
    - `initial_end_date`: `['nullable', 'date', 'after_or_equal:effective_date']`
    - `renewal_type`: `['required', 'string', Rule::in(RenewalType::values())]`
    - `renewal_term_months`: `['nullable', 'integer', 'min:1', 'max:600']`
    - `termination_notice_days`: `['required', 'integer', 'min:0', 'max:3650']`
    - `total_contract_value`: `['required', 'numeric', 'min:0']`
    - `currency`: `['required', 'string', 'size:3']`
    - `indexation_rule`: `['required', 'string', Rule::in(IndexationRule::values())]`
    - `indexation_percentage`: `['nullable', 'numeric', 'min:-100', 'max:100']`
    - `next_indexation_date`: `['nullable', 'date']`
    - `governing_law`: `['required', 'string', Rule::in(GoverningLaw::values())]`
    - `owner_user_id`: `['nullable', 'uuid']`
    - `requires_double_signature_art_1341`: `['sometimes', 'boolean']`
    - `clause_template_ids`: `['sometimes', 'array']`
    - `clause_template_ids.*`: `['uuid']`
    - `custom_clauses`: `['sometimes', 'array']`
    - `custom_clauses.*.clause_code`: `['nullable', 'string', 'max:64']`
    - `custom_clauses.*.category`: `['required', 'string', Rule::in(ClauseCategory::values())]`
    - `custom_clauses.*.title`: `['required', 'string', 'max:255']`
    - `custom_clauses.*.body`: `['required', 'string']`
    - `custom_clauses.*.is_onerous_art_1341`: `['sometimes', 'boolean']`
    - `metadata`: `['nullable', 'array']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Contracts\Http\Resources\Clm\ClmContractResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `legal_entity_id`: `$this->legal_entity_id`
  - `contract_number`: `$this->contract_number`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `counterparty_type`: `$this->counterparty_type->value`
  - `counterparty_id`: `$this->counterparty_id`
  - `counterparty_name`: `$this->counterparty_name`
  - `category`: `$this->category->value`
  - `effective_date`: `$this->effective_date->toDateString()`
  - `initial_end_date`: `$this->initial_end_date?->toDateString()`
  - `renewal_type`: `$this->renewal_type->value`
  - `renewal_term_months`: `$this->renewal_term_months`
  - `termination_notice_days`: `$this->termination_notice_days`
  - `last_valid_cancellation_date`: `$this->last_valid_cancellation_date?->toDateString()`
  - `days_until_cancellation_deadline`: `$daysLeft`
  - `radar_bucket`: `$bucket`
  - `total_contract_value`: `(string) $this->total_contract_value`
  - `consumed_contract_value`: `(string) $this->consumed_contract_value`
  - `remaining_value`: `$this->remainingValue()`
  - `burn_down_percentage`: `$this->burnDownPercentage()`
  - `currency`: `$this->currency`
  - `indexation_rule`: `$this->indexation_rule->value`
  - `indexation_percentage`: `$this->indexation_percentage !== null ? (string) $this->indexation_percentage : null`
  - `last_indexed_at`: `$this->last_indexed_at?->toIso8601String()`
  - `next_indexation_date`: `$this->next_indexation_date?->toDateString()`
  - `status`: `$this->status->value`
  - `requires_double_signature_art_1341`: `(bool) $this->requires_double_signature_art_1341`
  - `governing_law`: `$this->governing_law->value`
  - `owner_user_id`: `$this->owner_user_id`
  - `owner_name`: `$this->whenLoaded('owner', fn(): ?string => $this->owner?->name)`
  - `dms_document_id`: `$this->dms_document_id`
  - `signature_envelope_id`: `$this->signature_envelope_id`
  - `primary_signed_at`: `$this->primary_signed_at?->toIso8601String()`
  - `double_signature_art_1341_signed_at`: `$this->double_signature_art_1341_signed_at?->toIso8601String()`
  - `notice_sent_date`: `$this->notice_sent_date?->toDateString()`
  - `notice_method`: `$this->notice_method`
  - `notice_protocol_reference`: `$this->notice_protocol_reference`
  - `notice_attachment_id`: `$this->notice_attachment_id`
  - `notice_is_late`: `(bool) $this->notice_is_late`
  - `current_version_number`: `$this->current_version_number`
  - `obligations_count`: `$this->whenCounted('obligations')`
  - `clauses_count`: `$this->whenCounted('clauses')`
  - `linked_records_count`: `$this->whenCounted('linkedRecords')`
  - `clauses`: `ClmContractClauseResource::collection($this->whenLoaded('clauses'))`
  - `obligations`: `ClmObligationResource::collection($this->whenLoaded('obligations'))`
  - `versions`: `ClmVersionResource::collection($this->whenLoaded('versions'))`
  - `linked_records`: `ClmLinkedRecordResource::collection($this->whenLoaded('linkedRecords'))`
  - `signature_workflows`: `ClmSignatureWorkflowResource::collection($this->whenLoaded('signatureWorkflows'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Contracts\Http\Resources\Clm\ClmContractClauseResource`**:
    - `id`: `$this->id`
    - `contract_id`: `$this->contract_id`
    - `clause_template_id`: `$this->clause_template_id`
    - `clause_code`: `$this->clause_code`
    - `category`: `$this->category->value`
    - `title`: `$this->title`
    - `body`: `$this->body`
    - `is_onerous_art_1341`: `(bool) $this->is_onerous_art_1341`
    - `is_custom_override`: `(bool) $this->is_custom_override`
    - `clause_version`: `$this->clause_version`
    - `sort_order`: `$this->sort_order`
    - `art_1341_acknowledged_at`: `$this->art_1341_acknowledged_at?->toIso8601String()`
    - `art_1341_acknowledged_by`: `$this->art_1341_acknowledged_by`
  - **Nested Resource `Modules\Contracts\Http\Resources\Clm\ClmObligationResource`**:
    - `id`: `$this->id`
    - `contract_id`: `$this->contract_id`
    - `contract_number`: `$this->whenLoaded('contract', fn(): ?string => $this->contract?->contract_number)`
    - `contract_title`: `$this->whenLoaded('contract', fn(): ?string => $this->contract?->title)`
    - `title`: `$this->title`
    - `description`: `$this->description`
    - `obligation_type`: `$this->obligation_type->value`
    - `owner_user_id`: `$this->owner_user_id`
    - `owner_name`: `$this->whenLoaded('owner', fn(): ?string => $this->owner?->name)`
    - `due_date`: `$this->due_date->toDateString()`
    - `recurrence_rule`: `$this->recurrence_rule`
    - `status`: `$this->status->value`
    - `completed_at`: `$this->completed_at?->toIso8601String()`
    - `completed_by_user_id`: `$this->completed_by_user_id`
    - `evidence_document_id`: `$this->evidence_document_id`
    - `completion_notes`: `$this->completion_notes`
    - `parent_obligation_id`: `$this->parent_obligation_id`
  - **Nested Resource `Modules\Contracts\Http\Resources\Clm\ClmVersionResource`**:
    - `id`: `$this->id`
    - `contract_id`: `$this->contract_id`
    - `version_number`: `$this->version_number`
    - `change_summary`: `$this->change_summary`
    - `diff_payload`: `$this->diff_payload`
    - `snapshot_payload`: `$this->snapshot_payload`
    - `document_file_id`: `$this->document_file_id`
    - `content_hash`: `$this->content_hash`
    - `created_by`: `$this->created_by`
    - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\Contracts\Http\Resources\Clm\ClmLinkedRecordResource`**:
    - `id`: `$this->id`
    - `contract_id`: `$this->contract_id`
    - `module_code`: `$this->module_code->value`
    - `linked_entity_type`: `$this->linked_entity_type`
    - `linked_entity_id`: `$this->linked_entity_id`
    - `external_reference`: `$this->external_reference`
    - `committed_amount`: `(string) $this->committed_amount`
    - `consumed_amount`: `(string) $this->consumed_amount`
    - `currency`: `$this->currency`
    - `sync_indexation`: `(bool) $this->sync_indexation`
    - `last_synced_at`: `$this->last_synced_at?->toIso8601String()`
  - **Nested Resource `Modules\Contracts\Http\Resources\Clm\ClmSignatureWorkflowResource`**:
    - `id`: `$this->id`
    - `contract_id`: `$this->contract_id`
    - `contract_version_id`: `$this->contract_version_id`
    - `envelope_id`: `$this->envelope_id`
    - `governing_law`: `$this->governing_law->value`
    - `jurisdiction`: `$this->jurisdiction`
    - `requires_double_signature_art_1341`: `(bool) $this->requires_double_signature_art_1341`
    - `onerous_clause_ids`: `$this->onerous_clause_ids ?? []`
    - `onerous_clause_summary`: `$this->onerous_clause_summary ?? []`
    - `status`: `$this->status`
    - `signer_name`: `$this->signer_name`
    - `signer_email`: `$this->signer_email`
    - `primary_signature_signed_at`: `$this->primary_signature_signed_at?->toIso8601String()`
    - `primary_signature_hash`: `$this->primary_signature_hash`
    - `double_signature_signed_at`: `$this->double_signature_signed_at?->toIso8601String()`
    - `double_signature_hash`: `$this->double_signature_hash`
    - `double_signature_acknowledgment_text`: `$this->double_signature_acknowledgment_text`
    - `sent_at`: `$this->sent_at?->toIso8601String()`
    - `completed_at`: `$this->completed_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', ContractAgreement::class`
- **Service / Action Calls**: `$this->draftHandler->handle()`, `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/clm/contracts/cancellation-radar`

- **Route Name**: `api.v1.clm.contracts.cancellation-radar`
- **Action**: `Modules\Contracts\Http\Controllers\Clm\ClmContractController@cancellationRadar`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `as_of`
  - `legal_entity_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($radar, 'Cancellation Radar')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', ContractAgreement::class`
- **Service / Action Calls**: `$this->radarHandler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/clm/contracts/{id}`

- **Route Name**: `api.v1.clm.contracts.show`
- **Action**: `Modules\Contracts\Http\Controllers\Clm\ClmContractController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Contracts\Http\Resources\Clm\ClmContractResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `legal_entity_id`: `$this->legal_entity_id`
  - `contract_number`: `$this->contract_number`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `counterparty_type`: `$this->counterparty_type->value`
  - `counterparty_id`: `$this->counterparty_id`
  - `counterparty_name`: `$this->counterparty_name`
  - `category`: `$this->category->value`
  - `effective_date`: `$this->effective_date->toDateString()`
  - `initial_end_date`: `$this->initial_end_date?->toDateString()`
  - `renewal_type`: `$this->renewal_type->value`
  - `renewal_term_months`: `$this->renewal_term_months`
  - `termination_notice_days`: `$this->termination_notice_days`
  - `last_valid_cancellation_date`: `$this->last_valid_cancellation_date?->toDateString()`
  - `days_until_cancellation_deadline`: `$daysLeft`
  - `radar_bucket`: `$bucket`
  - `total_contract_value`: `(string) $this->total_contract_value`
  - `consumed_contract_value`: `(string) $this->consumed_contract_value`
  - `remaining_value`: `$this->remainingValue()`
  - `burn_down_percentage`: `$this->burnDownPercentage()`
  - `currency`: `$this->currency`
  - `indexation_rule`: `$this->indexation_rule->value`
  - `indexation_percentage`: `$this->indexation_percentage !== null ? (string) $this->indexation_percentage : null`
  - `last_indexed_at`: `$this->last_indexed_at?->toIso8601String()`
  - `next_indexation_date`: `$this->next_indexation_date?->toDateString()`
  - `status`: `$this->status->value`
  - `requires_double_signature_art_1341`: `(bool) $this->requires_double_signature_art_1341`
  - `governing_law`: `$this->governing_law->value`
  - `owner_user_id`: `$this->owner_user_id`
  - `owner_name`: `$this->whenLoaded('owner', fn(): ?string => $this->owner?->name)`
  - `dms_document_id`: `$this->dms_document_id`
  - `signature_envelope_id`: `$this->signature_envelope_id`
  - `primary_signed_at`: `$this->primary_signed_at?->toIso8601String()`
  - `double_signature_art_1341_signed_at`: `$this->double_signature_art_1341_signed_at?->toIso8601String()`
  - `notice_sent_date`: `$this->notice_sent_date?->toDateString()`
  - `notice_method`: `$this->notice_method`
  - `notice_protocol_reference`: `$this->notice_protocol_reference`
  - `notice_attachment_id`: `$this->notice_attachment_id`
  - `notice_is_late`: `(bool) $this->notice_is_late`
  - `current_version_number`: `$this->current_version_number`
  - `obligations_count`: `$this->whenCounted('obligations')`
  - `clauses_count`: `$this->whenCounted('clauses')`
  - `linked_records_count`: `$this->whenCounted('linkedRecords')`
  - `clauses`: `ClmContractClauseResource::collection($this->whenLoaded('clauses'))`
  - `obligations`: `ClmObligationResource::collection($this->whenLoaded('obligations'))`
  - `versions`: `ClmVersionResource::collection($this->whenLoaded('versions'))`
  - `linked_records`: `ClmLinkedRecordResource::collection($this->whenLoaded('linkedRecords'))`
  - `signature_workflows`: `ClmSignatureWorkflowResource::collection($this->whenLoaded('signatureWorkflows'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Contracts\Http\Resources\Clm\ClmContractClauseResource`**:
    - `id`: `$this->id`
    - `contract_id`: `$this->contract_id`
    - `clause_template_id`: `$this->clause_template_id`
    - `clause_code`: `$this->clause_code`
    - `category`: `$this->category->value`
    - `title`: `$this->title`
    - `body`: `$this->body`
    - `is_onerous_art_1341`: `(bool) $this->is_onerous_art_1341`
    - `is_custom_override`: `(bool) $this->is_custom_override`
    - `clause_version`: `$this->clause_version`
    - `sort_order`: `$this->sort_order`
    - `art_1341_acknowledged_at`: `$this->art_1341_acknowledged_at?->toIso8601String()`
    - `art_1341_acknowledged_by`: `$this->art_1341_acknowledged_by`
  - **Nested Resource `Modules\Contracts\Http\Resources\Clm\ClmObligationResource`**:
    - `id`: `$this->id`
    - `contract_id`: `$this->contract_id`
    - `contract_number`: `$this->whenLoaded('contract', fn(): ?string => $this->contract?->contract_number)`
    - `contract_title`: `$this->whenLoaded('contract', fn(): ?string => $this->contract?->title)`
    - `title`: `$this->title`
    - `description`: `$this->description`
    - `obligation_type`: `$this->obligation_type->value`
    - `owner_user_id`: `$this->owner_user_id`
    - `owner_name`: `$this->whenLoaded('owner', fn(): ?string => $this->owner?->name)`
    - `due_date`: `$this->due_date->toDateString()`
    - `recurrence_rule`: `$this->recurrence_rule`
    - `status`: `$this->status->value`
    - `completed_at`: `$this->completed_at?->toIso8601String()`
    - `completed_by_user_id`: `$this->completed_by_user_id`
    - `evidence_document_id`: `$this->evidence_document_id`
    - `completion_notes`: `$this->completion_notes`
    - `parent_obligation_id`: `$this->parent_obligation_id`
  - **Nested Resource `Modules\Contracts\Http\Resources\Clm\ClmVersionResource`**:
    - `id`: `$this->id`
    - `contract_id`: `$this->contract_id`
    - `version_number`: `$this->version_number`
    - `change_summary`: `$this->change_summary`
    - `diff_payload`: `$this->diff_payload`
    - `snapshot_payload`: `$this->snapshot_payload`
    - `document_file_id`: `$this->document_file_id`
    - `content_hash`: `$this->content_hash`
    - `created_by`: `$this->created_by`
    - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\Contracts\Http\Resources\Clm\ClmLinkedRecordResource`**:
    - `id`: `$this->id`
    - `contract_id`: `$this->contract_id`
    - `module_code`: `$this->module_code->value`
    - `linked_entity_type`: `$this->linked_entity_type`
    - `linked_entity_id`: `$this->linked_entity_id`
    - `external_reference`: `$this->external_reference`
    - `committed_amount`: `(string) $this->committed_amount`
    - `consumed_amount`: `(string) $this->consumed_amount`
    - `currency`: `$this->currency`
    - `sync_indexation`: `(bool) $this->sync_indexation`
    - `last_synced_at`: `$this->last_synced_at?->toIso8601String()`
  - **Nested Resource `Modules\Contracts\Http\Resources\Clm\ClmSignatureWorkflowResource`**:
    - `id`: `$this->id`
    - `contract_id`: `$this->contract_id`
    - `contract_version_id`: `$this->contract_version_id`
    - `envelope_id`: `$this->envelope_id`
    - `governing_law`: `$this->governing_law->value`
    - `jurisdiction`: `$this->jurisdiction`
    - `requires_double_signature_art_1341`: `(bool) $this->requires_double_signature_art_1341`
    - `onerous_clause_ids`: `$this->onerous_clause_ids ?? []`
    - `onerous_clause_summary`: `$this->onerous_clause_summary ?? []`
    - `status`: `$this->status`
    - `signer_name`: `$this->signer_name`
    - `signer_email`: `$this->signer_email`
    - `primary_signature_signed_at`: `$this->primary_signature_signed_at?->toIso8601String()`
    - `primary_signature_hash`: `$this->primary_signature_hash`
    - `double_signature_signed_at`: `$this->double_signature_signed_at?->toIso8601String()`
    - `double_signature_hash`: `$this->double_signature_hash`
    - `double_signature_acknowledgment_text`: `$this->double_signature_acknowledgment_text`
    - `sent_at`: `$this->sent_at?->toIso8601String()`
    - `completed_at`: `$this->completed_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $detail['contract']`
- **Service / Action Calls**: `$this->detailHandler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/clm/contracts/{id}`

- **Route Name**: `api.v1.clm.contracts.update`
- **Action**: `Modules\Contracts\Http\Controllers\Clm\ClmContractController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Contracts\Http\Requests\Clm\UpdateClmContractRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `legal_entity_id`: `['sometimes', 'nullable', 'uuid']`
    - `title`: `['sometimes', 'string', 'max:255']`
    - `description`: `['sometimes', 'nullable', 'string', 'max:5000']`
    - `counterparty_type`: `['sometimes', 'string', Rule::in(CounterpartyType::values())]`
    - `counterparty_id`: `['sometimes', 'nullable', 'uuid']`
    - `counterparty_name`: `['sometimes', 'nullable', 'string', 'max:255']`
    - `category`: `['sometimes', 'string', Rule::in(ContractCategory::values())]`
    - `effective_date`: `['sometimes', 'date']`
    - `initial_end_date`: `['sometimes', 'nullable', 'date']`
    - `renewal_type`: `['sometimes', 'string', Rule::in(RenewalType::values())]`
    - `renewal_term_months`: `['sometimes', 'nullable', 'integer', 'min:1', 'max:600']`
    - `termination_notice_days`: `['sometimes', 'integer', 'min:0', 'max:3650']`
    - `total_contract_value`: `['sometimes', 'numeric', 'min:0']`
    - `currency`: `['sometimes', 'string', 'size:3']`
    - `indexation_rule`: `['sometimes', 'string', Rule::in(IndexationRule::values())]`
    - `indexation_percentage`: `['sometimes', 'nullable', 'numeric', 'min:-100', 'max:100']`
    - `next_indexation_date`: `['sometimes', 'nullable', 'date']`
    - `governing_law`: `['sometimes', 'string', Rule::in(GoverningLaw::values())]`
    - `status`: `['sometimes', 'string', Rule::in(ContractAgreementStatus::values())]`
    - `owner_user_id`: `['sometimes', 'nullable', 'uuid']`
    - `requires_double_signature_art_1341`: `['sometimes', 'boolean']`
    - `change_summary`: `['nullable', 'string', 'max:500']`
    - `clauses`: `['sometimes', 'array']`
    - `clauses.*.clause_template_id`: `['nullable', 'uuid']`
    - `clauses.*.clause_code`: `['required', 'string', 'max:64']`
    - `clauses.*.category`: `['required', 'string', Rule::in(ClauseCategory::values())]`
    - `clauses.*.title`: `['required', 'string', 'max:255']`
    - `clauses.*.body`: `['required', 'string']`
    - `clauses.*.is_onerous_art_1341`: `['sometimes', 'boolean']`
    - `clauses.*.is_custom_override`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Contracts\Http\Resources\Clm\ClmContractResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `legal_entity_id`: `$this->legal_entity_id`
  - `contract_number`: `$this->contract_number`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `counterparty_type`: `$this->counterparty_type->value`
  - `counterparty_id`: `$this->counterparty_id`
  - `counterparty_name`: `$this->counterparty_name`
  - `category`: `$this->category->value`
  - `effective_date`: `$this->effective_date->toDateString()`
  - `initial_end_date`: `$this->initial_end_date?->toDateString()`
  - `renewal_type`: `$this->renewal_type->value`
  - `renewal_term_months`: `$this->renewal_term_months`
  - `termination_notice_days`: `$this->termination_notice_days`
  - `last_valid_cancellation_date`: `$this->last_valid_cancellation_date?->toDateString()`
  - `days_until_cancellation_deadline`: `$daysLeft`
  - `radar_bucket`: `$bucket`
  - `total_contract_value`: `(string) $this->total_contract_value`
  - `consumed_contract_value`: `(string) $this->consumed_contract_value`
  - `remaining_value`: `$this->remainingValue()`
  - `burn_down_percentage`: `$this->burnDownPercentage()`
  - `currency`: `$this->currency`
  - `indexation_rule`: `$this->indexation_rule->value`
  - `indexation_percentage`: `$this->indexation_percentage !== null ? (string) $this->indexation_percentage : null`
  - `last_indexed_at`: `$this->last_indexed_at?->toIso8601String()`
  - `next_indexation_date`: `$this->next_indexation_date?->toDateString()`
  - `status`: `$this->status->value`
  - `requires_double_signature_art_1341`: `(bool) $this->requires_double_signature_art_1341`
  - `governing_law`: `$this->governing_law->value`
  - `owner_user_id`: `$this->owner_user_id`
  - `owner_name`: `$this->whenLoaded('owner', fn(): ?string => $this->owner?->name)`
  - `dms_document_id`: `$this->dms_document_id`
  - `signature_envelope_id`: `$this->signature_envelope_id`
  - `primary_signed_at`: `$this->primary_signed_at?->toIso8601String()`
  - `double_signature_art_1341_signed_at`: `$this->double_signature_art_1341_signed_at?->toIso8601String()`
  - `notice_sent_date`: `$this->notice_sent_date?->toDateString()`
  - `notice_method`: `$this->notice_method`
  - `notice_protocol_reference`: `$this->notice_protocol_reference`
  - `notice_attachment_id`: `$this->notice_attachment_id`
  - `notice_is_late`: `(bool) $this->notice_is_late`
  - `current_version_number`: `$this->current_version_number`
  - `obligations_count`: `$this->whenCounted('obligations')`
  - `clauses_count`: `$this->whenCounted('clauses')`
  - `linked_records_count`: `$this->whenCounted('linkedRecords')`
  - `clauses`: `ClmContractClauseResource::collection($this->whenLoaded('clauses'))`
  - `obligations`: `ClmObligationResource::collection($this->whenLoaded('obligations'))`
  - `versions`: `ClmVersionResource::collection($this->whenLoaded('versions'))`
  - `linked_records`: `ClmLinkedRecordResource::collection($this->whenLoaded('linkedRecords'))`
  - `signature_workflows`: `ClmSignatureWorkflowResource::collection($this->whenLoaded('signatureWorkflows'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Contracts\Http\Resources\Clm\ClmContractClauseResource`**:
    - `id`: `$this->id`
    - `contract_id`: `$this->contract_id`
    - `clause_template_id`: `$this->clause_template_id`
    - `clause_code`: `$this->clause_code`
    - `category`: `$this->category->value`
    - `title`: `$this->title`
    - `body`: `$this->body`
    - `is_onerous_art_1341`: `(bool) $this->is_onerous_art_1341`
    - `is_custom_override`: `(bool) $this->is_custom_override`
    - `clause_version`: `$this->clause_version`
    - `sort_order`: `$this->sort_order`
    - `art_1341_acknowledged_at`: `$this->art_1341_acknowledged_at?->toIso8601String()`
    - `art_1341_acknowledged_by`: `$this->art_1341_acknowledged_by`
  - **Nested Resource `Modules\Contracts\Http\Resources\Clm\ClmObligationResource`**:
    - `id`: `$this->id`
    - `contract_id`: `$this->contract_id`
    - `contract_number`: `$this->whenLoaded('contract', fn(): ?string => $this->contract?->contract_number)`
    - `contract_title`: `$this->whenLoaded('contract', fn(): ?string => $this->contract?->title)`
    - `title`: `$this->title`
    - `description`: `$this->description`
    - `obligation_type`: `$this->obligation_type->value`
    - `owner_user_id`: `$this->owner_user_id`
    - `owner_name`: `$this->whenLoaded('owner', fn(): ?string => $this->owner?->name)`
    - `due_date`: `$this->due_date->toDateString()`
    - `recurrence_rule`: `$this->recurrence_rule`
    - `status`: `$this->status->value`
    - `completed_at`: `$this->completed_at?->toIso8601String()`
    - `completed_by_user_id`: `$this->completed_by_user_id`
    - `evidence_document_id`: `$this->evidence_document_id`
    - `completion_notes`: `$this->completion_notes`
    - `parent_obligation_id`: `$this->parent_obligation_id`
  - **Nested Resource `Modules\Contracts\Http\Resources\Clm\ClmVersionResource`**:
    - `id`: `$this->id`
    - `contract_id`: `$this->contract_id`
    - `version_number`: `$this->version_number`
    - `change_summary`: `$this->change_summary`
    - `diff_payload`: `$this->diff_payload`
    - `snapshot_payload`: `$this->snapshot_payload`
    - `document_file_id`: `$this->document_file_id`
    - `content_hash`: `$this->content_hash`
    - `created_by`: `$this->created_by`
    - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\Contracts\Http\Resources\Clm\ClmLinkedRecordResource`**:
    - `id`: `$this->id`
    - `contract_id`: `$this->contract_id`
    - `module_code`: `$this->module_code->value`
    - `linked_entity_type`: `$this->linked_entity_type`
    - `linked_entity_id`: `$this->linked_entity_id`
    - `external_reference`: `$this->external_reference`
    - `committed_amount`: `(string) $this->committed_amount`
    - `consumed_amount`: `(string) $this->consumed_amount`
    - `currency`: `$this->currency`
    - `sync_indexation`: `(bool) $this->sync_indexation`
    - `last_synced_at`: `$this->last_synced_at?->toIso8601String()`
  - **Nested Resource `Modules\Contracts\Http\Resources\Clm\ClmSignatureWorkflowResource`**:
    - `id`: `$this->id`
    - `contract_id`: `$this->contract_id`
    - `contract_version_id`: `$this->contract_version_id`
    - `envelope_id`: `$this->envelope_id`
    - `governing_law`: `$this->governing_law->value`
    - `jurisdiction`: `$this->jurisdiction`
    - `requires_double_signature_art_1341`: `(bool) $this->requires_double_signature_art_1341`
    - `onerous_clause_ids`: `$this->onerous_clause_ids ?? []`
    - `onerous_clause_summary`: `$this->onerous_clause_summary ?? []`
    - `status`: `$this->status`
    - `signer_name`: `$this->signer_name`
    - `signer_email`: `$this->signer_email`
    - `primary_signature_signed_at`: `$this->primary_signature_signed_at?->toIso8601String()`
    - `primary_signature_hash`: `$this->primary_signature_hash`
    - `double_signature_signed_at`: `$this->double_signature_signed_at?->toIso8601String()`
    - `double_signature_hash`: `$this->double_signature_hash`
    - `double_signature_acknowledgment_text`: `$this->double_signature_acknowledgment_text`
    - `sent_at`: `$this->sent_at?->toIso8601String()`
    - `completed_at`: `$this->completed_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $model`
- **Service / Action Calls**: `$this->updateHandler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/clm/contracts/{id}/links`

- **Route Name**: `api.v1.clm.links.store`
- **Action**: `Modules\Contracts\Http\Controllers\Clm\ClmLinkedRecordController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Contracts\Http\Requests\Clm\AttachClmLinkedRecordRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `module_code`: `['required', 'string', Rule::in(LinkedModuleCode::values())]`
    - `linked_entity_id`: `['required', 'uuid']`
    - `sync_indexation`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Contracts\Http\Resources\Clm\ClmLinkedRecordResource`
  - `id`: `$this->id`
  - `contract_id`: `$this->contract_id`
  - `module_code`: `$this->module_code->value`
  - `linked_entity_type`: `$this->linked_entity_type`
  - `linked_entity_id`: `$this->linked_entity_id`
  - `external_reference`: `$this->external_reference`
  - `committed_amount`: `(string) $this->committed_amount`
  - `consumed_amount`: `(string) $this->consumed_amount`
  - `currency`: `$this->currency`
  - `sync_indexation`: `(bool) $this->sync_indexation`
  - `last_synced_at`: `$this->last_synced_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $contract`
- **Service / Action Calls**: `$this->handler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/clm/contracts/{id}/links/{linkId}`

- **Route Name**: `api.v1.clm.links.destroy`
- **Action**: `Modules\Contracts\Http\Controllers\Clm\ClmLinkedRecordController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts`

#### Parametri di Route e Query String
- **Route Params**: `id`, `linkId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, 'External record detached')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $contract`
- **Service / Action Calls**: `$this->handler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/clm/contracts/{id}/obligations`

- **Route Name**: `api.v1.clm.obligations.store`
- **Action**: `Modules\Contracts\Http\Controllers\Clm\ClmObligationController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Contracts\Http\Requests\Clm\SaveClmObligationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `title`: `[$isUpdate ? 'sometimes' : 'required', 'string', 'max:255']`
    - `description`: `['nullable', 'string', 'max:3000']`
    - `obligation_type`: `[$isUpdate ? 'sometimes' : 'required', 'string', Rule::in(ObligationType::values())]`
    - `owner_user_id`: `['nullable', 'uuid']`
    - `due_date`: `[$isUpdate ? 'sometimes' : 'required', 'date']`
    - `recurrence_rule`: `['nullable', 'string', 'max:255']`
    - `status`: `['sometimes', 'string', Rule::in(ObligationStatus::values())]`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Contracts\Http\Resources\Clm\ClmObligationResource`
  - `id`: `$this->id`
  - `contract_id`: `$this->contract_id`
  - `contract_number`: `$this->whenLoaded('contract', fn(): ?string => $this->contract?->contract_number)`
  - `contract_title`: `$this->whenLoaded('contract', fn(): ?string => $this->contract?->title)`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `obligation_type`: `$this->obligation_type->value`
  - `owner_user_id`: `$this->owner_user_id`
  - `owner_name`: `$this->whenLoaded('owner', fn(): ?string => $this->owner?->name)`
  - `due_date`: `$this->due_date->toDateString()`
  - `recurrence_rule`: `$this->recurrence_rule`
  - `status`: `$this->status->value`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `completed_by_user_id`: `$this->completed_by_user_id`
  - `evidence_document_id`: `$this->evidence_document_id`
  - `completion_notes`: `$this->completion_notes`
  - `parent_obligation_id`: `$this->parent_obligation_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $contract`
- **Service / Action Calls**: `$this->manageHandler->handle()`, `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/clm/contracts/{id}/renew-index`

- **Route Name**: `api.v1.clm.contracts.renew-index`
- **Action**: `Modules\Contracts\Http\Controllers\Clm\ClmContractController@renewAndIndex`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Contracts\Http\Requests\Clm\RenewAndIndexClmContractRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `new_end_date`: `['nullable', 'date']`
    - `indexation_percentage`: `['nullable', 'numeric', 'min:-100', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Contracts\Http\Resources\Clm\ClmContractResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `legal_entity_id`: `$this->legal_entity_id`
  - `contract_number`: `$this->contract_number`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `counterparty_type`: `$this->counterparty_type->value`
  - `counterparty_id`: `$this->counterparty_id`
  - `counterparty_name`: `$this->counterparty_name`
  - `category`: `$this->category->value`
  - `effective_date`: `$this->effective_date->toDateString()`
  - `initial_end_date`: `$this->initial_end_date?->toDateString()`
  - `renewal_type`: `$this->renewal_type->value`
  - `renewal_term_months`: `$this->renewal_term_months`
  - `termination_notice_days`: `$this->termination_notice_days`
  - `last_valid_cancellation_date`: `$this->last_valid_cancellation_date?->toDateString()`
  - `days_until_cancellation_deadline`: `$daysLeft`
  - `radar_bucket`: `$bucket`
  - `total_contract_value`: `(string) $this->total_contract_value`
  - `consumed_contract_value`: `(string) $this->consumed_contract_value`
  - `remaining_value`: `$this->remainingValue()`
  - `burn_down_percentage`: `$this->burnDownPercentage()`
  - `currency`: `$this->currency`
  - `indexation_rule`: `$this->indexation_rule->value`
  - `indexation_percentage`: `$this->indexation_percentage !== null ? (string) $this->indexation_percentage : null`
  - `last_indexed_at`: `$this->last_indexed_at?->toIso8601String()`
  - `next_indexation_date`: `$this->next_indexation_date?->toDateString()`
  - `status`: `$this->status->value`
  - `requires_double_signature_art_1341`: `(bool) $this->requires_double_signature_art_1341`
  - `governing_law`: `$this->governing_law->value`
  - `owner_user_id`: `$this->owner_user_id`
  - `owner_name`: `$this->whenLoaded('owner', fn(): ?string => $this->owner?->name)`
  - `dms_document_id`: `$this->dms_document_id`
  - `signature_envelope_id`: `$this->signature_envelope_id`
  - `primary_signed_at`: `$this->primary_signed_at?->toIso8601String()`
  - `double_signature_art_1341_signed_at`: `$this->double_signature_art_1341_signed_at?->toIso8601String()`
  - `notice_sent_date`: `$this->notice_sent_date?->toDateString()`
  - `notice_method`: `$this->notice_method`
  - `notice_protocol_reference`: `$this->notice_protocol_reference`
  - `notice_attachment_id`: `$this->notice_attachment_id`
  - `notice_is_late`: `(bool) $this->notice_is_late`
  - `current_version_number`: `$this->current_version_number`
  - `obligations_count`: `$this->whenCounted('obligations')`
  - `clauses_count`: `$this->whenCounted('clauses')`
  - `linked_records_count`: `$this->whenCounted('linkedRecords')`
  - `clauses`: `ClmContractClauseResource::collection($this->whenLoaded('clauses'))`
  - `obligations`: `ClmObligationResource::collection($this->whenLoaded('obligations'))`
  - `versions`: `ClmVersionResource::collection($this->whenLoaded('versions'))`
  - `linked_records`: `ClmLinkedRecordResource::collection($this->whenLoaded('linkedRecords'))`
  - `signature_workflows`: `ClmSignatureWorkflowResource::collection($this->whenLoaded('signatureWorkflows'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Contracts\Http\Resources\Clm\ClmContractClauseResource`**:
    - `id`: `$this->id`
    - `contract_id`: `$this->contract_id`
    - `clause_template_id`: `$this->clause_template_id`
    - `clause_code`: `$this->clause_code`
    - `category`: `$this->category->value`
    - `title`: `$this->title`
    - `body`: `$this->body`
    - `is_onerous_art_1341`: `(bool) $this->is_onerous_art_1341`
    - `is_custom_override`: `(bool) $this->is_custom_override`
    - `clause_version`: `$this->clause_version`
    - `sort_order`: `$this->sort_order`
    - `art_1341_acknowledged_at`: `$this->art_1341_acknowledged_at?->toIso8601String()`
    - `art_1341_acknowledged_by`: `$this->art_1341_acknowledged_by`
  - **Nested Resource `Modules\Contracts\Http\Resources\Clm\ClmObligationResource`**:
    - `id`: `$this->id`
    - `contract_id`: `$this->contract_id`
    - `contract_number`: `$this->whenLoaded('contract', fn(): ?string => $this->contract?->contract_number)`
    - `contract_title`: `$this->whenLoaded('contract', fn(): ?string => $this->contract?->title)`
    - `title`: `$this->title`
    - `description`: `$this->description`
    - `obligation_type`: `$this->obligation_type->value`
    - `owner_user_id`: `$this->owner_user_id`
    - `owner_name`: `$this->whenLoaded('owner', fn(): ?string => $this->owner?->name)`
    - `due_date`: `$this->due_date->toDateString()`
    - `recurrence_rule`: `$this->recurrence_rule`
    - `status`: `$this->status->value`
    - `completed_at`: `$this->completed_at?->toIso8601String()`
    - `completed_by_user_id`: `$this->completed_by_user_id`
    - `evidence_document_id`: `$this->evidence_document_id`
    - `completion_notes`: `$this->completion_notes`
    - `parent_obligation_id`: `$this->parent_obligation_id`
  - **Nested Resource `Modules\Contracts\Http\Resources\Clm\ClmVersionResource`**:
    - `id`: `$this->id`
    - `contract_id`: `$this->contract_id`
    - `version_number`: `$this->version_number`
    - `change_summary`: `$this->change_summary`
    - `diff_payload`: `$this->diff_payload`
    - `snapshot_payload`: `$this->snapshot_payload`
    - `document_file_id`: `$this->document_file_id`
    - `content_hash`: `$this->content_hash`
    - `created_by`: `$this->created_by`
    - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\Contracts\Http\Resources\Clm\ClmLinkedRecordResource`**:
    - `id`: `$this->id`
    - `contract_id`: `$this->contract_id`
    - `module_code`: `$this->module_code->value`
    - `linked_entity_type`: `$this->linked_entity_type`
    - `linked_entity_id`: `$this->linked_entity_id`
    - `external_reference`: `$this->external_reference`
    - `committed_amount`: `(string) $this->committed_amount`
    - `consumed_amount`: `(string) $this->consumed_amount`
    - `currency`: `$this->currency`
    - `sync_indexation`: `(bool) $this->sync_indexation`
    - `last_synced_at`: `$this->last_synced_at?->toIso8601String()`
  - **Nested Resource `Modules\Contracts\Http\Resources\Clm\ClmSignatureWorkflowResource`**:
    - `id`: `$this->id`
    - `contract_id`: `$this->contract_id`
    - `contract_version_id`: `$this->contract_version_id`
    - `envelope_id`: `$this->envelope_id`
    - `governing_law`: `$this->governing_law->value`
    - `jurisdiction`: `$this->jurisdiction`
    - `requires_double_signature_art_1341`: `(bool) $this->requires_double_signature_art_1341`
    - `onerous_clause_ids`: `$this->onerous_clause_ids ?? []`
    - `onerous_clause_summary`: `$this->onerous_clause_summary ?? []`
    - `status`: `$this->status`
    - `signer_name`: `$this->signer_name`
    - `signer_email`: `$this->signer_email`
    - `primary_signature_signed_at`: `$this->primary_signature_signed_at?->toIso8601String()`
    - `primary_signature_hash`: `$this->primary_signature_hash`
    - `double_signature_signed_at`: `$this->double_signature_signed_at?->toIso8601String()`
    - `double_signature_hash`: `$this->double_signature_hash`
    - `double_signature_acknowledgment_text`: `$this->double_signature_acknowledgment_text`
    - `sent_at`: `$this->sent_at?->toIso8601String()`
    - `completed_at`: `$this->completed_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $model`
- **Service / Action Calls**: `$this->renewIndexHandler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/clm/contracts/{id}/send-signature`

- **Route Name**: `api.v1.clm.contracts.send-signature`
- **Action**: `Modules\Contracts\Http\Controllers\Clm\ClmContractController@sendForSignature`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Contracts\Http\Requests\Clm\SendClmSignatureRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `signer_name`: `['required', 'string', 'max:255']`
    - `signer_email`: `['required', 'email', 'max:255']`
    - `jurisdiction`: `['nullable', 'string', Rule::in(['eIDAS', 'ZertES'])]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Contracts\Http\Resources\Clm\ClmSignatureWorkflowResource`
  - `id`: `$this->id`
  - `contract_id`: `$this->contract_id`
  - `contract_version_id`: `$this->contract_version_id`
  - `envelope_id`: `$this->envelope_id`
  - `governing_law`: `$this->governing_law->value`
  - `jurisdiction`: `$this->jurisdiction`
  - `requires_double_signature_art_1341`: `(bool) $this->requires_double_signature_art_1341`
  - `onerous_clause_ids`: `$this->onerous_clause_ids ?? []`
  - `onerous_clause_summary`: `$this->onerous_clause_summary ?? []`
  - `status`: `$this->status`
  - `signer_name`: `$this->signer_name`
  - `signer_email`: `$this->signer_email`
  - `primary_signature_signed_at`: `$this->primary_signature_signed_at?->toIso8601String()`
  - `primary_signature_hash`: `$this->primary_signature_hash`
  - `double_signature_signed_at`: `$this->double_signature_signed_at?->toIso8601String()`
  - `double_signature_hash`: `$this->double_signature_hash`
  - `double_signature_acknowledgment_text`: `$this->double_signature_acknowledgment_text`
  - `sent_at`: `$this->sent_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $model`
- **Service / Action Calls**: `$this->sendSignatureHandler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/clm/contracts/{id}/signatures/double-art-1341`

- **Route Name**: `api.v1.clm.contracts.signatures.double-art-1341`
- **Action**: `Modules\Contracts\Http\Controllers\Clm\ClmContractController@signDoubleArt1341`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Contracts\Http\Requests\Clm\SignClmDoubleArt1341Request`
  - `authorize()`: `return true;`
  - **Regole**:
    - `acknowledged_clause_ids`: `['required', 'array', 'min:1']`
    - `acknowledged_clause_ids.*`: `['uuid']`
    - `acknowledgment_confirmed`: `['required', 'boolean']`
    - `acknowledgment_text`: `['nullable', 'string', 'max:2000']`
    - `signer_name`: `['nullable', 'string', 'max:255']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Contracts\Http\Resources\Clm\ClmSignatureWorkflowResource`
  - `id`: `$this->id`
  - `contract_id`: `$this->contract_id`
  - `contract_version_id`: `$this->contract_version_id`
  - `envelope_id`: `$this->envelope_id`
  - `governing_law`: `$this->governing_law->value`
  - `jurisdiction`: `$this->jurisdiction`
  - `requires_double_signature_art_1341`: `(bool) $this->requires_double_signature_art_1341`
  - `onerous_clause_ids`: `$this->onerous_clause_ids ?? []`
  - `onerous_clause_summary`: `$this->onerous_clause_summary ?? []`
  - `status`: `$this->status`
  - `signer_name`: `$this->signer_name`
  - `signer_email`: `$this->signer_email`
  - `primary_signature_signed_at`: `$this->primary_signature_signed_at?->toIso8601String()`
  - `primary_signature_hash`: `$this->primary_signature_hash`
  - `double_signature_signed_at`: `$this->double_signature_signed_at?->toIso8601String()`
  - `double_signature_hash`: `$this->double_signature_hash`
  - `double_signature_acknowledgment_text`: `$this->double_signature_acknowledgment_text`
  - `sent_at`: `$this->sent_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $model`
- **Service / Action Calls**: `$this->doubleSignHandler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/clm/contracts/{id}/signatures/primary`

- **Route Name**: `api.v1.clm.contracts.signatures.primary`
- **Action**: `Modules\Contracts\Http\Controllers\Clm\ClmContractController@signPrimary`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Contracts\Http\Requests\Clm\SignClmPrimaryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `signer_name`: `['nullable', 'string', 'max:255']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Contracts\Http\Resources\Clm\ClmSignatureWorkflowResource`
  - `id`: `$this->id`
  - `contract_id`: `$this->contract_id`
  - `contract_version_id`: `$this->contract_version_id`
  - `envelope_id`: `$this->envelope_id`
  - `governing_law`: `$this->governing_law->value`
  - `jurisdiction`: `$this->jurisdiction`
  - `requires_double_signature_art_1341`: `(bool) $this->requires_double_signature_art_1341`
  - `onerous_clause_ids`: `$this->onerous_clause_ids ?? []`
  - `onerous_clause_summary`: `$this->onerous_clause_summary ?? []`
  - `status`: `$this->status`
  - `signer_name`: `$this->signer_name`
  - `signer_email`: `$this->signer_email`
  - `primary_signature_signed_at`: `$this->primary_signature_signed_at?->toIso8601String()`
  - `primary_signature_hash`: `$this->primary_signature_hash`
  - `double_signature_signed_at`: `$this->double_signature_signed_at?->toIso8601String()`
  - `double_signature_hash`: `$this->double_signature_hash`
  - `double_signature_acknowledgment_text`: `$this->double_signature_acknowledgment_text`
  - `sent_at`: `$this->sent_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $model`
- **Service / Action Calls**: `$this->primarySignHandler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/clm/contracts/{id}/termination-notice`

- **Route Name**: `api.v1.clm.contracts.termination-notice`
- **Action**: `Modules\Contracts\Http\Controllers\Clm\ClmContractController@recordTerminationNotice`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Contracts\Http\Requests\Clm\RecordClmTerminationNoticeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `notice_sent_date`: `['required', 'date']`
    - `notice_method`: `['required', 'string', Rule::in(['PEC', 'RegisteredMail', 'Email', 'Portal', 'Courier'])]`
    - `protocol_reference`: `['nullable', 'string', 'max:120']`
    - `attachment_id`: `['nullable', 'uuid']`
    - `strict_deadline_check`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Contracts\Http\Resources\Clm\ClmContractResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `legal_entity_id`: `$this->legal_entity_id`
  - `contract_number`: `$this->contract_number`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `counterparty_type`: `$this->counterparty_type->value`
  - `counterparty_id`: `$this->counterparty_id`
  - `counterparty_name`: `$this->counterparty_name`
  - `category`: `$this->category->value`
  - `effective_date`: `$this->effective_date->toDateString()`
  - `initial_end_date`: `$this->initial_end_date?->toDateString()`
  - `renewal_type`: `$this->renewal_type->value`
  - `renewal_term_months`: `$this->renewal_term_months`
  - `termination_notice_days`: `$this->termination_notice_days`
  - `last_valid_cancellation_date`: `$this->last_valid_cancellation_date?->toDateString()`
  - `days_until_cancellation_deadline`: `$daysLeft`
  - `radar_bucket`: `$bucket`
  - `total_contract_value`: `(string) $this->total_contract_value`
  - `consumed_contract_value`: `(string) $this->consumed_contract_value`
  - `remaining_value`: `$this->remainingValue()`
  - `burn_down_percentage`: `$this->burnDownPercentage()`
  - `currency`: `$this->currency`
  - `indexation_rule`: `$this->indexation_rule->value`
  - `indexation_percentage`: `$this->indexation_percentage !== null ? (string) $this->indexation_percentage : null`
  - `last_indexed_at`: `$this->last_indexed_at?->toIso8601String()`
  - `next_indexation_date`: `$this->next_indexation_date?->toDateString()`
  - `status`: `$this->status->value`
  - `requires_double_signature_art_1341`: `(bool) $this->requires_double_signature_art_1341`
  - `governing_law`: `$this->governing_law->value`
  - `owner_user_id`: `$this->owner_user_id`
  - `owner_name`: `$this->whenLoaded('owner', fn(): ?string => $this->owner?->name)`
  - `dms_document_id`: `$this->dms_document_id`
  - `signature_envelope_id`: `$this->signature_envelope_id`
  - `primary_signed_at`: `$this->primary_signed_at?->toIso8601String()`
  - `double_signature_art_1341_signed_at`: `$this->double_signature_art_1341_signed_at?->toIso8601String()`
  - `notice_sent_date`: `$this->notice_sent_date?->toDateString()`
  - `notice_method`: `$this->notice_method`
  - `notice_protocol_reference`: `$this->notice_protocol_reference`
  - `notice_attachment_id`: `$this->notice_attachment_id`
  - `notice_is_late`: `(bool) $this->notice_is_late`
  - `current_version_number`: `$this->current_version_number`
  - `obligations_count`: `$this->whenCounted('obligations')`
  - `clauses_count`: `$this->whenCounted('clauses')`
  - `linked_records_count`: `$this->whenCounted('linkedRecords')`
  - `clauses`: `ClmContractClauseResource::collection($this->whenLoaded('clauses'))`
  - `obligations`: `ClmObligationResource::collection($this->whenLoaded('obligations'))`
  - `versions`: `ClmVersionResource::collection($this->whenLoaded('versions'))`
  - `linked_records`: `ClmLinkedRecordResource::collection($this->whenLoaded('linkedRecords'))`
  - `signature_workflows`: `ClmSignatureWorkflowResource::collection($this->whenLoaded('signatureWorkflows'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Contracts\Http\Resources\Clm\ClmContractClauseResource`**:
    - `id`: `$this->id`
    - `contract_id`: `$this->contract_id`
    - `clause_template_id`: `$this->clause_template_id`
    - `clause_code`: `$this->clause_code`
    - `category`: `$this->category->value`
    - `title`: `$this->title`
    - `body`: `$this->body`
    - `is_onerous_art_1341`: `(bool) $this->is_onerous_art_1341`
    - `is_custom_override`: `(bool) $this->is_custom_override`
    - `clause_version`: `$this->clause_version`
    - `sort_order`: `$this->sort_order`
    - `art_1341_acknowledged_at`: `$this->art_1341_acknowledged_at?->toIso8601String()`
    - `art_1341_acknowledged_by`: `$this->art_1341_acknowledged_by`
  - **Nested Resource `Modules\Contracts\Http\Resources\Clm\ClmObligationResource`**:
    - `id`: `$this->id`
    - `contract_id`: `$this->contract_id`
    - `contract_number`: `$this->whenLoaded('contract', fn(): ?string => $this->contract?->contract_number)`
    - `contract_title`: `$this->whenLoaded('contract', fn(): ?string => $this->contract?->title)`
    - `title`: `$this->title`
    - `description`: `$this->description`
    - `obligation_type`: `$this->obligation_type->value`
    - `owner_user_id`: `$this->owner_user_id`
    - `owner_name`: `$this->whenLoaded('owner', fn(): ?string => $this->owner?->name)`
    - `due_date`: `$this->due_date->toDateString()`
    - `recurrence_rule`: `$this->recurrence_rule`
    - `status`: `$this->status->value`
    - `completed_at`: `$this->completed_at?->toIso8601String()`
    - `completed_by_user_id`: `$this->completed_by_user_id`
    - `evidence_document_id`: `$this->evidence_document_id`
    - `completion_notes`: `$this->completion_notes`
    - `parent_obligation_id`: `$this->parent_obligation_id`
  - **Nested Resource `Modules\Contracts\Http\Resources\Clm\ClmVersionResource`**:
    - `id`: `$this->id`
    - `contract_id`: `$this->contract_id`
    - `version_number`: `$this->version_number`
    - `change_summary`: `$this->change_summary`
    - `diff_payload`: `$this->diff_payload`
    - `snapshot_payload`: `$this->snapshot_payload`
    - `document_file_id`: `$this->document_file_id`
    - `content_hash`: `$this->content_hash`
    - `created_by`: `$this->created_by`
    - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\Contracts\Http\Resources\Clm\ClmLinkedRecordResource`**:
    - `id`: `$this->id`
    - `contract_id`: `$this->contract_id`
    - `module_code`: `$this->module_code->value`
    - `linked_entity_type`: `$this->linked_entity_type`
    - `linked_entity_id`: `$this->linked_entity_id`
    - `external_reference`: `$this->external_reference`
    - `committed_amount`: `(string) $this->committed_amount`
    - `consumed_amount`: `(string) $this->consumed_amount`
    - `currency`: `$this->currency`
    - `sync_indexation`: `(bool) $this->sync_indexation`
    - `last_synced_at`: `$this->last_synced_at?->toIso8601String()`
  - **Nested Resource `Modules\Contracts\Http\Resources\Clm\ClmSignatureWorkflowResource`**:
    - `id`: `$this->id`
    - `contract_id`: `$this->contract_id`
    - `contract_version_id`: `$this->contract_version_id`
    - `envelope_id`: `$this->envelope_id`
    - `governing_law`: `$this->governing_law->value`
    - `jurisdiction`: `$this->jurisdiction`
    - `requires_double_signature_art_1341`: `(bool) $this->requires_double_signature_art_1341`
    - `onerous_clause_ids`: `$this->onerous_clause_ids ?? []`
    - `onerous_clause_summary`: `$this->onerous_clause_summary ?? []`
    - `status`: `$this->status`
    - `signer_name`: `$this->signer_name`
    - `signer_email`: `$this->signer_email`
    - `primary_signature_signed_at`: `$this->primary_signature_signed_at?->toIso8601String()`
    - `primary_signature_hash`: `$this->primary_signature_hash`
    - `double_signature_signed_at`: `$this->double_signature_signed_at?->toIso8601String()`
    - `double_signature_hash`: `$this->double_signature_hash`
    - `double_signature_acknowledgment_text`: `$this->double_signature_acknowledgment_text`
    - `sent_at`: `$this->sent_at?->toIso8601String()`
    - `completed_at`: `$this->completed_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $model`
- **Service / Action Calls**: `$this->noticeHandler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/clm/contracts/{id}/versions`

- **Route Name**: `api.v1.clm.contracts.versions.store`
- **Action**: `Modules\Contracts\Http\Controllers\Clm\ClmContractController@storeVersion`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Contracts\Http\Requests\Clm\StoreClmVersionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `change_summary`: `['required', 'string', 'max:500']`
    - `diff_payload`: `['nullable', 'array']`
    - `document_file_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Contracts\Http\Resources\Clm\ClmVersionResource`
  - `id`: `$this->id`
  - `contract_id`: `$this->contract_id`
  - `version_number`: `$this->version_number`
  - `change_summary`: `$this->change_summary`
  - `diff_payload`: `$this->diff_payload`
  - `snapshot_payload`: `$this->snapshot_payload`
  - `document_file_id`: `$this->document_file_id`
  - `content_hash`: `$this->content_hash`
  - `created_by`: `$this->created_by`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $model`
- **Service / Action Calls**: `$this->versionHandler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/clm/obligations/compliance`

- **Route Name**: `api.v1.clm.obligations.compliance`
- **Action**: `Modules\Contracts\Http\Controllers\Clm\ClmObligationController@compliance`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `contract_id`
  - `owner_user_id`
  - `status`
  - `obligation_type`
  - `due_within_days`
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Contracts\Http\Resources\Clm\ClmObligationResource`
  - `id`: `$this->id`
  - `contract_id`: `$this->contract_id`
  - `contract_number`: `$this->whenLoaded('contract', fn(): ?string => $this->contract?->contract_number)`
  - `contract_title`: `$this->whenLoaded('contract', fn(): ?string => $this->contract?->title)`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `obligation_type`: `$this->obligation_type->value`
  - `owner_user_id`: `$this->owner_user_id`
  - `owner_name`: `$this->whenLoaded('owner', fn(): ?string => $this->owner?->name)`
  - `due_date`: `$this->due_date->toDateString()`
  - `recurrence_rule`: `$this->recurrence_rule`
  - `status`: `$this->status->value`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `completed_by_user_id`: `$this->completed_by_user_id`
  - `evidence_document_id`: `$this->evidence_document_id`
  - `completion_notes`: `$this->completion_notes`
  - `parent_obligation_id`: `$this->parent_obligation_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', ClmContractObligation::class`
- **Service / Action Calls**: `$this->complianceHandler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/clm/obligations/{obligationId}`

- **Route Name**: `api.v1.clm.obligations.update`
- **Action**: `Modules\Contracts\Http\Controllers\Clm\ClmObligationController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts`

#### Parametri di Route e Query String
- **Route Params**: `obligationId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Contracts\Http\Requests\Clm\SaveClmObligationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `title`: `[$isUpdate ? 'sometimes' : 'required', 'string', 'max:255']`
    - `description`: `['nullable', 'string', 'max:3000']`
    - `obligation_type`: `[$isUpdate ? 'sometimes' : 'required', 'string', Rule::in(ObligationType::values())]`
    - `owner_user_id`: `['nullable', 'uuid']`
    - `due_date`: `[$isUpdate ? 'sometimes' : 'required', 'date']`
    - `recurrence_rule`: `['nullable', 'string', 'max:255']`
    - `status`: `['sometimes', 'string', Rule::in(ObligationStatus::values())]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Contracts\Http\Resources\Clm\ClmObligationResource`
  - `id`: `$this->id`
  - `contract_id`: `$this->contract_id`
  - `contract_number`: `$this->whenLoaded('contract', fn(): ?string => $this->contract?->contract_number)`
  - `contract_title`: `$this->whenLoaded('contract', fn(): ?string => $this->contract?->title)`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `obligation_type`: `$this->obligation_type->value`
  - `owner_user_id`: `$this->owner_user_id`
  - `owner_name`: `$this->whenLoaded('owner', fn(): ?string => $this->owner?->name)`
  - `due_date`: `$this->due_date->toDateString()`
  - `recurrence_rule`: `$this->recurrence_rule`
  - `status`: `$this->status->value`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `completed_by_user_id`: `$this->completed_by_user_id`
  - `evidence_document_id`: `$this->evidence_document_id`
  - `completion_notes`: `$this->completion_notes`
  - `parent_obligation_id`: `$this->parent_obligation_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $model`
- **Service / Action Calls**: `$this->manageHandler->handle()`, `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/clm/obligations/{obligationId}/complete`

- **Route Name**: `api.v1.clm.obligations.complete`
- **Action**: `Modules\Contracts\Http\Controllers\Clm\ClmObligationController@complete`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts`

#### Parametri di Route e Query String
- **Route Params**: `obligationId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Contracts\Http\Requests\Clm\CompleteClmObligationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `evidence_document_id`: `['nullable', 'uuid']`
    - `completion_notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Contracts\Http\Resources\Clm\ClmObligationResource`
  - `id`: `$this->id`
  - `contract_id`: `$this->contract_id`
  - `contract_number`: `$this->whenLoaded('contract', fn(): ?string => $this->contract?->contract_number)`
  - `contract_title`: `$this->whenLoaded('contract', fn(): ?string => $this->contract?->title)`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `obligation_type`: `$this->obligation_type->value`
  - `owner_user_id`: `$this->owner_user_id`
  - `owner_name`: `$this->whenLoaded('owner', fn(): ?string => $this->owner?->name)`
  - `due_date`: `$this->due_date->toDateString()`
  - `recurrence_rule`: `$this->recurrence_rule`
  - `status`: `$this->status->value`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `completed_by_user_id`: `$this->completed_by_user_id`
  - `evidence_document_id`: `$this->evidence_document_id`
  - `completion_notes`: `$this->completion_notes`
  - `parent_obligation_id`: `$this->parent_obligation_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $model`
- **Service / Action Calls**: `$this->manageHandler->handle()`, `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/clm/obligations/{obligationId}/waive`

- **Route Name**: `api.v1.clm.obligations.waive`
- **Action**: `Modules\Contracts\Http\Controllers\Clm\ClmObligationController@waive`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts`

#### Parametri di Route e Query String
- **Route Params**: `obligationId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Contracts\Http\Requests\Clm\CompleteClmObligationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `evidence_document_id`: `['nullable', 'uuid']`
    - `completion_notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Contracts\Http\Resources\Clm\ClmObligationResource`
  - `id`: `$this->id`
  - `contract_id`: `$this->contract_id`
  - `contract_number`: `$this->whenLoaded('contract', fn(): ?string => $this->contract?->contract_number)`
  - `contract_title`: `$this->whenLoaded('contract', fn(): ?string => $this->contract?->title)`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `obligation_type`: `$this->obligation_type->value`
  - `owner_user_id`: `$this->owner_user_id`
  - `owner_name`: `$this->whenLoaded('owner', fn(): ?string => $this->owner?->name)`
  - `due_date`: `$this->due_date->toDateString()`
  - `recurrence_rule`: `$this->recurrence_rule`
  - `status`: `$this->status->value`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `completed_by_user_id`: `$this->completed_by_user_id`
  - `evidence_document_id`: `$this->evidence_document_id`
  - `completion_notes`: `$this->completion_notes`
  - `parent_obligation_id`: `$this->parent_obligation_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $model`
- **Service / Action Calls**: `$this->manageHandler->handle()`, `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/contract-authoring/clauses`

- **Route Name**: `api.v1.contract-authoring.clauses.index`
- **Action**: `Modules\Contracts\Http\Controllers\ClauseController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `status`: `['nullable', 'in:' . implode(',', ContractClause::Statuses)]`
  - `category`: `['nullable', 'string', 'max:60']`
  - `q`: `['nullable', 'string', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Contracts\Http\Resources\ClauseResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `title`: `$this->title`
  - `category`: `$this->category`
  - `status`: `$this->status`
  - `current_version_no`: `$this->current_version_no`
  - `current_body`: `$this->whenLoaded('versions', fn(): ?string => $this->versions->firstWhere('version_no', $this->current_version_no)?->body)`
  - `versions`: `$this->whenLoaded('versions', fn(): array => $this->versions->map(static fn($version): array => ['id' => $version->id, 'version_no' => $version->version_no, 'body' => $version->body, 'change_note' => $version->change_note, 'created_by' => $version->created_by, 'created_at' => $version->created_at?->toIso8601String()])->all())`
  - `fallbacks`: `$this->whenLoaded('fallbacks', fn(): array => $this->fallbacks->map(static fn($fallback): array => ['id' => $fallback->id, 'rank' => $fallback->rank, 'title' => $fallback->title, 'body' => $fallback->body, 'requires_approval' => $fallback->requires_approval])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', ContractClause::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/contract-authoring/clauses`

- **Route Name**: `api.v1.contract-authoring.clauses.store`
- **Action**: `Modules\Contracts\Http\Controllers\ClauseController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Contracts\Http\Requests\SaveClauseRequest`
  - **Regole**:
    - `__raw__`: `$rules = $this->forMethod(['code' => ['required', 'string', 'max:60'], 'title' => ['required', 'string', 'max:255'], 'category' => ['nullable', 'string', 'max:60']]);
if ($this->isMethod('POST')) {
    $rules['code'][] = Rule::unique('contract_clauses', 'code')->where('tenant_id', (string) app(TenantContext::class)->getTenantId())->whereNull('deleted_at');
    $rules['body'] = ['required', 'string', 'max:100000'];
    $rules['change_note'] = ['nullable', 'string', 'max:500'];
}
return $rules;`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Contracts\Http\Resources\ClauseResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `title`: `$this->title`
  - `category`: `$this->category`
  - `status`: `$this->status`
  - `current_version_no`: `$this->current_version_no`
  - `current_body`: `$this->whenLoaded('versions', fn(): ?string => $this->versions->firstWhere('version_no', $this->current_version_no)?->body)`
  - `versions`: `$this->whenLoaded('versions', fn(): array => $this->versions->map(static fn($version): array => ['id' => $version->id, 'version_no' => $version->version_no, 'body' => $version->body, 'change_note' => $version->change_note, 'created_by' => $version->created_by, 'created_at' => $version->created_at?->toIso8601String()])->all())`
  - `fallbacks`: `$this->whenLoaded('fallbacks', fn(): array => $this->fallbacks->map(static fn($fallback): array => ['id' => $fallback->id, 'rank' => $fallback->rank, 'title' => $fallback->title, 'body' => $fallback->body, 'requires_approval' => $fallback->requires_approval])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', ContractClause::class`
- **Eager Loading (`with`/`load`)**: `['versions', 'fallbacks']`
- **Service / Action Calls**: `$this->library->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/contract-authoring/clauses/{id}`

- **Route Name**: `api.v1.contract-authoring.clauses.show`
- **Action**: `Modules\Contracts\Http\Controllers\ClauseController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Contracts\Http\Resources\ClauseResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `title`: `$this->title`
  - `category`: `$this->category`
  - `status`: `$this->status`
  - `current_version_no`: `$this->current_version_no`
  - `current_body`: `$this->whenLoaded('versions', fn(): ?string => $this->versions->firstWhere('version_no', $this->current_version_no)?->body)`
  - `versions`: `$this->whenLoaded('versions', fn(): array => $this->versions->map(static fn($version): array => ['id' => $version->id, 'version_no' => $version->version_no, 'body' => $version->body, 'change_note' => $version->change_note, 'created_by' => $version->created_by, 'created_at' => $version->created_at?->toIso8601String()])->all())`
  - `fallbacks`: `$this->whenLoaded('fallbacks', fn(): array => $this->fallbacks->map(static fn($fallback): array => ['id' => $fallback->id, 'rank' => $fallback->rank, 'title' => $fallback->title, 'body' => $fallback->body, 'requires_approval' => $fallback->requires_approval])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $clause`
- **Eager Loading (`with`/`load`)**: `['versions', 'fallbacks']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/contract-authoring/clauses/{id}`

- **Route Name**: `api.v1.contract-authoring.clauses.update`
- **Action**: `Modules\Contracts\Http\Controllers\ClauseController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Contracts\Http\Requests\SaveClauseRequest`
  - **Regole**:
    - `__raw__`: `$rules = $this->forMethod(['code' => ['required', 'string', 'max:60'], 'title' => ['required', 'string', 'max:255'], 'category' => ['nullable', 'string', 'max:60']]);
if ($this->isMethod('POST')) {
    $rules['code'][] = Rule::unique('contract_clauses', 'code')->where('tenant_id', (string) app(TenantContext::class)->getTenantId())->whereNull('deleted_at');
    $rules['body'] = ['required', 'string', 'max:100000'];
    $rules['change_note'] = ['nullable', 'string', 'max:500'];
}
return $rules;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Contracts\Http\Resources\ClauseResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `title`: `$this->title`
  - `category`: `$this->category`
  - `status`: `$this->status`
  - `current_version_no`: `$this->current_version_no`
  - `current_body`: `$this->whenLoaded('versions', fn(): ?string => $this->versions->firstWhere('version_no', $this->current_version_no)?->body)`
  - `versions`: `$this->whenLoaded('versions', fn(): array => $this->versions->map(static fn($version): array => ['id' => $version->id, 'version_no' => $version->version_no, 'body' => $version->body, 'change_note' => $version->change_note, 'created_by' => $version->created_by, 'created_at' => $version->created_at?->toIso8601String()])->all())`
  - `fallbacks`: `$this->whenLoaded('fallbacks', fn(): array => $this->fallbacks->map(static fn($fallback): array => ['id' => $fallback->id, 'rank' => $fallback->rank, 'title' => $fallback->title, 'body' => $fallback->body, 'requires_approval' => $fallback->requires_approval])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $clause`
- **Eager Loading (`with`/`load`)**: `['versions', 'fallbacks']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/contract-authoring/clauses/{id}/fallbacks`

- **Route Name**: `api.v1.contract-authoring.clauses.fallbacks.store`
- **Action**: `Modules\Contracts\Http\Controllers\ClauseController@addFallback`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Contracts\Http\Requests\SaveFallbackRequest`
  - **Regole**:
    - `title`: `['required', 'string', 'max:255']`
    - `body`: `['required', 'string', 'max:100000']`
    - `rank`: `['nullable', 'integer', 'min:1', 'max:50']`
    - `requires_approval`: `['sometimes', 'boolean']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Contracts\Http\Resources\ClauseResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `title`: `$this->title`
  - `category`: `$this->category`
  - `status`: `$this->status`
  - `current_version_no`: `$this->current_version_no`
  - `current_body`: `$this->whenLoaded('versions', fn(): ?string => $this->versions->firstWhere('version_no', $this->current_version_no)?->body)`
  - `versions`: `$this->whenLoaded('versions', fn(): array => $this->versions->map(static fn($version): array => ['id' => $version->id, 'version_no' => $version->version_no, 'body' => $version->body, 'change_note' => $version->change_note, 'created_by' => $version->created_by, 'created_at' => $version->created_at?->toIso8601String()])->all())`
  - `fallbacks`: `$this->whenLoaded('fallbacks', fn(): array => $this->fallbacks->map(static fn($fallback): array => ['id' => $fallback->id, 'rank' => $fallback->rank, 'title' => $fallback->title, 'body' => $fallback->body, 'requires_approval' => $fallback->requires_approval])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $clause`
- **Eager Loading (`with`/`load`)**: `['versions', 'fallbacks']`
- **Service / Action Calls**: `$this->library->addFallback()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `DELETE /api/v1/contract-authoring/clauses/{id}/fallbacks/{fallbackId}`

- **Route Name**: `api.v1.contract-authoring.clauses.fallbacks.destroy`
- **Action**: `Modules\Contracts\Http\Controllers\ClauseController@destroyFallback`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts`

#### Parametri di Route e Query String
- **Route Params**: `id`, `fallbackId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $clause`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `POST /api/v1/contract-authoring/clauses/{id}/status`

- **Route Name**: `api.v1.contract-authoring.clauses.status`
- **Action**: `Modules\Contracts\Http\Controllers\ClauseController@transition`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Contracts\Http\Requests\ClauseStatusRequest`
  - **Regole**:
    - `status`: `['required', Rule::in(ContractClause::Statuses)]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Contracts\Http\Resources\ClauseResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `title`: `$this->title`
  - `category`: `$this->category`
  - `status`: `$this->status`
  - `current_version_no`: `$this->current_version_no`
  - `current_body`: `$this->whenLoaded('versions', fn(): ?string => $this->versions->firstWhere('version_no', $this->current_version_no)?->body)`
  - `versions`: `$this->whenLoaded('versions', fn(): array => $this->versions->map(static fn($version): array => ['id' => $version->id, 'version_no' => $version->version_no, 'body' => $version->body, 'change_note' => $version->change_note, 'created_by' => $version->created_by, 'created_at' => $version->created_at?->toIso8601String()])->all())`
  - `fallbacks`: `$this->whenLoaded('fallbacks', fn(): array => $this->fallbacks->map(static fn($fallback): array => ['id' => $fallback->id, 'rank' => $fallback->rank, 'title' => $fallback->title, 'body' => $fallback->body, 'requires_approval' => $fallback->requires_approval])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $clause`
- **Eager Loading (`with`/`load`)**: `['versions', 'fallbacks']`
- **Service / Action Calls**: `$this->library->transition()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/contract-authoring/clauses/{id}/versions`

- **Route Name**: `api.v1.contract-authoring.clauses.versions.store`
- **Action**: `Modules\Contracts\Http\Controllers\ClauseController@addVersion`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Contracts\Http\Requests\AddClauseVersionRequest`
  - **Regole**:
    - `body`: `['required', 'string', 'max:100000']`
    - `change_note`: `['nullable', 'string', 'max:500']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Contracts\Http\Resources\ClauseResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `title`: `$this->title`
  - `category`: `$this->category`
  - `status`: `$this->status`
  - `current_version_no`: `$this->current_version_no`
  - `current_body`: `$this->whenLoaded('versions', fn(): ?string => $this->versions->firstWhere('version_no', $this->current_version_no)?->body)`
  - `versions`: `$this->whenLoaded('versions', fn(): array => $this->versions->map(static fn($version): array => ['id' => $version->id, 'version_no' => $version->version_no, 'body' => $version->body, 'change_note' => $version->change_note, 'created_by' => $version->created_by, 'created_at' => $version->created_at?->toIso8601String()])->all())`
  - `fallbacks`: `$this->whenLoaded('fallbacks', fn(): array => $this->fallbacks->map(static fn($fallback): array => ['id' => $fallback->id, 'rank' => $fallback->rank, 'title' => $fallback->title, 'body' => $fallback->body, 'requires_approval' => $fallback->requires_approval])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $clause`
- **Eager Loading (`with`/`load`)**: `['versions', 'fallbacks']`
- **Service / Action Calls**: `$this->library->addVersion()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/contract-authoring/contract-comments/{id}/resolve`

- **Route Name**: `api.v1.contract-authoring.comments.resolve`
- **Action**: `Modules\Contracts\Http\Controllers\DocumentVersionController@resolveComment`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Contracts\Http\Resources\ContractCommentResource`
  - `id`: `$this->id`
  - `document_version_id`: `$this->document_version_id`
  - `author_id`: `$this->author_id`
  - `line_number`: `$this->line_number`
  - `body`: `$this->body`
  - `status`: `$this->status`
  - `resolved_by`: `$this->resolved_by`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $comment`
- **Service / Action Calls**: `$this->redlining->resolveComment()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/contract-authoring/contracts/{kind}/{id}/rounds`

- **Route Name**: `api.v1.contract-authoring.rounds.index`
- **Action**: `Modules\Contracts\Http\Controllers\NegotiationRoundController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts`

#### Parametri di Route e Query String
- **Route Params**: `kind`, `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Contracts\Http\Resources\NegotiationRoundResource`
  - `id`: `$this->id`
  - `contract_kind`: `$this->contract_kind`
  - `contract_id`: `$this->contract_id`
  - `round_no`: `$this->round_no`
  - `status`: `$this->status`
  - `outcome`: `$this->outcome`
  - `summary`: `$this->summary`
  - `opened_by`: `$this->opened_by`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', ContractNegotiationRound::class`
- **Service / Action Calls**: `$this->register->find()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/contract-authoring/contracts/{kind}/{id}/rounds`

- **Route Name**: `api.v1.contract-authoring.rounds.store`
- **Action**: `Modules\Contracts\Http\Controllers\NegotiationRoundController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts`

#### Parametri di Route e Query String
- **Route Params**: `kind`, `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Contracts\Http\Requests\OpenRoundRequest`
  - **Regole**:
    - `summary`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Contracts\Http\Resources\NegotiationRoundResource`
  - `id`: `$this->id`
  - `contract_kind`: `$this->contract_kind`
  - `contract_id`: `$this->contract_id`
  - `round_no`: `$this->round_no`
  - `status`: `$this->status`
  - `outcome`: `$this->outcome`
  - `summary`: `$this->summary`
  - `opened_by`: `$this->opened_by`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', ContractNegotiationRound::class`
- **Service / Action Calls**: `$this->redlining->openNewRound()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/contract-authoring/contracts/{kind}/{id}/signature-requests`

- **Route Name**: `api.v1.contract-authoring.signature-requests.index`
- **Action**: `Modules\Contracts\Http\Controllers\SignatureRequestController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts`

#### Parametri di Route e Query String
- **Route Params**: `kind`, `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Contracts\Http\Resources\SignatureRequestResource`
  - `id`: `$this->id`
  - `contract_kind`: `$this->contract_kind`
  - `contract_id`: `$this->contract_id`
  - `document_version_id`: `$this->document_version_id`
  - `provider`: `$this->provider`
  - `provider_reference`: `$this->provider_reference`
  - `status`: `$this->status`
  - `order_mode`: `$this->order_mode`
  - `document_hash`: `$this->document_hash`
  - `expires_on`: `$this->expires_on?->toDateString()`
  - `sent_at`: `$this->sent_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `signers`: `$this->whenLoaded('signers', fn(): array => $this->signers->map(static fn($signer): array => ['id' => $signer->id, 'name' => $signer->name, 'email' => $signer->email, 'position' => $signer->position, 'status' => $signer->status, 'signed_at' => $signer->signed_at?->toIso8601String(), 'signature_hash' => $signer->signature_hash, 'decline_reason' => $signer->decline_reason])->all())`
  - `events`: `$this->whenLoaded('events', fn(): array => $this->events->map(static fn($event): array => ['id' => $event->id, 'event' => $event->event, 'signer_id' => $event->signer_id, 'actor_id' => $event->actor_id, 'metadata' => $event->metadata, 'created_at' => $event->created_at?->toIso8601String()])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', ContractSignatureRequest::class`
- **Eager Loading (`with`/`load`)**: `'signers'`
- **Service / Action Calls**: `$this->register->find()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/contract-authoring/contracts/{kind}/{id}/signature-requests`

- **Route Name**: `api.v1.contract-authoring.signature-requests.store`
- **Action**: `Modules\Contracts\Http\Controllers\SignatureRequestController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts`

#### Parametri di Route e Query String
- **Route Params**: `kind`, `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Contracts\Http\Requests\StoreSignatureRequestRequest`
  - **Regole**:
    - `document_version_id`: `['required', 'uuid', $this->ownRow('contract_document_versions')]`
    - `provider`: `['sometimes', 'string', 'max:40']`
    - `order_mode`: `['sometimes', Rule::in(['sequential', 'parallel'])]`
    - `expires_on`: `['nullable', 'date_format:Y-m-d', 'after:today']`
    - `signers`: `['required', 'array', 'min:1', 'max:20']`
    - `signers.*.name`: `['required', 'string', 'max:255']`
    - `signers.*.email`: `['required', 'email', 'max:255', 'distinct:ignore_case']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Contracts\Http\Resources\SignatureRequestResource`
  - `id`: `$this->id`
  - `contract_kind`: `$this->contract_kind`
  - `contract_id`: `$this->contract_id`
  - `document_version_id`: `$this->document_version_id`
  - `provider`: `$this->provider`
  - `provider_reference`: `$this->provider_reference`
  - `status`: `$this->status`
  - `order_mode`: `$this->order_mode`
  - `document_hash`: `$this->document_hash`
  - `expires_on`: `$this->expires_on?->toDateString()`
  - `sent_at`: `$this->sent_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `signers`: `$this->whenLoaded('signers', fn(): array => $this->signers->map(static fn($signer): array => ['id' => $signer->id, 'name' => $signer->name, 'email' => $signer->email, 'position' => $signer->position, 'status' => $signer->status, 'signed_at' => $signer->signed_at?->toIso8601String(), 'signature_hash' => $signer->signature_hash, 'decline_reason' => $signer->decline_reason])->all())`
  - `events`: `$this->whenLoaded('events', fn(): array => $this->events->map(static fn($event): array => ['id' => $event->id, 'event' => $event->event, 'signer_id' => $event->signer_id, 'actor_id' => $event->actor_id, 'metadata' => $event->metadata, 'created_at' => $event->created_at?->toIso8601String()])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', ContractSignatureRequest::class`
- **Service / Action Calls**: `$this->signatures->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/contract-authoring/contracts/{kind}/{id}/versions`

- **Route Name**: `api.v1.contract-authoring.versions.index`
- **Action**: `Modules\Contracts\Http\Controllers\DocumentVersionController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts`

#### Parametri di Route e Query String
- **Route Params**: `kind`, `id`
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Contracts\Http\Resources\DocumentVersionResource`
  - `id`: `$this->id`
  - `contract_kind`: `$this->contract_kind`
  - `contract_id`: `$this->contract_id`
  - `version_no`: `$this->version_no`
  - `source`: `$this->source`
  - `template_id`: `$this->template_id`
  - `round_id`: `$this->round_id`
  - `author_id`: `$this->author_id`
  - `notes`: `$this->notes`
  - `body_hash`: `$this->body_hash`
  - `body`: `$this->body`
  - `open_comments`: `$this->when(isset($this->open_comments_count), $this->open_comments_count)`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', ContractDocumentVersion::class`
- **Service / Action Calls**: `$this->register->find()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/contract-authoring/contracts/{kind}/{id}/versions`

- **Route Name**: `api.v1.contract-authoring.versions.store`
- **Action**: `Modules\Contracts\Http\Controllers\DocumentVersionController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts`

#### Parametri di Route e Query String
- **Route Params**: `kind`, `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Contracts\Http\Requests\StoreDocumentVersionRequest`
  - **Regole**:
    - `body`: `['required', 'string', 'max:500000']`
    - `source`: `['sometimes', Rule::in(['edit', 'counterparty'])]`
    - `notes`: `['nullable', 'string', 'max:500']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Contracts\Http\Resources\DocumentVersionResource`
  - `id`: `$this->id`
  - `contract_kind`: `$this->contract_kind`
  - `contract_id`: `$this->contract_id`
  - `version_no`: `$this->version_no`
  - `source`: `$this->source`
  - `template_id`: `$this->template_id`
  - `round_id`: `$this->round_id`
  - `author_id`: `$this->author_id`
  - `notes`: `$this->notes`
  - `body_hash`: `$this->body_hash`
  - `body`: `$this->body`
  - `open_comments`: `$this->when(isset($this->open_comments_count), $this->open_comments_count)`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', ContractDocumentVersion::class`
- **Service / Action Calls**: `$this->redlining->addVersion()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/contract-authoring/contracts/{kind}/{id}/versions/compare`

- **Route Name**: `api.v1.contract-authoring.versions.compare`
- **Action**: `Modules\Contracts\Http\Controllers\DocumentVersionController@compare`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts`

#### Parametri di Route e Query String
- **Route Params**: `kind`, `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `from`: `['required', 'integer', 'min:1']`
  - `to`: `['required', 'integer', 'min:1']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $this->redlining->compare($find((int) $query['from']), $find((int) $query['to']))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', ContractDocumentVersion::class`
- **Service / Action Calls**: `$this->register->find()`, `$this->redlining->compare()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/contract-authoring/contracts/{kind}/{id}/versions/from-template`

- **Route Name**: `api.v1.contract-authoring.versions.from-template`
- **Action**: `Modules\Contracts\Http\Controllers\DocumentVersionController@fromTemplate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts`

#### Parametri di Route e Query String
- **Route Params**: `kind`, `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Contracts\Http\Requests\StoreVersionFromTemplateRequest`
  - **Regole**:
    - `template_id`: `[$this->routeIs('*.templates.preview') ? 'sometimes' : 'required', 'uuid', $this->ownRow('contract_templates')]`
    - `variables`: `['nullable', 'array']`
    - `variables.*`: `['nullable', static function (string $attribute, mixed $value, Closure $fail): void {
    if (!is_scalar($value)) {
        $fail('The ' . $attribute . ' must be a scalar value.');
    }
}]`
    - `include_optional`: `['sometimes', 'array']`
    - `include_optional.*`: `['uuid']`
    - `fallback_ranks`: `['sometimes', 'array']`
    - `fallback_ranks.*`: `['integer', 'min:1', 'max:50']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Contracts\Http\Resources\DocumentVersionResource`
  - `id`: `$this->id`
  - `contract_kind`: `$this->contract_kind`
  - `contract_id`: `$this->contract_id`
  - `version_no`: `$this->version_no`
  - `source`: `$this->source`
  - `template_id`: `$this->template_id`
  - `round_id`: `$this->round_id`
  - `author_id`: `$this->author_id`
  - `notes`: `$this->notes`
  - `body_hash`: `$this->body_hash`
  - `body`: `$this->body`
  - `open_comments`: `$this->when(isset($this->open_comments_count), $this->open_comments_count)`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', ContractDocumentVersion::class`
- **Service / Action Calls**: `$this->redlining->addVersionFromTemplate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/contract-authoring/document-versions/{id}`

- **Route Name**: `api.v1.contract-authoring.versions.show`
- **Action**: `Modules\Contracts\Http\Controllers\DocumentVersionController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Contracts\Http\Resources\DocumentVersionResource`
  - `id`: `$this->id`
  - `contract_kind`: `$this->contract_kind`
  - `contract_id`: `$this->contract_id`
  - `version_no`: `$this->version_no`
  - `source`: `$this->source`
  - `template_id`: `$this->template_id`
  - `round_id`: `$this->round_id`
  - `author_id`: `$this->author_id`
  - `notes`: `$this->notes`
  - `body_hash`: `$this->body_hash`
  - `body`: `$this->body`
  - `open_comments`: `$this->when(isset($this->open_comments_count), $this->open_comments_count)`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $version`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/contract-authoring/document-versions/{id}/comments`

- **Route Name**: `api.v1.contract-authoring.comments.index`
- **Action**: `Modules\Contracts\Http\Controllers\DocumentVersionController@comments`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Contracts\Http\Resources\ContractCommentResource`
  - `id`: `$this->id`
  - `document_version_id`: `$this->document_version_id`
  - `author_id`: `$this->author_id`
  - `line_number`: `$this->line_number`
  - `body`: `$this->body`
  - `status`: `$this->status`
  - `resolved_by`: `$this->resolved_by`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $version`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/contract-authoring/document-versions/{id}/comments`

- **Route Name**: `api.v1.contract-authoring.comments.store`
- **Action**: `Modules\Contracts\Http\Controllers\DocumentVersionController@addComment`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Contracts\Http\Requests\SaveContractCommentRequest`
  - **Regole**:
    - `body`: `['required', 'string', 'max:5000']`
    - `line_number`: `['nullable', 'integer', 'min:1', 'max:1000000']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Contracts\Http\Resources\ContractCommentResource`
  - `id`: `$this->id`
  - `document_version_id`: `$this->document_version_id`
  - `author_id`: `$this->author_id`
  - `line_number`: `$this->line_number`
  - `body`: `$this->body`
  - `status`: `$this->status`
  - `resolved_by`: `$this->resolved_by`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $version`
- **Service / Action Calls**: `$this->redlining->comment()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/contract-authoring/negotiation-rounds/{id}/close`

- **Route Name**: `api.v1.contract-authoring.rounds.close`
- **Action**: `Modules\Contracts\Http\Controllers\NegotiationRoundController@close`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Contracts\Http\Requests\CloseRoundRequest`
  - **Regole**:
    - `outcome`: `['required', Rule::in(ContractNegotiationRound::Outcomes)]`
    - `summary`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Contracts\Http\Resources\NegotiationRoundResource`
  - `id`: `$this->id`
  - `contract_kind`: `$this->contract_kind`
  - `contract_id`: `$this->contract_id`
  - `round_no`: `$this->round_no`
  - `status`: `$this->status`
  - `outcome`: `$this->outcome`
  - `summary`: `$this->summary`
  - `opened_by`: `$this->opened_by`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $round`
- **Service / Action Calls**: `$this->redlining->closeRound()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/contract-authoring/signature-providers`

- **Route Name**: `api.v1.contract-authoring.signature-providers.index`
- **Action**: `Modules\Contracts\Http\Controllers\SignatureRequestController@providers`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $this->signatures->providerNames()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', ContractSignatureRequest::class`
- **Service / Action Calls**: `$this->signatures->providerNames()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/contract-authoring/signature-requests/{id}`

- **Route Name**: `api.v1.contract-authoring.signature-requests.show`
- **Action**: `Modules\Contracts\Http\Controllers\SignatureRequestController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Contracts\Http\Resources\SignatureRequestResource`
  - `id`: `$this->id`
  - `contract_kind`: `$this->contract_kind`
  - `contract_id`: `$this->contract_id`
  - `document_version_id`: `$this->document_version_id`
  - `provider`: `$this->provider`
  - `provider_reference`: `$this->provider_reference`
  - `status`: `$this->status`
  - `order_mode`: `$this->order_mode`
  - `document_hash`: `$this->document_hash`
  - `expires_on`: `$this->expires_on?->toDateString()`
  - `sent_at`: `$this->sent_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `signers`: `$this->whenLoaded('signers', fn(): array => $this->signers->map(static fn($signer): array => ['id' => $signer->id, 'name' => $signer->name, 'email' => $signer->email, 'position' => $signer->position, 'status' => $signer->status, 'signed_at' => $signer->signed_at?->toIso8601String(), 'signature_hash' => $signer->signature_hash, 'decline_reason' => $signer->decline_reason])->all())`
  - `events`: `$this->whenLoaded('events', fn(): array => $this->events->map(static fn($event): array => ['id' => $event->id, 'event' => $event->event, 'signer_id' => $event->signer_id, 'actor_id' => $event->actor_id, 'metadata' => $event->metadata, 'created_at' => $event->created_at?->toIso8601String()])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $signatureRequest`
- **Eager Loading (`with`/`load`)**: `['signers', 'events']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/contract-authoring/signature-requests/{id}/cancel`

- **Route Name**: `api.v1.contract-authoring.signature-requests.cancel`
- **Action**: `Modules\Contracts\Http\Controllers\SignatureRequestController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Contracts\Http\Resources\SignatureRequestResource`
  - `id`: `$this->id`
  - `contract_kind`: `$this->contract_kind`
  - `contract_id`: `$this->contract_id`
  - `document_version_id`: `$this->document_version_id`
  - `provider`: `$this->provider`
  - `provider_reference`: `$this->provider_reference`
  - `status`: `$this->status`
  - `order_mode`: `$this->order_mode`
  - `document_hash`: `$this->document_hash`
  - `expires_on`: `$this->expires_on?->toDateString()`
  - `sent_at`: `$this->sent_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `signers`: `$this->whenLoaded('signers', fn(): array => $this->signers->map(static fn($signer): array => ['id' => $signer->id, 'name' => $signer->name, 'email' => $signer->email, 'position' => $signer->position, 'status' => $signer->status, 'signed_at' => $signer->signed_at?->toIso8601String(), 'signature_hash' => $signer->signature_hash, 'decline_reason' => $signer->decline_reason])->all())`
  - `events`: `$this->whenLoaded('events', fn(): array => $this->events->map(static fn($event): array => ['id' => $event->id, 'event' => $event->event, 'signer_id' => $event->signer_id, 'actor_id' => $event->actor_id, 'metadata' => $event->metadata, 'created_at' => $event->created_at?->toIso8601String()])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $signatureRequest`
- **Service / Action Calls**: `$this->signatures->cancel()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/contract-authoring/signature-requests/{id}/decline`

- **Route Name**: `api.v1.contract-authoring.signature-requests.decline`
- **Action**: `Modules\Contracts\Http\Controllers\SignatureRequestController@decline`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Contracts\Http\Requests\DeclineSignatureRequest`
  - **Regole**:
    - `token`: `['required', 'string', 'max:200']`
    - `reason`: `['required', 'string', 'max:500']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Contracts\Http\Resources\SignatureRequestResource`
  - `id`: `$this->id`
  - `contract_kind`: `$this->contract_kind`
  - `contract_id`: `$this->contract_id`
  - `document_version_id`: `$this->document_version_id`
  - `provider`: `$this->provider`
  - `provider_reference`: `$this->provider_reference`
  - `status`: `$this->status`
  - `order_mode`: `$this->order_mode`
  - `document_hash`: `$this->document_hash`
  - `expires_on`: `$this->expires_on?->toDateString()`
  - `sent_at`: `$this->sent_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `signers`: `$this->whenLoaded('signers', fn(): array => $this->signers->map(static fn($signer): array => ['id' => $signer->id, 'name' => $signer->name, 'email' => $signer->email, 'position' => $signer->position, 'status' => $signer->status, 'signed_at' => $signer->signed_at?->toIso8601String(), 'signature_hash' => $signer->signature_hash, 'decline_reason' => $signer->decline_reason])->all())`
  - `events`: `$this->whenLoaded('events', fn(): array => $this->events->map(static fn($event): array => ['id' => $event->id, 'event' => $event->event, 'signer_id' => $event->signer_id, 'actor_id' => $event->actor_id, 'metadata' => $event->metadata, 'created_at' => $event->created_at?->toIso8601String()])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $signatureRequest`
- **Service / Action Calls**: `$this->signatures->decline()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/contract-authoring/signature-requests/{id}/send`

- **Route Name**: `api.v1.contract-authoring.signature-requests.send`
- **Action**: `Modules\Contracts\Http\Controllers\SignatureRequestController@send`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Contracts\Http\Resources\SignatureRequestResource`
  - `id`: `$this->id`
  - `contract_kind`: `$this->contract_kind`
  - `contract_id`: `$this->contract_id`
  - `document_version_id`: `$this->document_version_id`
  - `provider`: `$this->provider`
  - `provider_reference`: `$this->provider_reference`
  - `status`: `$this->status`
  - `order_mode`: `$this->order_mode`
  - `document_hash`: `$this->document_hash`
  - `expires_on`: `$this->expires_on?->toDateString()`
  - `sent_at`: `$this->sent_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `signers`: `$this->whenLoaded('signers', fn(): array => $this->signers->map(static fn($signer): array => ['id' => $signer->id, 'name' => $signer->name, 'email' => $signer->email, 'position' => $signer->position, 'status' => $signer->status, 'signed_at' => $signer->signed_at?->toIso8601String(), 'signature_hash' => $signer->signature_hash, 'decline_reason' => $signer->decline_reason])->all())`
  - `events`: `$this->whenLoaded('events', fn(): array => $this->events->map(static fn($event): array => ['id' => $event->id, 'event' => $event->event, 'signer_id' => $event->signer_id, 'actor_id' => $event->actor_id, 'metadata' => $event->metadata, 'created_at' => $event->created_at?->toIso8601String()])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $signatureRequest`
- **Service / Action Calls**: `$this->signatures->send()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/contract-authoring/signature-requests/{id}/sign`

- **Route Name**: `api.v1.contract-authoring.signature-requests.sign`
- **Action**: `Modules\Contracts\Http\Controllers\SignatureRequestController@sign`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Contracts\Http\Requests\SignContractRequest`
  - **Regole**:
    - `token`: `['required', 'string', 'max:200']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Contracts\Http\Resources\SignatureRequestResource`
  - `id`: `$this->id`
  - `contract_kind`: `$this->contract_kind`
  - `contract_id`: `$this->contract_id`
  - `document_version_id`: `$this->document_version_id`
  - `provider`: `$this->provider`
  - `provider_reference`: `$this->provider_reference`
  - `status`: `$this->status`
  - `order_mode`: `$this->order_mode`
  - `document_hash`: `$this->document_hash`
  - `expires_on`: `$this->expires_on?->toDateString()`
  - `sent_at`: `$this->sent_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `signers`: `$this->whenLoaded('signers', fn(): array => $this->signers->map(static fn($signer): array => ['id' => $signer->id, 'name' => $signer->name, 'email' => $signer->email, 'position' => $signer->position, 'status' => $signer->status, 'signed_at' => $signer->signed_at?->toIso8601String(), 'signature_hash' => $signer->signature_hash, 'decline_reason' => $signer->decline_reason])->all())`
  - `events`: `$this->whenLoaded('events', fn(): array => $this->events->map(static fn($event): array => ['id' => $event->id, 'event' => $event->event, 'signer_id' => $event->signer_id, 'actor_id' => $event->actor_id, 'metadata' => $event->metadata, 'created_at' => $event->created_at?->toIso8601String()])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $signatureRequest`
- **Service / Action Calls**: `$this->signatures->sign()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/contract-authoring/templates`

- **Route Name**: `api.v1.contract-authoring.templates.index`
- **Action**: `Modules\Contracts\Http\Controllers\ContractTemplateController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `status`: `['nullable', 'in:' . implode(',', ContractTemplate::Statuses)]`
  - `contract_kind`: `['nullable', 'in:customer,supplier']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Contracts\Http\Resources\ContractTemplateResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `contract_kind`: `$this->contract_kind`
  - `status`: `$this->status`
  - `variables`: `$this->variables ?? []`
  - `clauses`: `$this->whenLoaded('templateClauses', fn(): array => $this->templateClauses->map(static fn($entry): array => ['id' => $entry->id, 'clause_id' => $entry->clause_id, 'position' => $entry->position, 'is_optional' => $entry->is_optional, 'code' => $entry->clause?->code, 'title' => $entry->clause?->title])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', ContractTemplate::class`
- **Eager Loading (`with`/`load`)**: `'templateClauses.clause'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/contract-authoring/templates`

- **Route Name**: `api.v1.contract-authoring.templates.store`
- **Action**: `Modules\Contracts\Http\Controllers\ContractTemplateController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Contracts\Http\Requests\SaveTemplateRequest`
  - **Regole**:
    - `__raw__`: `return $this->forMethod(['name' => ['required', 'string', 'max:255'], 'contract_kind' => ['nullable', Rule::in(['customer', 'supplier'])], 'status' => ['sometimes', Rule::in(ContractTemplate::Statuses)], 'variables' => ['nullable', 'array', 'max:100'], 'variables.*.key' => ['required', 'string', 'regex:/^[A-Za-z0-9_.-]+$/', 'max:60', 'distinct'], 'variables.*.label' => ['nullable', 'string', 'max:120'], 'variables.*.required' => ['sometimes', 'boolean'], 'variables.*.default' => ['nullable', 'string', 'max:500'], 'clauses' => ['required', 'array', 'min:1', 'max:200'], 'clauses.*.clause_id' => ['required', 'uuid', $this->ownRow('contract_clauses')], 'clauses.*.is_optional' => ['sometimes', 'boolean']]);`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Contracts\Http\Resources\ContractTemplateResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `contract_kind`: `$this->contract_kind`
  - `status`: `$this->status`
  - `variables`: `$this->variables ?? []`
  - `clauses`: `$this->whenLoaded('templateClauses', fn(): array => $this->templateClauses->map(static fn($entry): array => ['id' => $entry->id, 'clause_id' => $entry->clause_id, 'position' => $entry->position, 'is_optional' => $entry->is_optional, 'code' => $entry->clause?->code, 'title' => $entry->clause?->title])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', ContractTemplate::class`
- **Service / Action Calls**: `$this->templates->save()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/contract-authoring/templates/{id}`

- **Route Name**: `api.v1.contract-authoring.templates.show`
- **Action**: `Modules\Contracts\Http\Controllers\ContractTemplateController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Contracts\Http\Resources\ContractTemplateResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `contract_kind`: `$this->contract_kind`
  - `status`: `$this->status`
  - `variables`: `$this->variables ?? []`
  - `clauses`: `$this->whenLoaded('templateClauses', fn(): array => $this->templateClauses->map(static fn($entry): array => ['id' => $entry->id, 'clause_id' => $entry->clause_id, 'position' => $entry->position, 'is_optional' => $entry->is_optional, 'code' => $entry->clause?->code, 'title' => $entry->clause?->title])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $template`
- **Eager Loading (`with`/`load`)**: `'templateClauses.clause'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/contract-authoring/templates/{id}`

- **Route Name**: `api.v1.contract-authoring.templates.update`
- **Action**: `Modules\Contracts\Http\Controllers\ContractTemplateController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Contracts\Http\Requests\SaveTemplateRequest`
  - **Regole**:
    - `__raw__`: `return $this->forMethod(['name' => ['required', 'string', 'max:255'], 'contract_kind' => ['nullable', Rule::in(['customer', 'supplier'])], 'status' => ['sometimes', Rule::in(ContractTemplate::Statuses)], 'variables' => ['nullable', 'array', 'max:100'], 'variables.*.key' => ['required', 'string', 'regex:/^[A-Za-z0-9_.-]+$/', 'max:60', 'distinct'], 'variables.*.label' => ['nullable', 'string', 'max:120'], 'variables.*.required' => ['sometimes', 'boolean'], 'variables.*.default' => ['nullable', 'string', 'max:500'], 'clauses' => ['required', 'array', 'min:1', 'max:200'], 'clauses.*.clause_id' => ['required', 'uuid', $this->ownRow('contract_clauses')], 'clauses.*.is_optional' => ['sometimes', 'boolean']]);`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Contracts\Http\Resources\ContractTemplateResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `contract_kind`: `$this->contract_kind`
  - `status`: `$this->status`
  - `variables`: `$this->variables ?? []`
  - `clauses`: `$this->whenLoaded('templateClauses', fn(): array => $this->templateClauses->map(static fn($entry): array => ['id' => $entry->id, 'clause_id' => $entry->clause_id, 'position' => $entry->position, 'is_optional' => $entry->is_optional, 'code' => $entry->clause?->code, 'title' => $entry->clause?->title])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $template`
- **Service / Action Calls**: `$this->templates->save()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/contract-authoring/templates/{id}`

- **Route Name**: `api.v1.contract-authoring.templates.destroy`
- **Action**: `Modules\Contracts\Http\Controllers\ContractTemplateController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $template`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `POST /api/v1/contract-authoring/templates/{id}/preview`

- **Route Name**: `api.v1.contract-authoring.templates.preview`
- **Action**: `Modules\Contracts\Http\Controllers\ContractTemplateController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Contracts\Http\Requests\StoreVersionFromTemplateRequest`
  - **Regole**:
    - `template_id`: `[$this->routeIs('*.templates.preview') ? 'sometimes' : 'required', 'uuid', $this->ownRow('contract_templates')]`
    - `variables`: `['nullable', 'array']`
    - `variables.*`: `['nullable', static function (string $attribute, mixed $value, Closure $fail): void {
    if (!is_scalar($value)) {
        $fail('The ' . $attribute . ' must be a scalar value.');
    }
}]`
    - `include_optional`: `['sometimes', 'array']`
    - `include_optional.*`: `['uuid']`
    - `fallback_ranks`: `['sometimes', 'array']`
    - `fallback_ranks.*`: `['integer', 'min:1', 'max:50']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => ['body' => $this->assembler->assemble($template, $data['variables'] ?? [], $data['include_optional'] ?? [], $data['fallback_ranks'] ?? [])]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $template`
- **Service / Action Calls**: `$this->assembler->assemble()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/contract-register`

- **Route Name**: `contracts.index`
- **Action**: `Modules\Contracts\Http\Controllers\ContractRegisterController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Contracts\Http\Resources\ContractResource`
  - `kind`: `$isCustomer ? ContractKind::Customer->value : ContractKind::Supplier->value`
  - `id`: `(string) $row->id`
  - `contract_number`: `$row->contract_number`
  - `title`: `$row->title`
  - `counterparty_id`: `$read('customer_id', 'supplier_id', 'counterparty_id')`
  - `start_date`: `$this->dateOf($read('start_date', 'starts_at', 'start_date'))`
  - `end_date`: `$this->dateOf($read('end_date', 'ends_at', 'end_date'))`
  - `contract_value`: `$read('annual_value', 'total_committed_amount', 'contract_value')`
  - `currency`: `$isModel ? $isCustomer ? $row->currency : null : $row->currency`
  - `status`: `$row->status`
  - `auto_renew`: `(bool) $row->auto_renew`
  - `notice_period_days`: `$row->notice_period_days === null ? null : (int) $row->notice_period_days`
  - `renewal_term_months`: `$row->renewal_term_months === null ? null : (int) $row->renewal_term_months`
  - `alert_days_before`: `(int) $row->alert_days_before`
  - `notice_deadline`: `$this->dateOf($row->notice_deadline)`
  - `notice_given_at`: `$row->notice_given_at`
  - `lifecycle_status`: `$status?->value`
  - `allowed_transitions`: `array_map(static fn(ContractStatus $next): string => $next->value, $status?->next() ?? [])`
  - `days_to_notice_deadline`: `$noticeDeadline === null || $status?->isInForce() !== true ? null : (int) $today->diffInDays(CarbonImmutable::parse($noticeDeadline)->startOfDay(), false)`
  - `notice_given_late`: `$row->notice_given_at !== null && $noticeDeadline !== null && CarbonImmutable::parse($row->notice_given_at)->toDateString() > CarbonImmutable::parse($noticeDeadline)->toDateString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->register->paginate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/contract-register`

- **Route Name**: `contracts.store`
- **Action**: `Modules\Contracts\Http\Controllers\ContractRegisterController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Contracts\Http\Requests\StoreContractRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `kind`: `['required', Rule::enum(ContractKind::class)]`
    - `counterparty_id`: `['required', 'uuid', Rule::exists($counterparties, 'id')->where(static fn(Builder $query): Builder => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))]`
    - `contract_number`: `['required', 'string', 'max:60', Rule::unique($numbers, 'contract_number')->where(static fn(Builder $query): Builder => $query->where('tenant_id', $tenantId))]`
    - `title`: `['required', 'string', 'max:180']`
    - `start_date`: `['required', 'date']`
    - `end_date`: `[$isSupplier ? 'required' : 'nullable', 'date', 'after_or_equal:start_date']`
    - `contract_value`: `['nullable', 'decimal:0,2', 'min:0']`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `status`: `['nullable', 'string', 'in:draft,active']`
    - `auto_renew`: `['nullable', 'boolean']`
    - `notice_period_days`: `['nullable', 'integer', 'min:0', 'max:3650']`
    - `renewal_term_months`: `['nullable', 'integer', 'min:1', 'max:600']`
    - `alert_days_before`: `['nullable', 'integer', 'min:0', 'max:3650']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Contracts\Http\Resources\ContractResource`
  - `kind`: `$isCustomer ? ContractKind::Customer->value : ContractKind::Supplier->value`
  - `id`: `(string) $row->id`
  - `contract_number`: `$row->contract_number`
  - `title`: `$row->title`
  - `counterparty_id`: `$read('customer_id', 'supplier_id', 'counterparty_id')`
  - `start_date`: `$this->dateOf($read('start_date', 'starts_at', 'start_date'))`
  - `end_date`: `$this->dateOf($read('end_date', 'ends_at', 'end_date'))`
  - `contract_value`: `$read('annual_value', 'total_committed_amount', 'contract_value')`
  - `currency`: `$isModel ? $isCustomer ? $row->currency : null : $row->currency`
  - `status`: `$row->status`
  - `auto_renew`: `(bool) $row->auto_renew`
  - `notice_period_days`: `$row->notice_period_days === null ? null : (int) $row->notice_period_days`
  - `renewal_term_months`: `$row->renewal_term_months === null ? null : (int) $row->renewal_term_months`
  - `alert_days_before`: `(int) $row->alert_days_before`
  - `notice_deadline`: `$this->dateOf($row->notice_deadline)`
  - `notice_given_at`: `$row->notice_given_at`
  - `lifecycle_status`: `$status?->value`
  - `allowed_transitions`: `array_map(static fn(ContractStatus $next): string => $next->value, $status?->next() ?? [])`
  - `days_to_notice_deadline`: `$noticeDeadline === null || $status?->isInForce() !== true ? null : (int) $today->diffInDays(CarbonImmutable::parse($noticeDeadline)->startOfDay(), false)`
  - `notice_given_late`: `$row->notice_given_at !== null && $noticeDeadline !== null && CarbonImmutable::parse($row->notice_given_at)->toDateString() > CarbonImmutable::parse($noticeDeadline)->toDateString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->register->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/contract-register/alerts`

- **Route Name**: `contracts.alerts`
- **Action**: `Modules\Contracts\Http\Controllers\ContractRegisterController@alerts`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `status` (default: `'open'`)
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Contracts\Http\Resources\ContractAlertResource`
  - `id`: `(string) $this->id`
  - `contract_kind`: `$this->contract_kind`
  - `contract_id`: `(string) $this->contract_id`
  - `alert_type`: `$this->alert_type`
  - `due_on`: `$this->due_on->toDateString()`
  - `status`: `$this->status`
  - `is_acknowledged`: `$this->status === 'acknowledged'`
  - `contract_number`: `$this->contract_number ?? null`
  - `contract_title`: `$this->contract_title ?? null`
  - `acknowledged_at`: `$this->acknowledged_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/contract-register/alerts/{id}/acknowledge`

- **Route Name**: `contracts.alerts.acknowledge`
- **Action**: `Modules\Contracts\Http\Controllers\ContractRegisterController@acknowledgeAlert`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Contracts\Http\Resources\ContractAlertResource`
  - `id`: `(string) $this->id`
  - `contract_kind`: `$this->contract_kind`
  - `contract_id`: `(string) $this->contract_id`
  - `alert_type`: `$this->alert_type`
  - `due_on`: `$this->due_on->toDateString()`
  - `status`: `$this->status`
  - `is_acknowledged`: `$this->status === 'acknowledged'`
  - `contract_number`: `$this->contract_number ?? null`
  - `contract_title`: `$this->contract_title ?? null`
  - `acknowledged_at`: `$this->acknowledged_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/contract-register/obligations`

- **Route Name**: `contracts.obligations.index`
- **Action**: `Modules\Contracts\Http\Controllers\ContractObligationController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `contract_kind`: `['nullable', 'in:customer,supplier']`
  - `contract_id`: `['nullable', 'uuid']`
  - `type`: `['nullable', 'in:obligation,milestone']`
  - `status`: `['nullable', 'in:open,completed,waived']`
  - `owner_user_id`: `['nullable', 'uuid']`
  - `due_within_days`: `['nullable', 'integer', 'min:0', 'max:3650']`
  - `overdue`: `['nullable', 'boolean']`
  - `per_page`: `['nullable', 'integer', 'min:5', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Contracts\Http\Resources\ContractObligationResource`
  - `id`: `(string) $this->id`
  - `contract_kind`: `$this->contract_kind`
  - `contract_id`: `(string) $this->contract_id`
  - `type`: `$this->type`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `responsible_party`: `$this->responsible_party`
  - `owner_user_id`: `$this->owner_user_id`
  - `due_date`: `$this->due_date->toDateString()`
  - `amount`: `$this->amount`
  - `currency`: `$this->currency`
  - `status`: `$this->status`
  - `is_overdue`: `$this->isOverdue(app(TenantClock::class)->today())`
  - `remind_days_before`: `(int) $this->remind_days_before`
  - `reminded_at`: `$this->reminded_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `completion_note`: `$this->completion_note`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->obligations->query()`, `$this->clock->today()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/contract-register/obligations/{obligationId}`

- **Route Name**: `contracts.obligations.update`
- **Action**: `Modules\Contracts\Http\Controllers\ContractObligationController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts`

#### Parametri di Route e Query String
- **Route Params**: `obligationId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Contracts\Http\Requests\SaveContractObligationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `title`: `['required', 'string', 'max:255']`
    - `type`: `['required', Rule::in(ContractObligation::Types)]`
    - `description`: `['nullable', 'string', 'max:5000']`
    - `responsible_party`: `['nullable', Rule::in(['own', 'counterparty'])]`
    - `owner_user_id`: `['nullable', 'uuid', Rule::exists('tenant_user', 'user_id')->where('tenant_id', app(TenantContext::class)->getTenantId())]`
    - `due_date`: `['required', 'date_format:Y-m-d']`
    - `amount`: `['nullable', 'decimal:0,2', 'min:0', 'required_with:currency']`
    - `currency`: `['nullable', 'string', 'size:3', 'required_with:amount']`
    - `remind_days_before`: `['nullable', 'integer', 'min:0', 'max:365']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Contracts\Http\Resources\ContractObligationResource`
  - `id`: `(string) $this->id`
  - `contract_kind`: `$this->contract_kind`
  - `contract_id`: `(string) $this->contract_id`
  - `type`: `$this->type`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `responsible_party`: `$this->responsible_party`
  - `owner_user_id`: `$this->owner_user_id`
  - `due_date`: `$this->due_date->toDateString()`
  - `amount`: `$this->amount`
  - `currency`: `$this->currency`
  - `status`: `$this->status`
  - `is_overdue`: `$this->isOverdue(app(TenantClock::class)->today())`
  - `remind_days_before`: `(int) $this->remind_days_before`
  - `reminded_at`: `$this->reminded_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `completion_note`: `$this->completion_note`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($obligation->status !== 'open')`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/contract-register/obligations/{obligationId}`

- **Route Name**: `contracts.obligations.destroy`
- **Action**: `Modules\Contracts\Http\Controllers\ContractObligationController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts`

#### Parametri di Route e Query String
- **Route Params**: `obligationId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, 'Obligation deleted')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($obligation->status !== 'open')`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/contract-register/obligations/{obligationId}/complete`

- **Route Name**: `contracts.obligations.complete`
- **Action**: `Modules\Contracts\Http\Controllers\ContractObligationController@complete`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts`

#### Parametri di Route e Query String
- **Route Params**: `obligationId`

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

### `POST /api/v1/contract-register/obligations/{obligationId}/waive`

- **Route Name**: `contracts.obligations.waive`
- **Action**: `Modules\Contracts\Http\Controllers\ContractObligationController@waive`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts`

#### Parametri di Route e Query String
- **Route Params**: `obligationId`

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

### `GET|HEAD /api/v1/contract-register/{kind}/{id}`

- **Route Name**: `contracts.show`
- **Action**: `Modules\Contracts\Http\Controllers\ContractRegisterController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts`

#### Parametri di Route e Query String
- **Route Params**: `kind`, `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Contracts\Http\Resources\ContractResource`
  - `kind`: `$isCustomer ? ContractKind::Customer->value : ContractKind::Supplier->value`
  - `id`: `(string) $row->id`
  - `contract_number`: `$row->contract_number`
  - `title`: `$row->title`
  - `counterparty_id`: `$read('customer_id', 'supplier_id', 'counterparty_id')`
  - `start_date`: `$this->dateOf($read('start_date', 'starts_at', 'start_date'))`
  - `end_date`: `$this->dateOf($read('end_date', 'ends_at', 'end_date'))`
  - `contract_value`: `$read('annual_value', 'total_committed_amount', 'contract_value')`
  - `currency`: `$isModel ? $isCustomer ? $row->currency : null : $row->currency`
  - `status`: `$row->status`
  - `auto_renew`: `(bool) $row->auto_renew`
  - `notice_period_days`: `$row->notice_period_days === null ? null : (int) $row->notice_period_days`
  - `renewal_term_months`: `$row->renewal_term_months === null ? null : (int) $row->renewal_term_months`
  - `alert_days_before`: `(int) $row->alert_days_before`
  - `notice_deadline`: `$this->dateOf($row->notice_deadline)`
  - `notice_given_at`: `$row->notice_given_at`
  - `lifecycle_status`: `$status?->value`
  - `allowed_transitions`: `array_map(static fn(ContractStatus $next): string => $next->value, $status?->next() ?? [])`
  - `days_to_notice_deadline`: `$noticeDeadline === null || $status?->isInForce() !== true ? null : (int) $today->diffInDays(CarbonImmutable::parse($noticeDeadline)->startOfDay(), false)`
  - `notice_given_late`: `$row->notice_given_at !== null && $noticeDeadline !== null && CarbonImmutable::parse($row->notice_given_at)->toDateString() > CarbonImmutable::parse($noticeDeadline)->toDateString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->register->find()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/contract-register/{kind}/{id}/documents`

- **Route Name**: `contracts.documents.index`
- **Action**: `Modules\Contracts\Http\Controllers\ContractDocumentController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts`

#### Parametri di Route e Query String
- **Route Params**: `kind`, `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Documents\Http\Resources\DocumentResource`
  - `id`: `(string) $this->id`
  - `folder_id`: `$this->folder_id`
  - `folder_name`: `$this->whenLoaded('folder', fn(): ?string => $this->folder?->name)`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `document_type`: `$this->document_type`
  - `status`: `$this->status`
  - `current_version`: `(int) $this->current_version`
  - `is_confidential`: `(bool) $this->is_confidential`
  - `source`: `$this->source ?? 'web'`
  - `signature`: `$this->resource->getAttribute('signature_info')`
  - `snippet`: `$this->resource->getAttribute('search_snippet')`
  - `link_labels`: `$this->resource->getAttribute('link_labels')`
  - `access_roles`: `$this->access_roles ?? []`
  - `metadata`: `(object) ($this->metadata ?? [])`
  - `retention_policy_id`: `$this->retention_policy_id`
  - `retention_until`: `$this->retention_until?->toDateString()`
  - `legal_hold`: `(bool) $this->legal_hold`
  - `legal_hold_reason`: `$this->legal_hold_reason`
  - `is_checked_out`: `$this->isCheckedOut()`
  - `checked_out_by`: `$this->checked_out_by`
  - `checked_out_at`: `$this->checked_out_at?->toIso8601String()`
  - `lock_expires_at`: `$this->lock_expires_at?->toIso8601String()`
  - `checkout_note`: `$this->checkout_note`
  - `tags`: `$this->whenLoaded('tags', fn(): array => $this->tags->map(static fn(DmsTag $tag): array => ['id' => (string) $tag->id, 'name' => $tag->name])->all())`
  - `links`: `$this->whenLoaded('links', fn(): array => $this->links->map(static fn(DmsDocumentLink $link): array => ['id' => (string) $link->id, 'linkable_type' => $link->linkable_type, 'linkable_id' => (string) $link->linkable_id])->all())`
  - `latest_version`: `$this->whenLoaded('latestVersion', fn(): ?DocumentVersionResource => $this->latestVersion !== null ? new DocumentVersionResource($this->latestVersion) : null)`
  - `versions`: `DocumentVersionResource::collection($this->whenLoaded('versions'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Documents\Http\Resources\DocumentVersionResource`**:
    - `id`: `(string) $this->id`
    - `document_id`: `(string) $this->document_id`
    - `version_number`: `(int) $this->version_number`
    - `original_name`: `$this->original_name`
    - `mime_type`: `$this->mime_type`
    - `size`: `(int) $this->size`
    - `sha256`: `$this->sha256`
    - `is_attachment_reference`: `$this->attachment_id !== null`
    - `comment`: `$this->comment`
    - `uploaded_by`: `$this->uploaded_by`
    - `source`: `$this->source ?? 'web'`
    - `is_locked`: `(bool) $this->is_locked`
    - `signature_envelope_id`: `$this->signature_envelope_id`
    - `restored_from_version`: `$this->restored_from_version`
    - `in_vault`: `$this->blob_id !== null`
    - `capture_metadata`: `$this->capture_metadata === null ? null : (object) $this->capture_metadata`
    - `ocr_status`: `$this->whenLoaded('ocrJob', fn(): ?string => $this->ocrJob === null ? null : (string) ($this->ocrJob->status->value ?? $this->ocrJob->status))`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['tags', 'versions']`
- **Service / Action Calls**: `$this->register->find()`, `$this->access->restrict()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/contract-register/{kind}/{id}/documents`

- **Route Name**: `contracts.documents.store`
- **Action**: `Modules\Contracts\Http\Controllers\ContractDocumentController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts`

#### Parametri di Route e Query String
- **Route Params**: `kind`, `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `document_id`: `['required', 'uuid', Rule::exists('dms_documents', 'id')->where('tenant_id', app(TenantContext::class)->getTenantId())->whereNull('deleted_at')]`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Documents\Http\Resources\DocumentResource`
  - `id`: `(string) $this->id`
  - `folder_id`: `$this->folder_id`
  - `folder_name`: `$this->whenLoaded('folder', fn(): ?string => $this->folder?->name)`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `document_type`: `$this->document_type`
  - `status`: `$this->status`
  - `current_version`: `(int) $this->current_version`
  - `is_confidential`: `(bool) $this->is_confidential`
  - `source`: `$this->source ?? 'web'`
  - `signature`: `$this->resource->getAttribute('signature_info')`
  - `snippet`: `$this->resource->getAttribute('search_snippet')`
  - `link_labels`: `$this->resource->getAttribute('link_labels')`
  - `access_roles`: `$this->access_roles ?? []`
  - `metadata`: `(object) ($this->metadata ?? [])`
  - `retention_policy_id`: `$this->retention_policy_id`
  - `retention_until`: `$this->retention_until?->toDateString()`
  - `legal_hold`: `(bool) $this->legal_hold`
  - `legal_hold_reason`: `$this->legal_hold_reason`
  - `is_checked_out`: `$this->isCheckedOut()`
  - `checked_out_by`: `$this->checked_out_by`
  - `checked_out_at`: `$this->checked_out_at?->toIso8601String()`
  - `lock_expires_at`: `$this->lock_expires_at?->toIso8601String()`
  - `checkout_note`: `$this->checkout_note`
  - `tags`: `$this->whenLoaded('tags', fn(): array => $this->tags->map(static fn(DmsTag $tag): array => ['id' => (string) $tag->id, 'name' => $tag->name])->all())`
  - `links`: `$this->whenLoaded('links', fn(): array => $this->links->map(static fn(DmsDocumentLink $link): array => ['id' => (string) $link->id, 'linkable_type' => $link->linkable_type, 'linkable_id' => (string) $link->linkable_id])->all())`
  - `latest_version`: `$this->whenLoaded('latestVersion', fn(): ?DocumentVersionResource => $this->latestVersion !== null ? new DocumentVersionResource($this->latestVersion) : null)`
  - `versions`: `DocumentVersionResource::collection($this->whenLoaded('versions'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Documents\Http\Resources\DocumentVersionResource`**:
    - `id`: `(string) $this->id`
    - `document_id`: `(string) $this->document_id`
    - `version_number`: `(int) $this->version_number`
    - `original_name`: `$this->original_name`
    - `mime_type`: `$this->mime_type`
    - `size`: `(int) $this->size`
    - `sha256`: `$this->sha256`
    - `is_attachment_reference`: `$this->attachment_id !== null`
    - `comment`: `$this->comment`
    - `uploaded_by`: `$this->uploaded_by`
    - `source`: `$this->source ?? 'web'`
    - `is_locked`: `(bool) $this->is_locked`
    - `signature_envelope_id`: `$this->signature_envelope_id`
    - `restored_from_version`: `$this->restored_from_version`
    - `in_vault`: `$this->blob_id !== null`
    - `capture_metadata`: `$this->capture_metadata === null ? null : (object) $this->capture_metadata`
    - `ocr_status`: `$this->whenLoaded('ocrJob', fn(): ?string => $this->ocrJob === null ? null : (string) ($this->ocrJob->status->value ?? $this->ocrJob->status))`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['tags', 'versions']`
- **Service / Action Calls**: `$this->register->find()`, `$this->access->findVisible()`, `$this->library->link()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/contract-register/{kind}/{id}/documents/{documentId}`

- **Route Name**: `contracts.documents.destroy`
- **Action**: `Modules\Contracts\Http\Controllers\ContractDocumentController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts`

#### Parametri di Route e Query String
- **Route Params**: `kind`, `id`, `documentId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, 'Document detached')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->register->find()`, `$this->access->findVisible()`, `$this->library->unlink()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/contract-register/{kind}/{id}/history`

- **Route Name**: `contracts.history`
- **Action**: `Modules\Contracts\Http\Controllers\ContractLifecycleController@history`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts`

#### Parametri di Route e Query String
- **Route Params**: `kind`, `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($changes, 'Contract history')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->register->find()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/contract-register/{kind}/{id}/notice`

- **Route Name**: `contracts.notice`
- **Action**: `Modules\Contracts\Http\Controllers\ContractRegisterController@giveNotice`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts`

#### Parametri di Route e Query String
- **Route Params**: `kind`, `id`
- **Query/Input Estratti**:
  - `notice_given_at`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Contracts\Http\Requests\GiveContractNoticeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `notice_given_at`: `['nullable', 'date', 'before_or_equal:today']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Contracts\Http\Resources\ContractResource`
  - `kind`: `$isCustomer ? ContractKind::Customer->value : ContractKind::Supplier->value`
  - `id`: `(string) $row->id`
  - `contract_number`: `$row->contract_number`
  - `title`: `$row->title`
  - `counterparty_id`: `$read('customer_id', 'supplier_id', 'counterparty_id')`
  - `start_date`: `$this->dateOf($read('start_date', 'starts_at', 'start_date'))`
  - `end_date`: `$this->dateOf($read('end_date', 'ends_at', 'end_date'))`
  - `contract_value`: `$read('annual_value', 'total_committed_amount', 'contract_value')`
  - `currency`: `$isModel ? $isCustomer ? $row->currency : null : $row->currency`
  - `status`: `$row->status`
  - `auto_renew`: `(bool) $row->auto_renew`
  - `notice_period_days`: `$row->notice_period_days === null ? null : (int) $row->notice_period_days`
  - `renewal_term_months`: `$row->renewal_term_months === null ? null : (int) $row->renewal_term_months`
  - `alert_days_before`: `(int) $row->alert_days_before`
  - `notice_deadline`: `$this->dateOf($row->notice_deadline)`
  - `notice_given_at`: `$row->notice_given_at`
  - `lifecycle_status`: `$status?->value`
  - `allowed_transitions`: `array_map(static fn(ContractStatus $next): string => $next->value, $status?->next() ?? [])`
  - `days_to_notice_deadline`: `$noticeDeadline === null || $status?->isInForce() !== true ? null : (int) $today->diffInDays(CarbonImmutable::parse($noticeDeadline)->startOfDay(), false)`
  - `notice_given_late`: `$row->notice_given_at !== null && $noticeDeadline !== null && CarbonImmutable::parse($row->notice_given_at)->toDateString() > CarbonImmutable::parse($noticeDeadline)->toDateString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->register->giveNotice()`, `$this->register->find()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/contract-register/{kind}/{id}/obligations`

- **Route Name**: `contracts.obligations.contract`
- **Action**: `Modules\Contracts\Http\Controllers\ContractObligationController@forContract`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts`

#### Parametri di Route e Query String
- **Route Params**: `kind`, `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Contracts\Http\Resources\ContractObligationResource`
  - `id`: `(string) $this->id`
  - `contract_kind`: `$this->contract_kind`
  - `contract_id`: `(string) $this->contract_id`
  - `type`: `$this->type`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `responsible_party`: `$this->responsible_party`
  - `owner_user_id`: `$this->owner_user_id`
  - `due_date`: `$this->due_date->toDateString()`
  - `amount`: `$this->amount`
  - `currency`: `$this->currency`
  - `status`: `$this->status`
  - `is_overdue`: `$this->isOverdue(app(TenantClock::class)->today())`
  - `remind_days_before`: `(int) $this->remind_days_before`
  - `reminded_at`: `$this->reminded_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `completion_note`: `$this->completion_note`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->register->find()`, `$this->obligations->query()`, `$this->clock->today()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/contract-register/{kind}/{id}/obligations`

- **Route Name**: `contracts.obligations.store`
- **Action**: `Modules\Contracts\Http\Controllers\ContractObligationController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts`

#### Parametri di Route e Query String
- **Route Params**: `kind`, `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Contracts\Http\Requests\SaveContractObligationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `title`: `['required', 'string', 'max:255']`
    - `type`: `['required', Rule::in(ContractObligation::Types)]`
    - `description`: `['nullable', 'string', 'max:5000']`
    - `responsible_party`: `['nullable', Rule::in(['own', 'counterparty'])]`
    - `owner_user_id`: `['nullable', 'uuid', Rule::exists('tenant_user', 'user_id')->where('tenant_id', app(TenantContext::class)->getTenantId())]`
    - `due_date`: `['required', 'date_format:Y-m-d']`
    - `amount`: `['nullable', 'decimal:0,2', 'min:0', 'required_with:currency']`
    - `currency`: `['nullable', 'string', 'size:3', 'required_with:amount']`
    - `remind_days_before`: `['nullable', 'integer', 'min:0', 'max:365']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Contracts\Http\Resources\ContractObligationResource`
  - `id`: `(string) $this->id`
  - `contract_kind`: `$this->contract_kind`
  - `contract_id`: `(string) $this->contract_id`
  - `type`: `$this->type`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `responsible_party`: `$this->responsible_party`
  - `owner_user_id`: `$this->owner_user_id`
  - `due_date`: `$this->due_date->toDateString()`
  - `amount`: `$this->amount`
  - `currency`: `$this->currency`
  - `status`: `$this->status`
  - `is_overdue`: `$this->isOverdue(app(TenantClock::class)->today())`
  - `remind_days_before`: `(int) $this->remind_days_before`
  - `reminded_at`: `$this->reminded_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `completion_note`: `$this->completion_note`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->register->find()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (in_array($contract->getAttribute('status'), ['terminated', 'cancelled'], true))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/contract-register/{kind}/{id}/parties`

- **Route Name**: `contracts.parties.index`
- **Action**: `Modules\Contracts\Http\Controllers\ContractPartyController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts`

#### Parametri di Route e Query String
- **Route Params**: `kind`, `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($parties->map(fn(ContractParty $party): array => $this->present($party))->all(), 'Contract parties')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->register->find()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/contract-register/{kind}/{id}/parties`

- **Route Name**: `contracts.parties.store`
- **Action**: `Modules\Contracts\Http\Controllers\ContractPartyController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts`

#### Parametri di Route e Query String
- **Route Params**: `kind`, `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Contracts\Http\Requests\SaveContractPartyRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `party_type`: `['required', Rule::in(array_keys(ContractParty::Types))]`
    - `party_id`: `[$isExternal ? 'prohibited' : 'required', 'uuid', $this->partyExists($type)]`
    - `name`: `[$isExternal ? 'required' : 'nullable', 'string', 'max:255']`
    - `role`: `['required', Rule::in(ContractParty::Roles)]`
    - `email`: `['nullable', 'email', 'max:255']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **Inline Response**: `successResponse($this->present($party), 'Party linked', Response::HTTP_CREATED)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->register->find()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($duplicate)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/contract-register/{kind}/{id}/parties/{partyId}`

- **Route Name**: `contracts.parties.destroy`
- **Action**: `Modules\Contracts\Http\Controllers\ContractPartyController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts`

#### Parametri di Route e Query String
- **Route Params**: `kind`, `id`, `partyId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, 'Party unlinked')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->register->find()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/contract-register/{kind}/{id}/renew`

- **Route Name**: `contracts.renew`
- **Action**: `Modules\Contracts\Http\Controllers\ContractRegisterController@renew`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts`

#### Parametri di Route e Query String
- **Route Params**: `kind`, `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Contracts\Http\Requests\RenewContractRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `new_end_date`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Contracts\Http\Resources\ContractResource`
  - `kind`: `$isCustomer ? ContractKind::Customer->value : ContractKind::Supplier->value`
  - `id`: `(string) $row->id`
  - `contract_number`: `$row->contract_number`
  - `title`: `$row->title`
  - `counterparty_id`: `$read('customer_id', 'supplier_id', 'counterparty_id')`
  - `start_date`: `$this->dateOf($read('start_date', 'starts_at', 'start_date'))`
  - `end_date`: `$this->dateOf($read('end_date', 'ends_at', 'end_date'))`
  - `contract_value`: `$read('annual_value', 'total_committed_amount', 'contract_value')`
  - `currency`: `$isModel ? $isCustomer ? $row->currency : null : $row->currency`
  - `status`: `$row->status`
  - `auto_renew`: `(bool) $row->auto_renew`
  - `notice_period_days`: `$row->notice_period_days === null ? null : (int) $row->notice_period_days`
  - `renewal_term_months`: `$row->renewal_term_months === null ? null : (int) $row->renewal_term_months`
  - `alert_days_before`: `(int) $row->alert_days_before`
  - `notice_deadline`: `$this->dateOf($row->notice_deadline)`
  - `notice_given_at`: `$row->notice_given_at`
  - `lifecycle_status`: `$status?->value`
  - `allowed_transitions`: `array_map(static fn(ContractStatus $next): string => $next->value, $status?->next() ?? [])`
  - `days_to_notice_deadline`: `$noticeDeadline === null || $status?->isInForce() !== true ? null : (int) $today->diffInDays(CarbonImmutable::parse($noticeDeadline)->startOfDay(), false)`
  - `notice_given_late`: `$row->notice_given_at !== null && $noticeDeadline !== null && CarbonImmutable::parse($row->notice_given_at)->toDateString() > CarbonImmutable::parse($noticeDeadline)->toDateString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->register->renew()`, `$this->register->find()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/contract-register/{kind}/{id}/terms`

- **Route Name**: `contracts.terms`
- **Action**: `Modules\Contracts\Http\Controllers\ContractRegisterController@updateTerms`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts`

#### Parametri di Route e Query String
- **Route Params**: `kind`, `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Contracts\Http\Requests\UpdateContractTermsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `auto_renew`: `['sometimes', 'boolean']`
    - `notice_period_days`: `['sometimes', 'nullable', 'integer', 'min:0', 'max:3650']`
    - `renewal_term_months`: `['sometimes', 'nullable', 'integer', 'min:1', 'max:600']`
    - `alert_days_before`: `['sometimes', 'integer', 'min:0', 'max:3650']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Contracts\Http\Resources\ContractResource`
  - `kind`: `$isCustomer ? ContractKind::Customer->value : ContractKind::Supplier->value`
  - `id`: `(string) $row->id`
  - `contract_number`: `$row->contract_number`
  - `title`: `$row->title`
  - `counterparty_id`: `$read('customer_id', 'supplier_id', 'counterparty_id')`
  - `start_date`: `$this->dateOf($read('start_date', 'starts_at', 'start_date'))`
  - `end_date`: `$this->dateOf($read('end_date', 'ends_at', 'end_date'))`
  - `contract_value`: `$read('annual_value', 'total_committed_amount', 'contract_value')`
  - `currency`: `$isModel ? $isCustomer ? $row->currency : null : $row->currency`
  - `status`: `$row->status`
  - `auto_renew`: `(bool) $row->auto_renew`
  - `notice_period_days`: `$row->notice_period_days === null ? null : (int) $row->notice_period_days`
  - `renewal_term_months`: `$row->renewal_term_months === null ? null : (int) $row->renewal_term_months`
  - `alert_days_before`: `(int) $row->alert_days_before`
  - `notice_deadline`: `$this->dateOf($row->notice_deadline)`
  - `notice_given_at`: `$row->notice_given_at`
  - `lifecycle_status`: `$status?->value`
  - `allowed_transitions`: `array_map(static fn(ContractStatus $next): string => $next->value, $status?->next() ?? [])`
  - `days_to_notice_deadline`: `$noticeDeadline === null || $status?->isInForce() !== true ? null : (int) $today->diffInDays(CarbonImmutable::parse($noticeDeadline)->startOfDay(), false)`
  - `notice_given_late`: `$row->notice_given_at !== null && $noticeDeadline !== null && CarbonImmutable::parse($row->notice_given_at)->toDateString() > CarbonImmutable::parse($noticeDeadline)->toDateString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->register->updateTerms()`, `$this->register->find()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/contract-register/{kind}/{id}/transition`

- **Route Name**: `contracts.transition`
- **Action**: `Modules\Contracts\Http\Controllers\ContractLifecycleController@transition`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:contracts`

#### Parametri di Route e Query String
- **Route Params**: `kind`, `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Contracts\Http\Requests\TransitionContractRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `status`: `['required', Rule::enum(ContractStatus::class)]`
    - `reason`: `[Rule::requiredIf(fn(): bool => $this->input('status') === ContractStatus::Terminated->value), 'nullable', 'string', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Contracts\Http\Resources\ContractResource`
  - `kind`: `$isCustomer ? ContractKind::Customer->value : ContractKind::Supplier->value`
  - `id`: `(string) $row->id`
  - `contract_number`: `$row->contract_number`
  - `title`: `$row->title`
  - `counterparty_id`: `$read('customer_id', 'supplier_id', 'counterparty_id')`
  - `start_date`: `$this->dateOf($read('start_date', 'starts_at', 'start_date'))`
  - `end_date`: `$this->dateOf($read('end_date', 'ends_at', 'end_date'))`
  - `contract_value`: `$read('annual_value', 'total_committed_amount', 'contract_value')`
  - `currency`: `$isModel ? $isCustomer ? $row->currency : null : $row->currency`
  - `status`: `$row->status`
  - `auto_renew`: `(bool) $row->auto_renew`
  - `notice_period_days`: `$row->notice_period_days === null ? null : (int) $row->notice_period_days`
  - `renewal_term_months`: `$row->renewal_term_months === null ? null : (int) $row->renewal_term_months`
  - `alert_days_before`: `(int) $row->alert_days_before`
  - `notice_deadline`: `$this->dateOf($row->notice_deadline)`
  - `notice_given_at`: `$row->notice_given_at`
  - `lifecycle_status`: `$status?->value`
  - `allowed_transitions`: `array_map(static fn(ContractStatus $next): string => $next->value, $status?->next() ?? [])`
  - `days_to_notice_deadline`: `$noticeDeadline === null || $status?->isInForce() !== true ? null : (int) $today->diffInDays(CarbonImmutable::parse($noticeDeadline)->startOfDay(), false)`
  - `notice_given_late`: `$row->notice_given_at !== null && $noticeDeadline !== null && CarbonImmutable::parse($row->notice_given_at)->toDateString() > CarbonImmutable::parse($noticeDeadline)->toDateString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->register->find()`, `$this->lifecycle->transition()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($target === ContractStatus::Terminated)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/public/contract-signing/{token}`

- **Route Name**: `api.v1.public.contract-signing.show`
- **Action**: `Modules\Contracts\Http\Controllers\PublicSigningController@show`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:30,1`

#### Parametri di Route e Query String
- **Route Params**: `token`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **Inline Response**: `response()->json(['data' => $this->signing->view($token)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->signing->view()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/public/contract-signing/{token}/decline`

- **Route Name**: `api.v1.public.contract-signing.decline`
- **Action**: `Modules\Contracts\Http\Controllers\PublicSigningController@decline`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:30,1`

#### Parametri di Route e Query String
- **Route Params**: `token`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Contracts\Http\Requests\PublicDeclineSigningRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['required', 'string', 'max:500']`

#### Response Schema (Status: 200, 404, 422)
- **Inline Response**: `response()->json(['data' => $this->signing->view($token)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->signing->decline()`, `$this->signing->view()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/public/contract-signing/{token}/sign`

- **Route Name**: `api.v1.public.contract-signing.sign`
- **Action**: `Modules\Contracts\Http\Controllers\PublicSigningController@sign`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:30,1`

#### Parametri di Route e Query String
- **Route Params**: `token`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **Inline Response**: `response()->json(['data' => $this->signing->view($token)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->signing->sign()`, `$this->signing->view()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

