# Modulo: NOTARY VERTICAL

Totale endpoint: **36**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/notary/archive-returns` | `notary.archive-returns.index` | `Modules\NotaryVertical\Http\Controllers\RepertoryController@returns` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:notary` |
| `POST` | `/api/v1/notary/archive-returns` | `notary.archive-returns.store` | `Modules\NotaryVertical\Http\Controllers\RepertoryController@generate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:notary` |
| `GET|HEAD` | `/api/v1/notary/archive-returns/{id}/export` | `notary.archive-returns.export` | `Modules\NotaryVertical\Http\Controllers\RepertoryController@export` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:notary` |
| `GET|HEAD` | `/api/v1/notary/dashboard` | `notary.dashboard` | `Modules\NotaryVertical\Http\Controllers\SimulatorController@dashboard` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:notary` |
| `GET|HEAD` | `/api/v1/notary/dictionary` | `notary.dictionary.alias` | `Modules\NotaryVertical\Http\Controllers\DictionaryController@dictionary` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:notary` |
| `GET|HEAD` | `/api/v1/notary/dossiers` | `notary.dossiers.index` | `Modules\NotaryVertical\Http\Controllers\DossierController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:notary` |
| `POST` | `/api/v1/notary/dossiers` | `notary.dossiers.store` | `Modules\NotaryVertical\Http\Controllers\DossierController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:notary` |
| `GET|HEAD` | `/api/v1/notary/dossiers/{id}` | `notary.dossiers.show` | `Modules\NotaryVertical\Http\Controllers\DossierController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:notary` |
| `PUT` | `/api/v1/notary/dossiers/{id}` | `notary.dossiers.update` | `Modules\NotaryVertical\Http\Controllers\DossierController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:notary` |
| `PUT` | `/api/v1/notary/dossiers/{id}/aml` | `notary.dossiers.aml` | `Modules\NotaryVertical\Http\Controllers\DossierController@aml` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:notary` |
| `PUT` | `/api/v1/notary/dossiers/{id}/assets` | `notary.dossiers.assets` | `Modules\NotaryVertical\Http\Controllers\DossierController@assets` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:notary` |
| `POST` | `/api/v1/notary/dossiers/{id}/billing/invoice` | `notary.billing.invoice` | `Modules\NotaryVertical\Http\Controllers\BillingController@invoice` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:notary` |
| `POST` | `/api/v1/notary/dossiers/{id}/billing/quote` | `notary.billing.quote` | `Modules\NotaryVertical\Http\Controllers\BillingController@quote` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:notary` |
| `PUT` | `/api/v1/notary/dossiers/{id}/checklist` | `notary.dossiers.checklist` | `Modules\NotaryVertical\Http\Controllers\DossierController@checklist` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:notary` |
| `POST` | `/api/v1/notary/dossiers/{id}/mui` | `notary.mui.generate` | `Modules\NotaryVertical\Http\Controllers\MuiController@generate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:notary` |
| `PUT` | `/api/v1/notary/dossiers/{id}/parties` | `notary.dossiers.parties` | `Modules\NotaryVertical\Http\Controllers\DossierController@parties` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:notary` |
| `POST` | `/api/v1/notary/dossiers/{id}/stipulate` | `notary.dossiers.stipulate` | `Modules\NotaryVertical\Http\Controllers\DossierController@stipulate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:notary` |
| `POST` | `/api/v1/notary/dossiers/{id}/transition` | `notary.dossiers.transition` | `Modules\NotaryVertical\Http\Controllers\DossierController@transition` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:notary` |
| `GET|HEAD` | `/api/v1/notary/ledger/escrows` | `notary.ledger.escrows` | `Modules\NotaryVertical\Http\Controllers\LedgerController@escrows` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:notary` |
| `POST` | `/api/v1/notary/ledger/escrows/{id}/release` | `notary.ledger.escrows.release` | `Modules\NotaryVertical\Http\Controllers\LedgerController@release` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:notary` |
| `POST` | `/api/v1/notary/ledger/interest` | `notary.ledger.interest` | `Modules\NotaryVertical\Http\Controllers\LedgerController@interest` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:notary` |
| `POST` | `/api/v1/notary/ledger/interest/remit` | `notary.ledger.interest.remit` | `Modules\NotaryVertical\Http\Controllers\LedgerController@remit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:notary` |
| `GET|HEAD` | `/api/v1/notary/ledger/movements` | `notary.ledger.movements` | `Modules\NotaryVertical\Http\Controllers\LedgerController@movements` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:notary` |
| `POST` | `/api/v1/notary/ledger/mui-debits` | `notary.ledger.mui-debits` | `Modules\NotaryVertical\Http\Controllers\LedgerController@muiDebit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:notary` |
| `POST` | `/api/v1/notary/ledger/payments` | `notary.ledger.payments` | `Modules\NotaryVertical\Http\Controllers\LedgerController@payment` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:notary` |
| `GET|HEAD` | `/api/v1/notary/ledger/reconciliation` | `notary.ledger.reconciliation` | `Modules\NotaryVertical\Http\Controllers\LedgerController@reconciliation` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:notary` |
| `GET|HEAD` | `/api/v1/notary/mui/{id}` | `notary.mui.show` | `Modules\NotaryVertical\Http\Controllers\MuiController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:notary` |
| `POST` | `/api/v1/notary/mui/{id}/register` | `notary.mui.register` | `Modules\NotaryVertical\Http\Controllers\MuiController@register` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:notary` |
| `POST` | `/api/v1/notary/mui/{id}/reject` | `notary.mui.reject` | `Modules\NotaryVertical\Http\Controllers\MuiController@reject` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:notary` |
| `POST` | `/api/v1/notary/mui/{id}/transcribe` | `notary.mui.transcribe` | `Modules\NotaryVertical\Http\Controllers\MuiController@transcribe` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:notary` |
| `POST` | `/api/v1/notary/mui/{id}/transmit` | `notary.mui.transmit` | `Modules\NotaryVertical\Http\Controllers\MuiController@transmit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:notary` |
| `POST` | `/api/v1/notary/mui/{id}/voltura` | `notary.mui.voltura` | `Modules\NotaryVertical\Http\Controllers\MuiController@voltura` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:notary` |
| `GET|HEAD` | `/api/v1/notary/mui/{id}/xml` | `notary.mui.xml` | `Modules\NotaryVertical\Http\Controllers\MuiController@xml` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:notary` |
| `GET|HEAD` | `/api/v1/notary/repertory` | `notary.repertory.index` | `Modules\NotaryVertical\Http\Controllers\RepertoryController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:notary` |
| `POST` | `/api/v1/notary/simulator/quote` | `notary.simulator.quote` | `Modules\NotaryVertical\Http\Controllers\SimulatorController@quote` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:notary` |
| `GET|HEAD` | `/api/v1/verticals/notary/dictionary` | `notary.dictionary` | `Modules\NotaryVertical\Http\Controllers\DictionaryController@dictionary` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:notary` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/notary/archive-returns`

