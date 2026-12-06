# Modulo: APP V1 PRIVACY

Totale endpoint: **25**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/privacy/breaches` | `privacy.governance.breaches.index` | `App\Http\Controllers\Api\V1\Privacy\BreachIncidentController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `POST` | `/api/v1/privacy/breaches` | `privacy.governance.breaches.store` | `App\Http\Controllers\Api\V1\Privacy\BreachIncidentController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `GET|HEAD` | `/api/v1/privacy/breaches/active-countdown` | `privacy.governance.breaches.active-countdown` | `App\Http\Controllers\Api\V1\Privacy\BreachIncidentController@activeCountdown` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `PUT` | `/api/v1/privacy/breaches/{id}` | `privacy.governance.breaches.update` | `App\Http\Controllers\Api\V1\Privacy\BreachIncidentController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `GET|HEAD` | `/api/v1/privacy/breaches/{id}/notification-dossier` | `privacy.governance.breaches.notification-dossier` | `App\Http\Controllers\Api\V1\Privacy\BreachIncidentController@dossier` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `GET|HEAD` | `/api/v1/privacy/consents` | `privacy.governance.consents.index` | `App\Http\Controllers\Api\V1\Privacy\ConsentLedgerController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `POST` | `/api/v1/privacy/consents` | `privacy.governance.consents.store` | `App\Http\Controllers\Api\V1\Privacy\ConsentLedgerController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `GET|HEAD` | `/api/v1/privacy/dsar` | `privacy.governance.dsar.index` | `App\Http\Controllers\Api\V1\Privacy\DsarController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `POST` | `/api/v1/privacy/dsar` | `privacy.governance.dsar.store` | `App\Http\Controllers\Api\V1\Privacy\DsarController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `GET|HEAD` | `/api/v1/privacy/dsar/{id}` | `privacy.governance.dsar.show` | `App\Http\Controllers\Api\V1\Privacy\DsarController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `GET|HEAD` | `/api/v1/privacy/dsar/{id}/download-package` | `privacy.governance.dsar.download-package` | `App\Http\Controllers\Api\V1\Privacy\DsarController@downloadPackage` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system, App\Http\Middleware\LogSensitiveDataReadAccess:gdpr_exports` |
| `POST` | `/api/v1/privacy/dsar/{id}/execute-erasure` | `privacy.governance.dsar.execute-erasure` | `App\Http\Controllers\Api\V1\Privacy\DsarController@executeErasure` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system, App\Http\Middleware\LogSensitiveDataReadAccess:gdpr_exports` |
| `POST` | `/api/v1/privacy/dsar/{id}/extend` | `privacy.governance.dsar.extend` | `App\Http\Controllers\Api\V1\Privacy\DsarController@extend` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `POST` | `/api/v1/privacy/dsar/{id}/generate-package` | `privacy.governance.dsar.generate-package` | `App\Http\Controllers\Api\V1\Privacy\DsarController@generatePackage` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system, App\Http\Middleware\LogSensitiveDataReadAccess:gdpr_exports` |
| `POST` | `/api/v1/privacy/dsar/{id}/verify-identity` | `privacy.governance.dsar.verify-identity` | `App\Http\Controllers\Api\V1\Privacy\DsarController@verifyIdentity` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `GET|HEAD` | `/api/v1/privacy/retention-rules` | `privacy.governance.retention-rules.index` | `App\Http\Controllers\Api\V1\Privacy\RetentionRuleController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `POST` | `/api/v1/privacy/retention-rules/run-now` | `privacy.governance.retention-rules.run-now` | `App\Http\Controllers\Api\V1\Privacy\RetentionRuleController@runNow` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `GET|HEAD` | `/api/v1/privacy/retention-rules/runs` | `privacy.governance.retention-rules.runs` | `App\Http\Controllers\Api\V1\Privacy\RetentionRuleController@runs` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `PUT` | `/api/v1/privacy/retention-rules/{id}` | `privacy.governance.retention-rules.update` | `App\Http\Controllers\Api\V1\Privacy\RetentionRuleController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `GET|HEAD` | `/api/v1/privacy/ropa` | `privacy.governance.ropa.index` | `App\Http\Controllers\Api\V1\Privacy\RopaController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `POST` | `/api/v1/privacy/ropa` | `privacy.governance.ropa.store` | `App\Http\Controllers\Api\V1\Privacy\RopaController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `GET|HEAD` | `/api/v1/privacy/ropa/export` | `privacy.governance.ropa.export` | `App\Http\Controllers\Api\V1\Privacy\RopaController@export` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system, App\Http\Middleware\LogSensitiveDataReadAccess:gdpr_exports` |
| `POST` | `/api/v1/privacy/ropa/seed-defaults` | `privacy.governance.ropa.seed-defaults` | `App\Http\Controllers\Api\V1\Privacy\RopaController@seedDefaults` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `PUT` | `/api/v1/privacy/ropa/{id}` | `privacy.governance.ropa.update` | `App\Http\Controllers\Api\V1\Privacy\RopaController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `DELETE` | `/api/v1/privacy/ropa/{id}` | `privacy.governance.ropa.destroy` | `App\Http\Controllers\Api\V1\Privacy\RopaController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/privacy/breaches`

