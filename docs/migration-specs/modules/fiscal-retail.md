# Modulo: FISCAL RETAIL

Totale endpoint: **46**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/fiscal-retail/commercial-documents` | `fiscal-retail.documents.index` | `Modules\FiscalRetail\Http\Controllers\CommercialDocumentController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail` |
| `POST` | `/api/v1/fiscal-retail/commercial-documents` | `fiscal-retail.documents.store` | `Modules\FiscalRetail\Http\Controllers\CommercialDocumentController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail` |
| `GET|HEAD` | `/api/v1/fiscal-retail/commercial-documents/{id}` | `fiscal-retail.documents.show` | `Modules\FiscalRetail\Http\Controllers\CommercialDocumentController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail` |
| `POST` | `/api/v1/fiscal-retail/commercial-documents/{id}/retransmit` | `fiscal-retail.documents.retransmit` | `Modules\FiscalRetail\Http\Controllers\CommercialDocumentController@retransmit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail` |
| `POST` | `/api/v1/fiscal-retail/commercial-documents/{id}/return` | `fiscal-retail.documents.return` | `Modules\FiscalRetail\Http\Controllers\CommercialDocumentController@return` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail` |
| `POST` | `/api/v1/fiscal-retail/commercial-documents/{id}/void` | `fiscal-retail.documents.void` | `Modules\FiscalRetail\Http\Controllers\CommercialDocumentController@void` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail` |
| `GET|HEAD` | `/api/v1/fiscal-retail/corrispettivi/daily/{date}` | `fiscal-retail.corrispettivi.daily` | `Modules\FiscalRetail\Http\Controllers\CorrispettiviController@daily` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail` |
| `POST` | `/api/v1/fiscal-retail/corrispettivi/daily/{date}/close` | `fiscal-retail.corrispettivi.close` | `Modules\FiscalRetail\Http\Controllers\CorrispettiviController@close` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail` |
| `GET|HEAD` | `/api/v1/fiscal-retail/corrispettivi/register` | `fiscal-retail.corrispettivi.register` | `Modules\FiscalRetail\Http\Controllers\CorrispettiviController@register` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail` |
| `GET|HEAD` | `/api/v1/fiscal-retail/omnichannel/catalog` | `fiscal-retail.omnichannel.catalog` | `Modules\FiscalRetail\Http\Controllers\OmnichannelController@catalog` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail` |
| `GET|HEAD` | `/api/v1/fiscal-retail/omnichannel/events` | `fiscal-retail.omnichannel.events` | `Modules\FiscalRetail\Http\Controllers\OmnichannelController@events` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail` |
| `GET|HEAD` | `/api/v1/fiscal-retail/omnichannel/overview` | `fiscal-retail.omnichannel.overview` | `Modules\FiscalRetail\Http\Controllers\OmnichannelController@overview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail` |
| `POST` | `/api/v1/fiscal-retail/omnichannel/reservations` | `fiscal-retail.omnichannel.reservations.store` | `Modules\FiscalRetail\Http\Controllers\OmnichannelController@reserve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail` |
| `POST` | `/api/v1/fiscal-retail/omnichannel/reservations/{reference}/commit` | `fiscal-retail.omnichannel.reservations.commit` | `Modules\FiscalRetail\Http\Controllers\OmnichannelController@commit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail` |
| `POST` | `/api/v1/fiscal-retail/omnichannel/reservations/{reference}/release` | `fiscal-retail.omnichannel.reservations.release` | `Modules\FiscalRetail\Http\Controllers\OmnichannelController@release` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail` |
| `GET|HEAD` | `/api/v1/fiscal-retail/omnichannel/stock` | `fiscal-retail.omnichannel.stock` | `Modules\FiscalRetail\Http\Controllers\OmnichannelController@stock` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail` |
| `GET|HEAD` | `/api/v1/fiscal-retail/pos/gift-cards` | `fiscal-retail.pos.gift-cards.index` | `Modules\FiscalRetail\Http\Controllers\GiftCardController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail` |
| `POST` | `/api/v1/fiscal-retail/pos/gift-cards` | `fiscal-retail.pos.gift-cards.store` | `Modules\FiscalRetail\Http\Controllers\GiftCardController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail` |
| `GET|HEAD` | `/api/v1/fiscal-retail/pos/gift-cards/lookup/{code}` | `fiscal-retail.pos.gift-cards.lookup` | `Modules\FiscalRetail\Http\Controllers\GiftCardController@lookup` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail` |
| `POST` | `/api/v1/fiscal-retail/pos/gift-cards/{id}/cancel` | `fiscal-retail.pos.gift-cards.cancel` | `Modules\FiscalRetail\Http\Controllers\GiftCardController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail` |
| `GET|HEAD` | `/api/v1/fiscal-retail/pos/promotions` | `fiscal-retail.pos.promotions.index` | `Modules\FiscalRetail\Http\Controllers\PromotionController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail` |
| `POST` | `/api/v1/fiscal-retail/pos/promotions` | `fiscal-retail.pos.promotions.store` | `Modules\FiscalRetail\Http\Controllers\PromotionController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail` |
| `POST` | `/api/v1/fiscal-retail/pos/promotions/preview` | `fiscal-retail.pos.promotions.preview` | `Modules\FiscalRetail\Http\Controllers\PromotionController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail` |
| `GET|HEAD` | `/api/v1/fiscal-retail/pos/promotions/{id}` | `fiscal-retail.pos.promotions.show` | `Modules\FiscalRetail\Http\Controllers\PromotionController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail` |
| `PUT` | `/api/v1/fiscal-retail/pos/promotions/{id}` | `fiscal-retail.pos.promotions.update` | `Modules\FiscalRetail\Http\Controllers\PromotionController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail` |
| `DELETE` | `/api/v1/fiscal-retail/pos/promotions/{id}` | `fiscal-retail.pos.promotions.destroy` | `Modules\FiscalRetail\Http\Controllers\PromotionController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail` |
| `GET|HEAD` | `/api/v1/fiscal-retail/pos/returns` | `fiscal-retail.pos.returns.index` | `Modules\FiscalRetail\Http\Controllers\ReturnController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail` |
| `GET|HEAD` | `/api/v1/fiscal-retail/pos/returns/{id}` | `fiscal-retail.pos.returns.show` | `Modules\FiscalRetail\Http\Controllers\ReturnController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail` |
| `POST` | `/api/v1/fiscal-retail/pos/sales/{id}/invoice` | `fiscal-retail.pos.sales.invoice` | `Modules\FiscalRetail\Http\Controllers\PosInvoiceController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail` |
| `POST` | `/api/v1/fiscal-retail/pos/sales/{id}/refund` | `fiscal-retail.pos.sales.refund` | `Modules\FiscalRetail\Http\Controllers\ReturnController@refundSale` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail` |
| `POST` | `/api/v1/fiscal-retail/pos/sales/{id}/returns` | `fiscal-retail.pos.returns.store` | `Modules\FiscalRetail\Http\Controllers\ReturnController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail` |
| `GET|HEAD` | `/api/v1/fiscal-retail/pos/sessions/{id}/cash-movements` | `fiscal-retail.pos.cash-movements.index` | `Modules\FiscalRetail\Http\Controllers\CashMovementController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail` |
| `POST` | `/api/v1/fiscal-retail/pos/sessions/{id}/cash-movements` | `fiscal-retail.pos.cash-movements.store` | `Modules\FiscalRetail\Http\Controllers\CashMovementController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail` |
| `GET|HEAD` | `/api/v1/fiscal-retail/pos/sessions/{id}/x-report` | `fiscal-retail.pos.x-report` | `Modules\FiscalRetail\Http\Controllers\SessionReportController@x` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail` |
| `GET|HEAD` | `/api/v1/fiscal-retail/pos/sessions/{id}/z-report` | `fiscal-retail.pos.z-report` | `Modules\FiscalRetail\Http\Controllers\SessionReportController@z` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail` |
| `GET|HEAD` | `/api/v1/fiscal-retail/pos/sync/conflicts` | `fiscal-retail.pos.sync.conflicts` | `Modules\FiscalRetail\Http\Controllers\SyncController@conflicts` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail` |
| `POST` | `/api/v1/fiscal-retail/pos/sync/conflicts/{id}/resolve` | `fiscal-retail.pos.sync.conflicts.resolve` | `Modules\FiscalRetail\Http\Controllers\SyncController@resolve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail` |
| `POST` | `/api/v1/fiscal-retail/pos/sync/sales` | `fiscal-retail.pos.sync.sales` | `Modules\FiscalRetail\Http\Controllers\SyncController@sales` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail` |
| `GET|HEAD` | `/api/v1/fiscal-retail/pos/terminals` | `fiscal-retail.pos.terminals.index` | `Modules\FiscalRetail\Http\Controllers\TerminalController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail` |
| `POST` | `/api/v1/fiscal-retail/pos/terminals` | `fiscal-retail.pos.terminals.store` | `Modules\FiscalRetail\Http\Controllers\TerminalController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail` |
| `GET|HEAD` | `/api/v1/fiscal-retail/pos/terminals/{id}` | `fiscal-retail.pos.terminals.show` | `Modules\FiscalRetail\Http\Controllers\TerminalController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail` |
| `PUT` | `/api/v1/fiscal-retail/pos/terminals/{id}` | `fiscal-retail.pos.terminals.update` | `Modules\FiscalRetail\Http\Controllers\TerminalController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail` |
| `DELETE` | `/api/v1/fiscal-retail/pos/terminals/{id}` | `fiscal-retail.pos.terminals.destroy` | `Modules\FiscalRetail\Http\Controllers\TerminalController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail` |
| `POST` | `/api/v1/fiscal-retail/pos/tickets` | `fiscal-retail.pos.tickets.store` | `Modules\FiscalRetail\Http\Controllers\TicketController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail` |
| `GET|HEAD` | `/api/v1/fiscal-retail/pos/tickets/{id}` | `fiscal-retail.pos.tickets.show` | `Modules\FiscalRetail\Http\Controllers\TicketController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail` |
| `GET|HEAD` | `/api/v1/fiscal-retail/pos/z-reports` | `fiscal-retail.pos.z-reports.index` | `Modules\FiscalRetail\Http\Controllers\SessionReportController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/fiscal-retail/commercial-documents`

