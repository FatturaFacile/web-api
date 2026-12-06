# Modulo: PROJECTS

Totale endpoint: **149**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/projects` | `projects.index` | `Modules\Projects\Http\Controllers\ProjectController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `POST` | `/api/v1/projects` | `projects.store` | `Modules\Projects\Http\Controllers\ProjectController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `POST` | `/api/v1/projects/change-orders/{orderId}/approve` | `projects.change-orders.approve` | `Modules\Projects\Http\Controllers\ProjectChangeOrderController@approve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `POST` | `/api/v1/projects/change-orders/{orderId}/reject` | `projects.change-orders.reject` | `Modules\Projects\Http\Controllers\ProjectChangeOrderController@reject` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `POST` | `/api/v1/projects/evm/overhead-allocations` | `projects.evm.overhead-allocations` | `Modules\Projects\Http\Controllers\ProjectEvmController@allocateOverhead` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `GET|HEAD` | `/api/v1/projects/evm/scurve` | `projects.evm.scurve` | `Modules\Projects\Http\Controllers\ProjectEvmController@scurve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `GET|HEAD` | `/api/v1/projects/expenses/reports` | `projects.expense-reports.index` | `Modules\Projects\Http\Controllers\ProjectExpenseReportController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `POST` | `/api/v1/projects/expenses/reports` | `projects.expense-reports.store` | `Modules\Projects\Http\Controllers\ProjectExpenseReportController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `GET|HEAD` | `/api/v1/projects/expenses/reports/{reportId}` | `projects.expense-reports.show` | `Modules\Projects\Http\Controllers\ProjectExpenseReportController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `PUT` | `/api/v1/projects/expenses/reports/{reportId}` | `projects.expense-reports.update` | `Modules\Projects\Http\Controllers\ProjectExpenseReportController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `DELETE` | `/api/v1/projects/expenses/reports/{reportId}` | `projects.expense-reports.destroy` | `Modules\Projects\Http\Controllers\ProjectExpenseReportController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `POST` | `/api/v1/projects/expenses/reports/{reportId}/approve` | `projects.expense-reports.approve` | `Modules\Projects\Http\Controllers\ProjectExpenseReportController@approve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `POST` | `/api/v1/projects/expenses/reports/{reportId}/items/{itemId}/receipt` | `projects.expense-reports.receipt.upload` | `Modules\Projects\Http\Controllers\ProjectExpenseReportController@uploadReceipt` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `GET|HEAD` | `/api/v1/projects/expenses/reports/{reportId}/items/{itemId}/receipt` | `projects.expense-reports.receipt.download` | `Modules\Projects\Http\Controllers\ProjectExpenseReportController@downloadReceipt` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `POST` | `/api/v1/projects/expenses/reports/{reportId}/mark-paid` | `projects.expense-reports.mark-paid` | `Modules\Projects\Http\Controllers\ProjectExpenseReportController@markPaid` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `POST` | `/api/v1/projects/expenses/reports/{reportId}/reject` | `projects.expense-reports.reject` | `Modules\Projects\Http\Controllers\ProjectExpenseReportController@reject` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `POST` | `/api/v1/projects/expenses/reports/{reportId}/submit` | `projects.expense-reports.submit` | `Modules\Projects\Http\Controllers\ProjectExpenseReportController@submit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `POST` | `/api/v1/projects/expenses/{expenseId}/approve` | `projects.expenses.approve` | `Modules\Projects\Http\Controllers\ProjectExpenseController@approve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `POST` | `/api/v1/projects/expenses/{expenseId}/reject` | `projects.expenses.reject` | `Modules\Projects\Http\Controllers\ProjectExpenseController@reject` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `POST` | `/api/v1/projects/from-template` | `projects.from-template` | `Modules\Projects\Http\Controllers\ProjectPortfolioController@fromTemplate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `PUT` | `/api/v1/projects/milestones/{milestoneId}` | `projects.milestones.update` | `Modules\Projects\Http\Controllers\ProjectMilestoneController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `POST` | `/api/v1/projects/milestones/{milestoneId}/complete` | `projects.milestones.complete` | `Modules\Projects\Http\Controllers\ProjectMilestoneController@complete` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `GET|HEAD` | `/api/v1/projects/portfolio` | `projects.portfolio` | `Modules\Projects\Http\Controllers\ProjectPortfolioController@portfolio` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `GET|HEAD` | `/api/v1/projects/rate-cards` | `projects.rate-cards.index` | `Modules\Projects\Http\Controllers\ProjectResourceController@rateCards` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `POST` | `/api/v1/projects/rate-cards` | `projects.rate-cards.store` | `Modules\Projects\Http\Controllers\ProjectResourceController@storeRateCard` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `DELETE` | `/api/v1/projects/rate-cards/{rateCardId}` | `projects.rate-cards.destroy` | `Modules\Projects\Http\Controllers\ProjectResourceController@destroyRateCard` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `GET|HEAD` | `/api/v1/projects/resource-capacity` | `projects.resource-capacity` | `Modules\Projects\Http\Controllers\ProjectResourceController@capacity` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `GET|HEAD` | `/api/v1/projects/resources` | `projects.resources.index` | `Modules\Projects\Http\Controllers\ProjectResourceController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `PUT` | `/api/v1/projects/resources/{userId}` | `projects.resources.upsert` | `Modules\Projects\Http\Controllers\ProjectResourceController@upsert` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `DELETE` | `/api/v1/projects/task-assignments/{assignmentId}` | `projects.task-assignments.destroy` | `Modules\Projects\Http\Controllers\ProjectTaskController@unassign` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `DELETE` | `/api/v1/projects/task-dependencies/{dependencyId}` | `projects.task-dependencies.destroy` | `Modules\Projects\Http\Controllers\ProjectTaskController@removeDependency` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `PUT` | `/api/v1/projects/tasks/{taskId}` | `projects.tasks.update` | `Modules\Projects\Http\Controllers\ProjectTaskController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `DELETE` | `/api/v1/projects/tasks/{taskId}` | `projects.tasks.destroy` | `Modules\Projects\Http\Controllers\ProjectTaskController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `POST` | `/api/v1/projects/tasks/{taskId}/assignments` | `projects.tasks.assignments.store` | `Modules\Projects\Http\Controllers\ProjectTaskController@assign` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `POST` | `/api/v1/projects/tasks/{taskId}/dependencies` | `projects.tasks.dependencies.store` | `Modules\Projects\Http\Controllers\ProjectTaskController@addDependency` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `GET|HEAD` | `/api/v1/projects/templates` | `projects.templates.index` | `Modules\Projects\Http\Controllers\ProjectTemplateController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `POST` | `/api/v1/projects/templates` | `projects.templates.store` | `Modules\Projects\Http\Controllers\ProjectTemplateController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `DELETE` | `/api/v1/projects/templates/{templateId}` | `projects.templates.destroy` | `Modules\Projects\Http\Controllers\ProjectTemplateController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `GET|HEAD` | `/api/v1/projects/timesheets/approvals/inbox` | `projects.timesheets.approvals.inbox` | `Modules\Projects\Http\Controllers\ProjectWeeklyTimesheetController@approvalInbox` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `POST` | `/api/v1/projects/timesheets/entries/pm-approve` | `projects.timesheets.entries.pm-approve-bulk` | `Modules\Projects\Http\Controllers\ProjectWeeklyTimesheetController@approveEntries` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `POST` | `/api/v1/projects/timesheets/entries/{entryId}/pm-approve` | `projects.timesheets.entries.pm-approve` | `Modules\Projects\Http\Controllers\ProjectWeeklyTimesheetController@approveEntry` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `POST` | `/api/v1/projects/timesheets/entries/{entryId}/pm-reject` | `projects.timesheets.entries.pm-reject` | `Modules\Projects\Http\Controllers\ProjectWeeklyTimesheetController@rejectEntry` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `GET|HEAD` | `/api/v1/projects/timesheets/matrix` | `projects.timesheets.matrix.show` | `Modules\Projects\Http\Controllers\ProjectWeeklyTimesheetController@showMatrix` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `PUT` | `/api/v1/projects/timesheets/matrix` | `projects.timesheets.matrix.save` | `Modules\Projects\Http\Controllers\ProjectWeeklyTimesheetController@saveMatrix` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `POST` | `/api/v1/projects/timesheets/matrix/copy-previous` | `projects.timesheets.matrix.copy-previous` | `Modules\Projects\Http\Controllers\ProjectWeeklyTimesheetController@copyPrevious` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `GET|HEAD` | `/api/v1/projects/timesheets/options` | `projects.timesheets.options` | `Modules\Projects\Http\Controllers\ProjectWeeklyTimesheetController@options` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `POST` | `/api/v1/projects/timesheets/periods/approve` | `projects.timesheets.periods.approve-bulk` | `Modules\Projects\Http\Controllers\ProjectWeeklyTimesheetController@approvePeriods` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `POST` | `/api/v1/projects/timesheets/periods/submit` | `projects.timesheets.periods.submit` | `Modules\Projects\Http\Controllers\ProjectWeeklyTimesheetController@submit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `POST` | `/api/v1/projects/timesheets/periods/{periodId}/approve` | `projects.timesheets.periods.approve` | `Modules\Projects\Http\Controllers\ProjectWeeklyTimesheetController@approvePeriod` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `POST` | `/api/v1/projects/timesheets/periods/{periodId}/lock` | `projects.timesheets.periods.lock` | `Modules\Projects\Http\Controllers\ProjectWeeklyTimesheetController@lockPeriod` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `POST` | `/api/v1/projects/timesheets/periods/{periodId}/reject` | `projects.timesheets.periods.reject` | `Modules\Projects\Http\Controllers\ProjectWeeklyTimesheetController@rejectPeriod` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `GET|HEAD` | `/api/v1/projects/timesheets/reconciliation` | `projects.timesheets.reconciliation` | `Modules\Projects\Http\Controllers\ProjectWeeklyTimesheetController@reconciliation` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `GET|HEAD` | `/api/v1/projects/timesheets/timer` | `projects.timesheets.timer.show` | `Modules\Projects\Http\Controllers\ProjectTimerController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `DELETE` | `/api/v1/projects/timesheets/timer` | `projects.timesheets.timer.discard` | `Modules\Projects\Http\Controllers\ProjectTimerController@discard` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `POST` | `/api/v1/projects/timesheets/timer/pause` | `projects.timesheets.timer.pause` | `Modules\Projects\Http\Controllers\ProjectTimerController@pause` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `POST` | `/api/v1/projects/timesheets/timer/resume` | `projects.timesheets.timer.resume` | `Modules\Projects\Http\Controllers\ProjectTimerController@resume` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `POST` | `/api/v1/projects/timesheets/timer/start` | `projects.timesheets.timer.start` | `Modules\Projects\Http\Controllers\ProjectTimerController@start` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `POST` | `/api/v1/projects/timesheets/timer/stop` | `projects.timesheets.timer.stop` | `Modules\Projects\Http\Controllers\ProjectTimerController@stop` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `GET|HEAD` | `/api/v1/projects/timesheets/unbilled` | `projects.timesheets.unbilled` | `Modules\Projects\Http\Controllers\ProjectWeeklyTimesheetController@unbilled` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `PUT` | `/api/v1/projects/timesheets/{timesheetId}` | `projects.timesheets.update` | `Modules\Projects\Http\Controllers\ProjectTimesheetController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `DELETE` | `/api/v1/projects/timesheets/{timesheetId}` | `projects.timesheets.destroy` | `Modules\Projects\Http\Controllers\ProjectTimesheetController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `POST` | `/api/v1/projects/timesheets/{timesheetId}/approve` | `projects.timesheets.approve` | `Modules\Projects\Http\Controllers\ProjectTimesheetController@approve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `POST` | `/api/v1/projects/timesheets/{timesheetId}/reject` | `projects.timesheets.reject` | `Modules\Projects\Http\Controllers\ProjectTimesheetController@reject` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `POST` | `/api/v1/projects/timesheets/{timesheetId}/submit` | `projects.timesheets.submit` | `Modules\Projects\Http\Controllers\ProjectTimesheetController@submit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `GET|HEAD` | `/api/v1/projects/wip-valuations` | `projects.wip-valuations.index` | `Modules\Projects\Http\Controllers\ProjectContractBillingController@wipIndex` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `POST` | `/api/v1/projects/wip-valuations` | `projects.wip-valuations.run` | `Modules\Projects\Http\Controllers\ProjectContractBillingController@wipRun` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `GET|HEAD` | `/api/v1/projects/{id}` | `projects.show` | `Modules\Projects\Http\Controllers\ProjectController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `PUT` | `/api/v1/projects/{id}` | `projects.update` | `Modules\Projects\Http\Controllers\ProjectController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `DELETE` | `/api/v1/projects/{id}` | `projects.destroy` | `Modules\Projects\Http\Controllers\ProjectController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `GET|HEAD` | `/api/v1/projects/{id}/audit-trail` | `projects.audit-trail` | `Modules\Projects\Http\Controllers\ProjectController@auditTrail` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `GET|HEAD` | `/api/v1/projects/{id}/baselines` | `projects.baselines.index` | `Modules\Projects\Http\Controllers\ProjectWbsBaselineController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `POST` | `/api/v1/projects/{id}/baselines` | `projects.baselines.store` | `Modules\Projects\Http\Controllers\ProjectWbsBaselineController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `GET|HEAD` | `/api/v1/projects/{id}/baselines/{baselineId}/variance` | `projects.baselines.variance` | `Modules\Projects\Http\Controllers\ProjectWbsBaselineController@variance` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `GET|HEAD` | `/api/v1/projects/{id}/billing-contract` | `projects.billing-contract.show` | `Modules\Projects\Http\Controllers\ProjectContractBillingController@showContract` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `PUT` | `/api/v1/projects/{id}/billing-contract` | `projects.billing-contract.upsert` | `Modules\Projects\Http\Controllers\ProjectContractBillingController@upsertContract` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `POST` | `/api/v1/projects/{id}/billing-contract/status` | `projects.billing-contract.status` | `Modules\Projects\Http\Controllers\ProjectContractBillingController@changeContractStatus` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `GET|HEAD` | `/api/v1/projects/{id}/billing-events` | `projects.billing-events` | `Modules\Projects\Http\Controllers\ProjectBillingController@events` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `POST` | `/api/v1/projects/{id}/billing/contract/milestones/{milestoneId}` | `projects.billing.contract.milestone` | `Modules\Projects\Http\Controllers\ProjectContractBillingController@milestone` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `GET|HEAD` | `/api/v1/projects/{id}/billing/contract/time-and-materials` | `projects.billing.contract.time-and-materials.preview` | `Modules\Projects\Http\Controllers\ProjectContractBillingController@timeAndMaterialsPreview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `POST` | `/api/v1/projects/{id}/billing/contract/time-and-materials` | `projects.billing.contract.time-and-materials.draft` | `Modules\Projects\Http\Controllers\ProjectContractBillingController@timeAndMaterialsDraft` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `POST` | `/api/v1/projects/{id}/billing/milestones/{milestoneId}` | `projects.billing.milestone` | `Modules\Projects\Http\Controllers\ProjectBillingController@milestone` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `POST` | `/api/v1/projects/{id}/billing/time-and-materials` | `projects.billing.time-and-materials` | `Modules\Projects\Http\Controllers\ProjectBillingController@timeAndMaterials` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `GET|HEAD` | `/api/v1/projects/{id}/billing/unbilled-summary` | `projects.billing.unbilled-summary` | `Modules\Projects\Http\Controllers\ProjectContractBillingController@unbilledSummary` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `GET|HEAD` | `/api/v1/projects/{id}/budget` | `projects.budget.show` | `Modules\Projects\Http\Controllers\ProjectBudgetController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `POST` | `/api/v1/projects/{id}/budget` | `projects.budget.store` | `Modules\Projects\Http\Controllers\ProjectBudgetController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `POST` | `/api/v1/projects/{id}/budget/approve` | `projects.budget.approve` | `Modules\Projects\Http\Controllers\ProjectBudgetController@approve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `POST` | `/api/v1/projects/{id}/budget/baseline` | `projects.budget.baseline` | `Modules\Projects\Http\Controllers\ProjectBudgetController@baseline` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `POST` | `/api/v1/projects/{id}/budget/reject` | `projects.budget.reject` | `Modules\Projects\Http\Controllers\ProjectBudgetController@reject` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `GET|HEAD` | `/api/v1/projects/{id}/change-orders` | `projects.change-orders.index` | `Modules\Projects\Http\Controllers\ProjectChangeOrderController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `POST` | `/api/v1/projects/{id}/change-orders` | `projects.change-orders.store` | `Modules\Projects\Http\Controllers\ProjectChangeOrderController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `POST` | `/api/v1/projects/{id}/close` | `projects.close` | `Modules\Projects\Http\Controllers\ProjectController@close` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `GET|HEAD` | `/api/v1/projects/{id}/closure-checks` | `projects.closure-checks` | `Modules\Projects\Http\Controllers\ProjectController@closureChecks` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `POST` | `/api/v1/projects/{id}/complete` | `projects.complete` | `Modules\Projects\Http\Controllers\ProjectController@complete` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `GET|HEAD` | `/api/v1/projects/{id}/control-tower` | `projects.control-tower` | `Modules\Projects\Http\Controllers\ProjectControlTowerController@controlTower` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `GET|HEAD` | `/api/v1/projects/{id}/costs` | `projects.costs.index` | `Modules\Projects\Http\Controllers\ProjectCostEntryController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `POST` | `/api/v1/projects/{id}/costs` | `projects.costs.store` | `Modules\Projects\Http\Controllers\ProjectCostEntryController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `POST` | `/api/v1/projects/{id}/cpm/recalculate` | `projects.cpm.recalculate` | `Modules\Projects\Http\Controllers\ProjectWbsController@recalculate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `GET|HEAD` | `/api/v1/projects/{id}/critical-path` | `projects.critical-path` | `Modules\Projects\Http\Controllers\ProjectController@criticalPath` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `POST` | `/api/v1/projects/{id}/dependencies` | `projects.dependencies.store` | `Modules\Projects\Http\Controllers\ProjectWbsDependencyController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `PUT` | `/api/v1/projects/{id}/dependencies/{depId}` | `projects.dependencies.update` | `Modules\Projects\Http\Controllers\ProjectWbsDependencyController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `DELETE` | `/api/v1/projects/{id}/dependencies/{depId}` | `projects.dependencies.destroy` | `Modules\Projects\Http\Controllers\ProjectWbsDependencyController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `POST` | `/api/v1/projects/{id}/derogations/{derogationId}/approve` | `projects.derogations.approve` | `Modules\Projects\Http\Controllers\ProjectControlTowerController@approveDerogation` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `POST` | `/api/v1/projects/{id}/derogations/{derogationId}/convert-change-order` | `projects.derogations.convert-change-order` | `Modules\Projects\Http\Controllers\ProjectControlTowerController@convertDerogationToChangeOrder` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `GET|HEAD` | `/api/v1/projects/{id}/evm-snapshots` | `projects.evm-snapshots` | `Modules\Projects\Http\Controllers\ProjectController@evmSnapshots` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `POST` | `/api/v1/projects/{id}/evm/compute` | `projects.evm.compute` | `Modules\Projects\Http\Controllers\ProjectEvmController@compute` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `PUT` | `/api/v1/projects/{id}/evm/etc` | `projects.evm.etc` | `Modules\Projects\Http\Controllers\ProjectEvmController@setManualEtc` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `GET|HEAD` | `/api/v1/projects/{id}/evm/ledger` | `projects.evm.ledger` | `Modules\Projects\Http\Controllers\ProjectEvmController@ledger` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `GET|HEAD` | `/api/v1/projects/{id}/evm/s-curve` | `projects.evm.s-curve` | `Modules\Projects\Http\Controllers\ProjectControlTowerController@sCurve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `GET|HEAD` | `/api/v1/projects/{id}/evm/snapshots` | `projects.evm.snapshots` | `Modules\Projects\Http\Controllers\ProjectEvmController@snapshots` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `GET|HEAD` | `/api/v1/projects/{id}/evm/waterfall` | `projects.evm.waterfall` | `Modules\Projects\Http\Controllers\ProjectEvmController@waterfall` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `GET|HEAD` | `/api/v1/projects/{id}/evm/wbs-breakdown` | `projects.evm.wbs-breakdown` | `Modules\Projects\Http\Controllers\ProjectEvmController@wbsBreakdown` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `POST` | `/api/v1/projects/{id}/evm/wip-valuation` | `projects.evm.wip-valuation` | `Modules\Projects\Http\Controllers\ProjectControlTowerController@runWipValuation` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `POST` | `/api/v1/projects/{id}/expenses` | `projects.expenses.store` | `Modules\Projects\Http\Controllers\ProjectExpenseController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `GET|HEAD` | `/api/v1/projects/{id}/financial-summary` | `projects.financial-summary` | `Modules\Projects\Http\Controllers\ProjectController@financialSummary` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `GET|HEAD` | `/api/v1/projects/{id}/forecast` | `projects.forecast.show` | `Modules\Projects\Http\Controllers\ProjectForecastController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `GET|HEAD` | `/api/v1/projects/{id}/gantt` | `projects.gantt` | `Modules\Projects\Http\Controllers\ProjectController@gantt` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `GET|HEAD` | `/api/v1/projects/{id}/kanban` | `projects.kanban` | `Modules\Projects\Http\Controllers\ProjectWbsController@kanban` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `GET|HEAD` | `/api/v1/projects/{id}/milestones` | `projects.milestones.index` | `Modules\Projects\Http\Controllers\ProjectMilestoneController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `POST` | `/api/v1/projects/{id}/milestones` | `projects.milestones.store` | `Modules\Projects\Http\Controllers\ProjectMilestoneController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `POST` | `/api/v1/projects/{id}/pause` | `projects.pause` | `Modules\Projects\Http\Controllers\ProjectController@pause` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `POST` | `/api/v1/projects/{id}/po-budget-check` | `projects.po-budget-check` | `Modules\Projects\Http\Controllers\ProjectControlTowerController@checkPoBudget` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `GET|HEAD` | `/api/v1/projects/{id}/profitability` | `projects.profitability` | `Modules\Projects\Http\Controllers\ProjectForecastController@profitability` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `POST` | `/api/v1/projects/{id}/recalculate-evm` | `projects.recalculate-evm` | `Modules\Projects\Http\Controllers\ProjectController@recalculateEVM` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `POST` | `/api/v1/projects/{id}/resume` | `projects.resume` | `Modules\Projects\Http\Controllers\ProjectController@resume` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `GET|HEAD` | `/api/v1/projects/{id}/retainer` | `projects.retainer.balance` | `Modules\Projects\Http\Controllers\ProjectContractBillingController@retainerBalance` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `POST` | `/api/v1/projects/{id}/retainer/consume` | `projects.retainer.consume` | `Modules\Projects\Http\Controllers\ProjectContractBillingController@retainerConsume` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `POST` | `/api/v1/projects/{id}/retainer/top-up` | `projects.retainer.top-up` | `Modules\Projects\Http\Controllers\ProjectContractBillingController@retainerTopUp` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `GET|HEAD` | `/api/v1/projects/{id}/retention` | `projects.retention.balance` | `Modules\Projects\Http\Controllers\ProjectContractBillingController@retentionBalance` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `POST` | `/api/v1/projects/{id}/retention/release` | `projects.retention.release` | `Modules\Projects\Http\Controllers\ProjectContractBillingController@retentionRelease` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `GET|HEAD` | `/api/v1/projects/{id}/revenue-recognitions` | `projects.revenue-recognitions.index` | `Modules\Projects\Http\Controllers\ProjectRevenueRecognitionController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `POST` | `/api/v1/projects/{id}/revenue-recognitions` | `projects.revenue-recognitions.store` | `Modules\Projects\Http\Controllers\ProjectRevenueRecognitionController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `GET|HEAD` | `/api/v1/projects/{id}/sal-certificates` | `projects.sal-certificates.index` | `Modules\Projects\Http\Controllers\ProjectContractBillingController@salIndex` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `POST` | `/api/v1/projects/{id}/sal-certificates` | `projects.sal-certificates.store` | `Modules\Projects\Http\Controllers\ProjectContractBillingController@salStore` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `POST` | `/api/v1/projects/{id}/sal-certificates/{salId}/approve-and-invoice` | `projects.sal-certificates.approve-and-invoice` | `Modules\Projects\Http\Controllers\ProjectContractBillingController@salApproveAndInvoice` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `POST` | `/api/v1/projects/{id}/sal-certificates/{salId}/cancel` | `projects.sal-certificates.cancel` | `Modules\Projects\Http\Controllers\ProjectContractBillingController@salCancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `POST` | `/api/v1/projects/{id}/sal-certificates/{salId}/submit` | `projects.sal-certificates.submit` | `Modules\Projects\Http\Controllers\ProjectContractBillingController@salSubmit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `POST` | `/api/v1/projects/{id}/schedule/baseline` | `projects.schedule.baseline` | `Modules\Projects\Http\Controllers\ProjectController@baselineSchedule` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `POST` | `/api/v1/projects/{id}/start` | `projects.start` | `Modules\Projects\Http\Controllers\ProjectController@start` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `PATCH` | `/api/v1/projects/{id}/status` | `projects.status` | `Modules\Projects\Http\Controllers\ProjectPortfolioController@changeStatus` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `GET|HEAD` | `/api/v1/projects/{id}/tasks` | `projects.tasks.index` | `Modules\Projects\Http\Controllers\ProjectTaskController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `POST` | `/api/v1/projects/{id}/tasks` | `projects.tasks.store` | `Modules\Projects\Http\Controllers\ProjectTaskController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `GET|HEAD` | `/api/v1/projects/{id}/timesheets` | `projects.timesheets.index` | `Modules\Projects\Http\Controllers\ProjectTimesheetController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `POST` | `/api/v1/projects/{id}/timesheets` | `projects.timesheets.store` | `Modules\Projects\Http\Controllers\ProjectTimesheetController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `PATCH` | `/api/v1/projects/{id}/wbs-lines/{lineId}/etc` | `projects.wbs-lines.etc` | `Modules\Projects\Http\Controllers\ProjectControlTowerController@updateWbsEtc` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `POST` | `/api/v1/projects/{id}/wbs-nodes` | `projects.wbs-nodes.store` | `Modules\Projects\Http\Controllers\ProjectWbsController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `PATCH` | `/api/v1/projects/{id}/wbs-nodes/reorder` | `projects.wbs-nodes.reorder` | `Modules\Projects\Http\Controllers\ProjectWbsController@reorder` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `PUT` | `/api/v1/projects/{id}/wbs-nodes/{nodeId}` | `projects.wbs-nodes.update` | `Modules\Projects\Http\Controllers\ProjectWbsController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `DELETE` | `/api/v1/projects/{id}/wbs-nodes/{nodeId}` | `projects.wbs-nodes.destroy` | `Modules\Projects\Http\Controllers\ProjectWbsController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |
| `POST` | `/api/v1/projects/{id}/wip-valuations` | `projects.wip-valuations.run-project` | `Modules\Projects\Http\Controllers\ProjectContractBillingController@wipRunProject` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/projects`

- **Route Name**: `projects.index`
- **Action**: `Modules\Projects\Http\Controllers\ProjectController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `status`
  - `project_type`
  - `contact_id`
  - `project_manager_user_id`
  - `search`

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

### `POST /api/v1/projects`

