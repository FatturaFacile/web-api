# Modulo: SOFTWARE MSP OPERATIONS

Totale endpoint: **84**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/msp/assets` | `msp.assets.index` | `Modules\SoftwareMspOperations\Http\Controllers\AssetController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp` |
| `POST` | `/api/v1/msp/assets` | `msp.assets.store` | `Modules\SoftwareMspOperations\Http\Controllers\AssetController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp` |
| `GET|HEAD` | `/api/v1/msp/assets/expiring` | `msp.assets.expiring` | `Modules\SoftwareMspOperations\Http\Controllers\AssetController@expiring` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp` |
| `GET|HEAD` | `/api/v1/msp/assets/{id}` | `msp.assets.show` | `Modules\SoftwareMspOperations\Http\Controllers\AssetController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp` |
| `PUT` | `/api/v1/msp/assets/{id}` | `msp.assets.update` | `Modules\SoftwareMspOperations\Http\Controllers\AssetController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp` |
| `DELETE` | `/api/v1/msp/assets/{id}` | `msp.assets.destroy` | `Modules\SoftwareMspOperations\Http\Controllers\AssetController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp` |
| `POST` | `/api/v1/msp/assets/{id}/links` | `msp.assets.link` | `Modules\SoftwareMspOperations\Http\Controllers\AssetController@link` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp` |
| `DELETE` | `/api/v1/msp/assets/{id}/links/{type}/{linkedId}` | `msp.assets.unlink` | `Modules\SoftwareMspOperations\Http\Controllers\AssetController@unlink` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp` |
| `POST` | `/api/v1/msp/assets/{id}/transition` | `msp.assets.transition` | `Modules\SoftwareMspOperations\Http\Controllers\AssetController@transition` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp` |
| `POST` | `/api/v1/msp/billing/generate-recurring` | `msp.billing.generate` | `Modules\SoftwareMspOperations\Http\Controllers\BillingController@generate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp` |
| `POST` | `/api/v1/msp/billing/invoices` | `msp.billing.invoice` | `Modules\SoftwareMspOperations\Http\Controllers\BillingController@invoice` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp` |
| `GET|HEAD` | `/api/v1/msp/billing/lines` | `msp.billing.lines` | `Modules\SoftwareMspOperations\Http\Controllers\BillingController@lines` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp` |
| `GET|HEAD` | `/api/v1/msp/billing/pending-lines` | `msp.billing.pending` | `Modules\SoftwareMspOperations\Http\Controllers\BillingController@pending` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp` |
| `GET|HEAD` | `/api/v1/msp/cloud-subscriptions` | `msp.cloud.index` | `Modules\SoftwareMspOperations\Http\Controllers\CloudSubscriptionController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp` |
| `POST` | `/api/v1/msp/cloud-subscriptions` | `msp.cloud.store` | `Modules\SoftwareMspOperations\Http\Controllers\CloudSubscriptionController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp` |
| `GET|HEAD` | `/api/v1/msp/cloud-subscriptions/{id}` | `msp.cloud.show` | `Modules\SoftwareMspOperations\Http\Controllers\CloudSubscriptionController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp` |
| `PUT` | `/api/v1/msp/cloud-subscriptions/{id}` | `msp.cloud.update` | `Modules\SoftwareMspOperations\Http\Controllers\CloudSubscriptionController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp` |
| `POST` | `/api/v1/msp/cloud-subscriptions/{id}/cancel` | `msp.cloud.cancel` | `Modules\SoftwareMspOperations\Http\Controllers\CloudSubscriptionController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp` |
| `POST` | `/api/v1/msp/cloud-subscriptions/{id}/seat-changes` | `msp.cloud.change` | `Modules\SoftwareMspOperations\Http\Controllers\CloudSubscriptionController@change` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp` |
| `GET|HEAD` | `/api/v1/msp/cloud-subscriptions/{id}/seat-events` | `msp.cloud.events` | `Modules\SoftwareMspOperations\Http\Controllers\CloudSubscriptionController@events` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp` |
| `GET|HEAD` | `/api/v1/msp/cloud-subscriptions/{id}/seat-preview` | `msp.cloud.preview` | `Modules\SoftwareMspOperations\Http\Controllers\CloudSubscriptionController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp` |
| `GET|HEAD` | `/api/v1/msp/contracts` | `msp.contracts.index` | `Modules\SoftwareMspOperations\Http\Controllers\ContractController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp` |
| `POST` | `/api/v1/msp/contracts` | `msp.contracts.store` | `Modules\SoftwareMspOperations\Http\Controllers\ContractController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp` |
| `GET|HEAD` | `/api/v1/msp/contracts/{id}` | `msp.contracts.show` | `Modules\SoftwareMspOperations\Http\Controllers\ContractController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp` |
| `PUT` | `/api/v1/msp/contracts/{id}` | `msp.contracts.update` | `Modules\SoftwareMspOperations\Http\Controllers\ContractController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp` |
| `DELETE` | `/api/v1/msp/contracts/{id}` | `msp.contracts.destroy` | `Modules\SoftwareMspOperations\Http\Controllers\ContractController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp` |
| `POST` | `/api/v1/msp/contracts/{id}/activate` | `msp.contracts.activate` | `Modules\SoftwareMspOperations\Http\Controllers\ContractController@activate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp` |
| `POST` | `/api/v1/msp/contracts/{id}/adjustments` | `msp.contracts.adjust` | `Modules\SoftwareMspOperations\Http\Controllers\ContractController@adjust` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp` |
| `POST` | `/api/v1/msp/contracts/{id}/cancel` | `msp.contracts.cancel` | `Modules\SoftwareMspOperations\Http\Controllers\ContractController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp` |
| `GET|HEAD` | `/api/v1/msp/contracts/{id}/deduction-preview` | `msp.contracts.deduction-preview` | `Modules\SoftwareMspOperations\Http\Controllers\ContractController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp` |
| `GET|HEAD` | `/api/v1/msp/contracts/{id}/ledger` | `msp.contracts.ledger` | `Modules\SoftwareMspOperations\Http\Controllers\ContractController@ledger` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp` |
| `POST` | `/api/v1/msp/contracts/{id}/renew` | `msp.contracts.renew` | `Modules\SoftwareMspOperations\Http\Controllers\ContractController@renew` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp` |
| `GET|HEAD` | `/api/v1/msp/contracts/{id}/renewal-preview` | `msp.contracts.renewal-preview` | `Modules\SoftwareMspOperations\Http\Controllers\ContractController@renewalPreview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp` |
| `POST` | `/api/v1/msp/contracts/{id}/renewal-proposals` | `msp.contracts.renewal-propose` | `Modules\SoftwareMspOperations\Http\Controllers\ContractController@propose` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp` |
| `POST` | `/api/v1/msp/contracts/{id}/top-ups` | `msp.contracts.top-up` | `Modules\SoftwareMspOperations\Http\Controllers\ContractController@topUp` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp` |
| `GET|HEAD` | `/api/v1/msp/dashboard` | `msp.dashboard` | `Modules\SoftwareMspOperations\Http\Controllers\DashboardController@dashboard` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp` |
| `POST` | `/api/v1/msp/deductions/{id}/reverse` | `msp.deductions.reverse` | `Modules\SoftwareMspOperations\Http\Controllers\ContractController@reverse` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp` |
| `GET|HEAD` | `/api/v1/msp/distributor-invoices` | `msp.distributor.index` | `Modules\SoftwareMspOperations\Http\Controllers\DistributorController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp` |
| `POST` | `/api/v1/msp/distributor-invoices` | `msp.distributor.store` | `Modules\SoftwareMspOperations\Http\Controllers\DistributorController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp` |
| `GET|HEAD` | `/api/v1/msp/distributor-invoices/{id}` | `msp.distributor.show` | `Modules\SoftwareMspOperations\Http\Controllers\DistributorController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp` |
| `DELETE` | `/api/v1/msp/distributor-invoices/{id}` | `msp.distributor.destroy` | `Modules\SoftwareMspOperations\Http\Controllers\DistributorController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp` |
| `PUT` | `/api/v1/msp/distributor-lines/{id}` | `msp.distributor.map-line` | `Modules\SoftwareMspOperations\Http\Controllers\DistributorController@mapLine` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp` |
| `GET|HEAD` | `/api/v1/msp/kpis/history` | `msp.kpis.history` | `Modules\SoftwareMspOperations\Http\Controllers\DashboardController@history` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp` |
| `POST` | `/api/v1/msp/kpis/snapshot` | `msp.kpis.snapshot` | `Modules\SoftwareMspOperations\Http\Controllers\DashboardController@snapshot` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp` |
| `POST` | `/api/v1/msp/reconciliation/findings/{id}/fix` | `msp.reconciliation.fix` | `Modules\SoftwareMspOperations\Http\Controllers\DistributorController@fix` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp` |
| `GET|HEAD` | `/api/v1/msp/reconciliation/runs` | `msp.reconciliation.runs` | `Modules\SoftwareMspOperations\Http\Controllers\DistributorController@runs` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp` |
| `POST` | `/api/v1/msp/reconciliation/runs` | `msp.reconciliation.run` | `Modules\SoftwareMspOperations\Http\Controllers\DistributorController@run` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp` |
| `GET|HEAD` | `/api/v1/msp/reconciliation/runs/{id}` | `msp.reconciliation.show` | `Modules\SoftwareMspOperations\Http\Controllers\DistributorController@showRun` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp` |
| `GET|HEAD` | `/api/v1/msp/release-notes` | `msp.release-notes.index` | `Modules\SoftwareMspOperations\Http\Controllers\ReleaseNoteController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp` |
| `POST` | `/api/v1/msp/release-notes` | `msp.release-notes.store` | `Modules\SoftwareMspOperations\Http\Controllers\ReleaseNoteController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp` |
| `PUT` | `/api/v1/msp/release-notes/{id}` | `msp.release-notes.update` | `Modules\SoftwareMspOperations\Http\Controllers\ReleaseNoteController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp` |
| `DELETE` | `/api/v1/msp/release-notes/{id}` | `msp.release-notes.destroy` | `Modules\SoftwareMspOperations\Http\Controllers\ReleaseNoteController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp` |
| `POST` | `/api/v1/msp/release-notes/{id}/publish` | `msp.release-notes.publish` | `Modules\SoftwareMspOperations\Http\Controllers\ReleaseNoteController@publish` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp` |
| `GET|HEAD` | `/api/v1/msp/renewal-proposals` | `msp.renewal-proposals.index` | `Modules\SoftwareMspOperations\Http\Controllers\ContractController@proposals` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp` |
| `GET|HEAD` | `/api/v1/msp/seat-events` | `msp.seat-events.index` | `Modules\SoftwareMspOperations\Http\Controllers\CloudSubscriptionController@allEvents` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp` |
| `POST` | `/api/v1/msp/seat-events/{id}/approve` | `msp.seat-events.approve` | `Modules\SoftwareMspOperations\Http\Controllers\CloudSubscriptionController@approve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp` |
| `POST` | `/api/v1/msp/seat-events/{id}/reject` | `msp.seat-events.reject` | `Modules\SoftwareMspOperations\Http\Controllers\CloudSubscriptionController@reject` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp` |
| `GET|HEAD` | `/api/v1/msp/sla-matrices` | `msp.sla-matrices.index` | `Modules\SoftwareMspOperations\Http\Controllers\SlaController@matrices` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp` |
| `POST` | `/api/v1/msp/sla-matrices` | `msp.sla-matrices.store` | `Modules\SoftwareMspOperations\Http\Controllers\SlaController@storeMatrix` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp` |
| `GET|HEAD` | `/api/v1/msp/sla-matrices/{id}` | `msp.sla-matrices.show` | `Modules\SoftwareMspOperations\Http\Controllers\SlaController@showMatrix` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp` |
| `PUT` | `/api/v1/msp/sla-matrices/{id}` | `msp.sla-matrices.update` | `Modules\SoftwareMspOperations\Http\Controllers\SlaController@updateMatrix` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp` |
| `DELETE` | `/api/v1/msp/sla-matrices/{id}` | `msp.sla-matrices.destroy` | `Modules\SoftwareMspOperations\Http\Controllers\SlaController@destroyMatrix` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp` |
| `GET|HEAD` | `/api/v1/msp/sla/credits` | `msp.sla.credits.index` | `Modules\SoftwareMspOperations\Http\Controllers\SlaController@credits` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp` |
| `POST` | `/api/v1/msp/sla/credits/compute` | `msp.sla.credits.compute` | `Modules\SoftwareMspOperations\Http\Controllers\SlaController@computeCredit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp` |
| `POST` | `/api/v1/msp/sla/credits/{id}/apply` | `msp.sla.credits.apply` | `Modules\SoftwareMspOperations\Http\Controllers\SlaController@applyCredit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp` |
| `POST` | `/api/v1/msp/sla/credits/{id}/waive` | `msp.sla.credits.waive` | `Modules\SoftwareMspOperations\Http\Controllers\SlaController@waiveCredit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp` |
| `POST` | `/api/v1/msp/sla/scan` | `msp.sla.scan` | `Modules\SoftwareMspOperations\Http\Controllers\SlaController@scan` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp` |
| `GET|HEAD` | `/api/v1/msp/sla/tickets` | `msp.sla.tickets.index` | `Modules\SoftwareMspOperations\Http\Controllers\SlaController@timers` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp` |
| `GET|HEAD` | `/api/v1/msp/sla/tickets/by-ticket/{ticketId}` | `msp.sla.tickets.show` | `Modules\SoftwareMspOperations\Http\Controllers\SlaController@timerOfTicket` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp` |
| `GET|HEAD` | `/api/v1/msp/tickets/{ticketId}` | `msp.tickets.show` | `Modules\SoftwareMspOperations\Http\Controllers\TicketIntegrationController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp` |
| `PUT` | `/api/v1/msp/tickets/{ticketId}/assets` | `msp.tickets.assets` | `Modules\SoftwareMspOperations\Http\Controllers\TicketIntegrationController@syncAssets` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp` |
| `GET|HEAD` | `/api/v1/msp/tickets/{ticketId}/deduction-preview` | `msp.tickets.deduction-preview` | `Modules\SoftwareMspOperations\Http\Controllers\TicketIntegrationController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp` |
| `GET|HEAD` | `/api/v1/portal/msp/assets` | `msp.portal.assets` | `Modules\SoftwareMspOperations\Http\Controllers\PortalController@assets` | `api, App\Http\Middleware\EnsurePortalSession, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1` |
| `GET|HEAD` | `/api/v1/portal/msp/cloud-subscriptions` | `msp.portal.subscriptions` | `Modules\SoftwareMspOperations\Http\Controllers\PortalController@subscriptions` | `api, App\Http\Middleware\EnsurePortalSession, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1` |
| `GET|HEAD` | `/api/v1/portal/msp/cloud-subscriptions/{id}/seat-preview` | `msp.portal.seat-preview` | `Modules\SoftwareMspOperations\Http\Controllers\PortalController@seatPreview` | `api, App\Http\Middleware\EnsurePortalSession, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1` |
| `POST` | `/api/v1/portal/msp/cloud-subscriptions/{id}/seat-requests` | `msp.portal.seat-request` | `Modules\SoftwareMspOperations\Http\Controllers\PortalController@requestSeats` | `api, App\Http\Middleware\EnsurePortalSession, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1` |
| `GET|HEAD` | `/api/v1/portal/msp/contracts/{id}/ledger` | `msp.portal.ledger` | `Modules\SoftwareMspOperations\Http\Controllers\PortalController@ledger` | `api, App\Http\Middleware\EnsurePortalSession, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1` |
| `GET|HEAD` | `/api/v1/portal/msp/overview` | `msp.portal.overview` | `Modules\SoftwareMspOperations\Http\Controllers\PortalController@overview` | `api, App\Http\Middleware\EnsurePortalSession, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1` |
| `GET|HEAD` | `/api/v1/portal/msp/release-notes` | `msp.portal.release-notes` | `Modules\SoftwareMspOperations\Http\Controllers\PortalController@releaseNotes` | `api, App\Http\Middleware\EnsurePortalSession, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1` |
| `GET|HEAD` | `/api/v1/portal/msp/release-notes/{id}/download` | `msp.portal.release-note-download` | `Modules\SoftwareMspOperations\Http\Controllers\PortalController@download` | `api, App\Http\Middleware\EnsurePortalSession, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1` |
| `GET|HEAD` | `/api/v1/portal/msp/seat-requests` | `msp.portal.seat-requests` | `Modules\SoftwareMspOperations\Http\Controllers\PortalController@seatRequests` | `api, App\Http\Middleware\EnsurePortalSession, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1` |
| `POST` | `/api/v1/portal/msp/seat-requests/{id}/approve` | `msp.portal.seat-approve` | `Modules\SoftwareMspOperations\Http\Controllers\PortalController@approve` | `api, App\Http\Middleware\EnsurePortalSession, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1` |
| `POST` | `/api/v1/portal/msp/seat-requests/{id}/reject` | `msp.portal.seat-reject` | `Modules\SoftwareMspOperations\Http\Controllers\PortalController@reject` | `api, App\Http\Middleware\EnsurePortalSession, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1` |
| `POST` | `/api/v1/portal/msp/tickets` | `msp.portal.tickets` | `Modules\SoftwareMspOperations\Http\Controllers\PortalController@openTicket` | `api, App\Http\Middleware\EnsurePortalSession, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/msp/assets`

- **Route Name**: `msp.assets.index`
- **Action**: `Modules\SoftwareMspOperations\Http\Controllers\AssetController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\SoftwareMspOperations\Http\Resources\AssetResource`
  - `id`: `$this->id`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `ContactName::of($this->customer)`
  - `asset_tag`: `$this->asset_tag`
  - `name`: `$this->name`
  - `asset_type`: `$this->asset_type->value`
  - `status`: `$this->status->value`
  - `criticality`: `$this->criticality->value`
  - `manufacturer`: `$this->manufacturer`
  - `model`: `$this->model`
  - `serial_number`: `$this->serial_number`
  - `hostname`: `$this->hostname`
  - `ip_address`: `$this->ip_address`
  - `location`: `$this->location`
  - `purchased_on`: `$this->purchased_on?->toDateString()`
  - `warranty_expires_on`: `$this->warranty_expires_on?->toDateString()`
  - `maintenance_expires_on`: `$this->maintenance_expires_on?->toDateString()`
  - `warranty_state`: `$coverage['warranty_state']->value`
  - `maintenance_state`: `$coverage['maintenance_state']->value`
  - `coverage_state`: `$coverage['coverage_state']->value`
  - `days_to_warranty_expiry`: `$coverage['days_to_warranty_expiry']`
  - `custom_attributes`: `(object) ($this->custom_attributes ?? [])`
  - `notes`: `$this->notes`
  - `tickets_count`: `(int) ($this->resource->getAttribute('tickets_count') ?? 0)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/msp/assets`