- **Route Name**: `fiscal-retail.documents.index`
- **Action**: `Modules\FiscalRetail\Http\Controllers\CommercialDocumentController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `document_type`: `['nullable', 'in:sale,void,return']`
  - `gateway_status`: `['nullable', 'string', 'max:30']`
  - `from`: `['nullable', 'date']`
  - `to`: `['nullable', 'date']`
  - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($documents->items(), 'Commercial documents retrieved', meta: ['total' => $documents->total(), 'current_page' => $documents->currentPage(), 'last_page' => $documents->lastPage()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fiscal-retail/commercial-documents`

- **Route Name**: `fiscal-retail.documents.store`
- **Action**: `Modules\FiscalRetail\Http\Controllers\CommercialDocumentController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FiscalRetail\Http\Requests\StoreCommercialDocumentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `pos_sale_id`: `['nullable', 'uuid', Rule::exists('pos_sales', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))]`
    - `payment_method`: `['nullable', 'string', 'max:30']`
    - `lines`: `['required_without:pos_sale_id', 'array', 'min:1']`
    - `lines.*.description`: `['required', 'string', 'max:255']`
    - `lines.*.quantity`: `['required', 'numeric', 'gt:0']`
    - `lines.*.unit_price`: `['required', 'numeric', 'min:0']`
    - `lines.*.tax_rate`: `['required', 'numeric', 'between:0,100']`
    - `lines.*.vat_nature`: `['nullable', 'string', 'max:10']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **Inline Response**: `successResponse($document->load('lines'), 'Commercial document issued', Response::HTTP_CREATED)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'lines'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fiscal-retail/commercial-documents/{id}`

- **Route Name**: `fiscal-retail.documents.show`
- **Action**: `Modules\FiscalRetail\Http\Controllers\CommercialDocumentController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(CommercialDocument::with('lines')->findOrFail($id), 'Commercial document retrieved')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fiscal-retail/commercial-documents/{id}/retransmit`

- **Route Name**: `fiscal-retail.documents.retransmit`
- **Action**: `Modules\FiscalRetail\Http\Controllers\CommercialDocumentController@retransmit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($document->refresh(), 'Commercial document retransmitted')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($document->gateway_status !== CorrispettiviTransmitter::StatusFailed)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fiscal-retail/commercial-documents/{id}/return`

- **Route Name**: `fiscal-retail.documents.return`
- **Action**: `Modules\FiscalRetail\Http\Controllers\CommercialDocumentController@return`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `lines`: `['nullable', 'array']`
  - `lines.*.line_id`: `['required', 'uuid']`
  - `lines.*.quantity`: `['required', 'numeric', 'gt:0']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **Inline Response**: `successResponse($issue->return(CommercialDocument::findOrFail($id), $validated['lines'] ?? []), 'Return document issued', Response::HTTP_CREATED)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fiscal-retail/commercial-documents/{id}/void`

- **Route Name**: `fiscal-retail.documents.void`
- **Action**: `Modules\FiscalRetail\Http\Controllers\CommercialDocumentController@void`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 201, 401, 403, 404)
- **Inline Response**: `successResponse($issue->void(CommercialDocument::findOrFail($id)), 'Void document issued', Response::HTTP_CREATED)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fiscal-retail/corrispettivi/daily/{date}`

- **Route Name**: `fiscal-retail.corrispettivi.daily`
- **Action**: `Modules\FiscalRetail\Http\Controllers\CorrispettiviController@daily`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail`

