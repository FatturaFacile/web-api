# Modulo: APP V1 MOBILE

Totale endpoint: **29**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/mobile/admin/devices` | `mobile.admin.devices.index` | `App\Http\Controllers\Api\V1\Mobile\MobileDeviceController@adminIndex` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/mobile/admin/payslips` | `mobile.admin.payslips.store` | `App\Http\Controllers\Api\V1\Mobile\MobilePayslipController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/mobile/approvals` | `mobile.approvals.inbox` | `App\Http\Controllers\Api\V1\Mobile\MobileApprovalController@inbox` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/mobile/approvals/{stepId}/decision` | `mobile.approvals.decide` | `App\Http\Controllers\Api\V1\Mobile\MobileApprovalController@decide` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/mobile/auth/pkce/authorize` | `mobile.auth.pkce.authorize` | `App\Http\Controllers\Api\V1\Mobile\MobileAuthController@authorizeRequest` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:login` |
| `POST` | `/api/v1/mobile/auth/pkce/token` | `mobile.auth.pkce.token` | `App\Http\Controllers\Api\V1\Mobile\MobileAuthController@token` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:login` |
| `GET|HEAD` | `/api/v1/mobile/bootstrap` | `mobile.bootstrap` | `App\Http\Controllers\Api\V1\Mobile\MobileBootstrapController` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/mobile/devices` | `mobile.devices.index` | `App\Http\Controllers\Api\V1\Mobile\MobileDeviceController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/mobile/devices` | `mobile.devices.register` | `App\Http\Controllers\Api\V1\Mobile\MobileDeviceController@register` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `PUT` | `/api/v1/mobile/devices/current/biometric` | `mobile.devices.biometric` | `App\Http\Controllers\Api\V1\Mobile\MobileDeviceController@updateBiometric` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/mobile/devices/current/manifest` | `mobile.devices.manifest` | `App\Http\Controllers\Api\V1\Mobile\MobileDeviceController@manifest` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `PUT` | `/api/v1/mobile/devices/current/manifest` | `mobile.devices.manifest.update` | `App\Http\Controllers\Api\V1\Mobile\MobileDeviceController@updateManifest` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `PUT` | `/api/v1/mobile/devices/current/push-token` | `mobile.devices.push-token` | `App\Http\Controllers\Api\V1\Mobile\MobileDeviceController@updatePushToken` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/mobile/devices/current/wipe-ack` | `mobile.devices.wipe-ack` | `App\Http\Controllers\Api\V1\Mobile\MobileDeviceController@wipeAck` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `DELETE` | `/api/v1/mobile/devices/{id}` | `mobile.devices.revoke` | `App\Http\Controllers\Api\V1\Mobile\MobileDeviceController@revoke` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/mobile/payslips` | `mobile.payslips.index` | `App\Http\Controllers\Api\V1\Mobile\MobilePayslipController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/mobile/payslips/{id}/download` | `mobile.payslips.download` | `App\Http\Controllers\Api\V1\Mobile\MobilePayslipController@download` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/mobile/payslips/{id}/read-receipt` | `mobile.payslips.read-receipt` | `App\Http\Controllers\Api\V1\Mobile\MobilePayslipController@readReceipt` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/mobile/receipts/parse` | `mobile.receipts.parse` | `App\Http\Controllers\Api\V1\Mobile\MobileReceiptController@parse` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/mobile/shifts` | `mobile.shifts.index` | `App\Http\Controllers\Api\V1\Mobile\MobileWorkforceController@shifts` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/mobile/shifts` | `mobile.shifts.store` | `App\Http\Controllers\Api\V1\Mobile\MobileWorkforceController@storeShift` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `DELETE` | `/api/v1/mobile/shifts/{id}` | `mobile.shifts.destroy` | `App\Http\Controllers\Api\V1\Mobile\MobileWorkforceController@destroyShift` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/mobile/sync` | `mobile.sync.entities` | `App\Http\Controllers\Api\V1\Mobile\MobileSyncController@entities` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/mobile/sync/{entity}` | `mobile.sync.delta` | `App\Http\Controllers\Api\V1\Mobile\MobileSyncController@delta` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/mobile/tenants` | `mobile.tenants.index` | `App\Http\Controllers\Api\V1\Mobile\MobileTenantController` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/mobile/work-sites` | `mobile.work-sites.index` | `App\Http\Controllers\Api\V1\Mobile\MobileWorkforceController@workSites` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/mobile/work-sites` | `mobile.work-sites.store` | `App\Http\Controllers\Api\V1\Mobile\MobileWorkforceController@storeWorkSite` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `PUT` | `/api/v1/mobile/work-sites/{id}` | `mobile.work-sites.update` | `App\Http\Controllers\Api\V1\Mobile\MobileWorkforceController@updateWorkSite` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `DELETE` | `/api/v1/mobile/work-sites/{id}` | `mobile.work-sites.destroy` | `App\Http\Controllers\Api\V1\Mobile\MobileWorkforceController@destroyWorkSite` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/mobile/admin/devices`