- **Route Name**: `notary.archive-returns.index`
- **Action**: `Modules\NotaryVertical\Http\Controllers\RepertoryController@returns`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:notary`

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

### `POST /api/v1/notary/archive-returns`

- **Route Name**: `notary.archive-returns.store`
- **Action**: `Modules\NotaryVertical\Http\Controllers\RepertoryController@generate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:notary`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\NotaryVertical\Http\Requests\ArchiveReturnRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `notary_code`: `['required', 'string', 'max:40']`
    - `year`: `['required', 'integer', 'between:2000,2100']`
    - `month`: `['required', 'integer', 'between:1,12']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\NotaryVertical\Http\Resources\ArchiveReturnResource`
  - `id`: `$this->id`
  - `notary_code`: `$this->notary_code`
  - `year`: `$this->year`
  - `month`: `$this->month`
  - `entries_count`: `$this->entries_count`
  - `total_declared_value`: `$this->total_declared_value`
  - `total_repertory_fees`: `$this->total_repertory_fees`
  - `total_archive_tax`: `$this->total_archive_tax`
  - `total_cassa`: `$this->total_cassa`
  - `series_summary`: `$this->series_summary ?? []`
  - `generated_at`: `$this->generated_at->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/notary/archive-returns/{id}/export`

- **Route Name**: `notary.archive-returns.export`
- **Action**: `Modules\NotaryVertical\Http\Controllers\RepertoryController@export`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:notary`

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

### `GET|HEAD /api/v1/notary/dashboard`

- **Route Name**: `notary.dashboard`
- **Action**: `Modules\NotaryVertical\Http\Controllers\SimulatorController@dashboard`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:notary`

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

### `GET|HEAD /api/v1/notary/dictionary`

- **Route Name**: `notary.dictionary.alias`
- **Action**: `Modules\NotaryVertical\Http\Controllers\DictionaryController@dictionary`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:notary`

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

### `GET|HEAD /api/v1/notary/dossiers`

- **Route Name**: `notary.dossiers.index`
- **Action**: `Modules\NotaryVertical\Http\Controllers\DossierController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:notary`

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

### `POST /api/v1/notary/dossiers`

- **Route Name**: `notary.dossiers.store`
- **Action**: `Modules\NotaryVertical\Http\Controllers\DossierController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:notary`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\NotaryVertical\Http\Requests\SaveDossierRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$required = $this->isMethod('POST') ? 'required' : 'sometimes';
$id = $this->route('id');
return $this->scenarioRules() + ['dossier_code' => [$this->isMethod('POST') ? 'nullable' : 'prohibited', 'string', 'max:40', Rule::unique('notary_deed_dossiers', 'dossier_code')->where('tenant_id', $this->tenantId())->ignore($id)], 'jurisdiction' => [$required, Rule::enum(Jurisdiction::class)], 'category' => [$required, Rule::enum(DeedCategory::class)], 'property_scenario' => ['nullable', Rule::enum(PropertyScenario::class)], 'notary_name' => [$required, 'string', 'max:160'], 'notary_code' => [$required, 'string', 'max:40'], 'client_contact_id' => ['nullable', 'uuid', $this->inTenant('contacts')], 'declared_value' => ['nullable', 'numeric', 'min:0', 'max:1000000000'], 'notes' => ['nullable', 'string', 'max:5000']];`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\NotaryVertical\Http\Resources\DossierResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/notary/dossiers/{id}`

