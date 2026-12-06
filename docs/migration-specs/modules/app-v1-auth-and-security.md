# Modulo: APP V1 AUTH AND SECURITY

Totale endpoint: **89**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `POST` | `/api/v1/auth/2fa/challenge` | `api.v1.passkeys.2fa.challenge` | `App\Http\Controllers\Api\V1\AuthController@twoFactorChallenge` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:two-factor-challenge` |
| `POST` | `/api/v1/auth/2fa/totp` | `api.v1.iam.2fa.totp.enable` | `App\Http\Controllers\Api\V1\TwoFactorController@enable` | `api, Illuminate\Routing\Middleware\ThrottleRequests:6,1, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `DELETE` | `/api/v1/auth/2fa/totp` | `api.v1.iam.2fa.totp.disable` | `App\Http\Controllers\Api\V1\TwoFactorController@disable` | `api, Illuminate\Routing\Middleware\ThrottleRequests:6,1, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/auth/2fa/totp/confirm` | `api.v1.iam.2fa.totp.confirm` | `App\Http\Controllers\Api\V1\TwoFactorController@confirm` | `api, Illuminate\Routing\Middleware\ThrottleRequests:6,1, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/auth/forgot-password` | `auth.forgot-password` | `App\Http\Controllers\Api\V1\PasswordResetController@forgot` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:password-reset-request` |
| `GET|HEAD` | `/api/v1/auth/invitations/{token}` | `auth.invitations.show` | `App\Http\Controllers\Api\V1\InvitationAcceptanceController@show` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:invitation` |
| `POST` | `/api/v1/auth/invitations/{token}/accept` | `auth.invitations.accept` | `App\Http\Controllers\Api\V1\InvitationAcceptanceController@accept` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:invitation` |
| `POST` | `/api/v1/auth/login` | `auth.login` | `App\Http\Controllers\Api\V1\AuthController@login` | `api, App\Http\Middleware\SetLocale, App\Http\Middleware\EnforceAuditLoginThrottle, Illuminate\Routing\Middleware\ThrottleRequests:login` |
| `POST` | `/api/v1/auth/logout` | `auth.logout` | `App\Http\Controllers\Api\V1\AuthController@logout` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `PUT` | `/api/v1/auth/password` | `auth.password.update` | `App\Http\Controllers\Api\V1\PasswordChangeController@update` | `api, Illuminate\Routing\Middleware\ThrottleRequests:password-change, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/auth/password-policy` | `auth.password-policy` | `App\Http\Controllers\Api\V1\PasswordPolicyController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/auth/password-policy/check` | `auth.password-policy.check` | `App\Http\Controllers\Api\V1\PasswordPolicyController@check` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:30,1` |
| `GET|HEAD` | `/api/v1/auth/password-policy/rules` | `auth.password-policy.rules` | `App\Http\Controllers\Api\V1\PasswordPolicyController@rules` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1` |
| `GET|HEAD` | `/api/v1/auth/profile` | `auth.profile` | `App\Http\Controllers\Api\V1\AuthController@profile` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/auth/refresh` | `auth.refresh` | `App\Http\Controllers\Api\V1\AuthController@refresh` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/auth/register` | `auth.register` | `App\Http\Controllers\Api\V1\RegistrationController@register` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:registration` |
| `POST` | `/api/v1/auth/resend-reset-password-email` | `auth.resend-reset-password-email` | `App\Http\Controllers\Api\V1\PasswordResetController@resend` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:password-reset-request` |
| `POST` | `/api/v1/auth/resend-verification-email` | `auth.resend-verification-email` | `App\Http\Controllers\Api\V1\RegistrationController@resend` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:verification-resend` |
| `POST` | `/api/v1/auth/reset-password` | `auth.reset-password` | `App\Http\Controllers\Api\V1\PasswordResetController@reset` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:password-reset-attempt` |
| `POST` | `/api/v1/auth/saml/start` | `auth.saml.start` | `App\Http\Controllers\Api\V1\SamlLoginController@start` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:20,1` |
| `POST` | `/api/v1/auth/saml/{tenantId}/acs` | `auth.saml.acs` | `App\Http\Controllers\Api\V1\SamlLoginController@acs` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:20,1` |
| `GET|HEAD` | `/api/v1/auth/saml/{tenantId}/metadata` | `auth.saml.metadata` | `App\Http\Controllers\Api\V1\SamlLoginController@metadata` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1` |
| `GET|HEAD` | `/api/v1/auth/saml/{tenantId}/slo` | `auth.saml.slo` | `App\Http\Controllers\Api\V1\SamlLoginController@slo` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:20,1` |
| `GET|HEAD` | `/api/v1/auth/sessions` | `auth.sessions.index` | `App\Http\Controllers\Api\V1\SessionController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/auth/sessions/revoke-others` | `auth.sessions.revoke-others` | `App\Http\Controllers\Api\V1\SessionController@revokeOthers` | `api, Illuminate\Routing\Middleware\ThrottleRequests:6,1, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `DELETE` | `/api/v1/auth/sessions/{kind}/{id}` | `auth.sessions.destroy` | `App\Http\Controllers\Api\V1\SessionController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/auth/sso/callback` | `auth.sso.callback` | `App\Http\Controllers\Api\V1\SsoLoginController@callback` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:20,1` |
| `POST` | `/api/v1/auth/sso/discover` | `auth.sso.discover` | `App\Http\Controllers\Api\V1\SsoDiscoveryController@discover` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:20,1` |
| `POST` | `/api/v1/auth/sso/exchange` | `auth.sso.exchange` | `App\Http\Controllers\Api\V1\SsoLoginController@exchange` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:20,1` |
| `POST` | `/api/v1/auth/sso/start` | `auth.sso.start` | `App\Http\Controllers\Api\V1\SsoLoginController@start` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:20,1` |
| `GET|POST|HEAD` | `/api/v1/auth/sso/{provider}/callback` | `api.v1.passkeys.sso.callback` | `App\Http\Controllers\Api\V1\SsoLoginController@callback` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:20,1` |
| `GET|HEAD` | `/api/v1/auth/sso/{provider}/redirect` | `api.v1.passkeys.sso.redirect` | `App\Http\Controllers\Api\V1\SsoLoginController@redirect` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:20,1` |
| `POST` | `/api/v1/auth/switch-tenant` | `auth.switch-tenant` | `App\Http\Controllers\Api\V1\AuthController@switchTenant` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/auth/two-factor` | `auth.two-factor.status` | `App\Http\Controllers\Api\V1\TwoFactorController@status` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/auth/two-factor-challenge` | `auth.two-factor-challenge` | `App\Http\Controllers\Api\V1\AuthController@twoFactorChallenge` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:two-factor-challenge` |
| `POST` | `/api/v1/auth/two-factor/challenge/email` | `auth.two-factor.challenge.email` | `App\Http\Controllers\Api\V1\TwoFactorChallengeController@sendEmail` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:two-factor-challenge` |
| `POST` | `/api/v1/auth/two-factor/challenge/push` | `auth.two-factor.challenge.push` | `App\Http\Controllers\Api\V1\TwoFactorPushController@challenge` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:two-factor-challenge` |
| `POST` | `/api/v1/auth/two-factor/challenge/push/status` | `auth.two-factor.challenge.push.status` | `App\Http\Controllers\Api\V1\TwoFactorPushController@status` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:90,1` |
| `POST` | `/api/v1/auth/two-factor/challenge/sms` | `auth.two-factor.challenge.sms` | `App\Http\Controllers\Api\V1\TwoFactorChallengeController@sendSms` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:two-factor-challenge` |
| `POST` | `/api/v1/auth/two-factor/challenge/webauthn/options` | `auth.two-factor.challenge.webauthn.options` | `App\Http\Controllers\Api\V1\TwoFactorChallengeController@webauthnOptions` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:two-factor-challenge` |
| `POST` | `/api/v1/auth/two-factor/confirm` | `auth.two-factor.confirm` | `App\Http\Controllers\Api\V1\TwoFactorController@confirm` | `api, Illuminate\Routing\Middleware\ThrottleRequests:6,1, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/auth/two-factor/disable` | `auth.two-factor.disable` | `App\Http\Controllers\Api\V1\TwoFactorController@disable` | `api, Illuminate\Routing\Middleware\ThrottleRequests:6,1, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `DELETE` | `/api/v1/auth/two-factor/email` | `auth.two-factor.email.destroy` | `App\Http\Controllers\Api\V1\TwoFactorEmailController@destroy` | `api, Illuminate\Routing\Middleware\ThrottleRequests:6,1, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/auth/two-factor/email/confirm` | `auth.two-factor.email.confirm` | `App\Http\Controllers\Api\V1\TwoFactorEmailController@confirm` | `api, Illuminate\Routing\Middleware\ThrottleRequests:6,1, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/auth/two-factor/email/enable` | `auth.two-factor.email.enable` | `App\Http\Controllers\Api\V1\TwoFactorEmailController@enable` | `api, Illuminate\Routing\Middleware\ThrottleRequests:6,1, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/auth/two-factor/email/send` | `auth.two-factor.email.send` | `App\Http\Controllers\Api\V1\TwoFactorEmailController@send` | `api, Illuminate\Routing\Middleware\ThrottleRequests:6,1, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/auth/two-factor/enable` | `auth.two-factor.enable` | `App\Http\Controllers\Api\V1\TwoFactorController@enable` | `api, Illuminate\Routing\Middleware\ThrottleRequests:6,1, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `DELETE` | `/api/v1/auth/two-factor/push` | `auth.two-factor.push.destroy` | `App\Http\Controllers\Api\V1\TwoFactorPushController@disable` | `api, Illuminate\Routing\Middleware\ThrottleRequests:6,1, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/auth/two-factor/push/enable` | `auth.two-factor.push.enable` | `App\Http\Controllers\Api\V1\TwoFactorPushController@enable` | `api, Illuminate\Routing\Middleware\ThrottleRequests:6,1, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/auth/two-factor/push/pending` | `auth.two-factor.push.pending` | `App\Http\Controllers\Api\V1\TwoFactorPushController@pending` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/auth/two-factor/push/{id}/decision` | `auth.two-factor.push.decision` | `App\Http\Controllers\Api\V1\TwoFactorPushController@decide` | `api, Illuminate\Routing\Middleware\ThrottleRequests:20,1, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/auth/two-factor/recovery-codes` | `auth.two-factor.recovery-codes` | `App\Http\Controllers\Api\V1\TwoFactorController@regenerateRecoveryCodes` | `api, Illuminate\Routing\Middleware\ThrottleRequests:6,1, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `DELETE` | `/api/v1/auth/two-factor/sms` | `auth.two-factor.sms.destroy` | `App\Http\Controllers\Api\V1\TwoFactorSmsController@destroy` | `api, Illuminate\Routing\Middleware\ThrottleRequests:6,1, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/auth/two-factor/sms/confirm` | `auth.two-factor.sms.confirm` | `App\Http\Controllers\Api\V1\TwoFactorSmsController@confirm` | `api, Illuminate\Routing\Middleware\ThrottleRequests:6,1, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/auth/two-factor/sms/enable` | `auth.two-factor.sms.enable` | `App\Http\Controllers\Api\V1\TwoFactorSmsController@enable` | `api, Illuminate\Routing\Middleware\ThrottleRequests:6,1, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/auth/two-factor/sms/send` | `auth.two-factor.sms.send` | `App\Http\Controllers\Api\V1\TwoFactorSmsController@send` | `api, Illuminate\Routing\Middleware\ThrottleRequests:6,1, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/auth/two-factor/trusted-devices` | `auth.two-factor.trusted-devices.index` | `App\Http\Controllers\Api\V1\TrustedDeviceController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `DELETE` | `/api/v1/auth/two-factor/trusted-devices` | `auth.two-factor.trusted-devices.destroy-all` | `App\Http\Controllers\Api\V1\TrustedDeviceController@destroyAll` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `DELETE` | `/api/v1/auth/two-factor/trusted-devices/{id}` | `auth.two-factor.trusted-devices.destroy` | `App\Http\Controllers\Api\V1\TrustedDeviceController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/auth/validate-reset-token` | `auth.validate-reset-token` | `App\Http\Controllers\Api\V1\PasswordResetController@validateToken` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:password-reset-attempt` |
| `GET|HEAD` | `/api/v1/auth/verify-email` | `auth.verify-email` | `App\Http\Controllers\Api\V1\RegistrationController@verify` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:email-verification` |
| `GET|HEAD` | `/api/v1/profile/sessions` | `api.v1.iam.profile.sessions.index` | `App\Http\Controllers\Api\V1\SessionController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `DELETE` | `/api/v1/profile/sessions/{id}` | `api.v1.iam.profile.sessions.destroy` | `App\Http\Controllers\Api\V1\SessionController@destroyAny` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/security/pii/unmask` | `security.pii.unmask` | `App\Http\Controllers\Api\V1\SecurityCenterController@unmask` | `api, Illuminate\Routing\Middleware\ThrottleRequests:30,1, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:audit_trail, App\Http\Middleware\EnsureAuditPermission:privacy.pii.unmask` |
| `GET|HEAD` | `/api/v1/security/posture` | `security.posture` | `App\Http\Controllers\Api\V1\SecurityCenterController@posture` | `api, Illuminate\Routing\Middleware\ThrottleRequests:20,1, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:audit_trail, App\Http\Middleware\EnsureAuditPermission:audit.view` |
| `GET|HEAD` | `/api/v1/settings/security/audit` | `settings.security.audit` | `App\Http\Controllers\Api\V1\SecurityAuditController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `GET|HEAD` | `/api/v1/settings/security/audit/event-types` | `settings.security.audit.event-types` | `App\Http\Controllers\Api\V1\SecurityAuditController@eventTypes` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `GET|HEAD` | `/api/v1/settings/security/mfa-report` | `settings.security.mfa-report` | `App\Http\Controllers\Api\V1\SecurityPostureController@mfaReport` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `GET|HEAD` | `/api/v1/settings/security/policy` | `settings.security.policy` | `App\Http\Controllers\Api\V1\SecurityPolicyController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `PUT` | `/api/v1/settings/security/policy` | `settings.security.policy.update` | `App\Http\Controllers\Api\V1\SecurityPolicyController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `GET|HEAD` | `/api/v1/settings/security/posture` | `settings.security.posture` | `App\Http\Controllers\Api\V1\SecurityPostureController@posture` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `GET|HEAD` | `/api/v1/settings/security/saml` | `settings.security.saml` | `App\Http\Controllers\Api\V1\SamlProviderController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `PUT` | `/api/v1/settings/security/saml` | `settings.security.saml.update` | `App\Http\Controllers\Api\V1\SamlProviderController@upsert` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `DELETE` | `/api/v1/settings/security/saml` | `settings.security.saml.destroy` | `App\Http\Controllers\Api\V1\SamlProviderController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `POST` | `/api/v1/settings/security/saml/metadata` | `settings.security.saml.metadata` | `App\Http\Controllers\Api\V1\SamlProviderController@refreshMetadata` | `api, Illuminate\Routing\Middleware\ThrottleRequests:10,1, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `GET|HEAD` | `/api/v1/settings/security/scim` | `settings.security.scim` | `App\Http\Controllers\Api\V1\ScimTokenController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `GET|HEAD` | `/api/v1/settings/security/scim/group-mappings` | `settings.security.scim.group-mappings` | `App\Http\Controllers\Api\V1\ScimGroupSettingsController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `PUT` | `/api/v1/settings/security/scim/group-mappings` | `settings.security.scim.group-mappings.upsert` | `App\Http\Controllers\Api\V1\ScimGroupSettingsController@upsert` | `api, Illuminate\Routing\Middleware\ThrottleRequests:30,1, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `DELETE` | `/api/v1/settings/security/scim/group-mappings/{id}` | `settings.security.scim.group-mappings.destroy` | `App\Http\Controllers\Api\V1\ScimGroupSettingsController@destroy` | `api, Illuminate\Routing\Middleware\ThrottleRequests:30,1, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `GET|HEAD` | `/api/v1/settings/security/scim/logs` | `settings.security.scim.logs` | `App\Http\Controllers\Api\V1\ScimGroupSettingsController@logs` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `POST` | `/api/v1/settings/security/scim/token` | `settings.security.scim.rotate` | `App\Http\Controllers\Api\V1\ScimTokenController@rotate` | `api, Illuminate\Routing\Middleware\ThrottleRequests:6,1, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `DELETE` | `/api/v1/settings/security/scim/token` | `settings.security.scim.revoke` | `App\Http\Controllers\Api\V1\ScimTokenController@revoke` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `GET|HEAD` | `/api/v1/settings/security/sso` | `settings.security.sso` | `App\Http\Controllers\Api\V1\SsoProviderController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `PUT` | `/api/v1/settings/security/sso` | `settings.security.sso.update` | `App\Http\Controllers\Api\V1\SsoProviderController@upsert` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `DELETE` | `/api/v1/settings/security/sso` | `settings.security.sso.destroy` | `App\Http\Controllers\Api\V1\SsoProviderController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `POST` | `/api/v1/settings/security/sso/discovery` | `settings.security.sso.discovery` | `App\Http\Controllers\Api\V1\SsoProviderController@refreshDiscovery` | `api, Illuminate\Routing\Middleware\ThrottleRequests:10,1, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `GET|HEAD` | `/api/v1/settings/security/two-factor` | `settings.security.two-factor` | `App\Http\Controllers\Api\V1\TwoFactorController@policy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `PUT` | `/api/v1/settings/security/two-factor` | `settings.security.two-factor.update` | `App\Http\Controllers\Api\V1\TwoFactorController@updatePolicy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `POST` | `/api/v1/settings/users/{userId}/two-factor/reset` | `settings.users.two-factor.reset` | `App\Http\Controllers\Api\V1\TwoFactorController@resetMember` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `POST /api/v1/auth/2fa/challenge`

- **Route Name**: `api.v1.passkeys.2fa.challenge`
- **Action**: `App\Http\Controllers\Api\V1\AuthController@twoFactorChallenge`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:two-factor-challenge`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `remember_device`
  - `device_name`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Auth\TwoFactorChallengeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `challenge_token`: `['required', 'string', 'size:64']`
    - `code`: `['nullable', 'required_without_all:recovery_code,email_code,sms_code,webauthn,push', 'string', 'max:16']`
    - `recovery_code`: `['nullable', 'string', 'max:32']`
    - `email_code`: `['nullable', 'string', 'max:16']`
    - `sms_code`: `['nullable', 'string', 'max:16']`
    - `push`: `['nullable', 'array']`
    - `push.request_id`: `['required_with:push', 'uuid']`
    - `webauthn`: `['nullable', 'array']`
    - `webauthn.ceremony_id`: `['required_with:webauthn', 'string', 'max:64']`
    - `webauthn.credential`: `['required_with:webauthn', 'array']`
    - `remember_device`: `['sometimes', 'boolean']`
    - `device_name`: `['nullable', 'string', 'max:120']`

