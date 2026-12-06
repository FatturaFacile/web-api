# Modulo: FISCAL ENGINE

Totale endpoint: **11**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/fiscal-engine/countries` | `fiscal-engine.countries` | `Modules\FiscalEngine\Http\Controllers\FiscalEngineController@countries` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_engine,read` |
| `GET|HEAD` | `/api/v1/fiscal-engine/rules` | `fiscal-engine.rules.index` | `Modules\FiscalEngine\Http\Controllers\FiscalRuleController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_engine,read` |
| `POST` | `/api/v1/fiscal-engine/rules` | `fiscal-engine.rules.store` | `Modules\FiscalEngine\Http\Controllers\FiscalRuleController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_engine` |
| `GET|HEAD` | `/api/v1/fiscal-engine/rules/{id}` | `fiscal-engine.rules.show` | `Modules\FiscalEngine\Http\Controllers\FiscalRuleController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_engine,read` |
| `PUT` | `/api/v1/fiscal-engine/rules/{id}` | `fiscal-engine.rules.update` | `Modules\FiscalEngine\Http\Controllers\FiscalRuleController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_engine` |
| `DELETE` | `/api/v1/fiscal-engine/rules/{id}` | `fiscal-engine.rules.destroy` | `Modules\FiscalEngine\Http\Controllers\FiscalRuleController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_engine` |
| `POST` | `/api/v1/fiscal-engine/xml-preflight` | `fiscal-engine.xml-preflight` | `Modules\FiscalEngine\Http\Controllers\FiscalEngineController@preflight` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_engine,read` |
| `GET|HEAD` | `/api/v1/fiscal-engine/xml-schemas` | `fiscal-engine.xml-schemas` | `Modules\FiscalEngine\Http\Controllers\FiscalEngineController@xmlSchemas` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_engine,read` |
| `GET|HEAD` | `/api/v1/fiscal-engine/{country}/stamp-duty` | `fiscal-engine.stamp-duty` | `Modules\FiscalEngine\Http\Controllers\FiscalEngineController@stampDuty` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_engine,read` |
| `GET|HEAD` | `/api/v1/fiscal-engine/{country}/vat-rates` | `fiscal-engine.vat-rates` | `Modules\FiscalEngine\Http\Controllers\FiscalEngineController@vatRates` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_engine,read` |
| `GET|HEAD` | `/api/v1/fiscal-engine/{country}/withholding` | `fiscal-engine.withholding` | `Modules\FiscalEngine\Http\Controllers\FiscalEngineController@withholding` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_engine,read` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/fiscal-engine/countries`

- **Route Name**: `fiscal-engine.countries`
- **Action**: `Modules\FiscalEngine\Http\Controllers\FiscalEngineController@countries`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_engine,read`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($this->engines->countries(), __('fiscal_engine.messages.loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->engines->countries()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fiscal-engine/rules`