- **Route Name**: `projects.store`
- **Action**: `Modules\Projects\Http\Controllers\ProjectController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Projects\Http\Requests\StoreProjectRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `contact_id`: `['required', 'uuid', $this->tenantOwns('contacts')]`
    - `portfolio_id`: `['nullable', 'uuid', $this->tenantOwns('project_portfolios')]`
    - `cost_center_id`: `['nullable', 'uuid']`
    - `parent_project_id`: `['nullable', 'uuid', $this->tenantOwns('projects')]`
    - `project_number`: `['required', 'string', 'max:100']`
    - `name`: `['required', 'string', 'max:255']`
    - `description`: `['nullable', 'string', 'max:5000']`
    - `project_type`: `['required', 'string', Rule::in(self::ProjectTypes)]`
    - `billing_method`: `['required', 'string', Rule::in(self::BillingMethods)]`
    - `revenue_recognition_method`: `['nullable', 'string', Rule::in(Project::RecognitionMethods)]`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `planned_start_date`: `['required', 'date']`
    - `planned_end_date`: `['required', 'date', 'after_or_equal:planned_start_date']`
    - `project_manager_user_id`: `['required', 'uuid', $this->tenantMember()]`
    - `contract_value`: `['required', 'numeric', 'gte:0', 'max:999999999999']`
    - `cup_code`: `['nullable', 'string', 'regex:/^[A-Z0-9]{15}$/']`
    - `cig_code`: `['nullable', 'string', 'regex:/^[A-Z0-9]{10}$/']`
    - `sdi_reference_block`: `['nullable', 'string', Rule::in(['contract', 'convention'])]`
    - `sector_type`: `['string', Rule::in(Project::SectorTypes)]`
    - `working_days_mask`: `['string', 'regex:/^[01]{7}$/', 'not_in:0000000']`
    - `non_working_dates`: `['nullable', 'array', 'max:400']`
    - `non_working_dates.*`: `['date_format:Y-m-d']`
    - `auto_schedule`: `['boolean']`
    - `target_margin_percent`: `['nullable', 'numeric', 'between:-100,100']`
    - `phases`: `['nullable', 'array', 'max:100']`
    - `phases.*.name`: `['required', 'string', 'max:150']`
    - `phases.*.sequence_order`: `['nullable', 'integer', 'min:1']`
    - `phases.*.planned_start_date`: `['nullable', 'date']`
    - `phases.*.planned_end_date`: `['nullable', 'date']`
    - `milestones`: `['nullable', 'array', 'max:200']`
    - `milestones.*.name`: `['required', 'string', 'max:150']`
    - `milestones.*.milestone_date`: `['required', 'date']`
    - `milestones.*.billing_amount`: `['nullable', 'numeric', 'gte:0']`
    - `milestones.*.billing_percentage`: `['nullable', 'numeric', 'between:0,100']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Projects\Http\Resources\ProjectResource`
  - `id`: `$project->id`
  - `project_number`: `$project->project_number`
  - `name`: `$project->name`
  - `description`: `$project->description`
  - `project_type`: `$project->project_type`
  - `status`: `$project->status`
  - `billing_method`: `$project->billing_method`
  - `revenue_recognition_method`: `$project->revenue_recognition_method`
  - `contact_id`: `$project->contact_id`
  - `portfolio_id`: `$project->portfolio_id`
  - `parent_project_id`: `$project->parent_project_id`
  - `project_manager_user_id`: `$project->project_manager_user_id`
  - `currency`: `$project->currency`
  - `contract_value`: `(string) $project->contract_value`
  - `progress_percentage`: `(string) $project->progress_percentage`
  - `health_status`: `$project->health_status`
  - `cup_code`: `$project->cup_code`
  - `cig_code`: `$project->cig_code`
  - `sdi_reference_block`: `$project->sdi_reference_block`
  - `sector_type`: `$project->sector_type`
  - `working_days_mask`: `$project->working_days_mask`
  - `non_working_dates`: `$project->non_working_dates ?? []`
  - `auto_schedule`: `(bool) $project->auto_schedule`
  - `target_margin_percent`: `$project->target_margin_percent === null ? null : (string) $project->target_margin_percent`
  - `planned_hours`: `(string) $project->planned_hours`
  - `actual_hours`: `(string) $project->actual_hours`
  - `planned_cost`: `(string) $project->planned_cost`
  - `actual_cost`: `(string) $project->actual_cost`
  - `planned_revenue`: `(string) $project->planned_revenue`
  - `planned_start_date`: `$project->planned_start_date?->toDateString()`
  - `planned_end_date`: `$project->planned_end_date?->toDateString()`
  - `baseline_start_date`: `$project->baseline_start_date?->toDateString()`
  - `baseline_end_date`: `$project->baseline_end_date?->toDateString()`
  - `actual_start_date`: `$project->actual_start_date?->toDateString()`
  - `actual_end_date`: `$project->actual_end_date?->toDateString()`
  - `closed_at`: `$project->closed_at?->toIso8601String()`
  - `phases`: `$this->whenLoaded('phases')`
  - `milestones`: `ProjectMilestoneResource::collection($this->whenLoaded('milestones'))`
  - `financial_summary`: `new ProjectFinancialSummaryResource($this->whenLoaded('financialSummary'))`
  - `created_at`: `$project->created_at?->toIso8601String()`
  - `updated_at`: `$project->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Projects\Http\Resources\ProjectMilestoneResource`**:
    - `id`: `$milestone->id`
    - `project_id`: `$milestone->project_id`
    - `project_phase_id`: `$milestone->project_phase_id`
    - `name`: `$milestone->name`
    - `milestone_date`: `$milestone->milestone_date->toDateString()`
    - `billing_percentage`: `(string) $milestone->billing_percentage`
    - `billing_amount`: `(string) $milestone->billing_amount`
    - `is_completed`: `$milestone->is_completed`
    - `completed_at`: `$milestone->completed_at?->toIso8601String()`
    - `is_billed`: `$milestone->is_billed`
    - `invoice_id`: `$milestone->invoice_id`
  - **Nested Resource `Modules\Projects\Http\Resources\ProjectFinancialSummaryResource`**:
    - `project_id`: `$summary->project_id`
    - `total_contract_revenue`: `(string) $summary->total_contract_revenue`
    - `total_invoiced_revenue`: `(string) $summary->total_invoiced_revenue`
    - `total_recognized_revenue`: `(string) $summary->total_recognized_revenue`
    - `actual_cost`: `['labour' => (string) $summary->actual_labour_cost, 'material' => (string) $summary->actual_material_cost, 'supplier' => (string) $summary->actual_supplier_cost, 'fleet' => (string) $summary->actual_fleet_cost, 'expense' => (string) $summary->actual_expense_cost, 'total' => (string) $summary->total_actual_cost]`
    - `committed_po_cost`: `(string) $summary->committed_po_cost`
    - `gross_profit_amount`: `(string) $summary->gross_profit_amount`
    - `gross_profit_percentage`: `(string) $summary->gross_profit_percentage`
    - `evm`: `['budget_at_completion' => (string) $summary->budget_at_completion_bac, 'planned_value' => (string) $summary->planned_value_pv, 'earned_value' => (string) $summary->earned_value_ev, 'cost_performance_index' => (string) $summary->cost_performance_index_cpi, 'schedule_performance_index' => (string) $summary->schedule_performance_index_spi, 'estimate_at_completion' => (string) $summary->estimate_at_completion_eac, 'estimate_to_complete' => (string) $summary->estimate_to_complete_etc, 'variance_at_completion' => (string) $summary->variance_at_completion_vac]`
    - `last_recalculated_at`: `$summary->last_recalculated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', Project::class`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($scheduling !== [])`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/projects/change-orders/{orderId}/approve`

