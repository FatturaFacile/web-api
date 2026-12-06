# Modulo: SDI

Totale endpoint: **22**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/fpa-documents` | `fpa-documents.index` | `Modules\SDI\Http\Controllers\FpaDocumentController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/fpa-documents/{id}` | `fpa-documents.show` | `Modules\SDI\Http\Controllers\FpaDocumentController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/fpa-documents/{id}/render` | `fpa-documents.render` | `Modules\SDI\Http\Controllers\FpaDocumentController@render` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/fpa-documents/{id}/resubmit` | `fpa-documents.resubmit` | `Modules\SDI\Http\Controllers\FpaDocumentController@resubmit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/fpa-documents/{id}/resubmit-and-send` | `fpa-documents.resubmit-and-send` | `Modules\SDI\Http\Controllers\FpaDocumentController@resubmitAndSend` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/fpa-documents/{id}/simulate` | `fpa-documents.simulate` | `Modules\SDI\Http\Controllers\FpaDocumentController@simulate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/italy/sdi-pec/test-connection` | `sdi.channel.test-connection` | `Modules\SDI\Http\Controllers\SdiChannelController@testConnection` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `GET|HEAD` | `/api/v1/sdi/invoices/{id}/download-xml` | `sdi.invoices.download-xml` | `Modules\SDI\Http\Controllers\SdiInvoiceController@downloadXml` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/sdi/invoices/{id}/generate-xml` | `sdi.invoices.generate-xml` | `Modules\SDI\Http\Controllers\SdiInvoiceController@generateXml` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/sdi/invoices/{id}/preflight` | `sdi.invoices.preflight` | `Modules\SDI\Http\Controllers\FpaDocumentController@preflight` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/sdi/invoices/{id}/preview-html` | `sdi.invoices.preview-html` | `Modules\SDI\Http\Controllers\SdiInvoiceController@previewHtml` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/sdi/passive/import` | `sdi.passive.import` | `Modules\SDI\Http\Controllers\SdiPassiveImportController` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/sdi/supplier-invoices/{invoice}/generate-integration` | `sdi.supplier-invoices.generate-integration` | `Modules\SDI\Http\Controllers\SdiSupplierIntegrationController` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/sdi/transmissions` | `sdi.transmissions.index` | `Modules\SDI\Http\Controllers\SdiTransmissionController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/settings/sdi` | `sdi.configuration.show` | `Modules\SDI\Http\Controllers\SdiConfigurationController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `PUT` | `/api/v1/settings/sdi` | `sdi.configuration.update` | `Modules\SDI\Http\Controllers\SdiConfigurationController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `GET|HEAD` | `/api/v1/settings/sdi-channel` | `sdi.channel.show` | `Modules\SDI\Http\Controllers\SdiChannelController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `PUT` | `/api/v1/settings/sdi-channel` | `sdi.channel.update` | `Modules\SDI\Http\Controllers\SdiChannelController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `POST` | `/api/v1/settings/sdi-channel/poll` | `sdi.channel.poll` | `Modules\SDI\Http\Controllers\SdiChannelController@poll` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `GET|HEAD` | `/api/v1/settings/sdi-channel/quarantine` | `sdi.channel.quarantine` | `Modules\SDI\Http\Controllers\SdiChannelController@quarantine` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `POST` | `/api/v1/settings/sdi-channel/quarantine/{log}/retry` | `sdi.channel.quarantine.retry` | `Modules\SDI\Http\Controllers\SdiChannelController@retryQuarantined` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `POST` | `/api/v1/webhooks/sdi/gateways/{tenant}` | `sdi.gateway-webhook` | `Modules\SDI\Http\Controllers\SdiGatewayWebhookController` | `api, Illuminate\Routing\Middleware\ThrottleRequests:120,1` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/fpa-documents`

