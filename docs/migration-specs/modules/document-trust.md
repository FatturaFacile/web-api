# Modulo: DOCUMENT TRUST

Totale endpoint: **31**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `POST` | `/api/v1/document-trust/preservation` | `document-trust.preserve` | `Modules\DocumentTrust\Http\Controllers\DocumentTrustController@preserve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:document_trust` |
| `GET|HEAD` | `/api/v1/document-trust/preservation` | `document-trust.preservation` | `Modules\DocumentTrust\Http\Controllers\DocumentTrustController@preservationRecords` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:document_trust` |
| `GET|HEAD` | `/api/v1/document-trust/preservation-access-logs` | `document-trust.preservation-access-logs.index` | `Modules\DocumentTrust\Http\Controllers\PreservationController@accessLogs` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:document_trust` |
| `GET|HEAD` | `/api/v1/document-trust/preservation-disposal-candidates` | `document-trust.preservation-disposal.candidates` | `Modules\DocumentTrust\Http\Controllers\PreservationDisposalController@candidates` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:document_trust` |
| `GET|HEAD` | `/api/v1/document-trust/preservation-disposal-proposals` | `document-trust.preservation-disposal.proposals` | `Modules\DocumentTrust\Http\Controllers\PreservationDisposalController@proposals` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:document_trust` |
| `POST` | `/api/v1/document-trust/preservation-disposal-proposals` | `document-trust.preservation-disposal.propose` | `Modules\DocumentTrust\Http\Controllers\PreservationDisposalController@propose` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:document_trust` |
| `POST` | `/api/v1/document-trust/preservation-disposal-proposals/{id}/approve` | `document-trust.preservation-disposal.approve` | `Modules\DocumentTrust\Http\Controllers\PreservationDisposalController@approve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:document_trust` |
| `POST` | `/api/v1/document-trust/preservation-disposal-proposals/{id}/execute` | `document-trust.preservation-disposal.execute` | `Modules\DocumentTrust\Http\Controllers\PreservationDisposalController@execute` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:document_trust` |
| `POST` | `/api/v1/document-trust/preservation-disposal-proposals/{id}/reject` | `document-trust.preservation-disposal.reject` | `Modules\DocumentTrust\Http\Controllers\PreservationDisposalController@reject` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:document_trust` |
| `GET|HEAD` | `/api/v1/document-trust/preservation-disposals` | `document-trust.preservation-disposal.index` | `Modules\DocumentTrust\Http\Controllers\PreservationDisposalController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:document_trust` |
| `GET|HEAD` | `/api/v1/document-trust/preservation-items` | `document-trust.preservation-items.search` | `Modules\DocumentTrust\Http\Controllers\PreservationController@search` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:document_trust` |
| `GET|HEAD` | `/api/v1/document-trust/preservation-packages` | `document-trust.preservation-packages.index` | `Modules\DocumentTrust\Http\Controllers\PreservationController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:document_trust` |
| `POST` | `/api/v1/document-trust/preservation-packages` | `document-trust.preservation-packages.store` | `Modules\DocumentTrust\Http\Controllers\PreservationController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:document_trust` |
| `GET|HEAD` | `/api/v1/document-trust/preservation-packages/{id}` | `document-trust.preservation-packages.show` | `Modules\DocumentTrust\Http\Controllers\PreservationController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:document_trust` |
| `DELETE` | `/api/v1/document-trust/preservation-packages/{id}` | `document-trust.preservation-packages.destroy` | `Modules\DocumentTrust\Http\Controllers\PreservationController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:document_trust` |
| `POST` | `/api/v1/document-trust/preservation-packages/{id}/close` | `document-trust.preservation-packages.close` | `Modules\DocumentTrust\Http\Controllers\PreservationController@close` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:document_trust` |
| `GET|HEAD` | `/api/v1/document-trust/preservation-packages/{id}/export` | `document-trust.preservation-packages.export` | `Modules\DocumentTrust\Http\Controllers\PreservationController@export` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:document_trust` |
| `POST` | `/api/v1/document-trust/preservation-packages/{id}/items` | `document-trust.preservation-packages.items.store` | `Modules\DocumentTrust\Http\Controllers\PreservationController@addItem` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:document_trust` |
| `DELETE` | `/api/v1/document-trust/preservation-packages/{id}/items/{itemId}` | `document-trust.preservation-packages.items.destroy` | `Modules\DocumentTrust\Http\Controllers\PreservationController@removeItem` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:document_trust` |
| `POST` | `/api/v1/document-trust/preservation-packages/{id}/legal-hold` | `document-trust.preservation-packages.hold.place` | `Modules\DocumentTrust\Http\Controllers\PreservationDisposalController@placeHold` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:document_trust` |
| `DELETE` | `/api/v1/document-trust/preservation-packages/{id}/legal-hold` | `document-trust.preservation-packages.hold.release` | `Modules\DocumentTrust\Http\Controllers\PreservationDisposalController@releaseHold` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:document_trust` |
| `POST` | `/api/v1/document-trust/preservation-packages/{id}/verify` | `document-trust.preservation-packages.verify` | `Modules\DocumentTrust\Http\Controllers\PreservationController@verify` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:document_trust` |
| `POST` | `/api/v1/document-trust/preservation-seal/journal-book` | `document-trust.preservation-seal.journal-book` | `Modules\DocumentTrust\Http\Controllers\PreservationSealController@journalBook` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:document_trust, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `POST` | `/api/v1/document-trust/preservation-seal/payslips` | `document-trust.preservation-seal.payslips` | `Modules\DocumentTrust\Http\Controllers\PreservationSealController@payslips` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:document_trust, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll` |
| `GET|HEAD` | `/api/v1/document-trust/preservation-settings` | `document-trust.preservation-settings.show` | `Modules\DocumentTrust\Http\Controllers\PreservationController@settings` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:document_trust` |
| `PUT` | `/api/v1/document-trust/preservation-settings` | `document-trust.preservation-settings.update` | `Modules\DocumentTrust\Http\Controllers\PreservationController@updateSettings` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:document_trust` |
| `GET|HEAD` | `/api/v1/document-trust/settings` | `document-trust.settings.show` | `Modules\DocumentTrust\Http\Controllers\DocumentTrustController@settings` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:integrations` |
| `PUT` | `/api/v1/document-trust/settings` | `document-trust.settings.update` | `Modules\DocumentTrust\Http\Controllers\DocumentTrustController@updateSettings` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:integrations` |
| `POST` | `/api/v1/document-trust/signatures` | `document-trust.sign` | `Modules\DocumentTrust\Http\Controllers\DocumentTrustController@sign` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:document_trust` |
| `GET|HEAD` | `/api/v1/document-trust/signatures` | `document-trust.signatures` | `Modules\DocumentTrust\Http\Controllers\DocumentTrustController@signatures` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:document_trust` |
| `POST` | `/api/v1/document-trust/signatures/{id}/verify` | `document-trust.verify` | `Modules\DocumentTrust\Http\Controllers\DocumentTrustController@verify` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:document_trust` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `POST /api/v1/document-trust/preservation`

- **Route Name**: `document-trust.preserve`
- **Action**: `Modules\DocumentTrust\Http\Controllers\DocumentTrustController@preserve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:document_trust`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->trust->preserve()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/document-trust/preservation`

