# Modulo: SERVICE MANAGEMENT

Totale endpoint: **181**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/esm/changes` | `api.v1.esm.changes.index` | `Modules\ServiceManagement\Http\Controllers\ITSMController@changes` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/esm/changes` | `api.v1.esm.changes.store` | `Modules\ServiceManagement\Http\Controllers\ITSMController@storeChange` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/esm/changes/{change}/approve` | `api.v1.esm.changes.approve` | `Modules\ServiceManagement\Http\Controllers\ITSMController@approveChange` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/esm/csat` | `api.v1.esm.csat.store` | `Modules\ServiceManagement\Http\Controllers\ServiceContractController@submitCsat` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `GET|HEAD` | `/api/v1/esm/equipment-passports` | `api.v1.esm.equipment-passports.index` | `Modules\ServiceManagement\Http\Controllers\EquipmentPassportController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/esm/equipment-passports` | `api.v1.esm.equipment-passports.store` | `Modules\ServiceManagement\Http\Controllers\EquipmentPassportController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `GET|HEAD` | `/api/v1/esm/equipment-passports/lookup` | `api.v1.esm.equipment-passports.lookup` | `Modules\ServiceManagement\Http\Controllers\EquipmentPassportController@lookup` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `GET|HEAD` | `/api/v1/esm/equipment-passports/{passport}` | `api.v1.esm.equipment-passports.show` | `Modules\ServiceManagement\Http\Controllers\EquipmentPassportController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `PUT` | `/api/v1/esm/equipment-passports/{passport}` | `api.v1.esm.equipment-passports.update` | `Modules\ServiceManagement\Http\Controllers\EquipmentPassportController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/esm/equipment-passports/{passport}/extensions` | `api.v1.esm.equipment-passports.extensions.store` | `Modules\ServiceManagement\Http\Controllers\EquipmentPassportController@storeExtension` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `GET|HEAD` | `/api/v1/esm/equipment-passports/{passport}/genealogy` | `api.v1.esm.equipment-passports.genealogy` | `Modules\ServiceManagement\Http\Controllers\EquipmentPassportController@genealogy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `GET|HEAD` | `/api/v1/esm/equipment-passports/{passport}/history` | `api.v1.esm.equipment-passports.history` | `Modules\ServiceManagement\Http\Controllers\MaintenanceContractController@assetHistory` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `GET|HEAD` | `/api/v1/esm/helpdesk/breach-risk` | `api.v1.esm.helpdesk.breach-risk` | `Modules\ServiceManagement\Http\Controllers\HelpdeskSlaController@breachRisk` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `GET|HEAD` | `/api/v1/esm/helpdesk/business-hours` | `api.v1.esm.helpdesk.business-hours.index` | `Modules\ServiceManagement\Http\Controllers\HelpdeskAutomationController@businessHours` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/esm/helpdesk/business-hours` | `api.v1.esm.helpdesk.business-hours.store` | `Modules\ServiceManagement\Http\Controllers\HelpdeskAutomationController@storeBusinessHours` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `PATCH` | `/api/v1/esm/helpdesk/business-hours/{id}` | `api.v1.esm.helpdesk.business-hours.update` | `Modules\ServiceManagement\Http\Controllers\HelpdeskAutomationController@updateBusinessHours` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `DELETE` | `/api/v1/esm/helpdesk/business-hours/{id}` | `api.v1.esm.helpdesk.business-hours.destroy` | `Modules\ServiceManagement\Http\Controllers\HelpdeskAutomationController@destroyBusinessHours` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `GET|HEAD` | `/api/v1/esm/helpdesk/canned-responses` | `api.v1.esm.helpdesk.canned-responses.index` | `Modules\ServiceManagement\Http\Controllers\AgentToolsController@cannedResponses` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/esm/helpdesk/canned-responses` | `api.v1.esm.helpdesk.canned-responses.store` | `Modules\ServiceManagement\Http\Controllers\AgentToolsController@storeCannedResponse` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `PATCH` | `/api/v1/esm/helpdesk/canned-responses/{id}` | `api.v1.esm.helpdesk.canned-responses.update` | `Modules\ServiceManagement\Http\Controllers\AgentToolsController@updateCannedResponse` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `DELETE` | `/api/v1/esm/helpdesk/canned-responses/{id}` | `api.v1.esm.helpdesk.canned-responses.destroy` | `Modules\ServiceManagement\Http\Controllers\AgentToolsController@destroyCannedResponse` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `GET|HEAD` | `/api/v1/esm/helpdesk/escalation-chains` | `api.v1.esm.helpdesk.escalation-chains.index` | `Modules\ServiceManagement\Http\Controllers\HelpdeskSlaController@chains` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/esm/helpdesk/escalation-chains` | `api.v1.esm.helpdesk.escalation-chains.store` | `Modules\ServiceManagement\Http\Controllers\HelpdeskSlaController@storeChain` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `PATCH` | `/api/v1/esm/helpdesk/escalation-chains/{id}` | `api.v1.esm.helpdesk.escalation-chains.update` | `Modules\ServiceManagement\Http\Controllers\HelpdeskSlaController@updateChain` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `DELETE` | `/api/v1/esm/helpdesk/escalation-chains/{id}` | `api.v1.esm.helpdesk.escalation-chains.destroy` | `Modules\ServiceManagement\Http\Controllers\HelpdeskSlaController@destroyChain` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `GET|HEAD` | `/api/v1/esm/helpdesk/holidays` | `api.v1.esm.helpdesk.holidays` | `Modules\ServiceManagement\Http\Controllers\HelpdeskSlaController@holidays` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `GET|HEAD` | `/api/v1/esm/helpdesk/macros` | `api.v1.esm.helpdesk.macros.index` | `Modules\ServiceManagement\Http\Controllers\AgentToolsController@macros` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/esm/helpdesk/macros` | `api.v1.esm.helpdesk.macros.store` | `Modules\ServiceManagement\Http\Controllers\AgentToolsController@storeMacro` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `PATCH` | `/api/v1/esm/helpdesk/macros/{id}` | `api.v1.esm.helpdesk.macros.update` | `Modules\ServiceManagement\Http\Controllers\AgentToolsController@updateMacro` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `DELETE` | `/api/v1/esm/helpdesk/macros/{id}` | `api.v1.esm.helpdesk.macros.destroy` | `Modules\ServiceManagement\Http\Controllers\AgentToolsController@destroyMacro` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `GET|HEAD` | `/api/v1/esm/helpdesk/mailboxes` | `api.v1.esm.helpdesk.mailboxes.index` | `Modules\ServiceManagement\Http\Controllers\SupportMailboxController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/esm/helpdesk/mailboxes` | `api.v1.esm.helpdesk.mailboxes.store` | `Modules\ServiceManagement\Http\Controllers\SupportMailboxController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `PATCH` | `/api/v1/esm/helpdesk/mailboxes/{id}` | `api.v1.esm.helpdesk.mailboxes.update` | `Modules\ServiceManagement\Http\Controllers\SupportMailboxController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `DELETE` | `/api/v1/esm/helpdesk/mailboxes/{id}` | `api.v1.esm.helpdesk.mailboxes.destroy` | `Modules\ServiceManagement\Http\Controllers\SupportMailboxController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `GET|HEAD` | `/api/v1/esm/helpdesk/mailboxes/{id}/messages` | `api.v1.esm.helpdesk.mailboxes.messages` | `Modules\ServiceManagement\Http\Controllers\SupportMailboxController@messages` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/esm/helpdesk/mailboxes/{id}/poll` | `api.v1.esm.helpdesk.mailboxes.poll` | `Modules\ServiceManagement\Http\Controllers\SupportMailboxController@poll` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `GET|HEAD` | `/api/v1/esm/helpdesk/metrics` | `api.v1.esm.helpdesk.metrics` | `Modules\ServiceManagement\Http\Controllers\HelpdeskSlaController@metrics` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `GET|HEAD` | `/api/v1/esm/helpdesk/notification-preferences` | `api.v1.esm.helpdesk.notification-preferences.show` | `Modules\ServiceManagement\Http\Controllers\HelpdeskNotificationController@preferences` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `PUT` | `/api/v1/esm/helpdesk/notification-preferences` | `api.v1.esm.helpdesk.notification-preferences.update` | `Modules\ServiceManagement\Http\Controllers\HelpdeskNotificationController@updatePreferences` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `GET|HEAD` | `/api/v1/esm/helpdesk/notifications` | `api.v1.esm.helpdesk.notifications.index` | `Modules\ServiceManagement\Http\Controllers\HelpdeskNotificationController@notifications` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/esm/helpdesk/notifications/{id}/read` | `api.v1.esm.helpdesk.notifications.read` | `Modules\ServiceManagement\Http\Controllers\HelpdeskNotificationController@markRead` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `GET|HEAD` | `/api/v1/esm/helpdesk/priority-matrix` | `api.v1.esm.helpdesk.priority-matrix` | `Modules\ServiceManagement\Http\Controllers\HelpdeskTicketController@priorityMatrix` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `GET|HEAD` | `/api/v1/esm/helpdesk/reports` | `api.v1.esm.helpdesk.reports` | `Modules\ServiceManagement\Http\Controllers\HelpdeskReportController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `GET|HEAD` | `/api/v1/esm/helpdesk/routing-rules` | `api.v1.esm.helpdesk.routing-rules.index` | `Modules\ServiceManagement\Http\Controllers\HelpdeskAutomationController@routingRules` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/esm/helpdesk/routing-rules` | `api.v1.esm.helpdesk.routing-rules.store` | `Modules\ServiceManagement\Http\Controllers\HelpdeskAutomationController@storeRoutingRule` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `PATCH` | `/api/v1/esm/helpdesk/routing-rules/{id}` | `api.v1.esm.helpdesk.routing-rules.update` | `Modules\ServiceManagement\Http\Controllers\HelpdeskAutomationController@updateRoutingRule` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `DELETE` | `/api/v1/esm/helpdesk/routing-rules/{id}` | `api.v1.esm.helpdesk.routing-rules.destroy` | `Modules\ServiceManagement\Http\Controllers\HelpdeskAutomationController@destroyRoutingRule` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `GET|HEAD` | `/api/v1/esm/helpdesk/settings` | `api.v1.esm.helpdesk.settings.show` | `Modules\ServiceManagement\Http\Controllers\HelpdeskAutomationController@settings` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `PUT` | `/api/v1/esm/helpdesk/settings` | `api.v1.esm.helpdesk.settings.update` | `Modules\ServiceManagement\Http\Controllers\HelpdeskAutomationController@updateSettings` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `PUT` | `/api/v1/esm/helpdesk/sla-policies/{id}/settings` | `api.v1.esm.helpdesk.sla-policies.settings` | `Modules\ServiceManagement\Http\Controllers\HelpdeskSlaController@updatePolicySettings` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `PUT` | `/api/v1/esm/helpdesk/teams/{id}/assignment` | `api.v1.esm.helpdesk.teams.assignment` | `Modules\ServiceManagement\Http\Controllers\HelpdeskAutomationController@updateTeamAssignment` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `GET|HEAD` | `/api/v1/esm/helpdesk/views` | `api.v1.esm.helpdesk.views.index` | `Modules\ServiceManagement\Http\Controllers\AgentToolsController@views` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/esm/helpdesk/views` | `api.v1.esm.helpdesk.views.store` | `Modules\ServiceManagement\Http\Controllers\AgentToolsController@storeView` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `PATCH` | `/api/v1/esm/helpdesk/views/{id}` | `api.v1.esm.helpdesk.views.update` | `Modules\ServiceManagement\Http\Controllers\AgentToolsController@updateView` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `DELETE` | `/api/v1/esm/helpdesk/views/{id}` | `api.v1.esm.helpdesk.views.destroy` | `Modules\ServiceManagement\Http\Controllers\AgentToolsController@destroyView` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `GET|HEAD` | `/api/v1/esm/incidents` | `api.v1.esm.incidents.index` | `Modules\ServiceManagement\Http\Controllers\ITSMController@incidents` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/esm/incidents` | `api.v1.esm.incidents.store` | `Modules\ServiceManagement\Http\Controllers\ITSMController@storeIncident` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/esm/incidents/{incident}/resolve` | `api.v1.esm.incidents.resolve` | `Modules\ServiceManagement\Http\Controllers\ITSMController@resolveIncident` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `GET|HEAD` | `/api/v1/esm/kb/articles` | `api.v1.esm.kb.articles.index` | `Modules\ServiceManagement\Http\Controllers\KnowledgeBaseController@articles` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/esm/kb/articles` | `api.v1.esm.kb.articles.store` | `Modules\ServiceManagement\Http\Controllers\KnowledgeBaseController@storeArticle` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `GET|HEAD` | `/api/v1/esm/kb/articles/{id}` | `api.v1.esm.kb.articles.show` | `Modules\ServiceManagement\Http\Controllers\KnowledgeBaseController@showArticle` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `PATCH` | `/api/v1/esm/kb/articles/{id}` | `api.v1.esm.kb.articles.update` | `Modules\ServiceManagement\Http\Controllers\KnowledgeBaseController@updateArticle` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `DELETE` | `/api/v1/esm/kb/articles/{id}` | `api.v1.esm.kb.articles.destroy` | `Modules\ServiceManagement\Http\Controllers\KnowledgeBaseController@destroyArticle` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `GET|HEAD` | `/api/v1/esm/kb/articles/{id}/versions` | `api.v1.esm.kb.articles.versions` | `Modules\ServiceManagement\Http\Controllers\KnowledgeBaseController@versions` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/esm/kb/articles/{id}/versions/{version}/restore` | `api.v1.esm.kb.articles.versions.restore` | `Modules\ServiceManagement\Http\Controllers\KnowledgeBaseController@restoreVersion` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `GET|HEAD` | `/api/v1/esm/kb/categories` | `api.v1.esm.kb.categories.index` | `Modules\ServiceManagement\Http\Controllers\KnowledgeBaseController@categories` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/esm/kb/categories` | `api.v1.esm.kb.categories.store` | `Modules\ServiceManagement\Http\Controllers\KnowledgeBaseController@storeCategory` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `PATCH` | `/api/v1/esm/kb/categories/{id}` | `api.v1.esm.kb.categories.update` | `Modules\ServiceManagement\Http\Controllers\KnowledgeBaseController@updateCategory` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `DELETE` | `/api/v1/esm/kb/categories/{id}` | `api.v1.esm.kb.categories.destroy` | `Modules\ServiceManagement\Http\Controllers\KnowledgeBaseController@destroyCategory` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `GET|HEAD` | `/api/v1/esm/loaners` | `api.v1.esm.loaners.index` | `Modules\ServiceManagement\Http\Controllers\LoanerController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/esm/loaners/{loaner}/mark-lost` | `api.v1.esm.loaners.mark-lost` | `Modules\ServiceManagement\Http\Controllers\LoanerController@markLost` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/esm/loaners/{loaner}/return` | `api.v1.esm.loaners.return` | `Modules\ServiceManagement\Http\Controllers\LoanerController@markReturned` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `GET|HEAD` | `/api/v1/esm/problems` | `api.v1.esm.problems.index` | `Modules\ServiceManagement\Http\Controllers\ITSMController@problems` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `GET|HEAD` | `/api/v1/esm/rma-orders` | `api.v1.esm.rma-orders.index` | `Modules\ServiceManagement\Http\Controllers\RmaOrderController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/esm/rma-orders` | `api.v1.esm.rma-orders.store` | `Modules\ServiceManagement\Http\Controllers\RmaOrderController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `GET|HEAD` | `/api/v1/esm/rma-orders/board` | `api.v1.esm.rma-orders.board` | `Modules\ServiceManagement\Http\Controllers\RmaKanbanController` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `GET|HEAD` | `/api/v1/esm/rma-orders/{rmaOrder}` | `api.v1.esm.rma-orders.show` | `Modules\ServiceManagement\Http\Controllers\RmaOrderController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/esm/rma-orders/{rmaOrder}/cancel` | `api.v1.esm.rma-orders.cancel` | `Modules\ServiceManagement\Http\Controllers\RmaOrderController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/esm/rma-orders/{rmaOrder}/close` | `api.v1.esm.rma-orders.close` | `Modules\ServiceManagement\Http\Controllers\RmaOrderController@close` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/esm/rma-orders/{rmaOrder}/complete-repair` | `api.v1.esm.rma-orders.complete-repair` | `Modules\ServiceManagement\Http\Controllers\RmaOrderController@completeRepair` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/esm/rma-orders/{rmaOrder}/diagnosis` | `api.v1.esm.rma-orders.diagnosis` | `Modules\ServiceManagement\Http\Controllers\RmaOrderController@diagnosis` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/esm/rma-orders/{rmaOrder}/estimate/approve` | `api.v1.esm.rma-orders.estimate.approve` | `Modules\ServiceManagement\Http\Controllers\RmaOrderController@approveEstimate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/esm/rma-orders/{rmaOrder}/estimate/decline` | `api.v1.esm.rma-orders.estimate.decline` | `Modules\ServiceManagement\Http\Controllers\RmaOrderController@declineEstimate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/esm/rma-orders/{rmaOrder}/estimate/resend` | `api.v1.esm.rma-orders.estimate.resend` | `Modules\ServiceManagement\Http\Controllers\RmaOrderController@resendEstimate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `GET|HEAD` | `/api/v1/esm/rma-orders/{rmaOrder}/label` | `api.v1.esm.rma-orders.label` | `Modules\ServiceManagement\Http\Controllers\RmaOrderController@label` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/esm/rma-orders/{rmaOrder}/loaners` | `api.v1.esm.rma-orders.loaners.store` | `Modules\ServiceManagement\Http\Controllers\LoanerController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/esm/rma-orders/{rmaOrder}/parts-received` | `api.v1.esm.rma-orders.parts-received` | `Modules\ServiceManagement\Http\Controllers\RmaOrderController@partsReceived` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/esm/rma-orders/{rmaOrder}/receive` | `api.v1.esm.rma-orders.receive` | `Modules\ServiceManagement\Http\Controllers\RmaOrderController@receive` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/esm/rma-orders/{rmaOrder}/return` | `api.v1.esm.rma-orders.return` | `Modules\ServiceManagement\Http\Controllers\RmaOrderController@returnToCustomer` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/esm/rma-orders/{rmaOrder}/tracking-token` | `api.v1.esm.rma-orders.tracking-token` | `Modules\ServiceManagement\Http\Controllers\RmaOrderController@regenerateTrackingToken` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `GET|HEAD` | `/api/v1/esm/service-contracts` | `api.v1.esm.service-contracts.index` | `Modules\ServiceManagement\Http\Controllers\ServiceContractController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/esm/service-contracts` | `api.v1.esm.service-contracts.store` | `Modules\ServiceManagement\Http\Controllers\MaintenanceContractController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `GET|HEAD` | `/api/v1/esm/service-contracts/{serviceContract}` | `api.v1.esm.service-contracts.show` | `Modules\ServiceManagement\Http\Controllers\ServiceContractController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `PUT` | `/api/v1/esm/service-contracts/{serviceContract}` | `api.v1.esm.service-contracts.update` | `Modules\ServiceManagement\Http\Controllers\MaintenanceContractController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/esm/service-contracts/{serviceContract}/hours/adjust` | `api.v1.esm.service-contracts.adjust` | `Modules\ServiceManagement\Http\Controllers\MaintenanceContractController@adjust` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/esm/service-contracts/{serviceContract}/hours/top-up` | `api.v1.esm.service-contracts.top-up` | `Modules\ServiceManagement\Http\Controllers\MaintenanceContractController@topUp` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `GET|HEAD` | `/api/v1/esm/service-contracts/{serviceContract}/ledger` | `api.v1.esm.service-contracts.ledger` | `Modules\ServiceManagement\Http\Controllers\MaintenanceContractController@ledger` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/esm/service-contracts/{serviceContract}/residual-report` | `api.v1.esm.service-contracts.residual-report` | `Modules\ServiceManagement\Http\Controllers\MaintenanceContractController@sendReport` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `GET|HEAD` | `/api/v1/esm/tickets` | `api.v1.esm.tickets.index` | `Modules\ServiceManagement\Http\Controllers\TicketController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/esm/tickets` | `api.v1.esm.tickets.store` | `Modules\ServiceManagement\Http\Controllers\TicketController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/esm/tickets/bulk` | `api.v1.esm.tickets.bulk` | `Modules\ServiceManagement\Http\Controllers\HelpdeskTicketController@bulk` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `GET|HEAD` | `/api/v1/esm/tickets/{ticket}` | `api.v1.esm.tickets.show` | `Modules\ServiceManagement\Http\Controllers\TicketController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `PATCH` | `/api/v1/esm/tickets/{ticket}` | `api.v1.esm.tickets.update` | `Modules\ServiceManagement\Http\Controllers\HelpdeskTicketController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `GET|HEAD` | `/api/v1/esm/tickets/{ticket}/activities` | `api.v1.esm.tickets.activities` | `Modules\ServiceManagement\Http\Controllers\HelpdeskTicketController@activities` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/esm/tickets/{ticket}/assign` | `api.v1.esm.tickets.assign` | `Modules\ServiceManagement\Http\Controllers\TicketController@assign` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `GET|HEAD` | `/api/v1/esm/tickets/{ticket}/attachments/{attachment}` | `api.v1.esm.tickets.attachments.show` | `Modules\ServiceManagement\Http\Controllers\TicketConversationController@downloadAttachment` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/esm/tickets/{ticket}/auto-assign` | `api.v1.esm.tickets.auto-assign` | `Modules\ServiceManagement\Http\Controllers\HelpdeskTicketController@autoAssign` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/esm/tickets/{ticket}/canned-responses/{id}/render` | `api.v1.esm.tickets.canned-responses.render` | `Modules\ServiceManagement\Http\Controllers\AgentToolsController@renderCannedResponse` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/esm/tickets/{ticket}/close` | `api.v1.esm.tickets.close` | `Modules\ServiceManagement\Http\Controllers\TicketController@close` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `GET|HEAD` | `/api/v1/esm/tickets/{ticket}/customer-context` | `api.v1.esm.tickets.customer-context` | `Modules\ServiceManagement\Http\Controllers\HelpdeskSlaController@customerContext` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/esm/tickets/{ticket}/escalate-to-field-service` | `api.v1.esm.tickets.escalate-to-field-service` | `Modules\ServiceManagement\Http\Controllers\CustomerLifecycleController@escalateToFieldService` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/esm/tickets/{ticket}/escalate/field-service` | `api.v1.esm.tickets.escalate.field-service` | `Modules\ServiceManagement\Http\Controllers\HelpdeskSlaController@toFieldService` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/esm/tickets/{ticket}/escalate/rma` | `api.v1.esm.tickets.escalate.rma` | `Modules\ServiceManagement\Http\Controllers\HelpdeskSlaController@toRma` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `GET|HEAD` | `/api/v1/esm/tickets/{ticket}/escalations` | `api.v1.esm.tickets.escalations` | `Modules\ServiceManagement\Http\Controllers\HelpdeskSlaController@escalations` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `GET|HEAD` | `/api/v1/esm/tickets/{ticket}/knowledge-links` | `api.v1.esm.tickets.knowledge-links.index` | `Modules\ServiceManagement\Http\Controllers\KnowledgeBaseController@ticketLinks` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/esm/tickets/{ticket}/knowledge-links` | `api.v1.esm.tickets.knowledge-links.store` | `Modules\ServiceManagement\Http\Controllers\KnowledgeBaseController@linkTicket` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `DELETE` | `/api/v1/esm/tickets/{ticket}/knowledge-links/{id}` | `api.v1.esm.tickets.knowledge-links.destroy` | `Modules\ServiceManagement\Http\Controllers\KnowledgeBaseController@unlinkTicket` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/esm/tickets/{ticket}/macros/{id}/apply` | `api.v1.esm.tickets.macros.apply` | `Modules\ServiceManagement\Http\Controllers\AgentToolsController@applyMacro` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/esm/tickets/{ticket}/merge` | `api.v1.esm.tickets.merge` | `Modules\ServiceManagement\Http\Controllers\HelpdeskTicketController@merge` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `GET|HEAD` | `/api/v1/esm/tickets/{ticket}/messages` | `api.v1.esm.tickets.messages.index` | `Modules\ServiceManagement\Http\Controllers\TicketConversationController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/esm/tickets/{ticket}/messages` | `api.v1.esm.tickets.messages.store` | `Modules\ServiceManagement\Http\Controllers\TicketConversationController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/esm/tickets/{ticket}/read` | `api.v1.esm.tickets.read` | `Modules\ServiceManagement\Http\Controllers\TicketConversationController@markRead` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/esm/tickets/{ticket}/reopen` | `api.v1.esm.tickets.reopen` | `Modules\ServiceManagement\Http\Controllers\HelpdeskTicketController@reopen` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/esm/tickets/{ticket}/resolve` | `api.v1.esm.tickets.resolve` | `Modules\ServiceManagement\Http\Controllers\TicketController@resolve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/esm/tickets/{ticket}/split` | `api.v1.esm.tickets.split` | `Modules\ServiceManagement\Http\Controllers\HelpdeskTicketController@split` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/esm/tickets/{ticket}/status` | `api.v1.esm.tickets.status` | `Modules\ServiceManagement\Http\Controllers\HelpdeskTicketController@changeStatus` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `GET|HEAD` | `/api/v1/esm/tickets/{ticket}/time-entries` | `api.v1.esm.tickets.time-entries.index` | `Modules\ServiceManagement\Http\Controllers\HelpdeskSlaController@timeEntries` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/esm/tickets/{ticket}/time-entries` | `api.v1.esm.tickets.time-entries.store` | `Modules\ServiceManagement\Http\Controllers\HelpdeskSlaController@logTime` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `GET|HEAD` | `/api/v1/esm/tickets/{ticket}/watchers` | `api.v1.esm.tickets.watchers.index` | `Modules\ServiceManagement\Http\Controllers\HelpdeskTicketController@watchers` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/esm/tickets/{ticket}/watchers` | `api.v1.esm.tickets.watchers.store` | `Modules\ServiceManagement\Http\Controllers\HelpdeskTicketController@addWatcher` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `DELETE` | `/api/v1/esm/tickets/{ticket}/watchers/{user}` | `api.v1.esm.tickets.watchers.destroy` | `Modules\ServiceManagement\Http\Controllers\HelpdeskTicketController@removeWatcher` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `GET|HEAD` | `/api/v1/esm/vendor-claims` | `api.v1.esm.vendor-claims.index` | `Modules\ServiceManagement\Http\Controllers\VendorClaimController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `GET|HEAD` | `/api/v1/esm/vendor-claims/{vendorClaim}` | `api.v1.esm.vendor-claims.show` | `Modules\ServiceManagement\Http\Controllers\VendorClaimController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `PATCH` | `/api/v1/esm/vendor-claims/{vendorClaim}` | `api.v1.esm.vendor-claims.update` | `Modules\ServiceManagement\Http\Controllers\VendorClaimController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/esm/vendor-claims/{vendorClaim}/transition` | `api.v1.esm.vendor-claims.transition` | `Modules\ServiceManagement\Http\Controllers\VendorClaimController@transition` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `GET|HEAD` | `/api/v1/esm/work-orders` | `api.v1.esm.work-orders.index` | `Modules\ServiceManagement\Http\Controllers\WorkOrderController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/esm/work-orders` | `api.v1.esm.work-orders.store` | `Modules\ServiceManagement\Http\Controllers\WorkOrderController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `GET|HEAD` | `/api/v1/esm/work-orders/{workOrder}` | `api.v1.esm.work-orders.show` | `Modules\ServiceManagement\Http\Controllers\WorkOrderController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/esm/work-orders/{workOrder}/complete` | `api.v1.esm.work-orders.complete` | `Modules\ServiceManagement\Http\Controllers\WorkOrderController@complete` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/esm/work-orders/{workOrder}/dispatch` | `api.v1.esm.work-orders.dispatch` | `Modules\ServiceManagement\Http\Controllers\WorkOrderController@dispatch` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/esm/work-orders/{workOrder}/invoice` | `api.v1.esm.work-orders.invoice` | `Modules\ServiceManagement\Http\Controllers\WorkOrderController@invoice` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/esm/work-orders/{workOrder}/parts` | `api.v1.esm.work-orders.parts` | `Modules\ServiceManagement\Http\Controllers\WorkOrderController@consumePart` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/esm/work-orders/{workOrder}/record-visit` | `api.v1.esm.work-orders.record-visit` | `Modules\ServiceManagement\Http\Controllers\WorkOrderController@recordVisit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/esm/work-orders/{workOrder}/schedule` | `api.v1.esm.work-orders.schedule` | `Modules\ServiceManagement\Http\Controllers\WorkOrderController@schedule` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `GET|HEAD` | `/api/v1/fsm/board` | `api.v1.fsm.board` | `Modules\ServiceManagement\Http\Controllers\FieldServiceManagementController@board` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `GET|HEAD` | `/api/v1/fsm/equipment` | `api.v1.fsm.equipment.index` | `Modules\ServiceManagement\Http\Controllers\FieldServiceManagementController@equipment` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `PATCH` | `/api/v1/fsm/equipment/{equipment}/meters` | `api.v1.fsm.equipment.meters` | `Modules\ServiceManagement\Http\Controllers\FieldServiceManagementController@updateMeters` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `GET|HEAD` | `/api/v1/fsm/equipment/{equipment}/service-history` | `api.v1.fsm.equipment.history` | `Modules\ServiceManagement\Http\Controllers\FieldServiceManagementController@equipmentHistory` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `GET|HEAD` | `/api/v1/fsm/maintenance-contracts` | `api.v1.fsm.contracts.index` | `Modules\ServiceManagement\Http\Controllers\FieldServiceManagementController@contracts` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/fsm/maintenance-contracts` | `api.v1.fsm.contracts.store` | `Modules\ServiceManagement\Http\Controllers\FieldServiceManagementController@storeContract` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `PATCH` | `/api/v1/fsm/maintenance-contracts/{contract}` | `api.v1.fsm.contracts.update` | `Modules\ServiceManagement\Http\Controllers\FieldServiceManagementController@updateContract` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/fsm/mobile-sync` | `api.v1.fsm.mobile-sync` | `Modules\ServiceManagement\Http\Controllers\FieldServiceManagementController@mobileSync` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/fsm/preventive-maintenance/run` | `api.v1.fsm.preventive.run` | `Modules\ServiceManagement\Http\Controllers\FieldServiceManagementController@runPreventive` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/fsm/service-reports/{report}/invoice` | `api.v1.fsm.service-reports.invoice` | `Modules\ServiceManagement\Http\Controllers\FieldServiceManagementController@invoice` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `GET|HEAD` | `/api/v1/fsm/service-reports/{report}/pdf` | `api.v1.fsm.service-reports.pdf` | `Modules\ServiceManagement\Http\Controllers\FieldServiceManagementController@pdf` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `GET|HEAD` | `/api/v1/fsm/technicians/{technician}/offline-bundle` | `api.v1.fsm.technicians.offline-bundle` | `Modules\ServiceManagement\Http\Controllers\FieldServiceManagementController@offlineBundle` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `GET|HEAD` | `/api/v1/fsm/work-orders` | `api.v1.fsm.work-orders.index` | `Modules\ServiceManagement\Http\Controllers\FieldServiceManagementController@indexWorkOrders` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/fsm/work-orders` | `api.v1.fsm.work-orders.store` | `Modules\ServiceManagement\Http\Controllers\FieldServiceManagementController@storeWorkOrder` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `GET|HEAD` | `/api/v1/fsm/work-orders/{workOrder}` | `api.v1.fsm.work-orders.show` | `Modules\ServiceManagement\Http\Controllers\FieldServiceManagementController@showWorkOrder` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/fsm/work-orders/{workOrder}/complete-and-bill` | `api.v1.fsm.work-orders.complete-and-bill` | `Modules\ServiceManagement\Http\Controllers\CustomerLifecycleController@completeAndBill` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/fsm/work-orders/{workOrder}/dispatch` | `api.v1.fsm.work-orders.dispatch` | `Modules\ServiceManagement\Http\Controllers\FieldServiceManagementController@dispatch` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/fsm/work-orders/{workOrder}/parts` | `api.v1.fsm.work-orders.parts` | `Modules\ServiceManagement\Http\Controllers\FieldServiceManagementController@recordPart` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/fsm/work-orders/{workOrder}/photos` | `api.v1.fsm.work-orders.photos.store` | `Modules\ServiceManagement\Http\Controllers\FieldServiceManagementController@uploadPhoto` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `GET|HEAD` | `/api/v1/fsm/work-orders/{workOrder}/photos` | `api.v1.fsm.work-orders.photos.index` | `Modules\ServiceManagement\Http\Controllers\FieldServiceManagementController@listPhotos` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `GET|HEAD` | `/api/v1/fsm/work-orders/{workOrder}/photos/{photo}` | `api.v1.fsm.work-orders.photos.show` | `Modules\ServiceManagement\Http\Controllers\FieldServiceManagementController@showPhoto` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/fsm/work-orders/{workOrder}/service-report` | `api.v1.fsm.work-orders.service-report` | `Modules\ServiceManagement\Http\Controllers\FieldServiceManagementController@signReport` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/fsm/work-orders/{workOrder}/status` | `api.v1.fsm.work-orders.status` | `Modules\ServiceManagement\Http\Controllers\FieldServiceManagementController@advanceStatus` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `GET|HEAD` | `/api/v1/portal/csat/{token}` | `api.v1.portal.csat.show` | `Modules\ServiceManagement\Http\Controllers\PortalCsatController@show` | `api, Illuminate\Routing\Middleware\ThrottleRequests:30,1` |
| `POST` | `/api/v1/portal/csat/{token}` | `api.v1.portal.csat.answer` | `Modules\ServiceManagement\Http\Controllers\PortalCsatController@answer` | `api, Illuminate\Routing\Middleware\ThrottleRequests:30,1` |
| `GET|HEAD` | `/api/v1/portal/helpdesk/{token}/tickets` | `api.v1.portal.helpdesk.tickets.index` | `Modules\ServiceManagement\Http\Controllers\PortalHelpdeskController@index` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1` |
| `POST` | `/api/v1/portal/helpdesk/{token}/tickets` | `api.v1.portal.helpdesk.tickets.store` | `Modules\ServiceManagement\Http\Controllers\PortalHelpdeskController@store` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1` |
| `GET|HEAD` | `/api/v1/portal/helpdesk/{token}/tickets/{ticket}` | `api.v1.portal.helpdesk.tickets.show` | `Modules\ServiceManagement\Http\Controllers\PortalHelpdeskController@show` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1` |
| `GET|HEAD` | `/api/v1/portal/helpdesk/{token}/tickets/{ticket}/attachments/{attachment}` | `api.v1.portal.helpdesk.attachments.show` | `Modules\ServiceManagement\Http\Controllers\PortalHelpdeskController@downloadAttachment` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1` |
| `POST` | `/api/v1/portal/helpdesk/{token}/tickets/{ticket}/reply` | `api.v1.portal.helpdesk.tickets.reply` | `Modules\ServiceManagement\Http\Controllers\PortalHelpdeskController@reply` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1` |
| `GET|HEAD` | `/api/v1/portal/kb/{token}/articles` | `api.v1.portal.kb.articles.index` | `Modules\ServiceManagement\Http\Controllers\PortalKnowledgeBaseController@articles` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1` |
| `GET|HEAD` | `/api/v1/portal/kb/{token}/articles/{id}` | `api.v1.portal.kb.articles.show` | `Modules\ServiceManagement\Http\Controllers\PortalKnowledgeBaseController@show` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1` |
| `GET|HEAD` | `/api/v1/portal/kb/{token}/categories` | `api.v1.portal.kb.categories` | `Modules\ServiceManagement\Http\Controllers\PortalKnowledgeBaseController@categories` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1` |
| `GET|HEAD` | `/api/v1/public/rma/estimates/{token}` | `api.v1.public.rma.estimates.show` | `Modules\ServiceManagement\Http\Controllers\PublicRmaController@showEstimate` | `api, Illuminate\Routing\Middleware\ThrottleRequests:30,1` |
| `POST` | `/api/v1/public/rma/estimates/{token}/accept` | `api.v1.public.rma.estimates.accept` | `Modules\ServiceManagement\Http\Controllers\PublicRmaController@acceptEstimate` | `api, Illuminate\Routing\Middleware\ThrottleRequests:30,1` |
| `POST` | `/api/v1/public/rma/estimates/{token}/decline` | `api.v1.public.rma.estimates.decline` | `Modules\ServiceManagement\Http\Controllers\PublicRmaController@declineEstimate` | `api, Illuminate\Routing\Middleware\ThrottleRequests:30,1` |
| `GET|HEAD` | `/api/v1/public/rma/tracking` | `api.v1.public.rma.tracking` | `Modules\ServiceManagement\Http\Controllers\PublicRmaController@tracking` | `api, Illuminate\Routing\Middleware\ThrottleRequests:30,1` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/esm/changes`