- **Route Name**: `fpa-documents.index`
- **Action**: `Modules\SDI\Http\Controllers\FpaDocumentController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `direction`: `['nullable', 'in:outbound,inbound']`
  - `status`: `['nullable', 'string', 'max:30']`
  - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($page->getCollection()->map(fn(FpaDocument $d): array => $this->present($d))->all(), 'Electronic invoices retrieved', meta: ['total' => $page->total(), 'current_page' => $page->currentPage(), 'last_page' => $page->lastPage(), 'per_page' => $page->perPage(), 'kpi' => ['ready' => (int) ($counters[FpaStatus::Validated->value] ?? 0) + (int) ($counters[FpaStatus::Signed->value] ?? 0), 'transmitted' => (int) ($counters[FpaStatus::Transmitted->value] ?? 0) + (int) ($counters[FpaStatus::Queued->value] ?? 0), 'delivered' => (int) ($counters[FpaStatus::Delivered->value] ?? 0), 'undelivered' => (int)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fpa-documents/{id}`

- **Route Name**: `fpa-documents.show`
- **Action**: `Modules\SDI\Http\Controllers\FpaDocumentController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse([...$this->present($document), 'notifications' => $document->notifications()->get()->map(fn($n): array => ['id' => $n->id, 'type' => $n->notification_type->value, 'outcome_code' => $n->outcome_code, 'error_codes' => $n->error_codes, 'received_at' => $n->received_at?->toIso8601String()])->all()], 'Electronic invoice retrieved')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fpa-documents/{id}/render`

- **Route Name**: `fpa-documents.render`
- **Action**: `Modules\SDI\Http\Controllers\FpaDocumentController@render`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `style`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->renderer->render()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fpa-documents/{id}/resubmit`

- **Route Name**: `fpa-documents.resubmit`
- **Action**: `Modules\SDI\Http\Controllers\FpaDocumentController@resubmit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 201, 401, 403, 404)
- **Inline Response**: `successResponse($this->present($revision), 'Revision created', Response::HTTP_CREATED)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->resubmission->createRevision()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (DomainException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fpa-documents/{id}/resubmit-and-send`

- **Route Name**: `fpa-documents.resubmit-and-send`
- **Action**: `Modules\SDI\Http\Controllers\FpaDocumentController@resubmitAndSend`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 201, 401, 403, 404)
- **Inline Response**: `successResponse($this->present($revision), 'Invoice resubmitted', Response::HTTP_CREATED)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->resubmission->resubmit()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (DomainException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fpa-documents/{id}/simulate`

