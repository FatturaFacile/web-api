# Modulo: ARUBA EINVOICING

Totale endpoint: **44**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/aruba/downloads` | `aruba.downloads.index` | `Modules\ArubaEInvoicing\Http\Controllers\ArubaDocumentController@downloads` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/aruba/downloads` | `aruba.downloads.store` | `Modules\ArubaEInvoicing\Http\Controllers\ArubaDocumentController@requestDownload` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/aruba/downloads/{id}` | `aruba.downloads.show` | `Modules\ArubaEInvoicing\Http\Controllers\ArubaDocumentController@showDownload` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/aruba/downloads/{id}/file` | `aruba.downloads.file` | `Modules\ArubaEInvoicing\Http\Controllers\ArubaDocumentController@downloadFile` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/aruba/esiti` | `aruba.esiti.index` | `Modules\ArubaEInvoicing\Http\Controllers\ArubaEsitoCommittenteController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/aruba/esiti/{id}` | `aruba.esiti.show` | `Modules\ArubaEInvoicing\Http\Controllers\ArubaEsitoCommittenteController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/aruba/esiti/{id}/refresh` | `aruba.esiti.refresh` | `Modules\ArubaEInvoicing\Http\Controllers\ArubaEsitoCommittenteController@refresh` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/aruba/financial-communications` | `aruba.financial-communications.index` | `Modules\ArubaEInvoicing\Http\Controllers\ArubaFinancialCommunicationController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/aruba/financial-communications` | `aruba.financial-communications.store` | `Modules\ArubaEInvoicing\Http\Controllers\ArubaFinancialCommunicationController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/aruba/financial-communications/{id}` | `aruba.financial-communications.show` | `Modules\ArubaEInvoicing\Http\Controllers\ArubaFinancialCommunicationController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/aruba/financial-communications/{id}/pdd` | `aruba.financial-communications.pdd` | `Modules\ArubaEInvoicing\Http\Controllers\ArubaFinancialCommunicationController@pdd` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/aruba/financial-communications/{id}/refresh` | `aruba.financial-communications.refresh` | `Modules\ArubaEInvoicing\Http\Controllers\ArubaFinancialCommunicationController@refresh` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/aruba/invoices-in/{id}/esito` | `aruba.invoices-in.esito` | `Modules\ArubaEInvoicing\Http\Controllers\ArubaEsitoCommittenteController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/aruba/invoices-in/{id}/import` | `aruba.invoices-in.import` | `Modules\ArubaEInvoicing\Http\Controllers\ArubaTransmissionController@import` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/aruba/invoices-{direction}` | `aruba.invoices.index` | `Modules\ArubaEInvoicing\Http\Controllers\ArubaTransmissionController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/aruba/invoices-{direction}/remote` | `aruba.invoices.remote` | `Modules\ArubaEInvoicing\Http\Controllers\ArubaTransmissionController@remote` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/aruba/invoices-{direction}/{id}` | `aruba.invoices.show` | `Modules\ArubaEInvoicing\Http\Controllers\ArubaTransmissionController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/aruba/invoices-{direction}/{id}/notifications` | `aruba.invoices.notifications` | `Modules\ArubaEInvoicing\Http\Controllers\ArubaTransmissionController@notifications` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/aruba/invoices-{direction}/{id}/notifications/sync` | `aruba.invoices.notifications.sync` | `Modules\ArubaEInvoicing\Http\Controllers\ArubaTransmissionController@syncNotifications` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/aruba/invoices-{direction}/{id}/pdd` | `aruba.invoices.pdd` | `Modules\ArubaEInvoicing\Http\Controllers\ArubaDocumentController@pdd` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/aruba/invoices-{direction}/{id}/preview` | `aruba.invoices.preview` | `Modules\ArubaEInvoicing\Http\Controllers\ArubaDocumentController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/aruba/invoices-{direction}/{id}/refresh` | `aruba.invoices.refresh` | `Modules\ArubaEInvoicing\Http\Controllers\ArubaTransmissionController@refresh` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/aruba/invoices-{direction}/{id}/xml` | `aruba.invoices.xml` | `Modules\ArubaEInvoicing\Http\Controllers\ArubaDocumentController@xml` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/aruba/invoices-{direction}/{id}/zip` | `aruba.invoices.zip` | `Modules\ArubaEInvoicing\Http\Controllers\ArubaDocumentController@zip` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/aruba/invoices/{invoice}/send` | `aruba.invoices.send` | `Modules\ArubaEInvoicing\Http\Controllers\ArubaUploadController@sendInvoice` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/aruba/notifications` | `aruba.notifications.index` | `Modules\ArubaEInvoicing\Http\Controllers\ArubaNotificationController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/aruba/notifications/{id}` | `aruba.notifications.show` | `Modules\ArubaEInvoicing\Http\Controllers\ArubaNotificationController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/aruba/notifications/{id}/remote` | `aruba.notifications.remote` | `Modules\ArubaEInvoicing\Http\Controllers\ArubaNotificationController@remote` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/aruba/simulator/notification` | `aruba.simulator.notification` | `Modules\ArubaEInvoicing\Http\Controllers\ArubaSimulatorController@notification` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/aruba/simulator/received-invoice` | `aruba.simulator.received-invoice` | `Modules\ArubaEInvoicing\Http\Controllers\ArubaSimulatorController@receivedInvoice` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/aruba/simulator/types` | `aruba.simulator.types` | `Modules\ArubaEInvoicing\Http\Controllers\ArubaSimulatorController@types` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/aruba/summary` | `aruba.summary` | `Modules\ArubaEInvoicing\Http\Controllers\ArubaTransmissionController@summary` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/aruba/sync` | `aruba.sync` | `Modules\ArubaEInvoicing\Http\Controllers\ArubaTransmissionController@sync` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/aruba/uploads/{kind}` | `aruba.uploads.store` | `Modules\ArubaEInvoicing\Http\Controllers\ArubaUploadController@upload` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/aruba/uploads/{kind}/preflight` | `aruba.uploads.preflight` | `Modules\ArubaEInvoicing\Http\Controllers\ArubaUploadController@preflight` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/settings/aruba` | `aruba.configuration.show` | `Modules\ArubaEInvoicing\Http\Controllers\ArubaConfigurationController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `PUT` | `/api/v1/settings/aruba` | `aruba.configuration.update` | `Modules\ArubaEInvoicing\Http\Controllers\ArubaConfigurationController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `GET|HEAD` | `/api/v1/settings/aruba/multicedenti` | `aruba.multicedenti.index` | `Modules\ArubaEInvoicing\Http\Controllers\ArubaMulticedentiController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `POST` | `/api/v1/settings/aruba/multicedenti/report` | `aruba.multicedenti.report` | `Modules\ArubaEInvoicing\Http\Controllers\ArubaMulticedentiController@report` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `POST` | `/api/v1/settings/aruba/multicedenti/sync` | `aruba.multicedenti.sync` | `Modules\ArubaEInvoicing\Http\Controllers\ArubaMulticedentiController@sync` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `GET|HEAD` | `/api/v1/settings/aruba/multicedenti/{id}` | `aruba.multicedenti.show` | `Modules\ArubaEInvoicing\Http\Controllers\ArubaMulticedentiController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `POST` | `/api/v1/settings/aruba/test-connection` | `aruba.configuration.test` | `Modules\ArubaEInvoicing\Http\Controllers\ArubaConfigurationController@testConnection` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `POST` | `/api/v1/settings/aruba/webhook-secret/rotate` | `aruba.configuration.rotate-secret` | `Modules\ArubaEInvoicing\Http\Controllers\ArubaConfigurationController@rotateWebhookSecret` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `POST` | `/api/webhooks/aruba/{endpoint}` | `aruba.webhook` | `Modules\ArubaEInvoicing\Http\Controllers\ArubaWebhookController` | `api, Illuminate\Routing\Middleware\ThrottleRequests:240,1` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/aruba/downloads`