- **Route Name**: `api.v1.esm.changes.index`
- **Action**: `Modules\ServiceManagement\Http\Controllers\ITSMController@changes`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\ChangeRequestResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `change_number`: `$this->change_number`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `change_type`: `$this->change_type`
  - `risk_level`: `$this->risk_level`
  - `priority`: `$this->priority`
  - `status`: `$this->status`
  - `service_category_id`: `$this->service_category_id`
  - `rollout_plan`: `$this->rollout_plan`
  - `rollback_plan`: `$this->rollback_plan`
  - `test_plan`: `$this->test_plan`
  - `cab_approved_at`: `$this->cab_approved_at?->toIso8601String()`
  - `is_locked`: `(bool) $this->is_locked`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/esm/changes`

- **Route Name**: `api.v1.esm.changes.store`
- **Action**: `Modules\ServiceManagement\Http\Controllers\ITSMController@storeChange`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\StoreChangeRequestRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `title`: `['required', 'string', 'max:255']`
    - `description`: `['nullable', 'string']`
    - `change_type`: `['nullable', 'string', 'in:standard,normal,emergency']`
    - `risk_level`: `['nullable', 'string', 'in:low,medium,high,extreme']`
    - `priority`: `['nullable', 'string', 'in:low,medium,high,critical']`
    - `service_category_id`: `['nullable', 'uuid', $this->tenantExists('esm_service_categories')]`
    - `rollout_plan`: `['nullable', 'string']`
    - `rollback_plan`: `['nullable', 'string']`
    - `test_plan`: `['nullable', 'string']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\ChangeRequestResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `change_number`: `$this->change_number`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `change_type`: `$this->change_type`
  - `risk_level`: `$this->risk_level`
  - `priority`: `$this->priority`
  - `status`: `$this->status`
  - `service_category_id`: `$this->service_category_id`
  - `rollout_plan`: `$this->rollout_plan`
  - `rollback_plan`: `$this->rollback_plan`
  - `test_plan`: `$this->test_plan`
  - `cab_approved_at`: `$this->cab_approved_at?->toIso8601String()`
  - `is_locked`: `(bool) $this->is_locked`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`, `$this->itsmService->createChangeRequest()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/esm/changes/{change}/approve`

- **Route Name**: `api.v1.esm.changes.approve`
- **Action**: `Modules\ServiceManagement\Http\Controllers\ITSMController@approveChange`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `change`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Models\ChangeRequest`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\ChangeRequestResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `change_number`: `$this->change_number`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `change_type`: `$this->change_type`
  - `risk_level`: `$this->risk_level`
  - `priority`: `$this->priority`
  - `status`: `$this->status`
  - `service_category_id`: `$this->service_category_id`
  - `rollout_plan`: `$this->rollout_plan`
  - `rollback_plan`: `$this->rollback_plan`
  - `test_plan`: `$this->test_plan`
  - `cab_approved_at`: `$this->cab_approved_at?->toIso8601String()`
  - `is_locked`: `(bool) $this->is_locked`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->itsmService->approveChangeRequest()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (in_array($change->status, ['rejected', 'cancelled', 'implemented'], true))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/esm/csat`

- **Route Name**: `api.v1.esm.csat.store`
- **Action**: `Modules\ServiceManagement\Http\Controllers\ServiceContractController@submitCsat`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\SubmitCSATRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `score`: `['required', 'integer', 'min:1', 'max:5']`
    - `feedback`: `['nullable', 'string']`
    - `ticket_id`: `['nullable', 'uuid', $this->tenantOwns('esm_tickets')]`
    - `work_order_id`: `['nullable', 'uuid', $this->tenantOwns('esm_work_orders')]`
    - `customer_id`: `['nullable', 'uuid', $this->tenantOwns('contacts')]`
    - `respondent_email`: `['nullable', 'email']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\CSATSurveyResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `score`: `(int) $this->score`
  - `feedback`: `$this->feedback`
  - `ticket_id`: `$this->ticket_id`
  - `work_order_id`: `$this->work_order_id`
  - `customer_id`: `$this->customer_id`
  - `status`: `$this->status`
  - `responded_at`: `$this->responded_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`, `$this->csatAction->execute()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/esm/equipment-passports`

- **Route Name**: `api.v1.esm.equipment-passports.index`
- **Action**: `Modules\ServiceManagement\Http\Controllers\EquipmentPassportController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `serial_number`
  - `customer_id`
  - `jurisdiction`
  - `product_id`
  - `asset_status`
  - `expiring_within_days`
  - `warranty`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\EquipmentPassportResource`
  - `id`: `$this->id`
  - `serial_number`: `$this->serial_number`
  - `stock_serial_number_id`: `$this->stock_serial_number_id`
  - `product_id`: `$this->product_id`
  - `current_owner_customer_id`: `$this->current_owner_customer_id`
  - `customer`: `$customer !== null ? ['id' => $customer->id, 'name' => ContactNameResolver::nameOf($customer), 'country' => $customer->country] : null`
  - `original_sales_invoice_id`: `$this->original_sales_invoice_id`
  - `customer_type`: `$this->customer_type`
  - `jurisdiction`: `$this->jurisdiction`
  - `delivery_date`: `$this->delivery_date->toDateString()`
  - `warranty_policy_type`: `$this->warranty_policy_type`
  - `warranty_start_date`: `$this->warranty_start_date?->toDateString()`
  - `warranty_expiry_date`: `$this->warranty_expiry_date->toDateString()`
  - `warranty_source`: `$this->warranty_source`
  - `contract_warranty_months`: `$this->contract_warranty_months`
  - `contract_clause_reference`: `$this->contract_clause_reference`
  - `installed_firmware_version`: `$this->installed_firmware_version`
  - `asset_status`: `$this->asset_status`
  - `commissioning_date`: `$this->commissioning_date?->toDateString()`
  - `installation_site`: `$this->installation_site`
  - `warranty_status`: `$this->warrantyStatus()`
  - `extensions`: `WarrantyExtensionResource::collection($this->whenLoaded('extensions', fn() => $this->extensions, collect()))`
  - `components`: `EquipmentComponentResource::collection($this->whenLoaded('components', fn() => $this->components, collect()))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\ServiceManagement\Http\Resources\WarrantyExtensionResource`**:
    - `id`: `$this->id`
    - `name`: `$this->name`
    - `months`: `$this->months`
    - `starts_at`: `$this->starts_at->toDateString()`
    - `ends_at`: `$this->ends_at->toDateString()`
    - `reference`: `$this->reference`
    - `price`: `$this->price`
    - `currency`: `$this->currency`
  - **Nested Resource `Modules\ServiceManagement\Http\Resources\EquipmentComponentResource`**:
    - `id`: `$this->id`
    - `position`: `$this->position`
    - `component_serial`: `$this->component_serial`
    - `component_product_id`: `$this->component_product_id`
    - `role`: `$this->role`
    - `source`: `$this->source`
    - `installed_at`: `$this->installed_at?->toIso8601String()`
    - `removed_at`: `$this->removed_at?->toIso8601String()`
    - `replaced_by_component_id`: `$this->replaced_by_component_id`
    - `rma_order_id`: `$this->rma_order_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', SerializedEquipmentPassport::class`
- **Eager Loading (`with`/`load`)**: `['customer', 'components', 'extensions']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/esm/equipment-passports`

- **Route Name**: `api.v1.esm.equipment-passports.store`
- **Action**: `Modules\ServiceManagement\Http\Controllers\EquipmentPassportController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\StoreEquipmentPassportRequest`
  - **Regole**:
    - `serial_number`: `['required', 'string', 'max:100']`
    - `stock_serial_number_id`: `['nullable', 'uuid']`
    - `product_id`: `['nullable', 'uuid']`
    - `current_owner_customer_id`: `['required', 'uuid']`
    - `original_sales_invoice_id`: `['nullable', 'uuid']`
    - `customer_type`: `['nullable', 'string', 'in:b2b,b2c']`
    - `jurisdiction`: `['nullable', 'string', 'in:CH,IT,ch,it']`
    - `delivery_date`: `['required', 'date']`
    - `contract_warranty_months`: `['nullable', 'integer', 'between:1,60']`
    - `contract_clause_reference`: `['nullable', 'string', 'max:150']`
    - `installed_firmware_version`: `['nullable', 'string', 'max:60']`
    - `asset_status`: `['nullable', 'string', 'in:active,under_repair,decommissioned']`
    - `commissioning_date`: `['nullable', 'date']`
    - `installation_site`: `['nullable', 'string', 'max:255']`
    - `notes`: `['nullable', 'string']`
    - `components`: `['nullable', 'array']`
    - `components.*.position`: `['required', 'string', 'max:100']`
    - `components.*.component_serial`: `['required', 'string', 'max:100']`
    - `components.*.component_product_id`: `['nullable', 'uuid']`
    - `components.*.role`: `['nullable', 'string', 'max:60']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\EquipmentPassportResource`
  - `id`: `$this->id`
  - `serial_number`: `$this->serial_number`
  - `stock_serial_number_id`: `$this->stock_serial_number_id`
  - `product_id`: `$this->product_id`
  - `current_owner_customer_id`: `$this->current_owner_customer_id`
  - `customer`: `$customer !== null ? ['id' => $customer->id, 'name' => ContactNameResolver::nameOf($customer), 'country' => $customer->country] : null`
  - `original_sales_invoice_id`: `$this->original_sales_invoice_id`
  - `customer_type`: `$this->customer_type`
  - `jurisdiction`: `$this->jurisdiction`
  - `delivery_date`: `$this->delivery_date->toDateString()`
  - `warranty_policy_type`: `$this->warranty_policy_type`
  - `warranty_start_date`: `$this->warranty_start_date?->toDateString()`
  - `warranty_expiry_date`: `$this->warranty_expiry_date->toDateString()`
  - `warranty_source`: `$this->warranty_source`
  - `contract_warranty_months`: `$this->contract_warranty_months`
  - `contract_clause_reference`: `$this->contract_clause_reference`
  - `installed_firmware_version`: `$this->installed_firmware_version`
  - `asset_status`: `$this->asset_status`
  - `commissioning_date`: `$this->commissioning_date?->toDateString()`
  - `installation_site`: `$this->installation_site`
  - `warranty_status`: `$this->warrantyStatus()`
  - `extensions`: `WarrantyExtensionResource::collection($this->whenLoaded('extensions', fn() => $this->extensions, collect()))`
  - `components`: `EquipmentComponentResource::collection($this->whenLoaded('components', fn() => $this->components, collect()))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\ServiceManagement\Http\Resources\WarrantyExtensionResource`**:
    - `id`: `$this->id`
    - `name`: `$this->name`
    - `months`: `$this->months`
    - `starts_at`: `$this->starts_at->toDateString()`
    - `ends_at`: `$this->ends_at->toDateString()`
    - `reference`: `$this->reference`
    - `price`: `$this->price`
    - `currency`: `$this->currency`
  - **Nested Resource `Modules\ServiceManagement\Http\Resources\EquipmentComponentResource`**:
    - `id`: `$this->id`
    - `position`: `$this->position`
    - `component_serial`: `$this->component_serial`
    - `component_product_id`: `$this->component_product_id`
    - `role`: `$this->role`
    - `source`: `$this->source`
    - `installed_at`: `$this->installed_at?->toIso8601String()`
    - `removed_at`: `$this->removed_at?->toIso8601String()`
    - `replaced_by_component_id`: `$this->replaced_by_component_id`
    - `rma_order_id`: `$this->rma_order_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', SerializedEquipmentPassport::class`
- **Service / Action Calls**: `$this->passportService->register()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/esm/equipment-passports/lookup`

- **Route Name**: `api.v1.esm.equipment-passports.lookup`
- **Action**: `Modules\ServiceManagement\Http\Controllers\EquipmentPassportController@lookup`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `serial_number` (default: `''`)
  - `product_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\EquipmentPassportResource`
  - `id`: `$this->id`
  - `serial_number`: `$this->serial_number`
  - `stock_serial_number_id`: `$this->stock_serial_number_id`
  - `product_id`: `$this->product_id`
  - `current_owner_customer_id`: `$this->current_owner_customer_id`
  - `customer`: `$customer !== null ? ['id' => $customer->id, 'name' => ContactNameResolver::nameOf($customer), 'country' => $customer->country] : null`
  - `original_sales_invoice_id`: `$this->original_sales_invoice_id`
  - `customer_type`: `$this->customer_type`
  - `jurisdiction`: `$this->jurisdiction`
  - `delivery_date`: `$this->delivery_date->toDateString()`
  - `warranty_policy_type`: `$this->warranty_policy_type`
  - `warranty_start_date`: `$this->warranty_start_date?->toDateString()`
  - `warranty_expiry_date`: `$this->warranty_expiry_date->toDateString()`
  - `warranty_source`: `$this->warranty_source`
  - `contract_warranty_months`: `$this->contract_warranty_months`
  - `contract_clause_reference`: `$this->contract_clause_reference`
  - `installed_firmware_version`: `$this->installed_firmware_version`
  - `asset_status`: `$this->asset_status`
  - `commissioning_date`: `$this->commissioning_date?->toDateString()`
  - `installation_site`: `$this->installation_site`
  - `warranty_status`: `$this->warrantyStatus()`
  - `extensions`: `WarrantyExtensionResource::collection($this->whenLoaded('extensions', fn() => $this->extensions, collect()))`
  - `components`: `EquipmentComponentResource::collection($this->whenLoaded('components', fn() => $this->components, collect()))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\ServiceManagement\Http\Resources\WarrantyExtensionResource`**:
    - `id`: `$this->id`
    - `name`: `$this->name`
    - `months`: `$this->months`
    - `starts_at`: `$this->starts_at->toDateString()`
    - `ends_at`: `$this->ends_at->toDateString()`
    - `reference`: `$this->reference`
    - `price`: `$this->price`
    - `currency`: `$this->currency`
  - **Nested Resource `Modules\ServiceManagement\Http\Resources\EquipmentComponentResource`**:
    - `id`: `$this->id`
    - `position`: `$this->position`
    - `component_serial`: `$this->component_serial`
    - `component_product_id`: `$this->component_product_id`
    - `role`: `$this->role`
    - `source`: `$this->source`
    - `installed_at`: `$this->installed_at?->toIso8601String()`
    - `removed_at`: `$this->removed_at?->toIso8601String()`
    - `replaced_by_component_id`: `$this->replaced_by_component_id`
    - `rma_order_id`: `$this->rma_order_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', SerializedEquipmentPassport::class`
- **Service / Action Calls**: `$this->passportService->lookup()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($serial === '')`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/esm/equipment-passports/{passport}`

- **Route Name**: `api.v1.esm.equipment-passports.show`
- **Action**: `Modules\ServiceManagement\Http\Controllers\EquipmentPassportController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `passport`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\EquipmentPassportResource`
  - `id`: `$this->id`
  - `serial_number`: `$this->serial_number`
  - `stock_serial_number_id`: `$this->stock_serial_number_id`
  - `product_id`: `$this->product_id`
  - `current_owner_customer_id`: `$this->current_owner_customer_id`
  - `customer`: `$customer !== null ? ['id' => $customer->id, 'name' => ContactNameResolver::nameOf($customer), 'country' => $customer->country] : null`
  - `original_sales_invoice_id`: `$this->original_sales_invoice_id`
  - `customer_type`: `$this->customer_type`
  - `jurisdiction`: `$this->jurisdiction`
  - `delivery_date`: `$this->delivery_date->toDateString()`
  - `warranty_policy_type`: `$this->warranty_policy_type`
  - `warranty_start_date`: `$this->warranty_start_date?->toDateString()`
  - `warranty_expiry_date`: `$this->warranty_expiry_date->toDateString()`
  - `warranty_source`: `$this->warranty_source`
  - `contract_warranty_months`: `$this->contract_warranty_months`
  - `contract_clause_reference`: `$this->contract_clause_reference`
  - `installed_firmware_version`: `$this->installed_firmware_version`
  - `asset_status`: `$this->asset_status`
  - `commissioning_date`: `$this->commissioning_date?->toDateString()`
  - `installation_site`: `$this->installation_site`
  - `warranty_status`: `$this->warrantyStatus()`
  - `extensions`: `WarrantyExtensionResource::collection($this->whenLoaded('extensions', fn() => $this->extensions, collect()))`
  - `components`: `EquipmentComponentResource::collection($this->whenLoaded('components', fn() => $this->components, collect()))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\ServiceManagement\Http\Resources\WarrantyExtensionResource`**:
    - `id`: `$this->id`
    - `name`: `$this->name`
    - `months`: `$this->months`
    - `starts_at`: `$this->starts_at->toDateString()`
    - `ends_at`: `$this->ends_at->toDateString()`
    - `reference`: `$this->reference`
    - `price`: `$this->price`
    - `currency`: `$this->currency`
  - **Nested Resource `Modules\ServiceManagement\Http\Resources\EquipmentComponentResource`**:
    - `id`: `$this->id`
    - `position`: `$this->position`
    - `component_serial`: `$this->component_serial`
    - `component_product_id`: `$this->component_product_id`
    - `role`: `$this->role`
    - `source`: `$this->source`
    - `installed_at`: `$this->installed_at?->toIso8601String()`
    - `removed_at`: `$this->removed_at?->toIso8601String()`
    - `replaced_by_component_id`: `$this->replaced_by_component_id`
    - `rma_order_id`: `$this->rma_order_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $passport`
- **Eager Loading (`with`/`load`)**: `['customer', 'components', 'extensions']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/esm/equipment-passports/{passport}`

- **Route Name**: `api.v1.esm.equipment-passports.update`
- **Action**: `Modules\ServiceManagement\Http\Controllers\EquipmentPassportController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `passport`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\UpdateEquipmentPassportRequest`
  - **Regole**:
    - `current_owner_customer_id`: `['sometimes', 'required', 'uuid']`
    - `original_sales_invoice_id`: `['sometimes', 'nullable', 'uuid']`
    - `customer_type`: `['sometimes', 'required', 'string', 'in:b2b,b2c']`
    - `jurisdiction`: `['sometimes', 'required', 'string', 'in:CH,IT,ch,it']`
    - `delivery_date`: `['sometimes', 'required', 'date']`
    - `contract_warranty_months`: `['sometimes', 'nullable', 'integer', 'between:1,60']`
    - `contract_clause_reference`: `['sometimes', 'nullable', 'string', 'max:150']`
    - `installed_firmware_version`: `['sometimes', 'nullable', 'string', 'max:60']`
    - `asset_status`: `['sometimes', 'required', 'string', 'in:active,under_repair,decommissioned']`
    - `commissioning_date`: `['sometimes', 'nullable', 'date']`
    - `installation_site`: `['sometimes', 'nullable', 'string', 'max:255']`
    - `notes`: `['sometimes', 'nullable', 'string']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\EquipmentPassportResource`
  - `id`: `$this->id`
  - `serial_number`: `$this->serial_number`
  - `stock_serial_number_id`: `$this->stock_serial_number_id`
  - `product_id`: `$this->product_id`
  - `current_owner_customer_id`: `$this->current_owner_customer_id`
  - `customer`: `$customer !== null ? ['id' => $customer->id, 'name' => ContactNameResolver::nameOf($customer), 'country' => $customer->country] : null`
  - `original_sales_invoice_id`: `$this->original_sales_invoice_id`
  - `customer_type`: `$this->customer_type`
  - `jurisdiction`: `$this->jurisdiction`
  - `delivery_date`: `$this->delivery_date->toDateString()`
  - `warranty_policy_type`: `$this->warranty_policy_type`
  - `warranty_start_date`: `$this->warranty_start_date?->toDateString()`
  - `warranty_expiry_date`: `$this->warranty_expiry_date->toDateString()`
  - `warranty_source`: `$this->warranty_source`
  - `contract_warranty_months`: `$this->contract_warranty_months`
  - `contract_clause_reference`: `$this->contract_clause_reference`
  - `installed_firmware_version`: `$this->installed_firmware_version`
  - `asset_status`: `$this->asset_status`
  - `commissioning_date`: `$this->commissioning_date?->toDateString()`
  - `installation_site`: `$this->installation_site`
  - `warranty_status`: `$this->warrantyStatus()`
  - `extensions`: `WarrantyExtensionResource::collection($this->whenLoaded('extensions', fn() => $this->extensions, collect()))`
  - `components`: `EquipmentComponentResource::collection($this->whenLoaded('components', fn() => $this->components, collect()))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\ServiceManagement\Http\Resources\WarrantyExtensionResource`**:
    - `id`: `$this->id`
    - `name`: `$this->name`
    - `months`: `$this->months`
    - `starts_at`: `$this->starts_at->toDateString()`
    - `ends_at`: `$this->ends_at->toDateString()`
    - `reference`: `$this->reference`
    - `price`: `$this->price`
    - `currency`: `$this->currency`
  - **Nested Resource `Modules\ServiceManagement\Http\Resources\EquipmentComponentResource`**:
    - `id`: `$this->id`
    - `position`: `$this->position`
    - `component_serial`: `$this->component_serial`
    - `component_product_id`: `$this->component_product_id`
    - `role`: `$this->role`
    - `source`: `$this->source`
    - `installed_at`: `$this->installed_at?->toIso8601String()`
    - `removed_at`: `$this->removed_at?->toIso8601String()`
    - `replaced_by_component_id`: `$this->replaced_by_component_id`
    - `rma_order_id`: `$this->rma_order_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $passport`
- **Service / Action Calls**: `$this->passportService->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/esm/equipment-passports/{passport}/extensions`

- **Route Name**: `api.v1.esm.equipment-passports.extensions.store`
- **Action**: `Modules\ServiceManagement\Http\Controllers\EquipmentPassportController@storeExtension`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `passport`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\StoreWarrantyExtensionRequest`
  - **Regole**:
    - `name`: `['required', 'string', 'max:150']`
    - `months`: `['required', 'integer', 'between:1,120']`
    - `starts_at`: `['required', 'date']`
    - `reference`: `['nullable', 'string', 'max:100']`
    - `price`: `['nullable', 'numeric', 'min:0']`
    - `currency`: `['nullable', 'string', 'size:3']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\EquipmentPassportResource`
  - `id`: `$this->id`
  - `serial_number`: `$this->serial_number`
  - `stock_serial_number_id`: `$this->stock_serial_number_id`
  - `product_id`: `$this->product_id`
  - `current_owner_customer_id`: `$this->current_owner_customer_id`
  - `customer`: `$customer !== null ? ['id' => $customer->id, 'name' => ContactNameResolver::nameOf($customer), 'country' => $customer->country] : null`
  - `original_sales_invoice_id`: `$this->original_sales_invoice_id`
  - `customer_type`: `$this->customer_type`
  - `jurisdiction`: `$this->jurisdiction`
  - `delivery_date`: `$this->delivery_date->toDateString()`
  - `warranty_policy_type`: `$this->warranty_policy_type`
  - `warranty_start_date`: `$this->warranty_start_date?->toDateString()`
  - `warranty_expiry_date`: `$this->warranty_expiry_date->toDateString()`
  - `warranty_source`: `$this->warranty_source`
  - `contract_warranty_months`: `$this->contract_warranty_months`
  - `contract_clause_reference`: `$this->contract_clause_reference`
  - `installed_firmware_version`: `$this->installed_firmware_version`
  - `asset_status`: `$this->asset_status`
  - `commissioning_date`: `$this->commissioning_date?->toDateString()`
  - `installation_site`: `$this->installation_site`
  - `warranty_status`: `$this->warrantyStatus()`
  - `extensions`: `WarrantyExtensionResource::collection($this->whenLoaded('extensions', fn() => $this->extensions, collect()))`
  - `components`: `EquipmentComponentResource::collection($this->whenLoaded('components', fn() => $this->components, collect()))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\ServiceManagement\Http\Resources\WarrantyExtensionResource`**:
    - `id`: `$this->id`
    - `name`: `$this->name`
    - `months`: `$this->months`
    - `starts_at`: `$this->starts_at->toDateString()`
    - `ends_at`: `$this->ends_at->toDateString()`
    - `reference`: `$this->reference`
    - `price`: `$this->price`
    - `currency`: `$this->currency`
  - **Nested Resource `Modules\ServiceManagement\Http\Resources\EquipmentComponentResource`**:
    - `id`: `$this->id`
    - `position`: `$this->position`
    - `component_serial`: `$this->component_serial`
    - `component_product_id`: `$this->component_product_id`
    - `role`: `$this->role`
    - `source`: `$this->source`
    - `installed_at`: `$this->installed_at?->toIso8601String()`
    - `removed_at`: `$this->removed_at?->toIso8601String()`
    - `replaced_by_component_id`: `$this->replaced_by_component_id`
    - `rma_order_id`: `$this->rma_order_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'addExtension', $passport`
- **Service / Action Calls**: `$this->passportService->addExtension()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/esm/equipment-passports/{passport}/genealogy`

- **Route Name**: `api.v1.esm.equipment-passports.genealogy`
- **Action**: `Modules\ServiceManagement\Http\Controllers\EquipmentPassportController@genealogy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `passport`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\EquipmentComponentResource`
  - `id`: `$this->id`
  - `position`: `$this->position`
  - `component_serial`: `$this->component_serial`
  - `component_product_id`: `$this->component_product_id`
  - `role`: `$this->role`
  - `source`: `$this->source`
  - `installed_at`: `$this->installed_at?->toIso8601String()`
  - `removed_at`: `$this->removed_at?->toIso8601String()`
  - `replaced_by_component_id`: `$this->replaced_by_component_id`
  - `rma_order_id`: `$this->rma_order_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $passport`
- **Service / Action Calls**: `$this->passportService->genealogy()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/esm/equipment-passports/{passport}/history`

- **Route Name**: `api.v1.esm.equipment-passports.history`
- **Action**: `Modules\ServiceManagement\Http\Controllers\MaintenanceContractController@assetHistory`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `passport`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\EquipmentPassportResource`
  - `id`: `$this->id`
  - `serial_number`: `$this->serial_number`
  - `stock_serial_number_id`: `$this->stock_serial_number_id`
  - `product_id`: `$this->product_id`
  - `current_owner_customer_id`: `$this->current_owner_customer_id`
  - `customer`: `$customer !== null ? ['id' => $customer->id, 'name' => ContactNameResolver::nameOf($customer), 'country' => $customer->country] : null`
  - `original_sales_invoice_id`: `$this->original_sales_invoice_id`
  - `customer_type`: `$this->customer_type`
  - `jurisdiction`: `$this->jurisdiction`
  - `delivery_date`: `$this->delivery_date->toDateString()`
  - `warranty_policy_type`: `$this->warranty_policy_type`
  - `warranty_start_date`: `$this->warranty_start_date?->toDateString()`
  - `warranty_expiry_date`: `$this->warranty_expiry_date->toDateString()`
  - `warranty_source`: `$this->warranty_source`
  - `contract_warranty_months`: `$this->contract_warranty_months`
  - `contract_clause_reference`: `$this->contract_clause_reference`
  - `installed_firmware_version`: `$this->installed_firmware_version`
  - `asset_status`: `$this->asset_status`
  - `commissioning_date`: `$this->commissioning_date?->toDateString()`
  - `installation_site`: `$this->installation_site`
  - `warranty_status`: `$this->warrantyStatus()`
  - `extensions`: `WarrantyExtensionResource::collection($this->whenLoaded('extensions', fn() => $this->extensions, collect()))`
  - `components`: `EquipmentComponentResource::collection($this->whenLoaded('components', fn() => $this->components, collect()))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\ServiceManagement\Http\Resources\WarrantyExtensionResource`**:
    - `id`: `$this->id`
    - `name`: `$this->name`
    - `months`: `$this->months`
    - `starts_at`: `$this->starts_at->toDateString()`
    - `ends_at`: `$this->ends_at->toDateString()`
    - `reference`: `$this->reference`
    - `price`: `$this->price`
    - `currency`: `$this->currency`
  - **Nested Resource `Modules\ServiceManagement\Http\Resources\EquipmentComponentResource`**:
    - `id`: `$this->id`
    - `position`: `$this->position`
    - `component_serial`: `$this->component_serial`
    - `component_product_id`: `$this->component_product_id`
    - `role`: `$this->role`
    - `source`: `$this->source`
    - `installed_at`: `$this->installed_at?->toIso8601String()`
    - `removed_at`: `$this->removed_at?->toIso8601String()`
    - `replaced_by_component_id`: `$this->replaced_by_component_id`
    - `rma_order_id`: `$this->rma_order_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'maintenanceContracts'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/esm/helpdesk/breach-risk`

- **Route Name**: `api.v1.esm.helpdesk.breach-risk`
- **Action**: `Modules\ServiceManagement\Http\Controllers\HelpdeskSlaController@breachRisk`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\HelpdeskInsightsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `risk_percent`: `['sometimes', 'integer', 'min:1', 'max:100']`
    - `limit`: `['sometimes', 'integer', 'min:1', 'max:500']`
    - `from`: `['sometimes', 'date_format:Y-m-d']`
    - `to`: `['sometimes', 'date_format:Y-m-d', 'after_or_equal:from']`
    - `group_by`: `['sometimes', 'string', Rule::in(HelpdeskInsightsService::GroupBy)]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $insights->breachRiskQueue($this->tenantId(), (int) ($request->validated('risk_percent') ?? HelpdeskSetting::current($this->tenantId())->sla_warning_percent), (int) ($request->validated('limit') ?? 100))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', Ticket::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/esm/helpdesk/business-hours`

- **Route Name**: `api.v1.esm.helpdesk.business-hours.index`
- **Action**: `Modules\ServiceManagement\Http\Controllers\HelpdeskAutomationController@businessHours`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\BusinessHoursCalendarResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `timezone`: `$this->timezone`
  - `weekly_schedule`: `$this->weekly_schedule ?? (object) []`
  - `holidays`: `$this->holidays ?? []`
  - `hr_holiday_calendar_id`: `$this->hr_holiday_calendar_id`
  - `holiday_country`: `$this->holiday_country`
  - `holiday_region`: `$this->holiday_region`
  - `is_active`: `(bool) $this->is_active`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', BusinessHoursCalendar::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/esm/helpdesk/business-hours`

- **Route Name**: `api.v1.esm.helpdesk.business-hours.store`
- **Action**: `Modules\ServiceManagement\Http\Controllers\HelpdeskAutomationController@storeBusinessHours`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\SaveBusinessHoursCalendarRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$required, 'string', 'max:60', Rule::unique('esm_business_hours_calendars', 'code')->where('tenant_id', app(TenantContext::class)->getTenantId())->whereNull('deleted_at')->ignore($this->route('id'))]`
    - `name`: `[$required, 'string', 'max:150']`
    - `timezone`: `[$required, 'timezone:all']`
    - `weekly_schedule`: `[$required, 'array']`
    - `weekly_schedule.*`: `['array']`
    - `weekly_schedule.*.*`: `['array', 'size:2']`
    - `weekly_schedule.*.*.*`: `['string', 'date_format:H:i']`
    - `holidays`: `['sometimes', 'array', 'max:400']`
    - `holidays.*`: `['string', 'regex:/^(\d{4}-)?\d{2}-\d{2}$/']`
    - `hr_holiday_calendar_id`: `['sometimes', 'nullable', 'uuid', $this->tenantOwns('hr_holiday_calendars')]`
    - `holiday_country`: `['sometimes', 'nullable', 'string', Rule::in(HolidayCatalog::Countries)]`
    - `holiday_region`: `['sometimes', 'nullable', 'string', 'max:8']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\BusinessHoursCalendarResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `timezone`: `$this->timezone`
  - `weekly_schedule`: `$this->weekly_schedule ?? (object) []`
  - `holidays`: `$this->holidays ?? []`
  - `hr_holiday_calendar_id`: `$this->hr_holiday_calendar_id`
  - `holiday_country`: `$this->holiday_country`
  - `holiday_region`: `$this->holiday_region`
  - `is_active`: `(bool) $this->is_active`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', BusinessHoursCalendar::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PATCH /api/v1/esm/helpdesk/business-hours/{id}`

- **Route Name**: `api.v1.esm.helpdesk.business-hours.update`
- **Action**: `Modules\ServiceManagement\Http\Controllers\HelpdeskAutomationController@updateBusinessHours`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\SaveBusinessHoursCalendarRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$required, 'string', 'max:60', Rule::unique('esm_business_hours_calendars', 'code')->where('tenant_id', app(TenantContext::class)->getTenantId())->whereNull('deleted_at')->ignore($this->route('id'))]`
    - `name`: `[$required, 'string', 'max:150']`
    - `timezone`: `[$required, 'timezone:all']`
    - `weekly_schedule`: `[$required, 'array']`
    - `weekly_schedule.*`: `['array']`
    - `weekly_schedule.*.*`: `['array', 'size:2']`
    - `weekly_schedule.*.*.*`: `['string', 'date_format:H:i']`
    - `holidays`: `['sometimes', 'array', 'max:400']`
    - `holidays.*`: `['string', 'regex:/^(\d{4}-)?\d{2}-\d{2}$/']`
    - `hr_holiday_calendar_id`: `['sometimes', 'nullable', 'uuid', $this->tenantOwns('hr_holiday_calendars')]`
    - `holiday_country`: `['sometimes', 'nullable', 'string', Rule::in(HolidayCatalog::Countries)]`
    - `holiday_region`: `['sometimes', 'nullable', 'string', 'max:8']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\BusinessHoursCalendarResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `timezone`: `$this->timezone`
  - `weekly_schedule`: `$this->weekly_schedule ?? (object) []`
  - `holidays`: `$this->holidays ?? []`
  - `hr_holiday_calendar_id`: `$this->hr_holiday_calendar_id`
  - `holiday_country`: `$this->holiday_country`
  - `holiday_region`: `$this->holiday_region`
  - `is_active`: `(bool) $this->is_active`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $calendar`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/esm/helpdesk/business-hours/{id}`

- **Route Name**: `api.v1.esm.helpdesk.business-hours.destroy`
- **Action**: `Modules\ServiceManagement\Http\Controllers\HelpdeskAutomationController@destroyBusinessHours`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 204, 401, 403, 404)
- **Inline Response**: `response()->json(null, 204)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $calendar`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/esm/helpdesk/canned-responses`

- **Route Name**: `api.v1.esm.helpdesk.canned-responses.index`
- **Action**: `Modules\ServiceManagement\Http\Controllers\AgentToolsController@cannedResponses`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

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

### `POST /api/v1/esm/helpdesk/canned-responses`

- **Route Name**: `api.v1.esm.helpdesk.canned-responses.store`
- **Action**: `Modules\ServiceManagement\Http\Controllers\AgentToolsController@storeCannedResponse`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\SaveAgentToolRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `title`: `[$required, 'string', 'max:150']`
    - `category`: `['sometimes', 'nullable', 'string', 'max:80']`
    - `locale`: `['sometimes', 'nullable', 'string', Rule::in(HelpdeskLocales::All)]`
    - `body`: `[$required, 'string', 'max:20000']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PATCH /api/v1/esm/helpdesk/canned-responses/{id}`

- **Route Name**: `api.v1.esm.helpdesk.canned-responses.update`
- **Action**: `Modules\ServiceManagement\Http\Controllers\AgentToolsController@updateCannedResponse`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\SaveAgentToolRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `title`: `[$required, 'string', 'max:150']`
    - `category`: `['sometimes', 'nullable', 'string', 'max:80']`
    - `locale`: `['sometimes', 'nullable', 'string', Rule::in(HelpdeskLocales::All)]`
    - `body`: `[$required, 'string', 'max:20000']`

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

### `DELETE /api/v1/esm/helpdesk/canned-responses/{id}`

- **Route Name**: `api.v1.esm.helpdesk.canned-responses.destroy`
- **Action**: `Modules\ServiceManagement\Http\Controllers\AgentToolsController@destroyCannedResponse`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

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

### `GET|HEAD /api/v1/esm/helpdesk/escalation-chains`

- **Route Name**: `api.v1.esm.helpdesk.escalation-chains.index`
- **Action**: `Modules\ServiceManagement\Http\Controllers\HelpdeskSlaController@chains`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\EscalationChainResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `is_active`: `(bool) $this->is_active`
  - `steps`: `$this->steps->map(static fn(EscalationStep $step): array => ['id' => $step->id, 'target' => $step->target, 'threshold_percent' => $step->threshold_percent, 'action' => $step->action, 'notify_user_ids' => $step->notify_user_ids ?? [], 'notify_team_lead' => (bool) $step->notify_team_lead, 'team_id' => $step->team_id, 'priority' => $step->priority])->values()->all()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', EscalationChain::class`
- **Eager Loading (`with`/`load`)**: `'steps'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/esm/helpdesk/escalation-chains`

- **Route Name**: `api.v1.esm.helpdesk.escalation-chains.store`
- **Action**: `Modules\ServiceManagement\Http\Controllers\HelpdeskSlaController@storeChain`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\SaveEscalationChainRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$required, 'string', 'max:60', Rule::unique('esm_escalation_chains', 'code')->where('tenant_id', app(TenantContext::class)->getTenantId())->whereNull('deleted_at')->ignore($this->route('id'))]`
    - `name`: `[$required, 'string', 'max:150']`
    - `is_active`: `['sometimes', 'boolean']`
    - `steps`: `[$required, 'array', 'min:1', 'max:30']`
    - `steps.*.target`: `['required', 'string', Rule::in(EscalationStep::Targets)]`
    - `steps.*.threshold_percent`: `['required', 'integer', 'min:1', 'max:1000']`
    - `steps.*.action`: `['required', 'string', Rule::in(EscalationStep::Actions)]`
    - `steps.*.notify_user_ids`: `['sometimes', 'nullable', 'array', 'max:20']`
    - `steps.*.notify_user_ids.*`: `['uuid', $this->tenantMember()]`
    - `steps.*.notify_team_lead`: `['sometimes', 'boolean']`
    - `steps.*.team_id`: `['sometimes', 'nullable', 'uuid', $this->tenantOwns('esm_service_teams')]`
    - `steps.*.priority`: `['sometimes', 'nullable', 'string', Rule::in(['low', 'medium', 'high', 'critical'])]`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\EscalationChainResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `is_active`: `(bool) $this->is_active`
  - `steps`: `$this->steps->map(static fn(EscalationStep $step): array => ['id' => $step->id, 'target' => $step->target, 'threshold_percent' => $step->threshold_percent, 'action' => $step->action, 'notify_user_ids' => $step->notify_user_ids ?? [], 'notify_team_lead' => (bool) $step->notify_team_lead, 'team_id' => $step->team_id, 'priority' => $step->priority])->values()->all()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', EscalationChain::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PATCH /api/v1/esm/helpdesk/escalation-chains/{id}`

