# Modulo: PAYROLL

Totale endpoint: **117**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/employees/{employeeId}/frontier-profile` | `api.v1.frontier.profile.show` | `Modules\Payroll\Http\Controllers\FrontierCrossBorderController@showProfile` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll, Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun` |
| `PUT` | `/api/v1/employees/{employeeId}/frontier-profile` | `api.v1.frontier.profile.save` | `Modules\Payroll\Http\Controllers\FrontierCrossBorderController@saveProfile` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll, Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun` |
| `GET|HEAD` | `/api/v1/frontier-workers/border-municipalities` | `api.v1.frontier.municipalities.index` | `Modules\Payroll\Http\Controllers\FrontierCrossBorderController@municipalities` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll, Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun` |
| `POST` | `/api/v1/frontier-workers/border-municipalities` | `api.v1.frontier.municipalities.save` | `Modules\Payroll\Http\Controllers\FrontierCrossBorderController@saveMunicipality` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll, Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun` |
| `GET|HEAD` | `/api/v1/frontier-workers/municipal-compensation` | `api.v1.frontier.municipal-compensation.show` | `Modules\Payroll\Http\Controllers\FrontierCrossBorderController@municipalCompensation` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll, Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun` |
| `GET|HEAD` | `/api/v1/frontier-workers/municipal-compensation-export` | `api.v1.frontier.municipal-compensation.export` | `Modules\Payroll\Http\Controllers\FrontierCrossBorderController@municipalCompensationExport` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll, Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun` |
| `POST` | `/api/v1/frontier-workers/tax-simulations/art165` | `api.v1.frontier.tax-simulations.art165` | `Modules\Payroll\Http\Controllers\FrontierCrossBorderController@simulate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll, Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun` |
| `GET|HEAD` | `/api/v1/frontier-workers/telework-dashboard` | `api.v1.frontier.telework.dashboard` | `Modules\Payroll\Http\Controllers\FrontierCrossBorderController@dashboard` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll, Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun` |
| `GET|HEAD` | `/api/v1/frontier-workers/{employeeId}/attendance-attestation` | `api.v1.frontier.attestation.show` | `Modules\Payroll\Http\Controllers\FrontierCrossBorderController@attestation` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll, Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun` |
| `GET|HEAD` | `/api/v1/frontier-workers/{employeeId}/attendance-attestation/pdf` | `api.v1.frontier.attestation.pdf` | `Modules\Payroll\Http\Controllers\FrontierCrossBorderController@attestationPdf` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll, Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun` |
| `GET|HEAD` | `/api/v1/frontier-workers/{employeeId}/payslips/{payslipId}/cross-border-breakdown` | `api.v1.frontier.payslips.breakdown` | `Modules\Payroll\Http\Controllers\FrontierCrossBorderController@payslipBreakdown` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll, Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun` |
| `GET|HEAD` | `/api/v1/frontier-workers/{employeeId}/salary-certificate` | `api.v1.frontier.certificate.show` | `Modules\Payroll\Http\Controllers\FrontierCrossBorderController@certificate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll, Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun` |
| `GET|HEAD` | `/api/v1/frontier-workers/{employeeId}/salary-certificate/pdf` | `api.v1.frontier.certificate.pdf` | `Modules\Payroll\Http\Controllers\FrontierCrossBorderController@certificatePdf` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll, Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun` |
| `GET|HEAD` | `/api/v1/frontier-workers/{employeeId}/tax-statement-art165` | `api.v1.frontier.statement.show` | `Modules\Payroll\Http\Controllers\FrontierCrossBorderController@statement` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll, Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun` |
| `POST` | `/api/v1/frontier-workers/{employeeId}/tax-statement-art165` | `api.v1.frontier.statement.freeze` | `Modules\Payroll\Http\Controllers\FrontierCrossBorderController@freezeStatement` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll, Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun` |
| `GET|HEAD` | `/api/v1/frontier-workers/{employeeId}/tax-statement-art165/pdf` | `api.v1.frontier.statement.pdf` | `Modules\Payroll\Http\Controllers\FrontierCrossBorderController@statementPdf` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll, Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun` |
| `GET|HEAD` | `/api/v1/frontier-workers/{employeeId}/telework-logs` | `api.v1.frontier.telework.logs.index` | `Modules\Payroll\Http\Controllers\FrontierCrossBorderController@logs` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll, Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun` |
| `PUT` | `/api/v1/frontier-workers/{employeeId}/telework-logs` | `api.v1.frontier.telework.logs.save` | `Modules\Payroll\Http\Controllers\FrontierCrossBorderController@saveLogs` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll, Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun` |
| `POST` | `/api/v1/frontier-workers/{employeeId}/telework-logs/import-attendance` | `api.v1.frontier.telework.logs.import-attendance` | `Modules\Payroll\Http\Controllers\FrontierCrossBorderController@importAttendance` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll, Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun` |
| `POST` | `/api/v1/frontier-workers/{employeeId}/telework-notices` | `api.v1.frontier.telework.notices.store` | `Modules\Payroll\Http\Controllers\FrontierCrossBorderController@sendNotice` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll, Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun` |
| `POST` | `/api/v1/frontier-workers/{employeeId}/telework-requests/validate` | `api.v1.frontier.telework.requests.validate` | `Modules\Payroll\Http\Controllers\FrontierCrossBorderController@validateRequest` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll, Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun` |
| `GET|HEAD` | `/api/v1/payroll/absences` | `api.v1.payroll.absences.index` | `Modules\Payroll\Http\Controllers\EmployeePayrollDataController@absences` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll` |
| `POST` | `/api/v1/payroll/absences` | `api.v1.payroll.absences.store` | `Modules\Payroll\Http\Controllers\EmployeePayrollDataController@storeAbsence` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll` |
| `PUT` | `/api/v1/payroll/absences/{id}` | `api.v1.payroll.absences.update` | `Modules\Payroll\Http\Controllers\EmployeePayrollDataController@updateAbsence` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll` |
| `DELETE` | `/api/v1/payroll/absences/{id}` | `api.v1.payroll.absences.destroy` | `Modules\Payroll\Http\Controllers\EmployeePayrollDataController@destroyAbsence` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll` |
| `GET|HEAD` | `/api/v1/payroll/annual-parameters` | `api.v1.payroll.annual-parameters.index` | `Modules\Payroll\Http\Controllers\PayrollLegalTablesController@annualParameters` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll` |
| `PUT` | `/api/v1/payroll/annual-parameters/{country}/{year}` | `api.v1.payroll.annual-parameters.save` | `Modules\Payroll\Http\Controllers\PayrollLegalTablesController@saveAnnualParameters` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll` |
| `GET|HEAD` | `/api/v1/payroll/children` | `api.v1.payroll.children.index` | `Modules\Payroll\Http\Controllers\EmployeePayrollDataController@children` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll` |
| `POST` | `/api/v1/payroll/children` | `api.v1.payroll.children.store` | `Modules\Payroll\Http\Controllers\EmployeePayrollDataController@storeChild` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll` |
| `GET|HEAD` | `/api/v1/payroll/children/allowances` | `api.v1.payroll.children.allowances` | `Modules\Payroll\Http\Controllers\PayrollExtrasController@childAllowances` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll, Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun` |
| `PUT` | `/api/v1/payroll/children/{id}` | `api.v1.payroll.children.update` | `Modules\Payroll\Http\Controllers\EmployeePayrollDataController@updateChild` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll` |
| `DELETE` | `/api/v1/payroll/children/{id}` | `api.v1.payroll.children.destroy` | `Modules\Payroll\Http\Controllers\EmployeePayrollDataController@destroyChild` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll` |
| `GET|HEAD` | `/api/v1/payroll/collective-agreements` | `api.v1.payroll.collective-agreements.index` | `Modules\Payroll\Http\Controllers\CollectiveAgreementController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll` |
| `POST` | `/api/v1/payroll/collective-agreements` | `api.v1.payroll.collective-agreements.store` | `Modules\Payroll\Http\Controllers\CollectiveAgreementController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll` |
| `GET|HEAD` | `/api/v1/payroll/collective-agreements/{id}` | `api.v1.payroll.collective-agreements.show` | `Modules\Payroll\Http\Controllers\CollectiveAgreementController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll` |
| `PUT` | `/api/v1/payroll/collective-agreements/{id}` | `api.v1.payroll.collective-agreements.update` | `Modules\Payroll\Http\Controllers\CollectiveAgreementController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll` |
| `DELETE` | `/api/v1/payroll/collective-agreements/{id}` | `api.v1.payroll.collective-agreements.destroy` | `Modules\Payroll\Http\Controllers\CollectiveAgreementController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll` |
| `POST` | `/api/v1/payroll/collective-agreements/{id}/levels` | `api.v1.payroll.collective-agreements.levels.store` | `Modules\Payroll\Http\Controllers\CollectiveAgreementController@storeLevel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll` |
| `PUT` | `/api/v1/payroll/collective-agreements/{id}/levels/{levelId}` | `api.v1.payroll.collective-agreements.levels.update` | `Modules\Payroll\Http\Controllers\CollectiveAgreementController@updateLevel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll` |
| `DELETE` | `/api/v1/payroll/collective-agreements/{id}/levels/{levelId}` | `api.v1.payroll.collective-agreements.levels.destroy` | `Modules\Payroll\Http\Controllers\CollectiveAgreementController@destroyLevel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll` |
| `GET|HEAD` | `/api/v1/payroll/compliance/permit-alerts` | `api.v1.payroll.compliance.permit-alerts` | `Modules\Payroll\Http\Controllers\PayrollComplianceController@permitAlerts` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll, Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun, App\Http\Middleware\LogSensitiveDataReadAccess:swissdec_exports` |
| `POST` | `/api/v1/payroll/compliance/salary-declaration/validate` | `api.v1.payroll.compliance.salary-declaration.validate` | `Modules\Payroll\Http\Controllers\PayrollComplianceController@validateSalaryDeclaration` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll, Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun, App\Http\Middleware\LogSensitiveDataReadAccess:swissdec_exports` |
| `GET|HEAD` | `/api/v1/payroll/compliance/salary-declaration/xml` | `api.v1.payroll.compliance.salary-declaration.xml` | `Modules\Payroll\Http\Controllers\PayrollComplianceController@salaryDeclarationXml` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll, Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun, App\Http\Middleware\LogSensitiveDataReadAccess:swissdec_exports` |
| `PUT` | `/api/v1/payroll/construction/calendar` | `api.v1.payroll.construction.calendar.save` | `Modules\Payroll\Http\Controllers\ShortTimeController@saveCalendar` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll, Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun` |
| `GET|HEAD` | `/api/v1/payroll/construction/hours` | `api.v1.payroll.construction.hours` | `Modules\Payroll\Http\Controllers\ShortTimeController@constructionHours` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll, Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun` |
| `GET|HEAD` | `/api/v1/payroll/construction/joint-commission-report` | `api.v1.payroll.construction.joint-commission-report` | `Modules\Payroll\Http\Controllers\ShortTimeController@jointCommissionReport` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll, Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun` |
| `POST` | `/api/v1/payroll/construction/parameters` | `api.v1.payroll.construction.parameters.store` | `Modules\Payroll\Http\Controllers\ShortTimeController@storeConstructionParameters` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll, Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun` |
| `GET|HEAD` | `/api/v1/payroll/employee-profiles` | `api.v1.payroll.employee-profiles.index` | `Modules\Payroll\Http\Controllers\EmployeePayrollDataController@profiles` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll, App\Http\Middleware\LogSensitiveDataReadAccess:payroll_employee_profiles` |
| `GET|HEAD` | `/api/v1/payroll/employee-profiles/{employeeId}` | `api.v1.payroll.employee-profiles.show` | `Modules\Payroll\Http\Controllers\EmployeePayrollDataController@showProfile` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll, App\Http\Middleware\LogSensitiveDataReadAccess:payroll_employee_profiles` |
| `PUT` | `/api/v1/payroll/employee-profiles/{employeeId}` | `api.v1.payroll.employee-profiles.save` | `Modules\Payroll\Http\Controllers\EmployeePayrollDataController@saveProfile` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll, App\Http\Middleware\LogSensitiveDataReadAccess:payroll_employee_profiles` |
| `GET|HEAD` | `/api/v1/payroll/exports/cu` | `api.v1.payroll.exports.cu` | `Modules\Payroll\Http\Controllers\PayrollExportController@certificazioneUnica` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll, App\Http\Middleware\LogSensitiveDataReadAccess:swissdec_exports` |
| `GET|HEAD` | `/api/v1/payroll/exports/f24` | `api.v1.payroll.exports.f24` | `Modules\Payroll\Http\Controllers\PayrollExportController@f24` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll, App\Http\Middleware\LogSensitiveDataReadAccess:swissdec_exports` |
| `GET|HEAD` | `/api/v1/payroll/exports/frontier-exchange` | `api.v1.payroll.exports.frontier-exchange` | `Modules\Payroll\Http\Controllers\PayrollComplianceController@exportFrontierExchange` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll, Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun` |
| `GET|HEAD` | `/api/v1/payroll/exports/joint-commission-report` | `api.v1.payroll.exports.joint-commission-report` | `Modules\Payroll\Http\Controllers\ShortTimeController@exportJointCommissionReport` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll, Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun` |
| `GET|HEAD` | `/api/v1/payroll/exports/salary-declaration` | `api.v1.payroll.exports.salary-declaration` | `Modules\Payroll\Http\Controllers\PayrollExportController@salaryDeclaration` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll, App\Http\Middleware\LogSensitiveDataReadAccess:swissdec_exports` |
| `GET|HEAD` | `/api/v1/payroll/exports/uniemens` | `api.v1.payroll.exports.uniemens` | `Modules\Payroll\Http\Controllers\PayrollExportController@uniEmens` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll, App\Http\Middleware\LogSensitiveDataReadAccess:swissdec_exports` |
| `GET|HEAD` | `/api/v1/payroll/exports/withholding-statement` | `api.v1.payroll.exports.withholding-statement` | `Modules\Payroll\Http\Controllers\PayrollComplianceController@exportWithholdingStatement` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll, Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun` |
| `GET|HEAD` | `/api/v1/payroll/family-allowance-rates` | `api.v1.payroll.family-allowance-rates.index` | `Modules\Payroll\Http\Controllers\PayrollLegalTablesController@familyAllowanceRates` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll` |
| `POST` | `/api/v1/payroll/family-allowance-rates` | `api.v1.payroll.family-allowance-rates.store` | `Modules\Payroll\Http\Controllers\PayrollLegalTablesController@storeFamilyAllowanceRate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll` |
| `PUT` | `/api/v1/payroll/family-allowance-rates/{id}` | `api.v1.payroll.family-allowance-rates.update` | `Modules\Payroll\Http\Controllers\PayrollLegalTablesController@updateFamilyAllowanceRate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll` |
| `DELETE` | `/api/v1/payroll/family-allowance-rates/{id}` | `api.v1.payroll.family-allowance-rates.destroy` | `Modules\Payroll\Http\Controllers\PayrollLegalTablesController@destroyFamilyAllowanceRate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll` |
| `GET|HEAD` | `/api/v1/payroll/frontier-workers` | `api.v1.payroll.frontier-workers.index` | `Modules\Payroll\Http\Controllers\PayrollComplianceController@frontierWorkers` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll, Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun` |
| `PUT` | `/api/v1/payroll/frontier-workers/{employeeId}/nights` | `api.v1.payroll.frontier-workers.nights` | `Modules\Payroll\Http\Controllers\PayrollComplianceController@saveFrontierNights` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll, Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun` |
| `POST` | `/api/v1/payroll/hiring-simulations` | `api.v1.payroll.hiring-simulations.store` | `Modules\Payroll\Http\Controllers\PayrollExtrasController@simulateHiring` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll,read, Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun` |
| `GET|HEAD` | `/api/v1/payroll/inputs` | `api.v1.payroll.inputs.index` | `Modules\Payroll\Http\Controllers\EmployeePayrollDataController@inputs` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll` |
| `POST` | `/api/v1/payroll/inputs` | `api.v1.payroll.inputs.store` | `Modules\Payroll\Http\Controllers\EmployeePayrollDataController@storeInput` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll` |
| `PUT` | `/api/v1/payroll/inputs/{id}` | `api.v1.payroll.inputs.update` | `Modules\Payroll\Http\Controllers\EmployeePayrollDataController@updateInput` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll` |
| `DELETE` | `/api/v1/payroll/inputs/{id}` | `api.v1.payroll.inputs.destroy` | `Modules\Payroll\Http\Controllers\EmployeePayrollDataController@destroyInput` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll` |
| `GET|HEAD` | `/api/v1/payroll/legal-parameters` | `api.v1.payroll.legal-parameters.index` | `Modules\Payroll\Http\Controllers\PayrollComplianceController@legalParameters` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll, Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun` |
| `PUT` | `/api/v1/payroll/legal-parameters/{topic}/{year}` | `api.v1.payroll.legal-parameters.save` | `Modules\Payroll\Http\Controllers\PayrollComplianceController@saveLegalParameters` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll, Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun` |
| `GET|HEAD` | `/api/v1/payroll/payslips` | `api.v1.payroll.payslips.index` | `Modules\Payroll\Http\Controllers\PayslipController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, App\Http\Middleware\LogSensitiveDataReadAccess:payroll_payslips` |
| `GET|HEAD` | `/api/v1/payroll/payslips/{id}` | `api.v1.payroll.payslips.show` | `Modules\Payroll\Http\Controllers\PayslipController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, App\Http\Middleware\LogSensitiveDataReadAccess:payroll_payslips, App\Http\Middleware\AuditSensitiveAccess:Payslip,VIEWED` |
| `GET|HEAD` | `/api/v1/payroll/payslips/{id}/pdf` | `api.v1.payroll.payslips.pdf` | `Modules\Payroll\Http\Controllers\PayslipController@pdf` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, App\Http\Middleware\LogSensitiveDataReadAccess:payroll_payslips, App\Http\Middleware\AuditSensitiveAccess:Payslip,EXPORTED,pdf` |
| `GET|HEAD` | `/api/v1/payroll/reports/labour-cost` | `api.v1.payroll.reports.labour-cost` | `Modules\Payroll\Http\Controllers\PayrollExtrasController@labourCost` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll, Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun` |
| `GET|HEAD` | `/api/v1/payroll/reports/year-end` | `api.v1.payroll.reports.year-end` | `Modules\Payroll\Http\Controllers\PayrollReportController@yearEnd` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll` |
| `GET|HEAD` | `/api/v1/payroll/runs` | `api.v1.payroll.runs.index` | `Modules\Payroll\Http\Controllers\PayrollRunController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll` |
| `POST` | `/api/v1/payroll/runs/calculate` | `api.v1.payroll.runs.calculate` | `Modules\Payroll\Http\Controllers\PayrollRunController@calculate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll` |
| `POST` | `/api/v1/payroll/runs/preview` | `api.v1.payroll.runs.preview` | `Modules\Payroll\Http\Controllers\PayrollRunController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll,read` |
| `POST` | `/api/v1/payroll/runs/simulate` | `api.v1.payroll.runs.simulate` | `Modules\Payroll\Http\Controllers\PayrollRunController@simulate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll,read` |
| `GET|HEAD` | `/api/v1/payroll/runs/{id}` | `api.v1.payroll.runs.show` | `Modules\Payroll\Http\Controllers\PayrollRunController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll` |
| `POST` | `/api/v1/payroll/runs/{id}/approve` | `api.v1.payroll.runs.approve` | `Modules\Payroll\Http\Controllers\PayrollRunController@approve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll` |
| `GET|HEAD` | `/api/v1/payroll/runs/{id}/cost-allocation` | `api.v1.payroll.runs.cost-allocation` | `Modules\Payroll\Http\Controllers\PayrollReportController@costAllocation` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll` |
| `POST` | `/api/v1/payroll/runs/{id}/deliver-payslips` | `api.v1.payroll.runs.deliver-payslips` | `Modules\Payroll\Http\Controllers\PayrollExtrasController@deliverPayslips` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll, Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun` |
| `POST` | `/api/v1/payroll/runs/{id}/finalize` | `api.v1.payroll.runs.finalize` | `Modules\Payroll\Http\Controllers\PayrollRunController@finalize` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll` |
| `GET|HEAD` | `/api/v1/payroll/runs/{id}/labour-book` | `api.v1.payroll.runs.labour-book` | `Modules\Payroll\Http\Controllers\PayrollRunController@labourBook` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll` |
| `POST` | `/api/v1/payroll/runs/{id}/payment-batches` | `api.v1.payroll.runs.payment-batches` | `Modules\Payroll\Http\Controllers\PayrollExtrasController@createPaymentBatches` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll, Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun` |
| `POST` | `/api/v1/payroll/runs/{id}/reopen` | `api.v1.payroll.runs.reopen` | `Modules\Payroll\Http\Controllers\PayrollRunController@reopen` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll` |
| `GET|HEAD` | `/api/v1/payroll/salary-certificates` | `api.v1.payroll.salary-certificates.index` | `Modules\Payroll\Http\Controllers\SalaryCertificateController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, App\Http\Middleware\LogSensitiveDataReadAccess:salary_certificates` |
| `POST` | `/api/v1/payroll/salary-certificates/generate` | `api.v1.payroll.salary-certificates.generate` | `Modules\Payroll\Http\Controllers\SalaryCertificateController@generate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll, App\Http\Middleware\LogSensitiveDataReadAccess:salary_certificates` |
| `GET|HEAD` | `/api/v1/payroll/salary-certificates/{id}` | `api.v1.payroll.salary-certificates.show` | `Modules\Payroll\Http\Controllers\SalaryCertificateController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, App\Http\Middleware\LogSensitiveDataReadAccess:salary_certificates` |
| `GET|HEAD` | `/api/v1/payroll/salary-certificates/{id}/pdf` | `api.v1.payroll.salary-certificates.pdf` | `Modules\Payroll\Http\Controllers\SalaryCertificateController@pdf` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, App\Http\Middleware\LogSensitiveDataReadAccess:salary_certificates` |
| `GET|HEAD` | `/api/v1/payroll/settings/italian` | `api.v1.payroll.settings.italian.show` | `Modules\Payroll\Http\Controllers\PayrollSettingsController@showItalian` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll` |
| `PUT` | `/api/v1/payroll/settings/italian` | `api.v1.payroll.settings.italian.update` | `Modules\Payroll\Http\Controllers\PayrollSettingsController@updateItalian` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll` |
| `GET|HEAD` | `/api/v1/payroll/settings/swiss` | `api.v1.payroll.settings.swiss.show` | `Modules\Payroll\Http\Controllers\PayrollSettingsController@showSwiss` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll` |
| `PUT` | `/api/v1/payroll/settings/swiss` | `api.v1.payroll.settings.swiss.update` | `Modules\Payroll\Http\Controllers\PayrollSettingsController@updateSwiss` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll` |
| `POST` | `/api/v1/payroll/setup` | `api.v1.payroll.setup` | `Modules\Payroll\Http\Controllers\PayrollSettingsController@setup` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll` |
| `GET|HEAD` | `/api/v1/payroll/short-time/cases` | `api.v1.payroll.short-time.cases.index` | `Modules\Payroll\Http\Controllers\ShortTimeController@cases` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll, Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun` |
| `POST` | `/api/v1/payroll/short-time/cases` | `api.v1.payroll.short-time.cases.store` | `Modules\Payroll\Http\Controllers\ShortTimeController@storeCase` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll, Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun` |
| `POST` | `/api/v1/payroll/short-time/cases/{id}/claims` | `api.v1.payroll.short-time.claims.calculate` | `Modules\Payroll\Http\Controllers\ShortTimeController@calculateClaim` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll, Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun` |
| `GET|HEAD` | `/api/v1/payroll/short-time/claims/{id}` | `api.v1.payroll.short-time.claims.show` | `Modules\Payroll\Http\Controllers\ShortTimeController@showClaim` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll, Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun` |
| `POST` | `/api/v1/payroll/short-time/claims/{id}/apply` | `api.v1.payroll.short-time.claims.apply` | `Modules\Payroll\Http\Controllers\ShortTimeController@applyClaim` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll, Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun` |
| `GET|HEAD` | `/api/v1/payroll/short-time/claims/{id}/export` | `api.v1.payroll.short-time.claims.export` | `Modules\Payroll\Http\Controllers\ShortTimeController@exportClaim` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll, Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun` |
| `POST` | `/api/v1/payroll/short-time/claims/{id}/reimbursement` | `api.v1.payroll.short-time.claims.reimbursement` | `Modules\Payroll\Http\Controllers\ShortTimeController@recordReimbursement` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll, Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun` |
| `POST` | `/api/v1/payroll/short-time/claims/{id}/submit` | `api.v1.payroll.short-time.claims.submit` | `Modules\Payroll\Http\Controllers\ShortTimeController@submitClaim` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll, Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun` |
| `GET|HEAD` | `/api/v1/payroll/swissdec/declaration` | `api.v1.payroll.swissdec.declaration` | `Modules\Payroll\Http\Controllers\PayrollExtrasController@swissdecDeclaration` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll, Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun, App\Http\Middleware\LogSensitiveDataReadAccess:swissdec_exports` |
| `GET|HEAD` | `/api/v1/payroll/swissdec/readiness` | `api.v1.payroll.swissdec.readiness` | `Modules\Payroll\Http\Controllers\PayrollExtrasController@swissdecReadiness` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll, Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun, App\Http\Middleware\LogSensitiveDataReadAccess:swissdec_exports` |
| `GET|HEAD` | `/api/v1/payroll/swissdec/status` | `api.v1.payroll.swissdec.status` | `Modules\Payroll\Http\Controllers\PayrollExtrasController@swissdecStatus` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll, Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun, App\Http\Middleware\LogSensitiveDataReadAccess:swissdec_exports` |
| `POST` | `/api/v1/payroll/swissdec/transmissions` | `api.v1.payroll.swissdec.transmissions.store` | `Modules\Payroll\Http\Controllers\PayrollExtrasController@swissdecTransmit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll, Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun, App\Http\Middleware\LogSensitiveDataReadAccess:swissdec_exports` |
| `GET|HEAD` | `/api/v1/payroll/wage-types` | `api.v1.payroll.wage-types.index` | `Modules\Payroll\Http\Controllers\WageTypeController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll` |
| `POST` | `/api/v1/payroll/wage-types` | `api.v1.payroll.wage-types.store` | `Modules\Payroll\Http\Controllers\WageTypeController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll` |
| `PUT` | `/api/v1/payroll/wage-types/{id}` | `api.v1.payroll.wage-types.update` | `Modules\Payroll\Http\Controllers\WageTypeController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll` |
| `DELETE` | `/api/v1/payroll/wage-types/{id}` | `api.v1.payroll.wage-types.destroy` | `Modules\Payroll\Http\Controllers\WageTypeController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll` |
| `GET|HEAD` | `/api/v1/payroll/withholding-statements` | `api.v1.payroll.withholding-statements.show` | `Modules\Payroll\Http\Controllers\PayrollComplianceController@withholdingStatement` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll, Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun` |
| `POST` | `/api/v1/payroll/withholding-statements` | `api.v1.payroll.withholding-statements.close` | `Modules\Payroll\Http\Controllers\PayrollComplianceController@closeWithholdingStatement` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll, Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun` |
| `GET|HEAD` | `/api/v1/payroll/withholding-tax-tariffs` | `api.v1.payroll.withholding-tax-tariffs.index` | `Modules\Payroll\Http\Controllers\PayrollLegalTablesController@tariffSummary` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll` |
| `POST` | `/api/v1/payroll/withholding-tax-tariffs/import` | `api.v1.payroll.withholding-tax-tariffs.import` | `Modules\Payroll\Http\Controllers\PayrollLegalTablesController@importTariffs` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll` |
| `POST` | `/api/v1/portal/payslips/{token}` | `api.v1.portal.payslips.open` | `Modules\Payroll\Http\Controllers\PayrollExtrasController@openPayslipLink` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:20,1` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/employees/{employeeId}/frontier-profile`

