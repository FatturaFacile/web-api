# Modulo: ACADEMY

Totale endpoint: **11**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/academy/certificates/verify/{certificateCode}` | `academy.certificates.verify` | `Modules\Academy\Http\Controllers\AcademyCertificateController@verify` | `api, Illuminate\Routing\Middleware\ThrottleRequests:30,1` |
| `POST` | `/api/v1/academy/classroom/cohorts` | `academy.classroom.cohorts.store` | `Modules\Academy\Http\Controllers\AcademyClassroomController@store` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:academy` |
| `GET|HEAD` | `/api/v1/academy/classroom/cohorts/{cohortId}/dashboard` | `academy.classroom.dashboard` | `Modules\Academy\Http\Controllers\AcademyClassroomController@dashboard` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:academy` |
| `POST` | `/api/v1/academy/classroom/join` | `academy.classroom.join` | `Modules\Academy\Http\Controllers\AcademyClassroomController@join` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:academy` |
| `GET|HEAD` | `/api/v1/academy/contextual-help` | `academy.contextual-help` | `Modules\Academy\Http\Controllers\AcademyLearningController@contextualHelp` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:academy` |
| `POST` | `/api/v1/academy/missions/{missionId}/start` | `academy.missions.start` | `Modules\Academy\Http\Controllers\AcademyLearningController@startMission` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:academy` |
| `POST` | `/api/v1/academy/missions/{missionId}/verify-step` | `academy.missions.verify-step` | `Modules\Academy\Http\Controllers\AcademyLearningController@verifyStep` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:academy` |
| `GET|HEAD` | `/api/v1/academy/progress` | `academy.progress` | `Modules\Academy\Http\Controllers\AcademyLearningController@progress` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:academy` |
| `GET|HEAD` | `/api/v1/academy/tracks` | `academy.tracks.index` | `Modules\Academy\Http\Controllers\AcademyLearningController@tracks` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:academy` |
| `GET|HEAD` | `/api/v1/academy/tracks/{trackId}` | `academy.tracks.show` | `Modules\Academy\Http\Controllers\AcademyLearningController@track` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:academy` |
| `GET|HEAD` | `/api/v1/academy/tracks/{trackId}/certificate` | `academy.certificates.download` | `Modules\Academy\Http\Controllers\AcademyCertificateController@download` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:academy` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/academy/certificates/verify/{certificateCode}`

- **Route Name**: `academy.certificates.verify`
- **Action**: `Modules\Academy\Http\Controllers\AcademyCertificateController@verify`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:30,1`

#### Parametri di Route e Query String
- **Route Params**: `certificateCode`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Academy\Http\Requests\AcademyLocaleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `locale`: `['nullable', 'string', Rule::in([...AcademyLocale::values(), 'it', 'de', 'fr'])]`

#### Response Schema (Status: 200, 404, 422)
- **JsonResource**: `Modules\Academy\Http\Resources\AcademyArrayResource`
  - `__raw__`: `(array) $this->resource`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($result === null)`
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/academy/classroom/cohorts`

- **Route Name**: `academy.classroom.cohorts.store`
- **Action**: `Modules\Academy\Http\Controllers\AcademyClassroomController@store`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:academy`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Academy\Http\Requests\CreateClassroomCohortRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `['required', 'string', 'max:160']`
    - `track_ids`: `['nullable', 'array', 'max:20']`
    - `track_ids.*`: `['uuid', Rule::exists('academy_learning_tracks', 'id')->whereNull('deleted_at')]`
    - `due_date`: `['nullable', 'date', 'after_or_equal:today']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Academy\Http\Resources\ClassroomCohortResource`
  - `id`: `(string) $this->id`
  - `name`: `$this->name`
  - `join_code`: `$this->join_code`
  - `teacher_id`: `(string) $this->teacher_id`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/academy/classroom/cohorts/{cohortId}/dashboard`

- **Route Name**: `academy.classroom.dashboard`
- **Action**: `Modules\Academy\Http\Controllers\AcademyClassroomController@dashboard`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:academy`

#### Parametri di Route e Query String
- **Route Params**: `cohortId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Academy\Http\Resources\AcademyArrayResource`
  - `__raw__`: `(array) $this->resource`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($cohort->teacher_id !== (string) $user->id && !in_array($user->getRoleInTenant($this->tenantId()), ['owner', 'admin'], true))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/academy/classroom/join`

- **Route Name**: `academy.classroom.join`
- **Action**: `Modules\Academy\Http\Controllers\AcademyClassroomController@join`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:academy`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Academy\Http\Requests\JoinClassroomRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `join_code`: `['required', 'string', 'min:4', 'max:12']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(['cohort_id' => (string) $enrollment->cohort_id, 'enrolled_at' => $enrollment->enrolled_at->toIso8601String()], 'Enrolled')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/academy/contextual-help`