- **Route Name**: `projects.change-orders.approve`
- **Action**: `Modules\Projects\Http\Controllers\ProjectChangeOrderController@approve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `orderId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Projects\Http\Resources\ProjectChangeOrderResource`
  - `id`: `$order->id`
  - `project_id`: `$order->project_id`
  - `order_number`: `$order->order_number`
  - `title`: `$order->title`
  - `scope_description`: `$order->scope_description`
  - `cost_impact_amount`: `(string) $order->cost_impact_amount`
  - `revenue_impact_amount`: `(string) $order->revenue_impact_amount`
  - `schedule_impact_days`: `$order->schedule_impact_days`
  - `status`: `$order->status`
  - `approved_at`: `$order->approved_by_client_at?->toIso8601String()`
  - `rejection_reason`: `$order->rejection_reason`
  - `lines`: `$this->whenLoaded('lines')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'approve', $order`
- **Eager Loading (`with`/`load`)**: `'lines'`
- **Service / Action Calls**: `$this->changeOrderService->approveChangeOrder()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/projects/change-orders/{orderId}/reject`

- **Route Name**: `projects.change-orders.reject`
- **Action**: `Modules\Projects\Http\Controllers\ProjectChangeOrderController@reject`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `orderId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Projects\Http\Requests\RejectionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['required', 'string', 'min:3', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Projects\Http\Resources\ProjectChangeOrderResource`
  - `id`: `$order->id`
  - `project_id`: `$order->project_id`
  - `order_number`: `$order->order_number`
  - `title`: `$order->title`
  - `scope_description`: `$order->scope_description`
  - `cost_impact_amount`: `(string) $order->cost_impact_amount`
  - `revenue_impact_amount`: `(string) $order->revenue_impact_amount`
  - `schedule_impact_days`: `$order->schedule_impact_days`
  - `status`: `$order->status`
  - `approved_at`: `$order->approved_by_client_at?->toIso8601String()`
  - `rejection_reason`: `$order->rejection_reason`
  - `lines`: `$this->whenLoaded('lines')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'reject', $order`
- **Service / Action Calls**: `$this->changeOrderService->rejectChangeOrder()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/projects/evm/overhead-allocations`

- **Route Name**: `projects.evm.overhead-allocations`
- **Action**: `Modules\Projects\Http\Controllers\ProjectEvmController@allocateOverhead`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `weights` (default: `[]`)
  - `run_key`
  - `cost_center_id`
  - `pool_amount`
  - `period_start`
  - `period_end`
  - `driver`
  - `project_ids` (default: `[]`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Projects\Http\Requests\AllocateOverheadRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `run_key`: `['required', 'string', 'max:40', 'regex:/^[A-Za-z0-9._-]+$/']`
    - `cost_center_id`: `['required', 'uuid', $this->tenantOwns('cost_centers')]`
    - `pool_amount`: `['required', 'numeric', 'gt:0', 'max:999999999999']`
    - `period_start`: `['required', 'date']`
    - `period_end`: `['required', 'date', 'after_or_equal:period_start']`
    - `driver`: `['required', 'string', Rule::in(OverheadAllocationService::Drivers)]`
    - `weights`: `['required_if:driver,custom_weights', 'nullable', 'array', 'max:500']`
    - `weights.*`: `['numeric', 'gte:0', 'max:999999999999']`
    - `project_ids`: `['nullable', 'array', 'max:500']`
    - `project_ids.*`: `['uuid', $this->tenantOwns('projects')]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $handler->allocateOverhead(new AllocateOverheadToProjectsCommand((string) $request->input('run_key'), (string) $request->input('cost_center_id'), (string) $request->input('pool_amount'), (string) $request->input('period_start'), (string) $request->input('period_end'), (string) $request->input('driver'), $weights, array_values(array_map('strval', (array) $request->input('project_ids', [])))))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', Project::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/projects/evm/scurve`

- **Route Name**: `projects.evm.scurve`
- **Action**: `Modules\Projects\Http\Controllers\ProjectEvmController@scurve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `project_ids` (default: `[]`)
  - `granularity` (default: `'month'`)
  - `from`
  - `to`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Projects\Http\Requests\EvmScurveQueryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `project_ids`: `['nullable', 'array', 'max:200']`
    - `project_ids.*`: `['uuid', $this->tenantOwns('projects')]`
    - `granularity`: `['nullable', 'string', Rule::in(GetPortfolioEvmScurveQuery::Granularities)]`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $queries->scurve(new GetPortfolioEvmScurveQuery(array_values(array_map('strval', (array) $request->input('project_ids', []))), (string) $request->input('granularity', 'month'), $request->input('from'), $request->input('to')))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/projects/expenses/reports`

- **Route Name**: `projects.expense-reports.index`
- **Action**: `Modules\Projects\Http\Controllers\ProjectExpenseReportController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `mine`
  - `status`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['items', 'employee']`
- **Service / Action Calls**: `$this->projects->isManager()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/projects/expenses/reports`

- **Route Name**: `projects.expense-reports.store`
- **Action**: `Modules\Projects\Http\Controllers\ProjectExpenseReportController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Projects\Http\Requests\UpsertExpenseReportRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `title`: `['required', 'string', 'max:200']`
    - `period_start`: `['required', 'date_format:Y-m-d']`
    - `period_end`: `['required', 'date_format:Y-m-d', 'after_or_equal:period_start']`
    - `currency`: `['required', 'string', Rule::in((array) config('project_timesheets.expenses.currencies', ['CHF', 'EUR']))]`
    - `items`: `['present', 'array', 'max:200']`
    - `items.*.id`: `['nullable', 'uuid']`
    - `items.*.expense_date`: `['required', 'date_format:Y-m-d']`
    - `items.*.project_id`: `['required', 'uuid', $this->tenantOwns('projects')]`
    - `items.*.wbs_node_id`: `['nullable', 'uuid', $this->tenantOwns('project_wbs_nodes')]`
    - `items.*.category_code`: `['required', 'string', Rule::in(ProjectExpenseItem::Categories)]`
    - `items.*.description`: `['required', 'string', 'max:500']`
    - `items.*.amount`: `['nullable', 'numeric', 'gt:0', 'max:9999999999']`
    - `items.*.currency`: `['nullable', 'string', Rule::in((array) config('project_timesheets.expenses.currencies', ['CHF', 'EUR']))]`
    - `items.*.exchange_rate`: `['nullable', 'numeric', 'gt:0', 'max:99999']`
    - `items.*.vat_rate`: `['nullable', 'numeric', 'gte:0', 'max:100']`
    - `items.*.is_billable`: `['sometimes', 'boolean']`
    - `items.*.is_reimbursable`: `['sometimes', 'boolean']`
    - `items.*.mileage_km`: `['nullable', 'numeric', 'gt:0', 'max:100000']`
    - `items.*.mileage_rate`: `['nullable', 'numeric', 'gt:0', 'max:1000']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Projects\Http\Resources\ProjectExpenseReportResource`
  - `id`: `$report->id`
  - `employee_id`: `$report->employee_id`
  - `employee_name`: `$report->employee?->name`
  - `title`: `$report->title`
  - `period_start`: `$report->period_start->toDateString()`
  - `period_end`: `$report->period_end->toDateString()`
  - `currency`: `$report->currency`
  - `total_amount`: `(string) $report->total_amount`
  - `billable_amount`: `(string) $report->billable_amount`
  - `reimbursable_amount`: `(string) $report->reimbursable_amount`
  - `status`: `$report->status`
  - `rejection_reason`: `$report->rejection_reason`
  - `submitted_at`: `$report->submitted_at?->toIso8601String()`
  - `approved_at`: `$report->approved_at?->toIso8601String()`
  - `paid_at`: `$report->paid_at?->toIso8601String()`
  - `is_editable`: `$report->isEditable()`
  - `items`: `ProjectExpenseItemResource::collection($report->items)->resolve($request)`
  - **Nested Resource `Modules\Projects\Http\Resources\ProjectExpenseItemResource`**:
    - `id`: `$item->id`
    - `expense_report_id`: `$item->expense_report_id`
    - `expense_date`: `$item->expense_date->toDateString()`
    - `project_id`: `$item->project_id`
    - `wbs_node_id`: `$item->wbs_node_id`
    - `category_code`: `$item->category_code`
    - `description`: `$item->description`
    - `amount`: `(string) $item->amount`
    - `currency`: `$item->currency`
    - `exchange_rate`: `(string) $item->exchange_rate`
    - `vat_rate`: `(string) $item->vat_rate`
    - `vat_amount`: `(string) $item->vat_amount`
    - `is_billable`: `$item->is_billable`
    - `is_reimbursable`: `$item->is_reimbursable`
    - `mileage_km`: `$item->mileage_km === null ? null : (string) $item->mileage_km`
    - `mileage_rate`: `$item->mileage_rate === null ? null : (string) $item->mileage_rate`
    - `receipt_path`: `$item->receipt_path`
    - `receipt_name`: `$item->receipt_original_name`
    - `receipt_url`: `$item->receipt_path === null ? null : url("/api/v1/projects/expenses/reports/{$item->expense_report_id}/items/{$item->id}/receipt")`
    - `billing_status`: `$item->billing_status`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->reports->upsert()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/projects/expenses/reports/{reportId}`

- **Route Name**: `projects.expense-reports.show`
- **Action**: `Modules\Projects\Http\Controllers\ProjectExpenseReportController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `reportId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Projects\Http\Resources\ProjectExpenseReportResource`
  - `id`: `$report->id`
  - `employee_id`: `$report->employee_id`
  - `employee_name`: `$report->employee?->name`
  - `title`: `$report->title`
  - `period_start`: `$report->period_start->toDateString()`
  - `period_end`: `$report->period_end->toDateString()`
  - `currency`: `$report->currency`
  - `total_amount`: `(string) $report->total_amount`
  - `billable_amount`: `(string) $report->billable_amount`
  - `reimbursable_amount`: `(string) $report->reimbursable_amount`
  - `status`: `$report->status`
  - `rejection_reason`: `$report->rejection_reason`
  - `submitted_at`: `$report->submitted_at?->toIso8601String()`
  - `approved_at`: `$report->approved_at?->toIso8601String()`
  - `paid_at`: `$report->paid_at?->toIso8601String()`
  - `is_editable`: `$report->isEditable()`
  - `items`: `ProjectExpenseItemResource::collection($report->items)->resolve($request)`
  - **Nested Resource `Modules\Projects\Http\Resources\ProjectExpenseItemResource`**:
    - `id`: `$item->id`
    - `expense_report_id`: `$item->expense_report_id`
    - `expense_date`: `$item->expense_date->toDateString()`
    - `project_id`: `$item->project_id`
    - `wbs_node_id`: `$item->wbs_node_id`
    - `category_code`: `$item->category_code`
    - `description`: `$item->description`
    - `amount`: `(string) $item->amount`
    - `currency`: `$item->currency`
    - `exchange_rate`: `(string) $item->exchange_rate`
    - `vat_rate`: `(string) $item->vat_rate`
    - `vat_amount`: `(string) $item->vat_amount`
    - `is_billable`: `$item->is_billable`
    - `is_reimbursable`: `$item->is_reimbursable`
    - `mileage_km`: `$item->mileage_km === null ? null : (string) $item->mileage_km`
    - `mileage_rate`: `$item->mileage_rate === null ? null : (string) $item->mileage_rate`
    - `receipt_path`: `$item->receipt_path`
    - `receipt_name`: `$item->receipt_original_name`
    - `receipt_url`: `$item->receipt_path === null ? null : url("/api/v1/projects/expenses/reports/{$item->expense_report_id}/items/{$item->id}/receipt")`
    - `billing_status`: `$item->billing_status`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/projects/expenses/reports/{reportId}`

- **Route Name**: `projects.expense-reports.update`
- **Action**: `Modules\Projects\Http\Controllers\ProjectExpenseReportController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `reportId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Projects\Http\Requests\UpsertExpenseReportRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `title`: `['required', 'string', 'max:200']`
    - `period_start`: `['required', 'date_format:Y-m-d']`
    - `period_end`: `['required', 'date_format:Y-m-d', 'after_or_equal:period_start']`
    - `currency`: `['required', 'string', Rule::in((array) config('project_timesheets.expenses.currencies', ['CHF', 'EUR']))]`
    - `items`: `['present', 'array', 'max:200']`
    - `items.*.id`: `['nullable', 'uuid']`
    - `items.*.expense_date`: `['required', 'date_format:Y-m-d']`
    - `items.*.project_id`: `['required', 'uuid', $this->tenantOwns('projects')]`
    - `items.*.wbs_node_id`: `['nullable', 'uuid', $this->tenantOwns('project_wbs_nodes')]`
    - `items.*.category_code`: `['required', 'string', Rule::in(ProjectExpenseItem::Categories)]`
    - `items.*.description`: `['required', 'string', 'max:500']`
    - `items.*.amount`: `['nullable', 'numeric', 'gt:0', 'max:9999999999']`
    - `items.*.currency`: `['nullable', 'string', Rule::in((array) config('project_timesheets.expenses.currencies', ['CHF', 'EUR']))]`
    - `items.*.exchange_rate`: `['nullable', 'numeric', 'gt:0', 'max:99999']`
    - `items.*.vat_rate`: `['nullable', 'numeric', 'gte:0', 'max:100']`
    - `items.*.is_billable`: `['sometimes', 'boolean']`
    - `items.*.is_reimbursable`: `['sometimes', 'boolean']`
    - `items.*.mileage_km`: `['nullable', 'numeric', 'gt:0', 'max:100000']`
    - `items.*.mileage_rate`: `['nullable', 'numeric', 'gt:0', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Projects\Http\Resources\ProjectExpenseReportResource`
  - `id`: `$report->id`
  - `employee_id`: `$report->employee_id`
  - `employee_name`: `$report->employee?->name`
  - `title`: `$report->title`
  - `period_start`: `$report->period_start->toDateString()`
  - `period_end`: `$report->period_end->toDateString()`
  - `currency`: `$report->currency`
  - `total_amount`: `(string) $report->total_amount`
  - `billable_amount`: `(string) $report->billable_amount`
  - `reimbursable_amount`: `(string) $report->reimbursable_amount`
  - `status`: `$report->status`
  - `rejection_reason`: `$report->rejection_reason`
  - `submitted_at`: `$report->submitted_at?->toIso8601String()`
  - `approved_at`: `$report->approved_at?->toIso8601String()`
  - `paid_at`: `$report->paid_at?->toIso8601String()`
  - `is_editable`: `$report->isEditable()`
  - `items`: `ProjectExpenseItemResource::collection($report->items)->resolve($request)`
  - **Nested Resource `Modules\Projects\Http\Resources\ProjectExpenseItemResource`**:
    - `id`: `$item->id`
    - `expense_report_id`: `$item->expense_report_id`
    - `expense_date`: `$item->expense_date->toDateString()`
    - `project_id`: `$item->project_id`
    - `wbs_node_id`: `$item->wbs_node_id`
    - `category_code`: `$item->category_code`
    - `description`: `$item->description`
    - `amount`: `(string) $item->amount`
    - `currency`: `$item->currency`
    - `exchange_rate`: `(string) $item->exchange_rate`
    - `vat_rate`: `(string) $item->vat_rate`
    - `vat_amount`: `(string) $item->vat_amount`
    - `is_billable`: `$item->is_billable`
    - `is_reimbursable`: `$item->is_reimbursable`
    - `mileage_km`: `$item->mileage_km === null ? null : (string) $item->mileage_km`
    - `mileage_rate`: `$item->mileage_rate === null ? null : (string) $item->mileage_rate`
    - `receipt_path`: `$item->receipt_path`
    - `receipt_name`: `$item->receipt_original_name`
    - `receipt_url`: `$item->receipt_path === null ? null : url("/api/v1/projects/expenses/reports/{$item->expense_report_id}/items/{$item->id}/receipt")`
    - `billing_status`: `$item->billing_status`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->reports->upsert()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/projects/expenses/reports/{reportId}`

- **Route Name**: `projects.expense-reports.destroy`
- **Action**: `Modules\Projects\Http\Controllers\ProjectExpenseReportController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `reportId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['message' => 'Expense report deleted'])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->reports->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/projects/expenses/reports/{reportId}/approve`

- **Route Name**: `projects.expense-reports.approve`
- **Action**: `Modules\Projects\Http\Controllers\ProjectExpenseReportController@approve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `reportId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Projects\Http\Resources\ProjectExpenseReportResource`
  - `id`: `$report->id`
  - `employee_id`: `$report->employee_id`
  - `employee_name`: `$report->employee?->name`
  - `title`: `$report->title`
  - `period_start`: `$report->period_start->toDateString()`
  - `period_end`: `$report->period_end->toDateString()`
  - `currency`: `$report->currency`
  - `total_amount`: `(string) $report->total_amount`
  - `billable_amount`: `(string) $report->billable_amount`
  - `reimbursable_amount`: `(string) $report->reimbursable_amount`
  - `status`: `$report->status`
  - `rejection_reason`: `$report->rejection_reason`
  - `submitted_at`: `$report->submitted_at?->toIso8601String()`
  - `approved_at`: `$report->approved_at?->toIso8601String()`
  - `paid_at`: `$report->paid_at?->toIso8601String()`
  - `is_editable`: `$report->isEditable()`
  - `items`: `ProjectExpenseItemResource::collection($report->items)->resolve($request)`
  - **Nested Resource `Modules\Projects\Http\Resources\ProjectExpenseItemResource`**:
    - `id`: `$item->id`
    - `expense_report_id`: `$item->expense_report_id`
    - `expense_date`: `$item->expense_date->toDateString()`
    - `project_id`: `$item->project_id`
    - `wbs_node_id`: `$item->wbs_node_id`
    - `category_code`: `$item->category_code`
    - `description`: `$item->description`
    - `amount`: `(string) $item->amount`
    - `currency`: `$item->currency`
    - `exchange_rate`: `(string) $item->exchange_rate`
    - `vat_rate`: `(string) $item->vat_rate`
    - `vat_amount`: `(string) $item->vat_amount`
    - `is_billable`: `$item->is_billable`
    - `is_reimbursable`: `$item->is_reimbursable`
    - `mileage_km`: `$item->mileage_km === null ? null : (string) $item->mileage_km`
    - `mileage_rate`: `$item->mileage_rate === null ? null : (string) $item->mileage_rate`
    - `receipt_path`: `$item->receipt_path`
    - `receipt_name`: `$item->receipt_original_name`
    - `receipt_url`: `$item->receipt_path === null ? null : url("/api/v1/projects/expenses/reports/{$item->expense_report_id}/items/{$item->id}/receipt")`
    - `billing_status`: `$item->billing_status`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->reports->approve()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/projects/expenses/reports/{reportId}/items/{itemId}/receipt`

- **Route Name**: `projects.expense-reports.receipt.upload`
- **Action**: `Modules\Projects\Http\Controllers\ProjectExpenseReportController@uploadReceipt`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `reportId`, `itemId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Projects\Http\Requests\UploadExpenseReceiptRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `receipt`: `['required', 'file', 'mimes:jpg,jpeg,png,webp,pdf', 'max:' . (int) config('project_timesheets.expenses.receipt_max_kb', 10240)]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Projects\Http\Resources\ProjectExpenseItemResource`
  - `id`: `$item->id`
  - `expense_report_id`: `$item->expense_report_id`
  - `expense_date`: `$item->expense_date->toDateString()`
  - `project_id`: `$item->project_id`
  - `wbs_node_id`: `$item->wbs_node_id`
  - `category_code`: `$item->category_code`
  - `description`: `$item->description`
  - `amount`: `(string) $item->amount`
  - `currency`: `$item->currency`
  - `exchange_rate`: `(string) $item->exchange_rate`
  - `vat_rate`: `(string) $item->vat_rate`
  - `vat_amount`: `(string) $item->vat_amount`
  - `is_billable`: `$item->is_billable`
  - `is_reimbursable`: `$item->is_reimbursable`
  - `mileage_km`: `$item->mileage_km === null ? null : (string) $item->mileage_km`
  - `mileage_rate`: `$item->mileage_rate === null ? null : (string) $item->mileage_rate`
  - `receipt_path`: `$item->receipt_path`
  - `receipt_name`: `$item->receipt_original_name`
  - `receipt_url`: `$item->receipt_path === null ? null : url("/api/v1/projects/expenses/reports/{$item->expense_report_id}/items/{$item->id}/receipt")`
  - `billing_status`: `$item->billing_status`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->reports->uploadReceipt()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/projects/expenses/reports/{reportId}/items/{itemId}/receipt`

- **Route Name**: `projects.expense-reports.receipt.download`
- **Action**: `Modules\Projects\Http\Controllers\ProjectExpenseReportController@downloadReceipt`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `reportId`, `itemId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->reports->receiptOf()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/projects/expenses/reports/{reportId}/mark-paid`

- **Route Name**: `projects.expense-reports.mark-paid`
- **Action**: `Modules\Projects\Http\Controllers\ProjectExpenseReportController@markPaid`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `reportId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Projects\Http\Resources\ProjectExpenseReportResource`
  - `id`: `$report->id`
  - `employee_id`: `$report->employee_id`
  - `employee_name`: `$report->employee?->name`
  - `title`: `$report->title`
  - `period_start`: `$report->period_start->toDateString()`
  - `period_end`: `$report->period_end->toDateString()`
  - `currency`: `$report->currency`
  - `total_amount`: `(string) $report->total_amount`
  - `billable_amount`: `(string) $report->billable_amount`
  - `reimbursable_amount`: `(string) $report->reimbursable_amount`
  - `status`: `$report->status`
  - `rejection_reason`: `$report->rejection_reason`
  - `submitted_at`: `$report->submitted_at?->toIso8601String()`
  - `approved_at`: `$report->approved_at?->toIso8601String()`
  - `paid_at`: `$report->paid_at?->toIso8601String()`
  - `is_editable`: `$report->isEditable()`
  - `items`: `ProjectExpenseItemResource::collection($report->items)->resolve($request)`
  - **Nested Resource `Modules\Projects\Http\Resources\ProjectExpenseItemResource`**:
    - `id`: `$item->id`
    - `expense_report_id`: `$item->expense_report_id`
    - `expense_date`: `$item->expense_date->toDateString()`
    - `project_id`: `$item->project_id`
    - `wbs_node_id`: `$item->wbs_node_id`
    - `category_code`: `$item->category_code`
    - `description`: `$item->description`
    - `amount`: `(string) $item->amount`
    - `currency`: `$item->currency`
    - `exchange_rate`: `(string) $item->exchange_rate`
    - `vat_rate`: `(string) $item->vat_rate`
    - `vat_amount`: `(string) $item->vat_amount`
    - `is_billable`: `$item->is_billable`
    - `is_reimbursable`: `$item->is_reimbursable`
    - `mileage_km`: `$item->mileage_km === null ? null : (string) $item->mileage_km`
    - `mileage_rate`: `$item->mileage_rate === null ? null : (string) $item->mileage_rate`
    - `receipt_path`: `$item->receipt_path`
    - `receipt_name`: `$item->receipt_original_name`
    - `receipt_url`: `$item->receipt_path === null ? null : url("/api/v1/projects/expenses/reports/{$item->expense_report_id}/items/{$item->id}/receipt")`
    - `billing_status`: `$item->billing_status`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->reports->markPaid()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/projects/expenses/reports/{reportId}/reject`

- **Route Name**: `projects.expense-reports.reject`
- **Action**: `Modules\Projects\Http\Controllers\ProjectExpenseReportController@reject`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `reportId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Projects\Http\Requests\RejectionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['required', 'string', 'min:3', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Projects\Http\Resources\ProjectExpenseReportResource`
  - `id`: `$report->id`
  - `employee_id`: `$report->employee_id`
  - `employee_name`: `$report->employee?->name`
  - `title`: `$report->title`
  - `period_start`: `$report->period_start->toDateString()`
  - `period_end`: `$report->period_end->toDateString()`
  - `currency`: `$report->currency`
  - `total_amount`: `(string) $report->total_amount`
  - `billable_amount`: `(string) $report->billable_amount`
  - `reimbursable_amount`: `(string) $report->reimbursable_amount`
  - `status`: `$report->status`
  - `rejection_reason`: `$report->rejection_reason`
  - `submitted_at`: `$report->submitted_at?->toIso8601String()`
  - `approved_at`: `$report->approved_at?->toIso8601String()`
  - `paid_at`: `$report->paid_at?->toIso8601String()`
  - `is_editable`: `$report->isEditable()`
  - `items`: `ProjectExpenseItemResource::collection($report->items)->resolve($request)`
  - **Nested Resource `Modules\Projects\Http\Resources\ProjectExpenseItemResource`**:
    - `id`: `$item->id`
    - `expense_report_id`: `$item->expense_report_id`
    - `expense_date`: `$item->expense_date->toDateString()`
    - `project_id`: `$item->project_id`
    - `wbs_node_id`: `$item->wbs_node_id`
    - `category_code`: `$item->category_code`
    - `description`: `$item->description`
    - `amount`: `(string) $item->amount`
    - `currency`: `$item->currency`
    - `exchange_rate`: `(string) $item->exchange_rate`
    - `vat_rate`: `(string) $item->vat_rate`
    - `vat_amount`: `(string) $item->vat_amount`
    - `is_billable`: `$item->is_billable`
    - `is_reimbursable`: `$item->is_reimbursable`
    - `mileage_km`: `$item->mileage_km === null ? null : (string) $item->mileage_km`
    - `mileage_rate`: `$item->mileage_rate === null ? null : (string) $item->mileage_rate`
    - `receipt_path`: `$item->receipt_path`
    - `receipt_name`: `$item->receipt_original_name`
    - `receipt_url`: `$item->receipt_path === null ? null : url("/api/v1/projects/expenses/reports/{$item->expense_report_id}/items/{$item->id}/receipt")`
    - `billing_status`: `$item->billing_status`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->reports->reject()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/projects/expenses/reports/{reportId}/submit`

- **Route Name**: `projects.expense-reports.submit`
- **Action**: `Modules\Projects\Http\Controllers\ProjectExpenseReportController@submit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `reportId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Projects\Http\Resources\ProjectExpenseReportResource`
  - `id`: `$report->id`
  - `employee_id`: `$report->employee_id`
  - `employee_name`: `$report->employee?->name`
  - `title`: `$report->title`
  - `period_start`: `$report->period_start->toDateString()`
  - `period_end`: `$report->period_end->toDateString()`
  - `currency`: `$report->currency`
  - `total_amount`: `(string) $report->total_amount`
  - `billable_amount`: `(string) $report->billable_amount`
  - `reimbursable_amount`: `(string) $report->reimbursable_amount`
  - `status`: `$report->status`
  - `rejection_reason`: `$report->rejection_reason`
  - `submitted_at`: `$report->submitted_at?->toIso8601String()`
  - `approved_at`: `$report->approved_at?->toIso8601String()`
  - `paid_at`: `$report->paid_at?->toIso8601String()`
  - `is_editable`: `$report->isEditable()`
  - `items`: `ProjectExpenseItemResource::collection($report->items)->resolve($request)`
  - **Nested Resource `Modules\Projects\Http\Resources\ProjectExpenseItemResource`**:
    - `id`: `$item->id`
    - `expense_report_id`: `$item->expense_report_id`
    - `expense_date`: `$item->expense_date->toDateString()`
    - `project_id`: `$item->project_id`
    - `wbs_node_id`: `$item->wbs_node_id`
    - `category_code`: `$item->category_code`
    - `description`: `$item->description`
    - `amount`: `(string) $item->amount`
    - `currency`: `$item->currency`
    - `exchange_rate`: `(string) $item->exchange_rate`
    - `vat_rate`: `(string) $item->vat_rate`
    - `vat_amount`: `(string) $item->vat_amount`
    - `is_billable`: `$item->is_billable`
    - `is_reimbursable`: `$item->is_reimbursable`
    - `mileage_km`: `$item->mileage_km === null ? null : (string) $item->mileage_km`
    - `mileage_rate`: `$item->mileage_rate === null ? null : (string) $item->mileage_rate`
    - `receipt_path`: `$item->receipt_path`
    - `receipt_name`: `$item->receipt_original_name`
    - `receipt_url`: `$item->receipt_path === null ? null : url("/api/v1/projects/expenses/reports/{$item->expense_report_id}/items/{$item->id}/receipt")`
    - `billing_status`: `$item->billing_status`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->reports->submit()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/projects/expenses/{expenseId}/approve`

- **Route Name**: `projects.expenses.approve`
- **Action**: `Modules\Projects\Http\Controllers\ProjectExpenseController@approve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `expenseId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Projects\Http\Resources\ProjectCostEntryResource`
  - `id`: `$entry->id`
  - `project_id`: `$entry->project_id`
  - `project_phase_id`: `$entry->project_phase_id`
  - `project_task_id`: `$entry->project_task_id`
  - `cost_source_type`: `$entry->cost_source_type`
  - `cost_source_id`: `$entry->cost_source_id`
  - `cost_category`: `$entry->cost_category`
  - `description`: `$entry->description`
  - `quantity`: `(string) $entry->quantity`
  - `uom`: `$entry->uom`
  - `unit_cost`: `(string) $entry->unit_cost`
  - `total_cost`: `(string) $entry->total_cost`
  - `is_billable`: `$entry->is_billable`
  - `invoice_id`: `$entry->invoice_id`
  - `incurred_date`: `$entry->incurred_date->toDateString()`
  - `approval_status`: `$entry->approval_status`
  - `rejection_reason`: `$entry->rejection_reason`
  - `allocations`: `$this->whenLoaded('allocations')`
  - `created_at`: `$entry->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->expenseService->approveExpense()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/projects/expenses/{expenseId}/reject`

- **Route Name**: `projects.expenses.reject`
- **Action**: `Modules\Projects\Http\Controllers\ProjectExpenseController@reject`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `expenseId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Projects\Http\Requests\RejectionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['required', 'string', 'min:3', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Projects\Http\Resources\ProjectCostEntryResource`
  - `id`: `$entry->id`
  - `project_id`: `$entry->project_id`
  - `project_phase_id`: `$entry->project_phase_id`
  - `project_task_id`: `$entry->project_task_id`
  - `cost_source_type`: `$entry->cost_source_type`
  - `cost_source_id`: `$entry->cost_source_id`
  - `cost_category`: `$entry->cost_category`
  - `description`: `$entry->description`
  - `quantity`: `(string) $entry->quantity`
  - `uom`: `$entry->uom`
  - `unit_cost`: `(string) $entry->unit_cost`
  - `total_cost`: `(string) $entry->total_cost`
  - `is_billable`: `$entry->is_billable`
  - `invoice_id`: `$entry->invoice_id`
  - `incurred_date`: `$entry->incurred_date->toDateString()`
  - `approval_status`: `$entry->approval_status`
  - `rejection_reason`: `$entry->rejection_reason`
  - `allocations`: `$this->whenLoaded('allocations')`
  - `created_at`: `$entry->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->expenseService->rejectExpense()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/projects/from-template`

- **Route Name**: `projects.from-template`
- **Action**: `Modules\Projects\Http\Controllers\ProjectPortfolioController@fromTemplate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Projects\Http\Requests\StoreProjectFromTemplateRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `template_id`: `['required', 'uuid', $this->tenantExists('project_templates')]`
    - `contact_id`: `['required', 'uuid', $this->tenantOwns('contacts')]`
    - `portfolio_id`: `['nullable', 'uuid', $this->tenantOwns('project_portfolios')]`
    - `cost_center_id`: `['nullable', 'uuid']`
    - `project_number`: `['required', 'string', 'max:100']`
    - `name`: `['nullable', 'string', 'max:255']`
    - `description`: `['nullable', 'string', 'max:5000']`
    - `project_type`: `['required', 'string', Rule::in(StoreProjectRequest::ProjectTypes)]`
    - `billing_method`: `['required', 'string', Rule::in(StoreProjectRequest::BillingMethods)]`
    - `revenue_recognition_method`: `['nullable', 'string', Rule::in(Project::RecognitionMethods)]`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `planned_start_date`: `['required', 'date']`
    - `planned_end_date`: `['nullable', 'date', 'after_or_equal:planned_start_date']`
    - `project_manager_user_id`: `['required', 'uuid', $this->tenantMember()]`
    - `contract_value`: `['nullable', 'numeric', 'gte:0', 'max:999999999999']`
    - `cup_code`: `['nullable', 'string', 'regex:/^[A-Z0-9]{15}$/']`
    - `cig_code`: `['nullable', 'string', 'regex:/^[A-Z0-9]{10}$/']`
    - `sdi_reference_block`: `['nullable', 'string', Rule::in(['contract', 'convention'])]`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Projects\Http\Resources\ProjectResource`
  - `id`: `$project->id`
  - `project_number`: `$project->project_number`
  - `name`: `$project->name`
  - `description`: `$project->description`
  - `project_type`: `$project->project_type`
  - `status`: `$project->status`
  - `billing_method`: `$project->billing_method`
  - `revenue_recognition_method`: `$project->revenue_recognition_method`
  - `contact_id`: `$project->contact_id`
  - `portfolio_id`: `$project->portfolio_id`
  - `parent_project_id`: `$project->parent_project_id`
  - `project_manager_user_id`: `$project->project_manager_user_id`
  - `currency`: `$project->currency`
  - `contract_value`: `(string) $project->contract_value`
  - `progress_percentage`: `(string) $project->progress_percentage`
  - `health_status`: `$project->health_status`
  - `cup_code`: `$project->cup_code`
  - `cig_code`: `$project->cig_code`
  - `sdi_reference_block`: `$project->sdi_reference_block`
  - `sector_type`: `$project->sector_type`
  - `working_days_mask`: `$project->working_days_mask`
  - `non_working_dates`: `$project->non_working_dates ?? []`
  - `auto_schedule`: `(bool) $project->auto_schedule`
  - `target_margin_percent`: `$project->target_margin_percent === null ? null : (string) $project->target_margin_percent`
  - `planned_hours`: `(string) $project->planned_hours`
  - `actual_hours`: `(string) $project->actual_hours`
  - `planned_cost`: `(string) $project->planned_cost`
  - `actual_cost`: `(string) $project->actual_cost`
  - `planned_revenue`: `(string) $project->planned_revenue`
  - `planned_start_date`: `$project->planned_start_date?->toDateString()`
  - `planned_end_date`: `$project->planned_end_date?->toDateString()`
  - `baseline_start_date`: `$project->baseline_start_date?->toDateString()`
  - `baseline_end_date`: `$project->baseline_end_date?->toDateString()`
  - `actual_start_date`: `$project->actual_start_date?->toDateString()`
  - `actual_end_date`: `$project->actual_end_date?->toDateString()`
  - `closed_at`: `$project->closed_at?->toIso8601String()`
  - `phases`: `$this->whenLoaded('phases')`
  - `milestones`: `ProjectMilestoneResource::collection($this->whenLoaded('milestones'))`
  - `financial_summary`: `new ProjectFinancialSummaryResource($this->whenLoaded('financialSummary'))`
  - `created_at`: `$project->created_at?->toIso8601String()`
  - `updated_at`: `$project->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Projects\Http\Resources\ProjectMilestoneResource`**:
    - `id`: `$milestone->id`
    - `project_id`: `$milestone->project_id`
    - `project_phase_id`: `$milestone->project_phase_id`
    - `name`: `$milestone->name`
    - `milestone_date`: `$milestone->milestone_date->toDateString()`
    - `billing_percentage`: `(string) $milestone->billing_percentage`
    - `billing_amount`: `(string) $milestone->billing_amount`
    - `is_completed`: `$milestone->is_completed`
    - `completed_at`: `$milestone->completed_at?->toIso8601String()`
    - `is_billed`: `$milestone->is_billed`
    - `invoice_id`: `$milestone->invoice_id`
  - **Nested Resource `Modules\Projects\Http\Resources\ProjectFinancialSummaryResource`**:
    - `project_id`: `$summary->project_id`
    - `total_contract_revenue`: `(string) $summary->total_contract_revenue`
    - `total_invoiced_revenue`: `(string) $summary->total_invoiced_revenue`
    - `total_recognized_revenue`: `(string) $summary->total_recognized_revenue`
    - `actual_cost`: `['labour' => (string) $summary->actual_labour_cost, 'material' => (string) $summary->actual_material_cost, 'supplier' => (string) $summary->actual_supplier_cost, 'fleet' => (string) $summary->actual_fleet_cost, 'expense' => (string) $summary->actual_expense_cost, 'total' => (string) $summary->total_actual_cost]`
    - `committed_po_cost`: `(string) $summary->committed_po_cost`
    - `gross_profit_amount`: `(string) $summary->gross_profit_amount`
    - `gross_profit_percentage`: `(string) $summary->gross_profit_percentage`
    - `evm`: `['budget_at_completion' => (string) $summary->budget_at_completion_bac, 'planned_value' => (string) $summary->planned_value_pv, 'earned_value' => (string) $summary->earned_value_ev, 'cost_performance_index' => (string) $summary->cost_performance_index_cpi, 'schedule_performance_index' => (string) $summary->schedule_performance_index_spi, 'estimate_at_completion' => (string) $summary->estimate_at_completion_eac, 'estimate_to_complete' => (string) $summary->estimate_to_complete_etc, 'variance_at_completion' => (string) $summary->variance_at_completion_vac]`
    - `last_recalculated_at`: `$summary->last_recalculated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', Project::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/projects/milestones/{milestoneId}`

- **Route Name**: `projects.milestones.update`
- **Action**: `Modules\Projects\Http\Controllers\ProjectMilestoneController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `milestoneId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Projects\Http\Requests\StoreMilestoneRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `[$required, 'string', 'max:150']`
    - `milestone_date`: `[$required, 'date']`
    - `project_phase_id`: `['sometimes', 'nullable', 'uuid', $this->tenantOwns('project_phases')]`
    - `billing_amount`: `['sometimes', 'numeric', 'gte:0', 'max:999999999999']`
    - `billing_percentage`: `['sometimes', 'numeric', 'between:0,100']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Projects\Http\Resources\ProjectMilestoneResource`
  - `id`: `$milestone->id`
  - `project_id`: `$milestone->project_id`
  - `project_phase_id`: `$milestone->project_phase_id`
  - `name`: `$milestone->name`
  - `milestone_date`: `$milestone->milestone_date->toDateString()`
  - `billing_percentage`: `(string) $milestone->billing_percentage`
  - `billing_amount`: `(string) $milestone->billing_amount`
  - `is_completed`: `$milestone->is_completed`
  - `completed_at`: `$milestone->completed_at?->toIso8601String()`
  - `is_billed`: `$milestone->is_billed`
  - `invoice_id`: `$milestone->invoice_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', Project::findOrFail($milestone->project_id`
- **Service / Action Calls**: `$this->milestones->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/projects/milestones/{milestoneId}/complete`

- **Route Name**: `projects.milestones.complete`
- **Action**: `Modules\Projects\Http\Controllers\ProjectMilestoneController@complete`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `milestoneId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Projects\Http\Resources\ProjectMilestoneResource`
  - `id`: `$milestone->id`
  - `project_id`: `$milestone->project_id`
  - `project_phase_id`: `$milestone->project_phase_id`
  - `name`: `$milestone->name`
  - `milestone_date`: `$milestone->milestone_date->toDateString()`
  - `billing_percentage`: `(string) $milestone->billing_percentage`
  - `billing_amount`: `(string) $milestone->billing_amount`
  - `is_completed`: `$milestone->is_completed`
  - `completed_at`: `$milestone->completed_at?->toIso8601String()`
  - `is_billed`: `$milestone->is_billed`
  - `invoice_id`: `$milestone->invoice_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', Project::findOrFail($milestone->project_id`
- **Service / Action Calls**: `$this->milestones->complete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/projects/portfolio`

- **Route Name**: `projects.portfolio`
- **Action**: `Modules\Projects\Http\Controllers\ProjectPortfolioController@portfolio`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `has_public_codes`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Projects\Http\Resources\ProjectPortfolioItemResource`
  - `id`: `$project->id`
  - `project_number`: `$project->project_number`
  - `name`: `$project->name`
  - `status`: `$project->status`
  - `health_status`: `$project->health_status`
  - `project_type`: `$project->project_type`
  - `sector_type`: `$project->sector_type`
  - `billing_method`: `$project->billing_method`
  - `contact_id`: `$project->contact_id`
  - `customer_name`: `$project->relationLoaded('client') ? $project->client?->company_name : null`
  - `project_manager_user_id`: `$project->project_manager_user_id`
  - `portfolio_id`: `$project->portfolio_id`
  - `planned_start_date`: `$project->planned_start_date?->toDateString()`
  - `planned_end_date`: `$project->planned_end_date?->toDateString()`
  - `cup_code`: `$project->cup_code`
  - `cig_code`: `$project->cig_code`
  - `contract_value`: `(string) $project->contract_value`
  - `planned_hours`: `(string) $project->planned_hours`
  - `actual_hours`: `(string) $project->actual_hours`
  - `planned_cost`: `(string) $project->planned_cost`
  - `actual_cost`: `(string) $project->actual_cost`
  - `planned_revenue`: `(string) $project->planned_revenue`
  - `progress_percentage`: `(string) $project->progress_percentage`
  - `currency`: `$project->currency`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/projects/rate-cards`

- **Route Name**: `projects.rate-cards.index`
- **Action**: `Modules\Projects\Http\Controllers\ProjectResourceController@rateCards`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `project_id`
  - `user_id`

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

### `POST /api/v1/projects/rate-cards`

- **Route Name**: `projects.rate-cards.store`
- **Action**: `Modules\Projects\Http\Controllers\ProjectResourceController@storeRateCard`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Projects\Http\Requests\StoreRateCardRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `project_id`: `['nullable', 'uuid', $this->tenantOwns('projects')]`
    - `user_id`: `['nullable', 'required_without:role', 'uuid', $this->tenantMember()]`
    - `role`: `['nullable', 'required_without:user_id', 'string', 'max:100']`
    - `cost_rate`: `['required', 'numeric', 'gte:0', 'max:99999']`
    - `bill_rate`: `['required', 'numeric', 'gte:0', 'max:99999']`
    - `valid_from`: `['nullable', 'date']`
    - `valid_to`: `['nullable', 'date', 'after_or_equal:valid_from']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Projects\Http\Resources\ProjectRateCardResource`
  - `id`: `$card->id`
  - `project_id`: `$card->project_id`
  - `user_id`: `$card->user_id`
  - `role`: `$card->role`
  - `cost_rate`: `(string) $card->cost_rate`
  - `bill_rate`: `(string) $card->bill_rate`
  - `valid_from`: `$card->valid_from?->toDateString()`
  - `valid_to`: `$card->valid_to?->toDateString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', Project::findOrFail($data['project_id']`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!empty($data['project_id']))`
  - Branch: `else (ramo negativo di `!empty($data['project_id'])`)`
  - Branch: `if ($overlap)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/projects/rate-cards/{rateCardId}`

- **Route Name**: `projects.rate-cards.destroy`
- **Action**: `Modules\Projects\Http\Controllers\ProjectResourceController@destroyRateCard`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `rateCardId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['message' => 'Rate card deleted'])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', Project::findOrFail($card->project_id`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($card->project_id !== null)`
  - Branch: `else (ramo negativo di `$card->project_id !== null`)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/projects/resource-capacity`

- **Route Name**: `projects.resource-capacity`
- **Action**: `Modules\Projects\Http\Controllers\ProjectResourceController@capacity`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Projects\Http\Requests\CapacityQueryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `from`: `['required', 'date_format:Y-m-d']`
    - `to`: `['required', 'date_format:Y-m-d', 'after_or_equal:from']`
    - `user_id`: `['nullable', 'uuid', $this->tenantMember()]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->capacity->weeklyLoad(CarbonImmutable::parse($data['from']), CarbonImmutable::parse($data['to']), $data['user_id'] ?? null)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->capacity->weeklyLoad()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/projects/resources`

- **Route Name**: `projects.resources.index`
- **Action**: `Modules\Projects\Http\Controllers\ProjectResourceController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'capacityProfile'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/projects/resources/{userId}`

- **Route Name**: `projects.resources.upsert`
- **Action**: `Modules\Projects\Http\Controllers\ProjectResourceController@upsert`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `userId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Projects\Http\Requests\UpsertPersonResourceRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `['nullable', 'string', 'max:150']`
    - `internal_hourly_cost`: `['required', 'numeric', 'gte:0', 'max:99999']`
    - `billing_hourly_rate`: `['required', 'numeric', 'gte:0', 'max:99999']`
    - `weekly_capacity_hours`: `['nullable', 'numeric', 'gte:0', 'max:168']`
    - `is_active`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Projects\Http\Resources\PersonResourceResource`
  - `id`: `$resource->id`
  - `user_id`: `$resource->user_id`
  - `name`: `$resource->name`
  - `resource_type`: `$resource->resource_type`
  - `internal_hourly_cost`: `(string) $resource->internal_hourly_cost`
  - `billing_hourly_rate`: `(string) $resource->billing_hourly_rate`
  - `weekly_capacity_hours`: `$profile !== null ? (string) $profile->weekly_capacity_hours : null`
  - `is_active`: `$resource->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->capacity->upsertPersonResource()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/projects/task-assignments/{assignmentId}`

- **Route Name**: `projects.task-assignments.destroy`
- **Action**: `Modules\Projects\Http\Controllers\ProjectTaskController@unassign`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `assignmentId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['message' => 'Assignment removed'])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'plan', ProjectTask::findOrFail($assignment->project_task_id`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/projects/task-dependencies/{dependencyId}`

- **Route Name**: `projects.task-dependencies.destroy`
- **Action**: `Modules\Projects\Http\Controllers\ProjectTaskController@removeDependency`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `dependencyId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['message' => 'Dependency removed'])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'plan', ProjectTask::findOrFail($dependency->successor_task_id`
- **Service / Action Calls**: `$this->schedule->removeDependency()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/projects/tasks/{taskId}`

- **Route Name**: `projects.tasks.update`
- **Action**: `Modules\Projects\Http\Controllers\ProjectTaskController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `taskId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Projects\Http\Requests\UpdateTaskRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `title`: `['sometimes', 'string', 'max:255']`
    - `description`: `['sometimes', 'nullable', 'string', 'max:5000']`
    - `wbs_code`: `['sometimes', 'nullable', 'string', 'max:50']`
    - `sort_order`: `['sometimes', 'integer', 'min:0']`
    - `project_phase_id`: `['sometimes', 'nullable', 'uuid', $this->tenantOwns('project_phases')]`
    - `project_milestone_id`: `['sometimes', 'nullable', 'uuid', $this->tenantOwns('project_milestones')]`
    - `parent_task_id`: `['sometimes', 'nullable', 'uuid', $this->tenantOwns('project_tasks')]`
    - `status`: `['sometimes', 'string', Rule::in(ProjectTask::Statuses)]`
    - `priority`: `['sometimes', 'string', Rule::in(['low', 'medium', 'high', 'urgent'])]`
    - `planned_start_date`: `['sometimes', 'date']`
    - `planned_end_date`: `['sometimes', 'date']`
    - `actual_start_date`: `['sometimes', 'nullable', 'date']`
    - `actual_end_date`: `['sometimes', 'nullable', 'date']`
    - `estimated_hours`: `['sometimes', 'numeric', 'gte:0', 'max:999999']`
    - `progress_percentage`: `['sometimes', 'numeric', 'between:0,100']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Projects\Http\Resources\ProjectTaskResource`
  - `id`: `$task->id`
  - `project_id`: `$task->project_id`
  - `project_phase_id`: `$task->project_phase_id`
  - `project_milestone_id`: `$task->project_milestone_id`
  - `parent_task_id`: `$task->parent_task_id`
  - `task_number`: `$task->task_number`
  - `wbs_code`: `$task->wbs_code`
  - `sort_order`: `$task->sort_order`
  - `title`: `$task->title`
  - `description`: `$task->description`
  - `status`: `$task->status`
  - `priority`: `$task->priority`
  - `planned_start_date`: `$task->planned_start_date->toDateString()`
  - `planned_end_date`: `$task->planned_end_date->toDateString()`
  - `baseline_start_date`: `$task->baseline_start_date?->toDateString()`
  - `baseline_end_date`: `$task->baseline_end_date?->toDateString()`
  - `actual_start_date`: `$task->actual_start_date?->toDateString()`
  - `actual_end_date`: `$task->actual_end_date?->toDateString()`
  - `estimated_hours`: `(string) $task->estimated_hours`
  - `actual_hours`: `(string) $task->actual_hours`
  - `progress_percentage`: `(string) $task->progress_percentage`
  - `assignments`: `$this->whenLoaded('assignments', fn() => $task->assignments->map(static fn(ProjectTaskAssignment $assignment): array => self::assignment($assignment))->all())`
  - `dependencies`: `$this->whenLoaded('predecessors', fn() => $task->predecessors->map(static fn(ProjectTaskDependency $dependency): array => self::dependency($dependency))->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $task`
- **Eager Loading (`with`/`load`)**: `['assignments', 'predecessors']`
- **Service / Action Calls**: `$this->schedule->updateTask()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/projects/tasks/{taskId}`

- **Route Name**: `projects.tasks.destroy`
- **Action**: `Modules\Projects\Http\Controllers\ProjectTaskController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `taskId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['message' => 'Task deleted'])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $task`
- **Service / Action Calls**: `$this->schedule->deleteTask()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/projects/tasks/{taskId}/assignments`

- **Route Name**: `projects.tasks.assignments.store`
- **Action**: `Modules\Projects\Http\Controllers\ProjectTaskController@assign`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `taskId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Projects\Http\Requests\StoreTaskAssignmentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `user_id`: `['required', 'uuid', $this->tenantMember()]`
    - `allocated_hours`: `['required', 'numeric', 'gte:0', 'max:99999']`
    - `role_description`: `['nullable', 'string', 'max:100']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => ProjectTaskResource::assignment($assignment)], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'plan', $task`
- **Service / Action Calls**: `$this->schedule->assign()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/projects/tasks/{taskId}/dependencies`

- **Route Name**: `projects.tasks.dependencies.store`
- **Action**: `Modules\Projects\Http\Controllers\ProjectTaskController@addDependency`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `taskId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Projects\Http\Requests\StoreTaskDependencyRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `predecessor_task_id`: `['required', 'uuid', $this->tenantOwns('project_tasks')]`
    - `dependency_type`: `['nullable', 'string', Rule::in(ProjectTaskDependency::Types)]`
    - `lag_days`: `['nullable', 'integer', 'between:-365,365']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => ProjectTaskResource::dependency($dependency)], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'plan', $task`
- **Service / Action Calls**: `$this->schedule->addDependency()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/projects/templates`

- **Route Name**: `projects.templates.index`
- **Action**: `Modules\Projects\Http\Controllers\ProjectTemplateController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Projects\Http\Resources\ProjectTemplateResource`
  - `id`: `$template->id`
  - `code`: `$template->code`
  - `name`: `$template->name`
  - `description`: `$template->description`
  - `is_active`: `$template->is_active`
  - `node_count`: `$this->countNodes($nodes)`
  - `dependency_count`: `count((array) ($structure['dependencies'] ?? []))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/projects/templates`

- **Route Name**: `projects.templates.store`
- **Action**: `Modules\Projects\Http\Controllers\ProjectTemplateController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Projects\Http\Requests\StoreProjectTemplateRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `['required', 'string', 'max:50', Rule::unique('project_templates', 'code')->where('tenant_id', $tenantId)->whereNull('deleted_at')]`
    - `name`: `['required', 'string', 'max:255']`
    - `description`: `['nullable', 'string', 'max:5000']`
    - `source_project_id`: `['nullable', 'uuid', 'required_without:structure', $this->tenantOwns('projects')]`
    - `structure`: `['nullable', 'array', 'required_without:source_project_id']`
    - `structure.nodes`: `['required_with:structure', 'array', 'min:1']`
    - `structure.dependencies`: `['nullable', 'array']`
    - `structure.dependencies.*.predecessor`: `['required', 'string']`
    - `structure.dependencies.*.successor`: `['required', 'string']`
    - `structure.dependencies.*.type`: `['nullable', 'string', Rule::in(['FS', 'SS', 'FF', 'SF'])]`
    - `structure.dependencies.*.lag_days`: `['nullable', 'integer', 'between:-3650,3650']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Projects\Http\Resources\ProjectTemplateResource`
  - `id`: `$template->id`
  - `code`: `$template->code`
  - `name`: `$template->name`
  - `description`: `$template->description`
  - `is_active`: `$template->is_active`
  - `node_count`: `$this->countNodes($nodes)`
  - `dependency_count`: `count((array) ($structure['dependencies'] ?? []))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', Project::class`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (isset($data['source_project_id']))`
  - Branch: `else (ramo negativo di `isset($data['source_project_id'])`)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/projects/templates/{templateId}`

- **Route Name**: `projects.templates.destroy`
- **Action**: `Modules\Projects\Http\Controllers\ProjectTemplateController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `templateId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 204, 401, 403, 404)
- **Inline Response**: `response()->json(null, 204)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', Project::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/projects/timesheets/approvals/inbox`

