# Modulo: NUTRITION PRACTICE

Totale endpoint: **49**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `POST` | `/api/v1/nutrition/billing/documents/{id}/transmission` | `nutrition.billing.transmission` | `Modules\NutritionPractice\Http\Controllers\BillingController@transmission` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition` |
| `GET|HEAD` | `/api/v1/nutrition/billing/documents/{id}/xml` | `nutrition.billing.xml` | `Modules\NutritionPractice\Http\Controllers\BillingController@xml` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition` |
| `GET|HEAD` | `/api/v1/nutrition/billing/profile` | `nutrition.billing.profile` | `Modules\NutritionPractice\Http\Controllers\BillingController@profile` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition` |
| `PUT` | `/api/v1/nutrition/billing/profile` | `nutrition.billing.profile.update` | `Modules\NutritionPractice\Http\Controllers\BillingController@updateProfile` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition` |
| `GET|HEAD` | `/api/v1/nutrition/dashboard` | `nutrition.dashboard` | `Modules\NutritionPractice\Http\Controllers\DictionaryController@dashboard` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition` |
| `GET|HEAD` | `/api/v1/nutrition/diary/{id}/photos/{index}` | `nutrition.diary.photo` | `Modules\NutritionPractice\Http\Controllers\DiaryController@photo` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition` |
| `POST` | `/api/v1/nutrition/diary/{id}/review` | `nutrition.diary.review` | `Modules\NutritionPractice\Http\Controllers\DiaryController@review` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition` |
| `GET|HEAD` | `/api/v1/nutrition/dictionary` | `nutrition.dictionary.alias` | `Modules\NutritionPractice\Http\Controllers\DictionaryController@dictionary` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition` |
| `GET|HEAD` | `/api/v1/nutrition/foods` | `nutrition.foods.index` | `Modules\NutritionPractice\Http\Controllers\MealPlanController@foods` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition` |
| `GET|HEAD` | `/api/v1/nutrition/meal-plans/{id}` | `nutrition.meal-plans.show` | `Modules\NutritionPractice\Http\Controllers\MealPlanController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition` |
| `PUT` | `/api/v1/nutrition/meal-plans/{id}` | `nutrition.meal-plans.update` | `Modules\NutritionPractice\Http\Controllers\MealPlanController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition` |
| `POST` | `/api/v1/nutrition/meal-plans/{id}/archive` | `nutrition.meal-plans.archive` | `Modules\NutritionPractice\Http\Controllers\MealPlanController@archive` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition` |
| `POST` | `/api/v1/nutrition/meal-plans/{id}/publish` | `nutrition.meal-plans.publish` | `Modules\NutritionPractice\Http\Controllers\MealPlanController@publish` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition` |
| `GET|HEAD` | `/api/v1/nutrition/meal-plans/{id}/shopping-list` | `nutrition.shopping-list.show` | `Modules\NutritionPractice\Http\Controllers\MealPlanController@shoppingList` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition` |
| `POST` | `/api/v1/nutrition/meal-plans/{id}/shopping-list` | `nutrition.shopping-list.regenerate` | `Modules\NutritionPractice\Http\Controllers\MealPlanController@regenerateShoppingList` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition` |
| `GET|HEAD` | `/api/v1/nutrition/meal-plans/{id}/totals` | `nutrition.meal-plans.totals` | `Modules\NutritionPractice\Http\Controllers\MealPlanController@totals` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition` |
| `GET|HEAD` | `/api/v1/nutrition/measurements/{id}` | `nutrition.measurements.show` | `Modules\NutritionPractice\Http\Controllers\MeasurementController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition` |
| `DELETE` | `/api/v1/nutrition/measurements/{id}` | `nutrition.measurements.destroy` | `Modules\NutritionPractice\Http\Controllers\MeasurementController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition` |
| `PUT` | `/api/v1/nutrition/packages/{id}` | `nutrition.packages.update` | `Modules\NutritionPractice\Http\Controllers\PackageController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition` |
| `POST` | `/api/v1/nutrition/packages/{id}/cancel` | `nutrition.packages.cancel` | `Modules\NutritionPractice\Http\Controllers\PackageController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition` |
| `POST` | `/api/v1/nutrition/packages/{id}/remind` | `nutrition.packages.remind` | `Modules\NutritionPractice\Http\Controllers\PackageController@remind` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition` |
| `POST` | `/api/v1/nutrition/packages/{id}/schedule-next` | `nutrition.packages.schedule-next` | `Modules\NutritionPractice\Http\Controllers\PackageController@scheduleNext` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition` |
| `GET|HEAD` | `/api/v1/nutrition/patient-app/diary/{id}/photos/{index}` | `nutrition.patient-app.photo` | `Modules\NutritionPractice\Http\Controllers\PatientAppController@photo` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition_patient` |
| `PUT` | `/api/v1/nutrition/patient-app/meal-plans/{id}/shopping-list/check` | `nutrition.patient-app.shopping-list.check` | `Modules\NutritionPractice\Http\Controllers\PatientAppController@checkShoppingItem` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition_patient` |
| `GET|HEAD` | `/api/v1/nutrition/patient-app/records/{id}/diary` | `nutrition.patient-app.diary` | `Modules\NutritionPractice\Http\Controllers\PatientAppController@diary` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition_patient` |
| `POST` | `/api/v1/nutrition/patient-app/records/{id}/diary` | `nutrition.patient-app.log-meal` | `Modules\NutritionPractice\Http\Controllers\PatientAppController@logMeal` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition_patient` |
| `GET|HEAD` | `/api/v1/nutrition/patient-app/records/{id}/meal-plan` | `nutrition.patient-app.meal-plan` | `Modules\NutritionPractice\Http\Controllers\PatientAppController@mealPlan` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition_patient` |
| `GET|HEAD` | `/api/v1/nutrition/records` | `nutrition.records.index` | `Modules\NutritionPractice\Http\Controllers\RecordController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition` |
| `POST` | `/api/v1/nutrition/records` | `nutrition.records.store` | `Modules\NutritionPractice\Http\Controllers\RecordController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition` |
| `GET|HEAD` | `/api/v1/nutrition/records/{id}` | `nutrition.records.show` | `Modules\NutritionPractice\Http\Controllers\RecordController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition` |
| `PUT` | `/api/v1/nutrition/records/{id}` | `nutrition.records.update` | `Modules\NutritionPractice\Http\Controllers\RecordController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition` |
| `POST` | `/api/v1/nutrition/records/{id}/archive` | `nutrition.records.archive` | `Modules\NutritionPractice\Http\Controllers\RecordController@archive` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition` |
| `GET|HEAD` | `/api/v1/nutrition/records/{id}/billing/documents` | `nutrition.billing.documents` | `Modules\NutritionPractice\Http\Controllers\BillingController@documents` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition` |
| `POST` | `/api/v1/nutrition/records/{id}/billing/invoice` | `nutrition.billing.invoice` | `Modules\NutritionPractice\Http\Controllers\BillingController@invoice` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition` |
| `POST` | `/api/v1/nutrition/records/{id}/billing/preview` | `nutrition.billing.preview` | `Modules\NutritionPractice\Http\Controllers\BillingController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition` |
| `GET|HEAD` | `/api/v1/nutrition/records/{id}/diary` | `nutrition.diary.index` | `Modules\NutritionPractice\Http\Controllers\DiaryController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition` |
| `GET|HEAD` | `/api/v1/nutrition/records/{id}/diary/summary` | `nutrition.diary.summary` | `Modules\NutritionPractice\Http\Controllers\DiaryController@summary` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition` |
| `GET|HEAD` | `/api/v1/nutrition/records/{id}/meal-plans` | `nutrition.meal-plans.index` | `Modules\NutritionPractice\Http\Controllers\MealPlanController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition` |
| `POST` | `/api/v1/nutrition/records/{id}/meal-plans` | `nutrition.meal-plans.store` | `Modules\NutritionPractice\Http\Controllers\MealPlanController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition` |
| `GET|HEAD` | `/api/v1/nutrition/records/{id}/measurements` | `nutrition.measurements.index` | `Modules\NutritionPractice\Http\Controllers\MeasurementController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition` |
| `POST` | `/api/v1/nutrition/records/{id}/measurements` | `nutrition.measurements.store` | `Modules\NutritionPractice\Http\Controllers\MeasurementController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition` |
| `GET|HEAD` | `/api/v1/nutrition/records/{id}/measurements/compare` | `nutrition.measurements.compare` | `Modules\NutritionPractice\Http\Controllers\MeasurementController@compare` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition` |
| `POST` | `/api/v1/nutrition/records/{id}/measurements/preview` | `nutrition.measurements.preview` | `Modules\NutritionPractice\Http\Controllers\MeasurementController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition` |
| `GET|HEAD` | `/api/v1/nutrition/records/{id}/measurements/trend` | `nutrition.measurements.trend` | `Modules\NutritionPractice\Http\Controllers\MeasurementController@trend` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition` |
| `GET|HEAD` | `/api/v1/nutrition/records/{id}/packages` | `nutrition.packages.index` | `Modules\NutritionPractice\Http\Controllers\PackageController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition` |
| `POST` | `/api/v1/nutrition/records/{id}/packages` | `nutrition.packages.store` | `Modules\NutritionPractice\Http\Controllers\PackageController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition` |
| `GET|HEAD` | `/api/v1/nutrition/records/{id}/report` | `nutrition.records.report` | `Modules\NutritionPractice\Http\Controllers\MeasurementController@report` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition` |
| `POST` | `/api/v1/nutrition/substitutions/preview` | `nutrition.substitutions.preview` | `Modules\NutritionPractice\Http\Controllers\MealPlanController@substitutionPreview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition` |
| `GET|HEAD` | `/api/v1/verticals/nutrition/dictionary` | `nutrition.dictionary` | `Modules\NutritionPractice\Http\Controllers\DictionaryController@dictionary` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `POST /api/v1/nutrition/billing/documents/{id}/transmission`

- **Route Name**: `nutrition.billing.transmission`
- **Action**: `Modules\NutritionPractice\Http\Controllers\BillingController@transmission`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\NutritionPractice\Http\Requests\TransmissionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `accepted`: `['required', 'boolean']`
    - `transmission_protocol`: `['required_if:accepted,true', 'nullable', 'string', 'max:60']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\NutritionPractice\Http\Resources\BillingDocumentResource`
  - `id`: `$this->id`
  - `nutrition_record_id`: `$this->nutrition_record_id`
  - `care_package_id`: `$this->care_package_id`
  - `kind`: `$this->kind->value`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `service_kind`: `$this->service_kind?->value`
  - `currency`: `$this->currency`
  - `net_amount`: `(float) $this->net_amount`
  - `social_security_amount`: `(float) $this->social_security_amount`
  - `vat_amount`: `(float) $this->vat_amount`
  - `stamp_duty_amount`: `(float) $this->stamp_duty_amount`
  - `total_amount`: `(float) $this->total_amount`
  - `breakdown`: `$this->breakdown`
  - `invoice_id`: `$this->invoice_id`
  - `health_expense_id`: `$this->health_expense_id`
  - `transmission_status`: `$this->transmission_status->value`
  - `transmission_protocol`: `$this->transmission_protocol`
  - `payment_traceable`: `$this->payment_traceable`
  - `has_xml`: `$this->xml_payload !== null`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/nutrition/billing/documents/{id}/xml`

- **Route Name**: `nutrition.billing.xml`
- **Action**: `Modules\NutritionPractice\Http\Controllers\BillingController@xml`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($document->xml_payload === null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/nutrition/billing/profile`

- **Route Name**: `nutrition.billing.profile`
- **Action**: `Modules\NutritionPractice\Http\Controllers\BillingController@profile`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\NutritionPractice\Http\Resources\BillingProfileResource`
  - `id`: `$this->id`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `practitioner_category`: `$this->practitioner_category->value`
  - `cassa_rate_override`: `$this->cassa_rate_override === null ? null : (float) $this->cassa_rate_override`
  - `wellness_vat_rate`: `$this->wellness_vat_rate === null ? null : (float) $this->wellness_vat_rate`
  - `bollo_charged_to_patient`: `$this->bollo_charged_to_patient`
  - `sistema_ts_enabled`: `$this->sistema_ts_enabled`
  - `professional_register_number`: `$this->professional_register_number`
  - `zsr_number`: `$this->zsr_number`
  - `gln`: `$this->gln`
  - `canton`: `$this->canton`
  - `tax_point_value`: `$this->tax_point_value === null ? null : (float) $this->tax_point_value`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/nutrition/billing/profile`

- **Route Name**: `nutrition.billing.profile.update`
- **Action**: `Modules\NutritionPractice\Http\Controllers\BillingController@updateProfile`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\NutritionPractice\Http\Requests\BillingProfileRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `jurisdiction`: `['sometimes', Rule::enum(Jurisdiction::class)]`
    - `practitioner_category`: `['sometimes', Rule::enum(PractitionerCategory::class)]`
    - `cassa_rate_override`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `wellness_vat_rate`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `bollo_charged_to_patient`: `['sometimes', 'boolean']`
    - `sistema_ts_enabled`: `['sometimes', 'boolean']`
    - `professional_register_number`: `['nullable', 'string', 'max:60']`
    - `zsr_number`: `['nullable', 'string', 'regex:/^[A-Za-z]\d{6}$/']`
    - `gln`: `['nullable', 'string', 'regex:/^\d{13}$/']`
    - `canton`: `['nullable', 'string', Rule::in((array) config('nutrition_practice.switzerland.cantons'))]`
    - `tax_point_value`: `['nullable', 'numeric', 'min:0.01', 'max:10']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\NutritionPractice\Http\Resources\BillingProfileResource`
  - `id`: `$this->id`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `practitioner_category`: `$this->practitioner_category->value`
  - `cassa_rate_override`: `$this->cassa_rate_override === null ? null : (float) $this->cassa_rate_override`
  - `wellness_vat_rate`: `$this->wellness_vat_rate === null ? null : (float) $this->wellness_vat_rate`
  - `bollo_charged_to_patient`: `$this->bollo_charged_to_patient`
  - `sistema_ts_enabled`: `$this->sistema_ts_enabled`
  - `professional_register_number`: `$this->professional_register_number`
  - `zsr_number`: `$this->zsr_number`
  - `gln`: `$this->gln`
  - `canton`: `$this->canton`
  - `tax_point_value`: `$this->tax_point_value === null ? null : (float) $this->tax_point_value`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/nutrition/dashboard`

- **Route Name**: `nutrition.dashboard`
- **Action**: `Modules\NutritionPractice\Http\Controllers\DictionaryController@dashboard`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($queries->dashboard(), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/nutrition/diary/{id}/photos/{index}`

