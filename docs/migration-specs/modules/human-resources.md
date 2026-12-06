# Modulo: HUMAN RESOURCES

Totale endpoint: **252**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/hcm/change-requests` | `-` | `Modules\HumanResources\Http\Controllers\HcmDossierController@listChangeRequests` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `POST` | `/api/v1/hcm/change-requests/{id}/review` | `-` | `Modules\HumanResources\Http\Controllers\HcmDossierController@reviewChangeRequest` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `GET|HEAD` | `/api/v1/hcm/dashboard/compliance-alerts` | `-` | `Modules\HumanResources\Http\Controllers\HcmDossierController@complianceAlerts` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `GET|HEAD` | `/api/v1/hcm/documents/{id}/delivery-proof` | `-` | `Modules\HumanResources\Http\Controllers\HcmDossierController@documentDeliveryProof` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `GET|HEAD` | `/api/v1/hcm/documents/{id}/download` | `-` | `Modules\HumanResources\Http\Controllers\HcmDossierController@downloadDocument` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `GET|HEAD` | `/api/v1/hcm/documents/{id}/view` | `-` | `Modules\HumanResources\Http\Controllers\HcmDossierController@viewDocument` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `GET|HEAD` | `/api/v1/hcm/employees` | `-` | `Modules\HumanResources\Http\Controllers\HcmDossierController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `POST` | `/api/v1/hcm/employees` | `-` | `Modules\HumanResources\Http\Controllers\HcmDossierController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `GET|HEAD` | `/api/v1/hcm/employees/{id}` | `-` | `Modules\HumanResources\Http\Controllers\HcmDossierController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `PUT` | `/api/v1/hcm/employees/{id}` | `-` | `Modules\HumanResources\Http\Controllers\HcmDossierController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `DELETE` | `/api/v1/hcm/employees/{id}` | `-` | `Modules\HumanResources\Http\Controllers\HcmDossierController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `POST` | `/api/v1/hcm/employees/{id}/amendments` | `-` | `Modules\HumanResources\Http\Controllers\HcmDossierController@recordAmendment` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `GET|HEAD` | `/api/v1/hcm/employees/{id}/documents` | `-` | `Modules\HumanResources\Http\Controllers\HcmDossierController@employeeDocuments` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `GET|HEAD` | `/api/v1/hcm/employees/{id}/history` | `-` | `Modules\HumanResources\Http\Controllers\HcmDossierController@history` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `GET|HEAD` | `/api/v1/hcm/employees/{id}/permit-profile` | `-` | `Modules\HumanResources\Http\Controllers\HcmDossierController@showPermitProfile` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `PUT` | `/api/v1/hcm/employees/{id}/permit-profile` | `-` | `Modules\HumanResources\Http\Controllers\HcmDossierController@upsertPermitProfile` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `POST` | `/api/v1/hcm/employees/{id}/remote-work-logs` | `-` | `Modules\HumanResources\Http\Controllers\HcmDossierController@storeRemoteWorkLog` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `GET|HEAD` | `/api/v1/hcm/employees/{id}/remote-work-summary` | `-` | `Modules\HumanResources\Http\Controllers\HcmDossierController@remoteWorkSummary` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `POST` | `/api/v1/hcm/me/change-requests` | `-` | `Modules\HumanResources\Http\Controllers\HcmDossierController@submitChangeRequest` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/hcm/me/documents` | `-` | `Modules\HumanResources\Http\Controllers\HcmDossierController@myDocuments` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/hcm/me/dossier` | `-` | `Modules\HumanResources\Http\Controllers\HcmDossierController@myDossier` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/hcm/payslip-batches` | `-` | `Modules\HumanResources\Http\Controllers\HcmDossierController@listBatches` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `POST` | `/api/v1/hcm/payslip-batches/split-and-publish` | `-` | `Modules\HumanResources\Http\Controllers\HcmDossierController@splitAndPublishPayslips` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `GET|HEAD` | `/api/v1/hcm/payslip-batches/{id}` | `-` | `Modules\HumanResources\Http\Controllers\HcmDossierController@showBatch` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `POST` | `/api/v1/hcm/payslip-batches/{id}/assign-unmatched` | `-` | `Modules\HumanResources\Http\Controllers\HcmDossierController@assignUnmatchedPage` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `GET|HEAD` | `/api/v1/hcm/reference/border-municipalities` | `-` | `Modules\HumanResources\Http\Controllers\HcmDossierController@borderMunicipalities` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `GET|HEAD` | `/api/v1/hr/absence-plan` | `api.v1.hr.absence-plan` | `Modules\HumanResources\Http\Controllers\ShiftPlanningController@absencePlan` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `GET|HEAD` | `/api/v1/hr/analytics/absenteeism` | `api.v1.hr.analytics.absenteeism` | `Modules\HumanResources\Http\Controllers\HrAnalyticsController@absenteeism` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `GET|HEAD` | `/api/v1/hr/analytics/headcount` | `api.v1.hr.analytics.headcount` | `Modules\HumanResources\Http\Controllers\HrAnalyticsController@headcount` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `GET|HEAD` | `/api/v1/hr/analytics/positions` | `api.v1.hr.analytics.positions` | `Modules\HumanResources\Http\Controllers\HrAnalyticsController@positions` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `GET|HEAD` | `/api/v1/hr/analytics/tenure` | `api.v1.hr.analytics.tenure` | `Modules\HumanResources\Http\Controllers\HrAnalyticsController@tenure` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `GET|HEAD` | `/api/v1/hr/analytics/turnover` | `api.v1.hr.analytics.turnover` | `Modules\HumanResources\Http\Controllers\HrAnalyticsController@turnover` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `GET|HEAD` | `/api/v1/hr/analytics/upcoming-expiries` | `api.v1.hr.analytics.upcoming-expiries` | `Modules\HumanResources\Http\Controllers\HrAnalyticsController@upcomingExpiries` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `GET|HEAD` | `/api/v1/hr/certifications` | `api.v1.hr.certifications.index` | `Modules\HumanResources\Http\Controllers\TalentAndTrainingController@certifications` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `POST` | `/api/v1/hr/certifications/scan-expiring` | `api.v1.hr.certifications.scan-expiring` | `Modules\HumanResources\Http\Controllers\TalentAndTrainingController@scanExpiringCertifications` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `PUT` | `/api/v1/hr/contracts/{id}` | `api.v1.hr.contracts.update` | `Modules\HumanResources\Http\Controllers\EmploymentContractController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `POST` | `/api/v1/hr/contracts/{id}/salary-components` | `api.v1.hr.salary-components.store` | `Modules\HumanResources\Http\Controllers\EmploymentContractController@storeComponent` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `GET|HEAD` | `/api/v1/hr/departments` | `api.v1.hr.departments.index` | `Modules\HumanResources\Http\Controllers\OrganizationController@departments` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `POST` | `/api/v1/hr/departments` | `api.v1.hr.departments.store` | `Modules\HumanResources\Http\Controllers\OrganizationController@storeDepartment` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `PUT` | `/api/v1/hr/departments/{id}` | `api.v1.hr.departments.update` | `Modules\HumanResources\Http\Controllers\OrganizationController@updateDepartment` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `DELETE` | `/api/v1/hr/employee-documents/{id}` | `api.v1.hr.employee-documents.destroy` | `Modules\HumanResources\Http\Controllers\EmployeeDocumentController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `GET|HEAD` | `/api/v1/hr/employee-documents/{id}/download` | `api.v1.hr.employee-documents.download` | `Modules\HumanResources\Http\Controllers\EmployeeDocumentController@download` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr, App\Http\Middleware\AuditSensitiveAccess:EmployeeDocument,EXPORTED,download` |
| `GET|HEAD` | `/api/v1/hr/employee-documents/{id}/versions` | `api.v1.hr.employee-documents.versions.index` | `Modules\HumanResources\Http\Controllers\EmployeeDocumentVersionController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `POST` | `/api/v1/hr/employee-documents/{id}/versions` | `api.v1.hr.employee-documents.versions.store` | `Modules\HumanResources\Http\Controllers\EmployeeDocumentVersionController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `GET|HEAD` | `/api/v1/hr/employees` | `api.v1.hr.employees.index` | `Modules\HumanResources\Http\Controllers\EmployeeController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr, App\Http\Middleware\LogSensitiveDataReadAccess:hr_employee_records` |
| `POST` | `/api/v1/hr/employees` | `api.v1.hr.employees.store` | `Modules\HumanResources\Http\Controllers\EmployeeController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr, App\Http\Middleware\LogSensitiveDataReadAccess:hr_employee_records` |
| `GET|HEAD` | `/api/v1/hr/employees/{id}` | `api.v1.hr.employees.show` | `Modules\HumanResources\Http\Controllers\EmployeeController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr, App\Http\Middleware\LogSensitiveDataReadAccess:hr_employee_records, App\Http\Middleware\AuditSensitiveAccess:Employee,VIEWED` |
| `PUT` | `/api/v1/hr/employees/{id}` | `api.v1.hr.employees.update` | `Modules\HumanResources\Http\Controllers\EmployeeController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr, App\Http\Middleware\LogSensitiveDataReadAccess:hr_employee_records` |
| `DELETE` | `/api/v1/hr/employees/{id}` | `api.v1.hr.employees.destroy` | `Modules\HumanResources\Http\Controllers\EmployeeController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr, App\Http\Middleware\LogSensitiveDataReadAccess:hr_employee_records` |
| `POST` | `/api/v1/hr/employees/{id}/complete-probation` | `api.v1.hr.employees.complete-probation` | `Modules\HumanResources\Http\Controllers\EmployeeController@completeProbation` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr, App\Http\Middleware\LogSensitiveDataReadAccess:hr_employee_records` |
| `GET|HEAD` | `/api/v1/hr/employees/{id}/contracts` | `api.v1.hr.contracts.index` | `Modules\HumanResources\Http\Controllers\EmploymentContractController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `POST` | `/api/v1/hr/employees/{id}/contracts` | `api.v1.hr.contracts.store` | `Modules\HumanResources\Http\Controllers\EmploymentContractController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `GET|HEAD` | `/api/v1/hr/employees/{id}/documents` | `api.v1.hr.employee-documents.index` | `Modules\HumanResources\Http\Controllers\EmployeeDocumentController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr, App\Http\Middleware\AuditSensitiveAccess:EmployeeDocument,VIEWED` |
| `POST` | `/api/v1/hr/employees/{id}/documents` | `api.v1.hr.employee-documents.store` | `Modules\HumanResources\Http\Controllers\EmployeeDocumentController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `GET|HEAD` | `/api/v1/hr/employees/{id}/emergency-contacts` | `api.v1.hr.employees.emergency-contacts.index` | `Modules\HumanResources\Http\Controllers\EmployeeMasterDataController@contacts` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `POST` | `/api/v1/hr/employees/{id}/emergency-contacts` | `api.v1.hr.employees.emergency-contacts.store` | `Modules\HumanResources\Http\Controllers\EmployeeMasterDataController@storeContact` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `PUT` | `/api/v1/hr/employees/{id}/emergency-contacts/{contactId}` | `api.v1.hr.employees.emergency-contacts.update` | `Modules\HumanResources\Http\Controllers\EmployeeMasterDataController@updateContact` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `DELETE` | `/api/v1/hr/employees/{id}/emergency-contacts/{contactId}` | `api.v1.hr.employees.emergency-contacts.destroy` | `Modules\HumanResources\Http\Controllers\EmployeeMasterDataController@destroyContact` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `GET|HEAD` | `/api/v1/hr/employees/{id}/goal-progress` | `api.v1.hr.employees.goal-progress` | `Modules\HumanResources\Http\Controllers\GoalsController@employeeProgress` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `POST` | `/api/v1/hr/employees/{id}/parental-leave/end` | `api.v1.hr.employees.parental-leave.end` | `Modules\HumanResources\Http\Controllers\EmployeeMasterDataController@endParentalLeave` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `POST` | `/api/v1/hr/employees/{id}/parental-leave/start` | `api.v1.hr.employees.parental-leave.start` | `Modules\HumanResources\Http\Controllers\EmployeeMasterDataController@startParentalLeave` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `POST` | `/api/v1/hr/employees/{id}/promote` | `api.v1.hr.employees.promote` | `Modules\HumanResources\Http\Controllers\EmployeeController@promote` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr, App\Http\Middleware\LogSensitiveDataReadAccess:hr_employee_records` |
| `POST` | `/api/v1/hr/employees/{id}/rehire` | `api.v1.hr.employees.rehire` | `Modules\HumanResources\Http\Controllers\EmployeeController@rehire` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr, App\Http\Middleware\LogSensitiveDataReadAccess:hr_employee_records` |
| `POST` | `/api/v1/hr/employees/{id}/reinstate` | `api.v1.hr.employees.reinstate` | `Modules\HumanResources\Http\Controllers\EmployeeMasterDataController@reinstate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `GET|HEAD` | `/api/v1/hr/employees/{id}/residence-permits` | `api.v1.hr.employees.residence-permits.index` | `Modules\HumanResources\Http\Controllers\EmployeeMasterDataController@permits` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `POST` | `/api/v1/hr/employees/{id}/residence-permits` | `api.v1.hr.employees.residence-permits.store` | `Modules\HumanResources\Http\Controllers\EmployeeMasterDataController@storePermit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `PUT` | `/api/v1/hr/employees/{id}/residence-permits/{permitId}` | `api.v1.hr.employees.residence-permits.update` | `Modules\HumanResources\Http\Controllers\EmployeeMasterDataController@updatePermit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `DELETE` | `/api/v1/hr/employees/{id}/residence-permits/{permitId}` | `api.v1.hr.employees.residence-permits.destroy` | `Modules\HumanResources\Http\Controllers\EmployeeMasterDataController@destroyPermit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `POST` | `/api/v1/hr/employees/{id}/suspend` | `api.v1.hr.employees.suspend` | `Modules\HumanResources\Http\Controllers\EmployeeMasterDataController@suspend` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `POST` | `/api/v1/hr/employees/{id}/terminate` | `api.v1.hr.employees.terminate` | `Modules\HumanResources\Http\Controllers\EmployeeController@terminate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr, App\Http\Middleware\LogSensitiveDataReadAccess:hr_employee_records` |
| `POST` | `/api/v1/hr/employees/{id}/transfer` | `api.v1.hr.employees.transfer` | `Modules\HumanResources\Http\Controllers\EmployeeController@transfer` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr, App\Http\Middleware\LogSensitiveDataReadAccess:hr_employee_records` |
| `GET|HEAD` | `/api/v1/hr/exit-interviews` | `api.v1.hr.exit-interviews.index` | `Modules\HumanResources\Http\Controllers\OffboardingController@interviews` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr, App\Http\Middleware\LogSensitiveDataReadAccess:hr_exit_interviews` |
| `POST` | `/api/v1/hr/exit-interviews` | `api.v1.hr.exit-interviews.store` | `Modules\HumanResources\Http\Controllers\OffboardingController@storeInterview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr, App\Http\Middleware\LogSensitiveDataReadAccess:hr_exit_interviews` |
| `GET|HEAD` | `/api/v1/hr/exit-reason-codes` | `api.v1.hr.exit-reason-codes.index` | `Modules\HumanResources\Http\Controllers\OffboardingController@reasonCodes` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `GET|HEAD` | `/api/v1/hr/goal-cycles` | `api.v1.hr.goal-cycles.index` | `Modules\HumanResources\Http\Controllers\GoalsController@cycles` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `POST` | `/api/v1/hr/goal-cycles` | `api.v1.hr.goal-cycles.store` | `Modules\HumanResources\Http\Controllers\GoalsController@storeCycle` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `PUT` | `/api/v1/hr/goal-cycles/{id}` | `api.v1.hr.goal-cycles.update` | `Modules\HumanResources\Http\Controllers\GoalsController@updateCycle` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `POST` | `/api/v1/hr/goal-cycles/{id}/close` | `api.v1.hr.goal-cycles.close` | `Modules\HumanResources\Http\Controllers\GoalsController@closeCycle` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `PUT` | `/api/v1/hr/goal-key-results/{id}` | `api.v1.hr.goal-key-results.update` | `Modules\HumanResources\Http\Controllers\GoalsController@updateKeyResult` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `DELETE` | `/api/v1/hr/goal-key-results/{id}` | `api.v1.hr.goal-key-results.destroy` | `Modules\HumanResources\Http\Controllers\GoalsController@destroyKeyResult` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `GET|HEAD` | `/api/v1/hr/goals` | `api.v1.hr.goals.index` | `Modules\HumanResources\Http\Controllers\GoalsController@goals` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `POST` | `/api/v1/hr/goals` | `api.v1.hr.goals.store` | `Modules\HumanResources\Http\Controllers\GoalsController@storeGoal` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `GET|HEAD` | `/api/v1/hr/goals/{id}` | `api.v1.hr.goals.show` | `Modules\HumanResources\Http\Controllers\GoalsController@showGoal` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `PUT` | `/api/v1/hr/goals/{id}` | `api.v1.hr.goals.update` | `Modules\HumanResources\Http\Controllers\GoalsController@updateGoal` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `DELETE` | `/api/v1/hr/goals/{id}` | `api.v1.hr.goals.destroy` | `Modules\HumanResources\Http\Controllers\GoalsController@destroyGoal` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `GET|HEAD` | `/api/v1/hr/goals/{id}/check-ins` | `api.v1.hr.goals.check-ins.index` | `Modules\HumanResources\Http\Controllers\GoalsController@checkIns` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `POST` | `/api/v1/hr/goals/{id}/check-ins` | `api.v1.hr.goals.check-ins.store` | `Modules\HumanResources\Http\Controllers\GoalsController@storeCheckIn` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `POST` | `/api/v1/hr/goals/{id}/key-results` | `api.v1.hr.goals.key-results.store` | `Modules\HumanResources\Http\Controllers\GoalsController@storeKeyResult` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `GET|HEAD` | `/api/v1/hr/hcm-dashboard` | `api.v1.hr.hcm-dashboard.show` | `Modules\HumanResources\Http\Controllers\HcmDashboardController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `GET|HEAD` | `/api/v1/hr/job-applications` | `api.v1.hr.job-applications.index` | `Modules\HumanResources\Http\Controllers\RecruitingController@applications` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `POST` | `/api/v1/hr/job-applications` | `api.v1.hr.job-applications.store` | `Modules\HumanResources\Http\Controllers\RecruitingController@storeApplication` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `GET|HEAD` | `/api/v1/hr/job-applications/{id}` | `api.v1.hr.job-applications.show` | `Modules\HumanResources\Http\Controllers\RecruitingController@showApplication` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `DELETE` | `/api/v1/hr/job-applications/{id}` | `api.v1.hr.job-applications.erase` | `Modules\HumanResources\Http\Controllers\RecruitingController@erase` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `POST` | `/api/v1/hr/job-applications/{id}/consent` | `api.v1.hr.job-applications.consent` | `Modules\HumanResources\Http\Controllers\RecruitingController@recordConsent` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `POST` | `/api/v1/hr/job-applications/{id}/hire` | `api.v1.hr.job-applications.hire` | `Modules\HumanResources\Http\Controllers\RecruitingController@hire` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `POST` | `/api/v1/hr/job-applications/{id}/move` | `api.v1.hr.job-applications.move` | `Modules\HumanResources\Http\Controllers\RecruitingController@moveApplication` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `POST` | `/api/v1/hr/job-applications/{id}/notes` | `api.v1.hr.job-applications.notes.store` | `Modules\HumanResources\Http\Controllers\RecruitingController@storeNote` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `POST` | `/api/v1/hr/job-applications/{id}/reject` | `api.v1.hr.job-applications.reject` | `Modules\HumanResources\Http\Controllers\RecruitingController@reject` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `GET|HEAD` | `/api/v1/hr/job-postings` | `api.v1.hr.job-postings.index` | `Modules\HumanResources\Http\Controllers\RecruitingController@postings` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `POST` | `/api/v1/hr/job-postings` | `api.v1.hr.job-postings.store` | `Modules\HumanResources\Http\Controllers\RecruitingController@storePosting` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `POST` | `/api/v1/hr/job-postings/{id}/close` | `api.v1.hr.job-postings.close` | `Modules\HumanResources\Http\Controllers\RecruitingController@closePosting` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `GET|HEAD` | `/api/v1/hr/leave-accrual-policies` | `api.v1.hr.leave-accrual-policies.index` | `Modules\HumanResources\Http\Controllers\LeaveManagementController@policies` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `POST` | `/api/v1/hr/leave-accrual-policies` | `api.v1.hr.leave-accrual-policies.store` | `Modules\HumanResources\Http\Controllers\LeaveManagementController@storePolicy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `PUT` | `/api/v1/hr/leave-accrual-policies/{id}` | `api.v1.hr.leave-accrual-policies.update` | `Modules\HumanResources\Http\Controllers\LeaveManagementController@updatePolicy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `DELETE` | `/api/v1/hr/leave-accrual-policies/{id}` | `api.v1.hr.leave-accrual-policies.destroy` | `Modules\HumanResources\Http\Controllers\LeaveManagementController@destroyPolicy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `GET|HEAD` | `/api/v1/hr/leave-balances` | `api.v1.hr.leave-balances.index` | `Modules\HumanResources\Http\Controllers\LeaveAndTimeController@leaveBalances` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `POST` | `/api/v1/hr/leave-balances/accrue` | `api.v1.hr.leave-balances.accrue` | `Modules\HumanResources\Http\Controllers\LeaveAndTimeController@runAccruals` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `GET|HEAD` | `/api/v1/hr/leave-calendar` | `api.v1.hr.leave-calendar` | `Modules\HumanResources\Http\Controllers\LeaveManagementController@calendar` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `GET|HEAD` | `/api/v1/hr/leave-requests` | `api.v1.hr.leave-requests.index` | `Modules\HumanResources\Http\Controllers\LeaveAndTimeController@leaveRequests` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `POST` | `/api/v1/hr/leave-requests` | `api.v1.hr.leave-requests.store` | `Modules\HumanResources\Http\Controllers\LeaveAndTimeController@submitLeave` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `POST` | `/api/v1/hr/leave-requests/{id}/approve` | `api.v1.hr.leave-requests.approve` | `Modules\HumanResources\Http\Controllers\LeaveAndTimeController@approveLeave` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `POST` | `/api/v1/hr/leave-requests/{id}/cancel` | `api.v1.hr.leave-requests.cancel` | `Modules\HumanResources\Http\Controllers\LeaveManagementController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `POST` | `/api/v1/hr/leave-requests/{id}/reject` | `api.v1.hr.leave-requests.reject` | `Modules\HumanResources\Http\Controllers\LeaveAndTimeController@rejectLeave` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `GET|HEAD` | `/api/v1/hr/leave-types` | `api.v1.hr.leave-types.index` | `Modules\HumanResources\Http\Controllers\LeaveAndTimeController@leaveTypes` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `POST` | `/api/v1/hr/leave-types` | `api.v1.hr.leave-types.store` | `Modules\HumanResources\Http\Controllers\LeaveManagementController@storeType` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `PUT` | `/api/v1/hr/leave-types/{id}` | `api.v1.hr.leave-types.update` | `Modules\HumanResources\Http\Controllers\LeaveManagementController@updateType` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `GET|HEAD` | `/api/v1/hr/me` | `api.v1.hr.me.profile` | `Modules\HumanResources\Http\Controllers\EmployeeSelfServiceController@profile` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/hr/me/clock` | `api.v1.hr.me.clock` | `Modules\HumanResources\Http\Controllers\EmployeeSelfServiceController@clock` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/hr/me/clock-settings` | `api.v1.hr.me.clock-settings` | `Modules\HumanResources\Http\Controllers\EmployeeSelfServiceController@clockSettings` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/hr/me/documents` | `api.v1.hr.me.documents.index` | `Modules\HumanResources\Http\Controllers\EmployeeSelfServiceController@documents` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/hr/me/documents/{id}/download` | `api.v1.hr.me.documents.download` | `Modules\HumanResources\Http\Controllers\EmployeeSelfServiceController@downloadDocument` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/hr/me/leave-balances` | `api.v1.hr.me.leave-balances` | `Modules\HumanResources\Http\Controllers\EmployeeSelfServiceController@leaveBalances` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/hr/me/leave-requests` | `api.v1.hr.me.leave-requests.index` | `Modules\HumanResources\Http\Controllers\EmployeeSelfServiceController@leaveRequests` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/hr/me/leave-requests` | `api.v1.hr.me.leave-requests.store` | `Modules\HumanResources\Http\Controllers\EmployeeSelfServiceController@submitLeave` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/hr/me/leave-requests/{id}/cancel` | `api.v1.hr.me.leave-requests.cancel` | `Modules\HumanResources\Http\Controllers\EmployeeSelfServiceController@cancelLeave` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/hr/me/leave-types` | `api.v1.hr.me.leave-types` | `Modules\HumanResources\Http\Controllers\EmployeeSelfServiceController@leaveTypes` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/hr/me/time/events` | `api.v1.hr.me.time.events` | `Modules\HumanResources\Http\Controllers\EmployeeSelfServiceController@timeEvents` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/hr/me/training` | `api.v1.hr.me.training` | `Modules\HumanResources\Http\Controllers\EmployeeSelfServiceController@training` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/hr/offboarding-checklists` | `api.v1.hr.offboarding-checklists.index` | `Modules\HumanResources\Http\Controllers\OffboardingController@checklists` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `POST` | `/api/v1/hr/offboarding-checklists` | `api.v1.hr.offboarding-checklists.store` | `Modules\HumanResources\Http\Controllers\OffboardingController@startChecklist` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `GET|HEAD` | `/api/v1/hr/offboarding-checklists/{id}` | `api.v1.hr.offboarding-checklists.show` | `Modules\HumanResources\Http\Controllers\OffboardingController@showChecklist` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `POST` | `/api/v1/hr/offboarding-tasks/{id}/complete` | `api.v1.hr.offboarding-tasks.complete` | `Modules\HumanResources\Http\Controllers\OffboardingController@completeTask` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `GET|HEAD` | `/api/v1/hr/offboarding-templates` | `api.v1.hr.offboarding-templates.index` | `Modules\HumanResources\Http\Controllers\OffboardingController@templates` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `POST` | `/api/v1/hr/offboarding-templates` | `api.v1.hr.offboarding-templates.store` | `Modules\HumanResources\Http\Controllers\OffboardingController@storeTemplate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `PUT` | `/api/v1/hr/offboarding-templates/{id}` | `api.v1.hr.offboarding-templates.update` | `Modules\HumanResources\Http\Controllers\OffboardingController@updateTemplate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `DELETE` | `/api/v1/hr/offboarding-templates/{id}` | `api.v1.hr.offboarding-templates.destroy` | `Modules\HumanResources\Http\Controllers\OffboardingController@destroyTemplate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `GET|HEAD` | `/api/v1/hr/onboarding-checklists` | `api.v1.hr.onboarding-checklists.index` | `Modules\HumanResources\Http\Controllers\RecruitingController@checklists` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `POST` | `/api/v1/hr/onboarding-tasks/{id}/complete` | `api.v1.hr.onboarding-tasks.complete` | `Modules\HumanResources\Http\Controllers\RecruitingController@completeTask` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `POST` | `/api/v1/hr/onboarding-templates` | `api.v1.hr.onboarding-templates.store` | `Modules\HumanResources\Http\Controllers\RecruitingController@storeTemplate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `GET|HEAD` | `/api/v1/hr/org-chart` | `api.v1.hr.org-chart` | `Modules\HumanResources\Http\Controllers\OrganizationController@orgChart` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `GET|HEAD` | `/api/v1/hr/overtime-rules` | `api.v1.hr.overtime-rules.index` | `Modules\HumanResources\Http\Controllers\WorkingTimeRulesController@rules` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `POST` | `/api/v1/hr/overtime-rules` | `api.v1.hr.overtime-rules.store` | `Modules\HumanResources\Http\Controllers\WorkingTimeRulesController@storeRule` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `PUT` | `/api/v1/hr/overtime-rules/{id}` | `api.v1.hr.overtime-rules.update` | `Modules\HumanResources\Http\Controllers\WorkingTimeRulesController@updateRule` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `DELETE` | `/api/v1/hr/overtime-rules/{id}` | `api.v1.hr.overtime-rules.destroy` | `Modules\HumanResources\Http\Controllers\WorkingTimeRulesController@destroyRule` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `POST` | `/api/v1/hr/payroll-forecast` | `api.v1.hr.payroll-forecast` | `Modules\HumanResources\Http\Controllers\OrganizationController@payrollForecast` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `GET|HEAD` | `/api/v1/hr/payroll-reconciliation/{year}/{month}` | `api.v1.hr.payroll-reconciliation.show` | `Modules\HumanResources\Http\Controllers\PayrollReconciliationController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `GET|HEAD` | `/api/v1/hr/payroll-reconciliation/{year}/{month}/export` | `api.v1.hr.payroll-reconciliation.export` | `Modules\HumanResources\Http\Controllers\PayrollReconciliationController@export` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `POST` | `/api/v1/hr/payroll-reconciliation/{year}/{month}/lock` | `api.v1.hr.payroll-reconciliation.lock` | `Modules\HumanResources\Http\Controllers\PayrollReconciliationController@lock` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `GET|HEAD` | `/api/v1/hr/performance-reviews` | `api.v1.hr.performance-reviews.index` | `Modules\HumanResources\Http\Controllers\TalentAndTrainingController@reviews` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `POST` | `/api/v1/hr/performance-reviews` | `api.v1.hr.performance-reviews.store` | `Modules\HumanResources\Http\Controllers\TalentAndTrainingController@submitReview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `POST` | `/api/v1/hr/performance-reviews/{id}/complete` | `api.v1.hr.performance-reviews.complete` | `Modules\HumanResources\Http\Controllers\TalentAndTrainingController@completeReview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `GET|HEAD` | `/api/v1/hr/pipeline-stages` | `api.v1.hr.pipeline-stages.index` | `Modules\HumanResources\Http\Controllers\RecruitingController@stages` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `GET|HEAD` | `/api/v1/hr/positions` | `api.v1.hr.positions.index` | `Modules\HumanResources\Http\Controllers\OrganizationController@positions` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `POST` | `/api/v1/hr/positions` | `api.v1.hr.positions.store` | `Modules\HumanResources\Http\Controllers\OrganizationController@storePosition` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `PUT` | `/api/v1/hr/positions/{id}` | `api.v1.hr.positions.update` | `Modules\HumanResources\Http\Controllers\OrganizationController@updatePosition` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `PATCH` | `/api/v1/hr/positions/{positionId}/successor` | `api.v1.hr.positions.successor` | `Modules\HumanResources\Http\Controllers\OrganizationController@assignSuccessor` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `PUT` | `/api/v1/hr/recruiting-settings` | `api.v1.hr.recruiting-settings.save` | `Modules\HumanResources\Http\Controllers\RecruitingController@saveSettings` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `GET|HEAD` | `/api/v1/hr/recruiting/applications` | `api.v1.hr.recruiting.applications.index` | `Modules\HumanResources\Http\Controllers\Recruiting\CandidateApplicationController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/hr/recruiting/applications` | `api.v1.hr.recruiting.applications.store` | `Modules\HumanResources\Http\Controllers\Recruiting\CandidateApplicationController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/hr/recruiting/applications/{id}` | `api.v1.hr.recruiting.applications.show` | `Modules\HumanResources\Http\Controllers\Recruiting\CandidateApplicationController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `PATCH` | `/api/v1/hr/recruiting/applications/{id}` | `api.v1.hr.recruiting.applications.update` | `Modules\HumanResources\Http\Controllers\Recruiting\CandidateApplicationController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/hr/recruiting/applications/{id}/anonymize` | `api.v1.hr.recruiting.applications.anonymize` | `Modules\HumanResources\Http\Controllers\Recruiting\CandidateApplicationController@anonymize` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/hr/recruiting/applications/{id}/cv` | `api.v1.hr.recruiting.applications.cv` | `Modules\HumanResources\Http\Controllers\Recruiting\CandidateApplicationController@cv` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/hr/recruiting/applications/{id}/extend-consent` | `api.v1.hr.recruiting.applications.extend-consent` | `Modules\HumanResources\Http\Controllers\Recruiting\CandidateApplicationController@extendConsent` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/hr/recruiting/applications/{id}/hire` | `api.v1.hr.recruiting.applications.hire` | `Modules\HumanResources\Http\Controllers\Recruiting\CandidateApplicationController@hire` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/hr/recruiting/applications/{id}/move` | `api.v1.hr.recruiting.applications.move` | `Modules\HumanResources\Http\Controllers\Recruiting\CandidateApplicationController@move` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/hr/recruiting/applications/{id}/offer` | `api.v1.hr.recruiting.applications.offer.show` | `Modules\HumanResources\Http\Controllers\Recruiting\JobOfferController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/hr/recruiting/applications/{id}/offer` | `api.v1.hr.recruiting.applications.offer.store` | `Modules\HumanResources\Http\Controllers\Recruiting\JobOfferController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/hr/recruiting/applications/{id}/reparse-cv` | `api.v1.hr.recruiting.applications.reparse-cv` | `Modules\HumanResources\Http\Controllers\Recruiting\CandidateApplicationController@reparseCv` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/hr/recruiting/applications/{id}/scorecards` | `api.v1.hr.recruiting.applications.scorecards.index` | `Modules\HumanResources\Http\Controllers\Recruiting\InterviewScorecardController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/hr/recruiting/applications/{id}/scorecards` | `api.v1.hr.recruiting.applications.scorecards.store` | `Modules\HumanResources\Http\Controllers\Recruiting\InterviewScorecardController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/hr/recruiting/email-templates` | `api.v1.hr.recruiting.email-templates.index` | `Modules\HumanResources\Http\Controllers\Recruiting\RecruitingEmailTemplateController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `PUT` | `/api/v1/hr/recruiting/email-templates/{stage}/{locale}` | `api.v1.hr.recruiting.email-templates.upsert` | `Modules\HumanResources\Http\Controllers\Recruiting\RecruitingEmailTemplateController@upsert` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `GET|HEAD` | `/api/v1/hr/recruiting/job-openings` | `api.v1.hr.recruiting.job-openings.index` | `Modules\HumanResources\Http\Controllers\Recruiting\JobOpeningController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/hr/recruiting/job-openings` | `api.v1.hr.recruiting.job-openings.store` | `Modules\HumanResources\Http\Controllers\Recruiting\JobOpeningController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/hr/recruiting/job-openings/{id}` | `api.v1.hr.recruiting.job-openings.show` | `Modules\HumanResources\Http\Controllers\Recruiting\JobOpeningController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `PUT` | `/api/v1/hr/recruiting/job-openings/{id}` | `api.v1.hr.recruiting.job-openings.update` | `Modules\HumanResources\Http\Controllers\Recruiting\JobOpeningController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/hr/recruiting/job-openings/{id}/board` | `api.v1.hr.recruiting.job-openings.board` | `Modules\HumanResources\Http\Controllers\Recruiting\JobOpeningController@board` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/hr/recruiting/job-openings/{id}/close` | `api.v1.hr.recruiting.job-openings.close` | `Modules\HumanResources\Http\Controllers\Recruiting\JobOpeningController@close` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/hr/recruiting/job-openings/{id}/publish` | `api.v1.hr.recruiting.job-openings.publish` | `Modules\HumanResources\Http\Controllers\Recruiting\JobOpeningController@publish` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/hr/recruiting/offers/{id}/decline` | `api.v1.hr.recruiting.offers.decline` | `Modules\HumanResources\Http\Controllers\Recruiting\JobOfferController@decline` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/hr/recruiting/offers/{id}/mark-signed` | `api.v1.hr.recruiting.offers.mark-signed` | `Modules\HumanResources\Http\Controllers\Recruiting\JobOfferController@markSigned` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/hr/recruiting/settings` | `api.v1.hr.recruiting.settings.show` | `Modules\HumanResources\Http\Controllers\Recruiting\RecruitingSettingsController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `PUT` | `/api/v1/hr/recruiting/settings` | `api.v1.hr.recruiting.settings.update` | `Modules\HumanResources\Http\Controllers\Recruiting\RecruitingSettingsController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `PUT` | `/api/v1/hr/salary-components/{id}` | `api.v1.hr.salary-components.update` | `Modules\HumanResources\Http\Controllers\EmploymentContractController@updateComponent` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `DELETE` | `/api/v1/hr/salary-components/{id}` | `api.v1.hr.salary-components.destroy` | `Modules\HumanResources\Http\Controllers\EmploymentContractController@destroyComponent` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `GET|HEAD` | `/api/v1/hr/schedule-groups` | `api.v1.hr.schedule-groups.index` | `Modules\HumanResources\Http\Controllers\TimeClockDetailsController@groups` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `POST` | `/api/v1/hr/schedule-groups` | `api.v1.hr.schedule-groups.store` | `Modules\HumanResources\Http\Controllers\TimeClockDetailsController@storeGroup` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `POST` | `/api/v1/hr/schedule-groups/{id}/members` | `api.v1.hr.schedule-groups.members.store` | `Modules\HumanResources\Http\Controllers\TimeClockDetailsController@storeMember` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `POST` | `/api/v1/hr/schedule-groups/{id}/rules` | `api.v1.hr.schedule-groups.rules.store` | `Modules\HumanResources\Http\Controllers\TimeClockDetailsController@storeRule` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `POST` | `/api/v1/hr/shift-exceptions` | `api.v1.hr.shift-exceptions.store` | `Modules\HumanResources\Http\Controllers\ShiftPlanningController@storeException` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `GET|HEAD` | `/api/v1/hr/shift-sequences` | `api.v1.hr.shift-sequences.index` | `Modules\HumanResources\Http\Controllers\ShiftPlanningController@sequences` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `POST` | `/api/v1/hr/shift-sequences` | `api.v1.hr.shift-sequences.store` | `Modules\HumanResources\Http\Controllers\ShiftPlanningController@storeSequence` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `POST` | `/api/v1/hr/shift-sequences/assignments` | `api.v1.hr.shift-sequences.assign` | `Modules\HumanResources\Http\Controllers\ShiftPlanningController@assignSequence` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `GET|HEAD` | `/api/v1/hr/shift-types` | `api.v1.hr.shift-types.index` | `Modules\HumanResources\Http\Controllers\ShiftPlanningController@shiftTypes` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `POST` | `/api/v1/hr/shift-types` | `api.v1.hr.shift-types.store` | `Modules\HumanResources\Http\Controllers\ShiftPlanningController@storeShiftType` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `PUT` | `/api/v1/hr/shift-types/{id}` | `api.v1.hr.shift-types.update` | `Modules\HumanResources\Http\Controllers\ShiftPlanningController@updateShiftType` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `POST` | `/api/v1/hr/shifts` | `api.v1.hr.shifts.store` | `Modules\HumanResources\Http\Controllers\ShiftPlanningController@storeShift` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `GET|HEAD` | `/api/v1/hr/shifts/board` | `api.v1.hr.shifts.board` | `Modules\HumanResources\Http\Controllers\ShiftPlanningController@board` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `POST` | `/api/v1/hr/shifts/generate` | `api.v1.hr.shifts.generate` | `Modules\HumanResources\Http\Controllers\ShiftPlanningController@generate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `POST` | `/api/v1/hr/shifts/publish` | `api.v1.hr.shifts.publish` | `Modules\HumanResources\Http\Controllers\ShiftPlanningController@publish` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `PUT` | `/api/v1/hr/shifts/{id}` | `api.v1.hr.shifts.update` | `Modules\HumanResources\Http\Controllers\ShiftPlanningController@updateShift` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `DELETE` | `/api/v1/hr/shifts/{id}` | `api.v1.hr.shifts.destroy` | `Modules\HumanResources\Http\Controllers\ShiftPlanningController@destroyShift` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `POST` | `/api/v1/hr/staffing-needs` | `api.v1.hr.staffing-needs.store` | `Modules\HumanResources\Http\Controllers\ShiftPlanningController@storeStaffingNeed` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `GET|HEAD` | `/api/v1/hr/teams` | `api.v1.hr.teams.index` | `Modules\HumanResources\Http\Controllers\GoalsController@teams` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `POST` | `/api/v1/hr/time-badges` | `api.v1.hr.time-badges.store` | `Modules\HumanResources\Http\Controllers\TimeClockDetailsController@storeBadge` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `POST` | `/api/v1/hr/time-bank/adjustments` | `api.v1.hr.time-bank.adjust` | `Modules\HumanResources\Http\Controllers\TimeBankController@adjust` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/hr/time-bank/balance` | `api.v1.hr.time-bank.balance` | `Modules\HumanResources\Http\Controllers\TimeBankController@balance` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/hr/time-bank/conversions` | `api.v1.hr.time-bank.convert` | `Modules\HumanResources\Http\Controllers\TimeBankController@convert` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/hr/time-bank/ledger` | `api.v1.hr.time-bank.ledger` | `Modules\HumanResources\Http\Controllers\TimeBankController@ledger` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/hr/time-bank/opening-balance` | `api.v1.hr.time-bank.opening` | `Modules\HumanResources\Http\Controllers\TimeBankController@opening` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `PUT` | `/api/v1/hr/time-bank/settings/{employeeId}` | `api.v1.hr.time-bank.settings` | `Modules\HumanResources\Http\Controllers\TimeBankController@settings` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/hr/time-bank/time-off` | `api.v1.hr.time-bank.time-off` | `Modules\HumanResources\Http\Controllers\TimeBankController@timeOff` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/hr/time-closings` | `api.v1.hr.time-closings.index` | `Modules\HumanResources\Http\Controllers\WorkingTimeRulesController@closings` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `POST` | `/api/v1/hr/time-closings` | `api.v1.hr.time-closings.store` | `Modules\HumanResources\Http\Controllers\WorkingTimeRulesController@close` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `POST` | `/api/v1/hr/time-closings/{id}/reopen` | `api.v1.hr.time-closings.reopen` | `Modules\HumanResources\Http\Controllers\WorkingTimeRulesController@reopen` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `POST` | `/api/v1/hr/time-closings/{year}/{month}/transfer-to-payroll` | `api.v1.hr.time-closings.transfer-to-payroll` | `Modules\HumanResources\Http\Controllers\WorkingTimeRulesController@transferToPayroll` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `GET|HEAD` | `/api/v1/hr/time/audit` | `api.v1.hr.time.audit` | `Modules\HumanResources\Http\Controllers\TimeTrackingController@audit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/hr/time/compliance-alerts` | `api.v1.hr.time.compliance-alerts` | `Modules\HumanResources\Http\Controllers\TimeTrackingController@complianceAlerts` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `PUT` | `/api/v1/hr/time/daily-records` | `api.v1.hr.time.daily-records.save` | `Modules\HumanResources\Http\Controllers\TimeTrackingController@saveDailyRecord` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/hr/time/events` | `api.v1.hr.time.events.index` | `Modules\HumanResources\Http\Controllers\TimeTrackingController@events` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/hr/time/events` | `api.v1.hr.time.events.store` | `Modules\HumanResources\Http\Controllers\TimeTrackingController@storeEvent` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `PATCH` | `/api/v1/hr/time/events/{id}` | `api.v1.hr.time.events.correct` | `Modules\HumanResources\Http\Controllers\TimeTrackingController@correctEvent` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `DELETE` | `/api/v1/hr/time/events/{id}` | `api.v1.hr.time.events.destroy` | `Modules\HumanResources\Http\Controllers\TimeTrackingController@destroyEvent` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/hr/time/export` | `api.v1.hr.time.export` | `Modules\HumanResources\Http\Controllers\TimeTrackingController@exportLegal` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/hr/time/holidays` | `api.v1.hr.time.holidays` | `Modules\HumanResources\Http\Controllers\TimeTrackingController@holidays` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/hr/time/meal-bookings` | `api.v1.hr.time.meal-bookings.index` | `Modules\HumanResources\Http\Controllers\TimeClockDetailsController@mealBookings` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/hr/time/meal-bookings` | `api.v1.hr.time.meal-bookings.store` | `Modules\HumanResources\Http\Controllers\TimeClockDetailsController@storeMealBooking` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/hr/time/my-shifts` | `api.v1.hr.time.my-shifts` | `Modules\HumanResources\Http\Controllers\ShiftPlanningController@myShifts` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/hr/time/night-work-balances` | `api.v1.hr.time.night-work-balances` | `Modules\HumanResources\Http\Controllers\WorkingTimeRulesController@nightWorkBalances` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `GET|HEAD` | `/api/v1/hr/time/overtime` | `api.v1.hr.time.overtime` | `Modules\HumanResources\Http\Controllers\WorkingTimeRulesController@overtime` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/hr/time/payroll-view` | `api.v1.hr.time.payroll-view` | `Modules\HumanResources\Http\Controllers\TimeClockDetailsController@payrollView` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/hr/time/presence` | `api.v1.hr.time.presence` | `Modules\HumanResources\Http\Controllers\TimeClockDetailsController@presence` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/hr/time/profiles/{userId}` | `api.v1.hr.time.profiles.show` | `Modules\HumanResources\Http\Controllers\TimeTrackingController@profile` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `PUT` | `/api/v1/hr/time/profiles/{userId}` | `api.v1.hr.time.profiles.save` | `Modules\HumanResources\Http\Controllers\TimeTrackingController@saveProfile` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/hr/time/punches/import` | `api.v1.hr.time.punches.import` | `Modules\HumanResources\Http\Controllers\TimeClockDetailsController@importPunches` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/hr/time/report` | `api.v1.hr.time.report` | `Modules\HumanResources\Http\Controllers\TimeTrackingController@report` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/hr/time/verify-integrity` | `api.v1.hr.time.verify-integrity` | `Modules\HumanResources\Http\Controllers\TimeTrackingController@verifyIntegrity` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/hr/timesheets` | `api.v1.hr.timesheets.index` | `Modules\HumanResources\Http\Controllers\LeaveAndTimeController@timesheets` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `POST` | `/api/v1/hr/timesheets` | `api.v1.hr.timesheets.store` | `Modules\HumanResources\Http\Controllers\LeaveAndTimeController@submitTimesheet` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `POST` | `/api/v1/hr/timesheets/{id}/approve` | `api.v1.hr.timesheets.approve` | `Modules\HumanResources\Http\Controllers\LeaveAndTimeController@approveTimesheet` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `GET|HEAD` | `/api/v1/hr/training-courses` | `api.v1.hr.training-courses.index` | `Modules\HumanResources\Http\Controllers\TalentAndTrainingController@courses` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `POST` | `/api/v1/hr/training-courses` | `api.v1.hr.training-courses.store` | `Modules\HumanResources\Http\Controllers\TalentAndTrainingController@storeCourse` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `GET|HEAD` | `/api/v1/hr/training-records` | `api.v1.hr.training-records.index` | `Modules\HumanResources\Http\Controllers\TalentAndTrainingController@trainingRecords` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `POST` | `/api/v1/hr/training-records` | `api.v1.hr.training-records.store` | `Modules\HumanResources\Http\Controllers\TalentAndTrainingController@assignTraining` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `POST` | `/api/v1/hr/training-records/{id}/complete` | `api.v1.hr.training-records.complete` | `Modules\HumanResources\Http\Controllers\TalentAndTrainingController@completeTraining` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `GET|HEAD` | `/api/v1/public/careers/{careersSlug}` | `api.v1.public.careers.show` | `Modules\HumanResources\Http\Controllers\Recruiting\PublicCareersController@show` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\HumanResources\Http\Middleware\ResolveCareersTenant` |
| `GET|HEAD` | `/api/v1/public/careers/{careersSlug}/feed.json` | `api.v1.public.careers.feed.json` | `Modules\HumanResources\Http\Controllers\Recruiting\PublicCareersController@feedJson` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\HumanResources\Http\Middleware\ResolveCareersTenant` |
| `GET|HEAD` | `/api/v1/public/careers/{careersSlug}/feed.rss` | `api.v1.public.careers.feed.rss` | `Modules\HumanResources\Http\Controllers\Recruiting\PublicCareersController@feedRss` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\HumanResources\Http\Middleware\ResolveCareersTenant` |
| `GET|HEAD` | `/api/v1/public/careers/{careersSlug}/jobs` | `api.v1.public.careers.jobs.index` | `Modules\HumanResources\Http\Controllers\Recruiting\PublicCareersController@jobs` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\HumanResources\Http\Middleware\ResolveCareersTenant` |
| `GET|HEAD` | `/api/v1/public/careers/{careersSlug}/jobs/{id}` | `api.v1.public.careers.jobs.show` | `Modules\HumanResources\Http\Controllers\Recruiting\PublicCareersController@job` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\HumanResources\Http\Middleware\ResolveCareersTenant` |
| `POST` | `/api/v1/public/careers/{careersSlug}/jobs/{id}/apply` | `api.v1.public.careers.jobs.apply` | `Modules\HumanResources\Http\Controllers\Recruiting\PublicCareersController@apply` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\HumanResources\Http\Middleware\ResolveCareersTenant, Illuminate\Routing\Middleware\ThrottleRequests:10,1,careers-apply` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/hcm/change-requests`

- **Route Name**: `-`
- **Action**: `Modules\HumanResources\Http\Controllers\HcmDossierController@listChangeRequests`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => EmployeeProfileChangeRequest::query()->with('employee')->orderByDesc('created_at')->paginate(25)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'employee'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hcm/change-requests/{id}/review`