#### Response Schema (Status: 200, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->twoFactor->findChallenge()`, `$this->responder->cannotOpenAccess()`, `$this->lockout->isLocked()`, `$this->twoFactor->forgetChallenge()`, `$this->verifier->verify()`, `$this->twoFactor->recordFailedAttempt()`, `$this->audit->record()`, `$this->lockout->recordFailure()`, `$this->policies->methodAllowed()`, `$this->twoFactor->remainingRecoveryCodes()`, `$this->trustedDevices->enabled()`, `$this->trustedDevices->issue()`, `$this->responder->respond()`
- **Eventi / Job**: `Failed`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($challenge === null || $user === null)`
  - Branch: `if (($blocked = $this->responder->cannotOpenAccess($request, (bool) ($challenge['token_mode'] ?? false))) !== null)`
  - Branch: `if ($this->lockout->isLocked($user))`
  - Branch: `if (!$result->isPassed())`
  - Branch: `if ($exhausted)`
  - Branch: `if (!$this->policies->methodAllowed($challenge['tenant_id'], $method))`
  - Branch: `if (!$user->is_active || $user->email_verified_at === null)`
  - Branch: `if ($challenge['tenant_id'] !== null && $activeTenant === null)`
  - Branch: `if ($method === TwoFactorAuthentication::METHOD_RECOVERY_CODE)`
  - Branch: `if ($method === TwoFactorAuthentication::METHOD_WEBAUTHN)`
  - Branch: `if ($request->boolean('remember_device') && $this->trustedDevices->enabled())`
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/auth/2fa/totp`

