# Modulo: SCRAP METAL TRADING

Totale endpoint: **21**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/scrap-metal/dashboard` | `-` | `Modules\ScrapMetalTrading\Http\Controllers\ScrapMetalTradingController@dashboard` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/scrap-metal/fixing-contracts` | `-` | `Modules\ScrapMetalTrading\Http\Controllers\ScrapMetalTradingController@indexFixingContracts` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/scrap-metal/fixing-contracts` | `-` | `Modules\ScrapMetalTrading\Http\Controllers\ScrapMetalTradingController@storeFixingContract` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/scrap-metal/lme-quotes` | `-` | `Modules\ScrapMetalTrading\Http\Controllers\ScrapMetalTradingController@indexLmeQuotes` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/scrap-metal/lme-quotes` | `-` | `Modules\ScrapMetalTrading\Http\Controllers\ScrapMetalTradingController@upsertLmeQuote` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/scrap-metal/lme-quotes/sync` | `-` | `Modules\ScrapMetalTrading\Http\Controllers\ScrapMetalTradingController@syncLmeQuotes` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/scrap-metal/purchase-receipts` | `-` | `Modules\ScrapMetalTrading\Http\Controllers\ScrapMetalTradingController@indexPurchaseReceipts` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/scrap-metal/purchase-receipts` | `-` | `Modules\ScrapMetalTrading\Http\Controllers\ScrapMetalTradingController@storePurchaseReceipt` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/scrap-metal/purchase-receipts/{id}/verify-id` | `-` | `Modules\ScrapMetalTrading\Http\Controllers\ScrapMetalTradingController@verifyPurchaseReceiptId` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/scrap-metal/tickets` | `-` | `Modules\ScrapMetalTrading\Http\Controllers\ScrapMetalTradingController@indexTickets` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/scrap-metal/tickets` | `-` | `Modules\ScrapMetalTrading\Http\Controllers\ScrapMetalTradingController@storeTicket` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/scrap-metal/tickets/{id}` | `-` | `Modules\ScrapMetalTrading\Http\Controllers\ScrapMetalTradingController@showTicket` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/scrap-metal/tickets/{id}/acceptance-report` | `-` | `Modules\ScrapMetalTrading\Http\Controllers\ScrapMetalTradingController@acceptanceReportPdf` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/scrap-metal/tickets/{id}/finalize` | `-` | `Modules\ScrapMetalTrading\Http\Controllers\ScrapMetalTradingController@finalizeTicket` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/scrap-metal/tickets/{id}/photos` | `-` | `Modules\ScrapMetalTrading\Http\Controllers\ScrapMetalTradingController@uploadPhotos` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/scrap-metal/tickets/{id}/reverse-charge-invoice` | `-` | `Modules\ScrapMetalTrading\Http\Controllers\ScrapMetalTradingController@generateReverseChargeInvoice` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/scrap-metal/tickets/{id}/scale-reading` | `-` | `Modules\ScrapMetalTrading\Http\Controllers\ScrapMetalTradingController@ingestScaleReading` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/scrap-metal/tickets/{id}/tare` | `-` | `Modules\ScrapMetalTrading\Http\Controllers\ScrapMetalTradingController@recordSecondWeigh` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/scrap-metal/vehicle-tares` | `-` | `Modules\ScrapMetalTrading\Http\Controllers\ScrapMetalTradingController@indexVehicleTares` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/scrap-metal/vehicle-tares` | `-` | `Modules\ScrapMetalTrading\Http\Controllers\ScrapMetalTradingController@storeVehicleTare` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/scrap-metal/vehicle-tares/lookup/{plate}` | `-` | `Modules\ScrapMetalTrading\Http\Controllers\ScrapMetalTradingController@lookupVehicleTare` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/scrap-metal/dashboard`

- **Route Name**: `-`
- **Action**: `Modules\ScrapMetalTrading\Http\Controllers\ScrapMetalTradingController@dashboard`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => ['active_trucks' => $activeTrucks, 'lme_quotes' => $latestQuotes, 'today_tonnage' => round($todayTonnage, 3), 'pending_receipts_count' => $pendingReceipts]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/scrap-metal/fixing-contracts`

- **Route Name**: `-`
- **Action**: `Modules\ScrapMetalTrading\Http\Controllers\ScrapMetalTradingController@indexFixingContracts`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $contracts])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/scrap-metal/fixing-contracts`