- **Route Name**: `fiscal-engine.rules.index`
- **Action**: `Modules\FiscalEngine\Http\Controllers\FiscalRuleController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_engine,read`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FiscalEngine\Http\Requests\LookupFiscalRulesRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `country`: `['sometimes', 'string', 'size:2', 'alpha']`
    - `rule_type`: `['sometimes', Rule::in(FiscalRule::Types)]`
    - `code`: `['sometimes', 'string', 'max:60']`
    - `on`: `['sometimes', 'date_format:Y-m-d']`
    - `per_page`: `['sometimes', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\FiscalEngine\Http\Resources\FiscalRuleResource`
  - `id`: `$this->id`
  - `scope`: `$this->tenant_id === null ? 'global' : 'company'`
  - `country`: `$this->country`
  - `rule_type`: `$this->rule_type`
  - `code`: `$this->code`
  - `value_decimal`: `$this->decimal(6)`
  - `value`: `$this->value`
  - `valid_from`: `$this->valid_from->toDateString()`
  - `valid_to`: `$this->valid_to?->toDateString()`
  - `is_active`: `$this->is_active`
  - `legal_reference`: `$this->legal_reference`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->rules->paginate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fiscal-engine/rules`

- **Route Name**: `fiscal-engine.rules.store`
- **Action**: `Modules\FiscalEngine\Http\Controllers\FiscalRuleController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_engine`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FiscalEngine\Http\Requests\StoreFiscalRuleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `country`: `['required', 'string', 'size:2', 'alpha']`
    - `rule_type`: `['required', Rule::in(FiscalRule::Types)]`
    - `code`: `['required', 'string', 'max:60', 'regex:/^[A-Za-z0-9_.\-]+$/']`
    - `value_decimal`: `['required_without:value', 'nullable', 'numeric', 'between:-9999999999,9999999999']`
    - `value`: `['required_without:value_decimal', 'nullable', 'array']`
    - `valid_from`: `['required', 'date_format:Y-m-d']`
    - `valid_to`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:valid_from']`
    - `is_active`: `['sometimes', 'boolean']`
    - `legal_reference`: `['nullable', 'string', 'max:190']`
    - `notes`: `['nullable', 'string', 'max:255']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\FiscalEngine\Http\Resources\FiscalRuleResource`
  - `id`: `$this->id`
  - `scope`: `$this->tenant_id === null ? 'global' : 'company'`
  - `country`: `$this->country`
  - `rule_type`: `$this->rule_type`
  - `code`: `$this->code`
  - `value_decimal`: `$this->decimal(6)`
  - `value`: `$this->value`
  - `valid_from`: `$this->valid_from->toDateString()`
  - `valid_to`: `$this->valid_to?->toDateString()`
  - `is_active`: `$this->is_active`
  - `legal_reference`: `$this->legal_reference`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->service->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fiscal-engine/rules/{id}`

- **Route Name**: `fiscal-engine.rules.show`
- **Action**: `Modules\FiscalEngine\Http\Controllers\FiscalRuleController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_engine,read`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\FiscalEngine\Http\Resources\FiscalRuleResource`
  - `id`: `$this->id`
  - `scope`: `$this->tenant_id === null ? 'global' : 'company'`
  - `country`: `$this->country`
  - `rule_type`: `$this->rule_type`
  - `code`: `$this->code`
  - `value_decimal`: `$this->decimal(6)`
  - `value`: `$this->value`
  - `valid_from`: `$this->valid_from->toDateString()`
  - `valid_to`: `$this->valid_to?->toDateString()`
  - `is_active`: `$this->is_active`
  - `legal_reference`: `$this->legal_reference`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->rules->findOrFail()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/fiscal-engine/rules/{id}`

- **Route Name**: `fiscal-engine.rules.update`
- **Action**: `Modules\FiscalEngine\Http\Controllers\FiscalRuleController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_engine`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FiscalEngine\Http\Requests\UpdateFiscalRuleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `value_decimal`: `['sometimes', 'nullable', 'numeric', 'between:-9999999999,9999999999']`
    - `value`: `['sometimes', 'nullable', 'array']`
    - `valid_from`: `['sometimes', 'date_format:Y-m-d']`
    - `valid_to`: `['sometimes', 'nullable', 'date_format:Y-m-d', 'after_or_equal:valid_from']`
    - `is_active`: `['sometimes', 'boolean']`
    - `legal_reference`: `['sometimes', 'nullable', 'string', 'max:190']`
    - `notes`: `['sometimes', 'nullable', 'string', 'max:255']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\FiscalEngine\Http\Resources\FiscalRuleResource`
  - `id`: `$this->id`
  - `scope`: `$this->tenant_id === null ? 'global' : 'company'`
  - `country`: `$this->country`
  - `rule_type`: `$this->rule_type`
  - `code`: `$this->code`
  - `value_decimal`: `$this->decimal(6)`
  - `value`: `$this->value`
  - `valid_from`: `$this->valid_from->toDateString()`
  - `valid_to`: `$this->valid_to?->toDateString()`
  - `is_active`: `$this->is_active`
  - `legal_reference`: `$this->legal_reference`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->rules->findOrFail()`, `$this->service->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/fiscal-engine/rules/{id}`