- **Route Name**: `mobile.admin.devices.index`
- **Action**: `App\Http\Controllers\Api\V1\Mobile\MobileDeviceController@adminIndex`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `user_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(MobileDeviceSession::with('user:id,name,email')->when($request->filled('user_id'), fn($q) => $q->where('user_id', $request->query('user_id')))->orderByDesc('last_active_at')->paginate(50))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/mobile/admin/payslips`

- **Route Name**: `mobile.admin.payslips.store`
- **Action**: `App\Http\Controllers\Api\V1\Mobile\MobilePayslipController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `user_id`: `['required', 'uuid', 'exists:users,id']`
  - `document_type`: `['required', 'in:' . implode(',', PayslipDocument::TYPES)]`
  - `period_year`: `['required', 'integer', 'min:2000', 'max:2100']`
  - `period_month`: `['nullable', 'integer', 'between:1,12']`
  - `title`: `['required', 'string', 'max:191']`
  - `country`: `['nullable', 'in:IT,CH']`
  - `file`: `['required', 'file', 'mimes:pdf', 'max:10240']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `successResponse($doc, 'Document published', Response::HTTP_CREATED)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/mobile/approvals`

- **Route Name**: `mobile.approvals.inbox`
- **Action**: `App\Http\Controllers\Api\V1\Mobile\MobileApprovalController@inbox`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($steps->items(), 'Pending approvals', meta: ['current_page' => $steps->currentPage(), 'last_page' => $steps->lastPage(), 'total' => $steps->total()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['instance', 'node']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/mobile/approvals/{stepId}/decision`

- **Route Name**: `mobile.approvals.decide`
- **Action**: `App\Http\Controllers\Api\V1\Mobile\MobileApprovalController@decide`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `stepId`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `decision`: `['required', 'in:approved,rejected']`
  - `comment`: `['nullable', 'string', 'max:1000']`
  - `idempotency_key`: `['nullable', 'string', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse(['step_id' => $step->id, 'status' => $step->status], 'Decision recorded')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($device === null)`
  - Branch: `catch (InvalidArgumentException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/mobile/auth/pkce/authorize`

- **Route Name**: `mobile.auth.pkce.authorize`
- **Action**: `App\Http\Controllers\Api\V1\Mobile\MobileAuthController@authorizeRequest`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:login`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `code_challenge`: `['required', 'string', 'min:43', 'max:128']`
  - `code_challenge_method`: `['required', 'in:S256']`

#### Response Schema (Status: 200, 422)
- **Inline Response**: `successResponse(data: ['code' => $code, 'expires_in' => (int) config('mobile.pkce.code_ttl_seconds')], message: 'Authorization code issued')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->pkce->issueCode()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($login->getStatusCode() !== Response::HTTP_OK)`
  - Branch: `if (empty($body['token']))`
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/mobile/auth/pkce/token`

- **Route Name**: `mobile.auth.pkce.token`
- **Action**: `App\Http\Controllers\Api\V1\Mobile\MobileAuthController@token`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:login`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `code`: `['required', 'string']`
  - `code_verifier`: `['required', 'string', 'min:43', 'max:128']`
  - `device_id`: `['required', 'string', 'max:191']`
  - `device_name`: `['nullable', 'string', 'max:191']`
  - `platform`: `['required', 'in:' . implode(',', config('mobile.platforms'))]`
  - `app_version`: `['nullable', 'string', 'max:30']`
  - `biometric_enrolled`: `['nullable', 'boolean']`
  - `push_token`: `['nullable', 'string']`
  - `push_provider`: `['nullable', 'in:fcm,apns']`

#### Response Schema (Status: 200, 201, 422)
- **Inline Response**: `successResponse(data: ['access_token' => $plain, 'token_type' => 'Bearer', 'expires_at' => $record->expires_at?->toIso8601String(), 'tenant_id' => $grant['tenant_id'], 'device_session_id' => $device->id], message: 'Authenticated successfully', statusCode: Response::HTTP_CREATED)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->pkce->redeem()`, `$this->devices->register()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!$user instanceof User || !$user->is_active)`
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/mobile/bootstrap`

- **Route Name**: `mobile.bootstrap`
- **Action**: `App\Http\Controllers\Api\V1\Mobile\MobileBootstrapController`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($query->handle($request->user(), $tenants->getTenant(), $this->currentDevice($request)), 'Bootstrap payload')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/mobile/devices`

- **Route Name**: `mobile.devices.index`
- **Action**: `App\Http\Controllers\Api\V1\Mobile\MobileDeviceController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(MobileDeviceSession::where('user_id', $request->user()->id)->orderByDesc('last_active_at')->get())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/mobile/devices`

- **Route Name**: `mobile.devices.register`
- **Action**: `App\Http\Controllers\Api\V1\Mobile\MobileDeviceController@register`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `device_id`: `['required', 'string', 'max:191']`
  - `device_name`: `['nullable', 'string', 'max:191']`
  - `platform`: `['required', 'in:' . implode(',', config('mobile.platforms'))]`
  - `app_version`: `['nullable', 'string', 'max:30']`
  - `biometric_enrolled`: `['nullable', 'boolean']`
  - `push_token`: `['nullable', 'string']`
  - `push_provider`: `['nullable', 'in:fcm,apns']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `successResponse($device, 'Device registered', Response::HTTP_CREATED)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->devices->register()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/mobile/devices/current/biometric`

- **Route Name**: `mobile.devices.biometric`
- **Action**: `App\Http\Controllers\Api\V1\Mobile\MobileDeviceController@updateBiometric`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `biometric_enrolled`: `['required', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($device, 'Biometric status updated')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($device === null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/mobile/devices/current/manifest`

- **Route Name**: `mobile.devices.manifest`
- **Action**: `App\Http\Controllers\Api\V1\Mobile\MobileDeviceController@manifest`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($device?->manifests()->get() ?? [])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/mobile/devices/current/manifest`

- **Route Name**: `mobile.devices.manifest.update`
- **Action**: `App\Http\Controllers\Api\V1\Mobile\MobileDeviceController@updateManifest`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `entities`: `['required', 'array', 'min:1']`
  - `entities.*.entity_name`: `['required', 'string', 'max:60']`
  - `entities.*.last_synced_at`: `['nullable', 'date']`
  - `entities.*.record_count`: `['required', 'integer', 'min:0']`
  - `entities.*.storage_bytes`: `['required', 'integer', 'min:0']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($device->manifests()->get(), 'Manifest updated')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($device === null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/mobile/devices/current/push-token`

- **Route Name**: `mobile.devices.push-token`
- **Action**: `App\Http\Controllers\Api\V1\Mobile\MobileDeviceController@updatePushToken`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `push_token`: `['required', 'string']`
  - `push_provider`: `['nullable', 'in:fcm,apns']`
  - `app_version`: `['nullable', 'string', 'max:30']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($action->execute($device, $data['push_token'], $data['push_provider'] ?? null, $data['app_version'] ?? null), 'Push token registered')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($device === null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/mobile/devices/current/wipe-ack`

- **Route Name**: `mobile.devices.wipe-ack`
- **Action**: `App\Http\Controllers\Api\V1\Mobile\MobileDeviceController@wipeAck`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($device === null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/mobile/devices/{id}`

- **Route Name**: `mobile.devices.revoke`
- **Action**: `App\Http\Controllers\Api\V1\Mobile\MobileDeviceController@revoke`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($this->devices->revoke($device, $reason)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->devices->revoke()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($device->user_id !== $request->user()->id)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/mobile/payslips`

- **Route Name**: `mobile.payslips.index`
- **Action**: `App\Http\Controllers\Api\V1\Mobile\MobilePayslipController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `type`: `['nullable', 'in:' . implode(',', PayslipDocument::TYPES)]`
  - `year`: `['nullable', 'integer', 'min:2000', 'max:2100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($docs->items(), meta: ['current_page' => $docs->currentPage(), 'last_page' => $docs->lastPage(), 'total' => $docs->total()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/mobile/payslips/{id}/download`

- **Route Name**: `mobile.payslips.download`
- **Action**: `App\Http\Controllers\Api\V1\Mobile\MobilePayslipController@download`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!Storage::disk('local')->exists($doc->file_path))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/mobile/payslips/{id}/read-receipt`

- **Route Name**: `mobile.payslips.read-receipt`
- **Action**: `App\Http\Controllers\Api\V1\Mobile\MobilePayslipController@readReceipt`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(['id' => $doc->id, 'read_at' => $doc->read_at], 'Read receipt recorded')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/mobile/receipts/parse`

- **Route Name**: `mobile.receipts.parse`
- **Action**: `App\Http\Controllers\Api\V1\Mobile\MobileReceiptController@parse`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `text`: `['required', 'string', 'max:10000']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($parser->parse($data['text']), 'Receipt parsed')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/mobile/shifts`

- **Route Name**: `mobile.shifts.index`
- **Action**: `App\Http\Controllers\Api\V1\Mobile\MobileWorkforceController@shifts`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `from`: `['nullable', 'date']`
  - `to`: `['nullable', 'date', 'after_or_equal:from']`
  - `user_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($shifts)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!empty($params['user_id']) && $params['user_id'] !== $userId)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/mobile/shifts`

- **Route Name**: `mobile.shifts.store`
- **Action**: `App\Http\Controllers\Api\V1\Mobile\MobileWorkforceController@storeShift`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `user_id`: `['required', 'uuid', 'exists:users,id']`
  - `work_site_id`: `['nullable', 'uuid', 'exists:work_sites,id']`
  - `starts_at`: `['required', 'date']`
  - `ends_at`: `['required', 'date', 'after:starts_at']`
  - `shift_type`: `['nullable', 'in:regular,night,on_call,holiday']`
  - `notes`: `['nullable', 'string', 'max:500']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `successResponse($shift->load('workSite:id,name'), 'Shift created', Response::HTTP_CREATED)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'workSite:id,name'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/mobile/shifts/{id}`

- **Route Name**: `mobile.shifts.destroy`
- **Action**: `App\Http\Controllers\Api\V1\Mobile\MobileWorkforceController@destroyShift`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, 'Shift deleted')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/mobile/sync`

- **Route Name**: `mobile.sync.entities`
- **Action**: `App\Http\Controllers\Api\V1\Mobile\MobileSyncController@entities`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['entities' => $allowed, 'page_size' => (int) config('mobile.sync_page_size')])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->sync->entities()`, `$this->sync->isAllowed()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/mobile/sync/{entity}`

- **Route Name**: `mobile.sync.delta`
- **Action**: `App\Http\Controllers\Api\V1\Mobile\MobileSyncController@delta`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `entity`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `updated_since`: `['nullable', 'date']`
  - `cursor`: `['nullable', 'string']`
  - `limit`: `['nullable', 'integer', 'min:1', 'max:500']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($result, 'Delta sync')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->sync->entities()`, `$this->sync->isAllowed()`, `$this->sync->delta()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!array_key_exists($entity, $this->sync->entities()))`
  - Branch: `if (!$this->sync->isAllowed($request->user(), $entity))`
  - Branch: `if (!$result['has_more'] && ($device = $this->currentDevice($request)) !== null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/mobile/tenants`

- **Route Name**: `mobile.tenants.index`
- **Action**: `App\Http\Controllers\Api\V1\Mobile\MobileTenantController`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(data: $this->memberships->tenantsOf($request->user()), message: 'Tenants retrieved')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->memberships->tenantsOf()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/mobile/work-sites`

- **Route Name**: `mobile.work-sites.index`
- **Action**: `App\Http\Controllers\Api\V1\Mobile\MobileWorkforceController@workSites`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(WorkSite::where('is_active', true)->orderBy('name')->get())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/mobile/work-sites`

- **Route Name**: `mobile.work-sites.store`
- **Action**: `App\Http\Controllers\Api\V1\Mobile\MobileWorkforceController@storeWorkSite`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `name`: `['required', 'string', 'max:150']`
  - `latitude`: `['required', 'numeric', 'between:-90,90']`
  - `longitude`: `['required', 'numeric', 'between:-180,180']`
  - `radius_meters`: `['nullable', 'integer', 'min:10', 'max:5000']`
  - `is_active`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `successResponse(WorkSite::create($data), 'Work site created', Response::HTTP_CREATED)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/mobile/work-sites/{id}`

- **Route Name**: `mobile.work-sites.update`
- **Action**: `App\Http\Controllers\Api\V1\Mobile\MobileWorkforceController@updateWorkSite`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `name`: `['sometimes', 'string', 'max:150']`
  - `latitude`: `['sometimes', 'numeric', 'between:-90,90']`
  - `longitude`: `['sometimes', 'numeric', 'between:-180,180']`
  - `radius_meters`: `['sometimes', 'integer', 'min:10', 'max:5000']`
  - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($site->refresh(), 'Work site updated')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/mobile/work-sites/{id}`

- **Route Name**: `mobile.work-sites.destroy`
- **Action**: `App\Http\Controllers\Api\V1\Mobile\MobileWorkforceController@destroyWorkSite`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, 'Work site deleted')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

