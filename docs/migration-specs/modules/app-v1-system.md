# Modulo: APP V1 SYSTEM

Totale endpoint: **9**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/system/backups` | `system.backups.index` | `App\Http\Controllers\Api\V1\System\TenantBackupController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `POST` | `/api/v1/system/backups` | `system.backups.store` | `App\Http\Controllers\Api\V1\System\TenantBackupController@store` | `api, Illuminate\Routing\Middleware\ThrottleRequests:sensitive-system, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `POST` | `/api/v1/system/backups/restore-upload` | `system.backups.restore-upload` | `App\Http\Controllers\Api\V1\System\TenantBackupController@restoreUpload` | `api, Illuminate\Routing\Middleware\ThrottleRequests:sensitive-system, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `GET|HEAD` | `/api/v1/system/backups/status` | `system.backups.status` | `App\Http\Controllers\Api\V1\System\TenantBackupController@status` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `GET|HEAD` | `/api/v1/system/backups/{id}` | `system.backups.show` | `App\Http\Controllers\Api\V1\System\TenantBackupController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `DELETE` | `/api/v1/system/backups/{id}` | `system.backups.destroy` | `App\Http\Controllers\Api\V1\System\TenantBackupController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `GET|HEAD` | `/api/v1/system/backups/{id}/download` | `system.backups.download` | `App\Http\Controllers\Api\V1\System\TenantBackupController@download` | `api, Illuminate\Routing\Middleware\ThrottleRequests:sensitive-system, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `POST` | `/api/v1/system/backups/{id}/restore` | `system.backups.restore` | `App\Http\Controllers\Api\V1\System\TenantBackupController@restore` | `api, Illuminate\Routing\Middleware\ThrottleRequests:sensitive-system, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `GET|HEAD` | `/api/v1/system/bootstrap-support` | `system.bootstrap-support` | `App\Http\Controllers\Api\V1\System\BootstrapSupportUserController` | `api, Illuminate\Routing\Middleware\ThrottleRequests:5,1` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/system/backups`

- **Route Name**: `system.backups.index`
- **Action**: `App\Http\Controllers\Api\V1\System\TenantBackupController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `per_page` (default: `1000`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `App\Http\Resources\TenantBackupResource`
  - `id`: `$this->id`
  - `filename`: `$this->filename`
  - `status`: `$this->status`
  - `file_size_bytes`: `$this->file_size_bytes`
  - `error_message`: `$this->error_message`
  - `requested_by`: `$this->user_id`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `download_url`: `$this->isCompleted() ? route('system.backups.download', ['id' => $this->id]) : null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/system/backups`

- **Route Name**: `system.backups.store`
- **Action**: `App\Http\Controllers\Api\V1\System\TenantBackupController@store`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:sensitive-system`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `App\Http\Resources\TenantBackupResource`
  - `id`: `$this->id`
  - `filename`: `$this->filename`
  - `status`: `$this->status`
  - `file_size_bytes`: `$this->file_size_bytes`
  - `error_message`: `$this->error_message`
  - `requested_by`: `$this->user_id`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `download_url`: `$this->isCompleted() ? route('system.backups.download', ['id' => $this->id]) : null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->backups->create()`, `$this->tenantContext->getTenant()`
- **Eventi / Job**: `GenerateTenantBackupJob`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/system/backups/restore-upload`

- **Route Name**: `system.backups.restore-upload`
- **Action**: `App\Http\Controllers\Api\V1\System\TenantBackupController@restoreUpload`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:sensitive-system`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\System\RestoreUploadRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `file`: `['required', 'file', 'max:25600', 'extensions:zip']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($summary, __('backup.messages.restored'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->restores->restoreArchive()`, `$this->tenantContext->getTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (InvalidBackupArchiveException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/system/backups/status`

- **Route Name**: `system.backups.status`
- **Action**: `App\Http\Controllers\Api\V1\System\TenantBackupController@status`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(app(BackupStatusService::class)->forTenant(), __('backup.messages.retrieved'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/system/backups/{id}`

- **Route Name**: `system.backups.show`
- **Action**: `App\Http\Controllers\Api\V1\System\TenantBackupController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `App\Http\Resources\TenantBackupResource`
  - `id`: `$this->id`
  - `filename`: `$this->filename`
  - `status`: `$this->status`
  - `file_size_bytes`: `$this->file_size_bytes`
  - `error_message`: `$this->error_message`
  - `requested_by`: `$this->user_id`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `download_url`: `$this->isCompleted() ? route('system.backups.download', ['id' => $this->id]) : null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/system/backups/{id}`

- **Route Name**: `system.backups.destroy`
- **Action**: `App\Http\Controllers\Api\V1\System\TenantBackupController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, __('backup.messages.deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->backups->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($backup->status === TenantBackup::PROCESSING)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/system/backups/{id}/download`

- **Route Name**: `system.backups.download`
- **Action**: `App\Http\Controllers\Api\V1\System\TenantBackupController@download`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:sensitive-system`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!$backup->isCompleted())`
  - Branch: `if (!Storage::disk($backup->disk)->exists($backup->storagePath()))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/system/backups/{id}/restore`

- **Route Name**: `system.backups.restore`
- **Action**: `App\Http\Controllers\Api\V1\System\TenantBackupController@restore`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:sensitive-system`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($summary, __('backup.messages.restored'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->restores->restoreBackup()`, `$this->tenantContext->getTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!$backup->isCompleted())`
  - Branch: `catch (InvalidBackupArchiveException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/system/bootstrap-support`

- **Route Name**: `system.bootstrap-support`
- **Action**: `App\Http\Controllers\Api\V1\System\BootstrapSupportUserController`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:5,1`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 201, 403)
- **Inline Response**: `successResponse(data: ['created' => $result->created, 'email' => $result->user->email, 'email_dispatched' => $result->emailDispatched, 'user' => ['id' => $result->user->id, 'name' => $result->user->name, 'email' => $result->user->email, 'is_active' => $result->user->is_active]], message: $result->message, statusCode: $result->created ? Response::HTTP_CREATED : Response::HTTP_OK)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->bootstrapSupportUser->execute()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!is_string($secret) || $secret === '' || !is_string($provided) || !hash_equals($secret, $provided))`
  - Branch: `catch (Throwable)`
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