- **Route Name**: `-`
- **Action**: `Modules\ScrapMetalTrading\Http\Controllers\ScrapMetalTradingController@storeFixingContract`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `contract_number`: `'required|string|max:64'`
  - `supplier_id`: `'nullable|uuid'`
  - `supplier_name`: `'required|string|max:255'`
  - `metal_code`: `'required|string|max:16'`
  - `locked_tonnage`: `'required|numeric|gt:0'`
  - `fixed_price_per_ton`: `'required|numeric|gt:0'`
  - `currency`: `'required|string|size:3'`
  - `valid_from`: `'required|date'`
  - `valid_until`: `'required|date|after_or_equal:valid_from'`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $contract], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/scrap-metal/lme-quotes`

- **Route Name**: `-`
- **Action**: `Modules\ScrapMetalTrading\Http\Controllers\ScrapMetalTradingController@indexLmeQuotes`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $quotes])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/scrap-metal/lme-quotes`

- **Route Name**: `-`
- **Action**: `Modules\ScrapMetalTrading\Http\Controllers\ScrapMetalTradingController@upsertLmeQuote`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `quote_date`: `'required|date'`
  - `metal_code`: `'required|string|max:16'`
  - `metal_name`: `'required|string|max:64'`
  - `price_usd_per_ton`: `'required|numeric|min:0'`
  - `eur_usd_rate`: `'required|numeric|gt:0'`
  - `eur_chf_rate`: `'required|numeric|gt:0'`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $quote], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/scrap-metal/lme-quotes/sync`

- **Route Name**: `-`
- **Action**: `Modules\ScrapMetalTrading\Http\Controllers\ScrapMetalTradingController@syncLmeQuotes`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['message' => 'LME quotes synchronized.'])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/scrap-metal/purchase-receipts`