- **Route Name**: `privacy.governance.breaches.index`
- **Action**: `App\Http\Controllers\Api\V1\Privacy\BreachIncidentController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `per_page` (default: `50`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `App\Http\Resources\Privacy\BreachIncidentResource`
  - `__raw__`: `$this->resource->toArray()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/privacy/breaches`

- **Route Name**: `privacy.governance.breaches.store`
- **Action**: `App\Http\Controllers\Api\V1\Privacy\BreachIncidentController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Privacy\BreachIncidentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `title`: `[$required, 'string', 'max:255']`
    - `description`: `['nullable', 'string', 'max:10000']`
    - `detected_at`: `['nullable', 'date']`
    - `jurisdiction`: `[$required, Rule::enum(BreachJurisdiction::class)]`
    - `severity`: `[$required, Rule::enum(BreachSeverity::class)]`
    - `risk_to_rights_and_freedoms`: `[$required, Rule::enum(BreachRisk::class)]`
    - `affected_subjects_count`: `['nullable', 'integer', 'min:0']`
    - `affected_data_categories`: `['nullable', 'array']`
    - `affected_data_categories.*`: `['string', 'max:120']`
    - `containment_measures`: `['nullable', 'string', 'max:10000']`
    - `remediation_plan`: `['nullable', 'string', 'max:10000']`
    - `authority_notified_at`: `['nullable', 'date']`
    - `authority_reference_number`: `['nullable', 'string', 'max:120']`
    - `subjects_notified_at`: `['nullable', 'date']`
    - `status`: `['sometimes', Rule::enum(BreachIncidentStatus::class)]`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `App\Http\Resources\Privacy\BreachIncidentResource`
  - `__raw__`: `$this->resource->toArray()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/privacy/breaches/active-countdown`

- **Route Name**: `privacy.governance.breaches.active-countdown`
- **Action**: `App\Http\Controllers\Api\V1\Privacy\BreachIncidentController@activeCountdown`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `App\Http\Resources\Privacy\BreachIncidentResource`
  - `__raw__`: `$this->resource->toArray()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/privacy/breaches/{id}`

- **Route Name**: `privacy.governance.breaches.update`
- **Action**: `App\Http\Controllers\Api\V1\Privacy\BreachIncidentController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Privacy\BreachIncidentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `title`: `[$required, 'string', 'max:255']`
    - `description`: `['nullable', 'string', 'max:10000']`
    - `detected_at`: `['nullable', 'date']`
    - `jurisdiction`: `[$required, Rule::enum(BreachJurisdiction::class)]`
    - `severity`: `[$required, Rule::enum(BreachSeverity::class)]`
    - `risk_to_rights_and_freedoms`: `[$required, Rule::enum(BreachRisk::class)]`
    - `affected_subjects_count`: `['nullable', 'integer', 'min:0']`
    - `affected_data_categories`: `['nullable', 'array']`
    - `affected_data_categories.*`: `['string', 'max:120']`
    - `containment_measures`: `['nullable', 'string', 'max:10000']`
    - `remediation_plan`: `['nullable', 'string', 'max:10000']`
    - `authority_notified_at`: `['nullable', 'date']`
    - `authority_reference_number`: `['nullable', 'string', 'max:120']`
    - `subjects_notified_at`: `['nullable', 'date']`
    - `status`: `['sometimes', Rule::enum(BreachIncidentStatus::class)]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `App\Http\Resources\Privacy\BreachIncidentResource`
  - `__raw__`: `$this->resource->toArray()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/privacy/breaches/{id}/notification-dossier`

