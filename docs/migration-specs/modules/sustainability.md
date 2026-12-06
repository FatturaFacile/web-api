# Modulo: SUSTAINABILITY

Totale endpoint: **73**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/sustainability/activity-records` | `api.v1.sustainability.activity-records.index` | `Modules\Sustainability\Http\Controllers\ActivityRecordController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability` |
| `POST` | `/api/v1/sustainability/activity-records` | `api.v1.sustainability.activity-records.store` | `Modules\Sustainability\Http\Controllers\ActivityRecordController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability` |
| `POST` | `/api/v1/sustainability/activity-records/bulk` | `api.v1.sustainability.activity-records.bulk` | `Modules\Sustainability\Http\Controllers\ActivityRecordController@bulkStore` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability` |
| `GET|HEAD` | `/api/v1/sustainability/activity-records/{id}` | `api.v1.sustainability.activity-records.show` | `Modules\Sustainability\Http\Controllers\ActivityRecordController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability` |
| `PUT` | `/api/v1/sustainability/activity-records/{id}` | `api.v1.sustainability.activity-records.update` | `Modules\Sustainability\Http\Controllers\ActivityRecordController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability` |
| `DELETE` | `/api/v1/sustainability/activity-records/{id}` | `api.v1.sustainability.activity-records.destroy` | `Modules\Sustainability\Http\Controllers\ActivityRecordController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability` |
| `GET|HEAD` | `/api/v1/sustainability/catalog` | `api.v1.sustainability.catalog` | `Modules\Sustainability\Http\Controllers\InventoryController@catalog` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability` |
| `GET|HEAD` | `/api/v1/sustainability/emission-entries/{id}` | `api.v1.sustainability.emission-entries.show` | `Modules\Sustainability\Http\Controllers\EmissionEntryController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability` |
| `PUT` | `/api/v1/sustainability/emission-entries/{id}` | `api.v1.sustainability.emission-entries.update` | `Modules\Sustainability\Http\Controllers\EmissionEntryController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability` |
| `POST` | `/api/v1/sustainability/emission-entries/{id}/unverify` | `api.v1.sustainability.emission-entries.unverify` | `Modules\Sustainability\Http\Controllers\EmissionEntryController@unverify` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability` |
| `POST` | `/api/v1/sustainability/emission-entries/{id}/verify` | `api.v1.sustainability.emission-entries.verify` | `Modules\Sustainability\Http\Controllers\EmissionEntryController@verify` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability` |
| `GET|HEAD` | `/api/v1/sustainability/esrs/datapoints` | `api.v1.sustainability.esrs.datapoints.index` | `Modules\Sustainability\Http\Controllers\EsrsController@datapoints` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability` |
| `POST` | `/api/v1/sustainability/esrs/datapoints` | `api.v1.sustainability.esrs.datapoints.store` | `Modules\Sustainability\Http\Controllers\EsrsController@storeDatapoint` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability` |
| `PUT` | `/api/v1/sustainability/esrs/datapoints/{id}` | `api.v1.sustainability.esrs.datapoints.update` | `Modules\Sustainability\Http\Controllers\EsrsController@updateDatapoint` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability` |
| `POST` | `/api/v1/sustainability/esrs/install-catalog` | `api.v1.sustainability.esrs.install-catalog` | `Modules\Sustainability\Http\Controllers\EsrsController@installCatalog` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability` |
| `GET|HEAD` | `/api/v1/sustainability/factors` | `api.v1.sustainability.factors.index` | `Modules\Sustainability\Http\Controllers\EmissionFactorController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability` |
| `POST` | `/api/v1/sustainability/factors` | `api.v1.sustainability.factors.store` | `Modules\Sustainability\Http\Controllers\EmissionFactorController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability` |
| `POST` | `/api/v1/sustainability/factors/install-examples` | `api.v1.sustainability.factors.install-examples` | `Modules\Sustainability\Http\Controllers\EmissionFactorController@installExamples` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability` |
| `POST` | `/api/v1/sustainability/factors/install-library` | `api.v1.sustainability.factors.install-library` | `Modules\Sustainability\Http\Controllers\EmissionFactorController@installLibrary` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability` |
| `GET|HEAD` | `/api/v1/sustainability/factors/{id}` | `api.v1.sustainability.factors.show` | `Modules\Sustainability\Http\Controllers\EmissionFactorController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability` |
| `PUT` | `/api/v1/sustainability/factors/{id}` | `api.v1.sustainability.factors.update` | `Modules\Sustainability\Http\Controllers\EmissionFactorController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability` |
| `DELETE` | `/api/v1/sustainability/factors/{id}` | `api.v1.sustainability.factors.destroy` | `Modules\Sustainability\Http\Controllers\EmissionFactorController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability` |
| `POST` | `/api/v1/sustainability/factors/{id}/new-version` | `api.v1.sustainability.factors.new-version` | `Modules\Sustainability\Http\Controllers\EmissionFactorController@newVersion` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability` |
| `GET|HEAD` | `/api/v1/sustainability/inventory` | `api.v1.sustainability.inventory` | `Modules\Sustainability\Http\Controllers\InventoryController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability` |
| `GET|HEAD` | `/api/v1/sustainability/kpi-values` | `api.v1.sustainability.kpi-values.index` | `Modules\Sustainability\Http\Controllers\KpiController@values` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability` |
| `PUT` | `/api/v1/sustainability/kpi-values` | `api.v1.sustainability.kpi-values.record` | `Modules\Sustainability\Http\Controllers\KpiController@record` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability` |
| `GET|HEAD` | `/api/v1/sustainability/kpis` | `api.v1.sustainability.kpis.index` | `Modules\Sustainability\Http\Controllers\KpiController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability` |
| `POST` | `/api/v1/sustainability/kpis` | `api.v1.sustainability.kpis.store` | `Modules\Sustainability\Http\Controllers\KpiController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability` |
| `POST` | `/api/v1/sustainability/kpis/install-defaults` | `api.v1.sustainability.kpis.install-defaults` | `Modules\Sustainability\Http\Controllers\KpiController@installDefaults` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability` |
| `PUT` | `/api/v1/sustainability/kpis/{id}` | `api.v1.sustainability.kpis.update` | `Modules\Sustainability\Http\Controllers\KpiController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability` |
| `GET|HEAD` | `/api/v1/sustainability/materiality-assessments` | `api.v1.sustainability.materiality.index` | `Modules\Sustainability\Http\Controllers\MaterialityController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability` |
| `POST` | `/api/v1/sustainability/materiality-assessments` | `api.v1.sustainability.materiality.store` | `Modules\Sustainability\Http\Controllers\MaterialityController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability` |
| `GET|HEAD` | `/api/v1/sustainability/materiality-assessments/{id}` | `api.v1.sustainability.materiality.show` | `Modules\Sustainability\Http\Controllers\MaterialityController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability` |
| `PUT` | `/api/v1/sustainability/materiality-assessments/{id}` | `api.v1.sustainability.materiality.update` | `Modules\Sustainability\Http\Controllers\MaterialityController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability` |
| `POST` | `/api/v1/sustainability/materiality-assessments/{id}/approve` | `api.v1.sustainability.materiality.approve` | `Modules\Sustainability\Http\Controllers\MaterialityController@approve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability` |
| `GET|HEAD` | `/api/v1/sustainability/periods` | `api.v1.sustainability.periods.index` | `Modules\Sustainability\Http\Controllers\ReportingPeriodController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability` |
| `POST` | `/api/v1/sustainability/periods` | `api.v1.sustainability.periods.store` | `Modules\Sustainability\Http\Controllers\ReportingPeriodController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability` |
| `GET|HEAD` | `/api/v1/sustainability/periods/{id}` | `api.v1.sustainability.periods.show` | `Modules\Sustainability\Http\Controllers\ReportingPeriodController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability` |
| `PUT` | `/api/v1/sustainability/periods/{id}` | `api.v1.sustainability.periods.update` | `Modules\Sustainability\Http\Controllers\ReportingPeriodController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability` |
| `POST` | `/api/v1/sustainability/periods/{id}/auto-calculate` | `api.v1.sustainability.periods.auto-calculate` | `Modules\Sustainability\Http\Controllers\CockpitController@autoCalculate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability` |
| `POST` | `/api/v1/sustainability/periods/{id}/close` | `api.v1.sustainability.periods.close` | `Modules\Sustainability\Http\Controllers\ReportingPeriodController@close` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability` |
| `GET|HEAD` | `/api/v1/sustainability/periods/{id}/emission-entries` | `api.v1.sustainability.emission-entries.index` | `Modules\Sustainability\Http\Controllers\EmissionEntryController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability` |
| `POST` | `/api/v1/sustainability/periods/{id}/emission-entries` | `api.v1.sustainability.emission-entries.store` | `Modules\Sustainability\Http\Controllers\EmissionEntryController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability` |
| `GET|HEAD` | `/api/v1/sustainability/periods/{id}/esrs` | `api.v1.sustainability.periods.esrs` | `Modules\Sustainability\Http\Controllers\EsrsController@package` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability` |
| `GET|HEAD` | `/api/v1/sustainability/periods/{id}/esrs/completeness` | `api.v1.sustainability.periods.esrs.completeness` | `Modules\Sustainability\Http\Controllers\EsrsController@completeness` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability` |
| `POST` | `/api/v1/sustainability/periods/{id}/esrs/sync-inventory` | `api.v1.sustainability.periods.esrs.sync-inventory` | `Modules\Sustainability\Http\Controllers\EsrsController@syncInventory` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability` |
| `PUT` | `/api/v1/sustainability/periods/{id}/esrs/values` | `api.v1.sustainability.periods.esrs.values` | `Modules\Sustainability\Http\Controllers\EsrsController@recordValues` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability` |
| `GET|HEAD` | `/api/v1/sustainability/periods/{id}/footprint` | `api.v1.sustainability.periods.footprint` | `Modules\Sustainability\Http\Controllers\CockpitController@footprint` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability` |
| `POST` | `/api/v1/sustainability/periods/{id}/publish` | `api.v1.sustainability.periods.publish` | `Modules\Sustainability\Http\Controllers\CockpitController@publish` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability` |
| `POST` | `/api/v1/sustainability/periods/{id}/reopen` | `api.v1.sustainability.periods.reopen` | `Modules\Sustainability\Http\Controllers\ReportingPeriodController@reopen` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability` |
| `GET|HEAD` | `/api/v1/sustainability/periods/{id}/reports` | `api.v1.sustainability.periods.reports.index` | `Modules\Sustainability\Http\Controllers\DisclosureReportController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability` |
| `POST` | `/api/v1/sustainability/periods/{id}/reports` | `api.v1.sustainability.periods.reports.store` | `Modules\Sustainability\Http\Controllers\DisclosureReportController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability` |
| `GET|HEAD` | `/api/v1/sustainability/periods/{id}/scope3` | `api.v1.sustainability.periods.scope3` | `Modules\Sustainability\Http\Controllers\Scope3Controller@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability` |
| `GET|HEAD` | `/api/v1/sustainability/periods/{id}/social-governance` | `api.v1.sustainability.periods.social-governance` | `Modules\Sustainability\Http\Controllers\SocialGovernanceController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability` |
| `POST` | `/api/v1/sustainability/periods/{id}/social-governance/override` | `api.v1.sustainability.periods.social-governance.override` | `Modules\Sustainability\Http\Controllers\SocialGovernanceController@override` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability` |
| `POST` | `/api/v1/sustainability/periods/{id}/social-governance/sync` | `api.v1.sustainability.periods.social-governance.sync` | `Modules\Sustainability\Http\Controllers\SocialGovernanceController@sync` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability` |
| `POST` | `/api/v1/sustainability/periods/{id}/utility-bills` | `api.v1.sustainability.periods.utility-bills` | `Modules\Sustainability\Http\Controllers\CockpitController@importUtilityBill` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability` |
| `POST` | `/api/v1/sustainability/periods/{id}/verify` | `api.v1.sustainability.periods.verify` | `Modules\Sustainability\Http\Controllers\CockpitController@verify` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability` |
| `GET|HEAD` | `/api/v1/sustainability/reports/{id}/download` | `api.v1.sustainability.reports.download` | `Modules\Sustainability\Http\Controllers\DisclosureReportController@download` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability` |
| `GET|HEAD` | `/api/v1/sustainability/supplier-requests` | `api.v1.sustainability.supplier-requests.index` | `Modules\Sustainability\Http\Controllers\SupplierDataRequestController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability` |
| `POST` | `/api/v1/sustainability/supplier-requests` | `api.v1.sustainability.supplier-requests.store` | `Modules\Sustainability\Http\Controllers\SupplierDataRequestController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability` |
| `GET|HEAD` | `/api/v1/sustainability/supplier-requests/{id}` | `api.v1.sustainability.supplier-requests.show` | `Modules\Sustainability\Http\Controllers\SupplierDataRequestController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability` |
| `POST` | `/api/v1/sustainability/supplier-requests/{id}/apply` | `api.v1.sustainability.supplier-requests.apply` | `Modules\Sustainability\Http\Controllers\SupplierDataRequestController@apply` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability` |
| `POST` | `/api/v1/sustainability/supplier-requests/{id}/cancel` | `api.v1.sustainability.supplier-requests.cancel` | `Modules\Sustainability\Http\Controllers\SupplierDataRequestController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability` |
| `POST` | `/api/v1/sustainability/supplier-requests/{id}/decline` | `api.v1.sustainability.supplier-requests.decline` | `Modules\Sustainability\Http\Controllers\SupplierDataRequestController@decline` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability` |
| `POST` | `/api/v1/sustainability/supplier-requests/{id}/receive` | `api.v1.sustainability.supplier-requests.receive` | `Modules\Sustainability\Http\Controllers\SupplierDataRequestController@receive` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability` |
| `GET|HEAD` | `/api/v1/sustainability/targets` | `api.v1.sustainability.targets.index` | `Modules\Sustainability\Http\Controllers\ReductionTargetController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability` |
| `POST` | `/api/v1/sustainability/targets` | `api.v1.sustainability.targets.store` | `Modules\Sustainability\Http\Controllers\ReductionTargetController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability` |
| `GET|HEAD` | `/api/v1/sustainability/targets/{id}` | `api.v1.sustainability.targets.show` | `Modules\Sustainability\Http\Controllers\ReductionTargetController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability` |
| `PUT` | `/api/v1/sustainability/targets/{id}` | `api.v1.sustainability.targets.update` | `Modules\Sustainability\Http\Controllers\ReductionTargetController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability` |
| `POST` | `/api/v1/sustainability/targets/{id}/activate` | `api.v1.sustainability.targets.activate` | `Modules\Sustainability\Http\Controllers\ReductionTargetController@activate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability` |
| `POST` | `/api/v1/sustainability/targets/{id}/cancel` | `api.v1.sustainability.targets.cancel` | `Modules\Sustainability\Http\Controllers\ReductionTargetController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability` |
| `POST` | `/api/v1/sustainability/targets/{id}/evaluate` | `api.v1.sustainability.targets.evaluate` | `Modules\Sustainability\Http\Controllers\ReductionTargetController@evaluate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/sustainability/activity-records`

- **Route Name**: `api.v1.sustainability.activity-records.index`
- **Action**: `Modules\Sustainability\Http\Controllers\ActivityRecordController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `from`: `['nullable', 'date_format:Y-m-d']`
  - `to`: `['nullable', 'date_format:Y-m-d']`
  - `scope`: `['nullable', Rule::in([1, 2, 3])]`
  - `activity_type`: `['nullable', Rule::in(ActivityCatalog::types())]`
  - `data_quality`: `['nullable', Rule::in(ActivityCatalog::DataQualities)]`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Sustainability\Http\Resources\ActivityRecordResource`
  - `id`: `$this->id`
  - `emission_factor_id`: `$this->emission_factor_id`
  - `activity_date`: `$this->activity_date->toDateString()`
  - `quantity`: `$this->quantity`
  - `unit`: `$this->unit`
  - `activity_type`: `$this->activity_type`
  - `scope`: `$this->scope`
  - `category`: `$this->category`
  - `factor_code`: `$this->factor_code`
  - `factor_version`: `$this->factor_version`
  - `factor_kg_co2e_per_unit`: `$this->factor_kg_co2e_per_unit`
  - `factor_source`: `$this->factor_source`
  - `co2e_kg`: `$this->co2e_kg`
  - `data_quality`: `$this->data_quality`
  - `site`: `$this->site`
  - `reference`: `$this->reference`
  - `source_type`: `$this->source_type`
  - `source_id`: `$this->source_id`
  - `notes`: `$this->notes`
  - `recorded_by`: `$this->recorded_by`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', EsgActivityRecord::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sustainability/activity-records`

