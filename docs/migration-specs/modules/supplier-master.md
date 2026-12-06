# Modulo: SUPPLIER MASTER

Totale endpoint: **28**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/procurement/supplier-master/certification-types` | `supplier-master.certification-types` | `Modules\SupplierMaster\Http\Controllers\CertificationController@catalog` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `PUT` | `/api/v1/procurement/supplier-master/certifications/{id}` | `supplier-master.certifications.update` | `Modules\SupplierMaster\Http\Controllers\CertificationController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `DELETE` | `/api/v1/procurement/supplier-master/certifications/{id}` | `supplier-master.certifications.destroy` | `Modules\SupplierMaster\Http\Controllers\CertificationController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/procurement/supplier-master/certifications/{id}/verify` | `supplier-master.certifications.verify` | `Modules\SupplierMaster\Http\Controllers\CertificationController@verify` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `GET|HEAD` | `/api/v1/procurement/supplier-master/export` | `supplier-master.export` | `Modules\SupplierMaster\Http\Controllers\ExportController@export` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/procurement/supplier-master/lookups/vies` | `supplier-master.lookups.vies` | `Modules\SupplierMaster\Http\Controllers\LookupController@vies` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/procurement/supplier-master/lookups/zefix` | `supplier-master.lookups.zefix` | `Modules\SupplierMaster\Http\Controllers\LookupController@zefix` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `PUT` | `/api/v1/procurement/supplier-master/onboardings/{id}/answers` | `supplier-master.onboarding.answers` | `Modules\SupplierMaster\Http\Controllers\OnboardingController@saveAnswers` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/procurement/supplier-master/onboardings/{id}/decision` | `supplier-master.onboarding.decide` | `Modules\SupplierMaster\Http\Controllers\OnboardingController@decide` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/procurement/supplier-master/onboardings/{id}/submit` | `supplier-master.onboarding.submit` | `Modules\SupplierMaster\Http\Controllers\OnboardingController@submit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/procurement/supplier-master/overrides/{id}/revoke` | `supplier-master.overrides.revoke` | `Modules\SupplierMaster\Http\Controllers\RatingController@revokeOverride` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/procurement/supplier-master/ratings/recalculate` | `supplier-master.ratings.recalculate-all` | `Modules\SupplierMaster\Http\Controllers\RatingController@recalculateAll` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `GET|HEAD` | `/api/v1/procurement/supplier-master/settings` | `supplier-master.settings.show` | `Modules\SupplierMaster\Http\Controllers\SettingsController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `PUT` | `/api/v1/procurement/supplier-master/settings` | `supplier-master.settings.update` | `Modules\SupplierMaster\Http\Controllers\SettingsController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `GET|HEAD` | `/api/v1/procurement/supplier-master/suppliers` | `supplier-master.suppliers.index` | `Modules\SupplierMaster\Http\Controllers\SupplierMasterController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `GET|HEAD` | `/api/v1/procurement/supplier-master/suppliers/{id}/certifications` | `supplier-master.certifications.index` | `Modules\SupplierMaster\Http\Controllers\CertificationController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/procurement/supplier-master/suppliers/{id}/certifications` | `supplier-master.certifications.store` | `Modules\SupplierMaster\Http\Controllers\CertificationController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `GET|HEAD` | `/api/v1/procurement/supplier-master/suppliers/{id}/onboarding` | `supplier-master.onboarding.show` | `Modules\SupplierMaster\Http\Controllers\OnboardingController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/procurement/supplier-master/suppliers/{id}/onboarding` | `supplier-master.onboarding.start` | `Modules\SupplierMaster\Http\Controllers\OnboardingController@start` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `GET|HEAD` | `/api/v1/procurement/supplier-master/suppliers/{id}/overrides` | `supplier-master.overrides.index` | `Modules\SupplierMaster\Http\Controllers\RatingController@overrides` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/procurement/supplier-master/suppliers/{id}/overrides` | `supplier-master.overrides.store` | `Modules\SupplierMaster\Http\Controllers\RatingController@grantOverride` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `GET|HEAD` | `/api/v1/procurement/supplier-master/suppliers/{id}/po-eligibility` | `supplier-master.eligibility` | `Modules\SupplierMaster\Http\Controllers\RatingController@eligibility` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `GET|HEAD` | `/api/v1/procurement/supplier-master/suppliers/{id}/profile` | `supplier-master.suppliers.profile` | `Modules\SupplierMaster\Http\Controllers\SupplierMasterController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `PUT` | `/api/v1/procurement/supplier-master/suppliers/{id}/profile` | `supplier-master.suppliers.profile.update` | `Modules\SupplierMaster\Http\Controllers\SupplierMasterController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `GET|HEAD` | `/api/v1/procurement/supplier-master/suppliers/{id}/rating` | `supplier-master.rating.show` | `Modules\SupplierMaster\Http\Controllers\RatingController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `GET|HEAD` | `/api/v1/procurement/supplier-master/suppliers/{id}/rating/history` | `supplier-master.rating.history` | `Modules\SupplierMaster\Http\Controllers\RatingController@history` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/procurement/supplier-master/suppliers/{id}/rating/recalculate` | `supplier-master.rating.recalculate` | `Modules\SupplierMaster\Http\Controllers\RatingController@recalculate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/procurement/supplier-master/validate-identifier` | `supplier-master.validate-identifier` | `Modules\SupplierMaster\Http\Controllers\SupplierMasterController@validateIdentifier` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/procurement/supplier-master/certification-types`

- **Route Name**: `supplier-master.certification-types`
- **Action**: `Modules\SupplierMaster\Http\Controllers\CertificationController@catalog`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => config('supplier_master.document_types')])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/procurement/supplier-master/certifications/{id}`

