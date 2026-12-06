# Modulo: QUALITY INSPECTION

Totale endpoint: **37**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/quality/certificates/{id}/download` | `qi.certificates.download` | `Modules\QualityInspection\Http\Controllers\InspectionController@downloadCertificate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `GET|HEAD` | `/api/v1/quality/control-plans` | `qi.plans.index` | `Modules\QualityInspection\Http\Controllers\ControlPlanController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `POST` | `/api/v1/quality/control-plans` | `qi.plans.store` | `Modules\QualityInspection\Http\Controllers\ControlPlanController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `GET|HEAD` | `/api/v1/quality/control-plans-aql` | `qi.plans.aql` | `Modules\QualityInspection\Http\Controllers\ControlPlanController@aql` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `GET|HEAD` | `/api/v1/quality/control-plans/{id}` | `qi.plans.show` | `Modules\QualityInspection\Http\Controllers\ControlPlanController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `PUT` | `/api/v1/quality/control-plans/{id}` | `qi.plans.update` | `Modules\QualityInspection\Http\Controllers\ControlPlanController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `DELETE` | `/api/v1/quality/control-plans/{id}` | `qi.plans.destroy` | `Modules\QualityInspection\Http\Controllers\ControlPlanController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `POST` | `/api/v1/quality/control-plans/{id}/new-version` | `qi.plans.version` | `Modules\QualityInspection\Http\Controllers\ControlPlanController@newVersion` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `GET|HEAD` | `/api/v1/quality/copq-analytics` | `qi.copq` | `Modules\QualityInspection\Http\Controllers\AnalyticsController@copq` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `GET|HEAD` | `/api/v1/quality/eight-d` | `qi.eight-d.index` | `Modules\QualityInspection\Http\Controllers\EightDController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `POST` | `/api/v1/quality/eight-d` | `qi.eight-d.store` | `Modules\QualityInspection\Http\Controllers\EightDController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `GET|HEAD` | `/api/v1/quality/eight-d/{id}` | `qi.eight-d.show` | `Modules\QualityInspection\Http\Controllers\EightDController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `PUT` | `/api/v1/quality/eight-d/{id}` | `qi.eight-d.update` | `Modules\QualityInspection\Http\Controllers\EightDController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `POST` | `/api/v1/quality/eight-d/{id}/actions` | `qi.eight-d.actions.store` | `Modules\QualityInspection\Http\Controllers\EightDController@addAction` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `PUT` | `/api/v1/quality/eight-d/{id}/actions/{actionId}` | `qi.eight-d.actions.update` | `Modules\QualityInspection\Http\Controllers\EightDController@updateAction` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `DELETE` | `/api/v1/quality/eight-d/{id}/actions/{actionId}` | `qi.eight-d.actions.destroy` | `Modules\QualityInspection\Http\Controllers\EightDController@removeAction` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `POST` | `/api/v1/quality/eight-d/{id}/advance` | `qi.eight-d.advance` | `Modules\QualityInspection\Http\Controllers\EightDController@advance` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `POST` | `/api/v1/quality/eight-d/{id}/ncrs` | `qi.eight-d.ncrs` | `Modules\QualityInspection\Http\Controllers\EightDController@linkNcr` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `POST` | `/api/v1/quality/eight-d/{id}/verify` | `qi.eight-d.verify` | `Modules\QualityInspection\Http\Controllers\EightDController@verify` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `GET|HEAD` | `/api/v1/quality/inspection-lookups` | `qi.lookups` | `Modules\QualityInspection\Http\Controllers\ControlPlanController@lookups` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `GET|HEAD` | `/api/v1/quality/inspections` | `qi.inspections.index` | `Modules\QualityInspection\Http\Controllers\InspectionController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `POST` | `/api/v1/quality/inspections` | `qi.inspections.store` | `Modules\QualityInspection\Http\Controllers\InspectionController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `GET|HEAD` | `/api/v1/quality/inspections/{id}` | `qi.inspections.show` | `Modules\QualityInspection\Http\Controllers\InspectionController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `POST` | `/api/v1/quality/inspections/{id}/cancel` | `qi.inspections.cancel` | `Modules\QualityInspection\Http\Controllers\InspectionController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `GET|HEAD` | `/api/v1/quality/inspections/{id}/certificates` | `qi.certificates.index` | `Modules\QualityInspection\Http\Controllers\InspectionController@certificates` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `POST` | `/api/v1/quality/inspections/{id}/certificates` | `qi.certificates.store` | `Modules\QualityInspection\Http\Controllers\InspectionController@generateCertificate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `POST` | `/api/v1/quality/inspections/{id}/concede` | `qi.inspections.concede` | `Modules\QualityInspection\Http\Controllers\InspectionController@concede` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `POST` | `/api/v1/quality/inspections/{id}/evidence` | `qi.inspections.evidence` | `Modules\QualityInspection\Http\Controllers\InspectionController@evidence` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `POST` | `/api/v1/quality/inspections/{id}/measurements` | `qi.inspections.measurements` | `Modules\QualityInspection\Http\Controllers\InspectionController@measurements` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `GET|HEAD` | `/api/v1/quality/ncrs` | `qi.ncrs.index` | `Modules\QualityInspection\Http\Controllers\NcrController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `POST` | `/api/v1/quality/ncrs` | `qi.ncrs.store` | `Modules\QualityInspection\Http\Controllers\NcrController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `GET|HEAD` | `/api/v1/quality/ncrs/{id}` | `qi.ncrs.show` | `Modules\QualityInspection\Http\Controllers\NcrController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `PUT` | `/api/v1/quality/ncrs/{id}` | `qi.ncrs.update` | `Modules\QualityInspection\Http\Controllers\NcrController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `POST` | `/api/v1/quality/ncrs/{id}/close` | `qi.ncrs.close` | `Modules\QualityInspection\Http\Controllers\NcrController@close` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `POST` | `/api/v1/quality/ncrs/{id}/disposition` | `qi.ncrs.disposition` | `Modules\QualityInspection\Http\Controllers\NcrController@disposition` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `GET|HEAD` | `/api/v1/quality/release-check` | `qi.release-check` | `Modules\QualityInspection\Http\Controllers\InspectionController@releaseCheck` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |
| `GET|HEAD` | `/api/v1/quality/spc-charts` | `qi.spc` | `Modules\QualityInspection\Http\Controllers\AnalyticsController@spc` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/quality/certificates/{id}/download`

- **Route Name**: `qi.certificates.download`
- **Action**: `Modules\QualityInspection\Http\Controllers\InspectionController@downloadCertificate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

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

### `GET|HEAD /api/v1/quality/control-plans`

