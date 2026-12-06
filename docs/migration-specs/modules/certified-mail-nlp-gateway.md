# Modulo: CERTIFIED MAIL NLP GATEWAY

Totale endpoint: **27**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/certified-mail/accounts` | `certified-mail.accounts.index` | `Modules\CertifiedMailNlpGateway\Http\Controllers\AccountController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:certified_mail` |
| `POST` | `/api/v1/certified-mail/accounts` | `certified-mail.accounts.store` | `Modules\CertifiedMailNlpGateway\Http\Controllers\AccountController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:certified_mail` |
| `GET|HEAD` | `/api/v1/certified-mail/accounts/{id}` | `certified-mail.accounts.show` | `Modules\CertifiedMailNlpGateway\Http\Controllers\AccountController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:certified_mail` |
| `PUT` | `/api/v1/certified-mail/accounts/{id}` | `certified-mail.accounts.update` | `Modules\CertifiedMailNlpGateway\Http\Controllers\AccountController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:certified_mail` |
| `DELETE` | `/api/v1/certified-mail/accounts/{id}` | `certified-mail.accounts.destroy` | `Modules\CertifiedMailNlpGateway\Http\Controllers\AccountController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:certified_mail` |
| `POST` | `/api/v1/certified-mail/accounts/{id}/sync` | `certified-mail.accounts.sync` | `Modules\CertifiedMailNlpGateway\Http\Controllers\AccountController@sync` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:certified_mail` |
| `POST` | `/api/v1/certified-mail/accounts/{id}/test-connection` | `certified-mail.accounts.test` | `Modules\CertifiedMailNlpGateway\Http\Controllers\AccountController@test` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:certified_mail` |
| `GET|HEAD` | `/api/v1/certified-mail/dashboard-stats` | `certified-mail.dashboard` | `Modules\CertifiedMailNlpGateway\Http\Controllers\DeadlineController@stats` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:certified_mail` |
| `GET|HEAD` | `/api/v1/certified-mail/deadlines` | `certified-mail.deadlines.index` | `Modules\CertifiedMailNlpGateway\Http\Controllers\DeadlineController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:certified_mail` |
| `POST` | `/api/v1/certified-mail/deadlines/{id}/resolve` | `certified-mail.deadlines.resolve` | `Modules\CertifiedMailNlpGateway\Http\Controllers\DeadlineController@resolve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:certified_mail` |
| `GET|HEAD` | `/api/v1/certified-mail/entity-lookup` | `certified-mail.entity-lookup` | `Modules\CertifiedMailNlpGateway\Http\Controllers\MessageController@entityLookup` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:certified_mail` |
| `GET|HEAD` | `/api/v1/certified-mail/messages` | `certified-mail.messages.index` | `Modules\CertifiedMailNlpGateway\Http\Controllers\MessageController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:certified_mail` |
| `GET|HEAD` | `/api/v1/certified-mail/messages/{id}` | `certified-mail.messages.show` | `Modules\CertifiedMailNlpGateway\Http\Controllers\MessageController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:certified_mail` |
| `POST` | `/api/v1/certified-mail/messages/{id}/acknowledge` | `certified-mail.messages.acknowledge` | `Modules\CertifiedMailNlpGateway\Http\Controllers\MessageController@acknowledge` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:certified_mail` |
| `POST` | `/api/v1/certified-mail/messages/{id}/assign` | `certified-mail.messages.assign` | `Modules\CertifiedMailNlpGateway\Http\Controllers\MessageController@assign` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:certified_mail` |
| `GET|HEAD` | `/api/v1/certified-mail/messages/{id}/attachments/{attachmentId}/download` | `certified-mail.attachments.download` | `Modules\CertifiedMailNlpGateway\Http\Controllers\MessageController@downloadAttachment` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:certified_mail` |
| `GET|HEAD` | `/api/v1/certified-mail/messages/{id}/download/{kind}` | `certified-mail.messages.download` | `Modules\CertifiedMailNlpGateway\Http\Controllers\MessageController@download` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:certified_mail` |
| `POST` | `/api/v1/certified-mail/messages/{id}/link-entity` | `certified-mail.messages.link` | `Modules\CertifiedMailNlpGateway\Http\Controllers\MessageController@linkEntity` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:certified_mail` |
| `POST` | `/api/v1/certified-mail/messages/{id}/preserve` | `certified-mail.messages.preserve` | `Modules\CertifiedMailNlpGateway\Http\Controllers\MessageController@preserve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:certified_mail` |
| `POST` | `/api/v1/certified-mail/messages/{id}/reply` | `certified-mail.messages.reply` | `Modules\CertifiedMailNlpGateway\Http\Controllers\MessageController@reply` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:certified_mail` |
| `POST` | `/api/v1/certified-mail/messages/{id}/triage` | `certified-mail.messages.triage` | `Modules\CertifiedMailNlpGateway\Http\Controllers\MessageController@triage` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:certified_mail` |
| `GET|HEAD` | `/api/v1/certified-mail/presets` | `certified-mail.presets` | `Modules\CertifiedMailNlpGateway\Http\Controllers\AccountController@presets` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:certified_mail` |
| `GET|HEAD` | `/api/v1/certified-mail/reply-templates` | `certified-mail.templates.index` | `Modules\CertifiedMailNlpGateway\Http\Controllers\TemplateController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:certified_mail` |
| `POST` | `/api/v1/certified-mail/reply-templates` | `certified-mail.templates.store` | `Modules\CertifiedMailNlpGateway\Http\Controllers\TemplateController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:certified_mail` |
| `PUT` | `/api/v1/certified-mail/reply-templates/{id}` | `certified-mail.templates.update` | `Modules\CertifiedMailNlpGateway\Http\Controllers\TemplateController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:certified_mail` |
| `DELETE` | `/api/v1/certified-mail/reply-templates/{id}` | `certified-mail.templates.destroy` | `Modules\CertifiedMailNlpGateway\Http\Controllers\TemplateController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:certified_mail` |
| `POST` | `/api/v1/certified-mail/reply-templates/{id}/render` | `certified-mail.templates.render` | `Modules\CertifiedMailNlpGateway\Http\Controllers\TemplateController@render` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:certified_mail` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/certified-mail/accounts`

- **Route Name**: `certified-mail.accounts.index`
- **Action**: `Modules\CertifiedMailNlpGateway\Http\Controllers\AccountController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:certified_mail`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\CertifiedMailNlpGateway\Http\Resources\AccountResource`
  - `id`: `(string) $this->getKey()`
  - `name`: `$this->name`
  - `provider_type`: `$this->provider_type->value`
  - `preset`: `$this->preset`
  - `jurisdiction`: `$this->jurisdiction`
  - `address`: `$this->address`
  - `imap_host`: `$this->imap_host`
  - `imap_port`: `$this->imap_port`
  - `imap_encryption`: `$this->imap_encryption`
  - `smtp_host`: `$this->smtp_host`
  - `smtp_port`: `$this->smtp_port`
  - `smtp_encryption`: `$this->smtp_encryption`
  - `username`: `$this->username`
  - `has_password`: `$this->getRawOriginal('password') !== null`
  - `api_base_url`: `$this->api_base_url`
  - `has_api_key`: `$this->getRawOriginal('api_key') !== null`
  - `organization_certificate_subject`: `$this->organization_certificate_subject`
  - `compliance_flags`: `$this->compliance_flags ?? ['zertes' => false, 'oel_lp' => false, 'schkg' => false, 'lp' => false]`
  - `polling_interval_minutes`: `$this->polling_interval_minutes`
  - `default_assignee_user_id`: `$this->default_assignee_user_id`
  - `default_assignee_role`: `$this->default_assignee_role`
  - `auto_archive`: `$this->auto_archive`
  - `is_active`: `$this->is_active`
  - `connection_status`: `$this->connection_status->value`
  - `last_sync_at`: `$this->last_sync_at?->toIso8601String()`
  - `last_error`: `$this->last_error`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/certified-mail/accounts`

- **Route Name**: `certified-mail.accounts.store`
- **Action**: `Modules\CertifiedMailNlpGateway\Http\Controllers\AccountController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:certified_mail`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CertifiedMailNlpGateway\Http\Requests\SaveAccountRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `[$required, 'string', 'max:120']`
    - `provider_type`: `[$creating ? 'required_without:preset' : 'sometimes', Rule::enum(ProviderType::class)]`
    - `preset`: `['nullable', 'string', Rule::in(array_keys((array) config('certified_mail.presets', [])))]`
    - `address`: `[$required, 'email', 'max:190', Rule::unique('certified_mail_accounts', 'address')->where('tenant_id', $tenantId)->whereNull('deleted_at')->ignore($this->route('id'))]`
    - `imap_host`: `['nullable', 'string', 'max:190', new PublicHost()]`
    - `imap_port`: `['nullable', 'integer', 'between:1,65535']`
    - `imap_encryption`: `['nullable', Rule::in(['ssl', 'tls'])]`
    - `smtp_host`: `['nullable', 'string', 'max:190', new PublicHost()]`
    - `smtp_port`: `['nullable', 'integer', 'between:1,65535']`
    - `smtp_encryption`: `['nullable', Rule::in(['ssl', 'tls'])]`
    - `username`: `['nullable', 'string', 'max:190']`
    - `password`: `['nullable', 'string', 'max:500']`
    - `api_base_url`: `['nullable', 'url:https', 'max:255']`
    - `api_key`: `['nullable', 'string', 'max:2000']`
    - `organization_certificate`: `['nullable', 'string', 'max:20000']`
    - `compliance_flags`: `['nullable', 'array']`
    - `compliance_flags.zertes`: `['boolean']`
    - `compliance_flags.oel_lp`: `['boolean']`
    - `compliance_flags.schkg`: `['boolean']`
    - `compliance_flags.lp`: `['boolean']`
    - `polling_interval_minutes`: `['nullable', 'integer', 'between:5,1440']`
    - `default_assignee_user_id`: `['nullable', 'uuid', Rule::exists('users', 'id')]`
    - `default_assignee_role`: `['nullable', 'string', 'max:40']`
    - `auto_archive`: `['boolean']`
    - `is_active`: `['boolean']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\CertifiedMailNlpGateway\Http\Resources\AccountResource`
  - `id`: `(string) $this->getKey()`
  - `name`: `$this->name`
  - `provider_type`: `$this->provider_type->value`
  - `preset`: `$this->preset`
  - `jurisdiction`: `$this->jurisdiction`
  - `address`: `$this->address`
  - `imap_host`: `$this->imap_host`
  - `imap_port`: `$this->imap_port`
  - `imap_encryption`: `$this->imap_encryption`
  - `smtp_host`: `$this->smtp_host`
  - `smtp_port`: `$this->smtp_port`
  - `smtp_encryption`: `$this->smtp_encryption`
  - `username`: `$this->username`
  - `has_password`: `$this->getRawOriginal('password') !== null`
  - `api_base_url`: `$this->api_base_url`
  - `has_api_key`: `$this->getRawOriginal('api_key') !== null`
  - `organization_certificate_subject`: `$this->organization_certificate_subject`
  - `compliance_flags`: `$this->compliance_flags ?? ['zertes' => false, 'oel_lp' => false, 'schkg' => false, 'lp' => false]`
  - `polling_interval_minutes`: `$this->polling_interval_minutes`
  - `default_assignee_user_id`: `$this->default_assignee_user_id`
  - `default_assignee_role`: `$this->default_assignee_role`
  - `auto_archive`: `$this->auto_archive`
  - `is_active`: `$this->is_active`
  - `connection_status`: `$this->connection_status->value`
  - `last_sync_at`: `$this->last_sync_at?->toIso8601String()`
  - `last_error`: `$this->last_error`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/certified-mail/accounts/{id}`

