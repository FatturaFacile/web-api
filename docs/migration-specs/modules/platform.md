# Modulo: PLATFORM

Totale endpoint: **89**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/auth/passkeys` | `api.v1.iam.passkeys.index` | `Modules\Platform\Identity\Http\Controllers\PasskeyController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/auth/passkeys` | `api.v1.iam.passkeys.store` | `Modules\Platform\Identity\Http\Controllers\PasskeyController@register` | `api, Illuminate\Routing\Middleware\ThrottleRequests:6,1, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/auth/passkeys/login` | `api.v1.passkeys.login` | `Modules\Platform\Identity\Http\Controllers\PasskeyController@login` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:login` |
| `POST` | `/api/v1/auth/passkeys/login/options` | `api.v1.passkeys.login.options` | `Modules\Platform\Identity\Http\Controllers\PasskeyController@loginOptions` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:login` |
| `POST` | `/api/v1/auth/passkeys/options` | `api.v1.iam.passkeys.options` | `Modules\Platform\Identity\Http\Controllers\PasskeyController@registrationOptions` | `api, Illuminate\Routing\Middleware\ThrottleRequests:6,1, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `PATCH` | `/api/v1/auth/passkeys/{id}` | `api.v1.iam.passkeys.rename` | `Modules\Platform\Identity\Http\Controllers\PasskeyController@rename` | `api, Illuminate\Routing\Middleware\ThrottleRequests:20,1, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `DELETE` | `/api/v1/auth/passkeys/{id}` | `api.v1.iam.passkeys.destroy` | `Modules\Platform\Identity\Http\Controllers\PasskeyController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/documents/{type}/{id}/locale` | `api.v1.localization.documents.locale.show` | `Modules\Platform\Localization\Http\Controllers\DocumentLocaleController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, Modules\Platform\Localization\Http\Middleware\ResolveRequestLocale` |
| `PUT` | `/api/v1/documents/{type}/{id}/locale` | `api.v1.localization.documents.locale.update` | `Modules\Platform\Localization\Http\Controllers\DocumentLocaleController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, Modules\Platform\Localization\Http\Middleware\ResolveRequestLocale` |
| `GET|HEAD` | `/api/v1/i18n/admin/entries` | `api.v1.i18n.admin.entries` | `Modules\Platform\Localization\Customizer\Http\Controllers\CustomizerAdminController@entries` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, Modules\Platform\Localization\Http\Middleware\ResolveRequestLocale` |
| `GET|HEAD` | `/api/v1/i18n/admin/export` | `api.v1.i18n.admin.export` | `Modules\Platform\Localization\Customizer\Http\Controllers\CustomizerAdminController@export` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, Modules\Platform\Localization\Http\Middleware\ResolveRequestLocale` |
| `POST` | `/api/v1/i18n/admin/import` | `api.v1.i18n.admin.import` | `Modules\Platform\Localization\Customizer\Http\Controllers\CustomizerAdminController@import` | `api, Illuminate\Routing\Middleware\ThrottleRequests:20,1, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, Modules\Platform\Localization\Http\Middleware\ResolveRequestLocale` |
| `PUT` | `/api/v1/i18n/admin/overrides` | `api.v1.i18n.admin.overrides.upsert` | `Modules\Platform\Localization\Customizer\Http\Controllers\CustomizerAdminController@upsert` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, Modules\Platform\Localization\Http\Middleware\ResolveRequestLocale` |
| `DELETE` | `/api/v1/i18n/admin/overrides` | `api.v1.i18n.admin.overrides.destroy` | `Modules\Platform\Localization\Customizer\Http\Controllers\CustomizerAdminController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, Modules\Platform\Localization\Http\Middleware\ResolveRequestLocale` |
| `GET|HEAD` | `/api/v1/i18n/admin/presets` | `api.v1.i18n.admin.presets.index` | `Modules\Platform\Localization\Customizer\Http\Controllers\CustomizerPresetController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, Modules\Platform\Localization\Http\Middleware\ResolveRequestLocale` |
| `POST` | `/api/v1/i18n/admin/presets/{presetCode}/apply` | `api.v1.i18n.admin.presets.apply` | `Modules\Platform\Localization\Customizer\Http\Controllers\CustomizerPresetController@apply` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, Modules\Platform\Localization\Http\Middleware\ResolveRequestLocale` |
| `GET|HEAD` | `/api/v1/i18n/admin/presets/{presetCode}/preview` | `api.v1.i18n.admin.presets.preview` | `Modules\Platform\Localization\Customizer\Http\Controllers\CustomizerPresetController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, Modules\Platform\Localization\Http\Middleware\ResolveRequestLocale` |
| `POST` | `/api/v1/i18n/admin/presets/{presetCode}/rollback` | `api.v1.i18n.admin.presets.rollback` | `Modules\Platform\Localization\Customizer\Http\Controllers\CustomizerPresetController@rollback` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, Modules\Platform\Localization\Http\Middleware\ResolveRequestLocale` |
| `GET|HEAD` | `/api/v1/i18n/bundles/{locale}` | `api.v1.i18n.bundles.show` | `Modules\Platform\Localization\Customizer\Http\Controllers\BundleController@show` | `api, Illuminate\Routing\Middleware\ThrottleRequests:240,1` |
| `GET|HEAD` | `/api/v1/i18n/dictionary` | `api.v1.i18n.dictionary` | `Modules\Platform\Localization\Http\Controllers\DictionaryController@show` | `api, Illuminate\Routing\Middleware\ThrottleRequests:240,1` |
| `GET|HEAD` | `/api/v1/i18n/overrides/export` | `api.v1.i18n.overrides.export` | `Modules\Platform\Localization\Customizer\Http\Controllers\CustomizerAdminController@export` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, Modules\Platform\Localization\Http\Middleware\ResolveRequestLocale` |
| `POST` | `/api/v1/i18n/overrides/import` | `api.v1.i18n.overrides.import` | `Modules\Platform\Localization\Customizer\Http\Controllers\CustomizerAdminController@import` | `api, Illuminate\Routing\Middleware\ThrottleRequests:20,1, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, Modules\Platform\Localization\Http\Middleware\ResolveRequestLocale` |
| `GET|HEAD` | `/api/v1/i18n/realtime` | `api.v1.i18n.realtime` | `Modules\Platform\Localization\Customizer\Http\Controllers\CustomizerAdminController@realtime` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, Modules\Platform\Localization\Http\Middleware\ResolveRequestLocale` |
| `GET|HEAD` | `/api/v1/platform/notification-alert-rules` | `api.v1.platform.notification-alert-rules.index` | `Modules\Platform\Http\Controllers\NotificationAlertRuleController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:platform` |
| `POST` | `/api/v1/platform/notification-alert-rules` | `api.v1.platform.notification-alert-rules.store` | `Modules\Platform\Http\Controllers\NotificationAlertRuleController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:platform` |
| `PUT` | `/api/v1/platform/notification-alert-rules/{id}` | `api.v1.platform.notification-alert-rules.update` | `Modules\Platform\Http\Controllers\NotificationAlertRuleController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:platform` |
| `DELETE` | `/api/v1/platform/notification-alert-rules/{id}` | `api.v1.platform.notification-alert-rules.destroy` | `Modules\Platform\Http\Controllers\NotificationAlertRuleController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:platform` |
| `GET|HEAD` | `/api/v1/platform/notifications` | `api.v1.platform.notifications.index` | `Modules\Platform\Http\Controllers\NotificationController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/platform/notifications/branding` | `api.v1.platform.notifications.branding.show` | `Modules\Platform\Http\Controllers\NotificationTemplateController@branding` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:platform` |
| `PUT` | `/api/v1/platform/notifications/branding` | `api.v1.platform.notifications.branding.update` | `Modules\Platform\Http\Controllers\NotificationTemplateController@updateBranding` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:platform` |
| `DELETE` | `/api/v1/platform/notifications/channels/telegram` | `api.v1.platform.notifications.telegram.unlink` | `Modules\Platform\Http\Controllers\NotificationChannelController@unlinkTelegram` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/platform/notifications/channels/telegram/link` | `api.v1.platform.notifications.telegram.link` | `Modules\Platform\Http\Controllers\NotificationChannelController@linkTelegram` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/platform/notifications/deliveries` | `api.v1.platform.notifications.deliveries.index` | `Modules\Platform\Http\Controllers\NotificationChannelController@deliveries` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/platform/notifications/deliveries/{id}/retry` | `api.v1.platform.notifications.deliveries.retry` | `Modules\Platform\Http\Controllers\NotificationChannelController@retryDelivery` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/platform/notifications/devices` | `api.v1.platform.notifications.devices.index` | `Modules\Platform\Http\Controllers\NotificationChannelController@devices` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/platform/notifications/devices` | `api.v1.platform.notifications.devices.store` | `Modules\Platform\Http\Controllers\NotificationChannelController@registerDevice` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `DELETE` | `/api/v1/platform/notifications/devices/{id}` | `api.v1.platform.notifications.devices.destroy` | `Modules\Platform\Http\Controllers\NotificationChannelController@destroyDevice` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/platform/notifications/preferences` | `api.v1.platform.notifications.preferences.show` | `Modules\Platform\Http\Controllers\NotificationController@preferences` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `PUT` | `/api/v1/platform/notifications/preferences` | `api.v1.platform.notifications.preferences.update` | `Modules\Platform\Http\Controllers\NotificationController@updatePreferences` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/platform/notifications/read-all` | `api.v1.platform.notifications.read-all` | `Modules\Platform\Http\Controllers\NotificationController@markAllRead` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/platform/notifications/read-bulk` | `api.v1.platform.notifications.read-bulk` | `Modules\Platform\Http\Controllers\NotificationController@bulkMarkRead` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/platform/notifications/realtime` | `api.v1.platform.notifications.realtime` | `Modules\Platform\Http\Controllers\NotificationController@realtime` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/platform/notifications/settings` | `api.v1.platform.notifications.settings.show` | `Modules\Platform\Http\Controllers\NotificationController@settings` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `PUT` | `/api/v1/platform/notifications/settings` | `api.v1.platform.notifications.settings.update` | `Modules\Platform\Http\Controllers\NotificationController@updateSettings` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/platform/notifications/templates` | `api.v1.platform.notifications.templates.index` | `Modules\Platform\Http\Controllers\NotificationTemplateController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:platform` |
| `PUT` | `/api/v1/platform/notifications/templates/{id}` | `api.v1.platform.notifications.templates.update` | `Modules\Platform\Http\Controllers\NotificationTemplateController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:platform` |
| `POST` | `/api/v1/platform/notifications/templates/{id}/preview` | `api.v1.platform.notifications.templates.preview` | `Modules\Platform\Http\Controllers\NotificationTemplateController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:platform` |
| `POST` | `/api/v1/platform/notifications/templates/{id}/test-send` | `api.v1.platform.notifications.templates.test-send` | `Modules\Platform\Http\Controllers\NotificationTemplateController@testSend` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:platform` |
| `GET|HEAD` | `/api/v1/platform/notifications/unread-count` | `api.v1.platform.notifications.unread-count` | `Modules\Platform\Http\Controllers\NotificationController@unreadCount` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/platform/notifications/webhooks` | `api.v1.platform.notifications.webhooks.index` | `Modules\Platform\Http\Controllers\NotificationWebhookController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:platform` |
| `POST` | `/api/v1/platform/notifications/webhooks` | `api.v1.platform.notifications.webhooks.store` | `Modules\Platform\Http\Controllers\NotificationWebhookController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:platform` |
| `PUT` | `/api/v1/platform/notifications/webhooks/{id}` | `api.v1.platform.notifications.webhooks.update` | `Modules\Platform\Http\Controllers\NotificationWebhookController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:platform` |
| `DELETE` | `/api/v1/platform/notifications/webhooks/{id}` | `api.v1.platform.notifications.webhooks.destroy` | `Modules\Platform\Http\Controllers\NotificationWebhookController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:platform` |
| `POST` | `/api/v1/platform/notifications/webhooks/{id}/test` | `api.v1.platform.notifications.webhooks.test` | `Modules\Platform\Http\Controllers\NotificationWebhookController@test` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:platform` |
| `DELETE` | `/api/v1/platform/notifications/{id}` | `api.v1.platform.notifications.destroy` | `Modules\Platform\Http\Controllers\NotificationController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/platform/notifications/{id}/archive` | `api.v1.platform.notifications.archive` | `Modules\Platform\Http\Controllers\NotificationController@archive` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/platform/notifications/{id}/read` | `api.v1.platform.notifications.read` | `Modules\Platform\Http\Controllers\NotificationController@markRead` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/platform/recycle-bin` | `api.v1.platform.recycle-bin.index` | `Modules\Platform\Http\Controllers\RecycleBinController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:platform` |
| `GET|HEAD` | `/api/v1/platform/recycle-bin/types` | `api.v1.platform.recycle-bin.types` | `Modules\Platform\Http\Controllers\RecycleBinController@types` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:platform` |
| `DELETE` | `/api/v1/platform/recycle-bin/{type}/{id}` | `api.v1.platform.recycle-bin.destroy` | `Modules\Platform\Http\Controllers\RecycleBinController@forceDelete` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:platform` |
| `POST` | `/api/v1/platform/recycle-bin/{type}/{id}/restore` | `api.v1.platform.recycle-bin.restore` | `Modules\Platform\Http\Controllers\RecycleBinController@restore` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:platform` |
| `POST` | `/api/v1/platform/telegram/webhook/{secret}` | `api.v1.platform.telegram.webhook` | `Modules\Platform\Http\Controllers\NotificationChannelController@telegramWebhook` | `api` |
| `PUT` | `/api/v1/profile/locale` | `api.v1.profile.locale` | `Modules\Platform\Localization\Http\Controllers\ProfileLocaleController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, Modules\Platform\Localization\Http\Middleware\ResolveRequestLocale` |
| `GET|HEAD` | `/api/v1/profile/permissions` | `api.v1.iam.profile.permissions` | `Modules\Platform\Identity\Http\Controllers\IdentityRoleController@profilePermissions` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/sales/invoices/{id}/italian-translation-print` | `api.v1.localization.invoices.italian-translation-print` | `Modules\Platform\Localization\Http\Controllers\DocumentLocaleController@italianTranslation` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, Modules\Platform\Localization\Http\Middleware\ResolveRequestLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/settings/access-review` | `api.v1.iam.access-review` | `Modules\Platform\Identity\Http\Controllers\ImpersonationController@accessReview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Illuminate\Auth\Middleware\Authorize:settings.users.view` |
| `GET|HEAD` | `/api/v1/settings/localization` | `api.v1.localization.settings.show` | `Modules\Platform\Localization\Http\Controllers\LocalizationSettingsController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, Modules\Platform\Localization\Http\Middleware\ResolveRequestLocale` |
| `PUT` | `/api/v1/settings/localization` | `api.v1.localization.settings.update` | `Modules\Platform\Localization\Http\Controllers\LocalizationSettingsController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, Modules\Platform\Localization\Http\Middleware\ResolveRequestLocale` |
| `GET|HEAD` | `/api/v1/settings/permissions/catalog` | `api.v1.iam.catalog` | `Modules\Platform\Identity\Http\Controllers\IdentityRoleController@catalog` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Illuminate\Auth\Middleware\Authorize:settings.roles.view` |
| `GET|HEAD` | `/api/v1/settings/roles` | `api.v1.iam.roles.index` | `Modules\Platform\Identity\Http\Controllers\IdentityRoleController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Illuminate\Auth\Middleware\Authorize:settings.roles.view` |
| `POST` | `/api/v1/settings/roles` | `api.v1.iam.roles.store` | `Modules\Platform\Identity\Http\Controllers\IdentityRoleController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Illuminate\Auth\Middleware\Authorize:settings.roles.create` |
| `GET|HEAD` | `/api/v1/settings/roles/{role}` | `api.v1.iam.roles.show` | `Modules\Platform\Identity\Http\Controllers\IdentityRoleController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Illuminate\Auth\Middleware\Authorize:settings.roles.view` |
| `PUT` | `/api/v1/settings/roles/{role}` | `api.v1.iam.roles.update` | `Modules\Platform\Identity\Http\Controllers\IdentityRoleController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Illuminate\Auth\Middleware\Authorize:settings.roles.update` |
| `DELETE` | `/api/v1/settings/roles/{role}` | `api.v1.iam.roles.destroy` | `Modules\Platform\Identity\Http\Controllers\IdentityRoleController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Illuminate\Auth\Middleware\Authorize:settings.roles.delete` |
| `GET|HEAD` | `/api/v1/settings/roles/{role}/abac-rules` | `api.v1.iam.roles.abac.show` | `Modules\Platform\Identity\Http\Controllers\IdentityRoleController@abacRules` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Illuminate\Auth\Middleware\Authorize:settings.roles.view` |
| `PUT` | `/api/v1/settings/roles/{role}/abac-rules` | `api.v1.iam.roles.abac.update` | `Modules\Platform\Identity\Http\Controllers\IdentityRoleController@updateAbacRules` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Illuminate\Auth\Middleware\Authorize:settings.roles.update` |
| `POST` | `/api/v1/settings/roles/{role}/clone` | `api.v1.iam.roles.clone` | `Modules\Platform\Identity\Http\Controllers\IdentityRoleController@clone` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Illuminate\Auth\Middleware\Authorize:settings.roles.create` |
| `GET|HEAD` | `/api/v1/settings/roles/{role}/field-policies` | `api.v1.iam.roles.fields.show` | `Modules\Platform\Identity\Http\Controllers\IdentityRoleController@fieldPolicies` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Illuminate\Auth\Middleware\Authorize:settings.roles.view` |
| `PUT` | `/api/v1/settings/roles/{role}/field-policies` | `api.v1.iam.roles.fields.update` | `Modules\Platform\Identity\Http\Controllers\IdentityRoleController@updateFieldPolicies` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Illuminate\Auth\Middleware\Authorize:settings.roles.update` |
| `GET|HEAD` | `/api/v1/settings/translations` | `api.v1.localization.translations.index` | `Modules\Platform\Localization\Http\Controllers\TranslationAdminController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, Modules\Platform\Localization\Http\Middleware\ResolveRequestLocale` |
| `GET|HEAD` | `/api/v1/settings/translations/export` | `api.v1.localization.translations.export` | `Modules\Platform\Localization\Http\Controllers\TranslationAdminController@export` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, Modules\Platform\Localization\Http\Middleware\ResolveRequestLocale` |
| `POST` | `/api/v1/settings/translations/import` | `api.v1.localization.translations.import` | `Modules\Platform\Localization\Http\Controllers\TranslationAdminController@import` | `api, Illuminate\Routing\Middleware\ThrottleRequests:20,1, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, Modules\Platform\Localization\Http\Middleware\ResolveRequestLocale` |
| `PUT` | `/api/v1/settings/translations/{group}/{key}` | `api.v1.localization.translations.update` | `Modules\Platform\Localization\Http\Controllers\TranslationAdminController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, Modules\Platform\Localization\Http\Middleware\ResolveRequestLocale` |
| `POST` | `/api/v1/settings/users/{user}/impersonate` | `api.v1.iam.users.impersonate` | `Modules\Platform\Identity\Http\Controllers\ImpersonationController@start` | `api, Illuminate\Routing\Middleware\ThrottleRequests:6,1, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Illuminate\Auth\Middleware\Authorize:settings.users.update` |
| `DELETE` | `/api/v1/settings/users/{user}/impersonate` | `api.v1.iam.users.impersonate.end` | `Modules\Platform\Identity\Http\Controllers\ImpersonationController@end` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Illuminate\Auth\Middleware\Authorize:settings.users.update` |
| `POST` | `/api/v1/settings/users/{user}/revoke-sessions` | `api.v1.iam.users.revoke-sessions` | `Modules\Platform\Identity\Http\Controllers\UserSessionAdminController@revoke` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Illuminate\Auth\Middleware\Authorize:settings.users.update` |
| `PUT` | `/api/v1/settings/users/{user}/roles` | `api.v1.iam.users.roles` | `Modules\Platform\Identity\Http\Controllers\IdentityRoleController@assign` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Illuminate\Auth\Middleware\Authorize:settings.users.update` |
| `GET|HEAD` | `/api/v1/{resource}/{id}/translations` | `api.v1.localization.resources.translations.show` | `Modules\Platform\Localization\Http\Controllers\ResourceTranslationController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, Modules\Platform\Localization\Http\Middleware\ResolveRequestLocale` |
| `PUT` | `/api/v1/{resource}/{id}/translations` | `api.v1.localization.resources.translations.update` | `Modules\Platform\Localization\Http\Controllers\ResourceTranslationController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, Modules\Platform\Localization\Http\Middleware\ResolveRequestLocale` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/auth/passkeys`

