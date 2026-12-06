# Modulo: OCR EXTRACTION

Totale endpoint: **12**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/ocr-inbox` | `ocr-inbox.index` | `Modules\OcrExtraction\Presentation\Http\Controllers\OcrInboxController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ocr_inbox` |
| `GET|HEAD` | `/api/v1/ocr-inbox-downloads/{job}` | `ocr-inbox.source` | `Modules\OcrExtraction\Presentation\Http\Controllers\OcrSourceController` | `api, Illuminate\Routing\Middleware\ValidateSignature` |
| `POST` | `/api/v1/ocr-inbox/capture` | `ocr-inbox.capture` | `Modules\OcrExtraction\Presentation\Http\Controllers\OcrCaptureController@capture` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ocr_capture` |
| `GET|HEAD` | `/api/v1/ocr-inbox/configuration` | `ocr-inbox.configuration.show` | `Modules\OcrExtraction\Presentation\Http\Controllers\OcrConfigurationController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ocr_settings` |
| `PUT` | `/api/v1/ocr-inbox/configuration` | `ocr-inbox.configuration.update` | `Modules\OcrExtraction\Presentation\Http\Controllers\OcrConfigurationController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ocr_settings` |
| `POST` | `/api/v1/ocr-inbox/documents` | `ocr-inbox.enqueue` | `Modules\OcrExtraction\Presentation\Http\Controllers\OcrInboxController@enqueue` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ocr_inbox` |
| `GET|HEAD` | `/api/v1/ocr-inbox/{id}` | `ocr-inbox.show` | `Modules\OcrExtraction\Presentation\Http\Controllers\OcrInboxController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ocr_inbox` |
| `POST` | `/api/v1/ocr-inbox/{id}/confirm` | `ocr-inbox.confirm` | `Modules\OcrExtraction\Presentation\Http\Controllers\OcrInboxController@confirm` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ocr_inbox` |
| `PUT` | `/api/v1/ocr-inbox/{id}/draft` | `ocr-inbox.draft` | `Modules\OcrExtraction\Presentation\Http\Controllers\OcrInboxController@saveDraft` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ocr_inbox` |
| `POST` | `/api/v1/ocr-inbox/{id}/reject` | `ocr-inbox.reject` | `Modules\OcrExtraction\Presentation\Http\Controllers\OcrInboxController@reject` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ocr_inbox` |
| `POST` | `/api/v1/ocr-inbox/{id}/rerun` | `ocr-inbox.rerun` | `Modules\OcrExtraction\Presentation\Http\Controllers\OcrInboxController@rerun` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ocr_inbox` |
| `POST` | `/api/v1/webhooks/inbound-email` | `ocr-inbox.inbound-email` | `Modules\OcrExtraction\Presentation\Http\Controllers\InboundEmailWebhookController` | `api, Illuminate\Routing\Middleware\ThrottleRequests:120,1, Modules\OcrExtraction\Presentation\Http\Middleware\VerifyInboundEmailSignature` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/ocr-inbox`

- **Route Name**: `ocr-inbox.index`
- **Action**: `Modules\OcrExtraction\Presentation\Http\Controllers\OcrInboxController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ocr_inbox`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OcrExtraction\Presentation\Http\Requests\InboxQueryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `status`: `['nullable', Rule::in(array_map(static fn(ExtractionJobStatus $status): string => $status->value, ExtractionJobStatus::inbox()))]`
    - `job_id`: `['nullable', 'uuid']`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($handler->handle(new GetDocumentExtractionReviewWorkbenchQuery($this->tenantId(), $data['job_id'] ?? null, isset($data['status']) ? ExtractionJobStatus::from($data['status']) : null, (int) ($data['page'] ?? 1), (int) ($data['per_page'] ?? 25)))))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/ocr-inbox-downloads/{job}`

- **Route Name**: `ocr-inbox.source`
- **Action**: `Modules\OcrExtraction\Presentation\Http\Controllers\OcrSourceController`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ValidateSignature`