- **Route Name**: `api.v1.sustainability.activity-records.store`
- **Action**: `Modules\Sustainability\Http\Controllers\ActivityRecordController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Sustainability\Http\Requests\ActivityRecordRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$rules = ['emission_factor_id' => ['nullable', 'uuid', $this->tenantOwns('esg_emission_factors')], 'activity_type' => ['required_without:emission_factor_id', 'nullable', Rule::in(ActivityCatalog::types())], 'region' => ['nullable', Rule::in(ActivityCatalog::Regions)], 'activity_date' => ['required', 'date_format:Y-m-d'], 'quantity' => ['required', 'numeric', 'gt:0', 'max:9999999999999'], 'unit' => ['required', Rule::in(ActivityCatalog::units())], 'data_quality' => ['nullable', Rule::in(ActivityCatalog::DataQualities)], 'site' => ['nullable', 'string', 'max:120'], 'reference' => ['nullable', 'string', 'max:120'], 'source_type' => ['nullable', 'string', 'max:60'], 'source_id' => ['nullable', 'uuid'], 'notes' => ['nullable', 'string', 'max:2000']];
return $this->isMethod('PUT') ? array_map(static fn(array $rule): array => ['sometimes', ...$rule], $rules) : $rules;`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Sustainability\Http\Resources\ActivityRecordResource`
  - `id`: `$this->id`
  - `emission_factor_id`: `$this->emission_factor_id`
  - `activity_date`: `$this->activity_date->toDateString()`
  - `quantity`: `$this->quantity`
  - `unit`: `$this->unit`
  - `activity_type`: `$this->activity_type`
  - `scope`: `$this->scope`
  - `category`: `$this->category`
  - `factor_code`: `$this->factor_code`
  - `factor_version`: `$this->factor_version`
  - `factor_kg_co2e_per_unit`: `$this->factor_kg_co2e_per_unit`
  - `factor_source`: `$this->factor_source`
  - `co2e_kg`: `$this->co2e_kg`
  - `data_quality`: `$this->data_quality`
  - `site`: `$this->site`
  - `reference`: `$this->reference`
  - `source_type`: `$this->source_type`
  - `source_id`: `$this->source_id`
  - `notes`: `$this->notes`
  - `recorded_by`: `$this->recorded_by`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', EsgActivityRecord::class`
- **Service / Action Calls**: `$this->activities->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/sustainability/activity-records/bulk`

- **Route Name**: `api.v1.sustainability.activity-records.bulk`
- **Action**: `Modules\Sustainability\Http\Controllers\ActivityRecordController@bulkStore`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Sustainability\Http\Requests\BulkActivityRecordRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `lines`: `['required', 'array', 'min:1', 'max:500']`
    - `lines.*.emission_factor_id`: `['nullable', 'uuid', $this->tenantOwns('esg_emission_factors')]`
    - `lines.*.activity_type`: `['required_without:lines.*.emission_factor_id', 'nullable', Rule::in(ActivityCatalog::types())]`
    - `lines.*.region`: `['nullable', Rule::in(ActivityCatalog::Regions)]`
    - `lines.*.activity_date`: `['required', 'date_format:Y-m-d']`
    - `lines.*.quantity`: `['required', 'numeric', 'gt:0', 'max:9999999999999']`
    - `lines.*.unit`: `['required', Rule::in(ActivityCatalog::units())]`
    - `lines.*.data_quality`: `['nullable', Rule::in(ActivityCatalog::DataQualities)]`
    - `lines.*.site`: `['nullable', 'string', 'max:120']`
    - `lines.*.reference`: `['nullable', 'string', 'max:120']`
    - `lines.*.source_type`: `['nullable', 'string', 'max:60']`
    - `lines.*.source_id`: `['nullable', 'uuid']`
    - `lines.*.notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Sustainability\Http\Resources\ActivityRecordResource`
  - `id`: `$this->id`
  - `emission_factor_id`: `$this->emission_factor_id`
  - `activity_date`: `$this->activity_date->toDateString()`
  - `quantity`: `$this->quantity`
  - `unit`: `$this->unit`
  - `activity_type`: `$this->activity_type`
  - `scope`: `$this->scope`
  - `category`: `$this->category`
  - `factor_code`: `$this->factor_code`
  - `factor_version`: `$this->factor_version`
  - `factor_kg_co2e_per_unit`: `$this->factor_kg_co2e_per_unit`
  - `factor_source`: `$this->factor_source`
  - `co2e_kg`: `$this->co2e_kg`
  - `data_quality`: `$this->data_quality`
  - `site`: `$this->site`
  - `reference`: `$this->reference`
  - `source_type`: `$this->source_type`
  - `source_id`: `$this->source_id`
  - `notes`: `$this->notes`
  - `recorded_by`: `$this->recorded_by`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', EsgActivityRecord::class`
- **Service / Action Calls**: `$this->activities->createMany()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sustainability/activity-records/{id}`

- **Route Name**: `api.v1.sustainability.activity-records.show`
- **Action**: `Modules\Sustainability\Http\Controllers\ActivityRecordController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Sustainability\Http\Resources\ActivityRecordResource`
  - `id`: `$this->id`
  - `emission_factor_id`: `$this->emission_factor_id`
  - `activity_date`: `$this->activity_date->toDateString()`
  - `quantity`: `$this->quantity`
  - `unit`: `$this->unit`
  - `activity_type`: `$this->activity_type`
  - `scope`: `$this->scope`
  - `category`: `$this->category`
  - `factor_code`: `$this->factor_code`
  - `factor_version`: `$this->factor_version`
  - `factor_kg_co2e_per_unit`: `$this->factor_kg_co2e_per_unit`
  - `factor_source`: `$this->factor_source`
  - `co2e_kg`: `$this->co2e_kg`
  - `data_quality`: `$this->data_quality`
  - `site`: `$this->site`
  - `reference`: `$this->reference`
  - `source_type`: `$this->source_type`
  - `source_id`: `$this->source_id`
  - `notes`: `$this->notes`
  - `recorded_by`: `$this->recorded_by`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $record`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/sustainability/activity-records/{id}`

- **Route Name**: `api.v1.sustainability.activity-records.update`
- **Action**: `Modules\Sustainability\Http\Controllers\ActivityRecordController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Sustainability\Http\Requests\ActivityRecordRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$rules = ['emission_factor_id' => ['nullable', 'uuid', $this->tenantOwns('esg_emission_factors')], 'activity_type' => ['required_without:emission_factor_id', 'nullable', Rule::in(ActivityCatalog::types())], 'region' => ['nullable', Rule::in(ActivityCatalog::Regions)], 'activity_date' => ['required', 'date_format:Y-m-d'], 'quantity' => ['required', 'numeric', 'gt:0', 'max:9999999999999'], 'unit' => ['required', Rule::in(ActivityCatalog::units())], 'data_quality' => ['nullable', Rule::in(ActivityCatalog::DataQualities)], 'site' => ['nullable', 'string', 'max:120'], 'reference' => ['nullable', 'string', 'max:120'], 'source_type' => ['nullable', 'string', 'max:60'], 'source_id' => ['nullable', 'uuid'], 'notes' => ['nullable', 'string', 'max:2000']];
return $this->isMethod('PUT') ? array_map(static fn(array $rule): array => ['sometimes', ...$rule], $rules) : $rules;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Sustainability\Http\Resources\ActivityRecordResource`
  - `id`: `$this->id`
  - `emission_factor_id`: `$this->emission_factor_id`
  - `activity_date`: `$this->activity_date->toDateString()`
  - `quantity`: `$this->quantity`
  - `unit`: `$this->unit`
  - `activity_type`: `$this->activity_type`
  - `scope`: `$this->scope`
  - `category`: `$this->category`
  - `factor_code`: `$this->factor_code`
  - `factor_version`: `$this->factor_version`
  - `factor_kg_co2e_per_unit`: `$this->factor_kg_co2e_per_unit`
  - `factor_source`: `$this->factor_source`
  - `co2e_kg`: `$this->co2e_kg`
  - `data_quality`: `$this->data_quality`
  - `site`: `$this->site`
  - `reference`: `$this->reference`
  - `source_type`: `$this->source_type`
  - `source_id`: `$this->source_id`
  - `notes`: `$this->notes`
  - `recorded_by`: `$this->recorded_by`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $record`
- **Service / Action Calls**: `$this->activities->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/sustainability/activity-records/{id}`

- **Route Name**: `api.v1.sustainability.activity-records.destroy`
- **Action**: `Modules\Sustainability\Http\Controllers\ActivityRecordController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $record`
- **Service / Action Calls**: `$this->activities->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sustainability/catalog`

- **Route Name**: `api.v1.sustainability.catalog`
- **Action**: `Modules\Sustainability\Http\Controllers\InventoryController@catalog`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => ['activity_types' => $types, 'regions' => ActivityCatalog::Regions, 'data_qualities' => ActivityCatalog::DataQualities]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', EsgReportingPeriod::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sustainability/emission-entries/{id}`

- **Route Name**: `api.v1.sustainability.emission-entries.show`
- **Action**: `Modules\Sustainability\Http\Controllers\EmissionEntryController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Sustainability\Http\Resources\EmissionEntryResource`
  - `id`: `$this->id`
  - `reporting_period_id`: `$this->reporting_period_id`
  - `scope`: `$this->scope`
  - `scope_code`: `GhgCategory::scopeCodeOf($this->scope)`
  - `category`: `$this->category`
  - `ghg_category`: `GhgCategory::codeOf($this->category)`
  - `calculation_method`: `$this->calculation_method`
  - `origin`: `$this->origin`
  - `activity_type`: `$this->activity_type`
  - `activity_date`: `$this->activity_date->toDateString()`
  - `activity_quantity`: `$this->quantity`
  - `activity_unit`: `$this->unit`
  - `source_document_type`: `$this->source_type`
  - `source_document_id`: `$this->source_id`
  - `source_document_number`: `$this->source_document_number`
  - `source_document_date`: `$this->source_document_date?->toDateString()`
  - `emission_factor_id`: `$this->emission_factor_id`
  - `applied_factor_value`: `$this->factor_kg_co2e_per_unit`
  - `factor_code`: `$this->factor_code`
  - `factor_version`: `$this->factor_version`
  - `factor_source`: `$this->factor_source`
  - `factor`: `$factor === null ? null : ['source_database' => $factor->source_database, 'region' => $factor->region, 'source_year' => $factor->source_year, 'source_reference_url' => $factor->source_reference_url, 'market_based_kg_co2e_per_unit' => $factor->market_based_kg_co2e_per_unit]`
  - `co2e_kg`: `$this->co2e_kg`
  - `market_based_co2e_kg`: `$this->market_based_co2e_kg`
  - `formula`: `$metadata['formula']['expression'] ?? null`
  - `data_quality`: `$this->data_quality`
  - `site`: `$this->site`
  - `reference`: `$this->reference`
  - `notes`: `$this->notes`
  - `is_verified`: `$this->is_verified`
  - `verified_by`: `$this->verified_by`
  - `verified_at`: `$this->verified_at?->toIso8601String()`
  - `audit_trail_metadata`: `$metadata`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $record`
- **Eager Loading (`with`/`load`)**: `'emissionFactor'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/sustainability/emission-entries/{id}`

- **Route Name**: `api.v1.sustainability.emission-entries.update`
- **Action**: `Modules\Sustainability\Http\Controllers\EmissionEntryController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Sustainability\Http\Requests\EmissionEntryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$rules = ['emission_factor_id' => ['nullable', 'uuid', $this->tenantOwns('esg_emission_factors')], 'activity_type' => ['required_without:emission_factor_id', 'nullable', Rule::in(ActivityCatalog::types())], 'region' => ['nullable', Rule::in(ActivityCatalog::Regions)], 'activity_date' => ['required', 'date_format:Y-m-d'], 'quantity' => ['required', 'numeric', 'gt:0', 'max:9999999999999'], 'unit' => ['required', Rule::in(ActivityCatalog::units())], 'calculation_method' => ['nullable', Rule::in(GhgCategory::Methods)], 'data_quality' => ['nullable', Rule::in(ActivityCatalog::DataQualities)], 'renewable_certificate' => ['nullable', 'boolean'], 'market_factor' => ['nullable', 'numeric', 'min:0', 'max:1000'], 'source_type' => ['nullable', 'string', 'max:60'], 'source_id' => ['nullable', 'uuid'], 'source_document_number' => ['nullable', 'string', 'max:120'], 'source_document_date' => ['nullable', 'date_format:Y-m-d'], 'site' => ['nullable', 'string', 'max:120'], 'reference' => ['nullable', 'string', 'max:120'], 'notes' => ['nullable', 'string', 'max:2000']];
return $this->isMethod('PUT') ? array_map(static fn(array $rule): array => ['sometimes', ...$rule], $rules) : $rules;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Sustainability\Http\Resources\EmissionEntryResource`
  - `id`: `$this->id`
  - `reporting_period_id`: `$this->reporting_period_id`
  - `scope`: `$this->scope`
  - `scope_code`: `GhgCategory::scopeCodeOf($this->scope)`
  - `category`: `$this->category`
  - `ghg_category`: `GhgCategory::codeOf($this->category)`
  - `calculation_method`: `$this->calculation_method`
  - `origin`: `$this->origin`
  - `activity_type`: `$this->activity_type`
  - `activity_date`: `$this->activity_date->toDateString()`
  - `activity_quantity`: `$this->quantity`
  - `activity_unit`: `$this->unit`
  - `source_document_type`: `$this->source_type`
  - `source_document_id`: `$this->source_id`
  - `source_document_number`: `$this->source_document_number`
  - `source_document_date`: `$this->source_document_date?->toDateString()`
  - `emission_factor_id`: `$this->emission_factor_id`
  - `applied_factor_value`: `$this->factor_kg_co2e_per_unit`
  - `factor_code`: `$this->factor_code`
  - `factor_version`: `$this->factor_version`
  - `factor_source`: `$this->factor_source`
  - `factor`: `$factor === null ? null : ['source_database' => $factor->source_database, 'region' => $factor->region, 'source_year' => $factor->source_year, 'source_reference_url' => $factor->source_reference_url, 'market_based_kg_co2e_per_unit' => $factor->market_based_kg_co2e_per_unit]`
  - `co2e_kg`: `$this->co2e_kg`
  - `market_based_co2e_kg`: `$this->market_based_co2e_kg`
  - `formula`: `$metadata['formula']['expression'] ?? null`
  - `data_quality`: `$this->data_quality`
  - `site`: `$this->site`
  - `reference`: `$this->reference`
  - `notes`: `$this->notes`
  - `is_verified`: `$this->is_verified`
  - `verified_by`: `$this->verified_by`
  - `verified_at`: `$this->verified_at?->toIso8601String()`
  - `audit_trail_metadata`: `$metadata`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $record`