#### Parametri di Route e Query String
- **Route Params**: `date`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(['business_date' => $day->toDateString(), 'timezone' => $clock->timezone(), 'closed' => $closed->isNotEmpty(), 'rows' => $closed->isNotEmpty() ? $closed : $aggregator->between($day, $day)], 'Daily corrispettivi retrieved')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fiscal-retail/corrispettivi/daily/{date}/close`

- **Route Name**: `fiscal-retail.corrispettivi.close`
- **Action**: `Modules\FiscalRetail\Http\Controllers\CorrispettiviController@close`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail`

#### Parametri di Route e Query String
- **Route Params**: `date`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 201, 401, 403, 404)
- **Inline Response**: `successResponse($close->execute($this->parsedDate($request, $date)), 'Corrispettivi day closed', Response::HTTP_CREATED)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fiscal-retail/corrispettivi/register`

- **Route Name**: `fiscal-retail.corrispettivi.register`
- **Action**: `Modules\FiscalRetail\Http\Controllers\CorrispettiviController@register`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `year`: `['required', 'integer', 'min:2000', 'max:2100']`
  - `month`: `['required', 'integer', 'between:1,12']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(['year' => (int) $validated['year'], 'month' => (int) $validated['month'], 'timezone' => $clock->timezone(), 'rows' => $rows, 'totals' => ['total_net' => $sum('total_net'), 'total_tax' => $sum('total_tax'), 'total_gross' => $sum('total_gross')]], 'Corrispettivi register retrieved')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fiscal-retail/omnichannel/catalog`

- **Route Name**: `fiscal-retail.omnichannel.catalog`
- **Action**: `Modules\FiscalRetail\Http\Controllers\OmnichannelController@catalog`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `pos_terminal_id`: `['nullable', 'uuid']`
  - `search`: `['nullable', 'string', 'max:120']`
  - `category_id`: `['nullable', 'uuid']`
  - `price_list_id`: `['nullable', 'uuid']`
  - `warehouse_id`: `['nullable', 'uuid']`
  - `updated_since`: `['nullable', 'date']`
  - `limit`: `['nullable', 'integer', 'min:1', 'max:500']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json($catalog->catalog($terminal, $validated['search'] ?? null, $validated['category_id'] ?? null, $validated['price_list_id'] ?? null, $validated['warehouse_id'] ?? null, (int) ($validated['limit'] ?? 200), $validated['updated_since'] ?? null))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', RetailPromotion::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fiscal-retail/omnichannel/events`

- **Route Name**: `fiscal-retail.omnichannel.events`
- **Action**: `Modules\FiscalRetail\Http\Controllers\OmnichannelController@events`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `latest`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `after`: `['nullable', 'integer', 'min:0']`
  - `type`: `['nullable', 'string', 'max:40']`
  - `limit`: `['nullable', 'integer', 'min:1', 'max:200']`
  - `latest`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\FiscalRetail\Http\Resources\RetailChannelEventResource`
  - `id`: `$this->id`
  - `type`: `$this->type`
  - `channel`: `$this->channel`
  - `payload`: `$this->payload`
  - `occurred_at`: `$this->occurred_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', RetailChannelEvent::class`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->boolean('latest'))`
  - Branch: `else (ramo negativo di `$request->boolean('latest')`)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fiscal-retail/omnichannel/overview`

- **Route Name**: `fiscal-retail.omnichannel.overview`
- **Action**: `Modules\FiscalRetail\Http\Controllers\OmnichannelController@overview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => ['sales_today' => $sales->map(static fn($rows, $channel): array => ['channel' => (string) $channel, 'count' => $rows->count(), 'total_gross' => number_format((float) $rows->sum('total_gross'), 2, '.', '')])->values()->all(), 'open_sessions' => PosSession::query()->where('status', 'open')->count(), 'held_stock' => $held->map(static fn($rows, $channel): array => ['channel' => (string) $channel, 'quantity' => number_format((float) $rows->sum('quantity'), 4, '.', '')])->values()->all(), 'active_promotions' => RetailPromotion::query()->where('is_active', true)->get()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', RetailChannelEvent::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fiscal-retail/omnichannel/reservations`

- **Route Name**: `fiscal-retail.omnichannel.reservations.store`
- **Action**: `Modules\FiscalRetail\Http\Controllers\OmnichannelController@reserve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FiscalRetail\Http\Requests\StockReservationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `channel`: `['required', 'string', 'max:30', 'alpha_dash']`
    - `reference`: `['required', 'string', 'max:120']`
    - `warehouse_id`: `['nullable', 'uuid', Rule::exists('warehouses', 'id')->where($ownOrGlobal)]`
    - `ttl_minutes`: `['nullable', 'integer', 'min:0', 'max:10080']`
    - `lines`: `['required', 'array', 'min:1', 'max:100']`
    - `lines.*.product_id`: `['required', 'uuid', Rule::exists('products', 'id')->where($ownOrGlobal)]`
    - `lines.*.quantity`: `['required', 'numeric', 'gt:0']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\FiscalRetail\Http\Resources\RetailStockReservationResource`
  - `id`: `$this->id`
  - `product_id`: `$this->product_id`
  - `warehouse_id`: `$this->warehouse_id`
  - `channel`: `$this->channel`
  - `quantity`: `$this->quantity`
  - `status`: `$this->status`
  - `reference`: `$this->reference`
  - `expires_at`: `$this->expires_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', RetailStockReservation::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fiscal-retail/omnichannel/reservations/{reference}/commit`

- **Route Name**: `fiscal-retail.omnichannel.reservations.commit`
- **Action**: `Modules\FiscalRetail\Http\Controllers\OmnichannelController@commit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail`

#### Parametri di Route e Query String
- **Route Params**: `reference`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => ['reference' => $reference, 'changed' => $reservations->close($reference, 'committed')]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', RetailStockReservation::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fiscal-retail/omnichannel/reservations/{reference}/release`

- **Route Name**: `fiscal-retail.omnichannel.reservations.release`
- **Action**: `Modules\FiscalRetail\Http\Controllers\OmnichannelController@release`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail`

#### Parametri di Route e Query String
- **Route Params**: `reference`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => ['reference' => $reference, 'changed' => $reservations->close($reference, 'released')]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', RetailStockReservation::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fiscal-retail/omnichannel/stock`

- **Route Name**: `fiscal-retail.omnichannel.stock`
- **Action**: `Modules\FiscalRetail\Http\Controllers\OmnichannelController@stock`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `warehouse_id`: `['nullable', 'uuid']`
  - `limit`: `['nullable', 'integer', 'min:1', 'max:500']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $rows->all()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', RetailStockReservation::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fiscal-retail/pos/gift-cards`

- **Route Name**: `fiscal-retail.pos.gift-cards.index`
- **Action**: `Modules\FiscalRetail\Http\Controllers\GiftCardController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `status`
  - `type`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\FiscalRetail\Http\Resources\RetailGiftCardResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `type`: `$this->type`
  - `initial_amount`: `$this->initial_amount`
  - `balance`: `$this->balance`
  - `currency`: `$this->currency`
  - `status`: `$this->status`
  - `contact_id`: `$this->contact_id`
  - `expires_at`: `$this->expires_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', RetailGiftCard::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fiscal-retail/pos/gift-cards`

