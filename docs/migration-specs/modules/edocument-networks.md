# Modulo: EDOCUMENT NETWORKS

Totale endpoint: **6**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/edocument-networks` | `edocument-networks.index` | `Modules\EDocumentNetworks\Http\Controllers\EDocumentNetworkController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:edocument_networks` |
| `GET|HEAD` | `/api/v1/edocument-networks/peppol/invoices/{id}/ubl` | `edocument-networks.peppol.ubl` | `Modules\EDocumentNetworks\Http\Controllers\PeppolInvoiceController@ubl` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:edocument_networks` |
| `GET|HEAD` | `/api/v1/edocument-networks/transmissions` | `edocument-networks.transmissions` | `Modules\EDocumentNetworks\Http\Controllers\EDocumentNetworkController@transmissions` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:edocument_networks` |
| `GET|HEAD` | `/api/v1/edocument-networks/transmissions/{id}` | `edocument-networks.transmissions.show` | `Modules\EDocumentNetworks\Http\Controllers\EDocumentNetworkController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:edocument_networks` |
| `POST` | `/api/v1/edocument-networks/transmissions/{id}/retry` | `edocument-networks.transmissions.retry` | `Modules\EDocumentNetworks\Http\Controllers\EDocumentNetworkController@retry` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:edocument_networks` |
| `POST` | `/api/v1/edocument-networks/{network}/transmissions` | `edocument-networks.send` | `Modules\EDocumentNetworks\Http\Controllers\EDocumentNetworkController@send` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:edocument_networks` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/edocument-networks`

- **Route Name**: `edocument-networks.index`
- **Action**: `Modules\EDocumentNetworks\Http\Controllers\EDocumentNetworkController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:edocument_networks`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(array_map(function (Network $network): array { $gateway = $this->gateways->for($network)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->gateways->for()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/edocument-networks/peppol/invoices/{id}/ubl`

- **Route Name**: `edocument-networks.peppol.ubl`
- **Action**: `Modules\EDocumentNetworks\Http\Controllers\PeppolInvoiceController@ubl`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:edocument_networks`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['items', 'contact', 'tenant']`
- **Service / Action Calls**: `$this->builder->build()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (InvalidArgumentException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/edocument-networks/transmissions`

- **Route Name**: `edocument-networks.transmissions`
- **Action**: `Modules\EDocumentNetworks\Http\Controllers\EDocumentNetworkController@transmissions`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:edocument_networks`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `network`: `['nullable', Rule::enum(Network::class)]`
  - `status`: `['nullable', 'string', 'max:40']`
  - `document_reference`: `['nullable', 'string', 'max:190']`
  - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\EDocumentNetworks\Http\Resources\TransmissionResource`
  - `id`: `(string) $this->id`
  - `network`: `$this->network`
  - `document_reference`: `$this->document_reference`
  - `recipient_identifier`: `$this->recipient_identifier`
  - `payload_sha256`: `$this->payload_sha256`
  - `status`: `$this->status`
  - `external_id`: `$this->external_id`
  - `driver`: `$this->driver`
  - `error_message`: `$this->error_message`
  - `attempts`: `(int) $this->attempts`
  - `last_attempt_at`: `$this->last_attempt_at?->toIso8601String()`
  - `can_retry`: `$this->canRetry()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/edocument-networks/transmissions/{id}`

- **Route Name**: `edocument-networks.transmissions.show`
- **Action**: `Modules\EDocumentNetworks\Http\Controllers\EDocumentNetworkController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:edocument_networks`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\EDocumentNetworks\Http\Resources\TransmissionResource`
  - `id`: `(string) $this->id`
  - `network`: `$this->network`
  - `document_reference`: `$this->document_reference`
  - `recipient_identifier`: `$this->recipient_identifier`
  - `payload_sha256`: `$this->payload_sha256`
  - `status`: `$this->status`
  - `external_id`: `$this->external_id`
  - `driver`: `$this->driver`
  - `error_message`: `$this->error_message`
  - `attempts`: `(int) $this->attempts`
  - `last_attempt_at`: `$this->last_attempt_at?->toIso8601String()`
  - `can_retry`: `$this->canRetry()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/edocument-networks/transmissions/{id}/retry`

- **Route Name**: `edocument-networks.transmissions.retry`
- **Action**: `Modules\EDocumentNetworks\Http\Controllers\EDocumentNetworkController@retry`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:edocument_networks`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->gateways->for()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!$transmission->canRetry())`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/edocument-networks/{network}/transmissions`

- **Route Name**: `edocument-networks.send`
- **Action**: `Modules\EDocumentNetworks\Http\Controllers\EDocumentNetworkController@send`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:edocument_networks`

#### Parametri di Route e Query String
- **Route Params**: `network`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\EDocumentNetworks\Http\Requests\SendEDocumentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `document_reference`: `['required', 'string', 'max:190']`
    - `recipient_identifier`: `['required', 'string', 'max:190']`
    - `payload_base64`: `['required', 'string', 'max:20000000']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->gateways->for()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($payload === false)`
  - Branch: `if (EDocumentTransmission::query()->where('network', $network)->where('document_reference', $reference)->where('payload_sha256', $digest)->where('status', '!=', EDocumentTransmission::Failed)->exists())`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

