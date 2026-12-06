# Modulo: PRIVATE SCHOOL MANAGEMENT

Totale endpoint: **29**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/private-schools/academic-years` | `-` | `Modules\PrivateSchoolManagement\Http\Controllers\AcademicSetupController@indexAcademicYears` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_school` |
| `POST` | `/api/v1/private-schools/academic-years` | `-` | `Modules\PrivateSchoolManagement\Http\Controllers\AcademicSetupController@storeAcademicYear` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_school` |
| `GET|HEAD` | `/api/v1/private-schools/classes` | `-` | `Modules\PrivateSchoolManagement\Http\Controllers\AcademicSetupController@indexClasses` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_school` |
| `POST` | `/api/v1/private-schools/classes` | `-` | `Modules\PrivateSchoolManagement\Http\Controllers\AcademicSetupController@storeClass` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_school` |
| `GET|HEAD` | `/api/v1/private-schools/enrollments` | `-` | `Modules\PrivateSchoolManagement\Http\Controllers\EnrollmentTuitionController@indexContracts` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_school` |
| `POST` | `/api/v1/private-schools/enrollments` | `-` | `Modules\PrivateSchoolManagement\Http\Controllers\EnrollmentTuitionController@storeContract` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_school` |
| `POST` | `/api/v1/private-schools/enrollments/{contract}/override-arrears` | `-` | `Modules\PrivateSchoolManagement\Http\Controllers\EnrollmentTuitionController@overrideArrearsLock` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_school` |
| `GET|HEAD` | `/api/v1/private-schools/exports` | `-` | `Modules\PrivateSchoolManagement\Http\Controllers\MinisterialExportController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_school` |
| `POST` | `/api/v1/private-schools/exports/ade-730` | `-` | `Modules\PrivateSchoolManagement\Http\Controllers\MinisterialExportController@exportAde730` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_school` |
| `POST` | `/api/v1/private-schools/exports/sidi-mim` | `-` | `Modules\PrivateSchoolManagement\Http\Controllers\MinisterialExportController@exportSidiMim` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_school` |
| `POST` | `/api/v1/private-schools/exports/ust-bfs` | `-` | `Modules\PrivateSchoolManagement\Http\Controllers\MinisterialExportController@exportUstBfs` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_school` |
| `GET|HEAD` | `/api/v1/private-schools/installments` | `-` | `Modules\PrivateSchoolManagement\Http\Controllers\EnrollmentTuitionController@indexInstallments` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_school` |
| `POST` | `/api/v1/private-schools/installments/{installment}/pay` | `-` | `Modules\PrivateSchoolManagement\Http\Controllers\EnrollmentTuitionController@markInstallmentPaid` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_school` |
| `POST` | `/api/v1/private-schools/metered-consumptions` | `-` | `Modules\PrivateSchoolManagement\Http\Controllers\EnrollmentTuitionController@storeMeteredConsumption` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_school` |
| `POST` | `/api/v1/private-schools/register/attendance` | `-` | `Modules\PrivateSchoolManagement\Http\Controllers\ClassRegisterController@recordAttendance` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_school` |
| `POST` | `/api/v1/private-schools/register/attendance/{attendanceLog}/justify` | `-` | `Modules\PrivateSchoolManagement\Http\Controllers\ClassRegisterController@justifyAttendance` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_school` |
| `POST` | `/api/v1/private-schools/register/attendance/{attendanceLog}/review` | `-` | `Modules\PrivateSchoolManagement\Http\Controllers\ClassRegisterController@reviewJustification` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_school` |
| `POST` | `/api/v1/private-schools/register/conference-slots` | `-` | `Modules\PrivateSchoolManagement\Http\Controllers\ClassRegisterController@storeConferenceSlot` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_school` |
| `POST` | `/api/v1/private-schools/register/conference-slots/{slot}/book` | `-` | `Modules\PrivateSchoolManagement\Http\Controllers\ClassRegisterController@bookConferenceSlot` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_school` |
| `POST` | `/api/v1/private-schools/register/grades` | `-` | `Modules\PrivateSchoolManagement\Http\Controllers\ClassRegisterController@storeGrade` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_school` |
| `POST` | `/api/v1/private-schools/register/lessons` | `-` | `Modules\PrivateSchoolManagement\Http\Controllers\ClassRegisterController@signInLesson` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_school` |
| `GET|HEAD` | `/api/v1/private-schools/report-cards` | `-` | `Modules\PrivateSchoolManagement\Http\Controllers\ReportCardScrutinyController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_school` |
| `POST` | `/api/v1/private-schools/report-cards` | `-` | `Modules\PrivateSchoolManagement\Http\Controllers\ReportCardScrutinyController@storeScrutiny` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_school` |
| `POST` | `/api/v1/private-schools/report-cards/{reportCard}/ratify-publish` | `-` | `Modules\PrivateSchoolManagement\Http\Controllers\ReportCardScrutinyController@ratifyAndPublish` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_school` |
| `POST` | `/api/v1/private-schools/report-cards/{reportCard}/read-receipt` | `-` | `Modules\PrivateSchoolManagement\Http\Controllers\ReportCardScrutinyController@markFamilyRead` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_school` |
| `GET|HEAD` | `/api/v1/private-schools/subjects` | `-` | `Modules\PrivateSchoolManagement\Http\Controllers\AcademicSetupController@indexSubjects` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_school` |
| `POST` | `/api/v1/private-schools/subjects` | `-` | `Modules\PrivateSchoolManagement\Http\Controllers\AcademicSetupController@storeSubject` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_school` |
| `GET|HEAD` | `/api/v1/private-schools/teacher-assignments` | `-` | `Modules\PrivateSchoolManagement\Http\Controllers\AcademicSetupController@indexTeacherAssignments` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_school` |
| `POST` | `/api/v1/private-schools/teacher-assignments` | `-` | `Modules\PrivateSchoolManagement\Http\Controllers\AcademicSetupController@storeTeacherAssignment` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_school` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/private-schools/academic-years`

- **Route Name**: `-`
- **Action**: `Modules\PrivateSchoolManagement\Http\Controllers\AcademicSetupController@indexAcademicYears`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_school`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $years])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/private-schools/academic-years`

- **Route Name**: `-`
- **Action**: `Modules\PrivateSchoolManagement\Http\Controllers\AcademicSetupController@storeAcademicYear`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_school`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `code`: `['required', 'string', 'max:32']`
  - `name`: `['required', 'string', 'max:120']`
  - `start_date`: `['required', 'date']`
  - `end_date`: `['required', 'date', 'after:start_date']`
  - `is_active`: `['sometimes', 'boolean']`
  - `grading_system`: `['sometimes', 'string', 'in:it_decimal,ch_half_point,ib_diploma,a_level']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $year], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/private-schools/classes`