- **Route Name**: `fiscal-retail.pos.gift-cards.store`
- **Action**: `Modules\FiscalRetail\Http\Controllers\GiftCardController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FiscalRetail\Http\Requests\GiftCardRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `type`: `['required', Rule::in(RetailGiftCard::Types)]`
    - `amount`: `['required', 'numeric', 'gt:0', 'max:99999']`
    - `code`: `['nullable', 'string', 'min:4', 'max:40', 'alpha_dash']`
    - `contact_id`: `['nullable', 'uuid', Rule::exists('contacts', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))]`
    - `expires_at`: `['nullable', 'date', 'after:now']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\FiscalRetail\Http\Resources\RetailGiftCardResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `type`: `$this->type`
  - `initial_amount`: `$this->initial_amount`
  - `balance`: `$this->balance`
  - `currency`: `$this->currency`
  - `status`: `$this->status`
  - `contact_id`: `$this->contact_id`
  - `expires_at`: `$this->expires_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', RetailGiftCard::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fiscal-retail/pos/gift-cards/lookup/{code}`

- **Route Name**: `fiscal-retail.pos.gift-cards.lookup`
- **Action**: `Modules\FiscalRetail\Http\Controllers\GiftCardController@lookup`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail`

#### Parametri di Route e Query String
- **Route Params**: `code`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\FiscalRetail\Http\Resources\RetailGiftCardResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `type`: `$this->type`
  - `initial_amount`: `$this->initial_amount`
  - `balance`: `$this->balance`
  - `currency`: `$this->currency`
  - `status`: `$this->status`
  - `contact_id`: `$this->contact_id`
  - `expires_at`: `$this->expires_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', RetailGiftCard::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fiscal-retail/pos/gift-cards/{id}/cancel`

- **Route Name**: `fiscal-retail.pos.gift-cards.cancel`
- **Action**: `Modules\FiscalRetail\Http\Controllers\GiftCardController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\FiscalRetail\Http\Resources\RetailGiftCardResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `type`: `$this->type`
  - `initial_amount`: `$this->initial_amount`
  - `balance`: `$this->balance`
  - `currency`: `$this->currency`
  - `status`: `$this->status`
  - `contact_id`: `$this->contact_id`
  - `expires_at`: `$this->expires_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $card`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fiscal-retail/pos/promotions`

- **Route Name**: `fiscal-retail.pos.promotions.index`
- **Action**: `Modules\FiscalRetail\Http\Controllers\PromotionController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `type`
  - `is_active`
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\FiscalRetail\Http\Resources\RetailPromotionResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `type`: `$this->type`
  - `value`: `$this->value`
  - `product_id`: `$this->product_id`
  - `buy_quantity`: `$this->buy_quantity`
  - `get_quantity`: `$this->get_quantity`
  - `min_subtotal`: `$this->min_subtotal`
  - `starts_at`: `$this->starts_at?->toIso8601String()`
  - `ends_at`: `$this->ends_at?->toIso8601String()`
  - `weekdays`: `$this->weekdays ?? []`
  - `time_from`: `$this->time_from`
  - `time_to`: `$this->time_to`
  - `priority`: `$this->priority`
  - `is_stackable`: `$this->is_stackable`
  - `is_active`: `$this->is_active`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', RetailPromotion::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fiscal-retail/pos/promotions`

- **Route Name**: `fiscal-retail.pos.promotions.store`
- **Action**: `Modules\FiscalRetail\Http\Controllers\PromotionController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FiscalRetail\Http\Requests\RetailPromotionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$required, 'string', 'max:40', Rule::unique('retail_promotions', 'code')->where('tenant_id', $tenantId)->whereNull('deleted_at')->ignore($this->route('id'))]`
    - `name`: `[$required, 'string', 'max:190']`
    - `type`: `[$required, Rule::in(RetailPromotion::Types)]`
    - `value`: `['nullable', 'numeric', 'gt:0', 'required_if:type,percentage', 'required_if:type,fixed', Rule::when($this->input('type') === 'percentage', ['max:100'])]`
    - `product_id`: `['nullable', 'uuid', 'required_if:type,buy_x_get_y', Rule::exists('products', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))]`
    - `buy_quantity`: `['nullable', 'integer', 'min:1', 'max:1000', 'required_if:type,buy_x_get_y']`
    - `get_quantity`: `['nullable', 'integer', 'min:1', 'max:1000', 'required_if:type,buy_x_get_y']`
    - `min_subtotal`: `['nullable', 'numeric', 'min:0']`
    - `starts_at`: `['nullable', 'date']`
    - `ends_at`: `['nullable', 'date', 'after_or_equal:starts_at']`
    - `weekdays`: `['nullable', 'array', 'max:7']`
    - `weekdays.*`: `['integer', 'between:1,7', 'distinct']`
    - `time_from`: `['nullable', 'date_format:H:i', 'required_with:time_to']`
    - `time_to`: `['nullable', 'date_format:H:i', 'required_with:time_from']`
    - `priority`: `['nullable', 'integer', 'between:-1000,1000']`
    - `is_stackable`: `['nullable', 'boolean']`
    - `is_active`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\FiscalRetail\Http\Resources\RetailPromotionResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `type`: `$this->type`
  - `value`: `$this->value`
  - `product_id`: `$this->product_id`
  - `buy_quantity`: `$this->buy_quantity`
  - `get_quantity`: `$this->get_quantity`
  - `min_subtotal`: `$this->min_subtotal`
  - `starts_at`: `$this->starts_at?->toIso8601String()`
  - `ends_at`: `$this->ends_at?->toIso8601String()`
  - `weekdays`: `$this->weekdays ?? []`
  - `time_from`: `$this->time_from`
  - `time_to`: `$this->time_to`
  - `priority`: `$this->priority`
  - `is_stackable`: `$this->is_stackable`
  - `is_active`: `$this->is_active`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', RetailPromotion::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fiscal-retail/pos/promotions/preview`