- **Route Name**: `privacy.governance.breaches.notification-dossier`
- **Action**: `App\Http\Controllers\Api\V1\Privacy\BreachIncidentController@dossier`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $breaches->dossier($this->find($request, $id), $company)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/privacy/consents`

- **Route Name**: `privacy.governance.consents.index`
- **Action**: `App\Http\Controllers\Api\V1\Privacy\ConsentLedgerController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `subject_identifier`: `['nullable', 'string', 'max:255']`
  - `subject_entity_id`: `['nullable', 'string', 'max:64']`
  - `purpose_code`: `['nullable', 'string', 'max:60']`
  - `consent_granted`: `['nullable', 'boolean']`
  - `policy_version`: `['nullable', 'string', 'max:40']`
  - `per_page`: `['nullable', 'integer', 'min:1', 'max:200']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `App\Http\Resources\Privacy\ConsentLedgerEntryResource`
  - `__raw__`: `$this->resource->toArray()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/privacy/consents`

- **Route Name**: `privacy.governance.consents.store`
- **Action**: `App\Http\Controllers\Api\V1\Privacy\ConsentLedgerController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Privacy\RecordConsentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `subject_type`: `['required', Rule::enum(DsarSubjectType::class)]`
    - `subject_entity_id`: `['nullable', 'string', 'max:64']`
    - `subject_identifier`: `['required', 'string', 'max:255']`
    - `purpose_code`: `['required', 'string', 'max:60', 'regex:/^[A-Z0-9_]+$/']`
    - `consent_granted`: `['required', 'boolean']`
    - `policy_version`: `['required', 'string', 'max:40']`
    - `proof_channel`: `['required', Rule::enum(ConsentProofChannel::class)]`
    - `captured_at`: `['nullable', 'date']`
    - `ip_address`: `['nullable', 'ip']`
    - `user_agent`: `['nullable', 'string', 'max:500']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `App\Http\Resources\Privacy\ConsentLedgerEntryResource`
  - `__raw__`: `$this->resource->toArray()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/privacy/dsar`

- **Route Name**: `privacy.governance.dsar.index`
- **Action**: `App\Http\Controllers\Api\V1\Privacy\DsarController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `status`: `['nullable', Rule::enum(DsarStatus::class)]`
  - `per_page`: `['nullable', 'integer', 'min:1', 'max:200']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `App\Http\Resources\Privacy\DsarRequestResource`
  - `__raw__`: `$this->resource->toArray()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/privacy/dsar`

- **Route Name**: `privacy.governance.dsar.store`
- **Action**: `App\Http\Controllers\Api\V1\Privacy\DsarController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Privacy\CreateDsarRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `subject_type`: `['required', Rule::enum(DsarSubjectType::class)]`
    - `subject_entity_id`: `['nullable', 'string', 'max:64']`
    - `subject_email`: `['required', 'email', 'max:255']`
    - `subject_full_name`: `['required', 'string', 'max:255']`
    - `request_type`: `['required', Rule::enum(DsarRequestType::class)]`
    - `received_at`: `['nullable', 'date']`
    - `audit_notes`: `['nullable', 'string', 'max:5000']`
- **FormRequest**: `App\Services\Privacy\Governance\Commands\CreateDsarRequestHandler`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `App\Http\Resources\Privacy\DsarRequestResource`
  - `__raw__`: `$this->resource->toArray()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/privacy/dsar/{id}`

- **Route Name**: `privacy.governance.dsar.show`
- **Action**: `App\Http\Controllers\Api\V1\Privacy\DsarController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `App\Http\Resources\Privacy\DsarRequestResource`
  - `__raw__`: `$this->resource->toArray()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/privacy/dsar/{id}/download-package`

- **Route Name**: `privacy.governance.dsar.download-package`
- **Action**: `App\Http\Controllers\Api\V1\Privacy\DsarController@downloadPackage`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`, `App\Http\Middleware\LogSensitiveDataReadAccess:gdpr_exports`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404, 409)
- **Inline Response**: `response()->json(['message' => 'The package is not ready.', 'package_status' => $dsar->package_status], 409)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($dsar->export_artifact_path === null || !Storage::disk('local')->exists($dsar->export_artifact_path))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/privacy/dsar/{id}/execute-erasure`