#### Parametri di Route e Query String
- **Route Params**: `job`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($extraction === null)`
  - Branch: `if ($version === null || !Storage::disk($version->disk)->exists($version->path))`
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/ocr-inbox/capture`

- **Route Name**: `ocr-inbox.capture`
- **Action**: `Modules\OcrExtraction\Presentation\Http\Controllers\OcrCaptureController@capture`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ocr_capture`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OcrExtraction\Presentation\Http\Requests\CaptureDocumentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `file`: `['required_without:pages', 'file', 'mimes:jpg,jpeg,png,webp,pdf', 'max:15360']`
    - `pages`: `['required_without:file', 'array', 'min:1', 'max:20']`
    - `pages.*`: `['file', 'mimes:jpg,jpeg,png', 'max:15360']`
    - `document_category`: `['nullable', Rule::enum(DocumentCategory::class)]`
    - `client_reference`: `['nullable', 'string', 'max:120']`
    - `captured_at`: `['nullable', 'date']`
    - `device`: `['nullable', 'string', 'max:120']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\OcrExtraction\Presentation\Http\Resources\ExtractionJobResource`
  - `id`: `$this->id`
  - `dms_document_id`: `$this->dms_document_id`
  - `status`: `$this->status->value`
  - `source_channel`: `$this->source_channel->value`
  - `document_category`: `$this->document_category->value`
  - `extraction_method`: `$this->extraction_method?->value`
  - `ocr_provider_used`: `$this->ocr_provider_used?->value`
  - `overall_confidence_score`: `(float) $this->overall_confidence_score`
  - `llm_tokens_used`: `$this->llm_tokens_used`
  - `vendor_id`: `$this->vendor_id`
  - `failure_reason`: `$this->failure_reason`
  - `confirmed_by_user_id`: `$this->confirmed_by_user_id`
  - `confirmed_at`: `$this->confirmed_at?->toIso8601String()`
  - `resulting_entity_type`: `$this->resulting_entity_type`
  - `resulting_entity_id`: `$this->resulting_entity_id`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/ocr-inbox/configuration`

- **Route Name**: `ocr-inbox.configuration.show`
- **Action**: `Modules\OcrExtraction\Presentation\Http\Controllers\OcrConfigurationController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ocr_settings`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($handler->show($this->tenantId())))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/ocr-inbox/configuration`

- **Route Name**: `ocr-inbox.configuration.update`
- **Action**: `Modules\OcrExtraction\Presentation\Http\Controllers\OcrConfigurationController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ocr_settings`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OcrExtraction\Presentation\Http\Requests\UpdateOcrConfigurationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `primary_provider`: `['required', $providers]`
    - `fallback_provider`: `['nullable', $providers, 'different:primary_provider']`
    - `provider_settings`: `['nullable', 'array']`
    - `provider_settings.*`: `['array']`
    - `provider_settings.*.endpoint`: `['nullable', 'url:http,https', 'max:255']`
    - `provider_settings.*.model`: `['nullable', 'string', 'max:100']`
    - `provider_settings.*.api_key`: `['nullable', 'string', 'max:500']`
    - `provider_settings.*.languages`: `['nullable', 'string', 'max:50', 'regex:/^[a-z+_]+$/']`
    - `auto_confirm_confidence_threshold`: `['nullable', 'numeric', 'min:50', 'max:100']`
    - `auto_confirm_enabled`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($handler->update($this->tenantId(), $data), 'OCR configuration saved'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/ocr-inbox/documents`

