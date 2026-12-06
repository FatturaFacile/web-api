# Modulo: SWISS FISCAL

Totale endpoint: **4**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `POST` | `/api/v1/swiss-fiscal/camt054` | `swiss-fiscal.camt054` | `Modules\SwissFiscal\Presentation\Http\Controllers\SwissFiscalController@camt054` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_fiscal` |
| `POST` | `/api/v1/swiss-fiscal/fiscal-documents` | `swiss-fiscal.fiscal-documents` | `Modules\SwissFiscal\Presentation\Http\Controllers\SwissFiscalController@fiscalDocument` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_fiscal` |
| `POST` | `/api/v1/swiss-fiscal/qr-bills` | `swiss-fiscal.qr-bills` | `Modules\SwissFiscal\Presentation\Http\Controllers\SwissFiscalController@qrBill` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_fiscal` |
| `GET|HEAD` | `/api/v1/swiss-fiscal/vat-rates` | `swiss-fiscal.vat-rates` | `Modules\SwissFiscal\Presentation\Http\Controllers\SwissFiscalController@vatRates` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_fiscal` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `POST /api/v1/swiss-fiscal/camt054`

- **Route Name**: `swiss-fiscal.camt054`
- **Action**: `Modules\SwissFiscal\Presentation\Http\Controllers\SwissFiscalController@camt054`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_fiscal`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `xml`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SwissFiscal\Presentation\Http\Requests\ParseCamt054Request`
  - `authorize()`: `return true;`
  - **Regole**:
    - `xml`: `['required', 'string', 'max:5000000']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($parser->parse((string) $request->input('xml'))))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/swiss-fiscal/fiscal-documents`

- **Route Name**: `swiss-fiscal.fiscal-documents`
- **Action**: `Modules\SwissFiscal\Presentation\Http\Controllers\SwissFiscalController@fiscalDocument`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_fiscal`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `country`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SwissFiscal\Presentation\Http\Requests\GenerateFiscalDocumentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `country`: `['required', Rule::in(['IT'])]`
    - `invoice_id`: `['required', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/swiss-fiscal/qr-bills`

- **Route Name**: `swiss-fiscal.qr-bills`
- **Action**: `Modules\SwissFiscal\Presentation\Http\Controllers\SwissFiscalController@qrBill`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_fiscal`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `format`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SwissFiscal\Presentation\Http\Requests\GenerateQrBillRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `iban`: `['required', 'string', 'max:34']`
    - `currency`: `['required', Rule::in(['CHF', 'EUR'])]`
    - `amount`: `['nullable', 'regex:/^\d{1,9}(\.\d{1,2})?$/']`
    - `reference_type`: `['required', Rule::enum(QrReferenceType::class)]`
    - `reference`: `['nullable', 'string', 'max:40']`
    - `message`: `['nullable', 'string', 'max:140']`
    - `bill_information`: `['nullable', 'string', 'max:140']`
    - `language`: `['nullable', Rule::in(['it', 'de', 'fr', 'en'])]`
    - `format`: `['nullable', Rule::in(['pdf', 'json'])]`
    - `creditor`: `['required', 'array']`
    - `creditor.name`: `['required', 'string', 'max:70']`
    - `creditor.street`: `['nullable', 'string', 'max:70']`
    - `creditor.building_number`: `['nullable', 'string', 'max:16']`
    - `creditor.postal_code`: `['required', 'string', 'max:16']`
    - `creditor.town`: `['required', 'string', 'max:35']`
    - `creditor.country`: `['required', 'string', 'size:2']`
    - `debtor`: `['nullable', 'array']`
    - `debtor.name`: `['required_with:debtor', 'string', 'max:70']`
    - `debtor.street`: `['nullable', 'string', 'max:70']`
    - `debtor.building_number`: `['nullable', 'string', 'max:16']`
    - `debtor.postal_code`: `['required_with:debtor', 'string', 'max:16']`
    - `debtor.town`: `['required_with:debtor', 'string', 'max:35']`
    - `debtor.country`: `['required_with:debtor', 'string', 'size:2']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($document->metadata)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->input('format') === 'json')`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/swiss-fiscal/vat-rates`

- **Route Name**: `swiss-fiscal.vat-rates`
- **Action**: `Modules\SwissFiscal\Presentation\Http\Controllers\SwissFiscalController@vatRates`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_fiscal`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(array_map(static fn(SwissVatRate $rate): array => ['code' => $rate->value, 'percent' => $rate->percent()], SwissVatRate::cases()))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