- **Route Name**: `certified-mail.accounts.show`
- **Action**: `Modules\CertifiedMailNlpGateway\Http\Controllers\AccountController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:certified_mail`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\CertifiedMailNlpGateway\Http\Resources\AccountResource`
  - `id`: `(string) $this->getKey()`
  - `name`: `$this->name`
  - `provider_type`: `$this->provider_type->value`
  - `preset`: `$this->preset`
  - `jurisdiction`: `$this->jurisdiction`
  - `address`: `$this->address`
  - `imap_host`: `$this->imap_host`
  - `imap_port`: `$this->imap_port`
  - `imap_encryption`: `$this->imap_encryption`
  - `smtp_host`: `$this->smtp_host`
  - `smtp_port`: `$this->smtp_port`
  - `smtp_encryption`: `$this->smtp_encryption`
  - `username`: `$this->username`
  - `has_password`: `$this->getRawOriginal('password') !== null`
  - `api_base_url`: `$this->api_base_url`
  - `has_api_key`: `$this->getRawOriginal('api_key') !== null`
  - `organization_certificate_subject`: `$this->organization_certificate_subject`
  - `compliance_flags`: `$this->compliance_flags ?? ['zertes' => false, 'oel_lp' => false, 'schkg' => false, 'lp' => false]`
  - `polling_interval_minutes`: `$this->polling_interval_minutes`
  - `default_assignee_user_id`: `$this->default_assignee_user_id`
  - `default_assignee_role`: `$this->default_assignee_role`
  - `auto_archive`: `$this->auto_archive`
  - `is_active`: `$this->is_active`
  - `connection_status`: `$this->connection_status->value`
  - `last_sync_at`: `$this->last_sync_at?->toIso8601String()`
  - `last_error`: `$this->last_error`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/certified-mail/accounts/{id}`