- **Route Name**: `api.v1.esm.helpdesk.escalation-chains.update`
- **Action**: `Modules\ServiceManagement\Http\Controllers\HelpdeskSlaController@updateChain`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\SaveEscalationChainRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$required, 'string', 'max:60', Rule::unique('esm_escalation_chains', 'code')->where('tenant_id', app(TenantContext::class)->getTenantId())->whereNull('deleted_at')->ignore($this->route('id'))]`
    - `name`: `[$required, 'string', 'max:150']`
    - `is_active`: `['sometimes', 'boolean']`
    - `steps`: `[$required, 'array', 'min:1', 'max:30']`
    - `steps.*.target`: `['required', 'string', Rule::in(EscalationStep::Targets)]`
    - `steps.*.threshold_percent`: `['required', 'integer', 'min:1', 'max:1000']`
    - `steps.*.action`: `['required', 'string', Rule::in(EscalationStep::Actions)]`
    - `steps.*.notify_user_ids`: `['sometimes', 'nullable', 'array', 'max:20']`
    - `steps.*.notify_user_ids.*`: `['uuid', $this->tenantMember()]`
    - `steps.*.notify_team_lead`: `['sometimes', 'boolean']`
    - `steps.*.team_id`: `['sometimes', 'nullable', 'uuid', $this->tenantOwns('esm_service_teams')]`
    - `steps.*.priority`: `['sometimes', 'nullable', 'string', Rule::in(['low', 'medium', 'high', 'critical'])]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\EscalationChainResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `is_active`: `(bool) $this->is_active`
  - `steps`: `$this->steps->map(static fn(EscalationStep $step): array => ['id' => $step->id, 'target' => $step->target, 'threshold_percent' => $step->threshold_percent, 'action' => $step->action, 'notify_user_ids' => $step->notify_user_ids ?? [], 'notify_team_lead' => (bool) $step->notify_team_lead, 'team_id' => $step->team_id, 'priority' => $step->priority])->values()->all()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $chain`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/esm/helpdesk/escalation-chains/{id}`

- **Route Name**: `api.v1.esm.helpdesk.escalation-chains.destroy`
- **Action**: `Modules\ServiceManagement\Http\Controllers\HelpdeskSlaController@destroyChain`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 204, 401, 403, 404)
- **Inline Response**: `response()->json(null, 204)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $chain`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/esm/helpdesk/holidays`

- **Route Name**: `api.v1.esm.helpdesk.holidays`
- **Action**: `Modules\ServiceManagement\Http\Controllers\HelpdeskSlaController@holidays`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\HolidayPreviewRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `country`: `['required', 'string', Rule::in(HolidayCatalog::Countries)]`
    - `region`: `['sometimes', 'nullable', 'string', 'max:8']`
    - `year`: `['sometimes', 'integer', 'min:2000', 'max:2100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => ['country' => strtoupper((string) $request->validated('country')), 'region' => $request->validated('region') === null ? null : strtoupper((string) $request->validated('region')), 'year' => $year, 'dates' => $catalog->forYear((string) $request->validated('country'), $request->validated('region'), $year)]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', BusinessHoursCalendar::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/esm/helpdesk/macros`

- **Route Name**: `api.v1.esm.helpdesk.macros.index`
- **Action**: `Modules\ServiceManagement\Http\Controllers\AgentToolsController@macros`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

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

### `POST /api/v1/esm/helpdesk/macros`

- **Route Name**: `api.v1.esm.helpdesk.macros.store`
- **Action**: `Modules\ServiceManagement\Http\Controllers\AgentToolsController@storeMacro`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\SaveAgentToolRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `title`: `[$required, 'string', 'max:150']`
    - `category`: `['sometimes', 'nullable', 'string', 'max:80']`
    - `locale`: `['sometimes', 'nullable', 'string', Rule::in(HelpdeskLocales::All)]`
    - `body`: `[$required, 'string', 'max:20000']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PATCH /api/v1/esm/helpdesk/macros/{id}`

- **Route Name**: `api.v1.esm.helpdesk.macros.update`
- **Action**: `Modules\ServiceManagement\Http\Controllers\AgentToolsController@updateMacro`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\SaveAgentToolRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `title`: `[$required, 'string', 'max:150']`
    - `category`: `['sometimes', 'nullable', 'string', 'max:80']`
    - `locale`: `['sometimes', 'nullable', 'string', Rule::in(HelpdeskLocales::All)]`
    - `body`: `[$required, 'string', 'max:20000']`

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

### `DELETE /api/v1/esm/helpdesk/macros/{id}`

- **Route Name**: `api.v1.esm.helpdesk.macros.destroy`
- **Action**: `Modules\ServiceManagement\Http\Controllers\AgentToolsController@destroyMacro`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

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

### `GET|HEAD /api/v1/esm/helpdesk/mailboxes`

- **Route Name**: `api.v1.esm.helpdesk.mailboxes.index`
- **Action**: `Modules\ServiceManagement\Http\Controllers\SupportMailboxController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\SupportMailboxResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `email_address`: `$this->email_address`
  - `imap_host`: `$this->imap_host`
  - `imap_port`: `(int) $this->imap_port`
  - `has_credentials`: `$this->imap_password !== null && $this->imap_password !== ''`
  - `default_team_id`: `$this->default_team_id`
  - `default_category_id`: `$this->default_category_id`
  - `default_priority`: `$this->default_priority`
  - `is_active`: `(bool) $this->is_active`
  - `last_uid`: `(int) $this->last_uid`
  - `last_polled_at`: `$this->last_polled_at?->toIso8601String()`
  - `last_error`: `$this->last_error`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', SupportMailbox::class`
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/esm/helpdesk/mailboxes`

- **Route Name**: `api.v1.esm.helpdesk.mailboxes.store`
- **Action**: `Modules\ServiceManagement\Http\Controllers\SupportMailboxController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\SaveSupportMailboxRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `[$required, 'string', 'max:150']`
    - `email_address`: `[$required, 'email', 'max:180', Rule::unique('esm_support_mailboxes', 'email_address')->where('tenant_id', app(TenantContext::class)->getTenantId())->whereNull('deleted_at')->ignore($mailboxId)]`
    - `imap_host`: `[$required, 'string', 'max:180', new PublicHost()]`
    - `imap_port`: `['sometimes', 'integer', Rule::in(self::IMAP_PORTS)]`
    - `imap_username`: `[$required, 'string', 'max:255']`
    - `imap_password`: `[$required, 'string', 'max:255']`
    - `default_team_id`: `['sometimes', 'nullable', 'uuid', $this->tenantOwns('esm_service_teams')]`
    - `default_category_id`: `['sometimes', 'nullable', 'uuid', $this->tenantExists('esm_service_categories')]`
    - `default_priority`: `['sometimes', 'string', 'in:low,medium,high,critical']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\SupportMailboxResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `email_address`: `$this->email_address`
  - `imap_host`: `$this->imap_host`
  - `imap_port`: `(int) $this->imap_port`
  - `has_credentials`: `$this->imap_password !== null && $this->imap_password !== ''`
  - `default_team_id`: `$this->default_team_id`
  - `default_category_id`: `$this->default_category_id`
  - `default_priority`: `$this->default_priority`
  - `is_active`: `(bool) $this->is_active`
  - `last_uid`: `(int) $this->last_uid`
  - `last_polled_at`: `$this->last_polled_at?->toIso8601String()`
  - `last_error`: `$this->last_error`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', SupportMailbox::class`
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PATCH /api/v1/esm/helpdesk/mailboxes/{id}`

- **Route Name**: `api.v1.esm.helpdesk.mailboxes.update`
- **Action**: `Modules\ServiceManagement\Http\Controllers\SupportMailboxController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\SaveSupportMailboxRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `[$required, 'string', 'max:150']`
    - `email_address`: `[$required, 'email', 'max:180', Rule::unique('esm_support_mailboxes', 'email_address')->where('tenant_id', app(TenantContext::class)->getTenantId())->whereNull('deleted_at')->ignore($mailboxId)]`
    - `imap_host`: `[$required, 'string', 'max:180', new PublicHost()]`
    - `imap_port`: `['sometimes', 'integer', Rule::in(self::IMAP_PORTS)]`
    - `imap_username`: `[$required, 'string', 'max:255']`
    - `imap_password`: `[$required, 'string', 'max:255']`
    - `default_team_id`: `['sometimes', 'nullable', 'uuid', $this->tenantOwns('esm_service_teams')]`
    - `default_category_id`: `['sometimes', 'nullable', 'uuid', $this->tenantExists('esm_service_categories')]`
    - `default_priority`: `['sometimes', 'string', 'in:low,medium,high,critical']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\SupportMailboxResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `email_address`: `$this->email_address`
  - `imap_host`: `$this->imap_host`
  - `imap_port`: `(int) $this->imap_port`
  - `has_credentials`: `$this->imap_password !== null && $this->imap_password !== ''`
  - `default_team_id`: `$this->default_team_id`
  - `default_category_id`: `$this->default_category_id`
  - `default_priority`: `$this->default_priority`
  - `is_active`: `(bool) $this->is_active`
  - `last_uid`: `(int) $this->last_uid`
  - `last_polled_at`: `$this->last_polled_at?->toIso8601String()`
  - `last_error`: `$this->last_error`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $mailbox`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/esm/helpdesk/mailboxes/{id}`

- **Route Name**: `api.v1.esm.helpdesk.mailboxes.destroy`
- **Action**: `Modules\ServiceManagement\Http\Controllers\SupportMailboxController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 204, 401, 403, 404)
- **Inline Response**: `response()->json(null, 204)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $mailbox`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/esm/helpdesk/mailboxes/{id}/messages`

- **Route Name**: `api.v1.esm.helpdesk.mailboxes.messages`
- **Action**: `Modules\ServiceManagement\Http\Controllers\SupportMailboxController@messages`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\SupportMailboxMessageResource`
  - `id`: `$this->id`
  - `mailbox_id`: `$this->mailbox_id`
  - `uid`: `(int) $this->uid`
  - `message_id`: `$this->message_id`
  - `from_email`: `$this->from_email`
  - `subject`: `$this->subject`
  - `outcome`: `$this->outcome`
  - `ticket_id`: `$this->ticket_id`
  - `reason`: `$this->reason`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $mailbox`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/esm/helpdesk/mailboxes/{id}/poll`

- **Route Name**: `api.v1.esm.helpdesk.mailboxes.poll`
- **Action**: `Modules\ServiceManagement\Http\Controllers\SupportMailboxController@poll`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['message' => 'Mailbox poll queued'], 202)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $mailbox`
- **Eventi / Job**: `PollSupportMailboxesJob`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/esm/helpdesk/metrics`

- **Route Name**: `api.v1.esm.helpdesk.metrics`
- **Action**: `Modules\ServiceManagement\Http\Controllers\HelpdeskSlaController@metrics`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\HelpdeskInsightsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `risk_percent`: `['sometimes', 'integer', 'min:1', 'max:100']`
    - `limit`: `['sometimes', 'integer', 'min:1', 'max:500']`
    - `from`: `['sometimes', 'date_format:Y-m-d']`
    - `to`: `['sometimes', 'date_format:Y-m-d', 'after_or_equal:from']`
    - `group_by`: `['sometimes', 'string', Rule::in(HelpdeskInsightsService::GroupBy)]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $insights->csatAndMttr($this->tenantId(), $from, $to, (string) ($request->validated('group_by') ?? 'queue'))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewReports', HelpdeskSetting::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/esm/helpdesk/notification-preferences`

- **Route Name**: `api.v1.esm.helpdesk.notification-preferences.show`
- **Action**: `Modules\ServiceManagement\Http\Controllers\HelpdeskNotificationController@preferences`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $notifier->preferencesOf($this->tenantId(), $request->user()->id)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/esm/helpdesk/notification-preferences`

- **Route Name**: `api.v1.esm.helpdesk.notification-preferences.update`
- **Action**: `Modules\ServiceManagement\Http\Controllers\HelpdeskNotificationController@updatePreferences`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\UpdateNotificationPreferencesRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `preferences`: `['required', 'array', 'min:1']`
    - `preferences.*.event`: `['required', 'string', 'distinct', Rule::in(HelpdeskTicketChanged::types())]`
    - `preferences.*.mail`: `['required', 'boolean']`
    - `preferences.*.in_app`: `['required', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $notifier->preferencesOf($this->tenantId(), $userId)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/esm/helpdesk/notifications`

- **Route Name**: `api.v1.esm.helpdesk.notifications.index`
- **Action**: `Modules\ServiceManagement\Http\Controllers\HelpdeskNotificationController@notifications`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `unread`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\HelpdeskNotificationResource`
  - `id`: `$this->id`
  - `ticket_id`: `$this->ticket_id`
  - `event`: `$this->event`
  - `title`: `$this->title`
  - `body`: `$this->body`
  - `read_at`: `$this->read_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/esm/helpdesk/notifications/{id}/read`

- **Route Name**: `api.v1.esm.helpdesk.notifications.read`
- **Action**: `Modules\ServiceManagement\Http\Controllers\HelpdeskNotificationController@markRead`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\HelpdeskNotificationResource`
  - `id`: `$this->id`
  - `ticket_id`: `$this->ticket_id`
  - `event`: `$this->event`
  - `title`: `$this->title`
  - `body`: `$this->body`
  - `read_at`: `$this->read_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/esm/helpdesk/priority-matrix`

- **Route Name**: `api.v1.esm.helpdesk.priority-matrix`
- **Action**: `Modules\ServiceManagement\Http\Controllers\HelpdeskTicketController@priorityMatrix`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => ['levels' => TicketPriorityMatrix::Levels, 'matrix' => $matrix->matrix()]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/esm/helpdesk/reports`

- **Route Name**: `api.v1.esm.helpdesk.reports`
- **Action**: `Modules\ServiceManagement\Http\Controllers\HelpdeskReportController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\HelpdeskReportRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `from`: `['sometimes', 'date_format:Y-m-d']`
    - `to`: `['sometimes', 'date_format:Y-m-d', 'after_or_equal:from']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $reports->report((string) $tenantContext->getTenantId(), $from, $to)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewReports', HelpdeskSetting::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/esm/helpdesk/routing-rules`

- **Route Name**: `api.v1.esm.helpdesk.routing-rules.index`
- **Action**: `Modules\ServiceManagement\Http\Controllers\HelpdeskAutomationController@routingRules`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\RoutingRuleResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `position`: `(int) $this->position`
  - `is_active`: `(bool) $this->is_active`
  - `stop_processing`: `(bool) $this->stop_processing`
  - `conditions`: `$this->conditions ?? (object) []`
  - `actions`: `$this->actions ?? (object) []`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', RoutingRule::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/esm/helpdesk/routing-rules`

- **Route Name**: `api.v1.esm.helpdesk.routing-rules.store`
- **Action**: `Modules\ServiceManagement\Http\Controllers\HelpdeskAutomationController@storeRoutingRule`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\SaveRoutingRuleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `[$required, 'string', 'max:150']`
    - `position`: `['sometimes', 'integer', 'min:0', 'max:100000']`
    - `is_active`: `['sometimes', 'boolean']`
    - `stop_processing`: `['sometimes', 'boolean']`
    - `conditions`: `['sometimes', 'nullable', 'array']`
    - `conditions.category_ids`: `['sometimes', 'array']`
    - `conditions.category_ids.*`: `['uuid', $this->tenantExists('esm_service_categories')]`
    - `conditions.sources`: `['sometimes', 'array']`
    - `conditions.sources.*`: `['string', 'in:portal,email,phone,chat,api,field,monitoring']`
    - `conditions.customer_ids`: `['sometimes', 'array']`
    - `conditions.customer_ids.*`: `['uuid', $this->tenantOwns('contacts')]`
    - `conditions.keywords`: `['sometimes', 'array', 'max:50']`
    - `conditions.keywords.*`: `['string', 'max:100']`
    - `conditions.priorities`: `['sometimes', 'array']`
    - `conditions.priorities.*`: `['string', 'in:low,medium,high,critical']`
    - `actions`: `[$required, 'array']`
    - `actions.assign_team_id`: `['sometimes', 'nullable', 'uuid', $this->tenantOwns('esm_service_teams')]`
    - `actions.assign_technician_id`: `['sometimes', 'nullable', 'uuid', $this->tenantOwns('esm_service_technicians')]`
    - `actions.assignment_strategy`: `['sometimes', 'nullable', 'string', Rule::in(TicketAssignmentService::strategies())]`
    - `actions.set_priority`: `['sometimes', 'nullable', 'string', 'in:low,medium,high,critical']`
    - `actions.add_tags`: `['sometimes', 'array', 'max:20']`
    - `actions.add_tags.*`: `['string', 'max:50']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\RoutingRuleResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `position`: `(int) $this->position`
  - `is_active`: `(bool) $this->is_active`
  - `stop_processing`: `(bool) $this->stop_processing`
  - `conditions`: `$this->conditions ?? (object) []`
  - `actions`: `$this->actions ?? (object) []`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', RoutingRule::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PATCH /api/v1/esm/helpdesk/routing-rules/{id}`

- **Route Name**: `api.v1.esm.helpdesk.routing-rules.update`
- **Action**: `Modules\ServiceManagement\Http\Controllers\HelpdeskAutomationController@updateRoutingRule`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\SaveRoutingRuleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `[$required, 'string', 'max:150']`
    - `position`: `['sometimes', 'integer', 'min:0', 'max:100000']`
    - `is_active`: `['sometimes', 'boolean']`
    - `stop_processing`: `['sometimes', 'boolean']`
    - `conditions`: `['sometimes', 'nullable', 'array']`
    - `conditions.category_ids`: `['sometimes', 'array']`
    - `conditions.category_ids.*`: `['uuid', $this->tenantExists('esm_service_categories')]`
    - `conditions.sources`: `['sometimes', 'array']`
    - `conditions.sources.*`: `['string', 'in:portal,email,phone,chat,api,field,monitoring']`
    - `conditions.customer_ids`: `['sometimes', 'array']`
    - `conditions.customer_ids.*`: `['uuid', $this->tenantOwns('contacts')]`
    - `conditions.keywords`: `['sometimes', 'array', 'max:50']`
    - `conditions.keywords.*`: `['string', 'max:100']`
    - `conditions.priorities`: `['sometimes', 'array']`
    - `conditions.priorities.*`: `['string', 'in:low,medium,high,critical']`
    - `actions`: `[$required, 'array']`
    - `actions.assign_team_id`: `['sometimes', 'nullable', 'uuid', $this->tenantOwns('esm_service_teams')]`
    - `actions.assign_technician_id`: `['sometimes', 'nullable', 'uuid', $this->tenantOwns('esm_service_technicians')]`
    - `actions.assignment_strategy`: `['sometimes', 'nullable', 'string', Rule::in(TicketAssignmentService::strategies())]`
    - `actions.set_priority`: `['sometimes', 'nullable', 'string', 'in:low,medium,high,critical']`
    - `actions.add_tags`: `['sometimes', 'array', 'max:20']`
    - `actions.add_tags.*`: `['string', 'max:50']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\RoutingRuleResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `position`: `(int) $this->position`
  - `is_active`: `(bool) $this->is_active`
  - `stop_processing`: `(bool) $this->stop_processing`
  - `conditions`: `$this->conditions ?? (object) []`
  - `actions`: `$this->actions ?? (object) []`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $rule`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/esm/helpdesk/routing-rules/{id}`

- **Route Name**: `api.v1.esm.helpdesk.routing-rules.destroy`
- **Action**: `Modules\ServiceManagement\Http\Controllers\HelpdeskAutomationController@destroyRoutingRule`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 204, 401, 403, 404)
- **Inline Response**: `response()->json(null, 204)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $rule`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/esm/helpdesk/settings`

- **Route Name**: `api.v1.esm.helpdesk.settings.show`
- **Action**: `Modules\ServiceManagement\Http\Controllers\HelpdeskAutomationController@settings`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\HelpdeskSettingResource`
  - `reopen_window_days`: `(int) $this->reopen_window_days`
  - `business_hours_calendar_id`: `$this->business_hours_calendar_id`
  - `sla_warning_percent`: `(int) $this->sla_warning_percent`
  - `csat_enabled`: `(bool) $this->csat_enabled`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', HelpdeskSetting::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/esm/helpdesk/settings`

- **Route Name**: `api.v1.esm.helpdesk.settings.update`
- **Action**: `Modules\ServiceManagement\Http\Controllers\HelpdeskAutomationController@updateSettings`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\UpdateHelpdeskSettingsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reopen_window_days`: `['sometimes', 'integer', 'min:0', 'max:365']`
    - `business_hours_calendar_id`: `['sometimes', 'nullable', 'uuid', $this->tenantOwns('esm_business_hours_calendars')]`
    - `sla_warning_percent`: `['sometimes', 'integer', 'min:1', 'max:99']`
    - `csat_enabled`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\HelpdeskSettingResource`
  - `reopen_window_days`: `(int) $this->reopen_window_days`
  - `business_hours_calendar_id`: `$this->business_hours_calendar_id`
  - `sla_warning_percent`: `(int) $this->sla_warning_percent`
  - `csat_enabled`: `(bool) $this->csat_enabled`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', HelpdeskSetting::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/esm/helpdesk/sla-policies/{id}/settings`

- **Route Name**: `api.v1.esm.helpdesk.sla-policies.settings`
- **Action**: `Modules\ServiceManagement\Http\Controllers\HelpdeskSlaController@updatePolicySettings`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\UpdateSlaPolicySettingsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `escalation_chain_id`: `['sometimes', 'nullable', 'uuid', $this->tenantOwns('esm_escalation_chains')]`
    - `next_update_interval_minutes`: `['sometimes', 'nullable', 'integer', 'min:1', 'max:525600']`
    - `pause_on_on_hold`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => ['id' => $policy->id, 'escalation_chain_id' => $policy->escalation_chain_id, 'next_update_interval_minutes' => $policy->next_update_interval_minutes, 'pause_on_on_hold' => (bool) $policy->pause_on_on_hold]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', EscalationChain::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/esm/helpdesk/teams/{id}/assignment`

- **Route Name**: `api.v1.esm.helpdesk.teams.assignment`
- **Action**: `Modules\ServiceManagement\Http\Controllers\HelpdeskAutomationController@updateTeamAssignment`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\UpdateTeamAssignmentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `assignment_strategy`: `['required', 'string', Rule::in(TicketAssignmentService::strategies())]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => ['id' => $team->id, 'assignment_strategy' => $team->assignment_strategy]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $team`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/esm/helpdesk/views`

- **Route Name**: `api.v1.esm.helpdesk.views.index`
- **Action**: `Modules\ServiceManagement\Http\Controllers\AgentToolsController@views`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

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

### `POST /api/v1/esm/helpdesk/views`

- **Route Name**: `api.v1.esm.helpdesk.views.store`
- **Action**: `Modules\ServiceManagement\Http\Controllers\AgentToolsController@storeView`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\SaveAgentToolRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `title`: `[$required, 'string', 'max:150']`
    - `category`: `['sometimes', 'nullable', 'string', 'max:80']`
    - `locale`: `['sometimes', 'nullable', 'string', Rule::in(HelpdeskLocales::All)]`
    - `body`: `[$required, 'string', 'max:20000']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PATCH /api/v1/esm/helpdesk/views/{id}`

- **Route Name**: `api.v1.esm.helpdesk.views.update`
- **Action**: `Modules\ServiceManagement\Http\Controllers\AgentToolsController@updateView`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\SaveAgentToolRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `title`: `[$required, 'string', 'max:150']`
    - `category`: `['sometimes', 'nullable', 'string', 'max:80']`
    - `locale`: `['sometimes', 'nullable', 'string', Rule::in(HelpdeskLocales::All)]`
    - `body`: `[$required, 'string', 'max:20000']`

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

### `DELETE /api/v1/esm/helpdesk/views/{id}`

- **Route Name**: `api.v1.esm.helpdesk.views.destroy`
- **Action**: `Modules\ServiceManagement\Http\Controllers\AgentToolsController@destroyView`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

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

### `GET|HEAD /api/v1/esm/incidents`

- **Route Name**: `api.v1.esm.incidents.index`
- **Action**: `Modules\ServiceManagement\Http\Controllers\ITSMController@incidents`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\IncidentResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `incident_number`: `$this->incident_number`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `severity`: `$this->severity`
  - `impact`: `$this->impact`
  - `urgency`: `$this->urgency`
  - `status`: `$this->status`
  - `service_category_id`: `$this->service_category_id`
  - `affected_asset_id`: `$this->affected_asset_id`
  - `reported_by_id`: `$this->reported_by_id`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `is_major_incident`: `(bool) $this->is_major_incident`
  - `is_locked`: `(bool) $this->is_locked`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/esm/incidents`

- **Route Name**: `api.v1.esm.incidents.store`
- **Action**: `Modules\ServiceManagement\Http\Controllers\ITSMController@storeIncident`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\StoreIncidentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `title`: `['required', 'string', 'max:255']`
    - `description`: `['nullable', 'string']`
    - `severity`: `['nullable', 'string', 'in:low,medium,high,critical,catastrophic']`
    - `impact`: `['nullable', 'string', 'in:minor,moderate,significant,extensive']`
    - `urgency`: `['nullable', 'string', 'in:low,medium,high,immediate']`
    - `service_category_id`: `['nullable', 'uuid', $this->tenantExists('esm_service_categories')]`
    - `affected_asset_id`: `['nullable', 'uuid', $this->tenantOwns('eam_fixed_assets')]`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\IncidentResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `incident_number`: `$this->incident_number`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `severity`: `$this->severity`
  - `impact`: `$this->impact`
  - `urgency`: `$this->urgency`
  - `status`: `$this->status`
  - `service_category_id`: `$this->service_category_id`
  - `affected_asset_id`: `$this->affected_asset_id`
  - `reported_by_id`: `$this->reported_by_id`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `is_major_incident`: `(bool) $this->is_major_incident`
  - `is_locked`: `(bool) $this->is_locked`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`, `$this->incidentService->createIncident()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/esm/incidents/{incident}/resolve`

- **Route Name**: `api.v1.esm.incidents.resolve`
- **Action**: `Modules\ServiceManagement\Http\Controllers\ITSMController@resolveIncident`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `incident`
- **Query/Input Estratti**:
  - `resolution_summary`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\IncidentResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `incident_number`: `$this->incident_number`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `severity`: `$this->severity`
  - `impact`: `$this->impact`
  - `urgency`: `$this->urgency`
  - `status`: `$this->status`
  - `service_category_id`: `$this->service_category_id`
  - `affected_asset_id`: `$this->affected_asset_id`
  - `reported_by_id`: `$this->reported_by_id`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `is_major_incident`: `(bool) $this->is_major_incident`
  - `is_locked`: `(bool) $this->is_locked`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->incidentService->resolveIncident()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/esm/kb/articles`

- **Route Name**: `api.v1.esm.kb.articles.index`
- **Action**: `Modules\ServiceManagement\Http\Controllers\KnowledgeBaseController@articles`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\SearchKnowledgeArticlesRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `q`: `['sometimes', 'string', 'max:200']`
    - `visibility`: `['sometimes', 'string', 'in:internal,public']`
    - `locale`: `['sometimes', 'string', Rule::in(HelpdeskLocales::All)]`
    - `knowledge_category_id`: `['sometimes', 'uuid']`
    - `is_published`: `['sometimes', 'boolean']`
    - `page`: `['sometimes', 'integer', 'min:1']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\KnowledgeArticleResource`
  - `id`: `$this->id`
  - `article_number`: `$this->article_number`
  - `title`: `$this->title`
  - `locale`: `$this->locale`
  - `summary`: `$this->summary`
  - `content`: `$this->content`
  - `knowledge_category_id`: `$this->knowledge_category_id`
  - `category_id`: `$this->category_id`
  - `visibility`: `$this->visibility`
  - `is_published`: `(bool) $this->is_published`
  - `published_at`: `$this->published_at?->toIso8601String()`
  - `current_version`: `(int) $this->current_version`
  - `tags`: `$this->tags ?? []`
  - `views_count`: `(int) $this->views_count`
  - `helpful_count`: `(int) $this->helpful_count`
  - `author_user_id`: `$this->author_user_id`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', KnowledgeArticle::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/esm/kb/articles`

- **Route Name**: `api.v1.esm.kb.articles.store`
- **Action**: `Modules\ServiceManagement\Http\Controllers\KnowledgeBaseController@storeArticle`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\SaveKnowledgeArticleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `title`: `[$required, 'string', 'max:200']`
    - `summary`: `['sometimes', 'nullable', 'string', 'max:2000']`
    - `content`: `[$required, 'string', 'max:200000']`
    - `knowledge_category_id`: `['sometimes', 'nullable', 'uuid', $this->tenantOwns('esm_knowledge_categories')]`
    - `category_id`: `['sometimes', 'nullable', 'uuid', $this->tenantExists('esm_service_categories')]`
    - `visibility`: `['sometimes', 'string', 'in:internal,public']`
    - `locale`: `['sometimes', 'nullable', 'string', Rule::in(HelpdeskLocales::All)]`
    - `is_published`: `['sometimes', 'boolean']`
    - `tags`: `['sometimes', 'array', 'max:30']`
    - `tags.*`: `['string', 'max:50']`
    - `change_note`: `['sometimes', 'nullable', 'string', 'max:500']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\KnowledgeArticleResource`
  - `id`: `$this->id`
  - `article_number`: `$this->article_number`
  - `title`: `$this->title`
  - `locale`: `$this->locale`
  - `summary`: `$this->summary`
  - `content`: `$this->content`
  - `knowledge_category_id`: `$this->knowledge_category_id`
  - `category_id`: `$this->category_id`
  - `visibility`: `$this->visibility`
  - `is_published`: `(bool) $this->is_published`
  - `published_at`: `$this->published_at?->toIso8601String()`
  - `current_version`: `(int) $this->current_version`
  - `tags`: `$this->tags ?? []`
  - `views_count`: `(int) $this->views_count`
  - `helpful_count`: `(int) $this->helpful_count`
  - `author_user_id`: `$this->author_user_id`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', KnowledgeArticle::class`
- **Service / Action Calls**: `$this->knowledgeBase->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/esm/kb/articles/{id}`

- **Route Name**: `api.v1.esm.kb.articles.show`
- **Action**: `Modules\ServiceManagement\Http\Controllers\KnowledgeBaseController@showArticle`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\KnowledgeArticleResource`
  - `id`: `$this->id`
  - `article_number`: `$this->article_number`
  - `title`: `$this->title`
  - `locale`: `$this->locale`
  - `summary`: `$this->summary`
  - `content`: `$this->content`
  - `knowledge_category_id`: `$this->knowledge_category_id`
  - `category_id`: `$this->category_id`
  - `visibility`: `$this->visibility`
  - `is_published`: `(bool) $this->is_published`
  - `published_at`: `$this->published_at?->toIso8601String()`
  - `current_version`: `(int) $this->current_version`
  - `tags`: `$this->tags ?? []`
  - `views_count`: `(int) $this->views_count`
  - `helpful_count`: `(int) $this->helpful_count`
  - `author_user_id`: `$this->author_user_id`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $article`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PATCH /api/v1/esm/kb/articles/{id}`

- **Route Name**: `api.v1.esm.kb.articles.update`
- **Action**: `Modules\ServiceManagement\Http\Controllers\KnowledgeBaseController@updateArticle`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\SaveKnowledgeArticleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `title`: `[$required, 'string', 'max:200']`
    - `summary`: `['sometimes', 'nullable', 'string', 'max:2000']`
    - `content`: `[$required, 'string', 'max:200000']`
    - `knowledge_category_id`: `['sometimes', 'nullable', 'uuid', $this->tenantOwns('esm_knowledge_categories')]`
    - `category_id`: `['sometimes', 'nullable', 'uuid', $this->tenantExists('esm_service_categories')]`
    - `visibility`: `['sometimes', 'string', 'in:internal,public']`
    - `locale`: `['sometimes', 'nullable', 'string', Rule::in(HelpdeskLocales::All)]`
    - `is_published`: `['sometimes', 'boolean']`
    - `tags`: `['sometimes', 'array', 'max:30']`
    - `tags.*`: `['string', 'max:50']`
    - `change_note`: `['sometimes', 'nullable', 'string', 'max:500']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\KnowledgeArticleResource`
  - `id`: `$this->id`
  - `article_number`: `$this->article_number`
  - `title`: `$this->title`
  - `locale`: `$this->locale`
  - `summary`: `$this->summary`
  - `content`: `$this->content`
  - `knowledge_category_id`: `$this->knowledge_category_id`
  - `category_id`: `$this->category_id`
  - `visibility`: `$this->visibility`
  - `is_published`: `(bool) $this->is_published`
  - `published_at`: `$this->published_at?->toIso8601String()`
  - `current_version`: `(int) $this->current_version`
  - `tags`: `$this->tags ?? []`
  - `views_count`: `(int) $this->views_count`
  - `helpful_count`: `(int) $this->helpful_count`
  - `author_user_id`: `$this->author_user_id`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $article`
- **Service / Action Calls**: `$this->knowledgeBase->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/esm/kb/articles/{id}`

- **Route Name**: `api.v1.esm.kb.articles.destroy`
- **Action**: `Modules\ServiceManagement\Http\Controllers\KnowledgeBaseController@destroyArticle`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 204, 401, 403, 404)
- **Inline Response**: `response()->json(null, 204)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $article`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/esm/kb/articles/{id}/versions`

- **Route Name**: `api.v1.esm.kb.articles.versions`
- **Action**: `Modules\ServiceManagement\Http\Controllers\KnowledgeBaseController@versions`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\KnowledgeArticleVersionResource`
  - `id`: `$this->id`
  - `article_id`: `$this->article_id`
  - `version`: `(int) $this->version`
  - `title`: `$this->title`
  - `summary`: `$this->summary`
  - `content`: `$this->content`
  - `author_user_id`: `$this->author_user_id`
  - `change_note`: `$this->change_note`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $article`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/esm/kb/articles/{id}/versions/{version}/restore`

- **Route Name**: `api.v1.esm.kb.articles.versions.restore`
- **Action**: `Modules\ServiceManagement\Http\Controllers\KnowledgeBaseController@restoreVersion`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `id`, `version`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\KnowledgeArticleResource`
  - `id`: `$this->id`
  - `article_number`: `$this->article_number`
  - `title`: `$this->title`
  - `locale`: `$this->locale`
  - `summary`: `$this->summary`
  - `content`: `$this->content`
  - `knowledge_category_id`: `$this->knowledge_category_id`
  - `category_id`: `$this->category_id`
  - `visibility`: `$this->visibility`
  - `is_published`: `(bool) $this->is_published`
  - `published_at`: `$this->published_at?->toIso8601String()`
  - `current_version`: `(int) $this->current_version`
  - `tags`: `$this->tags ?? []`
  - `views_count`: `(int) $this->views_count`
  - `helpful_count`: `(int) $this->helpful_count`
  - `author_user_id`: `$this->author_user_id`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $article`
- **Service / Action Calls**: `$this->knowledgeBase->restore()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/esm/kb/categories`

- **Route Name**: `api.v1.esm.kb.categories.index`
- **Action**: `Modules\ServiceManagement\Http\Controllers\KnowledgeBaseController@categories`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\KnowledgeCategoryResource`
  - `id`: `$this->id`
  - `parent_id`: `$this->parent_id`
  - `name`: `$this->name`
  - `visibility`: `$this->visibility`
  - `position`: `(int) $this->position`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', KnowledgeCategory::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/esm/kb/categories`

- **Route Name**: `api.v1.esm.kb.categories.store`
- **Action**: `Modules\ServiceManagement\Http\Controllers\KnowledgeBaseController@storeCategory`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\SaveKnowledgeCategoryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `[$this->isMethod('POST') ? 'required' : 'sometimes', 'string', 'max:150']`
    - `parent_id`: `['sometimes', 'nullable', 'uuid', $this->tenantOwns('esm_knowledge_categories'), 'not_in:' . (string) $this->route('id')]`
    - `visibility`: `['sometimes', 'string', 'in:internal,public']`
    - `position`: `['sometimes', 'integer', 'min:0', 'max:100000']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\KnowledgeCategoryResource`
  - `id`: `$this->id`
  - `parent_id`: `$this->parent_id`
  - `name`: `$this->name`
  - `visibility`: `$this->visibility`
  - `position`: `(int) $this->position`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', KnowledgeCategory::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PATCH /api/v1/esm/kb/categories/{id}`

- **Route Name**: `api.v1.esm.kb.categories.update`
- **Action**: `Modules\ServiceManagement\Http\Controllers\KnowledgeBaseController@updateCategory`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\SaveKnowledgeCategoryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `[$this->isMethod('POST') ? 'required' : 'sometimes', 'string', 'max:150']`
    - `parent_id`: `['sometimes', 'nullable', 'uuid', $this->tenantOwns('esm_knowledge_categories'), 'not_in:' . (string) $this->route('id')]`
    - `visibility`: `['sometimes', 'string', 'in:internal,public']`
    - `position`: `['sometimes', 'integer', 'min:0', 'max:100000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\KnowledgeCategoryResource`
  - `id`: `$this->id`
  - `parent_id`: `$this->parent_id`
  - `name`: `$this->name`
  - `visibility`: `$this->visibility`
  - `position`: `(int) $this->position`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $category`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/esm/kb/categories/{id}`

- **Route Name**: `api.v1.esm.kb.categories.destroy`
- **Action**: `Modules\ServiceManagement\Http\Controllers\KnowledgeBaseController@destroyCategory`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 204, 401, 403, 404)
- **Inline Response**: `response()->json(null, 204)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $category`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/esm/loaners`

- **Route Name**: `api.v1.esm.loaners.index`
- **Action**: `Modules\ServiceManagement\Http\Controllers\LoanerController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `status`
  - `register_type`
  - `rma_order_id`
  - `overdue`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\LoanerResource`
  - `id`: `$this->id`
  - `rma_order_id`: `$this->rma_order_id`
  - `loaner_serial_number`: `$this->loaner_serial_number`
  - `loaner_stock_serial_number_id`: `$this->loaner_stock_serial_number_id`
  - `loaner_product_id`: `$this->loaner_product_id`
  - `customer_id`: `$this->customer_id`
  - `register_type`: `$this->register_type`
  - `issued_at`: `$this->issued_at->toIso8601String()`
  - `expected_return_at`: `$this->expected_return_at?->toIso8601String()`
  - `returned_at`: `$this->returned_at?->toIso8601String()`
  - `status`: `$this->status`
  - `ddt_causale`: `$this->ddt_causale`
  - `is_overdue`: `$this->resource->isOverdueAt($now, $graceDays)`
  - `days_outstanding`: `$this->resource->daysOutstandingAt($now)`
  - `overdue_alerted_at`: `$this->overdue_alerted_at?->toIso8601String()`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', Loaner::class`