- **Route Name**: `notary.dossiers.show`
- **Action**: `Modules\NotaryVertical\Http\Controllers\DossierController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:notary`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\NotaryVertical\Http\Resources\DossierResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/notary/dossiers/{id}`

- **Route Name**: `notary.dossiers.update`
- **Action**: `Modules\NotaryVertical\Http\Controllers\DossierController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:notary`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\NotaryVertical\Http\Requests\SaveDossierRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$required = $this->isMethod('POST') ? 'required' : 'sometimes';
$id = $this->route('id');
return $this->scenarioRules() + ['dossier_code' => [$this->isMethod('POST') ? 'nullable' : 'prohibited', 'string', 'max:40', Rule::unique('notary_deed_dossiers', 'dossier_code')->where('tenant_id', $this->tenantId())->ignore($id)], 'jurisdiction' => [$required, Rule::enum(Jurisdiction::class)], 'category' => [$required, Rule::enum(DeedCategory::class)], 'property_scenario' => ['nullable', Rule::enum(PropertyScenario::class)], 'notary_name' => [$required, 'string', 'max:160'], 'notary_code' => [$required, 'string', 'max:40'], 'client_contact_id' => ['nullable', 'uuid', $this->inTenant('contacts')], 'declared_value' => ['nullable', 'numeric', 'min:0', 'max:1000000000'], 'notes' => ['nullable', 'string', 'max:5000']];`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\NotaryVertical\Http\Resources\DossierResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/notary/dossiers/{id}/aml`

- **Route Name**: `notary.dossiers.aml`
- **Action**: `Modules\NotaryVertical\Http\Controllers\DossierController@aml`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:notary`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\NotaryVertical\Http\Requests\AmlRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `pep`: `['nullable', 'boolean']`
    - `high_risk_country`: `['nullable', 'boolean']`
    - `complex_structure`: `['nullable', 'boolean']`
    - `identity_verified`: `['nullable', 'boolean']`
    - `cash_amount`: `['nullable', 'numeric', 'min:0', 'max:1000000000']`
    - `beneficial_owners`: `['nullable', 'array', 'max:20']`
    - `beneficial_owners.*.name`: `['required', 'string', 'max:200']`
    - `beneficial_owners.*.fiscal_code`: `['nullable', 'string', 'max:40']`
    - `beneficial_owners.*.ownership_percentage`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `sos_flagged`: `['nullable', 'boolean']`
    - `sos_note`: `['nullable', 'string', 'max:5000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\NotaryVertical\Http\Resources\DossierResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/notary/dossiers/{id}/assets`