- **Route Name**: `aruba.downloads.index`
- **Action**: `Modules\ArubaEInvoicing\Http\Controllers\ArubaDocumentController@downloads`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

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

### `POST /api/v1/aruba/downloads`

- **Route Name**: `aruba.downloads.store`
- **Action**: `Modules\ArubaEInvoicing\Http\Controllers\ArubaDocumentController@requestDownload`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ArubaEInvoicing\Http\Requests\RequestDownloadRequest`
  - `authorize()`: `return $this->user() !== null;`
  - **Regole**:
    - `direction`: `['required', Rule::in(['out', 'in'])]`
    - `ids`: `['required', 'array', 'min:1', 'max:100']`
    - `ids.*`: `['uuid']`
    - `types`: `['required', 'array', 'min:1']`
    - `types.*`: `[Rule::in(ArubaDocumentService::DownloadTypes)]`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\ArubaEInvoicing\Http\Resources\ArubaDownloadResource`
  - `id`: `$this->id`
  - `direction`: `$this->direction`
  - `invoice_ids`: `$this->invoice_ids`
  - `types`: `$this->types`
  - `job_id`: `$this->job_id`
  - `status`: `$this->status`
  - `ready`: `$this->status === 'ready'`
  - `error`: `$this->error`
  - `requested_at`: `$this->requested_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->documents->requestDownload()`
- **Eventi / Job**: `PollArubaDownloadJob`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/aruba/downloads/{id}`

- **Route Name**: `aruba.downloads.show`
- **Action**: `Modules\ArubaEInvoicing\Http\Controllers\ArubaDocumentController@showDownload`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ArubaEInvoicing\Http\Resources\ArubaDownloadResource`
  - `id`: `$this->id`
  - `direction`: `$this->direction`
  - `invoice_ids`: `$this->invoice_ids`
  - `types`: `$this->types`
  - `job_id`: `$this->job_id`
  - `status`: `$this->status`
  - `ready`: `$this->status === 'ready'`
  - `error`: `$this->error`
  - `requested_at`: `$this->requested_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->documents->pollDownload()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/aruba/downloads/{id}/file`