- **Route Name**: `projects.timesheets.approvals.inbox`
- **Action**: `Modules\Projects\Http\Controllers\ProjectWeeklyTimesheetController@approvalInbox`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `scope` (default: `GetManagerApprovalInboxQuery::ScopeAll`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $this->inbox->handle(new GetManagerApprovalInboxQuery($this->me($request), $scope), $request->user())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->inbox->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/projects/timesheets/entries/pm-approve`

- **Route Name**: `projects.timesheets.entries.pm-approve-bulk`
- **Action**: `Modules\Projects\Http\Controllers\ProjectWeeklyTimesheetController@approveEntries`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Projects\Http\Requests\BulkApproveTimesheetRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `entry_ids`: `['required_without:period_ids', 'array', 'min:1', 'max:500']`
    - `entry_ids.*`: `['uuid', 'distinct']`
    - `period_ids`: `['required_without:entry_ids', 'array', 'min:1', 'max:200']`
    - `period_ids.*`: `['uuid', 'distinct']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => ['approved' => $approved]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->weekly->approve()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/projects/timesheets/entries/{entryId}/pm-approve`

- **Route Name**: `projects.timesheets.entries.pm-approve`
- **Action**: `Modules\Projects\Http\Controllers\ProjectWeeklyTimesheetController@approveEntry`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `entryId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404, 409)
- **Inline Response**: `response()->json(['data' => ['approved' => 1]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->weekly->approve()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($this->weekly->approve(new ApproveProjectTimesheetCommand(ApproveProjectTimesheetCommand::ProjectManager, [$entry->id], $this->me($request))) === 0)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/projects/timesheets/entries/{entryId}/pm-reject`

- **Route Name**: `projects.timesheets.entries.pm-reject`
- **Action**: `Modules\Projects\Http\Controllers\ProjectWeeklyTimesheetController@rejectEntry`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `entryId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Projects\Http\Requests\RejectionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['required', 'string', 'min:3', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Projects\Http\Resources\TimesheetPeriodResource`
  - `id`: `$period->id`
  - `employee_id`: `$period->employee_id`
  - `week_iso`: `$period->week_iso`
  - `start_date`: `$period->start_date->toDateString()`
  - `end_date`: `$period->end_date->toDateString()`
  - `status`: `$period->status`
  - `total_logged_hours`: `(string) $period->total_logged_hours`
  - `billable_hours`: `(string) $period->billable_hours`
  - `non_billable_hours`: `(string) $period->non_billable_hours`
  - `rejection_reason`: `$period->rejection_reason`
  - `line_manager_id`: `$period->line_manager_id`
  - `line_manager_approved_by`: `$period->line_manager_approved_by`
  - `line_manager_approved_at`: `$period->line_manager_approved_at?->toIso8601String()`
  - `attendance_hours`: `$period->attendance_hours === null ? null : (string) $period->attendance_hours`
  - `attendance_delta_hours`: `$period->attendance_delta_hours === null ? null : (string) $period->attendance_delta_hours`
  - `attendance_status`: `$period->attendance_status`
  - `discrepancy_note`: `$period->discrepancy_note`
  - `submitted_at`: `$period->submitted_at?->toIso8601String()`
  - `is_editable`: `$period->isEditable()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->weekly->reject()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/projects/timesheets/matrix`

- **Route Name**: `projects.timesheets.matrix.show`
- **Action**: `Modules\Projects\Http\Controllers\ProjectWeeklyTimesheetController@showMatrix`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Projects\Http\Requests\TimesheetWeekQueryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `week`: `['required', 'string', $this->isoWeekRule()]`
    - `employee_id`: `['nullable', 'uuid', $this->tenantMember()]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->matrix->handle(new GetWeeklyTimesheetMatrixQuery($employeeId, (string) $request->validated('week')))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->matrix->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/projects/timesheets/matrix`