- **Route Name**: `qi.plans.index`
- **Action**: `Modules\QualityInspection\Http\Controllers\ControlPlanController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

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

### `POST /api/v1/quality/control-plans`

- **Route Name**: `qi.plans.store`
- **Action**: `Modules\QualityInspection\Http\Controllers\ControlPlanController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\QualityInspection\Http\Requests\SaveControlPlanRequest`
  - **Regole**:
    - `code`: `[$this->isMethod('PUT') ? 'prohibited' : 'required', 'string', 'max:40']`
    - `name`: `[$required, 'string', 'max:190']`
    - `product_id`: `['nullable', 'uuid', $this->ownRow('products')]`
    - `product_category_id`: `['nullable', 'uuid', 'exists:product_categories,id']`
    - `trigger_stage`: `[$required, Rule::in(TriggerStage::values())]`
    - `sampling_method`: `[$required, Rule::in(SamplingMethod::values())]`
    - `sampling_every_n`: `['nullable', 'integer', 'min:1', 'max:100000']`
    - `aql`: `['nullable', 'numeric', Rule::in(AqlSamplingPlan::AqlSeries)]`
    - `inspection_level`: `['sometimes', Rule::in(['I', 'II', 'III'])]`
    - `is_active`: `['sometimes', 'boolean']`
    - `is_mandatory`: `['sometimes', 'boolean']`
    - `instructions`: `['nullable', 'string', 'max:4000']`
    - `parameters`: `['sometimes', 'array', 'max:200']`
    - `parameters.*.name`: `['required', 'string', 'max:190']`
    - `parameters.*.check_type`: `['required', Rule::in(CheckType::values())]`
    - `parameters.*.nominal_value`: `['nullable', 'numeric']`
    - `parameters.*.lower_limit`: `['nullable', 'numeric']`
    - `parameters.*.upper_limit`: `['nullable', 'numeric']`
    - `parameters.*.unit`: `['nullable', 'string', 'max:20']`
    - `parameters.*.is_critical`: `['sometimes', 'boolean']`
    - `parameters.*.instrument_type`: `['nullable', 'string', 'max:80']`
    - `parameters.*.sequence`: `['sometimes', 'integer', 'min:1']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\QualityInspection\Http\Resources\ControlPlanResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `version`: `$this->version`
  - `product_id`: `$this->product_id`
  - `product_category_id`: `$this->product_category_id`
  - `trigger_stage`: `$this->trigger_stage`
  - `sampling_method`: `$this->sampling_method`
  - `sampling_every_n`: `$this->sampling_every_n`
  - `aql`: `$this->aql === null ? null : (float) $this->aql`
  - `inspection_level`: `$this->inspection_level`
  - `is_active`: `$this->is_active`
  - `is_mandatory`: `$this->is_mandatory`
  - `instructions`: `$this->instructions`
  - `parameters`: `$this->whenLoaded('parameters', fn(): array => $this->parameters->map(static fn(QiCheckParameter $parameter): array => ['id' => $parameter->id, 'sequence' => $parameter->sequence, 'name' => $parameter->name, 'check_type' => $parameter->check_type, 'nominal_value' => $parameter->nominal_value === null ? null : (float) $parameter->nominal_value, 'lower_limit' => $parameter->lowerLimit(), 'upper_limit' => $parameter->upperLimit(), 'unit' => $parameter->unit, 'is_critical' => $parameter->is_critical, 'instrument_type' => $parameter->instrument_type])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/quality/control-plans-aql`

- **Route Name**: `qi.plans.aql`
- **Action**: `Modules\QualityInspection\Http\Controllers\ControlPlanController@aql`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\QualityInspection\Http\Requests\AqlPreviewRequest`
  - **Regole**:
    - `lot_size`: `['required', 'integer', 'min:1', 'max:100000000']`
    - `aql`: `['required', 'numeric', Rule::in(AqlSamplingPlan::AqlSeries)]`
    - `level`: `['sometimes', Rule::in(['I', 'II', 'III'])]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(AqlSamplingPlan::plan((int) $validated['lot_size'], (float) $validated['aql'], (string) ($validated['level'] ?? 'II')), 'qi.loaded')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/quality/control-plans/{id}`

- **Route Name**: `qi.plans.show`
- **Action**: `Modules\QualityInspection\Http\Controllers\ControlPlanController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\QualityInspection\Http\Resources\ControlPlanResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `version`: `$this->version`
  - `product_id`: `$this->product_id`
  - `product_category_id`: `$this->product_category_id`
  - `trigger_stage`: `$this->trigger_stage`
  - `sampling_method`: `$this->sampling_method`
  - `sampling_every_n`: `$this->sampling_every_n`
  - `aql`: `$this->aql === null ? null : (float) $this->aql`
  - `inspection_level`: `$this->inspection_level`
  - `is_active`: `$this->is_active`
  - `is_mandatory`: `$this->is_mandatory`
  - `instructions`: `$this->instructions`
  - `parameters`: `$this->whenLoaded('parameters', fn(): array => $this->parameters->map(static fn(QiCheckParameter $parameter): array => ['id' => $parameter->id, 'sequence' => $parameter->sequence, 'name' => $parameter->name, 'check_type' => $parameter->check_type, 'nominal_value' => $parameter->nominal_value === null ? null : (float) $parameter->nominal_value, 'lower_limit' => $parameter->lowerLimit(), 'upper_limit' => $parameter->upperLimit(), 'unit' => $parameter->unit, 'is_critical' => $parameter->is_critical, 'instrument_type' => $parameter->instrument_type])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/quality/control-plans/{id}`

- **Route Name**: `qi.plans.update`
- **Action**: `Modules\QualityInspection\Http\Controllers\ControlPlanController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\QualityInspection\Http\Requests\SaveControlPlanRequest`
  - **Regole**:
    - `code`: `[$this->isMethod('PUT') ? 'prohibited' : 'required', 'string', 'max:40']`
    - `name`: `[$required, 'string', 'max:190']`
    - `product_id`: `['nullable', 'uuid', $this->ownRow('products')]`
    - `product_category_id`: `['nullable', 'uuid', 'exists:product_categories,id']`
    - `trigger_stage`: `[$required, Rule::in(TriggerStage::values())]`
    - `sampling_method`: `[$required, Rule::in(SamplingMethod::values())]`
    - `sampling_every_n`: `['nullable', 'integer', 'min:1', 'max:100000']`
    - `aql`: `['nullable', 'numeric', Rule::in(AqlSamplingPlan::AqlSeries)]`
    - `inspection_level`: `['sometimes', Rule::in(['I', 'II', 'III'])]`
    - `is_active`: `['sometimes', 'boolean']`
    - `is_mandatory`: `['sometimes', 'boolean']`
    - `instructions`: `['nullable', 'string', 'max:4000']`
    - `parameters`: `['sometimes', 'array', 'max:200']`
    - `parameters.*.name`: `['required', 'string', 'max:190']`
    - `parameters.*.check_type`: `['required', Rule::in(CheckType::values())]`
    - `parameters.*.nominal_value`: `['nullable', 'numeric']`
    - `parameters.*.lower_limit`: `['nullable', 'numeric']`
    - `parameters.*.upper_limit`: `['nullable', 'numeric']`
    - `parameters.*.unit`: `['nullable', 'string', 'max:20']`
    - `parameters.*.is_critical`: `['sometimes', 'boolean']`
    - `parameters.*.instrument_type`: `['nullable', 'string', 'max:80']`
    - `parameters.*.sequence`: `['sometimes', 'integer', 'min:1']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\QualityInspection\Http\Resources\ControlPlanResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `version`: `$this->version`
  - `product_id`: `$this->product_id`
  - `product_category_id`: `$this->product_category_id`
  - `trigger_stage`: `$this->trigger_stage`
  - `sampling_method`: `$this->sampling_method`
  - `sampling_every_n`: `$this->sampling_every_n`
  - `aql`: `$this->aql === null ? null : (float) $this->aql`
  - `inspection_level`: `$this->inspection_level`
  - `is_active`: `$this->is_active`
  - `is_mandatory`: `$this->is_mandatory`
  - `instructions`: `$this->instructions`
  - `parameters`: `$this->whenLoaded('parameters', fn(): array => $this->parameters->map(static fn(QiCheckParameter $parameter): array => ['id' => $parameter->id, 'sequence' => $parameter->sequence, 'name' => $parameter->name, 'check_type' => $parameter->check_type, 'nominal_value' => $parameter->nominal_value === null ? null : (float) $parameter->nominal_value, 'lower_limit' => $parameter->lowerLimit(), 'upper_limit' => $parameter->upperLimit(), 'unit' => $parameter->unit, 'is_critical' => $parameter->is_critical, 'instrument_type' => $parameter->instrument_type])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/quality/control-plans/{id}`

- **Route Name**: `qi.plans.destroy`
- **Action**: `Modules\QualityInspection\Http\Controllers\ControlPlanController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, 'qi.deleted')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/quality/control-plans/{id}/new-version`

- **Route Name**: `qi.plans.version`
- **Action**: `Modules\QualityInspection\Http\Controllers\ControlPlanController@newVersion`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 201, 401, 403, 404)
- **JsonResource**: `Modules\QualityInspection\Http\Resources\ControlPlanResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `version`: `$this->version`
  - `product_id`: `$this->product_id`
  - `product_category_id`: `$this->product_category_id`
  - `trigger_stage`: `$this->trigger_stage`
  - `sampling_method`: `$this->sampling_method`
  - `sampling_every_n`: `$this->sampling_every_n`
  - `aql`: `$this->aql === null ? null : (float) $this->aql`
  - `inspection_level`: `$this->inspection_level`
  - `is_active`: `$this->is_active`
  - `is_mandatory`: `$this->is_mandatory`
  - `instructions`: `$this->instructions`
  - `parameters`: `$this->whenLoaded('parameters', fn(): array => $this->parameters->map(static fn(QiCheckParameter $parameter): array => ['id' => $parameter->id, 'sequence' => $parameter->sequence, 'name' => $parameter->name, 'check_type' => $parameter->check_type, 'nominal_value' => $parameter->nominal_value === null ? null : (float) $parameter->nominal_value, 'lower_limit' => $parameter->lowerLimit(), 'upper_limit' => $parameter->upperLimit(), 'unit' => $parameter->unit, 'is_critical' => $parameter->is_critical, 'instrument_type' => $parameter->instrument_type])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/quality/copq-analytics`

