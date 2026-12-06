# Modulo: QUALITY

Totale endpoint: **80**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/quality/analyses/{analysisId}` | `api.v1.quality.analyses.show` | `Modules\Quality\Http\Controllers\RcaController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `PUT` | `/api/v1/quality/analyses/{analysisId}` | `api.v1.quality.analyses.update` | `Modules\Quality\Http\Controllers\RcaController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `DELETE` | `/api/v1/quality/analyses/{analysisId}` | `api.v1.quality.analyses.destroy` | `Modules\Quality\Http\Controllers\RcaController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `POST` | `/api/v1/quality/analyses/{analysisId}/conclude` | `api.v1.quality.analyses.conclude` | `Modules\Quality\Http\Controllers\RcaController@conclude` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `GET|HEAD` | `/api/v1/quality/area10/dashboard` | `api.v1.quality.area10.dashboard` | `Modules\Quality\Http\Controllers\Area10DashboardController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `GET|HEAD` | `/api/v1/quality/audits` | `api.v1.quality.audits.index` | `Modules\Quality\Http\Controllers\AuditController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `POST` | `/api/v1/quality/audits` | `api.v1.quality.audits.store` | `Modules\Quality\Http\Controllers\AuditController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `GET|HEAD` | `/api/v1/quality/audits/{id}` | `api.v1.quality.audits.show` | `Modules\Quality\Http\Controllers\AuditController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `PUT` | `/api/v1/quality/audits/{id}` | `api.v1.quality.audits.update` | `Modules\Quality\Http\Controllers\AuditController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `POST` | `/api/v1/quality/audits/{id}/cancel` | `api.v1.quality.audits.cancel` | `Modules\Quality\Http\Controllers\AuditController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `PUT` | `/api/v1/quality/audits/{id}/checklist/{itemId}` | `api.v1.quality.audits.checklist.result` | `Modules\Quality\Http\Controllers\AuditController@recordResult` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `POST` | `/api/v1/quality/audits/{id}/complete` | `api.v1.quality.audits.complete` | `Modules\Quality\Http\Controllers\AuditController@complete` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `POST` | `/api/v1/quality/audits/{id}/findings` | `api.v1.quality.audits.findings.store` | `Modules\Quality\Http\Controllers\AuditController@storeFinding` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `POST` | `/api/v1/quality/audits/{id}/start` | `api.v1.quality.audits.start` | `Modules\Quality\Http\Controllers\AuditController@start` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `GET|HEAD` | `/api/v1/quality/calibrations/{id}/impact` | `api.v1.quality.calibrations.impact` | `Modules\Quality\Http\Controllers\InstrumentController@impact` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `GET|HEAD` | `/api/v1/quality/capa-actions` | `api.v1.quality.capa.index` | `Modules\Quality\Http\Controllers\CapaController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `POST` | `/api/v1/quality/capa-actions` | `api.v1.quality.capa.store` | `Modules\Quality\Http\Controllers\CapaController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `GET|HEAD` | `/api/v1/quality/capa-actions/{id}` | `api.v1.quality.capa.show` | `Modules\Quality\Http\Controllers\CapaController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `PUT` | `/api/v1/quality/capa-actions/{id}` | `api.v1.quality.capa.update` | `Modules\Quality\Http\Controllers\CapaController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `POST` | `/api/v1/quality/capa-actions/{id}/cancel` | `api.v1.quality.capa.cancel` | `Modules\Quality\Http\Controllers\CapaController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `POST` | `/api/v1/quality/capa-actions/{id}/complete` | `api.v1.quality.capa.complete` | `Modules\Quality\Http\Controllers\CapaController@complete` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `POST` | `/api/v1/quality/capa-actions/{id}/evidence` | `api.v1.quality.evidence.store-capa` | `Modules\Quality\Http\Controllers\EvidenceController@storeForCapa` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `POST` | `/api/v1/quality/capa-actions/{id}/schedule-verification` | `api.v1.quality.capa.schedule-verification` | `Modules\Quality\Http\Controllers\CapaController@scheduleVerification` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `POST` | `/api/v1/quality/capa-actions/{id}/start` | `api.v1.quality.capa.start` | `Modules\Quality\Http\Controllers\CapaController@start` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `POST` | `/api/v1/quality/capa-actions/{id}/verify-effectiveness` | `api.v1.quality.capa.verify-effectiveness` | `Modules\Quality\Http\Controllers\CapaController@verifyEffectiveness` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `GET|HEAD` | `/api/v1/quality/complaints` | `api.v1.quality.complaints.index` | `Modules\Quality\Http\Controllers\ComplaintController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `POST` | `/api/v1/quality/complaints` | `api.v1.quality.complaints.store` | `Modules\Quality\Http\Controllers\ComplaintController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `GET|HEAD` | `/api/v1/quality/complaints/{id}` | `api.v1.quality.complaints.show` | `Modules\Quality\Http\Controllers\ComplaintController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `PUT` | `/api/v1/quality/complaints/{id}` | `api.v1.quality.complaints.update` | `Modules\Quality\Http\Controllers\ComplaintController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `POST` | `/api/v1/quality/complaints/{id}/close` | `api.v1.quality.complaints.close` | `Modules\Quality\Http\Controllers\ComplaintController@close` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `POST` | `/api/v1/quality/complaints/{id}/investigate` | `api.v1.quality.complaints.investigate` | `Modules\Quality\Http\Controllers\ComplaintController@investigate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `POST` | `/api/v1/quality/complaints/{id}/link` | `api.v1.quality.complaints.link` | `Modules\Quality\Http\Controllers\ComplaintController@link` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `POST` | `/api/v1/quality/complaints/{id}/raise-nonconformity` | `api.v1.quality.complaints.raise-nonconformity` | `Modules\Quality\Http\Controllers\ComplaintController@raiseNonconformity` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `POST` | `/api/v1/quality/complaints/{id}/reject` | `api.v1.quality.complaints.reject` | `Modules\Quality\Http\Controllers\ComplaintController@reject` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `POST` | `/api/v1/quality/complaints/{id}/reply` | `api.v1.quality.complaints.reply` | `Modules\Quality\Http\Controllers\ComplaintController@reply` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `POST` | `/api/v1/quality/complaints/{id}/root-cause` | `api.v1.quality.complaints.root-cause` | `Modules\Quality\Http\Controllers\ComplaintController@rootCause` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `PUT` | `/api/v1/quality/evidence/{evidenceId}` | `api.v1.quality.evidence.update` | `Modules\Quality\Http\Controllers\EvidenceController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `DELETE` | `/api/v1/quality/evidence/{evidenceId}` | `api.v1.quality.evidence.destroy` | `Modules\Quality\Http\Controllers\EvidenceController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `GET|HEAD` | `/api/v1/quality/evidence/{evidenceId}/file` | `api.v1.quality.evidence.file` | `Modules\Quality\Http\Controllers\EvidenceController@file` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `GET|HEAD` | `/api/v1/quality/instruments` | `api.v1.quality.instruments.index` | `Modules\Quality\Http\Controllers\InstrumentController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `POST` | `/api/v1/quality/instruments` | `api.v1.quality.instruments.store` | `Modules\Quality\Http\Controllers\InstrumentController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `GET|HEAD` | `/api/v1/quality/instruments/{id}` | `api.v1.quality.instruments.show` | `Modules\Quality\Http\Controllers\InstrumentController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `PUT` | `/api/v1/quality/instruments/{id}` | `api.v1.quality.instruments.update` | `Modules\Quality\Http\Controllers\InstrumentController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `GET|HEAD` | `/api/v1/quality/instruments/{id}/calibrations` | `api.v1.quality.instruments.calibrations.index` | `Modules\Quality\Http\Controllers\InstrumentController@calibrations` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `POST` | `/api/v1/quality/instruments/{id}/calibrations` | `api.v1.quality.instruments.calibrations.store` | `Modules\Quality\Http\Controllers\InstrumentController@storeCalibration` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `POST` | `/api/v1/quality/instruments/{id}/retire` | `api.v1.quality.instruments.retire` | `Modules\Quality\Http\Controllers\InstrumentController@retire` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `GET|HEAD` | `/api/v1/quality/kpis` | `api.v1.quality.kpis` | `Modules\Quality\Http\Controllers\KpiController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `GET|HEAD` | `/api/v1/quality/nonconformities` | `api.v1.quality.nonconformities.index` | `Modules\Quality\Http\Controllers\NonconformityController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `POST` | `/api/v1/quality/nonconformities` | `api.v1.quality.nonconformities.store` | `Modules\Quality\Http\Controllers\NonconformityController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `GET|HEAD` | `/api/v1/quality/nonconformities/{id}` | `api.v1.quality.nonconformities.show` | `Modules\Quality\Http\Controllers\NonconformityController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `PUT` | `/api/v1/quality/nonconformities/{id}` | `api.v1.quality.nonconformities.update` | `Modules\Quality\Http\Controllers\NonconformityController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `GET|HEAD` | `/api/v1/quality/nonconformities/{id}/analyses` | `api.v1.quality.analyses.index` | `Modules\Quality\Http\Controllers\RcaController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `POST` | `/api/v1/quality/nonconformities/{id}/analyses` | `api.v1.quality.analyses.store` | `Modules\Quality\Http\Controllers\RcaController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `POST` | `/api/v1/quality/nonconformities/{id}/cancel` | `api.v1.quality.nonconformities.cancel` | `Modules\Quality\Http\Controllers\NonconformityController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `POST` | `/api/v1/quality/nonconformities/{id}/close` | `api.v1.quality.nonconformities.close` | `Modules\Quality\Http\Controllers\NonconformityController@close` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `POST` | `/api/v1/quality/nonconformities/{id}/complete-containment` | `api.v1.quality.nonconformities.complete-containment` | `Modules\Quality\Http\Controllers\NonconformityController@completeContainment` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `GET|HEAD` | `/api/v1/quality/nonconformities/{id}/evidence` | `api.v1.quality.evidence.index` | `Modules\Quality\Http\Controllers\EvidenceController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `POST` | `/api/v1/quality/nonconformities/{id}/evidence` | `api.v1.quality.evidence.store` | `Modules\Quality\Http\Controllers\EvidenceController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `POST` | `/api/v1/quality/nonconformities/{id}/investigate` | `api.v1.quality.nonconformities.investigate` | `Modules\Quality\Http\Controllers\NonconformityController@investigate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `GET|HEAD` | `/api/v1/quality/nonconformities/{id}/report` | `api.v1.quality.nonconformities.report` | `Modules\Quality\Http\Controllers\NonconformityController@report` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `GET|HEAD` | `/api/v1/quality/nonconformities/{id}/timeline` | `api.v1.quality.nonconformities.timeline` | `Modules\Quality\Http\Controllers\NonconformityController@timeline` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `POST` | `/api/v1/quality/nonconformities/{id}/transition` | `api.v1.quality.nonconformities.transition` | `Modules\Quality\Http\Controllers\NonconformityController@transition` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `GET|HEAD` | `/api/v1/quality/procedures` | `api.v1.quality.procedures.index` | `Modules\Quality\Http\Controllers\ProcedureController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `POST` | `/api/v1/quality/procedures` | `api.v1.quality.procedures.store` | `Modules\Quality\Http\Controllers\ProcedureController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `GET|HEAD` | `/api/v1/quality/procedures/{id}` | `api.v1.quality.procedures.show` | `Modules\Quality\Http\Controllers\ProcedureController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `PUT` | `/api/v1/quality/procedures/{id}` | `api.v1.quality.procedures.update` | `Modules\Quality\Http\Controllers\ProcedureController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `POST` | `/api/v1/quality/procedures/{id}/approve` | `api.v1.quality.procedures.approve` | `Modules\Quality\Http\Controllers\ProcedureController@approve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `POST` | `/api/v1/quality/procedures/{id}/obsolete` | `api.v1.quality.procedures.obsolete` | `Modules\Quality\Http\Controllers\ProcedureController@obsolete` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `POST` | `/api/v1/quality/procedures/{id}/reject` | `api.v1.quality.procedures.reject` | `Modules\Quality\Http\Controllers\ProcedureController@reject` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `POST` | `/api/v1/quality/procedures/{id}/revise` | `api.v1.quality.procedures.revise` | `Modules\Quality\Http\Controllers\ProcedureController@revise` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `POST` | `/api/v1/quality/procedures/{id}/submit` | `api.v1.quality.procedures.submit` | `Modules\Quality\Http\Controllers\ProcedureController@submit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `GET|HEAD` | `/api/v1/quality/spc/characteristics` | `api.v1.quality.spc.characteristics.index` | `Modules\Quality\Http\Controllers\SpcController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `POST` | `/api/v1/quality/spc/characteristics` | `api.v1.quality.spc.characteristics.store` | `Modules\Quality\Http\Controllers\SpcController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `GET|HEAD` | `/api/v1/quality/spc/characteristics/{id}` | `api.v1.quality.spc.characteristics.show` | `Modules\Quality\Http\Controllers\SpcController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `PUT` | `/api/v1/quality/spc/characteristics/{id}` | `api.v1.quality.spc.characteristics.update` | `Modules\Quality\Http\Controllers\SpcController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `DELETE` | `/api/v1/quality/spc/characteristics/{id}` | `api.v1.quality.spc.characteristics.destroy` | `Modules\Quality\Http\Controllers\SpcController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `GET|HEAD` | `/api/v1/quality/spc/characteristics/{id}/chart` | `api.v1.quality.spc.characteristics.chart` | `Modules\Quality\Http\Controllers\SpcController@chart` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `GET|HEAD` | `/api/v1/quality/spc/characteristics/{id}/samples` | `api.v1.quality.spc.samples.index` | `Modules\Quality\Http\Controllers\SpcController@samples` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `POST` | `/api/v1/quality/spc/characteristics/{id}/samples` | `api.v1.quality.spc.samples.store` | `Modules\Quality\Http\Controllers\SpcController@storeSample` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `DELETE` | `/api/v1/quality/spc/samples/{id}` | `api.v1.quality.spc.samples.destroy` | `Modules\Quality\Http\Controllers\SpcController@destroySample` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/quality/analyses/{analysisId}`

- **Route Name**: `api.v1.quality.analyses.show`
- **Action**: `Modules\Quality\Http\Controllers\RcaController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: `analysisId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Quality\Http\Resources\RcaAnalysisResource`
  - `id`: `$this->id`
  - `nonconformity_id`: `$this->nonconformity_id`
  - `method`: `$this->method`
  - `problem_statement`: `$this->problem_statement`
  - `root_cause`: `$this->root_cause`
  - `verification_notes`: `$this->verification_notes`
  - `content`: `$this->content`
  - `status`: `$this->status`
  - `created_by`: `$this->created_by`
  - `concluded_at`: `$this->concluded_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $analysis`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/quality/analyses/{analysisId}`

- **Route Name**: `api.v1.quality.analyses.update`
- **Action**: `Modules\Quality\Http\Controllers\RcaController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: `analysisId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Quality\Http\Requests\RcaAnalysisRequest`
  - **Regole**:
    - `__raw__`: `$base = ['problem_statement' => ['required', 'string', 'max:1000'], 'root_cause' => ['nullable', 'string', 'max:4000'], 'verification_notes' => ['nullable', 'string', 'max:4000']];
if ($this->isMethod('PUT')) {
    $analysis = QmsRcaAnalysis::query()->find((string) $this->route('analysisId'));
    $method = $analysis->method ?? '';
    return array_map(static fn(array $rule): array => ['sometimes', ...$rule], $base) + array_map(static fn(array $rule): array => $rule[0] === 'required' ? ['sometimes', ...array_slice($rule, 1)] : $rule, RcaContent::rules($method));
}
$method = (string) $this->input('method');
return ['method' => ['required', Rule::in(QmsRcaAnalysis::Methods)]] + $base + RcaContent::rules($method);`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Quality\Http\Resources\RcaAnalysisResource`
  - `id`: `$this->id`
  - `nonconformity_id`: `$this->nonconformity_id`
  - `method`: `$this->method`
  - `problem_statement`: `$this->problem_statement`
  - `root_cause`: `$this->root_cause`
  - `verification_notes`: `$this->verification_notes`
  - `content`: `$this->content`
  - `status`: `$this->status`
  - `created_by`: `$this->created_by`
  - `concluded_at`: `$this->concluded_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $analysis`
- **Service / Action Calls**: `$this->analyses->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/quality/analyses/{analysisId}`

- **Route Name**: `api.v1.quality.analyses.destroy`
- **Action**: `Modules\Quality\Http\Controllers\RcaController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: `analysisId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $analysis`
- **Service / Action Calls**: `$this->analyses->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `POST /api/v1/quality/analyses/{analysisId}/conclude`

- **Route Name**: `api.v1.quality.analyses.conclude`
- **Action**: `Modules\Quality\Http\Controllers\RcaController@conclude`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: `analysisId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Quality\Http\Requests\RcaConcludeRequest`
  - **Regole**:
    - `root_cause`: `['nullable', 'string', 'max:4000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Quality\Http\Resources\RcaAnalysisResource`
  - `id`: `$this->id`
  - `nonconformity_id`: `$this->nonconformity_id`
  - `method`: `$this->method`
  - `problem_statement`: `$this->problem_statement`
  - `root_cause`: `$this->root_cause`
  - `verification_notes`: `$this->verification_notes`
  - `content`: `$this->content`
  - `status`: `$this->status`
  - `created_by`: `$this->created_by`
  - `concluded_at`: `$this->concluded_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $analysis`
- **Service / Action Calls**: `$this->analyses->conclude()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/quality/area10/dashboard`

- **Route Name**: `api.v1.quality.area10.dashboard`
- **Action**: `Modules\Quality\Http\Controllers\Area10DashboardController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $this->dashboard->summary($this->tenantId())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', QmsNonconformity::class`
- **Service / Action Calls**: `$this->dashboard->summary()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/quality/audits`

- **Route Name**: `api.v1.quality.audits.index`
- **Action**: `Modules\Quality\Http\Controllers\AuditController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `status`
  - `audit_type`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Quality\Http\Resources\AuditResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `title`: `$this->title`
  - `scope`: `$this->scope`
  - `audit_type`: `$this->audit_type`
  - `planned_date`: `$this->planned_date->toDateString()`
  - `performed_date`: `$this->performed_date?->toDateString()`
  - `lead_auditor_id`: `$this->lead_auditor_id`
  - `auditee`: `$this->auditee`
  - `status`: `$this->status`
  - `summary`: `$this->summary`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - `checklist`: `ChecklistItemResource::collection($this->whenLoaded('checklistItems'))`
  - `findings`: `FindingResource::collection($this->whenLoaded('findings'))`
  - **Nested Resource `Modules\Quality\Http\Resources\ChecklistItemResource`**:
    - `id`: `$this->id`
    - `audit_id`: `$this->audit_id`
    - `position`: `$this->position`
    - `clause`: `$this->clause`
    - `requirement`: `$this->requirement`
    - `result`: `$this->result`
    - `notes`: `$this->notes`
  - **Nested Resource `Modules\Quality\Http\Resources\FindingResource`**:
    - `id`: `$this->id`
    - `audit_id`: `$this->audit_id`
    - `checklist_item_id`: `$this->checklist_item_id`
    - `number`: `$this->number`
    - `classification`: `$this->classification`
    - `description`: `$this->description`
    - `nonconformity_id`: `$this->nonconformity_id`
    - `status`: `$this->status`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', QmsAudit::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/quality/audits`

- **Route Name**: `api.v1.quality.audits.store`
- **Action**: `Modules\Quality\Http\Controllers\AuditController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `title`: `['required', 'string', 'max:190']`
  - `scope`: `['nullable', 'string', 'max:4000']`
  - `audit_type`: `['nullable', Rule::in(QmsAudit::Types)]`
  - `planned_date`: `['required', 'date']`
  - `lead_auditor_id`: `['nullable', 'uuid', Rule::exists('tenant_user', 'user_id')->where('tenant_id', $this->tenantId())]`
  - `auditee`: `['nullable', 'string', 'max:190']`
  - `checklist`: `['nullable', 'array', 'max:500']`
  - `checklist.*.clause`: `['nullable', 'string', 'max:60']`
  - `checklist.*.requirement`: `['required', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Quality\Http\Resources\AuditResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `title`: `$this->title`
  - `scope`: `$this->scope`
  - `audit_type`: `$this->audit_type`
  - `planned_date`: `$this->planned_date->toDateString()`
  - `performed_date`: `$this->performed_date?->toDateString()`
  - `lead_auditor_id`: `$this->lead_auditor_id`
  - `auditee`: `$this->auditee`
  - `status`: `$this->status`
  - `summary`: `$this->summary`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - `checklist`: `ChecklistItemResource::collection($this->whenLoaded('checklistItems'))`
  - `findings`: `FindingResource::collection($this->whenLoaded('findings'))`
  - **Nested Resource `Modules\Quality\Http\Resources\ChecklistItemResource`**:
    - `id`: `$this->id`
    - `audit_id`: `$this->audit_id`
    - `position`: `$this->position`
    - `clause`: `$this->clause`
    - `requirement`: `$this->requirement`
    - `result`: `$this->result`
    - `notes`: `$this->notes`
  - **Nested Resource `Modules\Quality\Http\Resources\FindingResource`**:
    - `id`: `$this->id`
    - `audit_id`: `$this->audit_id`
    - `checklist_item_id`: `$this->checklist_item_id`
    - `number`: `$this->number`
    - `classification`: `$this->classification`
    - `description`: `$this->description`
    - `nonconformity_id`: `$this->nonconformity_id`
    - `status`: `$this->status`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', QmsAudit::class`
- **Eager Loading (`with`/`load`)**: `['checklistItems', 'findings']`
- **Service / Action Calls**: `$this->audits->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/quality/audits/{id}`

- **Route Name**: `api.v1.quality.audits.show`
- **Action**: `Modules\Quality\Http\Controllers\AuditController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Quality\Http\Resources\AuditResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `title`: `$this->title`
  - `scope`: `$this->scope`
  - `audit_type`: `$this->audit_type`
  - `planned_date`: `$this->planned_date->toDateString()`
  - `performed_date`: `$this->performed_date?->toDateString()`
  - `lead_auditor_id`: `$this->lead_auditor_id`
  - `auditee`: `$this->auditee`
  - `status`: `$this->status`
  - `summary`: `$this->summary`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - `checklist`: `ChecklistItemResource::collection($this->whenLoaded('checklistItems'))`
  - `findings`: `FindingResource::collection($this->whenLoaded('findings'))`
  - **Nested Resource `Modules\Quality\Http\Resources\ChecklistItemResource`**:
    - `id`: `$this->id`
    - `audit_id`: `$this->audit_id`
    - `position`: `$this->position`
    - `clause`: `$this->clause`
    - `requirement`: `$this->requirement`
    - `result`: `$this->result`
    - `notes`: `$this->notes`
  - **Nested Resource `Modules\Quality\Http\Resources\FindingResource`**:
    - `id`: `$this->id`
    - `audit_id`: `$this->audit_id`
    - `checklist_item_id`: `$this->checklist_item_id`
    - `number`: `$this->number`
    - `classification`: `$this->classification`
    - `description`: `$this->description`
    - `nonconformity_id`: `$this->nonconformity_id`
    - `status`: `$this->status`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $audit`
- **Eager Loading (`with`/`load`)**: `['checklistItems', 'findings']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/quality/audits/{id}`

- **Route Name**: `api.v1.quality.audits.update`
- **Action**: `Modules\Quality\Http\Controllers\AuditController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `title`: `['sometimes', 'string', 'max:190']`
  - `scope`: `['sometimes', 'nullable', 'string', 'max:4000']`
  - `audit_type`: `['sometimes', Rule::in(QmsAudit::Types)]`
  - `planned_date`: `['sometimes', 'date']`
  - `lead_auditor_id`: `['sometimes', 'nullable', 'uuid', Rule::exists('tenant_user', 'user_id')->where('tenant_id', $this->tenantId())]`
  - `auditee`: `['sometimes', 'nullable', 'string', 'max:190']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Quality\Http\Resources\AuditResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `title`: `$this->title`
  - `scope`: `$this->scope`
  - `audit_type`: `$this->audit_type`
  - `planned_date`: `$this->planned_date->toDateString()`
  - `performed_date`: `$this->performed_date?->toDateString()`
  - `lead_auditor_id`: `$this->lead_auditor_id`
  - `auditee`: `$this->auditee`
  - `status`: `$this->status`
  - `summary`: `$this->summary`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - `checklist`: `ChecklistItemResource::collection($this->whenLoaded('checklistItems'))`
  - `findings`: `FindingResource::collection($this->whenLoaded('findings'))`
  - **Nested Resource `Modules\Quality\Http\Resources\ChecklistItemResource`**:
    - `id`: `$this->id`
    - `audit_id`: `$this->audit_id`
    - `position`: `$this->position`
    - `clause`: `$this->clause`
    - `requirement`: `$this->requirement`
    - `result`: `$this->result`
    - `notes`: `$this->notes`
  - **Nested Resource `Modules\Quality\Http\Resources\FindingResource`**:
    - `id`: `$this->id`
    - `audit_id`: `$this->audit_id`
    - `checklist_item_id`: `$this->checklist_item_id`
    - `number`: `$this->number`
    - `classification`: `$this->classification`
    - `description`: `$this->description`
    - `nonconformity_id`: `$this->nonconformity_id`
    - `status`: `$this->status`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $audit`
- **Service / Action Calls**: `$this->audits->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/quality/audits/{id}/cancel`

- **Route Name**: `api.v1.quality.audits.cancel`
- **Action**: `Modules\Quality\Http\Controllers\AuditController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Quality\Http\Resources\AuditResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `title`: `$this->title`
  - `scope`: `$this->scope`
  - `audit_type`: `$this->audit_type`
  - `planned_date`: `$this->planned_date->toDateString()`
  - `performed_date`: `$this->performed_date?->toDateString()`
  - `lead_auditor_id`: `$this->lead_auditor_id`
  - `auditee`: `$this->auditee`
  - `status`: `$this->status`
  - `summary`: `$this->summary`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - `checklist`: `ChecklistItemResource::collection($this->whenLoaded('checklistItems'))`
  - `findings`: `FindingResource::collection($this->whenLoaded('findings'))`
  - **Nested Resource `Modules\Quality\Http\Resources\ChecklistItemResource`**:
    - `id`: `$this->id`
    - `audit_id`: `$this->audit_id`
    - `position`: `$this->position`
    - `clause`: `$this->clause`
    - `requirement`: `$this->requirement`
    - `result`: `$this->result`
    - `notes`: `$this->notes`
  - **Nested Resource `Modules\Quality\Http\Resources\FindingResource`**:
    - `id`: `$this->id`
    - `audit_id`: `$this->audit_id`
    - `checklist_item_id`: `$this->checklist_item_id`
    - `number`: `$this->number`
    - `classification`: `$this->classification`
    - `description`: `$this->description`
    - `nonconformity_id`: `$this->nonconformity_id`
    - `status`: `$this->status`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $audit`
- **Service / Action Calls**: `$this->audits->cancel()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/quality/audits/{id}/checklist/{itemId}`

- **Route Name**: `api.v1.quality.audits.checklist.result`
- **Action**: `Modules\Quality\Http\Controllers\AuditController@recordResult`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: `id`, `itemId`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `result`: `['required', Rule::in(QmsAuditChecklistItem::Results)]`
  - `notes`: `['nullable', 'string', 'max:4000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Quality\Http\Resources\ChecklistItemResource`
  - `id`: `$this->id`
  - `audit_id`: `$this->audit_id`
  - `position`: `$this->position`
  - `clause`: `$this->clause`
  - `requirement`: `$this->requirement`
  - `result`: `$this->result`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $audit`
- **Service / Action Calls**: `$this->audits->recordResult()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/quality/audits/{id}/complete`

- **Route Name**: `api.v1.quality.audits.complete`
- **Action**: `Modules\Quality\Http\Controllers\AuditController@complete`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `summary`: `['nullable', 'string', 'max:4000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Quality\Http\Resources\AuditResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `title`: `$this->title`
  - `scope`: `$this->scope`
  - `audit_type`: `$this->audit_type`
  - `planned_date`: `$this->planned_date->toDateString()`
  - `performed_date`: `$this->performed_date?->toDateString()`
  - `lead_auditor_id`: `$this->lead_auditor_id`
  - `auditee`: `$this->auditee`
  - `status`: `$this->status`
  - `summary`: `$this->summary`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - `checklist`: `ChecklistItemResource::collection($this->whenLoaded('checklistItems'))`
  - `findings`: `FindingResource::collection($this->whenLoaded('findings'))`
  - **Nested Resource `Modules\Quality\Http\Resources\ChecklistItemResource`**:
    - `id`: `$this->id`
    - `audit_id`: `$this->audit_id`
    - `position`: `$this->position`
    - `clause`: `$this->clause`
    - `requirement`: `$this->requirement`
    - `result`: `$this->result`
    - `notes`: `$this->notes`
  - **Nested Resource `Modules\Quality\Http\Resources\FindingResource`**:
    - `id`: `$this->id`
    - `audit_id`: `$this->audit_id`
    - `checklist_item_id`: `$this->checklist_item_id`
    - `number`: `$this->number`
    - `classification`: `$this->classification`
    - `description`: `$this->description`
    - `nonconformity_id`: `$this->nonconformity_id`
    - `status`: `$this->status`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $audit`
- **Service / Action Calls**: `$this->audits->complete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/quality/audits/{id}/findings`

- **Route Name**: `api.v1.quality.audits.findings.store`
- **Action**: `Modules\Quality\Http\Controllers\AuditController@storeFinding`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `classification`: `['required', Rule::in(QmsAuditFinding::Classifications)]`
  - `description`: `['required', 'string', 'max:4000']`
  - `checklist_item_id`: `['nullable', 'uuid']`
  - `owner_id`: `['nullable', 'uuid', Rule::exists('tenant_user', 'user_id')->where('tenant_id', $this->tenantId())]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Quality\Http\Resources\FindingResource`
  - `id`: `$this->id`
  - `audit_id`: `$this->audit_id`
  - `checklist_item_id`: `$this->checklist_item_id`
  - `number`: `$this->number`
  - `classification`: `$this->classification`
  - `description`: `$this->description`
  - `nonconformity_id`: `$this->nonconformity_id`
  - `status`: `$this->status`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $audit`
- **Service / Action Calls**: `$this->audits->addFinding()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/quality/audits/{id}/start`

- **Route Name**: `api.v1.quality.audits.start`
- **Action**: `Modules\Quality\Http\Controllers\AuditController@start`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Quality\Http\Resources\AuditResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `title`: `$this->title`
  - `scope`: `$this->scope`
  - `audit_type`: `$this->audit_type`
  - `planned_date`: `$this->planned_date->toDateString()`
  - `performed_date`: `$this->performed_date?->toDateString()`
  - `lead_auditor_id`: `$this->lead_auditor_id`
  - `auditee`: `$this->auditee`
  - `status`: `$this->status`
  - `summary`: `$this->summary`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - `checklist`: `ChecklistItemResource::collection($this->whenLoaded('checklistItems'))`
  - `findings`: `FindingResource::collection($this->whenLoaded('findings'))`
  - **Nested Resource `Modules\Quality\Http\Resources\ChecklistItemResource`**:
    - `id`: `$this->id`
    - `audit_id`: `$this->audit_id`
    - `position`: `$this->position`
    - `clause`: `$this->clause`
    - `requirement`: `$this->requirement`
    - `result`: `$this->result`
    - `notes`: `$this->notes`
  - **Nested Resource `Modules\Quality\Http\Resources\FindingResource`**:
    - `id`: `$this->id`
    - `audit_id`: `$this->audit_id`
    - `checklist_item_id`: `$this->checklist_item_id`
    - `number`: `$this->number`
    - `classification`: `$this->classification`
    - `description`: `$this->description`
    - `nonconformity_id`: `$this->nonconformity_id`
    - `status`: `$this->status`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $audit`
- **Service / Action Calls**: `$this->audits->start()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/quality/calibrations/{id}/impact`

- **Route Name**: `api.v1.quality.calibrations.impact`
- **Action**: `Modules\Quality\Http\Controllers\InstrumentController@impact`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->instruments->impact($calibration)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $calibration`
- **Service / Action Calls**: `$this->instruments->impact()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/quality/capa-actions`

- **Route Name**: `api.v1.quality.capa.index`
- **Action**: `Modules\Quality\Http\Controllers\CapaController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `status`
  - `nonconformity_id`
  - `owner_id`
  - `type`
  - `overdue`
  - `pending_verification`
  - `verification_overdue`
  - `q`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Quality\Http\Resources\CapaResource`
  - `id`: `$this->id`
  - `nonconformity_id`: `$this->nonconformity_id`
  - `number`: `$this->number`
  - `type`: `$this->type`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `owner_id`: `$this->owner_id`
  - `due_date`: `$this->due_date->toDateString()`
  - `status`: `$this->status`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `completed_by`: `$this->completed_by`
  - `effectiveness_check_due_date`: `$this->effectiveness_check_due_date?->toDateString()`
  - `effectiveness_checked_at`: `$this->effectiveness_checked_at?->toIso8601String()`
  - `effectiveness_checked_by`: `$this->effectiveness_checked_by`
  - `effectiveness_result`: `$this->effectiveness_result`
  - `effectiveness_notes`: `$this->effectiveness_notes`
  - `is_overdue`: `$this->isOverdue()`
  - `root_cause_analysis_id`: `$this->root_cause_analysis_id`
  - `follow_up_of_id`: `$this->follow_up_of_id`
  - `implementation_notes`: `$this->implementation_notes`
  - `verification_criteria`: `$this->verification_criteria`
  - `verification_delay_days`: `$this->verification_delay_days`
  - `is_verification_overdue`: `$this->isVerificationOverdue()`
  - `evidence`: `EvidenceResource::collection($this->whenLoaded('evidence'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Quality\Http\Resources\EvidenceResource`**:
    - `id`: `$this->id`
    - `nonconformity_id`: `$this->nonconformity_id`
    - `capa_action_id`: `$this->capa_action_id`
    - `kind`: `$this->kind`
    - `original_name`: `$this->original_name`
    - `mime_type`: `$this->mime_type`
    - `size_bytes`: `$this->size_bytes`
    - `caption`: `$this->caption`
    - `is_image`: `$this->isImage()`
    - `uploaded_by`: `$this->uploaded_by`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `file_url`: `"/api/v1/quality/evidence/{$this->id}/file"`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', QmsCapaAction::class`
- **Eager Loading (`with`/`load`)**: `'evidence'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/quality/capa-actions`

- **Route Name**: `api.v1.quality.capa.store`
- **Action**: `Modules\Quality\Http\Controllers\CapaController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Quality\Http\Requests\CapaRequest`
  - **Regole**:
    - `__raw__`: `$rules = $this->forMethod(['title' => ['required', 'string', 'max:190'], 'description' => ['nullable', 'string', 'max:4000'], 'owner_id' => ['required', 'uuid', $this->member()], 'due_date' => ['required', 'date'], 'effectiveness_check_due_date' => ['nullable', 'date'], 'root_cause_analysis_id' => ['nullable', 'uuid', $this->ownRow('qms_rca_analyses')], 'verification_criteria' => ['nullable', 'string', 'max:4000'], 'verification_delay_days' => ['nullable', 'integer', 'min:1', 'max:1095'], 'implementation_notes' => ['nullable', 'string', 'max:4000']]);
if ($this->isMethod('PUT')) {
    return $rules;
}
unset($rules['implementation_notes']);
$rules['effectiveness_check_due_date'] = ['nullable', 'date', 'after_or_equal:due_date'];
return $rules + ['nonconformity_id' => ['nullable', 'uuid'], 'type' => ['nullable', Rule::in(QmsCapaAction::Types)]];`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Quality\Http\Resources\CapaResource`
  - `id`: `$this->id`
  - `nonconformity_id`: `$this->nonconformity_id`
  - `number`: `$this->number`
  - `type`: `$this->type`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `owner_id`: `$this->owner_id`
  - `due_date`: `$this->due_date->toDateString()`
  - `status`: `$this->status`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `completed_by`: `$this->completed_by`
  - `effectiveness_check_due_date`: `$this->effectiveness_check_due_date?->toDateString()`
  - `effectiveness_checked_at`: `$this->effectiveness_checked_at?->toIso8601String()`
  - `effectiveness_checked_by`: `$this->effectiveness_checked_by`
  - `effectiveness_result`: `$this->effectiveness_result`
  - `effectiveness_notes`: `$this->effectiveness_notes`
  - `is_overdue`: `$this->isOverdue()`
  - `root_cause_analysis_id`: `$this->root_cause_analysis_id`
  - `follow_up_of_id`: `$this->follow_up_of_id`
  - `implementation_notes`: `$this->implementation_notes`
  - `verification_criteria`: `$this->verification_criteria`
  - `verification_delay_days`: `$this->verification_delay_days`
  - `is_verification_overdue`: `$this->isVerificationOverdue()`
  - `evidence`: `EvidenceResource::collection($this->whenLoaded('evidence'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Quality\Http\Resources\EvidenceResource`**:
    - `id`: `$this->id`
    - `nonconformity_id`: `$this->nonconformity_id`
    - `capa_action_id`: `$this->capa_action_id`
    - `kind`: `$this->kind`
    - `original_name`: `$this->original_name`
    - `mime_type`: `$this->mime_type`
    - `size_bytes`: `$this->size_bytes`
    - `caption`: `$this->caption`
    - `is_image`: `$this->isImage()`
    - `uploaded_by`: `$this->uploaded_by`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `file_url`: `"/api/v1/quality/evidence/{$this->id}/file"`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', QmsCapaAction::class`
- **Service / Action Calls**: `$this->capa->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/quality/capa-actions/{id}`

- **Route Name**: `api.v1.quality.capa.show`
- **Action**: `Modules\Quality\Http\Controllers\CapaController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Quality\Http\Resources\CapaResource`
  - `id`: `$this->id`
  - `nonconformity_id`: `$this->nonconformity_id`
  - `number`: `$this->number`
  - `type`: `$this->type`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `owner_id`: `$this->owner_id`
  - `due_date`: `$this->due_date->toDateString()`
  - `status`: `$this->status`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `completed_by`: `$this->completed_by`
  - `effectiveness_check_due_date`: `$this->effectiveness_check_due_date?->toDateString()`
  - `effectiveness_checked_at`: `$this->effectiveness_checked_at?->toIso8601String()`
  - `effectiveness_checked_by`: `$this->effectiveness_checked_by`
  - `effectiveness_result`: `$this->effectiveness_result`
  - `effectiveness_notes`: `$this->effectiveness_notes`
  - `is_overdue`: `$this->isOverdue()`
  - `root_cause_analysis_id`: `$this->root_cause_analysis_id`
  - `follow_up_of_id`: `$this->follow_up_of_id`
  - `implementation_notes`: `$this->implementation_notes`
  - `verification_criteria`: `$this->verification_criteria`
  - `verification_delay_days`: `$this->verification_delay_days`
  - `is_verification_overdue`: `$this->isVerificationOverdue()`
  - `evidence`: `EvidenceResource::collection($this->whenLoaded('evidence'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Quality\Http\Resources\EvidenceResource`**:
    - `id`: `$this->id`
    - `nonconformity_id`: `$this->nonconformity_id`
    - `capa_action_id`: `$this->capa_action_id`
    - `kind`: `$this->kind`
    - `original_name`: `$this->original_name`
    - `mime_type`: `$this->mime_type`
    - `size_bytes`: `$this->size_bytes`
    - `caption`: `$this->caption`
    - `is_image`: `$this->isImage()`
    - `uploaded_by`: `$this->uploaded_by`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `file_url`: `"/api/v1/quality/evidence/{$this->id}/file"`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $action`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/quality/capa-actions/{id}`

- **Route Name**: `api.v1.quality.capa.update`
- **Action**: `Modules\Quality\Http\Controllers\CapaController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Quality\Http\Requests\CapaRequest`
  - **Regole**:
    - `__raw__`: `$rules = $this->forMethod(['title' => ['required', 'string', 'max:190'], 'description' => ['nullable', 'string', 'max:4000'], 'owner_id' => ['required', 'uuid', $this->member()], 'due_date' => ['required', 'date'], 'effectiveness_check_due_date' => ['nullable', 'date'], 'root_cause_analysis_id' => ['nullable', 'uuid', $this->ownRow('qms_rca_analyses')], 'verification_criteria' => ['nullable', 'string', 'max:4000'], 'verification_delay_days' => ['nullable', 'integer', 'min:1', 'max:1095'], 'implementation_notes' => ['nullable', 'string', 'max:4000']]);
if ($this->isMethod('PUT')) {
    return $rules;
}
unset($rules['implementation_notes']);
$rules['effectiveness_check_due_date'] = ['nullable', 'date', 'after_or_equal:due_date'];
return $rules + ['nonconformity_id' => ['nullable', 'uuid'], 'type' => ['nullable', Rule::in(QmsCapaAction::Types)]];`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Quality\Http\Resources\CapaResource`
  - `id`: `$this->id`
  - `nonconformity_id`: `$this->nonconformity_id`
  - `number`: `$this->number`
  - `type`: `$this->type`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `owner_id`: `$this->owner_id`
  - `due_date`: `$this->due_date->toDateString()`
  - `status`: `$this->status`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `completed_by`: `$this->completed_by`
  - `effectiveness_check_due_date`: `$this->effectiveness_check_due_date?->toDateString()`
  - `effectiveness_checked_at`: `$this->effectiveness_checked_at?->toIso8601String()`
  - `effectiveness_checked_by`: `$this->effectiveness_checked_by`
  - `effectiveness_result`: `$this->effectiveness_result`
  - `effectiveness_notes`: `$this->effectiveness_notes`
  - `is_overdue`: `$this->isOverdue()`
  - `root_cause_analysis_id`: `$this->root_cause_analysis_id`
  - `follow_up_of_id`: `$this->follow_up_of_id`
  - `implementation_notes`: `$this->implementation_notes`
  - `verification_criteria`: `$this->verification_criteria`
  - `verification_delay_days`: `$this->verification_delay_days`
  - `is_verification_overdue`: `$this->isVerificationOverdue()`
  - `evidence`: `EvidenceResource::collection($this->whenLoaded('evidence'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Quality\Http\Resources\EvidenceResource`**:
    - `id`: `$this->id`
    - `nonconformity_id`: `$this->nonconformity_id`
    - `capa_action_id`: `$this->capa_action_id`
    - `kind`: `$this->kind`
    - `original_name`: `$this->original_name`
    - `mime_type`: `$this->mime_type`
    - `size_bytes`: `$this->size_bytes`
    - `caption`: `$this->caption`
    - `is_image`: `$this->isImage()`
    - `uploaded_by`: `$this->uploaded_by`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `file_url`: `"/api/v1/quality/evidence/{$this->id}/file"`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $action`
- **Service / Action Calls**: `$this->capa->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/quality/capa-actions/{id}/cancel`

- **Route Name**: `api.v1.quality.capa.cancel`
- **Action**: `Modules\Quality\Http\Controllers\CapaController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Quality\Http\Resources\CapaResource`
  - `id`: `$this->id`
  - `nonconformity_id`: `$this->nonconformity_id`
  - `number`: `$this->number`
  - `type`: `$this->type`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `owner_id`: `$this->owner_id`
  - `due_date`: `$this->due_date->toDateString()`
  - `status`: `$this->status`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `completed_by`: `$this->completed_by`
  - `effectiveness_check_due_date`: `$this->effectiveness_check_due_date?->toDateString()`
  - `effectiveness_checked_at`: `$this->effectiveness_checked_at?->toIso8601String()`
  - `effectiveness_checked_by`: `$this->effectiveness_checked_by`
  - `effectiveness_result`: `$this->effectiveness_result`
  - `effectiveness_notes`: `$this->effectiveness_notes`
  - `is_overdue`: `$this->isOverdue()`
  - `root_cause_analysis_id`: `$this->root_cause_analysis_id`
  - `follow_up_of_id`: `$this->follow_up_of_id`
  - `implementation_notes`: `$this->implementation_notes`
  - `verification_criteria`: `$this->verification_criteria`
  - `verification_delay_days`: `$this->verification_delay_days`
  - `is_verification_overdue`: `$this->isVerificationOverdue()`
  - `evidence`: `EvidenceResource::collection($this->whenLoaded('evidence'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Quality\Http\Resources\EvidenceResource`**:
    - `id`: `$this->id`
    - `nonconformity_id`: `$this->nonconformity_id`
    - `capa_action_id`: `$this->capa_action_id`
    - `kind`: `$this->kind`
    - `original_name`: `$this->original_name`
    - `mime_type`: `$this->mime_type`
    - `size_bytes`: `$this->size_bytes`
    - `caption`: `$this->caption`
    - `is_image`: `$this->isImage()`
    - `uploaded_by`: `$this->uploaded_by`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `file_url`: `"/api/v1/quality/evidence/{$this->id}/file"`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $action`
- **Service / Action Calls**: `$this->capa->cancel()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/quality/capa-actions/{id}/complete`

- **Route Name**: `api.v1.quality.capa.complete`
- **Action**: `Modules\Quality\Http\Controllers\CapaController@complete`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `effectiveness_check_due_date`: `['nullable', 'date']`
  - `implementation_notes`: `['nullable', 'string', 'max:4000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Quality\Http\Resources\CapaResource`
  - `id`: `$this->id`
  - `nonconformity_id`: `$this->nonconformity_id`
  - `number`: `$this->number`
  - `type`: `$this->type`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `owner_id`: `$this->owner_id`
  - `due_date`: `$this->due_date->toDateString()`
  - `status`: `$this->status`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `completed_by`: `$this->completed_by`
  - `effectiveness_check_due_date`: `$this->effectiveness_check_due_date?->toDateString()`
  - `effectiveness_checked_at`: `$this->effectiveness_checked_at?->toIso8601String()`
  - `effectiveness_checked_by`: `$this->effectiveness_checked_by`
  - `effectiveness_result`: `$this->effectiveness_result`
  - `effectiveness_notes`: `$this->effectiveness_notes`
  - `is_overdue`: `$this->isOverdue()`
  - `root_cause_analysis_id`: `$this->root_cause_analysis_id`
  - `follow_up_of_id`: `$this->follow_up_of_id`
  - `implementation_notes`: `$this->implementation_notes`
  - `verification_criteria`: `$this->verification_criteria`
  - `verification_delay_days`: `$this->verification_delay_days`
  - `is_verification_overdue`: `$this->isVerificationOverdue()`
  - `evidence`: `EvidenceResource::collection($this->whenLoaded('evidence'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Quality\Http\Resources\EvidenceResource`**:
    - `id`: `$this->id`
    - `nonconformity_id`: `$this->nonconformity_id`
    - `capa_action_id`: `$this->capa_action_id`
    - `kind`: `$this->kind`
    - `original_name`: `$this->original_name`
    - `mime_type`: `$this->mime_type`
    - `size_bytes`: `$this->size_bytes`
    - `caption`: `$this->caption`
    - `is_image`: `$this->isImage()`
    - `uploaded_by`: `$this->uploaded_by`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `file_url`: `"/api/v1/quality/evidence/{$this->id}/file"`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $action`
- **Service / Action Calls**: `$this->capa->complete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/quality/capa-actions/{id}/evidence`

- **Route Name**: `api.v1.quality.evidence.store-capa`
- **Action**: `Modules\Quality\Http\Controllers\EvidenceController@storeForCapa`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `caption`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Quality\Http\Requests\EvidenceUploadRequest`
  - **Regole**:
    - `file`: `['required', 'file', 'max:10240', 'mimes:' . implode(',', QmsEvidence::Extensions)]`
    - `caption`: `['nullable', 'string', 'max:255']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Quality\Http\Resources\EvidenceResource`
  - `id`: `$this->id`
  - `nonconformity_id`: `$this->nonconformity_id`
  - `capa_action_id`: `$this->capa_action_id`
  - `kind`: `$this->kind`
  - `original_name`: `$this->original_name`
  - `mime_type`: `$this->mime_type`
  - `size_bytes`: `$this->size_bytes`
  - `caption`: `$this->caption`
  - `is_image`: `$this->isImage()`
  - `uploaded_by`: `$this->uploaded_by`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `file_url`: `"/api/v1/quality/evidence/{$this->id}/file"`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $action`
- **Service / Action Calls**: `$this->evidence->attachToCapa()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/quality/capa-actions/{id}/schedule-verification`

- **Route Name**: `api.v1.quality.capa.schedule-verification`
- **Action**: `Modules\Quality\Http\Controllers\CapaController@scheduleVerification`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Quality\Http\Requests\CapaVerificationRequest`
  - **Regole**:
    - `effectiveness_check_due_date`: `['nullable', 'date_format:Y-m-d', 'required_without:verification_delay_days']`
    - `verification_delay_days`: `['nullable', 'integer', 'min:1', 'max:1095']`
    - `verification_criteria`: `['nullable', 'string', 'max:4000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Quality\Http\Resources\CapaResource`
  - `id`: `$this->id`
  - `nonconformity_id`: `$this->nonconformity_id`
  - `number`: `$this->number`
  - `type`: `$this->type`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `owner_id`: `$this->owner_id`
  - `due_date`: `$this->due_date->toDateString()`
  - `status`: `$this->status`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `completed_by`: `$this->completed_by`
  - `effectiveness_check_due_date`: `$this->effectiveness_check_due_date?->toDateString()`
  - `effectiveness_checked_at`: `$this->effectiveness_checked_at?->toIso8601String()`
  - `effectiveness_checked_by`: `$this->effectiveness_checked_by`
  - `effectiveness_result`: `$this->effectiveness_result`
  - `effectiveness_notes`: `$this->effectiveness_notes`
  - `is_overdue`: `$this->isOverdue()`
  - `root_cause_analysis_id`: `$this->root_cause_analysis_id`
  - `follow_up_of_id`: `$this->follow_up_of_id`
  - `implementation_notes`: `$this->implementation_notes`
  - `verification_criteria`: `$this->verification_criteria`
  - `verification_delay_days`: `$this->verification_delay_days`
  - `is_verification_overdue`: `$this->isVerificationOverdue()`
  - `evidence`: `EvidenceResource::collection($this->whenLoaded('evidence'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Quality\Http\Resources\EvidenceResource`**:
    - `id`: `$this->id`
    - `nonconformity_id`: `$this->nonconformity_id`
    - `capa_action_id`: `$this->capa_action_id`
    - `kind`: `$this->kind`
    - `original_name`: `$this->original_name`
    - `mime_type`: `$this->mime_type`
    - `size_bytes`: `$this->size_bytes`
    - `caption`: `$this->caption`
    - `is_image`: `$this->isImage()`
    - `uploaded_by`: `$this->uploaded_by`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `file_url`: `"/api/v1/quality/evidence/{$this->id}/file"`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $action`
- **Service / Action Calls**: `$this->capa->scheduleVerification()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/quality/capa-actions/{id}/start`

- **Route Name**: `api.v1.quality.capa.start`
- **Action**: `Modules\Quality\Http\Controllers\CapaController@start`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Quality\Http\Resources\CapaResource`
  - `id`: `$this->id`
  - `nonconformity_id`: `$this->nonconformity_id`
  - `number`: `$this->number`
  - `type`: `$this->type`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `owner_id`: `$this->owner_id`
  - `due_date`: `$this->due_date->toDateString()`
  - `status`: `$this->status`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `completed_by`: `$this->completed_by`
  - `effectiveness_check_due_date`: `$this->effectiveness_check_due_date?->toDateString()`
  - `effectiveness_checked_at`: `$this->effectiveness_checked_at?->toIso8601String()`
  - `effectiveness_checked_by`: `$this->effectiveness_checked_by`
  - `effectiveness_result`: `$this->effectiveness_result`
  - `effectiveness_notes`: `$this->effectiveness_notes`
  - `is_overdue`: `$this->isOverdue()`
  - `root_cause_analysis_id`: `$this->root_cause_analysis_id`
  - `follow_up_of_id`: `$this->follow_up_of_id`
  - `implementation_notes`: `$this->implementation_notes`
  - `verification_criteria`: `$this->verification_criteria`
  - `verification_delay_days`: `$this->verification_delay_days`
  - `is_verification_overdue`: `$this->isVerificationOverdue()`
  - `evidence`: `EvidenceResource::collection($this->whenLoaded('evidence'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Quality\Http\Resources\EvidenceResource`**:
    - `id`: `$this->id`
    - `nonconformity_id`: `$this->nonconformity_id`
    - `capa_action_id`: `$this->capa_action_id`
    - `kind`: `$this->kind`
    - `original_name`: `$this->original_name`
    - `mime_type`: `$this->mime_type`
    - `size_bytes`: `$this->size_bytes`
    - `caption`: `$this->caption`
    - `is_image`: `$this->isImage()`
    - `uploaded_by`: `$this->uploaded_by`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `file_url`: `"/api/v1/quality/evidence/{$this->id}/file"`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $action`
- **Service / Action Calls**: `$this->capa->start()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/quality/capa-actions/{id}/verify-effectiveness`

- **Route Name**: `api.v1.quality.capa.verify-effectiveness`
- **Action**: `Modules\Quality\Http\Controllers\CapaController@verifyEffectiveness`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Quality\Http\Requests\CapaVerificationRequest`
  - **Regole**:
    - `effectiveness_check_due_date`: `['nullable', 'date_format:Y-m-d', 'required_without:verification_delay_days']`
    - `verification_delay_days`: `['nullable', 'integer', 'min:1', 'max:1095']`
    - `verification_criteria`: `['nullable', 'string', 'max:4000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Quality\Http\Resources\CapaResource`
  - `id`: `$this->id`
  - `nonconformity_id`: `$this->nonconformity_id`
  - `number`: `$this->number`
  - `type`: `$this->type`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `owner_id`: `$this->owner_id`
  - `due_date`: `$this->due_date->toDateString()`
  - `status`: `$this->status`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `completed_by`: `$this->completed_by`
  - `effectiveness_check_due_date`: `$this->effectiveness_check_due_date?->toDateString()`
  - `effectiveness_checked_at`: `$this->effectiveness_checked_at?->toIso8601String()`
  - `effectiveness_checked_by`: `$this->effectiveness_checked_by`
  - `effectiveness_result`: `$this->effectiveness_result`
  - `effectiveness_notes`: `$this->effectiveness_notes`
  - `is_overdue`: `$this->isOverdue()`
  - `root_cause_analysis_id`: `$this->root_cause_analysis_id`
  - `follow_up_of_id`: `$this->follow_up_of_id`
  - `implementation_notes`: `$this->implementation_notes`
  - `verification_criteria`: `$this->verification_criteria`
  - `verification_delay_days`: `$this->verification_delay_days`
  - `is_verification_overdue`: `$this->isVerificationOverdue()`
  - `evidence`: `EvidenceResource::collection($this->whenLoaded('evidence'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Quality\Http\Resources\EvidenceResource`**:
    - `id`: `$this->id`
    - `nonconformity_id`: `$this->nonconformity_id`
    - `capa_action_id`: `$this->capa_action_id`
    - `kind`: `$this->kind`
    - `original_name`: `$this->original_name`
    - `mime_type`: `$this->mime_type`
    - `size_bytes`: `$this->size_bytes`
    - `caption`: `$this->caption`
    - `is_image`: `$this->isImage()`
    - `uploaded_by`: `$this->uploaded_by`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `file_url`: `"/api/v1/quality/evidence/{$this->id}/file"`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $action`
- **Service / Action Calls**: `$this->capa->verifyEffectiveness()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/quality/complaints`

- **Route Name**: `api.v1.quality.complaints.index`
- **Action**: `Modules\Quality\Http\Controllers\ComplaintController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `status`
  - `severity`
  - `owner_id`
  - `open`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Quality\Http\Resources\ComplaintResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `customer_name`: `$this->customer_name`
  - `contact_id`: `$this->contact_id`
  - `channel`: `$this->channel`
  - `reference`: `$this->reference`
  - `product_description`: `$this->product_description`
  - `description`: `$this->description`
  - `severity`: `$this->severity`
  - `status`: `$this->status`
  - `owner_id`: `$this->owner_id`
  - `root_cause`: `$this->root_cause`
  - `nonconformity_id`: `$this->nonconformity_id`
  - `capa_action_id`: `$this->capa_action_id`
  - `reply_text`: `$this->reply_text`
  - `replied_by`: `$this->replied_by`
  - `closed_by`: `$this->closed_by`
  - `closure_notes`: `$this->closure_notes`
  - `received_at`: `$this->received_at->toDateString()`
  - `replied_at`: `$this->replied_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', QmsComplaint::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/quality/complaints`

- **Route Name**: `api.v1.quality.complaints.store`
- **Action**: `Modules\Quality\Http\Controllers\ComplaintController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Quality\Http\Requests\ComplaintRequest`
  - **Regole**:
    - `__raw__`: `return $this->forMethod(['customer_name' => ['required', 'string', 'max:190'], 'contact_id' => ['nullable', 'uuid', $this->ownRow('contacts')], 'received_at' => ['nullable', 'date_format:Y-m-d'], 'channel' => ['nullable', Rule::in(QmsComplaint::Channels)], 'reference' => ['nullable', 'string', 'max:120'], 'product_description' => ['nullable', 'string', 'max:190'], 'description' => ['required', 'string', 'max:4000'], 'severity' => ['nullable', Rule::in(QmsComplaint::Severities)], 'owner_id' => ['nullable', 'uuid', $this->member()]]);`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Quality\Http\Resources\ComplaintResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `customer_name`: `$this->customer_name`
  - `contact_id`: `$this->contact_id`
  - `channel`: `$this->channel`
  - `reference`: `$this->reference`
  - `product_description`: `$this->product_description`
  - `description`: `$this->description`
  - `severity`: `$this->severity`
  - `status`: `$this->status`
  - `owner_id`: `$this->owner_id`
  - `root_cause`: `$this->root_cause`
  - `nonconformity_id`: `$this->nonconformity_id`
  - `capa_action_id`: `$this->capa_action_id`
  - `reply_text`: `$this->reply_text`
  - `replied_by`: `$this->replied_by`
  - `closed_by`: `$this->closed_by`
  - `closure_notes`: `$this->closure_notes`
  - `received_at`: `$this->received_at->toDateString()`
  - `replied_at`: `$this->replied_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', QmsComplaint::class`
- **Service / Action Calls**: `$this->complaints->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/quality/complaints/{id}`

- **Route Name**: `api.v1.quality.complaints.show`
- **Action**: `Modules\Quality\Http\Controllers\ComplaintController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Quality\Http\Resources\ComplaintResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `customer_name`: `$this->customer_name`
  - `contact_id`: `$this->contact_id`
  - `channel`: `$this->channel`
  - `reference`: `$this->reference`
  - `product_description`: `$this->product_description`
  - `description`: `$this->description`
  - `severity`: `$this->severity`
  - `status`: `$this->status`
  - `owner_id`: `$this->owner_id`
  - `root_cause`: `$this->root_cause`
  - `nonconformity_id`: `$this->nonconformity_id`
  - `capa_action_id`: `$this->capa_action_id`
  - `reply_text`: `$this->reply_text`
  - `replied_by`: `$this->replied_by`
  - `closed_by`: `$this->closed_by`
  - `closure_notes`: `$this->closure_notes`
  - `received_at`: `$this->received_at->toDateString()`
  - `replied_at`: `$this->replied_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $complaint`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/quality/complaints/{id}`

- **Route Name**: `api.v1.quality.complaints.update`
- **Action**: `Modules\Quality\Http\Controllers\ComplaintController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Quality\Http\Requests\ComplaintRequest`
  - **Regole**:
    - `__raw__`: `return $this->forMethod(['customer_name' => ['required', 'string', 'max:190'], 'contact_id' => ['nullable', 'uuid', $this->ownRow('contacts')], 'received_at' => ['nullable', 'date_format:Y-m-d'], 'channel' => ['nullable', Rule::in(QmsComplaint::Channels)], 'reference' => ['nullable', 'string', 'max:120'], 'product_description' => ['nullable', 'string', 'max:190'], 'description' => ['required', 'string', 'max:4000'], 'severity' => ['nullable', Rule::in(QmsComplaint::Severities)], 'owner_id' => ['nullable', 'uuid', $this->member()]]);`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Quality\Http\Resources\ComplaintResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `customer_name`: `$this->customer_name`
  - `contact_id`: `$this->contact_id`
  - `channel`: `$this->channel`
  - `reference`: `$this->reference`
  - `product_description`: `$this->product_description`
  - `description`: `$this->description`
  - `severity`: `$this->severity`
  - `status`: `$this->status`
  - `owner_id`: `$this->owner_id`
  - `root_cause`: `$this->root_cause`
  - `nonconformity_id`: `$this->nonconformity_id`
  - `capa_action_id`: `$this->capa_action_id`
  - `reply_text`: `$this->reply_text`
  - `replied_by`: `$this->replied_by`
  - `closed_by`: `$this->closed_by`
  - `closure_notes`: `$this->closure_notes`
  - `received_at`: `$this->received_at->toDateString()`
  - `replied_at`: `$this->replied_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $complaint`
- **Service / Action Calls**: `$this->complaints->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/quality/complaints/{id}/close`

- **Route Name**: `api.v1.quality.complaints.close`
- **Action**: `Modules\Quality\Http\Controllers\ComplaintController@close`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Quality\Http\Requests\ComplaintActionRequest`
  - **Regole**:
    - `__raw__`: `return match ($this->route()?->getActionMethod()) {
    'investigate' => ['owner_id' => ['nullable', 'uuid', $this->member()]],
    'rootCause' => ['root_cause' => ['required', 'string', 'max:4000']],
    'link' => ['nonconformity_id' => ['nullable', 'required_without:capa_action_id', 'uuid', $this->ownRow('qms_nonconformities')], 'capa_action_id' => ['nullable', 'required_without:nonconformity_id', 'uuid', $this->ownRow('qms_capa_actions')]],
    'reply' => ['reply_text' => ['required', 'string', 'max:8000']],
    'reject' => ['reason' => ['required', 'string', 'max:2000']],
    'close' => ['closure_notes' => ['nullable', 'string', 'max:4000']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Quality\Http\Resources\ComplaintResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `customer_name`: `$this->customer_name`
  - `contact_id`: `$this->contact_id`
  - `channel`: `$this->channel`
  - `reference`: `$this->reference`
  - `product_description`: `$this->product_description`
  - `description`: `$this->description`
  - `severity`: `$this->severity`
  - `status`: `$this->status`
  - `owner_id`: `$this->owner_id`
  - `root_cause`: `$this->root_cause`
  - `nonconformity_id`: `$this->nonconformity_id`
  - `capa_action_id`: `$this->capa_action_id`
  - `reply_text`: `$this->reply_text`
  - `replied_by`: `$this->replied_by`
  - `closed_by`: `$this->closed_by`
  - `closure_notes`: `$this->closure_notes`
  - `received_at`: `$this->received_at->toDateString()`
  - `replied_at`: `$this->replied_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $complaint`
- **Service / Action Calls**: `$this->complaints->close()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/quality/complaints/{id}/investigate`

- **Route Name**: `api.v1.quality.complaints.investigate`
- **Action**: `Modules\Quality\Http\Controllers\ComplaintController@investigate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Quality\Http\Requests\ComplaintActionRequest`
  - **Regole**:
    - `__raw__`: `return match ($this->route()?->getActionMethod()) {
    'investigate' => ['owner_id' => ['nullable', 'uuid', $this->member()]],
    'rootCause' => ['root_cause' => ['required', 'string', 'max:4000']],
    'link' => ['nonconformity_id' => ['nullable', 'required_without:capa_action_id', 'uuid', $this->ownRow('qms_nonconformities')], 'capa_action_id' => ['nullable', 'required_without:nonconformity_id', 'uuid', $this->ownRow('qms_capa_actions')]],
    'reply' => ['reply_text' => ['required', 'string', 'max:8000']],
    'reject' => ['reason' => ['required', 'string', 'max:2000']],
    'close' => ['closure_notes' => ['nullable', 'string', 'max:4000']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Quality\Http\Resources\ComplaintResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `customer_name`: `$this->customer_name`
  - `contact_id`: `$this->contact_id`
  - `channel`: `$this->channel`
  - `reference`: `$this->reference`
  - `product_description`: `$this->product_description`
  - `description`: `$this->description`
  - `severity`: `$this->severity`
  - `status`: `$this->status`
  - `owner_id`: `$this->owner_id`
  - `root_cause`: `$this->root_cause`
  - `nonconformity_id`: `$this->nonconformity_id`
  - `capa_action_id`: `$this->capa_action_id`
  - `reply_text`: `$this->reply_text`
  - `replied_by`: `$this->replied_by`
  - `closed_by`: `$this->closed_by`
  - `closure_notes`: `$this->closure_notes`
  - `received_at`: `$this->received_at->toDateString()`
  - `replied_at`: `$this->replied_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $complaint`
- **Service / Action Calls**: `$this->complaints->investigate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/quality/complaints/{id}/link`

- **Route Name**: `api.v1.quality.complaints.link`
- **Action**: `Modules\Quality\Http\Controllers\ComplaintController@link`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Quality\Http\Requests\ComplaintActionRequest`
  - **Regole**:
    - `__raw__`: `return match ($this->route()?->getActionMethod()) {
    'investigate' => ['owner_id' => ['nullable', 'uuid', $this->member()]],
    'rootCause' => ['root_cause' => ['required', 'string', 'max:4000']],
    'link' => ['nonconformity_id' => ['nullable', 'required_without:capa_action_id', 'uuid', $this->ownRow('qms_nonconformities')], 'capa_action_id' => ['nullable', 'required_without:nonconformity_id', 'uuid', $this->ownRow('qms_capa_actions')]],
    'reply' => ['reply_text' => ['required', 'string', 'max:8000']],
    'reject' => ['reason' => ['required', 'string', 'max:2000']],
    'close' => ['closure_notes' => ['nullable', 'string', 'max:4000']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Quality\Http\Resources\ComplaintResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `customer_name`: `$this->customer_name`
  - `contact_id`: `$this->contact_id`
  - `channel`: `$this->channel`
  - `reference`: `$this->reference`
  - `product_description`: `$this->product_description`
  - `description`: `$this->description`
  - `severity`: `$this->severity`
  - `status`: `$this->status`
  - `owner_id`: `$this->owner_id`
  - `root_cause`: `$this->root_cause`
  - `nonconformity_id`: `$this->nonconformity_id`
  - `capa_action_id`: `$this->capa_action_id`
  - `reply_text`: `$this->reply_text`
  - `replied_by`: `$this->replied_by`
  - `closed_by`: `$this->closed_by`
  - `closure_notes`: `$this->closure_notes`
  - `received_at`: `$this->received_at->toDateString()`
  - `replied_at`: `$this->replied_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $complaint`
- **Service / Action Calls**: `$this->complaints->link()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/quality/complaints/{id}/raise-nonconformity`

- **Route Name**: `api.v1.quality.complaints.raise-nonconformity`
- **Action**: `Modules\Quality\Http\Controllers\ComplaintController@raiseNonconformity`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Quality\Http\Resources\ComplaintResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `customer_name`: `$this->customer_name`
  - `contact_id`: `$this->contact_id`
  - `channel`: `$this->channel`
  - `reference`: `$this->reference`
  - `product_description`: `$this->product_description`
  - `description`: `$this->description`
  - `severity`: `$this->severity`
  - `status`: `$this->status`
  - `owner_id`: `$this->owner_id`
  - `root_cause`: `$this->root_cause`
  - `nonconformity_id`: `$this->nonconformity_id`
  - `capa_action_id`: `$this->capa_action_id`
  - `reply_text`: `$this->reply_text`
  - `replied_by`: `$this->replied_by`
  - `closed_by`: `$this->closed_by`
  - `closure_notes`: `$this->closure_notes`
  - `received_at`: `$this->received_at->toDateString()`
  - `replied_at`: `$this->replied_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $complaint`
- **Service / Action Calls**: `$this->complaints->raiseNonconformity()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/quality/complaints/{id}/reject`

- **Route Name**: `api.v1.quality.complaints.reject`
- **Action**: `Modules\Quality\Http\Controllers\ComplaintController@reject`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Quality\Http\Requests\ComplaintActionRequest`
  - **Regole**:
    - `__raw__`: `return match ($this->route()?->getActionMethod()) {
    'investigate' => ['owner_id' => ['nullable', 'uuid', $this->member()]],
    'rootCause' => ['root_cause' => ['required', 'string', 'max:4000']],
    'link' => ['nonconformity_id' => ['nullable', 'required_without:capa_action_id', 'uuid', $this->ownRow('qms_nonconformities')], 'capa_action_id' => ['nullable', 'required_without:nonconformity_id', 'uuid', $this->ownRow('qms_capa_actions')]],
    'reply' => ['reply_text' => ['required', 'string', 'max:8000']],
    'reject' => ['reason' => ['required', 'string', 'max:2000']],
    'close' => ['closure_notes' => ['nullable', 'string', 'max:4000']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Quality\Http\Resources\ComplaintResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `customer_name`: `$this->customer_name`
  - `contact_id`: `$this->contact_id`
  - `channel`: `$this->channel`
  - `reference`: `$this->reference`
  - `product_description`: `$this->product_description`
  - `description`: `$this->description`
  - `severity`: `$this->severity`
  - `status`: `$this->status`
  - `owner_id`: `$this->owner_id`
  - `root_cause`: `$this->root_cause`
  - `nonconformity_id`: `$this->nonconformity_id`
  - `capa_action_id`: `$this->capa_action_id`
  - `reply_text`: `$this->reply_text`
  - `replied_by`: `$this->replied_by`
  - `closed_by`: `$this->closed_by`
  - `closure_notes`: `$this->closure_notes`
  - `received_at`: `$this->received_at->toDateString()`
  - `replied_at`: `$this->replied_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $complaint`
- **Service / Action Calls**: `$this->complaints->reject()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/quality/complaints/{id}/reply`

- **Route Name**: `api.v1.quality.complaints.reply`
- **Action**: `Modules\Quality\Http\Controllers\ComplaintController@reply`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Quality\Http\Requests\ComplaintActionRequest`
  - **Regole**:
    - `__raw__`: `return match ($this->route()?->getActionMethod()) {
    'investigate' => ['owner_id' => ['nullable', 'uuid', $this->member()]],
    'rootCause' => ['root_cause' => ['required', 'string', 'max:4000']],
    'link' => ['nonconformity_id' => ['nullable', 'required_without:capa_action_id', 'uuid', $this->ownRow('qms_nonconformities')], 'capa_action_id' => ['nullable', 'required_without:nonconformity_id', 'uuid', $this->ownRow('qms_capa_actions')]],
    'reply' => ['reply_text' => ['required', 'string', 'max:8000']],
    'reject' => ['reason' => ['required', 'string', 'max:2000']],
    'close' => ['closure_notes' => ['nullable', 'string', 'max:4000']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Quality\Http\Resources\ComplaintResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `customer_name`: `$this->customer_name`
  - `contact_id`: `$this->contact_id`
  - `channel`: `$this->channel`
  - `reference`: `$this->reference`
  - `product_description`: `$this->product_description`
  - `description`: `$this->description`
  - `severity`: `$this->severity`
  - `status`: `$this->status`
  - `owner_id`: `$this->owner_id`
  - `root_cause`: `$this->root_cause`
  - `nonconformity_id`: `$this->nonconformity_id`
  - `capa_action_id`: `$this->capa_action_id`
  - `reply_text`: `$this->reply_text`
  - `replied_by`: `$this->replied_by`
  - `closed_by`: `$this->closed_by`
  - `closure_notes`: `$this->closure_notes`
  - `received_at`: `$this->received_at->toDateString()`
  - `replied_at`: `$this->replied_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $complaint`
- **Service / Action Calls**: `$this->complaints->reply()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/quality/complaints/{id}/root-cause`

- **Route Name**: `api.v1.quality.complaints.root-cause`
- **Action**: `Modules\Quality\Http\Controllers\ComplaintController@rootCause`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Quality\Http\Requests\ComplaintActionRequest`
  - **Regole**:
    - `__raw__`: `return match ($this->route()?->getActionMethod()) {
    'investigate' => ['owner_id' => ['nullable', 'uuid', $this->member()]],
    'rootCause' => ['root_cause' => ['required', 'string', 'max:4000']],
    'link' => ['nonconformity_id' => ['nullable', 'required_without:capa_action_id', 'uuid', $this->ownRow('qms_nonconformities')], 'capa_action_id' => ['nullable', 'required_without:nonconformity_id', 'uuid', $this->ownRow('qms_capa_actions')]],
    'reply' => ['reply_text' => ['required', 'string', 'max:8000']],
    'reject' => ['reason' => ['required', 'string', 'max:2000']],
    'close' => ['closure_notes' => ['nullable', 'string', 'max:4000']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Quality\Http\Resources\ComplaintResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `customer_name`: `$this->customer_name`
  - `contact_id`: `$this->contact_id`
  - `channel`: `$this->channel`
  - `reference`: `$this->reference`
  - `product_description`: `$this->product_description`
  - `description`: `$this->description`
  - `severity`: `$this->severity`
  - `status`: `$this->status`
  - `owner_id`: `$this->owner_id`
  - `root_cause`: `$this->root_cause`
  - `nonconformity_id`: `$this->nonconformity_id`
  - `capa_action_id`: `$this->capa_action_id`
  - `reply_text`: `$this->reply_text`
  - `replied_by`: `$this->replied_by`
  - `closed_by`: `$this->closed_by`
  - `closure_notes`: `$this->closure_notes`
  - `received_at`: `$this->received_at->toDateString()`
  - `replied_at`: `$this->replied_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $complaint`
- **Service / Action Calls**: `$this->complaints->recordRootCause()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/quality/evidence/{evidenceId}`

- **Route Name**: `api.v1.quality.evidence.update`
- **Action**: `Modules\Quality\Http\Controllers\EvidenceController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: `evidenceId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Quality\Http\Requests\EvidenceCaptionRequest`
  - **Regole**:
    - `caption`: `['nullable', 'string', 'max:255']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Quality\Http\Resources\EvidenceResource`
  - `id`: `$this->id`
  - `nonconformity_id`: `$this->nonconformity_id`
  - `capa_action_id`: `$this->capa_action_id`
  - `kind`: `$this->kind`
  - `original_name`: `$this->original_name`
  - `mime_type`: `$this->mime_type`
  - `size_bytes`: `$this->size_bytes`
  - `caption`: `$this->caption`
  - `is_image`: `$this->isImage()`
  - `uploaded_by`: `$this->uploaded_by`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `file_url`: `"/api/v1/quality/evidence/{$this->id}/file"`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $evidence`
- **Service / Action Calls**: `$this->evidence->updateCaption()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/quality/evidence/{evidenceId}`

- **Route Name**: `api.v1.quality.evidence.destroy`
- **Action**: `Modules\Quality\Http\Controllers\EvidenceController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: `evidenceId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $evidence`
- **Service / Action Calls**: `$this->evidence->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/quality/evidence/{evidenceId}/file`

- **Route Name**: `api.v1.quality.evidence.file`
- **Action**: `Modules\Quality\Http\Controllers\EvidenceController@file`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: `evidenceId`
- **Query/Input Estratti**:
  - `disposition` (default: `$evidence->isImage(`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $evidence`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/quality/instruments`

- **Route Name**: `api.v1.quality.instruments.index`
- **Action**: `Modules\Quality\Http\Controllers\InstrumentController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `status`
  - `calibration`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Quality\Http\Resources\InstrumentResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `serial_number`: `$this->serial_number`
  - `manufacturer`: `$this->manufacturer`
  - `location`: `$this->location`
  - `unit`: `$this->unit`
  - `range_min`: `$this->range_min`
  - `range_max`: `$this->range_max`
  - `tolerance`: `$this->tolerance`
  - `calibration_interval_days`: `$this->calibration_interval_days`
  - `status`: `$this->status`
  - `notes`: `$this->notes`
  - `last_calibrated_on`: `$this->last_calibrated_on?->toDateString()`
  - `next_due_on`: `$this->next_due_on?->toDateString()`
  - `calibration_status`: `$this->calibrationStatus()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', QmsInstrument::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/quality/instruments`

- **Route Name**: `api.v1.quality.instruments.store`
- **Action**: `Modules\Quality\Http\Controllers\InstrumentController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Quality\Http\Requests\InstrumentRequest`
  - **Regole**:
    - `__raw__`: `return $this->forMethod(['code' => ['required', 'string', 'max:40'], 'name' => ['required', 'string', 'max:190'], 'serial_number' => ['nullable', 'string', 'max:80'], 'manufacturer' => ['nullable', 'string', 'max:120'], 'location' => ['nullable', 'string', 'max:120'], 'unit' => ['nullable', 'string', 'max:20'], 'range_min' => ['nullable', 'numeric', 'between:-999999999,999999999'], 'range_max' => ['nullable', 'numeric', 'between:-999999999,999999999', 'gte:range_min'], 'tolerance' => ['nullable', 'numeric', 'min:0', 'max:999999999'], 'calibration_interval_days' => ['required', 'integer', 'between:1,3650'], 'notes' => ['nullable', 'string', 'max:2000']]);`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Quality\Http\Resources\InstrumentResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `serial_number`: `$this->serial_number`
  - `manufacturer`: `$this->manufacturer`
  - `location`: `$this->location`
  - `unit`: `$this->unit`
  - `range_min`: `$this->range_min`
  - `range_max`: `$this->range_max`
  - `tolerance`: `$this->tolerance`
  - `calibration_interval_days`: `$this->calibration_interval_days`
  - `status`: `$this->status`
  - `notes`: `$this->notes`
  - `last_calibrated_on`: `$this->last_calibrated_on?->toDateString()`
  - `next_due_on`: `$this->next_due_on?->toDateString()`
  - `calibration_status`: `$this->calibrationStatus()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', QmsInstrument::class`
- **Service / Action Calls**: `$this->instruments->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/quality/instruments/{id}`

- **Route Name**: `api.v1.quality.instruments.show`
- **Action**: `Modules\Quality\Http\Controllers\InstrumentController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Quality\Http\Resources\InstrumentResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `serial_number`: `$this->serial_number`
  - `manufacturer`: `$this->manufacturer`
  - `location`: `$this->location`
  - `unit`: `$this->unit`
  - `range_min`: `$this->range_min`
  - `range_max`: `$this->range_max`
  - `tolerance`: `$this->tolerance`
  - `calibration_interval_days`: `$this->calibration_interval_days`
  - `status`: `$this->status`
  - `notes`: `$this->notes`
  - `last_calibrated_on`: `$this->last_calibrated_on?->toDateString()`
  - `next_due_on`: `$this->next_due_on?->toDateString()`
  - `calibration_status`: `$this->calibrationStatus()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $instrument`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/quality/instruments/{id}`

- **Route Name**: `api.v1.quality.instruments.update`
- **Action**: `Modules\Quality\Http\Controllers\InstrumentController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Quality\Http\Requests\InstrumentRequest`
  - **Regole**:
    - `__raw__`: `return $this->forMethod(['code' => ['required', 'string', 'max:40'], 'name' => ['required', 'string', 'max:190'], 'serial_number' => ['nullable', 'string', 'max:80'], 'manufacturer' => ['nullable', 'string', 'max:120'], 'location' => ['nullable', 'string', 'max:120'], 'unit' => ['nullable', 'string', 'max:20'], 'range_min' => ['nullable', 'numeric', 'between:-999999999,999999999'], 'range_max' => ['nullable', 'numeric', 'between:-999999999,999999999', 'gte:range_min'], 'tolerance' => ['nullable', 'numeric', 'min:0', 'max:999999999'], 'calibration_interval_days' => ['required', 'integer', 'between:1,3650'], 'notes' => ['nullable', 'string', 'max:2000']]);`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Quality\Http\Resources\InstrumentResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `serial_number`: `$this->serial_number`
  - `manufacturer`: `$this->manufacturer`
  - `location`: `$this->location`
  - `unit`: `$this->unit`
  - `range_min`: `$this->range_min`
  - `range_max`: `$this->range_max`
  - `tolerance`: `$this->tolerance`
  - `calibration_interval_days`: `$this->calibration_interval_days`
  - `status`: `$this->status`
  - `notes`: `$this->notes`
  - `last_calibrated_on`: `$this->last_calibrated_on?->toDateString()`
  - `next_due_on`: `$this->next_due_on?->toDateString()`
  - `calibration_status`: `$this->calibrationStatus()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $instrument`
- **Service / Action Calls**: `$this->instruments->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/quality/instruments/{id}/calibrations`

- **Route Name**: `api.v1.quality.instruments.calibrations.index`
- **Action**: `Modules\Quality\Http\Controllers\InstrumentController@calibrations`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Quality\Http\Resources\CalibrationResource`
  - `id`: `$this->id`
  - `instrument_id`: `$this->instrument_id`
  - `result`: `$this->result`
  - `as_found_error`: `$this->as_found_error`
  - `as_left_error`: `$this->as_left_error`
  - `laboratory`: `$this->laboratory`
  - `expanded_uncertainty`: `$this->expanded_uncertainty`
  - `coverage_factor`: `$this->coverage_factor`
  - `reference_standard`: `$this->reference_standard`
  - `traceability_reference`: `$this->traceability_reference`
  - `decision_rule`: `$this->decision_rule`
  - `certificate_number`: `$this->certificate_number`
  - `certificate_document_id`: `$this->certificate_document_id`
  - `performed_by`: `$this->performed_by`
  - `nonconformity_id`: `$this->nonconformity_id`
  - `notes`: `$this->notes`
  - `calibrated_on`: `$this->calibrated_on->toDateString()`
  - `next_due_on`: `$this->next_due_on->toDateString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $instrument`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/quality/instruments/{id}/calibrations`

- **Route Name**: `api.v1.quality.instruments.calibrations.store`
- **Action**: `Modules\Quality\Http\Controllers\InstrumentController@storeCalibration`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Quality\Http\Requests\CalibrationRequest`
  - **Regole**:
    - `calibrated_on`: `['required', 'date_format:Y-m-d']`
    - `next_due_on`: `['nullable', 'date_format:Y-m-d', 'after:calibrated_on']`
    - `result`: `['required', Rule::in(QmsCalibration::Results)]`
    - `as_found_error`: `['nullable', 'numeric', 'between:-999999999,999999999']`
    - `as_left_error`: `['nullable', 'numeric', 'between:-999999999,999999999']`
    - `laboratory`: `['nullable', 'string', 'max:160']`
    - `certificate_number`: `['nullable', 'string', 'max:80']`
    - `certificate_document_id`: `['nullable', 'uuid', $this->ownRow('dms_documents')]`
    - `expanded_uncertainty`: `['nullable', 'numeric', 'min:0', 'max:999999999']`
    - `coverage_factor`: `['nullable', 'numeric', 'min:1', 'max:10', 'required_with:expanded_uncertainty']`
    - `reference_standard`: `['nullable', 'string', 'max:160']`
    - `traceability_reference`: `['nullable', 'string', 'max:160']`
    - `decision_rule`: `['nullable', Rule::in(QmsCalibration::DecisionRules)]`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Quality\Http\Resources\CalibrationResource`
  - `id`: `$this->id`
  - `instrument_id`: `$this->instrument_id`
  - `result`: `$this->result`
  - `as_found_error`: `$this->as_found_error`
  - `as_left_error`: `$this->as_left_error`
  - `laboratory`: `$this->laboratory`
  - `expanded_uncertainty`: `$this->expanded_uncertainty`
  - `coverage_factor`: `$this->coverage_factor`
  - `reference_standard`: `$this->reference_standard`
  - `traceability_reference`: `$this->traceability_reference`
  - `decision_rule`: `$this->decision_rule`
  - `certificate_number`: `$this->certificate_number`
  - `certificate_document_id`: `$this->certificate_document_id`
  - `performed_by`: `$this->performed_by`
  - `nonconformity_id`: `$this->nonconformity_id`
  - `notes`: `$this->notes`
  - `calibrated_on`: `$this->calibrated_on->toDateString()`
  - `next_due_on`: `$this->next_due_on->toDateString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $instrument`
- **Service / Action Calls**: `$this->instruments->recordCalibration()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/quality/instruments/{id}/retire`

- **Route Name**: `api.v1.quality.instruments.retire`
- **Action**: `Modules\Quality\Http\Controllers\InstrumentController@retire`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Quality\Http\Resources\InstrumentResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `serial_number`: `$this->serial_number`
  - `manufacturer`: `$this->manufacturer`
  - `location`: `$this->location`
  - `unit`: `$this->unit`
  - `range_min`: `$this->range_min`
  - `range_max`: `$this->range_max`
  - `tolerance`: `$this->tolerance`
  - `calibration_interval_days`: `$this->calibration_interval_days`
  - `status`: `$this->status`
  - `notes`: `$this->notes`
  - `last_calibrated_on`: `$this->last_calibrated_on?->toDateString()`
  - `next_due_on`: `$this->next_due_on?->toDateString()`
  - `calibration_status`: `$this->calibrationStatus()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $instrument`
- **Service / Action Calls**: `$this->instruments->retire()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/quality/kpis`

- **Route Name**: `api.v1.quality.kpis`
- **Action**: `Modules\Quality\Http\Controllers\KpiController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $this->kpis->summary()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', QmsNonconformity::class`
- **Service / Action Calls**: `$this->kpis->summary()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/quality/nonconformities`

- **Route Name**: `api.v1.quality.nonconformities.index`
- **Action**: `Modules\Quality\Http\Controllers\NonconformityController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `status`
  - `source`
  - `severity`
  - `owner_id`
  - `priority`
  - `from`
  - `to`
  - `overdue`
  - `q`
  - `open`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Quality\Http\Resources\NonconformityResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `source`: `$this->source`
  - `severity`: `$this->severity`
  - `status`: `$this->status`
  - `detected_at`: `$this->detected_at->toDateString()`
  - `detected_by`: `$this->detected_by`
  - `owner_id`: `$this->owner_id`
  - `contact_id`: `$this->contact_id`
  - `mfg_non_conformance_id`: `$this->mfg_non_conformance_id`
  - `audit_finding_id`: `$this->audit_finding_id`
  - `containment_action`: `$this->containment_action`
  - `root_cause`: `$this->root_cause`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `closed_by`: `$this->closed_by`
  - `closure_notes`: `$this->closure_notes`
  - `priority`: `$this->priority`
  - `department`: `$this->department`
  - `due_date`: `$this->due_date?->toDateString()`
  - `is_overdue`: `$this->due_date !== null && $this->isOpen() && $this->due_date->endOfDay()->isPast()`
  - `product_id`: `$this->product_id`
  - `stock_lot_id`: `$this->stock_lot_id`
  - `lot_number`: `$this->lot_number`
  - `purchase_order_id`: `$this->purchase_order_id`
  - `sales_order_id`: `$this->sales_order_id`
  - `production_order_id`: `$this->production_order_id`
  - `inspection_plan_id`: `$this->inspection_plan_id`
  - `affected_quantity`: `$this->affected_quantity`
  - `blocked_quantity`: `$this->blocked_quantity`
  - `containment_type`: `$this->containment_type`
  - `containment_completed_at`: `$this->containment_completed_at?->toIso8601String()`
  - `non_quality_cost`: `$this->non_quality_cost`
  - `cost_currency`: `$this->cost_currency`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - `capa_actions`: `CapaResource::collection($this->whenLoaded('capaActions'))`
  - `rca_analyses`: `RcaAnalysisResource::collection($this->whenLoaded('rcaAnalyses'))`
  - `evidence`: `EvidenceResource::collection($this->whenLoaded('evidence'))`
  - `events`: `NonconformityEventResource::collection($this->whenLoaded('events'))`
  - **Nested Resource `Modules\Quality\Http\Resources\CapaResource`**:
    - `id`: `$this->id`
    - `nonconformity_id`: `$this->nonconformity_id`
    - `number`: `$this->number`
    - `type`: `$this->type`
    - `title`: `$this->title`
    - `description`: `$this->description`
    - `owner_id`: `$this->owner_id`
    - `due_date`: `$this->due_date->toDateString()`
    - `status`: `$this->status`
    - `completed_at`: `$this->completed_at?->toIso8601String()`
    - `completed_by`: `$this->completed_by`
    - `effectiveness_check_due_date`: `$this->effectiveness_check_due_date?->toDateString()`
    - `effectiveness_checked_at`: `$this->effectiveness_checked_at?->toIso8601String()`
    - `effectiveness_checked_by`: `$this->effectiveness_checked_by`
    - `effectiveness_result`: `$this->effectiveness_result`
    - `effectiveness_notes`: `$this->effectiveness_notes`
    - `is_overdue`: `$this->isOverdue()`
    - `root_cause_analysis_id`: `$this->root_cause_analysis_id`
    - `follow_up_of_id`: `$this->follow_up_of_id`
    - `implementation_notes`: `$this->implementation_notes`
    - `verification_criteria`: `$this->verification_criteria`
    - `verification_delay_days`: `$this->verification_delay_days`
    - `is_verification_overdue`: `$this->isVerificationOverdue()`
    - `evidence`: `EvidenceResource::collection($this->whenLoaded('evidence'))`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Quality\Http\Resources\RcaAnalysisResource`**:
    - `id`: `$this->id`
    - `nonconformity_id`: `$this->nonconformity_id`
    - `method`: `$this->method`
    - `problem_statement`: `$this->problem_statement`
    - `root_cause`: `$this->root_cause`
    - `verification_notes`: `$this->verification_notes`
    - `content`: `$this->content`
    - `status`: `$this->status`
    - `created_by`: `$this->created_by`
    - `concluded_at`: `$this->concluded_at?->toIso8601String()`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Quality\Http\Resources\EvidenceResource`**:
    - `id`: `$this->id`
    - `nonconformity_id`: `$this->nonconformity_id`
    - `capa_action_id`: `$this->capa_action_id`
    - `kind`: `$this->kind`
    - `original_name`: `$this->original_name`
    - `mime_type`: `$this->mime_type`
    - `size_bytes`: `$this->size_bytes`
    - `caption`: `$this->caption`
    - `is_image`: `$this->isImage()`
    - `uploaded_by`: `$this->uploaded_by`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `file_url`: `"/api/v1/quality/evidence/{$this->id}/file"`
  - **Nested Resource `Modules\Quality\Http\Resources\NonconformityEventResource`**:
    - `id`: `$this->id`
    - `event`: `$this->event`
    - `from_status`: `$this->from_status`
    - `to_status`: `$this->to_status`
    - `actor_id`: `$this->actor_id`
    - `payload`: `$this->payload`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', QmsNonconformity::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/quality/nonconformities`

- **Route Name**: `api.v1.quality.nonconformities.store`
- **Action**: `Modules\Quality\Http\Controllers\NonconformityController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Quality\Http\Requests\NonconformityRequest`
  - **Regole**:
    - `__raw__`: `$rules = $this->forMethod(['title' => ['required', 'string', 'max:190'], 'description' => ['nullable', 'string', 'max:4000'], 'severity' => ['nullable', Rule::in(QmsNonconformity::Severities)], 'priority' => ['nullable', Rule::in(QmsNonconformity::Priorities)], 'department' => ['nullable', 'string', 'max:120'], 'due_date' => ['nullable', 'date_format:Y-m-d'], 'owner_id' => ['nullable', 'uuid', $this->member()], 'contact_id' => ['nullable', 'uuid', $this->ownRow('contacts')], 'product_id' => ['nullable', 'uuid', $this->ownEntity('products')], 'stock_lot_id' => ['nullable', 'uuid', $this->ownEntity('stock_lots')], 'lot_number' => ['nullable', 'string', 'max:80'], 'purchase_order_id' => ['nullable', 'uuid', $this->ownEntity('purchase_orders')], 'sales_order_id' => ['nullable', 'uuid', $this->ownEntity('sales_orders')], 'production_order_id' => ['nullable', 'uuid', $this->ownEntity('mfg_production_orders')], 'inspection_plan_id' => ['nullable', 'uuid', $this->ownEntity('mfg_quality_plans')], 'containment_action' => ['nullable', 'string', 'max:4000'], 'containment_type' => ['nullable', Rule::in(QmsNonconformity::ContainmentTypes)], 'affected_quantity' => ['nullable', 'numeric', 'min:0', 'max:99999999999'], 'blocked_quantity' => ['nullable', 'numeric', 'min:0', 'max:99999999999'], 'non_quality_cost' => ['nullable', 'numeric', 'min:0', 'max:99999999999'], 'cost_currency' => ['nullable', 'string', 'size:3']]);
if ($this->isMethod('PUT')) {
    $rules['root_cause'] = ['sometimes', 'nullable', 'string', 'max:4000'];
    return $rules;
}
return $rules + ['source' => ['required', Rule::in(QmsNonconformity::Sources)], 'detected_at' => ['nullable', 'date_format:Y-m-d'], 'mfg_non_conformance_id' => ['nullable', 'uuid']];`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Quality\Http\Resources\NonconformityResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `source`: `$this->source`
  - `severity`: `$this->severity`
  - `status`: `$this->status`
  - `detected_at`: `$this->detected_at->toDateString()`
  - `detected_by`: `$this->detected_by`
  - `owner_id`: `$this->owner_id`
  - `contact_id`: `$this->contact_id`
  - `mfg_non_conformance_id`: `$this->mfg_non_conformance_id`
  - `audit_finding_id`: `$this->audit_finding_id`
  - `containment_action`: `$this->containment_action`
  - `root_cause`: `$this->root_cause`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `closed_by`: `$this->closed_by`
  - `closure_notes`: `$this->closure_notes`
  - `priority`: `$this->priority`
  - `department`: `$this->department`
  - `due_date`: `$this->due_date?->toDateString()`
  - `is_overdue`: `$this->due_date !== null && $this->isOpen() && $this->due_date->endOfDay()->isPast()`
  - `product_id`: `$this->product_id`
  - `stock_lot_id`: `$this->stock_lot_id`
  - `lot_number`: `$this->lot_number`
  - `purchase_order_id`: `$this->purchase_order_id`
  - `sales_order_id`: `$this->sales_order_id`
  - `production_order_id`: `$this->production_order_id`
  - `inspection_plan_id`: `$this->inspection_plan_id`
  - `affected_quantity`: `$this->affected_quantity`
  - `blocked_quantity`: `$this->blocked_quantity`
  - `containment_type`: `$this->containment_type`
  - `containment_completed_at`: `$this->containment_completed_at?->toIso8601String()`
  - `non_quality_cost`: `$this->non_quality_cost`
  - `cost_currency`: `$this->cost_currency`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - `capa_actions`: `CapaResource::collection($this->whenLoaded('capaActions'))`
  - `rca_analyses`: `RcaAnalysisResource::collection($this->whenLoaded('rcaAnalyses'))`
  - `evidence`: `EvidenceResource::collection($this->whenLoaded('evidence'))`
  - `events`: `NonconformityEventResource::collection($this->whenLoaded('events'))`
  - **Nested Resource `Modules\Quality\Http\Resources\CapaResource`**:
    - `id`: `$this->id`
    - `nonconformity_id`: `$this->nonconformity_id`
    - `number`: `$this->number`
    - `type`: `$this->type`
    - `title`: `$this->title`
    - `description`: `$this->description`
    - `owner_id`: `$this->owner_id`
    - `due_date`: `$this->due_date->toDateString()`
    - `status`: `$this->status`
    - `completed_at`: `$this->completed_at?->toIso8601String()`
    - `completed_by`: `$this->completed_by`
    - `effectiveness_check_due_date`: `$this->effectiveness_check_due_date?->toDateString()`
    - `effectiveness_checked_at`: `$this->effectiveness_checked_at?->toIso8601String()`
    - `effectiveness_checked_by`: `$this->effectiveness_checked_by`
    - `effectiveness_result`: `$this->effectiveness_result`
    - `effectiveness_notes`: `$this->effectiveness_notes`
    - `is_overdue`: `$this->isOverdue()`
    - `root_cause_analysis_id`: `$this->root_cause_analysis_id`
    - `follow_up_of_id`: `$this->follow_up_of_id`
    - `implementation_notes`: `$this->implementation_notes`
    - `verification_criteria`: `$this->verification_criteria`
    - `verification_delay_days`: `$this->verification_delay_days`
    - `is_verification_overdue`: `$this->isVerificationOverdue()`
    - `evidence`: `EvidenceResource::collection($this->whenLoaded('evidence'))`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Quality\Http\Resources\RcaAnalysisResource`**:
    - `id`: `$this->id`
    - `nonconformity_id`: `$this->nonconformity_id`
    - `method`: `$this->method`
    - `problem_statement`: `$this->problem_statement`
    - `root_cause`: `$this->root_cause`
    - `verification_notes`: `$this->verification_notes`
    - `content`: `$this->content`
    - `status`: `$this->status`
    - `created_by`: `$this->created_by`
    - `concluded_at`: `$this->concluded_at?->toIso8601String()`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Quality\Http\Resources\EvidenceResource`**:
    - `id`: `$this->id`
    - `nonconformity_id`: `$this->nonconformity_id`
    - `capa_action_id`: `$this->capa_action_id`
    - `kind`: `$this->kind`
    - `original_name`: `$this->original_name`
    - `mime_type`: `$this->mime_type`
    - `size_bytes`: `$this->size_bytes`
    - `caption`: `$this->caption`
    - `is_image`: `$this->isImage()`
    - `uploaded_by`: `$this->uploaded_by`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `file_url`: `"/api/v1/quality/evidence/{$this->id}/file"`
  - **Nested Resource `Modules\Quality\Http\Resources\NonconformityEventResource`**:
    - `id`: `$this->id`
    - `event`: `$this->event`
    - `from_status`: `$this->from_status`
    - `to_status`: `$this->to_status`
    - `actor_id`: `$this->actor_id`
    - `payload`: `$this->payload`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', QmsNonconformity::class`
- **Service / Action Calls**: `$this->nonconformities->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/quality/nonconformities/{id}`

- **Route Name**: `api.v1.quality.nonconformities.show`
- **Action**: `Modules\Quality\Http\Controllers\NonconformityController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Quality\Http\Resources\NonconformityResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `source`: `$this->source`
  - `severity`: `$this->severity`
  - `status`: `$this->status`
  - `detected_at`: `$this->detected_at->toDateString()`
  - `detected_by`: `$this->detected_by`
  - `owner_id`: `$this->owner_id`
  - `contact_id`: `$this->contact_id`
  - `mfg_non_conformance_id`: `$this->mfg_non_conformance_id`
  - `audit_finding_id`: `$this->audit_finding_id`
  - `containment_action`: `$this->containment_action`
  - `root_cause`: `$this->root_cause`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `closed_by`: `$this->closed_by`
  - `closure_notes`: `$this->closure_notes`
  - `priority`: `$this->priority`
  - `department`: `$this->department`
  - `due_date`: `$this->due_date?->toDateString()`
  - `is_overdue`: `$this->due_date !== null && $this->isOpen() && $this->due_date->endOfDay()->isPast()`
  - `product_id`: `$this->product_id`
  - `stock_lot_id`: `$this->stock_lot_id`
  - `lot_number`: `$this->lot_number`
  - `purchase_order_id`: `$this->purchase_order_id`
  - `sales_order_id`: `$this->sales_order_id`
  - `production_order_id`: `$this->production_order_id`
  - `inspection_plan_id`: `$this->inspection_plan_id`
  - `affected_quantity`: `$this->affected_quantity`
  - `blocked_quantity`: `$this->blocked_quantity`
  - `containment_type`: `$this->containment_type`
  - `containment_completed_at`: `$this->containment_completed_at?->toIso8601String()`
  - `non_quality_cost`: `$this->non_quality_cost`
  - `cost_currency`: `$this->cost_currency`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - `capa_actions`: `CapaResource::collection($this->whenLoaded('capaActions'))`
  - `rca_analyses`: `RcaAnalysisResource::collection($this->whenLoaded('rcaAnalyses'))`
  - `evidence`: `EvidenceResource::collection($this->whenLoaded('evidence'))`
  - `events`: `NonconformityEventResource::collection($this->whenLoaded('events'))`
  - **Nested Resource `Modules\Quality\Http\Resources\CapaResource`**:
    - `id`: `$this->id`
    - `nonconformity_id`: `$this->nonconformity_id`
    - `number`: `$this->number`
    - `type`: `$this->type`
    - `title`: `$this->title`
    - `description`: `$this->description`
    - `owner_id`: `$this->owner_id`
    - `due_date`: `$this->due_date->toDateString()`
    - `status`: `$this->status`
    - `completed_at`: `$this->completed_at?->toIso8601String()`
    - `completed_by`: `$this->completed_by`
    - `effectiveness_check_due_date`: `$this->effectiveness_check_due_date?->toDateString()`
    - `effectiveness_checked_at`: `$this->effectiveness_checked_at?->toIso8601String()`
    - `effectiveness_checked_by`: `$this->effectiveness_checked_by`
    - `effectiveness_result`: `$this->effectiveness_result`
    - `effectiveness_notes`: `$this->effectiveness_notes`
    - `is_overdue`: `$this->isOverdue()`
    - `root_cause_analysis_id`: `$this->root_cause_analysis_id`
    - `follow_up_of_id`: `$this->follow_up_of_id`
    - `implementation_notes`: `$this->implementation_notes`
    - `verification_criteria`: `$this->verification_criteria`
    - `verification_delay_days`: `$this->verification_delay_days`
    - `is_verification_overdue`: `$this->isVerificationOverdue()`
    - `evidence`: `EvidenceResource::collection($this->whenLoaded('evidence'))`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Quality\Http\Resources\RcaAnalysisResource`**:
    - `id`: `$this->id`
    - `nonconformity_id`: `$this->nonconformity_id`
    - `method`: `$this->method`
    - `problem_statement`: `$this->problem_statement`
    - `root_cause`: `$this->root_cause`
    - `verification_notes`: `$this->verification_notes`
    - `content`: `$this->content`
    - `status`: `$this->status`
    - `created_by`: `$this->created_by`
    - `concluded_at`: `$this->concluded_at?->toIso8601String()`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Quality\Http\Resources\EvidenceResource`**:
    - `id`: `$this->id`
    - `nonconformity_id`: `$this->nonconformity_id`
    - `capa_action_id`: `$this->capa_action_id`
    - `kind`: `$this->kind`
    - `original_name`: `$this->original_name`
    - `mime_type`: `$this->mime_type`
    - `size_bytes`: `$this->size_bytes`
    - `caption`: `$this->caption`
    - `is_image`: `$this->isImage()`
    - `uploaded_by`: `$this->uploaded_by`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `file_url`: `"/api/v1/quality/evidence/{$this->id}/file"`
  - **Nested Resource `Modules\Quality\Http\Resources\NonconformityEventResource`**:
    - `id`: `$this->id`
    - `event`: `$this->event`
    - `from_status`: `$this->from_status`
    - `to_status`: `$this->to_status`
    - `actor_id`: `$this->actor_id`
    - `payload`: `$this->payload`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $nonconformity`
- **Eager Loading (`with`/`load`)**: `['capaActions.evidence', 'rcaAnalyses', 'evidence', 'events']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/quality/nonconformities/{id}`

- **Route Name**: `api.v1.quality.nonconformities.update`
- **Action**: `Modules\Quality\Http\Controllers\NonconformityController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Quality\Http\Requests\NonconformityRequest`
  - **Regole**:
    - `__raw__`: `$rules = $this->forMethod(['title' => ['required', 'string', 'max:190'], 'description' => ['nullable', 'string', 'max:4000'], 'severity' => ['nullable', Rule::in(QmsNonconformity::Severities)], 'priority' => ['nullable', Rule::in(QmsNonconformity::Priorities)], 'department' => ['nullable', 'string', 'max:120'], 'due_date' => ['nullable', 'date_format:Y-m-d'], 'owner_id' => ['nullable', 'uuid', $this->member()], 'contact_id' => ['nullable', 'uuid', $this->ownRow('contacts')], 'product_id' => ['nullable', 'uuid', $this->ownEntity('products')], 'stock_lot_id' => ['nullable', 'uuid', $this->ownEntity('stock_lots')], 'lot_number' => ['nullable', 'string', 'max:80'], 'purchase_order_id' => ['nullable', 'uuid', $this->ownEntity('purchase_orders')], 'sales_order_id' => ['nullable', 'uuid', $this->ownEntity('sales_orders')], 'production_order_id' => ['nullable', 'uuid', $this->ownEntity('mfg_production_orders')], 'inspection_plan_id' => ['nullable', 'uuid', $this->ownEntity('mfg_quality_plans')], 'containment_action' => ['nullable', 'string', 'max:4000'], 'containment_type' => ['nullable', Rule::in(QmsNonconformity::ContainmentTypes)], 'affected_quantity' => ['nullable', 'numeric', 'min:0', 'max:99999999999'], 'blocked_quantity' => ['nullable', 'numeric', 'min:0', 'max:99999999999'], 'non_quality_cost' => ['nullable', 'numeric', 'min:0', 'max:99999999999'], 'cost_currency' => ['nullable', 'string', 'size:3']]);
if ($this->isMethod('PUT')) {
    $rules['root_cause'] = ['sometimes', 'nullable', 'string', 'max:4000'];
    return $rules;
}
return $rules + ['source' => ['required', Rule::in(QmsNonconformity::Sources)], 'detected_at' => ['nullable', 'date_format:Y-m-d'], 'mfg_non_conformance_id' => ['nullable', 'uuid']];`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Quality\Http\Resources\NonconformityResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `source`: `$this->source`
  - `severity`: `$this->severity`
  - `status`: `$this->status`
  - `detected_at`: `$this->detected_at->toDateString()`
  - `detected_by`: `$this->detected_by`
  - `owner_id`: `$this->owner_id`
  - `contact_id`: `$this->contact_id`
  - `mfg_non_conformance_id`: `$this->mfg_non_conformance_id`
  - `audit_finding_id`: `$this->audit_finding_id`
  - `containment_action`: `$this->containment_action`
  - `root_cause`: `$this->root_cause`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `closed_by`: `$this->closed_by`
  - `closure_notes`: `$this->closure_notes`
  - `priority`: `$this->priority`
  - `department`: `$this->department`
  - `due_date`: `$this->due_date?->toDateString()`
  - `is_overdue`: `$this->due_date !== null && $this->isOpen() && $this->due_date->endOfDay()->isPast()`
  - `product_id`: `$this->product_id`
  - `stock_lot_id`: `$this->stock_lot_id`
  - `lot_number`: `$this->lot_number`
  - `purchase_order_id`: `$this->purchase_order_id`
  - `sales_order_id`: `$this->sales_order_id`
  - `production_order_id`: `$this->production_order_id`
  - `inspection_plan_id`: `$this->inspection_plan_id`
  - `affected_quantity`: `$this->affected_quantity`
  - `blocked_quantity`: `$this->blocked_quantity`
  - `containment_type`: `$this->containment_type`
  - `containment_completed_at`: `$this->containment_completed_at?->toIso8601String()`
  - `non_quality_cost`: `$this->non_quality_cost`
  - `cost_currency`: `$this->cost_currency`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - `capa_actions`: `CapaResource::collection($this->whenLoaded('capaActions'))`
  - `rca_analyses`: `RcaAnalysisResource::collection($this->whenLoaded('rcaAnalyses'))`
  - `evidence`: `EvidenceResource::collection($this->whenLoaded('evidence'))`
  - `events`: `NonconformityEventResource::collection($this->whenLoaded('events'))`
  - **Nested Resource `Modules\Quality\Http\Resources\CapaResource`**:
    - `id`: `$this->id`
    - `nonconformity_id`: `$this->nonconformity_id`
    - `number`: `$this->number`
    - `type`: `$this->type`
    - `title`: `$this->title`
    - `description`: `$this->description`
    - `owner_id`: `$this->owner_id`
    - `due_date`: `$this->due_date->toDateString()`
    - `status`: `$this->status`
    - `completed_at`: `$this->completed_at?->toIso8601String()`
    - `completed_by`: `$this->completed_by`
    - `effectiveness_check_due_date`: `$this->effectiveness_check_due_date?->toDateString()`
    - `effectiveness_checked_at`: `$this->effectiveness_checked_at?->toIso8601String()`
    - `effectiveness_checked_by`: `$this->effectiveness_checked_by`
    - `effectiveness_result`: `$this->effectiveness_result`
    - `effectiveness_notes`: `$this->effectiveness_notes`
    - `is_overdue`: `$this->isOverdue()`
    - `root_cause_analysis_id`: `$this->root_cause_analysis_id`
    - `follow_up_of_id`: `$this->follow_up_of_id`
    - `implementation_notes`: `$this->implementation_notes`
    - `verification_criteria`: `$this->verification_criteria`
    - `verification_delay_days`: `$this->verification_delay_days`
    - `is_verification_overdue`: `$this->isVerificationOverdue()`
    - `evidence`: `EvidenceResource::collection($this->whenLoaded('evidence'))`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Quality\Http\Resources\RcaAnalysisResource`**:
    - `id`: `$this->id`
    - `nonconformity_id`: `$this->nonconformity_id`
    - `method`: `$this->method`
    - `problem_statement`: `$this->problem_statement`
    - `root_cause`: `$this->root_cause`
    - `verification_notes`: `$this->verification_notes`
    - `content`: `$this->content`
    - `status`: `$this->status`
    - `created_by`: `$this->created_by`
    - `concluded_at`: `$this->concluded_at?->toIso8601String()`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Quality\Http\Resources\EvidenceResource`**:
    - `id`: `$this->id`
    - `nonconformity_id`: `$this->nonconformity_id`
    - `capa_action_id`: `$this->capa_action_id`
    - `kind`: `$this->kind`
    - `original_name`: `$this->original_name`
    - `mime_type`: `$this->mime_type`
    - `size_bytes`: `$this->size_bytes`
    - `caption`: `$this->caption`
    - `is_image`: `$this->isImage()`
    - `uploaded_by`: `$this->uploaded_by`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `file_url`: `"/api/v1/quality/evidence/{$this->id}/file"`
  - **Nested Resource `Modules\Quality\Http\Resources\NonconformityEventResource`**:
    - `id`: `$this->id`
    - `event`: `$this->event`
    - `from_status`: `$this->from_status`
    - `to_status`: `$this->to_status`
    - `actor_id`: `$this->actor_id`
    - `payload`: `$this->payload`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $nonconformity`
- **Service / Action Calls**: `$this->nonconformities->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/quality/nonconformities/{id}/analyses`

- **Route Name**: `api.v1.quality.analyses.index`
- **Action**: `Modules\Quality\Http\Controllers\RcaController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `method`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Quality\Http\Resources\RcaAnalysisResource`
  - `id`: `$this->id`
  - `nonconformity_id`: `$this->nonconformity_id`
  - `method`: `$this->method`
  - `problem_statement`: `$this->problem_statement`
  - `root_cause`: `$this->root_cause`
  - `verification_notes`: `$this->verification_notes`
  - `content`: `$this->content`
  - `status`: `$this->status`
  - `created_by`: `$this->created_by`
  - `concluded_at`: `$this->concluded_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $nonconformity`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/quality/nonconformities/{id}/analyses`

- **Route Name**: `api.v1.quality.analyses.store`
- **Action**: `Modules\Quality\Http\Controllers\RcaController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Quality\Http\Requests\RcaAnalysisRequest`
  - **Regole**:
    - `__raw__`: `$base = ['problem_statement' => ['required', 'string', 'max:1000'], 'root_cause' => ['nullable', 'string', 'max:4000'], 'verification_notes' => ['nullable', 'string', 'max:4000']];
if ($this->isMethod('PUT')) {
    $analysis = QmsRcaAnalysis::query()->find((string) $this->route('analysisId'));
    $method = $analysis->method ?? '';
    return array_map(static fn(array $rule): array => ['sometimes', ...$rule], $base) + array_map(static fn(array $rule): array => $rule[0] === 'required' ? ['sometimes', ...array_slice($rule, 1)] : $rule, RcaContent::rules($method));
}
$method = (string) $this->input('method');
return ['method' => ['required', Rule::in(QmsRcaAnalysis::Methods)]] + $base + RcaContent::rules($method);`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Quality\Http\Resources\RcaAnalysisResource`
  - `id`: `$this->id`
  - `nonconformity_id`: `$this->nonconformity_id`
  - `method`: `$this->method`
  - `problem_statement`: `$this->problem_statement`
  - `root_cause`: `$this->root_cause`
  - `verification_notes`: `$this->verification_notes`
  - `content`: `$this->content`
  - `status`: `$this->status`
  - `created_by`: `$this->created_by`
  - `concluded_at`: `$this->concluded_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $nonconformity`
- **Service / Action Calls**: `$this->analyses->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/quality/nonconformities/{id}/cancel`

- **Route Name**: `api.v1.quality.nonconformities.cancel`
- **Action**: `Modules\Quality\Http\Controllers\NonconformityController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `reason`: `['required', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Quality\Http\Resources\NonconformityResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `source`: `$this->source`
  - `severity`: `$this->severity`
  - `status`: `$this->status`
  - `detected_at`: `$this->detected_at->toDateString()`
  - `detected_by`: `$this->detected_by`
  - `owner_id`: `$this->owner_id`
  - `contact_id`: `$this->contact_id`
  - `mfg_non_conformance_id`: `$this->mfg_non_conformance_id`
  - `audit_finding_id`: `$this->audit_finding_id`
  - `containment_action`: `$this->containment_action`
  - `root_cause`: `$this->root_cause`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `closed_by`: `$this->closed_by`
  - `closure_notes`: `$this->closure_notes`
  - `priority`: `$this->priority`
  - `department`: `$this->department`
  - `due_date`: `$this->due_date?->toDateString()`
  - `is_overdue`: `$this->due_date !== null && $this->isOpen() && $this->due_date->endOfDay()->isPast()`
  - `product_id`: `$this->product_id`
  - `stock_lot_id`: `$this->stock_lot_id`
  - `lot_number`: `$this->lot_number`
  - `purchase_order_id`: `$this->purchase_order_id`
  - `sales_order_id`: `$this->sales_order_id`
  - `production_order_id`: `$this->production_order_id`
  - `inspection_plan_id`: `$this->inspection_plan_id`
  - `affected_quantity`: `$this->affected_quantity`
  - `blocked_quantity`: `$this->blocked_quantity`
  - `containment_type`: `$this->containment_type`
  - `containment_completed_at`: `$this->containment_completed_at?->toIso8601String()`
  - `non_quality_cost`: `$this->non_quality_cost`
  - `cost_currency`: `$this->cost_currency`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - `capa_actions`: `CapaResource::collection($this->whenLoaded('capaActions'))`
  - `rca_analyses`: `RcaAnalysisResource::collection($this->whenLoaded('rcaAnalyses'))`
  - `evidence`: `EvidenceResource::collection($this->whenLoaded('evidence'))`
  - `events`: `NonconformityEventResource::collection($this->whenLoaded('events'))`
  - **Nested Resource `Modules\Quality\Http\Resources\CapaResource`**:
    - `id`: `$this->id`
    - `nonconformity_id`: `$this->nonconformity_id`
    - `number`: `$this->number`
    - `type`: `$this->type`
    - `title`: `$this->title`
    - `description`: `$this->description`
    - `owner_id`: `$this->owner_id`
    - `due_date`: `$this->due_date->toDateString()`
    - `status`: `$this->status`
    - `completed_at`: `$this->completed_at?->toIso8601String()`
    - `completed_by`: `$this->completed_by`
    - `effectiveness_check_due_date`: `$this->effectiveness_check_due_date?->toDateString()`
    - `effectiveness_checked_at`: `$this->effectiveness_checked_at?->toIso8601String()`
    - `effectiveness_checked_by`: `$this->effectiveness_checked_by`
    - `effectiveness_result`: `$this->effectiveness_result`
    - `effectiveness_notes`: `$this->effectiveness_notes`
    - `is_overdue`: `$this->isOverdue()`
    - `root_cause_analysis_id`: `$this->root_cause_analysis_id`
    - `follow_up_of_id`: `$this->follow_up_of_id`
    - `implementation_notes`: `$this->implementation_notes`
    - `verification_criteria`: `$this->verification_criteria`
    - `verification_delay_days`: `$this->verification_delay_days`
    - `is_verification_overdue`: `$this->isVerificationOverdue()`
    - `evidence`: `EvidenceResource::collection($this->whenLoaded('evidence'))`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Quality\Http\Resources\RcaAnalysisResource`**:
    - `id`: `$this->id`
    - `nonconformity_id`: `$this->nonconformity_id`
    - `method`: `$this->method`
    - `problem_statement`: `$this->problem_statement`
    - `root_cause`: `$this->root_cause`
    - `verification_notes`: `$this->verification_notes`
    - `content`: `$this->content`
    - `status`: `$this->status`
    - `created_by`: `$this->created_by`
    - `concluded_at`: `$this->concluded_at?->toIso8601String()`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Quality\Http\Resources\EvidenceResource`**:
    - `id`: `$this->id`
    - `nonconformity_id`: `$this->nonconformity_id`
    - `capa_action_id`: `$this->capa_action_id`
    - `kind`: `$this->kind`
    - `original_name`: `$this->original_name`
    - `mime_type`: `$this->mime_type`
    - `size_bytes`: `$this->size_bytes`
    - `caption`: `$this->caption`
    - `is_image`: `$this->isImage()`
    - `uploaded_by`: `$this->uploaded_by`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `file_url`: `"/api/v1/quality/evidence/{$this->id}/file"`
  - **Nested Resource `Modules\Quality\Http\Resources\NonconformityEventResource`**:
    - `id`: `$this->id`
    - `event`: `$this->event`
    - `from_status`: `$this->from_status`
    - `to_status`: `$this->to_status`
    - `actor_id`: `$this->actor_id`
    - `payload`: `$this->payload`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $nonconformity`
- **Service / Action Calls**: `$this->nonconformities->cancel()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/quality/nonconformities/{id}/close`

- **Route Name**: `api.v1.quality.nonconformities.close`
- **Action**: `Modules\Quality\Http\Controllers\NonconformityController@close`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `closure_notes`: `['nullable', 'string', 'max:4000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Quality\Http\Resources\NonconformityResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `source`: `$this->source`
  - `severity`: `$this->severity`
  - `status`: `$this->status`
  - `detected_at`: `$this->detected_at->toDateString()`
  - `detected_by`: `$this->detected_by`
  - `owner_id`: `$this->owner_id`
  - `contact_id`: `$this->contact_id`
  - `mfg_non_conformance_id`: `$this->mfg_non_conformance_id`
  - `audit_finding_id`: `$this->audit_finding_id`
  - `containment_action`: `$this->containment_action`
  - `root_cause`: `$this->root_cause`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `closed_by`: `$this->closed_by`
  - `closure_notes`: `$this->closure_notes`
  - `priority`: `$this->priority`
  - `department`: `$this->department`
  - `due_date`: `$this->due_date?->toDateString()`
  - `is_overdue`: `$this->due_date !== null && $this->isOpen() && $this->due_date->endOfDay()->isPast()`
  - `product_id`: `$this->product_id`
  - `stock_lot_id`: `$this->stock_lot_id`
  - `lot_number`: `$this->lot_number`
  - `purchase_order_id`: `$this->purchase_order_id`
  - `sales_order_id`: `$this->sales_order_id`
  - `production_order_id`: `$this->production_order_id`
  - `inspection_plan_id`: `$this->inspection_plan_id`
  - `affected_quantity`: `$this->affected_quantity`
  - `blocked_quantity`: `$this->blocked_quantity`
  - `containment_type`: `$this->containment_type`
  - `containment_completed_at`: `$this->containment_completed_at?->toIso8601String()`
  - `non_quality_cost`: `$this->non_quality_cost`
  - `cost_currency`: `$this->cost_currency`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - `capa_actions`: `CapaResource::collection($this->whenLoaded('capaActions'))`
  - `rca_analyses`: `RcaAnalysisResource::collection($this->whenLoaded('rcaAnalyses'))`
  - `evidence`: `EvidenceResource::collection($this->whenLoaded('evidence'))`
  - `events`: `NonconformityEventResource::collection($this->whenLoaded('events'))`
  - **Nested Resource `Modules\Quality\Http\Resources\CapaResource`**:
    - `id`: `$this->id`
    - `nonconformity_id`: `$this->nonconformity_id`
    - `number`: `$this->number`
    - `type`: `$this->type`
    - `title`: `$this->title`
    - `description`: `$this->description`
    - `owner_id`: `$this->owner_id`
    - `due_date`: `$this->due_date->toDateString()`
    - `status`: `$this->status`
    - `completed_at`: `$this->completed_at?->toIso8601String()`
    - `completed_by`: `$this->completed_by`
    - `effectiveness_check_due_date`: `$this->effectiveness_check_due_date?->toDateString()`
    - `effectiveness_checked_at`: `$this->effectiveness_checked_at?->toIso8601String()`
    - `effectiveness_checked_by`: `$this->effectiveness_checked_by`
    - `effectiveness_result`: `$this->effectiveness_result`
    - `effectiveness_notes`: `$this->effectiveness_notes`
    - `is_overdue`: `$this->isOverdue()`
    - `root_cause_analysis_id`: `$this->root_cause_analysis_id`
    - `follow_up_of_id`: `$this->follow_up_of_id`
    - `implementation_notes`: `$this->implementation_notes`
    - `verification_criteria`: `$this->verification_criteria`
    - `verification_delay_days`: `$this->verification_delay_days`
    - `is_verification_overdue`: `$this->isVerificationOverdue()`
    - `evidence`: `EvidenceResource::collection($this->whenLoaded('evidence'))`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Quality\Http\Resources\RcaAnalysisResource`**:
    - `id`: `$this->id`
    - `nonconformity_id`: `$this->nonconformity_id`
    - `method`: `$this->method`
    - `problem_statement`: `$this->problem_statement`
    - `root_cause`: `$this->root_cause`
    - `verification_notes`: `$this->verification_notes`
    - `content`: `$this->content`
    - `status`: `$this->status`
    - `created_by`: `$this->created_by`
    - `concluded_at`: `$this->concluded_at?->toIso8601String()`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Quality\Http\Resources\EvidenceResource`**:
    - `id`: `$this->id`
    - `nonconformity_id`: `$this->nonconformity_id`
    - `capa_action_id`: `$this->capa_action_id`
    - `kind`: `$this->kind`
    - `original_name`: `$this->original_name`
    - `mime_type`: `$this->mime_type`
    - `size_bytes`: `$this->size_bytes`
    - `caption`: `$this->caption`
    - `is_image`: `$this->isImage()`
    - `uploaded_by`: `$this->uploaded_by`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `file_url`: `"/api/v1/quality/evidence/{$this->id}/file"`
  - **Nested Resource `Modules\Quality\Http\Resources\NonconformityEventResource`**:
    - `id`: `$this->id`
    - `event`: `$this->event`
    - `from_status`: `$this->from_status`
    - `to_status`: `$this->to_status`
    - `actor_id`: `$this->actor_id`
    - `payload`: `$this->payload`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $nonconformity`
- **Service / Action Calls**: `$this->nonconformities->close()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/quality/nonconformities/{id}/complete-containment`

- **Route Name**: `api.v1.quality.nonconformities.complete-containment`
- **Action**: `Modules\Quality\Http\Controllers\NonconformityController@completeContainment`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Quality\Http\Resources\NonconformityResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `source`: `$this->source`
  - `severity`: `$this->severity`
  - `status`: `$this->status`
  - `detected_at`: `$this->detected_at->toDateString()`
  - `detected_by`: `$this->detected_by`
  - `owner_id`: `$this->owner_id`
  - `contact_id`: `$this->contact_id`
  - `mfg_non_conformance_id`: `$this->mfg_non_conformance_id`
  - `audit_finding_id`: `$this->audit_finding_id`
  - `containment_action`: `$this->containment_action`
  - `root_cause`: `$this->root_cause`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `closed_by`: `$this->closed_by`
  - `closure_notes`: `$this->closure_notes`
  - `priority`: `$this->priority`
  - `department`: `$this->department`
  - `due_date`: `$this->due_date?->toDateString()`
  - `is_overdue`: `$this->due_date !== null && $this->isOpen() && $this->due_date->endOfDay()->isPast()`
  - `product_id`: `$this->product_id`
  - `stock_lot_id`: `$this->stock_lot_id`
  - `lot_number`: `$this->lot_number`
  - `purchase_order_id`: `$this->purchase_order_id`
  - `sales_order_id`: `$this->sales_order_id`
  - `production_order_id`: `$this->production_order_id`
  - `inspection_plan_id`: `$this->inspection_plan_id`
  - `affected_quantity`: `$this->affected_quantity`
  - `blocked_quantity`: `$this->blocked_quantity`
  - `containment_type`: `$this->containment_type`
  - `containment_completed_at`: `$this->containment_completed_at?->toIso8601String()`
  - `non_quality_cost`: `$this->non_quality_cost`
  - `cost_currency`: `$this->cost_currency`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - `capa_actions`: `CapaResource::collection($this->whenLoaded('capaActions'))`
  - `rca_analyses`: `RcaAnalysisResource::collection($this->whenLoaded('rcaAnalyses'))`
  - `evidence`: `EvidenceResource::collection($this->whenLoaded('evidence'))`
  - `events`: `NonconformityEventResource::collection($this->whenLoaded('events'))`
  - **Nested Resource `Modules\Quality\Http\Resources\CapaResource`**:
    - `id`: `$this->id`
    - `nonconformity_id`: `$this->nonconformity_id`
    - `number`: `$this->number`
    - `type`: `$this->type`
    - `title`: `$this->title`
    - `description`: `$this->description`
    - `owner_id`: `$this->owner_id`
    - `due_date`: `$this->due_date->toDateString()`
    - `status`: `$this->status`
    - `completed_at`: `$this->completed_at?->toIso8601String()`
    - `completed_by`: `$this->completed_by`
    - `effectiveness_check_due_date`: `$this->effectiveness_check_due_date?->toDateString()`
    - `effectiveness_checked_at`: `$this->effectiveness_checked_at?->toIso8601String()`
    - `effectiveness_checked_by`: `$this->effectiveness_checked_by`
    - `effectiveness_result`: `$this->effectiveness_result`
    - `effectiveness_notes`: `$this->effectiveness_notes`
    - `is_overdue`: `$this->isOverdue()`
    - `root_cause_analysis_id`: `$this->root_cause_analysis_id`
    - `follow_up_of_id`: `$this->follow_up_of_id`
    - `implementation_notes`: `$this->implementation_notes`
    - `verification_criteria`: `$this->verification_criteria`
    - `verification_delay_days`: `$this->verification_delay_days`
    - `is_verification_overdue`: `$this->isVerificationOverdue()`
    - `evidence`: `EvidenceResource::collection($this->whenLoaded('evidence'))`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Quality\Http\Resources\RcaAnalysisResource`**:
    - `id`: `$this->id`
    - `nonconformity_id`: `$this->nonconformity_id`
    - `method`: `$this->method`
    - `problem_statement`: `$this->problem_statement`
    - `root_cause`: `$this->root_cause`
    - `verification_notes`: `$this->verification_notes`
    - `content`: `$this->content`
    - `status`: `$this->status`
    - `created_by`: `$this->created_by`
    - `concluded_at`: `$this->concluded_at?->toIso8601String()`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Quality\Http\Resources\EvidenceResource`**:
    - `id`: `$this->id`
    - `nonconformity_id`: `$this->nonconformity_id`
    - `capa_action_id`: `$this->capa_action_id`
    - `kind`: `$this->kind`
    - `original_name`: `$this->original_name`
    - `mime_type`: `$this->mime_type`
    - `size_bytes`: `$this->size_bytes`
    - `caption`: `$this->caption`
    - `is_image`: `$this->isImage()`
    - `uploaded_by`: `$this->uploaded_by`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `file_url`: `"/api/v1/quality/evidence/{$this->id}/file"`
  - **Nested Resource `Modules\Quality\Http\Resources\NonconformityEventResource`**:
    - `id`: `$this->id`
    - `event`: `$this->event`
    - `from_status`: `$this->from_status`
    - `to_status`: `$this->to_status`
    - `actor_id`: `$this->actor_id`
    - `payload`: `$this->payload`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $nonconformity`
- **Service / Action Calls**: `$this->nonconformities->completeContainment()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/quality/nonconformities/{id}/evidence`

- **Route Name**: `api.v1.quality.evidence.index`
- **Action**: `Modules\Quality\Http\Controllers\EvidenceController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Quality\Http\Resources\EvidenceResource`
  - `id`: `$this->id`
  - `nonconformity_id`: `$this->nonconformity_id`
  - `capa_action_id`: `$this->capa_action_id`
  - `kind`: `$this->kind`
  - `original_name`: `$this->original_name`
  - `mime_type`: `$this->mime_type`
  - `size_bytes`: `$this->size_bytes`
  - `caption`: `$this->caption`
  - `is_image`: `$this->isImage()`
  - `uploaded_by`: `$this->uploaded_by`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `file_url`: `"/api/v1/quality/evidence/{$this->id}/file"`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $nonconformity`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/quality/nonconformities/{id}/evidence`

- **Route Name**: `api.v1.quality.evidence.store`
- **Action**: `Modules\Quality\Http\Controllers\EvidenceController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `caption`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Quality\Http\Requests\EvidenceUploadRequest`
  - **Regole**:
    - `file`: `['required', 'file', 'max:10240', 'mimes:' . implode(',', QmsEvidence::Extensions)]`
    - `caption`: `['nullable', 'string', 'max:255']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Quality\Http\Resources\EvidenceResource`
  - `id`: `$this->id`
  - `nonconformity_id`: `$this->nonconformity_id`
  - `capa_action_id`: `$this->capa_action_id`
  - `kind`: `$this->kind`
  - `original_name`: `$this->original_name`
  - `mime_type`: `$this->mime_type`
  - `size_bytes`: `$this->size_bytes`
  - `caption`: `$this->caption`
  - `is_image`: `$this->isImage()`
  - `uploaded_by`: `$this->uploaded_by`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `file_url`: `"/api/v1/quality/evidence/{$this->id}/file"`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $nonconformity`
- **Service / Action Calls**: `$this->evidence->attachToNonconformity()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/quality/nonconformities/{id}/investigate`

- **Route Name**: `api.v1.quality.nonconformities.investigate`
- **Action**: `Modules\Quality\Http\Controllers\NonconformityController@investigate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `owner_id`: `['nullable', 'uuid', Rule::exists('tenant_user', 'user_id')->where('tenant_id', $this->tenantId())]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Quality\Http\Resources\NonconformityResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `source`: `$this->source`
  - `severity`: `$this->severity`
  - `status`: `$this->status`
  - `detected_at`: `$this->detected_at->toDateString()`
  - `detected_by`: `$this->detected_by`
  - `owner_id`: `$this->owner_id`
  - `contact_id`: `$this->contact_id`
  - `mfg_non_conformance_id`: `$this->mfg_non_conformance_id`
  - `audit_finding_id`: `$this->audit_finding_id`
  - `containment_action`: `$this->containment_action`
  - `root_cause`: `$this->root_cause`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `closed_by`: `$this->closed_by`
  - `closure_notes`: `$this->closure_notes`
  - `priority`: `$this->priority`
  - `department`: `$this->department`
  - `due_date`: `$this->due_date?->toDateString()`
  - `is_overdue`: `$this->due_date !== null && $this->isOpen() && $this->due_date->endOfDay()->isPast()`
  - `product_id`: `$this->product_id`
  - `stock_lot_id`: `$this->stock_lot_id`
  - `lot_number`: `$this->lot_number`
  - `purchase_order_id`: `$this->purchase_order_id`
  - `sales_order_id`: `$this->sales_order_id`
  - `production_order_id`: `$this->production_order_id`
  - `inspection_plan_id`: `$this->inspection_plan_id`
  - `affected_quantity`: `$this->affected_quantity`
  - `blocked_quantity`: `$this->blocked_quantity`
  - `containment_type`: `$this->containment_type`
  - `containment_completed_at`: `$this->containment_completed_at?->toIso8601String()`
  - `non_quality_cost`: `$this->non_quality_cost`
  - `cost_currency`: `$this->cost_currency`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - `capa_actions`: `CapaResource::collection($this->whenLoaded('capaActions'))`
  - `rca_analyses`: `RcaAnalysisResource::collection($this->whenLoaded('rcaAnalyses'))`
  - `evidence`: `EvidenceResource::collection($this->whenLoaded('evidence'))`
  - `events`: `NonconformityEventResource::collection($this->whenLoaded('events'))`
  - **Nested Resource `Modules\Quality\Http\Resources\CapaResource`**:
    - `id`: `$this->id`
    - `nonconformity_id`: `$this->nonconformity_id`
    - `number`: `$this->number`
    - `type`: `$this->type`
    - `title`: `$this->title`
    - `description`: `$this->description`
    - `owner_id`: `$this->owner_id`
    - `due_date`: `$this->due_date->toDateString()`
    - `status`: `$this->status`
    - `completed_at`: `$this->completed_at?->toIso8601String()`
    - `completed_by`: `$this->completed_by`
    - `effectiveness_check_due_date`: `$this->effectiveness_check_due_date?->toDateString()`
    - `effectiveness_checked_at`: `$this->effectiveness_checked_at?->toIso8601String()`
    - `effectiveness_checked_by`: `$this->effectiveness_checked_by`
    - `effectiveness_result`: `$this->effectiveness_result`
    - `effectiveness_notes`: `$this->effectiveness_notes`
    - `is_overdue`: `$this->isOverdue()`
    - `root_cause_analysis_id`: `$this->root_cause_analysis_id`
    - `follow_up_of_id`: `$this->follow_up_of_id`
    - `implementation_notes`: `$this->implementation_notes`
    - `verification_criteria`: `$this->verification_criteria`
    - `verification_delay_days`: `$this->verification_delay_days`
    - `is_verification_overdue`: `$this->isVerificationOverdue()`
    - `evidence`: `EvidenceResource::collection($this->whenLoaded('evidence'))`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Quality\Http\Resources\RcaAnalysisResource`**:
    - `id`: `$this->id`
    - `nonconformity_id`: `$this->nonconformity_id`
    - `method`: `$this->method`
    - `problem_statement`: `$this->problem_statement`
    - `root_cause`: `$this->root_cause`
    - `verification_notes`: `$this->verification_notes`
    - `content`: `$this->content`
    - `status`: `$this->status`
    - `created_by`: `$this->created_by`
    - `concluded_at`: `$this->concluded_at?->toIso8601String()`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Quality\Http\Resources\EvidenceResource`**:
    - `id`: `$this->id`
    - `nonconformity_id`: `$this->nonconformity_id`
    - `capa_action_id`: `$this->capa_action_id`
    - `kind`: `$this->kind`
    - `original_name`: `$this->original_name`
    - `mime_type`: `$this->mime_type`
    - `size_bytes`: `$this->size_bytes`
    - `caption`: `$this->caption`
    - `is_image`: `$this->isImage()`
    - `uploaded_by`: `$this->uploaded_by`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `file_url`: `"/api/v1/quality/evidence/{$this->id}/file"`
  - **Nested Resource `Modules\Quality\Http\Resources\NonconformityEventResource`**:
    - `id`: `$this->id`
    - `event`: `$this->event`
    - `from_status`: `$this->from_status`
    - `to_status`: `$this->to_status`
    - `actor_id`: `$this->actor_id`
    - `payload`: `$this->payload`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $nonconformity`
- **Service / Action Calls**: `$this->nonconformities->startInvestigation()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/quality/nonconformities/{id}/report`

- **Route Name**: `api.v1.quality.nonconformities.report`
- **Action**: `Modules\Quality\Http\Controllers\NonconformityController@report`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $nonconformity`
- **Service / Action Calls**: `$this->reports->pdf()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/quality/nonconformities/{id}/timeline`

- **Route Name**: `api.v1.quality.nonconformities.timeline`
- **Action**: `Modules\Quality\Http\Controllers\NonconformityController@timeline`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Quality\Http\Resources\NonconformityEventResource`
  - `id`: `$this->id`
  - `event`: `$this->event`
  - `from_status`: `$this->from_status`
  - `to_status`: `$this->to_status`
  - `actor_id`: `$this->actor_id`
  - `payload`: `$this->payload`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $nonconformity`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/quality/nonconformities/{id}/transition`

- **Route Name**: `api.v1.quality.nonconformities.transition`
- **Action**: `Modules\Quality\Http\Controllers\NonconformityController@transition`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Quality\Http\Requests\NonconformityTransitionRequest`
  - **Regole**:
    - `to`: `['required', 'string', Rule::in(array_values(array_unique(array_merge(...array_values(NonconformityService::Transitions)))))]`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Quality\Http\Resources\NonconformityResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `source`: `$this->source`
  - `severity`: `$this->severity`
  - `status`: `$this->status`
  - `detected_at`: `$this->detected_at->toDateString()`
  - `detected_by`: `$this->detected_by`
  - `owner_id`: `$this->owner_id`
  - `contact_id`: `$this->contact_id`
  - `mfg_non_conformance_id`: `$this->mfg_non_conformance_id`
  - `audit_finding_id`: `$this->audit_finding_id`
  - `containment_action`: `$this->containment_action`
  - `root_cause`: `$this->root_cause`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `closed_by`: `$this->closed_by`
  - `closure_notes`: `$this->closure_notes`
  - `priority`: `$this->priority`
  - `department`: `$this->department`
  - `due_date`: `$this->due_date?->toDateString()`
  - `is_overdue`: `$this->due_date !== null && $this->isOpen() && $this->due_date->endOfDay()->isPast()`
  - `product_id`: `$this->product_id`
  - `stock_lot_id`: `$this->stock_lot_id`
  - `lot_number`: `$this->lot_number`
  - `purchase_order_id`: `$this->purchase_order_id`
  - `sales_order_id`: `$this->sales_order_id`
  - `production_order_id`: `$this->production_order_id`
  - `inspection_plan_id`: `$this->inspection_plan_id`
  - `affected_quantity`: `$this->affected_quantity`
  - `blocked_quantity`: `$this->blocked_quantity`
  - `containment_type`: `$this->containment_type`
  - `containment_completed_at`: `$this->containment_completed_at?->toIso8601String()`
  - `non_quality_cost`: `$this->non_quality_cost`
  - `cost_currency`: `$this->cost_currency`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - `capa_actions`: `CapaResource::collection($this->whenLoaded('capaActions'))`
  - `rca_analyses`: `RcaAnalysisResource::collection($this->whenLoaded('rcaAnalyses'))`
  - `evidence`: `EvidenceResource::collection($this->whenLoaded('evidence'))`
  - `events`: `NonconformityEventResource::collection($this->whenLoaded('events'))`
  - **Nested Resource `Modules\Quality\Http\Resources\CapaResource`**:
    - `id`: `$this->id`
    - `nonconformity_id`: `$this->nonconformity_id`
    - `number`: `$this->number`
    - `type`: `$this->type`
    - `title`: `$this->title`
    - `description`: `$this->description`
    - `owner_id`: `$this->owner_id`
    - `due_date`: `$this->due_date->toDateString()`
    - `status`: `$this->status`
    - `completed_at`: `$this->completed_at?->toIso8601String()`
    - `completed_by`: `$this->completed_by`
    - `effectiveness_check_due_date`: `$this->effectiveness_check_due_date?->toDateString()`
    - `effectiveness_checked_at`: `$this->effectiveness_checked_at?->toIso8601String()`
    - `effectiveness_checked_by`: `$this->effectiveness_checked_by`
    - `effectiveness_result`: `$this->effectiveness_result`
    - `effectiveness_notes`: `$this->effectiveness_notes`
    - `is_overdue`: `$this->isOverdue()`
    - `root_cause_analysis_id`: `$this->root_cause_analysis_id`
    - `follow_up_of_id`: `$this->follow_up_of_id`
    - `implementation_notes`: `$this->implementation_notes`
    - `verification_criteria`: `$this->verification_criteria`
    - `verification_delay_days`: `$this->verification_delay_days`
    - `is_verification_overdue`: `$this->isVerificationOverdue()`
    - `evidence`: `EvidenceResource::collection($this->whenLoaded('evidence'))`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Quality\Http\Resources\RcaAnalysisResource`**:
    - `id`: `$this->id`
    - `nonconformity_id`: `$this->nonconformity_id`
    - `method`: `$this->method`
    - `problem_statement`: `$this->problem_statement`
    - `root_cause`: `$this->root_cause`
    - `verification_notes`: `$this->verification_notes`
    - `content`: `$this->content`
    - `status`: `$this->status`
    - `created_by`: `$this->created_by`
    - `concluded_at`: `$this->concluded_at?->toIso8601String()`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Quality\Http\Resources\EvidenceResource`**:
    - `id`: `$this->id`
    - `nonconformity_id`: `$this->nonconformity_id`
    - `capa_action_id`: `$this->capa_action_id`
    - `kind`: `$this->kind`
    - `original_name`: `$this->original_name`
    - `mime_type`: `$this->mime_type`
    - `size_bytes`: `$this->size_bytes`
    - `caption`: `$this->caption`
    - `is_image`: `$this->isImage()`
    - `uploaded_by`: `$this->uploaded_by`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `file_url`: `"/api/v1/quality/evidence/{$this->id}/file"`
  - **Nested Resource `Modules\Quality\Http\Resources\NonconformityEventResource`**:
    - `id`: `$this->id`
    - `event`: `$this->event`
    - `from_status`: `$this->from_status`
    - `to_status`: `$this->to_status`
    - `actor_id`: `$this->actor_id`
    - `payload`: `$this->payload`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $nonconformity`
- **Service / Action Calls**: `$this->nonconformities->advance()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/quality/procedures`

- **Route Name**: `api.v1.quality.procedures.index`
- **Action**: `Modules\Quality\Http\Controllers\ProcedureController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `status`
  - `code`
  - `effective`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Quality\Http\Resources\ProcedureResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `version`: `$this->version`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `document_id`: `$this->document_id`
  - `owner_id`: `$this->owner_id`
  - `author_id`: `$this->author_id`
  - `status`: `$this->status`
  - `effective_date`: `$this->effective_date?->toDateString()`
  - `review_due_date`: `$this->review_due_date?->toDateString()`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `approved_by`: `$this->approved_by`
  - `rejected_at`: `$this->rejected_at?->toIso8601String()`
  - `rejected_by`: `$this->rejected_by`
  - `rejection_reason`: `$this->rejection_reason`
  - `workflow_instance_id`: `$this->workflow_instance_id`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', QmsProcedure::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/quality/procedures`

- **Route Name**: `api.v1.quality.procedures.store`
- **Action**: `Modules\Quality\Http\Controllers\ProcedureController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `code`: `['required', 'string', 'max:40']`
  - `title`: `['required', 'string', 'max:190']`
  - `description`: `['nullable', 'string', 'max:4000']`
  - `document_id`: `['nullable', 'uuid']`
  - `owner_id`: `['nullable', 'uuid', Rule::exists('tenant_user', 'user_id')->where('tenant_id', $this->tenantId())]`
  - `review_due_date`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Quality\Http\Resources\ProcedureResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `version`: `$this->version`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `document_id`: `$this->document_id`
  - `owner_id`: `$this->owner_id`
  - `author_id`: `$this->author_id`
  - `status`: `$this->status`
  - `effective_date`: `$this->effective_date?->toDateString()`
  - `review_due_date`: `$this->review_due_date?->toDateString()`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `approved_by`: `$this->approved_by`
  - `rejected_at`: `$this->rejected_at?->toIso8601String()`
  - `rejected_by`: `$this->rejected_by`
  - `rejection_reason`: `$this->rejection_reason`
  - `workflow_instance_id`: `$this->workflow_instance_id`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', QmsProcedure::class`
- **Service / Action Calls**: `$this->procedures->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/quality/procedures/{id}`

- **Route Name**: `api.v1.quality.procedures.show`
- **Action**: `Modules\Quality\Http\Controllers\ProcedureController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Quality\Http\Resources\ProcedureResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `version`: `$this->version`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `document_id`: `$this->document_id`
  - `owner_id`: `$this->owner_id`
  - `author_id`: `$this->author_id`
  - `status`: `$this->status`
  - `effective_date`: `$this->effective_date?->toDateString()`
  - `review_due_date`: `$this->review_due_date?->toDateString()`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `approved_by`: `$this->approved_by`
  - `rejected_at`: `$this->rejected_at?->toIso8601String()`
  - `rejected_by`: `$this->rejected_by`
  - `rejection_reason`: `$this->rejection_reason`
  - `workflow_instance_id`: `$this->workflow_instance_id`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $procedure`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/quality/procedures/{id}`

- **Route Name**: `api.v1.quality.procedures.update`
- **Action**: `Modules\Quality\Http\Controllers\ProcedureController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `title`: `['sometimes', 'string', 'max:190']`
  - `description`: `['sometimes', 'nullable', 'string', 'max:4000']`
  - `document_id`: `['sometimes', 'nullable', 'uuid']`
  - `owner_id`: `['sometimes', 'nullable', 'uuid', Rule::exists('tenant_user', 'user_id')->where('tenant_id', $this->tenantId())]`
  - `review_due_date`: `['sometimes', 'nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Quality\Http\Resources\ProcedureResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `version`: `$this->version`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `document_id`: `$this->document_id`
  - `owner_id`: `$this->owner_id`
  - `author_id`: `$this->author_id`
  - `status`: `$this->status`
  - `effective_date`: `$this->effective_date?->toDateString()`
  - `review_due_date`: `$this->review_due_date?->toDateString()`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `approved_by`: `$this->approved_by`
  - `rejected_at`: `$this->rejected_at?->toIso8601String()`
  - `rejected_by`: `$this->rejected_by`
  - `rejection_reason`: `$this->rejection_reason`
  - `workflow_instance_id`: `$this->workflow_instance_id`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $procedure`
- **Service / Action Calls**: `$this->procedures->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/quality/procedures/{id}/approve`

- **Route Name**: `api.v1.quality.procedures.approve`
- **Action**: `Modules\Quality\Http\Controllers\ProcedureController@approve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Quality\Http\Resources\ProcedureResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `version`: `$this->version`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `document_id`: `$this->document_id`
  - `owner_id`: `$this->owner_id`
  - `author_id`: `$this->author_id`
  - `status`: `$this->status`
  - `effective_date`: `$this->effective_date?->toDateString()`
  - `review_due_date`: `$this->review_due_date?->toDateString()`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `approved_by`: `$this->approved_by`
  - `rejected_at`: `$this->rejected_at?->toIso8601String()`
  - `rejected_by`: `$this->rejected_by`
  - `rejection_reason`: `$this->rejection_reason`
  - `workflow_instance_id`: `$this->workflow_instance_id`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'approve', $procedure`
- **Service / Action Calls**: `$this->procedures->approve()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/quality/procedures/{id}/obsolete`

- **Route Name**: `api.v1.quality.procedures.obsolete`
- **Action**: `Modules\Quality\Http\Controllers\ProcedureController@obsolete`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Quality\Http\Resources\ProcedureResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `version`: `$this->version`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `document_id`: `$this->document_id`
  - `owner_id`: `$this->owner_id`
  - `author_id`: `$this->author_id`
  - `status`: `$this->status`
  - `effective_date`: `$this->effective_date?->toDateString()`
  - `review_due_date`: `$this->review_due_date?->toDateString()`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `approved_by`: `$this->approved_by`
  - `rejected_at`: `$this->rejected_at?->toIso8601String()`
  - `rejected_by`: `$this->rejected_by`
  - `rejection_reason`: `$this->rejection_reason`
  - `workflow_instance_id`: `$this->workflow_instance_id`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'approve', $procedure`
- **Service / Action Calls**: `$this->procedures->makeObsolete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/quality/procedures/{id}/reject`

- **Route Name**: `api.v1.quality.procedures.reject`
- **Action**: `Modules\Quality\Http\Controllers\ProcedureController@reject`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `reason`: `['required', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Quality\Http\Resources\ProcedureResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `version`: `$this->version`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `document_id`: `$this->document_id`
  - `owner_id`: `$this->owner_id`
  - `author_id`: `$this->author_id`
  - `status`: `$this->status`
  - `effective_date`: `$this->effective_date?->toDateString()`
  - `review_due_date`: `$this->review_due_date?->toDateString()`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `approved_by`: `$this->approved_by`
  - `rejected_at`: `$this->rejected_at?->toIso8601String()`
  - `rejected_by`: `$this->rejected_by`
  - `rejection_reason`: `$this->rejection_reason`
  - `workflow_instance_id`: `$this->workflow_instance_id`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'approve', $procedure`
- **Service / Action Calls**: `$this->procedures->reject()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/quality/procedures/{id}/revise`

- **Route Name**: `api.v1.quality.procedures.revise`
- **Action**: `Modules\Quality\Http\Controllers\ProcedureController@revise`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Quality\Http\Resources\ProcedureResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `version`: `$this->version`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `document_id`: `$this->document_id`
  - `owner_id`: `$this->owner_id`
  - `author_id`: `$this->author_id`
  - `status`: `$this->status`
  - `effective_date`: `$this->effective_date?->toDateString()`
  - `review_due_date`: `$this->review_due_date?->toDateString()`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `approved_by`: `$this->approved_by`
  - `rejected_at`: `$this->rejected_at?->toIso8601String()`
  - `rejected_by`: `$this->rejected_by`
  - `rejection_reason`: `$this->rejection_reason`
  - `workflow_instance_id`: `$this->workflow_instance_id`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $procedure`
- **Service / Action Calls**: `$this->procedures->revise()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/quality/procedures/{id}/submit`

- **Route Name**: `api.v1.quality.procedures.submit`
- **Action**: `Modules\Quality\Http\Controllers\ProcedureController@submit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Quality\Http\Resources\ProcedureResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `version`: `$this->version`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `document_id`: `$this->document_id`
  - `owner_id`: `$this->owner_id`
  - `author_id`: `$this->author_id`
  - `status`: `$this->status`
  - `effective_date`: `$this->effective_date?->toDateString()`
  - `review_due_date`: `$this->review_due_date?->toDateString()`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `approved_by`: `$this->approved_by`
  - `rejected_at`: `$this->rejected_at?->toIso8601String()`
  - `rejected_by`: `$this->rejected_by`
  - `rejection_reason`: `$this->rejection_reason`
  - `workflow_instance_id`: `$this->workflow_instance_id`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $procedure`
- **Service / Action Calls**: `$this->procedures->submit()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/quality/spc/characteristics`

- **Route Name**: `api.v1.quality.spc.characteristics.index`
- **Action**: `Modules\Quality\Http\Controllers\SpcController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `status`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Quality\Http\Resources\SpcCharacteristicResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `unit`: `$this->unit`
  - `lower_spec_limit`: `$this->lower_spec_limit`
  - `upper_spec_limit`: `$this->upper_spec_limit`
  - `target`: `$this->target`
  - `subgroup_size`: `$this->subgroup_size`
  - `instrument_id`: `$this->instrument_id`
  - `status`: `$this->status`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', QmsSpcCharacteristic::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/quality/spc/characteristics`

- **Route Name**: `api.v1.quality.spc.characteristics.store`
- **Action**: `Modules\Quality\Http\Controllers\SpcController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Quality\Http\Requests\SpcCharacteristicRequest`
  - **Regole**:
    - `__raw__`: `$rules = $this->forMethod(['code' => ['required', 'string', 'max:40'], 'name' => ['required', 'string', 'max:190'], 'unit' => ['nullable', 'string', 'max:20'], 'lower_spec_limit' => ['nullable', 'numeric', 'between:-999999999,999999999'], 'upper_spec_limit' => ['nullable', 'numeric', 'between:-999999999,999999999'], 'target' => ['nullable', 'numeric', 'between:-999999999,999999999'], 'subgroup_size' => ['required', 'integer', 'between:2,10'], 'instrument_id' => ['nullable', 'uuid', $this->ownRow('qms_instruments')], 'notes' => ['nullable', 'string', 'max:2000']]);
return $this->isMethod('PUT') ? [...$rules, 'status' => ['sometimes', Rule::in(QmsSpcCharacteristic::Statuses)]] : $rules;`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Quality\Http\Resources\SpcCharacteristicResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `unit`: `$this->unit`
  - `lower_spec_limit`: `$this->lower_spec_limit`
  - `upper_spec_limit`: `$this->upper_spec_limit`
  - `target`: `$this->target`
  - `subgroup_size`: `$this->subgroup_size`
  - `instrument_id`: `$this->instrument_id`
  - `status`: `$this->status`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', QmsSpcCharacteristic::class`
- **Service / Action Calls**: `$this->spc->createCharacteristic()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/quality/spc/characteristics/{id}`

- **Route Name**: `api.v1.quality.spc.characteristics.show`
- **Action**: `Modules\Quality\Http\Controllers\SpcController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Quality\Http\Resources\SpcCharacteristicResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `unit`: `$this->unit`
  - `lower_spec_limit`: `$this->lower_spec_limit`
  - `upper_spec_limit`: `$this->upper_spec_limit`
  - `target`: `$this->target`
  - `subgroup_size`: `$this->subgroup_size`
  - `instrument_id`: `$this->instrument_id`
  - `status`: `$this->status`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $characteristic`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/quality/spc/characteristics/{id}`

- **Route Name**: `api.v1.quality.spc.characteristics.update`
- **Action**: `Modules\Quality\Http\Controllers\SpcController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Quality\Http\Requests\SpcCharacteristicRequest`
  - **Regole**:
    - `__raw__`: `$rules = $this->forMethod(['code' => ['required', 'string', 'max:40'], 'name' => ['required', 'string', 'max:190'], 'unit' => ['nullable', 'string', 'max:20'], 'lower_spec_limit' => ['nullable', 'numeric', 'between:-999999999,999999999'], 'upper_spec_limit' => ['nullable', 'numeric', 'between:-999999999,999999999'], 'target' => ['nullable', 'numeric', 'between:-999999999,999999999'], 'subgroup_size' => ['required', 'integer', 'between:2,10'], 'instrument_id' => ['nullable', 'uuid', $this->ownRow('qms_instruments')], 'notes' => ['nullable', 'string', 'max:2000']]);
return $this->isMethod('PUT') ? [...$rules, 'status' => ['sometimes', Rule::in(QmsSpcCharacteristic::Statuses)]] : $rules;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Quality\Http\Resources\SpcCharacteristicResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `unit`: `$this->unit`
  - `lower_spec_limit`: `$this->lower_spec_limit`
  - `upper_spec_limit`: `$this->upper_spec_limit`
  - `target`: `$this->target`
  - `subgroup_size`: `$this->subgroup_size`
  - `instrument_id`: `$this->instrument_id`
  - `status`: `$this->status`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $characteristic`
- **Service / Action Calls**: `$this->spc->updateCharacteristic()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/quality/spc/characteristics/{id}`

- **Route Name**: `api.v1.quality.spc.characteristics.destroy`
- **Action**: `Modules\Quality\Http\Controllers\SpcController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 204, 401, 403, 404)
- **Inline Response**: `response()->json(null, 204)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $characteristic`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/quality/spc/characteristics/{id}/chart`

- **Route Name**: `api.v1.quality.spc.characteristics.chart`
- **Action**: `Modules\Quality\Http\Controllers\SpcController@chart`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `limit` (default: `100`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->spc->chart($characteristic, $limit)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $characteristic`
- **Service / Action Calls**: `$this->spc->chart()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/quality/spc/characteristics/{id}/samples`

- **Route Name**: `api.v1.quality.spc.samples.index`
- **Action**: `Modules\Quality\Http\Controllers\SpcController@samples`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Quality\Http\Resources\SpcSampleResource`
  - `id`: `$this->id`
  - `characteristic_id`: `$this->characteristic_id`
  - `lot`: `$this->lot`
  - `measurements`: `$this->measurements`
  - `mean`: `$this->mean`
  - `range`: `$this->range`
  - `instrument_id`: `$this->instrument_id`
  - `recorded_by`: `$this->recorded_by`
  - `sampled_at`: `$this->sampled_at->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $characteristic`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/quality/spc/characteristics/{id}/samples`

- **Route Name**: `api.v1.quality.spc.samples.store`
- **Action**: `Modules\Quality\Http\Controllers\SpcController@storeSample`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Quality\Http\Requests\SpcSampleRequest`
  - **Regole**:
    - `measurements`: `['required', 'array', 'min:2', 'max:10']`
    - `measurements.*`: `['required', 'numeric', 'between:-999999999,999999999']`
    - `sampled_at`: `['nullable', 'date']`
    - `lot`: `['nullable', 'string', 'max:80']`
    - `instrument_id`: `['nullable', 'uuid', $this->ownRow('qms_instruments')]`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Quality\Http\Resources\SpcSampleResource`
  - `id`: `$this->id`
  - `characteristic_id`: `$this->characteristic_id`
  - `lot`: `$this->lot`
  - `measurements`: `$this->measurements`
  - `mean`: `$this->mean`
  - `range`: `$this->range`
  - `instrument_id`: `$this->instrument_id`
  - `recorded_by`: `$this->recorded_by`
  - `sampled_at`: `$this->sampled_at->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $characteristic`
- **Service / Action Calls**: `$this->spc->addSample()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/quality/spc/samples/{id}`

- **Route Name**: `api.v1.quality.spc.samples.destroy`
- **Action**: `Modules\Quality\Http\Controllers\SpcController@destroySample`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 204, 401, 403, 404)
- **Inline Response**: `response()->json(null, 204)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $sample`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