- **Route Name**: `api.v1.iam.passkeys.index`
- **Action**: `Modules\Platform\Identity\Http\Controllers\PasskeyController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($this->passkeys->list($user)->map(fn(WebAuthnCredential $c): array => $this->present($c))->values())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->passkeys->list()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/auth/passkeys`

- **Route Name**: `api.v1.iam.passkeys.store`
- **Action**: `Modules\Platform\Identity\Http\Controllers\PasskeyController@register`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:6,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `credential`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Platform\Identity\Http\Requests\FinishPasskeyRegistrationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `ceremony_id`: `['required', 'uuid']`
    - `name`: `['required', 'string', 'max:120']`
    - `credential`: `['required', 'array']`
    - `credential.id`: `['required', 'string']`
    - `credential.response`: `['required', 'array']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `successResponse([...$this->present($credential), 'recovery_codes' => $recoveryCodes], 'Passkey registered', Response::HTTP_CREATED)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->passkeys->finishRegistration()`, `$this->tenantContext->getTenantId()`, `$this->twoFactor->ensureRecoveryCodes()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (PasskeyException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/auth/passkeys/login`

- **Route Name**: `api.v1.passkeys.login`
- **Action**: `Modules\Platform\Identity\Http\Controllers\PasskeyController@login`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:login`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `credential`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Platform\Identity\Http\Requests\PasskeyLoginRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `ceremony_id`: `['required', 'uuid']`
    - `credential`: `['required', 'array']`
    - `credential.id`: `['required', 'string']`
    - `credential.response`: `['required', 'array']`
    - `tenant_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tokenModes->resolve()`, `$this->responder->cannotOpenAccess()`, `$this->passkeys->finishLogin()`, `$this->policies->forTenant()`, `$this->responder->respond()`
- **Eventi / Job**: `LoginSucceeded`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (($blocked = $this->responder->cannotOpenAccess($request, $tokenMode)) !== null)`
  - Branch: `if (!$user->is_active || $user->email_verified_at === null || $tenants->isEmpty() || $request->validated('tenant_id') && $activeTenant === null)`
  - Branch: `if (!$user->is_platform_admin && $this->policies->forTenant($activeTenant)->ssoOnly)`
  - Branch: `catch (PasskeyException)`
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/auth/passkeys/login/options`

- **Route Name**: `api.v1.passkeys.login.options`
- **Action**: `Modules\Platform\Identity\Http\Controllers\PasskeyController@loginOptions`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:login`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200)
- **Inline Response**: `successResponse($this->passkeys->beginLogin())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->passkeys->beginLogin()`
- **Matrice Branch & Edge Case da Testare**:
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/auth/passkeys/options`

- **Route Name**: `api.v1.iam.passkeys.options`
- **Action**: `Modules\Platform\Identity\Http\Controllers\PasskeyController@registrationOptions`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:6,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($this->passkeys->beginRegistration($user))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->passkeys->beginRegistration()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PATCH /api/v1/auth/passkeys/{id}`

- **Route Name**: `api.v1.iam.passkeys.rename`
- **Action**: `Modules\Platform\Identity\Http\Controllers\PasskeyController@rename`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:20,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Platform\Identity\Http\Requests\RenamePasskeyRequest`
  - `authorize()`: `return $this->user() instanceof User;`
  - `prepareForValidation()`: `if (is_string($this->input('name'))) {
    $this->merge(['name' => trim($this->input('name'))]);
}`
  - **Regole**:
    - `name`: `['required', 'string', 'min:1', 'max:120']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Platform\Identity\Http\Resources\PasskeyResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `aaguid`: `$this->aaguid`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `last_used_at`: `$this->last_used_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->passkeys->rename()`, `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/auth/passkeys/{id}`

- **Route Name**: `api.v1.iam.passkeys.destroy`
- **Action**: `Modules\Platform\Identity\Http\Controllers\PasskeyController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, 'Passkey revoked')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->passkeys->activeCount()`, `$this->twoFactor->otherFactorsExist()`, `$this->twoFactor->mustKeepTwoFactor()`, `$this->passkeys->list()`, `$this->passkeys->revoke()`, `$this->twoFactor->afterPasskeyRemoved()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($this->passkeys->activeCount($user) <= 1 && !$this->twoFactor->otherFactorsExist($user, TwoFactorAuthentication::METHOD_WEBAUTHN) && $this->twoFactor->mustKeepTwoFactor($user) && $this->passkeys->list($user)->contains('id', $id))`
  - Branch: `if (!$this->passkeys->revoke($user, $id))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/documents/{type}/{id}/locale`

- **Route Name**: `api.v1.localization.documents.locale.show`
- **Action**: `Modules\Platform\Localization\Http\Controllers\DocumentLocaleController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `Modules\Platform\Localization\Http\Middleware\ResolveRequestLocale`