- **Route Name**: `nutrition.diary.photo`
- **Action**: `Modules\NutritionPractice\Http\Controllers\DiaryController@photo`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition`

#### Parametri di Route e Query String
- **Route Params**: `id`, `index`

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

### `POST /api/v1/nutrition/diary/{id}/review`

- **Route Name**: `nutrition.diary.review`
- **Action**: `Modules\NutritionPractice\Http\Controllers\DiaryController@review`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\NutritionPractice\Http\Requests\ReviewDiaryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `practitioner_feedback`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\NutritionPractice\Http\Resources\DiaryEntryResource`
  - `id`: `$this->id`
  - `nutrition_record_id`: `$this->nutrition_record_id`
  - `meal_plan_id`: `$this->meal_plan_id`
  - `logged_at`: `$this->logged_at->toIso8601String()`
  - `meal_slot`: `$this->meal_slot->value`
  - `adherence_status`: `$this->adherence_status->value`
  - `actual_foods`: `$this->actual_foods ?? []`
  - `estimated_kcal`: `$this->estimated_kcal`
  - `water_intake_ml`: `$this->water_intake_ml`
  - `hunger_level_1_5`: `$this->hunger_level_1_5`
  - `satiety_level_1_5`: `$this->satiety_level_1_5`
  - `mood_energy_tag`: `$this->mood_energy_tag`
  - `photo_count`: `count($this->photo_storage_paths ?? [])`
  - `patient_comment`: `$this->patient_comment`
  - `practitioner_feedback`: `$this->practitioner_feedback`
  - `reviewed_at`: `$this->reviewed_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/nutrition/dictionary`

- **Route Name**: `nutrition.dictionary.alias`
- **Action**: `Modules\NutritionPractice\Http\Controllers\DictionaryController@dictionary`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['locale' => $locale, 'texts' => $dictionary->texts($locale), 'catalogs' => $catalog->catalogs()], $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/nutrition/foods`

- **Route Name**: `nutrition.foods.index`
- **Action**: `Modules\NutritionPractice\Http\Controllers\MealPlanController@foods`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition`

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

### `GET|HEAD /api/v1/nutrition/meal-plans/{id}`

- **Route Name**: `nutrition.meal-plans.show`
- **Action**: `Modules\NutritionPractice\Http\Controllers\MealPlanController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\NutritionPractice\Http\Resources\MealPlanResource`
  - `id`: `$this->id`
  - `nutrition_record_id`: `$this->nutrition_record_id`
  - `title`: `$this->title`
  - `start_date`: `$this->start_date->toDateString()`
  - `end_date`: `$this->end_date?->toDateString()`
  - `daily_kcal_target`: `$this->daily_kcal_target`
  - `macros_target`: `$this->macros_target`
  - `hydration_target_ml`: `$this->hydration_target_ml`
  - `daily_water_reminder_interval_min`: `$this->daily_water_reminder_interval_min`
  - `published_to_app_at`: `$this->published_to_app_at?->toIso8601String()`
  - `app_sync_version`: `$this->app_sync_version`
  - `status`: `$this->status->value`
  - `out_of_sync`: `$this->published_to_app_at !== null && $this->updated_at !== null && $this->updated_at->gt($this->published_to_app_at)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `items`: `MealPlanItemResource::collection($this->whenLoaded('items'))`
  - `shopping_list`: `$this->whenLoaded('shoppingList', fn() => $this->shoppingList === null ? null : new ShoppingListResource($this->shoppingList))`
  - **Nested Resource `Modules\NutritionPractice\Http\Resources\MealPlanItemResource`**:
    - `id`: `$this->id`
    - `meal_plan_id`: `$this->meal_plan_id`
    - `food_reference_id`: `$this->food_reference_id`
    - `day_of_week`: `$this->day_of_week`
    - `meal_slot`: `$this->meal_slot->value`
    - `food_name`: `$this->food_name`
    - `food_category`: `$this->food_category->value`
    - `quantity_grams`: `(float) $this->quantity_grams`
    - `kcal`: `(float) $this->kcal`
    - `proteins_g`: `(float) $this->proteins_g`
    - `carbs_g`: `(float) $this->carbs_g`
    - `fats_g`: `(float) $this->fats_g`
    - `fiber_g`: `(float) $this->fiber_g`
    - `preparation_notes`: `$this->preparation_notes`
    - `allowed_substitutions`: `$this->allowed_substitutions ?? []`
    - `sort_order`: `$this->sort_order`
  - **Nested Resource `Modules\NutritionPractice\Http\Resources\ShoppingListResource`**:
    - `id`: `$this->id`
    - `meal_plan_id`: `$this->meal_plan_id`
    - `pantry_exclusions`: `$this->pantry_exclusions ?? []`
    - `items`: `$this->items`
    - `total_weight_grams`: `(float) $this->total_weight_grams`
    - `total_units`: `$this->total_units`
    - `generated_at`: `$this->generated_at->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/nutrition/meal-plans/{id}`

- **Route Name**: `nutrition.meal-plans.update`
- **Action**: `Modules\NutritionPractice\Http\Controllers\MealPlanController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\NutritionPractice\Http\Requests\SaveMealPlanRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `title`: `[$required, 'string', 'max:160']`
    - `start_date`: `[$required, 'date']`
    - `end_date`: `['nullable', 'date', 'after_or_equal:start_date']`
    - `daily_kcal_target`: `['nullable', 'integer', 'min:500', 'max:8000']`
    - `macros_target`: `['nullable', 'array']`
    - `macros_target.proteins_pct`: `['required_with:macros_target', 'numeric', 'min:0', 'max:100']`
    - `macros_target.carbs_pct`: `['required_with:macros_target', 'numeric', 'min:0', 'max:100']`
    - `macros_target.fats_pct`: `['required_with:macros_target', 'numeric', 'min:0', 'max:100']`
    - `hydration_target_ml`: `['nullable', 'integer', 'min:0', 'max:10000']`
    - `daily_water_reminder_interval_min`: `['nullable', 'integer', 'min:15', 'max:480']`
    - `items`: `['sometimes', 'array', 'max:400']`
    - `items.*.day_of_week`: `['required', 'integer', 'min:1', 'max:7']`
    - `items.*.meal_slot`: `['required', Rule::enum(MealSlot::class)]`
    - `items.*.food_reference_id`: `['nullable', 'uuid', $this->foodReference()]`
    - `items.*.food_name`: `['required_without:items.*.food_reference_id', 'nullable', 'string', 'max:160']`
    - `items.*.food_category`: `['required_without:items.*.food_reference_id', 'nullable', Rule::enum(FoodCategory::class)]`
    - `items.*.quantity_grams`: `['required', 'numeric', 'min:0.1', 'max:5000']`
    - `items.*.kcal`: `['required_without:items.*.food_reference_id', 'nullable', 'numeric', 'min:0', 'max:5000']`
    - `items.*.proteins_g`: `['nullable', 'numeric', 'min:0', 'max:1000']`
    - `items.*.carbs_g`: `['nullable', 'numeric', 'min:0', 'max:1000']`
    - `items.*.fats_g`: `['nullable', 'numeric', 'min:0', 'max:1000']`
    - `items.*.fiber_g`: `['nullable', 'numeric', 'min:0', 'max:500']`
    - `items.*.preparation_notes`: `['nullable', 'string', 'max:2000']`
    - `items.*.allowed_substitutions`: `['nullable', 'array', 'max:10']`
    - `items.*.allowed_substitutions.*.food_reference_id`: `['nullable', 'uuid', $this->foodReference()]`
    - `items.*.allowed_substitutions.*.food_name`: `['required_without:items.*.allowed_substitutions.*.food_reference_id', 'nullable', 'string', 'max:160']`
    - `items.*.allowed_substitutions.*.basis`: `['nullable', Rule::in(['kcal', 'macro'])]`
    - `items.*.allowed_substitutions.*.grams`: `['required_without:items.*.allowed_substitutions.*.food_reference_id', 'nullable', 'numeric', 'min:0.1', 'max:5000']`
    - `items.*.allowed_substitutions.*.factor`: `['nullable', 'numeric', 'min:0', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\NutritionPractice\Http\Resources\MealPlanResource`
  - `id`: `$this->id`
  - `nutrition_record_id`: `$this->nutrition_record_id`
  - `title`: `$this->title`
  - `start_date`: `$this->start_date->toDateString()`
  - `end_date`: `$this->end_date?->toDateString()`
  - `daily_kcal_target`: `$this->daily_kcal_target`
  - `macros_target`: `$this->macros_target`
  - `hydration_target_ml`: `$this->hydration_target_ml`
  - `daily_water_reminder_interval_min`: `$this->daily_water_reminder_interval_min`
  - `published_to_app_at`: `$this->published_to_app_at?->toIso8601String()`
  - `app_sync_version`: `$this->app_sync_version`
  - `status`: `$this->status->value`
  - `out_of_sync`: `$this->published_to_app_at !== null && $this->updated_at !== null && $this->updated_at->gt($this->published_to_app_at)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `items`: `MealPlanItemResource::collection($this->whenLoaded('items'))`
  - `shopping_list`: `$this->whenLoaded('shoppingList', fn() => $this->shoppingList === null ? null : new ShoppingListResource($this->shoppingList))`
  - **Nested Resource `Modules\NutritionPractice\Http\Resources\MealPlanItemResource`**:
    - `id`: `$this->id`
    - `meal_plan_id`: `$this->meal_plan_id`
    - `food_reference_id`: `$this->food_reference_id`
    - `day_of_week`: `$this->day_of_week`
    - `meal_slot`: `$this->meal_slot->value`
    - `food_name`: `$this->food_name`
    - `food_category`: `$this->food_category->value`
    - `quantity_grams`: `(float) $this->quantity_grams`
    - `kcal`: `(float) $this->kcal`
    - `proteins_g`: `(float) $this->proteins_g`
    - `carbs_g`: `(float) $this->carbs_g`
    - `fats_g`: `(float) $this->fats_g`
    - `fiber_g`: `(float) $this->fiber_g`
    - `preparation_notes`: `$this->preparation_notes`
    - `allowed_substitutions`: `$this->allowed_substitutions ?? []`
    - `sort_order`: `$this->sort_order`
  - **Nested Resource `Modules\NutritionPractice\Http\Resources\ShoppingListResource`**:
    - `id`: `$this->id`
    - `meal_plan_id`: `$this->meal_plan_id`
    - `pantry_exclusions`: `$this->pantry_exclusions ?? []`
    - `items`: `$this->items`
    - `total_weight_grams`: `(float) $this->total_weight_grams`
    - `total_units`: `$this->total_units`
    - `generated_at`: `$this->generated_at->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/nutrition/meal-plans/{id}/archive`

- **Route Name**: `nutrition.meal-plans.archive`
- **Action**: `Modules\NutritionPractice\Http\Controllers\MealPlanController@archive`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\NutritionPractice\Http\Resources\MealPlanResource`
  - `id`: `$this->id`
  - `nutrition_record_id`: `$this->nutrition_record_id`
  - `title`: `$this->title`
  - `start_date`: `$this->start_date->toDateString()`
  - `end_date`: `$this->end_date?->toDateString()`
  - `daily_kcal_target`: `$this->daily_kcal_target`
  - `macros_target`: `$this->macros_target`
  - `hydration_target_ml`: `$this->hydration_target_ml`
  - `daily_water_reminder_interval_min`: `$this->daily_water_reminder_interval_min`
  - `published_to_app_at`: `$this->published_to_app_at?->toIso8601String()`
  - `app_sync_version`: `$this->app_sync_version`
  - `status`: `$this->status->value`
  - `out_of_sync`: `$this->published_to_app_at !== null && $this->updated_at !== null && $this->updated_at->gt($this->published_to_app_at)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `items`: `MealPlanItemResource::collection($this->whenLoaded('items'))`
  - `shopping_list`: `$this->whenLoaded('shoppingList', fn() => $this->shoppingList === null ? null : new ShoppingListResource($this->shoppingList))`
  - **Nested Resource `Modules\NutritionPractice\Http\Resources\MealPlanItemResource`**:
    - `id`: `$this->id`
    - `meal_plan_id`: `$this->meal_plan_id`
    - `food_reference_id`: `$this->food_reference_id`
    - `day_of_week`: `$this->day_of_week`
    - `meal_slot`: `$this->meal_slot->value`
    - `food_name`: `$this->food_name`
    - `food_category`: `$this->food_category->value`
    - `quantity_grams`: `(float) $this->quantity_grams`
    - `kcal`: `(float) $this->kcal`
    - `proteins_g`: `(float) $this->proteins_g`
    - `carbs_g`: `(float) $this->carbs_g`
    - `fats_g`: `(float) $this->fats_g`
    - `fiber_g`: `(float) $this->fiber_g`
    - `preparation_notes`: `$this->preparation_notes`
    - `allowed_substitutions`: `$this->allowed_substitutions ?? []`
    - `sort_order`: `$this->sort_order`
  - **Nested Resource `Modules\NutritionPractice\Http\Resources\ShoppingListResource`**:
    - `id`: `$this->id`
    - `meal_plan_id`: `$this->meal_plan_id`
    - `pantry_exclusions`: `$this->pantry_exclusions ?? []`
    - `items`: `$this->items`
    - `total_weight_grams`: `(float) $this->total_weight_grams`
    - `total_units`: `$this->total_units`
    - `generated_at`: `$this->generated_at->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/nutrition/meal-plans/{id}/publish`

- **Route Name**: `nutrition.meal-plans.publish`
- **Action**: `Modules\NutritionPractice\Http\Controllers\MealPlanController@publish`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\NutritionPractice\Http\Resources\MealPlanResource`
  - `id`: `$this->id`
  - `nutrition_record_id`: `$this->nutrition_record_id`
  - `title`: `$this->title`
  - `start_date`: `$this->start_date->toDateString()`
  - `end_date`: `$this->end_date?->toDateString()`
  - `daily_kcal_target`: `$this->daily_kcal_target`
  - `macros_target`: `$this->macros_target`
  - `hydration_target_ml`: `$this->hydration_target_ml`
  - `daily_water_reminder_interval_min`: `$this->daily_water_reminder_interval_min`
  - `published_to_app_at`: `$this->published_to_app_at?->toIso8601String()`
  - `app_sync_version`: `$this->app_sync_version`
  - `status`: `$this->status->value`
  - `out_of_sync`: `$this->published_to_app_at !== null && $this->updated_at !== null && $this->updated_at->gt($this->published_to_app_at)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `items`: `MealPlanItemResource::collection($this->whenLoaded('items'))`
  - `shopping_list`: `$this->whenLoaded('shoppingList', fn() => $this->shoppingList === null ? null : new ShoppingListResource($this->shoppingList))`
  - **Nested Resource `Modules\NutritionPractice\Http\Resources\MealPlanItemResource`**:
    - `id`: `$this->id`
    - `meal_plan_id`: `$this->meal_plan_id`
    - `food_reference_id`: `$this->food_reference_id`
    - `day_of_week`: `$this->day_of_week`
    - `meal_slot`: `$this->meal_slot->value`
    - `food_name`: `$this->food_name`
    - `food_category`: `$this->food_category->value`
    - `quantity_grams`: `(float) $this->quantity_grams`
    - `kcal`: `(float) $this->kcal`
    - `proteins_g`: `(float) $this->proteins_g`
    - `carbs_g`: `(float) $this->carbs_g`
    - `fats_g`: `(float) $this->fats_g`
    - `fiber_g`: `(float) $this->fiber_g`
    - `preparation_notes`: `$this->preparation_notes`
    - `allowed_substitutions`: `$this->allowed_substitutions ?? []`
    - `sort_order`: `$this->sort_order`
  - **Nested Resource `Modules\NutritionPractice\Http\Resources\ShoppingListResource`**:
    - `id`: `$this->id`
    - `meal_plan_id`: `$this->meal_plan_id`
    - `pantry_exclusions`: `$this->pantry_exclusions ?? []`
    - `items`: `$this->items`
    - `total_weight_grams`: `(float) $this->total_weight_grams`
    - `total_units`: `$this->total_units`
    - `generated_at`: `$this->generated_at->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/nutrition/meal-plans/{id}/shopping-list`

- **Route Name**: `nutrition.shopping-list.show`
- **Action**: `Modules\NutritionPractice\Http\Controllers\MealPlanController@shoppingList`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\NutritionPractice\Http\Resources\ShoppingListResource`
  - `id`: `$this->id`
  - `meal_plan_id`: `$this->meal_plan_id`
  - `pantry_exclusions`: `$this->pantry_exclusions ?? []`
  - `items`: `$this->items`
  - `total_weight_grams`: `(float) $this->total_weight_grams`
  - `total_units`: `$this->total_units`
  - `generated_at`: `$this->generated_at->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/nutrition/meal-plans/{id}/shopping-list`