- **Route Name**: `notary.dossiers.assets`
- **Action**: `Modules\NotaryVertical\Http\Controllers\DossierController@assets`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:notary`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\NotaryVertical\Http\Requests\AssetsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `assets`: `['present', 'array', 'max:50']`
    - `assets.*.asset_type`: `['required', Rule::enum(AssetType::class)]`
    - `assets.*.description`: `['nullable', 'string', 'max:200']`
    - `assets.*.foglio`: `['nullable', 'string', 'max:20']`
    - `assets.*.particella`: `['nullable', 'string', 'max:20']`
    - `assets.*.subalterno`: `['nullable', 'string', 'max:20']`
    - `assets.*.cadastral_category`: `['nullable', 'string', 'max:10']`
    - `assets.*.cadastral_income`: `['nullable', 'numeric', 'min:0', 'max:100000000']`
    - `assets.*.is_appurtenance`: `['nullable', 'boolean']`
    - `assets.*.egrid`: `['nullable', 'string', 'max:40']`
    - `assets.*.grundbuch_folio`: `['nullable', 'string', 'max:40']`
    - `assets.*.zefix_uid`: `['nullable', 'string', 'regex:/^CHE-\d{3}\.\d{3}\.\d{3}$/']`
    - `assets.*.declared_price`: `['nullable', 'numeric', 'min:0', 'max:1000000000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\NotaryVertical\Http\Resources\DossierResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/notary/dossiers/{id}/billing/invoice`

- **Route Name**: `notary.billing.invoice`
- **Action**: `Modules\NotaryVertical\Http\Controllers\BillingController@invoice`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:notary`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 201, 401, 403, 404)
- **JsonResource**: `Modules\NotaryVertical\Http\Resources\BillingDocumentResource`
  - `id`: `$this->id`
  - `dossier_id`: `$this->dossier_id`
  - `kind`: `$this->kind->value`
  - `channel`: `$this->channel`
  - `invoice_id`: `$this->invoice_id`
  - `currency`: `$this->currency`
  - `anticipated_total`: `$this->anticipated_total`
  - `taxable_total`: `$this->taxable_total`
  - `vat_total`: `$this->vat_total`
  - `withholding_total`: `$this->withholding_total`
  - `gross_total`: `$this->gross_total`
  - `payable_total`: `$this->payable_total`
  - `lines`: `$this->lines ?? []`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/notary/dossiers/{id}/billing/quote`

- **Route Name**: `notary.billing.quote`
- **Action**: `Modules\NotaryVertical\Http\Controllers\BillingController@quote`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:notary`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 201, 401, 403, 404)
- **JsonResource**: `Modules\NotaryVertical\Http\Resources\BillingDocumentResource`
  - `id`: `$this->id`
  - `dossier_id`: `$this->dossier_id`
  - `kind`: `$this->kind->value`
  - `channel`: `$this->channel`
  - `invoice_id`: `$this->invoice_id`
  - `currency`: `$this->currency`
  - `anticipated_total`: `$this->anticipated_total`
  - `taxable_total`: `$this->taxable_total`
  - `vat_total`: `$this->vat_total`
  - `withholding_total`: `$this->withholding_total`
  - `gross_total`: `$this->gross_total`
  - `payable_total`: `$this->payable_total`
  - `lines`: `$this->lines ?? []`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `PUT /api/v1/notary/dossiers/{id}/checklist`

- **Route Name**: `notary.dossiers.checklist`
- **Action**: `Modules\NotaryVertical\Http\Controllers\DossierController@checklist`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:notary`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\NotaryVertical\Http\Requests\ChecklistRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `items`: `['present', 'array', 'max:100']`
    - `items.*.item_type`: `['required', Rule::enum(ChecklistItemType::class)]`
    - `items.*.status`: `['required', Rule::enum(ChecklistStatus::class)]`
    - `items.*.reference`: `['nullable', 'string', 'max:120']`
    - `items.*.document_date`: `['nullable', 'date']`
    - `items.*.instrument_kind`: `['nullable', 'string', Rule::in(['assegno_circolare', 'bonifico', 'assegno_bancario', 'contanti'])]`
    - `items.*.serial_number`: `['nullable', 'string', 'max:60']`
    - `items.*.bank_name`: `['nullable', 'string', 'max:120']`
    - `items.*.amount`: `['nullable', 'numeric', 'min:0', 'max:1000000000']`
    - `items.*.notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\NotaryVertical\Http\Resources\DossierResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/notary/dossiers/{id}/mui`

- **Route Name**: `notary.mui.generate`
- **Action**: `Modules\NotaryVertical\Http\Controllers\MuiController@generate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:notary`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 201, 401, 403, 404)
- **JsonResource**: `Modules\NotaryVertical\Http\Resources\MuiResource`
  - `id`: `$this->id`
  - `dossier_id`: `$this->dossier_id`
  - `status`: `$this->status->value`
  - `jurisdiction`: `$this->jurisdiction`
  - `currency`: `$this->currency`
  - `taxes`: `['taxable_base' => $this->taxable_base, 'registration_tax' => $this->registration_tax, 'mortgage_tax' => $this->mortgage_tax, 'cadastral_tax' => $this->cadastral_tax, 'stamp_duty' => $this->stamp_duty, 'mortgage_fee' => $this->mortgage_fee, 'substitute_tax' => $this->substitute_tax, 'first_home_credit' => $this->first_home_credit, 'land_registry_fee' => $this->land_registry_fee, 'transfer_duty' => $this->transfer_duty, 'stamp_emolument' => $this->stamp_emolument, 'real_estate_gain_tax' => $this->real_estate_gain_tax, 'total' => $this->total_taxes]`
  - `has_xml`: `$this->xml_payload !== null`
  - `generated_at`: `$this->generated_at?->toIso8601String()`
  - `transmitted_at`: `$this->transmitted_at?->toIso8601String()`
  - `registration_number`: `$this->registration_number`
  - `registration_date`: `$this->registration_date?->toDateString()`
  - `transcription_note_number`: `$this->transcription_note_number`
  - `transcription_date`: `$this->transcription_date?->toDateString()`
  - `conservatoria`: `$this->conservatoria`
  - `transcription_clean`: `$this->transcription_clean`
  - `cadastral_transfer_reference`: `$this->cadastral_transfer_reference`
  - `rejection_reason`: `$this->rejection_reason`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `PUT /api/v1/notary/dossiers/{id}/parties`

- **Route Name**: `notary.dossiers.parties`
- **Action**: `Modules\NotaryVertical\Http\Controllers\DossierController@parties`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:notary`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\NotaryVertical\Http\Requests\PartiesRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `parties`: `['present', 'array', 'max:50']`
    - `parties.*.role`: `['required', Rule::enum(PartyRole::class)]`
    - `parties.*.name`: `['required', 'string', 'max:200']`
    - `parties.*.fiscal_code`: `['nullable', 'string', 'max:40']`
    - `parties.*.uid`: `['nullable', 'string', 'max:40']`
    - `parties.*.is_company`: `['nullable', 'boolean']`
    - `parties.*.civil_status`: `['nullable', 'string', 'max:40']`
    - `parties.*.marital_regime`: `['nullable', Rule::enum(MaritalRegime::class)]`
    - `parties.*.is_pep`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\NotaryVertical\Http\Resources\DossierResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/notary/dossiers/{id}/stipulate`

- **Route Name**: `notary.dossiers.stipulate`
- **Action**: `Modules\NotaryVertical\Http\Controllers\DossierController@stipulate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:notary`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\NotaryVertical\Http\Requests\StipulateRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `stipulation_at`: `['nullable', 'date']`
    - `collected`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\NotaryVertical\Http\Resources\DossierResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/notary/dossiers/{id}/transition`

- **Route Name**: `notary.dossiers.transition`
- **Action**: `Modules\NotaryVertical\Http\Controllers\DossierController@transition`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:notary`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\NotaryVertical\Http\Requests\TransitionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `status`: `['required', Rule::enum(DossierStatus::class)]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\NotaryVertical\Http\Resources\DossierResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/notary/ledger/escrows`