#### Parametri di Route e Query String
- **Route Params**: `type`, `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->recordAccess->authorize()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/documents/{type}/{id}/locale`

- **Route Name**: `api.v1.localization.documents.locale.update`
- **Action**: `Modules\Platform\Localization\Http\Controllers\DocumentLocaleController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `Modules\Platform\Localization\Http\Middleware\ResolveRequestLocale`

#### Parametri di Route e Query String
- **Route Params**: `type`, `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Platform\Localization\Http\Requests\UpdateDocumentLocaleRequest`
  - `authorize()`: `return $this->user() !== null;`
  - **Regole**:
    - `locale`: `['required', 'string', 'in:' . implode(',', SupportedLocale::values())]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->recordAccess->authorize()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/i18n/admin/entries`

- **Route Name**: `api.v1.i18n.admin.entries`
- **Action**: `Modules\Platform\Localization\Customizer\Http\Controllers\CustomizerAdminController@entries`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `Modules\Platform\Localization\Http\Middleware\ResolveRequestLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Platform\Localization\Customizer\Http\Requests\ListEntriesRequest`
  - **Regole**:
    - `search`: `['nullable', 'string', 'max:200']`
    - `key`: `['nullable', 'string', 'max:255']`
    - `module_scope`: `['nullable', 'string', 'max:60']`
    - `locale`: `['nullable', 'string', Rule::in([...$this->customizerLocales(), 'en'])]`
    - `overridden_only`: `['sometimes', 'boolean']`
    - `fiscal_protected`: `['sometimes', 'boolean']`
    - `page`: `['sometimes', 'integer', 'min:1']`
    - `per_page`: `['sometimes', 'integer', 'min:1', 'max:200']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Platform\Localization\Customizer\Http\Resources\DictionaryEntryResource`
  - `__raw__`: `$this->resource`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/i18n/admin/export`

- **Route Name**: `api.v1.i18n.admin.export`
- **Action**: `Modules\Platform\Localization\Customizer\Http\Controllers\CustomizerAdminController@export`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `Modules\Platform\Localization\Http\Middleware\ResolveRequestLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Platform\Localization\Customizer\Http\Requests\ExportOverridesRequest`
  - **Regole**:
    - `format`: `['required', 'string', Rule::in(['json', 'xliff', 'csv'])]`
    - `locale`: `[Rule::requiredIf(fn(): bool => $this->input('format') === 'xliff' && $this->input('xliff_version') === '2.0'), 'nullable', 'string', Rule::in([...$this->customizerLocales(), 'en'])]`
    - `module`: `['nullable', 'string', 'max:60']`
    - `scope`: `['sometimes', 'string', Rule::in(['overrides', 'all'])]`
    - `xliff_version`: `['sometimes', 'string', Rule::in(['1.2', '2.0'])]`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/i18n/admin/import`

- **Route Name**: `api.v1.i18n.admin.import`
- **Action**: `Modules\Platform\Localization\Customizer\Http\Controllers\CustomizerAdminController@import`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:20,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `Modules\Platform\Localization\Http\Middleware\ResolveRequestLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Platform\Localization\Customizer\Http\Requests\ImportOverridesRequest`
  - **Regole**:
    - `file`: `['required', 'file', 'max:5120', 'extensions:json,xlf,xliff,xml,csv,txt']`
    - `format`: `['sometimes', 'string', Rule::in(['json', 'xliff', 'csv'])]`
    - `dry_run`: `['sometimes', 'boolean']`
    - `acknowledge_fiscal_warning`: `['sometimes', 'boolean']`
    - `strict`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($content === false)`
  - Branch: `catch (InvalidImportException)`
  - Branch: `catch (OverrideBatchRejectedException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/i18n/admin/overrides`