- **Route Name**: `supplier-master.certifications.update`
- **Action**: `Modules\SupplierMaster\Http\Controllers\CertificationController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierMaster\Http\Requests\StoreCertificationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `document_type`: `[$required, 'string', 'max:50', 'regex:/^[a-z0-9_]+$/']`
    - `certificate_number`: `['nullable', 'string', 'max:100']`
    - `issuing_authority`: `['nullable', 'string', 'max:150']`
    - `country_code`: `['nullable', 'string', 'size:2']`
    - `issued_at`: `['nullable', 'date']`
    - `expires_at`: `['nullable', 'date', 'after_or_equal:issued_at']`
    - `is_mandatory`: `['sometimes', 'boolean']`
    - `is_blocking`: `['sometimes', 'boolean']`
    - `attachment_id`: `['nullable', 'uuid']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SupplierMaster\Http\Resources\CertificationResource`
  - `id`: `(string) $document->id`
  - `supplier_id`: `(string) $document->supplier_id`
  - `document_type`: `(string) $document->document_type`
  - `certificate_number`: `$document->certificate_number`
  - `issuing_authority`: `$document->issuing_authority`
  - `country_code`: `$document->country_code`
  - `issued_at`: `$document->issued_at?->toDateString()`
  - `expires_at`: `$document->expires_at?->toDateString()`
  - `days_left`: `$document->expires_at === null ? null : (int) now()->startOfDay()->diffInDays($document->expires_at->copy()->startOfDay(), false)`
  - `is_mandatory`: `(bool) $document->is_mandatory`
  - `is_blocking`: `(bool) $document->is_blocking`
  - `verification_status`: `$document->verification_status`
  - `verified_at`: `$document->verified_at`
  - `attachment_id`: `$document->attachment_id`
  - `notes`: `$document->notes`
  - `state`: `$state->value`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $document->supplier`
- **Service / Action Calls**: `$this->certifications->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/procurement/supplier-master/certifications/{id}`

- **Route Name**: `supplier-master.certifications.destroy`
- **Action**: `Modules\SupplierMaster\Http\Controllers\CertificationController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $document->supplier`
- **Service / Action Calls**: `$this->certifications->remove()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `POST /api/v1/procurement/supplier-master/certifications/{id}/verify`

- **Route Name**: `supplier-master.certifications.verify`
- **Action**: `Modules\SupplierMaster\Http\Controllers\CertificationController@verify`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `verification_status`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierMaster\Http\Requests\VerifyCertificationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `verification_status`: `['required', Rule::in(['verified', 'rejected', 'pending'])]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SupplierMaster\Http\Resources\CertificationResource`
  - `id`: `(string) $document->id`
  - `supplier_id`: `(string) $document->supplier_id`
  - `document_type`: `(string) $document->document_type`
  - `certificate_number`: `$document->certificate_number`
  - `issuing_authority`: `$document->issuing_authority`
  - `country_code`: `$document->country_code`
  - `issued_at`: `$document->issued_at?->toDateString()`
  - `expires_at`: `$document->expires_at?->toDateString()`
  - `days_left`: `$document->expires_at === null ? null : (int) now()->startOfDay()->diffInDays($document->expires_at->copy()->startOfDay(), false)`
  - `is_mandatory`: `(bool) $document->is_mandatory`
  - `is_blocking`: `(bool) $document->is_blocking`
  - `verification_status`: `$document->verification_status`
  - `verified_at`: `$document->verified_at`
  - `attachment_id`: `$document->attachment_id`
  - `notes`: `$document->notes`
  - `state`: `$state->value`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $document->supplier`
- **Service / Action Calls**: `$this->certifications->verify()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/procurement/supplier-master/export`

- **Route Name**: `supplier-master.export`
- **Action**: `Modules\SupplierMaster\Http\Controllers\ExportController@export`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `format` (default: `'csv'`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierMaster\Http\Requests\RegistryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `country`: `['nullable', Rule::in(['CH', 'IT'])]`
    - `qualification_status`: `['nullable', Rule::in(['draft', 'pending_review', 'qualified', 'suspended', 'blacklisted'])]`
    - `rating_tier`: `['nullable', Rule::in(['A', 'B', 'C', 'D'])]`
    - `certification`: `['nullable', Rule::in(['expiring', 'expired'])]`
    - `po_blocked`: `['nullable', 'boolean']`
    - `search`: `['nullable', 'string', 'max:100']`
    - `sort`: `['nullable', Rule::in(['company_name', 'supplier_code', 'rating_score', 'qualification_status', 'created_at'])]`
    - `direction`: `['nullable', Rule::in(['asc', 'desc'])]`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`
    - `format`: `['sometimes', Rule::in(['csv', 'xlsx', 'pdf'])]`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/procurement/supplier-master/lookups/vies`

- **Route Name**: `supplier-master.lookups.vies`
- **Action**: `Modules\SupplierMaster\Http\Controllers\LookupController@vies`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `country_code`
  - `vat_number`
  - `supplier_id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierMaster\Http\Requests\LookupViesRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `country_code`: `['required', 'string', 'size:2']`
    - `vat_number`: `['required', 'string', 'max:30']`
    - `supplier_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $result])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/procurement/supplier-master/lookups/zefix`

- **Route Name**: `supplier-master.lookups.zefix`
- **Action**: `Modules\SupplierMaster\Http\Controllers\LookupController@zefix`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `uid`
  - `name`
  - `supplier_id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierMaster\Http\Requests\LookupRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `uid`: `['nullable', 'string', 'max:30', 'required_without:name']`
    - `name`: `['nullable', 'string', 'min:3', 'max:150', 'required_without:uid']`
    - `country_code`: `['sometimes', 'string', 'size:2']`
    - `vat_number`: `['sometimes', 'string', 'max:30']`
    - `supplier_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $result])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/procurement/supplier-master/onboardings/{id}/answers`