- **Route Name**: `notary.ledger.escrows`
- **Action**: `Modules\NotaryVertical\Http\Controllers\LedgerController@escrows`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:notary`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\NotaryVertical\Http\Resources\EscrowResource`
  - `id`: `$this->id`
  - `dossier_id`: `$this->dossier_id`
  - `amount`: `$this->amount`
  - `beneficiary`: `$this->beneficiary`
  - `beneficiary_iban`: `$this->beneficiary_iban`
  - `status`: `$this->status->value`
  - `clean_transcription_verified_at`: `$this->clean_transcription_verified_at?->toIso8601String()`
  - `released_at`: `$this->released_at?->toIso8601String()`
  - `interest_accrued`: `$this->interest_accrued`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/notary/ledger/escrows/{id}/release`

- **Route Name**: `notary.ledger.escrows.release`
- **Action**: `Modules\NotaryVertical\Http\Controllers\LedgerController@release`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:notary`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\NotaryVertical\Http\Requests\ReleaseEscrowRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `value_date`: `['required', 'date']`
    - `bank_reference`: `['nullable', 'string', 'max:80']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\NotaryVertical\Http\Resources\EscrowResource`
  - `id`: `$this->id`
  - `dossier_id`: `$this->dossier_id`
  - `amount`: `$this->amount`
  - `beneficiary`: `$this->beneficiary`
  - `beneficiary_iban`: `$this->beneficiary_iban`
  - `status`: `$this->status->value`
  - `clean_transcription_verified_at`: `$this->clean_transcription_verified_at?->toIso8601String()`
  - `released_at`: `$this->released_at?->toIso8601String()`
  - `interest_accrued`: `$this->interest_accrued`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/notary/ledger/interest`

- **Route Name**: `notary.ledger.interest`
- **Action**: `Modules\NotaryVertical\Http\Controllers\LedgerController@interest`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:notary`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\NotaryVertical\Http\Requests\InterestRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `dossier_id`: `['required', 'uuid', $this->inTenant('notary_deed_dossiers')]`
    - `amount`: `['required', 'numeric', 'gt:0', 'max:1000000000']`
    - `value_date`: `['required', 'date']`
    - `escrow_deposit_id`: `['nullable', 'uuid', $this->inTenant('notary_escrow_deposits')]`
    - `bank_reference`: `['nullable', 'string', 'max:80']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\NotaryVertical\Http\Resources\MovementResource`
  - `id`: `$this->id`
  - `dossier_id`: `$this->dossier_id`
  - `movement_type`: `$this->movement_type->value`
  - `bucket`: `$this->bucket->value`
  - `account`: `$this->account->value`
  - `direction`: `$this->direction->value`
  - `amount`: `$this->amount`
  - `value_date`: `$this->value_date->toDateString()`
  - `bank_reference`: `$this->bank_reference`
  - `counterparty`: `$this->counterparty`
  - `mui_submission_id`: `$this->mui_submission_id`
  - `escrow_deposit_id`: `$this->escrow_deposit_id`
  - `payment_group`: `$this->payment_group`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/notary/ledger/interest/remit`

- **Route Name**: `notary.ledger.interest.remit`
- **Action**: `Modules\NotaryVertical\Http\Controllers\LedgerController@remit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:notary`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\NotaryVertical\Http\Requests\InterestRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `dossier_id`: `['required', 'uuid', $this->inTenant('notary_deed_dossiers')]`
    - `amount`: `['required', 'numeric', 'gt:0', 'max:1000000000']`
    - `value_date`: `['required', 'date']`
    - `escrow_deposit_id`: `['nullable', 'uuid', $this->inTenant('notary_escrow_deposits')]`
    - `bank_reference`: `['nullable', 'string', 'max:80']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\NotaryVertical\Http\Resources\MovementResource`
  - `id`: `$this->id`
  - `dossier_id`: `$this->dossier_id`
  - `movement_type`: `$this->movement_type->value`
  - `bucket`: `$this->bucket->value`
  - `account`: `$this->account->value`
  - `direction`: `$this->direction->value`
  - `amount`: `$this->amount`
  - `value_date`: `$this->value_date->toDateString()`
  - `bank_reference`: `$this->bank_reference`
  - `counterparty`: `$this->counterparty`
  - `mui_submission_id`: `$this->mui_submission_id`
  - `escrow_deposit_id`: `$this->escrow_deposit_id`
  - `payment_group`: `$this->payment_group`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/notary/ledger/movements`

- **Route Name**: `notary.ledger.movements`
- **Action**: `Modules\NotaryVertical\Http\Controllers\LedgerController@movements`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:notary`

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

### `POST /api/v1/notary/ledger/mui-debits`

- **Route Name**: `notary.ledger.mui-debits`
- **Action**: `Modules\NotaryVertical\Http\Controllers\LedgerController@muiDebit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:notary`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\NotaryVertical\Http\Requests\MuiDebitRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `dossier_id`: `['required', 'uuid', $this->inTenant('notary_deed_dossiers')]`
    - `mui_submission_id`: `['required', 'uuid', $this->inTenant('notary_mui_submissions')]`
    - `amount`: `['required', 'numeric', 'gt:0', 'max:1000000000']`
    - `value_date`: `['required', 'date']`
    - `bank_reference`: `['nullable', 'string', 'max:80']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\NotaryVertical\Http\Resources\MovementResource`
  - `id`: `$this->id`
  - `dossier_id`: `$this->dossier_id`
  - `movement_type`: `$this->movement_type->value`
  - `bucket`: `$this->bucket->value`
  - `account`: `$this->account->value`
  - `direction`: `$this->direction->value`
  - `amount`: `$this->amount`
  - `value_date`: `$this->value_date->toDateString()`
  - `bank_reference`: `$this->bank_reference`
  - `counterparty`: `$this->counterparty`
  - `mui_submission_id`: `$this->mui_submission_id`
  - `escrow_deposit_id`: `$this->escrow_deposit_id`
  - `payment_group`: `$this->payment_group`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/notary/ledger/payments`