- **Route Name**: `qi.copq`
- **Action**: `Modules\QualityInspection\Http\Controllers\AnalyticsController@copq`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\QualityInspection\Http\Requests\CopqAnalyticsRequest`
  - **Regole**:
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`
    - `product_id`: `['nullable', 'uuid']`
    - `supplier_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($service->analytics(new GetCopqAnalyticsQuery(from: $data['from'] ?? null, to: $data['to'] ?? null, productId: $data['product_id'] ?? null, supplierId: $data['supplier_id'] ?? null)), 'qi.loaded')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/quality/eight-d`

- **Route Name**: `qi.eight-d.index`
- **Action**: `Modules\QualityInspection\Http\Controllers\EightDController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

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

### `POST /api/v1/quality/eight-d`

- **Route Name**: `qi.eight-d.store`
- **Action**: `Modules\QualityInspection\Http\Controllers\EightDController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\QualityInspection\Http\Requests\SaveEightDRequest`
  - **Regole**:
    - `__raw__`: `$create = $this->isMethod('POST');
$rules = ['title' => [$create ? 'required' : 'sometimes', 'string', 'max:190'], 'lead_owner_id' => ['nullable', 'uuid', $this->member()], 'team_member_ids' => ['sometimes', 'array', 'max:30'], 'team_member_ids.*' => ['uuid', $this->member()], 'problem_description' => ['sometimes', 'array'], 'problem_description.who' => ['nullable', 'string', 'max:1000'], 'problem_description.what' => ['nullable', 'string', 'max:1000'], 'problem_description.where' => ['nullable', 'string', 'max:1000'], 'problem_description.when' => ['nullable', 'string', 'max:1000'], 'problem_description.why' => ['nullable', 'string', 'max:1000'], 'problem_description.how' => ['nullable', 'string', 'max:1000'], 'problem_description.how_many' => ['nullable', 'string', 'max:1000'], 'five_whys' => ['sometimes', 'array', 'max:7'], 'five_whys.*.why' => ['nullable', 'string', 'max:500'], 'five_whys.*.answer' => ['nullable', 'string', 'max:1000'], 'ishikawa' => ['sometimes', 'array'], 'root_cause_summary' => ['nullable', 'string', 'max:4000'], 'implementation_notes' => ['nullable', 'string', 'max:4000'], 'validation_notes' => ['nullable', 'string', 'max:4000'], 'systemic_notes' => ['nullable', 'string', 'max:4000'], 'effectiveness_check_date' => ['nullable', 'date']];
foreach (FishboneCategory::values() as $category) {
    $rules['ishikawa.' . $category] = ['sometimes', 'array', 'max:20'];
    $rules['ishikawa.' . $category . '.*'] = ['nullable', 'string', 'max:300'];
}
if ($create) {
    $rules['ncr_ids'] = ['required', 'array', 'min:1', 'max:50'];
    $rules['ncr_ids.*'] = ['uuid', $this->ownRow('qi_ncrs')];
}
return $rules;`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\QualityInspection\Http\Resources\EightDResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `title`: `$this->title`
  - `status`: `$this->status`
  - `current_discipline`: `$this->current_discipline`
  - `lead_owner_id`: `$this->lead_owner_id`
  - `team_member_ids`: `$this->team_member_ids ?? []`
  - `problem_description`: `$this->problem_description ?? new stdClass()`
  - `five_whys`: `$this->five_whys ?? []`
  - `ishikawa`: `$this->ishikawa ?? new stdClass()`
  - `root_cause_summary`: `$this->root_cause_summary`
  - `implementation_notes`: `$this->implementation_notes`
  - `validation_notes`: `$this->validation_notes`
  - `systemic_notes`: `$this->systemic_notes`
  - `effectiveness_check_date`: `$this->effectiveness_check_date?->toDateString()`
  - `verification_outcome`: `$this->verification_outcome`
  - `verification_notes`: `$this->verification_notes`
  - `signed_off_by`: `$this->signed_off_by`
  - `signed_off_at`: `$this->signed_off_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `ncrs`: `$this->whenLoaded('ncrs', fn(): array => $this->ncrs->map(static fn(QiNcr $ncr): array => ['id' => $ncr->id, 'number' => $ncr->number, 'title' => $ncr->title, 'severity' => $ncr->severity, 'status' => $ncr->status])->all())`
  - `actions`: `$this->whenLoaded('actions', fn(): array => $this->actions->map(static fn(QiEightDAction $action): array => ['id' => $action->id, 'kind' => $action->kind, 'description' => $action->description, 'assignee_id' => $action->assignee_id, 'due_date' => $action->due_date?->toDateString(), 'status' => $action->status, 'completed_at' => $action->completed_at?->toIso8601String(), 'is_overdue' => $action->due_date !== null && in_array($action->status, ['open', 'in_progress'], true) && $action->due_date->endOfDay()->isPast()])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/quality/eight-d/{id}`

- **Route Name**: `qi.eight-d.show`
- **Action**: `Modules\QualityInspection\Http\Controllers\EightDController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\QualityInspection\Http\Resources\EightDResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `title`: `$this->title`
  - `status`: `$this->status`
  - `current_discipline`: `$this->current_discipline`
  - `lead_owner_id`: `$this->lead_owner_id`
  - `team_member_ids`: `$this->team_member_ids ?? []`
  - `problem_description`: `$this->problem_description ?? new stdClass()`
  - `five_whys`: `$this->five_whys ?? []`
  - `ishikawa`: `$this->ishikawa ?? new stdClass()`
  - `root_cause_summary`: `$this->root_cause_summary`
  - `implementation_notes`: `$this->implementation_notes`
  - `validation_notes`: `$this->validation_notes`
  - `systemic_notes`: `$this->systemic_notes`
  - `effectiveness_check_date`: `$this->effectiveness_check_date?->toDateString()`
  - `verification_outcome`: `$this->verification_outcome`
  - `verification_notes`: `$this->verification_notes`
  - `signed_off_by`: `$this->signed_off_by`
  - `signed_off_at`: `$this->signed_off_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `ncrs`: `$this->whenLoaded('ncrs', fn(): array => $this->ncrs->map(static fn(QiNcr $ncr): array => ['id' => $ncr->id, 'number' => $ncr->number, 'title' => $ncr->title, 'severity' => $ncr->severity, 'status' => $ncr->status])->all())`
  - `actions`: `$this->whenLoaded('actions', fn(): array => $this->actions->map(static fn(QiEightDAction $action): array => ['id' => $action->id, 'kind' => $action->kind, 'description' => $action->description, 'assignee_id' => $action->assignee_id, 'due_date' => $action->due_date?->toDateString(), 'status' => $action->status, 'completed_at' => $action->completed_at?->toIso8601String(), 'is_overdue' => $action->due_date !== null && in_array($action->status, ['open', 'in_progress'], true) && $action->due_date->endOfDay()->isPast()])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/quality/eight-d/{id}`