- **Route Name**: `api.v1.i18n.admin.overrides.upsert`
- **Action**: `Modules\Platform\Localization\Customizer\Http\Controllers\CustomizerAdminController@upsert`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `Modules\Platform\Localization\Http\Middleware\ResolveRequestLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Platform\Localization\Customizer\Http\Requests\UpsertOverridesRequest`
  - **Regole**:
    - `overrides`: `['required', 'array', 'min:1', 'max:500']`
    - `overrides.*.resource_key`: `['required', 'string', 'max:255']`
    - `overrides.*.locale_code`: `['required', 'string', Rule::in([...$this->customizerLocales(), 'en'])]`
    - `overrides.*.value`: `['required', 'string', 'max:' . OverrideValidator::MAX_LENGTH]`
    - `acknowledge_fiscal_warning`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (OverrideBatchRejectedException)`
  - Branch: `catch (InvalidOverrideException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/i18n/admin/overrides`

- **Route Name**: `api.v1.i18n.admin.overrides.destroy`
- **Action**: `Modules\Platform\Localization\Customizer\Http\Controllers\CustomizerAdminController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `Modules\Platform\Localization\Http\Middleware\ResolveRequestLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Platform\Localization\Customizer\Http\Requests\DeleteOverridesRequest`
  - **Regole**:
    - `keys`: `['sometimes', 'array', 'min:1', 'max:500']`
    - `keys.*`: `['required', 'string', 'max:255']`
    - `locale_codes`: `['sometimes', 'array', 'min:1']`
    - `locale_codes.*`: `['string', Rule::in([...$this->customizerLocales(), 'en'])]`
    - `module_scope`: `['sometimes', 'string', 'max:60']`
    - `all`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (InvalidArgumentException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/i18n/admin/presets`

- **Route Name**: `api.v1.i18n.admin.presets.index`
- **Action**: `Modules\Platform\Localization\Customizer\Http\Controllers\CustomizerPresetController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `Modules\Platform\Localization\Http\Middleware\ResolveRequestLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Platform\Localization\Customizer\Http\Requests\PresetActionRequest`
  - **Regole**:
    - `overwrite_manual_overrides`: `['sometimes', 'boolean']`
    - `locale`: `['nullable', 'string', Rule::in([...$this->customizerLocales(), 'en'])]`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Platform\Localization\Customizer\Http\Resources\PresetResource`
  - `__raw__`: `$this->resource`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/i18n/admin/presets/{presetCode}/apply`

- **Route Name**: `api.v1.i18n.admin.presets.apply`
- **Action**: `Modules\Platform\Localization\Customizer\Http\Controllers\CustomizerPresetController@apply`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `Modules\Platform\Localization\Http\Middleware\ResolveRequestLocale`

#### Parametri di Route e Query String
- **Route Params**: `presetCode`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Platform\Localization\Customizer\Http\Requests\PresetActionRequest`
  - **Regole**:
    - `overwrite_manual_overrides`: `['sometimes', 'boolean']`
    - `locale`: `['nullable', 'string', Rule::in([...$this->customizerLocales(), 'en'])]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (UnknownPresetException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/i18n/admin/presets/{presetCode}/preview`

- **Route Name**: `api.v1.i18n.admin.presets.preview`
- **Action**: `Modules\Platform\Localization\Customizer\Http\Controllers\CustomizerPresetController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `Modules\Platform\Localization\Http\Middleware\ResolveRequestLocale`

#### Parametri di Route e Query String
- **Route Params**: `presetCode`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Platform\Localization\Customizer\Http\Requests\PresetActionRequest`
  - **Regole**:
    - `overwrite_manual_overrides`: `['sometimes', 'boolean']`
    - `locale`: `['nullable', 'string', Rule::in([...$this->customizerLocales(), 'en'])]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (UnknownPresetException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/i18n/admin/presets/{presetCode}/rollback`

- **Route Name**: `api.v1.i18n.admin.presets.rollback`
- **Action**: `Modules\Platform\Localization\Customizer\Http\Controllers\CustomizerPresetController@rollback`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `Modules\Platform\Localization\Http\Middleware\ResolveRequestLocale`

#### Parametri di Route e Query String
- **Route Params**: `presetCode`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Platform\Localization\Customizer\Http\Requests\PresetActionRequest`
  - **Regole**:
    - `overwrite_manual_overrides`: `['sometimes', 'boolean']`
    - `locale`: `['nullable', 'string', Rule::in([...$this->customizerLocales(), 'en'])]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (UnknownPresetException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/i18n/bundles/{locale}`

- **Route Name**: `api.v1.i18n.bundles.show`
- **Action**: `Modules\Platform\Localization\Customizer\Http\Controllers\BundleController@show`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:240,1`

#### Parametri di Route e Query String
- **Route Params**: `locale`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Platform\Localization\Customizer\Http\Requests\BundleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `since_version`: `['nullable', 'string', 'max:64']`
    - `since_timestamp`: `['nullable', 'string', 'max:40']`
    - `include_metadata`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($plain instanceof Locale && !$plain->isRegional() && !$request->includeMetadata())`
  - Branch: `if (!$code instanceof CustomizerLocale)`
  - Branch: `if ($request->includeMetadata())`
  - Branch: `if (!$user instanceof User || $tenantId === null || !app(TranslationPolicy::class)->update($user, $tenantId))`
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/i18n/dictionary`

- **Route Name**: `api.v1.i18n.dictionary`
- **Action**: `Modules\Platform\Localization\Http\Controllers\DictionaryController@show`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:240,1`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Platform\Localization\Http\Requests\DictionaryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `locale`: `['required', 'string', 'in:' . implode(',', $this->localeCodes())]`

#### Response Schema (Status: 200, 422)
- **JsonResource**: `Modules\Platform\Localization\Http\Resources\DictionaryResource`
  - `locale`: `$this->resource->locale`
  - `version_hash`: `$this->resource->versionHash`
  - `entries`: `(object) $this->resource->entries`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($dictionary->matches($request->header('If-None-Match')))`
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/i18n/overrides/export`

- **Route Name**: `api.v1.i18n.overrides.export`
- **Action**: `Modules\Platform\Localization\Customizer\Http\Controllers\CustomizerAdminController@export`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `Modules\Platform\Localization\Http\Middleware\ResolveRequestLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Platform\Localization\Customizer\Http\Requests\ExportOverridesRequest`
  - **Regole**:
    - `format`: `['required', 'string', Rule::in(['json', 'xliff', 'csv'])]`
    - `locale`: `[Rule::requiredIf(fn(): bool => $this->input('format') === 'xliff' && $this->input('xliff_version') === '2.0'), 'nullable', 'string', Rule::in([...$this->customizerLocales(), 'en'])]`
    - `module`: `['nullable', 'string', 'max:60']`
    - `scope`: `['sometimes', 'string', Rule::in(['overrides', 'all'])]`
    - `xliff_version`: `['sometimes', 'string', Rule::in(['1.2', '2.0'])]`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/i18n/overrides/import`

- **Route Name**: `api.v1.i18n.overrides.import`
- **Action**: `Modules\Platform\Localization\Customizer\Http\Controllers\CustomizerAdminController@import`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:20,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `Modules\Platform\Localization\Http\Middleware\ResolveRequestLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Platform\Localization\Customizer\Http\Requests\ImportOverridesRequest`
  - **Regole**:
    - `file`: `['required', 'file', 'max:5120', 'extensions:json,xlf,xliff,xml,csv,txt']`
    - `format`: `['sometimes', 'string', Rule::in(['json', 'xliff', 'csv'])]`
    - `dry_run`: `['sometimes', 'boolean']`
    - `acknowledge_fiscal_warning`: `['sometimes', 'boolean']`
    - `strict`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($content === false)`
  - Branch: `catch (InvalidImportException)`
  - Branch: `catch (OverrideBatchRejectedException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/i18n/realtime`

- **Route Name**: `api.v1.i18n.realtime`
- **Action**: `Modules\Platform\Localization\Customizer\Http\Controllers\CustomizerAdminController@realtime`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `Modules\Platform\Localization\Http\Middleware\ResolveRequestLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => ['enabled' => $enabled, 'key' => $enabled ? $connection['key'] : null, 'host' => $enabled ? $options['host'] : null, 'port' => $enabled ? (int) ($options['port'] ?? 443) : null, 'scheme' => $enabled ? $options['scheme'] ?? 'https' : null, 'channel' => 'tenant.' . $this->tenantId() . '.translations', 'event' => 'translations.updated', 'auth_endpoint' => '/api/v1/broadcasting/auth']])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/platform/notification-alert-rules`

- **Route Name**: `api.v1.platform.notification-alert-rules.index`
- **Action**: `Modules\Platform\Http\Controllers\NotificationAlertRuleController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:platform`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => NotificationAlertRule::query()->orderBy('name')->get(), 'metrics' => NotificationAlertRule::METRICS])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/platform/notification-alert-rules`

- **Route Name**: `api.v1.platform.notification-alert-rules.store`
- **Action**: `Modules\Platform\Http\Controllers\NotificationAlertRuleController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:platform`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 201, 401, 403)
- **Inline Response**: `response()->json(['data' => NotificationAlertRule::query()->create($this->validated($request))], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/platform/notification-alert-rules/{id}`

- **Route Name**: `api.v1.platform.notification-alert-rules.update`
- **Action**: `Modules\Platform\Http\Controllers\NotificationAlertRuleController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:platform`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $rule->refresh()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/platform/notification-alert-rules/{id}`

- **Route Name**: `api.v1.platform.notification-alert-rules.destroy`
- **Action**: `Modules\Platform\Http\Controllers\NotificationAlertRuleController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:platform`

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

### `GET|HEAD /api/v1/platform/notifications`

- **Route Name**: `api.v1.platform.notifications.index`
- **Action**: `Modules\Platform\Http\Controllers\NotificationController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `unread`: `['nullable', 'boolean']`
  - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Platform\Http\Resources\NotificationResource`
  - `id`: `$this->id`
  - `type`: `$this->type`
  - `data`: `$this->data`
  - `read_at`: `$this->read_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/platform/notifications/branding`

- **Route Name**: `api.v1.platform.notifications.branding.show`
- **Action**: `Modules\Platform\Http\Controllers\NotificationTemplateController@branding`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:platform`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => null])`
- **Inline Response**: `response()->json(['data' => $branding])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($tenantId === null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/platform/notifications/branding`

- **Route Name**: `api.v1.platform.notifications.branding.update`
- **Action**: `Modules\Platform\Http\Controllers\NotificationTemplateController@updateBranding`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:platform`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `logo_url`: `['nullable', 'url', 'max:500']`
  - `primary_color`: `['required', 'string', 'max:20']`
  - `secondary_color`: `['required', 'string', 'max:20']`
  - `footer_text`: `['nullable', 'string', 'max:1000']`
  - `sender_name`: `['nullable', 'string', 'max:120']`
  - `sender_email`: `['nullable', 'email', 'max:160']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['message' => 'Tenant context required.'], 422)`
- **Inline Response**: `response()->json(['data' => $branding])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($tenantId === null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/platform/notifications/channels/telegram`

- **Route Name**: `api.v1.platform.notifications.telegram.unlink`
- **Action**: `Modules\Platform\Http\Controllers\NotificationChannelController@unlinkTelegram`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 204, 401, 403)
- **Inline Response**: `response()->json(null, 204)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/platform/notifications/channels/telegram/link`

- **Route Name**: `api.v1.platform.notifications.telegram.link`
- **Action**: `Modules\Platform\Http\Controllers\NotificationChannelController@linkTelegram`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 409)
- **Inline Response**: `response()->json(['message' => __('Telegram bot not configured')], 409)`
- **Inline Response**: `response()->json(['data' => ['url' => "https://t.me/{$bot}?start={$token}"]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!is_string($bot) || $bot === '')`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/platform/notifications/deliveries`

- **Route Name**: `api.v1.platform.notifications.deliveries.index`
- **Action**: `Modules\Platform\Http\Controllers\NotificationChannelController@deliveries`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `status`
  - `channel`
  - `category`
  - `event_key`
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $page->items(), 'meta' => ['current_page' => $page->currentPage(), 'last_page' => $page->lastPage(), 'per_page' => $page->perPage(), 'total' => $page->total()]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/platform/notifications/deliveries/{id}/retry`

- **Route Name**: `api.v1.platform.notifications.deliveries.retry`
- **Action**: `Modules\Platform\Http\Controllers\NotificationChannelController@retryDelivery`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['message' => 'Only failed deliveries can be retried.'], 422)`
- **Inline Response**: `response()->json(['data' => $delivery->fresh()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eventi / Job**: `DispatchNotificationChannelJob`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($delivery->status !== NotificationDelivery::FAILED)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/platform/notifications/devices`

- **Route Name**: `api.v1.platform.notifications.devices.index`
- **Action**: `Modules\Platform\Http\Controllers\NotificationChannelController@devices`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => NotificationDevice::query()->where('user_id', $this->user($request)->id)->orderByDesc('last_seen_at')->get(['id', 'platform', 'name', 'last_seen_at'])])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/platform/notifications/devices`

- **Route Name**: `api.v1.platform.notifications.devices.store`
- **Action**: `Modules\Platform\Http\Controllers\NotificationChannelController@registerDevice`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `platform`: `['required', 'in:ios,android,web']`
  - `token`: `['required', 'string', 'max:500']`
  - `name`: `['nullable', 'string', 'max:120']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => ['id' => $device->id]], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/platform/notifications/devices/{id}`

- **Route Name**: `api.v1.platform.notifications.devices.destroy`
- **Action**: `Modules\Platform\Http\Controllers\NotificationChannelController@destroyDevice`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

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

### `GET|HEAD /api/v1/platform/notifications/preferences`

- **Route Name**: `api.v1.platform.notifications.preferences.show`
- **Action**: `Modules\Platform\Http\Controllers\NotificationController@preferences`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $this->preferences->matrix($this->user($request))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->preferences->matrix()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/platform/notifications/preferences`

- **Route Name**: `api.v1.platform.notifications.preferences.update`
- **Action**: `Modules\Platform\Http\Controllers\NotificationController@updatePreferences`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Platform\Http\Requests\UpdateNotificationPreferencesRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `preferences`: `['required', 'array', 'min:1', 'max:100']`
    - `preferences.*.channel`: `['required', 'string', Rule::in(config('platform.notification_channels'))]`
    - `preferences.*.category`: `['required', 'string', Rule::in(config('platform.notification_categories'))]`
    - `preferences.*.enabled`: `['required_without:preferences.*.frequency', 'boolean']`
    - `preferences.*.frequency`: `['required_without:preferences.*.enabled', 'string', Rule::in(NotificationPreferenceService::FREQUENCIES)]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->preferences->matrix($user)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->preferences->update()`, `$this->preferences->matrix()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/platform/notifications/read-all`

- **Route Name**: `api.v1.platform.notifications.read-all`
- **Action**: `Modules\Platform\Http\Controllers\NotificationController@markAllRead`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => ['marked' => $count]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/platform/notifications/read-bulk`

- **Route Name**: `api.v1.platform.notifications.read-bulk`
- **Action**: `Modules\Platform\Http\Controllers\NotificationController@bulkMarkRead`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `ids`: `['required', 'array', 'min:1']`
  - `ids.*`: `['uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => ['marked' => $count]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/platform/notifications/realtime`

- **Route Name**: `api.v1.platform.notifications.realtime`
- **Action**: `Modules\Platform\Http\Controllers\NotificationController@realtime`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => ['enabled' => $enabled, 'key' => $enabled ? $connection['key'] : null, 'host' => $enabled ? $options['host'] : null, 'port' => $enabled ? (int) ($options['port'] ?? 443) : null, 'scheme' => $enabled ? $options['scheme'] ?? 'https' : null, 'channel' => "users.{$user->id}.notifications", 'auth_endpoint' => '/api/v1/broadcasting/auth']])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/platform/notifications/settings`

- **Route Name**: `api.v1.platform.notifications.settings.show`
- **Action**: `Modules\Platform\Http\Controllers\NotificationController@settings`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $this->settingsPayload($this->preferences->settings($this->user($request)))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->preferences->settings()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/platform/notifications/settings`