- **Route Name**: `certified-mail.accounts.update`
- **Action**: `Modules\CertifiedMailNlpGateway\Http\Controllers\AccountController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:certified_mail`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CertifiedMailNlpGateway\Http\Requests\SaveAccountRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `[$required, 'string', 'max:120']`
    - `provider_type`: `[$creating ? 'required_without:preset' : 'sometimes', Rule::enum(ProviderType::class)]`
    - `preset`: `['nullable', 'string', Rule::in(array_keys((array) config('certified_mail.presets', [])))]`
    - `address`: `[$required, 'email', 'max:190', Rule::unique('certified_mail_accounts', 'address')->where('tenant_id', $tenantId)->whereNull('deleted_at')->ignore($this->route('id'))]`
    - `imap_host`: `['nullable', 'string', 'max:190', new PublicHost()]`
    - `imap_port`: `['nullable', 'integer', 'between:1,65535']`
    - `imap_encryption`: `['nullable', Rule::in(['ssl', 'tls'])]`
    - `smtp_host`: `['nullable', 'string', 'max:190', new PublicHost()]`
    - `smtp_port`: `['nullable', 'integer', 'between:1,65535']`
    - `smtp_encryption`: `['nullable', Rule::in(['ssl', 'tls'])]`
    - `username`: `['nullable', 'string', 'max:190']`
    - `password`: `['nullable', 'string', 'max:500']`
    - `api_base_url`: `['nullable', 'url:https', 'max:255']`
    - `api_key`: `['nullable', 'string', 'max:2000']`
    - `organization_certificate`: `['nullable', 'string', 'max:20000']`
    - `compliance_flags`: `['nullable', 'array']`
    - `compliance_flags.zertes`: `['boolean']`
    - `compliance_flags.oel_lp`: `['boolean']`
    - `compliance_flags.schkg`: `['boolean']`
    - `compliance_flags.lp`: `['boolean']`
    - `polling_interval_minutes`: `['nullable', 'integer', 'between:5,1440']`
    - `default_assignee_user_id`: `['nullable', 'uuid', Rule::exists('users', 'id')]`
    - `default_assignee_role`: `['nullable', 'string', 'max:40']`
    - `auto_archive`: `['boolean']`
    - `is_active`: `['boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\CertifiedMailNlpGateway\Http\Resources\AccountResource`
  - `id`: `(string) $this->getKey()`
  - `name`: `$this->name`
  - `provider_type`: `$this->provider_type->value`
  - `preset`: `$this->preset`
  - `jurisdiction`: `$this->jurisdiction`
  - `address`: `$this->address`
  - `imap_host`: `$this->imap_host`
  - `imap_port`: `$this->imap_port`
  - `imap_encryption`: `$this->imap_encryption`
  - `smtp_host`: `$this->smtp_host`
  - `smtp_port`: `$this->smtp_port`
  - `smtp_encryption`: `$this->smtp_encryption`
  - `username`: `$this->username`
  - `has_password`: `$this->getRawOriginal('password') !== null`
  - `api_base_url`: `$this->api_base_url`
  - `has_api_key`: `$this->getRawOriginal('api_key') !== null`
  - `organization_certificate_subject`: `$this->organization_certificate_subject`
  - `compliance_flags`: `$this->compliance_flags ?? ['zertes' => false, 'oel_lp' => false, 'schkg' => false, 'lp' => false]`
  - `polling_interval_minutes`: `$this->polling_interval_minutes`
  - `default_assignee_user_id`: `$this->default_assignee_user_id`
  - `default_assignee_role`: `$this->default_assignee_role`
  - `auto_archive`: `$this->auto_archive`
  - `is_active`: `$this->is_active`
  - `connection_status`: `$this->connection_status->value`
  - `last_sync_at`: `$this->last_sync_at?->toIso8601String()`
  - `last_error`: `$this->last_error`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/certified-mail/accounts/{id}`

- **Route Name**: `certified-mail.accounts.destroy`
- **Action**: `Modules\CertifiedMailNlpGateway\Http\Controllers\AccountController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:certified_mail`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('account_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/certified-mail/accounts/{id}/sync`