- **Route Name**: `fiscal-engine.rules.destroy`
- **Action**: `Modules\FiscalEngine\Http\Controllers\FiscalRuleController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_engine`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, __('fiscal_engine.messages.deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->rules->findOrFail()`, `$this->service->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fiscal-engine/xml-preflight`

- **Route Name**: `fiscal-engine.xml-preflight`
- **Action**: `Modules\FiscalEngine\Http\Controllers\FiscalEngineController@preflight`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_engine,read`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FiscalEngine\Http\Requests\XmlPreflightRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `xml`: `['required', 'string', 'max:5000000']`
    - `schema`: `['sometimes', 'nullable', 'string', 'max:30']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($pipeline->check($schema, $xml)->toArray(), __('fiscal_engine.messages.preflight_done'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($schema === null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fiscal-engine/xml-schemas`

- **Route Name**: `fiscal-engine.xml-schemas`
- **Action**: `Modules\FiscalEngine\Http\Controllers\FiscalEngineController@xmlSchemas`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_engine,read`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(array_map(static fn(string $schema): array => ['schema' => $schema, 'version' => $registry->get($schema)->version()], $registry->schemas()), __('fiscal_engine.messages.loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fiscal-engine/{country}/stamp-duty`

- **Route Name**: `fiscal-engine.stamp-duty`
- **Action**: `Modules\FiscalEngine\Http\Controllers\FiscalEngineController@stampDuty`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_engine,read`

#### Parametri di Route e Query String
- **Route Params**: `country`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FiscalEngine\Http\Requests\FiscalEngineQueryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `on`: `['sometimes', 'date_format:Y-m-d']`
    - `amount`: `['sometimes', 'numeric', 'min:0', 'max:999999999999']`
    - `code`: `['sometimes', 'string', 'max:60', 'regex:/^[A-Za-z0-9_.\-]+$/']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($this->engines->for($country)->stampDuty((string) $request->validated('amount', '0'), $on) + ['country' => strtoupper($country), 'on' => $on->toDateString()], __('fiscal_engine.messages.loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->engines->for()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fiscal-engine/{country}/vat-rates`

- **Route Name**: `fiscal-engine.vat-rates`
- **Action**: `Modules\FiscalEngine\Http\Controllers\FiscalEngineController@vatRates`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_engine,read`

#### Parametri di Route e Query String
- **Route Params**: `country`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FiscalEngine\Http\Requests\FiscalEngineQueryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `on`: `['sometimes', 'date_format:Y-m-d']`
    - `amount`: `['sometimes', 'numeric', 'min:0', 'max:999999999999']`
    - `code`: `['sometimes', 'string', 'max:60', 'regex:/^[A-Za-z0-9_.\-]+$/']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse(['country' => strtoupper($country), 'on' => $on->toDateString(), 'rates' => $this->engines->for($country)->vatRates($on)], __('fiscal_engine.messages.loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->engines->for()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fiscal-engine/{country}/withholding`

- **Route Name**: `fiscal-engine.withholding`
- **Action**: `Modules\FiscalEngine\Http\Controllers\FiscalEngineController@withholding`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_engine,read`

#### Parametri di Route e Query String
- **Route Params**: `country`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FiscalEngine\Http\Requests\FiscalEngineQueryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `on`: `['sometimes', 'date_format:Y-m-d']`
    - `amount`: `['sometimes', 'numeric', 'min:0', 'max:999999999999']`
    - `code`: `['sometimes', 'string', 'max:60', 'regex:/^[A-Za-z0-9_.\-]+$/']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($this->engines->for($country)->withholding((string) $request->validated('amount', '0'), $code, $on) + ['country' => strtoupper($country), 'on' => $on->toDateString()], __('fiscal_engine.messages.loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->engines->for()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