- **Route Name**: `qi.eight-d.update`
- **Action**: `Modules\QualityInspection\Http\Controllers\EightDController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\QualityInspection\Http\Requests\SaveEightDRequest`
  - **Regole**:
    - `__raw__`: `$create = $this->isMethod('POST');
$rules = ['title' => [$create ? 'required' : 'sometimes', 'string', 'max:190'], 'lead_owner_id' => ['nullable', 'uuid', $this->member()], 'team_member_ids' => ['sometimes', 'array', 'max:30'], 'team_member_ids.*' => ['uuid', $this->member()], 'problem_description' => ['sometimes', 'array'], 'problem_description.who' => ['nullable', 'string', 'max:1000'], 'problem_description.what' => ['nullable', 'string', 'max:1000'], 'problem_description.where' => ['nullable', 'string', 'max:1000'], 'problem_description.when' => ['nullable', 'string', 'max:1000'], 'problem_description.why' => ['nullable', 'string', 'max:1000'], 'problem_description.how' => ['nullable', 'string', 'max:1000'], 'problem_description.how_many' => ['nullable', 'string', 'max:1000'], 'five_whys' => ['sometimes', 'array', 'max:7'], 'five_whys.*.why' => ['nullable', 'string', 'max:500'], 'five_whys.*.answer' => ['nullable', 'string', 'max:1000'], 'ishikawa' => ['sometimes', 'array'], 'root_cause_summary' => ['nullable', 'string', 'max:4000'], 'implementation_notes' => ['nullable', 'string', 'max:4000'], 'validation_notes' => ['nullable', 'string', 'max:4000'], 'systemic_notes' => ['nullable', 'string', 'max:4000'], 'effectiveness_check_date' => ['nullable', 'date']];
foreach (FishboneCategory::values() as $category) {
    $rules['ishikawa.' . $category] = ['sometimes', 'array', 'max:20'];
    $rules['ishikawa.' . $category . '.*'] = ['nullable', 'string', 'max:300'];
}
if ($create) {
    $rules['ncr_ids'] = ['required', 'array', 'min:1', 'max:50'];
    $rules['ncr_ids.*'] = ['uuid', $this->ownRow('qi_ncrs')];
}
return $rules;`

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

### `POST /api/v1/quality/eight-d/{id}/actions`

- **Route Name**: `qi.eight-d.actions.store`
- **Action**: `Modules\QualityInspection\Http\Controllers\EightDController@addAction`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\QualityInspection\Http\Requests\EightDActionRequest`
  - **Regole**:
    - `kind`: `[$create ? 'required' : 'prohibited', Rule::in(ActionKind::values())]`
    - `description`: `[$create ? 'required' : 'sometimes', 'string', 'max:1000']`
    - `assignee_id`: `['nullable', 'uuid', $this->member()]`
    - `due_date`: `['nullable', 'date']`
    - `status`: `[$create ? 'prohibited' : 'sometimes', Rule::in(ActionStatus::values())]`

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

### `PUT /api/v1/quality/eight-d/{id}/actions/{actionId}`

- **Route Name**: `qi.eight-d.actions.update`
- **Action**: `Modules\QualityInspection\Http\Controllers\EightDController@updateAction`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: `id`, `actionId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\QualityInspection\Http\Requests\EightDActionRequest`
  - **Regole**:
    - `kind`: `[$create ? 'required' : 'prohibited', Rule::in(ActionKind::values())]`
    - `description`: `[$create ? 'required' : 'sometimes', 'string', 'max:1000']`
    - `assignee_id`: `['nullable', 'uuid', $this->member()]`
    - `due_date`: `['nullable', 'date']`
    - `status`: `[$create ? 'prohibited' : 'sometimes', Rule::in(ActionStatus::values())]`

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

### `DELETE /api/v1/quality/eight-d/{id}/actions/{actionId}`

- **Route Name**: `qi.eight-d.actions.destroy`
- **Action**: `Modules\QualityInspection\Http\Controllers\EightDController@removeAction`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: `id`, `actionId`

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

### `POST /api/v1/quality/eight-d/{id}/advance`

- **Route Name**: `qi.eight-d.advance`
- **Action**: `Modules\QualityInspection\Http\Controllers\EightDController@advance`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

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

### `POST /api/v1/quality/eight-d/{id}/ncrs`

- **Route Name**: `qi.eight-d.ncrs`
- **Action**: `Modules\QualityInspection\Http\Controllers\EightDController@linkNcr`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\QualityInspection\Http\Requests\LinkNcrRequest`
  - **Regole**:
    - `ncr_id`: `['required', 'uuid', $this->ownRow('qi_ncrs')]`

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

### `POST /api/v1/quality/eight-d/{id}/verify`

- **Route Name**: `qi.eight-d.verify`
- **Action**: `Modules\QualityInspection\Http\Controllers\EightDController@verify`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\QualityInspection\Http\Requests\VerifyEightDRequest`
  - **Regole**:
    - `outcome`: `['required', Rule::in([VerificationOutcome::EFFECTIVE->value, VerificationOutcome::NOT_EFFECTIVE->value])]`
    - `notes`: `['nullable', 'string', 'max:4000']`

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

### `GET|HEAD /api/v1/quality/inspection-lookups`

- **Route Name**: `qi.lookups`
- **Action**: `Modules\QualityInspection\Http\Controllers\ControlPlanController@lookups`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['trigger_stages' => TriggerStage::values(), 'sampling_methods' => SamplingMethod::values(), 'check_types' => CheckType::values(), 'aql_levels' => AqlSamplingPlan::AqlSeries, 'inspection_levels' => ['I', 'II', 'III'], 'inspection_statuses' => InspectionStatus::values(), 'inspection_results' => InspectionResult::values(), 'ncr_sources' => NcrSource::values(), 'ncr_severities' => NcrSeverity::values(), 'ncr_dispositions' => NcrDisposition::values(), 'ncr_statuses' => NcrStatus::values(), 'eight_d_statuses' => EightDStatus::values(), 'eight_d_disciplines' => EightDDiscipline::values()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/quality/inspections`

