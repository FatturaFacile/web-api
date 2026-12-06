# Modulo: CHILDCARE

Totale endpoint: **52**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/childcare-family/children` | `api.v1.childcare-family.children` | `Modules\Childcare\Http\Controllers\FamilyPortalController@children` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\Childcare\Http\Middleware\AuthenticateFamilyPortal` |
| `GET|HEAD` | `/api/v1/childcare-family/children/{id}/attendance` | `api.v1.childcare-family.attendance` | `Modules\Childcare\Http\Controllers\FamilyPortalController@attendance` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\Childcare\Http\Middleware\AuthenticateFamilyPortal` |
| `GET|HEAD` | `/api/v1/childcare-family/children/{id}/daily-report` | `api.v1.childcare-family.daily-report` | `Modules\Childcare\Http\Controllers\FamilyPortalController@dailyReport` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\Childcare\Http\Middleware\AuthenticateFamilyPortal` |
| `GET|HEAD` | `/api/v1/childcare-family/documents` | `api.v1.childcare-family.documents` | `Modules\Childcare\Http\Controllers\FamilyPortalController@documents` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\Childcare\Http\Middleware\AuthenticateFamilyPortal` |
| `GET|HEAD` | `/api/v1/childcare-family/documents/{id}/download` | `api.v1.childcare-family.documents.download` | `Modules\Childcare\Http\Controllers\FamilyPortalController@download` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\Childcare\Http\Middleware\AuthenticateFamilyPortal` |
| `POST` | `/api/v1/childcare-family/documents/{id}/sign` | `api.v1.childcare-family.documents.sign` | `Modules\Childcare\Http\Controllers\FamilyPortalController@sign` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\Childcare\Http\Middleware\AuthenticateFamilyPortal` |
| `GET|HEAD` | `/api/v1/childcare-family/invoices` | `api.v1.childcare-family.invoices` | `Modules\Childcare\Http\Controllers\FamilyPortalController@invoices` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\Childcare\Http\Middleware\AuthenticateFamilyPortal` |
| `GET|HEAD` | `/api/v1/childcare-family/messages` | `api.v1.childcare-family.messages` | `Modules\Childcare\Http\Controllers\FamilyPortalController@messages` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\Childcare\Http\Middleware\AuthenticateFamilyPortal` |
| `POST` | `/api/v1/childcare-family/messages` | `api.v1.childcare-family.messages.store` | `Modules\Childcare\Http\Controllers\FamilyPortalController@storeMessage` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\Childcare\Http\Middleware\AuthenticateFamilyPortal` |
| `GET|HEAD` | `/api/v1/childcare/activities` | `api.v1.childcare.activities.index` | `Modules\Childcare\Http\Controllers\CareController@activities` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:childcare` |
| `POST` | `/api/v1/childcare/activities` | `api.v1.childcare.activities.store` | `Modules\Childcare\Http\Controllers\CareController@storeActivity` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:childcare` |
| `POST` | `/api/v1/childcare/activities/{id}/enrolments` | `api.v1.childcare.activities.enrol` | `Modules\Childcare\Http\Controllers\CareController@enrol` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:childcare` |
| `POST` | `/api/v1/childcare/attendances/absence` | `api.v1.childcare.attendances.absence` | `Modules\Childcare\Http\Controllers\AttendanceController@absence` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:childcare` |
| `POST` | `/api/v1/childcare/attendances/check-in` | `api.v1.childcare.attendances.check-in` | `Modules\Childcare\Http\Controllers\AttendanceController@checkIn` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:childcare` |
| `POST` | `/api/v1/childcare/attendances/check-out` | `api.v1.childcare.attendances.check-out` | `Modules\Childcare\Http\Controllers\AttendanceController@checkOut` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:childcare` |
| `GET|HEAD` | `/api/v1/childcare/attendances/register` | `api.v1.childcare.attendances.register` | `Modules\Childcare\Http\Controllers\AttendanceController@register` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:childcare` |
| `PUT` | `/api/v1/childcare/attendances/{id}` | `api.v1.childcare.attendances.correct` | `Modules\Childcare\Http\Controllers\AttendanceController@correct` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:childcare` |
| `GET|HEAD` | `/api/v1/childcare/attendances/{id}/corrections` | `api.v1.childcare.attendances.corrections` | `Modules\Childcare\Http\Controllers\AttendanceController@corrections` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:childcare` |
| `GET|HEAD` | `/api/v1/childcare/billing/bills` | `api.v1.childcare.bills.index` | `Modules\Childcare\Http\Controllers\ChildcareBillingController@bills` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:childcare` |
| `POST` | `/api/v1/childcare/billing/runs` | `api.v1.childcare.billing.run` | `Modules\Childcare\Http\Controllers\ChildcareBillingController@run` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:childcare` |
| `GET|HEAD` | `/api/v1/childcare/billing/subsidies/export` | `api.v1.childcare.subsidies.export` | `Modules\Childcare\Http\Controllers\ChildcareBillingController@exportSubsidies` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:childcare` |
| `GET|HEAD` | `/api/v1/childcare/children` | `api.v1.childcare.children.index` | `Modules\Childcare\Http\Controllers\ChildController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:childcare` |
| `POST` | `/api/v1/childcare/children` | `api.v1.childcare.children.store` | `Modules\Childcare\Http\Controllers\ChildController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:childcare` |
| `GET|HEAD` | `/api/v1/childcare/children/{id}` | `api.v1.childcare.children.show` | `Modules\Childcare\Http\Controllers\ChildController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:childcare` |
| `PUT` | `/api/v1/childcare/children/{id}` | `api.v1.childcare.children.update` | `Modules\Childcare\Http\Controllers\ChildController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:childcare` |
| `POST` | `/api/v1/childcare/children/{id}/admit` | `api.v1.childcare.children.admit` | `Modules\Childcare\Http\Controllers\ChildController@admit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:childcare` |
| `GET|HEAD` | `/api/v1/childcare/children/{id}/daily-report` | `api.v1.childcare.children.daily-report` | `Modules\Childcare\Http\Controllers\CareController@dailyReport` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:childcare` |
| `GET|HEAD` | `/api/v1/childcare/children/{id}/documents` | `api.v1.childcare.children.documents.index` | `Modules\Childcare\Http\Controllers\ChildDocumentController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:childcare` |
| `POST` | `/api/v1/childcare/children/{id}/documents` | `api.v1.childcare.children.documents.store` | `Modules\Childcare\Http\Controllers\ChildDocumentController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:childcare` |
| `POST` | `/api/v1/childcare/children/{id}/fees` | `api.v1.childcare.children.fees.store` | `Modules\Childcare\Http\Controllers\ChildController@storeFee` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:childcare` |
| `GET|HEAD` | `/api/v1/childcare/children/{id}/messages` | `api.v1.childcare.children.messages.index` | `Modules\Childcare\Http\Controllers\CareController@messages` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:childcare` |
| `POST` | `/api/v1/childcare/children/{id}/messages` | `api.v1.childcare.children.messages.store` | `Modules\Childcare\Http\Controllers\CareController@storeMessage` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:childcare` |
| `POST` | `/api/v1/childcare/children/{id}/reference-persons` | `api.v1.childcare.children.reference-persons.store` | `Modules\Childcare\Http\Controllers\ChildController@storeReferencePerson` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:childcare` |
| `POST` | `/api/v1/childcare/children/{id}/weekly-plans` | `api.v1.childcare.children.weekly-plans.store` | `Modules\Childcare\Http\Controllers\ChildController@storeWeeklyPlan` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:childcare` |
| `GET|HEAD` | `/api/v1/childcare/document-requirements` | `api.v1.childcare.document-requirements.index` | `Modules\Childcare\Http\Controllers\ChildDocumentController@requirements` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:childcare` |
| `POST` | `/api/v1/childcare/document-requirements` | `api.v1.childcare.document-requirements.store` | `Modules\Childcare\Http\Controllers\ChildDocumentController@storeRequirement` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:childcare` |
| `GET|HEAD` | `/api/v1/childcare/documents/outstanding` | `api.v1.childcare.documents.outstanding` | `Modules\Childcare\Http\Controllers\ChildDocumentController@outstanding` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:childcare` |
| `GET|HEAD` | `/api/v1/childcare/documents/{id}/download` | `api.v1.childcare.documents.download` | `Modules\Childcare\Http\Controllers\ChildDocumentController@download` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:childcare` |
| `GET|HEAD` | `/api/v1/childcare/fee-plans` | `api.v1.childcare.fee-plans.index` | `Modules\Childcare\Http\Controllers\ChildcareBillingController@feePlans` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:childcare` |
| `POST` | `/api/v1/childcare/fee-plans` | `api.v1.childcare.fee-plans.store` | `Modules\Childcare\Http\Controllers\ChildcareBillingController@storeFeePlan` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:childcare` |
| `GET|HEAD` | `/api/v1/childcare/groups` | `api.v1.childcare.groups.index` | `Modules\Childcare\Http\Controllers\ChildController@groups` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:childcare` |
| `POST` | `/api/v1/childcare/groups` | `api.v1.childcare.groups.store` | `Modules\Childcare\Http\Controllers\ChildController@storeGroup` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:childcare` |
| `GET|HEAD` | `/api/v1/childcare/meals` | `api.v1.childcare.meals` | `Modules\Childcare\Http\Controllers\CareController@meals` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:childcare` |
| `GET|HEAD` | `/api/v1/childcare/notes` | `api.v1.childcare.notes.index` | `Modules\Childcare\Http\Controllers\CareController@notes` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:childcare` |
| `POST` | `/api/v1/childcare/notes` | `api.v1.childcare.notes.store` | `Modules\Childcare\Http\Controllers\CareController@storeNote` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:childcare` |
| `POST` | `/api/v1/childcare/reference-persons/{id}/portal-access` | `api.v1.childcare.reference-persons.portal-access` | `Modules\Childcare\Http\Controllers\ChildController@issuePortalAccess` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:childcare` |
| `GET|HEAD` | `/api/v1/childcare/staff-hours` | `api.v1.childcare.staff-hours` | `Modules\Childcare\Http\Controllers\CareController@staffHours` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:childcare` |
| `POST` | `/api/v1/childcare/staff-shifts` | `api.v1.childcare.staff-shifts.store` | `Modules\Childcare\Http\Controllers\CareController@storeShift` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:childcare` |
| `GET|HEAD` | `/api/v1/childcare/subsidy-rules` | `api.v1.childcare.subsidy-rules.index` | `Modules\Childcare\Http\Controllers\ChildcareBillingController@subsidyRules` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:childcare` |
| `POST` | `/api/v1/childcare/subsidy-rules` | `api.v1.childcare.subsidy-rules.store` | `Modules\Childcare\Http\Controllers\ChildcareBillingController@storeSubsidyRule` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:childcare` |
| `POST` | `/api/v1/childcare/subsidy-rules/{id}/verify` | `api.v1.childcare.subsidy-rules.verify` | `Modules\Childcare\Http\Controllers\ChildcareBillingController@verifySubsidyRule` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:childcare` |
| `GET|HEAD` | `/api/v1/childcare/waiting-list` | `api.v1.childcare.waiting-list` | `Modules\Childcare\Http\Controllers\ChildController@waitingList` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:childcare` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/childcare-family/children`

- **Route Name**: `api.v1.childcare-family.children`
- **Action**: `Modules\Childcare\Http\Controllers\FamilyPortalController@children`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\Childcare\Http\Middleware\AuthenticateFamilyPortal`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200)
- **Inline Response**: `response()->json(['data' => $this->portal->childrenOf($this->contact($request))->map(static fn(Child $child): array => ['id' => $child->id, 'reference_code' => $child->reference_code, 'first_name' => $child->first_name, 'last_name' => $child->last_name])->values()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->portal->childrenOf()`
- **Matrice Branch & Edge Case da Testare**:
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/childcare-family/children/{id}/attendance`

- **Route Name**: `api.v1.childcare-family.attendance`
- **Action**: `Modules\Childcare\Http\Controllers\FamilyPortalController@attendance`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\Childcare\Http\Middleware\AuthenticateFamilyPortal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Childcare\Http\Requests\FamilyRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `return match (str_replace('api.v1.childcare-family.', '', (string) $this->route()?->getName())) {
    'attendance' => ['month' => ['required', 'string', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/']],
    'daily-report' => ['date' => ['required', 'date']],
    'documents.sign' => ['signed_name' => ['required', 'string', 'min:3', 'max:150'], 'accept' => ['accepted']],
    'messages.store' => ['child_id' => ['required', 'uuid'], 'body' => ['required', 'string', 'max:5000']],
    default => [],
};`

#### Response Schema (Status: 200, 404, 422)
- **Inline Response**: `response()->json(['data' => Attendance::query()->where('child_id', $child->id)->whereDate('date', '>=', $start->toDateString())->whereDate('date', '<=', $start->endOfMonth()->toDateString())->orderBy('date')->get()->map(static fn(Attendance $attendance): array => ['date' => $attendance->date->toDateString(), 'status' => $attendance->status, 'absence_reason' => $attendance->absence_reason, 'check_in_at' => $attendance->check_in_at?->format('H:i'), 'check_out_at' => $attendance->check_out_at?->format('H:i')])->values()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->portal->childOf()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/childcare-family/children/{id}/daily-report`

- **Route Name**: `api.v1.childcare-family.daily-report`
- **Action**: `Modules\Childcare\Http\Controllers\FamilyPortalController@dailyReport`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\Childcare\Http\Middleware\AuthenticateFamilyPortal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Childcare\Http\Requests\FamilyRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `return match (str_replace('api.v1.childcare-family.', '', (string) $this->route()?->getName())) {
    'attendance' => ['month' => ['required', 'string', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/']],
    'daily-report' => ['date' => ['required', 'date']],
    'documents.sign' => ['signed_name' => ['required', 'string', 'min:3', 'max:150'], 'accept' => ['accepted']],
    'messages.store' => ['child_id' => ['required', 'uuid'], 'body' => ['required', 'string', 'max:5000']],
    default => [],
};`

#### Response Schema (Status: 200, 404, 422)
- **Inline Response**: `response()->json(['data' => $this->care->dailyReport($this->portal->childOf($this->contact($request), $id), (string) $request->validated('date'))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->care->dailyReport()`, `$this->portal->childOf()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/childcare-family/documents`

- **Route Name**: `api.v1.childcare-family.documents`
- **Action**: `Modules\Childcare\Http\Controllers\FamilyPortalController@documents`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\Childcare\Http\Middleware\AuthenticateFamilyPortal`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200)
- **Inline Response**: `response()->json(['data' => ChildDocument::query()->whereIn('child_id', $childIds)->latest()->get()->map(static fn(ChildDocument $document): array => ['id' => $document->id, 'child_id' => $document->child_id, 'title' => $document->title, 'status' => $document->status, 'has_file' => $document->file_path !== null, 'signed_at' => $document->signed_at?->toIso8601String()])->values()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->portal->childrenOf()`
- **Matrice Branch & Edge Case da Testare**:
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/childcare-family/documents/{id}/download`

- **Route Name**: `api.v1.childcare-family.documents.download`
- **Action**: `Modules\Childcare\Http\Controllers\FamilyPortalController@download`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\Childcare\Http\Middleware\AuthenticateFamilyPortal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->portal->childOf()`, `$this->files->respond()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/childcare-family/documents/{id}/sign`

- **Route Name**: `api.v1.childcare-family.documents.sign`
- **Action**: `Modules\Childcare\Http\Controllers\FamilyPortalController@sign`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\Childcare\Http\Middleware\AuthenticateFamilyPortal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Childcare\Http\Requests\FamilyRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `return match (str_replace('api.v1.childcare-family.', '', (string) $this->route()?->getName())) {
    'attendance' => ['month' => ['required', 'string', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/']],
    'daily-report' => ['date' => ['required', 'date']],
    'documents.sign' => ['signed_name' => ['required', 'string', 'min:3', 'max:150'], 'accept' => ['accepted']],
    'messages.store' => ['child_id' => ['required', 'uuid'], 'body' => ['required', 'string', 'max:5000']],
    default => [],
};`

#### Response Schema (Status: 200, 404, 422)
- **Inline Response**: `response()->json(['data' => ['id' => $document->id, 'status' => $document->status, 'signed_at' => $document->signed_at?->toIso8601String()]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->portal->sign()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/childcare-family/invoices`

- **Route Name**: `api.v1.childcare-family.invoices`
- **Action**: `Modules\Childcare\Http\Controllers\FamilyPortalController@invoices`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\Childcare\Http\Middleware\AuthenticateFamilyPortal`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200)
- **Inline Response**: `response()->json(['data' => Invoice::query()->whereIn('id', $invoiceIds)->where('contact_id', $contact->id)->orderByDesc('date')->get()->map(static fn(Invoice $invoice): array => ['id' => $invoice->id, 'invoice_number' => $invoice->invoice_number, 'date' => $invoice->date->toDateString(), 'currency' => $invoice->currency, 'total_gross' => (string) $invoice->total_gross, 'payment_status' => $invoice->payment_status])->values()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/childcare-family/messages`

- **Route Name**: `api.v1.childcare-family.messages`
- **Action**: `Modules\Childcare\Http\Controllers\FamilyPortalController@messages`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\Childcare\Http\Middleware\AuthenticateFamilyPortal`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200)
- **Inline Response**: `response()->json(['data' => $messages->map(static fn(Message $message): array => ['id' => $message->id, 'child_id' => $message->child_id, 'direction' => $message->direction, 'body' => $message->body, 'created_at' => $message->created_at?->toIso8601String()])->values()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->portal->childrenOf()`
- **Matrice Branch & Edge Case da Testare**:
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/childcare-family/messages`

- **Route Name**: `api.v1.childcare-family.messages.store`
- **Action**: `Modules\Childcare\Http\Controllers\FamilyPortalController@storeMessage`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\Childcare\Http\Middleware\AuthenticateFamilyPortal`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Childcare\Http\Requests\FamilyRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `return match (str_replace('api.v1.childcare-family.', '', (string) $this->route()?->getName())) {
    'attendance' => ['month' => ['required', 'string', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/']],
    'daily-report' => ['date' => ['required', 'date']],
    'documents.sign' => ['signed_name' => ['required', 'string', 'min:3', 'max:150'], 'accept' => ['accepted']],
    'messages.store' => ['child_id' => ['required', 'uuid'], 'body' => ['required', 'string', 'max:5000']],
    default => [],
};`

#### Response Schema (Status: 200, 201, 422)
- **Inline Response**: `response()->json(['data' => ['id' => $message->id]], Response::HTTP_CREATED)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->portal->childOf()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/childcare/activities`

- **Route Name**: `api.v1.childcare.activities.index`
- **Action**: `Modules\Childcare\Http\Controllers\CareController@activities`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:childcare`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Childcare\Http\Resources\ChildcareResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'care', Child::class`
- **Eager Loading (`with`/`load`)**: `'enrolments'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/childcare/activities`

- **Route Name**: `api.v1.childcare.activities.store`
- **Action**: `Modules\Childcare\Http\Controllers\CareController@storeActivity`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:childcare`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Childcare\Http\Requests\CareRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$child = ['required', 'uuid', $this->tenantOwns('cc_children')];
$month = ['required', 'string', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/'];
return match (str_replace('api.v1.childcare.', '', (string) $this->route()?->getName())) {
    'attendances.check-in' => ['child_id' => $child, 'at' => ['nullable', 'date'], 'temperature' => ['nullable', 'decimal:0,1', 'between:34,43']],
    'attendances.check-out' => ['child_id' => $child, 'at' => ['nullable', 'date'], 'picked_up_by' => ['required', 'uuid', $this->tenantOwns('cc_reference_persons')]],
    'attendances.absence' => ['child_id' => $child, 'date' => ['required', 'date'], 'reason' => ['required', 'string', 'in:sick,holiday,other']],
    'attendances.correct' => ['reason' => ['required', 'string', 'min:5', 'max:500'], 'status' => ['sometimes', 'string', 'in:present,absent'], 'absence_reason' => ['sometimes', 'nullable', 'string', 'in:sick,holiday,other'], 'check_in_at' => ['sometimes', 'nullable', 'date'], 'check_out_at' => ['sometimes', 'nullable', 'date'], 'temperature' => ['sometimes', 'nullable', 'decimal:0,1', 'between:34,43']],
    'attendances.register', 'staff-hours' => ['month' => $month, 'group_id' => ['nullable', 'uuid', $this->tenantOwns('cc_groups')]],
    'notes.index' => ['child_id' => ['nullable', 'uuid', $this->tenantOwns('cc_children')], 'date' => ['nullable', 'date']],
    'notes.store' => ['child_id' => $child, 'date' => ['required', 'date'], 'category' => ['required', Rule::in(Note::Categories)], 'body' => ['required', 'string', 'max:5000'], 'visible_to_family' => ['sometimes', 'boolean']],
    'meals' => ['date' => ['required', 'date']],
    'staff-shifts.store' => ['user_id' => ['required', 'uuid', $this->tenantMember()], 'group_id' => ['nullable', 'uuid', $this->tenantOwns('cc_groups')], 'date' => ['required', 'date'], 'starts_at' => ['required', 'date_format:H:i'], 'ends_at' => ['required', 'date_format:H:i', 'after:starts_at'], 'break_minutes' => ['sometimes', 'integer', 'min:0', 'max:600']],
    'activities.store' => ['name' => ['required', 'string', 'max:150'], 'weekday' => ['required', 'integer', 'between:1,7'], 'starts_at' => ['required', 'date_format:H:i'], 'ends_at' => ['required', 'date_format:H:i', 'after:starts_at'], 'capacity' => ['sometimes', 'integer', 'min:0'], 'monthly_fee' => ['sometimes', 'decimal:0,2', 'min:0'], 'tax_rate' => ['sometimes', 'decimal:0,2', 'min:0', 'max:100']],
    'activities.enrol' => ['child_id' => $child, 'valid_from' => ['required', 'date'], 'valid_to' => ['nullable', 'date', 'after_or_equal:valid_from']],
    'children.messages.store' => ['body' => ['required', 'string', 'max:5000']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manageRecords', Child::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/childcare/activities/{id}/enrolments`

- **Route Name**: `api.v1.childcare.activities.enrol`
- **Action**: `Modules\Childcare\Http\Controllers\CareController@enrol`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:childcare`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Childcare\Http\Requests\CareRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$child = ['required', 'uuid', $this->tenantOwns('cc_children')];
$month = ['required', 'string', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/'];
return match (str_replace('api.v1.childcare.', '', (string) $this->route()?->getName())) {
    'attendances.check-in' => ['child_id' => $child, 'at' => ['nullable', 'date'], 'temperature' => ['nullable', 'decimal:0,1', 'between:34,43']],
    'attendances.check-out' => ['child_id' => $child, 'at' => ['nullable', 'date'], 'picked_up_by' => ['required', 'uuid', $this->tenantOwns('cc_reference_persons')]],
    'attendances.absence' => ['child_id' => $child, 'date' => ['required', 'date'], 'reason' => ['required', 'string', 'in:sick,holiday,other']],
    'attendances.correct' => ['reason' => ['required', 'string', 'min:5', 'max:500'], 'status' => ['sometimes', 'string', 'in:present,absent'], 'absence_reason' => ['sometimes', 'nullable', 'string', 'in:sick,holiday,other'], 'check_in_at' => ['sometimes', 'nullable', 'date'], 'check_out_at' => ['sometimes', 'nullable', 'date'], 'temperature' => ['sometimes', 'nullable', 'decimal:0,1', 'between:34,43']],
    'attendances.register', 'staff-hours' => ['month' => $month, 'group_id' => ['nullable', 'uuid', $this->tenantOwns('cc_groups')]],
    'notes.index' => ['child_id' => ['nullable', 'uuid', $this->tenantOwns('cc_children')], 'date' => ['nullable', 'date']],
    'notes.store' => ['child_id' => $child, 'date' => ['required', 'date'], 'category' => ['required', Rule::in(Note::Categories)], 'body' => ['required', 'string', 'max:5000'], 'visible_to_family' => ['sometimes', 'boolean']],
    'meals' => ['date' => ['required', 'date']],
    'staff-shifts.store' => ['user_id' => ['required', 'uuid', $this->tenantMember()], 'group_id' => ['nullable', 'uuid', $this->tenantOwns('cc_groups')], 'date' => ['required', 'date'], 'starts_at' => ['required', 'date_format:H:i'], 'ends_at' => ['required', 'date_format:H:i', 'after:starts_at'], 'break_minutes' => ['sometimes', 'integer', 'min:0', 'max:600']],
    'activities.store' => ['name' => ['required', 'string', 'max:150'], 'weekday' => ['required', 'integer', 'between:1,7'], 'starts_at' => ['required', 'date_format:H:i'], 'ends_at' => ['required', 'date_format:H:i', 'after:starts_at'], 'capacity' => ['sometimes', 'integer', 'min:0'], 'monthly_fee' => ['sometimes', 'decimal:0,2', 'min:0'], 'tax_rate' => ['sometimes', 'decimal:0,2', 'min:0', 'max:100']],
    'activities.enrol' => ['child_id' => $child, 'valid_from' => ['required', 'date'], 'valid_to' => ['nullable', 'date', 'after_or_equal:valid_from']],
    'children.messages.store' => ['body' => ['required', 'string', 'max:5000']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manageRecords', $activity`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/childcare/attendances/absence`

- **Route Name**: `api.v1.childcare.attendances.absence`
- **Action**: `Modules\Childcare\Http\Controllers\AttendanceController@absence`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:childcare`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Childcare\Http\Requests\CareRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$child = ['required', 'uuid', $this->tenantOwns('cc_children')];
$month = ['required', 'string', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/'];
return match (str_replace('api.v1.childcare.', '', (string) $this->route()?->getName())) {
    'attendances.check-in' => ['child_id' => $child, 'at' => ['nullable', 'date'], 'temperature' => ['nullable', 'decimal:0,1', 'between:34,43']],
    'attendances.check-out' => ['child_id' => $child, 'at' => ['nullable', 'date'], 'picked_up_by' => ['required', 'uuid', $this->tenantOwns('cc_reference_persons')]],
    'attendances.absence' => ['child_id' => $child, 'date' => ['required', 'date'], 'reason' => ['required', 'string', 'in:sick,holiday,other']],
    'attendances.correct' => ['reason' => ['required', 'string', 'min:5', 'max:500'], 'status' => ['sometimes', 'string', 'in:present,absent'], 'absence_reason' => ['sometimes', 'nullable', 'string', 'in:sick,holiday,other'], 'check_in_at' => ['sometimes', 'nullable', 'date'], 'check_out_at' => ['sometimes', 'nullable', 'date'], 'temperature' => ['sometimes', 'nullable', 'decimal:0,1', 'between:34,43']],
    'attendances.register', 'staff-hours' => ['month' => $month, 'group_id' => ['nullable', 'uuid', $this->tenantOwns('cc_groups')]],
    'notes.index' => ['child_id' => ['nullable', 'uuid', $this->tenantOwns('cc_children')], 'date' => ['nullable', 'date']],
    'notes.store' => ['child_id' => $child, 'date' => ['required', 'date'], 'category' => ['required', Rule::in(Note::Categories)], 'body' => ['required', 'string', 'max:5000'], 'visible_to_family' => ['sometimes', 'boolean']],
    'meals' => ['date' => ['required', 'date']],
    'staff-shifts.store' => ['user_id' => ['required', 'uuid', $this->tenantMember()], 'group_id' => ['nullable', 'uuid', $this->tenantOwns('cc_groups')], 'date' => ['required', 'date'], 'starts_at' => ['required', 'date_format:H:i'], 'ends_at' => ['required', 'date_format:H:i', 'after:starts_at'], 'break_minutes' => ['sometimes', 'integer', 'min:0', 'max:600']],
    'activities.store' => ['name' => ['required', 'string', 'max:150'], 'weekday' => ['required', 'integer', 'between:1,7'], 'starts_at' => ['required', 'date_format:H:i'], 'ends_at' => ['required', 'date_format:H:i', 'after:starts_at'], 'capacity' => ['sometimes', 'integer', 'min:0'], 'monthly_fee' => ['sometimes', 'decimal:0,2', 'min:0'], 'tax_rate' => ['sometimes', 'decimal:0,2', 'min:0', 'max:100']],
    'activities.enrol' => ['child_id' => $child, 'valid_from' => ['required', 'date'], 'valid_to' => ['nullable', 'date', 'after_or_equal:valid_from']],
    'children.messages.store' => ['body' => ['required', 'string', 'max:5000']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Childcare\Http\Resources\ChildcareResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->attendance->markAbsent()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/childcare/attendances/check-in`

- **Route Name**: `api.v1.childcare.attendances.check-in`
- **Action**: `Modules\Childcare\Http\Controllers\AttendanceController@checkIn`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:childcare`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Childcare\Http\Requests\CareRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$child = ['required', 'uuid', $this->tenantOwns('cc_children')];
$month = ['required', 'string', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/'];
return match (str_replace('api.v1.childcare.', '', (string) $this->route()?->getName())) {
    'attendances.check-in' => ['child_id' => $child, 'at' => ['nullable', 'date'], 'temperature' => ['nullable', 'decimal:0,1', 'between:34,43']],
    'attendances.check-out' => ['child_id' => $child, 'at' => ['nullable', 'date'], 'picked_up_by' => ['required', 'uuid', $this->tenantOwns('cc_reference_persons')]],
    'attendances.absence' => ['child_id' => $child, 'date' => ['required', 'date'], 'reason' => ['required', 'string', 'in:sick,holiday,other']],
    'attendances.correct' => ['reason' => ['required', 'string', 'min:5', 'max:500'], 'status' => ['sometimes', 'string', 'in:present,absent'], 'absence_reason' => ['sometimes', 'nullable', 'string', 'in:sick,holiday,other'], 'check_in_at' => ['sometimes', 'nullable', 'date'], 'check_out_at' => ['sometimes', 'nullable', 'date'], 'temperature' => ['sometimes', 'nullable', 'decimal:0,1', 'between:34,43']],
    'attendances.register', 'staff-hours' => ['month' => $month, 'group_id' => ['nullable', 'uuid', $this->tenantOwns('cc_groups')]],
    'notes.index' => ['child_id' => ['nullable', 'uuid', $this->tenantOwns('cc_children')], 'date' => ['nullable', 'date']],
    'notes.store' => ['child_id' => $child, 'date' => ['required', 'date'], 'category' => ['required', Rule::in(Note::Categories)], 'body' => ['required', 'string', 'max:5000'], 'visible_to_family' => ['sometimes', 'boolean']],
    'meals' => ['date' => ['required', 'date']],
    'staff-shifts.store' => ['user_id' => ['required', 'uuid', $this->tenantMember()], 'group_id' => ['nullable', 'uuid', $this->tenantOwns('cc_groups')], 'date' => ['required', 'date'], 'starts_at' => ['required', 'date_format:H:i'], 'ends_at' => ['required', 'date_format:H:i', 'after:starts_at'], 'break_minutes' => ['sometimes', 'integer', 'min:0', 'max:600']],
    'activities.store' => ['name' => ['required', 'string', 'max:150'], 'weekday' => ['required', 'integer', 'between:1,7'], 'starts_at' => ['required', 'date_format:H:i'], 'ends_at' => ['required', 'date_format:H:i', 'after:starts_at'], 'capacity' => ['sometimes', 'integer', 'min:0'], 'monthly_fee' => ['sometimes', 'decimal:0,2', 'min:0'], 'tax_rate' => ['sometimes', 'decimal:0,2', 'min:0', 'max:100']],
    'activities.enrol' => ['child_id' => $child, 'valid_from' => ['required', 'date'], 'valid_to' => ['nullable', 'date', 'after_or_equal:valid_from']],
    'children.messages.store' => ['body' => ['required', 'string', 'max:5000']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Childcare\Http\Resources\ChildcareResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->attendance->checkIn()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/childcare/attendances/check-out`

- **Route Name**: `api.v1.childcare.attendances.check-out`
- **Action**: `Modules\Childcare\Http\Controllers\AttendanceController@checkOut`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:childcare`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Childcare\Http\Requests\CareRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$child = ['required', 'uuid', $this->tenantOwns('cc_children')];
$month = ['required', 'string', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/'];
return match (str_replace('api.v1.childcare.', '', (string) $this->route()?->getName())) {
    'attendances.check-in' => ['child_id' => $child, 'at' => ['nullable', 'date'], 'temperature' => ['nullable', 'decimal:0,1', 'between:34,43']],
    'attendances.check-out' => ['child_id' => $child, 'at' => ['nullable', 'date'], 'picked_up_by' => ['required', 'uuid', $this->tenantOwns('cc_reference_persons')]],
    'attendances.absence' => ['child_id' => $child, 'date' => ['required', 'date'], 'reason' => ['required', 'string', 'in:sick,holiday,other']],
    'attendances.correct' => ['reason' => ['required', 'string', 'min:5', 'max:500'], 'status' => ['sometimes', 'string', 'in:present,absent'], 'absence_reason' => ['sometimes', 'nullable', 'string', 'in:sick,holiday,other'], 'check_in_at' => ['sometimes', 'nullable', 'date'], 'check_out_at' => ['sometimes', 'nullable', 'date'], 'temperature' => ['sometimes', 'nullable', 'decimal:0,1', 'between:34,43']],
    'attendances.register', 'staff-hours' => ['month' => $month, 'group_id' => ['nullable', 'uuid', $this->tenantOwns('cc_groups')]],
    'notes.index' => ['child_id' => ['nullable', 'uuid', $this->tenantOwns('cc_children')], 'date' => ['nullable', 'date']],
    'notes.store' => ['child_id' => $child, 'date' => ['required', 'date'], 'category' => ['required', Rule::in(Note::Categories)], 'body' => ['required', 'string', 'max:5000'], 'visible_to_family' => ['sometimes', 'boolean']],
    'meals' => ['date' => ['required', 'date']],
    'staff-shifts.store' => ['user_id' => ['required', 'uuid', $this->tenantMember()], 'group_id' => ['nullable', 'uuid', $this->tenantOwns('cc_groups')], 'date' => ['required', 'date'], 'starts_at' => ['required', 'date_format:H:i'], 'ends_at' => ['required', 'date_format:H:i', 'after:starts_at'], 'break_minutes' => ['sometimes', 'integer', 'min:0', 'max:600']],
    'activities.store' => ['name' => ['required', 'string', 'max:150'], 'weekday' => ['required', 'integer', 'between:1,7'], 'starts_at' => ['required', 'date_format:H:i'], 'ends_at' => ['required', 'date_format:H:i', 'after:starts_at'], 'capacity' => ['sometimes', 'integer', 'min:0'], 'monthly_fee' => ['sometimes', 'decimal:0,2', 'min:0'], 'tax_rate' => ['sometimes', 'decimal:0,2', 'min:0', 'max:100']],
    'activities.enrol' => ['child_id' => $child, 'valid_from' => ['required', 'date'], 'valid_to' => ['nullable', 'date', 'after_or_equal:valid_from']],
    'children.messages.store' => ['body' => ['required', 'string', 'max:5000']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Childcare\Http\Resources\ChildcareResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->attendance->checkOut()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/childcare/attendances/register`

- **Route Name**: `api.v1.childcare.attendances.register`
- **Action**: `Modules\Childcare\Http\Controllers\AttendanceController@register`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:childcare`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Childcare\Http\Requests\CareRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$child = ['required', 'uuid', $this->tenantOwns('cc_children')];
$month = ['required', 'string', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/'];
return match (str_replace('api.v1.childcare.', '', (string) $this->route()?->getName())) {
    'attendances.check-in' => ['child_id' => $child, 'at' => ['nullable', 'date'], 'temperature' => ['nullable', 'decimal:0,1', 'between:34,43']],
    'attendances.check-out' => ['child_id' => $child, 'at' => ['nullable', 'date'], 'picked_up_by' => ['required', 'uuid', $this->tenantOwns('cc_reference_persons')]],
    'attendances.absence' => ['child_id' => $child, 'date' => ['required', 'date'], 'reason' => ['required', 'string', 'in:sick,holiday,other']],
    'attendances.correct' => ['reason' => ['required', 'string', 'min:5', 'max:500'], 'status' => ['sometimes', 'string', 'in:present,absent'], 'absence_reason' => ['sometimes', 'nullable', 'string', 'in:sick,holiday,other'], 'check_in_at' => ['sometimes', 'nullable', 'date'], 'check_out_at' => ['sometimes', 'nullable', 'date'], 'temperature' => ['sometimes', 'nullable', 'decimal:0,1', 'between:34,43']],
    'attendances.register', 'staff-hours' => ['month' => $month, 'group_id' => ['nullable', 'uuid', $this->tenantOwns('cc_groups')]],
    'notes.index' => ['child_id' => ['nullable', 'uuid', $this->tenantOwns('cc_children')], 'date' => ['nullable', 'date']],
    'notes.store' => ['child_id' => $child, 'date' => ['required', 'date'], 'category' => ['required', Rule::in(Note::Categories)], 'body' => ['required', 'string', 'max:5000'], 'visible_to_family' => ['sometimes', 'boolean']],
    'meals' => ['date' => ['required', 'date']],
    'staff-shifts.store' => ['user_id' => ['required', 'uuid', $this->tenantMember()], 'group_id' => ['nullable', 'uuid', $this->tenantOwns('cc_groups')], 'date' => ['required', 'date'], 'starts_at' => ['required', 'date_format:H:i'], 'ends_at' => ['required', 'date_format:H:i', 'after:starts_at'], 'break_minutes' => ['sometimes', 'integer', 'min:0', 'max:600']],
    'activities.store' => ['name' => ['required', 'string', 'max:150'], 'weekday' => ['required', 'integer', 'between:1,7'], 'starts_at' => ['required', 'date_format:H:i'], 'ends_at' => ['required', 'date_format:H:i', 'after:starts_at'], 'capacity' => ['sometimes', 'integer', 'min:0'], 'monthly_fee' => ['sometimes', 'decimal:0,2', 'min:0'], 'tax_rate' => ['sometimes', 'decimal:0,2', 'min:0', 'max:100']],
    'activities.enrol' => ['child_id' => $child, 'valid_from' => ['required', 'date'], 'valid_to' => ['nullable', 'date', 'after_or_equal:valid_from']],
    'children.messages.store' => ['body' => ['required', 'string', 'max:5000']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->attendance->register((string) $request->validated('month'), $request->validated('group_id'))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'care', Child::class`
- **Service / Action Calls**: `$this->attendance->register()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/childcare/attendances/{id}`

- **Route Name**: `api.v1.childcare.attendances.correct`
- **Action**: `Modules\Childcare\Http\Controllers\AttendanceController@correct`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:childcare`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Childcare\Http\Requests\CareRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$child = ['required', 'uuid', $this->tenantOwns('cc_children')];
$month = ['required', 'string', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/'];
return match (str_replace('api.v1.childcare.', '', (string) $this->route()?->getName())) {
    'attendances.check-in' => ['child_id' => $child, 'at' => ['nullable', 'date'], 'temperature' => ['nullable', 'decimal:0,1', 'between:34,43']],
    'attendances.check-out' => ['child_id' => $child, 'at' => ['nullable', 'date'], 'picked_up_by' => ['required', 'uuid', $this->tenantOwns('cc_reference_persons')]],
    'attendances.absence' => ['child_id' => $child, 'date' => ['required', 'date'], 'reason' => ['required', 'string', 'in:sick,holiday,other']],
    'attendances.correct' => ['reason' => ['required', 'string', 'min:5', 'max:500'], 'status' => ['sometimes', 'string', 'in:present,absent'], 'absence_reason' => ['sometimes', 'nullable', 'string', 'in:sick,holiday,other'], 'check_in_at' => ['sometimes', 'nullable', 'date'], 'check_out_at' => ['sometimes', 'nullable', 'date'], 'temperature' => ['sometimes', 'nullable', 'decimal:0,1', 'between:34,43']],
    'attendances.register', 'staff-hours' => ['month' => $month, 'group_id' => ['nullable', 'uuid', $this->tenantOwns('cc_groups')]],
    'notes.index' => ['child_id' => ['nullable', 'uuid', $this->tenantOwns('cc_children')], 'date' => ['nullable', 'date']],
    'notes.store' => ['child_id' => $child, 'date' => ['required', 'date'], 'category' => ['required', Rule::in(Note::Categories)], 'body' => ['required', 'string', 'max:5000'], 'visible_to_family' => ['sometimes', 'boolean']],
    'meals' => ['date' => ['required', 'date']],
    'staff-shifts.store' => ['user_id' => ['required', 'uuid', $this->tenantMember()], 'group_id' => ['nullable', 'uuid', $this->tenantOwns('cc_groups')], 'date' => ['required', 'date'], 'starts_at' => ['required', 'date_format:H:i'], 'ends_at' => ['required', 'date_format:H:i', 'after:starts_at'], 'break_minutes' => ['sometimes', 'integer', 'min:0', 'max:600']],
    'activities.store' => ['name' => ['required', 'string', 'max:150'], 'weekday' => ['required', 'integer', 'between:1,7'], 'starts_at' => ['required', 'date_format:H:i'], 'ends_at' => ['required', 'date_format:H:i', 'after:starts_at'], 'capacity' => ['sometimes', 'integer', 'min:0'], 'monthly_fee' => ['sometimes', 'decimal:0,2', 'min:0'], 'tax_rate' => ['sometimes', 'decimal:0,2', 'min:0', 'max:100']],
    'activities.enrol' => ['child_id' => $child, 'valid_from' => ['required', 'date'], 'valid_to' => ['nullable', 'date', 'after_or_equal:valid_from']],
    'children.messages.store' => ['body' => ['required', 'string', 'max:5000']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Childcare\Http\Resources\ChildcareResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'correct', $attendance`
- **Service / Action Calls**: `$this->attendance->correct()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/childcare/attendances/{id}/corrections`

- **Route Name**: `api.v1.childcare.attendances.corrections`
- **Action**: `Modules\Childcare\Http\Controllers\AttendanceController@corrections`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:childcare`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Childcare\Http\Resources\ChildcareResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'correct', $attendance`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/childcare/billing/bills`

- **Route Name**: `api.v1.childcare.bills.index`
- **Action**: `Modules\Childcare\Http\Controllers\ChildcareBillingController@bills`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:childcare`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Childcare\Http\Requests\ChildcareBillingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$month = ['required', 'string', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/'];
return match (str_replace('api.v1.childcare.', '', (string) $this->route()?->getName())) {
    'fee-plans.store' => ['name' => ['required', 'string', 'max:150'], 'basis' => ['required', Rule::in(FeePlan::Bases)], 'amount' => ['required', 'decimal:0,2', 'min:0'], 'meal_amount' => ['sometimes', 'decimal:0,2', 'min:0'], 'tax_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100'], 'currency' => ['required', 'string', 'size:3']],
    'subsidy-rules.store' => ['canton' => ['required', 'string', 'size:2', 'regex:/^[A-Z]{2}$/'], 'name' => ['required', 'string', 'max:150'], 'method' => ['required', Rule::in(SubsidyRule::Methods)], 'parameters' => ['required', 'array'], 'valid_from' => ['required', 'date'], 'valid_to' => ['nullable', 'date', 'after_or_equal:valid_from'], 'source_reference' => ['nullable', 'string', 'max:500']],
    'subsidy-rules.verify' => ['source_reference' => ['required', 'string', 'min:5', 'max:500']],
    'billing.run' => ['period' => $month, 'date' => ['required', 'date']],
    'bills.index' => ['period' => $month],
    'subsidies.export' => ['period' => $month, 'canton' => ['nullable', 'string', 'size:2']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Childcare\Http\Resources\ChildcareResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'bill', Child::class`
- **Eager Loading (`with`/`load`)**: `['child.billingContact', 'invoice']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/childcare/billing/runs`

- **Route Name**: `api.v1.childcare.billing.run`
- **Action**: `Modules\Childcare\Http\Controllers\ChildcareBillingController@run`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:childcare`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Childcare\Http\Requests\ChildcareBillingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$month = ['required', 'string', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/'];
return match (str_replace('api.v1.childcare.', '', (string) $this->route()?->getName())) {
    'fee-plans.store' => ['name' => ['required', 'string', 'max:150'], 'basis' => ['required', Rule::in(FeePlan::Bases)], 'amount' => ['required', 'decimal:0,2', 'min:0'], 'meal_amount' => ['sometimes', 'decimal:0,2', 'min:0'], 'tax_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100'], 'currency' => ['required', 'string', 'size:3']],
    'subsidy-rules.store' => ['canton' => ['required', 'string', 'size:2', 'regex:/^[A-Z]{2}$/'], 'name' => ['required', 'string', 'max:150'], 'method' => ['required', Rule::in(SubsidyRule::Methods)], 'parameters' => ['required', 'array'], 'valid_from' => ['required', 'date'], 'valid_to' => ['nullable', 'date', 'after_or_equal:valid_from'], 'source_reference' => ['nullable', 'string', 'max:500']],
    'subsidy-rules.verify' => ['source_reference' => ['required', 'string', 'min:5', 'max:500']],
    'billing.run' => ['period' => $month, 'date' => ['required', 'date']],
    'bills.index' => ['period' => $month],
    'subsidies.export' => ['period' => $month, 'canton' => ['nullable', 'string', 'size:2']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->billing->run((string) $request->validated('period'), (string) $request->validated('date'))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'bill', Child::class`
- **Service / Action Calls**: `$this->billing->run()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/childcare/billing/subsidies/export`

- **Route Name**: `api.v1.childcare.subsidies.export`
- **Action**: `Modules\Childcare\Http\Controllers\ChildcareBillingController@exportSubsidies`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:childcare`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Childcare\Http\Requests\ChildcareBillingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$month = ['required', 'string', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/'];
return match (str_replace('api.v1.childcare.', '', (string) $this->route()?->getName())) {
    'fee-plans.store' => ['name' => ['required', 'string', 'max:150'], 'basis' => ['required', Rule::in(FeePlan::Bases)], 'amount' => ['required', 'decimal:0,2', 'min:0'], 'meal_amount' => ['sometimes', 'decimal:0,2', 'min:0'], 'tax_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100'], 'currency' => ['required', 'string', 'size:3']],
    'subsidy-rules.store' => ['canton' => ['required', 'string', 'size:2', 'regex:/^[A-Z]{2}$/'], 'name' => ['required', 'string', 'max:150'], 'method' => ['required', Rule::in(SubsidyRule::Methods)], 'parameters' => ['required', 'array'], 'valid_from' => ['required', 'date'], 'valid_to' => ['nullable', 'date', 'after_or_equal:valid_from'], 'source_reference' => ['nullable', 'string', 'max:500']],
    'subsidy-rules.verify' => ['source_reference' => ['required', 'string', 'min:5', 'max:500']],
    'billing.run' => ['period' => $month, 'date' => ['required', 'date']],
    'bills.index' => ['period' => $month],
    'subsidies.export' => ['period' => $month, 'canton' => ['nullable', 'string', 'size:2']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manageRecords', Child::class`
- **Service / Action Calls**: `$this->billing->subsidyExport()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/childcare/children`

- **Route Name**: `api.v1.childcare.children.index`
- **Action**: `Modules\Childcare\Http\Controllers\ChildController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:childcare`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `group_id`
  - `search`
  - `status` (default: `'active'`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Childcare\Http\Resources\ChildcareResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'care', Child::class`
- **Eager Loading (`with`/`load`)**: `['group', 'billingContact']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/childcare/children`

- **Route Name**: `api.v1.childcare.children.store`
- **Action**: `Modules\Childcare\Http\Controllers\ChildController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:childcare`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Childcare\Http\Requests\ChildRecordRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$presence = $this->isMethod('POST') ? 'required' : 'sometimes';
return match (str_replace('api.v1.childcare.', '', (string) $this->route()?->getName())) {
    'groups.store' => ['name' => ['required', 'string', 'max:100'], 'capacity' => ['sometimes', 'integer', 'min:0', 'max:1000']],
    'children.store', 'children.update' => ['group_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('cc_groups')], 'billing_contact_id' => [$presence, 'uuid', $this->tenantOwns('contacts')], 'first_name' => [$presence, 'string', 'max:100'], 'last_name' => [$presence, 'string', 'max:100'], 'birth_date' => ['sometimes', 'nullable', 'date_format:Y-m-d', 'before_or_equal:today'], 'allergies' => ['sometimes', 'nullable', 'string', 'max:2000'], 'dietary_notes' => ['sometimes', 'nullable', 'string', 'max:2000'], 'health_notes' => ['sometimes', 'nullable', 'string', 'max:5000'], 'subsidy_canton' => ['sometimes', 'nullable', 'string', 'size:2', 'regex:/^[A-Z]{2}$/'], 'subsidy_inputs' => ['sometimes', 'nullable', 'array'], 'subsidy_inputs.*' => ['nullable', 'decimal:0,2'], 'enrolled_on' => [$presence, 'date'], 'left_on' => ['sometimes', 'nullable', 'date', 'after_or_equal:enrolled_on'], 'status' => ['sometimes', 'string', $this->isMethod('POST') ? 'in:active,waiting' : 'in:active,left,waiting']],
    'children.admit' => ['group_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('cc_groups')], 'enrolled_on' => ['sometimes', 'nullable', 'date_format:Y-m-d']],
    'children.reference-persons.store' => ['full_name' => ['required', 'string', 'max:150'], 'phone' => ['nullable', 'string', 'max:40'], 'email' => ['nullable', 'email', 'max:180'], 'relationship' => ['required', 'string', 'in:mother,father,guardian,grandparent,relative,other'], 'is_guardian' => ['required', 'boolean'], 'can_pick_up' => ['required', 'boolean'], 'portal_contact_id' => ['nullable', 'uuid', $this->tenantOwns('contacts')]],
    'children.weekly-plans.store' => ['valid_from' => ['required', 'date'], 'valid_to' => ['nullable', 'date', 'after_or_equal:valid_from'], 'days' => ['required', 'array:' . implode(',', WeeklyPlan::Weekdays), 'min:1'], 'days.*.from' => ['required', 'date_format:H:i'], 'days.*.to' => ['required', 'date_format:H:i'], 'days.*.meals' => ['sometimes', 'array'], 'days.*.meals.*' => ['string', Rule::in(WeeklyPlan::Meals)]],
    'children.fees.store' => ['fee_plan_id' => ['required', 'uuid', $this->tenantOwns('cc_fee_plans')], 'valid_from' => ['required', 'date'], 'valid_to' => ['nullable', 'date', 'after_or_equal:valid_from']],
    'document-requirements.store' => ['name' => ['required', 'string', 'max:150'], 'requires_signature' => ['sometimes', 'boolean'], 'is_mandatory' => ['sometimes', 'boolean']],
    'children.documents.store' => ['title' => ['required', 'string', 'max:200'], 'requirement_id' => ['nullable', 'uuid', $this->tenantOwns('cc_document_requirements')], 'file' => ['nullable', 'file', 'mimes:pdf,jpg,jpeg,png', 'max:10240']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manageRecords', Child::class`
- **Service / Action Calls**: `$this->enrolments->register()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/childcare/children/{id}`

- **Route Name**: `api.v1.childcare.children.show`
- **Action**: `Modules\Childcare\Http\Controllers\ChildController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:childcare`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Childcare\Http\Resources\ChildcareResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'care', $child`
- **Eager Loading (`with`/`load`)**: `['referencePersons', 'weeklyPlans']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/childcare/children/{id}`

- **Route Name**: `api.v1.childcare.children.update`
- **Action**: `Modules\Childcare\Http\Controllers\ChildController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:childcare`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Childcare\Http\Requests\ChildRecordRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$presence = $this->isMethod('POST') ? 'required' : 'sometimes';
return match (str_replace('api.v1.childcare.', '', (string) $this->route()?->getName())) {
    'groups.store' => ['name' => ['required', 'string', 'max:100'], 'capacity' => ['sometimes', 'integer', 'min:0', 'max:1000']],
    'children.store', 'children.update' => ['group_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('cc_groups')], 'billing_contact_id' => [$presence, 'uuid', $this->tenantOwns('contacts')], 'first_name' => [$presence, 'string', 'max:100'], 'last_name' => [$presence, 'string', 'max:100'], 'birth_date' => ['sometimes', 'nullable', 'date_format:Y-m-d', 'before_or_equal:today'], 'allergies' => ['sometimes', 'nullable', 'string', 'max:2000'], 'dietary_notes' => ['sometimes', 'nullable', 'string', 'max:2000'], 'health_notes' => ['sometimes', 'nullable', 'string', 'max:5000'], 'subsidy_canton' => ['sometimes', 'nullable', 'string', 'size:2', 'regex:/^[A-Z]{2}$/'], 'subsidy_inputs' => ['sometimes', 'nullable', 'array'], 'subsidy_inputs.*' => ['nullable', 'decimal:0,2'], 'enrolled_on' => [$presence, 'date'], 'left_on' => ['sometimes', 'nullable', 'date', 'after_or_equal:enrolled_on'], 'status' => ['sometimes', 'string', $this->isMethod('POST') ? 'in:active,waiting' : 'in:active,left,waiting']],
    'children.admit' => ['group_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('cc_groups')], 'enrolled_on' => ['sometimes', 'nullable', 'date_format:Y-m-d']],
    'children.reference-persons.store' => ['full_name' => ['required', 'string', 'max:150'], 'phone' => ['nullable', 'string', 'max:40'], 'email' => ['nullable', 'email', 'max:180'], 'relationship' => ['required', 'string', 'in:mother,father,guardian,grandparent,relative,other'], 'is_guardian' => ['required', 'boolean'], 'can_pick_up' => ['required', 'boolean'], 'portal_contact_id' => ['nullable', 'uuid', $this->tenantOwns('contacts')]],
    'children.weekly-plans.store' => ['valid_from' => ['required', 'date'], 'valid_to' => ['nullable', 'date', 'after_or_equal:valid_from'], 'days' => ['required', 'array:' . implode(',', WeeklyPlan::Weekdays), 'min:1'], 'days.*.from' => ['required', 'date_format:H:i'], 'days.*.to' => ['required', 'date_format:H:i'], 'days.*.meals' => ['sometimes', 'array'], 'days.*.meals.*' => ['string', Rule::in(WeeklyPlan::Meals)]],
    'children.fees.store' => ['fee_plan_id' => ['required', 'uuid', $this->tenantOwns('cc_fee_plans')], 'valid_from' => ['required', 'date'], 'valid_to' => ['nullable', 'date', 'after_or_equal:valid_from']],
    'document-requirements.store' => ['name' => ['required', 'string', 'max:150'], 'requires_signature' => ['sometimes', 'boolean'], 'is_mandatory' => ['sometimes', 'boolean']],
    'children.documents.store' => ['title' => ['required', 'string', 'max:200'], 'requirement_id' => ['nullable', 'uuid', $this->tenantOwns('cc_document_requirements')], 'file' => ['nullable', 'file', 'mimes:pdf,jpg,jpeg,png', 'max:10240']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Childcare\Http\Resources\ChildcareResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manageRecords', $child`
- **Service / Action Calls**: `$this->enrolments->change()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/childcare/children/{id}/admit`

- **Route Name**: `api.v1.childcare.children.admit`
- **Action**: `Modules\Childcare\Http\Controllers\ChildController@admit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:childcare`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Childcare\Http\Requests\ChildRecordRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$presence = $this->isMethod('POST') ? 'required' : 'sometimes';
return match (str_replace('api.v1.childcare.', '', (string) $this->route()?->getName())) {
    'groups.store' => ['name' => ['required', 'string', 'max:100'], 'capacity' => ['sometimes', 'integer', 'min:0', 'max:1000']],
    'children.store', 'children.update' => ['group_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('cc_groups')], 'billing_contact_id' => [$presence, 'uuid', $this->tenantOwns('contacts')], 'first_name' => [$presence, 'string', 'max:100'], 'last_name' => [$presence, 'string', 'max:100'], 'birth_date' => ['sometimes', 'nullable', 'date_format:Y-m-d', 'before_or_equal:today'], 'allergies' => ['sometimes', 'nullable', 'string', 'max:2000'], 'dietary_notes' => ['sometimes', 'nullable', 'string', 'max:2000'], 'health_notes' => ['sometimes', 'nullable', 'string', 'max:5000'], 'subsidy_canton' => ['sometimes', 'nullable', 'string', 'size:2', 'regex:/^[A-Z]{2}$/'], 'subsidy_inputs' => ['sometimes', 'nullable', 'array'], 'subsidy_inputs.*' => ['nullable', 'decimal:0,2'], 'enrolled_on' => [$presence, 'date'], 'left_on' => ['sometimes', 'nullable', 'date', 'after_or_equal:enrolled_on'], 'status' => ['sometimes', 'string', $this->isMethod('POST') ? 'in:active,waiting' : 'in:active,left,waiting']],
    'children.admit' => ['group_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('cc_groups')], 'enrolled_on' => ['sometimes', 'nullable', 'date_format:Y-m-d']],
    'children.reference-persons.store' => ['full_name' => ['required', 'string', 'max:150'], 'phone' => ['nullable', 'string', 'max:40'], 'email' => ['nullable', 'email', 'max:180'], 'relationship' => ['required', 'string', 'in:mother,father,guardian,grandparent,relative,other'], 'is_guardian' => ['required', 'boolean'], 'can_pick_up' => ['required', 'boolean'], 'portal_contact_id' => ['nullable', 'uuid', $this->tenantOwns('contacts')]],
    'children.weekly-plans.store' => ['valid_from' => ['required', 'date'], 'valid_to' => ['nullable', 'date', 'after_or_equal:valid_from'], 'days' => ['required', 'array:' . implode(',', WeeklyPlan::Weekdays), 'min:1'], 'days.*.from' => ['required', 'date_format:H:i'], 'days.*.to' => ['required', 'date_format:H:i'], 'days.*.meals' => ['sometimes', 'array'], 'days.*.meals.*' => ['string', Rule::in(WeeklyPlan::Meals)]],
    'children.fees.store' => ['fee_plan_id' => ['required', 'uuid', $this->tenantOwns('cc_fee_plans')], 'valid_from' => ['required', 'date'], 'valid_to' => ['nullable', 'date', 'after_or_equal:valid_from']],
    'document-requirements.store' => ['name' => ['required', 'string', 'max:150'], 'requires_signature' => ['sometimes', 'boolean'], 'is_mandatory' => ['sometimes', 'boolean']],
    'children.documents.store' => ['title' => ['required', 'string', 'max:200'], 'requirement_id' => ['nullable', 'uuid', $this->tenantOwns('cc_document_requirements')], 'file' => ['nullable', 'file', 'mimes:pdf,jpg,jpeg,png', 'max:10240']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Childcare\Http\Resources\ChildcareResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manageRecords', $child`
- **Service / Action Calls**: `$this->enrolments->admit()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/childcare/children/{id}/daily-report`

- **Route Name**: `api.v1.childcare.children.daily-report`
- **Action**: `Modules\Childcare\Http\Controllers\CareController@dailyReport`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:childcare`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `date` (default: `now(`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Childcare\Http\Requests\CareRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$child = ['required', 'uuid', $this->tenantOwns('cc_children')];
$month = ['required', 'string', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/'];
return match (str_replace('api.v1.childcare.', '', (string) $this->route()?->getName())) {
    'attendances.check-in' => ['child_id' => $child, 'at' => ['nullable', 'date'], 'temperature' => ['nullable', 'decimal:0,1', 'between:34,43']],
    'attendances.check-out' => ['child_id' => $child, 'at' => ['nullable', 'date'], 'picked_up_by' => ['required', 'uuid', $this->tenantOwns('cc_reference_persons')]],
    'attendances.absence' => ['child_id' => $child, 'date' => ['required', 'date'], 'reason' => ['required', 'string', 'in:sick,holiday,other']],
    'attendances.correct' => ['reason' => ['required', 'string', 'min:5', 'max:500'], 'status' => ['sometimes', 'string', 'in:present,absent'], 'absence_reason' => ['sometimes', 'nullable', 'string', 'in:sick,holiday,other'], 'check_in_at' => ['sometimes', 'nullable', 'date'], 'check_out_at' => ['sometimes', 'nullable', 'date'], 'temperature' => ['sometimes', 'nullable', 'decimal:0,1', 'between:34,43']],
    'attendances.register', 'staff-hours' => ['month' => $month, 'group_id' => ['nullable', 'uuid', $this->tenantOwns('cc_groups')]],
    'notes.index' => ['child_id' => ['nullable', 'uuid', $this->tenantOwns('cc_children')], 'date' => ['nullable', 'date']],
    'notes.store' => ['child_id' => $child, 'date' => ['required', 'date'], 'category' => ['required', Rule::in(Note::Categories)], 'body' => ['required', 'string', 'max:5000'], 'visible_to_family' => ['sometimes', 'boolean']],
    'meals' => ['date' => ['required', 'date']],
    'staff-shifts.store' => ['user_id' => ['required', 'uuid', $this->tenantMember()], 'group_id' => ['nullable', 'uuid', $this->tenantOwns('cc_groups')], 'date' => ['required', 'date'], 'starts_at' => ['required', 'date_format:H:i'], 'ends_at' => ['required', 'date_format:H:i', 'after:starts_at'], 'break_minutes' => ['sometimes', 'integer', 'min:0', 'max:600']],
    'activities.store' => ['name' => ['required', 'string', 'max:150'], 'weekday' => ['required', 'integer', 'between:1,7'], 'starts_at' => ['required', 'date_format:H:i'], 'ends_at' => ['required', 'date_format:H:i', 'after:starts_at'], 'capacity' => ['sometimes', 'integer', 'min:0'], 'monthly_fee' => ['sometimes', 'decimal:0,2', 'min:0'], 'tax_rate' => ['sometimes', 'decimal:0,2', 'min:0', 'max:100']],
    'activities.enrol' => ['child_id' => $child, 'valid_from' => ['required', 'date'], 'valid_to' => ['nullable', 'date', 'after_or_equal:valid_from']],
    'children.messages.store' => ['body' => ['required', 'string', 'max:5000']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $this->care->dailyReport($this->child($id), $request->string('date', now()->toDateString())->toString())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->care->dailyReport()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/childcare/children/{id}/documents`

- **Route Name**: `api.v1.childcare.children.documents.index`
- **Action**: `Modules\Childcare\Http\Controllers\ChildDocumentController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:childcare`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Childcare\Http\Resources\ChildcareResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/childcare/children/{id}/documents`

- **Route Name**: `api.v1.childcare.children.documents.store`
- **Action**: `Modules\Childcare\Http\Controllers\ChildDocumentController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:childcare`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Childcare\Http\Requests\ChildRecordRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$presence = $this->isMethod('POST') ? 'required' : 'sometimes';
return match (str_replace('api.v1.childcare.', '', (string) $this->route()?->getName())) {
    'groups.store' => ['name' => ['required', 'string', 'max:100'], 'capacity' => ['sometimes', 'integer', 'min:0', 'max:1000']],
    'children.store', 'children.update' => ['group_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('cc_groups')], 'billing_contact_id' => [$presence, 'uuid', $this->tenantOwns('contacts')], 'first_name' => [$presence, 'string', 'max:100'], 'last_name' => [$presence, 'string', 'max:100'], 'birth_date' => ['sometimes', 'nullable', 'date_format:Y-m-d', 'before_or_equal:today'], 'allergies' => ['sometimes', 'nullable', 'string', 'max:2000'], 'dietary_notes' => ['sometimes', 'nullable', 'string', 'max:2000'], 'health_notes' => ['sometimes', 'nullable', 'string', 'max:5000'], 'subsidy_canton' => ['sometimes', 'nullable', 'string', 'size:2', 'regex:/^[A-Z]{2}$/'], 'subsidy_inputs' => ['sometimes', 'nullable', 'array'], 'subsidy_inputs.*' => ['nullable', 'decimal:0,2'], 'enrolled_on' => [$presence, 'date'], 'left_on' => ['sometimes', 'nullable', 'date', 'after_or_equal:enrolled_on'], 'status' => ['sometimes', 'string', $this->isMethod('POST') ? 'in:active,waiting' : 'in:active,left,waiting']],
    'children.admit' => ['group_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('cc_groups')], 'enrolled_on' => ['sometimes', 'nullable', 'date_format:Y-m-d']],
    'children.reference-persons.store' => ['full_name' => ['required', 'string', 'max:150'], 'phone' => ['nullable', 'string', 'max:40'], 'email' => ['nullable', 'email', 'max:180'], 'relationship' => ['required', 'string', 'in:mother,father,guardian,grandparent,relative,other'], 'is_guardian' => ['required', 'boolean'], 'can_pick_up' => ['required', 'boolean'], 'portal_contact_id' => ['nullable', 'uuid', $this->tenantOwns('contacts')]],
    'children.weekly-plans.store' => ['valid_from' => ['required', 'date'], 'valid_to' => ['nullable', 'date', 'after_or_equal:valid_from'], 'days' => ['required', 'array:' . implode(',', WeeklyPlan::Weekdays), 'min:1'], 'days.*.from' => ['required', 'date_format:H:i'], 'days.*.to' => ['required', 'date_format:H:i'], 'days.*.meals' => ['sometimes', 'array'], 'days.*.meals.*' => ['string', Rule::in(WeeklyPlan::Meals)]],
    'children.fees.store' => ['fee_plan_id' => ['required', 'uuid', $this->tenantOwns('cc_fee_plans')], 'valid_from' => ['required', 'date'], 'valid_to' => ['nullable', 'date', 'after_or_equal:valid_from']],
    'document-requirements.store' => ['name' => ['required', 'string', 'max:150'], 'requires_signature' => ['sometimes', 'boolean'], 'is_mandatory' => ['sometimes', 'boolean']],
    'children.documents.store' => ['title' => ['required', 'string', 'max:200'], 'requirement_id' => ['nullable', 'uuid', $this->tenantOwns('cc_document_requirements')], 'file' => ['nullable', 'file', 'mimes:pdf,jpg,jpeg,png', 'max:10240']],
    default => [],
};`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Childcare\Http\Resources\ChildcareResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/childcare/children/{id}/fees`

- **Route Name**: `api.v1.childcare.children.fees.store`
- **Action**: `Modules\Childcare\Http\Controllers\ChildController@storeFee`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:childcare`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Childcare\Http\Requests\ChildRecordRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$presence = $this->isMethod('POST') ? 'required' : 'sometimes';
return match (str_replace('api.v1.childcare.', '', (string) $this->route()?->getName())) {
    'groups.store' => ['name' => ['required', 'string', 'max:100'], 'capacity' => ['sometimes', 'integer', 'min:0', 'max:1000']],
    'children.store', 'children.update' => ['group_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('cc_groups')], 'billing_contact_id' => [$presence, 'uuid', $this->tenantOwns('contacts')], 'first_name' => [$presence, 'string', 'max:100'], 'last_name' => [$presence, 'string', 'max:100'], 'birth_date' => ['sometimes', 'nullable', 'date_format:Y-m-d', 'before_or_equal:today'], 'allergies' => ['sometimes', 'nullable', 'string', 'max:2000'], 'dietary_notes' => ['sometimes', 'nullable', 'string', 'max:2000'], 'health_notes' => ['sometimes', 'nullable', 'string', 'max:5000'], 'subsidy_canton' => ['sometimes', 'nullable', 'string', 'size:2', 'regex:/^[A-Z]{2}$/'], 'subsidy_inputs' => ['sometimes', 'nullable', 'array'], 'subsidy_inputs.*' => ['nullable', 'decimal:0,2'], 'enrolled_on' => [$presence, 'date'], 'left_on' => ['sometimes', 'nullable', 'date', 'after_or_equal:enrolled_on'], 'status' => ['sometimes', 'string', $this->isMethod('POST') ? 'in:active,waiting' : 'in:active,left,waiting']],
    'children.admit' => ['group_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('cc_groups')], 'enrolled_on' => ['sometimes', 'nullable', 'date_format:Y-m-d']],
    'children.reference-persons.store' => ['full_name' => ['required', 'string', 'max:150'], 'phone' => ['nullable', 'string', 'max:40'], 'email' => ['nullable', 'email', 'max:180'], 'relationship' => ['required', 'string', 'in:mother,father,guardian,grandparent,relative,other'], 'is_guardian' => ['required', 'boolean'], 'can_pick_up' => ['required', 'boolean'], 'portal_contact_id' => ['nullable', 'uuid', $this->tenantOwns('contacts')]],
    'children.weekly-plans.store' => ['valid_from' => ['required', 'date'], 'valid_to' => ['nullable', 'date', 'after_or_equal:valid_from'], 'days' => ['required', 'array:' . implode(',', WeeklyPlan::Weekdays), 'min:1'], 'days.*.from' => ['required', 'date_format:H:i'], 'days.*.to' => ['required', 'date_format:H:i'], 'days.*.meals' => ['sometimes', 'array'], 'days.*.meals.*' => ['string', Rule::in(WeeklyPlan::Meals)]],
    'children.fees.store' => ['fee_plan_id' => ['required', 'uuid', $this->tenantOwns('cc_fee_plans')], 'valid_from' => ['required', 'date'], 'valid_to' => ['nullable', 'date', 'after_or_equal:valid_from']],
    'document-requirements.store' => ['name' => ['required', 'string', 'max:150'], 'requires_signature' => ['sometimes', 'boolean'], 'is_mandatory' => ['sometimes', 'boolean']],
    'children.documents.store' => ['title' => ['required', 'string', 'max:200'], 'requirement_id' => ['nullable', 'uuid', $this->tenantOwns('cc_document_requirements')], 'file' => ['nullable', 'file', 'mimes:pdf,jpg,jpeg,png', 'max:10240']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/childcare/children/{id}/messages`

- **Route Name**: `api.v1.childcare.children.messages.index`
- **Action**: `Modules\Childcare\Http\Controllers\CareController@messages`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:childcare`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Childcare\Http\Resources\ChildcareResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/childcare/children/{id}/messages`

- **Route Name**: `api.v1.childcare.children.messages.store`
- **Action**: `Modules\Childcare\Http\Controllers\CareController@storeMessage`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:childcare`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Childcare\Http\Requests\CareRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$child = ['required', 'uuid', $this->tenantOwns('cc_children')];
$month = ['required', 'string', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/'];
return match (str_replace('api.v1.childcare.', '', (string) $this->route()?->getName())) {
    'attendances.check-in' => ['child_id' => $child, 'at' => ['nullable', 'date'], 'temperature' => ['nullable', 'decimal:0,1', 'between:34,43']],
    'attendances.check-out' => ['child_id' => $child, 'at' => ['nullable', 'date'], 'picked_up_by' => ['required', 'uuid', $this->tenantOwns('cc_reference_persons')]],
    'attendances.absence' => ['child_id' => $child, 'date' => ['required', 'date'], 'reason' => ['required', 'string', 'in:sick,holiday,other']],
    'attendances.correct' => ['reason' => ['required', 'string', 'min:5', 'max:500'], 'status' => ['sometimes', 'string', 'in:present,absent'], 'absence_reason' => ['sometimes', 'nullable', 'string', 'in:sick,holiday,other'], 'check_in_at' => ['sometimes', 'nullable', 'date'], 'check_out_at' => ['sometimes', 'nullable', 'date'], 'temperature' => ['sometimes', 'nullable', 'decimal:0,1', 'between:34,43']],
    'attendances.register', 'staff-hours' => ['month' => $month, 'group_id' => ['nullable', 'uuid', $this->tenantOwns('cc_groups')]],
    'notes.index' => ['child_id' => ['nullable', 'uuid', $this->tenantOwns('cc_children')], 'date' => ['nullable', 'date']],
    'notes.store' => ['child_id' => $child, 'date' => ['required', 'date'], 'category' => ['required', Rule::in(Note::Categories)], 'body' => ['required', 'string', 'max:5000'], 'visible_to_family' => ['sometimes', 'boolean']],
    'meals' => ['date' => ['required', 'date']],
    'staff-shifts.store' => ['user_id' => ['required', 'uuid', $this->tenantMember()], 'group_id' => ['nullable', 'uuid', $this->tenantOwns('cc_groups')], 'date' => ['required', 'date'], 'starts_at' => ['required', 'date_format:H:i'], 'ends_at' => ['required', 'date_format:H:i', 'after:starts_at'], 'break_minutes' => ['sometimes', 'integer', 'min:0', 'max:600']],
    'activities.store' => ['name' => ['required', 'string', 'max:150'], 'weekday' => ['required', 'integer', 'between:1,7'], 'starts_at' => ['required', 'date_format:H:i'], 'ends_at' => ['required', 'date_format:H:i', 'after:starts_at'], 'capacity' => ['sometimes', 'integer', 'min:0'], 'monthly_fee' => ['sometimes', 'decimal:0,2', 'min:0'], 'tax_rate' => ['sometimes', 'decimal:0,2', 'min:0', 'max:100']],
    'activities.enrol' => ['child_id' => $child, 'valid_from' => ['required', 'date'], 'valid_to' => ['nullable', 'date', 'after_or_equal:valid_from']],
    'children.messages.store' => ['body' => ['required', 'string', 'max:5000']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/childcare/children/{id}/reference-persons`

- **Route Name**: `api.v1.childcare.children.reference-persons.store`
- **Action**: `Modules\Childcare\Http\Controllers\ChildController@storeReferencePerson`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:childcare`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Childcare\Http\Requests\ChildRecordRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$presence = $this->isMethod('POST') ? 'required' : 'sometimes';
return match (str_replace('api.v1.childcare.', '', (string) $this->route()?->getName())) {
    'groups.store' => ['name' => ['required', 'string', 'max:100'], 'capacity' => ['sometimes', 'integer', 'min:0', 'max:1000']],
    'children.store', 'children.update' => ['group_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('cc_groups')], 'billing_contact_id' => [$presence, 'uuid', $this->tenantOwns('contacts')], 'first_name' => [$presence, 'string', 'max:100'], 'last_name' => [$presence, 'string', 'max:100'], 'birth_date' => ['sometimes', 'nullable', 'date_format:Y-m-d', 'before_or_equal:today'], 'allergies' => ['sometimes', 'nullable', 'string', 'max:2000'], 'dietary_notes' => ['sometimes', 'nullable', 'string', 'max:2000'], 'health_notes' => ['sometimes', 'nullable', 'string', 'max:5000'], 'subsidy_canton' => ['sometimes', 'nullable', 'string', 'size:2', 'regex:/^[A-Z]{2}$/'], 'subsidy_inputs' => ['sometimes', 'nullable', 'array'], 'subsidy_inputs.*' => ['nullable', 'decimal:0,2'], 'enrolled_on' => [$presence, 'date'], 'left_on' => ['sometimes', 'nullable', 'date', 'after_or_equal:enrolled_on'], 'status' => ['sometimes', 'string', $this->isMethod('POST') ? 'in:active,waiting' : 'in:active,left,waiting']],
    'children.admit' => ['group_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('cc_groups')], 'enrolled_on' => ['sometimes', 'nullable', 'date_format:Y-m-d']],
    'children.reference-persons.store' => ['full_name' => ['required', 'string', 'max:150'], 'phone' => ['nullable', 'string', 'max:40'], 'email' => ['nullable', 'email', 'max:180'], 'relationship' => ['required', 'string', 'in:mother,father,guardian,grandparent,relative,other'], 'is_guardian' => ['required', 'boolean'], 'can_pick_up' => ['required', 'boolean'], 'portal_contact_id' => ['nullable', 'uuid', $this->tenantOwns('contacts')]],
    'children.weekly-plans.store' => ['valid_from' => ['required', 'date'], 'valid_to' => ['nullable', 'date', 'after_or_equal:valid_from'], 'days' => ['required', 'array:' . implode(',', WeeklyPlan::Weekdays), 'min:1'], 'days.*.from' => ['required', 'date_format:H:i'], 'days.*.to' => ['required', 'date_format:H:i'], 'days.*.meals' => ['sometimes', 'array'], 'days.*.meals.*' => ['string', Rule::in(WeeklyPlan::Meals)]],
    'children.fees.store' => ['fee_plan_id' => ['required', 'uuid', $this->tenantOwns('cc_fee_plans')], 'valid_from' => ['required', 'date'], 'valid_to' => ['nullable', 'date', 'after_or_equal:valid_from']],
    'document-requirements.store' => ['name' => ['required', 'string', 'max:150'], 'requires_signature' => ['sometimes', 'boolean'], 'is_mandatory' => ['sometimes', 'boolean']],
    'children.documents.store' => ['title' => ['required', 'string', 'max:200'], 'requirement_id' => ['nullable', 'uuid', $this->tenantOwns('cc_document_requirements')], 'file' => ['nullable', 'file', 'mimes:pdf,jpg,jpeg,png', 'max:10240']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/childcare/children/{id}/weekly-plans`

- **Route Name**: `api.v1.childcare.children.weekly-plans.store`
- **Action**: `Modules\Childcare\Http\Controllers\ChildController@storeWeeklyPlan`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:childcare`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Childcare\Http\Requests\ChildRecordRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$presence = $this->isMethod('POST') ? 'required' : 'sometimes';
return match (str_replace('api.v1.childcare.', '', (string) $this->route()?->getName())) {
    'groups.store' => ['name' => ['required', 'string', 'max:100'], 'capacity' => ['sometimes', 'integer', 'min:0', 'max:1000']],
    'children.store', 'children.update' => ['group_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('cc_groups')], 'billing_contact_id' => [$presence, 'uuid', $this->tenantOwns('contacts')], 'first_name' => [$presence, 'string', 'max:100'], 'last_name' => [$presence, 'string', 'max:100'], 'birth_date' => ['sometimes', 'nullable', 'date_format:Y-m-d', 'before_or_equal:today'], 'allergies' => ['sometimes', 'nullable', 'string', 'max:2000'], 'dietary_notes' => ['sometimes', 'nullable', 'string', 'max:2000'], 'health_notes' => ['sometimes', 'nullable', 'string', 'max:5000'], 'subsidy_canton' => ['sometimes', 'nullable', 'string', 'size:2', 'regex:/^[A-Z]{2}$/'], 'subsidy_inputs' => ['sometimes', 'nullable', 'array'], 'subsidy_inputs.*' => ['nullable', 'decimal:0,2'], 'enrolled_on' => [$presence, 'date'], 'left_on' => ['sometimes', 'nullable', 'date', 'after_or_equal:enrolled_on'], 'status' => ['sometimes', 'string', $this->isMethod('POST') ? 'in:active,waiting' : 'in:active,left,waiting']],
    'children.admit' => ['group_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('cc_groups')], 'enrolled_on' => ['sometimes', 'nullable', 'date_format:Y-m-d']],
    'children.reference-persons.store' => ['full_name' => ['required', 'string', 'max:150'], 'phone' => ['nullable', 'string', 'max:40'], 'email' => ['nullable', 'email', 'max:180'], 'relationship' => ['required', 'string', 'in:mother,father,guardian,grandparent,relative,other'], 'is_guardian' => ['required', 'boolean'], 'can_pick_up' => ['required', 'boolean'], 'portal_contact_id' => ['nullable', 'uuid', $this->tenantOwns('contacts')]],
    'children.weekly-plans.store' => ['valid_from' => ['required', 'date'], 'valid_to' => ['nullable', 'date', 'after_or_equal:valid_from'], 'days' => ['required', 'array:' . implode(',', WeeklyPlan::Weekdays), 'min:1'], 'days.*.from' => ['required', 'date_format:H:i'], 'days.*.to' => ['required', 'date_format:H:i'], 'days.*.meals' => ['sometimes', 'array'], 'days.*.meals.*' => ['string', Rule::in(WeeklyPlan::Meals)]],
    'children.fees.store' => ['fee_plan_id' => ['required', 'uuid', $this->tenantOwns('cc_fee_plans')], 'valid_from' => ['required', 'date'], 'valid_to' => ['nullable', 'date', 'after_or_equal:valid_from']],
    'document-requirements.store' => ['name' => ['required', 'string', 'max:150'], 'requires_signature' => ['sometimes', 'boolean'], 'is_mandatory' => ['sometimes', 'boolean']],
    'children.documents.store' => ['title' => ['required', 'string', 'max:200'], 'requirement_id' => ['nullable', 'uuid', $this->tenantOwns('cc_document_requirements')], 'file' => ['nullable', 'file', 'mimes:pdf,jpg,jpeg,png', 'max:10240']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/childcare/document-requirements`

- **Route Name**: `api.v1.childcare.document-requirements.index`
- **Action**: `Modules\Childcare\Http\Controllers\ChildDocumentController@requirements`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:childcare`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Childcare\Http\Resources\ChildcareResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manageRecords', Child::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/childcare/document-requirements`

- **Route Name**: `api.v1.childcare.document-requirements.store`
- **Action**: `Modules\Childcare\Http\Controllers\ChildDocumentController@storeRequirement`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:childcare`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Childcare\Http\Requests\ChildRecordRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$presence = $this->isMethod('POST') ? 'required' : 'sometimes';
return match (str_replace('api.v1.childcare.', '', (string) $this->route()?->getName())) {
    'groups.store' => ['name' => ['required', 'string', 'max:100'], 'capacity' => ['sometimes', 'integer', 'min:0', 'max:1000']],
    'children.store', 'children.update' => ['group_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('cc_groups')], 'billing_contact_id' => [$presence, 'uuid', $this->tenantOwns('contacts')], 'first_name' => [$presence, 'string', 'max:100'], 'last_name' => [$presence, 'string', 'max:100'], 'birth_date' => ['sometimes', 'nullable', 'date_format:Y-m-d', 'before_or_equal:today'], 'allergies' => ['sometimes', 'nullable', 'string', 'max:2000'], 'dietary_notes' => ['sometimes', 'nullable', 'string', 'max:2000'], 'health_notes' => ['sometimes', 'nullable', 'string', 'max:5000'], 'subsidy_canton' => ['sometimes', 'nullable', 'string', 'size:2', 'regex:/^[A-Z]{2}$/'], 'subsidy_inputs' => ['sometimes', 'nullable', 'array'], 'subsidy_inputs.*' => ['nullable', 'decimal:0,2'], 'enrolled_on' => [$presence, 'date'], 'left_on' => ['sometimes', 'nullable', 'date', 'after_or_equal:enrolled_on'], 'status' => ['sometimes', 'string', $this->isMethod('POST') ? 'in:active,waiting' : 'in:active,left,waiting']],
    'children.admit' => ['group_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('cc_groups')], 'enrolled_on' => ['sometimes', 'nullable', 'date_format:Y-m-d']],
    'children.reference-persons.store' => ['full_name' => ['required', 'string', 'max:150'], 'phone' => ['nullable', 'string', 'max:40'], 'email' => ['nullable', 'email', 'max:180'], 'relationship' => ['required', 'string', 'in:mother,father,guardian,grandparent,relative,other'], 'is_guardian' => ['required', 'boolean'], 'can_pick_up' => ['required', 'boolean'], 'portal_contact_id' => ['nullable', 'uuid', $this->tenantOwns('contacts')]],
    'children.weekly-plans.store' => ['valid_from' => ['required', 'date'], 'valid_to' => ['nullable', 'date', 'after_or_equal:valid_from'], 'days' => ['required', 'array:' . implode(',', WeeklyPlan::Weekdays), 'min:1'], 'days.*.from' => ['required', 'date_format:H:i'], 'days.*.to' => ['required', 'date_format:H:i'], 'days.*.meals' => ['sometimes', 'array'], 'days.*.meals.*' => ['string', Rule::in(WeeklyPlan::Meals)]],
    'children.fees.store' => ['fee_plan_id' => ['required', 'uuid', $this->tenantOwns('cc_fee_plans')], 'valid_from' => ['required', 'date'], 'valid_to' => ['nullable', 'date', 'after_or_equal:valid_from']],
    'document-requirements.store' => ['name' => ['required', 'string', 'max:150'], 'requires_signature' => ['sometimes', 'boolean'], 'is_mandatory' => ['sometimes', 'boolean']],
    'children.documents.store' => ['title' => ['required', 'string', 'max:200'], 'requirement_id' => ['nullable', 'uuid', $this->tenantOwns('cc_document_requirements')], 'file' => ['nullable', 'file', 'mimes:pdf,jpg,jpeg,png', 'max:10240']],
    default => [],
};`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Childcare\Http\Resources\ChildcareResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manageRecords', Child::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/childcare/documents/outstanding`

- **Route Name**: `api.v1.childcare.documents.outstanding`
- **Action**: `Modules\Childcare\Http\Controllers\ChildDocumentController@outstanding`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:childcare`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => ['children' => $rows, 'total_missing' => array_sum(array_map(static fn(array $row): int => count($row['missing']), $rows))]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manageRecords', Child::class`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($missing !== [])`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/childcare/documents/{id}/download`

- **Route Name**: `api.v1.childcare.documents.download`
- **Action**: `Modules\Childcare\Http\Controllers\ChildDocumentController@download`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:childcare`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manageRecords', $document`
- **Service / Action Calls**: `$this->files->respond()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/childcare/fee-plans`

- **Route Name**: `api.v1.childcare.fee-plans.index`
- **Action**: `Modules\Childcare\Http\Controllers\ChildcareBillingController@feePlans`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:childcare`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Childcare\Http\Resources\ChildcareResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'bill', Child::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/childcare/fee-plans`

- **Route Name**: `api.v1.childcare.fee-plans.store`
- **Action**: `Modules\Childcare\Http\Controllers\ChildcareBillingController@storeFeePlan`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:childcare`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Childcare\Http\Requests\ChildcareBillingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$month = ['required', 'string', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/'];
return match (str_replace('api.v1.childcare.', '', (string) $this->route()?->getName())) {
    'fee-plans.store' => ['name' => ['required', 'string', 'max:150'], 'basis' => ['required', Rule::in(FeePlan::Bases)], 'amount' => ['required', 'decimal:0,2', 'min:0'], 'meal_amount' => ['sometimes', 'decimal:0,2', 'min:0'], 'tax_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100'], 'currency' => ['required', 'string', 'size:3']],
    'subsidy-rules.store' => ['canton' => ['required', 'string', 'size:2', 'regex:/^[A-Z]{2}$/'], 'name' => ['required', 'string', 'max:150'], 'method' => ['required', Rule::in(SubsidyRule::Methods)], 'parameters' => ['required', 'array'], 'valid_from' => ['required', 'date'], 'valid_to' => ['nullable', 'date', 'after_or_equal:valid_from'], 'source_reference' => ['nullable', 'string', 'max:500']],
    'subsidy-rules.verify' => ['source_reference' => ['required', 'string', 'min:5', 'max:500']],
    'billing.run' => ['period' => $month, 'date' => ['required', 'date']],
    'bills.index' => ['period' => $month],
    'subsidies.export' => ['period' => $month, 'canton' => ['nullable', 'string', 'size:2']],
    default => [],
};`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Childcare\Http\Resources\ChildcareResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'bill', Child::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/childcare/groups`

- **Route Name**: `api.v1.childcare.groups.index`
- **Action**: `Modules\Childcare\Http\Controllers\ChildController@groups`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:childcare`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Childcare\Http\Resources\ChildcareResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'care', Child::class`
- **Service / Action Calls**: `$this->enrolments->occupancy()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/childcare/groups`

- **Route Name**: `api.v1.childcare.groups.store`
- **Action**: `Modules\Childcare\Http\Controllers\ChildController@storeGroup`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:childcare`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Childcare\Http\Requests\ChildRecordRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$presence = $this->isMethod('POST') ? 'required' : 'sometimes';
return match (str_replace('api.v1.childcare.', '', (string) $this->route()?->getName())) {
    'groups.store' => ['name' => ['required', 'string', 'max:100'], 'capacity' => ['sometimes', 'integer', 'min:0', 'max:1000']],
    'children.store', 'children.update' => ['group_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('cc_groups')], 'billing_contact_id' => [$presence, 'uuid', $this->tenantOwns('contacts')], 'first_name' => [$presence, 'string', 'max:100'], 'last_name' => [$presence, 'string', 'max:100'], 'birth_date' => ['sometimes', 'nullable', 'date_format:Y-m-d', 'before_or_equal:today'], 'allergies' => ['sometimes', 'nullable', 'string', 'max:2000'], 'dietary_notes' => ['sometimes', 'nullable', 'string', 'max:2000'], 'health_notes' => ['sometimes', 'nullable', 'string', 'max:5000'], 'subsidy_canton' => ['sometimes', 'nullable', 'string', 'size:2', 'regex:/^[A-Z]{2}$/'], 'subsidy_inputs' => ['sometimes', 'nullable', 'array'], 'subsidy_inputs.*' => ['nullable', 'decimal:0,2'], 'enrolled_on' => [$presence, 'date'], 'left_on' => ['sometimes', 'nullable', 'date', 'after_or_equal:enrolled_on'], 'status' => ['sometimes', 'string', $this->isMethod('POST') ? 'in:active,waiting' : 'in:active,left,waiting']],
    'children.admit' => ['group_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('cc_groups')], 'enrolled_on' => ['sometimes', 'nullable', 'date_format:Y-m-d']],
    'children.reference-persons.store' => ['full_name' => ['required', 'string', 'max:150'], 'phone' => ['nullable', 'string', 'max:40'], 'email' => ['nullable', 'email', 'max:180'], 'relationship' => ['required', 'string', 'in:mother,father,guardian,grandparent,relative,other'], 'is_guardian' => ['required', 'boolean'], 'can_pick_up' => ['required', 'boolean'], 'portal_contact_id' => ['nullable', 'uuid', $this->tenantOwns('contacts')]],
    'children.weekly-plans.store' => ['valid_from' => ['required', 'date'], 'valid_to' => ['nullable', 'date', 'after_or_equal:valid_from'], 'days' => ['required', 'array:' . implode(',', WeeklyPlan::Weekdays), 'min:1'], 'days.*.from' => ['required', 'date_format:H:i'], 'days.*.to' => ['required', 'date_format:H:i'], 'days.*.meals' => ['sometimes', 'array'], 'days.*.meals.*' => ['string', Rule::in(WeeklyPlan::Meals)]],
    'children.fees.store' => ['fee_plan_id' => ['required', 'uuid', $this->tenantOwns('cc_fee_plans')], 'valid_from' => ['required', 'date'], 'valid_to' => ['nullable', 'date', 'after_or_equal:valid_from']],
    'document-requirements.store' => ['name' => ['required', 'string', 'max:150'], 'requires_signature' => ['sometimes', 'boolean'], 'is_mandatory' => ['sometimes', 'boolean']],
    'children.documents.store' => ['title' => ['required', 'string', 'max:200'], 'requirement_id' => ['nullable', 'uuid', $this->tenantOwns('cc_document_requirements')], 'file' => ['nullable', 'file', 'mimes:pdf,jpg,jpeg,png', 'max:10240']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manageRecords', Child::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/childcare/meals`

- **Route Name**: `api.v1.childcare.meals`
- **Action**: `Modules\Childcare\Http\Controllers\CareController@meals`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:childcare`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Childcare\Http\Requests\CareRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$child = ['required', 'uuid', $this->tenantOwns('cc_children')];
$month = ['required', 'string', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/'];
return match (str_replace('api.v1.childcare.', '', (string) $this->route()?->getName())) {
    'attendances.check-in' => ['child_id' => $child, 'at' => ['nullable', 'date'], 'temperature' => ['nullable', 'decimal:0,1', 'between:34,43']],
    'attendances.check-out' => ['child_id' => $child, 'at' => ['nullable', 'date'], 'picked_up_by' => ['required', 'uuid', $this->tenantOwns('cc_reference_persons')]],
    'attendances.absence' => ['child_id' => $child, 'date' => ['required', 'date'], 'reason' => ['required', 'string', 'in:sick,holiday,other']],
    'attendances.correct' => ['reason' => ['required', 'string', 'min:5', 'max:500'], 'status' => ['sometimes', 'string', 'in:present,absent'], 'absence_reason' => ['sometimes', 'nullable', 'string', 'in:sick,holiday,other'], 'check_in_at' => ['sometimes', 'nullable', 'date'], 'check_out_at' => ['sometimes', 'nullable', 'date'], 'temperature' => ['sometimes', 'nullable', 'decimal:0,1', 'between:34,43']],
    'attendances.register', 'staff-hours' => ['month' => $month, 'group_id' => ['nullable', 'uuid', $this->tenantOwns('cc_groups')]],
    'notes.index' => ['child_id' => ['nullable', 'uuid', $this->tenantOwns('cc_children')], 'date' => ['nullable', 'date']],
    'notes.store' => ['child_id' => $child, 'date' => ['required', 'date'], 'category' => ['required', Rule::in(Note::Categories)], 'body' => ['required', 'string', 'max:5000'], 'visible_to_family' => ['sometimes', 'boolean']],
    'meals' => ['date' => ['required', 'date']],
    'staff-shifts.store' => ['user_id' => ['required', 'uuid', $this->tenantMember()], 'group_id' => ['nullable', 'uuid', $this->tenantOwns('cc_groups')], 'date' => ['required', 'date'], 'starts_at' => ['required', 'date_format:H:i'], 'ends_at' => ['required', 'date_format:H:i', 'after:starts_at'], 'break_minutes' => ['sometimes', 'integer', 'min:0', 'max:600']],
    'activities.store' => ['name' => ['required', 'string', 'max:150'], 'weekday' => ['required', 'integer', 'between:1,7'], 'starts_at' => ['required', 'date_format:H:i'], 'ends_at' => ['required', 'date_format:H:i', 'after:starts_at'], 'capacity' => ['sometimes', 'integer', 'min:0'], 'monthly_fee' => ['sometimes', 'decimal:0,2', 'min:0'], 'tax_rate' => ['sometimes', 'decimal:0,2', 'min:0', 'max:100']],
    'activities.enrol' => ['child_id' => $child, 'valid_from' => ['required', 'date'], 'valid_to' => ['nullable', 'date', 'after_or_equal:valid_from']],
    'children.messages.store' => ['body' => ['required', 'string', 'max:5000']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->care->mealCounts((string) $request->validated('date'))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'care', Child::class`
- **Service / Action Calls**: `$this->care->mealCounts()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/childcare/notes`

- **Route Name**: `api.v1.childcare.notes.index`
- **Action**: `Modules\Childcare\Http\Controllers\CareController@notes`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:childcare`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Childcare\Http\Requests\CareRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$child = ['required', 'uuid', $this->tenantOwns('cc_children')];
$month = ['required', 'string', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/'];
return match (str_replace('api.v1.childcare.', '', (string) $this->route()?->getName())) {
    'attendances.check-in' => ['child_id' => $child, 'at' => ['nullable', 'date'], 'temperature' => ['nullable', 'decimal:0,1', 'between:34,43']],
    'attendances.check-out' => ['child_id' => $child, 'at' => ['nullable', 'date'], 'picked_up_by' => ['required', 'uuid', $this->tenantOwns('cc_reference_persons')]],
    'attendances.absence' => ['child_id' => $child, 'date' => ['required', 'date'], 'reason' => ['required', 'string', 'in:sick,holiday,other']],
    'attendances.correct' => ['reason' => ['required', 'string', 'min:5', 'max:500'], 'status' => ['sometimes', 'string', 'in:present,absent'], 'absence_reason' => ['sometimes', 'nullable', 'string', 'in:sick,holiday,other'], 'check_in_at' => ['sometimes', 'nullable', 'date'], 'check_out_at' => ['sometimes', 'nullable', 'date'], 'temperature' => ['sometimes', 'nullable', 'decimal:0,1', 'between:34,43']],
    'attendances.register', 'staff-hours' => ['month' => $month, 'group_id' => ['nullable', 'uuid', $this->tenantOwns('cc_groups')]],
    'notes.index' => ['child_id' => ['nullable', 'uuid', $this->tenantOwns('cc_children')], 'date' => ['nullable', 'date']],
    'notes.store' => ['child_id' => $child, 'date' => ['required', 'date'], 'category' => ['required', Rule::in(Note::Categories)], 'body' => ['required', 'string', 'max:5000'], 'visible_to_family' => ['sometimes', 'boolean']],
    'meals' => ['date' => ['required', 'date']],
    'staff-shifts.store' => ['user_id' => ['required', 'uuid', $this->tenantMember()], 'group_id' => ['nullable', 'uuid', $this->tenantOwns('cc_groups')], 'date' => ['required', 'date'], 'starts_at' => ['required', 'date_format:H:i'], 'ends_at' => ['required', 'date_format:H:i', 'after:starts_at'], 'break_minutes' => ['sometimes', 'integer', 'min:0', 'max:600']],
    'activities.store' => ['name' => ['required', 'string', 'max:150'], 'weekday' => ['required', 'integer', 'between:1,7'], 'starts_at' => ['required', 'date_format:H:i'], 'ends_at' => ['required', 'date_format:H:i', 'after:starts_at'], 'capacity' => ['sometimes', 'integer', 'min:0'], 'monthly_fee' => ['sometimes', 'decimal:0,2', 'min:0'], 'tax_rate' => ['sometimes', 'decimal:0,2', 'min:0', 'max:100']],
    'activities.enrol' => ['child_id' => $child, 'valid_from' => ['required', 'date'], 'valid_to' => ['nullable', 'date', 'after_or_equal:valid_from']],
    'children.messages.store' => ['body' => ['required', 'string', 'max:5000']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Childcare\Http\Resources\ChildcareResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'care', Child::class`
- **Eager Loading (`with`/`load`)**: `'child'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/childcare/notes`

- **Route Name**: `api.v1.childcare.notes.store`
- **Action**: `Modules\Childcare\Http\Controllers\CareController@storeNote`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:childcare`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Childcare\Http\Requests\CareRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$child = ['required', 'uuid', $this->tenantOwns('cc_children')];
$month = ['required', 'string', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/'];
return match (str_replace('api.v1.childcare.', '', (string) $this->route()?->getName())) {
    'attendances.check-in' => ['child_id' => $child, 'at' => ['nullable', 'date'], 'temperature' => ['nullable', 'decimal:0,1', 'between:34,43']],
    'attendances.check-out' => ['child_id' => $child, 'at' => ['nullable', 'date'], 'picked_up_by' => ['required', 'uuid', $this->tenantOwns('cc_reference_persons')]],
    'attendances.absence' => ['child_id' => $child, 'date' => ['required', 'date'], 'reason' => ['required', 'string', 'in:sick,holiday,other']],
    'attendances.correct' => ['reason' => ['required', 'string', 'min:5', 'max:500'], 'status' => ['sometimes', 'string', 'in:present,absent'], 'absence_reason' => ['sometimes', 'nullable', 'string', 'in:sick,holiday,other'], 'check_in_at' => ['sometimes', 'nullable', 'date'], 'check_out_at' => ['sometimes', 'nullable', 'date'], 'temperature' => ['sometimes', 'nullable', 'decimal:0,1', 'between:34,43']],
    'attendances.register', 'staff-hours' => ['month' => $month, 'group_id' => ['nullable', 'uuid', $this->tenantOwns('cc_groups')]],
    'notes.index' => ['child_id' => ['nullable', 'uuid', $this->tenantOwns('cc_children')], 'date' => ['nullable', 'date']],
    'notes.store' => ['child_id' => $child, 'date' => ['required', 'date'], 'category' => ['required', Rule::in(Note::Categories)], 'body' => ['required', 'string', 'max:5000'], 'visible_to_family' => ['sometimes', 'boolean']],
    'meals' => ['date' => ['required', 'date']],
    'staff-shifts.store' => ['user_id' => ['required', 'uuid', $this->tenantMember()], 'group_id' => ['nullable', 'uuid', $this->tenantOwns('cc_groups')], 'date' => ['required', 'date'], 'starts_at' => ['required', 'date_format:H:i'], 'ends_at' => ['required', 'date_format:H:i', 'after:starts_at'], 'break_minutes' => ['sometimes', 'integer', 'min:0', 'max:600']],
    'activities.store' => ['name' => ['required', 'string', 'max:150'], 'weekday' => ['required', 'integer', 'between:1,7'], 'starts_at' => ['required', 'date_format:H:i'], 'ends_at' => ['required', 'date_format:H:i', 'after:starts_at'], 'capacity' => ['sometimes', 'integer', 'min:0'], 'monthly_fee' => ['sometimes', 'decimal:0,2', 'min:0'], 'tax_rate' => ['sometimes', 'decimal:0,2', 'min:0', 'max:100']],
    'activities.enrol' => ['child_id' => $child, 'valid_from' => ['required', 'date'], 'valid_to' => ['nullable', 'date', 'after_or_equal:valid_from']],
    'children.messages.store' => ['body' => ['required', 'string', 'max:5000']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/childcare/reference-persons/{id}/portal-access`

- **Route Name**: `api.v1.childcare.reference-persons.portal-access`
- **Action**: `Modules\Childcare\Http\Controllers\ChildController@issuePortalAccess`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:childcare`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => ['message' => 'Link sent']], Response::HTTP_ACCEPTED)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manageRecords', $person`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/childcare/staff-hours`

- **Route Name**: `api.v1.childcare.staff-hours`
- **Action**: `Modules\Childcare\Http\Controllers\CareController@staffHours`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:childcare`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Childcare\Http\Requests\CareRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$child = ['required', 'uuid', $this->tenantOwns('cc_children')];
$month = ['required', 'string', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/'];
return match (str_replace('api.v1.childcare.', '', (string) $this->route()?->getName())) {
    'attendances.check-in' => ['child_id' => $child, 'at' => ['nullable', 'date'], 'temperature' => ['nullable', 'decimal:0,1', 'between:34,43']],
    'attendances.check-out' => ['child_id' => $child, 'at' => ['nullable', 'date'], 'picked_up_by' => ['required', 'uuid', $this->tenantOwns('cc_reference_persons')]],
    'attendances.absence' => ['child_id' => $child, 'date' => ['required', 'date'], 'reason' => ['required', 'string', 'in:sick,holiday,other']],
    'attendances.correct' => ['reason' => ['required', 'string', 'min:5', 'max:500'], 'status' => ['sometimes', 'string', 'in:present,absent'], 'absence_reason' => ['sometimes', 'nullable', 'string', 'in:sick,holiday,other'], 'check_in_at' => ['sometimes', 'nullable', 'date'], 'check_out_at' => ['sometimes', 'nullable', 'date'], 'temperature' => ['sometimes', 'nullable', 'decimal:0,1', 'between:34,43']],
    'attendances.register', 'staff-hours' => ['month' => $month, 'group_id' => ['nullable', 'uuid', $this->tenantOwns('cc_groups')]],
    'notes.index' => ['child_id' => ['nullable', 'uuid', $this->tenantOwns('cc_children')], 'date' => ['nullable', 'date']],
    'notes.store' => ['child_id' => $child, 'date' => ['required', 'date'], 'category' => ['required', Rule::in(Note::Categories)], 'body' => ['required', 'string', 'max:5000'], 'visible_to_family' => ['sometimes', 'boolean']],
    'meals' => ['date' => ['required', 'date']],
    'staff-shifts.store' => ['user_id' => ['required', 'uuid', $this->tenantMember()], 'group_id' => ['nullable', 'uuid', $this->tenantOwns('cc_groups')], 'date' => ['required', 'date'], 'starts_at' => ['required', 'date_format:H:i'], 'ends_at' => ['required', 'date_format:H:i', 'after:starts_at'], 'break_minutes' => ['sometimes', 'integer', 'min:0', 'max:600']],
    'activities.store' => ['name' => ['required', 'string', 'max:150'], 'weekday' => ['required', 'integer', 'between:1,7'], 'starts_at' => ['required', 'date_format:H:i'], 'ends_at' => ['required', 'date_format:H:i', 'after:starts_at'], 'capacity' => ['sometimes', 'integer', 'min:0'], 'monthly_fee' => ['sometimes', 'decimal:0,2', 'min:0'], 'tax_rate' => ['sometimes', 'decimal:0,2', 'min:0', 'max:100']],
    'activities.enrol' => ['child_id' => $child, 'valid_from' => ['required', 'date'], 'valid_to' => ['nullable', 'date', 'after_or_equal:valid_from']],
    'children.messages.store' => ['body' => ['required', 'string', 'max:5000']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->care->staffHours((string) $request->validated('month'))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manageRecords', Child::class`
- **Service / Action Calls**: `$this->care->staffHours()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/childcare/staff-shifts`

- **Route Name**: `api.v1.childcare.staff-shifts.store`
- **Action**: `Modules\Childcare\Http\Controllers\CareController@storeShift`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:childcare`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Childcare\Http\Requests\CareRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$child = ['required', 'uuid', $this->tenantOwns('cc_children')];
$month = ['required', 'string', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/'];
return match (str_replace('api.v1.childcare.', '', (string) $this->route()?->getName())) {
    'attendances.check-in' => ['child_id' => $child, 'at' => ['nullable', 'date'], 'temperature' => ['nullable', 'decimal:0,1', 'between:34,43']],
    'attendances.check-out' => ['child_id' => $child, 'at' => ['nullable', 'date'], 'picked_up_by' => ['required', 'uuid', $this->tenantOwns('cc_reference_persons')]],
    'attendances.absence' => ['child_id' => $child, 'date' => ['required', 'date'], 'reason' => ['required', 'string', 'in:sick,holiday,other']],
    'attendances.correct' => ['reason' => ['required', 'string', 'min:5', 'max:500'], 'status' => ['sometimes', 'string', 'in:present,absent'], 'absence_reason' => ['sometimes', 'nullable', 'string', 'in:sick,holiday,other'], 'check_in_at' => ['sometimes', 'nullable', 'date'], 'check_out_at' => ['sometimes', 'nullable', 'date'], 'temperature' => ['sometimes', 'nullable', 'decimal:0,1', 'between:34,43']],
    'attendances.register', 'staff-hours' => ['month' => $month, 'group_id' => ['nullable', 'uuid', $this->tenantOwns('cc_groups')]],
    'notes.index' => ['child_id' => ['nullable', 'uuid', $this->tenantOwns('cc_children')], 'date' => ['nullable', 'date']],
    'notes.store' => ['child_id' => $child, 'date' => ['required', 'date'], 'category' => ['required', Rule::in(Note::Categories)], 'body' => ['required', 'string', 'max:5000'], 'visible_to_family' => ['sometimes', 'boolean']],
    'meals' => ['date' => ['required', 'date']],
    'staff-shifts.store' => ['user_id' => ['required', 'uuid', $this->tenantMember()], 'group_id' => ['nullable', 'uuid', $this->tenantOwns('cc_groups')], 'date' => ['required', 'date'], 'starts_at' => ['required', 'date_format:H:i'], 'ends_at' => ['required', 'date_format:H:i', 'after:starts_at'], 'break_minutes' => ['sometimes', 'integer', 'min:0', 'max:600']],
    'activities.store' => ['name' => ['required', 'string', 'max:150'], 'weekday' => ['required', 'integer', 'between:1,7'], 'starts_at' => ['required', 'date_format:H:i'], 'ends_at' => ['required', 'date_format:H:i', 'after:starts_at'], 'capacity' => ['sometimes', 'integer', 'min:0'], 'monthly_fee' => ['sometimes', 'decimal:0,2', 'min:0'], 'tax_rate' => ['sometimes', 'decimal:0,2', 'min:0', 'max:100']],
    'activities.enrol' => ['child_id' => $child, 'valid_from' => ['required', 'date'], 'valid_to' => ['nullable', 'date', 'after_or_equal:valid_from']],
    'children.messages.store' => ['body' => ['required', 'string', 'max:5000']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `(string`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/childcare/subsidy-rules`

- **Route Name**: `api.v1.childcare.subsidy-rules.index`
- **Action**: `Modules\Childcare\Http\Controllers\ChildcareBillingController@subsidyRules`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:childcare`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Childcare\Http\Resources\ChildcareResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'bill', Child::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/childcare/subsidy-rules`

- **Route Name**: `api.v1.childcare.subsidy-rules.store`
- **Action**: `Modules\Childcare\Http\Controllers\ChildcareBillingController@storeSubsidyRule`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:childcare`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Childcare\Http\Requests\ChildcareBillingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$month = ['required', 'string', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/'];
return match (str_replace('api.v1.childcare.', '', (string) $this->route()?->getName())) {
    'fee-plans.store' => ['name' => ['required', 'string', 'max:150'], 'basis' => ['required', Rule::in(FeePlan::Bases)], 'amount' => ['required', 'decimal:0,2', 'min:0'], 'meal_amount' => ['sometimes', 'decimal:0,2', 'min:0'], 'tax_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100'], 'currency' => ['required', 'string', 'size:3']],
    'subsidy-rules.store' => ['canton' => ['required', 'string', 'size:2', 'regex:/^[A-Z]{2}$/'], 'name' => ['required', 'string', 'max:150'], 'method' => ['required', Rule::in(SubsidyRule::Methods)], 'parameters' => ['required', 'array'], 'valid_from' => ['required', 'date'], 'valid_to' => ['nullable', 'date', 'after_or_equal:valid_from'], 'source_reference' => ['nullable', 'string', 'max:500']],
    'subsidy-rules.verify' => ['source_reference' => ['required', 'string', 'min:5', 'max:500']],
    'billing.run' => ['period' => $month, 'date' => ['required', 'date']],
    'bills.index' => ['period' => $month],
    'subsidies.export' => ['period' => $month, 'canton' => ['nullable', 'string', 'size:2']],
    default => [],
};`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Childcare\Http\Resources\ChildcareResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manageRecords', Child::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/childcare/subsidy-rules/{id}/verify`

- **Route Name**: `api.v1.childcare.subsidy-rules.verify`
- **Action**: `Modules\Childcare\Http\Controllers\ChildcareBillingController@verifySubsidyRule`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:childcare`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Childcare\Http\Requests\ChildcareBillingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$month = ['required', 'string', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/'];
return match (str_replace('api.v1.childcare.', '', (string) $this->route()?->getName())) {
    'fee-plans.store' => ['name' => ['required', 'string', 'max:150'], 'basis' => ['required', Rule::in(FeePlan::Bases)], 'amount' => ['required', 'decimal:0,2', 'min:0'], 'meal_amount' => ['sometimes', 'decimal:0,2', 'min:0'], 'tax_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100'], 'currency' => ['required', 'string', 'size:3']],
    'subsidy-rules.store' => ['canton' => ['required', 'string', 'size:2', 'regex:/^[A-Z]{2}$/'], 'name' => ['required', 'string', 'max:150'], 'method' => ['required', Rule::in(SubsidyRule::Methods)], 'parameters' => ['required', 'array'], 'valid_from' => ['required', 'date'], 'valid_to' => ['nullable', 'date', 'after_or_equal:valid_from'], 'source_reference' => ['nullable', 'string', 'max:500']],
    'subsidy-rules.verify' => ['source_reference' => ['required', 'string', 'min:5', 'max:500']],
    'billing.run' => ['period' => $month, 'date' => ['required', 'date']],
    'bills.index' => ['period' => $month],
    'subsidies.export' => ['period' => $month, 'canton' => ['nullable', 'string', 'size:2']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Childcare\Http\Resources\ChildcareResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manageRecords', $rule`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($rule->isVerified())`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/childcare/waiting-list`

- **Route Name**: `api.v1.childcare.waiting-list`
- **Action**: `Modules\Childcare\Http\Controllers\ChildController@waitingList`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:childcare`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Childcare\Http\Resources\ChildcareResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manageRecords', Child::class`
- **Service / Action Calls**: `$this->enrolments->waitingList()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

