# Modulo: FIDUCIARY PORTAL

Totale endpoint: **27**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/fiduciary-portal/access-grants` | `fiduciary-portal.access-grants.index` | `Modules\FiduciaryPortal\Http\Controllers\FiduciaryAccessGrantController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiduciary_portal, Modules\FiduciaryPortal\Http\Middleware\EnforceFiduciaryAccessGrant` |
| `POST` | `/api/v1/fiduciary-portal/access-grants` | `fiduciary-portal.access-grants.store` | `Modules\FiduciaryPortal\Http\Controllers\FiduciaryAccessGrantController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiduciary_portal, Modules\FiduciaryPortal\Http\Middleware\EnforceFiduciaryAccessGrant` |
| `POST` | `/api/v1/fiduciary-portal/access-grants/accept` | `fiduciary-portal.access-grants.accept` | `Modules\FiduciaryPortal\Http\Controllers\FiduciaryAccessGrantController@accept` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/fiduciary-portal/access-grants/{id}/revoke` | `fiduciary-portal.access-grants.revoke` | `Modules\FiduciaryPortal\Http\Controllers\FiduciaryAccessGrantController@revoke` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiduciary_portal, Modules\FiduciaryPortal\Http\Middleware\EnforceFiduciaryAccessGrant` |
| `GET|HEAD` | `/api/v1/fiduciary-portal/account-ledger` | `fiduciary-portal.account-ledger` | `Modules\FiduciaryPortal\Http\Controllers\FiduciaryJournalController@accountLedger` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiduciary_portal, Modules\FiduciaryPortal\Http\Middleware\EnforceFiduciaryAccessGrant` |
| `GET|HEAD` | `/api/v1/fiduciary-portal/audit-chain/verify` | `fiduciary-portal.audit-chain.verify` | `Modules\FiduciaryPortal\Http\Controllers\FiduciaryAccessGrantController@verifyAuditChain` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiduciary_portal, Modules\FiduciaryPortal\Http\Middleware\EnforceFiduciaryAccessGrant` |
| `GET|HEAD` | `/api/v1/fiduciary-portal/audit-logs` | `fiduciary-portal.audit-logs` | `Modules\FiduciaryPortal\Http\Controllers\FiduciaryWorkspaceController@auditLogs` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiduciary_portal, Modules\FiduciaryPortal\Http\Middleware\EnforceFiduciaryAccessGrant` |
| `GET|HEAD` | `/api/v1/fiduciary-portal/dossier/download` | `fiduciary-portal.dossier.download` | `Modules\FiduciaryPortal\Http\Controllers\FiduciaryDossierController@download` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiduciary_portal, Modules\FiduciaryPortal\Http\Middleware\EnforceFiduciaryAccessGrant` |
| `GET|HEAD` | `/api/v1/fiduciary-portal/dossier/preview` | `fiduciary-portal.dossier.preview` | `Modules\FiduciaryPortal\Http\Controllers\FiduciaryDossierController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiduciary_portal, Modules\FiduciaryPortal\Http\Middleware\EnforceFiduciaryAccessGrant` |
| `GET|HEAD` | `/api/v1/fiduciary-portal/exports` | `fiduciary-portal.exports.index` | `Modules\FiduciaryPortal\Http\Controllers\FiduciaryExportController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiduciary_portal, Modules\FiduciaryPortal\Http\Middleware\EnforceFiduciaryAccessGrant` |
| `POST` | `/api/v1/fiduciary-portal/exports` | `fiduciary-portal.exports.generate` | `Modules\FiduciaryPortal\Http\Controllers\FiduciaryExportController@generate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiduciary_portal, Modules\FiduciaryPortal\Http\Middleware\EnforceFiduciaryAccessGrant` |
| `POST` | `/api/v1/fiduciary-portal/exports/validate` | `fiduciary-portal.exports.validate` | `Modules\FiduciaryPortal\Http\Controllers\FiduciaryExportController@validateExport` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiduciary_portal, Modules\FiduciaryPortal\Http\Middleware\EnforceFiduciaryAccessGrant` |
| `GET|HEAD` | `/api/v1/fiduciary-portal/exports/{id}/download` | `fiduciary-portal.exports.download` | `Modules\FiduciaryPortal\Http\Controllers\FiduciaryExportController@download` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiduciary_portal, Modules\FiduciaryPortal\Http\Middleware\EnforceFiduciaryAccessGrant` |
| `GET|HEAD` | `/api/v1/fiduciary-portal/journals` | `fiduciary-portal.journals.index` | `Modules\FiduciaryPortal\Http\Controllers\FiduciaryJournalController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiduciary_portal, Modules\FiduciaryPortal\Http\Middleware\EnforceFiduciaryAccessGrant` |
| `POST` | `/api/v1/fiduciary-portal/journals/verify` | `fiduciary-portal.journals.verify` | `Modules\FiduciaryPortal\Http\Controllers\FiduciaryJournalController@verify` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiduciary_portal, Modules\FiduciaryPortal\Http\Middleware\EnforceFiduciaryAccessGrant` |
| `GET|HEAD` | `/api/v1/fiduciary-portal/notes` | `fiduciary-portal.notes.index` | `Modules\FiduciaryPortal\Http\Controllers\FiduciaryEntryNoteController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiduciary_portal, Modules\FiduciaryPortal\Http\Middleware\EnforceFiduciaryAccessGrant` |
| `POST` | `/api/v1/fiduciary-portal/notes` | `fiduciary-portal.notes.store` | `Modules\FiduciaryPortal\Http\Controllers\FiduciaryEntryNoteController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiduciary_portal, Modules\FiduciaryPortal\Http\Middleware\EnforceFiduciaryAccessGrant` |
| `POST` | `/api/v1/fiduciary-portal/notes/{id}/resolve` | `fiduciary-portal.notes.resolve` | `Modules\FiduciaryPortal\Http\Controllers\FiduciaryEntryNoteController@resolve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiduciary_portal, Modules\FiduciaryPortal\Http\Middleware\EnforceFiduciaryAccessGrant` |
| `GET|HEAD` | `/api/v1/fiduciary-portal/overview` | `fiduciary-portal.overview` | `Modules\FiduciaryPortal\Http\Controllers\FiduciaryWorkspaceController@overview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiduciary_portal, Modules\FiduciaryPortal\Http\Middleware\EnforceFiduciaryAccessGrant` |
| `GET|HEAD` | `/api/v1/fiduciary-portal/periods` | `fiduciary-portal.periods.index` | `Modules\FiduciaryPortal\Http\Controllers\FiduciaryPeriodLockController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiduciary_portal, Modules\FiduciaryPortal\Http\Middleware\EnforceFiduciaryAccessGrant` |
| `POST` | `/api/v1/fiduciary-portal/periods/{id}/lock` | `fiduciary-portal.periods.lock` | `Modules\FiduciaryPortal\Http\Controllers\FiduciaryPeriodLockController@lock` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiduciary_portal, Modules\FiduciaryPortal\Http\Middleware\EnforceFiduciaryAccessGrant` |
| `POST` | `/api/v1/fiduciary-portal/periods/{id}/unlock` | `fiduciary-portal.periods.unlock` | `Modules\FiduciaryPortal\Http\Controllers\FiduciaryPeriodLockController@unlock` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiduciary_portal, Modules\FiduciaryPortal\Http\Middleware\EnforceFiduciaryAccessGrant` |
| `GET|HEAD` | `/api/v1/fiduciary-portal/transcodings` | `fiduciary-portal.transcodings.index` | `Modules\FiduciaryPortal\Http\Controllers\FiduciaryTranscodingController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiduciary_portal, Modules\FiduciaryPortal\Http\Middleware\EnforceFiduciaryAccessGrant` |
| `POST` | `/api/v1/fiduciary-portal/transcodings` | `fiduciary-portal.transcodings.store` | `Modules\FiduciaryPortal\Http\Controllers\FiduciaryTranscodingController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiduciary_portal, Modules\FiduciaryPortal\Http\Middleware\EnforceFiduciaryAccessGrant` |
| `POST` | `/api/v1/fiduciary-portal/transcodings/bulk` | `fiduciary-portal.transcodings.bulk` | `Modules\FiduciaryPortal\Http\Controllers\FiduciaryTranscodingController@bulkUpsert` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiduciary_portal, Modules\FiduciaryPortal\Http\Middleware\EnforceFiduciaryAccessGrant` |
| `POST` | `/api/v1/fiduciary-portal/transcodings/seed-defaults` | `fiduciary-portal.transcodings.seed-defaults` | `Modules\FiduciaryPortal\Http\Controllers\FiduciaryTranscodingController@seedDefaults` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiduciary_portal, Modules\FiduciaryPortal\Http\Middleware\EnforceFiduciaryAccessGrant` |
| `DELETE` | `/api/v1/fiduciary-portal/transcodings/{id}` | `fiduciary-portal.transcodings.destroy` | `Modules\FiduciaryPortal\Http\Controllers\FiduciaryTranscodingController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiduciary_portal, Modules\FiduciaryPortal\Http\Middleware\EnforceFiduciaryAccessGrant` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/fiduciary-portal/access-grants`

- **Route Name**: `fiduciary-portal.access-grants.index`
- **Action**: `Modules\FiduciaryPortal\Http\Controllers\FiduciaryAccessGrantController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiduciary_portal`, `Modules\FiduciaryPortal\Http\Middleware\EnforceFiduciaryAccessGrant`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\FiduciaryPortal\Http\Resources\FiduciaryAccessGrantResource`
  - `id`: `(string) $this->id`
  - `invitee_email`: `$this->invitee_email`
  - `invitee_name`: `$this->invitee_name`
  - `role`: `$this->role`
  - `access_level`: `$this->access_level->value`
  - `scopes`: `$this->scopes ?? []`
  - `period_from`: `$this->period_from?->toDateString()`
  - `period_to`: `$this->period_to?->toDateString()`
  - `expires_at`: `$this->expires_at->toIso8601String()`
  - `status`: `$this->status()`
  - `user_id`: `$this->user_id`
  - `accepted_at`: `$this->accepted_at?->toIso8601String()`
  - `revoked_at`: `$this->revoked_at?->toIso8601String()`
  - `revoke_reason`: `$this->revoke_reason`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fiduciary-portal/access-grants`

- **Route Name**: `fiduciary-portal.access-grants.store`
- **Action**: `Modules\FiduciaryPortal\Http\Controllers\FiduciaryAccessGrantController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiduciary_portal`, `Modules\FiduciaryPortal\Http\Middleware\EnforceFiduciaryAccessGrant`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FiduciaryPortal\Http\Requests\InviteFiduciaryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `invitee_email`: `['required', 'email', 'max:190']`
    - `invitee_name`: `['nullable', 'string', 'max:160']`
    - `role`: `['required', Rule::in(FiduciaryAccessGrantService::AssignableRoles)]`
    - `access_level`: `['required', Rule::enum(GrantAccessLevel::class)]`
    - `scopes`: `['nullable', 'array']`
    - `scopes.*`: `['string', Rule::enum(FiduciarySection::class)]`
    - `period_from`: `['nullable', 'date_format:Y-m-d']`
    - `period_to`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:period_from']`
    - `expires_at`: `['required', 'date', 'after:now', 'before:' . now()->addDays(366)->toDateString()]`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\FiduciaryPortal\Http\Resources\FiduciaryAccessGrantResource`
  - `id`: `(string) $this->id`
  - `invitee_email`: `$this->invitee_email`
  - `invitee_name`: `$this->invitee_name`
  - `role`: `$this->role`
  - `access_level`: `$this->access_level->value`
  - `scopes`: `$this->scopes ?? []`
  - `period_from`: `$this->period_from?->toDateString()`
  - `period_to`: `$this->period_to?->toDateString()`
  - `expires_at`: `$this->expires_at->toIso8601String()`
  - `status`: `$this->status()`
  - `user_id`: `$this->user_id`
  - `accepted_at`: `$this->accepted_at?->toIso8601String()`
  - `revoked_at`: `$this->revoked_at?->toIso8601String()`
  - `revoke_reason`: `$this->revoke_reason`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->grants->invite()`, `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fiduciary-portal/access-grants/accept`