- **Route Name**: `qi.inspections.index`
- **Action**: `Modules\QualityInspection\Http\Controllers\InspectionController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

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

### `POST /api/v1/quality/inspections`

- **Route Name**: `qi.inspections.store`
- **Action**: `Modules\QualityInspection\Http\Controllers\InspectionController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\QualityInspection\Http\Requests\TriggerInspectionRequest`
  - **Regole**:
    - `trigger_stage`: `['required', Rule::in(TriggerStage::values())]`
    - `control_plan_id`: `['nullable', 'uuid', $this->ownRow('qi_control_plans')]`
    - `product_id`: `['nullable', 'uuid', $this->ownRow('products')]`
    - `quantity`: `['required', 'numeric', 'gt:0']`
    - `source_type`: `['nullable', 'string', 'max:60']`
    - `source_id`: `['nullable', 'uuid']`
    - `source_reference`: `['nullable', 'string', 'max:120']`
    - `lot_id`: `['nullable', 'uuid']`
    - `lot_code`: `['nullable', 'string', 'max:80']`
    - `serial_number`: `['nullable', 'string', 'max:80']`
    - `supplier_id`: `['nullable', 'uuid']`
    - `customer_id`: `['nullable', 'uuid']`
    - `inspector_id`: `['nullable', 'uuid', $this->member()]`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\QualityInspection\Http\Resources\InspectionResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `control_plan_id`: `$this->control_plan_id`
  - `plan_version`: `$this->plan_version`
  - `plan`: `$this->whenLoaded('plan', fn(): ?array => $this->plan === null ? null : ['id' => $this->plan->id, 'code' => $this->plan->code, 'name' => $this->plan->name, 'instructions' => $this->plan->instructions, 'sampling_method' => $this->plan->sampling_method])`
  - `trigger_stage`: `$this->trigger_stage`
  - `source_type`: `$this->source_type`
  - `source_id`: `$this->source_id`
  - `source_reference`: `$this->source_reference`
  - `product_id`: `$this->product_id`
  - `lot_id`: `$this->lot_id`
  - `lot_code`: `$this->lot_code`
  - `serial_number`: `$this->serial_number`
  - `supplier_id`: `$this->supplier_id`
  - `customer_id`: `$this->customer_id`
  - `inspector_id`: `$this->inspector_id`
  - `lot_quantity`: `(float) $this->lot_quantity`
  - `sample_size`: `$this->sample_size`
  - `accept_number`: `$this->accept_number`
  - `reject_number`: `$this->reject_number`
  - `inspected_at`: `$this->inspected_at?->toIso8601String()`
  - `status`: `$this->status`
  - `result`: `$this->result`
  - `concession_notes`: `$this->concession_notes`
  - `conceded_by`: `$this->conceded_by`
  - `blocks_release`: `$this->blocks_release`
  - `ncr_id`: `$this->ncr_id`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `parameters`: `$this->when($this->relationLoaded('plan') && $this->plan !== null && $this->plan->relationLoaded('parameters'), fn(): array => $this->plan->parameters->map(static fn(QiCheckParameter $parameter): array => ['id' => $parameter->id, 'sequence' => $parameter->sequence, 'name' => $parameter->name, 'check_type' => $parameter->check_type, 'nominal_value' => $parameter->nominal_value === null ? null : (float) $parameter->nominal_value, 'lower_limit' => $parameter->lowerLimit(), 'upper_limit' => $parameter->upperLimit(), 'unit' => $parameter->unit, 'is_critical' => $parameter->is_critical])->all())`
  - `measurements`: `$this->whenLoaded('measurements', fn(): array => $this->measurements->map(static fn(QiInspectionMeasurement $measurement): array => ['id' => $measurement->id, 'parameter_id' => $measurement->parameter_id, 'sample_index' => $measurement->sample_index, 'measured_value' => $measurement->measured_value === null ? null : (float) $measurement->measured_value, 'passed' => $measurement->passed, 'note' => $measurement->note, 'attachment_name' => $measurement->attachment_name, 'has_attachment' => $measurement->attachment_path !== null])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/quality/inspections/{id}`

- **Route Name**: `qi.inspections.show`
- **Action**: `Modules\QualityInspection\Http\Controllers\InspectionController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\QualityInspection\Http\Resources\InspectionResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `control_plan_id`: `$this->control_plan_id`
  - `plan_version`: `$this->plan_version`
  - `plan`: `$this->whenLoaded('plan', fn(): ?array => $this->plan === null ? null : ['id' => $this->plan->id, 'code' => $this->plan->code, 'name' => $this->plan->name, 'instructions' => $this->plan->instructions, 'sampling_method' => $this->plan->sampling_method])`
  - `trigger_stage`: `$this->trigger_stage`
  - `source_type`: `$this->source_type`
  - `source_id`: `$this->source_id`
  - `source_reference`: `$this->source_reference`
  - `product_id`: `$this->product_id`
  - `lot_id`: `$this->lot_id`
  - `lot_code`: `$this->lot_code`
  - `serial_number`: `$this->serial_number`
  - `supplier_id`: `$this->supplier_id`
  - `customer_id`: `$this->customer_id`
  - `inspector_id`: `$this->inspector_id`
  - `lot_quantity`: `(float) $this->lot_quantity`
  - `sample_size`: `$this->sample_size`
  - `accept_number`: `$this->accept_number`
  - `reject_number`: `$this->reject_number`
  - `inspected_at`: `$this->inspected_at?->toIso8601String()`
  - `status`: `$this->status`
  - `result`: `$this->result`
  - `concession_notes`: `$this->concession_notes`
  - `conceded_by`: `$this->conceded_by`
  - `blocks_release`: `$this->blocks_release`
  - `ncr_id`: `$this->ncr_id`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `parameters`: `$this->when($this->relationLoaded('plan') && $this->plan !== null && $this->plan->relationLoaded('parameters'), fn(): array => $this->plan->parameters->map(static fn(QiCheckParameter $parameter): array => ['id' => $parameter->id, 'sequence' => $parameter->sequence, 'name' => $parameter->name, 'check_type' => $parameter->check_type, 'nominal_value' => $parameter->nominal_value === null ? null : (float) $parameter->nominal_value, 'lower_limit' => $parameter->lowerLimit(), 'upper_limit' => $parameter->upperLimit(), 'unit' => $parameter->unit, 'is_critical' => $parameter->is_critical])->all())`
  - `measurements`: `$this->whenLoaded('measurements', fn(): array => $this->measurements->map(static fn(QiInspectionMeasurement $measurement): array => ['id' => $measurement->id, 'parameter_id' => $measurement->parameter_id, 'sample_index' => $measurement->sample_index, 'measured_value' => $measurement->measured_value === null ? null : (float) $measurement->measured_value, 'passed' => $measurement->passed, 'note' => $measurement->note, 'attachment_name' => $measurement->attachment_name, 'has_attachment' => $measurement->attachment_path !== null])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/quality/inspections/{id}/cancel`

- **Route Name**: `qi.inspections.cancel`
- **Action**: `Modules\QualityInspection\Http\Controllers\InspectionController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\QualityInspection\Http\Resources\InspectionResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `control_plan_id`: `$this->control_plan_id`
  - `plan_version`: `$this->plan_version`
  - `plan`: `$this->whenLoaded('plan', fn(): ?array => $this->plan === null ? null : ['id' => $this->plan->id, 'code' => $this->plan->code, 'name' => $this->plan->name, 'instructions' => $this->plan->instructions, 'sampling_method' => $this->plan->sampling_method])`
  - `trigger_stage`: `$this->trigger_stage`
  - `source_type`: `$this->source_type`
  - `source_id`: `$this->source_id`
  - `source_reference`: `$this->source_reference`
  - `product_id`: `$this->product_id`
  - `lot_id`: `$this->lot_id`
  - `lot_code`: `$this->lot_code`
  - `serial_number`: `$this->serial_number`
  - `supplier_id`: `$this->supplier_id`
  - `customer_id`: `$this->customer_id`
  - `inspector_id`: `$this->inspector_id`
  - `lot_quantity`: `(float) $this->lot_quantity`
  - `sample_size`: `$this->sample_size`
  - `accept_number`: `$this->accept_number`
  - `reject_number`: `$this->reject_number`
  - `inspected_at`: `$this->inspected_at?->toIso8601String()`
  - `status`: `$this->status`
  - `result`: `$this->result`
  - `concession_notes`: `$this->concession_notes`
  - `conceded_by`: `$this->conceded_by`
  - `blocks_release`: `$this->blocks_release`
  - `ncr_id`: `$this->ncr_id`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `parameters`: `$this->when($this->relationLoaded('plan') && $this->plan !== null && $this->plan->relationLoaded('parameters'), fn(): array => $this->plan->parameters->map(static fn(QiCheckParameter $parameter): array => ['id' => $parameter->id, 'sequence' => $parameter->sequence, 'name' => $parameter->name, 'check_type' => $parameter->check_type, 'nominal_value' => $parameter->nominal_value === null ? null : (float) $parameter->nominal_value, 'lower_limit' => $parameter->lowerLimit(), 'upper_limit' => $parameter->upperLimit(), 'unit' => $parameter->unit, 'is_critical' => $parameter->is_critical])->all())`
  - `measurements`: `$this->whenLoaded('measurements', fn(): array => $this->measurements->map(static fn(QiInspectionMeasurement $measurement): array => ['id' => $measurement->id, 'parameter_id' => $measurement->parameter_id, 'sample_index' => $measurement->sample_index, 'measured_value' => $measurement->measured_value === null ? null : (float) $measurement->measured_value, 'passed' => $measurement->passed, 'note' => $measurement->note, 'attachment_name' => $measurement->attachment_name, 'has_attachment' => $measurement->attachment_path !== null])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/quality/inspections/{id}/certificates`

- **Route Name**: `qi.certificates.index`
- **Action**: `Modules\QualityInspection\Http\Controllers\InspectionController@certificates`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\QualityInspection\Http\Resources\CertificateResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `inspection_id`: `$this->inspection_id`
  - `certificate_type`: `$this->certificate_type`
  - `locale`: `$this->locale`
  - `file_size`: `$this->file_size`
  - `delivery_note_id`: `$this->delivery_note_id`
  - `generated_at`: `$this->generated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/quality/inspections/{id}/certificates`

- **Route Name**: `qi.certificates.store`
- **Action**: `Modules\QualityInspection\Http\Controllers\InspectionController@generateCertificate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\QualityInspection\Http\Requests\GenerateCertificateRequest`
  - **Regole**:
    - `certificate_type`: `['sometimes', Rule::in(CertificateService::Types)]`
    - `locale`: `['required', 'string', Rule::in(['it', 'it-IT', 'it-CH', 'de', 'de-CH', 'fr', 'fr-CH', 'en'])]`
    - `delivery_note_id`: `['nullable', 'uuid', $this->ownRow('delivery_notes')]`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\QualityInspection\Http\Resources\CertificateResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `inspection_id`: `$this->inspection_id`
  - `certificate_type`: `$this->certificate_type`
  - `locale`: `$this->locale`
  - `file_size`: `$this->file_size`
  - `delivery_note_id`: `$this->delivery_note_id`
  - `generated_at`: `$this->generated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/quality/inspections/{id}/concede`

- **Route Name**: `qi.inspections.concede`
- **Action**: `Modules\QualityInspection\Http\Controllers\InspectionController@concede`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\QualityInspection\Http\Requests\ConcedeInspectionRequest`
  - **Regole**:
    - `concession_notes`: `['required', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\QualityInspection\Http\Resources\InspectionResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `control_plan_id`: `$this->control_plan_id`
  - `plan_version`: `$this->plan_version`
  - `plan`: `$this->whenLoaded('plan', fn(): ?array => $this->plan === null ? null : ['id' => $this->plan->id, 'code' => $this->plan->code, 'name' => $this->plan->name, 'instructions' => $this->plan->instructions, 'sampling_method' => $this->plan->sampling_method])`
  - `trigger_stage`: `$this->trigger_stage`
  - `source_type`: `$this->source_type`
  - `source_id`: `$this->source_id`
  - `source_reference`: `$this->source_reference`
  - `product_id`: `$this->product_id`
  - `lot_id`: `$this->lot_id`
  - `lot_code`: `$this->lot_code`
  - `serial_number`: `$this->serial_number`
  - `supplier_id`: `$this->supplier_id`
  - `customer_id`: `$this->customer_id`
  - `inspector_id`: `$this->inspector_id`
  - `lot_quantity`: `(float) $this->lot_quantity`
  - `sample_size`: `$this->sample_size`
  - `accept_number`: `$this->accept_number`
  - `reject_number`: `$this->reject_number`
  - `inspected_at`: `$this->inspected_at?->toIso8601String()`
  - `status`: `$this->status`
  - `result`: `$this->result`
  - `concession_notes`: `$this->concession_notes`
  - `conceded_by`: `$this->conceded_by`
  - `blocks_release`: `$this->blocks_release`
  - `ncr_id`: `$this->ncr_id`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `parameters`: `$this->when($this->relationLoaded('plan') && $this->plan !== null && $this->plan->relationLoaded('parameters'), fn(): array => $this->plan->parameters->map(static fn(QiCheckParameter $parameter): array => ['id' => $parameter->id, 'sequence' => $parameter->sequence, 'name' => $parameter->name, 'check_type' => $parameter->check_type, 'nominal_value' => $parameter->nominal_value === null ? null : (float) $parameter->nominal_value, 'lower_limit' => $parameter->lowerLimit(), 'upper_limit' => $parameter->upperLimit(), 'unit' => $parameter->unit, 'is_critical' => $parameter->is_critical])->all())`
  - `measurements`: `$this->whenLoaded('measurements', fn(): array => $this->measurements->map(static fn(QiInspectionMeasurement $measurement): array => ['id' => $measurement->id, 'parameter_id' => $measurement->parameter_id, 'sample_index' => $measurement->sample_index, 'measured_value' => $measurement->measured_value === null ? null : (float) $measurement->measured_value, 'passed' => $measurement->passed, 'note' => $measurement->note, 'attachment_name' => $measurement->attachment_name, 'has_attachment' => $measurement->attachment_path !== null])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/quality/inspections/{id}/evidence`

- **Route Name**: `qi.inspections.evidence`
- **Action**: `Modules\QualityInspection\Http\Controllers\InspectionController@evidence`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\QualityInspection\Http\Requests\AttachEvidenceRequest`
  - **Regole**:
    - `parameter_id`: `['required', 'uuid', $this->ownRow('qi_check_parameters')]`
    - `sample_index`: `['sometimes', 'integer', 'min:1']`
    - `file`: `['required', 'file', 'max:10240', 'mimes:jpg,jpeg,png,webp,pdf,doc,docx,xls,xlsx']`
    - `note`: `['nullable', 'string', 'max:500']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\QualityInspection\Http\Resources\InspectionResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `control_plan_id`: `$this->control_plan_id`
  - `plan_version`: `$this->plan_version`
  - `plan`: `$this->whenLoaded('plan', fn(): ?array => $this->plan === null ? null : ['id' => $this->plan->id, 'code' => $this->plan->code, 'name' => $this->plan->name, 'instructions' => $this->plan->instructions, 'sampling_method' => $this->plan->sampling_method])`
  - `trigger_stage`: `$this->trigger_stage`
  - `source_type`: `$this->source_type`
  - `source_id`: `$this->source_id`
  - `source_reference`: `$this->source_reference`
  - `product_id`: `$this->product_id`
  - `lot_id`: `$this->lot_id`
  - `lot_code`: `$this->lot_code`
  - `serial_number`: `$this->serial_number`
  - `supplier_id`: `$this->supplier_id`
  - `customer_id`: `$this->customer_id`
  - `inspector_id`: `$this->inspector_id`
  - `lot_quantity`: `(float) $this->lot_quantity`
  - `sample_size`: `$this->sample_size`
  - `accept_number`: `$this->accept_number`
  - `reject_number`: `$this->reject_number`
  - `inspected_at`: `$this->inspected_at?->toIso8601String()`
  - `status`: `$this->status`
  - `result`: `$this->result`
  - `concession_notes`: `$this->concession_notes`
  - `conceded_by`: `$this->conceded_by`
  - `blocks_release`: `$this->blocks_release`
  - `ncr_id`: `$this->ncr_id`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `parameters`: `$this->when($this->relationLoaded('plan') && $this->plan !== null && $this->plan->relationLoaded('parameters'), fn(): array => $this->plan->parameters->map(static fn(QiCheckParameter $parameter): array => ['id' => $parameter->id, 'sequence' => $parameter->sequence, 'name' => $parameter->name, 'check_type' => $parameter->check_type, 'nominal_value' => $parameter->nominal_value === null ? null : (float) $parameter->nominal_value, 'lower_limit' => $parameter->lowerLimit(), 'upper_limit' => $parameter->upperLimit(), 'unit' => $parameter->unit, 'is_critical' => $parameter->is_critical])->all())`
  - `measurements`: `$this->whenLoaded('measurements', fn(): array => $this->measurements->map(static fn(QiInspectionMeasurement $measurement): array => ['id' => $measurement->id, 'parameter_id' => $measurement->parameter_id, 'sample_index' => $measurement->sample_index, 'measured_value' => $measurement->measured_value === null ? null : (float) $measurement->measured_value, 'passed' => $measurement->passed, 'note' => $measurement->note, 'attachment_name' => $measurement->attachment_name, 'has_attachment' => $measurement->attachment_path !== null])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/quality/inspections/{id}/measurements`

- **Route Name**: `qi.inspections.measurements`
- **Action**: `Modules\QualityInspection\Http\Controllers\InspectionController@measurements`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\QualityInspection\Http\Requests\RecordMeasurementsRequest`
  - **Regole**:
    - `measurements`: `['required', 'array', 'min:1', 'max:2000']`
    - `measurements.*.parameter_id`: `['required', 'uuid', $this->ownRow('qi_check_parameters')]`
    - `measurements.*.sample_index`: `['sometimes', 'integer', 'min:1']`
    - `measurements.*.measured_value`: `['nullable', 'numeric']`
    - `measurements.*.passed`: `['nullable', 'boolean']`
    - `measurements.*.note`: `['nullable', 'string', 'max:500']`
    - `complete`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\QualityInspection\Http\Resources\InspectionResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `control_plan_id`: `$this->control_plan_id`
  - `plan_version`: `$this->plan_version`
  - `plan`: `$this->whenLoaded('plan', fn(): ?array => $this->plan === null ? null : ['id' => $this->plan->id, 'code' => $this->plan->code, 'name' => $this->plan->name, 'instructions' => $this->plan->instructions, 'sampling_method' => $this->plan->sampling_method])`
  - `trigger_stage`: `$this->trigger_stage`
  - `source_type`: `$this->source_type`
  - `source_id`: `$this->source_id`
  - `source_reference`: `$this->source_reference`
  - `product_id`: `$this->product_id`
  - `lot_id`: `$this->lot_id`
  - `lot_code`: `$this->lot_code`
  - `serial_number`: `$this->serial_number`
  - `supplier_id`: `$this->supplier_id`
  - `customer_id`: `$this->customer_id`
  - `inspector_id`: `$this->inspector_id`
  - `lot_quantity`: `(float) $this->lot_quantity`
  - `sample_size`: `$this->sample_size`
  - `accept_number`: `$this->accept_number`
  - `reject_number`: `$this->reject_number`
  - `inspected_at`: `$this->inspected_at?->toIso8601String()`
  - `status`: `$this->status`
  - `result`: `$this->result`
  - `concession_notes`: `$this->concession_notes`
  - `conceded_by`: `$this->conceded_by`
  - `blocks_release`: `$this->blocks_release`
  - `ncr_id`: `$this->ncr_id`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `parameters`: `$this->when($this->relationLoaded('plan') && $this->plan !== null && $this->plan->relationLoaded('parameters'), fn(): array => $this->plan->parameters->map(static fn(QiCheckParameter $parameter): array => ['id' => $parameter->id, 'sequence' => $parameter->sequence, 'name' => $parameter->name, 'check_type' => $parameter->check_type, 'nominal_value' => $parameter->nominal_value === null ? null : (float) $parameter->nominal_value, 'lower_limit' => $parameter->lowerLimit(), 'upper_limit' => $parameter->upperLimit(), 'unit' => $parameter->unit, 'is_critical' => $parameter->is_critical])->all())`
  - `measurements`: `$this->whenLoaded('measurements', fn(): array => $this->measurements->map(static fn(QiInspectionMeasurement $measurement): array => ['id' => $measurement->id, 'parameter_id' => $measurement->parameter_id, 'sample_index' => $measurement->sample_index, 'measured_value' => $measurement->measured_value === null ? null : (float) $measurement->measured_value, 'passed' => $measurement->passed, 'note' => $measurement->note, 'attachment_name' => $measurement->attachment_name, 'has_attachment' => $measurement->attachment_path !== null])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/quality/ncrs`

- **Route Name**: `qi.ncrs.index`
- **Action**: `Modules\QualityInspection\Http\Controllers\NcrController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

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

### `POST /api/v1/quality/ncrs`

- **Route Name**: `qi.ncrs.store`
- **Action**: `Modules\QualityInspection\Http\Controllers\NcrController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\QualityInspection\Http\Requests\OpenNcrRequest`
  - **Regole**:
    - `title`: `['required', 'string', 'max:190']`
    - `description`: `['nullable', 'string', 'max:4000']`
    - `source_type`: `['required', Rule::in(NcrSource::values())]`
    - `severity`: `['required', Rule::in(NcrSeverity::values())]`
    - `inspection_id`: `['nullable', 'uuid', $this->ownRow('qi_inspections')]`
    - `product_id`: `['nullable', 'uuid', $this->ownRow('products')]`
    - `lot_id`: `['nullable', 'uuid']`
    - `lot_code`: `['nullable', 'string', 'max:80']`
    - `serial_number`: `['nullable', 'string', 'max:80']`
    - `supplier_id`: `['nullable', 'uuid']`
    - `customer_id`: `['nullable', 'uuid']`
    - `quantity`: `['required', 'numeric', 'min:0']`
    - `unit`: `['nullable', 'string', 'max:20']`
    - `origin_location_id`: `['nullable', 'uuid']`
    - `unit_cost`: `['nullable', 'numeric', 'min:0']`
    - `currency`: `['nullable', 'string', 'size:3']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\QualityInspection\Http\Resources\NcrResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `source_type`: `$this->source_type`
  - `severity`: `$this->severity`
  - `status`: `$this->status`
  - `disposition`: `$this->disposition`
  - `disposition_notes`: `$this->disposition_notes`
  - `dispositioned_at`: `$this->dispositioned_at?->toIso8601String()`
  - `inspection_id`: `$this->inspection_id`
  - `product_id`: `$this->product_id`
  - `lot_id`: `$this->lot_id`
  - `lot_code`: `$this->lot_code`
  - `serial_number`: `$this->serial_number`
  - `supplier_id`: `$this->supplier_id`
  - `customer_id`: `$this->customer_id`
  - `quantity`: `(float) $this->quantity`
  - `unit`: `$this->unit`
  - `origin_location_id`: `$this->origin_location_id`
  - `quarantine_location_id`: `$this->quarantine_location_id`
  - `is_quarantined`: `$this->is_quarantined`
  - `concession_granted`: `$this->concession_granted`
  - `currency`: `$this->currency`
  - `unit_cost`: `(float) $this->unit_cost`
  - `copq`: `['scrap_cost' => (float) $this->scrap_cost, 'rework_labor_cost' => (float) $this->rework_labor_cost, 'rework_material_cost' => (float) $this->rework_material_cost, 'admin_cost' => (float) $this->admin_cost, 'return_cost' => (float) $this->return_cost, 'total' => (float) $this->total_copq]`
  - `documents`: `['rework_order_id' => $this->rework_order_id, 'scrap_writeoff_id' => $this->scrap_writeoff_id, 'supplier_return_id' => $this->supplier_return_id]`
  - `eight_d`: `$this->whenLoaded('investigations', fn(): array => $this->investigations->map(static fn(QiEightD $investigation): array => ['id' => $investigation->id, 'number' => $investigation->number, 'status' => $investigation->status, 'current_discipline' => $investigation->current_discipline])->all())`
  - `opened_at`: `$this->opened_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/quality/ncrs/{id}`

- **Route Name**: `qi.ncrs.show`
- **Action**: `Modules\QualityInspection\Http\Controllers\NcrController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\QualityInspection\Http\Resources\NcrResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `source_type`: `$this->source_type`
  - `severity`: `$this->severity`
  - `status`: `$this->status`
  - `disposition`: `$this->disposition`
  - `disposition_notes`: `$this->disposition_notes`
  - `dispositioned_at`: `$this->dispositioned_at?->toIso8601String()`
  - `inspection_id`: `$this->inspection_id`
  - `product_id`: `$this->product_id`
  - `lot_id`: `$this->lot_id`
  - `lot_code`: `$this->lot_code`
  - `serial_number`: `$this->serial_number`
  - `supplier_id`: `$this->supplier_id`
  - `customer_id`: `$this->customer_id`
  - `quantity`: `(float) $this->quantity`
  - `unit`: `$this->unit`
  - `origin_location_id`: `$this->origin_location_id`
  - `quarantine_location_id`: `$this->quarantine_location_id`
  - `is_quarantined`: `$this->is_quarantined`
  - `concession_granted`: `$this->concession_granted`
  - `currency`: `$this->currency`
  - `unit_cost`: `(float) $this->unit_cost`
  - `copq`: `['scrap_cost' => (float) $this->scrap_cost, 'rework_labor_cost' => (float) $this->rework_labor_cost, 'rework_material_cost' => (float) $this->rework_material_cost, 'admin_cost' => (float) $this->admin_cost, 'return_cost' => (float) $this->return_cost, 'total' => (float) $this->total_copq]`
  - `documents`: `['rework_order_id' => $this->rework_order_id, 'scrap_writeoff_id' => $this->scrap_writeoff_id, 'supplier_return_id' => $this->supplier_return_id]`
  - `eight_d`: `$this->whenLoaded('investigations', fn(): array => $this->investigations->map(static fn(QiEightD $investigation): array => ['id' => $investigation->id, 'number' => $investigation->number, 'status' => $investigation->status, 'current_discipline' => $investigation->current_discipline])->all())`
  - `opened_at`: `$this->opened_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/quality/ncrs/{id}`

- **Route Name**: `qi.ncrs.update`
- **Action**: `Modules\QualityInspection\Http\Controllers\NcrController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\QualityInspection\Http\Requests\UpdateNcrRequest`
  - **Regole**:
    - `title`: `['sometimes', 'string', 'max:190']`
    - `description`: `['nullable', 'string', 'max:4000']`
    - `severity`: `['sometimes', Rule::in(NcrSeverity::values())]`
    - `quantity`: `['sometimes', 'numeric', 'min:0']`
    - `unit`: `['nullable', 'string', 'max:20']`
    - `unit_cost`: `['sometimes', 'numeric', 'min:0']`
    - `currency`: `['sometimes', 'string', 'size:3']`
    - `scrap_cost`: `['sometimes', 'numeric', 'min:0']`
    - `rework_labor_cost`: `['sometimes', 'numeric', 'min:0']`
    - `rework_material_cost`: `['sometimes', 'numeric', 'min:0']`
    - `admin_cost`: `['sometimes', 'numeric', 'min:0']`
    - `return_cost`: `['sometimes', 'numeric', 'min:0']`
    - `supplier_id`: `['nullable', 'uuid']`
    - `customer_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\QualityInspection\Http\Resources\NcrResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `source_type`: `$this->source_type`
  - `severity`: `$this->severity`
  - `status`: `$this->status`
  - `disposition`: `$this->disposition`
  - `disposition_notes`: `$this->disposition_notes`
  - `dispositioned_at`: `$this->dispositioned_at?->toIso8601String()`
  - `inspection_id`: `$this->inspection_id`
  - `product_id`: `$this->product_id`
  - `lot_id`: `$this->lot_id`
  - `lot_code`: `$this->lot_code`
  - `serial_number`: `$this->serial_number`
  - `supplier_id`: `$this->supplier_id`
  - `customer_id`: `$this->customer_id`
  - `quantity`: `(float) $this->quantity`
  - `unit`: `$this->unit`
  - `origin_location_id`: `$this->origin_location_id`
  - `quarantine_location_id`: `$this->quarantine_location_id`
  - `is_quarantined`: `$this->is_quarantined`
  - `concession_granted`: `$this->concession_granted`
  - `currency`: `$this->currency`
  - `unit_cost`: `(float) $this->unit_cost`
  - `copq`: `['scrap_cost' => (float) $this->scrap_cost, 'rework_labor_cost' => (float) $this->rework_labor_cost, 'rework_material_cost' => (float) $this->rework_material_cost, 'admin_cost' => (float) $this->admin_cost, 'return_cost' => (float) $this->return_cost, 'total' => (float) $this->total_copq]`
  - `documents`: `['rework_order_id' => $this->rework_order_id, 'scrap_writeoff_id' => $this->scrap_writeoff_id, 'supplier_return_id' => $this->supplier_return_id]`
  - `eight_d`: `$this->whenLoaded('investigations', fn(): array => $this->investigations->map(static fn(QiEightD $investigation): array => ['id' => $investigation->id, 'number' => $investigation->number, 'status' => $investigation->status, 'current_discipline' => $investigation->current_discipline])->all())`
  - `opened_at`: `$this->opened_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/quality/ncrs/{id}/close`

- **Route Name**: `qi.ncrs.close`
- **Action**: `Modules\QualityInspection\Http\Controllers\NcrController@close`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\QualityInspection\Http\Resources\NcrResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `source_type`: `$this->source_type`
  - `severity`: `$this->severity`
  - `status`: `$this->status`
  - `disposition`: `$this->disposition`
  - `disposition_notes`: `$this->disposition_notes`
  - `dispositioned_at`: `$this->dispositioned_at?->toIso8601String()`
  - `inspection_id`: `$this->inspection_id`
  - `product_id`: `$this->product_id`
  - `lot_id`: `$this->lot_id`
  - `lot_code`: `$this->lot_code`
  - `serial_number`: `$this->serial_number`
  - `supplier_id`: `$this->supplier_id`
  - `customer_id`: `$this->customer_id`
  - `quantity`: `(float) $this->quantity`
  - `unit`: `$this->unit`
  - `origin_location_id`: `$this->origin_location_id`
  - `quarantine_location_id`: `$this->quarantine_location_id`
  - `is_quarantined`: `$this->is_quarantined`
  - `concession_granted`: `$this->concession_granted`
  - `currency`: `$this->currency`
  - `unit_cost`: `(float) $this->unit_cost`
  - `copq`: `['scrap_cost' => (float) $this->scrap_cost, 'rework_labor_cost' => (float) $this->rework_labor_cost, 'rework_material_cost' => (float) $this->rework_material_cost, 'admin_cost' => (float) $this->admin_cost, 'return_cost' => (float) $this->return_cost, 'total' => (float) $this->total_copq]`
  - `documents`: `['rework_order_id' => $this->rework_order_id, 'scrap_writeoff_id' => $this->scrap_writeoff_id, 'supplier_return_id' => $this->supplier_return_id]`
  - `eight_d`: `$this->whenLoaded('investigations', fn(): array => $this->investigations->map(static fn(QiEightD $investigation): array => ['id' => $investigation->id, 'number' => $investigation->number, 'status' => $investigation->status, 'current_discipline' => $investigation->current_discipline])->all())`
  - `opened_at`: `$this->opened_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/quality/ncrs/{id}/disposition`

- **Route Name**: `qi.ncrs.disposition`
- **Action**: `Modules\QualityInspection\Http\Controllers\NcrController@disposition`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\QualityInspection\Http\Requests\NcrDispositionRequest`
  - **Regole**:
    - `disposition`: `['required', Rule::in(array_values(array_diff(NcrDisposition::values(), [NcrDisposition::PENDING->value])))]`
    - `disposition_notes`: `['nullable', 'string', 'max:2000', 'required_if:disposition,' . NcrDisposition::USE_AS_IS->value]`
    - `scrap_cost`: `['nullable', 'numeric', 'min:0']`
    - `rework_labor_cost`: `['nullable', 'numeric', 'min:0']`
    - `rework_material_cost`: `['nullable', 'numeric', 'min:0']`
    - `admin_cost`: `['nullable', 'numeric', 'min:0']`
    - `return_cost`: `['nullable', 'numeric', 'min:0']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\QualityInspection\Http\Resources\NcrResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `source_type`: `$this->source_type`
  - `severity`: `$this->severity`
  - `status`: `$this->status`
  - `disposition`: `$this->disposition`
  - `disposition_notes`: `$this->disposition_notes`
  - `dispositioned_at`: `$this->dispositioned_at?->toIso8601String()`
  - `inspection_id`: `$this->inspection_id`
  - `product_id`: `$this->product_id`
  - `lot_id`: `$this->lot_id`
  - `lot_code`: `$this->lot_code`
  - `serial_number`: `$this->serial_number`
  - `supplier_id`: `$this->supplier_id`
  - `customer_id`: `$this->customer_id`
  - `quantity`: `(float) $this->quantity`
  - `unit`: `$this->unit`
  - `origin_location_id`: `$this->origin_location_id`
  - `quarantine_location_id`: `$this->quarantine_location_id`
  - `is_quarantined`: `$this->is_quarantined`
  - `concession_granted`: `$this->concession_granted`
  - `currency`: `$this->currency`
  - `unit_cost`: `(float) $this->unit_cost`
  - `copq`: `['scrap_cost' => (float) $this->scrap_cost, 'rework_labor_cost' => (float) $this->rework_labor_cost, 'rework_material_cost' => (float) $this->rework_material_cost, 'admin_cost' => (float) $this->admin_cost, 'return_cost' => (float) $this->return_cost, 'total' => (float) $this->total_copq]`
  - `documents`: `['rework_order_id' => $this->rework_order_id, 'scrap_writeoff_id' => $this->scrap_writeoff_id, 'supplier_return_id' => $this->supplier_return_id]`
  - `eight_d`: `$this->whenLoaded('investigations', fn(): array => $this->investigations->map(static fn(QiEightD $investigation): array => ['id' => $investigation->id, 'number' => $investigation->number, 'status' => $investigation->status, 'current_discipline' => $investigation->current_discipline])->all())`
  - `opened_at`: `$this->opened_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/quality/release-check`

- **Route Name**: `qi.release-check`
- **Action**: `Modules\QualityInspection\Http\Controllers\InspectionController@releaseCheck`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\QualityInspection\Http\Requests\ReleaseCheckRequest`
  - **Regole**:
    - `source_type`: `['required', 'string', 'max:60']`
    - `source_id`: `['required', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(['releasable' => $blocking->isEmpty(), 'blocking' => $blocking->map(static fn(QiInspection $inspection): array => ['id' => $inspection->id, 'number' => $inspection->number, 'status' => $inspection->status, 'result' => $inspection->result])->values()->all()], 'qi.loaded')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/quality/spc-charts`

- **Route Name**: `qi.spc`
- **Action**: `Modules\QualityInspection\Http\Controllers\AnalyticsController@spc`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\QualityInspection\Http\Requests\SpcChartRequest`
  - **Regole**:
    - `parameter_id`: `['required', 'uuid', $this->ownRow('qi_check_parameters')]`
    - `product_id`: `['nullable', 'uuid']`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`
    - `limit`: `['sometimes', 'integer', 'min:1', 'max:500']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($service->chart(new GetSpcControlChartQuery(parameterId: (string) $data['parameter_id'], productId: $data['product_id'] ?? null, from: $data['from'] ?? null, to: $data['to'] ?? null, limit: (int) ($data['limit'] ?? 100))), 'qi.loaded')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