- **Route Name**: `api.v1.platform.notifications.settings.update`
- **Action**: `Modules\Platform\Http\Controllers\NotificationController@updateSettings`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Platform\Http\Requests\UpdateNotificationSettingsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `quiet_hours_enabled`: `['sometimes', 'boolean']`
    - `quiet_start`: `['sometimes', 'date_format:H:i']`
    - `quiet_end`: `['sometimes', 'date_format:H:i']`
    - `timezone`: `['sometimes', 'timezone:all']`
    - `whatsapp_number`: `['sometimes', 'nullable', 'regex:/^\+[1-9][0-9]{7,14}$/']`
    - `muted_until`: `['sometimes', 'nullable', 'date', 'after:now']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->settingsPayload($setting)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->preferences->updateSettings()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/platform/notifications/templates`

- **Route Name**: `api.v1.platform.notifications.templates.index`
- **Action**: `Modules\Platform\Http\Controllers\NotificationTemplateController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:platform`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `event_key`
  - `locale`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $query->get()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($tenantId !== null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/platform/notifications/templates/{id}`

- **Route Name**: `api.v1.platform.notifications.templates.update`
- **Action**: `Modules\Platform\Http\Controllers\NotificationTemplateController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:platform`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `subject`: `['required', 'string', 'max:255']`
  - `body_html`: `['required', 'string']`
  - `body_text`: `['nullable', 'string']`
  - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $template])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($tenantId !== null && $source->tenant_id === null)`
  - Branch: `else (ramo negativo di `$tenantId !== null && $source->tenant_id === null`)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/platform/notifications/templates/{id}/preview`

- **Route Name**: `api.v1.platform.notifications.templates.preview`
- **Action**: `Modules\Platform\Http\Controllers\NotificationTemplateController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:platform`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `variables` (default: `[]`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $rendered])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->renderer->render()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!is_array($variables))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/platform/notifications/templates/{id}/test-send`

- **Route Name**: `api.v1.platform.notifications.templates.test-send`
- **Action**: `Modules\Platform\Http\Controllers\NotificationTemplateController@testSend`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:platform`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `email`: `['nullable', 'email']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['message' => 'Recipient email is required.'], 422)`
- **Inline Response**: `response()->json(['status' => 'sent', 'recipient' => $recipient])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->renderer->render()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!is_string($recipient) || $recipient === '')`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/platform/notifications/unread-count`

- **Route Name**: `api.v1.platform.notifications.unread-count`
- **Action**: `Modules\Platform\Http\Controllers\NotificationController@unreadCount`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => ['unread_count' => $this->user($request)->unreadNotifications()->count()]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/platform/notifications/webhooks`