- **Route Name**: `nutrition.shopping-list.regenerate`
- **Action**: `Modules\NutritionPractice\Http\Controllers\MealPlanController@regenerateShoppingList`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\NutritionPractice\Http\Requests\PantryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `pantry_exclusions`: `['present', 'array', 'max:200']`
    - `pantry_exclusions.*`: `['string', 'max:160']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\NutritionPractice\Http\Resources\ShoppingListResource`
  - `id`: `$this->id`
  - `meal_plan_id`: `$this->meal_plan_id`
  - `pantry_exclusions`: `$this->pantry_exclusions ?? []`
  - `items`: `$this->items`
  - `total_weight_grams`: `(float) $this->total_weight_grams`
  - `total_units`: `$this->total_units`
  - `generated_at`: `$this->generated_at->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/nutrition/meal-plans/{id}/totals`

- **Route Name**: `nutrition.meal-plans.totals`
- **Action**: `Modules\NutritionPractice\Http\Controllers\MealPlanController@totals`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($service->totals($id), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/nutrition/measurements/{id}`

- **Route Name**: `nutrition.measurements.show`
- **Action**: `Modules\NutritionPractice\Http\Controllers\MeasurementController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\NutritionPractice\Http\Resources\MeasurementResource`
  - `id`: `$this->id`
  - `nutrition_record_id`: `$this->nutrition_record_id`
  - `care_package_id`: `$this->care_package_id`
  - `visit_type`: `$this->visit_type->value`
  - `measured_at`: `$this->measured_at->toIso8601String()`
  - `weight_kg`: `(float) $this->weight_kg`
  - `height_cm`: `(float) $this->height_cm`
  - `waist_cm`: `$this->waist_cm === null ? null : (float) $this->waist_cm`
  - `hip_cm`: `$this->hip_cm === null ? null : (float) $this->hip_cm`
  - `neck_cm`: `$this->neck_cm === null ? null : (float) $this->neck_cm`
  - `arm_circumference_cm`: `$this->arm_circumference_cm === null ? null : (float) $this->arm_circumference_cm`
  - `thigh_circumference_cm`: `$this->thigh_circumference_cm === null ? null : (float) $this->thigh_circumference_cm`
  - `skinfolds`: `$this->skinfolds`
  - `resistance_rz_ohm`: `$this->resistance_rz_ohm === null ? null : (float) $this->resistance_rz_ohm`
  - `reactance_xc_ohm`: `$this->reactance_xc_ohm === null ? null : (float) $this->reactance_xc_ohm`
  - `frequency_khz`: `(float) $this->frequency_khz`
  - `fat_mass_kg`: `$this->fat_mass_kg === null ? null : (float) $this->fat_mass_kg`
  - `fat_mass_pct`: `$this->fat_mass_pct === null ? null : (float) $this->fat_mass_pct`
  - `fat_free_mass_kg`: `$this->fat_free_mass_kg === null ? null : (float) $this->fat_free_mass_kg`
  - `fat_free_mass_pct`: `$this->fat_free_mass_pct === null ? null : (float) $this->fat_free_mass_pct`
  - `skeletal_muscle_mass_kg`: `$this->skeletal_muscle_mass_kg === null ? null : (float) $this->skeletal_muscle_mass_kg`
  - `tbw_liters`: `$this->tbw_liters === null ? null : (float) $this->tbw_liters`
  - `tbw_pct`: `$this->tbw_pct === null ? null : (float) $this->tbw_pct`
  - `ecw_liters`: `$this->ecw_liters === null ? null : (float) $this->ecw_liters`
  - `ecw_pct`: `$this->ecw_pct === null ? null : (float) $this->ecw_pct`
  - `icw_liters`: `$this->icw_liters === null ? null : (float) $this->icw_liters`
  - `icw_pct`: `$this->icw_pct === null ? null : (float) $this->icw_pct`
  - `ecw_tbw_ratio`: `$this->ecw_tbw_ratio === null ? null : (float) $this->ecw_tbw_ratio`
  - `phase_angle_deg`: `$this->phase_angle_deg === null ? null : (float) $this->phase_angle_deg`
  - `bcm_kg`: `$this->bcm_kg === null ? null : (float) $this->bcm_kg`
  - `bmi`: `$this->bmi === null ? null : (float) $this->bmi`
  - `whr`: `$this->whr === null ? null : (float) $this->whr`
  - `whtr`: `$this->whtr === null ? null : (float) $this->whtr`
  - `body_density`: `$this->body_density === null ? null : (float) $this->body_density`
  - `skinfold_fat_pct_jp3`: `$this->skinfold_fat_pct_jp3 === null ? null : (float) $this->skinfold_fat_pct_jp3`
  - `skinfold_fat_pct_jp7`: `$this->skinfold_fat_pct_jp7 === null ? null : (float) $this->skinfold_fat_pct_jp7`
  - `skinfold_fat_pct_dw`: `$this->skinfold_fat_pct_dw === null ? null : (float) $this->skinfold_fat_pct_dw`
  - `bmr_mifflin_kcal`: `$this->bmr_mifflin_kcal`
  - `bmr_harris_benedict_kcal`: `$this->bmr_harris_benedict_kcal`
  - `bmr_katch_mcardle_kcal`: `$this->bmr_katch_mcardle_kcal`
  - `tdee_kcal`: `$this->tdee_kcal`
  - `phase_angle_percentile`: `$this->phase_angle_percentile === null ? null : (float) $this->phase_angle_percentile`
  - `hydration_status`: `$this->hydration_status`
  - `derived`: `$this->derived`
  - `practitioner_notes`: `$this->practitioner_notes`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/nutrition/measurements/{id}`

- **Route Name**: `nutrition.measurements.destroy`
- **Action**: `Modules\NutritionPractice\Http\Controllers\MeasurementController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('measurement_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/nutrition/packages/{id}`

- **Route Name**: `nutrition.packages.update`
- **Action**: `Modules\NutritionPractice\Http\Controllers\PackageController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\NutritionPractice\Http\Requests\SavePackageRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `[$required, 'string', 'max:160']`
    - `follow_up_visits_included`: `[$this->isMethod('POST') ? 'required' : 'prohibited', 'integer', 'min:0', 'max:60']`
    - `total_price`: `[$required, 'numeric', 'min:0', 'max:1000000']`
    - `currency`: `[$this->isMethod('POST') ? 'nullable' : 'prohibited', 'string', Rule::in(['EUR', 'CHF'])]`
    - `validity_expires_at`: `['nullable', 'date']`
    - `follow_up_interval_days`: `['nullable', 'integer', 'min:1', 'max:365']`
    - `next_recommended_visit_date`: `['nullable', 'date']`
    - `reminder_channel`: `['nullable', Rule::enum(ReminderChannel::class)]`
    - `reminder_days_before`: `['nullable', 'integer', 'min:0', 'max:30']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\NutritionPractice\Http\Resources\PackageResource`
  - `id`: `$this->id`
  - `nutrition_record_id`: `$this->nutrition_record_id`
  - `name`: `$this->name`
  - `follow_up_visits_included`: `$this->follow_up_visits_included`
  - `total_visits_count`: `$this->total_visits_count`
  - `used_visits_count`: `$this->used_visits_count`
  - `remaining_visits_count`: `$this->remaining_visits_count`
  - `total_price`: `(float) $this->total_price`
  - `currency`: `$this->currency`
  - `validity_expires_at`: `$this->validity_expires_at?->toDateString()`
  - `follow_up_interval_days`: `$this->follow_up_interval_days`
  - `next_recommended_visit_date`: `$this->next_recommended_visit_date?->toDateString()`
  - `reminder_channel`: `$this->reminder_channel->value`
  - `reminder_days_before`: `$this->reminder_days_before`
  - `last_reminder_sent_at`: `$this->last_reminder_sent_at?->toIso8601String()`
  - `status`: `$this->status->value`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `record`: `$this->whenLoaded('record', fn() => ['id' => (string) $this->record->id, 'patient_name' => $this->record->patient_name])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/nutrition/packages/{id}/cancel`

- **Route Name**: `nutrition.packages.cancel`
- **Action**: `Modules\NutritionPractice\Http\Controllers\PackageController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\NutritionPractice\Http\Resources\PackageResource`
  - `id`: `$this->id`
  - `nutrition_record_id`: `$this->nutrition_record_id`
  - `name`: `$this->name`
  - `follow_up_visits_included`: `$this->follow_up_visits_included`
  - `total_visits_count`: `$this->total_visits_count`
  - `used_visits_count`: `$this->used_visits_count`
  - `remaining_visits_count`: `$this->remaining_visits_count`
  - `total_price`: `(float) $this->total_price`
  - `currency`: `$this->currency`
  - `validity_expires_at`: `$this->validity_expires_at?->toDateString()`
  - `follow_up_interval_days`: `$this->follow_up_interval_days`
  - `next_recommended_visit_date`: `$this->next_recommended_visit_date?->toDateString()`
  - `reminder_channel`: `$this->reminder_channel->value`
  - `reminder_days_before`: `$this->reminder_days_before`
  - `last_reminder_sent_at`: `$this->last_reminder_sent_at?->toIso8601String()`
  - `status`: `$this->status->value`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `record`: `$this->whenLoaded('record', fn() => ['id' => (string) $this->record->id, 'patient_name' => $this->record->patient_name])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/nutrition/packages/{id}/remind`

- **Route Name**: `nutrition.packages.remind`
- **Action**: `Modules\NutritionPractice\Http\Controllers\PackageController@remind`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\NutritionPractice\Http\Resources\PackageResource`
  - `id`: `$this->id`
  - `nutrition_record_id`: `$this->nutrition_record_id`
  - `name`: `$this->name`
  - `follow_up_visits_included`: `$this->follow_up_visits_included`
  - `total_visits_count`: `$this->total_visits_count`
  - `used_visits_count`: `$this->used_visits_count`
  - `remaining_visits_count`: `$this->remaining_visits_count`
  - `total_price`: `(float) $this->total_price`
  - `currency`: `$this->currency`
  - `validity_expires_at`: `$this->validity_expires_at?->toDateString()`
  - `follow_up_interval_days`: `$this->follow_up_interval_days`
  - `next_recommended_visit_date`: `$this->next_recommended_visit_date?->toDateString()`
  - `reminder_channel`: `$this->reminder_channel->value`
  - `reminder_days_before`: `$this->reminder_days_before`
  - `last_reminder_sent_at`: `$this->last_reminder_sent_at?->toIso8601String()`
  - `status`: `$this->status->value`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `record`: `$this->whenLoaded('record', fn() => ['id' => (string) $this->record->id, 'patient_name' => $this->record->patient_name])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/nutrition/packages/{id}/schedule-next`

- **Route Name**: `nutrition.packages.schedule-next`
- **Action**: `Modules\NutritionPractice\Http\Controllers\PackageController@scheduleNext`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\NutritionPractice\Http\Requests\ScheduleNextVisitRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `next_recommended_visit_date`: `['required', 'date', 'after_or_equal:today']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\NutritionPractice\Http\Resources\PackageResource`
  - `id`: `$this->id`
  - `nutrition_record_id`: `$this->nutrition_record_id`
  - `name`: `$this->name`
  - `follow_up_visits_included`: `$this->follow_up_visits_included`
  - `total_visits_count`: `$this->total_visits_count`
  - `used_visits_count`: `$this->used_visits_count`
  - `remaining_visits_count`: `$this->remaining_visits_count`
  - `total_price`: `(float) $this->total_price`
  - `currency`: `$this->currency`
  - `validity_expires_at`: `$this->validity_expires_at?->toDateString()`
  - `follow_up_interval_days`: `$this->follow_up_interval_days`
  - `next_recommended_visit_date`: `$this->next_recommended_visit_date?->toDateString()`
  - `reminder_channel`: `$this->reminder_channel->value`
  - `reminder_days_before`: `$this->reminder_days_before`
  - `last_reminder_sent_at`: `$this->last_reminder_sent_at?->toIso8601String()`
  - `status`: `$this->status->value`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `record`: `$this->whenLoaded('record', fn() => ['id' => (string) $this->record->id, 'patient_name' => $this->record->patient_name])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/nutrition/patient-app/diary/{id}/photos/{index}`

- **Route Name**: `nutrition.patient-app.photo`
- **Action**: `Modules\NutritionPractice\Http\Controllers\PatientAppController@photo`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition_patient`

#### Parametri di Route e Query String
- **Route Params**: `id`, `index`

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

### `PUT /api/v1/nutrition/patient-app/meal-plans/{id}/shopping-list/check`

- **Route Name**: `nutrition.patient-app.shopping-list.check`
- **Action**: `Modules\NutritionPractice\Http\Controllers\PatientAppController@checkShoppingItem`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition_patient`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\NutritionPractice\Http\Requests\CheckShoppingItemRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `food_name`: `['required', 'string', 'max:160']`
    - `checked`: `['required', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\NutritionPractice\Http\Resources\ShoppingListResource`
  - `id`: `$this->id`
  - `meal_plan_id`: `$this->meal_plan_id`
  - `pantry_exclusions`: `$this->pantry_exclusions ?? []`
  - `items`: `$this->items`
  - `total_weight_grams`: `(float) $this->total_weight_grams`
  - `total_units`: `$this->total_units`
  - `generated_at`: `$this->generated_at->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/nutrition/patient-app/records/{id}/diary`

- **Route Name**: `nutrition.patient-app.diary`
- **Action**: `Modules\NutritionPractice\Http\Controllers\PatientAppController@diary`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition_patient`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Paginazione**: `page`, `per_page` (default 25, max 200).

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

### `POST /api/v1/nutrition/patient-app/records/{id}/diary`

- **Route Name**: `nutrition.patient-app.log-meal`
- **Action**: `Modules\NutritionPractice\Http\Controllers\PatientAppController@logMeal`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition_patient`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\NutritionPractice\Http\Requests\LogDiaryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `logged_at`: `['nullable', 'date', 'before_or_equal:now']`
    - `meal_slot`: `['required', Rule::enum(MealSlot::class)]`
    - `adherence_status`: `['nullable', Rule::enum(AdherenceStatus::class)]`
    - `actual_foods`: `['nullable', 'array', 'max:40']`
    - `actual_foods.*.name`: `['required', 'string', 'max:160']`
    - `actual_foods.*.grams`: `['nullable', 'numeric', 'min:0', 'max:5000']`
    - `actual_foods.*.kcal`: `['nullable', 'numeric', 'min:0', 'max:5000']`
    - `estimated_kcal`: `['nullable', 'integer', 'min:0', 'max:10000']`
    - `water_intake_ml`: `['nullable', 'integer', 'min:0', 'max:10000']`
    - `hunger_level_1_5`: `['nullable', 'integer', 'min:1', 'max:5']`
    - `satiety_level_1_5`: `['nullable', 'integer', 'min:1', 'max:5']`
    - `mood_energy_tag`: `['nullable', 'string', 'max:40']`
    - `patient_comment`: `['nullable', 'string', 'max:2000']`
    - `photos`: `['nullable', 'array', 'max:' . (int) config('nutrition_practice.diary.max_photos')]`
    - `photos.*`: `['image', 'max:' . (int) config('nutrition_practice.diary.max_photo_kb')]`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\NutritionPractice\Http\Resources\DiaryEntryResource`
  - `id`: `$this->id`
  - `nutrition_record_id`: `$this->nutrition_record_id`
  - `meal_plan_id`: `$this->meal_plan_id`
  - `logged_at`: `$this->logged_at->toIso8601String()`
  - `meal_slot`: `$this->meal_slot->value`
  - `adherence_status`: `$this->adherence_status->value`
  - `actual_foods`: `$this->actual_foods ?? []`
  - `estimated_kcal`: `$this->estimated_kcal`
  - `water_intake_ml`: `$this->water_intake_ml`
  - `hunger_level_1_5`: `$this->hunger_level_1_5`
  - `satiety_level_1_5`: `$this->satiety_level_1_5`
  - `mood_energy_tag`: `$this->mood_energy_tag`
  - `photo_count`: `count($this->photo_storage_paths ?? [])`
  - `patient_comment`: `$this->patient_comment`
  - `practitioner_feedback`: `$this->practitioner_feedback`
  - `reviewed_at`: `$this->reviewed_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/nutrition/patient-app/records/{id}/meal-plan`

- **Route Name**: `nutrition.patient-app.meal-plan`
- **Action**: `Modules\NutritionPractice\Http\Controllers\PatientAppController@mealPlan`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition_patient`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\NutritionPractice\Http\Resources\MealPlanResource`
  - `id`: `$this->id`
  - `nutrition_record_id`: `$this->nutrition_record_id`
  - `title`: `$this->title`
  - `start_date`: `$this->start_date->toDateString()`
  - `end_date`: `$this->end_date?->toDateString()`
  - `daily_kcal_target`: `$this->daily_kcal_target`
  - `macros_target`: `$this->macros_target`
  - `hydration_target_ml`: `$this->hydration_target_ml`
  - `daily_water_reminder_interval_min`: `$this->daily_water_reminder_interval_min`
  - `published_to_app_at`: `$this->published_to_app_at?->toIso8601String()`
  - `app_sync_version`: `$this->app_sync_version`
  - `status`: `$this->status->value`
  - `out_of_sync`: `$this->published_to_app_at !== null && $this->updated_at !== null && $this->updated_at->gt($this->published_to_app_at)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `items`: `MealPlanItemResource::collection($this->whenLoaded('items'))`
  - `shopping_list`: `$this->whenLoaded('shoppingList', fn() => $this->shoppingList === null ? null : new ShoppingListResource($this->shoppingList))`
  - **Nested Resource `Modules\NutritionPractice\Http\Resources\MealPlanItemResource`**:
    - `id`: `$this->id`
    - `meal_plan_id`: `$this->meal_plan_id`
    - `food_reference_id`: `$this->food_reference_id`
    - `day_of_week`: `$this->day_of_week`
    - `meal_slot`: `$this->meal_slot->value`
    - `food_name`: `$this->food_name`
    - `food_category`: `$this->food_category->value`
    - `quantity_grams`: `(float) $this->quantity_grams`
    - `kcal`: `(float) $this->kcal`
    - `proteins_g`: `(float) $this->proteins_g`
    - `carbs_g`: `(float) $this->carbs_g`
    - `fats_g`: `(float) $this->fats_g`
    - `fiber_g`: `(float) $this->fiber_g`
    - `preparation_notes`: `$this->preparation_notes`
    - `allowed_substitutions`: `$this->allowed_substitutions ?? []`
    - `sort_order`: `$this->sort_order`
  - **Nested Resource `Modules\NutritionPractice\Http\Resources\ShoppingListResource`**:
    - `id`: `$this->id`
    - `meal_plan_id`: `$this->meal_plan_id`
    - `pantry_exclusions`: `$this->pantry_exclusions ?? []`
    - `items`: `$this->items`
    - `total_weight_grams`: `(float) $this->total_weight_grams`
    - `total_units`: `$this->total_units`
    - `generated_at`: `$this->generated_at->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/nutrition/records`

- **Route Name**: `nutrition.records.index`
- **Action**: `Modules\NutritionPractice\Http\Controllers\RecordController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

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

### `POST /api/v1/nutrition/records`

- **Route Name**: `nutrition.records.store`
- **Action**: `Modules\NutritionPractice\Http\Controllers\RecordController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\NutritionPractice\Http\Requests\SaveRecordRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `record_code`: `[$this->isMethod('POST') ? 'nullable' : 'prohibited', 'string', 'max:40', Rule::unique('nutrition_records', 'record_code')->where('tenant_id', $this->tenantId())]`
    - `customer_id`: `['nullable', 'uuid', $this->inTenant('contacts')]`
    - `patient_user_id`: `['nullable', 'uuid', Rule::exists('users', 'id')]`
    - `patient_name`: `[$required, 'string', 'max:160']`
    - `biological_sex`: `[$required, Rule::enum(BiologicalSex::class)]`
    - `birth_date`: `[$required, 'date', 'before:today', 'after:1900-01-01']`
    - `height_cm`: `[$required, 'numeric', 'min:40', 'max:250']`
    - `activity_level_pal`: `['nullable', 'numeric', 'min:1', 'max:2.5']`
    - `clinical_notes`: `['nullable', 'string', 'max:10000']`
    - `allergies_intolerances`: `['nullable', 'array', 'max:50']`
    - `allergies_intolerances.*`: `['string', 'max:80']`
    - `pathological_conditions`: `['nullable', 'array', 'max:50']`
    - `pathological_conditions.*`: `['string', 'max:80']`
    - `physiological_state`: `['nullable', Rule::enum(PhysiologicalState::class)]`
    - `target_weight_kg`: `['nullable', 'numeric', 'min:20', 'max:400']`
    - `target_kcal`: `['nullable', 'integer', 'min:500', 'max:8000']`
    - `macro_split_target`: `['nullable', 'array']`
    - `macro_split_target.proteins_pct`: `['required_with:macro_split_target', 'numeric', 'min:0', 'max:100']`
    - `macro_split_target.carbs_pct`: `['required_with:macro_split_target', 'numeric', 'min:0', 'max:100']`
    - `macro_split_target.fats_pct`: `['required_with:macro_split_target', 'numeric', 'min:0', 'max:100']`
    - `practitioner_category`: `[$required, Rule::enum(PractitionerCategory::class)]`
    - `professional_register_number`: `['nullable', 'string', 'max:60']`
    - `informed_consent_at`: `['nullable', 'date']`
    - `privacy_policy_version`: `['nullable', 'string', 'max:20']`
    - `sistema_ts_opt_out`: `['nullable', 'boolean']`
    - `status`: `['sometimes', Rule::enum(RecordStatus::class)]`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\NutritionPractice\Http\Resources\RecordResource`
  - `id`: `$this->id`
  - `record_code`: `$this->record_code`
  - `customer_id`: `$this->customer_id`
  - `patient_user_id`: `$this->patient_user_id`
  - `patient_name`: `$this->patient_name`
  - `biological_sex`: `$this->biological_sex->value`
  - `birth_date`: `$this->birth_date->toDateString()`
  - `age`: `$this->birth_date->age`
  - `height_cm`: `(float) $this->height_cm`
  - `activity_level_pal`: `(float) $this->activity_level_pal`
  - `clinical_notes`: `$this->clinical_notes`
  - `allergies_intolerances`: `$this->allergies_intolerances ?? []`
  - `pathological_conditions`: `$this->pathological_conditions ?? []`
  - `physiological_state`: `$this->physiological_state->value`
  - `target_weight_kg`: `$this->target_weight_kg === null ? null : (float) $this->target_weight_kg`
  - `target_kcal`: `$this->target_kcal`
  - `macro_split_target`: `$this->macro_split_target`
  - `practitioner_category`: `$this->practitioner_category->value`
  - `professional_register_number`: `$this->professional_register_number`
  - `informed_consent_at`: `$this->informed_consent_at?->toIso8601String()`
  - `privacy_policy_version`: `$this->privacy_policy_version`
  - `sistema_ts_opt_out`: `$this->sistema_ts_opt_out`
  - `status`: `$this->status->value`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `customer`: `$this->whenLoaded('customer', fn() => $this->customer === null ? null : ['id' => (string) $this->customer->id, 'name' => trim((string) ($this->customer->company_name ?: $this->customer->first_name . ' ' . $this->customer->last_name))])`
  - `active_package`: `$this->whenLoaded('activePackage', fn() => $this->activePackage === null ? null : new PackageResource($this->activePackage))`
  - `latest_measurement`: `$this->whenLoaded('latestMeasurement', fn() => $this->latestMeasurement === null ? null : new MeasurementResource($this->latestMeasurement))`
  - **Nested Resource `Modules\NutritionPractice\Http\Resources\PackageResource`**:
    - `id`: `$this->id`
    - `nutrition_record_id`: `$this->nutrition_record_id`
    - `name`: `$this->name`
    - `follow_up_visits_included`: `$this->follow_up_visits_included`
    - `total_visits_count`: `$this->total_visits_count`
    - `used_visits_count`: `$this->used_visits_count`
    - `remaining_visits_count`: `$this->remaining_visits_count`
    - `total_price`: `(float) $this->total_price`
    - `currency`: `$this->currency`
    - `validity_expires_at`: `$this->validity_expires_at?->toDateString()`
    - `follow_up_interval_days`: `$this->follow_up_interval_days`
    - `next_recommended_visit_date`: `$this->next_recommended_visit_date?->toDateString()`
    - `reminder_channel`: `$this->reminder_channel->value`
    - `reminder_days_before`: `$this->reminder_days_before`
    - `last_reminder_sent_at`: `$this->last_reminder_sent_at?->toIso8601String()`
    - `status`: `$this->status->value`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `record`: `$this->whenLoaded('record', fn() => ['id' => (string) $this->record->id, 'patient_name' => $this->record->patient_name])`
  - **Nested Resource `Modules\NutritionPractice\Http\Resources\MeasurementResource`**:
    - `id`: `$this->id`
    - `nutrition_record_id`: `$this->nutrition_record_id`
    - `care_package_id`: `$this->care_package_id`
    - `visit_type`: `$this->visit_type->value`
    - `measured_at`: `$this->measured_at->toIso8601String()`
    - `weight_kg`: `(float) $this->weight_kg`
    - `height_cm`: `(float) $this->height_cm`
    - `waist_cm`: `$this->waist_cm === null ? null : (float) $this->waist_cm`
    - `hip_cm`: `$this->hip_cm === null ? null : (float) $this->hip_cm`
    - `neck_cm`: `$this->neck_cm === null ? null : (float) $this->neck_cm`
    - `arm_circumference_cm`: `$this->arm_circumference_cm === null ? null : (float) $this->arm_circumference_cm`
    - `thigh_circumference_cm`: `$this->thigh_circumference_cm === null ? null : (float) $this->thigh_circumference_cm`
    - `skinfolds`: `$this->skinfolds`
    - `resistance_rz_ohm`: `$this->resistance_rz_ohm === null ? null : (float) $this->resistance_rz_ohm`
    - `reactance_xc_ohm`: `$this->reactance_xc_ohm === null ? null : (float) $this->reactance_xc_ohm`
    - `frequency_khz`: `(float) $this->frequency_khz`
    - `fat_mass_kg`: `$this->fat_mass_kg === null ? null : (float) $this->fat_mass_kg`
    - `fat_mass_pct`: `$this->fat_mass_pct === null ? null : (float) $this->fat_mass_pct`
    - `fat_free_mass_kg`: `$this->fat_free_mass_kg === null ? null : (float) $this->fat_free_mass_kg`
    - `fat_free_mass_pct`: `$this->fat_free_mass_pct === null ? null : (float) $this->fat_free_mass_pct`
    - `skeletal_muscle_mass_kg`: `$this->skeletal_muscle_mass_kg === null ? null : (float) $this->skeletal_muscle_mass_kg`
    - `tbw_liters`: `$this->tbw_liters === null ? null : (float) $this->tbw_liters`
    - `tbw_pct`: `$this->tbw_pct === null ? null : (float) $this->tbw_pct`
    - `ecw_liters`: `$this->ecw_liters === null ? null : (float) $this->ecw_liters`
    - `ecw_pct`: `$this->ecw_pct === null ? null : (float) $this->ecw_pct`
    - `icw_liters`: `$this->icw_liters === null ? null : (float) $this->icw_liters`
    - `icw_pct`: `$this->icw_pct === null ? null : (float) $this->icw_pct`
    - `ecw_tbw_ratio`: `$this->ecw_tbw_ratio === null ? null : (float) $this->ecw_tbw_ratio`
    - `phase_angle_deg`: `$this->phase_angle_deg === null ? null : (float) $this->phase_angle_deg`
    - `bcm_kg`: `$this->bcm_kg === null ? null : (float) $this->bcm_kg`
    - `bmi`: `$this->bmi === null ? null : (float) $this->bmi`
    - `whr`: `$this->whr === null ? null : (float) $this->whr`
    - `whtr`: `$this->whtr === null ? null : (float) $this->whtr`
    - `body_density`: `$this->body_density === null ? null : (float) $this->body_density`
    - `skinfold_fat_pct_jp3`: `$this->skinfold_fat_pct_jp3 === null ? null : (float) $this->skinfold_fat_pct_jp3`
    - `skinfold_fat_pct_jp7`: `$this->skinfold_fat_pct_jp7 === null ? null : (float) $this->skinfold_fat_pct_jp7`
    - `skinfold_fat_pct_dw`: `$this->skinfold_fat_pct_dw === null ? null : (float) $this->skinfold_fat_pct_dw`
    - `bmr_mifflin_kcal`: `$this->bmr_mifflin_kcal`
    - `bmr_harris_benedict_kcal`: `$this->bmr_harris_benedict_kcal`
    - `bmr_katch_mcardle_kcal`: `$this->bmr_katch_mcardle_kcal`
    - `tdee_kcal`: `$this->tdee_kcal`
    - `phase_angle_percentile`: `$this->phase_angle_percentile === null ? null : (float) $this->phase_angle_percentile`
    - `hydration_status`: `$this->hydration_status`
    - `derived`: `$this->derived`
    - `practitioner_notes`: `$this->practitioner_notes`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/nutrition/records/{id}`

- **Route Name**: `nutrition.records.show`
- **Action**: `Modules\NutritionPractice\Http\Controllers\RecordController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\NutritionPractice\Http\Resources\RecordResource`
  - `id`: `$this->id`
  - `record_code`: `$this->record_code`
  - `customer_id`: `$this->customer_id`
  - `patient_user_id`: `$this->patient_user_id`
  - `patient_name`: `$this->patient_name`
  - `biological_sex`: `$this->biological_sex->value`
  - `birth_date`: `$this->birth_date->toDateString()`
  - `age`: `$this->birth_date->age`
  - `height_cm`: `(float) $this->height_cm`
  - `activity_level_pal`: `(float) $this->activity_level_pal`
  - `clinical_notes`: `$this->clinical_notes`
  - `allergies_intolerances`: `$this->allergies_intolerances ?? []`
  - `pathological_conditions`: `$this->pathological_conditions ?? []`
  - `physiological_state`: `$this->physiological_state->value`
  - `target_weight_kg`: `$this->target_weight_kg === null ? null : (float) $this->target_weight_kg`
  - `target_kcal`: `$this->target_kcal`
  - `macro_split_target`: `$this->macro_split_target`
  - `practitioner_category`: `$this->practitioner_category->value`
  - `professional_register_number`: `$this->professional_register_number`
  - `informed_consent_at`: `$this->informed_consent_at?->toIso8601String()`
  - `privacy_policy_version`: `$this->privacy_policy_version`
  - `sistema_ts_opt_out`: `$this->sistema_ts_opt_out`
  - `status`: `$this->status->value`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `customer`: `$this->whenLoaded('customer', fn() => $this->customer === null ? null : ['id' => (string) $this->customer->id, 'name' => trim((string) ($this->customer->company_name ?: $this->customer->first_name . ' ' . $this->customer->last_name))])`
  - `active_package`: `$this->whenLoaded('activePackage', fn() => $this->activePackage === null ? null : new PackageResource($this->activePackage))`
  - `latest_measurement`: `$this->whenLoaded('latestMeasurement', fn() => $this->latestMeasurement === null ? null : new MeasurementResource($this->latestMeasurement))`
  - **Nested Resource `Modules\NutritionPractice\Http\Resources\PackageResource`**:
    - `id`: `$this->id`
    - `nutrition_record_id`: `$this->nutrition_record_id`
    - `name`: `$this->name`
    - `follow_up_visits_included`: `$this->follow_up_visits_included`
    - `total_visits_count`: `$this->total_visits_count`
    - `used_visits_count`: `$this->used_visits_count`
    - `remaining_visits_count`: `$this->remaining_visits_count`
    - `total_price`: `(float) $this->total_price`
    - `currency`: `$this->currency`
    - `validity_expires_at`: `$this->validity_expires_at?->toDateString()`
    - `follow_up_interval_days`: `$this->follow_up_interval_days`
    - `next_recommended_visit_date`: `$this->next_recommended_visit_date?->toDateString()`
    - `reminder_channel`: `$this->reminder_channel->value`
    - `reminder_days_before`: `$this->reminder_days_before`
    - `last_reminder_sent_at`: `$this->last_reminder_sent_at?->toIso8601String()`
    - `status`: `$this->status->value`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `record`: `$this->whenLoaded('record', fn() => ['id' => (string) $this->record->id, 'patient_name' => $this->record->patient_name])`
  - **Nested Resource `Modules\NutritionPractice\Http\Resources\MeasurementResource`**:
    - `id`: `$this->id`
    - `nutrition_record_id`: `$this->nutrition_record_id`
    - `care_package_id`: `$this->care_package_id`
    - `visit_type`: `$this->visit_type->value`
    - `measured_at`: `$this->measured_at->toIso8601String()`
    - `weight_kg`: `(float) $this->weight_kg`
    - `height_cm`: `(float) $this->height_cm`
    - `waist_cm`: `$this->waist_cm === null ? null : (float) $this->waist_cm`
    - `hip_cm`: `$this->hip_cm === null ? null : (float) $this->hip_cm`
    - `neck_cm`: `$this->neck_cm === null ? null : (float) $this->neck_cm`
    - `arm_circumference_cm`: `$this->arm_circumference_cm === null ? null : (float) $this->arm_circumference_cm`
    - `thigh_circumference_cm`: `$this->thigh_circumference_cm === null ? null : (float) $this->thigh_circumference_cm`
    - `skinfolds`: `$this->skinfolds`
    - `resistance_rz_ohm`: `$this->resistance_rz_ohm === null ? null : (float) $this->resistance_rz_ohm`
    - `reactance_xc_ohm`: `$this->reactance_xc_ohm === null ? null : (float) $this->reactance_xc_ohm`
    - `frequency_khz`: `(float) $this->frequency_khz`
    - `fat_mass_kg`: `$this->fat_mass_kg === null ? null : (float) $this->fat_mass_kg`
    - `fat_mass_pct`: `$this->fat_mass_pct === null ? null : (float) $this->fat_mass_pct`
    - `fat_free_mass_kg`: `$this->fat_free_mass_kg === null ? null : (float) $this->fat_free_mass_kg`
    - `fat_free_mass_pct`: `$this->fat_free_mass_pct === null ? null : (float) $this->fat_free_mass_pct`
    - `skeletal_muscle_mass_kg`: `$this->skeletal_muscle_mass_kg === null ? null : (float) $this->skeletal_muscle_mass_kg`
    - `tbw_liters`: `$this->tbw_liters === null ? null : (float) $this->tbw_liters`
    - `tbw_pct`: `$this->tbw_pct === null ? null : (float) $this->tbw_pct`
    - `ecw_liters`: `$this->ecw_liters === null ? null : (float) $this->ecw_liters`
    - `ecw_pct`: `$this->ecw_pct === null ? null : (float) $this->ecw_pct`
    - `icw_liters`: `$this->icw_liters === null ? null : (float) $this->icw_liters`
    - `icw_pct`: `$this->icw_pct === null ? null : (float) $this->icw_pct`
    - `ecw_tbw_ratio`: `$this->ecw_tbw_ratio === null ? null : (float) $this->ecw_tbw_ratio`
    - `phase_angle_deg`: `$this->phase_angle_deg === null ? null : (float) $this->phase_angle_deg`
    - `bcm_kg`: `$this->bcm_kg === null ? null : (float) $this->bcm_kg`
    - `bmi`: `$this->bmi === null ? null : (float) $this->bmi`
    - `whr`: `$this->whr === null ? null : (float) $this->whr`
    - `whtr`: `$this->whtr === null ? null : (float) $this->whtr`
    - `body_density`: `$this->body_density === null ? null : (float) $this->body_density`
    - `skinfold_fat_pct_jp3`: `$this->skinfold_fat_pct_jp3 === null ? null : (float) $this->skinfold_fat_pct_jp3`
    - `skinfold_fat_pct_jp7`: `$this->skinfold_fat_pct_jp7 === null ? null : (float) $this->skinfold_fat_pct_jp7`
    - `skinfold_fat_pct_dw`: `$this->skinfold_fat_pct_dw === null ? null : (float) $this->skinfold_fat_pct_dw`
    - `bmr_mifflin_kcal`: `$this->bmr_mifflin_kcal`
    - `bmr_harris_benedict_kcal`: `$this->bmr_harris_benedict_kcal`
    - `bmr_katch_mcardle_kcal`: `$this->bmr_katch_mcardle_kcal`
    - `tdee_kcal`: `$this->tdee_kcal`
    - `phase_angle_percentile`: `$this->phase_angle_percentile === null ? null : (float) $this->phase_angle_percentile`
    - `hydration_status`: `$this->hydration_status`
    - `derived`: `$this->derived`
    - `practitioner_notes`: `$this->practitioner_notes`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['customer', 'activePackage', 'latestMeasurement']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/nutrition/records/{id}`

- **Route Name**: `nutrition.records.update`
- **Action**: `Modules\NutritionPractice\Http\Controllers\RecordController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\NutritionPractice\Http\Requests\SaveRecordRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `record_code`: `[$this->isMethod('POST') ? 'nullable' : 'prohibited', 'string', 'max:40', Rule::unique('nutrition_records', 'record_code')->where('tenant_id', $this->tenantId())]`
    - `customer_id`: `['nullable', 'uuid', $this->inTenant('contacts')]`
    - `patient_user_id`: `['nullable', 'uuid', Rule::exists('users', 'id')]`
    - `patient_name`: `[$required, 'string', 'max:160']`
    - `biological_sex`: `[$required, Rule::enum(BiologicalSex::class)]`
    - `birth_date`: `[$required, 'date', 'before:today', 'after:1900-01-01']`
    - `height_cm`: `[$required, 'numeric', 'min:40', 'max:250']`
    - `activity_level_pal`: `['nullable', 'numeric', 'min:1', 'max:2.5']`
    - `clinical_notes`: `['nullable', 'string', 'max:10000']`
    - `allergies_intolerances`: `['nullable', 'array', 'max:50']`
    - `allergies_intolerances.*`: `['string', 'max:80']`
    - `pathological_conditions`: `['nullable', 'array', 'max:50']`
    - `pathological_conditions.*`: `['string', 'max:80']`
    - `physiological_state`: `['nullable', Rule::enum(PhysiologicalState::class)]`
    - `target_weight_kg`: `['nullable', 'numeric', 'min:20', 'max:400']`
    - `target_kcal`: `['nullable', 'integer', 'min:500', 'max:8000']`
    - `macro_split_target`: `['nullable', 'array']`
    - `macro_split_target.proteins_pct`: `['required_with:macro_split_target', 'numeric', 'min:0', 'max:100']`
    - `macro_split_target.carbs_pct`: `['required_with:macro_split_target', 'numeric', 'min:0', 'max:100']`
    - `macro_split_target.fats_pct`: `['required_with:macro_split_target', 'numeric', 'min:0', 'max:100']`
    - `practitioner_category`: `[$required, Rule::enum(PractitionerCategory::class)]`
    - `professional_register_number`: `['nullable', 'string', 'max:60']`
    - `informed_consent_at`: `['nullable', 'date']`
    - `privacy_policy_version`: `['nullable', 'string', 'max:20']`
    - `sistema_ts_opt_out`: `['nullable', 'boolean']`
    - `status`: `['sometimes', Rule::enum(RecordStatus::class)]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\NutritionPractice\Http\Resources\RecordResource`
  - `id`: `$this->id`
  - `record_code`: `$this->record_code`
  - `customer_id`: `$this->customer_id`
  - `patient_user_id`: `$this->patient_user_id`
  - `patient_name`: `$this->patient_name`
  - `biological_sex`: `$this->biological_sex->value`
  - `birth_date`: `$this->birth_date->toDateString()`
  - `age`: `$this->birth_date->age`
  - `height_cm`: `(float) $this->height_cm`
  - `activity_level_pal`: `(float) $this->activity_level_pal`
  - `clinical_notes`: `$this->clinical_notes`
  - `allergies_intolerances`: `$this->allergies_intolerances ?? []`
  - `pathological_conditions`: `$this->pathological_conditions ?? []`
  - `physiological_state`: `$this->physiological_state->value`
  - `target_weight_kg`: `$this->target_weight_kg === null ? null : (float) $this->target_weight_kg`
  - `target_kcal`: `$this->target_kcal`
  - `macro_split_target`: `$this->macro_split_target`
  - `practitioner_category`: `$this->practitioner_category->value`
  - `professional_register_number`: `$this->professional_register_number`
  - `informed_consent_at`: `$this->informed_consent_at?->toIso8601String()`
  - `privacy_policy_version`: `$this->privacy_policy_version`
  - `sistema_ts_opt_out`: `$this->sistema_ts_opt_out`
  - `status`: `$this->status->value`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `customer`: `$this->whenLoaded('customer', fn() => $this->customer === null ? null : ['id' => (string) $this->customer->id, 'name' => trim((string) ($this->customer->company_name ?: $this->customer->first_name . ' ' . $this->customer->last_name))])`
  - `active_package`: `$this->whenLoaded('activePackage', fn() => $this->activePackage === null ? null : new PackageResource($this->activePackage))`
  - `latest_measurement`: `$this->whenLoaded('latestMeasurement', fn() => $this->latestMeasurement === null ? null : new MeasurementResource($this->latestMeasurement))`
  - **Nested Resource `Modules\NutritionPractice\Http\Resources\PackageResource`**:
    - `id`: `$this->id`
    - `nutrition_record_id`: `$this->nutrition_record_id`
    - `name`: `$this->name`
    - `follow_up_visits_included`: `$this->follow_up_visits_included`
    - `total_visits_count`: `$this->total_visits_count`
    - `used_visits_count`: `$this->used_visits_count`
    - `remaining_visits_count`: `$this->remaining_visits_count`
    - `total_price`: `(float) $this->total_price`
    - `currency`: `$this->currency`
    - `validity_expires_at`: `$this->validity_expires_at?->toDateString()`
    - `follow_up_interval_days`: `$this->follow_up_interval_days`
    - `next_recommended_visit_date`: `$this->next_recommended_visit_date?->toDateString()`
    - `reminder_channel`: `$this->reminder_channel->value`
    - `reminder_days_before`: `$this->reminder_days_before`
    - `last_reminder_sent_at`: `$this->last_reminder_sent_at?->toIso8601String()`
    - `status`: `$this->status->value`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `record`: `$this->whenLoaded('record', fn() => ['id' => (string) $this->record->id, 'patient_name' => $this->record->patient_name])`
  - **Nested Resource `Modules\NutritionPractice\Http\Resources\MeasurementResource`**:
    - `id`: `$this->id`
    - `nutrition_record_id`: `$this->nutrition_record_id`
    - `care_package_id`: `$this->care_package_id`
    - `visit_type`: `$this->visit_type->value`
    - `measured_at`: `$this->measured_at->toIso8601String()`
    - `weight_kg`: `(float) $this->weight_kg`
    - `height_cm`: `(float) $this->height_cm`
    - `waist_cm`: `$this->waist_cm === null ? null : (float) $this->waist_cm`
    - `hip_cm`: `$this->hip_cm === null ? null : (float) $this->hip_cm`
    - `neck_cm`: `$this->neck_cm === null ? null : (float) $this->neck_cm`
    - `arm_circumference_cm`: `$this->arm_circumference_cm === null ? null : (float) $this->arm_circumference_cm`
    - `thigh_circumference_cm`: `$this->thigh_circumference_cm === null ? null : (float) $this->thigh_circumference_cm`
    - `skinfolds`: `$this->skinfolds`
    - `resistance_rz_ohm`: `$this->resistance_rz_ohm === null ? null : (float) $this->resistance_rz_ohm`
    - `reactance_xc_ohm`: `$this->reactance_xc_ohm === null ? null : (float) $this->reactance_xc_ohm`
    - `frequency_khz`: `(float) $this->frequency_khz`
    - `fat_mass_kg`: `$this->fat_mass_kg === null ? null : (float) $this->fat_mass_kg`
    - `fat_mass_pct`: `$this->fat_mass_pct === null ? null : (float) $this->fat_mass_pct`
    - `fat_free_mass_kg`: `$this->fat_free_mass_kg === null ? null : (float) $this->fat_free_mass_kg`
    - `fat_free_mass_pct`: `$this->fat_free_mass_pct === null ? null : (float) $this->fat_free_mass_pct`
    - `skeletal_muscle_mass_kg`: `$this->skeletal_muscle_mass_kg === null ? null : (float) $this->skeletal_muscle_mass_kg`
    - `tbw_liters`: `$this->tbw_liters === null ? null : (float) $this->tbw_liters`
    - `tbw_pct`: `$this->tbw_pct === null ? null : (float) $this->tbw_pct`
    - `ecw_liters`: `$this->ecw_liters === null ? null : (float) $this->ecw_liters`
    - `ecw_pct`: `$this->ecw_pct === null ? null : (float) $this->ecw_pct`
    - `icw_liters`: `$this->icw_liters === null ? null : (float) $this->icw_liters`
    - `icw_pct`: `$this->icw_pct === null ? null : (float) $this->icw_pct`
    - `ecw_tbw_ratio`: `$this->ecw_tbw_ratio === null ? null : (float) $this->ecw_tbw_ratio`
    - `phase_angle_deg`: `$this->phase_angle_deg === null ? null : (float) $this->phase_angle_deg`
    - `bcm_kg`: `$this->bcm_kg === null ? null : (float) $this->bcm_kg`
    - `bmi`: `$this->bmi === null ? null : (float) $this->bmi`
    - `whr`: `$this->whr === null ? null : (float) $this->whr`
    - `whtr`: `$this->whtr === null ? null : (float) $this->whtr`
    - `body_density`: `$this->body_density === null ? null : (float) $this->body_density`
    - `skinfold_fat_pct_jp3`: `$this->skinfold_fat_pct_jp3 === null ? null : (float) $this->skinfold_fat_pct_jp3`
    - `skinfold_fat_pct_jp7`: `$this->skinfold_fat_pct_jp7 === null ? null : (float) $this->skinfold_fat_pct_jp7`
    - `skinfold_fat_pct_dw`: `$this->skinfold_fat_pct_dw === null ? null : (float) $this->skinfold_fat_pct_dw`
    - `bmr_mifflin_kcal`: `$this->bmr_mifflin_kcal`
    - `bmr_harris_benedict_kcal`: `$this->bmr_harris_benedict_kcal`
    - `bmr_katch_mcardle_kcal`: `$this->bmr_katch_mcardle_kcal`
    - `tdee_kcal`: `$this->tdee_kcal`
    - `phase_angle_percentile`: `$this->phase_angle_percentile === null ? null : (float) $this->phase_angle_percentile`
    - `hydration_status`: `$this->hydration_status`
    - `derived`: `$this->derived`
    - `practitioner_notes`: `$this->practitioner_notes`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/nutrition/records/{id}/archive`

- **Route Name**: `nutrition.records.archive`
- **Action**: `Modules\NutritionPractice\Http\Controllers\RecordController@archive`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\NutritionPractice\Http\Resources\RecordResource`
  - `id`: `$this->id`
  - `record_code`: `$this->record_code`
  - `customer_id`: `$this->customer_id`
  - `patient_user_id`: `$this->patient_user_id`
  - `patient_name`: `$this->patient_name`
  - `biological_sex`: `$this->biological_sex->value`
  - `birth_date`: `$this->birth_date->toDateString()`
  - `age`: `$this->birth_date->age`
  - `height_cm`: `(float) $this->height_cm`
  - `activity_level_pal`: `(float) $this->activity_level_pal`
  - `clinical_notes`: `$this->clinical_notes`
  - `allergies_intolerances`: `$this->allergies_intolerances ?? []`
  - `pathological_conditions`: `$this->pathological_conditions ?? []`
  - `physiological_state`: `$this->physiological_state->value`
  - `target_weight_kg`: `$this->target_weight_kg === null ? null : (float) $this->target_weight_kg`
  - `target_kcal`: `$this->target_kcal`
  - `macro_split_target`: `$this->macro_split_target`
  - `practitioner_category`: `$this->practitioner_category->value`
  - `professional_register_number`: `$this->professional_register_number`
  - `informed_consent_at`: `$this->informed_consent_at?->toIso8601String()`
  - `privacy_policy_version`: `$this->privacy_policy_version`
  - `sistema_ts_opt_out`: `$this->sistema_ts_opt_out`
  - `status`: `$this->status->value`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `customer`: `$this->whenLoaded('customer', fn() => $this->customer === null ? null : ['id' => (string) $this->customer->id, 'name' => trim((string) ($this->customer->company_name ?: $this->customer->first_name . ' ' . $this->customer->last_name))])`
  - `active_package`: `$this->whenLoaded('activePackage', fn() => $this->activePackage === null ? null : new PackageResource($this->activePackage))`
  - `latest_measurement`: `$this->whenLoaded('latestMeasurement', fn() => $this->latestMeasurement === null ? null : new MeasurementResource($this->latestMeasurement))`
  - **Nested Resource `Modules\NutritionPractice\Http\Resources\PackageResource`**:
    - `id`: `$this->id`
    - `nutrition_record_id`: `$this->nutrition_record_id`
    - `name`: `$this->name`
    - `follow_up_visits_included`: `$this->follow_up_visits_included`
    - `total_visits_count`: `$this->total_visits_count`
    - `used_visits_count`: `$this->used_visits_count`
    - `remaining_visits_count`: `$this->remaining_visits_count`
    - `total_price`: `(float) $this->total_price`
    - `currency`: `$this->currency`
    - `validity_expires_at`: `$this->validity_expires_at?->toDateString()`
    - `follow_up_interval_days`: `$this->follow_up_interval_days`
    - `next_recommended_visit_date`: `$this->next_recommended_visit_date?->toDateString()`
    - `reminder_channel`: `$this->reminder_channel->value`
    - `reminder_days_before`: `$this->reminder_days_before`
    - `last_reminder_sent_at`: `$this->last_reminder_sent_at?->toIso8601String()`
    - `status`: `$this->status->value`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `record`: `$this->whenLoaded('record', fn() => ['id' => (string) $this->record->id, 'patient_name' => $this->record->patient_name])`
  - **Nested Resource `Modules\NutritionPractice\Http\Resources\MeasurementResource`**:
    - `id`: `$this->id`
    - `nutrition_record_id`: `$this->nutrition_record_id`
    - `care_package_id`: `$this->care_package_id`
    - `visit_type`: `$this->visit_type->value`
    - `measured_at`: `$this->measured_at->toIso8601String()`
    - `weight_kg`: `(float) $this->weight_kg`
    - `height_cm`: `(float) $this->height_cm`
    - `waist_cm`: `$this->waist_cm === null ? null : (float) $this->waist_cm`
    - `hip_cm`: `$this->hip_cm === null ? null : (float) $this->hip_cm`
    - `neck_cm`: `$this->neck_cm === null ? null : (float) $this->neck_cm`
    - `arm_circumference_cm`: `$this->arm_circumference_cm === null ? null : (float) $this->arm_circumference_cm`
    - `thigh_circumference_cm`: `$this->thigh_circumference_cm === null ? null : (float) $this->thigh_circumference_cm`
    - `skinfolds`: `$this->skinfolds`
    - `resistance_rz_ohm`: `$this->resistance_rz_ohm === null ? null : (float) $this->resistance_rz_ohm`
    - `reactance_xc_ohm`: `$this->reactance_xc_ohm === null ? null : (float) $this->reactance_xc_ohm`
    - `frequency_khz`: `(float) $this->frequency_khz`
    - `fat_mass_kg`: `$this->fat_mass_kg === null ? null : (float) $this->fat_mass_kg`
    - `fat_mass_pct`: `$this->fat_mass_pct === null ? null : (float) $this->fat_mass_pct`
    - `fat_free_mass_kg`: `$this->fat_free_mass_kg === null ? null : (float) $this->fat_free_mass_kg`
    - `fat_free_mass_pct`: `$this->fat_free_mass_pct === null ? null : (float) $this->fat_free_mass_pct`
    - `skeletal_muscle_mass_kg`: `$this->skeletal_muscle_mass_kg === null ? null : (float) $this->skeletal_muscle_mass_kg`
    - `tbw_liters`: `$this->tbw_liters === null ? null : (float) $this->tbw_liters`
    - `tbw_pct`: `$this->tbw_pct === null ? null : (float) $this->tbw_pct`
    - `ecw_liters`: `$this->ecw_liters === null ? null : (float) $this->ecw_liters`
    - `ecw_pct`: `$this->ecw_pct === null ? null : (float) $this->ecw_pct`
    - `icw_liters`: `$this->icw_liters === null ? null : (float) $this->icw_liters`
    - `icw_pct`: `$this->icw_pct === null ? null : (float) $this->icw_pct`
    - `ecw_tbw_ratio`: `$this->ecw_tbw_ratio === null ? null : (float) $this->ecw_tbw_ratio`
    - `phase_angle_deg`: `$this->phase_angle_deg === null ? null : (float) $this->phase_angle_deg`
    - `bcm_kg`: `$this->bcm_kg === null ? null : (float) $this->bcm_kg`
    - `bmi`: `$this->bmi === null ? null : (float) $this->bmi`
    - `whr`: `$this->whr === null ? null : (float) $this->whr`
    - `whtr`: `$this->whtr === null ? null : (float) $this->whtr`
    - `body_density`: `$this->body_density === null ? null : (float) $this->body_density`
    - `skinfold_fat_pct_jp3`: `$this->skinfold_fat_pct_jp3 === null ? null : (float) $this->skinfold_fat_pct_jp3`
    - `skinfold_fat_pct_jp7`: `$this->skinfold_fat_pct_jp7 === null ? null : (float) $this->skinfold_fat_pct_jp7`
    - `skinfold_fat_pct_dw`: `$this->skinfold_fat_pct_dw === null ? null : (float) $this->skinfold_fat_pct_dw`
    - `bmr_mifflin_kcal`: `$this->bmr_mifflin_kcal`
    - `bmr_harris_benedict_kcal`: `$this->bmr_harris_benedict_kcal`
    - `bmr_katch_mcardle_kcal`: `$this->bmr_katch_mcardle_kcal`
    - `tdee_kcal`: `$this->tdee_kcal`
    - `phase_angle_percentile`: `$this->phase_angle_percentile === null ? null : (float) $this->phase_angle_percentile`
    - `hydration_status`: `$this->hydration_status`
    - `derived`: `$this->derived`
    - `practitioner_notes`: `$this->practitioner_notes`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/nutrition/records/{id}/billing/documents`

- **Route Name**: `nutrition.billing.documents`
- **Action**: `Modules\NutritionPractice\Http\Controllers\BillingController@documents`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\NutritionPractice\Http\Resources\BillingDocumentResource`
  - `id`: `$this->id`
  - `nutrition_record_id`: `$this->nutrition_record_id`
  - `care_package_id`: `$this->care_package_id`
  - `kind`: `$this->kind->value`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `service_kind`: `$this->service_kind?->value`
  - `currency`: `$this->currency`
  - `net_amount`: `(float) $this->net_amount`
  - `social_security_amount`: `(float) $this->social_security_amount`
  - `vat_amount`: `(float) $this->vat_amount`
  - `stamp_duty_amount`: `(float) $this->stamp_duty_amount`
  - `total_amount`: `(float) $this->total_amount`
  - `breakdown`: `$this->breakdown`
  - `invoice_id`: `$this->invoice_id`
  - `health_expense_id`: `$this->health_expense_id`
  - `transmission_status`: `$this->transmission_status->value`
  - `transmission_protocol`: `$this->transmission_protocol`
  - `payment_traceable`: `$this->payment_traceable`
  - `has_xml`: `$this->xml_payload !== null`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/nutrition/records/{id}/billing/invoice`

- **Route Name**: `nutrition.billing.invoice`
- **Action**: `Modules\NutritionPractice\Http\Controllers\BillingController@invoice`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\NutritionPractice\Http\Requests\BillingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `care_package_id`: `['nullable', 'uuid', $this->inTenant('nutrition_care_packages')]`
    - `service_kind`: `['nullable', Rule::enum(ServiceKind::class)]`
    - `payment_traceable`: `['nullable', 'boolean']`
    - `lines`: `['nullable', 'array', 'max:50']`
    - `lines.*.description`: `['required', 'string', 'max:255']`
    - `lines.*.amount`: `['required', 'numeric', 'min:0.01', 'max:1000000']`
    - `services`: `['nullable', 'array', 'max:50']`
    - `services.*.code`: `['required', 'string', Rule::in(array_keys((array) config('nutrition_practice.switzerland.tariff_590')))]`
    - `services.*.units`: `['nullable', 'integer', 'min:1', 'max:200']`
    - `services.*.quantity`: `['nullable', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\NutritionPractice\Http\Resources\BillingDocumentResource`
  - `id`: `$this->id`
  - `nutrition_record_id`: `$this->nutrition_record_id`
  - `care_package_id`: `$this->care_package_id`
  - `kind`: `$this->kind->value`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `service_kind`: `$this->service_kind?->value`
  - `currency`: `$this->currency`
  - `net_amount`: `(float) $this->net_amount`
  - `social_security_amount`: `(float) $this->social_security_amount`
  - `vat_amount`: `(float) $this->vat_amount`
  - `stamp_duty_amount`: `(float) $this->stamp_duty_amount`
  - `total_amount`: `(float) $this->total_amount`
  - `breakdown`: `$this->breakdown`
  - `invoice_id`: `$this->invoice_id`
  - `health_expense_id`: `$this->health_expense_id`
  - `transmission_status`: `$this->transmission_status->value`
  - `transmission_protocol`: `$this->transmission_protocol`
  - `payment_traceable`: `$this->payment_traceable`
  - `has_xml`: `$this->xml_payload !== null`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/nutrition/records/{id}/billing/preview`

- **Route Name**: `nutrition.billing.preview`
- **Action**: `Modules\NutritionPractice\Http\Controllers\BillingController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\NutritionPractice\Http\Requests\BillingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `care_package_id`: `['nullable', 'uuid', $this->inTenant('nutrition_care_packages')]`
    - `service_kind`: `['nullable', Rule::enum(ServiceKind::class)]`
    - `payment_traceable`: `['nullable', 'boolean']`
    - `lines`: `['nullable', 'array', 'max:50']`
    - `lines.*.description`: `['required', 'string', 'max:255']`
    - `lines.*.amount`: `['required', 'numeric', 'min:0.01', 'max:1000000']`
    - `services`: `['nullable', 'array', 'max:50']`
    - `services.*.code`: `['required', 'string', Rule::in(array_keys((array) config('nutrition_practice.switzerland.tariff_590')))]`
    - `services.*.units`: `['nullable', 'integer', 'min:1', 'max:200']`
    - `services.*.quantity`: `['nullable', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($service->preview($id, $request->validated()), $this->message('billing_previewed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/nutrition/records/{id}/diary`

- **Route Name**: `nutrition.diary.index`
- **Action**: `Modules\NutritionPractice\Http\Controllers\DiaryController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Paginazione**: `page`, `per_page` (default 25, max 200).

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

### `GET|HEAD /api/v1/nutrition/records/{id}/diary/summary`

- **Route Name**: `nutrition.diary.summary`
- **Action**: `Modules\NutritionPractice\Http\Controllers\DiaryController@summary`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($service->summary($id, is_string($from) && $from !== '' ? $from : null, is_string($to) && $to !== '' ? $to : null), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/nutrition/records/{id}/meal-plans`

- **Route Name**: `nutrition.meal-plans.index`
- **Action**: `Modules\NutritionPractice\Http\Controllers\MealPlanController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Paginazione**: `page`, `per_page` (default 25, max 200).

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

### `POST /api/v1/nutrition/records/{id}/meal-plans`

- **Route Name**: `nutrition.meal-plans.store`
- **Action**: `Modules\NutritionPractice\Http\Controllers\MealPlanController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\NutritionPractice\Http\Requests\SaveMealPlanRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `title`: `[$required, 'string', 'max:160']`
    - `start_date`: `[$required, 'date']`
    - `end_date`: `['nullable', 'date', 'after_or_equal:start_date']`
    - `daily_kcal_target`: `['nullable', 'integer', 'min:500', 'max:8000']`
    - `macros_target`: `['nullable', 'array']`
    - `macros_target.proteins_pct`: `['required_with:macros_target', 'numeric', 'min:0', 'max:100']`
    - `macros_target.carbs_pct`: `['required_with:macros_target', 'numeric', 'min:0', 'max:100']`
    - `macros_target.fats_pct`: `['required_with:macros_target', 'numeric', 'min:0', 'max:100']`
    - `hydration_target_ml`: `['nullable', 'integer', 'min:0', 'max:10000']`
    - `daily_water_reminder_interval_min`: `['nullable', 'integer', 'min:15', 'max:480']`
    - `items`: `['sometimes', 'array', 'max:400']`
    - `items.*.day_of_week`: `['required', 'integer', 'min:1', 'max:7']`
    - `items.*.meal_slot`: `['required', Rule::enum(MealSlot::class)]`
    - `items.*.food_reference_id`: `['nullable', 'uuid', $this->foodReference()]`
    - `items.*.food_name`: `['required_without:items.*.food_reference_id', 'nullable', 'string', 'max:160']`
    - `items.*.food_category`: `['required_without:items.*.food_reference_id', 'nullable', Rule::enum(FoodCategory::class)]`
    - `items.*.quantity_grams`: `['required', 'numeric', 'min:0.1', 'max:5000']`
    - `items.*.kcal`: `['required_without:items.*.food_reference_id', 'nullable', 'numeric', 'min:0', 'max:5000']`
    - `items.*.proteins_g`: `['nullable', 'numeric', 'min:0', 'max:1000']`
    - `items.*.carbs_g`: `['nullable', 'numeric', 'min:0', 'max:1000']`
    - `items.*.fats_g`: `['nullable', 'numeric', 'min:0', 'max:1000']`
    - `items.*.fiber_g`: `['nullable', 'numeric', 'min:0', 'max:500']`
    - `items.*.preparation_notes`: `['nullable', 'string', 'max:2000']`
    - `items.*.allowed_substitutions`: `['nullable', 'array', 'max:10']`
    - `items.*.allowed_substitutions.*.food_reference_id`: `['nullable', 'uuid', $this->foodReference()]`
    - `items.*.allowed_substitutions.*.food_name`: `['required_without:items.*.allowed_substitutions.*.food_reference_id', 'nullable', 'string', 'max:160']`
    - `items.*.allowed_substitutions.*.basis`: `['nullable', Rule::in(['kcal', 'macro'])]`
    - `items.*.allowed_substitutions.*.grams`: `['required_without:items.*.allowed_substitutions.*.food_reference_id', 'nullable', 'numeric', 'min:0.1', 'max:5000']`
    - `items.*.allowed_substitutions.*.factor`: `['nullable', 'numeric', 'min:0', 'max:100']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\NutritionPractice\Http\Resources\MealPlanResource`
  - `id`: `$this->id`
  - `nutrition_record_id`: `$this->nutrition_record_id`
  - `title`: `$this->title`
  - `start_date`: `$this->start_date->toDateString()`
  - `end_date`: `$this->end_date?->toDateString()`
  - `daily_kcal_target`: `$this->daily_kcal_target`
  - `macros_target`: `$this->macros_target`
  - `hydration_target_ml`: `$this->hydration_target_ml`
  - `daily_water_reminder_interval_min`: `$this->daily_water_reminder_interval_min`
  - `published_to_app_at`: `$this->published_to_app_at?->toIso8601String()`
  - `app_sync_version`: `$this->app_sync_version`
  - `status`: `$this->status->value`
  - `out_of_sync`: `$this->published_to_app_at !== null && $this->updated_at !== null && $this->updated_at->gt($this->published_to_app_at)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `items`: `MealPlanItemResource::collection($this->whenLoaded('items'))`
  - `shopping_list`: `$this->whenLoaded('shoppingList', fn() => $this->shoppingList === null ? null : new ShoppingListResource($this->shoppingList))`
  - **Nested Resource `Modules\NutritionPractice\Http\Resources\MealPlanItemResource`**:
    - `id`: `$this->id`
    - `meal_plan_id`: `$this->meal_plan_id`
    - `food_reference_id`: `$this->food_reference_id`
    - `day_of_week`: `$this->day_of_week`
    - `meal_slot`: `$this->meal_slot->value`
    - `food_name`: `$this->food_name`
    - `food_category`: `$this->food_category->value`
    - `quantity_grams`: `(float) $this->quantity_grams`
    - `kcal`: `(float) $this->kcal`
    - `proteins_g`: `(float) $this->proteins_g`
    - `carbs_g`: `(float) $this->carbs_g`
    - `fats_g`: `(float) $this->fats_g`
    - `fiber_g`: `(float) $this->fiber_g`
    - `preparation_notes`: `$this->preparation_notes`
    - `allowed_substitutions`: `$this->allowed_substitutions ?? []`
    - `sort_order`: `$this->sort_order`
  - **Nested Resource `Modules\NutritionPractice\Http\Resources\ShoppingListResource`**:
    - `id`: `$this->id`
    - `meal_plan_id`: `$this->meal_plan_id`
    - `pantry_exclusions`: `$this->pantry_exclusions ?? []`
    - `items`: `$this->items`
    - `total_weight_grams`: `(float) $this->total_weight_grams`
    - `total_units`: `$this->total_units`
    - `generated_at`: `$this->generated_at->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/nutrition/records/{id}/measurements`

- **Route Name**: `nutrition.measurements.index`
- **Action**: `Modules\NutritionPractice\Http\Controllers\MeasurementController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Paginazione**: `page`, `per_page` (default 25, max 200).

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

### `POST /api/v1/nutrition/records/{id}/measurements`

- **Route Name**: `nutrition.measurements.store`
- **Action**: `Modules\NutritionPractice\Http\Controllers\MeasurementController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\NutritionPractice\Http\Requests\MeasurementRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `care_package_id`: `['nullable', 'uuid', $this->inTenant('nutrition_care_packages')]`
    - `visit_type`: `['nullable', Rule::enum(VisitType::class)]`
    - `measured_at`: `['nullable', 'date']`
    - `next_visit_date`: `['nullable', 'date']`
    - `weight_kg`: `['required', 'numeric', 'min:20', 'max:500']`
    - `height_cm`: `['nullable', 'numeric', 'min:40', 'max:250']`
    - `waist_cm`: `['nullable', 'numeric', 'min:30', 'max:300']`
    - `hip_cm`: `['nullable', 'numeric', 'min:30', 'max:300']`
    - `neck_cm`: `['nullable', 'numeric', 'min:15', 'max:80']`
    - `arm_circumference_cm`: `['nullable', 'numeric', 'min:10', 'max:100']`
    - `thigh_circumference_cm`: `['nullable', 'numeric', 'min:20', 'max:150']`
    - `skinfolds`: `['nullable', 'array']`
    - `skinfolds.triceps`: `['nullable', 'numeric', 'min:1', 'max:80']`
    - `skinfolds.biceps`: `['nullable', 'numeric', 'min:1', 'max:80']`
    - `skinfolds.subscapular`: `['nullable', 'numeric', 'min:1', 'max:80']`
    - `skinfolds.suprailiac`: `['nullable', 'numeric', 'min:1', 'max:80']`
    - `skinfolds.abdominal`: `['nullable', 'numeric', 'min:1', 'max:80']`
    - `skinfolds.thigh`: `['nullable', 'numeric', 'min:1', 'max:80']`
    - `skinfolds.calf`: `['nullable', 'numeric', 'min:1', 'max:80']`
    - `skinfolds.chest`: `['nullable', 'numeric', 'min:1', 'max:80']`
    - `skinfolds.midaxillary`: `['nullable', 'numeric', 'min:1', 'max:80']`
    - `resistance_rz_ohm`: `['nullable', 'numeric', 'min:50', 'max:1500']`
    - `reactance_xc_ohm`: `['nullable', 'numeric', 'min:1', 'max:300']`
    - `frequency_khz`: `['nullable', 'numeric', 'min:1', 'max:1000']`
    - `fat_mass_kg`: `['nullable', 'numeric', 'min:0', 'max:400']`
    - `fat_mass_pct`: `['nullable', 'numeric', 'min:0', 'max:80']`
    - `fat_free_mass_kg`: `['nullable', 'numeric', 'min:0', 'max:400']`
    - `fat_free_mass_pct`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `skeletal_muscle_mass_kg`: `['nullable', 'numeric', 'min:0', 'max:200']`
    - `tbw_liters`: `['nullable', 'numeric', 'min:0', 'max:200']`
    - `tbw_pct`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `ecw_liters`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `ecw_pct`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `icw_liters`: `['nullable', 'numeric', 'min:0', 'max:150']`
    - `icw_pct`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `ecw_tbw_ratio`: `['nullable', 'numeric', 'min:0.1', 'max:1']`
    - `phase_angle_deg`: `['nullable', 'numeric', 'min:1', 'max:20']`
    - `bcm_kg`: `['nullable', 'numeric', 'min:0', 'max:200']`
    - `practitioner_notes`: `['nullable', 'string', 'max:10000']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\NutritionPractice\Http\Resources\MeasurementResource`
  - `id`: `$this->id`
  - `nutrition_record_id`: `$this->nutrition_record_id`
  - `care_package_id`: `$this->care_package_id`
  - `visit_type`: `$this->visit_type->value`
  - `measured_at`: `$this->measured_at->toIso8601String()`
  - `weight_kg`: `(float) $this->weight_kg`
  - `height_cm`: `(float) $this->height_cm`
  - `waist_cm`: `$this->waist_cm === null ? null : (float) $this->waist_cm`
  - `hip_cm`: `$this->hip_cm === null ? null : (float) $this->hip_cm`
  - `neck_cm`: `$this->neck_cm === null ? null : (float) $this->neck_cm`
  - `arm_circumference_cm`: `$this->arm_circumference_cm === null ? null : (float) $this->arm_circumference_cm`
  - `thigh_circumference_cm`: `$this->thigh_circumference_cm === null ? null : (float) $this->thigh_circumference_cm`
  - `skinfolds`: `$this->skinfolds`
  - `resistance_rz_ohm`: `$this->resistance_rz_ohm === null ? null : (float) $this->resistance_rz_ohm`
  - `reactance_xc_ohm`: `$this->reactance_xc_ohm === null ? null : (float) $this->reactance_xc_ohm`
  - `frequency_khz`: `(float) $this->frequency_khz`
  - `fat_mass_kg`: `$this->fat_mass_kg === null ? null : (float) $this->fat_mass_kg`
  - `fat_mass_pct`: `$this->fat_mass_pct === null ? null : (float) $this->fat_mass_pct`
  - `fat_free_mass_kg`: `$this->fat_free_mass_kg === null ? null : (float) $this->fat_free_mass_kg`
  - `fat_free_mass_pct`: `$this->fat_free_mass_pct === null ? null : (float) $this->fat_free_mass_pct`
  - `skeletal_muscle_mass_kg`: `$this->skeletal_muscle_mass_kg === null ? null : (float) $this->skeletal_muscle_mass_kg`
  - `tbw_liters`: `$this->tbw_liters === null ? null : (float) $this->tbw_liters`
  - `tbw_pct`: `$this->tbw_pct === null ? null : (float) $this->tbw_pct`
  - `ecw_liters`: `$this->ecw_liters === null ? null : (float) $this->ecw_liters`
  - `ecw_pct`: `$this->ecw_pct === null ? null : (float) $this->ecw_pct`
  - `icw_liters`: `$this->icw_liters === null ? null : (float) $this->icw_liters`
  - `icw_pct`: `$this->icw_pct === null ? null : (float) $this->icw_pct`
  - `ecw_tbw_ratio`: `$this->ecw_tbw_ratio === null ? null : (float) $this->ecw_tbw_ratio`
  - `phase_angle_deg`: `$this->phase_angle_deg === null ? null : (float) $this->phase_angle_deg`
  - `bcm_kg`: `$this->bcm_kg === null ? null : (float) $this->bcm_kg`
  - `bmi`: `$this->bmi === null ? null : (float) $this->bmi`
  - `whr`: `$this->whr === null ? null : (float) $this->whr`
  - `whtr`: `$this->whtr === null ? null : (float) $this->whtr`
  - `body_density`: `$this->body_density === null ? null : (float) $this->body_density`
  - `skinfold_fat_pct_jp3`: `$this->skinfold_fat_pct_jp3 === null ? null : (float) $this->skinfold_fat_pct_jp3`
  - `skinfold_fat_pct_jp7`: `$this->skinfold_fat_pct_jp7 === null ? null : (float) $this->skinfold_fat_pct_jp7`
  - `skinfold_fat_pct_dw`: `$this->skinfold_fat_pct_dw === null ? null : (float) $this->skinfold_fat_pct_dw`
  - `bmr_mifflin_kcal`: `$this->bmr_mifflin_kcal`
  - `bmr_harris_benedict_kcal`: `$this->bmr_harris_benedict_kcal`
  - `bmr_katch_mcardle_kcal`: `$this->bmr_katch_mcardle_kcal`
  - `tdee_kcal`: `$this->tdee_kcal`
  - `phase_angle_percentile`: `$this->phase_angle_percentile === null ? null : (float) $this->phase_angle_percentile`
  - `hydration_status`: `$this->hydration_status`
  - `derived`: `$this->derived`
  - `practitioner_notes`: `$this->practitioner_notes`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/nutrition/records/{id}/measurements/compare`

- **Route Name**: `nutrition.measurements.compare`
- **Action**: `Modules\NutritionPractice\Http\Controllers\MeasurementController@compare`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($service->compare($id, is_string($current) ? $current : null, is_string($previous) ? $previous : null), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/nutrition/records/{id}/measurements/preview`

- **Route Name**: `nutrition.measurements.preview`
- **Action**: `Modules\NutritionPractice\Http\Controllers\MeasurementController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\NutritionPractice\Http\Requests\MeasurementRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `care_package_id`: `['nullable', 'uuid', $this->inTenant('nutrition_care_packages')]`
    - `visit_type`: `['nullable', Rule::enum(VisitType::class)]`
    - `measured_at`: `['nullable', 'date']`
    - `next_visit_date`: `['nullable', 'date']`
    - `weight_kg`: `['required', 'numeric', 'min:20', 'max:500']`
    - `height_cm`: `['nullable', 'numeric', 'min:40', 'max:250']`
    - `waist_cm`: `['nullable', 'numeric', 'min:30', 'max:300']`
    - `hip_cm`: `['nullable', 'numeric', 'min:30', 'max:300']`
    - `neck_cm`: `['nullable', 'numeric', 'min:15', 'max:80']`
    - `arm_circumference_cm`: `['nullable', 'numeric', 'min:10', 'max:100']`
    - `thigh_circumference_cm`: `['nullable', 'numeric', 'min:20', 'max:150']`
    - `skinfolds`: `['nullable', 'array']`
    - `skinfolds.triceps`: `['nullable', 'numeric', 'min:1', 'max:80']`
    - `skinfolds.biceps`: `['nullable', 'numeric', 'min:1', 'max:80']`
    - `skinfolds.subscapular`: `['nullable', 'numeric', 'min:1', 'max:80']`
    - `skinfolds.suprailiac`: `['nullable', 'numeric', 'min:1', 'max:80']`
    - `skinfolds.abdominal`: `['nullable', 'numeric', 'min:1', 'max:80']`
    - `skinfolds.thigh`: `['nullable', 'numeric', 'min:1', 'max:80']`
    - `skinfolds.calf`: `['nullable', 'numeric', 'min:1', 'max:80']`
    - `skinfolds.chest`: `['nullable', 'numeric', 'min:1', 'max:80']`
    - `skinfolds.midaxillary`: `['nullable', 'numeric', 'min:1', 'max:80']`
    - `resistance_rz_ohm`: `['nullable', 'numeric', 'min:50', 'max:1500']`
    - `reactance_xc_ohm`: `['nullable', 'numeric', 'min:1', 'max:300']`
    - `frequency_khz`: `['nullable', 'numeric', 'min:1', 'max:1000']`
    - `fat_mass_kg`: `['nullable', 'numeric', 'min:0', 'max:400']`
    - `fat_mass_pct`: `['nullable', 'numeric', 'min:0', 'max:80']`
    - `fat_free_mass_kg`: `['nullable', 'numeric', 'min:0', 'max:400']`
    - `fat_free_mass_pct`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `skeletal_muscle_mass_kg`: `['nullable', 'numeric', 'min:0', 'max:200']`
    - `tbw_liters`: `['nullable', 'numeric', 'min:0', 'max:200']`
    - `tbw_pct`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `ecw_liters`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `ecw_pct`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `icw_liters`: `['nullable', 'numeric', 'min:0', 'max:150']`
    - `icw_pct`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `ecw_tbw_ratio`: `['nullable', 'numeric', 'min:0.1', 'max:1']`
    - `phase_angle_deg`: `['nullable', 'numeric', 'min:1', 'max:20']`
    - `bcm_kg`: `['nullable', 'numeric', 'min:0', 'max:200']`
    - `practitioner_notes`: `['nullable', 'string', 'max:10000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($service->preview($id, $request->validated()), $this->message('measurement_previewed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/nutrition/records/{id}/measurements/trend`

- **Route Name**: `nutrition.measurements.trend`
- **Action**: `Modules\NutritionPractice\Http\Controllers\MeasurementController@trend`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($service->trend($id), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/nutrition/records/{id}/packages`

- **Route Name**: `nutrition.packages.index`
- **Action**: `Modules\NutritionPractice\Http\Controllers\PackageController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\NutritionPractice\Http\Resources\PackageResource`
  - `id`: `$this->id`
  - `nutrition_record_id`: `$this->nutrition_record_id`
  - `name`: `$this->name`
  - `follow_up_visits_included`: `$this->follow_up_visits_included`
  - `total_visits_count`: `$this->total_visits_count`
  - `used_visits_count`: `$this->used_visits_count`
  - `remaining_visits_count`: `$this->remaining_visits_count`
  - `total_price`: `(float) $this->total_price`
  - `currency`: `$this->currency`
  - `validity_expires_at`: `$this->validity_expires_at?->toDateString()`
  - `follow_up_interval_days`: `$this->follow_up_interval_days`
  - `next_recommended_visit_date`: `$this->next_recommended_visit_date?->toDateString()`
  - `reminder_channel`: `$this->reminder_channel->value`
  - `reminder_days_before`: `$this->reminder_days_before`
  - `last_reminder_sent_at`: `$this->last_reminder_sent_at?->toIso8601String()`
  - `status`: `$this->status->value`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `record`: `$this->whenLoaded('record', fn() => ['id' => (string) $this->record->id, 'patient_name' => $this->record->patient_name])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/nutrition/records/{id}/packages`

- **Route Name**: `nutrition.packages.store`
- **Action**: `Modules\NutritionPractice\Http\Controllers\PackageController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\NutritionPractice\Http\Requests\SavePackageRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `[$required, 'string', 'max:160']`
    - `follow_up_visits_included`: `[$this->isMethod('POST') ? 'required' : 'prohibited', 'integer', 'min:0', 'max:60']`
    - `total_price`: `[$required, 'numeric', 'min:0', 'max:1000000']`
    - `currency`: `[$this->isMethod('POST') ? 'nullable' : 'prohibited', 'string', Rule::in(['EUR', 'CHF'])]`
    - `validity_expires_at`: `['nullable', 'date']`
    - `follow_up_interval_days`: `['nullable', 'integer', 'min:1', 'max:365']`
    - `next_recommended_visit_date`: `['nullable', 'date']`
    - `reminder_channel`: `['nullable', Rule::enum(ReminderChannel::class)]`
    - `reminder_days_before`: `['nullable', 'integer', 'min:0', 'max:30']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\NutritionPractice\Http\Resources\PackageResource`
  - `id`: `$this->id`
  - `nutrition_record_id`: `$this->nutrition_record_id`
  - `name`: `$this->name`
  - `follow_up_visits_included`: `$this->follow_up_visits_included`
  - `total_visits_count`: `$this->total_visits_count`
  - `used_visits_count`: `$this->used_visits_count`
  - `remaining_visits_count`: `$this->remaining_visits_count`
  - `total_price`: `(float) $this->total_price`
  - `currency`: `$this->currency`
  - `validity_expires_at`: `$this->validity_expires_at?->toDateString()`
  - `follow_up_interval_days`: `$this->follow_up_interval_days`
  - `next_recommended_visit_date`: `$this->next_recommended_visit_date?->toDateString()`
  - `reminder_channel`: `$this->reminder_channel->value`
  - `reminder_days_before`: `$this->reminder_days_before`
  - `last_reminder_sent_at`: `$this->last_reminder_sent_at?->toIso8601String()`
  - `status`: `$this->status->value`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `record`: `$this->whenLoaded('record', fn() => ['id' => (string) $this->record->id, 'patient_name' => $this->record->patient_name])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/nutrition/records/{id}/report`

- **Route Name**: `nutrition.records.report`
- **Action**: `Modules\NutritionPractice\Http\Controllers\MeasurementController@report`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition`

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

### `POST /api/v1/nutrition/substitutions/preview`

- **Route Name**: `nutrition.substitutions.preview`
- **Action**: `Modules\NutritionPractice\Http\Controllers\MealPlanController@substitutionPreview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\NutritionPractice\Http\Requests\SubstitutionPreviewRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `candidate_food_reference_id`: `['required', 'uuid', $this->foodReference()]`
    - `basis`: `['nullable', Rule::in(['kcal', 'macro'])]`
    - `food_reference_id`: `['nullable', 'uuid', $this->foodReference()]`
    - `quantity_grams`: `['required', 'numeric', 'min:0.1', 'max:5000']`
    - `kcal`: `['required_without:food_reference_id', 'nullable', 'numeric', 'min:0', 'max:5000']`
    - `proteins_g`: `['nullable', 'numeric', 'min:0', 'max:1000']`
    - `carbs_g`: `['nullable', 'numeric', 'min:0', 'max:1000']`
    - `fats_g`: `['nullable', 'numeric', 'min:0', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($service->previewSubstitution($request->validated()), $this->message('substitution_calculated'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/verticals/nutrition/dictionary`

- **Route Name**: `nutrition.dictionary`
- **Action**: `Modules\NutritionPractice\Http\Controllers\DictionaryController@dictionary`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:nutrition`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['locale' => $locale, 'texts' => $dictionary->texts($locale), 'catalogs' => $catalog->catalogs()], $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