- **Route Name**: `fiscal-retail.pos.promotions.preview`
- **Action**: `Modules\FiscalRetail\Http\Controllers\PromotionController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FiscalRetail\Http\Requests\TicketItemsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `pos_terminal_id`: `['nullable', 'uuid', Rule::exists('pos_terminals', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => ['items' => $quote['items'], 'promotions' => $quote['applied'], 'discount_total' => $quote['discount_total'], 'total_net' => $quote['total_net'], 'total_tax' => $quote['total_tax'], 'total_gross' => $quote['total_gross']]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', RetailPromotion::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fiscal-retail/pos/promotions/{id}`

- **Route Name**: `fiscal-retail.pos.promotions.show`
- **Action**: `Modules\FiscalRetail\Http\Controllers\PromotionController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\FiscalRetail\Http\Resources\RetailPromotionResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `type`: `$this->type`
  - `value`: `$this->value`
  - `product_id`: `$this->product_id`
  - `buy_quantity`: `$this->buy_quantity`
  - `get_quantity`: `$this->get_quantity`
  - `min_subtotal`: `$this->min_subtotal`
  - `starts_at`: `$this->starts_at?->toIso8601String()`
  - `ends_at`: `$this->ends_at?->toIso8601String()`
  - `weekdays`: `$this->weekdays ?? []`
  - `time_from`: `$this->time_from`
  - `time_to`: `$this->time_to`
  - `priority`: `$this->priority`
  - `is_stackable`: `$this->is_stackable`
  - `is_active`: `$this->is_active`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $promotion`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/fiscal-retail/pos/promotions/{id}`

- **Route Name**: `fiscal-retail.pos.promotions.update`
- **Action**: `Modules\FiscalRetail\Http\Controllers\PromotionController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FiscalRetail\Http\Requests\RetailPromotionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$required, 'string', 'max:40', Rule::unique('retail_promotions', 'code')->where('tenant_id', $tenantId)->whereNull('deleted_at')->ignore($this->route('id'))]`
    - `name`: `[$required, 'string', 'max:190']`
    - `type`: `[$required, Rule::in(RetailPromotion::Types)]`
    - `value`: `['nullable', 'numeric', 'gt:0', 'required_if:type,percentage', 'required_if:type,fixed', Rule::when($this->input('type') === 'percentage', ['max:100'])]`
    - `product_id`: `['nullable', 'uuid', 'required_if:type,buy_x_get_y', Rule::exists('products', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))]`
    - `buy_quantity`: `['nullable', 'integer', 'min:1', 'max:1000', 'required_if:type,buy_x_get_y']`
    - `get_quantity`: `['nullable', 'integer', 'min:1', 'max:1000', 'required_if:type,buy_x_get_y']`
    - `min_subtotal`: `['nullable', 'numeric', 'min:0']`
    - `starts_at`: `['nullable', 'date']`
    - `ends_at`: `['nullable', 'date', 'after_or_equal:starts_at']`
    - `weekdays`: `['nullable', 'array', 'max:7']`
    - `weekdays.*`: `['integer', 'between:1,7', 'distinct']`
    - `time_from`: `['nullable', 'date_format:H:i', 'required_with:time_to']`
    - `time_to`: `['nullable', 'date_format:H:i', 'required_with:time_from']`
    - `priority`: `['nullable', 'integer', 'between:-1000,1000']`
    - `is_stackable`: `['nullable', 'boolean']`
    - `is_active`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\FiscalRetail\Http\Resources\RetailPromotionResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `type`: `$this->type`
  - `value`: `$this->value`
  - `product_id`: `$this->product_id`
  - `buy_quantity`: `$this->buy_quantity`
  - `get_quantity`: `$this->get_quantity`
  - `min_subtotal`: `$this->min_subtotal`
  - `starts_at`: `$this->starts_at?->toIso8601String()`
  - `ends_at`: `$this->ends_at?->toIso8601String()`
  - `weekdays`: `$this->weekdays ?? []`
  - `time_from`: `$this->time_from`
  - `time_to`: `$this->time_to`
  - `priority`: `$this->priority`
  - `is_stackable`: `$this->is_stackable`
  - `is_active`: `$this->is_active`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $promotion`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/fiscal-retail/pos/promotions/{id}`

- **Route Name**: `fiscal-retail.pos.promotions.destroy`
- **Action**: `Modules\FiscalRetail\Http\Controllers\PromotionController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 204, 401, 403, 404)
- **Inline Response**: `response()->json(null, 204)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $promotion`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fiscal-retail/pos/returns`

- **Route Name**: `fiscal-retail.pos.returns.index`
- **Action**: `Modules\FiscalRetail\Http\Controllers\ReturnController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `pos_sale_id`
  - `pos_session_id`
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\FiscalRetail\Http\Resources\RetailReturnResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `pos_sale_id`: `$this->pos_sale_id`
  - `pos_session_id`: `$this->pos_session_id`
  - `exchange_sale_id`: `$this->exchange_sale_id`
  - `commercial_document_id`: `$this->commercial_document_id`
  - `reason`: `$this->reason`
  - `refund_method`: `$this->refund_method`
  - `total_net`: `$this->total_net`
  - `total_tax`: `$this->total_tax`
  - `total_gross`: `$this->total_gross`
  - `credit_applied`: `$this->credit_applied`
  - `cash_refunded`: `$this->cash_refunded`
  - `other_refunded`: `$this->other_refunded`
  - `store_credit_code`: `$this->store_credit_code`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn(RetailReturnLine $line): array => ['id' => $line->id, 'pos_sale_item_id' => $line->pos_sale_item_id, 'description' => $line->description, 'quantity' => $line->quantity, 'tax_rate' => $line->tax_rate, 'net_amount' => $line->net_amount, 'tax_amount' => $line->tax_amount, 'gross_amount' => $line->gross_amount])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', RetailReturn::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fiscal-retail/pos/returns/{id}`

- **Route Name**: `fiscal-retail.pos.returns.show`
- **Action**: `Modules\FiscalRetail\Http\Controllers\ReturnController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\FiscalRetail\Http\Resources\RetailReturnResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `pos_sale_id`: `$this->pos_sale_id`
  - `pos_session_id`: `$this->pos_session_id`
  - `exchange_sale_id`: `$this->exchange_sale_id`
  - `commercial_document_id`: `$this->commercial_document_id`
  - `reason`: `$this->reason`
  - `refund_method`: `$this->refund_method`
  - `total_net`: `$this->total_net`
  - `total_tax`: `$this->total_tax`
  - `total_gross`: `$this->total_gross`
  - `credit_applied`: `$this->credit_applied`
  - `cash_refunded`: `$this->cash_refunded`
  - `other_refunded`: `$this->other_refunded`
  - `store_credit_code`: `$this->store_credit_code`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn(RetailReturnLine $line): array => ['id' => $line->id, 'pos_sale_item_id' => $line->pos_sale_item_id, 'description' => $line->description, 'quantity' => $line->quantity, 'tax_rate' => $line->tax_rate, 'net_amount' => $line->net_amount, 'tax_amount' => $line->tax_amount, 'gross_amount' => $line->gross_amount])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $return`
- **Eager Loading (`with`/`load`)**: `'lines'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fiscal-retail/pos/sales/{id}/invoice`