- **Route Name**: `fpa-documents.simulate`
- **Action**: `Modules\SDI\Http\Controllers\FpaDocumentController@simulate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SDI\Http\Requests\SimulateSdiNotificationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `type`: `['required', Rule::enum(SdiNotificationType::class)]`
    - `outcome`: `['nullable', Rule::in(['EC01', 'EC02'])]`
    - `error_code`: `['nullable', 'string', 'max:10']`
    - `error_description`: `['nullable', 'string', 'max:500']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($this->present($document->refresh()), 'Receipt applied')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->simulator->simulate()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!SdiConfiguration::query()->where('tenant_id', $document->tenant_id)->value('sandbox_simulator_enabled'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/italy/sdi-pec/test-connection`

- **Route Name**: `sdi.channel.test-connection`
- **Action**: `Modules\SDI\Http\Controllers\SdiChannelController@testConnection`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($result + ['ok' => $ok], __($ok ? 'sdi.messages.connection_ok' : 'sdi.messages.connection_failed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sdi/invoices/{id}/download-xml`

- **Route Name**: `sdi.invoices.download-xml`
- **Action**: `Modules\SDI\Http\Controllers\SdiInvoiceController@downloadXml`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $invoice`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sdi/invoices/{id}/generate-xml`

- **Route Name**: `sdi.invoices.generate-xml`
- **Action**: `Modules\SDI\Http\Controllers\SdiInvoiceController@generateXml`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(['invoice_id' => $invoice->id, 'file_name' => $name['file_name'], 'sdi_status' => $metadata->sdi_status, 'transmission_format' => $metadata->transmission_format, 'valid' => $errors === [], 'schema_errors' => $errors], __('sdi.messages.generated'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'sendSdi', $invoice`
- **Service / Action Calls**: `$this->preflight->assertMasterData()`, `$this->fileNames->progressiveOf()`, `$this->fileNames->next()`, `$this->builder->buildFatturaPaXml()`, `$this->schema->errors()`, `$this->builder->transmissionFormat()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($metadata !== null && in_array($metadata->sdi_status, self::LOCKED, true))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sdi/invoices/{id}/preflight`

- **Route Name**: `sdi.invoices.preflight`
- **Action**: `Modules\SDI\Http\Controllers\FpaDocumentController@preflight`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(['xml' => $xml, ...$result->toArray()], 'Pre-flight completed')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'sendSdi', $invoice`
- **Service / Action Calls**: `$this->builder->buildFatturaPaXml()`, `$this->sogei->validate()`, `$this->schema->errors()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sdi/invoices/{id}/preview-html`

- **Route Name**: `sdi.invoices.preview-html`
- **Action**: `Modules\SDI\Http\Controllers\SdiInvoiceController@previewHtml`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $invoice`
- **Service / Action Calls**: `$this->builder->buildFatturaPaXml()`, `$this->renderer->render()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sdi/passive/import`

- **Route Name**: `sdi.passive.import`
- **Action**: `Modules\SDI\Http\Controllers\SdiPassiveImportController`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `preview_only`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SDI\Http\Requests\ImportPassiveInvoiceRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `file`: `['required', 'file', 'max:10240', 'extensions:xml,p7m']`
    - `preview_only`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `App\Http\Resources\CatalogResource`
  - `__raw__`: `array_merge(collect($this->resource->attributesToArray())->except(['deleted_at'])->all(), ['items' => $this->whenLoaded('items', fn() => $this->items->map(fn($item): array => $item->toArray())->all()), 'transactions' => $this->whenLoaded('transactions', fn() => $this->transactions->map(fn($row): array => $row->toArray())->all()), 'lines' => $this->whenLoaded('lines', fn() => $this->lines->map(fn($row): array => $row->toArray())->all()), 'installments' => $this->whenLoaded('installments', fn() => $this->installments->map(fn($row): array => $row->toArray())->all())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->p7m->open()`, `$this->renderer->render()`, `$this->receive->execute()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->boolean('preview_only'))`
  - Branch: `catch (InvalidArgumentException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sdi/supplier-invoices/{invoice}/generate-integration`

- **Route Name**: `sdi.supplier-invoices.generate-integration`
- **Action**: `Modules\SDI\Http\Controllers\SdiSupplierIntegrationController`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `invoice`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SDI\Http\Requests\GenerateIntegrationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `supply_kind`: `['nullable', Rule::in(['goods', 'services'])]`
    - `date`: `['nullable', 'date']`
    - `tax_rate`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `vat_nature`: `['nullable', Rule::in(NaturaIva::issuable())]`
    - `description`: `['nullable', 'string', 'max:1000']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `App\Http\Resources\InvoiceResource`
  - `__spread_0__`: `app(CustomFieldPresenter::class)->present(CustomFieldEntity::Invoice, $this->resource)`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `contact_id`: `$this->contact_id`
  - `contact`: `$this->whenLoaded('contact', fn() => ['id' => $this->contact->id, 'name' => $this->contact->company_name ?: $this->contact->first_name . ' ' . $this->contact->last_name, 'country' => $this->contact->country, 'vat_number' => $this->contact->vat_number, 'fiscal_code' => $this->contact->fiscal_code, 'uid_number' => $this->contact->uid_number, 'sdi_code' => $this->contact->sdi_code, 'pec' => $this->contact->pec])`
  - `invoice_type`: `$this->invoice_type`
  - `invoice_number`: `$this->invoice_number`
  - `date`: `$this->date->toDateString()`
  - `due_date`: `$this->due_date?->toDateString()`
  - `currency`: `$this->currency`
  - `exchange_rate`: `(float) $this->exchange_rate`
  - `exchange_rate_source`: `$this->exchange_rate_source`
  - `exchange_rate_date`: `$this->getAttribute('exchange_rate_date') instanceof \DateTimeInterface ? $this->getAttribute('exchange_rate_date')->format('Y-m-d') : null`
  - `payment_term_id`: `$this->payment_term_id`
  - `total_net`: `(float) $this->total_net`
  - `total_tax`: `(float) $this->total_tax`
  - `total_gross`: `(float) $this->total_gross`
  - `rounding_amount`: `(float) $this->rounding_amount`
  - `status`: `$this->status`
  - `locale`: `$this->locale`
  - `payment_status`: `$this->payment_status`
  - `ebill_status`: `$this->ebill_status`
  - `ebill_transmission_id`: `$this->ebill_transmission_id`
  - `ebill_last_event_at`: `$this->ebill_last_event_at?->toISOString()`
  - `total_paid`: `(float) $this->total_paid`
  - `proforma_id`: `$this->proforma_id`
  - `sales_order_id`: `$this->sales_order_id`
  - `delivery_note_id`: `$this->delivery_note_id`
  - `is_deposit`: `(bool) $this->is_deposit`
  - `jurisdiction`: `$this->jurisdiction`
  - `split_payment`: `(bool) $this->split_payment`
  - `pa_cig`: `$this->pa_cig`
  - `pa_cup`: `$this->pa_cup`
  - `pa_cig_exemption_reason`: `$this->pa_cig_exemption_reason`
  - `pa_split_payment_exemption`: `$this->pa_split_payment_exemption`
  - `pa_reference_block`: `$this->pa_reference_block`
  - `pa_reference_id`: `$this->pa_reference_id`
  - `pa_reference_date`: `$this->pa_reference_date?->toDateString()`
  - `nso_order_id`: `$this->nso_order_id`
  - `reverse_charge`: `(bool) $this->reverse_charge`
  - `notes`: `$this->notes`
  - `free_trade_agreement_id`: `$this->free_trade_agreement_id`
  - `origin_declaration_text`: `$this->origin_declaration_text`
  - `duty_exemption_eligible`: `(bool) $this->duty_exemption_eligible`
  - `incoterm`: `$this->incoterm`
  - `incoterm_place`: `$this->incoterm_place`
  - `freight_amount`: `$this->freight_amount`
  - `insurance_amount`: `$this->insurance_amount`
  - `items`: `InvoiceItemResource::collection($this->whenLoaded('items'))`
  - `sdi_metadata`: `$this->whenLoaded('sdiMetadata', fn() => ['transmission_format' => $this->sdiMetadata->transmission_format, 'sdi_identifier' => $this->sdiMetadata->sdi_identifier, 'sdi_status' => $this->sdiMetadata->sdi_status, 'file_name' => $this->sdiMetadata->file_name, 'sent_at' => $this->sdiMetadata->sent_at?->toIso8601String(), 'delivered_at' => $this->sdiMetadata->delivered_at?->toIso8601String()])`
  - `qr_bill_data`: `$this->whenLoaded('qrBillData', fn() => ['qr_iban' => $this->qrBillData->qr_iban, 'scor_reference' => $this->qrBillData->scor_reference, 'creditor_info' => $this->qrBillData->creditor_info, 'debtor_info' => $this->qrBillData->debtor_info])`
  - `__spread_51__`: `$this->italianFiscalFields()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `App\Http\Resources\InvoiceItemResource`**:
    - `id`: `$this->id`
    - `product_id`: `$this->product_id`
    - `description`: `$this->description`
    - `quantity`: `(float) $this->quantity`
    - `unit_price`: `(float) $this->unit_price`
    - `tax_rate`: `(float) $this->tax_rate`
    - `pa_cig`: `$this->pa_cig`
    - `pa_cup`: `$this->pa_cup`
    - `nso_order_line_id`: `$this->nso_order_line_id`
    - `discount_percentage`: `(float) $this->discount_percentage`
    - `line_total`: `(float) $this->line_total`
    - `taric_code`: `$this->taric_code`
    - `country_of_origin`: `$this->country_of_origin`
    - `origin_type`: `$this->origin_type`
    - `made_in_label`: `$this->made_in_label`
    - `competence_start_date`: `$this->competence_start_date?->toDateString()`
    - `competence_end_date`: `$this->competence_end_date?->toDateString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'supplier'`
- **Service / Action Calls**: `$this->detector->detect()`, `$this->detector->isCandidate()`, `$this->selfInvoice->execute()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($type === null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sdi/transmissions`

- **Route Name**: `sdi.transmissions.index`
- **Action**: `Modules\SDI\Http\Controllers\SdiTransmissionController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `status`: `['nullable', 'string', 'in:' . implode(',', self::Statuses)]`
  - `search`: `['nullable', 'string', 'max:100']`
  - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($rows, 'SDI transmissions retrieved', meta: ['total' => $page->total(), 'current_page' => $page->currentPage(), 'last_page' => $page->lastPage(), 'per_page' => $page->perPage()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'invoice:id,invoice_number,date,total_gross,currency'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/settings/sdi`

- **Route Name**: `sdi.configuration.show`
- **Action**: `Modules\SDI\Http\Controllers\SdiConfigurationController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($this->present($this->current()), 'SDI settings retrieved')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/settings/sdi`

- **Route Name**: `sdi.configuration.update`
- **Action**: `Modules\SDI\Http\Controllers\SdiConfigurationController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `certificate_password`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SDI\Http\Requests\UpdateSdiConfigurationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `transmitter_country_code`: `['sometimes', 'string', 'size:2']`
    - `transmitter_fiscal_code`: `['sometimes', 'nullable', 'string', 'max:28']`
    - `channel_type`: `['sometimes', 'nullable', Rule::in(['pec', 'webservice_sdi', 'intermediary_api'])]`
    - `default_codice_destinatario`: `['sometimes', 'string', 'regex:/^([A-Z0-9]{7}|[A-Z0-9]{6}|XXXXXXX)$/']`
    - `pec_address`: `['sometimes', 'nullable', 'email', 'max:255']`
    - `signature_mode`: `['sometimes', Rule::enum(SignatureMode::class)]`
    - `certificate_reference`: `['sometimes', 'nullable', 'string', 'max:255']`
    - `certificate`: `['sometimes', 'file', 'max:512']`
    - `certificate_password`: `['required_with:certificate', 'string', 'max:255']`
    - `auto_sign_on_send`: `['sometimes', 'boolean']`
    - `legal_archiving_enabled`: `['sometimes', 'boolean']`
    - `sandbox_simulator_enabled`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($this->present($configuration->refresh()), 'SDI settings saved')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->hasFile('certificate'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/settings/sdi-channel`

- **Route Name**: `sdi.channel.show`
- **Action**: `Modules\SDI\Http\Controllers\SdiChannelController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($this->present($tenant))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/settings/sdi-channel`

- **Route Name**: `sdi.channel.update`
- **Action**: `Modules\SDI\Http\Controllers\SdiChannelController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SDI\Http\Requests\UpdateSdiChannelRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `channel`: `['required', Rule::enum(SdiChannel::class)]`
    - `environment`: `['sometimes', Rule::in(['production', 'sandbox'])]`
    - `pec_email`: `['required_if:channel,pec', 'nullable', 'email']`
    - `pec_smtp_host`: `['required_if:channel,pec', 'nullable', 'string', 'max:255', new PublicHost()]`
    - `pec_smtp_port`: `['nullable', 'integer', Rule::in(self::SMTP_PORTS)]`
    - `pec_imap_host`: `['required_if:channel,pec', 'nullable', 'string', 'max:255', new PublicHost()]`
    - `pec_imap_port`: `['nullable', 'integer', Rule::in(self::IMAP_PORTS)]`
    - `pec_username`: `['required_if:channel,pec', 'nullable', 'string', 'max:255']`
    - `pec_password`: `['nullable', 'string', 'max:255']`
    - `pec_address`: `['nullable', 'email', 'regex:/^sdi\d+@pec\.fatturapa\.it$/i']`
    - `credentials`: `['nullable', 'array']`
    - `credentials.token`: `['nullable', 'string']`
    - `credentials.email`: `['nullable', 'email']`
    - `credentials.password`: `['nullable', 'string']`
    - `credentials.api_key`: `['nullable', 'string']`
    - `webhook_secret`: `['nullable', 'string', 'min:16', 'max:255']`
    - `sign_outgoing`: `['sometimes', 'boolean']`
    - `zero_rate_nature`: `['nullable', 'string', 'regex:/^N[1-7](\.\d{1,2})?$/']`
    - `ade_telematic_address_registered`: `['sometimes', 'boolean']`
    - `ade_conservation_agreement_at`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($this->present($tenant), __('sdi.messages.channel_updated'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (array_key_exists($input, $data))`
  - Branch: `if (array_key_exists('zero_rate_nature', $data))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/settings/sdi-channel/poll`

- **Route Name**: `sdi.channel.poll`
- **Action**: `Modules\SDI\Http\Controllers\SdiChannelController@poll`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(null, __('sdi.messages.poll_queued'), Response::HTTP_ACCEPTED)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eventi / Job**: `PollSdiChannelJob`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/settings/sdi-channel/quarantine`

- **Route Name**: `sdi.channel.quarantine`
- **Action**: `Modules\SDI\Http\Controllers\SdiChannelController@quarantine`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `App\Http\Resources\CatalogResource`
  - `__raw__`: `array_merge(collect($this->resource->attributesToArray())->except(['deleted_at'])->all(), ['items' => $this->whenLoaded('items', fn() => $this->items->map(fn($item): array => $item->toArray())->all()), 'transactions' => $this->whenLoaded('transactions', fn() => $this->transactions->map(fn($row): array => $row->toArray())->all()), 'lines' => $this->whenLoaded('lines', fn() => $this->lines->map(fn($row): array => $row->toArray())->all()), 'installments' => $this->whenLoaded('installments', fn() => $this->installments->map(fn($row): array => $row->toArray())->all())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/settings/sdi-channel/quarantine/{log}/retry`

- **Route Name**: `sdi.channel.quarantine.retry`
- **Action**: `Modules\SDI\Http\Controllers\SdiChannelController@retryQuarantined`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: `log`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `App\Http\Resources\CatalogResource`
  - `__raw__`: `array_merge(collect($this->resource->attributesToArray())->except(['deleted_at'])->all(), ['items' => $this->whenLoaded('items', fn() => $this->items->map(fn($item): array => $item->toArray())->all()), 'transactions' => $this->whenLoaded('transactions', fn() => $this->transactions->map(fn($row): array => $row->toArray())->all()), 'lines' => $this->whenLoaded('lines', fn() => $this->lines->map(fn($row): array => $row->toArray())->all()), 'installments' => $this->whenLoaded('installments', fn() => $this->installments->map(fn($row): array => $row->toArray())->all())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/webhooks/sdi/gateways/{tenant}`

- **Route Name**: `sdi.gateway-webhook`
- **Action**: `Modules\SDI\Http\Controllers\SdiGatewayWebhookController`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:120,1`

#### Parametri di Route e Query String
- **Route Params**: `tenant`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **Inline Response**: `successResponse(null, __('sdi.messages.poll_queued'), Response::HTTP_ACCEPTED)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->gateways->channelFor()`, `$this->gateways->for()`
- **Eventi / Job**: `PollSdiChannelJob`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

