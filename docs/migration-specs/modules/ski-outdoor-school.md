# Modulo: SKI OUTDOOR SCHOOL

Totale endpoint: **48**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `DELETE` | `/api/v1/ski-school/availability/{id}` | `ski-school.availability.destroy` | `Modules\SkiOutdoorSchool\Http\Controllers\InstructorController@removeAvailability` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ski_school` |
| `GET|HEAD` | `/api/v1/ski-school/courses` | `ski-school.courses.index` | `Modules\SkiOutdoorSchool\Http\Controllers\CourseController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ski_school` |
| `POST` | `/api/v1/ski-school/courses` | `ski-school.courses.store` | `Modules\SkiOutdoorSchool\Http\Controllers\CourseController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ski_school` |
| `GET|HEAD` | `/api/v1/ski-school/courses/{id}` | `ski-school.courses.show` | `Modules\SkiOutdoorSchool\Http\Controllers\CourseController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ski_school` |
| `PUT` | `/api/v1/ski-school/courses/{id}` | `ski-school.courses.update` | `Modules\SkiOutdoorSchool\Http\Controllers\CourseController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ski_school` |
| `POST` | `/api/v1/ski-school/courses/{id}/attendance` | `ski-school.courses.attendance` | `Modules\SkiOutdoorSchool\Http\Controllers\CourseController@attendance` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ski_school` |
| `GET|HEAD` | `/api/v1/ski-school/courses/{id}/bibs` | `ski-school.courses.bibs` | `Modules\SkiOutdoorSchool\Http\Controllers\CourseController@bibs` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ski_school` |
| `POST` | `/api/v1/ski-school/courses/{id}/enrollments` | `ski-school.courses.enroll` | `Modules\SkiOutdoorSchool\Http\Controllers\CourseController@enroll` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ski_school` |
| `POST` | `/api/v1/ski-school/courses/{id}/status` | `ski-school.courses.status` | `Modules\SkiOutdoorSchool\Http\Controllers\CourseController@status` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ski_school` |
| `GET|HEAD` | `/api/v1/ski-school/dashboard/stats` | `ski-school.dashboard.stats` | `Modules\SkiOutdoorSchool\Http\Controllers\OverviewController@stats` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ski_school` |
| `DELETE` | `/api/v1/ski-school/enrollments/{id}` | `ski-school.enrollments.withdraw` | `Modules\SkiOutdoorSchool\Http\Controllers\CourseController@withdraw` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ski_school` |
| `POST` | `/api/v1/ski-school/enrollments/{id}/invoice` | `ski-school.enrollments.invoice` | `Modules\SkiOutdoorSchool\Http\Controllers\CourseController@invoice` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ski_school` |
| `PUT` | `/api/v1/ski-school/enrollments/{id}/package` | `ski-school.enrollments.package` | `Modules\SkiOutdoorSchool\Http\Controllers\CourseController@package` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ski_school` |
| `GET|HEAD` | `/api/v1/ski-school/instructors` | `ski-school.instructors.index` | `Modules\SkiOutdoorSchool\Http\Controllers\InstructorController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ski_school` |
| `POST` | `/api/v1/ski-school/instructors` | `ski-school.instructors.store` | `Modules\SkiOutdoorSchool\Http\Controllers\InstructorController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ski_school` |
| `GET|HEAD` | `/api/v1/ski-school/instructors/{id}` | `ski-school.instructors.show` | `Modules\SkiOutdoorSchool\Http\Controllers\InstructorController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ski_school` |
| `PUT` | `/api/v1/ski-school/instructors/{id}` | `ski-school.instructors.update` | `Modules\SkiOutdoorSchool\Http\Controllers\InstructorController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ski_school` |
| `DELETE` | `/api/v1/ski-school/instructors/{id}` | `ski-school.instructors.destroy` | `Modules\SkiOutdoorSchool\Http\Controllers\InstructorController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ski_school` |
| `POST` | `/api/v1/ski-school/instructors/{id}/availability` | `ski-school.availability.store` | `Modules\SkiOutdoorSchool\Http\Controllers\InstructorController@addAvailability` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ski_school` |
| `GET|HEAD` | `/api/v1/ski-school/lessons` | `ski-school.lessons.index` | `Modules\SkiOutdoorSchool\Http\Controllers\LessonController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ski_school` |
| `POST` | `/api/v1/ski-school/lessons` | `ski-school.lessons.store` | `Modules\SkiOutdoorSchool\Http\Controllers\LessonController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ski_school` |
| `GET|HEAD` | `/api/v1/ski-school/lessons/{id}` | `ski-school.lessons.show` | `Modules\SkiOutdoorSchool\Http\Controllers\LessonController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ski_school` |
| `POST` | `/api/v1/ski-school/lessons/{id}/assign` | `ski-school.lessons.assign` | `Modules\SkiOutdoorSchool\Http\Controllers\LessonController@assign` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ski_school` |
| `POST` | `/api/v1/ski-school/lessons/{id}/cancel` | `ski-school.lessons.cancel` | `Modules\SkiOutdoorSchool\Http\Controllers\LessonController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ski_school` |
| `POST` | `/api/v1/ski-school/lessons/{id}/complete` | `ski-school.lessons.complete` | `Modules\SkiOutdoorSchool\Http\Controllers\LessonController@complete` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ski_school` |
| `POST` | `/api/v1/ski-school/lessons/{id}/invoice` | `ski-school.lessons.invoice` | `Modules\SkiOutdoorSchool\Http\Controllers\LessonController@invoice` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ski_school` |
| `PUT` | `/api/v1/ski-school/lessons/{id}/package` | `ski-school.lessons.package` | `Modules\SkiOutdoorSchool\Http\Controllers\LessonController@package` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ski_school` |
| `PUT` | `/api/v1/ski-school/lessons/{id}/reschedule` | `ski-school.lessons.reschedule` | `Modules\SkiOutdoorSchool\Http\Controllers\LessonController@reschedule` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ski_school` |
| `GET|HEAD` | `/api/v1/ski-school/level-board` | `ski-school.level-board` | `Modules\SkiOutdoorSchool\Http\Controllers\CourseController@levelBoard` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ski_school` |
| `PUT` | `/api/v1/ski-school/package-items/{id}` | `ski-school.package-items.update` | `Modules\SkiOutdoorSchool\Http\Controllers\LessonController@updateItem` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ski_school` |
| `GET|HEAD` | `/api/v1/ski-school/payout-statements` | `ski-school.statements.index` | `Modules\SkiOutdoorSchool\Http\Controllers\PayoutController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ski_school` |
| `POST` | `/api/v1/ski-school/payout-statements/generate` | `ski-school.statements.generate` | `Modules\SkiOutdoorSchool\Http\Controllers\PayoutController@generate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ski_school` |
| `GET|HEAD` | `/api/v1/ski-school/payout-statements/{id}` | `ski-school.statements.show` | `Modules\SkiOutdoorSchool\Http\Controllers\PayoutController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ski_school` |
| `DELETE` | `/api/v1/ski-school/payout-statements/{id}` | `ski-school.statements.destroy` | `Modules\SkiOutdoorSchool\Http\Controllers\PayoutController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ski_school` |
| `POST` | `/api/v1/ski-school/payout-statements/{id}/issue` | `ski-school.statements.issue` | `Modules\SkiOutdoorSchool\Http\Controllers\PayoutController@issue` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ski_school` |
| `POST` | `/api/v1/ski-school/payout-statements/{id}/pay` | `ski-school.statements.pay` | `Modules\SkiOutdoorSchool\Http\Controllers\PayoutController@pay` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ski_school` |
| `GET|HEAD` | `/api/v1/ski-school/payout-statements/{id}/pdf` | `ski-school.statements.pdf` | `Modules\SkiOutdoorSchool\Http\Controllers\PayoutController@pdf` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ski_school` |
| `GET|HEAD` | `/api/v1/ski-school/payouts/summary` | `ski-school.payouts.summary` | `Modules\SkiOutdoorSchool\Http\Controllers\PayoutController@summary` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ski_school` |
| `GET|HEAD` | `/api/v1/ski-school/planning/board` | `ski-school.planning.board` | `Modules\SkiOutdoorSchool\Http\Controllers\PlanningController@board` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ski_school` |
| `GET|HEAD` | `/api/v1/ski-school/planning/rotation` | `ski-school.planning.rotation` | `Modules\SkiOutdoorSchool\Http\Controllers\PlanningController@rotation` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ski_school` |
| `GET|HEAD` | `/api/v1/ski-school/public/{slug}/availability` | `ski-school.public.availability` | `Modules\SkiOutdoorSchool\Http\Controllers\PublicBookingController@availability` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:30,1, Modules\SkiOutdoorSchool\Http\Middleware\ResolvePublicSchool` |
| `GET|HEAD` | `/api/v1/ski-school/public/{slug}/catalogue` | `ski-school.public.catalogue` | `Modules\SkiOutdoorSchool\Http\Controllers\PublicBookingController@catalogue` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:30,1, Modules\SkiOutdoorSchool\Http\Middleware\ResolvePublicSchool` |
| `GET|HEAD` | `/api/v1/ski-school/public/{slug}/courses` | `ski-school.public.courses` | `Modules\SkiOutdoorSchool\Http\Controllers\PublicBookingController@courses` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:30,1, Modules\SkiOutdoorSchool\Http\Middleware\ResolvePublicSchool` |
| `POST` | `/api/v1/ski-school/public/{slug}/courses/{courseId}/enrollments` | `ski-school.public.enroll` | `Modules\SkiOutdoorSchool\Http\Controllers\PublicBookingController@enroll` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:30,1, Modules\SkiOutdoorSchool\Http\Middleware\ResolvePublicSchool` |
| `POST` | `/api/v1/ski-school/public/{slug}/lessons` | `ski-school.public.lessons` | `Modules\SkiOutdoorSchool\Http\Controllers\PublicBookingController@bookLesson` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:30,1, Modules\SkiOutdoorSchool\Http\Middleware\ResolvePublicSchool` |
| `GET|HEAD` | `/api/v1/ski-school/reference` | `ski-school.reference` | `Modules\SkiOutdoorSchool\Http\Controllers\OverviewController@reference` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ski_school` |
| `PUT` | `/api/v1/ski-school/settings` | `ski-school.settings.update` | `Modules\SkiOutdoorSchool\Http\Controllers\OverviewController@updateSettings` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ski_school` |
| `POST` | `/api/v1/ski-school/students/transfer` | `ski-school.students.transfer` | `Modules\SkiOutdoorSchool\Http\Controllers\CourseController@transfer` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ski_school` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `DELETE /api/v1/ski-school/availability/{id}`

- **Route Name**: `ski-school.availability.destroy`
- **Action**: `Modules\SkiOutdoorSchool\Http\Controllers\InstructorController@removeAvailability`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ski_school`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('availability_removed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/ski-school/courses`

- **Route Name**: `ski-school.courses.index`
- **Action**: `Modules\SkiOutdoorSchool\Http\Controllers\CourseController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ski_school`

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

### `POST /api/v1/ski-school/courses`

- **Route Name**: `ski-school.courses.store`
- **Action**: `Modules\SkiOutdoorSchool\Http\Controllers\CourseController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ski_school`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SkiOutdoorSchool\Http\Requests\SaveCourseRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `['nullable', 'string', 'max:40']`
    - `discipline`: `['required', Rule::in(Discipline::values())]`
    - `level_id`: `['required', 'uuid', $this->levelExists()]`
    - `instructor_id`: `['nullable', 'uuid', $this->inTenant('ski_instructors')]`
    - `language_code`: `['required', 'string', 'regex:/^[A-Za-z]{2,3}$/']`
    - `week_start`: `['required', 'date']`
    - `end_date`: `['nullable', 'date', 'after_or_equal:week_start']`
    - `daily_start_time`: `['required', 'date_format:H:i']`
    - `duration_minutes`: `['nullable', 'integer', 'min:30', 'max:480']`
    - `capacity`: `['required', 'integer', 'min:1', 'max:60']`
    - `min_participants`: `['nullable', 'integer', 'min:1', 'max:60']`
    - `meeting_point`: `['nullable', 'string', 'max:160']`
    - `price_net`: `['nullable', 'numeric', 'min:0', 'max:1000000']`
    - `vat_regime`: `['nullable', Rule::in(VatRegime::values())]`
    - `status`: `['nullable', Rule::in(CourseStatus::values())]`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\SkiOutdoorSchool\Http\Resources\CourseResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `discipline`: `$this->discipline->value`
  - `level_id`: `$this->level_id`
  - `level`: `$this->relationLoaded('level') && $this->level !== null ? new LevelResource($this->level) : null`
  - `instructor_id`: `$this->instructor_id`
  - `instructor_name`: `$this->relationLoaded('instructor') ? $this->instructor?->fullName() : null`
  - `language_code`: `$this->language_code`
  - `week_start`: `$this->week_start->toDateString()`
  - `end_date`: `$this->end_date->toDateString()`
  - `daily_start_time`: `$this->daily_start_time`
  - `duration_minutes`: `$this->duration_minutes`
  - `capacity`: `$this->capacity`
  - `min_participants`: `$this->min_participants`
  - `enrolled`: `(int) ($this->enrolled_count ?? $this->activeEnrollmentCount())`
  - `meeting_point`: `$this->meeting_point`
  - `price_net`: `$this->price_net`
  - `vat_regime`: `$this->vat_regime->value`
  - `status`: `$this->status->value`
  - `notes`: `$this->notes`
  - `enrollments`: `$this->relationLoaded('enrollments') ? EnrollmentResource::collection($this->enrollments) : []`
  - **Nested Resource `Modules\SkiOutdoorSchool\Http\Resources\LevelResource`**:
    - `id`: `$this->id`
    - `system`: `$this->system->value`
    - `code`: `$this->code`
    - `label_key`: `$this->labelKey()`
    - `sort_order`: `$this->sort_order`
    - `color`: `$this->color`
    - `is_active`: `$this->is_active`
  - **Nested Resource `Modules\SkiOutdoorSchool\Http\Resources\EnrollmentResource`**:
    - `id`: `$this->id`
    - `class_id`: `$this->class_id`
    - `initial_class_id`: `$this->initial_class_id`
    - `contact_id`: `$this->contact_id`
    - `student_name`: `$this->student_name`
    - `birth_date`: `$this->birth_date?->toDateString()`
    - `guardian_name`: `$this->guardian_name`
    - `guardian_email`: `$this->guardian_email`
    - `emergency_contact_name`: `$this->emergency_contact_name`
    - `emergency_contact_phone`: `$this->emergency_contact_phone`
    - `bib_number`: `$this->bib_number`
    - `price_net`: `$this->price_net`
    - `status`: `$this->status->value`
    - `source`: `$this->source->value`
    - `booking_reference`: `$this->booking_reference`
    - `invoice_id`: `$this->invoice_id`
    - `addons_invoice_id`: `$this->addons_invoice_id`
    - `notes`: `$this->notes`
    - `package_items`: `$this->relationLoaded('packageItems') ? PackageItemResource::collection($this->packageItems) : []`
    - `attendance`: `$this->relationLoaded('attendances') ? $this->attendances->map(static fn($row): array => ['date' => $row->attendance_date->toDateString(), 'present' => $row->present, 'class_id' => (string) $row->class_id])->values()->all() : []`
    - `transfers`: `$this->relationLoaded('transfers') ? $this->transfers->map(static fn($row): array => ['from_class_id' => (string) $row->from_class_id, 'to_class_id' => (string) $row->to_class_id, 'reason' => $row->reason, 'transferred_at' => $row->transferred_at->toIso8601String()])->values()->all() : []`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/ski-school/courses/{id}`

- **Route Name**: `ski-school.courses.show`
- **Action**: `Modules\SkiOutdoorSchool\Http\Controllers\CourseController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ski_school`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\SkiOutdoorSchool\Http\Resources\CourseResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `discipline`: `$this->discipline->value`
  - `level_id`: `$this->level_id`
  - `level`: `$this->relationLoaded('level') && $this->level !== null ? new LevelResource($this->level) : null`
  - `instructor_id`: `$this->instructor_id`
  - `instructor_name`: `$this->relationLoaded('instructor') ? $this->instructor?->fullName() : null`
  - `language_code`: `$this->language_code`
  - `week_start`: `$this->week_start->toDateString()`
  - `end_date`: `$this->end_date->toDateString()`
  - `daily_start_time`: `$this->daily_start_time`
  - `duration_minutes`: `$this->duration_minutes`
  - `capacity`: `$this->capacity`
  - `min_participants`: `$this->min_participants`
  - `enrolled`: `(int) ($this->enrolled_count ?? $this->activeEnrollmentCount())`
  - `meeting_point`: `$this->meeting_point`
  - `price_net`: `$this->price_net`
  - `vat_regime`: `$this->vat_regime->value`
  - `status`: `$this->status->value`
  - `notes`: `$this->notes`
  - `enrollments`: `$this->relationLoaded('enrollments') ? EnrollmentResource::collection($this->enrollments) : []`
  - **Nested Resource `Modules\SkiOutdoorSchool\Http\Resources\LevelResource`**:
    - `id`: `$this->id`
    - `system`: `$this->system->value`
    - `code`: `$this->code`
    - `label_key`: `$this->labelKey()`
    - `sort_order`: `$this->sort_order`
    - `color`: `$this->color`
    - `is_active`: `$this->is_active`
  - **Nested Resource `Modules\SkiOutdoorSchool\Http\Resources\EnrollmentResource`**:
    - `id`: `$this->id`
    - `class_id`: `$this->class_id`
    - `initial_class_id`: `$this->initial_class_id`
    - `contact_id`: `$this->contact_id`
    - `student_name`: `$this->student_name`
    - `birth_date`: `$this->birth_date?->toDateString()`
    - `guardian_name`: `$this->guardian_name`
    - `guardian_email`: `$this->guardian_email`
    - `emergency_contact_name`: `$this->emergency_contact_name`
    - `emergency_contact_phone`: `$this->emergency_contact_phone`
    - `bib_number`: `$this->bib_number`
    - `price_net`: `$this->price_net`
    - `status`: `$this->status->value`
    - `source`: `$this->source->value`
    - `booking_reference`: `$this->booking_reference`
    - `invoice_id`: `$this->invoice_id`
    - `addons_invoice_id`: `$this->addons_invoice_id`
    - `notes`: `$this->notes`
    - `package_items`: `$this->relationLoaded('packageItems') ? PackageItemResource::collection($this->packageItems) : []`
    - `attendance`: `$this->relationLoaded('attendances') ? $this->attendances->map(static fn($row): array => ['date' => $row->attendance_date->toDateString(), 'present' => $row->present, 'class_id' => (string) $row->class_id])->values()->all() : []`
    - `transfers`: `$this->relationLoaded('transfers') ? $this->transfers->map(static fn($row): array => ['from_class_id' => (string) $row->from_class_id, 'to_class_id' => (string) $row->to_class_id, 'reason' => $row->reason, 'transferred_at' => $row->transferred_at->toIso8601String()])->values()->all() : []`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/ski-school/courses/{id}`

- **Route Name**: `ski-school.courses.update`
- **Action**: `Modules\SkiOutdoorSchool\Http\Controllers\CourseController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ski_school`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SkiOutdoorSchool\Http\Requests\SaveCourseRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `['nullable', 'string', 'max:40']`
    - `discipline`: `['required', Rule::in(Discipline::values())]`
    - `level_id`: `['required', 'uuid', $this->levelExists()]`
    - `instructor_id`: `['nullable', 'uuid', $this->inTenant('ski_instructors')]`
    - `language_code`: `['required', 'string', 'regex:/^[A-Za-z]{2,3}$/']`
    - `week_start`: `['required', 'date']`
    - `end_date`: `['nullable', 'date', 'after_or_equal:week_start']`
    - `daily_start_time`: `['required', 'date_format:H:i']`
    - `duration_minutes`: `['nullable', 'integer', 'min:30', 'max:480']`
    - `capacity`: `['required', 'integer', 'min:1', 'max:60']`
    - `min_participants`: `['nullable', 'integer', 'min:1', 'max:60']`
    - `meeting_point`: `['nullable', 'string', 'max:160']`
    - `price_net`: `['nullable', 'numeric', 'min:0', 'max:1000000']`
    - `vat_regime`: `['nullable', Rule::in(VatRegime::values())]`
    - `status`: `['nullable', Rule::in(CourseStatus::values())]`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SkiOutdoorSchool\Http\Resources\CourseResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `discipline`: `$this->discipline->value`
  - `level_id`: `$this->level_id`
  - `level`: `$this->relationLoaded('level') && $this->level !== null ? new LevelResource($this->level) : null`
  - `instructor_id`: `$this->instructor_id`
  - `instructor_name`: `$this->relationLoaded('instructor') ? $this->instructor?->fullName() : null`
  - `language_code`: `$this->language_code`
  - `week_start`: `$this->week_start->toDateString()`
  - `end_date`: `$this->end_date->toDateString()`
  - `daily_start_time`: `$this->daily_start_time`
  - `duration_minutes`: `$this->duration_minutes`
  - `capacity`: `$this->capacity`
  - `min_participants`: `$this->min_participants`
  - `enrolled`: `(int) ($this->enrolled_count ?? $this->activeEnrollmentCount())`
  - `meeting_point`: `$this->meeting_point`
  - `price_net`: `$this->price_net`
  - `vat_regime`: `$this->vat_regime->value`
  - `status`: `$this->status->value`
  - `notes`: `$this->notes`
  - `enrollments`: `$this->relationLoaded('enrollments') ? EnrollmentResource::collection($this->enrollments) : []`
  - **Nested Resource `Modules\SkiOutdoorSchool\Http\Resources\LevelResource`**:
    - `id`: `$this->id`
    - `system`: `$this->system->value`
    - `code`: `$this->code`
    - `label_key`: `$this->labelKey()`
    - `sort_order`: `$this->sort_order`
    - `color`: `$this->color`
    - `is_active`: `$this->is_active`
  - **Nested Resource `Modules\SkiOutdoorSchool\Http\Resources\EnrollmentResource`**:
    - `id`: `$this->id`
    - `class_id`: `$this->class_id`
    - `initial_class_id`: `$this->initial_class_id`
    - `contact_id`: `$this->contact_id`
    - `student_name`: `$this->student_name`
    - `birth_date`: `$this->birth_date?->toDateString()`
    - `guardian_name`: `$this->guardian_name`
    - `guardian_email`: `$this->guardian_email`
    - `emergency_contact_name`: `$this->emergency_contact_name`
    - `emergency_contact_phone`: `$this->emergency_contact_phone`
    - `bib_number`: `$this->bib_number`
    - `price_net`: `$this->price_net`
    - `status`: `$this->status->value`
    - `source`: `$this->source->value`
    - `booking_reference`: `$this->booking_reference`
    - `invoice_id`: `$this->invoice_id`
    - `addons_invoice_id`: `$this->addons_invoice_id`
    - `notes`: `$this->notes`
    - `package_items`: `$this->relationLoaded('packageItems') ? PackageItemResource::collection($this->packageItems) : []`
    - `attendance`: `$this->relationLoaded('attendances') ? $this->attendances->map(static fn($row): array => ['date' => $row->attendance_date->toDateString(), 'present' => $row->present, 'class_id' => (string) $row->class_id])->values()->all() : []`
    - `transfers`: `$this->relationLoaded('transfers') ? $this->transfers->map(static fn($row): array => ['from_class_id' => (string) $row->from_class_id, 'to_class_id' => (string) $row->to_class_id, 'reason' => $row->reason, 'transferred_at' => $row->transferred_at->toIso8601String()])->values()->all() : []`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/ski-school/courses/{id}/attendance`

- **Route Name**: `ski-school.courses.attendance`
- **Action**: `Modules\SkiOutdoorSchool\Http\Controllers\CourseController@attendance`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ski_school`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SkiOutdoorSchool\Http\Requests\AttendanceRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `attendance_date`: `['required', 'date']`
    - `entries`: `['required', 'array', 'min:1', 'max:100']`
    - `entries.*.enrollment_id`: `['required', 'uuid', $this->inTenant('group_course_enrollments')]`
    - `entries.*.present`: `['required', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse(['saved' => count($rows)], $this->message('attendance_saved'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/ski-school/courses/{id}/bibs`

- **Route Name**: `ski-school.courses.bibs`
- **Action**: `Modules\SkiOutdoorSchool\Http\Controllers\CourseController@bibs`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ski_school`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `format`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->query('format') === 'html')`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/ski-school/courses/{id}/enrollments`

- **Route Name**: `ski-school.courses.enroll`
- **Action**: `Modules\SkiOutdoorSchool\Http\Controllers\CourseController@enroll`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ski_school`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SkiOutdoorSchool\Http\Requests\EnrollStudentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `student_name`: `['required', 'string', 'max:160']`
    - `birth_date`: `['nullable', 'date', 'before:today']`
    - `contact_id`: `['nullable', 'uuid', $this->inTenant('contacts')]`
    - `guardian_name`: `['nullable', 'string', 'max:160']`
    - `guardian_email`: `['nullable', 'email', 'max:160']`
    - `emergency_contact_name`: `['required', 'string', 'max:160']`
    - `emergency_contact_phone`: `['required', 'string', 'max:40']`
    - `price_net`: `['nullable', 'numeric', 'min:0', 'max:1000000']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\SkiOutdoorSchool\Http\Resources\EnrollmentResource`
  - `id`: `$this->id`
  - `class_id`: `$this->class_id`
  - `initial_class_id`: `$this->initial_class_id`
  - `contact_id`: `$this->contact_id`
  - `student_name`: `$this->student_name`
  - `birth_date`: `$this->birth_date?->toDateString()`
  - `guardian_name`: `$this->guardian_name`
  - `guardian_email`: `$this->guardian_email`
  - `emergency_contact_name`: `$this->emergency_contact_name`
  - `emergency_contact_phone`: `$this->emergency_contact_phone`
  - `bib_number`: `$this->bib_number`
  - `price_net`: `$this->price_net`
  - `status`: `$this->status->value`
  - `source`: `$this->source->value`
  - `booking_reference`: `$this->booking_reference`
  - `invoice_id`: `$this->invoice_id`
  - `addons_invoice_id`: `$this->addons_invoice_id`
  - `notes`: `$this->notes`
  - `package_items`: `$this->relationLoaded('packageItems') ? PackageItemResource::collection($this->packageItems) : []`
  - `attendance`: `$this->relationLoaded('attendances') ? $this->attendances->map(static fn($row): array => ['date' => $row->attendance_date->toDateString(), 'present' => $row->present, 'class_id' => (string) $row->class_id])->values()->all() : []`
  - `transfers`: `$this->relationLoaded('transfers') ? $this->transfers->map(static fn($row): array => ['from_class_id' => (string) $row->from_class_id, 'to_class_id' => (string) $row->to_class_id, 'reason' => $row->reason, 'transferred_at' => $row->transferred_at->toIso8601String()])->values()->all() : []`
  - **Nested Resource `Modules\SkiOutdoorSchool\Http\Resources\PackageItemResource`**:
    - `id`: `$this->id`
    - `lesson_id`: `$this->lesson_id`
    - `enrollment_id`: `$this->enrollment_id`
    - `item_type`: `$this->item_type->value`
    - `description`: `$this->description`
    - `quantity`: `$this->quantity`
    - `days`: `$this->days`
    - `unit_price_net`: `$this->unit_price_net`
    - `vat_rate`: `$this->vat_rate`
    - `line_net`: `$this->lineNet()`
    - `product_id`: `$this->product_id`
    - `status`: `$this->status->value`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'packageItems'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/ski-school/courses/{id}/status`

- **Route Name**: `ski-school.courses.status`
- **Action**: `Modules\SkiOutdoorSchool\Http\Controllers\CourseController@status`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ski_school`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SkiOutdoorSchool\Http\Requests\CourseStatusRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `status`: `['required', Rule::in(CourseStatus::values())]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SkiOutdoorSchool\Http\Resources\CourseResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `discipline`: `$this->discipline->value`
  - `level_id`: `$this->level_id`
  - `level`: `$this->relationLoaded('level') && $this->level !== null ? new LevelResource($this->level) : null`
  - `instructor_id`: `$this->instructor_id`
  - `instructor_name`: `$this->relationLoaded('instructor') ? $this->instructor?->fullName() : null`
  - `language_code`: `$this->language_code`
  - `week_start`: `$this->week_start->toDateString()`
  - `end_date`: `$this->end_date->toDateString()`
  - `daily_start_time`: `$this->daily_start_time`
  - `duration_minutes`: `$this->duration_minutes`
  - `capacity`: `$this->capacity`
  - `min_participants`: `$this->min_participants`
  - `enrolled`: `(int) ($this->enrolled_count ?? $this->activeEnrollmentCount())`
  - `meeting_point`: `$this->meeting_point`
  - `price_net`: `$this->price_net`
  - `vat_regime`: `$this->vat_regime->value`
  - `status`: `$this->status->value`
  - `notes`: `$this->notes`
  - `enrollments`: `$this->relationLoaded('enrollments') ? EnrollmentResource::collection($this->enrollments) : []`
  - **Nested Resource `Modules\SkiOutdoorSchool\Http\Resources\LevelResource`**:
    - `id`: `$this->id`
    - `system`: `$this->system->value`
    - `code`: `$this->code`
    - `label_key`: `$this->labelKey()`
    - `sort_order`: `$this->sort_order`
    - `color`: `$this->color`
    - `is_active`: `$this->is_active`
  - **Nested Resource `Modules\SkiOutdoorSchool\Http\Resources\EnrollmentResource`**:
    - `id`: `$this->id`
    - `class_id`: `$this->class_id`
    - `initial_class_id`: `$this->initial_class_id`
    - `contact_id`: `$this->contact_id`
    - `student_name`: `$this->student_name`
    - `birth_date`: `$this->birth_date?->toDateString()`
    - `guardian_name`: `$this->guardian_name`
    - `guardian_email`: `$this->guardian_email`
    - `emergency_contact_name`: `$this->emergency_contact_name`
    - `emergency_contact_phone`: `$this->emergency_contact_phone`
    - `bib_number`: `$this->bib_number`
    - `price_net`: `$this->price_net`
    - `status`: `$this->status->value`
    - `source`: `$this->source->value`
    - `booking_reference`: `$this->booking_reference`
    - `invoice_id`: `$this->invoice_id`
    - `addons_invoice_id`: `$this->addons_invoice_id`
    - `notes`: `$this->notes`
    - `package_items`: `$this->relationLoaded('packageItems') ? PackageItemResource::collection($this->packageItems) : []`
    - `attendance`: `$this->relationLoaded('attendances') ? $this->attendances->map(static fn($row): array => ['date' => $row->attendance_date->toDateString(), 'present' => $row->present, 'class_id' => (string) $row->class_id])->values()->all() : []`
    - `transfers`: `$this->relationLoaded('transfers') ? $this->transfers->map(static fn($row): array => ['from_class_id' => (string) $row->from_class_id, 'to_class_id' => (string) $row->to_class_id, 'reason' => $row->reason, 'transferred_at' => $row->transferred_at->toIso8601String()])->values()->all() : []`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/ski-school/dashboard/stats`

- **Route Name**: `ski-school.dashboard.stats`
- **Action**: `Modules\SkiOutdoorSchool\Http\Controllers\OverviewController@stats`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ski_school`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($queries->stats(), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/ski-school/enrollments/{id}`

- **Route Name**: `ski-school.enrollments.withdraw`
- **Action**: `Modules\SkiOutdoorSchool\Http\Controllers\CourseController@withdraw`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ski_school`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\SkiOutdoorSchool\Http\Resources\EnrollmentResource`
  - `id`: `$this->id`
  - `class_id`: `$this->class_id`
  - `initial_class_id`: `$this->initial_class_id`
  - `contact_id`: `$this->contact_id`
  - `student_name`: `$this->student_name`
  - `birth_date`: `$this->birth_date?->toDateString()`
  - `guardian_name`: `$this->guardian_name`
  - `guardian_email`: `$this->guardian_email`
  - `emergency_contact_name`: `$this->emergency_contact_name`
  - `emergency_contact_phone`: `$this->emergency_contact_phone`
  - `bib_number`: `$this->bib_number`
  - `price_net`: `$this->price_net`
  - `status`: `$this->status->value`
  - `source`: `$this->source->value`
  - `booking_reference`: `$this->booking_reference`
  - `invoice_id`: `$this->invoice_id`
  - `addons_invoice_id`: `$this->addons_invoice_id`
  - `notes`: `$this->notes`
  - `package_items`: `$this->relationLoaded('packageItems') ? PackageItemResource::collection($this->packageItems) : []`
  - `attendance`: `$this->relationLoaded('attendances') ? $this->attendances->map(static fn($row): array => ['date' => $row->attendance_date->toDateString(), 'present' => $row->present, 'class_id' => (string) $row->class_id])->values()->all() : []`
  - `transfers`: `$this->relationLoaded('transfers') ? $this->transfers->map(static fn($row): array => ['from_class_id' => (string) $row->from_class_id, 'to_class_id' => (string) $row->to_class_id, 'reason' => $row->reason, 'transferred_at' => $row->transferred_at->toIso8601String()])->values()->all() : []`
  - **Nested Resource `Modules\SkiOutdoorSchool\Http\Resources\PackageItemResource`**:
    - `id`: `$this->id`
    - `lesson_id`: `$this->lesson_id`
    - `enrollment_id`: `$this->enrollment_id`
    - `item_type`: `$this->item_type->value`
    - `description`: `$this->description`
    - `quantity`: `$this->quantity`
    - `days`: `$this->days`
    - `unit_price_net`: `$this->unit_price_net`
    - `vat_rate`: `$this->vat_rate`
    - `line_net`: `$this->lineNet()`
    - `product_id`: `$this->product_id`
    - `status`: `$this->status->value`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/ski-school/enrollments/{id}/invoice`

- **Route Name**: `ski-school.enrollments.invoice`
- **Action**: `Modules\SkiOutdoorSchool\Http\Controllers\CourseController@invoice`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ski_school`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SkiOutdoorSchool\Http\Requests\InvoiceRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `contact_id`: `['nullable', 'uuid', $this->inTenant('contacts')]`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **Inline Response**: `createdResponse($handler->invoiceEnrollment($id, $request->validated('contact_id'), $this->userId()), $this->message('invoiced'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `PUT /api/v1/ski-school/enrollments/{id}/package`

- **Route Name**: `ski-school.enrollments.package`
- **Action**: `Modules\SkiOutdoorSchool\Http\Controllers\CourseController@package`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ski_school`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SkiOutdoorSchool\Http\Requests\ReplacePackageRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SkiOutdoorSchool\Http\Resources\PackageItemResource`
  - `id`: `$this->id`
  - `lesson_id`: `$this->lesson_id`
  - `enrollment_id`: `$this->enrollment_id`
  - `item_type`: `$this->item_type->value`
  - `description`: `$this->description`
  - `quantity`: `$this->quantity`
  - `days`: `$this->days`
  - `unit_price_net`: `$this->unit_price_net`
  - `vat_rate`: `$this->vat_rate`
  - `line_net`: `$this->lineNet()`
  - `product_id`: `$this->product_id`
  - `status`: `$this->status->value`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/ski-school/instructors`

- **Route Name**: `ski-school.instructors.index`
- **Action**: `Modules\SkiOutdoorSchool\Http\Controllers\InstructorController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ski_school`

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

### `POST /api/v1/ski-school/instructors`

- **Route Name**: `ski-school.instructors.store`
- **Action**: `Modules\SkiOutdoorSchool\Http\Controllers\InstructorController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ski_school`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SkiOutdoorSchool\Http\Requests\SaveInstructorRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `contact_id`: `['nullable', 'uuid', $this->inTenant('contacts')]`
    - `first_name`: `['required', 'string', 'max:80']`
    - `last_name`: `['required', 'string', 'max:80']`
    - `email`: `['nullable', 'email', 'max:160']`
    - `phone`: `['nullable', 'string', 'max:40']`
    - `license_type`: `['required', Rule::in(LicenseType::values())]`
    - `license_number`: `['nullable', 'string', 'max:60']`
    - `license_valid_until`: `['nullable', 'date']`
    - `hourly_rate`: `['required', 'numeric', 'min:0', 'max:100000']`
    - `retention_mode`: `['nullable', Rule::in(RetentionMode::values())]`
    - `retention_value`: `['nullable', 'numeric', 'min:0', 'max:100000']`
    - `collaboration_regime`: `['nullable', Rule::in(CollaborationRegime::values())]`
    - `withholding_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `max_weekly_hours`: `['nullable', 'numeric', 'min:0', 'max:168']`
    - `is_active`: `['nullable', 'boolean']`
    - `notes`: `['nullable', 'string', 'max:2000']`
    - `languages`: `['required', 'array', 'min:1', 'max:12']`
    - `languages.*.code`: `['required', 'string', 'regex:/^[A-Za-z]{2,3}$/']`
    - `languages.*.proficiency`: `['nullable', Rule::in(Proficiency::values())]`
    - `disciplines`: `['required', 'array', 'min:1']`
    - `disciplines.*`: `[Rule::in(Discipline::values())]`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\SkiOutdoorSchool\Http\Resources\InstructorResource`
  - `id`: `$this->id`
  - `contact_id`: `$this->contact_id`
  - `first_name`: `$this->first_name`
  - `last_name`: `$this->last_name`
  - `full_name`: `$this->fullName()`
  - `email`: `$this->email`
  - `phone`: `$this->phone`
  - `license_type`: `$this->license_type->value`
  - `license_number`: `$this->license_number`
  - `license_valid_until`: `$this->license_valid_until?->toDateString()`
  - `hourly_rate`: `$this->hourly_rate`
  - `retention_mode`: `$this->retention_mode->value`
  - `retention_value`: `$this->retention_value`
  - `collaboration_regime`: `$this->collaboration_regime->value`
  - `withholding_percent`: `$this->withholding_percent`
  - `max_weekly_hours`: `$this->max_weekly_hours`
  - `is_active`: `$this->is_active`
  - `notes`: `$this->notes`
  - `languages`: `$this->relationLoaded('languages') ? $this->languages->map(static fn($row): array => ['code' => $row->language_code, 'proficiency' => $row->proficiency])->values()->all() : []`
  - `disciplines`: `$this->relationLoaded('disciplines') ? $this->disciplineValues() : []`
  - `availabilities`: `$this->relationLoaded('availabilities') ? AvailabilityResource::collection($this->availabilities) : []`
  - **Nested Resource `Modules\SkiOutdoorSchool\Http\Resources\AvailabilityResource`**:
    - `id`: `$this->id`
    - `instructor_id`: `$this->instructor_id`
    - `slot_date`: `$this->slot_date->toDateString()`
    - `start_time`: `$this->start_time`
    - `end_time`: `$this->end_time`
    - `kind`: `$this->kind->value`
    - `note`: `$this->note`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/ski-school/instructors/{id}`

- **Route Name**: `ski-school.instructors.show`
- **Action**: `Modules\SkiOutdoorSchool\Http\Controllers\InstructorController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ski_school`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\SkiOutdoorSchool\Http\Resources\InstructorResource`
  - `id`: `$this->id`
  - `contact_id`: `$this->contact_id`
  - `first_name`: `$this->first_name`
  - `last_name`: `$this->last_name`
  - `full_name`: `$this->fullName()`
  - `email`: `$this->email`
  - `phone`: `$this->phone`
  - `license_type`: `$this->license_type->value`
  - `license_number`: `$this->license_number`
  - `license_valid_until`: `$this->license_valid_until?->toDateString()`
  - `hourly_rate`: `$this->hourly_rate`
  - `retention_mode`: `$this->retention_mode->value`
  - `retention_value`: `$this->retention_value`
  - `collaboration_regime`: `$this->collaboration_regime->value`
  - `withholding_percent`: `$this->withholding_percent`
  - `max_weekly_hours`: `$this->max_weekly_hours`
  - `is_active`: `$this->is_active`
  - `notes`: `$this->notes`
  - `languages`: `$this->relationLoaded('languages') ? $this->languages->map(static fn($row): array => ['code' => $row->language_code, 'proficiency' => $row->proficiency])->values()->all() : []`
  - `disciplines`: `$this->relationLoaded('disciplines') ? $this->disciplineValues() : []`
  - `availabilities`: `$this->relationLoaded('availabilities') ? AvailabilityResource::collection($this->availabilities) : []`
  - **Nested Resource `Modules\SkiOutdoorSchool\Http\Resources\AvailabilityResource`**:
    - `id`: `$this->id`
    - `instructor_id`: `$this->instructor_id`
    - `slot_date`: `$this->slot_date->toDateString()`
    - `start_time`: `$this->start_time`
    - `end_time`: `$this->end_time`
    - `kind`: `$this->kind->value`
    - `note`: `$this->note`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/ski-school/instructors/{id}`

- **Route Name**: `ski-school.instructors.update`
- **Action**: `Modules\SkiOutdoorSchool\Http\Controllers\InstructorController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ski_school`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SkiOutdoorSchool\Http\Requests\SaveInstructorRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `contact_id`: `['nullable', 'uuid', $this->inTenant('contacts')]`
    - `first_name`: `['required', 'string', 'max:80']`
    - `last_name`: `['required', 'string', 'max:80']`
    - `email`: `['nullable', 'email', 'max:160']`
    - `phone`: `['nullable', 'string', 'max:40']`
    - `license_type`: `['required', Rule::in(LicenseType::values())]`
    - `license_number`: `['nullable', 'string', 'max:60']`
    - `license_valid_until`: `['nullable', 'date']`
    - `hourly_rate`: `['required', 'numeric', 'min:0', 'max:100000']`
    - `retention_mode`: `['nullable', Rule::in(RetentionMode::values())]`
    - `retention_value`: `['nullable', 'numeric', 'min:0', 'max:100000']`
    - `collaboration_regime`: `['nullable', Rule::in(CollaborationRegime::values())]`
    - `withholding_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `max_weekly_hours`: `['nullable', 'numeric', 'min:0', 'max:168']`
    - `is_active`: `['nullable', 'boolean']`
    - `notes`: `['nullable', 'string', 'max:2000']`
    - `languages`: `['required', 'array', 'min:1', 'max:12']`
    - `languages.*.code`: `['required', 'string', 'regex:/^[A-Za-z]{2,3}$/']`
    - `languages.*.proficiency`: `['nullable', Rule::in(Proficiency::values())]`
    - `disciplines`: `['required', 'array', 'min:1']`
    - `disciplines.*`: `[Rule::in(Discipline::values())]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SkiOutdoorSchool\Http\Resources\InstructorResource`
  - `id`: `$this->id`
  - `contact_id`: `$this->contact_id`
  - `first_name`: `$this->first_name`
  - `last_name`: `$this->last_name`
  - `full_name`: `$this->fullName()`
  - `email`: `$this->email`
  - `phone`: `$this->phone`
  - `license_type`: `$this->license_type->value`
  - `license_number`: `$this->license_number`
  - `license_valid_until`: `$this->license_valid_until?->toDateString()`
  - `hourly_rate`: `$this->hourly_rate`
  - `retention_mode`: `$this->retention_mode->value`
  - `retention_value`: `$this->retention_value`
  - `collaboration_regime`: `$this->collaboration_regime->value`
  - `withholding_percent`: `$this->withholding_percent`
  - `max_weekly_hours`: `$this->max_weekly_hours`
  - `is_active`: `$this->is_active`
  - `notes`: `$this->notes`
  - `languages`: `$this->relationLoaded('languages') ? $this->languages->map(static fn($row): array => ['code' => $row->language_code, 'proficiency' => $row->proficiency])->values()->all() : []`
  - `disciplines`: `$this->relationLoaded('disciplines') ? $this->disciplineValues() : []`
  - `availabilities`: `$this->relationLoaded('availabilities') ? AvailabilityResource::collection($this->availabilities) : []`
  - **Nested Resource `Modules\SkiOutdoorSchool\Http\Resources\AvailabilityResource`**:
    - `id`: `$this->id`
    - `instructor_id`: `$this->instructor_id`
    - `slot_date`: `$this->slot_date->toDateString()`
    - `start_time`: `$this->start_time`
    - `end_time`: `$this->end_time`
    - `kind`: `$this->kind->value`
    - `note`: `$this->note`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/ski-school/instructors/{id}`

- **Route Name**: `ski-school.instructors.destroy`
- **Action**: `Modules\SkiOutdoorSchool\Http\Controllers\InstructorController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ski_school`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('instructor_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/ski-school/instructors/{id}/availability`

- **Route Name**: `ski-school.availability.store`
- **Action**: `Modules\SkiOutdoorSchool\Http\Controllers\InstructorController@addAvailability`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ski_school`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SkiOutdoorSchool\Http\Requests\SaveAvailabilityRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `slot_date`: `['required', 'date']`
    - `start_time`: `['required', 'date_format:H:i']`
    - `end_time`: `['required', 'date_format:H:i', 'after:start_time']`
    - `kind`: `['nullable', Rule::in(AvailabilityKind::values())]`
    - `note`: `['nullable', 'string', 'max:200']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\SkiOutdoorSchool\Http\Resources\AvailabilityResource`
  - `id`: `$this->id`
  - `instructor_id`: `$this->instructor_id`
  - `slot_date`: `$this->slot_date->toDateString()`
  - `start_time`: `$this->start_time`
  - `end_time`: `$this->end_time`
  - `kind`: `$this->kind->value`
  - `note`: `$this->note`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/ski-school/lessons`

- **Route Name**: `ski-school.lessons.index`
- **Action**: `Modules\SkiOutdoorSchool\Http\Controllers\LessonController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ski_school`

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

### `POST /api/v1/ski-school/lessons`

- **Route Name**: `ski-school.lessons.store`
- **Action**: `Modules\SkiOutdoorSchool\Http\Controllers\LessonController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ski_school`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SkiOutdoorSchool\Http\Requests\BookLessonRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `discipline`: `['required', Rule::in(Discipline::values())]`
    - `language_code`: `['required', 'string', 'regex:/^[A-Za-z]{2,3}$/']`
    - `lesson_date`: `['required', 'date', 'after_or_equal:today']`
    - `start_time`: `['required', 'date_format:H:i']`
    - `slot_minutes`: `['required', 'integer', Rule::in((array) config('ski_school.slot_minutes'))]`
    - `slot_count`: `['nullable', 'integer', 'min:1', 'max:' . (int) config('ski_school.max_slots_per_lesson')]`
    - `participants`: `['nullable', 'integer', 'min:1', 'max:30']`
    - `customer_name`: `['required', 'string', 'max:160']`
    - `customer_email`: `['nullable', 'email', 'max:160']`
    - `customer_phone`: `['nullable', 'string', 'max:40']`
    - `customer_contact_id`: `['nullable', 'uuid', $this->inTenant('contacts')]`
    - `level_id`: `['nullable', 'uuid', $this->levelExists()]`
    - `requested_instructor_id`: `['nullable', 'uuid', $this->inTenant('ski_instructors')]`
    - `instructor_id`: `['nullable', 'uuid', $this->inTenant('ski_instructors')]`
    - `auto_assign`: `['nullable', 'boolean']`
    - `price_net`: `['nullable', 'numeric', 'min:0', 'max:1000000']`
    - `meeting_point`: `['nullable', 'string', 'max:160']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\SkiOutdoorSchool\Http\Resources\LessonResource`
  - `id`: `$this->id`
  - `reference`: `$this->reference`
  - `instructor_id`: `$this->instructor_id`
  - `instructor_name`: `$this->relationLoaded('instructor') ? $this->instructor?->fullName() : null`
  - `requested_instructor_id`: `$this->requested_instructor_id`
  - `is_nominated`: `$this->is_nominated`
  - `assignment_method`: `$this->assignment_method->value`
  - `discipline`: `$this->discipline->value`
  - `language_code`: `$this->language_code`
  - `level_id`: `$this->level_id`
  - `lesson_date`: `$this->lesson_date->toDateString()`
  - `start_time`: `$this->start_time`
  - `end_time`: `$this->end_time`
  - `slot_minutes`: `$this->slot_minutes`
  - `slot_count`: `$this->slot_count`
  - `duration_minutes`: `$this->duration_minutes`
  - `participants`: `$this->participants`
  - `customer_contact_id`: `$this->customer_contact_id`
  - `customer_name`: `$this->customer_name`
  - `customer_email`: `$this->customer_email`
  - `customer_phone`: `$this->customer_phone`
  - `meeting_point`: `$this->meeting_point`
  - `price_net`: `$this->price_net`
  - `vat_regime`: `$this->vat_regime->value`
  - `vat_legal_reference`: `$this->vat_regime->legalReference()`
  - `status`: `$this->status->value`
  - `source`: `$this->source->value`
  - `invoice_id`: `$this->invoice_id`
  - `addons_invoice_id`: `$this->addons_invoice_id`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `package_items`: `$this->relationLoaded('packageItems') ? PackageItemResource::collection($this->packageItems) : []`
  - **Nested Resource `Modules\SkiOutdoorSchool\Http\Resources\PackageItemResource`**:
    - `id`: `$this->id`
    - `lesson_id`: `$this->lesson_id`
    - `enrollment_id`: `$this->enrollment_id`
    - `item_type`: `$this->item_type->value`
    - `description`: `$this->description`
    - `quantity`: `$this->quantity`
    - `days`: `$this->days`
    - `unit_price_net`: `$this->unit_price_net`
    - `vat_rate`: `$this->vat_rate`
    - `line_net`: `$this->lineNet()`
    - `product_id`: `$this->product_id`
    - `status`: `$this->status->value`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['instructor:id,first_name,last_name', 'packageItems']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/ski-school/lessons/{id}`

- **Route Name**: `ski-school.lessons.show`
- **Action**: `Modules\SkiOutdoorSchool\Http\Controllers\LessonController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ski_school`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\SkiOutdoorSchool\Http\Resources\LessonResource`
  - `id`: `$this->id`
  - `reference`: `$this->reference`
  - `instructor_id`: `$this->instructor_id`
  - `instructor_name`: `$this->relationLoaded('instructor') ? $this->instructor?->fullName() : null`
  - `requested_instructor_id`: `$this->requested_instructor_id`
  - `is_nominated`: `$this->is_nominated`
  - `assignment_method`: `$this->assignment_method->value`
  - `discipline`: `$this->discipline->value`
  - `language_code`: `$this->language_code`
  - `level_id`: `$this->level_id`
  - `lesson_date`: `$this->lesson_date->toDateString()`
  - `start_time`: `$this->start_time`
  - `end_time`: `$this->end_time`
  - `slot_minutes`: `$this->slot_minutes`
  - `slot_count`: `$this->slot_count`
  - `duration_minutes`: `$this->duration_minutes`
  - `participants`: `$this->participants`
  - `customer_contact_id`: `$this->customer_contact_id`
  - `customer_name`: `$this->customer_name`
  - `customer_email`: `$this->customer_email`
  - `customer_phone`: `$this->customer_phone`
  - `meeting_point`: `$this->meeting_point`
  - `price_net`: `$this->price_net`
  - `vat_regime`: `$this->vat_regime->value`
  - `vat_legal_reference`: `$this->vat_regime->legalReference()`
  - `status`: `$this->status->value`
  - `source`: `$this->source->value`
  - `invoice_id`: `$this->invoice_id`
  - `addons_invoice_id`: `$this->addons_invoice_id`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `package_items`: `$this->relationLoaded('packageItems') ? PackageItemResource::collection($this->packageItems) : []`
  - **Nested Resource `Modules\SkiOutdoorSchool\Http\Resources\PackageItemResource`**:
    - `id`: `$this->id`
    - `lesson_id`: `$this->lesson_id`
    - `enrollment_id`: `$this->enrollment_id`
    - `item_type`: `$this->item_type->value`
    - `description`: `$this->description`
    - `quantity`: `$this->quantity`
    - `days`: `$this->days`
    - `unit_price_net`: `$this->unit_price_net`
    - `vat_rate`: `$this->vat_rate`
    - `line_net`: `$this->lineNet()`
    - `product_id`: `$this->product_id`
    - `status`: `$this->status->value`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/ski-school/lessons/{id}/assign`

- **Route Name**: `ski-school.lessons.assign`
- **Action**: `Modules\SkiOutdoorSchool\Http\Controllers\LessonController@assign`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ski_school`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SkiOutdoorSchool\Http\Requests\AssignLessonRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `instructor_id`: `['nullable', 'uuid', $this->inTenant('ski_instructors')]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SkiOutdoorSchool\Http\Resources\LessonResource`
  - `id`: `$this->id`
  - `reference`: `$this->reference`
  - `instructor_id`: `$this->instructor_id`
  - `instructor_name`: `$this->relationLoaded('instructor') ? $this->instructor?->fullName() : null`
  - `requested_instructor_id`: `$this->requested_instructor_id`
  - `is_nominated`: `$this->is_nominated`
  - `assignment_method`: `$this->assignment_method->value`
  - `discipline`: `$this->discipline->value`
  - `language_code`: `$this->language_code`
  - `level_id`: `$this->level_id`
  - `lesson_date`: `$this->lesson_date->toDateString()`
  - `start_time`: `$this->start_time`
  - `end_time`: `$this->end_time`
  - `slot_minutes`: `$this->slot_minutes`
  - `slot_count`: `$this->slot_count`
  - `duration_minutes`: `$this->duration_minutes`
  - `participants`: `$this->participants`
  - `customer_contact_id`: `$this->customer_contact_id`
  - `customer_name`: `$this->customer_name`
  - `customer_email`: `$this->customer_email`
  - `customer_phone`: `$this->customer_phone`
  - `meeting_point`: `$this->meeting_point`
  - `price_net`: `$this->price_net`
  - `vat_regime`: `$this->vat_regime->value`
  - `vat_legal_reference`: `$this->vat_regime->legalReference()`
  - `status`: `$this->status->value`
  - `source`: `$this->source->value`
  - `invoice_id`: `$this->invoice_id`
  - `addons_invoice_id`: `$this->addons_invoice_id`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `package_items`: `$this->relationLoaded('packageItems') ? PackageItemResource::collection($this->packageItems) : []`
  - **Nested Resource `Modules\SkiOutdoorSchool\Http\Resources\PackageItemResource`**:
    - `id`: `$this->id`
    - `lesson_id`: `$this->lesson_id`
    - `enrollment_id`: `$this->enrollment_id`
    - `item_type`: `$this->item_type->value`
    - `description`: `$this->description`
    - `quantity`: `$this->quantity`
    - `days`: `$this->days`
    - `unit_price_net`: `$this->unit_price_net`
    - `vat_rate`: `$this->vat_rate`
    - `line_net`: `$this->lineNet()`
    - `product_id`: `$this->product_id`
    - `status`: `$this->status->value`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/ski-school/lessons/{id}/cancel`

- **Route Name**: `ski-school.lessons.cancel`
- **Action**: `Modules\SkiOutdoorSchool\Http\Controllers\LessonController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ski_school`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SkiOutdoorSchool\Http\Requests\CancelLessonRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `no_show`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SkiOutdoorSchool\Http\Resources\LessonResource`
  - `id`: `$this->id`
  - `reference`: `$this->reference`
  - `instructor_id`: `$this->instructor_id`
  - `instructor_name`: `$this->relationLoaded('instructor') ? $this->instructor?->fullName() : null`
  - `requested_instructor_id`: `$this->requested_instructor_id`
  - `is_nominated`: `$this->is_nominated`
  - `assignment_method`: `$this->assignment_method->value`
  - `discipline`: `$this->discipline->value`
  - `language_code`: `$this->language_code`
  - `level_id`: `$this->level_id`
  - `lesson_date`: `$this->lesson_date->toDateString()`
  - `start_time`: `$this->start_time`
  - `end_time`: `$this->end_time`
  - `slot_minutes`: `$this->slot_minutes`
  - `slot_count`: `$this->slot_count`
  - `duration_minutes`: `$this->duration_minutes`
  - `participants`: `$this->participants`
  - `customer_contact_id`: `$this->customer_contact_id`
  - `customer_name`: `$this->customer_name`
  - `customer_email`: `$this->customer_email`
  - `customer_phone`: `$this->customer_phone`
  - `meeting_point`: `$this->meeting_point`
  - `price_net`: `$this->price_net`
  - `vat_regime`: `$this->vat_regime->value`
  - `vat_legal_reference`: `$this->vat_regime->legalReference()`
  - `status`: `$this->status->value`
  - `source`: `$this->source->value`
  - `invoice_id`: `$this->invoice_id`
  - `addons_invoice_id`: `$this->addons_invoice_id`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `package_items`: `$this->relationLoaded('packageItems') ? PackageItemResource::collection($this->packageItems) : []`
  - **Nested Resource `Modules\SkiOutdoorSchool\Http\Resources\PackageItemResource`**:
    - `id`: `$this->id`
    - `lesson_id`: `$this->lesson_id`
    - `enrollment_id`: `$this->enrollment_id`
    - `item_type`: `$this->item_type->value`
    - `description`: `$this->description`
    - `quantity`: `$this->quantity`
    - `days`: `$this->days`
    - `unit_price_net`: `$this->unit_price_net`
    - `vat_rate`: `$this->vat_rate`
    - `line_net`: `$this->lineNet()`
    - `product_id`: `$this->product_id`
    - `status`: `$this->status->value`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/ski-school/lessons/{id}/complete`

- **Route Name**: `ski-school.lessons.complete`
- **Action**: `Modules\SkiOutdoorSchool\Http\Controllers\LessonController@complete`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ski_school`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\SkiOutdoorSchool\Http\Resources\LessonResource`
  - `id`: `$this->id`
  - `reference`: `$this->reference`
  - `instructor_id`: `$this->instructor_id`
  - `instructor_name`: `$this->relationLoaded('instructor') ? $this->instructor?->fullName() : null`
  - `requested_instructor_id`: `$this->requested_instructor_id`
  - `is_nominated`: `$this->is_nominated`
  - `assignment_method`: `$this->assignment_method->value`
  - `discipline`: `$this->discipline->value`
  - `language_code`: `$this->language_code`
  - `level_id`: `$this->level_id`
  - `lesson_date`: `$this->lesson_date->toDateString()`
  - `start_time`: `$this->start_time`
  - `end_time`: `$this->end_time`
  - `slot_minutes`: `$this->slot_minutes`
  - `slot_count`: `$this->slot_count`
  - `duration_minutes`: `$this->duration_minutes`
  - `participants`: `$this->participants`
  - `customer_contact_id`: `$this->customer_contact_id`
  - `customer_name`: `$this->customer_name`
  - `customer_email`: `$this->customer_email`
  - `customer_phone`: `$this->customer_phone`
  - `meeting_point`: `$this->meeting_point`
  - `price_net`: `$this->price_net`
  - `vat_regime`: `$this->vat_regime->value`
  - `vat_legal_reference`: `$this->vat_regime->legalReference()`
  - `status`: `$this->status->value`
  - `source`: `$this->source->value`
  - `invoice_id`: `$this->invoice_id`
  - `addons_invoice_id`: `$this->addons_invoice_id`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `package_items`: `$this->relationLoaded('packageItems') ? PackageItemResource::collection($this->packageItems) : []`
  - **Nested Resource `Modules\SkiOutdoorSchool\Http\Resources\PackageItemResource`**:
    - `id`: `$this->id`
    - `lesson_id`: `$this->lesson_id`
    - `enrollment_id`: `$this->enrollment_id`
    - `item_type`: `$this->item_type->value`
    - `description`: `$this->description`
    - `quantity`: `$this->quantity`
    - `days`: `$this->days`
    - `unit_price_net`: `$this->unit_price_net`
    - `vat_rate`: `$this->vat_rate`
    - `line_net`: `$this->lineNet()`
    - `product_id`: `$this->product_id`
    - `status`: `$this->status->value`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/ski-school/lessons/{id}/invoice`

- **Route Name**: `ski-school.lessons.invoice`
- **Action**: `Modules\SkiOutdoorSchool\Http\Controllers\LessonController@invoice`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ski_school`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SkiOutdoorSchool\Http\Requests\InvoiceRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `contact_id`: `['nullable', 'uuid', $this->inTenant('contacts')]`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **Inline Response**: `createdResponse($handler->invoiceLesson($id, $request->validated('contact_id'), $this->userId()), $this->message('invoiced'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `PUT /api/v1/ski-school/lessons/{id}/package`

- **Route Name**: `ski-school.lessons.package`
- **Action**: `Modules\SkiOutdoorSchool\Http\Controllers\LessonController@package`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ski_school`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SkiOutdoorSchool\Http\Requests\ReplacePackageRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SkiOutdoorSchool\Http\Resources\PackageItemResource`
  - `id`: `$this->id`
  - `lesson_id`: `$this->lesson_id`
  - `enrollment_id`: `$this->enrollment_id`
  - `item_type`: `$this->item_type->value`
  - `description`: `$this->description`
  - `quantity`: `$this->quantity`
  - `days`: `$this->days`
  - `unit_price_net`: `$this->unit_price_net`
  - `vat_rate`: `$this->vat_rate`
  - `line_net`: `$this->lineNet()`
  - `product_id`: `$this->product_id`
  - `status`: `$this->status->value`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/ski-school/lessons/{id}/reschedule`

- **Route Name**: `ski-school.lessons.reschedule`
- **Action**: `Modules\SkiOutdoorSchool\Http\Controllers\LessonController@reschedule`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ski_school`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SkiOutdoorSchool\Http\Requests\RescheduleLessonRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `lesson_date`: `['nullable', 'date', 'after_or_equal:today']`
    - `start_time`: `['nullable', 'date_format:H:i']`
    - `slot_minutes`: `['nullable', 'integer', Rule::in((array) config('ski_school.slot_minutes'))]`
    - `slot_count`: `['nullable', 'integer', 'min:1', 'max:' . (int) config('ski_school.max_slots_per_lesson')]`
    - `instructor_id`: `['nullable', 'uuid', $this->inTenant('ski_instructors')]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SkiOutdoorSchool\Http\Resources\LessonResource`
  - `id`: `$this->id`
  - `reference`: `$this->reference`
  - `instructor_id`: `$this->instructor_id`
  - `instructor_name`: `$this->relationLoaded('instructor') ? $this->instructor?->fullName() : null`
  - `requested_instructor_id`: `$this->requested_instructor_id`
  - `is_nominated`: `$this->is_nominated`
  - `assignment_method`: `$this->assignment_method->value`
  - `discipline`: `$this->discipline->value`
  - `language_code`: `$this->language_code`
  - `level_id`: `$this->level_id`
  - `lesson_date`: `$this->lesson_date->toDateString()`
  - `start_time`: `$this->start_time`
  - `end_time`: `$this->end_time`
  - `slot_minutes`: `$this->slot_minutes`
  - `slot_count`: `$this->slot_count`
  - `duration_minutes`: `$this->duration_minutes`
  - `participants`: `$this->participants`
  - `customer_contact_id`: `$this->customer_contact_id`
  - `customer_name`: `$this->customer_name`
  - `customer_email`: `$this->customer_email`
  - `customer_phone`: `$this->customer_phone`
  - `meeting_point`: `$this->meeting_point`
  - `price_net`: `$this->price_net`
  - `vat_regime`: `$this->vat_regime->value`
  - `vat_legal_reference`: `$this->vat_regime->legalReference()`
  - `status`: `$this->status->value`
  - `source`: `$this->source->value`
  - `invoice_id`: `$this->invoice_id`
  - `addons_invoice_id`: `$this->addons_invoice_id`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `package_items`: `$this->relationLoaded('packageItems') ? PackageItemResource::collection($this->packageItems) : []`
  - **Nested Resource `Modules\SkiOutdoorSchool\Http\Resources\PackageItemResource`**:
    - `id`: `$this->id`
    - `lesson_id`: `$this->lesson_id`
    - `enrollment_id`: `$this->enrollment_id`
    - `item_type`: `$this->item_type->value`
    - `description`: `$this->description`
    - `quantity`: `$this->quantity`
    - `days`: `$this->days`
    - `unit_price_net`: `$this->unit_price_net`
    - `vat_rate`: `$this->vat_rate`
    - `line_net`: `$this->lineNet()`
    - `product_id`: `$this->product_id`
    - `status`: `$this->status->value`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/ski-school/level-board`

- **Route Name**: `ski-school.level-board`
- **Action**: `Modules\SkiOutdoorSchool\Http\Controllers\CourseController@levelBoard`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ski_school`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SkiOutdoorSchool\Http\Requests\LevelBoardRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `week_start`: `['required', 'date']`
    - `discipline`: `['nullable', Rule::in(Discipline::values())]`
    - `language`: `['nullable', 'string', 'regex:/^[A-Za-z]{2,3}$/']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\SkiOutdoorSchool\Http\Resources\CourseResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `discipline`: `$this->discipline->value`
  - `level_id`: `$this->level_id`
  - `level`: `$this->relationLoaded('level') && $this->level !== null ? new LevelResource($this->level) : null`
  - `instructor_id`: `$this->instructor_id`
  - `instructor_name`: `$this->relationLoaded('instructor') ? $this->instructor?->fullName() : null`
  - `language_code`: `$this->language_code`
  - `week_start`: `$this->week_start->toDateString()`
  - `end_date`: `$this->end_date->toDateString()`
  - `daily_start_time`: `$this->daily_start_time`
  - `duration_minutes`: `$this->duration_minutes`
  - `capacity`: `$this->capacity`
  - `min_participants`: `$this->min_participants`
  - `enrolled`: `(int) ($this->enrolled_count ?? $this->activeEnrollmentCount())`
  - `meeting_point`: `$this->meeting_point`
  - `price_net`: `$this->price_net`
  - `vat_regime`: `$this->vat_regime->value`
  - `status`: `$this->status->value`
  - `notes`: `$this->notes`
  - `enrollments`: `$this->relationLoaded('enrollments') ? EnrollmentResource::collection($this->enrollments) : []`
  - **Nested Resource `Modules\SkiOutdoorSchool\Http\Resources\LevelResource`**:
    - `id`: `$this->id`
    - `system`: `$this->system->value`
    - `code`: `$this->code`
    - `label_key`: `$this->labelKey()`
    - `sort_order`: `$this->sort_order`
    - `color`: `$this->color`
    - `is_active`: `$this->is_active`
  - **Nested Resource `Modules\SkiOutdoorSchool\Http\Resources\EnrollmentResource`**:
    - `id`: `$this->id`
    - `class_id`: `$this->class_id`
    - `initial_class_id`: `$this->initial_class_id`
    - `contact_id`: `$this->contact_id`
    - `student_name`: `$this->student_name`
    - `birth_date`: `$this->birth_date?->toDateString()`
    - `guardian_name`: `$this->guardian_name`
    - `guardian_email`: `$this->guardian_email`
    - `emergency_contact_name`: `$this->emergency_contact_name`
    - `emergency_contact_phone`: `$this->emergency_contact_phone`
    - `bib_number`: `$this->bib_number`
    - `price_net`: `$this->price_net`
    - `status`: `$this->status->value`
    - `source`: `$this->source->value`
    - `booking_reference`: `$this->booking_reference`
    - `invoice_id`: `$this->invoice_id`
    - `addons_invoice_id`: `$this->addons_invoice_id`
    - `notes`: `$this->notes`
    - `package_items`: `$this->relationLoaded('packageItems') ? PackageItemResource::collection($this->packageItems) : []`
    - `attendance`: `$this->relationLoaded('attendances') ? $this->attendances->map(static fn($row): array => ['date' => $row->attendance_date->toDateString(), 'present' => $row->present, 'class_id' => (string) $row->class_id])->values()->all() : []`
    - `transfers`: `$this->relationLoaded('transfers') ? $this->transfers->map(static fn($row): array => ['from_class_id' => (string) $row->from_class_id, 'to_class_id' => (string) $row->to_class_id, 'reason' => $row->reason, 'transferred_at' => $row->transferred_at->toIso8601String()])->values()->all() : []`
- **JsonResource**: `Modules\SkiOutdoorSchool\Http\Resources\LevelResource`
  - `id`: `$this->id`
  - `system`: `$this->system->value`
  - `code`: `$this->code`
  - `label_key`: `$this->labelKey()`
  - `sort_order`: `$this->sort_order`
  - `color`: `$this->color`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/ski-school/package-items/{id}`

- **Route Name**: `ski-school.package-items.update`
- **Action**: `Modules\SkiOutdoorSchool\Http\Controllers\LessonController@updateItem`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ski_school`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SkiOutdoorSchool\Http\Requests\UpdatePackageItemRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `status`: `['required', Rule::in(PackageItemStatus::values())]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SkiOutdoorSchool\Http\Resources\PackageItemResource`
  - `id`: `$this->id`
  - `lesson_id`: `$this->lesson_id`
  - `enrollment_id`: `$this->enrollment_id`
  - `item_type`: `$this->item_type->value`
  - `description`: `$this->description`
  - `quantity`: `$this->quantity`
  - `days`: `$this->days`
  - `unit_price_net`: `$this->unit_price_net`
  - `vat_rate`: `$this->vat_rate`
  - `line_net`: `$this->lineNet()`
  - `product_id`: `$this->product_id`
  - `status`: `$this->status->value`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/ski-school/payout-statements`

- **Route Name**: `ski-school.statements.index`
- **Action**: `Modules\SkiOutdoorSchool\Http\Controllers\PayoutController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ski_school`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\SkiOutdoorSchool\Http\Resources\PayoutStatementResource`
  - `id`: `$this->id`
  - `instructor_id`: `$this->instructor_id`
  - `instructor_name`: `$this->relationLoaded('instructor') ? $this->instructor?->fullName() : null`
  - `period_month`: `$this->period_month`
  - `reference`: `$this->reference`
  - `hours_total`: `$this->hours_total`
  - `private_hours`: `$this->private_hours`
  - `group_hours`: `$this->group_hours`
  - `gross_total`: `$this->gross_total`
  - `retention_total`: `$this->retention_total`
  - `withholding_percent`: `$this->withholding_percent`
  - `withholding_amount`: `$this->withholding_amount`
  - `net_payable`: `$this->net_payable`
  - `regime`: `$this->regime->value`
  - `status`: `$this->status->value`
  - `issued_at`: `$this->issued_at?->toIso8601String()`
  - `commissions`: `$this->relationLoaded('commissions') ? CommissionResource::collection($this->commissions) : []`
  - **Nested Resource `Modules\SkiOutdoorSchool\Http\Resources\CommissionResource`**:
    - `id`: `$this->id`
    - `instructor_id`: `$this->instructor_id`
    - `source_type`: `$this->source_type->value`
    - `source_id`: `$this->source_id`
    - `work_date`: `$this->work_date->toDateString()`
    - `hours`: `$this->hours`
    - `gross_fee`: `$this->gross_fee`
    - `retention_mode`: `$this->retention_mode->value`
    - `retention_value`: `$this->retention_value`
    - `retention_amount`: `$this->retention_amount`
    - `net_fee`: `$this->net_fee`
    - `payout_statement_id`: `$this->payout_statement_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/ski-school/payout-statements/generate`

- **Route Name**: `ski-school.statements.generate`
- **Action**: `Modules\SkiOutdoorSchool\Http\Controllers\PayoutController@generate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ski_school`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SkiOutdoorSchool\Http\Requests\GeneratePayoutRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `month`: `['required', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/']`
    - `instructor_id`: `['nullable', 'uuid', $this->inTenant('ski_instructors')]`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\SkiOutdoorSchool\Http\Resources\PayoutStatementResource`
  - `id`: `$this->id`
  - `instructor_id`: `$this->instructor_id`
  - `instructor_name`: `$this->relationLoaded('instructor') ? $this->instructor?->fullName() : null`
  - `period_month`: `$this->period_month`
  - `reference`: `$this->reference`
  - `hours_total`: `$this->hours_total`
  - `private_hours`: `$this->private_hours`
  - `group_hours`: `$this->group_hours`
  - `gross_total`: `$this->gross_total`
  - `retention_total`: `$this->retention_total`
  - `withholding_percent`: `$this->withholding_percent`
  - `withholding_amount`: `$this->withholding_amount`
  - `net_payable`: `$this->net_payable`
  - `regime`: `$this->regime->value`
  - `status`: `$this->status->value`
  - `issued_at`: `$this->issued_at?->toIso8601String()`
  - `commissions`: `$this->relationLoaded('commissions') ? CommissionResource::collection($this->commissions) : []`
  - **Nested Resource `Modules\SkiOutdoorSchool\Http\Resources\CommissionResource`**:
    - `id`: `$this->id`
    - `instructor_id`: `$this->instructor_id`
    - `source_type`: `$this->source_type->value`
    - `source_id`: `$this->source_id`
    - `work_date`: `$this->work_date->toDateString()`
    - `hours`: `$this->hours`
    - `gross_fee`: `$this->gross_fee`
    - `retention_mode`: `$this->retention_mode->value`
    - `retention_value`: `$this->retention_value`
    - `retention_amount`: `$this->retention_amount`
    - `net_fee`: `$this->net_fee`
    - `payout_statement_id`: `$this->payout_statement_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/ski-school/payout-statements/{id}`

- **Route Name**: `ski-school.statements.show`
- **Action**: `Modules\SkiOutdoorSchool\Http\Controllers\PayoutController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ski_school`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\SkiOutdoorSchool\Http\Resources\PayoutStatementResource`
  - `id`: `$this->id`
  - `instructor_id`: `$this->instructor_id`
  - `instructor_name`: `$this->relationLoaded('instructor') ? $this->instructor?->fullName() : null`
  - `period_month`: `$this->period_month`
  - `reference`: `$this->reference`
  - `hours_total`: `$this->hours_total`
  - `private_hours`: `$this->private_hours`
  - `group_hours`: `$this->group_hours`
  - `gross_total`: `$this->gross_total`
  - `retention_total`: `$this->retention_total`
  - `withholding_percent`: `$this->withholding_percent`
  - `withholding_amount`: `$this->withholding_amount`
  - `net_payable`: `$this->net_payable`
  - `regime`: `$this->regime->value`
  - `status`: `$this->status->value`
  - `issued_at`: `$this->issued_at?->toIso8601String()`
  - `commissions`: `$this->relationLoaded('commissions') ? CommissionResource::collection($this->commissions) : []`
  - **Nested Resource `Modules\SkiOutdoorSchool\Http\Resources\CommissionResource`**:
    - `id`: `$this->id`
    - `instructor_id`: `$this->instructor_id`
    - `source_type`: `$this->source_type->value`
    - `source_id`: `$this->source_id`
    - `work_date`: `$this->work_date->toDateString()`
    - `hours`: `$this->hours`
    - `gross_fee`: `$this->gross_fee`
    - `retention_mode`: `$this->retention_mode->value`
    - `retention_value`: `$this->retention_value`
    - `retention_amount`: `$this->retention_amount`
    - `net_fee`: `$this->net_fee`
    - `payout_statement_id`: `$this->payout_statement_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/ski-school/payout-statements/{id}`

- **Route Name**: `ski-school.statements.destroy`
- **Action**: `Modules\SkiOutdoorSchool\Http\Controllers\PayoutController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ski_school`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('statement_discarded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/ski-school/payout-statements/{id}/issue`

- **Route Name**: `ski-school.statements.issue`
- **Action**: `Modules\SkiOutdoorSchool\Http\Controllers\PayoutController@issue`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ski_school`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\SkiOutdoorSchool\Http\Resources\PayoutStatementResource`
  - `id`: `$this->id`
  - `instructor_id`: `$this->instructor_id`
  - `instructor_name`: `$this->relationLoaded('instructor') ? $this->instructor?->fullName() : null`
  - `period_month`: `$this->period_month`
  - `reference`: `$this->reference`
  - `hours_total`: `$this->hours_total`
  - `private_hours`: `$this->private_hours`
  - `group_hours`: `$this->group_hours`
  - `gross_total`: `$this->gross_total`
  - `retention_total`: `$this->retention_total`
  - `withholding_percent`: `$this->withholding_percent`
  - `withholding_amount`: `$this->withholding_amount`
  - `net_payable`: `$this->net_payable`
  - `regime`: `$this->regime->value`
  - `status`: `$this->status->value`
  - `issued_at`: `$this->issued_at?->toIso8601String()`
  - `commissions`: `$this->relationLoaded('commissions') ? CommissionResource::collection($this->commissions) : []`
  - **Nested Resource `Modules\SkiOutdoorSchool\Http\Resources\CommissionResource`**:
    - `id`: `$this->id`
    - `instructor_id`: `$this->instructor_id`
    - `source_type`: `$this->source_type->value`
    - `source_id`: `$this->source_id`
    - `work_date`: `$this->work_date->toDateString()`
    - `hours`: `$this->hours`
    - `gross_fee`: `$this->gross_fee`
    - `retention_mode`: `$this->retention_mode->value`
    - `retention_value`: `$this->retention_value`
    - `retention_amount`: `$this->retention_amount`
    - `net_fee`: `$this->net_fee`
    - `payout_statement_id`: `$this->payout_statement_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/ski-school/payout-statements/{id}/pay`

- **Route Name**: `ski-school.statements.pay`
- **Action**: `Modules\SkiOutdoorSchool\Http\Controllers\PayoutController@pay`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ski_school`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\SkiOutdoorSchool\Http\Resources\PayoutStatementResource`
  - `id`: `$this->id`
  - `instructor_id`: `$this->instructor_id`
  - `instructor_name`: `$this->relationLoaded('instructor') ? $this->instructor?->fullName() : null`
  - `period_month`: `$this->period_month`
  - `reference`: `$this->reference`
  - `hours_total`: `$this->hours_total`
  - `private_hours`: `$this->private_hours`
  - `group_hours`: `$this->group_hours`
  - `gross_total`: `$this->gross_total`
  - `retention_total`: `$this->retention_total`
  - `withholding_percent`: `$this->withholding_percent`
  - `withholding_amount`: `$this->withholding_amount`
  - `net_payable`: `$this->net_payable`
  - `regime`: `$this->regime->value`
  - `status`: `$this->status->value`
  - `issued_at`: `$this->issued_at?->toIso8601String()`
  - `commissions`: `$this->relationLoaded('commissions') ? CommissionResource::collection($this->commissions) : []`
  - **Nested Resource `Modules\SkiOutdoorSchool\Http\Resources\CommissionResource`**:
    - `id`: `$this->id`
    - `instructor_id`: `$this->instructor_id`
    - `source_type`: `$this->source_type->value`
    - `source_id`: `$this->source_id`
    - `work_date`: `$this->work_date->toDateString()`
    - `hours`: `$this->hours`
    - `gross_fee`: `$this->gross_fee`
    - `retention_mode`: `$this->retention_mode->value`
    - `retention_value`: `$this->retention_value`
    - `retention_amount`: `$this->retention_amount`
    - `net_fee`: `$this->net_fee`
    - `payout_statement_id`: `$this->payout_statement_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/ski-school/payout-statements/{id}/pdf`

- **Route Name**: `ski-school.statements.pdf`
- **Action**: `Modules\SkiOutdoorSchool\Http\Controllers\PayoutController@pdf`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ski_school`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `format`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->query('format') === 'html')`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/ski-school/payouts/summary`

- **Route Name**: `ski-school.payouts.summary`
- **Action**: `Modules\SkiOutdoorSchool\Http\Controllers\PayoutController@summary`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ski_school`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SkiOutdoorSchool\Http\Requests\PayoutMonthRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `month`: `['required', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(['month' => $request->validated('month'), 'instructors' => $handler->summary((string) $request->validated('month'))], $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/ski-school/planning/board`

- **Route Name**: `ski-school.planning.board`
- **Action**: `Modules\SkiOutdoorSchool\Http\Controllers\PlanningController@board`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ski_school`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SkiOutdoorSchool\Http\Requests\BoardRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `date`: `['nullable', 'date']`
    - `discipline`: `['nullable', Rule::in(Discipline::values())]`
    - `language`: `['nullable', 'string', 'regex:/^[A-Za-z]{2,3}$/']`
    - `instructor_id`: `['nullable', 'uuid', $this->inTenant('ski_instructors')]`
    - `slot_minutes`: `['nullable', 'integer', Rule::in((array) config('ski_school.slot_minutes'))]`
    - `slot_start`: `['nullable', 'date_format:H:i']`
    - `only_available`: `['nullable', 'boolean']`
    - `search`: `['nullable', 'string', 'max:80']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($queries->board((string) ($filters['date'] ?? now()->toDateString()), $filters), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/ski-school/planning/rotation`

- **Route Name**: `ski-school.planning.rotation`
- **Action**: `Modules\SkiOutdoorSchool\Http\Controllers\PlanningController@rotation`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ski_school`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SkiOutdoorSchool\Http\Requests\RotationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `date`: `['required', 'date']`
    - `start_time`: `['required', 'date_format:H:i']`
    - `slot_minutes`: `['required', 'integer', Rule::in((array) config('ski_school.slot_minutes'))]`
    - `slot_count`: `['nullable', 'integer', 'min:1', 'max:' . (int) config('ski_school.max_slots_per_lesson')]`
    - `discipline`: `['required', Rule::in(Discipline::values())]`
    - `language`: `['required', 'string', 'regex:/^[A-Za-z]{2,3}$/']`
    - `requested_instructor_id`: `['nullable', 'uuid', $this->inTenant('ski_instructors')]`
    - `period`: `['nullable', Rule::in(['week', 'month'])]`
    - `ignore_lesson_id`: `['nullable', 'uuid', $this->inTenant('ski_lessons')]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($queries->rotation($request->validated()), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/ski-school/public/{slug}/availability`

- **Route Name**: `ski-school.public.availability`
- **Action**: `Modules\SkiOutdoorSchool\Http\Controllers\PublicBookingController@availability`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:30,1`, `Modules\SkiOutdoorSchool\Http\Middleware\ResolvePublicSchool`

#### Parametri di Route e Query String
- **Route Params**: `slug`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SkiOutdoorSchool\Http\Requests\PublicAvailabilityRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `date`: `['required', 'date', 'after_or_equal:today']`
    - `discipline`: `['required', Rule::in(Discipline::values())]`
    - `language`: `['required', 'string', 'regex:/^[A-Za-z]{2,3}$/']`
    - `slot_minutes`: `['required', 'integer', Rule::in((array) config('ski_school.slot_minutes'))]`
    - `slot_count`: `['nullable', 'integer', 'min:1', 'max:' . (int) config('ski_school.max_slots_per_lesson')]`

#### Response Schema (Status: 200, 404, 422)
- **Inline Response**: `successResponse($handler->availability($request->validated()), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/ski-school/public/{slug}/catalogue`

- **Route Name**: `ski-school.public.catalogue`
- **Action**: `Modules\SkiOutdoorSchool\Http\Controllers\PublicBookingController@catalogue`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:30,1`, `Modules\SkiOutdoorSchool\Http\Middleware\ResolvePublicSchool`

#### Parametri di Route e Query String
- **Route Params**: `slug`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **Inline Response**: `successResponse($handler->catalogue(), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/ski-school/public/{slug}/courses`

- **Route Name**: `ski-school.public.courses`
- **Action**: `Modules\SkiOutdoorSchool\Http\Controllers\PublicBookingController@courses`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:30,1`, `Modules\SkiOutdoorSchool\Http\Middleware\ResolvePublicSchool`

#### Parametri di Route e Query String
- **Route Params**: `slug`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SkiOutdoorSchool\Http\Requests\PublicCourseOfferRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `discipline`: `['nullable', Rule::in(Discipline::values())]`
    - `language`: `['nullable', 'string', 'regex:/^[A-Za-z]{2,3}$/']`
    - `level_id`: `['nullable', 'uuid', $this->levelExists()]`
    - `date_from`: `['nullable', 'date']`

#### Response Schema (Status: 200, 404, 422)
- **Inline Response**: `successResponse($handler->courseOffer($request->validated()), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/ski-school/public/{slug}/courses/{courseId}/enrollments`

- **Route Name**: `ski-school.public.enroll`
- **Action**: `Modules\SkiOutdoorSchool\Http\Controllers\PublicBookingController@enroll`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:30,1`, `Modules\SkiOutdoorSchool\Http\Middleware\ResolvePublicSchool`

#### Parametri di Route e Query String
- **Route Params**: `slug`, `courseId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SkiOutdoorSchool\Http\Requests\PublicEnrollRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `student_name`: `['required', 'string', 'max:160']`
    - `birth_date`: `['nullable', 'date', 'before:today']`
    - `guardian_name`: `['nullable', 'string', 'max:160']`
    - `guardian_email`: `['required', 'email', 'max:160']`
    - `emergency_contact_name`: `['required', 'string', 'max:160']`
    - `emergency_contact_phone`: `['required', 'string', 'max:40']`
    - `notes`: `['nullable', 'string', 'max:1000']`
    - `items`: `['nullable', 'array', 'max:10']`
    - `items.*.item_type`: `['required', Rule::in(PackageItemType::values())]`
    - `items.*.quantity`: `['nullable', 'integer', 'min:1', 'max:10']`
    - `items.*.days`: `['nullable', 'integer', 'min:1', 'max:14']`

#### Response Schema (Status: 201, 404, 422)
- **Inline Response**: `createdResponse($handler->enroll($request->validated() + ['course_id' => $courseId]), $this->message('student_enrolled'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/ski-school/public/{slug}/lessons`

- **Route Name**: `ski-school.public.lessons`
- **Action**: `Modules\SkiOutdoorSchool\Http\Controllers\PublicBookingController@bookLesson`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:30,1`, `Modules\SkiOutdoorSchool\Http\Middleware\ResolvePublicSchool`

#### Parametri di Route e Query String
- **Route Params**: `slug`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SkiOutdoorSchool\Http\Requests\PublicBookLessonRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `discipline`: `['required', Rule::in(Discipline::values())]`
    - `language_code`: `['required', 'string', 'regex:/^[A-Za-z]{2,3}$/']`
    - `lesson_date`: `['required', 'date', 'after_or_equal:today']`
    - `start_time`: `['required', 'date_format:H:i']`
    - `slot_minutes`: `['required', 'integer', Rule::in((array) config('ski_school.slot_minutes'))]`
    - `slot_count`: `['nullable', 'integer', 'min:1', 'max:' . (int) config('ski_school.max_slots_per_lesson')]`
    - `participants`: `['nullable', 'integer', 'min:1', 'max:30']`
    - `customer_name`: `['required', 'string', 'max:160']`
    - `customer_email`: `['required', 'email', 'max:160']`
    - `customer_phone`: `['nullable', 'string', 'max:40']`
    - `level_id`: `['nullable', 'uuid', $this->levelExists()]`
    - `requested_instructor_id`: `['nullable', 'uuid', $this->inTenant('ski_instructors')]`
    - `notes`: `['nullable', 'string', 'max:1000']`
    - `items`: `['nullable', 'array', 'max:10']`
    - `items.*.item_type`: `['required', Rule::in(PackageItemType::values())]`
    - `items.*.quantity`: `['nullable', 'integer', 'min:1', 'max:10']`
    - `items.*.days`: `['nullable', 'integer', 'min:1', 'max:14']`

#### Response Schema (Status: 201, 404, 422)
- **Inline Response**: `createdResponse($handler->bookLesson($request->validated()), $this->message('lesson_booked'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/ski-school/reference`

- **Route Name**: `ski-school.reference`
- **Action**: `Modules\SkiOutdoorSchool\Http\Controllers\OverviewController@reference`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ski_school`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($queries->reference(), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/ski-school/settings`

- **Route Name**: `ski-school.settings.update`
- **Action**: `Modules\SkiOutdoorSchool\Http\Controllers\OverviewController@updateSettings`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ski_school`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SkiOutdoorSchool\Http\Requests\SaveSettingsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `public_slug`: `['sometimes', 'string', 'min:4', 'max:80', 'regex:/^[a-z0-9][a-z0-9-]*$/', Rule::unique('ski_school_settings', 'public_slug')->ignore($this->tenantId(), 'tenant_id')]`
    - `booking_enabled`: `['nullable', 'boolean']`
    - `jurisdiction`: `['nullable', Rule::in(['IT', 'CH'])]`
    - `default_retention_mode`: `['nullable', Rule::in(RetentionMode::values())]`
    - `default_retention_value`: `['nullable', 'numeric', 'min:0', 'max:100000']`
    - `meeting_point`: `['nullable', 'string', 'max:160']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($queries->reference()['settings'], $this->message('settings_saved'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/ski-school/students/transfer`

- **Route Name**: `ski-school.students.transfer`
- **Action**: `Modules\SkiOutdoorSchool\Http\Controllers\CourseController@transfer`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ski_school`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SkiOutdoorSchool\Http\Requests\TransferStudentsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `moves`: `['required', 'array', 'min:1', 'max:100']`
    - `moves.*.enrollment_id`: `['required', 'uuid', $this->inTenant('group_course_enrollments')]`
    - `moves.*.to_class_id`: `['required', 'uuid', $this->inTenant('group_course_classes')]`
    - `reason`: `['nullable', 'string', 'max:200']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\SkiOutdoorSchool\Http\Resources\EnrollmentResource`
  - `id`: `$this->id`
  - `class_id`: `$this->class_id`
  - `initial_class_id`: `$this->initial_class_id`
  - `contact_id`: `$this->contact_id`
  - `student_name`: `$this->student_name`
  - `birth_date`: `$this->birth_date?->toDateString()`
  - `guardian_name`: `$this->guardian_name`
  - `guardian_email`: `$this->guardian_email`
  - `emergency_contact_name`: `$this->emergency_contact_name`
  - `emergency_contact_phone`: `$this->emergency_contact_phone`
  - `bib_number`: `$this->bib_number`
  - `price_net`: `$this->price_net`
  - `status`: `$this->status->value`
  - `source`: `$this->source->value`
  - `booking_reference`: `$this->booking_reference`
  - `invoice_id`: `$this->invoice_id`
  - `addons_invoice_id`: `$this->addons_invoice_id`
  - `notes`: `$this->notes`
  - `package_items`: `$this->relationLoaded('packageItems') ? PackageItemResource::collection($this->packageItems) : []`
  - `attendance`: `$this->relationLoaded('attendances') ? $this->attendances->map(static fn($row): array => ['date' => $row->attendance_date->toDateString(), 'present' => $row->present, 'class_id' => (string) $row->class_id])->values()->all() : []`
  - `transfers`: `$this->relationLoaded('transfers') ? $this->transfers->map(static fn($row): array => ['from_class_id' => (string) $row->from_class_id, 'to_class_id' => (string) $row->to_class_id, 'reason' => $row->reason, 'transferred_at' => $row->transferred_at->toIso8601String()])->values()->all() : []`
  - **Nested Resource `Modules\SkiOutdoorSchool\Http\Resources\PackageItemResource`**:
    - `id`: `$this->id`
    - `lesson_id`: `$this->lesson_id`
    - `enrollment_id`: `$this->enrollment_id`
    - `item_type`: `$this->item_type->value`
    - `description`: `$this->description`
    - `quantity`: `$this->quantity`
    - `days`: `$this->days`
    - `unit_price_net`: `$this->unit_price_net`
    - `vat_rate`: `$this->vat_rate`
    - `line_net`: `$this->lineNet()`
    - `product_id`: `$this->product_id`
    - `status`: `$this->status->value`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