- **Route Name**: `api.v1.platform.notifications.webhooks.index`
- **Action**: `Modules\Platform\Http\Controllers\NotificationWebhookController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:platform`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $webhooks])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/platform/notifications/webhooks`

- **Route Name**: `api.v1.platform.notifications.webhooks.store`
- **Action**: `Modules\Platform\Http\Controllers\NotificationWebhookController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:platform`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `name`: `['required', 'string', 'max:120']`
  - `url`: `['required', 'url', 'max:500']`
  - `secret`: `['nullable', 'string', 'min:16', 'max:120']`
  - `event_keys`: `['nullable', 'array']`
  - `event_keys.*`: `['string', 'max:100']`
  - `timeout_seconds`: `['sometimes', 'integer', 'min:1', 'max:30']`
  - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $webhook], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/platform/notifications/webhooks/{id}`

- **Route Name**: `api.v1.platform.notifications.webhooks.update`
- **Action**: `Modules\Platform\Http\Controllers\NotificationWebhookController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:platform`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `name`: `['sometimes', 'string', 'max:120']`
  - `url`: `['sometimes', 'url', 'max:500']`
  - `event_keys`: `['nullable', 'array']`
  - `event_keys.*`: `['string', 'max:100']`
  - `timeout_seconds`: `['sometimes', 'integer', 'min:1', 'max:30']`
  - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $webhook->fresh()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/platform/notifications/webhooks/{id}`

- **Route Name**: `api.v1.platform.notifications.webhooks.destroy`
- **Action**: `Modules\Platform\Http\Controllers\NotificationWebhookController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:platform`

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

### `POST /api/v1/platform/notifications/webhooks/{id}/test`

- **Route Name**: `api.v1.platform.notifications.webhooks.test`
- **Action**: `Modules\Platform\Http\Controllers\NotificationWebhookController@test`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:platform`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $result], $result['ok'] ? 200 : 502)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->dispatcher->sendToWebhook()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/platform/notifications/{id}`

- **Route Name**: `api.v1.platform.notifications.destroy`
- **Action**: `Modules\Platform\Http\Controllers\NotificationController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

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

### `POST /api/v1/platform/notifications/{id}/archive`

- **Route Name**: `api.v1.platform.notifications.archive`
- **Action**: `Modules\Platform\Http\Controllers\NotificationController@archive`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Platform\Http\Resources\NotificationResource`
  - `id`: `$this->id`
  - `type`: `$this->type`
  - `data`: `$this->data`
  - `read_at`: `$this->read_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/platform/notifications/{id}/read`

- **Route Name**: `api.v1.platform.notifications.read`
- **Action**: `Modules\Platform\Http\Controllers\NotificationController@markRead`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Platform\Http\Resources\NotificationResource`
  - `id`: `$this->id`
  - `type`: `$this->type`
  - `data`: `$this->data`
  - `read_at`: `$this->read_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/platform/recycle-bin`

- **Route Name**: `api.v1.platform.recycle-bin.index`
- **Action**: `Modules\Platform\Http\Controllers\RecycleBinController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:platform`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `type`: `['required', 'string', 'in:' . implode(',', $this->registry->types())]`
  - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $records, 'meta' => ['current_page' => $page->currentPage(), 'last_page' => $page->lastPage(), 'per_page' => $page->perPage(), 'total' => $page->total()]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->registry->types()`, `$this->registry->trashed()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/platform/recycle-bin/types`

- **Route Name**: `api.v1.platform.recycle-bin.types`
- **Action**: `Modules\Platform\Http\Controllers\RecycleBinController@types`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:platform`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $types])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->registry->trashed()`, `$this->registry->isPurgeable()`, `$this->registry->types()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/platform/recycle-bin/{type}/{id}`

- **Route Name**: `api.v1.platform.recycle-bin.destroy`
- **Action**: `Modules\Platform\Http\Controllers\RecycleBinController@forceDelete`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:platform`

#### Parametri di Route e Query String
- **Route Params**: `type`, `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 204, 401, 403, 404)
- **Inline Response**: `response()->json(null, 204)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->registry->isPurgeable()`, `$this->audit->record()`, `$this->registry->label()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!$this->registry->isPurgeable($type))`
  - Branch: `catch (QueryException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/platform/recycle-bin/{type}/{id}/restore`

- **Route Name**: `api.v1.platform.recycle-bin.restore`
- **Action**: `Modules\Platform\Http\Controllers\RecycleBinController@restore`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:platform`

#### Parametri di Route e Query String
- **Route Params**: `type`, `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->present($type, $record)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->audit->record()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!method_exists($record, 'restore'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/platform/telegram/webhook/{secret}`

- **Route Name**: `api.v1.platform.telegram.webhook`
- **Action**: `Modules\Platform\Http\Controllers\NotificationChannelController@telegramWebhook`
- **Middleware**: `api`

#### Parametri di Route e Query String
- **Route Params**: `secret`
- **Query/Input Estratti**:
  - `message.text` (default: `''`)
  - `message.chat.id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **Inline Response**: `response()->json(['ok' => true])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!is_string($expected) || $expected === '' || !hash_equals($expected, $secret))`
  - Branch: `if ($chatId !== null && preg_match('/^\/start\s+(\S{20,64})$/', $text, $m) === 1)`
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/profile/locale`

- **Route Name**: `api.v1.profile.locale`
- **Action**: `Modules\Platform\Localization\Http\Controllers\ProfileLocaleController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `Modules\Platform\Localization\Http\Middleware\ResolveRequestLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Platform\Localization\Http\Requests\UpdateUserLocaleRequest`
  - `authorize()`: `return $this->user() !== null;`
  - **Regole**:
    - `locale`: `['required', 'string', 'in:' . implode(',', $this->localeCodes())]`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/profile/permissions`