- **Route Name**: `api.v1.frontier.profile.show`
- **Action**: `Modules\Payroll\Http\Controllers\FrontierCrossBorderController@showProfile`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`, `Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun`

#### Parametri di Route e Query String
- **Route Params**: `employeeId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Payroll\Http\Requests\FrontierYearRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `year`: `['sometimes', 'integer', 'between:2024,2100']`
    - `regime`: `['sometimes', 'string', 'in:old,new,all']`
    - `search`: `['sometimes', 'nullable', 'string', 'max:120']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', PayrollRun::class`
- **Service / Action Calls**: `$this->profiles->show()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/employees/{employeeId}/frontier-profile`

- **Route Name**: `api.v1.frontier.profile.save`
- **Action**: `Modules\Payroll\Http\Controllers\FrontierCrossBorderController@saveProfile`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`, `Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun`

#### Parametri di Route e Query String
- **Route Params**: `employeeId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Payroll\Http\Requests\SaveFrontierProfileRequest`
  - `authorize()`: `return true;`
  - `prepareForValidation()`: `if (is_string($this->input('work_canton'))) {
    $this->merge(['work_canton' => strtoupper($this->input('work_canton'))]);
}`
  - **Regole**:
    - `year`: `['sometimes', 'integer', 'between:2024,2100']`
    - `regime`: `['sometimes', 'nullable', Rule::in(['old', 'new', 'not_covered'])]`
    - `status_valid_from`: `['sometimes', 'nullable', 'date_format:Y-m-d']`
    - `continuous_employment_since`: `['sometimes', 'nullable', 'date_format:Y-m-d']`
    - `employment_interrupted`: `['sometimes', 'boolean']`
    - `residence_municipality_istat`: `['sometimes', 'nullable', 'string', 'size:6', 'regex:/^\d{6}$/']`
    - `returns_daily`: `['sometimes', 'boolean']`
    - `work_canton`: `['sometimes', 'nullable', 'string', 'size:2', 'alpha']`
    - `swiss_permit_type`: `['sometimes', 'nullable', 'string', 'max:10']`
    - `apply_80_percent_basis`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', PayrollRun::class`
- **Service / Action Calls**: `$this->profiles->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/frontier-workers/border-municipalities`

- **Route Name**: `api.v1.frontier.municipalities.index`
- **Action**: `Modules\Payroll\Http\Controllers\FrontierCrossBorderController@municipalities`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`, `Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Payroll\Http\Requests\FrontierYearRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `year`: `['sometimes', 'integer', 'between:2024,2100']`
    - `regime`: `['sometimes', 'string', 'in:old,new,all']`
    - `search`: `['sometimes', 'nullable', 'string', 'max:120']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Payroll\Http\Resources\FrontierMunicipalityResource`
  - `id`: `(string) $this->id`
  - `istat_code`: `$this->istat_code`
  - `name`: `$this->name`
  - `province`: `$this->province`
  - `distance_km`: `$this->distance_km === null ? null : (float) $this->distance_km`
  - `in_border_zone`: `$this->in_border_zone`
  - `verified`: `$this->verified`
  - `is_generic`: `$this->tenant_id === null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', PayrollRun::class`
- **Service / Action Calls**: `$this->profiles->municipalities()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/frontier-workers/border-municipalities`

- **Route Name**: `api.v1.frontier.municipalities.save`
- **Action**: `Modules\Payroll\Http\Controllers\FrontierCrossBorderController@saveMunicipality`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`, `Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Payroll\Http\Requests\SaveFrontierMunicipalityRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `istat_code`: `['required', 'string', 'regex:/^\d{6}$/']`
    - `name`: `['required', 'string', 'max:120']`
    - `province`: `['sometimes', 'nullable', 'string', 'size:2', 'alpha']`
    - `distance_km`: `['sometimes', 'nullable', 'numeric', 'between:0,999']`
    - `in_border_zone`: `['sometimes', 'boolean']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Payroll\Http\Resources\FrontierMunicipalityResource`
  - `id`: `(string) $this->id`
  - `istat_code`: `$this->istat_code`
  - `name`: `$this->name`
  - `province`: `$this->province`
  - `distance_km`: `$this->distance_km === null ? null : (float) $this->distance_km`
  - `in_border_zone`: `$this->in_border_zone`
  - `verified`: `$this->verified`
  - `is_generic`: `$this->tenant_id === null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', PayrollRun::class`
- **Service / Action Calls**: `$this->profiles->saveMunicipality()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/frontier-workers/municipal-compensation`

- **Route Name**: `api.v1.frontier.municipal-compensation.show`
- **Action**: `Modules\Payroll\Http\Controllers\FrontierCrossBorderController@municipalCompensation`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`, `Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Payroll\Http\Requests\FrontierYearRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `year`: `['sometimes', 'integer', 'between:2024,2100']`
    - `regime`: `['sometimes', 'string', 'in:old,new,all']`
    - `search`: `['sometimes', 'nullable', 'string', 'max:120']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', PayrollRun::class`
- **Service / Action Calls**: `$this->documents->municipalCompensation()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/frontier-workers/municipal-compensation-export`

- **Route Name**: `api.v1.frontier.municipal-compensation.export`
- **Action**: `Modules\Payroll\Http\Controllers\FrontierCrossBorderController@municipalCompensationExport`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`, `Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Payroll\Http\Requests\FrontierYearRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `year`: `['sometimes', 'integer', 'between:2024,2100']`
    - `regime`: `['sometimes', 'string', 'in:old,new,all']`
    - `search`: `['sometimes', 'nullable', 'string', 'max:120']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'export', PayrollRun::class`
- **Service / Action Calls**: `$this->documents->municipalCompensationFile()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/frontier-workers/tax-simulations/art165`

- **Route Name**: `api.v1.frontier.tax-simulations.art165`
- **Action**: `Modules\Payroll\Http\Controllers\FrontierCrossBorderController@simulate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`, `Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Payroll\Http\Requests\SimulateArt165Request`
  - `authorize()`: `return true;`
  - **Regole**:
    - `year`: `['required', 'integer', 'between:2024,2100']`
    - `gross_income_chf`: `['required', 'numeric', 'min:0', 'decimal:0,2']`
    - `social_contributions_chf`: `['required', 'numeric', 'min:0', 'decimal:0,2']`
    - `swiss_tax_paid_chf`: `['required', 'numeric', 'min:0', 'decimal:0,2']`
    - `exchange_rate`: `['required', 'numeric', 'gt:0', 'decimal:0,6']`
    - `other_income_eur`: `['sometimes', 'nullable', 'numeric', 'min:0', 'decimal:0,2']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'simulate', PayrollRun::class`
- **Service / Action Calls**: `$this->statements->simulate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/frontier-workers/telework-dashboard`

- **Route Name**: `api.v1.frontier.telework.dashboard`
- **Action**: `Modules\Payroll\Http\Controllers\FrontierCrossBorderController@dashboard`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`, `Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Payroll\Http\Requests\FrontierYearRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `year`: `['sometimes', 'integer', 'between:2024,2100']`
    - `regime`: `['sometimes', 'string', 'in:old,new,all']`
    - `search`: `['sometimes', 'nullable', 'string', 'max:120']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', PayrollRun::class`
- **Service / Action Calls**: `$this->telework->dashboard()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/frontier-workers/{employeeId}/attendance-attestation`

- **Route Name**: `api.v1.frontier.attestation.show`
- **Action**: `Modules\Payroll\Http\Controllers\FrontierCrossBorderController@attestation`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`, `Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun`

#### Parametri di Route e Query String
- **Route Params**: `employeeId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Payroll\Http\Requests\FrontierYearRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `year`: `['sometimes', 'integer', 'between:2024,2100']`
    - `regime`: `['sometimes', 'string', 'in:old,new,all']`
    - `search`: `['sometimes', 'nullable', 'string', 'max:120']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', PayrollRun::class`
- **Service / Action Calls**: `$this->documents->attestation()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/frontier-workers/{employeeId}/attendance-attestation/pdf`

- **Route Name**: `api.v1.frontier.attestation.pdf`
- **Action**: `Modules\Payroll\Http\Controllers\FrontierCrossBorderController@attestationPdf`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`, `Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun`

#### Parametri di Route e Query String
- **Route Params**: `employeeId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Payroll\Http\Requests\FrontierYearRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `year`: `['sometimes', 'integer', 'between:2024,2100']`
    - `regime`: `['sometimes', 'string', 'in:old,new,all']`
    - `search`: `['sometimes', 'nullable', 'string', 'max:120']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'export', PayrollRun::class`
- **Service / Action Calls**: `$this->documents->attestationPdf()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/frontier-workers/{employeeId}/payslips/{payslipId}/cross-border-breakdown`

- **Route Name**: `api.v1.frontier.payslips.breakdown`
- **Action**: `Modules\Payroll\Http\Controllers\FrontierCrossBorderController@payslipBreakdown`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`, `Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun`

#### Parametri di Route e Query String
- **Route Params**: `employeeId`, `payslipId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Payroll\Http\Requests\FrontierStatementRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `year`: `['sometimes', 'integer', 'between:2024,2100']`
    - `exchange_rate`: `['sometimes', 'nullable', 'numeric', 'gt:0', 'decimal:0,6']`
    - `other_income_eur`: `['sometimes', 'nullable', 'numeric', 'min:0', 'decimal:0,2']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', PayrollRun::class`
- **Service / Action Calls**: `$this->statements->payslipBreakdown()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/frontier-workers/{employeeId}/salary-certificate`

- **Route Name**: `api.v1.frontier.certificate.show`
- **Action**: `Modules\Payroll\Http\Controllers\FrontierCrossBorderController@certificate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`, `Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun`

#### Parametri di Route e Query String
- **Route Params**: `employeeId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Payroll\Http\Requests\FrontierYearRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `year`: `['sometimes', 'integer', 'between:2024,2100']`
    - `regime`: `['sometimes', 'string', 'in:old,new,all']`
    - `search`: `['sometimes', 'nullable', 'string', 'max:120']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', PayrollRun::class`
- **Service / Action Calls**: `$this->documents->certificate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/frontier-workers/{employeeId}/salary-certificate/pdf`

- **Route Name**: `api.v1.frontier.certificate.pdf`
- **Action**: `Modules\Payroll\Http\Controllers\FrontierCrossBorderController@certificatePdf`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`, `Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun`

#### Parametri di Route e Query String
- **Route Params**: `employeeId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Payroll\Http\Requests\FrontierYearRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `year`: `['sometimes', 'integer', 'between:2024,2100']`
    - `regime`: `['sometimes', 'string', 'in:old,new,all']`
    - `search`: `['sometimes', 'nullable', 'string', 'max:120']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'export', PayrollRun::class`
- **Service / Action Calls**: `$this->documents->certificatePdf()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/frontier-workers/{employeeId}/tax-statement-art165`

- **Route Name**: `api.v1.frontier.statement.show`
- **Action**: `Modules\Payroll\Http\Controllers\FrontierCrossBorderController@statement`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`, `Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun`

#### Parametri di Route e Query String
- **Route Params**: `employeeId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Payroll\Http\Requests\FrontierStatementRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `year`: `['sometimes', 'integer', 'between:2024,2100']`
    - `exchange_rate`: `['sometimes', 'nullable', 'numeric', 'gt:0', 'decimal:0,6']`
    - `other_income_eur`: `['sometimes', 'nullable', 'numeric', 'min:0', 'decimal:0,2']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', PayrollRun::class`