- **Route Name**: `fiduciary-portal.access-grants.accept`
- **Action**: `Modules\FiduciaryPortal\Http\Controllers\FiduciaryAccessGrantController@accept`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FiduciaryPortal\Http\Requests\AcceptFiduciaryInvitationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `token`: `['required', 'string', 'min:32', 'max:128']`

#### Response Schema (Status: 200, 401, 422)
- **JsonResource**: `Modules\FiduciaryPortal\Http\Resources\FiduciaryAccessGrantResource`
  - `id`: `(string) $this->id`
  - `invitee_email`: `$this->invitee_email`
  - `invitee_name`: `$this->invitee_name`
  - `role`: `$this->role`
  - `access_level`: `$this->access_level->value`
  - `scopes`: `$this->scopes ?? []`
  - `period_from`: `$this->period_from?->toDateString()`
  - `period_to`: `$this->period_to?->toDateString()`
  - `expires_at`: `$this->expires_at->toIso8601String()`
  - `status`: `$this->status()`
  - `user_id`: `$this->user_id`
  - `accepted_at`: `$this->accepted_at?->toIso8601String()`
  - `revoked_at`: `$this->revoked_at?->toIso8601String()`
  - `revoke_reason`: `$this->revoke_reason`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->grants->accept()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (FiduciaryAccessException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fiduciary-portal/access-grants/{id}/revoke`

- **Route Name**: `fiduciary-portal.access-grants.revoke`
- **Action**: `Modules\FiduciaryPortal\Http\Controllers\FiduciaryAccessGrantController@revoke`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiduciary_portal`, `Modules\FiduciaryPortal\Http\Middleware\EnforceFiduciaryAccessGrant`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FiduciaryPortal\Http\Requests\RevokeFiduciaryGrantRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['nullable', 'string', 'max:500']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\FiduciaryPortal\Http\Resources\FiduciaryAccessGrantResource`
  - `id`: `(string) $this->id`
  - `invitee_email`: `$this->invitee_email`
  - `invitee_name`: `$this->invitee_name`
  - `role`: `$this->role`
  - `access_level`: `$this->access_level->value`
  - `scopes`: `$this->scopes ?? []`
  - `period_from`: `$this->period_from?->toDateString()`
  - `period_to`: `$this->period_to?->toDateString()`
  - `expires_at`: `$this->expires_at->toIso8601String()`
  - `status`: `$this->status()`
  - `user_id`: `$this->user_id`
  - `accepted_at`: `$this->accepted_at?->toIso8601String()`
  - `revoked_at`: `$this->revoked_at?->toIso8601String()`
  - `revoke_reason`: `$this->revoke_reason`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->grants->revoke()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fiduciary-portal/account-ledger`

- **Route Name**: `fiduciary-portal.account-ledger`
- **Action**: `Modules\FiduciaryPortal\Http\Controllers\FiduciaryJournalController@accountLedger`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiduciary_portal`, `Modules\FiduciaryPortal\Http\Middleware\EnforceFiduciaryAccessGrant`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FiduciaryPortal\Http\Requests\InspectAccountLedgerRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `account_id`: `['required', 'uuid']`
    - `from`: `['required', 'date_format:Y-m-d']`
    - `to`: `['required', 'date_format:Y-m-d', 'after_or_equal:from']`
    - `studio_system`: `['nullable', 'string', 'max:40']`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:500']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($report)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`, `$this->journalReview->inspectAccountLedger()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fiduciary-portal/audit-chain/verify`

- **Route Name**: `fiduciary-portal.audit-chain.verify`
- **Action**: `Modules\FiduciaryPortal\Http\Controllers\FiduciaryAccessGrantController@verifyAuditChain`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiduciary_portal`, `Modules\FiduciaryPortal\Http\Middleware\EnforceFiduciaryAccessGrant`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($verifier->verify((string) $this->tenantContext->getTenantId()))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fiduciary-portal/audit-logs`

- **Route Name**: `fiduciary-portal.audit-logs`
- **Action**: `Modules\FiduciaryPortal\Http\Controllers\FiduciaryWorkspaceController@auditLogs`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiduciary_portal`, `Modules\FiduciaryPortal\Http\Middleware\EnforceFiduciaryAccessGrant`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `per_page` (default: `30`)
  - `action`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\FiduciaryPortal\Http\Resources\FiduciaryAuditLogResource`
  - `id`: `(string) $this->id`
  - `tenant_id`: `(string) $this->tenant_id`
  - `actor_user_id`: `$this->actor_user_id ? (string) $this->actor_user_id : null`
  - `actor_name`: `$this->actor_name`
  - `actor_role`: `$this->actor_role`
  - `action`: `(string) $this->action`
  - `target_type`: `$this->target_type`
  - `target_id`: `$this->target_id ? (string) $this->target_id : null`
  - `target_reference`: `$this->target_reference`
  - `summary`: `(string) $this->summary`
  - `metadata`: `$this->metadata_json`
  - `ip_address`: `$this->ip_address`
  - `sequence`: `$this->sequence`
  - `prev_hash`: `$this->prev_hash`
  - `hash`: `$this->hash`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fiduciary-portal/dossier/download`

- **Route Name**: `fiduciary-portal.dossier.download`
- **Action**: `Modules\FiduciaryPortal\Http\Controllers\FiduciaryDossierController@download`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiduciary_portal`, `Modules\FiduciaryPortal\Http\Middleware\EnforceFiduciaryAccessGrant`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `fiscal_year_id`
  - `from_date`
  - `to_date`
  - `studio_system` (default: `'universal'`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`, `$this->dossierBuilder->build()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fiduciary-portal/dossier/preview`

- **Route Name**: `fiduciary-portal.dossier.preview`
- **Action**: `Modules\FiduciaryPortal\Http\Controllers\FiduciaryDossierController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiduciary_portal`, `Modules\FiduciaryPortal\Http\Middleware\EnforceFiduciaryAccessGrant`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `fiscal_year_id`
  - `from_date`
  - `to_date`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($this->dossierBuilder->preview(tenantId: $tenantId, fiscalYearId: $request->query('fiscal_year_id') ? (string) $request->query('fiscal_year_id') : null, fromDate: $request->query('from_date') ? (string) $request->query('from_date') : null, toDate: $request->query('to_date') ? (string) $request->query('to_date') : null))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`, `$this->dossierBuilder->preview()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fiduciary-portal/exports`

- **Route Name**: `fiduciary-portal.exports.index`
- **Action**: `Modules\FiduciaryPortal\Http\Controllers\FiduciaryExportController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiduciary_portal`, `Modules\FiduciaryPortal\Http\Middleware\EnforceFiduciaryAccessGrant`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\FiduciaryPortal\Http\Resources\FiduciaryExportRunResource`
  - `id`: `(string) $this->id`
  - `tenant_id`: `(string) $this->tenant_id`
  - `fiscal_year_id`: `$this->fiscal_year_id ? (string) $this->fiscal_year_id : null`
  - `fiscal_period_id`: `$this->fiscal_period_id ? (string) $this->fiscal_period_id : null`
  - `format_code`: `(string) $this->format_code`
  - `jurisdiction`: `(string) $this->jurisdiction`
  - `from_date`: `$this->from_date?->toDateString()`
  - `to_date`: `$this->to_date?->toDateString()`
  - `only_verified`: `(bool) $this->only_verified`
  - `apply_transcoding`: `(bool) $this->apply_transcoding`
  - `entries_count`: `(int) $this->entries_count`
  - `lines_count`: `(int) $this->lines_count`
  - `unmapped_accounts_count`: `(int) $this->unmapped_accounts_count`
  - `total_debit`: `(string) $this->total_debit`
  - `total_credit`: `(string) $this->total_credit`
  - `currency`: `(string) $this->currency`
  - `file_name`: `(string) $this->file_name`
  - `mime_type`: `(string) $this->mime_type`
  - `diagnostics`: `$this->diagnostics_json`
  - `exported_by`: `$this->exported_by ? (string) $this->exported_by : null`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fiduciary-portal/exports`

- **Route Name**: `fiduciary-portal.exports.generate`
- **Action**: `Modules\FiduciaryPortal\Http\Controllers\FiduciaryExportController@generate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiduciary_portal`, `Modules\FiduciaryPortal\Http\Middleware\EnforceFiduciaryAccessGrant`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FiduciaryPortal\Http\Requests\RunStudioExportRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `format_code`: `['required', 'string', Rule::in(array_map(static fn(StudioExportFormat $f): string => $f->value, StudioExportFormat::cases()))]`
    - `from_date`: `['required', 'date_format:Y-m-d']`
    - `to_date`: `['required', 'date_format:Y-m-d', 'after_or_equal:from_date']`
    - `fiscal_year_id`: `['nullable', 'uuid']`
    - `fiscal_period_id`: `['nullable', 'uuid']`
    - `only_verified`: `['nullable', 'boolean']`
    - `apply_transcoding`: `['nullable', 'boolean']`
    - `strict_mapping`: `['nullable', 'boolean']`
    - `consultant_number`: `['nullable', 'integer', 'min:1', 'max:9999999']`
    - `client_number`: `['nullable', 'integer', 'min:1', 'max:99999']`
    - `account_length`: `['nullable', 'integer', 'min:4', 'max:8']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\FiduciaryPortal\Http\Resources\FiduciaryExportRunResource`
  - `id`: `(string) $this->id`
  - `tenant_id`: `(string) $this->tenant_id`
  - `fiscal_year_id`: `$this->fiscal_year_id ? (string) $this->fiscal_year_id : null`
  - `fiscal_period_id`: `$this->fiscal_period_id ? (string) $this->fiscal_period_id : null`
  - `format_code`: `(string) $this->format_code`
  - `jurisdiction`: `(string) $this->jurisdiction`
  - `from_date`: `$this->from_date?->toDateString()`
  - `to_date`: `$this->to_date?->toDateString()`
  - `only_verified`: `(bool) $this->only_verified`
  - `apply_transcoding`: `(bool) $this->apply_transcoding`
  - `entries_count`: `(int) $this->entries_count`
  - `lines_count`: `(int) $this->lines_count`
  - `unmapped_accounts_count`: `(int) $this->unmapped_accounts_count`
  - `total_debit`: `(string) $this->total_debit`
  - `total_credit`: `(string) $this->total_credit`
  - `currency`: `(string) $this->currency`
  - `file_name`: `(string) $this->file_name`
  - `mime_type`: `(string) $this->mime_type`
  - `diagnostics`: `$this->diagnostics_json`
  - `exported_by`: `$this->exported_by ? (string) $this->exported_by : null`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`, `$this->exportEngine->generate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/fiduciary-portal/exports/validate`

- **Route Name**: `fiduciary-portal.exports.validate`
- **Action**: `Modules\FiduciaryPortal\Http\Controllers\FiduciaryExportController@validateExport`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiduciary_portal`, `Modules\FiduciaryPortal\Http\Middleware\EnforceFiduciaryAccessGrant`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FiduciaryPortal\Http\Requests\RunStudioExportRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `format_code`: `['required', 'string', Rule::in(array_map(static fn(StudioExportFormat $f): string => $f->value, StudioExportFormat::cases()))]`
    - `from_date`: `['required', 'date_format:Y-m-d']`
    - `to_date`: `['required', 'date_format:Y-m-d', 'after_or_equal:from_date']`
    - `fiscal_year_id`: `['nullable', 'uuid']`
    - `fiscal_period_id`: `['nullable', 'uuid']`
    - `only_verified`: `['nullable', 'boolean']`
    - `apply_transcoding`: `['nullable', 'boolean']`
    - `strict_mapping`: `['nullable', 'boolean']`
    - `consultant_number`: `['nullable', 'integer', 'min:1', 'max:9999999']`
    - `client_number`: `['nullable', 'integer', 'min:1', 'max:99999']`
    - `account_length`: `['nullable', 'integer', 'min:4', 'max:8']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($this->exportEngine->validate($tenantId, $request->validated()))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`, `$this->exportEngine->validate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fiduciary-portal/exports/{id}/download`

- **Route Name**: `fiduciary-portal.exports.download`
- **Action**: `Modules\FiduciaryPortal\Http\Controllers\FiduciaryExportController@download`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiduciary_portal`, `Modules\FiduciaryPortal\Http\Middleware\EnforceFiduciaryAccessGrant`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`, `$this->audit->record()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fiduciary-portal/journals`

- **Route Name**: `fiduciary-portal.journals.index`
- **Action**: `Modules\FiduciaryPortal\Http\Controllers\FiduciaryJournalController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiduciary_portal`, `Modules\FiduciaryPortal\Http\Middleware\EnforceFiduciaryAccessGrant`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `fiscal_year_id`
  - `fiscal_period_id`
  - `month`
  - `from`
  - `to`
  - `account_code_from`
  - `account_code_to`
  - `journal_type`
  - `status`
  - `fiduciary_verified`
  - `has_open_notes`
  - `search`
  - `studio_system` (default: `'universal'`)
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($result)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`, `$this->journalReview->listJournals()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fiduciary-portal/journals/verify`

- **Route Name**: `fiduciary-portal.journals.verify`
- **Action**: `Modules\FiduciaryPortal\Http\Controllers\FiduciaryJournalController@verify`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiduciary_portal`, `Modules\FiduciaryPortal\Http\Middleware\EnforceFiduciaryAccessGrant`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FiduciaryPortal\Http\Requests\VerifyJournalEntriesRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `entry_ids`: `['required', 'array', 'min:1', 'max:200']`
    - `entry_ids.*`: `['required', 'uuid']`
    - `verified`: `['required', 'boolean']`
    - `note`: `['nullable', 'string', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($result, __('fiduciary_portal.verification_updated'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`, `$this->journalReview->verifyEntries()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fiduciary-portal/notes`

- **Route Name**: `fiduciary-portal.notes.index`
- **Action**: `Modules\FiduciaryPortal\Http\Controllers\FiduciaryEntryNoteController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiduciary_portal`, `Modules\FiduciaryPortal\Http\Middleware\EnforceFiduciaryAccessGrant`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `journal_entry_id`
  - `status`
  - `search`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($this->notes->listNotes(tenantId: $tenantId, journalEntryId: $request->query('journal_entry_id') ? (string) $request->query('journal_entry_id') : null, status: $request->query('status') ? (string) $request->query('status') : null, search: $request->query('search') ? (string) $request->query('search') : null))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`, `$this->notes->listNotes()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fiduciary-portal/notes`

- **Route Name**: `fiduciary-portal.notes.store`
- **Action**: `Modules\FiduciaryPortal\Http\Controllers\FiduciaryEntryNoteController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiduciary_portal`, `Modules\FiduciaryPortal\Http\Middleware\EnforceFiduciaryAccessGrant`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FiduciaryPortal\Http\Requests\StoreFiduciaryEntryNoteRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `journal_entry_id`: `['required', 'uuid']`
    - `parent_note_id`: `['nullable', 'uuid']`
    - `body`: `['required', 'string', 'min:2', 'max:3000']`

#### Response Schema (Status: 201, 401, 403, 422)
- **Inline Response**: `createdResponse($this->notes->formatNote($note), __('fiduciary_portal.note_created'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`, `$this->notes->createNote()`, `$this->notes->formatNote()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/fiduciary-portal/notes/{id}/resolve`

- **Route Name**: `fiduciary-portal.notes.resolve`
- **Action**: `Modules\FiduciaryPortal\Http\Controllers\FiduciaryEntryNoteController@resolve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiduciary_portal`, `Modules\FiduciaryPortal\Http\Middleware\EnforceFiduciaryAccessGrant`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FiduciaryPortal\Http\Requests\ResolveFiduciaryEntryNoteRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `resolved`: `['required', 'boolean']`
    - `resolution_comment`: `['nullable', 'string', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($this->notes->formatNote($note), __('fiduciary_portal.note_updated'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`, `$this->notes->resolveNote()`, `$this->notes->formatNote()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fiduciary-portal/overview`

- **Route Name**: `fiduciary-portal.overview`
- **Action**: `Modules\FiduciaryPortal\Http\Controllers\FiduciaryWorkspaceController@overview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiduciary_portal`, `Modules\FiduciaryPortal\Http\Middleware\EnforceFiduciaryAccessGrant`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($this->overviewService->overview($user, $tenantId))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`, `$this->overviewService->overview()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fiduciary-portal/periods`

- **Route Name**: `fiduciary-portal.periods.index`
- **Action**: `Modules\FiduciaryPortal\Http\Controllers\FiduciaryPeriodLockController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiduciary_portal`, `Modules\FiduciaryPortal\Http\Middleware\EnforceFiduciaryAccessGrant`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `fiscal_year_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($this->periodLocks->listPeriods(tenantId: $tenantId, fiscalYearId: $request->query('fiscal_year_id') ? (string) $request->query('fiscal_year_id') : null))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`, `$this->periodLocks->listPeriods()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fiduciary-portal/periods/{id}/lock`

- **Route Name**: `fiduciary-portal.periods.lock`
- **Action**: `Modules\FiduciaryPortal\Http\Controllers\FiduciaryPeriodLockController@lock`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiduciary_portal`, `Modules\FiduciaryPortal\Http\Middleware\EnforceFiduciaryAccessGrant`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FiduciaryPortal\Http\Requests\FiduciaryPeriodLockRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['required', 'string', 'min:3', 'max:500']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\GeneralLedger\Http\Resources\FiscalPeriodResource`
  - `id`: `(string) $this->id`
  - `tenant_id`: `(string) $this->tenant_id`
  - `fiscal_year_id`: `(string) $this->fiscal_year_id`
  - `period_number`: `(int) $this->period_number`
  - `period_name`: `$this->period_name`
  - `start_date`: `$this->start_date?->toDateString()`
  - `end_date`: `$this->end_date?->toDateString()`
  - `status`: `$this->status`
  - `is_fiduciary_locked`: `$this->status === 'locked_by_fiduciary' || $this->fiduciary_locked_at !== null`
  - `fiduciary_locked_at`: `LedgerDateFormat::instant($this->resource->getAttribute('fiduciary_locked_at'))`
  - `fiduciary_locked_by`: `$this->resource->getAttribute('fiduciary_locked_by')`
  - `fiduciary_lock_reason`: `$this->resource->getAttribute('fiduciary_lock_reason')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`, `$this->periodLocks->lockPeriod()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fiduciary-portal/periods/{id}/unlock`

- **Route Name**: `fiduciary-portal.periods.unlock`
- **Action**: `Modules\FiduciaryPortal\Http\Controllers\FiduciaryPeriodLockController@unlock`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiduciary_portal`, `Modules\FiduciaryPortal\Http\Middleware\EnforceFiduciaryAccessGrant`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FiduciaryPortal\Http\Requests\FiduciaryPeriodLockRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['required', 'string', 'min:3', 'max:500']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\GeneralLedger\Http\Resources\FiscalPeriodResource`
  - `id`: `(string) $this->id`
  - `tenant_id`: `(string) $this->tenant_id`
  - `fiscal_year_id`: `(string) $this->fiscal_year_id`
  - `period_number`: `(int) $this->period_number`
  - `period_name`: `$this->period_name`
  - `start_date`: `$this->start_date?->toDateString()`
  - `end_date`: `$this->end_date?->toDateString()`
  - `status`: `$this->status`
  - `is_fiduciary_locked`: `$this->status === 'locked_by_fiduciary' || $this->fiduciary_locked_at !== null`
  - `fiduciary_locked_at`: `LedgerDateFormat::instant($this->resource->getAttribute('fiduciary_locked_at'))`
  - `fiduciary_locked_by`: `$this->resource->getAttribute('fiduciary_locked_by')`
  - `fiduciary_lock_reason`: `$this->resource->getAttribute('fiduciary_lock_reason')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`, `$this->periodLocks->unlockPeriod()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fiduciary-portal/transcodings`

- **Route Name**: `fiduciary-portal.transcodings.index`
- **Action**: `Modules\FiduciaryPortal\Http\Controllers\FiduciaryTranscodingController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiduciary_portal`, `Modules\FiduciaryPortal\Http\Middleware\EnforceFiduciaryAccessGrant`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `studio_system` (default: `'universal'`)
  - `search`
  - `unmapped_only`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($this->transcoding->matrix(tenantId: $tenantId, studioSystem: (string) $request->query('studio_system', 'universal'), search: $request->query('search') ? (string) $request->query('search') : null, unmappedOnly: $request->boolean('unmapped_only')))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`, `$this->transcoding->matrix()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fiduciary-portal/transcodings`

- **Route Name**: `fiduciary-portal.transcodings.store`
- **Action**: `Modules\FiduciaryPortal\Http\Controllers\FiduciaryTranscodingController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiduciary_portal`, `Modules\FiduciaryPortal\Http\Middleware\EnforceFiduciaryAccessGrant`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FiduciaryPortal\Http\Requests\SaveAccountTranscodingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `studio_system`: `['required', 'string', 'max:40']`
    - `source_account_id`: `['required', 'uuid']`
    - `studio_account_code`: `['required', 'string', 'max:60']`
    - `studio_account_name`: `['nullable', 'string', 'max:255']`
    - `studio_vat_code`: `['nullable', 'string', 'max:40']`
    - `studio_cost_center_code`: `['nullable', 'string', 'max:60']`
    - `notes`: `['nullable', 'string', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($rule, __('fiduciary_portal.transcoding_saved'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`, `$this->transcoding->saveRule()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fiduciary-portal/transcodings/bulk`

- **Route Name**: `fiduciary-portal.transcodings.bulk`
- **Action**: `Modules\FiduciaryPortal\Http\Controllers\FiduciaryTranscodingController@bulkUpsert`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiduciary_portal`, `Modules\FiduciaryPortal\Http\Middleware\EnforceFiduciaryAccessGrant`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FiduciaryPortal\Http\Requests\BulkAccountTranscodingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `studio_system`: `['required', 'string', 'max:40']`
    - `items`: `['required', 'array', 'min:1', 'max:1000']`
    - `items.*.source_account_id`: `['required', 'uuid']`
    - `items.*.studio_account_code`: `['required', 'string', 'max:60']`
    - `items.*.studio_account_name`: `['nullable', 'string', 'max:255']`
    - `items.*.studio_vat_code`: `['nullable', 'string', 'max:40']`
    - `items.*.studio_cost_center_code`: `['nullable', 'string', 'max:60']`
    - `items.*.notes`: `['nullable', 'string', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(['saved' => $result['saved']], __('fiduciary_portal.transcoding_bulk_saved'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`, `$this->transcoding->bulkUpsert()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fiduciary-portal/transcodings/seed-defaults`

- **Route Name**: `fiduciary-portal.transcodings.seed-defaults`
- **Action**: `Modules\FiduciaryPortal\Http\Controllers\FiduciaryTranscodingController@seedDefaults`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiduciary_portal`, `Modules\FiduciaryPortal\Http\Middleware\EnforceFiduciaryAccessGrant`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `studio_system` (default: `'universal'`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['created' => $created], __('fiduciary_portal.transcoding_seeded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`, `$this->transcoding->seedDefaults()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/fiduciary-portal/transcodings/{id}`

- **Route Name**: `fiduciary-portal.transcodings.destroy`
- **Action**: `Modules\FiduciaryPortal\Http\Controllers\FiduciaryTranscodingController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiduciary_portal`, `Modules\FiduciaryPortal\Http\Middleware\EnforceFiduciaryAccessGrant`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, __('fiduciary_portal.transcoding_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`, `$this->transcoding->deleteRule()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