- **Route Name**: `msp.assets.store`
- **Action**: `Modules\SoftwareMspOperations\Http\Controllers\AssetController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SoftwareMspOperations\Http\Requests\SaveAssetRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `customer_id`: `[$required, 'uuid', $this->inTenant('contacts')]`
    - `asset_tag`: `['nullable', 'string', 'max:60', Rule::unique('customer_it_assets', 'asset_tag')->where('tenant_id', $this->tenantId())->ignore($this->route('id'))]`
    - `name`: `[$required, 'string', 'max:200']`
    - `asset_type`: `[$required, Rule::enum(AssetType::class)]`
    - `status`: `[$this->isMethod('POST') ? 'nullable' : 'prohibited', Rule::enum(AssetStatus::class)]`
    - `criticality`: `['nullable', Rule::enum(Criticality::class)]`
    - `manufacturer`: `['nullable', 'string', 'max:120']`
    - `model`: `['nullable', 'string', 'max:120']`
    - `serial_number`: `['nullable', 'string', 'max:120']`
    - `hostname`: `['nullable', 'string', 'max:160']`
    - `ip_address`: `['nullable', 'string', 'max:64']`
    - `location`: `['nullable', 'string', 'max:200']`
    - `purchased_on`: `['nullable', 'date']`
    - `warranty_expires_on`: `['nullable', 'date']`
    - `maintenance_expires_on`: `['nullable', 'date']`
    - `custom_attributes`: `['nullable', 'array', 'max:50']`
    - `custom_attributes.*`: `['nullable', Rule::anyOf([['string', 'max:1000'], ['numeric'], ['boolean']])]`
    - `notes`: `['nullable', 'string', 'max:5000']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\SoftwareMspOperations\Http\Resources\AssetResource`
  - `id`: `$this->id`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `ContactName::of($this->customer)`
  - `asset_tag`: `$this->asset_tag`
  - `name`: `$this->name`
  - `asset_type`: `$this->asset_type->value`
  - `status`: `$this->status->value`
  - `criticality`: `$this->criticality->value`
  - `manufacturer`: `$this->manufacturer`
  - `model`: `$this->model`
  - `serial_number`: `$this->serial_number`
  - `hostname`: `$this->hostname`
  - `ip_address`: `$this->ip_address`
  - `location`: `$this->location`
  - `purchased_on`: `$this->purchased_on?->toDateString()`
  - `warranty_expires_on`: `$this->warranty_expires_on?->toDateString()`
  - `maintenance_expires_on`: `$this->maintenance_expires_on?->toDateString()`
  - `warranty_state`: `$coverage['warranty_state']->value`
  - `maintenance_state`: `$coverage['maintenance_state']->value`
  - `coverage_state`: `$coverage['coverage_state']->value`
  - `days_to_warranty_expiry`: `$coverage['days_to_warranty_expiry']`
  - `custom_attributes`: `(object) ($this->custom_attributes ?? [])`
  - `notes`: `$this->notes`
  - `tickets_count`: `(int) ($this->resource->getAttribute('tickets_count') ?? 0)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/msp/assets/expiring`

- **Route Name**: `msp.assets.expiring`
- **Action**: `Modules\SoftwareMspOperations\Http\Controllers\AssetController@expiring`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `days`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\SoftwareMspOperations\Http\Resources\AssetResource`
  - `id`: `$this->id`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `ContactName::of($this->customer)`
  - `asset_tag`: `$this->asset_tag`
  - `name`: `$this->name`
  - `asset_type`: `$this->asset_type->value`
  - `status`: `$this->status->value`
  - `criticality`: `$this->criticality->value`
  - `manufacturer`: `$this->manufacturer`
  - `model`: `$this->model`
  - `serial_number`: `$this->serial_number`
  - `hostname`: `$this->hostname`
  - `ip_address`: `$this->ip_address`
  - `location`: `$this->location`
  - `purchased_on`: `$this->purchased_on?->toDateString()`
  - `warranty_expires_on`: `$this->warranty_expires_on?->toDateString()`
  - `maintenance_expires_on`: `$this->maintenance_expires_on?->toDateString()`
  - `warranty_state`: `$coverage['warranty_state']->value`
  - `maintenance_state`: `$coverage['maintenance_state']->value`
  - `coverage_state`: `$coverage['coverage_state']->value`
  - `days_to_warranty_expiry`: `$coverage['days_to_warranty_expiry']`
  - `custom_attributes`: `(object) ($this->custom_attributes ?? [])`
  - `notes`: `$this->notes`
  - `tickets_count`: `(int) ($this->resource->getAttribute('tickets_count') ?? 0)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/msp/assets/{id}`

- **Route Name**: `msp.assets.show`
- **Action**: `Modules\SoftwareMspOperations\Http\Controllers\AssetController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($this->detail($assets, $assets->find($id)), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/msp/assets/{id}`