- **Route Name**: `aruba.downloads.file`
- **Action**: `Modules\ArubaEInvoicing\Http\Controllers\ArubaDocumentController@downloadFile`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->documents->archive()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($file === null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/aruba/esiti`

- **Route Name**: `aruba.esiti.index`
- **Action**: `Modules\ArubaEInvoicing\Http\Controllers\ArubaEsitoCommittenteController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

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

### `GET|HEAD /api/v1/aruba/esiti/{id}`

- **Route Name**: `aruba.esiti.show`
- **Action**: `Modules\ArubaEInvoicing\Http\Controllers\ArubaEsitoCommittenteController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ArubaEInvoicing\Http\Resources\ArubaEsitoResource`
  - `id`: `$this->id`
  - `transmission_id`: `$this->aruba_transmission_id`
  - `filename`: `$this->filename`
  - `sdi_id`: `$this->sdi_id`
  - `esito`: `$this->esito`
  - `description`: `$this->descrizione`
  - `esito_filename`: `$this->esito_filename`
  - `status`: `$this->status`
  - `error_code`: `$this->error_code`
  - `error_description`: `$this->error_description`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `last_checked_at`: `$this->last_checked_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/aruba/esiti/{id}/refresh`

- **Route Name**: `aruba.esiti.refresh`
- **Action**: `Modules\ArubaEInvoicing\Http\Controllers\ArubaEsitoCommittenteController@refresh`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ArubaEInvoicing\Http\Resources\ArubaEsitoResource`
  - `id`: `$this->id`
  - `transmission_id`: `$this->aruba_transmission_id`
  - `filename`: `$this->filename`
  - `sdi_id`: `$this->sdi_id`
  - `esito`: `$this->esito`
  - `description`: `$this->descrizione`
  - `esito_filename`: `$this->esito_filename`
  - `status`: `$this->status`
  - `error_code`: `$this->error_code`
  - `error_description`: `$this->error_description`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `last_checked_at`: `$this->last_checked_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->esiti->refresh()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/aruba/financial-communications`

- **Route Name**: `aruba.financial-communications.index`
- **Action**: `Modules\ArubaEInvoicing\Http\Controllers\ArubaFinancialCommunicationController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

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

### `POST /api/v1/aruba/financial-communications`

- **Route Name**: `aruba.financial-communications.store`
- **Action**: `Modules\ArubaEInvoicing\Http\Controllers\ArubaFinancialCommunicationController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ArubaEInvoicing\Http\Requests\SubmitFinancialCommunicationRequest`
  - `authorize()`: `return $this->user() !== null;`
  - **Regole**:
    - `comunication_type`: `['required', Rule::in(ArubaFinancialCommunicationService::Types)]`
    - `file`: `['required', 'file', 'max:' . (int) (config('aruba_einvoicing.max_file_bytes') / 1024)]`
    - `aruba_user_id`: `['nullable', 'string', 'max:190']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\ArubaEInvoicing\Http\Resources\ArubaFinancialCommunicationResource`
  - `id`: `$this->id`
  - `comunication_type`: `$this->comunication_type`
  - `request_id`: `$this->request_id`
  - `file_name`: `$this->file_name`
  - `file_id`: `$this->file_id`
  - `status`: `$this->status`
  - `result`: `$this->result`
  - `notify_result`: `$this->notify_result`
  - `elaborated_result`: `$this->elaborated_result`
  - `receipt_at`: `$this->receipt_at?->toIso8601String()`
  - `pdd_available`: `$this->pdd_available`
  - `has_pdd`: `$this->pdd_path !== null`
  - `error`: `$this->error`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `last_checked_at`: `$this->last_checked_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->communications->submit()`
- **Eventi / Job**: `PollArubaComfinJob`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/aruba/financial-communications/{id}`

- **Route Name**: `aruba.financial-communications.show`
- **Action**: `Modules\ArubaEInvoicing\Http\Controllers\ArubaFinancialCommunicationController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ArubaEInvoicing\Http\Resources\ArubaFinancialCommunicationResource`
  - `id`: `$this->id`
  - `comunication_type`: `$this->comunication_type`
  - `request_id`: `$this->request_id`
  - `file_name`: `$this->file_name`
  - `file_id`: `$this->file_id`
  - `status`: `$this->status`
  - `result`: `$this->result`
  - `notify_result`: `$this->notify_result`
  - `elaborated_result`: `$this->elaborated_result`
  - `receipt_at`: `$this->receipt_at?->toIso8601String()`
  - `pdd_available`: `$this->pdd_available`
  - `has_pdd`: `$this->pdd_path !== null`
  - `error`: `$this->error`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `last_checked_at`: `$this->last_checked_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/aruba/financial-communications/{id}/pdd`

- **Route Name**: `aruba.financial-communications.pdd`
- **Action**: `Modules\ArubaEInvoicing\Http\Controllers\ArubaFinancialCommunicationController@pdd`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->communications->pdd()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/aruba/financial-communications/{id}/refresh`

- **Route Name**: `aruba.financial-communications.refresh`
- **Action**: `Modules\ArubaEInvoicing\Http\Controllers\ArubaFinancialCommunicationController@refresh`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ArubaEInvoicing\Http\Resources\ArubaFinancialCommunicationResource`
  - `id`: `$this->id`
  - `comunication_type`: `$this->comunication_type`
  - `request_id`: `$this->request_id`
  - `file_name`: `$this->file_name`
  - `file_id`: `$this->file_id`
  - `status`: `$this->status`
  - `result`: `$this->result`
  - `notify_result`: `$this->notify_result`
  - `elaborated_result`: `$this->elaborated_result`
  - `receipt_at`: `$this->receipt_at?->toIso8601String()`
  - `pdd_available`: `$this->pdd_available`
  - `has_pdd`: `$this->pdd_path !== null`
  - `error`: `$this->error`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `last_checked_at`: `$this->last_checked_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->communications->refresh()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/aruba/invoices-in/{id}/esito`

- **Route Name**: `aruba.invoices-in.esito`
- **Action**: `Modules\ArubaEInvoicing\Http\Controllers\ArubaEsitoCommittenteController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ArubaEInvoicing\Http\Requests\SendEsitoCommittenteRequest`
  - `authorize()`: `return $this->user() !== null;`
  - **Regole**:
    - `esito`: `['required', Rule::in(['EC01', 'EC02'])]`
    - `description`: `['nullable', 'string', 'max:255', 'required_if:esito,EC02']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\ArubaEInvoicing\Http\Resources\ArubaEsitoResource`
  - `id`: `$this->id`
  - `transmission_id`: `$this->aruba_transmission_id`
  - `filename`: `$this->filename`
  - `sdi_id`: `$this->sdi_id`
  - `esito`: `$this->esito`
  - `description`: `$this->descrizione`
  - `esito_filename`: `$this->esito_filename`
  - `status`: `$this->status`
  - `error_code`: `$this->error_code`
  - `error_description`: `$this->error_description`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `last_checked_at`: `$this->last_checked_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->esiti->send()`
- **Eventi / Job**: `PollArubaEsitoJob`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/aruba/invoices-in/{id}/import`

- **Route Name**: `aruba.invoices-in.import`
- **Action**: `Modules\ArubaEInvoicing\Http\Controllers\ArubaTransmissionController@import`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ArubaEInvoicing\Http\Resources\ArubaTransmissionResource`
  - `id`: `$this->id`
  - `direction`: `$this->direction`
  - `aruba_id`: `$this->aruba_id`
  - `filename`: `$this->filename`
  - `sdi_id`: `$this->sdi_id`
  - `status`: `$this->status`
  - `status_code`: `$this->status_code`
  - `status_description`: `$this->status_description`
  - `is_final`: `$this->statusEnum()->isFinal()`
  - `doc_type`: `$this->doc_type`
  - `invoice_type`: `$this->invoice_type`
  - `sender`: `['description' => $this->sender_description, 'vat_code' => $this->sender_vat_code, 'fiscal_code' => $this->sender_fiscal_code]`
  - `receiver`: `['description' => $this->receiver_description, 'vat_code' => $this->receiver_vat_code, 'fiscal_code' => $this->receiver_fiscal_code]`
  - `invoice_number`: `$this->invoice_number`
  - `invoice_date`: `$this->invoice_date?->toDateString()`
  - `total_document`: `$this->total_document`
  - `signed`: `$this->signed`
  - `pdd_available`: `$this->pdd_available`
  - `has_xml`: `$this->xml_path !== null`
  - `has_zip`: `$this->zip_path !== null`
  - `has_pdd`: `$this->pdd_path !== null`
  - `source`: `$this->source`
  - `sync_error_code`: `$this->sync_error_code`
  - `sync_error_description`: `$this->sync_error_description`
  - `async_errors`: `$this->async_errors ?? []`
  - `import_error`: `$this->payload['import_error'] ?? null`
  - `invoice_id`: `$this->invoice_id`
  - `passive_invoice_id`: `$this->passive_invoice_id`
  - `imported_at`: `$this->imported_at?->toIso8601String()`
  - `aruba_created_at`: `$this->aruba_created_at?->toIso8601String()`
  - `aruba_updated_at`: `$this->aruba_updated_at?->toIso8601String()`
  - `last_synced_at`: `$this->last_synced_at?->toIso8601String()`
  - `notifications`: `ArubaNotificationResource::collection($this->whenLoaded('notifications'))`
  - `esiti`: `ArubaEsitoResource::collection($this->whenLoaded('esiti'))`
  - **Nested Resource `Modules\ArubaEInvoicing\Http\Resources\ArubaNotificationResource`**:
    - `id`: `$this->id`
    - `transmission_id`: `$this->aruba_transmission_id`
    - `direction`: `$this->direction`
    - `notify_type`: `$this->notify_type`
    - `filename`: `$this->filename`
    - `invoice_filename`: `$this->invoice_filename`
    - `sdi_id`: `$this->sdi_id`
    - `result`: `$this->result`
    - `outcome_code`: `$this->outcome_code`
    - `notified_at`: `$this->notified_at?->toIso8601String()`
    - `xml_content`: `$request->boolean('with_xml') ? $this->xml_content : null`
  - **Nested Resource `Modules\ArubaEInvoicing\Http\Resources\ArubaEsitoResource`**:
    - `id`: `$this->id`
    - `transmission_id`: `$this->aruba_transmission_id`
    - `filename`: `$this->filename`
    - `sdi_id`: `$this->sdi_id`
    - `esito`: `$this->esito`
    - `description`: `$this->descrizione`
    - `esito_filename`: `$this->esito_filename`
    - `status`: `$this->status`
    - `error_code`: `$this->error_code`
    - `error_description`: `$this->error_description`
    - `submitted_at`: `$this->submitted_at?->toIso8601String()`
    - `last_checked_at`: `$this->last_checked_at?->toIso8601String()`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->documents->xml()`, `$this->importer->import()`, `$this->tenantContext->getTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/aruba/invoices-{direction}`

- **Route Name**: `aruba.invoices.index`
- **Action**: `Modules\ArubaEInvoicing\Http\Controllers\ArubaTransmissionController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `direction`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ArubaEInvoicing\Http\Requests\ListTransmissionsRequest`
  - `authorize()`: `return $this->user() !== null;`
  - **Regole**:
    - `status`: `['sometimes', Rule::in(array_map(static fn(ArubaInvoiceStatus $s): string => $s->value, ArubaInvoiceStatus::cases()))]`
    - `search`: `['sometimes', 'string', 'max:100']`
    - `from`: `['sometimes', 'date']`
    - `to`: `['sometimes', 'date']`
    - `imported`: `['sometimes', 'boolean']`
    - `per_page`: `['sometimes', 'integer', 'between:1,100']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->queries->list()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/aruba/invoices-{direction}/remote`

- **Route Name**: `aruba.invoices.remote`
- **Action**: `Modules\ArubaEInvoicing\Http\Controllers\ArubaTransmissionController@remote`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `direction`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ArubaEInvoicing\Http\Requests\RemoteInvoiceSearchRequest`
  - `authorize()`: `return $this->user() !== null;`
  - **Regole**:
    - `creation_start_date`: `['required', 'date']`
    - `creation_end_date`: `['required', 'date', 'after_or_equal:creation_start_date']`
    - `page`: `['sometimes', 'integer', 'min:1']`
    - `size`: `['sometimes', 'integer', 'between:1,100']`
    - `sender_country`: `['sometimes', 'string', 'size:2']`
    - `sender_vatcode`: `['sometimes', 'string', 'max:30']`
    - `sender_fiscalcode`: `['sometimes', 'string', 'max:30']`
    - `receiver_country`: `['sometimes', 'string', 'size:2']`
    - `receiver_vatcode`: `['sometimes', 'string', 'max:30']`
    - `receiver_fiscalcode`: `['sometimes', 'string', 'max:30']`
    - `status`: `['sometimes', 'string', 'max:30']`
    - `document_type`: `['sometimes', 'string', 'max:10']`
    - `modified_start_date`: `['sometimes', 'date']`
    - `modified_end_date`: `['sometimes', 'date']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($answer, $this->message('listed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->client->findInvoices()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/aruba/invoices-{direction}/{id}`

- **Route Name**: `aruba.invoices.show`
- **Action**: `Modules\ArubaEInvoicing\Http\Controllers\ArubaTransmissionController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `direction`, `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ArubaEInvoicing\Http\Resources\ArubaTransmissionResource`
  - `id`: `$this->id`
  - `direction`: `$this->direction`
  - `aruba_id`: `$this->aruba_id`
  - `filename`: `$this->filename`
  - `sdi_id`: `$this->sdi_id`
  - `status`: `$this->status`
  - `status_code`: `$this->status_code`
  - `status_description`: `$this->status_description`
  - `is_final`: `$this->statusEnum()->isFinal()`
  - `doc_type`: `$this->doc_type`
  - `invoice_type`: `$this->invoice_type`
  - `sender`: `['description' => $this->sender_description, 'vat_code' => $this->sender_vat_code, 'fiscal_code' => $this->sender_fiscal_code]`
  - `receiver`: `['description' => $this->receiver_description, 'vat_code' => $this->receiver_vat_code, 'fiscal_code' => $this->receiver_fiscal_code]`
  - `invoice_number`: `$this->invoice_number`
  - `invoice_date`: `$this->invoice_date?->toDateString()`
  - `total_document`: `$this->total_document`
  - `signed`: `$this->signed`
  - `pdd_available`: `$this->pdd_available`
  - `has_xml`: `$this->xml_path !== null`
  - `has_zip`: `$this->zip_path !== null`
  - `has_pdd`: `$this->pdd_path !== null`
  - `source`: `$this->source`
  - `sync_error_code`: `$this->sync_error_code`
  - `sync_error_description`: `$this->sync_error_description`
  - `async_errors`: `$this->async_errors ?? []`
  - `import_error`: `$this->payload['import_error'] ?? null`
  - `invoice_id`: `$this->invoice_id`
  - `passive_invoice_id`: `$this->passive_invoice_id`
  - `imported_at`: `$this->imported_at?->toIso8601String()`
  - `aruba_created_at`: `$this->aruba_created_at?->toIso8601String()`
  - `aruba_updated_at`: `$this->aruba_updated_at?->toIso8601String()`
  - `last_synced_at`: `$this->last_synced_at?->toIso8601String()`
  - `notifications`: `ArubaNotificationResource::collection($this->whenLoaded('notifications'))`
  - `esiti`: `ArubaEsitoResource::collection($this->whenLoaded('esiti'))`
  - **Nested Resource `Modules\ArubaEInvoicing\Http\Resources\ArubaNotificationResource`**:
    - `id`: `$this->id`
    - `transmission_id`: `$this->aruba_transmission_id`
    - `direction`: `$this->direction`
    - `notify_type`: `$this->notify_type`
    - `filename`: `$this->filename`
    - `invoice_filename`: `$this->invoice_filename`
    - `sdi_id`: `$this->sdi_id`
    - `result`: `$this->result`
    - `outcome_code`: `$this->outcome_code`
    - `notified_at`: `$this->notified_at?->toIso8601String()`
    - `xml_content`: `$request->boolean('with_xml') ? $this->xml_content : null`
  - **Nested Resource `Modules\ArubaEInvoicing\Http\Resources\ArubaEsitoResource`**:
    - `id`: `$this->id`
    - `transmission_id`: `$this->aruba_transmission_id`
    - `filename`: `$this->filename`
    - `sdi_id`: `$this->sdi_id`
    - `esito`: `$this->esito`
    - `description`: `$this->descrizione`
    - `esito_filename`: `$this->esito_filename`
    - `status`: `$this->status`
    - `error_code`: `$this->error_code`
    - `error_description`: `$this->error_description`
    - `submitted_at`: `$this->submitted_at?->toIso8601String()`
    - `last_checked_at`: `$this->last_checked_at?->toIso8601String()`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['notifications' => fn($q) => $q->orderBy('notified_at'), 'esiti']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/aruba/invoices-{direction}/{id}/notifications`

- **Route Name**: `aruba.invoices.notifications`
- **Action**: `Modules\ArubaEInvoicing\Http\Controllers\ArubaTransmissionController@notifications`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `direction`, `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ArubaEInvoicing\Http\Resources\ArubaNotificationResource`
  - `id`: `$this->id`
  - `transmission_id`: `$this->aruba_transmission_id`
  - `direction`: `$this->direction`
  - `notify_type`: `$this->notify_type`
  - `filename`: `$this->filename`
  - `invoice_filename`: `$this->invoice_filename`
  - `sdi_id`: `$this->sdi_id`
  - `result`: `$this->result`
  - `outcome_code`: `$this->outcome_code`
  - `notified_at`: `$this->notified_at?->toIso8601String()`
  - `xml_content`: `$request->boolean('with_xml') ? $this->xml_content : null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/aruba/invoices-{direction}/{id}/notifications/sync`

- **Route Name**: `aruba.invoices.notifications.sync`
- **Action**: `Modules\ArubaEInvoicing\Http\Controllers\ArubaTransmissionController@syncNotifications`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `direction`, `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ArubaEInvoicing\Http\Resources\ArubaTransmissionResource`
  - `id`: `$this->id`
  - `direction`: `$this->direction`
  - `aruba_id`: `$this->aruba_id`
  - `filename`: `$this->filename`
  - `sdi_id`: `$this->sdi_id`
  - `status`: `$this->status`
  - `status_code`: `$this->status_code`
  - `status_description`: `$this->status_description`
  - `is_final`: `$this->statusEnum()->isFinal()`
  - `doc_type`: `$this->doc_type`
  - `invoice_type`: `$this->invoice_type`
  - `sender`: `['description' => $this->sender_description, 'vat_code' => $this->sender_vat_code, 'fiscal_code' => $this->sender_fiscal_code]`
  - `receiver`: `['description' => $this->receiver_description, 'vat_code' => $this->receiver_vat_code, 'fiscal_code' => $this->receiver_fiscal_code]`
  - `invoice_number`: `$this->invoice_number`
  - `invoice_date`: `$this->invoice_date?->toDateString()`
  - `total_document`: `$this->total_document`
  - `signed`: `$this->signed`
  - `pdd_available`: `$this->pdd_available`
  - `has_xml`: `$this->xml_path !== null`
  - `has_zip`: `$this->zip_path !== null`
  - `has_pdd`: `$this->pdd_path !== null`
  - `source`: `$this->source`
  - `sync_error_code`: `$this->sync_error_code`
  - `sync_error_description`: `$this->sync_error_description`
  - `async_errors`: `$this->async_errors ?? []`
  - `import_error`: `$this->payload['import_error'] ?? null`
  - `invoice_id`: `$this->invoice_id`
  - `passive_invoice_id`: `$this->passive_invoice_id`
  - `imported_at`: `$this->imported_at?->toIso8601String()`
  - `aruba_created_at`: `$this->aruba_created_at?->toIso8601String()`
  - `aruba_updated_at`: `$this->aruba_updated_at?->toIso8601String()`
  - `last_synced_at`: `$this->last_synced_at?->toIso8601String()`
  - `notifications`: `ArubaNotificationResource::collection($this->whenLoaded('notifications'))`
  - `esiti`: `ArubaEsitoResource::collection($this->whenLoaded('esiti'))`
  - **Nested Resource `Modules\ArubaEInvoicing\Http\Resources\ArubaNotificationResource`**:
    - `id`: `$this->id`
    - `transmission_id`: `$this->aruba_transmission_id`
    - `direction`: `$this->direction`
    - `notify_type`: `$this->notify_type`
    - `filename`: `$this->filename`
    - `invoice_filename`: `$this->invoice_filename`
    - `sdi_id`: `$this->sdi_id`
    - `result`: `$this->result`
    - `outcome_code`: `$this->outcome_code`
    - `notified_at`: `$this->notified_at?->toIso8601String()`
    - `xml_content`: `$request->boolean('with_xml') ? $this->xml_content : null`
  - **Nested Resource `Modules\ArubaEInvoicing\Http\Resources\ArubaEsitoResource`**:
    - `id`: `$this->id`
    - `transmission_id`: `$this->aruba_transmission_id`
    - `filename`: `$this->filename`
    - `sdi_id`: `$this->sdi_id`
    - `esito`: `$this->esito`
    - `description`: `$this->descrizione`
    - `esito_filename`: `$this->esito_filename`
    - `status`: `$this->status`
    - `error_code`: `$this->error_code`
    - `error_description`: `$this->error_description`
    - `submitted_at`: `$this->submitted_at?->toIso8601String()`
    - `last_checked_at`: `$this->last_checked_at?->toIso8601String()`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'notifications'`
- **Service / Action Calls**: `$this->sync->syncNotifications()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/aruba/invoices-{direction}/{id}/pdd`

- **Route Name**: `aruba.invoices.pdd`
- **Action**: `Modules\ArubaEInvoicing\Http\Controllers\ArubaDocumentController@pdd`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `direction`, `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->documents->pdd()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/aruba/invoices-{direction}/{id}/preview`

- **Route Name**: `aruba.invoices.preview`
- **Action**: `Modules\ArubaEInvoicing\Http\Controllers\ArubaDocumentController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `direction`, `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(['html' => $this->documents->preview($this->configuration(), $this->transmission($direction, $id))], $this->message('shown')))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->documents->preview()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/aruba/invoices-{direction}/{id}/refresh`

- **Route Name**: `aruba.invoices.refresh`
- **Action**: `Modules\ArubaEInvoicing\Http\Controllers\ArubaTransmissionController@refresh`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `direction`, `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ArubaEInvoicing\Http\Resources\ArubaTransmissionResource`
  - `id`: `$this->id`
  - `direction`: `$this->direction`
  - `aruba_id`: `$this->aruba_id`
  - `filename`: `$this->filename`
  - `sdi_id`: `$this->sdi_id`
  - `status`: `$this->status`
  - `status_code`: `$this->status_code`
  - `status_description`: `$this->status_description`
  - `is_final`: `$this->statusEnum()->isFinal()`
  - `doc_type`: `$this->doc_type`
  - `invoice_type`: `$this->invoice_type`
  - `sender`: `['description' => $this->sender_description, 'vat_code' => $this->sender_vat_code, 'fiscal_code' => $this->sender_fiscal_code]`
  - `receiver`: `['description' => $this->receiver_description, 'vat_code' => $this->receiver_vat_code, 'fiscal_code' => $this->receiver_fiscal_code]`
  - `invoice_number`: `$this->invoice_number`
  - `invoice_date`: `$this->invoice_date?->toDateString()`
  - `total_document`: `$this->total_document`
  - `signed`: `$this->signed`
  - `pdd_available`: `$this->pdd_available`
  - `has_xml`: `$this->xml_path !== null`
  - `has_zip`: `$this->zip_path !== null`
  - `has_pdd`: `$this->pdd_path !== null`
  - `source`: `$this->source`
  - `sync_error_code`: `$this->sync_error_code`
  - `sync_error_description`: `$this->sync_error_description`
  - `async_errors`: `$this->async_errors ?? []`
  - `import_error`: `$this->payload['import_error'] ?? null`
  - `invoice_id`: `$this->invoice_id`
  - `passive_invoice_id`: `$this->passive_invoice_id`
  - `imported_at`: `$this->imported_at?->toIso8601String()`
  - `aruba_created_at`: `$this->aruba_created_at?->toIso8601String()`
  - `aruba_updated_at`: `$this->aruba_updated_at?->toIso8601String()`
  - `last_synced_at`: `$this->last_synced_at?->toIso8601String()`
  - `notifications`: `ArubaNotificationResource::collection($this->whenLoaded('notifications'))`
  - `esiti`: `ArubaEsitoResource::collection($this->whenLoaded('esiti'))`
  - **Nested Resource `Modules\ArubaEInvoicing\Http\Resources\ArubaNotificationResource`**:
    - `id`: `$this->id`
    - `transmission_id`: `$this->aruba_transmission_id`
    - `direction`: `$this->direction`
    - `notify_type`: `$this->notify_type`
    - `filename`: `$this->filename`
    - `invoice_filename`: `$this->invoice_filename`
    - `sdi_id`: `$this->sdi_id`
    - `result`: `$this->result`
    - `outcome_code`: `$this->outcome_code`
    - `notified_at`: `$this->notified_at?->toIso8601String()`
    - `xml_content`: `$request->boolean('with_xml') ? $this->xml_content : null`
  - **Nested Resource `Modules\ArubaEInvoicing\Http\Resources\ArubaEsitoResource`**:
    - `id`: `$this->id`
    - `transmission_id`: `$this->aruba_transmission_id`
    - `filename`: `$this->filename`
    - `sdi_id`: `$this->sdi_id`
    - `esito`: `$this->esito`
    - `description`: `$this->descrizione`
    - `esito_filename`: `$this->esito_filename`
    - `status`: `$this->status`
    - `error_code`: `$this->error_code`
    - `error_description`: `$this->error_description`
    - `submitted_at`: `$this->submitted_at?->toIso8601String()`
    - `last_checked_at`: `$this->last_checked_at?->toIso8601String()`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->documents->refresh()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/aruba/invoices-{direction}/{id}/xml`

- **Route Name**: `aruba.invoices.xml`
- **Action**: `Modules\ArubaEInvoicing\Http\Controllers\ArubaDocumentController@xml`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `direction`, `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->documents->xml()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/aruba/invoices-{direction}/{id}/zip`

- **Route Name**: `aruba.invoices.zip`
- **Action**: `Modules\ArubaEInvoicing\Http\Controllers\ArubaDocumentController@zip`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `direction`, `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->documents->zip()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/aruba/invoices/{invoice}/send`

- **Route Name**: `aruba.invoices.send`
- **Action**: `Modules\ArubaEInvoicing\Http\Controllers\ArubaUploadController@sendInvoice`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `invoice`
- **Query/Input Estratti**:
  - `queue`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ArubaEInvoicing\Http\Requests\SendInvoiceViaArubaRequest`
  - `authorize()`: `return $this->user() !== null;`
  - **Regole**:
    - `queue`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\ArubaEInvoicing\Http\Resources\ArubaTransmissionResource`
  - `id`: `$this->id`
  - `direction`: `$this->direction`
  - `aruba_id`: `$this->aruba_id`
  - `filename`: `$this->filename`
  - `sdi_id`: `$this->sdi_id`
  - `status`: `$this->status`
  - `status_code`: `$this->status_code`
  - `status_description`: `$this->status_description`
  - `is_final`: `$this->statusEnum()->isFinal()`
  - `doc_type`: `$this->doc_type`
  - `invoice_type`: `$this->invoice_type`
  - `sender`: `['description' => $this->sender_description, 'vat_code' => $this->sender_vat_code, 'fiscal_code' => $this->sender_fiscal_code]`
  - `receiver`: `['description' => $this->receiver_description, 'vat_code' => $this->receiver_vat_code, 'fiscal_code' => $this->receiver_fiscal_code]`
  - `invoice_number`: `$this->invoice_number`
  - `invoice_date`: `$this->invoice_date?->toDateString()`
  - `total_document`: `$this->total_document`
  - `signed`: `$this->signed`
  - `pdd_available`: `$this->pdd_available`
  - `has_xml`: `$this->xml_path !== null`
  - `has_zip`: `$this->zip_path !== null`
  - `has_pdd`: `$this->pdd_path !== null`
  - `source`: `$this->source`
  - `sync_error_code`: `$this->sync_error_code`
  - `sync_error_description`: `$this->sync_error_description`
  - `async_errors`: `$this->async_errors ?? []`
  - `import_error`: `$this->payload['import_error'] ?? null`
  - `invoice_id`: `$this->invoice_id`
  - `passive_invoice_id`: `$this->passive_invoice_id`
  - `imported_at`: `$this->imported_at?->toIso8601String()`
  - `aruba_created_at`: `$this->aruba_created_at?->toIso8601String()`
  - `aruba_updated_at`: `$this->aruba_updated_at?->toIso8601String()`
  - `last_synced_at`: `$this->last_synced_at?->toIso8601String()`
  - `notifications`: `ArubaNotificationResource::collection($this->whenLoaded('notifications'))`
  - `esiti`: `ArubaEsitoResource::collection($this->whenLoaded('esiti'))`
  - **Nested Resource `Modules\ArubaEInvoicing\Http\Resources\ArubaNotificationResource`**:
    - `id`: `$this->id`
    - `transmission_id`: `$this->aruba_transmission_id`
    - `direction`: `$this->direction`
    - `notify_type`: `$this->notify_type`
    - `filename`: `$this->filename`
    - `invoice_filename`: `$this->invoice_filename`
    - `sdi_id`: `$this->sdi_id`
    - `result`: `$this->result`
    - `outcome_code`: `$this->outcome_code`
    - `notified_at`: `$this->notified_at?->toIso8601String()`
    - `xml_content`: `$request->boolean('with_xml') ? $this->xml_content : null`
  - **Nested Resource `Modules\ArubaEInvoicing\Http\Resources\ArubaEsitoResource`**:
    - `id`: `$this->id`
    - `transmission_id`: `$this->aruba_transmission_id`
    - `filename`: `$this->filename`
    - `sdi_id`: `$this->sdi_id`
    - `esito`: `$this->esito`
    - `description`: `$this->descrizione`
    - `esito_filename`: `$this->esito_filename`
    - `status`: `$this->status`
    - `error_code`: `$this->error_code`
    - `error_description`: `$this->error_description`
    - `submitted_at`: `$this->submitted_at?->toIso8601String()`
    - `last_checked_at`: `$this->last_checked_at?->toIso8601String()`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'sendSdi', $record`
- **Service / Action Calls**: `$this->gateways->channelFor()`, `$this->tenantContext->getTenant()`, `$this->sendToSdi->execute()`
- **Eventi / Job**: `SendInvoiceViaArubaJob`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($this->gateways->channelFor($this->tenantContext->getTenant()) !== SdiChannel::Aruba)`
  - Branch: `if ($request->boolean('queue'))`
  - Branch: `catch (SdiProviderException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/aruba/notifications`

- **Route Name**: `aruba.notifications.index`
- **Action**: `Modules\ArubaEInvoicing\Http\Controllers\ArubaNotificationController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ArubaEInvoicing\Http\Requests\ListNotificationsRequest`
  - `authorize()`: `return $this->user() !== null;`
  - **Regole**:
    - `direction`: `['sometimes', Rule::in(['out', 'in'])]`
    - `type`: `['sometimes', Rule::in(['NS', 'RC', 'MC', 'NE', 'DT', 'AT', 'MT'])]`
    - `search`: `['sometimes', 'string', 'max:100']`
    - `per_page`: `['sometimes', 'integer', 'between:1,100']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->queries->notifications()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/aruba/notifications/{id}`

- **Route Name**: `aruba.notifications.show`
- **Action**: `Modules\ArubaEInvoicing\Http\Controllers\ArubaNotificationController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ArubaEInvoicing\Http\Resources\ArubaNotificationResource`
  - `id`: `$this->id`
  - `transmission_id`: `$this->aruba_transmission_id`
  - `direction`: `$this->direction`
  - `notify_type`: `$this->notify_type`
  - `filename`: `$this->filename`
  - `invoice_filename`: `$this->invoice_filename`
  - `sdi_id`: `$this->sdi_id`
  - `result`: `$this->result`
  - `outcome_code`: `$this->outcome_code`
  - `notified_at`: `$this->notified_at?->toIso8601String()`
  - `xml_content`: `$request->boolean('with_xml') ? $this->xml_content : null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/aruba/notifications/{id}/remote`

- **Route Name**: `aruba.notifications.remote`
- **Action**: `Modules\ArubaEInvoicing\Http\Controllers\ArubaNotificationController@remote`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(array_diff_key($detail, ['file' => true]) + ['xml' => $notification->xml_content], $this->message('shown'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->client->notificationDetail()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!empty($detail['file']) && $notification->xml_content === null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/aruba/simulator/notification`

- **Route Name**: `aruba.simulator.notification`
- **Action**: `Modules\ArubaEInvoicing\Http\Controllers\ArubaSimulatorController@notification`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ArubaEInvoicing\Http\Requests\SimulateNotificationRequest`
  - `authorize()`: `return $this->user() !== null;`
  - **Regole**:
    - `transmission_id`: `['required', 'uuid']`
    - `notification_type`: `['required', Rule::in(ArubaNotificationType::simulable())]`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **Inline Response**: `successResponse($result, $this->message('simulated_notification'), Response::HTTP_CREATED)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->simulator->simulateNotification()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/aruba/simulator/received-invoice`

- **Route Name**: `aruba.simulator.received-invoice`
- **Action**: `Modules\ArubaEInvoicing\Http\Controllers\ArubaSimulatorController@receivedInvoice`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ArubaEInvoicing\Http\Requests\SimulateReceivedInvoiceRequest`
  - `authorize()`: `return $this->user() !== null;`
  - **Regole**:
    - `country_receiver`: `['nullable', 'string', 'size:2', 'alpha']`
    - `vatcode_receiver`: `['nullable', 'string', 'max:20']`
    - `fiscalcode_receiver`: `['nullable', 'string', 'max:20']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `successResponse($answer, $this->message('simulated_invoice'), Response::HTTP_CREATED)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->simulator->simulateReceivedInvoice()`
- **Eventi / Job**: `SyncArubaJob`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/aruba/simulator/types`

- **Route Name**: `aruba.simulator.types`
- **Action**: `Modules\ArubaEInvoicing\Http\Controllers\ArubaSimulatorController@types`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['notification_types' => ArubaNotificationType::simulable()], $this->message('listed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/aruba/summary`

- **Route Name**: `aruba.summary`
- **Action**: `Modules\ArubaEInvoicing\Http\Controllers\ArubaTransmissionController@summary`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($this->queries->summary(), $this->message('summary'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->queries->summary()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/aruba/sync`

- **Route Name**: `aruba.sync`
- **Action**: `Modules\ArubaEInvoicing\Http\Controllers\ArubaTransmissionController@sync`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(null, $this->message('sync_queued'), Response::HTTP_ACCEPTED)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Eventi / Job**: `SyncArubaJob`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/aruba/uploads/{kind}`

- **Route Name**: `aruba.uploads.store`
- **Action**: `Modules\ArubaEInvoicing\Http\Controllers\ArubaUploadController@upload`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `kind`
- **Query/Input Estratti**:
  - `queue`
  - `dry_run`
  - `skip_extra_schema`
  - `sender_vat`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ArubaEInvoicing\Http\Requests\UploadInvoiceFileRequest`
  - `authorize()`: `return $this->user() !== null;`
  - **Regole**:
    - `file`: `['required', 'file', 'max:' . (int) (config('aruba_einvoicing.max_file_bytes') / 1024)]`
    - `dry_run`: `['sometimes', 'boolean']`
    - `skip_extra_schema`: `['sometimes', 'boolean']`
    - `sender_vat`: `['nullable', 'string', 'max:20']`
    - `queue`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\ArubaEInvoicing\Http\Resources\ArubaTransmissionResource`
  - `id`: `$this->id`
  - `direction`: `$this->direction`
  - `aruba_id`: `$this->aruba_id`
  - `filename`: `$this->filename`
  - `sdi_id`: `$this->sdi_id`
  - `status`: `$this->status`
  - `status_code`: `$this->status_code`
  - `status_description`: `$this->status_description`
  - `is_final`: `$this->statusEnum()->isFinal()`
  - `doc_type`: `$this->doc_type`
  - `invoice_type`: `$this->invoice_type`
  - `sender`: `['description' => $this->sender_description, 'vat_code' => $this->sender_vat_code, 'fiscal_code' => $this->sender_fiscal_code]`
  - `receiver`: `['description' => $this->receiver_description, 'vat_code' => $this->receiver_vat_code, 'fiscal_code' => $this->receiver_fiscal_code]`
  - `invoice_number`: `$this->invoice_number`
  - `invoice_date`: `$this->invoice_date?->toDateString()`
  - `total_document`: `$this->total_document`
  - `signed`: `$this->signed`
  - `pdd_available`: `$this->pdd_available`
  - `has_xml`: `$this->xml_path !== null`
  - `has_zip`: `$this->zip_path !== null`
  - `has_pdd`: `$this->pdd_path !== null`
  - `source`: `$this->source`
  - `sync_error_code`: `$this->sync_error_code`
  - `sync_error_description`: `$this->sync_error_description`
  - `async_errors`: `$this->async_errors ?? []`
  - `import_error`: `$this->payload['import_error'] ?? null`
  - `invoice_id`: `$this->invoice_id`
  - `passive_invoice_id`: `$this->passive_invoice_id`
  - `imported_at`: `$this->imported_at?->toIso8601String()`
  - `aruba_created_at`: `$this->aruba_created_at?->toIso8601String()`
  - `aruba_updated_at`: `$this->aruba_updated_at?->toIso8601String()`
  - `last_synced_at`: `$this->last_synced_at?->toIso8601String()`
  - `notifications`: `ArubaNotificationResource::collection($this->whenLoaded('notifications'))`
  - `esiti`: `ArubaEsitoResource::collection($this->whenLoaded('esiti'))`
  - **Nested Resource `Modules\ArubaEInvoicing\Http\Resources\ArubaNotificationResource`**:
    - `id`: `$this->id`
    - `transmission_id`: `$this->aruba_transmission_id`
    - `direction`: `$this->direction`
    - `notify_type`: `$this->notify_type`
    - `filename`: `$this->filename`
    - `invoice_filename`: `$this->invoice_filename`
    - `sdi_id`: `$this->sdi_id`
    - `result`: `$this->result`
    - `outcome_code`: `$this->outcome_code`
    - `notified_at`: `$this->notified_at?->toIso8601String()`
    - `xml_content`: `$request->boolean('with_xml') ? $this->xml_content : null`
  - **Nested Resource `Modules\ArubaEInvoicing\Http\Resources\ArubaEsitoResource`**:
    - `id`: `$this->id`
    - `transmission_id`: `$this->aruba_transmission_id`
    - `filename`: `$this->filename`
    - `sdi_id`: `$this->sdi_id`
    - `esito`: `$this->esito`
    - `description`: `$this->descrizione`
    - `esito_filename`: `$this->esito_filename`
    - `status`: `$this->status`
    - `error_code`: `$this->error_code`
    - `error_description`: `$this->error_description`
    - `submitted_at`: `$this->submitted_at?->toIso8601String()`
    - `last_checked_at`: `$this->last_checked_at?->toIso8601String()`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->uploads->preflight()`, `$this->files->put()`, `$this->uploads->uploadSigned()`, `$this->uploads->uploadUnsigned()`
- **Eventi / Job**: `UploadArubaInvoiceJob`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->boolean('queue') && !$request->boolean('dry_run'))`
  - Branch: `if ($problems !== [])`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/aruba/uploads/{kind}/preflight`

- **Route Name**: `aruba.uploads.preflight`
- **Action**: `Modules\ArubaEInvoicing\Http\Controllers\ArubaUploadController@preflight`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `kind`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ArubaEInvoicing\Http\Requests\UploadInvoiceFileRequest`
  - `authorize()`: `return $this->user() !== null;`
  - **Regole**:
    - `file`: `['required', 'file', 'max:' . (int) (config('aruba_einvoicing.max_file_bytes') / 1024)]`
    - `dry_run`: `['sometimes', 'boolean']`
    - `skip_extra_schema`: `['sometimes', 'boolean']`
    - `sender_vat`: `['nullable', 'string', 'max:20']`
    - `queue`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse(['valid' => $problems === [], 'problems' => $problems], $this->message($problems === [] ? 'preflight_ok' : 'preflight_failed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->uploads->preflight()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/settings/aruba`

- **Route Name**: `aruba.configuration.show`
- **Action**: `Modules\ArubaEInvoicing\Http\Controllers\ArubaConfigurationController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($configuration === null ? $this->empty() : $this->configurations->describe($configuration, revealWebhookSecret: true), $this->message('configuration_shown'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->configurations->current()`, `$this->configurations->describe()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/settings/aruba`

- **Route Name**: `aruba.configuration.update`
- **Action**: `Modules\ArubaEInvoicing\Http\Controllers\ArubaConfigurationController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `activate_channel`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ArubaEInvoicing\Http\Requests\UpdateArubaConfigurationRequest`
  - `authorize()`: `return $this->user() !== null;`
  - **Regole**:
    - `environment`: `['required', Rule::enum(ArubaEnvironment::class)]`
    - `username`: `['nullable', 'string', 'max:190']`
    - `password`: `['nullable', 'string', 'max:190']`
    - `codice_destinatario`: `['nullable', 'string', 'size:7', 'alpha_num']`
    - `sender_vat_code`: `['nullable', 'string', 'max:20']`
    - `sender_country_code`: `['nullable', 'string', 'size:2', 'alpha']`
    - `auto_sign`: `['sometimes', 'boolean']`
    - `enabled`: `['sometimes', 'boolean']`
    - `tier`: `['sometimes', 'integer', 'between:0,' . (count((array) config('aruba_einvoicing.tiers')) - 1)]`
    - `activate_channel`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($this->configurations->describe($configuration, revealWebhookSecret: true), $this->message('configuration_saved'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->configurations->save()`, `$this->tenantContext->getTenant()`, `$this->configurations->describe()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->boolean('activate_channel'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/settings/aruba/multicedenti`

- **Route Name**: `aruba.multicedenti.index`
- **Action**: `Modules\ArubaEInvoicing\Http\Controllers\ArubaMulticedentiController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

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

### `POST /api/v1/settings/aruba/multicedenti/report`

- **Route Name**: `aruba.multicedenti.report`
- **Action**: `Modules\ArubaEInvoicing\Http\Controllers\ArubaMulticedentiController@report`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($result, $this->message($result['ready'] ? 'report_ready' : 'report_pending'), $result['ready'] ? Response::HTTP_OK : Response::HTTP_ACCEPTED)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->multicedenti->report()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/settings/aruba/multicedenti/sync`

- **Route Name**: `aruba.multicedenti.sync`
- **Action**: `Modules\ArubaEInvoicing\Http\Controllers\ArubaMulticedentiController@sync`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['synced' => $count], $this->message('multicedenti_synced'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->multicedenti->sync()`, `$this->tenantContext->getTenantId()`
- **Eventi / Job**: `SyncArubaMulticedentiJob`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/settings/aruba/multicedenti/{id}`

- **Route Name**: `aruba.multicedenti.show`
- **Action**: `Modules\ArubaEInvoicing\Http\Controllers\ArubaMulticedentiController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ArubaEInvoicing\Http\Resources\ArubaMulticedenteResource`
  - `id`: `$this->id`
  - `aruba_id`: `$this->aruba_id`
  - `country_code`: `$this->country_code`
  - `vat_code`: `$this->vat_code`
  - `description`: `$this->description`
  - `status`: `$this->status`
  - `used_space_kb`: `$this->used_space_kb`
  - `aruba_created_at`: `$this->aruba_created_at?->toIso8601String()`
  - `report`: `$this->report`
  - `synced_at`: `$this->synced_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->multicedenti->refresh()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/settings/aruba/test-connection`

- **Route Name**: `aruba.configuration.test`
- **Action**: `Modules\ArubaEInvoicing\Http\Controllers\ArubaConfigurationController@testConnection`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['ok' => $result['ok'], 'error' => $result['error'], 'configuration' => $this->configurations->describe($configuration->refresh())], $this->message($result['ok'] ? 'connection_ok' : 'connection_failed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->configurations->testConnection()`, `$this->configurations->describe()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/settings/aruba/webhook-secret/rotate`

- **Route Name**: `aruba.configuration.rotate-secret`
- **Action**: `Modules\ArubaEInvoicing\Http\Controllers\ArubaConfigurationController@rotateWebhookSecret`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($this->configurations->describe($configuration->refresh(), revealWebhookSecret: true), $this->message('webhook_secret_rotated'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->configurations->rotateWebhookSecret()`, `$this->configurations->describe()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/webhooks/aruba/{endpoint}`

- **Route Name**: `aruba.webhook`
- **Action**: `Modules\ArubaEInvoicing\Http\Controllers\ArubaWebhookController`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:240,1`

#### Parametri di Route e Query String
- **Route Params**: `endpoint`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ArubaEInvoicing\Http\Requests\ArubaWebhookRequest`
  - `authorize()`: `$service = app(ArubaWebhookService::class);
if (!$this->endpointIsKnown() || !$service->ipAllowed($this)) {
    return false;
}
$this->configuration = $service->authenticate($this);
return $this->configuration !== null;`
  - **Regole**:
    - `__raw__`: `$common = ['username' => ['required', 'string']];
$account = [...$common, 'countryCode' => ['required', 'string', 'max:2'], 'vatCode' => ['required', 'string', 'max:30'], 'fiscalCode' => ['required', 'string', 'max:30']];
return match ($this->route('endpoint')) {
    'createInvoice' => [...$account, 'sdiIdentification' => ['required', 'string'], 'sdiInvoiceFileName' => ['required', 'string'], 'invoiceXmlBase64' => ['required', 'string'], 'sdiMetadataFileName' => ['required', 'string'], 'metadataXmlBase64' => ['required', 'string']],
    'createNotification' => [...$account, 'inOut' => ['required', Rule::in(['IN', 'OUT', 'in', 'out'])], 'notifyType' => ['required', 'string', 'max:20'], 'sdiIdentification' => ['required', 'string'], 'notifyFileName' => ['required', 'string'], 'notifyXmlBase64' => ['required', 'string'], 'notificationDate' => ['nullable', 'date']],
    'updateInvoiceStatus' => [...$account, 'invoiceFileName' => ['required', 'string'], 'sdiIdentification' => ['present', 'nullable', 'string'], 'status' => ['required', Rule::in(['Inviata', 'Errore Elaborazione'])], 'errorDescription' => ['nullable', 'string', 'required_if:status,Errore Elaborazione'], 'updateDate' => ['nullable', 'date']],
    'updateUsage' => [...$common, 'maxSpaceKB' => ['required', 'numeric'], 'usedSpaceKB' => ['required', 'numeric']],
    default => [],
};`

#### Response Schema (Status: 200, 404, 422)
- **Inline Response**: `successResponse(['state' => $result['log']->state], $this->message($result['status'] === ArubaWebhookService::Duplicate ? 'webhook_duplicate' : 'webhook_accepted'), $result['status'])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->webhooks->accept()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