- **Service / Action Calls**: `$this->statements->statement()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/frontier-workers/{employeeId}/tax-statement-art165`

- **Route Name**: `api.v1.frontier.statement.freeze`
- **Action**: `Modules\Payroll\Http\Controllers\FrontierCrossBorderController@freezeStatement`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`, `Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun`

#### Parametri di Route e Query String
- **Route Params**: `employeeId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Payroll\Http\Requests\FrontierStatementRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `year`: `['sometimes', 'integer', 'between:2024,2100']`
    - `exchange_rate`: `['sometimes', 'nullable', 'numeric', 'gt:0', 'decimal:0,6']`
    - `other_income_eur`: `['sometimes', 'nullable', 'numeric', 'min:0', 'decimal:0,2']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', PayrollRun::class`
- **Service / Action Calls**: `$this->statements->freeze()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/frontier-workers/{employeeId}/tax-statement-art165/pdf`

- **Route Name**: `api.v1.frontier.statement.pdf`
- **Action**: `Modules\Payroll\Http\Controllers\FrontierCrossBorderController@statementPdf`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`, `Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun`

#### Parametri di Route e Query String
- **Route Params**: `employeeId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Payroll\Http\Requests\FrontierStatementRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `year`: `['sometimes', 'integer', 'between:2024,2100']`
    - `exchange_rate`: `['sometimes', 'nullable', 'numeric', 'gt:0', 'decimal:0,6']`
    - `other_income_eur`: `['sometimes', 'nullable', 'numeric', 'min:0', 'decimal:0,2']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'export', PayrollRun::class`
- **Service / Action Calls**: `$this->documents->statementPdf()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/frontier-workers/{employeeId}/telework-logs`

- **Route Name**: `api.v1.frontier.telework.logs.index`
- **Action**: `Modules\Payroll\Http\Controllers\FrontierCrossBorderController@logs`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`, `Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun`

#### Parametri di Route e Query String
- **Route Params**: `employeeId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Payroll\Http\Requests\FrontierYearRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `year`: `['sometimes', 'integer', 'between:2024,2100']`
    - `regime`: `['sometimes', 'string', 'in:old,new,all']`
    - `search`: `['sometimes', 'nullable', 'string', 'max:120']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', PayrollRun::class`
- **Service / Action Calls**: `$this->telework->logs()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/frontier-workers/{employeeId}/telework-logs`

- **Route Name**: `api.v1.frontier.telework.logs.save`
- **Action**: `Modules\Payroll\Http\Controllers\FrontierCrossBorderController@saveLogs`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`, `Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun`

#### Parametri di Route e Query String
- **Route Params**: `employeeId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Payroll\Http\Requests\SaveFrontierWorkLogsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `year`: `['required', 'integer', 'between:2024,2100']`
    - `logs`: `['required', 'array', 'min:1', 'max:366']`
    - `logs.*.work_date`: `['required', 'date_format:Y-m-d', 'distinct', 'after_or_equal:' . $this->integer('year') . '-01-01', 'before_or_equal:' . $this->integer('year') . '-12-31']`
    - `logs.*.location`: `['required', Rule::in(WorkLocation::values())]`
    - `logs.*.day_fraction`: `['sometimes', 'nullable', 'numeric', 'between:0.25,1']`
    - `logs.*.note`: `['sometimes', 'nullable', 'string', 'max:255']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', PayrollRun::class`
- **Service / Action Calls**: `$this->telework->saveLogs()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/frontier-workers/{employeeId}/telework-logs/import-attendance`

- **Route Name**: `api.v1.frontier.telework.logs.import-attendance`
- **Action**: `Modules\Payroll\Http\Controllers\FrontierCrossBorderController@importAttendance`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`, `Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun`

#### Parametri di Route e Query String
- **Route Params**: `employeeId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Payroll\Http\Requests\FrontierYearRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `year`: `['sometimes', 'integer', 'between:2024,2100']`
    - `regime`: `['sometimes', 'string', 'in:old,new,all']`
    - `search`: `['sometimes', 'nullable', 'string', 'max:120']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', PayrollRun::class`
- **Service / Action Calls**: `$this->telework->importAttendance()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/frontier-workers/{employeeId}/telework-notices`

- **Route Name**: `api.v1.frontier.telework.notices.store`
- **Action**: `Modules\Payroll\Http\Controllers\FrontierCrossBorderController@sendNotice`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`, `Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun`

#### Parametri di Route e Query String
- **Route Params**: `employeeId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Payroll\Http\Requests\FrontierNoticeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `year`: `['required', 'integer', 'between:2024,2100']`
    - `message`: `['sometimes', 'nullable', 'string', 'max:500']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', PayrollRun::class`
- **Service / Action Calls**: `$this->telework->sendNotice()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/frontier-workers/{employeeId}/telework-requests/validate`

- **Route Name**: `api.v1.frontier.telework.requests.validate`
- **Action**: `Modules\Payroll\Http\Controllers\FrontierCrossBorderController@validateRequest`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`, `Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun`

#### Parametri di Route e Query String
- **Route Params**: `employeeId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Payroll\Http\Requests\ValidateTeleworkRequestRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `start_date`: `['required', 'date_format:Y-m-d', 'after_or_equal:2024-01-01']`
    - `end_date`: `['required', 'date_format:Y-m-d', 'after_or_equal:start_date', 'before_or_equal:' . (preg_match('/^\d{4}/', (string) $this->input('start_date'), $year) === 1 ? $year[0] : '2100') . '-12-31']`
    - `include_weekends`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', PayrollRun::class`
- **Service / Action Calls**: `$this->telework->validateRequest()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/payroll/absences`

- **Route Name**: `api.v1.payroll.absences.index`
- **Action**: `Modules\Payroll\Http\Controllers\EmployeePayrollDataController@absences`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Payroll\Http\Requests\ListEmployeeDocumentsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `employee_id`: `['nullable', 'uuid']`
    - `year`: `['nullable', 'integer', 'between:2000,2100']`
    - `month`: `['nullable', 'integer', 'between:1,12']`
    - `per_page`: `['nullable', 'integer', 'between:1,100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Payroll\Http\Resources\PayrollAbsenceResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `employee_id`: `$this->employee_id`
  - `absence_type`: `$this->absence_type`
  - `start_date`: `$this->dateOnly('start_date')`
  - `end_date`: `$this->dateOnly('end_date')`
  - `percent`: `$this->percent`
  - `note`: `$this->note`
  - `created_at`: `$this->created_at`
  - `updated_at`: `$this->updated_at`
  - `is_generic`: `$this->resource->isGeneric()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', PayrollAbsence::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/payroll/absences`

- **Route Name**: `api.v1.payroll.absences.store`
- **Action**: `Modules\Payroll\Http\Controllers\EmployeePayrollDataController@storeAbsence`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Payroll\Http\Requests\SaveAbsenceRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `employee_id`: `['required', 'uuid']`
    - `absence_type`: `['required', Rule::in(PayrollAbsence::Types)]`
    - `start_date`: `['required', 'date_format:Y-m-d']`
    - `end_date`: `['required', 'date_format:Y-m-d', 'after_or_equal:start_date']`
    - `percent`: `['sometimes', 'numeric', 'between:1,100']`
    - `note`: `['sometimes', 'nullable', 'string', 'max:255']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Payroll\Http\Resources\PayrollAbsenceResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `employee_id`: `$this->employee_id`
  - `absence_type`: `$this->absence_type`
  - `start_date`: `$this->dateOnly('start_date')`
  - `end_date`: `$this->dateOnly('end_date')`
  - `percent`: `$this->percent`
  - `note`: `$this->note`
  - `created_at`: `$this->created_at`
  - `updated_at`: `$this->updated_at`
  - `is_generic`: `$this->resource->isGeneric()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', PayrollAbsence::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/payroll/absences/{id}`

- **Route Name**: `api.v1.payroll.absences.update`
- **Action**: `Modules\Payroll\Http\Controllers\EmployeePayrollDataController@updateAbsence`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Payroll\Http\Requests\SaveAbsenceRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `employee_id`: `['required', 'uuid']`
    - `absence_type`: `['required', Rule::in(PayrollAbsence::Types)]`
    - `start_date`: `['required', 'date_format:Y-m-d']`
    - `end_date`: `['required', 'date_format:Y-m-d', 'after_or_equal:start_date']`
    - `percent`: `['sometimes', 'numeric', 'between:1,100']`
    - `note`: `['sometimes', 'nullable', 'string', 'max:255']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Payroll\Http\Resources\PayrollAbsenceResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `employee_id`: `$this->employee_id`
  - `absence_type`: `$this->absence_type`
  - `start_date`: `$this->dateOnly('start_date')`
  - `end_date`: `$this->dateOnly('end_date')`
  - `percent`: `$this->percent`
  - `note`: `$this->note`
  - `created_at`: `$this->created_at`
  - `updated_at`: `$this->updated_at`
  - `is_generic`: `$this->resource->isGeneric()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $absence`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/payroll/absences/{id}`

- **Route Name**: `api.v1.payroll.absences.destroy`
- **Action**: `Modules\Payroll\Http\Controllers\EmployeePayrollDataController@destroyAbsence`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $absence`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/payroll/annual-parameters`

- **Route Name**: `api.v1.payroll.annual-parameters.index`
- **Action**: `Modules\Payroll\Http\Controllers\PayrollLegalTablesController@annualParameters`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Payroll\Http\Resources\PayrollRecordResource`
  - `__spread_0__`: `parent::toArray($request)`
  - `is_generic`: `$this->resource->isGeneric()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', PayrollAnnualParameter::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/payroll/annual-parameters/{country}/{year}`

- **Route Name**: `api.v1.payroll.annual-parameters.save`
- **Action**: `Modules\Payroll\Http\Controllers\PayrollLegalTablesController@saveAnnualParameters`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`

#### Parametri di Route e Query String
- **Route Params**: `country`, `year`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Payroll\Http\Requests\SaveAnnualParametersRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `parameters`: `['required', 'array']`
    - `parameters.*`: `['numeric']`
    - `legal_reference`: `['sometimes', 'nullable', 'string', 'max:255']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', PayrollAnnualParameter::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/payroll/children`

- **Route Name**: `api.v1.payroll.children.index`
- **Action**: `Modules\Payroll\Http\Controllers\EmployeePayrollDataController@children`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Payroll\Http\Requests\ListEmployeeDocumentsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `employee_id`: `['nullable', 'uuid']`
    - `year`: `['nullable', 'integer', 'between:2000,2100']`
    - `month`: `['nullable', 'integer', 'between:1,12']`
    - `per_page`: `['nullable', 'integer', 'between:1,100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Payroll\Http\Resources\PayrollEmployeeChildResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `employee_id`: `$this->employee_id`
  - `first_name`: `$this->first_name`
  - `last_name`: `$this->last_name`
  - `date_of_birth`: `$this->dateOnly('date_of_birth')`
  - `in_education`: `$this->in_education`
  - `education_end_date`: `$this->dateOnly('education_end_date')`
  - `allowance_eligible`: `$this->allowance_eligible`
  - `created_at`: `$this->created_at`
  - `updated_at`: `$this->updated_at`
  - `is_generic`: `$this->resource->isGeneric()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', PayrollEmployeeChild::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/payroll/children`

- **Route Name**: `api.v1.payroll.children.store`
- **Action**: `Modules\Payroll\Http\Controllers\EmployeePayrollDataController@storeChild`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Payroll\Http\Requests\SaveEmployeeChildRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `employee_id`: `['required', 'uuid']`
    - `first_name`: `['required', 'string', 'max:100']`
    - `last_name`: `['sometimes', 'nullable', 'string', 'max:100']`
    - `date_of_birth`: `['required', 'date_format:Y-m-d', 'before_or_equal:' . now()->addMonths(9)->format('Y-m-d')]`
    - `in_education`: `['sometimes', 'boolean']`
    - `education_end_date`: `['sometimes', 'nullable', 'date_format:Y-m-d']`
    - `allowance_eligible`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Payroll\Http\Resources\PayrollEmployeeChildResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `employee_id`: `$this->employee_id`
  - `first_name`: `$this->first_name`
  - `last_name`: `$this->last_name`
  - `date_of_birth`: `$this->dateOnly('date_of_birth')`
  - `in_education`: `$this->in_education`
  - `education_end_date`: `$this->dateOnly('education_end_date')`
  - `allowance_eligible`: `$this->allowance_eligible`
  - `created_at`: `$this->created_at`
  - `updated_at`: `$this->updated_at`
  - `is_generic`: `$this->resource->isGeneric()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', PayrollEmployeeChild::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/payroll/children/allowances`

- **Route Name**: `api.v1.payroll.children.allowances`
- **Action**: `Modules\Payroll\Http\Controllers\PayrollExtrasController@childAllowances`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`, `Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Payroll\Http\Requests\ChildAllowanceOverviewRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `employee_id`: `['nullable', 'uuid', TenantScopedRules::exists('hr_employees')]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->childAllowances->overview((int) $request->validated('year'), (int) $request->validated('month'), $request->validated('employee_id'))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', PayrollRun::class`
- **Service / Action Calls**: `$this->childAllowances->overview()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/payroll/children/{id}`

- **Route Name**: `api.v1.payroll.children.update`
- **Action**: `Modules\Payroll\Http\Controllers\EmployeePayrollDataController@updateChild`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Payroll\Http\Requests\SaveEmployeeChildRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `employee_id`: `['required', 'uuid']`
    - `first_name`: `['required', 'string', 'max:100']`
    - `last_name`: `['sometimes', 'nullable', 'string', 'max:100']`
    - `date_of_birth`: `['required', 'date_format:Y-m-d', 'before_or_equal:' . now()->addMonths(9)->format('Y-m-d')]`
    - `in_education`: `['sometimes', 'boolean']`
    - `education_end_date`: `['sometimes', 'nullable', 'date_format:Y-m-d']`
    - `allowance_eligible`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Payroll\Http\Resources\PayrollEmployeeChildResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `employee_id`: `$this->employee_id`
  - `first_name`: `$this->first_name`
  - `last_name`: `$this->last_name`
  - `date_of_birth`: `$this->dateOnly('date_of_birth')`
  - `in_education`: `$this->in_education`
  - `education_end_date`: `$this->dateOnly('education_end_date')`
  - `allowance_eligible`: `$this->allowance_eligible`
  - `created_at`: `$this->created_at`
  - `updated_at`: `$this->updated_at`
  - `is_generic`: `$this->resource->isGeneric()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $child`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/payroll/children/{id}`

- **Route Name**: `api.v1.payroll.children.destroy`
- **Action**: `Modules\Payroll\Http\Controllers\EmployeePayrollDataController@destroyChild`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $child`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/payroll/collective-agreements`

- **Route Name**: `api.v1.payroll.collective-agreements.index`
- **Action**: `Modules\Payroll\Http\Controllers\CollectiveAgreementController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Payroll\Http\Resources\PayrollCollectiveAgreementResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `weekly_hours`: `$this->weekly_hours`
  - `installments`: `$this->installments`
  - `fourteenth_month`: `$this->fourteenth_month`
  - `employer_inps_rate_percent`: `$this->employer_inps_rate_percent`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at`
  - `updated_at`: `$this->updated_at`
  - `is_generic`: `$this->resource->isGeneric()`
  - `levels`: `PayrollCollectiveAgreementLevelResource::collection($this->whenLoaded('levels'))`
  - **Nested Resource `Modules\Payroll\Http\Resources\PayrollCollectiveAgreementLevelResource`**:
    - `id`: `$this->id`
    - `tenant_id`: `$this->tenant_id`
    - `agreement_id`: `$this->agreement_id`
    - `level`: `$this->level`
    - `description`: `$this->description`
    - `monthly_minimum`: `$this->monthly_minimum`
    - `created_at`: `$this->created_at`
    - `updated_at`: `$this->updated_at`
    - `is_generic`: `$this->resource->isGeneric()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', CollectiveAgreement::class`
- **Eager Loading (`with`/`load`)**: `'levels'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/payroll/collective-agreements`

- **Route Name**: `api.v1.payroll.collective-agreements.store`
- **Action**: `Modules\Payroll\Http\Controllers\CollectiveAgreementController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Payroll\Http\Requests\SaveCollectiveAgreementRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `['required', 'string', 'max:30']`
    - `name`: `['required', 'string', 'max:255']`
    - `weekly_hours`: `['sometimes', 'numeric', 'between:0,80']`
    - `installments`: `['sometimes', 'integer', 'between:12,14']`
    - `fourteenth_month`: `['sometimes', 'integer', 'between:1,12']`
    - `employer_inps_rate_percent`: `['sometimes', 'nullable', 'numeric', 'between:0,100']`
    - `notes`: `['sometimes', 'nullable', 'string']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Payroll\Http\Resources\PayrollCollectiveAgreementResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `weekly_hours`: `$this->weekly_hours`
  - `installments`: `$this->installments`
  - `fourteenth_month`: `$this->fourteenth_month`
  - `employer_inps_rate_percent`: `$this->employer_inps_rate_percent`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at`
  - `updated_at`: `$this->updated_at`
  - `is_generic`: `$this->resource->isGeneric()`
  - `levels`: `PayrollCollectiveAgreementLevelResource::collection($this->whenLoaded('levels'))`
  - **Nested Resource `Modules\Payroll\Http\Resources\PayrollCollectiveAgreementLevelResource`**:
    - `id`: `$this->id`
    - `tenant_id`: `$this->tenant_id`
    - `agreement_id`: `$this->agreement_id`
    - `level`: `$this->level`
    - `description`: `$this->description`
    - `monthly_minimum`: `$this->monthly_minimum`
    - `created_at`: `$this->created_at`
    - `updated_at`: `$this->updated_at`
    - `is_generic`: `$this->resource->isGeneric()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', CollectiveAgreement::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/payroll/collective-agreements/{id}`

- **Route Name**: `api.v1.payroll.collective-agreements.show`
- **Action**: `Modules\Payroll\Http\Controllers\CollectiveAgreementController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Payroll\Http\Resources\PayrollCollectiveAgreementResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `weekly_hours`: `$this->weekly_hours`
  - `installments`: `$this->installments`
  - `fourteenth_month`: `$this->fourteenth_month`
  - `employer_inps_rate_percent`: `$this->employer_inps_rate_percent`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at`
  - `updated_at`: `$this->updated_at`
  - `is_generic`: `$this->resource->isGeneric()`
  - `levels`: `PayrollCollectiveAgreementLevelResource::collection($this->whenLoaded('levels'))`
  - **Nested Resource `Modules\Payroll\Http\Resources\PayrollCollectiveAgreementLevelResource`**:
    - `id`: `$this->id`
    - `tenant_id`: `$this->tenant_id`
    - `agreement_id`: `$this->agreement_id`
    - `level`: `$this->level`
    - `description`: `$this->description`
    - `monthly_minimum`: `$this->monthly_minimum`
    - `created_at`: `$this->created_at`
    - `updated_at`: `$this->updated_at`
    - `is_generic`: `$this->resource->isGeneric()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $agreement`
- **Eager Loading (`with`/`load`)**: `'levels'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/payroll/collective-agreements/{id}`