- **Eager Loading (`with`/`load`)**: `'emissionFactor'`
- **Service / Action Calls**: `$this->entries->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sustainability/emission-entries/{id}/unverify`

- **Route Name**: `api.v1.sustainability.emission-entries.unverify`
- **Action**: `Modules\Sustainability\Http\Controllers\EmissionEntryController@unverify`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Sustainability\Http\Resources\EmissionEntryResource`
  - `id`: `$this->id`
  - `reporting_period_id`: `$this->reporting_period_id`
  - `scope`: `$this->scope`
  - `scope_code`: `GhgCategory::scopeCodeOf($this->scope)`
  - `category`: `$this->category`
  - `ghg_category`: `GhgCategory::codeOf($this->category)`
  - `calculation_method`: `$this->calculation_method`
  - `origin`: `$this->origin`
  - `activity_type`: `$this->activity_type`
  - `activity_date`: `$this->activity_date->toDateString()`
  - `activity_quantity`: `$this->quantity`
  - `activity_unit`: `$this->unit`
  - `source_document_type`: `$this->source_type`
  - `source_document_id`: `$this->source_id`
  - `source_document_number`: `$this->source_document_number`
  - `source_document_date`: `$this->source_document_date?->toDateString()`
  - `emission_factor_id`: `$this->emission_factor_id`
  - `applied_factor_value`: `$this->factor_kg_co2e_per_unit`
  - `factor_code`: `$this->factor_code`
  - `factor_version`: `$this->factor_version`
  - `factor_source`: `$this->factor_source`
  - `factor`: `$factor === null ? null : ['source_database' => $factor->source_database, 'region' => $factor->region, 'source_year' => $factor->source_year, 'source_reference_url' => $factor->source_reference_url, 'market_based_kg_co2e_per_unit' => $factor->market_based_kg_co2e_per_unit]`
  - `co2e_kg`: `$this->co2e_kg`
  - `market_based_co2e_kg`: `$this->market_based_co2e_kg`
  - `formula`: `$metadata['formula']['expression'] ?? null`
  - `data_quality`: `$this->data_quality`
  - `site`: `$this->site`
  - `reference`: `$this->reference`
  - `notes`: `$this->notes`
  - `is_verified`: `$this->is_verified`
  - `verified_by`: `$this->verified_by`
  - `verified_at`: `$this->verified_at?->toIso8601String()`
  - `audit_trail_metadata`: `$metadata`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $record`
- **Eager Loading (`with`/`load`)**: `'emissionFactor'`
- **Service / Action Calls**: `$this->entries->setVerified()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sustainability/emission-entries/{id}/verify`

- **Route Name**: `api.v1.sustainability.emission-entries.verify`
- **Action**: `Modules\Sustainability\Http\Controllers\EmissionEntryController@verify`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Sustainability\Http\Resources\EmissionEntryResource`
  - `id`: `$this->id`
  - `reporting_period_id`: `$this->reporting_period_id`
  - `scope`: `$this->scope`
  - `scope_code`: `GhgCategory::scopeCodeOf($this->scope)`
  - `category`: `$this->category`
  - `ghg_category`: `GhgCategory::codeOf($this->category)`
  - `calculation_method`: `$this->calculation_method`
  - `origin`: `$this->origin`
  - `activity_type`: `$this->activity_type`
  - `activity_date`: `$this->activity_date->toDateString()`
  - `activity_quantity`: `$this->quantity`
  - `activity_unit`: `$this->unit`
  - `source_document_type`: `$this->source_type`
  - `source_document_id`: `$this->source_id`
  - `source_document_number`: `$this->source_document_number`
  - `source_document_date`: `$this->source_document_date?->toDateString()`
  - `emission_factor_id`: `$this->emission_factor_id`
  - `applied_factor_value`: `$this->factor_kg_co2e_per_unit`
  - `factor_code`: `$this->factor_code`
  - `factor_version`: `$this->factor_version`
  - `factor_source`: `$this->factor_source`
  - `factor`: `$factor === null ? null : ['source_database' => $factor->source_database, 'region' => $factor->region, 'source_year' => $factor->source_year, 'source_reference_url' => $factor->source_reference_url, 'market_based_kg_co2e_per_unit' => $factor->market_based_kg_co2e_per_unit]`
  - `co2e_kg`: `$this->co2e_kg`
  - `market_based_co2e_kg`: `$this->market_based_co2e_kg`
  - `formula`: `$metadata['formula']['expression'] ?? null`
  - `data_quality`: `$this->data_quality`
  - `site`: `$this->site`
  - `reference`: `$this->reference`
  - `notes`: `$this->notes`
  - `is_verified`: `$this->is_verified`
  - `verified_by`: `$this->verified_by`
  - `verified_at`: `$this->verified_at?->toIso8601String()`
  - `audit_trail_metadata`: `$metadata`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $record`
- **Eager Loading (`with`/`load`)**: `'emissionFactor'`
- **Service / Action Calls**: `$this->entries->setVerified()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sustainability/esrs/datapoints`

- **Route Name**: `api.v1.sustainability.esrs.datapoints.index`
- **Action**: `Modules\Sustainability\Http\Controllers\EsrsController@datapoints`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `standard`
  - `active`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Sustainability\Http\Resources\EsrsDatapointResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `standard`: `$this->standard`
  - `disclosure`: `$this->disclosure`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `data_type`: `$this->data_type`
  - `unit`: `$this->unit`
  - `is_mandatory`: `$this->is_mandatory`
  - `auto_source`: `$this->auto_source`
  - `sort_order`: `$this->sort_order`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', EsgEsrsDatapoint::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sustainability/esrs/datapoints`

- **Route Name**: `api.v1.sustainability.esrs.datapoints.store`
- **Action**: `Modules\Sustainability\Http\Controllers\EsrsController@storeDatapoint`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Sustainability\Http\Requests\EsrsDatapointRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$rules = ['standard' => ['required', Rule::in(EsgEsrsDatapoint::Standards)], 'disclosure' => ['required', 'string', 'max:20'], 'name' => ['required', 'string', 'max:255'], 'description' => ['nullable', 'string', 'max:2000'], 'data_type' => ['nullable', Rule::in(EsgEsrsDatapoint::DataTypes)], 'unit' => ['nullable', 'string', 'max:20'], 'is_mandatory' => ['nullable', 'boolean'], 'auto_source' => ['nullable', Rule::in(EsgEsrsDatapoint::AutoSources)], 'sort_order' => ['nullable', 'integer', 'min:0', 'max:100000'], 'is_active' => ['nullable', 'boolean']];
if ($this->isMethod('PUT')) {
    return array_map(static fn(array $rule): array => ['sometimes', ...$rule], $rules);
}
return ['code' => ['required', 'string', 'max:40', 'regex:/^[A-Za-z0-9._-]+$/', Rule::unique('esg_esrs_datapoints', 'code')->where('tenant_id', (string) (app(TenantContext::class)->getTenantId() ?? $this->user()?->tenant_id))->whereNull('deleted_at')], ...$rules];`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Sustainability\Http\Resources\EsrsDatapointResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `standard`: `$this->standard`
  - `disclosure`: `$this->disclosure`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `data_type`: `$this->data_type`
  - `unit`: `$this->unit`
  - `is_mandatory`: `$this->is_mandatory`
  - `auto_source`: `$this->auto_source`
  - `sort_order`: `$this->sort_order`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', EsgEsrsDatapoint::class`
- **Service / Action Calls**: `$this->esrs->createDatapoint()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `PUT /api/v1/sustainability/esrs/datapoints/{id}`

- **Route Name**: `api.v1.sustainability.esrs.datapoints.update`
- **Action**: `Modules\Sustainability\Http\Controllers\EsrsController@updateDatapoint`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Sustainability\Http\Requests\EsrsDatapointRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$rules = ['standard' => ['required', Rule::in(EsgEsrsDatapoint::Standards)], 'disclosure' => ['required', 'string', 'max:20'], 'name' => ['required', 'string', 'max:255'], 'description' => ['nullable', 'string', 'max:2000'], 'data_type' => ['nullable', Rule::in(EsgEsrsDatapoint::DataTypes)], 'unit' => ['nullable', 'string', 'max:20'], 'is_mandatory' => ['nullable', 'boolean'], 'auto_source' => ['nullable', Rule::in(EsgEsrsDatapoint::AutoSources)], 'sort_order' => ['nullable', 'integer', 'min:0', 'max:100000'], 'is_active' => ['nullable', 'boolean']];
if ($this->isMethod('PUT')) {
    return array_map(static fn(array $rule): array => ['sometimes', ...$rule], $rules);
}
return ['code' => ['required', 'string', 'max:40', 'regex:/^[A-Za-z0-9._-]+$/', Rule::unique('esg_esrs_datapoints', 'code')->where('tenant_id', (string) (app(TenantContext::class)->getTenantId() ?? $this->user()?->tenant_id))->whereNull('deleted_at')], ...$rules];`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Sustainability\Http\Resources\EsrsDatapointResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `standard`: `$this->standard`
  - `disclosure`: `$this->disclosure`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `data_type`: `$this->data_type`
  - `unit`: `$this->unit`
  - `is_mandatory`: `$this->is_mandatory`
  - `auto_source`: `$this->auto_source`
  - `sort_order`: `$this->sort_order`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $datapoint`
- **Service / Action Calls**: `$this->esrs->updateDatapoint()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sustainability/esrs/install-catalog`

- **Route Name**: `api.v1.sustainability.esrs.install-catalog`
- **Action**: `Modules\Sustainability\Http\Controllers\EsrsController@installCatalog`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['created' => $this->esrs->installCatalog($this->tenantId())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', EsgEsrsDatapoint::class`
- **Service / Action Calls**: `$this->esrs->installCatalog()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sustainability/factors`

