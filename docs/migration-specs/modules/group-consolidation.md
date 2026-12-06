# Modulo: GROUP CONSOLIDATION

Totale endpoint: **44**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/group-consolidation/coa-presets` | `group-consolidation.coa-presets` | `Modules\GroupConsolidation\Http\Controllers\DictionaryController@chartPresets` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation` |
| `GET|HEAD` | `/api/v1/group-consolidation/dictionary` | `group-consolidation.dictionary` | `Modules\GroupConsolidation\Http\Controllers\DictionaryController@dictionary` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation` |
| `PUT` | `/api/v1/group-consolidation/inventory-eliminations/{lotId}` | `group-consolidation.lots.update` | `Modules\GroupConsolidation\Http\Controllers\LotController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation` |
| `DELETE` | `/api/v1/group-consolidation/inventory-eliminations/{lotId}` | `group-consolidation.lots.destroy` | `Modules\GroupConsolidation\Http\Controllers\LotController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation` |
| `GET|HEAD` | `/api/v1/group-consolidation/journals/{journalId}` | `group-consolidation.journals.show` | `Modules\GroupConsolidation\Http\Controllers\ReportController@showJournal` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation` |
| `DELETE` | `/api/v1/group-consolidation/journals/{journalId}` | `group-consolidation.journals.destroy` | `Modules\GroupConsolidation\Http\Controllers\ReportController@destroyJournal` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation` |
| `PUT` | `/api/v1/group-consolidation/nodes/{nodeId}` | `group-consolidation.nodes.update` | `Modules\GroupConsolidation\Http\Controllers\NodeController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation` |
| `DELETE` | `/api/v1/group-consolidation/nodes/{nodeId}` | `group-consolidation.nodes.destroy` | `Modules\GroupConsolidation\Http\Controllers\NodeController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation` |
| `GET|HEAD` | `/api/v1/group-consolidation/nodes/{nodeId}/package` | `group-consolidation.package.show` | `Modules\GroupConsolidation\Http\Controllers\PackageController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation` |
| `DELETE` | `/api/v1/group-consolidation/nodes/{nodeId}/package` | `group-consolidation.package.destroy` | `Modules\GroupConsolidation\Http\Controllers\PackageController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation` |
| `POST` | `/api/v1/group-consolidation/nodes/{nodeId}/package/extract` | `group-consolidation.package.extract` | `Modules\GroupConsolidation\Http\Controllers\PackageController@extract` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation` |
| `POST` | `/api/v1/group-consolidation/nodes/{nodeId}/package/import` | `group-consolidation.package.import` | `Modules\GroupConsolidation\Http\Controllers\PackageController@import` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation` |
| `GET|HEAD` | `/api/v1/group-consolidation/perimeters` | `group-consolidation.perimeters.index` | `Modules\GroupConsolidation\Http\Controllers\PerimeterController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation` |
| `POST` | `/api/v1/group-consolidation/perimeters` | `group-consolidation.perimeters.store` | `Modules\GroupConsolidation\Http\Controllers\PerimeterController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation` |
| `GET|HEAD` | `/api/v1/group-consolidation/perimeters/{id}` | `group-consolidation.perimeters.show` | `Modules\GroupConsolidation\Http\Controllers\PerimeterController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation` |
| `PUT` | `/api/v1/group-consolidation/perimeters/{id}` | `group-consolidation.perimeters.update` | `Modules\GroupConsolidation\Http\Controllers\PerimeterController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation` |
| `DELETE` | `/api/v1/group-consolidation/perimeters/{id}` | `group-consolidation.perimeters.destroy` | `Modules\GroupConsolidation\Http\Controllers\PerimeterController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation` |
| `GET|HEAD` | `/api/v1/group-consolidation/perimeters/{id}/account-mappings` | `group-consolidation.mappings.index` | `Modules\GroupConsolidation\Http\Controllers\InputController@mappings` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation` |
| `PUT` | `/api/v1/group-consolidation/perimeters/{id}/account-mappings` | `group-consolidation.mappings.replace` | `Modules\GroupConsolidation\Http\Controllers\InputController@replaceMappings` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation` |
| `GET|HEAD` | `/api/v1/group-consolidation/perimeters/{id}/audit-trail` | `group-consolidation.perimeters.audit-trail` | `Modules\GroupConsolidation\Http\Controllers\PerimeterController@auditTrail` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation` |
| `POST` | `/api/v1/group-consolidation/perimeters/{id}/execute` | `group-consolidation.perimeters.execute` | `Modules\GroupConsolidation\Http\Controllers\PerimeterController@execute` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation` |
| `GET|HEAD` | `/api/v1/group-consolidation/perimeters/{id}/export/xbrl` | `group-consolidation.export.xbrl` | `Modules\GroupConsolidation\Http\Controllers\ReportController@exportXbrl` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation` |
| `GET|HEAD` | `/api/v1/group-consolidation/perimeters/{id}/export/xlsx` | `group-consolidation.export.xlsx` | `Modules\GroupConsolidation\Http\Controllers\ReportController@exportXlsx` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation` |
| `POST` | `/api/v1/group-consolidation/perimeters/{id}/finalize` | `group-consolidation.perimeters.finalize` | `Modules\GroupConsolidation\Http\Controllers\PerimeterController@finalize` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation` |
| `GET|HEAD` | `/api/v1/group-consolidation/perimeters/{id}/fx-rates` | `group-consolidation.rates.index` | `Modules\GroupConsolidation\Http\Controllers\InputController@rates` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation` |
| `PUT` | `/api/v1/group-consolidation/perimeters/{id}/fx-rates` | `group-consolidation.rates.replace` | `Modules\GroupConsolidation\Http\Controllers\InputController@replaceRates` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation` |
| `GET|HEAD` | `/api/v1/group-consolidation/perimeters/{id}/goodwill` | `group-consolidation.goodwill` | `Modules\GroupConsolidation\Http\Controllers\ReportController@goodwill` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation` |
| `POST` | `/api/v1/group-consolidation/perimeters/{id}/goodwill/{nodeId}/impairments` | `group-consolidation.goodwill.impairment` | `Modules\GroupConsolidation\Http\Controllers\ReportController@impairment` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation` |
| `GET|HEAD` | `/api/v1/group-consolidation/perimeters/{id}/inventory-eliminations` | `group-consolidation.lots.index` | `Modules\GroupConsolidation\Http\Controllers\LotController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation` |
| `POST` | `/api/v1/group-consolidation/perimeters/{id}/inventory-eliminations` | `group-consolidation.lots.store` | `Modules\GroupConsolidation\Http\Controllers\LotController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation` |
| `POST` | `/api/v1/group-consolidation/perimeters/{id}/inventory-eliminations/calculate` | `group-consolidation.lots.calculate` | `Modules\GroupConsolidation\Http\Controllers\LotController@calculate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation` |
| `POST` | `/api/v1/group-consolidation/perimeters/{id}/inventory-eliminations/import-sources` | `group-consolidation.lots.import-sources` | `Modules\GroupConsolidation\Http\Controllers\LotController@importSources` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation` |
| `GET|HEAD` | `/api/v1/group-consolidation/perimeters/{id}/journals` | `group-consolidation.journals.index` | `Modules\GroupConsolidation\Http\Controllers\ReportController@journals` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation` |
| `POST` | `/api/v1/group-consolidation/perimeters/{id}/journals` | `group-consolidation.journals.store` | `Modules\GroupConsolidation\Http\Controllers\ReportController@storeJournal` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation` |
| `GET|HEAD` | `/api/v1/group-consolidation/perimeters/{id}/matrix` | `group-consolidation.matrix` | `Modules\GroupConsolidation\Http\Controllers\ReportController@matrix` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation` |
| `GET|HEAD` | `/api/v1/group-consolidation/perimeters/{id}/matrix/cell` | `group-consolidation.matrix.cell` | `Modules\GroupConsolidation\Http\Controllers\ReportController@cell` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation` |
| `GET|HEAD` | `/api/v1/group-consolidation/perimeters/{id}/nodes` | `group-consolidation.nodes.index` | `Modules\GroupConsolidation\Http\Controllers\NodeController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation` |
| `POST` | `/api/v1/group-consolidation/perimeters/{id}/nodes` | `group-consolidation.nodes.store` | `Modules\GroupConsolidation\Http\Controllers\NodeController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation` |
| `GET|HEAD` | `/api/v1/group-consolidation/perimeters/{id}/ownership-tree` | `group-consolidation.nodes.tree` | `Modules\GroupConsolidation\Http\Controllers\NodeController@tree` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation` |
| `GET|HEAD` | `/api/v1/group-consolidation/perimeters/{id}/reconciliation` | `group-consolidation.reconciliation` | `Modules\GroupConsolidation\Http\Controllers\ReportController@reconciliation` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation` |
| `POST` | `/api/v1/group-consolidation/perimeters/{id}/reopen` | `group-consolidation.perimeters.reopen` | `Modules\GroupConsolidation\Http\Controllers\PerimeterController@reopen` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation` |
| `GET|HEAD` | `/api/v1/group-consolidation/perimeters/{id}/statements` | `group-consolidation.statements` | `Modules\GroupConsolidation\Http\Controllers\ReportController@statements` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation` |
| `GET|HEAD` | `/api/v1/group-consolidation/perimeters/{id}/translation` | `group-consolidation.translation` | `Modules\GroupConsolidation\Http\Controllers\ReportController@translation` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation` |
| `GET|HEAD` | `/api/v1/group-consolidation/perimeters/{id}/validation` | `group-consolidation.perimeters.validation` | `Modules\GroupConsolidation\Http\Controllers\PerimeterController@validation` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/group-consolidation/coa-presets`

- **Route Name**: `group-consolidation.coa-presets`
- **Action**: `Modules\GroupConsolidation\Http\Controllers\DictionaryController@chartPresets`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `standard`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($queries->chartPresets($request->query('standard') !== null ? (string) $request->query('standard') : null), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/group-consolidation/dictionary`

