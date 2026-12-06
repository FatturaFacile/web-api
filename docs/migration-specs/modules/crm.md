# Modulo: CRM

Totale endpoint: **197**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/crm/accounts` | `crm.accounts.index` | `Modules\CRM\Http\Controllers\AccountController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `POST` | `/api/v1/crm/accounts` | `crm.accounts.store` | `Modules\CRM\Http\Controllers\AccountController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `GET|HEAD` | `/api/v1/crm/accounts/party-links` | `crm.accounts.party-links` | `Modules\CRM\Http\Controllers\AccountController@partyLinks` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `GET|HEAD` | `/api/v1/crm/accounts/{account}` | `crm.accounts.show` | `Modules\CRM\Http\Controllers\AccountController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `PUT|PATCH` | `/api/v1/crm/accounts/{account}` | `crm.accounts.update` | `Modules\CRM\Http\Controllers\AccountController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `DELETE` | `/api/v1/crm/accounts/{account}` | `crm.accounts.destroy` | `Modules\CRM\Http\Controllers\AccountController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `GET|HEAD` | `/api/v1/crm/accounts/{id}/health` | `crm.accounts.health` | `Modules\CRM\Http\Controllers\AccountController@health` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `POST` | `/api/v1/crm/accounts/{id}/territory` | `crm.accounts.territory` | `Modules\CRM\Http\Controllers\SalesTerritoryController@assignAccount` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `GET|HEAD` | `/api/v1/crm/activities` | `crm.activities.index` | `Modules\CRM\Http\Controllers\ActivityController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `POST` | `/api/v1/crm/activities` | `crm.activities.store` | `Modules\CRM\Http\Controllers\ActivityController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `GET|HEAD` | `/api/v1/crm/activities/timeline` | `crm.activities.timeline` | `Modules\CRM\Http\Controllers\ActivityController@timeline` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `GET|HEAD` | `/api/v1/crm/activities/{activity}` | `crm.activities.show` | `Modules\CRM\Http\Controllers\ActivityController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `PUT|PATCH` | `/api/v1/crm/activities/{activity}` | `crm.activities.update` | `Modules\CRM\Http\Controllers\ActivityController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `POST` | `/api/v1/crm/activities/{id}/complete` | `crm.activities.complete` | `Modules\CRM\Http\Controllers\ActivityController@complete` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `POST` | `/api/v1/crm/automation-enrollments/{id}/exit` | `crm.automation-enrollments.exit` | `Modules\CRM\Http\Controllers\AutomationSequenceController@exitEnrollment` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `GET|HEAD` | `/api/v1/crm/automation-enrollments/{id}/logs` | `crm.automation-enrollments.logs` | `Modules\CRM\Http\Controllers\AutomationSequenceController@logs` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `GET|HEAD` | `/api/v1/crm/automation-sequences` | `crm.automation-sequences.index` | `Modules\CRM\Http\Controllers\AutomationSequenceController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `POST` | `/api/v1/crm/automation-sequences` | `crm.automation-sequences.store` | `Modules\CRM\Http\Controllers\AutomationSequenceController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `POST` | `/api/v1/crm/automation-sequences/run` | `crm.automation-sequences.run` | `Modules\CRM\Http\Controllers\AutomationSequenceController@run` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `GET|HEAD` | `/api/v1/crm/automation-sequences/{id}` | `crm.automation-sequences.show` | `Modules\CRM\Http\Controllers\AutomationSequenceController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `PUT` | `/api/v1/crm/automation-sequences/{id}` | `crm.automation-sequences.update` | `Modules\CRM\Http\Controllers\AutomationSequenceController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `DELETE` | `/api/v1/crm/automation-sequences/{id}` | `crm.automation-sequences.destroy` | `Modules\CRM\Http\Controllers\AutomationSequenceController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `POST` | `/api/v1/crm/automation-sequences/{id}/enroll` | `crm.automation-sequences.enroll` | `Modules\CRM\Http\Controllers\AutomationSequenceController@enroll` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `GET|HEAD` | `/api/v1/crm/automation-sequences/{id}/enrollments` | `crm.automation-sequences.enrollments` | `Modules\CRM\Http\Controllers\AutomationSequenceController@enrollments` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `GET|HEAD` | `/api/v1/crm/campaigns` | `crm.campaigns.index` | `Modules\CRM\Http\Controllers\CampaignController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `POST` | `/api/v1/crm/campaigns` | `crm.campaigns.store` | `Modules\CRM\Http\Controllers\CampaignController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `GET|HEAD` | `/api/v1/crm/campaigns/{campaign}` | `crm.campaigns.show` | `Modules\CRM\Http\Controllers\CampaignController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `GET|HEAD` | `/api/v1/crm/campaigns/{id}/members` | `crm.campaigns.members.index` | `Modules\CRM\Http\Controllers\CampaignMemberController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `POST` | `/api/v1/crm/campaigns/{id}/members` | `crm.campaigns.members.store` | `Modules\CRM\Http\Controllers\CampaignMemberController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `DELETE` | `/api/v1/crm/campaigns/{id}/members/{memberId}` | `crm.campaigns.members.destroy` | `Modules\CRM\Http\Controllers\CampaignMemberController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `GET|HEAD` | `/api/v1/crm/campaigns/{id}/roi` | `crm.campaigns.roi` | `Modules\CRM\Http\Controllers\CampaignController@roi` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `POST` | `/api/v1/crm/campaigns/{id}/send` | `crm.campaigns.send` | `Modules\CRM\Http\Controllers\CampaignMemberController@send` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `GET|HEAD` | `/api/v1/crm/consents` | `crm.consents.index` | `Modules\CRM\Http\Controllers\ConsentController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `POST` | `/api/v1/crm/consents` | `crm.consents.store` | `Modules\CRM\Http\Controllers\ConsentController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `GET|HEAD` | `/api/v1/crm/contact-merges` | `crm.contact-merges.index` | `Modules\CRM\Http\Controllers\DuplicateController@merges` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `POST` | `/api/v1/crm/contact-merges` | `crm.contact-merges.store` | `Modules\CRM\Http\Controllers\DuplicateController@merge` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `GET|HEAD` | `/api/v1/crm/contacts/{id}/interactions` | `crm.contacts.interactions.index` | `Modules\CRM\Http\Controllers\ContactInteractionController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `POST` | `/api/v1/crm/contacts/{id}/interactions` | `crm.contacts.interactions.store` | `Modules\CRM\Http\Controllers\ContactInteractionController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `GET|HEAD` | `/api/v1/crm/customers/{id}/360` | `crm.customers.360` | `Modules\CRM\Http\Controllers\Customer360Controller@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `GET|HEAD` | `/api/v1/crm/customers/{id}/timeline` | `crm.customers.timeline` | `Modules\CRM\Http\Controllers\Customer360Controller@timeline` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `GET|HEAD` | `/api/v1/crm/deal-registrations` | `crm.deal-registrations.index` | `Modules\CRM\Http\Controllers\DealRegistrationController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `POST` | `/api/v1/crm/deal-registrations` | `crm.deal-registrations.store` | `Modules\CRM\Http\Controllers\DealRegistrationController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `POST` | `/api/v1/crm/deal-registrations/expire` | `crm.deal-registrations.expire` | `Modules\CRM\Http\Controllers\DealRegistrationController@expire` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `GET|HEAD` | `/api/v1/crm/deal-registrations/{id}` | `crm.deal-registrations.show` | `Modules\CRM\Http\Controllers\DealRegistrationController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `POST` | `/api/v1/crm/deal-registrations/{id}/approve` | `crm.deal-registrations.approve` | `Modules\CRM\Http\Controllers\DealRegistrationController@approve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `POST` | `/api/v1/crm/deal-registrations/{id}/reject` | `crm.deal-registrations.reject` | `Modules\CRM\Http\Controllers\DealRegistrationController@reject` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `POST` | `/api/v1/crm/deal-registrations/{id}/won` | `crm.deal-registrations.won` | `Modules\CRM\Http\Controllers\DealRegistrationController@won` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `GET|HEAD` | `/api/v1/crm/discount-thresholds` | `crm.discount-thresholds.index` | `Modules\CRM\Http\Controllers\DiscountThresholdController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `POST` | `/api/v1/crm/discount-thresholds` | `crm.discount-thresholds.store` | `Modules\CRM\Http\Controllers\DiscountThresholdController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `GET|HEAD` | `/api/v1/crm/discount-thresholds/{id}` | `crm.discount-thresholds.show` | `Modules\CRM\Http\Controllers\DiscountThresholdController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `PUT` | `/api/v1/crm/discount-thresholds/{id}` | `crm.discount-thresholds.update` | `Modules\CRM\Http\Controllers\DiscountThresholdController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `DELETE` | `/api/v1/crm/discount-thresholds/{id}` | `crm.discount-thresholds.destroy` | `Modules\CRM\Http\Controllers\DiscountThresholdController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `GET|HEAD` | `/api/v1/crm/duplicates` | `crm.duplicates.index` | `Modules\CRM\Http\Controllers\DuplicateController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `POST` | `/api/v1/crm/duplicates/{id}/dismiss` | `crm.duplicates.dismiss` | `Modules\CRM\Http\Controllers\LeadDuplicateController@dismiss` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `POST` | `/api/v1/crm/duplicates/{id}/merge` | `crm.duplicates.merge` | `Modules\CRM\Http\Controllers\LeadDuplicateController@merge` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `GET|HEAD` | `/api/v1/crm/forecasts` | `crm.forecasts.index` | `Modules\CRM\Http\Controllers\ForecastController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `GET|HEAD` | `/api/v1/crm/forecasts/dashboard` | `crm.forecasts.dashboard` | `Modules\CRM\Http\Controllers\SalesForecastDashboardController@forecast` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `POST` | `/api/v1/crm/forecasts/generate` | `crm.forecasts.generate` | `Modules\CRM\Http\Controllers\ForecastController@generate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `POST` | `/api/v1/crm/forecasts/{id}/lock` | `crm.forecasts.lock` | `Modules\CRM\Http\Controllers\ForecastController@lock` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `GET|HEAD` | `/api/v1/crm/lead-routing-rules` | `crm.lead-routing-rules.index` | `Modules\CRM\Http\Controllers\LeadRoutingRuleController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `POST` | `/api/v1/crm/lead-routing-rules` | `crm.lead-routing-rules.store` | `Modules\CRM\Http\Controllers\LeadRoutingRuleController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `PUT|PATCH` | `/api/v1/crm/lead-routing-rules/{lead_routing_rule}` | `crm.lead-routing-rules.update` | `Modules\CRM\Http\Controllers\LeadRoutingRuleController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `DELETE` | `/api/v1/crm/lead-routing-rules/{lead_routing_rule}` | `crm.lead-routing-rules.destroy` | `Modules\CRM\Http\Controllers\LeadRoutingRuleController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `GET|HEAD` | `/api/v1/crm/lead-scoring-rules` | `crm.lead-scoring-rules.index` | `Modules\CRM\Http\Controllers\LeadScoringController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `POST` | `/api/v1/crm/lead-scoring-rules` | `crm.lead-scoring-rules.store` | `Modules\CRM\Http\Controllers\LeadScoringController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `POST` | `/api/v1/crm/lead-scoring-rules/recalculate` | `crm.lead-scoring-rules.recalculate` | `Modules\CRM\Http\Controllers\LeadScoringController@recalculate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `PUT|PATCH` | `/api/v1/crm/lead-scoring-rules/{id}` | `crm.lead-scoring-rules.update` | `Modules\CRM\Http\Controllers\LeadScoringController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `DELETE` | `/api/v1/crm/lead-scoring-rules/{id}` | `crm.lead-scoring-rules.destroy` | `Modules\CRM\Http\Controllers\LeadScoringController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `GET|HEAD` | `/api/v1/crm/lead-settings` | `crm.lead-settings.show` | `Modules\CRM\Http\Controllers\LeadSettingController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `PUT` | `/api/v1/crm/lead-settings` | `crm.lead-settings.update` | `Modules\CRM\Http\Controllers\LeadSettingController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `GET|HEAD` | `/api/v1/crm/lead-sources` | `crm.lead-sources.index` | `Modules\CRM\Http\Controllers\LeadSourceController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `POST` | `/api/v1/crm/lead-sources` | `crm.lead-sources.store` | `Modules\CRM\Http\Controllers\LeadSourceController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `GET|HEAD` | `/api/v1/crm/lead-sources/{id}` | `crm.lead-sources.show` | `Modules\CRM\Http\Controllers\LeadSourceController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `PUT` | `/api/v1/crm/lead-sources/{id}` | `crm.lead-sources.update` | `Modules\CRM\Http\Controllers\LeadSourceController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `DELETE` | `/api/v1/crm/lead-sources/{id}` | `crm.lead-sources.destroy` | `Modules\CRM\Http\Controllers\LeadSourceController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `POST` | `/api/v1/crm/lead-sources/{id}/rotate-secret` | `crm.lead-sources.rotate-secret` | `Modules\CRM\Http\Controllers\LeadSourceController@rotateSecret` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `GET|HEAD` | `/api/v1/crm/lead-webhooks` | `crm.lead-webhooks.index` | `Modules\CRM\Http\Controllers\LeadWebhookEndpointController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `POST` | `/api/v1/crm/lead-webhooks` | `crm.lead-webhooks.store` | `Modules\CRM\Http\Controllers\LeadWebhookEndpointController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `POST` | `/api/v1/crm/lead-webhooks/{id}/rotate-secret` | `crm.lead-webhooks.rotate` | `Modules\CRM\Http\Controllers\LeadWebhookEndpointController@rotateSecret` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `DELETE` | `/api/v1/crm/lead-webhooks/{lead_webhook}` | `crm.lead-webhooks.destroy` | `Modules\CRM\Http\Controllers\LeadWebhookEndpointController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `GET|HEAD` | `/api/v1/crm/leads` | `crm.leads.index` | `Modules\CRM\Http\Controllers\LeadController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `POST` | `/api/v1/crm/leads` | `crm.leads.store` | `Modules\CRM\Http\Controllers\LeadController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `GET|HEAD` | `/api/v1/crm/leads/duplicates` | `crm.leads.duplicates` | `Modules\CRM\Http\Controllers\LeadController@detectDuplicates` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm, App\Http\Middleware\MarkDeprecated:/api/v1/crm/duplicates?entity=leads` |
| `POST` | `/api/v1/crm/leads/{id}/behavior` | `crm.leads.behavior` | `Modules\CRM\Http\Controllers\LeadController@behavior` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `POST` | `/api/v1/crm/leads/{id}/convert` | `crm.leads.convert` | `Modules\CRM\Http\Controllers\LeadController@convert` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `POST` | `/api/v1/crm/leads/{id}/disqualify` | `crm.leads.disqualify` | `Modules\CRM\Http\Controllers\LeadController@disqualify` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `GET|HEAD` | `/api/v1/crm/leads/{id}/events` | `crm.leads.events.index` | `Modules\CRM\Http\Controllers\LeadActivityEventController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `POST` | `/api/v1/crm/leads/{id}/events` | `crm.leads.events.store` | `Modules\CRM\Http\Controllers\LeadActivityEventController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `POST` | `/api/v1/crm/leads/{id}/merge` | `crm.leads.merge` | `Modules\CRM\Http\Controllers\LeadController@merge` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `POST` | `/api/v1/crm/leads/{id}/qualify` | `crm.leads.qualify` | `Modules\CRM\Http\Controllers\LeadController@qualify` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `POST` | `/api/v1/crm/leads/{id}/rescore` | `crm.leads.rescore` | `Modules\CRM\Http\Controllers\LeadController@rescore` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `POST` | `/api/v1/crm/leads/{id}/route` | `crm.leads.route` | `Modules\CRM\Http\Controllers\LeadController@route` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `GET|HEAD` | `/api/v1/crm/leads/{id}/score` | `crm.leads.score` | `Modules\CRM\Http\Controllers\LeadScoringController@explain` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `GET|HEAD` | `/api/v1/crm/leads/{lead}` | `crm.leads.show` | `Modules\CRM\Http\Controllers\LeadController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `PUT|PATCH` | `/api/v1/crm/leads/{lead}` | `crm.leads.update` | `Modules\CRM\Http\Controllers\LeadController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `DELETE` | `/api/v1/crm/leads/{lead}` | `crm.leads.destroy` | `Modules\CRM\Http\Controllers\LeadController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `GET|HEAD` | `/api/v1/crm/loss-reasons` | `crm.loss-reasons.index` | `Modules\CRM\Http\Controllers\LossReasonController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `POST` | `/api/v1/crm/loss-reasons` | `crm.loss-reasons.store` | `Modules\CRM\Http\Controllers\LossReasonController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `PUT|PATCH` | `/api/v1/crm/loss-reasons/{id}` | `crm.loss-reasons.update` | `Modules\CRM\Http\Controllers\LossReasonController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `DELETE` | `/api/v1/crm/loss-reasons/{id}` | `crm.loss-reasons.destroy` | `Modules\CRM\Http\Controllers\LossReasonController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `GET|HEAD` | `/api/v1/crm/mdf-claims` | `crm.mdf-claims.index` | `Modules\CRM\Http\Controllers\MdfClaimController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `POST` | `/api/v1/crm/mdf-claims/{id}/approve` | `crm.mdf-claims.approve` | `Modules\CRM\Http\Controllers\MdfClaimController@approve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `POST` | `/api/v1/crm/mdf-claims/{id}/pay` | `crm.mdf-claims.pay` | `Modules\CRM\Http\Controllers\MdfClaimController@pay` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `POST` | `/api/v1/crm/mdf-claims/{id}/reject` | `crm.mdf-claims.reject` | `Modules\CRM\Http\Controllers\MdfClaimController@reject` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `GET|HEAD` | `/api/v1/crm/mdf-funds` | `crm.mdf-funds.index` | `Modules\CRM\Http\Controllers\MdfFundController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `POST` | `/api/v1/crm/mdf-funds` | `crm.mdf-funds.store` | `Modules\CRM\Http\Controllers\MdfFundController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `GET|HEAD` | `/api/v1/crm/mdf-funds/{id}` | `crm.mdf-funds.show` | `Modules\CRM\Http\Controllers\MdfFundController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `DELETE` | `/api/v1/crm/mdf-funds/{id}` | `crm.mdf-funds.destroy` | `Modules\CRM\Http\Controllers\MdfFundController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `GET|HEAD` | `/api/v1/crm/mdf-funds/{id}/claims` | `crm.mdf-funds.claims` | `Modules\CRM\Http\Controllers\MdfFundController@claims` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `POST` | `/api/v1/crm/mdf-funds/{id}/claims` | `crm.mdf-funds.claims.store` | `Modules\CRM\Http\Controllers\MdfFundController@submitClaim` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `GET|HEAD` | `/api/v1/crm/opportunities` | `crm.opportunities.index` | `Modules\CRM\Http\Controllers\OpportunityController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `POST` | `/api/v1/crm/opportunities` | `crm.opportunities.store` | `Modules\CRM\Http\Controllers\OpportunityController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `GET|HEAD` | `/api/v1/crm/opportunities/{id}/history` | `crm.opportunities.history` | `Modules\CRM\Http\Controllers\OpportunityBoardController@history` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `POST` | `/api/v1/crm/opportunities/{id}/move` | `crm.opportunities.move` | `Modules\CRM\Http\Controllers\OpportunityBoardController@move` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `PATCH` | `/api/v1/crm/opportunities/{id}/notes` | `crm.opportunities.notes` | `Modules\CRM\Http\Controllers\OpportunityBoardController@notes` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `POST` | `/api/v1/crm/opportunities/{id}/project` | `crm.opportunities.project` | `Modules\CRM\Http\Controllers\OpportunityController@convertToProject` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `POST` | `/api/v1/crm/opportunities/{id}/quote` | `crm.opportunities.quote` | `Modules\CRM\Http\Controllers\OpportunityController@requestQuote` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `POST` | `/api/v1/crm/opportunities/{id}/stage` | `crm.opportunities.stage` | `Modules\CRM\Http\Controllers\OpportunityController@changeStage` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `GET|HEAD` | `/api/v1/crm/opportunities/{opportunity}` | `crm.opportunities.show` | `Modules\CRM\Http\Controllers\OpportunityController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `DELETE` | `/api/v1/crm/opportunities/{opportunity}` | `crm.opportunities.destroy` | `Modules\CRM\Http\Controllers\OpportunityController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `GET|HEAD` | `/api/v1/crm/partner-tiers` | `crm.partner-tiers.index` | `Modules\CRM\Http\Controllers\PartnerTierController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `POST` | `/api/v1/crm/partner-tiers` | `crm.partner-tiers.store` | `Modules\CRM\Http\Controllers\PartnerTierController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `GET|HEAD` | `/api/v1/crm/partner-tiers/{id}` | `crm.partner-tiers.show` | `Modules\CRM\Http\Controllers\PartnerTierController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `PUT` | `/api/v1/crm/partner-tiers/{id}` | `crm.partner-tiers.update` | `Modules\CRM\Http\Controllers\PartnerTierController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `DELETE` | `/api/v1/crm/partner-tiers/{id}` | `crm.partner-tiers.destroy` | `Modules\CRM\Http\Controllers\PartnerTierController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `GET|HEAD` | `/api/v1/crm/partners` | `crm.partners.index` | `Modules\CRM\Http\Controllers\PartnerController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `POST` | `/api/v1/crm/partners` | `crm.partners.store` | `Modules\CRM\Http\Controllers\PartnerController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `POST` | `/api/v1/crm/partners/evaluate-tiers` | `crm.partners.evaluate-tiers` | `Modules\CRM\Http\Controllers\PartnerController@evaluateTiers` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `GET|HEAD` | `/api/v1/crm/partners/{id}` | `crm.partners.show` | `Modules\CRM\Http\Controllers\PartnerController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `PUT` | `/api/v1/crm/partners/{id}` | `crm.partners.update` | `Modules\CRM\Http\Controllers\PartnerController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `DELETE` | `/api/v1/crm/partners/{id}` | `crm.partners.destroy` | `Modules\CRM\Http\Controllers\PartnerController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `POST` | `/api/v1/crm/partners/{id}/evaluate-tier` | `crm.partners.evaluate-tier` | `Modules\CRM\Http\Controllers\PartnerController@evaluateTier` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `GET|HEAD` | `/api/v1/crm/pipeline-stages` | `crm.pipeline-stages.index` | `Modules\CRM\Http\Controllers\PipelineStageController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `POST` | `/api/v1/crm/pipeline-stages` | `crm.pipeline-stages.store` | `Modules\CRM\Http\Controllers\PipelineStageController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `POST` | `/api/v1/crm/pipeline-stages/defaults` | `crm.pipeline-stages.defaults` | `Modules\CRM\Http\Controllers\PipelineStageController@installDefaults` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `PUT|PATCH` | `/api/v1/crm/pipeline-stages/{id}` | `crm.pipeline-stages.update` | `Modules\CRM\Http\Controllers\PipelineStageController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `DELETE` | `/api/v1/crm/pipeline-stages/{id}` | `crm.pipeline-stages.destroy` | `Modules\CRM\Http\Controllers\PipelineStageController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `GET|HEAD` | `/api/v1/crm/pipelines` | `crm.pipelines.index` | `Modules\CRM\Http\Controllers\SalesPipelineController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `POST` | `/api/v1/crm/pipelines` | `crm.pipelines.store` | `Modules\CRM\Http\Controllers\SalesPipelineController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `POST` | `/api/v1/crm/pipelines/catalog/install` | `crm.pipelines.catalog` | `Modules\CRM\Http\Controllers\SalesPipelineController@installCatalog` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `GET|HEAD` | `/api/v1/crm/pipelines/{id}` | `crm.pipelines.show` | `Modules\CRM\Http\Controllers\SalesPipelineController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `PUT|PATCH` | `/api/v1/crm/pipelines/{id}` | `crm.pipelines.update` | `Modules\CRM\Http\Controllers\SalesPipelineController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `DELETE` | `/api/v1/crm/pipelines/{id}` | `crm.pipelines.destroy` | `Modules\CRM\Http\Controllers\SalesPipelineController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `GET|HEAD` | `/api/v1/crm/pipelines/{id}/board` | `crm.pipelines.board` | `Modules\CRM\Http\Controllers\SalesPipelineController@board` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `GET|HEAD` | `/api/v1/crm/pricing-rules` | `crm.pricing-rules.index` | `Modules\CRM\Http\Controllers\PricingRuleController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `POST` | `/api/v1/crm/pricing-rules` | `crm.pricing-rules.store` | `Modules\CRM\Http\Controllers\PricingRuleController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `GET|HEAD` | `/api/v1/crm/pricing-rules/{id}` | `crm.pricing-rules.show` | `Modules\CRM\Http\Controllers\PricingRuleController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `PUT` | `/api/v1/crm/pricing-rules/{id}` | `crm.pricing-rules.update` | `Modules\CRM\Http\Controllers\PricingRuleController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `DELETE` | `/api/v1/crm/pricing-rules/{id}` | `crm.pricing-rules.destroy` | `Modules\CRM\Http\Controllers\PricingRuleController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `GET|HEAD` | `/api/v1/crm/quote-configurations` | `crm.quote-configurations.index` | `Modules\CRM\Http\Controllers\QuoteConfigurationController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `POST` | `/api/v1/crm/quote-configurations` | `crm.quote-configurations.store` | `Modules\CRM\Http\Controllers\QuoteConfigurationController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `POST` | `/api/v1/crm/quote-configurations/preview` | `crm.quote-configurations.preview` | `Modules\CRM\Http\Controllers\QuoteConfigurationController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `GET|HEAD` | `/api/v1/crm/quote-configurations/{id}` | `crm.quote-configurations.show` | `Modules\CRM\Http\Controllers\QuoteConfigurationController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `PUT` | `/api/v1/crm/quote-configurations/{id}` | `crm.quote-configurations.update` | `Modules\CRM\Http\Controllers\QuoteConfigurationController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `DELETE` | `/api/v1/crm/quote-configurations/{id}` | `crm.quote-configurations.destroy` | `Modules\CRM\Http\Controllers\QuoteConfigurationController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `POST` | `/api/v1/crm/quote-configurations/{id}/approve` | `crm.quote-configurations.approve` | `Modules\CRM\Http\Controllers\QuoteConfigurationController@approve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `POST` | `/api/v1/crm/quote-configurations/{id}/reject` | `crm.quote-configurations.reject` | `Modules\CRM\Http\Controllers\QuoteConfigurationController@reject` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `POST` | `/api/v1/crm/quote-configurations/{id}/submit` | `crm.quote-configurations.submit` | `Modules\CRM\Http\Controllers\QuoteConfigurationController@submit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `GET|HEAD` | `/api/v1/crm/reports/activities` | `crm.reports.activities` | `Modules\CRM\Http\Controllers\CrmReportController@activities` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `GET|HEAD` | `/api/v1/crm/reports/conversion` | `crm.reports.conversion` | `Modules\CRM\Http\Controllers\CrmReportController@conversion` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `GET|HEAD` | `/api/v1/crm/reports/loss-analysis` | `crm.reports.loss-analysis` | `Modules\CRM\Http\Controllers\SalesForecastDashboardController@lossAnalysis` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `GET|HEAD` | `/api/v1/crm/reports/pipeline` | `crm.reports.pipeline` | `Modules\CRM\Http\Controllers\CrmReportController@pipeline` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `GET|HEAD` | `/api/v1/crm/routing-rules` | `crm.routing-rules.index` | `Modules\CRM\Http\Controllers\LeadRoutingRuleController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `POST` | `/api/v1/crm/routing-rules` | `crm.routing-rules.store` | `Modules\CRM\Http\Controllers\LeadRoutingRuleController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `POST` | `/api/v1/crm/routing-rules/reorder` | `crm.routing-rules.reorder` | `Modules\CRM\Http\Controllers\LeadRoutingRuleController@reorder` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `GET|HEAD` | `/api/v1/crm/routing-rules/{id}` | `crm.routing-rules.show` | `Modules\CRM\Http\Controllers\LeadRoutingRuleController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `PUT` | `/api/v1/crm/routing-rules/{id}` | `crm.routing-rules.update` | `Modules\CRM\Http\Controllers\LeadRoutingRuleController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `DELETE` | `/api/v1/crm/routing-rules/{id}` | `crm.routing-rules.destroy` | `Modules\CRM\Http\Controllers\LeadRoutingRuleController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `GET|HEAD` | `/api/v1/crm/sales-quotas` | `crm.sales-quotas.index` | `Modules\CRM\Http\Controllers\SalesQuotaController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `POST` | `/api/v1/crm/sales-quotas` | `crm.sales-quotas.store` | `Modules\CRM\Http\Controllers\SalesQuotaController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `GET|HEAD` | `/api/v1/crm/sales-quotas/{id}` | `crm.sales-quotas.show` | `Modules\CRM\Http\Controllers\SalesQuotaController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `PUT` | `/api/v1/crm/sales-quotas/{id}` | `crm.sales-quotas.update` | `Modules\CRM\Http\Controllers\SalesQuotaController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `DELETE` | `/api/v1/crm/sales-quotas/{id}` | `crm.sales-quotas.destroy` | `Modules\CRM\Http\Controllers\SalesQuotaController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `GET|HEAD` | `/api/v1/crm/scoring-rules` | `crm.scoring-rules.index` | `Modules\CRM\Http\Controllers\LeadScoringRuleController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `POST` | `/api/v1/crm/scoring-rules` | `crm.scoring-rules.store` | `Modules\CRM\Http\Controllers\LeadScoringRuleController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `POST` | `/api/v1/crm/scoring-rules/preview` | `crm.scoring-rules.preview` | `Modules\CRM\Http\Controllers\LeadScoringRuleController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `GET|HEAD` | `/api/v1/crm/scoring-rules/{id}` | `crm.scoring-rules.show` | `Modules\CRM\Http\Controllers\LeadScoringRuleController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `PUT` | `/api/v1/crm/scoring-rules/{id}` | `crm.scoring-rules.update` | `Modules\CRM\Http\Controllers\LeadScoringRuleController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `DELETE` | `/api/v1/crm/scoring-rules/{id}` | `crm.scoring-rules.destroy` | `Modules\CRM\Http\Controllers\LeadScoringRuleController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `GET|HEAD` | `/api/v1/crm/segments` | `crm.segments.index` | `Modules\CRM\Http\Controllers\SegmentController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `POST` | `/api/v1/crm/segments` | `crm.segments.store` | `Modules\CRM\Http\Controllers\SegmentController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `GET|HEAD` | `/api/v1/crm/segments/{id}` | `crm.segments.show` | `Modules\CRM\Http\Controllers\SegmentController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `PUT|PATCH` | `/api/v1/crm/segments/{id}` | `crm.segments.update` | `Modules\CRM\Http\Controllers\SegmentController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `DELETE` | `/api/v1/crm/segments/{id}` | `crm.segments.destroy` | `Modules\CRM\Http\Controllers\SegmentController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `GET|HEAD` | `/api/v1/crm/segments/{id}/members` | `crm.segments.members` | `Modules\CRM\Http\Controllers\SegmentController@members` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `GET|HEAD` | `/api/v1/crm/territories` | `crm.territories.index` | `Modules\CRM\Http\Controllers\SalesTerritoryController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `POST` | `/api/v1/crm/territories` | `crm.territories.store` | `Modules\CRM\Http\Controllers\SalesTerritoryController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `POST` | `/api/v1/crm/territories/assign` | `crm.territories.assign` | `Modules\CRM\Http\Controllers\SalesTerritoryController@assign` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `GET|HEAD` | `/api/v1/crm/territories/{id}` | `crm.territories.show` | `Modules\CRM\Http\Controllers\SalesTerritoryController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `PUT` | `/api/v1/crm/territories/{id}` | `crm.territories.update` | `Modules\CRM\Http\Controllers\SalesTerritoryController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `DELETE` | `/api/v1/crm/territories/{id}` | `crm.territories.destroy` | `Modules\CRM\Http\Controllers\SalesTerritoryController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `GET|HEAD` | `/api/v1/crm/territories/{id}/accounts` | `crm.territories.accounts` | `Modules\CRM\Http\Controllers\SalesTerritoryController@accounts` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `GET|HEAD` | `/api/v1/webhooks/crm/leads/{sourceId}` | `crm.webhooks.leads.verify` | `Modules\CRM\Http\Controllers\LeadWebhookController@verifySubscription` | `api, Illuminate\Routing\Middleware\ThrottleRequests:crm-lead-webhook` |
| `POST` | `/api/v1/webhooks/crm/leads/{sourceId}` | `crm.webhooks.leads.store` | `Modules\CRM\Http\Controllers\LeadWebhookController@store` | `api, Illuminate\Routing\Middleware\ThrottleRequests:crm-lead-webhook` |
| `POST` | `/api/v1/webhooks/crm/leads/{sourceId}/events` | `crm.webhooks.leads.events` | `Modules\CRM\Http\Controllers\LeadWebhookController@events` | `api, Illuminate\Routing\Middleware\ThrottleRequests:crm-lead-webhook` |
| `GET|HEAD` | `/api/v1/webhooks/leads/{token}` | `webhooks.leads.verify` | `Modules\CRM\Http\Controllers\LeadWebhookController@verify` | `api, Illuminate\Routing\Middleware\ThrottleRequests:300,1` |
| `POST` | `/api/v1/webhooks/leads/{token}` | `webhooks.leads.receive` | `Modules\CRM\Http\Controllers\LeadWebhookController@receive` | `api, Illuminate\Routing\Middleware\ThrottleRequests:300,1` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/crm/accounts`