- **Route Name**: `-`
- **Action**: `Modules\PrivateSchoolManagement\Http\Controllers\AcademicSetupController@indexClasses`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_school`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `academic_year_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $classes])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/private-schools/classes`

- **Route Name**: `-`
- **Action**: `Modules\PrivateSchoolManagement\Http\Controllers\AcademicSetupController@storeClass`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_school`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `academic_year_id`: `['required', 'uuid']`
  - `code`: `['required', 'string', 'max:32']`
  - `name`: `['required', 'string', 'max:120']`
  - `school_level`: `['required', 'string', 'max:48']`
  - `section`: `['nullable', 'string', 'max:16']`
  - `track_code`: `['nullable', 'string', 'max:32']`
  - `capacity`: `['sometimes', 'integer', 'min:1']`
  - `homeroom_teacher_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $schoolClass], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/private-schools/enrollments`

- **Route Name**: `-`
- **Action**: `Modules\PrivateSchoolManagement\Http\Controllers\EnrollmentTuitionController@indexContracts`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_school`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $contracts])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['student.guardians', 'schoolClass', 'installments']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/private-schools/enrollments`

- **Route Name**: `-`
- **Action**: `Modules\PrivateSchoolManagement\Http\Controllers\EnrollmentTuitionController@storeContract`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_school`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `academic_year_id`: `['required', 'uuid']`
  - `class_id`: `['required', 'uuid']`
  - `contract_number`: `['required', 'string', 'max:48']`
  - `school_level`: `['required', 'string', 'max:48']`
  - `fiscal_regime`: `['required', 'string', 'in:IT,CH']`
  - `annual_tuition_cents`: `['required', 'integer', 'min:0']`
  - `sibling_discount_cents`: `['sometimes', 'integer', 'min:0']`
  - `scholarship_cents`: `['sometimes', 'integer', 'min:0']`
  - `boarding_package_cents`: `['sometimes', 'integer', 'min:0']`
  - `optional_services_cents`: `['sometimes', 'integer', 'min:0']`
  - `installment_count`: `['sometimes', 'integer', 'min:1', 'max:12']`
  - `payment_rail`: `['sometimes', 'string', 'in:sepa_sdd,ch_lsv,ch_qr_bill,pagopa']`
  - `first_due_date`: `['required', 'date']`
  - `student`: `['required', 'array']`
  - `student.student_code`: `['required', 'string', 'max:32']`
  - `student.first_name`: `['required', 'string', 'max:100']`
  - `student.last_name`: `['required', 'string', 'max:100']`
  - `student.birth_date`: `['required', 'date']`
  - `student.fiscal_code`: `['nullable', 'string', 'max:32']`
  - `student.nationality`: `['sometimes', 'string', 'max:8']`
  - `guardians`: `['sometimes', 'array']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $contract->load(['student.guardians', 'installments'])], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['student.guardians', 'installments']`
- **Service / Action Calls**: `$this->tuitionService->calculateNetAnnualTotalCents()`, `$this->tuitionService->generateInstallments()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/private-schools/enrollments/{contract}/override-arrears`

- **Route Name**: `-`
- **Action**: `Modules\PrivateSchoolManagement\Http\Controllers\EnrollmentTuitionController@overrideArrearsLock`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_school`