- **Eager Loading (`with`/`load`)**: `'rmaOrder'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/esm/loaners/{loaner}/mark-lost`

- **Route Name**: `api.v1.esm.loaners.mark-lost`
- **Action**: `Modules\ServiceManagement\Http\Controllers\LoanerController@markLost`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `loaner`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\LoanerResource`
  - `id`: `$this->id`
  - `rma_order_id`: `$this->rma_order_id`
  - `loaner_serial_number`: `$this->loaner_serial_number`
  - `loaner_stock_serial_number_id`: `$this->loaner_stock_serial_number_id`
  - `loaner_product_id`: `$this->loaner_product_id`
  - `customer_id`: `$this->customer_id`
  - `register_type`: `$this->register_type`
  - `issued_at`: `$this->issued_at->toIso8601String()`
  - `expected_return_at`: `$this->expected_return_at?->toIso8601String()`
  - `returned_at`: `$this->returned_at?->toIso8601String()`
  - `status`: `$this->status`
  - `ddt_causale`: `$this->ddt_causale`
  - `is_overdue`: `$this->resource->isOverdueAt($now, $graceDays)`
  - `days_outstanding`: `$this->resource->daysOutstandingAt($now)`
  - `overdue_alerted_at`: `$this->overdue_alerted_at?->toIso8601String()`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $loaner`
- **Service / Action Calls**: `$this->loanerService->markLost()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/esm/loaners/{loaner}/return`

- **Route Name**: `api.v1.esm.loaners.return`
- **Action**: `Modules\ServiceManagement\Http\Controllers\LoanerController@markReturned`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `loaner`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\ReturnLoanerRequest`
  - **Regole**:
    - `returned_at`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\LoanerResource`
  - `id`: `$this->id`
  - `rma_order_id`: `$this->rma_order_id`
  - `loaner_serial_number`: `$this->loaner_serial_number`
  - `loaner_stock_serial_number_id`: `$this->loaner_stock_serial_number_id`
  - `loaner_product_id`: `$this->loaner_product_id`
  - `customer_id`: `$this->customer_id`
  - `register_type`: `$this->register_type`
  - `issued_at`: `$this->issued_at->toIso8601String()`
  - `expected_return_at`: `$this->expected_return_at?->toIso8601String()`
  - `returned_at`: `$this->returned_at?->toIso8601String()`
  - `status`: `$this->status`
  - `ddt_causale`: `$this->ddt_causale`
  - `is_overdue`: `$this->resource->isOverdueAt($now, $graceDays)`
  - `days_outstanding`: `$this->resource->daysOutstandingAt($now)`
  - `overdue_alerted_at`: `$this->overdue_alerted_at?->toIso8601String()`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $loaner`
- **Service / Action Calls**: `$this->loanerService->markReturned()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/esm/problems`

- **Route Name**: `api.v1.esm.problems.index`
- **Action**: `Modules\ServiceManagement\Http\Controllers\ITSMController@problems`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $problems])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/esm/rma-orders`

- **Route Name**: `api.v1.esm.rma-orders.index`
- **Action**: `Modules\ServiceManagement\Http\Controllers\RmaOrderController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `status`
  - `warranty_status`
  - `customer_id`
  - `serial_number`
  - `search`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\RmaOrderResource`
  - `id`: `$this->id`
  - `rma_number`: `$this->rma_number`
  - `status`: `$this->status`
  - `warranty_status`: `$this->warranty_status`
  - `equipment_passport_id`: `$this->equipment_passport_id`
  - `serial_number`: `$this->passport?->serial_number`
  - `customer_id`: `$this->customer_id`
  - `customer`: `$customer !== null ? ['id' => $customer->id, 'name' => ContactNameResolver::nameOf($customer)] : null`
  - `warranty_evaluated_at`: `$this->warranty_evaluated_at?->toIso8601String()`
  - `warranty_basis`: `$this->warranty_basis`
  - `reported_symptom`: `$this->reported_symptom`
  - `received_at`: `$this->received_at?->toIso8601String()`
  - `receipt_condition_notes`: `$this->receipt_condition_notes`
  - `receipt_photos`: `$this->receipt_photos ?? []`
  - `lab_bench_diagnostic_notes`: `$this->lab_bench_diagnostic_notes`
  - `diagnosed_at`: `$this->diagnosed_at?->toIso8601String()`
  - `estimate`: `['labour_total' => $this->estimate_labour_total, 'parts_total' => $this->estimate_parts_total, 'total' => $this->estimate_total, 'currency' => $this->currency, 'preauthorized_threshold' => $this->preauthorized_threshold, 'approval_status' => $this->estimate_approval_status, 'decided_at' => $this->estimate_decided_at?->toIso8601String(), 'decided_via' => $this->estimate_decided_via, 'expires_at' => $this->estimate_token_expires_at?->toIso8601String()]`
  - `lines`: `RmaLineResource::collection($this->lines)`
  - `loaner`: `$loaner !== null ? new LoanerResource($loaner) : null`
  - `ddt`: `['causale_outbound' => $this->ddt_causale_outbound, 'causale_return' => $this->ddt_causale_return, 'return_delivery_note_id' => $this->return_delivery_note_id, 'is_non_ownership_transfer' => (bool) $this->is_non_ownership_transfer, 'vat_exempt_art15_dpr633' => (bool) $this->vat_exempt_art15_dpr633]`
  - `repair_outcome`: `$this->repair_outcome`
  - `repair_test_notes`: `$this->repair_test_notes`
  - `vendor_claims`: `VendorClaimResource::collection($this->vendorClaims)`
  - `history`: `$this->history->map(static fn(RmaStatusHistory $entry): array => ['from' => $entry->from_status, 'to' => $entry->to_status, 'actor_type' => $entry->actor_type, 'at' => $entry->created_at?->toIso8601String(), 'note' => $entry->note])->values()->all()`
  - `returned_at`: `$this->returned_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `cancelled_at`: `$this->cancelled_at?->toIso8601String()`
  - `cancellation_reason`: `$this->cancellation_reason`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\ServiceManagement\Http\Resources\RmaLineResource`**:
    - `id`: `$this->id`
    - `line_type`: `$this->line_type`
    - `product_id`: `$this->product_id`
    - `description`: `$this->description`
    - `qty`: `$this->qty`
    - `unit_cost`: `$this->unit_cost`
    - `unit_price`: `$this->unit_price`
    - `charged_to`: `$this->charged_to`
    - `defective_part_serial`: `$this->defective_part_serial`
    - `supplier_id`: `$this->supplier_id`
    - `replacement_part_serial`: `$this->replacement_part_serial`
  - **Nested Resource `Modules\ServiceManagement\Http\Resources\LoanerResource`**:
    - `id`: `$this->id`
    - `rma_order_id`: `$this->rma_order_id`
    - `loaner_serial_number`: `$this->loaner_serial_number`
    - `loaner_stock_serial_number_id`: `$this->loaner_stock_serial_number_id`
    - `loaner_product_id`: `$this->loaner_product_id`
    - `customer_id`: `$this->customer_id`
    - `register_type`: `$this->register_type`
    - `issued_at`: `$this->issued_at->toIso8601String()`
    - `expected_return_at`: `$this->expected_return_at?->toIso8601String()`
    - `returned_at`: `$this->returned_at?->toIso8601String()`
    - `status`: `$this->status`
    - `ddt_causale`: `$this->ddt_causale`
    - `is_overdue`: `$this->resource->isOverdueAt($now, $graceDays)`
    - `days_outstanding`: `$this->resource->daysOutstandingAt($now)`
    - `overdue_alerted_at`: `$this->overdue_alerted_at?->toIso8601String()`
    - `notes`: `$this->notes`
  - **Nested Resource `Modules\ServiceManagement\Http\Resources\VendorClaimResource`**:
    - `id`: `$this->id`
    - `rma_order_id`: `$this->rma_order_id`
    - `rma_number`: `$rma?->rma_number`
    - `rma_line_id`: `$this->rma_line_id`
    - `original_supplier_id`: `$this->original_supplier_id`
    - `supplier`: `$supplier !== null ? ['id' => $supplier->id, 'name' => $supplier->company_name] : null`
    - `defective_part_serial`: `$this->defective_part_serial`
    - `defective_product_id`: `$this->defective_product_id`
    - `supplier_rma_reference`: `$this->supplier_rma_reference`
    - `status`: `$this->status`
    - `claimed_amount`: `$this->claimed_amount`
    - `currency`: `$this->currency`
    - `credit_note_reference`: `$this->credit_note_reference`
    - `resolved_at`: `$this->resolved_at?->toIso8601String()`
    - `notes`: `$this->notes`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', DepotRepairRmaOrder::class`
- **Eager Loading (`with`/`load`)**: `['passport', 'customer', 'lines', 'history', 'vendorClaims.supplier', 'loaner.rmaOrder']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/esm/rma-orders`

- **Route Name**: `api.v1.esm.rma-orders.store`
- **Action**: `Modules\ServiceManagement\Http\Controllers\RmaOrderController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `goodwill`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\StoreRmaOrderRequest`
  - **Regole**:
    - `serial_number`: `['required_without:equipment_passport_id', 'nullable', 'string', 'max:100']`
    - `equipment_passport_id`: `['required_without:serial_number', 'nullable', 'uuid']`
    - `product_id`: `['nullable', 'uuid']`
    - `reported_symptom`: `['required', 'string', 'max:5000']`
    - `preauthorized_threshold`: `['nullable', 'numeric', 'min:0']`
    - `ddt_causale_outbound`: `['nullable', 'string', Rule::enum(DdtCausale::class)]`
    - `goodwill`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\RmaOrderResource`
  - `id`: `$this->id`
  - `rma_number`: `$this->rma_number`
  - `status`: `$this->status`
  - `warranty_status`: `$this->warranty_status`
  - `equipment_passport_id`: `$this->equipment_passport_id`
  - `serial_number`: `$this->passport?->serial_number`
  - `customer_id`: `$this->customer_id`
  - `customer`: `$customer !== null ? ['id' => $customer->id, 'name' => ContactNameResolver::nameOf($customer)] : null`
  - `warranty_evaluated_at`: `$this->warranty_evaluated_at?->toIso8601String()`
  - `warranty_basis`: `$this->warranty_basis`
  - `reported_symptom`: `$this->reported_symptom`
  - `received_at`: `$this->received_at?->toIso8601String()`
  - `receipt_condition_notes`: `$this->receipt_condition_notes`
  - `receipt_photos`: `$this->receipt_photos ?? []`
  - `lab_bench_diagnostic_notes`: `$this->lab_bench_diagnostic_notes`
  - `diagnosed_at`: `$this->diagnosed_at?->toIso8601String()`
  - `estimate`: `['labour_total' => $this->estimate_labour_total, 'parts_total' => $this->estimate_parts_total, 'total' => $this->estimate_total, 'currency' => $this->currency, 'preauthorized_threshold' => $this->preauthorized_threshold, 'approval_status' => $this->estimate_approval_status, 'decided_at' => $this->estimate_decided_at?->toIso8601String(), 'decided_via' => $this->estimate_decided_via, 'expires_at' => $this->estimate_token_expires_at?->toIso8601String()]`
  - `lines`: `RmaLineResource::collection($this->lines)`
  - `loaner`: `$loaner !== null ? new LoanerResource($loaner) : null`
  - `ddt`: `['causale_outbound' => $this->ddt_causale_outbound, 'causale_return' => $this->ddt_causale_return, 'return_delivery_note_id' => $this->return_delivery_note_id, 'is_non_ownership_transfer' => (bool) $this->is_non_ownership_transfer, 'vat_exempt_art15_dpr633' => (bool) $this->vat_exempt_art15_dpr633]`
  - `repair_outcome`: `$this->repair_outcome`
  - `repair_test_notes`: `$this->repair_test_notes`
  - `vendor_claims`: `VendorClaimResource::collection($this->vendorClaims)`
  - `history`: `$this->history->map(static fn(RmaStatusHistory $entry): array => ['from' => $entry->from_status, 'to' => $entry->to_status, 'actor_type' => $entry->actor_type, 'at' => $entry->created_at?->toIso8601String(), 'note' => $entry->note])->values()->all()`
  - `returned_at`: `$this->returned_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `cancelled_at`: `$this->cancelled_at?->toIso8601String()`
  - `cancellation_reason`: `$this->cancellation_reason`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\ServiceManagement\Http\Resources\RmaLineResource`**:
    - `id`: `$this->id`
    - `line_type`: `$this->line_type`
    - `product_id`: `$this->product_id`
    - `description`: `$this->description`
    - `qty`: `$this->qty`
    - `unit_cost`: `$this->unit_cost`
    - `unit_price`: `$this->unit_price`
    - `charged_to`: `$this->charged_to`
    - `defective_part_serial`: `$this->defective_part_serial`
    - `supplier_id`: `$this->supplier_id`
    - `replacement_part_serial`: `$this->replacement_part_serial`
  - **Nested Resource `Modules\ServiceManagement\Http\Resources\LoanerResource`**:
    - `id`: `$this->id`
    - `rma_order_id`: `$this->rma_order_id`
    - `loaner_serial_number`: `$this->loaner_serial_number`
    - `loaner_stock_serial_number_id`: `$this->loaner_stock_serial_number_id`
    - `loaner_product_id`: `$this->loaner_product_id`
    - `customer_id`: `$this->customer_id`
    - `register_type`: `$this->register_type`
    - `issued_at`: `$this->issued_at->toIso8601String()`
    - `expected_return_at`: `$this->expected_return_at?->toIso8601String()`
    - `returned_at`: `$this->returned_at?->toIso8601String()`
    - `status`: `$this->status`
    - `ddt_causale`: `$this->ddt_causale`
    - `is_overdue`: `$this->resource->isOverdueAt($now, $graceDays)`
    - `days_outstanding`: `$this->resource->daysOutstandingAt($now)`
    - `overdue_alerted_at`: `$this->overdue_alerted_at?->toIso8601String()`
    - `notes`: `$this->notes`
  - **Nested Resource `Modules\ServiceManagement\Http\Resources\VendorClaimResource`**:
    - `id`: `$this->id`
    - `rma_order_id`: `$this->rma_order_id`
    - `rma_number`: `$rma?->rma_number`
    - `rma_line_id`: `$this->rma_line_id`
    - `original_supplier_id`: `$this->original_supplier_id`
    - `supplier`: `$supplier !== null ? ['id' => $supplier->id, 'name' => $supplier->company_name] : null`
    - `defective_part_serial`: `$this->defective_part_serial`
    - `defective_product_id`: `$this->defective_product_id`
    - `supplier_rma_reference`: `$this->supplier_rma_reference`
    - `status`: `$this->status`
    - `claimed_amount`: `$this->claimed_amount`
    - `currency`: `$this->currency`
    - `credit_note_reference`: `$this->credit_note_reference`
    - `resolved_at`: `$this->resolved_at?->toIso8601String()`
    - `notes`: `$this->notes`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', DepotRepairRmaOrder::class`
- **Service / Action Calls**: `$this->issueAction->execute()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->boolean('goodwill'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/esm/rma-orders/board`

- **Route Name**: `api.v1.esm.rma-orders.board`
- **Action**: `Modules\ServiceManagement\Http\Controllers\RmaKanbanController`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `warranty_status`
  - `customer_id`
  - `include_closed`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => ['columns' => $columns], 'meta' => ['generated_at' => now()->toIso8601String()]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', DepotRepairRmaOrder::class`
- **Service / Action Calls**: `$this->rmaService->board()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/esm/rma-orders/{rmaOrder}`

- **Route Name**: `api.v1.esm.rma-orders.show`
- **Action**: `Modules\ServiceManagement\Http\Controllers\RmaOrderController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `rmaOrder`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\RmaOrderResource`
  - `id`: `$this->id`
  - `rma_number`: `$this->rma_number`
  - `status`: `$this->status`
  - `warranty_status`: `$this->warranty_status`
  - `equipment_passport_id`: `$this->equipment_passport_id`
  - `serial_number`: `$this->passport?->serial_number`
  - `customer_id`: `$this->customer_id`
  - `customer`: `$customer !== null ? ['id' => $customer->id, 'name' => ContactNameResolver::nameOf($customer)] : null`
  - `warranty_evaluated_at`: `$this->warranty_evaluated_at?->toIso8601String()`
  - `warranty_basis`: `$this->warranty_basis`
  - `reported_symptom`: `$this->reported_symptom`
  - `received_at`: `$this->received_at?->toIso8601String()`
  - `receipt_condition_notes`: `$this->receipt_condition_notes`
  - `receipt_photos`: `$this->receipt_photos ?? []`
  - `lab_bench_diagnostic_notes`: `$this->lab_bench_diagnostic_notes`
  - `diagnosed_at`: `$this->diagnosed_at?->toIso8601String()`
  - `estimate`: `['labour_total' => $this->estimate_labour_total, 'parts_total' => $this->estimate_parts_total, 'total' => $this->estimate_total, 'currency' => $this->currency, 'preauthorized_threshold' => $this->preauthorized_threshold, 'approval_status' => $this->estimate_approval_status, 'decided_at' => $this->estimate_decided_at?->toIso8601String(), 'decided_via' => $this->estimate_decided_via, 'expires_at' => $this->estimate_token_expires_at?->toIso8601String()]`
  - `lines`: `RmaLineResource::collection($this->lines)`
  - `loaner`: `$loaner !== null ? new LoanerResource($loaner) : null`
  - `ddt`: `['causale_outbound' => $this->ddt_causale_outbound, 'causale_return' => $this->ddt_causale_return, 'return_delivery_note_id' => $this->return_delivery_note_id, 'is_non_ownership_transfer' => (bool) $this->is_non_ownership_transfer, 'vat_exempt_art15_dpr633' => (bool) $this->vat_exempt_art15_dpr633]`
  - `repair_outcome`: `$this->repair_outcome`
  - `repair_test_notes`: `$this->repair_test_notes`
  - `vendor_claims`: `VendorClaimResource::collection($this->vendorClaims)`
  - `history`: `$this->history->map(static fn(RmaStatusHistory $entry): array => ['from' => $entry->from_status, 'to' => $entry->to_status, 'actor_type' => $entry->actor_type, 'at' => $entry->created_at?->toIso8601String(), 'note' => $entry->note])->values()->all()`
  - `returned_at`: `$this->returned_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `cancelled_at`: `$this->cancelled_at?->toIso8601String()`
  - `cancellation_reason`: `$this->cancellation_reason`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\ServiceManagement\Http\Resources\RmaLineResource`**:
    - `id`: `$this->id`
    - `line_type`: `$this->line_type`
    - `product_id`: `$this->product_id`
    - `description`: `$this->description`
    - `qty`: `$this->qty`
    - `unit_cost`: `$this->unit_cost`
    - `unit_price`: `$this->unit_price`
    - `charged_to`: `$this->charged_to`
    - `defective_part_serial`: `$this->defective_part_serial`
    - `supplier_id`: `$this->supplier_id`
    - `replacement_part_serial`: `$this->replacement_part_serial`
  - **Nested Resource `Modules\ServiceManagement\Http\Resources\LoanerResource`**:
    - `id`: `$this->id`
    - `rma_order_id`: `$this->rma_order_id`
    - `loaner_serial_number`: `$this->loaner_serial_number`
    - `loaner_stock_serial_number_id`: `$this->loaner_stock_serial_number_id`
    - `loaner_product_id`: `$this->loaner_product_id`
    - `customer_id`: `$this->customer_id`
    - `register_type`: `$this->register_type`
    - `issued_at`: `$this->issued_at->toIso8601String()`
    - `expected_return_at`: `$this->expected_return_at?->toIso8601String()`
    - `returned_at`: `$this->returned_at?->toIso8601String()`
    - `status`: `$this->status`
    - `ddt_causale`: `$this->ddt_causale`
    - `is_overdue`: `$this->resource->isOverdueAt($now, $graceDays)`
    - `days_outstanding`: `$this->resource->daysOutstandingAt($now)`
    - `overdue_alerted_at`: `$this->overdue_alerted_at?->toIso8601String()`
    - `notes`: `$this->notes`
  - **Nested Resource `Modules\ServiceManagement\Http\Resources\VendorClaimResource`**:
    - `id`: `$this->id`
    - `rma_order_id`: `$this->rma_order_id`
    - `rma_number`: `$rma?->rma_number`
    - `rma_line_id`: `$this->rma_line_id`
    - `original_supplier_id`: `$this->original_supplier_id`
    - `supplier`: `$supplier !== null ? ['id' => $supplier->id, 'name' => $supplier->company_name] : null`
    - `defective_part_serial`: `$this->defective_part_serial`
    - `defective_product_id`: `$this->defective_product_id`
    - `supplier_rma_reference`: `$this->supplier_rma_reference`
    - `status`: `$this->status`
    - `claimed_amount`: `$this->claimed_amount`
    - `currency`: `$this->currency`
    - `credit_note_reference`: `$this->credit_note_reference`
    - `resolved_at`: `$this->resolved_at?->toIso8601String()`
    - `notes`: `$this->notes`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $rmaOrder`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/esm/rma-orders/{rmaOrder}/cancel`

- **Route Name**: `api.v1.esm.rma-orders.cancel`
- **Action**: `Modules\ServiceManagement\Http\Controllers\RmaOrderController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `rmaOrder`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\CancelRmaRequest`
  - **Regole**:
    - `reason`: `['required', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'transition', $rmaOrder`
- **Service / Action Calls**: `$this->rmaService->cancel()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/esm/rma-orders/{rmaOrder}/close`

- **Route Name**: `api.v1.esm.rma-orders.close`
- **Action**: `Modules\ServiceManagement\Http\Controllers\RmaOrderController@close`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `rmaOrder`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'transition', $rmaOrder`
- **Service / Action Calls**: `$this->rmaService->close()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/esm/rma-orders/{rmaOrder}/complete-repair`

- **Route Name**: `api.v1.esm.rma-orders.complete-repair`
- **Action**: `Modules\ServiceManagement\Http\Controllers\RmaOrderController@completeRepair`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `rmaOrder`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\CompleteRmaRepairRequest`
  - **Regole**:
    - `replaced_components`: `['nullable', 'array']`
    - `replaced_components.*.old_component_id`: `['required', 'uuid']`
    - `replaced_components.*.new_component_serial`: `['required', 'string', 'max:100']`
    - `replaced_components.*.component_product_id`: `['nullable', 'uuid']`
    - `installed_firmware_version`: `['nullable', 'string', 'max:60']`
    - `test_notes`: `['nullable', 'string']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'transition', $rmaOrder`
- **Service / Action Calls**: `$this->rmaService->completeRepair()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/esm/rma-orders/{rmaOrder}/diagnosis`