- **Route Name**: `ocr-inbox.enqueue`
- **Action**: `Modules\OcrExtraction\Presentation\Http\Controllers\OcrInboxController@enqueue`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ocr_inbox`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OcrExtraction\Presentation\Http\Requests\EnqueueExtractionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `dms_document_id`: `['required', 'uuid', Rule::exists('dms_documents', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')]`
    - `document_category`: `['nullable', Rule::enum(DocumentCategory::class)]`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\OcrExtraction\Presentation\Http\Resources\ExtractionJobResource`
  - `id`: `$this->id`
  - `dms_document_id`: `$this->dms_document_id`
  - `status`: `$this->status->value`
  - `source_channel`: `$this->source_channel->value`
  - `document_category`: `$this->document_category->value`
  - `extraction_method`: `$this->extraction_method?->value`
  - `ocr_provider_used`: `$this->ocr_provider_used?->value`
  - `overall_confidence_score`: `(float) $this->overall_confidence_score`
  - `llm_tokens_used`: `$this->llm_tokens_used`
  - `vendor_id`: `$this->vendor_id`
  - `failure_reason`: `$this->failure_reason`
  - `confirmed_by_user_id`: `$this->confirmed_by_user_id`
  - `confirmed_at`: `$this->confirmed_at?->toIso8601String()`
  - `resulting_entity_type`: `$this->resulting_entity_type`
  - `resulting_entity_id`: `$this->resulting_entity_id`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/ocr-inbox/{id}`

- **Route Name**: `ocr-inbox.show`
- **Action**: `Modules\OcrExtraction\Presentation\Http\Controllers\OcrInboxController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ocr_inbox`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($handler->handle(new GetDocumentExtractionReviewWorkbenchQuery($this->tenantId(), $id))['selected']))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/ocr-inbox/{id}/confirm`

- **Route Name**: `ocr-inbox.confirm`
- **Action**: `Modules\OcrExtraction\Presentation\Http\Controllers\OcrInboxController@confirm`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ocr_inbox`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OcrExtraction\Presentation\Http\Requests\ReviewedDocumentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `category`: `['nullable', Rule::enum(DocumentCategory::class)]`
    - `vendor_id`: `['nullable', 'uuid', $tenantUuid('contacts')]`
    - `header`: `['required', 'array']`
    - `header.number`: `['nullable', 'string', 'max:100']`
    - `header.issue_date`: `['required', 'date']`
    - `header.due_date`: `['nullable', 'date']`
    - `header.currency`: `['required', 'string', 'size:3']`
    - `header.qr_reference`: `['nullable', 'string', 'max:50']`
    - `totals`: `['nullable', 'array']`
    - `totals.net`: `['nullable', 'numeric']`
    - `totals.vat`: `['nullable', 'numeric']`
    - `totals.gross`: `['nullable', 'numeric']`
    - `lines`: `['required', 'array', 'min:1', 'max:500']`
    - `lines.*.description`: `['required', 'string', 'max:500']`
    - `lines.*.quantity`: `['nullable', 'numeric']`
    - `lines.*.unit_price`: `['nullable', 'numeric']`
    - `lines.*.net_amount`: `['nullable', 'numeric']`
    - `lines.*.vat_rate`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `lines.*.gl_account_id`: `['nullable', 'uuid']`
    - `lines.*.vat_code_id`: `['nullable', 'uuid']`
    - `lines.*.cost_center_id`: `['nullable', 'uuid']`
    - `lines.*.purchase_order_line_id`: `['nullable', 'uuid']`
    - `lines.*.rfq_line_id`: `['nullable', 'uuid']`
    - `lines.*.source_line_index`: `['nullable', 'integer', 'min:0']`
    - `purchase_order_ids`: `['nullable', 'array']`
    - `purchase_order_ids.*`: `['uuid']`
    - `goods_receipt_ids`: `['nullable', 'array']`
    - `goods_receipt_ids.*`: `['uuid']`
    - `match_override_reason`: `['nullable', 'string', 'max:500']`
    - `expense_category_id`: `['nullable', 'uuid']`
    - `rfq_id`: `['nullable', 'uuid']`
    - `warehouse_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\OcrExtraction\Presentation\Http\Resources\ExtractionJobResource`
  - `id`: `$this->id`
  - `dms_document_id`: `$this->dms_document_id`
  - `status`: `$this->status->value`
  - `source_channel`: `$this->source_channel->value`
  - `document_category`: `$this->document_category->value`
  - `extraction_method`: `$this->extraction_method?->value`
  - `ocr_provider_used`: `$this->ocr_provider_used?->value`
  - `overall_confidence_score`: `(float) $this->overall_confidence_score`
  - `llm_tokens_used`: `$this->llm_tokens_used`
  - `vendor_id`: `$this->vendor_id`
  - `failure_reason`: `$this->failure_reason`
  - `confirmed_by_user_id`: `$this->confirmed_by_user_id`
  - `confirmed_at`: `$this->confirmed_at?->toIso8601String()`
  - `resulting_entity_type`: `$this->resulting_entity_type`
  - `resulting_entity_id`: `$this->resulting_entity_id`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/ocr-inbox/{id}/draft`

- **Route Name**: `ocr-inbox.draft`
- **Action**: `Modules\OcrExtraction\Presentation\Http\Controllers\OcrInboxController@saveDraft`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ocr_inbox`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OcrExtraction\Presentation\Http\Requests\ReviewedDocumentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `category`: `['nullable', Rule::enum(DocumentCategory::class)]`
    - `vendor_id`: `['nullable', 'uuid', $tenantUuid('contacts')]`
    - `header`: `['required', 'array']`
    - `header.number`: `['nullable', 'string', 'max:100']`
    - `header.issue_date`: `['required', 'date']`
    - `header.due_date`: `['nullable', 'date']`
    - `header.currency`: `['required', 'string', 'size:3']`
    - `header.qr_reference`: `['nullable', 'string', 'max:50']`
    - `totals`: `['nullable', 'array']`
    - `totals.net`: `['nullable', 'numeric']`
    - `totals.vat`: `['nullable', 'numeric']`
    - `totals.gross`: `['nullable', 'numeric']`
    - `lines`: `['required', 'array', 'min:1', 'max:500']`
    - `lines.*.description`: `['required', 'string', 'max:500']`
    - `lines.*.quantity`: `['nullable', 'numeric']`
    - `lines.*.unit_price`: `['nullable', 'numeric']`
    - `lines.*.net_amount`: `['nullable', 'numeric']`
    - `lines.*.vat_rate`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `lines.*.gl_account_id`: `['nullable', 'uuid']`
    - `lines.*.vat_code_id`: `['nullable', 'uuid']`
    - `lines.*.cost_center_id`: `['nullable', 'uuid']`
    - `lines.*.purchase_order_line_id`: `['nullable', 'uuid']`
    - `lines.*.rfq_line_id`: `['nullable', 'uuid']`
    - `lines.*.source_line_index`: `['nullable', 'integer', 'min:0']`
    - `purchase_order_ids`: `['nullable', 'array']`
    - `purchase_order_ids.*`: `['uuid']`
    - `goods_receipt_ids`: `['nullable', 'array']`
    - `goods_receipt_ids.*`: `['uuid']`
    - `match_override_reason`: `['nullable', 'string', 'max:500']`
    - `expense_category_id`: `['nullable', 'uuid']`
    - `rfq_id`: `['nullable', 'uuid']`
    - `warehouse_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\OcrExtraction\Presentation\Http\Resources\ExtractionJobResource`
  - `id`: `$this->id`
  - `dms_document_id`: `$this->dms_document_id`
  - `status`: `$this->status->value`
  - `source_channel`: `$this->source_channel->value`
  - `document_category`: `$this->document_category->value`
  - `extraction_method`: `$this->extraction_method?->value`
  - `ocr_provider_used`: `$this->ocr_provider_used?->value`
  - `overall_confidence_score`: `(float) $this->overall_confidence_score`
  - `llm_tokens_used`: `$this->llm_tokens_used`
  - `vendor_id`: `$this->vendor_id`
  - `failure_reason`: `$this->failure_reason`
  - `confirmed_by_user_id`: `$this->confirmed_by_user_id`
  - `confirmed_at`: `$this->confirmed_at?->toIso8601String()`
  - `resulting_entity_type`: `$this->resulting_entity_type`
  - `resulting_entity_id`: `$this->resulting_entity_id`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/ocr-inbox/{id}/reject`

- **Route Name**: `ocr-inbox.reject`
- **Action**: `Modules\OcrExtraction\Presentation\Http\Controllers\OcrInboxController@reject`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ocr_inbox`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OcrExtraction\Presentation\Http\Requests\RejectExtractionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['required', 'string', 'max:500']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\OcrExtraction\Presentation\Http\Resources\ExtractionJobResource`
  - `id`: `$this->id`
  - `dms_document_id`: `$this->dms_document_id`
  - `status`: `$this->status->value`
  - `source_channel`: `$this->source_channel->value`
  - `document_category`: `$this->document_category->value`
  - `extraction_method`: `$this->extraction_method?->value`
  - `ocr_provider_used`: `$this->ocr_provider_used?->value`
  - `overall_confidence_score`: `(float) $this->overall_confidence_score`
  - `llm_tokens_used`: `$this->llm_tokens_used`
  - `vendor_id`: `$this->vendor_id`
  - `failure_reason`: `$this->failure_reason`
  - `confirmed_by_user_id`: `$this->confirmed_by_user_id`
  - `confirmed_at`: `$this->confirmed_at?->toIso8601String()`
  - `resulting_entity_type`: `$this->resulting_entity_type`
  - `resulting_entity_id`: `$this->resulting_entity_id`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/ocr-inbox/{id}/rerun`

- **Route Name**: `ocr-inbox.rerun`
- **Action**: `Modules\OcrExtraction\Presentation\Http\Controllers\OcrInboxController@rerun`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ocr_inbox`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OcrExtraction\Presentation\Http\Requests\RerunExtractionRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\OcrExtraction\Presentation\Http\Resources\ExtractionJobResource`
  - `id`: `$this->id`
  - `dms_document_id`: `$this->dms_document_id`
  - `status`: `$this->status->value`
  - `source_channel`: `$this->source_channel->value`
  - `document_category`: `$this->document_category->value`
  - `extraction_method`: `$this->extraction_method?->value`
  - `ocr_provider_used`: `$this->ocr_provider_used?->value`
  - `overall_confidence_score`: `(float) $this->overall_confidence_score`
  - `llm_tokens_used`: `$this->llm_tokens_used`
  - `vendor_id`: `$this->vendor_id`
  - `failure_reason`: `$this->failure_reason`
  - `confirmed_by_user_id`: `$this->confirmed_by_user_id`
  - `confirmed_at`: `$this->confirmed_at?->toIso8601String()`
  - `resulting_entity_type`: `$this->resulting_entity_type`
  - `resulting_entity_id`: `$this->resulting_entity_id`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/webhooks/inbound-email`

- **Route Name**: `ocr-inbox.inbound-email`
- **Action**: `Modules\OcrExtraction\Presentation\Http\Controllers\InboundEmailWebhookController`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:120,1`, `Modules\OcrExtraction\Presentation\Http\Middleware\VerifyInboundEmailSignature`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OcrExtraction\Presentation\Http\Requests\InboundEmailRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `to`: `['required', 'string', 'max:255']`
    - `from`: `['nullable', 'string', 'max:255']`
    - `subject`: `['nullable', 'string', 'max:500']`
    - `message_id`: `['required', 'string', 'max:255']`
    - `attachments`: `['required', 'array', 'min:1', 'max:20']`
    - `attachments.*.filename`: `['required', 'string', 'max:255']`
    - `attachments.*.content_type`: `['nullable', 'string', 'max:100']`
    - `attachments.*.content_base64`: `['required', 'string']`

#### Response Schema (Status: 200, 422)
- **Inline Response**: `successResponse(['accepted' => count($jobs), 'job_ids' => $jobs, 'skipped' => $skipped], 'Attachments queued', Response::HTTP_ACCEPTED)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!is_string($tenantId))`
  - Branch: `if ($bytes === false || $bytes === '' || strlen($bytes) > (int) config('ocr_extraction.inbound_max_attachment_bytes'))`
  - Branch: `if (!in_array($mime, ['application/pdf', 'application/xml', 'text/xml', 'image/png', 'image/jpeg', 'image/webp'], true))`
  - Branch: `if ($path === false)`
  - Branch: `catch (OcrExtractionException)`
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

