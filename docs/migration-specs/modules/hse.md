# Modulo: HSE

Totale endpoint: **26**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/hse/appointments` | `hse.appointments.index` | `Modules\Hse\Presentation\Http\Controllers\SafetyAppointmentController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hse` |
| `POST` | `/api/v1/hse/appointments` | `hse.appointments.store` | `Modules\Hse\Presentation\Http\Controllers\SafetyAppointmentController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hse` |
| `PUT` | `/api/v1/hse/appointments/{id}` | `hse.appointments.update` | `Modules\Hse\Presentation\Http\Controllers\SafetyAppointmentController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hse` |
| `POST` | `/api/v1/hse/appointments/{id}/revoke` | `hse.appointments.revoke` | `Modules\Hse\Presentation\Http\Controllers\SafetyAppointmentController@revoke` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hse` |
| `GET|HEAD` | `/api/v1/hse/audits` | `hse.audits.index` | `Modules\Hse\Presentation\Http\Controllers\HseController@audits` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hse` |
| `POST` | `/api/v1/hse/audits/dvr` | `hse.audits.dvr` | `Modules\Hse\Presentation\Http\Controllers\HseController@registerDvr` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hse` |
| `POST` | `/api/v1/hse/audits/mssl` | `hse.audits.mssl` | `Modules\Hse\Presentation\Http\Controllers\HseController@saveAudit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hse` |
| `GET|HEAD` | `/api/v1/hse/certificates` | `hse.certificates.index` | `Modules\Hse\Presentation\Http\Controllers\HseController@certificates` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hse` |
| `POST` | `/api/v1/hse/certificates` | `hse.certificates.store` | `Modules\Hse\Presentation\Http\Controllers\HseController@registerTraining` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hse` |
| `GET|HEAD` | `/api/v1/hse/clearance` | `hse.clearance` | `Modules\Hse\Presentation\Http\Controllers\HseController@clearance` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hse` |
| `GET|HEAD` | `/api/v1/hse/compliance-matrix` | `hse.compliance-matrix` | `Modules\Hse\Presentation\Http\Controllers\HseController@complianceMatrix` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hse` |
| `GET|HEAD` | `/api/v1/hse/expirations` | `hse.expirations` | `Modules\Hse\Presentation\Http\Controllers\HseController@expirations` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hse` |
| `GET|HEAD` | `/api/v1/hse/incidents` | `hse.incidents.index` | `Modules\Hse\Presentation\Http\Controllers\HseController@incidents` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hse` |
| `POST` | `/api/v1/hse/incidents` | `hse.incidents.store` | `Modules\Hse\Presentation\Http\Controllers\HseController@reportIncident` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hse` |
| `GET|HEAD` | `/api/v1/hse/incidents/{id}/claim-draft` | `hse.incidents.claim-draft` | `Modules\Hse\Presentation\Http\Controllers\HseController@claimDraft` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hse` |
| `GET|HEAD` | `/api/v1/hse/incidents/{id}/photos/{photoId}` | `hse.incidents.photo` | `Modules\Hse\Presentation\Http\Controllers\HseController@incidentPhoto` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hse` |
| `GET|HEAD` | `/api/v1/hse/medical-visits` | `hse.medical-visits.index` | `Modules\Hse\Presentation\Http\Controllers\HseController@medicalVisits` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hse` |
| `POST` | `/api/v1/hse/medical-visits` | `hse.medical-visits.store` | `Modules\Hse\Presentation\Http\Controllers\HseController@recordMedical` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hse_medical` |
| `GET|HEAD` | `/api/v1/hse/medical-visits/{id}/clinical-notes` | `hse.medical-visits.clinical-notes` | `Modules\Hse\Presentation\Http\Controllers\HseController@clinicalNotes` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hse_clinical` |
| `GET|HEAD` | `/api/v1/hse/ppe-distributions` | `hse.ppe.index` | `Modules\Hse\Presentation\Http\Controllers\HseController@ppeDistributions` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hse` |
| `POST` | `/api/v1/hse/ppe-distributions` | `hse.ppe.store` | `Modules\Hse\Presentation\Http\Controllers\HseController@assignPpe` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hse` |
| `GET|HEAD` | `/api/v1/hse/ppe-distributions/{id}/verbale` | `hse.ppe.verbale` | `Modules\Hse\Presentation\Http\Controllers\HseController@verbale` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hse` |
| `GET|HEAD` | `/api/v1/hse/requirement-matrices` | `hse.matrices.index` | `Modules\Hse\Presentation\Http\Controllers\HseController@matrices` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hse` |
| `POST` | `/api/v1/hse/requirement-matrices` | `hse.matrices.store` | `Modules\Hse\Presentation\Http\Controllers\HseController@saveMatrix` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hse` |
| `PUT` | `/api/v1/hse/requirement-matrices/{id}` | `hse.matrices.update` | `Modules\Hse\Presentation\Http\Controllers\HseController@saveMatrix` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hse` |
| `POST` | `/api/v1/hse/toolbox-talks` | `hse.toolbox-talks.store` | `Modules\Hse\Presentation\Http\Controllers\HseController@toolBoxTalk` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hse` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/hse/appointments`