- **Route Name**: `fiscal-retail.pos.sales.invoice`
- **Action**: `Modules\FiscalRetail\Http\Controllers\PosInvoiceController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FiscalRetail\Http\Requests\PosInvoiceRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `contact_id`: `['required', 'uuid', Rule::exists('contacts', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))]`
    - `simplified`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => ['invoice_id' => (string) $invoice->id, 'invoice_number' => $invoice->invoice_number, 'pos_sale_id' => (string) $sale->id]], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $sale`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fiscal-retail/pos/sales/{id}/refund`

- **Route Name**: `fiscal-retail.pos.sales.refund`
- **Action**: `Modules\FiscalRetail\Http\Controllers\ReturnController@refundSale`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FiscalRetail\Http\Requests\RetailSaleRefundRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `pos_session_id`: `['required', 'uuid', Rule::exists('pos_sessions', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))]`
    - `refund_method`: `['required', Rule::in(RetailReturn::RefundMethods)]`
    - `reason`: `['nullable', 'string', 'max:190']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\FiscalRetail\Http\Resources\RetailReturnResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `pos_sale_id`: `$this->pos_sale_id`
  - `pos_session_id`: `$this->pos_session_id`
  - `exchange_sale_id`: `$this->exchange_sale_id`
  - `commercial_document_id`: `$this->commercial_document_id`
  - `reason`: `$this->reason`
  - `refund_method`: `$this->refund_method`
  - `total_net`: `$this->total_net`
  - `total_tax`: `$this->total_tax`
  - `total_gross`: `$this->total_gross`
  - `credit_applied`: `$this->credit_applied`
  - `cash_refunded`: `$this->cash_refunded`
  - `other_refunded`: `$this->other_refunded`
  - `store_credit_code`: `$this->store_credit_code`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn(RetailReturnLine $line): array => ['id' => $line->id, 'pos_sale_item_id' => $line->pos_sale_item_id, 'description' => $line->description, 'quantity' => $line->quantity, 'tax_rate' => $line->tax_rate, 'net_amount' => $line->net_amount, 'tax_amount' => $line->tax_amount, 'gross_amount' => $line->gross_amount])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', RetailReturn::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fiscal-retail/pos/sales/{id}/returns`

- **Route Name**: `fiscal-retail.pos.returns.store`
- **Action**: `Modules\FiscalRetail\Http\Controllers\ReturnController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FiscalRetail\Http\Requests\RetailReturnRequest`
  - **Regole**:
    - `pos_session_id`: `['required', 'uuid', Rule::exists('pos_sessions', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))]`
    - `lines`: `['required', 'array', 'min:1']`
    - `lines.*.pos_sale_item_id`: `['required', 'uuid', 'distinct']`
    - `lines.*.quantity`: `['required', 'numeric', 'gt:0']`
    - `refund_method`: `['required', Rule::in(RetailReturn::RefundMethods)]`
    - `reason`: `['nullable', 'string', 'max:190']`
    - `exchange`: `['nullable', 'array']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\FiscalRetail\Http\Resources\RetailReturnResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `pos_sale_id`: `$this->pos_sale_id`
  - `pos_session_id`: `$this->pos_session_id`
  - `exchange_sale_id`: `$this->exchange_sale_id`
  - `commercial_document_id`: `$this->commercial_document_id`
  - `reason`: `$this->reason`
  - `refund_method`: `$this->refund_method`
  - `total_net`: `$this->total_net`
  - `total_tax`: `$this->total_tax`
  - `total_gross`: `$this->total_gross`
  - `credit_applied`: `$this->credit_applied`
  - `cash_refunded`: `$this->cash_refunded`
  - `other_refunded`: `$this->other_refunded`
  - `store_credit_code`: `$this->store_credit_code`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn(RetailReturnLine $line): array => ['id' => $line->id, 'pos_sale_item_id' => $line->pos_sale_item_id, 'description' => $line->description, 'quantity' => $line->quantity, 'tax_rate' => $line->tax_rate, 'net_amount' => $line->net_amount, 'tax_amount' => $line->tax_amount, 'gross_amount' => $line->gross_amount])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', RetailReturn::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fiscal-retail/pos/sessions/{id}/cash-movements`

- **Route Name**: `fiscal-retail.pos.cash-movements.index`
- **Action**: `Modules\FiscalRetail\Http\Controllers\CashMovementController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\FiscalRetail\Http\Resources\RetailCashMovementResource`
  - `id`: `$this->id`
  - `pos_session_id`: `$this->pos_session_id`
  - `type`: `$this->type`
  - `amount`: `$this->amount`
  - `reason`: `$this->reason`
  - `user_id`: `$this->user_id`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', RetailCashMovement::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fiscal-retail/pos/sessions/{id}/cash-movements`

- **Route Name**: `fiscal-retail.pos.cash-movements.store`
- **Action**: `Modules\FiscalRetail\Http\Controllers\CashMovementController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FiscalRetail\Http\Requests\CashMovementRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `type`: `['required', Rule::in(RetailCashMovement::Types)]`
    - `amount`: `['required', 'numeric', 'gt:0', 'max:9999999']`
    - `reason`: `['nullable', 'string', 'max:190', 'required_if:type,pay_out']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\FiscalRetail\Http\Resources\RetailCashMovementResource`
  - `id`: `$this->id`
  - `pos_session_id`: `$this->pos_session_id`
  - `type`: `$this->type`
  - `amount`: `$this->amount`
  - `reason`: `$this->reason`
  - `user_id`: `$this->user_id`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', RetailCashMovement::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fiscal-retail/pos/sessions/{id}/x-report`

- **Route Name**: `fiscal-retail.pos.x-report`
- **Action**: `Modules\FiscalRetail\Http\Controllers\SessionReportController@x`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $reports->x($session, $request->user() !== null ? (string) $request->user()->getKey() : null)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', RetailSessionReport::class`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($session->status !== 'open')`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fiscal-retail/pos/sessions/{id}/z-report`

- **Route Name**: `fiscal-retail.pos.z-report`
- **Action**: `Modules\FiscalRetail\Http\Controllers\SessionReportController@z`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\FiscalRetail\Http\Resources\RetailSessionReportResource`
  - `id`: `$this->id`
  - `kind`: `$this->kind`
  - `number`: `$this->number`
  - `pos_session_id`: `$this->pos_session_id`
  - `business_date`: `$this->business_date->toDateString()`
  - `totals`: `$this->totals`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', RetailSessionReport::class`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($session->status !== 'closed')`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fiscal-retail/pos/sync/conflicts`

- **Route Name**: `fiscal-retail.pos.sync.conflicts`
- **Action**: `Modules\FiscalRetail\Http\Controllers\SyncController@conflicts`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\FiscalRetail\Http\Resources\RetailSyncConflictResource`
  - `id`: `$this->id`
  - `client_uuid`: `$this->client_uuid`
  - `pos_terminal_id`: `$this->pos_terminal_id`
  - `reason`: `$this->reason`
  - `message`: `$this->message`
  - `payload`: `$this->payload`
  - `resolution`: `$this->resolution`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', RetailSyncConflict::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fiscal-retail/pos/sync/conflicts/{id}/resolve`