- **Route Name**: `document-trust.preservation`
- **Action**: `Modules\DocumentTrust\Http\Controllers\DocumentTrustController@preservationRecords`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:document_trust`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `document_id`: `['required', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($page->items(), 'Preservation records retrieved', meta: ['current_page' => $page->currentPage(), 'last_page' => $page->lastPage(), 'per_page' => $page->perPage(), 'total' => $page->total()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/document-trust/preservation-access-logs`

- **Route Name**: `document-trust.preservation-access-logs.index`
- **Action**: `Modules\DocumentTrust\Http\Controllers\PreservationController@accessLogs`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:document_trust`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `package_id`: `['nullable', 'uuid']`
  - `action`: `['nullable', 'string', 'max:30']`
  - `per_page`: `['nullable', 'integer', 'min:1', 'max:200']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($page->getCollection()->map(fn(PreservationAccessLog $log): array => ['id' => (string) $log->id, 'package_id' => $log->package_id, 'user_id' => $log->user_id, 'action' => $log->action, 'ip_address' => $log->ip_address, 'details' => $log->details, 'created_at' => $log->created_at->toIso8601String()])->all(), 'Access log retrieved', meta: ['current_page' => $page->currentPage(), 'last_page' => $page->lastPage(), 'per_page' => $page->perPage(), 'total' => $page->total()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/document-trust/preservation-disposal-candidates`

- **Route Name**: `document-trust.preservation-disposal.candidates`
- **Action**: `Modules\DocumentTrust\Http\Controllers\PreservationDisposalController@candidates`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:document_trust`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `only_eligible`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($this->disposals->candidates($request->boolean('only_eligible'))->map(fn(array $row): array => ['package_id' => (string) $row['package']->id, 'name' => $row['package']->name, 'document_class' => $row['package']->document_class, 'items_count' => (int) $row['package']->items_count, 'closed_at' => $row['package']->closed_at?->toIso8601String(), 'retention_until' => $row['package']->retention_until?->toDateString(), 'expiry_date' => $row['assessment']['expiry_date']->toDateString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->disposals->candidates()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/document-trust/preservation-disposal-proposals`

- **Route Name**: `document-trust.preservation-disposal.proposals`
- **Action**: `Modules\DocumentTrust\Http\Controllers\PreservationDisposalController@proposals`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:document_trust`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `status`: `['nullable', 'in:pending,approved,rejected,executed']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(PreservationDisposalProposal::when($status, fn($query, string $value) => $query->where('status', $value))->latest('proposed_at')->get()->map(fn(PreservationDisposalProposal $proposal): array => $this->proposal($proposal))->all(), 'Disposal proposals retrieved')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/document-trust/preservation-disposal-proposals`

- **Route Name**: `document-trust.preservation-disposal.propose`
- **Action**: `Modules\DocumentTrust\Http\Controllers\PreservationDisposalController@propose`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:document_trust`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `package_id`: `['required', 'uuid']`
  - `note`: `['nullable', 'string', 'max:500']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **Inline Response**: `successResponse($this->proposal($this->disposals->propose($package, $data['note'] ?? null, $request->user())), 'Disposal proposed', Response::HTTP_CREATED))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->disposals->propose()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/document-trust/preservation-disposal-proposals/{id}/approve`

- **Route Name**: `document-trust.preservation-disposal.approve`
- **Action**: `Modules\DocumentTrust\Http\Controllers\PreservationDisposalController@approve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:document_trust`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `note`: `['nullable', 'string', 'max:500']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($this->proposal($this->disposals->approve($proposal, $note, $request->user())), 'Disposal approved'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->disposals->approve()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/document-trust/preservation-disposal-proposals/{id}/execute`

- **Route Name**: `document-trust.preservation-disposal.execute`
- **Action**: `Modules\DocumentTrust\Http\Controllers\PreservationDisposalController@execute`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:document_trust`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($this->disposal($this->disposals->execute($proposal, $request->user())), 'Disposal executed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->disposals->execute()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/document-trust/preservation-disposal-proposals/{id}/reject`

- **Route Name**: `document-trust.preservation-disposal.reject`
- **Action**: `Modules\DocumentTrust\Http\Controllers\PreservationDisposalController@reject`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:document_trust`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `note`: `['nullable', 'string', 'max:500']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($this->proposal($this->disposals->reject($proposal, $note, $request->user())), 'Disposal rejected'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->disposals->reject()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/document-trust/preservation-disposals`

- **Route Name**: `document-trust.preservation-disposal.index`
- **Action**: `Modules\DocumentTrust\Http\Controllers\PreservationDisposalController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:document_trust`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(PreservationDisposal::latest('executed_at')->get()->map(fn(PreservationDisposal $disposal): array => $this->disposal($disposal))->all(), 'Disposal records retrieved')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/document-trust/preservation-items`

- **Route Name**: `document-trust.preservation-items.search`
- **Action**: `Modules\DocumentTrust\Http\Controllers\PreservationController@search`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:document_trust`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `document_class`: `['nullable', Rule::in(PreservationDocumentClass::values())]`
  - `package_id`: `['nullable', 'uuid']`
  - `number`: `['nullable', 'string', 'max:100']`
  - `counterpart`: `['nullable', 'string', 'max:255']`
  - `vat_number`: `['nullable', 'string', 'max:40']`
  - `date_from`: `['nullable', 'date_format:Y-m-d']`
  - `date_to`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:date_from']`
  - `sha256`: `['nullable', 'string', 'size:64']`
  - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\DocumentTrust\Http\Resources\PreservationItemResource`
  - `id`: `(string) $this->id`
  - `package_id`: `(string) $this->package_id`
  - `package_status`: `$this->resource->relationLoaded('package') ? $this->resource->package->status : null`
  - `sequence`: `(int) $this->sequence`
  - `document_class`: `$this->document_class`
  - `file_name`: `$this->file_name`
  - `mime_type`: `$this->mime_type`
  - `size`: `(int) $this->size`
  - `sha256`: `$this->sha256`
  - `document_type`: `$this->document_type`
  - `document_date`: `$this->document_date?->toDateString()`
  - `document_number`: `$this->document_number`
  - `counterpart_name`: `$this->counterpart_name`
  - `counterpart_vat_number`: `$this->counterpart_vat_number`
  - `own_vat_number`: `$this->own_vat_number`
  - `source_type`: `$this->source_type`
  - `source_id`: `(string) $this->source_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->logger->record()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/document-trust/preservation-packages`

- **Route Name**: `document-trust.preservation-packages.index`
- **Action**: `Modules\DocumentTrust\Http\Controllers\PreservationController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:document_trust`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `document_class`: `['nullable', Rule::in(PreservationDocumentClass::values())]`
  - `status`: `['nullable', Rule::in([PreservationPackage::Open, PreservationPackage::Closed])]`
  - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\DocumentTrust\Http\Resources\PreservationPackageResource`
  - `id`: `(string) $this->id`
  - `name`: `$this->name`
  - `document_class`: `$this->document_class`
  - `status`: `$this->status`
  - `period_from`: `$this->period_from?->toDateString()`
  - `period_to`: `$this->period_to?->toDateString()`
  - `items_count`: `(int) $this->items_count`
  - `total_bytes`: `(int) $this->total_bytes`
  - `retention_years`: `$this->retention_years`
  - `retention_source`: `$this->retention_source`
  - `retention_until`: `$this->retention_until?->toDateString()`
  - `package_hash`: `$this->package_hash`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `timestamp_provider`: `$this->timestamp_provider`
  - `timestamp_token`: `$this->timestamp_token`
  - `timestamp_qualified`: `(bool) $this->timestamp_qualified`
  - `timestamped_at`: `$this->timestamped_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `disposed_at`: `$this->resource->relationLoaded('disposal') ? $this->resource->disposal?->executed_at?->toIso8601String() : null`
  - `last_verification`: `$verification instanceof PreservationVerification ? new PreservationVerificationResource($verification) : null`
  - **Nested Resource `Modules\DocumentTrust\Http\Resources\PreservationVerificationResource`**:
    - `id`: `(string) $this->id`
    - `package_id`: `(string) $this->package_id`
    - `result`: `$this->result`
    - `trigger`: `$this->trigger`
    - `manifest_ok`: `(bool) $this->manifest_ok`
    - `checked_items`: `(int) $this->checked_items`
    - `failed_items`: `(int) $this->failed_items`
    - `failures`: `$this->failures ?? []`
    - `verified_at`: `$this->verified_at->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->logger->record()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/document-trust/preservation-packages`

- **Route Name**: `document-trust.preservation-packages.store`
- **Action**: `Modules\DocumentTrust\Http\Controllers\PreservationController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:document_trust`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `document_class`: `['required', Rule::in(PreservationDocumentClass::values())]`
  - `name`: `['required', 'string', 'max:200']`
  - `period_from`: `['nullable', 'date_format:Y-m-d']`
  - `period_to`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:period_from']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\DocumentTrust\Http\Resources\PreservationPackageResource`
  - `id`: `(string) $this->id`
  - `name`: `$this->name`
  - `document_class`: `$this->document_class`
  - `status`: `$this->status`
  - `period_from`: `$this->period_from?->toDateString()`
  - `period_to`: `$this->period_to?->toDateString()`
  - `items_count`: `(int) $this->items_count`
  - `total_bytes`: `(int) $this->total_bytes`
  - `retention_years`: `$this->retention_years`
  - `retention_source`: `$this->retention_source`
  - `retention_until`: `$this->retention_until?->toDateString()`
  - `package_hash`: `$this->package_hash`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `timestamp_provider`: `$this->timestamp_provider`
  - `timestamp_token`: `$this->timestamp_token`
  - `timestamp_qualified`: `(bool) $this->timestamp_qualified`
  - `timestamped_at`: `$this->timestamped_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `disposed_at`: `$this->resource->relationLoaded('disposal') ? $this->resource->disposal?->executed_at?->toIso8601String() : null`
  - `last_verification`: `$verification instanceof PreservationVerification ? new PreservationVerificationResource($verification) : null`
  - **Nested Resource `Modules\DocumentTrust\Http\Resources\PreservationVerificationResource`**:
    - `id`: `(string) $this->id`
    - `package_id`: `(string) $this->package_id`
    - `result`: `$this->result`
    - `trigger`: `$this->trigger`
    - `manifest_ok`: `(bool) $this->manifest_ok`
    - `checked_items`: `(int) $this->checked_items`
    - `failed_items`: `(int) $this->failed_items`
    - `failures`: `$this->failures ?? []`
    - `verified_at`: `$this->verified_at->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->packages->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/document-trust/preservation-packages/{id}`

- **Route Name**: `document-trust.preservation-packages.show`
- **Action**: `Modules\DocumentTrust\Http\Controllers\PreservationController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:document_trust`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\DocumentTrust\Http\Resources\PreservationItemResource`
  - `id`: `(string) $this->id`
  - `package_id`: `(string) $this->package_id`
  - `package_status`: `$this->resource->relationLoaded('package') ? $this->resource->package->status : null`
  - `sequence`: `(int) $this->sequence`
  - `document_class`: `$this->document_class`
  - `file_name`: `$this->file_name`
  - `mime_type`: `$this->mime_type`
  - `size`: `(int) $this->size`
  - `sha256`: `$this->sha256`
  - `document_type`: `$this->document_type`
  - `document_date`: `$this->document_date?->toDateString()`
  - `document_number`: `$this->document_number`
  - `counterpart_name`: `$this->counterpart_name`
  - `counterpart_vat_number`: `$this->counterpart_vat_number`
  - `own_vat_number`: `$this->own_vat_number`
  - `source_type`: `$this->source_type`
  - `source_id`: `(string) $this->source_id`
- **JsonResource**: `Modules\DocumentTrust\Http\Resources\PreservationVerificationResource`
  - `id`: `(string) $this->id`
  - `package_id`: `(string) $this->package_id`
  - `result`: `$this->result`
  - `trigger`: `$this->trigger`
  - `manifest_ok`: `(bool) $this->manifest_ok`
  - `checked_items`: `(int) $this->checked_items`
  - `failed_items`: `(int) $this->failed_items`
  - `failures`: `$this->failures ?? []`
  - `verified_at`: `$this->verified_at->toIso8601String()`
- **JsonResource**: `Modules\DocumentTrust\Http\Resources\PreservationPackageResource`
  - `id`: `(string) $this->id`
  - `name`: `$this->name`
  - `document_class`: `$this->document_class`
  - `status`: `$this->status`
  - `period_from`: `$this->period_from?->toDateString()`
  - `period_to`: `$this->period_to?->toDateString()`
  - `items_count`: `(int) $this->items_count`
  - `total_bytes`: `(int) $this->total_bytes`
  - `retention_years`: `$this->retention_years`
  - `retention_source`: `$this->retention_source`
  - `retention_until`: `$this->retention_until?->toDateString()`
  - `package_hash`: `$this->package_hash`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `timestamp_provider`: `$this->timestamp_provider`
  - `timestamp_token`: `$this->timestamp_token`
  - `timestamp_qualified`: `(bool) $this->timestamp_qualified`
  - `timestamped_at`: `$this->timestamped_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `disposed_at`: `$this->resource->relationLoaded('disposal') ? $this->resource->disposal?->executed_at?->toIso8601String() : null`
  - `last_verification`: `$verification instanceof PreservationVerification ? new PreservationVerificationResource($verification) : null`
  - **Nested Resource `Modules\DocumentTrust\Http\Resources\PreservationVerificationResource`**:
    - `id`: `(string) $this->id`
    - `package_id`: `(string) $this->package_id`
    - `result`: `$this->result`
    - `trigger`: `$this->trigger`
    - `manifest_ok`: `(bool) $this->manifest_ok`
    - `checked_items`: `(int) $this->checked_items`
    - `failed_items`: `(int) $this->failed_items`
    - `failures`: `$this->failures ?? []`
    - `verified_at`: `$this->verified_at->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->logger->record()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/document-trust/preservation-packages/{id}`

- **Route Name**: `document-trust.preservation-packages.destroy`
- **Action**: `Modules\DocumentTrust\Http\Controllers\PreservationController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:document_trust`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, 'Preservation package deleted')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->packages->removeItem()`, `$this->logger->record()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/document-trust/preservation-packages/{id}/close`

- **Route Name**: `document-trust.preservation-packages.close`
- **Action**: `Modules\DocumentTrust\Http\Controllers\PreservationController@close`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:document_trust`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\DocumentTrust\Http\Resources\PreservationPackageResource`
  - `id`: `(string) $this->id`
  - `name`: `$this->name`
  - `document_class`: `$this->document_class`
  - `status`: `$this->status`
  - `period_from`: `$this->period_from?->toDateString()`
  - `period_to`: `$this->period_to?->toDateString()`
  - `items_count`: `(int) $this->items_count`
  - `total_bytes`: `(int) $this->total_bytes`
  - `retention_years`: `$this->retention_years`
  - `retention_source`: `$this->retention_source`
  - `retention_until`: `$this->retention_until?->toDateString()`
  - `package_hash`: `$this->package_hash`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `timestamp_provider`: `$this->timestamp_provider`
  - `timestamp_token`: `$this->timestamp_token`
  - `timestamp_qualified`: `(bool) $this->timestamp_qualified`
  - `timestamped_at`: `$this->timestamped_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `disposed_at`: `$this->resource->relationLoaded('disposal') ? $this->resource->disposal?->executed_at?->toIso8601String() : null`
  - `last_verification`: `$verification instanceof PreservationVerification ? new PreservationVerificationResource($verification) : null`
  - **Nested Resource `Modules\DocumentTrust\Http\Resources\PreservationVerificationResource`**:
    - `id`: `(string) $this->id`
    - `package_id`: `(string) $this->package_id`
    - `result`: `$this->result`
    - `trigger`: `$this->trigger`
    - `manifest_ok`: `(bool) $this->manifest_ok`
    - `checked_items`: `(int) $this->checked_items`
    - `failed_items`: `(int) $this->failed_items`
    - `failures`: `$this->failures ?? []`
    - `verified_at`: `$this->verified_at->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->packages->close()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/document-trust/preservation-packages/{id}/export`

- **Route Name**: `document-trust.preservation-packages.export`
- **Action**: `Modules\DocumentTrust\Http\Controllers\PreservationController@export`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:document_trust`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->packages->export()`, `$this->logger->record()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (str_contains($exception->getMessage(), 'integrity'))`
  - Branch: `catch (DocumentTrustException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/document-trust/preservation-packages/{id}/items`

- **Route Name**: `document-trust.preservation-packages.items.store`
- **Action**: `Modules\DocumentTrust\Http\Controllers\PreservationController@addItem`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:document_trust`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `source_id`: `['required', 'uuid']`
  - `document_date`: `['nullable', 'date_format:Y-m-d']`
  - `document_number`: `['nullable', 'string', 'max:100']`
  - `counterpart_name`: `['nullable', 'string', 'max:255']`
  - `counterpart_vat_number`: `['nullable', 'string', 'max:40']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\DocumentTrust\Http\Resources\PreservationItemResource`
  - `id`: `(string) $this->id`
  - `package_id`: `(string) $this->package_id`
  - `package_status`: `$this->resource->relationLoaded('package') ? $this->resource->package->status : null`
  - `sequence`: `(int) $this->sequence`
  - `document_class`: `$this->document_class`
  - `file_name`: `$this->file_name`
  - `mime_type`: `$this->mime_type`
  - `size`: `(int) $this->size`
  - `sha256`: `$this->sha256`
  - `document_type`: `$this->document_type`
  - `document_date`: `$this->document_date?->toDateString()`
  - `document_number`: `$this->document_number`
  - `counterpart_name`: `$this->counterpart_name`
  - `counterpart_vat_number`: `$this->counterpart_vat_number`
  - `own_vat_number`: `$this->own_vat_number`
  - `source_type`: `$this->source_type`
  - `source_id`: `(string) $this->source_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->packages->addItem()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/document-trust/preservation-packages/{id}/items/{itemId}`

- **Route Name**: `document-trust.preservation-packages.items.destroy`
- **Action**: `Modules\DocumentTrust\Http\Controllers\PreservationController@removeItem`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:document_trust`

#### Parametri di Route e Query String
- **Route Params**: `id`, `itemId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, 'File removed from the package')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->packages->removeItem()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/document-trust/preservation-packages/{id}/legal-hold`

- **Route Name**: `document-trust.preservation-packages.hold.place`
- **Action**: `Modules\DocumentTrust\Http\Controllers\PreservationDisposalController@placeHold`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:document_trust`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `reason`: `['required', 'string', 'max:500']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **Inline Response**: `successResponse($this->disposals->placeHold($package, $data['reason'], $request->user()), 'Legal hold placed', Response::HTTP_CREATED))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->disposals->placeHold()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/document-trust/preservation-packages/{id}/legal-hold`

- **Route Name**: `document-trust.preservation-packages.hold.release`
- **Action**: `Modules\DocumentTrust\Http\Controllers\PreservationDisposalController@releaseHold`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:document_trust`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(['released' => $this->disposals->releaseHold(PreservationPackage::findOrFail($id), $request->user())], 'Legal hold released')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->disposals->releaseHold()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/document-trust/preservation-packages/{id}/verify`

- **Route Name**: `document-trust.preservation-packages.verify`
- **Action**: `Modules\DocumentTrust\Http\Controllers\PreservationController@verify`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:document_trust`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\DocumentTrust\Http\Resources\PreservationVerificationResource`
  - `id`: `(string) $this->id`
  - `package_id`: `(string) $this->package_id`
  - `result`: `$this->result`
  - `trigger`: `$this->trigger`
  - `manifest_ok`: `(bool) $this->manifest_ok`
  - `checked_items`: `(int) $this->checked_items`
  - `failed_items`: `(int) $this->failed_items`
  - `failures`: `$this->failures ?? []`
  - `verified_at`: `$this->verified_at->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->packages->verify()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/document-trust/preservation-seal/journal-book`

- **Route Name**: `document-trust.preservation-seal.journal-book`
- **Action**: `Modules\DocumentTrust\Http\Controllers\PreservationSealController@journalBook`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:document_trust`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `fiscal_year_id`: `['required', 'uuid']`
  - `from`: `['nullable', 'date_format:Y-m-d']`
  - `to`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:from']`
  - `folder_id`: `['nullable', 'uuid', Rule::exists('dms_folders', 'id')->where('tenant_id', $tenantContext->getTenantId())->whereNull('deleted_at')]`
  - `package_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->seal->journalBook()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/document-trust/preservation-seal/payslips`

- **Route Name**: `document-trust.preservation-seal.payslips`
- **Action**: `Modules\DocumentTrust\Http\Controllers\PreservationSealController@payslips`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:document_trust`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payroll`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `year`: `['required', 'integer', 'between:2000,2100']`
  - `month`: `['required', 'integer', 'between:1,12']`
  - `folder_id`: `['nullable', 'uuid', Rule::exists('dms_folders', 'id')->where('tenant_id', $tenantContext->getTenantId())->whereNull('deleted_at')]`
  - `package_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->seal->payslips()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/document-trust/preservation-settings`

- **Route Name**: `document-trust.preservation-settings.show`
- **Action**: `Modules\DocumentTrust\Http\Controllers\PreservationController@settings`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:document_trust`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($this->retention->overview(), 'Preservation settings retrieved')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->retention->overview()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/document-trust/preservation-settings`

- **Route Name**: `document-trust.preservation-settings.update`
- **Action**: `Modules\DocumentTrust\Http\Controllers\PreservationController@updateSettings`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:document_trust`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `timestamp`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `retention_years`: `['nullable', 'array']`
  - `retention_years.*`: `['integer', 'min:1', 'max:100']`
  - `confirmed_by_accountant`: `['nullable', 'boolean']`
  - `notes`: `['nullable', 'string', 'max:1000']`
  - `timestamp`: `['nullable', 'array']`
  - `timestamp.tsa_url`: `['nullable', 'string', 'max:2048', new PublicHttpUrl(['https'])]`
  - `timestamp.tsa_username`: `['nullable', 'string', 'max:255']`
  - `timestamp.tsa_password`: `['nullable', 'string', 'max:255']`
  - `timestamp.tsa_provider_name`: `['nullable', 'string', 'max:120']`
  - `timestamp.tsa_declared_qualified`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($this->retention->overview(), 'Preservation settings saved')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->retention->updateTimestamp()`, `$this->logger->record()`, `$this->retention->update()`, `$this->retention->overview()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (isset($data['timestamp']))`
  - Branch: `if ($unknown !== [])`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/document-trust/settings`

- **Route Name**: `document-trust.settings.show`
- **Action**: `Modules\DocumentTrust\Http\Controllers\DocumentTrustController@settings`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:integrations`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($settings, 'Signing settings retrieved')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/document-trust/settings`

- **Route Name**: `document-trust.settings.update`
- **Action**: `Modules\DocumentTrust\Http\Controllers\DocumentTrustController@updateSettings`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:integrations`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `driver`: `['required', 'in:local,cades']`
  - `certificate`: `['required_if:driver,cades', 'nullable', 'string', 'max:20000']`
  - `private_key`: `['required_if:driver,cades', 'nullable', 'string', 'max:20000']`
  - `passphrase`: `['nullable', 'string', 'max:255']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($settings, 'Signing settings saved')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/document-trust/signatures`

- **Route Name**: `document-trust.sign`
- **Action**: `Modules\DocumentTrust\Http\Controllers\DocumentTrustController@sign`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:document_trust`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->trust->sign()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/document-trust/signatures`

- **Route Name**: `document-trust.signatures`
- **Action**: `Modules\DocumentTrust\Http\Controllers\DocumentTrustController@signatures`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:document_trust`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `document_id`: `['required', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($page->items(), 'Signatures retrieved', meta: ['current_page' => $page->currentPage(), 'last_page' => $page->lastPage(), 'per_page' => $page->perPage(), 'total' => $page->total()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/document-trust/signatures/{id}/verify`

- **Route Name**: `document-trust.verify`
- **Action**: `Modules\DocumentTrust\Http\Controllers\DocumentTrustController@verify`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:document_trust`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($this->trust->verify($id), 'Signature verified')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->trust->verify()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