- **Route Name**: `hse.appointments.index`
- **Action**: `Modules\Hse\Presentation\Http\Controllers\SafetyAppointmentController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hse`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `employee_id`
  - `role`
  - `active`
  - `lacking_certificate`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Hse\Presentation\Http\Resources\SafetyAppointmentResource`
  - `id`: `$appointment->id`
  - `employee_id`: `$appointment->employee_id`
  - `role`: `$appointment->role->value`
  - `valid_from`: `$appointment->valid_from->toDateString()`
  - `valid_to`: `$appointment->valid_to?->toDateString()`
  - `appointing_document_reference`: `$appointment->appointing_document_reference`
  - `document_id`: `$appointment->document_id`
  - `notes`: `$appointment->notes`
  - `revoked_at`: `$appointment->revoked_at?->toIso8601String()`
  - `is_active`: `$appointment->isActiveAt($today)`
  - `required_certificate_types`: `array_map(static fn($type): string => $type->value, $appointment->role->requiredCertificateTypes())`
  - `__spread_11__`: `app(SafetyAppointmentService::class)->compliance($appointment, $today)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->service->compliance()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hse/appointments`

- **Route Name**: `hse.appointments.store`
- **Action**: `Modules\Hse\Presentation\Http\Controllers\SafetyAppointmentController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hse`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Hse\Presentation\Http\Requests\SaveSafetyAppointmentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `employee_id`: `[$creating ? 'required' : 'prohibited', 'uuid']`
    - `role`: `[$creating ? 'required' : 'prohibited', Rule::enum(SafetyAppointmentRole::class)]`
    - `valid_from`: `[$required, 'date']`
    - `valid_to`: `['nullable', 'date', 'after_or_equal:valid_from']`
    - `appointing_document_reference`: `['nullable', 'string', 'max:191']`
    - `document_id`: `['nullable', 'uuid']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Hse\Presentation\Http\Resources\SafetyAppointmentResource`
  - `id`: `$appointment->id`
  - `employee_id`: `$appointment->employee_id`
  - `role`: `$appointment->role->value`
  - `valid_from`: `$appointment->valid_from->toDateString()`
  - `valid_to`: `$appointment->valid_to?->toDateString()`
  - `appointing_document_reference`: `$appointment->appointing_document_reference`
  - `document_id`: `$appointment->document_id`
  - `notes`: `$appointment->notes`
  - `revoked_at`: `$appointment->revoked_at?->toIso8601String()`
  - `is_active`: `$appointment->isActiveAt($today)`
  - `required_certificate_types`: `array_map(static fn($type): string => $type->value, $appointment->role->requiredCertificateTypes())`
  - `__spread_11__`: `app(SafetyAppointmentService::class)->compliance($appointment, $today)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->service->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/hse/appointments/{id}`

- **Route Name**: `hse.appointments.update`
- **Action**: `Modules\Hse\Presentation\Http\Controllers\SafetyAppointmentController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hse`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Hse\Presentation\Http\Requests\SaveSafetyAppointmentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `employee_id`: `[$creating ? 'required' : 'prohibited', 'uuid']`
    - `role`: `[$creating ? 'required' : 'prohibited', Rule::enum(SafetyAppointmentRole::class)]`
    - `valid_from`: `[$required, 'date']`
    - `valid_to`: `['nullable', 'date', 'after_or_equal:valid_from']`
    - `appointing_document_reference`: `['nullable', 'string', 'max:191']`
    - `document_id`: `['nullable', 'uuid']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Hse\Presentation\Http\Resources\SafetyAppointmentResource`
  - `id`: `$appointment->id`
  - `employee_id`: `$appointment->employee_id`
  - `role`: `$appointment->role->value`
  - `valid_from`: `$appointment->valid_from->toDateString()`
  - `valid_to`: `$appointment->valid_to?->toDateString()`
  - `appointing_document_reference`: `$appointment->appointing_document_reference`
  - `document_id`: `$appointment->document_id`
  - `notes`: `$appointment->notes`
  - `revoked_at`: `$appointment->revoked_at?->toIso8601String()`
  - `is_active`: `$appointment->isActiveAt($today)`
  - `required_certificate_types`: `array_map(static fn($type): string => $type->value, $appointment->role->requiredCertificateTypes())`
  - `__spread_11__`: `app(SafetyAppointmentService::class)->compliance($appointment, $today)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->service->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hse/appointments/{id}/revoke`

- **Route Name**: `hse.appointments.revoke`
- **Action**: `Modules\Hse\Presentation\Http\Controllers\SafetyAppointmentController@revoke`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hse`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Hse\Presentation\Http\Resources\SafetyAppointmentResource`
  - `id`: `$appointment->id`
  - `employee_id`: `$appointment->employee_id`
  - `role`: `$appointment->role->value`
  - `valid_from`: `$appointment->valid_from->toDateString()`
  - `valid_to`: `$appointment->valid_to?->toDateString()`
  - `appointing_document_reference`: `$appointment->appointing_document_reference`
  - `document_id`: `$appointment->document_id`
  - `notes`: `$appointment->notes`
  - `revoked_at`: `$appointment->revoked_at?->toIso8601String()`
  - `is_active`: `$appointment->isActiveAt($today)`
  - `required_certificate_types`: `array_map(static fn($type): string => $type->value, $appointment->role->requiredCertificateTypes())`
  - `__spread_11__`: `app(SafetyAppointmentService::class)->compliance($appointment, $today)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->service->revoke()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hse/audits`

- **Route Name**: `hse.audits.index`
- **Action**: `Modules\Hse\Presentation\Http\Controllers\HseController@audits`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hse`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['mssl_audits' => SafetyConceptAudit::query()->where('tenant_id', $this->tenantId())->orderByDesc('audit_date')->get()->map(fn(SafetyConceptAudit $audit): array => ['id' => $audit->id, 'audit_date' => $audit->audit_date->toDateString(), 'score_percent' => $audit->score_percent, 'status' => $audit->status, 'answers' => $audit->answers_json, 'corrective_actions' => $audit->corrective_actions_json ?? []])->all(), 'dvr_revisions' => DvrDocumentRegistry::query()->where('tenant_id', $this->tenantId())->orderByDesc('revision_number')->get()->map(fn(DvrDocumentRegistry $dvr)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hse/audits/dvr`

- **Route Name**: `hse.audits.dvr`
- **Action**: `Modules\Hse\Presentation\Http\Controllers\HseController@registerDvr`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hse`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `issued_at`
  - `review_due_at`
  - `signatures` (default: `[]`)
  - `document_id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Hse\Presentation\Http\Requests\RegisterDvrRevisionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `issued_at`: `['required', 'date']`
    - `review_due_at`: `['nullable', 'date', 'after_or_equal:issued_at']`
    - `document_id`: `['nullable', 'uuid']`
    - `signatures`: `['nullable', 'array']`
    - `signatures.*.signed_by`: `['required', 'string', 'max:160']`
    - `signatures.*.signed_at`: `['required', 'date']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `successResponse(['id' => $dvr->id, 'revision_number' => $dvr->revision_number, 'status' => $dvr->status], statusCode: Response::HTTP_CREATED)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hse/audits/mssl`

- **Route Name**: `hse.audits.mssl`
- **Action**: `Modules\Hse\Presentation\Http\Controllers\HseController@saveAudit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hse`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `audit_date`
  - `answers`
  - `corrective_actions` (default: `[]`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Hse\Presentation\Http\Requests\SaveSafetyAuditRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `audit_date`: `['required', 'date']`
    - `answers`: `['required', 'array', 'size:10']`
    - `answers.*`: `['required', 'string', 'in:yes,partial,no']`
    - `corrective_actions`: `['nullable', 'array']`
    - `corrective_actions.*.point`: `['required', 'integer', 'between:1,10']`
    - `corrective_actions.*.description`: `['required', 'string', 'max:1000']`
    - `corrective_actions.*.assignee_id`: `['nullable', 'uuid']`
    - `corrective_actions.*.due_date`: `['nullable', 'date']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `successResponse(['id' => $audit->id, 'score_percent' => $audit->score_percent, 'status' => $audit->status], statusCode: Response::HTTP_CREATED)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hse/certificates`

- **Route Name**: `hse.certificates.index`
- **Action**: `Modules\Hse\Presentation\Http\Controllers\HseController@certificates`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hse`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `employee_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Hse\Presentation\Http\Resources\SafetyCertificateResource`
  - `id`: `$certificate->id`
  - `employee_id`: `$certificate->employee_id`
  - `certificate_type`: `$certificate->certificate_type->value`
  - `certificate_number`: `$certificate->certificate_number`
  - `training_provider_name`: `$certificate->training_provider_name`
  - `hours_completed`: `$certificate->hours_completed`
  - `issued_at`: `$certificate->issued_at->toDateString()`
  - `expires_at`: `$certificate->expires_at?->toDateString()`
  - `document_id`: `$certificate->document_id`
  - `status`: `$certificate->statusAt(CarbonImmutable::today())->value`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hse/certificates`

- **Route Name**: `hse.certificates.store`
- **Action**: `Modules\Hse\Presentation\Http\Controllers\HseController@registerTraining`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hse`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `employee_id`
  - `certificate_type`
  - `certificate_number`
  - `training_provider_name`
  - `hours_completed` (default: `0`)
  - `issued_at`
  - `expires_at`
  - `specific_risk_class` (default: `false`)
  - `certificate_pdf_base64`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Hse\Presentation\Http\Requests\RegisterTrainingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `employee_id`: `['required', 'uuid']`
    - `certificate_type`: `['required', Rule::enum(CertificateType::class)]`
    - `certificate_number`: `['nullable', 'string', 'max:96']`
    - `training_provider_name`: `['nullable', 'string', 'max:160']`
    - `hours_completed`: `['nullable', 'numeric', 'min:0', 'max:9999']`
    - `issued_at`: `['required', 'date']`
    - `expires_at`: `['nullable', 'date', 'after_or_equal:issued_at']`
    - `specific_risk_class`: `['nullable', 'boolean']`
    - `certificate_pdf_base64`: `['nullable', 'string']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Hse\Presentation\Http\Resources\SafetyCertificateResource`
  - `id`: `$certificate->id`
  - `employee_id`: `$certificate->employee_id`
  - `certificate_type`: `$certificate->certificate_type->value`
  - `certificate_number`: `$certificate->certificate_number`
  - `training_provider_name`: `$certificate->training_provider_name`
  - `hours_completed`: `$certificate->hours_completed`
  - `issued_at`: `$certificate->issued_at->toDateString()`
  - `expires_at`: `$certificate->expires_at?->toDateString()`
  - `document_id`: `$certificate->document_id`
  - `status`: `$certificate->statusAt(CarbonImmutable::today())->value`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hse/clearance`

- **Route Name**: `hse.clearance`
- **Action**: `Modules\Hse\Presentation\Http\Controllers\HseController@clearance`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hse`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `employee_id`
  - `target_context_type`
  - `target_id`
  - `scheduled_date_time`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Hse\Presentation\Http\Requests\ClearanceCheckRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `employee_id`: `['required', 'uuid']`
    - `target_context_type`: `['required', Rule::enum(ClearanceContext::class)]`
    - `target_id`: `['required', 'string', 'max:96']`
    - `scheduled_date_time`: `['required', 'date']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($handler->handle(new ValidateEmployeeHseClearanceForDispatchQuery($this->tenantId(), (string) $request->input('employee_id'), ClearanceContext::from((string) $request->input('target_context_type')), (string) $request->input('target_id'), CarbonImmutable::parse((string) $request->input('scheduled_date_time'))))->toArray()))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hse/compliance-matrix`

- **Route Name**: `hse.compliance-matrix`
- **Action**: `Modules\Hse\Presentation\Http\Controllers\HseController@complianceMatrix`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hse`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `as_of`
  - `page` (default: `1`)
  - `per_page` (default: `25`)
  - `department_id`
  - `work_center_id`
  - `construction_site_id`
  - `status`
  - `jurisdiction`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Hse\Presentation\Http\Requests\ComplianceMatrixRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:200']`
    - `department_id`: `['nullable', 'uuid']`
    - `work_center_id`: `['nullable', 'uuid']`
    - `construction_site_id`: `['nullable', 'uuid']`
    - `status`: `['nullable', Rule::enum(TrafficLight::class)]`
    - `jurisdiction`: `['nullable', Rule::enum(Jurisdiction::class)]`
    - `as_of`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($result['data'], meta: [...$result['meta'], 'kpis' => $result['kpis']])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hse/expirations`

- **Route Name**: `hse.expirations`
- **Action**: `Modules\Hse\Presentation\Http\Controllers\HseController@expirations`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hse`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `within_days` (default: `60`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($handler->handle(new GetExpiringSafetyCertificatesAndMedicalVisitsQuery($this->tenantId(), CarbonImmutable::today(), min(365, max(1, (int) $request->query('within_days', 60))))))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hse/incidents`

- **Route Name**: `hse.incidents.index`
- **Action**: `Modules\Hse\Presentation\Http\Controllers\HseController@incidents`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hse`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Hse\Presentation\Http\Resources\IncidentReportResource`
  - `id`: `$incident->id`
  - `protocol_number`: `$incident->protocol_number`
  - `jurisdiction`: `$incident->jurisdiction->value`
  - `incident_date`: `$incident->incident_date->toIso8601String()`
  - `reported_at`: `$incident->reported_at->toIso8601String()`
  - `location_or_site_id`: `$incident->location_or_site_id`
  - `work_center_id`: `$incident->work_center_id`
  - `incident_type`: `$incident->incident_type->value`
  - `involved_employee_ids`: `$incident->involved_employee_ids_json ?? []`
  - `witness_employee_ids`: `$incident->witness_employee_ids_json ?? []`
  - `description`: `$incident->description`
  - `immediate_actions_taken`: `$incident->immediate_actions_taken`
  - `root_cause_analysis`: `$incident->root_cause_analysis_json`
  - `corrective_actions`: `$incident->corrective_actions_json ?? []`
  - `prognosis_days`: `$incident->prognosis_days`
  - `injury_dynamics`: `$incident->injury_dynamics_json`
  - `linked_insurance_claim_id`: `$incident->linked_insurance_claim_id`
  - `status`: `$incident->status->value`
  - `photo_ids`: `$incident->relationLoaded('photos') ? $incident->photos->pluck('id')->all() : $incident->photos()->pluck('id')->all()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'photos:id,incident_report_id'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hse/incidents`

- **Route Name**: `hse.incidents.store`
- **Action**: `Modules\Hse\Presentation\Http\Controllers\HseController@reportIncident`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hse`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `incident_type`
  - `incident_date`
  - `location_or_site_id`
  - `work_center_id`
  - `involved_employee_ids` (default: `[]`)
  - `witness_employee_ids` (default: `[]`)
  - `description`
  - `immediate_actions_taken`
  - `prognosis_days` (default: `0`)
  - `injury_dynamics`
  - `root_cause_analysis`
  - `corrective_actions`
  - `photos` (default: `[]`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Hse\Presentation\Http\Requests\ReportIncidentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `incident_type`: `['required', Rule::enum(IncidentType::class)]`
    - `incident_date`: `['required', 'date']`
    - `location_or_site_id`: `['nullable', 'string', 'max:96']`
    - `work_center_id`: `['nullable', 'uuid']`
    - `involved_employee_ids`: `['nullable', 'array']`
    - `involved_employee_ids.*`: `['uuid']`
    - `witness_employee_ids`: `['nullable', 'array']`
    - `witness_employee_ids.*`: `['uuid']`
    - `description`: `['required', 'string', 'max:5000']`
    - `immediate_actions_taken`: `['nullable', 'string', 'max:5000']`
    - `prognosis_days`: `['nullable', 'integer', 'min:0', 'max:3650']`
    - `injury_dynamics`: `['nullable', 'array']`
    - `injury_dynamics.activityAtTimeOfAccident`: `['required_with:injury_dynamics', 'string', 'max:255']`
    - `injury_dynamics.deviatingEvent`: `['required_with:injury_dynamics', 'string', 'max:32']`
    - `injury_dynamics.materialAgent`: `['required_with:injury_dynamics', 'string', 'max:32']`
    - `injury_dynamics.injuredBodyPartCode`: `['required_with:injury_dynamics', 'string', 'max:32']`
    - `injury_dynamics.lesionNatureCode`: `['required_with:injury_dynamics', 'string', 'max:32']`
    - `root_cause_analysis`: `['nullable', 'array']`
    - `corrective_actions`: `['nullable', 'array']`
    - `corrective_actions.*.description`: `['required', 'string', 'max:1000']`
    - `corrective_actions.*.assignee_id`: `['nullable', 'uuid']`
    - `corrective_actions.*.due_date`: `['nullable', 'date']`
    - `corrective_actions.*.verification_status`: `['nullable', 'string', 'in:open,done,verified']`
    - `photos`: `['nullable', 'array', 'max:3']`
    - `photos.*`: `['string', 'max:4500000']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Hse\Presentation\Http\Resources\IncidentReportResource`
  - `id`: `$incident->id`
  - `protocol_number`: `$incident->protocol_number`
  - `jurisdiction`: `$incident->jurisdiction->value`
  - `incident_date`: `$incident->incident_date->toIso8601String()`
  - `reported_at`: `$incident->reported_at->toIso8601String()`
  - `location_or_site_id`: `$incident->location_or_site_id`
  - `work_center_id`: `$incident->work_center_id`
  - `incident_type`: `$incident->incident_type->value`
  - `involved_employee_ids`: `$incident->involved_employee_ids_json ?? []`
  - `witness_employee_ids`: `$incident->witness_employee_ids_json ?? []`
  - `description`: `$incident->description`
  - `immediate_actions_taken`: `$incident->immediate_actions_taken`
  - `root_cause_analysis`: `$incident->root_cause_analysis_json`
  - `corrective_actions`: `$incident->corrective_actions_json ?? []`
  - `prognosis_days`: `$incident->prognosis_days`
  - `injury_dynamics`: `$incident->injury_dynamics_json`
  - `linked_insurance_claim_id`: `$incident->linked_insurance_claim_id`
  - `status`: `$incident->status->value`
  - `photo_ids`: `$incident->relationLoaded('photos') ? $incident->photos->pluck('id')->all() : $incident->photos()->pluck('id')->all()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hse/incidents/{id}/claim-draft`

- **Route Name**: `hse.incidents.claim-draft`
- **Action**: `Modules\Hse\Presentation\Http\Controllers\HseController@claimDraft`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hse`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Hse\Presentation\Http\Resources\AccidentClaimDraftResource`
  - `id`: `$draft->id`
  - `incident_report_id`: `$draft->incident_report_id`
  - `jurisdiction`: `$draft->jurisdiction->value`
  - `schema_version`: `$draft->schema_version`
  - `declaration_type`: `$draft->declaration_type`
  - `status`: `$draft->status`
  - `payload`: `$draft->payload_json`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hse/incidents/{id}/photos/{photoId}`

- **Route Name**: `hse.incidents.photo`
- **Action**: `Modules\Hse\Presentation\Http\Controllers\HseController@incidentPhoto`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hse`

#### Parametri di Route e Query String
- **Route Params**: `id`, `photoId`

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

### `GET|HEAD /api/v1/hse/medical-visits`

- **Route Name**: `hse.medical-visits.index`
- **Action**: `Modules\Hse\Presentation\Http\Controllers\HseController@medicalVisits`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hse`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `employee_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Hse\Presentation\Http\Resources\MedicalVisitResource`
  - `id`: `$visit->id`
  - `employee_id`: `$visit->employee_id`
  - `doctor_name`: `$visit->doctor_name`
  - `visit_type`: `$visit->visit_type->value`
  - `visit_date`: `$visit->visit_date->toDateString()`
  - `next_visit_due_date`: `$visit->next_visit_due_date?->toDateString()`
  - `fitness_outcome`: `$visit->fitness_outcome->value`
  - `restrictions_summary`: `$visit->restrictions_summary`
  - `certificate_document_id`: `$visit->certificate_document_id`
  - `has_clinical_notes`: `$visit->encrypted_clinical_notes_ref !== null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hse/medical-visits`

- **Route Name**: `hse.medical-visits.store`
- **Action**: `Modules\Hse\Presentation\Http\Controllers\HseController@recordMedical`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hse_medical`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `clinical_notes`
  - `employee_id`
  - `doctor_name`
  - `doctor_registration_number`
  - `visit_type`
  - `visit_date`
  - `next_visit_due_date`
  - `fitness_outcome`
  - `restrictions_summary`
  - `certificate_document_id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Hse\Presentation\Http\Requests\RecordMedicalFitnessRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `employee_id`: `['required', 'uuid']`
    - `doctor_name`: `['required', 'string', 'max:160']`
    - `doctor_registration_number`: `['nullable', 'string', 'max:64']`
    - `visit_type`: `['required', Rule::enum(VisitType::class)]`
    - `visit_date`: `['required', 'date']`
    - `next_visit_due_date`: `['nullable', 'date', 'after_or_equal:visit_date']`
    - `fitness_outcome`: `['required', Rule::enum(FitnessOutcome::class)]`
    - `restrictions_summary`: `['nullable', 'string', 'max:2000']`
    - `clinical_notes`: `['nullable', 'string', 'max:20000']`
    - `certificate_document_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Hse\Presentation\Http\Resources\MedicalVisitResource`
  - `id`: `$visit->id`
  - `employee_id`: `$visit->employee_id`
  - `doctor_name`: `$visit->doctor_name`
  - `visit_type`: `$visit->visit_type->value`
  - `visit_date`: `$visit->visit_date->toDateString()`
  - `next_visit_due_date`: `$visit->next_visit_due_date?->toDateString()`
  - `fitness_outcome`: `$visit->fitness_outcome->value`
  - `restrictions_summary`: `$visit->restrictions_summary`
  - `certificate_document_id`: `$visit->certificate_document_id`
  - `has_clinical_notes`: `$visit->encrypted_clinical_notes_ref !== null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($notes !== null && !$this->canAccessClinical('write'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hse/medical-visits/{id}/clinical-notes`

- **Route Name**: `hse.medical-visits.clinical-notes`
- **Action**: `Modules\Hse\Presentation\Http\Controllers\HseController@clinicalNotes`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hse_clinical`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(['medical_visit_id' => $id, 'clinical_notes' => $entry->encrypted_notes])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hse/ppe-distributions`

- **Route Name**: `hse.ppe.index`
- **Action**: `Modules\Hse\Presentation\Http\Controllers\HseController@ppeDistributions`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hse`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `employee_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Hse\Presentation\Http\Resources\PpeDistributionResource`
  - `id`: `$record->id`
  - `employee_id`: `$record->employee_id`
  - `product_id`: `$record->product_id`
  - `warehouse_id`: `$record->warehouse_id`
  - `lot_or_serial_id`: `$record->lot_or_serial_id`
  - `quantity`: `$record->quantity`
  - `ce_marking_standard`: `$record->ce_marking_standard`
  - `handed_over_at`: `$record->handed_over_at->toIso8601String()`
  - `replacement_due_at`: `$record->replacement_due_at?->toDateString()`
  - `employee_signature_hash`: `$record->employee_signature_hash`
  - `verbale_consegna_pdf_id`: `$record->verbale_consegna_pdf_id`
  - `delivery_status`: `$record->delivery_status->value`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hse/ppe-distributions`

- **Route Name**: `hse.ppe.store`
- **Action**: `Modules\Hse\Presentation\Http\Controllers\HseController@assignPpe`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hse`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `employee_id`
  - `product_id`
  - `warehouse_id`
  - `lot_or_serial_id`
  - `quantity`
  - `ce_marking_standard`
  - `handed_over_at`
  - `replacement_due_at`
  - `signature_payload`
  - `signature_image`
  - `locale`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Hse\Presentation\Http\Requests\AssignPpeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `employee_id`: `['required', 'uuid']`
    - `product_id`: `['required', 'uuid']`
    - `warehouse_id`: `['required', 'uuid']`
    - `lot_or_serial_id`: `['nullable', 'string', 'max:96']`
    - `quantity`: `['required', 'numeric', 'gt:0']`
    - `ce_marking_standard`: `['nullable', 'string', 'max:96']`
    - `handed_over_at`: `['nullable', 'date']`
    - `replacement_due_at`: `['nullable', 'date']`
    - `signature_payload`: `['required', 'string', 'max:200000']`
    - `signature_image`: `['nullable', 'string', 'max:2000000']`
    - `locale`: `['nullable', 'string', 'in:it-CH,de-CH,fr-CH,it-IT,en,it,de,fr']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Hse\Presentation\Http\Resources\PpeDistributionResource`
  - `id`: `$record->id`
  - `employee_id`: `$record->employee_id`
  - `product_id`: `$record->product_id`
  - `warehouse_id`: `$record->warehouse_id`
  - `lot_or_serial_id`: `$record->lot_or_serial_id`
  - `quantity`: `$record->quantity`
  - `ce_marking_standard`: `$record->ce_marking_standard`
  - `handed_over_at`: `$record->handed_over_at->toIso8601String()`
  - `replacement_due_at`: `$record->replacement_due_at?->toDateString()`
  - `employee_signature_hash`: `$record->employee_signature_hash`
  - `verbale_consegna_pdf_id`: `$record->verbale_consegna_pdf_id`
  - `delivery_status`: `$record->delivery_status->value`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hse/ppe-distributions/{id}/verbale`

- **Route Name**: `hse.ppe.verbale`
- **Action**: `Modules\Hse\Presentation\Http\Controllers\HseController@verbale`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hse`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($document === null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hse/requirement-matrices`

- **Route Name**: `hse.matrices.index`
- **Action**: `Modules\Hse\Presentation\Http\Controllers\HseController@matrices`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hse`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Hse\Presentation\Http\Resources\RequirementMatrixResource`
  - `id`: `$matrix->id`
  - `name`: `$matrix->name`
  - `jurisdiction`: `$matrix->jurisdiction->value`
  - `job_position_id`: `$matrix->job_position_id`
  - `work_center_id`: `$matrix->work_center_id`
  - `construction_site_id`: `$matrix->construction_site_id`
  - `suva_hazard_class`: `$matrix->suva_hazard_class`
  - `dvr_risk_profile_code`: `$matrix->dvr_risk_profile_code`
  - `required_training_types`: `$matrix->required_training_types_json ?? []`
  - `required_medical_exam_codes`: `$matrix->required_medical_exam_codes_json ?? []`
  - `required_ppe_product_ids`: `$matrix->required_ppe_product_ids_json ?? []`
  - `is_active`: `$matrix->is_active`
  - `version`: `$matrix->version`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hse/requirement-matrices`

- **Route Name**: `hse.matrices.store`
- **Action**: `Modules\Hse\Presentation\Http\Controllers\HseController@saveMatrix`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hse`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `name`
  - `jurisdiction`
  - `job_position_id`
  - `work_center_id`
  - `construction_site_id`
  - `suva_hazard_class`
  - `dvr_risk_profile_code`
  - `required_training_types` (default: `[]`)
  - `required_medical_exam_codes` (default: `[]`)
  - `required_ppe_product_ids` (default: `[]`)
  - `is_active` (default: `true`)
  - `expected_version`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Hse\Presentation\Http\Requests\SaveRequirementMatrixRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `['required', 'string', 'max:160']`
    - `jurisdiction`: `['required', Rule::enum(Jurisdiction::class)]`
    - `job_position_id`: `['nullable', 'uuid', 'required_without_all:work_center_id,construction_site_id']`
    - `work_center_id`: `['nullable', 'uuid']`
    - `construction_site_id`: `['nullable', 'uuid']`
    - `suva_hazard_class`: `['nullable', 'string', 'max:16']`
    - `dvr_risk_profile_code`: `['nullable', 'string', 'max:48']`
    - `required_training_types`: `['nullable', 'array']`
    - `required_training_types.*.type`: `['required', Rule::enum(CertificateType::class)]`
    - `required_training_types.*.validity_months`: `['nullable', 'integer', 'min:1', 'max:600']`
    - `required_medical_exam_codes`: `['nullable', 'array']`
    - `required_medical_exam_codes.*`: `['string', 'max:48']`
    - `required_ppe_product_ids`: `['nullable', 'array']`
    - `required_ppe_product_ids.*`: `['uuid']`
    - `is_active`: `['nullable', 'boolean']`
    - `expected_version`: `['nullable', 'integer', 'min:1']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Hse\Presentation\Http\Resources\RequirementMatrixResource`
  - `id`: `$matrix->id`
  - `name`: `$matrix->name`
  - `jurisdiction`: `$matrix->jurisdiction->value`
  - `job_position_id`: `$matrix->job_position_id`
  - `work_center_id`: `$matrix->work_center_id`
  - `construction_site_id`: `$matrix->construction_site_id`
  - `suva_hazard_class`: `$matrix->suva_hazard_class`
  - `dvr_risk_profile_code`: `$matrix->dvr_risk_profile_code`
  - `required_training_types`: `$matrix->required_training_types_json ?? []`
  - `required_medical_exam_codes`: `$matrix->required_medical_exam_codes_json ?? []`
  - `required_ppe_product_ids`: `$matrix->required_ppe_product_ids_json ?? []`
  - `is_active`: `$matrix->is_active`
  - `version`: `$matrix->version`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/hse/requirement-matrices/{id}`

- **Route Name**: `hse.matrices.update`
- **Action**: `Modules\Hse\Presentation\Http\Controllers\HseController@saveMatrix`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hse`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `name`
  - `jurisdiction`
  - `job_position_id`
  - `work_center_id`
  - `construction_site_id`
  - `suva_hazard_class`
  - `dvr_risk_profile_code`
  - `required_training_types` (default: `[]`)
  - `required_medical_exam_codes` (default: `[]`)
  - `required_ppe_product_ids` (default: `[]`)
  - `is_active` (default: `true`)
  - `expected_version`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Hse\Presentation\Http\Requests\SaveRequirementMatrixRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `['required', 'string', 'max:160']`
    - `jurisdiction`: `['required', Rule::enum(Jurisdiction::class)]`
    - `job_position_id`: `['nullable', 'uuid', 'required_without_all:work_center_id,construction_site_id']`
    - `work_center_id`: `['nullable', 'uuid']`
    - `construction_site_id`: `['nullable', 'uuid']`
    - `suva_hazard_class`: `['nullable', 'string', 'max:16']`
    - `dvr_risk_profile_code`: `['nullable', 'string', 'max:48']`
    - `required_training_types`: `['nullable', 'array']`
    - `required_training_types.*.type`: `['required', Rule::enum(CertificateType::class)]`
    - `required_training_types.*.validity_months`: `['nullable', 'integer', 'min:1', 'max:600']`
    - `required_medical_exam_codes`: `['nullable', 'array']`
    - `required_medical_exam_codes.*`: `['string', 'max:48']`
    - `required_ppe_product_ids`: `['nullable', 'array']`
    - `required_ppe_product_ids.*`: `['uuid']`
    - `is_active`: `['nullable', 'boolean']`
    - `expected_version`: `['nullable', 'integer', 'min:1']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Hse\Presentation\Http\Resources\RequirementMatrixResource`
  - `id`: `$matrix->id`
  - `name`: `$matrix->name`
  - `jurisdiction`: `$matrix->jurisdiction->value`
  - `job_position_id`: `$matrix->job_position_id`
  - `work_center_id`: `$matrix->work_center_id`
  - `construction_site_id`: `$matrix->construction_site_id`
  - `suva_hazard_class`: `$matrix->suva_hazard_class`
  - `dvr_risk_profile_code`: `$matrix->dvr_risk_profile_code`
  - `required_training_types`: `$matrix->required_training_types_json ?? []`
  - `required_medical_exam_codes`: `$matrix->required_medical_exam_codes_json ?? []`
  - `required_ppe_product_ids`: `$matrix->required_ppe_product_ids_json ?? []`
  - `is_active`: `$matrix->is_active`
  - `version`: `$matrix->version`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/hse/toolbox-talks`

- **Route Name**: `hse.toolbox-talks.store`
- **Action**: `Modules\Hse\Presentation\Http\Controllers\HseController@toolBoxTalk`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hse`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `topic`
  - `site_or_work_center`
  - `checklist_points` (default: `[]`)
  - `supervisor_employee_id`
  - `conducted_at`
  - `attendances`
  - `talk_id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Hse\Presentation\Http\Requests\ToolBoxTalkRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `talk_id`: `['nullable', 'uuid']`
    - `topic`: `['required', 'string', 'max:200']`
    - `site_or_work_center`: `['nullable', 'string', 'max:160']`
    - `checklist_points`: `['nullable', 'array']`
    - `checklist_points.*`: `['string', 'max:300']`
    - `supervisor_employee_id`: `['nullable', 'uuid']`
    - `conducted_at`: `['required', 'date']`
    - `attendances`: `['required', 'array', 'min:1', 'max:500']`
    - `attendances.*.employee_id`: `['required', 'uuid']`
    - `attendances.*.signature_payload`: `['required', 'string', 'max:200000']`
    - `attendances.*.signature_image`: `['nullable', 'string', 'max:2000000']`
    - `attendances.*.signed_at`: `['required', 'date']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `successResponse(['id' => $talk->id, 'topic' => $talk->topic, 'attendees' => $talk->attendances->count()], statusCode: Response::HTTP_CREATED)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