- **Route Name**: `fiscal-retail.pos.sync.conflicts.resolve`
- **Action**: `Modules\FiscalRetail\Http\Controllers\SyncController@resolve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FiscalRetail\Http\Requests\SyncConflictResolveRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `action`: `['required', Rule::in(['discard', 'reassign'])]`
    - `pos_session_id`: `['required_if:action,reassign', 'nullable', 'uuid', Rule::exists('pos_sessions', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))]`
    - `note`: `['nullable', 'string', 'max:190']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\FiscalRetail\Http\Resources\RetailSyncConflictResource`
  - `id`: `$this->id`
  - `client_uuid`: `$this->client_uuid`
  - `pos_terminal_id`: `$this->pos_terminal_id`
  - `reason`: `$this->reason`
  - `message`: `$this->message`
  - `payload`: `$this->payload`
  - `resolution`: `$this->resolution`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $conflict`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fiscal-retail/pos/sync/sales`

- **Route Name**: `fiscal-retail.pos.sync.sales`
- **Action**: `Modules\FiscalRetail\Http\Controllers\SyncController@sales`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FiscalRetail\Http\Requests\OfflineSalesRequest`
  - **Regole**:
    - `pos_terminal_id`: `['nullable', 'uuid', Rule::exists('pos_terminals', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))]`
    - `sales`: `['required', 'array', 'min:1', "max:{$max}"]`
    - `sales.*.client_uuid`: `['required', 'uuid', 'distinct']`
    - `sales.*.pos_session_id`: `['required', 'uuid']`
    - `sales.*.offline_receipt_number`: `['nullable', 'string', 'max:50']`
    - `sales.*.offline_created_at`: `['nullable', 'date']`
    - `sales.*.contact_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $results, 'meta' => ['created' => count(array_filter($results, static fn(array $row): bool => $row['status'] === 'created')), 'duplicate' => count(array_filter($results, static fn(array $row): bool => $row['status'] === 'duplicate')), 'conflict' => count(array_filter($results, static fn(array $row): bool => $row['status'] === 'conflict'))]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', PosSale::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fiscal-retail/pos/terminals`

- **Route Name**: `fiscal-retail.pos.terminals.index`
- **Action**: `Modules\FiscalRetail\Http\Controllers\TerminalController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\FiscalRetail\Http\Resources\PosTerminalResource`
  - `id`: `$this->id`
  - `terminal_code`: `$this->terminal_code`
  - `name`: `$this->name`
  - `channel`: `$this->channel`
  - `branch_name`: `$this->branch_name`
  - `warehouse_id`: `$this->warehouse_id`
  - `price_list_id`: `$this->price_list_id`
  - `hardware_serial`: `$this->hardware_serial`
  - `rt_serial_number`: `$this->rt_serial_number`
  - `fiscal_printer_model`: `$this->fiscal_printer_model`
  - `payment_terminal_provider`: `$this->payment_terminal_provider`
  - `payment_methods`: `$this->payment_methods ?? []`
  - `offline_enabled`: `(bool) $this->offline_enabled`
  - `receipt_prefix`: `$this->receipt_prefix`
  - `is_active`: `(bool) $this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', PosTerminal::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fiscal-retail/pos/terminals`

- **Route Name**: `fiscal-retail.pos.terminals.store`
- **Action**: `Modules\FiscalRetail\Http\Controllers\TerminalController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FiscalRetail\Http\Requests\PosTerminalRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `terminal_code`: `[$required, 'string', 'max:50', Rule::unique('pos_terminals', 'terminal_code')->where('tenant_id', $tenantId)->whereNull('deleted_at')->ignore($current)]`
    - `name`: `[$required, 'string', 'max:255']`
    - `channel`: `['nullable', Rule::in(['physical', 'web'])]`
    - `branch_name`: `['nullable', 'string', 'max:120']`
    - `warehouse_id`: `['nullable', 'uuid', Rule::exists('warehouses', 'id')->where($ownOrGlobal)]`
    - `price_list_id`: `['nullable', 'uuid', Rule::exists('price_lists', 'id')->where($ownOrGlobal)]`
    - `hardware_serial`: `['nullable', 'string', 'max:100']`
    - `rt_serial_number`: `['nullable', 'string', 'max:50']`
    - `fiscal_printer_model`: `['nullable', 'string', 'max:80']`
    - `payment_terminal_provider`: `['nullable', 'string', 'max:60']`
    - `payment_methods`: `['nullable', 'array', 'max:12']`
    - `payment_methods.*`: `['string', Rule::in(RetailSalePayment::Methods)]`
    - `offline_enabled`: `['nullable', 'boolean']`
    - `receipt_prefix`: `['nullable', 'string', 'max:10', 'alpha_dash']`
    - `is_active`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\FiscalRetail\Http\Resources\PosTerminalResource`
  - `id`: `$this->id`
  - `terminal_code`: `$this->terminal_code`
  - `name`: `$this->name`
  - `channel`: `$this->channel`
  - `branch_name`: `$this->branch_name`
  - `warehouse_id`: `$this->warehouse_id`
  - `price_list_id`: `$this->price_list_id`
  - `hardware_serial`: `$this->hardware_serial`
  - `rt_serial_number`: `$this->rt_serial_number`
  - `fiscal_printer_model`: `$this->fiscal_printer_model`
  - `payment_terminal_provider`: `$this->payment_terminal_provider`
  - `payment_methods`: `$this->payment_methods ?? []`
  - `offline_enabled`: `(bool) $this->offline_enabled`
  - `receipt_prefix`: `$this->receipt_prefix`
  - `is_active`: `(bool) $this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', PosTerminal::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fiscal-retail/pos/terminals/{id}`