- **Route Name**: `privacy.governance.dsar.execute-erasure`
- **Action**: `App\Http\Controllers\Api\V1\Privacy\DsarController@executeErasure`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`, `App\Http\Middleware\LogSensitiveDataReadAccess:gdpr_exports`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `dry_run`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['message' => $e->getMessage()], 422)`
- **Inline Response**: `response()->json(['data' => $result])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (RuntimeException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/privacy/dsar/{id}/extend`

- **Route Name**: `privacy.governance.dsar.extend`
- **Action**: `App\Http\Controllers\Api\V1\Privacy\DsarController@extend`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Privacy\ExtendDsarRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `days`: `['required', 'integer', 'min:1', 'max:60']`
    - `justification`: `['required', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `App\Http\Resources\Privacy\DsarRequestResource`
  - `__raw__`: `$this->resource->toArray()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (RuntimeException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/privacy/dsar/{id}/generate-package`

- **Route Name**: `privacy.governance.dsar.generate-package`
- **Action**: `App\Http\Controllers\Api\V1\Privacy\DsarController@generatePackage`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`, `App\Http\Middleware\LogSensitiveDataReadAccess:gdpr_exports`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `App\Http\Resources\Privacy\DsarRequestResource`
  - `__raw__`: `$this->resource->toArray()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (RuntimeException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/privacy/dsar/{id}/verify-identity`

- **Route Name**: `privacy.governance.dsar.verify-identity`
- **Action**: `App\Http\Controllers\Api\V1\Privacy\DsarController@verifyIdentity`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Privacy\VerifyDsarIdentityRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `method`: `['required', 'string', 'max:80']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `App\Http\Resources\Privacy\DsarRequestResource`
  - `__raw__`: `$this->resource->toArray()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (RuntimeException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/privacy/retention-rules`

- **Route Name**: `privacy.governance.retention-rules.index`
- **Action**: `App\Http\Controllers\Api\V1\Privacy\RetentionRuleController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `App\Http\Resources\Privacy\RetentionRuleResource`
  - `__raw__`: `$this->resource->toArray()`
- **JsonResource**: `App\Http\Resources\Privacy\RetentionRunLogResource`
  - `__raw__`: `$this->resource->toArray()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/privacy/retention-rules/run-now`

- **Route Name**: `privacy.governance.retention-rules.run-now`
- **Action**: `App\Http\Controllers\Api\V1\Privacy\RetentionRuleController@runNow`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `dry_run`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `App\Http\Resources\Privacy\RetentionRunLogResource`
  - `__raw__`: `$this->resource->toArray()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/privacy/retention-rules/runs`

- **Route Name**: `privacy.governance.retention-rules.runs`
- **Action**: `App\Http\Controllers\Api\V1\Privacy\RetentionRuleController@runs`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `App\Http\Resources\Privacy\RetentionRunLogResource`
  - `__raw__`: `$this->resource->toArray()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/privacy/retention-rules/{id}`

- **Route Name**: `privacy.governance.retention-rules.update`
- **Action**: `App\Http\Controllers\Api\V1\Privacy\RetentionRuleController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Privacy\UpdateRetentionRuleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `retention_days`: `['sometimes', 'integer', 'min:1', 'max:36500']`
    - `action_on_expiry`: `['sometimes', Rule::enum(RetentionExpiryAction::class)]`
    - `is_enabled`: `['sometimes', 'boolean']`
    - `legal_basis_note`: `['nullable', 'string', 'max:500']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `App\Http\Resources\Privacy\RetentionRuleResource`
  - `__raw__`: `$this->resource->toArray()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($rule->is_statutory_locked && $request->hasAny(['retention_days', 'action_on_expiry']))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/privacy/ropa`

- **Route Name**: `privacy.governance.ropa.index`
- **Action**: `App\Http\Controllers\Api\V1\Privacy\RopaController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `legal_basis`: `['nullable', Rule::enum(RopaLegalBasis::class)]`
  - `cross_border`: `['nullable', 'boolean']`
  - `is_active`: `['nullable', 'boolean']`
  - `per_page`: `['nullable', 'integer', 'min:1', 'max:200']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `App\Http\Resources\Privacy\RopaRecordResource`
  - `__raw__`: `$this->resource->toArray()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (isset($filters['cross_border']))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/privacy/ropa`

- **Route Name**: `privacy.governance.ropa.store`
- **Action**: `App\Http\Controllers\Api\V1\Privacy\RopaController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Privacy\RopaRecordRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `activity_code`: `[$required, 'string', 'max:40', Rule::unique('privacy_ropa_records', 'activity_code')->where('tenant_id', $tenantId)->ignore($this->route('id'))]`
    - `activity_name`: `[$required, 'string', 'max:255']`
    - `purpose`: `[$required, 'string', 'max:5000']`
    - `legal_basis`: `[$required, Rule::enum(RopaLegalBasis::class)]`
    - `data_subject_categories`: `['nullable', 'array']`
    - `data_subject_categories.*`: `['string', 'max:120']`
    - `personal_data_categories`: `['nullable', 'array']`
    - `personal_data_categories.*`: `['string', 'max:120']`
    - `recipient_categories`: `['nullable', 'array']`
    - `recipient_categories.*`: `['string', 'max:120']`
    - `cross_border_transfers`: `['nullable', 'array']`
    - `cross_border_transfers.*.country_code`: `['required', 'string', 'max:8']`
    - `cross_border_transfers.*.adequacy_decision`: `['required', 'boolean']`
    - `cross_border_transfers.*.safeguard_mechanism`: `['required', 'string', 'max:255']`
    - `technical_organizational_measures`: `['nullable', 'array']`
    - `technical_organizational_measures.*`: `['string', 'max:255']`
    - `retention_period_months`: `[$required, 'integer', 'min:0', 'max:1200']`
    - `retention_legal_reference`: `['nullable', 'string', 'max:500']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `App\Http\Resources\Privacy\RopaRecordResource`
  - `__raw__`: `$this->resource->toArray()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/privacy/ropa/export`

- **Route Name**: `privacy.governance.ropa.export`
- **Action**: `App\Http\Controllers\Api\V1\Privacy\RopaController@export`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`, `App\Http\Middleware\LogSensitiveDataReadAccess:gdpr_exports`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `format`: `['nullable', Rule::in(['pdf', 'xlsx'])]`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/privacy/ropa/seed-defaults`

- **Route Name**: `privacy.governance.ropa.seed-defaults`
- **Action**: `App\Http\Controllers\Api\V1\Privacy\RopaController@seedDefaults`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $handler->handle(new SeedDefaultRopaTemplatesCommand($this->tenantId($request)))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/privacy/ropa/{id}`

- **Route Name**: `privacy.governance.ropa.update`
- **Action**: `App\Http\Controllers\Api\V1\Privacy\RopaController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Privacy\RopaRecordRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `activity_code`: `[$required, 'string', 'max:40', Rule::unique('privacy_ropa_records', 'activity_code')->where('tenant_id', $tenantId)->ignore($this->route('id'))]`
    - `activity_name`: `[$required, 'string', 'max:255']`
    - `purpose`: `[$required, 'string', 'max:5000']`
    - `legal_basis`: `[$required, Rule::enum(RopaLegalBasis::class)]`
    - `data_subject_categories`: `['nullable', 'array']`
    - `data_subject_categories.*`: `['string', 'max:120']`
    - `personal_data_categories`: `['nullable', 'array']`
    - `personal_data_categories.*`: `['string', 'max:120']`
    - `recipient_categories`: `['nullable', 'array']`
    - `recipient_categories.*`: `['string', 'max:120']`
    - `cross_border_transfers`: `['nullable', 'array']`
    - `cross_border_transfers.*.country_code`: `['required', 'string', 'max:8']`
    - `cross_border_transfers.*.adequacy_decision`: `['required', 'boolean']`
    - `cross_border_transfers.*.safeguard_mechanism`: `['required', 'string', 'max:255']`
    - `technical_organizational_measures`: `['nullable', 'array']`
    - `technical_organizational_measures.*`: `['string', 'max:255']`
    - `retention_period_months`: `[$required, 'integer', 'min:0', 'max:1200']`
    - `retention_legal_reference`: `['nullable', 'string', 'max:500']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `App\Http\Resources\Privacy\RopaRecordResource`
  - `__raw__`: `$this->resource->toArray()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/privacy/ropa/{id}`

- **Route Name**: `privacy.governance.ropa.destroy`
- **Action**: `App\Http\Controllers\Api\V1\Privacy\RopaController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