- **Route Name**: `group-consolidation.dictionary`
- **Action**: `Modules\GroupConsolidation\Http\Controllers\DictionaryController@dictionary`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($queries->dictionary(), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/group-consolidation/inventory-eliminations/{lotId}`

- **Route Name**: `group-consolidation.lots.update`
- **Action**: `Modules\GroupConsolidation\Http\Controllers\LotController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation`

#### Parametri di Route e Query String
- **Route Params**: `lotId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GroupConsolidation\Http\Requests\SaveLotRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `kind`: `[$presence, Rule::in(LotKind::values())]`
    - `seller_node_id`: `[$presence, 'uuid']`
    - `buyer_node_id`: `[$presence, 'uuid', 'different:seller_node_id']`
    - `item_reference`: `[$presence, 'string', 'max:160']`
    - `lot_reference`: `['nullable', 'string', 'max:160']`
    - `original_quantity`: `['sometimes', 'numeric', 'min:0']`
    - `remaining_quantity`: `['sometimes', 'numeric', 'min:0']`
    - `unit_transfer_price`: `['sometimes', 'numeric', 'min:0']`
    - `remaining_value`: `['sometimes', 'numeric', 'min:0']`
    - `seller_carrying_value`: `['nullable', 'numeric', 'min:0']`
    - `seller_margin_pct`: `['sometimes', 'numeric', 'between:-100,100']`
    - `useful_life_years`: `['nullable', 'integer', 'between:1,60']`
    - `years_elapsed`: `['nullable', 'numeric', 'between:0,60']`
    - `buyer_tax_rate_pct`: `['sometimes', 'numeric', 'between:0,100']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\GroupConsolidation\Http\Resources\LotResource`
  - `id`: `(string) $this->id`
  - `kind`: `$this->kind->value`
  - `source`: `$this->source->value`
  - `seller_node_id`: `(string) $this->seller_node_id`
  - `buyer_node_id`: `(string) $this->buyer_node_id`
  - `seller_name`: `$names[(string) $this->seller_node_id] ?? null`
  - `buyer_name`: `$names[(string) $this->buyer_node_id] ?? null`
  - `item_reference`: `$this->item_reference`
  - `lot_reference`: `$this->lot_reference`
  - `original_quantity`: `(string) $this->original_quantity`
  - `remaining_quantity`: `(string) $this->remaining_quantity`
  - `unit_transfer_price`: `(string) $this->unit_transfer_price`
  - `remaining_value`: `(string) $this->remaining_value`
  - `seller_carrying_value`: `$this->seller_carrying_value !== null ? (string) $this->seller_carrying_value : null`
  - `seller_margin_pct`: `(string) $this->seller_margin_pct`
  - `useful_life_years`: `$this->useful_life_years`
  - `years_elapsed`: `$this->years_elapsed !== null ? (string) $this->years_elapsed : null`
  - `buyer_tax_rate_pct`: `(string) $this->buyer_tax_rate_pct`
  - `upi_amount`: `(string) $this->upi_amount`
  - `dta_amount`: `(string) $this->dta_amount`
  - `depreciation_adjustment`: `(string) $this->depreciation_adjustment`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/group-consolidation/inventory-eliminations/{lotId}`

- **Route Name**: `group-consolidation.lots.destroy`
- **Action**: `Modules\GroupConsolidation\Http\Controllers\LotController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation`

#### Parametri di Route e Query String
- **Route Params**: `lotId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('lot_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/group-consolidation/journals/{journalId}`

- **Route Name**: `group-consolidation.journals.show`
- **Action**: `Modules\GroupConsolidation\Http\Controllers\ReportController@showJournal`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation`

#### Parametri di Route e Query String
- **Route Params**: `journalId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\GroupConsolidation\Http\Resources\JournalResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'lines'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/group-consolidation/journals/{journalId}`

- **Route Name**: `group-consolidation.journals.destroy`
- **Action**: `Modules\GroupConsolidation\Http\Controllers\ReportController@destroyJournal`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation`

#### Parametri di Route e Query String
- **Route Params**: `journalId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('journal_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/group-consolidation/nodes/{nodeId}`

- **Route Name**: `group-consolidation.nodes.update`
- **Action**: `Modules\GroupConsolidation\Http\Controllers\NodeController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation`

#### Parametri di Route e Query String
- **Route Params**: `nodeId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GroupConsolidation\Http\Requests\SaveNodeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `parent_node_id`: `['nullable', 'uuid']`
    - `code`: `[$presence, 'string', 'max:40']`
    - `name`: `[$presence, 'string', 'max:160']`
    - `company_tenant_id`: `['nullable', 'uuid']`
    - `country`: `[$presence, 'string', 'size:2']`
    - `functional_currency`: `[$presence, Rule::in(['CHF', 'EUR', 'USD', 'GBP'])]`
    - `direct_ownership_pct`: `['nullable', 'numeric', 'gt:0', 'max:100']`
    - `consolidation_method`: `['nullable', Rule::in(ConsolidationMethod::values())]`
    - `acquisition_date`: `['nullable', 'date_format:Y-m-d']`
    - `acquisition_cost`: `['sometimes', 'numeric', 'min:0']`
    - `net_equity_at_acquisition`: `['sometimes', 'numeric']`
    - `fair_value_stepup`: `['sometimes', 'numeric', 'min:0']`
    - `goodwill_policy`: `['sometimes', Rule::in(GoodwillPolicy::values())]`
    - `goodwill_amortization_years`: `['nullable', 'integer', 'between:5,10']`
    - `tax_rate_pct`: `['sometimes', 'numeric', 'between:0,100']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\GroupConsolidation\Http\Resources\NodeResource`
  - `id`: `(string) $this->id`
  - `perimeter_id`: `(string) $this->perimeter_id`
  - `parent_node_id`: `$this->parent_node_id !== null ? (string) $this->parent_node_id : null`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `company_tenant_id`: `$this->company_tenant_id !== null ? (string) $this->company_tenant_id : null`
  - `is_external`: `(bool) $this->is_external`
  - `country`: `$this->country`
  - `functional_currency`: `$this->functional_currency`
  - `direct_ownership_pct`: `(string) $this->direct_ownership_pct`
  - `effective_ownership_pct`: `(string) $this->effective_ownership_pct`
  - `nci_pct`: `(string) $this->nci_pct`
  - `consolidation_method`: `$this->consolidation_method->value`
  - `acquisition_date`: `$this->acquisition_date?->toDateString()`
  - `acquisition_cost`: `(string) $this->acquisition_cost`
  - `net_equity_at_acquisition`: `(string) $this->net_equity_at_acquisition`
  - `fair_value_stepup`: `(string) $this->fair_value_stepup`
  - `goodwill_policy`: `$this->goodwill_policy->value`
  - `goodwill_amortization_years`: `$this->goodwill_amortization_years`
  - `tax_rate_pct`: `(string) $this->tax_rate_pct`
  - `has_package`: `$package !== null`
  - `package_source`: `$package?->source->value`
  - `package_balanced`: `$package?->is_balanced`
  - `children`: `$this->whenLoaded('children', fn() => self::collection($this->children)->resolve($request))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/group-consolidation/nodes/{nodeId}`

- **Route Name**: `group-consolidation.nodes.destroy`
- **Action**: `Modules\GroupConsolidation\Http\Controllers\NodeController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation`

#### Parametri di Route e Query String
- **Route Params**: `nodeId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('node_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/group-consolidation/nodes/{nodeId}/package`

- **Route Name**: `group-consolidation.package.show`
- **Action**: `Modules\GroupConsolidation\Http\Controllers\PackageController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation`

#### Parametri di Route e Query String
- **Route Params**: `nodeId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\GroupConsolidation\Http\Resources\PackageResource`
  - `id`: `(string) $this->id`
  - `node_id`: `(string) $this->node_id`
  - `source`: `$this->source->value`
  - `currency`: `$this->currency`
  - `file_name`: `$this->file_name`
  - `imported_at`: `$this->imported_at->toIso8601String()`
  - `lines_count`: `(int) $this->lines_count`
  - `total_debit`: `(string) $this->total_debit`
  - `total_credit`: `(string) $this->total_credit`
  - `is_balanced`: `(bool) $this->is_balanced`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn(ConsReportingPackageLine $line): array => ['id' => (string) $line->id, 'account_code' => $line->account_code, 'account_name' => $line->account_name, 'group_account_code' => $line->group_account_code, 'nature' => $line->nature->value, 'debit' => (string) $line->debit, 'credit' => (string) $line->credit, 'balance' => (string) $line->balance, 'opening_balance' => $line->opening_balance !== null ? (string) $line->opening_balance : null, 'counterparty_node_id' => $line->counterparty_node_id !== null ? (string) $line->counterparty_node_id : null, 'ic_tag' => $line->ic_tag?->value])->values()->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/group-consolidation/nodes/{nodeId}/package`

- **Route Name**: `group-consolidation.package.destroy`
- **Action**: `Modules\GroupConsolidation\Http\Controllers\PackageController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation`

#### Parametri di Route e Query String
- **Route Params**: `nodeId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('package_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/group-consolidation/nodes/{nodeId}/package/extract`

- **Route Name**: `group-consolidation.package.extract`
- **Action**: `Modules\GroupConsolidation\Http\Controllers\PackageController@extract`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation`

#### Parametri di Route e Query String
- **Route Params**: `nodeId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 201, 401, 403, 404)
- **JsonResource**: `Modules\GroupConsolidation\Http\Resources\PackageResource`
  - `id`: `(string) $this->id`
  - `node_id`: `(string) $this->node_id`
  - `source`: `$this->source->value`
  - `currency`: `$this->currency`
  - `file_name`: `$this->file_name`
  - `imported_at`: `$this->imported_at->toIso8601String()`
  - `lines_count`: `(int) $this->lines_count`
  - `total_debit`: `(string) $this->total_debit`
  - `total_credit`: `(string) $this->total_credit`
  - `is_balanced`: `(bool) $this->is_balanced`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn(ConsReportingPackageLine $line): array => ['id' => (string) $line->id, 'account_code' => $line->account_code, 'account_name' => $line->account_name, 'group_account_code' => $line->group_account_code, 'nature' => $line->nature->value, 'debit' => (string) $line->debit, 'credit' => (string) $line->credit, 'balance' => (string) $line->balance, 'opening_balance' => $line->opening_balance !== null ? (string) $line->opening_balance : null, 'counterparty_node_id' => $line->counterparty_node_id !== null ? (string) $line->counterparty_node_id : null, 'ic_tag' => $line->ic_tag?->value])->values()->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($node->is_external)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/group-consolidation/nodes/{nodeId}/package/import`

- **Route Name**: `group-consolidation.package.import`
- **Action**: `Modules\GroupConsolidation\Http\Controllers\PackageController@import`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation`

#### Parametri di Route e Query String
- **Route Params**: `nodeId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GroupConsolidation\Http\Requests\ImportPackageRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `file`: `['required', 'file', 'max:20480', 'extensions:csv,txt,xlsx,json']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\GroupConsolidation\Http\Resources\PackageResource`
  - `id`: `(string) $this->id`
  - `node_id`: `(string) $this->node_id`
  - `source`: `$this->source->value`
  - `currency`: `$this->currency`
  - `file_name`: `$this->file_name`
  - `imported_at`: `$this->imported_at->toIso8601String()`
  - `lines_count`: `(int) $this->lines_count`
  - `total_debit`: `(string) $this->total_debit`
  - `total_credit`: `(string) $this->total_credit`
  - `is_balanced`: `(bool) $this->is_balanced`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn(ConsReportingPackageLine $line): array => ['id' => (string) $line->id, 'account_code' => $line->account_code, 'account_name' => $line->account_name, 'group_account_code' => $line->group_account_code, 'nature' => $line->nature->value, 'debit' => (string) $line->debit, 'credit' => (string) $line->credit, 'balance' => (string) $line->balance, 'opening_balance' => $line->opening_balance !== null ? (string) $line->opening_balance : null, 'counterparty_node_id' => $line->counterparty_node_id !== null ? (string) $line->counterparty_node_id : null, 'ic_tag' => $line->ic_tag?->value])->values()->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/group-consolidation/perimeters`

- **Route Name**: `group-consolidation.perimeters.index`
- **Action**: `Modules\GroupConsolidation\Http\Controllers\PerimeterController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `fiscal_year`
  - `status`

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

### `POST /api/v1/group-consolidation/perimeters`

- **Route Name**: `group-consolidation.perimeters.store`
- **Action**: `Modules\GroupConsolidation\Http\Controllers\PerimeterController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GroupConsolidation\Http\Requests\SavePerimeterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$presence, 'string', 'max:40']`
    - `name`: `[$presence, 'string', 'max:160']`
    - `presentation_currency`: `[$presence, Rule::in(['CHF', 'EUR'])]`
    - `accounting_standard`: `[$presence, Rule::in(AccountingStandard::values())]`
    - `fiscal_year`: `[$presence, 'integer', 'min:2000', 'max:2100']`
    - `period_start`: `[$presence, 'date_format:Y-m-d']`
    - `period_end`: `[$presence, 'date_format:Y-m-d', 'after_or_equal:period_start']`
    - `fx_tolerance`: `['sometimes', 'numeric', 'min:0', 'max:1000000']`
    - `in_transit_tolerance`: `['sometimes', 'numeric', 'min:0', 'max:1000000']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\GroupConsolidation\Http\Resources\PerimeterResource`
  - `id`: `(string) $this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `holding_tenant_id`: `$this->holding_tenant_id !== null ? (string) $this->holding_tenant_id : null`
  - `presentation_currency`: `$this->presentation_currency`
  - `accounting_standard`: `$this->accounting_standard->value`
  - `fiscal_year`: `(int) $this->fiscal_year`
  - `period_start`: `$this->period_start->toDateString()`
  - `period_end`: `$this->period_end->toDateString()`
  - `status`: `$this->status->value`
  - `fx_tolerance`: `(string) $this->fx_tolerance`
  - `in_transit_tolerance`: `(string) $this->in_transit_tolerance`
  - `nodes_count`: `(int) ($this->nodes_count ?? 0)`
  - `executed_at`: `$this->executed_at?->toIso8601String()`
  - `finalized_at`: `$this->finalized_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/group-consolidation/perimeters/{id}`