- **Route Name**: `fiscal-retail.pos.terminals.show`
- **Action**: `Modules\FiscalRetail\Http\Controllers\TerminalController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\FiscalRetail\Http\Resources\PosTerminalResource`
  - `id`: `$this->id`
  - `terminal_code`: `$this->terminal_code`
  - `name`: `$this->name`
  - `channel`: `$this->channel`
  - `branch_name`: `$this->branch_name`
  - `warehouse_id`: `$this->warehouse_id`
  - `price_list_id`: `$this->price_list_id`
  - `hardware_serial`: `$this->hardware_serial`
  - `rt_serial_number`: `$this->rt_serial_number`
  - `fiscal_printer_model`: `$this->fiscal_printer_model`
  - `payment_terminal_provider`: `$this->payment_terminal_provider`
  - `payment_methods`: `$this->payment_methods ?? []`
  - `offline_enabled`: `(bool) $this->offline_enabled`
  - `receipt_prefix`: `$this->receipt_prefix`
  - `is_active`: `(bool) $this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $terminal`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/fiscal-retail/pos/terminals/{id}`

- **Route Name**: `fiscal-retail.pos.terminals.update`
- **Action**: `Modules\FiscalRetail\Http\Controllers\TerminalController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FiscalRetail\Http\Requests\PosTerminalRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `terminal_code`: `[$required, 'string', 'max:50', Rule::unique('pos_terminals', 'terminal_code')->where('tenant_id', $tenantId)->whereNull('deleted_at')->ignore($current)]`
    - `name`: `[$required, 'string', 'max:255']`
    - `channel`: `['nullable', Rule::in(['physical', 'web'])]`
    - `branch_name`: `['nullable', 'string', 'max:120']`
    - `warehouse_id`: `['nullable', 'uuid', Rule::exists('warehouses', 'id')->where($ownOrGlobal)]`
    - `price_list_id`: `['nullable', 'uuid', Rule::exists('price_lists', 'id')->where($ownOrGlobal)]`
    - `hardware_serial`: `['nullable', 'string', 'max:100']`
    - `rt_serial_number`: `['nullable', 'string', 'max:50']`
    - `fiscal_printer_model`: `['nullable', 'string', 'max:80']`
    - `payment_terminal_provider`: `['nullable', 'string', 'max:60']`
    - `payment_methods`: `['nullable', 'array', 'max:12']`
    - `payment_methods.*`: `['string', Rule::in(RetailSalePayment::Methods)]`
    - `offline_enabled`: `['nullable', 'boolean']`
    - `receipt_prefix`: `['nullable', 'string', 'max:10', 'alpha_dash']`
    - `is_active`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\FiscalRetail\Http\Resources\PosTerminalResource`
  - `id`: `$this->id`
  - `terminal_code`: `$this->terminal_code`
  - `name`: `$this->name`
  - `channel`: `$this->channel`
  - `branch_name`: `$this->branch_name`
  - `warehouse_id`: `$this->warehouse_id`
  - `price_list_id`: `$this->price_list_id`
  - `hardware_serial`: `$this->hardware_serial`
  - `rt_serial_number`: `$this->rt_serial_number`
  - `fiscal_printer_model`: `$this->fiscal_printer_model`
  - `payment_terminal_provider`: `$this->payment_terminal_provider`
  - `payment_methods`: `$this->payment_methods ?? []`
  - `offline_enabled`: `(bool) $this->offline_enabled`
  - `receipt_prefix`: `$this->receipt_prefix`
  - `is_active`: `(bool) $this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $terminal`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/fiscal-retail/pos/terminals/{id}`

- **Route Name**: `fiscal-retail.pos.terminals.destroy`
- **Action**: `Modules\FiscalRetail\Http\Controllers\TerminalController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $terminal`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (PosSession::query()->where('pos_terminal_id', $terminal->id)->where('status', 'open')->exists())`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `POST /api/v1/fiscal-retail/pos/tickets`

- **Route Name**: `fiscal-retail.pos.tickets.store`
- **Action**: `Modules\FiscalRetail\Http\Controllers\TicketController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FiscalRetail\Http\Requests\TicketRequest`
  - **Regole**:
    - `pos_session_id`: `['required', 'uuid', Rule::exists('pos_sessions', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))]`
    - `client_uuid`: `['nullable', 'uuid']`
    - `offline_receipt_number`: `['nullable', 'string', 'max:50']`
    - `offline_created_at`: `['nullable', 'date']`
    - `contact_id`: `['nullable', 'uuid', Rule::exists('contacts', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\FiscalRetail\Http\Resources\TicketResource`
  - `id`: `$this->id`
  - `pos_session_id`: `$this->pos_session_id`
  - `receipt_number`: `$this->receipt_number`
  - `status`: `$this->status`
  - `contact_id`: `$this->contact_id`
  - `total_net`: `$this->total_net`
  - `total_tax`: `$this->total_tax`
  - `total_gross`: `$this->total_gross`
  - `payment_method`: `$this->payment_method`
  - `items`: `$this->items->map(static fn(PosSaleItem $item): array => ['id' => $item->id, 'product_id' => $item->product_id, 'description' => $item->description, 'quantity' => (string) $item->quantity, 'unit_price' => (string) $item->unit_price, 'tax_rate' => (string) $item->tax_rate, 'line_total' => (string) $item->line_total])->all()`
  - `payments`: `RetailSalePayment::query()->where('pos_sale_id', $this->id)->orderBy('created_at')->get()->map(static fn(RetailSalePayment $payment): array => ['method' => $payment->method, 'amount' => $payment->amount, 'reference' => $payment->reference])->all()`
  - `promotions`: `RetailSalePromotion::query()->where('pos_sale_id', $this->id)->get()->map(static fn(RetailSalePromotion $promotion): array => ['code' => $promotion->code, 'name' => $promotion->name, 'discount_net' => $promotion->discount_net])->all()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', PosSale::class`
- **Eager Loading (`with`/`load`)**: `'items'`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (isset($validated['client_uuid']))`
  - Branch: `if ($session->status !== 'open' && !PosSale::query()->where('client_uuid', $validated['client_uuid'])->exists())`
  - Branch: `if ($outcome['sale_id'] === null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fiscal-retail/pos/tickets/{id}`

- **Route Name**: `fiscal-retail.pos.tickets.show`
- **Action**: `Modules\FiscalRetail\Http\Controllers\TicketController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\FiscalRetail\Http\Resources\TicketResource`
  - `id`: `$this->id`
  - `pos_session_id`: `$this->pos_session_id`
  - `receipt_number`: `$this->receipt_number`
  - `status`: `$this->status`
  - `contact_id`: `$this->contact_id`
  - `total_net`: `$this->total_net`
  - `total_tax`: `$this->total_tax`
  - `total_gross`: `$this->total_gross`
  - `payment_method`: `$this->payment_method`
  - `items`: `$this->items->map(static fn(PosSaleItem $item): array => ['id' => $item->id, 'product_id' => $item->product_id, 'description' => $item->description, 'quantity' => (string) $item->quantity, 'unit_price' => (string) $item->unit_price, 'tax_rate' => (string) $item->tax_rate, 'line_total' => (string) $item->line_total])->all()`
  - `payments`: `RetailSalePayment::query()->where('pos_sale_id', $this->id)->orderBy('created_at')->get()->map(static fn(RetailSalePayment $payment): array => ['method' => $payment->method, 'amount' => $payment->amount, 'reference' => $payment->reference])->all()`
  - `promotions`: `RetailSalePromotion::query()->where('pos_sale_id', $this->id)->get()->map(static fn(RetailSalePromotion $promotion): array => ['code' => $promotion->code, 'name' => $promotion->name, 'discount_net' => $promotion->discount_net])->all()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $sale`
- **Eager Loading (`with`/`load`)**: `'items'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fiscal-retail/pos/z-reports`

- **Route Name**: `fiscal-retail.pos.z-reports.index`
- **Action**: `Modules\FiscalRetail\Http\Controllers\SessionReportController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `from`
  - `to`
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `from`: `['nullable', 'date']`
  - `to`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\FiscalRetail\Http\Resources\RetailSessionReportResource`
  - `id`: `$this->id`
  - `kind`: `$this->kind`
  - `number`: `$this->number`
  - `pos_session_id`: `$this->pos_session_id`
  - `business_date`: `$this->business_date->toDateString()`
  - `totals`: `$this->totals`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', RetailSessionReport::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