- **Route Name**: `academy.contextual-help`
- **Action**: `Modules\Academy\Http\Controllers\AcademyLearningController@contextualHelp`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:academy`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Academy\Http\Requests\ContextualHelpRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `route`: `['required', 'string', 'max:255']`
    - `locale`: `['nullable', 'string', Rule::in([...AcademyLocale::values(), 'it', 'de', 'fr'])]`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Academy\Http\Resources\ContextualHelpResource`
  - `id`: `(string) $article->id`
  - `route_pattern`: `$article->route_pattern`
  - `locale`: `$payload['locale']`
  - `title`: `$article->title`
  - `body_markdown`: `$article->body_markdown`
  - `field_tooltips`: `(object) ($article->field_tooltips_json ?? [])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($help === null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/academy/missions/{missionId}/start`

- **Route Name**: `academy.missions.start`
- **Action**: `Modules\Academy\Http\Controllers\AcademyLearningController@startMission`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:academy`

#### Parametri di Route e Query String
- **Route Params**: `missionId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Academy\Http\Requests\AcademyLocaleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `locale`: `['nullable', 'string', Rule::in([...AcademyLocale::values(), 'it', 'de', 'fr'])]`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Academy\Http\Resources\MissionProgressResource`
  - `mission_id`: `(string) $this->mission_id`
  - `track_id`: `(string) $this->track_id`
  - `status`: `$this->status`
  - `completed`: `$this->status === UserAcademyProgress::Completed`
  - `xp_awarded`: `$this->xp_awarded`
  - `badge_code`: `$this->badge_code`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/academy/missions/{missionId}/verify-step`

- **Route Name**: `academy.missions.verify-step`
- **Action**: `Modules\Academy\Http\Controllers\AcademyLearningController@verifyStep`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:academy`

#### Parametri di Route e Query String
- **Route Params**: `missionId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Academy\Http\Requests\AcademyLocaleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `locale`: `['nullable', 'string', Rule::in([...AcademyLocale::values(), 'it', 'de', 'fr'])]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Academy\Http\Resources\MissionProgressResource`
  - `mission_id`: `(string) $this->mission_id`
  - `track_id`: `(string) $this->track_id`
  - `status`: `$this->status`
  - `completed`: `$this->status === UserAcademyProgress::Completed`
  - `xp_awarded`: `$this->xp_awarded`
  - `badge_code`: `$this->badge_code`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/academy/progress`

- **Route Name**: `academy.progress`
- **Action**: `Modules\Academy\Http\Controllers\AcademyLearningController@progress`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:academy`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Academy\Http\Requests\AcademyLocaleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `locale`: `['nullable', 'string', Rule::in([...AcademyLocale::values(), 'it', 'de', 'fr'])]`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Academy\Http\Resources\AcademyArrayResource`
  - `__raw__`: `(array) $this->resource`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/academy/tracks`

- **Route Name**: `academy.tracks.index`
- **Action**: `Modules\Academy\Http\Controllers\AcademyLearningController@tracks`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:academy`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Academy\Http\Requests\AcademyLocaleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `locale`: `['nullable', 'string', Rule::in([...AcademyLocale::values(), 'it', 'de', 'fr'])]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($progress['tracks'])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/academy/tracks/{trackId}`

- **Route Name**: `academy.tracks.show`
- **Action**: `Modules\Academy\Http\Controllers\AcademyLearningController@track`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:academy`

#### Parametri di Route e Query String
- **Route Params**: `trackId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Academy\Http\Requests\AcademyLocaleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `locale`: `['nullable', 'string', Rule::in([...AcademyLocale::values(), 'it', 'de', 'fr'])]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($track)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($track['id'] === $trackId)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/academy/tracks/{trackId}/certificate`

- **Route Name**: `academy.certificates.download`
- **Action**: `Modules\Academy\Http\Controllers\AcademyCertificateController@download`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:academy`

#### Parametri di Route e Query String
- **Route Params**: `trackId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Academy\Http\Requests\AcademyLocaleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `locale`: `['nullable', 'string', Rule::in([...AcademyLocale::values(), 'it', 'de', 'fr'])]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