- **Route Name**: `-`
- **Action**: `Modules\HumanResources\Http\Controllers\HcmDossierController@reviewChangeRequest`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `status` (default: `'approved'`)
  - `rejection_reason`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $changeRequest->fresh()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->dossierService->createOrUpdateDossier()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($status === 'approved' && $changeRequest->employee !== null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hcm/dashboard/compliance-alerts`

- **Route Name**: `-`
- **Action**: `Modules\HumanResources\Http\Controllers\HcmDossierController@complianceAlerts`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => ['expiring_permits' => SwissWorkPermitProfile::query()->with('employee')->whereNotNull('permit_expiry_date')->whereDate('permit_expiry_date', '<=', $in90Days)->get(), 'expiring_contracts' => EmploymentContract::query()->with('employee')->where('is_active', true)->whereNotNull('end_date')->whereDate('end_date', '<=', $in90Days)->get(), 'telework_alerts' => SwissWorkPermitProfile::query()->with('employee')->where('permit_type', 'Permit_G_CrossBorder')->get()->filter(fn(SwissWorkPermitProfile $p): bool => $p->teleworkAlertLevel() !== 'ok')->values()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'employee'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hcm/documents/{id}/delivery-proof`

- **Route Name**: `-`
- **Action**: `Modules\HumanResources\Http\Controllers\HcmDossierController@documentDeliveryProof`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $delivery])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'accessLogs'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hcm/documents/{id}/download`

- **Route Name**: `-`
- **Action**: `Modules\HumanResources\Http\Controllers\HcmDossierController@downloadDocument`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->dossierService->recordDocumentReceiptProof()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hcm/documents/{id}/view`

- **Route Name**: `-`
- **Action**: `Modules\HumanResources\Http\Controllers\HcmDossierController@viewDocument`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->dossierService->recordDocumentReceiptProof()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hcm/employees`

- **Route Name**: `-`
- **Action**: `Modules\HumanResources\Http\Controllers\HcmDossierController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `status`
  - `legal_entity_id`
  - `department_id`
  - `search`
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $employees->getCollection()->map(fn(Employee $e): array => $this->maskingPolicy->serializeDossier($e, $user)), 'meta' => ['current_page' => $employees->currentPage(), 'last_page' => $employees->lastPage(), 'total' => $employees->total()]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['permitProfile', 'employmentContracts']`
- **Service / Action Calls**: `$this->maskingPolicy->serializeDossier()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled('status'))`
  - Branch: `if ($request->filled('legal_entity_id'))`
  - Branch: `if ($request->filled('department_id'))`
  - Branch: `if ($request->filled('search'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hcm/employees`

- **Route Name**: `-`
- **Action**: `Modules\HumanResources\Http\Controllers\HcmDossierController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 201, 401, 403)
- **Inline Response**: `response()->json(['data' => $this->maskingPolicy->serializeDossier($employee, $request->user())], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->dossierService->createOrUpdateDossier()`, `$this->maskingPolicy->serializeDossier()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hcm/employees/{id}`

- **Route Name**: `-`
- **Action**: `Modules\HumanResources\Http\Controllers\HcmDossierController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->maskingPolicy->serializeDossier($employee, $request->user())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['permitProfile', 'employmentContracts']`
- **Service / Action Calls**: `$this->maskingPolicy->serializeDossier()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/hcm/employees/{id}`

- **Route Name**: `-`
- **Action**: `Modules\HumanResources\Http\Controllers\HcmDossierController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->maskingPolicy->serializeDossier($updated, $request->user())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->dossierService->createOrUpdateDossier()`, `$this->maskingPolicy->serializeDossier()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/hcm/employees/{id}`

- **Route Name**: `-`
- **Action**: `Modules\HumanResources\Http\Controllers\HcmDossierController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['deleted' => true])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hcm/employees/{id}/amendments`

- **Route Name**: `-`
- **Action**: `Modules\HumanResources\Http\Controllers\HcmDossierController@recordAmendment`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 201, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $contract], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->dossierService->recordSalaryOrContractAmendment()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hcm/employees/{id}/documents`

- **Route Name**: `-`
- **Action**: `Modules\HumanResources\Http\Controllers\HcmDossierController@employeeDocuments`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $employee->documentDeliveries()->get()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hcm/employees/{id}/history`

- **Route Name**: `-`
- **Action**: `Modules\HumanResources\Http\Controllers\HcmDossierController@history`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $employee->dossierHistory()->get()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hcm/employees/{id}/permit-profile`

- **Route Name**: `-`
- **Action**: `Modules\HumanResources\Http\Controllers\HcmDossierController@showPermitProfile`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $employee->permitProfile])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/hcm/employees/{id}/permit-profile`