- **Route Name**: `api.v1.iam.profile.permissions`
- **Action**: `Modules\Platform\Identity\Http\Controllers\IdentityRoleController@profilePermissions`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['permissions' => $snapshot['permissions'], 'field_policies' => $snapshot['field_policies'], 'company_id' => $company, 'impersonation' => $this->impersonation($user)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->resolver->snapshot()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sales/invoices/{id}/italian-translation-print`

- **Route Name**: `api.v1.localization.invoices.italian-translation-print`
- **Action**: `Modules\Platform\Localization\Http\Controllers\DocumentLocaleController@italianTranslation`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `Modules\Platform\Localization\Http\Middleware\ResolveRequestLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->recordAccess->authorize()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($settings->country($this->tenantId()) !== 'IT' || $invoice->status === 'draft' || !$strategy->requiresItalianTranslation($locale))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/settings/access-review`

- **Route Name**: `api.v1.iam.access-review`
- **Action**: `Modules\Platform\Identity\Http\Controllers\ImpersonationController@accessReview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Illuminate\Auth\Middleware\Authorize:settings.users.view`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($this->review->handle((string) $this->tenantContext->getTenantId()))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->review->handle()`, `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/settings/localization`

- **Route Name**: `api.v1.localization.settings.show`
- **Action**: `Modules\Platform\Localization\Http\Controllers\LocalizationSettingsController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `Modules\Platform\Localization\Http\Middleware\ResolveRequestLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Platform\Localization\Http\Resources\LocaleSettingsResource`
  - `__raw__`: `$this->resource->toArray() + ['available_locales' => GetLocaleSettingsHandler::catalogue()]`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/settings/localization`

- **Route Name**: `api.v1.localization.settings.update`
- **Action**: `Modules\Platform\Localization\Http\Controllers\LocalizationSettingsController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `Modules\Platform\Localization\Http\Middleware\ResolveRequestLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Platform\Localization\Http\Requests\UpdateLocaleSettingsRequest`
  - `authorize()`: `return $this->mayWrite();`
  - **Regole**:
    - `active_locales`: `['required', 'array', 'min:1']`
    - `active_locales.*`: `['string', 'distinct', $supported]`
    - `default_locale`: `['required', 'string', $supported]`
    - `number_format`: `['nullable', 'array']`
    - `number_format.decimal_separator`: `['required_with:number_format', 'string', Rule::in(NumberFormat::DECIMAL_SEPARATORS)]`
    - `number_format.thousands_separator`: `[Rule::when(is_array($this->input('number_format')), ['present']), 'nullable', 'string', Rule::in(NumberFormat::THOUSANDS_SEPARATORS)]`
    - `date_format`: `['nullable', 'string', Rule::in(DateFormat::PATTERNS)]`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Platform\Localization\Http\Resources\LocaleSettingsResource`
  - `__raw__`: `$this->resource->toArray() + ['available_locales' => GetLocaleSettingsHandler::catalogue()]`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/settings/permissions/catalog`

- **Route Name**: `api.v1.iam.catalog`
- **Action**: `Modules\Platform\Identity\Http\Controllers\IdentityRoleController@catalog`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Illuminate\Auth\Middleware\Authorize:settings.roles.view`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['catalog' => $this->registry->catalog()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->registry->catalog()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/settings/roles`

- **Route Name**: `api.v1.iam.roles.index`
- **Action**: `Modules\Platform\Identity\Http\Controllers\IdentityRoleController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Illuminate\Auth\Middleware\Authorize:settings.roles.view`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Platform\Identity\Http\Resources\RoleResource`
  - `id`: `$this->id`
  - `key`: `$this->key`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `is_system`: `$this->is_system`
  - `permissions`: `$this->whenLoaded('permissions', fn() => $this->permissions->pluck('permission')->values())`
  - `abac_rules`: `$this->whenLoaded('abacRules', fn() => $this->abacRules->map(fn($r) => ['permission' => $r->permission, 'effect' => $r->effect, 'conditions' => $r->conditions])->values())`
  - `field_policies`: `$this->whenLoaded('fieldPolicies', fn() => $this->fieldPolicies->map(fn($p) => ['resource' => $p->resource, 'field' => $p->field, 'visibility' => $p->visibility->value, 'kind' => $p->kind])->values())`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'permissions'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/settings/roles`

- **Route Name**: `api.v1.iam.roles.store`
- **Action**: `Modules\Platform\Identity\Http\Controllers\IdentityRoleController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Illuminate\Auth\Middleware\Authorize:settings.roles.create`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Platform\Identity\Http\Requests\StoreRoleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `[$required, 'string', 'max:120']`
    - `description`: `['nullable', 'string', 'max:1000']`
    - `permissions`: `[$this->isMethod('POST') ? 'present' : 'sometimes', 'array']`
    - `permissions.*`: `['string', 'max:120']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Platform\Identity\Http\Resources\RoleResource`
  - `id`: `$this->id`
  - `key`: `$this->key`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `is_system`: `$this->is_system`
  - `permissions`: `$this->whenLoaded('permissions', fn() => $this->permissions->pluck('permission')->values())`
  - `abac_rules`: `$this->whenLoaded('abacRules', fn() => $this->abacRules->map(fn($r) => ['permission' => $r->permission, 'effect' => $r->effect, 'conditions' => $r->conditions])->values())`
  - `field_policies`: `$this->whenLoaded('fieldPolicies', fn() => $this->fieldPolicies->map(fn($p) => ['resource' => $p->resource, 'field' => $p->field, 'visibility' => $p->visibility->value, 'kind' => $p->kind])->values())`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'permissions'`
- **Service / Action Calls**: `$this->roles->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/settings/roles/{role}`

- **Route Name**: `api.v1.iam.roles.show`
- **Action**: `Modules\Platform\Identity\Http\Controllers\IdentityRoleController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Illuminate\Auth\Middleware\Authorize:settings.roles.view`

#### Parametri di Route e Query String
- **Route Params**: `role`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Platform\Identity\Http\Resources\RoleResource`
  - `id`: `$this->id`
  - `key`: `$this->key`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `is_system`: `$this->is_system`
  - `permissions`: `$this->whenLoaded('permissions', fn() => $this->permissions->pluck('permission')->values())`
  - `abac_rules`: `$this->whenLoaded('abacRules', fn() => $this->abacRules->map(fn($r) => ['permission' => $r->permission, 'effect' => $r->effect, 'conditions' => $r->conditions])->values())`
  - `field_policies`: `$this->whenLoaded('fieldPolicies', fn() => $this->fieldPolicies->map(fn($p) => ['resource' => $p->resource, 'field' => $p->field, 'visibility' => $p->visibility->value, 'kind' => $p->kind])->values())`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['permissions', 'abacRules', 'fieldPolicies']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/settings/roles/{role}`

- **Route Name**: `api.v1.iam.roles.update`
- **Action**: `Modules\Platform\Identity\Http\Controllers\IdentityRoleController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Illuminate\Auth\Middleware\Authorize:settings.roles.update`

#### Parametri di Route e Query String
- **Route Params**: `role`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Platform\Identity\Http\Requests\StoreRoleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `[$required, 'string', 'max:120']`
    - `description`: `['nullable', 'string', 'max:1000']`
    - `permissions`: `[$this->isMethod('POST') ? 'present' : 'sometimes', 'array']`
    - `permissions.*`: `['string', 'max:120']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Platform\Identity\Http\Resources\RoleResource`
  - `id`: `$this->id`
  - `key`: `$this->key`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `is_system`: `$this->is_system`
  - `permissions`: `$this->whenLoaded('permissions', fn() => $this->permissions->pluck('permission')->values())`
  - `abac_rules`: `$this->whenLoaded('abacRules', fn() => $this->abacRules->map(fn($r) => ['permission' => $r->permission, 'effect' => $r->effect, 'conditions' => $r->conditions])->values())`
  - `field_policies`: `$this->whenLoaded('fieldPolicies', fn() => $this->fieldPolicies->map(fn($p) => ['resource' => $p->resource, 'field' => $p->field, 'visibility' => $p->visibility->value, 'kind' => $p->kind])->values())`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'permissions'`
- **Service / Action Calls**: `$this->roles->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($ifMatch !== '' && $ifMatch !== md5((string) $model->updated_at?->toIso8601String()))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/settings/roles/{role}`

- **Route Name**: `api.v1.iam.roles.destroy`
- **Action**: `Modules\Platform\Identity\Http\Controllers\IdentityRoleController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Illuminate\Auth\Middleware\Authorize:settings.roles.delete`

#### Parametri di Route e Query String
- **Route Params**: `role`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, 'Role deleted')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->roles->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/settings/roles/{role}/abac-rules`

- **Route Name**: `api.v1.iam.roles.abac.show`
- **Action**: `Modules\Platform\Identity\Http\Controllers\IdentityRoleController@abacRules`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Illuminate\Auth\Middleware\Authorize:settings.roles.view`

#### Parametri di Route e Query String
- **Route Params**: `role`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Platform\Identity\Http\Resources\RoleResource`
  - `id`: `$this->id`
  - `key`: `$this->key`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `is_system`: `$this->is_system`
  - `permissions`: `$this->whenLoaded('permissions', fn() => $this->permissions->pluck('permission')->values())`
  - `abac_rules`: `$this->whenLoaded('abacRules', fn() => $this->abacRules->map(fn($r) => ['permission' => $r->permission, 'effect' => $r->effect, 'conditions' => $r->conditions])->values())`
  - `field_policies`: `$this->whenLoaded('fieldPolicies', fn() => $this->fieldPolicies->map(fn($p) => ['resource' => $p->resource, 'field' => $p->field, 'visibility' => $p->visibility->value, 'kind' => $p->kind])->values())`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'abacRules'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/settings/roles/{role}/abac-rules`

- **Route Name**: `api.v1.iam.roles.abac.update`
- **Action**: `Modules\Platform\Identity\Http\Controllers\IdentityRoleController@updateAbacRules`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Illuminate\Auth\Middleware\Authorize:settings.roles.update`

#### Parametri di Route e Query String
- **Route Params**: `role`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Platform\Identity\Http\Requests\UpsertAbacRuleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `rules`: `['present', 'array']`
    - `rules.*.permission`: `['required', 'string', 'max:120']`
    - `rules.*.effect`: `['required', Rule::in(['allow', 'deny'])]`
    - `rules.*.conditions`: `['required', 'array', 'min:1']`
    - `rules.*.conditions.*.attribute`: `['required', Rule::in(AbacCondition::ATTRIBUTES)]`
    - `rules.*.conditions.*.operator`: `['required', Rule::in(AbacCondition::OPERATORS)]`
    - `rules.*.conditions.*.value`: `['present']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse(null, 'ABAC rules saved')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->roles->upsertAbacRules()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/settings/roles/{role}/clone`

- **Route Name**: `api.v1.iam.roles.clone`
- **Action**: `Modules\Platform\Identity\Http\Controllers\IdentityRoleController@clone`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Illuminate\Auth\Middleware\Authorize:settings.roles.create`

#### Parametri di Route e Query String
- **Route Params**: `role`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `name`: `['required', 'string', 'max:120']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Platform\Identity\Http\Resources\RoleResource`
  - `id`: `$this->id`
  - `key`: `$this->key`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `is_system`: `$this->is_system`
  - `permissions`: `$this->whenLoaded('permissions', fn() => $this->permissions->pluck('permission')->values())`
  - `abac_rules`: `$this->whenLoaded('abacRules', fn() => $this->abacRules->map(fn($r) => ['permission' => $r->permission, 'effect' => $r->effect, 'conditions' => $r->conditions])->values())`
  - `field_policies`: `$this->whenLoaded('fieldPolicies', fn() => $this->fieldPolicies->map(fn($p) => ['resource' => $p->resource, 'field' => $p->field, 'visibility' => $p->visibility->value, 'kind' => $p->kind])->values())`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['permissions', 'abacRules', 'fieldPolicies']`
- **Service / Action Calls**: `$this->roles->clone()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/settings/roles/{role}/field-policies`

- **Route Name**: `api.v1.iam.roles.fields.show`
- **Action**: `Modules\Platform\Identity\Http\Controllers\IdentityRoleController@fieldPolicies`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Illuminate\Auth\Middleware\Authorize:settings.roles.view`

#### Parametri di Route e Query String
- **Route Params**: `role`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Platform\Identity\Http\Resources\RoleResource`
  - `id`: `$this->id`
  - `key`: `$this->key`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `is_system`: `$this->is_system`
  - `permissions`: `$this->whenLoaded('permissions', fn() => $this->permissions->pluck('permission')->values())`
  - `abac_rules`: `$this->whenLoaded('abacRules', fn() => $this->abacRules->map(fn($r) => ['permission' => $r->permission, 'effect' => $r->effect, 'conditions' => $r->conditions])->values())`
  - `field_policies`: `$this->whenLoaded('fieldPolicies', fn() => $this->fieldPolicies->map(fn($p) => ['resource' => $p->resource, 'field' => $p->field, 'visibility' => $p->visibility->value, 'kind' => $p->kind])->values())`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'fieldPolicies'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/settings/roles/{role}/field-policies`

- **Route Name**: `api.v1.iam.roles.fields.update`
- **Action**: `Modules\Platform\Identity\Http\Controllers\IdentityRoleController@updateFieldPolicies`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Illuminate\Auth\Middleware\Authorize:settings.roles.update`

#### Parametri di Route e Query String
- **Route Params**: `role`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Platform\Identity\Http\Requests\UpsertFieldPolicyRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `policies`: `['present', 'array']`
    - `policies.*.resource`: `['required', 'string', 'max:80']`
    - `policies.*.field`: `['required', 'string', 'max:80']`
    - `policies.*.visibility`: `['required', Rule::in(['visible', 'masked', 'hidden'])]`
    - `policies.*.kind`: `['sometimes', Rule::in(['amount', 'iban'])]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse(null, 'Field policies saved')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->roles->upsertFieldPolicies()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/settings/translations`

- **Route Name**: `api.v1.localization.translations.index`
- **Action**: `Modules\Platform\Localization\Http\Controllers\TranslationAdminController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `Modules\Platform\Localization\Http\Middleware\ResolveRequestLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Platform\Localization\Http\Requests\ListTranslationsRequest`
  - `authorize()`: `return $this->mayRead();`
  - **Regole**:
    - `filter`: `['sometimes', 'array']`
    - `filter.locale`: `['required', 'string', 'in:' . implode(',', $this->localeCodes())]`
    - `filter.group`: `['nullable', 'string', 'max:100', 'regex:/^[A-Za-z0-9_\-]+$/']`
    - `filter.missing`: `['nullable', 'boolean']`
    - `filter.search`: `['nullable', 'string', 'max:200']`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:200']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Platform\Localization\Http\Resources\TranslationRowResource`
  - `key`: `$this->resource['key']`
  - `group`: `$this->resource['group']`
  - `locale`: `$this->resource['locale']`
  - `value`: `$this->resource['value']`
  - `system_value`: `$this->resource['system_value']`
  - `is_overridden`: `(bool) $this->resource['is_overridden']`
  - `is_locked`: `(bool) $this->resource['is_locked']`
  - `is_deprecated`: `(bool) $this->resource['is_deprecated']`
  - `is_missing`: `(bool) $this->resource['is_missing']`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/settings/translations/export`

- **Route Name**: `api.v1.localization.translations.export`
- **Action**: `Modules\Platform\Localization\Http\Controllers\TranslationAdminController@export`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `Modules\Platform\Localization\Http\Middleware\ResolveRequestLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Platform\Localization\Http\Requests\ExportTranslationsRequest`
  - `authorize()`: `return $this->mayRead();`
  - **Regole**:
    - `locales`: `['required', 'array', 'min:1', 'max:5']`
    - `locales.*`: `['string', 'distinct', 'in:' . implode(',', $this->localeCodes())]`
    - `format`: `['nullable', 'string', 'in:xlsx,csv']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/settings/translations/import`

- **Route Name**: `api.v1.localization.translations.import`
- **Action**: `Modules\Platform\Localization\Http\Controllers\TranslationAdminController@import`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:20,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `Modules\Platform\Localization\Http\Middleware\ResolveRequestLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Platform\Localization\Http\Requests\ImportTranslationsRequest`
  - `authorize()`: `return $this->mayWrite();`
  - **Regole**:
    - `file`: `['required', 'file', 'mimes:xlsx,csv,txt', 'extensions:xlsx,csv', 'max:5120']`
    - `dry_run`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Platform\Localization\Http\Resources\ImportResultResource`
  - `__raw__`: `$row`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!$dryRun && $result->hasErrors())`
  - Branch: `catch (LockedTranslationException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/settings/translations/{group}/{key}`

- **Route Name**: `api.v1.localization.translations.update`
- **Action**: `Modules\Platform\Localization\Http\Controllers\TranslationAdminController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `Modules\Platform\Localization\Http\Middleware\ResolveRequestLocale`

#### Parametri di Route e Query String
- **Route Params**: `group`, `key`
- **Query/Input Estratti**:
  - `acknowledge_fiscal_warning`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Platform\Localization\Http\Requests\UpsertTranslationRequest`
  - `authorize()`: `return $this->mayWrite();`
  - `prepareForValidation()`: `$this->merge(['key' => $this->route('group') . '.' . $this->route('key')]);`
  - **Regole**:
    - `locale`: `['required', 'string', 'in:' . implode(',', $this->localeCodes())]`
    - `value`: `['required', 'string', 'max:5000']`
    - `acknowledge_fiscal_warning`: `['sometimes', 'boolean']`
    - `key`: `['required', 'string', 'max:255', static function (string $attribute, mixed $value, Closure $fail): void {
    if (!is_string($value) || !TranslationKey::isValid($value)) {
        $fail(__('localization.validation.key_format'));
    }
}]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Platform\Localization\Http\Resources\TranslationRowResource`
  - `key`: `$this->resource['key']`
  - `group`: `$this->resource['group']`
  - `locale`: `$this->resource['locale']`
  - `value`: `$this->resource['value']`
  - `system_value`: `$this->resource['system_value']`
  - `is_overridden`: `(bool) $this->resource['is_overridden']`
  - `is_locked`: `(bool) $this->resource['is_locked']`
  - `is_deprecated`: `(bool) $this->resource['is_deprecated']`
  - `is_missing`: `(bool) $this->resource['is_missing']`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($protection->blocks())`
  - Branch: `if ($protection->needsAcknowledgement() && !$request->boolean('acknowledge_fiscal_warning'))`
  - Branch: `catch (LockedTranslationException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/settings/users/{user}/impersonate`

- **Route Name**: `api.v1.iam.users.impersonate`
- **Action**: `Modules\Platform\Identity\Http\Controllers\ImpersonationController@start`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:6,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Illuminate\Auth\Middleware\Authorize:settings.users.update`

#### Parametri di Route e Query String
- **Route Params**: `user`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Platform\Identity\Http\Requests\StartImpersonationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `consent_reference`: `['required', 'string', 'max:255']`
    - `ttl_minutes`: `['sometimes', 'integer', 'min:1', 'max:30']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **Inline Response**: `successResponse($data, 'Impersonation started', Response::HTTP_CREATED)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`, `$this->impersonation->start()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (DomainException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/settings/users/{user}/impersonate`

- **Route Name**: `api.v1.iam.users.impersonate.end`
- **Action**: `Modules\Platform\Identity\Http\Controllers\ImpersonationController@end`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Illuminate\Auth\Middleware\Authorize:settings.users.update`

#### Parametri di Route e Query String
- **Route Params**: `user`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(['closed' => $closed], 'Impersonation ended')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`, `$this->impersonation->end()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/settings/users/{user}/revoke-sessions`

- **Route Name**: `api.v1.iam.users.revoke-sessions`
- **Action**: `Modules\Platform\Identity\Http\Controllers\UserSessionAdminController@revoke`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Illuminate\Auth\Middleware\Authorize:settings.users.update`

#### Parametri di Route e Query String
- **Route Params**: `user`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($revoked, 'Sessions revoked')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`, `$this->sessions->revokeAll()`
- **Eventi / Job**: `SessionsRevoked`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($target->is($request->user()))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/settings/users/{user}/roles`

- **Route Name**: `api.v1.iam.users.roles`
- **Action**: `Modules\Platform\Identity\Http\Controllers\IdentityRoleController@assign`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Illuminate\Auth\Middleware\Authorize:settings.users.update`

#### Parametri di Route e Query String
- **Route Params**: `user`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Platform\Identity\Http\Requests\AssignRoleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `role_ids`: `['required', 'array', 'min:1']`
    - `role_ids.*`: `['uuid']`
    - `company_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse(null, 'Roles assigned')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->roles->assign()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/{resource}/{id}/translations`

- **Route Name**: `api.v1.localization.resources.translations.show`
- **Action**: `Modules\Platform\Localization\Http\Controllers\ResourceTranslationController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `Modules\Platform\Localization\Http\Middleware\ResolveRequestLocale`

#### Parametri di Route e Query String
- **Route Params**: `resource`, `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Platform\Localization\Http\Resources\ResourceTranslationsResource`
  - `__raw__`: `$this->resource`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/{resource}/{id}/translations`

- **Route Name**: `api.v1.localization.resources.translations.update`
- **Action**: `Modules\Platform\Localization\Http\Controllers\ResourceTranslationController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `Modules\Platform\Localization\Http\Middleware\ResolveRequestLocale`

#### Parametri di Route e Query String
- **Route Params**: `resource`, `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Platform\Localization\Http\Requests\UpsertResourceTranslationRequest`
  - `authorize()`: `return $this->mayWrite();`
  - **Regole**:
    - `translations`: `['required', 'array', 'min:1']`
    - `translations.*`: `['array']`
    - `translations.*.*`: `['nullable', 'string', 'max:5000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Platform\Localization\Http\Resources\ResourceTranslationsResource`
  - `__raw__`: `$this->resource`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (ReadOnlyResourceException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