- **Route Name**: `notary.ledger.payments`
- **Action**: `Modules\NotaryVertical\Http\Controllers\LedgerController@payment`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:notary`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\NotaryVertical\Http\Requests\PaymentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `dossier_id`: `['required', 'uuid', $this->inTenant('notary_deed_dossiers')]`
    - `amount`: `['required', 'numeric', 'gt:0', 'max:1000000000']`
    - `tax_advance`: `['nullable', 'numeric', 'min:0', 'max:1000000000']`
    - `price_escrow`: `['nullable', 'numeric', 'min:0', 'max:1000000000']`
    - `fees`: `['nullable', 'numeric', 'min:0', 'max:1000000000']`
    - `value_date`: `['required', 'date']`
    - `bank_reference`: `['nullable', 'string', 'max:80']`
    - `counterparty`: `['nullable', 'string', 'max:160']`
    - `escrow_beneficiary`: `['nullable', 'string', 'max:160']`
    - `escrow_beneficiary_iban`: `['nullable', 'string', 'max:34']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\NotaryVertical\Http\Resources\MovementResource`
  - `id`: `$this->id`
  - `dossier_id`: `$this->dossier_id`
  - `movement_type`: `$this->movement_type->value`
  - `bucket`: `$this->bucket->value`
  - `account`: `$this->account->value`
  - `direction`: `$this->direction->value`
  - `amount`: `$this->amount`
  - `value_date`: `$this->value_date->toDateString()`
  - `bank_reference`: `$this->bank_reference`
  - `counterparty`: `$this->counterparty`
  - `mui_submission_id`: `$this->mui_submission_id`
  - `escrow_deposit_id`: `$this->escrow_deposit_id`
  - `payment_group`: `$this->payment_group`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/notary/ledger/reconciliation`

- **Route Name**: `notary.ledger.reconciliation`
- **Action**: `Modules\NotaryVertical\Http\Controllers\LedgerController@reconciliation`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:notary`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($ledger->reconciliation(), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/notary/mui/{id}`

- **Route Name**: `notary.mui.show`
- **Action**: `Modules\NotaryVertical\Http\Controllers\MuiController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:notary`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\NotaryVertical\Http\Resources\MuiResource`
  - `id`: `$this->id`
  - `dossier_id`: `$this->dossier_id`
  - `status`: `$this->status->value`
  - `jurisdiction`: `$this->jurisdiction`
  - `currency`: `$this->currency`
  - `taxes`: `['taxable_base' => $this->taxable_base, 'registration_tax' => $this->registration_tax, 'mortgage_tax' => $this->mortgage_tax, 'cadastral_tax' => $this->cadastral_tax, 'stamp_duty' => $this->stamp_duty, 'mortgage_fee' => $this->mortgage_fee, 'substitute_tax' => $this->substitute_tax, 'first_home_credit' => $this->first_home_credit, 'land_registry_fee' => $this->land_registry_fee, 'transfer_duty' => $this->transfer_duty, 'stamp_emolument' => $this->stamp_emolument, 'real_estate_gain_tax' => $this->real_estate_gain_tax, 'total' => $this->total_taxes]`
  - `has_xml`: `$this->xml_payload !== null`
  - `generated_at`: `$this->generated_at?->toIso8601String()`
  - `transmitted_at`: `$this->transmitted_at?->toIso8601String()`
  - `registration_number`: `$this->registration_number`
  - `registration_date`: `$this->registration_date?->toDateString()`
  - `transcription_note_number`: `$this->transcription_note_number`
  - `transcription_date`: `$this->transcription_date?->toDateString()`
  - `conservatoria`: `$this->conservatoria`
  - `transcription_clean`: `$this->transcription_clean`
  - `cadastral_transfer_reference`: `$this->cadastral_transfer_reference`
  - `rejection_reason`: `$this->rejection_reason`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/notary/mui/{id}/register`

- **Route Name**: `notary.mui.register`
- **Action**: `Modules\NotaryVertical\Http\Controllers\MuiController@register`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:notary`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\NotaryVertical\Http\Requests\MuiRegisterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `registration_number`: `['required', 'string', 'max:60']`
    - `registration_date`: `['required', 'date']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\NotaryVertical\Http\Resources\MuiResource`
  - `id`: `$this->id`
  - `dossier_id`: `$this->dossier_id`
  - `status`: `$this->status->value`
  - `jurisdiction`: `$this->jurisdiction`
  - `currency`: `$this->currency`
  - `taxes`: `['taxable_base' => $this->taxable_base, 'registration_tax' => $this->registration_tax, 'mortgage_tax' => $this->mortgage_tax, 'cadastral_tax' => $this->cadastral_tax, 'stamp_duty' => $this->stamp_duty, 'mortgage_fee' => $this->mortgage_fee, 'substitute_tax' => $this->substitute_tax, 'first_home_credit' => $this->first_home_credit, 'land_registry_fee' => $this->land_registry_fee, 'transfer_duty' => $this->transfer_duty, 'stamp_emolument' => $this->stamp_emolument, 'real_estate_gain_tax' => $this->real_estate_gain_tax, 'total' => $this->total_taxes]`
  - `has_xml`: `$this->xml_payload !== null`
  - `generated_at`: `$this->generated_at?->toIso8601String()`
  - `transmitted_at`: `$this->transmitted_at?->toIso8601String()`
  - `registration_number`: `$this->registration_number`
  - `registration_date`: `$this->registration_date?->toDateString()`
  - `transcription_note_number`: `$this->transcription_note_number`
  - `transcription_date`: `$this->transcription_date?->toDateString()`
  - `conservatoria`: `$this->conservatoria`
  - `transcription_clean`: `$this->transcription_clean`
  - `cadastral_transfer_reference`: `$this->cadastral_transfer_reference`
  - `rejection_reason`: `$this->rejection_reason`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/notary/mui/{id}/reject`