#### Parametri di Route e Query String
- **Route Params**: `contract`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `reason`: `['required', 'string', 'max:500']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $updated])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->arrearsService->overrideLock()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/private-schools/exports`

- **Route Name**: `-`
- **Action**: `Modules\PrivateSchoolManagement\Http\Controllers\MinisterialExportController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_school`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $exports])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/private-schools/exports/ade-730`

- **Route Name**: `-`
- **Action**: `Modules\PrivateSchoolManagement\Http\Controllers\MinisterialExportController@exportAde730`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_school`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `tax_year`: `['required', 'integer', 'min:2020', 'max:2100']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $export], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->exportService->generateAde730Export()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/private-schools/exports/sidi-mim`

- **Route Name**: `-`
- **Action**: `Modules\PrivateSchoolManagement\Http\Controllers\MinisterialExportController@exportSidiMim`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_school`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `academic_year_id`: `['required', 'uuid']`
  - `format`: `['sometimes', 'string', 'in:csv,xml']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $export], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->exportService->generateSidiMimExport()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/private-schools/exports/ust-bfs`

- **Route Name**: `-`
- **Action**: `Modules\PrivateSchoolManagement\Http\Controllers\MinisterialExportController@exportUstBfs`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_school`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `academic_year_id`: `['required', 'uuid']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $export], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->exportService->generateUstBfsExport()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/private-schools/installments`

- **Route Name**: `-`
- **Action**: `Modules\PrivateSchoolManagement\Http\Controllers\EnrollmentTuitionController@indexInstallments`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_school`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `status`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $installments])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['contract.student', 'guardian']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/private-schools/installments/{installment}/pay`

- **Route Name**: `-`
- **Action**: `Modules\PrivateSchoolManagement\Http\Controllers\EnrollmentTuitionController@markInstallmentPaid`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_school`

#### Parametri di Route e Query String
- **Route Params**: `installment`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `paid_amount_cents`: `['required', 'integer', 'min:1']`
  - `payment_reference`: `['nullable', 'string', 'max:120']`
  - `paid_at`: `['sometimes', 'date']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $installment])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/private-schools/metered-consumptions`

- **Route Name**: `-`
- **Action**: `Modules\PrivateSchoolManagement\Http\Controllers\EnrollmentTuitionController@storeMeteredConsumption`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_school`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `contract_id`: `['required', 'uuid']`
  - `service_type`: `['required', 'string', 'max:48']`
  - `consumption_date`: `['required', 'date']`
  - `description`: `['required', 'string', 'max:200']`
  - `quantity`: `['required', 'integer', 'min:1']`
  - `unit_price_cents`: `['required', 'integer', 'min:0']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $consumption], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/private-schools/register/attendance`