- **Route Name**: `msp.assets.update`
- **Action**: `Modules\SoftwareMspOperations\Http\Controllers\AssetController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SoftwareMspOperations\Http\Requests\SaveAssetRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `customer_id`: `[$required, 'uuid', $this->inTenant('contacts')]`
    - `asset_tag`: `['nullable', 'string', 'max:60', Rule::unique('customer_it_assets', 'asset_tag')->where('tenant_id', $this->tenantId())->ignore($this->route('id'))]`
    - `name`: `[$required, 'string', 'max:200']`
    - `asset_type`: `[$required, Rule::enum(AssetType::class)]`
    - `status`: `[$this->isMethod('POST') ? 'nullable' : 'prohibited', Rule::enum(AssetStatus::class)]`
    - `criticality`: `['nullable', Rule::enum(Criticality::class)]`
    - `manufacturer`: `['nullable', 'string', 'max:120']`
    - `model`: `['nullable', 'string', 'max:120']`
    - `serial_number`: `['nullable', 'string', 'max:120']`
    - `hostname`: `['nullable', 'string', 'max:160']`
    - `ip_address`: `['nullable', 'string', 'max:64']`
    - `location`: `['nullable', 'string', 'max:200']`
    - `purchased_on`: `['nullable', 'date']`
    - `warranty_expires_on`: `['nullable', 'date']`
    - `maintenance_expires_on`: `['nullable', 'date']`
    - `custom_attributes`: `['nullable', 'array', 'max:50']`
    - `custom_attributes.*`: `['nullable', Rule::anyOf([['string', 'max:1000'], ['numeric'], ['boolean']])]`
    - `notes`: `['nullable', 'string', 'max:5000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SoftwareMspOperations\Http\Resources\AssetResource`
  - `id`: `$this->id`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `ContactName::of($this->customer)`
  - `asset_tag`: `$this->asset_tag`
  - `name`: `$this->name`
  - `asset_type`: `$this->asset_type->value`
  - `status`: `$this->status->value`
  - `criticality`: `$this->criticality->value`
  - `manufacturer`: `$this->manufacturer`
  - `model`: `$this->model`
  - `serial_number`: `$this->serial_number`
  - `hostname`: `$this->hostname`
  - `ip_address`: `$this->ip_address`
  - `location`: `$this->location`
  - `purchased_on`: `$this->purchased_on?->toDateString()`
  - `warranty_expires_on`: `$this->warranty_expires_on?->toDateString()`
  - `maintenance_expires_on`: `$this->maintenance_expires_on?->toDateString()`
  - `warranty_state`: `$coverage['warranty_state']->value`
  - `maintenance_state`: `$coverage['maintenance_state']->value`
  - `coverage_state`: `$coverage['coverage_state']->value`
  - `days_to_warranty_expiry`: `$coverage['days_to_warranty_expiry']`
  - `custom_attributes`: `(object) ($this->custom_attributes ?? [])`
  - `notes`: `$this->notes`
  - `tickets_count`: `(int) ($this->resource->getAttribute('tickets_count') ?? 0)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/msp/assets/{id}`

- **Route Name**: `msp.assets.destroy`
- **Action**: `Modules\SoftwareMspOperations\Http\Controllers\AssetController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('asset_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/msp/assets/{id}/links`

- **Route Name**: `msp.assets.link`
- **Action**: `Modules\SoftwareMspOperations\Http\Controllers\AssetController@link`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SoftwareMspOperations\Http\Requests\LinkAssetRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `type`: `['required', Rule::in(['ticket', 'contract'])]`
    - `id`: `['required', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($this->detail($assets, $assets->find($id)), $this->message('asset_linked'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/msp/assets/{id}/links/{type}/{linkedId}`

- **Route Name**: `msp.assets.unlink`
- **Action**: `Modules\SoftwareMspOperations\Http\Controllers\AssetController@unlink`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp`

#### Parametri di Route e Query String
- **Route Params**: `id`, `type`, `linkedId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($this->detail($assets, $assets->find($id)), $this->message('asset_unlinked'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/msp/assets/{id}/transition`

- **Route Name**: `msp.assets.transition`
- **Action**: `Modules\SoftwareMspOperations\Http\Controllers\AssetController@transition`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SoftwareMspOperations\Http\Requests\TransitionAssetRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `status`: `['required', Rule::enum(AssetStatus::class)]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SoftwareMspOperations\Http\Resources\AssetResource`
  - `id`: `$this->id`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `ContactName::of($this->customer)`
  - `asset_tag`: `$this->asset_tag`
  - `name`: `$this->name`
  - `asset_type`: `$this->asset_type->value`
  - `status`: `$this->status->value`
  - `criticality`: `$this->criticality->value`
  - `manufacturer`: `$this->manufacturer`
  - `model`: `$this->model`
  - `serial_number`: `$this->serial_number`
  - `hostname`: `$this->hostname`
  - `ip_address`: `$this->ip_address`
  - `location`: `$this->location`
  - `purchased_on`: `$this->purchased_on?->toDateString()`
  - `warranty_expires_on`: `$this->warranty_expires_on?->toDateString()`
  - `maintenance_expires_on`: `$this->maintenance_expires_on?->toDateString()`
  - `warranty_state`: `$coverage['warranty_state']->value`
  - `maintenance_state`: `$coverage['maintenance_state']->value`
  - `coverage_state`: `$coverage['coverage_state']->value`
  - `days_to_warranty_expiry`: `$coverage['days_to_warranty_expiry']`
  - `custom_attributes`: `(object) ($this->custom_attributes ?? [])`
  - `notes`: `$this->notes`
  - `tickets_count`: `(int) ($this->resource->getAttribute('tickets_count') ?? 0)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/msp/billing/generate-recurring`

- **Route Name**: `msp.billing.generate`
- **Action**: `Modules\SoftwareMspOperations\Http\Controllers\BillingController@generate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SoftwareMspOperations\Http\Requests\GenerateRecurringRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `as_of`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(['staged' => $staged], $this->message('recurring_staged'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/msp/billing/invoices`

- **Route Name**: `msp.billing.invoice`
- **Action**: `Modules\SoftwareMspOperations\Http\Controllers\BillingController@invoice`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SoftwareMspOperations\Http\Requests\InvoiceLinesRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `customer_id`: `['required', 'uuid', $this->inTenant('contacts')]`
    - `line_ids`: `['nullable', 'array']`
    - `line_ids.*`: `['uuid', $this->inTenant('msp_billing_lines')]`

#### Response Schema (Status: 201, 401, 403, 422)
- **Inline Response**: `createdResponse($billing->invoiceCustomer((string) $data['customer_id'], $data['line_ids'] ?? null, $this->userId()), $this->message('invoice_drafted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/msp/billing/lines`

- **Route Name**: `msp.billing.lines`
- **Action**: `Modules\SoftwareMspOperations\Http\Controllers\BillingController@lines`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\SoftwareMspOperations\Http\Resources\BillingLineResource`
  - `id`: `$this->id`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `ContactName::of($this->customer)`
  - `cloud_subscription_id`: `$this->cloud_subscription_id`
  - `msp_contract_id`: `$this->msp_contract_id`
  - `kind`: `$this->kind->value`
  - `status`: `$this->status->value`
  - `description`: `$this->description`
  - `quantity`: `(float) $this->getRawOriginal('quantity')`
  - `unit_price`: `(float) $this->getRawOriginal('unit_price')`
  - `tax_rate`: `(float) $this->getRawOriginal('tax_rate')`
  - `net_amount`: `(float) $this->getRawOriginal('net_amount')`
  - `currency`: `$this->currency`
  - `period_start`: `$this->period_start?->toDateString()`
  - `period_end`: `$this->period_end?->toDateString()`
  - `invoice_id`: `$this->invoice_id`
  - `invoiced_at`: `$this->invoiced_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/msp/billing/pending-lines`

- **Route Name**: `msp.billing.pending`
- **Action**: `Modules\SoftwareMspOperations\Http\Controllers\BillingController@pending`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\SoftwareMspOperations\Http\Resources\BillingLineResource`
  - `id`: `$this->id`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `ContactName::of($this->customer)`
  - `cloud_subscription_id`: `$this->cloud_subscription_id`
  - `msp_contract_id`: `$this->msp_contract_id`
  - `kind`: `$this->kind->value`
  - `status`: `$this->status->value`
  - `description`: `$this->description`
  - `quantity`: `(float) $this->getRawOriginal('quantity')`
  - `unit_price`: `(float) $this->getRawOriginal('unit_price')`
  - `tax_rate`: `(float) $this->getRawOriginal('tax_rate')`
  - `net_amount`: `(float) $this->getRawOriginal('net_amount')`
  - `currency`: `$this->currency`
  - `period_start`: `$this->period_start?->toDateString()`
  - `period_end`: `$this->period_end?->toDateString()`
  - `invoice_id`: `$this->invoice_id`
  - `invoiced_at`: `$this->invoiced_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/msp/cloud-subscriptions`

- **Route Name**: `msp.cloud.index`
- **Action**: `Modules\SoftwareMspOperations\Http\Controllers\CloudSubscriptionController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\SoftwareMspOperations\Http\Resources\CloudSubscriptionResource`
  - `id`: `$this->id`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `ContactName::of($this->customer)`
  - `msp_contract_id`: `$this->msp_contract_id`
  - `subscription_id`: `$this->subscription_id`
  - `vendor`: `$this->vendor->value`
  - `sku`: `$this->sku`
  - `product_name`: `$this->product_name`
  - `distributor_ref`: `$this->distributor_ref`
  - `unit`: `$this->unit->value`
  - `quantity`: `(float) $quantity`
  - `unit_price`: `(float) $price`
  - `unit_cost`: `(float) $cost`
  - `margin_percent`: `Decimal::isPositive($price) ? (float) Decimal::round(Decimal::mul(Decimal::div(Decimal::sub($price, $cost, 8), $price, 8), '100', 6), 2) : 0.0`
  - `billing_cycle`: `$this->billing_cycle->value`
  - `billing_anchor`: `$this->billing_anchor->toDateString()`
  - `status`: `$this->status->value`
  - `started_on`: `$this->started_on->toDateString()`
  - `ended_on`: `$this->ended_on?->toDateString()`
  - `billed_through`: `$this->billed_through?->toDateString()`
  - `currency`: `$this->currency`
  - `tax_rate`: `(float) $this->getRawOriginal('tax_rate')`
  - `current_period`: `app(CloudSubscriptionService::class)->currentPeriod($this->resource)`
  - `monthly_equivalent`: `(float) Decimal::money(Decimal::div(Decimal::mul($quantity, $price, 8), (string) $months, 8))`
  - `pending_events`: `(int) ($this->resource->getAttribute('pending_events') ?? 0)`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/msp/cloud-subscriptions`

- **Route Name**: `msp.cloud.store`
- **Action**: `Modules\SoftwareMspOperations\Http\Controllers\CloudSubscriptionController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SoftwareMspOperations\Http\Requests\SaveCloudSubscriptionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `customer_id`: `[$required, 'uuid', $this->inTenant('contacts')]`
    - `msp_contract_id`: `['nullable', 'uuid', $this->inTenant('msp_contracts')]`
    - `subscription_id`: `['nullable', 'uuid']`
    - `vendor`: `[$required, Rule::enum(CloudVendor::class)]`
    - `sku`: `[$required, 'string', 'max:120']`
    - `product_name`: `[$required, 'string', 'max:200']`
    - `distributor_ref`: `['nullable', 'string', 'max:160']`
    - `unit`: `[$required, Rule::enum(LicenseUnit::class)]`
    - `quantity`: `[$create ? 'required' : 'prohibited', 'numeric', 'min:0', 'max:1000000']`
    - `unit_price`: `[$required, 'numeric', 'min:0', 'max:10000000']`
    - `unit_cost`: `[$required, 'numeric', 'min:0', 'max:10000000']`
    - `billing_cycle`: `[$required, Rule::enum(BillingCycle::class)]`
    - `billing_anchor`: `[$create ? 'nullable' : 'prohibited', 'date']`
    - `started_on`: `[$create ? 'required' : 'prohibited', 'date']`
    - `currency`: `['nullable', 'string', Rule::in(['EUR', 'CHF'])]`
    - `tax_rate`: `['nullable', 'numeric', 'between:0,100']`
    - `notes`: `['nullable', 'string', 'max:5000']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\SoftwareMspOperations\Http\Resources\CloudSubscriptionResource`
  - `id`: `$this->id`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `ContactName::of($this->customer)`
  - `msp_contract_id`: `$this->msp_contract_id`
  - `subscription_id`: `$this->subscription_id`
  - `vendor`: `$this->vendor->value`
  - `sku`: `$this->sku`
  - `product_name`: `$this->product_name`
  - `distributor_ref`: `$this->distributor_ref`
  - `unit`: `$this->unit->value`
  - `quantity`: `(float) $quantity`
  - `unit_price`: `(float) $price`
  - `unit_cost`: `(float) $cost`
  - `margin_percent`: `Decimal::isPositive($price) ? (float) Decimal::round(Decimal::mul(Decimal::div(Decimal::sub($price, $cost, 8), $price, 8), '100', 6), 2) : 0.0`
  - `billing_cycle`: `$this->billing_cycle->value`
  - `billing_anchor`: `$this->billing_anchor->toDateString()`
  - `status`: `$this->status->value`
  - `started_on`: `$this->started_on->toDateString()`
  - `ended_on`: `$this->ended_on?->toDateString()`
  - `billed_through`: `$this->billed_through?->toDateString()`
  - `currency`: `$this->currency`
  - `tax_rate`: `(float) $this->getRawOriginal('tax_rate')`
  - `current_period`: `app(CloudSubscriptionService::class)->currentPeriod($this->resource)`
  - `monthly_equivalent`: `(float) Decimal::money(Decimal::div(Decimal::mul($quantity, $price, 8), (string) $months, 8))`
  - `pending_events`: `(int) ($this->resource->getAttribute('pending_events') ?? 0)`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/msp/cloud-subscriptions/{id}`

- **Route Name**: `msp.cloud.show`
- **Action**: `Modules\SoftwareMspOperations\Http\Controllers\CloudSubscriptionController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\SoftwareMspOperations\Http\Resources\CloudSubscriptionResource`
  - `id`: `$this->id`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `ContactName::of($this->customer)`
  - `msp_contract_id`: `$this->msp_contract_id`
  - `subscription_id`: `$this->subscription_id`
  - `vendor`: `$this->vendor->value`
  - `sku`: `$this->sku`
  - `product_name`: `$this->product_name`
  - `distributor_ref`: `$this->distributor_ref`
  - `unit`: `$this->unit->value`
  - `quantity`: `(float) $quantity`
  - `unit_price`: `(float) $price`
  - `unit_cost`: `(float) $cost`
  - `margin_percent`: `Decimal::isPositive($price) ? (float) Decimal::round(Decimal::mul(Decimal::div(Decimal::sub($price, $cost, 8), $price, 8), '100', 6), 2) : 0.0`
  - `billing_cycle`: `$this->billing_cycle->value`
  - `billing_anchor`: `$this->billing_anchor->toDateString()`
  - `status`: `$this->status->value`
  - `started_on`: `$this->started_on->toDateString()`
  - `ended_on`: `$this->ended_on?->toDateString()`
  - `billed_through`: `$this->billed_through?->toDateString()`
  - `currency`: `$this->currency`
  - `tax_rate`: `(float) $this->getRawOriginal('tax_rate')`
  - `current_period`: `app(CloudSubscriptionService::class)->currentPeriod($this->resource)`
  - `monthly_equivalent`: `(float) Decimal::money(Decimal::div(Decimal::mul($quantity, $price, 8), (string) $months, 8))`
  - `pending_events`: `(int) ($this->resource->getAttribute('pending_events') ?? 0)`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/msp/cloud-subscriptions/{id}`

- **Route Name**: `msp.cloud.update`
- **Action**: `Modules\SoftwareMspOperations\Http\Controllers\CloudSubscriptionController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SoftwareMspOperations\Http\Requests\SaveCloudSubscriptionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `customer_id`: `[$required, 'uuid', $this->inTenant('contacts')]`
    - `msp_contract_id`: `['nullable', 'uuid', $this->inTenant('msp_contracts')]`
    - `subscription_id`: `['nullable', 'uuid']`
    - `vendor`: `[$required, Rule::enum(CloudVendor::class)]`
    - `sku`: `[$required, 'string', 'max:120']`
    - `product_name`: `[$required, 'string', 'max:200']`
    - `distributor_ref`: `['nullable', 'string', 'max:160']`
    - `unit`: `[$required, Rule::enum(LicenseUnit::class)]`
    - `quantity`: `[$create ? 'required' : 'prohibited', 'numeric', 'min:0', 'max:1000000']`
    - `unit_price`: `[$required, 'numeric', 'min:0', 'max:10000000']`
    - `unit_cost`: `[$required, 'numeric', 'min:0', 'max:10000000']`
    - `billing_cycle`: `[$required, Rule::enum(BillingCycle::class)]`
    - `billing_anchor`: `[$create ? 'nullable' : 'prohibited', 'date']`
    - `started_on`: `[$create ? 'required' : 'prohibited', 'date']`
    - `currency`: `['nullable', 'string', Rule::in(['EUR', 'CHF'])]`
    - `tax_rate`: `['nullable', 'numeric', 'between:0,100']`
    - `notes`: `['nullable', 'string', 'max:5000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SoftwareMspOperations\Http\Resources\CloudSubscriptionResource`
  - `id`: `$this->id`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `ContactName::of($this->customer)`
  - `msp_contract_id`: `$this->msp_contract_id`
  - `subscription_id`: `$this->subscription_id`
  - `vendor`: `$this->vendor->value`
  - `sku`: `$this->sku`
  - `product_name`: `$this->product_name`
  - `distributor_ref`: `$this->distributor_ref`
  - `unit`: `$this->unit->value`
  - `quantity`: `(float) $quantity`
  - `unit_price`: `(float) $price`
  - `unit_cost`: `(float) $cost`
  - `margin_percent`: `Decimal::isPositive($price) ? (float) Decimal::round(Decimal::mul(Decimal::div(Decimal::sub($price, $cost, 8), $price, 8), '100', 6), 2) : 0.0`
  - `billing_cycle`: `$this->billing_cycle->value`
  - `billing_anchor`: `$this->billing_anchor->toDateString()`
  - `status`: `$this->status->value`
  - `started_on`: `$this->started_on->toDateString()`
  - `ended_on`: `$this->ended_on?->toDateString()`
  - `billed_through`: `$this->billed_through?->toDateString()`
  - `currency`: `$this->currency`
  - `tax_rate`: `(float) $this->getRawOriginal('tax_rate')`
  - `current_period`: `app(CloudSubscriptionService::class)->currentPeriod($this->resource)`
  - `monthly_equivalent`: `(float) Decimal::money(Decimal::div(Decimal::mul($quantity, $price, 8), (string) $months, 8))`
  - `pending_events`: `(int) ($this->resource->getAttribute('pending_events') ?? 0)`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/msp/cloud-subscriptions/{id}/cancel`

- **Route Name**: `msp.cloud.cancel`
- **Action**: `Modules\SoftwareMspOperations\Http\Controllers\CloudSubscriptionController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SoftwareMspOperations\Http\Requests\CancelSubscriptionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `effective_date`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SoftwareMspOperations\Http\Resources\CloudSubscriptionResource`
  - `id`: `$this->id`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `ContactName::of($this->customer)`
  - `msp_contract_id`: `$this->msp_contract_id`
  - `subscription_id`: `$this->subscription_id`
  - `vendor`: `$this->vendor->value`
  - `sku`: `$this->sku`
  - `product_name`: `$this->product_name`
  - `distributor_ref`: `$this->distributor_ref`
  - `unit`: `$this->unit->value`
  - `quantity`: `(float) $quantity`
  - `unit_price`: `(float) $price`
  - `unit_cost`: `(float) $cost`
  - `margin_percent`: `Decimal::isPositive($price) ? (float) Decimal::round(Decimal::mul(Decimal::div(Decimal::sub($price, $cost, 8), $price, 8), '100', 6), 2) : 0.0`
  - `billing_cycle`: `$this->billing_cycle->value`
  - `billing_anchor`: `$this->billing_anchor->toDateString()`
  - `status`: `$this->status->value`
  - `started_on`: `$this->started_on->toDateString()`
  - `ended_on`: `$this->ended_on?->toDateString()`
  - `billed_through`: `$this->billed_through?->toDateString()`
  - `currency`: `$this->currency`
  - `tax_rate`: `(float) $this->getRawOriginal('tax_rate')`
  - `current_period`: `app(CloudSubscriptionService::class)->currentPeriod($this->resource)`
  - `monthly_equivalent`: `(float) Decimal::money(Decimal::div(Decimal::mul($quantity, $price, 8), (string) $months, 8))`
  - `pending_events`: `(int) ($this->resource->getAttribute('pending_events') ?? 0)`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/msp/cloud-subscriptions/{id}/seat-changes`

- **Route Name**: `msp.cloud.change`
- **Action**: `Modules\SoftwareMspOperations\Http\Controllers\CloudSubscriptionController@change`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SoftwareMspOperations\Http\Requests\SeatChangeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `new_quantity`: `['required', 'numeric', 'min:0', 'max:1000000']`
    - `effective_date`: `['required', 'date']`
    - `reason`: `['nullable', 'string', 'max:1000']`
    - `requires_customer_approval`: `['nullable', 'boolean']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\SoftwareMspOperations\Http\Resources\SeatEventResource`
  - `id`: `$this->id`
  - `cloud_subscription_id`: `$this->cloud_subscription_id`
  - `event_type`: `$this->event_type->value`
  - `status`: `$this->status->value`
  - `source`: `$this->source`
  - `delta_quantity`: `(float) $this->getRawOriginal('delta_quantity')`
  - `quantity_before`: `(float) $this->getRawOriginal('quantity_before')`
  - `quantity_after`: `(float) $this->getRawOriginal('quantity_after')`
  - `effective_date`: `$this->effective_date->toDateString()`
  - `unit_price`: `(float) $this->getRawOriginal('unit_price')`
  - `period_start`: `$this->period_start?->toDateString()`
  - `period_end`: `$this->period_end?->toDateString()`
  - `period_days`: `$this->period_days`
  - `active_days`: `$this->active_days`
  - `prorata_ratio`: `(float) $this->getRawOriginal('prorata_ratio')`
  - `prorata_amount`: `(float) $this->getRawOriginal('prorata_amount')`
  - `reason`: `$this->reason`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `product_name`: `$this->subscription?->product_name`
  - `customer_name`: `ContactName::of($this->subscription?->customer)`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'subscription.customer'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/msp/cloud-subscriptions/{id}/seat-events`

- **Route Name**: `msp.cloud.events`
- **Action**: `Modules\SoftwareMspOperations\Http\Controllers\CloudSubscriptionController@events`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\SoftwareMspOperations\Http\Resources\SeatEventResource`
  - `id`: `$this->id`
  - `cloud_subscription_id`: `$this->cloud_subscription_id`
  - `event_type`: `$this->event_type->value`
  - `status`: `$this->status->value`
  - `source`: `$this->source`
  - `delta_quantity`: `(float) $this->getRawOriginal('delta_quantity')`
  - `quantity_before`: `(float) $this->getRawOriginal('quantity_before')`
  - `quantity_after`: `(float) $this->getRawOriginal('quantity_after')`
  - `effective_date`: `$this->effective_date->toDateString()`
  - `unit_price`: `(float) $this->getRawOriginal('unit_price')`
  - `period_start`: `$this->period_start?->toDateString()`
  - `period_end`: `$this->period_end?->toDateString()`
  - `period_days`: `$this->period_days`
  - `active_days`: `$this->active_days`
  - `prorata_ratio`: `(float) $this->getRawOriginal('prorata_ratio')`
  - `prorata_amount`: `(float) $this->getRawOriginal('prorata_amount')`
  - `reason`: `$this->reason`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `product_name`: `$this->subscription?->product_name`
  - `customer_name`: `ContactName::of($this->subscription?->customer)`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/msp/cloud-subscriptions/{id}/seat-preview`

- **Route Name**: `msp.cloud.preview`
- **Action**: `Modules\SoftwareMspOperations\Http\Controllers\CloudSubscriptionController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `effective_date` (default: `now(`)
  - `new_quantity` (default: `''`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($subscriptions->preview($subscriptions->find($id), (string) $request->query('new_quantity', ''), $effective), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/msp/contracts`

- **Route Name**: `msp.contracts.index`
- **Action**: `Modules\SoftwareMspOperations\Http\Controllers\ContractController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\SoftwareMspOperations\Http\Resources\ContractResource`
  - `id`: `$this->id`
  - `contract_number`: `$this->contract_number`
  - `name`: `$this->name`
  - `status`: `$this->status->value`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `ContactName::of($this->customer)`
  - `sla_policy_matrix_id`: `$this->sla_policy_matrix_id`
  - `sla_policy_matrix_name`: `$this->slaMatrix?->name`
  - `starts_on`: `$this->starts_on->toDateString()`
  - `ends_on`: `$this->ends_on?->toDateString()`
  - `purchased_hours`: `(float) $this->getRawOriginal('purchased_hours')`
  - `rollover_hours`: `(float) $this->getRawOriginal('rollover_hours')`
  - `consumed_hours`: `(float) $this->getRawOriginal('consumed_hours')`
  - `balance_hours`: `(float) $balance`
  - `total_hours`: `(float) $total`
  - `consumed_percent`: `Decimal::isPositive($total) ? (float) Decimal::round(Decimal::mul(Decimal::div((string) $this->getRawOriginal('consumed_hours'), $total, 8), '100', 6), 2) : 0.0`
  - `min_hours_threshold`: `(float) $threshold`
  - `is_low_balance`: `Decimal::isPositive($threshold) && Decimal::cmp($balance, $threshold, 4) <= 0`
  - `increment_minutes`: `$this->increment_minutes`
  - `grace_minutes`: `$this->grace_minutes`
  - `multiplier_mode`: `$this->multiplier_mode->value`
  - `band_multipliers`: `(object) array_map('floatval', (array) $this->band_multipliers)`
  - `priority_multipliers`: `(object) array_map('floatval', (array) $this->priority_multipliers)`
  - `business_hours`: `$this->business_hours`
  - `timezone`: `$this->timezone`
  - `holiday_country`: `$this->holiday_country`
  - `holiday_region`: `$this->holiday_region`
  - `rollover_policy`: `$this->rollover_policy->value`
  - `rollover_cap_hours`: `$this->rollover_cap_hours !== null ? (float) $this->getRawOriginal('rollover_cap_hours') : null`
  - `auto_renewal_proposal`: `$this->auto_renewal_proposal`
  - `renewal_pack_hours`: `(float) $this->getRawOriginal('renewal_pack_hours')`
  - `renewal_hourly_rate`: `(float) $this->getRawOriginal('renewal_hourly_rate')`
  - `renewal_tax_rate`: `(float) $this->getRawOriginal('renewal_tax_rate')`
  - `monthly_fee`: `(float) $this->getRawOriginal('monthly_fee')`
  - `hourly_rate`: `(float) $this->getRawOriginal('hourly_rate')`
  - `currency`: `$this->currency`
  - `service_contract_id`: `$this->service_contract_id`
  - `financial_links`: `(object) ($this->financial_links ?? [])`
  - `notes`: `$this->notes`
  - `burn_rate_hours_30d`: `$this->resource->getAttribute('burn_rate_hours_30d') !== null ? (float) $this->resource->getAttribute('burn_rate_hours_30d') : null`
  - `days_to_depletion`: `$this->resource->getAttribute('days_to_depletion')`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/msp/contracts`

- **Route Name**: `msp.contracts.store`
- **Action**: `Modules\SoftwareMspOperations\Http\Controllers\ContractController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SoftwareMspOperations\Http\Requests\SaveContractRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `customer_id`: `[$required, 'uuid', $this->inTenant('contacts')]`
    - `name`: `[$required, 'string', 'max:200']`
    - `contract_number`: `['nullable', 'string', 'max:40', Rule::unique('msp_contracts', 'contract_number')->where('tenant_id', $this->tenantId())->ignore($this->route('id'))]`
    - `starts_on`: `[$required, 'date']`
    - `ends_on`: `['nullable', 'date', 'after_or_equal:starts_on']`
    - `purchased_hours`: `[$this->isMethod('POST') ? 'required' : 'prohibited', 'numeric', 'min:0', 'max:100000']`
    - `min_hours_threshold`: `['nullable', 'numeric', 'min:0', 'max:100000']`
    - `increment_minutes`: `['nullable', 'integer', 'min:1', 'max:240']`
    - `grace_minutes`: `['nullable', 'integer', 'min:0', 'max:120']`
    - `multiplier_mode`: `['nullable', Rule::enum(MultiplierMode::class)]`
    - `band_multipliers`: `['nullable', 'array']`
    - `band_multipliers.*`: `['numeric', 'min:0', 'max:10']`
    - `priority_multipliers`: `['nullable', 'array']`
    - `priority_multipliers.*`: `['numeric', 'min:0', 'max:10']`
    - `business_hours`: `['nullable', 'array']`
    - `business_hours.days`: `['required_with:business_hours', 'array', 'min:1']`
    - `business_hours.days.*`: `['integer', 'between:1,7']`
    - `business_hours.start`: `['required_with:business_hours', 'date_format:H:i']`
    - `business_hours.end`: `['required_with:business_hours', 'date_format:H:i', 'after:business_hours.start']`
    - `timezone`: `['nullable', 'timezone:all']`
    - `holiday_country`: `['nullable', 'string', 'size:2', Rule::in(['IT', 'CH'])]`
    - `holiday_region`: `['nullable', 'string', 'max:8']`
    - `sla_policy_matrix_id`: `['nullable', 'uuid', $this->inTenant('sla_policy_matrices')]`
    - `rollover_policy`: `['nullable', Rule::enum(RolloverPolicy::class)]`
    - `rollover_cap_hours`: `['nullable', 'numeric', 'min:0', 'max:100000']`
    - `auto_renewal_proposal`: `['nullable', 'boolean']`
    - `renewal_pack_hours`: `['nullable', 'numeric', 'min:0', 'max:100000']`
    - `renewal_hourly_rate`: `['nullable', 'numeric', 'min:0', 'max:100000']`
    - `renewal_tax_rate`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `monthly_fee`: `['nullable', 'numeric', 'min:0', 'max:10000000']`
    - `hourly_rate`: `['nullable', 'numeric', 'min:0', 'max:100000']`
    - `currency`: `['nullable', 'string', Rule::in(['EUR', 'CHF'])]`
    - `service_contract_id`: `['nullable', 'uuid', $this->inTenant('esm_service_contracts')]`
    - `notes`: `['nullable', 'string', 'max:5000']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\SoftwareMspOperations\Http\Resources\ContractResource`
  - `id`: `$this->id`
  - `contract_number`: `$this->contract_number`
  - `name`: `$this->name`
  - `status`: `$this->status->value`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `ContactName::of($this->customer)`
  - `sla_policy_matrix_id`: `$this->sla_policy_matrix_id`
  - `sla_policy_matrix_name`: `$this->slaMatrix?->name`
  - `starts_on`: `$this->starts_on->toDateString()`
  - `ends_on`: `$this->ends_on?->toDateString()`
  - `purchased_hours`: `(float) $this->getRawOriginal('purchased_hours')`
  - `rollover_hours`: `(float) $this->getRawOriginal('rollover_hours')`
  - `consumed_hours`: `(float) $this->getRawOriginal('consumed_hours')`
  - `balance_hours`: `(float) $balance`
  - `total_hours`: `(float) $total`
  - `consumed_percent`: `Decimal::isPositive($total) ? (float) Decimal::round(Decimal::mul(Decimal::div((string) $this->getRawOriginal('consumed_hours'), $total, 8), '100', 6), 2) : 0.0`
  - `min_hours_threshold`: `(float) $threshold`
  - `is_low_balance`: `Decimal::isPositive($threshold) && Decimal::cmp($balance, $threshold, 4) <= 0`
  - `increment_minutes`: `$this->increment_minutes`
  - `grace_minutes`: `$this->grace_minutes`
  - `multiplier_mode`: `$this->multiplier_mode->value`
  - `band_multipliers`: `(object) array_map('floatval', (array) $this->band_multipliers)`
  - `priority_multipliers`: `(object) array_map('floatval', (array) $this->priority_multipliers)`
  - `business_hours`: `$this->business_hours`
  - `timezone`: `$this->timezone`
  - `holiday_country`: `$this->holiday_country`
  - `holiday_region`: `$this->holiday_region`
  - `rollover_policy`: `$this->rollover_policy->value`
  - `rollover_cap_hours`: `$this->rollover_cap_hours !== null ? (float) $this->getRawOriginal('rollover_cap_hours') : null`
  - `auto_renewal_proposal`: `$this->auto_renewal_proposal`
  - `renewal_pack_hours`: `(float) $this->getRawOriginal('renewal_pack_hours')`
  - `renewal_hourly_rate`: `(float) $this->getRawOriginal('renewal_hourly_rate')`
  - `renewal_tax_rate`: `(float) $this->getRawOriginal('renewal_tax_rate')`
  - `monthly_fee`: `(float) $this->getRawOriginal('monthly_fee')`
  - `hourly_rate`: `(float) $this->getRawOriginal('hourly_rate')`
  - `currency`: `$this->currency`
  - `service_contract_id`: `$this->service_contract_id`
  - `financial_links`: `(object) ($this->financial_links ?? [])`
  - `notes`: `$this->notes`
  - `burn_rate_hours_30d`: `$this->resource->getAttribute('burn_rate_hours_30d') !== null ? (float) $this->resource->getAttribute('burn_rate_hours_30d') : null`
  - `days_to_depletion`: `$this->resource->getAttribute('days_to_depletion')`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/msp/contracts/{id}`

- **Route Name**: `msp.contracts.show`
- **Action**: `Modules\SoftwareMspOperations\Http\Controllers\ContractController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\SoftwareMspOperations\Http\Resources\ContractResource`
  - `id`: `$this->id`
  - `contract_number`: `$this->contract_number`
  - `name`: `$this->name`
  - `status`: `$this->status->value`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `ContactName::of($this->customer)`
  - `sla_policy_matrix_id`: `$this->sla_policy_matrix_id`
  - `sla_policy_matrix_name`: `$this->slaMatrix?->name`
  - `starts_on`: `$this->starts_on->toDateString()`
  - `ends_on`: `$this->ends_on?->toDateString()`
  - `purchased_hours`: `(float) $this->getRawOriginal('purchased_hours')`
  - `rollover_hours`: `(float) $this->getRawOriginal('rollover_hours')`
  - `consumed_hours`: `(float) $this->getRawOriginal('consumed_hours')`
  - `balance_hours`: `(float) $balance`
  - `total_hours`: `(float) $total`
  - `consumed_percent`: `Decimal::isPositive($total) ? (float) Decimal::round(Decimal::mul(Decimal::div((string) $this->getRawOriginal('consumed_hours'), $total, 8), '100', 6), 2) : 0.0`
  - `min_hours_threshold`: `(float) $threshold`
  - `is_low_balance`: `Decimal::isPositive($threshold) && Decimal::cmp($balance, $threshold, 4) <= 0`
  - `increment_minutes`: `$this->increment_minutes`
  - `grace_minutes`: `$this->grace_minutes`
  - `multiplier_mode`: `$this->multiplier_mode->value`
  - `band_multipliers`: `(object) array_map('floatval', (array) $this->band_multipliers)`
  - `priority_multipliers`: `(object) array_map('floatval', (array) $this->priority_multipliers)`
  - `business_hours`: `$this->business_hours`
  - `timezone`: `$this->timezone`
  - `holiday_country`: `$this->holiday_country`
  - `holiday_region`: `$this->holiday_region`
  - `rollover_policy`: `$this->rollover_policy->value`
  - `rollover_cap_hours`: `$this->rollover_cap_hours !== null ? (float) $this->getRawOriginal('rollover_cap_hours') : null`
  - `auto_renewal_proposal`: `$this->auto_renewal_proposal`
  - `renewal_pack_hours`: `(float) $this->getRawOriginal('renewal_pack_hours')`
  - `renewal_hourly_rate`: `(float) $this->getRawOriginal('renewal_hourly_rate')`
  - `renewal_tax_rate`: `(float) $this->getRawOriginal('renewal_tax_rate')`
  - `monthly_fee`: `(float) $this->getRawOriginal('monthly_fee')`
  - `hourly_rate`: `(float) $this->getRawOriginal('hourly_rate')`
  - `currency`: `$this->currency`
  - `service_contract_id`: `$this->service_contract_id`
  - `financial_links`: `(object) ($this->financial_links ?? [])`
  - `notes`: `$this->notes`
  - `burn_rate_hours_30d`: `$this->resource->getAttribute('burn_rate_hours_30d') !== null ? (float) $this->resource->getAttribute('burn_rate_hours_30d') : null`
  - `days_to_depletion`: `$this->resource->getAttribute('days_to_depletion')`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/msp/contracts/{id}`

- **Route Name**: `msp.contracts.update`
- **Action**: `Modules\SoftwareMspOperations\Http\Controllers\ContractController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SoftwareMspOperations\Http\Requests\SaveContractRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `customer_id`: `[$required, 'uuid', $this->inTenant('contacts')]`
    - `name`: `[$required, 'string', 'max:200']`
    - `contract_number`: `['nullable', 'string', 'max:40', Rule::unique('msp_contracts', 'contract_number')->where('tenant_id', $this->tenantId())->ignore($this->route('id'))]`
    - `starts_on`: `[$required, 'date']`
    - `ends_on`: `['nullable', 'date', 'after_or_equal:starts_on']`
    - `purchased_hours`: `[$this->isMethod('POST') ? 'required' : 'prohibited', 'numeric', 'min:0', 'max:100000']`
    - `min_hours_threshold`: `['nullable', 'numeric', 'min:0', 'max:100000']`
    - `increment_minutes`: `['nullable', 'integer', 'min:1', 'max:240']`
    - `grace_minutes`: `['nullable', 'integer', 'min:0', 'max:120']`
    - `multiplier_mode`: `['nullable', Rule::enum(MultiplierMode::class)]`
    - `band_multipliers`: `['nullable', 'array']`
    - `band_multipliers.*`: `['numeric', 'min:0', 'max:10']`
    - `priority_multipliers`: `['nullable', 'array']`
    - `priority_multipliers.*`: `['numeric', 'min:0', 'max:10']`
    - `business_hours`: `['nullable', 'array']`
    - `business_hours.days`: `['required_with:business_hours', 'array', 'min:1']`
    - `business_hours.days.*`: `['integer', 'between:1,7']`
    - `business_hours.start`: `['required_with:business_hours', 'date_format:H:i']`
    - `business_hours.end`: `['required_with:business_hours', 'date_format:H:i', 'after:business_hours.start']`
    - `timezone`: `['nullable', 'timezone:all']`
    - `holiday_country`: `['nullable', 'string', 'size:2', Rule::in(['IT', 'CH'])]`
    - `holiday_region`: `['nullable', 'string', 'max:8']`
    - `sla_policy_matrix_id`: `['nullable', 'uuid', $this->inTenant('sla_policy_matrices')]`
    - `rollover_policy`: `['nullable', Rule::enum(RolloverPolicy::class)]`
    - `rollover_cap_hours`: `['nullable', 'numeric', 'min:0', 'max:100000']`
    - `auto_renewal_proposal`: `['nullable', 'boolean']`
    - `renewal_pack_hours`: `['nullable', 'numeric', 'min:0', 'max:100000']`
    - `renewal_hourly_rate`: `['nullable', 'numeric', 'min:0', 'max:100000']`
    - `renewal_tax_rate`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `monthly_fee`: `['nullable', 'numeric', 'min:0', 'max:10000000']`
    - `hourly_rate`: `['nullable', 'numeric', 'min:0', 'max:100000']`
    - `currency`: `['nullable', 'string', Rule::in(['EUR', 'CHF'])]`
    - `service_contract_id`: `['nullable', 'uuid', $this->inTenant('esm_service_contracts')]`
    - `notes`: `['nullable', 'string', 'max:5000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SoftwareMspOperations\Http\Resources\ContractResource`
  - `id`: `$this->id`
  - `contract_number`: `$this->contract_number`
  - `name`: `$this->name`
  - `status`: `$this->status->value`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `ContactName::of($this->customer)`
  - `sla_policy_matrix_id`: `$this->sla_policy_matrix_id`
  - `sla_policy_matrix_name`: `$this->slaMatrix?->name`
  - `starts_on`: `$this->starts_on->toDateString()`
  - `ends_on`: `$this->ends_on?->toDateString()`
  - `purchased_hours`: `(float) $this->getRawOriginal('purchased_hours')`
  - `rollover_hours`: `(float) $this->getRawOriginal('rollover_hours')`
  - `consumed_hours`: `(float) $this->getRawOriginal('consumed_hours')`
  - `balance_hours`: `(float) $balance`
  - `total_hours`: `(float) $total`
  - `consumed_percent`: `Decimal::isPositive($total) ? (float) Decimal::round(Decimal::mul(Decimal::div((string) $this->getRawOriginal('consumed_hours'), $total, 8), '100', 6), 2) : 0.0`
  - `min_hours_threshold`: `(float) $threshold`
  - `is_low_balance`: `Decimal::isPositive($threshold) && Decimal::cmp($balance, $threshold, 4) <= 0`
  - `increment_minutes`: `$this->increment_minutes`
  - `grace_minutes`: `$this->grace_minutes`
  - `multiplier_mode`: `$this->multiplier_mode->value`
  - `band_multipliers`: `(object) array_map('floatval', (array) $this->band_multipliers)`
  - `priority_multipliers`: `(object) array_map('floatval', (array) $this->priority_multipliers)`
  - `business_hours`: `$this->business_hours`
  - `timezone`: `$this->timezone`
  - `holiday_country`: `$this->holiday_country`
  - `holiday_region`: `$this->holiday_region`
  - `rollover_policy`: `$this->rollover_policy->value`
  - `rollover_cap_hours`: `$this->rollover_cap_hours !== null ? (float) $this->getRawOriginal('rollover_cap_hours') : null`
  - `auto_renewal_proposal`: `$this->auto_renewal_proposal`
  - `renewal_pack_hours`: `(float) $this->getRawOriginal('renewal_pack_hours')`
  - `renewal_hourly_rate`: `(float) $this->getRawOriginal('renewal_hourly_rate')`
  - `renewal_tax_rate`: `(float) $this->getRawOriginal('renewal_tax_rate')`
  - `monthly_fee`: `(float) $this->getRawOriginal('monthly_fee')`
  - `hourly_rate`: `(float) $this->getRawOriginal('hourly_rate')`
  - `currency`: `$this->currency`
  - `service_contract_id`: `$this->service_contract_id`
  - `financial_links`: `(object) ($this->financial_links ?? [])`
  - `notes`: `$this->notes`
  - `burn_rate_hours_30d`: `$this->resource->getAttribute('burn_rate_hours_30d') !== null ? (float) $this->resource->getAttribute('burn_rate_hours_30d') : null`
  - `days_to_depletion`: `$this->resource->getAttribute('days_to_depletion')`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/msp/contracts/{id}`

- **Route Name**: `msp.contracts.destroy`
- **Action**: `Modules\SoftwareMspOperations\Http\Controllers\ContractController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('contract_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/msp/contracts/{id}/activate`

- **Route Name**: `msp.contracts.activate`
- **Action**: `Modules\SoftwareMspOperations\Http\Controllers\ContractController@activate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SoftwareMspOperations\Http\Requests\ActionRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SoftwareMspOperations\Http\Resources\ContractResource`
  - `id`: `$this->id`
  - `contract_number`: `$this->contract_number`
  - `name`: `$this->name`
  - `status`: `$this->status->value`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `ContactName::of($this->customer)`
  - `sla_policy_matrix_id`: `$this->sla_policy_matrix_id`
  - `sla_policy_matrix_name`: `$this->slaMatrix?->name`
  - `starts_on`: `$this->starts_on->toDateString()`
  - `ends_on`: `$this->ends_on?->toDateString()`
  - `purchased_hours`: `(float) $this->getRawOriginal('purchased_hours')`
  - `rollover_hours`: `(float) $this->getRawOriginal('rollover_hours')`
  - `consumed_hours`: `(float) $this->getRawOriginal('consumed_hours')`
  - `balance_hours`: `(float) $balance`
  - `total_hours`: `(float) $total`
  - `consumed_percent`: `Decimal::isPositive($total) ? (float) Decimal::round(Decimal::mul(Decimal::div((string) $this->getRawOriginal('consumed_hours'), $total, 8), '100', 6), 2) : 0.0`
  - `min_hours_threshold`: `(float) $threshold`
  - `is_low_balance`: `Decimal::isPositive($threshold) && Decimal::cmp($balance, $threshold, 4) <= 0`
  - `increment_minutes`: `$this->increment_minutes`
  - `grace_minutes`: `$this->grace_minutes`
  - `multiplier_mode`: `$this->multiplier_mode->value`
  - `band_multipliers`: `(object) array_map('floatval', (array) $this->band_multipliers)`
  - `priority_multipliers`: `(object) array_map('floatval', (array) $this->priority_multipliers)`
  - `business_hours`: `$this->business_hours`
  - `timezone`: `$this->timezone`
  - `holiday_country`: `$this->holiday_country`
  - `holiday_region`: `$this->holiday_region`
  - `rollover_policy`: `$this->rollover_policy->value`
  - `rollover_cap_hours`: `$this->rollover_cap_hours !== null ? (float) $this->getRawOriginal('rollover_cap_hours') : null`
  - `auto_renewal_proposal`: `$this->auto_renewal_proposal`
  - `renewal_pack_hours`: `(float) $this->getRawOriginal('renewal_pack_hours')`
  - `renewal_hourly_rate`: `(float) $this->getRawOriginal('renewal_hourly_rate')`
  - `renewal_tax_rate`: `(float) $this->getRawOriginal('renewal_tax_rate')`
  - `monthly_fee`: `(float) $this->getRawOriginal('monthly_fee')`
  - `hourly_rate`: `(float) $this->getRawOriginal('hourly_rate')`
  - `currency`: `$this->currency`
  - `service_contract_id`: `$this->service_contract_id`
  - `financial_links`: `(object) ($this->financial_links ?? [])`
  - `notes`: `$this->notes`
  - `burn_rate_hours_30d`: `$this->resource->getAttribute('burn_rate_hours_30d') !== null ? (float) $this->resource->getAttribute('burn_rate_hours_30d') : null`
  - `days_to_depletion`: `$this->resource->getAttribute('days_to_depletion')`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/msp/contracts/{id}/adjustments`

- **Route Name**: `msp.contracts.adjust`
- **Action**: `Modules\SoftwareMspOperations\Http\Controllers\ContractController@adjust`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SoftwareMspOperations\Http\Requests\AdjustmentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `direction`: `['required', Rule::in(['credit', 'debit'])]`
    - `hours`: `['required', 'numeric', 'gt:0', 'max:100000']`
    - `reason`: `['required', 'string', 'max:1000']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\SoftwareMspOperations\Http\Resources\DeductionResource`
  - `id`: `$this->id`
  - `msp_contract_id`: `$this->msp_contract_id`
  - `ticket_id`: `$this->ticket_id`
  - `ticket_number`: `$this->ticket_id !== null ? app(TicketLookup::class)->numberOf((string) $this->ticket_id) : null`
  - `kind`: `$this->kind->value`
  - `worked_at`: `$this->worked_at->toIso8601String()`
  - `raw_minutes`: `$this->raw_minutes`
  - `grace_applied`: `$this->grace_applied`
  - `rounded_minutes`: `$this->rounded_minutes`
  - `time_band`: `$this->time_band?->value`
  - `priority`: `$this->priority?->value`
  - `multiplier`: `(float) $this->getRawOriginal('multiplier')`
  - `deducted_hours`: `(float) $this->getRawOriginal('deducted_hours')`
  - `credited_hours`: `(float) $this->getRawOriginal('credited_hours')`
  - `balance_after`: `(float) $this->getRawOriginal('balance_after')`
  - `description`: `$this->description`
  - `reason`: `$this->reason`
  - `reverses_id`: `$this->reverses_id`
  - `is_reversed`: `app(HourLedgerService::class)->isReversed((string) $this->id)`
  - `technician_id`: `$this->technician_id`
  - `operator_user_id`: `$this->operator_user_id`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/msp/contracts/{id}/cancel`

- **Route Name**: `msp.contracts.cancel`
- **Action**: `Modules\SoftwareMspOperations\Http\Controllers\ContractController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SoftwareMspOperations\Http\Requests\CancelContractRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['nullable', 'string', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SoftwareMspOperations\Http\Resources\ContractResource`
  - `id`: `$this->id`
  - `contract_number`: `$this->contract_number`
  - `name`: `$this->name`
  - `status`: `$this->status->value`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `ContactName::of($this->customer)`
  - `sla_policy_matrix_id`: `$this->sla_policy_matrix_id`
  - `sla_policy_matrix_name`: `$this->slaMatrix?->name`
  - `starts_on`: `$this->starts_on->toDateString()`
  - `ends_on`: `$this->ends_on?->toDateString()`
  - `purchased_hours`: `(float) $this->getRawOriginal('purchased_hours')`
  - `rollover_hours`: `(float) $this->getRawOriginal('rollover_hours')`
  - `consumed_hours`: `(float) $this->getRawOriginal('consumed_hours')`
  - `balance_hours`: `(float) $balance`
  - `total_hours`: `(float) $total`
  - `consumed_percent`: `Decimal::isPositive($total) ? (float) Decimal::round(Decimal::mul(Decimal::div((string) $this->getRawOriginal('consumed_hours'), $total, 8), '100', 6), 2) : 0.0`
  - `min_hours_threshold`: `(float) $threshold`
  - `is_low_balance`: `Decimal::isPositive($threshold) && Decimal::cmp($balance, $threshold, 4) <= 0`
  - `increment_minutes`: `$this->increment_minutes`
  - `grace_minutes`: `$this->grace_minutes`
  - `multiplier_mode`: `$this->multiplier_mode->value`
  - `band_multipliers`: `(object) array_map('floatval', (array) $this->band_multipliers)`
  - `priority_multipliers`: `(object) array_map('floatval', (array) $this->priority_multipliers)`
  - `business_hours`: `$this->business_hours`
  - `timezone`: `$this->timezone`
  - `holiday_country`: `$this->holiday_country`
  - `holiday_region`: `$this->holiday_region`
  - `rollover_policy`: `$this->rollover_policy->value`
  - `rollover_cap_hours`: `$this->rollover_cap_hours !== null ? (float) $this->getRawOriginal('rollover_cap_hours') : null`
  - `auto_renewal_proposal`: `$this->auto_renewal_proposal`
  - `renewal_pack_hours`: `(float) $this->getRawOriginal('renewal_pack_hours')`
  - `renewal_hourly_rate`: `(float) $this->getRawOriginal('renewal_hourly_rate')`
  - `renewal_tax_rate`: `(float) $this->getRawOriginal('renewal_tax_rate')`
  - `monthly_fee`: `(float) $this->getRawOriginal('monthly_fee')`
  - `hourly_rate`: `(float) $this->getRawOriginal('hourly_rate')`
  - `currency`: `$this->currency`
  - `service_contract_id`: `$this->service_contract_id`
  - `financial_links`: `(object) ($this->financial_links ?? [])`
  - `notes`: `$this->notes`
  - `burn_rate_hours_30d`: `$this->resource->getAttribute('burn_rate_hours_30d') !== null ? (float) $this->resource->getAttribute('burn_rate_hours_30d') : null`
  - `days_to_depletion`: `$this->resource->getAttribute('days_to_depletion')`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/msp/contracts/{id}/deduction-preview`

- **Route Name**: `msp.contracts.deduction-preview`
- **Action**: `Modules\SoftwareMspOperations\Http\Controllers\ContractController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `minutes` (default: `0`)
  - `at`
  - `priority` (default: `''`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($ledger->preview($contracts->find($id), $minutes, $at, $priority), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/msp/contracts/{id}/ledger`

- **Route Name**: `msp.contracts.ledger`
- **Action**: `Modules\SoftwareMspOperations\Http\Controllers\ContractController@ledger`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\SoftwareMspOperations\Http\Resources\DeductionResource`
  - `id`: `$this->id`
  - `msp_contract_id`: `$this->msp_contract_id`
  - `ticket_id`: `$this->ticket_id`
  - `ticket_number`: `$this->ticket_id !== null ? app(TicketLookup::class)->numberOf((string) $this->ticket_id) : null`
  - `kind`: `$this->kind->value`
  - `worked_at`: `$this->worked_at->toIso8601String()`
  - `raw_minutes`: `$this->raw_minutes`
  - `grace_applied`: `$this->grace_applied`
  - `rounded_minutes`: `$this->rounded_minutes`
  - `time_band`: `$this->time_band?->value`
  - `priority`: `$this->priority?->value`
  - `multiplier`: `(float) $this->getRawOriginal('multiplier')`
  - `deducted_hours`: `(float) $this->getRawOriginal('deducted_hours')`
  - `credited_hours`: `(float) $this->getRawOriginal('credited_hours')`
  - `balance_after`: `(float) $this->getRawOriginal('balance_after')`
  - `description`: `$this->description`
  - `reason`: `$this->reason`
  - `reverses_id`: `$this->reverses_id`
  - `is_reversed`: `app(HourLedgerService::class)->isReversed((string) $this->id)`
  - `technician_id`: `$this->technician_id`
  - `operator_user_id`: `$this->operator_user_id`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/msp/contracts/{id}/renew`

- **Route Name**: `msp.contracts.renew`
- **Action**: `Modules\SoftwareMspOperations\Http\Controllers\ContractController@renew`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SoftwareMspOperations\Http\Requests\RenewContractRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `starts_on`: `['required', 'date']`
    - `ends_on`: `['nullable', 'date', 'after_or_equal:starts_on']`
    - `purchased_hours`: `['required', 'numeric', 'min:0', 'max:100000']`
    - `name`: `['nullable', 'string', 'max:200']`
    - `monthly_fee`: `['nullable', 'numeric', 'min:0', 'max:10000000']`
    - `hourly_rate`: `['nullable', 'numeric', 'min:0', 'max:100000']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\SoftwareMspOperations\Http\Resources\ContractResource`
  - `id`: `$this->id`
  - `contract_number`: `$this->contract_number`
  - `name`: `$this->name`
  - `status`: `$this->status->value`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `ContactName::of($this->customer)`
  - `sla_policy_matrix_id`: `$this->sla_policy_matrix_id`
  - `sla_policy_matrix_name`: `$this->slaMatrix?->name`
  - `starts_on`: `$this->starts_on->toDateString()`
  - `ends_on`: `$this->ends_on?->toDateString()`
  - `purchased_hours`: `(float) $this->getRawOriginal('purchased_hours')`
  - `rollover_hours`: `(float) $this->getRawOriginal('rollover_hours')`
  - `consumed_hours`: `(float) $this->getRawOriginal('consumed_hours')`
  - `balance_hours`: `(float) $balance`
  - `total_hours`: `(float) $total`
  - `consumed_percent`: `Decimal::isPositive($total) ? (float) Decimal::round(Decimal::mul(Decimal::div((string) $this->getRawOriginal('consumed_hours'), $total, 8), '100', 6), 2) : 0.0`
  - `min_hours_threshold`: `(float) $threshold`
  - `is_low_balance`: `Decimal::isPositive($threshold) && Decimal::cmp($balance, $threshold, 4) <= 0`
  - `increment_minutes`: `$this->increment_minutes`
  - `grace_minutes`: `$this->grace_minutes`
  - `multiplier_mode`: `$this->multiplier_mode->value`
  - `band_multipliers`: `(object) array_map('floatval', (array) $this->band_multipliers)`
  - `priority_multipliers`: `(object) array_map('floatval', (array) $this->priority_multipliers)`
  - `business_hours`: `$this->business_hours`
  - `timezone`: `$this->timezone`
  - `holiday_country`: `$this->holiday_country`
  - `holiday_region`: `$this->holiday_region`
  - `rollover_policy`: `$this->rollover_policy->value`
  - `rollover_cap_hours`: `$this->rollover_cap_hours !== null ? (float) $this->getRawOriginal('rollover_cap_hours') : null`
  - `auto_renewal_proposal`: `$this->auto_renewal_proposal`
  - `renewal_pack_hours`: `(float) $this->getRawOriginal('renewal_pack_hours')`
  - `renewal_hourly_rate`: `(float) $this->getRawOriginal('renewal_hourly_rate')`
  - `renewal_tax_rate`: `(float) $this->getRawOriginal('renewal_tax_rate')`
  - `monthly_fee`: `(float) $this->getRawOriginal('monthly_fee')`
  - `hourly_rate`: `(float) $this->getRawOriginal('hourly_rate')`
  - `currency`: `$this->currency`
  - `service_contract_id`: `$this->service_contract_id`
  - `financial_links`: `(object) ($this->financial_links ?? [])`
  - `notes`: `$this->notes`
  - `burn_rate_hours_30d`: `$this->resource->getAttribute('burn_rate_hours_30d') !== null ? (float) $this->resource->getAttribute('burn_rate_hours_30d') : null`
  - `days_to_depletion`: `$this->resource->getAttribute('days_to_depletion')`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/msp/contracts/{id}/renewal-preview`

- **Route Name**: `msp.contracts.renewal-preview`
- **Action**: `Modules\SoftwareMspOperations\Http\Controllers\ContractController@renewalPreview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($renewals->preview($contracts->find($id)), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/msp/contracts/{id}/renewal-proposals`

- **Route Name**: `msp.contracts.renewal-propose`
- **Action**: `Modules\SoftwareMspOperations\Http\Controllers\ContractController@propose`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SoftwareMspOperations\Http\Requests\RenewalProposalRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `pack_hours`: `['nullable', 'numeric', 'gt:0', 'max:100000']`
    - `unit_price`: `['nullable', 'numeric', 'gt:0', 'max:100000']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\SoftwareMspOperations\Http\Resources\RenewalProposalResource`
  - `id`: `$this->id`
  - `msp_contract_id`: `$this->msp_contract_id`
  - `quote_id`: `$this->quote_id`
  - `status`: `$this->status->value`
  - `trigger`: `$this->trigger`
  - `pack_hours`: `(float) $this->getRawOriginal('pack_hours')`
  - `unit_price`: `(float) $this->getRawOriginal('unit_price')`
  - `net_amount`: `(float) $this->getRawOriginal('net_amount')`
  - `currency`: `$this->currency`
  - `balance_at_trigger`: `(float) $this->getRawOriginal('balance_at_trigger')`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/msp/contracts/{id}/top-ups`

- **Route Name**: `msp.contracts.top-up`
- **Action**: `Modules\SoftwareMspOperations\Http\Controllers\ContractController@topUp`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SoftwareMspOperations\Http\Requests\TopUpRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `hours`: `['required', 'numeric', 'gt:0', 'max:100000']`
    - `reference`: `['nullable', 'string', 'max:300']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\SoftwareMspOperations\Http\Resources\DeductionResource`
  - `id`: `$this->id`
  - `msp_contract_id`: `$this->msp_contract_id`
  - `ticket_id`: `$this->ticket_id`
  - `ticket_number`: `$this->ticket_id !== null ? app(TicketLookup::class)->numberOf((string) $this->ticket_id) : null`
  - `kind`: `$this->kind->value`
  - `worked_at`: `$this->worked_at->toIso8601String()`
  - `raw_minutes`: `$this->raw_minutes`
  - `grace_applied`: `$this->grace_applied`
  - `rounded_minutes`: `$this->rounded_minutes`
  - `time_band`: `$this->time_band?->value`
  - `priority`: `$this->priority?->value`
  - `multiplier`: `(float) $this->getRawOriginal('multiplier')`
  - `deducted_hours`: `(float) $this->getRawOriginal('deducted_hours')`
  - `credited_hours`: `(float) $this->getRawOriginal('credited_hours')`
  - `balance_after`: `(float) $this->getRawOriginal('balance_after')`
  - `description`: `$this->description`
  - `reason`: `$this->reason`
  - `reverses_id`: `$this->reverses_id`
  - `is_reversed`: `app(HourLedgerService::class)->isReversed((string) $this->id)`
  - `technician_id`: `$this->technician_id`
  - `operator_user_id`: `$this->operator_user_id`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/msp/dashboard`

- **Route Name**: `msp.dashboard`
- **Action**: `Modules\SoftwareMspOperations\Http\Controllers\DashboardController@dashboard`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\SoftwareMspOperations\Http\Resources\ContractResource`
  - `id`: `$this->id`
  - `contract_number`: `$this->contract_number`
  - `name`: `$this->name`
  - `status`: `$this->status->value`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `ContactName::of($this->customer)`
  - `sla_policy_matrix_id`: `$this->sla_policy_matrix_id`
  - `sla_policy_matrix_name`: `$this->slaMatrix?->name`
  - `starts_on`: `$this->starts_on->toDateString()`
  - `ends_on`: `$this->ends_on?->toDateString()`
  - `purchased_hours`: `(float) $this->getRawOriginal('purchased_hours')`
  - `rollover_hours`: `(float) $this->getRawOriginal('rollover_hours')`
  - `consumed_hours`: `(float) $this->getRawOriginal('consumed_hours')`
  - `balance_hours`: `(float) $balance`
  - `total_hours`: `(float) $total`
  - `consumed_percent`: `Decimal::isPositive($total) ? (float) Decimal::round(Decimal::mul(Decimal::div((string) $this->getRawOriginal('consumed_hours'), $total, 8), '100', 6), 2) : 0.0`
  - `min_hours_threshold`: `(float) $threshold`
  - `is_low_balance`: `Decimal::isPositive($threshold) && Decimal::cmp($balance, $threshold, 4) <= 0`
  - `increment_minutes`: `$this->increment_minutes`
  - `grace_minutes`: `$this->grace_minutes`
  - `multiplier_mode`: `$this->multiplier_mode->value`
  - `band_multipliers`: `(object) array_map('floatval', (array) $this->band_multipliers)`
  - `priority_multipliers`: `(object) array_map('floatval', (array) $this->priority_multipliers)`
  - `business_hours`: `$this->business_hours`
  - `timezone`: `$this->timezone`
  - `holiday_country`: `$this->holiday_country`
  - `holiday_region`: `$this->holiday_region`
  - `rollover_policy`: `$this->rollover_policy->value`
  - `rollover_cap_hours`: `$this->rollover_cap_hours !== null ? (float) $this->getRawOriginal('rollover_cap_hours') : null`
  - `auto_renewal_proposal`: `$this->auto_renewal_proposal`
  - `renewal_pack_hours`: `(float) $this->getRawOriginal('renewal_pack_hours')`
  - `renewal_hourly_rate`: `(float) $this->getRawOriginal('renewal_hourly_rate')`
  - `renewal_tax_rate`: `(float) $this->getRawOriginal('renewal_tax_rate')`
  - `monthly_fee`: `(float) $this->getRawOriginal('monthly_fee')`
  - `hourly_rate`: `(float) $this->getRawOriginal('hourly_rate')`
  - `currency`: `$this->currency`
  - `service_contract_id`: `$this->service_contract_id`
  - `financial_links`: `(object) ($this->financial_links ?? [])`
  - `notes`: `$this->notes`
  - `burn_rate_hours_30d`: `$this->resource->getAttribute('burn_rate_hours_30d') !== null ? (float) $this->resource->getAttribute('burn_rate_hours_30d') : null`
  - `days_to_depletion`: `$this->resource->getAttribute('days_to_depletion')`
  - `created_at`: `$this->created_at?->toIso8601String()`
- **JsonResource**: `Modules\SoftwareMspOperations\Http\Resources\AssetResource`
  - `id`: `$this->id`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `ContactName::of($this->customer)`
  - `asset_tag`: `$this->asset_tag`
  - `name`: `$this->name`
  - `asset_type`: `$this->asset_type->value`
  - `status`: `$this->status->value`
  - `criticality`: `$this->criticality->value`
  - `manufacturer`: `$this->manufacturer`
  - `model`: `$this->model`
  - `serial_number`: `$this->serial_number`
  - `hostname`: `$this->hostname`
  - `ip_address`: `$this->ip_address`
  - `location`: `$this->location`
  - `purchased_on`: `$this->purchased_on?->toDateString()`
  - `warranty_expires_on`: `$this->warranty_expires_on?->toDateString()`
  - `maintenance_expires_on`: `$this->maintenance_expires_on?->toDateString()`
  - `warranty_state`: `$coverage['warranty_state']->value`
  - `maintenance_state`: `$coverage['maintenance_state']->value`
  - `coverage_state`: `$coverage['coverage_state']->value`
  - `days_to_warranty_expiry`: `$coverage['days_to_warranty_expiry']`
  - `custom_attributes`: `(object) ($this->custom_attributes ?? [])`
  - `notes`: `$this->notes`
  - `tickets_count`: `(int) ($this->resource->getAttribute('tickets_count') ?? 0)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/msp/deductions/{id}/reverse`

- **Route Name**: `msp.deductions.reverse`
- **Action**: `Modules\SoftwareMspOperations\Http\Controllers\ContractController@reverse`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SoftwareMspOperations\Http\Requests\ReverseDeductionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['required', 'string', 'max:1000']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\SoftwareMspOperations\Http\Resources\DeductionResource`
  - `id`: `$this->id`
  - `msp_contract_id`: `$this->msp_contract_id`
  - `ticket_id`: `$this->ticket_id`
  - `ticket_number`: `$this->ticket_id !== null ? app(TicketLookup::class)->numberOf((string) $this->ticket_id) : null`
  - `kind`: `$this->kind->value`
  - `worked_at`: `$this->worked_at->toIso8601String()`
  - `raw_minutes`: `$this->raw_minutes`
  - `grace_applied`: `$this->grace_applied`
  - `rounded_minutes`: `$this->rounded_minutes`
  - `time_band`: `$this->time_band?->value`
  - `priority`: `$this->priority?->value`
  - `multiplier`: `(float) $this->getRawOriginal('multiplier')`
  - `deducted_hours`: `(float) $this->getRawOriginal('deducted_hours')`
  - `credited_hours`: `(float) $this->getRawOriginal('credited_hours')`
  - `balance_after`: `(float) $this->getRawOriginal('balance_after')`
  - `description`: `$this->description`
  - `reason`: `$this->reason`
  - `reverses_id`: `$this->reverses_id`
  - `is_reversed`: `app(HourLedgerService::class)->isReversed((string) $this->id)`
  - `technician_id`: `$this->technician_id`
  - `operator_user_id`: `$this->operator_user_id`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/msp/distributor-invoices`

- **Route Name**: `msp.distributor.index`
- **Action**: `Modules\SoftwareMspOperations\Http\Controllers\DistributorController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\SoftwareMspOperations\Http\Resources\DistributorInvoiceResource`
  - `id`: `$this->id`
  - `vendor`: `$this->vendor->value`
  - `distributor_name`: `$this->distributor_name`
  - `invoice_number`: `$this->invoice_number`
  - `period_start`: `$this->period_start?->toDateString()`
  - `period_end`: `$this->period_end?->toDateString()`
  - `currency`: `$this->currency`
  - `total_cost`: `(float) $this->getRawOriginal('total_cost')`
  - `status`: `$this->status`
  - `lines_count`: `(int) ($this->resource->getAttribute('lines_count') ?? 0)`
  - `lines`: `$this->whenLoaded('lines', fn(): array => DistributorLineResource::collection($this->lines)->resolve())`
  - **Nested Resource `Modules\SoftwareMspOperations\Http\Resources\DistributorLineResource`**:
    - `id`: `$this->id`
    - `customer_id`: `$this->customer_id`
    - `customer_name`: `ContactName::of($this->customer)`
    - `customer_ref`: `$this->customer_ref`
    - `cloud_subscription_id`: `$this->cloud_subscription_id`
    - `sku`: `$this->sku`
    - `description`: `$this->description`
    - `quantity`: `(float) $this->getRawOriginal('quantity')`
    - `unit_cost`: `(float) $this->getRawOriginal('unit_cost')`
    - `total_cost`: `(float) $this->getRawOriginal('total_cost')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/msp/distributor-invoices`

- **Route Name**: `msp.distributor.store`
- **Action**: `Modules\SoftwareMspOperations\Http\Controllers\DistributorController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SoftwareMspOperations\Http\Requests\ImportDistributorInvoiceRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `vendor`: `['required', Rule::enum(CloudVendor::class)]`
    - `distributor_name`: `['nullable', 'string', 'max:160']`
    - `invoice_number`: `['required', 'string', 'max:80']`
    - `period_start`: `['required', 'date']`
    - `period_end`: `['required', 'date', 'after_or_equal:period_start']`
    - `currency`: `['nullable', 'string', Rule::in(['EUR', 'CHF'])]`
    - `lines`: `['required', 'array', 'min:1', 'max:2000']`
    - `lines.*.customer_id`: `['nullable', 'uuid', $this->inTenant('contacts')]`
    - `lines.*.customer_ref`: `['nullable', 'string', 'max:160']`
    - `lines.*.sku`: `['required', 'string', 'max:120']`
    - `lines.*.description`: `['nullable', 'string', 'max:300']`
    - `lines.*.quantity`: `['required', 'numeric', 'gt:0', 'max:1000000']`
    - `lines.*.unit_cost`: `['required', 'numeric', 'min:0', 'max:10000000']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\SoftwareMspOperations\Http\Resources\DistributorInvoiceResource`
  - `id`: `$this->id`
  - `vendor`: `$this->vendor->value`
  - `distributor_name`: `$this->distributor_name`
  - `invoice_number`: `$this->invoice_number`
  - `period_start`: `$this->period_start?->toDateString()`
  - `period_end`: `$this->period_end?->toDateString()`
  - `currency`: `$this->currency`
  - `total_cost`: `(float) $this->getRawOriginal('total_cost')`
  - `status`: `$this->status`
  - `lines_count`: `(int) ($this->resource->getAttribute('lines_count') ?? 0)`
  - `lines`: `$this->whenLoaded('lines', fn(): array => DistributorLineResource::collection($this->lines)->resolve())`
  - **Nested Resource `Modules\SoftwareMspOperations\Http\Resources\DistributorLineResource`**:
    - `id`: `$this->id`
    - `customer_id`: `$this->customer_id`
    - `customer_name`: `ContactName::of($this->customer)`
    - `customer_ref`: `$this->customer_ref`
    - `cloud_subscription_id`: `$this->cloud_subscription_id`
    - `sku`: `$this->sku`
    - `description`: `$this->description`
    - `quantity`: `(float) $this->getRawOriginal('quantity')`
    - `unit_cost`: `(float) $this->getRawOriginal('unit_cost')`
    - `total_cost`: `(float) $this->getRawOriginal('total_cost')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/msp/distributor-invoices/{id}`

- **Route Name**: `msp.distributor.show`
- **Action**: `Modules\SoftwareMspOperations\Http\Controllers\DistributorController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\SoftwareMspOperations\Http\Resources\DistributorInvoiceResource`
  - `id`: `$this->id`
  - `vendor`: `$this->vendor->value`
  - `distributor_name`: `$this->distributor_name`
  - `invoice_number`: `$this->invoice_number`
  - `period_start`: `$this->period_start?->toDateString()`
  - `period_end`: `$this->period_end?->toDateString()`
  - `currency`: `$this->currency`
  - `total_cost`: `(float) $this->getRawOriginal('total_cost')`
  - `status`: `$this->status`
  - `lines_count`: `(int) ($this->resource->getAttribute('lines_count') ?? 0)`
  - `lines`: `$this->whenLoaded('lines', fn(): array => DistributorLineResource::collection($this->lines)->resolve())`
  - **Nested Resource `Modules\SoftwareMspOperations\Http\Resources\DistributorLineResource`**:
    - `id`: `$this->id`
    - `customer_id`: `$this->customer_id`
    - `customer_name`: `ContactName::of($this->customer)`
    - `customer_ref`: `$this->customer_ref`
    - `cloud_subscription_id`: `$this->cloud_subscription_id`
    - `sku`: `$this->sku`
    - `description`: `$this->description`
    - `quantity`: `(float) $this->getRawOriginal('quantity')`
    - `unit_cost`: `(float) $this->getRawOriginal('unit_cost')`
    - `total_cost`: `(float) $this->getRawOriginal('total_cost')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/msp/distributor-invoices/{id}`

- **Route Name**: `msp.distributor.destroy`
- **Action**: `Modules\SoftwareMspOperations\Http\Controllers\DistributorController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('distributor_invoice_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/msp/distributor-lines/{id}`

- **Route Name**: `msp.distributor.map-line`
- **Action**: `Modules\SoftwareMspOperations\Http\Controllers\DistributorController@mapLine`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SoftwareMspOperations\Http\Requests\MapDistributorLineRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `customer_id`: `['required', 'uuid', $this->inTenant('contacts')]`
    - `cloud_subscription_id`: `['nullable', 'uuid', $this->inTenant('msp_cloud_subscriptions')]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SoftwareMspOperations\Http\Resources\DistributorLineResource`
  - `id`: `$this->id`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `ContactName::of($this->customer)`
  - `customer_ref`: `$this->customer_ref`
  - `cloud_subscription_id`: `$this->cloud_subscription_id`
  - `sku`: `$this->sku`
  - `description`: `$this->description`
  - `quantity`: `(float) $this->getRawOriginal('quantity')`
  - `unit_cost`: `(float) $this->getRawOriginal('unit_cost')`
  - `total_cost`: `(float) $this->getRawOriginal('total_cost')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/msp/kpis/history`

- **Route Name**: `msp.kpis.history`
- **Action**: `Modules\SoftwareMspOperations\Http\Controllers\DashboardController@history`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `from`
  - `to`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\SoftwareMspOperations\Http\Resources\KpiSnapshotResource`
  - `snapshot_date`: `$this->snapshot_date->toDateString()`
  - `mrr`: `(float) $this->getRawOriginal('mrr')`
  - `arr`: `(float) $this->getRawOriginal('arr')`
  - `active_customers`: `$this->active_customers`
  - `logo_churn_percent`: `(float) $this->getRawOriginal('logo_churn_percent')`
  - `net_revenue_churn_percent`: `(float) $this->getRawOriginal('net_revenue_churn_percent')`
  - `sla_compliance_percent`: `(float) $this->getRawOriginal('sla_compliance_percent')`
  - `burn_rate_hours_30d`: `(float) $this->getRawOriginal('burn_rate_hours_30d')`
  - `hours_balance_total`: `(float) $this->getRawOriginal('hours_balance_total')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/msp/kpis/snapshot`

- **Route Name**: `msp.kpis.snapshot`
- **Action**: `Modules\SoftwareMspOperations\Http\Controllers\DashboardController@snapshot`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SoftwareMspOperations\Http\Requests\ActionRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\SoftwareMspOperations\Http\Resources\KpiSnapshotResource`
  - `snapshot_date`: `$this->snapshot_date->toDateString()`
  - `mrr`: `(float) $this->getRawOriginal('mrr')`
  - `arr`: `(float) $this->getRawOriginal('arr')`
  - `active_customers`: `$this->active_customers`
  - `logo_churn_percent`: `(float) $this->getRawOriginal('logo_churn_percent')`
  - `net_revenue_churn_percent`: `(float) $this->getRawOriginal('net_revenue_churn_percent')`
  - `sla_compliance_percent`: `(float) $this->getRawOriginal('sla_compliance_percent')`
  - `burn_rate_hours_30d`: `(float) $this->getRawOriginal('burn_rate_hours_30d')`
  - `hours_balance_total`: `(float) $this->getRawOriginal('hours_balance_total')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/msp/reconciliation/findings/{id}/fix`

- **Route Name**: `msp.reconciliation.fix`
- **Action**: `Modules\SoftwareMspOperations\Http\Controllers\DistributorController@fix`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SoftwareMspOperations\Http\Requests\FixFindingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `action`: `['required', Rule::in(['add_seats', 'create_subscription', 'dismiss'])]`
    - `unit_price`: `['nullable', 'numeric', 'gt:0', 'max:10000000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SoftwareMspOperations\Http\Resources\FindingResource`
  - `id`: `$this->id`
  - `flag`: `$this->flag->value`
  - `distributor_line_id`: `$this->distributor_line_id`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `$this->customer_id !== null ? ContactName::of(Contact::query()->find($this->customer_id)) : null`
  - `cloud_subscription_id`: `$this->cloud_subscription_id`
  - `sku`: `$this->sku`
  - `distributor_quantity`: `(float) $this->getRawOriginal('distributor_quantity')`
  - `billed_quantity`: `(float) $this->getRawOriginal('billed_quantity')`
  - `unit_cost`: `(float) $this->getRawOriginal('unit_cost')`
  - `unit_price`: `(float) $this->getRawOriginal('unit_price')`
  - `cost_total`: `(float) $this->getRawOriginal('cost_total')`
  - `revenue_total`: `(float) $this->getRawOriginal('revenue_total')`
  - `margin_percent`: `(float) $this->getRawOriginal('margin_percent')`
  - `leakage_amount`: `(float) $this->getRawOriginal('leakage_amount')`
  - `resolution`: `$this->resolution`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `suggested_action`: `$this->resolution !== null ? 'none' : app(DistributorService::class)->suggestedAction($this->flag)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/msp/reconciliation/runs`

- **Route Name**: `msp.reconciliation.runs`
- **Action**: `Modules\SoftwareMspOperations\Http\Controllers\DistributorController@runs`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\SoftwareMspOperations\Http\Resources\ReconciliationRunResource`
  - `id`: `$this->id`
  - `distributor_invoice_id`: `$this->distributor_invoice_id`
  - `invoice_number`: `$this->invoice?->invoice_number`
  - `vendor`: `$this->vendor->value`
  - `min_margin_percent`: `(float) $this->getRawOriginal('min_margin_percent')`
  - `ran_at`: `$this->ran_at?->toIso8601String()`
  - `summary`: `collect((array) $this->summary)->map(static fn(mixed $value): int|float => is_numeric($value) ? str_contains((string) $value, '.') ? (float) $value : (int) $value : 0)->all()`
  - `findings`: `$this->whenLoaded('findings', fn(): array => FindingResource::collection($this->findings)->resolve())`
  - **Nested Resource `Modules\SoftwareMspOperations\Http\Resources\FindingResource`**:
    - `id`: `$this->id`
    - `flag`: `$this->flag->value`
    - `distributor_line_id`: `$this->distributor_line_id`
    - `customer_id`: `$this->customer_id`
    - `customer_name`: `$this->customer_id !== null ? ContactName::of(Contact::query()->find($this->customer_id)) : null`
    - `cloud_subscription_id`: `$this->cloud_subscription_id`
    - `sku`: `$this->sku`
    - `distributor_quantity`: `(float) $this->getRawOriginal('distributor_quantity')`
    - `billed_quantity`: `(float) $this->getRawOriginal('billed_quantity')`
    - `unit_cost`: `(float) $this->getRawOriginal('unit_cost')`
    - `unit_price`: `(float) $this->getRawOriginal('unit_price')`
    - `cost_total`: `(float) $this->getRawOriginal('cost_total')`
    - `revenue_total`: `(float) $this->getRawOriginal('revenue_total')`
    - `margin_percent`: `(float) $this->getRawOriginal('margin_percent')`
    - `leakage_amount`: `(float) $this->getRawOriginal('leakage_amount')`
    - `resolution`: `$this->resolution`
    - `resolved_at`: `$this->resolved_at?->toIso8601String()`
    - `suggested_action`: `$this->resolution !== null ? 'none' : app(DistributorService::class)->suggestedAction($this->flag)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/msp/reconciliation/runs`

- **Route Name**: `msp.reconciliation.run`
- **Action**: `Modules\SoftwareMspOperations\Http\Controllers\DistributorController@run`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SoftwareMspOperations\Http\Requests\RunReconciliationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `distributor_invoice_id`: `['required', 'uuid', $this->inTenant('msp_distributor_invoices')]`
    - `min_margin_percent`: `['nullable', 'numeric', 'between:0,99']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\SoftwareMspOperations\Http\Resources\ReconciliationRunResource`
  - `id`: `$this->id`
  - `distributor_invoice_id`: `$this->distributor_invoice_id`
  - `invoice_number`: `$this->invoice?->invoice_number`
  - `vendor`: `$this->vendor->value`
  - `min_margin_percent`: `(float) $this->getRawOriginal('min_margin_percent')`
  - `ran_at`: `$this->ran_at?->toIso8601String()`
  - `summary`: `collect((array) $this->summary)->map(static fn(mixed $value): int|float => is_numeric($value) ? str_contains((string) $value, '.') ? (float) $value : (int) $value : 0)->all()`
  - `findings`: `$this->whenLoaded('findings', fn(): array => FindingResource::collection($this->findings)->resolve())`
  - **Nested Resource `Modules\SoftwareMspOperations\Http\Resources\FindingResource`**:
    - `id`: `$this->id`
    - `flag`: `$this->flag->value`
    - `distributor_line_id`: `$this->distributor_line_id`
    - `customer_id`: `$this->customer_id`
    - `customer_name`: `$this->customer_id !== null ? ContactName::of(Contact::query()->find($this->customer_id)) : null`
    - `cloud_subscription_id`: `$this->cloud_subscription_id`
    - `sku`: `$this->sku`
    - `distributor_quantity`: `(float) $this->getRawOriginal('distributor_quantity')`
    - `billed_quantity`: `(float) $this->getRawOriginal('billed_quantity')`
    - `unit_cost`: `(float) $this->getRawOriginal('unit_cost')`
    - `unit_price`: `(float) $this->getRawOriginal('unit_price')`
    - `cost_total`: `(float) $this->getRawOriginal('cost_total')`
    - `revenue_total`: `(float) $this->getRawOriginal('revenue_total')`
    - `margin_percent`: `(float) $this->getRawOriginal('margin_percent')`
    - `leakage_amount`: `(float) $this->getRawOriginal('leakage_amount')`
    - `resolution`: `$this->resolution`
    - `resolved_at`: `$this->resolved_at?->toIso8601String()`
    - `suggested_action`: `$this->resolution !== null ? 'none' : app(DistributorService::class)->suggestedAction($this->flag)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/msp/reconciliation/runs/{id}`

- **Route Name**: `msp.reconciliation.show`
- **Action**: `Modules\SoftwareMspOperations\Http\Controllers\DistributorController@showRun`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\SoftwareMspOperations\Http\Resources\ReconciliationRunResource`
  - `id`: `$this->id`
  - `distributor_invoice_id`: `$this->distributor_invoice_id`
  - `invoice_number`: `$this->invoice?->invoice_number`
  - `vendor`: `$this->vendor->value`
  - `min_margin_percent`: `(float) $this->getRawOriginal('min_margin_percent')`
  - `ran_at`: `$this->ran_at?->toIso8601String()`
  - `summary`: `collect((array) $this->summary)->map(static fn(mixed $value): int|float => is_numeric($value) ? str_contains((string) $value, '.') ? (float) $value : (int) $value : 0)->all()`
  - `findings`: `$this->whenLoaded('findings', fn(): array => FindingResource::collection($this->findings)->resolve())`
  - **Nested Resource `Modules\SoftwareMspOperations\Http\Resources\FindingResource`**:
    - `id`: `$this->id`
    - `flag`: `$this->flag->value`
    - `distributor_line_id`: `$this->distributor_line_id`
    - `customer_id`: `$this->customer_id`
    - `customer_name`: `$this->customer_id !== null ? ContactName::of(Contact::query()->find($this->customer_id)) : null`
    - `cloud_subscription_id`: `$this->cloud_subscription_id`
    - `sku`: `$this->sku`
    - `distributor_quantity`: `(float) $this->getRawOriginal('distributor_quantity')`
    - `billed_quantity`: `(float) $this->getRawOriginal('billed_quantity')`
    - `unit_cost`: `(float) $this->getRawOriginal('unit_cost')`
    - `unit_price`: `(float) $this->getRawOriginal('unit_price')`
    - `cost_total`: `(float) $this->getRawOriginal('cost_total')`
    - `revenue_total`: `(float) $this->getRawOriginal('revenue_total')`
    - `margin_percent`: `(float) $this->getRawOriginal('margin_percent')`
    - `leakage_amount`: `(float) $this->getRawOriginal('leakage_amount')`
    - `resolution`: `$this->resolution`
    - `resolved_at`: `$this->resolved_at?->toIso8601String()`
    - `suggested_action`: `$this->resolution !== null ? 'none' : app(DistributorService::class)->suggestedAction($this->flag)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/msp/release-notes`

- **Route Name**: `msp.release-notes.index`
- **Action**: `Modules\SoftwareMspOperations\Http\Controllers\ReleaseNoteController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `status`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\SoftwareMspOperations\Http\Resources\ReleaseNoteResource`
  - `id`: `$this->id`
  - `product_name`: `$this->product_name`
  - `version`: `$this->version`
  - `title`: `$this->title`
  - `summary`: `$this->summary`
  - `body`: `$this->body`
  - `status`: `$this->status->value`
  - `published_at`: `$this->published_at?->toIso8601String()`
  - `customer_ids`: `$this->customer_ids`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/msp/release-notes`

- **Route Name**: `msp.release-notes.store`
- **Action**: `Modules\SoftwareMspOperations\Http\Controllers\ReleaseNoteController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SoftwareMspOperations\Http\Requests\SaveReleaseNoteRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `product_name`: `[$required, 'string', 'max:160']`
    - `version`: `[$required, 'string', 'max:40']`
    - `title`: `[$required, 'string', 'max:200']`
    - `summary`: `['nullable', 'string', 'max:2000']`
    - `body`: `[$required, 'string', 'max:100000']`
    - `customer_ids`: `['nullable', 'array', 'max:500']`
    - `customer_ids.*`: `['uuid', $this->inTenant('contacts')]`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\SoftwareMspOperations\Http\Resources\ReleaseNoteResource`
  - `id`: `$this->id`
  - `product_name`: `$this->product_name`
  - `version`: `$this->version`
  - `title`: `$this->title`
  - `summary`: `$this->summary`
  - `body`: `$this->body`
  - `status`: `$this->status->value`
  - `published_at`: `$this->published_at?->toIso8601String()`
  - `customer_ids`: `$this->customer_ids`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `PUT /api/v1/msp/release-notes/{id}`

- **Route Name**: `msp.release-notes.update`
- **Action**: `Modules\SoftwareMspOperations\Http\Controllers\ReleaseNoteController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SoftwareMspOperations\Http\Requests\SaveReleaseNoteRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `product_name`: `[$required, 'string', 'max:160']`
    - `version`: `[$required, 'string', 'max:40']`
    - `title`: `[$required, 'string', 'max:200']`
    - `summary`: `['nullable', 'string', 'max:2000']`
    - `body`: `[$required, 'string', 'max:100000']`
    - `customer_ids`: `['nullable', 'array', 'max:500']`
    - `customer_ids.*`: `['uuid', $this->inTenant('contacts')]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SoftwareMspOperations\Http\Resources\ReleaseNoteResource`
  - `id`: `$this->id`
  - `product_name`: `$this->product_name`
  - `version`: `$this->version`
  - `title`: `$this->title`
  - `summary`: `$this->summary`
  - `body`: `$this->body`
  - `status`: `$this->status->value`
  - `published_at`: `$this->published_at?->toIso8601String()`
  - `customer_ids`: `$this->customer_ids`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/msp/release-notes/{id}`

- **Route Name**: `msp.release-notes.destroy`
- **Action**: `Modules\SoftwareMspOperations\Http\Controllers\ReleaseNoteController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('release_note_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/msp/release-notes/{id}/publish`

- **Route Name**: `msp.release-notes.publish`
- **Action**: `Modules\SoftwareMspOperations\Http\Controllers\ReleaseNoteController@publish`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SoftwareMspOperations\Http\Requests\ActionRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SoftwareMspOperations\Http\Resources\ReleaseNoteResource`
  - `id`: `$this->id`
  - `product_name`: `$this->product_name`
  - `version`: `$this->version`
  - `title`: `$this->title`
  - `summary`: `$this->summary`
  - `body`: `$this->body`
  - `status`: `$this->status->value`
  - `published_at`: `$this->published_at?->toIso8601String()`
  - `customer_ids`: `$this->customer_ids`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/msp/renewal-proposals`

- **Route Name**: `msp.renewal-proposals.index`
- **Action**: `Modules\SoftwareMspOperations\Http\Controllers\ContractController@proposals`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `contract_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\SoftwareMspOperations\Http\Resources\RenewalProposalResource`
  - `id`: `$this->id`
  - `msp_contract_id`: `$this->msp_contract_id`
  - `quote_id`: `$this->quote_id`
  - `status`: `$this->status->value`
  - `trigger`: `$this->trigger`
  - `pack_hours`: `(float) $this->getRawOriginal('pack_hours')`
  - `unit_price`: `(float) $this->getRawOriginal('unit_price')`
  - `net_amount`: `(float) $this->getRawOriginal('net_amount')`
  - `currency`: `$this->currency`
  - `balance_at_trigger`: `(float) $this->getRawOriginal('balance_at_trigger')`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/msp/seat-events`

- **Route Name**: `msp.seat-events.index`
- **Action**: `Modules\SoftwareMspOperations\Http\Controllers\CloudSubscriptionController@allEvents`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\SoftwareMspOperations\Http\Resources\SeatEventResource`
  - `id`: `$this->id`
  - `cloud_subscription_id`: `$this->cloud_subscription_id`
  - `event_type`: `$this->event_type->value`
  - `status`: `$this->status->value`
  - `source`: `$this->source`
  - `delta_quantity`: `(float) $this->getRawOriginal('delta_quantity')`
  - `quantity_before`: `(float) $this->getRawOriginal('quantity_before')`
  - `quantity_after`: `(float) $this->getRawOriginal('quantity_after')`
  - `effective_date`: `$this->effective_date->toDateString()`
  - `unit_price`: `(float) $this->getRawOriginal('unit_price')`
  - `period_start`: `$this->period_start?->toDateString()`
  - `period_end`: `$this->period_end?->toDateString()`
  - `period_days`: `$this->period_days`
  - `active_days`: `$this->active_days`
  - `prorata_ratio`: `(float) $this->getRawOriginal('prorata_ratio')`
  - `prorata_amount`: `(float) $this->getRawOriginal('prorata_amount')`
  - `reason`: `$this->reason`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `product_name`: `$this->subscription?->product_name`
  - `customer_name`: `ContactName::of($this->subscription?->customer)`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/msp/seat-events/{id}/approve`

- **Route Name**: `msp.seat-events.approve`
- **Action**: `Modules\SoftwareMspOperations\Http\Controllers\CloudSubscriptionController@approve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SoftwareMspOperations\Http\Requests\ActionRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SoftwareMspOperations\Http\Resources\SeatEventResource`
  - `id`: `$this->id`
  - `cloud_subscription_id`: `$this->cloud_subscription_id`
  - `event_type`: `$this->event_type->value`
  - `status`: `$this->status->value`
  - `source`: `$this->source`
  - `delta_quantity`: `(float) $this->getRawOriginal('delta_quantity')`
  - `quantity_before`: `(float) $this->getRawOriginal('quantity_before')`
  - `quantity_after`: `(float) $this->getRawOriginal('quantity_after')`
  - `effective_date`: `$this->effective_date->toDateString()`
  - `unit_price`: `(float) $this->getRawOriginal('unit_price')`
  - `period_start`: `$this->period_start?->toDateString()`
  - `period_end`: `$this->period_end?->toDateString()`
  - `period_days`: `$this->period_days`
  - `active_days`: `$this->active_days`
  - `prorata_ratio`: `(float) $this->getRawOriginal('prorata_ratio')`
  - `prorata_amount`: `(float) $this->getRawOriginal('prorata_amount')`
  - `reason`: `$this->reason`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `product_name`: `$this->subscription?->product_name`
  - `customer_name`: `ContactName::of($this->subscription?->customer)`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'subscription.customer'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/msp/seat-events/{id}/reject`

- **Route Name**: `msp.seat-events.reject`
- **Action**: `Modules\SoftwareMspOperations\Http\Controllers\CloudSubscriptionController@reject`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SoftwareMspOperations\Http\Requests\ActionRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SoftwareMspOperations\Http\Resources\SeatEventResource`
  - `id`: `$this->id`
  - `cloud_subscription_id`: `$this->cloud_subscription_id`
  - `event_type`: `$this->event_type->value`
  - `status`: `$this->status->value`
  - `source`: `$this->source`
  - `delta_quantity`: `(float) $this->getRawOriginal('delta_quantity')`
  - `quantity_before`: `(float) $this->getRawOriginal('quantity_before')`
  - `quantity_after`: `(float) $this->getRawOriginal('quantity_after')`
  - `effective_date`: `$this->effective_date->toDateString()`
  - `unit_price`: `(float) $this->getRawOriginal('unit_price')`
  - `period_start`: `$this->period_start?->toDateString()`
  - `period_end`: `$this->period_end?->toDateString()`
  - `period_days`: `$this->period_days`
  - `active_days`: `$this->active_days`
  - `prorata_ratio`: `(float) $this->getRawOriginal('prorata_ratio')`
  - `prorata_amount`: `(float) $this->getRawOriginal('prorata_amount')`
  - `reason`: `$this->reason`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `product_name`: `$this->subscription?->product_name`
  - `customer_name`: `ContactName::of($this->subscription?->customer)`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'subscription.customer'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/msp/sla-matrices`

- **Route Name**: `msp.sla-matrices.index`
- **Action**: `Modules\SoftwareMspOperations\Http\Controllers\SlaController@matrices`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\SoftwareMspOperations\Http\Resources\SlaMatrixResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `uses_business_hours`: `$this->uses_business_hours`
  - `business_hours_calendar_id`: `$this->business_hours_calendar_id`
  - `warning_percent`: `$this->warning_percent`
  - `pause_statuses`: `array_values((array) $this->pause_statuses)`
  - `penalty_cap_percent`: `$this->penalty_cap_percent !== null ? (float) $this->getRawOriginal('penalty_cap_percent') : null`
  - `is_default`: `$this->is_default`
  - `is_active`: `$this->is_active`
  - `tiers`: `$this->whenLoaded('tiers', fn(): array => $this->tiers->sortBy('priority')->map(static fn($tier): array => ['priority' => $tier->priority, 'frt_minutes' => $tier->frt_minutes, 'resolution_minutes' => $tier->resolution_minutes, 'penalty_type' => $tier->penalty_type->value, 'penalty_value' => (float) $tier->getRawOriginal('penalty_value')])->values()->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/msp/sla-matrices`

- **Route Name**: `msp.sla-matrices.store`
- **Action**: `Modules\SoftwareMspOperations\Http\Controllers\SlaController@storeMatrix`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SoftwareMspOperations\Http\Requests\SaveSlaMatrixRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$required, 'string', 'max:40', Rule::unique('sla_policy_matrices', 'code')->where('tenant_id', $this->tenantId())->ignore($this->route('id'))]`
    - `name`: `[$required, 'string', 'max:160']`
    - `description`: `['nullable', 'string', 'max:2000']`
    - `uses_business_hours`: `['nullable', 'boolean']`
    - `business_hours_calendar_id`: `['nullable', 'uuid', $this->inTenant('esm_business_hours_calendars')]`
    - `warning_percent`: `['nullable', 'integer', 'between:1,99']`
    - `pause_statuses`: `['nullable', 'array']`
    - `pause_statuses.*`: `['string', Rule::in(['pending_customer', 'on_hold'])]`
    - `penalty_cap_percent`: `['nullable', 'numeric', 'between:0,100']`
    - `is_default`: `['nullable', 'boolean']`
    - `is_active`: `['nullable', 'boolean']`
    - `tiers`: `['required', 'array', 'size:4']`
    - `tiers.*.priority`: `['required', Rule::enum(TicketPriority::class), 'distinct']`
    - `tiers.*.frt_minutes`: `['required', 'integer', 'min:1', 'max:525600']`
    - `tiers.*.resolution_minutes`: `['required', 'integer', 'min:1', 'max:525600', 'gte:tiers.*.frt_minutes']`
    - `tiers.*.penalty_type`: `['nullable', Rule::enum(PenaltyType::class)]`
    - `tiers.*.penalty_value`: `['nullable', 'numeric', 'min:0', 'max:10000000']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\SoftwareMspOperations\Http\Resources\SlaMatrixResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `uses_business_hours`: `$this->uses_business_hours`
  - `business_hours_calendar_id`: `$this->business_hours_calendar_id`
  - `warning_percent`: `$this->warning_percent`
  - `pause_statuses`: `array_values((array) $this->pause_statuses)`
  - `penalty_cap_percent`: `$this->penalty_cap_percent !== null ? (float) $this->getRawOriginal('penalty_cap_percent') : null`
  - `is_default`: `$this->is_default`
  - `is_active`: `$this->is_active`
  - `tiers`: `$this->whenLoaded('tiers', fn(): array => $this->tiers->sortBy('priority')->map(static fn($tier): array => ['priority' => $tier->priority, 'frt_minutes' => $tier->frt_minutes, 'resolution_minutes' => $tier->resolution_minutes, 'penalty_type' => $tier->penalty_type->value, 'penalty_value' => (float) $tier->getRawOriginal('penalty_value')])->values()->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/msp/sla-matrices/{id}`

- **Route Name**: `msp.sla-matrices.show`
- **Action**: `Modules\SoftwareMspOperations\Http\Controllers\SlaController@showMatrix`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\SoftwareMspOperations\Http\Resources\SlaMatrixResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `uses_business_hours`: `$this->uses_business_hours`
  - `business_hours_calendar_id`: `$this->business_hours_calendar_id`
  - `warning_percent`: `$this->warning_percent`
  - `pause_statuses`: `array_values((array) $this->pause_statuses)`
  - `penalty_cap_percent`: `$this->penalty_cap_percent !== null ? (float) $this->getRawOriginal('penalty_cap_percent') : null`
  - `is_default`: `$this->is_default`
  - `is_active`: `$this->is_active`
  - `tiers`: `$this->whenLoaded('tiers', fn(): array => $this->tiers->sortBy('priority')->map(static fn($tier): array => ['priority' => $tier->priority, 'frt_minutes' => $tier->frt_minutes, 'resolution_minutes' => $tier->resolution_minutes, 'penalty_type' => $tier->penalty_type->value, 'penalty_value' => (float) $tier->getRawOriginal('penalty_value')])->values()->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/msp/sla-matrices/{id}`

- **Route Name**: `msp.sla-matrices.update`
- **Action**: `Modules\SoftwareMspOperations\Http\Controllers\SlaController@updateMatrix`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SoftwareMspOperations\Http\Requests\SaveSlaMatrixRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$required, 'string', 'max:40', Rule::unique('sla_policy_matrices', 'code')->where('tenant_id', $this->tenantId())->ignore($this->route('id'))]`
    - `name`: `[$required, 'string', 'max:160']`
    - `description`: `['nullable', 'string', 'max:2000']`
    - `uses_business_hours`: `['nullable', 'boolean']`
    - `business_hours_calendar_id`: `['nullable', 'uuid', $this->inTenant('esm_business_hours_calendars')]`
    - `warning_percent`: `['nullable', 'integer', 'between:1,99']`
    - `pause_statuses`: `['nullable', 'array']`
    - `pause_statuses.*`: `['string', Rule::in(['pending_customer', 'on_hold'])]`
    - `penalty_cap_percent`: `['nullable', 'numeric', 'between:0,100']`
    - `is_default`: `['nullable', 'boolean']`
    - `is_active`: `['nullable', 'boolean']`
    - `tiers`: `['required', 'array', 'size:4']`
    - `tiers.*.priority`: `['required', Rule::enum(TicketPriority::class), 'distinct']`
    - `tiers.*.frt_minutes`: `['required', 'integer', 'min:1', 'max:525600']`
    - `tiers.*.resolution_minutes`: `['required', 'integer', 'min:1', 'max:525600', 'gte:tiers.*.frt_minutes']`
    - `tiers.*.penalty_type`: `['nullable', Rule::enum(PenaltyType::class)]`
    - `tiers.*.penalty_value`: `['nullable', 'numeric', 'min:0', 'max:10000000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SoftwareMspOperations\Http\Resources\SlaMatrixResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `uses_business_hours`: `$this->uses_business_hours`
  - `business_hours_calendar_id`: `$this->business_hours_calendar_id`
  - `warning_percent`: `$this->warning_percent`
  - `pause_statuses`: `array_values((array) $this->pause_statuses)`
  - `penalty_cap_percent`: `$this->penalty_cap_percent !== null ? (float) $this->getRawOriginal('penalty_cap_percent') : null`
  - `is_default`: `$this->is_default`
  - `is_active`: `$this->is_active`
  - `tiers`: `$this->whenLoaded('tiers', fn(): array => $this->tiers->sortBy('priority')->map(static fn($tier): array => ['priority' => $tier->priority, 'frt_minutes' => $tier->frt_minutes, 'resolution_minutes' => $tier->resolution_minutes, 'penalty_type' => $tier->penalty_type->value, 'penalty_value' => (float) $tier->getRawOriginal('penalty_value')])->values()->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/msp/sla-matrices/{id}`

- **Route Name**: `msp.sla-matrices.destroy`
- **Action**: `Modules\SoftwareMspOperations\Http\Controllers\SlaController@destroyMatrix`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('matrix_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/msp/sla/credits`

- **Route Name**: `msp.sla.credits.index`
- **Action**: `Modules\SoftwareMspOperations\Http\Controllers\SlaController@credits`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `contract_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\SoftwareMspOperations\Http\Resources\SlaCreditResource`
  - `id`: `$this->id`
  - `msp_contract_id`: `$this->msp_contract_id`
  - `contract_number`: `$this->contract?->contract_number`
  - `period_start`: `$this->period_start?->toDateString()`
  - `period_end`: `$this->period_end?->toDateString()`
  - `breach_count`: `$this->breach_count`
  - `gross_amount`: `(float) $this->getRawOriginal('gross_amount')`
  - `cap_amount`: `$this->cap_amount !== null ? (float) $this->getRawOriginal('cap_amount') : null`
  - `credit_amount`: `(float) $this->getRawOriginal('credit_amount')`
  - `status`: `$this->status->value`
  - `detail`: `(object) ($this->detail ?? ['breaches' => []])`
  - `billing_line_id`: `$this->billing_line_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/msp/sla/credits/compute`

- **Route Name**: `msp.sla.credits.compute`
- **Action**: `Modules\SoftwareMspOperations\Http\Controllers\SlaController@computeCredit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SoftwareMspOperations\Http\Requests\ComputeCreditRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `contract_id`: `['required', 'uuid', $this->inTenant('msp_contracts')]`
    - `period_start`: `['required', 'date']`
    - `period_end`: `['required', 'date', 'after_or_equal:period_start']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\SoftwareMspOperations\Http\Resources\SlaCreditResource`
  - `id`: `$this->id`
  - `msp_contract_id`: `$this->msp_contract_id`
  - `contract_number`: `$this->contract?->contract_number`
  - `period_start`: `$this->period_start?->toDateString()`
  - `period_end`: `$this->period_end?->toDateString()`
  - `breach_count`: `$this->breach_count`
  - `gross_amount`: `(float) $this->getRawOriginal('gross_amount')`
  - `cap_amount`: `$this->cap_amount !== null ? (float) $this->getRawOriginal('cap_amount') : null`
  - `credit_amount`: `(float) $this->getRawOriginal('credit_amount')`
  - `status`: `$this->status->value`
  - `detail`: `(object) ($this->detail ?? ['breaches' => []])`
  - `billing_line_id`: `$this->billing_line_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/msp/sla/credits/{id}/apply`

- **Route Name**: `msp.sla.credits.apply`
- **Action**: `Modules\SoftwareMspOperations\Http\Controllers\SlaController@applyCredit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SoftwareMspOperations\Http\Requests\ActionRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SoftwareMspOperations\Http\Resources\SlaCreditResource`
  - `id`: `$this->id`
  - `msp_contract_id`: `$this->msp_contract_id`
  - `contract_number`: `$this->contract?->contract_number`
  - `period_start`: `$this->period_start?->toDateString()`
  - `period_end`: `$this->period_end?->toDateString()`
  - `breach_count`: `$this->breach_count`
  - `gross_amount`: `(float) $this->getRawOriginal('gross_amount')`
  - `cap_amount`: `$this->cap_amount !== null ? (float) $this->getRawOriginal('cap_amount') : null`
  - `credit_amount`: `(float) $this->getRawOriginal('credit_amount')`
  - `status`: `$this->status->value`
  - `detail`: `(object) ($this->detail ?? ['breaches' => []])`
  - `billing_line_id`: `$this->billing_line_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/msp/sla/credits/{id}/waive`

- **Route Name**: `msp.sla.credits.waive`
- **Action**: `Modules\SoftwareMspOperations\Http\Controllers\SlaController@waiveCredit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SoftwareMspOperations\Http\Requests\ActionRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SoftwareMspOperations\Http\Resources\SlaCreditResource`
  - `id`: `$this->id`
  - `msp_contract_id`: `$this->msp_contract_id`
  - `contract_number`: `$this->contract?->contract_number`
  - `period_start`: `$this->period_start?->toDateString()`
  - `period_end`: `$this->period_end?->toDateString()`
  - `breach_count`: `$this->breach_count`
  - `gross_amount`: `(float) $this->getRawOriginal('gross_amount')`
  - `cap_amount`: `$this->cap_amount !== null ? (float) $this->getRawOriginal('cap_amount') : null`
  - `credit_amount`: `(float) $this->getRawOriginal('credit_amount')`
  - `status`: `$this->status->value`
  - `detail`: `(object) ($this->detail ?? ['breaches' => []])`
  - `billing_line_id`: `$this->billing_line_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/msp/sla/scan`

- **Route Name**: `msp.sla.scan`
- **Action**: `Modules\SoftwareMspOperations\Http\Controllers\SlaController@scan`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SoftwareMspOperations\Http\Requests\ActionRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($sla->scan(), $this->message('scan_done'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/msp/sla/tickets`

- **Route Name**: `msp.sla.tickets.index`
- **Action**: `Modules\SoftwareMspOperations\Http\Controllers\SlaController@timers`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\SoftwareMspOperations\Http\Resources\TicketSlaResource`
  - `id`: `$this->id`
  - `ticket_id`: `$this->ticket_id`
  - `ticket_number`: `$ticket['number'] ?? null`
  - `ticket_subject`: `$ticket['subject'] ?? null`
  - `msp_contract_id`: `$this->msp_contract_id`
  - `priority`: `$this->priority->value`
  - `phase`: `$this->phase->value`
  - `uses_business_hours`: `$this->uses_business_hours`
  - `started_at`: `$this->started_at->toIso8601String()`
  - `first_response_at`: `$this->first_response_at?->toIso8601String()`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `paused_at`: `$open['from'] ?? null`
  - `snapshot`: `app(SlaService::class)->snapshot($this->resource)->toArray()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/msp/sla/tickets/by-ticket/{ticketId}`

- **Route Name**: `msp.sla.tickets.show`
- **Action**: `Modules\SoftwareMspOperations\Http\Controllers\SlaController@timerOfTicket`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp`

#### Parametri di Route e Query String
- **Route Params**: `ticketId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\SoftwareMspOperations\Http\Resources\TicketSlaResource`
  - `id`: `$this->id`
  - `ticket_id`: `$this->ticket_id`
  - `ticket_number`: `$ticket['number'] ?? null`
  - `ticket_subject`: `$ticket['subject'] ?? null`
  - `msp_contract_id`: `$this->msp_contract_id`
  - `priority`: `$this->priority->value`
  - `phase`: `$this->phase->value`
  - `uses_business_hours`: `$this->uses_business_hours`
  - `started_at`: `$this->started_at->toIso8601String()`
  - `first_response_at`: `$this->first_response_at?->toIso8601String()`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `paused_at`: `$open['from'] ?? null`
  - `snapshot`: `app(SlaService::class)->snapshot($this->resource)->toArray()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/msp/tickets/{ticketId}`

- **Route Name**: `msp.tickets.show`
- **Action**: `Modules\SoftwareMspOperations\Http\Controllers\TicketIntegrationController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp`

#### Parametri di Route e Query String
- **Route Params**: `ticketId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\SoftwareMspOperations\Http\Resources\AssetResource`
  - `id`: `$this->id`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `ContactName::of($this->customer)`
  - `asset_tag`: `$this->asset_tag`
  - `name`: `$this->name`
  - `asset_type`: `$this->asset_type->value`
  - `status`: `$this->status->value`
  - `criticality`: `$this->criticality->value`
  - `manufacturer`: `$this->manufacturer`
  - `model`: `$this->model`
  - `serial_number`: `$this->serial_number`
  - `hostname`: `$this->hostname`
  - `ip_address`: `$this->ip_address`
  - `location`: `$this->location`
  - `purchased_on`: `$this->purchased_on?->toDateString()`
  - `warranty_expires_on`: `$this->warranty_expires_on?->toDateString()`
  - `maintenance_expires_on`: `$this->maintenance_expires_on?->toDateString()`
  - `warranty_state`: `$coverage['warranty_state']->value`
  - `maintenance_state`: `$coverage['maintenance_state']->value`
  - `coverage_state`: `$coverage['coverage_state']->value`
  - `days_to_warranty_expiry`: `$coverage['days_to_warranty_expiry']`
  - `custom_attributes`: `(object) ($this->custom_attributes ?? [])`
  - `notes`: `$this->notes`
  - `tickets_count`: `(int) ($this->resource->getAttribute('tickets_count') ?? 0)`
- **JsonResource**: `Modules\SoftwareMspOperations\Http\Resources\ContractResource`
  - `id`: `$this->id`
  - `contract_number`: `$this->contract_number`
  - `name`: `$this->name`
  - `status`: `$this->status->value`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `ContactName::of($this->customer)`
  - `sla_policy_matrix_id`: `$this->sla_policy_matrix_id`
  - `sla_policy_matrix_name`: `$this->slaMatrix?->name`
  - `starts_on`: `$this->starts_on->toDateString()`
  - `ends_on`: `$this->ends_on?->toDateString()`
  - `purchased_hours`: `(float) $this->getRawOriginal('purchased_hours')`
  - `rollover_hours`: `(float) $this->getRawOriginal('rollover_hours')`
  - `consumed_hours`: `(float) $this->getRawOriginal('consumed_hours')`
  - `balance_hours`: `(float) $balance`
  - `total_hours`: `(float) $total`
  - `consumed_percent`: `Decimal::isPositive($total) ? (float) Decimal::round(Decimal::mul(Decimal::div((string) $this->getRawOriginal('consumed_hours'), $total, 8), '100', 6), 2) : 0.0`
  - `min_hours_threshold`: `(float) $threshold`
  - `is_low_balance`: `Decimal::isPositive($threshold) && Decimal::cmp($balance, $threshold, 4) <= 0`
  - `increment_minutes`: `$this->increment_minutes`
  - `grace_minutes`: `$this->grace_minutes`
  - `multiplier_mode`: `$this->multiplier_mode->value`
  - `band_multipliers`: `(object) array_map('floatval', (array) $this->band_multipliers)`
  - `priority_multipliers`: `(object) array_map('floatval', (array) $this->priority_multipliers)`
  - `business_hours`: `$this->business_hours`
  - `timezone`: `$this->timezone`
  - `holiday_country`: `$this->holiday_country`
  - `holiday_region`: `$this->holiday_region`
  - `rollover_policy`: `$this->rollover_policy->value`
  - `rollover_cap_hours`: `$this->rollover_cap_hours !== null ? (float) $this->getRawOriginal('rollover_cap_hours') : null`
  - `auto_renewal_proposal`: `$this->auto_renewal_proposal`
  - `renewal_pack_hours`: `(float) $this->getRawOriginal('renewal_pack_hours')`
  - `renewal_hourly_rate`: `(float) $this->getRawOriginal('renewal_hourly_rate')`
  - `renewal_tax_rate`: `(float) $this->getRawOriginal('renewal_tax_rate')`
  - `monthly_fee`: `(float) $this->getRawOriginal('monthly_fee')`
  - `hourly_rate`: `(float) $this->getRawOriginal('hourly_rate')`
  - `currency`: `$this->currency`
  - `service_contract_id`: `$this->service_contract_id`
  - `financial_links`: `(object) ($this->financial_links ?? [])`
  - `notes`: `$this->notes`
  - `burn_rate_hours_30d`: `$this->resource->getAttribute('burn_rate_hours_30d') !== null ? (float) $this->resource->getAttribute('burn_rate_hours_30d') : null`
  - `days_to_depletion`: `$this->resource->getAttribute('days_to_depletion')`
  - `created_at`: `$this->created_at?->toIso8601String()`
- **JsonResource**: `Modules\SoftwareMspOperations\Http\Resources\TicketSlaResource`
  - `id`: `$this->id`
  - `ticket_id`: `$this->ticket_id`
  - `ticket_number`: `$ticket['number'] ?? null`
  - `ticket_subject`: `$ticket['subject'] ?? null`
  - `msp_contract_id`: `$this->msp_contract_id`
  - `priority`: `$this->priority->value`
  - `phase`: `$this->phase->value`
  - `uses_business_hours`: `$this->uses_business_hours`
  - `started_at`: `$this->started_at->toIso8601String()`
  - `first_response_at`: `$this->first_response_at?->toIso8601String()`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `paused_at`: `$open['from'] ?? null`
  - `snapshot`: `app(SlaService::class)->snapshot($this->resource)->toArray()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($timer !== null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/msp/tickets/{ticketId}/assets`

- **Route Name**: `msp.tickets.assets`
- **Action**: `Modules\SoftwareMspOperations\Http\Controllers\TicketIntegrationController@syncAssets`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp`

#### Parametri di Route e Query String
- **Route Params**: `ticketId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SoftwareMspOperations\Http\Requests\SyncTicketAssetsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `asset_ids`: `['present', 'array', 'max:50']`
    - `asset_ids.*`: `['uuid', $this->inTenant('customer_it_assets')]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SoftwareMspOperations\Http\Resources\AssetResource`
  - `id`: `$this->id`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `ContactName::of($this->customer)`
  - `asset_tag`: `$this->asset_tag`
  - `name`: `$this->name`
  - `asset_type`: `$this->asset_type->value`
  - `status`: `$this->status->value`
  - `criticality`: `$this->criticality->value`
  - `manufacturer`: `$this->manufacturer`
  - `model`: `$this->model`
  - `serial_number`: `$this->serial_number`
  - `hostname`: `$this->hostname`
  - `ip_address`: `$this->ip_address`
  - `location`: `$this->location`
  - `purchased_on`: `$this->purchased_on?->toDateString()`
  - `warranty_expires_on`: `$this->warranty_expires_on?->toDateString()`
  - `maintenance_expires_on`: `$this->maintenance_expires_on?->toDateString()`
  - `warranty_state`: `$coverage['warranty_state']->value`
  - `maintenance_state`: `$coverage['maintenance_state']->value`
  - `coverage_state`: `$coverage['coverage_state']->value`
  - `days_to_warranty_expiry`: `$coverage['days_to_warranty_expiry']`
  - `custom_attributes`: `(object) ($this->custom_attributes ?? [])`
  - `notes`: `$this->notes`
  - `tickets_count`: `(int) ($this->resource->getAttribute('tickets_count') ?? 0)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/msp/tickets/{ticketId}/deduction-preview`

- **Route Name**: `msp.tickets.deduction-preview`
- **Action**: `Modules\SoftwareMspOperations\Http\Controllers\TicketIntegrationController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:msp`

#### Parametri di Route e Query String
- **Route Params**: `ticketId`
- **Query/Input Estratti**:
  - `priority` (default: `''`)
  - `minutes` (default: `0`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(['covered' => false, 'contract_id' => null], $this->message('loaded'))`
- **Inline Response**: `successResponse($ledger->preview($contract, $minutes, CarbonImmutable::now(), $priority), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($contract === null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/portal/msp/assets`

- **Route Name**: `msp.portal.assets`
- **Action**: `Modules\SoftwareMspOperations\Http\Controllers\PortalController@assets`
- **Middleware**: `api`, `App\Http\Middleware\EnsurePortalSession`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200)
- **JsonResource**: `Modules\SoftwareMspOperations\Http\Resources\AssetResource`
  - `id`: `$this->id`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `ContactName::of($this->customer)`
  - `asset_tag`: `$this->asset_tag`
  - `name`: `$this->name`
  - `asset_type`: `$this->asset_type->value`
  - `status`: `$this->status->value`
  - `criticality`: `$this->criticality->value`
  - `manufacturer`: `$this->manufacturer`
  - `model`: `$this->model`
  - `serial_number`: `$this->serial_number`
  - `hostname`: `$this->hostname`
  - `ip_address`: `$this->ip_address`
  - `location`: `$this->location`
  - `purchased_on`: `$this->purchased_on?->toDateString()`
  - `warranty_expires_on`: `$this->warranty_expires_on?->toDateString()`
  - `maintenance_expires_on`: `$this->maintenance_expires_on?->toDateString()`
  - `warranty_state`: `$coverage['warranty_state']->value`
  - `maintenance_state`: `$coverage['maintenance_state']->value`
  - `coverage_state`: `$coverage['coverage_state']->value`
  - `days_to_warranty_expiry`: `$coverage['days_to_warranty_expiry']`
  - `custom_attributes`: `(object) ($this->custom_attributes ?? [])`
  - `notes`: `$this->notes`
  - `tickets_count`: `(int) ($this->resource->getAttribute('tickets_count') ?? 0)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/portal/msp/cloud-subscriptions`

- **Route Name**: `msp.portal.subscriptions`
- **Action**: `Modules\SoftwareMspOperations\Http\Controllers\PortalController@subscriptions`
- **Middleware**: `api`, `App\Http\Middleware\EnsurePortalSession`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200)
- **JsonResource**: `Modules\SoftwareMspOperations\Http\Resources\CloudSubscriptionResource`
  - `id`: `$this->id`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `ContactName::of($this->customer)`
  - `msp_contract_id`: `$this->msp_contract_id`
  - `subscription_id`: `$this->subscription_id`
  - `vendor`: `$this->vendor->value`
  - `sku`: `$this->sku`
  - `product_name`: `$this->product_name`
  - `distributor_ref`: `$this->distributor_ref`
  - `unit`: `$this->unit->value`
  - `quantity`: `(float) $quantity`
  - `unit_price`: `(float) $price`
  - `unit_cost`: `(float) $cost`
  - `margin_percent`: `Decimal::isPositive($price) ? (float) Decimal::round(Decimal::mul(Decimal::div(Decimal::sub($price, $cost, 8), $price, 8), '100', 6), 2) : 0.0`
  - `billing_cycle`: `$this->billing_cycle->value`
  - `billing_anchor`: `$this->billing_anchor->toDateString()`
  - `status`: `$this->status->value`
  - `started_on`: `$this->started_on->toDateString()`
  - `ended_on`: `$this->ended_on?->toDateString()`
  - `billed_through`: `$this->billed_through?->toDateString()`
  - `currency`: `$this->currency`
  - `tax_rate`: `(float) $this->getRawOriginal('tax_rate')`
  - `current_period`: `app(CloudSubscriptionService::class)->currentPeriod($this->resource)`
  - `monthly_equivalent`: `(float) Decimal::money(Decimal::div(Decimal::mul($quantity, $price, 8), (string) $months, 8))`
  - `pending_events`: `(int) ($this->resource->getAttribute('pending_events') ?? 0)`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/portal/msp/cloud-subscriptions/{id}/seat-preview`

- **Route Name**: `msp.portal.seat-preview`
- **Action**: `Modules\SoftwareMspOperations\Http\Controllers\PortalController@seatPreview`
- **Middleware**: `api`, `App\Http\Middleware\EnsurePortalSession`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `effective_date` (default: `now(`)
  - `new_quantity` (default: `''`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **Inline Response**: `successResponse($portal->seatPreview($this->customerId($request), $id, (string) $request->query('new_quantity', ''), $effective), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/portal/msp/cloud-subscriptions/{id}/seat-requests`

- **Route Name**: `msp.portal.seat-request`
- **Action**: `Modules\SoftwareMspOperations\Http\Controllers\PortalController@requestSeats`
- **Middleware**: `api`, `App\Http\Middleware\EnsurePortalSession`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SoftwareMspOperations\Http\Requests\PortalSeatRequestRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `new_quantity`: `['required', 'numeric', 'min:0', 'max:1000000']`
    - `effective_date`: `['required', 'date']`
    - `reason`: `['nullable', 'string', 'max:1000']`

#### Response Schema (Status: 201, 404, 422)
- **JsonResource**: `Modules\SoftwareMspOperations\Http\Resources\SeatEventResource`
  - `id`: `$this->id`
  - `cloud_subscription_id`: `$this->cloud_subscription_id`
  - `event_type`: `$this->event_type->value`
  - `status`: `$this->status->value`
  - `source`: `$this->source`
  - `delta_quantity`: `(float) $this->getRawOriginal('delta_quantity')`
  - `quantity_before`: `(float) $this->getRawOriginal('quantity_before')`
  - `quantity_after`: `(float) $this->getRawOriginal('quantity_after')`
  - `effective_date`: `$this->effective_date->toDateString()`
  - `unit_price`: `(float) $this->getRawOriginal('unit_price')`
  - `period_start`: `$this->period_start?->toDateString()`
  - `period_end`: `$this->period_end?->toDateString()`
  - `period_days`: `$this->period_days`
  - `active_days`: `$this->active_days`
  - `prorata_ratio`: `(float) $this->getRawOriginal('prorata_ratio')`
  - `prorata_amount`: `(float) $this->getRawOriginal('prorata_amount')`
  - `reason`: `$this->reason`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `product_name`: `$this->subscription?->product_name`
  - `customer_name`: `ContactName::of($this->subscription?->customer)`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'subscription.customer'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/portal/msp/contracts/{id}/ledger`

- **Route Name**: `msp.portal.ledger`
- **Action**: `Modules\SoftwareMspOperations\Http\Controllers\PortalController@ledger`
- **Middleware**: `api`, `App\Http\Middleware\EnsurePortalSession`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **JsonResource**: `Modules\SoftwareMspOperations\Http\Resources\DeductionResource`
  - `id`: `$this->id`
  - `msp_contract_id`: `$this->msp_contract_id`
  - `ticket_id`: `$this->ticket_id`
  - `ticket_number`: `$this->ticket_id !== null ? app(TicketLookup::class)->numberOf((string) $this->ticket_id) : null`
  - `kind`: `$this->kind->value`
  - `worked_at`: `$this->worked_at->toIso8601String()`
  - `raw_minutes`: `$this->raw_minutes`
  - `grace_applied`: `$this->grace_applied`
  - `rounded_minutes`: `$this->rounded_minutes`
  - `time_band`: `$this->time_band?->value`
  - `priority`: `$this->priority?->value`
  - `multiplier`: `(float) $this->getRawOriginal('multiplier')`
  - `deducted_hours`: `(float) $this->getRawOriginal('deducted_hours')`
  - `credited_hours`: `(float) $this->getRawOriginal('credited_hours')`
  - `balance_after`: `(float) $this->getRawOriginal('balance_after')`
  - `description`: `$this->description`
  - `reason`: `$this->reason`
  - `reverses_id`: `$this->reverses_id`
  - `is_reversed`: `app(HourLedgerService::class)->isReversed((string) $this->id)`
  - `technician_id`: `$this->technician_id`
  - `operator_user_id`: `$this->operator_user_id`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/portal/msp/overview`

- **Route Name**: `msp.portal.overview`
- **Action**: `Modules\SoftwareMspOperations\Http\Controllers\PortalController@overview`
- **Middleware**: `api`, `App\Http\Middleware\EnsurePortalSession`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200)
- **JsonResource**: `Modules\SoftwareMspOperations\Http\Resources\ContractResource`
  - `id`: `$this->id`
  - `contract_number`: `$this->contract_number`
  - `name`: `$this->name`
  - `status`: `$this->status->value`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `ContactName::of($this->customer)`
  - `sla_policy_matrix_id`: `$this->sla_policy_matrix_id`
  - `sla_policy_matrix_name`: `$this->slaMatrix?->name`
  - `starts_on`: `$this->starts_on->toDateString()`
  - `ends_on`: `$this->ends_on?->toDateString()`
  - `purchased_hours`: `(float) $this->getRawOriginal('purchased_hours')`
  - `rollover_hours`: `(float) $this->getRawOriginal('rollover_hours')`
  - `consumed_hours`: `(float) $this->getRawOriginal('consumed_hours')`
  - `balance_hours`: `(float) $balance`
  - `total_hours`: `(float) $total`
  - `consumed_percent`: `Decimal::isPositive($total) ? (float) Decimal::round(Decimal::mul(Decimal::div((string) $this->getRawOriginal('consumed_hours'), $total, 8), '100', 6), 2) : 0.0`
  - `min_hours_threshold`: `(float) $threshold`
  - `is_low_balance`: `Decimal::isPositive($threshold) && Decimal::cmp($balance, $threshold, 4) <= 0`
  - `increment_minutes`: `$this->increment_minutes`
  - `grace_minutes`: `$this->grace_minutes`
  - `multiplier_mode`: `$this->multiplier_mode->value`
  - `band_multipliers`: `(object) array_map('floatval', (array) $this->band_multipliers)`
  - `priority_multipliers`: `(object) array_map('floatval', (array) $this->priority_multipliers)`
  - `business_hours`: `$this->business_hours`
  - `timezone`: `$this->timezone`
  - `holiday_country`: `$this->holiday_country`
  - `holiday_region`: `$this->holiday_region`
  - `rollover_policy`: `$this->rollover_policy->value`
  - `rollover_cap_hours`: `$this->rollover_cap_hours !== null ? (float) $this->getRawOriginal('rollover_cap_hours') : null`
  - `auto_renewal_proposal`: `$this->auto_renewal_proposal`
  - `renewal_pack_hours`: `(float) $this->getRawOriginal('renewal_pack_hours')`
  - `renewal_hourly_rate`: `(float) $this->getRawOriginal('renewal_hourly_rate')`
  - `renewal_tax_rate`: `(float) $this->getRawOriginal('renewal_tax_rate')`
  - `monthly_fee`: `(float) $this->getRawOriginal('monthly_fee')`
  - `hourly_rate`: `(float) $this->getRawOriginal('hourly_rate')`
  - `currency`: `$this->currency`
  - `service_contract_id`: `$this->service_contract_id`
  - `financial_links`: `(object) ($this->financial_links ?? [])`
  - `notes`: `$this->notes`
  - `burn_rate_hours_30d`: `$this->resource->getAttribute('burn_rate_hours_30d') !== null ? (float) $this->resource->getAttribute('burn_rate_hours_30d') : null`
  - `days_to_depletion`: `$this->resource->getAttribute('days_to_depletion')`
  - `created_at`: `$this->created_at?->toIso8601String()`
- **JsonResource**: `Modules\SoftwareMspOperations\Http\Resources\CloudSubscriptionResource`
  - `id`: `$this->id`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `ContactName::of($this->customer)`
  - `msp_contract_id`: `$this->msp_contract_id`
  - `subscription_id`: `$this->subscription_id`
  - `vendor`: `$this->vendor->value`
  - `sku`: `$this->sku`
  - `product_name`: `$this->product_name`
  - `distributor_ref`: `$this->distributor_ref`
  - `unit`: `$this->unit->value`
  - `quantity`: `(float) $quantity`
  - `unit_price`: `(float) $price`
  - `unit_cost`: `(float) $cost`
  - `margin_percent`: `Decimal::isPositive($price) ? (float) Decimal::round(Decimal::mul(Decimal::div(Decimal::sub($price, $cost, 8), $price, 8), '100', 6), 2) : 0.0`
  - `billing_cycle`: `$this->billing_cycle->value`
  - `billing_anchor`: `$this->billing_anchor->toDateString()`
  - `status`: `$this->status->value`
  - `started_on`: `$this->started_on->toDateString()`
  - `ended_on`: `$this->ended_on?->toDateString()`
  - `billed_through`: `$this->billed_through?->toDateString()`
  - `currency`: `$this->currency`
  - `tax_rate`: `(float) $this->getRawOriginal('tax_rate')`
  - `current_period`: `app(CloudSubscriptionService::class)->currentPeriod($this->resource)`
  - `monthly_equivalent`: `(float) Decimal::money(Decimal::div(Decimal::mul($quantity, $price, 8), (string) $months, 8))`
  - `pending_events`: `(int) ($this->resource->getAttribute('pending_events') ?? 0)`
  - `notes`: `$this->notes`
- **JsonResource**: `Modules\SoftwareMspOperations\Http\Resources\SeatEventResource`
  - `id`: `$this->id`
  - `cloud_subscription_id`: `$this->cloud_subscription_id`
  - `event_type`: `$this->event_type->value`
  - `status`: `$this->status->value`
  - `source`: `$this->source`
  - `delta_quantity`: `(float) $this->getRawOriginal('delta_quantity')`
  - `quantity_before`: `(float) $this->getRawOriginal('quantity_before')`
  - `quantity_after`: `(float) $this->getRawOriginal('quantity_after')`
  - `effective_date`: `$this->effective_date->toDateString()`
  - `unit_price`: `(float) $this->getRawOriginal('unit_price')`
  - `period_start`: `$this->period_start?->toDateString()`
  - `period_end`: `$this->period_end?->toDateString()`
  - `period_days`: `$this->period_days`
  - `active_days`: `$this->active_days`
  - `prorata_ratio`: `(float) $this->getRawOriginal('prorata_ratio')`
  - `prorata_amount`: `(float) $this->getRawOriginal('prorata_amount')`
  - `reason`: `$this->reason`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `product_name`: `$this->subscription?->product_name`
  - `customer_name`: `ContactName::of($this->subscription?->customer)`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/portal/msp/release-notes`

- **Route Name**: `msp.portal.release-notes`
- **Action**: `Modules\SoftwareMspOperations\Http\Controllers\PortalController@releaseNotes`
- **Middleware**: `api`, `App\Http\Middleware\EnsurePortalSession`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200)
- **JsonResource**: `Modules\SoftwareMspOperations\Http\Resources\ReleaseNoteResource`
  - `id`: `$this->id`
  - `product_name`: `$this->product_name`
  - `version`: `$this->version`
  - `title`: `$this->title`
  - `summary`: `$this->summary`
  - `body`: `$this->body`
  - `status`: `$this->status->value`
  - `published_at`: `$this->published_at?->toIso8601String()`
  - `customer_ids`: `$this->customer_ids`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/portal/msp/release-notes/{id}/download`

- **Route Name**: `msp.portal.release-note-download`
- **Action**: `Modules\SoftwareMspOperations\Http\Controllers\PortalController@download`
- **Middleware**: `api`, `App\Http\Middleware\EnsurePortalSession`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/portal/msp/seat-requests`

- **Route Name**: `msp.portal.seat-requests`
- **Action**: `Modules\SoftwareMspOperations\Http\Controllers\PortalController@seatRequests`
- **Middleware**: `api`, `App\Http\Middleware\EnsurePortalSession`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200)
- **JsonResource**: `Modules\SoftwareMspOperations\Http\Resources\SeatEventResource`
  - `id`: `$this->id`
  - `cloud_subscription_id`: `$this->cloud_subscription_id`
  - `event_type`: `$this->event_type->value`
  - `status`: `$this->status->value`
  - `source`: `$this->source`
  - `delta_quantity`: `(float) $this->getRawOriginal('delta_quantity')`
  - `quantity_before`: `(float) $this->getRawOriginal('quantity_before')`
  - `quantity_after`: `(float) $this->getRawOriginal('quantity_after')`
  - `effective_date`: `$this->effective_date->toDateString()`
  - `unit_price`: `(float) $this->getRawOriginal('unit_price')`
  - `period_start`: `$this->period_start?->toDateString()`
  - `period_end`: `$this->period_end?->toDateString()`
  - `period_days`: `$this->period_days`
  - `active_days`: `$this->active_days`
  - `prorata_ratio`: `(float) $this->getRawOriginal('prorata_ratio')`
  - `prorata_amount`: `(float) $this->getRawOriginal('prorata_amount')`
  - `reason`: `$this->reason`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `product_name`: `$this->subscription?->product_name`
  - `customer_name`: `ContactName::of($this->subscription?->customer)`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/portal/msp/seat-requests/{id}/approve`

- **Route Name**: `msp.portal.seat-approve`
- **Action**: `Modules\SoftwareMspOperations\Http\Controllers\PortalController@approve`
- **Middleware**: `api`, `App\Http\Middleware\EnsurePortalSession`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SoftwareMspOperations\Http\Requests\ActionRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 404, 422)
- **JsonResource**: `Modules\SoftwareMspOperations\Http\Resources\SeatEventResource`
  - `id`: `$this->id`
  - `cloud_subscription_id`: `$this->cloud_subscription_id`
  - `event_type`: `$this->event_type->value`
  - `status`: `$this->status->value`
  - `source`: `$this->source`
  - `delta_quantity`: `(float) $this->getRawOriginal('delta_quantity')`
  - `quantity_before`: `(float) $this->getRawOriginal('quantity_before')`
  - `quantity_after`: `(float) $this->getRawOriginal('quantity_after')`
  - `effective_date`: `$this->effective_date->toDateString()`
  - `unit_price`: `(float) $this->getRawOriginal('unit_price')`
  - `period_start`: `$this->period_start?->toDateString()`
  - `period_end`: `$this->period_end?->toDateString()`
  - `period_days`: `$this->period_days`
  - `active_days`: `$this->active_days`
  - `prorata_ratio`: `(float) $this->getRawOriginal('prorata_ratio')`
  - `prorata_amount`: `(float) $this->getRawOriginal('prorata_amount')`
  - `reason`: `$this->reason`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `product_name`: `$this->subscription?->product_name`
  - `customer_name`: `ContactName::of($this->subscription?->customer)`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'subscription.customer'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/portal/msp/seat-requests/{id}/reject`

- **Route Name**: `msp.portal.seat-reject`
- **Action**: `Modules\SoftwareMspOperations\Http\Controllers\PortalController@reject`
- **Middleware**: `api`, `App\Http\Middleware\EnsurePortalSession`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SoftwareMspOperations\Http\Requests\ActionRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 404, 422)
- **JsonResource**: `Modules\SoftwareMspOperations\Http\Resources\SeatEventResource`
  - `id`: `$this->id`
  - `cloud_subscription_id`: `$this->cloud_subscription_id`
  - `event_type`: `$this->event_type->value`
  - `status`: `$this->status->value`
  - `source`: `$this->source`
  - `delta_quantity`: `(float) $this->getRawOriginal('delta_quantity')`
  - `quantity_before`: `(float) $this->getRawOriginal('quantity_before')`
  - `quantity_after`: `(float) $this->getRawOriginal('quantity_after')`
  - `effective_date`: `$this->effective_date->toDateString()`
  - `unit_price`: `(float) $this->getRawOriginal('unit_price')`
  - `period_start`: `$this->period_start?->toDateString()`
  - `period_end`: `$this->period_end?->toDateString()`
  - `period_days`: `$this->period_days`
  - `active_days`: `$this->active_days`
  - `prorata_ratio`: `(float) $this->getRawOriginal('prorata_ratio')`
  - `prorata_amount`: `(float) $this->getRawOriginal('prorata_amount')`
  - `reason`: `$this->reason`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `product_name`: `$this->subscription?->product_name`
  - `customer_name`: `ContactName::of($this->subscription?->customer)`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'subscription.customer'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/portal/msp/tickets`

- **Route Name**: `msp.portal.tickets`
- **Action**: `Modules\SoftwareMspOperations\Http\Controllers\PortalController@openTicket`
- **Middleware**: `api`, `App\Http\Middleware\EnsurePortalSession`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SoftwareMspOperations\Http\Requests\PortalTicketRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `subject`: `['required', 'string', 'max:200']`
    - `description`: `['required', 'string', 'max:5000']`
    - `priority`: `['nullable', Rule::in(['low', 'medium', 'high', 'critical'])]`
    - `asset_ids`: `['nullable', 'array', 'max:20']`
    - `asset_ids.*`: `['uuid']`

#### Response Schema (Status: 201, 404, 422)
- **Inline Response**: `createdResponse(['id' => (string) $ticket->id, 'ticket_number' => (string) $ticket->ticket_number], $this->message('portal_ticket_created'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

