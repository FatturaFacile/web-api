# Modulo: STATISTICAL SURVEYS

Totale endpoint: **19**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/statistical-surveys/catalog` | `statsurveys.catalog` | `Modules\StatisticalSurveys\Http\Controllers\CatalogController@catalog` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:statistical_surveys` |
| `GET|HEAD` | `/api/v1/statistical-surveys/dashboard` | `statsurveys.dashboard` | `Modules\StatisticalSurveys\Http\Controllers\CatalogController@dashboard` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:statistical_surveys` |
| `GET|HEAD` | `/api/v1/statistical-surveys/mapping-rules` | `statsurveys.mapping-rules.index` | `Modules\StatisticalSurveys\Http\Controllers\MappingRuleController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:statistical_surveys` |
| `POST` | `/api/v1/statistical-surveys/mapping-rules` | `statsurveys.mapping-rules.store` | `Modules\StatisticalSurveys\Http\Controllers\MappingRuleController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:statistical_surveys` |
| `PUT` | `/api/v1/statistical-surveys/mapping-rules/{id}` | `statsurveys.mapping-rules.update` | `Modules\StatisticalSurveys\Http\Controllers\MappingRuleController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:statistical_surveys` |
| `DELETE` | `/api/v1/statistical-surveys/mapping-rules/{id}` | `statsurveys.mapping-rules.destroy` | `Modules\StatisticalSurveys\Http\Controllers\MappingRuleController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:statistical_surveys` |
| `GET|HEAD` | `/api/v1/statistical-surveys/obligations` | `statsurveys.obligations.index` | `Modules\StatisticalSurveys\Http\Controllers\ObligationController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:statistical_surveys` |
| `POST` | `/api/v1/statistical-surveys/obligations` | `statsurveys.obligations.store` | `Modules\StatisticalSurveys\Http\Controllers\ObligationController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:statistical_surveys` |
| `POST` | `/api/v1/statistical-surveys/obligations/seed-calendar` | `statsurveys.obligations.seed-calendar` | `Modules\StatisticalSurveys\Http\Controllers\ObligationController@seedCalendar` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:statistical_surveys` |
| `GET|HEAD` | `/api/v1/statistical-surveys/obligations/{id}` | `statsurveys.obligations.show` | `Modules\StatisticalSurveys\Http\Controllers\ObligationController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:statistical_surveys` |
| `PUT` | `/api/v1/statistical-surveys/obligations/{id}` | `statsurveys.obligations.update` | `Modules\StatisticalSurveys\Http\Controllers\ObligationController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:statistical_surveys` |
| `DELETE` | `/api/v1/statistical-surveys/obligations/{id}` | `statsurveys.obligations.destroy` | `Modules\StatisticalSurveys\Http\Controllers\ObligationController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:statistical_surveys` |
| `POST` | `/api/v1/statistical-surveys/obligations/{id}/compile` | `statsurveys.obligations.compile` | `Modules\StatisticalSurveys\Http\Controllers\ObligationController@compile` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:statistical_surveys` |
| `GET|HEAD` | `/api/v1/statistical-surveys/obligations/{id}/runs` | `statsurveys.obligations.runs` | `Modules\StatisticalSurveys\Http\Controllers\ObligationController@runs` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:statistical_surveys` |
| `GET|HEAD` | `/api/v1/statistical-surveys/runs/{runId}` | `statsurveys.runs.show` | `Modules\StatisticalSurveys\Http\Controllers\RunController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:statistical_surveys` |
| `GET|HEAD` | `/api/v1/statistical-surveys/runs/{runId}/export` | `statsurveys.runs.export` | `Modules\StatisticalSurveys\Http\Controllers\RunController@export` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:statistical_surveys` |
| `PATCH` | `/api/v1/statistical-surveys/runs/{runId}/fields/{fieldId}` | `statsurveys.runs.override` | `Modules\StatisticalSurveys\Http\Controllers\RunController@override` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:statistical_surveys` |
| `GET|HEAD` | `/api/v1/statistical-surveys/runs/{runId}/fields/{fieldId}/drilldown` | `statsurveys.runs.drilldown` | `Modules\StatisticalSurveys\Http\Controllers\RunController@drilldown` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:statistical_surveys` |
| `POST` | `/api/v1/statistical-surveys/runs/{runId}/submit-receipt` | `statsurveys.runs.submit-receipt` | `Modules\StatisticalSurveys\Http\Controllers\RunController@submitReceipt` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:statistical_surveys` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/statistical-surveys/catalog`

- **Route Name**: `statsurveys.catalog`
- **Action**: `Modules\StatisticalSurveys\Http\Controllers\CatalogController@catalog`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:statistical_surveys`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($queries->catalog(), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/statistical-surveys/dashboard`

- **Route Name**: `statsurveys.dashboard`
- **Action**: `Modules\StatisticalSurveys\Http\Controllers\CatalogController@dashboard`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:statistical_surveys`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($queries->dashboard($year === null || $year === '' ? null : (int) $year), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/statistical-surveys/mapping-rules`

- **Route Name**: `statsurveys.mapping-rules.index`
- **Action**: `Modules\StatisticalSurveys\Http\Controllers\MappingRuleController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:statistical_surveys`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\StatisticalSurveys\Http\Resources\MappingRuleResource`
  - `id`: `$this->id`
  - `authority`: `$this->authority->value`
  - `survey_code`: `$this->survey_code->value`
  - `section_code`: `$this->section_code`
  - `field_code`: `$this->field_code`
  - `source_domain`: `$this->source_domain->value`
  - `source_filter_criteria`: `$this->source_filter_criteria ?? (object) []`
  - `aggregation_method`: `$this->aggregation_method->value`
  - `rounding_rule`: `$this->rounding_rule->value`
  - `sign_multiplier`: `$this->sign_multiplier`
  - `is_system_default`: `$this->is_system_default`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/statistical-surveys/mapping-rules`

- **Route Name**: `statsurveys.mapping-rules.store`
- **Action**: `Modules\StatisticalSurveys\Http\Controllers\MappingRuleController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:statistical_surveys`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\StatisticalSurveys\Http\Requests\SaveMappingRuleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `authority`: `[$required, Rule::enum(Authority::class)]`
    - `survey_code`: `[$required, Rule::enum(SurveyCode::class)]`
    - `field_code`: `[$required, 'string', 'max:80']`
    - `source_domain`: `[$required, Rule::enum(SourceDomain::class)]`
    - `source_filter_criteria`: `['nullable', 'array']`
    - `aggregation_method`: `[$required, Rule::enum(AggregationMethod::class)]`
    - `rounding_rule`: `[$required, Rule::enum(RoundingRule::class)]`
    - `sign_multiplier`: `[$required, 'integer', Rule::in([1, -1])]`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\StatisticalSurveys\Http\Resources\MappingRuleResource`
  - `id`: `$this->id`
  - `authority`: `$this->authority->value`
  - `survey_code`: `$this->survey_code->value`
  - `section_code`: `$this->section_code`
  - `field_code`: `$this->field_code`
  - `source_domain`: `$this->source_domain->value`
  - `source_filter_criteria`: `$this->source_filter_criteria ?? (object) []`
  - `aggregation_method`: `$this->aggregation_method->value`
  - `rounding_rule`: `$this->rounding_rule->value`
  - `sign_multiplier`: `$this->sign_multiplier`
  - `is_system_default`: `$this->is_system_default`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `PUT /api/v1/statistical-surveys/mapping-rules/{id}`

- **Route Name**: `statsurveys.mapping-rules.update`
- **Action**: `Modules\StatisticalSurveys\Http\Controllers\MappingRuleController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:statistical_surveys`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\StatisticalSurveys\Http\Requests\SaveMappingRuleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `authority`: `[$required, Rule::enum(Authority::class)]`
    - `survey_code`: `[$required, Rule::enum(SurveyCode::class)]`
    - `field_code`: `[$required, 'string', 'max:80']`
    - `source_domain`: `[$required, Rule::enum(SourceDomain::class)]`
    - `source_filter_criteria`: `['nullable', 'array']`
    - `aggregation_method`: `[$required, Rule::enum(AggregationMethod::class)]`
    - `rounding_rule`: `[$required, Rule::enum(RoundingRule::class)]`
    - `sign_multiplier`: `[$required, 'integer', Rule::in([1, -1])]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\StatisticalSurveys\Http\Resources\MappingRuleResource`
  - `id`: `$this->id`
  - `authority`: `$this->authority->value`
  - `survey_code`: `$this->survey_code->value`
  - `section_code`: `$this->section_code`
  - `field_code`: `$this->field_code`
  - `source_domain`: `$this->source_domain->value`
  - `source_filter_criteria`: `$this->source_filter_criteria ?? (object) []`
  - `aggregation_method`: `$this->aggregation_method->value`
  - `rounding_rule`: `$this->rounding_rule->value`
  - `sign_multiplier`: `$this->sign_multiplier`
  - `is_system_default`: `$this->is_system_default`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/statistical-surveys/mapping-rules/{id}`

- **Route Name**: `statsurveys.mapping-rules.destroy`
- **Action**: `Modules\StatisticalSurveys\Http\Controllers\MappingRuleController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:statistical_surveys`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('rule_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/statistical-surveys/obligations`

- **Route Name**: `statsurveys.obligations.index`
- **Action**: `Modules\StatisticalSurveys\Http\Controllers\ObligationController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:statistical_surveys`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\StatisticalSurveys\Http\Resources\ObligationResource`
  - `id`: `$this->id`
  - `legal_entity_id`: `$this->legal_entity_id`
  - `authority`: `$this->authority->value`
  - `survey_code`: `$this->survey_code->value`
  - `periodicity`: `$this->periodicity->value`
  - `reference_year`: `$this->reference_year`
  - `reference_period`: `$this->reference_period`
  - `mandatory_deadline`: `$this->mandatory_deadline->toDateString()`
  - `is_sanctionable`: `$this->is_sanctionable`
  - `status`: `$this->status->value`
  - `notes`: `$this->notes`
  - `days_to_deadline`: `$days`
  - `is_overdue`: `$days < 0 && !$this->status->isFrozen()`
  - `latest_run`: `$run === null ? null : ['id' => $run->id, 'run_number' => $run->run_number, 'plausibility_status' => $run->plausibility_status->value, 'export_format' => $run->export_format->value, 'has_file' => $run->generated_file_path !== null, 'submitted_at' => $run->submitted_at?->toIso8601String(), 'protocol_receipt_number' => $run->protocol_receipt_number]`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/statistical-surveys/obligations`

- **Route Name**: `statsurveys.obligations.store`
- **Action**: `Modules\StatisticalSurveys\Http\Controllers\ObligationController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:statistical_surveys`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\StatisticalSurveys\Http\Requests\SaveObligationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `legal_entity_id`: `['nullable', 'uuid']`
    - `authority`: `[$required, Rule::enum(Authority::class)]`
    - `survey_code`: `[$required, Rule::enum(SurveyCode::class)]`
    - `periodicity`: `[$required, Rule::enum(Periodicity::class)]`
    - `reference_year`: `[$required, 'integer', 'between:2000,2100']`
    - `reference_period`: `[$required, 'string', 'max:20', 'regex:/^\d{4}(-Q[1-4]|-(0[1-9]|1[0-2]))?$/']`
    - `mandatory_deadline`: `[$required, 'date_format:Y-m-d']`
    - `is_sanctionable`: `['sometimes', 'boolean']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\StatisticalSurveys\Http\Resources\ObligationResource`
  - `id`: `$this->id`
  - `legal_entity_id`: `$this->legal_entity_id`
  - `authority`: `$this->authority->value`
  - `survey_code`: `$this->survey_code->value`
  - `periodicity`: `$this->periodicity->value`
  - `reference_year`: `$this->reference_year`
  - `reference_period`: `$this->reference_period`
  - `mandatory_deadline`: `$this->mandatory_deadline->toDateString()`
  - `is_sanctionable`: `$this->is_sanctionable`
  - `status`: `$this->status->value`
  - `notes`: `$this->notes`
  - `days_to_deadline`: `$days`
  - `is_overdue`: `$days < 0 && !$this->status->isFrozen()`
  - `latest_run`: `$run === null ? null : ['id' => $run->id, 'run_number' => $run->run_number, 'plausibility_status' => $run->plausibility_status->value, 'export_format' => $run->export_format->value, 'has_file' => $run->generated_file_path !== null, 'submitted_at' => $run->submitted_at?->toIso8601String(), 'protocol_receipt_number' => $run->protocol_receipt_number]`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/statistical-surveys/obligations/seed-calendar`

- **Route Name**: `statsurveys.obligations.seed-calendar`
- **Action**: `Modules\StatisticalSurveys\Http\Controllers\ObligationController@seedCalendar`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:statistical_surveys`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\StatisticalSurveys\Http\Requests\SeedCalendarRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `year`: `['required', 'integer', 'between:2000,2100']`
    - `authorities`: `['sometimes', 'array', 'min:1']`
    - `authorities.*`: `['string', Rule::enum(Authority::class)]`
    - `legal_entity_id`: `['nullable', 'uuid']`
    - `include_all`: `['sometimes', 'boolean']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\StatisticalSurveys\Http\Resources\ObligationResource`
  - `id`: `$this->id`
  - `legal_entity_id`: `$this->legal_entity_id`
  - `authority`: `$this->authority->value`
  - `survey_code`: `$this->survey_code->value`
  - `periodicity`: `$this->periodicity->value`
  - `reference_year`: `$this->reference_year`
  - `reference_period`: `$this->reference_period`
  - `mandatory_deadline`: `$this->mandatory_deadline->toDateString()`
  - `is_sanctionable`: `$this->is_sanctionable`
  - `status`: `$this->status->value`
  - `notes`: `$this->notes`
  - `days_to_deadline`: `$days`
  - `is_overdue`: `$days < 0 && !$this->status->isFrozen()`
  - `latest_run`: `$run === null ? null : ['id' => $run->id, 'run_number' => $run->run_number, 'plausibility_status' => $run->plausibility_status->value, 'export_format' => $run->export_format->value, 'has_file' => $run->generated_file_path !== null, 'submitted_at' => $run->submitted_at?->toIso8601String(), 'protocol_receipt_number' => $run->protocol_receipt_number]`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/statistical-surveys/obligations/{id}`

- **Route Name**: `statsurveys.obligations.show`
- **Action**: `Modules\StatisticalSurveys\Http\Controllers\ObligationController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:statistical_surveys`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\StatisticalSurveys\Http\Resources\ObligationResource`
  - `id`: `$this->id`
  - `legal_entity_id`: `$this->legal_entity_id`
  - `authority`: `$this->authority->value`
  - `survey_code`: `$this->survey_code->value`
  - `periodicity`: `$this->periodicity->value`
  - `reference_year`: `$this->reference_year`
  - `reference_period`: `$this->reference_period`
  - `mandatory_deadline`: `$this->mandatory_deadline->toDateString()`
  - `is_sanctionable`: `$this->is_sanctionable`
  - `status`: `$this->status->value`
  - `notes`: `$this->notes`
  - `days_to_deadline`: `$days`
  - `is_overdue`: `$days < 0 && !$this->status->isFrozen()`
  - `latest_run`: `$run === null ? null : ['id' => $run->id, 'run_number' => $run->run_number, 'plausibility_status' => $run->plausibility_status->value, 'export_format' => $run->export_format->value, 'has_file' => $run->generated_file_path !== null, 'submitted_at' => $run->submitted_at?->toIso8601String(), 'protocol_receipt_number' => $run->protocol_receipt_number]`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/statistical-surveys/obligations/{id}`

- **Route Name**: `statsurveys.obligations.update`
- **Action**: `Modules\StatisticalSurveys\Http\Controllers\ObligationController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:statistical_surveys`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\StatisticalSurveys\Http\Requests\SaveObligationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `legal_entity_id`: `['nullable', 'uuid']`
    - `authority`: `[$required, Rule::enum(Authority::class)]`
    - `survey_code`: `[$required, Rule::enum(SurveyCode::class)]`
    - `periodicity`: `[$required, Rule::enum(Periodicity::class)]`
    - `reference_year`: `[$required, 'integer', 'between:2000,2100']`
    - `reference_period`: `[$required, 'string', 'max:20', 'regex:/^\d{4}(-Q[1-4]|-(0[1-9]|1[0-2]))?$/']`
    - `mandatory_deadline`: `[$required, 'date_format:Y-m-d']`
    - `is_sanctionable`: `['sometimes', 'boolean']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\StatisticalSurveys\Http\Resources\ObligationResource`
  - `id`: `$this->id`
  - `legal_entity_id`: `$this->legal_entity_id`
  - `authority`: `$this->authority->value`
  - `survey_code`: `$this->survey_code->value`
  - `periodicity`: `$this->periodicity->value`
  - `reference_year`: `$this->reference_year`
  - `reference_period`: `$this->reference_period`
  - `mandatory_deadline`: `$this->mandatory_deadline->toDateString()`
  - `is_sanctionable`: `$this->is_sanctionable`
  - `status`: `$this->status->value`
  - `notes`: `$this->notes`
  - `days_to_deadline`: `$days`
  - `is_overdue`: `$days < 0 && !$this->status->isFrozen()`
  - `latest_run`: `$run === null ? null : ['id' => $run->id, 'run_number' => $run->run_number, 'plausibility_status' => $run->plausibility_status->value, 'export_format' => $run->export_format->value, 'has_file' => $run->generated_file_path !== null, 'submitted_at' => $run->submitted_at?->toIso8601String(), 'protocol_receipt_number' => $run->protocol_receipt_number]`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/statistical-surveys/obligations/{id}`

- **Route Name**: `statsurveys.obligations.destroy`
- **Action**: `Modules\StatisticalSurveys\Http\Controllers\ObligationController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:statistical_surveys`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('obligation_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/statistical-surveys/obligations/{id}/compile`

- **Route Name**: `statsurveys.obligations.compile`
- **Action**: `Modules\StatisticalSurveys\Http\Controllers\ObligationController@compile`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:statistical_surveys`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\StatisticalSurveys\Http\Requests\CompileSurveyRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `export_format`: `['sometimes', 'nullable', Rule::enum(ExportFormat::class)]`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\StatisticalSurveys\Http\Resources\RunResource`
  - `__raw__`: `$check + ['message' => $texts->text($check['message_key'], $replace), 'hint' => $texts->text($check['hint_key'], $replace)]`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/statistical-surveys/obligations/{id}/runs`

- **Route Name**: `statsurveys.obligations.runs`
- **Action**: `Modules\StatisticalSurveys\Http\Controllers\ObligationController@runs`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:statistical_surveys`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\StatisticalSurveys\Http\Resources\RunResource`
  - `__raw__`: `$check + ['message' => $texts->text($check['message_key'], $replace), 'hint' => $texts->text($check['hint_key'], $replace)]`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/statistical-surveys/runs/{runId}`

- **Route Name**: `statsurveys.runs.show`
- **Action**: `Modules\StatisticalSurveys\Http\Controllers\RunController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:statistical_surveys`

#### Parametri di Route e Query String
- **Route Params**: `runId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\StatisticalSurveys\Http\Resources\RunResource`
  - `__raw__`: `$check + ['message' => $texts->text($check['message_key'], $replace), 'hint' => $texts->text($check['hint_key'], $replace)]`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/statistical-surveys/runs/{runId}/export`

- **Route Name**: `statsurveys.runs.export`
- **Action**: `Modules\StatisticalSurveys\Http\Controllers\RunController@export`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:statistical_surveys`

#### Parametri di Route e Query String
- **Route Params**: `runId`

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

### `PATCH /api/v1/statistical-surveys/runs/{runId}/fields/{fieldId}`

- **Route Name**: `statsurveys.runs.override`
- **Action**: `Modules\StatisticalSurveys\Http\Controllers\RunController@override`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:statistical_surveys`

#### Parametri di Route e Query String
- **Route Params**: `runId`, `fieldId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\StatisticalSurveys\Http\Requests\OverrideFieldRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `manual_override_value`: `['present', 'nullable', 'numeric', 'between:-999999999999,999999999999']`
    - `override_reason`: `['nullable', 'required_with:manual_override_value', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\StatisticalSurveys\Http\Resources\RunResource`
  - `__raw__`: `$check + ['message' => $texts->text($check['message_key'], $replace), 'hint' => $texts->text($check['hint_key'], $replace)]`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/statistical-surveys/runs/{runId}/fields/{fieldId}/drilldown`

- **Route Name**: `statsurveys.runs.drilldown`
- **Action**: `Modules\StatisticalSurveys\Http\Controllers\RunController@drilldown`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:statistical_surveys`

#### Parametri di Route e Query String
- **Route Params**: `runId`, `fieldId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\StatisticalSurveys\Http\Resources\FieldResource`
  - `id`: `$this->id`
  - `section_code`: `$this->section_code`
  - `field_code`: `$this->field_code`
  - `field_label_key`: `$this->field_label_key`
  - `unit`: `$unit !== null && $this->authority !== null ? $unit->resolve($this->authority) : $this->unit`
  - `computed_raw_value`: `(float) $this->computed_raw_value`
  - `rounded_official_value`: `(float) $this->rounded_official_value`
  - `manual_override_value`: `$this->manual_override_value === null ? null : (float) $this->manual_override_value`
  - `effective_value`: `$this->effectiveValue()`
  - `override_reason`: `$this->override_reason`
  - `is_overridden`: `$this->is_overridden`
  - `has_plausibility_flag`: `$this->has_plausibility_flag`
  - `has_drilldown`: `$mapped && ($lineage['kind'] ?? LineageKind::NONE->value) !== LineageKind::NONE->value`
  - `mapping`: `$mapped ? ['id' => $lineage['rule_id'] ?? null, 'authority' => $this->authority?->value, 'survey_code' => $this->survey?->value, 'section_code' => $this->section_code, 'field_code' => $this->field_code, 'source_domain' => $lineage['domain'], 'source_filter_criteria' => $lineage['criteria'] ?? (object) [], 'aggregation_method' => $lineage['aggregation'] ?? null, 'rounding_rule' => $lineage['rounding'] ?? null, 'sign_multiplier' => $lineage['sign'] ?? 1, 'is_system_default' => ($lineage['rule_origin'] ?? 'catalog') !== 'tenant', 'created_at' => null] : null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/statistical-surveys/runs/{runId}/submit-receipt`

- **Route Name**: `statsurveys.runs.submit-receipt`
- **Action**: `Modules\StatisticalSurveys\Http\Controllers\RunController@submitReceipt`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:statistical_surveys`

#### Parametri di Route e Query String
- **Route Params**: `runId`
- **Query/Input Estratti**:
  - `acknowledged` (default: `true`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\StatisticalSurveys\Http\Requests\SubmitReceiptRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `protocol_receipt_number`: `['required', 'string', 'max:120']`
    - `submitted_at`: `['nullable', 'date']`
    - `acknowledged`: `['sometimes', 'boolean']`
    - `receipt_file`: `['nullable', 'file', 'mimes:pdf,xml,png,jpg,jpeg', 'max:5120']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\StatisticalSurveys\Http\Resources\RunResource`
  - `__raw__`: `$check + ['message' => $texts->text($check['message_key'], $replace), 'hint' => $texts->text($check['hint_key'], $replace)]`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