- **Route Name**: `supplier-master.onboarding.answers`
- **Action**: `Modules\SupplierMaster\Http\Controllers\OnboardingController@saveAnswers`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierMaster\Http\Requests\SaveAnswersRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `answers`: `['required', 'array', 'min:1', 'max:200']`
    - `answers.*.question_id`: `['required', 'uuid']`
    - `answers.*.value`: `['nullable']`
    - `answers.*.evidence_attachment_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SupplierMaster\Http\Resources\OnboardingResource`
  - `id`: `(string) $onboarding->id`
  - `supplier_id`: `(string) $onboarding->supplier_id`
  - `status`: `$onboarding->status->value`
  - `questionnaire`: `['id' => (string) $onboarding->questionnaire->id, 'code' => $onboarding->questionnaire->code, 'version' => $onboarding->questionnaire->version, 'title_key' => $onboarding->questionnaire->title_key]`
  - `checklist`: `$onboarding->checklist`
  - `pillar_scores`: `$onboarding->pillar_scores`
  - `overall_score`: `$onboarding->overall_score === null ? null : (float) $onboarding->overall_score`
  - `submitted_at`: `$onboarding->submitted_at?->toIso8601String()`
  - `decided_at`: `$onboarding->decided_at?->toIso8601String()`
  - `decision_notes`: `$onboarding->decision_notes`
  - `signoff`: `$onboarding->signoff`
  - `questions`: `$onboarding->questionnaire->questions->map(static function (EsgQuestion $question) use ($answers): array {
    /** @var OnboardingAnswer|null $answer */
    $answer = $answers->get($question->id);
    return ['id' => (string) $question->id, 'code' => $question->code, 'pillar' => $question->pillar->value, 'question_type' => $question->question_type->value, 'weight' => (float) $question->weight, 'is_required' => $question->is_required, 'requires_evidence' => $question->requires_evidence, 'options' => $question->options, 'numeric_rules' => $question->numeric_rules, 'label_key' => $question->label_key, 'answer' => $answer === null ? null : ['value' => $answer->value, 'evidence_attachment_id' => $answer->evidence_attachment_id, 'score' => $answer->score === null ? null : (float) $answer->score]];
})->values()->all()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $onboarding->supplier`
- **Service / Action Calls**: `$this->onboardings->saveAnswers()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/procurement/supplier-master/onboardings/{id}/decision`