- **Route Name**: `api.v1.payroll.collective-agreements.update`
- **Action**: `Modules\Payroll\Http\Controllers\CollectiveAgreementController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Payroll\Http\Requests\SaveCollectiveAgreementRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `['required', 'string', 'max:30']`
    - `name`: `['required', 'string', 'max:255']`
    - `weekly_hours`: `['sometimes', 'numeric', 'between:0,80']`
    - `installments`: `['sometimes', 'integer', 'between:12,14']`
    - `fourteenth_month`: `['sometimes', 'integer', 'between:1,12']`
    - `employer_inps_rate_percent`: `['sometimes', 'nullable', 'numeric', 'between:0,100']`
    - `notes`: `['sometimes', 'nullable', 'string']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Payroll\Http\Resources\PayrollCollectiveAgreementResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `weekly_hours`: `$this->weekly_hours`
  - `installments`: `$this->installments`
  - `fourteenth_month`: `$this->fourteenth_month`
  - `employer_inps_rate_percent`: `$this->employer_inps_rate_percent`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at`
  - `updated_at`: `$this->updated_at`
  - `is_generic`: `$this->resource->isGeneric()`
  - `levels`: `PayrollCollectiveAgreementLevelResource::collection($this->whenLoaded('levels'))`
  - **Nested Resource `Modules\Payroll\Http\Resources\PayrollCollectiveAgreementLevelResource`**:
    - `id`: `$this->id`
    - `tenant_id`: `$this->tenant_id`
    - `agreement_id`: `$this->agreement_id`
    - `level`: `$this->level`
    - `description`: `$this->description`
    - `monthly_minimum`: `$this->monthly_minimum`
    - `created_at`: `$this->created_at`
    - `updated_at`: `$this->updated_at`
    - `is_generic`: `$this->resource->isGeneric()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $agreement`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/payroll/collective-agreements/{id}`

- **Route Name**: `api.v1.payroll.collective-agreements.destroy`
- **Action**: `Modules\Payroll\Http\Controllers\CollectiveAgreementController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $agreement`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `POST /api/v1/payroll/collective-agreements/{id}/levels`

- **Route Name**: `api.v1.payroll.collective-agreements.levels.store`
- **Action**: `Modules\Payroll\Http\Controllers\CollectiveAgreementController@storeLevel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Payroll\Http\Requests\SaveAgreementLevelRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `level`: `['required', 'string', 'max:30']`
    - `description`: `['sometimes', 'nullable', 'string', 'max:255']`
    - `monthly_minimum`: `['required', 'numeric', 'min:0']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Payroll\Http\Resources\PayrollCollectiveAgreementLevelResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `agreement_id`: `$this->agreement_id`
  - `level`: `$this->level`
  - `description`: `$this->description`
  - `monthly_minimum`: `$this->monthly_minimum`
  - `created_at`: `$this->created_at`
  - `updated_at`: `$this->updated_at`
  - `is_generic`: `$this->resource->isGeneric()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $agreement`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/payroll/collective-agreements/{id}/levels/{levelId}`

- **Route Name**: `api.v1.payroll.collective-agreements.levels.update`
- **Action**: `Modules\Payroll\Http\Controllers\CollectiveAgreementController@updateLevel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`

#### Parametri di Route e Query String
- **Route Params**: `id`, `levelId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Payroll\Http\Requests\SaveAgreementLevelRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `level`: `['required', 'string', 'max:30']`
    - `description`: `['sometimes', 'nullable', 'string', 'max:255']`
    - `monthly_minimum`: `['required', 'numeric', 'min:0']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Payroll\Http\Resources\PayrollCollectiveAgreementLevelResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `agreement_id`: `$this->agreement_id`
  - `level`: `$this->level`
  - `description`: `$this->description`
  - `monthly_minimum`: `$this->monthly_minimum`
  - `created_at`: `$this->created_at`
  - `updated_at`: `$this->updated_at`
  - `is_generic`: `$this->resource->isGeneric()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $level`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/payroll/collective-agreements/{id}/levels/{levelId}`

- **Route Name**: `api.v1.payroll.collective-agreements.levels.destroy`
- **Action**: `Modules\Payroll\Http\Controllers\CollectiveAgreementController@destroyLevel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`