- **Route Name**: `-`
- **Action**: `Modules\HumanResources\Http\Controllers\HcmDossierController@upsertPermitProfile`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $profile])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->dossierService->evaluateCrossBorderRegime()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!isset($data['cross_border_regime']))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hcm/employees/{id}/remote-work-logs`

- **Route Name**: `-`
- **Action**: `Modules\HumanResources\Http\Controllers\HcmDossierController@storeRemoteWorkLog`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `day_fraction` (default: `1.0`)
  - `work_date` (default: `now(`)
  - `source` (default: `'manual'`)
  - `notes`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 201, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $log], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($employee->permitProfile !== null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hcm/employees/{id}/remote-work-summary`

- **Route Name**: `-`
- **Action**: `Modules\HumanResources\Http\Controllers\HcmDossierController@remoteWorkSummary`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => ['days_used_ytd' => $profile->remote_work_days_used_ytd ?? 0, 'annual_baseline' => $profile->annual_working_days_baseline ?? 220, 'cap_percent' => $profile->remote_work_days_cap_percent ?? 25.0, 'percentage_ytd' => $profile?->teleworkPercentageYtd() ?? 0.0, 'alert_level' => $profile?->teleworkAlertLevel() ?? 'ok', 'logs' => $employee->remoteWorkLogs()->limit(50)->get()]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'permitProfile'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hcm/me/change-requests`

- **Route Name**: `-`
- **Action**: `Modules\HumanResources\Http\Controllers\HcmDossierController@submitChangeRequest`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `field_group` (default: `'personal_details'`)
  - `proposed_payload` (default: `[]`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 201, 401, 403)
- **Inline Response**: `response()->json(['data' => $req], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hcm/me/documents`

- **Route Name**: `-`
- **Action**: `Modules\HumanResources\Http\Controllers\HcmDossierController@myDocuments`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $employee->documentDeliveries()->get()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hcm/me/dossier`

- **Route Name**: `-`
- **Action**: `Modules\HumanResources\Http\Controllers\HcmDossierController@myDossier`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $this->maskingPolicy->serializeDossier($employee, $request->user())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->maskingPolicy->serializeDossier()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hcm/payslip-batches`

- **Route Name**: `-`
- **Action**: `Modules\HumanResources\Http\Controllers\HcmDossierController@listBatches`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => PayslipSplitBatch::query()->orderByDesc('created_at')->paginate(20)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hcm/payslip-batches/split-and-publish`

- **Route Name**: `-`
- **Action**: `Modules\HumanResources\Http\Controllers\HcmDossierController@splitAndPublishPayslips`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `tenant_id` (default: `''`)
  - `legal_entity_id`
  - `document_type` (default: `'Payslip_Cedolino'`)
  - `period_year` (default: `now(`)
  - `period_month`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `response()->json(['message' => 'PDF file is required'], 422)`
- **Inline Response**: `response()->json(['data' => $batch], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->splitterService->splitAndPublish()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($file === null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hcm/payslip-batches/{id}`

- **Route Name**: `-`
- **Action**: `Modules\HumanResources\Http\Controllers\HcmDossierController@showBatch`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => PayslipSplitBatch::query()->with('deliveries')->findOrFail($id)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'deliveries'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hcm/payslip-batches/{id}/assign-unmatched`

- **Route Name**: `-`
- **Action**: `Modules\HumanResources\Http\Controllers\HcmDossierController@assignUnmatchedPage`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `employee_id`
  - `file_path` (default: `'hcm/vault/manual.pdf'`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 201, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $delivery], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hcm/reference/border-municipalities`

- **Route Name**: `-`
- **Action**: `Modules\HumanResources\Http\Controllers\HcmDossierController@borderMunicipalities`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `search`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $query->limit(50)->get()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled('search'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/absence-plan`

- **Route Name**: `api.v1.hr.absence-plan`
- **Action**: `Modules\HumanResources\Http\Controllers\ShiftPlanningController@absencePlan`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\ShiftPeriodRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `from`: `['required', 'date_format:Y-m-d']`
    - `to`: `['required', 'date_format:Y-m-d', 'after_or_equal:from', 'before_or_equal:' . date('Y-m-d', strtotime($this->input('from') . ' +366 days') ?: time())]`
    - `department_id`: `['nullable', 'uuid', TenantScopedRules::exists('hr_departments')]`
    - `employee_ids`: `['sometimes', 'array', 'max:1000']`
    - `employee_ids.*`: `['uuid', TenantScopedRules::exists('hr_employees')]`
    - `canton`: `['nullable', Rule::in(PayrollRules::Cantons)]`
    - `acknowledgement_reason`: `['nullable', 'string', 'min:3', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->board->absencePlan((string) $request->validated('from'), (string) $request->validated('to'), $request->validated('department_id'))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->board->absencePlan()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/analytics/absenteeism`

- **Route Name**: `api.v1.hr.analytics.absenteeism`
- **Action**: `Modules\HumanResources\Http\Controllers\HrAnalyticsController@absenteeism`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\HrAnalyticsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `from`: `['nullable', 'date_format:Y-m-d']`
    - `to`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:from']`
    - `as_of`: `['nullable', 'date_format:Y-m-d']`
    - `granularity`: `['nullable', Rule::in(['month', 'quarter', 'year'])]`
    - `days`: `['nullable', 'integer', 'between:1,365']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->analytics->absenteeism($from, $to)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->analytics->absenteeism()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/analytics/headcount`

- **Route Name**: `api.v1.hr.analytics.headcount`
- **Action**: `Modules\HumanResources\Http\Controllers\HrAnalyticsController@headcount`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\HrAnalyticsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `from`: `['nullable', 'date_format:Y-m-d']`
    - `to`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:from']`
    - `as_of`: `['nullable', 'date_format:Y-m-d']`
    - `granularity`: `['nullable', Rule::in(['month', 'quarter', 'year'])]`
    - `days`: `['nullable', 'integer', 'between:1,365']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->analytics->headcount($from, $to, $this->day($request->validated('as_of')))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->analytics->headcount()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/analytics/positions`

- **Route Name**: `api.v1.hr.analytics.positions`
- **Action**: `Modules\HumanResources\Http\Controllers\HrAnalyticsController@positions`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\HrAnalyticsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `from`: `['nullable', 'date_format:Y-m-d']`
    - `to`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:from']`
    - `as_of`: `['nullable', 'date_format:Y-m-d']`
    - `granularity`: `['nullable', Rule::in(['month', 'quarter', 'year'])]`
    - `days`: `['nullable', 'integer', 'between:1,365']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->analytics->positions($this->day($request->validated('as_of')))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->analytics->positions()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/analytics/tenure`

- **Route Name**: `api.v1.hr.analytics.tenure`
- **Action**: `Modules\HumanResources\Http\Controllers\HrAnalyticsController@tenure`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\HrAnalyticsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `from`: `['nullable', 'date_format:Y-m-d']`
    - `to`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:from']`
    - `as_of`: `['nullable', 'date_format:Y-m-d']`
    - `granularity`: `['nullable', Rule::in(['month', 'quarter', 'year'])]`
    - `days`: `['nullable', 'integer', 'between:1,365']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->analytics->tenure($this->day($request->validated('as_of')))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->analytics->tenure()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/analytics/turnover`

- **Route Name**: `api.v1.hr.analytics.turnover`
- **Action**: `Modules\HumanResources\Http\Controllers\HrAnalyticsController@turnover`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\HrAnalyticsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `from`: `['nullable', 'date_format:Y-m-d']`
    - `to`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:from']`
    - `as_of`: `['nullable', 'date_format:Y-m-d']`
    - `granularity`: `['nullable', Rule::in(['month', 'quarter', 'year'])]`
    - `days`: `['nullable', 'integer', 'between:1,365']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->analytics->turnover($from, $to, (string) ($request->validated('granularity') ?? 'month'))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->analytics->turnover()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/analytics/upcoming-expiries`

- **Route Name**: `api.v1.hr.analytics.upcoming-expiries`
- **Action**: `Modules\HumanResources\Http\Controllers\HrAnalyticsController@upcomingExpiries`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\HrAnalyticsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `from`: `['nullable', 'date_format:Y-m-d']`
    - `to`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:from']`
    - `as_of`: `['nullable', 'date_format:Y-m-d']`
    - `granularity`: `['nullable', Rule::in(['month', 'quarter', 'year'])]`
    - `days`: `['nullable', 'integer', 'between:1,365']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->analytics->upcomingExpiries($this->day(null), (int) ($request->validated('days') ?? 90))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->analytics->upcomingExpiries()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/certifications`

- **Route Name**: `api.v1.hr.certifications.index`
- **Action**: `Modules\HumanResources\Http\Controllers\TalentAndTrainingController@certifications`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Illuminate\Http\Resources\Json\JsonResource`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/certifications/scan-expiring`

- **Route Name**: `api.v1.hr.certifications.scan-expiring`
- **Action**: `Modules\HumanResources\Http\Controllers\TalentAndTrainingController@scanExpiringCertifications`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `within_days` (default: `30`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => ['expiring_certifications_alerted' => $alerted]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`, `$this->trainingService->scanExpiringCertifications()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/hr/contracts/{id}`

- **Route Name**: `api.v1.hr.contracts.update`
- **Action**: `Modules\HumanResources\Http\Controllers\EmploymentContractController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\UpdateEmploymentContractRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `job_title`: `['sometimes', 'string', 'max:150']`
    - `end_date`: `['sometimes', 'nullable', 'date_format:Y-m-d', ...$notBeforeStart]`
    - `probation_end_date`: `['sometimes', 'nullable', 'date_format:Y-m-d', ...$notBeforeStart]`
    - `collective_agreement`: `['sometimes', 'nullable', 'string', 'max:120']`
    - `collective_agreement_id`: `['sometimes', 'nullable', 'uuid', TenantScopedRules::existsInTable('payroll_collective_agreements')]`
    - `collective_agreement_level_id`: `['sometimes', 'nullable', 'uuid', Rule::exists('payroll_collective_agreement_levels', 'id')->where('agreement_id', $this->input('collective_agreement_id'))]`
    - `level_code`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `terms`: `['sometimes', 'nullable', 'array']`
    - `notes`: `['sometimes', 'nullable', 'string', 'max:5000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\HumanResources\Http\Resources\EmploymentContractResource`
  - `id`: `$contract->id`
  - `employee_id`: `$contract->employee_id`
  - `contract_number`: `$contract->contract_number`
  - `contract_type`: `$contract->contract_type`
  - `job_title`: `$contract->job_title`
  - `job_grade_id`: `$contract->job_grade_id`
  - `collective_agreement`: `$contract->collective_agreement`
  - `collective_agreement_id`: `$contract->collective_agreement_id`
  - `collective_agreement_level_id`: `$contract->collective_agreement_level_id`
  - `level_code`: `$contract->level_code`
  - `start_date`: `$contract->start_date->format('Y-m-d')`
  - `end_date`: `$contract->end_date?->format('Y-m-d')`
  - `probation_end_date`: `$contract->probation_end_date?->format('Y-m-d')`
  - `weekly_hours`: `(string) $contract->weekly_hours`
  - `fte_percentage`: `(string) $contract->fte_percentage`
  - `base_annual_salary`: `(string) $contract->base_annual_salary`
  - `hourly_rate`: `(string) $contract->hourly_rate`
  - `loaded_hourly_cost`: `(string) $contract->loaded_hourly_cost`
  - `currency`: `$contract->currency`
  - `status`: `$contract->status`
  - `is_active`: `(bool) $contract->is_active`
  - `superseded_by_contract_id`: `$contract->superseded_by_contract_id`
  - `terms`: `$contract->terms`
  - `notes`: `$contract->notes`
  - `notice_period_value`: `$contract->notice_period_value`
  - `notice_period_unit`: `$contract->notice_period_unit`
  - `notice_period_employer_value`: `$contract->notice_period_employer_value`
  - `notice_period_employer_unit`: `$contract->notice_period_employer_unit`
  - `notice_period_employee_value`: `$contract->notice_period_employee_value`
  - `notice_period_employee_unit`: `$contract->notice_period_employee_unit`
  - `notice_period_basis`: `$contract->notice_period_basis`
  - `notice_end_date`: `$contract->notice_end_date?->format('Y-m-d')`
  - `installments_per_year`: `$contract->installments_per_year`
  - `salary_components`: `$contract->relationLoaded('salaryComponents') ? $contract->salaryComponents->map(static fn(ContractSalaryComponent $component): array => self::component($component))->values()->all() : []`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->contracts->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/contracts/{id}/salary-components`

- **Route Name**: `api.v1.hr.salary-components.store`
- **Action**: `Modules\HumanResources\Http\Controllers\EmploymentContractController@storeComponent`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\SaveSalaryComponentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `wage_type_code`: `[$required, 'string', 'max:20']`
    - `description`: `[$required, 'string', 'max:150']`
    - `amount`: `[$required, 'decimal:0,2']`
    - `frequency`: `['sometimes', Rule::in(['monthly', 'annual'])]`
    - `valid_from`: `['sometimes', 'date_format:Y-m-d']`
    - `valid_to`: `['sometimes', 'nullable', 'date_format:Y-m-d', 'after_or_equal:valid_from']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => EmploymentContractResource::component($this->contracts->addComponent($contract, $request->validated()))], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->contracts->addComponent()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/departments`

- **Route Name**: `api.v1.hr.departments.index`
- **Action**: `Modules\HumanResources\Http\Controllers\OrganizationController@departments`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\HumanResources\Http\Resources\DepartmentResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `parent_id`: `$this->parent_id`
  - `business_unit_id`: `$this->business_unit_id`
  - `cost_center_id`: `$this->cost_center_id`
  - `manager_employee_id`: `$this->manager_employee_id`
  - `is_active`: `(bool) $this->is_active`
  - `translations`: `$this->translations ?? []`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/departments`

- **Route Name**: `api.v1.hr.departments.store`
- **Action**: `Modules\HumanResources\Http\Controllers\OrganizationController@storeDepartment`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\SaveDepartmentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$required, 'string', 'max:60', $unique]`
    - `name`: `[$required, 'string', 'max:150']`
    - `parent_id`: `['sometimes', 'nullable', 'uuid', TenantScopedRules::exists('hr_departments'), Rule::notIn([(string) $this->route('id')])]`
    - `business_unit_id`: `['sometimes', 'nullable', 'uuid', TenantScopedRules::exists('hr_business_units')]`
    - `cost_center_id`: `['sometimes', 'nullable', 'uuid', TenantScopedRules::exists('hr_cost_centers')]`
    - `manager_employee_id`: `['sometimes', 'nullable', 'uuid', TenantScopedRules::exists('hr_employees')]`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\HumanResources\Http\Resources\DepartmentResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `parent_id`: `$this->parent_id`
  - `business_unit_id`: `$this->business_unit_id`
  - `cost_center_id`: `$this->cost_center_id`
  - `manager_employee_id`: `$this->manager_employee_id`
  - `is_active`: `(bool) $this->is_active`
  - `translations`: `$this->translations ?? []`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/hr/departments/{id}`

- **Route Name**: `api.v1.hr.departments.update`
- **Action**: `Modules\HumanResources\Http\Controllers\OrganizationController@updateDepartment`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\SaveDepartmentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$required, 'string', 'max:60', $unique]`
    - `name`: `[$required, 'string', 'max:150']`
    - `parent_id`: `['sometimes', 'nullable', 'uuid', TenantScopedRules::exists('hr_departments'), Rule::notIn([(string) $this->route('id')])]`
    - `business_unit_id`: `['sometimes', 'nullable', 'uuid', TenantScopedRules::exists('hr_business_units')]`
    - `cost_center_id`: `['sometimes', 'nullable', 'uuid', TenantScopedRules::exists('hr_cost_centers')]`
    - `manager_employee_id`: `['sometimes', 'nullable', 'uuid', TenantScopedRules::exists('hr_employees')]`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\HumanResources\Http\Resources\DepartmentResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `parent_id`: `$this->parent_id`
  - `business_unit_id`: `$this->business_unit_id`
  - `cost_center_id`: `$this->cost_center_id`
  - `manager_employee_id`: `$this->manager_employee_id`
  - `is_active`: `(bool) $this->is_active`
  - `translations`: `$this->translations ?? []`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($ancestor === $department->id)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/hr/employee-documents/{id}`

- **Route Name**: `api.v1.hr.employee-documents.destroy`
- **Action**: `Modules\HumanResources\Http\Controllers\EmployeeDocumentController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->documents->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/employee-documents/{id}/download`

- **Route Name**: `api.v1.hr.employee-documents.download`
- **Action**: `Modules\HumanResources\Http\Controllers\EmployeeDocumentController@download`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`, `App\Http\Middleware\AuditSensitiveAccess:EmployeeDocument,EXPORTED,download`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `inline`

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

### `GET|HEAD /api/v1/hr/employee-documents/{id}/versions`

- **Route Name**: `api.v1.hr.employee-documents.versions.index`
- **Action**: `Modules\HumanResources\Http\Controllers\EmployeeDocumentVersionController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\HumanResources\Http\Resources\EmployeeDocumentResource`
  - `id`: `$document->id`
  - `employee_id`: `$document->employee_id`
  - `document_type`: `$document->document_type`
  - `title`: `$document->title`
  - `original_name`: `$document->original_name`
  - `mime_type`: `$document->mime_type`
  - `size_bytes`: `$document->size_bytes`
  - `issue_date`: `$document->issue_date?->format('Y-m-d')`
  - `expiry_date`: `$document->expiry_date?->format('Y-m-d')`
  - `retention_until`: `$document->retention_until?->format('Y-m-d')`
  - `contains_health_data`: `(bool) $document->contains_health_data`
  - `is_confidential`: `(bool) $document->is_confidential`
  - `visible_to_employee`: `(bool) $document->visible_to_employee`
  - `status`: `$document->status`
  - `version`: `$document->version`
  - `version_group_id`: `$document->version_group_id ?? $document->id`
  - `supersedes_id`: `$document->supersedes_id`
  - `is_current`: `(bool) $document->is_current`
  - `checksum_sha256`: `$document->checksum_sha256`
  - `uploaded_by`: `$document->uploaded_by`
  - `created_at`: `$document->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->documents->versions()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/employee-documents/{id}/versions`

- **Route Name**: `api.v1.hr.employee-documents.versions.store`
- **Action**: `Modules\HumanResources\Http\Controllers\EmployeeDocumentVersionController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\MasterData\StoreDocumentVersionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `file`: `['required', 'file', 'max:20480', 'mimes:pdf,jpg,jpeg,png,doc,docx,odt,txt']`
    - `title`: `['sometimes', 'string', 'max:200']`
    - `issue_date`: `['sometimes', 'nullable', 'date_format:Y-m-d']`
    - `expiry_date`: `['sometimes', 'nullable', 'date_format:Y-m-d', Rule::when($this->filled('issue_date'), 'after_or_equal:issue_date')]`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\HumanResources\Http\Resources\EmployeeDocumentResource`
  - `id`: `$document->id`
  - `employee_id`: `$document->employee_id`
  - `document_type`: `$document->document_type`
  - `title`: `$document->title`
  - `original_name`: `$document->original_name`
  - `mime_type`: `$document->mime_type`
  - `size_bytes`: `$document->size_bytes`
  - `issue_date`: `$document->issue_date?->format('Y-m-d')`
  - `expiry_date`: `$document->expiry_date?->format('Y-m-d')`
  - `retention_until`: `$document->retention_until?->format('Y-m-d')`
  - `contains_health_data`: `(bool) $document->contains_health_data`
  - `is_confidential`: `(bool) $document->is_confidential`
  - `visible_to_employee`: `(bool) $document->visible_to_employee`
  - `status`: `$document->status`
  - `version`: `$document->version`
  - `version_group_id`: `$document->version_group_id ?? $document->id`
  - `supersedes_id`: `$document->supersedes_id`
  - `is_current`: `(bool) $document->is_current`
  - `checksum_sha256`: `$document->checksum_sha256`
  - `uploaded_by`: `$document->uploaded_by`
  - `created_at`: `$document->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->documents->addVersion()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/employees`

- **Route Name**: `api.v1.hr.employees.index`
- **Action**: `Modules\HumanResources\Http\Controllers\EmployeeController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`, `App\Http\Middleware\LogSensitiveDataReadAccess:hr_employee_records`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `employment_status`
  - `department_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\HumanResources\Http\Resources\EmployeeResource`
  - `__raw__`: `$this->maskFields($request, 'hr.employee', ['id' => $this->id, 'tenant_id' => $this->tenant_id, 'user_id' => $this->user_id, 'employee_number' => $this->employee_number, 'first_name' => $this->first_name, 'last_name' => $this->last_name, 'full_name' => $this->full_name, 'work_email' => $this->work_email, 'department_id' => $this->department_id, 'team_id' => $this->team_id, 'business_unit_id' => $this->business_unit_id, 'cost_center_id' => $this->cost_center_id, 'position_id' => $this->position_id, 'job_grade_id' => $this->job_grade_id, 'manager_id' => $this->manager_id, 'employment_status' => $this->employment_status, 'employment_type' => $this->employment_type, 'hire_date' => $this->hire_date?->format('Y-m-d'), 'probation_end_date' => $this->probation_end_date?->format('Y-m-d'), 'termination_date' => $this->termination_date?->format('Y-m-d'), 'base_annual_salary' => (float) $this->base_annual_salary, 'hourly_cost_rate' => (float) $this->hourly_cost_rate, 'currency' => $this->currency, 'fte_ratio' => (float) $this->fte_ratio, 'approval_status' => $this->approval_status, 'is_locked' => (bool) $this->is_locked, 'equipment_assigned' => $this->equipment_assigned ?? [], 'created_at' => $this->created_at?->toIso8601String(), 'is_eu_eea_ch_citizen' => $employee->is_eu_eea_ch_citizen, 'status_period' => ['started_on' => $employee->status_started_on?->format('Y-m-d'), 'ends_on' => $employee->status_ends_on?->format('Y-m-d'), 'reason' => $employee->status_reason, 'previous_status' => $employee->status_previous], 'emergency_contacts' => EmergencyContactResource::collection($this->whenLoaded('emergencyContacts')), 'residence_permits' => ResidencePermitResource::collection($this->whenLoaded('residencePermits')), 'swiss_permit' => $this->when($employee->relationLoaded('residencePermits') && app()->bound(EmployeeSwissPermitReaderInterface::class), fn() => app(EmployeeSwissPermitReaderInterface::class)->forEmployee((string) $employee->id))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->has('employment_status'))`
  - Branch: `if ($request->has('department_id'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/employees`

- **Route Name**: `api.v1.hr.employees.store`
- **Action**: `Modules\HumanResources\Http\Controllers\EmployeeController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`, `App\Http\Middleware\LogSensitiveDataReadAccess:hr_employee_records`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `first_name`
  - `last_name`
  - `work_email`
  - `base_annual_salary`
  - `hire_date`
  - `employee_number`
  - `user_id`
  - `department_id`
  - `team_id`
  - `business_unit_id`
  - `cost_center_id`
  - `position_id`
  - `job_grade_id`
  - `manager_id`
  - `employment_type` (default: `'full_time'`)
  - `contract_type` (default: `'permanent'`)
  - `weekly_hours` (default: `40.0`)
  - `probation_months` (default: `3`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\HireEmployeeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `first_name`: `['required', 'string', 'max:100']`
    - `last_name`: `['required', 'string', 'max:100']`
    - `work_email`: `['required', 'email', 'max:180']`
    - `base_annual_salary`: `['required', 'numeric', 'min:0']`
    - `hire_date`: `['nullable', 'date']`
    - `department_id`: `['nullable', 'uuid']`
    - `team_id`: `['nullable', 'uuid']`
    - `business_unit_id`: `['nullable', 'uuid']`
    - `cost_center_id`: `['nullable', 'uuid']`
    - `position_id`: `['nullable', 'uuid']`
    - `job_grade_id`: `['nullable', 'uuid']`
    - `manager_id`: `['nullable', 'uuid']`
    - `employment_type`: `['nullable', 'string', 'in:full_time,part_time,contractor,apprentice,seasonal']`
    - `contract_type`: `['nullable', 'string', 'in:permanent,fixed_term,apprenticeship,contractor,internship']`
    - `weekly_hours`: `['nullable', 'numeric', 'min:1', 'max:60']`
    - `probation_months`: `['nullable', 'integer', 'min:0', 'max:12']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\HumanResources\Http\Resources\EmployeeResource`
  - `__raw__`: `$this->maskFields($request, 'hr.employee', ['id' => $this->id, 'tenant_id' => $this->tenant_id, 'user_id' => $this->user_id, 'employee_number' => $this->employee_number, 'first_name' => $this->first_name, 'last_name' => $this->last_name, 'full_name' => $this->full_name, 'work_email' => $this->work_email, 'department_id' => $this->department_id, 'team_id' => $this->team_id, 'business_unit_id' => $this->business_unit_id, 'cost_center_id' => $this->cost_center_id, 'position_id' => $this->position_id, 'job_grade_id' => $this->job_grade_id, 'manager_id' => $this->manager_id, 'employment_status' => $this->employment_status, 'employment_type' => $this->employment_type, 'hire_date' => $this->hire_date?->format('Y-m-d'), 'probation_end_date' => $this->probation_end_date?->format('Y-m-d'), 'termination_date' => $this->termination_date?->format('Y-m-d'), 'base_annual_salary' => (float) $this->base_annual_salary, 'hourly_cost_rate' => (float) $this->hourly_cost_rate, 'currency' => $this->currency, 'fte_ratio' => (float) $this->fte_ratio, 'approval_status' => $this->approval_status, 'is_locked' => (bool) $this->is_locked, 'equipment_assigned' => $this->equipment_assigned ?? [], 'created_at' => $this->created_at?->toIso8601String(), 'is_eu_eea_ch_citizen' => $employee->is_eu_eea_ch_citizen, 'status_period' => ['started_on' => $employee->status_started_on?->format('Y-m-d'), 'ends_on' => $employee->status_ends_on?->format('Y-m-d'), 'reason' => $employee->status_reason, 'previous_status' => $employee->status_previous], 'emergency_contacts' => EmergencyContactResource::collection($this->whenLoaded('emergencyContacts')), 'residence_permits' => ResidencePermitResource::collection($this->whenLoaded('residencePermits')), 'swiss_permit' => $this->when($employee->relationLoaded('residencePermits') && app()->bound(EmployeeSwissPermitReaderInterface::class), fn() => app(EmployeeSwissPermitReaderInterface::class)->forEmployee((string) $employee->id))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`, `$this->lifecycleService->hireEmployee()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/employees/{id}`

- **Route Name**: `api.v1.hr.employees.show`
- **Action**: `Modules\HumanResources\Http\Controllers\EmployeeController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`, `App\Http\Middleware\LogSensitiveDataReadAccess:hr_employee_records`, `App\Http\Middleware\AuditSensitiveAccess:Employee,VIEWED`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\HumanResources\Http\Resources\EmployeeResource`
  - `__raw__`: `$this->maskFields($request, 'hr.employee', ['id' => $this->id, 'tenant_id' => $this->tenant_id, 'user_id' => $this->user_id, 'employee_number' => $this->employee_number, 'first_name' => $this->first_name, 'last_name' => $this->last_name, 'full_name' => $this->full_name, 'work_email' => $this->work_email, 'department_id' => $this->department_id, 'team_id' => $this->team_id, 'business_unit_id' => $this->business_unit_id, 'cost_center_id' => $this->cost_center_id, 'position_id' => $this->position_id, 'job_grade_id' => $this->job_grade_id, 'manager_id' => $this->manager_id, 'employment_status' => $this->employment_status, 'employment_type' => $this->employment_type, 'hire_date' => $this->hire_date?->format('Y-m-d'), 'probation_end_date' => $this->probation_end_date?->format('Y-m-d'), 'termination_date' => $this->termination_date?->format('Y-m-d'), 'base_annual_salary' => (float) $this->base_annual_salary, 'hourly_cost_rate' => (float) $this->hourly_cost_rate, 'currency' => $this->currency, 'fte_ratio' => (float) $this->fte_ratio, 'approval_status' => $this->approval_status, 'is_locked' => (bool) $this->is_locked, 'equipment_assigned' => $this->equipment_assigned ?? [], 'created_at' => $this->created_at?->toIso8601String(), 'is_eu_eea_ch_citizen' => $employee->is_eu_eea_ch_citizen, 'status_period' => ['started_on' => $employee->status_started_on?->format('Y-m-d'), 'ends_on' => $employee->status_ends_on?->format('Y-m-d'), 'reason' => $employee->status_reason, 'previous_status' => $employee->status_previous], 'emergency_contacts' => EmergencyContactResource::collection($this->whenLoaded('emergencyContacts')), 'residence_permits' => ResidencePermitResource::collection($this->whenLoaded('residencePermits')), 'swiss_permit' => $this->when($employee->relationLoaded('residencePermits') && app()->bound(EmployeeSwissPermitReaderInterface::class), fn() => app(EmployeeSwissPermitReaderInterface::class)->forEmployee((string) $employee->id))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['emergencyContacts', 'residencePermits']`
- **Service / Action Calls**: `$this->tenantContext->getTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/hr/employees/{id}`

- **Route Name**: `api.v1.hr.employees.update`
- **Action**: `Modules\HumanResources\Http\Controllers\EmployeeController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`, `App\Http\Middleware\LogSensitiveDataReadAccess:hr_employee_records`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\HumanResources\Http\Resources\EmployeeResource`
  - `__raw__`: `$this->maskFields($request, 'hr.employee', ['id' => $this->id, 'tenant_id' => $this->tenant_id, 'user_id' => $this->user_id, 'employee_number' => $this->employee_number, 'first_name' => $this->first_name, 'last_name' => $this->last_name, 'full_name' => $this->full_name, 'work_email' => $this->work_email, 'department_id' => $this->department_id, 'team_id' => $this->team_id, 'business_unit_id' => $this->business_unit_id, 'cost_center_id' => $this->cost_center_id, 'position_id' => $this->position_id, 'job_grade_id' => $this->job_grade_id, 'manager_id' => $this->manager_id, 'employment_status' => $this->employment_status, 'employment_type' => $this->employment_type, 'hire_date' => $this->hire_date?->format('Y-m-d'), 'probation_end_date' => $this->probation_end_date?->format('Y-m-d'), 'termination_date' => $this->termination_date?->format('Y-m-d'), 'base_annual_salary' => (float) $this->base_annual_salary, 'hourly_cost_rate' => (float) $this->hourly_cost_rate, 'currency' => $this->currency, 'fte_ratio' => (float) $this->fte_ratio, 'approval_status' => $this->approval_status, 'is_locked' => (bool) $this->is_locked, 'equipment_assigned' => $this->equipment_assigned ?? [], 'created_at' => $this->created_at?->toIso8601String(), 'is_eu_eea_ch_citizen' => $employee->is_eu_eea_ch_citizen, 'status_period' => ['started_on' => $employee->status_started_on?->format('Y-m-d'), 'ends_on' => $employee->status_ends_on?->format('Y-m-d'), 'reason' => $employee->status_reason, 'previous_status' => $employee->status_previous], 'emergency_contacts' => EmergencyContactResource::collection($this->whenLoaded('emergencyContacts')), 'residence_permits' => ResidencePermitResource::collection($this->whenLoaded('residencePermits')), 'swiss_permit' => $this->when($employee->relationLoaded('residencePermits') && app()->bound(EmployeeSwissPermitReaderInterface::class), fn() => app(EmployeeSwissPermitReaderInterface::class)->forEmployee((string) $employee->id))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/hr/employees/{id}`

- **Route Name**: `api.v1.hr.employees.destroy`
- **Action**: `Modules\HumanResources\Http\Controllers\EmployeeController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`, `App\Http\Middleware\LogSensitiveDataReadAccess:hr_employee_records`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['message' => 'Employee record archived'])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/employees/{id}/complete-probation`

- **Route Name**: `api.v1.hr.employees.complete-probation`
- **Action**: `Modules\HumanResources\Http\Controllers\EmployeeController@completeProbation`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`, `App\Http\Middleware\LogSensitiveDataReadAccess:hr_employee_records`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `confirmation_date`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\HumanResources\Http\Resources\EmployeeResource`
  - `__raw__`: `$this->maskFields($request, 'hr.employee', ['id' => $this->id, 'tenant_id' => $this->tenant_id, 'user_id' => $this->user_id, 'employee_number' => $this->employee_number, 'first_name' => $this->first_name, 'last_name' => $this->last_name, 'full_name' => $this->full_name, 'work_email' => $this->work_email, 'department_id' => $this->department_id, 'team_id' => $this->team_id, 'business_unit_id' => $this->business_unit_id, 'cost_center_id' => $this->cost_center_id, 'position_id' => $this->position_id, 'job_grade_id' => $this->job_grade_id, 'manager_id' => $this->manager_id, 'employment_status' => $this->employment_status, 'employment_type' => $this->employment_type, 'hire_date' => $this->hire_date?->format('Y-m-d'), 'probation_end_date' => $this->probation_end_date?->format('Y-m-d'), 'termination_date' => $this->termination_date?->format('Y-m-d'), 'base_annual_salary' => (float) $this->base_annual_salary, 'hourly_cost_rate' => (float) $this->hourly_cost_rate, 'currency' => $this->currency, 'fte_ratio' => (float) $this->fte_ratio, 'approval_status' => $this->approval_status, 'is_locked' => (bool) $this->is_locked, 'equipment_assigned' => $this->equipment_assigned ?? [], 'created_at' => $this->created_at?->toIso8601String(), 'is_eu_eea_ch_citizen' => $employee->is_eu_eea_ch_citizen, 'status_period' => ['started_on' => $employee->status_started_on?->format('Y-m-d'), 'ends_on' => $employee->status_ends_on?->format('Y-m-d'), 'reason' => $employee->status_reason, 'previous_status' => $employee->status_previous], 'emergency_contacts' => EmergencyContactResource::collection($this->whenLoaded('emergencyContacts')), 'residence_permits' => ResidencePermitResource::collection($this->whenLoaded('residencePermits')), 'swiss_permit' => $this->when($employee->relationLoaded('residencePermits') && app()->bound(EmployeeSwissPermitReaderInterface::class), fn() => app(EmployeeSwissPermitReaderInterface::class)->forEmployee((string) $employee->id))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`, `$this->lifecycleService->completeProbation()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/employees/{id}/contracts`

- **Route Name**: `api.v1.hr.contracts.index`
- **Action**: `Modules\HumanResources\Http\Controllers\EmploymentContractController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\HumanResources\Http\Resources\EmploymentContractResource`
  - `id`: `$contract->id`
  - `employee_id`: `$contract->employee_id`
  - `contract_number`: `$contract->contract_number`
  - `contract_type`: `$contract->contract_type`
  - `job_title`: `$contract->job_title`
  - `job_grade_id`: `$contract->job_grade_id`
  - `collective_agreement`: `$contract->collective_agreement`
  - `collective_agreement_id`: `$contract->collective_agreement_id`
  - `collective_agreement_level_id`: `$contract->collective_agreement_level_id`
  - `level_code`: `$contract->level_code`
  - `start_date`: `$contract->start_date->format('Y-m-d')`
  - `end_date`: `$contract->end_date?->format('Y-m-d')`
  - `probation_end_date`: `$contract->probation_end_date?->format('Y-m-d')`
  - `weekly_hours`: `(string) $contract->weekly_hours`
  - `fte_percentage`: `(string) $contract->fte_percentage`
  - `base_annual_salary`: `(string) $contract->base_annual_salary`
  - `hourly_rate`: `(string) $contract->hourly_rate`
  - `loaded_hourly_cost`: `(string) $contract->loaded_hourly_cost`
  - `currency`: `$contract->currency`
  - `status`: `$contract->status`
  - `is_active`: `(bool) $contract->is_active`
  - `superseded_by_contract_id`: `$contract->superseded_by_contract_id`
  - `terms`: `$contract->terms`
  - `notes`: `$contract->notes`
  - `notice_period_value`: `$contract->notice_period_value`
  - `notice_period_unit`: `$contract->notice_period_unit`
  - `notice_period_employer_value`: `$contract->notice_period_employer_value`
  - `notice_period_employer_unit`: `$contract->notice_period_employer_unit`
  - `notice_period_employee_value`: `$contract->notice_period_employee_value`
  - `notice_period_employee_unit`: `$contract->notice_period_employee_unit`
  - `notice_period_basis`: `$contract->notice_period_basis`
  - `notice_end_date`: `$contract->notice_end_date?->format('Y-m-d')`
  - `installments_per_year`: `$contract->installments_per_year`
  - `salary_components`: `$contract->relationLoaded('salaryComponents') ? $contract->salaryComponents->map(static fn(ContractSalaryComponent $component): array => self::component($component))->values()->all() : []`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'salaryComponents'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/employees/{id}/contracts`

- **Route Name**: `api.v1.hr.contracts.store`
- **Action**: `Modules\HumanResources\Http\Controllers\EmploymentContractController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\StoreEmploymentContractRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `contract_number`: `['sometimes', 'string', 'max:60', Rule::unique('hr_employment_contracts', 'contract_number')->where('tenant_id', app(TenantContext::class)->getTenantId())]`
    - `contract_type`: `['required', Rule::in(['permanent', 'fixed_term', 'apprenticeship', 'contractor', 'internship', 'seasonal'])]`
    - `employment_type`: `['sometimes', Rule::in(['full_time', 'part_time', 'contractor', 'apprentice', 'seasonal'])]`
    - `job_title`: `['required', 'string', 'max:150']`
    - `job_grade_id`: `['sometimes', 'nullable', 'uuid', TenantScopedRules::exists('hr_job_grades')]`
    - `collective_agreement`: `['sometimes', 'nullable', 'string', 'max:120']`
    - `collective_agreement_id`: `['sometimes', 'nullable', 'uuid', TenantScopedRules::existsInTable('payroll_collective_agreements')]`
    - `collective_agreement_level_id`: `['sometimes', 'nullable', 'uuid', 'required_with:collective_agreement_id', Rule::exists('payroll_collective_agreement_levels', 'id')->where('agreement_id', $this->input('collective_agreement_id'))]`
    - `level_code`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `start_date`: `['required', 'date_format:Y-m-d']`
    - `end_date`: `['sometimes', 'nullable', 'date_format:Y-m-d', 'after_or_equal:start_date']`
    - `probation_end_date`: `['sometimes', 'nullable', 'date_format:Y-m-d', 'after_or_equal:start_date']`
    - `weekly_hours`: `['required', 'decimal:0,2', 'gt:0', 'max:80']`
    - `fte_percentage`: `['sometimes', 'decimal:0,2', 'gt:0', 'max:100']`
    - `base_annual_salary`: `['required', 'decimal:0,2', 'min:0']`
    - `hourly_rate`: `['sometimes', 'decimal:0,2', 'min:0']`
    - `loaded_hourly_cost`: `['sometimes', 'decimal:0,2', 'min:0']`
    - `currency`: `['sometimes', 'string', 'size:3']`
    - `terms`: `['sometimes', 'nullable', 'array']`
    - `notes`: `['sometimes', 'nullable', 'string', 'max:5000']`
    - `salary_components`: `['sometimes', 'array', 'max:50']`
    - `salary_components.*.wage_type_code`: `['required', 'string', 'max:20']`
    - `salary_components.*.description`: `['required', 'string', 'max:150']`
    - `salary_components.*.amount`: `['required', 'decimal:0,2']`
    - `salary_components.*.frequency`: `['sometimes', Rule::in(['monthly', 'annual'])]`
    - `salary_components.*.valid_from`: `['sometimes', 'date_format:Y-m-d']`
    - `salary_components.*.valid_to`: `['sometimes', 'nullable', 'date_format:Y-m-d']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\HumanResources\Http\Resources\EmploymentContractResource`
  - `id`: `$contract->id`
  - `employee_id`: `$contract->employee_id`
  - `contract_number`: `$contract->contract_number`
  - `contract_type`: `$contract->contract_type`
  - `job_title`: `$contract->job_title`
  - `job_grade_id`: `$contract->job_grade_id`
  - `collective_agreement`: `$contract->collective_agreement`
  - `collective_agreement_id`: `$contract->collective_agreement_id`
  - `collective_agreement_level_id`: `$contract->collective_agreement_level_id`
  - `level_code`: `$contract->level_code`
  - `start_date`: `$contract->start_date->format('Y-m-d')`
  - `end_date`: `$contract->end_date?->format('Y-m-d')`
  - `probation_end_date`: `$contract->probation_end_date?->format('Y-m-d')`
  - `weekly_hours`: `(string) $contract->weekly_hours`
  - `fte_percentage`: `(string) $contract->fte_percentage`
  - `base_annual_salary`: `(string) $contract->base_annual_salary`
  - `hourly_rate`: `(string) $contract->hourly_rate`
  - `loaded_hourly_cost`: `(string) $contract->loaded_hourly_cost`
  - `currency`: `$contract->currency`
  - `status`: `$contract->status`
  - `is_active`: `(bool) $contract->is_active`
  - `superseded_by_contract_id`: `$contract->superseded_by_contract_id`
  - `terms`: `$contract->terms`
  - `notes`: `$contract->notes`
  - `notice_period_value`: `$contract->notice_period_value`
  - `notice_period_unit`: `$contract->notice_period_unit`
  - `notice_period_employer_value`: `$contract->notice_period_employer_value`
  - `notice_period_employer_unit`: `$contract->notice_period_employer_unit`
  - `notice_period_employee_value`: `$contract->notice_period_employee_value`
  - `notice_period_employee_unit`: `$contract->notice_period_employee_unit`
  - `notice_period_basis`: `$contract->notice_period_basis`
  - `notice_end_date`: `$contract->notice_end_date?->format('Y-m-d')`
  - `installments_per_year`: `$contract->installments_per_year`
  - `salary_components`: `$contract->relationLoaded('salaryComponents') ? $contract->salaryComponents->map(static fn(ContractSalaryComponent $component): array => self::component($component))->values()->all() : []`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->contracts->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/employees/{id}/documents`

- **Route Name**: `api.v1.hr.employee-documents.index`
- **Action**: `Modules\HumanResources\Http\Controllers\EmployeeDocumentController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`, `App\Http\Middleware\AuditSensitiveAccess:EmployeeDocument,VIEWED`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\HumanResources\Http\Resources\EmployeeDocumentResource`
  - `id`: `$document->id`
  - `employee_id`: `$document->employee_id`
  - `document_type`: `$document->document_type`
  - `title`: `$document->title`
  - `original_name`: `$document->original_name`
  - `mime_type`: `$document->mime_type`
  - `size_bytes`: `$document->size_bytes`
  - `issue_date`: `$document->issue_date?->format('Y-m-d')`
  - `expiry_date`: `$document->expiry_date?->format('Y-m-d')`
  - `retention_until`: `$document->retention_until?->format('Y-m-d')`
  - `contains_health_data`: `(bool) $document->contains_health_data`
  - `is_confidential`: `(bool) $document->is_confidential`
  - `visible_to_employee`: `(bool) $document->visible_to_employee`
  - `status`: `$document->status`
  - `version`: `$document->version`
  - `version_group_id`: `$document->version_group_id ?? $document->id`
  - `supersedes_id`: `$document->supersedes_id`
  - `is_current`: `(bool) $document->is_current`
  - `checksum_sha256`: `$document->checksum_sha256`
  - `uploaded_by`: `$document->uploaded_by`
  - `created_at`: `$document->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/employees/{id}/documents`

- **Route Name**: `api.v1.hr.employee-documents.store`
- **Action**: `Modules\HumanResources\Http\Controllers\EmployeeDocumentController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\StoreEmployeeDocumentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `file`: `['required', 'file', 'max:20480', 'mimes:pdf,jpg,jpeg,png,doc,docx,odt,txt']`
    - `document_type`: `['required', Rule::in(['contract', 'amendment', 'id_card', 'work_permit', 'medical_fitness', 'certificate', 'training', 'nda', 'warning', 'payslip', 'other'])]`
    - `title`: `['required', 'string', 'max:200']`
    - `issue_date`: `['sometimes', 'nullable', 'date_format:Y-m-d']`
    - `expiry_date`: `['sometimes', 'nullable', 'date_format:Y-m-d', Rule::when($this->filled('issue_date'), 'after_or_equal:issue_date')]`
    - `retention_until`: `['sometimes', 'nullable', 'date_format:Y-m-d', 'after:today']`
    - `contains_health_data`: `['sometimes', 'boolean']`
    - `is_confidential`: `['sometimes', 'boolean']`
    - `visible_to_employee`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\HumanResources\Http\Resources\EmployeeDocumentResource`
  - `id`: `$document->id`
  - `employee_id`: `$document->employee_id`
  - `document_type`: `$document->document_type`
  - `title`: `$document->title`
  - `original_name`: `$document->original_name`
  - `mime_type`: `$document->mime_type`
  - `size_bytes`: `$document->size_bytes`
  - `issue_date`: `$document->issue_date?->format('Y-m-d')`
  - `expiry_date`: `$document->expiry_date?->format('Y-m-d')`
  - `retention_until`: `$document->retention_until?->format('Y-m-d')`
  - `contains_health_data`: `(bool) $document->contains_health_data`
  - `is_confidential`: `(bool) $document->is_confidential`
  - `visible_to_employee`: `(bool) $document->visible_to_employee`
  - `status`: `$document->status`
  - `version`: `$document->version`
  - `version_group_id`: `$document->version_group_id ?? $document->id`
  - `supersedes_id`: `$document->supersedes_id`
  - `is_current`: `(bool) $document->is_current`
  - `checksum_sha256`: `$document->checksum_sha256`
  - `uploaded_by`: `$document->uploaded_by`
  - `created_at`: `$document->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->documents->store()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/employees/{id}/emergency-contacts`

- **Route Name**: `api.v1.hr.employees.emergency-contacts.index`
- **Action**: `Modules\HumanResources\Http\Controllers\EmployeeMasterDataController@contacts`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\HumanResources\Http\Resources\EmergencyContactResource`
  - `id`: `$contact->id`
  - `employee_id`: `$contact->employee_id`
  - `name`: `$contact->name`
  - `relationship`: `$contact->relationship`
  - `phone`: `$contact->phone`
  - `alternate_phone`: `$contact->alternate_phone`
  - `email`: `$contact->email`
  - `priority`: `$contact->priority`
  - `notes`: `$contact->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/employees/{id}/emergency-contacts`

- **Route Name**: `api.v1.hr.employees.emergency-contacts.store`
- **Action**: `Modules\HumanResources\Http\Controllers\EmployeeMasterDataController@storeContact`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\MasterData\SaveEmergencyContactRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `[$required, 'string', 'max:160']`
    - `relationship`: `['sometimes', 'nullable', 'string', 'max:80']`
    - `phone`: `[$required, 'string', 'max:40']`
    - `alternate_phone`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `email`: `['sometimes', 'nullable', 'email', 'max:191']`
    - `priority`: `['sometimes', 'integer', 'between:1,99']`
    - `notes`: `['sometimes', 'nullable', 'string', 'max:1000']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\HumanResources\Http\Resources\EmergencyContactResource`
  - `id`: `$contact->id`
  - `employee_id`: `$contact->employee_id`
  - `name`: `$contact->name`
  - `relationship`: `$contact->relationship`
  - `phone`: `$contact->phone`
  - `alternate_phone`: `$contact->alternate_phone`
  - `email`: `$contact->email`
  - `priority`: `$contact->priority`
  - `notes`: `$contact->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/hr/employees/{id}/emergency-contacts/{contactId}`

- **Route Name**: `api.v1.hr.employees.emergency-contacts.update`
- **Action**: `Modules\HumanResources\Http\Controllers\EmployeeMasterDataController@updateContact`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `id`, `contactId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\MasterData\SaveEmergencyContactRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `[$required, 'string', 'max:160']`
    - `relationship`: `['sometimes', 'nullable', 'string', 'max:80']`
    - `phone`: `[$required, 'string', 'max:40']`
    - `alternate_phone`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `email`: `['sometimes', 'nullable', 'email', 'max:191']`
    - `priority`: `['sometimes', 'integer', 'between:1,99']`
    - `notes`: `['sometimes', 'nullable', 'string', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\HumanResources\Http\Resources\EmergencyContactResource`
  - `id`: `$contact->id`
  - `employee_id`: `$contact->employee_id`
  - `name`: `$contact->name`
  - `relationship`: `$contact->relationship`
  - `phone`: `$contact->phone`
  - `alternate_phone`: `$contact->alternate_phone`
  - `email`: `$contact->email`
  - `priority`: `$contact->priority`
  - `notes`: `$contact->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/hr/employees/{id}/emergency-contacts/{contactId}`

- **Route Name**: `api.v1.hr.employees.emergency-contacts.destroy`
- **Action**: `Modules\HumanResources\Http\Controllers\EmployeeMasterDataController@destroyContact`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `id`, `contactId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/employees/{id}/goal-progress`

- **Route Name**: `api.v1.hr.employees.goal-progress`
- **Action**: `Modules\HumanResources\Http\Controllers\GoalsController@employeeProgress`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `goal_cycle_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => ['employee_id' => $employee->id, 'goal_cycle_id' => $cycleId, 'progress' => $this->goals->employeeProgress((string) $employee->id, is_string($cycleId) ? $cycleId : null)]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->goals->employeeProgress()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/employees/{id}/parental-leave/end`

- **Route Name**: `api.v1.hr.employees.parental-leave.end`
- **Action**: `Modules\HumanResources\Http\Controllers\EmployeeMasterDataController@endParentalLeave`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\MasterData\EmployeeStatusPeriodRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `effective_date`: `['sometimes', 'date_format:Y-m-d']`
    - `ends_on`: `['sometimes', 'nullable', 'date_format:Y-m-d', 'after_or_equal:effective_date']`
    - `reason`: `[$isSuspension ? 'required' : 'sometimes', 'nullable', 'string', 'min:3', 'max:255']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->lifecycle->endParentalLeave()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/employees/{id}/parental-leave/start`

- **Route Name**: `api.v1.hr.employees.parental-leave.start`
- **Action**: `Modules\HumanResources\Http\Controllers\EmployeeMasterDataController@startParentalLeave`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\MasterData\EmployeeStatusPeriodRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `effective_date`: `['sometimes', 'date_format:Y-m-d']`
    - `ends_on`: `['sometimes', 'nullable', 'date_format:Y-m-d', 'after_or_equal:effective_date']`
    - `reason`: `[$isSuspension ? 'required' : 'sometimes', 'nullable', 'string', 'min:3', 'max:255']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->lifecycle->startParentalLeave()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/employees/{id}/promote`

- **Route Name**: `api.v1.hr.employees.promote`
- **Action**: `Modules\HumanResources\Http\Controllers\EmployeeController@promote`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`, `App\Http\Middleware\LogSensitiveDataReadAccess:hr_employee_records`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `new_position_id`
  - `new_job_grade_id`
  - `new_base_annual_salary`
  - `effective_date`
  - `reason` (default: `'Merit and performance promotion'`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\PromoteEmployeeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `new_position_id`: `['nullable', 'uuid']`
    - `new_job_grade_id`: `['nullable', 'uuid']`
    - `new_base_annual_salary`: `['required', 'numeric', 'min:0']`
    - `effective_date`: `['nullable', 'date']`
    - `reason`: `['nullable', 'string', 'max:500']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $event], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`, `$this->lifecycleService->promoteEmployee()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/employees/{id}/rehire`

- **Route Name**: `api.v1.hr.employees.rehire`
- **Action**: `Modules\HumanResources\Http\Controllers\EmployeeController@rehire`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`, `App\Http\Middleware\LogSensitiveDataReadAccess:hr_employee_records`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `new_base_annual_salary` (default: `(float`)
  - `rehire_date`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\HumanResources\Http\Resources\EmployeeResource`
  - `__raw__`: `$this->maskFields($request, 'hr.employee', ['id' => $this->id, 'tenant_id' => $this->tenant_id, 'user_id' => $this->user_id, 'employee_number' => $this->employee_number, 'first_name' => $this->first_name, 'last_name' => $this->last_name, 'full_name' => $this->full_name, 'work_email' => $this->work_email, 'department_id' => $this->department_id, 'team_id' => $this->team_id, 'business_unit_id' => $this->business_unit_id, 'cost_center_id' => $this->cost_center_id, 'position_id' => $this->position_id, 'job_grade_id' => $this->job_grade_id, 'manager_id' => $this->manager_id, 'employment_status' => $this->employment_status, 'employment_type' => $this->employment_type, 'hire_date' => $this->hire_date?->format('Y-m-d'), 'probation_end_date' => $this->probation_end_date?->format('Y-m-d'), 'termination_date' => $this->termination_date?->format('Y-m-d'), 'base_annual_salary' => (float) $this->base_annual_salary, 'hourly_cost_rate' => (float) $this->hourly_cost_rate, 'currency' => $this->currency, 'fte_ratio' => (float) $this->fte_ratio, 'approval_status' => $this->approval_status, 'is_locked' => (bool) $this->is_locked, 'equipment_assigned' => $this->equipment_assigned ?? [], 'created_at' => $this->created_at?->toIso8601String(), 'is_eu_eea_ch_citizen' => $employee->is_eu_eea_ch_citizen, 'status_period' => ['started_on' => $employee->status_started_on?->format('Y-m-d'), 'ends_on' => $employee->status_ends_on?->format('Y-m-d'), 'reason' => $employee->status_reason, 'previous_status' => $employee->status_previous], 'emergency_contacts' => EmergencyContactResource::collection($this->whenLoaded('emergencyContacts')), 'residence_permits' => ResidencePermitResource::collection($this->whenLoaded('residencePermits')), 'swiss_permit' => $this->when($employee->relationLoaded('residencePermits') && app()->bound(EmployeeSwissPermitReaderInterface::class), fn() => app(EmployeeSwissPermitReaderInterface::class)->forEmployee((string) $employee->id))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`, `$this->lifecycleService->rehireEmployee()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/employees/{id}/reinstate`

- **Route Name**: `api.v1.hr.employees.reinstate`
- **Action**: `Modules\HumanResources\Http\Controllers\EmployeeMasterDataController@reinstate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\MasterData\EmployeeStatusPeriodRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `effective_date`: `['sometimes', 'date_format:Y-m-d']`
    - `ends_on`: `['sometimes', 'nullable', 'date_format:Y-m-d', 'after_or_equal:effective_date']`
    - `reason`: `[$isSuspension ? 'required' : 'sometimes', 'nullable', 'string', 'min:3', 'max:255']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->lifecycle->reinstateEmployee()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/employees/{id}/residence-permits`

- **Route Name**: `api.v1.hr.employees.residence-permits.index`
- **Action**: `Modules\HumanResources\Http\Controllers\EmployeeMasterDataController@permits`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\HumanResources\Http\Resources\ResidencePermitResource`
  - `id`: `$permit->id`
  - `employee_id`: `$permit->employee_id`
  - `permit_type`: `$permit->permit_type->value`
  - `permit_number`: `$permit->permit_number`
  - `issued_on`: `$permit->issued_on?->toDateString()`
  - `expires_on`: `$permit->expires_on?->toDateString()`
  - `renewal_requested`: `$permit->renewal_requested`
  - `renewal_requested_on`: `$permit->renewal_requested_on?->toDateString()`
  - `is_expired`: `$permit->isExpiredAt(CarbonImmutable::today())`
  - `notes`: `$permit->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/employees/{id}/residence-permits`

- **Route Name**: `api.v1.hr.employees.residence-permits.store`
- **Action**: `Modules\HumanResources\Http\Controllers\EmployeeMasterDataController@storePermit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\MasterData\SaveResidencePermitRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `permit_type`: `[$required, Rule::enum(ResidencePermitType::class)]`
    - `permit_number`: `['sometimes', 'nullable', 'string', 'max:60']`
    - `issued_on`: `[Rule::when($expires && $this->isMethod('POST'), 'required', 'sometimes'), 'nullable', 'date_format:Y-m-d']`
    - `expires_on`: `[Rule::when($expires && $this->isMethod('POST'), 'required', 'sometimes'), 'nullable', 'date_format:Y-m-d', Rule::when($this->filled('issued_on'), 'after:issued_on')]`
    - `renewal_requested`: `['sometimes', 'boolean']`
    - `renewal_requested_on`: `[Rule::requiredIf(fn(): bool => $this->boolean('renewal_requested')), 'nullable', 'date_format:Y-m-d']`
    - `notes`: `['sometimes', 'nullable', 'string', 'max:1000']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\HumanResources\Http\Resources\ResidencePermitResource`
  - `id`: `$permit->id`
  - `employee_id`: `$permit->employee_id`
  - `permit_type`: `$permit->permit_type->value`
  - `permit_number`: `$permit->permit_number`
  - `issued_on`: `$permit->issued_on?->toDateString()`
  - `expires_on`: `$permit->expires_on?->toDateString()`
  - `renewal_requested`: `$permit->renewal_requested`
  - `renewal_requested_on`: `$permit->renewal_requested_on?->toDateString()`
  - `is_expired`: `$permit->isExpiredAt(CarbonImmutable::today())`
  - `notes`: `$permit->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($employee->is_eu_eea_ch_citizen === true)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/hr/employees/{id}/residence-permits/{permitId}`

- **Route Name**: `api.v1.hr.employees.residence-permits.update`
- **Action**: `Modules\HumanResources\Http\Controllers\EmployeeMasterDataController@updatePermit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `id`, `permitId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\MasterData\SaveResidencePermitRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `permit_type`: `[$required, Rule::enum(ResidencePermitType::class)]`
    - `permit_number`: `['sometimes', 'nullable', 'string', 'max:60']`
    - `issued_on`: `[Rule::when($expires && $this->isMethod('POST'), 'required', 'sometimes'), 'nullable', 'date_format:Y-m-d']`
    - `expires_on`: `[Rule::when($expires && $this->isMethod('POST'), 'required', 'sometimes'), 'nullable', 'date_format:Y-m-d', Rule::when($this->filled('issued_on'), 'after:issued_on')]`
    - `renewal_requested`: `['sometimes', 'boolean']`
    - `renewal_requested_on`: `[Rule::requiredIf(fn(): bool => $this->boolean('renewal_requested')), 'nullable', 'date_format:Y-m-d']`
    - `notes`: `['sometimes', 'nullable', 'string', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\HumanResources\Http\Resources\ResidencePermitResource`
  - `id`: `$permit->id`
  - `employee_id`: `$permit->employee_id`
  - `permit_type`: `$permit->permit_type->value`
  - `permit_number`: `$permit->permit_number`
  - `issued_on`: `$permit->issued_on?->toDateString()`
  - `expires_on`: `$permit->expires_on?->toDateString()`
  - `renewal_requested`: `$permit->renewal_requested`
  - `renewal_requested_on`: `$permit->renewal_requested_on?->toDateString()`
  - `is_expired`: `$permit->isExpiredAt(CarbonImmutable::today())`
  - `notes`: `$permit->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/hr/employees/{id}/residence-permits/{permitId}`

- **Route Name**: `api.v1.hr.employees.residence-permits.destroy`
- **Action**: `Modules\HumanResources\Http\Controllers\EmployeeMasterDataController@destroyPermit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `id`, `permitId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/employees/{id}/suspend`

- **Route Name**: `api.v1.hr.employees.suspend`
- **Action**: `Modules\HumanResources\Http\Controllers\EmployeeMasterDataController@suspend`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\MasterData\EmployeeStatusPeriodRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `effective_date`: `['sometimes', 'date_format:Y-m-d']`
    - `ends_on`: `['sometimes', 'nullable', 'date_format:Y-m-d', 'after_or_equal:effective_date']`
    - `reason`: `[$isSuspension ? 'required' : 'sometimes', 'nullable', 'string', 'min:3', 'max:255']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->lifecycle->suspendEmployee()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/employees/{id}/terminate`

- **Route Name**: `api.v1.hr.employees.terminate`
- **Action**: `Modules\HumanResources\Http\Controllers\EmployeeController@terminate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`, `App\Http\Middleware\LogSensitiveDataReadAccess:hr_employee_records`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `termination_date`
  - `reason`
  - `start_offboarding` (default: `true`)
  - `offboarding_template_id`
  - `notice_given_on`
  - `terminated_by` (default: `'employer'`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\TerminateEmployeeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `termination_date`: `['required', 'date']`
    - `reason`: `['required', 'string', 'max:1000']`
    - `start_offboarding`: `['nullable', 'boolean']`
    - `notice_given_on`: `['nullable', 'date_format:Y-m-d']`
    - `terminated_by`: `['nullable', 'in:employer,employee']`
    - `offboarding_template_id`: `['nullable', 'uuid', TenantScopedRules::exists('hr_onboarding_templates')]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\HumanResources\Http\Resources\EmployeeResource`
  - `__raw__`: `$this->maskFields($request, 'hr.employee', ['id' => $this->id, 'tenant_id' => $this->tenant_id, 'user_id' => $this->user_id, 'employee_number' => $this->employee_number, 'first_name' => $this->first_name, 'last_name' => $this->last_name, 'full_name' => $this->full_name, 'work_email' => $this->work_email, 'department_id' => $this->department_id, 'team_id' => $this->team_id, 'business_unit_id' => $this->business_unit_id, 'cost_center_id' => $this->cost_center_id, 'position_id' => $this->position_id, 'job_grade_id' => $this->job_grade_id, 'manager_id' => $this->manager_id, 'employment_status' => $this->employment_status, 'employment_type' => $this->employment_type, 'hire_date' => $this->hire_date?->format('Y-m-d'), 'probation_end_date' => $this->probation_end_date?->format('Y-m-d'), 'termination_date' => $this->termination_date?->format('Y-m-d'), 'base_annual_salary' => (float) $this->base_annual_salary, 'hourly_cost_rate' => (float) $this->hourly_cost_rate, 'currency' => $this->currency, 'fte_ratio' => (float) $this->fte_ratio, 'approval_status' => $this->approval_status, 'is_locked' => (bool) $this->is_locked, 'equipment_assigned' => $this->equipment_assigned ?? [], 'created_at' => $this->created_at?->toIso8601String(), 'is_eu_eea_ch_citizen' => $employee->is_eu_eea_ch_citizen, 'status_period' => ['started_on' => $employee->status_started_on?->format('Y-m-d'), 'ends_on' => $employee->status_ends_on?->format('Y-m-d'), 'reason' => $employee->status_reason, 'previous_status' => $employee->status_previous], 'emergency_contacts' => EmergencyContactResource::collection($this->whenLoaded('emergencyContacts')), 'residence_permits' => ResidencePermitResource::collection($this->whenLoaded('residencePermits')), 'swiss_permit' => $this->when($employee->relationLoaded('residencePermits') && app()->bound(EmployeeSwissPermitReaderInterface::class), fn() => app(EmployeeSwissPermitReaderInterface::class)->forEmployee((string) $employee->id))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`, `$this->lifecycleService->terminateEmployee()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/employees/{id}/transfer`

- **Route Name**: `api.v1.hr.employees.transfer`
- **Action**: `Modules\HumanResources\Http\Controllers\EmployeeController@transfer`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`, `App\Http\Middleware\LogSensitiveDataReadAccess:hr_employee_records`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `to_department_id`
  - `to_team_id`
  - `to_business_unit_id`
  - `to_cost_center_id`
  - `to_position_id`
  - `to_manager_id`
  - `effective_date`
  - `reason` (default: `'Organizational reassignment'`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\TransferEmployeeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `to_department_id`: `['nullable', 'uuid']`
    - `to_team_id`: `['nullable', 'uuid']`
    - `to_business_unit_id`: `['nullable', 'uuid']`
    - `to_cost_center_id`: `['nullable', 'uuid']`
    - `to_position_id`: `['nullable', 'uuid']`
    - `to_manager_id`: `['nullable', 'uuid']`
    - `effective_date`: `['nullable', 'date']`
    - `reason`: `['nullable', 'string', 'max:500']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $event], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`, `$this->lifecycleService->transferEmployee()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/exit-interviews`

- **Route Name**: `api.v1.hr.exit-interviews.index`
- **Action**: `Modules\HumanResources\Http\Controllers\OffboardingController@interviews`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`, `App\Http\Middleware\LogSensitiveDataReadAccess:hr_exit_interviews`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `employee_id`
  - `reason_code`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\HumanResources\Http\Resources\HrRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'employee:id,employee_number,full_name,department_id,termination_date'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/exit-interviews`

- **Route Name**: `api.v1.hr.exit-interviews.store`
- **Action**: `Modules\HumanResources\Http\Controllers\OffboardingController@storeInterview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`, `App\Http\Middleware\LogSensitiveDataReadAccess:hr_exit_interviews`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\StoreExitInterviewRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `employee_id`: `['required', 'uuid', TenantScopedRules::exists('hr_employees')]`
    - `interviewer_employee_id`: `['nullable', 'uuid', TenantScopedRules::exists('hr_employees')]`
    - `conducted_on`: `['required', 'date_format:Y-m-d']`
    - `reason_code`: `['required', Rule::in(ExitReasonCode::values())]`
    - `would_recommend`: `['nullable', 'boolean']`
    - `eligible_for_rehire`: `['nullable', 'boolean']`
    - `satisfaction_rating`: `['nullable', 'integer', 'between:1,5']`
    - `feedback`: `['nullable', 'string', 'max:10000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\HumanResources\Http\Resources\HrRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->offboarding->recordExitInterview()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/exit-reason-codes`

- **Route Name**: `api.v1.hr.exit-reason-codes.index`
- **Action**: `Modules\HumanResources\Http\Controllers\OffboardingController@reasonCodes`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => array_map(static fn(ExitReasonCode $code): array => ['code' => $code->value, 'voluntary' => $code->isVoluntary()], ExitReasonCode::cases())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/goal-cycles`

- **Route Name**: `api.v1.hr.goal-cycles.index`
- **Action**: `Modules\HumanResources\Http\Controllers\GoalsController@cycles`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\HumanResources\Http\Resources\HrRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/goal-cycles`

- **Route Name**: `api.v1.hr.goal-cycles.store`
- **Action**: `Modules\HumanResources\Http\Controllers\GoalsController@storeCycle`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\SaveGoalCycleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `[$required, 'string', 'max:120']`
    - `starts_on`: `[$required, 'date_format:Y-m-d']`
    - `ends_on`: `[$required, 'date_format:Y-m-d', 'after_or_equal:starts_on']`
    - `status`: `['sometimes', Rule::in([GoalCycle::StatusDraft, GoalCycle::StatusActive])]`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\HumanResources\Http\Resources\HrRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->goals->createCycle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/hr/goal-cycles/{id}`

- **Route Name**: `api.v1.hr.goal-cycles.update`
- **Action**: `Modules\HumanResources\Http\Controllers\GoalsController@updateCycle`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\SaveGoalCycleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `[$required, 'string', 'max:120']`
    - `starts_on`: `[$required, 'date_format:Y-m-d']`
    - `ends_on`: `[$required, 'date_format:Y-m-d', 'after_or_equal:starts_on']`
    - `status`: `['sometimes', Rule::in([GoalCycle::StatusDraft, GoalCycle::StatusActive])]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\HumanResources\Http\Resources\HrRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->goals->updateCycle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/goal-cycles/{id}/close`

- **Route Name**: `api.v1.hr.goal-cycles.close`
- **Action**: `Modules\HumanResources\Http\Controllers\GoalsController@closeCycle`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\HumanResources\Http\Resources\HrRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->goals->closeCycle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/hr/goal-key-results/{id}`

- **Route Name**: `api.v1.hr.goal-key-results.update`
- **Action**: `Modules\HumanResources\Http\Controllers\GoalsController@updateKeyResult`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\SaveGoalKeyResultRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `metric`: `[$required, 'string', 'max:180']`
    - `unit`: `['nullable', 'string', 'max:30']`
    - `start_value`: `['nullable', 'numeric', 'between:-99999999999999,99999999999999']`
    - `target_value`: `[$required, 'numeric', 'between:-99999999999999,99999999999999']`
    - `current_value`: `['nullable', 'numeric', 'between:-99999999999999,99999999999999']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\HumanResources\Http\Resources\HrRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->goals->updateKeyResult()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/hr/goal-key-results/{id}`

- **Route Name**: `api.v1.hr.goal-key-results.destroy`
- **Action**: `Modules\HumanResources\Http\Controllers\GoalsController@destroyKeyResult`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->goals->deleteKeyResult()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/goals`

- **Route Name**: `api.v1.hr.goals.index`
- **Action**: `Modules\HumanResources\Http\Controllers\GoalsController@goals`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `goal_cycle_id`
  - `level`
  - `employee_id`
  - `team_id`
  - `parent_goal_id`
  - `status`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\HumanResources\Http\Resources\HrRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'keyResults'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/goals`

- **Route Name**: `api.v1.hr.goals.store`
- **Action**: `Modules\HumanResources\Http\Controllers\GoalsController@storeGoal`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\SaveGoalRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `goal_cycle_id`: `$creating ? ['required', 'uuid', TenantScopedRules::exists('hr_goal_cycles')] : ['prohibited']`
    - `level`: `$creating ? ['required', Rule::in(Goal::Levels)] : ['prohibited']`
    - `employee_id`: `$creating ? ['required_if:level,' . Goal::LevelEmployee, 'nullable', 'uuid', TenantScopedRules::exists('hr_employees')] : ['prohibited']`
    - `team_id`: `$creating ? ['required_if:level,' . Goal::LevelTeam, 'nullable', 'uuid', TenantScopedRules::exists('hr_teams')] : ['prohibited']`
    - `parent_goal_id`: `['nullable', 'uuid', TenantScopedRules::exists('hr_goals')]`
    - `title`: `[$required, 'string', 'max:180']`
    - `description`: `['nullable', 'string', 'max:5000']`
    - `weight`: `['sometimes', 'numeric', 'gt:0', 'max:1000']`
    - `due_on`: `['nullable', 'date_format:Y-m-d']`
    - `status`: `['sometimes', Rule::in(Goal::Statuses)]`
    - `key_results`: `$creating ? ['sometimes', 'array', 'max:20'] : ['prohibited']`
    - `key_results.*.metric`: `['required', 'string', 'max:180']`
    - `key_results.*.unit`: `['nullable', 'string', 'max:30']`
    - `key_results.*.start_value`: `['nullable', 'numeric', 'between:-99999999999999,99999999999999']`
    - `key_results.*.target_value`: `['required', 'numeric', 'between:-99999999999999,99999999999999']`
    - `key_results.*.current_value`: `['nullable', 'numeric', 'between:-99999999999999,99999999999999']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\HumanResources\Http\Resources\HrRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'keyResults'`
- **Service / Action Calls**: `$this->goals->createGoal()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/goals/{id}`

- **Route Name**: `api.v1.hr.goals.show`
- **Action**: `Modules\HumanResources\Http\Controllers\GoalsController@showGoal`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\HumanResources\Http\Resources\HrRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['keyResults', 'checkIns', 'parent', 'children']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/hr/goals/{id}`

- **Route Name**: `api.v1.hr.goals.update`
- **Action**: `Modules\HumanResources\Http\Controllers\GoalsController@updateGoal`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\SaveGoalRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `goal_cycle_id`: `$creating ? ['required', 'uuid', TenantScopedRules::exists('hr_goal_cycles')] : ['prohibited']`
    - `level`: `$creating ? ['required', Rule::in(Goal::Levels)] : ['prohibited']`
    - `employee_id`: `$creating ? ['required_if:level,' . Goal::LevelEmployee, 'nullable', 'uuid', TenantScopedRules::exists('hr_employees')] : ['prohibited']`
    - `team_id`: `$creating ? ['required_if:level,' . Goal::LevelTeam, 'nullable', 'uuid', TenantScopedRules::exists('hr_teams')] : ['prohibited']`
    - `parent_goal_id`: `['nullable', 'uuid', TenantScopedRules::exists('hr_goals')]`
    - `title`: `[$required, 'string', 'max:180']`
    - `description`: `['nullable', 'string', 'max:5000']`
    - `weight`: `['sometimes', 'numeric', 'gt:0', 'max:1000']`
    - `due_on`: `['nullable', 'date_format:Y-m-d']`
    - `status`: `['sometimes', Rule::in(Goal::Statuses)]`
    - `key_results`: `$creating ? ['sometimes', 'array', 'max:20'] : ['prohibited']`
    - `key_results.*.metric`: `['required', 'string', 'max:180']`
    - `key_results.*.unit`: `['nullable', 'string', 'max:30']`
    - `key_results.*.start_value`: `['nullable', 'numeric', 'between:-99999999999999,99999999999999']`
    - `key_results.*.target_value`: `['required', 'numeric', 'between:-99999999999999,99999999999999']`
    - `key_results.*.current_value`: `['nullable', 'numeric', 'between:-99999999999999,99999999999999']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\HumanResources\Http\Resources\HrRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'keyResults'`
- **Service / Action Calls**: `$this->goals->updateGoal()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/hr/goals/{id}`

- **Route Name**: `api.v1.hr.goals.destroy`
- **Action**: `Modules\HumanResources\Http\Controllers\GoalsController@destroyGoal`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->goals->deleteGoal()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/goals/{id}/check-ins`

- **Route Name**: `api.v1.hr.goals.check-ins.index`
- **Action**: `Modules\HumanResources\Http\Controllers\GoalsController@checkIns`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\HumanResources\Http\Resources\HrRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/goals/{id}/check-ins`

- **Route Name**: `api.v1.hr.goals.check-ins.store`
- **Action**: `Modules\HumanResources\Http\Controllers\GoalsController@storeCheckIn`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\StoreGoalCheckInRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `key_result_id`: `['nullable', 'uuid', TenantScopedRules::exists('hr_goal_key_results')]`
    - `value`: `['required_with:key_result_id', 'nullable', 'numeric', 'between:-99999999999999,99999999999999']`
    - `progress`: `['required_without:key_result_id', 'nullable', 'numeric', 'between:0,100']`
    - `comment`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\HumanResources\Http\Resources\HrRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->goals->checkIn()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/goals/{id}/key-results`

- **Route Name**: `api.v1.hr.goals.key-results.store`
- **Action**: `Modules\HumanResources\Http\Controllers\GoalsController@storeKeyResult`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\SaveGoalKeyResultRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `metric`: `[$required, 'string', 'max:180']`
    - `unit`: `['nullable', 'string', 'max:30']`
    - `start_value`: `['nullable', 'numeric', 'between:-99999999999999,99999999999999']`
    - `target_value`: `[$required, 'numeric', 'between:-99999999999999,99999999999999']`
    - `current_value`: `['nullable', 'numeric', 'between:-99999999999999,99999999999999']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\HumanResources\Http\Resources\HrRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->goals->addKeyResult()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/hcm-dashboard`

- **Route Name**: `api.v1.hr.hcm-dashboard.show`
- **Action**: `Modules\HumanResources\Http\Controllers\HcmDashboardController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\HcmDashboardRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `days`: `['sometimes', 'integer', 'between:1,365']`
    - `year`: `['required_with:month', 'nullable', 'integer', 'between:2000,2100']`
    - `month`: `['required_with:year', 'nullable', 'integer', 'between:1,12']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\HumanResources\Http\Resources\HcmDashboardResource`
  - `__raw__`: `$this->resource`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->dashboard->build()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/job-applications`

- **Route Name**: `api.v1.hr.job-applications.index`
- **Action**: `Modules\HumanResources\Http\Controllers\RecruitingController@applications`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `job_posting_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\HumanResources\Http\Resources\HrRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'stage'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/job-applications`

- **Route Name**: `api.v1.hr.job-applications.store`
- **Action**: `Modules\HumanResources\Http\Controllers\RecruitingController@storeApplication`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\StoreJobApplicationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `job_posting_id`: `['required', 'uuid', TenantScopedRules::exists('hr_job_postings')]`
    - `first_name`: `['required', 'string', 'max:100']`
    - `last_name`: `['required', 'string', 'max:100']`
    - `email`: `['required', 'email', 'max:180']`
    - `phone`: `['nullable', 'string', 'max:50']`
    - `cover_note`: `['nullable', 'string', 'max:20000']`
    - `source`: `['nullable', 'string', 'max:60']`
    - `consent_until`: `['nullable', 'date_format:Y-m-d', 'after:today']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\HumanResources\Http\Resources\HrRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->recruiting->apply()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/job-applications/{id}`

- **Route Name**: `api.v1.hr.job-applications.show`
- **Action**: `Modules\HumanResources\Http\Controllers\RecruitingController@showApplication`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\HumanResources\Http\Resources\HrRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/hr/job-applications/{id}`

- **Route Name**: `api.v1.hr.job-applications.erase`
- **Action**: `Modules\HumanResources\Http\Controllers\RecruitingController@erase`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 204, 401, 403, 404)
- **Inline Response**: `response()->json(null, 204)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->recruiting->erase()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/job-applications/{id}/consent`

- **Route Name**: `api.v1.hr.job-applications.consent`
- **Action**: `Modules\HumanResources\Http\Controllers\RecruitingController@recordConsent`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\RecordConsentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `consent_until`: `['required', 'date_format:Y-m-d', 'after:today']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\HumanResources\Http\Resources\HrRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->recruiting->recordConsent()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/job-applications/{id}/hire`

- **Route Name**: `api.v1.hr.job-applications.hire`
- **Action**: `Modules\HumanResources\Http\Controllers\RecruitingController@hire`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\HireCandidateRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `base_annual_salary`: `['required', 'numeric', 'min:0']`
    - `hire_date`: `['required', 'date_format:Y-m-d']`
    - `work_email`: `['nullable', 'email', 'max:180']`
    - `department_id`: `['nullable', 'uuid', TenantScopedRules::exists('hr_departments')]`
    - `position_id`: `['nullable', 'uuid', TenantScopedRules::exists('hr_positions')]`
    - `employment_type`: `['nullable', 'string', 'max:40']`
    - `contract_type`: `['nullable', 'string', 'max:40']`
    - `weekly_hours`: `['nullable', 'numeric', 'between:1,60']`
    - `probation_months`: `['nullable', 'integer', 'between:0,12']`
    - `onboarding_template_id`: `['nullable', 'uuid', TenantScopedRules::exists('hr_onboarding_templates')]`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => ['employee_id' => $employee->id, 'employee_number' => $employee->employee_number]], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'posting'`
- **Service / Action Calls**: `$this->recruiting->hire()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/job-applications/{id}/move`

- **Route Name**: `api.v1.hr.job-applications.move`
- **Action**: `Modules\HumanResources\Http\Controllers\RecruitingController@moveApplication`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\MoveApplicationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `pipeline_stage_id`: `['required', 'uuid', Rule::exists('hr_pipeline_stages', 'id')->where(static fn($query) => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\HumanResources\Http\Resources\HrRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->recruiting->moveToStage()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/job-applications/{id}/notes`

- **Route Name**: `api.v1.hr.job-applications.notes.store`
- **Action**: `Modules\HumanResources\Http\Controllers\RecruitingController@storeNote`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\StoreInterviewNoteRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `interviewed_at`: `['nullable', 'date']`
    - `rating`: `['nullable', 'integer', 'between:1,5']`
    - `note`: `['required', 'string', 'max:20000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\HumanResources\Http\Resources\HrRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/job-applications/{id}/reject`

- **Route Name**: `api.v1.hr.job-applications.reject`
- **Action**: `Modules\HumanResources\Http\Controllers\RecruitingController@reject`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\HumanResources\Http\Resources\HrRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->recruiting->reject()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/job-postings`

- **Route Name**: `api.v1.hr.job-postings.index`
- **Action**: `Modules\HumanResources\Http\Controllers\RecruitingController@postings`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\HumanResources\Http\Resources\HrRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/job-postings`

- **Route Name**: `api.v1.hr.job-postings.store`
- **Action**: `Modules\HumanResources\Http\Controllers\RecruitingController@storePosting`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\SaveJobPostingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `title`: `['required', 'string', 'max:180']`
    - `description`: `['nullable', 'string', 'max:20000']`
    - `department_id`: `['nullable', 'uuid', TenantScopedRules::exists('hr_departments')]`
    - `position_id`: `['nullable', 'uuid', TenantScopedRules::exists('hr_positions')]`
    - `location`: `['nullable', 'string', 'max:120']`
    - `employment_type`: `['sometimes', 'string', 'max:40']`
    - `status`: `['sometimes', Rule::in([JobPosting::StatusDraft, JobPosting::StatusOpen])]`
    - `opens_on`: `['nullable', 'date_format:Y-m-d']`
    - `closes_on`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:opens_on']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\HumanResources\Http\Resources\HrRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/job-postings/{id}/close`

- **Route Name**: `api.v1.hr.job-postings.close`
- **Action**: `Modules\HumanResources\Http\Controllers\RecruitingController@closePosting`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\HumanResources\Http\Resources\HrRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->recruiting->closePosting()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/leave-accrual-policies`

- **Route Name**: `api.v1.hr.leave-accrual-policies.index`
- **Action**: `Modules\HumanResources\Http\Controllers\LeaveManagementController@policies`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Illuminate\Http\Resources\Json\JsonResource`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/leave-accrual-policies`

- **Route Name**: `api.v1.hr.leave-accrual-policies.store`
- **Action**: `Modules\HumanResources\Http\Controllers\LeaveManagementController@storePolicy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\SaveLeaveAccrualPolicyRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `leave_type_id`: `[$required, 'uuid', TenantScopedRules::exists('hr_leave_types')]`
    - `code`: `[$required, 'string', 'max:40', $unique]`
    - `name`: `[$required, 'string', 'max:150']`
    - `employment_type`: `['sometimes', 'nullable', Rule::in(['full_time', 'part_time', 'contractor', 'apprentice', 'seasonal'])]`
    - `annual_entitlement_hours`: `[$required, 'decimal:0,2', 'min:0', 'max:9999']`
    - `accrual_frequency`: `['sometimes', Rule::in(['monthly', 'yearly'])]`
    - `prorate_by_fte`: `['sometimes', 'boolean']`
    - `max_balance_hours`: `['sometimes', 'nullable', 'decimal:0,2', 'min:0', 'max:9999']`
    - `max_carryover_hours`: `['sometimes', 'nullable', 'decimal:0,2', 'min:0', 'max:9999']`
    - `valid_from`: `[$required, 'date_format:Y-m-d']`
    - `valid_to`: `['sometimes', 'nullable', 'date_format:Y-m-d', 'after_or_equal:valid_from']`
    - `is_active`: `['sometimes', 'boolean']`
    - `source_reference`: `['sometimes', 'nullable', 'string', 'max:500']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => LeaveAccrualPolicy::query()->create($request->validated())], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/hr/leave-accrual-policies/{id}`

- **Route Name**: `api.v1.hr.leave-accrual-policies.update`
- **Action**: `Modules\HumanResources\Http\Controllers\LeaveManagementController@updatePolicy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\SaveLeaveAccrualPolicyRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `leave_type_id`: `[$required, 'uuid', TenantScopedRules::exists('hr_leave_types')]`
    - `code`: `[$required, 'string', 'max:40', $unique]`
    - `name`: `[$required, 'string', 'max:150']`
    - `employment_type`: `['sometimes', 'nullable', Rule::in(['full_time', 'part_time', 'contractor', 'apprentice', 'seasonal'])]`
    - `annual_entitlement_hours`: `[$required, 'decimal:0,2', 'min:0', 'max:9999']`
    - `accrual_frequency`: `['sometimes', Rule::in(['monthly', 'yearly'])]`
    - `prorate_by_fte`: `['sometimes', 'boolean']`
    - `max_balance_hours`: `['sometimes', 'nullable', 'decimal:0,2', 'min:0', 'max:9999']`
    - `max_carryover_hours`: `['sometimes', 'nullable', 'decimal:0,2', 'min:0', 'max:9999']`
    - `valid_from`: `[$required, 'date_format:Y-m-d']`
    - `valid_to`: `['sometimes', 'nullable', 'date_format:Y-m-d', 'after_or_equal:valid_from']`
    - `is_active`: `['sometimes', 'boolean']`
    - `source_reference`: `['sometimes', 'nullable', 'string', 'max:500']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $policy])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/hr/leave-accrual-policies/{id}`

- **Route Name**: `api.v1.hr.leave-accrual-policies.destroy`
- **Action**: `Modules\HumanResources\Http\Controllers\LeaveManagementController@destroyPolicy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/leave-balances`

- **Route Name**: `api.v1.hr.leave-balances.index`
- **Action**: `Modules\HumanResources\Http\Controllers\LeaveAndTimeController@leaveBalances`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `employee_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\HumanResources\Http\Resources\LeaveBalanceResource`
  - `id`: `$this->id`
  - `employee_id`: `$this->employee_id`
  - `employee_name`: `$this->whenLoaded('employee', fn() => $this->employee?->full_name)`
  - `leave_type_id`: `$this->leave_type_id`
  - `fiscal_year`: `(int) $this->fiscal_year`
  - `entitlement_hours`: `(float) $this->entitlement_hours`
  - `carryover_hours`: `(float) $this->carryover_hours`
  - `accrued_hours`: `(float) $this->accrued_hours`
  - `used_hours`: `(float) $this->used_hours`
  - `pending_hours`: `(float) $this->pending_hours`
  - `available_hours`: `(float) $this->available_hours`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'employee:id,full_name'`
- **Service / Action Calls**: `$this->tenantContext->getTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->has('employee_id'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/leave-balances/accrue`

- **Route Name**: `api.v1.hr.leave-balances.accrue`
- **Action**: `Modules\HumanResources\Http\Controllers\LeaveAndTimeController@runAccruals`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `fiscal_year` (default: `(int`)
  - `month`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => ['balances_accrued' => $processed]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`, `$this->leaveAndTimeService->runMonthlyAccruals()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/leave-calendar`

- **Route Name**: `api.v1.hr.leave-calendar`
- **Action**: `Modules\HumanResources\Http\Controllers\LeaveManagementController@calendar`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\HrPeriodRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `from`: `['required', 'date_format:Y-m-d']`
    - `to`: `['required', 'date_format:Y-m-d', 'after_or_equal:from', 'before_or_equal:' . date('Y-m-d', strtotime((string) $this->input('from', 'today') . ' +366 days'))]`
    - `department_id`: `['sometimes', 'nullable', 'uuid', TenantScopedRules::exists('hr_departments')]`
    - `employee_id`: `['sometimes', 'nullable', 'uuid', TenantScopedRules::exists('hr_employees')]`
    - `user_id`: `['sometimes', 'nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $requests->map(static fn(LeaveRequest $leave): array => ['id' => $leave->id, 'employee_id' => $leave->employee_id, 'employee_name' => $leave->employee?->full_name, 'department_id' => $leave->employee?->department_id, 'leave_type_code' => $leave->leaveType?->code, 'leave_type_name' => $leave->leaveType?->name, 'start_date' => $leave->start_date->format('Y-m-d'), 'end_date' => $leave->end_date->format('Y-m-d'), 'total_hours' => (string) $leave->total_hours, 'status' => $leave->status])->values()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['employee:id,full_name,department_id', 'leaveType:id,code,name,category']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/leave-requests`

- **Route Name**: `api.v1.hr.leave-requests.index`
- **Action**: `Modules\HumanResources\Http\Controllers\LeaveAndTimeController@leaveRequests`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\HumanResources\Http\Resources\LeaveRequestResource`
  - `id`: `$this->id`
  - `request_number`: `$this->request_number`
  - `employee_id`: `$this->employee_id`
  - `leave_type_id`: `$this->leave_type_id`
  - `start_date`: `$this->start_date->format('Y-m-d')`
  - `end_date`: `$this->end_date->format('Y-m-d')`
  - `total_hours`: `(float) $this->total_hours`
  - `total_days`: `(float) $this->total_days`
  - `status`: `$this->status`
  - `is_locked`: `(bool) $this->is_locked`
  - `employee_name`: `$this->whenLoaded('employee', fn() => $this->employee?->full_name)`
  - `leave_type_name`: `$this->whenLoaded('leaveType', fn() => $this->leaveType?->name)`
  - `reason`: `$this->reason`
  - `approved_at`: `$this->approved_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['employee:id,full_name', 'leaveType:id,name']`
- **Service / Action Calls**: `$this->tenantContext->getTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/leave-requests`

- **Route Name**: `api.v1.hr.leave-requests.store`
- **Action**: `Modules\HumanResources\Http\Controllers\LeaveAndTimeController@submitLeave`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `employee_id`
  - `leave_type_id`
  - `start_date`
  - `end_date`
  - `total_hours`
  - `reason`
  - `medical_certificate_ref`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\SubmitLeaveRequestFormRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `employee_id`: `['required', 'uuid', TenantScopedRules::exists('hr_employees')]`
    - `leave_type_id`: `['required', 'uuid', TenantScopedRules::exists('hr_leave_types')]`
    - `start_date`: `['required', 'date_format:Y-m-d']`
    - `end_date`: `['required', 'date_format:Y-m-d', 'after_or_equal:start_date']`
    - `total_hours`: `['required', 'decimal:0,2', 'min:0.5', 'max:2000']`
    - `reason`: `['nullable', 'string', 'max:1000']`
    - `medical_certificate_ref`: `['nullable', 'string', 'max:120']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\HumanResources\Http\Resources\LeaveRequestResource`
  - `id`: `$this->id`
  - `request_number`: `$this->request_number`
  - `employee_id`: `$this->employee_id`
  - `leave_type_id`: `$this->leave_type_id`
  - `start_date`: `$this->start_date->format('Y-m-d')`
  - `end_date`: `$this->end_date->format('Y-m-d')`
  - `total_hours`: `(float) $this->total_hours`
  - `total_days`: `(float) $this->total_days`
  - `status`: `$this->status`
  - `is_locked`: `(bool) $this->is_locked`
  - `employee_name`: `$this->whenLoaded('employee', fn() => $this->employee?->full_name)`
  - `leave_type_name`: `$this->whenLoaded('leaveType', fn() => $this->leaveType?->name)`
  - `reason`: `$this->reason`
  - `approved_at`: `$this->approved_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`, `$this->leaveAndTimeService->submitLeaveRequest()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (InvalidArgumentException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/leave-requests/{id}/approve`

- **Route Name**: `api.v1.hr.leave-requests.approve`
- **Action**: `Modules\HumanResources\Http\Controllers\LeaveAndTimeController@approveLeave`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\HumanResources\Http\Resources\LeaveRequestResource`
  - `id`: `$this->id`
  - `request_number`: `$this->request_number`
  - `employee_id`: `$this->employee_id`
  - `leave_type_id`: `$this->leave_type_id`
  - `start_date`: `$this->start_date->format('Y-m-d')`
  - `end_date`: `$this->end_date->format('Y-m-d')`
  - `total_hours`: `(float) $this->total_hours`
  - `total_days`: `(float) $this->total_days`
  - `status`: `$this->status`
  - `is_locked`: `(bool) $this->is_locked`
  - `employee_name`: `$this->whenLoaded('employee', fn() => $this->employee?->full_name)`
  - `leave_type_name`: `$this->whenLoaded('leaveType', fn() => $this->leaveType?->name)`
  - `reason`: `$this->reason`
  - `approved_at`: `$this->approved_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`, `$this->leaveAndTimeService->approveLeaveRequest()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/leave-requests/{id}/cancel`

- **Route Name**: `api.v1.hr.leave-requests.cancel`
- **Action**: `Modules\HumanResources\Http\Controllers\LeaveManagementController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\ReasonRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['required', 'string', 'min:3', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\HumanResources\Http\Resources\LeaveRequestResource`
  - `id`: `$this->id`
  - `request_number`: `$this->request_number`
  - `employee_id`: `$this->employee_id`
  - `leave_type_id`: `$this->leave_type_id`
  - `start_date`: `$this->start_date->format('Y-m-d')`
  - `end_date`: `$this->end_date->format('Y-m-d')`
  - `total_hours`: `(float) $this->total_hours`
  - `total_days`: `(float) $this->total_days`
  - `status`: `$this->status`
  - `is_locked`: `(bool) $this->is_locked`
  - `employee_name`: `$this->whenLoaded('employee', fn() => $this->employee?->full_name)`
  - `leave_type_name`: `$this->whenLoaded('leaveType', fn() => $this->leaveType?->name)`
  - `reason`: `$this->reason`
  - `approved_at`: `$this->approved_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->leave->cancelLeaveRequest()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/leave-requests/{id}/reject`

- **Route Name**: `api.v1.hr.leave-requests.reject`
- **Action**: `Modules\HumanResources\Http\Controllers\LeaveAndTimeController@rejectLeave`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `reason` (default: `'Rejected by manager'`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\HumanResources\Http\Resources\LeaveRequestResource`
  - `id`: `$this->id`
  - `request_number`: `$this->request_number`
  - `employee_id`: `$this->employee_id`
  - `leave_type_id`: `$this->leave_type_id`
  - `start_date`: `$this->start_date->format('Y-m-d')`
  - `end_date`: `$this->end_date->format('Y-m-d')`
  - `total_hours`: `(float) $this->total_hours`
  - `total_days`: `(float) $this->total_days`
  - `status`: `$this->status`
  - `is_locked`: `(bool) $this->is_locked`
  - `employee_name`: `$this->whenLoaded('employee', fn() => $this->employee?->full_name)`
  - `leave_type_name`: `$this->whenLoaded('leaveType', fn() => $this->leaveType?->name)`
  - `reason`: `$this->reason`
  - `approved_at`: `$this->approved_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`, `$this->leaveAndTimeService->rejectLeaveRequest()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/leave-types`

- **Route Name**: `api.v1.hr.leave-types.index`
- **Action**: `Modules\HumanResources\Http\Controllers\LeaveAndTimeController@leaveTypes`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Illuminate\Http\Resources\Json\JsonResource`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/leave-types`

- **Route Name**: `api.v1.hr.leave-types.store`
- **Action**: `Modules\HumanResources\Http\Controllers\LeaveManagementController@storeType`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\SaveLeaveTypeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$required, 'string', 'max:60', $unique]`
    - `name`: `[$required, 'string', 'max:150']`
    - `category`: `[$required, Rule::in(['vacation', 'sick', 'maternity', 'paternity', 'parental', 'unpaid', 'rol', 'study', 'bereavement', 'military', 'accident', 'other'])]`
    - `is_paid`: `['sometimes', 'boolean']`
    - `requires_approval`: `['sometimes', 'boolean']`
    - `requires_attachment`: `['sometimes', 'boolean']`
    - `annual_entitlement_hours`: `[$required, 'decimal:0,2', 'min:0', 'max:9999']`
    - `accrual_frequency`: `['sometimes', Rule::in(['monthly', 'yearly', 'none'])]`
    - `max_carryover_hours`: `['sometimes', 'decimal:0,2', 'min:0', 'max:9999']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => LeaveType::query()->create($request->validated())], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/hr/leave-types/{id}`

- **Route Name**: `api.v1.hr.leave-types.update`
- **Action**: `Modules\HumanResources\Http\Controllers\LeaveManagementController@updateType`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\SaveLeaveTypeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$required, 'string', 'max:60', $unique]`
    - `name`: `[$required, 'string', 'max:150']`
    - `category`: `[$required, Rule::in(['vacation', 'sick', 'maternity', 'paternity', 'parental', 'unpaid', 'rol', 'study', 'bereavement', 'military', 'accident', 'other'])]`
    - `is_paid`: `['sometimes', 'boolean']`
    - `requires_approval`: `['sometimes', 'boolean']`
    - `requires_attachment`: `['sometimes', 'boolean']`
    - `annual_entitlement_hours`: `[$required, 'decimal:0,2', 'min:0', 'max:9999']`
    - `accrual_frequency`: `['sometimes', Rule::in(['monthly', 'yearly', 'none'])]`
    - `max_carryover_hours`: `['sometimes', 'decimal:0,2', 'min:0', 'max:9999']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $type])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/me`

- **Route Name**: `api.v1.hr.me.profile`
- **Action**: `Modules\HumanResources\Http\Controllers\EmployeeSelfServiceController@profile`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => ['id' => $employee->id, 'employee_number' => $employee->employee_number, 'full_name' => $employee->full_name, 'work_email' => $employee->work_email, 'department_id' => $employee->department_id, 'position_id' => $employee->position_id, 'manager_id' => $employee->manager_id, 'employment_status' => $employee->employment_status, 'employment_type' => $employee->employment_type, 'hire_date' => $employee->hire_date?->format('Y-m-d'), 'fte_ratio' => (string) $employee->fte_ratio]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/me/clock`

- **Route Name**: `api.v1.hr.me.clock`
- **Action**: `Modules\HumanResources\Http\Controllers\EmployeeSelfServiceController@clock`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\StoreTimeEventRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `employee_id`: `['nullable', 'uuid']`
    - `event_type`: `['required', Rule::enum(TimeEventType::class)]`
    - `source`: `['nullable', Rule::enum(TimeRecordSource::class)]`
    - `occurred_at`: `['bail', 'nullable', 'date', CorrectTimeEventRequest::notInTheFuture()]`
    - `note`: `['nullable', 'string', 'max:1000']`
    - `work_location`: `['nullable', Rule::enum(WorkLocation::class)]`
    - `work_location_note`: `['nullable', 'string', 'max:255']`
    - `gps_lat`: `['nullable', 'numeric', 'between:-90,90']`
    - `gps_lng`: `['nullable', 'numeric', 'between:-180,180']`
    - `gps_accuracy_meters`: `['nullable', 'numeric', 'min:0']`
    - `reason`: `[Rule::requiredIf(fn(): bool => $this->filled('occurred_at') || $this->filled('employee_id') && $this->input('employee_id') !== (string) $this->user()?->id), 'nullable', 'string', 'min:3', 'max:1000']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\HumanResources\Http\Resources\TimeClockEventResource`
  - `id`: `$this->id`
  - `employee_id`: `$this->user_id`
  - `occurred_at`: `SwissWorkingTimeRules::toLocal($this->occurred_at)->toIso8601String()`
  - `event_type`: `$this->event_type->value`
  - `source`: `$this->source->value`
  - `note`: `$this->note`
  - `work_location`: `$this->work_location?->value`
  - `work_location_note`: `$this->work_location_note`
  - `created_by`: `$this->created_by`
  - `deleted_at`: `$this->deleted_at?->toIso8601String()`
  - `deleted_by`: `$this->deleted_by`
  - `deletion_reason`: `$this->deletion_reason`
  - `source_device`: `$this->source_device`
  - `amended_from_id`: `$this->amended_from_id`
  - `has_gps`: `$this->gps_lat !== null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->timeRecords->clock()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled('gps_lat') && $request->filled('gps_lng'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/me/clock-settings`

- **Route Name**: `api.v1.hr.me.clock-settings`
- **Action**: `Modules\HumanResources\Http\Controllers\EmployeeSelfServiceController@clockSettings`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => ['geolocation_enabled' => (bool) $profile?->geolocation_enabled, 'privacy_notice_acknowledged' => $profile?->privacy_notice_acknowledged_at !== null]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/me/documents`

- **Route Name**: `api.v1.hr.me.documents.index`
- **Action**: `Modules\HumanResources\Http\Controllers\EmployeeSelfServiceController@documents`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\HumanResources\Http\Resources\EmployeeDocumentResource`
  - `id`: `$document->id`
  - `employee_id`: `$document->employee_id`
  - `document_type`: `$document->document_type`
  - `title`: `$document->title`
  - `original_name`: `$document->original_name`
  - `mime_type`: `$document->mime_type`
  - `size_bytes`: `$document->size_bytes`
  - `issue_date`: `$document->issue_date?->format('Y-m-d')`
  - `expiry_date`: `$document->expiry_date?->format('Y-m-d')`
  - `retention_until`: `$document->retention_until?->format('Y-m-d')`
  - `contains_health_data`: `(bool) $document->contains_health_data`
  - `is_confidential`: `(bool) $document->is_confidential`
  - `visible_to_employee`: `(bool) $document->visible_to_employee`
  - `status`: `$document->status`
  - `version`: `$document->version`
  - `version_group_id`: `$document->version_group_id ?? $document->id`
  - `supersedes_id`: `$document->supersedes_id`
  - `is_current`: `(bool) $document->is_current`
  - `checksum_sha256`: `$document->checksum_sha256`
  - `uploaded_by`: `$document->uploaded_by`
  - `created_at`: `$document->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/me/documents/{id}/download`

- **Route Name**: `api.v1.hr.me.documents.download`
- **Action**: `Modules\HumanResources\Http\Controllers\EmployeeSelfServiceController@downloadDocument`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `inline`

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

### `GET|HEAD /api/v1/hr/me/leave-balances`

- **Route Name**: `api.v1.hr.me.leave-balances`
- **Action**: `Modules\HumanResources\Http\Controllers\EmployeeSelfServiceController@leaveBalances`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `year`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\HumanResources\Http\Resources\LeaveBalanceResource`
  - `id`: `$this->id`
  - `employee_id`: `$this->employee_id`
  - `employee_name`: `$this->whenLoaded('employee', fn() => $this->employee?->full_name)`
  - `leave_type_id`: `$this->leave_type_id`
  - `fiscal_year`: `(int) $this->fiscal_year`
  - `entitlement_hours`: `(float) $this->entitlement_hours`
  - `carryover_hours`: `(float) $this->carryover_hours`
  - `accrued_hours`: `(float) $this->accrued_hours`
  - `used_hours`: `(float) $this->used_hours`
  - `pending_hours`: `(float) $this->pending_hours`
  - `available_hours`: `(float) $this->available_hours`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/me/leave-requests`

- **Route Name**: `api.v1.hr.me.leave-requests.index`
- **Action**: `Modules\HumanResources\Http\Controllers\EmployeeSelfServiceController@leaveRequests`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\HumanResources\Http\Resources\LeaveRequestResource`
  - `id`: `$this->id`
  - `request_number`: `$this->request_number`
  - `employee_id`: `$this->employee_id`
  - `leave_type_id`: `$this->leave_type_id`
  - `start_date`: `$this->start_date->format('Y-m-d')`
  - `end_date`: `$this->end_date->format('Y-m-d')`
  - `total_hours`: `(float) $this->total_hours`
  - `total_days`: `(float) $this->total_days`
  - `status`: `$this->status`
  - `is_locked`: `(bool) $this->is_locked`
  - `employee_name`: `$this->whenLoaded('employee', fn() => $this->employee?->full_name)`
  - `leave_type_name`: `$this->whenLoaded('leaveType', fn() => $this->leaveType?->name)`
  - `reason`: `$this->reason`
  - `approved_at`: `$this->approved_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/me/leave-requests`

- **Route Name**: `api.v1.hr.me.leave-requests.store`
- **Action**: `Modules\HumanResources\Http\Controllers\EmployeeSelfServiceController@submitLeave`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\SubmitOwnLeaveRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `leave_type_id`: `['required', 'uuid', TenantScopedRules::exists('hr_leave_types')]`
    - `start_date`: `['required', 'date_format:Y-m-d']`
    - `end_date`: `['required', 'date_format:Y-m-d', 'after_or_equal:start_date']`
    - `total_hours`: `['required', 'decimal:0,2', 'min:0.5', 'max:2000']`
    - `reason`: `['nullable', 'string', 'max:1000']`
    - `medical_certificate_ref`: `['nullable', 'string', 'max:120']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\HumanResources\Http\Resources\LeaveRequestResource`
  - `id`: `$this->id`
  - `request_number`: `$this->request_number`
  - `employee_id`: `$this->employee_id`
  - `leave_type_id`: `$this->leave_type_id`
  - `start_date`: `$this->start_date->format('Y-m-d')`
  - `end_date`: `$this->end_date->format('Y-m-d')`
  - `total_hours`: `(float) $this->total_hours`
  - `total_days`: `(float) $this->total_days`
  - `status`: `$this->status`
  - `is_locked`: `(bool) $this->is_locked`
  - `employee_name`: `$this->whenLoaded('employee', fn() => $this->employee?->full_name)`
  - `leave_type_name`: `$this->whenLoaded('leaveType', fn() => $this->leaveType?->name)`
  - `reason`: `$this->reason`
  - `approved_at`: `$this->approved_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->leave->submitLeaveRequest()`, `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (InvalidArgumentException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/me/leave-requests/{id}/cancel`

- **Route Name**: `api.v1.hr.me.leave-requests.cancel`
- **Action**: `Modules\HumanResources\Http\Controllers\EmployeeSelfServiceController@cancelLeave`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\ReasonRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['required', 'string', 'min:3', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\HumanResources\Http\Resources\LeaveRequestResource`
  - `id`: `$this->id`
  - `request_number`: `$this->request_number`
  - `employee_id`: `$this->employee_id`
  - `leave_type_id`: `$this->leave_type_id`
  - `start_date`: `$this->start_date->format('Y-m-d')`
  - `end_date`: `$this->end_date->format('Y-m-d')`
  - `total_hours`: `(float) $this->total_hours`
  - `total_days`: `(float) $this->total_days`
  - `status`: `$this->status`
  - `is_locked`: `(bool) $this->is_locked`
  - `employee_name`: `$this->whenLoaded('employee', fn() => $this->employee?->full_name)`
  - `leave_type_name`: `$this->whenLoaded('leaveType', fn() => $this->leaveType?->name)`
  - `reason`: `$this->reason`
  - `approved_at`: `$this->approved_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->leave->cancelLeaveRequest()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/me/leave-types`

- **Route Name**: `api.v1.hr.me.leave-types`
- **Action**: `Modules\HumanResources\Http\Controllers\EmployeeSelfServiceController@leaveTypes`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\HumanResources\Http\Resources\LeaveTypeSelfServiceResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `category`: `$this->category`
  - `is_paid`: `(bool) $this->is_paid`
  - `requires_approval`: `(bool) $this->requires_approval`
  - `requires_attachment`: `(bool) $this->requires_attachment`
  - `is_active`: `(bool) $this->is_active`
  - `translations`: `$this->translations`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/me/time/events`

- **Route Name**: `api.v1.hr.me.time.events`
- **Action**: `Modules\HumanResources\Http\Controllers\EmployeeSelfServiceController@timeEvents`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `from`
  - `to`
  - `per_page` (default: `50`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\HumanResources\Http\Resources\TimeClockEventResource`
  - `id`: `$this->id`
  - `employee_id`: `$this->user_id`
  - `occurred_at`: `SwissWorkingTimeRules::toLocal($this->occurred_at)->toIso8601String()`
  - `event_type`: `$this->event_type->value`
  - `source`: `$this->source->value`
  - `note`: `$this->note`
  - `work_location`: `$this->work_location?->value`
  - `work_location_note`: `$this->work_location_note`
  - `created_by`: `$this->created_by`
  - `deleted_at`: `$this->deleted_at?->toIso8601String()`
  - `deleted_by`: `$this->deleted_by`
  - `deletion_reason`: `$this->deletion_reason`
  - `source_device`: `$this->source_device`
  - `amended_from_id`: `$this->amended_from_id`
  - `has_gps`: `$this->gps_lat !== null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/me/training`

- **Route Name**: `api.v1.hr.me.training`
- **Action**: `Modules\HumanResources\Http\Controllers\EmployeeSelfServiceController@training`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => ['training_records' => TrainingRecord::query()->where('employee_id', $employee->id)->with('course:id,course_code,title,category,validity_months')->orderByDesc('assigned_date')->get()->map(static fn(TrainingRecord $record): array => ['id' => $record->id, 'course_code' => $record->course?->course_code, 'course_title' => $record->course?->title, 'category' => $record->course?->category, 'status' => $record->status, 'assigned_date' => $record->assigned_date?->format('Y-m-d'), 'scheduled_date' => $record->scheduled_date?->format('Y-m-d')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'course:id,course_code,title,category,validity_months'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/offboarding-checklists`

- **Route Name**: `api.v1.hr.offboarding-checklists.index`
- **Action**: `Modules\HumanResources\Http\Controllers\OffboardingController@checklists`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `employee_id`
  - `status`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\HumanResources\Http\Resources\HrRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['tasks', 'employee:id,employee_number,full_name,department_id,termination_date']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/offboarding-checklists`

- **Route Name**: `api.v1.hr.offboarding-checklists.store`
- **Action**: `Modules\HumanResources\Http\Controllers\OffboardingController@startChecklist`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\StartOffboardingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `employee_id`: `['required', 'uuid', TenantScopedRules::exists('hr_employees')]`
    - `template_id`: `['nullable', 'uuid', TenantScopedRules::exists('hr_onboarding_templates')]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\HumanResources\Http\Resources\HrRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['tasks', 'employee:id,employee_number,full_name,department_id,termination_date']`
- **Service / Action Calls**: `$this->offboarding->startOffboarding()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/offboarding-checklists/{id}`

- **Route Name**: `api.v1.hr.offboarding-checklists.show`
- **Action**: `Modules\HumanResources\Http\Controllers\OffboardingController@showChecklist`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\HumanResources\Http\Resources\HrRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['tasks', 'employee:id,employee_number,full_name,department_id,termination_date']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/offboarding-tasks/{id}/complete`

- **Route Name**: `api.v1.hr.offboarding-tasks.complete`
- **Action**: `Modules\HumanResources\Http\Controllers\OffboardingController@completeTask`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\HumanResources\Http\Resources\HrRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->offboarding->completeTask()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/offboarding-templates`

- **Route Name**: `api.v1.hr.offboarding-templates.index`
- **Action**: `Modules\HumanResources\Http\Controllers\OffboardingController@templates`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\HumanResources\Http\Resources\HrRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/offboarding-templates`

- **Route Name**: `api.v1.hr.offboarding-templates.store`
- **Action**: `Modules\HumanResources\Http\Controllers\OffboardingController@storeTemplate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\SaveOffboardingTemplateRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `[$required, 'string', 'max:120', $creating ? $unique : $unique->ignore((string) $this->route('id'))]`
    - `tasks`: `[$required, 'array', 'min:1', 'max:200']`
    - `tasks.*.title`: `['required', 'string', 'max:180']`
    - `tasks.*.code`: `['nullable', Rule::in(OffboardingService::TaskCodes)]`
    - `tasks.*.due_after_days`: `['nullable', 'integer', 'between:-90,365']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\HumanResources\Http\Resources\HrRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/hr/offboarding-templates/{id}`

- **Route Name**: `api.v1.hr.offboarding-templates.update`
- **Action**: `Modules\HumanResources\Http\Controllers\OffboardingController@updateTemplate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\SaveOffboardingTemplateRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `[$required, 'string', 'max:120', $creating ? $unique : $unique->ignore((string) $this->route('id'))]`
    - `tasks`: `[$required, 'array', 'min:1', 'max:200']`
    - `tasks.*.title`: `['required', 'string', 'max:180']`
    - `tasks.*.code`: `['nullable', Rule::in(OffboardingService::TaskCodes)]`
    - `tasks.*.due_after_days`: `['nullable', 'integer', 'between:-90,365']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\HumanResources\Http\Resources\HrRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/hr/offboarding-templates/{id}`

- **Route Name**: `api.v1.hr.offboarding-templates.destroy`
- **Action**: `Modules\HumanResources\Http\Controllers\OffboardingController@destroyTemplate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/onboarding-checklists`

- **Route Name**: `api.v1.hr.onboarding-checklists.index`
- **Action**: `Modules\HumanResources\Http\Controllers\RecruitingController@checklists`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `employee_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\HumanResources\Http\Resources\HrRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'tasks'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/onboarding-tasks/{id}/complete`

- **Route Name**: `api.v1.hr.onboarding-tasks.complete`
- **Action**: `Modules\HumanResources\Http\Controllers\RecruitingController@completeTask`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\HumanResources\Http\Resources\HrRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->recruiting->completeTask()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/onboarding-templates`

- **Route Name**: `api.v1.hr.onboarding-templates.store`
- **Action**: `Modules\HumanResources\Http\Controllers\RecruitingController@storeTemplate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\SaveOnboardingTemplateRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `['required', 'string', 'max:120', Rule::unique('hr_onboarding_templates', 'name')->where('tenant_id', app(TenantContext::class)->getTenantId())]`
    - `tasks`: `['required', 'array', 'min:1', 'max:200']`
    - `tasks.*.title`: `['required', 'string', 'max:180']`
    - `tasks.*.due_after_days`: `['nullable', 'integer', 'between:-90,365']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\HumanResources\Http\Resources\HrRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/org-chart`

- **Route Name**: `api.v1.hr.org-chart`
- **Action**: `Modules\HumanResources\Http\Controllers\OrganizationController@orgChart`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $this->orgService->buildOrgChart((string) $tenant->id)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`, `$this->orgService->buildOrgChart()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/overtime-rules`

- **Route Name**: `api.v1.hr.overtime-rules.index`
- **Action**: `Modules\HumanResources\Http\Controllers\WorkingTimeRulesController@rules`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Illuminate\Http\Resources\Json\JsonResource`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/overtime-rules`

- **Route Name**: `api.v1.hr.overtime-rules.store`
- **Action**: `Modules\HumanResources\Http\Controllers\WorkingTimeRulesController@storeRule`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\SaveOvertimeRuleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$required, 'string', 'max:40', $unique]`
    - `name`: `[$required, 'string', 'max:150']`
    - `basis`: `[$required, Rule::in(['daily', 'weekly'])]`
    - `threshold_minutes`: `[$required, 'integer', 'min:0', 'max:10080']`
    - `premium_percent`: `[$required, 'decimal:0,2', 'min:0', 'max:500']`
    - `wage_type_code`: `['sometimes', 'nullable', 'string', 'max:20']`
    - `priority`: `['sometimes', 'integer', 'min:0', 'max:1000']`
    - `valid_from`: `['sometimes', 'nullable', 'date_format:Y-m-d']`
    - `valid_to`: `['sometimes', 'nullable', 'date_format:Y-m-d', 'after_or_equal:valid_from']`
    - `is_active`: `['sometimes', 'boolean']`
    - `source_reference`: `['sometimes', 'nullable', 'string', 'max:500']`
    - `time_bank_eligible`: `['sometimes', 'boolean']`
    - `time_bank_credit_percent`: `['sometimes', 'decimal:0,2', 'min:0', 'max:500']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => OvertimeRule::query()->create($request->validated())], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/hr/overtime-rules/{id}`

- **Route Name**: `api.v1.hr.overtime-rules.update`
- **Action**: `Modules\HumanResources\Http\Controllers\WorkingTimeRulesController@updateRule`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\SaveOvertimeRuleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$required, 'string', 'max:40', $unique]`
    - `name`: `[$required, 'string', 'max:150']`
    - `basis`: `[$required, Rule::in(['daily', 'weekly'])]`
    - `threshold_minutes`: `[$required, 'integer', 'min:0', 'max:10080']`
    - `premium_percent`: `[$required, 'decimal:0,2', 'min:0', 'max:500']`
    - `wage_type_code`: `['sometimes', 'nullable', 'string', 'max:20']`
    - `priority`: `['sometimes', 'integer', 'min:0', 'max:1000']`
    - `valid_from`: `['sometimes', 'nullable', 'date_format:Y-m-d']`
    - `valid_to`: `['sometimes', 'nullable', 'date_format:Y-m-d', 'after_or_equal:valid_from']`
    - `is_active`: `['sometimes', 'boolean']`
    - `source_reference`: `['sometimes', 'nullable', 'string', 'max:500']`
    - `time_bank_eligible`: `['sometimes', 'boolean']`
    - `time_bank_credit_percent`: `['sometimes', 'decimal:0,2', 'min:0', 'max:500']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $rule])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/hr/overtime-rules/{id}`

- **Route Name**: `api.v1.hr.overtime-rules.destroy`
- **Action**: `Modules\HumanResources\Http\Controllers\WorkingTimeRulesController@destroyRule`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `POST /api/v1/hr/payroll-forecast`

- **Route Name**: `api.v1.hr.payroll-forecast`
- **Action**: `Modules\HumanResources\Http\Controllers\OrganizationController@payrollForecast`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `period_code` (default: `date('Y-m'`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $summary])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`, `$this->orgService->generatePeriodCostAndPayrollForecast()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/payroll-reconciliation/{year}/{month}`

- **Route Name**: `api.v1.hr.payroll-reconciliation.show`
- **Action**: `Modules\HumanResources\Http\Controllers\PayrollReconciliationController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `year`, `month`
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\PayrollReconciliationRequest`
  - `authorize()`: `return true;`
  - `prepareForValidation()`: `$this->merge(['year' => $this->route('year'), 'month' => $this->route('month')]);`
  - **Regole**:
    - `year`: `['required', 'integer', 'between:2000,2100']`
    - `month`: `['required', 'integer', 'between:1,12']`
    - `severity`: `['sometimes', 'nullable', Rule::in([AnomalyCode::Blocking, AnomalyCode::Warning])]`
    - `code`: `['sometimes', 'nullable', Rule::in(array_map(static fn(AnomalyCode $code): string => $code->value, AnomalyCode::cases()))]`
    - `employee_id`: `['sometimes', 'nullable', 'uuid']`
    - `page`: `['sometimes', 'integer', 'min:1']`
    - `per_page`: `['sometimes', 'integer', 'between:1,200']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\HumanResources\Http\Resources\PayrollReconciliationResource`
  - `year`: `$this->resource->year`
  - `month`: `$this->resource->month`
  - `from`: `$this->resource->from`
  - `to`: `$this->resource->to`
  - `closing_status`: `$this->resource->closingStatus`
  - `closing_id`: `$this->resource->closingId`
  - `summary`: `$this->resource->summary()`
  - `totals`: `$this->resource->totals`
  - `employees`: `$this->resource->employees`
  - `anomalies`: `$this->anomalyPage['items']`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->reconciliation->check()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/payroll-reconciliation/{year}/{month}/export`

- **Route Name**: `api.v1.hr.payroll-reconciliation.export`
- **Action**: `Modules\HumanResources\Http\Controllers\PayrollReconciliationController@export`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `year`, `month`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\ExportPayrollReconciliationRequest`
  - **Regole**:
    - `year`: `['required', 'integer', 'between:2000,2100']`
    - `month`: `['required', 'integer', 'between:1,12']`
    - `format`: `['required', 'string', Rule::in(ReconciliationExporter::Formats)]`
    - `jurisdiction`: `['sometimes', 'nullable', Rule::in(['CH', 'IT', 'all'])]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->reconciliation->lockedSnapshot()`, `$this->exporter->export()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/payroll-reconciliation/{year}/{month}/lock`

- **Route Name**: `api.v1.hr.payroll-reconciliation.lock`
- **Action**: `Modules\HumanResources\Http\Controllers\PayrollReconciliationController@lock`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `year`, `month`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\LockPayrollReconciliationRequest`
  - **Regole**:
    - `year`: `['required', 'integer', 'between:2000,2100']`
    - `month`: `['required', 'integer', 'between:1,12']`
    - `acknowledge_blocking_anomalies`: `['sometimes', 'boolean']`
    - `override_reason`: `['sometimes', 'nullable', 'string', 'max:1000']`
    - `transfer_to_payroll`: `['sometimes', 'boolean']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\HumanResources\Http\Resources\PayrollReconciliationLockResource`
  - `id`: `$this->id`
  - `year`: `$this->year`
  - `month`: `$this->month`
  - `status`: `$this->status`
  - `time_period_closing_id`: `$this->time_period_closing_id`
  - `locked_at`: `$this->locked_at?->toIso8601String()`
  - `locked_by`: `$this->locked_by`
  - `blocking_anomalies`: `$this->blocking_count`
  - `warning_anomalies`: `$this->warning_count`
  - `overridden`: `$this->override_reason !== null`
  - `override_reason`: `$this->override_reason`
  - `totals`: `$this->totals`
  - `employees`: `count((array) $this->employees)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->reconciliation->lock()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/performance-reviews`

- **Route Name**: `api.v1.hr.performance-reviews.index`
- **Action**: `Modules\HumanResources\Http\Controllers\TalentAndTrainingController@reviews`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\HumanResources\Http\Resources\PerformanceReviewResource`
  - `id`: `$this->id`
  - `review_number`: `$this->review_number`
  - `employee_id`: `$this->employee_id`
  - `review_period`: `$this->review_period`
  - `review_type`: `$this->review_type`
  - `overall_rating`: `(float) $this->overall_rating`
  - `goals_score`: `(float) $this->goals_score`
  - `competencies_score`: `(float) $this->competencies_score`
  - `status`: `$this->status`
  - `promotion_recommended`: `(bool) $this->promotion_recommended`
  - `successor_readiness`: `$this->successor_readiness`
  - `is_locked`: `(bool) $this->is_locked`
  - `completed_at`: `$this->completed_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/performance-reviews`

- **Route Name**: `api.v1.hr.performance-reviews.store`
- **Action**: `Modules\HumanResources\Http\Controllers\TalentAndTrainingController@submitReview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `employee_id`
  - `review_period`
  - `goals_score`
  - `competencies_score`
  - `reviewer_employee_id`
  - `review_type` (default: `'annual'`)
  - `promotion_recommended` (default: `false`)
  - `recommended_job_grade_id`
  - `recommended_salary_increase_percent` (default: `0.0`)
  - `successor_readiness`
  - `goals` (default: `[]`)
  - `competencies` (default: `[]`)
  - `strengths`
  - `improvement_areas`
  - `career_path_notes`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\SubmitPerformanceReviewRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `employee_id`: `['required', 'uuid']`
    - `review_period`: `['required', 'string', 'max:30']`
    - `goals_score`: `['required', 'numeric', 'min:1', 'max:5']`
    - `competencies_score`: `['required', 'numeric', 'min:1', 'max:5']`
    - `reviewer_employee_id`: `['nullable', 'uuid']`
    - `review_type`: `['nullable', 'string', 'in:annual,mid_year,probation,promotion_readiness']`
    - `promotion_recommended`: `['nullable', 'boolean']`
    - `recommended_job_grade_id`: `['nullable', 'uuid']`
    - `recommended_salary_increase_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `successor_readiness`: `['nullable', 'string', 'in:ready_now,ready_1_2_years,not_ready']`
    - `goals`: `['nullable', 'array']`
    - `competencies`: `['nullable', 'array']`
    - `strengths`: `['nullable', 'string']`
    - `improvement_areas`: `['nullable', 'string']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\HumanResources\Http\Resources\PerformanceReviewResource`
  - `id`: `$this->id`
  - `review_number`: `$this->review_number`
  - `employee_id`: `$this->employee_id`
  - `review_period`: `$this->review_period`
  - `review_type`: `$this->review_type`
  - `overall_rating`: `(float) $this->overall_rating`
  - `goals_score`: `(float) $this->goals_score`
  - `competencies_score`: `(float) $this->competencies_score`
  - `status`: `$this->status`
  - `promotion_recommended`: `(bool) $this->promotion_recommended`
  - `successor_readiness`: `$this->successor_readiness`
  - `is_locked`: `(bool) $this->is_locked`
  - `completed_at`: `$this->completed_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`, `$this->performanceService->submitReview()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/performance-reviews/{id}/complete`

- **Route Name**: `api.v1.hr.performance-reviews.complete`
- **Action**: `Modules\HumanResources\Http\Controllers\TalentAndTrainingController@completeReview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\HumanResources\Http\Resources\PerformanceReviewResource`
  - `id`: `$this->id`
  - `review_number`: `$this->review_number`
  - `employee_id`: `$this->employee_id`
  - `review_period`: `$this->review_period`
  - `review_type`: `$this->review_type`
  - `overall_rating`: `(float) $this->overall_rating`
  - `goals_score`: `(float) $this->goals_score`
  - `competencies_score`: `(float) $this->competencies_score`
  - `status`: `$this->status`
  - `promotion_recommended`: `(bool) $this->promotion_recommended`
  - `successor_readiness`: `$this->successor_readiness`
  - `is_locked`: `(bool) $this->is_locked`
  - `completed_at`: `$this->completed_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`, `$this->performanceService->completeReview()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/pipeline-stages`

- **Route Name**: `api.v1.hr.pipeline-stages.index`
- **Action**: `Modules\HumanResources\Http\Controllers\RecruitingController@stages`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\HumanResources\Http\Resources\HrRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->recruiting->stages()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/positions`

- **Route Name**: `api.v1.hr.positions.index`
- **Action**: `Modules\HumanResources\Http\Controllers\OrganizationController@positions`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\HumanResources\Http\Resources\PositionResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `title`: `$this->title`
  - `department_id`: `$this->department_id`
  - `job_grade_id`: `$this->job_grade_id`
  - `headcount_budget`: `(int) $this->headcount_budget`
  - `is_critical_role`: `(bool) $this->is_critical_role`
  - `successor_employee_id`: `$this->successor_employee_id`
  - `readiness_level`: `$this->readiness_level`
  - `is_active`: `(bool) $this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/positions`

- **Route Name**: `api.v1.hr.positions.store`
- **Action**: `Modules\HumanResources\Http\Controllers\OrganizationController@storePosition`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\SavePositionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$required, 'string', 'max:60', $unique]`
    - `title`: `[$required, 'string', 'max:150']`
    - `department_id`: `['sometimes', 'nullable', 'uuid', TenantScopedRules::exists('hr_departments')]`
    - `job_grade_id`: `['sometimes', 'nullable', 'uuid', TenantScopedRules::exists('hr_job_grades')]`
    - `reports_to_position_id`: `['sometimes', 'nullable', 'uuid', TenantScopedRules::exists('hr_positions'), Rule::notIn([(string) $this->route('id')])]`
    - `headcount_budget`: `['sometimes', 'integer', 'min:0', 'max:100000']`
    - `is_critical_role`: `['sometimes', 'boolean']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\HumanResources\Http\Resources\PositionResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `title`: `$this->title`
  - `department_id`: `$this->department_id`
  - `job_grade_id`: `$this->job_grade_id`
  - `headcount_budget`: `(int) $this->headcount_budget`
  - `is_critical_role`: `(bool) $this->is_critical_role`
  - `successor_employee_id`: `$this->successor_employee_id`
  - `readiness_level`: `$this->readiness_level`
  - `is_active`: `(bool) $this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/hr/positions/{id}`

- **Route Name**: `api.v1.hr.positions.update`
- **Action**: `Modules\HumanResources\Http\Controllers\OrganizationController@updatePosition`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\SavePositionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$required, 'string', 'max:60', $unique]`
    - `title`: `[$required, 'string', 'max:150']`
    - `department_id`: `['sometimes', 'nullable', 'uuid', TenantScopedRules::exists('hr_departments')]`
    - `job_grade_id`: `['sometimes', 'nullable', 'uuid', TenantScopedRules::exists('hr_job_grades')]`
    - `reports_to_position_id`: `['sometimes', 'nullable', 'uuid', TenantScopedRules::exists('hr_positions'), Rule::notIn([(string) $this->route('id')])]`
    - `headcount_budget`: `['sometimes', 'integer', 'min:0', 'max:100000']`
    - `is_critical_role`: `['sometimes', 'boolean']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\HumanResources\Http\Resources\PositionResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `title`: `$this->title`
  - `department_id`: `$this->department_id`
  - `job_grade_id`: `$this->job_grade_id`
  - `headcount_budget`: `(int) $this->headcount_budget`
  - `is_critical_role`: `(bool) $this->is_critical_role`
  - `successor_employee_id`: `$this->successor_employee_id`
  - `readiness_level`: `$this->readiness_level`
  - `is_active`: `(bool) $this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PATCH /api/v1/hr/positions/{positionId}/successor`

- **Route Name**: `api.v1.hr.positions.successor`
- **Action**: `Modules\HumanResources\Http\Controllers\OrganizationController@assignSuccessor`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `positionId`
- **Query/Input Estratti**:
  - `successor_employee_id`
  - `readiness_level` (default: `'ready_1_2_years'`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\HumanResources\Http\Resources\PositionResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `title`: `$this->title`
  - `department_id`: `$this->department_id`
  - `job_grade_id`: `$this->job_grade_id`
  - `headcount_budget`: `(int) $this->headcount_budget`
  - `is_critical_role`: `(bool) $this->is_critical_role`
  - `successor_employee_id`: `$this->successor_employee_id`
  - `readiness_level`: `$this->readiness_level`
  - `is_active`: `(bool) $this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`, `$this->orgService->assignSuccessor()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/hr/recruiting-settings`

- **Route Name**: `api.v1.hr.recruiting-settings.save`
- **Action**: `Modules\HumanResources\Http\Controllers\RecruitingController@saveSettings`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\SaveRecruitingSettingsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `retention_days`: `['required', 'integer', 'between:1,3650']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $settings])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/recruiting/applications`

- **Route Name**: `api.v1.hr.recruiting.applications.index`
- **Action**: `Modules\HumanResources\Http\Controllers\Recruiting\CandidateApplicationController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `job_opening_id`
  - `stage`
  - `search`
  - `consent_expiring_within_days`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', CandidateApplication::class`
- **Eager Loading (`with`/`load`)**: `'jobOpening'`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled('job_opening_id'))`
  - Branch: `if ($request->filled('stage'))`
  - Branch: `if ($request->filled('search'))`
  - Branch: `if ($request->filled('consent_expiring_within_days'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/recruiting/applications`

- **Route Name**: `api.v1.hr.recruiting.applications.store`
- **Action**: `Modules\HumanResources\Http\Controllers\Recruiting\CandidateApplicationController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `job_opening_id`
  - `first_name`
  - `last_name`
  - `email`
  - `source`
  - `locale`
  - `retention_months`
  - `phone`
  - `cover_letter`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\Recruiting\StoreCandidateApplicationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `job_opening_id`: `['required', 'uuid', Rule::exists('rec_job_openings', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')]`
    - `first_name`: `['required', 'string', 'max:100']`
    - `last_name`: `['required', 'string', 'max:100']`
    - `email`: `['required', 'email', 'max:180']`
    - `phone`: `['nullable', 'string', 'max:50']`
    - `cover_letter`: `['nullable', 'string', 'max:20000']`
    - `locale`: `['nullable', 'string', Rule::in(RecruitingLocale::values())]`
    - `source`: `['nullable', 'string', Rule::in(ApplicationSource::values())]`
    - `retention_months`: `['nullable', 'integer', Rule::in(config('recruiting.retention.allowed_months', [6, 12]))]`
    - `cv`: `['nullable', 'file', 'mimes:pdf,doc,docx', 'max:' . (int) config('recruiting.cv_max_kilobytes', 5120)]`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->detail($application, $request)], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', CandidateApplication::class`
- **Service / Action Calls**: `$this->recruitment->settings()`, `$this->submitApplication->execute()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/recruiting/applications/{id}`

- **Route Name**: `api.v1.hr.recruiting.applications.show`
- **Action**: `Modules\HumanResources\Http\Controllers\Recruiting\CandidateApplicationController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->detail($application, $request)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $application`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PATCH /api/v1/hr/recruiting/applications/{id}`

- **Route Name**: `api.v1.hr.recruiting.applications.update`
- **Action**: `Modules\HumanResources\Http\Controllers\Recruiting\CandidateApplicationController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\Recruiting\UpdateCandidateApplicationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `notes`: `['sometimes', 'nullable', 'string', 'max:20000']`
    - `phone`: `['sometimes', 'nullable', 'string', 'max:50']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $this->detail($application, $request)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $application`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($application->isAnonymized())`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/recruiting/applications/{id}/anonymize`

- **Route Name**: `api.v1.hr.recruiting.applications.anonymize`
- **Action**: `Modules\HumanResources\Http\Controllers\Recruiting\CandidateApplicationController@anonymize`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->detail($application, $request)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'anonymize', $application`
- **Service / Action Calls**: `$this->retention->anonymize()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($application->isHired())`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/recruiting/applications/{id}/cv`

- **Route Name**: `api.v1.hr.recruiting.applications.cv`
- **Action**: `Modules\HumanResources\Http\Controllers\Recruiting\CandidateApplicationController@cv`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['message' => 'No CV available for this application.'], Response::HTTP_NOT_FOUND)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $application`
- **Service / Action Calls**: `$this->documents->exists()`, `$this->documents->download()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($application->isAnonymized() || $storageKey === null || !$this->documents->exists($storageKey))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/recruiting/applications/{id}/extend-consent`

- **Route Name**: `api.v1.hr.recruiting.applications.extend-consent`
- **Action**: `Modules\HumanResources\Http\Controllers\Recruiting\CandidateApplicationController@extendConsent`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `months`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\Recruiting\ExtendConsentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `months`: `['required', 'integer', Rule::in(config('recruiting.retention.allowed_months', [6, 12]))]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $this->detail($application, $request)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $application`
- **Service / Action Calls**: `$this->retention->extendConsent()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/recruiting/applications/{id}/hire`

- **Route Name**: `api.v1.hr.recruiting.applications.hire`
- **Action**: `Modules\HumanResources\Http\Controllers\Recruiting\CandidateApplicationController@hire`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `hire_date`
  - `work_email`
  - `manager_id`
  - `start_onboarding`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\Recruiting\HireCandidateRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `hire_date`: `['nullable', 'date_format:Y-m-d']`
    - `work_email`: `['nullable', 'email', 'max:180']`
    - `manager_id`: `['nullable', 'uuid', Rule::exists('hr_employees', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')]`
    - `start_onboarding`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\HumanResources\Http\Resources\JobOpeningResource`
  - `id`: `(string) $opening->id`
  - `reference`: `(string) $opening->reference`
  - `position_id`: `(string) $opening->position_id`
  - `position_title`: `$opening->position?->title`
  - `department_id`: `$opening->department_id`
  - `department_name`: `$opening->department?->name`
  - `location_site`: `(string) $opening->location_site`
  - `employment_type`: `(string) $opening->employment_type`
  - `openings_count`: `(int) $opening->openings_count`
  - `hires_count`: `(int) $opening->hires_count`
  - `salary_range_public`: `$opening->salaryRangePublic()`
  - `status`: `$opening->status->value`
  - `published_languages`: `$opening->publishedLanguages()`
  - `translations`: `(object) array_map(static fn(array $translation): array => ['title' => $translation['title'] ?? null, 'description' => $translation['description'] ?? null, 'requirements' => $translation['requirements'] ?? null, 'benefits' => $translation['benefits'] ?? null], array_filter((array) ($opening->translations ?? []), 'is_array'))`
  - `published_at`: `$opening->published_at?->toIso8601ZuluString()`
  - `closes_at`: `$opening->closes_at?->toDateString()`
  - `closed_at`: `$opening->closed_at?->toIso8601ZuluString()`
  - `applications_count`: `(int) $applicationsCount`
  - `created_at`: `$opening->created_at?->toIso8601ZuluString()`
  - `updated_at`: `$opening->updated_at?->toIso8601ZuluString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'hire', $application`
- **Eager Loading (`with`/`load`)**: `['position', 'department']`
- **Service / Action Calls**: `$this->hireCandidate->execute()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/recruiting/applications/{id}/move`

- **Route Name**: `api.v1.hr.recruiting.applications.move`
- **Action**: `Modules\HumanResources\Http\Controllers\Recruiting\CandidateApplicationController@move`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `stage`
  - `board_position`
  - `rejection_reason_code`
  - `rejection_note`
  - `send_email`
  - `note`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\Recruiting\MoveCandidateStageRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `stage`: `['required', 'string', Rule::in(ApplicationStage::values())]`
    - `board_position`: `['nullable', 'integer', 'min:0']`
    - `rejection_reason_code`: `['nullable', 'required_if:stage,rejected', 'string', Rule::in(RejectionReasonCode::values())]`
    - `rejection_note`: `['nullable', 'string', 'max:2000']`
    - `send_email`: `['nullable', 'boolean']`
    - `note`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $this->detail($application, $request)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $application`
- **Service / Action Calls**: `$this->moveStage->execute()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/recruiting/applications/{id}/offer`

- **Route Name**: `api.v1.hr.recruiting.applications.offer.show`
- **Action**: `Modules\HumanResources\Http\Controllers\Recruiting\JobOfferController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\HumanResources\Http\Resources\JobOfferLetterResource`
  - `id`: `(string) $offer->id`
  - `application_id`: `(string) $offer->application_id`
  - `proposed_salary`: `round((float) $offer->proposed_salary, 2)`
  - `currency`: `(string) $offer->currency`
  - `start_date`: `$offer->start_date->toDateString()`
  - `employment_type`: `(string) $offer->employment_type`
  - `contract_type`: `(string) $offer->contract_type`
  - `weekly_hours`: `round((float) $offer->weekly_hours, 2)`
  - `probation_months`: `(int) $offer->probation_months`
  - `valid_until`: `$offer->valid_until?->toDateString()`
  - `status`: `$offer->status->value`
  - `signature_status`: `$offer->signature_status->value`
  - `signature_provider`: `(string) $offer->signature_provider`
  - `signature_external_id`: `$offer->signature_external_id`
  - `rendered_body`: `(string) ($offer->rendered_body ?? '')`
  - `sent_at`: `$offer->sent_at?->toIso8601ZuluString()`
  - `signed_at`: `$offer->signed_at?->toIso8601ZuluString()`
  - `declined_at`: `$offer->declined_at?->toIso8601ZuluString()`
  - `created_at`: `$offer->created_at?->toIso8601ZuluString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $application`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/recruiting/applications/{id}/offer`

- **Route Name**: `api.v1.hr.recruiting.applications.offer.store`
- **Action**: `Modules\HumanResources\Http\Controllers\Recruiting\JobOfferController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `proposed_salary`
  - `start_date`
  - `currency`
  - `employment_type`
  - `contract_type`
  - `weekly_hours`
  - `probation_months`
  - `valid_until`
  - `send`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\Recruiting\StoreJobOfferRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `proposed_salary`: `['required', 'numeric', 'min:0']`
    - `currency`: `['nullable', 'string', Rule::in(['EUR', 'CHF'])]`
    - `start_date`: `['required', 'date_format:Y-m-d']`
    - `employment_type`: `['nullable', 'string', Rule::in(EmploymentType::values())]`
    - `contract_type`: `['nullable', 'string', Rule::in(ContractType::values())]`
    - `weekly_hours`: `['nullable', 'numeric', 'min:1', 'max:60']`
    - `probation_months`: `['nullable', 'integer', 'min:0', 'max:12']`
    - `valid_until`: `['nullable', 'date_format:Y-m-d']`
    - `send`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\HumanResources\Http\Resources\JobOfferLetterResource`
  - `id`: `(string) $offer->id`
  - `application_id`: `(string) $offer->application_id`
  - `proposed_salary`: `round((float) $offer->proposed_salary, 2)`
  - `currency`: `(string) $offer->currency`
  - `start_date`: `$offer->start_date->toDateString()`
  - `employment_type`: `(string) $offer->employment_type`
  - `contract_type`: `(string) $offer->contract_type`
  - `weekly_hours`: `round((float) $offer->weekly_hours, 2)`
  - `probation_months`: `(int) $offer->probation_months`
  - `valid_until`: `$offer->valid_until?->toDateString()`
  - `status`: `$offer->status->value`
  - `signature_status`: `$offer->signature_status->value`
  - `signature_provider`: `(string) $offer->signature_provider`
  - `signature_external_id`: `$offer->signature_external_id`
  - `rendered_body`: `(string) ($offer->rendered_body ?? '')`
  - `sent_at`: `$offer->sent_at?->toIso8601ZuluString()`
  - `signed_at`: `$offer->signed_at?->toIso8601ZuluString()`
  - `declined_at`: `$offer->declined_at?->toIso8601ZuluString()`
  - `created_at`: `$offer->created_at?->toIso8601ZuluString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $application`
- **Service / Action Calls**: `$this->offerAction->execute()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/recruiting/applications/{id}/reparse-cv`

- **Route Name**: `api.v1.hr.recruiting.applications.reparse-cv`
- **Action**: `Modules\HumanResources\Http\Controllers\Recruiting\CandidateApplicationController@reparseCv`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->detail($application, $request)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $application`
- **Service / Action Calls**: `$this->submitApplication->reparse()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/recruiting/applications/{id}/scorecards`

- **Route Name**: `api.v1.hr.recruiting.applications.scorecards.index`
- **Action**: `Modules\HumanResources\Http\Controllers\Recruiting\InterviewScorecardController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\HumanResources\Http\Resources\InterviewScorecardResource`
  - `id`: `(string) $scorecard->id`
  - `application_id`: `(string) $scorecard->application_id`
  - `interviewer_user_id`: `(string) $scorecard->interviewer_user_id`
  - `interviewer_name`: `$scorecard->interviewer_name`
  - `stage`: `(string) $scorecard->stage`
  - `criteria_scores`: `array_values(array_map(static fn(array $criterion): array => ['criterion' => $criterion['criterion'], 'score' => $criterion['score'], 'comment' => $criterion['comment'] ?? null], array_filter((array) $scorecard->criteria_scores, 'is_array')))`
  - `overall_score`: `round((float) $scorecard->overall_score, 2)`
  - `recommendation`: `(string) $scorecard->recommendation`
  - `notes`: `$scorecard->notes`
  - `interviewed_at`: `$scorecard->interviewed_at?->toIso8601ZuluString()`
  - `created_at`: `$scorecard->created_at?->toIso8601ZuluString()`
  - `updated_at`: `$scorecard->updated_at?->toIso8601ZuluString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $application`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/recruiting/applications/{id}/scorecards`

- **Route Name**: `api.v1.hr.recruiting.applications.scorecards.store`
- **Action**: `Modules\HumanResources\Http\Controllers\Recruiting\InterviewScorecardController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `criteria_scores` (default: `[]`)
  - `stage`
  - `recommendation`
  - `notes`
  - `interviewed_at`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\Recruiting\SubmitInterviewScorecardRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `stage`: `['required', 'string', Rule::in(ApplicationStage::interviewStageValues())]`
    - `criteria_scores`: `['required', 'array', 'min:1', 'max:30']`
    - `criteria_scores.*.criterion`: `['required', 'string', 'max:120']`
    - `criteria_scores.*.score`: `['required', 'integer', 'between:1,5']`
    - `criteria_scores.*.comment`: `['nullable', 'string', 'max:2000']`
    - `recommendation`: `['required', 'string', Rule::in(Recommendation::values())]`
    - `notes`: `['nullable', 'string', 'max:20000']`
    - `interviewed_at`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\HumanResources\Http\Resources\InterviewScorecardResource`
  - `id`: `(string) $scorecard->id`
  - `application_id`: `(string) $scorecard->application_id`
  - `interviewer_user_id`: `(string) $scorecard->interviewer_user_id`
  - `interviewer_name`: `$scorecard->interviewer_name`
  - `stage`: `(string) $scorecard->stage`
  - `criteria_scores`: `array_values(array_map(static fn(array $criterion): array => ['criterion' => $criterion['criterion'], 'score' => $criterion['score'], 'comment' => $criterion['comment'] ?? null], array_filter((array) $scorecard->criteria_scores, 'is_array')))`
  - `overall_score`: `round((float) $scorecard->overall_score, 2)`
  - `recommendation`: `(string) $scorecard->recommendation`
  - `notes`: `$scorecard->notes`
  - `interviewed_at`: `$scorecard->interviewed_at?->toIso8601ZuluString()`
  - `created_at`: `$scorecard->created_at?->toIso8601ZuluString()`
  - `updated_at`: `$scorecard->updated_at?->toIso8601ZuluString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'score', $application`
- **Service / Action Calls**: `$this->submitScorecard->execute()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/recruiting/email-templates`

- **Route Name**: `api.v1.hr.recruiting.email-templates.index`
- **Action**: `Modules\HumanResources\Http\Controllers\Recruiting\RecruitingEmailTemplateController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `stage`
  - `locale`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $this->recruitment->emailTemplates($stage, $locale)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->recruitment->emailTemplates()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/hr/recruiting/email-templates/{stage}/{locale}`

- **Route Name**: `api.v1.hr.recruiting.email-templates.upsert`
- **Action**: `Modules\HumanResources\Http\Controllers\Recruiting\RecruitingEmailTemplateController@upsert`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `stage`, `locale`
- **Query/Input Estratti**:
  - `subject`
  - `body`
  - `is_enabled`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\Recruiting\UpsertEmailTemplateRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `subject`: `['required', 'string', 'max:255']`
    - `body`: `['required', 'string', 'max:20000']`
    - `is_enabled`: `['required', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $this->recruitment->upsertEmailTemplate($stageEnum, $localeEnum, (string) $request->input('subject'), (string) $request->input('body'), $request->boolean('is_enabled'))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->recruitment->upsertEmailTemplate()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($stageEnum === null || $localeEnum === null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/recruiting/job-openings`

- **Route Name**: `api.v1.hr.recruiting.job-openings.index`
- **Action**: `Modules\HumanResources\Http\Controllers\Recruiting\JobOpeningController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `status`
  - `department_id`
  - `search`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\HumanResources\Http\Resources\JobOpeningResource`
  - `id`: `(string) $opening->id`
  - `reference`: `(string) $opening->reference`
  - `position_id`: `(string) $opening->position_id`
  - `position_title`: `$opening->position?->title`
  - `department_id`: `$opening->department_id`
  - `department_name`: `$opening->department?->name`
  - `location_site`: `(string) $opening->location_site`
  - `employment_type`: `(string) $opening->employment_type`
  - `openings_count`: `(int) $opening->openings_count`
  - `hires_count`: `(int) $opening->hires_count`
  - `salary_range_public`: `$opening->salaryRangePublic()`
  - `status`: `$opening->status->value`
  - `published_languages`: `$opening->publishedLanguages()`
  - `translations`: `(object) array_map(static fn(array $translation): array => ['title' => $translation['title'] ?? null, 'description' => $translation['description'] ?? null, 'requirements' => $translation['requirements'] ?? null, 'benefits' => $translation['benefits'] ?? null], array_filter((array) ($opening->translations ?? []), 'is_array'))`
  - `published_at`: `$opening->published_at?->toIso8601ZuluString()`
  - `closes_at`: `$opening->closes_at?->toDateString()`
  - `closed_at`: `$opening->closed_at?->toIso8601ZuluString()`
  - `applications_count`: `(int) $applicationsCount`
  - `created_at`: `$opening->created_at?->toIso8601ZuluString()`
  - `updated_at`: `$opening->updated_at?->toIso8601ZuluString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', JobOpening::class`
- **Eager Loading (`with`/`load`)**: `['position', 'department']`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled('status'))`
  - Branch: `if ($request->filled('department_id'))`
  - Branch: `if ($request->filled('search'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/recruiting/job-openings`

- **Route Name**: `api.v1.hr.recruiting.job-openings.store`
- **Action**: `Modules\HumanResources\Http\Controllers\Recruiting\JobOpeningController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\Recruiting\StoreJobOpeningRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `position_id`: `[$required, 'uuid', Rule::exists('hr_positions', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')]`
    - `location_site`: `[$required, 'string', 'max:150']`
    - `employment_type`: `[$required, 'string', Rule::in(EmploymentType::values())]`
    - `openings_count`: `['sometimes', 'nullable', 'integer', 'min:1', 'max:1000']`
    - `salary_range_public`: `['sometimes', 'nullable', 'array']`
    - `salary_range_public.min`: `['nullable', 'numeric', 'min:0']`
    - `salary_range_public.max`: `['nullable', 'numeric', 'min:0']`
    - `salary_range_public.currency`: `['nullable', 'string', Rule::in(['EUR', 'CHF'])]`
    - `published_languages`: `[$required, 'array', 'min:1']`
    - `published_languages.*`: `['string', 'distinct', Rule::in(RecruitingLocale::values())]`
    - `translations`: `[$required, 'array']`
    - `translations.*`: `['array']`
    - `translations.*.title`: `['nullable', 'string', 'max:200']`
    - `translations.*.description`: `['nullable', 'string', 'max:20000']`
    - `translations.*.requirements`: `['nullable', 'string', 'max:20000']`
    - `translations.*.benefits`: `['nullable', 'string', 'max:20000']`
    - `closes_at`: `['sometimes', 'nullable', 'date_format:Y-m-d']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\HumanResources\Http\Resources\JobOpeningResource`
  - `id`: `(string) $opening->id`
  - `reference`: `(string) $opening->reference`
  - `position_id`: `(string) $opening->position_id`
  - `position_title`: `$opening->position?->title`
  - `department_id`: `$opening->department_id`
  - `department_name`: `$opening->department?->name`
  - `location_site`: `(string) $opening->location_site`
  - `employment_type`: `(string) $opening->employment_type`
  - `openings_count`: `(int) $opening->openings_count`
  - `hires_count`: `(int) $opening->hires_count`
  - `salary_range_public`: `$opening->salaryRangePublic()`
  - `status`: `$opening->status->value`
  - `published_languages`: `$opening->publishedLanguages()`
  - `translations`: `(object) array_map(static fn(array $translation): array => ['title' => $translation['title'] ?? null, 'description' => $translation['description'] ?? null, 'requirements' => $translation['requirements'] ?? null, 'benefits' => $translation['benefits'] ?? null], array_filter((array) ($opening->translations ?? []), 'is_array'))`
  - `published_at`: `$opening->published_at?->toIso8601ZuluString()`
  - `closes_at`: `$opening->closes_at?->toDateString()`
  - `closed_at`: `$opening->closed_at?->toIso8601ZuluString()`
  - `applications_count`: `(int) $applicationsCount`
  - `created_at`: `$opening->created_at?->toIso8601ZuluString()`
  - `updated_at`: `$opening->updated_at?->toIso8601ZuluString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', JobOpening::class`
- **Service / Action Calls**: `$this->saveJobOpening->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/recruiting/job-openings/{id}`

- **Route Name**: `api.v1.hr.recruiting.job-openings.show`
- **Action**: `Modules\HumanResources\Http\Controllers\Recruiting\JobOpeningController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\HumanResources\Http\Resources\JobOpeningResource`
  - `id`: `(string) $opening->id`
  - `reference`: `(string) $opening->reference`
  - `position_id`: `(string) $opening->position_id`
  - `position_title`: `$opening->position?->title`
  - `department_id`: `$opening->department_id`
  - `department_name`: `$opening->department?->name`
  - `location_site`: `(string) $opening->location_site`
  - `employment_type`: `(string) $opening->employment_type`
  - `openings_count`: `(int) $opening->openings_count`
  - `hires_count`: `(int) $opening->hires_count`
  - `salary_range_public`: `$opening->salaryRangePublic()`
  - `status`: `$opening->status->value`
  - `published_languages`: `$opening->publishedLanguages()`
  - `translations`: `(object) array_map(static fn(array $translation): array => ['title' => $translation['title'] ?? null, 'description' => $translation['description'] ?? null, 'requirements' => $translation['requirements'] ?? null, 'benefits' => $translation['benefits'] ?? null], array_filter((array) ($opening->translations ?? []), 'is_array'))`
  - `published_at`: `$opening->published_at?->toIso8601ZuluString()`
  - `closes_at`: `$opening->closes_at?->toDateString()`
  - `closed_at`: `$opening->closed_at?->toIso8601ZuluString()`
  - `applications_count`: `(int) $applicationsCount`
  - `created_at`: `$opening->created_at?->toIso8601ZuluString()`
  - `updated_at`: `$opening->updated_at?->toIso8601ZuluString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $opening`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/hr/recruiting/job-openings/{id}`

- **Route Name**: `api.v1.hr.recruiting.job-openings.update`
- **Action**: `Modules\HumanResources\Http\Controllers\Recruiting\JobOpeningController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\Recruiting\StoreJobOpeningRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `position_id`: `[$required, 'uuid', Rule::exists('hr_positions', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')]`
    - `location_site`: `[$required, 'string', 'max:150']`
    - `employment_type`: `[$required, 'string', Rule::in(EmploymentType::values())]`
    - `openings_count`: `['sometimes', 'nullable', 'integer', 'min:1', 'max:1000']`
    - `salary_range_public`: `['sometimes', 'nullable', 'array']`
    - `salary_range_public.min`: `['nullable', 'numeric', 'min:0']`
    - `salary_range_public.max`: `['nullable', 'numeric', 'min:0']`
    - `salary_range_public.currency`: `['nullable', 'string', Rule::in(['EUR', 'CHF'])]`
    - `published_languages`: `[$required, 'array', 'min:1']`
    - `published_languages.*`: `['string', 'distinct', Rule::in(RecruitingLocale::values())]`
    - `translations`: `[$required, 'array']`
    - `translations.*`: `['array']`
    - `translations.*.title`: `['nullable', 'string', 'max:200']`
    - `translations.*.description`: `['nullable', 'string', 'max:20000']`
    - `translations.*.requirements`: `['nullable', 'string', 'max:20000']`
    - `translations.*.benefits`: `['nullable', 'string', 'max:20000']`
    - `closes_at`: `['sometimes', 'nullable', 'date_format:Y-m-d']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\HumanResources\Http\Resources\JobOpeningResource`
  - `id`: `(string) $opening->id`
  - `reference`: `(string) $opening->reference`
  - `position_id`: `(string) $opening->position_id`
  - `position_title`: `$opening->position?->title`
  - `department_id`: `$opening->department_id`
  - `department_name`: `$opening->department?->name`
  - `location_site`: `(string) $opening->location_site`
  - `employment_type`: `(string) $opening->employment_type`
  - `openings_count`: `(int) $opening->openings_count`
  - `hires_count`: `(int) $opening->hires_count`
  - `salary_range_public`: `$opening->salaryRangePublic()`
  - `status`: `$opening->status->value`
  - `published_languages`: `$opening->publishedLanguages()`
  - `translations`: `(object) array_map(static fn(array $translation): array => ['title' => $translation['title'] ?? null, 'description' => $translation['description'] ?? null, 'requirements' => $translation['requirements'] ?? null, 'benefits' => $translation['benefits'] ?? null], array_filter((array) ($opening->translations ?? []), 'is_array'))`
  - `published_at`: `$opening->published_at?->toIso8601ZuluString()`
  - `closes_at`: `$opening->closes_at?->toDateString()`
  - `closed_at`: `$opening->closed_at?->toIso8601ZuluString()`
  - `applications_count`: `(int) $applicationsCount`
  - `created_at`: `$opening->created_at?->toIso8601ZuluString()`
  - `updated_at`: `$opening->updated_at?->toIso8601ZuluString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $opening`
- **Service / Action Calls**: `$this->saveJobOpening->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/recruiting/job-openings/{id}/board`

- **Route Name**: `api.v1.hr.recruiting.job-openings.board`
- **Action**: `Modules\HumanResources\Http\Controllers\Recruiting\JobOpeningController@board`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `search`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\HumanResources\Http\Resources\JobOpeningResource`
  - `id`: `(string) $opening->id`
  - `reference`: `(string) $opening->reference`
  - `position_id`: `(string) $opening->position_id`
  - `position_title`: `$opening->position?->title`
  - `department_id`: `$opening->department_id`
  - `department_name`: `$opening->department?->name`
  - `location_site`: `(string) $opening->location_site`
  - `employment_type`: `(string) $opening->employment_type`
  - `openings_count`: `(int) $opening->openings_count`
  - `hires_count`: `(int) $opening->hires_count`
  - `salary_range_public`: `$opening->salaryRangePublic()`
  - `status`: `$opening->status->value`
  - `published_languages`: `$opening->publishedLanguages()`
  - `translations`: `(object) array_map(static fn(array $translation): array => ['title' => $translation['title'] ?? null, 'description' => $translation['description'] ?? null, 'requirements' => $translation['requirements'] ?? null, 'benefits' => $translation['benefits'] ?? null], array_filter((array) ($opening->translations ?? []), 'is_array'))`
  - `published_at`: `$opening->published_at?->toIso8601ZuluString()`
  - `closes_at`: `$opening->closes_at?->toDateString()`
  - `closed_at`: `$opening->closed_at?->toIso8601ZuluString()`
  - `applications_count`: `(int) $applicationsCount`
  - `created_at`: `$opening->created_at?->toIso8601ZuluString()`
  - `updated_at`: `$opening->updated_at?->toIso8601ZuluString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $opening`
- **Eager Loading (`with`/`load`)**: `'jobOpening'`
- **Service / Action Calls**: `$this->recruitment->settings()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled('search'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/recruiting/job-openings/{id}/close`

- **Route Name**: `api.v1.hr.recruiting.job-openings.close`
- **Action**: `Modules\HumanResources\Http\Controllers\Recruiting\JobOpeningController@close`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `outcome`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\Recruiting\CloseJobOpeningRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `outcome`: `['required', 'string', 'in:filled,cancelled']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\HumanResources\Http\Resources\JobOpeningResource`
  - `id`: `(string) $opening->id`
  - `reference`: `(string) $opening->reference`
  - `position_id`: `(string) $opening->position_id`
  - `position_title`: `$opening->position?->title`
  - `department_id`: `$opening->department_id`
  - `department_name`: `$opening->department?->name`
  - `location_site`: `(string) $opening->location_site`
  - `employment_type`: `(string) $opening->employment_type`
  - `openings_count`: `(int) $opening->openings_count`
  - `hires_count`: `(int) $opening->hires_count`
  - `salary_range_public`: `$opening->salaryRangePublic()`
  - `status`: `$opening->status->value`
  - `published_languages`: `$opening->publishedLanguages()`
  - `translations`: `(object) array_map(static fn(array $translation): array => ['title' => $translation['title'] ?? null, 'description' => $translation['description'] ?? null, 'requirements' => $translation['requirements'] ?? null, 'benefits' => $translation['benefits'] ?? null], array_filter((array) ($opening->translations ?? []), 'is_array'))`
  - `published_at`: `$opening->published_at?->toIso8601ZuluString()`
  - `closes_at`: `$opening->closes_at?->toDateString()`
  - `closed_at`: `$opening->closed_at?->toIso8601ZuluString()`
  - `applications_count`: `(int) $applicationsCount`
  - `created_at`: `$opening->created_at?->toIso8601ZuluString()`
  - `updated_at`: `$opening->updated_at?->toIso8601ZuluString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'close', $opening`
- **Service / Action Calls**: `$this->publishJobOpening->close()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/recruiting/job-openings/{id}/publish`

- **Route Name**: `api.v1.hr.recruiting.job-openings.publish`
- **Action**: `Modules\HumanResources\Http\Controllers\Recruiting\JobOpeningController@publish`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `internal_only`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\Recruiting\PublishJobOpeningRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `internal_only`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\HumanResources\Http\Resources\JobOpeningResource`
  - `id`: `(string) $opening->id`
  - `reference`: `(string) $opening->reference`
  - `position_id`: `(string) $opening->position_id`
  - `position_title`: `$opening->position?->title`
  - `department_id`: `$opening->department_id`
  - `department_name`: `$opening->department?->name`
  - `location_site`: `(string) $opening->location_site`
  - `employment_type`: `(string) $opening->employment_type`
  - `openings_count`: `(int) $opening->openings_count`
  - `hires_count`: `(int) $opening->hires_count`
  - `salary_range_public`: `$opening->salaryRangePublic()`
  - `status`: `$opening->status->value`
  - `published_languages`: `$opening->publishedLanguages()`
  - `translations`: `(object) array_map(static fn(array $translation): array => ['title' => $translation['title'] ?? null, 'description' => $translation['description'] ?? null, 'requirements' => $translation['requirements'] ?? null, 'benefits' => $translation['benefits'] ?? null], array_filter((array) ($opening->translations ?? []), 'is_array'))`
  - `published_at`: `$opening->published_at?->toIso8601ZuluString()`
  - `closes_at`: `$opening->closes_at?->toDateString()`
  - `closed_at`: `$opening->closed_at?->toIso8601ZuluString()`
  - `applications_count`: `(int) $applicationsCount`
  - `created_at`: `$opening->created_at?->toIso8601ZuluString()`
  - `updated_at`: `$opening->updated_at?->toIso8601ZuluString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'publish', $opening`
- **Service / Action Calls**: `$this->publishJobOpening->execute()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/recruiting/offers/{id}/decline`

- **Route Name**: `api.v1.hr.recruiting.offers.decline`
- **Action**: `Modules\HumanResources\Http\Controllers\Recruiting\JobOfferController@decline`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `note`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\Recruiting\DeclineJobOfferRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `note`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\HumanResources\Http\Resources\JobOfferLetterResource`
  - `id`: `(string) $offer->id`
  - `application_id`: `(string) $offer->application_id`
  - `proposed_salary`: `round((float) $offer->proposed_salary, 2)`
  - `currency`: `(string) $offer->currency`
  - `start_date`: `$offer->start_date->toDateString()`
  - `employment_type`: `(string) $offer->employment_type`
  - `contract_type`: `(string) $offer->contract_type`
  - `weekly_hours`: `round((float) $offer->weekly_hours, 2)`
  - `probation_months`: `(int) $offer->probation_months`
  - `valid_until`: `$offer->valid_until?->toDateString()`
  - `status`: `$offer->status->value`
  - `signature_status`: `$offer->signature_status->value`
  - `signature_provider`: `(string) $offer->signature_provider`
  - `signature_external_id`: `$offer->signature_external_id`
  - `rendered_body`: `(string) ($offer->rendered_body ?? '')`
  - `sent_at`: `$offer->sent_at?->toIso8601ZuluString()`
  - `signed_at`: `$offer->signed_at?->toIso8601ZuluString()`
  - `declined_at`: `$offer->declined_at?->toIso8601ZuluString()`
  - `created_at`: `$offer->created_at?->toIso8601ZuluString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->offerAction->decline()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/recruiting/offers/{id}/mark-signed`

- **Route Name**: `api.v1.hr.recruiting.offers.mark-signed`
- **Action**: `Modules\HumanResources\Http\Controllers\Recruiting\JobOfferController@markSigned`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `signed_at`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\Recruiting\MarkJobOfferSignedRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `signed_at`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\HumanResources\Http\Resources\JobOfferLetterResource`
  - `id`: `(string) $offer->id`
  - `application_id`: `(string) $offer->application_id`
  - `proposed_salary`: `round((float) $offer->proposed_salary, 2)`
  - `currency`: `(string) $offer->currency`
  - `start_date`: `$offer->start_date->toDateString()`
  - `employment_type`: `(string) $offer->employment_type`
  - `contract_type`: `(string) $offer->contract_type`
  - `weekly_hours`: `round((float) $offer->weekly_hours, 2)`
  - `probation_months`: `(int) $offer->probation_months`
  - `valid_until`: `$offer->valid_until?->toDateString()`
  - `status`: `$offer->status->value`
  - `signature_status`: `$offer->signature_status->value`
  - `signature_provider`: `(string) $offer->signature_provider`
  - `signature_external_id`: `$offer->signature_external_id`
  - `rendered_body`: `(string) ($offer->rendered_body ?? '')`
  - `sent_at`: `$offer->sent_at?->toIso8601ZuluString()`
  - `signed_at`: `$offer->signed_at?->toIso8601ZuluString()`
  - `declined_at`: `$offer->declined_at?->toIso8601ZuluString()`
  - `created_at`: `$offer->created_at?->toIso8601ZuluString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->offerAction->markSigned()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/recruiting/settings`

- **Route Name**: `api.v1.hr.recruiting.settings.show`
- **Action**: `Modules\HumanResources\Http\Controllers\Recruiting\RecruitingSettingsController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\HumanResources\Http\Resources\RecruitingSettingsResource`
  - `careers`: `['enabled' => (bool) $settings->careers_enabled, 'slug' => $settings->careers_slug, 'company_name' => $settings->company_name !== null && $settings->company_name !== '' ? $settings->company_name : $this->companyName, 'intro' => (object) (array) ($settings->intro ?? []), 'privacy_notice' => (object) (array) ($settings->privacy_notice ?? []), 'privacy_policy_url' => $settings->privacy_policy_url, 'consent_text_version' => (string) $settings->consent_text_version]`
  - `retention`: `['default_months' => (int) $settings->retention_default_months]`
  - `pipeline`: `['stages' => $settings->pipelineStages()]`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->recruitment->settings()`, `$this->recruitment->companyName()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/hr/recruiting/settings`

- **Route Name**: `api.v1.hr.recruiting.settings.update`
- **Action**: `Modules\HumanResources\Http\Controllers\Recruiting\RecruitingSettingsController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\Recruiting\UpdateRecruitingSettingsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `careers`: `['sometimes', 'array']`
    - `careers.enabled`: `['sometimes', 'boolean']`
    - `careers.slug`: `['sometimes', 'nullable', 'string', 'min:3', 'max:60', 'regex:/^[a-z0-9]+(-[a-z0-9]+)*$/', Rule::unique('rec_settings', 'careers_slug')->where(fn($query) => $query->where('tenant_id', '!=', $tenantId)->whereNull('deleted_at'))]`
    - `careers.company_name`: `['sometimes', 'nullable', 'string', 'max:150']`
    - `careers.intro`: `['sometimes', 'nullable', 'array:' . $localeKeys]`
    - `careers.intro.*`: `['nullable', 'string', 'max:10000']`
    - `careers.privacy_notice`: `['sometimes', 'nullable', 'array:' . $localeKeys]`
    - `careers.privacy_notice.*`: `['nullable', 'string', 'max:20000']`
    - `careers.privacy_policy_url`: `['sometimes', 'nullable', 'url', 'max:255']`
    - `careers.consent_text_version`: `['sometimes', 'string', 'max:60']`
    - `retention`: `['sometimes', 'array']`
    - `retention.default_months`: `['sometimes', 'integer', Rule::in(config('recruiting.retention.allowed_months', [6, 12]))]`
    - `pipeline`: `['sometimes', 'array']`
    - `pipeline.stages`: `['sometimes', 'array']`
    - `pipeline.stages.*.stage`: `['required', 'string', 'distinct', Rule::in(ApplicationStage::values())]`
    - `pipeline.stages.*.enabled`: `['sometimes', 'boolean']`
    - `pipeline.stages.*.auto_email`: `['sometimes', 'boolean']`
    - `pipeline.stages.*.labels`: `['sometimes', 'nullable', 'array:' . $localeKeys]`
    - `pipeline.stages.*.labels.*`: `['nullable', 'string', 'max:60']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\HumanResources\Http\Resources\RecruitingSettingsResource`
  - `careers`: `['enabled' => (bool) $settings->careers_enabled, 'slug' => $settings->careers_slug, 'company_name' => $settings->company_name !== null && $settings->company_name !== '' ? $settings->company_name : $this->companyName, 'intro' => (object) (array) ($settings->intro ?? []), 'privacy_notice' => (object) (array) ($settings->privacy_notice ?? []), 'privacy_policy_url' => $settings->privacy_policy_url, 'consent_text_version' => (string) $settings->consent_text_version]`
  - `retention`: `['default_months' => (int) $settings->retention_default_months]`
  - `pipeline`: `['stages' => $settings->pipelineStages()]`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->recruitment->updateSettings()`, `$this->recruitment->companyName()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/hr/salary-components/{id}`

- **Route Name**: `api.v1.hr.salary-components.update`
- **Action**: `Modules\HumanResources\Http\Controllers\EmploymentContractController@updateComponent`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\SaveSalaryComponentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `wage_type_code`: `[$required, 'string', 'max:20']`
    - `description`: `[$required, 'string', 'max:150']`
    - `amount`: `[$required, 'decimal:0,2']`
    - `frequency`: `['sometimes', Rule::in(['monthly', 'annual'])]`
    - `valid_from`: `['sometimes', 'date_format:Y-m-d']`
    - `valid_to`: `['sometimes', 'nullable', 'date_format:Y-m-d', 'after_or_equal:valid_from']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => EmploymentContractResource::component($this->contracts->updateComponent($component, $request->validated()))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->contracts->updateComponent()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/hr/salary-components/{id}`

- **Route Name**: `api.v1.hr.salary-components.destroy`
- **Action**: `Modules\HumanResources\Http\Controllers\EmploymentContractController@destroyComponent`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->contracts->deleteComponent()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/schedule-groups`

- **Route Name**: `api.v1.hr.schedule-groups.index`
- **Action**: `Modules\HumanResources\Http\Controllers\TimeClockDetailsController@groups`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\HumanResources\Http\Resources\HrRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'rules'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/schedule-groups`

- **Route Name**: `api.v1.hr.schedule-groups.store`
- **Action**: `Modules\HumanResources\Http\Controllers\TimeClockDetailsController@storeGroup`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\SaveScheduleGroupRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `['required', 'string', 'max:120']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\HumanResources\Http\Resources\HrRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/schedule-groups/{id}/members`

- **Route Name**: `api.v1.hr.schedule-groups.members.store`
- **Action**: `Modules\HumanResources\Http\Controllers\TimeClockDetailsController@storeMember`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\AssignScheduleGroupRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `employee_id`: `['required', 'uuid']`
    - `valid_from`: `['required', 'date_format:Y-m-d']`
    - `valid_to`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:valid_from']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\HumanResources\Http\Resources\HrRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/schedule-groups/{id}/rules`

- **Route Name**: `api.v1.hr.schedule-groups.rules.store`
- **Action**: `Modules\HumanResources\Http\Controllers\TimeClockDetailsController@storeRule`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\SaveScheduleRuleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `valid_from`: `['required', 'date_format:Y-m-d']`
    - `tolerance_before_minutes`: `['sometimes', 'integer', 'between:0,120']`
    - `tolerance_after_minutes`: `['sometimes', 'integer', 'between:0,120']`
    - `rounding_minutes`: `['sometimes', 'integer', 'between:0,60']`
    - `rounding_mode`: `['sometimes', Rule::enum(PunchRoundingMode::class)]`
    - `night_allowance_percent`: `['sometimes', 'nullable', 'numeric', 'between:0,300']`
    - `sunday_allowance_percent`: `['sometimes', 'nullable', 'numeric', 'between:0,300']`
    - `holiday_allowance_percent`: `['sometimes', 'nullable', 'numeric', 'between:0,300']`
    - `daily_allowance_amount`: `['sometimes', 'nullable', 'numeric', 'min:0']`
    - `daily_allowance_minimum_minutes`: `['sometimes', 'integer', 'between:0,1440']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\HumanResources\Http\Resources\HrRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/shift-exceptions`

- **Route Name**: `api.v1.hr.shift-exceptions.store`
- **Action**: `Modules\HumanResources\Http\Controllers\ShiftPlanningController@storeException`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\SaveShiftExceptionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `exception_date`: `['required', 'date_format:Y-m-d']`
    - `employee_id`: `['nullable', 'uuid', TenantScopedRules::exists('hr_employees')]`
    - `department_id`: `['nullable', 'uuid', TenantScopedRules::exists('hr_departments')]`
    - `shift_type_id`: `['nullable', 'uuid', TenantScopedRules::exists('hr_shift_types')]`
    - `reason`: `['nullable', 'string', 'max:255']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\HumanResources\Http\Resources\HrRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/shift-sequences`

- **Route Name**: `api.v1.hr.shift-sequences.index`
- **Action**: `Modules\HumanResources\Http\Controllers\ShiftPlanningController@sequences`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\HumanResources\Http\Resources\HrRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'assignments'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/shift-sequences`

- **Route Name**: `api.v1.hr.shift-sequences.store`
- **Action**: `Modules\HumanResources\Http\Controllers\ShiftPlanningController@storeSequence`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\SaveShiftSequenceRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `['required', 'string', 'max:120']`
    - `pattern`: `['required', Rule::enum(ShiftSequencePattern::class)]`
    - `steps`: `['present', 'array', 'max:366']`
    - `steps.*`: `['nullable', 'uuid', TenantScopedRules::exists('hr_shift_types')]`
    - `skip_holidays`: `['sometimes', 'boolean']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\HumanResources\Http\Resources\HrRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/shift-sequences/assignments`

- **Route Name**: `api.v1.hr.shift-sequences.assign`
- **Action**: `Modules\HumanResources\Http\Controllers\ShiftPlanningController@assignSequence`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\AssignShiftSequenceRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `employee_id`: `['required', 'uuid', TenantScopedRules::exists('hr_employees')]`
    - `shift_sequence_id`: `['required', 'uuid', TenantScopedRules::exists('hr_shift_sequences')]`
    - `start_date`: `['required', 'date_format:Y-m-d']`
    - `end_date`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:start_date']`
    - `offset_days`: `['sometimes', 'integer', 'between:0,365']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\HumanResources\Http\Resources\HrRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/shift-types`

- **Route Name**: `api.v1.hr.shift-types.index`
- **Action**: `Modules\HumanResources\Http\Controllers\ShiftPlanningController@shiftTypes`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\HumanResources\Http\Resources\HrRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/shift-types`

- **Route Name**: `api.v1.hr.shift-types.store`
- **Action**: `Modules\HumanResources\Http\Controllers\ShiftPlanningController@storeShiftType`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\SaveShiftTypeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `['required', 'string', 'max:20']`
    - `name`: `['required', 'string', 'max:120']`
    - `category`: `['required', Rule::enum(ShiftCategory::class)]`
    - `start_time`: `[Rule::requiredIf($needsTimes), 'nullable', 'date_format:H:i']`
    - `end_time`: `[Rule::requiredIf($needsTimes), 'nullable', 'date_format:H:i']`
    - `break_minutes`: `['sometimes', 'integer', 'between:0,480']`
    - `is_paid_absence`: `['sometimes', 'boolean']`
    - `color`: `['sometimes', 'nullable', 'string', 'max:9']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\HumanResources\Http\Resources\HrRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/hr/shift-types/{id}`

- **Route Name**: `api.v1.hr.shift-types.update`
- **Action**: `Modules\HumanResources\Http\Controllers\ShiftPlanningController@updateShiftType`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\SaveShiftTypeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `['required', 'string', 'max:20']`
    - `name`: `['required', 'string', 'max:120']`
    - `category`: `['required', Rule::enum(ShiftCategory::class)]`
    - `start_time`: `[Rule::requiredIf($needsTimes), 'nullable', 'date_format:H:i']`
    - `end_time`: `[Rule::requiredIf($needsTimes), 'nullable', 'date_format:H:i']`
    - `break_minutes`: `['sometimes', 'integer', 'between:0,480']`
    - `is_paid_absence`: `['sometimes', 'boolean']`
    - `color`: `['sometimes', 'nullable', 'string', 'max:9']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\HumanResources\Http\Resources\HrRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/shifts`

- **Route Name**: `api.v1.hr.shifts.store`
- **Action**: `Modules\HumanResources\Http\Controllers\ShiftPlanningController@storeShift`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\SaveShiftRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `employee_id`: `['required', 'uuid', TenantScopedRules::exists('hr_employees')]`
    - `shift_type_id`: `['required', 'uuid', TenantScopedRules::exists('hr_shift_types')]`
    - `work_date`: `['required', 'date_format:Y-m-d']`
    - `note`: `['nullable', 'string', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\HumanResources\Http\Resources\HrRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->planner->place()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/shifts/board`

- **Route Name**: `api.v1.hr.shifts.board`
- **Action**: `Modules\HumanResources\Http\Controllers\ShiftPlanningController@board`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\ShiftPeriodRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `from`: `['required', 'date_format:Y-m-d']`
    - `to`: `['required', 'date_format:Y-m-d', 'after_or_equal:from', 'before_or_equal:' . date('Y-m-d', strtotime($this->input('from') . ' +366 days') ?: time())]`
    - `department_id`: `['nullable', 'uuid', TenantScopedRules::exists('hr_departments')]`
    - `employee_ids`: `['sometimes', 'array', 'max:1000']`
    - `employee_ids.*`: `['uuid', TenantScopedRules::exists('hr_employees')]`
    - `canton`: `['nullable', Rule::in(PayrollRules::Cantons)]`
    - `acknowledgement_reason`: `['nullable', 'string', 'min:3', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->board->board((string) $request->validated('from'), (string) $request->validated('to'), $request->validated('department_id'), $request->validated('canton'))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->board->board()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/shifts/generate`

- **Route Name**: `api.v1.hr.shifts.generate`
- **Action**: `Modules\HumanResources\Http\Controllers\ShiftPlanningController@generate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\ShiftPeriodRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `from`: `['required', 'date_format:Y-m-d']`
    - `to`: `['required', 'date_format:Y-m-d', 'after_or_equal:from', 'before_or_equal:' . date('Y-m-d', strtotime($this->input('from') . ' +366 days') ?: time())]`
    - `department_id`: `['nullable', 'uuid', TenantScopedRules::exists('hr_departments')]`
    - `employee_ids`: `['sometimes', 'array', 'max:1000']`
    - `employee_ids.*`: `['uuid', TenantScopedRules::exists('hr_employees')]`
    - `canton`: `['nullable', Rule::in(PayrollRules::Cantons)]`
    - `acknowledgement_reason`: `['nullable', 'string', 'min:3', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => ['created' => $created]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->planner->generate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/shifts/publish`

- **Route Name**: `api.v1.hr.shifts.publish`
- **Action**: `Modules\HumanResources\Http\Controllers\ShiftPlanningController@publish`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\ShiftPeriodRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `from`: `['required', 'date_format:Y-m-d']`
    - `to`: `['required', 'date_format:Y-m-d', 'after_or_equal:from', 'before_or_equal:' . date('Y-m-d', strtotime($this->input('from') . ' +366 days') ?: time())]`
    - `department_id`: `['nullable', 'uuid', TenantScopedRules::exists('hr_departments')]`
    - `employee_ids`: `['sometimes', 'array', 'max:1000']`
    - `employee_ids.*`: `['uuid', TenantScopedRules::exists('hr_employees')]`
    - `canton`: `['nullable', Rule::in(PayrollRules::Cantons)]`
    - `acknowledgement_reason`: `['nullable', 'string', 'min:3', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\HumanResources\Http\Resources\HrRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->publications->publish()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/hr/shifts/{id}`

- **Route Name**: `api.v1.hr.shifts.update`
- **Action**: `Modules\HumanResources\Http\Controllers\ShiftPlanningController@updateShift`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\SaveShiftRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `employee_id`: `['required', 'uuid', TenantScopedRules::exists('hr_employees')]`
    - `shift_type_id`: `['required', 'uuid', TenantScopedRules::exists('hr_shift_types')]`
    - `work_date`: `['required', 'date_format:Y-m-d']`
    - `note`: `['nullable', 'string', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\HumanResources\Http\Resources\HrRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->planner->place()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/hr/shifts/{id}`

- **Route Name**: `api.v1.hr.shifts.destroy`
- **Action**: `Modules\HumanResources\Http\Controllers\ShiftPlanningController@destroyShift`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 204, 401, 403, 404)
- **Inline Response**: `response()->json(null, 204)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/staffing-needs`

- **Route Name**: `api.v1.hr.staffing-needs.store`
- **Action**: `Modules\HumanResources\Http\Controllers\ShiftPlanningController@storeStaffingNeed`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\SaveStaffingNeedRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `department_id`: `['required', 'uuid', TenantScopedRules::exists('hr_departments')]`
    - `shift_type_id`: `['required', 'uuid', TenantScopedRules::exists('hr_shift_types')]`
    - `day_kind`: `['required', Rule::in(StaffingNeed::DayKinds)]`
    - `required_count`: `['required', 'integer', 'between:0,1000']`
    - `valid_from`: `['required', 'date_format:Y-m-d']`
    - `valid_to`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:valid_from']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\HumanResources\Http\Resources\HrRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/teams`

- **Route Name**: `api.v1.hr.teams.index`
- **Action**: `Modules\HumanResources\Http\Controllers\GoalsController@teams`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\HumanResources\Http\Resources\HrRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/time-badges`

- **Route Name**: `api.v1.hr.time-badges.store`
- **Action**: `Modules\HumanResources\Http\Controllers\TimeClockDetailsController@storeBadge`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\SaveTimeBadgeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `employee_id`: `['required', 'uuid']`
    - `badge_code`: `['required', 'string', 'max:120']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\HumanResources\Http\Resources\HrRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/time-bank/adjustments`

- **Route Name**: `api.v1.hr.time-bank.adjust`
- **Action**: `Modules\HumanResources\Http\Controllers\TimeBankController@adjust`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\TimeBank\AdjustTimeBankRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `employee_id`: `['required', 'uuid']`
    - `minutes`: `['required', 'integer', 'not_in:0', 'between:-100000,100000']`
    - `date`: `['sometimes', 'date_format:Y-m-d']`
    - `reason`: `['required', 'string', 'min:3', 'max:1000']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\HumanResources\Http\Resources\TimeBankEntryResource`
  - `id`: `$entry->id`
  - `employee_id`: `$entry->user_id`
  - `entry_type`: `$entry->entry_type`
  - `minutes`: `$entry->minutes`
  - `hours`: `round($entry->minutes / 60, 2)`
  - `effective_date`: `$entry->effective_date->toDateString()`
  - `expires_on`: `$entry->expires_on?->toDateString()`
  - `source_key`: `$entry->source_key`
  - `capped_minutes`: `$entry->capped_minutes`
  - `reason`: `$entry->reason`
  - `actor_id`: `$entry->actor_id`
  - `actor_name`: `$entry->actor_name`
  - `created_at`: `$entry->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', TimeClockEvent::class`
- **Service / Action Calls**: `$this->bank->adjust()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/time-bank/balance`

- **Route Name**: `api.v1.hr.time-bank.balance`
- **Action**: `Modules\HumanResources\Http\Controllers\TimeBankController@balance`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\TimeBank\ListTimeBankRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `employee_id`: `['sometimes', 'uuid']`
    - `from`: `['sometimes', 'date_format:Y-m-d']`
    - `to`: `['sometimes', 'date_format:Y-m-d', 'after_or_equal:from']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(['employee_id' => $employeeId, ...$this->bank->balance($employeeId)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewRecords', [TimeClockEvent::class, $employeeId]`
- **Service / Action Calls**: `$this->bank->balance()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/time-bank/conversions`

- **Route Name**: `api.v1.hr.time-bank.convert`
- **Action**: `Modules\HumanResources\Http\Controllers\TimeBankController@convert`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\TimeBank\ConvertOvertimeTimeBankRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `employee_id`: `['required', 'uuid']`
    - `month`: `['required', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\HumanResources\Http\Resources\TimeBankEntryResource`
  - `id`: `$entry->id`
  - `employee_id`: `$entry->user_id`
  - `entry_type`: `$entry->entry_type`
  - `minutes`: `$entry->minutes`
  - `hours`: `round($entry->minutes / 60, 2)`
  - `effective_date`: `$entry->effective_date->toDateString()`
  - `expires_on`: `$entry->expires_on?->toDateString()`
  - `source_key`: `$entry->source_key`
  - `capped_minutes`: `$entry->capped_minutes`
  - `reason`: `$entry->reason`
  - `actor_id`: `$entry->actor_id`
  - `actor_name`: `$entry->actor_name`
  - `created_at`: `$entry->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', TimeClockEvent::class`
- **Service / Action Calls**: `$this->bank->convertOvertime()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/time-bank/ledger`

- **Route Name**: `api.v1.hr.time-bank.ledger`
- **Action**: `Modules\HumanResources\Http\Controllers\TimeBankController@ledger`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\TimeBank\ListTimeBankRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `employee_id`: `['sometimes', 'uuid']`
    - `from`: `['sometimes', 'date_format:Y-m-d']`
    - `to`: `['sometimes', 'date_format:Y-m-d', 'after_or_equal:from']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\HumanResources\Http\Resources\TimeBankEntryResource`
  - `id`: `$entry->id`
  - `employee_id`: `$entry->user_id`
  - `entry_type`: `$entry->entry_type`
  - `minutes`: `$entry->minutes`
  - `hours`: `round($entry->minutes / 60, 2)`
  - `effective_date`: `$entry->effective_date->toDateString()`
  - `expires_on`: `$entry->expires_on?->toDateString()`
  - `source_key`: `$entry->source_key`
  - `capped_minutes`: `$entry->capped_minutes`
  - `reason`: `$entry->reason`
  - `actor_id`: `$entry->actor_id`
  - `actor_name`: `$entry->actor_name`
  - `created_at`: `$entry->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewRecords', [TimeClockEvent::class, $employeeId]`
- **Service / Action Calls**: `$this->bank->ledger()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/time-bank/opening-balance`

- **Route Name**: `api.v1.hr.time-bank.opening`
- **Action**: `Modules\HumanResources\Http\Controllers\TimeBankController@opening`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\TimeBank\OpeningTimeBankRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `employee_id`: `['required', 'uuid']`
    - `minutes`: `['required', 'integer', 'between:-100000,100000']`
    - `as_of`: `['required', 'date_format:Y-m-d']`
    - `reason`: `['required', 'string', 'min:3', 'max:1000']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\HumanResources\Http\Resources\TimeBankEntryResource`
  - `id`: `$entry->id`
  - `employee_id`: `$entry->user_id`
  - `entry_type`: `$entry->entry_type`
  - `minutes`: `$entry->minutes`
  - `hours`: `round($entry->minutes / 60, 2)`
  - `effective_date`: `$entry->effective_date->toDateString()`
  - `expires_on`: `$entry->expires_on?->toDateString()`
  - `source_key`: `$entry->source_key`
  - `capped_minutes`: `$entry->capped_minutes`
  - `reason`: `$entry->reason`
  - `actor_id`: `$entry->actor_id`
  - `actor_name`: `$entry->actor_name`
  - `created_at`: `$entry->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', TimeClockEvent::class`
- **Service / Action Calls**: `$this->bank->openingBalance()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/hr/time-bank/settings/{employeeId}`

- **Route Name**: `api.v1.hr.time-bank.settings`
- **Action**: `Modules\HumanResources\Http\Controllers\TimeBankController@settings`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `employeeId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\TimeBank\TimeBankSettingsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `cap_minutes`: `['present', 'nullable', 'integer', 'min:0', 'max:1000000']`
    - `expiry_months`: `['present', 'nullable', 'integer', 'min:1', 'max:120']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse(['employee_id' => $employeeId, ...$this->bank->balance($employeeId)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', TimeClockEvent::class`
- **Service / Action Calls**: `$this->bank->saveSettings()`, `$this->bank->balance()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/time-bank/time-off`

- **Route Name**: `api.v1.hr.time-bank.time-off`
- **Action**: `Modules\HumanResources\Http\Controllers\TimeBankController@timeOff`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\TimeBank\TimeOffTimeBankRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `employee_id`: `['required', 'uuid']`
    - `date`: `['required', 'date_format:Y-m-d']`
    - `minutes`: `['required', 'integer', 'min:1', 'max:100000']`
    - `reason`: `['sometimes', 'nullable', 'string', 'max:1000']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\HumanResources\Http\Resources\TimeBankEntryResource`
  - `id`: `$entry->id`
  - `employee_id`: `$entry->user_id`
  - `entry_type`: `$entry->entry_type`
  - `minutes`: `$entry->minutes`
  - `hours`: `round($entry->minutes / 60, 2)`
  - `effective_date`: `$entry->effective_date->toDateString()`
  - `expires_on`: `$entry->expires_on?->toDateString()`
  - `source_key`: `$entry->source_key`
  - `capped_minutes`: `$entry->capped_minutes`
  - `reason`: `$entry->reason`
  - `actor_id`: `$entry->actor_id`
  - `actor_name`: `$entry->actor_name`
  - `created_at`: `$entry->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', TimeClockEvent::class`
- **Service / Action Calls**: `$this->bank->takeTimeOff()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/time-closings`

- **Route Name**: `api.v1.hr.time-closings.index`
- **Action**: `Modules\HumanResources\Http\Controllers\WorkingTimeRulesController@closings`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `year`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Illuminate\Http\Resources\Json\JsonResource`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/time-closings`

- **Route Name**: `api.v1.hr.time-closings.store`
- **Action**: `Modules\HumanResources\Http\Controllers\WorkingTimeRulesController@close`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\CloseTimePeriodRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `year`: `['required', 'integer', 'between:2000,2100']`
    - `month`: `['required', 'integer', 'between:1,12']`
    - `transfer_to_payroll`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->closings->close($actor, (int) $request->validated('year'), (int) $request->validated('month'), (bool) $request->validated('transfer_to_payroll', false))], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->closings->close()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/time-closings/{id}/reopen`

- **Route Name**: `api.v1.hr.time-closings.reopen`
- **Action**: `Modules\HumanResources\Http\Controllers\WorkingTimeRulesController@reopen`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\ReasonRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['required', 'string', 'min:3', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $this->closings->reopen($actor, TimePeriodClosing::query()->findOrFail($id), (string) $request->validated('reason'))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->closings->reopen()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/time-closings/{year}/{month}/transfer-to-payroll`

- **Route Name**: `api.v1.hr.time-closings.transfer-to-payroll`
- **Action**: `Modules\HumanResources\Http\Controllers\WorkingTimeRulesController@transferToPayroll`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `year`, `month`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->payrollTransfer->transfer($year, $month, $actor)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->payrollTransfer->transfer()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/time/audit`

- **Route Name**: `api.v1.hr.time.audit`
- **Action**: `Modules\HumanResources\Http\Controllers\TimeTrackingController@audit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\ListTimeRecordsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `employee_id`: `['nullable', 'uuid']`
    - `from`: `['nullable', 'date_format:Y-m-d']`
    - `to`: `['nullable', 'date_format:Y-m-d', Rule::when($this->filled('from'), 'after_or_equal:from')]`
    - `include_deleted`: `['nullable', 'boolean']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:200']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\HumanResources\Http\Resources\TimeAuditEntryResource`
  - `id`: `$this->id`
  - `employee_id`: `$this->user_id`
  - `entity_type`: `$this->entity_type`
  - `entity_id`: `$this->entity_id`
  - `action`: `$this->action`
  - `before`: `$this->before_values`
  - `after`: `$this->after_values`
  - `reason`: `$this->reason`
  - `actor_id`: `$this->actor_id`
  - `actor_name`: `$this->actor_name`
  - `occurred_at`: `SwissWorkingTimeRules::toLocal(Carbon::parse((string) $this->occurred_at))->toIso8601String()`
  - `record_hash`: `$this->record_hash`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAudit', [TimeAuditEntry::class, $employeeId]`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($employeeId === null && !$isManager)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/time/compliance-alerts`

- **Route Name**: `api.v1.hr.time.compliance-alerts`
- **Action**: `Modules\HumanResources\Http\Controllers\TimeTrackingController@complianceAlerts`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `jurisdiction`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\TimeReportRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `employee_id`: `['nullable', 'uuid']`
    - `from`: `['required', 'date_format:Y-m-d']`
    - `to`: `['bail', 'required', 'date_format:Y-m-d', 'after_or_equal:from', function (string $attribute, mixed $value, Closure $fail): void {
    $from = CarbonImmutable::createFromFormat('Y-m-d', (string) $this->input('from'));
    if ($from !== null && $from->diffInDays(CarbonImmutable::createFromFormat('Y-m-d', (string) $value), true) >= self::MAXIMUM_PERIOD_DAYS) {
        $fail('Il periodo non può superare un anno.');
    }
}]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $alerts])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', TimeClockEvent::class`
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($jurisdiction === 'IT')`
  - Branch: `else (ramo negativo di `$jurisdiction === 'IT'`)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/hr/time/daily-records`

- **Route Name**: `api.v1.hr.time.daily-records.save`
- **Action**: `Modules\HumanResources\Http\Controllers\TimeTrackingController@saveDailyRecord`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\SaveTimeDailyRecordRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `employee_id`: `['nullable', 'uuid']`
    - `date`: `['bail', 'required', 'date_format:Y-m-d', static function (string $attribute, mixed $value, Closure $fail): void {
    if ((string) $value > CarbonImmutable::now(SwissWorkingTimeRules::TIMEZONE)->format('Y-m-d')) {
        $fail('Non si possono registrare giorni futuri.');
    }
}]`
    - `worked_minutes`: `['required', 'integer', 'between:0,1440']`
    - `start_time`: `['nullable', 'date']`
    - `end_time`: `['bail', 'nullable', 'date', function (string $attribute, mixed $value, Closure $fail): void {
    $start = $this->input('start_time');
    if (is_string($start) && strtotime($start) !== false && SwissWorkingTimeRules::parseLocal((string) $value) <= SwissWorkingTimeRules::parseLocal($start)) {
        $fail("La fine deve seguire l'inizio.");
    }
}]`
    - `note`: `['nullable', 'string', 'max:1000']`
    - `work_location`: `['nullable', Rule::enum(WorkLocation::class)]`
    - `work_location_note`: `['nullable', 'string', 'max:255']`
    - `reason`: `['nullable', 'string', 'min:3', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\HumanResources\Http\Resources\TimeDailyRecordResource`
  - `id`: `$this->id`
  - `employee_id`: `$this->user_id`
  - `__spread_2__`: `$this->auditValues()`
  - `work_location`: `$this->resource->work_location?->value`
  - `work_location_note`: `$this->resource->work_location_note`
  - `created_by`: `$this->created_by`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'saveDailyRecord', [TimeDailyRecord::class, $employeeId]`
- **Service / Action Calls**: `$this->records->saveDailyRecord()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/time/events`

- **Route Name**: `api.v1.hr.time.events.index`
- **Action**: `Modules\HumanResources\Http\Controllers\TimeTrackingController@events`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `include_deleted`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\ListTimeRecordsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `employee_id`: `['nullable', 'uuid']`
    - `from`: `['nullable', 'date_format:Y-m-d']`
    - `to`: `['nullable', 'date_format:Y-m-d', Rule::when($this->filled('from'), 'after_or_equal:from')]`
    - `include_deleted`: `['nullable', 'boolean']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:200']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\HumanResources\Http\Resources\TimeClockEventResource`
  - `id`: `$this->id`
  - `employee_id`: `$this->user_id`
  - `occurred_at`: `SwissWorkingTimeRules::toLocal($this->occurred_at)->toIso8601String()`
  - `event_type`: `$this->event_type->value`
  - `source`: `$this->source->value`
  - `note`: `$this->note`
  - `work_location`: `$this->work_location?->value`
  - `work_location_note`: `$this->work_location_note`
  - `created_by`: `$this->created_by`
  - `deleted_at`: `$this->deleted_at?->toIso8601String()`
  - `deleted_by`: `$this->deleted_by`
  - `deletion_reason`: `$this->deletion_reason`
  - `source_device`: `$this->source_device`
  - `amended_from_id`: `$this->amended_from_id`
  - `has_gps`: `$this->gps_lat !== null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewRecords', [TimeClockEvent::class, $employeeId]`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/time/events`

- **Route Name**: `api.v1.hr.time.events.store`
- **Action**: `Modules\HumanResources\Http\Controllers\TimeTrackingController@storeEvent`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\StoreTimeEventRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `employee_id`: `['nullable', 'uuid']`
    - `event_type`: `['required', Rule::enum(TimeEventType::class)]`
    - `source`: `['nullable', Rule::enum(TimeRecordSource::class)]`
    - `occurred_at`: `['bail', 'nullable', 'date', CorrectTimeEventRequest::notInTheFuture()]`
    - `note`: `['nullable', 'string', 'max:1000']`
    - `work_location`: `['nullable', Rule::enum(WorkLocation::class)]`
    - `work_location_note`: `['nullable', 'string', 'max:255']`
    - `gps_lat`: `['nullable', 'numeric', 'between:-90,90']`
    - `gps_lng`: `['nullable', 'numeric', 'between:-180,180']`
    - `gps_accuracy_meters`: `['nullable', 'numeric', 'min:0']`
    - `reason`: `[Rule::requiredIf(fn(): bool => $this->filled('occurred_at') || $this->filled('employee_id') && $this->input('employee_id') !== (string) $this->user()?->id), 'nullable', 'string', 'min:3', 'max:1000']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\HumanResources\Http\Resources\TimeClockEventResource`
  - `id`: `$this->id`
  - `employee_id`: `$this->user_id`
  - `occurred_at`: `SwissWorkingTimeRules::toLocal($this->occurred_at)->toIso8601String()`
  - `event_type`: `$this->event_type->value`
  - `source`: `$this->source->value`
  - `note`: `$this->note`
  - `work_location`: `$this->work_location?->value`
  - `work_location_note`: `$this->work_location_note`
  - `created_by`: `$this->created_by`
  - `deleted_at`: `$this->deleted_at?->toIso8601String()`
  - `deleted_by`: `$this->deleted_by`
  - `deletion_reason`: `$this->deletion_reason`
  - `source_device`: `$this->source_device`
  - `amended_from_id`: `$this->amended_from_id`
  - `has_gps`: `$this->gps_lat !== null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', TimeClockEvent::class`
- **Service / Action Calls**: `$this->records->clock()`, `$this->records->record()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($employeeId === (string) $actor->id && $occurredAt === null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PATCH /api/v1/hr/time/events/{id}`

- **Route Name**: `api.v1.hr.time.events.correct`
- **Action**: `Modules\HumanResources\Http\Controllers\TimeTrackingController@correctEvent`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\CorrectTimeEventRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `occurred_at`: `['bail', 'sometimes', 'required', 'date', self::notInTheFuture()]`
    - `event_type`: `['sometimes', 'required', Rule::enum(TimeEventType::class)]`
    - `source`: `['sometimes', 'required', Rule::enum(TimeRecordSource::class)]`
    - `note`: `['sometimes', 'nullable', 'string', 'max:1000']`
    - `work_location`: `['sometimes', 'nullable', Rule::enum(WorkLocation::class)]`
    - `work_location_note`: `['sometimes', 'nullable', 'string', 'max:255']`
    - `reason`: `['required', 'string', 'min:3', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\HumanResources\Http\Resources\TimeClockEventResource`
  - `id`: `$this->id`
  - `employee_id`: `$this->user_id`
  - `occurred_at`: `SwissWorkingTimeRules::toLocal($this->occurred_at)->toIso8601String()`
  - `event_type`: `$this->event_type->value`
  - `source`: `$this->source->value`
  - `note`: `$this->note`
  - `work_location`: `$this->work_location?->value`
  - `work_location_note`: `$this->work_location_note`
  - `created_by`: `$this->created_by`
  - `deleted_at`: `$this->deleted_at?->toIso8601String()`
  - `deleted_by`: `$this->deleted_by`
  - `deletion_reason`: `$this->deletion_reason`
  - `source_device`: `$this->source_device`
  - `amended_from_id`: `$this->amended_from_id`
  - `has_gps`: `$this->gps_lat !== null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', TimeClockEvent::class`
- **Service / Action Calls**: `$this->records->correct()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->has('occurred_at'))`
  - Branch: `if ($request->has('event_type'))`
  - Branch: `if ($request->has('note'))`
  - Branch: `if ($request->has('work_location'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/hr/time/events/{id}`

- **Route Name**: `api.v1.hr.time.events.destroy`
- **Action**: `Modules\HumanResources\Http\Controllers\TimeTrackingController@destroyEvent`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\DeleteTimeEventRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['required', 'string', 'min:3', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\HumanResources\Http\Resources\TimeClockEventResource`
  - `id`: `$this->id`
  - `employee_id`: `$this->user_id`
  - `occurred_at`: `SwissWorkingTimeRules::toLocal($this->occurred_at)->toIso8601String()`
  - `event_type`: `$this->event_type->value`
  - `source`: `$this->source->value`
  - `note`: `$this->note`
  - `work_location`: `$this->work_location?->value`
  - `work_location_note`: `$this->work_location_note`
  - `created_by`: `$this->created_by`
  - `deleted_at`: `$this->deleted_at?->toIso8601String()`
  - `deleted_by`: `$this->deleted_by`
  - `deletion_reason`: `$this->deletion_reason`
  - `source_device`: `$this->source_device`
  - `amended_from_id`: `$this->amended_from_id`
  - `has_gps`: `$this->gps_lat !== null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', TimeClockEvent::class`
- **Service / Action Calls**: `$this->records->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/time/export`

- **Route Name**: `api.v1.hr.time.export`
- **Action**: `Modules\HumanResources\Http\Controllers\TimeTrackingController@exportLegal`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\LegalExportRequest`
  - **Regole**:
    - `employee_id`: `['nullable', 'uuid']`
    - `from`: `['required', 'date_format:Y-m-d']`
    - `to`: `['required', 'date_format:Y-m-d', 'after_or_equal:from']`
    - `format`: `['required', 'in:lul_csv,seco_csv']`
    - `jurisdiction`: `['required', 'in:IT,CH']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', TimeClockEvent::class`
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`, `$this->lulExport->generate()`, `$this->secoExport->generate()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($employeeId !== null)`
  - Branch: `match ($format) => 'lul_csv'`
  - Branch: `match ($format) => 'seco_csv'`
  - Branch: `match ($format) => default`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/time/holidays`

- **Route Name**: `api.v1.hr.time.holidays`
- **Action**: `Modules\HumanResources\Http\Controllers\TimeTrackingController@holidays`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\TimeHolidaysRequest`
  - `authorize()`: `return true;`
  - `prepareForValidation()`: `if (is_string($this->input('canton'))) {
    $this->merge(['canton' => strtoupper(trim($this->input('canton')))]);
}`
  - **Regole**:
    - `canton`: `['nullable', Rule::in(SwissHolidayCalendar::CANTONS)]`
    - `year`: `['nullable', 'integer', 'between:1900,2200']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => array_map(static fn(HolidayEntry $holiday): array => ['date' => $holiday->date, 'name' => $holiday->name, 'day_fraction' => (float) $holiday->dayFraction], $this->calculator->holidays($canton, $year))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->calculator->holidays()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/time/meal-bookings`

- **Route Name**: `api.v1.hr.time.meal-bookings.index`
- **Action**: `Modules\HumanResources\Http\Controllers\TimeClockDetailsController@mealBookings`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\TimeReportRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `employee_id`: `['nullable', 'uuid']`
    - `from`: `['required', 'date_format:Y-m-d']`
    - `to`: `['bail', 'required', 'date_format:Y-m-d', 'after_or_equal:from', function (string $attribute, mixed $value, Closure $fail): void {
    $from = CarbonImmutable::createFromFormat('Y-m-d', (string) $this->input('from'));
    if ($from !== null && $from->diffInDays(CarbonImmutable::createFromFormat('Y-m-d', (string) $value), true) >= self::MAXIMUM_PERIOD_DAYS) {
        $fail('Il periodo non può superare un anno.');
    }
}]`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\HumanResources\Http\Resources\HrRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewRecords', [TimeClockEvent::class, $employeeId]`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/time/meal-bookings`

- **Route Name**: `api.v1.hr.time.meal-bookings.store`
- **Action**: `Modules\HumanResources\Http\Controllers\TimeClockDetailsController@storeMealBooking`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\StoreMealBookingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `employee_id`: `['nullable', 'uuid']`
    - `meal_type`: `['required', 'string', 'max:30']`
    - `occurred_at`: `['bail', 'nullable', 'date', CorrectTimeEventRequest::notInTheFuture()]`
    - `source`: `['nullable', Rule::enum(TimeRecordSource::class)]`
    - `note`: `['nullable', 'string', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\HumanResources\Http\Resources\HrRecordResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', TimeClockEvent::class`
- **Service / Action Calls**: `$this->punches->bookMeal()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($employeeId !== (string) $actor->id || $occurredAt !== null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/time/my-shifts`

- **Route Name**: `api.v1.hr.time.my-shifts`
- **Action**: `Modules\HumanResources\Http\Controllers\ShiftPlanningController@myShifts`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\ShiftPeriodRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `from`: `['required', 'date_format:Y-m-d']`
    - `to`: `['required', 'date_format:Y-m-d', 'after_or_equal:from', 'before_or_equal:' . date('Y-m-d', strtotime($this->input('from') . ' +366 days') ?: time())]`
    - `department_id`: `['nullable', 'uuid', TenantScopedRules::exists('hr_departments')]`
    - `employee_ids`: `['sometimes', 'array', 'max:1000']`
    - `employee_ids.*`: `['uuid', TenantScopedRules::exists('hr_employees')]`
    - `canton`: `['nullable', Rule::in(PayrollRules::Cantons)]`
    - `acknowledgement_reason`: `['nullable', 'string', 'min:3', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $shifts->map(static fn(Shift $shift): array => ShiftBoardService::cell($shift))->all()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'type'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/time/night-work-balances`

- **Route Name**: `api.v1.hr.time.night-work-balances`
- **Action**: `Modules\HumanResources\Http\Controllers\WorkingTimeRulesController@nightWorkBalances`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `year`
  - `user_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => TimeNightCompensationBalance::query()->where('year', $year)->when($userId !== '', static fn($q) => $q->where('user_id', $userId))->orderByDesc('ytd_night_shifts')->get()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`, `$this->nightCompensation->evaluateYearToDate()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($userId !== '')`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/time/overtime`

- **Route Name**: `api.v1.hr.time.overtime`
- **Action**: `Modules\HumanResources\Http\Controllers\WorkingTimeRulesController@overtime`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\HrPeriodRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `from`: `['required', 'date_format:Y-m-d']`
    - `to`: `['required', 'date_format:Y-m-d', 'after_or_equal:from', 'before_or_equal:' . date('Y-m-d', strtotime((string) $this->input('from', 'today') . ' +366 days'))]`
    - `department_id`: `['sometimes', 'nullable', 'uuid', TenantScopedRules::exists('hr_departments')]`
    - `employee_id`: `['sometimes', 'nullable', 'uuid', TenantScopedRules::exists('hr_employees')]`
    - `user_id`: `['sometimes', 'nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $this->overtime->calculate($employee, (string) $request->validated('from'), (string) $request->validated('to'))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewRecords', [TimeClockEvent::class, $employeeId]`
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`, `$this->overtime->calculate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/time/payroll-view`

- **Route Name**: `api.v1.hr.time.payroll-view`
- **Action**: `Modules\HumanResources\Http\Controllers\TimeClockDetailsController@payrollView`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\TimeReportRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `employee_id`: `['nullable', 'uuid']`
    - `from`: `['required', 'date_format:Y-m-d']`
    - `to`: `['bail', 'required', 'date_format:Y-m-d', 'after_or_equal:from', function (string $attribute, mixed $value, Closure $fail): void {
    $from = CarbonImmutable::createFromFormat('Y-m-d', (string) $this->input('from'));
    if ($from !== null && $from->diffInDays(CarbonImmutable::createFromFormat('Y-m-d', (string) $value), true) >= self::MAXIMUM_PERIOD_DAYS) {
        $fail('Il periodo non può superare un anno.');
    }
}]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->payrollView->view($this->member($employeeId), (string) $request->validated('from'), (string) $request->validated('to'))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewRecords', [TimeClockEvent::class, $employeeId]`
- **Service / Action Calls**: `$this->payrollView->view()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/time/presence`

- **Route Name**: `api.v1.hr.time.presence`
- **Action**: `Modules\HumanResources\Http\Controllers\TimeClockDetailsController@presence`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $this->presence->current()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', TimeClockEvent::class`
- **Service / Action Calls**: `$this->presence->current()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/time/profiles/{userId}`

- **Route Name**: `api.v1.hr.time.profiles.show`
- **Action**: `Modules\HumanResources\Http\Controllers\TimeTrackingController@profile`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `userId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\HumanResources\Http\Resources\TimeRecordingProfileResource`
  - `employee_id`: `$this->user_id`
  - `is_configured`: `$this->exists`
  - `__spread_2__`: `$this->auditValues()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewRecords', [TimeRecordingProfile::class, $userId]`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/hr/time/profiles/{userId}`

- **Route Name**: `api.v1.hr.time.profiles.save`
- **Action**: `Modules\HumanResources\Http\Controllers\TimeTrackingController@saveProfile`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `userId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\SaveTimeProfileRequest`
  - `authorize()`: `return true;`
  - `prepareForValidation()`: `if (is_string($this->input('canton'))) {
    $this->merge(['canton' => strtoupper(trim($this->input('canton')))]);
}`
  - **Regole**:
    - `mode`: `['required', Rule::enum(TimeRecordingMode::class)]`
    - `agreement_date`: `[Rule::requiredIf($isSimplified || $isWaived), 'nullable', 'date_format:Y-m-d']`
    - `agreement_valid_from`: `[Rule::requiredIf($isSimplified || $isWaived), 'nullable', 'date_format:Y-m-d', Rule::when($this->filled('agreement_date'), 'after_or_equal:agreement_date')]`
    - `agreement_valid_to`: `['nullable', 'date_format:Y-m-d', Rule::when($this->filled('agreement_valid_from'), 'after_or_equal:agreement_valid_from')]`
    - `agreement_basis`: `[Rule::requiredIf($isSimplified), 'nullable', Rule::in(['collective', 'individual'])]`
    - `autonomy_percent`: `[Rule::requiredIf($isSimplified), 'nullable', 'integer', 'between:' . SwissWorkingTimeRules::SIMPLIFIED_MINIMUM_AUTONOMY_PERCENT . ',100']`
    - `collective_agreement_reference`: `[Rule::requiredIf($isWaived), 'nullable', 'string', 'max:120']`
    - `annual_gross_salary`: `[Rule::requiredIf($isWaived), 'nullable', 'numeric', 'decimal:0,2', Rule::when($isWaived, 'gt:' . SwissWorkingTimeRules::WAIVER_MINIMUM_ANNUAL_SALARY)]`
    - `legal_max_weekly_hours`: `['required', 'integer', Rule::in([45, 50])]`
    - `weekly_hours`: `['required', 'numeric', 'decimal:0,2', 'min:0', 'max:168']`
    - `work_days_per_week`: `['required', 'integer', 'between:1,7']`
    - `hire_date`: `['nullable', 'date_format:Y-m-d']`
    - `termination_date`: `['nullable', 'date_format:Y-m-d', Rule::when($this->filled('hire_date'), 'after_or_equal:hire_date')]`
    - `canton`: `['nullable', Rule::in(SwissHolidayCalendar::CANTONS)]`
    - `reason`: `['nullable', 'string', 'min:3', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\HumanResources\Http\Resources\TimeRecordingProfileResource`
  - `employee_id`: `$this->user_id`
  - `is_configured`: `$this->exists`
  - `__spread_2__`: `$this->auditValues()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', TimeRecordingProfile::class`
- **Service / Action Calls**: `$this->records->saveProfile()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/time/punches/import`

- **Route Name**: `api.v1.hr.time.punches.import`
- **Action**: `Modules\HumanResources\Http\Controllers\TimeClockDetailsController@importPunches`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\ImportTimePunchesRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reader_id`: `['required', 'string', 'max:120']`
    - `source`: `['sometimes', Rule::in([TimeRecordSource::Badge->value, TimeRecordSource::Terminal->value])]`
    - `punches`: `['required', 'array', 'min:1', 'max:5000']`
    - `punches.*.external_id`: `['required', 'string', 'max:190']`
    - `punches.*.badge_code`: `['nullable', 'string', 'max:120', 'required_without:punches.*.employee_id']`
    - `punches.*.employee_id`: `['nullable', 'uuid']`
    - `punches.*.occurred_at`: `['required', 'date']`
    - `punches.*.punch_type`: `['required', Rule::in([...array_column(TimeEventType::cases(), 'value'), TimePunchImportService::MealPunch])]`
    - `punches.*.meal_type`: `['nullable', 'string', 'max:30']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->punches->import($this->actor($request), (string) $request->validated('reader_id'), TimeRecordSource::from((string) $request->validated('source', TimeRecordSource::Terminal->value)), $request->validated('punches'))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', TimeClockEvent::class`
- **Service / Action Calls**: `$this->punches->import()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/time/report`

- **Route Name**: `api.v1.hr.time.report`
- **Action**: `Modules\HumanResources\Http\Controllers\TimeTrackingController@report`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\TimeReportRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `employee_id`: `['nullable', 'uuid']`
    - `from`: `['required', 'date_format:Y-m-d']`
    - `to`: `['bail', 'required', 'date_format:Y-m-d', 'after_or_equal:from', function (string $attribute, mixed $value, Closure $fail): void {
    $from = CarbonImmutable::createFromFormat('Y-m-d', (string) $this->input('from'));
    if ($from !== null && $from->diffInDays(CarbonImmutable::createFromFormat('Y-m-d', (string) $value), true) >= self::MAXIMUM_PERIOD_DAYS) {
        $fail('Il periodo non può superare un anno.');
    }
}]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => [...$report->toArray(), 'work_location_days' => $this->locations->daysByLocation($employeeId, (string) $request->validated('from'), (string) $request->validated('to'))]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewRecords', [TimeClockEvent::class, $employeeId]`
- **Service / Action Calls**: `$this->calculator->evaluate()`, `$this->locations->daysByLocation()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/time/verify-integrity`

- **Route Name**: `api.v1.hr.time.verify-integrity`
- **Action**: `Modules\HumanResources\Http\Controllers\TimeTrackingController@verifyIntegrity`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\ListTimeRecordsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `employee_id`: `['nullable', 'uuid']`
    - `from`: `['nullable', 'date_format:Y-m-d']`
    - `to`: `['nullable', 'date_format:Y-m-d', Rule::when($this->filled('from'), 'after_or_equal:from')]`
    - `include_deleted`: `['nullable', 'boolean']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:200']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $result->toArray()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAudit', [TimeAuditEntry::class, null]`
- **Service / Action Calls**: `$this->hashChain->verify()`, `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/timesheets`

- **Route Name**: `api.v1.hr.timesheets.index`
- **Action**: `Modules\HumanResources\Http\Controllers\LeaveAndTimeController@timesheets`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\HumanResources\Http\Resources\TimesheetResource`
  - `id`: `$this->id`
  - `timesheet_number`: `$this->timesheet_number`
  - `employee_id`: `$this->employee_id`
  - `employee_name`: `$this->whenLoaded('employee', fn() => $this->employee?->full_name)`
  - `project_id`: `$this->project_id`
  - `work_date`: `$this->work_date->format('Y-m-d')`
  - `regular_hours`: `(float) $this->regular_hours`
  - `overtime_hours`: `(float) $this->overtime_hours`
  - `total_hours`: `(float) $this->total_hours`
  - `billable_hours`: `(float) $this->billable_hours`
  - `hourly_cost_rate`: `(float) $this->hourly_cost_rate`
  - `total_labor_cost`: `(float) $this->total_labor_cost`
  - `status`: `$this->status`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'employee:id,full_name'`
- **Service / Action Calls**: `$this->tenantContext->getTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/timesheets`

- **Route Name**: `api.v1.hr.timesheets.store`
- **Action**: `Modules\HumanResources\Http\Controllers\LeaveAndTimeController@submitTimesheet`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `employee_id`
  - `work_date`
  - `regular_hours`
  - `overtime_hours` (default: `0.0`)
  - `billable_hours` (default: `0.0`)
  - `project_id`
  - `task_id`
  - `cost_center_id`
  - `description`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\SubmitTimesheetRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `employee_id`: `['required', 'uuid']`
    - `work_date`: `['required', 'date']`
    - `regular_hours`: `['required', 'numeric', 'min:0', 'max:24']`
    - `overtime_hours`: `['nullable', 'numeric', 'min:0', 'max:24']`
    - `billable_hours`: `['nullable', 'numeric', 'min:0', 'max:24']`
    - `project_id`: `['nullable', 'uuid']`
    - `task_id`: `['nullable', 'uuid']`
    - `cost_center_id`: `['nullable', 'uuid']`
    - `description`: `['nullable', 'string', 'max:1000']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\HumanResources\Http\Resources\TimesheetResource`
  - `id`: `$this->id`
  - `timesheet_number`: `$this->timesheet_number`
  - `employee_id`: `$this->employee_id`
  - `employee_name`: `$this->whenLoaded('employee', fn() => $this->employee?->full_name)`
  - `project_id`: `$this->project_id`
  - `work_date`: `$this->work_date->format('Y-m-d')`
  - `regular_hours`: `(float) $this->regular_hours`
  - `overtime_hours`: `(float) $this->overtime_hours`
  - `total_hours`: `(float) $this->total_hours`
  - `billable_hours`: `(float) $this->billable_hours`
  - `hourly_cost_rate`: `(float) $this->hourly_cost_rate`
  - `total_labor_cost`: `(float) $this->total_labor_cost`
  - `status`: `$this->status`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`, `$this->leaveAndTimeService->submitTimesheet()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/timesheets/{id}/approve`

- **Route Name**: `api.v1.hr.timesheets.approve`
- **Action**: `Modules\HumanResources\Http\Controllers\LeaveAndTimeController@approveTimesheet`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\HumanResources\Http\Resources\TimesheetResource`
  - `id`: `$this->id`
  - `timesheet_number`: `$this->timesheet_number`
  - `employee_id`: `$this->employee_id`
  - `employee_name`: `$this->whenLoaded('employee', fn() => $this->employee?->full_name)`
  - `project_id`: `$this->project_id`
  - `work_date`: `$this->work_date->format('Y-m-d')`
  - `regular_hours`: `(float) $this->regular_hours`
  - `overtime_hours`: `(float) $this->overtime_hours`
  - `total_hours`: `(float) $this->total_hours`
  - `billable_hours`: `(float) $this->billable_hours`
  - `hourly_cost_rate`: `(float) $this->hourly_cost_rate`
  - `total_labor_cost`: `(float) $this->total_labor_cost`
  - `status`: `$this->status`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`, `$this->leaveAndTimeService->approveTimesheet()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/training-courses`

- **Route Name**: `api.v1.hr.training-courses.index`
- **Action**: `Modules\HumanResources\Http\Controllers\TalentAndTrainingController@courses`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Illuminate\Http\Resources\Json\JsonResource`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/training-courses`

- **Route Name**: `api.v1.hr.training-courses.store`
- **Action**: `Modules\HumanResources\Http\Controllers\TalentAndTrainingController@storeCourse`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `course_code`
  - `title`
  - `category` (default: `'safety'`)
  - `provider` (default: `'Enterprise Academy'`)
  - `duration_hours` (default: `8.0`)
  - `cost_per_participant` (default: `0.0`)
  - `validity_months` (default: `24`)
  - `is_mandatory_compliance` (default: `false`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 201, 401, 403)
- **Inline Response**: `response()->json(['data' => $course], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/training-records`

- **Route Name**: `api.v1.hr.training-records.index`
- **Action**: `Modules\HumanResources\Http\Controllers\TalentAndTrainingController@trainingRecords`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\HumanResources\Http\Resources\TrainingRecordResource`
  - `id`: `$this->id`
  - `enrollment_number`: `$this->enrollment_number`
  - `employee_id`: `$this->employee_id`
  - `course_id`: `$this->course_id`
  - `status`: `$this->status`
  - `assigned_date`: `$this->assigned_date?->format('Y-m-d')`
  - `completed_date`: `$this->completed_date?->format('Y-m-d')`
  - `score`: `$this->score !== null ? (float) $this->score : null`
  - `cost_amount`: `(float) $this->cost_amount`
  - `certificate_issued`: `(bool) $this->certificate_issued`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/training-records`

- **Route Name**: `api.v1.hr.training-records.store`
- **Action**: `Modules\HumanResources\Http\Controllers\TalentAndTrainingController@assignTraining`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `employee_id`
  - `course_id`
  - `scheduled_date`
  - `override_cost`
  - `notes`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\AssignTrainingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `employee_id`: `['required', 'uuid']`
    - `course_id`: `['required', 'uuid']`
    - `scheduled_date`: `['nullable', 'date']`
    - `override_cost`: `['nullable', 'numeric', 'min:0']`
    - `notes`: `['nullable', 'string', 'max:1000']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\HumanResources\Http\Resources\TrainingRecordResource`
  - `id`: `$this->id`
  - `enrollment_number`: `$this->enrollment_number`
  - `employee_id`: `$this->employee_id`
  - `course_id`: `$this->course_id`
  - `status`: `$this->status`
  - `assigned_date`: `$this->assigned_date?->format('Y-m-d')`
  - `completed_date`: `$this->completed_date?->format('Y-m-d')`
  - `score`: `$this->score !== null ? (float) $this->score : null`
  - `cost_amount`: `(float) $this->cost_amount`
  - `certificate_issued`: `(bool) $this->certificate_issued`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`, `$this->trainingService->assignTraining()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hr/training-records/{id}/complete`

- **Route Name**: `api.v1.hr.training-records.complete`
- **Action**: `Modules\HumanResources\Http\Controllers\TalentAndTrainingController@completeTraining`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `score` (default: `100.0`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\HumanResources\Http\Resources\TrainingRecordResource`
  - `id`: `$this->id`
  - `enrollment_number`: `$this->enrollment_number`
  - `employee_id`: `$this->employee_id`
  - `course_id`: `$this->course_id`
  - `status`: `$this->status`
  - `assigned_date`: `$this->assigned_date?->format('Y-m-d')`
  - `completed_date`: `$this->completed_date?->format('Y-m-d')`
  - `score`: `$this->score !== null ? (float) $this->score : null`
  - `cost_amount`: `(float) $this->cost_amount`
  - `certificate_issued`: `(bool) $this->certificate_issued`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`, `$this->trainingService->completeTraining()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/public/careers/{careersSlug}`

- **Route Name**: `api.v1.public.careers.show`
- **Action**: `Modules\HumanResources\Http\Controllers\Recruiting\PublicCareersController@show`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\HumanResources\Http\Middleware\ResolveCareersTenant`

#### Parametri di Route e Query String
- **Route Params**: `careersSlug`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **Inline Response**: `response()->json(['data' => ['company_name' => $this->recruitment->companyName($settings), 'intro' => $settings->localizedText('intro', $locale), 'privacy_notice' => $settings->localizedText('privacy_notice', $locale), 'privacy_policy_url' => $settings->privacy_policy_url, 'consent_text_version' => (string) $settings->consent_text_version, 'available_locales' => $this->availableLocales($settings), 'retention_months' => (int) $settings->retention_default_months]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->recruitment->companyName()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/public/careers/{careersSlug}/feed.json`

- **Route Name**: `api.v1.public.careers.feed.json`
- **Action**: `Modules\HumanResources\Http\Controllers\Recruiting\PublicCareersController@feedJson`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\HumanResources\Http\Middleware\ResolveCareersTenant`

#### Parametri di Route e Query String
- **Route Params**: `careersSlug`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **Inline Response**: `response()->json($this->feedBuilder->jsonFeed($this->settings($request), $this->requestedLocale($request)))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->feedBuilder->jsonFeed()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/public/careers/{careersSlug}/feed.rss`

- **Route Name**: `api.v1.public.careers.feed.rss`
- **Action**: `Modules\HumanResources\Http\Controllers\Recruiting\PublicCareersController@feedRss`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\HumanResources\Http\Middleware\ResolveCareersTenant`

#### Parametri di Route e Query String
- **Route Params**: `careersSlug`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->feedBuilder->rssFeed()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/public/careers/{careersSlug}/jobs`

- **Route Name**: `api.v1.public.careers.jobs.index`
- **Action**: `Modules\HumanResources\Http\Controllers\Recruiting\PublicCareersController@jobs`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\HumanResources\Http\Middleware\ResolveCareersTenant`

#### Parametri di Route e Query String
- **Route Params**: `careersSlug`
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `department_id`
  - `employment_type`
  - `location_site`
  - `search`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->feedBuilder->publicOpeningsQuery()`, `$this->feedBuilder->publicJob()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled('department_id'))`
  - Branch: `if ($request->filled('employment_type'))`
  - Branch: `if ($request->filled('location_site'))`
  - Branch: `if ($request->filled('search'))`
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/public/careers/{careersSlug}/jobs/{id}`

- **Route Name**: `api.v1.public.careers.jobs.show`
- **Action**: `Modules\HumanResources\Http\Controllers\Recruiting\PublicCareersController@job`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\HumanResources\Http\Middleware\ResolveCareersTenant`

#### Parametri di Route e Query String
- **Route Params**: `careersSlug`, `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **Inline Response**: `response()->json(['data' => $this->feedBuilder->publicJob($opening, $this->requestedLocale($request), (string) $settings->careers_slug)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->feedBuilder->publicOpeningsQuery()`, `$this->feedBuilder->publicJob()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/public/careers/{careersSlug}/jobs/{id}/apply`

- **Route Name**: `api.v1.public.careers.jobs.apply`
- **Action**: `Modules\HumanResources\Http\Controllers\Recruiting\PublicCareersController@apply`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\HumanResources\Http\Middleware\ResolveCareersTenant`, `Illuminate\Routing\Middleware\ThrottleRequests:10,1,careers-apply`

#### Parametri di Route e Query String
- **Route Params**: `careersSlug`, `id`
- **Query/Input Estratti**:
  - `locale`
  - `first_name`
  - `last_name`
  - `email`
  - `consent_text_version`
  - `phone`
  - `cover_letter`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HumanResources\Http\Requests\Recruiting\PublicApplyRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `first_name`: `['required', 'string', 'max:100']`
    - `last_name`: `['required', 'string', 'max:100']`
    - `email`: `['required', 'email', 'max:180']`
    - `phone`: `['nullable', 'string', 'max:50']`
    - `cover_letter`: `['nullable', 'string', 'max:20000']`
    - `locale`: `['required', 'string', Rule::in(RecruitingLocale::values())]`
    - `consent_accepted`: `['required', 'accepted']`
    - `consent_text_version`: `['required', 'string', Rule::in([$currentVersion])]`
    - `cv`: `['required', 'file', 'mimes:pdf,doc,docx', 'max:' . (int) config('recruiting.cv_max_kilobytes', 5120)]`
    - `website`: `['prohibited']`

#### Response Schema (Status: 200, 201, 404, 422)
- **Inline Response**: `response()->json(['data' => ['reference' => (string) $application->reference, 'message' => RecruitingDefaults::applicationReceivedMessage($locale)]], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->feedBuilder->publicOpeningsQuery()`, `$this->submitApplication->execute()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