- **Route Name**: `crm.accounts.index`
- **Action**: `Modules\CRM\Http\Controllers\AccountController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `tier`
  - `churn_risk`
  - `contact_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\CRM\Http\Resources\AccountResource`
  - `id`: `$this->id`
  - `account_number`: `$this->account_number`
  - `name`: `$contact?->company_name ?: $this->name`
  - `contact_id`: `$this->contact_id`
  - `contact`: `$contact !== null ? new ContactMasterDataResource($contact) : null`
  - `parent_account_id`: `$this->parent_account_id`
  - `owner_user_id`: `$this->owner_user_id`
  - `industry`: `$this->industry`
  - `tier`: `$this->tier`
  - `status`: `$this->status`
  - `annual_revenue`: `$this->annual_revenue`
  - `employee_count`: `$this->employee_count`
  - `website`: `$this->website`
  - `customer_health_index`: `(float) $this->customer_health_index`
  - `churn_risk`: `$this->churn_risk`
  - `lifecycle_stage`: `$this->lifecycle_stage`
  - `last_activity_at`: `$this->last_activity_at?->toIso8601String()`
  - `tags`: `$this->tags`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\CRM\Http\Resources\ContactMasterDataResource`**:
    - `id`: `$this->id`
    - `type`: `$this->type`
    - `company_name`: `$this->company_name`
    - `first_name`: `$this->first_name`
    - `last_name`: `$this->last_name`
    - `display_name`: `$this->company_name ?: trim("{$this->first_name} {$this->last_name}")`
    - `vat_number`: `$this->vat_number`
    - `fiscal_code`: `$this->fiscal_code`
    - `email`: `$this->email`
    - `phone`: `$this->phone`
    - `pec`: `$this->pec`
    - `sdi_code`: `$this->sdi_code`
    - `country`: `$this->country`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->has('tier'))`
  - Branch: `if ($request->has('churn_risk'))`
  - Branch: `if ($request->filled('contact_id'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/crm/accounts`

- **Route Name**: `crm.accounts.store`
- **Action**: `Modules\CRM\Http\Controllers\AccountController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CRM\Http\Requests\StoreAccountRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `['required_without:contact_id', 'nullable', 'string', 'max:200']`
    - `contact_id`: `['nullable', 'uuid', $this->tenantOwns('contacts')]`
    - `tier`: `['nullable', 'string', 'in:strategic,enterprise,mid_market,smb,standard']`
    - `industry`: `['nullable', 'string', 'max:100']`
    - `website`: `['nullable', 'string', 'max:255']`
    - `owner_user_id`: `['nullable', 'uuid', $this->tenantMember()]`
    - `parent_account_id`: `['nullable', 'uuid', $this->tenantOwns('crm_accounts')]`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\CRM\Http\Resources\AccountResource`
  - `id`: `$this->id`
  - `account_number`: `$this->account_number`
  - `name`: `$contact?->company_name ?: $this->name`
  - `contact_id`: `$this->contact_id`
  - `contact`: `$contact !== null ? new ContactMasterDataResource($contact) : null`
  - `parent_account_id`: `$this->parent_account_id`
  - `owner_user_id`: `$this->owner_user_id`
  - `industry`: `$this->industry`
  - `tier`: `$this->tier`
  - `status`: `$this->status`
  - `annual_revenue`: `$this->annual_revenue`
  - `employee_count`: `$this->employee_count`
  - `website`: `$this->website`
  - `customer_health_index`: `(float) $this->customer_health_index`
  - `churn_risk`: `$this->churn_risk`
  - `lifecycle_stage`: `$this->lifecycle_stage`
  - `last_activity_at`: `$this->last_activity_at?->toIso8601String()`
  - `tags`: `$this->tags`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\CRM\Http\Resources\ContactMasterDataResource`**:
    - `id`: `$this->id`
    - `type`: `$this->type`
    - `company_name`: `$this->company_name`
    - `first_name`: `$this->first_name`
    - `last_name`: `$this->last_name`
    - `display_name`: `$this->company_name ?: trim("{$this->first_name} {$this->last_name}")`
    - `vat_number`: `$this->vat_number`
    - `fiscal_code`: `$this->fiscal_code`
    - `email`: `$this->email`
    - `phone`: `$this->phone`
    - `pec`: `$this->pec`
    - `sdi_code`: `$this->sdi_code`
    - `country`: `$this->country`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'primaryContact'`
- **Service / Action Calls**: `$this->partyService->createAccount()`, `$this->tenantContext->getTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/crm/accounts/party-links`

- **Route Name**: `crm.accounts.party-links`
- **Action**: `Modules\CRM\Http\Controllers\AccountController@partyLinks`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `outcome`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `outcome`: `['nullable', 'string', 'in:linked,created,ambiguous,resolved']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $logs->getCollection()->map(fn(PartyLinkLog $log): array => ['id' => $log->id, 'account_id' => $log->account_id, 'outcome' => $log->outcome, 'matched_on' => $log->matched_on, 'contact_id' => $log->contact_id, 'candidate_contact_ids' => $log->candidate_contact_ids ?? [], 'note' => $log->note, 'updated_at' => $log->updated_at?->toIso8601String()])->values(), 'meta' => ['current_page' => $logs->currentPage(), 'total' => $logs->total()]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/crm/accounts/{account}`

- **Route Name**: `crm.accounts.show`
- **Action**: `Modules\CRM\Http\Controllers\AccountController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `account`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\CRM\Http\Resources\AccountResource`
  - `id`: `$this->id`
  - `account_number`: `$this->account_number`
  - `name`: `$contact?->company_name ?: $this->name`
  - `contact_id`: `$this->contact_id`
  - `contact`: `$contact !== null ? new ContactMasterDataResource($contact) : null`
  - `parent_account_id`: `$this->parent_account_id`
  - `owner_user_id`: `$this->owner_user_id`
  - `industry`: `$this->industry`
  - `tier`: `$this->tier`
  - `status`: `$this->status`
  - `annual_revenue`: `$this->annual_revenue`
  - `employee_count`: `$this->employee_count`
  - `website`: `$this->website`
  - `customer_health_index`: `(float) $this->customer_health_index`
  - `churn_risk`: `$this->churn_risk`
  - `lifecycle_stage`: `$this->lifecycle_stage`
  - `last_activity_at`: `$this->last_activity_at?->toIso8601String()`
  - `tags`: `$this->tags`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\CRM\Http\Resources\ContactMasterDataResource`**:
    - `id`: `$this->id`
    - `type`: `$this->type`
    - `company_name`: `$this->company_name`
    - `first_name`: `$this->first_name`
    - `last_name`: `$this->last_name`
    - `display_name`: `$this->company_name ?: trim("{$this->first_name} {$this->last_name}")`
    - `vat_number`: `$this->vat_number`
    - `fiscal_code`: `$this->fiscal_code`
    - `email`: `$this->email`
    - `phone`: `$this->phone`
    - `pec`: `$this->pec`
    - `sdi_code`: `$this->sdi_code`
    - `country`: `$this->country`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT|PATCH /api/v1/crm/accounts/{account}`

- **Route Name**: `crm.accounts.update`
- **Action**: `Modules\CRM\Http\Controllers\AccountController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `account`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CRM\Http\Requests\UpdateAccountRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `['sometimes', 'string', 'max:200']`
    - `contact_id`: `['sometimes', 'uuid', $this->tenantOwns('contacts')]`
    - `tier`: `['sometimes', 'nullable', 'string', 'in:strategic,enterprise,mid_market,smb,standard']`
    - `industry`: `['sometimes', 'nullable', 'string', 'max:100']`
    - `website`: `['sometimes', 'nullable', 'string', 'max:255']`
    - `status`: `['sometimes', 'string', 'in:prospect,active,inactive,churned']`
    - `annual_revenue`: `['sometimes', 'nullable', 'numeric', 'min:0']`
    - `employee_count`: `['sometimes', 'nullable', 'integer', 'min:0']`
    - `tags`: `['sometimes', 'nullable', 'array']`
    - `owner_user_id`: `['sometimes', 'nullable', 'uuid', $this->tenantMember()]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\CRM\Http\Resources\AccountResource`
  - `id`: `$this->id`
  - `account_number`: `$this->account_number`
  - `name`: `$contact?->company_name ?: $this->name`
  - `contact_id`: `$this->contact_id`
  - `contact`: `$contact !== null ? new ContactMasterDataResource($contact) : null`
  - `parent_account_id`: `$this->parent_account_id`
  - `owner_user_id`: `$this->owner_user_id`
  - `industry`: `$this->industry`
  - `tier`: `$this->tier`
  - `status`: `$this->status`
  - `annual_revenue`: `$this->annual_revenue`
  - `employee_count`: `$this->employee_count`
  - `website`: `$this->website`
  - `customer_health_index`: `(float) $this->customer_health_index`
  - `churn_risk`: `$this->churn_risk`
  - `lifecycle_stage`: `$this->lifecycle_stage`
  - `last_activity_at`: `$this->last_activity_at?->toIso8601String()`
  - `tags`: `$this->tags`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\CRM\Http\Resources\ContactMasterDataResource`**:
    - `id`: `$this->id`
    - `type`: `$this->type`
    - `company_name`: `$this->company_name`
    - `first_name`: `$this->first_name`
    - `last_name`: `$this->last_name`
    - `display_name`: `$this->company_name ?: trim("{$this->first_name} {$this->last_name}")`
    - `vat_number`: `$this->vat_number`
    - `fiscal_code`: `$this->fiscal_code`
    - `email`: `$this->email`
    - `phone`: `$this->phone`
    - `pec`: `$this->pec`
    - `sdi_code`: `$this->sdi_code`
    - `country`: `$this->country`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`, `$this->partyService->updateAccount()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/crm/accounts/{account}`

- **Route Name**: `crm.accounts.destroy`
- **Action**: `Modules\CRM\Http\Controllers\AccountController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `account`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 204, 401, 403, 404)
- **Inline Response**: `response()->json(null, 204)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/crm/accounts/{id}/health`

- **Route Name**: `crm.accounts.health`
- **Action**: `Modules\CRM\Http\Controllers\AccountController@health`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\CRM\Http\Resources\CustomerHealthProfileResource`
  - `id`: `$this->id`
  - `account_id`: `$this->account_id`
  - `activity_score`: `(float) $this->activity_score`
  - `engagement_score`: `(float) $this->engagement_score`
  - `revenue_score`: `(float) $this->revenue_score`
  - `risk_score`: `(float) $this->risk_score`
  - `churn_risk_indicator`: `$this->churn_risk_indicator`
  - `health_index`: `(float) $this->health_index`
  - `last_interaction_at`: `$this->last_interaction_at?->toIso8601String()`
  - `open_receivable_amount`: `(float) $this->open_receivable_amount`
  - `overdue_receivable_amount`: `(float) $this->overdue_receivable_amount`
  - `evaluation_metrics`: `$this->evaluation_metrics`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`, `$this->healthService->evaluateHealth()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/crm/accounts/{id}/territory`

- **Route Name**: `crm.accounts.territory`
- **Action**: `Modules\CRM\Http\Controllers\SalesTerritoryController@assignAccount`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CRM\Http\Requests\AssignAccountTerritoryRequest`
  - **Regole**:
    - `territory_id`: `['required', 'uuid', $this->ownRow('crm_territories')]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', SalesTerritory::class`
- **Service / Action Calls**: `$this->territories->assignManually()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/crm/activities`

- **Route Name**: `crm.activities.index`
- **Action**: `Modules\CRM\Http\Controllers\ActivityController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `type`
  - `status`
  - `assigned_user_id`
  - `related_type`
  - `related_id`
  - `overdue`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\CRM\Http\Resources\ActivityResource`
  - `id`: `$this->id`
  - `subject`: `$this->subject`
  - `type`: `$this->type`
  - `status`: `$this->status`
  - `priority`: `$this->priority`
  - `due_date`: `$this->due_date?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `reminder_at`: `$this->reminder_at?->toIso8601String()`
  - `reminder_sent_at`: `$this->reminder_sent_at?->toIso8601String()`
  - `assigned_user_id`: `$this->assigned_user_id`
  - `created_by_user_id`: `$this->created_by_user_id`
  - `related_type`: `$this->related_type`
  - `related_id`: `$this->related_id`
  - `duration_minutes`: `$this->duration_minutes`
  - `location`: `$this->location`
  - `outcome`: `$this->outcome`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->has('type'))`
  - Branch: `if ($request->has('status'))`
  - Branch: `if ($request->filled('assigned_user_id'))`
  - Branch: `if ($request->filled('related_type') && $request->filled('related_id'))`
  - Branch: `if ($request->boolean('overdue'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/crm/activities`

- **Route Name**: `crm.activities.store`
- **Action**: `Modules\CRM\Http\Controllers\ActivityController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `subject`
  - `type`
  - `priority` (default: `'medium'`)
  - `due_date`
  - `assigned_user_id`
  - `related_type`
  - `related_id`
  - `duration_minutes`
  - `location`
  - `notes`
  - `metadata` (default: `[]`)
  - `reminder_at`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CRM\Http\Requests\StoreActivityRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `subject`: `['required', 'string', 'max:200']`
    - `type`: `['required', 'string', 'in:task,call,meeting,note,email,follow_up']`
    - `priority`: `['nullable', 'string', 'in:low,medium,high,urgent']`
    - `due_date`: `['nullable', 'date']`
    - `reminder_at`: `['nullable', 'date']`
    - `assigned_user_id`: `['nullable', 'uuid', $this->tenantMember()]`
    - `related_type`: `['nullable', 'required_with:related_id', 'string', 'in:lead,account,contact,opportunity,campaign']`
    - `related_id`: `['nullable', 'required_with:related_type', 'uuid']`
    - `duration_minutes`: `['nullable', 'integer', 'min:1']`
    - `location`: `['nullable', 'string', 'max:255']`
    - `notes`: `['nullable', 'string']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\CRM\Http\Resources\ActivityResource`
  - `id`: `$this->id`
  - `subject`: `$this->subject`
  - `type`: `$this->type`
  - `status`: `$this->status`
  - `priority`: `$this->priority`
  - `due_date`: `$this->due_date?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `reminder_at`: `$this->reminder_at?->toIso8601String()`
  - `reminder_sent_at`: `$this->reminder_sent_at?->toIso8601String()`
  - `assigned_user_id`: `$this->assigned_user_id`
  - `created_by_user_id`: `$this->created_by_user_id`
  - `related_type`: `$this->related_type`
  - `related_id`: `$this->related_id`
  - `duration_minutes`: `$this->duration_minutes`
  - `location`: `$this->location`
  - `outcome`: `$this->outcome`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`, `$this->activityService->logActivity()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/crm/activities/timeline`

- **Route Name**: `crm.activities.timeline`
- **Action**: `Modules\CRM\Http\Controllers\ActivityController@timeline`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `include_related`
  - `related_type`
  - `related_id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `related_type`: `['required', 'string']`
  - `related_id`: `['required', 'uuid']`
  - `include_related`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\CRM\Http\Resources\ActivityResource`
  - `id`: `$this->id`
  - `subject`: `$this->subject`
  - `type`: `$this->type`
  - `status`: `$this->status`
  - `priority`: `$this->priority`
  - `due_date`: `$this->due_date?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `reminder_at`: `$this->reminder_at?->toIso8601String()`
  - `reminder_sent_at`: `$this->reminder_sent_at?->toIso8601String()`
  - `assigned_user_id`: `$this->assigned_user_id`
  - `created_by_user_id`: `$this->created_by_user_id`
  - `related_type`: `$this->related_type`
  - `related_id`: `$this->related_id`
  - `duration_minutes`: `$this->duration_minutes`
  - `location`: `$this->location`
  - `outcome`: `$this->outcome`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`, `$this->activityService->getUnifiedTimeline()`, `$this->activityService->getTimeline()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/crm/activities/{activity}`

- **Route Name**: `crm.activities.show`
- **Action**: `Modules\CRM\Http\Controllers\ActivityController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `activity`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\CRM\Http\Resources\ActivityResource`
  - `id`: `$this->id`
  - `subject`: `$this->subject`
  - `type`: `$this->type`
  - `status`: `$this->status`
  - `priority`: `$this->priority`
  - `due_date`: `$this->due_date?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `reminder_at`: `$this->reminder_at?->toIso8601String()`
  - `reminder_sent_at`: `$this->reminder_sent_at?->toIso8601String()`
  - `assigned_user_id`: `$this->assigned_user_id`
  - `created_by_user_id`: `$this->created_by_user_id`
  - `related_type`: `$this->related_type`
  - `related_id`: `$this->related_id`
  - `duration_minutes`: `$this->duration_minutes`
  - `location`: `$this->location`
  - `outcome`: `$this->outcome`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT|PATCH /api/v1/crm/activities/{activity}`

- **Route Name**: `crm.activities.update`
- **Action**: `Modules\CRM\Http\Controllers\ActivityController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `activity`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CRM\Http\Requests\UpdateActivityRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `subject`: `['sometimes', 'string', 'max:200']`
    - `priority`: `['sometimes', 'string', 'in:low,medium,high,urgent']`
    - `due_date`: `['sometimes', 'nullable', 'date']`
    - `reminder_at`: `['sometimes', 'nullable', 'date']`
    - `assigned_user_id`: `['sometimes', 'nullable', 'uuid', $this->tenantMember()]`
    - `notes`: `['sometimes', 'nullable', 'string']`
    - `location`: `['sometimes', 'nullable', 'string', 'max:255']`
    - `duration_minutes`: `['sometimes', 'nullable', 'integer', 'min:1']`
    - `status`: `['sometimes', 'string', 'in:pending,in_progress,cancelled']`

#### Response Schema (Status: 200, 401, 403, 404, 409, 422)
- **JsonResource**: `Modules\CRM\Http\Resources\ActivityResource`
  - `id`: `$this->id`
  - `subject`: `$this->subject`
  - `type`: `$this->type`
  - `status`: `$this->status`
  - `priority`: `$this->priority`
  - `due_date`: `$this->due_date?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `reminder_at`: `$this->reminder_at?->toIso8601String()`
  - `reminder_sent_at`: `$this->reminder_sent_at?->toIso8601String()`
  - `assigned_user_id`: `$this->assigned_user_id`
  - `created_by_user_id`: `$this->created_by_user_id`
  - `related_type`: `$this->related_type`
  - `related_id`: `$this->related_id`
  - `duration_minutes`: `$this->duration_minutes`
  - `location`: `$this->location`
  - `outcome`: `$this->outcome`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`, `$this->activityService->updateActivity()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (DomainException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/crm/activities/{id}/complete`

- **Route Name**: `crm.activities.complete`
- **Action**: `Modules\CRM\Http\Controllers\ActivityController@complete`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `outcome`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\CRM\Http\Resources\ActivityResource`
  - `id`: `$this->id`
  - `subject`: `$this->subject`
  - `type`: `$this->type`
  - `status`: `$this->status`
  - `priority`: `$this->priority`
  - `due_date`: `$this->due_date?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `reminder_at`: `$this->reminder_at?->toIso8601String()`
  - `reminder_sent_at`: `$this->reminder_sent_at?->toIso8601String()`
  - `assigned_user_id`: `$this->assigned_user_id`
  - `created_by_user_id`: `$this->created_by_user_id`
  - `related_type`: `$this->related_type`
  - `related_id`: `$this->related_id`
  - `duration_minutes`: `$this->duration_minutes`
  - `location`: `$this->location`
  - `outcome`: `$this->outcome`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`, `$this->activityService->completeActivity()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/crm/automation-enrollments/{id}/exit`

- **Route Name**: `crm.automation-enrollments.exit`
- **Action**: `Modules\CRM\Http\Controllers\AutomationSequenceController@exitEnrollment`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->automation->exit()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/crm/automation-enrollments/{id}/logs`

- **Route Name**: `crm.automation-enrollments.logs`
- **Action**: `Modules\CRM\Http\Controllers\AutomationSequenceController@logs`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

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

### `GET|HEAD /api/v1/crm/automation-sequences`

- **Route Name**: `crm.automation-sequences.index`
- **Action**: `Modules\CRM\Http\Controllers\AutomationSequenceController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['steps' => static fn($query) => $query->orderBy('position')]`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/crm/automation-sequences`

- **Route Name**: `crm.automation-sequences.store`
- **Action**: `Modules\CRM\Http\Controllers\AutomationSequenceController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CRM\Http\Requests\SaveAutomationSequenceRequest`
  - **Regole**:
    - `steps`: `['sometimes', 'array', 'max:50']`
    - `steps.*.step_type`: `['required', Rule::in(AutomationStep::Types)]`
    - `steps.*.delay_days`: `['required', 'integer', 'min:0', 'max:365']`
    - `steps.*.subject`: `['nullable', 'required_if:steps.*.step_type,email', 'string', 'max:200']`
    - `steps.*.body`: `['nullable', 'required_if:steps.*.step_type,email', 'string', 'max:20000']`

#### Response Schema (Status: 201, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: Sì (`DB::transaction`)
- **Policy / Authorize**: `'create', AutomationSequence::class`
- **Eager Loading (`with`/`load`)**: `['steps' => static fn($query) => $query->orderBy('position')]`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/crm/automation-sequences/run`

- **Route Name**: `crm.automation-sequences.run`
- **Action**: `Modules\CRM\Http\Controllers\AutomationSequenceController@run`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => ['handled' => $this->automation->processDue($this->tenantId())]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', AutomationSequence::class`
- **Service / Action Calls**: `$this->automation->processDue()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/crm/automation-sequences/{id}`

- **Route Name**: `crm.automation-sequences.show`
- **Action**: `Modules\CRM\Http\Controllers\AutomationSequenceController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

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

### `PUT /api/v1/crm/automation-sequences/{id}`

- **Route Name**: `crm.automation-sequences.update`
- **Action**: `Modules\CRM\Http\Controllers\AutomationSequenceController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CRM\Http\Requests\SaveAutomationSequenceRequest`
  - **Regole**:
    - `steps`: `['sometimes', 'array', 'max:50']`
    - `steps.*.step_type`: `['required', Rule::in(AutomationStep::Types)]`
    - `steps.*.delay_days`: `['required', 'integer', 'min:0', 'max:365']`
    - `steps.*.subject`: `['nullable', 'required_if:steps.*.step_type,email', 'string', 'max:200']`
    - `steps.*.body`: `['nullable', 'required_if:steps.*.step_type,email', 'string', 'max:20000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: Sì (`DB::transaction`)
- **Eager Loading (`with`/`load`)**: `['steps' => static fn($query) => $query->orderBy('position')]`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (array_key_exists('steps', $data))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/crm/automation-sequences/{id}`

- **Route Name**: `crm.automation-sequences.destroy`
- **Action**: `Modules\CRM\Http\Controllers\AutomationSequenceController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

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

### `POST /api/v1/crm/automation-sequences/{id}/enroll`

- **Route Name**: `crm.automation-sequences.enroll`
- **Action**: `Modules\CRM\Http\Controllers\AutomationSequenceController@enroll`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CRM\Http\Requests\EnrollAutomationRequest`
  - **Regole**:
    - `contact_id`: `['nullable', 'uuid', 'required_without:lead_id', 'prohibits:lead_id', $this->ownRow('contacts')]`
    - `lead_id`: `['nullable', 'uuid', 'required_without:contact_id', 'prohibits:contact_id', $this->ownRow('crm_leads')]`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->automation->enroll()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/crm/automation-sequences/{id}/enrollments`

- **Route Name**: `crm.automation-sequences.enrollments`
- **Action**: `Modules\CRM\Http\Controllers\AutomationSequenceController@enrollments`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `status`: `['nullable', 'string']`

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

### `GET|HEAD /api/v1/crm/campaigns`

- **Route Name**: `crm.campaigns.index`
- **Action**: `Modules\CRM\Http\Controllers\CampaignController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\CRM\Http\Resources\CampaignResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `status`: `$this->status`
  - `start_date`: `$this->start_date?->toDateString()`
  - `end_date`: `$this->end_date?->toDateString()`
  - `budgeted_cost`: `(float) $this->budgeted_cost`
  - `actual_cost`: `(float) $this->actual_cost`
  - `expected_revenue`: `(float) $this->expected_revenue`
  - `actual_revenue`: `(float) $this->actual_revenue`
  - `roi_percentage`: `$this->calculateRoi()`
  - `utm_source`: `$this->utm_source`
  - `utm_medium`: `$this->utm_medium`
  - `utm_campaign`: `$this->utm_campaign`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/crm/campaigns`

- **Route Name**: `crm.campaigns.store`
- **Action**: `Modules\CRM\Http\Controllers\CampaignController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CRM\Http\Requests\StoreCampaignRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `['required', 'string', 'max:200']`
    - `code`: `['nullable', 'string', 'max:50']`
    - `campaign_type_id`: `['nullable', 'uuid', $this->tenantOwns('crm_campaign_types')]`
    - `status`: `['nullable', 'string', 'in:planned,active,completed,cancelled']`
    - `start_date`: `['nullable', 'date']`
    - `end_date`: `['nullable', 'date', 'after_or_equal:start_date']`
    - `budgeted_cost`: `['nullable', 'numeric', 'min:0']`
    - `expected_revenue`: `['nullable', 'numeric', 'min:0']`
    - `utm_source`: `['nullable', 'string', 'max:100']`
    - `utm_medium`: `['nullable', 'string', 'max:100']`
    - `utm_campaign`: `['nullable', 'string', 'max:100']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\CRM\Http\Resources\CampaignResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `status`: `$this->status`
  - `start_date`: `$this->start_date?->toDateString()`
  - `end_date`: `$this->end_date?->toDateString()`
  - `budgeted_cost`: `(float) $this->budgeted_cost`
  - `actual_cost`: `(float) $this->actual_cost`
  - `expected_revenue`: `(float) $this->expected_revenue`
  - `actual_revenue`: `(float) $this->actual_revenue`
  - `roi_percentage`: `$this->calculateRoi()`
  - `utm_source`: `$this->utm_source`
  - `utm_medium`: `$this->utm_medium`
  - `utm_campaign`: `$this->utm_campaign`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`, `$this->campaignService->createCampaign()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/crm/campaigns/{campaign}`

- **Route Name**: `crm.campaigns.show`
- **Action**: `Modules\CRM\Http\Controllers\CampaignController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `campaign`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\CRM\Http\Resources\CampaignResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `status`: `$this->status`
  - `start_date`: `$this->start_date?->toDateString()`
  - `end_date`: `$this->end_date?->toDateString()`
  - `budgeted_cost`: `(float) $this->budgeted_cost`
  - `actual_cost`: `(float) $this->actual_cost`
  - `expected_revenue`: `(float) $this->expected_revenue`
  - `actual_revenue`: `(float) $this->actual_revenue`
  - `roi_percentage`: `$this->calculateRoi()`
  - `utm_source`: `$this->utm_source`
  - `utm_medium`: `$this->utm_medium`
  - `utm_campaign`: `$this->utm_campaign`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/crm/campaigns/{id}/members`

- **Route Name**: `crm.campaigns.members.index`
- **Action**: `Modules\CRM\Http\Controllers\CampaignMemberController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `status`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $members->getCollection()->map(fn(CampaignMember $member): array => $this->present($member))->values(), 'meta' => ['current_page' => $members->currentPage(), 'last_page' => $members->lastPage(), 'per_page' => $members->perPage(), 'total' => $members->total()]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/crm/campaigns/{id}/members`

- **Route Name**: `crm.campaigns.members.store`
- **Action**: `Modules\CRM\Http\Controllers\CampaignMemberController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `segment_id`
  - `contact_id`
  - `lead_id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CRM\Http\Requests\StoreCampaignMemberRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `contact_id`: `['nullable', 'uuid', 'required_without_all:lead_id,segment_id', 'prohibits:lead_id,segment_id', $this->tenantOwns('contacts')]`
    - `lead_id`: `['nullable', 'uuid', 'required_without_all:contact_id,segment_id', 'prohibits:contact_id,segment_id', $this->tenantOwns('crm_leads')]`
    - `segment_id`: `['nullable', 'uuid', 'required_without_all:contact_id,lead_id', 'prohibits:contact_id,lead_id', $this->tenantOwns('crm_segments')]`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **Inline Response**: `response()->json([...$this->audienceService->addSegment($campaign, $segment), 'member' => null], 201)`
- **Inline Response**: `response()->json(['added' => $member->wasRecentlyCreated ? 1 : 0, 'already_members' => $member->wasRecentlyCreated ? 0 : 1, 'member' => $this->present($member)], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`, `$this->audienceService->addSegment()`, `$this->audienceService->addMember()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled('segment_id'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/crm/campaigns/{id}/members/{memberId}`

- **Route Name**: `crm.campaigns.members.destroy`
- **Action**: `Modules\CRM\Http\Controllers\CampaignMemberController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`, `memberId`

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

### `GET|HEAD /api/v1/crm/campaigns/{id}/roi`

- **Route Name**: `crm.campaigns.roi`
- **Action**: `Modules\CRM\Http\Controllers\CampaignController@roi`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json($roiData)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`, `$this->campaignService->calculateROI()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/crm/campaigns/{id}/send`

- **Route Name**: `crm.campaigns.send`
- **Action**: `Modules\CRM\Http\Controllers\CampaignMemberController@send`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `subject`: `['required', 'string', 'max:200']`
  - `body`: `['required', 'string', 'max:20000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json($result)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->audienceService->send()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/crm/consents`

- **Route Name**: `crm.consents.index`
- **Action**: `Modules\CRM\Http\Controllers\ConsentController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `contact_id`
  - `lead_id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `contact_id`: `['nullable', 'uuid', 'required_without:lead_id']`
  - `lead_id`: `['nullable', 'uuid', 'required_without:contact_id']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['effective' => $this->consentService->summary(is_string($contactId) ? $contactId : null, is_string($leadId) ? $leadId : null), 'history' => $history->map(fn(Consent $consent): array => $this->present($consent))->values()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`, `$this->consentService->summary()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/crm/consents`

- **Route Name**: `crm.consents.store`
- **Action**: `Modules\CRM\Http\Controllers\ConsentController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CRM\Http\Requests\StoreConsentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `contact_id`: `['nullable', 'uuid', 'required_without:lead_id', 'prohibits:lead_id', $this->tenantOwns('contacts')]`
    - `lead_id`: `['nullable', 'uuid', 'required_without:contact_id', 'prohibits:contact_id', $this->tenantOwns('crm_leads')]`
    - `channel`: `['required', Rule::in(Consent::Channels)]`
    - `purpose`: `['required', Rule::in(Consent::Purposes)]`
    - `status`: `['required', Rule::in([Consent::Granted, Consent::Withdrawn])]`
    - `source`: `['required', Rule::in(Consent::Sources)]`
    - `captured_at`: `['nullable', 'date', 'before_or_equal:now']`
    - `evidence`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `response()->json($this->present($consent), 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->consentService->record()`, `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/crm/contact-merges`

- **Route Name**: `crm.contact-merges.index`
- **Action**: `Modules\CRM\Http\Controllers\DuplicateController@merges`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $merges->getCollection()->map(fn(ContactMerge $merge): array => $this->presentMerge($merge))->values(), 'meta' => ['current_page' => $merges->currentPage(), 'total' => $merges->total()]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/crm/contact-merges`

- **Route Name**: `crm.contact-merges.store`
- **Action**: `Modules\CRM\Http\Controllers\DuplicateController@merge`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `survivor_id`
  - `merged_id`
  - `fill_missing` (default: `true`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CRM\Http\Requests\MergeContactsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `survivor_id`: `['required', 'uuid', $this->tenantOwns('contacts')->whereNull('deleted_at')]`
    - `merged_id`: `['required', 'uuid', 'different:survivor_id', $this->tenantOwns('contacts')->whereNull('deleted_at')]`
    - `fill_missing`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 409, 422)
- **Inline Response**: `response()->json(['message' => $exception->getMessage()], 409)`
- **Inline Response**: `response()->json($this->presentMerge($merge), 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->mergeService->merge()`, `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (DomainException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/crm/contacts/{id}/interactions`

- **Route Name**: `crm.contacts.interactions.index`
- **Action**: `Modules\CRM\Http\Controllers\ContactInteractionController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `type`
  - `updated_since`
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `type`: `['nullable', 'string', 'in:' . implode(',', self::TYPES)]`
  - `updated_since`: `['nullable', 'date']`
  - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\CRM\Http\Resources\ActivityResource`
  - `id`: `$this->id`
  - `subject`: `$this->subject`
  - `type`: `$this->type`
  - `status`: `$this->status`
  - `priority`: `$this->priority`
  - `due_date`: `$this->due_date?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `reminder_at`: `$this->reminder_at?->toIso8601String()`
  - `reminder_sent_at`: `$this->reminder_sent_at?->toIso8601String()`
  - `assigned_user_id`: `$this->assigned_user_id`
  - `created_by_user_id`: `$this->created_by_user_id`
  - `related_type`: `$this->related_type`
  - `related_id`: `$this->related_id`
  - `duration_minutes`: `$this->duration_minutes`
  - `location`: `$this->location`
  - `outcome`: `$this->outcome`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled('type'))`
  - Branch: `if ($request->filled('updated_since'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/crm/contacts/{id}/interactions`

- **Route Name**: `crm.contacts.interactions.store`
- **Action**: `Modules\CRM\Http\Controllers\ContactInteractionController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `type`: `['required', 'string', 'in:' . implode(',', self::TYPES)]`
  - `subject`: `['required', 'string', 'max:200']`
  - `notes`: `['nullable', 'string']`
  - `outcome`: `['nullable', 'string', 'max:100']`
  - `duration_minutes`: `['nullable', 'integer', 'min:1']`
  - `location`: `['nullable', 'string', 'max:255']`
  - `occurred_at`: `['nullable', 'date']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\CRM\Http\Resources\ActivityResource`
  - `id`: `$this->id`
  - `subject`: `$this->subject`
  - `type`: `$this->type`
  - `status`: `$this->status`
  - `priority`: `$this->priority`
  - `due_date`: `$this->due_date?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `reminder_at`: `$this->reminder_at?->toIso8601String()`
  - `reminder_sent_at`: `$this->reminder_sent_at?->toIso8601String()`
  - `assigned_user_id`: `$this->assigned_user_id`
  - `created_by_user_id`: `$this->created_by_user_id`
  - `related_type`: `$this->related_type`
  - `related_id`: `$this->related_id`
  - `duration_minutes`: `$this->duration_minutes`
  - `location`: `$this->location`
  - `outcome`: `$this->outcome`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`, `$this->activityService->logActivity()`, `$this->activityService->completeActivity()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!empty($data['occurred_at']))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/crm/customers/{id}/360`

- **Route Name**: `crm.customers.360`
- **Action**: `Modules\CRM\Http\Controllers\Customer360Controller@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\CRM\Http\Resources\Customer360Resource`
  - `account`: `$this->resource['account']`
  - `health`: `$this->resource['health']`
  - `kpis`: `$this->resource['kpis']`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->service->summary()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/crm/customers/{id}/timeline`

- **Route Name**: `crm.customers.timeline`
- **Action**: `Modules\CRM\Http\Controllers\Customer360Controller@timeline`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CRM\Http\Requests\CustomerTimelineRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `types`: `['nullable', 'array']`
    - `types.*`: `['string', Rule::in(Customer360Service::TIMELINE_TYPES)]`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`
    - `limit`: `['nullable', 'integer', 'min:1', 'max:200']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => array_map(fn(array $event): array => [...$event, 'label' => __('customer_360.timeline.' . $event['type'])], $events)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->service->timeline()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/crm/deal-registrations`

- **Route Name**: `crm.deal-registrations.index`
- **Action**: `Modules\CRM\Http\Controllers\DealRegistrationController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `status`: `['nullable', 'string']`
  - `partner_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'partner:id,name'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/crm/deal-registrations`

- **Route Name**: `crm.deal-registrations.store`
- **Action**: `Modules\CRM\Http\Controllers\DealRegistrationController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CRM\Http\Requests\SubmitDealRegistrationRequest`
  - **Regole**:
    - `partner_id`: `['required', 'uuid', $this->ownRow('crm_partners')]`
    - `opportunity_id`: `['nullable', 'uuid', $this->ownRow('crm_opportunities')]`
    - `customer_name`: `['required', 'string', 'max:200']`
    - `expected_amount`: `['nullable', 'numeric', 'min:0', 'max:9999999999999']`
    - `currency`: `['sometimes', 'string', 'size:3']`
    - `registered_on`: `['sometimes', 'date_format:Y-m-d']`
    - `expires_on`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:registered_on']`

#### Response Schema (Status: 201, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', DealRegistration::class`
- **Service / Action Calls**: `$this->registrations->submit()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/crm/deal-registrations/expire`

- **Route Name**: `crm.deal-registrations.expire`
- **Action**: `Modules\CRM\Http\Controllers\DealRegistrationController@expire`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => ['expired' => $this->registrations->expireOverdue($this->tenantId())]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', DealRegistration::class`
- **Service / Action Calls**: `$this->registrations->expireOverdue()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/crm/deal-registrations/{id}`

- **Route Name**: `crm.deal-registrations.show`
- **Action**: `Modules\CRM\Http\Controllers\DealRegistrationController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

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

### `POST /api/v1/crm/deal-registrations/{id}/approve`

- **Route Name**: `crm.deal-registrations.approve`
- **Action**: `Modules\CRM\Http\Controllers\DealRegistrationController@approve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->registrations->approve()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/crm/deal-registrations/{id}/reject`

- **Route Name**: `crm.deal-registrations.reject`
- **Action**: `Modules\CRM\Http\Controllers\DealRegistrationController@reject`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CRM\Http\Requests\DecisionReasonRequest`
  - **Regole**:
    - `reason`: `['required', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->registrations->reject()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/crm/deal-registrations/{id}/won`

- **Route Name**: `crm.deal-registrations.won`
- **Action**: `Modules\CRM\Http\Controllers\DealRegistrationController@won`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->registrations->markWon()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/crm/discount-thresholds`

- **Route Name**: `crm.discount-thresholds.index`
- **Action**: `Modules\CRM\Http\Controllers\DiscountThresholdController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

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

### `POST /api/v1/crm/discount-thresholds`

- **Route Name**: `crm.discount-thresholds.store`
- **Action**: `Modules\CRM\Http\Controllers\DiscountThresholdController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CRM\Http\Requests\SaveDiscountThresholdRequest`
  - **Regole**:
    - `__raw__`: `$unique = Rule::unique('crm_discount_thresholds', 'from_discount_percent')->where('tenant_id', (string) app(TenantContext::class)->getTenantId())->whereNull('deleted_at');
return $this->forMethod(['from_discount_percent' => ['required', 'numeric', 'min:0', 'max:100', $this->isMethod('PUT') ? $unique->ignore($this->route('id')) : $unique], 'approver_role' => ['required', Rule::in(DiscountThreshold::ApproverRoles)]]);`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/crm/discount-thresholds/{id}`

- **Route Name**: `crm.discount-thresholds.show`
- **Action**: `Modules\CRM\Http\Controllers\DiscountThresholdController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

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

### `PUT /api/v1/crm/discount-thresholds/{id}`

- **Route Name**: `crm.discount-thresholds.update`
- **Action**: `Modules\CRM\Http\Controllers\DiscountThresholdController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CRM\Http\Requests\SaveDiscountThresholdRequest`
  - **Regole**:
    - `__raw__`: `$unique = Rule::unique('crm_discount_thresholds', 'from_discount_percent')->where('tenant_id', (string) app(TenantContext::class)->getTenantId())->whereNull('deleted_at');
return $this->forMethod(['from_discount_percent' => ['required', 'numeric', 'min:0', 'max:100', $this->isMethod('PUT') ? $unique->ignore($this->route('id')) : $unique], 'approver_role' => ['required', Rule::in(DiscountThreshold::ApproverRoles)]]);`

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

### `DELETE /api/v1/crm/discount-thresholds/{id}`

- **Route Name**: `crm.discount-thresholds.destroy`
- **Action**: `Modules\CRM\Http\Controllers\DiscountThresholdController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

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

### `GET|HEAD /api/v1/crm/duplicates`

- **Route Name**: `crm.duplicates.index`
- **Action**: `Modules\CRM\Http\Controllers\DuplicateController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `entity`: `['nullable', 'in:contacts,leads']`
  - `vat_number`: `['nullable', 'string', 'max:30']`
  - `fiscal_code`: `['nullable', 'string', 'max:16']`
  - `email`: `['nullable', 'string', 'max:255']`
  - `phone`: `['nullable', 'string', 'max:50']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['entity' => $entity, 'mode' => 'matches', 'data' => array_map(fn(array $match): array => ['matched_on' => $match['matched_on'], 'records' => [$this->present($match['record'])]], $matches)])`
- **Inline Response**: `response()->json(['entity' => $entity, 'mode' => 'groups', 'data' => array_map(fn(array $group): array => ['matched_on' => $group['matched_on'], 'records' => array_map(fn(Contact|Lead $record): array => $this->present($record), $group['records'])], $groups)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`, `$this->finder->leadMatches()`, `$this->finder->contactMatches()`, `$this->finder->leadGroups()`, `$this->finder->contactGroups()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->hasAny(['status', 'lead_id', 'match_type']) || !$request->hasAny(['entity', 'vat_number', 'fiscal_code', 'email', 'phone']) && LeadDuplicateCandidate::query()->where('tenant_id', $tenantId)->exists())`
  - Branch: `if ($candidate !== [])`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/crm/duplicates/{id}/dismiss`

- **Route Name**: `crm.duplicates.dismiss`
- **Action**: `Modules\CRM\Http\Controllers\LeadDuplicateController@dismiss`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\CRM\Http\Resources\LeadDuplicateCandidateResource`
  - `id`: `$this->id`
  - `lead`: `$this->lead instanceof Lead ? new LeadResource($this->lead) : null`
  - `candidate`: `['type' => $this->candidateType(), 'id' => $this->candidateId(), 'summary' => $this->candidateSummary()]`
  - `match_type`: `$this->match_type`
  - `confidence`: `round((float) $this->confidence, 4)`
  - `status`: `$this->status`
  - `resolved_by`: `$this->resolved_by`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\CRM\Http\Resources\LeadResource`**:
    - `id`: `$this->id`
    - `first_name`: `$this->first_name`
    - `last_name`: `$this->last_name`
    - `full_name`: `$this->full_name`
    - `company_name`: `$this->company_name`
    - `title`: `$this->title`
    - `email`: `$this->email`
    - `phone`: `$this->phone`
    - `website`: `$this->website`
    - `country`: `$this->country`
    - `status`: `$this->status`
    - `score`: `$this->score`
    - `rating`: `$this->rating`
    - `rating_label`: `LeadScoringService::labelFor($this->rating)`
    - `score_breakdown`: `$this->score_breakdown['items'] ?? $this->score_breakdown ?? []`
    - `score_model`: `$this->score_breakdown['model'] ?? null`
    - `score_calculated_at`: `$this->score_calculated_at?->toIso8601String()`
    - `scored_at`: `($this->scored_at ?? $this->score_calculated_at)?->toIso8601String()`
    - `assigned_user_id`: `$this->assigned_user_id`
    - `assigned_at`: `$this->assigned_at?->toIso8601String()`
    - `duplicate_of_id`: `$this->duplicate_of_id`
    - `vat_number`: `$this->vat_number`
    - `phone_e164`: `$this->phone_e164`
    - `industry`: `$this->industry`
    - `region`: `$this->region`
    - `state_region`: `$this->state_region ?? $this->region`
    - `product_line`: `$this->product_line`
    - `company_size`: `$this->company_size`
    - `employee_count`: `$this->employee_count ?? $this->company_size`
    - `estimated_revenue`: `$this->estimated_revenue`
    - `annual_revenue_estimate`: `$this->annual_revenue_estimate ?? $this->estimated_revenue`
    - `last_activity_at`: `$this->last_activity_at?->toIso8601String()`
    - `merged_into_lead_id`: `$this->merged_into_lead_id`
    - `email_opens`: `$this->email_opens`
    - `catalog_downloads`: `$this->catalog_downloads`
    - `site_visits`: `$this->site_visits`
    - `estimated_budget`: `$this->estimated_budget`
    - `lead_source`: `$this->leadSource ? ['id' => $this->leadSource->id, 'code' => $this->leadSource->code, 'name' => $this->leadSource->name] : null`
    - `converted_at`: `$this->converted_at?->toIso8601String()`
    - `converted_account_id`: `$this->converted_account_id`
    - `converted_contact_id`: `$this->converted_contact_id`
    - `converted_opportunity_id`: `$this->converted_opportunity_id`
    - `tags`: `$this->tags`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $candidate`
- **Eager Loading (`with`/`load`)**: `['lead', 'candidateLead', 'contact', 'account']`
- **Service / Action Calls**: `$this->merger->dismissCandidate()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (DuplicateResolutionException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/crm/duplicates/{id}/merge`

- **Route Name**: `crm.duplicates.merge`
- **Action**: `Modules\CRM\Http\Controllers\LeadDuplicateController@merge`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `survivor`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CRM\Http\Requests\MergeLeadDuplicateRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `survivor`: `['required', 'string', Rule::in(['lead', 'candidate'])]`
    - `field_choices`: `['nullable', 'array']`
    - `field_choices.*`: `['string', Rule::in(['lead', 'candidate'])]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\CRM\Http\Resources\LeadResource`
  - `id`: `$this->id`
  - `first_name`: `$this->first_name`
  - `last_name`: `$this->last_name`
  - `full_name`: `$this->full_name`
  - `company_name`: `$this->company_name`
  - `title`: `$this->title`
  - `email`: `$this->email`
  - `phone`: `$this->phone`
  - `website`: `$this->website`
  - `country`: `$this->country`
  - `status`: `$this->status`
  - `score`: `$this->score`
  - `rating`: `$this->rating`
  - `rating_label`: `LeadScoringService::labelFor($this->rating)`
  - `score_breakdown`: `$this->score_breakdown['items'] ?? $this->score_breakdown ?? []`
  - `score_model`: `$this->score_breakdown['model'] ?? null`
  - `score_calculated_at`: `$this->score_calculated_at?->toIso8601String()`
  - `scored_at`: `($this->scored_at ?? $this->score_calculated_at)?->toIso8601String()`
  - `assigned_user_id`: `$this->assigned_user_id`
  - `assigned_at`: `$this->assigned_at?->toIso8601String()`
  - `duplicate_of_id`: `$this->duplicate_of_id`
  - `vat_number`: `$this->vat_number`
  - `phone_e164`: `$this->phone_e164`
  - `industry`: `$this->industry`
  - `region`: `$this->region`
  - `state_region`: `$this->state_region ?? $this->region`
  - `product_line`: `$this->product_line`
  - `company_size`: `$this->company_size`
  - `employee_count`: `$this->employee_count ?? $this->company_size`
  - `estimated_revenue`: `$this->estimated_revenue`
  - `annual_revenue_estimate`: `$this->annual_revenue_estimate ?? $this->estimated_revenue`
  - `last_activity_at`: `$this->last_activity_at?->toIso8601String()`
  - `merged_into_lead_id`: `$this->merged_into_lead_id`
  - `email_opens`: `$this->email_opens`
  - `catalog_downloads`: `$this->catalog_downloads`
  - `site_visits`: `$this->site_visits`
  - `estimated_budget`: `$this->estimated_budget`
  - `lead_source`: `$this->leadSource ? ['id' => $this->leadSource->id, 'code' => $this->leadSource->code, 'name' => $this->leadSource->name] : null`
  - `converted_at`: `$this->converted_at?->toIso8601String()`
  - `converted_account_id`: `$this->converted_account_id`
  - `converted_contact_id`: `$this->converted_contact_id`
  - `converted_opportunity_id`: `$this->converted_opportunity_id`
  - `tags`: `$this->tags`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $candidate`
- **Service / Action Calls**: `$this->merger->mergeCandidate()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (DuplicateResolutionException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/crm/forecasts`

- **Route Name**: `crm.forecasts.index`
- **Action**: `Modules\CRM\Http\Controllers\ForecastController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `period`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\CRM\Http\Resources\ForecastResource`
  - `id`: `$this->id`
  - `period`: `$this->period`
  - `user_id`: `$this->user_id`
  - `currency`: `$this->currency`
  - `pipeline_amount`: `(float) $this->pipeline_amount`
  - `best_case_amount`: `(float) $this->best_case_amount`
  - `commit_amount`: `(float) $this->commit_amount`
  - `closed_amount`: `(float) $this->closed_amount`
  - `weighted_amount`: `(float) $this->weighted_amount`
  - `quota_amount`: `(float) $this->quota_amount`
  - `attainment_percent`: `(float) $this->attainment_percent`
  - `status`: `$this->status`
  - `workflow_instance_id`: `$this->workflow_instance_id`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->has('period'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/crm/forecasts/dashboard`

- **Route Name**: `crm.forecasts.dashboard`
- **Action**: `Modules\CRM\Http\Controllers\SalesForecastDashboardController@forecast`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CRM\Http\Requests\SalesDashboardRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `granularity`: `['nullable', 'string', 'in:month,quarter']`
    - `year`: `['nullable', 'integer', 'between:2000,2100']`
    - `quarter`: `['nullable', 'integer', 'between:1,4']`
    - `month`: `['nullable', 'integer', 'between:1,12']`
    - `pipeline_id`: `['nullable', 'uuid', $this->tenantOwns('crm_pipelines')]`
    - `owner_user_id`: `['nullable', 'uuid', $this->tenantMember()]`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`
    - `forecast_category`: `['nullable', 'string', 'in:pipeline,best_case,commit,closed,omitted']`
    - `search`: `['nullable', 'string', 'max:100']`
    - `per_column`: `['nullable', 'integer', 'between:1,500']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json($this->dashboard->dashboard((string) $this->tenantContext->getTenantId(), $request->validated()))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->dashboard->dashboard()`, `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/crm/forecasts/generate`

- **Route Name**: `crm.forecasts.generate`
- **Action**: `Modules\CRM\Http\Controllers\ForecastController@generate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `period`
  - `user_id`
  - `currency` (default: `'EUR'`)
  - `quota_amount` (default: `0.0`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CRM\Http\Requests\GenerateForecastRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `period`: `['required', 'string', 'max:20']`
    - `user_id`: `['nullable', 'uuid', $this->tenantMember()]`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `quota_amount`: `['nullable', 'numeric', 'min:0']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\CRM\Http\Resources\ForecastResource`
  - `id`: `$this->id`
  - `period`: `$this->period`
  - `user_id`: `$this->user_id`
  - `currency`: `$this->currency`
  - `pipeline_amount`: `(float) $this->pipeline_amount`
  - `best_case_amount`: `(float) $this->best_case_amount`
  - `commit_amount`: `(float) $this->commit_amount`
  - `closed_amount`: `(float) $this->closed_amount`
  - `weighted_amount`: `(float) $this->weighted_amount`
  - `quota_amount`: `(float) $this->quota_amount`
  - `attainment_percent`: `(float) $this->attainment_percent`
  - `status`: `$this->status`
  - `workflow_instance_id`: `$this->workflow_instance_id`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`, `$this->forecastService->generateForecast()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/crm/forecasts/{id}/lock`

- **Route Name**: `crm.forecasts.lock`
- **Action**: `Modules\CRM\Http\Controllers\ForecastController@lock`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\CRM\Http\Resources\ForecastResource`
  - `id`: `$this->id`
  - `period`: `$this->period`
  - `user_id`: `$this->user_id`
  - `currency`: `$this->currency`
  - `pipeline_amount`: `(float) $this->pipeline_amount`
  - `best_case_amount`: `(float) $this->best_case_amount`
  - `commit_amount`: `(float) $this->commit_amount`
  - `closed_amount`: `(float) $this->closed_amount`
  - `weighted_amount`: `(float) $this->weighted_amount`
  - `quota_amount`: `(float) $this->quota_amount`
  - `attainment_percent`: `(float) $this->attainment_percent`
  - `status`: `$this->status`
  - `workflow_instance_id`: `$this->workflow_instance_id`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`, `$this->forecastService->lockForecast()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/crm/lead-routing-rules`

- **Route Name**: `crm.lead-routing-rules.index`
- **Action**: `Modules\CRM\Http\Controllers\LeadRoutingRuleController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\CRM\Http\Resources\LeadRoutingRuleResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `priority`: `$this->priority`
  - `conditions`: `['countries' => $conditions['countries'] ?? [], 'regions' => $conditions['regions'] ?? [], 'product_lines' => $conditions['product_lines'] ?? [], 'employee_min' => $conditions['employee_min'] ?? null, 'employee_max' => $conditions['employee_max'] ?? null, 'ratings' => $conditions['ratings'] ?? []]`
  - `strategy`: `$this->strategy`
  - `assignee_user_ids`: `$this->assigneeIds()`
  - `is_default`: `$this->is_default`
  - `is_active`: `$this->is_active`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', LeadRoutingRule::class`
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($this->isRoutingRulesRoute($request))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/crm/lead-routing-rules`

- **Route Name**: `crm.lead-routing-rules.store`
- **Action**: `Modules\CRM\Http\Controllers\LeadRoutingRuleController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 201, 401, 403)
- **JsonResource**: `Modules\CRM\Http\Resources\LeadRoutingRuleResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `priority`: `$this->priority`
  - `conditions`: `['countries' => $conditions['countries'] ?? [], 'regions' => $conditions['regions'] ?? [], 'product_lines' => $conditions['product_lines'] ?? [], 'employee_min' => $conditions['employee_min'] ?? null, 'employee_max' => $conditions['employee_max'] ?? null, 'ratings' => $conditions['ratings'] ?? []]`
  - `strategy`: `$this->strategy`
  - `assignee_user_ids`: `$this->assigneeIds()`
  - `is_default`: `$this->is_default`
  - `is_active`: `$this->is_active`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', LeadRoutingRule::class`
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($this->isRoutingRulesRoute($request))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT|PATCH /api/v1/crm/lead-routing-rules/{lead_routing_rule}`

- **Route Name**: `crm.lead-routing-rules.update`
- **Action**: `Modules\CRM\Http\Controllers\LeadRoutingRuleController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `lead_routing_rule`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\CRM\Http\Resources\LeadRoutingRuleResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `priority`: `$this->priority`
  - `conditions`: `['countries' => $conditions['countries'] ?? [], 'regions' => $conditions['regions'] ?? [], 'product_lines' => $conditions['product_lines'] ?? [], 'employee_min' => $conditions['employee_min'] ?? null, 'employee_max' => $conditions['employee_max'] ?? null, 'ratings' => $conditions['ratings'] ?? []]`
  - `strategy`: `$this->strategy`
  - `assignee_user_ids`: `$this->assigneeIds()`
  - `is_default`: `$this->is_default`
  - `is_active`: `$this->is_active`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $rule`
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($this->isRoutingRulesRoute($request))`
  - Branch: `if ($request->has('conditions'))`
  - Branch: `if (array_key_exists('assignee_user_ids', $data))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/crm/lead-routing-rules/{lead_routing_rule}`

- **Route Name**: `crm.lead-routing-rules.destroy`
- **Action**: `Modules\CRM\Http\Controllers\LeadRoutingRuleController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `lead_routing_rule`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 204, 401, 403, 404)
- **Inline Response**: `response()->json(null, 204)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $rule`
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($this->isRoutingRulesRoute($request))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/crm/lead-scoring-rules`

- **Route Name**: `crm.lead-scoring-rules.index`
- **Action**: `Modules\CRM\Http\Controllers\LeadScoringController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $rules->map(fn(LeadScoringRule $rule): array => $this->present($rule))->values()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/crm/lead-scoring-rules`

- **Route Name**: `crm.lead-scoring-rules.store`
- **Action**: `Modules\CRM\Http\Controllers\LeadScoringController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `sequence` (default: `10`)
  - `is_active` (default: `true`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CRM\Http\Requests\SaveLeadScoringRuleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `[$required, 'string', 'max:150']`
    - `rule_type`: `[$required, Rule::in([LeadScoringRule::TypeField, LeadScoringRule::TypeActivity])]`
    - `field`: `[$type === LeadScoringRule::TypeField && $creating ? 'required' : 'nullable', Rule::in(LeadScoringRule::Fields)]`
    - `operator`: `[$type === LeadScoringRule::TypeField && $creating ? 'required' : 'nullable', Rule::in(LeadScoringRule::Operators)]`
    - `value`: `['nullable', 'string', 'max:255']`
    - `activity_type`: `['nullable', 'string', 'in:task,call,meeting,note,email,follow_up']`
    - `activity_status`: `['nullable', 'string', 'in:pending,in_progress,completed,cancelled']`
    - `points`: `[$required, 'integer', 'between:-100,100']`
    - `max_points`: `['nullable', 'integer', 'between:0,100']`
    - `sequence`: `['nullable', 'integer', 'min:0']`
    - `is_active`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `response()->json($this->present($rule), 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/crm/lead-scoring-rules/recalculate`

- **Route Name**: `crm.lead-scoring-rules.recalculate`
- **Action**: `Modules\CRM\Http\Controllers\LeadScoringController@recalculate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `lead_id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `lead_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['recalculated' => 1])`
- **Inline Response**: `response()->json(['recalculated' => $this->scoringService->recalculateTenant($tenantId)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`, `$this->scoringService->recalculate()`, `$this->scoringService->recalculateTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled('lead_id'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT|PATCH /api/v1/crm/lead-scoring-rules/{id}`

- **Route Name**: `crm.lead-scoring-rules.update`
- **Action**: `Modules\CRM\Http\Controllers\LeadScoringController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CRM\Http\Requests\SaveLeadScoringRuleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `[$required, 'string', 'max:150']`
    - `rule_type`: `[$required, Rule::in([LeadScoringRule::TypeField, LeadScoringRule::TypeActivity])]`
    - `field`: `[$type === LeadScoringRule::TypeField && $creating ? 'required' : 'nullable', Rule::in(LeadScoringRule::Fields)]`
    - `operator`: `[$type === LeadScoringRule::TypeField && $creating ? 'required' : 'nullable', Rule::in(LeadScoringRule::Operators)]`
    - `value`: `['nullable', 'string', 'max:255']`
    - `activity_type`: `['nullable', 'string', 'in:task,call,meeting,note,email,follow_up']`
    - `activity_status`: `['nullable', 'string', 'in:pending,in_progress,completed,cancelled']`
    - `points`: `[$required, 'integer', 'between:-100,100']`
    - `max_points`: `['nullable', 'integer', 'between:0,100']`
    - `sequence`: `['nullable', 'integer', 'min:0']`
    - `is_active`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json($this->present($rule))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/crm/lead-scoring-rules/{id}`

- **Route Name**: `crm.lead-scoring-rules.destroy`
- **Action**: `Modules\CRM\Http\Controllers\LeadScoringController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 204, 401, 403, 404)
- **Inline Response**: `response()->json(null, 204)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/crm/lead-settings`

- **Route Name**: `crm.lead-settings.show`
- **Action**: `Modules\CRM\Http\Controllers\LeadSettingController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\CRM\Http\Resources\LeadSettingResource`
  - `warm_threshold`: `(int) $this->warm_threshold`
  - `hot_threshold`: `(int) $this->hot_threshold`
  - `auto_qualify_threshold`: `(int) $this->auto_qualify_threshold`
  - `dedup_mode`: `$this->dedup_mode`
  - `dedup_levenshtein_max`: `(int) $this->dedup_levenshtein_max`
  - `dedup_similarity_min`: `(float) $this->dedup_similarity_min`
  - `default_country`: `$this->default_country`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $settings`
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/crm/lead-settings`

- **Route Name**: `crm.lead-settings.update`
- **Action**: `Modules\CRM\Http\Controllers\LeadSettingController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CRM\Http\Requests\UpdateLeadSettingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `warm_threshold`: `['sometimes', 'integer', 'between:0,100']`
    - `hot_threshold`: `['sometimes', 'integer', 'between:0,100']`
    - `auto_qualify_threshold`: `['sometimes', 'integer', 'between:0,101']`
    - `dedup_mode`: `['sometimes', 'string', Rule::in(LeadSetting::DEDUP_MODES)]`
    - `dedup_levenshtein_max`: `['sometimes', 'integer', 'between:0,10']`
    - `dedup_similarity_min`: `['sometimes', 'numeric', 'between:0.5,1']`
    - `default_country`: `['sometimes', 'string', 'size:2', 'alpha']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\CRM\Http\Resources\LeadSettingResource`
  - `warm_threshold`: `(int) $this->warm_threshold`
  - `hot_threshold`: `(int) $this->hot_threshold`
  - `auto_qualify_threshold`: `(int) $this->auto_qualify_threshold`
  - `dedup_mode`: `$this->dedup_mode`
  - `dedup_levenshtein_max`: `(int) $this->dedup_levenshtein_max`
  - `dedup_similarity_min`: `(float) $this->dedup_similarity_min`
  - `default_country`: `$this->default_country`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $settings`
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (isset($data['default_country']))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/crm/lead-sources`

- **Route Name**: `crm.lead-sources.index`
- **Action**: `Modules\CRM\Http\Controllers\LeadSourceController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\CRM\Http\Resources\LeadSourceResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `type`: `$this->type ?? 'manual'`
  - `is_active`: `$this->is_active`
  - `allowed_origins`: `$this->allowed_origins ?? []`
  - `field_mapping`: `$this->field_mapping ?? (object) []`
  - `default_product_line`: `$this->default_product_line`
  - `webhook_url`: `route('crm.webhooks.leads.store', ['sourceId' => $this->id])`
  - `events_webhook_url`: `route('crm.webhooks.leads.events', ['sourceId' => $this->id])`
  - `api_key_prefix`: `$this->api_key_prefix`
  - `has_webhook_secret`: `!empty($this->getRawOriginal('webhook_secret'))`
  - `last_received_at`: `$this->last_received_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', LeadSource::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/crm/lead-sources`

- **Route Name**: `crm.lead-sources.store`
- **Action**: `Modules\CRM\Http\Controllers\LeadSourceController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CRM\Http\Requests\StoreLeadSourceRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$required, 'string', 'max:50', 'regex:/^[A-Za-z0-9_.-]+$/', Rule::unique('crm_lead_sources', 'code')->where('tenant_id', $tenantId)->ignore(is_string($sourceId) ? $sourceId : null)]`
    - `name`: `[$required, 'string', 'max:100']`
    - `type`: `[$isUpdate ? 'sometimes' : 'nullable', 'string', Rule::in(LeadSource::TYPES)]`
    - `is_active`: `['sometimes', 'boolean']`
    - `allowed_origins`: `['nullable', 'array', 'max:20']`
    - `allowed_origins.*`: `['string', 'max:255', 'regex:/^https?:\/\/[^\s\/]+$/i']`
    - `field_mapping`: `['nullable', 'array', 'max:100']`
    - `field_mapping.*`: `['string', 'max:100']`
    - `default_product_line`: `['nullable', 'string', 'max:100']`

#### Response Schema (Status: 201, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', LeadSource::class`
- **Service / Action Calls**: `$this->credentials->rotate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/crm/lead-sources/{id}`

- **Route Name**: `crm.lead-sources.show`
- **Action**: `Modules\CRM\Http\Controllers\LeadSourceController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\CRM\Http\Resources\LeadSourceResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `type`: `$this->type ?? 'manual'`
  - `is_active`: `$this->is_active`
  - `allowed_origins`: `$this->allowed_origins ?? []`
  - `field_mapping`: `$this->field_mapping ?? (object) []`
  - `default_product_line`: `$this->default_product_line`
  - `webhook_url`: `route('crm.webhooks.leads.store', ['sourceId' => $this->id])`
  - `events_webhook_url`: `route('crm.webhooks.leads.events', ['sourceId' => $this->id])`
  - `api_key_prefix`: `$this->api_key_prefix`
  - `has_webhook_secret`: `!empty($this->getRawOriginal('webhook_secret'))`
  - `last_received_at`: `$this->last_received_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $source`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/crm/lead-sources/{id}`

- **Route Name**: `crm.lead-sources.update`
- **Action**: `Modules\CRM\Http\Controllers\LeadSourceController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CRM\Http\Requests\StoreLeadSourceRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$required, 'string', 'max:50', 'regex:/^[A-Za-z0-9_.-]+$/', Rule::unique('crm_lead_sources', 'code')->where('tenant_id', $tenantId)->ignore(is_string($sourceId) ? $sourceId : null)]`
    - `name`: `[$required, 'string', 'max:100']`
    - `type`: `[$isUpdate ? 'sometimes' : 'nullable', 'string', Rule::in(LeadSource::TYPES)]`
    - `is_active`: `['sometimes', 'boolean']`
    - `allowed_origins`: `['nullable', 'array', 'max:20']`
    - `allowed_origins.*`: `['string', 'max:255', 'regex:/^https?:\/\/[^\s\/]+$/i']`
    - `field_mapping`: `['nullable', 'array', 'max:100']`
    - `field_mapping.*`: `['string', 'max:100']`
    - `default_product_line`: `['nullable', 'string', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\CRM\Http\Resources\LeadSourceResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `type`: `$this->type ?? 'manual'`
  - `is_active`: `$this->is_active`
  - `allowed_origins`: `$this->allowed_origins ?? []`
  - `field_mapping`: `$this->field_mapping ?? (object) []`
  - `default_product_line`: `$this->default_product_line`
  - `webhook_url`: `route('crm.webhooks.leads.store', ['sourceId' => $this->id])`
  - `events_webhook_url`: `route('crm.webhooks.leads.events', ['sourceId' => $this->id])`
  - `api_key_prefix`: `$this->api_key_prefix`
  - `has_webhook_secret`: `!empty($this->getRawOriginal('webhook_secret'))`
  - `last_received_at`: `$this->last_received_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $source`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/crm/lead-sources/{id}`

- **Route Name**: `crm.lead-sources.destroy`
- **Action**: `Modules\CRM\Http\Controllers\LeadSourceController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 204, 401, 403, 404)
- **Inline Response**: `response()->json(null, 204)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $source`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/crm/lead-sources/{id}/rotate-secret`

- **Route Name**: `crm.lead-sources.rotate-secret`
- **Action**: `Modules\CRM\Http\Controllers\LeadSourceController@rotateSecret`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CRM\Http\Requests\RotateLeadSourceSecretRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `rotate`: `['nullable', 'string', Rule::in(['both', 'webhook_secret', 'api_key'])]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $source`
- **Service / Action Calls**: `$this->credentials->rotate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/crm/lead-webhooks`

- **Route Name**: `crm.lead-webhooks.index`
- **Action**: `Modules\CRM\Http\Controllers\LeadWebhookEndpointController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $endpoints->map(fn(LeadWebhookEndpoint $e): array => $this->present($e))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/crm/lead-webhooks`

- **Route Name**: `crm.lead-webhooks.store`
- **Action**: `Modules\CRM\Http\Controllers\LeadWebhookEndpointController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `name`: `['required', 'string', 'max:150']`
  - `provider`: `['nullable', 'in:generic,wordpress,webflow,meta_ads,linkedin']`
  - `lead_source_id`: `['nullable', 'uuid']`
  - `duplicate_strategy`: `['nullable', 'in:merge,notify,create']`
  - `field_map`: `['nullable', 'array']`
  - `field_map.*`: `['string']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `response()->json($this->present($endpoint) + ['secret' => $secret], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/crm/lead-webhooks/{id}/rotate-secret`

- **Route Name**: `crm.lead-webhooks.rotate`
- **Action**: `Modules\CRM\Http\Controllers\LeadWebhookEndpointController@rotateSecret`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json($this->present($endpoint) + ['secret' => $secret])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/crm/lead-webhooks/{lead_webhook}`

- **Route Name**: `crm.lead-webhooks.destroy`
- **Action**: `Modules\CRM\Http\Controllers\LeadWebhookEndpointController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `lead_webhook`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 204, 401, 403, 404)
- **Inline Response**: `response()->json(null, 204)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/crm/leads`

- **Route Name**: `crm.leads.index`
- **Action**: `Modules\CRM\Http\Controllers\LeadController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `status`
  - `rating`
  - `search`
  - `assigned_user_id`
  - `source`
  - `min_score`
  - `sort` (default: `'-score'`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\CRM\Http\Resources\LeadResource`
  - `id`: `$this->id`
  - `first_name`: `$this->first_name`
  - `last_name`: `$this->last_name`
  - `full_name`: `$this->full_name`
  - `company_name`: `$this->company_name`
  - `title`: `$this->title`
  - `email`: `$this->email`
  - `phone`: `$this->phone`
  - `website`: `$this->website`
  - `country`: `$this->country`
  - `status`: `$this->status`
  - `score`: `$this->score`
  - `rating`: `$this->rating`
  - `rating_label`: `LeadScoringService::labelFor($this->rating)`
  - `score_breakdown`: `$this->score_breakdown['items'] ?? $this->score_breakdown ?? []`
  - `score_model`: `$this->score_breakdown['model'] ?? null`
  - `score_calculated_at`: `$this->score_calculated_at?->toIso8601String()`
  - `scored_at`: `($this->scored_at ?? $this->score_calculated_at)?->toIso8601String()`
  - `assigned_user_id`: `$this->assigned_user_id`
  - `assigned_at`: `$this->assigned_at?->toIso8601String()`
  - `duplicate_of_id`: `$this->duplicate_of_id`
  - `vat_number`: `$this->vat_number`
  - `phone_e164`: `$this->phone_e164`
  - `industry`: `$this->industry`
  - `region`: `$this->region`
  - `state_region`: `$this->state_region ?? $this->region`
  - `product_line`: `$this->product_line`
  - `company_size`: `$this->company_size`
  - `employee_count`: `$this->employee_count ?? $this->company_size`
  - `estimated_revenue`: `$this->estimated_revenue`
  - `annual_revenue_estimate`: `$this->annual_revenue_estimate ?? $this->estimated_revenue`
  - `last_activity_at`: `$this->last_activity_at?->toIso8601String()`
  - `merged_into_lead_id`: `$this->merged_into_lead_id`
  - `email_opens`: `$this->email_opens`
  - `catalog_downloads`: `$this->catalog_downloads`
  - `site_visits`: `$this->site_visits`
  - `estimated_budget`: `$this->estimated_budget`
  - `lead_source`: `$this->leadSource ? ['id' => $this->leadSource->id, 'code' => $this->leadSource->code, 'name' => $this->leadSource->name] : null`
  - `converted_at`: `$this->converted_at?->toIso8601String()`
  - `converted_account_id`: `$this->converted_account_id`
  - `converted_contact_id`: `$this->converted_contact_id`
  - `converted_opportunity_id`: `$this->converted_opportunity_id`
  - `tags`: `$this->tags`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'leadSource'`
- **Service / Action Calls**: `$this->tenantContext->getTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->has('status'))`
  - Branch: `if ($request->has('rating'))`
  - Branch: `if ($request->filled('search'))`
  - Branch: `if ($request->filled('assigned_user_id'))`
  - Branch: `if ($request->filled('source'))`
  - Branch: `if (Str::isUuid($source))`
  - Branch: `if ($request->filled('min_score') && is_numeric($request->query('min_score')))`
  - Branch: `match ($sort) => 'score'`
  - Branch: `match ($sort) => 'created_at'`
  - Branch: `match ($sort) => '-created_at'`
  - Branch: `match ($sort) => default`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/crm/leads`

- **Route Name**: `crm.leads.store`
- **Action**: `Modules\CRM\Http\Controllers\LeadController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `first_name`
  - `last_name`
  - `company_name`
  - `email`
  - `phone`
  - `title`
  - `website`
  - `country` (default: `'IT'`)
  - `lead_source_code`
  - `campaign_id`
  - `assigned_user_id`
  - `estimated_budget`
  - `tags` (default: `[]`)
  - `custom_fields` (default: `[]`)
  - `vat_number`
  - `industry`
  - `region`
  - `product_line`
  - `company_size`
  - `estimated_revenue`
  - `duplicate_strategy`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CRM\Http\Requests\StoreLeadRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `first_name`: `['nullable', 'string', 'max:100']`
    - `last_name`: `['nullable', 'string', 'max:100']`
    - `company_name`: `['nullable', 'string', 'max:200']`
    - `title`: `['nullable', 'string', 'max:100']`
    - `email`: `['nullable', 'email', 'max:150']`
    - `phone`: `['nullable', 'string', 'max:50']`
    - `website`: `['nullable', 'string', 'max:255']`
    - `country`: `['nullable', 'string', 'size:2']`
    - `lead_source_code`: `['nullable', 'string', 'max:50']`
    - `campaign_id`: `['nullable', 'uuid', $this->tenantOwns('crm_campaigns')]`
    - `assigned_user_id`: `['nullable', 'uuid', $this->tenantMember()]`
    - `estimated_budget`: `['nullable', 'numeric', 'min:0']`
    - `tags`: `['nullable', 'array']`
    - `custom_fields`: `['nullable', 'array']`
    - `vat_number`: `['nullable', 'string', 'max:30']`
    - `industry`: `['nullable', 'string', 'max:100']`
    - `region`: `['nullable', 'string', 'max:100']`
    - `product_line`: `['nullable', 'string', 'max:100']`
    - `company_size`: `['nullable', 'integer', 'min:0']`
    - `estimated_revenue`: `['nullable', 'numeric', 'min:0']`
    - `duplicate_strategy`: `['nullable', 'in:merge,notify,create']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\CRM\Http\Resources\LeadResource`
  - `id`: `$this->id`
  - `first_name`: `$this->first_name`
  - `last_name`: `$this->last_name`
  - `full_name`: `$this->full_name`
  - `company_name`: `$this->company_name`
  - `title`: `$this->title`
  - `email`: `$this->email`
  - `phone`: `$this->phone`
  - `website`: `$this->website`
  - `country`: `$this->country`
  - `status`: `$this->status`
  - `score`: `$this->score`
  - `rating`: `$this->rating`
  - `rating_label`: `LeadScoringService::labelFor($this->rating)`
  - `score_breakdown`: `$this->score_breakdown['items'] ?? $this->score_breakdown ?? []`
  - `score_model`: `$this->score_breakdown['model'] ?? null`
  - `score_calculated_at`: `$this->score_calculated_at?->toIso8601String()`
  - `scored_at`: `($this->scored_at ?? $this->score_calculated_at)?->toIso8601String()`
  - `assigned_user_id`: `$this->assigned_user_id`
  - `assigned_at`: `$this->assigned_at?->toIso8601String()`
  - `duplicate_of_id`: `$this->duplicate_of_id`
  - `vat_number`: `$this->vat_number`
  - `phone_e164`: `$this->phone_e164`
  - `industry`: `$this->industry`
  - `region`: `$this->region`
  - `state_region`: `$this->state_region ?? $this->region`
  - `product_line`: `$this->product_line`
  - `company_size`: `$this->company_size`
  - `employee_count`: `$this->employee_count ?? $this->company_size`
  - `estimated_revenue`: `$this->estimated_revenue`
  - `annual_revenue_estimate`: `$this->annual_revenue_estimate ?? $this->estimated_revenue`
  - `last_activity_at`: `$this->last_activity_at?->toIso8601String()`
  - `merged_into_lead_id`: `$this->merged_into_lead_id`
  - `email_opens`: `$this->email_opens`
  - `catalog_downloads`: `$this->catalog_downloads`
  - `site_visits`: `$this->site_visits`
  - `estimated_budget`: `$this->estimated_budget`
  - `lead_source`: `$this->leadSource ? ['id' => $this->leadSource->id, 'code' => $this->leadSource->code, 'name' => $this->leadSource->name] : null`
  - `converted_at`: `$this->converted_at?->toIso8601String()`
  - `converted_account_id`: `$this->converted_account_id`
  - `converted_contact_id`: `$this->converted_contact_id`
  - `converted_opportunity_id`: `$this->converted_opportunity_id`
  - `tags`: `$this->tags`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`, `$this->leadService->captureLeadWithOutcome()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/crm/leads/duplicates`

- **Route Name**: `crm.leads.duplicates`
- **Action**: `Modules\CRM\Http\Controllers\LeadController@detectDuplicates`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`, `App\Http\Middleware\MarkDeprecated:/api/v1/crm/duplicates?entity=leads`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `email`
  - `phone`
  - `company_name`
  - `vat_number`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\CRM\Http\Resources\LeadResource`
  - `id`: `$this->id`
  - `first_name`: `$this->first_name`
  - `last_name`: `$this->last_name`
  - `full_name`: `$this->full_name`
  - `company_name`: `$this->company_name`
  - `title`: `$this->title`
  - `email`: `$this->email`
  - `phone`: `$this->phone`
  - `website`: `$this->website`
  - `country`: `$this->country`
  - `status`: `$this->status`
  - `score`: `$this->score`
  - `rating`: `$this->rating`
  - `rating_label`: `LeadScoringService::labelFor($this->rating)`
  - `score_breakdown`: `$this->score_breakdown['items'] ?? $this->score_breakdown ?? []`
  - `score_model`: `$this->score_breakdown['model'] ?? null`
  - `score_calculated_at`: `$this->score_calculated_at?->toIso8601String()`
  - `scored_at`: `($this->scored_at ?? $this->score_calculated_at)?->toIso8601String()`
  - `assigned_user_id`: `$this->assigned_user_id`
  - `assigned_at`: `$this->assigned_at?->toIso8601String()`
  - `duplicate_of_id`: `$this->duplicate_of_id`
  - `vat_number`: `$this->vat_number`
  - `phone_e164`: `$this->phone_e164`
  - `industry`: `$this->industry`
  - `region`: `$this->region`
  - `state_region`: `$this->state_region ?? $this->region`
  - `product_line`: `$this->product_line`
  - `company_size`: `$this->company_size`
  - `employee_count`: `$this->employee_count ?? $this->company_size`
  - `estimated_revenue`: `$this->estimated_revenue`
  - `annual_revenue_estimate`: `$this->annual_revenue_estimate ?? $this->estimated_revenue`
  - `last_activity_at`: `$this->last_activity_at?->toIso8601String()`
  - `merged_into_lead_id`: `$this->merged_into_lead_id`
  - `email_opens`: `$this->email_opens`
  - `catalog_downloads`: `$this->catalog_downloads`
  - `site_visits`: `$this->site_visits`
  - `estimated_budget`: `$this->estimated_budget`
  - `lead_source`: `$this->leadSource ? ['id' => $this->leadSource->id, 'code' => $this->leadSource->code, 'name' => $this->leadSource->name] : null`
  - `converted_at`: `$this->converted_at?->toIso8601String()`
  - `converted_account_id`: `$this->converted_account_id`
  - `converted_contact_id`: `$this->converted_contact_id`
  - `converted_opportunity_id`: `$this->converted_opportunity_id`
  - `tags`: `$this->tags`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`, `$this->leadService->detectDuplicates()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/crm/leads/{id}/behavior`

- **Route Name**: `crm.leads.behavior`
- **Action**: `Modules\CRM\Http\Controllers\LeadController@behavior`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `event`: `['required', 'in:email_open,catalog_download,site_visit']`
  - `count`: `['nullable', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\CRM\Http\Resources\LeadResource`
  - `id`: `$this->id`
  - `first_name`: `$this->first_name`
  - `last_name`: `$this->last_name`
  - `full_name`: `$this->full_name`
  - `company_name`: `$this->company_name`
  - `title`: `$this->title`
  - `email`: `$this->email`
  - `phone`: `$this->phone`
  - `website`: `$this->website`
  - `country`: `$this->country`
  - `status`: `$this->status`
  - `score`: `$this->score`
  - `rating`: `$this->rating`
  - `rating_label`: `LeadScoringService::labelFor($this->rating)`
  - `score_breakdown`: `$this->score_breakdown['items'] ?? $this->score_breakdown ?? []`
  - `score_model`: `$this->score_breakdown['model'] ?? null`
  - `score_calculated_at`: `$this->score_calculated_at?->toIso8601String()`
  - `scored_at`: `($this->scored_at ?? $this->score_calculated_at)?->toIso8601String()`
  - `assigned_user_id`: `$this->assigned_user_id`
  - `assigned_at`: `$this->assigned_at?->toIso8601String()`
  - `duplicate_of_id`: `$this->duplicate_of_id`
  - `vat_number`: `$this->vat_number`
  - `phone_e164`: `$this->phone_e164`
  - `industry`: `$this->industry`
  - `region`: `$this->region`
  - `state_region`: `$this->state_region ?? $this->region`
  - `product_line`: `$this->product_line`
  - `company_size`: `$this->company_size`
  - `employee_count`: `$this->employee_count ?? $this->company_size`
  - `estimated_revenue`: `$this->estimated_revenue`
  - `annual_revenue_estimate`: `$this->annual_revenue_estimate ?? $this->estimated_revenue`
  - `last_activity_at`: `$this->last_activity_at?->toIso8601String()`
  - `merged_into_lead_id`: `$this->merged_into_lead_id`
  - `email_opens`: `$this->email_opens`
  - `catalog_downloads`: `$this->catalog_downloads`
  - `site_visits`: `$this->site_visits`
  - `estimated_budget`: `$this->estimated_budget`
  - `lead_source`: `$this->leadSource ? ['id' => $this->leadSource->id, 'code' => $this->leadSource->code, 'name' => $this->leadSource->name] : null`
  - `converted_at`: `$this->converted_at?->toIso8601String()`
  - `converted_account_id`: `$this->converted_account_id`
  - `converted_contact_id`: `$this->converted_contact_id`
  - `converted_opportunity_id`: `$this->converted_opportunity_id`
  - `tags`: `$this->tags`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`, `$this->leadService->recordBehavior()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/crm/leads/{id}/convert`

- **Route Name**: `crm.leads.convert`
- **Action**: `Modules\CRM\Http\Controllers\LeadController@convert`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `existing_account_id`
  - `new_account_name`
  - `account_tier` (default: `'standard'`)
  - `contact_role` (default: `'decision_maker'`)
  - `create_opportunity` (default: `true`)
  - `opportunity_name`
  - `opportunity_amount`
  - `expected_close_date`
  - `owner_user_id`
  - `existing_contact_id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CRM\Http\Requests\ConvertLeadRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `existing_account_id`: `['nullable', 'uuid', $this->tenantOwns('crm_accounts')]`
    - `existing_contact_id`: `['nullable', 'uuid', $this->tenantOwns('contacts')]`
    - `new_account_name`: `['nullable', 'string', 'max:200']`
    - `account_tier`: `['nullable', 'string', 'in:strategic,enterprise,mid_market,smb,standard']`
    - `contact_role`: `['nullable', 'string', 'in:decision_maker,influencer,champion,evaluator,blocker,economic_buyer,technical_buyer']`
    - `create_opportunity`: `['nullable', 'boolean']`
    - `opportunity_name`: `['nullable', 'string', 'max:200']`
    - `opportunity_amount`: `['nullable', 'numeric', 'min:0']`
    - `expected_close_date`: `['nullable', 'date']`
    - `owner_user_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 404, 409, 422)
- **JsonResource**: `Modules\CRM\Http\Resources\AccountResource`
  - `id`: `$this->id`
  - `account_number`: `$this->account_number`
  - `name`: `$contact?->company_name ?: $this->name`
  - `contact_id`: `$this->contact_id`
  - `contact`: `$contact !== null ? new ContactMasterDataResource($contact) : null`
  - `parent_account_id`: `$this->parent_account_id`
  - `owner_user_id`: `$this->owner_user_id`
  - `industry`: `$this->industry`
  - `tier`: `$this->tier`
  - `status`: `$this->status`
  - `annual_revenue`: `$this->annual_revenue`
  - `employee_count`: `$this->employee_count`
  - `website`: `$this->website`
  - `customer_health_index`: `(float) $this->customer_health_index`
  - `churn_risk`: `$this->churn_risk`
  - `lifecycle_stage`: `$this->lifecycle_stage`
  - `last_activity_at`: `$this->last_activity_at?->toIso8601String()`
  - `tags`: `$this->tags`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\CRM\Http\Resources\ContactMasterDataResource`**:
    - `id`: `$this->id`
    - `type`: `$this->type`
    - `company_name`: `$this->company_name`
    - `first_name`: `$this->first_name`
    - `last_name`: `$this->last_name`
    - `display_name`: `$this->company_name ?: trim("{$this->first_name} {$this->last_name}")`
    - `vat_number`: `$this->vat_number`
    - `fiscal_code`: `$this->fiscal_code`
    - `email`: `$this->email`
    - `phone`: `$this->phone`
    - `pec`: `$this->pec`
    - `sdi_code`: `$this->sdi_code`
    - `country`: `$this->country`
- **JsonResource**: `Modules\CRM\Http\Resources\ContactMasterDataResource`
  - `id`: `$this->id`
  - `type`: `$this->type`
  - `company_name`: `$this->company_name`
  - `first_name`: `$this->first_name`
  - `last_name`: `$this->last_name`
  - `display_name`: `$this->company_name ?: trim("{$this->first_name} {$this->last_name}")`
  - `vat_number`: `$this->vat_number`
  - `fiscal_code`: `$this->fiscal_code`
  - `email`: `$this->email`
  - `phone`: `$this->phone`
  - `pec`: `$this->pec`
  - `sdi_code`: `$this->sdi_code`
  - `country`: `$this->country`
- **JsonResource**: `Modules\CRM\Http\Resources\OpportunityResource`
  - `id`: `$this->id`
  - `opportunity_number`: `$this->opportunity_number`
  - `name`: `$this->name`
  - `amount`: `(float) $this->amount`
  - `weighted_amount`: `(float) $this->expected_revenue`
  - `expected_revenue`: `(float) $this->expected_revenue`
  - `currency`: `$this->currency`
  - `probability`: `(float) $this->probability`
  - `forecast_category`: `$this->forecast_category`
  - `expected_close_date`: `$this->expected_close_date?->toDateString()`
  - `actual_close_date`: `$this->actual_close_date?->toDateString()`
  - `status`: `$this->status`
  - `win_loss_reason`: `$this->win_loss_reason`
  - `loss_reason_code`: `$this->loss_reason_code`
  - `loss_notes`: `$this->loss_notes`
  - `notes`: `$this->notes`
  - `notes_updated_at`: `$this->notes_updated_at?->toIso8601String()`
  - `pipeline_id`: `$this->pipeline_id`
  - `stage_id`: `$this->stage_id`
  - `board_position`: `(int) $this->board_position`
  - `owner_user_id`: `$this->owner_user_id`
  - `owner`: `$this->relationLoaded('owner') && $owner !== null ? ['id' => (string) $owner->getKey(), 'name' => $owner->name] : null`
  - `competitor`: `$this->competitor`
  - `discount_percentage`: `(float) $this->discount_percentage`
  - `approval_status`: `$this->approval_status`
  - `workflow_instance_id`: `$this->workflow_instance_id`
  - `account`: `$this->account ? ['id' => $this->account->id, 'name' => $this->account->name, 'tier' => $this->account->tier] : null`
  - `stage`: `$this->stage ? ['id' => $this->stage->id, 'code' => $this->stage->code, 'name' => $stage?->label(), 'default_probability' => (float) $stage?->default_probability, 'is_won' => (bool) $this->stage->is_won, 'is_lost' => (bool) $this->stage->is_lost] : null`
  - `sales_quote_id`: `$this->sales_quote_id`
  - `project_id`: `$this->project_id`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'primaryContact'`
- **Service / Action Calls**: `$this->tenantContext->getTenant()`, `$this->leadService->convertLead()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (LeadAlreadyConvertedException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/crm/leads/{id}/disqualify`

- **Route Name**: `crm.leads.disqualify`
- **Action**: `Modules\CRM\Http\Controllers\LeadController@disqualify`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `reason`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `reason`: `['required', 'string']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\CRM\Http\Resources\LeadResource`
  - `id`: `$this->id`
  - `first_name`: `$this->first_name`
  - `last_name`: `$this->last_name`
  - `full_name`: `$this->full_name`
  - `company_name`: `$this->company_name`
  - `title`: `$this->title`
  - `email`: `$this->email`
  - `phone`: `$this->phone`
  - `website`: `$this->website`
  - `country`: `$this->country`
  - `status`: `$this->status`
  - `score`: `$this->score`
  - `rating`: `$this->rating`
  - `rating_label`: `LeadScoringService::labelFor($this->rating)`
  - `score_breakdown`: `$this->score_breakdown['items'] ?? $this->score_breakdown ?? []`
  - `score_model`: `$this->score_breakdown['model'] ?? null`
  - `score_calculated_at`: `$this->score_calculated_at?->toIso8601String()`
  - `scored_at`: `($this->scored_at ?? $this->score_calculated_at)?->toIso8601String()`
  - `assigned_user_id`: `$this->assigned_user_id`
  - `assigned_at`: `$this->assigned_at?->toIso8601String()`
  - `duplicate_of_id`: `$this->duplicate_of_id`
  - `vat_number`: `$this->vat_number`
  - `phone_e164`: `$this->phone_e164`
  - `industry`: `$this->industry`
  - `region`: `$this->region`
  - `state_region`: `$this->state_region ?? $this->region`
  - `product_line`: `$this->product_line`
  - `company_size`: `$this->company_size`
  - `employee_count`: `$this->employee_count ?? $this->company_size`
  - `estimated_revenue`: `$this->estimated_revenue`
  - `annual_revenue_estimate`: `$this->annual_revenue_estimate ?? $this->estimated_revenue`
  - `last_activity_at`: `$this->last_activity_at?->toIso8601String()`
  - `merged_into_lead_id`: `$this->merged_into_lead_id`
  - `email_opens`: `$this->email_opens`
  - `catalog_downloads`: `$this->catalog_downloads`
  - `site_visits`: `$this->site_visits`
  - `estimated_budget`: `$this->estimated_budget`
  - `lead_source`: `$this->leadSource ? ['id' => $this->leadSource->id, 'code' => $this->leadSource->code, 'name' => $this->leadSource->name] : null`
  - `converted_at`: `$this->converted_at?->toIso8601String()`
  - `converted_account_id`: `$this->converted_account_id`
  - `converted_contact_id`: `$this->converted_contact_id`
  - `converted_opportunity_id`: `$this->converted_opportunity_id`
  - `tags`: `$this->tags`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`, `$this->leadService->disqualifyLead()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/crm/leads/{id}/events`

- **Route Name**: `crm.leads.events.index`
- **Action**: `Modules\CRM\Http\Controllers\LeadActivityEventController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `type`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\CRM\Http\Resources\LeadActivityEventResource`
  - `id`: `$this->id`
  - `lead_id`: `$this->lead_id`
  - `type`: `$this->type`
  - `occurred_at`: `$this->occurred_at?->toIso8601String()`
  - `metadata`: `$this->metadata`
  - `external_id`: `$this->external_id`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $lead`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled('type'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/crm/leads/{id}/events`

- **Route Name**: `crm.leads.events.store`
- **Action**: `Modules\CRM\Http\Controllers\LeadActivityEventController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `occurred_at`
  - `metadata`
  - `type`
  - `external_id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CRM\Http\Requests\StoreLeadActivityEventRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `type`: `['required', 'string', Rule::in(LeadActivityEvent::TYPES)]`
    - `occurred_at`: `['nullable', 'date', 'before_or_equal:+5 minutes']`
    - `metadata`: `['nullable', 'array']`
    - `external_id`: `['nullable', 'string', 'max:191']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\CRM\Http\Resources\LeadActivityEventResource`
  - `id`: `$this->id`
  - `lead_id`: `$this->lead_id`
  - `type`: `$this->type`
  - `occurred_at`: `$this->occurred_at?->toIso8601String()`
  - `metadata`: `$this->metadata`
  - `external_id`: `$this->external_id`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $lead`
- **Service / Action Calls**: `$this->events->record()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/crm/leads/{id}/merge`

- **Route Name**: `crm.leads.merge`
- **Action**: `Modules\CRM\Http\Controllers\LeadController@merge`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `duplicate_id`: `['required', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\CRM\Http\Resources\LeadResource`
  - `id`: `$this->id`
  - `first_name`: `$this->first_name`
  - `last_name`: `$this->last_name`
  - `full_name`: `$this->full_name`
  - `company_name`: `$this->company_name`
  - `title`: `$this->title`
  - `email`: `$this->email`
  - `phone`: `$this->phone`
  - `website`: `$this->website`
  - `country`: `$this->country`
  - `status`: `$this->status`
  - `score`: `$this->score`
  - `rating`: `$this->rating`
  - `rating_label`: `LeadScoringService::labelFor($this->rating)`
  - `score_breakdown`: `$this->score_breakdown['items'] ?? $this->score_breakdown ?? []`
  - `score_model`: `$this->score_breakdown['model'] ?? null`
  - `score_calculated_at`: `$this->score_calculated_at?->toIso8601String()`
  - `scored_at`: `($this->scored_at ?? $this->score_calculated_at)?->toIso8601String()`
  - `assigned_user_id`: `$this->assigned_user_id`
  - `assigned_at`: `$this->assigned_at?->toIso8601String()`
  - `duplicate_of_id`: `$this->duplicate_of_id`
  - `vat_number`: `$this->vat_number`
  - `phone_e164`: `$this->phone_e164`
  - `industry`: `$this->industry`
  - `region`: `$this->region`
  - `state_region`: `$this->state_region ?? $this->region`
  - `product_line`: `$this->product_line`
  - `company_size`: `$this->company_size`
  - `employee_count`: `$this->employee_count ?? $this->company_size`
  - `estimated_revenue`: `$this->estimated_revenue`
  - `annual_revenue_estimate`: `$this->annual_revenue_estimate ?? $this->estimated_revenue`
  - `last_activity_at`: `$this->last_activity_at?->toIso8601String()`
  - `merged_into_lead_id`: `$this->merged_into_lead_id`
  - `email_opens`: `$this->email_opens`
  - `catalog_downloads`: `$this->catalog_downloads`
  - `site_visits`: `$this->site_visits`
  - `estimated_budget`: `$this->estimated_budget`
  - `lead_source`: `$this->leadSource ? ['id' => $this->leadSource->id, 'code' => $this->leadSource->code, 'name' => $this->leadSource->name] : null`
  - `converted_at`: `$this->converted_at?->toIso8601String()`
  - `converted_account_id`: `$this->converted_account_id`
  - `converted_contact_id`: `$this->converted_contact_id`
  - `converted_opportunity_id`: `$this->converted_opportunity_id`
  - `tags`: `$this->tags`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`, `$this->leadService->mergeLeads()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/crm/leads/{id}/qualify`

- **Route Name**: `crm.leads.qualify`
- **Action**: `Modules\CRM\Http\Controllers\LeadController@qualify`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\CRM\Http\Resources\LeadResource`
  - `id`: `$this->id`
  - `first_name`: `$this->first_name`
  - `last_name`: `$this->last_name`
  - `full_name`: `$this->full_name`
  - `company_name`: `$this->company_name`
  - `title`: `$this->title`
  - `email`: `$this->email`
  - `phone`: `$this->phone`
  - `website`: `$this->website`
  - `country`: `$this->country`
  - `status`: `$this->status`
  - `score`: `$this->score`
  - `rating`: `$this->rating`
  - `rating_label`: `LeadScoringService::labelFor($this->rating)`
  - `score_breakdown`: `$this->score_breakdown['items'] ?? $this->score_breakdown ?? []`
  - `score_model`: `$this->score_breakdown['model'] ?? null`
  - `score_calculated_at`: `$this->score_calculated_at?->toIso8601String()`
  - `scored_at`: `($this->scored_at ?? $this->score_calculated_at)?->toIso8601String()`
  - `assigned_user_id`: `$this->assigned_user_id`
  - `assigned_at`: `$this->assigned_at?->toIso8601String()`
  - `duplicate_of_id`: `$this->duplicate_of_id`
  - `vat_number`: `$this->vat_number`
  - `phone_e164`: `$this->phone_e164`
  - `industry`: `$this->industry`
  - `region`: `$this->region`
  - `state_region`: `$this->state_region ?? $this->region`
  - `product_line`: `$this->product_line`
  - `company_size`: `$this->company_size`
  - `employee_count`: `$this->employee_count ?? $this->company_size`
  - `estimated_revenue`: `$this->estimated_revenue`
  - `annual_revenue_estimate`: `$this->annual_revenue_estimate ?? $this->estimated_revenue`
  - `last_activity_at`: `$this->last_activity_at?->toIso8601String()`
  - `merged_into_lead_id`: `$this->merged_into_lead_id`
  - `email_opens`: `$this->email_opens`
  - `catalog_downloads`: `$this->catalog_downloads`
  - `site_visits`: `$this->site_visits`
  - `estimated_budget`: `$this->estimated_budget`
  - `lead_source`: `$this->leadSource ? ['id' => $this->leadSource->id, 'code' => $this->leadSource->code, 'name' => $this->leadSource->name] : null`
  - `converted_at`: `$this->converted_at?->toIso8601String()`
  - `converted_account_id`: `$this->converted_account_id`
  - `converted_contact_id`: `$this->converted_contact_id`
  - `converted_opportunity_id`: `$this->converted_opportunity_id`
  - `tags`: `$this->tags`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`, `$this->leadService->qualifyLead()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/crm/leads/{id}/rescore`

- **Route Name**: `crm.leads.rescore`
- **Action**: `Modules\CRM\Http\Controllers\LeadController@rescore`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\CRM\Http\Resources\LeadResource`
  - `id`: `$this->id`
  - `first_name`: `$this->first_name`
  - `last_name`: `$this->last_name`
  - `full_name`: `$this->full_name`
  - `company_name`: `$this->company_name`
  - `title`: `$this->title`
  - `email`: `$this->email`
  - `phone`: `$this->phone`
  - `website`: `$this->website`
  - `country`: `$this->country`
  - `status`: `$this->status`
  - `score`: `$this->score`
  - `rating`: `$this->rating`
  - `rating_label`: `LeadScoringService::labelFor($this->rating)`
  - `score_breakdown`: `$this->score_breakdown['items'] ?? $this->score_breakdown ?? []`
  - `score_model`: `$this->score_breakdown['model'] ?? null`
  - `score_calculated_at`: `$this->score_calculated_at?->toIso8601String()`
  - `scored_at`: `($this->scored_at ?? $this->score_calculated_at)?->toIso8601String()`
  - `assigned_user_id`: `$this->assigned_user_id`
  - `assigned_at`: `$this->assigned_at?->toIso8601String()`
  - `duplicate_of_id`: `$this->duplicate_of_id`
  - `vat_number`: `$this->vat_number`
  - `phone_e164`: `$this->phone_e164`
  - `industry`: `$this->industry`
  - `region`: `$this->region`
  - `state_region`: `$this->state_region ?? $this->region`
  - `product_line`: `$this->product_line`
  - `company_size`: `$this->company_size`
  - `employee_count`: `$this->employee_count ?? $this->company_size`
  - `estimated_revenue`: `$this->estimated_revenue`
  - `annual_revenue_estimate`: `$this->annual_revenue_estimate ?? $this->estimated_revenue`
  - `last_activity_at`: `$this->last_activity_at?->toIso8601String()`
  - `merged_into_lead_id`: `$this->merged_into_lead_id`
  - `email_opens`: `$this->email_opens`
  - `catalog_downloads`: `$this->catalog_downloads`
  - `site_visits`: `$this->site_visits`
  - `estimated_budget`: `$this->estimated_budget`
  - `lead_source`: `$this->leadSource ? ['id' => $this->leadSource->id, 'code' => $this->leadSource->code, 'name' => $this->leadSource->name] : null`
  - `converted_at`: `$this->converted_at?->toIso8601String()`
  - `converted_account_id`: `$this->converted_account_id`
  - `converted_contact_id`: `$this->converted_contact_id`
  - `converted_opportunity_id`: `$this->converted_opportunity_id`
  - `tags`: `$this->tags`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $lead`
- **Service / Action Calls**: `$this->tenantContext->getTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/crm/leads/{id}/route`

- **Route Name**: `crm.leads.route`
- **Action**: `Modules\CRM\Http\Controllers\LeadController@route`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\CRM\Http\Resources\LeadResource`
  - `id`: `$this->id`
  - `first_name`: `$this->first_name`
  - `last_name`: `$this->last_name`
  - `full_name`: `$this->full_name`
  - `company_name`: `$this->company_name`
  - `title`: `$this->title`
  - `email`: `$this->email`
  - `phone`: `$this->phone`
  - `website`: `$this->website`
  - `country`: `$this->country`
  - `status`: `$this->status`
  - `score`: `$this->score`
  - `rating`: `$this->rating`
  - `rating_label`: `LeadScoringService::labelFor($this->rating)`
  - `score_breakdown`: `$this->score_breakdown['items'] ?? $this->score_breakdown ?? []`
  - `score_model`: `$this->score_breakdown['model'] ?? null`
  - `score_calculated_at`: `$this->score_calculated_at?->toIso8601String()`
  - `scored_at`: `($this->scored_at ?? $this->score_calculated_at)?->toIso8601String()`
  - `assigned_user_id`: `$this->assigned_user_id`
  - `assigned_at`: `$this->assigned_at?->toIso8601String()`
  - `duplicate_of_id`: `$this->duplicate_of_id`
  - `vat_number`: `$this->vat_number`
  - `phone_e164`: `$this->phone_e164`
  - `industry`: `$this->industry`
  - `region`: `$this->region`
  - `state_region`: `$this->state_region ?? $this->region`
  - `product_line`: `$this->product_line`
  - `company_size`: `$this->company_size`
  - `employee_count`: `$this->employee_count ?? $this->company_size`
  - `estimated_revenue`: `$this->estimated_revenue`
  - `annual_revenue_estimate`: `$this->annual_revenue_estimate ?? $this->estimated_revenue`
  - `last_activity_at`: `$this->last_activity_at?->toIso8601String()`
  - `merged_into_lead_id`: `$this->merged_into_lead_id`
  - `email_opens`: `$this->email_opens`
  - `catalog_downloads`: `$this->catalog_downloads`
  - `site_visits`: `$this->site_visits`
  - `estimated_budget`: `$this->estimated_budget`
  - `lead_source`: `$this->leadSource ? ['id' => $this->leadSource->id, 'code' => $this->leadSource->code, 'name' => $this->leadSource->name] : null`
  - `converted_at`: `$this->converted_at?->toIso8601String()`
  - `converted_account_id`: `$this->converted_account_id`
  - `converted_contact_id`: `$this->converted_contact_id`
  - `converted_opportunity_id`: `$this->converted_opportunity_id`
  - `tags`: `$this->tags`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $lead`
- **Service / Action Calls**: `$this->tenantContext->getTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/crm/leads/{id}/score`

- **Route Name**: `crm.leads.score`
- **Action**: `Modules\CRM\Http\Controllers\LeadScoringController@explain`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['lead_id' => (string) $lead->id, 'score' => (int) $lead->score, 'rating' => $lead->rating, 'model' => $stored['model'] ?? null, 'breakdown' => $stored['items'] ?? [], 'calculated_at' => $lead->score_calculated_at?->toIso8601String(), 'current' => $current])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`, `$this->scoringService->evaluate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/crm/leads/{lead}`

- **Route Name**: `crm.leads.show`
- **Action**: `Modules\CRM\Http\Controllers\LeadController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `lead`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\CRM\Http\Resources\LeadResource`
  - `id`: `$this->id`
  - `first_name`: `$this->first_name`
  - `last_name`: `$this->last_name`
  - `full_name`: `$this->full_name`
  - `company_name`: `$this->company_name`
  - `title`: `$this->title`
  - `email`: `$this->email`
  - `phone`: `$this->phone`
  - `website`: `$this->website`
  - `country`: `$this->country`
  - `status`: `$this->status`
  - `score`: `$this->score`
  - `rating`: `$this->rating`
  - `rating_label`: `LeadScoringService::labelFor($this->rating)`
  - `score_breakdown`: `$this->score_breakdown['items'] ?? $this->score_breakdown ?? []`
  - `score_model`: `$this->score_breakdown['model'] ?? null`
  - `score_calculated_at`: `$this->score_calculated_at?->toIso8601String()`
  - `scored_at`: `($this->scored_at ?? $this->score_calculated_at)?->toIso8601String()`
  - `assigned_user_id`: `$this->assigned_user_id`
  - `assigned_at`: `$this->assigned_at?->toIso8601String()`
  - `duplicate_of_id`: `$this->duplicate_of_id`
  - `vat_number`: `$this->vat_number`
  - `phone_e164`: `$this->phone_e164`
  - `industry`: `$this->industry`
  - `region`: `$this->region`
  - `state_region`: `$this->state_region ?? $this->region`
  - `product_line`: `$this->product_line`
  - `company_size`: `$this->company_size`
  - `employee_count`: `$this->employee_count ?? $this->company_size`
  - `estimated_revenue`: `$this->estimated_revenue`
  - `annual_revenue_estimate`: `$this->annual_revenue_estimate ?? $this->estimated_revenue`
  - `last_activity_at`: `$this->last_activity_at?->toIso8601String()`
  - `merged_into_lead_id`: `$this->merged_into_lead_id`
  - `email_opens`: `$this->email_opens`
  - `catalog_downloads`: `$this->catalog_downloads`
  - `site_visits`: `$this->site_visits`
  - `estimated_budget`: `$this->estimated_budget`
  - `lead_source`: `$this->leadSource ? ['id' => $this->leadSource->id, 'code' => $this->leadSource->code, 'name' => $this->leadSource->name] : null`
  - `converted_at`: `$this->converted_at?->toIso8601String()`
  - `converted_account_id`: `$this->converted_account_id`
  - `converted_contact_id`: `$this->converted_contact_id`
  - `converted_opportunity_id`: `$this->converted_opportunity_id`
  - `tags`: `$this->tags`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT|PATCH /api/v1/crm/leads/{lead}`

- **Route Name**: `crm.leads.update`
- **Action**: `Modules\CRM\Http\Controllers\LeadController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `lead`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\CRM\Http\Resources\LeadResource`
  - `id`: `$this->id`
  - `first_name`: `$this->first_name`
  - `last_name`: `$this->last_name`
  - `full_name`: `$this->full_name`
  - `company_name`: `$this->company_name`
  - `title`: `$this->title`
  - `email`: `$this->email`
  - `phone`: `$this->phone`
  - `website`: `$this->website`
  - `country`: `$this->country`
  - `status`: `$this->status`
  - `score`: `$this->score`
  - `rating`: `$this->rating`
  - `rating_label`: `LeadScoringService::labelFor($this->rating)`
  - `score_breakdown`: `$this->score_breakdown['items'] ?? $this->score_breakdown ?? []`
  - `score_model`: `$this->score_breakdown['model'] ?? null`
  - `score_calculated_at`: `$this->score_calculated_at?->toIso8601String()`
  - `scored_at`: `($this->scored_at ?? $this->score_calculated_at)?->toIso8601String()`
  - `assigned_user_id`: `$this->assigned_user_id`
  - `assigned_at`: `$this->assigned_at?->toIso8601String()`
  - `duplicate_of_id`: `$this->duplicate_of_id`
  - `vat_number`: `$this->vat_number`
  - `phone_e164`: `$this->phone_e164`
  - `industry`: `$this->industry`
  - `region`: `$this->region`
  - `state_region`: `$this->state_region ?? $this->region`
  - `product_line`: `$this->product_line`
  - `company_size`: `$this->company_size`
  - `employee_count`: `$this->employee_count ?? $this->company_size`
  - `estimated_revenue`: `$this->estimated_revenue`
  - `annual_revenue_estimate`: `$this->annual_revenue_estimate ?? $this->estimated_revenue`
  - `last_activity_at`: `$this->last_activity_at?->toIso8601String()`
  - `merged_into_lead_id`: `$this->merged_into_lead_id`
  - `email_opens`: `$this->email_opens`
  - `catalog_downloads`: `$this->catalog_downloads`
  - `site_visits`: `$this->site_visits`
  - `estimated_budget`: `$this->estimated_budget`
  - `lead_source`: `$this->leadSource ? ['id' => $this->leadSource->id, 'code' => $this->leadSource->code, 'name' => $this->leadSource->name] : null`
  - `converted_at`: `$this->converted_at?->toIso8601String()`
  - `converted_account_id`: `$this->converted_account_id`
  - `converted_contact_id`: `$this->converted_contact_id`
  - `converted_opportunity_id`: `$this->converted_opportunity_id`
  - `tags`: `$this->tags`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`, `$this->leadService->rescoreLead()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/crm/leads/{lead}`

- **Route Name**: `crm.leads.destroy`
- **Action**: `Modules\CRM\Http\Controllers\LeadController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `lead`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 204, 401, 403, 404)
- **Inline Response**: `response()->json(null, 204)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/crm/loss-reasons`

- **Route Name**: `crm.loss-reasons.index`
- **Action**: `Modules\CRM\Http\Controllers\LossReasonController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $reasons->map(fn(LossReason $reason): array => $this->present($reason))->values()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/crm/loss-reasons`

- **Route Name**: `crm.loss-reasons.store`
- **Action**: `Modules\CRM\Http\Controllers\LossReasonController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CRM\Http\Requests\SaveLossReasonRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `$creating ? ['required', 'string', 'max:50', 'regex:/^[a-z0-9_]+$/', Rule::unique('crm_loss_reasons', 'code')->where('tenant_id', app(TenantContext::class)->getTenantId())] : ['prohibited']`
    - `name`: `[$required, 'string', 'max:150']`
    - `translations`: `['nullable', 'array']`
    - `translations.*`: `['nullable', 'string', 'max:150']`
    - `requires_competitor`: `['nullable', 'boolean']`
    - `sequence`: `['nullable', 'integer', 'min:0']`
    - `is_active`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `response()->json($this->present($reason), 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->pipelines->createLossReason()`, `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT|PATCH /api/v1/crm/loss-reasons/{id}`

- **Route Name**: `crm.loss-reasons.update`
- **Action**: `Modules\CRM\Http\Controllers\LossReasonController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CRM\Http\Requests\SaveLossReasonRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `$creating ? ['required', 'string', 'max:50', 'regex:/^[a-z0-9_]+$/', Rule::unique('crm_loss_reasons', 'code')->where('tenant_id', app(TenantContext::class)->getTenantId())] : ['prohibited']`
    - `name`: `[$required, 'string', 'max:150']`
    - `translations`: `['nullable', 'array']`
    - `translations.*`: `['nullable', 'string', 'max:150']`
    - `requires_competitor`: `['nullable', 'boolean']`
    - `sequence`: `['nullable', 'integer', 'min:0']`
    - `is_active`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json($this->present($this->pipelines->updateLossReason($reason, $request->validated())))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`, `$this->pipelines->updateLossReason()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/crm/loss-reasons/{id}`

- **Route Name**: `crm.loss-reasons.destroy`
- **Action**: `Modules\CRM\Http\Controllers\LossReasonController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 204, 401, 403, 404)
- **Inline Response**: `response()->json(null, 204)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`, `$this->pipelines->deleteLossReason()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/crm/mdf-claims`

- **Route Name**: `crm.mdf-claims.index`
- **Action**: `Modules\CRM\Http\Controllers\MdfClaimController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `status`: `['nullable', 'string']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/crm/mdf-claims/{id}/approve`

- **Route Name**: `crm.mdf-claims.approve`
- **Action**: `Modules\CRM\Http\Controllers\MdfClaimController@approve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->mdf->approve()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/crm/mdf-claims/{id}/pay`

- **Route Name**: `crm.mdf-claims.pay`
- **Action**: `Modules\CRM\Http\Controllers\MdfClaimController@pay`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->mdf->markPaid()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/crm/mdf-claims/{id}/reject`

- **Route Name**: `crm.mdf-claims.reject`
- **Action**: `Modules\CRM\Http\Controllers\MdfClaimController@reject`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CRM\Http\Requests\DecisionReasonRequest`
  - **Regole**:
    - `reason`: `['required', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->mdf->reject()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/crm/mdf-funds`

- **Route Name**: `crm.mdf-funds.index`
- **Action**: `Modules\CRM\Http\Controllers\MdfFundController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `partner_id`: `['nullable', 'uuid']`
  - `fiscal_year`: `['nullable', 'integer']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\CRM\Http\Resources\CrmRecordResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', MdfFund::class`
- **Service / Action Calls**: `$this->mdf->summary()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/crm/mdf-funds`

- **Route Name**: `crm.mdf-funds.store`
- **Action**: `Modules\CRM\Http\Controllers\MdfFundController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CRM\Http\Requests\SaveMdfFundRequest`
  - **Regole**:
    - `partner_id`: `['required', 'uuid', $this->ownRow('crm_partners')]`
    - `fiscal_year`: `['required', 'integer', 'min:2000', 'max:2100']`
    - `allocated_amount`: `['nullable', 'numeric', 'gt:0', 'max:9999999999999']`
    - `currency`: `['sometimes', 'string', 'size:3']`

#### Response Schema (Status: 201, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', MdfFund::class`
- **Service / Action Calls**: `$this->mdf->createFund()`, `$this->mdf->summary()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/crm/mdf-funds/{id}`

- **Route Name**: `crm.mdf-funds.show`
- **Action**: `Modules\CRM\Http\Controllers\MdfFundController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->mdf->summary()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/crm/mdf-funds/{id}`

- **Route Name**: `crm.mdf-funds.destroy`
- **Action**: `Modules\CRM\Http\Controllers\MdfFundController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->mdf->summary()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/crm/mdf-funds/{id}/claims`

- **Route Name**: `crm.mdf-funds.claims`
- **Action**: `Modules\CRM\Http\Controllers\MdfFundController@claims`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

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

### `POST /api/v1/crm/mdf-funds/{id}/claims`

- **Route Name**: `crm.mdf-funds.claims.store`
- **Action**: `Modules\CRM\Http\Controllers\MdfFundController@submitClaim`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CRM\Http\Requests\SubmitMdfClaimRequest`
  - **Regole**:
    - `activity`: `['required', 'string', 'max:200']`
    - `amount`: `['required', 'numeric', 'gt:0', 'max:9999999999999']`
    - `activity_date`: `['nullable', 'date_format:Y-m-d']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->mdf->submitClaim()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/crm/opportunities`

- **Route Name**: `crm.opportunities.index`
- **Action**: `Modules\CRM\Http\Controllers\OpportunityController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `pipeline_id`
  - `owner_user_id`
  - `status`
  - `forecast_category`
  - `stage_code`
  - `search`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\CRM\Http\Resources\OpportunityResource`
  - `id`: `$this->id`
  - `opportunity_number`: `$this->opportunity_number`
  - `name`: `$this->name`
  - `amount`: `(float) $this->amount`
  - `weighted_amount`: `(float) $this->expected_revenue`
  - `expected_revenue`: `(float) $this->expected_revenue`
  - `currency`: `$this->currency`
  - `probability`: `(float) $this->probability`
  - `forecast_category`: `$this->forecast_category`
  - `expected_close_date`: `$this->expected_close_date?->toDateString()`
  - `actual_close_date`: `$this->actual_close_date?->toDateString()`
  - `status`: `$this->status`
  - `win_loss_reason`: `$this->win_loss_reason`
  - `loss_reason_code`: `$this->loss_reason_code`
  - `loss_notes`: `$this->loss_notes`
  - `notes`: `$this->notes`
  - `notes_updated_at`: `$this->notes_updated_at?->toIso8601String()`
  - `pipeline_id`: `$this->pipeline_id`
  - `stage_id`: `$this->stage_id`
  - `board_position`: `(int) $this->board_position`
  - `owner_user_id`: `$this->owner_user_id`
  - `owner`: `$this->relationLoaded('owner') && $owner !== null ? ['id' => (string) $owner->getKey(), 'name' => $owner->name] : null`
  - `competitor`: `$this->competitor`
  - `discount_percentage`: `(float) $this->discount_percentage`
  - `approval_status`: `$this->approval_status`
  - `workflow_instance_id`: `$this->workflow_instance_id`
  - `account`: `$this->account ? ['id' => $this->account->id, 'name' => $this->account->name, 'tier' => $this->account->tier] : null`
  - `stage`: `$this->stage ? ['id' => $this->stage->id, 'code' => $this->stage->code, 'name' => $stage?->label(), 'default_probability' => (float) $stage?->default_probability, 'is_won' => (bool) $this->stage->is_won, 'is_lost' => (bool) $this->stage->is_lost] : null`
  - `sales_quote_id`: `$this->sales_quote_id`
  - `project_id`: `$this->project_id`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['account', 'stage', 'owner']`
- **Service / Action Calls**: `$this->tenantContext->getTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled('pipeline_id'))`
  - Branch: `if ($request->filled('owner_user_id'))`
  - Branch: `if ($request->has('status'))`
  - Branch: `if ($request->has('forecast_category'))`
  - Branch: `if ($request->filled('stage_code'))`
  - Branch: `if ($request->filled('search'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/crm/opportunities`

- **Route Name**: `crm.opportunities.store`
- **Action**: `Modules\CRM\Http\Controllers\OpportunityController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `account_id`
  - `contact_id`
  - `name`
  - `amount`
  - `currency` (default: `'EUR'`)
  - `stage_code` (default: `'discovery'`)
  - `forecast_category`
  - `expected_close_date`
  - `owner_user_id`
  - `campaign_id`
  - `lead_id`
  - `discount_percentage` (default: `0.0`)
  - `line_items` (default: `[]`)
  - `tags` (default: `[]`)
  - `pipeline_id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CRM\Http\Requests\StoreOpportunityRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `account_id`: `['required', 'uuid', $this->tenantOwns('crm_accounts')]`
    - `contact_id`: `['nullable', 'uuid', $this->tenantOwns('contacts')]`
    - `name`: `['required', 'string', 'max:200']`
    - `amount`: `['required', 'numeric', 'min:0']`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `stage_code`: `['nullable', 'string', 'max:50']`
    - `pipeline_id`: `['nullable', 'uuid', $this->tenantOwns('crm_pipelines')]`
    - `forecast_category`: `['nullable', 'string', 'in:pipeline,best_case,commit,closed,omitted']`
    - `expected_close_date`: `['nullable', 'date']`
    - `owner_user_id`: `['nullable', 'uuid', $this->tenantMember()]`
    - `campaign_id`: `['nullable', 'uuid', $this->tenantOwns('crm_campaigns')]`
    - `lead_id`: `['nullable', 'uuid', $this->tenantOwns('crm_leads')]`
    - `discount_percentage`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `line_items`: `['nullable', 'array']`
    - `line_items.*.description`: `['required_with:line_items', 'string']`
    - `line_items.*.quantity`: `['required_with:line_items', 'numeric', 'min:0.01']`
    - `line_items.*.unit_price`: `['required_with:line_items', 'numeric', 'min:0']`
    - `tags`: `['nullable', 'array']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\CRM\Http\Resources\OpportunityResource`
  - `id`: `$this->id`
  - `opportunity_number`: `$this->opportunity_number`
  - `name`: `$this->name`
  - `amount`: `(float) $this->amount`
  - `weighted_amount`: `(float) $this->expected_revenue`
  - `expected_revenue`: `(float) $this->expected_revenue`
  - `currency`: `$this->currency`
  - `probability`: `(float) $this->probability`
  - `forecast_category`: `$this->forecast_category`
  - `expected_close_date`: `$this->expected_close_date?->toDateString()`
  - `actual_close_date`: `$this->actual_close_date?->toDateString()`
  - `status`: `$this->status`
  - `win_loss_reason`: `$this->win_loss_reason`
  - `loss_reason_code`: `$this->loss_reason_code`
  - `loss_notes`: `$this->loss_notes`
  - `notes`: `$this->notes`
  - `notes_updated_at`: `$this->notes_updated_at?->toIso8601String()`
  - `pipeline_id`: `$this->pipeline_id`
  - `stage_id`: `$this->stage_id`
  - `board_position`: `(int) $this->board_position`
  - `owner_user_id`: `$this->owner_user_id`
  - `owner`: `$this->relationLoaded('owner') && $owner !== null ? ['id' => (string) $owner->getKey(), 'name' => $owner->name] : null`
  - `competitor`: `$this->competitor`
  - `discount_percentage`: `(float) $this->discount_percentage`
  - `approval_status`: `$this->approval_status`
  - `workflow_instance_id`: `$this->workflow_instance_id`
  - `account`: `$this->account ? ['id' => $this->account->id, 'name' => $this->account->name, 'tier' => $this->account->tier] : null`
  - `stage`: `$this->stage ? ['id' => $this->stage->id, 'code' => $this->stage->code, 'name' => $stage?->label(), 'default_probability' => (float) $stage?->default_probability, 'is_won' => (bool) $this->stage->is_won, 'is_lost' => (bool) $this->stage->is_lost] : null`
  - `sales_quote_id`: `$this->sales_quote_id`
  - `project_id`: `$this->project_id`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`, `$this->opportunityService->createOpportunity()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/crm/opportunities/{id}/history`

- **Route Name**: `crm.opportunities.history`
- **Action**: `Modules\CRM\Http\Controllers\OpportunityBoardController@history`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $rows->map(fn(OpportunityStageHistory $row): array => ['id' => (string) $row->id, 'from_stage' => $row->fromStage?->label(), 'to_stage' => $row->toStage?->label(), 'amount' => (float) $row->amount, 'probability' => (float) $row->probability, 'weighted_amount' => (float) $row->weighted_amount, 'loss_reason_code' => $row->loss_reason_code, 'winning_competitor' => $row->winning_competitor, 'changed_by_user_id' => $row->changed_by_user_id, 'created_at' => $row->created_at?->toIso8601String()])->values()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['fromStage', 'toStage']`
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/crm/opportunities/{id}/move`

- **Route Name**: `crm.opportunities.move`
- **Action**: `Modules\CRM\Http\Controllers\OpportunityBoardController@move`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `stage_id`
  - `position`
  - `amount`
  - `probability`
  - `forecast_category`
  - `competitor`
  - `actual_close_date`
  - `loss_reason_code`
  - `loss_notes`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CRM\Http\Requests\MoveOpportunityRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `stage_id`: `['required', 'uuid', $this->tenantOwns('crm_opportunity_stages')]`
    - `position`: `['nullable', 'integer', 'min:0']`
    - `amount`: `['nullable', 'numeric', 'min:0']`
    - `probability`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `forecast_category`: `['nullable', 'string', 'in:pipeline,best_case,commit,closed,omitted']`
    - `actual_close_date`: `['nullable', 'date']`
    - `loss_reason_code`: `['nullable', 'string', 'max:50']`
    - `loss_notes`: `['nullable', 'string', 'max:2000']`
    - `competitor`: `['nullable', 'string', 'max:150']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\CRM\Http\Resources\OpportunityResource`
  - `id`: `$this->id`
  - `opportunity_number`: `$this->opportunity_number`
  - `name`: `$this->name`
  - `amount`: `(float) $this->amount`
  - `weighted_amount`: `(float) $this->expected_revenue`
  - `expected_revenue`: `(float) $this->expected_revenue`
  - `currency`: `$this->currency`
  - `probability`: `(float) $this->probability`
  - `forecast_category`: `$this->forecast_category`
  - `expected_close_date`: `$this->expected_close_date?->toDateString()`
  - `actual_close_date`: `$this->actual_close_date?->toDateString()`
  - `status`: `$this->status`
  - `win_loss_reason`: `$this->win_loss_reason`
  - `loss_reason_code`: `$this->loss_reason_code`
  - `loss_notes`: `$this->loss_notes`
  - `notes`: `$this->notes`
  - `notes_updated_at`: `$this->notes_updated_at?->toIso8601String()`
  - `pipeline_id`: `$this->pipeline_id`
  - `stage_id`: `$this->stage_id`
  - `board_position`: `(int) $this->board_position`
  - `owner_user_id`: `$this->owner_user_id`
  - `owner`: `$this->relationLoaded('owner') && $owner !== null ? ['id' => (string) $owner->getKey(), 'name' => $owner->name] : null`
  - `competitor`: `$this->competitor`
  - `discount_percentage`: `(float) $this->discount_percentage`
  - `approval_status`: `$this->approval_status`
  - `workflow_instance_id`: `$this->workflow_instance_id`
  - `account`: `$this->account ? ['id' => $this->account->id, 'name' => $this->account->name, 'tier' => $this->account->tier] : null`
  - `stage`: `$this->stage ? ['id' => $this->stage->id, 'code' => $this->stage->code, 'name' => $stage?->label(), 'default_probability' => (float) $stage?->default_probability, 'is_won' => (bool) $this->stage->is_won, 'is_lost' => (bool) $this->stage->is_lost] : null`
  - `sales_quote_id`: `$this->sales_quote_id`
  - `project_id`: `$this->project_id`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['account', 'stage', 'owner']`
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`, `$this->opportunities->reposition()`, `$this->opportunities->changeStage()`, `$this->boards->stageTotals()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($sourceStageId !== (string) $updated->stage_id)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PATCH /api/v1/crm/opportunities/{id}/notes`

- **Route Name**: `crm.opportunities.notes`
- **Action**: `Modules\CRM\Http\Controllers\OpportunityBoardController@notes`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `notes`
  - `append`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CRM\Http\Requests\UpdateOpportunityNotesRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `notes`: `['required', 'string', 'max:5000']`
    - `append`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\CRM\Http\Resources\OpportunityResource`
  - `id`: `$this->id`
  - `opportunity_number`: `$this->opportunity_number`
  - `name`: `$this->name`
  - `amount`: `(float) $this->amount`
  - `weighted_amount`: `(float) $this->expected_revenue`
  - `expected_revenue`: `(float) $this->expected_revenue`
  - `currency`: `$this->currency`
  - `probability`: `(float) $this->probability`
  - `forecast_category`: `$this->forecast_category`
  - `expected_close_date`: `$this->expected_close_date?->toDateString()`
  - `actual_close_date`: `$this->actual_close_date?->toDateString()`
  - `status`: `$this->status`
  - `win_loss_reason`: `$this->win_loss_reason`
  - `loss_reason_code`: `$this->loss_reason_code`
  - `loss_notes`: `$this->loss_notes`
  - `notes`: `$this->notes`
  - `notes_updated_at`: `$this->notes_updated_at?->toIso8601String()`
  - `pipeline_id`: `$this->pipeline_id`
  - `stage_id`: `$this->stage_id`
  - `board_position`: `(int) $this->board_position`
  - `owner_user_id`: `$this->owner_user_id`
  - `owner`: `$this->relationLoaded('owner') && $owner !== null ? ['id' => (string) $owner->getKey(), 'name' => $owner->name] : null`
  - `competitor`: `$this->competitor`
  - `discount_percentage`: `(float) $this->discount_percentage`
  - `approval_status`: `$this->approval_status`
  - `workflow_instance_id`: `$this->workflow_instance_id`
  - `account`: `$this->account ? ['id' => $this->account->id, 'name' => $this->account->name, 'tier' => $this->account->tier] : null`
  - `stage`: `$this->stage ? ['id' => $this->stage->id, 'code' => $this->stage->code, 'name' => $stage?->label(), 'default_probability' => (float) $stage?->default_probability, 'is_won' => (bool) $this->stage->is_won, 'is_lost' => (bool) $this->stage->is_lost] : null`
  - `sales_quote_id`: `$this->sales_quote_id`
  - `project_id`: `$this->project_id`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['account', 'stage', 'owner']`
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`, `$this->opportunities->updateNotes()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/crm/opportunities/{id}/project`

- **Route Name**: `crm.opportunities.project`
- **Action**: `Modules\CRM\Http\Controllers\OpportunityController@convertToProject`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['opportunity_id' => (string) $result['opportunity']->id, 'project_id' => $result['project_id']])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`, `$this->opportunityService->convertToProject()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/crm/opportunities/{id}/quote`

- **Route Name**: `crm.opportunities.quote`
- **Action**: `Modules\CRM\Http\Controllers\OpportunityController@requestQuote`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['sales_quote_id' => (string) $quote->id, 'quote_number' => $quote->quote_number, 'status' => $quote->status])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`, `$this->opportunityService->requestQuote()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/crm/opportunities/{id}/stage`

- **Route Name**: `crm.opportunities.stage`
- **Action**: `Modules\CRM\Http\Controllers\OpportunityController@changeStage`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `target_stage_code`
  - `amount`
  - `probability`
  - `forecast_category`
  - `win_loss_reason`
  - `competitor`
  - `actual_close_date`
  - `loss_reason_code`
  - `loss_notes`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CRM\Http\Requests\UpdateOpportunityStageRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `target_stage_code`: `['required', 'string', 'max:50']`
    - `amount`: `['nullable', 'numeric', 'min:0']`
    - `probability`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `forecast_category`: `['nullable', 'string', 'in:pipeline,best_case,commit,closed,omitted']`
    - `win_loss_reason`: `['nullable', 'string', 'max:255']`
    - `competitor`: `['nullable', 'string', 'max:150']`
    - `loss_reason_code`: `['nullable', 'string', 'max:50']`
    - `loss_notes`: `['nullable', 'string', 'max:2000']`
    - `actual_close_date`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\CRM\Http\Resources\OpportunityResource`
  - `id`: `$this->id`
  - `opportunity_number`: `$this->opportunity_number`
  - `name`: `$this->name`
  - `amount`: `(float) $this->amount`
  - `weighted_amount`: `(float) $this->expected_revenue`
  - `expected_revenue`: `(float) $this->expected_revenue`
  - `currency`: `$this->currency`
  - `probability`: `(float) $this->probability`
  - `forecast_category`: `$this->forecast_category`
  - `expected_close_date`: `$this->expected_close_date?->toDateString()`
  - `actual_close_date`: `$this->actual_close_date?->toDateString()`
  - `status`: `$this->status`
  - `win_loss_reason`: `$this->win_loss_reason`
  - `loss_reason_code`: `$this->loss_reason_code`
  - `loss_notes`: `$this->loss_notes`
  - `notes`: `$this->notes`
  - `notes_updated_at`: `$this->notes_updated_at?->toIso8601String()`
  - `pipeline_id`: `$this->pipeline_id`
  - `stage_id`: `$this->stage_id`
  - `board_position`: `(int) $this->board_position`
  - `owner_user_id`: `$this->owner_user_id`
  - `owner`: `$this->relationLoaded('owner') && $owner !== null ? ['id' => (string) $owner->getKey(), 'name' => $owner->name] : null`
  - `competitor`: `$this->competitor`
  - `discount_percentage`: `(float) $this->discount_percentage`
  - `approval_status`: `$this->approval_status`
  - `workflow_instance_id`: `$this->workflow_instance_id`
  - `account`: `$this->account ? ['id' => $this->account->id, 'name' => $this->account->name, 'tier' => $this->account->tier] : null`
  - `stage`: `$this->stage ? ['id' => $this->stage->id, 'code' => $this->stage->code, 'name' => $stage?->label(), 'default_probability' => (float) $stage?->default_probability, 'is_won' => (bool) $this->stage->is_won, 'is_lost' => (bool) $this->stage->is_lost] : null`
  - `sales_quote_id`: `$this->sales_quote_id`
  - `project_id`: `$this->project_id`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`, `$this->opportunityService->changeStage()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/crm/opportunities/{opportunity}`

- **Route Name**: `crm.opportunities.show`
- **Action**: `Modules\CRM\Http\Controllers\OpportunityController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `opportunity`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\CRM\Http\Resources\OpportunityResource`
  - `id`: `$this->id`
  - `opportunity_number`: `$this->opportunity_number`
  - `name`: `$this->name`
  - `amount`: `(float) $this->amount`
  - `weighted_amount`: `(float) $this->expected_revenue`
  - `expected_revenue`: `(float) $this->expected_revenue`
  - `currency`: `$this->currency`
  - `probability`: `(float) $this->probability`
  - `forecast_category`: `$this->forecast_category`
  - `expected_close_date`: `$this->expected_close_date?->toDateString()`
  - `actual_close_date`: `$this->actual_close_date?->toDateString()`
  - `status`: `$this->status`
  - `win_loss_reason`: `$this->win_loss_reason`
  - `loss_reason_code`: `$this->loss_reason_code`
  - `loss_notes`: `$this->loss_notes`
  - `notes`: `$this->notes`
  - `notes_updated_at`: `$this->notes_updated_at?->toIso8601String()`
  - `pipeline_id`: `$this->pipeline_id`
  - `stage_id`: `$this->stage_id`
  - `board_position`: `(int) $this->board_position`
  - `owner_user_id`: `$this->owner_user_id`
  - `owner`: `$this->relationLoaded('owner') && $owner !== null ? ['id' => (string) $owner->getKey(), 'name' => $owner->name] : null`
  - `competitor`: `$this->competitor`
  - `discount_percentage`: `(float) $this->discount_percentage`
  - `approval_status`: `$this->approval_status`
  - `workflow_instance_id`: `$this->workflow_instance_id`
  - `account`: `$this->account ? ['id' => $this->account->id, 'name' => $this->account->name, 'tier' => $this->account->tier] : null`
  - `stage`: `$this->stage ? ['id' => $this->stage->id, 'code' => $this->stage->code, 'name' => $stage?->label(), 'default_probability' => (float) $stage?->default_probability, 'is_won' => (bool) $this->stage->is_won, 'is_lost' => (bool) $this->stage->is_lost] : null`
  - `sales_quote_id`: `$this->sales_quote_id`
  - `project_id`: `$this->project_id`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/crm/opportunities/{opportunity}`

- **Route Name**: `crm.opportunities.destroy`
- **Action**: `Modules\CRM\Http\Controllers\OpportunityController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `opportunity`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 204, 401, 403, 404)
- **Inline Response**: `response()->json(null, 204)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/crm/partner-tiers`

- **Route Name**: `crm.partner-tiers.index`
- **Action**: `Modules\CRM\Http\Controllers\PartnerTierController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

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

### `POST /api/v1/crm/partner-tiers`

- **Route Name**: `crm.partner-tiers.store`
- **Action**: `Modules\CRM\Http\Controllers\PartnerTierController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CRM\Http\Requests\SavePartnerTierRequest`
  - **Regole**:
    - `__raw__`: `$unique = Rule::unique('crm_partner_tiers', 'code')->where('tenant_id', (string) app(TenantContext::class)->getTenantId())->whereNull('deleted_at');
return $this->forMethod(['code' => ['required', 'string', 'max:40', $this->isMethod('PUT') ? $unique->ignore($this->route('id')) : $unique], 'name' => ['required', 'string', 'max:100'], 'rank' => ['required', 'integer', 'min:1', 'max:99'], 'min_annual_revenue' => ['required', 'numeric', 'min:0', 'max:9999999999999'], 'discount_percent' => ['required', 'numeric', 'min:0', 'max:100'], 'mdf_percent' => ['required', 'numeric', 'min:0', 'max:100']]);`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/crm/partner-tiers/{id}`

- **Route Name**: `crm.partner-tiers.show`
- **Action**: `Modules\CRM\Http\Controllers\PartnerTierController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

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

### `PUT /api/v1/crm/partner-tiers/{id}`

- **Route Name**: `crm.partner-tiers.update`
- **Action**: `Modules\CRM\Http\Controllers\PartnerTierController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CRM\Http\Requests\SavePartnerTierRequest`
  - **Regole**:
    - `__raw__`: `$unique = Rule::unique('crm_partner_tiers', 'code')->where('tenant_id', (string) app(TenantContext::class)->getTenantId())->whereNull('deleted_at');
return $this->forMethod(['code' => ['required', 'string', 'max:40', $this->isMethod('PUT') ? $unique->ignore($this->route('id')) : $unique], 'name' => ['required', 'string', 'max:100'], 'rank' => ['required', 'integer', 'min:1', 'max:99'], 'min_annual_revenue' => ['required', 'numeric', 'min:0', 'max:9999999999999'], 'discount_percent' => ['required', 'numeric', 'min:0', 'max:100'], 'mdf_percent' => ['required', 'numeric', 'min:0', 'max:100']]);`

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

### `DELETE /api/v1/crm/partner-tiers/{id}`

- **Route Name**: `crm.partner-tiers.destroy`
- **Action**: `Modules\CRM\Http\Controllers\PartnerTierController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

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

### `GET|HEAD /api/v1/crm/partners`

- **Route Name**: `crm.partners.index`
- **Action**: `Modules\CRM\Http\Controllers\PartnerController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `status`: `['nullable', 'string']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['tier']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/crm/partners`

- **Route Name**: `crm.partners.store`
- **Action**: `Modules\CRM\Http\Controllers\PartnerController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CRM\Http\Requests\SavePartnerRequest`
  - **Regole**:
    - `__raw__`: `return $this->forMethod(['name' => ['required', 'string', 'max:200'], 'account_id' => ['nullable', 'uuid', $this->ownRow('crm_accounts')], 'partner_type' => ['required', Rule::in(Partner::Types)], 'status' => ['required', Rule::in(Partner::Statuses)], 'contact_email' => ['nullable', 'email', 'max:190'], 'joined_on' => ['nullable', 'date_format:Y-m-d'], 'manager_user_id' => ['nullable', 'uuid']]);`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/crm/partners/evaluate-tiers`

- **Route Name**: `crm.partners.evaluate-tiers`
- **Action**: `Modules\CRM\Http\Controllers\PartnerController@evaluateTiers`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => ['changed' => $this->program->evaluateAll($this->tenantId())]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', Partner::class`
- **Service / Action Calls**: `$this->program->evaluateAll()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/crm/partners/{id}`

- **Route Name**: `crm.partners.show`
- **Action**: `Modules\CRM\Http\Controllers\PartnerController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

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

### `PUT /api/v1/crm/partners/{id}`

- **Route Name**: `crm.partners.update`
- **Action**: `Modules\CRM\Http\Controllers\PartnerController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CRM\Http\Requests\SavePartnerRequest`
  - **Regole**:
    - `__raw__`: `return $this->forMethod(['name' => ['required', 'string', 'max:200'], 'account_id' => ['nullable', 'uuid', $this->ownRow('crm_accounts')], 'partner_type' => ['required', Rule::in(Partner::Types)], 'status' => ['required', Rule::in(Partner::Statuses)], 'contact_email' => ['nullable', 'email', 'max:190'], 'joined_on' => ['nullable', 'date_format:Y-m-d'], 'manager_user_id' => ['nullable', 'uuid']]);`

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

### `DELETE /api/v1/crm/partners/{id}`

- **Route Name**: `crm.partners.destroy`
- **Action**: `Modules\CRM\Http\Controllers\PartnerController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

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

### `POST /api/v1/crm/partners/{id}/evaluate-tier`

- **Route Name**: `crm.partners.evaluate-tier`
- **Action**: `Modules\CRM\Http\Controllers\PartnerController@evaluateTier`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'tier'`
- **Service / Action Calls**: `$this->program->evaluateTier()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/crm/pipeline-stages`

- **Route Name**: `crm.pipeline-stages.index`
- **Action**: `Modules\CRM\Http\Controllers\PipelineStageController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `pipeline_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $stages->map(fn(OpportunityStage $stage): array => $this->present($stage))->values()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/crm/pipeline-stages`

- **Route Name**: `crm.pipeline-stages.store`
- **Action**: `Modules\CRM\Http\Controllers\PipelineStageController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CRM\Http\Requests\SavePipelineStageRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `$creating ? ['required', 'string', 'max:50', 'regex:/^[a-z0-9_]+$/', Rule::unique('crm_opportunity_stages', 'code')->where('tenant_id', app(TenantContext::class)->getTenantId())] : ['prohibited']`
    - `name`: `[$required, 'string', 'max:100']`
    - `pipeline_id`: `['nullable', 'uuid', Rule::exists('crm_pipelines', 'id')->where('tenant_id', app(TenantContext::class)->getTenantId())]`
    - `forecast_category`: `['nullable', 'string', 'in:pipeline,best_case,commit,closed,omitted']`
    - `translations`: `['nullable', 'array']`
    - `translations.*`: `['nullable', 'string', 'max:100']`
    - `sequence`: `['nullable', 'integer', 'min:0']`
    - `default_probability`: `[$required, 'numeric', 'between:0,100']`
    - `is_won`: `['nullable', 'boolean']`
    - `is_lost`: `['nullable', 'boolean']`
    - `stale_days`: `['nullable', 'integer', 'min:1']`
    - `is_active`: `['nullable', 'boolean']`
    - `reprice_open_opportunities`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `response()->json(['message' => $exception->getMessage()], 422)`
- **Inline Response**: `response()->json($this->present($stage), 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->stageService->create()`, `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (DomainException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/crm/pipeline-stages/defaults`

- **Route Name**: `crm.pipeline-stages.defaults`
- **Action**: `Modules\CRM\Http\Controllers\PipelineStageController@installDefaults`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['created' => $created, 'data' => $stages->map(fn(OpportunityStage $stage): array => $this->present($stage))->values()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->stageService->installDefaults()`, `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT|PATCH /api/v1/crm/pipeline-stages/{id}`

- **Route Name**: `crm.pipeline-stages.update`
- **Action**: `Modules\CRM\Http\Controllers\PipelineStageController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CRM\Http\Requests\SavePipelineStageRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `$creating ? ['required', 'string', 'max:50', 'regex:/^[a-z0-9_]+$/', Rule::unique('crm_opportunity_stages', 'code')->where('tenant_id', app(TenantContext::class)->getTenantId())] : ['prohibited']`
    - `name`: `[$required, 'string', 'max:100']`
    - `pipeline_id`: `['nullable', 'uuid', Rule::exists('crm_pipelines', 'id')->where('tenant_id', app(TenantContext::class)->getTenantId())]`
    - `forecast_category`: `['nullable', 'string', 'in:pipeline,best_case,commit,closed,omitted']`
    - `translations`: `['nullable', 'array']`
    - `translations.*`: `['nullable', 'string', 'max:100']`
    - `sequence`: `['nullable', 'integer', 'min:0']`
    - `default_probability`: `[$required, 'numeric', 'between:0,100']`
    - `is_won`: `['nullable', 'boolean']`
    - `is_lost`: `['nullable', 'boolean']`
    - `stale_days`: `['nullable', 'integer', 'min:1']`
    - `is_active`: `['nullable', 'boolean']`
    - `reprice_open_opportunities`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['message' => $exception->getMessage()], 422)`
- **Inline Response**: `response()->json([...$this->present($result['stage']), 'repriced_opportunities' => $result['repriced']])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`, `$this->stageService->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (DomainException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/crm/pipeline-stages/{id}`

- **Route Name**: `crm.pipeline-stages.destroy`
- **Action**: `Modules\CRM\Http\Controllers\PipelineStageController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 204, 401, 403, 404, 409)
- **Inline Response**: `response()->json(['message' => $exception->getMessage()], 409)`
- **Inline Response**: `response()->json(null, 204)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`, `$this->stageService->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (DomainException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/crm/pipelines`

- **Route Name**: `crm.pipelines.index`
- **Action**: `Modules\CRM\Http\Controllers\SalesPipelineController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $pipelines->map(fn(Pipeline $pipeline): array => $this->present($pipeline, true))->values()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'stages'`
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`, `$this->pipelines->ensureDefaultPipeline()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/crm/pipelines`

- **Route Name**: `crm.pipelines.store`
- **Action**: `Modules\CRM\Http\Controllers\SalesPipelineController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CRM\Http\Requests\SavePipelineRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `$creating ? ['required', 'string', 'max:40', 'regex:/^[a-z0-9_]+$/', Rule::unique('crm_pipelines', 'code')->where('tenant_id', app(TenantContext::class)->getTenantId())] : ['prohibited']`
    - `name`: `[$required, 'string', 'max:150']`
    - `business_line`: `['nullable', 'string', 'max:100']`
    - `market`: `['nullable', 'string', 'max:50']`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `translations`: `['nullable', 'array']`
    - `translations.*`: `['nullable', 'string', 'max:150']`
    - `sequence`: `['nullable', 'integer', 'min:0']`
    - `is_default`: `['nullable', 'boolean']`
    - `is_active`: `['nullable', 'boolean']`
    - `install_standard_stages`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `response()->json($this->present($pipeline->load('stages'), true), 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'stages'`
- **Service / Action Calls**: `$this->pipelines->createPipeline()`, `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/crm/pipelines/catalog/install`

- **Route Name**: `crm.pipelines.catalog`
- **Action**: `Modules\CRM\Http\Controllers\SalesPipelineController@installCatalog`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['created' => $this->pipelines->installCatalog((string) $this->tenantContext->getTenantId())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->pipelines->installCatalog()`, `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/crm/pipelines/{id}`

- **Route Name**: `crm.pipelines.show`
- **Action**: `Modules\CRM\Http\Controllers\SalesPipelineController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json($this->present($pipeline, true))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'stages'`
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT|PATCH /api/v1/crm/pipelines/{id}`

- **Route Name**: `crm.pipelines.update`
- **Action**: `Modules\CRM\Http\Controllers\SalesPipelineController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CRM\Http\Requests\SavePipelineRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `$creating ? ['required', 'string', 'max:40', 'regex:/^[a-z0-9_]+$/', Rule::unique('crm_pipelines', 'code')->where('tenant_id', app(TenantContext::class)->getTenantId())] : ['prohibited']`
    - `name`: `[$required, 'string', 'max:150']`
    - `business_line`: `['nullable', 'string', 'max:100']`
    - `market`: `['nullable', 'string', 'max:50']`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `translations`: `['nullable', 'array']`
    - `translations.*`: `['nullable', 'string', 'max:150']`
    - `sequence`: `['nullable', 'integer', 'min:0']`
    - `is_default`: `['nullable', 'boolean']`
    - `is_active`: `['nullable', 'boolean']`
    - `install_standard_stages`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json($this->present($updated->load('stages'), true))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'stages'`
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`, `$this->pipelines->updatePipeline()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/crm/pipelines/{id}`

- **Route Name**: `crm.pipelines.destroy`
- **Action**: `Modules\CRM\Http\Controllers\SalesPipelineController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 204, 401, 403, 404)
- **Inline Response**: `response()->json(null, 204)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`, `$this->pipelines->deletePipeline()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/crm/pipelines/{id}/board`

- **Route Name**: `crm.pipelines.board`
- **Action**: `Modules\CRM\Http\Controllers\SalesPipelineController@board`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CRM\Http\Requests\SalesDashboardRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `granularity`: `['nullable', 'string', 'in:month,quarter']`
    - `year`: `['nullable', 'integer', 'between:2000,2100']`
    - `quarter`: `['nullable', 'integer', 'between:1,4']`
    - `month`: `['nullable', 'integer', 'between:1,12']`
    - `pipeline_id`: `['nullable', 'uuid', $this->tenantOwns('crm_pipelines')]`
    - `owner_user_id`: `['nullable', 'uuid', $this->tenantMember()]`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`
    - `forecast_category`: `['nullable', 'string', 'in:pipeline,best_case,commit,closed,omitted']`
    - `search`: `['nullable', 'string', 'max:100']`
    - `per_column`: `['nullable', 'integer', 'between:1,500']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\CRM\Http\Resources\OpportunityResource`
  - `id`: `$this->id`
  - `opportunity_number`: `$this->opportunity_number`
  - `name`: `$this->name`
  - `amount`: `(float) $this->amount`
  - `weighted_amount`: `(float) $this->expected_revenue`
  - `expected_revenue`: `(float) $this->expected_revenue`
  - `currency`: `$this->currency`
  - `probability`: `(float) $this->probability`
  - `forecast_category`: `$this->forecast_category`
  - `expected_close_date`: `$this->expected_close_date?->toDateString()`
  - `actual_close_date`: `$this->actual_close_date?->toDateString()`
  - `status`: `$this->status`
  - `win_loss_reason`: `$this->win_loss_reason`
  - `loss_reason_code`: `$this->loss_reason_code`
  - `loss_notes`: `$this->loss_notes`
  - `notes`: `$this->notes`
  - `notes_updated_at`: `$this->notes_updated_at?->toIso8601String()`
  - `pipeline_id`: `$this->pipeline_id`
  - `stage_id`: `$this->stage_id`
  - `board_position`: `(int) $this->board_position`
  - `owner_user_id`: `$this->owner_user_id`
  - `owner`: `$this->relationLoaded('owner') && $owner !== null ? ['id' => (string) $owner->getKey(), 'name' => $owner->name] : null`
  - `competitor`: `$this->competitor`
  - `discount_percentage`: `(float) $this->discount_percentage`
  - `approval_status`: `$this->approval_status`
  - `workflow_instance_id`: `$this->workflow_instance_id`
  - `account`: `$this->account ? ['id' => $this->account->id, 'name' => $this->account->name, 'tier' => $this->account->tier] : null`
  - `stage`: `$this->stage ? ['id' => $this->stage->id, 'code' => $this->stage->code, 'name' => $stage?->label(), 'default_probability' => (float) $stage?->default_probability, 'is_won' => (bool) $this->stage->is_won, 'is_lost' => (bool) $this->stage->is_lost] : null`
  - `sales_quote_id`: `$this->sales_quote_id`
  - `project_id`: `$this->project_id`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->boards->board()`, `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/crm/pricing-rules`

- **Route Name**: `crm.pricing-rules.index`
- **Action**: `Modules\CRM\Http\Controllers\PricingRuleController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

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

### `POST /api/v1/crm/pricing-rules`

- **Route Name**: `crm.pricing-rules.store`
- **Action**: `Modules\CRM\Http\Controllers\PricingRuleController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CRM\Http\Requests\SavePricingRuleRequest`
  - **Regole**:
    - `__raw__`: `return $this->forMethod(['name' => ['required', 'string', 'max:150'], 'rule_type' => ['required', Rule::in(PricingRule::Types)], 'min_quantity' => ['required', 'numeric', 'min:0', 'max:999999999'], 'partner_tier_code' => ['nullable', 'string', 'max:40'], 'discount_percent' => ['required', 'numeric', 'min:0', 'max:100'], 'priority' => ['sometimes', 'integer', 'min:1', 'max:9999'], 'valid_from' => ['nullable', 'date_format:Y-m-d'], 'valid_to' => ['nullable', 'date_format:Y-m-d', 'after_or_equal:valid_from'], 'is_active' => ['sometimes', 'boolean']]);`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/crm/pricing-rules/{id}`

- **Route Name**: `crm.pricing-rules.show`
- **Action**: `Modules\CRM\Http\Controllers\PricingRuleController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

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

### `PUT /api/v1/crm/pricing-rules/{id}`

- **Route Name**: `crm.pricing-rules.update`
- **Action**: `Modules\CRM\Http\Controllers\PricingRuleController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CRM\Http\Requests\SavePricingRuleRequest`
  - **Regole**:
    - `__raw__`: `return $this->forMethod(['name' => ['required', 'string', 'max:150'], 'rule_type' => ['required', Rule::in(PricingRule::Types)], 'min_quantity' => ['required', 'numeric', 'min:0', 'max:999999999'], 'partner_tier_code' => ['nullable', 'string', 'max:40'], 'discount_percent' => ['required', 'numeric', 'min:0', 'max:100'], 'priority' => ['sometimes', 'integer', 'min:1', 'max:9999'], 'valid_from' => ['nullable', 'date_format:Y-m-d'], 'valid_to' => ['nullable', 'date_format:Y-m-d', 'after_or_equal:valid_from'], 'is_active' => ['sometimes', 'boolean']]);`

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

### `DELETE /api/v1/crm/pricing-rules/{id}`

- **Route Name**: `crm.pricing-rules.destroy`
- **Action**: `Modules\CRM\Http\Controllers\PricingRuleController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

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

### `GET|HEAD /api/v1/crm/quote-configurations`

- **Route Name**: `crm.quote-configurations.index`
- **Action**: `Modules\CRM\Http\Controllers\QuoteConfigurationController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `status`: `['nullable', 'string']`
  - `opportunity_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/crm/quote-configurations`

- **Route Name**: `crm.quote-configurations.store`
- **Action**: `Modules\CRM\Http\Controllers\QuoteConfigurationController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CRM\Http\Requests\SaveQuoteConfigurationRequest`
  - **Regole**:
    - `__raw__`: `$needsPrice = $this->isMethod('POST') && $this->input('product_configuration_id') === null;
return $this->forMethod(['name' => ['required', 'string', 'max:200'], 'opportunity_id' => ['nullable', 'uuid', $this->ownRow('crm_opportunities')], 'product_configuration_id' => ['nullable', 'uuid'], 'partner_id' => ['nullable', 'uuid', $this->ownRow('crm_partners')], 'quantity' => [$this->isMethod('POST') && $this->input('product_configuration_id') !== null ? 'nullable' : 'required', 'numeric', 'gt:0', 'max:999999999'], 'unit_price' => [$needsPrice ? 'required' : 'nullable', 'numeric', 'min:0', 'max:9999999999'], 'currency' => ['sometimes', 'string', 'size:3'], 'extra_discount_percent' => ['sometimes', 'numeric', 'min:0', 'max:100']]);`

#### Response Schema (Status: 201, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', QuoteConfiguration::class`
- **Service / Action Calls**: `$this->quotes->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/crm/quote-configurations/preview`

- **Route Name**: `crm.quote-configurations.preview`
- **Action**: `Modules\CRM\Http\Controllers\QuoteConfigurationController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CRM\Http\Requests\SaveQuoteConfigurationRequest`
  - **Regole**:
    - `__raw__`: `$needsPrice = $this->isMethod('POST') && $this->input('product_configuration_id') === null;
return $this->forMethod(['name' => ['required', 'string', 'max:200'], 'opportunity_id' => ['nullable', 'uuid', $this->ownRow('crm_opportunities')], 'product_configuration_id' => ['nullable', 'uuid'], 'partner_id' => ['nullable', 'uuid', $this->ownRow('crm_partners')], 'quantity' => [$this->isMethod('POST') && $this->input('product_configuration_id') !== null ? 'nullable' : 'required', 'numeric', 'gt:0', 'max:999999999'], 'unit_price' => [$needsPrice ? 'required' : 'nullable', 'numeric', 'min:0', 'max:9999999999'], 'currency' => ['sometimes', 'string', 'size:3'], 'extra_discount_percent' => ['sometimes', 'numeric', 'min:0', 'max:100']]);`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->quotes->preview($this->tenantId(), $request->payload())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', QuoteConfiguration::class`
- **Service / Action Calls**: `$this->quotes->preview()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/crm/quote-configurations/{id}`

- **Route Name**: `crm.quote-configurations.show`
- **Action**: `Modules\CRM\Http\Controllers\QuoteConfigurationController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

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

### `PUT /api/v1/crm/quote-configurations/{id}`

- **Route Name**: `crm.quote-configurations.update`
- **Action**: `Modules\CRM\Http\Controllers\QuoteConfigurationController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CRM\Http\Requests\SaveQuoteConfigurationRequest`
  - **Regole**:
    - `__raw__`: `$needsPrice = $this->isMethod('POST') && $this->input('product_configuration_id') === null;
return $this->forMethod(['name' => ['required', 'string', 'max:200'], 'opportunity_id' => ['nullable', 'uuid', $this->ownRow('crm_opportunities')], 'product_configuration_id' => ['nullable', 'uuid'], 'partner_id' => ['nullable', 'uuid', $this->ownRow('crm_partners')], 'quantity' => [$this->isMethod('POST') && $this->input('product_configuration_id') !== null ? 'nullable' : 'required', 'numeric', 'gt:0', 'max:999999999'], 'unit_price' => [$needsPrice ? 'required' : 'nullable', 'numeric', 'min:0', 'max:9999999999'], 'currency' => ['sometimes', 'string', 'size:3'], 'extra_discount_percent' => ['sometimes', 'numeric', 'min:0', 'max:100']]);`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->quotes->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/crm/quote-configurations/{id}`

- **Route Name**: `crm.quote-configurations.destroy`
- **Action**: `Modules\CRM\Http\Controllers\QuoteConfigurationController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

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

### `POST /api/v1/crm/quote-configurations/{id}/approve`

- **Route Name**: `crm.quote-configurations.approve`
- **Action**: `Modules\CRM\Http\Controllers\QuoteConfigurationController@approve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->quotes->approve()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/crm/quote-configurations/{id}/reject`

- **Route Name**: `crm.quote-configurations.reject`
- **Action**: `Modules\CRM\Http\Controllers\QuoteConfigurationController@reject`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CRM\Http\Requests\DecisionReasonRequest`
  - **Regole**:
    - `reason`: `['required', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->quotes->reject()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/crm/quote-configurations/{id}/submit`

- **Route Name**: `crm.quote-configurations.submit`
- **Action**: `Modules\CRM\Http\Controllers\QuoteConfigurationController@submit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->quotes->submit()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/crm/reports/activities`

- **Route Name**: `crm.reports.activities`
- **Action**: `Modules\CRM\Http\Controllers\CrmReportController@activities`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `from`: `['nullable', 'date']`
  - `to`: `['nullable', 'date', 'after_or_equal:from']`
  - `assigned_user_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json($this->reports->activities((string) $this->tenantContext->getTenantId(), $filters))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->reports->activities()`, `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/crm/reports/conversion`

- **Route Name**: `crm.reports.conversion`
- **Action**: `Modules\CRM\Http\Controllers\CrmReportController@conversion`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `from`: `['nullable', 'date']`
  - `to`: `['nullable', 'date', 'after_or_equal:from']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json($this->reports->conversion((string) $this->tenantContext->getTenantId(), $filters))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->reports->conversion()`, `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/crm/reports/loss-analysis`

- **Route Name**: `crm.reports.loss-analysis`
- **Action**: `Modules\CRM\Http\Controllers\SalesForecastDashboardController@lossAnalysis`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CRM\Http\Requests\SalesDashboardRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `granularity`: `['nullable', 'string', 'in:month,quarter']`
    - `year`: `['nullable', 'integer', 'between:2000,2100']`
    - `quarter`: `['nullable', 'integer', 'between:1,4']`
    - `month`: `['nullable', 'integer', 'between:1,12']`
    - `pipeline_id`: `['nullable', 'uuid', $this->tenantOwns('crm_pipelines')]`
    - `owner_user_id`: `['nullable', 'uuid', $this->tenantMember()]`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`
    - `forecast_category`: `['nullable', 'string', 'in:pipeline,best_case,commit,closed,omitted']`
    - `search`: `['nullable', 'string', 'max:100']`
    - `per_column`: `['nullable', 'integer', 'between:1,500']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json($this->dashboard->lossAnalysis((string) $this->tenantContext->getTenantId(), $request->validated()))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->dashboard->lossAnalysis()`, `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/crm/reports/pipeline`

- **Route Name**: `crm.reports.pipeline`
- **Action**: `Modules\CRM\Http\Controllers\CrmReportController@pipeline`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `from`: `['nullable', 'date']`
  - `to`: `['nullable', 'date', 'after_or_equal:from']`
  - `owner_user_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json($this->reports->pipeline((string) $this->tenantContext->getTenantId(), $filters))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->reports->pipeline()`, `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/crm/routing-rules`

- **Route Name**: `crm.routing-rules.index`
- **Action**: `Modules\CRM\Http\Controllers\LeadRoutingRuleController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\CRM\Http\Resources\LeadRoutingRuleResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `priority`: `$this->priority`
  - `conditions`: `['countries' => $conditions['countries'] ?? [], 'regions' => $conditions['regions'] ?? [], 'product_lines' => $conditions['product_lines'] ?? [], 'employee_min' => $conditions['employee_min'] ?? null, 'employee_max' => $conditions['employee_max'] ?? null, 'ratings' => $conditions['ratings'] ?? []]`
  - `strategy`: `$this->strategy`
  - `assignee_user_ids`: `$this->assigneeIds()`
  - `is_default`: `$this->is_default`
  - `is_active`: `$this->is_active`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', LeadRoutingRule::class`
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($this->isRoutingRulesRoute($request))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/crm/routing-rules`

- **Route Name**: `crm.routing-rules.store`
- **Action**: `Modules\CRM\Http\Controllers\LeadRoutingRuleController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 201, 401, 403)
- **JsonResource**: `Modules\CRM\Http\Resources\LeadRoutingRuleResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `priority`: `$this->priority`
  - `conditions`: `['countries' => $conditions['countries'] ?? [], 'regions' => $conditions['regions'] ?? [], 'product_lines' => $conditions['product_lines'] ?? [], 'employee_min' => $conditions['employee_min'] ?? null, 'employee_max' => $conditions['employee_max'] ?? null, 'ratings' => $conditions['ratings'] ?? []]`
  - `strategy`: `$this->strategy`
  - `assignee_user_ids`: `$this->assigneeIds()`
  - `is_default`: `$this->is_default`
  - `is_active`: `$this->is_active`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', LeadRoutingRule::class`
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($this->isRoutingRulesRoute($request))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/crm/routing-rules/reorder`

- **Route Name**: `crm.routing-rules.reorder`
- **Action**: `Modules\CRM\Http\Controllers\LeadRoutingRuleController@reorder`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CRM\Http\Requests\ReorderLeadRoutingRulesRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `ids`: `['required', 'array', 'min:1', 'max:500']`
    - `ids.*`: `['uuid', 'distinct']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['message' => 'One or more routing rules do not exist.', 'errors' => ['ids' => ['One or more routing rules do not exist.']]], 422)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', LeadRoutingRule::class`
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($known !== count($ids))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/crm/routing-rules/{id}`

- **Route Name**: `crm.routing-rules.show`
- **Action**: `Modules\CRM\Http\Controllers\LeadRoutingRuleController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\CRM\Http\Resources\LeadRoutingRuleResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `priority`: `$this->priority`
  - `conditions`: `['countries' => $conditions['countries'] ?? [], 'regions' => $conditions['regions'] ?? [], 'product_lines' => $conditions['product_lines'] ?? [], 'employee_min' => $conditions['employee_min'] ?? null, 'employee_max' => $conditions['employee_max'] ?? null, 'ratings' => $conditions['ratings'] ?? []]`
  - `strategy`: `$this->strategy`
  - `assignee_user_ids`: `$this->assigneeIds()`
  - `is_default`: `$this->is_default`
  - `is_active`: `$this->is_active`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $rule`
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/crm/routing-rules/{id}`

- **Route Name**: `crm.routing-rules.update`
- **Action**: `Modules\CRM\Http\Controllers\LeadRoutingRuleController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\CRM\Http\Resources\LeadRoutingRuleResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `priority`: `$this->priority`
  - `conditions`: `['countries' => $conditions['countries'] ?? [], 'regions' => $conditions['regions'] ?? [], 'product_lines' => $conditions['product_lines'] ?? [], 'employee_min' => $conditions['employee_min'] ?? null, 'employee_max' => $conditions['employee_max'] ?? null, 'ratings' => $conditions['ratings'] ?? []]`
  - `strategy`: `$this->strategy`
  - `assignee_user_ids`: `$this->assigneeIds()`
  - `is_default`: `$this->is_default`
  - `is_active`: `$this->is_active`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $rule`
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($this->isRoutingRulesRoute($request))`
  - Branch: `if ($request->has('conditions'))`
  - Branch: `if (array_key_exists('assignee_user_ids', $data))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/crm/routing-rules/{id}`

- **Route Name**: `crm.routing-rules.destroy`
- **Action**: `Modules\CRM\Http\Controllers\LeadRoutingRuleController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 204, 401, 403, 404)
- **Inline Response**: `response()->json(null, 204)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $rule`
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($this->isRoutingRulesRoute($request))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/crm/sales-quotas`

- **Route Name**: `crm.sales-quotas.index`
- **Action**: `Modules\CRM\Http\Controllers\SalesQuotaController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `assignee_id`: `['nullable', 'uuid']`
  - `territory_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\CRM\Http\Resources\CrmRecordResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', SalesQuota::class`
- **Service / Action Calls**: `$this->quotas->attainment()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/crm/sales-quotas`

- **Route Name**: `crm.sales-quotas.store`
- **Action**: `Modules\CRM\Http\Controllers\SalesQuotaController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CRM\Http\Requests\SaveSalesQuotaRequest`
  - **Regole**:
    - `__raw__`: `return $this->forMethod(['user_id' => ['required', 'uuid', Rule::exists('tenant_user', 'user_id')->where('tenant_id', (string) app(TenantContext::class)->getTenantId())], 'territory_id' => ['nullable', 'uuid', $this->ownRow('crm_territories')], 'period_start' => ['required', 'date_format:Y-m-d'], 'period_end' => ['required', 'date_format:Y-m-d', 'after_or_equal:period_start'], 'target_amount' => ['required', 'numeric', 'gt:0', 'max:9999999999999'], 'currency' => ['sometimes', 'string', 'size:3'], 'notes' => ['nullable', 'string', 'max:2000']]);`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/crm/sales-quotas/{id}`

- **Route Name**: `crm.sales-quotas.show`
- **Action**: `Modules\CRM\Http\Controllers\SalesQuotaController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->quotas->attainment()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/crm/sales-quotas/{id}`

- **Route Name**: `crm.sales-quotas.update`
- **Action**: `Modules\CRM\Http\Controllers\SalesQuotaController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CRM\Http\Requests\SaveSalesQuotaRequest`
  - **Regole**:
    - `__raw__`: `return $this->forMethod(['user_id' => ['required', 'uuid', Rule::exists('tenant_user', 'user_id')->where('tenant_id', (string) app(TenantContext::class)->getTenantId())], 'territory_id' => ['nullable', 'uuid', $this->ownRow('crm_territories')], 'period_start' => ['required', 'date_format:Y-m-d'], 'period_end' => ['required', 'date_format:Y-m-d', 'after_or_equal:period_start'], 'target_amount' => ['required', 'numeric', 'gt:0', 'max:9999999999999'], 'currency' => ['sometimes', 'string', 'size:3'], 'notes' => ['nullable', 'string', 'max:2000']]);`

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

### `DELETE /api/v1/crm/sales-quotas/{id}`

- **Route Name**: `crm.sales-quotas.destroy`
- **Action**: `Modules\CRM\Http\Controllers\SalesQuotaController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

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

### `GET|HEAD /api/v1/crm/scoring-rules`

- **Route Name**: `crm.scoring-rules.index`
- **Action**: `Modules\CRM\Http\Controllers\LeadScoringRuleController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `category`
  - `is_active`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\CRM\Http\Resources\LeadScoringRuleResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `category`: `$this->category`
  - `field`: `$this->field`
  - `event_type`: `$this->event_type`
  - `operator`: `$this->operator`
  - `value`: `$this->value`
  - `points`: `$this->points`
  - `max_applications`: `$this->max_applications`
  - `decay_days`: `$this->decay_days`
  - `is_active`: `$this->is_active`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', LeadScoringRule::class`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled('category'))`
  - Branch: `if ($request->has('is_active'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/crm/scoring-rules`

- **Route Name**: `crm.scoring-rules.store`
- **Action**: `Modules\CRM\Http\Controllers\LeadScoringRuleController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CRM\Http\Requests\StoreLeadScoringRuleRequest`
  - `authorize()`: `return true;
// enforced by LeadScoringRulePolicy in the controller`
  - **Regole**:
    - `code`: `[$required, 'string', 'max:50', 'regex:/^[A-Za-z0-9_.-]+$/', Rule::unique('crm_lead_scoring_rules', 'code')->where('tenant_id', $tenantId)->whereNull('deleted_at')->ignore(is_string($ruleId) ? $ruleId : null)]`
    - `name`: `[$required, 'string', 'max:150']`
    - `category`: `[$required, 'string', Rule::in(LeadScoringRule::CATEGORIES)]`
    - `field`: `['nullable', 'string', 'max:100']`
    - `event_type`: `['nullable', 'string', Rule::in(LeadActivityEvent::TYPES)]`
    - `operator`: `[$required, 'string', Rule::in(LeadScoringRule::OPERATORS)]`
    - `value`: `['nullable']`
    - `points`: `[$required, 'integer', 'between:-100,100']`
    - `max_applications`: `['nullable', 'integer', 'min:1', 'max:1000']`
    - `decay_days`: `['nullable', 'integer', 'min:1', 'max:3650']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\CRM\Http\Resources\LeadScoringRuleResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `category`: `$this->category`
  - `field`: `$this->field`
  - `event_type`: `$this->event_type`
  - `operator`: `$this->operator`
  - `value`: `$this->value`
  - `points`: `$this->points`
  - `max_applications`: `$this->max_applications`
  - `decay_days`: `$this->decay_days`
  - `is_active`: `$this->is_active`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', LeadScoringRule::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/crm/scoring-rules/preview`

- **Route Name**: `crm.scoring-rules.preview`
- **Action**: `Modules\CRM\Http\Controllers\LeadScoringRuleController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `lead_id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CRM\Http\Requests\PreviewLeadScoreRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `lead_id`: `['nullable', 'uuid', 'required_without:lead']`
    - `lead`: `['nullable', 'array', 'required_without:lead_id']`
    - `lead.first_name`: `['nullable', 'string', 'max:100']`
    - `lead.last_name`: `['nullable', 'string', 'max:100']`
    - `lead.company_name`: `['nullable', 'string', 'max:200']`
    - `lead.title`: `['nullable', 'string', 'max:100']`
    - `lead.email`: `['nullable', 'email', 'max:150']`
    - `lead.phone`: `['nullable', 'string', 'max:50']`
    - `lead.website`: `['nullable', 'string', 'max:255']`
    - `lead.country`: `['nullable', 'string', 'size:2']`
    - `lead.estimated_budget`: `['nullable', 'numeric', 'min:0']`
    - `lead.vat_number`: `['nullable', 'string', 'max:30']`
    - `lead.industry`: `['nullable', 'string', 'max:100']`
    - `lead.employee_count`: `['nullable', 'integer', 'min:0']`
    - `lead.annual_revenue_estimate`: `['nullable', 'numeric', 'min:0']`
    - `lead.state_region`: `['nullable', 'string', 'max:50']`
    - `lead.product_line`: `['nullable', 'string', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['score' => $result->score, 'rating' => $result->rating, 'breakdown' => $result->breakdown])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', LeadScoringRule::class`
- **Service / Action Calls**: `$this->scoring->evaluate()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled('lead_id'))`
  - Branch: `else (ramo negativo di `$request->filled('lead_id')`)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/crm/scoring-rules/{id}`

- **Route Name**: `crm.scoring-rules.show`
- **Action**: `Modules\CRM\Http\Controllers\LeadScoringRuleController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\CRM\Http\Resources\LeadScoringRuleResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `category`: `$this->category`
  - `field`: `$this->field`
  - `event_type`: `$this->event_type`
  - `operator`: `$this->operator`
  - `value`: `$this->value`
  - `points`: `$this->points`
  - `max_applications`: `$this->max_applications`
  - `decay_days`: `$this->decay_days`
  - `is_active`: `$this->is_active`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $rule`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/crm/scoring-rules/{id}`

- **Route Name**: `crm.scoring-rules.update`
- **Action**: `Modules\CRM\Http\Controllers\LeadScoringRuleController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CRM\Http\Requests\StoreLeadScoringRuleRequest`
  - `authorize()`: `return true;
// enforced by LeadScoringRulePolicy in the controller`
  - **Regole**:
    - `code`: `[$required, 'string', 'max:50', 'regex:/^[A-Za-z0-9_.-]+$/', Rule::unique('crm_lead_scoring_rules', 'code')->where('tenant_id', $tenantId)->whereNull('deleted_at')->ignore(is_string($ruleId) ? $ruleId : null)]`
    - `name`: `[$required, 'string', 'max:150']`
    - `category`: `[$required, 'string', Rule::in(LeadScoringRule::CATEGORIES)]`
    - `field`: `['nullable', 'string', 'max:100']`
    - `event_type`: `['nullable', 'string', Rule::in(LeadActivityEvent::TYPES)]`
    - `operator`: `[$required, 'string', Rule::in(LeadScoringRule::OPERATORS)]`
    - `value`: `['nullable']`
    - `points`: `[$required, 'integer', 'between:-100,100']`
    - `max_applications`: `['nullable', 'integer', 'min:1', 'max:1000']`
    - `decay_days`: `['nullable', 'integer', 'min:1', 'max:3650']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\CRM\Http\Resources\LeadScoringRuleResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `category`: `$this->category`
  - `field`: `$this->field`
  - `event_type`: `$this->event_type`
  - `operator`: `$this->operator`
  - `value`: `$this->value`
  - `points`: `$this->points`
  - `max_applications`: `$this->max_applications`
  - `decay_days`: `$this->decay_days`
  - `is_active`: `$this->is_active`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $rule`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/crm/scoring-rules/{id}`

- **Route Name**: `crm.scoring-rules.destroy`
- **Action**: `Modules\CRM\Http\Controllers\LeadScoringRuleController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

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

### `GET|HEAD /api/v1/crm/segments`

- **Route Name**: `crm.segments.index`
- **Action**: `Modules\CRM\Http\Controllers\SegmentController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $segments->map(fn(Segment $segment): array => $this->present($segment))->values()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/crm/segments`

- **Route Name**: `crm.segments.store`
- **Action**: `Modules\CRM\Http\Controllers\SegmentController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `name`
  - `description`
  - `entity`
  - `filters`
  - `is_active` (default: `true`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CRM\Http\Requests\SaveSegmentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `[$required, 'string', 'max:150']`
    - `description`: `['nullable', 'string']`
    - `entity`: `[$this->isMethod('post') ? 'required' : 'prohibited', Rule::in(Segment::Entities)]`
    - `filters`: `[$required, 'array']`
    - `filters.*`: `['array']`
    - `filters.*.field`: `['sometimes', 'string']`
    - `filters.*.operator`: `['sometimes', 'string']`
    - `filters.*.value`: `['sometimes', 'nullable']`
    - `filters.*.channel`: `['sometimes', 'string']`
    - `filters.*.purpose`: `['sometimes', 'string']`
    - `is_active`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `response()->json($this->present($segment), 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/crm/segments/{id}`

- **Route Name**: `crm.segments.show`
- **Action**: `Modules\CRM\Http\Controllers\SegmentController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json([...$this->present($segment), 'member_count' => $this->segmentService->query($segment)->count()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`, `$this->segmentService->query()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT|PATCH /api/v1/crm/segments/{id}`

- **Route Name**: `crm.segments.update`
- **Action**: `Modules\CRM\Http\Controllers\SegmentController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `filters`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CRM\Http\Requests\SaveSegmentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `[$required, 'string', 'max:150']`
    - `description`: `['nullable', 'string']`
    - `entity`: `[$this->isMethod('post') ? 'required' : 'prohibited', Rule::in(Segment::Entities)]`
    - `filters`: `[$required, 'array']`
    - `filters.*`: `['array']`
    - `filters.*.field`: `['sometimes', 'string']`
    - `filters.*.operator`: `['sometimes', 'string']`
    - `filters.*.value`: `['sometimes', 'nullable']`
    - `filters.*.channel`: `['sometimes', 'string']`
    - `filters.*.purpose`: `['sometimes', 'string']`
    - `is_active`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json($this->present($segment))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->has('filters'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/crm/segments/{id}`

- **Route Name**: `crm.segments.destroy`
- **Action**: `Modules\CRM\Http\Controllers\SegmentController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 204, 401, 403, 404)
- **Inline Response**: `response()->json(null, 204)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/crm/segments/{id}/members`

- **Route Name**: `crm.segments.members`
- **Action**: `Modules\CRM\Http\Controllers\SegmentController@members`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\CRM\Http\Resources\ContactMasterDataResource`
  - `id`: `$this->id`
  - `type`: `$this->type`
  - `company_name`: `$this->company_name`
  - `first_name`: `$this->first_name`
  - `last_name`: `$this->last_name`
  - `display_name`: `$this->company_name ?: trim("{$this->first_name} {$this->last_name}")`
  - `vat_number`: `$this->vat_number`
  - `fiscal_code`: `$this->fiscal_code`
  - `email`: `$this->email`
  - `phone`: `$this->phone`
  - `pec`: `$this->pec`
  - `sdi_code`: `$this->sdi_code`
  - `country`: `$this->country`
- **JsonResource**: `Modules\CRM\Http\Resources\LeadResource`
  - `id`: `$this->id`
  - `first_name`: `$this->first_name`
  - `last_name`: `$this->last_name`
  - `full_name`: `$this->full_name`
  - `company_name`: `$this->company_name`
  - `title`: `$this->title`
  - `email`: `$this->email`
  - `phone`: `$this->phone`
  - `website`: `$this->website`
  - `country`: `$this->country`
  - `status`: `$this->status`
  - `score`: `$this->score`
  - `rating`: `$this->rating`
  - `rating_label`: `LeadScoringService::labelFor($this->rating)`
  - `score_breakdown`: `$this->score_breakdown['items'] ?? $this->score_breakdown ?? []`
  - `score_model`: `$this->score_breakdown['model'] ?? null`
  - `score_calculated_at`: `$this->score_calculated_at?->toIso8601String()`
  - `scored_at`: `($this->scored_at ?? $this->score_calculated_at)?->toIso8601String()`
  - `assigned_user_id`: `$this->assigned_user_id`
  - `assigned_at`: `$this->assigned_at?->toIso8601String()`
  - `duplicate_of_id`: `$this->duplicate_of_id`
  - `vat_number`: `$this->vat_number`
  - `phone_e164`: `$this->phone_e164`
  - `industry`: `$this->industry`
  - `region`: `$this->region`
  - `state_region`: `$this->state_region ?? $this->region`
  - `product_line`: `$this->product_line`
  - `company_size`: `$this->company_size`
  - `employee_count`: `$this->employee_count ?? $this->company_size`
  - `estimated_revenue`: `$this->estimated_revenue`
  - `annual_revenue_estimate`: `$this->annual_revenue_estimate ?? $this->estimated_revenue`
  - `last_activity_at`: `$this->last_activity_at?->toIso8601String()`
  - `merged_into_lead_id`: `$this->merged_into_lead_id`
  - `email_opens`: `$this->email_opens`
  - `catalog_downloads`: `$this->catalog_downloads`
  - `site_visits`: `$this->site_visits`
  - `estimated_budget`: `$this->estimated_budget`
  - `lead_source`: `$this->leadSource ? ['id' => $this->leadSource->id, 'code' => $this->leadSource->code, 'name' => $this->leadSource->name] : null`
  - `converted_at`: `$this->converted_at?->toIso8601String()`
  - `converted_account_id`: `$this->converted_account_id`
  - `converted_contact_id`: `$this->converted_contact_id`
  - `converted_opportunity_id`: `$this->converted_opportunity_id`
  - `tags`: `$this->tags`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`, `$this->segmentService->query()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/crm/territories`

- **Route Name**: `crm.territories.index`
- **Action**: `Modules\CRM\Http\Controllers\SalesTerritoryController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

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

### `POST /api/v1/crm/territories`

- **Route Name**: `crm.territories.store`
- **Action**: `Modules\CRM\Http\Controllers\SalesTerritoryController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CRM\Http\Requests\SaveSalesTerritoryRequest`
  - **Regole**:
    - `__raw__`: `$unique = Rule::unique('crm_territories', 'code')->where('tenant_id', (string) app(TenantContext::class)->getTenantId())->whereNull('deleted_at');
return $this->forMethod(['code' => ['required', 'string', 'max:40', $this->isMethod('PUT') ? $unique->ignore($this->route('id')) : $unique], 'name' => ['required', 'string', 'max:150'], 'owner_user_id' => ['nullable', 'uuid', Rule::exists('tenant_user', 'user_id')->where('tenant_id', (string) app(TenantContext::class)->getTenantId())], 'criteria' => ['nullable', 'array:countries,industries,tiers'], 'criteria.countries' => ['sometimes', 'array'], 'criteria.countries.*' => ['string', 'size:2'], 'criteria.industries' => ['sometimes', 'array'], 'criteria.industries.*' => ['string', 'max:100'], 'criteria.tiers' => ['sometimes', 'array'], 'criteria.tiers.*' => ['string', 'max:30'], 'priority' => ['sometimes', 'integer', 'min:1', 'max:9999'], 'is_active' => ['sometimes', 'boolean']]);`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/crm/territories/assign`

- **Route Name**: `crm.territories.assign`
- **Action**: `Modules\CRM\Http\Controllers\SalesTerritoryController@assign`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $this->territories->assignAll($this->tenantId())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', SalesTerritory::class`
- **Service / Action Calls**: `$this->territories->assignAll()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/crm/territories/{id}`

- **Route Name**: `crm.territories.show`
- **Action**: `Modules\CRM\Http\Controllers\SalesTerritoryController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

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

### `PUT /api/v1/crm/territories/{id}`

- **Route Name**: `crm.territories.update`
- **Action**: `Modules\CRM\Http\Controllers\SalesTerritoryController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CRM\Http\Requests\SaveSalesTerritoryRequest`
  - **Regole**:
    - `__raw__`: `$unique = Rule::unique('crm_territories', 'code')->where('tenant_id', (string) app(TenantContext::class)->getTenantId())->whereNull('deleted_at');
return $this->forMethod(['code' => ['required', 'string', 'max:40', $this->isMethod('PUT') ? $unique->ignore($this->route('id')) : $unique], 'name' => ['required', 'string', 'max:150'], 'owner_user_id' => ['nullable', 'uuid', Rule::exists('tenant_user', 'user_id')->where('tenant_id', (string) app(TenantContext::class)->getTenantId())], 'criteria' => ['nullable', 'array:countries,industries,tiers'], 'criteria.countries' => ['sometimes', 'array'], 'criteria.countries.*' => ['string', 'size:2'], 'criteria.industries' => ['sometimes', 'array'], 'criteria.industries.*' => ['string', 'max:100'], 'criteria.tiers' => ['sometimes', 'array'], 'criteria.tiers.*' => ['string', 'max:30'], 'priority' => ['sometimes', 'integer', 'min:1', 'max:9999'], 'is_active' => ['sometimes', 'boolean']]);`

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

### `DELETE /api/v1/crm/territories/{id}`

- **Route Name**: `crm.territories.destroy`
- **Action**: `Modules\CRM\Http\Controllers\SalesTerritoryController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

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

### `GET|HEAD /api/v1/crm/territories/{id}/accounts`

- **Route Name**: `crm.territories.accounts`
- **Action**: `Modules\CRM\Http\Controllers\SalesTerritoryController@accounts`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'account:id,name,account_number,industry,tier'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/webhooks/crm/leads/{sourceId}`

- **Route Name**: `crm.webhooks.leads.verify`
- **Action**: `Modules\CRM\Http\Controllers\LeadWebhookController@verifySubscription`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:crm-lead-webhook`

#### Parametri di Route e Query String
- **Route Params**: `sourceId`
- **Query/Input Estratti**:
  - `hub_mode` (default: `''`)
  - `hub_verify_token` (default: `''`)
  - `hub_challenge` (default: `''`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($source === null)`
  - Branch: `if (!$source->is_active || $source->type !== 'meta_lead_ads' || $mode !== 'subscribe' || $challenge === '' || !$source->verifyApiKey($token))`
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/webhooks/crm/leads/{sourceId}`

- **Route Name**: `crm.webhooks.leads.store`
- **Action**: `Modules\CRM\Http\Controllers\LeadWebhookController@store`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:crm-lead-webhook`

#### Parametri di Route e Query String
- **Route Params**: `sourceId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **Inline Response**: `response()->json(['data' => $result->toArray()], $result->isCreated() ? 201 : 200)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->runWithTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($source === null)`
  - Branch: `if (!$source->is_active || !$tenant instanceof Tenant || !$intake->verify($request, $source))`
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/webhooks/crm/leads/{sourceId}/events`

- **Route Name**: `crm.webhooks.leads.events`
- **Action**: `Modules\CRM\Http\Controllers\LeadWebhookController@events`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:crm-lead-webhook`

#### Parametri di Route e Query String
- **Route Params**: `sourceId`
- **Query/Input Estratti**:
  - `_api_key`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **Inline Response**: `response()->json(['message' => 'Lead not found.'], 404)`
- **Inline Response**: `response()->json(['data' => $result], $created ? 201 : 200)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->runWithTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($source === null)`
  - Branch: `if ($request->headers->has('X-Api-Key') || $request->input('_api_key') !== null)`
  - Branch: `if (!$source->is_active || !$tenant instanceof Tenant || !$intake->verify($request, $source))`
  - Branch: `if ($result === null)`
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/webhooks/leads/{token}`

- **Route Name**: `webhooks.leads.verify`
- **Action**: `Modules\CRM\Http\Controllers\LeadWebhookController@verify`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:300,1`

#### Parametri di Route e Query String
- **Route Params**: `token`
- **Query/Input Estratti**:
  - `hub_mode`
  - `hub_verify_token`
  - `hub_challenge`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 403, 404)
- **Inline Response**: `response()->json(['message' => 'Forbidden'], 403)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($endpoint === null || $request->query('hub_mode') !== 'subscribe' || !hash_equals((string) $endpoint->secret, (string) $request->query('hub_verify_token')))`
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/webhooks/leads/{token}`

- **Route Name**: `webhooks.leads.receive`
- **Action**: `Modules\CRM\Http\Controllers\LeadWebhookController@receive`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:300,1`

#### Parametri di Route e Query String
- **Route Params**: `token`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 404, 422)
- **JsonResource**: `Modules\CRM\Http\Resources\LeadResource`
  - `id`: `$this->id`
  - `first_name`: `$this->first_name`
  - `last_name`: `$this->last_name`
  - `full_name`: `$this->full_name`
  - `company_name`: `$this->company_name`
  - `title`: `$this->title`
  - `email`: `$this->email`
  - `phone`: `$this->phone`
  - `website`: `$this->website`
  - `country`: `$this->country`
  - `status`: `$this->status`
  - `score`: `$this->score`
  - `rating`: `$this->rating`
  - `rating_label`: `LeadScoringService::labelFor($this->rating)`
  - `score_breakdown`: `$this->score_breakdown['items'] ?? $this->score_breakdown ?? []`
  - `score_model`: `$this->score_breakdown['model'] ?? null`
  - `score_calculated_at`: `$this->score_calculated_at?->toIso8601String()`
  - `scored_at`: `($this->scored_at ?? $this->score_calculated_at)?->toIso8601String()`
  - `assigned_user_id`: `$this->assigned_user_id`
  - `assigned_at`: `$this->assigned_at?->toIso8601String()`
  - `duplicate_of_id`: `$this->duplicate_of_id`
  - `vat_number`: `$this->vat_number`
  - `phone_e164`: `$this->phone_e164`
  - `industry`: `$this->industry`
  - `region`: `$this->region`
  - `state_region`: `$this->state_region ?? $this->region`
  - `product_line`: `$this->product_line`
  - `company_size`: `$this->company_size`
  - `employee_count`: `$this->employee_count ?? $this->company_size`
  - `estimated_revenue`: `$this->estimated_revenue`
  - `annual_revenue_estimate`: `$this->annual_revenue_estimate ?? $this->estimated_revenue`
  - `last_activity_at`: `$this->last_activity_at?->toIso8601String()`
  - `merged_into_lead_id`: `$this->merged_into_lead_id`
  - `email_opens`: `$this->email_opens`
  - `catalog_downloads`: `$this->catalog_downloads`
  - `site_visits`: `$this->site_visits`
  - `estimated_budget`: `$this->estimated_budget`
  - `lead_source`: `$this->leadSource ? ['id' => $this->leadSource->id, 'code' => $this->leadSource->code, 'name' => $this->leadSource->name] : null`
  - `converted_at`: `$this->converted_at?->toIso8601String()`
  - `converted_account_id`: `$this->converted_account_id`
  - `converted_contact_id`: `$this->converted_contact_id`
  - `converted_opportunity_id`: `$this->converted_opportunity_id`
  - `tags`: `$this->tags`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->setTenant()`, `$this->leadService->captureLeadWithOutcome()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($endpoint === null)`
  - Branch: `if (!$this->isAuthentic($request, $endpoint))`
  - Branch: `if ($tenant === null)`
  - Branch: `if (empty($fields['email']) && empty($fields['phone']))`
  - Branch: `if ($event !== null && isset(self::BEHAVIOUR_EVENTS[$event]))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