#### Parametri di Route e Query String
- **Route Params**: `id`, `levelId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $level`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/payroll/compliance/permit-alerts`

- **Route Name**: `api.v1.payroll.compliance.permit-alerts`
- **Action**: `Modules\Payroll\Http\Controllers\PayrollComplianceController@permitAlerts`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`, `Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun`, `App\Http\Middleware\LogSensitiveDataReadAccess:swissdec_exports`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `as_of`
  - `warning_days` (default: `SwissPermitComplianceService::DefaultWarningWindowDays`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $this->permits->audit($asOf, max(1, min($window, 365)))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', PayrollRun::class`
- **Service / Action Calls**: `$this->permits->audit()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/payroll/compliance/salary-declaration/validate`

- **Route Name**: `api.v1.payroll.compliance.salary-declaration.validate`
- **Action**: `Modules\Payroll\Http\Controllers\PayrollComplianceController@validateSalaryDeclaration`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`, `Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun`, `App\Http\Middleware\LogSensitiveDataReadAccess:swissdec_exports`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Payroll\Http\Requests\ValidateSalaryDeclarationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `year`: `['required_without:xml', 'nullable', 'integer', 'between:2000,2100']`
    - `xml`: `['required_without:year', 'nullable', 'string']`
    - `version`: `['sometimes', 'string', 'in:5.0,6.0']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->xsdValidator->validate((string) $xml)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'export', PayrollRun::class`
- **Service / Action Calls**: `$this->declarations->build()`, `$this->xmlSerializer->toXml()`, `$this->xsdValidator->validate()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($xml === null || trim((string) $xml) === '')`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/payroll/compliance/salary-declaration/xml`

- **Route Name**: `api.v1.payroll.compliance.salary-declaration.xml`
- **Action**: `Modules\Payroll\Http\Controllers\PayrollComplianceController@salaryDeclarationXml`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`, `Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun`, `App\Http\Middleware\LogSensitiveDataReadAccess:swissdec_exports`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Payroll\Http\Requests\PayrollYearExportRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `year`: `PayrollRules::period()['year']`
    - `version`: `['sometimes', 'string', 'in:5.0,6.0']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'export', PayrollRun::class`
- **Service / Action Calls**: `$this->declarations->build()`, `$this->xmlSerializer->toXml()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/payroll/construction/calendar`

- **Route Name**: `api.v1.payroll.construction.calendar.save`
- **Action**: `Modules\Payroll\Http\Controllers\ShortTimeController@saveCalendar`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`, `Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Payroll\Http\Requests\SaveWorkCalendarRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `agreement_code`: `['required', 'string', 'max:30']`
    - `months`: `['required', 'array', 'min:1', 'max:24']`
    - `months.*.year`: `['required', 'integer', 'between:2000,2100']`
    - `months.*.month`: `['required', 'integer', 'between:1,12']`
    - `months.*.planned_hours`: `['required', 'numeric', 'between:0,400']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => ['saved' => count($request->validated('months'))]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', PayrollRun::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/payroll/construction/hours`

- **Route Name**: `api.v1.payroll.construction.hours`
- **Action**: `Modules\Payroll\Http\Controllers\ShortTimeController@constructionHours`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`, `Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Payroll\Http\Requests\ConstructionReportRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `agreement_code`: `['required', 'string', 'max:30']`
    - `accounting_year`: `['required', 'integer', 'between:2000,2100']`
    - `employee_id`: `['sometimes', 'uuid', TenantScopedRules::exists('hr_employees')]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => [...$this->construction->hoursBalance($employee, $agreementCode, $accountingYear), 'hourly_wage' => (string) ($profile->hourly_wage ?? '0'), 'constant_monthly_wage' => $this->construction->monthlyWage((string) ($profile->hourly_wage ?? '0'), (string) $parameters->annual_hours)]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', PayrollRun::class`
- **Service / Action Calls**: `$this->construction->parameters()`, `$this->construction->hoursBalance()`, `$this->construction->monthlyWage()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/payroll/construction/joint-commission-report`

- **Route Name**: `api.v1.payroll.construction.joint-commission-report`
- **Action**: `Modules\Payroll\Http\Controllers\ShortTimeController@jointCommissionReport`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`, `Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Payroll\Http\Requests\ConstructionReportRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `agreement_code`: `['required', 'string', 'max:30']`
    - `accounting_year`: `['required', 'integer', 'between:2000,2100']`
    - `employee_id`: `['sometimes', 'uuid', TenantScopedRules::exists('hr_employees')]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->construction->jointCommissionReport((string) $request->validated('agreement_code'), (int) $request->validated('accounting_year'))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'export', PayrollRun::class`
- **Service / Action Calls**: `$this->construction->jointCommissionReport()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/payroll/construction/parameters`

- **Route Name**: `api.v1.payroll.construction.parameters.store`
- **Action**: `Modules\Payroll\Http\Controllers\ShortTimeController@storeConstructionParameters`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`, `Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Payroll\Http\Requests\SaveConstructionParametersRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `agreement_code`: `['required', 'string', 'max:30']`
    - `valid_from`: `['required', 'date_format:Y-m-d']`
    - `annual_hours`: `['required', 'numeric', 'between:1,3000']`
    - `accounting_year_start_month`: `['required', 'integer', 'between:1,12']`
    - `minimum_wages`: `['present', 'array']`
    - `minimum_wages.*.*.monthly`: `['required', 'numeric', 'min:0']`
    - `minimum_wages.*.*.hourly`: `['required', 'numeric', 'min:0']`
    - `source`: `['required', 'string', 'min:5', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Payroll\Http\Resources\PayrollRecordResource`
  - `__spread_0__`: `parent::toArray($request)`
  - `is_generic`: `$this->resource->isGeneric()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', PayrollRun::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/payroll/employee-profiles`

- **Route Name**: `api.v1.payroll.employee-profiles.index`
- **Action**: `Modules\Payroll\Http\Controllers\EmployeePayrollDataController@profiles`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`, `App\Http\Middleware\LogSensitiveDataReadAccess:payroll_employee_profiles`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Payroll\Http\Requests\ListEmployeeDocumentsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `employee_id`: `['nullable', 'uuid']`
    - `year`: `['nullable', 'integer', 'between:2000,2100']`
    - `month`: `['nullable', 'integer', 'between:1,12']`
    - `per_page`: `['nullable', 'integer', 'between:1,100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Payroll\Http\Resources\PayrollEmployeeProfileResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `employee_id`: `$this->employee_id`
  - `social_security_number`: `$this->social_security_number`
  - `iban`: `$this->iban`
  - `qr_iban`: `$this->qr_iban`
  - `iban_warnings`: `$this->iban !== null && $this->iban !== '' && !app(QrBillGeneratorService::class)->validateIbanChecksum((string) $this->iban) ? ['iban_checksum_invalid'] : []`
  - `street`: `$this->street`
  - `house_number`: `$this->house_number`
  - `postal_code`: `$this->postal_code`
  - `city`: `$this->city`
  - `gender`: `$this->gender`
  - `residence_permit`: `$this->residence_permit`
  - `residence_country`: `$this->residence_country`
  - `residence_canton`: `$this->residence_canton`
  - `work_canton`: `$this->work_canton`
  - `civil_status`: `$this->civil_status`
  - `church_tax`: `$this->church_tax`
  - `pay_type`: `$this->pay_type`
  - `salary_installments_per_year`: `$this->salary_installments_per_year`
  - `hourly_wage`: `$this->hourly_wage`
  - `weekly_hours`: `$this->weekly_hours`
  - `holiday_weeks`: `$this->holiday_weeks`
  - `is_fixed_term_contract`: `$this->is_fixed_term_contract`
  - `is_withholding_tax_subject`: `$this->is_withholding_tax_subject`
  - `withholding_tax_code`: `$this->withholding_tax_code`
  - `withholding_tax_rate_percent`: `$this->withholding_tax_rate_percent`
  - `non_occupational_accident_rate_percent`: `$this->non_occupational_accident_rate_percent`
  - `occupational_accident_rate_percent`: `$this->occupational_accident_rate_percent`
  - `daily_sickness_rate_percent`: `$this->daily_sickness_rate_percent`
  - `family_allowance_fund_rate_percent`: `$this->family_allowance_fund_rate_percent`
  - `pension_fund_employee_rate_percent`: `$this->pension_fund_employee_rate_percent`
  - `regional_surcharge_rate_percent`: `$this->regional_surcharge_rate_percent`
  - `municipal_surcharge_rate_percent`: `$this->municipal_surcharge_rate_percent`
  - `collective_agreement_code`: `$this->collective_agreement_code`
  - `contract_level`: `$this->contract_level`
  - `inps_qualification`: `$this->inps_qualification`
  - `region_code`: `$this->region_code`
  - `municipality_code`: `$this->municipality_code`
  - `birth_place`: `$this->birth_place`
  - `italian_tax_code`: `$this->italian_tax_code`
  - `frontier_regime`: `$this->frontier_regime`
  - `frontier_status_valid_from`: `$this->dateOnly('frontier_status_valid_from')`
  - `frontier_commune_in_zone`: `$this->frontier_commune_in_zone`
  - `frontier_returns_daily`: `$this->frontier_returns_daily`
  - `ccl_zone`: `$this->ccl_zone`
  - `created_at`: `$this->created_at`
  - `updated_at`: `$this->updated_at`
  - `is_generic`: `$this->resource->isGeneric()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', PayrollEmployeeProfile::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/payroll/employee-profiles/{employeeId}`

- **Route Name**: `api.v1.payroll.employee-profiles.show`
- **Action**: `Modules\Payroll\Http\Controllers\EmployeePayrollDataController@showProfile`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`, `App\Http\Middleware\LogSensitiveDataReadAccess:payroll_employee_profiles`

#### Parametri di Route e Query String
- **Route Params**: `employeeId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Payroll\Http\Resources\PayrollEmployeeProfileResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `employee_id`: `$this->employee_id`
  - `social_security_number`: `$this->social_security_number`
  - `iban`: `$this->iban`
  - `qr_iban`: `$this->qr_iban`
  - `iban_warnings`: `$this->iban !== null && $this->iban !== '' && !app(QrBillGeneratorService::class)->validateIbanChecksum((string) $this->iban) ? ['iban_checksum_invalid'] : []`
  - `street`: `$this->street`
  - `house_number`: `$this->house_number`
  - `postal_code`: `$this->postal_code`
  - `city`: `$this->city`
  - `gender`: `$this->gender`
  - `residence_permit`: `$this->residence_permit`
  - `residence_country`: `$this->residence_country`
  - `residence_canton`: `$this->residence_canton`
  - `work_canton`: `$this->work_canton`
  - `civil_status`: `$this->civil_status`
  - `church_tax`: `$this->church_tax`
  - `pay_type`: `$this->pay_type`
  - `salary_installments_per_year`: `$this->salary_installments_per_year`
  - `hourly_wage`: `$this->hourly_wage`
  - `weekly_hours`: `$this->weekly_hours`
  - `holiday_weeks`: `$this->holiday_weeks`
  - `is_fixed_term_contract`: `$this->is_fixed_term_contract`
  - `is_withholding_tax_subject`: `$this->is_withholding_tax_subject`
  - `withholding_tax_code`: `$this->withholding_tax_code`
  - `withholding_tax_rate_percent`: `$this->withholding_tax_rate_percent`
  - `non_occupational_accident_rate_percent`: `$this->non_occupational_accident_rate_percent`
  - `occupational_accident_rate_percent`: `$this->occupational_accident_rate_percent`
  - `daily_sickness_rate_percent`: `$this->daily_sickness_rate_percent`
  - `family_allowance_fund_rate_percent`: `$this->family_allowance_fund_rate_percent`
  - `pension_fund_employee_rate_percent`: `$this->pension_fund_employee_rate_percent`
  - `regional_surcharge_rate_percent`: `$this->regional_surcharge_rate_percent`
  - `municipal_surcharge_rate_percent`: `$this->municipal_surcharge_rate_percent`
  - `collective_agreement_code`: `$this->collective_agreement_code`
  - `contract_level`: `$this->contract_level`
  - `inps_qualification`: `$this->inps_qualification`
  - `region_code`: `$this->region_code`
  - `municipality_code`: `$this->municipality_code`
  - `birth_place`: `$this->birth_place`
  - `italian_tax_code`: `$this->italian_tax_code`
  - `frontier_regime`: `$this->frontier_regime`
  - `frontier_status_valid_from`: `$this->dateOnly('frontier_status_valid_from')`
  - `frontier_commune_in_zone`: `$this->frontier_commune_in_zone`
  - `frontier_returns_daily`: `$this->frontier_returns_daily`
  - `ccl_zone`: `$this->ccl_zone`
  - `created_at`: `$this->created_at`
  - `updated_at`: `$this->updated_at`
  - `is_generic`: `$this->resource->isGeneric()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', PayrollEmployeeProfile::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/payroll/employee-profiles/{employeeId}`

- **Route Name**: `api.v1.payroll.employee-profiles.save`
- **Action**: `Modules\Payroll\Http\Controllers\EmployeePayrollDataController@saveProfile`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`, `App\Http\Middleware\LogSensitiveDataReadAccess:payroll_employee_profiles`

#### Parametri di Route e Query String
- **Route Params**: `employeeId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Payroll\Http\Requests\SaveEmployeeProfileRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `social_security_number`: `['sometimes', 'nullable', 'string', 'max:30', Rule::when($isSwiss, 'regex:/^756\.?\d{4}\.?\d{4}\.?\d{2}$/')]`
    - `iban`: `['sometimes', 'nullable', 'string', 'max:34']`
    - `qr_iban`: `['sometimes', 'nullable', 'string', 'max:34', static function (string $attribute, mixed $value, Closure $fail): void {
    if (is_string($value) && $value !== '' && !app(QrBillGeneratorService::class)->isValidQrIban($value)) {
        $fail(__('hcm_master_data.payroll.qr_iban_invalid'));
    }
}]`
    - `street`: `['sometimes', 'nullable', 'string', 'max:255']`
    - `house_number`: `['sometimes', 'nullable', 'string', 'max:20']`
    - `postal_code`: `['sometimes', 'nullable', 'string', 'max:20']`
    - `city`: `['sometimes', 'nullable', 'string', 'max:255']`
    - `gender`: `['sometimes', 'nullable', Rule::in(['M', 'F'])]`
    - `residence_permit`: `['sometimes', 'nullable', Rule::in(PayrollRules::Permits)]`
    - `residence_country`: `['sometimes', 'string', 'size:2']`
    - `residence_canton`: `['sometimes', 'nullable', Rule::in(PayrollRules::Cantons)]`
    - `work_canton`: `['sometimes', 'nullable', Rule::in(PayrollRules::Cantons)]`
    - `civil_status`: `['sometimes', 'nullable', 'string', 'max:30']`
    - `church_tax`: `['sometimes', 'boolean']`
    - `pay_type`: `['sometimes', Rule::in(['monthly', 'hourly'])]`
    - `salary_installments_per_year`: `['sometimes', 'integer', 'between:12,14']`
    - `hourly_wage`: `['sometimes', 'numeric', 'min:0']`
    - `weekly_hours`: `['sometimes', 'numeric', 'between:0,80']`
    - `holiday_weeks`: `['sometimes', 'integer', 'between:0,12']`
    - `is_fixed_term_contract`: `['sometimes', 'boolean']`
    - `is_withholding_tax_subject`: `['sometimes', 'boolean']`
    - `withholding_tax_code`: `[Rule::requiredIf($this->boolean('is_withholding_tax_subject')), 'nullable', 'string', 'regex:/^[A-Z][0-9][NY]$/']`
    - `withholding_tax_rate_percent`: `['sometimes', 'nullable', 'numeric', 'between:0,100']`
    - `birth_place`: `['sometimes', 'nullable', 'string', 'max:255']`
    - `italian_tax_code`: `['sometimes', 'nullable', 'string', 'regex:/^[A-Z0-9]{16}$/']`
    - `frontier_regime`: `['sometimes', 'nullable', Rule::enum(FrontierRegime::class)]`
    - `frontier_status_valid_from`: `['sometimes', 'nullable', 'date_format:Y-m-d']`
    - `frontier_commune_in_zone`: `['sometimes', 'nullable', 'boolean']`
    - `frontier_returns_daily`: `['sometimes', 'boolean']`
    - `frontier_apply_80_percent_basis`: `['sometimes', 'boolean']`
    - `waive_retiree_allowance`: `['sometimes', 'boolean']`
    - `extrapolate_qst_to_full_time`: `['sometimes', 'boolean']`
    - `other_employment_fte_percent`: `['sometimes', 'numeric', 'between:0,100']`
    - `qst_rate_determining_percent`: `['sometimes', 'nullable', 'numeric', 'between:0,100']`
    - `swiss_permit_type`: `['sometimes', 'nullable', Rule::in(PayrollRules::Permits)]`
    - `swiss_permit_number`: `['sometimes', 'nullable', 'string', 'max:80']`
    - `swiss_permit_valid_until`: `['sometimes', 'nullable', 'date_format:Y-m-d']`
    - `spouse_work_status`: `['sometimes', 'nullable', 'string', 'max:30']`
    - `religion_code`: `['sometimes', 'nullable', 'string', 'max:30']`
    - `single_parent_concubinage`: `['sometimes', 'boolean']`
    - `ccl_zone`: `['sometimes', 'nullable', 'string', 'max:30']`
    - `non_occupational_accident_rate_percent`: `$rate`
    - `occupational_accident_rate_percent`: `$rate`
    - `daily_sickness_rate_percent`: `$rate`
    - `family_allowance_fund_rate_percent`: `$rate`
    - `pension_fund_employee_rate_percent`: `['sometimes', 'nullable', 'numeric', 'between:0,100']`
    - `regional_surcharge_rate_percent`: `$rate`
    - `municipal_surcharge_rate_percent`: `$rate`
    - `collective_agreement_code`: `['sometimes', 'nullable', 'string', 'max:30']`
    - `contract_level`: `['sometimes', 'nullable', 'string', 'max:30']`
    - `inps_qualification`: `['sometimes', 'nullable', 'string', 'max:30']`
    - `region_code`: `['sometimes', 'nullable', 'string', 'max:10']`
    - `municipality_code`: `['sometimes', 'nullable', 'string', 'max:10']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Payroll\Http\Resources\PayrollEmployeeProfileResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `employee_id`: `$this->employee_id`
  - `social_security_number`: `$this->social_security_number`
  - `iban`: `$this->iban`
  - `qr_iban`: `$this->qr_iban`
  - `iban_warnings`: `$this->iban !== null && $this->iban !== '' && !app(QrBillGeneratorService::class)->validateIbanChecksum((string) $this->iban) ? ['iban_checksum_invalid'] : []`
  - `street`: `$this->street`
  - `house_number`: `$this->house_number`
  - `postal_code`: `$this->postal_code`
  - `city`: `$this->city`
  - `gender`: `$this->gender`
  - `residence_permit`: `$this->residence_permit`
  - `residence_country`: `$this->residence_country`
  - `residence_canton`: `$this->residence_canton`
  - `work_canton`: `$this->work_canton`
  - `civil_status`: `$this->civil_status`
  - `church_tax`: `$this->church_tax`
  - `pay_type`: `$this->pay_type`
  - `salary_installments_per_year`: `$this->salary_installments_per_year`
  - `hourly_wage`: `$this->hourly_wage`
  - `weekly_hours`: `$this->weekly_hours`
  - `holiday_weeks`: `$this->holiday_weeks`
  - `is_fixed_term_contract`: `$this->is_fixed_term_contract`
  - `is_withholding_tax_subject`: `$this->is_withholding_tax_subject`
  - `withholding_tax_code`: `$this->withholding_tax_code`
  - `withholding_tax_rate_percent`: `$this->withholding_tax_rate_percent`
  - `non_occupational_accident_rate_percent`: `$this->non_occupational_accident_rate_percent`
  - `occupational_accident_rate_percent`: `$this->occupational_accident_rate_percent`
  - `daily_sickness_rate_percent`: `$this->daily_sickness_rate_percent`
  - `family_allowance_fund_rate_percent`: `$this->family_allowance_fund_rate_percent`
  - `pension_fund_employee_rate_percent`: `$this->pension_fund_employee_rate_percent`
  - `regional_surcharge_rate_percent`: `$this->regional_surcharge_rate_percent`
  - `municipal_surcharge_rate_percent`: `$this->municipal_surcharge_rate_percent`
  - `collective_agreement_code`: `$this->collective_agreement_code`
  - `contract_level`: `$this->contract_level`
  - `inps_qualification`: `$this->inps_qualification`
  - `region_code`: `$this->region_code`
  - `municipality_code`: `$this->municipality_code`
  - `birth_place`: `$this->birth_place`
  - `italian_tax_code`: `$this->italian_tax_code`
  - `frontier_regime`: `$this->frontier_regime`
  - `frontier_status_valid_from`: `$this->dateOnly('frontier_status_valid_from')`
  - `frontier_commune_in_zone`: `$this->frontier_commune_in_zone`
  - `frontier_returns_daily`: `$this->frontier_returns_daily`
  - `ccl_zone`: `$this->ccl_zone`
  - `created_at`: `$this->created_at`
  - `updated_at`: `$this->updated_at`
  - `is_generic`: `$this->resource->isGeneric()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', PayrollEmployeeProfile::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/payroll/exports/cu`

- **Route Name**: `api.v1.payroll.exports.cu`
- **Action**: `Modules\Payroll\Http\Controllers\PayrollExportController@certificazioneUnica`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`, `App\Http\Middleware\LogSensitiveDataReadAccess:swissdec_exports`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Payroll\Http\Requests\PayrollYearExportRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `year`: `PayrollRules::period()['year']`
    - `version`: `['sometimes', 'string', 'in:5.0,6.0']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'export', PayrollRun::class`
- **Service / Action Calls**: `$this->filings->cuData()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/payroll/exports/f24`

- **Route Name**: `api.v1.payroll.exports.f24`
- **Action**: `Modules\Payroll\Http\Controllers\PayrollExportController@f24`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`, `App\Http\Middleware\LogSensitiveDataReadAccess:swissdec_exports`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Payroll\Http\Requests\PayrollMonthExportRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `return PayrollRules::period();`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'export', PayrollRun::class`
- **Service / Action Calls**: `$this->filings->payrollF24()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/payroll/exports/frontier-exchange`

- **Route Name**: `api.v1.payroll.exports.frontier-exchange`
- **Action**: `Modules\Payroll\Http\Controllers\PayrollComplianceController@exportFrontierExchange`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`, `Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Payroll\Http\Requests\PayrollYearExportRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `year`: `PayrollRules::period()['year']`
    - `version`: `['sometimes', 'string', 'in:5.0,6.0']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'export', PayrollRun::class`
- **Service / Action Calls**: `$this->frontier->exchangeFile()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/payroll/exports/joint-commission-report`

- **Route Name**: `api.v1.payroll.exports.joint-commission-report`
- **Action**: `Modules\Payroll\Http\Controllers\ShortTimeController@exportJointCommissionReport`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`, `Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Payroll\Http\Requests\ConstructionReportRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `agreement_code`: `['required', 'string', 'max:30']`
    - `accounting_year`: `['required', 'integer', 'between:2000,2100']`
    - `employee_id`: `['sometimes', 'uuid', TenantScopedRules::exists('hr_employees')]`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'export', PayrollRun::class`
- **Service / Action Calls**: `$this->construction->jointCommissionFile()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/payroll/exports/salary-declaration`

- **Route Name**: `api.v1.payroll.exports.salary-declaration`
- **Action**: `Modules\Payroll\Http\Controllers\PayrollExportController@salaryDeclaration`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`, `App\Http\Middleware\LogSensitiveDataReadAccess:swissdec_exports`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Payroll\Http\Requests\PayrollYearExportRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `year`: `PayrollRules::period()['year']`
    - `version`: `['sometimes', 'string', 'in:5.0,6.0']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'export', PayrollRun::class`
- **Service / Action Calls**: `$this->filings->salaryDeclaration()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/payroll/exports/uniemens`

- **Route Name**: `api.v1.payroll.exports.uniemens`
- **Action**: `Modules\Payroll\Http\Controllers\PayrollExportController@uniEmens`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`, `App\Http\Middleware\LogSensitiveDataReadAccess:swissdec_exports`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Payroll\Http\Requests\PayrollMonthExportRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `return PayrollRules::period();`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'export', PayrollRun::class`
- **Service / Action Calls**: `$this->filings->uniEmensData()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/payroll/exports/withholding-statement`

- **Route Name**: `api.v1.payroll.exports.withholding-statement`
- **Action**: `Modules\Payroll\Http\Controllers\PayrollComplianceController@exportWithholdingStatement`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`, `Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Payroll\Http\Requests\WithholdingStatementRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `year`: `['required', 'integer', 'between:2000,2100']`
    - `period_type`: `['required', Rule::in(PayrollWithholdingStatement::PeriodTypes)]`
    - `period`: `['required', 'integer', 'min:1', function (string $attribute, mixed $value, Closure $fail): void {
    $maximum = match ($this->input('period_type')) {
        PayrollWithholdingStatement::Monthly => 12,
        PayrollWithholdingStatement::Quarterly => 4,
        default => 1,
    };
    if ((int) $value > $maximum) {
        $fail("Il periodo non può superare {$maximum}.");
    }
}]`
    - `canton`: `[Rule::requiredIf($this->isMethod('post') || $this->routeIs('api.v1.payroll.exports.withholding-statement')), 'nullable', Rule::in(PayrollRules::Cantons)]`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'export', PayrollRun::class`
- **Service / Action Calls**: `$this->statements->file()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/payroll/family-allowance-rates`

- **Route Name**: `api.v1.payroll.family-allowance-rates.index`
- **Action**: `Modules\Payroll\Http\Controllers\PayrollLegalTablesController@familyAllowanceRates`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Payroll\Http\Resources\PayrollFamilyAllowanceRateResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `canton`: `$this->canton`
  - `valid_from`: `$this->dateOnly('valid_from')`
  - `child_allowance`: `$this->child_allowance`
  - `education_allowance`: `$this->education_allowance`
  - `created_at`: `$this->created_at`
  - `updated_at`: `$this->updated_at`
  - `is_generic`: `$this->resource->isGeneric()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', PayrollFamilyAllowanceRate::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/payroll/family-allowance-rates`

- **Route Name**: `api.v1.payroll.family-allowance-rates.store`
- **Action**: `Modules\Payroll\Http\Controllers\PayrollLegalTablesController@storeFamilyAllowanceRate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Payroll\Http\Requests\SaveFamilyAllowanceRateRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `canton`: `['required', Rule::in(PayrollRules::Cantons)]`
    - `valid_from`: `['required', 'date_format:Y-m-d']`
    - `child_allowance`: `['required', 'numeric', 'min:215']`
    - `education_allowance`: `['required', 'numeric', 'min:268']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Payroll\Http\Resources\PayrollFamilyAllowanceRateResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `canton`: `$this->canton`
  - `valid_from`: `$this->dateOnly('valid_from')`
  - `child_allowance`: `$this->child_allowance`
  - `education_allowance`: `$this->education_allowance`
  - `created_at`: `$this->created_at`
  - `updated_at`: `$this->updated_at`
  - `is_generic`: `$this->resource->isGeneric()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', PayrollFamilyAllowanceRate::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/payroll/family-allowance-rates/{id}`

- **Route Name**: `api.v1.payroll.family-allowance-rates.update`
- **Action**: `Modules\Payroll\Http\Controllers\PayrollLegalTablesController@updateFamilyAllowanceRate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Payroll\Http\Requests\SaveFamilyAllowanceRateRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `canton`: `['required', Rule::in(PayrollRules::Cantons)]`
    - `valid_from`: `['required', 'date_format:Y-m-d']`
    - `child_allowance`: `['required', 'numeric', 'min:215']`
    - `education_allowance`: `['required', 'numeric', 'min:268']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Payroll\Http\Resources\PayrollFamilyAllowanceRateResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `canton`: `$this->canton`
  - `valid_from`: `$this->dateOnly('valid_from')`
  - `child_allowance`: `$this->child_allowance`
  - `education_allowance`: `$this->education_allowance`
  - `created_at`: `$this->created_at`
  - `updated_at`: `$this->updated_at`
  - `is_generic`: `$this->resource->isGeneric()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $rate`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/payroll/family-allowance-rates/{id}`

- **Route Name**: `api.v1.payroll.family-allowance-rates.destroy`
- **Action**: `Modules\Payroll\Http\Controllers\PayrollLegalTablesController@destroyFamilyAllowanceRate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $rate`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/payroll/frontier-workers`

- **Route Name**: `api.v1.payroll.frontier-workers.index`
- **Action**: `Modules\Payroll\Http\Controllers\PayrollComplianceController@frontierWorkers`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`, `Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Payroll\Http\Requests\PayrollYearExportRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `year`: `PayrollRules::period()['year']`
    - `version`: `['sometimes', 'string', 'in:5.0,6.0']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->frontier->overview((int) $request->validated('year'))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', PayrollRun::class`
- **Service / Action Calls**: `$this->frontier->overview()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/payroll/frontier-workers/{employeeId}/nights`

- **Route Name**: `api.v1.payroll.frontier-workers.nights`
- **Action**: `Modules\Payroll\Http\Controllers\PayrollComplianceController@saveFrontierNights`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`, `Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun`

#### Parametri di Route e Query String
- **Route Params**: `employeeId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Payroll\Http\Requests\SaveFrontierYearRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `year`: `['required', 'integer', 'between:2024,2100']`
    - `nights_away`: `['required', 'integer', 'between:0,366']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', PayrollRun::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/payroll/hiring-simulations`

- **Route Name**: `api.v1.payroll.hiring-simulations.store`
- **Action**: `Modules\Payroll\Http\Controllers\PayrollExtrasController@simulateHiring`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll,read`, `Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Payroll\Http\Requests\SimulateHiringRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `year`: `['required', 'integer', 'between:2000,2100']`
    - `annual_gross`: `['required_without:target_net_monthly', 'prohibits:target_net_monthly', 'nullable', 'numeric', 'gt:0', 'max:100000000']`
    - `target_net_monthly`: `['required_without:annual_gross', 'nullable', 'numeric', 'gt:0', 'max:10000000']`
    - `date_of_birth`: `['nullable', 'date_format:Y-m-d']`
    - `fte_ratio`: `['nullable', 'numeric', 'gt:0', 'max:1']`
    - `salary_installments_per_year`: `['nullable', 'integer', 'between:12,14']`
    - `withholding_tax_rate_percent`: `['nullable', 'numeric', 'between:0,100']`
    - `pension_fund_employee_rate_percent`: `['nullable', 'numeric', 'between:0,100']`
    - `residence_country`: `['nullable', 'string', 'size:2']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->simulations->simulate($this->tenant(), $request->validated())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'simulate', PayrollRun::class`
- **Service / Action Calls**: `$this->simulations->simulate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/payroll/inputs`

- **Route Name**: `api.v1.payroll.inputs.index`
- **Action**: `Modules\Payroll\Http\Controllers\EmployeePayrollDataController@inputs`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Payroll\Http\Requests\ListEmployeeDocumentsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `employee_id`: `['nullable', 'uuid']`
    - `year`: `['nullable', 'integer', 'between:2000,2100']`
    - `month`: `['nullable', 'integer', 'between:1,12']`
    - `per_page`: `['nullable', 'integer', 'between:1,100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Payroll\Http\Resources\PayrollInputResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `employee_id`: `$this->employee_id`
  - `year`: `$this->year`
  - `month`: `$this->month`
  - `wage_type_code`: `$this->wage_type_code`
  - `quantity`: `$this->quantity`
  - `rate`: `$this->rate`
  - `amount`: `$this->amount`
  - `note`: `$this->note`
  - `created_at`: `$this->created_at`
  - `updated_at`: `$this->updated_at`
  - `is_generic`: `$this->resource->isGeneric()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', PayrollInput::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/payroll/inputs`

- **Route Name**: `api.v1.payroll.inputs.store`
- **Action**: `Modules\Payroll\Http\Controllers\EmployeePayrollDataController@storeInput`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Payroll\Http\Requests\SavePayrollInputRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `employee_id`: `['required', 'uuid']`
    - `wage_type_code`: `['required', 'string', 'max:6']`
    - `quantity`: `['sometimes', 'numeric']`
    - `rate`: `['sometimes', 'numeric']`
    - `amount`: `['sometimes', 'numeric']`
    - `note`: `['sometimes', 'nullable', 'string', 'max:255']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Payroll\Http\Resources\PayrollInputResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `employee_id`: `$this->employee_id`
  - `year`: `$this->year`
  - `month`: `$this->month`
  - `wage_type_code`: `$this->wage_type_code`
  - `quantity`: `$this->quantity`
  - `rate`: `$this->rate`
  - `amount`: `$this->amount`
  - `note`: `$this->note`
  - `created_at`: `$this->created_at`
  - `updated_at`: `$this->updated_at`
  - `is_generic`: `$this->resource->isGeneric()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', PayrollInput::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/payroll/inputs/{id}`

- **Route Name**: `api.v1.payroll.inputs.update`
- **Action**: `Modules\Payroll\Http\Controllers\EmployeePayrollDataController@updateInput`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Payroll\Http\Requests\SavePayrollInputRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `employee_id`: `['required', 'uuid']`
    - `wage_type_code`: `['required', 'string', 'max:6']`
    - `quantity`: `['sometimes', 'numeric']`
    - `rate`: `['sometimes', 'numeric']`
    - `amount`: `['sometimes', 'numeric']`
    - `note`: `['sometimes', 'nullable', 'string', 'max:255']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Payroll\Http\Resources\PayrollInputResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `employee_id`: `$this->employee_id`
  - `year`: `$this->year`
  - `month`: `$this->month`
  - `wage_type_code`: `$this->wage_type_code`
  - `quantity`: `$this->quantity`
  - `rate`: `$this->rate`
  - `amount`: `$this->amount`
  - `note`: `$this->note`
  - `created_at`: `$this->created_at`
  - `updated_at`: `$this->updated_at`
  - `is_generic`: `$this->resource->isGeneric()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $input`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/payroll/inputs/{id}`

- **Route Name**: `api.v1.payroll.inputs.destroy`
- **Action**: `Modules\Payroll\Http\Controllers\EmployeePayrollDataController@destroyInput`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $input`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/payroll/legal-parameters`

- **Route Name**: `api.v1.payroll.legal-parameters.index`
- **Action**: `Modules\Payroll\Http\Controllers\PayrollComplianceController@legalParameters`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`, `Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Payroll\Http\Resources\PayrollRecordResource`
  - `__spread_0__`: `parent::toArray($request)`
  - `is_generic`: `$this->resource->isGeneric()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', PayrollRun::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/payroll/legal-parameters/{topic}/{year}`

- **Route Name**: `api.v1.payroll.legal-parameters.save`
- **Action**: `Modules\Payroll\Http\Controllers\PayrollComplianceController@saveLegalParameters`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`, `Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun`

#### Parametri di Route e Query String
- **Route Params**: `topic`, `year`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Payroll\Http\Requests\SaveLegalParametersRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `parameters`: `['required', 'array']`
    - `source`: `['required', 'string', 'min:5', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', PayrollRun::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/payroll/payslips`

- **Route Name**: `api.v1.payroll.payslips.index`
- **Action**: `Modules\Payroll\Http\Controllers\PayslipController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `App\Http\Middleware\LogSensitiveDataReadAccess:payroll_payslips`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Payroll\Http\Requests\ListEmployeeDocumentsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `employee_id`: `['nullable', 'uuid']`
    - `year`: `['nullable', 'integer', 'between:2000,2100']`
    - `month`: `['nullable', 'integer', 'between:1,12']`
    - `per_page`: `['nullable', 'integer', 'between:1,100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Payroll\Http\Resources\PayrollPayslipResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `payroll_run_id`: `$this->payroll_run_id`
  - `employee_id`: `$this->employee_id`
  - `year`: `$this->year`
  - `month`: `$this->month`
  - `employee_name`: `$this->employee_name`
  - `paid_days`: `$this->paid_days`
  - `currency`: `$this->relationLoaded('run') ? $this->run->currency : null`
  - `gross_salary`: `$this->gross_salary`
  - `ahv_basis`: `$this->ahv_basis`
  - `alv_basis`: `$this->alv_basis`
  - `uvg_basis`: `$this->uvg_basis`
  - `ktg_basis`: `$this->ktg_basis`
  - `bvg_insured_salary`: `$this->bvg_insured_salary`
  - `withholding_tax_basis`: `$this->withholding_tax_basis`
  - `withholding_tax_rate_percent`: `$this->withholding_tax_rate_percent`
  - `withholding_tax_code`: `$this->withholding_tax_code`
  - `withholding_tax_canton`: `$this->withholding_tax_canton`
  - `employee_deductions`: `$this->employee_deductions`
  - `net_salary`: `$this->net_salary`
  - `payout_amount`: `$this->payout_amount`
  - `employer_contributions`: `$this->employer_contributions`
  - `warnings`: `$this->warnings`
  - `created_at`: `$this->created_at`
  - `updated_at`: `$this->updated_at`
  - `is_generic`: `$this->resource->isGeneric()`
  - `lines`: `PayrollPayslipLineResource::collection($this->whenLoaded('lines'))`
  - **Nested Resource `Modules\Payroll\Http\Resources\PayrollPayslipLineResource`**:
    - `id`: `$this->id`
    - `tenant_id`: `$this->tenant_id`
    - `payslip_id`: `$this->payslip_id`
    - `wage_type_code`: `$this->wage_type_code`
    - `description`: `$this->description`
    - `kind`: `$this->kind`
    - `quantity`: `$this->quantity`
    - `rate`: `$this->rate`
    - `amount`: `$this->amount`
    - `certificate_box`: `$this->certificate_box`
    - `sort_order`: `$this->sort_order`
    - `created_at`: `$this->created_at`
    - `updated_at`: `$this->updated_at`
    - `is_generic`: `$this->resource->isGeneric()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', Payslip::class`; `'viewEmployee', [Payslip::class, (string`
- **Service / Action Calls**: `$this->access->viewAllEmployees()`, `$this->access->ownEmployeeIds()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($employeeId !== null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/payroll/payslips/{id}`

- **Route Name**: `api.v1.payroll.payslips.show`
- **Action**: `Modules\Payroll\Http\Controllers\PayslipController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `App\Http\Middleware\LogSensitiveDataReadAccess:payroll_payslips`, `App\Http\Middleware\AuditSensitiveAccess:Payslip,VIEWED`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Payroll\Http\Resources\PayrollPayslipResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `payroll_run_id`: `$this->payroll_run_id`
  - `employee_id`: `$this->employee_id`
  - `year`: `$this->year`
  - `month`: `$this->month`
  - `employee_name`: `$this->employee_name`
  - `paid_days`: `$this->paid_days`
  - `currency`: `$this->relationLoaded('run') ? $this->run->currency : null`
  - `gross_salary`: `$this->gross_salary`
  - `ahv_basis`: `$this->ahv_basis`
  - `alv_basis`: `$this->alv_basis`
  - `uvg_basis`: `$this->uvg_basis`
  - `ktg_basis`: `$this->ktg_basis`
  - `bvg_insured_salary`: `$this->bvg_insured_salary`
  - `withholding_tax_basis`: `$this->withholding_tax_basis`
  - `withholding_tax_rate_percent`: `$this->withholding_tax_rate_percent`
  - `withholding_tax_code`: `$this->withholding_tax_code`
  - `withholding_tax_canton`: `$this->withholding_tax_canton`
  - `employee_deductions`: `$this->employee_deductions`
  - `net_salary`: `$this->net_salary`
  - `payout_amount`: `$this->payout_amount`
  - `employer_contributions`: `$this->employer_contributions`
  - `warnings`: `$this->warnings`
  - `created_at`: `$this->created_at`
  - `updated_at`: `$this->updated_at`
  - `is_generic`: `$this->resource->isGeneric()`
  - `lines`: `PayrollPayslipLineResource::collection($this->whenLoaded('lines'))`
  - **Nested Resource `Modules\Payroll\Http\Resources\PayrollPayslipLineResource`**:
    - `id`: `$this->id`
    - `tenant_id`: `$this->tenant_id`
    - `payslip_id`: `$this->payslip_id`
    - `wage_type_code`: `$this->wage_type_code`
    - `description`: `$this->description`
    - `kind`: `$this->kind`
    - `quantity`: `$this->quantity`
    - `rate`: `$this->rate`
    - `amount`: `$this->amount`
    - `certificate_box`: `$this->certificate_box`
    - `sort_order`: `$this->sort_order`
    - `created_at`: `$this->created_at`
    - `updated_at`: `$this->updated_at`
    - `is_generic`: `$this->resource->isGeneric()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $payslip`
- **Eager Loading (`with`/`load`)**: `'lines'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/payroll/payslips/{id}/pdf`

- **Route Name**: `api.v1.payroll.payslips.pdf`
- **Action**: `Modules\Payroll\Http\Controllers\PayslipController@pdf`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `App\Http\Middleware\LogSensitiveDataReadAccess:payroll_payslips`, `App\Http\Middleware\AuditSensitiveAccess:Payslip,EXPORTED,pdf`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $payslip`
- **Service / Action Calls**: `$this->documents->payslip()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/payroll/reports/labour-cost`

- **Route Name**: `api.v1.payroll.reports.labour-cost`
- **Action**: `Modules\Payroll\Http\Controllers\PayrollExtrasController@labourCost`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`, `Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Payroll\Http\Requests\LabourCostReportRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `year`: `['required', 'integer', 'between:2000,2100']`
    - `month`: `['nullable', 'integer', 'between:1,12']`
    - `group_by`: `['nullable', Rule::in(['department', 'site'])]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->labourCost->report((int) $request->validated('year'), $request->validated('month') === null ? null : (int) $request->validated('month'), (string) $request->validated('group_by', 'department'))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'export', PayrollRun::class`
- **Service / Action Calls**: `$this->labourCost->report()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/payroll/reports/year-end`

- **Route Name**: `api.v1.payroll.reports.year-end`
- **Action**: `Modules\Payroll\Http\Controllers\PayrollReportController@yearEnd`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Payroll\Http\Requests\PayrollYearExportRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `year`: `PayrollRules::period()['year']`
    - `version`: `['sometimes', 'string', 'in:5.0,6.0']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => ['year' => $year, 'employees' => $summaries]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'export', PayrollRun::class`
- **Service / Action Calls**: `$this->reports->yearEndSummary()`, `$this->reports->yearEndCsv()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($this->wantsCsv($request))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/payroll/runs`

- **Route Name**: `api.v1.payroll.runs.index`
- **Action**: `Modules\Payroll\Http\Controllers\PayrollRunController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `year`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Payroll\Http\Resources\PayrollRunResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `year`: `$this->year`
  - `month`: `$this->month`
  - `country`: `$this->country`
  - `currency`: `$this->currency`
  - `status`: `$this->status`
  - `payment_date`: `$this->dateOnly('payment_date')`
  - `calculated_at`: `$this->calculated_at`
  - `approved_at`: `$this->approved_at`
  - `approved_by`: `$this->approved_by`
  - `finalized_at`: `$this->finalized_at`
  - `finalized_by`: `$this->finalized_by`
  - `reopened_at`: `$this->reopened_at`
  - `reopened_by`: `$this->reopened_by`
  - `reopen_reason`: `$this->reopen_reason`
  - `reopen_count`: `$this->reopen_count`
  - `employees_count`: `$this->whenHas('employees_count')`
  - `total_gross`: `$this->whenHas('total_gross')`
  - `total_net`: `$this->whenHas('total_net')`
  - `created_at`: `$this->created_at`
  - `updated_at`: `$this->updated_at`
  - `is_generic`: `$this->resource->isGeneric()`
  - `payslips`: `PayrollPayslipResource::collection($this->whenLoaded('payslips'))`
  - `events`: `PayrollRunEventResource::collection($this->whenLoaded('events'))`
  - **Nested Resource `Modules\Payroll\Http\Resources\PayrollPayslipResource`**:
    - `id`: `$this->id`
    - `tenant_id`: `$this->tenant_id`
    - `payroll_run_id`: `$this->payroll_run_id`
    - `employee_id`: `$this->employee_id`
    - `year`: `$this->year`
    - `month`: `$this->month`
    - `employee_name`: `$this->employee_name`
    - `paid_days`: `$this->paid_days`
    - `currency`: `$this->relationLoaded('run') ? $this->run->currency : null`
    - `gross_salary`: `$this->gross_salary`
    - `ahv_basis`: `$this->ahv_basis`
    - `alv_basis`: `$this->alv_basis`
    - `uvg_basis`: `$this->uvg_basis`
    - `ktg_basis`: `$this->ktg_basis`
    - `bvg_insured_salary`: `$this->bvg_insured_salary`
    - `withholding_tax_basis`: `$this->withholding_tax_basis`
    - `withholding_tax_rate_percent`: `$this->withholding_tax_rate_percent`
    - `withholding_tax_code`: `$this->withholding_tax_code`
    - `withholding_tax_canton`: `$this->withholding_tax_canton`
    - `employee_deductions`: `$this->employee_deductions`
    - `net_salary`: `$this->net_salary`
    - `payout_amount`: `$this->payout_amount`
    - `employer_contributions`: `$this->employer_contributions`
    - `warnings`: `$this->warnings`
    - `created_at`: `$this->created_at`
    - `updated_at`: `$this->updated_at`
    - `is_generic`: `$this->resource->isGeneric()`
    - `lines`: `PayrollPayslipLineResource::collection($this->whenLoaded('lines'))`
  - **Nested Resource `Modules\Payroll\Http\Resources\PayrollRunEventResource`**:
    - `id`: `$this->id`
    - `tenant_id`: `$this->tenant_id`
    - `payroll_run_id`: `$this->payroll_run_id`
    - `action`: `$this->action`
    - `reason`: `$this->reason`
    - `totals`: `$this->totals`
    - `actor_id`: `$this->actor_id`
    - `actor_name`: `$this->actor_name`
    - `occurred_at`: `$this->occurred_at`
    - `created_at`: `$this->created_at`
    - `is_generic`: `$this->resource->isGeneric()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', PayrollRun::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/payroll/runs/calculate`

- **Route Name**: `api.v1.payroll.runs.calculate`
- **Action**: `Modules\Payroll\Http\Controllers\PayrollRunController@calculate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Payroll\Http\Requests\CalculatePayrollRunRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `payment_date`: `['nullable', 'date_format:Y-m-d']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Payroll\Http\Resources\PayrollRunResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `year`: `$this->year`
  - `month`: `$this->month`
  - `country`: `$this->country`
  - `currency`: `$this->currency`
  - `status`: `$this->status`
  - `payment_date`: `$this->dateOnly('payment_date')`
  - `calculated_at`: `$this->calculated_at`
  - `approved_at`: `$this->approved_at`
  - `approved_by`: `$this->approved_by`
  - `finalized_at`: `$this->finalized_at`
  - `finalized_by`: `$this->finalized_by`
  - `reopened_at`: `$this->reopened_at`
  - `reopened_by`: `$this->reopened_by`
  - `reopen_reason`: `$this->reopen_reason`
  - `reopen_count`: `$this->reopen_count`
  - `employees_count`: `$this->whenHas('employees_count')`
  - `total_gross`: `$this->whenHas('total_gross')`
  - `total_net`: `$this->whenHas('total_net')`
  - `created_at`: `$this->created_at`
  - `updated_at`: `$this->updated_at`
  - `is_generic`: `$this->resource->isGeneric()`
  - `payslips`: `PayrollPayslipResource::collection($this->whenLoaded('payslips'))`
  - `events`: `PayrollRunEventResource::collection($this->whenLoaded('events'))`
  - **Nested Resource `Modules\Payroll\Http\Resources\PayrollPayslipResource`**:
    - `id`: `$this->id`
    - `tenant_id`: `$this->tenant_id`
    - `payroll_run_id`: `$this->payroll_run_id`
    - `employee_id`: `$this->employee_id`
    - `year`: `$this->year`
    - `month`: `$this->month`
    - `employee_name`: `$this->employee_name`
    - `paid_days`: `$this->paid_days`
    - `currency`: `$this->relationLoaded('run') ? $this->run->currency : null`
    - `gross_salary`: `$this->gross_salary`
    - `ahv_basis`: `$this->ahv_basis`
    - `alv_basis`: `$this->alv_basis`
    - `uvg_basis`: `$this->uvg_basis`
    - `ktg_basis`: `$this->ktg_basis`
    - `bvg_insured_salary`: `$this->bvg_insured_salary`
    - `withholding_tax_basis`: `$this->withholding_tax_basis`
    - `withholding_tax_rate_percent`: `$this->withholding_tax_rate_percent`
    - `withholding_tax_code`: `$this->withholding_tax_code`
    - `withholding_tax_canton`: `$this->withholding_tax_canton`
    - `employee_deductions`: `$this->employee_deductions`
    - `net_salary`: `$this->net_salary`
    - `payout_amount`: `$this->payout_amount`
    - `employer_contributions`: `$this->employer_contributions`
    - `warnings`: `$this->warnings`
    - `created_at`: `$this->created_at`
    - `updated_at`: `$this->updated_at`
    - `is_generic`: `$this->resource->isGeneric()`
    - `lines`: `PayrollPayslipLineResource::collection($this->whenLoaded('lines'))`
  - **Nested Resource `Modules\Payroll\Http\Resources\PayrollRunEventResource`**:
    - `id`: `$this->id`
    - `tenant_id`: `$this->tenant_id`
    - `payroll_run_id`: `$this->payroll_run_id`
    - `action`: `$this->action`
    - `reason`: `$this->reason`
    - `totals`: `$this->totals`
    - `actor_id`: `$this->actor_id`
    - `actor_name`: `$this->actor_name`
    - `occurred_at`: `$this->occurred_at`
    - `created_at`: `$this->created_at`
    - `is_generic`: `$this->resource->isGeneric()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'calculate', PayrollRun::class`
- **Service / Action Calls**: `$this->runs->calculate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/payroll/runs/preview`

- **Route Name**: `api.v1.payroll.runs.preview`
- **Action**: `Modules\Payroll\Http\Controllers\PayrollRunController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll,read`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Payroll\Http\Requests\PreviewPayrollRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `employee_id`: `['required', 'uuid']`
    - `target_month`: `['nullable', 'date_format:Y-m-d']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => self::presentPreview($this->calculator->preview($this->tenant(), $employee, $target->year, $target->month))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'simulate', PayrollRun::class`
- **Service / Action Calls**: `$this->calculator->preview()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/payroll/runs/simulate`

- **Route Name**: `api.v1.payroll.runs.simulate`
- **Action**: `Modules\Payroll\Http\Controllers\PayrollRunController@simulate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll,read`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Payroll\Http\Requests\SimulatePayrollRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `employee_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Payroll\Http\Resources\PayrollSimulatedPayslipResource`
  - `employee_id`: `$this->payslip->employeeId`
  - `employee_name`: `$this->payslip->employeeName`
  - `year`: `$this->payslip->year`
  - `month`: `$this->payslip->month`
  - `paid_days`: `$this->payslip->paidDays`
  - `gross_salary`: `$this->payslip->grossSalary`
  - `ahv_basis`: `$this->payslip->ahvBasis`
  - `alv_basis`: `$this->payslip->alvBasis`
  - `uvg_basis`: `$this->payslip->uvgBasis`
  - `ktg_basis`: `$this->payslip->ktgBasis`
  - `bvg_insured_salary`: `$this->payslip->bvgInsuredSalary`
  - `withholding_tax_basis`: `$this->payslip->withholdingTaxBasis`
  - `withholding_tax_rate_percent`: `$this->payslip->withholdingTaxRatePercent`
  - `withholding_tax_code`: `$this->payslip->withholdingTaxCode`
  - `withholding_tax_canton`: `$this->payslip->withholdingTaxCanton`
  - `employee_deductions`: `$this->payslip->employeeDeductions`
  - `net_salary`: `$this->payslip->netSalary`
  - `payout_amount`: `$this->payslip->payoutAmount`
  - `employer_contributions`: `$this->payslip->employerContributions`
  - `warnings`: `$this->payslip->warnings`
  - `lines`: `array_map(static fn($line): array => ['wage_type_code' => $line->wageTypeCode, 'description' => $line->description, 'kind' => $line->kind, 'quantity' => $line->quantity, 'rate' => $line->rate, 'amount' => $line->amount], $this->lines)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'simulate', PayrollRun::class`
- **Service / Action Calls**: `$this->calculator->calculate()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($employeeId !== null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/payroll/runs/{id}`

- **Route Name**: `api.v1.payroll.runs.show`
- **Action**: `Modules\Payroll\Http\Controllers\PayrollRunController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Payroll\Http\Resources\PayrollRunResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `year`: `$this->year`
  - `month`: `$this->month`
  - `country`: `$this->country`
  - `currency`: `$this->currency`
  - `status`: `$this->status`
  - `payment_date`: `$this->dateOnly('payment_date')`
  - `calculated_at`: `$this->calculated_at`
  - `approved_at`: `$this->approved_at`
  - `approved_by`: `$this->approved_by`
  - `finalized_at`: `$this->finalized_at`
  - `finalized_by`: `$this->finalized_by`
  - `reopened_at`: `$this->reopened_at`
  - `reopened_by`: `$this->reopened_by`
  - `reopen_reason`: `$this->reopen_reason`
  - `reopen_count`: `$this->reopen_count`
  - `employees_count`: `$this->whenHas('employees_count')`
  - `total_gross`: `$this->whenHas('total_gross')`
  - `total_net`: `$this->whenHas('total_net')`
  - `created_at`: `$this->created_at`
  - `updated_at`: `$this->updated_at`
  - `is_generic`: `$this->resource->isGeneric()`
  - `payslips`: `PayrollPayslipResource::collection($this->whenLoaded('payslips'))`
  - `events`: `PayrollRunEventResource::collection($this->whenLoaded('events'))`
  - **Nested Resource `Modules\Payroll\Http\Resources\PayrollPayslipResource`**:
    - `id`: `$this->id`
    - `tenant_id`: `$this->tenant_id`
    - `payroll_run_id`: `$this->payroll_run_id`
    - `employee_id`: `$this->employee_id`
    - `year`: `$this->year`
    - `month`: `$this->month`
    - `employee_name`: `$this->employee_name`
    - `paid_days`: `$this->paid_days`
    - `currency`: `$this->relationLoaded('run') ? $this->run->currency : null`
    - `gross_salary`: `$this->gross_salary`
    - `ahv_basis`: `$this->ahv_basis`
    - `alv_basis`: `$this->alv_basis`
    - `uvg_basis`: `$this->uvg_basis`
    - `ktg_basis`: `$this->ktg_basis`
    - `bvg_insured_salary`: `$this->bvg_insured_salary`
    - `withholding_tax_basis`: `$this->withholding_tax_basis`
    - `withholding_tax_rate_percent`: `$this->withholding_tax_rate_percent`
    - `withholding_tax_code`: `$this->withholding_tax_code`
    - `withholding_tax_canton`: `$this->withholding_tax_canton`
    - `employee_deductions`: `$this->employee_deductions`
    - `net_salary`: `$this->net_salary`
    - `payout_amount`: `$this->payout_amount`
    - `employer_contributions`: `$this->employer_contributions`
    - `warnings`: `$this->warnings`
    - `created_at`: `$this->created_at`
    - `updated_at`: `$this->updated_at`
    - `is_generic`: `$this->resource->isGeneric()`
    - `lines`: `PayrollPayslipLineResource::collection($this->whenLoaded('lines'))`
  - **Nested Resource `Modules\Payroll\Http\Resources\PayrollRunEventResource`**:
    - `id`: `$this->id`
    - `tenant_id`: `$this->tenant_id`
    - `payroll_run_id`: `$this->payroll_run_id`
    - `action`: `$this->action`
    - `reason`: `$this->reason`
    - `totals`: `$this->totals`
    - `actor_id`: `$this->actor_id`
    - `actor_name`: `$this->actor_name`
    - `occurred_at`: `$this->occurred_at`
    - `created_at`: `$this->created_at`
    - `is_generic`: `$this->resource->isGeneric()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $run`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/payroll/runs/{id}/approve`

- **Route Name**: `api.v1.payroll.runs.approve`
- **Action**: `Modules\Payroll\Http\Controllers\PayrollRunController@approve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Payroll\Http\Resources\PayrollRunResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `year`: `$this->year`
  - `month`: `$this->month`
  - `country`: `$this->country`
  - `currency`: `$this->currency`
  - `status`: `$this->status`
  - `payment_date`: `$this->dateOnly('payment_date')`
  - `calculated_at`: `$this->calculated_at`
  - `approved_at`: `$this->approved_at`
  - `approved_by`: `$this->approved_by`
  - `finalized_at`: `$this->finalized_at`
  - `finalized_by`: `$this->finalized_by`
  - `reopened_at`: `$this->reopened_at`
  - `reopened_by`: `$this->reopened_by`
  - `reopen_reason`: `$this->reopen_reason`
  - `reopen_count`: `$this->reopen_count`
  - `employees_count`: `$this->whenHas('employees_count')`
  - `total_gross`: `$this->whenHas('total_gross')`
  - `total_net`: `$this->whenHas('total_net')`
  - `created_at`: `$this->created_at`
  - `updated_at`: `$this->updated_at`
  - `is_generic`: `$this->resource->isGeneric()`
  - `payslips`: `PayrollPayslipResource::collection($this->whenLoaded('payslips'))`
  - `events`: `PayrollRunEventResource::collection($this->whenLoaded('events'))`
  - **Nested Resource `Modules\Payroll\Http\Resources\PayrollPayslipResource`**:
    - `id`: `$this->id`
    - `tenant_id`: `$this->tenant_id`
    - `payroll_run_id`: `$this->payroll_run_id`
    - `employee_id`: `$this->employee_id`
    - `year`: `$this->year`
    - `month`: `$this->month`
    - `employee_name`: `$this->employee_name`
    - `paid_days`: `$this->paid_days`
    - `currency`: `$this->relationLoaded('run') ? $this->run->currency : null`
    - `gross_salary`: `$this->gross_salary`
    - `ahv_basis`: `$this->ahv_basis`
    - `alv_basis`: `$this->alv_basis`
    - `uvg_basis`: `$this->uvg_basis`
    - `ktg_basis`: `$this->ktg_basis`
    - `bvg_insured_salary`: `$this->bvg_insured_salary`
    - `withholding_tax_basis`: `$this->withholding_tax_basis`
    - `withholding_tax_rate_percent`: `$this->withholding_tax_rate_percent`
    - `withholding_tax_code`: `$this->withholding_tax_code`
    - `withholding_tax_canton`: `$this->withholding_tax_canton`
    - `employee_deductions`: `$this->employee_deductions`
    - `net_salary`: `$this->net_salary`
    - `payout_amount`: `$this->payout_amount`
    - `employer_contributions`: `$this->employer_contributions`
    - `warnings`: `$this->warnings`
    - `created_at`: `$this->created_at`
    - `updated_at`: `$this->updated_at`
    - `is_generic`: `$this->resource->isGeneric()`
    - `lines`: `PayrollPayslipLineResource::collection($this->whenLoaded('lines'))`
  - **Nested Resource `Modules\Payroll\Http\Resources\PayrollRunEventResource`**:
    - `id`: `$this->id`
    - `tenant_id`: `$this->tenant_id`
    - `payroll_run_id`: `$this->payroll_run_id`
    - `action`: `$this->action`
    - `reason`: `$this->reason`
    - `totals`: `$this->totals`
    - `actor_id`: `$this->actor_id`
    - `actor_name`: `$this->actor_name`
    - `occurred_at`: `$this->occurred_at`
    - `created_at`: `$this->created_at`
    - `is_generic`: `$this->resource->isGeneric()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'approve', $run`
- **Service / Action Calls**: `$this->runs->approve()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/payroll/runs/{id}/cost-allocation`

- **Route Name**: `api.v1.payroll.runs.cost-allocation`
- **Action**: `Modules\Payroll\Http\Controllers\PayrollReportController@costAllocation`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->reports->costAllocation($run)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'export', PayrollRun::class`
- **Service / Action Calls**: `$this->reports->costAllocation()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/payroll/runs/{id}/deliver-payslips`

- **Route Name**: `api.v1.payroll.runs.deliver-payslips`
- **Action**: `Modules\Payroll\Http\Controllers\PayrollExtrasController@deliverPayslips`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`, `Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->deliveries->deliver($run)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'finalize', $run`
- **Service / Action Calls**: `$this->deliveries->deliver()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/payroll/runs/{id}/finalize`

- **Route Name**: `api.v1.payroll.runs.finalize`
- **Action**: `Modules\Payroll\Http\Controllers\PayrollRunController@finalize`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Payroll\Http\Resources\PayrollRunResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `year`: `$this->year`
  - `month`: `$this->month`
  - `country`: `$this->country`
  - `currency`: `$this->currency`
  - `status`: `$this->status`
  - `payment_date`: `$this->dateOnly('payment_date')`
  - `calculated_at`: `$this->calculated_at`
  - `approved_at`: `$this->approved_at`
  - `approved_by`: `$this->approved_by`
  - `finalized_at`: `$this->finalized_at`
  - `finalized_by`: `$this->finalized_by`
  - `reopened_at`: `$this->reopened_at`
  - `reopened_by`: `$this->reopened_by`
  - `reopen_reason`: `$this->reopen_reason`
  - `reopen_count`: `$this->reopen_count`
  - `employees_count`: `$this->whenHas('employees_count')`
  - `total_gross`: `$this->whenHas('total_gross')`
  - `total_net`: `$this->whenHas('total_net')`
  - `created_at`: `$this->created_at`
  - `updated_at`: `$this->updated_at`
  - `is_generic`: `$this->resource->isGeneric()`
  - `payslips`: `PayrollPayslipResource::collection($this->whenLoaded('payslips'))`
  - `events`: `PayrollRunEventResource::collection($this->whenLoaded('events'))`
  - **Nested Resource `Modules\Payroll\Http\Resources\PayrollPayslipResource`**:
    - `id`: `$this->id`
    - `tenant_id`: `$this->tenant_id`
    - `payroll_run_id`: `$this->payroll_run_id`
    - `employee_id`: `$this->employee_id`
    - `year`: `$this->year`
    - `month`: `$this->month`
    - `employee_name`: `$this->employee_name`
    - `paid_days`: `$this->paid_days`
    - `currency`: `$this->relationLoaded('run') ? $this->run->currency : null`
    - `gross_salary`: `$this->gross_salary`
    - `ahv_basis`: `$this->ahv_basis`
    - `alv_basis`: `$this->alv_basis`
    - `uvg_basis`: `$this->uvg_basis`
    - `ktg_basis`: `$this->ktg_basis`
    - `bvg_insured_salary`: `$this->bvg_insured_salary`
    - `withholding_tax_basis`: `$this->withholding_tax_basis`
    - `withholding_tax_rate_percent`: `$this->withholding_tax_rate_percent`
    - `withholding_tax_code`: `$this->withholding_tax_code`
    - `withholding_tax_canton`: `$this->withholding_tax_canton`
    - `employee_deductions`: `$this->employee_deductions`
    - `net_salary`: `$this->net_salary`
    - `payout_amount`: `$this->payout_amount`
    - `employer_contributions`: `$this->employer_contributions`
    - `warnings`: `$this->warnings`
    - `created_at`: `$this->created_at`
    - `updated_at`: `$this->updated_at`
    - `is_generic`: `$this->resource->isGeneric()`
    - `lines`: `PayrollPayslipLineResource::collection($this->whenLoaded('lines'))`
  - **Nested Resource `Modules\Payroll\Http\Resources\PayrollRunEventResource`**:
    - `id`: `$this->id`
    - `tenant_id`: `$this->tenant_id`
    - `payroll_run_id`: `$this->payroll_run_id`
    - `action`: `$this->action`
    - `reason`: `$this->reason`
    - `totals`: `$this->totals`
    - `actor_id`: `$this->actor_id`
    - `actor_name`: `$this->actor_name`
    - `occurred_at`: `$this->occurred_at`
    - `created_at`: `$this->created_at`
    - `is_generic`: `$this->resource->isGeneric()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'finalize', $run`
- **Service / Action Calls**: `$this->runs->finalize()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/payroll/runs/{id}/labour-book`

- **Route Name**: `api.v1.payroll.runs.labour-book`
- **Action**: `Modules\Payroll\Http\Controllers\PayrollRunController@labourBook`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'export', $run`
- **Service / Action Calls**: `$this->documents->labourBook()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/payroll/runs/{id}/payment-batches`

- **Route Name**: `api.v1.payroll.runs.payment-batches`
- **Action**: `Modules\Payroll\Http\Controllers\PayrollExtrasController@createPaymentBatches`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`, `Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Payroll\Http\Requests\CreatePayrollPaymentsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `allocations`: `['required', 'array', 'min:1', 'max:50']`
    - `allocations.*.bank_account_id`: `['required', 'uuid', TenantScopedRules::exists('bank_accounts')]`
    - `allocations.*.employee_ids`: `['nullable', 'array']`
    - `allocations.*.employee_ids.*`: `['uuid', TenantScopedRules::exists('hr_employees')]`
    - `allocations.*.department_id`: `['nullable', 'uuid', TenantScopedRules::exists('hr_departments')]`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $batches->map(static fn($batch): array => ['id' => $batch->id, 'bank_account_id' => $batch->bank_account_id, 'batch_reference' => $batch->batch_reference, 'total_amount' => (string) $batch->total_amount, 'item_count' => $batch->item_count, 'status' => $batch->status])->all()], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'finalize', $run`
- **Service / Action Calls**: `$this->payments->createBatches()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/payroll/runs/{id}/reopen`

- **Route Name**: `api.v1.payroll.runs.reopen`
- **Action**: `Modules\Payroll\Http\Controllers\PayrollRunController@reopen`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Payroll\Http\Requests\ReopenPayrollRunRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['required', 'string', 'min:5', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Payroll\Http\Resources\PayrollRunResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `year`: `$this->year`
  - `month`: `$this->month`
  - `country`: `$this->country`
  - `currency`: `$this->currency`
  - `status`: `$this->status`
  - `payment_date`: `$this->dateOnly('payment_date')`
  - `calculated_at`: `$this->calculated_at`
  - `approved_at`: `$this->approved_at`
  - `approved_by`: `$this->approved_by`
  - `finalized_at`: `$this->finalized_at`
  - `finalized_by`: `$this->finalized_by`
  - `reopened_at`: `$this->reopened_at`
  - `reopened_by`: `$this->reopened_by`
  - `reopen_reason`: `$this->reopen_reason`
  - `reopen_count`: `$this->reopen_count`
  - `employees_count`: `$this->whenHas('employees_count')`
  - `total_gross`: `$this->whenHas('total_gross')`
  - `total_net`: `$this->whenHas('total_net')`
  - `created_at`: `$this->created_at`
  - `updated_at`: `$this->updated_at`
  - `is_generic`: `$this->resource->isGeneric()`
  - `payslips`: `PayrollPayslipResource::collection($this->whenLoaded('payslips'))`
  - `events`: `PayrollRunEventResource::collection($this->whenLoaded('events'))`
  - **Nested Resource `Modules\Payroll\Http\Resources\PayrollPayslipResource`**:
    - `id`: `$this->id`
    - `tenant_id`: `$this->tenant_id`
    - `payroll_run_id`: `$this->payroll_run_id`
    - `employee_id`: `$this->employee_id`
    - `year`: `$this->year`
    - `month`: `$this->month`
    - `employee_name`: `$this->employee_name`
    - `paid_days`: `$this->paid_days`
    - `currency`: `$this->relationLoaded('run') ? $this->run->currency : null`
    - `gross_salary`: `$this->gross_salary`
    - `ahv_basis`: `$this->ahv_basis`
    - `alv_basis`: `$this->alv_basis`
    - `uvg_basis`: `$this->uvg_basis`
    - `ktg_basis`: `$this->ktg_basis`
    - `bvg_insured_salary`: `$this->bvg_insured_salary`
    - `withholding_tax_basis`: `$this->withholding_tax_basis`
    - `withholding_tax_rate_percent`: `$this->withholding_tax_rate_percent`
    - `withholding_tax_code`: `$this->withholding_tax_code`
    - `withholding_tax_canton`: `$this->withholding_tax_canton`
    - `employee_deductions`: `$this->employee_deductions`
    - `net_salary`: `$this->net_salary`
    - `payout_amount`: `$this->payout_amount`
    - `employer_contributions`: `$this->employer_contributions`
    - `warnings`: `$this->warnings`
    - `created_at`: `$this->created_at`
    - `updated_at`: `$this->updated_at`
    - `is_generic`: `$this->resource->isGeneric()`
    - `lines`: `PayrollPayslipLineResource::collection($this->whenLoaded('lines'))`
  - **Nested Resource `Modules\Payroll\Http\Resources\PayrollRunEventResource`**:
    - `id`: `$this->id`
    - `tenant_id`: `$this->tenant_id`
    - `payroll_run_id`: `$this->payroll_run_id`
    - `action`: `$this->action`
    - `reason`: `$this->reason`
    - `totals`: `$this->totals`
    - `actor_id`: `$this->actor_id`
    - `actor_name`: `$this->actor_name`
    - `occurred_at`: `$this->occurred_at`
    - `created_at`: `$this->created_at`
    - `is_generic`: `$this->resource->isGeneric()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'reopen', $run`
- **Service / Action Calls**: `$this->runs->reopen()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/payroll/salary-certificates`

- **Route Name**: `api.v1.payroll.salary-certificates.index`
- **Action**: `Modules\Payroll\Http\Controllers\SalaryCertificateController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `App\Http\Middleware\LogSensitiveDataReadAccess:salary_certificates`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Payroll\Http\Requests\ListEmployeeDocumentsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `employee_id`: `['nullable', 'uuid']`
    - `year`: `['nullable', 'integer', 'between:2000,2100']`
    - `month`: `['nullable', 'integer', 'between:1,12']`
    - `per_page`: `['nullable', 'integer', 'between:1,100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Payroll\Http\Resources\PayrollSalaryCertificateResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `employee_id`: `$this->employee_id`
  - `year`: `$this->year`
  - `period_from`: `$this->dateOnly('period_from')`
  - `period_to`: `$this->dateOnly('period_to')`
  - `box1_salary`: `$this->box1_salary`
  - `box2_benefits`: `$this->box2_benefits`
  - `box3_irregular`: `$this->box3_irregular`
  - `box4_capital`: `$this->box4_capital`
  - `box7_other`: `$this->box7_other`
  - `box8_gross`: `$this->box8_gross`
  - `box9_social_contributions`: `$this->box9_social_contributions`
  - `box10_pension`: `$this->box10_pension`
  - `box11_net`: `$this->box11_net`
  - `box12_withholding_tax`: `$this->box12_withholding_tax`
  - `box13_expenses`: `$this->box13_expenses`
  - `remarks`: `$this->remarks`
  - `generated_at`: `$this->generated_at`
  - `created_at`: `$this->created_at`
  - `updated_at`: `$this->updated_at`
  - `is_generic`: `$this->resource->isGeneric()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', SalaryCertificate::class`; `'viewEmployee', [SalaryCertificate::class, (string`
- **Service / Action Calls**: `$this->access->viewAllEmployees()`, `$this->access->ownEmployeeIds()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($employeeId !== null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/payroll/salary-certificates/generate`

- **Route Name**: `api.v1.payroll.salary-certificates.generate`
- **Action**: `Modules\Payroll\Http\Controllers\SalaryCertificateController@generate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`, `App\Http\Middleware\LogSensitiveDataReadAccess:salary_certificates`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Payroll\Http\Requests\GenerateSalaryCertificatesRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `year`: `PayrollRules::period()['year']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => ['generated' => $this->certificates->generate((int) $request->validated('year'))]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', SalaryCertificate::class`
- **Service / Action Calls**: `$this->certificates->generate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/payroll/salary-certificates/{id}`

- **Route Name**: `api.v1.payroll.salary-certificates.show`
- **Action**: `Modules\Payroll\Http\Controllers\SalaryCertificateController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `App\Http\Middleware\LogSensitiveDataReadAccess:salary_certificates`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Payroll\Http\Resources\PayrollSalaryCertificateResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `employee_id`: `$this->employee_id`
  - `year`: `$this->year`
  - `period_from`: `$this->dateOnly('period_from')`
  - `period_to`: `$this->dateOnly('period_to')`
  - `box1_salary`: `$this->box1_salary`
  - `box2_benefits`: `$this->box2_benefits`
  - `box3_irregular`: `$this->box3_irregular`
  - `box4_capital`: `$this->box4_capital`
  - `box7_other`: `$this->box7_other`
  - `box8_gross`: `$this->box8_gross`
  - `box9_social_contributions`: `$this->box9_social_contributions`
  - `box10_pension`: `$this->box10_pension`
  - `box11_net`: `$this->box11_net`
  - `box12_withholding_tax`: `$this->box12_withholding_tax`
  - `box13_expenses`: `$this->box13_expenses`
  - `remarks`: `$this->remarks`
  - `generated_at`: `$this->generated_at`
  - `created_at`: `$this->created_at`
  - `updated_at`: `$this->updated_at`
  - `is_generic`: `$this->resource->isGeneric()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $certificate`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/payroll/salary-certificates/{id}/pdf`

- **Route Name**: `api.v1.payroll.salary-certificates.pdf`
- **Action**: `Modules\Payroll\Http\Controllers\SalaryCertificateController@pdf`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `App\Http\Middleware\LogSensitiveDataReadAccess:salary_certificates`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $certificate`
- **Service / Action Calls**: `$this->documents->salaryCertificate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/payroll/settings/italian`

- **Route Name**: `api.v1.payroll.settings.italian.show`
- **Action**: `Modules\Payroll\Http\Controllers\PayrollSettingsController@showItalian`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Payroll\Http\Resources\PayrollRecordResource`
  - `__spread_0__`: `parent::toArray($request)`
  - `is_generic`: `$this->resource->isGeneric()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', ItalianPayrollSettings::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/payroll/settings/italian`

- **Route Name**: `api.v1.payroll.settings.italian.update`
- **Action**: `Modules\Payroll\Http\Controllers\PayrollSettingsController@updateItalian`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Payroll\Http\Requests\SaveItalianSettingsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `inps_company_number`: `['sometimes', 'nullable', 'string', 'max:30']`
    - `inps_office_code`: `['sometimes', 'nullable', 'string', 'max:30']`
    - `inail_code`: `['sometimes', 'nullable', 'string', 'max:30']`
    - `employee_inps_rate_percent`: `['sometimes', 'numeric', 'between:0,100']`
    - `employer_inps_rate_percent`: `['sometimes', 'numeric', 'between:0,100']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', ItalianPayrollSettings::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/payroll/settings/swiss`

- **Route Name**: `api.v1.payroll.settings.swiss.show`
- **Action**: `Modules\Payroll\Http\Controllers\PayrollSettingsController@showSwiss`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Payroll\Http\Resources\PayrollRecordResource`
  - `__spread_0__`: `parent::toArray($request)`
  - `is_generic`: `$this->resource->isGeneric()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', SwissPayrollSettings::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/payroll/settings/swiss`

- **Route Name**: `api.v1.payroll.settings.swiss.update`
- **Action**: `Modules\Payroll\Http\Controllers\PayrollSettingsController@updateSwiss`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Payroll\Http\Requests\SaveSwissSettingsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `ahv_employee_rate_percent`: `['sometimes', 'numeric', 'between:0,20']`
    - `ahv_employer_rate_percent`: `$rate`
    - `ahv_administration_cost_percent`: `$rate`
    - `alv_employee_rate_percent`: `$rate`
    - `alv_employer_rate_percent`: `$rate`
    - `alv_annual_ceiling`: `['sometimes', 'numeric', 'gt:0']`
    - `uvg_annual_ceiling`: `['sometimes', 'numeric', 'gt:0']`
    - `nbu_employee_rate_percent`: `$rate`
    - `bu_employer_rate_percent`: `$rate`
    - `ktg_employee_rate_percent`: `$rate`
    - `ktg_employer_rate_percent`: `$rate`
    - `fak_employer_rate_percent`: `$rate`
    - `bvg_employer_share_percent`: `['sometimes', 'numeric', 'between:50,100']`
    - `bvg_risk_rate_percent`: `$rate`
    - `pensioner_allowance_monthly`: `['sometimes', 'numeric', 'min:0']`
    - `default_work_canton`: `['sometimes', Rule::in(PayrollRules::Cantons)]`
    - `ahv_member_number`: `['sometimes', 'nullable', 'string', 'max:50']`
    - `uvg_insurer`: `['sometimes', 'nullable', 'string', 'max:255']`
    - `bvg_insurer`: `['sometimes', 'nullable', 'string', 'max:255']`
    - `withholding_debtor_numbers`: `['sometimes', 'nullable', 'array']`
    - `withholding_debtor_numbers.*`: `['string', 'max:50']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', SwissPayrollSettings::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/payroll/setup`

- **Route Name**: `api.v1.payroll.setup`
- **Action**: `Modules\Payroll\Http\Controllers\PayrollSettingsController@setup`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => ['changed' => $this->setupService->ensureSwissSetup()]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', SwissPayrollSettings::class`
- **Service / Action Calls**: `$this->setupService->ensureSwissSetup()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/payroll/short-time/cases`

- **Route Name**: `api.v1.payroll.short-time.cases.index`
- **Action**: `Modules\Payroll\Http\Controllers\ShortTimeController@cases`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`, `Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Payroll\Http\Resources\PayrollRecordResource`
  - `__spread_0__`: `parent::toArray($request)`
  - `is_generic`: `$this->resource->isGeneric()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', PayrollRun::class`
- **Eager Loading (`with`/`load`)**: `'claims'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/payroll/short-time/cases`

- **Route Name**: `api.v1.payroll.short-time.cases.store`
- **Action**: `Modules\Payroll\Http\Controllers\ShortTimeController@storeCase`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`, `Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Payroll\Http\Requests\SaveShortTimeCaseRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `kind`: `['required', Rule::in(ShortTimeCase::Kinds)]`
    - `department_id`: `['nullable', 'uuid', TenantScopedRules::exists('hr_departments')]`
    - `cause`: `['required', 'string', 'max:2000']`
    - `notified_on`: `['nullable', 'date_format:Y-m-d']`
    - `is_urgent`: `['sometimes', 'boolean']`
    - `starts_on`: `['required', 'date_format:Y-m-d']`
    - `ends_on`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:starts_on']`
    - `authority_reference`: `['nullable', 'string', 'max:120']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Payroll\Http\Resources\PayrollRecordResource`
  - `__spread_0__`: `parent::toArray($request)`
  - `is_generic`: `$this->resource->isGeneric()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', PayrollRun::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/payroll/short-time/cases/{id}/claims`

- **Route Name**: `api.v1.payroll.short-time.claims.calculate`
- **Action**: `Modules\Payroll\Http\Controllers\ShortTimeController@calculateClaim`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`, `Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Payroll\Http\Requests\CalculateShortTimeClaimRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `employees`: `['required', 'array', 'min:1', 'max:1000']`
    - `employees.*.employee_id`: `['required', 'uuid', TenantScopedRules::exists('hr_employees')]`
    - `employees.*.target_hours`: `['nullable', 'numeric', 'between:0,400']`
    - `employees.*.worked_hours`: `['nullable', 'numeric', 'between:0,400']`
    - `employees.*.absence_hours`: `['nullable', 'numeric', 'between:0,400']`
    - `employees.*.overtime_hours`: `['nullable', 'numeric', 'between:0,400']`
    - `employees.*.regular_allowances`: `['nullable', 'numeric', 'min:0']`
    - `employees.*.consented`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Payroll\Http\Resources\PayrollRecordResource`
  - `__spread_0__`: `parent::toArray($request)`
  - `is_generic`: `$this->resource->isGeneric()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'calculate', PayrollRun::class`
- **Service / Action Calls**: `$this->claims->calculate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/payroll/short-time/claims/{id}`

- **Route Name**: `api.v1.payroll.short-time.claims.show`
- **Action**: `Modules\Payroll\Http\Controllers\ShortTimeController@showClaim`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`, `Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Payroll\Http\Resources\PayrollRecordResource`
  - `__spread_0__`: `parent::toArray($request)`
  - `is_generic`: `$this->resource->isGeneric()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', PayrollRun::class`
- **Eager Loading (`with`/`load`)**: `'lines'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/payroll/short-time/claims/{id}/apply`

- **Route Name**: `api.v1.payroll.short-time.claims.apply`
- **Action**: `Modules\Payroll\Http\Controllers\ShortTimeController@applyClaim`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`, `Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Payroll\Http\Resources\PayrollRecordResource`
  - `__spread_0__`: `parent::toArray($request)`
  - `is_generic`: `$this->resource->isGeneric()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'calculate', PayrollRun::class`
- **Service / Action Calls**: `$this->claims->applyToPayroll()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/payroll/short-time/claims/{id}/export`

- **Route Name**: `api.v1.payroll.short-time.claims.export`
- **Action**: `Modules\Payroll\Http\Controllers\ShortTimeController@exportClaim`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`, `Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'export', PayrollRun::class`
- **Service / Action Calls**: `$this->claims->file()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/payroll/short-time/claims/{id}/reimbursement`

- **Route Name**: `api.v1.payroll.short-time.claims.reimbursement`
- **Action**: `Modules\Payroll\Http\Controllers\ShortTimeController@recordReimbursement`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`, `Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Payroll\Http\Requests\RecordReimbursementRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `amount`: `['required', 'numeric', 'min:0']`
    - `paid_on`: `['nullable', 'date_format:Y-m-d']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Payroll\Http\Resources\PayrollRecordResource`
  - `__spread_0__`: `parent::toArray($request)`
  - `is_generic`: `$this->resource->isGeneric()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'calculate', PayrollRun::class`
- **Service / Action Calls**: `$this->claims->recordReimbursement()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/payroll/short-time/claims/{id}/submit`

- **Route Name**: `api.v1.payroll.short-time.claims.submit`
- **Action**: `Modules\Payroll\Http\Controllers\ShortTimeController@submitClaim`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`, `Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Payroll\Http\Resources\PayrollRecordResource`
  - `__spread_0__`: `parent::toArray($request)`
  - `is_generic`: `$this->resource->isGeneric()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'calculate', PayrollRun::class`
- **Service / Action Calls**: `$this->claims->submit()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/payroll/swissdec/declaration`

- **Route Name**: `api.v1.payroll.swissdec.declaration`
- **Action**: `Modules\Payroll\Http\Controllers\PayrollExtrasController@swissdecDeclaration`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`, `Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun`, `App\Http\Middleware\LogSensitiveDataReadAccess:swissdec_exports`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Payroll\Http\Requests\PayrollYearExportRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `year`: `PayrollRules::period()['year']`
    - `version`: `['sometimes', 'string', 'in:5.0,6.0']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->declarations->build($this->tenant(), (int) $request->validated('year'))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'export', PayrollRun::class`
- **Service / Action Calls**: `$this->declarations->build()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/payroll/swissdec/readiness`

- **Route Name**: `api.v1.payroll.swissdec.readiness`
- **Action**: `Modules\Payroll\Http\Controllers\PayrollExtrasController@swissdecReadiness`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`, `Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun`, `App\Http\Middleware\LogSensitiveDataReadAccess:swissdec_exports`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Payroll\Http\Requests\PayrollYearExportRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `year`: `PayrollRules::period()['year']`
    - `version`: `['sometimes', 'string', 'in:5.0,6.0']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->declarations->readiness($this->tenant(), (int) $request->validated('year'))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'export', PayrollRun::class`
- **Service / Action Calls**: `$this->declarations->readiness()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/payroll/swissdec/status`

- **Route Name**: `api.v1.payroll.swissdec.status`
- **Action**: `Modules\Payroll\Http\Controllers\PayrollExtrasController@swissdecStatus`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`, `Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun`, `App\Http\Middleware\LogSensitiveDataReadAccess:swissdec_exports`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => SwissdecCertificationStatus::toArray()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', PayrollRun::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/payroll/swissdec/transmissions`

- **Route Name**: `api.v1.payroll.swissdec.transmissions.store`
- **Action**: `Modules\Payroll\Http\Controllers\PayrollExtrasController@swissdecTransmit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`, `Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun`, `App\Http\Middleware\LogSensitiveDataReadAccess:swissdec_exports`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Payroll\Http\Requests\PayrollYearExportRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `year`: `PayrollRules::period()['year']`
    - `version`: `['sometimes', 'string', 'in:5.0,6.0']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => ['declaration_id' => $receipt->declarationId, 'received_at' => $receipt->receivedAt]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'calculate', PayrollRun::class`
- **Service / Action Calls**: `$this->transmitter->transmit()`, `$this->declarations->build()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/payroll/wage-types`

- **Route Name**: `api.v1.payroll.wage-types.index`
- **Action**: `Modules\Payroll\Http\Controllers\WageTypeController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Payroll\Http\Resources\PayrollWageTypeResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `kind`: `$this->kind`
  - `subject_to_ahv`: `$this->subject_to_ahv`
  - `subject_to_alv`: `$this->subject_to_alv`
  - `subject_to_uvg`: `$this->subject_to_uvg`
  - `subject_to_ktg`: `$this->subject_to_ktg`
  - `subject_to_bvg`: `$this->subject_to_bvg`
  - `subject_to_withholding_tax`: `$this->subject_to_withholding_tax`
  - `is_irregular`: `$this->is_irregular`
  - `certificate_box`: `$this->certificate_box`
  - `sort_order`: `$this->sort_order`
  - `is_system`: `$this->is_system`
  - `is_active`: `$this->is_active`
  - `created_at`: `$this->created_at`
  - `updated_at`: `$this->updated_at`
  - `is_generic`: `$this->resource->isGeneric()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', PayrollWageType::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/payroll/wage-types`

- **Route Name**: `api.v1.payroll.wage-types.store`
- **Action**: `Modules\Payroll\Http\Controllers\WageTypeController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Payroll\Http\Requests\SaveWageTypeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `['required', 'string', 'regex:/^[0-9A-Z]{1,6}$/']`
    - `name`: `['required', 'string', 'max:255']`
    - `kind`: `['required', Rule::in(WageTypeKind::All)]`
    - `subject_to_ahv`: `['sometimes', 'boolean']`
    - `subject_to_alv`: `['sometimes', 'boolean']`
    - `subject_to_uvg`: `['sometimes', 'boolean']`
    - `subject_to_ktg`: `['sometimes', 'boolean']`
    - `subject_to_bvg`: `['sometimes', 'boolean']`
    - `subject_to_withholding_tax`: `['sometimes', 'boolean']`
    - `is_irregular`: `['sometimes', 'boolean']`
    - `certificate_box`: `['sometimes', 'nullable', 'string', 'max:10']`
    - `sort_order`: `['sometimes', 'integer']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Payroll\Http\Resources\PayrollWageTypeResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `kind`: `$this->kind`
  - `subject_to_ahv`: `$this->subject_to_ahv`
  - `subject_to_alv`: `$this->subject_to_alv`
  - `subject_to_uvg`: `$this->subject_to_uvg`
  - `subject_to_ktg`: `$this->subject_to_ktg`
  - `subject_to_bvg`: `$this->subject_to_bvg`
  - `subject_to_withholding_tax`: `$this->subject_to_withholding_tax`
  - `is_irregular`: `$this->is_irregular`
  - `certificate_box`: `$this->certificate_box`
  - `sort_order`: `$this->sort_order`
  - `is_system`: `$this->is_system`
  - `is_active`: `$this->is_active`
  - `created_at`: `$this->created_at`
  - `updated_at`: `$this->updated_at`
  - `is_generic`: `$this->resource->isGeneric()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', PayrollWageType::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/payroll/wage-types/{id}`

- **Route Name**: `api.v1.payroll.wage-types.update`
- **Action**: `Modules\Payroll\Http\Controllers\WageTypeController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Payroll\Http\Requests\SaveWageTypeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `['required', 'string', 'regex:/^[0-9A-Z]{1,6}$/']`
    - `name`: `['required', 'string', 'max:255']`
    - `kind`: `['required', Rule::in(WageTypeKind::All)]`
    - `subject_to_ahv`: `['sometimes', 'boolean']`
    - `subject_to_alv`: `['sometimes', 'boolean']`
    - `subject_to_uvg`: `['sometimes', 'boolean']`
    - `subject_to_ktg`: `['sometimes', 'boolean']`
    - `subject_to_bvg`: `['sometimes', 'boolean']`
    - `subject_to_withholding_tax`: `['sometimes', 'boolean']`
    - `is_irregular`: `['sometimes', 'boolean']`
    - `certificate_box`: `['sometimes', 'nullable', 'string', 'max:10']`
    - `sort_order`: `['sometimes', 'integer']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Payroll\Http\Resources\PayrollWageTypeResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `kind`: `$this->kind`
  - `subject_to_ahv`: `$this->subject_to_ahv`
  - `subject_to_alv`: `$this->subject_to_alv`
  - `subject_to_uvg`: `$this->subject_to_uvg`
  - `subject_to_ktg`: `$this->subject_to_ktg`
  - `subject_to_bvg`: `$this->subject_to_bvg`
  - `subject_to_withholding_tax`: `$this->subject_to_withholding_tax`
  - `is_irregular`: `$this->is_irregular`
  - `certificate_box`: `$this->certificate_box`
  - `sort_order`: `$this->sort_order`
  - `is_system`: `$this->is_system`
  - `is_active`: `$this->is_active`
  - `created_at`: `$this->created_at`
  - `updated_at`: `$this->updated_at`
  - `is_generic`: `$this->resource->isGeneric()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $wageType`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($wageType->is_system && $wageType->code !== $request->validated('code'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/payroll/wage-types/{id}`

- **Route Name**: `api.v1.payroll.wage-types.destroy`
- **Action**: `Modules\Payroll\Http\Controllers\WageTypeController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $wageType`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($wageType->is_system)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/payroll/withholding-statements`

- **Route Name**: `api.v1.payroll.withholding-statements.show`
- **Action**: `Modules\Payroll\Http\Controllers\PayrollComplianceController@withholdingStatement`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`, `Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Payroll\Http\Requests\WithholdingStatementRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `year`: `['required', 'integer', 'between:2000,2100']`
    - `period_type`: `['required', Rule::in(PayrollWithholdingStatement::PeriodTypes)]`
    - `period`: `['required', 'integer', 'min:1', function (string $attribute, mixed $value, Closure $fail): void {
    $maximum = match ($this->input('period_type')) {
        PayrollWithholdingStatement::Monthly => 12,
        PayrollWithholdingStatement::Quarterly => 4,
        default => 1,
    };
    if ((int) $value > $maximum) {
        $fail("Il periodo non può superare {$maximum}.");
    }
}]`
    - `canton`: `[Rule::requiredIf($this->isMethod('post') || $this->routeIs('api.v1.payroll.exports.withholding-statement')), 'nullable', Rule::in(PayrollRules::Cantons)]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->statements->statement((int) $request->validated('year'), (string) $request->validated('period_type'), (int) $request->validated('period'), $request->validated('canton'))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'export', PayrollRun::class`
- **Service / Action Calls**: `$this->statements->statement()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/payroll/withholding-statements`

- **Route Name**: `api.v1.payroll.withholding-statements.close`
- **Action**: `Modules\Payroll\Http\Controllers\PayrollComplianceController@closeWithholdingStatement`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`, `Illuminate\Auth\Middleware\Authorize:viewAny,Modules\Payroll\Models\PayrollRun`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Payroll\Http\Requests\WithholdingStatementRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `year`: `['required', 'integer', 'between:2000,2100']`
    - `period_type`: `['required', Rule::in(PayrollWithholdingStatement::PeriodTypes)]`
    - `period`: `['required', 'integer', 'min:1', function (string $attribute, mixed $value, Closure $fail): void {
    $maximum = match ($this->input('period_type')) {
        PayrollWithholdingStatement::Monthly => 12,
        PayrollWithholdingStatement::Quarterly => 4,
        default => 1,
    };
    if ((int) $value > $maximum) {
        $fail("Il periodo non può superare {$maximum}.");
    }
}]`
    - `canton`: `[Rule::requiredIf($this->isMethod('post') || $this->routeIs('api.v1.payroll.exports.withholding-statement')), 'nullable', Rule::in(PayrollRules::Cantons)]`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Payroll\Http\Resources\PayrollRecordResource`
  - `__spread_0__`: `parent::toArray($request)`
  - `is_generic`: `$this->resource->isGeneric()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'calculate', PayrollRun::class`
- **Service / Action Calls**: `$this->statements->close()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/payroll/withholding-tax-tariffs`

- **Route Name**: `api.v1.payroll.withholding-tax-tariffs.index`
- **Action**: `Modules\Payroll\Http\Controllers\PayrollLegalTablesController@tariffSummary`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $summary])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', PayrollWithholdingTaxTariff::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/payroll/withholding-tax-tariffs/import`

- **Route Name**: `api.v1.payroll.withholding-tax-tariffs.import`
- **Action**: `Modules\Payroll\Http\Controllers\PayrollLegalTablesController@importTariffs`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Payroll\Http\Requests\ImportWithholdingTaxTariffsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `file`: `['required_without:content', 'file', 'max:102400']`
    - `content`: `['required_without:file', 'string']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => ['imported' => $imported]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', PayrollWithholdingTaxTariff::class`
- **Service / Action Calls**: `$this->importer->import()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (InvalidArgumentException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/portal/payslips/{token}`

- **Route Name**: `api.v1.portal.payslips.open`
- **Action**: `Modules\Payroll\Http\Controllers\PayrollExtrasController@openPayslipLink`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:20,1`

#### Parametri di Route e Query String
- **Route Params**: `token`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Payroll\Http\Requests\OpenPayslipLinkRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `birth_date`: `['required', 'date_format:Y-m-d']`

#### Response Schema (Status: 200, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->deliveries->open()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