- **Route Name**: `-`
- **Action**: `Modules\ScrapMetalTrading\Http\Controllers\ScrapMetalTradingController@indexPurchaseReceipts`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $receipts])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'ticket'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/scrap-metal/purchase-receipts`

- **Route Name**: `-`
- **Action**: `Modules\ScrapMetalTrading\Http\Controllers\ScrapMetalTradingController@storePurchaseReceipt`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `weighbridge_ticket_id`: `'required|uuid'`
  - `seller_full_name`: `'required|string|max:255'`
  - `seller_tax_code`: `'nullable|string|max:32'`
  - `id_document_type`: `'required|in:ID_CARD,PASSPORT,DRIVING_LICENSE'`
  - `id_document_number`: `'required|string|max:64'`
  - `id_issuing_authority`: `'nullable|string|max:128'`
  - `waste_origin_declaration`: `'required|string|max:512'`
  - `payment_method`: `'required|in:CASH,BANK_TRANSFER,CHEQUE'`
  - `currency`: `'required|string|size:3'`
  - `total_amount`: `'required|numeric|min:0'`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `response()->json(['message' => $e->getMessage()], 422)`
- **Inline Response**: `response()->json(['data' => $receipt], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->amlGuard->assertCompliant()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (DomainException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/scrap-metal/purchase-receipts/{id}/verify-id`

- **Route Name**: `-`
- **Action**: `Modules\ScrapMetalTrading\Http\Controllers\ScrapMetalTradingController@verifyPurchaseReceiptId`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $receipt])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->hasFile('id_document_photo'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/scrap-metal/tickets`

- **Route Name**: `-`
- **Action**: `Modules\ScrapMetalTrading\Http\Controllers\ScrapMetalTradingController@indexTickets`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json($tickets)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['items', 'photos', 'purchaseReceipt']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/scrap-metal/tickets`

- **Route Name**: `-`
- **Action**: `Modules\ScrapMetalTrading\Http\Controllers\ScrapMetalTradingController@storeTicket`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `direction`: `'required|in:INBOUND,OUTBOUND'`
  - `license_plate`: `'required|string|max:32'`
  - `driver_name`: `'nullable|string|max:255'`
  - `supplier_id`: `'nullable|uuid'`
  - `supplier_name`: `'nullable|string|max:255'`
  - `is_private_seller`: `'boolean'`
  - `gross_kg`: `'required|numeric|min:0'`
  - `tare_kg`: `'nullable|numeric|min:0'`
  - `weigh_mode`: `'nullable|in:TWO_PASS,SINGLE_PASS_TARE'`
  - `scale_id`: `'nullable|string|max:64'`
  - `currency`: `'nullable|string|size:3'`
  - `notes`: `'nullable|string'`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $ticket->load(['items', 'photos'])], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['items', 'photos']`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($weighMode === 'SINGLE_PASS_TARE' && $tareKg <= 0)`
  - Branch: `if ($registry !== null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/scrap-metal/tickets/{id}`

- **Route Name**: `-`
- **Action**: `Modules\ScrapMetalTrading\Http\Controllers\ScrapMetalTradingController@showTicket`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $ticket])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['items', 'photos', 'purchaseReceipt']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/scrap-metal/tickets/{id}/acceptance-report`

- **Route Name**: `-`
- **Action**: `Modules\ScrapMetalTrading\Http\Controllers\ScrapMetalTradingController@acceptanceReportPdf`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['items', 'photos']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/scrap-metal/tickets/{id}/finalize`

- **Route Name**: `-`
- **Action**: `Modules\ScrapMetalTrading\Http\Controllers\ScrapMetalTradingController@finalizeTicket`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `items`: `'required|array|min:1'`
  - `items.*.metal_code`: `'required|string|max:16'`
  - `items.*.grade_code`: `'required|string|max:32'`
  - `items.*.cer_code`: `'nullable|string|max:16'`
  - `items.*.gross_item_kg`: `'required|numeric|min:0.001'`
  - `items.*.impurity_deduction_pct`: `'numeric|min:0|max:100'`
  - `items.*.yield_pct`: `'numeric|min:0|max:100'`
  - `items.*.pricing_source`: `'required|in:LME_SPOT,FIXING_CONTRACT,MANUAL'`
  - `items.*.fixing_contract_id`: `'nullable|uuid'`
  - `items.*.unit_price_per_kg`: `'nullable|numeric|min:0'`
  - `items.*.inspection_grade`: `'nullable|string|max:32'`
  - `items.*.inspection_notes`: `'nullable|string'`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $ticket->fresh(['items', 'photos'])])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->pricingCalculator->calculateItem()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($itemData['pricing_source'] === 'LME_SPOT')`
  - Branch: `elseif ($itemData['pricing_source'] === 'FIXING_CONTRACT' && !empty($itemData['fixing_contract_id']))`
  - Branch: `if ($quote !== null)`
  - Branch: `if ($fixingContract !== null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/scrap-metal/tickets/{id}/photos`

- **Route Name**: `-`
- **Action**: `Modules\ScrapMetalTrading\Http\Controllers\ScrapMetalTradingController@uploadPhotos`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `camera_id`: `'nullable|string|max:64'`
  - `photo_type`: `'nullable|in:ENTRY,LOAD_INSPECTION,EXIT,PLATE'`
  - `file_path`: `'nullable|string|max:512'`
  - `photos`: `'nullable|array'`
  - `photos.*`: `'file|image|max:10240'`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $created], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->hasFile('photos'))`
  - Branch: `elseif (!empty($validated['file_path']))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/scrap-metal/tickets/{id}/reverse-charge-invoice`

- **Route Name**: `-`
- **Action**: `Modules\ScrapMetalTrading\Http\Controllers\ScrapMetalTradingController@generateReverseChargeInvoice`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 201, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => ['invoice_id' => $invoiceId, 'reverse_charge_payload' => $payload]], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'items'`
- **Service / Action Calls**: `$this->invoiceMapper->mapToInvoicePayload()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/scrap-metal/tickets/{id}/scale-reading`

- **Route Name**: `-`
- **Action**: `Modules\ScrapMetalTrading\Http\Controllers\ScrapMetalTradingController@ingestScaleReading`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `scale_id`: `'required|string|max:64'`
  - `weight_kg`: `'required|numeric|min:0'`
  - `pass`: `'required|in:GROSS,TARE'`
  - `stable`: `'boolean'`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $ticket])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($validated['pass'] === 'GROSS')`
  - Branch: `else (ramo negativo di `$validated['pass'] === 'GROSS'`)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/scrap-metal/tickets/{id}/tare`

- **Route Name**: `-`
- **Action**: `Modules\ScrapMetalTrading\Http\Controllers\ScrapMetalTradingController@recordSecondWeigh`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `tare_kg`: `'required|numeric|min:0'`
  - `save_to_registry`: `'boolean'`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $ticket->fresh(['items', 'photos'])])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!empty($validated['save_to_registry']))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/scrap-metal/vehicle-tares`

- **Route Name**: `-`
- **Action**: `Modules\ScrapMetalTrading\Http\Controllers\ScrapMetalTradingController@indexVehicleTares`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $tares])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/scrap-metal/vehicle-tares`

- **Route Name**: `-`
- **Action**: `Modules\ScrapMetalTrading\Http\Controllers\ScrapMetalTradingController@storeVehicleTare`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `license_plate`: `'required|string|max:32'`
  - `country_code`: `'nullable|string|max:8'`
  - `vehicle_description`: `'nullable|string|max:255'`
  - `tare_kg`: `'required|numeric|min:0'`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $tare], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/scrap-metal/vehicle-tares/lookup/{plate}`

- **Route Name**: `-`
- **Action**: `Modules\ScrapMetalTrading\Http\Controllers\ScrapMetalTradingController@lookupVehicleTare`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `plate`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $tare])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