- **Route Name**: `notary.mui.reject`
- **Action**: `Modules\NotaryVertical\Http\Controllers\MuiController@reject`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:notary`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\NotaryVertical\Http\Requests\MuiRejectRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['required', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\NotaryVertical\Http\Resources\MuiResource`
  - `id`: `$this->id`
  - `dossier_id`: `$this->dossier_id`
  - `status`: `$this->status->value`
  - `jurisdiction`: `$this->jurisdiction`
  - `currency`: `$this->currency`
  - `taxes`: `['taxable_base' => $this->taxable_base, 'registration_tax' => $this->registration_tax, 'mortgage_tax' => $this->mortgage_tax, 'cadastral_tax' => $this->cadastral_tax, 'stamp_duty' => $this->stamp_duty, 'mortgage_fee' => $this->mortgage_fee, 'substitute_tax' => $this->substitute_tax, 'first_home_credit' => $this->first_home_credit, 'land_registry_fee' => $this->land_registry_fee, 'transfer_duty' => $this->transfer_duty, 'stamp_emolument' => $this->stamp_emolument, 'real_estate_gain_tax' => $this->real_estate_gain_tax, 'total' => $this->total_taxes]`
  - `has_xml`: `$this->xml_payload !== null`
  - `generated_at`: `$this->generated_at?->toIso8601String()`
  - `transmitted_at`: `$this->transmitted_at?->toIso8601String()`
  - `registration_number`: `$this->registration_number`
  - `registration_date`: `$this->registration_date?->toDateString()`
  - `transcription_note_number`: `$this->transcription_note_number`
  - `transcription_date`: `$this->transcription_date?->toDateString()`
  - `conservatoria`: `$this->conservatoria`
  - `transcription_clean`: `$this->transcription_clean`
  - `cadastral_transfer_reference`: `$this->cadastral_transfer_reference`
  - `rejection_reason`: `$this->rejection_reason`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/notary/mui/{id}/transcribe`

- **Route Name**: `notary.mui.transcribe`
- **Action**: `Modules\NotaryVertical\Http\Controllers\MuiController@transcribe`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:notary`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\NotaryVertical\Http\Requests\MuiTranscribeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `transcription_note_number`: `['required', 'string', 'max:60']`
    - `transcription_date`: `['required', 'date']`
    - `conservatoria`: `['nullable', 'string', 'max:120']`
    - `clean`: `['required', 'boolean']`
    - `cadastral_transfer_reference`: `['nullable', 'string', 'max:60']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\NotaryVertical\Http\Resources\MuiResource`
  - `id`: `$this->id`
  - `dossier_id`: `$this->dossier_id`
  - `status`: `$this->status->value`
  - `jurisdiction`: `$this->jurisdiction`
  - `currency`: `$this->currency`
  - `taxes`: `['taxable_base' => $this->taxable_base, 'registration_tax' => $this->registration_tax, 'mortgage_tax' => $this->mortgage_tax, 'cadastral_tax' => $this->cadastral_tax, 'stamp_duty' => $this->stamp_duty, 'mortgage_fee' => $this->mortgage_fee, 'substitute_tax' => $this->substitute_tax, 'first_home_credit' => $this->first_home_credit, 'land_registry_fee' => $this->land_registry_fee, 'transfer_duty' => $this->transfer_duty, 'stamp_emolument' => $this->stamp_emolument, 'real_estate_gain_tax' => $this->real_estate_gain_tax, 'total' => $this->total_taxes]`
  - `has_xml`: `$this->xml_payload !== null`
  - `generated_at`: `$this->generated_at?->toIso8601String()`
  - `transmitted_at`: `$this->transmitted_at?->toIso8601String()`
  - `registration_number`: `$this->registration_number`
  - `registration_date`: `$this->registration_date?->toDateString()`
  - `transcription_note_number`: `$this->transcription_note_number`
  - `transcription_date`: `$this->transcription_date?->toDateString()`
  - `conservatoria`: `$this->conservatoria`
  - `transcription_clean`: `$this->transcription_clean`
  - `cadastral_transfer_reference`: `$this->cadastral_transfer_reference`
  - `rejection_reason`: `$this->rejection_reason`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/notary/mui/{id}/transmit`

- **Route Name**: `notary.mui.transmit`
- **Action**: `Modules\NotaryVertical\Http\Controllers\MuiController@transmit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:notary`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\NotaryVertical\Http\Resources\MuiResource`
  - `id`: `$this->id`
  - `dossier_id`: `$this->dossier_id`
  - `status`: `$this->status->value`
  - `jurisdiction`: `$this->jurisdiction`
  - `currency`: `$this->currency`
  - `taxes`: `['taxable_base' => $this->taxable_base, 'registration_tax' => $this->registration_tax, 'mortgage_tax' => $this->mortgage_tax, 'cadastral_tax' => $this->cadastral_tax, 'stamp_duty' => $this->stamp_duty, 'mortgage_fee' => $this->mortgage_fee, 'substitute_tax' => $this->substitute_tax, 'first_home_credit' => $this->first_home_credit, 'land_registry_fee' => $this->land_registry_fee, 'transfer_duty' => $this->transfer_duty, 'stamp_emolument' => $this->stamp_emolument, 'real_estate_gain_tax' => $this->real_estate_gain_tax, 'total' => $this->total_taxes]`
  - `has_xml`: `$this->xml_payload !== null`
  - `generated_at`: `$this->generated_at?->toIso8601String()`
  - `transmitted_at`: `$this->transmitted_at?->toIso8601String()`
  - `registration_number`: `$this->registration_number`
  - `registration_date`: `$this->registration_date?->toDateString()`
  - `transcription_note_number`: `$this->transcription_note_number`
  - `transcription_date`: `$this->transcription_date?->toDateString()`
  - `conservatoria`: `$this->conservatoria`
  - `transcription_clean`: `$this->transcription_clean`
  - `cadastral_transfer_reference`: `$this->cadastral_transfer_reference`
  - `rejection_reason`: `$this->rejection_reason`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/notary/mui/{id}/voltura`

- **Route Name**: `notary.mui.voltura`
- **Action**: `Modules\NotaryVertical\Http\Controllers\MuiController@voltura`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:notary`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\NotaryVertical\Http\Requests\MuiVolturaRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reference`: `['required', 'string', 'max:60']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\NotaryVertical\Http\Resources\MuiResource`
  - `id`: `$this->id`
  - `dossier_id`: `$this->dossier_id`
  - `status`: `$this->status->value`
  - `jurisdiction`: `$this->jurisdiction`
  - `currency`: `$this->currency`
  - `taxes`: `['taxable_base' => $this->taxable_base, 'registration_tax' => $this->registration_tax, 'mortgage_tax' => $this->mortgage_tax, 'cadastral_tax' => $this->cadastral_tax, 'stamp_duty' => $this->stamp_duty, 'mortgage_fee' => $this->mortgage_fee, 'substitute_tax' => $this->substitute_tax, 'first_home_credit' => $this->first_home_credit, 'land_registry_fee' => $this->land_registry_fee, 'transfer_duty' => $this->transfer_duty, 'stamp_emolument' => $this->stamp_emolument, 'real_estate_gain_tax' => $this->real_estate_gain_tax, 'total' => $this->total_taxes]`
  - `has_xml`: `$this->xml_payload !== null`
  - `generated_at`: `$this->generated_at?->toIso8601String()`
  - `transmitted_at`: `$this->transmitted_at?->toIso8601String()`
  - `registration_number`: `$this->registration_number`
  - `registration_date`: `$this->registration_date?->toDateString()`
  - `transcription_note_number`: `$this->transcription_note_number`
  - `transcription_date`: `$this->transcription_date?->toDateString()`
  - `conservatoria`: `$this->conservatoria`
  - `transcription_clean`: `$this->transcription_clean`
  - `cadastral_transfer_reference`: `$this->cadastral_transfer_reference`
  - `rejection_reason`: `$this->rejection_reason`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/notary/mui/{id}/xml`