- **Route Name**: `supplier-master.onboarding.decide`
- **Action**: `Modules\SupplierMaster\Http\Controllers\OnboardingController@decide`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `decision`
  - `notes`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierMaster\Http\Requests\DecideOnboardingRequest`
  - `authorize()`: `return $this->user()?->can('supplier-master.decide') === true;`
  - **Regole**:
    - `decision`: `['required', Rule::in(['approve', 'reject'])]`
    - `notes`: `[Rule::requiredIf($this->input('decision') === 'reject'), 'nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SupplierMaster\Http\Resources\OnboardingResource`
  - `id`: `(string) $onboarding->id`
  - `supplier_id`: `(string) $onboarding->supplier_id`
  - `status`: `$onboarding->status->value`
  - `questionnaire`: `['id' => (string) $onboarding->questionnaire->id, 'code' => $onboarding->questionnaire->code, 'version' => $onboarding->questionnaire->version, 'title_key' => $onboarding->questionnaire->title_key]`
  - `checklist`: `$onboarding->checklist`
  - `pillar_scores`: `$onboarding->pillar_scores`
  - `overall_score`: `$onboarding->overall_score === null ? null : (float) $onboarding->overall_score`
  - `submitted_at`: `$onboarding->submitted_at?->toIso8601String()`
  - `decided_at`: `$onboarding->decided_at?->toIso8601String()`
  - `decision_notes`: `$onboarding->decision_notes`
  - `signoff`: `$onboarding->signoff`
  - `questions`: `$onboarding->questionnaire->questions->map(static function (EsgQuestion $question) use ($answers): array {
    /** @var OnboardingAnswer|null $answer */
    $answer = $answers->get($question->id);
    return ['id' => (string) $question->id, 'code' => $question->code, 'pillar' => $question->pillar->value, 'question_type' => $question->question_type->value, 'weight' => (float) $question->weight, 'is_required' => $question->is_required, 'requires_evidence' => $question->requires_evidence, 'options' => $question->options, 'numeric_rules' => $question->numeric_rules, 'label_key' => $question->label_key, 'answer' => $answer === null ? null : ['value' => $answer->value, 'evidence_attachment_id' => $answer->evidence_attachment_id, 'score' => $answer->score === null ? null : (float) $answer->score]];
})->values()->all()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->onboardings->decide()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/procurement/supplier-master/onboardings/{id}/submit`

- **Route Name**: `supplier-master.onboarding.submit`
- **Action**: `Modules\SupplierMaster\Http\Controllers\OnboardingController@submit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\SupplierMaster\Http\Resources\OnboardingResource`
  - `id`: `(string) $onboarding->id`
  - `supplier_id`: `(string) $onboarding->supplier_id`
  - `status`: `$onboarding->status->value`
  - `questionnaire`: `['id' => (string) $onboarding->questionnaire->id, 'code' => $onboarding->questionnaire->code, 'version' => $onboarding->questionnaire->version, 'title_key' => $onboarding->questionnaire->title_key]`
  - `checklist`: `$onboarding->checklist`
  - `pillar_scores`: `$onboarding->pillar_scores`
  - `overall_score`: `$onboarding->overall_score === null ? null : (float) $onboarding->overall_score`
  - `submitted_at`: `$onboarding->submitted_at?->toIso8601String()`
  - `decided_at`: `$onboarding->decided_at?->toIso8601String()`
  - `decision_notes`: `$onboarding->decision_notes`
  - `signoff`: `$onboarding->signoff`
  - `questions`: `$onboarding->questionnaire->questions->map(static function (EsgQuestion $question) use ($answers): array {
    /** @var OnboardingAnswer|null $answer */
    $answer = $answers->get($question->id);
    return ['id' => (string) $question->id, 'code' => $question->code, 'pillar' => $question->pillar->value, 'question_type' => $question->question_type->value, 'weight' => (float) $question->weight, 'is_required' => $question->is_required, 'requires_evidence' => $question->requires_evidence, 'options' => $question->options, 'numeric_rules' => $question->numeric_rules, 'label_key' => $question->label_key, 'answer' => $answer === null ? null : ['value' => $answer->value, 'evidence_attachment_id' => $answer->evidence_attachment_id, 'score' => $answer->score === null ? null : (float) $answer->score]];
})->values()->all()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $onboarding->supplier`
- **Service / Action Calls**: `$this->onboardings->submit()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/procurement/supplier-master/overrides/{id}/revoke`

- **Route Name**: `supplier-master.overrides.revoke`
- **Action**: `Modules\SupplierMaster\Http\Controllers\RatingController@revokeOverride`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\SupplierMaster\Http\Resources\OverrideResource`
  - `id`: `(string) $override->id`
  - `supplier_id`: `(string) $override->supplier_id`
  - `actions`: `$override->actions`
  - `reason`: `$override->reason`
  - `valid_until`: `$override->valid_until?->toDateString()`
  - `granted_by`: `$override->granted_by`
  - `granted_at`: `$override->created_at?->toIso8601String()`
  - `revoked_at`: `$override->revoked_at?->toIso8601String()`
  - `active`: `$override->revoked_at === null && ($override->valid_until === null || $override->valid_until->toDateString() >= now()->toDateString())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->overrides->revoke()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/procurement/supplier-master/ratings/recalculate`

- **Route Name**: `supplier-master.ratings.recalculate-all`
- **Action**: `Modules\SupplierMaster\Http\Controllers\RatingController@recalculateAll`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => ['rated' => $this->ratings->recalculateAll('batch')]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->ratings->recalculateAll()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/procurement/supplier-master/settings`

- **Route Name**: `supplier-master.settings.show`
- **Action**: `Modules\SupplierMaster\Http\Controllers\SettingsController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\SupplierMaster\Http\Resources\RatingSettingsResource`
  - `weight_otif`: `$settings->weight_otif`
  - `weight_quality`: `$settings->weight_quality`
  - `weight_price`: `$settings->weight_price`
  - `weight_compliance`: `$settings->weight_compliance`
  - `minimum_score`: `(float) $settings->minimum_score`
  - `tier_a_threshold`: `$settings->tier_a_threshold`
  - `tier_b_threshold`: `$settings->tier_b_threshold`
  - `tier_c_threshold`: `$settings->tier_c_threshold`
  - `block_mode_create`: `$settings->block_mode_create`
  - `block_mode_approve`: `$settings->block_mode_approve`
  - `block_mode_issue`: `$settings->block_mode_issue`
  - `block_mode_payment`: `$settings->block_mode_payment`
  - `block_on_certifications`: `$settings->block_on_certifications`
  - `block_on_rating`: `$settings->block_on_rating`
  - `block_on_status`: `$settings->block_on_status`
  - `alert_days`: `$settings->alertDays()`
  - `otif_tolerance_days`: `$settings->otif_tolerance_days`
  - `otif_tolerance_percent`: `(float) $settings->otif_tolerance_percent`
  - `evaluation_months`: `$settings->evaluation_months`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->settings->current()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/procurement/supplier-master/settings`

- **Route Name**: `supplier-master.settings.update`
- **Action**: `Modules\SupplierMaster\Http\Controllers\SettingsController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierMaster\Http\Requests\UpdateRatingSettingsRequest`
  - `authorize()`: `return $this->user()?->can('supplier-master.configure') === true;`
  - **Regole**:
    - `weight_otif`: `['required', 'integer', 'min:0', 'max:100']`
    - `weight_quality`: `['required', 'integer', 'min:0', 'max:100']`
    - `weight_price`: `['required', 'integer', 'min:0', 'max:100']`
    - `weight_compliance`: `['required', 'integer', 'min:0', 'max:100']`
    - `minimum_score`: `['required', 'numeric', 'min:0', 'max:100']`
    - `tier_a_threshold`: `['required', 'integer', 'min:1', 'max:100']`
    - `tier_b_threshold`: `['required', 'integer', 'min:1', 'max:100']`
    - `tier_c_threshold`: `['required', 'integer', 'min:1', 'max:100']`
    - `block_mode_create`: `['required', $mode]`
    - `block_mode_approve`: `['required', $mode]`
    - `block_mode_issue`: `['required', $mode]`
    - `block_mode_payment`: `['sometimes', $mode]`
    - `block_on_certifications`: `['required', 'boolean']`
    - `block_on_rating`: `['required', 'boolean']`
    - `block_on_status`: `['required', 'boolean']`
    - `alert_days`: `['required', 'array', 'min:1', 'max:10']`
    - `alert_days.*`: `['integer', 'min:0', 'max:365']`
    - `otif_tolerance_days`: `['required', 'integer', 'min:0', 'max:60']`
    - `otif_tolerance_percent`: `['required', 'numeric', 'min:0', 'max:50']`
    - `evaluation_months`: `['required', 'integer', 'min:1', 'max:60']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\SupplierMaster\Http\Resources\RatingSettingsResource`
  - `weight_otif`: `$settings->weight_otif`
  - `weight_quality`: `$settings->weight_quality`
  - `weight_price`: `$settings->weight_price`
  - `weight_compliance`: `$settings->weight_compliance`
  - `minimum_score`: `(float) $settings->minimum_score`
  - `tier_a_threshold`: `$settings->tier_a_threshold`
  - `tier_b_threshold`: `$settings->tier_b_threshold`
  - `tier_c_threshold`: `$settings->tier_c_threshold`
  - `block_mode_create`: `$settings->block_mode_create`
  - `block_mode_approve`: `$settings->block_mode_approve`
  - `block_mode_issue`: `$settings->block_mode_issue`
  - `block_mode_payment`: `$settings->block_mode_payment`
  - `block_on_certifications`: `$settings->block_on_certifications`
  - `block_on_rating`: `$settings->block_on_rating`
  - `block_on_status`: `$settings->block_on_status`
  - `alert_days`: `$settings->alertDays()`
  - `otif_tolerance_days`: `$settings->otif_tolerance_days`
  - `otif_tolerance_percent`: `(float) $settings->otif_tolerance_percent`
  - `evaluation_months`: `$settings->evaluation_months`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->settings->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/procurement/supplier-master/suppliers`

- **Route Name**: `supplier-master.suppliers.index`
- **Action**: `Modules\SupplierMaster\Http\Controllers\SupplierMasterController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `sort` (default: `'company_name'`)
  - `direction` (default: `'asc'`)
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierMaster\Http\Requests\RegistryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `country`: `['nullable', Rule::in(['CH', 'IT'])]`
    - `qualification_status`: `['nullable', Rule::in(['draft', 'pending_review', 'qualified', 'suspended', 'blacklisted'])]`
    - `rating_tier`: `['nullable', Rule::in(['A', 'B', 'C', 'D'])]`
    - `certification`: `['nullable', Rule::in(['expiring', 'expired'])]`
    - `po_blocked`: `['nullable', 'boolean']`
    - `search`: `['nullable', 'string', 'max:100']`
    - `sort`: `['nullable', Rule::in(['company_name', 'supplier_code', 'rating_score', 'qualification_status', 'created_at'])]`
    - `direction`: `['nullable', Rule::in(['asc', 'desc'])]`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`
    - `format`: `['sometimes', Rule::in(['csv', 'xlsx', 'pdf'])]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $page->items(), 'meta' => ['current_page' => $page->currentPage(), 'per_page' => $page->perPage(), 'total' => $page->total(), 'last_page' => $page->lastPage()]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->registry->paginate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/procurement/supplier-master/suppliers/{id}/certifications`

- **Route Name**: `supplier-master.certifications.index`
- **Action**: `Modules\SupplierMaster\Http\Controllers\CertificationController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\SupplierMaster\Http\Resources\CertificationResource`
  - `id`: `(string) $document->id`
  - `supplier_id`: `(string) $document->supplier_id`
  - `document_type`: `(string) $document->document_type`
  - `certificate_number`: `$document->certificate_number`
  - `issuing_authority`: `$document->issuing_authority`
  - `country_code`: `$document->country_code`
  - `issued_at`: `$document->issued_at?->toDateString()`
  - `expires_at`: `$document->expires_at?->toDateString()`
  - `days_left`: `$document->expires_at === null ? null : (int) now()->startOfDay()->diffInDays($document->expires_at->copy()->startOfDay(), false)`
  - `is_mandatory`: `(bool) $document->is_mandatory`
  - `is_blocking`: `(bool) $document->is_blocking`
  - `verification_status`: `$document->verification_status`
  - `verified_at`: `$document->verified_at`
  - `attachment_id`: `$document->attachment_id`
  - `notes`: `$document->notes`
  - `state`: `$state->value`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->certifications->matrix()`, `$this->certifications->blockingIssues()`, `$this->certifications->countryOf()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/procurement/supplier-master/suppliers/{id}/certifications`

- **Route Name**: `supplier-master.certifications.store`
- **Action**: `Modules\SupplierMaster\Http\Controllers\CertificationController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierMaster\Http\Requests\StoreCertificationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `document_type`: `[$required, 'string', 'max:50', 'regex:/^[a-z0-9_]+$/']`
    - `certificate_number`: `['nullable', 'string', 'max:100']`
    - `issuing_authority`: `['nullable', 'string', 'max:150']`
    - `country_code`: `['nullable', 'string', 'size:2']`
    - `issued_at`: `['nullable', 'date']`
    - `expires_at`: `['nullable', 'date', 'after_or_equal:issued_at']`
    - `is_mandatory`: `['sometimes', 'boolean']`
    - `is_blocking`: `['sometimes', 'boolean']`
    - `attachment_id`: `['nullable', 'uuid']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\SupplierMaster\Http\Resources\CertificationResource`
  - `id`: `(string) $document->id`
  - `supplier_id`: `(string) $document->supplier_id`
  - `document_type`: `(string) $document->document_type`
  - `certificate_number`: `$document->certificate_number`
  - `issuing_authority`: `$document->issuing_authority`
  - `country_code`: `$document->country_code`
  - `issued_at`: `$document->issued_at?->toDateString()`
  - `expires_at`: `$document->expires_at?->toDateString()`
  - `days_left`: `$document->expires_at === null ? null : (int) now()->startOfDay()->diffInDays($document->expires_at->copy()->startOfDay(), false)`
  - `is_mandatory`: `(bool) $document->is_mandatory`
  - `is_blocking`: `(bool) $document->is_blocking`
  - `verification_status`: `$document->verification_status`
  - `verified_at`: `$document->verified_at`
  - `attachment_id`: `$document->attachment_id`
  - `notes`: `$document->notes`
  - `state`: `$state->value`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $supplier`
- **Service / Action Calls**: `$this->certifications->add()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/procurement/supplier-master/suppliers/{id}/onboarding`

- **Route Name**: `supplier-master.onboarding.show`
- **Action**: `Modules\SupplierMaster\Http\Controllers\OnboardingController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\SupplierMaster\Http\Resources\OnboardingResource`
  - `id`: `(string) $onboarding->id`
  - `supplier_id`: `(string) $onboarding->supplier_id`
  - `status`: `$onboarding->status->value`
  - `questionnaire`: `['id' => (string) $onboarding->questionnaire->id, 'code' => $onboarding->questionnaire->code, 'version' => $onboarding->questionnaire->version, 'title_key' => $onboarding->questionnaire->title_key]`
  - `checklist`: `$onboarding->checklist`
  - `pillar_scores`: `$onboarding->pillar_scores`
  - `overall_score`: `$onboarding->overall_score === null ? null : (float) $onboarding->overall_score`
  - `submitted_at`: `$onboarding->submitted_at?->toIso8601String()`
  - `decided_at`: `$onboarding->decided_at?->toIso8601String()`
  - `decision_notes`: `$onboarding->decision_notes`
  - `signoff`: `$onboarding->signoff`
  - `questions`: `$onboarding->questionnaire->questions->map(static function (EsgQuestion $question) use ($answers): array {
    /** @var OnboardingAnswer|null $answer */
    $answer = $answers->get($question->id);
    return ['id' => (string) $question->id, 'code' => $question->code, 'pillar' => $question->pillar->value, 'question_type' => $question->question_type->value, 'weight' => (float) $question->weight, 'is_required' => $question->is_required, 'requires_evidence' => $question->requires_evidence, 'options' => $question->options, 'numeric_rules' => $question->numeric_rules, 'label_key' => $question->label_key, 'answer' => $answer === null ? null : ['value' => $answer->value, 'evidence_attachment_id' => $answer->evidence_attachment_id, 'score' => $answer->score === null ? null : (float) $answer->score]];
})->values()->all()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->onboardings->current()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/procurement/supplier-master/suppliers/{id}/onboarding`

- **Route Name**: `supplier-master.onboarding.start`
- **Action**: `Modules\SupplierMaster\Http\Controllers\OnboardingController@start`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 201, 401, 403, 404)
- **JsonResource**: `Modules\SupplierMaster\Http\Resources\OnboardingResource`
  - `id`: `(string) $onboarding->id`
  - `supplier_id`: `(string) $onboarding->supplier_id`
  - `status`: `$onboarding->status->value`
  - `questionnaire`: `['id' => (string) $onboarding->questionnaire->id, 'code' => $onboarding->questionnaire->code, 'version' => $onboarding->questionnaire->version, 'title_key' => $onboarding->questionnaire->title_key]`
  - `checklist`: `$onboarding->checklist`
  - `pillar_scores`: `$onboarding->pillar_scores`
  - `overall_score`: `$onboarding->overall_score === null ? null : (float) $onboarding->overall_score`
  - `submitted_at`: `$onboarding->submitted_at?->toIso8601String()`
  - `decided_at`: `$onboarding->decided_at?->toIso8601String()`
  - `decision_notes`: `$onboarding->decision_notes`
  - `signoff`: `$onboarding->signoff`
  - `questions`: `$onboarding->questionnaire->questions->map(static function (EsgQuestion $question) use ($answers): array {
    /** @var OnboardingAnswer|null $answer */
    $answer = $answers->get($question->id);
    return ['id' => (string) $question->id, 'code' => $question->code, 'pillar' => $question->pillar->value, 'question_type' => $question->question_type->value, 'weight' => (float) $question->weight, 'is_required' => $question->is_required, 'requires_evidence' => $question->requires_evidence, 'options' => $question->options, 'numeric_rules' => $question->numeric_rules, 'label_key' => $question->label_key, 'answer' => $answer === null ? null : ['value' => $answer->value, 'evidence_attachment_id' => $answer->evidence_attachment_id, 'score' => $answer->score === null ? null : (float) $answer->score]];
})->values()->all()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $supplier`
- **Service / Action Calls**: `$this->onboardings->start()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/procurement/supplier-master/suppliers/{id}/overrides`

- **Route Name**: `supplier-master.overrides.index`
- **Action**: `Modules\SupplierMaster\Http\Controllers\RatingController@overrides`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\SupplierMaster\Http\Resources\OverrideResource`
  - `id`: `(string) $override->id`
  - `supplier_id`: `(string) $override->supplier_id`
  - `actions`: `$override->actions`
  - `reason`: `$override->reason`
  - `valid_until`: `$override->valid_until?->toDateString()`
  - `granted_by`: `$override->granted_by`
  - `granted_at`: `$override->created_at?->toIso8601String()`
  - `revoked_at`: `$override->revoked_at?->toIso8601String()`
  - `active`: `$override->revoked_at === null && ($override->valid_until === null || $override->valid_until->toDateString() >= now()->toDateString())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->overrides->forSupplier()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/procurement/supplier-master/suppliers/{id}/overrides`

- **Route Name**: `supplier-master.overrides.store`
- **Action**: `Modules\SupplierMaster\Http\Controllers\RatingController@grantOverride`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierMaster\Http\Requests\GrantOverrideRequest`
  - `authorize()`: `return $this->user()?->can('supplier-master.override') === true;`
  - **Regole**:
    - `actions`: `['required', 'array', 'min:1']`
    - `actions.*`: `[Rule::in(['create', 'approve', 'issue', 'payment'])]`
    - `reason`: `['required', 'string', 'min:' . OverrideService::MinReasonLength, 'max:2000']`
    - `valid_until`: `['nullable', 'date', 'after_or_equal:today']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\SupplierMaster\Http\Resources\OverrideResource`
  - `id`: `(string) $override->id`
  - `supplier_id`: `(string) $override->supplier_id`
  - `actions`: `$override->actions`
  - `reason`: `$override->reason`
  - `valid_until`: `$override->valid_until?->toDateString()`
  - `granted_by`: `$override->granted_by`
  - `granted_at`: `$override->created_at?->toIso8601String()`
  - `revoked_at`: `$override->revoked_at?->toIso8601String()`
  - `active`: `$override->revoked_at === null && ($override->valid_until === null || $override->valid_until->toDateString() >= now()->toDateString())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->overrides->grant()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/procurement/supplier-master/suppliers/{id}/po-eligibility`

- **Route Name**: `supplier-master.eligibility`
- **Action**: `Modules\SupplierMaster\Http\Controllers\RatingController@eligibility`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => ['create' => $this->eligibility->evaluate($supplier, 'create'), 'approve' => $this->eligibility->evaluate($supplier, 'approve'), 'issue' => $this->eligibility->evaluate($supplier, 'issue'), 'payment' => $this->eligibility->evaluate($supplier, 'payment')]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->eligibility->evaluate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/procurement/supplier-master/suppliers/{id}/profile`

- **Route Name**: `supplier-master.suppliers.profile`
- **Action**: `Modules\SupplierMaster\Http\Controllers\SupplierMasterController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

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

### `PUT /api/v1/procurement/supplier-master/suppliers/{id}/profile`

- **Route Name**: `supplier-master.suppliers.profile.update`
- **Action**: `Modules\SupplierMaster\Http\Controllers\SupplierMasterController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierMaster\Http\Requests\UpdateSupplierProfileRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `country_code`: `['required', Rule::in(['CH', 'IT'])]`
    - `legal_name`: `['required', 'string', 'max:255']`
    - `trade_name`: `['nullable', 'string', 'max:255']`
    - `supplier_type`: `['required', Rule::in((array) config('supplier_master.supplier_types'))]`
    - `qualification_status`: `['sometimes', Rule::in(array_keys(SupplierProfileService::StatusMap))]`
    - `qualification_review_date`: `['nullable', 'date']`
    - `qualification_notes`: `['nullable', 'string', 'max:2000']`
    - `currency`: `['sometimes', 'string', 'size:3']`
    - `payment_terms_code`: `['sometimes', 'nullable', 'string', 'max:50']`
    - `incoterms`: `['sometimes', 'nullable', 'string', 'max:10']`
    - `default_payment_method`: `['nullable', 'string', 'max:40']`
    - `minimum_order_value`: `['nullable', 'numeric', 'min:0']`
    - `lead_time_days`: `['nullable', 'integer', 'min:0', 'max:3650']`
    - `framework_contract_id`: `['nullable', 'uuid']`
    - `price_list_id`: `['nullable', 'uuid']`
    - `uid_number`: `[Rule::requiredIf($isCh), 'nullable', 'string', 'max:30', $this->rule(static fn(string $value): bool => SwissUid::isValid($value), 'supplier_master.validation.uid_invalid')]`
    - `ch_vat_liable`: `['sometimes', 'boolean']`
    - `ch_vat_rate`: `['nullable', 'numeric', Rule::in((array) config('supplier_master.switzerland.vat_rates'))]`
    - `avs_status`: `['nullable', Rule::in((array) config('supplier_master.switzerland.avs_statuses'))]`
    - `suva_number`: `['nullable', 'string', 'max:40']`
    - `suva_status`: `['nullable', Rule::in((array) config('supplier_master.switzerland.suva_statuses'))]`
    - `legal_form`: `['nullable', 'string', 'max:40']`
    - `legal_seat`: `['nullable', 'string', 'max:150']`
    - `iban`: `['nullable', 'string', 'max:40', $this->rule(static fn(string $value): bool => Iban::isValid($value), 'supplier_master.validation.iban_invalid')]`
    - `qr_reference_type`: `['nullable', Rule::in(['QRR', 'SCOR', 'NON'])]`
    - `bic`: `['nullable', 'string', 'regex:/^[A-Za-z]{6}[A-Za-z0-9]{2}([A-Za-z0-9]{3})?$/']`
    - `clearing_number`: `['nullable', 'string', 'max:10']`
    - `partita_iva`: `[Rule::requiredIf($isIt && !filled($this->input('codice_fiscale'))), 'nullable', 'string', 'max:20', $this->rule(static fn(string $value): bool => PartitaIva::isValid($value), 'supplier_master.validation.partita_iva_invalid')]`
    - `codice_fiscale`: `['nullable', 'string', 'max:20', $this->rule(static fn(string $value): bool => CodiceFiscale::isValid($value), 'supplier_master.validation.codice_fiscale_invalid')]`
    - `sdi_code`: `['nullable', 'string', 'regex:/^[A-Za-z0-9]{7}$/']`
    - `pec_email`: `['nullable', 'email:rfc', 'max:255']`
    - `regime_fiscale`: `['nullable', Rule::in((array) config('supplier_master.italy.regimi_fiscali'))]`
    - `split_payment`: `['sometimes', 'boolean']`
    - `withholding_enabled`: `['sometimes', 'boolean']`
    - `withholding_rate`: `['nullable', 'numeric', 'min:0', 'max:100', Rule::requiredIf($this->boolean('withholding_enabled'))]`
    - `withholding_taxable_base_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `withholding_reason_code`: `['nullable', Rule::in((array) config('supplier_master.italy.withholding_reason_codes')), Rule::requiredIf($this->boolean('withholding_enabled'))]`
    - `pension_fund_enabled`: `['sometimes', 'boolean']`
    - `pension_fund_type`: `['nullable', Rule::in((array) config('supplier_master.italy.pension_fund_types')), Rule::requiredIf($this->boolean('pension_fund_enabled'))]`
    - `pension_fund_rate`: `['nullable', 'numeric', 'min:0', 'max:100', Rule::requiredIf($this->boolean('pension_fund_enabled'))]`
    - `virtual_stamp_duty`: `['sometimes', 'boolean']`
    - `addresses`: `['sometimes', 'array', 'max:20']`
    - `addresses.*.address_type`: `['required', Rule::in((array) config('supplier_master.address_types'))]`
    - `addresses.*.street`: `['required', 'string', 'max:255']`
    - `addresses.*.postal_code`: `['required', 'string', 'max:20']`
    - `addresses.*.city`: `['required', 'string', 'max:120']`
    - `addresses.*.province`: `['nullable', 'string', 'max:60']`
    - `addresses.*.country_code`: `['required', 'string', 'size:2']`
    - `addresses.*.is_primary`: `['sometimes', 'boolean']`
    - `contacts`: `['sometimes', 'array', 'max:50']`
    - `contacts.*.contact_type`: `['required', Rule::in((array) config('supplier_master.contact_types'))]`
    - `contacts.*.name`: `['required', 'string', 'max:255']`
    - `contacts.*.email`: `['nullable', 'email:rfc', 'max:255']`
    - `contacts.*.phone`: `['nullable', 'string', 'max:50']`
    - `contacts.*.job_title`: `['nullable', 'string', 'max:100']`
    - `contacts.*.is_primary`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $supplier`
- **Service / Action Calls**: `$this->profiles->save()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/procurement/supplier-master/suppliers/{id}/rating`

- **Route Name**: `supplier-master.rating.show`
- **Action**: `Modules\SupplierMaster\Http\Controllers\RatingController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\SupplierMaster\Http\Resources\RatingSnapshotResource`
  - `id`: `(string) $snapshot->id`
  - `calculated_at`: `$snapshot->calculated_at->toIso8601String()`
  - `trigger`: `$snapshot->trigger`
  - `score`: `(float) $snapshot->score`
  - `tier`: `$snapshot->tier`
  - `components`: `['otif' => $snapshot->otif_score === null ? null : (float) $snapshot->otif_score, 'quality' => $snapshot->quality_score === null ? null : (float) $snapshot->quality_score, 'price' => $snapshot->price_score === null ? null : (float) $snapshot->price_score, 'compliance' => $snapshot->compliance_score === null ? null : (float) $snapshot->compliance_score]`
  - `weights`: `$snapshot->weights`
  - `sample`: `$snapshot->sample`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->ratings->latest()`, `$this->ratings->recalculate()`, `$this->eligibility->evaluate()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($latest === null)`
  - Branch: `if ($latest === null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/procurement/supplier-master/suppliers/{id}/rating/history`

- **Route Name**: `supplier-master.rating.history`
- **Action**: `Modules\SupplierMaster\Http\Controllers\RatingController@history`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\SupplierMaster\Http\Resources\RatingSnapshotResource`
  - `id`: `(string) $snapshot->id`
  - `calculated_at`: `$snapshot->calculated_at->toIso8601String()`
  - `trigger`: `$snapshot->trigger`
  - `score`: `(float) $snapshot->score`
  - `tier`: `$snapshot->tier`
  - `components`: `['otif' => $snapshot->otif_score === null ? null : (float) $snapshot->otif_score, 'quality' => $snapshot->quality_score === null ? null : (float) $snapshot->quality_score, 'price' => $snapshot->price_score === null ? null : (float) $snapshot->price_score, 'compliance' => $snapshot->compliance_score === null ? null : (float) $snapshot->compliance_score]`
  - `weights`: `$snapshot->weights`
  - `sample`: `$snapshot->sample`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->ratings->history()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/procurement/supplier-master/suppliers/{id}/rating/recalculate`

- **Route Name**: `supplier-master.rating.recalculate`
- **Action**: `Modules\SupplierMaster\Http\Controllers\RatingController@recalculate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => ['score' => $result['score'], 'tier' => $result['tier'], 'components' => $result['components'], 'weights' => $result['weights'], 'sample' => $result['sample']]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $supplier`
- **Service / Action Calls**: `$this->ratings->recalculate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/procurement/supplier-master/validate-identifier`

- **Route Name**: `supplier-master.validate-identifier`
- **Action**: `Modules\SupplierMaster\Http\Controllers\SupplierMasterController@validateIdentifier`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `value`
  - `type`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SupplierMaster\Http\Requests\ValidateIdentifierRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `type`: `['required', Rule::in(['uid', 'iban', 'partita_iva', 'codice_fiscale', 'sdi_code'])]`
    - `value`: `['required', 'string', 'max:60']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $result + ['type' => $request->input('type'), 'message_key' => $result['valid'] ? null : 'supplier_master.validation.' . $request->input('type') . '_invalid']])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `match ($request->input('type')) => 'uid'`
  - Branch: `match ($request->input('type')) => 'iban'`
  - Branch: `match ($request->input('type')) => 'partita_iva'`
  - Branch: `match ($request->input('type')) => 'codice_fiscale'`
  - Branch: `match ($request->input('type')) => default`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