- **Route Name**: `-`
- **Action**: `Modules\PrivateSchoolManagement\Http\Controllers\ClassRegisterController@recordAttendance`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_school`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `lesson_id`: `['nullable', 'uuid']`
  - `student_id`: `['required', 'uuid']`
  - `class_id`: `['required', 'uuid']`
  - `attendance_date`: `['required', 'date']`
  - `status`: `['required', 'string', 'in:present,absent,late_entry,early_exit']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `response()->json(['message' => 'Forbidden'], 403)`
- **Inline Response**: `response()->json(['data' => $log], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->registerPolicy->accessClassDidactics()`
- **Eventi / Job**: `StudentAttendanceRecorded`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($user === null || !$this->registerPolicy->accessClassDidactics($user, $validated['class_id']))`
  - Branch: `if ($validated['status'] !== 'present')`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/private-schools/register/attendance/{attendanceLog}/justify`

- **Route Name**: `-`
- **Action**: `Modules\PrivateSchoolManagement\Http\Controllers\ClassRegisterController@justifyAttendance`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_school`

#### Parametri di Route e Query String
- **Route Params**: `attendanceLog`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `justification_reason`: `['required', 'string', 'max:64']`
  - `justification_notes`: `['nullable', 'string']`
  - `guardian_id`: `['required', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $attendanceLog])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/private-schools/register/attendance/{attendanceLog}/review`

- **Route Name**: `-`
- **Action**: `Modules\PrivateSchoolManagement\Http\Controllers\ClassRegisterController@reviewJustification`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_school`

#### Parametri di Route e Query String
- **Route Params**: `attendanceLog`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `decision`: `['required', 'string', 'in:approved,rejected']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['message' => 'Forbidden'], 403)`
- **Inline Response**: `response()->json(['data' => $attendanceLog])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->registerPolicy->accessClassDidactics()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($user === null || !$this->registerPolicy->accessClassDidactics($user, $attendanceLog->class_id))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/private-schools/register/conference-slots`

- **Route Name**: `-`
- **Action**: `Modules\PrivateSchoolManagement\Http\Controllers\ClassRegisterController@storeConferenceSlot`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_school`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `academic_year_id`: `['required', 'uuid']`
  - `slot_date`: `['required', 'date']`
  - `start_time`: `['required', 'string', 'max:10']`
  - `end_time`: `['required', 'string', 'max:10']`
  - `max_bookings`: `['sometimes', 'integer', 'min:1']`
  - `location_or_link`: `['nullable', 'string', 'max:255']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $slot], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/private-schools/register/conference-slots/{slot}/book`

- **Route Name**: `-`
- **Action**: `Modules\PrivateSchoolManagement\Http\Controllers\ClassRegisterController@bookConferenceSlot`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_school`

#### Parametri di Route e Query String
- **Route Params**: `slot`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `student_id`: `['required', 'uuid']`
  - `guardian_id`: `['required', 'uuid']`
  - `notes`: `['nullable', 'string']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['message' => 'Slot is fully booked'], 422)`
- **Inline Response**: `response()->json(['data' => $booking], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($currentCount >= $slot->max_bookings)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/private-schools/register/grades`

- **Route Name**: `-`
- **Action**: `Modules\PrivateSchoolManagement\Http\Controllers\ClassRegisterController@storeGrade`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_school`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `academic_year_id`: `['required', 'uuid']`
  - `student_id`: `['required', 'uuid']`
  - `class_id`: `['required', 'uuid']`
  - `subject_id`: `['required', 'uuid']`
  - `term_period`: `['required', 'string', 'max:32']`
  - `grading_system`: `['required', 'string', 'in:it_decimal,ch_half_point,ib_diploma,a_level']`
  - `raw_value`: `['required', 'string', 'max:16']`
  - `weight`: `['sometimes', 'numeric', 'min:0.1']`
  - `category`: `['sometimes', 'string', 'max:32']`
  - `notes`: `['nullable', 'string']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `response()->json(['message' => 'Forbidden'], 403)`
- **Inline Response**: `response()->json(['data' => $grade], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->registerPolicy->accessClassDidactics()`, `$this->gradingService->normalizeScore()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($user === null || !$this->registerPolicy->accessClassDidactics($user, $validated['class_id'], $validated['subject_id']))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/private-schools/register/lessons`