- **Route Name**: `group-consolidation.perimeters.show`
- **Action**: `Modules\GroupConsolidation\Http\Controllers\PerimeterController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\GroupConsolidation\Http\Resources\PerimeterResource`
  - `id`: `(string) $this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `holding_tenant_id`: `$this->holding_tenant_id !== null ? (string) $this->holding_tenant_id : null`
  - `presentation_currency`: `$this->presentation_currency`
  - `accounting_standard`: `$this->accounting_standard->value`
  - `fiscal_year`: `(int) $this->fiscal_year`
  - `period_start`: `$this->period_start->toDateString()`
  - `period_end`: `$this->period_end->toDateString()`
  - `status`: `$this->status->value`
  - `fx_tolerance`: `(string) $this->fx_tolerance`
  - `in_transit_tolerance`: `(string) $this->in_transit_tolerance`
  - `nodes_count`: `(int) ($this->nodes_count ?? 0)`
  - `executed_at`: `$this->executed_at?->toIso8601String()`
  - `finalized_at`: `$this->finalized_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/group-consolidation/perimeters/{id}`

- **Route Name**: `group-consolidation.perimeters.update`
- **Action**: `Modules\GroupConsolidation\Http\Controllers\PerimeterController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GroupConsolidation\Http\Requests\SavePerimeterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$presence, 'string', 'max:40']`
    - `name`: `[$presence, 'string', 'max:160']`
    - `presentation_currency`: `[$presence, Rule::in(['CHF', 'EUR'])]`
    - `accounting_standard`: `[$presence, Rule::in(AccountingStandard::values())]`
    - `fiscal_year`: `[$presence, 'integer', 'min:2000', 'max:2100']`
    - `period_start`: `[$presence, 'date_format:Y-m-d']`
    - `period_end`: `[$presence, 'date_format:Y-m-d', 'after_or_equal:period_start']`
    - `fx_tolerance`: `['sometimes', 'numeric', 'min:0', 'max:1000000']`
    - `in_transit_tolerance`: `['sometimes', 'numeric', 'min:0', 'max:1000000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\GroupConsolidation\Http\Resources\PerimeterResource`
  - `id`: `(string) $this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `holding_tenant_id`: `$this->holding_tenant_id !== null ? (string) $this->holding_tenant_id : null`
  - `presentation_currency`: `$this->presentation_currency`
  - `accounting_standard`: `$this->accounting_standard->value`
  - `fiscal_year`: `(int) $this->fiscal_year`
  - `period_start`: `$this->period_start->toDateString()`
  - `period_end`: `$this->period_end->toDateString()`
  - `status`: `$this->status->value`
  - `fx_tolerance`: `(string) $this->fx_tolerance`
  - `in_transit_tolerance`: `(string) $this->in_transit_tolerance`
  - `nodes_count`: `(int) ($this->nodes_count ?? 0)`
  - `executed_at`: `$this->executed_at?->toIso8601String()`
  - `finalized_at`: `$this->finalized_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/group-consolidation/perimeters/{id}`

- **Route Name**: `group-consolidation.perimeters.destroy`
- **Action**: `Modules\GroupConsolidation\Http\Controllers\PerimeterController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('perimeter_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/group-consolidation/perimeters/{id}/account-mappings`

- **Route Name**: `group-consolidation.mappings.index`
- **Action**: `Modules\GroupConsolidation\Http\Controllers\InputController@mappings`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\GroupConsolidation\Http\Resources\MappingResource`
  - `id`: `(string) $this->id`
  - `node_id`: `$this->node_id !== null ? (string) $this->node_id : null`
  - `source_account_code`: `$this->source_account_code`
  - `group_account_code`: `$this->group_account_code`
  - `ic_tag`: `$this->ic_tag?->value`
  - `counterparty_node_id`: `$this->counterparty_node_id !== null ? (string) $this->counterparty_node_id : null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/group-consolidation/perimeters/{id}/account-mappings`

- **Route Name**: `group-consolidation.mappings.replace`
- **Action**: `Modules\GroupConsolidation\Http\Controllers\InputController@replaceMappings`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GroupConsolidation\Http\Requests\ReplaceMappingsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `mappings`: `['present', 'array', 'max:5000']`
    - `mappings.*.node_id`: `['nullable', 'uuid']`
    - `mappings.*.source_account_code`: `['required', 'string', 'max:40']`
    - `mappings.*.group_account_code`: `['required', 'string', 'max:20']`
    - `mappings.*.ic_tag`: `['nullable', Rule::in(IcTag::values())]`
    - `mappings.*.counterparty_node_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\GroupConsolidation\Http\Resources\MappingResource`
  - `id`: `(string) $this->id`
  - `node_id`: `$this->node_id !== null ? (string) $this->node_id : null`
  - `source_account_code`: `$this->source_account_code`
  - `group_account_code`: `$this->group_account_code`
  - `ic_tag`: `$this->ic_tag?->value`
  - `counterparty_node_id`: `$this->counterparty_node_id !== null ? (string) $this->counterparty_node_id : null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/group-consolidation/perimeters/{id}/audit-trail`

- **Route Name**: `group-consolidation.perimeters.audit-trail`
- **Action**: `Modules\GroupConsolidation\Http\Controllers\PerimeterController@auditTrail`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($queries->auditTrail($id), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/group-consolidation/perimeters/{id}/execute`

- **Route Name**: `group-consolidation.perimeters.execute`
- **Action**: `Modules\GroupConsolidation\Http\Controllers\PerimeterController@execute`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `finalize`
  - `translate_only`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GroupConsolidation\Http\Requests\ExecuteConsolidationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `finalize`: `['sometimes', 'boolean']`
    - `translate_only`: `['sometimes', 'boolean']`
    - `force`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\GroupConsolidation\Http\Resources\PerimeterResource`
  - `id`: `(string) $this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `holding_tenant_id`: `$this->holding_tenant_id !== null ? (string) $this->holding_tenant_id : null`
  - `presentation_currency`: `$this->presentation_currency`
  - `accounting_standard`: `$this->accounting_standard->value`
  - `fiscal_year`: `(int) $this->fiscal_year`
  - `period_start`: `$this->period_start->toDateString()`
  - `period_end`: `$this->period_end->toDateString()`
  - `status`: `$this->status->value`
  - `fx_tolerance`: `(string) $this->fx_tolerance`
  - `in_transit_tolerance`: `(string) $this->in_transit_tolerance`
  - `nodes_count`: `(int) ($this->nodes_count ?? 0)`
  - `executed_at`: `$this->executed_at?->toIso8601String()`
  - `finalized_at`: `$this->finalized_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->boolean('finalize'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/group-consolidation/perimeters/{id}/export/xbrl`

- **Route Name**: `group-consolidation.export.xbrl`
- **Action**: `Modules\GroupConsolidation\Http\Controllers\ReportController@exportXbrl`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation`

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

### `GET|HEAD /api/v1/group-consolidation/perimeters/{id}/export/xlsx`

- **Route Name**: `group-consolidation.export.xlsx`
- **Action**: `Modules\GroupConsolidation\Http\Controllers\ReportController@exportXlsx`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation`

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

### `POST /api/v1/group-consolidation/perimeters/{id}/finalize`

- **Route Name**: `group-consolidation.perimeters.finalize`
- **Action**: `Modules\GroupConsolidation\Http\Controllers\PerimeterController@finalize`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `force`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GroupConsolidation\Http\Requests\ExecuteConsolidationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `finalize`: `['sometimes', 'boolean']`
    - `translate_only`: `['sometimes', 'boolean']`
    - `force`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\GroupConsolidation\Http\Resources\PerimeterResource`
  - `id`: `(string) $this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `holding_tenant_id`: `$this->holding_tenant_id !== null ? (string) $this->holding_tenant_id : null`
  - `presentation_currency`: `$this->presentation_currency`
  - `accounting_standard`: `$this->accounting_standard->value`
  - `fiscal_year`: `(int) $this->fiscal_year`
  - `period_start`: `$this->period_start->toDateString()`
  - `period_end`: `$this->period_end->toDateString()`
  - `status`: `$this->status->value`
  - `fx_tolerance`: `(string) $this->fx_tolerance`
  - `in_transit_tolerance`: `(string) $this->in_transit_tolerance`
  - `nodes_count`: `(int) ($this->nodes_count ?? 0)`
  - `executed_at`: `$this->executed_at?->toIso8601String()`
  - `finalized_at`: `$this->finalized_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/group-consolidation/perimeters/{id}/fx-rates`

- **Route Name**: `group-consolidation.rates.index`
- **Action**: `Modules\GroupConsolidation\Http\Controllers\InputController@rates`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\GroupConsolidation\Http\Resources\RateResource`
  - `id`: `(string) $this->id`
  - `node_id`: `$this->node_id !== null ? (string) $this->node_id : null`
  - `currency`: `$this->currency`
  - `rate_type`: `$this->rate_type->value`
  - `rate`: `(string) $this->rate`
  - `rate_date`: `$this->rate_date?->toDateString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/group-consolidation/perimeters/{id}/fx-rates`

- **Route Name**: `group-consolidation.rates.replace`
- **Action**: `Modules\GroupConsolidation\Http\Controllers\InputController@replaceRates`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GroupConsolidation\Http\Requests\ReplaceRatesRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `rates`: `['present', 'array', 'max:500']`
    - `rates.*.node_id`: `['nullable', 'uuid']`
    - `rates.*.currency`: `['required', Rule::in(['CHF', 'EUR', 'USD', 'GBP'])]`
    - `rates.*.rate_type`: `['required', Rule::in(RateType::values())]`
    - `rates.*.rate`: `['required', 'numeric', 'gt:0', 'lt:1000000']`
    - `rates.*.rate_date`: `['nullable', 'date_format:Y-m-d']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\GroupConsolidation\Http\Resources\RateResource`
  - `id`: `(string) $this->id`
  - `node_id`: `$this->node_id !== null ? (string) $this->node_id : null`
  - `currency`: `$this->currency`
  - `rate_type`: `$this->rate_type->value`
  - `rate`: `(string) $this->rate`
  - `rate_date`: `$this->rate_date?->toDateString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/group-consolidation/perimeters/{id}/goodwill`

- **Route Name**: `group-consolidation.goodwill`
- **Action**: `Modules\GroupConsolidation\Http\Controllers\ReportController@goodwill`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($queries->goodwill($id), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/group-consolidation/perimeters/{id}/goodwill/{nodeId}/impairments`

- **Route Name**: `group-consolidation.goodwill.impairment`
- **Action**: `Modules\GroupConsolidation\Http\Controllers\ReportController@impairment`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation`

#### Parametri di Route e Query String
- **Route Params**: `id`, `nodeId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GroupConsolidation\Http\Requests\RecordImpairmentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `amount`: `['required', 'numeric', 'gt:0']`
    - `reason`: `['required', 'string', 'max:255']`
    - `fiscal_year`: `['nullable', 'integer', 'min:2000', 'max:2100']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **Inline Response**: `createdResponse(['id' => (string) $row->id, 'node_id' => (string) $row->node_id, 'fiscal_year' => (int) $row->fiscal_year, 'impairment' => (string) $row->impairment, 'impairment_reason' => $row->impairment_reason], $this->message('impairment_saved'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/group-consolidation/perimeters/{id}/inventory-eliminations`

- **Route Name**: `group-consolidation.lots.index`
- **Action**: `Modules\GroupConsolidation\Http\Controllers\LotController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\GroupConsolidation\Http\Resources\LotResource`
  - `id`: `(string) $this->id`
  - `kind`: `$this->kind->value`
  - `source`: `$this->source->value`
  - `seller_node_id`: `(string) $this->seller_node_id`
  - `buyer_node_id`: `(string) $this->buyer_node_id`
  - `seller_name`: `$names[(string) $this->seller_node_id] ?? null`
  - `buyer_name`: `$names[(string) $this->buyer_node_id] ?? null`
  - `item_reference`: `$this->item_reference`
  - `lot_reference`: `$this->lot_reference`
  - `original_quantity`: `(string) $this->original_quantity`
  - `remaining_quantity`: `(string) $this->remaining_quantity`
  - `unit_transfer_price`: `(string) $this->unit_transfer_price`
  - `remaining_value`: `(string) $this->remaining_value`
  - `seller_carrying_value`: `$this->seller_carrying_value !== null ? (string) $this->seller_carrying_value : null`
  - `seller_margin_pct`: `(string) $this->seller_margin_pct`
  - `useful_life_years`: `$this->useful_life_years`
  - `years_elapsed`: `$this->years_elapsed !== null ? (string) $this->years_elapsed : null`
  - `buyer_tax_rate_pct`: `(string) $this->buyer_tax_rate_pct`
  - `upi_amount`: `(string) $this->upi_amount`
  - `dta_amount`: `(string) $this->dta_amount`
  - `depreciation_adjustment`: `(string) $this->depreciation_adjustment`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/group-consolidation/perimeters/{id}/inventory-eliminations`

- **Route Name**: `group-consolidation.lots.store`
- **Action**: `Modules\GroupConsolidation\Http\Controllers\LotController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GroupConsolidation\Http\Requests\SaveLotRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `kind`: `[$presence, Rule::in(LotKind::values())]`
    - `seller_node_id`: `[$presence, 'uuid']`
    - `buyer_node_id`: `[$presence, 'uuid', 'different:seller_node_id']`
    - `item_reference`: `[$presence, 'string', 'max:160']`
    - `lot_reference`: `['nullable', 'string', 'max:160']`
    - `original_quantity`: `['sometimes', 'numeric', 'min:0']`
    - `remaining_quantity`: `['sometimes', 'numeric', 'min:0']`
    - `unit_transfer_price`: `['sometimes', 'numeric', 'min:0']`
    - `remaining_value`: `['sometimes', 'numeric', 'min:0']`
    - `seller_carrying_value`: `['nullable', 'numeric', 'min:0']`
    - `seller_margin_pct`: `['sometimes', 'numeric', 'between:-100,100']`
    - `useful_life_years`: `['nullable', 'integer', 'between:1,60']`
    - `years_elapsed`: `['nullable', 'numeric', 'between:0,60']`
    - `buyer_tax_rate_pct`: `['sometimes', 'numeric', 'between:0,100']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\GroupConsolidation\Http\Resources\LotResource`
  - `id`: `(string) $this->id`
  - `kind`: `$this->kind->value`
  - `source`: `$this->source->value`
  - `seller_node_id`: `(string) $this->seller_node_id`
  - `buyer_node_id`: `(string) $this->buyer_node_id`
  - `seller_name`: `$names[(string) $this->seller_node_id] ?? null`
  - `buyer_name`: `$names[(string) $this->buyer_node_id] ?? null`
  - `item_reference`: `$this->item_reference`
  - `lot_reference`: `$this->lot_reference`
  - `original_quantity`: `(string) $this->original_quantity`
  - `remaining_quantity`: `(string) $this->remaining_quantity`
  - `unit_transfer_price`: `(string) $this->unit_transfer_price`
  - `remaining_value`: `(string) $this->remaining_value`
  - `seller_carrying_value`: `$this->seller_carrying_value !== null ? (string) $this->seller_carrying_value : null`
  - `seller_margin_pct`: `(string) $this->seller_margin_pct`
  - `useful_life_years`: `$this->useful_life_years`
  - `years_elapsed`: `$this->years_elapsed !== null ? (string) $this->years_elapsed : null`
  - `buyer_tax_rate_pct`: `(string) $this->buyer_tax_rate_pct`
  - `upi_amount`: `(string) $this->upi_amount`
  - `dta_amount`: `(string) $this->dta_amount`
  - `depreciation_adjustment`: `(string) $this->depreciation_adjustment`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/group-consolidation/perimeters/{id}/inventory-eliminations/calculate`

- **Route Name**: `group-consolidation.lots.calculate`
- **Action**: `Modules\GroupConsolidation\Http\Controllers\LotController@calculate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($handler->handle(new CalculateIntercompanyUnrealizedInventoryProfitQuery($id)), $this->message('lots_calculated'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/group-consolidation/perimeters/{id}/inventory-eliminations/import-sources`

- **Route Name**: `group-consolidation.lots.import-sources`
- **Action**: `Modules\GroupConsolidation\Http\Controllers\LotController@importSources`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 201, 401, 403, 404)
- **JsonResource**: `Modules\GroupConsolidation\Http\Resources\LotResource`
  - `id`: `(string) $this->id`
  - `kind`: `$this->kind->value`
  - `source`: `$this->source->value`
  - `seller_node_id`: `(string) $this->seller_node_id`
  - `buyer_node_id`: `(string) $this->buyer_node_id`
  - `seller_name`: `$names[(string) $this->seller_node_id] ?? null`
  - `buyer_name`: `$names[(string) $this->buyer_node_id] ?? null`
  - `item_reference`: `$this->item_reference`
  - `lot_reference`: `$this->lot_reference`
  - `original_quantity`: `(string) $this->original_quantity`
  - `remaining_quantity`: `(string) $this->remaining_quantity`
  - `unit_transfer_price`: `(string) $this->unit_transfer_price`
  - `remaining_value`: `(string) $this->remaining_value`
  - `seller_carrying_value`: `$this->seller_carrying_value !== null ? (string) $this->seller_carrying_value : null`
  - `seller_margin_pct`: `(string) $this->seller_margin_pct`
  - `useful_life_years`: `$this->useful_life_years`
  - `years_elapsed`: `$this->years_elapsed !== null ? (string) $this->years_elapsed : null`
  - `buyer_tax_rate_pct`: `(string) $this->buyer_tax_rate_pct`
  - `upi_amount`: `(string) $this->upi_amount`
  - `dta_amount`: `(string) $this->dta_amount`
  - `depreciation_adjustment`: `(string) $this->depreciation_adjustment`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/group-consolidation/perimeters/{id}/journals`

- **Route Name**: `group-consolidation.journals.index`
- **Action**: `Modules\GroupConsolidation\Http\Controllers\ReportController@journals`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `phase`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\GroupConsolidation\Http\Resources\JournalResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/group-consolidation/perimeters/{id}/journals`

- **Route Name**: `group-consolidation.journals.store`
- **Action**: `Modules\GroupConsolidation\Http\Controllers\ReportController@storeJournal`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GroupConsolidation\Http\Requests\PostJournalRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `description`: `['required', 'string', 'max:255']`
    - `rationale`: `['nullable', 'string', 'max:2000']`
    - `lines`: `['required', 'array', 'min:2', 'max:200']`
    - `lines.*.account_code`: `['required', 'string', 'max:20']`
    - `lines.*.node_id`: `['nullable', 'uuid']`
    - `lines.*.debit`: `['nullable', 'numeric', 'min:0']`
    - `lines.*.credit`: `['nullable', 'numeric', 'min:0']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\GroupConsolidation\Http\Resources\JournalResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/group-consolidation/perimeters/{id}/matrix`

- **Route Name**: `group-consolidation.matrix`
- **Action**: `Modules\GroupConsolidation\Http\Controllers\ReportController@matrix`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($queries->matrix($id), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/group-consolidation/perimeters/{id}/matrix/cell`

- **Route Name**: `group-consolidation.matrix.cell`
- **Action**: `Modules\GroupConsolidation\Http\Controllers\ReportController@cell`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GroupConsolidation\Http\Requests\MatrixCellRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `account_code`: `['required', 'string', 'max:20']`
    - `column`: `['required', 'string', 'max:60']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($queries->cell($id, (string) $request->validated('account_code'), (string) $request->validated('column')), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/group-consolidation/perimeters/{id}/nodes`

- **Route Name**: `group-consolidation.nodes.index`
- **Action**: `Modules\GroupConsolidation\Http\Controllers\NodeController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\GroupConsolidation\Http\Resources\NodeResource`
  - `id`: `(string) $this->id`
  - `perimeter_id`: `(string) $this->perimeter_id`
  - `parent_node_id`: `$this->parent_node_id !== null ? (string) $this->parent_node_id : null`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `company_tenant_id`: `$this->company_tenant_id !== null ? (string) $this->company_tenant_id : null`
  - `is_external`: `(bool) $this->is_external`
  - `country`: `$this->country`
  - `functional_currency`: `$this->functional_currency`
  - `direct_ownership_pct`: `(string) $this->direct_ownership_pct`
  - `effective_ownership_pct`: `(string) $this->effective_ownership_pct`
  - `nci_pct`: `(string) $this->nci_pct`
  - `consolidation_method`: `$this->consolidation_method->value`
  - `acquisition_date`: `$this->acquisition_date?->toDateString()`
  - `acquisition_cost`: `(string) $this->acquisition_cost`
  - `net_equity_at_acquisition`: `(string) $this->net_equity_at_acquisition`
  - `fair_value_stepup`: `(string) $this->fair_value_stepup`
  - `goodwill_policy`: `$this->goodwill_policy->value`
  - `goodwill_amortization_years`: `$this->goodwill_amortization_years`
  - `tax_rate_pct`: `(string) $this->tax_rate_pct`
  - `has_package`: `$package !== null`
  - `package_source`: `$package?->source->value`
  - `package_balanced`: `$package?->is_balanced`
  - `children`: `$this->whenLoaded('children', fn() => self::collection($this->children)->resolve($request))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/group-consolidation/perimeters/{id}/nodes`

- **Route Name**: `group-consolidation.nodes.store`
- **Action**: `Modules\GroupConsolidation\Http\Controllers\NodeController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GroupConsolidation\Http\Requests\SaveNodeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `parent_node_id`: `['nullable', 'uuid']`
    - `code`: `[$presence, 'string', 'max:40']`
    - `name`: `[$presence, 'string', 'max:160']`
    - `company_tenant_id`: `['nullable', 'uuid']`
    - `country`: `[$presence, 'string', 'size:2']`
    - `functional_currency`: `[$presence, Rule::in(['CHF', 'EUR', 'USD', 'GBP'])]`
    - `direct_ownership_pct`: `['nullable', 'numeric', 'gt:0', 'max:100']`
    - `consolidation_method`: `['nullable', Rule::in(ConsolidationMethod::values())]`
    - `acquisition_date`: `['nullable', 'date_format:Y-m-d']`
    - `acquisition_cost`: `['sometimes', 'numeric', 'min:0']`
    - `net_equity_at_acquisition`: `['sometimes', 'numeric']`
    - `fair_value_stepup`: `['sometimes', 'numeric', 'min:0']`
    - `goodwill_policy`: `['sometimes', Rule::in(GoodwillPolicy::values())]`
    - `goodwill_amortization_years`: `['nullable', 'integer', 'between:5,10']`
    - `tax_rate_pct`: `['sometimes', 'numeric', 'between:0,100']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\GroupConsolidation\Http\Resources\NodeResource`
  - `id`: `(string) $this->id`
  - `perimeter_id`: `(string) $this->perimeter_id`
  - `parent_node_id`: `$this->parent_node_id !== null ? (string) $this->parent_node_id : null`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `company_tenant_id`: `$this->company_tenant_id !== null ? (string) $this->company_tenant_id : null`
  - `is_external`: `(bool) $this->is_external`
  - `country`: `$this->country`
  - `functional_currency`: `$this->functional_currency`
  - `direct_ownership_pct`: `(string) $this->direct_ownership_pct`
  - `effective_ownership_pct`: `(string) $this->effective_ownership_pct`
  - `nci_pct`: `(string) $this->nci_pct`
  - `consolidation_method`: `$this->consolidation_method->value`
  - `acquisition_date`: `$this->acquisition_date?->toDateString()`
  - `acquisition_cost`: `(string) $this->acquisition_cost`
  - `net_equity_at_acquisition`: `(string) $this->net_equity_at_acquisition`
  - `fair_value_stepup`: `(string) $this->fair_value_stepup`
  - `goodwill_policy`: `$this->goodwill_policy->value`
  - `goodwill_amortization_years`: `$this->goodwill_amortization_years`
  - `tax_rate_pct`: `(string) $this->tax_rate_pct`
  - `has_package`: `$package !== null`
  - `package_source`: `$package?->source->value`
  - `package_balanced`: `$package?->is_balanced`
  - `children`: `$this->whenLoaded('children', fn() => self::collection($this->children)->resolve($request))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/group-consolidation/perimeters/{id}/ownership-tree`

- **Route Name**: `group-consolidation.nodes.tree`
- **Action**: `Modules\GroupConsolidation\Http\Controllers\NodeController@tree`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\GroupConsolidation\Http\Resources\NodeResource`
  - `id`: `(string) $this->id`
  - `perimeter_id`: `(string) $this->perimeter_id`
  - `parent_node_id`: `$this->parent_node_id !== null ? (string) $this->parent_node_id : null`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `company_tenant_id`: `$this->company_tenant_id !== null ? (string) $this->company_tenant_id : null`
  - `is_external`: `(bool) $this->is_external`
  - `country`: `$this->country`
  - `functional_currency`: `$this->functional_currency`
  - `direct_ownership_pct`: `(string) $this->direct_ownership_pct`
  - `effective_ownership_pct`: `(string) $this->effective_ownership_pct`
  - `nci_pct`: `(string) $this->nci_pct`
  - `consolidation_method`: `$this->consolidation_method->value`
  - `acquisition_date`: `$this->acquisition_date?->toDateString()`
  - `acquisition_cost`: `(string) $this->acquisition_cost`
  - `net_equity_at_acquisition`: `(string) $this->net_equity_at_acquisition`
  - `fair_value_stepup`: `(string) $this->fair_value_stepup`
  - `goodwill_policy`: `$this->goodwill_policy->value`
  - `goodwill_amortization_years`: `$this->goodwill_amortization_years`
  - `tax_rate_pct`: `(string) $this->tax_rate_pct`
  - `has_package`: `$package !== null`
  - `package_source`: `$package?->source->value`
  - `package_balanced`: `$package?->is_balanced`
  - `children`: `$this->whenLoaded('children', fn() => self::collection($this->children)->resolve($request))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/group-consolidation/perimeters/{id}/reconciliation`

- **Route Name**: `group-consolidation.reconciliation`
- **Action**: `Modules\GroupConsolidation\Http\Controllers\ReportController@reconciliation`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($queries->reconciliation($id), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/group-consolidation/perimeters/{id}/reopen`

- **Route Name**: `group-consolidation.perimeters.reopen`
- **Action**: `Modules\GroupConsolidation\Http\Controllers\PerimeterController@reopen`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\GroupConsolidation\Http\Resources\PerimeterResource`
  - `id`: `(string) $this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `holding_tenant_id`: `$this->holding_tenant_id !== null ? (string) $this->holding_tenant_id : null`
  - `presentation_currency`: `$this->presentation_currency`
  - `accounting_standard`: `$this->accounting_standard->value`
  - `fiscal_year`: `(int) $this->fiscal_year`
  - `period_start`: `$this->period_start->toDateString()`
  - `period_end`: `$this->period_end->toDateString()`
  - `status`: `$this->status->value`
  - `fx_tolerance`: `(string) $this->fx_tolerance`
  - `in_transit_tolerance`: `(string) $this->in_transit_tolerance`
  - `nodes_count`: `(int) ($this->nodes_count ?? 0)`
  - `executed_at`: `$this->executed_at?->toIso8601String()`
  - `finalized_at`: `$this->finalized_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/group-consolidation/perimeters/{id}/statements`

- **Route Name**: `group-consolidation.statements`
- **Action**: `Modules\GroupConsolidation\Http\Controllers\ReportController@statements`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($queries->statements($id), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/group-consolidation/perimeters/{id}/translation`

- **Route Name**: `group-consolidation.translation`
- **Action**: `Modules\GroupConsolidation\Http\Controllers\ReportController@translation`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `lines`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($queries->translation($id, $request->boolean('lines')), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/group-consolidation/perimeters/{id}/validation`

- **Route Name**: `group-consolidation.perimeters.validation`
- **Action**: `Modules\GroupConsolidation\Http\Controllers\PerimeterController@validation`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:group_consolidation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($validation->check($perimeter), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