- **Route Name**: `api.v1.esm.rma-orders.diagnosis`
- **Action**: `Modules\ServiceManagement\Http\Controllers\RmaOrderController@diagnosis`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `rmaOrder`
- **Query/Input Estratti**:
  - `goodwill`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\RmaDiagnosisRequest`
  - **Regole**:
    - `lab_bench_diagnostic_notes`: `['required', 'string']`
    - `repair_feasible`: `['required', 'boolean']`
    - `parts_available`: `['nullable', 'boolean']`
    - `goodwill`: `['nullable', 'boolean']`
    - `lines`: `['present', 'array']`
    - `lines.*.line_type`: `['required', 'string', 'in:part,labour']`
    - `lines.*.product_id`: `['nullable', 'uuid']`
    - `lines.*.description`: `['required', 'string', 'max:255']`
    - `lines.*.qty`: `['required', 'numeric', 'gt:0']`
    - `lines.*.unit_cost`: `['required', 'numeric', 'min:0']`
    - `lines.*.unit_price`: `['required', 'numeric', 'min:0']`
    - `lines.*.defective_part_serial`: `['nullable', 'string', 'max:100']`
    - `lines.*.supplier_id`: `['nullable', 'uuid']`
    - `lines.*.replacement_part_serial`: `['nullable', 'string', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'transition', $rmaOrder`
- **Service / Action Calls**: `$this->diagnosisAction->execute()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->boolean('goodwill'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/esm/rma-orders/{rmaOrder}/estimate/approve`

- **Route Name**: `api.v1.esm.rma-orders.estimate.approve`
- **Action**: `Modules\ServiceManagement\Http\Controllers\RmaOrderController@approveEstimate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `rmaOrder`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\RmaEstimateDecisionRequest`
  - **Regole**:
    - `note`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'transition', $rmaOrder`
- **Service / Action Calls**: `$this->rmaService->approveEstimate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/esm/rma-orders/{rmaOrder}/estimate/decline`

- **Route Name**: `api.v1.esm.rma-orders.estimate.decline`
- **Action**: `Modules\ServiceManagement\Http\Controllers\RmaOrderController@declineEstimate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `rmaOrder`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\RmaEstimateDecisionRequest`
  - **Regole**:
    - `note`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'transition', $rmaOrder`
- **Service / Action Calls**: `$this->rmaService->declineEstimate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/esm/rma-orders/{rmaOrder}/estimate/resend`

- **Route Name**: `api.v1.esm.rma-orders.estimate.resend`
- **Action**: `Modules\ServiceManagement\Http\Controllers\RmaOrderController@resendEstimate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `rmaOrder`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'transition', $rmaOrder`
- **Service / Action Calls**: `$this->rmaService->resendEstimate()`, `$this->rmaService->estimateUrl()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/esm/rma-orders/{rmaOrder}/label`

- **Route Name**: `api.v1.esm.rma-orders.label`
- **Action**: `Modules\ServiceManagement\Http\Controllers\RmaOrderController@label`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `rmaOrder`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->rmaService->label($rmaOrder)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $rmaOrder`
- **Service / Action Calls**: `$this->rmaService->label()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/esm/rma-orders/{rmaOrder}/loaners`

- **Route Name**: `api.v1.esm.rma-orders.loaners.store`
- **Action**: `Modules\ServiceManagement\Http\Controllers\LoanerController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `rmaOrder`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\StoreLoanerRequest`
  - **Regole**:
    - `loaner_serial_number`: `['required_without:loaner_stock_serial_number_id', 'nullable', 'string', 'max:100']`
    - `loaner_stock_serial_number_id`: `['required_without:loaner_serial_number', 'nullable', 'uuid']`
    - `loaner_product_id`: `['nullable', 'uuid']`
    - `register_type`: `['required', 'string', Rule::enum(LoanerRegisterType::class)]`
    - `issued_at`: `['nullable', 'date']`
    - `expected_return_at`: `['nullable', 'date']`
    - `ddt_causale`: `['nullable', 'string', Rule::enum(DdtCausale::class)]`
    - `notes`: `['nullable', 'string']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\LoanerResource`
  - `id`: `$this->id`
  - `rma_order_id`: `$this->rma_order_id`
  - `loaner_serial_number`: `$this->loaner_serial_number`
  - `loaner_stock_serial_number_id`: `$this->loaner_stock_serial_number_id`
  - `loaner_product_id`: `$this->loaner_product_id`
  - `customer_id`: `$this->customer_id`
  - `register_type`: `$this->register_type`
  - `issued_at`: `$this->issued_at->toIso8601String()`
  - `expected_return_at`: `$this->expected_return_at?->toIso8601String()`
  - `returned_at`: `$this->returned_at?->toIso8601String()`
  - `status`: `$this->status`
  - `ddt_causale`: `$this->ddt_causale`
  - `is_overdue`: `$this->resource->isOverdueAt($now, $graceDays)`
  - `days_outstanding`: `$this->resource->daysOutstandingAt($now)`
  - `overdue_alerted_at`: `$this->overdue_alerted_at?->toIso8601String()`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'issueLoaner', $rmaOrder`
- **Service / Action Calls**: `$this->loanerService->issue()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/esm/rma-orders/{rmaOrder}/parts-received`

- **Route Name**: `api.v1.esm.rma-orders.parts-received`
- **Action**: `Modules\ServiceManagement\Http\Controllers\RmaOrderController@partsReceived`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `rmaOrder`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'transition', $rmaOrder`
- **Service / Action Calls**: `$this->rmaService->markPartsReceived()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/esm/rma-orders/{rmaOrder}/receive`

- **Route Name**: `api.v1.esm.rma-orders.receive`
- **Action**: `Modules\ServiceManagement\Http\Controllers\RmaOrderController@receive`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `rmaOrder`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\ReceiveRmaRequest`
  - **Regole**:
    - `received_at`: `['nullable', 'date']`
    - `receipt_condition_notes`: `['nullable', 'string']`
    - `receipt_photos`: `['nullable', 'array', 'max:20']`
    - `receipt_photos.*.url`: `['required_without:receipt_photos.*.asset_id', 'nullable', 'string', 'max:2048']`
    - `receipt_photos.*.asset_id`: `['required_without:receipt_photos.*.url', 'nullable', 'string', 'max:100']`
    - `receipt_photos.*.caption`: `['nullable', 'string', 'max:255']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'transition', $rmaOrder`
- **Service / Action Calls**: `$this->rmaService->receive()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/esm/rma-orders/{rmaOrder}/return`

- **Route Name**: `api.v1.esm.rma-orders.return`
- **Action**: `Modules\ServiceManagement\Http\Controllers\RmaOrderController@returnToCustomer`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `rmaOrder`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\ReturnRmaRequest`
  - **Regole**:
    - `returned_at`: `['nullable', 'date']`
    - `ddt_causale_return`: `['nullable', 'string', Rule::enum(DdtCausale::class)]`
    - `vat_exempt_art15_dpr633`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'transition', $rmaOrder`
- **Service / Action Calls**: `$this->rmaService->returnToCustomer()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/esm/rma-orders/{rmaOrder}/tracking-token`

- **Route Name**: `api.v1.esm.rma-orders.tracking-token`
- **Action**: `Modules\ServiceManagement\Http\Controllers\RmaOrderController@regenerateTrackingToken`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `rmaOrder`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['message' => 'Tracking link regenerated successfully', 'data' => $this->rmaService->label($rmaOrder, $raw)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $rmaOrder`
- **Service / Action Calls**: `$this->rmaService->regenerateTrackingToken()`, `$this->rmaService->label()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/esm/service-contracts`

- **Route Name**: `api.v1.esm.service-contracts.index`
- **Action**: `Modules\ServiceManagement\Http\Controllers\ServiceContractController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `status`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\ServiceContractResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `contract_number`: `$this->contract_number`
  - `name`: `$this->name`
  - `customer_id`: `$this->customer_id`
  - `contract_type`: `$this->contract_type`
  - `status`: `$this->status`
  - `start_date`: `$this->start_date->format('Y-m-d')`
  - `end_date`: `$this->end_date?->format('Y-m-d')`
  - `contract_value`: `(string) $this->resource->getAttribute('annual_value')`
  - `currency`: `$this->currency`
  - `is_locked`: `(bool) $this->is_locked`
  - `billing_recurrence`: `$this->billing_recurrence`
  - `sla_response_hours`: `$this->sla_response_hours !== null ? (string) $this->sla_response_hours : null`
  - `included_hours`: `(string) $this->included_hours`
  - `consumed_hours`: `(string) $this->consumed_hours`
  - `remaining_hours`: `$this->remainingHours()`
  - `low_balance_threshold_percent`: `(int) $this->low_balance_threshold_percent`
  - `low_balance`: `$this->isLowBalance()`
  - `report_email`: `$this->report_email`
  - `last_residual_report_at`: `$this->last_residual_report_at?->toIso8601String()`
  - `assets`: `$this->whenLoaded('assets', fn() => EquipmentPassportResource::collection($this->assets))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\ServiceManagement\Http\Resources\EquipmentPassportResource`**:
    - `id`: `$this->id`
    - `serial_number`: `$this->serial_number`
    - `stock_serial_number_id`: `$this->stock_serial_number_id`
    - `product_id`: `$this->product_id`
    - `current_owner_customer_id`: `$this->current_owner_customer_id`
    - `customer`: `$customer !== null ? ['id' => $customer->id, 'name' => ContactNameResolver::nameOf($customer), 'country' => $customer->country] : null`
    - `original_sales_invoice_id`: `$this->original_sales_invoice_id`
    - `customer_type`: `$this->customer_type`
    - `jurisdiction`: `$this->jurisdiction`
    - `delivery_date`: `$this->delivery_date->toDateString()`
    - `warranty_policy_type`: `$this->warranty_policy_type`
    - `warranty_start_date`: `$this->warranty_start_date?->toDateString()`
    - `warranty_expiry_date`: `$this->warranty_expiry_date->toDateString()`
    - `warranty_source`: `$this->warranty_source`
    - `contract_warranty_months`: `$this->contract_warranty_months`
    - `contract_clause_reference`: `$this->contract_clause_reference`
    - `installed_firmware_version`: `$this->installed_firmware_version`
    - `asset_status`: `$this->asset_status`
    - `commissioning_date`: `$this->commissioning_date?->toDateString()`
    - `installation_site`: `$this->installation_site`
    - `warranty_status`: `$this->warrantyStatus()`
    - `extensions`: `WarrantyExtensionResource::collection($this->whenLoaded('extensions', fn() => $this->extensions, collect()))`
    - `components`: `EquipmentComponentResource::collection($this->whenLoaded('components', fn() => $this->components, collect()))`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->has('status'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/esm/service-contracts`

- **Route Name**: `api.v1.esm.service-contracts.store`
- **Action**: `Modules\ServiceManagement\Http\Controllers\MaintenanceContractController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\SaveMaintenanceContractRequest`
  - **Regole**:
    - `customer_id`: `[$partial, 'uuid', Rule::exists('contacts', 'id')->where('tenant_id', $tenantId)]`
    - `contract_number`: `[$partial, 'string', 'max:60', Rule::unique('esm_service_contracts', 'contract_number')->where('tenant_id', $tenantId)->whereNull('deleted_at')->ignore($ignoreId)]`
    - `title`: `[$partial, 'string', 'max:180']`
    - `start_date`: `[$partial, 'date']`
    - `end_date`: `['nullable', 'date', 'after_or_equal:start_date']`
    - `status`: `['sometimes', 'string', 'in:draft,active,suspended,expired,cancelled']`
    - `billing_recurrence`: `['sometimes', 'string', 'in:monthly,quarterly,yearly']`
    - `annual_value`: `['sometimes', 'numeric', 'min:0']`
    - `sla_response_hours`: `['nullable', 'numeric', 'min:0', 'max:9999']`
    - `included_hours`: `['sometimes', 'numeric', 'min:0', 'max:99999999']`
    - `low_balance_threshold_percent`: `['sometimes', 'integer', 'between:0,100']`
    - `report_email`: `['nullable', 'email', 'max:255']`
    - `asset_ids`: `['sometimes', 'array']`
    - `asset_ids.*`: `['uuid', 'distinct', Rule::exists('esm_equipment_passports', 'id')->where('tenant_id', $tenantId)]`
    - `coverage_type`: `['nullable', 'in:' . implode(',', CoveragePolicy::types())]`
    - `preventive_frequency_rule`: `['nullable', 'array']`
    - `preventive_frequency_rule.calendar`: `['nullable', 'array']`
    - `preventive_frequency_rule.calendar.every`: `['required_with:preventive_frequency_rule.calendar', 'integer', 'min:1', 'max:120']`
    - `preventive_frequency_rule.calendar.unit`: `['required_with:preventive_frequency_rule.calendar', 'in:day,week,month,year']`
    - `preventive_frequency_rule.meter`: `['nullable', 'array']`
    - `preventive_frequency_rule.meter.operating_hours`: `['nullable', 'numeric', 'gt:0']`
    - `preventive_frequency_rule.meter.cycles`: `['nullable', 'integer', 'gt:0']`
    - `preventive_frequency_rule.meter.lead_percent`: `['nullable', 'numeric', 'between:0,50']`
    - `preventive_frequency_rule.lead_days`: `['nullable', 'integer', 'between:0,365']`
    - `included_visits_per_year`: `['nullable', 'integer', 'min:0']`
    - `callout_fee_amount`: `['nullable', 'numeric', 'min:0']`
    - `hourly_labor_rate`: `['nullable', 'numeric', 'min:0']`
    - `recurring_billing_subscription_id`: `['nullable', 'uuid']`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `notes`: `['nullable', 'string', 'max:5000']`
    - `equipment_passport_ids`: `['nullable', 'array']`
    - `equipment_passport_ids.*`: `['uuid', Rule::exists('esm_equipment_passports', 'id')->where('tenant_id', $tenantId)]`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\ServiceContractResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `contract_number`: `$this->contract_number`
  - `name`: `$this->name`
  - `customer_id`: `$this->customer_id`
  - `contract_type`: `$this->contract_type`
  - `status`: `$this->status`
  - `start_date`: `$this->start_date->format('Y-m-d')`
  - `end_date`: `$this->end_date?->format('Y-m-d')`
  - `contract_value`: `(string) $this->resource->getAttribute('annual_value')`
  - `currency`: `$this->currency`
  - `is_locked`: `(bool) $this->is_locked`
  - `billing_recurrence`: `$this->billing_recurrence`
  - `sla_response_hours`: `$this->sla_response_hours !== null ? (string) $this->sla_response_hours : null`
  - `included_hours`: `(string) $this->included_hours`
  - `consumed_hours`: `(string) $this->consumed_hours`
  - `remaining_hours`: `$this->remainingHours()`
  - `low_balance_threshold_percent`: `(int) $this->low_balance_threshold_percent`
  - `low_balance`: `$this->isLowBalance()`
  - `report_email`: `$this->report_email`
  - `last_residual_report_at`: `$this->last_residual_report_at?->toIso8601String()`
  - `assets`: `$this->whenLoaded('assets', fn() => EquipmentPassportResource::collection($this->assets))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\ServiceManagement\Http\Resources\EquipmentPassportResource`**:
    - `id`: `$this->id`
    - `serial_number`: `$this->serial_number`
    - `stock_serial_number_id`: `$this->stock_serial_number_id`
    - `product_id`: `$this->product_id`
    - `current_owner_customer_id`: `$this->current_owner_customer_id`
    - `customer`: `$customer !== null ? ['id' => $customer->id, 'name' => ContactNameResolver::nameOf($customer), 'country' => $customer->country] : null`
    - `original_sales_invoice_id`: `$this->original_sales_invoice_id`
    - `customer_type`: `$this->customer_type`
    - `jurisdiction`: `$this->jurisdiction`
    - `delivery_date`: `$this->delivery_date->toDateString()`
    - `warranty_policy_type`: `$this->warranty_policy_type`
    - `warranty_start_date`: `$this->warranty_start_date?->toDateString()`
    - `warranty_expiry_date`: `$this->warranty_expiry_date->toDateString()`
    - `warranty_source`: `$this->warranty_source`
    - `contract_warranty_months`: `$this->contract_warranty_months`
    - `contract_clause_reference`: `$this->contract_clause_reference`
    - `installed_firmware_version`: `$this->installed_firmware_version`
    - `asset_status`: `$this->asset_status`
    - `commissioning_date`: `$this->commissioning_date?->toDateString()`
    - `installation_site`: `$this->installation_site`
    - `warranty_status`: `$this->warrantyStatus()`
    - `extensions`: `WarrantyExtensionResource::collection($this->whenLoaded('extensions', fn() => $this->extensions, collect()))`
    - `components`: `EquipmentComponentResource::collection($this->whenLoaded('components', fn() => $this->components, collect()))`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: Sì (`DB::transaction`)
- **Eager Loading (`with`/`load`)**: `'assets'`
- **Service / Action Calls**: `$this->tenantContext->getTenant()`, `$this->hourBank->topUp()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (bccomp($openingHours, '0', 2) > 0)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/esm/service-contracts/{serviceContract}`

- **Route Name**: `api.v1.esm.service-contracts.show`
- **Action**: `Modules\ServiceManagement\Http\Controllers\ServiceContractController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `serviceContract`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\ServiceContractResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `contract_number`: `$this->contract_number`
  - `name`: `$this->name`
  - `customer_id`: `$this->customer_id`
  - `contract_type`: `$this->contract_type`
  - `status`: `$this->status`
  - `start_date`: `$this->start_date->format('Y-m-d')`
  - `end_date`: `$this->end_date?->format('Y-m-d')`
  - `contract_value`: `(string) $this->resource->getAttribute('annual_value')`
  - `currency`: `$this->currency`
  - `is_locked`: `(bool) $this->is_locked`
  - `billing_recurrence`: `$this->billing_recurrence`
  - `sla_response_hours`: `$this->sla_response_hours !== null ? (string) $this->sla_response_hours : null`
  - `included_hours`: `(string) $this->included_hours`
  - `consumed_hours`: `(string) $this->consumed_hours`
  - `remaining_hours`: `$this->remainingHours()`
  - `low_balance_threshold_percent`: `(int) $this->low_balance_threshold_percent`
  - `low_balance`: `$this->isLowBalance()`
  - `report_email`: `$this->report_email`
  - `last_residual_report_at`: `$this->last_residual_report_at?->toIso8601String()`
  - `assets`: `$this->whenLoaded('assets', fn() => EquipmentPassportResource::collection($this->assets))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\ServiceManagement\Http\Resources\EquipmentPassportResource`**:
    - `id`: `$this->id`
    - `serial_number`: `$this->serial_number`
    - `stock_serial_number_id`: `$this->stock_serial_number_id`
    - `product_id`: `$this->product_id`
    - `current_owner_customer_id`: `$this->current_owner_customer_id`
    - `customer`: `$customer !== null ? ['id' => $customer->id, 'name' => ContactNameResolver::nameOf($customer), 'country' => $customer->country] : null`
    - `original_sales_invoice_id`: `$this->original_sales_invoice_id`
    - `customer_type`: `$this->customer_type`
    - `jurisdiction`: `$this->jurisdiction`
    - `delivery_date`: `$this->delivery_date->toDateString()`
    - `warranty_policy_type`: `$this->warranty_policy_type`
    - `warranty_start_date`: `$this->warranty_start_date?->toDateString()`
    - `warranty_expiry_date`: `$this->warranty_expiry_date->toDateString()`
    - `warranty_source`: `$this->warranty_source`
    - `contract_warranty_months`: `$this->contract_warranty_months`
    - `contract_clause_reference`: `$this->contract_clause_reference`
    - `installed_firmware_version`: `$this->installed_firmware_version`
    - `asset_status`: `$this->asset_status`
    - `commissioning_date`: `$this->commissioning_date?->toDateString()`
    - `installation_site`: `$this->installation_site`
    - `warranty_status`: `$this->warrantyStatus()`
    - `extensions`: `WarrantyExtensionResource::collection($this->whenLoaded('extensions', fn() => $this->extensions, collect()))`
    - `components`: `EquipmentComponentResource::collection($this->whenLoaded('components', fn() => $this->components, collect()))`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/esm/service-contracts/{serviceContract}`

- **Route Name**: `api.v1.esm.service-contracts.update`
- **Action**: `Modules\ServiceManagement\Http\Controllers\MaintenanceContractController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `serviceContract`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\SaveMaintenanceContractRequest`
  - **Regole**:
    - `customer_id`: `[$partial, 'uuid', Rule::exists('contacts', 'id')->where('tenant_id', $tenantId)]`
    - `contract_number`: `[$partial, 'string', 'max:60', Rule::unique('esm_service_contracts', 'contract_number')->where('tenant_id', $tenantId)->whereNull('deleted_at')->ignore($ignoreId)]`
    - `title`: `[$partial, 'string', 'max:180']`
    - `start_date`: `[$partial, 'date']`
    - `end_date`: `['nullable', 'date', 'after_or_equal:start_date']`
    - `status`: `['sometimes', 'string', 'in:draft,active,suspended,expired,cancelled']`
    - `billing_recurrence`: `['sometimes', 'string', 'in:monthly,quarterly,yearly']`
    - `annual_value`: `['sometimes', 'numeric', 'min:0']`
    - `sla_response_hours`: `['nullable', 'numeric', 'min:0', 'max:9999']`
    - `included_hours`: `['sometimes', 'numeric', 'min:0', 'max:99999999']`
    - `low_balance_threshold_percent`: `['sometimes', 'integer', 'between:0,100']`
    - `report_email`: `['nullable', 'email', 'max:255']`
    - `asset_ids`: `['sometimes', 'array']`
    - `asset_ids.*`: `['uuid', 'distinct', Rule::exists('esm_equipment_passports', 'id')->where('tenant_id', $tenantId)]`
    - `coverage_type`: `['nullable', 'in:' . implode(',', CoveragePolicy::types())]`
    - `preventive_frequency_rule`: `['nullable', 'array']`
    - `preventive_frequency_rule.calendar`: `['nullable', 'array']`
    - `preventive_frequency_rule.calendar.every`: `['required_with:preventive_frequency_rule.calendar', 'integer', 'min:1', 'max:120']`
    - `preventive_frequency_rule.calendar.unit`: `['required_with:preventive_frequency_rule.calendar', 'in:day,week,month,year']`
    - `preventive_frequency_rule.meter`: `['nullable', 'array']`
    - `preventive_frequency_rule.meter.operating_hours`: `['nullable', 'numeric', 'gt:0']`
    - `preventive_frequency_rule.meter.cycles`: `['nullable', 'integer', 'gt:0']`
    - `preventive_frequency_rule.meter.lead_percent`: `['nullable', 'numeric', 'between:0,50']`
    - `preventive_frequency_rule.lead_days`: `['nullable', 'integer', 'between:0,365']`
    - `included_visits_per_year`: `['nullable', 'integer', 'min:0']`
    - `callout_fee_amount`: `['nullable', 'numeric', 'min:0']`
    - `hourly_labor_rate`: `['nullable', 'numeric', 'min:0']`
    - `recurring_billing_subscription_id`: `['nullable', 'uuid']`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `notes`: `['nullable', 'string', 'max:5000']`
    - `equipment_passport_ids`: `['nullable', 'array']`
    - `equipment_passport_ids.*`: `['uuid', Rule::exists('esm_equipment_passports', 'id')->where('tenant_id', $tenantId)]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\ServiceContractResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `contract_number`: `$this->contract_number`
  - `name`: `$this->name`
  - `customer_id`: `$this->customer_id`
  - `contract_type`: `$this->contract_type`
  - `status`: `$this->status`
  - `start_date`: `$this->start_date->format('Y-m-d')`
  - `end_date`: `$this->end_date?->format('Y-m-d')`
  - `contract_value`: `(string) $this->resource->getAttribute('annual_value')`
  - `currency`: `$this->currency`
  - `is_locked`: `(bool) $this->is_locked`
  - `billing_recurrence`: `$this->billing_recurrence`
  - `sla_response_hours`: `$this->sla_response_hours !== null ? (string) $this->sla_response_hours : null`
  - `included_hours`: `(string) $this->included_hours`
  - `consumed_hours`: `(string) $this->consumed_hours`
  - `remaining_hours`: `$this->remainingHours()`
  - `low_balance_threshold_percent`: `(int) $this->low_balance_threshold_percent`
  - `low_balance`: `$this->isLowBalance()`
  - `report_email`: `$this->report_email`
  - `last_residual_report_at`: `$this->last_residual_report_at?->toIso8601String()`
  - `assets`: `$this->whenLoaded('assets', fn() => EquipmentPassportResource::collection($this->assets))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\ServiceManagement\Http\Resources\EquipmentPassportResource`**:
    - `id`: `$this->id`
    - `serial_number`: `$this->serial_number`
    - `stock_serial_number_id`: `$this->stock_serial_number_id`
    - `product_id`: `$this->product_id`
    - `current_owner_customer_id`: `$this->current_owner_customer_id`
    - `customer`: `$customer !== null ? ['id' => $customer->id, 'name' => ContactNameResolver::nameOf($customer), 'country' => $customer->country] : null`
    - `original_sales_invoice_id`: `$this->original_sales_invoice_id`
    - `customer_type`: `$this->customer_type`
    - `jurisdiction`: `$this->jurisdiction`
    - `delivery_date`: `$this->delivery_date->toDateString()`
    - `warranty_policy_type`: `$this->warranty_policy_type`
    - `warranty_start_date`: `$this->warranty_start_date?->toDateString()`
    - `warranty_expiry_date`: `$this->warranty_expiry_date->toDateString()`
    - `warranty_source`: `$this->warranty_source`
    - `contract_warranty_months`: `$this->contract_warranty_months`
    - `contract_clause_reference`: `$this->contract_clause_reference`
    - `installed_firmware_version`: `$this->installed_firmware_version`
    - `asset_status`: `$this->asset_status`
    - `commissioning_date`: `$this->commissioning_date?->toDateString()`
    - `installation_site`: `$this->installation_site`
    - `warranty_status`: `$this->warrantyStatus()`
    - `extensions`: `WarrantyExtensionResource::collection($this->whenLoaded('extensions', fn() => $this->extensions, collect()))`
    - `components`: `EquipmentComponentResource::collection($this->whenLoaded('components', fn() => $this->components, collect()))`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: Sì (`DB::transaction`)
- **Service / Action Calls**: `$this->tenantContext->getTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->has('asset_ids'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/esm/service-contracts/{serviceContract}/hours/adjust`

- **Route Name**: `api.v1.esm.service-contracts.adjust`
- **Action**: `Modules\ServiceManagement\Http\Controllers\MaintenanceContractController@adjust`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `serviceContract`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\HourBankEntryRequest`
  - **Regole**:
    - `hours`: `['required', 'numeric', 'regex:/^-?\d{1,8}(\.\d{1,2})?$/']`
    - `description`: `['nullable', 'string', 'max:255']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\ContractHourTransactionResource`
  - `id`: `$this->id`
  - `type`: `$this->type`
  - `hours`: `(string) $this->hours`
  - `balance_after`: `(string) $this->balance_after`
  - `work_order_id`: `$this->work_order_id`
  - `ticket_id`: `$this->ticket_id`
  - `equipment_passport_id`: `$this->equipment_passport_id`
  - `serial_number`: `$this->relationLoaded('asset') ? $this->asset?->serial_number : null`
  - `technician_name`: `$this->technician_name`
  - `reference`: `$this->reference`
  - `description`: `$this->description`
  - `occurred_at`: `$this->occurred_at?->toIso8601String()`
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\ServiceContractResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `contract_number`: `$this->contract_number`
  - `name`: `$this->name`
  - `customer_id`: `$this->customer_id`
  - `contract_type`: `$this->contract_type`
  - `status`: `$this->status`
  - `start_date`: `$this->start_date->format('Y-m-d')`
  - `end_date`: `$this->end_date?->format('Y-m-d')`
  - `contract_value`: `(string) $this->resource->getAttribute('annual_value')`
  - `currency`: `$this->currency`
  - `is_locked`: `(bool) $this->is_locked`
  - `billing_recurrence`: `$this->billing_recurrence`
  - `sla_response_hours`: `$this->sla_response_hours !== null ? (string) $this->sla_response_hours : null`
  - `included_hours`: `(string) $this->included_hours`
  - `consumed_hours`: `(string) $this->consumed_hours`
  - `remaining_hours`: `$this->remainingHours()`
  - `low_balance_threshold_percent`: `(int) $this->low_balance_threshold_percent`
  - `low_balance`: `$this->isLowBalance()`
  - `report_email`: `$this->report_email`
  - `last_residual_report_at`: `$this->last_residual_report_at?->toIso8601String()`
  - `assets`: `$this->whenLoaded('assets', fn() => EquipmentPassportResource::collection($this->assets))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\ServiceManagement\Http\Resources\EquipmentPassportResource`**:
    - `id`: `$this->id`
    - `serial_number`: `$this->serial_number`
    - `stock_serial_number_id`: `$this->stock_serial_number_id`
    - `product_id`: `$this->product_id`
    - `current_owner_customer_id`: `$this->current_owner_customer_id`
    - `customer`: `$customer !== null ? ['id' => $customer->id, 'name' => ContactNameResolver::nameOf($customer), 'country' => $customer->country] : null`
    - `original_sales_invoice_id`: `$this->original_sales_invoice_id`
    - `customer_type`: `$this->customer_type`
    - `jurisdiction`: `$this->jurisdiction`
    - `delivery_date`: `$this->delivery_date->toDateString()`
    - `warranty_policy_type`: `$this->warranty_policy_type`
    - `warranty_start_date`: `$this->warranty_start_date?->toDateString()`
    - `warranty_expiry_date`: `$this->warranty_expiry_date->toDateString()`
    - `warranty_source`: `$this->warranty_source`
    - `contract_warranty_months`: `$this->contract_warranty_months`
    - `contract_clause_reference`: `$this->contract_clause_reference`
    - `installed_firmware_version`: `$this->installed_firmware_version`
    - `asset_status`: `$this->asset_status`
    - `commissioning_date`: `$this->commissioning_date?->toDateString()`
    - `installation_site`: `$this->installation_site`
    - `warranty_status`: `$this->warrantyStatus()`
    - `extensions`: `WarrantyExtensionResource::collection($this->whenLoaded('extensions', fn() => $this->extensions, collect()))`
    - `components`: `EquipmentComponentResource::collection($this->whenLoaded('components', fn() => $this->components, collect()))`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->hourBank->adjust()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/esm/service-contracts/{serviceContract}/hours/top-up`

- **Route Name**: `api.v1.esm.service-contracts.top-up`
- **Action**: `Modules\ServiceManagement\Http\Controllers\MaintenanceContractController@topUp`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `serviceContract`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\HourBankEntryRequest`
  - **Regole**:
    - `hours`: `['required', 'numeric', 'regex:/^-?\d{1,8}(\.\d{1,2})?$/']`
    - `description`: `['nullable', 'string', 'max:255']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\ContractHourTransactionResource`
  - `id`: `$this->id`
  - `type`: `$this->type`
  - `hours`: `(string) $this->hours`
  - `balance_after`: `(string) $this->balance_after`
  - `work_order_id`: `$this->work_order_id`
  - `ticket_id`: `$this->ticket_id`
  - `equipment_passport_id`: `$this->equipment_passport_id`
  - `serial_number`: `$this->relationLoaded('asset') ? $this->asset?->serial_number : null`
  - `technician_name`: `$this->technician_name`
  - `reference`: `$this->reference`
  - `description`: `$this->description`
  - `occurred_at`: `$this->occurred_at?->toIso8601String()`
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\ServiceContractResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `contract_number`: `$this->contract_number`
  - `name`: `$this->name`
  - `customer_id`: `$this->customer_id`
  - `contract_type`: `$this->contract_type`
  - `status`: `$this->status`
  - `start_date`: `$this->start_date->format('Y-m-d')`
  - `end_date`: `$this->end_date?->format('Y-m-d')`
  - `contract_value`: `(string) $this->resource->getAttribute('annual_value')`
  - `currency`: `$this->currency`
  - `is_locked`: `(bool) $this->is_locked`
  - `billing_recurrence`: `$this->billing_recurrence`
  - `sla_response_hours`: `$this->sla_response_hours !== null ? (string) $this->sla_response_hours : null`
  - `included_hours`: `(string) $this->included_hours`
  - `consumed_hours`: `(string) $this->consumed_hours`
  - `remaining_hours`: `$this->remainingHours()`
  - `low_balance_threshold_percent`: `(int) $this->low_balance_threshold_percent`
  - `low_balance`: `$this->isLowBalance()`
  - `report_email`: `$this->report_email`
  - `last_residual_report_at`: `$this->last_residual_report_at?->toIso8601String()`
  - `assets`: `$this->whenLoaded('assets', fn() => EquipmentPassportResource::collection($this->assets))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\ServiceManagement\Http\Resources\EquipmentPassportResource`**:
    - `id`: `$this->id`
    - `serial_number`: `$this->serial_number`
    - `stock_serial_number_id`: `$this->stock_serial_number_id`
    - `product_id`: `$this->product_id`
    - `current_owner_customer_id`: `$this->current_owner_customer_id`
    - `customer`: `$customer !== null ? ['id' => $customer->id, 'name' => ContactNameResolver::nameOf($customer), 'country' => $customer->country] : null`
    - `original_sales_invoice_id`: `$this->original_sales_invoice_id`
    - `customer_type`: `$this->customer_type`
    - `jurisdiction`: `$this->jurisdiction`
    - `delivery_date`: `$this->delivery_date->toDateString()`
    - `warranty_policy_type`: `$this->warranty_policy_type`
    - `warranty_start_date`: `$this->warranty_start_date?->toDateString()`
    - `warranty_expiry_date`: `$this->warranty_expiry_date->toDateString()`
    - `warranty_source`: `$this->warranty_source`
    - `contract_warranty_months`: `$this->contract_warranty_months`
    - `contract_clause_reference`: `$this->contract_clause_reference`
    - `installed_firmware_version`: `$this->installed_firmware_version`
    - `asset_status`: `$this->asset_status`
    - `commissioning_date`: `$this->commissioning_date?->toDateString()`
    - `installation_site`: `$this->installation_site`
    - `warranty_status`: `$this->warrantyStatus()`
    - `extensions`: `WarrantyExtensionResource::collection($this->whenLoaded('extensions', fn() => $this->extensions, collect()))`
    - `components`: `EquipmentComponentResource::collection($this->whenLoaded('components', fn() => $this->components, collect()))`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->hourBank->topUp()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/esm/service-contracts/{serviceContract}/ledger`

- **Route Name**: `api.v1.esm.service-contracts.ledger`
- **Action**: `Modules\ServiceManagement\Http\Controllers\MaintenanceContractController@ledger`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `serviceContract`
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\ContractHourTransactionResource`
  - `id`: `$this->id`
  - `type`: `$this->type`
  - `hours`: `(string) $this->hours`
  - `balance_after`: `(string) $this->balance_after`
  - `work_order_id`: `$this->work_order_id`
  - `ticket_id`: `$this->ticket_id`
  - `equipment_passport_id`: `$this->equipment_passport_id`
  - `serial_number`: `$this->relationLoaded('asset') ? $this->asset?->serial_number : null`
  - `technician_name`: `$this->technician_name`
  - `reference`: `$this->reference`
  - `description`: `$this->description`
  - `occurred_at`: `$this->occurred_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'asset'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/esm/service-contracts/{serviceContract}/residual-report`

- **Route Name**: `api.v1.esm.service-contracts.residual-report`
- **Action**: `Modules\ServiceManagement\Http\Controllers\MaintenanceContractController@sendReport`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `serviceContract`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['message' => 'Residual hours report queued'], 202)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eventi / Job**: `SendResidualHoursReportJob`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/esm/tickets`

- **Route Name**: `api.v1.esm.tickets.index`
- **Action**: `Modules\ServiceManagement\Http\Controllers\TicketController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\ListTicketsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `status`: `['sometimes', 'string', 'max:200']`
    - `priority`: `['sometimes', 'string', 'max:100']`
    - `source`: `['sometimes', 'string', 'max:100']`
    - `team_id`: `['sometimes', 'uuid']`
    - `agent_id`: `['sometimes', 'uuid']`
    - `unassigned`: `['sometimes', 'boolean']`
    - `tag`: `['sometimes', 'string', 'max:200']`
    - `sla_state`: `['sometimes', 'string', 'in:ok,warning,breached,paused']`
    - `customer_id`: `['sometimes', 'uuid']`
    - `q`: `['sometimes', 'string', 'max:200']`
    - `include_merged`: `['sometimes', 'boolean']`
    - `view_id`: `['sometimes', 'uuid', $this->tenantOwns('esm_saved_views')]`
    - `per_page`: `['sometimes', 'integer', 'min:1', 'max:100']`
    - `page`: `['sometimes', 'integer', 'min:1']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\TicketResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `ticket_number`: `$this->ticket_number`
  - `type`: `$this->type`
  - `subject`: `$this->subject`
  - `title`: `$this->subject`
  - `description`: `$this->description`
  - `customer_id`: `$this->customer_id`
  - `contact_id`: `$this->contact_id`
  - `contact_email`: `$metadata['contact_email'] ?? null`
  - `contact_phone`: `$metadata['contact_phone'] ?? null`
  - `priority`: `$this->priority`
  - `status`: `$this->status`
  - `source`: `$this->source`
  - `channel`: `$this->source`
  - `category_id`: `$this->category_id`
  - `service_category_id`: `$this->category_id`
  - `service_contract_id`: `$this->service_contract_id`
  - `sla_policy_id`: `$metadata['sla_policy_id'] ?? null`
  - `assigned_technician_id`: `$this->assigned_technician_id`
  - `assigned_to_id`: `$this->assigned_technician_id`
  - `assigned_team_id`: `$this->assigned_team_id`
  - `service_team_id`: `$this->assigned_team_id`
  - `requester_user_id`: `$this->requester_user_id`
  - `asset_id`: `$this->asset_id`
  - `response_due_at`: `$this->response_due_at?->toIso8601String()`
  - `resolution_due_at`: `$this->resolution_due_at?->toIso8601String()`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `is_sla_breached`: `(bool) $this->is_sla_breached`
  - `is_escalated`: `(bool) $this->is_escalated`
  - `escalation_level`: `(int) $this->escalation_level`
  - `is_locked`: `(bool) $this->is_locked`
  - `impact`: `$this->impact`
  - `urgency`: `$this->urgency`
  - `tags`: `$this->tags ?? []`
  - `first_responded_at`: `$this->first_responded_at?->toIso8601String()`
  - `merged_into_ticket_id`: `$this->merged_into_ticket_id`
  - `split_from_ticket_id`: `$this->split_from_ticket_id`
  - `reopened_count`: `(int) $this->reopened_count`
  - `status_changed_at`: `$this->status_changed_at?->toIso8601String()`
  - `sla_paused_at`: `$this->sla_paused_at?->toIso8601String()`
  - `sla_state`: `app(TicketSlaClock::class)->state($this->resource)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled('view_id'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/esm/tickets`

- **Route Name**: `api.v1.esm.tickets.store`
- **Action**: `Modules\ServiceManagement\Http\Controllers\TicketController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\StoreTicketRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `title`: `['required', 'string', 'max:200']`
    - `description`: `['nullable', 'string']`
    - `customer_id`: `['nullable', 'uuid', $this->ofTenant('contacts')]`
    - `contact_email`: `['nullable', 'email', 'max:180']`
    - `contact_phone`: `['nullable', 'string', 'max:50']`
    - `priority`: `['nullable', 'string', 'in:low,medium,high,critical']`
    - `channel`: `['nullable', 'string', 'in:portal,email,phone,chat,api,field']`
    - `service_category_id`: `['nullable', 'uuid', $this->ofTenant('esm_service_categories')]`
    - `service_contract_id`: `['nullable', 'uuid', $this->ofTenant('esm_service_contracts')]`
    - `sla_policy_id`: `['nullable', 'uuid', $this->ofTenant('esm_sla_policies')]`
    - `assigned_to_id`: `['nullable', 'uuid', $this->ofTenant('esm_service_technicians')]`
    - `service_team_id`: `['nullable', 'uuid', $this->ofTenant('esm_service_teams')]`
    - `requester_user_id`: `['nullable', 'uuid', $this->tenantMember()]`
    - `asset_id`: `['nullable', 'uuid', $this->tenantOwns('eam_fixed_assets')]`
    - `impact`: `['nullable', 'string', 'in:low,medium,high']`
    - `urgency`: `['nullable', 'string', 'in:low,medium,high']`
    - `tags`: `['nullable', 'array', 'max:30']`
    - `tags.*`: `['string', 'max:50']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\TicketResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `ticket_number`: `$this->ticket_number`
  - `type`: `$this->type`
  - `subject`: `$this->subject`
  - `title`: `$this->subject`
  - `description`: `$this->description`
  - `customer_id`: `$this->customer_id`
  - `contact_id`: `$this->contact_id`
  - `contact_email`: `$metadata['contact_email'] ?? null`
  - `contact_phone`: `$metadata['contact_phone'] ?? null`
  - `priority`: `$this->priority`
  - `status`: `$this->status`
  - `source`: `$this->source`
  - `channel`: `$this->source`
  - `category_id`: `$this->category_id`
  - `service_category_id`: `$this->category_id`
  - `service_contract_id`: `$this->service_contract_id`
  - `sla_policy_id`: `$metadata['sla_policy_id'] ?? null`
  - `assigned_technician_id`: `$this->assigned_technician_id`
  - `assigned_to_id`: `$this->assigned_technician_id`
  - `assigned_team_id`: `$this->assigned_team_id`
  - `service_team_id`: `$this->assigned_team_id`
  - `requester_user_id`: `$this->requester_user_id`
  - `asset_id`: `$this->asset_id`
  - `response_due_at`: `$this->response_due_at?->toIso8601String()`
  - `resolution_due_at`: `$this->resolution_due_at?->toIso8601String()`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `is_sla_breached`: `(bool) $this->is_sla_breached`
  - `is_escalated`: `(bool) $this->is_escalated`
  - `escalation_level`: `(int) $this->escalation_level`
  - `is_locked`: `(bool) $this->is_locked`
  - `impact`: `$this->impact`
  - `urgency`: `$this->urgency`
  - `tags`: `$this->tags ?? []`
  - `first_responded_at`: `$this->first_responded_at?->toIso8601String()`
  - `merged_into_ticket_id`: `$this->merged_into_ticket_id`
  - `split_from_ticket_id`: `$this->split_from_ticket_id`
  - `reopened_count`: `(int) $this->reopened_count`
  - `status_changed_at`: `$this->status_changed_at?->toIso8601String()`
  - `sla_paused_at`: `$this->sla_paused_at?->toIso8601String()`
  - `sla_state`: `app(TicketSlaClock::class)->state($this->resource)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`, `$this->priorityMatrix->priorityFor()`, `$this->helpdeskTickets->normalizeTags()`, `$this->ticketService->createTicket()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/esm/tickets/bulk`

- **Route Name**: `api.v1.esm.tickets.bulk`
- **Action**: `Modules\ServiceManagement\Http\Controllers\HelpdeskTicketController@bulk`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\BulkTicketActionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `ticket_ids`: `['required', 'array', 'min:1', 'max:100']`
    - `ticket_ids.*`: `['uuid', 'distinct', $this->tenantOwns('esm_tickets')]`
    - `action`: `['required', 'string', Rule::in(HelpdeskBulkService::Actions)]`
    - `status`: `['required_if:action,status', 'nullable', 'string', Rule::in(TicketStatus::settableValues())]`
    - `priority`: `['required_if:action,priority', 'nullable', 'string', 'in:low,medium,high,critical']`
    - `assigned_team_id`: `['sometimes', 'nullable', 'uuid', $this->tenantOwns('esm_service_teams')]`
    - `assigned_technician_id`: `['sometimes', 'nullable', 'uuid', $this->tenantOwns('esm_service_technicians')]`
    - `tags`: `['required_if:action,add_tags,remove_tags', 'array', 'max:20']`
    - `tags.*`: `['string', 'max:50']`
    - `macro_id`: `['required_if:action,macro', 'nullable', 'uuid', $this->tenantOwns('esm_macros')]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $results, 'meta' => ['succeeded' => $succeeded, 'failed' => count($results) - $succeeded]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/esm/tickets/{ticket}`

- **Route Name**: `api.v1.esm.tickets.show`
- **Action**: `Modules\ServiceManagement\Http\Controllers\TicketController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `ticket`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\TicketResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `ticket_number`: `$this->ticket_number`
  - `type`: `$this->type`
  - `subject`: `$this->subject`
  - `title`: `$this->subject`
  - `description`: `$this->description`
  - `customer_id`: `$this->customer_id`
  - `contact_id`: `$this->contact_id`
  - `contact_email`: `$metadata['contact_email'] ?? null`
  - `contact_phone`: `$metadata['contact_phone'] ?? null`
  - `priority`: `$this->priority`
  - `status`: `$this->status`
  - `source`: `$this->source`
  - `channel`: `$this->source`
  - `category_id`: `$this->category_id`
  - `service_category_id`: `$this->category_id`
  - `service_contract_id`: `$this->service_contract_id`
  - `sla_policy_id`: `$metadata['sla_policy_id'] ?? null`
  - `assigned_technician_id`: `$this->assigned_technician_id`
  - `assigned_to_id`: `$this->assigned_technician_id`
  - `assigned_team_id`: `$this->assigned_team_id`
  - `service_team_id`: `$this->assigned_team_id`
  - `requester_user_id`: `$this->requester_user_id`
  - `asset_id`: `$this->asset_id`
  - `response_due_at`: `$this->response_due_at?->toIso8601String()`
  - `resolution_due_at`: `$this->resolution_due_at?->toIso8601String()`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `is_sla_breached`: `(bool) $this->is_sla_breached`
  - `is_escalated`: `(bool) $this->is_escalated`
  - `escalation_level`: `(int) $this->escalation_level`
  - `is_locked`: `(bool) $this->is_locked`
  - `impact`: `$this->impact`
  - `urgency`: `$this->urgency`
  - `tags`: `$this->tags ?? []`
  - `first_responded_at`: `$this->first_responded_at?->toIso8601String()`
  - `merged_into_ticket_id`: `$this->merged_into_ticket_id`
  - `split_from_ticket_id`: `$this->split_from_ticket_id`
  - `reopened_count`: `(int) $this->reopened_count`
  - `status_changed_at`: `$this->status_changed_at?->toIso8601String()`
  - `sla_paused_at`: `$this->sla_paused_at?->toIso8601String()`
  - `sla_state`: `app(TicketSlaClock::class)->state($this->resource)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PATCH /api/v1/esm/tickets/{ticket}`

- **Route Name**: `api.v1.esm.tickets.update`
- **Action**: `Modules\ServiceManagement\Http\Controllers\HelpdeskTicketController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `ticket`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\UpdateHelpdeskTicketRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `subject`: `['sometimes', 'string', 'max:200']`
    - `description`: `['sometimes', 'string', 'max:20000']`
    - `type`: `['sometimes', 'string', 'in:incident,request,problem,change,inquiry']`
    - `impact`: `['sometimes', 'nullable', 'string', $levels]`
    - `urgency`: `['sometimes', 'nullable', 'string', $levels]`
    - `priority`: `['sometimes', 'string', 'in:low,medium,high,critical']`
    - `category_id`: `['sometimes', 'nullable', 'uuid', $this->tenantExists('esm_service_categories')]`
    - `customer_id`: `['sometimes', 'nullable', 'uuid', $this->tenantOwns('contacts')]`
    - `service_contract_id`: `['sometimes', 'nullable', 'uuid', $this->tenantOwns('esm_service_contracts')]`
    - `asset_id`: `['sometimes', 'nullable', 'uuid', $this->tenantOwns('eam_fixed_assets')]`
    - `tags`: `['sometimes', 'array', 'max:30']`
    - `tags.*`: `['string', 'max:50']`
    - `contact_email`: `['sometimes', 'nullable', 'email', 'max:180']`
    - `contact_phone`: `['sometimes', 'nullable', 'string', 'max:50']`
    - `contact_name`: `['sometimes', 'nullable', 'string', 'max:180']`
    - `assigned_team_id`: `['sometimes', 'nullable', 'uuid', $this->tenantOwns('esm_service_teams')]`
    - `assigned_technician_id`: `['sometimes', 'nullable', 'uuid', $this->tenantOwns('esm_service_technicians')]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\TicketResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `ticket_number`: `$this->ticket_number`
  - `type`: `$this->type`
  - `subject`: `$this->subject`
  - `title`: `$this->subject`
  - `description`: `$this->description`
  - `customer_id`: `$this->customer_id`
  - `contact_id`: `$this->contact_id`
  - `contact_email`: `$metadata['contact_email'] ?? null`
  - `contact_phone`: `$metadata['contact_phone'] ?? null`
  - `priority`: `$this->priority`
  - `status`: `$this->status`
  - `source`: `$this->source`
  - `channel`: `$this->source`
  - `category_id`: `$this->category_id`
  - `service_category_id`: `$this->category_id`
  - `service_contract_id`: `$this->service_contract_id`
  - `sla_policy_id`: `$metadata['sla_policy_id'] ?? null`
  - `assigned_technician_id`: `$this->assigned_technician_id`
  - `assigned_to_id`: `$this->assigned_technician_id`
  - `assigned_team_id`: `$this->assigned_team_id`
  - `service_team_id`: `$this->assigned_team_id`
  - `requester_user_id`: `$this->requester_user_id`
  - `asset_id`: `$this->asset_id`
  - `response_due_at`: `$this->response_due_at?->toIso8601String()`
  - `resolution_due_at`: `$this->resolution_due_at?->toIso8601String()`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `is_sla_breached`: `(bool) $this->is_sla_breached`
  - `is_escalated`: `(bool) $this->is_escalated`
  - `escalation_level`: `(int) $this->escalation_level`
  - `is_locked`: `(bool) $this->is_locked`
  - `impact`: `$this->impact`
  - `urgency`: `$this->urgency`
  - `tags`: `$this->tags ?? []`
  - `first_responded_at`: `$this->first_responded_at?->toIso8601String()`
  - `merged_into_ticket_id`: `$this->merged_into_ticket_id`
  - `split_from_ticket_id`: `$this->split_from_ticket_id`
  - `reopened_count`: `(int) $this->reopened_count`
  - `status_changed_at`: `$this->status_changed_at?->toIso8601String()`
  - `sla_paused_at`: `$this->sla_paused_at?->toIso8601String()`
  - `sla_state`: `app(TicketSlaClock::class)->state($this->resource)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $ticket`
- **Service / Action Calls**: `$this->tickets->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/esm/tickets/{ticket}/activities`

- **Route Name**: `api.v1.esm.tickets.activities`
- **Action**: `Modules\ServiceManagement\Http\Controllers\HelpdeskTicketController@activities`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `ticket`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\HelpdeskTicketActivityResource`
  - `id`: `$this->id`
  - `ticket_id`: `$this->ticket_id`
  - `type`: `$this->type`
  - `from_value`: `$this->from_value`
  - `to_value`: `$this->to_value`
  - `payload`: `$this->payload ?? (object) []`
  - `actor_user_id`: `$this->actor_user_id`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $ticket`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/esm/tickets/{ticket}/assign`

- **Route Name**: `api.v1.esm.tickets.assign`
- **Action**: `Modules\ServiceManagement\Http\Controllers\TicketController@assign`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `ticket`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\AssignTicketRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `assigned_to_id`: `['required', 'uuid', $this->tenantOwns('esm_service_technicians')]`
    - `service_team_id`: `['nullable', 'uuid', $this->tenantOwns('esm_service_teams')]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\TicketResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `ticket_number`: `$this->ticket_number`
  - `type`: `$this->type`
  - `subject`: `$this->subject`
  - `title`: `$this->subject`
  - `description`: `$this->description`
  - `customer_id`: `$this->customer_id`
  - `contact_id`: `$this->contact_id`
  - `contact_email`: `$metadata['contact_email'] ?? null`
  - `contact_phone`: `$metadata['contact_phone'] ?? null`
  - `priority`: `$this->priority`
  - `status`: `$this->status`
  - `source`: `$this->source`
  - `channel`: `$this->source`
  - `category_id`: `$this->category_id`
  - `service_category_id`: `$this->category_id`
  - `service_contract_id`: `$this->service_contract_id`
  - `sla_policy_id`: `$metadata['sla_policy_id'] ?? null`
  - `assigned_technician_id`: `$this->assigned_technician_id`
  - `assigned_to_id`: `$this->assigned_technician_id`
  - `assigned_team_id`: `$this->assigned_team_id`
  - `service_team_id`: `$this->assigned_team_id`
  - `requester_user_id`: `$this->requester_user_id`
  - `asset_id`: `$this->asset_id`
  - `response_due_at`: `$this->response_due_at?->toIso8601String()`
  - `resolution_due_at`: `$this->resolution_due_at?->toIso8601String()`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `is_sla_breached`: `(bool) $this->is_sla_breached`
  - `is_escalated`: `(bool) $this->is_escalated`
  - `escalation_level`: `(int) $this->escalation_level`
  - `is_locked`: `(bool) $this->is_locked`
  - `impact`: `$this->impact`
  - `urgency`: `$this->urgency`
  - `tags`: `$this->tags ?? []`
  - `first_responded_at`: `$this->first_responded_at?->toIso8601String()`
  - `merged_into_ticket_id`: `$this->merged_into_ticket_id`
  - `split_from_ticket_id`: `$this->split_from_ticket_id`
  - `reopened_count`: `(int) $this->reopened_count`
  - `status_changed_at`: `$this->status_changed_at?->toIso8601String()`
  - `sla_paused_at`: `$this->sla_paused_at?->toIso8601String()`
  - `sla_state`: `app(TicketSlaClock::class)->state($this->resource)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->ticketService->assignTicket()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/esm/tickets/{ticket}/attachments/{attachment}`

- **Route Name**: `api.v1.esm.tickets.attachments.show`
- **Action**: `Modules\ServiceManagement\Http\Controllers\TicketConversationController@downloadAttachment`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `ticket`, `attachment`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $ticket`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/esm/tickets/{ticket}/auto-assign`

- **Route Name**: `api.v1.esm.tickets.auto-assign`
- **Action**: `Modules\ServiceManagement\Http\Controllers\HelpdeskTicketController@autoAssign`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `ticket`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\AutoAssignTicketRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `team_id`: `['nullable', 'uuid', $this->tenantOwns('esm_service_teams')]`
    - `strategy`: `['required', 'string', Rule::in([TicketAssignmentService::RoundRobin, TicketAssignmentService::LeastLoaded])]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\TicketResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `ticket_number`: `$this->ticket_number`
  - `type`: `$this->type`
  - `subject`: `$this->subject`
  - `title`: `$this->subject`
  - `description`: `$this->description`
  - `customer_id`: `$this->customer_id`
  - `contact_id`: `$this->contact_id`
  - `contact_email`: `$metadata['contact_email'] ?? null`
  - `contact_phone`: `$metadata['contact_phone'] ?? null`
  - `priority`: `$this->priority`
  - `status`: `$this->status`
  - `source`: `$this->source`
  - `channel`: `$this->source`
  - `category_id`: `$this->category_id`
  - `service_category_id`: `$this->category_id`
  - `service_contract_id`: `$this->service_contract_id`
  - `sla_policy_id`: `$metadata['sla_policy_id'] ?? null`
  - `assigned_technician_id`: `$this->assigned_technician_id`
  - `assigned_to_id`: `$this->assigned_technician_id`
  - `assigned_team_id`: `$this->assigned_team_id`
  - `service_team_id`: `$this->assigned_team_id`
  - `requester_user_id`: `$this->requester_user_id`
  - `asset_id`: `$this->asset_id`
  - `response_due_at`: `$this->response_due_at?->toIso8601String()`
  - `resolution_due_at`: `$this->resolution_due_at?->toIso8601String()`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `is_sla_breached`: `(bool) $this->is_sla_breached`
  - `is_escalated`: `(bool) $this->is_escalated`
  - `escalation_level`: `(int) $this->escalation_level`
  - `is_locked`: `(bool) $this->is_locked`
  - `impact`: `$this->impact`
  - `urgency`: `$this->urgency`
  - `tags`: `$this->tags ?? []`
  - `first_responded_at`: `$this->first_responded_at?->toIso8601String()`
  - `merged_into_ticket_id`: `$this->merged_into_ticket_id`
  - `split_from_ticket_id`: `$this->split_from_ticket_id`
  - `reopened_count`: `(int) $this->reopened_count`
  - `status_changed_at`: `$this->status_changed_at?->toIso8601String()`
  - `sla_paused_at`: `$this->sla_paused_at?->toIso8601String()`
  - `sla_state`: `app(TicketSlaClock::class)->state($this->resource)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'assign', $ticket`
- **Service / Action Calls**: `$this->tickets->autoAssign()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/esm/tickets/{ticket}/canned-responses/{id}/render`

- **Route Name**: `api.v1.esm.tickets.canned-responses.render`
- **Action**: `Modules\ServiceManagement\Http\Controllers\AgentToolsController@renderCannedResponse`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `ticket`, `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => ['body' => $renderer->render($response->body, $ticket, $request->user())]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $ticket`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/esm/tickets/{ticket}/close`

- **Route Name**: `api.v1.esm.tickets.close`
- **Action**: `Modules\ServiceManagement\Http\Controllers\TicketController@close`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `ticket`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\TicketResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `ticket_number`: `$this->ticket_number`
  - `type`: `$this->type`
  - `subject`: `$this->subject`
  - `title`: `$this->subject`
  - `description`: `$this->description`
  - `customer_id`: `$this->customer_id`
  - `contact_id`: `$this->contact_id`
  - `contact_email`: `$metadata['contact_email'] ?? null`
  - `contact_phone`: `$metadata['contact_phone'] ?? null`
  - `priority`: `$this->priority`
  - `status`: `$this->status`
  - `source`: `$this->source`
  - `channel`: `$this->source`
  - `category_id`: `$this->category_id`
  - `service_category_id`: `$this->category_id`
  - `service_contract_id`: `$this->service_contract_id`
  - `sla_policy_id`: `$metadata['sla_policy_id'] ?? null`
  - `assigned_technician_id`: `$this->assigned_technician_id`
  - `assigned_to_id`: `$this->assigned_technician_id`
  - `assigned_team_id`: `$this->assigned_team_id`
  - `service_team_id`: `$this->assigned_team_id`
  - `requester_user_id`: `$this->requester_user_id`
  - `asset_id`: `$this->asset_id`
  - `response_due_at`: `$this->response_due_at?->toIso8601String()`
  - `resolution_due_at`: `$this->resolution_due_at?->toIso8601String()`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `is_sla_breached`: `(bool) $this->is_sla_breached`
  - `is_escalated`: `(bool) $this->is_escalated`
  - `escalation_level`: `(int) $this->escalation_level`
  - `is_locked`: `(bool) $this->is_locked`
  - `impact`: `$this->impact`
  - `urgency`: `$this->urgency`
  - `tags`: `$this->tags ?? []`
  - `first_responded_at`: `$this->first_responded_at?->toIso8601String()`
  - `merged_into_ticket_id`: `$this->merged_into_ticket_id`
  - `split_from_ticket_id`: `$this->split_from_ticket_id`
  - `reopened_count`: `(int) $this->reopened_count`
  - `status_changed_at`: `$this->status_changed_at?->toIso8601String()`
  - `sla_paused_at`: `$this->sla_paused_at?->toIso8601String()`
  - `sla_state`: `app(TicketSlaClock::class)->state($this->resource)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->ticketService->closeTicket()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/esm/tickets/{ticket}/customer-context`

- **Route Name**: `api.v1.esm.tickets.customer-context`
- **Action**: `Modules\ServiceManagement\Http\Controllers\HelpdeskSlaController@customerContext`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `ticket`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $insights->customerContext($ticket)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $ticket`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/esm/tickets/{ticket}/escalate-to-field-service`

- **Route Name**: `api.v1.esm.tickets.escalate-to-field-service`
- **Action**: `Modules\ServiceManagement\Http\Controllers\CustomerLifecycleController@escalateToFieldService`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `ticket`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\EscalateTicketToFieldServiceRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `diagnostic_notes`: `['nullable', 'string', 'max:5000']`
    - `scheduled_start`: `['nullable', 'date']`
    - `technician_id`: `['nullable', 'uuid', $this->tenantOwns('esm_service_technicians')]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\WorkOrderResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `work_order_number`: `$this->work_order_number`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `work_type`: `$this->work_type`
  - `priority`: `$this->priority`
  - `status`: `$this->status`
  - `customer_id`: `$this->customer_id`
  - `service_contract_id`: `$this->service_contract_id`
  - `asset_id`: `$this->asset_id`
  - `ticket_id`: `$this->ticket_id`
  - `project_id`: `$this->project_id`
  - `service_team_id`: `$this->service_team_id`
  - `lead_technician_id`: `$this->lead_technician_id`
  - `scheduled_start`: `$this->scheduled_start?->toIso8601String()`
  - `scheduled_end`: `$this->scheduled_end?->toIso8601String()`
  - `actual_start`: `$this->actual_start?->toIso8601String()`
  - `actual_end`: `$this->actual_end?->toIso8601String()`
  - `location_address`: `$this->location_address`
  - `billing_type`: `$this->billing_type`
  - `total_labor_hours`: `number_format((float) $this->total_labor_hours, 2, '.', '')`
  - `labor_cost`: `(string) $this->resource->getAttribute('labor_cost')`
  - `material_cost`: `(string) $this->resource->getAttribute('material_cost')`
  - `total_cost`: `(string) $this->total_cost`
  - `total_billed_amount`: `(string) $this->resource->getAttribute('total_billable_amount')`
  - `currency`: `$this->resource->getAttribute('currency')`
  - `is_invoiced`: `(bool) $this->resource->getAttribute('is_invoiced')`
  - `invoice_id`: `$this->resource->getAttribute('invoice_id')`
  - `is_invoice_ready`: `(bool) $this->is_invoice_ready`
  - `is_locked`: `(bool) $this->is_locked`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\TicketResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `ticket_number`: `$this->ticket_number`
  - `type`: `$this->type`
  - `subject`: `$this->subject`
  - `title`: `$this->subject`
  - `description`: `$this->description`
  - `customer_id`: `$this->customer_id`
  - `contact_id`: `$this->contact_id`
  - `contact_email`: `$metadata['contact_email'] ?? null`
  - `contact_phone`: `$metadata['contact_phone'] ?? null`
  - `priority`: `$this->priority`
  - `status`: `$this->status`
  - `source`: `$this->source`
  - `channel`: `$this->source`
  - `category_id`: `$this->category_id`
  - `service_category_id`: `$this->category_id`
  - `service_contract_id`: `$this->service_contract_id`
  - `sla_policy_id`: `$metadata['sla_policy_id'] ?? null`
  - `assigned_technician_id`: `$this->assigned_technician_id`
  - `assigned_to_id`: `$this->assigned_technician_id`
  - `assigned_team_id`: `$this->assigned_team_id`
  - `service_team_id`: `$this->assigned_team_id`
  - `requester_user_id`: `$this->requester_user_id`
  - `asset_id`: `$this->asset_id`
  - `response_due_at`: `$this->response_due_at?->toIso8601String()`
  - `resolution_due_at`: `$this->resolution_due_at?->toIso8601String()`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `is_sla_breached`: `(bool) $this->is_sla_breached`
  - `is_escalated`: `(bool) $this->is_escalated`
  - `escalation_level`: `(int) $this->escalation_level`
  - `is_locked`: `(bool) $this->is_locked`
  - `impact`: `$this->impact`
  - `urgency`: `$this->urgency`
  - `tags`: `$this->tags ?? []`
  - `first_responded_at`: `$this->first_responded_at?->toIso8601String()`
  - `merged_into_ticket_id`: `$this->merged_into_ticket_id`
  - `split_from_ticket_id`: `$this->split_from_ticket_id`
  - `reopened_count`: `(int) $this->reopened_count`
  - `status_changed_at`: `$this->status_changed_at?->toIso8601String()`
  - `sla_paused_at`: `$this->sla_paused_at?->toIso8601String()`
  - `sla_state`: `app(TicketSlaClock::class)->state($this->resource)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->escalation->escalate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/esm/tickets/{ticket}/escalate/field-service`

- **Route Name**: `api.v1.esm.tickets.escalate.field-service`
- **Action**: `Modules\ServiceManagement\Http\Controllers\HelpdeskSlaController@toFieldService`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `ticket`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\HandoffToFieldServiceRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `work_type`: `['sometimes', 'string', 'in:corrective,preventive,inspection,installation,emergency,commissioning']`
    - `scheduled_start`: `['sometimes', 'nullable', 'date']`
    - `scheduled_end`: `['sometimes', 'nullable', 'date', 'after_or_equal:scheduled_start']`
    - `location_address`: `['sometimes', 'nullable', 'string', 'max:500']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\WorkOrderResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `work_order_number`: `$this->work_order_number`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `work_type`: `$this->work_type`
  - `priority`: `$this->priority`
  - `status`: `$this->status`
  - `customer_id`: `$this->customer_id`
  - `service_contract_id`: `$this->service_contract_id`
  - `asset_id`: `$this->asset_id`
  - `ticket_id`: `$this->ticket_id`
  - `project_id`: `$this->project_id`
  - `service_team_id`: `$this->service_team_id`
  - `lead_technician_id`: `$this->lead_technician_id`
  - `scheduled_start`: `$this->scheduled_start?->toIso8601String()`
  - `scheduled_end`: `$this->scheduled_end?->toIso8601String()`
  - `actual_start`: `$this->actual_start?->toIso8601String()`
  - `actual_end`: `$this->actual_end?->toIso8601String()`
  - `location_address`: `$this->location_address`
  - `billing_type`: `$this->billing_type`
  - `total_labor_hours`: `number_format((float) $this->total_labor_hours, 2, '.', '')`
  - `labor_cost`: `(string) $this->resource->getAttribute('labor_cost')`
  - `material_cost`: `(string) $this->resource->getAttribute('material_cost')`
  - `total_cost`: `(string) $this->total_cost`
  - `total_billed_amount`: `(string) $this->resource->getAttribute('total_billable_amount')`
  - `currency`: `$this->resource->getAttribute('currency')`
  - `is_invoiced`: `(bool) $this->resource->getAttribute('is_invoiced')`
  - `invoice_id`: `$this->resource->getAttribute('invoice_id')`
  - `is_invoice_ready`: `(bool) $this->is_invoice_ready`
  - `is_locked`: `(bool) $this->is_locked`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'escalate', $ticket`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/esm/tickets/{ticket}/escalate/rma`

- **Route Name**: `api.v1.esm.tickets.escalate.rma`
- **Action**: `Modules\ServiceManagement\Http\Controllers\HelpdeskSlaController@toRma`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `ticket`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\HandoffToRmaRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `serial_number`: `['sometimes', 'nullable', 'string', 'max:120']`
    - `equipment_passport_id`: `['sometimes', 'nullable', 'uuid', $this->tenantOwns('esm_equipment_passports')]`
    - `goodwill`: `['sometimes', 'boolean']`
    - `reported_symptom`: `['sometimes', 'nullable', 'string', 'max:8000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\RmaOrderResource`
  - `id`: `$this->id`
  - `rma_number`: `$this->rma_number`
  - `status`: `$this->status`
  - `warranty_status`: `$this->warranty_status`
  - `equipment_passport_id`: `$this->equipment_passport_id`
  - `serial_number`: `$this->passport?->serial_number`
  - `customer_id`: `$this->customer_id`
  - `customer`: `$customer !== null ? ['id' => $customer->id, 'name' => ContactNameResolver::nameOf($customer)] : null`
  - `warranty_evaluated_at`: `$this->warranty_evaluated_at?->toIso8601String()`
  - `warranty_basis`: `$this->warranty_basis`
  - `reported_symptom`: `$this->reported_symptom`
  - `received_at`: `$this->received_at?->toIso8601String()`
  - `receipt_condition_notes`: `$this->receipt_condition_notes`
  - `receipt_photos`: `$this->receipt_photos ?? []`
  - `lab_bench_diagnostic_notes`: `$this->lab_bench_diagnostic_notes`
  - `diagnosed_at`: `$this->diagnosed_at?->toIso8601String()`
  - `estimate`: `['labour_total' => $this->estimate_labour_total, 'parts_total' => $this->estimate_parts_total, 'total' => $this->estimate_total, 'currency' => $this->currency, 'preauthorized_threshold' => $this->preauthorized_threshold, 'approval_status' => $this->estimate_approval_status, 'decided_at' => $this->estimate_decided_at?->toIso8601String(), 'decided_via' => $this->estimate_decided_via, 'expires_at' => $this->estimate_token_expires_at?->toIso8601String()]`
  - `lines`: `RmaLineResource::collection($this->lines)`
  - `loaner`: `$loaner !== null ? new LoanerResource($loaner) : null`
  - `ddt`: `['causale_outbound' => $this->ddt_causale_outbound, 'causale_return' => $this->ddt_causale_return, 'return_delivery_note_id' => $this->return_delivery_note_id, 'is_non_ownership_transfer' => (bool) $this->is_non_ownership_transfer, 'vat_exempt_art15_dpr633' => (bool) $this->vat_exempt_art15_dpr633]`
  - `repair_outcome`: `$this->repair_outcome`
  - `repair_test_notes`: `$this->repair_test_notes`
  - `vendor_claims`: `VendorClaimResource::collection($this->vendorClaims)`
  - `history`: `$this->history->map(static fn(RmaStatusHistory $entry): array => ['from' => $entry->from_status, 'to' => $entry->to_status, 'actor_type' => $entry->actor_type, 'at' => $entry->created_at?->toIso8601String(), 'note' => $entry->note])->values()->all()`
  - `returned_at`: `$this->returned_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `cancelled_at`: `$this->cancelled_at?->toIso8601String()`
  - `cancellation_reason`: `$this->cancellation_reason`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\ServiceManagement\Http\Resources\RmaLineResource`**:
    - `id`: `$this->id`
    - `line_type`: `$this->line_type`
    - `product_id`: `$this->product_id`
    - `description`: `$this->description`
    - `qty`: `$this->qty`
    - `unit_cost`: `$this->unit_cost`
    - `unit_price`: `$this->unit_price`
    - `charged_to`: `$this->charged_to`
    - `defective_part_serial`: `$this->defective_part_serial`
    - `supplier_id`: `$this->supplier_id`
    - `replacement_part_serial`: `$this->replacement_part_serial`
  - **Nested Resource `Modules\ServiceManagement\Http\Resources\LoanerResource`**:
    - `id`: `$this->id`
    - `rma_order_id`: `$this->rma_order_id`
    - `loaner_serial_number`: `$this->loaner_serial_number`
    - `loaner_stock_serial_number_id`: `$this->loaner_stock_serial_number_id`
    - `loaner_product_id`: `$this->loaner_product_id`
    - `customer_id`: `$this->customer_id`
    - `register_type`: `$this->register_type`
    - `issued_at`: `$this->issued_at->toIso8601String()`
    - `expected_return_at`: `$this->expected_return_at?->toIso8601String()`
    - `returned_at`: `$this->returned_at?->toIso8601String()`
    - `status`: `$this->status`
    - `ddt_causale`: `$this->ddt_causale`
    - `is_overdue`: `$this->resource->isOverdueAt($now, $graceDays)`
    - `days_outstanding`: `$this->resource->daysOutstandingAt($now)`
    - `overdue_alerted_at`: `$this->overdue_alerted_at?->toIso8601String()`
    - `notes`: `$this->notes`
  - **Nested Resource `Modules\ServiceManagement\Http\Resources\VendorClaimResource`**:
    - `id`: `$this->id`
    - `rma_order_id`: `$this->rma_order_id`
    - `rma_number`: `$rma?->rma_number`
    - `rma_line_id`: `$this->rma_line_id`
    - `original_supplier_id`: `$this->original_supplier_id`
    - `supplier`: `$supplier !== null ? ['id' => $supplier->id, 'name' => $supplier->company_name] : null`
    - `defective_part_serial`: `$this->defective_part_serial`
    - `defective_product_id`: `$this->defective_product_id`
    - `supplier_rma_reference`: `$this->supplier_rma_reference`
    - `status`: `$this->status`
    - `claimed_amount`: `$this->claimed_amount`
    - `currency`: `$this->currency`
    - `credit_note_reference`: `$this->credit_note_reference`
    - `resolved_at`: `$this->resolved_at?->toIso8601String()`
    - `notes`: `$this->notes`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'escalate', $ticket`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/esm/tickets/{ticket}/escalations`

- **Route Name**: `api.v1.esm.tickets.escalations`
- **Action**: `Modules\ServiceManagement\Http\Controllers\HelpdeskSlaController@escalations`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `ticket`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\TicketEscalationLogResource`
  - `id`: `$this->id`
  - `chain_id`: `$this->chain_id`
  - `step_id`: `$this->step_id`
  - `target`: `$this->target`
  - `threshold_percent`: `$this->threshold_percent`
  - `elapsed_percent`: `$this->elapsed_percent`
  - `action`: `$this->action`
  - `outcome`: `$this->outcome ?? (object) []`
  - `fired_at`: `$this->fired_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $ticket`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/esm/tickets/{ticket}/knowledge-links`

- **Route Name**: `api.v1.esm.tickets.knowledge-links.index`
- **Action**: `Modules\ServiceManagement\Http\Controllers\KnowledgeBaseController@ticketLinks`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `ticket`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\KnowledgeArticleResource`
  - `id`: `$this->id`
  - `article_number`: `$this->article_number`
  - `title`: `$this->title`
  - `locale`: `$this->locale`
  - `summary`: `$this->summary`
  - `content`: `$this->content`
  - `knowledge_category_id`: `$this->knowledge_category_id`
  - `category_id`: `$this->category_id`
  - `visibility`: `$this->visibility`
  - `is_published`: `(bool) $this->is_published`
  - `published_at`: `$this->published_at?->toIso8601String()`
  - `current_version`: `(int) $this->current_version`
  - `tags`: `$this->tags ?? []`
  - `views_count`: `(int) $this->views_count`
  - `helpful_count`: `(int) $this->helpful_count`
  - `author_user_id`: `$this->author_user_id`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $ticket`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/esm/tickets/{ticket}/knowledge-links`

- **Route Name**: `api.v1.esm.tickets.knowledge-links.store`
- **Action**: `Modules\ServiceManagement\Http\Controllers\KnowledgeBaseController@linkTicket`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `ticket`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\LinkKnowledgeArticleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `article_id`: `['required', 'uuid', $this->tenantOwns('esm_knowledge_articles')->whereNull('deleted_at')]`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\KnowledgeArticleResource`
  - `id`: `$this->id`
  - `article_number`: `$this->article_number`
  - `title`: `$this->title`
  - `locale`: `$this->locale`
  - `summary`: `$this->summary`
  - `content`: `$this->content`
  - `knowledge_category_id`: `$this->knowledge_category_id`
  - `category_id`: `$this->category_id`
  - `visibility`: `$this->visibility`
  - `is_published`: `(bool) $this->is_published`
  - `published_at`: `$this->published_at?->toIso8601String()`
  - `current_version`: `(int) $this->current_version`
  - `tags`: `$this->tags ?? []`
  - `views_count`: `(int) $this->views_count`
  - `helpful_count`: `(int) $this->helpful_count`
  - `author_user_id`: `$this->author_user_id`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $ticket`
- **Service / Action Calls**: `$this->knowledgeBase->link()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/esm/tickets/{ticket}/knowledge-links/{id}`

- **Route Name**: `api.v1.esm.tickets.knowledge-links.destroy`
- **Action**: `Modules\ServiceManagement\Http\Controllers\KnowledgeBaseController@unlinkTicket`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `ticket`, `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 204, 401, 403, 404)
- **Inline Response**: `response()->json(null, 204)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $ticket`
- **Service / Action Calls**: `$this->knowledgeBase->unlink()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/esm/tickets/{ticket}/macros/{id}/apply`

- **Route Name**: `api.v1.esm.tickets.macros.apply`
- **Action**: `Modules\ServiceManagement\Http\Controllers\AgentToolsController@applyMacro`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `ticket`, `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\TicketResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `ticket_number`: `$this->ticket_number`
  - `type`: `$this->type`
  - `subject`: `$this->subject`
  - `title`: `$this->subject`
  - `description`: `$this->description`
  - `customer_id`: `$this->customer_id`
  - `contact_id`: `$this->contact_id`
  - `contact_email`: `$metadata['contact_email'] ?? null`
  - `contact_phone`: `$metadata['contact_phone'] ?? null`
  - `priority`: `$this->priority`
  - `status`: `$this->status`
  - `source`: `$this->source`
  - `channel`: `$this->source`
  - `category_id`: `$this->category_id`
  - `service_category_id`: `$this->category_id`
  - `service_contract_id`: `$this->service_contract_id`
  - `sla_policy_id`: `$metadata['sla_policy_id'] ?? null`
  - `assigned_technician_id`: `$this->assigned_technician_id`
  - `assigned_to_id`: `$this->assigned_technician_id`
  - `assigned_team_id`: `$this->assigned_team_id`
  - `service_team_id`: `$this->assigned_team_id`
  - `requester_user_id`: `$this->requester_user_id`
  - `asset_id`: `$this->asset_id`
  - `response_due_at`: `$this->response_due_at?->toIso8601String()`
  - `resolution_due_at`: `$this->resolution_due_at?->toIso8601String()`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `is_sla_breached`: `(bool) $this->is_sla_breached`
  - `is_escalated`: `(bool) $this->is_escalated`
  - `escalation_level`: `(int) $this->escalation_level`
  - `is_locked`: `(bool) $this->is_locked`
  - `impact`: `$this->impact`
  - `urgency`: `$this->urgency`
  - `tags`: `$this->tags ?? []`
  - `first_responded_at`: `$this->first_responded_at?->toIso8601String()`
  - `merged_into_ticket_id`: `$this->merged_into_ticket_id`
  - `split_from_ticket_id`: `$this->split_from_ticket_id`
  - `reopened_count`: `(int) $this->reopened_count`
  - `status_changed_at`: `$this->status_changed_at?->toIso8601String()`
  - `sla_paused_at`: `$this->sla_paused_at?->toIso8601String()`
  - `sla_state`: `app(TicketSlaClock::class)->state($this->resource)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $ticket`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/esm/tickets/{ticket}/merge`

- **Route Name**: `api.v1.esm.tickets.merge`
- **Action**: `Modules\ServiceManagement\Http\Controllers\HelpdeskTicketController@merge`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `ticket`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\MergeTicketRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `target_ticket_id`: `['required', 'uuid', $this->tenantOwns('esm_tickets')->whereNull('deleted_at')]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\TicketResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `ticket_number`: `$this->ticket_number`
  - `type`: `$this->type`
  - `subject`: `$this->subject`
  - `title`: `$this->subject`
  - `description`: `$this->description`
  - `customer_id`: `$this->customer_id`
  - `contact_id`: `$this->contact_id`
  - `contact_email`: `$metadata['contact_email'] ?? null`
  - `contact_phone`: `$metadata['contact_phone'] ?? null`
  - `priority`: `$this->priority`
  - `status`: `$this->status`
  - `source`: `$this->source`
  - `channel`: `$this->source`
  - `category_id`: `$this->category_id`
  - `service_category_id`: `$this->category_id`
  - `service_contract_id`: `$this->service_contract_id`
  - `sla_policy_id`: `$metadata['sla_policy_id'] ?? null`
  - `assigned_technician_id`: `$this->assigned_technician_id`
  - `assigned_to_id`: `$this->assigned_technician_id`
  - `assigned_team_id`: `$this->assigned_team_id`
  - `service_team_id`: `$this->assigned_team_id`
  - `requester_user_id`: `$this->requester_user_id`
  - `asset_id`: `$this->asset_id`
  - `response_due_at`: `$this->response_due_at?->toIso8601String()`
  - `resolution_due_at`: `$this->resolution_due_at?->toIso8601String()`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `is_sla_breached`: `(bool) $this->is_sla_breached`
  - `is_escalated`: `(bool) $this->is_escalated`
  - `escalation_level`: `(int) $this->escalation_level`
  - `is_locked`: `(bool) $this->is_locked`
  - `impact`: `$this->impact`
  - `urgency`: `$this->urgency`
  - `tags`: `$this->tags ?? []`
  - `first_responded_at`: `$this->first_responded_at?->toIso8601String()`
  - `merged_into_ticket_id`: `$this->merged_into_ticket_id`
  - `split_from_ticket_id`: `$this->split_from_ticket_id`
  - `reopened_count`: `(int) $this->reopened_count`
  - `status_changed_at`: `$this->status_changed_at?->toIso8601String()`
  - `sla_paused_at`: `$this->sla_paused_at?->toIso8601String()`
  - `sla_state`: `app(TicketSlaClock::class)->state($this->resource)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'merge', $ticket`; `'merge', $target`
- **Service / Action Calls**: `$this->tickets->merge()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/esm/tickets/{ticket}/messages`

- **Route Name**: `api.v1.esm.tickets.messages.index`
- **Action**: `Modules\ServiceManagement\Http\Controllers\TicketConversationController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `ticket`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\HelpdeskTicketMessageResource`
  - `id`: `$this->id`
  - `ticket_id`: `$this->ticket_id`
  - `author_type`: `$this->author_type`
  - `author_user_id`: `$this->author_user_id`
  - `author_contact_id`: `$this->author_contact_id`
  - `author_name`: `$this->author_name`
  - `author_email`: `$this->author_email`
  - `visibility`: `$this->visibility`
  - `channel`: `$this->channel`
  - `body`: `$this->body`
  - `attachments`: `HelpdeskTicketAttachmentResource::collection($this->whenLoaded('attachments'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\ServiceManagement\Http\Resources\HelpdeskTicketAttachmentResource`**:
    - `id`: `$this->id`
    - `message_id`: `$this->message_id`
    - `original_name`: `$this->original_name`
    - `mime_type`: `$this->mime_type`
    - `size`: `(int) $this->size`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $ticket`
- **Service / Action Calls**: `$this->thread->thread()`, `$this->thread->unreadCount()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/esm/tickets/{ticket}/messages`

- **Route Name**: `api.v1.esm.tickets.messages.store`
- **Action**: `Modules\ServiceManagement\Http\Controllers\TicketConversationController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `ticket`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\StoreTicketMessageRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `body`: `['required', 'string', 'max:20000']`
    - `visibility`: `['nullable', 'string', Rule::enum(MessageVisibility::class)]`
    - `status`: `['nullable', 'string', Rule::in(TicketStatus::settableValues())]`
    - `attachments`: `['nullable', 'array', 'max:10']`
    - `attachments.*`: `['file', 'max:' . (int) config('helpdesk.attachment_max_kb', 10240), 'mimes:jpeg,jpg,png,gif,webp,pdf,txt,csv,log,doc,docx,xls,xlsx,odt,ods,zip,eml']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\HelpdeskTicketMessageResource`
  - `id`: `$this->id`
  - `ticket_id`: `$this->ticket_id`
  - `author_type`: `$this->author_type`
  - `author_user_id`: `$this->author_user_id`
  - `author_contact_id`: `$this->author_contact_id`
  - `author_name`: `$this->author_name`
  - `author_email`: `$this->author_email`
  - `visibility`: `$this->visibility`
  - `channel`: `$this->channel`
  - `body`: `$this->body`
  - `attachments`: `HelpdeskTicketAttachmentResource::collection($this->whenLoaded('attachments'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\ServiceManagement\Http\Resources\HelpdeskTicketAttachmentResource`**:
    - `id`: `$this->id`
    - `message_id`: `$this->message_id`
    - `original_name`: `$this->original_name`
    - `mime_type`: `$this->mime_type`
    - `size`: `(int) $this->size`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'reply', $ticket`
- **Eager Loading (`with`/`load`)**: `'attachments'`
- **Service / Action Calls**: `$this->thread->addStaffMessage()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/esm/tickets/{ticket}/read`

- **Route Name**: `api.v1.esm.tickets.read`
- **Action**: `Modules\ServiceManagement\Http\Controllers\TicketConversationController@markRead`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `ticket`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => ['last_read_at' => $read->last_read_at?->toIso8601String(), 'unread' => 0]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $ticket`
- **Service / Action Calls**: `$this->thread->markRead()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/esm/tickets/{ticket}/reopen`

- **Route Name**: `api.v1.esm.tickets.reopen`
- **Action**: `Modules\ServiceManagement\Http\Controllers\HelpdeskTicketController@reopen`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `ticket`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\TicketResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `ticket_number`: `$this->ticket_number`
  - `type`: `$this->type`
  - `subject`: `$this->subject`
  - `title`: `$this->subject`
  - `description`: `$this->description`
  - `customer_id`: `$this->customer_id`
  - `contact_id`: `$this->contact_id`
  - `contact_email`: `$metadata['contact_email'] ?? null`
  - `contact_phone`: `$metadata['contact_phone'] ?? null`
  - `priority`: `$this->priority`
  - `status`: `$this->status`
  - `source`: `$this->source`
  - `channel`: `$this->source`
  - `category_id`: `$this->category_id`
  - `service_category_id`: `$this->category_id`
  - `service_contract_id`: `$this->service_contract_id`
  - `sla_policy_id`: `$metadata['sla_policy_id'] ?? null`
  - `assigned_technician_id`: `$this->assigned_technician_id`
  - `assigned_to_id`: `$this->assigned_technician_id`
  - `assigned_team_id`: `$this->assigned_team_id`
  - `service_team_id`: `$this->assigned_team_id`
  - `requester_user_id`: `$this->requester_user_id`
  - `asset_id`: `$this->asset_id`
  - `response_due_at`: `$this->response_due_at?->toIso8601String()`
  - `resolution_due_at`: `$this->resolution_due_at?->toIso8601String()`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `is_sla_breached`: `(bool) $this->is_sla_breached`
  - `is_escalated`: `(bool) $this->is_escalated`
  - `escalation_level`: `(int) $this->escalation_level`
  - `is_locked`: `(bool) $this->is_locked`
  - `impact`: `$this->impact`
  - `urgency`: `$this->urgency`
  - `tags`: `$this->tags ?? []`
  - `first_responded_at`: `$this->first_responded_at?->toIso8601String()`
  - `merged_into_ticket_id`: `$this->merged_into_ticket_id`
  - `split_from_ticket_id`: `$this->split_from_ticket_id`
  - `reopened_count`: `(int) $this->reopened_count`
  - `status_changed_at`: `$this->status_changed_at?->toIso8601String()`
  - `sla_paused_at`: `$this->sla_paused_at?->toIso8601String()`
  - `sla_state`: `app(TicketSlaClock::class)->state($this->resource)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $ticket`
- **Service / Action Calls**: `$this->tickets->changeStatus()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/esm/tickets/{ticket}/resolve`

- **Route Name**: `api.v1.esm.tickets.resolve`
- **Action**: `Modules\ServiceManagement\Http\Controllers\TicketController@resolve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `ticket`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\ResolveTicketRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `resolution_notes`: `['nullable', 'string']`
    - `root_cause`: `['nullable', 'string']`
    - `knowledge_article_id`: `['nullable', 'uuid', $this->tenantOwns('esm_knowledge_articles')]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\TicketResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `ticket_number`: `$this->ticket_number`
  - `type`: `$this->type`
  - `subject`: `$this->subject`
  - `title`: `$this->subject`
  - `description`: `$this->description`
  - `customer_id`: `$this->customer_id`
  - `contact_id`: `$this->contact_id`
  - `contact_email`: `$metadata['contact_email'] ?? null`
  - `contact_phone`: `$metadata['contact_phone'] ?? null`
  - `priority`: `$this->priority`
  - `status`: `$this->status`
  - `source`: `$this->source`
  - `channel`: `$this->source`
  - `category_id`: `$this->category_id`
  - `service_category_id`: `$this->category_id`
  - `service_contract_id`: `$this->service_contract_id`
  - `sla_policy_id`: `$metadata['sla_policy_id'] ?? null`
  - `assigned_technician_id`: `$this->assigned_technician_id`
  - `assigned_to_id`: `$this->assigned_technician_id`
  - `assigned_team_id`: `$this->assigned_team_id`
  - `service_team_id`: `$this->assigned_team_id`
  - `requester_user_id`: `$this->requester_user_id`
  - `asset_id`: `$this->asset_id`
  - `response_due_at`: `$this->response_due_at?->toIso8601String()`
  - `resolution_due_at`: `$this->resolution_due_at?->toIso8601String()`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `is_sla_breached`: `(bool) $this->is_sla_breached`
  - `is_escalated`: `(bool) $this->is_escalated`
  - `escalation_level`: `(int) $this->escalation_level`
  - `is_locked`: `(bool) $this->is_locked`
  - `impact`: `$this->impact`
  - `urgency`: `$this->urgency`
  - `tags`: `$this->tags ?? []`
  - `first_responded_at`: `$this->first_responded_at?->toIso8601String()`
  - `merged_into_ticket_id`: `$this->merged_into_ticket_id`
  - `split_from_ticket_id`: `$this->split_from_ticket_id`
  - `reopened_count`: `(int) $this->reopened_count`
  - `status_changed_at`: `$this->status_changed_at?->toIso8601String()`
  - `sla_paused_at`: `$this->sla_paused_at?->toIso8601String()`
  - `sla_state`: `app(TicketSlaClock::class)->state($this->resource)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->ticketService->resolveTicket()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/esm/tickets/{ticket}/split`

- **Route Name**: `api.v1.esm.tickets.split`
- **Action**: `Modules\ServiceManagement\Http\Controllers\HelpdeskTicketController@split`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `ticket`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\SplitTicketRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `subject`: `['required', 'string', 'max:200']`
    - `message_ids`: `['required', 'array', 'min:1', 'max:200']`
    - `message_ids.*`: `['uuid', 'distinct']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\TicketResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `ticket_number`: `$this->ticket_number`
  - `type`: `$this->type`
  - `subject`: `$this->subject`
  - `title`: `$this->subject`
  - `description`: `$this->description`
  - `customer_id`: `$this->customer_id`
  - `contact_id`: `$this->contact_id`
  - `contact_email`: `$metadata['contact_email'] ?? null`
  - `contact_phone`: `$metadata['contact_phone'] ?? null`
  - `priority`: `$this->priority`
  - `status`: `$this->status`
  - `source`: `$this->source`
  - `channel`: `$this->source`
  - `category_id`: `$this->category_id`
  - `service_category_id`: `$this->category_id`
  - `service_contract_id`: `$this->service_contract_id`
  - `sla_policy_id`: `$metadata['sla_policy_id'] ?? null`
  - `assigned_technician_id`: `$this->assigned_technician_id`
  - `assigned_to_id`: `$this->assigned_technician_id`
  - `assigned_team_id`: `$this->assigned_team_id`
  - `service_team_id`: `$this->assigned_team_id`
  - `requester_user_id`: `$this->requester_user_id`
  - `asset_id`: `$this->asset_id`
  - `response_due_at`: `$this->response_due_at?->toIso8601String()`
  - `resolution_due_at`: `$this->resolution_due_at?->toIso8601String()`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `is_sla_breached`: `(bool) $this->is_sla_breached`
  - `is_escalated`: `(bool) $this->is_escalated`
  - `escalation_level`: `(int) $this->escalation_level`
  - `is_locked`: `(bool) $this->is_locked`
  - `impact`: `$this->impact`
  - `urgency`: `$this->urgency`
  - `tags`: `$this->tags ?? []`
  - `first_responded_at`: `$this->first_responded_at?->toIso8601String()`
  - `merged_into_ticket_id`: `$this->merged_into_ticket_id`
  - `split_from_ticket_id`: `$this->split_from_ticket_id`
  - `reopened_count`: `(int) $this->reopened_count`
  - `status_changed_at`: `$this->status_changed_at?->toIso8601String()`
  - `sla_paused_at`: `$this->sla_paused_at?->toIso8601String()`
  - `sla_state`: `app(TicketSlaClock::class)->state($this->resource)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'merge', $ticket`
- **Service / Action Calls**: `$this->tickets->split()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/esm/tickets/{ticket}/status`

- **Route Name**: `api.v1.esm.tickets.status`
- **Action**: `Modules\ServiceManagement\Http\Controllers\HelpdeskTicketController@changeStatus`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `ticket`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\ChangeTicketStatusRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `status`: `['required', 'string', Rule::in(TicketStatus::settableValues())]`
    - `note`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\TicketResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `ticket_number`: `$this->ticket_number`
  - `type`: `$this->type`
  - `subject`: `$this->subject`
  - `title`: `$this->subject`
  - `description`: `$this->description`
  - `customer_id`: `$this->customer_id`
  - `contact_id`: `$this->contact_id`
  - `contact_email`: `$metadata['contact_email'] ?? null`
  - `contact_phone`: `$metadata['contact_phone'] ?? null`
  - `priority`: `$this->priority`
  - `status`: `$this->status`
  - `source`: `$this->source`
  - `channel`: `$this->source`
  - `category_id`: `$this->category_id`
  - `service_category_id`: `$this->category_id`
  - `service_contract_id`: `$this->service_contract_id`
  - `sla_policy_id`: `$metadata['sla_policy_id'] ?? null`
  - `assigned_technician_id`: `$this->assigned_technician_id`
  - `assigned_to_id`: `$this->assigned_technician_id`
  - `assigned_team_id`: `$this->assigned_team_id`
  - `service_team_id`: `$this->assigned_team_id`
  - `requester_user_id`: `$this->requester_user_id`
  - `asset_id`: `$this->asset_id`
  - `response_due_at`: `$this->response_due_at?->toIso8601String()`
  - `resolution_due_at`: `$this->resolution_due_at?->toIso8601String()`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `is_sla_breached`: `(bool) $this->is_sla_breached`
  - `is_escalated`: `(bool) $this->is_escalated`
  - `escalation_level`: `(int) $this->escalation_level`
  - `is_locked`: `(bool) $this->is_locked`
  - `impact`: `$this->impact`
  - `urgency`: `$this->urgency`
  - `tags`: `$this->tags ?? []`
  - `first_responded_at`: `$this->first_responded_at?->toIso8601String()`
  - `merged_into_ticket_id`: `$this->merged_into_ticket_id`
  - `split_from_ticket_id`: `$this->split_from_ticket_id`
  - `reopened_count`: `(int) $this->reopened_count`
  - `status_changed_at`: `$this->status_changed_at?->toIso8601String()`
  - `sla_paused_at`: `$this->sla_paused_at?->toIso8601String()`
  - `sla_state`: `app(TicketSlaClock::class)->state($this->resource)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $ticket`
- **Service / Action Calls**: `$this->tickets->changeStatus()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/esm/tickets/{ticket}/time-entries`

- **Route Name**: `api.v1.esm.tickets.time-entries.index`
- **Action**: `Modules\ServiceManagement\Http\Controllers\HelpdeskSlaController@timeEntries`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `ticket`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\TicketTimeEntryResource`
  - `id`: `$this->id`
  - `ticket_id`: `$this->ticket_id`
  - `technician_id`: `$this->technician_id`
  - `work_date`: `$this->work_date?->toDateString()`
  - `hours`: `(string) $this->hours`
  - `minutes`: `(int) round((float) $this->hours * 60)`
  - `description`: `$this->description`
  - `is_billable`: `(bool) $this->is_billable`
  - `service_contract_id`: `$this->service_contract_id`
  - `contract_hours`: `(string) $this->contract_hours`
  - `billable_hours`: `(string) $this->billable_hours`
  - `billing_status`: `$this->billing_status`
  - `total_charge`: `(string) $this->total_charge`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $ticket`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/esm/tickets/{ticket}/time-entries`

- **Route Name**: `api.v1.esm.tickets.time-entries.store`
- **Action**: `Modules\ServiceManagement\Http\Controllers\HelpdeskSlaController@logTime`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `ticket`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\LogTicketTimeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `minutes`: `['required', 'integer', 'min:1', 'max:1440']`
    - `technician_id`: `['sometimes', 'nullable', 'uuid', $this->tenantOwns('esm_service_technicians')]`
    - `description`: `['sometimes', 'nullable', 'string', 'max:2000']`
    - `is_billable`: `['sometimes', 'boolean']`
    - `idempotency_key`: `['sometimes', 'nullable', 'string', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\TicketTimeEntryResource`
  - `id`: `$this->id`
  - `ticket_id`: `$this->ticket_id`
  - `technician_id`: `$this->technician_id`
  - `work_date`: `$this->work_date?->toDateString()`
  - `hours`: `(string) $this->hours`
  - `minutes`: `(int) round((float) $this->hours * 60)`
  - `description`: `$this->description`
  - `is_billable`: `(bool) $this->is_billable`
  - `service_contract_id`: `$this->service_contract_id`
  - `contract_hours`: `(string) $this->contract_hours`
  - `billable_hours`: `(string) $this->billable_hours`
  - `billing_status`: `$this->billing_status`
  - `total_charge`: `(string) $this->total_charge`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'reply', $ticket`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/esm/tickets/{ticket}/watchers`

- **Route Name**: `api.v1.esm.tickets.watchers.index`
- **Action**: `Modules\ServiceManagement\Http\Controllers\HelpdeskTicketController@watchers`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `ticket`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\HelpdeskTicketWatcherResource`
  - `id`: `$this->id`
  - `ticket_id`: `$this->ticket_id`
  - `user_id`: `$this->user_id`
  - `name`: `$this->whenLoaded('user', fn() => $this->user?->name)`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $ticket`
- **Eager Loading (`with`/`load`)**: `'user'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/esm/tickets/{ticket}/watchers`

- **Route Name**: `api.v1.esm.tickets.watchers.store`
- **Action**: `Modules\ServiceManagement\Http\Controllers\HelpdeskTicketController@addWatcher`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `ticket`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\AddTicketWatcherRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `user_id`: `['required', 'uuid', $this->tenantMember()]`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\HelpdeskTicketWatcherResource`
  - `id`: `$this->id`
  - `ticket_id`: `$this->ticket_id`
  - `user_id`: `$this->user_id`
  - `name`: `$this->whenLoaded('user', fn() => $this->user?->name)`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manageWatchers', $ticket`
- **Service / Action Calls**: `$this->tickets->addWatcher()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/esm/tickets/{ticket}/watchers/{user}`

- **Route Name**: `api.v1.esm.tickets.watchers.destroy`
- **Action**: `Modules\ServiceManagement\Http\Controllers\HelpdeskTicketController@removeWatcher`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `ticket`, `user`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 204, 401, 403, 404)
- **Inline Response**: `response()->json(null, 204)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manageWatchers', $ticket`
- **Service / Action Calls**: `$this->tickets->removeWatcher()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/esm/vendor-claims`

- **Route Name**: `api.v1.esm.vendor-claims.index`
- **Action**: `Modules\ServiceManagement\Http\Controllers\VendorClaimController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `status`
  - `supplier_id`
  - `rma_order_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\VendorClaimResource`
  - `id`: `$this->id`
  - `rma_order_id`: `$this->rma_order_id`
  - `rma_number`: `$rma?->rma_number`
  - `rma_line_id`: `$this->rma_line_id`
  - `original_supplier_id`: `$this->original_supplier_id`
  - `supplier`: `$supplier !== null ? ['id' => $supplier->id, 'name' => $supplier->company_name] : null`
  - `defective_part_serial`: `$this->defective_part_serial`
  - `defective_product_id`: `$this->defective_product_id`
  - `supplier_rma_reference`: `$this->supplier_rma_reference`
  - `status`: `$this->status`
  - `claimed_amount`: `$this->claimed_amount`
  - `currency`: `$this->currency`
  - `credit_note_reference`: `$this->credit_note_reference`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', VendorWarrantyClaim::class`
- **Eager Loading (`with`/`load`)**: `['rmaOrder', 'supplier']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/esm/vendor-claims/{vendorClaim}`

- **Route Name**: `api.v1.esm.vendor-claims.show`
- **Action**: `Modules\ServiceManagement\Http\Controllers\VendorClaimController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `vendorClaim`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\VendorClaimResource`
  - `id`: `$this->id`
  - `rma_order_id`: `$this->rma_order_id`
  - `rma_number`: `$rma?->rma_number`
  - `rma_line_id`: `$this->rma_line_id`
  - `original_supplier_id`: `$this->original_supplier_id`
  - `supplier`: `$supplier !== null ? ['id' => $supplier->id, 'name' => $supplier->company_name] : null`
  - `defective_part_serial`: `$this->defective_part_serial`
  - `defective_product_id`: `$this->defective_product_id`
  - `supplier_rma_reference`: `$this->supplier_rma_reference`
  - `status`: `$this->status`
  - `claimed_amount`: `$this->claimed_amount`
  - `currency`: `$this->currency`
  - `credit_note_reference`: `$this->credit_note_reference`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $vendorClaim`
- **Eager Loading (`with`/`load`)**: `['rmaOrder', 'supplier']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PATCH /api/v1/esm/vendor-claims/{vendorClaim}`

- **Route Name**: `api.v1.esm.vendor-claims.update`
- **Action**: `Modules\ServiceManagement\Http\Controllers\VendorClaimController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `vendorClaim`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\UpdateVendorClaimRequest`
  - **Regole**:
    - `supplier_rma_reference`: `['sometimes', 'nullable', 'string', 'max:100']`
    - `notes`: `['sometimes', 'nullable', 'string']`
    - `claimed_amount`: `['sometimes', 'nullable', 'numeric', 'min:0']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\VendorClaimResource`
  - `id`: `$this->id`
  - `rma_order_id`: `$this->rma_order_id`
  - `rma_number`: `$rma?->rma_number`
  - `rma_line_id`: `$this->rma_line_id`
  - `original_supplier_id`: `$this->original_supplier_id`
  - `supplier`: `$supplier !== null ? ['id' => $supplier->id, 'name' => $supplier->company_name] : null`
  - `defective_part_serial`: `$this->defective_part_serial`
  - `defective_product_id`: `$this->defective_product_id`
  - `supplier_rma_reference`: `$this->supplier_rma_reference`
  - `status`: `$this->status`
  - `claimed_amount`: `$this->claimed_amount`
  - `currency`: `$this->currency`
  - `credit_note_reference`: `$this->credit_note_reference`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $vendorClaim`
- **Service / Action Calls**: `$this->claimService->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/esm/vendor-claims/{vendorClaim}/transition`

- **Route Name**: `api.v1.esm.vendor-claims.transition`
- **Action**: `Modules\ServiceManagement\Http\Controllers\VendorClaimController@transition`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `vendorClaim`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\TransitionVendorClaimRequest`
  - **Regole**:
    - `to`: `['required', 'string', 'in:submitted,acknowledged,approved_credit_note,approved_replacement,rejected,closed']`
    - `credit_note_reference`: `['nullable', 'string', 'max:100']`
    - `note`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\VendorClaimResource`
  - `id`: `$this->id`
  - `rma_order_id`: `$this->rma_order_id`
  - `rma_number`: `$rma?->rma_number`
  - `rma_line_id`: `$this->rma_line_id`
  - `original_supplier_id`: `$this->original_supplier_id`
  - `supplier`: `$supplier !== null ? ['id' => $supplier->id, 'name' => $supplier->company_name] : null`
  - `defective_part_serial`: `$this->defective_part_serial`
  - `defective_product_id`: `$this->defective_product_id`
  - `supplier_rma_reference`: `$this->supplier_rma_reference`
  - `status`: `$this->status`
  - `claimed_amount`: `$this->claimed_amount`
  - `currency`: `$this->currency`
  - `credit_note_reference`: `$this->credit_note_reference`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'transition', $vendorClaim`
- **Service / Action Calls**: `$this->claimService->transition()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/esm/work-orders`

- **Route Name**: `api.v1.esm.work-orders.index`
- **Action**: `Modules\ServiceManagement\Http\Controllers\WorkOrderController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `status`
  - `work_type`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\WorkOrderResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `work_order_number`: `$this->work_order_number`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `work_type`: `$this->work_type`
  - `priority`: `$this->priority`
  - `status`: `$this->status`
  - `customer_id`: `$this->customer_id`
  - `service_contract_id`: `$this->service_contract_id`
  - `asset_id`: `$this->asset_id`
  - `ticket_id`: `$this->ticket_id`
  - `project_id`: `$this->project_id`
  - `service_team_id`: `$this->service_team_id`
  - `lead_technician_id`: `$this->lead_technician_id`
  - `scheduled_start`: `$this->scheduled_start?->toIso8601String()`
  - `scheduled_end`: `$this->scheduled_end?->toIso8601String()`
  - `actual_start`: `$this->actual_start?->toIso8601String()`
  - `actual_end`: `$this->actual_end?->toIso8601String()`
  - `location_address`: `$this->location_address`
  - `billing_type`: `$this->billing_type`
  - `total_labor_hours`: `number_format((float) $this->total_labor_hours, 2, '.', '')`
  - `labor_cost`: `(string) $this->resource->getAttribute('labor_cost')`
  - `material_cost`: `(string) $this->resource->getAttribute('material_cost')`
  - `total_cost`: `(string) $this->total_cost`
  - `total_billed_amount`: `(string) $this->resource->getAttribute('total_billable_amount')`
  - `currency`: `$this->resource->getAttribute('currency')`
  - `is_invoiced`: `(bool) $this->resource->getAttribute('is_invoiced')`
  - `invoice_id`: `$this->resource->getAttribute('invoice_id')`
  - `is_invoice_ready`: `(bool) $this->is_invoice_ready`
  - `is_locked`: `(bool) $this->is_locked`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->has('status'))`
  - Branch: `if ($request->has('work_type'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/esm/work-orders`

- **Route Name**: `api.v1.esm.work-orders.store`
- **Action**: `Modules\ServiceManagement\Http\Controllers\WorkOrderController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\StoreWorkOrderRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `title`: `['required', 'string', 'max:255']`
    - `description`: `['nullable', 'string']`
    - `work_type`: `['nullable', 'string', 'in:corrective,preventive,inspection,installation,emergency,commissioning']`
    - `priority`: `['nullable', 'string', 'in:low,medium,high,critical']`
    - `service_category_id`: `['nullable', 'uuid', $this->tenantExists('esm_service_categories')]`
    - `customer_id`: `['nullable', 'uuid', $this->tenantOwns('contacts')]`
    - `service_contract_id`: `['nullable', 'uuid', $this->tenantOwns('esm_service_contracts')]`
    - `asset_id`: `['nullable', 'uuid', $this->tenantOwns('eam_fixed_assets')]`
    - `ticket_id`: `['nullable', 'uuid', $this->tenantOwns('esm_tickets')]`
    - `project_id`: `['nullable', 'uuid', $this->tenantOwns('projects')]`
    - `service_team_id`: `['nullable', 'uuid', $this->tenantOwns('esm_service_teams')]`
    - `lead_technician_id`: `['nullable', 'uuid', $this->tenantOwns('esm_service_technicians')]`
    - `scheduled_start`: `['nullable', 'date']`
    - `scheduled_end`: `['nullable', 'date']`
    - `location_address`: `['nullable', 'string', 'max:255']`
    - `items`: `['nullable', 'array', 'max:200']`
    - `items.*.item_type`: `['nullable', 'string', 'in:labor,part,expense']`
    - `items.*.description`: `['nullable', 'string', 'max:255']`
    - `items.*.quantity`: `['nullable', 'numeric', 'gt:0', 'max:99999999']`
    - `items.*.unit_cost`: `['nullable', 'numeric', 'min:0', 'max:9999999999']`
    - `items.*.unit_price`: `['nullable', 'numeric', 'min:0', 'max:9999999999']`
    - `items.*.is_billable`: `['nullable', 'boolean']`
    - `billing_type`: `['nullable', 'string', 'in:contract_included,time_and_materials,fixed_fee,non_billable,internal_cost']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\WorkOrderResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `work_order_number`: `$this->work_order_number`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `work_type`: `$this->work_type`
  - `priority`: `$this->priority`
  - `status`: `$this->status`
  - `customer_id`: `$this->customer_id`
  - `service_contract_id`: `$this->service_contract_id`
  - `asset_id`: `$this->asset_id`
  - `ticket_id`: `$this->ticket_id`
  - `project_id`: `$this->project_id`
  - `service_team_id`: `$this->service_team_id`
  - `lead_technician_id`: `$this->lead_technician_id`
  - `scheduled_start`: `$this->scheduled_start?->toIso8601String()`
  - `scheduled_end`: `$this->scheduled_end?->toIso8601String()`
  - `actual_start`: `$this->actual_start?->toIso8601String()`
  - `actual_end`: `$this->actual_end?->toIso8601String()`
  - `location_address`: `$this->location_address`
  - `billing_type`: `$this->billing_type`
  - `total_labor_hours`: `number_format((float) $this->total_labor_hours, 2, '.', '')`
  - `labor_cost`: `(string) $this->resource->getAttribute('labor_cost')`
  - `material_cost`: `(string) $this->resource->getAttribute('material_cost')`
  - `total_cost`: `(string) $this->total_cost`
  - `total_billed_amount`: `(string) $this->resource->getAttribute('total_billable_amount')`
  - `currency`: `$this->resource->getAttribute('currency')`
  - `is_invoiced`: `(bool) $this->resource->getAttribute('is_invoiced')`
  - `invoice_id`: `$this->resource->getAttribute('invoice_id')`
  - `is_invoice_ready`: `(bool) $this->is_invoice_ready`
  - `is_locked`: `(bool) $this->is_locked`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`, `$this->workOrderService->createWorkOrder()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/esm/work-orders/{workOrder}`

- **Route Name**: `api.v1.esm.work-orders.show`
- **Action**: `Modules\ServiceManagement\Http\Controllers\WorkOrderController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `workOrder`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\WorkOrderResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `work_order_number`: `$this->work_order_number`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `work_type`: `$this->work_type`
  - `priority`: `$this->priority`
  - `status`: `$this->status`
  - `customer_id`: `$this->customer_id`
  - `service_contract_id`: `$this->service_contract_id`
  - `asset_id`: `$this->asset_id`
  - `ticket_id`: `$this->ticket_id`
  - `project_id`: `$this->project_id`
  - `service_team_id`: `$this->service_team_id`
  - `lead_technician_id`: `$this->lead_technician_id`
  - `scheduled_start`: `$this->scheduled_start?->toIso8601String()`
  - `scheduled_end`: `$this->scheduled_end?->toIso8601String()`
  - `actual_start`: `$this->actual_start?->toIso8601String()`
  - `actual_end`: `$this->actual_end?->toIso8601String()`
  - `location_address`: `$this->location_address`
  - `billing_type`: `$this->billing_type`
  - `total_labor_hours`: `number_format((float) $this->total_labor_hours, 2, '.', '')`
  - `labor_cost`: `(string) $this->resource->getAttribute('labor_cost')`
  - `material_cost`: `(string) $this->resource->getAttribute('material_cost')`
  - `total_cost`: `(string) $this->total_cost`
  - `total_billed_amount`: `(string) $this->resource->getAttribute('total_billable_amount')`
  - `currency`: `$this->resource->getAttribute('currency')`
  - `is_invoiced`: `(bool) $this->resource->getAttribute('is_invoiced')`
  - `invoice_id`: `$this->resource->getAttribute('invoice_id')`
  - `is_invoice_ready`: `(bool) $this->is_invoice_ready`
  - `is_locked`: `(bool) $this->is_locked`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/esm/work-orders/{workOrder}/complete`

- **Route Name**: `api.v1.esm.work-orders.complete`
- **Action**: `Modules\ServiceManagement\Http\Controllers\WorkOrderController@complete`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `workOrder`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\CompleteWorkOrderRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `completion_notes`: `['nullable', 'string', 'max:5000']`
    - `resolution_summary`: `['nullable', 'string', 'max:5000']`
    - `customer_signature_url`: `['nullable', 'string', 'max:1000000']`
    - `signed_by_customer_name`: `['nullable', 'string', 'max:150']`
    - `signed_at`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\WorkOrderResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `work_order_number`: `$this->work_order_number`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `work_type`: `$this->work_type`
  - `priority`: `$this->priority`
  - `status`: `$this->status`
  - `customer_id`: `$this->customer_id`
  - `service_contract_id`: `$this->service_contract_id`
  - `asset_id`: `$this->asset_id`
  - `ticket_id`: `$this->ticket_id`
  - `project_id`: `$this->project_id`
  - `service_team_id`: `$this->service_team_id`
  - `lead_technician_id`: `$this->lead_technician_id`
  - `scheduled_start`: `$this->scheduled_start?->toIso8601String()`
  - `scheduled_end`: `$this->scheduled_end?->toIso8601String()`
  - `actual_start`: `$this->actual_start?->toIso8601String()`
  - `actual_end`: `$this->actual_end?->toIso8601String()`
  - `location_address`: `$this->location_address`
  - `billing_type`: `$this->billing_type`
  - `total_labor_hours`: `number_format((float) $this->total_labor_hours, 2, '.', '')`
  - `labor_cost`: `(string) $this->resource->getAttribute('labor_cost')`
  - `material_cost`: `(string) $this->resource->getAttribute('material_cost')`
  - `total_cost`: `(string) $this->total_cost`
  - `total_billed_amount`: `(string) $this->resource->getAttribute('total_billable_amount')`
  - `currency`: `$this->resource->getAttribute('currency')`
  - `is_invoiced`: `(bool) $this->resource->getAttribute('is_invoiced')`
  - `invoice_id`: `$this->resource->getAttribute('invoice_id')`
  - `is_invoice_ready`: `(bool) $this->is_invoice_ready`
  - `is_locked`: `(bool) $this->is_locked`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->workOrderService->completeWorkOrder()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/esm/work-orders/{workOrder}/dispatch`

- **Route Name**: `api.v1.esm.work-orders.dispatch`
- **Action**: `Modules\ServiceManagement\Http\Controllers\WorkOrderController@dispatch`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `workOrder`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\DispatchWorkOrderRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `technician_id`: `['nullable', 'uuid', $this->tenantOwns('esm_service_technicians')]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\WorkOrderResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `work_order_number`: `$this->work_order_number`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `work_type`: `$this->work_type`
  - `priority`: `$this->priority`
  - `status`: `$this->status`
  - `customer_id`: `$this->customer_id`
  - `service_contract_id`: `$this->service_contract_id`
  - `asset_id`: `$this->asset_id`
  - `ticket_id`: `$this->ticket_id`
  - `project_id`: `$this->project_id`
  - `service_team_id`: `$this->service_team_id`
  - `lead_technician_id`: `$this->lead_technician_id`
  - `scheduled_start`: `$this->scheduled_start?->toIso8601String()`
  - `scheduled_end`: `$this->scheduled_end?->toIso8601String()`
  - `actual_start`: `$this->actual_start?->toIso8601String()`
  - `actual_end`: `$this->actual_end?->toIso8601String()`
  - `location_address`: `$this->location_address`
  - `billing_type`: `$this->billing_type`
  - `total_labor_hours`: `number_format((float) $this->total_labor_hours, 2, '.', '')`
  - `labor_cost`: `(string) $this->resource->getAttribute('labor_cost')`
  - `material_cost`: `(string) $this->resource->getAttribute('material_cost')`
  - `total_cost`: `(string) $this->total_cost`
  - `total_billed_amount`: `(string) $this->resource->getAttribute('total_billable_amount')`
  - `currency`: `$this->resource->getAttribute('currency')`
  - `is_invoiced`: `(bool) $this->resource->getAttribute('is_invoiced')`
  - `invoice_id`: `$this->resource->getAttribute('invoice_id')`
  - `is_invoice_ready`: `(bool) $this->is_invoice_ready`
  - `is_locked`: `(bool) $this->is_locked`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->dispatchAction->execute()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/esm/work-orders/{workOrder}/invoice`

- **Route Name**: `api.v1.esm.work-orders.invoice`
- **Action**: `Modules\ServiceManagement\Http\Controllers\WorkOrderController@invoice`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `workOrder`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\InvoiceWorkOrderRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `tax_rate`: `['required', 'numeric', 'between:0,100']`
    - `due_date`: `['nullable', 'date_format:Y-m-d']`
    - `revenue_account_id`: `['nullable', 'uuid', $this->tenantOwns('chart_of_accounts')]`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['message' => 'Invoice drafted from work order', 'data' => ['invoice_id' => $invoice->id, 'invoice_number' => $invoice->invoice_number, 'total_gross' => (string) $invoice->total_gross]], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->workOrderService->invoiceWorkOrder()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/esm/work-orders/{workOrder}/parts`

- **Route Name**: `api.v1.esm.work-orders.parts`
- **Action**: `Modules\ServiceManagement\Http\Controllers\WorkOrderController@consumePart`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `workOrder`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\ConsumeWorkOrderPartRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `item_number`: `['required', 'string', 'max:100']`
    - `quantity`: `['required', 'numeric', 'gt:0', 'max:99999999']`
    - `unit_cost`: `['nullable', 'numeric', 'min:0', 'max:9999999999']`
    - `unit_price`: `['nullable', 'numeric', 'min:0', 'max:9999999999']`
    - `description`: `['nullable', 'string', 'max:255']`
    - `warehouse_id`: `['nullable', 'uuid', $this->tenantOwns('warehouses')]`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\WorkOrderResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `work_order_number`: `$this->work_order_number`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `work_type`: `$this->work_type`
  - `priority`: `$this->priority`
  - `status`: `$this->status`
  - `customer_id`: `$this->customer_id`
  - `service_contract_id`: `$this->service_contract_id`
  - `asset_id`: `$this->asset_id`
  - `ticket_id`: `$this->ticket_id`
  - `project_id`: `$this->project_id`
  - `service_team_id`: `$this->service_team_id`
  - `lead_technician_id`: `$this->lead_technician_id`
  - `scheduled_start`: `$this->scheduled_start?->toIso8601String()`
  - `scheduled_end`: `$this->scheduled_end?->toIso8601String()`
  - `actual_start`: `$this->actual_start?->toIso8601String()`
  - `actual_end`: `$this->actual_end?->toIso8601String()`
  - `location_address`: `$this->location_address`
  - `billing_type`: `$this->billing_type`
  - `total_labor_hours`: `number_format((float) $this->total_labor_hours, 2, '.', '')`
  - `labor_cost`: `(string) $this->resource->getAttribute('labor_cost')`
  - `material_cost`: `(string) $this->resource->getAttribute('material_cost')`
  - `total_cost`: `(string) $this->total_cost`
  - `total_billed_amount`: `(string) $this->resource->getAttribute('total_billable_amount')`
  - `currency`: `$this->resource->getAttribute('currency')`
  - `is_invoiced`: `(bool) $this->resource->getAttribute('is_invoiced')`
  - `invoice_id`: `$this->resource->getAttribute('invoice_id')`
  - `is_invoice_ready`: `(bool) $this->is_invoice_ready`
  - `is_locked`: `(bool) $this->is_locked`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->workOrderService->consumePart()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/esm/work-orders/{workOrder}/record-visit`

- **Route Name**: `api.v1.esm.work-orders.record-visit`
- **Action**: `Modules\ServiceManagement\Http\Controllers\WorkOrderController@recordVisit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `workOrder`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\RecordVisitRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `technician_id`: `['nullable', 'uuid', $this->tenantOwns('esm_service_technicians')]`
    - `service_appointment_id`: `['nullable', 'uuid', $this->tenantOwns('esm_service_appointments')]`
    - `check_in_at`: `['nullable', 'date']`
    - `check_out_at`: `['nullable', 'date']`
    - `work_summary`: `['nullable', 'string']`
    - `customer_feedback`: `['nullable', 'string']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['message' => 'Service visit recorded successfully', 'data' => $visit])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->workOrderService->recordVisit()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/esm/work-orders/{workOrder}/schedule`

- **Route Name**: `api.v1.esm.work-orders.schedule`
- **Action**: `Modules\ServiceManagement\Http\Controllers\WorkOrderController@schedule`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `workOrder`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\ScheduleAppointmentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `technician_id`: `['required', 'uuid', $this->tenantOwns('esm_service_technicians')]`
    - `scheduled_start`: `['required', 'date']`
    - `scheduled_end`: `['required', 'date', 'after:scheduled_start']`
    - `notes`: `['nullable', 'string']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['message' => 'Appointment scheduled successfully', 'data' => $appointment])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->workOrderService->scheduleAppointment()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fsm/board`

- **Route Name**: `api.v1.fsm.board`
- **Action**: `Modules\ServiceManagement\Http\Controllers\FieldServiceManagementController@board`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `from`: `['nullable', 'date']`
  - `to`: `['nullable', 'date', 'after:from']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $query($this->tenantId(), $from, $to)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fsm/equipment`

- **Route Name**: `api.v1.fsm.equipment.index`
- **Action**: `Modules\ServiceManagement\Http\Controllers\FieldServiceManagementController@equipment`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $rows->map(static fn(SerializedEquipmentPassport $p): array => ['id' => (string) $p->id, 'serial_number' => (string) $p->serial_number, 'product_id' => $p->product_id === null ? null : (string) $p->product_id, 'customer_id' => (string) $p->current_owner_customer_id, 'service_contract_id' => $p->service_contract_id === null ? null : (string) $p->service_contract_id, 'site_address' => $p->site_address, 'site_latitude' => $p->site_latitude, 'site_longitude' => $p->site_longitude, 'current_operating_hours' => (string) $p->current_operating_hours, 'current_cycle_count' => (int)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PATCH /api/v1/fsm/equipment/{equipment}/meters`

- **Route Name**: `api.v1.fsm.equipment.meters`
- **Action**: `Modules\ServiceManagement\Http\Controllers\FieldServiceManagementController@updateMeters`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `equipment`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `current_operating_hours`: `['nullable', 'numeric', 'min:0']`
  - `current_cycle_count`: `['nullable', 'integer', 'min:0']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => ['id' => (string) $passport->id, 'current_operating_hours' => (string) $passport->current_operating_hours, 'current_cycle_count' => (int) $passport->current_cycle_count]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (isset($data['current_operating_hours']) && (float) $data['current_operating_hours'] < (float) $passport->current_operating_hours || isset($data['current_cycle_count']) && (int) $data['current_cycle_count'] < (int) $passport->current_cycle_count)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fsm/equipment/{equipment}/service-history`

- **Route Name**: `api.v1.fsm.equipment.history`
- **Action**: `Modules\ServiceManagement\Http\Controllers\FieldServiceManagementController@equipmentHistory`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `equipment`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $query($this->tenantId(), $equipment)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fsm/maintenance-contracts`

- **Route Name**: `api.v1.fsm.contracts.index`
- **Action**: `Modules\ServiceManagement\Http\Controllers\FieldServiceManagementController@contracts`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\MaintenanceContractResource`
  - `id`: `(string) $this->id`
  - `customer_id`: `(string) $this->customer_id`
  - `contract_number`: `(string) $this->contract_number`
  - `title`: `(string) $this->title`
  - `start_date`: `$this->start_date->toDateString()`
  - `end_date`: `$this->end_date?->toDateString()`
  - `status`: `(string) $this->status`
  - `coverage_type`: `(string) $this->coverage_type`
  - `preventive_frequency_rule`: `$this->preventive_frequency_rule`
  - `included_visits_per_year`: `$this->included_visits_per_year`
  - `used_visits_current_year`: `(int) $this->used_visits_current_year`
  - `callout_fee_amount`: `(string) $this->callout_fee_amount`
  - `hourly_labor_rate`: `$this->hourly_labor_rate`
  - `recurring_billing_subscription_id`: `$this->recurring_billing_subscription_id`
  - `currency`: `(string) $this->currency`
  - `notes`: `$this->notes`
  - `equipment_passport_ids`: `SerializedEquipmentPassport::query()->where('service_contract_id', $this->id)->pluck('id')->map(static fn($id): string => (string) $id)->all()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fsm/maintenance-contracts`

- **Route Name**: `api.v1.fsm.contracts.store`
- **Action**: `Modules\ServiceManagement\Http\Controllers\FieldServiceManagementController@storeContract`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\SaveMaintenanceContractRequest`
  - **Regole**:
    - `customer_id`: `[$partial, 'uuid', Rule::exists('contacts', 'id')->where('tenant_id', $tenantId)]`
    - `contract_number`: `[$partial, 'string', 'max:60', Rule::unique('esm_service_contracts', 'contract_number')->where('tenant_id', $tenantId)->whereNull('deleted_at')->ignore($ignoreId)]`
    - `title`: `[$partial, 'string', 'max:180']`
    - `start_date`: `[$partial, 'date']`
    - `end_date`: `['nullable', 'date', 'after_or_equal:start_date']`
    - `status`: `['sometimes', 'string', 'in:draft,active,suspended,expired,cancelled']`
    - `billing_recurrence`: `['sometimes', 'string', 'in:monthly,quarterly,yearly']`
    - `annual_value`: `['sometimes', 'numeric', 'min:0']`
    - `sla_response_hours`: `['nullable', 'numeric', 'min:0', 'max:9999']`
    - `included_hours`: `['sometimes', 'numeric', 'min:0', 'max:99999999']`
    - `low_balance_threshold_percent`: `['sometimes', 'integer', 'between:0,100']`
    - `report_email`: `['nullable', 'email', 'max:255']`
    - `asset_ids`: `['sometimes', 'array']`
    - `asset_ids.*`: `['uuid', 'distinct', Rule::exists('esm_equipment_passports', 'id')->where('tenant_id', $tenantId)]`
    - `coverage_type`: `['nullable', 'in:' . implode(',', CoveragePolicy::types())]`
    - `preventive_frequency_rule`: `['nullable', 'array']`
    - `preventive_frequency_rule.calendar`: `['nullable', 'array']`
    - `preventive_frequency_rule.calendar.every`: `['required_with:preventive_frequency_rule.calendar', 'integer', 'min:1', 'max:120']`
    - `preventive_frequency_rule.calendar.unit`: `['required_with:preventive_frequency_rule.calendar', 'in:day,week,month,year']`
    - `preventive_frequency_rule.meter`: `['nullable', 'array']`
    - `preventive_frequency_rule.meter.operating_hours`: `['nullable', 'numeric', 'gt:0']`
    - `preventive_frequency_rule.meter.cycles`: `['nullable', 'integer', 'gt:0']`
    - `preventive_frequency_rule.meter.lead_percent`: `['nullable', 'numeric', 'between:0,50']`
    - `preventive_frequency_rule.lead_days`: `['nullable', 'integer', 'between:0,365']`
    - `included_visits_per_year`: `['nullable', 'integer', 'min:0']`
    - `callout_fee_amount`: `['nullable', 'numeric', 'min:0']`
    - `hourly_labor_rate`: `['nullable', 'numeric', 'min:0']`
    - `recurring_billing_subscription_id`: `['nullable', 'uuid']`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `notes`: `['nullable', 'string', 'max:5000']`
    - `equipment_passport_ids`: `['nullable', 'array']`
    - `equipment_passport_ids.*`: `['uuid', Rule::exists('esm_equipment_passports', 'id')->where('tenant_id', $tenantId)]`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\MaintenanceContractResource`
  - `id`: `(string) $this->id`
  - `customer_id`: `(string) $this->customer_id`
  - `contract_number`: `(string) $this->contract_number`
  - `title`: `(string) $this->title`
  - `start_date`: `$this->start_date->toDateString()`
  - `end_date`: `$this->end_date?->toDateString()`
  - `status`: `(string) $this->status`
  - `coverage_type`: `(string) $this->coverage_type`
  - `preventive_frequency_rule`: `$this->preventive_frequency_rule`
  - `included_visits_per_year`: `$this->included_visits_per_year`
  - `used_visits_current_year`: `(int) $this->used_visits_current_year`
  - `callout_fee_amount`: `(string) $this->callout_fee_amount`
  - `hourly_labor_rate`: `$this->hourly_labor_rate`
  - `recurring_billing_subscription_id`: `$this->recurring_billing_subscription_id`
  - `currency`: `(string) $this->currency`
  - `notes`: `$this->notes`
  - `equipment_passport_ids`: `SerializedEquipmentPassport::query()->where('service_contract_id', $this->id)->pluck('id')->map(static fn($id): string => (string) $id)->all()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: Sì (`DB::transaction`)
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PATCH /api/v1/fsm/maintenance-contracts/{contract}`

- **Route Name**: `api.v1.fsm.contracts.update`
- **Action**: `Modules\ServiceManagement\Http\Controllers\FieldServiceManagementController@updateContract`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `contract`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\SaveMaintenanceContractRequest`
  - **Regole**:
    - `customer_id`: `[$partial, 'uuid', Rule::exists('contacts', 'id')->where('tenant_id', $tenantId)]`
    - `contract_number`: `[$partial, 'string', 'max:60', Rule::unique('esm_service_contracts', 'contract_number')->where('tenant_id', $tenantId)->whereNull('deleted_at')->ignore($ignoreId)]`
    - `title`: `[$partial, 'string', 'max:180']`
    - `start_date`: `[$partial, 'date']`
    - `end_date`: `['nullable', 'date', 'after_or_equal:start_date']`
    - `status`: `['sometimes', 'string', 'in:draft,active,suspended,expired,cancelled']`
    - `billing_recurrence`: `['sometimes', 'string', 'in:monthly,quarterly,yearly']`
    - `annual_value`: `['sometimes', 'numeric', 'min:0']`
    - `sla_response_hours`: `['nullable', 'numeric', 'min:0', 'max:9999']`
    - `included_hours`: `['sometimes', 'numeric', 'min:0', 'max:99999999']`
    - `low_balance_threshold_percent`: `['sometimes', 'integer', 'between:0,100']`
    - `report_email`: `['nullable', 'email', 'max:255']`
    - `asset_ids`: `['sometimes', 'array']`
    - `asset_ids.*`: `['uuid', 'distinct', Rule::exists('esm_equipment_passports', 'id')->where('tenant_id', $tenantId)]`
    - `coverage_type`: `['nullable', 'in:' . implode(',', CoveragePolicy::types())]`
    - `preventive_frequency_rule`: `['nullable', 'array']`
    - `preventive_frequency_rule.calendar`: `['nullable', 'array']`
    - `preventive_frequency_rule.calendar.every`: `['required_with:preventive_frequency_rule.calendar', 'integer', 'min:1', 'max:120']`
    - `preventive_frequency_rule.calendar.unit`: `['required_with:preventive_frequency_rule.calendar', 'in:day,week,month,year']`
    - `preventive_frequency_rule.meter`: `['nullable', 'array']`
    - `preventive_frequency_rule.meter.operating_hours`: `['nullable', 'numeric', 'gt:0']`
    - `preventive_frequency_rule.meter.cycles`: `['nullable', 'integer', 'gt:0']`
    - `preventive_frequency_rule.meter.lead_percent`: `['nullable', 'numeric', 'between:0,50']`
    - `preventive_frequency_rule.lead_days`: `['nullable', 'integer', 'between:0,365']`
    - `included_visits_per_year`: `['nullable', 'integer', 'min:0']`
    - `callout_fee_amount`: `['nullable', 'numeric', 'min:0']`
    - `hourly_labor_rate`: `['nullable', 'numeric', 'min:0']`
    - `recurring_billing_subscription_id`: `['nullable', 'uuid']`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `notes`: `['nullable', 'string', 'max:5000']`
    - `equipment_passport_ids`: `['nullable', 'array']`
    - `equipment_passport_ids.*`: `['uuid', Rule::exists('esm_equipment_passports', 'id')->where('tenant_id', $tenantId)]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\MaintenanceContractResource`
  - `id`: `(string) $this->id`
  - `customer_id`: `(string) $this->customer_id`
  - `contract_number`: `(string) $this->contract_number`
  - `title`: `(string) $this->title`
  - `start_date`: `$this->start_date->toDateString()`
  - `end_date`: `$this->end_date?->toDateString()`
  - `status`: `(string) $this->status`
  - `coverage_type`: `(string) $this->coverage_type`
  - `preventive_frequency_rule`: `$this->preventive_frequency_rule`
  - `included_visits_per_year`: `$this->included_visits_per_year`
  - `used_visits_current_year`: `(int) $this->used_visits_current_year`
  - `callout_fee_amount`: `(string) $this->callout_fee_amount`
  - `hourly_labor_rate`: `$this->hourly_labor_rate`
  - `recurring_billing_subscription_id`: `$this->recurring_billing_subscription_id`
  - `currency`: `(string) $this->currency`
  - `notes`: `$this->notes`
  - `equipment_passport_ids`: `SerializedEquipmentPassport::query()->where('service_contract_id', $this->id)->pluck('id')->map(static fn($id): string => (string) $id)->all()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: Sì (`DB::transaction`)
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (array_key_exists('equipment_passport_ids', $data))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fsm/mobile-sync`

- **Route Name**: `api.v1.fsm.mobile-sync`
- **Action**: `Modules\ServiceManagement\Http\Controllers\FieldServiceManagementController@mobileSync`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `operations`: `['required', 'array', 'min:1', 'max:200']`
  - `operations.*.client_uuid`: `['required', 'string', 'max:64']`
  - `operations.*.type`: `['required', 'in:status_transition,part_consumption,service_report']`
  - `operations.*.work_order_id`: `['required', 'uuid']`
  - `operations.*.payload`: `['required', 'array']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => ['results' => $handler($operations, $request->user()?->id), 'server_time' => CarbonImmutable::now()->toIso8601String()]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fsm/preventive-maintenance/run`

- **Route Name**: `api.v1.fsm.preventive.run`
- **Action**: `Modules\ServiceManagement\Http\Controllers\FieldServiceManagementController@runPreventive`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $handler(new GeneratePreventiveMaintenanceWorkOrdersCommand($this->tenantId(), null, $request->user()?->id))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fsm/service-reports/{report}/invoice`

- **Route Name**: `api.v1.fsm.service-reports.invoice`
- **Action**: `Modules\ServiceManagement\Http\Controllers\FieldServiceManagementController@invoice`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `report`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `tax_rate`: `['required', 'numeric', 'between:0,100']`
  - `due_date`: `['nullable', 'date']`
  - `revenue_account_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => ['invoice_id' => (string) $invoice->id]], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fsm/service-reports/{report}/pdf`

- **Route Name**: `api.v1.fsm.service-reports.pdf`
- **Action**: `Modules\ServiceManagement\Http\Controllers\FieldServiceManagementController@pdf`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `report`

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

### `GET|HEAD /api/v1/fsm/technicians/{technician}/offline-bundle`

- **Route Name**: `api.v1.fsm.technicians.offline-bundle`
- **Action**: `Modules\ServiceManagement\Http\Controllers\FieldServiceManagementController@offlineBundle`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `technician`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `since`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $query($this->tenantId(), $technician, isset($data['since']) ? CarbonImmutable::parse($data['since']) : null)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fsm/work-orders`

- **Route Name**: `api.v1.fsm.work-orders.index`
- **Action**: `Modules\ServiceManagement\Http\Controllers\FieldServiceManagementController@indexWorkOrders`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `status`
  - `work_order_type`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\FieldWorkOrderResource`
  - `id`: `(string) $this->id`
  - `work_order_number`: `(string) $this->work_order_number`
  - `work_order_type`: `(string) $this->work_type`
  - `status`: `(string) $this->status`
  - `priority`: `(string) $this->priority`
  - `title`: `(string) $this->title`
  - `problem_description`: `$this->description`
  - `customer_id`: `$this->customer_id === null ? null : (string) $this->customer_id`
  - `equipment_passport_id`: `$this->equipment_passport_id === null ? null : (string) $this->equipment_passport_id`
  - `service_contract_id`: `$this->service_contract_id === null ? null : (string) $this->service_contract_id`
  - `assigned_technician_id`: `$this->assigned_technician_id === null ? null : (string) $this->assigned_technician_id`
  - `required_skills`: `array_values((array) $this->required_skills)`
  - `required_parts`: `array_values((array) $this->required_parts)`
  - `scheduled_start`: `$this->scheduled_start?->toIso8601String()`
  - `scheduled_end`: `$this->scheduled_end?->toIso8601String()`
  - `actual_arrival`: `$this->actual_arrival?->toIso8601String()`
  - `actual_completion`: `$this->actual_end?->toIso8601String()`
  - `site`: `(array) $this->location`
  - `client_uuid`: `$this->client_uuid`
  - `invoice_id`: `$this->invoice_id === null ? null : (string) $this->invoice_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled('status'))`
  - Branch: `if ($request->filled('work_order_type'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fsm/work-orders`

- **Route Name**: `api.v1.fsm.work-orders.store`
- **Action**: `Modules\ServiceManagement\Http\Controllers\FieldServiceManagementController@storeWorkOrder`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\StoreFieldWorkOrderRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `client_uuid`: `['nullable', 'string', 'max:64']`
    - `work_order_type`: `['required', 'in:preventive,corrective,installation,warranty']`
    - `customer_id`: `['required', 'uuid']`
    - `title`: `['required', 'string', 'max:200']`
    - `problem_description`: `['nullable', 'string', 'max:5000']`
    - `priority`: `['nullable', 'in:low,normal,high,urgent']`
    - `equipment_passport_id`: `['nullable', 'uuid', $this->tenantOwns('esm_equipment_passports')]`
    - `service_contract_id`: `['nullable', 'uuid', $this->tenantOwns('esm_service_contracts')]`
    - `source_ticket_id`: `['nullable', 'uuid', $this->tenantOwns('esm_tickets')]`
    - `site_address`: `['nullable', 'string', 'max:255']`
    - `site_latitude`: `['nullable', 'numeric', 'between:-90,90']`
    - `site_longitude`: `['nullable', 'numeric', 'between:-180,180']`
    - `required_skills`: `['nullable', 'array', 'max:30']`
    - `required_skills.*`: `['string', 'max:100']`
    - `required_parts`: `['nullable', 'array', 'max:50']`
    - `required_parts.*.product_id`: `['required', 'uuid']`
    - `required_parts.*.quantity`: `['required', 'numeric', 'gt:0']`
    - `internal_notes`: `['nullable', 'string', 'max:5000']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\FieldWorkOrderResource`
  - `id`: `(string) $this->id`
  - `work_order_number`: `(string) $this->work_order_number`
  - `work_order_type`: `(string) $this->work_type`
  - `status`: `(string) $this->status`
  - `priority`: `(string) $this->priority`
  - `title`: `(string) $this->title`
  - `problem_description`: `$this->description`
  - `customer_id`: `$this->customer_id === null ? null : (string) $this->customer_id`
  - `equipment_passport_id`: `$this->equipment_passport_id === null ? null : (string) $this->equipment_passport_id`
  - `service_contract_id`: `$this->service_contract_id === null ? null : (string) $this->service_contract_id`
  - `assigned_technician_id`: `$this->assigned_technician_id === null ? null : (string) $this->assigned_technician_id`
  - `required_skills`: `array_values((array) $this->required_skills)`
  - `required_parts`: `array_values((array) $this->required_parts)`
  - `scheduled_start`: `$this->scheduled_start?->toIso8601String()`
  - `scheduled_end`: `$this->scheduled_end?->toIso8601String()`
  - `actual_arrival`: `$this->actual_arrival?->toIso8601String()`
  - `actual_completion`: `$this->actual_end?->toIso8601String()`
  - `site`: `(array) $this->location`
  - `client_uuid`: `$this->client_uuid`
  - `invoice_id`: `$this->invoice_id === null ? null : (string) $this->invoice_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (isset($data['client_uuid']))`
  - Branch: `if ($existing !== null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fsm/work-orders/{workOrder}`

- **Route Name**: `api.v1.fsm.work-orders.show`
- **Action**: `Modules\ServiceManagement\Http\Controllers\FieldServiceManagementController@showWorkOrder`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `workOrder`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\FieldWorkOrderResource`
  - `id`: `(string) $this->id`
  - `work_order_number`: `(string) $this->work_order_number`
  - `work_order_type`: `(string) $this->work_type`
  - `status`: `(string) $this->status`
  - `priority`: `(string) $this->priority`
  - `title`: `(string) $this->title`
  - `problem_description`: `$this->description`
  - `customer_id`: `$this->customer_id === null ? null : (string) $this->customer_id`
  - `equipment_passport_id`: `$this->equipment_passport_id === null ? null : (string) $this->equipment_passport_id`
  - `service_contract_id`: `$this->service_contract_id === null ? null : (string) $this->service_contract_id`
  - `assigned_technician_id`: `$this->assigned_technician_id === null ? null : (string) $this->assigned_technician_id`
  - `required_skills`: `array_values((array) $this->required_skills)`
  - `required_parts`: `array_values((array) $this->required_parts)`
  - `scheduled_start`: `$this->scheduled_start?->toIso8601String()`
  - `scheduled_end`: `$this->scheduled_end?->toIso8601String()`
  - `actual_arrival`: `$this->actual_arrival?->toIso8601String()`
  - `actual_completion`: `$this->actual_end?->toIso8601String()`
  - `site`: `(array) $this->location`
  - `client_uuid`: `$this->client_uuid`
  - `invoice_id`: `$this->invoice_id === null ? null : (string) $this->invoice_id`
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\DigitalServiceReportResource`
  - `id`: `(string) $this->id`
  - `work_order_id`: `(string) $this->work_order_id`
  - `report_number`: `(string) $this->report_number`
  - `work_performed_summary`: `(string) $this->work_performed_summary`
  - `checklist`: `array_values((array) $this->checklist_json)`
  - `labor_hours`: `(string) $this->labor_hours`
  - `travel_hours`: `(string) $this->travel_hours`
  - `travel_km`: `(string) $this->travel_km`
  - `apply_callout_fee`: `(bool) $this->apply_callout_fee`
  - `meter_reading_hours`: `$this->meter_reading_hours`
  - `meter_reading_cycles`: `$this->meter_reading_cycles`
  - `customer_signer_name`: `(string) $this->customer_signer_name`
  - `customer_signer_role`: `$this->customer_signer_role`
  - `signature_svg`: `$this->signature_svg_data`
  - `signature_sha256_hash`: `(string) $this->signature_sha256_hash`
  - `signature_intact`: `ServiceReportSeal::verify($this->resource)`
  - `signed_at`: `$this->signed_at->toIso8601String()`
  - `gps_latitude`: `$this->gps_latitude`
  - `gps_longitude`: `$this->gps_longitude`
  - `photos`: `array_values((array) $this->photo_attachments_json)`
  - `locale`: `(string) $this->locale`
  - `has_pdf`: `$this->pdf_path !== null`
  - `emailed_at`: `$this->emailed_at?->toIso8601String()`
  - `invoice_id`: `$this->invoice_id === null ? null : (string) $this->invoice_id`
  - `billing`: `app(ServiceReportBilling::class)->breakdown($this->resource)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fsm/work-orders/{workOrder}/complete-and-bill`

- **Route Name**: `api.v1.fsm.work-orders.complete-and-bill`
- **Action**: `Modules\ServiceManagement\Http\Controllers\CustomerLifecycleController@completeAndBill`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `workOrder`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\CompleteAndBillWorkOrderRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `completion_notes`: `['nullable', 'string', 'max:5000']`
    - `resolution_summary`: `['nullable', 'string', 'max:5000']`
    - `customer_signature_url`: `['nullable', 'string', 'max:1000000']`
    - `signed_by_customer_name`: `['nullable', 'string', 'max:150']`
    - `signed_at`: `['nullable', 'date']`
    - `tax_rate`: `['required', 'numeric', 'between:0,100']`
    - `due_date`: `['nullable', 'date_format:Y-m-d']`
    - `revenue_account_id`: `['nullable', 'uuid', $this->tenantOwns('chart_of_accounts')]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\WorkOrderResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `work_order_number`: `$this->work_order_number`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `work_type`: `$this->work_type`
  - `priority`: `$this->priority`
  - `status`: `$this->status`
  - `customer_id`: `$this->customer_id`
  - `service_contract_id`: `$this->service_contract_id`
  - `asset_id`: `$this->asset_id`
  - `ticket_id`: `$this->ticket_id`
  - `project_id`: `$this->project_id`
  - `service_team_id`: `$this->service_team_id`
  - `lead_technician_id`: `$this->lead_technician_id`
  - `scheduled_start`: `$this->scheduled_start?->toIso8601String()`
  - `scheduled_end`: `$this->scheduled_end?->toIso8601String()`
  - `actual_start`: `$this->actual_start?->toIso8601String()`
  - `actual_end`: `$this->actual_end?->toIso8601String()`
  - `location_address`: `$this->location_address`
  - `billing_type`: `$this->billing_type`
  - `total_labor_hours`: `number_format((float) $this->total_labor_hours, 2, '.', '')`
  - `labor_cost`: `(string) $this->resource->getAttribute('labor_cost')`
  - `material_cost`: `(string) $this->resource->getAttribute('material_cost')`
  - `total_cost`: `(string) $this->total_cost`
  - `total_billed_amount`: `(string) $this->resource->getAttribute('total_billable_amount')`
  - `currency`: `$this->resource->getAttribute('currency')`
  - `is_invoiced`: `(bool) $this->resource->getAttribute('is_invoiced')`
  - `invoice_id`: `$this->resource->getAttribute('invoice_id')`
  - `is_invoice_ready`: `(bool) $this->is_invoice_ready`
  - `is_locked`: `(bool) $this->is_locked`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->billing->completeAndBill()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fsm/work-orders/{workOrder}/dispatch`

- **Route Name**: `api.v1.fsm.work-orders.dispatch`
- **Action**: `Modules\ServiceManagement\Http\Controllers\FieldServiceManagementController@dispatch`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `workOrder`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\DispatchTechnicianRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `technician_id`: `['required', 'uuid', $this->tenantOwns('esm_service_technicians')]`
    - `scheduled_start`: `['required', 'date']`
    - `scheduled_end`: `['required', 'date', 'after:scheduled_start']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\FieldWorkOrderResource`
  - `id`: `(string) $this->id`
  - `work_order_number`: `(string) $this->work_order_number`
  - `work_order_type`: `(string) $this->work_type`
  - `status`: `(string) $this->status`
  - `priority`: `(string) $this->priority`
  - `title`: `(string) $this->title`
  - `problem_description`: `$this->description`
  - `customer_id`: `$this->customer_id === null ? null : (string) $this->customer_id`
  - `equipment_passport_id`: `$this->equipment_passport_id === null ? null : (string) $this->equipment_passport_id`
  - `service_contract_id`: `$this->service_contract_id === null ? null : (string) $this->service_contract_id`
  - `assigned_technician_id`: `$this->assigned_technician_id === null ? null : (string) $this->assigned_technician_id`
  - `required_skills`: `array_values((array) $this->required_skills)`
  - `required_parts`: `array_values((array) $this->required_parts)`
  - `scheduled_start`: `$this->scheduled_start?->toIso8601String()`
  - `scheduled_end`: `$this->scheduled_end?->toIso8601String()`
  - `actual_arrival`: `$this->actual_arrival?->toIso8601String()`
  - `actual_completion`: `$this->actual_end?->toIso8601String()`
  - `site`: `(array) $this->location`
  - `client_uuid`: `$this->client_uuid`
  - `invoice_id`: `$this->invoice_id === null ? null : (string) $this->invoice_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fsm/work-orders/{workOrder}/parts`

- **Route Name**: `api.v1.fsm.work-orders.parts`
- **Action**: `Modules\ServiceManagement\Http\Controllers\FieldServiceManagementController@recordPart`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `workOrder`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\RecordVanPartRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `client_uuid`: `['nullable', 'string', 'max:64']`
    - `product_id`: `['required', 'uuid', $this->tenantOwns('products')]`
    - `quantity`: `['required', 'numeric', 'gt:0']`
    - `unit_price`: `['nullable', 'numeric', 'min:0']`
    - `lot_or_serial_id`: `['nullable', 'uuid']`
    - `lot_number`: `['nullable', 'string', 'max:60']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => ['id' => (string) $consumption->id, 'covered' => (bool) $consumption->is_covered_by_warranty_or_contract, 'unit_price' => (string) $consumption->unit_price, 'stock_movement_id' => $consumption->stock_movement_id === null ? null : (string) $consumption->stock_movement_id]], $consumption->wasRecentlyCreated ? 201 : 200)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fsm/work-orders/{workOrder}/photos`

- **Route Name**: `api.v1.fsm.work-orders.photos.store`
- **Action**: `Modules\ServiceManagement\Http\Controllers\FieldServiceManagementController@uploadPhoto`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `workOrder`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\StoreWorkOrderPhotoRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `photo`: `['required', 'file', 'mimes:jpeg,jpg,png,heic,heif,webp', 'max:10240']`
    - `client_uuid`: `['required', 'string', 'max:64']`
    - `stage`: `['nullable', 'in:before,during,after']`
    - `caption`: `['nullable', 'string', 'max:255']`
    - `captured_at`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\WorkOrderPhotoResource`
  - `id`: `(string) $this->id`
  - `work_order_id`: `(string) $this->work_order_id`
  - `path`: `$this->path`
  - `stage`: `$this->stage`
  - `caption`: `$this->caption`
  - `captured_at`: `$this->captured_at?->toIso8601String()`
  - `url`: `route('api.v1.fsm.work-orders.photos.show', ['workOrder' => $this->work_order_id, 'photo' => $this->id])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fsm/work-orders/{workOrder}/photos`

- **Route Name**: `api.v1.fsm.work-orders.photos.index`
- **Action**: `Modules\ServiceManagement\Http\Controllers\FieldServiceManagementController@listPhotos`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `workOrder`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\WorkOrderPhotoResource`
  - `id`: `(string) $this->id`
  - `work_order_id`: `(string) $this->work_order_id`
  - `path`: `$this->path`
  - `stage`: `$this->stage`
  - `caption`: `$this->caption`
  - `captured_at`: `$this->captured_at?->toIso8601String()`
  - `url`: `route('api.v1.fsm.work-orders.photos.show', ['workOrder' => $this->work_order_id, 'photo' => $this->id])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fsm/work-orders/{workOrder}/photos/{photo}`

- **Route Name**: `api.v1.fsm.work-orders.photos.show`
- **Action**: `Modules\ServiceManagement\Http\Controllers\FieldServiceManagementController@showPhoto`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `workOrder`, `photo`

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

### `POST /api/v1/fsm/work-orders/{workOrder}/service-report`

- **Route Name**: `api.v1.fsm.work-orders.service-report`
- **Action**: `Modules\ServiceManagement\Http\Controllers\FieldServiceManagementController@signReport`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `workOrder`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\SignServiceReportRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `return SignServiceReportRules::rules();`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\DigitalServiceReportResource`
  - `id`: `(string) $this->id`
  - `work_order_id`: `(string) $this->work_order_id`
  - `report_number`: `(string) $this->report_number`
  - `work_performed_summary`: `(string) $this->work_performed_summary`
  - `checklist`: `array_values((array) $this->checklist_json)`
  - `labor_hours`: `(string) $this->labor_hours`
  - `travel_hours`: `(string) $this->travel_hours`
  - `travel_km`: `(string) $this->travel_km`
  - `apply_callout_fee`: `(bool) $this->apply_callout_fee`
  - `meter_reading_hours`: `$this->meter_reading_hours`
  - `meter_reading_cycles`: `$this->meter_reading_cycles`
  - `customer_signer_name`: `(string) $this->customer_signer_name`
  - `customer_signer_role`: `$this->customer_signer_role`
  - `signature_svg`: `$this->signature_svg_data`
  - `signature_sha256_hash`: `(string) $this->signature_sha256_hash`
  - `signature_intact`: `ServiceReportSeal::verify($this->resource)`
  - `signed_at`: `$this->signed_at->toIso8601String()`
  - `gps_latitude`: `$this->gps_latitude`
  - `gps_longitude`: `$this->gps_longitude`
  - `photos`: `array_values((array) $this->photo_attachments_json)`
  - `locale`: `(string) $this->locale`
  - `has_pdf`: `$this->pdf_path !== null`
  - `emailed_at`: `$this->emailed_at?->toIso8601String()`
  - `invoice_id`: `$this->invoice_id === null ? null : (string) $this->invoice_id`
  - `billing`: `app(ServiceReportBilling::class)->breakdown($this->resource)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fsm/work-orders/{workOrder}/status`

- **Route Name**: `api.v1.fsm.work-orders.status`
- **Action**: `Modules\ServiceManagement\Http\Controllers\FieldServiceManagementController@advanceStatus`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `workOrder`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `status`: `['required', 'in:en_route,on_site']`
  - `at`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\FieldWorkOrderResource`
  - `id`: `(string) $this->id`
  - `work_order_number`: `(string) $this->work_order_number`
  - `work_order_type`: `(string) $this->work_type`
  - `status`: `(string) $this->status`
  - `priority`: `(string) $this->priority`
  - `title`: `(string) $this->title`
  - `problem_description`: `$this->description`
  - `customer_id`: `$this->customer_id === null ? null : (string) $this->customer_id`
  - `equipment_passport_id`: `$this->equipment_passport_id === null ? null : (string) $this->equipment_passport_id`
  - `service_contract_id`: `$this->service_contract_id === null ? null : (string) $this->service_contract_id`
  - `assigned_technician_id`: `$this->assigned_technician_id === null ? null : (string) $this->assigned_technician_id`
  - `required_skills`: `array_values((array) $this->required_skills)`
  - `required_parts`: `array_values((array) $this->required_parts)`
  - `scheduled_start`: `$this->scheduled_start?->toIso8601String()`
  - `scheduled_end`: `$this->scheduled_end?->toIso8601String()`
  - `actual_arrival`: `$this->actual_arrival?->toIso8601String()`
  - `actual_completion`: `$this->actual_end?->toIso8601String()`
  - `site`: `(array) $this->location`
  - `client_uuid`: `$this->client_uuid`
  - `invoice_id`: `$this->invoice_id === null ? null : (string) $this->invoice_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/portal/csat/{token}`

- **Route Name**: `api.v1.portal.csat.show`
- **Action**: `Modules\ServiceManagement\Http\Controllers\PortalCsatController@show`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:30,1`

#### Parametri di Route e Query String
- **Route Params**: `token`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **Inline Response**: `response()->json(['data' => ['ticket_number' => $survey->ticket?->ticket_number, 'subject' => $survey->ticket?->subject, 'status' => $survey->status, 'can_answer' => $survey->status === CSATSurvey::StatusPending && ($survey->expires_at === null || $survey->expires_at->isFuture()), 'expires_at' => $survey->expires_at?->toIso8601String()]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->surveys->resolve()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/portal/csat/{token}`

- **Route Name**: `api.v1.portal.csat.answer`
- **Action**: `Modules\ServiceManagement\Http\Controllers\PortalCsatController@answer`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:30,1`

#### Parametri di Route e Query String
- **Route Params**: `token`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\AnswerCsatSurveyRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `score`: `['required', 'integer', 'between:1,5']`
    - `feedback`: `['nullable', 'string', 'max:5000']`

#### Response Schema (Status: 200, 404, 422)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\CSATSurveyResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `score`: `(int) $this->score`
  - `feedback`: `$this->feedback`
  - `ticket_id`: `$this->ticket_id`
  - `work_order_id`: `$this->work_order_id`
  - `customer_id`: `$this->customer_id`
  - `status`: `$this->status`
  - `responded_at`: `$this->responded_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->surveys->resolve()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/portal/helpdesk/{token}/tickets`

- **Route Name**: `api.v1.portal.helpdesk.tickets.index`
- **Action**: `Modules\ServiceManagement\Http\Controllers\PortalHelpdeskController@index`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`

#### Parametri di Route e Query String
- **Route Params**: `token`
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\PortalHelpdeskTicketResource`
  - `id`: `$this->id`
  - `ticket_number`: `$this->ticket_number`
  - `subject`: `$this->subject`
  - `status`: `$this->status`
  - `priority`: `$this->priority`
  - `merged_into_ticket_id`: `$this->merged_into_ticket_id`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tokenService->resolveToken()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/portal/helpdesk/{token}/tickets`

- **Route Name**: `api.v1.portal.helpdesk.tickets.store`
- **Action**: `Modules\ServiceManagement\Http\Controllers\PortalHelpdeskController@store`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`

#### Parametri di Route e Query String
- **Route Params**: `token`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\PortalHelpdeskStoreTicketRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `subject`: `['required', 'string', 'max:200']`
    - `description`: `['required', 'string', 'max:10000']`

#### Response Schema (Status: 200, 201, 404, 422)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\PortalHelpdeskTicketResource`
  - `id`: `$this->id`
  - `ticket_number`: `$this->ticket_number`
  - `subject`: `$this->subject`
  - `status`: `$this->status`
  - `priority`: `$this->priority`
  - `merged_into_ticket_id`: `$this->merged_into_ticket_id`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tokenService->resolveToken()`, `$this->ticketService->createTicket()`, `$this->tokenService->logActivity()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/portal/helpdesk/{token}/tickets/{ticket}`

- **Route Name**: `api.v1.portal.helpdesk.tickets.show`
- **Action**: `Modules\ServiceManagement\Http\Controllers\PortalHelpdeskController@show`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`

#### Parametri di Route e Query String
- **Route Params**: `token`, `ticket`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\PortalHelpdeskMessageResource`
  - `id`: `$this->id`
  - `author_type`: `$this->author_type`
  - `author_name`: `$this->author_name`
  - `body`: `$this->body`
  - `attachments`: `HelpdeskTicketAttachmentResource::collection($this->whenLoaded('attachments'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\ServiceManagement\Http\Resources\HelpdeskTicketAttachmentResource`**:
    - `id`: `$this->id`
    - `message_id`: `$this->message_id`
    - `original_name`: `$this->original_name`
    - `mime_type`: `$this->mime_type`
    - `size`: `(int) $this->size`
    - `created_at`: `$this->created_at?->toIso8601String()`
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\PortalHelpdeskTicketResource`
  - `id`: `$this->id`
  - `ticket_number`: `$this->ticket_number`
  - `subject`: `$this->subject`
  - `status`: `$this->status`
  - `priority`: `$this->priority`
  - `merged_into_ticket_id`: `$this->merged_into_ticket_id`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tokenService->resolveToken()`, `$this->thread->thread()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/portal/helpdesk/{token}/tickets/{ticket}/attachments/{attachment}`

- **Route Name**: `api.v1.portal.helpdesk.attachments.show`
- **Action**: `Modules\ServiceManagement\Http\Controllers\PortalHelpdeskController@downloadAttachment`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`

#### Parametri di Route e Query String
- **Route Params**: `token`, `ticket`, `attachment`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tokenService->resolveToken()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/portal/helpdesk/{token}/tickets/{ticket}/reply`

- **Route Name**: `api.v1.portal.helpdesk.tickets.reply`
- **Action**: `Modules\ServiceManagement\Http\Controllers\PortalHelpdeskController@reply`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`

#### Parametri di Route e Query String
- **Route Params**: `token`, `ticket`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\PortalHelpdeskReplyRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `message`: `['required', 'string', 'max:10000']`
    - `author_name`: `['nullable', 'string', 'max:150']`
    - `attachments`: `['nullable', 'array', 'max:5']`
    - `attachments.*`: `['file', 'mimes:jpeg,png,jpg,pdf,webp,doc,docx,txt', 'max:10240']`

#### Response Schema (Status: 200, 201, 404, 422)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\PortalHelpdeskMessageResource`
  - `id`: `$this->id`
  - `author_type`: `$this->author_type`
  - `author_name`: `$this->author_name`
  - `body`: `$this->body`
  - `attachments`: `HelpdeskTicketAttachmentResource::collection($this->whenLoaded('attachments'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\ServiceManagement\Http\Resources\HelpdeskTicketAttachmentResource`**:
    - `id`: `$this->id`
    - `message_id`: `$this->message_id`
    - `original_name`: `$this->original_name`
    - `mime_type`: `$this->mime_type`
    - `size`: `(int) $this->size`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'attachments'`
- **Service / Action Calls**: `$this->tokenService->resolveToken()`, `$this->thread->addCustomerMessage()`, `$this->tokenService->logActivity()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/portal/kb/{token}/articles`

- **Route Name**: `api.v1.portal.kb.articles.index`
- **Action**: `Modules\ServiceManagement\Http\Controllers\PortalKnowledgeBaseController@articles`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`

#### Parametri di Route e Query String
- **Route Params**: `token`
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\SearchKnowledgeArticlesRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `q`: `['sometimes', 'string', 'max:200']`
    - `visibility`: `['sometimes', 'string', 'in:internal,public']`
    - `locale`: `['sometimes', 'string', Rule::in(HelpdeskLocales::All)]`
    - `knowledge_category_id`: `['sometimes', 'uuid']`
    - `is_published`: `['sometimes', 'boolean']`
    - `page`: `['sometimes', 'integer', 'min:1']`

#### Response Schema (Status: 200, 404, 422)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\PortalKnowledgeArticleResource`
  - `id`: `$this->id`
  - `article_number`: `$this->article_number`
  - `title`: `$this->title`
  - `locale`: `$this->locale`
  - `summary`: `$this->summary`
  - `content`: `$this->when($this->withContent, $this->content)`
  - `knowledge_category_id`: `$this->knowledge_category_id`
  - `tags`: `$this->tags ?? []`
  - `published_at`: `$this->published_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tokenService->resolveToken()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/portal/kb/{token}/articles/{id}`

- **Route Name**: `api.v1.portal.kb.articles.show`
- **Action**: `Modules\ServiceManagement\Http\Controllers\PortalKnowledgeBaseController@show`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`

#### Parametri di Route e Query String
- **Route Params**: `token`, `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\PortalKnowledgeArticleResource`
  - `id`: `$this->id`
  - `article_number`: `$this->article_number`
  - `title`: `$this->title`
  - `locale`: `$this->locale`
  - `summary`: `$this->summary`
  - `content`: `$this->when($this->withContent, $this->content)`
  - `knowledge_category_id`: `$this->knowledge_category_id`
  - `tags`: `$this->tags ?? []`
  - `published_at`: `$this->published_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tokenService->resolveToken()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/portal/kb/{token}/categories`

- **Route Name**: `api.v1.portal.kb.categories`
- **Action**: `Modules\ServiceManagement\Http\Controllers\PortalKnowledgeBaseController@categories`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`

#### Parametri di Route e Query String
- **Route Params**: `token`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **JsonResource**: `Modules\ServiceManagement\Http\Resources\KnowledgeCategoryResource`
  - `id`: `$this->id`
  - `parent_id`: `$this->parent_id`
  - `name`: `$this->name`
  - `visibility`: `$this->visibility`
  - `position`: `(int) $this->position`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tokenService->resolveToken()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/public/rma/estimates/{token}`

- **Route Name**: `api.v1.public.rma.estimates.show`
- **Action**: `Modules\ServiceManagement\Http\Controllers\PublicRmaController@showEstimate`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:30,1`

#### Parametri di Route e Query String
- **Route Params**: `token`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **Inline Response**: `response()->json(['data' => ['rma_number' => $rma->rma_number, 'status' => $rma->status, 'serial_number' => $rma->passport?->serial_number, 'product_name' => $rma->passport?->product?->name, 'reported_symptom' => $rma->reported_symptom, 'diagnosis_summary' => $this->diagnosisSummary($rma), 'warranty_status' => $rma->warranty_status, 'lines' => $lines, 'labour_total' => $rma->estimate_labour_total, 'parts_total' => $rma->estimate_parts_total, 'total' => $rma->estimate_total, 'currency' => $rma->currency, 'decision' => $rma->estimateApprovalStatusEnum()->publicDecision()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['passport.product', 'lines']`
- **Service / Action Calls**: `$this->rmaService->resolveByEstimateToken()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/public/rma/estimates/{token}/accept`

- **Route Name**: `api.v1.public.rma.estimates.accept`
- **Action**: `Modules\ServiceManagement\Http\Controllers\PublicRmaController@acceptEstimate`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:30,1`

#### Parametri di Route e Query String
- **Route Params**: `token`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\PublicEstimateAcceptRequest`
  - **Regole**:
    - `accepted_by_name`: `['required', 'string', 'max:150']`

#### Response Schema (Status: 200, 404, 422)
- **Inline Response**: `response()->json(['message' => 'Estimate approved. Thank you.', 'data' => ['decision' => 'approved', 'status' => $updated->status]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->rmaService->resolveByEstimateToken()`, `$this->rmaService->approveEstimate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/public/rma/estimates/{token}/decline`

- **Route Name**: `api.v1.public.rma.estimates.decline`
- **Action**: `Modules\ServiceManagement\Http\Controllers\PublicRmaController@declineEstimate`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:30,1`

#### Parametri di Route e Query String
- **Route Params**: `token`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\PublicEstimateDeclineRequest`
  - **Regole**:
    - `declined_by_name`: `['required', 'string', 'max:150']`
    - `reason`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 404, 422)
- **Inline Response**: `response()->json(['message' => 'Estimate declined. The unit will be returned unrepaired.', 'data' => ['decision' => 'declined', 'status' => $updated->status]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->rmaService->resolveByEstimateToken()`, `$this->rmaService->declineEstimate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/public/rma/tracking`

- **Route Name**: `api.v1.public.rma.tracking`
- **Action**: `Modules\ServiceManagement\Http\Controllers\PublicRmaController@tracking`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:30,1`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ServiceManagement\Http\Requests\PublicRmaTrackingRequest`
  - **Regole**:
    - `rma_number`: `['required', 'string', 'max:30']`
    - `token`: `['required', 'string', 'max:128']`

#### Response Schema (Status: 200, 422)
- **Inline Response**: `response()->json(['data' => ['rma_number' => $rma->rma_number, 'status' => $rma->status, 'status_label' => $rma->statusEnum()->label(), 'steps' => $steps, 'estimate_pending' => $rma->estimate_approval_status === EstimateApprovalStatus::PendingCustomerApproval->value, 'estimate_url' => null, 'updated_at' => $rma->updated_at?->toIso8601String()]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'history'`
- **Service / Action Calls**: `$this->rmaService->resolveByTrackingToken()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