- **Route Name**: `-`
- **Action**: `Modules\PrivateSchoolManagement\Http\Controllers\ClassRegisterController@signInLesson`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_school`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `academic_year_id`: `['required', 'uuid']`
  - `class_id`: `['required', 'uuid']`
  - `subject_id`: `['required', 'uuid']`
  - `lesson_date`: `['required', 'date']`
  - `hour_slot`: `['required', 'integer', 'min:1', 'max:12']`
  - `topic_covered`: `['required', 'string']`
  - `homework_assigned`: `['nullable', 'string']`
  - `disciplinary_notes`: `['nullable', 'string']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `response()->json(['message' => 'Forbidden'], 403)`
- **Inline Response**: `response()->json(['data' => $lesson], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->registerPolicy->accessClassDidactics()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($user === null || !$this->registerPolicy->accessClassDidactics($user, $validated['class_id'], $validated['subject_id']))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/private-schools/report-cards`

- **Route Name**: `-`
- **Action**: `Modules\PrivateSchoolManagement\Http\Controllers\ReportCardScrutinyController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_school`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `class_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $cards])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['student', 'subjects.subject']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/private-schools/report-cards`

- **Route Name**: `-`
- **Action**: `Modules\PrivateSchoolManagement\Http\Controllers\ReportCardScrutinyController@storeScrutiny`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_school`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `academic_year_id`: `['required', 'uuid']`
  - `student_id`: `['required', 'uuid']`
  - `class_id`: `['required', 'uuid']`
  - `term_period`: `['required', 'string', 'max:32']`
  - `conduct_grade`: `['nullable', 'numeric', 'min:1', 'max:10']`
  - `school_credits`: `['nullable', 'integer', 'min:0', 'max:40']`
  - `global_evaluation`: `['nullable', 'string']`
  - `outcome`: `['required', 'string', 'in:promoted,remediation,retained']`
  - `subjects`: `['required', 'array']`
  - `subjects.*.subject_id`: `['required', 'uuid']`
  - `subjects.*.proposed_mark`: `['nullable', 'numeric']`
  - `subjects.*.ratified_mark`: `['nullable', 'numeric']`
  - `subjects.*.teacher_notes`: `['nullable', 'string']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $card->load('subjects')], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'subjects'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/private-schools/report-cards/{reportCard}/ratify-publish`

- **Route Name**: `-`
- **Action**: `Modules\PrivateSchoolManagement\Http\Controllers\ReportCardScrutinyController@ratifyAndPublish`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_school`

#### Parametri di Route e Query String
- **Route Params**: `reportCard`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $reportCard])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/private-schools/report-cards/{reportCard}/read-receipt`

- **Route Name**: `-`
- **Action**: `Modules\PrivateSchoolManagement\Http\Controllers\ReportCardScrutinyController@markFamilyRead`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_school`

#### Parametri di Route e Query String
- **Route Params**: `reportCard`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $reportCard])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($reportCard->family_read_at === null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/private-schools/subjects`

- **Route Name**: `-`
- **Action**: `Modules\PrivateSchoolManagement\Http\Controllers\AcademicSetupController@indexSubjects`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_school`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $subjects])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/private-schools/subjects`

- **Route Name**: `-`
- **Action**: `Modules\PrivateSchoolManagement\Http\Controllers\AcademicSetupController@storeSubject`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_school`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `code`: `['required', 'string', 'max:32']`
  - `name`: `['required', 'string', 'max:120']`
  - `school_level`: `['required', 'string', 'max:48']`
  - `default_weight`: `['sometimes', 'numeric', 'min:0.1']`
  - `is_mandatory`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $subject], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/private-schools/teacher-assignments`

- **Route Name**: `-`
- **Action**: `Modules\PrivateSchoolManagement\Http\Controllers\AcademicSetupController@indexTeacherAssignments`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_school`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $assignments])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['schoolClass', 'subject']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/private-schools/teacher-assignments`

- **Route Name**: `-`
- **Action**: `Modules\PrivateSchoolManagement\Http\Controllers\AcademicSetupController@storeTeacherAssignment`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:private_school`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `academic_year_id`: `['required', 'uuid']`
  - `class_id`: `['required', 'uuid']`
  - `subject_id`: `['required', 'uuid']`
  - `teacher_id`: `['required', 'uuid']`
  - `weekly_hours`: `['sometimes', 'integer', 'min:1']`
  - `is_council_member`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $assignment], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