- **Route Name**: `notary.mui.xml`
- **Action**: `Modules\NotaryVertical\Http\Controllers\MuiController@xml`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:notary`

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

### `GET|HEAD /api/v1/notary/repertory`

- **Route Name**: `notary.repertory.index`
- **Action**: `Modules\NotaryVertical\Http\Controllers\RepertoryController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:notary`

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

### `POST /api/v1/notary/simulator/quote`

- **Route Name**: `notary.simulator.quote`
- **Action**: `Modules\NotaryVertical\Http\Controllers\SimulatorController@quote`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:notary`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\NotaryVertical\Http\Requests\QuoteRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `return $this->scenarioRules() + ['jurisdiction' => ['required', Rule::enum(Jurisdiction::class)], 'category' => ['required', Rule::enum(DeedCategory::class)], 'scenario' => ['nullable', Rule::enum(PropertyScenario::class)], 'price' => ['required', 'numeric', 'min:0', 'max:1000000000'], 'cadastral_income' => ['nullable', 'numeric', 'min:0', 'max:100000000'], 'cadastral_category' => ['nullable', 'string', 'max:10'], 'appurtenances' => ['nullable', 'array', 'max:10'], 'appurtenances.*.category' => ['required', 'string', Rule::in((array) config('notary_vertical.italy.appurtenance_categories'))], 'appurtenances.*.income' => ['required', 'numeric', 'min:0', 'max:100000000']];`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($quote, $this->message('quoted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/verticals/notary/dictionary`

- **Route Name**: `notary.dictionary`
- **Action**: `Modules\NotaryVertical\Http\Controllers\DictionaryController@dictionary`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:notary`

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