- **Route Name**: `api.v1.sustainability.factors.index`
- **Action**: `Modules\Sustainability\Http\Controllers\EmissionFactorController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `latest_only`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `activity_type`: `['nullable', Rule::in(ActivityCatalog::types())]`
  - `region`: `['nullable', Rule::in(ActivityCatalog::Regions)]`
  - `is_active`: `['nullable', 'boolean']`
  - `search`: `['nullable', 'string', 'max:100']`
  - `latest_only`: `['nullable', 'boolean']`
  - `source_database`: `['nullable', Rule::in(OfficialFactorLibrary::Databases)]`
  - `scope`: `['nullable', Rule::in([1, 2, 3])]`
  - `unit`: `['nullable', 'string', 'max:10']`
  - `source_year`: `['nullable', 'integer', 'min:1990', 'max:2100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Sustainability\Http\Resources\EmissionFactorResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `version`: `$this->version`
  - `name`: `$this->name`
  - `activity_type`: `$this->activity_type`
  - `unit`: `$this->unit`
  - `scope`: `$this->scope`
  - `category`: `$this->category`
  - `kg_co2e_per_unit`: `$this->kg_co2e_per_unit`
  - `region`: `$this->region`
  - `source`: `$this->source`
  - `source_year`: `$this->source_year`
  - `is_example`: `$this->is_example`
  - `is_active`: `$this->is_active`
  - `notes`: `$this->notes`
  - `source_database`: `$this->source_database`
  - `market_based_kg_co2e_per_unit`: `$this->market_based_kg_co2e_per_unit`
  - `source_reference_url`: `$this->source_reference_url`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', EsgEmissionFactor::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sustainability/factors`

- **Route Name**: `api.v1.sustainability.factors.store`
- **Action**: `Modules\Sustainability\Http\Controllers\EmissionFactorController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Sustainability\Http\Requests\EmissionFactorRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$rules = ['code' => ['required', 'string', 'max:60', 'regex:/^[A-Za-z0-9._-]+$/', Rule::unique('esg_emission_factors', 'code')->where('tenant_id', app(TenantContext::class)->getTenantId())], 'name' => ['required', 'string', 'max:190'], 'activity_type' => ['required', Rule::in(ActivityCatalog::types())], 'unit' => ['required', Rule::in(ActivityCatalog::units())], 'kg_co2e_per_unit' => ['required', 'numeric', 'min:0', 'max:1000000'], 'region' => ['nullable', Rule::in(ActivityCatalog::Regions)], 'source' => ['required', 'string', 'max:190'], 'source_year' => ['required', 'integer', 'min:1990', 'max:2100'], 'notes' => ['nullable', 'string', 'max:2000'], 'is_active' => ['nullable', 'boolean']];
if (!$this->isMethod('PUT')) {
    return $rules;
}
unset($rules['code']);
return array_map(static fn(array $rule): array => ['sometimes', ...$rule], $rules);`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Sustainability\Http\Resources\EmissionFactorResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `version`: `$this->version`
  - `name`: `$this->name`
  - `activity_type`: `$this->activity_type`
  - `unit`: `$this->unit`
  - `scope`: `$this->scope`
  - `category`: `$this->category`
  - `kg_co2e_per_unit`: `$this->kg_co2e_per_unit`
  - `region`: `$this->region`
  - `source`: `$this->source`
  - `source_year`: `$this->source_year`
  - `is_example`: `$this->is_example`
  - `is_active`: `$this->is_active`
  - `notes`: `$this->notes`
  - `source_database`: `$this->source_database`
  - `market_based_kg_co2e_per_unit`: `$this->market_based_kg_co2e_per_unit`
  - `source_reference_url`: `$this->source_reference_url`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', EsgEmissionFactor::class`
- **Service / Action Calls**: `$this->factors->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/sustainability/factors/install-examples`

- **Route Name**: `api.v1.sustainability.factors.install-examples`
- **Action**: `Modules\Sustainability\Http\Controllers\EmissionFactorController@installExamples`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['created' => $this->factors->installExamples($this->tenantId())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', EsgEmissionFactor::class`
- **Service / Action Calls**: `$this->factors->installExamples()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sustainability/factors/install-library`

- **Route Name**: `api.v1.sustainability.factors.install-library`
- **Action**: `Modules\Sustainability\Http\Controllers\EmissionFactorController@installLibrary`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['created' => $this->factors->installOfficialLibrary($this->tenantId())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', EsgEmissionFactor::class`
- **Service / Action Calls**: `$this->factors->installOfficialLibrary()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sustainability/factors/{id}`

- **Route Name**: `api.v1.sustainability.factors.show`
- **Action**: `Modules\Sustainability\Http\Controllers\EmissionFactorController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Sustainability\Http\Resources\EmissionFactorResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `version`: `$this->version`
  - `name`: `$this->name`
  - `activity_type`: `$this->activity_type`
  - `unit`: `$this->unit`
  - `scope`: `$this->scope`
  - `category`: `$this->category`
  - `kg_co2e_per_unit`: `$this->kg_co2e_per_unit`
  - `region`: `$this->region`
  - `source`: `$this->source`
  - `source_year`: `$this->source_year`
  - `is_example`: `$this->is_example`
  - `is_active`: `$this->is_active`
  - `notes`: `$this->notes`
  - `source_database`: `$this->source_database`
  - `market_based_kg_co2e_per_unit`: `$this->market_based_kg_co2e_per_unit`
  - `source_reference_url`: `$this->source_reference_url`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $factor`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/sustainability/factors/{id}`

- **Route Name**: `api.v1.sustainability.factors.update`
- **Action**: `Modules\Sustainability\Http\Controllers\EmissionFactorController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Sustainability\Http\Requests\EmissionFactorRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$rules = ['code' => ['required', 'string', 'max:60', 'regex:/^[A-Za-z0-9._-]+$/', Rule::unique('esg_emission_factors', 'code')->where('tenant_id', app(TenantContext::class)->getTenantId())], 'name' => ['required', 'string', 'max:190'], 'activity_type' => ['required', Rule::in(ActivityCatalog::types())], 'unit' => ['required', Rule::in(ActivityCatalog::units())], 'kg_co2e_per_unit' => ['required', 'numeric', 'min:0', 'max:1000000'], 'region' => ['nullable', Rule::in(ActivityCatalog::Regions)], 'source' => ['required', 'string', 'max:190'], 'source_year' => ['required', 'integer', 'min:1990', 'max:2100'], 'notes' => ['nullable', 'string', 'max:2000'], 'is_active' => ['nullable', 'boolean']];
if (!$this->isMethod('PUT')) {
    return $rules;
}
unset($rules['code']);
return array_map(static fn(array $rule): array => ['sometimes', ...$rule], $rules);`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Sustainability\Http\Resources\EmissionFactorResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `version`: `$this->version`
  - `name`: `$this->name`
  - `activity_type`: `$this->activity_type`
  - `unit`: `$this->unit`
  - `scope`: `$this->scope`
  - `category`: `$this->category`
  - `kg_co2e_per_unit`: `$this->kg_co2e_per_unit`
  - `region`: `$this->region`
  - `source`: `$this->source`
  - `source_year`: `$this->source_year`
  - `is_example`: `$this->is_example`
  - `is_active`: `$this->is_active`
  - `notes`: `$this->notes`
  - `source_database`: `$this->source_database`
  - `market_based_kg_co2e_per_unit`: `$this->market_based_kg_co2e_per_unit`
  - `source_reference_url`: `$this->source_reference_url`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $factor`
- **Service / Action Calls**: `$this->factors->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/sustainability/factors/{id}`

- **Route Name**: `api.v1.sustainability.factors.destroy`
- **Action**: `Modules\Sustainability\Http\Controllers\EmissionFactorController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- **JsonResource**: `Modules\Sustainability\Http\Resources\EmissionFactorResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `version`: `$this->version`
  - `name`: `$this->name`
  - `activity_type`: `$this->activity_type`
  - `unit`: `$this->unit`
  - `scope`: `$this->scope`
  - `category`: `$this->category`
  - `kg_co2e_per_unit`: `$this->kg_co2e_per_unit`
  - `region`: `$this->region`
  - `source`: `$this->source`
  - `source_year`: `$this->source_year`
  - `is_example`: `$this->is_example`
  - `is_active`: `$this->is_active`
  - `notes`: `$this->notes`
  - `source_database`: `$this->source_database`
  - `market_based_kg_co2e_per_unit`: `$this->market_based_kg_co2e_per_unit`
  - `source_reference_url`: `$this->source_reference_url`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $factor`
- **Service / Action Calls**: `$this->factors->remove()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `POST /api/v1/sustainability/factors/{id}/new-version`

- **Route Name**: `api.v1.sustainability.factors.new-version`
- **Action**: `Modules\Sustainability\Http\Controllers\EmissionFactorController@newVersion`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Sustainability\Http\Requests\NewFactorVersionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `kg_co2e_per_unit`: `['required', 'numeric', 'min:0', 'max:1000000']`
    - `source`: `['required', 'string', 'max:190']`
    - `source_year`: `['required', 'integer', 'min:1990', 'max:2100']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Sustainability\Http\Resources\EmissionFactorResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `version`: `$this->version`
  - `name`: `$this->name`
  - `activity_type`: `$this->activity_type`
  - `unit`: `$this->unit`
  - `scope`: `$this->scope`
  - `category`: `$this->category`
  - `kg_co2e_per_unit`: `$this->kg_co2e_per_unit`
  - `region`: `$this->region`
  - `source`: `$this->source`
  - `source_year`: `$this->source_year`
  - `is_example`: `$this->is_example`
  - `is_active`: `$this->is_active`
  - `notes`: `$this->notes`
  - `source_database`: `$this->source_database`
  - `market_based_kg_co2e_per_unit`: `$this->market_based_kg_co2e_per_unit`
  - `source_reference_url`: `$this->source_reference_url`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $factor`
- **Service / Action Calls**: `$this->factors->newVersion()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sustainability/inventory`

- **Route Name**: `api.v1.sustainability.inventory`
- **Action**: `Modules\Sustainability\Http\Controllers\InventoryController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `reporting_period_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $period === null ? null : $this->inventory->report($period)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', EsgReportingPeriod::class`
- **Service / Action Calls**: `$this->inventory->report()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sustainability/kpi-values`

- **Route Name**: `api.v1.sustainability.kpi-values.index`
- **Action**: `Modules\Sustainability\Http\Controllers\KpiController@values`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `reporting_period_id`: `['nullable', 'uuid']`
  - `kpi_definition_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Sustainability\Http\Resources\KpiValueResource`
  - `id`: `$this->id`
  - `kpi_definition_id`: `$this->kpi_definition_id`
  - `reporting_period_id`: `$this->reporting_period_id`
  - `value`: `$this->value`
  - `data_quality`: `$this->data_quality`
  - `notes`: `$this->notes`
  - `recorded_by`: `$this->recorded_by`
  - `kpi`: `$this->whenLoaded('definition', fn(): KpiDefinitionResource => new KpiDefinitionResource($this->definition))`
  - `target_met`: `$this->relationLoaded('definition') ? app(KpiService::class)->targetMet($this->definition, (string) $this->value) : null`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Sustainability\Http\Resources\KpiDefinitionResource`**:
    - `id`: `$this->id`
    - `code`: `$this->code`
    - `name`: `$this->name`
    - `pillar`: `$this->pillar`
    - `unit`: `$this->unit`
    - `direction`: `$this->direction`
    - `esrs_reference`: `$this->esrs_reference`
    - `target_value`: `$this->target_value`
    - `is_example`: `$this->is_example`
    - `is_active`: `$this->is_active`
    - `description`: `$this->description`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', EsgKpiValue::class`
- **Eager Loading (`with`/`load`)**: `'definition'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/sustainability/kpi-values`

- **Route Name**: `api.v1.sustainability.kpi-values.record`
- **Action**: `Modules\Sustainability\Http\Controllers\KpiController@record`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Sustainability\Http\Requests\KpiValueRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `kpi_definition_id`: `['required', 'uuid', $this->tenantOwns('esg_kpi_definitions')]`
    - `reporting_period_id`: `['required', 'uuid', $this->tenantOwns('esg_reporting_periods')]`
    - `value`: `['required', 'numeric', 'min:-999999999999', 'max:999999999999']`
    - `data_quality`: `['nullable', Rule::in(ActivityCatalog::DataQualities)]`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Sustainability\Http\Resources\KpiValueResource`
  - `id`: `$this->id`
  - `kpi_definition_id`: `$this->kpi_definition_id`
  - `reporting_period_id`: `$this->reporting_period_id`
  - `value`: `$this->value`
  - `data_quality`: `$this->data_quality`
  - `notes`: `$this->notes`
  - `recorded_by`: `$this->recorded_by`
  - `kpi`: `$this->whenLoaded('definition', fn(): KpiDefinitionResource => new KpiDefinitionResource($this->definition))`
  - `target_met`: `$this->relationLoaded('definition') ? app(KpiService::class)->targetMet($this->definition, (string) $this->value) : null`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Sustainability\Http\Resources\KpiDefinitionResource`**:
    - `id`: `$this->id`
    - `code`: `$this->code`
    - `name`: `$this->name`
    - `pillar`: `$this->pillar`
    - `unit`: `$this->unit`
    - `direction`: `$this->direction`
    - `esrs_reference`: `$this->esrs_reference`
    - `target_value`: `$this->target_value`
    - `is_example`: `$this->is_example`
    - `is_active`: `$this->is_active`
    - `description`: `$this->description`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', EsgKpiValue::class`
- **Eager Loading (`with`/`load`)**: `'definition'`
- **Service / Action Calls**: `$this->kpis->record()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sustainability/kpis`

- **Route Name**: `api.v1.sustainability.kpis.index`
- **Action**: `Modules\Sustainability\Http\Controllers\KpiController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `pillar`: `['nullable', Rule::in(EsgKpiDefinition::Pillars)]`
  - `is_active`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Sustainability\Http\Resources\KpiDefinitionResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `pillar`: `$this->pillar`
  - `unit`: `$this->unit`
  - `direction`: `$this->direction`
  - `esrs_reference`: `$this->esrs_reference`
  - `target_value`: `$this->target_value`
  - `is_example`: `$this->is_example`
  - `is_active`: `$this->is_active`
  - `description`: `$this->description`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', EsgKpiDefinition::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sustainability/kpis`

- **Route Name**: `api.v1.sustainability.kpis.store`
- **Action**: `Modules\Sustainability\Http\Controllers\KpiController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Sustainability\Http\Requests\KpiDefinitionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$rules = ['code' => ['required', 'string', 'max:60', 'regex:/^[a-z0-9_]+$/', Rule::unique('esg_kpi_definitions', 'code')->where('tenant_id', app(TenantContext::class)->getTenantId())], 'name' => ['required', 'string', 'max:190'], 'pillar' => ['required', Rule::in(EsgKpiDefinition::Pillars)], 'unit' => ['required', 'string', 'max:20'], 'direction' => ['nullable', Rule::in(EsgKpiDefinition::Directions)], 'esrs_reference' => ['nullable', 'string', 'max:30'], 'target_value' => ['nullable', 'numeric', 'min:-999999999999', 'max:999999999999'], 'description' => ['nullable', 'string', 'max:2000'], 'is_active' => ['nullable', 'boolean']];
if (!$this->isMethod('PUT')) {
    return $rules;
}
unset($rules['code']);
return array_map(static fn(array $rule): array => ['sometimes', ...$rule], $rules);`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Sustainability\Http\Resources\KpiDefinitionResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `pillar`: `$this->pillar`
  - `unit`: `$this->unit`
  - `direction`: `$this->direction`
  - `esrs_reference`: `$this->esrs_reference`
  - `target_value`: `$this->target_value`
  - `is_example`: `$this->is_example`
  - `is_active`: `$this->is_active`
  - `description`: `$this->description`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', EsgKpiDefinition::class`
- **Service / Action Calls**: `$this->kpis->createDefinition()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/sustainability/kpis/install-defaults`

- **Route Name**: `api.v1.sustainability.kpis.install-defaults`
- **Action**: `Modules\Sustainability\Http\Controllers\KpiController@installDefaults`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['created' => $this->kpis->installDefaults($this->tenantId())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', EsgKpiDefinition::class`
- **Service / Action Calls**: `$this->kpis->installDefaults()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/sustainability/kpis/{id}`

- **Route Name**: `api.v1.sustainability.kpis.update`
- **Action**: `Modules\Sustainability\Http\Controllers\KpiController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Sustainability\Http\Requests\KpiDefinitionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$rules = ['code' => ['required', 'string', 'max:60', 'regex:/^[a-z0-9_]+$/', Rule::unique('esg_kpi_definitions', 'code')->where('tenant_id', app(TenantContext::class)->getTenantId())], 'name' => ['required', 'string', 'max:190'], 'pillar' => ['required', Rule::in(EsgKpiDefinition::Pillars)], 'unit' => ['required', 'string', 'max:20'], 'direction' => ['nullable', Rule::in(EsgKpiDefinition::Directions)], 'esrs_reference' => ['nullable', 'string', 'max:30'], 'target_value' => ['nullable', 'numeric', 'min:-999999999999', 'max:999999999999'], 'description' => ['nullable', 'string', 'max:2000'], 'is_active' => ['nullable', 'boolean']];
if (!$this->isMethod('PUT')) {
    return $rules;
}
unset($rules['code']);
return array_map(static fn(array $rule): array => ['sometimes', ...$rule], $rules);`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Sustainability\Http\Resources\KpiDefinitionResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `pillar`: `$this->pillar`
  - `unit`: `$this->unit`
  - `direction`: `$this->direction`
  - `esrs_reference`: `$this->esrs_reference`
  - `target_value`: `$this->target_value`
  - `is_example`: `$this->is_example`
  - `is_active`: `$this->is_active`
  - `description`: `$this->description`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $definition`
- **Service / Action Calls**: `$this->kpis->updateDefinition()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sustainability/materiality-assessments`

- **Route Name**: `api.v1.sustainability.materiality.index`
- **Action**: `Modules\Sustainability\Http\Controllers\MaterialityController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Sustainability\Http\Resources\MaterialityAssessmentResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `reporting_period_id`: `$this->reporting_period_id`
  - `threshold`: `$this->threshold`
  - `status`: `$this->status`
  - `notes`: `$this->notes`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `approved_by`: `$this->approved_by`
  - `topics`: `$topics?->map(fn(EsgMaterialityTopic $topic): array => ['id' => $topic->id, 'esrs_code' => $topic->esrs_code, 'name' => $topic->name, 'impact_score' => $topic->impact_score, 'financial_score' => $topic->financial_score, 'is_material' => $topic->is_material, 'materiality_type' => $this->typeOf($topic), 'rationale' => $topic->rationale])->values()->all()`
  - `material_topics_count`: `$topics?->where('is_material', true)->count()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', EsgMaterialityAssessment::class`
- **Eager Loading (`with`/`load`)**: `'topics'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sustainability/materiality-assessments`

- **Route Name**: `api.v1.sustainability.materiality.store`
- **Action**: `Modules\Sustainability\Http\Controllers\MaterialityController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Sustainability\Http\Requests\MaterialityAssessmentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$rules = ['name' => ['required', 'string', 'max:190'], 'reporting_period_id' => ['nullable', 'uuid', $this->tenantOwns('esg_reporting_periods')], 'threshold' => ['nullable', 'numeric', 'between:0.5,5'], 'notes' => ['nullable', 'string', 'max:2000']];
if ($this->isMethod('PUT')) {
    $rules = array_map(static fn(array $rule): array => ['sometimes', ...$rule], $rules);
}
return $rules + ['topics' => ['sometimes', 'array', 'max:60'], 'topics.*.esrs_code' => ['required', Rule::in(EsgMaterialityTopic::EsrsCodes)], 'topics.*.name' => ['required', 'string', 'max:190', 'distinct'], 'topics.*.impact_score' => ['required', 'numeric', 'between:0,5'], 'topics.*.financial_score' => ['required', 'numeric', 'between:0,5'], 'topics.*.rationale' => ['nullable', 'string', 'max:2000']];`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Sustainability\Http\Resources\MaterialityAssessmentResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `reporting_period_id`: `$this->reporting_period_id`
  - `threshold`: `$this->threshold`
  - `status`: `$this->status`
  - `notes`: `$this->notes`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `approved_by`: `$this->approved_by`
  - `topics`: `$topics?->map(fn(EsgMaterialityTopic $topic): array => ['id' => $topic->id, 'esrs_code' => $topic->esrs_code, 'name' => $topic->name, 'impact_score' => $topic->impact_score, 'financial_score' => $topic->financial_score, 'is_material' => $topic->is_material, 'materiality_type' => $this->typeOf($topic), 'rationale' => $topic->rationale])->values()->all()`
  - `material_topics_count`: `$topics?->where('is_material', true)->count()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', EsgMaterialityAssessment::class`
- **Service / Action Calls**: `$this->materiality->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sustainability/materiality-assessments/{id}`

- **Route Name**: `api.v1.sustainability.materiality.show`
- **Action**: `Modules\Sustainability\Http\Controllers\MaterialityController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Sustainability\Http\Resources\MaterialityAssessmentResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `reporting_period_id`: `$this->reporting_period_id`
  - `threshold`: `$this->threshold`
  - `status`: `$this->status`
  - `notes`: `$this->notes`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `approved_by`: `$this->approved_by`
  - `topics`: `$topics?->map(fn(EsgMaterialityTopic $topic): array => ['id' => $topic->id, 'esrs_code' => $topic->esrs_code, 'name' => $topic->name, 'impact_score' => $topic->impact_score, 'financial_score' => $topic->financial_score, 'is_material' => $topic->is_material, 'materiality_type' => $this->typeOf($topic), 'rationale' => $topic->rationale])->values()->all()`
  - `material_topics_count`: `$topics?->where('is_material', true)->count()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $assessment`
- **Eager Loading (`with`/`load`)**: `'topics'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/sustainability/materiality-assessments/{id}`

- **Route Name**: `api.v1.sustainability.materiality.update`
- **Action**: `Modules\Sustainability\Http\Controllers\MaterialityController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Sustainability\Http\Requests\MaterialityAssessmentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$rules = ['name' => ['required', 'string', 'max:190'], 'reporting_period_id' => ['nullable', 'uuid', $this->tenantOwns('esg_reporting_periods')], 'threshold' => ['nullable', 'numeric', 'between:0.5,5'], 'notes' => ['nullable', 'string', 'max:2000']];
if ($this->isMethod('PUT')) {
    $rules = array_map(static fn(array $rule): array => ['sometimes', ...$rule], $rules);
}
return $rules + ['topics' => ['sometimes', 'array', 'max:60'], 'topics.*.esrs_code' => ['required', Rule::in(EsgMaterialityTopic::EsrsCodes)], 'topics.*.name' => ['required', 'string', 'max:190', 'distinct'], 'topics.*.impact_score' => ['required', 'numeric', 'between:0,5'], 'topics.*.financial_score' => ['required', 'numeric', 'between:0,5'], 'topics.*.rationale' => ['nullable', 'string', 'max:2000']];`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Sustainability\Http\Resources\MaterialityAssessmentResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `reporting_period_id`: `$this->reporting_period_id`
  - `threshold`: `$this->threshold`
  - `status`: `$this->status`
  - `notes`: `$this->notes`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `approved_by`: `$this->approved_by`
  - `topics`: `$topics?->map(fn(EsgMaterialityTopic $topic): array => ['id' => $topic->id, 'esrs_code' => $topic->esrs_code, 'name' => $topic->name, 'impact_score' => $topic->impact_score, 'financial_score' => $topic->financial_score, 'is_material' => $topic->is_material, 'materiality_type' => $this->typeOf($topic), 'rationale' => $topic->rationale])->values()->all()`
  - `material_topics_count`: `$topics?->where('is_material', true)->count()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $assessment`
- **Service / Action Calls**: `$this->materiality->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sustainability/materiality-assessments/{id}/approve`

- **Route Name**: `api.v1.sustainability.materiality.approve`
- **Action**: `Modules\Sustainability\Http\Controllers\MaterialityController@approve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Sustainability\Http\Resources\MaterialityAssessmentResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `reporting_period_id`: `$this->reporting_period_id`
  - `threshold`: `$this->threshold`
  - `status`: `$this->status`
  - `notes`: `$this->notes`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `approved_by`: `$this->approved_by`
  - `topics`: `$topics?->map(fn(EsgMaterialityTopic $topic): array => ['id' => $topic->id, 'esrs_code' => $topic->esrs_code, 'name' => $topic->name, 'impact_score' => $topic->impact_score, 'financial_score' => $topic->financial_score, 'is_material' => $topic->is_material, 'materiality_type' => $this->typeOf($topic), 'rationale' => $topic->rationale])->values()->all()`
  - `material_topics_count`: `$topics?->where('is_material', true)->count()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'approve', $assessment`
- **Service / Action Calls**: `$this->materiality->approve()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sustainability/periods`

- **Route Name**: `api.v1.sustainability.periods.index`
- **Action**: `Modules\Sustainability\Http\Controllers\ReportingPeriodController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `status`: `['nullable', Rule::in(EsgReportingPeriod::Statuses)]`
  - `legal_entity_id`: `['nullable', 'uuid']`
  - `standard`: `['nullable', Rule::in(EsgReportingPeriod::Standards)]`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Sustainability\Http\Resources\ReportingPeriodResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `starts_on`: `$this->starts_on->toDateString()`
  - `ends_on`: `$this->ends_on->toDateString()`
  - `status`: `$this->status`
  - `revenue`: `$this->revenue`
  - `currency`: `$this->currency`
  - `employees_fte`: `$this->employees_fte`
  - `legal_entity_id`: `$this->legal_entity_id`
  - `year`: `$this->year ?? (int) $this->starts_on->format('Y')`
  - `standard`: `$this->standard`
  - `notes`: `$this->notes`
  - `verified_by`: `$this->verified_by`
  - `verified_at`: `$this->verified_at?->toIso8601String()`
  - `published_at`: `$this->published_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `closed_by`: `$this->closed_by`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', EsgReportingPeriod::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sustainability/periods`

- **Route Name**: `api.v1.sustainability.periods.store`
- **Action**: `Modules\Sustainability\Http\Controllers\ReportingPeriodController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Sustainability\Http\Requests\ReportingPeriodRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$rules = ['name' => ['required', 'string', 'max:120'], 'starts_on' => ['required', 'date_format:Y-m-d'], 'ends_on' => ['required', 'date_format:Y-m-d', 'after_or_equal:starts_on'], 'revenue' => ['nullable', 'numeric', 'min:0', 'max:999999999999999'], 'currency' => ['nullable', Rule::in(['EUR', 'CHF'])], 'employees_fte' => ['nullable', 'numeric', 'min:0', 'max:9999999'], 'legal_entity_id' => ['nullable', 'uuid'], 'year' => ['nullable', 'integer', 'min:1990', 'max:2100'], 'standard' => ['nullable', Rule::in(EsgReportingPeriod::Standards)], 'notes' => ['nullable', 'string', 'max:2000']];
return $this->isMethod('PUT') ? array_map(static fn(array $rule): array => ['sometimes', ...$rule], $rules) : $rules;`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Sustainability\Http\Resources\ReportingPeriodResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `starts_on`: `$this->starts_on->toDateString()`
  - `ends_on`: `$this->ends_on->toDateString()`
  - `status`: `$this->status`
  - `revenue`: `$this->revenue`
  - `currency`: `$this->currency`
  - `employees_fte`: `$this->employees_fte`
  - `legal_entity_id`: `$this->legal_entity_id`
  - `year`: `$this->year ?? (int) $this->starts_on->format('Y')`
  - `standard`: `$this->standard`
  - `notes`: `$this->notes`
  - `verified_by`: `$this->verified_by`
  - `verified_at`: `$this->verified_at?->toIso8601String()`
  - `published_at`: `$this->published_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `closed_by`: `$this->closed_by`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', EsgReportingPeriod::class`
- **Service / Action Calls**: `$this->periods->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sustainability/periods/{id}`

- **Route Name**: `api.v1.sustainability.periods.show`
- **Action**: `Modules\Sustainability\Http\Controllers\ReportingPeriodController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Sustainability\Http\Resources\ReportingPeriodResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `starts_on`: `$this->starts_on->toDateString()`
  - `ends_on`: `$this->ends_on->toDateString()`
  - `status`: `$this->status`
  - `revenue`: `$this->revenue`
  - `currency`: `$this->currency`
  - `employees_fte`: `$this->employees_fte`
  - `legal_entity_id`: `$this->legal_entity_id`
  - `year`: `$this->year ?? (int) $this->starts_on->format('Y')`
  - `standard`: `$this->standard`
  - `notes`: `$this->notes`
  - `verified_by`: `$this->verified_by`
  - `verified_at`: `$this->verified_at?->toIso8601String()`
  - `published_at`: `$this->published_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `closed_by`: `$this->closed_by`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $period`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/sustainability/periods/{id}`

- **Route Name**: `api.v1.sustainability.periods.update`
- **Action**: `Modules\Sustainability\Http\Controllers\ReportingPeriodController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Sustainability\Http\Requests\ReportingPeriodRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$rules = ['name' => ['required', 'string', 'max:120'], 'starts_on' => ['required', 'date_format:Y-m-d'], 'ends_on' => ['required', 'date_format:Y-m-d', 'after_or_equal:starts_on'], 'revenue' => ['nullable', 'numeric', 'min:0', 'max:999999999999999'], 'currency' => ['nullable', Rule::in(['EUR', 'CHF'])], 'employees_fte' => ['nullable', 'numeric', 'min:0', 'max:9999999'], 'legal_entity_id' => ['nullable', 'uuid'], 'year' => ['nullable', 'integer', 'min:1990', 'max:2100'], 'standard' => ['nullable', Rule::in(EsgReportingPeriod::Standards)], 'notes' => ['nullable', 'string', 'max:2000']];
return $this->isMethod('PUT') ? array_map(static fn(array $rule): array => ['sometimes', ...$rule], $rules) : $rules;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Sustainability\Http\Resources\ReportingPeriodResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `starts_on`: `$this->starts_on->toDateString()`
  - `ends_on`: `$this->ends_on->toDateString()`
  - `status`: `$this->status`
  - `revenue`: `$this->revenue`
  - `currency`: `$this->currency`
  - `employees_fte`: `$this->employees_fte`
  - `legal_entity_id`: `$this->legal_entity_id`
  - `year`: `$this->year ?? (int) $this->starts_on->format('Y')`
  - `standard`: `$this->standard`
  - `notes`: `$this->notes`
  - `verified_by`: `$this->verified_by`
  - `verified_at`: `$this->verified_at?->toIso8601String()`
  - `published_at`: `$this->published_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `closed_by`: `$this->closed_by`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $period`
- **Service / Action Calls**: `$this->periods->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sustainability/periods/{id}/auto-calculate`

- **Route Name**: `api.v1.sustainability.periods.auto-calculate`
- **Action**: `Modules\Sustainability\Http\Controllers\CockpitController@autoCalculate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->sync->sync($period, $this->userId())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $period`
- **Service / Action Calls**: `$this->sync->sync()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sustainability/periods/{id}/close`

- **Route Name**: `api.v1.sustainability.periods.close`
- **Action**: `Modules\Sustainability\Http\Controllers\ReportingPeriodController@close`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Sustainability\Http\Resources\ReportingPeriodResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `starts_on`: `$this->starts_on->toDateString()`
  - `ends_on`: `$this->ends_on->toDateString()`
  - `status`: `$this->status`
  - `revenue`: `$this->revenue`
  - `currency`: `$this->currency`
  - `employees_fte`: `$this->employees_fte`
  - `legal_entity_id`: `$this->legal_entity_id`
  - `year`: `$this->year ?? (int) $this->starts_on->format('Y')`
  - `standard`: `$this->standard`
  - `notes`: `$this->notes`
  - `verified_by`: `$this->verified_by`
  - `verified_at`: `$this->verified_at?->toIso8601String()`
  - `published_at`: `$this->published_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `closed_by`: `$this->closed_by`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $period`
- **Service / Action Calls**: `$this->periods->close()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sustainability/periods/{id}/emission-entries`

- **Route Name**: `api.v1.sustainability.emission-entries.index`
- **Action**: `Modules\Sustainability\Http\Controllers\EmissionEntryController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Sustainability\Http\Requests\EmissionEntryFilterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `scope`: `['nullable', Rule::in([1, 2, 3])]`
    - `category`: `['nullable', 'string', 'max:60']`
    - `source_document_type`: `['nullable', 'string', 'max:60']`
    - `origin`: `['nullable', Rule::in([EsgActivityRecord::OriginManual, EsgActivityRecord::OriginAutomatic, EsgActivityRecord::OriginOcr])]`
    - `is_verified`: `['nullable', 'boolean']`
    - `activity_type`: `['nullable', Rule::in(ActivityCatalog::types())]`
    - `search`: `['nullable', 'string', 'max:100']`
    - `sort`: `['nullable', Rule::in(['activity_date', 'co2e_kg', 'scope', 'category'])]`
    - `direction`: `['nullable', Rule::in(['asc', 'desc'])]`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Sustainability\Http\Resources\EmissionEntryResource`
  - `id`: `$this->id`
  - `reporting_period_id`: `$this->reporting_period_id`
  - `scope`: `$this->scope`
  - `scope_code`: `GhgCategory::scopeCodeOf($this->scope)`
  - `category`: `$this->category`
  - `ghg_category`: `GhgCategory::codeOf($this->category)`
  - `calculation_method`: `$this->calculation_method`
  - `origin`: `$this->origin`
  - `activity_type`: `$this->activity_type`
  - `activity_date`: `$this->activity_date->toDateString()`
  - `activity_quantity`: `$this->quantity`
  - `activity_unit`: `$this->unit`
  - `source_document_type`: `$this->source_type`
  - `source_document_id`: `$this->source_id`
  - `source_document_number`: `$this->source_document_number`
  - `source_document_date`: `$this->source_document_date?->toDateString()`
  - `emission_factor_id`: `$this->emission_factor_id`
  - `applied_factor_value`: `$this->factor_kg_co2e_per_unit`
  - `factor_code`: `$this->factor_code`
  - `factor_version`: `$this->factor_version`
  - `factor_source`: `$this->factor_source`
  - `factor`: `$factor === null ? null : ['source_database' => $factor->source_database, 'region' => $factor->region, 'source_year' => $factor->source_year, 'source_reference_url' => $factor->source_reference_url, 'market_based_kg_co2e_per_unit' => $factor->market_based_kg_co2e_per_unit]`
  - `co2e_kg`: `$this->co2e_kg`
  - `market_based_co2e_kg`: `$this->market_based_co2e_kg`
  - `formula`: `$metadata['formula']['expression'] ?? null`
  - `data_quality`: `$this->data_quality`
  - `site`: `$this->site`
  - `reference`: `$this->reference`
  - `notes`: `$this->notes`
  - `is_verified`: `$this->is_verified`
  - `verified_by`: `$this->verified_by`
  - `verified_at`: `$this->verified_at?->toIso8601String()`
  - `audit_trail_metadata`: `$metadata`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $period`
- **Service / Action Calls**: `$this->ledger->paginate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sustainability/periods/{id}/emission-entries`

- **Route Name**: `api.v1.sustainability.emission-entries.store`
- **Action**: `Modules\Sustainability\Http\Controllers\EmissionEntryController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Sustainability\Http\Requests\EmissionEntryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$rules = ['emission_factor_id' => ['nullable', 'uuid', $this->tenantOwns('esg_emission_factors')], 'activity_type' => ['required_without:emission_factor_id', 'nullable', Rule::in(ActivityCatalog::types())], 'region' => ['nullable', Rule::in(ActivityCatalog::Regions)], 'activity_date' => ['required', 'date_format:Y-m-d'], 'quantity' => ['required', 'numeric', 'gt:0', 'max:9999999999999'], 'unit' => ['required', Rule::in(ActivityCatalog::units())], 'calculation_method' => ['nullable', Rule::in(GhgCategory::Methods)], 'data_quality' => ['nullable', Rule::in(ActivityCatalog::DataQualities)], 'renewable_certificate' => ['nullable', 'boolean'], 'market_factor' => ['nullable', 'numeric', 'min:0', 'max:1000'], 'source_type' => ['nullable', 'string', 'max:60'], 'source_id' => ['nullable', 'uuid'], 'source_document_number' => ['nullable', 'string', 'max:120'], 'source_document_date' => ['nullable', 'date_format:Y-m-d'], 'site' => ['nullable', 'string', 'max:120'], 'reference' => ['nullable', 'string', 'max:120'], 'notes' => ['nullable', 'string', 'max:2000']];
return $this->isMethod('PUT') ? array_map(static fn(array $rule): array => ['sometimes', ...$rule], $rules) : $rules;`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Sustainability\Http\Resources\EmissionEntryResource`
  - `id`: `$this->id`
  - `reporting_period_id`: `$this->reporting_period_id`
  - `scope`: `$this->scope`
  - `scope_code`: `GhgCategory::scopeCodeOf($this->scope)`
  - `category`: `$this->category`
  - `ghg_category`: `GhgCategory::codeOf($this->category)`
  - `calculation_method`: `$this->calculation_method`
  - `origin`: `$this->origin`
  - `activity_type`: `$this->activity_type`
  - `activity_date`: `$this->activity_date->toDateString()`
  - `activity_quantity`: `$this->quantity`
  - `activity_unit`: `$this->unit`
  - `source_document_type`: `$this->source_type`
  - `source_document_id`: `$this->source_id`
  - `source_document_number`: `$this->source_document_number`
  - `source_document_date`: `$this->source_document_date?->toDateString()`
  - `emission_factor_id`: `$this->emission_factor_id`
  - `applied_factor_value`: `$this->factor_kg_co2e_per_unit`
  - `factor_code`: `$this->factor_code`
  - `factor_version`: `$this->factor_version`
  - `factor_source`: `$this->factor_source`
  - `factor`: `$factor === null ? null : ['source_database' => $factor->source_database, 'region' => $factor->region, 'source_year' => $factor->source_year, 'source_reference_url' => $factor->source_reference_url, 'market_based_kg_co2e_per_unit' => $factor->market_based_kg_co2e_per_unit]`
  - `co2e_kg`: `$this->co2e_kg`
  - `market_based_co2e_kg`: `$this->market_based_co2e_kg`
  - `formula`: `$metadata['formula']['expression'] ?? null`
  - `data_quality`: `$this->data_quality`
  - `site`: `$this->site`
  - `reference`: `$this->reference`
  - `notes`: `$this->notes`
  - `is_verified`: `$this->is_verified`
  - `verified_by`: `$this->verified_by`
  - `verified_at`: `$this->verified_at?->toIso8601String()`
  - `audit_trail_metadata`: `$metadata`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $period`
- **Eager Loading (`with`/`load`)**: `'emissionFactor'`
- **Service / Action Calls**: `$this->entries->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sustainability/periods/{id}/esrs`

- **Route Name**: `api.v1.sustainability.periods.esrs`
- **Action**: `Modules\Sustainability\Http\Controllers\EsrsController@package`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `standard`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Sustainability\Http\Resources\EsrsDatapointResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `standard`: `$this->standard`
  - `disclosure`: `$this->disclosure`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `data_type`: `$this->data_type`
  - `unit`: `$this->unit`
  - `is_mandatory`: `$this->is_mandatory`
  - `auto_source`: `$this->auto_source`
  - `sort_order`: `$this->sort_order`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $period`
- **Service / Action Calls**: `$this->esrs->packageOf()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sustainability/periods/{id}/esrs/completeness`

- **Route Name**: `api.v1.sustainability.periods.esrs.completeness`
- **Action**: `Modules\Sustainability\Http\Controllers\EsrsController@completeness`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->esrs->completeness($period)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $period`
- **Service / Action Calls**: `$this->esrs->completeness()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sustainability/periods/{id}/esrs/sync-inventory`

- **Route Name**: `api.v1.sustainability.periods.esrs.sync-inventory`
- **Action**: `Modules\Sustainability\Http\Controllers\EsrsController@syncInventory`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json($this->esrs->syncFromInventory($period, $this->userId()))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $period`
- **Service / Action Calls**: `$this->esrs->syncFromInventory()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/sustainability/periods/{id}/esrs/values`

- **Route Name**: `api.v1.sustainability.periods.esrs.values`
- **Action**: `Modules\Sustainability\Http\Controllers\EsrsController@recordValues`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Sustainability\Http\Requests\EsrsValuesRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `values`: `['required', 'array', 'min:1', 'max:200']`
    - `values.*.datapoint_id`: `['required', 'uuid']`
    - `values.*.status`: `['nullable', Rule::in(EsgEsrsDatapointValue::Statuses)]`
    - `values.*.value_number`: `['nullable', 'numeric', 'min:-999999999999999999', 'max:999999999999999999']`
    - `values.*.value_text`: `['nullable', 'string', 'max:20000']`
    - `values.*.value_boolean`: `['nullable', 'boolean']`
    - `values.*.omission_reason`: `['nullable', 'string', 'max:2000']`
    - `values.*.notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => array_map(fn(EsgEsrsDatapointValue $value): array => $this->valueOf($value), $saved)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $period`
- **Service / Action Calls**: `$this->esrs->recordValues()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sustainability/periods/{id}/footprint`

- **Route Name**: `api.v1.sustainability.periods.footprint`
- **Action**: `Modules\Sustainability\Http\Controllers\CockpitController@footprint`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->footprint->report($period)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $period`
- **Service / Action Calls**: `$this->footprint->report()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sustainability/periods/{id}/publish`

- **Route Name**: `api.v1.sustainability.periods.publish`
- **Action**: `Modules\Sustainability\Http\Controllers\CockpitController@publish`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Sustainability\Http\Resources\ReportingPeriodResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `starts_on`: `$this->starts_on->toDateString()`
  - `ends_on`: `$this->ends_on->toDateString()`
  - `status`: `$this->status`
  - `revenue`: `$this->revenue`
  - `currency`: `$this->currency`
  - `employees_fte`: `$this->employees_fte`
  - `legal_entity_id`: `$this->legal_entity_id`
  - `year`: `$this->year ?? (int) $this->starts_on->format('Y')`
  - `standard`: `$this->standard`
  - `notes`: `$this->notes`
  - `verified_by`: `$this->verified_by`
  - `verified_at`: `$this->verified_at?->toIso8601String()`
  - `published_at`: `$this->published_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `closed_by`: `$this->closed_by`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'approve', $period`
- **Service / Action Calls**: `$this->periods->publish()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sustainability/periods/{id}/reopen`

- **Route Name**: `api.v1.sustainability.periods.reopen`
- **Action**: `Modules\Sustainability\Http\Controllers\ReportingPeriodController@reopen`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Sustainability\Http\Resources\ReportingPeriodResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `starts_on`: `$this->starts_on->toDateString()`
  - `ends_on`: `$this->ends_on->toDateString()`
  - `status`: `$this->status`
  - `revenue`: `$this->revenue`
  - `currency`: `$this->currency`
  - `employees_fte`: `$this->employees_fte`
  - `legal_entity_id`: `$this->legal_entity_id`
  - `year`: `$this->year ?? (int) $this->starts_on->format('Y')`
  - `standard`: `$this->standard`
  - `notes`: `$this->notes`
  - `verified_by`: `$this->verified_by`
  - `verified_at`: `$this->verified_at?->toIso8601String()`
  - `published_at`: `$this->published_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `closed_by`: `$this->closed_by`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'approve', $period`
- **Service / Action Calls**: `$this->periods->reopen()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sustainability/periods/{id}/reports`

- **Route Name**: `api.v1.sustainability.periods.reports.index`
- **Action**: `Modules\Sustainability\Http\Controllers\DisclosureReportController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Sustainability\Http\Resources\DisclosureReportResource`
  - `id`: `$this->id`
  - `reporting_period_id`: `$this->reporting_period_id`
  - `standard`: `$this->standard`
  - `format`: `$this->format`
  - `locale`: `$this->locale`
  - `file_name`: `$this->file_name`
  - `size_bytes`: `$this->size_bytes`
  - `checksum_sha256`: `$this->checksum_sha256`
  - `generated_by`: `$this->generated_by`
  - `generated_at`: `$this->generated_at->toIso8601String()`
  - `download_url`: `"/api/v1/sustainability/reports/{$this->id}/download"`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $period`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sustainability/periods/{id}/reports`

- **Route Name**: `api.v1.sustainability.periods.reports.store`
- **Action**: `Modules\Sustainability\Http\Controllers\DisclosureReportController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Sustainability\Http\Requests\DisclosureReportRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `standard`: `['required', Rule::in(EsgReportingPeriod::Standards)]`
    - `format`: `['required', Rule::in(EsgDisclosureReport::Formats)]`
    - `locale`: `['nullable', Rule::in(['it', 'en', 'de', 'fr'])]`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Sustainability\Http\Resources\DisclosureReportResource`
  - `id`: `$this->id`
  - `reporting_period_id`: `$this->reporting_period_id`
  - `standard`: `$this->standard`
  - `format`: `$this->format`
  - `locale`: `$this->locale`
  - `file_name`: `$this->file_name`
  - `size_bytes`: `$this->size_bytes`
  - `checksum_sha256`: `$this->checksum_sha256`
  - `generated_by`: `$this->generated_by`
  - `generated_at`: `$this->generated_at->toIso8601String()`
  - `download_url`: `"/api/v1/sustainability/reports/{$this->id}/download"`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $period`
- **Service / Action Calls**: `$this->reports->generate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sustainability/periods/{id}/scope3`

- **Route Name**: `api.v1.sustainability.periods.scope3`
- **Action**: `Modules\Sustainability\Http\Controllers\Scope3Controller@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->scope3->report($period)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $period`
- **Service / Action Calls**: `$this->scope3->report()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sustainability/periods/{id}/social-governance`

- **Route Name**: `api.v1.sustainability.periods.social-governance`
- **Action**: `Modules\Sustainability\Http\Controllers\SocialGovernanceController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Sustainability\Http\Resources\SocialGovernanceResource`
  - `id`: `$this->id`
  - `reporting_period_id`: `$this->reporting_period_id`
  - `snapshot_date`: `$this->snapshot_date->toDateString()`
  - `headcount`: `$this->headcount`
  - `fte`: `$this->fte`
  - `female_count`: `$this->female_count`
  - `male_count`: `$this->male_count`
  - `other_gender_count`: `$this->other_gender_count`
  - `gender_pay_gap_unadjusted_percent`: `$this->gender_pay_gap_unadjusted_percent`
  - `gender_pay_gap_adjusted_percent`: `$this->gender_pay_gap_adjusted_percent`
  - `turnover_rate_percent`: `$this->turnover_rate_percent`
  - `training_hours_per_employee`: `$this->training_hours_per_employee`
  - `recordable_injuries`: `$this->recordable_injuries`
  - `hours_worked`: `$this->hours_worked`
  - `lost_days`: `$this->lost_days`
  - `ltifr`: `$this->ltifr`
  - `severity_rate`: `$this->severity_rate`
  - `model_231_compliance_score`: `$this->model_231_compliance_score`
  - `whistleblowing_audit_status`: `$this->whistleblowing_audit_status`
  - `board_female_percent`: `$this->board_female_percent`
  - `source_summary`: `$this->source_summary`
  - `is_manual_override`: `$this->is_manual_override`
  - `override_reason`: `$this->override_reason`
  - `verified_at`: `$this->verified_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $period`
- **Service / Action Calls**: `$this->metrics->latest()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sustainability/periods/{id}/social-governance/override`

- **Route Name**: `api.v1.sustainability.periods.social-governance.override`
- **Action**: `Modules\Sustainability\Http\Controllers\SocialGovernanceController@override`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Sustainability\Http\Requests\SocialGovernanceOverrideRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['required', 'string', 'min:3', 'max:1000']`
    - `headcount`: `['nullable', 'integer', 'min:0', 'max:10000000']`
    - `fte`: `['nullable', 'numeric', 'min:0', 'max:10000000']`
    - `female_count`: `['nullable', 'integer', 'min:0', 'max:10000000']`
    - `male_count`: `['nullable', 'integer', 'min:0', 'max:10000000']`
    - `other_gender_count`: `['nullable', 'integer', 'min:0', 'max:10000000']`
    - `gender_pay_gap_unadjusted_percent`: `$percent`
    - `gender_pay_gap_adjusted_percent`: `$percent`
    - `turnover_rate_percent`: `['nullable', 'numeric', 'min:0', 'max:1000']`
    - `training_hours_per_employee`: `['nullable', 'numeric', 'min:0', 'max:10000']`
    - `recordable_injuries`: `['nullable', 'integer', 'min:0', 'max:1000000']`
    - `hours_worked`: `['nullable', 'numeric', 'min:0', 'max:999999999999']`
    - `lost_days`: `['nullable', 'integer', 'min:0', 'max:10000000']`
    - `ltifr`: `['nullable', 'numeric', 'min:0', 'max:1000000']`
    - `severity_rate`: `['nullable', 'numeric', 'min:0', 'max:1000000']`
    - `model_231_compliance_score`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `whistleblowing_audit_status`: `['nullable', Rule::in(['not_available', 'not_audited', 'compliant', 'findings_open'])]`
    - `board_female_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Sustainability\Http\Resources\SocialGovernanceResource`
  - `id`: `$this->id`
  - `reporting_period_id`: `$this->reporting_period_id`
  - `snapshot_date`: `$this->snapshot_date->toDateString()`
  - `headcount`: `$this->headcount`
  - `fte`: `$this->fte`
  - `female_count`: `$this->female_count`
  - `male_count`: `$this->male_count`
  - `other_gender_count`: `$this->other_gender_count`
  - `gender_pay_gap_unadjusted_percent`: `$this->gender_pay_gap_unadjusted_percent`
  - `gender_pay_gap_adjusted_percent`: `$this->gender_pay_gap_adjusted_percent`
  - `turnover_rate_percent`: `$this->turnover_rate_percent`
  - `training_hours_per_employee`: `$this->training_hours_per_employee`
  - `recordable_injuries`: `$this->recordable_injuries`
  - `hours_worked`: `$this->hours_worked`
  - `lost_days`: `$this->lost_days`
  - `ltifr`: `$this->ltifr`
  - `severity_rate`: `$this->severity_rate`
  - `model_231_compliance_score`: `$this->model_231_compliance_score`
  - `whistleblowing_audit_status`: `$this->whistleblowing_audit_status`
  - `board_female_percent`: `$this->board_female_percent`
  - `source_summary`: `$this->source_summary`
  - `is_manual_override`: `$this->is_manual_override`
  - `override_reason`: `$this->override_reason`
  - `verified_at`: `$this->verified_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $period`
- **Service / Action Calls**: `$this->metrics->override()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/sustainability/periods/{id}/social-governance/sync`

- **Route Name**: `api.v1.sustainability.periods.social-governance.sync`
- **Action**: `Modules\Sustainability\Http\Controllers\SocialGovernanceController@sync`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 201, 401, 403, 404)
- **JsonResource**: `Modules\Sustainability\Http\Resources\SocialGovernanceResource`
  - `id`: `$this->id`
  - `reporting_period_id`: `$this->reporting_period_id`
  - `snapshot_date`: `$this->snapshot_date->toDateString()`
  - `headcount`: `$this->headcount`
  - `fte`: `$this->fte`
  - `female_count`: `$this->female_count`
  - `male_count`: `$this->male_count`
  - `other_gender_count`: `$this->other_gender_count`
  - `gender_pay_gap_unadjusted_percent`: `$this->gender_pay_gap_unadjusted_percent`
  - `gender_pay_gap_adjusted_percent`: `$this->gender_pay_gap_adjusted_percent`
  - `turnover_rate_percent`: `$this->turnover_rate_percent`
  - `training_hours_per_employee`: `$this->training_hours_per_employee`
  - `recordable_injuries`: `$this->recordable_injuries`
  - `hours_worked`: `$this->hours_worked`
  - `lost_days`: `$this->lost_days`
  - `ltifr`: `$this->ltifr`
  - `severity_rate`: `$this->severity_rate`
  - `model_231_compliance_score`: `$this->model_231_compliance_score`
  - `whistleblowing_audit_status`: `$this->whistleblowing_audit_status`
  - `board_female_percent`: `$this->board_female_percent`
  - `source_summary`: `$this->source_summary`
  - `is_manual_override`: `$this->is_manual_override`
  - `override_reason`: `$this->override_reason`
  - `verified_at`: `$this->verified_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $period`
- **Service / Action Calls**: `$this->metrics->sync()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/sustainability/periods/{id}/utility-bills`

- **Route Name**: `api.v1.sustainability.periods.utility-bills`
- **Action**: `Modules\Sustainability\Http\Controllers\CockpitController@importUtilityBill`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Sustainability\Http\Requests\UtilityBillImportRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `supplier_name`: `['required', 'string', 'max:190']`
    - `document_number`: `['nullable', 'string', 'max:120']`
    - `document_id`: `['nullable', 'uuid']`
    - `meter_id`: `['nullable', 'string', 'max:40']`
    - `billing_period_start`: `['required', 'date_format:Y-m-d']`
    - `billing_period_end`: `['required', 'date_format:Y-m-d', 'after_or_equal:billing_period_start']`
    - `energy_type`: `['required', Rule::in(['electricity', 'natural_gas', 'district_heating', 'heating_oil', 'lpg'])]`
    - `quantity`: `['required', 'numeric', 'gt:0', 'max:9999999999999']`
    - `unit`: `['required', Rule::in(['kWh', 'Smc', 'l', 'kg'])]`
    - `region`: `['nullable', Rule::in(ActivityCatalog::Regions)]`
    - `green_tariff`: `['nullable', 'boolean']`
    - `guarantee_of_origin`: `['nullable', 'boolean']`
    - `supplier_emission_factor`: `['nullable', 'numeric', 'min:0', 'max:1000']`
    - `ocr_confidence`: `['nullable', 'numeric', 'min:0', 'max:100']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Sustainability\Http\Resources\EmissionEntryResource`
  - `id`: `$this->id`
  - `reporting_period_id`: `$this->reporting_period_id`
  - `scope`: `$this->scope`
  - `scope_code`: `GhgCategory::scopeCodeOf($this->scope)`
  - `category`: `$this->category`
  - `ghg_category`: `GhgCategory::codeOf($this->category)`
  - `calculation_method`: `$this->calculation_method`
  - `origin`: `$this->origin`
  - `activity_type`: `$this->activity_type`
  - `activity_date`: `$this->activity_date->toDateString()`
  - `activity_quantity`: `$this->quantity`
  - `activity_unit`: `$this->unit`
  - `source_document_type`: `$this->source_type`
  - `source_document_id`: `$this->source_id`
  - `source_document_number`: `$this->source_document_number`
  - `source_document_date`: `$this->source_document_date?->toDateString()`
  - `emission_factor_id`: `$this->emission_factor_id`
  - `applied_factor_value`: `$this->factor_kg_co2e_per_unit`
  - `factor_code`: `$this->factor_code`
  - `factor_version`: `$this->factor_version`
  - `factor_source`: `$this->factor_source`
  - `factor`: `$factor === null ? null : ['source_database' => $factor->source_database, 'region' => $factor->region, 'source_year' => $factor->source_year, 'source_reference_url' => $factor->source_reference_url, 'market_based_kg_co2e_per_unit' => $factor->market_based_kg_co2e_per_unit]`
  - `co2e_kg`: `$this->co2e_kg`
  - `market_based_co2e_kg`: `$this->market_based_co2e_kg`
  - `formula`: `$metadata['formula']['expression'] ?? null`
  - `data_quality`: `$this->data_quality`
  - `site`: `$this->site`
  - `reference`: `$this->reference`
  - `notes`: `$this->notes`
  - `is_verified`: `$this->is_verified`
  - `verified_by`: `$this->verified_by`
  - `verified_at`: `$this->verified_at?->toIso8601String()`
  - `audit_trail_metadata`: `$metadata`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $period`
- **Eager Loading (`with`/`load`)**: `'emissionFactor'`
- **Service / Action Calls**: `$this->bills->import()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/sustainability/periods/{id}/verify`

- **Route Name**: `api.v1.sustainability.periods.verify`
- **Action**: `Modules\Sustainability\Http\Controllers\CockpitController@verify`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Sustainability\Http\Resources\ReportingPeriodResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `starts_on`: `$this->starts_on->toDateString()`
  - `ends_on`: `$this->ends_on->toDateString()`
  - `status`: `$this->status`
  - `revenue`: `$this->revenue`
  - `currency`: `$this->currency`
  - `employees_fte`: `$this->employees_fte`
  - `legal_entity_id`: `$this->legal_entity_id`
  - `year`: `$this->year ?? (int) $this->starts_on->format('Y')`
  - `standard`: `$this->standard`
  - `notes`: `$this->notes`
  - `verified_by`: `$this->verified_by`
  - `verified_at`: `$this->verified_at?->toIso8601String()`
  - `published_at`: `$this->published_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `closed_by`: `$this->closed_by`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'approve', $period`
- **Service / Action Calls**: `$this->periods->verify()`, `$this->socialGovernance->verifyLatest()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sustainability/reports/{id}/download`

- **Route Name**: `api.v1.sustainability.reports.download`
- **Action**: `Modules\Sustainability\Http\Controllers\DisclosureReportController@download`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $report`
- **Service / Action Calls**: `$this->reports->mimeType()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sustainability/supplier-requests`

- **Route Name**: `api.v1.sustainability.supplier-requests.index`
- **Action**: `Modules\Sustainability\Http\Controllers\SupplierDataRequestController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `reporting_period_id`
  - `supplier_id`
  - `status`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Sustainability\Http\Resources\SupplierDataRequestResource`
  - `id`: `$this->id`
  - `reporting_period_id`: `$this->reporting_period_id`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->supplier?->company_name`
  - `document_requirement_id`: `$this->document_requirement_id`
  - `submission_id`: `$this->submission_id`
  - `scope3_category`: `$this->scope3_category`
  - `activity_type`: `$this->activity_type`
  - `unit`: `$this->unit`
  - `quantity`: `$this->quantity`
  - `status`: `$this->status`
  - `due_date`: `$this->due_date?->toDateString()`
  - `reported_co2e_kg`: `$this->reported_co2e_kg`
  - `calculation_method`: `$this->calculation_method`
  - `emission_factor_id`: `$this->emission_factor_id`
  - `activity_record_id`: `$this->activity_record_id`
  - `notes`: `$this->notes`
  - `received_at`: `$this->received_at?->toIso8601String()`
  - `applied_at`: `$this->applied_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', EsgSupplierDataRequest::class`
- **Eager Loading (`with`/`load`)**: `'supplier'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sustainability/supplier-requests`

- **Route Name**: `api.v1.sustainability.supplier-requests.store`
- **Action**: `Modules\Sustainability\Http\Controllers\SupplierDataRequestController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Sustainability\Http\Requests\SupplierDataRequestRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reporting_period_id`: `['required', 'uuid']`
    - `supplier_id`: `['required', 'uuid']`
    - `scope3_category`: `['required', 'integer', Rule::in(array_keys(ActivityCatalog::Scope3Categories))]`
    - `activity_type`: `['required', Rule::in(ActivityCatalog::types())]`
    - `unit`: `['required', Rule::in(ActivityCatalog::units())]`
    - `quantity`: `['required', 'numeric', 'gt:0', 'max:999999999999999999']`
    - `due_date`: `['nullable', 'date_format:Y-m-d']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Sustainability\Http\Resources\SupplierDataRequestResource`
  - `id`: `$this->id`
  - `reporting_period_id`: `$this->reporting_period_id`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->supplier?->company_name`
  - `document_requirement_id`: `$this->document_requirement_id`
  - `submission_id`: `$this->submission_id`
  - `scope3_category`: `$this->scope3_category`
  - `activity_type`: `$this->activity_type`
  - `unit`: `$this->unit`
  - `quantity`: `$this->quantity`
  - `status`: `$this->status`
  - `due_date`: `$this->due_date?->toDateString()`
  - `reported_co2e_kg`: `$this->reported_co2e_kg`
  - `calculation_method`: `$this->calculation_method`
  - `emission_factor_id`: `$this->emission_factor_id`
  - `activity_record_id`: `$this->activity_record_id`
  - `notes`: `$this->notes`
  - `received_at`: `$this->received_at?->toIso8601String()`
  - `applied_at`: `$this->applied_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', EsgSupplierDataRequest::class`
- **Service / Action Calls**: `$this->requests->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sustainability/supplier-requests/{id}`

- **Route Name**: `api.v1.sustainability.supplier-requests.show`
- **Action**: `Modules\Sustainability\Http\Controllers\SupplierDataRequestController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Sustainability\Http\Resources\SupplierDataRequestResource`
  - `id`: `$this->id`
  - `reporting_period_id`: `$this->reporting_period_id`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->supplier?->company_name`
  - `document_requirement_id`: `$this->document_requirement_id`
  - `submission_id`: `$this->submission_id`
  - `scope3_category`: `$this->scope3_category`
  - `activity_type`: `$this->activity_type`
  - `unit`: `$this->unit`
  - `quantity`: `$this->quantity`
  - `status`: `$this->status`
  - `due_date`: `$this->due_date?->toDateString()`
  - `reported_co2e_kg`: `$this->reported_co2e_kg`
  - `calculation_method`: `$this->calculation_method`
  - `emission_factor_id`: `$this->emission_factor_id`
  - `activity_record_id`: `$this->activity_record_id`
  - `notes`: `$this->notes`
  - `received_at`: `$this->received_at?->toIso8601String()`
  - `applied_at`: `$this->applied_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $request`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sustainability/supplier-requests/{id}/apply`

- **Route Name**: `api.v1.sustainability.supplier-requests.apply`
- **Action**: `Modules\Sustainability\Http\Controllers\SupplierDataRequestController@apply`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Sustainability\Http\Resources\SupplierDataRequestResource`
  - `id`: `$this->id`
  - `reporting_period_id`: `$this->reporting_period_id`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->supplier?->company_name`
  - `document_requirement_id`: `$this->document_requirement_id`
  - `submission_id`: `$this->submission_id`
  - `scope3_category`: `$this->scope3_category`
  - `activity_type`: `$this->activity_type`
  - `unit`: `$this->unit`
  - `quantity`: `$this->quantity`
  - `status`: `$this->status`
  - `due_date`: `$this->due_date?->toDateString()`
  - `reported_co2e_kg`: `$this->reported_co2e_kg`
  - `calculation_method`: `$this->calculation_method`
  - `emission_factor_id`: `$this->emission_factor_id`
  - `activity_record_id`: `$this->activity_record_id`
  - `notes`: `$this->notes`
  - `received_at`: `$this->received_at?->toIso8601String()`
  - `applied_at`: `$this->applied_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $record`
- **Service / Action Calls**: `$this->requests->apply()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sustainability/supplier-requests/{id}/cancel`

- **Route Name**: `api.v1.sustainability.supplier-requests.cancel`
- **Action**: `Modules\Sustainability\Http\Controllers\SupplierDataRequestController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Sustainability\Http\Resources\SupplierDataRequestResource`
  - `id`: `$this->id`
  - `reporting_period_id`: `$this->reporting_period_id`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->supplier?->company_name`
  - `document_requirement_id`: `$this->document_requirement_id`
  - `submission_id`: `$this->submission_id`
  - `scope3_category`: `$this->scope3_category`
  - `activity_type`: `$this->activity_type`
  - `unit`: `$this->unit`
  - `quantity`: `$this->quantity`
  - `status`: `$this->status`
  - `due_date`: `$this->due_date?->toDateString()`
  - `reported_co2e_kg`: `$this->reported_co2e_kg`
  - `calculation_method`: `$this->calculation_method`
  - `emission_factor_id`: `$this->emission_factor_id`
  - `activity_record_id`: `$this->activity_record_id`
  - `notes`: `$this->notes`
  - `received_at`: `$this->received_at?->toIso8601String()`
  - `applied_at`: `$this->applied_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $record`
- **Service / Action Calls**: `$this->requests->cancel()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sustainability/supplier-requests/{id}/decline`

- **Route Name**: `api.v1.sustainability.supplier-requests.decline`
- **Action**: `Modules\Sustainability\Http\Controllers\SupplierDataRequestController@decline`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Sustainability\Http\Resources\SupplierDataRequestResource`
  - `id`: `$this->id`
  - `reporting_period_id`: `$this->reporting_period_id`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->supplier?->company_name`
  - `document_requirement_id`: `$this->document_requirement_id`
  - `submission_id`: `$this->submission_id`
  - `scope3_category`: `$this->scope3_category`
  - `activity_type`: `$this->activity_type`
  - `unit`: `$this->unit`
  - `quantity`: `$this->quantity`
  - `status`: `$this->status`
  - `due_date`: `$this->due_date?->toDateString()`
  - `reported_co2e_kg`: `$this->reported_co2e_kg`
  - `calculation_method`: `$this->calculation_method`
  - `emission_factor_id`: `$this->emission_factor_id`
  - `activity_record_id`: `$this->activity_record_id`
  - `notes`: `$this->notes`
  - `received_at`: `$this->received_at?->toIso8601String()`
  - `applied_at`: `$this->applied_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $record`
- **Service / Action Calls**: `$this->requests->decline()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sustainability/supplier-requests/{id}/receive`

- **Route Name**: `api.v1.sustainability.supplier-requests.receive`
- **Action**: `Modules\Sustainability\Http\Controllers\SupplierDataRequestController@receive`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Sustainability\Http\Requests\ReceiveSupplierDataRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reported_co2e_kg`: `['required', 'numeric', 'gt:0', 'max:999999999999999999']`
    - `calculation_method`: `['nullable', 'string', 'max:190']`
    - `submission_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Sustainability\Http\Resources\SupplierDataRequestResource`
  - `id`: `$this->id`
  - `reporting_period_id`: `$this->reporting_period_id`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->supplier?->company_name`
  - `document_requirement_id`: `$this->document_requirement_id`
  - `submission_id`: `$this->submission_id`
  - `scope3_category`: `$this->scope3_category`
  - `activity_type`: `$this->activity_type`
  - `unit`: `$this->unit`
  - `quantity`: `$this->quantity`
  - `status`: `$this->status`
  - `due_date`: `$this->due_date?->toDateString()`
  - `reported_co2e_kg`: `$this->reported_co2e_kg`
  - `calculation_method`: `$this->calculation_method`
  - `emission_factor_id`: `$this->emission_factor_id`
  - `activity_record_id`: `$this->activity_record_id`
  - `notes`: `$this->notes`
  - `received_at`: `$this->received_at?->toIso8601String()`
  - `applied_at`: `$this->applied_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $record`
- **Service / Action Calls**: `$this->requests->receive()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sustainability/targets`

- **Route Name**: `api.v1.sustainability.targets.index`
- **Action**: `Modules\Sustainability\Http\Controllers\ReductionTargetController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `status`: `['nullable', Rule::in(EsgReductionTarget::Statuses)]`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Sustainability\Http\Resources\ReductionTargetResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `scope`: `$this->scope`
  - `baseline_year`: `$this->baseline_year`
  - `baseline_co2e_kg`: `$this->baseline_co2e_kg`
  - `target_year`: `$this->target_year`
  - `reduction_percent`: `$this->reduction_percent`
  - `status`: `$this->status`
  - `notes`: `$this->notes`
  - `activated_at`: `$this->activated_at?->toIso8601String()`
  - `evaluated_at`: `$this->evaluated_at?->toIso8601String()`
  - `progress`: `app(ReductionTargetService::class)->progress($this->resource)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', EsgReductionTarget::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sustainability/targets`

- **Route Name**: `api.v1.sustainability.targets.store`
- **Action**: `Modules\Sustainability\Http\Controllers\ReductionTargetController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Sustainability\Http\Requests\ReductionTargetRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$rules = ['name' => ['required', 'string', 'max:190'], 'scope' => ['required', Rule::in(EsgReductionTarget::Scopes)], 'baseline_year' => ['required', 'integer', 'min:1990', 'max:2100'], 'target_year' => ['required', 'integer', 'min:1991', 'max:2100'], 'reduction_percent' => ['required', 'numeric', 'gt:0', 'max:100'], 'notes' => ['nullable', 'string', 'max:2000']];
return $this->isMethod('PUT') ? array_map(static fn(array $rule): array => ['sometimes', ...$rule], $rules) : $rules;`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Sustainability\Http\Resources\ReductionTargetResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `scope`: `$this->scope`
  - `baseline_year`: `$this->baseline_year`
  - `baseline_co2e_kg`: `$this->baseline_co2e_kg`
  - `target_year`: `$this->target_year`
  - `reduction_percent`: `$this->reduction_percent`
  - `status`: `$this->status`
  - `notes`: `$this->notes`
  - `activated_at`: `$this->activated_at?->toIso8601String()`
  - `evaluated_at`: `$this->evaluated_at?->toIso8601String()`
  - `progress`: `app(ReductionTargetService::class)->progress($this->resource)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', EsgReductionTarget::class`
- **Service / Action Calls**: `$this->targets->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sustainability/targets/{id}`

- **Route Name**: `api.v1.sustainability.targets.show`
- **Action**: `Modules\Sustainability\Http\Controllers\ReductionTargetController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Sustainability\Http\Resources\ReductionTargetResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `scope`: `$this->scope`
  - `baseline_year`: `$this->baseline_year`
  - `baseline_co2e_kg`: `$this->baseline_co2e_kg`
  - `target_year`: `$this->target_year`
  - `reduction_percent`: `$this->reduction_percent`
  - `status`: `$this->status`
  - `notes`: `$this->notes`
  - `activated_at`: `$this->activated_at?->toIso8601String()`
  - `evaluated_at`: `$this->evaluated_at?->toIso8601String()`
  - `progress`: `app(ReductionTargetService::class)->progress($this->resource)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $target`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/sustainability/targets/{id}`

- **Route Name**: `api.v1.sustainability.targets.update`
- **Action**: `Modules\Sustainability\Http\Controllers\ReductionTargetController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Sustainability\Http\Requests\ReductionTargetRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$rules = ['name' => ['required', 'string', 'max:190'], 'scope' => ['required', Rule::in(EsgReductionTarget::Scopes)], 'baseline_year' => ['required', 'integer', 'min:1990', 'max:2100'], 'target_year' => ['required', 'integer', 'min:1991', 'max:2100'], 'reduction_percent' => ['required', 'numeric', 'gt:0', 'max:100'], 'notes' => ['nullable', 'string', 'max:2000']];
return $this->isMethod('PUT') ? array_map(static fn(array $rule): array => ['sometimes', ...$rule], $rules) : $rules;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Sustainability\Http\Resources\ReductionTargetResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `scope`: `$this->scope`
  - `baseline_year`: `$this->baseline_year`
  - `baseline_co2e_kg`: `$this->baseline_co2e_kg`
  - `target_year`: `$this->target_year`
  - `reduction_percent`: `$this->reduction_percent`
  - `status`: `$this->status`
  - `notes`: `$this->notes`
  - `activated_at`: `$this->activated_at?->toIso8601String()`
  - `evaluated_at`: `$this->evaluated_at?->toIso8601String()`
  - `progress`: `app(ReductionTargetService::class)->progress($this->resource)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $target`
- **Service / Action Calls**: `$this->targets->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sustainability/targets/{id}/activate`

- **Route Name**: `api.v1.sustainability.targets.activate`
- **Action**: `Modules\Sustainability\Http\Controllers\ReductionTargetController@activate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Sustainability\Http\Resources\ReductionTargetResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `scope`: `$this->scope`
  - `baseline_year`: `$this->baseline_year`
  - `baseline_co2e_kg`: `$this->baseline_co2e_kg`
  - `target_year`: `$this->target_year`
  - `reduction_percent`: `$this->reduction_percent`
  - `status`: `$this->status`
  - `notes`: `$this->notes`
  - `activated_at`: `$this->activated_at?->toIso8601String()`
  - `evaluated_at`: `$this->evaluated_at?->toIso8601String()`
  - `progress`: `app(ReductionTargetService::class)->progress($this->resource)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $target`
- **Service / Action Calls**: `$this->targets->activate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sustainability/targets/{id}/cancel`

- **Route Name**: `api.v1.sustainability.targets.cancel`
- **Action**: `Modules\Sustainability\Http\Controllers\ReductionTargetController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Sustainability\Http\Resources\ReductionTargetResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `scope`: `$this->scope`
  - `baseline_year`: `$this->baseline_year`
  - `baseline_co2e_kg`: `$this->baseline_co2e_kg`
  - `target_year`: `$this->target_year`
  - `reduction_percent`: `$this->reduction_percent`
  - `status`: `$this->status`
  - `notes`: `$this->notes`
  - `activated_at`: `$this->activated_at?->toIso8601String()`
  - `evaluated_at`: `$this->evaluated_at?->toIso8601String()`
  - `progress`: `app(ReductionTargetService::class)->progress($this->resource)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $target`
- **Service / Action Calls**: `$this->targets->cancel()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sustainability/targets/{id}/evaluate`

- **Route Name**: `api.v1.sustainability.targets.evaluate`
- **Action**: `Modules\Sustainability\Http\Controllers\ReductionTargetController@evaluate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sustainability`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Sustainability\Http\Resources\ReductionTargetResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `scope`: `$this->scope`
  - `baseline_year`: `$this->baseline_year`
  - `baseline_co2e_kg`: `$this->baseline_co2e_kg`
  - `target_year`: `$this->target_year`
  - `reduction_percent`: `$this->reduction_percent`
  - `status`: `$this->status`
  - `notes`: `$this->notes`
  - `activated_at`: `$this->activated_at?->toIso8601String()`
  - `evaluated_at`: `$this->evaluated_at?->toIso8601String()`
  - `progress`: `app(ReductionTargetService::class)->progress($this->resource)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $target`
- **Service / Action Calls**: `$this->targets->evaluate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