- **Route Name**: `certified-mail.accounts.sync`
- **Action**: `Modules\CertifiedMailNlpGateway\Http\Controllers\AccountController@sync`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:certified_mail`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($summary, $this->message('synced'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/certified-mail/accounts/{id}/test-connection`

- **Route Name**: `certified-mail.accounts.test`
- **Action**: `Modules\CertifiedMailNlpGateway\Http\Controllers\AccountController@test`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:certified_mail`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(['ok' => $result->ok, 'message' => __('certified_mail.' . ($result->ok ? 'connection.' : 'errors.') . $result->messageKey), 'details' => (object) $result->details], $this->message('connection_tested'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/certified-mail/dashboard-stats`

- **Route Name**: `certified-mail.dashboard`
- **Action**: `Modules\CertifiedMailNlpGateway\Http\Controllers\DeadlineController@stats`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:certified_mail`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($dashboard->stats(), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/certified-mail/deadlines`

- **Route Name**: `certified-mail.deadlines.index`
- **Action**: `Modules\CertifiedMailNlpGateway\Http\Controllers\DeadlineController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:certified_mail`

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

### `POST /api/v1/certified-mail/deadlines/{id}/resolve`

- **Route Name**: `certified-mail.deadlines.resolve`
- **Action**: `Modules\CertifiedMailNlpGateway\Http\Controllers\DeadlineController@resolve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:certified_mail`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CertifiedMailNlpGateway\Http\Requests\ResolveDeadlineRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `resolution_note`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\CertifiedMailNlpGateway\Http\Resources\DeadlineResource`
  - `id`: `(string) $this->getKey()`
  - `message_id`: `$this->certified_message_id`
  - `message_subject`: `$this->relationLoaded('message') ? $this->message?->subject : null`
  - `clause_excerpt`: `$this->clause_excerpt`
  - `rule_code`: `$this->rule_code`
  - `offset_value`: `$this->offset_value`
  - `offset_unit`: `$this->offset_unit->value`
  - `start_date`: `$this->start_date->toDateString()`
  - `raw_due_date`: `$this->raw_due_date?->toDateString()`
  - `due_at`: `$this->due_at->toIso8601String()`
  - `calendar_adjusted`: `$this->calendar_adjusted`
  - `calendar_jurisdiction`: `$this->calendar_jurisdiction`
  - `urgency_level`: `$this->urgency_level->value`
  - `days_remaining`: `$service->daysRemaining($this->resource)`
  - `is_immediate`: `$this->is_immediate`
  - `status`: `$this->status`
  - `acknowledged_at`: `$this->acknowledged_at?->toIso8601String()`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `resolution_note`: `$this->resolution_note`
  - `task_id`: `$this->task_id`
  - `escalation_level`: `$this->escalation_level`
  - `escalated_at`: `$this->escalated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/certified-mail/entity-lookup`

- **Route Name**: `certified-mail.entity-lookup`
- **Action**: `Modules\CertifiedMailNlpGateway\Http\Controllers\MessageController@entityLookup`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:certified_mail`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($entities->search($type, (string) request()->query('q', '')), $this->message('listed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/certified-mail/messages`

- **Route Name**: `certified-mail.messages.index`
- **Action**: `Modules\CertifiedMailNlpGateway\Http\Controllers\MessageController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:certified_mail`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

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

### `GET|HEAD /api/v1/certified-mail/messages/{id}`

- **Route Name**: `certified-mail.messages.show`
- **Action**: `Modules\CertifiedMailNlpGateway\Http\Controllers\MessageController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:certified_mail`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\CertifiedMailNlpGateway\Http\Resources\MessageDetailResource`
  - `__raw__`: `(new MessageResource($this->resource))->toArray($request) + ['message_id' => $this->message_id, 'pec_message_id' => $this->pec_message_id, 'thread_id' => $this->thread_id, 'headers' => (object) ($this->headers ?? []), 'body_text' => $this->body_text, 'tax_id' => $this->tax_id, 'case_reference' => $this->case_reference, 'summary' => $this->summary, 'acknowledged_at' => $this->acknowledged_at?->toIso8601String(), 'taken_charge_at' => $this->taken_charge_at?->toIso8601String(), 'daticert' => $this->daticert, 'signature' => $this->signature_details === null ? ['status' => $this->signature_status->value] : $this->signature_details, 'hashes' => ['eml' => $this->eml_sha256, 'postacert' => $this->postacert_sha256, 'daticert' => $this->daticert_sha256, 'signature' => $this->signature_sha256], 'receipts' => $receipts->map(static fn(CertifiedReceipt $receipt): array => ['id' => (string) $receipt->getKey(), 'receipt_type' => $receipt->receipt_type->value, 'issued_at' => $receipt->issued_at?->toIso8601String(), 'identifier' => $receipt->identifier, 'error_code' => $receipt->error_code, 'delivery_mode' => $receipt->delivery_mode, 'issuer' => $receipt->issuer, 'proof_token' => $receipt->proof_token, 'signature_status' => $receipt->signature_status->value])->values()->all(), 'deadlines' => DeadlineResource::collection($this->deadlines)->resolve($request), 'attachments' => $this->attachments->map(static fn(CertifiedMessageAttachment $file): array => ['id' => (string) $file->getKey(), 'file_name' => $file->file_name, 'mime_type' => $file->mime_type, 'size_bytes' => $file->size_bytes, 'sha256' => $file->sha256, 'extracted_text_preview' => $file->extracted_text === null ? null : mb_substr($file->extracted_text, 0, 2000), 'kind' => $file->kind->value])->values()->all(), 'preservation' => ['state' => $this->preservation_state->value, 'batch_id' => $this->preservation_batch_id, 'preserved_at' => $this->preserved_at?->toIso8601String(), 'hash' => $this->preservation_hash], 'timeline' => $this->timeline($receipts->all())]`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/certified-mail/messages/{id}/acknowledge`

- **Route Name**: `certified-mail.messages.acknowledge`
- **Action**: `Modules\CertifiedMailNlpGateway\Http\Controllers\MessageController@acknowledge`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:certified_mail`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\CertifiedMailNlpGateway\Http\Resources\MessageDetailResource`
  - `__raw__`: `(new MessageResource($this->resource))->toArray($request) + ['message_id' => $this->message_id, 'pec_message_id' => $this->pec_message_id, 'thread_id' => $this->thread_id, 'headers' => (object) ($this->headers ?? []), 'body_text' => $this->body_text, 'tax_id' => $this->tax_id, 'case_reference' => $this->case_reference, 'summary' => $this->summary, 'acknowledged_at' => $this->acknowledged_at?->toIso8601String(), 'taken_charge_at' => $this->taken_charge_at?->toIso8601String(), 'daticert' => $this->daticert, 'signature' => $this->signature_details === null ? ['status' => $this->signature_status->value] : $this->signature_details, 'hashes' => ['eml' => $this->eml_sha256, 'postacert' => $this->postacert_sha256, 'daticert' => $this->daticert_sha256, 'signature' => $this->signature_sha256], 'receipts' => $receipts->map(static fn(CertifiedReceipt $receipt): array => ['id' => (string) $receipt->getKey(), 'receipt_type' => $receipt->receipt_type->value, 'issued_at' => $receipt->issued_at?->toIso8601String(), 'identifier' => $receipt->identifier, 'error_code' => $receipt->error_code, 'delivery_mode' => $receipt->delivery_mode, 'issuer' => $receipt->issuer, 'proof_token' => $receipt->proof_token, 'signature_status' => $receipt->signature_status->value])->values()->all(), 'deadlines' => DeadlineResource::collection($this->deadlines)->resolve($request), 'attachments' => $this->attachments->map(static fn(CertifiedMessageAttachment $file): array => ['id' => (string) $file->getKey(), 'file_name' => $file->file_name, 'mime_type' => $file->mime_type, 'size_bytes' => $file->size_bytes, 'sha256' => $file->sha256, 'extracted_text_preview' => $file->extracted_text === null ? null : mb_substr($file->extracted_text, 0, 2000), 'kind' => $file->kind->value])->values()->all(), 'preservation' => ['state' => $this->preservation_state->value, 'batch_id' => $this->preservation_batch_id, 'preserved_at' => $this->preserved_at?->toIso8601String(), 'hash' => $this->preservation_hash], 'timeline' => $this->timeline($receipts->all())]`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/certified-mail/messages/{id}/assign`

- **Route Name**: `certified-mail.messages.assign`
- **Action**: `Modules\CertifiedMailNlpGateway\Http\Controllers\MessageController@assign`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:certified_mail`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CertifiedMailNlpGateway\Http\Requests\AssignMessageRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `user_id`: `['nullable', 'uuid', Rule::exists('users', 'id'), 'required_without:role']`
    - `role`: `['nullable', 'string', 'max:40', 'required_without:user_id']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\CertifiedMailNlpGateway\Http\Resources\MessageDetailResource`
  - `__raw__`: `(new MessageResource($this->resource))->toArray($request) + ['message_id' => $this->message_id, 'pec_message_id' => $this->pec_message_id, 'thread_id' => $this->thread_id, 'headers' => (object) ($this->headers ?? []), 'body_text' => $this->body_text, 'tax_id' => $this->tax_id, 'case_reference' => $this->case_reference, 'summary' => $this->summary, 'acknowledged_at' => $this->acknowledged_at?->toIso8601String(), 'taken_charge_at' => $this->taken_charge_at?->toIso8601String(), 'daticert' => $this->daticert, 'signature' => $this->signature_details === null ? ['status' => $this->signature_status->value] : $this->signature_details, 'hashes' => ['eml' => $this->eml_sha256, 'postacert' => $this->postacert_sha256, 'daticert' => $this->daticert_sha256, 'signature' => $this->signature_sha256], 'receipts' => $receipts->map(static fn(CertifiedReceipt $receipt): array => ['id' => (string) $receipt->getKey(), 'receipt_type' => $receipt->receipt_type->value, 'issued_at' => $receipt->issued_at?->toIso8601String(), 'identifier' => $receipt->identifier, 'error_code' => $receipt->error_code, 'delivery_mode' => $receipt->delivery_mode, 'issuer' => $receipt->issuer, 'proof_token' => $receipt->proof_token, 'signature_status' => $receipt->signature_status->value])->values()->all(), 'deadlines' => DeadlineResource::collection($this->deadlines)->resolve($request), 'attachments' => $this->attachments->map(static fn(CertifiedMessageAttachment $file): array => ['id' => (string) $file->getKey(), 'file_name' => $file->file_name, 'mime_type' => $file->mime_type, 'size_bytes' => $file->size_bytes, 'sha256' => $file->sha256, 'extracted_text_preview' => $file->extracted_text === null ? null : mb_substr($file->extracted_text, 0, 2000), 'kind' => $file->kind->value])->values()->all(), 'preservation' => ['state' => $this->preservation_state->value, 'batch_id' => $this->preservation_batch_id, 'preserved_at' => $this->preserved_at?->toIso8601String(), 'hash' => $this->preservation_hash], 'timeline' => $this->timeline($receipts->all())]`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/certified-mail/messages/{id}/attachments/{attachmentId}/download`

- **Route Name**: `certified-mail.attachments.download`
- **Action**: `Modules\CertifiedMailNlpGateway\Http\Controllers\MessageController@downloadAttachment`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:certified_mail`

#### Parametri di Route e Query String
- **Route Params**: `id`, `attachmentId`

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

### `GET|HEAD /api/v1/certified-mail/messages/{id}/download/{kind}`

- **Route Name**: `certified-mail.messages.download`
- **Action**: `Modules\CertifiedMailNlpGateway\Http\Controllers\MessageController@download`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:certified_mail`

#### Parametri di Route e Query String
- **Route Params**: `id`, `kind`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `match ($kind) => 'eml'`
  - Branch: `match ($kind) => 'postacert'`
  - Branch: `match ($kind) => 'daticert'`
  - Branch: `match ($kind) => 'signature'`
  - Branch: `match ($kind) => default`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/certified-mail/messages/{id}/link-entity`

- **Route Name**: `certified-mail.messages.link`
- **Action**: `Modules\CertifiedMailNlpGateway\Http\Controllers\MessageController@linkEntity`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:certified_mail`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CertifiedMailNlpGateway\Http\Requests\LinkEntityRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `entity_type`: `['required', Rule::enum(LinkedEntityType::class)]`
    - `entity_id`: `['present', 'nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\CertifiedMailNlpGateway\Http\Resources\MessageDetailResource`
  - `__raw__`: `(new MessageResource($this->resource))->toArray($request) + ['message_id' => $this->message_id, 'pec_message_id' => $this->pec_message_id, 'thread_id' => $this->thread_id, 'headers' => (object) ($this->headers ?? []), 'body_text' => $this->body_text, 'tax_id' => $this->tax_id, 'case_reference' => $this->case_reference, 'summary' => $this->summary, 'acknowledged_at' => $this->acknowledged_at?->toIso8601String(), 'taken_charge_at' => $this->taken_charge_at?->toIso8601String(), 'daticert' => $this->daticert, 'signature' => $this->signature_details === null ? ['status' => $this->signature_status->value] : $this->signature_details, 'hashes' => ['eml' => $this->eml_sha256, 'postacert' => $this->postacert_sha256, 'daticert' => $this->daticert_sha256, 'signature' => $this->signature_sha256], 'receipts' => $receipts->map(static fn(CertifiedReceipt $receipt): array => ['id' => (string) $receipt->getKey(), 'receipt_type' => $receipt->receipt_type->value, 'issued_at' => $receipt->issued_at?->toIso8601String(), 'identifier' => $receipt->identifier, 'error_code' => $receipt->error_code, 'delivery_mode' => $receipt->delivery_mode, 'issuer' => $receipt->issuer, 'proof_token' => $receipt->proof_token, 'signature_status' => $receipt->signature_status->value])->values()->all(), 'deadlines' => DeadlineResource::collection($this->deadlines)->resolve($request), 'attachments' => $this->attachments->map(static fn(CertifiedMessageAttachment $file): array => ['id' => (string) $file->getKey(), 'file_name' => $file->file_name, 'mime_type' => $file->mime_type, 'size_bytes' => $file->size_bytes, 'sha256' => $file->sha256, 'extracted_text_preview' => $file->extracted_text === null ? null : mb_substr($file->extracted_text, 0, 2000), 'kind' => $file->kind->value])->values()->all(), 'preservation' => ['state' => $this->preservation_state->value, 'batch_id' => $this->preservation_batch_id, 'preserved_at' => $this->preserved_at?->toIso8601String(), 'hash' => $this->preservation_hash], 'timeline' => $this->timeline($receipts->all())]`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/certified-mail/messages/{id}/preserve`

- **Route Name**: `certified-mail.messages.preserve`
- **Action**: `Modules\CertifiedMailNlpGateway\Http\Controllers\MessageController@preserve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:certified_mail`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\CertifiedMailNlpGateway\Http\Resources\MessageDetailResource`
  - `__raw__`: `(new MessageResource($this->resource))->toArray($request) + ['message_id' => $this->message_id, 'pec_message_id' => $this->pec_message_id, 'thread_id' => $this->thread_id, 'headers' => (object) ($this->headers ?? []), 'body_text' => $this->body_text, 'tax_id' => $this->tax_id, 'case_reference' => $this->case_reference, 'summary' => $this->summary, 'acknowledged_at' => $this->acknowledged_at?->toIso8601String(), 'taken_charge_at' => $this->taken_charge_at?->toIso8601String(), 'daticert' => $this->daticert, 'signature' => $this->signature_details === null ? ['status' => $this->signature_status->value] : $this->signature_details, 'hashes' => ['eml' => $this->eml_sha256, 'postacert' => $this->postacert_sha256, 'daticert' => $this->daticert_sha256, 'signature' => $this->signature_sha256], 'receipts' => $receipts->map(static fn(CertifiedReceipt $receipt): array => ['id' => (string) $receipt->getKey(), 'receipt_type' => $receipt->receipt_type->value, 'issued_at' => $receipt->issued_at?->toIso8601String(), 'identifier' => $receipt->identifier, 'error_code' => $receipt->error_code, 'delivery_mode' => $receipt->delivery_mode, 'issuer' => $receipt->issuer, 'proof_token' => $receipt->proof_token, 'signature_status' => $receipt->signature_status->value])->values()->all(), 'deadlines' => DeadlineResource::collection($this->deadlines)->resolve($request), 'attachments' => $this->attachments->map(static fn(CertifiedMessageAttachment $file): array => ['id' => (string) $file->getKey(), 'file_name' => $file->file_name, 'mime_type' => $file->mime_type, 'size_bytes' => $file->size_bytes, 'sha256' => $file->sha256, 'extracted_text_preview' => $file->extracted_text === null ? null : mb_substr($file->extracted_text, 0, 2000), 'kind' => $file->kind->value])->values()->all(), 'preservation' => ['state' => $this->preservation_state->value, 'batch_id' => $this->preservation_batch_id, 'preserved_at' => $this->preserved_at?->toIso8601String(), 'hash' => $this->preservation_hash], 'timeline' => $this->timeline($receipts->all())]`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/certified-mail/messages/{id}/reply`

- **Route Name**: `certified-mail.messages.reply`
- **Action**: `Modules\CertifiedMailNlpGateway\Http\Controllers\MessageController@reply`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:certified_mail`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CertifiedMailNlpGateway\Http\Requests\ReplyRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `subject`: `['required', 'string', 'max:255']`
    - `body`: `['required', 'string', 'max:50000']`
    - `template_id`: `['nullable', 'uuid']`
    - `to_addresses`: `['nullable', 'array', 'max:20']`
    - `to_addresses.*`: `['email', 'max:190']`
    - `attachments`: `['nullable', 'array', 'max:10']`
    - `attachments.*`: `['file', 'max:20480']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\CertifiedMailNlpGateway\Http\Resources\MessageDetailResource`
  - `__raw__`: `(new MessageResource($this->resource))->toArray($request) + ['message_id' => $this->message_id, 'pec_message_id' => $this->pec_message_id, 'thread_id' => $this->thread_id, 'headers' => (object) ($this->headers ?? []), 'body_text' => $this->body_text, 'tax_id' => $this->tax_id, 'case_reference' => $this->case_reference, 'summary' => $this->summary, 'acknowledged_at' => $this->acknowledged_at?->toIso8601String(), 'taken_charge_at' => $this->taken_charge_at?->toIso8601String(), 'daticert' => $this->daticert, 'signature' => $this->signature_details === null ? ['status' => $this->signature_status->value] : $this->signature_details, 'hashes' => ['eml' => $this->eml_sha256, 'postacert' => $this->postacert_sha256, 'daticert' => $this->daticert_sha256, 'signature' => $this->signature_sha256], 'receipts' => $receipts->map(static fn(CertifiedReceipt $receipt): array => ['id' => (string) $receipt->getKey(), 'receipt_type' => $receipt->receipt_type->value, 'issued_at' => $receipt->issued_at?->toIso8601String(), 'identifier' => $receipt->identifier, 'error_code' => $receipt->error_code, 'delivery_mode' => $receipt->delivery_mode, 'issuer' => $receipt->issuer, 'proof_token' => $receipt->proof_token, 'signature_status' => $receipt->signature_status->value])->values()->all(), 'deadlines' => DeadlineResource::collection($this->deadlines)->resolve($request), 'attachments' => $this->attachments->map(static fn(CertifiedMessageAttachment $file): array => ['id' => (string) $file->getKey(), 'file_name' => $file->file_name, 'mime_type' => $file->mime_type, 'size_bytes' => $file->size_bytes, 'sha256' => $file->sha256, 'extracted_text_preview' => $file->extracted_text === null ? null : mb_substr($file->extracted_text, 0, 2000), 'kind' => $file->kind->value])->values()->all(), 'preservation' => ['state' => $this->preservation_state->value, 'batch_id' => $this->preservation_batch_id, 'preserved_at' => $this->preserved_at?->toIso8601String(), 'hash' => $this->preservation_hash], 'timeline' => $this->timeline($receipts->all())]`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/certified-mail/messages/{id}/triage`

- **Route Name**: `certified-mail.messages.triage`
- **Action**: `Modules\CertifiedMailNlpGateway\Http\Controllers\MessageController@triage`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:certified_mail`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CertifiedMailNlpGateway\Http\Requests\TriageRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `triage_status`: `['required', Rule::enum(TriageStatus::class)]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\CertifiedMailNlpGateway\Http\Resources\MessageDetailResource`
  - `__raw__`: `(new MessageResource($this->resource))->toArray($request) + ['message_id' => $this->message_id, 'pec_message_id' => $this->pec_message_id, 'thread_id' => $this->thread_id, 'headers' => (object) ($this->headers ?? []), 'body_text' => $this->body_text, 'tax_id' => $this->tax_id, 'case_reference' => $this->case_reference, 'summary' => $this->summary, 'acknowledged_at' => $this->acknowledged_at?->toIso8601String(), 'taken_charge_at' => $this->taken_charge_at?->toIso8601String(), 'daticert' => $this->daticert, 'signature' => $this->signature_details === null ? ['status' => $this->signature_status->value] : $this->signature_details, 'hashes' => ['eml' => $this->eml_sha256, 'postacert' => $this->postacert_sha256, 'daticert' => $this->daticert_sha256, 'signature' => $this->signature_sha256], 'receipts' => $receipts->map(static fn(CertifiedReceipt $receipt): array => ['id' => (string) $receipt->getKey(), 'receipt_type' => $receipt->receipt_type->value, 'issued_at' => $receipt->issued_at?->toIso8601String(), 'identifier' => $receipt->identifier, 'error_code' => $receipt->error_code, 'delivery_mode' => $receipt->delivery_mode, 'issuer' => $receipt->issuer, 'proof_token' => $receipt->proof_token, 'signature_status' => $receipt->signature_status->value])->values()->all(), 'deadlines' => DeadlineResource::collection($this->deadlines)->resolve($request), 'attachments' => $this->attachments->map(static fn(CertifiedMessageAttachment $file): array => ['id' => (string) $file->getKey(), 'file_name' => $file->file_name, 'mime_type' => $file->mime_type, 'size_bytes' => $file->size_bytes, 'sha256' => $file->sha256, 'extracted_text_preview' => $file->extracted_text === null ? null : mb_substr($file->extracted_text, 0, 2000), 'kind' => $file->kind->value])->values()->all(), 'preservation' => ['state' => $this->preservation_state->value, 'batch_id' => $this->preservation_batch_id, 'preserved_at' => $this->preserved_at?->toIso8601String(), 'hash' => $this->preservation_hash], 'timeline' => $this->timeline($receipts->all())]`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/certified-mail/presets`

- **Route Name**: `certified-mail.presets`
- **Action**: `Modules\CertifiedMailNlpGateway\Http\Controllers\AccountController@presets`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:certified_mail`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($presets, $this->message('listed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/certified-mail/reply-templates`

- **Route Name**: `certified-mail.templates.index`
- **Action**: `Modules\CertifiedMailNlpGateway\Http\Controllers\TemplateController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:certified_mail`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\CertifiedMailNlpGateway\Http\Resources\TemplateResource`
  - `id`: `(string) $this->getKey()`
  - `code`: `$this->code`
  - `jurisdiction`: `$this->jurisdiction`
  - `locale`: `$this->locale`
  - `name`: `$this->name`
  - `subject_template`: `$this->subject_template`
  - `body_template`: `$this->body_template`
  - `applicable_categories`: `$this->applicable_categories ?? []`
  - `variables`: `$this->variables ?? []`
  - `is_active`: `$this->is_active`
  - `is_system`: `$this->is_system`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/certified-mail/reply-templates`

- **Route Name**: `certified-mail.templates.store`
- **Action**: `Modules\CertifiedMailNlpGateway\Http\Controllers\TemplateController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:certified_mail`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CertifiedMailNlpGateway\Http\Requests\SaveTemplateRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$required, 'string', 'max:60', 'regex:/^[a-z0-9_]+$/', Rule::unique('certified_reply_templates', 'code')->where('tenant_id', $tenantId)->where('locale', $this->input('locale'))->whereNull('deleted_at')->ignore($this->route('id'))]`
    - `jurisdiction`: `[$required, Rule::enum(Jurisdiction::class)]`
    - `locale`: `[$required, Rule::in(['it', 'de', 'fr', 'en'])]`
    - `name`: `[$required, 'string', 'max:190']`
    - `subject_template`: `[$required, 'string', 'max:255']`
    - `body_template`: `[$required, 'string', 'max:20000']`
    - `applicable_categories`: `['nullable', 'array']`
    - `applicable_categories.*`: `[Rule::enum(ActCategory::class)]`
    - `is_active`: `['boolean']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\CertifiedMailNlpGateway\Http\Resources\TemplateResource`
  - `id`: `(string) $this->getKey()`
  - `code`: `$this->code`
  - `jurisdiction`: `$this->jurisdiction`
  - `locale`: `$this->locale`
  - `name`: `$this->name`
  - `subject_template`: `$this->subject_template`
  - `body_template`: `$this->body_template`
  - `applicable_categories`: `$this->applicable_categories ?? []`
  - `variables`: `$this->variables ?? []`
  - `is_active`: `$this->is_active`
  - `is_system`: `$this->is_system`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `PUT /api/v1/certified-mail/reply-templates/{id}`

- **Route Name**: `certified-mail.templates.update`
- **Action**: `Modules\CertifiedMailNlpGateway\Http\Controllers\TemplateController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:certified_mail`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CertifiedMailNlpGateway\Http\Requests\SaveTemplateRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$required, 'string', 'max:60', 'regex:/^[a-z0-9_]+$/', Rule::unique('certified_reply_templates', 'code')->where('tenant_id', $tenantId)->where('locale', $this->input('locale'))->whereNull('deleted_at')->ignore($this->route('id'))]`
    - `jurisdiction`: `[$required, Rule::enum(Jurisdiction::class)]`
    - `locale`: `[$required, Rule::in(['it', 'de', 'fr', 'en'])]`
    - `name`: `[$required, 'string', 'max:190']`
    - `subject_template`: `[$required, 'string', 'max:255']`
    - `body_template`: `[$required, 'string', 'max:20000']`
    - `applicable_categories`: `['nullable', 'array']`
    - `applicable_categories.*`: `[Rule::enum(ActCategory::class)]`
    - `is_active`: `['boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\CertifiedMailNlpGateway\Http\Resources\TemplateResource`
  - `id`: `(string) $this->getKey()`
  - `code`: `$this->code`
  - `jurisdiction`: `$this->jurisdiction`
  - `locale`: `$this->locale`
  - `name`: `$this->name`
  - `subject_template`: `$this->subject_template`
  - `body_template`: `$this->body_template`
  - `applicable_categories`: `$this->applicable_categories ?? []`
  - `variables`: `$this->variables ?? []`
  - `is_active`: `$this->is_active`
  - `is_system`: `$this->is_system`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/certified-mail/reply-templates/{id}`

- **Route Name**: `certified-mail.templates.destroy`
- **Action**: `Modules\CertifiedMailNlpGateway\Http\Controllers\TemplateController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:certified_mail`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('template_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/certified-mail/reply-templates/{id}/render`

- **Route Name**: `certified-mail.templates.render`
- **Action**: `Modules\CertifiedMailNlpGateway\Http\Controllers\TemplateController@render`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:certified_mail`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CertifiedMailNlpGateway\Http\Requests\RenderTemplateRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `message_id`: `['required', 'uuid', Rule::exists('certified_messages', 'id')->where('tenant_id', app(TenantContext::class)->getTenantId())]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($service->render($id, (string) $request->validated('message_id')), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