- **Route Name**: `projects.timesheets.matrix.save`
- **Action**: `Modules\Projects\Http\Controllers\ProjectWeeklyTimesheetController@saveMatrix`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Projects\Http\Requests\SaveTimesheetMatrixRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `week_iso`: `['required', 'string', $this->isoWeekRule()]`
    - `rows`: `['present', 'array', 'max:200']`
    - `rows.*.project_id`: `['required', 'uuid', $this->tenantOwns('projects')]`
    - `rows.*.wbs_node_id`: `['nullable', 'uuid', $this->tenantOwns('project_wbs_nodes')]`
    - `rows.*.ticket_id`: `['nullable', 'uuid', $this->tenantOwns('esm_tickets')]`
    - `rows.*.activity_type_code`: `['required', 'string', 'max:40']`
    - `rows.*.is_billable`: `['required', 'boolean']`
    - `rows.*.cells`: `['present', 'array', 'max:7']`
    - `rows.*.cells.*.hours`: `['required', 'numeric', 'gte:0', 'max:24']`
    - `rows.*.cells.*.description`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['message' => 'Timesheet saved', 'data' => $this->matrix->handle(new GetWeeklyTimesheetMatrixQuery($me, $data['week_iso']))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->weekly->logBatch()`, `$this->matrix->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/projects/timesheets/matrix/copy-previous`

- **Route Name**: `projects.timesheets.matrix.copy-previous`
- **Action**: `Modules\Projects\Http\Controllers\ProjectWeeklyTimesheetController@copyPrevious`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Projects\Http\Requests\CopyPreviousWeekRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `week_iso`: `['required', 'string', $this->isoWeekRule()]`
    - `include_hours`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->matrix->handle(new GetWeeklyTimesheetMatrixQuery($me, $week))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->weekly->copyPreviousWeek()`, `$this->matrix->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/projects/timesheets/options`

- **Route Name**: `projects.timesheets.options`
- **Action**: `Modules\Projects\Http\Controllers\ProjectWeeklyTimesheetController@options`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $this->options->handle()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->options->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/projects/timesheets/periods/approve`

- **Route Name**: `projects.timesheets.periods.approve-bulk`
- **Action**: `Modules\Projects\Http\Controllers\ProjectWeeklyTimesheetController@approvePeriods`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Projects\Http\Requests\BulkApproveTimesheetRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `entry_ids`: `['required_without:period_ids', 'array', 'min:1', 'max:500']`
    - `entry_ids.*`: `['uuid', 'distinct']`
    - `period_ids`: `['required_without:entry_ids', 'array', 'min:1', 'max:200']`
    - `period_ids.*`: `['uuid', 'distinct']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => ['approved' => $approved]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->weekly->approve()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/projects/timesheets/periods/submit`

- **Route Name**: `projects.timesheets.periods.submit`
- **Action**: `Modules\Projects\Http\Controllers\ProjectWeeklyTimesheetController@submit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Projects\Http\Requests\SubmitWeeklyTimesheetRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `week_iso`: `['required', 'string', $this->isoWeekRule()]`
    - `acknowledge_discrepancy`: `['sometimes', 'boolean']`
    - `discrepancy_note`: `['nullable', 'string', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Projects\Http\Resources\TimesheetPeriodResource`
  - `id`: `$period->id`
  - `employee_id`: `$period->employee_id`
  - `week_iso`: `$period->week_iso`
  - `start_date`: `$period->start_date->toDateString()`
  - `end_date`: `$period->end_date->toDateString()`
  - `status`: `$period->status`
  - `total_logged_hours`: `(string) $period->total_logged_hours`
  - `billable_hours`: `(string) $period->billable_hours`
  - `non_billable_hours`: `(string) $period->non_billable_hours`
  - `rejection_reason`: `$period->rejection_reason`
  - `line_manager_id`: `$period->line_manager_id`
  - `line_manager_approved_by`: `$period->line_manager_approved_by`
  - `line_manager_approved_at`: `$period->line_manager_approved_at?->toIso8601String()`
  - `attendance_hours`: `$period->attendance_hours === null ? null : (string) $period->attendance_hours`
  - `attendance_delta_hours`: `$period->attendance_delta_hours === null ? null : (string) $period->attendance_delta_hours`
  - `attendance_status`: `$period->attendance_status`
  - `discrepancy_note`: `$period->discrepancy_note`
  - `submitted_at`: `$period->submitted_at?->toIso8601String()`
  - `is_editable`: `$period->isEditable()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->weekly->submit()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/projects/timesheets/periods/{periodId}/approve`

- **Route Name**: `projects.timesheets.periods.approve`
- **Action**: `Modules\Projects\Http\Controllers\ProjectWeeklyTimesheetController@approvePeriod`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `periodId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404, 409)
- **JsonResource**: `Modules\Projects\Http\Resources\TimesheetPeriodResource`
  - `id`: `$period->id`
  - `employee_id`: `$period->employee_id`
  - `week_iso`: `$period->week_iso`
  - `start_date`: `$period->start_date->toDateString()`
  - `end_date`: `$period->end_date->toDateString()`
  - `status`: `$period->status`
  - `total_logged_hours`: `(string) $period->total_logged_hours`
  - `billable_hours`: `(string) $period->billable_hours`
  - `non_billable_hours`: `(string) $period->non_billable_hours`
  - `rejection_reason`: `$period->rejection_reason`
  - `line_manager_id`: `$period->line_manager_id`
  - `line_manager_approved_by`: `$period->line_manager_approved_by`
  - `line_manager_approved_at`: `$period->line_manager_approved_at?->toIso8601String()`
  - `attendance_hours`: `$period->attendance_hours === null ? null : (string) $period->attendance_hours`
  - `attendance_delta_hours`: `$period->attendance_delta_hours === null ? null : (string) $period->attendance_delta_hours`
  - `attendance_status`: `$period->attendance_status`
  - `discrepancy_note`: `$period->discrepancy_note`
  - `submitted_at`: `$period->submitted_at?->toIso8601String()`
  - `is_editable`: `$period->isEditable()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->weekly->approve()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($this->weekly->approve(new ApproveProjectTimesheetCommand(ApproveProjectTimesheetCommand::LineManager, [$period->id], $this->me($request))) === 0)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/projects/timesheets/periods/{periodId}/lock`

- **Route Name**: `projects.timesheets.periods.lock`
- **Action**: `Modules\Projects\Http\Controllers\ProjectWeeklyTimesheetController@lockPeriod`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `periodId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Projects\Http\Resources\TimesheetPeriodResource`
  - `id`: `$period->id`
  - `employee_id`: `$period->employee_id`
  - `week_iso`: `$period->week_iso`
  - `start_date`: `$period->start_date->toDateString()`
  - `end_date`: `$period->end_date->toDateString()`
  - `status`: `$period->status`
  - `total_logged_hours`: `(string) $period->total_logged_hours`
  - `billable_hours`: `(string) $period->billable_hours`
  - `non_billable_hours`: `(string) $period->non_billable_hours`
  - `rejection_reason`: `$period->rejection_reason`
  - `line_manager_id`: `$period->line_manager_id`
  - `line_manager_approved_by`: `$period->line_manager_approved_by`
  - `line_manager_approved_at`: `$period->line_manager_approved_at?->toIso8601String()`
  - `attendance_hours`: `$period->attendance_hours === null ? null : (string) $period->attendance_hours`
  - `attendance_delta_hours`: `$period->attendance_delta_hours === null ? null : (string) $period->attendance_delta_hours`
  - `attendance_status`: `$period->attendance_status`
  - `discrepancy_note`: `$period->discrepancy_note`
  - `submitted_at`: `$period->submitted_at?->toIso8601String()`
  - `is_editable`: `$period->isEditable()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->weekly->lock()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/projects/timesheets/periods/{periodId}/reject`

- **Route Name**: `projects.timesheets.periods.reject`
- **Action**: `Modules\Projects\Http\Controllers\ProjectWeeklyTimesheetController@rejectPeriod`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `periodId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Projects\Http\Requests\RejectionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['required', 'string', 'min:3', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Projects\Http\Resources\TimesheetPeriodResource`
  - `id`: `$period->id`
  - `employee_id`: `$period->employee_id`
  - `week_iso`: `$period->week_iso`
  - `start_date`: `$period->start_date->toDateString()`
  - `end_date`: `$period->end_date->toDateString()`
  - `status`: `$period->status`
  - `total_logged_hours`: `(string) $period->total_logged_hours`
  - `billable_hours`: `(string) $period->billable_hours`
  - `non_billable_hours`: `(string) $period->non_billable_hours`
  - `rejection_reason`: `$period->rejection_reason`
  - `line_manager_id`: `$period->line_manager_id`
  - `line_manager_approved_by`: `$period->line_manager_approved_by`
  - `line_manager_approved_at`: `$period->line_manager_approved_at?->toIso8601String()`
  - `attendance_hours`: `$period->attendance_hours === null ? null : (string) $period->attendance_hours`
  - `attendance_delta_hours`: `$period->attendance_delta_hours === null ? null : (string) $period->attendance_delta_hours`
  - `attendance_status`: `$period->attendance_status`
  - `discrepancy_note`: `$period->discrepancy_note`
  - `submitted_at`: `$period->submitted_at?->toIso8601String()`
  - `is_editable`: `$period->isEditable()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->weekly->reject()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/projects/timesheets/reconciliation`

- **Route Name**: `projects.timesheets.reconciliation`
- **Action**: `Modules\Projects\Http\Controllers\ProjectWeeklyTimesheetController@reconciliation`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Projects\Http\Requests\ReconciliationQueryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `from`: `['required', 'date_format:Y-m-d']`
    - `to`: `['required', 'date_format:Y-m-d', 'after_or_equal:from', 'before_or_equal:' . date('Y-m-d', strtotime((string) $this->input('from', 'now') . ' +93 days'))]`
    - `employee_id`: `['nullable', 'uuid', $this->tenantMember()]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->reconciliation->handle(new ReconcileAttendanceVsTimesheetQuery($employeeId, (string) $request->validated('from'), (string) $request->validated('to')))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->reconciliation->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/projects/timesheets/timer`

- **Route Name**: `projects.timesheets.timer.show`
- **Action**: `Modules\Projects\Http\Controllers\ProjectTimerController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Projects\Http\Resources\ActiveProjectTimerResource`
  - `id`: `$timer->id`
  - `project_id`: `$timer->project_id`
  - `project_name`: `$timer->project?->name`
  - `project_number`: `$timer->project?->project_number`
  - `wbs_node_id`: `$timer->wbs_node_id`
  - `wbs_name`: `$timer->wbsNode?->title`
  - `ticket_id`: `$timer->ticket_id`
  - `activity_type_code`: `$timer->activity_type_code`
  - `is_billable`: `$timer->is_billable`
  - `description`: `$timer->description`
  - `started_at`: `$timer->started_at->toIso8601String()`
  - `accumulated_seconds`: `$timer->accumulated_seconds`
  - `is_paused`: `$timer->is_paused`
  - `elapsed_seconds`: `$timer->elapsedSeconds()`
  - `server_time`: `now()->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->timers->current()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/projects/timesheets/timer`

- **Route Name**: `projects.timesheets.timer.discard`
- **Action**: `Modules\Projects\Http\Controllers\ProjectTimerController@discard`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['message' => 'Timer discarded', 'data' => null])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->timers->discard()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/projects/timesheets/timer/pause`

- **Route Name**: `projects.timesheets.timer.pause`
- **Action**: `Modules\Projects\Http\Controllers\ProjectTimerController@pause`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Projects\Http\Resources\ActiveProjectTimerResource`
  - `id`: `$timer->id`
  - `project_id`: `$timer->project_id`
  - `project_name`: `$timer->project?->name`
  - `project_number`: `$timer->project?->project_number`
  - `wbs_node_id`: `$timer->wbs_node_id`
  - `wbs_name`: `$timer->wbsNode?->title`
  - `ticket_id`: `$timer->ticket_id`
  - `activity_type_code`: `$timer->activity_type_code`
  - `is_billable`: `$timer->is_billable`
  - `description`: `$timer->description`
  - `started_at`: `$timer->started_at->toIso8601String()`
  - `accumulated_seconds`: `$timer->accumulated_seconds`
  - `is_paused`: `$timer->is_paused`
  - `elapsed_seconds`: `$timer->elapsedSeconds()`
  - `server_time`: `now()->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->timers->pause()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/projects/timesheets/timer/resume`

- **Route Name**: `projects.timesheets.timer.resume`
- **Action**: `Modules\Projects\Http\Controllers\ProjectTimerController@resume`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Projects\Http\Resources\ActiveProjectTimerResource`
  - `id`: `$timer->id`
  - `project_id`: `$timer->project_id`
  - `project_name`: `$timer->project?->name`
  - `project_number`: `$timer->project?->project_number`
  - `wbs_node_id`: `$timer->wbs_node_id`
  - `wbs_name`: `$timer->wbsNode?->title`
  - `ticket_id`: `$timer->ticket_id`
  - `activity_type_code`: `$timer->activity_type_code`
  - `is_billable`: `$timer->is_billable`
  - `description`: `$timer->description`
  - `started_at`: `$timer->started_at->toIso8601String()`
  - `accumulated_seconds`: `$timer->accumulated_seconds`
  - `is_paused`: `$timer->is_paused`
  - `elapsed_seconds`: `$timer->elapsedSeconds()`
  - `server_time`: `now()->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->timers->resume()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/projects/timesheets/timer/start`

- **Route Name**: `projects.timesheets.timer.start`
- **Action**: `Modules\Projects\Http\Controllers\ProjectTimerController@start`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Projects\Http\Requests\StartProjectTimerRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `project_id`: `['required', 'uuid', $this->tenantOwns('projects')]`
    - `wbs_node_id`: `['nullable', 'uuid', $this->tenantOwns('project_wbs_nodes')]`
    - `ticket_id`: `['nullable', 'uuid', $this->tenantOwns('esm_tickets')]`
    - `activity_type_code`: `['required', 'string', 'max:40']`
    - `is_billable`: `['required', 'boolean']`
    - `description`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Projects\Http\Resources\ActiveProjectTimerResource`
  - `id`: `$timer->id`
  - `project_id`: `$timer->project_id`
  - `project_name`: `$timer->project?->name`
  - `project_number`: `$timer->project?->project_number`
  - `wbs_node_id`: `$timer->wbs_node_id`
  - `wbs_name`: `$timer->wbsNode?->title`
  - `ticket_id`: `$timer->ticket_id`
  - `activity_type_code`: `$timer->activity_type_code`
  - `is_billable`: `$timer->is_billable`
  - `description`: `$timer->description`
  - `started_at`: `$timer->started_at->toIso8601String()`
  - `accumulated_seconds`: `$timer->accumulated_seconds`
  - `is_paused`: `$timer->is_paused`
  - `elapsed_seconds`: `$timer->elapsedSeconds()`
  - `server_time`: `now()->toIso8601String()`
- **JsonResource**: `Modules\Projects\Http\Resources\ProjectTimesheetResource`
  - `id`: `$timesheet->id`
  - `project_id`: `$timesheet->project_id`
  - `project_task_id`: `$timesheet->project_task_id`
  - `user_id`: `$timesheet->user_id`
  - `role`: `$timesheet->role`
  - `work_date`: `$timesheet->work_date->toDateString()`
  - `hours_worked`: `(string) $timesheet->hours_worked`
  - `overtime_hours`: `(string) $timesheet->overtime_hours`
  - `is_billable`: `$timesheet->is_billable`
  - `cost_rate`: `(string) $timesheet->cost_rate`
  - `charge_rate`: `(string) $timesheet->charge_rate`
  - `total_cost`: `(string) $timesheet->total_cost`
  - `total_charge`: `(string) $timesheet->total_charge`
  - `status`: `$timesheet->status`
  - `submitted_at`: `$timesheet->submitted_at?->toIso8601String()`
  - `approved_by`: `$timesheet->approved_by`
  - `approved_at`: `$timesheet->approved_at?->toIso8601String()`
  - `rejection_reason`: `$timesheet->rejection_reason`
  - `invoice_id`: `$timesheet->invoice_id`
  - `is_locked`: `!$timesheet->isEditable()`
  - `work_summary`: `$timesheet->work_summary`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->timers->start()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/projects/timesheets/timer/stop`

- **Route Name**: `projects.timesheets.timer.stop`
- **Action**: `Modules\Projects\Http\Controllers\ProjectTimerController@stop`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Projects\Http\Requests\StopProjectTimerRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `description`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Projects\Http\Resources\ProjectTimesheetResource`
  - `id`: `$timesheet->id`
  - `project_id`: `$timesheet->project_id`
  - `project_task_id`: `$timesheet->project_task_id`
  - `user_id`: `$timesheet->user_id`
  - `role`: `$timesheet->role`
  - `work_date`: `$timesheet->work_date->toDateString()`
  - `hours_worked`: `(string) $timesheet->hours_worked`
  - `overtime_hours`: `(string) $timesheet->overtime_hours`
  - `is_billable`: `$timesheet->is_billable`
  - `cost_rate`: `(string) $timesheet->cost_rate`
  - `charge_rate`: `(string) $timesheet->charge_rate`
  - `total_cost`: `(string) $timesheet->total_cost`
  - `total_charge`: `(string) $timesheet->total_charge`
  - `status`: `$timesheet->status`
  - `submitted_at`: `$timesheet->submitted_at?->toIso8601String()`
  - `approved_by`: `$timesheet->approved_by`
  - `approved_at`: `$timesheet->approved_at?->toIso8601String()`
  - `rejection_reason`: `$timesheet->rejection_reason`
  - `invoice_id`: `$timesheet->invoice_id`
  - `is_locked`: `!$timesheet->isEditable()`
  - `work_summary`: `$timesheet->work_summary`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->timers->stop()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/projects/timesheets/unbilled`

- **Route Name**: `projects.timesheets.unbilled`
- **Action**: `Modules\Projects\Http\Controllers\ProjectWeeklyTimesheetController@unbilled`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Projects\Http\Requests\UnbilledHoursQueryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `project_id`: `['nullable', 'uuid', $this->tenantOwns('projects')]`
    - `up_to`: `['nullable', 'date_format:Y-m-d']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->unbilled->handle(new GetUnbilledProjectHoursQuery($filters['project_id'] ?? null, $filters['up_to'] ?? null))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->projects->isManager()`, `$this->unbilled->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/projects/timesheets/{timesheetId}`

- **Route Name**: `projects.timesheets.update`
- **Action**: `Modules\Projects\Http\Controllers\ProjectTimesheetController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `timesheetId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Projects\Http\Requests\StoreTimesheetRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `user_id`: `[$creating ? 'nullable' : 'prohibited', 'uuid', $this->tenantMember()]`
    - `work_date`: `[$creating ? 'required' : 'sometimes', 'date', 'before_or_equal:today']`
    - `hours_worked`: `[$creating ? 'required' : 'sometimes', 'numeric', 'gt:0', 'max:24']`
    - `overtime_hours`: `['sometimes', 'nullable', 'numeric', 'gte:0', 'max:24']`
    - `task_id`: `['sometimes', 'nullable', 'uuid', $this->tenantOwns('project_tasks')]`
    - `role`: `['sometimes', 'nullable', 'string', 'max:100']`
    - `is_billable`: `['sometimes', 'boolean']`
    - `custom_cost_rate`: `['sometimes', 'nullable', 'numeric', 'gte:0', 'max:99999']`
    - `custom_charge_rate`: `['sometimes', 'nullable', 'numeric', 'gte:0', 'max:99999']`
    - `work_summary`: `['sometimes', 'nullable', 'string', 'max:2000']`
    - `submit`: `[$creating ? 'sometimes' : 'prohibited', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Projects\Http\Resources\ProjectTimesheetResource`
  - `id`: `$timesheet->id`
  - `project_id`: `$timesheet->project_id`
  - `project_task_id`: `$timesheet->project_task_id`
  - `user_id`: `$timesheet->user_id`
  - `role`: `$timesheet->role`
  - `work_date`: `$timesheet->work_date->toDateString()`
  - `hours_worked`: `(string) $timesheet->hours_worked`
  - `overtime_hours`: `(string) $timesheet->overtime_hours`
  - `is_billable`: `$timesheet->is_billable`
  - `cost_rate`: `(string) $timesheet->cost_rate`
  - `charge_rate`: `(string) $timesheet->charge_rate`
  - `total_cost`: `(string) $timesheet->total_cost`
  - `total_charge`: `(string) $timesheet->total_charge`
  - `status`: `$timesheet->status`
  - `submitted_at`: `$timesheet->submitted_at?->toIso8601String()`
  - `approved_by`: `$timesheet->approved_by`
  - `approved_at`: `$timesheet->approved_at?->toIso8601String()`
  - `rejection_reason`: `$timesheet->rejection_reason`
  - `invoice_id`: `$timesheet->invoice_id`
  - `is_locked`: `!$timesheet->isEditable()`
  - `work_summary`: `$timesheet->work_summary`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', $timesheet->project`
- **Service / Action Calls**: `$this->timesheets->updateTimesheet()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (isset($data['custom_cost_rate']) || isset($data['custom_charge_rate']))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/projects/timesheets/{timesheetId}`

- **Route Name**: `projects.timesheets.destroy`
- **Action**: `Modules\Projects\Http\Controllers\ProjectTimesheetController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `timesheetId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['message' => 'Timesheet deleted'])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->timesheets->deleteTimesheet()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/projects/timesheets/{timesheetId}/approve`

- **Route Name**: `projects.timesheets.approve`
- **Action**: `Modules\Projects\Http\Controllers\ProjectTimesheetController@approve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `timesheetId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Projects\Http\Resources\ProjectTimesheetResource`
  - `id`: `$timesheet->id`
  - `project_id`: `$timesheet->project_id`
  - `project_task_id`: `$timesheet->project_task_id`
  - `user_id`: `$timesheet->user_id`
  - `role`: `$timesheet->role`
  - `work_date`: `$timesheet->work_date->toDateString()`
  - `hours_worked`: `(string) $timesheet->hours_worked`
  - `overtime_hours`: `(string) $timesheet->overtime_hours`
  - `is_billable`: `$timesheet->is_billable`
  - `cost_rate`: `(string) $timesheet->cost_rate`
  - `charge_rate`: `(string) $timesheet->charge_rate`
  - `total_cost`: `(string) $timesheet->total_cost`
  - `total_charge`: `(string) $timesheet->total_charge`
  - `status`: `$timesheet->status`
  - `submitted_at`: `$timesheet->submitted_at?->toIso8601String()`
  - `approved_by`: `$timesheet->approved_by`
  - `approved_at`: `$timesheet->approved_at?->toIso8601String()`
  - `rejection_reason`: `$timesheet->rejection_reason`
  - `invoice_id`: `$timesheet->invoice_id`
  - `is_locked`: `!$timesheet->isEditable()`
  - `work_summary`: `$timesheet->work_summary`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'approve', $timesheet`
- **Service / Action Calls**: `$this->timesheets->approveTimesheet()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/projects/timesheets/{timesheetId}/reject`

- **Route Name**: `projects.timesheets.reject`
- **Action**: `Modules\Projects\Http\Controllers\ProjectTimesheetController@reject`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `timesheetId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Projects\Http\Requests\RejectionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['required', 'string', 'min:3', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Projects\Http\Resources\ProjectTimesheetResource`
  - `id`: `$timesheet->id`
  - `project_id`: `$timesheet->project_id`
  - `project_task_id`: `$timesheet->project_task_id`
  - `user_id`: `$timesheet->user_id`
  - `role`: `$timesheet->role`
  - `work_date`: `$timesheet->work_date->toDateString()`
  - `hours_worked`: `(string) $timesheet->hours_worked`
  - `overtime_hours`: `(string) $timesheet->overtime_hours`
  - `is_billable`: `$timesheet->is_billable`
  - `cost_rate`: `(string) $timesheet->cost_rate`
  - `charge_rate`: `(string) $timesheet->charge_rate`
  - `total_cost`: `(string) $timesheet->total_cost`
  - `total_charge`: `(string) $timesheet->total_charge`
  - `status`: `$timesheet->status`
  - `submitted_at`: `$timesheet->submitted_at?->toIso8601String()`
  - `approved_by`: `$timesheet->approved_by`
  - `approved_at`: `$timesheet->approved_at?->toIso8601String()`
  - `rejection_reason`: `$timesheet->rejection_reason`
  - `invoice_id`: `$timesheet->invoice_id`
  - `is_locked`: `!$timesheet->isEditable()`
  - `work_summary`: `$timesheet->work_summary`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'reject', $timesheet`
- **Service / Action Calls**: `$this->timesheets->rejectTimesheet()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/projects/timesheets/{timesheetId}/submit`

- **Route Name**: `projects.timesheets.submit`
- **Action**: `Modules\Projects\Http\Controllers\ProjectTimesheetController@submit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `timesheetId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Projects\Http\Resources\ProjectTimesheetResource`
  - `id`: `$timesheet->id`
  - `project_id`: `$timesheet->project_id`
  - `project_task_id`: `$timesheet->project_task_id`
  - `user_id`: `$timesheet->user_id`
  - `role`: `$timesheet->role`
  - `work_date`: `$timesheet->work_date->toDateString()`
  - `hours_worked`: `(string) $timesheet->hours_worked`
  - `overtime_hours`: `(string) $timesheet->overtime_hours`
  - `is_billable`: `$timesheet->is_billable`
  - `cost_rate`: `(string) $timesheet->cost_rate`
  - `charge_rate`: `(string) $timesheet->charge_rate`
  - `total_cost`: `(string) $timesheet->total_cost`
  - `total_charge`: `(string) $timesheet->total_charge`
  - `status`: `$timesheet->status`
  - `submitted_at`: `$timesheet->submitted_at?->toIso8601String()`
  - `approved_by`: `$timesheet->approved_by`
  - `approved_at`: `$timesheet->approved_at?->toIso8601String()`
  - `rejection_reason`: `$timesheet->rejection_reason`
  - `invoice_id`: `$timesheet->invoice_id`
  - `is_locked`: `!$timesheet->isEditable()`
  - `work_summary`: `$timesheet->work_summary`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->timesheets->submitTimesheet()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/projects/wip-valuations`

- **Route Name**: `projects.wip-valuations.index`
- **Action**: `Modules\Projects\Http\Controllers\ProjectContractBillingController@wipIndex`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `period_end_date`
  - `project_id`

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

### `POST /api/v1/projects/wip-valuations`

- **Route Name**: `projects.wip-valuations.run`
- **Action**: `Modules\Projects\Http\Controllers\ProjectContractBillingController@wipRun`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `project_id`
  - `period_end_date`
  - `valuation_method`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Projects\Http\Requests\RunProjectWipRecognitionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `project_id`: `['nullable', 'uuid', $this->tenantOwns('projects')]`
    - `period_end_date`: `['required', 'date_format:Y-m-d']`
    - `valuation_method`: `['nullable', 'string', Rule::in(BillingStatuses::WipMethods)]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $this->wipResult($this->commands->runWipRecognition(new RunProjectWipRecognitionCommand($projectId, (string) $request->input('period_end_date'), $request->input('valuation_method'), $this->actor($request))))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', Project::class`; `'manage', Project::findOrFail($projectId`
- **Service / Action Calls**: `$this->commands->runWipRecognition()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($projectId !== null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/projects/{id}`

- **Route Name**: `projects.show`
- **Action**: `Modules\Projects\Http\Controllers\ProjectController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Projects\Http\Resources\ProjectResource`
  - `id`: `$project->id`
  - `project_number`: `$project->project_number`
  - `name`: `$project->name`
  - `description`: `$project->description`
  - `project_type`: `$project->project_type`
  - `status`: `$project->status`
  - `billing_method`: `$project->billing_method`
  - `revenue_recognition_method`: `$project->revenue_recognition_method`
  - `contact_id`: `$project->contact_id`
  - `portfolio_id`: `$project->portfolio_id`
  - `parent_project_id`: `$project->parent_project_id`
  - `project_manager_user_id`: `$project->project_manager_user_id`
  - `currency`: `$project->currency`
  - `contract_value`: `(string) $project->contract_value`
  - `progress_percentage`: `(string) $project->progress_percentage`
  - `health_status`: `$project->health_status`
  - `cup_code`: `$project->cup_code`
  - `cig_code`: `$project->cig_code`
  - `sdi_reference_block`: `$project->sdi_reference_block`
  - `sector_type`: `$project->sector_type`
  - `working_days_mask`: `$project->working_days_mask`
  - `non_working_dates`: `$project->non_working_dates ?? []`
  - `auto_schedule`: `(bool) $project->auto_schedule`
  - `target_margin_percent`: `$project->target_margin_percent === null ? null : (string) $project->target_margin_percent`
  - `planned_hours`: `(string) $project->planned_hours`
  - `actual_hours`: `(string) $project->actual_hours`
  - `planned_cost`: `(string) $project->planned_cost`
  - `actual_cost`: `(string) $project->actual_cost`
  - `planned_revenue`: `(string) $project->planned_revenue`
  - `planned_start_date`: `$project->planned_start_date?->toDateString()`
  - `planned_end_date`: `$project->planned_end_date?->toDateString()`
  - `baseline_start_date`: `$project->baseline_start_date?->toDateString()`
  - `baseline_end_date`: `$project->baseline_end_date?->toDateString()`
  - `actual_start_date`: `$project->actual_start_date?->toDateString()`
  - `actual_end_date`: `$project->actual_end_date?->toDateString()`
  - `closed_at`: `$project->closed_at?->toIso8601String()`
  - `phases`: `$this->whenLoaded('phases')`
  - `milestones`: `ProjectMilestoneResource::collection($this->whenLoaded('milestones'))`
  - `financial_summary`: `new ProjectFinancialSummaryResource($this->whenLoaded('financialSummary'))`
  - `created_at`: `$project->created_at?->toIso8601String()`
  - `updated_at`: `$project->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Projects\Http\Resources\ProjectMilestoneResource`**:
    - `id`: `$milestone->id`
    - `project_id`: `$milestone->project_id`
    - `project_phase_id`: `$milestone->project_phase_id`
    - `name`: `$milestone->name`
    - `milestone_date`: `$milestone->milestone_date->toDateString()`
    - `billing_percentage`: `(string) $milestone->billing_percentage`
    - `billing_amount`: `(string) $milestone->billing_amount`
    - `is_completed`: `$milestone->is_completed`
    - `completed_at`: `$milestone->completed_at?->toIso8601String()`
    - `is_billed`: `$milestone->is_billed`
    - `invoice_id`: `$milestone->invoice_id`
  - **Nested Resource `Modules\Projects\Http\Resources\ProjectFinancialSummaryResource`**:
    - `project_id`: `$summary->project_id`
    - `total_contract_revenue`: `(string) $summary->total_contract_revenue`
    - `total_invoiced_revenue`: `(string) $summary->total_invoiced_revenue`
    - `total_recognized_revenue`: `(string) $summary->total_recognized_revenue`
    - `actual_cost`: `['labour' => (string) $summary->actual_labour_cost, 'material' => (string) $summary->actual_material_cost, 'supplier' => (string) $summary->actual_supplier_cost, 'fleet' => (string) $summary->actual_fleet_cost, 'expense' => (string) $summary->actual_expense_cost, 'total' => (string) $summary->total_actual_cost]`
    - `committed_po_cost`: `(string) $summary->committed_po_cost`
    - `gross_profit_amount`: `(string) $summary->gross_profit_amount`
    - `gross_profit_percentage`: `(string) $summary->gross_profit_percentage`
    - `evm`: `['budget_at_completion' => (string) $summary->budget_at_completion_bac, 'planned_value' => (string) $summary->planned_value_pv, 'earned_value' => (string) $summary->earned_value_ev, 'cost_performance_index' => (string) $summary->cost_performance_index_cpi, 'schedule_performance_index' => (string) $summary->schedule_performance_index_spi, 'estimate_at_completion' => (string) $summary->estimate_at_completion_eac, 'estimate_to_complete' => (string) $summary->estimate_to_complete_etc, 'variance_at_completion' => (string) $summary->variance_at_completion_vac]`
    - `last_recalculated_at`: `$summary->last_recalculated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/projects/{id}`

- **Route Name**: `projects.update`
- **Action**: `Modules\Projects\Http\Controllers\ProjectController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Projects\Http\Requests\UpdateProjectRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `['sometimes', 'string', 'max:255']`
    - `description`: `['nullable', 'string', 'max:5000']`
    - `planned_start_date`: `['sometimes', 'date']`
    - `planned_end_date`: `['sometimes', 'date', 'after_or_equal:planned_start_date']`
    - `contract_value`: `['sometimes', 'numeric', 'gte:0', 'max:999999999999']`
    - `progress_percentage`: `['sometimes', 'numeric', 'between:0,100']`
    - `project_manager_user_id`: `['sometimes', 'uuid', $this->tenantMember()]`
    - `revenue_recognition_method`: `['sometimes', 'nullable', 'string', Rule::in(Project::RecognitionMethods)]`
    - `billing_method`: `['sometimes', 'string', Rule::in(StoreProjectRequest::BillingMethods)]`
    - `cup_code`: `['sometimes', 'nullable', 'string', 'regex:/^[A-Z0-9]{15}$/']`
    - `cig_code`: `['sometimes', 'nullable', 'string', 'regex:/^[A-Z0-9]{10}$/']`
    - `sdi_reference_block`: `['sometimes', 'nullable', 'string', Rule::in(['contract', 'convention'])]`
    - `sector_type`: `['sometimes', 'string', Rule::in(Project::SectorTypes)]`
    - `working_days_mask`: `['SOME', 'string', 'regex:/^[01]{7}$/', 'not_in:0000000']`
    - `non_working_dates`: `['SOME', 'nullable', 'array', 'max:400']`
    - `non_working_dates.*`: `['date_format:Y-m-d']`
    - `auto_schedule`: `['SOME', 'boolean']`
    - `target_margin_percent`: `['SOME', 'nullable', 'numeric', 'between:-100,100']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Projects\Http\Resources\ProjectResource`
  - `id`: `$project->id`
  - `project_number`: `$project->project_number`
  - `name`: `$project->name`
  - `description`: `$project->description`
  - `project_type`: `$project->project_type`
  - `status`: `$project->status`
  - `billing_method`: `$project->billing_method`
  - `revenue_recognition_method`: `$project->revenue_recognition_method`
  - `contact_id`: `$project->contact_id`
  - `portfolio_id`: `$project->portfolio_id`
  - `parent_project_id`: `$project->parent_project_id`
  - `project_manager_user_id`: `$project->project_manager_user_id`
  - `currency`: `$project->currency`
  - `contract_value`: `(string) $project->contract_value`
  - `progress_percentage`: `(string) $project->progress_percentage`
  - `health_status`: `$project->health_status`
  - `cup_code`: `$project->cup_code`
  - `cig_code`: `$project->cig_code`
  - `sdi_reference_block`: `$project->sdi_reference_block`
  - `sector_type`: `$project->sector_type`
  - `working_days_mask`: `$project->working_days_mask`
  - `non_working_dates`: `$project->non_working_dates ?? []`
  - `auto_schedule`: `(bool) $project->auto_schedule`
  - `target_margin_percent`: `$project->target_margin_percent === null ? null : (string) $project->target_margin_percent`
  - `planned_hours`: `(string) $project->planned_hours`
  - `actual_hours`: `(string) $project->actual_hours`
  - `planned_cost`: `(string) $project->planned_cost`
  - `actual_cost`: `(string) $project->actual_cost`
  - `planned_revenue`: `(string) $project->planned_revenue`
  - `planned_start_date`: `$project->planned_start_date?->toDateString()`
  - `planned_end_date`: `$project->planned_end_date?->toDateString()`
  - `baseline_start_date`: `$project->baseline_start_date?->toDateString()`
  - `baseline_end_date`: `$project->baseline_end_date?->toDateString()`
  - `actual_start_date`: `$project->actual_start_date?->toDateString()`
  - `actual_end_date`: `$project->actual_end_date?->toDateString()`
  - `closed_at`: `$project->closed_at?->toIso8601String()`
  - `phases`: `$this->whenLoaded('phases')`
  - `milestones`: `ProjectMilestoneResource::collection($this->whenLoaded('milestones'))`
  - `financial_summary`: `new ProjectFinancialSummaryResource($this->whenLoaded('financialSummary'))`
  - `created_at`: `$project->created_at?->toIso8601String()`
  - `updated_at`: `$project->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Projects\Http\Resources\ProjectMilestoneResource`**:
    - `id`: `$milestone->id`
    - `project_id`: `$milestone->project_id`
    - `project_phase_id`: `$milestone->project_phase_id`
    - `name`: `$milestone->name`
    - `milestone_date`: `$milestone->milestone_date->toDateString()`
    - `billing_percentage`: `(string) $milestone->billing_percentage`
    - `billing_amount`: `(string) $milestone->billing_amount`
    - `is_completed`: `$milestone->is_completed`
    - `completed_at`: `$milestone->completed_at?->toIso8601String()`
    - `is_billed`: `$milestone->is_billed`
    - `invoice_id`: `$milestone->invoice_id`
  - **Nested Resource `Modules\Projects\Http\Resources\ProjectFinancialSummaryResource`**:
    - `project_id`: `$summary->project_id`
    - `total_contract_revenue`: `(string) $summary->total_contract_revenue`
    - `total_invoiced_revenue`: `(string) $summary->total_invoiced_revenue`
    - `total_recognized_revenue`: `(string) $summary->total_recognized_revenue`
    - `actual_cost`: `['labour' => (string) $summary->actual_labour_cost, 'material' => (string) $summary->actual_material_cost, 'supplier' => (string) $summary->actual_supplier_cost, 'fleet' => (string) $summary->actual_fleet_cost, 'expense' => (string) $summary->actual_expense_cost, 'total' => (string) $summary->total_actual_cost]`
    - `committed_po_cost`: `(string) $summary->committed_po_cost`
    - `gross_profit_amount`: `(string) $summary->gross_profit_amount`
    - `gross_profit_percentage`: `(string) $summary->gross_profit_percentage`
    - `evm`: `['budget_at_completion' => (string) $summary->budget_at_completion_bac, 'planned_value' => (string) $summary->planned_value_pv, 'earned_value' => (string) $summary->earned_value_ev, 'cost_performance_index' => (string) $summary->cost_performance_index_cpi, 'schedule_performance_index' => (string) $summary->schedule_performance_index_spi, 'estimate_at_completion' => (string) $summary->estimate_at_completion_eac, 'estimate_to_complete' => (string) $summary->estimate_to_complete_etc, 'variance_at_completion' => (string) $summary->variance_at_completion_vac]`
    - `last_recalculated_at`: `$summary->last_recalculated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', $project`
- **Service / Action Calls**: `$this->lifecycle->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/projects/{id}`

- **Route Name**: `projects.destroy`
- **Action**: `Modules\Projects\Http\Controllers\ProjectController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['message' => 'Project deleted'])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $project`
- **Service / Action Calls**: `$this->lifecycle->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/projects/{id}/audit-trail`

- **Route Name**: `projects.audit-trail`
- **Action**: `Modules\Projects\Http\Controllers\ProjectController@auditTrail`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `event_type`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `event_type`: `['nullable', 'string', 'max:100', Rule::notIn([''])]`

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

### `GET|HEAD /api/v1/projects/{id}/baselines`

- **Route Name**: `projects.baselines.index`
- **Action**: `Modules\Projects\Http\Controllers\ProjectWbsBaselineController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Projects\Http\Resources\ProjectWbsBaselineResource`
  - `id`: `$baseline->id`
  - `project_id`: `$baseline->project_id`
  - `baseline_number`: `$baseline->baseline_number`
  - `name`: `$baseline->name`
  - `captured_at`: `$baseline->captured_at->toIso8601String()`
  - `captured_by`: `$baseline->captured_by`
  - `node_count`: `count($baseline->snapshot_json['nodes'] ?? [])`
  - `project`: `$baseline->snapshot_json['project'] ?? null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/projects/{id}/baselines`

- **Route Name**: `projects.baselines.store`
- **Action**: `Modules\Projects\Http\Controllers\ProjectWbsBaselineController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Projects\Http\Requests\StoreWbsBaselineRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `['nullable', 'string', 'max:150']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Projects\Http\Resources\ProjectWbsBaselineResource`
  - `id`: `$baseline->id`
  - `project_id`: `$baseline->project_id`
  - `baseline_number`: `$baseline->baseline_number`
  - `name`: `$baseline->name`
  - `captured_at`: `$baseline->captured_at->toIso8601String()`
  - `captured_by`: `$baseline->captured_by`
  - `node_count`: `count($baseline->snapshot_json['nodes'] ?? [])`
  - `project`: `$baseline->snapshot_json['project'] ?? null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', $project`
- **Service / Action Calls**: `$this->baselines->capture()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/projects/{id}/baselines/{baselineId}/variance`

- **Route Name**: `projects.baselines.variance`
- **Action**: `Modules\Projects\Http\Controllers\ProjectWbsBaselineController@variance`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `id`, `baselineId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->baselines->variance($project, $baseline)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->baselines->variance()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/projects/{id}/billing-contract`

- **Route Name**: `projects.billing-contract.show`
- **Action**: `Modules\Projects\Http\Controllers\ProjectContractBillingController@showContract`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Projects\Http\Resources\ProjectBillingContractResource`
  - `id`: `$m->id`
  - `project_id`: `$m->project_id`
  - `customer_id`: `$m->customer_id`
  - `billing_model`: `$m->billing_model`
  - `fiscal_jurisdiction`: `$m->fiscal_jurisdiction`
  - `currency_code`: `$m->currency_code`
  - `contract_total_value`: `(string) $m->contract_total_value`
  - `advance_payment_percent`: `(string) $m->advance_payment_percent`
  - `advance_payment_amount`: `(string) $m->advance_payment_amount`
  - `advance_recouped_amount`: `(string) $m->advance_recouped_amount`
  - `retention_guarantee_percent`: `(string) $m->retention_guarantee_percent`
  - `retention_release_rule`: `$m->retention_release_rule`
  - `retention_release_date`: `$m->retention_release_date?->toDateString()`
  - `cap_amount`: `$m->cap_amount === null ? null : (string) $m->cap_amount`
  - `markup_percent`: `(string) $m->markup_percent`
  - `rate_card_id`: `$m->rate_card_id`
  - `prepaid_hours_allowance`: `(string) $m->prepaid_hours_allowance`
  - `prepaid_amount_allowance`: `(string) $m->prepaid_amount_allowance`
  - `low_balance_alert_threshold_percent`: `(string) $m->low_balance_alert_threshold_percent`
  - `low_balance_alerted_at`: `$m->low_balance_alerted_at?->toIso8601String()`
  - `cig`: `$m->cig`
  - `cup`: `$m->cup`
  - `contract_reference`: `$m->contract_reference`
  - `contract_date`: `$m->contract_date?->toDateString()`
  - `billing_status`: `$m->billing_status`
  - `version`: `(int) $m->version`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->queries->findContract()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/projects/{id}/billing-contract`

- **Route Name**: `projects.billing-contract.upsert`
- **Action**: `Modules\Projects\Http\Controllers\ProjectContractBillingController@upsertContract`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `expected_version`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Projects\Http\Requests\UpsertBillingContractRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `billing_model`: `['required', 'string', Rule::in(array_map(static fn(BillingModel $model): string => $model->value, BillingModel::cases()))]`
    - `fiscal_jurisdiction`: `['nullable', 'string', Rule::in(['IT', 'CH'])]`
    - `currency_code`: `['nullable', 'string', 'size:3']`
    - `contract_total_value`: `['nullable', 'numeric', 'gte:0', 'max:999999999999']`
    - `advance_payment_percent`: `['nullable', 'numeric', 'between:0,100']`
    - `advance_payment_amount`: `['nullable', 'numeric', 'gte:0', 'max:999999999999']`
    - `retention_guarantee_percent`: `['nullable', 'numeric', 'between:0,100']`
    - `retention_release_rule`: `['nullable', 'string', Rule::in(BillingStatuses::RetentionReleaseRules)]`
    - `retention_release_date`: `['nullable', 'date_format:Y-m-d']`
    - `cap_amount`: `['nullable', 'numeric', 'gte:0', 'max:999999999999']`
    - `markup_percent`: `['nullable', 'numeric', 'between:0,1000']`
    - `rate_card_id`: `['nullable', 'uuid', $this->tenantOwns('project_rate_cards')]`
    - `prepaid_hours_allowance`: `['nullable', 'numeric', 'gte:0', 'max:99999999']`
    - `prepaid_amount_allowance`: `['nullable', 'numeric', 'gte:0', 'max:999999999999']`
    - `low_balance_alert_threshold_percent`: `['nullable', 'numeric', 'between:0,100']`
    - `cig`: `['nullable', 'string', 'size:10', 'alpha_num']`
    - `cup`: `['nullable', 'string', 'size:15', 'alpha_num']`
    - `contract_reference`: `['nullable', 'string', 'max:100']`
    - `contract_date`: `['nullable', 'date_format:Y-m-d']`
    - `expected_version`: `['nullable', 'integer', 'min:1']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Projects\Http\Resources\ProjectBillingContractResource`
  - `id`: `$m->id`
  - `project_id`: `$m->project_id`
  - `customer_id`: `$m->customer_id`
  - `billing_model`: `$m->billing_model`
  - `fiscal_jurisdiction`: `$m->fiscal_jurisdiction`
  - `currency_code`: `$m->currency_code`
  - `contract_total_value`: `(string) $m->contract_total_value`
  - `advance_payment_percent`: `(string) $m->advance_payment_percent`
  - `advance_payment_amount`: `(string) $m->advance_payment_amount`
  - `advance_recouped_amount`: `(string) $m->advance_recouped_amount`
  - `retention_guarantee_percent`: `(string) $m->retention_guarantee_percent`
  - `retention_release_rule`: `$m->retention_release_rule`
  - `retention_release_date`: `$m->retention_release_date?->toDateString()`
  - `cap_amount`: `$m->cap_amount === null ? null : (string) $m->cap_amount`
  - `markup_percent`: `(string) $m->markup_percent`
  - `rate_card_id`: `$m->rate_card_id`
  - `prepaid_hours_allowance`: `(string) $m->prepaid_hours_allowance`
  - `prepaid_amount_allowance`: `(string) $m->prepaid_amount_allowance`
  - `low_balance_alert_threshold_percent`: `(string) $m->low_balance_alert_threshold_percent`
  - `low_balance_alerted_at`: `$m->low_balance_alerted_at?->toIso8601String()`
  - `cig`: `$m->cig`
  - `cup`: `$m->cup`
  - `contract_reference`: `$m->contract_reference`
  - `contract_date`: `$m->contract_date?->toDateString()`
  - `billing_status`: `$m->billing_status`
  - `version`: `(int) $m->version`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', $project`
- **Service / Action Calls**: `$this->commands->upsertContract()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/projects/{id}/billing-contract/status`

- **Route Name**: `projects.billing-contract.status`
- **Action**: `Modules\Projects\Http\Controllers\ProjectContractBillingController@changeContractStatus`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `billing_status`
  - `expected_version`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Projects\Http\Requests\ChangeBillingContractStatusRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `billing_status`: `['required', 'string', Rule::in(BillingStatuses::ContractStatuses)]`
    - `expected_version`: `['nullable', 'integer', 'min:1']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Projects\Http\Resources\ProjectBillingContractResource`
  - `id`: `$m->id`
  - `project_id`: `$m->project_id`
  - `customer_id`: `$m->customer_id`
  - `billing_model`: `$m->billing_model`
  - `fiscal_jurisdiction`: `$m->fiscal_jurisdiction`
  - `currency_code`: `$m->currency_code`
  - `contract_total_value`: `(string) $m->contract_total_value`
  - `advance_payment_percent`: `(string) $m->advance_payment_percent`
  - `advance_payment_amount`: `(string) $m->advance_payment_amount`
  - `advance_recouped_amount`: `(string) $m->advance_recouped_amount`
  - `retention_guarantee_percent`: `(string) $m->retention_guarantee_percent`
  - `retention_release_rule`: `$m->retention_release_rule`
  - `retention_release_date`: `$m->retention_release_date?->toDateString()`
  - `cap_amount`: `$m->cap_amount === null ? null : (string) $m->cap_amount`
  - `markup_percent`: `(string) $m->markup_percent`
  - `rate_card_id`: `$m->rate_card_id`
  - `prepaid_hours_allowance`: `(string) $m->prepaid_hours_allowance`
  - `prepaid_amount_allowance`: `(string) $m->prepaid_amount_allowance`
  - `low_balance_alert_threshold_percent`: `(string) $m->low_balance_alert_threshold_percent`
  - `low_balance_alerted_at`: `$m->low_balance_alerted_at?->toIso8601String()`
  - `cig`: `$m->cig`
  - `cup`: `$m->cup`
  - `contract_reference`: `$m->contract_reference`
  - `contract_date`: `$m->contract_date?->toDateString()`
  - `billing_status`: `$m->billing_status`
  - `version`: `(int) $m->version`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', $project`
- **Service / Action Calls**: `$this->commands->transitionContract()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/projects/{id}/billing-events`

- **Route Name**: `projects.billing-events`
- **Action**: `Modules\Projects\Http\Controllers\ProjectBillingController@events`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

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

### `POST /api/v1/projects/{id}/billing/contract/milestones/{milestoneId}`

- **Route Name**: `projects.billing.contract.milestone`
- **Action**: `Modules\Projects\Http\Controllers\ProjectContractBillingController@milestone`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `id`, `milestoneId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Projects\Http\Requests\BillProjectRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `tax_rate`: `['required', 'numeric', 'between:0,100']`
    - `up_to_date`: `['nullable', 'date_format:Y-m-d']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Projects\Http\Resources\ProjectInvoiceDraftResource`
  - `id`: `$invoice->getKey()`
  - `invoice_number`: `$invoice->getAttribute('invoice_number')`
  - `status`: `$invoice->getAttribute('status')`
  - `project_id`: `$invoice->getAttribute('project_id')`
  - `contact_id`: `$invoice->getAttribute('contact_id')`
  - `total_net`: `(string) $invoice->getAttribute('total_net')`
  - `total_tax`: `(string) $invoice->getAttribute('total_tax')`
  - `total_gross`: `(string) $invoice->getAttribute('total_gross')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', $project`
- **Service / Action Calls**: `$this->commands->billMilestone()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/projects/{id}/billing/contract/time-and-materials`

- **Route Name**: `projects.billing.contract.time-and-materials.preview`
- **Action**: `Modules\Projects\Http\Controllers\ProjectContractBillingController@timeAndMaterialsPreview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Projects\Http\Requests\UpToDateRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `up_to_date`: `['nullable', 'date_format:Y-m-d']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $this->queries->unbilledTimeAndMaterials(new GetUnbilledTimeAndMaterialsQuery(Project::findOrFail($id)->id, $upTo))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->queries->unbilledTimeAndMaterials()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/projects/{id}/billing/contract/time-and-materials`

- **Route Name**: `projects.billing.contract.time-and-materials.draft`
- **Action**: `Modules\Projects\Http\Controllers\ProjectContractBillingController@timeAndMaterialsDraft`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Projects\Http\Requests\BillProjectRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `tax_rate`: `['required', 'numeric', 'between:0,100']`
    - `up_to_date`: `['nullable', 'date_format:Y-m-d']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Projects\Http\Resources\ProjectInvoiceDraftResource`
  - `id`: `$invoice->getKey()`
  - `invoice_number`: `$invoice->getAttribute('invoice_number')`
  - `status`: `$invoice->getAttribute('status')`
  - `project_id`: `$invoice->getAttribute('project_id')`
  - `contact_id`: `$invoice->getAttribute('contact_id')`
  - `total_net`: `(string) $invoice->getAttribute('total_net')`
  - `total_tax`: `(string) $invoice->getAttribute('total_tax')`
  - `total_gross`: `(string) $invoice->getAttribute('total_gross')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', $project`
- **Service / Action Calls**: `$this->commands->generateTimeAndMaterialsInvoiceDraft()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/projects/{id}/billing/milestones/{milestoneId}`

- **Route Name**: `projects.billing.milestone`
- **Action**: `Modules\Projects\Http\Controllers\ProjectBillingController@milestone`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `id`, `milestoneId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Projects\Http\Requests\BillProjectRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `tax_rate`: `['required', 'numeric', 'between:0,100']`
    - `up_to_date`: `['nullable', 'date_format:Y-m-d']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Projects\Http\Resources\ProjectInvoiceDraftResource`
  - `id`: `$invoice->getKey()`
  - `invoice_number`: `$invoice->getAttribute('invoice_number')`
  - `status`: `$invoice->getAttribute('status')`
  - `project_id`: `$invoice->getAttribute('project_id')`
  - `contact_id`: `$invoice->getAttribute('contact_id')`
  - `total_net`: `(string) $invoice->getAttribute('total_net')`
  - `total_tax`: `(string) $invoice->getAttribute('total_tax')`
  - `total_gross`: `(string) $invoice->getAttribute('total_gross')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', $project`
- **Service / Action Calls**: `$this->billing->billMilestone()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/projects/{id}/billing/time-and-materials`

- **Route Name**: `projects.billing.time-and-materials`
- **Action**: `Modules\Projects\Http\Controllers\ProjectBillingController@timeAndMaterials`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Projects\Http\Requests\BillProjectRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `tax_rate`: `['required', 'numeric', 'between:0,100']`
    - `up_to_date`: `['nullable', 'date_format:Y-m-d']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Projects\Http\Resources\ProjectInvoiceDraftResource`
  - `id`: `$invoice->getKey()`
  - `invoice_number`: `$invoice->getAttribute('invoice_number')`
  - `status`: `$invoice->getAttribute('status')`
  - `project_id`: `$invoice->getAttribute('project_id')`
  - `contact_id`: `$invoice->getAttribute('contact_id')`
  - `total_net`: `(string) $invoice->getAttribute('total_net')`
  - `total_tax`: `(string) $invoice->getAttribute('total_tax')`
  - `total_gross`: `(string) $invoice->getAttribute('total_gross')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', $project`
- **Service / Action Calls**: `$this->billing->billTimeAndMaterials()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/projects/{id}/billing/unbilled-summary`

- **Route Name**: `projects.billing.unbilled-summary`
- **Action**: `Modules\Projects\Http\Controllers\ProjectContractBillingController@unbilledSummary`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->queries->unbilledWipSummary(new GetProjectUnbilledWipSummaryQuery(Project::findOrFail($id)->id))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->queries->unbilledWipSummary()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/projects/{id}/budget`

- **Route Name**: `projects.budget.show`
- **Action**: `Modules\Projects\Http\Controllers\ProjectBudgetController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Projects\Http\Resources\ProjectBudgetResource`
  - `id`: `$budget->id`
  - `project_id`: `$budget->project_id`
  - `status`: `$budget->status`
  - `current_version_number`: `$budget->current_version_number`
  - `total_revenue_budget`: `(string) $budget->total_revenue_budget`
  - `total_cost_budget`: `(string) $budget->total_cost_budget`
  - `categories`: `collect(ProjectBudget::CategoryColumns)->map(static fn(string $column): string => (string) $budget->getAttribute($column))->all()`
  - `projected_margin_amount`: `(string) $budget->projected_margin_amount`
  - `projected_margin_percentage`: `(string) $budget->projected_margin_percentage`
  - `approved_by`: `$budget->approved_by`
  - `approved_at`: `$budget->approved_at?->toIso8601String()`
  - `lines`: `$this->whenLoaded('lines')`
  - `versions`: `$this->whenLoaded('versions', fn() => $budget->versions->map(static fn($version): array => ['version_number' => $version->version_number, 'revision_reason' => $version->revision_reason, 'total_cost_budget' => (string) $version->total_cost_budget, 'total_revenue_budget' => (string) $version->total_revenue_budget, 'is_baseline' => $version->is_baseline, 'approved_by' => $version->approved_by, 'created_at' => $version->created_at?->toIso8601String()])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->budgetService->categoryReport()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/projects/{id}/budget`

- **Route Name**: `projects.budget.store`
- **Action**: `Modules\Projects\Http\Controllers\ProjectBudgetController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Projects\Http\Requests\StoreProjectBudgetRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `total_revenue_budget`: `['required', 'numeric', 'gte:0', 'max:999999999999']`
    - `labour_budget`: `$amount`
    - `material_budget`: `$amount`
    - `supplier_budget`: `$amount`
    - `fleet_budget`: `$amount`
    - `expense_budget`: `$amount`
    - `contingency_budget`: `$amount`
    - `revision_reason`: `['nullable', 'string', 'max:1000']`
    - `lines`: `['nullable', 'array', 'max:500']`
    - `lines.*.cost_category`: `['required', 'string', 'in:labour,material,supplier,fleet,expense,contingency']`
    - `lines.*.description`: `['required', 'string', 'max:255']`
    - `lines.*.phase_id`: `['nullable', 'uuid', $this->tenantOwns('project_phases')]`
    - `lines.*.planned_quantity`: `['required', 'numeric', 'gt:0']`
    - `lines.*.planned_unit_cost`: `['required', 'numeric', 'gte:0']`
    - `lines.*.planned_total_cost`: `['nullable', 'numeric', 'gte:0']`
    - `lines.*.planned_revenue_amount`: `['nullable', 'numeric', 'gte:0']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Projects\Http\Resources\ProjectBudgetResource`
  - `id`: `$budget->id`
  - `project_id`: `$budget->project_id`
  - `status`: `$budget->status`
  - `current_version_number`: `$budget->current_version_number`
  - `total_revenue_budget`: `(string) $budget->total_revenue_budget`
  - `total_cost_budget`: `(string) $budget->total_cost_budget`
  - `categories`: `collect(ProjectBudget::CategoryColumns)->map(static fn(string $column): string => (string) $budget->getAttribute($column))->all()`
  - `projected_margin_amount`: `(string) $budget->projected_margin_amount`
  - `projected_margin_percentage`: `(string) $budget->projected_margin_percentage`
  - `approved_by`: `$budget->approved_by`
  - `approved_at`: `$budget->approved_at?->toIso8601String()`
  - `lines`: `$this->whenLoaded('lines')`
  - `versions`: `$this->whenLoaded('versions', fn() => $budget->versions->map(static fn($version): array => ['version_number' => $version->version_number, 'revision_reason' => $version->revision_reason, 'total_cost_budget' => (string) $version->total_cost_budget, 'total_revenue_budget' => (string) $version->total_revenue_budget, 'is_baseline' => $version->is_baseline, 'approved_by' => $version->approved_by, 'created_at' => $version->created_at?->toIso8601String()])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', $project`
- **Eager Loading (`with`/`load`)**: `'lines'`
- **Service / Action Calls**: `$this->budgetService->createOrUpdateBudget()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/projects/{id}/budget/approve`

- **Route Name**: `projects.budget.approve`
- **Action**: `Modules\Projects\Http\Controllers\ProjectBudgetController@approve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Projects\Http\Resources\ProjectBudgetResource`
  - `id`: `$budget->id`
  - `project_id`: `$budget->project_id`
  - `status`: `$budget->status`
  - `current_version_number`: `$budget->current_version_number`
  - `total_revenue_budget`: `(string) $budget->total_revenue_budget`
  - `total_cost_budget`: `(string) $budget->total_cost_budget`
  - `categories`: `collect(ProjectBudget::CategoryColumns)->map(static fn(string $column): string => (string) $budget->getAttribute($column))->all()`
  - `projected_margin_amount`: `(string) $budget->projected_margin_amount`
  - `projected_margin_percentage`: `(string) $budget->projected_margin_percentage`
  - `approved_by`: `$budget->approved_by`
  - `approved_at`: `$budget->approved_at?->toIso8601String()`
  - `lines`: `$this->whenLoaded('lines')`
  - `versions`: `$this->whenLoaded('versions', fn() => $budget->versions->map(static fn($version): array => ['version_number' => $version->version_number, 'revision_reason' => $version->revision_reason, 'total_cost_budget' => (string) $version->total_cost_budget, 'total_revenue_budget' => (string) $version->total_revenue_budget, 'is_baseline' => $version->is_baseline, 'approved_by' => $version->approved_by, 'created_at' => $version->created_at?->toIso8601String()])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'approve', $budget`
- **Service / Action Calls**: `$this->budgetService->approveBudget()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/projects/{id}/budget/baseline`

- **Route Name**: `projects.budget.baseline`
- **Action**: `Modules\Projects\Http\Controllers\ProjectBudgetController@baseline`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Projects\Http\Resources\ProjectBudgetResource`
  - `id`: `$budget->id`
  - `project_id`: `$budget->project_id`
  - `status`: `$budget->status`
  - `current_version_number`: `$budget->current_version_number`
  - `total_revenue_budget`: `(string) $budget->total_revenue_budget`
  - `total_cost_budget`: `(string) $budget->total_cost_budget`
  - `categories`: `collect(ProjectBudget::CategoryColumns)->map(static fn(string $column): string => (string) $budget->getAttribute($column))->all()`
  - `projected_margin_amount`: `(string) $budget->projected_margin_amount`
  - `projected_margin_percentage`: `(string) $budget->projected_margin_percentage`
  - `approved_by`: `$budget->approved_by`
  - `approved_at`: `$budget->approved_at?->toIso8601String()`
  - `lines`: `$this->whenLoaded('lines')`
  - `versions`: `$this->whenLoaded('versions', fn() => $budget->versions->map(static fn($version): array => ['version_number' => $version->version_number, 'revision_reason' => $version->revision_reason, 'total_cost_budget' => (string) $version->total_cost_budget, 'total_revenue_budget' => (string) $version->total_revenue_budget, 'is_baseline' => $version->is_baseline, 'approved_by' => $version->approved_by, 'created_at' => $version->created_at?->toIso8601String()])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'approve', $budget`
- **Eager Loading (`with`/`load`)**: `'versions'`
- **Service / Action Calls**: `$this->budgetService->baselineBudget()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/projects/{id}/budget/reject`

- **Route Name**: `projects.budget.reject`
- **Action**: `Modules\Projects\Http\Controllers\ProjectBudgetController@reject`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Projects\Http\Requests\RejectionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['required', 'string', 'min:3', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Projects\Http\Resources\ProjectBudgetResource`
  - `id`: `$budget->id`
  - `project_id`: `$budget->project_id`
  - `status`: `$budget->status`
  - `current_version_number`: `$budget->current_version_number`
  - `total_revenue_budget`: `(string) $budget->total_revenue_budget`
  - `total_cost_budget`: `(string) $budget->total_cost_budget`
  - `categories`: `collect(ProjectBudget::CategoryColumns)->map(static fn(string $column): string => (string) $budget->getAttribute($column))->all()`
  - `projected_margin_amount`: `(string) $budget->projected_margin_amount`
  - `projected_margin_percentage`: `(string) $budget->projected_margin_percentage`
  - `approved_by`: `$budget->approved_by`
  - `approved_at`: `$budget->approved_at?->toIso8601String()`
  - `lines`: `$this->whenLoaded('lines')`
  - `versions`: `$this->whenLoaded('versions', fn() => $budget->versions->map(static fn($version): array => ['version_number' => $version->version_number, 'revision_reason' => $version->revision_reason, 'total_cost_budget' => (string) $version->total_cost_budget, 'total_revenue_budget' => (string) $version->total_revenue_budget, 'is_baseline' => $version->is_baseline, 'approved_by' => $version->approved_by, 'created_at' => $version->created_at?->toIso8601String()])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'approve', $budget`
- **Service / Action Calls**: `$this->budgetService->rejectBudget()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/projects/{id}/change-orders`

- **Route Name**: `projects.change-orders.index`
- **Action**: `Modules\Projects\Http\Controllers\ProjectChangeOrderController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `status`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'lines'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/projects/{id}/change-orders`

- **Route Name**: `projects.change-orders.store`
- **Action**: `Modules\Projects\Http\Controllers\ProjectChangeOrderController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Projects\Http\Requests\StoreChangeOrderRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `order_number`: `['required', 'string', 'max:100']`
    - `title`: `['required', 'string', 'max:255']`
    - `scope_description`: `['required', 'string', 'max:5000']`
    - `cost_impact_amount`: `['required', 'numeric', 'between:-999999999999,999999999999']`
    - `revenue_impact_amount`: `['nullable', 'numeric', 'between:-999999999999,999999999999']`
    - `schedule_impact_days`: `['nullable', 'integer', 'between:-3650,3650']`
    - `lines`: `['nullable', 'array', 'max:200']`
    - `lines.*.cost_category`: `['required', 'string', 'in:labour,material,supplier,fleet,expense,equipment,contingency']`
    - `lines.*.description`: `['required', 'string', 'max:255']`
    - `lines.*.quantity_delta`: `['required', 'numeric']`
    - `lines.*.unit_cost_delta`: `['required', 'numeric']`
    - `lines.*.total_cost_delta`: `['required', 'numeric']`
    - `lines.*.revenue_delta`: `['nullable', 'numeric']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Projects\Http\Resources\ProjectChangeOrderResource`
  - `id`: `$order->id`
  - `project_id`: `$order->project_id`
  - `order_number`: `$order->order_number`
  - `title`: `$order->title`
  - `scope_description`: `$order->scope_description`
  - `cost_impact_amount`: `(string) $order->cost_impact_amount`
  - `revenue_impact_amount`: `(string) $order->revenue_impact_amount`
  - `schedule_impact_days`: `$order->schedule_impact_days`
  - `status`: `$order->status`
  - `approved_at`: `$order->approved_by_client_at?->toIso8601String()`
  - `rejection_reason`: `$order->rejection_reason`
  - `lines`: `$this->whenLoaded('lines')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', $project`
- **Service / Action Calls**: `$this->changeOrderService->createChangeOrder()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/projects/{id}/close`

- **Route Name**: `projects.close`
- **Action**: `Modules\Projects\Http\Controllers\ProjectController@close`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Projects\Http\Requests\ReasonRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['nullable', 'string', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Projects\Http\Resources\ProjectResource`
  - `id`: `$project->id`
  - `project_number`: `$project->project_number`
  - `name`: `$project->name`
  - `description`: `$project->description`
  - `project_type`: `$project->project_type`
  - `status`: `$project->status`
  - `billing_method`: `$project->billing_method`
  - `revenue_recognition_method`: `$project->revenue_recognition_method`
  - `contact_id`: `$project->contact_id`
  - `portfolio_id`: `$project->portfolio_id`
  - `parent_project_id`: `$project->parent_project_id`
  - `project_manager_user_id`: `$project->project_manager_user_id`
  - `currency`: `$project->currency`
  - `contract_value`: `(string) $project->contract_value`
  - `progress_percentage`: `(string) $project->progress_percentage`
  - `health_status`: `$project->health_status`
  - `cup_code`: `$project->cup_code`
  - `cig_code`: `$project->cig_code`
  - `sdi_reference_block`: `$project->sdi_reference_block`
  - `sector_type`: `$project->sector_type`
  - `working_days_mask`: `$project->working_days_mask`
  - `non_working_dates`: `$project->non_working_dates ?? []`
  - `auto_schedule`: `(bool) $project->auto_schedule`
  - `target_margin_percent`: `$project->target_margin_percent === null ? null : (string) $project->target_margin_percent`
  - `planned_hours`: `(string) $project->planned_hours`
  - `actual_hours`: `(string) $project->actual_hours`
  - `planned_cost`: `(string) $project->planned_cost`
  - `actual_cost`: `(string) $project->actual_cost`
  - `planned_revenue`: `(string) $project->planned_revenue`
  - `planned_start_date`: `$project->planned_start_date?->toDateString()`
  - `planned_end_date`: `$project->planned_end_date?->toDateString()`
  - `baseline_start_date`: `$project->baseline_start_date?->toDateString()`
  - `baseline_end_date`: `$project->baseline_end_date?->toDateString()`
  - `actual_start_date`: `$project->actual_start_date?->toDateString()`
  - `actual_end_date`: `$project->actual_end_date?->toDateString()`
  - `closed_at`: `$project->closed_at?->toIso8601String()`
  - `phases`: `$this->whenLoaded('phases')`
  - `milestones`: `ProjectMilestoneResource::collection($this->whenLoaded('milestones'))`
  - `financial_summary`: `new ProjectFinancialSummaryResource($this->whenLoaded('financialSummary'))`
  - `created_at`: `$project->created_at?->toIso8601String()`
  - `updated_at`: `$project->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Projects\Http\Resources\ProjectMilestoneResource`**:
    - `id`: `$milestone->id`
    - `project_id`: `$milestone->project_id`
    - `project_phase_id`: `$milestone->project_phase_id`
    - `name`: `$milestone->name`
    - `milestone_date`: `$milestone->milestone_date->toDateString()`
    - `billing_percentage`: `(string) $milestone->billing_percentage`
    - `billing_amount`: `(string) $milestone->billing_amount`
    - `is_completed`: `$milestone->is_completed`
    - `completed_at`: `$milestone->completed_at?->toIso8601String()`
    - `is_billed`: `$milestone->is_billed`
    - `invoice_id`: `$milestone->invoice_id`
  - **Nested Resource `Modules\Projects\Http\Resources\ProjectFinancialSummaryResource`**:
    - `project_id`: `$summary->project_id`
    - `total_contract_revenue`: `(string) $summary->total_contract_revenue`
    - `total_invoiced_revenue`: `(string) $summary->total_invoiced_revenue`
    - `total_recognized_revenue`: `(string) $summary->total_recognized_revenue`
    - `actual_cost`: `['labour' => (string) $summary->actual_labour_cost, 'material' => (string) $summary->actual_material_cost, 'supplier' => (string) $summary->actual_supplier_cost, 'fleet' => (string) $summary->actual_fleet_cost, 'expense' => (string) $summary->actual_expense_cost, 'total' => (string) $summary->total_actual_cost]`
    - `committed_po_cost`: `(string) $summary->committed_po_cost`
    - `gross_profit_amount`: `(string) $summary->gross_profit_amount`
    - `gross_profit_percentage`: `(string) $summary->gross_profit_percentage`
    - `evm`: `['budget_at_completion' => (string) $summary->budget_at_completion_bac, 'planned_value' => (string) $summary->planned_value_pv, 'earned_value' => (string) $summary->earned_value_ev, 'cost_performance_index' => (string) $summary->cost_performance_index_cpi, 'schedule_performance_index' => (string) $summary->schedule_performance_index_spi, 'estimate_at_completion' => (string) $summary->estimate_at_completion_eac, 'estimate_to_complete' => (string) $summary->estimate_to_complete_etc, 'variance_at_completion' => (string) $summary->variance_at_completion_vac]`
    - `last_recalculated_at`: `$summary->last_recalculated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', $project`
- **Service / Action Calls**: `$this->closing->close()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/projects/{id}/closure-checks`

- **Route Name**: `projects.closure-checks`
- **Action**: `Modules\Projects\Http\Controllers\ProjectController@closureChecks`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->closing->checks(Project::findOrFail($id))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->closing->checks()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/projects/{id}/complete`

- **Route Name**: `projects.complete`
- **Action**: `Modules\Projects\Http\Controllers\ProjectController@complete`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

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

### `GET|HEAD /api/v1/projects/{id}/control-tower`

- **Route Name**: `projects.control-tower`
- **Action**: `Modules\Projects\Http\Controllers\ProjectControlTowerController@controlTower`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['success' => true, 'message' => 'Project Control Tower loaded', 'data' => $query->execute($tenantId, $projectId)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $this->project($projectId`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/projects/{id}/costs`

- **Route Name**: `projects.costs.index`
- **Action**: `Modules\Projects\Http\Controllers\ProjectCostEntryController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `cost_category`
  - `task_id`
  - `approval_status`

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

### `POST /api/v1/projects/{id}/costs`

- **Route Name**: `projects.costs.store`
- **Action**: `Modules\Projects\Http\Controllers\ProjectCostEntryController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Projects\Http\Requests\StoreProjectCostEntryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `cost_category`: `['required', 'string', Rule::in(ProjectCostEntry::Categories)]`
    - `cost_source_type`: `['required', 'string', 'max:100', Rule::notIn(['Timesheet', 'project_expense'])]`
    - `cost_source_id`: `['required', 'uuid']`
    - `description`: `['nullable', 'string', 'max:255']`
    - `quantity`: `['required', 'numeric', 'gt:0', 'max:99999999']`
    - `unit_cost`: `['required', 'numeric', 'gte:0', 'max:9999999999']`
    - `total_cost`: `['nullable', 'numeric', 'gte:0', 'max:999999999999']`
    - `incurred_date`: `['required', 'date']`
    - `phase_id`: `['nullable', 'uuid', $this->tenantOwns('project_phases')]`
    - `task_id`: `['nullable', 'uuid', $this->tenantOwns('project_tasks')]`
    - `uom`: `['nullable', 'string', 'max:20']`
    - `is_billable`: `['nullable', 'boolean']`
    - `allocations`: `['nullable', 'array', 'max:50']`
    - `allocations.*.task_id`: `['required', 'uuid', $this->tenantOwns('project_tasks')]`
    - `allocations.*.percentage`: `['required', 'numeric', 'gt:0', 'lte:100']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Projects\Http\Resources\ProjectCostEntryResource`
  - `id`: `$entry->id`
  - `project_id`: `$entry->project_id`
  - `project_phase_id`: `$entry->project_phase_id`
  - `project_task_id`: `$entry->project_task_id`
  - `cost_source_type`: `$entry->cost_source_type`
  - `cost_source_id`: `$entry->cost_source_id`
  - `cost_category`: `$entry->cost_category`
  - `description`: `$entry->description`
  - `quantity`: `(string) $entry->quantity`
  - `uom`: `$entry->uom`
  - `unit_cost`: `(string) $entry->unit_cost`
  - `total_cost`: `(string) $entry->total_cost`
  - `is_billable`: `$entry->is_billable`
  - `invoice_id`: `$entry->invoice_id`
  - `incurred_date`: `$entry->incurred_date->toDateString()`
  - `approval_status`: `$entry->approval_status`
  - `rejection_reason`: `$entry->rejection_reason`
  - `allocations`: `$this->whenLoaded('allocations')`
  - `created_at`: `$entry->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', $project`
- **Eager Loading (`with`/`load`)**: `'allocations'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/projects/{id}/cpm/recalculate`

- **Route Name**: `projects.cpm.recalculate`
- **Action**: `Modules\Projects\Http\Controllers\ProjectWbsController@recalculate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['message' => 'Schedule recalculated', 'data' => $this->schedule->recalculate($project)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $project`
- **Service / Action Calls**: `$this->wbs->reindex()`, `$this->schedule->recalculate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/projects/{id}/critical-path`

- **Route Name**: `projects.critical-path`
- **Action**: `Modules\Projects\Http\Controllers\ProjectController@criticalPath`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->schedule->criticalPath(Project::findOrFail($id))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->schedule->criticalPath()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/projects/{id}/dependencies`

- **Route Name**: `projects.dependencies.store`
- **Action**: `Modules\Projects\Http\Controllers\ProjectWbsDependencyController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Projects\Http\Requests\StoreWbsDependencyRequest`
  - `authorize()`: `return true;`
  - `prepareForValidation()`: `if (is_string($this->input('dependency_type'))) {
    $this->merge(['dependency_type' => strtoupper($this->input('dependency_type'))]);
}`
  - **Regole**:
    - `predecessor_node_id`: `['required', 'uuid', $this->tenantOwns('project_wbs_nodes')]`
    - `successor_node_id`: `['required', 'uuid', 'different:predecessor_node_id', $this->tenantOwns('project_wbs_nodes')]`
    - `dependency_type`: `['nullable', 'string', Rule::enum(DependencyType::class)]`
    - `lag_days`: `['nullable', 'integer', 'between:-3650,3650']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Projects\Http\Resources\ProjectWbsDependencyResource`
  - `id`: `$dependency->id`
  - `project_id`: `$dependency->project_id`
  - `predecessor_node_id`: `$dependency->predecessor_node_id`
  - `successor_node_id`: `$dependency->successor_node_id`
  - `dependency_type`: `$dependency->dependency_type`
  - `lag_days`: `$dependency->lag_days`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', $project`
- **Service / Action Calls**: `$this->wbs->createDependency()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/projects/{id}/dependencies/{depId}`

- **Route Name**: `projects.dependencies.update`
- **Action**: `Modules\Projects\Http\Controllers\ProjectWbsDependencyController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `id`, `depId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Projects\Http\Requests\UpdateWbsDependencyRequest`
  - `authorize()`: `return true;`
  - `prepareForValidation()`: `if (is_string($this->input('dependency_type'))) {
    $this->merge(['dependency_type' => strtoupper($this->input('dependency_type'))]);
}`
  - **Regole**:
    - `dependency_type`: `['sometimes', 'string', Rule::enum(DependencyType::class)]`
    - `lag_days`: `['sometimes', 'integer', 'between:-3650,3650']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Projects\Http\Resources\ProjectWbsDependencyResource`
  - `id`: `$dependency->id`
  - `project_id`: `$dependency->project_id`
  - `predecessor_node_id`: `$dependency->predecessor_node_id`
  - `successor_node_id`: `$dependency->successor_node_id`
  - `dependency_type`: `$dependency->dependency_type`
  - `lag_days`: `$dependency->lag_days`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', $project`
- **Service / Action Calls**: `$this->wbs->updateDependency()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/projects/{id}/dependencies/{depId}`

- **Route Name**: `projects.dependencies.destroy`
- **Action**: `Modules\Projects\Http\Controllers\ProjectWbsDependencyController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `id`, `depId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['message' => 'Dependency deleted'])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', $project`
- **Service / Action Calls**: `$this->wbs->deleteDependency()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/projects/{id}/derogations/{derogationId}/approve`

- **Route Name**: `projects.derogations.approve`
- **Action**: `Modules\Projects\Http\Controllers\ProjectControlTowerController@approveDerogation`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `id`, `derogationId`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `decision_notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['success' => true, 'message' => 'Extra-budget derogation approved', 'data' => $derogation->fresh()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', $this->project($projectId`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/projects/{id}/derogations/{derogationId}/convert-change-order`

- **Route Name**: `projects.derogations.convert-change-order`
- **Action**: `Modules\Projects\Http\Controllers\ProjectControlTowerController@convertDerogationToChangeOrder`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `id`, `derogationId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['success' => true, 'message' => 'Derogation converted to Change Order', 'data' => $derogation])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: Sì (`DB::transaction`)
- **Policy / Authorize**: `'manage', $this->project($projectId`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($latestBudget !== null)`
  - Branch: `if ($line !== null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/projects/{id}/evm-snapshots`

- **Route Name**: `projects.evm-snapshots`
- **Action**: `Modules\Projects\Http\Controllers\ProjectController@evmSnapshots`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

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

### `POST /api/v1/projects/{id}/evm/compute`

- **Route Name**: `projects.evm.compute`
- **Action**: `Modules\Projects\Http\Controllers\ProjectEvmController@compute`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `as_of`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Projects\Http\Requests\ComputeProjectEvmSnapshotRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `as_of`: `['nullable', 'date', 'before_or_equal:today']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Projects\Http\Resources\ProjectFinancialSnapshotResource`
  - `id`: `$snapshot->id`
  - `project_id`: `$snapshot->project_id`
  - `wbs_node_id`: `$snapshot->wbs_node_id`
  - `snapshot_date`: `$snapshot->snapshot_date->toDateString()`
  - `currency_code`: `$snapshot->currency_code`
  - `budget_at_completion_bac`: `(string) $snapshot->budget_at_completion_bac`
  - `planned_value_pv`: `(string) $snapshot->planned_value_pv`
  - `earned_value_ev`: `(string) $snapshot->earned_value_ev`
  - `actual_cost_ac`: `(string) $snapshot->actual_cost_ac`
  - `committed_cost`: `(string) $snapshot->committed_cost`
  - `cost_variance_cv`: `(string) $snapshot->cost_variance_cv`
  - `schedule_variance_sv`: `(string) $snapshot->schedule_variance_sv`
  - `cost_performance_index_cpi`: `$cpi`
  - `schedule_performance_index_spi`: `$spi`
  - `cpi_light`: `EvmCalculator::trafficLight($cpi)`
  - `spi_light`: `EvmCalculator::trafficLight($spi)`
  - `estimate_at_completion_eac`: `(string) $snapshot->estimate_at_completion_eac`
  - `estimate_to_complete_etc`: `(string) $snapshot->estimate_to_complete_etc`
  - `variance_at_completion_vac`: `(string) $snapshot->variance_at_completion_vac`
  - `budget_absorption_percent`: `$snapshot->budget_absorption_percent === null ? null : (string) $snapshot->budget_absorption_percent`
  - `recognized_revenue`: `(string) $snapshot->recognized_revenue`
  - `gross_margin_amount`: `(string) $snapshot->gross_margin_amount`
  - `gross_margin_percent`: `$snapshot->gross_margin_percent === null ? null : (string) $snapshot->gross_margin_percent`
  - `manual_etc_override`: `$snapshot->manual_etc_override === null ? null : (string) $snapshot->manual_etc_override`
  - `snapshot_trigger`: `$snapshot->snapshot_trigger`
  - `calculation_version`: `$snapshot->calculation_version`
  - `reconciliation`: `$snapshot->reconciliation`
  - `created_at`: `$snapshot->created_at?->toIso8601String()`
  - `updated_at`: `$snapshot->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', $project`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/projects/{id}/evm/etc`

- **Route Name**: `projects.evm.etc`
- **Action**: `Modules\Projects\Http\Controllers\ProjectEvmController@setManualEtc`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `estimate_to_complete`
  - `wbs_node_id`
  - `reason`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Projects\Http\Requests\SetManualEtcRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `wbs_node_id`: `['nullable', 'uuid', $this->tenantOwns('project_tasks')]`
    - `estimate_to_complete`: `['present', 'nullable', 'numeric', 'gte:0', 'max:999999999999']`
    - `reason`: `['nullable', 'string', 'max:500']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Projects\Http\Resources\ProjectFinancialSnapshotResource`
  - `id`: `$snapshot->id`
  - `project_id`: `$snapshot->project_id`
  - `wbs_node_id`: `$snapshot->wbs_node_id`
  - `snapshot_date`: `$snapshot->snapshot_date->toDateString()`
  - `currency_code`: `$snapshot->currency_code`
  - `budget_at_completion_bac`: `(string) $snapshot->budget_at_completion_bac`
  - `planned_value_pv`: `(string) $snapshot->planned_value_pv`
  - `earned_value_ev`: `(string) $snapshot->earned_value_ev`
  - `actual_cost_ac`: `(string) $snapshot->actual_cost_ac`
  - `committed_cost`: `(string) $snapshot->committed_cost`
  - `cost_variance_cv`: `(string) $snapshot->cost_variance_cv`
  - `schedule_variance_sv`: `(string) $snapshot->schedule_variance_sv`
  - `cost_performance_index_cpi`: `$cpi`
  - `schedule_performance_index_spi`: `$spi`
  - `cpi_light`: `EvmCalculator::trafficLight($cpi)`
  - `spi_light`: `EvmCalculator::trafficLight($spi)`
  - `estimate_at_completion_eac`: `(string) $snapshot->estimate_at_completion_eac`
  - `estimate_to_complete_etc`: `(string) $snapshot->estimate_to_complete_etc`
  - `variance_at_completion_vac`: `(string) $snapshot->variance_at_completion_vac`
  - `budget_absorption_percent`: `$snapshot->budget_absorption_percent === null ? null : (string) $snapshot->budget_absorption_percent`
  - `recognized_revenue`: `(string) $snapshot->recognized_revenue`
  - `gross_margin_amount`: `(string) $snapshot->gross_margin_amount`
  - `gross_margin_percent`: `$snapshot->gross_margin_percent === null ? null : (string) $snapshot->gross_margin_percent`
  - `manual_etc_override`: `$snapshot->manual_etc_override === null ? null : (string) $snapshot->manual_etc_override`
  - `snapshot_trigger`: `$snapshot->snapshot_trigger`
  - `calculation_version`: `$snapshot->calculation_version`
  - `reconciliation`: `$snapshot->reconciliation`
  - `created_at`: `$snapshot->created_at?->toIso8601String()`
  - `updated_at`: `$snapshot->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', $project`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/projects/{id}/evm/ledger`

- **Route Name**: `projects.evm.ledger`
- **Action**: `Modules\Projects\Http\Controllers\ProjectEvmController@ledger`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Paginazione**: `page`, `per_page` (default 25, max 200).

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

### `GET|HEAD /api/v1/projects/{id}/evm/s-curve`

- **Route Name**: `projects.evm.s-curve`
- **Action**: `Modules\Projects\Http\Controllers\ProjectControlTowerController@sCurve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['success' => true, 'message' => 'Earned Value S-Curve loaded', 'data' => $query->execute($tenantId, $projectId)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $this->project($projectId`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/projects/{id}/evm/snapshots`

- **Route Name**: `projects.evm.snapshots`
- **Action**: `Modules\Projects\Http\Controllers\ProjectEvmController@snapshots`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Paginazione**: `page`, `per_page` (default 25, max 200).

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

### `GET|HEAD /api/v1/projects/{id}/evm/waterfall`

- **Route Name**: `projects.evm.waterfall`
- **Action**: `Modules\Projects\Http\Controllers\ProjectEvmController@waterfall`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $queries->waterfall(new GetProjectProfitabilityWaterfallQuery(Project::findOrFail($id)->id))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/projects/{id}/evm/wbs-breakdown`

- **Route Name**: `projects.evm.wbs-breakdown`
- **Action**: `Modules\Projects\Http\Controllers\ProjectEvmController@wbsBreakdown`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $queries->wbsBreakdown(new GetWbsCostBreakdownQuery(Project::findOrFail($id)->id))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/projects/{id}/evm/wip-valuation`

- **Route Name**: `projects.evm.wip-valuation`
- **Action**: `Modules\Projects\Http\Controllers\ProjectControlTowerController@runWipValuation`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `country_code`: `['required', 'string', 'in:CH,IT']`
  - `as_of_date`: `['required', 'date']`
  - `pv_bcws`: `['required', 'numeric', 'min:0']`
  - `ev_bcwp`: `['required', 'numeric', 'min:0']`
  - `billed_to_date`: `['nullable', 'numeric', 'min:0']`
  - `is_ultra_annual`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['success' => true, 'message' => 'EAC & WIP valuation completed', 'data' => $valuation], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', $this->project($projectId`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/projects/{id}/expenses`

- **Route Name**: `projects.expenses.store`
- **Action**: `Modules\Projects\Http\Controllers\ProjectExpenseController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Projects\Http\Requests\StoreProjectExpenseRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `expense_category`: `['required', 'string', 'in:' . implode(',', self::Types)]`
    - `description`: `['required', 'string', 'max:200']`
    - `amount`: `['required', 'numeric', 'gt:0', 'max:9999999999']`
    - `incurred_date`: `['required', 'date', 'before_or_equal:today']`
    - `phase_id`: `['nullable', 'uuid', $this->tenantOwns('project_phases')]`
    - `task_id`: `['nullable', 'uuid', $this->tenantOwns('project_tasks')]`
    - `receipt_document_id`: `['nullable', 'uuid']`
    - `is_billable`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Projects\Http\Resources\ProjectCostEntryResource`
  - `id`: `$entry->id`
  - `project_id`: `$entry->project_id`
  - `project_phase_id`: `$entry->project_phase_id`
  - `project_task_id`: `$entry->project_task_id`
  - `cost_source_type`: `$entry->cost_source_type`
  - `cost_source_id`: `$entry->cost_source_id`
  - `cost_category`: `$entry->cost_category`
  - `description`: `$entry->description`
  - `quantity`: `(string) $entry->quantity`
  - `uom`: `$entry->uom`
  - `unit_cost`: `(string) $entry->unit_cost`
  - `total_cost`: `(string) $entry->total_cost`
  - `is_billable`: `$entry->is_billable`
  - `invoice_id`: `$entry->invoice_id`
  - `incurred_date`: `$entry->incurred_date->toDateString()`
  - `approval_status`: `$entry->approval_status`
  - `rejection_reason`: `$entry->rejection_reason`
  - `allocations`: `$this->whenLoaded('allocations')`
  - `created_at`: `$entry->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'contribute', $project`
- **Service / Action Calls**: `$this->expenseService->recordExpense()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/projects/{id}/financial-summary`

- **Route Name**: `projects.financial-summary`
- **Action**: `Modules\Projects\Http\Controllers\ProjectController@financialSummary`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Projects\Http\Resources\ProjectFinancialSummaryResource`
  - `project_id`: `$summary->project_id`
  - `total_contract_revenue`: `(string) $summary->total_contract_revenue`
  - `total_invoiced_revenue`: `(string) $summary->total_invoiced_revenue`
  - `total_recognized_revenue`: `(string) $summary->total_recognized_revenue`
  - `actual_cost`: `['labour' => (string) $summary->actual_labour_cost, 'material' => (string) $summary->actual_material_cost, 'supplier' => (string) $summary->actual_supplier_cost, 'fleet' => (string) $summary->actual_fleet_cost, 'expense' => (string) $summary->actual_expense_cost, 'total' => (string) $summary->total_actual_cost]`
  - `committed_po_cost`: `(string) $summary->committed_po_cost`
  - `gross_profit_amount`: `(string) $summary->gross_profit_amount`
  - `gross_profit_percentage`: `(string) $summary->gross_profit_percentage`
  - `evm`: `['budget_at_completion' => (string) $summary->budget_at_completion_bac, 'planned_value' => (string) $summary->planned_value_pv, 'earned_value' => (string) $summary->earned_value_ev, 'cost_performance_index' => (string) $summary->cost_performance_index_cpi, 'schedule_performance_index' => (string) $summary->schedule_performance_index_spi, 'estimate_at_completion' => (string) $summary->estimate_at_completion_eac, 'estimate_to_complete' => (string) $summary->estimate_to_complete_etc, 'variance_at_completion' => (string) $summary->variance_at_completion_vac]`
  - `last_recalculated_at`: `$summary->last_recalculated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/projects/{id}/forecast`

- **Route Name**: `projects.forecast.show`
- **Action**: `Modules\Projects\Http\Controllers\ProjectForecastController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $forecasts->generateProjectForecast(Project::findOrFail($id))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/projects/{id}/gantt`

- **Route Name**: `projects.gantt`
- **Action**: `Modules\Projects\Http\Controllers\ProjectController@gantt`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `baselineId` (default: `$request->query('baseline_id'`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => [...$this->schedule->gantt($project), ...$wbsGantt->handle($project, $baseline)]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->schedule->gantt()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/projects/{id}/kanban`

- **Route Name**: `projects.kanban`
- **Action**: `Modules\Projects\Http\Controllers\ProjectWbsController@kanban`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $query->handle(Project::findOrFail($id))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/projects/{id}/milestones`

- **Route Name**: `projects.milestones.index`
- **Action**: `Modules\Projects\Http\Controllers\ProjectMilestoneController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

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

### `POST /api/v1/projects/{id}/milestones`

- **Route Name**: `projects.milestones.store`
- **Action**: `Modules\Projects\Http\Controllers\ProjectMilestoneController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Projects\Http\Requests\StoreMilestoneRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `[$required, 'string', 'max:150']`
    - `milestone_date`: `[$required, 'date']`
    - `project_phase_id`: `['sometimes', 'nullable', 'uuid', $this->tenantOwns('project_phases')]`
    - `billing_amount`: `['sometimes', 'numeric', 'gte:0', 'max:999999999999']`
    - `billing_percentage`: `['sometimes', 'numeric', 'between:0,100']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Projects\Http\Resources\ProjectMilestoneResource`
  - `id`: `$milestone->id`
  - `project_id`: `$milestone->project_id`
  - `project_phase_id`: `$milestone->project_phase_id`
  - `name`: `$milestone->name`
  - `milestone_date`: `$milestone->milestone_date->toDateString()`
  - `billing_percentage`: `(string) $milestone->billing_percentage`
  - `billing_amount`: `(string) $milestone->billing_amount`
  - `is_completed`: `$milestone->is_completed`
  - `completed_at`: `$milestone->completed_at?->toIso8601String()`
  - `is_billed`: `$milestone->is_billed`
  - `invoice_id`: `$milestone->invoice_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', $project`
- **Service / Action Calls**: `$this->milestones->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/projects/{id}/pause`

- **Route Name**: `projects.pause`
- **Action**: `Modules\Projects\Http\Controllers\ProjectController@pause`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Projects\Http\Requests\ReasonRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['nullable', 'string', 'max:1000']`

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

### `POST /api/v1/projects/{id}/po-budget-check`

- **Route Name**: `projects.po-budget-check`
- **Action**: `Modules\Projects\Http\Controllers\ProjectControlTowerController@checkPoBudget`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `wbs_node_id`: `['required', 'uuid']`
  - `purchase_order_id`: `['required', 'uuid']`
  - `cost_category`: `['required', 'string', 'in:Materials,ExternalServices,InternalLabor,Rentals,Travel']`
  - `amount`: `['required', 'numeric', 'min:0']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['success' => $result['allowed'], 'message' => $result['allowed'] ? 'Budget available' : 'Blocked: budget overrun', 'data' => $result], $result['allowed'] ? 200 : 422)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $this->project($projectId`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/projects/{id}/profitability`

- **Route Name**: `projects.profitability`
- **Action**: `Modules\Projects\Http\Controllers\ProjectForecastController@profitability`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $profitability->report(Project::findOrFail($id))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/projects/{id}/recalculate-evm`

- **Route Name**: `projects.recalculate-evm`
- **Action**: `Modules\Projects\Http\Controllers\ProjectController@recalculateEVM`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Projects\Http\Resources\ProjectFinancialSummaryResource`
  - `project_id`: `$summary->project_id`
  - `total_contract_revenue`: `(string) $summary->total_contract_revenue`
  - `total_invoiced_revenue`: `(string) $summary->total_invoiced_revenue`
  - `total_recognized_revenue`: `(string) $summary->total_recognized_revenue`
  - `actual_cost`: `['labour' => (string) $summary->actual_labour_cost, 'material' => (string) $summary->actual_material_cost, 'supplier' => (string) $summary->actual_supplier_cost, 'fleet' => (string) $summary->actual_fleet_cost, 'expense' => (string) $summary->actual_expense_cost, 'total' => (string) $summary->total_actual_cost]`
  - `committed_po_cost`: `(string) $summary->committed_po_cost`
  - `gross_profit_amount`: `(string) $summary->gross_profit_amount`
  - `gross_profit_percentage`: `(string) $summary->gross_profit_percentage`
  - `evm`: `['budget_at_completion' => (string) $summary->budget_at_completion_bac, 'planned_value' => (string) $summary->planned_value_pv, 'earned_value' => (string) $summary->earned_value_ev, 'cost_performance_index' => (string) $summary->cost_performance_index_cpi, 'schedule_performance_index' => (string) $summary->schedule_performance_index_spi, 'estimate_at_completion' => (string) $summary->estimate_at_completion_eac, 'estimate_to_complete' => (string) $summary->estimate_to_complete_etc, 'variance_at_completion' => (string) $summary->variance_at_completion_vac]`
  - `last_recalculated_at`: `$summary->last_recalculated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', $project`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/projects/{id}/resume`

- **Route Name**: `projects.resume`
- **Action**: `Modules\Projects\Http\Controllers\ProjectController@resume`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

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

### `GET|HEAD /api/v1/projects/{id}/retainer`

- **Route Name**: `projects.retainer.balance`
- **Action**: `Modules\Projects\Http\Controllers\ProjectContractBillingController@retainerBalance`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Projects\Http\Resources\ProjectRetainerLedgerEntryResource`
  - `id`: `$m->id`
  - `entry_type`: `$m->entry_type`
  - `source_type`: `$m->source_type`
  - `source_id`: `$m->source_id`
  - `entry_date`: `$m->entry_date->toDateString()`
  - `hours`: `(string) $m->hours`
  - `amount`: `(string) $m->amount`
  - `balance_hours_after`: `(string) $m->balance_hours_after`
  - `balance_amount_after`: `(string) $m->balance_amount_after`
  - `note`: `$m->note`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->queries->prepaidRetainerBalance()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/projects/{id}/retainer/consume`

- **Route Name**: `projects.retainer.consume`
- **Action**: `Modules\Projects\Http\Controllers\ProjectContractBillingController@retainerConsume`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Projects\Http\Requests\UpToDateRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `up_to_date`: `['nullable', 'date_format:Y-m-d']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $result])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', $project`
- **Service / Action Calls**: `$this->commands->consumeRetainer()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/projects/{id}/retainer/top-up`

- **Route Name**: `projects.retainer.top-up`
- **Action**: `Modules\Projects\Http\Controllers\ProjectContractBillingController@retainerTopUp`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `hours`
  - `amount`
  - `date`
  - `note`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Projects\Http\Requests\TopUpPrepaidRetainerRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `hours`: `['nullable', 'numeric', 'gte:0', 'max:99999999']`
    - `amount`: `['nullable', 'numeric', 'gte:0', 'max:999999999999']`
    - `date`: `['nullable', 'date_format:Y-m-d']`
    - `note`: `['nullable', 'string', 'max:255']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Projects\Http\Resources\ProjectRetainerLedgerEntryResource`
  - `id`: `$m->id`
  - `entry_type`: `$m->entry_type`
  - `source_type`: `$m->source_type`
  - `source_id`: `$m->source_id`
  - `entry_date`: `$m->entry_date->toDateString()`
  - `hours`: `(string) $m->hours`
  - `amount`: `(string) $m->amount`
  - `balance_hours_after`: `(string) $m->balance_hours_after`
  - `balance_amount_after`: `(string) $m->balance_amount_after`
  - `note`: `$m->note`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', $project`
- **Service / Action Calls**: `$this->commands->topUpRetainer()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/projects/{id}/retention`

- **Route Name**: `projects.retention.balance`
- **Action**: `Modules\Projects\Http\Controllers\ProjectContractBillingController@retentionBalance`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->queries->retentionBalance(new GetProjectRetentionBalanceQuery(Project::findOrFail($id)->id))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->queries->retentionBalance()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/projects/{id}/retention/release`

- **Route Name**: `projects.retention.release`
- **Action**: `Modules\Projects\Http\Controllers\ProjectContractBillingController@retentionRelease`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `amount`
  - `release_date`
  - `acceptance_confirmed`
  - `milestone_id`
  - `reason`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Projects\Http\Requests\ReleaseGuaranteeRetentionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `amount`: `['nullable', 'numeric', 'gt:0', 'max:999999999999']`
    - `release_date`: `['nullable', 'date_format:Y-m-d']`
    - `acceptance_confirmed`: `['nullable', 'boolean']`
    - `milestone_id`: `['nullable', 'uuid', $this->tenantOwns('project_milestones')]`
    - `reason`: `['nullable', 'string', 'max:255']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Projects\Http\Resources\ProjectRetentionLedgerEntryResource`
  - `id`: `$m->id`
  - `sal_certificate_id`: `$m->sal_certificate_id`
  - `entry_type`: `$m->entry_type`
  - `amount`: `(string) $m->amount`
  - `entry_date`: `$m->entry_date->toDateString()`
  - `reason`: `$m->reason`
  - `billing_event_id`: `$m->billing_event_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', $project`
- **Service / Action Calls**: `$this->commands->releaseRetention()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/projects/{id}/revenue-recognitions`

- **Route Name**: `projects.revenue-recognitions.index`
- **Action**: `Modules\Projects\Http\Controllers\ProjectRevenueRecognitionController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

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

### `POST /api/v1/projects/{id}/revenue-recognitions`

- **Route Name**: `projects.revenue-recognitions.store`
- **Action**: `Modules\Projects\Http\Controllers\ProjectRevenueRecognitionController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Projects\Http\Requests\StoreRevenueRecognitionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `accounting_period_date`: `['required', 'date_format:Y-m-d', 'before_or_equal:today']`
    - `override_completion_percentage`: `['nullable', 'numeric', 'between:0,100']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Projects\Http\Resources\ProjectRevenueRecognitionResource`
  - `id`: `$run->id`
  - `project_id`: `$run->project_id`
  - `accounting_period_date`: `$run->accounting_period_date->toDateString()`
  - `recognition_method`: `$run->recognition_method`
  - `contract_value`: `(string) $run->contract_value`
  - `cumulative_actual_cost`: `(string) $run->cumulative_actual_cost`
  - `estimated_total_cost`: `(string) $run->estimated_total_cost_eac`
  - `completion_percentage`: `(string) $run->cost_completion_percentage`
  - `cumulative_recognized_revenue`: `(string) $run->cumulative_recognized_revenue`
  - `period_revenue`: `(string) $run->period_revenue_adjustment`
  - `cumulative_billed_revenue`: `(string) $run->cumulative_billed_revenue`
  - `contract_asset_balance`: `(string) $run->contract_asset_balance`
  - `period_contract_asset_adjustment`: `(string) $run->period_contract_asset_adjustment`
  - `cumulative_cost_of_revenue`: `(string) $run->cumulative_cost_of_revenue`
  - `period_cost_of_revenue`: `(string) $run->period_cost_of_revenue`
  - `is_posted_to_gl`: `$run->is_posted_to_gl`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', $project`
- **Service / Action Calls**: `$this->revenueService->calculateAndRecognize()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/projects/{id}/sal-certificates`

- **Route Name**: `projects.sal-certificates.index`
- **Action**: `Modules\Projects\Http\Controllers\ProjectContractBillingController@salIndex`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Projects\Http\Resources\ProjectSalCertificateResource`
  - `id`: `$m->id`
  - `project_id`: `$m->project_id`
  - `billing_contract_id`: `$m->billing_contract_id`
  - `sal_number`: `(int) $m->sal_number`
  - `period_start_date`: `$m->period_start_date->toDateString()`
  - `period_end_date`: `$m->period_end_date->toDateString()`
  - `previous_completion_percent`: `(string) $m->previous_completion_percent`
  - `cumulative_completion_percent`: `(string) $m->cumulative_completion_percent`
  - `cumulative_gross_earned_value`: `(string) $m->cumulative_gross_earned_value`
  - `previous_sal_cumulative_billed`: `(string) $m->previous_sal_cumulative_billed`
  - `current_period_gross_sal`: `(string) $m->current_period_gross_sal`
  - `advance_deduction_amount`: `(string) $m->advance_deduction_amount`
  - `guarantee_retention_withheld`: `(string) $m->guarantee_retention_withheld`
  - `invoice_amount`: `(string) $m->invoice_amount`
  - `net_billable_amount`: `(string) $m->net_billable_amount`
  - `is_final`: `(bool) $m->is_final`
  - `status`: `$m->status`
  - `customer_approved_at`: `$m->customer_approved_at?->toIso8601String()`
  - `customer_approved_by`: `$m->customer_approved_by`
  - `sales_invoice_id`: `$m->sales_invoice_id`
  - `notes`: `$m->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->queries->salCertificates()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/projects/{id}/sal-certificates`

- **Route Name**: `projects.sal-certificates.store`
- **Action**: `Modules\Projects\Http\Controllers\ProjectContractBillingController@salStore`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `period_start_date`
  - `period_end_date`
  - `cumulative_completion_percent`
  - `notes`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Projects\Http\Requests\CreateSalCertificateRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `period_start_date`: `['required', 'date_format:Y-m-d']`
    - `period_end_date`: `['required', 'date_format:Y-m-d', 'after_or_equal:period_start_date']`
    - `cumulative_completion_percent`: `['required', 'numeric', 'gt:0', 'max:100']`
    - `notes`: `['nullable', 'string', 'max:500']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Projects\Http\Resources\ProjectSalCertificateResource`
  - `id`: `$m->id`
  - `project_id`: `$m->project_id`
  - `billing_contract_id`: `$m->billing_contract_id`
  - `sal_number`: `(int) $m->sal_number`
  - `period_start_date`: `$m->period_start_date->toDateString()`
  - `period_end_date`: `$m->period_end_date->toDateString()`
  - `previous_completion_percent`: `(string) $m->previous_completion_percent`
  - `cumulative_completion_percent`: `(string) $m->cumulative_completion_percent`
  - `cumulative_gross_earned_value`: `(string) $m->cumulative_gross_earned_value`
  - `previous_sal_cumulative_billed`: `(string) $m->previous_sal_cumulative_billed`
  - `current_period_gross_sal`: `(string) $m->current_period_gross_sal`
  - `advance_deduction_amount`: `(string) $m->advance_deduction_amount`
  - `guarantee_retention_withheld`: `(string) $m->guarantee_retention_withheld`
  - `invoice_amount`: `(string) $m->invoice_amount`
  - `net_billable_amount`: `(string) $m->net_billable_amount`
  - `is_final`: `(bool) $m->is_final`
  - `status`: `$m->status`
  - `customer_approved_at`: `$m->customer_approved_at?->toIso8601String()`
  - `customer_approved_by`: `$m->customer_approved_by`
  - `sales_invoice_id`: `$m->sales_invoice_id`
  - `notes`: `$m->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', $project`
- **Service / Action Calls**: `$this->commands->createSal()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/projects/{id}/sal-certificates/{salId}/approve-and-invoice`

- **Route Name**: `projects.sal-certificates.approve-and-invoice`
- **Action**: `Modules\Projects\Http\Controllers\ProjectContractBillingController@salApproveAndInvoice`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `id`, `salId`
- **Query/Input Estratti**:
  - `tax_rate`
  - `approved_by`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Projects\Http\Requests\ApproveSalCertificateRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `tax_rate`: `['required', 'numeric', 'between:0,100']`
    - `approved_by`: `['nullable', 'string', 'max:150']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Projects\Http\Resources\ProjectSalCertificateResource`
  - `id`: `$m->id`
  - `project_id`: `$m->project_id`
  - `billing_contract_id`: `$m->billing_contract_id`
  - `sal_number`: `(int) $m->sal_number`
  - `period_start_date`: `$m->period_start_date->toDateString()`
  - `period_end_date`: `$m->period_end_date->toDateString()`
  - `previous_completion_percent`: `(string) $m->previous_completion_percent`
  - `cumulative_completion_percent`: `(string) $m->cumulative_completion_percent`
  - `cumulative_gross_earned_value`: `(string) $m->cumulative_gross_earned_value`
  - `previous_sal_cumulative_billed`: `(string) $m->previous_sal_cumulative_billed`
  - `current_period_gross_sal`: `(string) $m->current_period_gross_sal`
  - `advance_deduction_amount`: `(string) $m->advance_deduction_amount`
  - `guarantee_retention_withheld`: `(string) $m->guarantee_retention_withheld`
  - `invoice_amount`: `(string) $m->invoice_amount`
  - `net_billable_amount`: `(string) $m->net_billable_amount`
  - `is_final`: `(bool) $m->is_final`
  - `status`: `$m->status`
  - `customer_approved_at`: `$m->customer_approved_at?->toIso8601String()`
  - `customer_approved_by`: `$m->customer_approved_by`
  - `sales_invoice_id`: `$m->sales_invoice_id`
  - `notes`: `$m->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', $project`
- **Service / Action Calls**: `$this->commands->approveAndInvoiceSal()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/projects/{id}/sal-certificates/{salId}/cancel`

- **Route Name**: `projects.sal-certificates.cancel`
- **Action**: `Modules\Projects\Http\Controllers\ProjectContractBillingController@salCancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `id`, `salId`
- **Query/Input Estratti**:
  - `reason`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Projects\Http\Requests\ReasonRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['nullable', 'string', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Projects\Http\Resources\ProjectSalCertificateResource`
  - `id`: `$m->id`
  - `project_id`: `$m->project_id`
  - `billing_contract_id`: `$m->billing_contract_id`
  - `sal_number`: `(int) $m->sal_number`
  - `period_start_date`: `$m->period_start_date->toDateString()`
  - `period_end_date`: `$m->period_end_date->toDateString()`
  - `previous_completion_percent`: `(string) $m->previous_completion_percent`
  - `cumulative_completion_percent`: `(string) $m->cumulative_completion_percent`
  - `cumulative_gross_earned_value`: `(string) $m->cumulative_gross_earned_value`
  - `previous_sal_cumulative_billed`: `(string) $m->previous_sal_cumulative_billed`
  - `current_period_gross_sal`: `(string) $m->current_period_gross_sal`
  - `advance_deduction_amount`: `(string) $m->advance_deduction_amount`
  - `guarantee_retention_withheld`: `(string) $m->guarantee_retention_withheld`
  - `invoice_amount`: `(string) $m->invoice_amount`
  - `net_billable_amount`: `(string) $m->net_billable_amount`
  - `is_final`: `(bool) $m->is_final`
  - `status`: `$m->status`
  - `customer_approved_at`: `$m->customer_approved_at?->toIso8601String()`
  - `customer_approved_by`: `$m->customer_approved_by`
  - `sales_invoice_id`: `$m->sales_invoice_id`
  - `notes`: `$m->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', $project`
- **Service / Action Calls**: `$this->commands->cancelSal()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/projects/{id}/sal-certificates/{salId}/submit`

- **Route Name**: `projects.sal-certificates.submit`
- **Action**: `Modules\Projects\Http\Controllers\ProjectContractBillingController@salSubmit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `id`, `salId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Projects\Http\Resources\ProjectSalCertificateResource`
  - `id`: `$m->id`
  - `project_id`: `$m->project_id`
  - `billing_contract_id`: `$m->billing_contract_id`
  - `sal_number`: `(int) $m->sal_number`
  - `period_start_date`: `$m->period_start_date->toDateString()`
  - `period_end_date`: `$m->period_end_date->toDateString()`
  - `previous_completion_percent`: `(string) $m->previous_completion_percent`
  - `cumulative_completion_percent`: `(string) $m->cumulative_completion_percent`
  - `cumulative_gross_earned_value`: `(string) $m->cumulative_gross_earned_value`
  - `previous_sal_cumulative_billed`: `(string) $m->previous_sal_cumulative_billed`
  - `current_period_gross_sal`: `(string) $m->current_period_gross_sal`
  - `advance_deduction_amount`: `(string) $m->advance_deduction_amount`
  - `guarantee_retention_withheld`: `(string) $m->guarantee_retention_withheld`
  - `invoice_amount`: `(string) $m->invoice_amount`
  - `net_billable_amount`: `(string) $m->net_billable_amount`
  - `is_final`: `(bool) $m->is_final`
  - `status`: `$m->status`
  - `customer_approved_at`: `$m->customer_approved_at?->toIso8601String()`
  - `customer_approved_by`: `$m->customer_approved_by`
  - `sales_invoice_id`: `$m->sales_invoice_id`
  - `notes`: `$m->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', $project`
- **Service / Action Calls**: `$this->commands->submitSal()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/projects/{id}/schedule/baseline`

- **Route Name**: `projects.schedule.baseline`
- **Action**: `Modules\Projects\Http\Controllers\ProjectController@baselineSchedule`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Projects\Http\Resources\ProjectResource`
  - `id`: `$project->id`
  - `project_number`: `$project->project_number`
  - `name`: `$project->name`
  - `description`: `$project->description`
  - `project_type`: `$project->project_type`
  - `status`: `$project->status`
  - `billing_method`: `$project->billing_method`
  - `revenue_recognition_method`: `$project->revenue_recognition_method`
  - `contact_id`: `$project->contact_id`
  - `portfolio_id`: `$project->portfolio_id`
  - `parent_project_id`: `$project->parent_project_id`
  - `project_manager_user_id`: `$project->project_manager_user_id`
  - `currency`: `$project->currency`
  - `contract_value`: `(string) $project->contract_value`
  - `progress_percentage`: `(string) $project->progress_percentage`
  - `health_status`: `$project->health_status`
  - `cup_code`: `$project->cup_code`
  - `cig_code`: `$project->cig_code`
  - `sdi_reference_block`: `$project->sdi_reference_block`
  - `sector_type`: `$project->sector_type`
  - `working_days_mask`: `$project->working_days_mask`
  - `non_working_dates`: `$project->non_working_dates ?? []`
  - `auto_schedule`: `(bool) $project->auto_schedule`
  - `target_margin_percent`: `$project->target_margin_percent === null ? null : (string) $project->target_margin_percent`
  - `planned_hours`: `(string) $project->planned_hours`
  - `actual_hours`: `(string) $project->actual_hours`
  - `planned_cost`: `(string) $project->planned_cost`
  - `actual_cost`: `(string) $project->actual_cost`
  - `planned_revenue`: `(string) $project->planned_revenue`
  - `planned_start_date`: `$project->planned_start_date?->toDateString()`
  - `planned_end_date`: `$project->planned_end_date?->toDateString()`
  - `baseline_start_date`: `$project->baseline_start_date?->toDateString()`
  - `baseline_end_date`: `$project->baseline_end_date?->toDateString()`
  - `actual_start_date`: `$project->actual_start_date?->toDateString()`
  - `actual_end_date`: `$project->actual_end_date?->toDateString()`
  - `closed_at`: `$project->closed_at?->toIso8601String()`
  - `phases`: `$this->whenLoaded('phases')`
  - `milestones`: `ProjectMilestoneResource::collection($this->whenLoaded('milestones'))`
  - `financial_summary`: `new ProjectFinancialSummaryResource($this->whenLoaded('financialSummary'))`
  - `created_at`: `$project->created_at?->toIso8601String()`
  - `updated_at`: `$project->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Projects\Http\Resources\ProjectMilestoneResource`**:
    - `id`: `$milestone->id`
    - `project_id`: `$milestone->project_id`
    - `project_phase_id`: `$milestone->project_phase_id`
    - `name`: `$milestone->name`
    - `milestone_date`: `$milestone->milestone_date->toDateString()`
    - `billing_percentage`: `(string) $milestone->billing_percentage`
    - `billing_amount`: `(string) $milestone->billing_amount`
    - `is_completed`: `$milestone->is_completed`
    - `completed_at`: `$milestone->completed_at?->toIso8601String()`
    - `is_billed`: `$milestone->is_billed`
    - `invoice_id`: `$milestone->invoice_id`
  - **Nested Resource `Modules\Projects\Http\Resources\ProjectFinancialSummaryResource`**:
    - `project_id`: `$summary->project_id`
    - `total_contract_revenue`: `(string) $summary->total_contract_revenue`
    - `total_invoiced_revenue`: `(string) $summary->total_invoiced_revenue`
    - `total_recognized_revenue`: `(string) $summary->total_recognized_revenue`
    - `actual_cost`: `['labour' => (string) $summary->actual_labour_cost, 'material' => (string) $summary->actual_material_cost, 'supplier' => (string) $summary->actual_supplier_cost, 'fleet' => (string) $summary->actual_fleet_cost, 'expense' => (string) $summary->actual_expense_cost, 'total' => (string) $summary->total_actual_cost]`
    - `committed_po_cost`: `(string) $summary->committed_po_cost`
    - `gross_profit_amount`: `(string) $summary->gross_profit_amount`
    - `gross_profit_percentage`: `(string) $summary->gross_profit_percentage`
    - `evm`: `['budget_at_completion' => (string) $summary->budget_at_completion_bac, 'planned_value' => (string) $summary->planned_value_pv, 'earned_value' => (string) $summary->earned_value_ev, 'cost_performance_index' => (string) $summary->cost_performance_index_cpi, 'schedule_performance_index' => (string) $summary->schedule_performance_index_spi, 'estimate_at_completion' => (string) $summary->estimate_at_completion_eac, 'estimate_to_complete' => (string) $summary->estimate_to_complete_etc, 'variance_at_completion' => (string) $summary->variance_at_completion_vac]`
    - `last_recalculated_at`: `$summary->last_recalculated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', $project`
- **Service / Action Calls**: `$this->schedule->baseline()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/projects/{id}/start`

- **Route Name**: `projects.start`
- **Action**: `Modules\Projects\Http\Controllers\ProjectController@start`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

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

### `PATCH /api/v1/projects/{id}/status`

- **Route Name**: `projects.status`
- **Action**: `Modules\Projects\Http\Controllers\ProjectPortfolioController@changeStatus`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Projects\Http\Requests\ChangeProjectStatusRequest`
  - `authorize()`: `return true;`
  - `prepareForValidation()`: `$status = $this->input('status');
if (is_string($status) && ($normalised = ProjectStatusService::normalise($status)) !== null) {
    $this->merge(['status' => $normalised]);
}`
  - **Regole**:
    - `status`: `['required', 'string', Rule::in(ProjectStatusService::Targets)]`
    - `reason`: `['nullable', 'string', 'max:500']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Projects\Http\Resources\ProjectResource`
  - `id`: `$project->id`
  - `project_number`: `$project->project_number`
  - `name`: `$project->name`
  - `description`: `$project->description`
  - `project_type`: `$project->project_type`
  - `status`: `$project->status`
  - `billing_method`: `$project->billing_method`
  - `revenue_recognition_method`: `$project->revenue_recognition_method`
  - `contact_id`: `$project->contact_id`
  - `portfolio_id`: `$project->portfolio_id`
  - `parent_project_id`: `$project->parent_project_id`
  - `project_manager_user_id`: `$project->project_manager_user_id`
  - `currency`: `$project->currency`
  - `contract_value`: `(string) $project->contract_value`
  - `progress_percentage`: `(string) $project->progress_percentage`
  - `health_status`: `$project->health_status`
  - `cup_code`: `$project->cup_code`
  - `cig_code`: `$project->cig_code`
  - `sdi_reference_block`: `$project->sdi_reference_block`
  - `sector_type`: `$project->sector_type`
  - `working_days_mask`: `$project->working_days_mask`
  - `non_working_dates`: `$project->non_working_dates ?? []`
  - `auto_schedule`: `(bool) $project->auto_schedule`
  - `target_margin_percent`: `$project->target_margin_percent === null ? null : (string) $project->target_margin_percent`
  - `planned_hours`: `(string) $project->planned_hours`
  - `actual_hours`: `(string) $project->actual_hours`
  - `planned_cost`: `(string) $project->planned_cost`
  - `actual_cost`: `(string) $project->actual_cost`
  - `planned_revenue`: `(string) $project->planned_revenue`
  - `planned_start_date`: `$project->planned_start_date?->toDateString()`
  - `planned_end_date`: `$project->planned_end_date?->toDateString()`
  - `baseline_start_date`: `$project->baseline_start_date?->toDateString()`
  - `baseline_end_date`: `$project->baseline_end_date?->toDateString()`
  - `actual_start_date`: `$project->actual_start_date?->toDateString()`
  - `actual_end_date`: `$project->actual_end_date?->toDateString()`
  - `closed_at`: `$project->closed_at?->toIso8601String()`
  - `phases`: `$this->whenLoaded('phases')`
  - `milestones`: `ProjectMilestoneResource::collection($this->whenLoaded('milestones'))`
  - `financial_summary`: `new ProjectFinancialSummaryResource($this->whenLoaded('financialSummary'))`
  - `created_at`: `$project->created_at?->toIso8601String()`
  - `updated_at`: `$project->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Projects\Http\Resources\ProjectMilestoneResource`**:
    - `id`: `$milestone->id`
    - `project_id`: `$milestone->project_id`
    - `project_phase_id`: `$milestone->project_phase_id`
    - `name`: `$milestone->name`
    - `milestone_date`: `$milestone->milestone_date->toDateString()`
    - `billing_percentage`: `(string) $milestone->billing_percentage`
    - `billing_amount`: `(string) $milestone->billing_amount`
    - `is_completed`: `$milestone->is_completed`
    - `completed_at`: `$milestone->completed_at?->toIso8601String()`
    - `is_billed`: `$milestone->is_billed`
    - `invoice_id`: `$milestone->invoice_id`
  - **Nested Resource `Modules\Projects\Http\Resources\ProjectFinancialSummaryResource`**:
    - `project_id`: `$summary->project_id`
    - `total_contract_revenue`: `(string) $summary->total_contract_revenue`
    - `total_invoiced_revenue`: `(string) $summary->total_invoiced_revenue`
    - `total_recognized_revenue`: `(string) $summary->total_recognized_revenue`
    - `actual_cost`: `['labour' => (string) $summary->actual_labour_cost, 'material' => (string) $summary->actual_material_cost, 'supplier' => (string) $summary->actual_supplier_cost, 'fleet' => (string) $summary->actual_fleet_cost, 'expense' => (string) $summary->actual_expense_cost, 'total' => (string) $summary->total_actual_cost]`
    - `committed_po_cost`: `(string) $summary->committed_po_cost`
    - `gross_profit_amount`: `(string) $summary->gross_profit_amount`
    - `gross_profit_percentage`: `(string) $summary->gross_profit_percentage`
    - `evm`: `['budget_at_completion' => (string) $summary->budget_at_completion_bac, 'planned_value' => (string) $summary->planned_value_pv, 'earned_value' => (string) $summary->earned_value_ev, 'cost_performance_index' => (string) $summary->cost_performance_index_cpi, 'schedule_performance_index' => (string) $summary->schedule_performance_index_spi, 'estimate_at_completion' => (string) $summary->estimate_at_completion_eac, 'estimate_to_complete' => (string) $summary->estimate_to_complete_etc, 'variance_at_completion' => (string) $summary->variance_at_completion_vac]`
    - `last_recalculated_at`: `$summary->last_recalculated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', $project`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/projects/{id}/tasks`

- **Route Name**: `projects.tasks.index`
- **Action**: `Modules\Projects\Http\Controllers\ProjectTaskController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `status`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['assignments', 'predecessors']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/projects/{id}/tasks`

- **Route Name**: `projects.tasks.store`
- **Action**: `Modules\Projects\Http\Controllers\ProjectTaskController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Projects\Http\Requests\StoreTaskRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `task_number`: `['required', 'string', 'max:100']`
    - `wbs_code`: `['nullable', 'string', 'max:50']`
    - `sort_order`: `['nullable', 'integer', 'min:0']`
    - `title`: `['required', 'string', 'max:255']`
    - `description`: `['nullable', 'string', 'max:5000']`
    - `project_phase_id`: `['nullable', 'uuid', $this->tenantOwns('project_phases')]`
    - `project_milestone_id`: `['nullable', 'uuid', $this->tenantOwns('project_milestones')]`
    - `parent_task_id`: `['nullable', 'uuid', $this->tenantOwns('project_tasks')]`
    - `status`: `['nullable', 'string', Rule::in(ProjectTask::Statuses)]`
    - `priority`: `['nullable', 'string', Rule::in(['low', 'medium', 'high', 'urgent'])]`
    - `planned_start_date`: `['required', 'date']`
    - `planned_end_date`: `['required', 'date', 'after_or_equal:planned_start_date']`
    - `estimated_hours`: `['nullable', 'numeric', 'gte:0', 'max:999999']`
    - `is_milestone_driver`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Projects\Http\Resources\ProjectTaskResource`
  - `id`: `$task->id`
  - `project_id`: `$task->project_id`
  - `project_phase_id`: `$task->project_phase_id`
  - `project_milestone_id`: `$task->project_milestone_id`
  - `parent_task_id`: `$task->parent_task_id`
  - `task_number`: `$task->task_number`
  - `wbs_code`: `$task->wbs_code`
  - `sort_order`: `$task->sort_order`
  - `title`: `$task->title`
  - `description`: `$task->description`
  - `status`: `$task->status`
  - `priority`: `$task->priority`
  - `planned_start_date`: `$task->planned_start_date->toDateString()`
  - `planned_end_date`: `$task->planned_end_date->toDateString()`
  - `baseline_start_date`: `$task->baseline_start_date?->toDateString()`
  - `baseline_end_date`: `$task->baseline_end_date?->toDateString()`
  - `actual_start_date`: `$task->actual_start_date?->toDateString()`
  - `actual_end_date`: `$task->actual_end_date?->toDateString()`
  - `estimated_hours`: `(string) $task->estimated_hours`
  - `actual_hours`: `(string) $task->actual_hours`
  - `progress_percentage`: `(string) $task->progress_percentage`
  - `assignments`: `$this->whenLoaded('assignments', fn() => $task->assignments->map(static fn(ProjectTaskAssignment $assignment): array => self::assignment($assignment))->all())`
  - `dependencies`: `$this->whenLoaded('predecessors', fn() => $task->predecessors->map(static fn(ProjectTaskDependency $dependency): array => self::dependency($dependency))->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', $project`
- **Eager Loading (`with`/`load`)**: `['assignments', 'predecessors']`
- **Service / Action Calls**: `$this->schedule->createTask()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/projects/{id}/timesheets`

- **Route Name**: `projects.timesheets.index`
- **Action**: `Modules\Projects\Http\Controllers\ProjectTimesheetController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `status`
  - `user_id`
  - `from`
  - `to`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `from`: `['nullable', 'date_format:Y-m-d']`
  - `to`: `['nullable', 'date_format:Y-m-d']`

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

### `POST /api/v1/projects/{id}/timesheets`

- **Route Name**: `projects.timesheets.store`
- **Action**: `Modules\Projects\Http\Controllers\ProjectTimesheetController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Projects\Http\Requests\StoreTimesheetRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `user_id`: `[$creating ? 'nullable' : 'prohibited', 'uuid', $this->tenantMember()]`
    - `work_date`: `[$creating ? 'required' : 'sometimes', 'date', 'before_or_equal:today']`
    - `hours_worked`: `[$creating ? 'required' : 'sometimes', 'numeric', 'gt:0', 'max:24']`
    - `overtime_hours`: `['sometimes', 'nullable', 'numeric', 'gte:0', 'max:24']`
    - `task_id`: `['sometimes', 'nullable', 'uuid', $this->tenantOwns('project_tasks')]`
    - `role`: `['sometimes', 'nullable', 'string', 'max:100']`
    - `is_billable`: `['sometimes', 'boolean']`
    - `custom_cost_rate`: `['sometimes', 'nullable', 'numeric', 'gte:0', 'max:99999']`
    - `custom_charge_rate`: `['sometimes', 'nullable', 'numeric', 'gte:0', 'max:99999']`
    - `work_summary`: `['sometimes', 'nullable', 'string', 'max:2000']`
    - `submit`: `[$creating ? 'sometimes' : 'prohibited', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Projects\Http\Resources\ProjectTimesheetResource`
  - `id`: `$timesheet->id`
  - `project_id`: `$timesheet->project_id`
  - `project_task_id`: `$timesheet->project_task_id`
  - `user_id`: `$timesheet->user_id`
  - `role`: `$timesheet->role`
  - `work_date`: `$timesheet->work_date->toDateString()`
  - `hours_worked`: `(string) $timesheet->hours_worked`
  - `overtime_hours`: `(string) $timesheet->overtime_hours`
  - `is_billable`: `$timesheet->is_billable`
  - `cost_rate`: `(string) $timesheet->cost_rate`
  - `charge_rate`: `(string) $timesheet->charge_rate`
  - `total_cost`: `(string) $timesheet->total_cost`
  - `total_charge`: `(string) $timesheet->total_charge`
  - `status`: `$timesheet->status`
  - `submitted_at`: `$timesheet->submitted_at?->toIso8601String()`
  - `approved_by`: `$timesheet->approved_by`
  - `approved_at`: `$timesheet->approved_at?->toIso8601String()`
  - `rejection_reason`: `$timesheet->rejection_reason`
  - `invoice_id`: `$timesheet->invoice_id`
  - `is_locked`: `!$timesheet->isEditable()`
  - `work_summary`: `$timesheet->work_summary`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'contribute', $project`; `'manage', $project`
- **Service / Action Calls**: `$this->timesheets->logTime()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($userId !== $actorId || isset($data['custom_cost_rate']) || isset($data['custom_charge_rate']))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PATCH /api/v1/projects/{id}/wbs-lines/{lineId}/etc`

- **Route Name**: `projects.wbs-lines.etc`
- **Action**: `Modules\Projects\Http\Controllers\ProjectControlTowerController@updateWbsEtc`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `id`, `lineId`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `manual_etc_override`: `['nullable', 'numeric', 'min:0']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['success' => true, 'message' => 'WBS ETC override updated', 'data' => $line->fresh()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', $this->project($projectId`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/projects/{id}/wbs-nodes`

- **Route Name**: `projects.wbs-nodes.store`
- **Action**: `Modules\Projects\Http\Controllers\ProjectWbsController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Projects\Http\Requests\StoreWbsNodeRequest`
  - `authorize()`: `return true;`
  - `prepareForValidation()`: `$type = $this->input('node_type');
if (is_string($type) && ($normalised = WbsNodeType::fromInput($type)) !== null) {
    $this->merge(['node_type' => $normalised->value]);
}`
  - **Regole**:
    - `title`: `[$presence, 'string', 'max:255']`
    - `parent_node_id`: `['nullable', 'uuid', $this->tenantOwns('project_wbs_nodes')]`
    - `sort_order`: `['nullable', 'integer', 'min:1', 'max:100000']`
    - `node_type`: `['nullable', 'string', Rule::enum(WbsNodeType::class)]`
    - `status`: `['nullable', 'string', Rule::enum(WbsNodeStatus::class)]`
    - `required_role`: `['nullable', 'string', 'max:100']`
    - `planned_hours`: `['nullable', 'numeric', 'gte:0', 'max:999999999999']`
    - `actual_hours`: `['nullable', 'numeric', 'gte:0', 'max:999999999999']`
    - `planned_cost`: `['nullable', 'numeric', 'gte:0', 'max:99999999999999']`
    - `actual_cost`: `['nullable', 'numeric', 'gte:0', 'max:99999999999999']`
    - `planned_revenue`: `['nullable', 'numeric', 'gte:0', 'max:99999999999999']`
    - `start_date`: `['nullable', 'date']`
    - `end_date`: `['nullable', 'date', 'after_or_equal:start_date']`
    - `percent_complete`: `['nullable', 'numeric', 'between:0,100']`
    - `assigned_user_id`: `['nullable', 'uuid', $this->tenantMember()]`
    - `cost_center_code`: `['nullable', 'string', 'max:50']`
    - `deliverable_notes`: `['nullable', 'string', 'max:5000']`
    - `is_billable_milestone`: `['nullable', 'boolean']`
    - `billing_amount`: `['nullable', 'numeric', 'gte:0', 'max:99999999999999']`
    - `billing_percent`: `['nullable', 'numeric', 'between:0,100']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Projects\Http\Resources\ProjectWbsNodeResource`
  - `id`: `$node->id`
  - `project_id`: `$node->project_id`
  - `parent_node_id`: `$node->parent_node_id`
  - `wbs_code`: `$node->wbs_code`
  - `title`: `$node->title`
  - `node_type`: `$node->node_type`
  - `status`: `$node->status`
  - `required_role`: `$node->required_role`
  - `planned_hours`: `(string) $node->planned_hours`
  - `actual_hours`: `(string) $node->actual_hours`
  - `planned_cost`: `(string) $node->planned_cost`
  - `actual_cost`: `(string) $node->actual_cost`
  - `planned_revenue`: `(string) $node->planned_revenue`
  - `start_date`: `$node->start_date?->toDateString()`
  - `end_date`: `$node->end_date?->toDateString()`
  - `percent_complete`: `(string) $node->percent_complete`
  - `sort_order`: `$node->sort_order`
  - `early_start`: `$node->early_start?->toDateString()`
  - `early_finish`: `$node->early_finish?->toDateString()`
  - `late_start`: `$node->late_start?->toDateString()`
  - `late_finish`: `$node->late_finish?->toDateString()`
  - `total_float_days`: `$node->total_float_days`
  - `free_float_days`: `$node->free_float_days`
  - `is_critical`: `$node->is_critical`
  - `assigned_user_id`: `$node->assigned_user_id`
  - `cost_center_code`: `$node->cost_center_code`
  - `deliverable_notes`: `$node->deliverable_notes`
  - `is_billable_milestone`: `$node->is_billable_milestone`
  - `billing_amount`: `(string) $node->billing_amount`
  - `billing_percent`: `(string) $node->billing_percent`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', $project`
- **Service / Action Calls**: `$this->wbs->createNode()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PATCH /api/v1/projects/{id}/wbs-nodes/reorder`

- **Route Name**: `projects.wbs-nodes.reorder`
- **Action**: `Modules\Projects\Http\Controllers\ProjectWbsController@reorder`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Projects\Http\Requests\ReorderWbsNodesRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `nodes`: `['required', 'array', 'min:1', 'max:1000']`
    - `nodes.*.id`: `['required', 'uuid', 'distinct', $this->tenantOwns('project_wbs_nodes')]`
    - `nodes.*.parent_node_id`: `['nullable', 'uuid', $this->tenantOwns('project_wbs_nodes')]`
    - `nodes.*.sort_order`: `['nullable', 'integer', 'min:1', 'max:100000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Projects\Http\Resources\ProjectWbsNodeResource`
  - `id`: `$node->id`
  - `project_id`: `$node->project_id`
  - `parent_node_id`: `$node->parent_node_id`
  - `wbs_code`: `$node->wbs_code`
  - `title`: `$node->title`
  - `node_type`: `$node->node_type`
  - `status`: `$node->status`
  - `required_role`: `$node->required_role`
  - `planned_hours`: `(string) $node->planned_hours`
  - `actual_hours`: `(string) $node->actual_hours`
  - `planned_cost`: `(string) $node->planned_cost`
  - `actual_cost`: `(string) $node->actual_cost`
  - `planned_revenue`: `(string) $node->planned_revenue`
  - `start_date`: `$node->start_date?->toDateString()`
  - `end_date`: `$node->end_date?->toDateString()`
  - `percent_complete`: `(string) $node->percent_complete`
  - `sort_order`: `$node->sort_order`
  - `early_start`: `$node->early_start?->toDateString()`
  - `early_finish`: `$node->early_finish?->toDateString()`
  - `late_start`: `$node->late_start?->toDateString()`
  - `late_finish`: `$node->late_finish?->toDateString()`
  - `total_float_days`: `$node->total_float_days`
  - `free_float_days`: `$node->free_float_days`
  - `is_critical`: `$node->is_critical`
  - `assigned_user_id`: `$node->assigned_user_id`
  - `cost_center_code`: `$node->cost_center_code`
  - `deliverable_notes`: `$node->deliverable_notes`
  - `is_billable_milestone`: `$node->is_billable_milestone`
  - `billing_amount`: `(string) $node->billing_amount`
  - `billing_percent`: `(string) $node->billing_percent`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', $project`
- **Service / Action Calls**: `$this->wbs->reorder()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/projects/{id}/wbs-nodes/{nodeId}`

- **Route Name**: `projects.wbs-nodes.update`
- **Action**: `Modules\Projects\Http\Controllers\ProjectWbsController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `id`, `nodeId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Projects\Http\Requests\UpdateWbsNodeRequest`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Projects\Http\Resources\ProjectWbsNodeResource`
  - `id`: `$node->id`
  - `project_id`: `$node->project_id`
  - `parent_node_id`: `$node->parent_node_id`
  - `wbs_code`: `$node->wbs_code`
  - `title`: `$node->title`
  - `node_type`: `$node->node_type`
  - `status`: `$node->status`
  - `required_role`: `$node->required_role`
  - `planned_hours`: `(string) $node->planned_hours`
  - `actual_hours`: `(string) $node->actual_hours`
  - `planned_cost`: `(string) $node->planned_cost`
  - `actual_cost`: `(string) $node->actual_cost`
  - `planned_revenue`: `(string) $node->planned_revenue`
  - `start_date`: `$node->start_date?->toDateString()`
  - `end_date`: `$node->end_date?->toDateString()`
  - `percent_complete`: `(string) $node->percent_complete`
  - `sort_order`: `$node->sort_order`
  - `early_start`: `$node->early_start?->toDateString()`
  - `early_finish`: `$node->early_finish?->toDateString()`
  - `late_start`: `$node->late_start?->toDateString()`
  - `late_finish`: `$node->late_finish?->toDateString()`
  - `total_float_days`: `$node->total_float_days`
  - `free_float_days`: `$node->free_float_days`
  - `is_critical`: `$node->is_critical`
  - `assigned_user_id`: `$node->assigned_user_id`
  - `cost_center_code`: `$node->cost_center_code`
  - `deliverable_notes`: `$node->deliverable_notes`
  - `is_billable_milestone`: `$node->is_billable_milestone`
  - `billing_amount`: `(string) $node->billing_amount`
  - `billing_percent`: `(string) $node->billing_percent`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', $project`
- **Service / Action Calls**: `$this->wbs->updateNode()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/projects/{id}/wbs-nodes/{nodeId}`

- **Route Name**: `projects.wbs-nodes.destroy`
- **Action**: `Modules\Projects\Http\Controllers\ProjectWbsController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `id`, `nodeId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['message' => 'WBS node deleted'])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', $project`
- **Service / Action Calls**: `$this->wbs->deleteNode()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/projects/{id}/wip-valuations`

- **Route Name**: `projects.wip-valuations.run-project`
- **Action**: `Modules\Projects\Http\Controllers\ProjectContractBillingController@wipRunProject`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:projects`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `period_end_date`
  - `valuation_method`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Projects\Http\Requests\RunProjectWipRecognitionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `project_id`: `['nullable', 'uuid', $this->tenantOwns('projects')]`
    - `period_end_date`: `['required', 'date_format:Y-m-d']`
    - `valuation_method`: `['nullable', 'string', Rule::in(BillingStatuses::WipMethods)]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $this->wipResult($this->commands->runWipRecognition(new RunProjectWipRecognitionCommand($project->id, (string) $request->input('period_end_date'), $request->input('valuation_method'), $this->actor($request))))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', $project`
- **Service / Action Calls**: `$this->commands->runWipRecognition()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