- **Route Name**: `api.v1.iam.2fa.totp.enable`
- **Action**: `App\Http\Controllers\Api\V1\TwoFactorController@enable`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:6,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Auth\ConfirmedPasswordRequest`
  - `authorize()`: `return $this->user() instanceof User;`
  - **Regole**:
    - `current_password`: `['required', 'string', function (string $attribute, mixed $value, Closure $fail): void {
    $user = $this->user();
    if (!$user instanceof User || !is_string($value) || !Hash::check($value, (string) $user->password)) {
        $fail(__('two_factor.errors.password_invalid'));
    }
}]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(data: $setup, message: __('two_factor.messages.setup_started'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->twoFactor->hasTotp()`, `$this->twoFactor->beginSetup()`, `$this->audit->record()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($this->twoFactor->hasTotp($user))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/auth/2fa/totp`

- **Route Name**: `api.v1.iam.2fa.totp.disable`
- **Action**: `App\Http\Controllers\Api\V1\TwoFactorController@disable`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:6,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Auth\DisableTwoFactorRequest`
  - **Regole**:
    - `code`: `['nullable', 'required_without_all:recovery_code,email_code,sms_code', 'string', 'max:16']`
    - `recovery_code`: `['nullable', 'string', 'max:32']`
    - `email_code`: `['nullable', 'string', 'max:16']`
    - `sms_code`: `['nullable', 'string', 'max:16']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(data: $this->statusOf($user), message: __('two_factor.messages.disabled'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->twoFactor->hasTotp()`, `$this->twoFactor->otherFactorsExist()`, `$this->twoFactor->verifyCode()`, `$this->twoFactor->disable()`, `$this->audit->record()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!$this->twoFactor->hasTotp($user))`
  - Branch: `if (!$this->twoFactor->otherFactorsExist($user, TwoFactorAuthentication::METHOD_TOTP) && ($blocked = $this->mandatoryMfaResponse($user)) !== null)`
  - Branch: `if ($this->twoFactor->verifyCode($user, $request->validated('code'), $request->validated('recovery_code'), $request->validated('email_code')) === null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/auth/2fa/totp/confirm`

- **Route Name**: `api.v1.iam.2fa.totp.confirm`
- **Action**: `App\Http\Controllers\Api\V1\TwoFactorController@confirm`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:6,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Auth\ConfirmTwoFactorRequest`
  - `authorize()`: `return $this->user() instanceof User;`
  - **Regole**:
    - `code`: `['required', 'string', 'max:16']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(data: ['recovery_codes' => $recoveryCodes], message: __('two_factor.messages.enabled'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->twoFactor->hasTotp()`, `$this->twoFactor->confirmSetup()`, `$this->audit->record()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($user->two_factor_secret === null || $this->twoFactor->hasTotp($user))`
  - Branch: `if ($recoveryCodes === null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/auth/forgot-password`

- **Route Name**: `auth.forgot-password`
- **Action**: `App\Http\Controllers\Api\V1\PasswordResetController@forgot`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:password-reset-request`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Auth\ForgotPasswordRequest`
- **FormRequest**: `App\Actions\Auth\RequestPasswordReset`

#### Response Schema (Status: 200, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/auth/invitations/{token}`

- **Route Name**: `auth.invitations.show`
- **Action**: `App\Http\Controllers\Api\V1\InvitationAcceptanceController@show`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:invitation`

#### Parametri di Route e Query String
- **Route Params**: `token`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **Inline Response**: `successResponse(data: $preview, message: 'Invitation retrieved')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->invitations->preview()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($preview === null)`
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/auth/invitations/{token}/accept`

- **Route Name**: `auth.invitations.accept`
- **Action**: `App\Http\Controllers\Api\V1\InvitationAcceptanceController@accept`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:invitation`

#### Parametri di Route e Query String
- **Route Params**: `token`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Auth\AcceptInvitationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `['sometimes', 'string', 'min:2', 'max:250']`
    - `password`: `['sometimes', 'string', 'confirmed', Password::defaults()]`

#### Response Schema (Status: 200, 403, 404, 422)
- **Inline Response**: `successResponse(data: $result, message: 'Invitation accepted')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->invitations->preview()`, `$this->invitations->accept()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($preview === null)`
  - Branch: `if ($preview['has_account'] && $session === null)`
  - Branch: `catch (SodConflictException)`
  - Branch: `catch (DomainException)`
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/auth/login`

- **Route Name**: `auth.login`
- **Action**: `App\Http\Controllers\Api\V1\AuthController@login`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `App\Http\Middleware\EnforceAuditLoginThrottle`, `Illuminate\Routing\Middleware\ThrottleRequests:login`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `email`: `['required', 'email']`
  - `password`: `['required', 'string']`
  - `tenant_id`: `['nullable', 'uuid']`
  - `trusted_device_token`: `['sometimes', 'nullable', 'string', 'size:64']`

#### Response Schema (Status: 200, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tokenModes->resolve()`, `$this->responder->cannotOpenAccess()`, `$this->audit->recordForUserTenants()`, `$this->lockout->recordFailure()`, `$this->lockout->isLocked()`, `$this->lockout->clear()`, `$this->policies->forTenant()`, `$this->breakGlass->allows()`, `$this->audit->record()`, `$this->passwordPolicy->passwordIsExpired()`, `$this->responder->secondFactorStep()`
- **Eventi / Job**: `Failed`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (($blocked = $this->responder->cannotOpenAccess($request, $tokenMode)) !== null)`
  - Branch: `if ($user === null || !$passwordMatches)`
  - Branch: `if ($user !== null)`
  - Branch: `if ($this->lockout->isLocked($user))`
  - Branch: `if (!$user->is_active)`
  - Branch: `if ($user->email_verified_at === null)`
  - Branch: `if ($tenants->isEmpty() && $user->hasSuspendedTenantMembership())`
  - Branch: `if ($accessRequest?->isPending())`
  - Branch: `if ($accessRequest?->isRejected())`
  - Branch: `if (!empty($validated['tenant_id']))`
  - Branch: `else (ramo negativo di `!empty($validated['tenant_id'])`)`
  - Branch: `if ($activeTenant === null)`
  - Branch: `if ($ssoOnly && $this->breakGlass->allows($user, (string) $activeTenant->id))`
  - Branch: `elseif ($ssoOnly)`
  - Branch: `if ($this->passwordPolicy->passwordIsExpired($user))`
  - Branch: `if (($challenge = $this->responder->secondFactorStep($request, $user, $activeTenant?->id, LoginResponder::METHOD_PASSWORD, $tokenMode)) !== null)`
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/auth/logout`

- **Route Name**: `auth.logout`
- **Action**: `App\Http\Controllers\Api\V1\AuthController@logout`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(data: ['idp_logout_url' => $idpLogoutUrl], message: 'Successfully logged out')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->ssoLogout->urlFor()`
- **Eventi / Job**: `Logout`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($token instanceof PersonalAccessToken)`
  - Branch: `if ($request->hasSession())`
  - Branch: `if ($user)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/auth/password`

- **Route Name**: `auth.password.update`
- **Action**: `App\Http\Controllers\Api\V1\PasswordChangeController@update`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:password-change`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Auth\ChangePasswordRequest`
  - `authorize()`: `return $this->user() instanceof User;`
  - **Regole**:
    - `current_password`: `['required', 'string', 'max:255']`
    - `password`: `['required', 'string', 'confirmed', 'different:current_password', Password::defaults()]`
    - `code`: `['nullable', 'string', 'max:16']`
    - `recovery_code`: `['nullable', 'string', 'max:32']`
    - `email_code`: `['nullable', 'string', 'max:16']`
    - `sms_code`: `['nullable', 'string', 'max:16']`
  - **Messaggi Custom**: `password.different => __('password_change.errors.same_password')`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(message: __('password_change.messages.changed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($problem === AuthProblem::PasswordChangeLocked)`
  - Branch: `if ($request->hasSession())`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/auth/password-policy`

- **Route Name**: `auth.password-policy`
- **Action**: `App\Http\Controllers\Api\V1\PasswordPolicyController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `App\Http\Resources\Auth\PasswordPolicyCheckResource`
  - `__raw__`: `$this->resource`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->policies->forUser()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/auth/password-policy/check`

- **Route Name**: `auth.password-policy.check`
- **Action**: `App\Http\Controllers\Api\V1\PasswordPolicyController@check`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:30,1`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Auth\CheckPasswordPolicyRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `password`: `['present', 'nullable', 'string', 'max:256']`
    - `tenant_id`: `['sometimes', 'nullable', 'uuid']`
    - `email`: `['sometimes', 'nullable', 'email', 'max:255']`

#### Response Schema (Status: 200, 422)
- **JsonResource**: `App\Http\Resources\Auth\PasswordPolicyCheckResource`
  - `__raw__`: `$this->resource`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->passwordPolicy->checklist()`, `$this->passwordPolicy->strength()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/auth/password-policy/rules`

- **Route Name**: `auth.password-policy.rules`
- **Action**: `App\Http\Controllers\Api\V1\PasswordPolicyController@rules`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Auth\PasswordRulesRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `tenant_id`: `['sometimes', 'nullable', 'uuid']`

#### Response Schema (Status: 200, 422)
- **JsonResource**: `App\Http\Resources\Auth\PasswordPolicyCheckResource`
  - `__raw__`: `$this->resource`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/auth/profile`

- **Route Name**: `auth.profile`
- **Action**: `App\Http\Controllers\Api\V1\AuthController@profile`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(data: ['id' => $user->id, 'name' => $user->name, 'email' => $user->email, 'phone' => $user->phone, 'locale' => $user->locale, 'is_active' => $user->is_active, 'is_platform_admin' => (bool) $user->is_platform_admin, 'permissions' => $activeTenant ? array_values(array_unique(array_merge(app(TenantMembershipService::class)->permissionsOf($user->tenants->firstWhere('id', $activeTenant->id)?->pivot?->permissions), LogisticsPermissions::forUser($user))))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'tenants'`
- **Service / Action Calls**: `$this->tenantContext->getTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/auth/refresh`

- **Route Name**: `auth.refresh`
- **Action**: `App\Http\Controllers\Api\V1\AuthController@refresh`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(data: ['auth_mode' => 'cookie'], message: 'Session refreshed successfully')`
- **Inline Response**: `successResponse(data: ['auth_mode' => 'token', 'token' => $newToken, 'token_type' => 'Bearer', 'expires_at' => $expiresAt], message: 'Token refreshed successfully')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->responder->issueToken()`
- **Eventi / Job**: `AccessTokenRefreshed`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!$token instanceof PersonalAccessToken)`
  - Branch: `if ($request->hasSession())`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/auth/register`

- **Route Name**: `auth.register`
- **Action**: `App\Http\Controllers\Api\V1\RegistrationController@register`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:registration`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Auth\RegisterRequest`
  - `authorize()`: `return true;`
  - `prepareForValidation()`: `$email = $this->input('email');
if (is_string($email)) {
    $this->merge(['email' => mb_strtolower(trim($email))]);
}`
  - **Regole**:
    - `first_name`: `['required', 'string', 'max:100']`
    - `last_name`: `['required', 'string', 'max:100']`
    - `email`: `['required', 'string', 'email:rfc', 'max:255']`
    - `password`: `['required', 'string', 'confirmed', Password::defaults()]`
    - `company_name`: `['required', 'string', 'max:255']`
    - `country`: `['required', 'string', Rule::enum(SupportedCountry::class)]`
    - `tax_id`: `['required', 'string', 'max:30', function (string $attribute, mixed $value, Closure $fail): void {
    if (TaxIdentifier::normalize((string) $value, (string) $this->input('country')) === null) {
        $fail(__('registration.errors.invalid_tax_id'));
    }
}]`
    - `terms_accepted`: `['accepted']`
    - `privacy_accepted`: `['accepted']`

#### Response Schema (Status: 200, 422)
- **Inline Response**: `successResponse(message: __('registration.messages.registered'), statusCode: Response::HTTP_ACCEPTED)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/auth/resend-reset-password-email`

- **Route Name**: `auth.resend-reset-password-email`
- **Action**: `App\Http\Controllers\Api\V1\PasswordResetController@resend`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:password-reset-request`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Auth\ForgotPasswordRequest`
- **FormRequest**: `App\Actions\Auth\RequestPasswordReset`

#### Response Schema (Status: 200, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/auth/resend-verification-email`

- **Route Name**: `auth.resend-verification-email`
- **Action**: `App\Http\Controllers\Api\V1\RegistrationController@resend`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:verification-resend`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Auth\ResendVerificationRequest`
  - `authorize()`: `return true;`
  - `prepareForValidation()`: `$email = $this->input('email');
if (is_string($email)) {
    $this->merge(['email' => mb_strtolower(trim($email))]);
}`
  - **Regole**:
    - `email`: `['required', 'string', 'email:rfc', 'max:255']`

#### Response Schema (Status: 200, 422)
- **Inline Response**: `successResponse(message: __('registration.messages.resent'), statusCode: Response::HTTP_ACCEPTED)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/auth/reset-password`

- **Route Name**: `auth.reset-password`
- **Action**: `App\Http\Controllers\Api\V1\PasswordResetController@reset`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:password-reset-attempt`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Auth\ResetPasswordRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `token`: `['required', 'string', 'max:255']`
    - `password`: `['required', 'string', 'confirmed', Password::defaults()]`

#### Response Schema (Status: 200, 422)
- **Inline Response**: `successResponse(message: __('password_reset.messages.updated')) : $this->problem($problem)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/auth/saml/start`

- **Route Name**: `auth.saml.start`
- **Action**: `App\Http\Controllers\Api\V1\SamlLoginController@start`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:20,1`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `tenant_id`: `['required', 'uuid']`

#### Response Schema (Status: 200, 422)
- **Inline Response**: `successResponse(data: ['redirect_url' => $url]), $secret)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->binding->issue()`, `$this->saml->start()`, `$this->binding->attach()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (SsoException)`
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/auth/saml/{tenantId}/acs`

- **Route Name**: `auth.saml.acs`
- **Action**: `App\Http\Controllers\Api\V1\SamlLoginController@acs`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:20,1`

#### Parametri di Route e Query String
- **Route Params**: `tenantId`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `SAMLResponse`: `['required', 'string', 'max:2097152']`
  - `RelayState`: `['required', 'string', 'max:256']`

#### Response Schema (Status: 200, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tokenModes->resolve()`, `$this->saml->complete()`, `$this->responder->respondToSso()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (SsoException)`
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/auth/saml/{tenantId}/metadata`

- **Route Name**: `auth.saml.metadata`
- **Action**: `App\Http\Controllers\Api\V1\SamlLoginController@metadata`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`

#### Parametri di Route e Query String
- **Route Params**: `tenantId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->saml->metadata()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (SsoException)`
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/auth/saml/{tenantId}/slo`

- **Route Name**: `auth.saml.slo`
- **Action**: `App\Http\Controllers\Api\V1\SamlLoginController@slo`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:20,1`

#### Parametri di Route e Query String
- **Route Params**: `tenantId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->saml->logout()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($url !== null)`
  - Branch: `catch (SsoException)`
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/auth/sessions`

- **Route Name**: `auth.sessions.index`
- **Action**: `App\Http\Controllers\Api\V1\SessionController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(data: $this->sessions->list($user, $this->currentTokenId($user), $this->currentSessionId($request)))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->sessions->list()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/auth/sessions/revoke-others`

- **Route Name**: `auth.sessions.revoke-others`
- **Action**: `App\Http\Controllers\Api\V1\SessionController@revokeOthers`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:6,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Auth\ConfirmedPasswordRequest`
  - `authorize()`: `return $this->user() instanceof User;`
  - **Regole**:
    - `current_password`: `['required', 'string', function (string $attribute, mixed $value, Closure $fail): void {
    $user = $this->user();
    if (!$user instanceof User || !is_string($value) || !Hash::check($value, (string) $user->password)) {
        $fail(__('two_factor.errors.password_invalid'));
    }
}]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(data: $revoked, message: __('sessions.messages.others_revoked'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->sessions->revokeOthers()`, `$this->audit->record()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/auth/sessions/{kind}/{id}`

- **Route Name**: `auth.sessions.destroy`
- **Action**: `App\Http\Controllers\Api\V1\SessionController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `kind`, `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(message: __('sessions.messages.revoked'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->sessions->revoke()`, `$this->audit->record()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!$this->sessions->revoke($user, $kind, $id))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/auth/sso/callback`

- **Route Name**: `auth.sso.callback`
- **Action**: `App\Http\Controllers\Api\V1\SsoLoginController@callback`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:20,1`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `code`: `['required', 'string', 'max:2048']`
  - `state`: `['required', 'string', 'max:256']`

#### Response Schema (Status: 200, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tokenModes->resolve()`, `$this->login->complete()`, `$this->binding->forget()`, `$this->responder->respondToSso()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (SsoException)`
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/auth/sso/discover`

- **Route Name**: `auth.sso.discover`
- **Action**: `App\Http\Controllers\Api\V1\SsoDiscoveryController@discover`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:20,1`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `email`: `['nullable', 'string', 'max:254', 'required_without:domain']`
  - `domain`: `['nullable', 'string', 'max:253', 'required_without:email']`

#### Response Schema (Status: 200, 422)
- **Inline Response**: `successResponse(data: ['sso' => $this->discovery->find($domain)])->header('Cache-Control', 'no-store')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->discovery->find()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (preg_match('/^(?!-)[a-z0-9-]+(\.[a-z0-9-]+)+$/', $domain) !== 1)`
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/auth/sso/exchange`

- **Route Name**: `auth.sso.exchange`
- **Action**: `App\Http\Controllers\Api\V1\SsoLoginController@exchange`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:20,1`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `code`: `['required', 'string', 'size:64']`

#### Response Schema (Status: 200, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->responder->cannotOpenAccess()`, `$this->signInCodes->redeem()`, `$this->binding->matches()`, `$this->binding->forget()`, `$this->responder->respondToSso()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (($blocked = $this->responder->cannotOpenAccess($request, false)) !== null)`
  - Branch: `if ($user === null || $tenant === null || !$user->is_active || !$this->binding->matches($request, $payload['binding'] ?? null))`
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/auth/sso/start`

- **Route Name**: `auth.sso.start`
- **Action**: `App\Http\Controllers\Api\V1\SsoLoginController@start`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:20,1`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `tenant_id`: `['required', 'uuid']`

#### Response Schema (Status: 200, 422)
- **Inline Response**: `successResponse(data: ['authorization_url' => $url]), $secret)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->binding->issue()`, `$this->login->start()`, `$this->binding->attach()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (SsoException)`
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|POST|HEAD /api/v1/auth/sso/{provider}/callback`

- **Route Name**: `api.v1.passkeys.sso.callback`
- **Action**: `App\Http\Controllers\Api\V1\SsoLoginController@callback`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:20,1`

#### Parametri di Route e Query String
- **Route Params**: `provider`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `code`: `['required', 'string', 'max:2048']`
  - `state`: `['required', 'string', 'max:256']`

#### Response Schema (Status: 200, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tokenModes->resolve()`, `$this->login->complete()`, `$this->binding->forget()`, `$this->responder->respondToSso()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (SsoException)`
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/auth/sso/{provider}/redirect`

- **Route Name**: `api.v1.passkeys.sso.redirect`
- **Action**: `App\Http\Controllers\Api\V1\SsoLoginController@redirect`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:20,1`

#### Parametri di Route e Query String
- **Route Params**: `provider`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->binding->issue()`, `$this->login->start()`, `$this->binding->attach()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (SsoException)`
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/auth/switch-tenant`

- **Route Name**: `auth.switch-tenant`
- **Action**: `App\Http\Controllers\Api\V1\AuthController@switchTenant`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `tenant_id`: `['nullable', 'uuid', 'exists:tenants,id']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse(data: ['tenant_id' => null, 'name' => null, 'country' => null, 'role' => null], message: 'Active organization cleared successfully')`
- **Inline Response**: `successResponse(data: ['tenant_id' => $tenant->id, 'name' => $tenant->name, 'country' => $tenant->country, 'role' => $user->getRoleInTenant($tenant->id)], message: 'Active organization switched successfully')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->setTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (empty($validated['tenant_id']))`
  - Branch: `if (!$user->belongsToTenant($validated['tenant_id']))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/auth/two-factor`

- **Route Name**: `auth.two-factor.status`
- **Action**: `App\Http\Controllers\Api\V1\TwoFactorController@status`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(data: $this->statusOf($user))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/auth/two-factor-challenge`

- **Route Name**: `auth.two-factor-challenge`
- **Action**: `App\Http\Controllers\Api\V1\AuthController@twoFactorChallenge`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:two-factor-challenge`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `remember_device`
  - `device_name`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Auth\TwoFactorChallengeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `challenge_token`: `['required', 'string', 'size:64']`
    - `code`: `['nullable', 'required_without_all:recovery_code,email_code,sms_code,webauthn,push', 'string', 'max:16']`
    - `recovery_code`: `['nullable', 'string', 'max:32']`
    - `email_code`: `['nullable', 'string', 'max:16']`
    - `sms_code`: `['nullable', 'string', 'max:16']`
    - `push`: `['nullable', 'array']`
    - `push.request_id`: `['required_with:push', 'uuid']`
    - `webauthn`: `['nullable', 'array']`
    - `webauthn.ceremony_id`: `['required_with:webauthn', 'string', 'max:64']`
    - `webauthn.credential`: `['required_with:webauthn', 'array']`
    - `remember_device`: `['sometimes', 'boolean']`
    - `device_name`: `['nullable', 'string', 'max:120']`

#### Response Schema (Status: 200, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->twoFactor->findChallenge()`, `$this->responder->cannotOpenAccess()`, `$this->lockout->isLocked()`, `$this->twoFactor->forgetChallenge()`, `$this->verifier->verify()`, `$this->twoFactor->recordFailedAttempt()`, `$this->audit->record()`, `$this->lockout->recordFailure()`, `$this->policies->methodAllowed()`, `$this->twoFactor->remainingRecoveryCodes()`, `$this->trustedDevices->enabled()`, `$this->trustedDevices->issue()`, `$this->responder->respond()`
- **Eventi / Job**: `Failed`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($challenge === null || $user === null)`
  - Branch: `if (($blocked = $this->responder->cannotOpenAccess($request, (bool) ($challenge['token_mode'] ?? false))) !== null)`
  - Branch: `if ($this->lockout->isLocked($user))`
  - Branch: `if (!$result->isPassed())`
  - Branch: `if ($exhausted)`
  - Branch: `if (!$this->policies->methodAllowed($challenge['tenant_id'], $method))`
  - Branch: `if (!$user->is_active || $user->email_verified_at === null)`
  - Branch: `if ($challenge['tenant_id'] !== null && $activeTenant === null)`
  - Branch: `if ($method === TwoFactorAuthentication::METHOD_RECOVERY_CODE)`
  - Branch: `if ($method === TwoFactorAuthentication::METHOD_WEBAUTHN)`
  - Branch: `if ($request->boolean('remember_device') && $this->trustedDevices->enabled())`
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/auth/two-factor/challenge/email`

- **Route Name**: `auth.two-factor.challenge.email`
- **Action**: `App\Http\Controllers\Api\V1\TwoFactorChallengeController@sendEmail`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:two-factor-challenge`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Auth\TwoFactorChallengeTokenRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `challenge_token`: `['required', 'string', 'size:64']`

#### Response Schema (Status: 200, 422)
- **Inline Response**: `successResponse(data: ['expires_in' => $expiresIn, 'resend_available_in' => $this->emailOtp->resendAvailableIn($user)], message: __('two_factor.messages.email_code_sent'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->twoFactor->findChallenge()`, `$this->twoFactor->hasEmail()`, `$this->emailOtp->send()`, `$this->audit->record()`, `$this->emailOtp->resendAvailableIn()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($challenge === null || $user === null)`
  - Branch: `if (!$this->twoFactor->hasEmail($user))`
  - Branch: `catch (OtpThrottledException)`
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/auth/two-factor/challenge/push`

- **Route Name**: `auth.two-factor.challenge.push`
- **Action**: `App\Http\Controllers\Api\V1\TwoFactorPushController@challenge`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:two-factor-challenge`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Auth\TwoFactorChallengeTokenRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `challenge_token`: `['required', 'string', 'size:64']`

#### Response Schema (Status: 200, 422)
- **Inline Response**: `successResponse(data: ['request_id' => $approval->id, 'number' => $approval->match_number, 'expires_in' => max(0, (int) now()->diffInSeconds($approval->expires_at, false))], message: __('two_factor.messages.push_requested'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->twoFactor->findChallenge()`, `$this->approvals->isEnabled()`, `$this->approvals->request()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($challenge === null || $user === null)`
  - Branch: `if (!$this->approvals->isEnabled($user))`
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/auth/two-factor/challenge/push/status`

- **Route Name**: `auth.two-factor.challenge.push.status`
- **Action**: `App\Http\Controllers\Api\V1\TwoFactorPushController@status`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:90,1`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Auth\PushApprovalStatusRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `challenge_token`: `['required', 'string', 'size:64']`
    - `request_id`: `['required', 'uuid']`

#### Response Schema (Status: 200, 422)
- **Inline Response**: `successResponse(data: ['status' => $this->approvals->state($approval)], message: __('two_factor.messages.push_status'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->twoFactor->findChallenge()`, `$this->approvals->find()`, `$this->approvals->state()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($challenge === null || $approval === null)`
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/auth/two-factor/challenge/sms`

- **Route Name**: `auth.two-factor.challenge.sms`
- **Action**: `App\Http\Controllers\Api\V1\TwoFactorChallengeController@sendSms`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:two-factor-challenge`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Auth\TwoFactorChallengeTokenRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `challenge_token`: `['required', 'string', 'size:64']`

#### Response Schema (Status: 200, 422)
- **Inline Response**: `successResponse(data: ['expires_in' => $expiresIn, 'resend_available_in' => $this->emailOtp->resendAvailableIn($user, SecondFactorCodes::CHANNEL_SMS)], message: __('two_factor.messages.sms_code_sent'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->twoFactor->findChallenge()`, `$this->twoFactor->hasSms()`, `$this->emailOtp->send()`, `$this->audit->record()`, `$this->emailOtp->resendAvailableIn()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($challenge === null || $user === null)`
  - Branch: `if (!$this->twoFactor->hasSms($user))`
  - Branch: `catch (OtpThrottledException)`
  - Branch: `catch (SmsDeliveryException)`
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/auth/two-factor/challenge/webauthn/options`

- **Route Name**: `auth.two-factor.challenge.webauthn.options`
- **Action**: `App\Http\Controllers\Api\V1\TwoFactorChallengeController@webauthnOptions`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:two-factor-challenge`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Auth\TwoFactorChallengeTokenRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `challenge_token`: `['required', 'string', 'size:64']`

#### Response Schema (Status: 200, 422)
- **Inline Response**: `successResponse(data: $begun, message: __('two_factor.messages.webauthn_options'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->twoFactor->findChallenge()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($challenge === null || $user === null)`
  - Branch: `catch (PasskeyException)`
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/auth/two-factor/confirm`

- **Route Name**: `auth.two-factor.confirm`
- **Action**: `App\Http\Controllers\Api\V1\TwoFactorController@confirm`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:6,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Auth\ConfirmTwoFactorRequest`
  - `authorize()`: `return $this->user() instanceof User;`
  - **Regole**:
    - `code`: `['required', 'string', 'max:16']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(data: ['recovery_codes' => $recoveryCodes], message: __('two_factor.messages.enabled'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->twoFactor->hasTotp()`, `$this->twoFactor->confirmSetup()`, `$this->audit->record()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($user->two_factor_secret === null || $this->twoFactor->hasTotp($user))`
  - Branch: `if ($recoveryCodes === null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/auth/two-factor/disable`

- **Route Name**: `auth.two-factor.disable`
- **Action**: `App\Http\Controllers\Api\V1\TwoFactorController@disable`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:6,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Auth\DisableTwoFactorRequest`
  - **Regole**:
    - `code`: `['nullable', 'required_without_all:recovery_code,email_code,sms_code', 'string', 'max:16']`
    - `recovery_code`: `['nullable', 'string', 'max:32']`
    - `email_code`: `['nullable', 'string', 'max:16']`
    - `sms_code`: `['nullable', 'string', 'max:16']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(data: $this->statusOf($user), message: __('two_factor.messages.disabled'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->twoFactor->hasTotp()`, `$this->twoFactor->otherFactorsExist()`, `$this->twoFactor->verifyCode()`, `$this->twoFactor->disable()`, `$this->audit->record()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!$this->twoFactor->hasTotp($user))`
  - Branch: `if (!$this->twoFactor->otherFactorsExist($user, TwoFactorAuthentication::METHOD_TOTP) && ($blocked = $this->mandatoryMfaResponse($user)) !== null)`
  - Branch: `if ($this->twoFactor->verifyCode($user, $request->validated('code'), $request->validated('recovery_code'), $request->validated('email_code')) === null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/auth/two-factor/email`

- **Route Name**: `auth.two-factor.email.destroy`
- **Action**: `App\Http\Controllers\Api\V1\TwoFactorEmailController@destroy`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:6,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Auth\ConfirmedPasswordRequest`
  - `authorize()`: `return $this->user() instanceof User;`
  - **Regole**:
    - `current_password`: `['required', 'string', function (string $attribute, mixed $value, Closure $fail): void {
    $user = $this->user();
    if (!$user instanceof User || !is_string($value) || !Hash::check($value, (string) $user->password)) {
        $fail(__('two_factor.errors.password_invalid'));
    }
}]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(data: ['methods' => $this->twoFactor->availableMethods($user)], message: __('two_factor.messages.email_disabled'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->twoFactor->hasEmail()`, `$this->twoFactor->otherFactorsExist()`, `$this->twoFactor->mustKeepTwoFactor()`, `$this->twoFactor->disableEmail()`, `$this->audit->record()`, `$this->twoFactor->availableMethods()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!$this->twoFactor->hasEmail($user))`
  - Branch: `if ($lastFactor && $this->twoFactor->mustKeepTwoFactor($user))`
  - Branch: `if ($lastFactor)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/auth/two-factor/email/confirm`

- **Route Name**: `auth.two-factor.email.confirm`
- **Action**: `App\Http\Controllers\Api\V1\TwoFactorEmailController@confirm`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:6,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Auth\ConfirmEmailTwoFactorRequest`
  - `authorize()`: `return $this->user() instanceof User;`
  - **Regole**:
    - `code`: `['required', 'string', 'digits:6']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(data: ['recovery_codes' => $recoveryCodes, 'methods' => $this->twoFactor->availableMethods($user)], message: __('two_factor.messages.email_enabled'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->twoFactor->hasEmail()`, `$this->twoFactor->isEnabled()`, `$this->twoFactor->confirmEmail()`, `$this->audit->record()`, `$this->twoFactor->availableMethods()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($this->twoFactor->hasEmail($user))`
  - Branch: `if ($recoveryCodes === null)`
  - Branch: `if ($firstFactor)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/auth/two-factor/email/enable`

- **Route Name**: `auth.two-factor.email.enable`
- **Action**: `App\Http\Controllers\Api\V1\TwoFactorEmailController@enable`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:6,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Auth\ConfirmedPasswordRequest`
  - `authorize()`: `return $this->user() instanceof User;`
  - **Regole**:
    - `current_password`: `['required', 'string', function (string $attribute, mixed $value, Closure $fail): void {
    $user = $this->user();
    if (!$user instanceof User || !is_string($value) || !Hash::check($value, (string) $user->password)) {
        $fail(__('two_factor.errors.password_invalid'));
    }
}]`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->twoFactor->hasEmail()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($this->twoFactor->hasEmail($user))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/auth/two-factor/email/send`

- **Route Name**: `auth.two-factor.email.send`
- **Action**: `App\Http\Controllers\Api\V1\TwoFactorEmailController@send`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:6,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->twoFactor->hasEmail()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!$this->twoFactor->hasEmail($user))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/auth/two-factor/enable`

- **Route Name**: `auth.two-factor.enable`
- **Action**: `App\Http\Controllers\Api\V1\TwoFactorController@enable`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:6,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Auth\ConfirmedPasswordRequest`
  - `authorize()`: `return $this->user() instanceof User;`
  - **Regole**:
    - `current_password`: `['required', 'string', function (string $attribute, mixed $value, Closure $fail): void {
    $user = $this->user();
    if (!$user instanceof User || !is_string($value) || !Hash::check($value, (string) $user->password)) {
        $fail(__('two_factor.errors.password_invalid'));
    }
}]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(data: $setup, message: __('two_factor.messages.setup_started'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->twoFactor->hasTotp()`, `$this->twoFactor->beginSetup()`, `$this->audit->record()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($this->twoFactor->hasTotp($user))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/auth/two-factor/push`

- **Route Name**: `auth.two-factor.push.destroy`
- **Action**: `App\Http\Controllers\Api\V1\TwoFactorPushController@disable`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:6,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(data: ['push_enabled' => false], message: __('two_factor.messages.push_disabled'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->approvals->disable()`, `$this->audit->record()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/auth/two-factor/push/enable`

- **Route Name**: `auth.two-factor.push.enable`
- **Action**: `App\Http\Controllers\Api\V1\TwoFactorPushController@enable`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:6,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Auth\EnablePushApprovalRequest`
  - `authorize()`: `return $this->user() !== null;`
  - **Regole**:
    - `device_id`: `['required', 'string', 'max:191']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(data: ['push_enabled' => true], message: __('two_factor.messages.push_enabled'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->approvals->enable()`, `$this->twoFactor->ensureRecoveryCodes()`, `$this->audit->record()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!$this->approvals->enable($user, (string) $request->validated('device_id')))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/auth/two-factor/push/pending`

- **Route Name**: `auth.two-factor.push.pending`
- **Action**: `App\Http\Controllers\Api\V1\TwoFactorPushController@pending`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(data: $items, message: __('two_factor.messages.push_pending'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->approvals->pending()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/auth/two-factor/push/{id}/decision`

- **Route Name**: `auth.two-factor.push.decision`
- **Action**: `App\Http\Controllers\Api\V1\TwoFactorPushController@decide`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:20,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Auth\DecidePushApprovalRequest`
  - `authorize()`: `return $this->user() !== null;`
  - **Regole**:
    - `approve`: `['required', 'boolean']`
    - `number`: `['nullable', 'required_if:approve,true', 'integer', 'between:10,99']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse(data: ['outcome' => $outcome], message: __('two_factor.messages.push_answered'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->approvals->decide()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($outcome === 'unknown')`
  - Branch: `if ($outcome === 'wrong_number')`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/auth/two-factor/recovery-codes`

- **Route Name**: `auth.two-factor.recovery-codes`
- **Action**: `App\Http\Controllers\Api\V1\TwoFactorController@regenerateRecoveryCodes`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:6,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Auth\ConfirmedPasswordRequest`
  - `authorize()`: `return $this->user() instanceof User;`
  - **Regole**:
    - `current_password`: `['required', 'string', function (string $attribute, mixed $value, Closure $fail): void {
    $user = $this->user();
    if (!$user instanceof User || !is_string($value) || !Hash::check($value, (string) $user->password)) {
        $fail(__('two_factor.errors.password_invalid'));
    }
}]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(data: ['recovery_codes' => $recoveryCodes], message: __('two_factor.messages.recovery_codes_regenerated'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->twoFactor->isEnabled()`, `$this->twoFactor->regenerateRecoveryCodes()`, `$this->audit->record()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!$this->twoFactor->isEnabled($user))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/auth/two-factor/sms`

- **Route Name**: `auth.two-factor.sms.destroy`
- **Action**: `App\Http\Controllers\Api\V1\TwoFactorSmsController@destroy`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:6,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Auth\ConfirmedPasswordRequest`
  - `authorize()`: `return $this->user() instanceof User;`
  - **Regole**:
    - `current_password`: `['required', 'string', function (string $attribute, mixed $value, Closure $fail): void {
    $user = $this->user();
    if (!$user instanceof User || !is_string($value) || !Hash::check($value, (string) $user->password)) {
        $fail(__('two_factor.errors.password_invalid'));
    }
}]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(data: ['methods' => $this->twoFactor->availableMethods($user)], message: __('two_factor.messages.sms_disabled'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->twoFactor->hasSms()`, `$this->twoFactor->otherFactorsExist()`, `$this->twoFactor->mustKeepTwoFactor()`, `$this->twoFactor->disableSms()`, `$this->audit->record()`, `$this->twoFactor->availableMethods()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!$this->twoFactor->hasSms($user))`
  - Branch: `if ($lastFactor && $this->twoFactor->mustKeepTwoFactor($user))`
  - Branch: `if ($lastFactor)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/auth/two-factor/sms/confirm`

- **Route Name**: `auth.two-factor.sms.confirm`
- **Action**: `App\Http\Controllers\Api\V1\TwoFactorSmsController@confirm`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:6,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Auth\ConfirmEmailTwoFactorRequest`
  - `authorize()`: `return $this->user() instanceof User;`
  - **Regole**:
    - `code`: `['required', 'string', 'digits:6']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(data: ['recovery_codes' => $recoveryCodes, 'methods' => $this->twoFactor->availableMethods($user)], message: __('two_factor.messages.sms_enabled'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->twoFactor->hasSms()`, `$this->twoFactor->isEnabled()`, `$this->twoFactor->confirmSms()`, `$this->audit->record()`, `$this->twoFactor->availableMethods()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($this->twoFactor->hasSms($user))`
  - Branch: `if ($recoveryCodes === null)`
  - Branch: `if ($firstFactor)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/auth/two-factor/sms/enable`

- **Route Name**: `auth.two-factor.sms.enable`
- **Action**: `App\Http\Controllers\Api\V1\TwoFactorSmsController@enable`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:6,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Auth\EnableSmsTwoFactorRequest`
  - `prepareForValidation()`: `if (is_string($this->input('phone'))) {
    $this->merge(['phone' => PhoneNumber::normalize($this->input('phone'))]);
}`
  - **Regole**:
    - `phone`: `['required', 'string', 'max:20', function (string $attribute, mixed $value, Closure $fail): void {
    if (!is_string($value) || !PhoneNumber::isValid($value)) {
        $fail(__('two_factor.errors.phone_invalid'));
    }
}]`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->twoFactor->hasSms()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($this->twoFactor->hasSms($user))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/auth/two-factor/sms/send`

- **Route Name**: `auth.two-factor.sms.send`
- **Action**: `App\Http\Controllers\Api\V1\TwoFactorSmsController@send`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:6,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->twoFactor->hasSms()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!$this->twoFactor->hasSms($user))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/auth/two-factor/trusted-devices`

- **Route Name**: `auth.two-factor.trusted-devices.index`
- **Action**: `App\Http\Controllers\Api\V1\TrustedDeviceController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `App\Http\Resources\Auth\TrustedDeviceResource`
  - `id`: `$this->id`
  - `label`: `$this->label`
  - `ip_address`: `$this->ip_address`
  - `last_used_at`: `$this->last_used_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `expires_at`: `$this->expires_at->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->trustedDevices->list()`, `$this->trustedDevices->days()`, `$this->trustedDevices->enabled()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/auth/two-factor/trusted-devices`

- **Route Name**: `auth.two-factor.trusted-devices.destroy-all`
- **Action**: `App\Http\Controllers\Api\V1\TrustedDeviceController@destroyAll`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(data: ['revoked' => $revoked], message: __('two_factor.messages.trusted_devices_revoked'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->trustedDevices->revokeAll()`, `$this->audit->record()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/auth/two-factor/trusted-devices/{id}`

- **Route Name**: `auth.two-factor.trusted-devices.destroy`
- **Action**: `App\Http\Controllers\Api\V1\TrustedDeviceController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(message: __('two_factor.messages.trusted_device_revoked'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->trustedDevices->revoke()`, `$this->audit->record()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!$this->trustedDevices->revoke($user, $id))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/auth/validate-reset-token`

- **Route Name**: `auth.validate-reset-token`
- **Action**: `App\Http\Controllers\Api\V1\PasswordResetController@validateToken`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:password-reset-attempt`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `token`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200)
- **Inline Response**: `successResponse(message: __('password_reset.messages.token_valid'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($result instanceof AuthProblem)`
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/auth/verify-email`

- **Route Name**: `auth.verify-email`
- **Action**: `App\Http\Controllers\Api\V1\RegistrationController@verify`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:email-verification`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `token`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200)
- **Inline Response**: `successResponse(message: __('registration.messages.verified')), AuthProblem::VerificationTokenExpired => $this->problemDetailsResponse(title: __('registration.errors.token_expired_title'), detail: __('registration.errors.token_expired_detail'), status: Response::HTTP_GONE, type: $problem->value), default => $this->problemDetailsResponse(title: __('registration.errors.token_invalid_title'), detail: __('registration.errors.token_invalid_detail'), status: Response::HTTP_BAD_REQUEST, type: $problem->value)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `match ($problem) => null`
  - Branch: `match ($problem) => AuthProblem::VerificationTokenExpired`
  - Branch: `match ($problem) => default`
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/profile/sessions`

- **Route Name**: `api.v1.iam.profile.sessions.index`
- **Action**: `App\Http\Controllers\Api\V1\SessionController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(data: $this->sessions->list($user, $this->currentTokenId($user), $this->currentSessionId($request)))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->sessions->list()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/profile/sessions/{id}`

- **Route Name**: `api.v1.iam.profile.sessions.destroy`
- **Action**: `App\Http\Controllers\Api\V1\SessionController@destroyAny`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(message: __('sessions.messages.revoked'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->sessions->revoke()`, `$this->audit->record()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($this->sessions->revoke($user, $kind, $id))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/security/pii/unmask`

- **Route Name**: `security.pii.unmask`
- **Action**: `App\Http\Controllers\Api\V1\SecurityCenterController@unmask`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:30,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:audit_trail`, `App\Http\Middleware\EnsureAuditPermission:privacy.pii.unmask`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `entity_type`
  - `entity_id`
  - `field`
  - `justification`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Security\UnmaskPiiRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `entity_type`: `['required', 'string', Rule::in(array_keys((array) config('field_encryption.models', [])))]`
    - `entity_id`: `['required', 'string', 'max:64']`
    - `field`: `['required', 'string', 'max:64']`
    - `justification`: `['required', 'string', 'min:10', 'max:500']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse(['value' => $value])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (ModelNotFoundException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/security/posture`

- **Route Name**: `security.posture`
- **Action**: `App\Http\Controllers\Api\V1\SecurityCenterController@posture`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:20,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:audit_trail`, `App\Http\Middleware\EnsureAuditPermission:audit.view`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($posture->forTenant($this->tenantId($request)))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/settings/security/audit`

- **Route Name**: `settings.security.audit`
- **Action**: `App\Http\Controllers\Api\V1\SecurityAuditController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Auth\ListSecurityAuditRequest`
  - `authorize()`: `return $this->user() instanceof User;`
  - **Regole**:
    - `from`: `['sometimes', 'nullable', 'date']`
    - `to`: `['sometimes', 'nullable', 'date', 'after_or_equal:from']`
    - `subject_user_id`: `['sometimes', 'nullable', 'uuid']`
    - `event_type`: `['sometimes', 'nullable', 'string', 'max:2000']`
    - `status`: `['sometimes', 'nullable', Rule::in(['success', 'failure'])]`
    - `auth_method`: `['sometimes', 'nullable', Rule::in(['password', 'sso', 'sso_saml', 'sso_oidc', 'passkey'])]`
    - `per_page`: `['sometimes', 'integer', 'min:5', 'max:100']`
    - `page`: `['sometimes', 'integer', 'min:1']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `App\Http\Resources\Auth\SecurityAuditEventResource`
  - `id`: `$entry->id`
  - `occurred_at`: `Carbon::parse($entry->event_timestamp)->toIso8601String()`
  - `tenant_id`: `$entry->tenant_id`
  - `user_id`: `$userId`
  - `actor_user_id`: `$entry->actor_user_id`
  - `user`: `$user === null ? null : ['id' => $user->id, 'name' => $user->name, 'email' => $user->email]`
  - `event_type`: `$action`
  - `category`: `SecurityAuditCatalog::category($action)`
  - `translation_key`: `SecurityAuditCatalog::translationKey($action)`
  - `status`: `$this->string($details['status'] ?? null) ?? RegistrationAudit::statusOf($action)`
  - `ip_address`: `$entry->ip_address`
  - `user_agent`: `$entry->user_agent`
  - `auth_method`: `$this->string($details['auth_method'] ?? $details['authMethod'] ?? null) ?? RegistrationAudit::authMethodOf($action, $details)`
  - `mfa_method`: `$this->string($details['mfa_method'] ?? $details['mfaMethod'] ?? null)`
  - `reason`: `$this->string($details['reason'] ?? null)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->reader->paginate()`, `$this->reader->usersOf()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/settings/security/audit/event-types`

- **Route Name**: `settings.security.audit.event-types`
- **Action**: `App\Http\Controllers\Api\V1\SecurityAuditController@eventTypes`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(data: SecurityAuditCatalog::eventTypes())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/settings/security/mfa-report`

- **Route Name**: `settings.security.mfa-report`
- **Action**: `App\Http\Controllers\Api\V1\SecurityPostureController@mfaReport`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `page` (default: `1`)
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Auth\MfaComplianceReportRequest`
  - `authorize()`: `return $this->user() instanceof User;`
  - **Regole**:
    - `status`: `['sometimes', 'nullable', 'string', Rule::in(GetUsersWithoutMfaEnrolledReportQuery::STATUSES)]`
    - `role`: `['sometimes', 'nullable', 'string', 'max:64']`
    - `search`: `['sometimes', 'nullable', 'string', 'max:120']`
    - `page`: `['sometimes', 'integer', 'min:1']`
    - `per_page`: `['sometimes', 'integer', 'min:5', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `App\Http\Resources\MfaComplianceRowResource`
  - `__raw__`: `$this->resource`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->report->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/settings/security/policy`

- **Route Name**: `settings.security.policy`
- **Action**: `App\Http\Controllers\Api\V1\SecurityPolicyController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `App\Http\Resources\SecurityPolicyResource`
  - `__raw__`: `$this->resource`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->policies->describe()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/settings/security/policy`

- **Route Name**: `settings.security.policy.update`
- **Action**: `App\Http\Controllers\Api\V1\SecurityPolicyController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Auth\UpdateSecurityPolicyRequest`
  - `authorize()`: `return $this->user() instanceof User;`
  - `prepareForValidation()`: `$countries = $this->input('conditional_access.allowed_countries');
if (is_array($countries)) {
    $this->merge(['conditional_access' => [...(array) $this->input('conditional_access'), 'allowed_countries' => array_map(static fn(mixed $code): mixed => is_string($code) ? strtoupper(trim($code)) : $code, $countries)]]);
}`
  - **Regole**:
    - `password`: `['sometimes', 'array']`
    - `password.min_length`: `['sometimes', 'integer', 'min:8', 'max:128']`
    - `password.require_mixed_case`: `['sometimes', 'boolean']`
    - `password.require_numbers`: `['sometimes', 'boolean']`
    - `password.require_symbols`: `['sometimes', 'boolean']`
    - `password.history_count`: `['sometimes', 'integer', 'min:0', 'max:24']`
    - `password.max_age_days`: `['sometimes', 'nullable', 'integer', 'min:1', 'max:730']`
    - `password.check_breached`: `['sometimes', 'boolean']`
    - `lockout`: `['sometimes', 'array']`
    - `lockout.max_attempts`: `['sometimes', 'integer', Rule::in([0, ...range(3, 20)])]`
    - `lockout.minutes`: `['sometimes', 'integer', 'min:1', 'max:1440']`
    - `lockout.backoff`: `['sometimes', 'boolean']`
    - `lockout.max_minutes`: `['sometimes', 'integer', 'min:1', 'max:10080']`
    - `session`: `['sometimes', 'array']`
    - `session.idle_timeout_minutes`: `['sometimes', 'nullable', 'integer', 'min:5', 'max:1440']`
    - `session.max_concurrent_sessions`: `['sometimes', 'nullable', 'integer', 'min:1', 'max:50']`
    - `two_factor`: `['sometimes', 'array']`
    - `two_factor.require_for`: `['sometimes', 'string', Rule::in(['none', 'all', 'roles'])]`
    - `two_factor.roles`: `['sometimes', 'array', 'max:30']`
    - `two_factor.roles.*`: `['string', Rule::in(['owner', ...ProvisionableRoles::all()])]`
    - `two_factor.allowed_methods`: `['sometimes', 'array', 'max:10']`
    - `two_factor.allowed_methods.*`: `['string', 'distinct', Rule::in(MfaMethods::ALL)]`
    - `two_factor.grace_period_hours`: `['sometimes', 'integer', 'min:0', 'max:720']`
    - `session.absolute_timeout_hours`: `['sometimes', 'nullable', 'integer', 'min:1', 'max:720']`
    - `conditional_access`: `['sometimes', 'array']`
    - `conditional_access.allowed_countries`: `['sometimes', 'array', 'max:250']`
    - `conditional_access.allowed_countries.*`: `['string', 'distinct', Rule::in(CountryCodes::ALL)]`
    - `conditional_access.allowed_ips`: `['sometimes', 'array', 'max:100']`
    - `conditional_access.allowed_ips.*`: `['string', 'distinct', static function (string $attribute, mixed $value, \Closure $fail): void {
    if (!is_string($value) || !Cidr::isValid($value)) {
        $fail(__('advanced_auth.errors.invalid_cidr', ['value' => is_scalar($value) ? (string) $value : '']));
    }
}]`
    - `sso_only`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `App\Http\Resources\SecurityPolicyResource`
  - `__raw__`: `$this->resource`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->policies->forTenant()`, `$this->policies->twoFactorMode()`, `$this->twoFactor->isEnabled()`, `$this->policies->save()`, `$this->twoFactor->setRequiredBy()`, `$this->audit->record()`, `$this->policies->describe()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (Arr::has($input, $field))`
  - Branch: `if ($mode === 'none')`
  - Branch: `if ($requiresOwnTwoFactor && !$this->twoFactor->isEnabled($admin))`
  - Branch: `if (($attributes['sso_only'] ?? false) === true && !$this->ssoReadyFor($admin, $tenantId))`
  - Branch: `if (!$admin->is_platform_admin && $this->locksAdminOut($request, $tenant, $attributes))`
  - Branch: `if ($mode !== null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/settings/security/posture`

- **Route Name**: `settings.security.posture`
- **Action**: `App\Http\Controllers\Api\V1\SecurityPostureController@posture`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `App\Http\Resources\SecurityPostureResource`
  - `__raw__`: `$this->resource`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->scores->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/settings/security/saml`

- **Route Name**: `settings.security.saml`
- **Action**: `App\Http\Controllers\Api\V1\SamlProviderController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `App\Http\Resources\SamlProviderResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `idp_entity_id`: `$this->idp_entity_id`
  - `idp_sso_url`: `$this->idp_sso_url`
  - `idp_slo_url`: `$this->idp_slo_url`
  - `idp_certificates_count`: `count($this->idp_certificates)`
  - `idp_metadata_url`: `$this->idp_metadata_url`
  - `metadata_refreshed_at`: `$this->metadata_refreshed_at?->toIso8601String()`
  - `email_attribute`: `$this->email_attribute`
  - `name_attribute`: `$this->name_attribute`
  - `role_attribute`: `$this->role_attribute`
  - `role_mapping`: `$this->role_mapping`
  - `default_role`: `$this->default_role`
  - `sync_role_on_login`: `$this->sync_role_on_login`
  - `jit_provisioning`: `$this->jit_provisioning`
  - `allowed_email_domains`: `$this->allowed_email_domains`
  - `has_sp_signing_key`: `$this->sp_private_key !== null && $this->sp_private_key !== ''`
  - `enabled`: `$this->enabled`
  - `ready`: `$this->isReady()`
  - `sp`: `['entity_id' => SamlSettings::entityId($tenantId), 'acs_url' => SamlSettings::acsUrl($tenantId), 'slo_url' => SamlSettings::sloUrl($tenantId), 'metadata_url' => SamlSettings::entityId($tenantId)]`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/settings/security/saml`

- **Route Name**: `settings.security.saml.update`
- **Action**: `App\Http\Controllers\Api\V1\SamlProviderController@upsert`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Auth\UpsertSamlProviderRequest`
  - `authorize()`: `return $this->user() instanceof User;`
  - **Regole**:
    - `name`: `['required', 'string', 'max:120']`
    - `idp_metadata_url`: `['nullable', 'string', 'url', 'max:2000']`
    - `idp_metadata_xml`: `['nullable', 'string', 'max:1048576']`
    - `idp_entity_id`: `['nullable', 'string', 'max:500']`
    - `idp_sso_url`: `['nullable', 'string', 'url', 'max:2000']`
    - `idp_slo_url`: `['nullable', 'string', 'url', 'max:2000']`
    - `idp_certificates`: `['nullable', 'array', 'max:5']`
    - `idp_certificates.*`: `['string', 'max:10000']`
    - `email_attribute`: `['nullable', 'string', 'max:255']`
    - `name_attribute`: `['nullable', 'string', 'max:255']`
    - `role_attribute`: `['nullable', 'string', 'max:255']`
    - `role_mapping`: `['nullable', 'array', 'max:100']`
    - `role_mapping.*`: `['string', $roles]`
    - `default_role`: `['nullable', 'string', $roles]`
    - `sync_role_on_login`: `['sometimes', 'boolean']`
    - `jit_provisioning`: `['sometimes', 'boolean']`
    - `allowed_email_domains`: `['required', 'array', 'min:1', 'max:50']`
    - `allowed_email_domains.*`: `['string', 'max:253', 'regex:/^(?!-)[A-Za-z0-9-]+(\.[A-Za-z0-9-]+)+$/']`
    - `sp_private_key`: `['sometimes', 'nullable', 'string', 'max:10000']`
    - `sp_certificate`: `['sometimes', 'nullable', 'string', 'max:10000']`
    - `enabled`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `App\Http\Resources\SamlProviderResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `idp_entity_id`: `$this->idp_entity_id`
  - `idp_sso_url`: `$this->idp_sso_url`
  - `idp_slo_url`: `$this->idp_slo_url`
  - `idp_certificates_count`: `count($this->idp_certificates)`
  - `idp_metadata_url`: `$this->idp_metadata_url`
  - `metadata_refreshed_at`: `$this->metadata_refreshed_at?->toIso8601String()`
  - `email_attribute`: `$this->email_attribute`
  - `name_attribute`: `$this->name_attribute`
  - `role_attribute`: `$this->role_attribute`
  - `role_mapping`: `$this->role_mapping`
  - `default_role`: `$this->default_role`
  - `sync_role_on_login`: `$this->sync_role_on_login`
  - `jit_provisioning`: `$this->jit_provisioning`
  - `allowed_email_domains`: `$this->allowed_email_domains`
  - `has_sp_signing_key`: `$this->sp_private_key !== null && $this->sp_private_key !== ''`
  - `enabled`: `$this->enabled`
  - `ready`: `$this->isReady()`
  - `sp`: `['entity_id' => SamlSettings::entityId($tenantId), 'acs_url' => SamlSettings::acsUrl($tenantId), 'slo_url' => SamlSettings::sloUrl($tenantId), 'metadata_url' => SamlSettings::entityId($tenantId)]`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->policies->forTenant()`, `$this->audit->record()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($attributes['enabled'] === false && $this->policies->forTenant($tenantId)->ssoOnly)`
  - Branch: `if (array_key_exists('sp_private_key', $input) || array_key_exists('sp_certificate', $input))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/settings/security/saml`

- **Route Name**: `settings.security.saml.destroy`
- **Action**: `App\Http\Controllers\Api\V1\SamlProviderController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(message: __('enterprise_auth.messages.sso_removed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->policies->forTenant()`, `$this->audit->record()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($provider === null)`
  - Branch: `if ($this->policies->forTenant($tenantId)->ssoOnly)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/settings/security/saml/metadata`

- **Route Name**: `settings.security.saml.metadata`
- **Action**: `App\Http\Controllers\Api\V1\SamlProviderController@refreshMetadata`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:10,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `App\Http\Resources\SamlProviderResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `idp_entity_id`: `$this->idp_entity_id`
  - `idp_sso_url`: `$this->idp_sso_url`
  - `idp_slo_url`: `$this->idp_slo_url`
  - `idp_certificates_count`: `count($this->idp_certificates)`
  - `idp_metadata_url`: `$this->idp_metadata_url`
  - `metadata_refreshed_at`: `$this->metadata_refreshed_at?->toIso8601String()`
  - `email_attribute`: `$this->email_attribute`
  - `name_attribute`: `$this->name_attribute`
  - `role_attribute`: `$this->role_attribute`
  - `role_mapping`: `$this->role_mapping`
  - `default_role`: `$this->default_role`
  - `sync_role_on_login`: `$this->sync_role_on_login`
  - `jit_provisioning`: `$this->jit_provisioning`
  - `allowed_email_domains`: `$this->allowed_email_domains`
  - `has_sp_signing_key`: `$this->sp_private_key !== null && $this->sp_private_key !== ''`
  - `enabled`: `$this->enabled`
  - `ready`: `$this->isReady()`
  - `sp`: `['entity_id' => SamlSettings::entityId($tenantId), 'acs_url' => SamlSettings::acsUrl($tenantId), 'slo_url' => SamlSettings::sloUrl($tenantId), 'metadata_url' => SamlSettings::entityId($tenantId)]`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->importer->fromUrl()`, `$this->audit->record()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($provider === null)`
  - Branch: `if (blank($provider->idp_metadata_url))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/settings/security/scim`

- **Route Name**: `settings.security.scim`
- **Action**: `App\Http\Controllers\Api\V1\ScimTokenController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(data: $this->present($this->tokens->current($tenantId)) + ['sync' => $this->provisioningLog->summary($tenantId)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tokens->current()`, `$this->provisioningLog->summary()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/settings/security/scim/group-mappings`

- **Route Name**: `settings.security.scim.group-mappings`
- **Action**: `App\Http\Controllers\Api\V1\ScimGroupSettingsController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `App\Http\Resources\Auth\ScimGroupMappingResource`
  - `id`: `$this->id`
  - `group_name`: `$this->group_name`
  - `role`: `$this->role`
  - `member_count`: `$this->memberCounts[mb_strtolower($this->group_name)] ?? null`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->mappings->memberCounts()`, `$this->mappings->all()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/settings/security/scim/group-mappings`

- **Route Name**: `settings.security.scim.group-mappings.upsert`
- **Action**: `App\Http\Controllers\Api\V1\ScimGroupSettingsController@upsert`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:30,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Auth\UpsertScimGroupMappingRequest`
  - `authorize()`: `return $this->user() instanceof User;`
  - **Regole**:
    - `group_name`: `['required', 'string', 'min:1', 'max:255']`
    - `role`: `['required', 'string', Rule::in(ProvisionableRoles::all())]`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `App\Http\Resources\Auth\ScimGroupMappingResource`
  - `id`: `$this->id`
  - `group_name`: `$this->group_name`
  - `role`: `$this->role`
  - `member_count`: `$this->memberCounts[mb_strtolower($this->group_name)] ?? null`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->mappings->upsert()`, `$this->mappings->memberCounts()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/settings/security/scim/group-mappings/{id}`

- **Route Name**: `settings.security.scim.group-mappings.destroy`
- **Action**: `App\Http\Controllers\Api\V1\ScimGroupSettingsController@destroy`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:30,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(message: __('advanced_auth.messages.scim_mapping_removed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->mappings->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/settings/security/scim/logs`

- **Route Name**: `settings.security.scim.logs`
- **Action**: `App\Http\Controllers\Api\V1\ScimGroupSettingsController@logs`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Auth\ListScimLogsRequest`
  - `authorize()`: `return $this->user() instanceof User;`
  - **Regole**:
    - `resource`: `['sometimes', 'nullable', Rule::in(['user', 'group'])]`
    - `status`: `['sometimes', 'nullable', Rule::in(['success', 'failure'])]`
    - `operation`: `['sometimes', 'nullable', Rule::in(['create', 'replace', 'patch', 'delete'])]`
    - `per_page`: `['sometimes', 'integer', 'min:5', 'max:100']`
    - `page`: `['sometimes', 'integer', 'min:1']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `App\Http\Resources\Auth\ScimProvisioningLogResource`
  - `id`: `$log->id`
  - `resource`: `$log->resource`
  - `operation`: `$log->operation`
  - `status`: `$log->status`
  - `resource_id`: `$log->resource_id`
  - `resource_name`: `$log->resource_name`
  - `error`: `$log->error`
  - `occurred_at`: `$log->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled($filter))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/settings/security/scim/token`

- **Route Name**: `settings.security.scim.rotate`
- **Action**: `App\Http\Controllers\Api\V1\ScimTokenController@rotate`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:6,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `expires_in_days`: `['nullable', 'integer', 'min:1', 'max:730']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `successResponse(data: $this->present($token) + ['token' => $plain], message: __('enterprise_auth.messages.scim_token_rotated'), statusCode: Response::HTTP_CREATED)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tokens->rotate()`, `$this->audit->record()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/settings/security/scim/token`

- **Route Name**: `settings.security.scim.revoke`
- **Action**: `App\Http\Controllers\Api\V1\ScimTokenController@revoke`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(message: __('enterprise_auth.messages.scim_token_revoked'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tokens->revoke()`, `$this->audit->record()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($revoked > 0)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/settings/security/sso`

- **Route Name**: `settings.security.sso`
- **Action**: `App\Http\Controllers\Api\V1\SsoProviderController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `App\Http\Resources\SsoProviderResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `issuer`: `$this->issuer`
  - `authorization_endpoint`: `$this->authorization_endpoint`
  - `token_endpoint`: `$this->token_endpoint`
  - `jwks_uri`: `$this->jwks_uri`
  - `redirect_uri`: `$this->redirect_uri`
  - `client_id`: `$this->client_id`
  - `has_client_secret`: `$this->client_secret !== null && $this->client_secret !== ''`
  - `token_endpoint_auth_method`: `$this->token_endpoint_auth_method`
  - `end_session_endpoint`: `$this->end_session_endpoint`
  - `post_logout_redirect_uri`: `$this->post_logout_redirect_uri`
  - `scopes`: `$this->scopes`
  - `allowed_email_domains`: `$this->allowed_email_domains`
  - `role_claim`: `$this->role_claim`
  - `role_mapping`: `$this->role_mapping`
  - `default_role`: `$this->default_role`
  - `sync_role_on_login`: `$this->sync_role_on_login`
  - `jit_provisioning`: `$this->jit_provisioning`
  - `enabled`: `$this->enabled`
  - `ready`: `$this->isReady()`
  - `discovered_at`: `$this->discovered_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/settings/security/sso`

- **Route Name**: `settings.security.sso.update`
- **Action**: `App\Http\Controllers\Api\V1\SsoProviderController@upsert`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Auth\UpsertSsoProviderRequest`
  - `authorize()`: `return $this->user() instanceof User;`
  - **Regole**:
    - `name`: `['required', 'string', 'max:120']`
    - `issuer`: `['required', 'string', 'url', 'max:500']`
    - `use_discovery`: `['sometimes', 'boolean']`
    - `authorization_endpoint`: `['nullable', 'string', 'url', 'max:2000']`
    - `token_endpoint`: `['nullable', 'string', 'url', 'max:2000']`
    - `jwks_uri`: `['nullable', 'string', 'url', 'max:2000']`
    - `redirect_uri`: `['required', 'string', 'url', 'max:2000']`
    - `client_id`: `['required', 'string', 'max:255']`
    - `client_secret`: `['sometimes', 'nullable', 'string', 'max:2000']`
    - `token_endpoint_auth_method`: `['sometimes', 'nullable', 'string', Rule::in(['client_secret_post', 'client_secret_basic'])]`
    - `end_session_endpoint`: `['sometimes', 'nullable', 'string', 'url', 'max:2000']`
    - `post_logout_redirect_uri`: `['sometimes', 'nullable', 'string', 'url', 'max:2000']`
    - `scopes`: `['sometimes', 'string', 'max:255', 'regex:/(^|\s)openid(\s|$)/']`
    - `allowed_email_domains`: `['required', 'array', 'min:1', 'max:50']`
    - `allowed_email_domains.*`: `['string', 'max:253', 'regex:/^(?!-)[A-Za-z0-9-]+(\.[A-Za-z0-9-]+)+$/']`
    - `role_claim`: `['nullable', 'string', 'max:120']`
    - `role_mapping`: `['nullable', 'array', 'max:100']`
    - `role_mapping.*`: `['string', $roles]`
    - `default_role`: `['nullable', 'string', $roles]`
    - `sync_role_on_login`: `['sometimes', 'boolean']`
    - `jit_provisioning`: `['sometimes', 'boolean']`
    - `enabled`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `App\Http\Resources\SsoProviderResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `issuer`: `$this->issuer`
  - `authorization_endpoint`: `$this->authorization_endpoint`
  - `token_endpoint`: `$this->token_endpoint`
  - `jwks_uri`: `$this->jwks_uri`
  - `redirect_uri`: `$this->redirect_uri`
  - `client_id`: `$this->client_id`
  - `has_client_secret`: `$this->client_secret !== null && $this->client_secret !== ''`
  - `token_endpoint_auth_method`: `$this->token_endpoint_auth_method`
  - `end_session_endpoint`: `$this->end_session_endpoint`
  - `post_logout_redirect_uri`: `$this->post_logout_redirect_uri`
  - `scopes`: `$this->scopes`
  - `allowed_email_domains`: `$this->allowed_email_domains`
  - `role_claim`: `$this->role_claim`
  - `role_mapping`: `$this->role_mapping`
  - `default_role`: `$this->default_role`
  - `sync_role_on_login`: `$this->sync_role_on_login`
  - `jit_provisioning`: `$this->jit_provisioning`
  - `enabled`: `$this->enabled`
  - `ready`: `$this->isReady()`
  - `discovered_at`: `$this->discovered_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->policies->forTenant()`, `$this->audit->record()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (array_key_exists('client_secret', $input))`
  - Branch: `if (array_key_exists('end_session_endpoint', $input))`
  - Branch: `if (array_key_exists('post_logout_redirect_uri', $input))`
  - Branch: `if ($attributes['enabled'] === false && $this->policies->forTenant($tenantId)->ssoOnly)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/settings/security/sso`

- **Route Name**: `settings.security.sso.destroy`
- **Action**: `App\Http\Controllers\Api\V1\SsoProviderController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(message: __('enterprise_auth.messages.sso_removed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->policies->forTenant()`, `$this->audit->record()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($provider === null)`
  - Branch: `if ($this->policies->forTenant($tenantId)->ssoOnly)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/settings/security/sso/discovery`

- **Route Name**: `settings.security.sso.discovery`
- **Action**: `App\Http\Controllers\Api\V1\SsoProviderController@refreshDiscovery`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:10,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `App\Http\Resources\SsoProviderResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `issuer`: `$this->issuer`
  - `authorization_endpoint`: `$this->authorization_endpoint`
  - `token_endpoint`: `$this->token_endpoint`
  - `jwks_uri`: `$this->jwks_uri`
  - `redirect_uri`: `$this->redirect_uri`
  - `client_id`: `$this->client_id`
  - `has_client_secret`: `$this->client_secret !== null && $this->client_secret !== ''`
  - `token_endpoint_auth_method`: `$this->token_endpoint_auth_method`
  - `end_session_endpoint`: `$this->end_session_endpoint`
  - `post_logout_redirect_uri`: `$this->post_logout_redirect_uri`
  - `scopes`: `$this->scopes`
  - `allowed_email_domains`: `$this->allowed_email_domains`
  - `role_claim`: `$this->role_claim`
  - `role_mapping`: `$this->role_mapping`
  - `default_role`: `$this->default_role`
  - `sync_role_on_login`: `$this->sync_role_on_login`
  - `jit_provisioning`: `$this->jit_provisioning`
  - `enabled`: `$this->enabled`
  - `ready`: `$this->isReady()`
  - `discovered_at`: `$this->discovered_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->audit->record()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($provider === null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/settings/security/two-factor`

- **Route Name**: `settings.security.two-factor`
- **Action**: `App\Http\Controllers\Api\V1\TwoFactorController@policy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(data: $this->policyOf($tenant))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/settings/security/two-factor`

- **Route Name**: `settings.security.two-factor.update`
- **Action**: `App\Http\Controllers\Api\V1\TwoFactorController@updatePolicy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `require_two_factor`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Auth\UpdateTwoFactorPolicyRequest`
  - `authorize()`: `return $this->user() instanceof User;`
  - **Regole**:
    - `require_two_factor`: `['required', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(data: $this->policyOf($tenant), message: __('two_factor.messages.policy_updated'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->twoFactor->isEnabled()`, `$this->twoFactor->setRequiredBy()`, `$this->audit->record()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($required && !$this->twoFactor->isEnabled($user))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/settings/users/{userId}/two-factor/reset`

- **Route Name**: `settings.users.two-factor.reset`
- **Action**: `App\Http\Controllers\Api\V1\TwoFactorController@resetMember`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: `userId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(data: ['user_id' => $member->id, 'two_factor_enabled' => false], message: __('two_factor.messages.member_reset'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->twoFactor->reset()`, `$this->sessions->revokeAll()`, `$this->audit->record()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($member === null)`
  - Branch: `if ($member->is($admin) || $member->is_platform_admin || $member->tenants()->count() > 1)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

