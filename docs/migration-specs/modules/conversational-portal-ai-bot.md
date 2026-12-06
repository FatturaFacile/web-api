# Modulo: CONVERSATIONAL PORTAL AI BOT

Totale endpoint: **46**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/chatbot/files/invoices/{invoice}` | `portal-chatbot.files.invoice` | `Modules\ConversationalPortalAiBot\Http\Controllers\ChatFileController@invoice` | `api, Illuminate\Routing\Middleware\ValidateSignature, Illuminate\Routing\Middleware\ThrottleRequests:30,1` |
| `POST` | `/api/v1/chatbot/public/{publicKey}/sessions` | `portal-chatbot.public.sessions.start` | `Modules\ConversationalPortalAiBot\Http\Controllers\PortalChatController@start` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\ConversationalPortalAiBot\Http\Middleware\ResolveChatbotPublicKey:web` |
| `POST` | `/api/v1/chatbot/public/{publicKey}/sessions/{id}/cards/invoice-download` | `portal-chatbot.public.cards.invoice-download` | `Modules\ConversationalPortalAiBot\Http\Controllers\PortalChatController@invoiceDownload` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\ConversationalPortalAiBot\Http\Middleware\ResolveChatbotPublicKey:web` |
| `POST` | `/api/v1/chatbot/public/{publicKey}/sessions/{id}/cards/payment-intent` | `portal-chatbot.public.cards.payment-intent` | `Modules\ConversationalPortalAiBot\Http\Controllers\PortalChatController@paymentIntent` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\ConversationalPortalAiBot\Http\Middleware\ResolveChatbotPublicKey:web` |
| `POST` | `/api/v1/chatbot/public/{publicKey}/sessions/{id}/handoff` | `portal-chatbot.public.sessions.handoff` | `Modules\ConversationalPortalAiBot\Http\Controllers\PortalChatController@handoff` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\ConversationalPortalAiBot\Http\Middleware\ResolveChatbotPublicKey:web` |
| `GET|HEAD` | `/api/v1/chatbot/public/{publicKey}/sessions/{id}/messages` | `portal-chatbot.public.sessions.messages` | `Modules\ConversationalPortalAiBot\Http\Controllers\PortalChatController@messages` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\ConversationalPortalAiBot\Http\Middleware\ResolveChatbotPublicKey:web` |
| `POST` | `/api/v1/chatbot/public/{publicKey}/sessions/{id}/messages` | `portal-chatbot.public.sessions.send` | `Modules\ConversationalPortalAiBot\Http\Controllers\PortalChatController@send` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\ConversationalPortalAiBot\Http\Middleware\ResolveChatbotPublicKey:web` |
| `POST` | `/api/v1/chatbot/public/{publicKey}/sessions/{id}/rating` | `portal-chatbot.public.sessions.rating` | `Modules\ConversationalPortalAiBot\Http\Controllers\PortalChatController@rate` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\ConversationalPortalAiBot\Http\Middleware\ResolveChatbotPublicKey:web` |
| `GET|HEAD` | `/api/v1/chatbot/public/{publicKey}/widget-config` | `portal-chatbot.public.config` | `Modules\ConversationalPortalAiBot\Http\Controllers\PortalChatController@widgetConfig` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\ConversationalPortalAiBot\Http\Middleware\ResolveChatbotPublicKey:web` |
| `POST` | `/api/v1/chatbot/webhooks/telegram/{publicKey}` | `portal-chatbot.webhooks.telegram` | `Modules\ConversationalPortalAiBot\Http\Controllers\WebhookController@telegram` | `api, Illuminate\Routing\Middleware\ThrottleRequests:240,1, Modules\ConversationalPortalAiBot\Http\Middleware\ResolveChatbotPublicKey:telegram` |
| `GET|HEAD` | `/api/v1/chatbot/webhooks/whatsapp/{publicKey}` | `portal-chatbot.webhooks.whatsapp.verify` | `Modules\ConversationalPortalAiBot\Http\Controllers\WebhookController@whatsappVerify` | `api, Illuminate\Routing\Middleware\ThrottleRequests:240,1, Modules\ConversationalPortalAiBot\Http\Middleware\ResolveChatbotPublicKey:whatsapp` |
| `POST` | `/api/v1/chatbot/webhooks/whatsapp/{publicKey}` | `portal-chatbot.webhooks.whatsapp` | `Modules\ConversationalPortalAiBot\Http\Controllers\WebhookController@whatsapp` | `api, Illuminate\Routing\Middleware\ThrottleRequests:240,1, Modules\ConversationalPortalAiBot\Http\Middleware\ResolveChatbotPublicKey:whatsapp` |
| `GET|HEAD` | `/api/v1/portal-chatbot/channels` | `portal-chatbot.channels.index` | `Modules\ConversationalPortalAiBot\Http\Controllers\ChannelConfigController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:portal_chatbot` |
| `POST` | `/api/v1/portal-chatbot/channels` | `portal-chatbot.channels.store` | `Modules\ConversationalPortalAiBot\Http\Controllers\ChannelConfigController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:portal_chatbot` |
| `GET|HEAD` | `/api/v1/portal-chatbot/channels/{id}` | `portal-chatbot.channels.show` | `Modules\ConversationalPortalAiBot\Http\Controllers\ChannelConfigController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:portal_chatbot` |
| `PUT` | `/api/v1/portal-chatbot/channels/{id}` | `portal-chatbot.channels.update` | `Modules\ConversationalPortalAiBot\Http\Controllers\ChannelConfigController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:portal_chatbot` |
| `DELETE` | `/api/v1/portal-chatbot/channels/{id}` | `portal-chatbot.channels.destroy` | `Modules\ConversationalPortalAiBot\Http\Controllers\ChannelConfigController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:portal_chatbot` |
| `POST` | `/api/v1/portal-chatbot/channels/{id}/rotate-key` | `portal-chatbot.channels.rotate-key` | `Modules\ConversationalPortalAiBot\Http\Controllers\ChannelConfigController@rotateKey` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:portal_chatbot` |
| `GET|HEAD` | `/api/v1/portal-chatbot/handoffs` | `portal-chatbot.handoffs.index` | `Modules\ConversationalPortalAiBot\Http\Controllers\HandoffConsoleController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:portal_chatbot` |
| `GET|HEAD` | `/api/v1/portal-chatbot/handoffs/{id}` | `portal-chatbot.handoffs.show` | `Modules\ConversationalPortalAiBot\Http\Controllers\HandoffConsoleController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:portal_chatbot` |
| `POST` | `/api/v1/portal-chatbot/handoffs/{id}/claim` | `portal-chatbot.handoffs.claim` | `Modules\ConversationalPortalAiBot\Http\Controllers\HandoffConsoleController@claim` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:portal_chatbot` |
| `GET|HEAD` | `/api/v1/portal-chatbot/handoffs/{id}/messages` | `portal-chatbot.handoffs.messages` | `Modules\ConversationalPortalAiBot\Http\Controllers\HandoffConsoleController@messages` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:portal_chatbot` |
| `POST` | `/api/v1/portal-chatbot/handoffs/{id}/reply` | `portal-chatbot.handoffs.reply` | `Modules\ConversationalPortalAiBot\Http\Controllers\HandoffConsoleController@reply` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:portal_chatbot` |
| `POST` | `/api/v1/portal-chatbot/handoffs/{id}/resolve` | `portal-chatbot.handoffs.resolve` | `Modules\ConversationalPortalAiBot\Http\Controllers\HandoffConsoleController@resolve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:portal_chatbot` |
| `GET|HEAD` | `/api/v1/portal-chatbot/knowledge/documents` | `portal-chatbot.knowledge.index` | `Modules\ConversationalPortalAiBot\Http\Controllers\KnowledgeController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:portal_chatbot` |
| `POST` | `/api/v1/portal-chatbot/knowledge/documents` | `portal-chatbot.knowledge.store` | `Modules\ConversationalPortalAiBot\Http\Controllers\KnowledgeController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:portal_chatbot` |
| `DELETE` | `/api/v1/portal-chatbot/knowledge/documents/{sourceType}/{sourceId}` | `portal-chatbot.knowledge.destroy` | `Modules\ConversationalPortalAiBot\Http\Controllers\KnowledgeController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:portal_chatbot` |
| `POST` | `/api/v1/portal-chatbot/knowledge/reindex` | `portal-chatbot.knowledge.reindex` | `Modules\ConversationalPortalAiBot\Http\Controllers\KnowledgeController@reindex` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:portal_chatbot` |
| `GET|HEAD` | `/api/v1/portal-chatbot/knowledge/status` | `portal-chatbot.knowledge.status` | `Modules\ConversationalPortalAiBot\Http\Controllers\KnowledgeController@status` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:portal_chatbot` |
| `GET|HEAD` | `/api/v1/portal-chatbot/options` | `portal-chatbot.options` | `Modules\ConversationalPortalAiBot\Http\Controllers\ChannelConfigController@options` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:portal_chatbot` |
| `POST` | `/api/v1/portal/chatbot/sessions` | `portal-chatbot.portal.sessions.start` | `Modules\ConversationalPortalAiBot\Http\Controllers\PortalChatController@start` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:120,1, App\Http\Middleware\EnsurePortalSession` |
| `POST` | `/api/v1/portal/chatbot/sessions/{id}/cards/invoice-download` | `portal-chatbot.portal.cards.invoice-download` | `Modules\ConversationalPortalAiBot\Http\Controllers\PortalChatController@invoiceDownload` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:120,1, App\Http\Middleware\EnsurePortalSession` |
| `POST` | `/api/v1/portal/chatbot/sessions/{id}/cards/payment-intent` | `portal-chatbot.portal.cards.payment-intent` | `Modules\ConversationalPortalAiBot\Http\Controllers\PortalChatController@paymentIntent` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:120,1, App\Http\Middleware\EnsurePortalSession` |
| `POST` | `/api/v1/portal/chatbot/sessions/{id}/handoff` | `portal-chatbot.portal.sessions.handoff` | `Modules\ConversationalPortalAiBot\Http\Controllers\PortalChatController@handoff` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:120,1, App\Http\Middleware\EnsurePortalSession` |
| `GET|HEAD` | `/api/v1/portal/chatbot/sessions/{id}/messages` | `portal-chatbot.portal.sessions.messages` | `Modules\ConversationalPortalAiBot\Http\Controllers\PortalChatController@messages` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:120,1, App\Http\Middleware\EnsurePortalSession` |
| `POST` | `/api/v1/portal/chatbot/sessions/{id}/messages` | `portal-chatbot.portal.sessions.send` | `Modules\ConversationalPortalAiBot\Http\Controllers\PortalChatController@send` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:120,1, App\Http\Middleware\EnsurePortalSession` |
| `POST` | `/api/v1/portal/chatbot/sessions/{id}/rating` | `portal-chatbot.portal.sessions.rating` | `Modules\ConversationalPortalAiBot\Http\Controllers\PortalChatController@rate` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:120,1, App\Http\Middleware\EnsurePortalSession` |
| `GET|HEAD` | `/api/v1/portal/chatbot/widget-config` | `portal-chatbot.portal.config` | `Modules\ConversationalPortalAiBot\Http\Controllers\PortalChatController@widgetConfig` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:120,1, App\Http\Middleware\EnsurePortalSession` |
| `POST` | `/api/v1/supplier-self-service/chatbot/sessions` | `portal-chatbot.supplier.sessions.start` | `Modules\ConversationalPortalAiBot\Http\Controllers\PortalChatController@start` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:120,1, Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal` |
| `POST` | `/api/v1/supplier-self-service/chatbot/sessions/{id}/cards/invoice-download` | `portal-chatbot.supplier.cards.invoice-download` | `Modules\ConversationalPortalAiBot\Http\Controllers\PortalChatController@invoiceDownload` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:120,1, Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal` |
| `POST` | `/api/v1/supplier-self-service/chatbot/sessions/{id}/cards/payment-intent` | `portal-chatbot.supplier.cards.payment-intent` | `Modules\ConversationalPortalAiBot\Http\Controllers\PortalChatController@paymentIntent` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:120,1, Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal` |
| `POST` | `/api/v1/supplier-self-service/chatbot/sessions/{id}/handoff` | `portal-chatbot.supplier.sessions.handoff` | `Modules\ConversationalPortalAiBot\Http\Controllers\PortalChatController@handoff` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:120,1, Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal` |
| `GET|HEAD` | `/api/v1/supplier-self-service/chatbot/sessions/{id}/messages` | `portal-chatbot.supplier.sessions.messages` | `Modules\ConversationalPortalAiBot\Http\Controllers\PortalChatController@messages` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:120,1, Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal` |
| `POST` | `/api/v1/supplier-self-service/chatbot/sessions/{id}/messages` | `portal-chatbot.supplier.sessions.send` | `Modules\ConversationalPortalAiBot\Http\Controllers\PortalChatController@send` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:120,1, Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal` |
| `POST` | `/api/v1/supplier-self-service/chatbot/sessions/{id}/rating` | `portal-chatbot.supplier.sessions.rating` | `Modules\ConversationalPortalAiBot\Http\Controllers\PortalChatController@rate` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:120,1, Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal` |
| `GET|HEAD` | `/api/v1/supplier-self-service/chatbot/widget-config` | `portal-chatbot.supplier.config` | `Modules\ConversationalPortalAiBot\Http\Controllers\PortalChatController@widgetConfig` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:120,1, Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/chatbot/files/invoices/{invoice}`

- **Route Name**: `portal-chatbot.files.invoice`
- **Action**: `Modules\ConversationalPortalAiBot\Http\Controllers\ChatFileController@invoice`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ValidateSignature`, `Illuminate\Routing\Middleware\ThrottleRequests:30,1`

#### Parametri di Route e Query String
- **Route Params**: `invoice`
- **Query/Input Estratti**:
  - `t`
  - `a`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenants->setTenant()`, `$this->pdf->render()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/chatbot/public/{publicKey}/sessions`

- **Route Name**: `portal-chatbot.public.sessions.start`
- **Action**: `Modules\ConversationalPortalAiBot\Http\Controllers\PortalChatController@start`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\ConversationalPortalAiBot\Http\Middleware\ResolveChatbotPublicKey:web`

#### Parametri di Route e Query String
- **Route Params**: `publicKey`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ConversationalPortalAiBot\Http\Requests\StartSessionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `locale`: `['nullable', 'string', Rule::in(ChatLocales::SUPPORTED)]`

#### Response Schema (Status: 201, 404, 422)
- **JsonResource**: `Modules\ConversationalPortalAiBot\Http\Resources\MessageResource`
  - `id`: `(string) $this->getKey()`
  - `sequence`: `$this->sequence`
  - `sender_type`: `$this->sender_type`
  - `content`: `$this->sanitized_content`
  - `locale`: `$this->locale`
  - `cards`: `$this->cards ?? []`
  - `citations`: `$this->citations ?? []`
  - `guardrail_status`: `$this->guardrail_status`
  - `created_at`: `$this->created_at?->toIso8601String()`
- **JsonResource**: `Modules\ConversationalPortalAiBot\Http\Resources\SessionResource`
  - `id`: `(string) $this->getKey()`
  - `channel`: `$this->channel`
  - `party_role`: `$this->party_role`
  - `locale`: `$this->locale`
  - `status`: `$this->status`
  - `sentiment_score`: `$this->sentiment_score`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `last_activity_at`: `$this->last_activity_at?->toIso8601String()`
  - `rating`: `$this->rating`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->sessions->start()`, `$this->resolver->channel()`, `$this->sessions->messagesAfter()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/chatbot/public/{publicKey}/sessions/{id}/cards/invoice-download`

- **Route Name**: `portal-chatbot.public.cards.invoice-download`
- **Action**: `Modules\ConversationalPortalAiBot\Http\Controllers\PortalChatController@invoiceDownload`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\ConversationalPortalAiBot\Http\Middleware\ResolveChatbotPublicKey:web`

#### Parametri di Route e Query String
- **Route Params**: `publicKey`, `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ConversationalPortalAiBot\Http\Requests\InvoiceCardRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `invoice_id`: `['required', 'uuid']`
    - `payment_method`: `['nullable', 'string', Rule::in(CardActionService::METHODS)]`

#### Response Schema (Status: 200, 404, 422)
- **Inline Response**: `successResponse($this->cards->downloadLink($actor, (string) $request->validated('invoice_id')), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->sessions->findForActor()`, `$this->cards->downloadLink()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/chatbot/public/{publicKey}/sessions/{id}/cards/payment-intent`

- **Route Name**: `portal-chatbot.public.cards.payment-intent`
- **Action**: `Modules\ConversationalPortalAiBot\Http\Controllers\PortalChatController@paymentIntent`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\ConversationalPortalAiBot\Http\Middleware\ResolveChatbotPublicKey:web`

#### Parametri di Route e Query String
- **Route Params**: `publicKey`, `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ConversationalPortalAiBot\Http\Requests\InvoiceCardRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `invoice_id`: `['required', 'uuid']`
    - `payment_method`: `['nullable', 'string', Rule::in(CardActionService::METHODS)]`

#### Response Schema (Status: 201, 404, 422)
- **Inline Response**: `createdResponse($payment, $this->message('payment_started'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->sessions->findForActor()`, `$this->cards->startPayment()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/chatbot/public/{publicKey}/sessions/{id}/handoff`

- **Route Name**: `portal-chatbot.public.sessions.handoff`
- **Action**: `Modules\ConversationalPortalAiBot\Http\Controllers\PortalChatController@handoff`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\ConversationalPortalAiBot\Http\Middleware\ResolveChatbotPublicKey:web`

#### Parametri di Route e Query String
- **Route Params**: `publicKey`, `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **Inline Response**: `successResponse($this->payload($session, $this->sessions->messagesAfter($session, $before)), $this->message('handoff_requested'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->sessions->findForActor()`, `$this->handoffs->open()`, `$this->sessions->messagesAfter()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($session->status !== SessionStatus::Closed->value)`
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/chatbot/public/{publicKey}/sessions/{id}/messages`

- **Route Name**: `portal-chatbot.public.sessions.messages`
- **Action**: `Modules\ConversationalPortalAiBot\Http\Controllers\PortalChatController@messages`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\ConversationalPortalAiBot\Http\Middleware\ResolveChatbotPublicKey:web`

#### Parametri di Route e Query String
- **Route Params**: `publicKey`, `id`
- **Query/Input Estratti**:
  - `after` (default: `0`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **Inline Response**: `successResponse($this->payload($session, $this->sessions->messagesAfter($session, max(0, (int) $request->query('after', 0)))), $this->message('listed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->sessions->findForActor()`, `$this->sessions->messagesAfter()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/chatbot/public/{publicKey}/sessions/{id}/messages`

- **Route Name**: `portal-chatbot.public.sessions.send`
- **Action**: `Modules\ConversationalPortalAiBot\Http\Controllers\PortalChatController@send`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\ConversationalPortalAiBot\Http\Middleware\ResolveChatbotPublicKey:web`

#### Parametri di Route e Query String
- **Route Params**: `publicKey`, `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ConversationalPortalAiBot\Http\Requests\SendMessageRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `message`: `['required', 'string', 'min:1', 'max:4000']`

#### Response Schema (Status: 200, 404, 409, 422)
- **Inline Response**: `successResponse($this->payload($session, $this->sessions->messagesAfter($session, $before)), $this->message('message_sent'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->sessions->findForActor()`, `$this->limiter->hit()`, `$this->resolver->explicitLocale()`, `$this->sessions->pinLocale()`, `$this->orchestrator->handle()`, `$this->sessions->messagesAfter()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (in_array($session->status, [SessionStatus::Closed->value, SessionStatus::Resolved->value], true))`
  - Branch: `if ($explicit !== null && $explicit !== $session->locale)`
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/chatbot/public/{publicKey}/sessions/{id}/rating`

- **Route Name**: `portal-chatbot.public.sessions.rating`
- **Action**: `Modules\ConversationalPortalAiBot\Http\Controllers\PortalChatController@rate`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\ConversationalPortalAiBot\Http\Middleware\ResolveChatbotPublicKey:web`

#### Parametri di Route e Query String
- **Route Params**: `publicKey`, `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ConversationalPortalAiBot\Http\Requests\RateSessionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `rating`: `['required', 'integer', 'between:1,5']`
    - `comment`: `['nullable', 'string', 'max:1000']`

#### Response Schema (Status: 200, 404, 422)
- **JsonResource**: `Modules\ConversationalPortalAiBot\Http\Resources\SessionResource`
  - `id`: `(string) $this->getKey()`
  - `channel`: `$this->channel`
  - `party_role`: `$this->party_role`
  - `locale`: `$this->locale`
  - `status`: `$this->status`
  - `sentiment_score`: `$this->sentiment_score`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `last_activity_at`: `$this->last_activity_at?->toIso8601String()`
  - `rating`: `$this->rating`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->sessions->findForActor()`, `$this->sessions->rate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/chatbot/public/{publicKey}/widget-config`

- **Route Name**: `portal-chatbot.public.config`
- **Action**: `Modules\ConversationalPortalAiBot\Http\Controllers\PortalChatController@widgetConfig`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\ConversationalPortalAiBot\Http\Middleware\ResolveChatbotPublicKey:web`

#### Parametri di Route e Query String
- **Route Params**: `publicKey`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **JsonResource**: `Modules\ConversationalPortalAiBot\Http\Resources\WidgetConfigResource`
  - `channel`: `$this->channel`
  - `enabled_locales`: `$this->enabled_locales`
  - `default_locale`: `$this->default_locale`
  - `persona`: `array_intersect_key((array) $this->persona, array_flip(['name', 'tone']))`
  - `widget_appearance`: `$this->widget_appearance ?? []`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->resolver->channel()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/chatbot/webhooks/telegram/{publicKey}`

- **Route Name**: `portal-chatbot.webhooks.telegram`
- **Action**: `Modules\ConversationalPortalAiBot\Http\Controllers\WebhookController@telegram`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:240,1`, `Modules\ConversationalPortalAiBot\Http\Middleware\ResolveChatbotPublicKey:telegram`

#### Parametri di Route e Query String
- **Route Params**: `publicKey`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 403, 404)
- **Inline Response**: `response()->json(['ok' => true])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->omnichannel->receive()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($chat !== null && is_string($text) && $text !== '')`
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/chatbot/webhooks/whatsapp/{publicKey}`

- **Route Name**: `portal-chatbot.webhooks.whatsapp.verify`
- **Action**: `Modules\ConversationalPortalAiBot\Http\Controllers\WebhookController@whatsappVerify`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:240,1`, `Modules\ConversationalPortalAiBot\Http\Middleware\ResolveChatbotPublicKey:whatsapp`

#### Parametri di Route e Query String
- **Route Params**: `publicKey`
- **Query/Input Estratti**:
  - `hub_mode`
  - `hub_verify_token`
  - `hub_challenge`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/chatbot/webhooks/whatsapp/{publicKey}`

- **Route Name**: `portal-chatbot.webhooks.whatsapp`
- **Action**: `Modules\ConversationalPortalAiBot\Http\Controllers\WebhookController@whatsapp`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:240,1`, `Modules\ConversationalPortalAiBot\Http\Middleware\ResolveChatbotPublicKey:whatsapp`

#### Parametri di Route e Query String
- **Route Params**: `publicKey`
- **Query/Input Estratti**:
  - `entry` (default: `[]`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 403, 404)
- **Inline Response**: `response()->json(['ok' => true])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->omnichannel->receive()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (is_string($from) && is_string($body) && $body !== '')`
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/portal-chatbot/channels`

- **Route Name**: `portal-chatbot.channels.index`
- **Action**: `Modules\ConversationalPortalAiBot\Http\Controllers\ChannelConfigController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:portal_chatbot`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\ConversationalPortalAiBot\Http\Resources\ChannelConfigResource`
  - `id`: `(string) $this->getKey()`
  - `name`: `$this->name`
  - `channel`: `$this->channel`
  - `public_key`: `$this->public_key`
  - `is_enabled`: `$this->is_enabled`
  - `enabled_locales`: `$this->enabled_locales`
  - `default_locale`: `$this->default_locale`
  - `persona`: `$this->persona ?? []`
  - `business_hours`: `$this->business_hours ?? []`
  - `handoff_sentiment_threshold`: `$this->handoff_sentiment_threshold`
  - `max_fallback_turns`: `$this->max_fallback_turns`
  - `human_request_triggers`: `$this->human_request_triggers ?? []`
  - `rate_limit_per_minute`: `$this->rate_limit_per_minute`
  - `allowed_tools`: `$this->allowed_tools ?? []`
  - `widget_appearance`: `$this->widget_appearance ?? []`
  - `has_credentials`: `!empty($this->credentials)`
  - `has_webhook_secret`: `$this->webhook_secret !== null`
  - `webhook_path`: `in_array($this->channel, ['whatsapp', 'telegram'], true) ? '/api/v1/chatbot/webhooks/' . $this->channel . '/' . $this->public_key : null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/portal-chatbot/channels`

- **Route Name**: `portal-chatbot.channels.store`
- **Action**: `Modules\ConversationalPortalAiBot\Http\Controllers\ChannelConfigController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:portal_chatbot`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ConversationalPortalAiBot\Http\Requests\SaveChannelConfigRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `[$required, 'string', 'max:120']`
    - `channel`: `[$required, Rule::enum(ChannelType::class)]`
    - `is_enabled`: `['sometimes', 'boolean']`
    - `enabled_locales`: `[$required, 'array', 'min:1']`
    - `enabled_locales.*`: `['string', Rule::in(ChatLocales::SUPPORTED)]`
    - `default_locale`: `[$required, 'string', Rule::in(ChatLocales::SUPPORTED)]`
    - `persona`: `['nullable', 'array']`
    - `persona.name`: `['nullable', 'string', 'max:60']`
    - `persona.tone`: `['nullable', 'string', Rule::in(['professional', 'friendly', 'formal'])]`
    - `business_hours`: `['nullable', 'array']`
    - `business_hours.timezone`: `['nullable', 'timezone']`
    - `business_hours.windows`: `['nullable', 'array', 'max:14']`
    - `business_hours.windows.*.days`: `['required_with:business_hours.windows', 'array']`
    - `business_hours.windows.*.days.*`: `['integer', 'between:1,7']`
    - `business_hours.windows.*.from`: `['required_with:business_hours.windows', 'date_format:H:i']`
    - `business_hours.windows.*.to`: `['required_with:business_hours.windows', 'date_format:H:i']`
    - `handoff_sentiment_threshold`: `['sometimes', 'numeric', 'between:-1,0.5']`
    - `max_fallback_turns`: `['sometimes', 'integer', 'between:1,10']`
    - `human_request_triggers`: `['nullable', 'array', 'max:50']`
    - `human_request_triggers.*`: `['string', 'max:80']`
    - `rate_limit_per_minute`: `['sometimes', 'integer', 'between:1,120']`
    - `allowed_tools`: `['nullable', 'array']`
    - `allowed_tools.*`: `['array']`
    - `allowed_tools.*.*`: `['string', 'max:80']`
    - `widget_appearance`: `['nullable', 'array']`
    - `widget_appearance.primary_color`: `['nullable', 'regex:/^#[0-9a-fA-F]{6}$/']`
    - `widget_appearance.position`: `['nullable', Rule::in(['bottom-right', 'bottom-left'])]`
    - `widget_appearance.launcher_label`: `['nullable', 'string', 'max:60']`
    - `credentials`: `['nullable', 'array']`
    - `credentials.bot_token`: `['nullable', 'string', 'max:200']`
    - `credentials.phone_number_id`: `['nullable', 'string', 'max:60']`
    - `credentials.access_token`: `['nullable', 'string', 'max:500']`
    - `credentials.app_secret`: `['nullable', 'string', 'max:200']`
    - `webhook_secret`: `['nullable', 'string', 'min:16', 'max:100']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\ConversationalPortalAiBot\Http\Resources\ChannelConfigResource`
  - `id`: `(string) $this->getKey()`
  - `name`: `$this->name`
  - `channel`: `$this->channel`
  - `public_key`: `$this->public_key`
  - `is_enabled`: `$this->is_enabled`
  - `enabled_locales`: `$this->enabled_locales`
  - `default_locale`: `$this->default_locale`
  - `persona`: `$this->persona ?? []`
  - `business_hours`: `$this->business_hours ?? []`
  - `handoff_sentiment_threshold`: `$this->handoff_sentiment_threshold`
  - `max_fallback_turns`: `$this->max_fallback_turns`
  - `human_request_triggers`: `$this->human_request_triggers ?? []`
  - `rate_limit_per_minute`: `$this->rate_limit_per_minute`
  - `allowed_tools`: `$this->allowed_tools ?? []`
  - `widget_appearance`: `$this->widget_appearance ?? []`
  - `has_credentials`: `!empty($this->credentials)`
  - `has_webhook_secret`: `$this->webhook_secret !== null`
  - `webhook_path`: `in_array($this->channel, ['whatsapp', 'telegram'], true) ? '/api/v1/chatbot/webhooks/' . $this->channel . '/' . $this->public_key : null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/portal-chatbot/channels/{id}`

- **Route Name**: `portal-chatbot.channels.show`
- **Action**: `Modules\ConversationalPortalAiBot\Http\Controllers\ChannelConfigController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:portal_chatbot`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ConversationalPortalAiBot\Http\Resources\ChannelConfigResource`
  - `id`: `(string) $this->getKey()`
  - `name`: `$this->name`
  - `channel`: `$this->channel`
  - `public_key`: `$this->public_key`
  - `is_enabled`: `$this->is_enabled`
  - `enabled_locales`: `$this->enabled_locales`
  - `default_locale`: `$this->default_locale`
  - `persona`: `$this->persona ?? []`
  - `business_hours`: `$this->business_hours ?? []`
  - `handoff_sentiment_threshold`: `$this->handoff_sentiment_threshold`
  - `max_fallback_turns`: `$this->max_fallback_turns`
  - `human_request_triggers`: `$this->human_request_triggers ?? []`
  - `rate_limit_per_minute`: `$this->rate_limit_per_minute`
  - `allowed_tools`: `$this->allowed_tools ?? []`
  - `widget_appearance`: `$this->widget_appearance ?? []`
  - `has_credentials`: `!empty($this->credentials)`
  - `has_webhook_secret`: `$this->webhook_secret !== null`
  - `webhook_path`: `in_array($this->channel, ['whatsapp', 'telegram'], true) ? '/api/v1/chatbot/webhooks/' . $this->channel . '/' . $this->public_key : null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/portal-chatbot/channels/{id}`

- **Route Name**: `portal-chatbot.channels.update`
- **Action**: `Modules\ConversationalPortalAiBot\Http\Controllers\ChannelConfigController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:portal_chatbot`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ConversationalPortalAiBot\Http\Requests\SaveChannelConfigRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `[$required, 'string', 'max:120']`
    - `channel`: `[$required, Rule::enum(ChannelType::class)]`
    - `is_enabled`: `['sometimes', 'boolean']`
    - `enabled_locales`: `[$required, 'array', 'min:1']`
    - `enabled_locales.*`: `['string', Rule::in(ChatLocales::SUPPORTED)]`
    - `default_locale`: `[$required, 'string', Rule::in(ChatLocales::SUPPORTED)]`
    - `persona`: `['nullable', 'array']`
    - `persona.name`: `['nullable', 'string', 'max:60']`
    - `persona.tone`: `['nullable', 'string', Rule::in(['professional', 'friendly', 'formal'])]`
    - `business_hours`: `['nullable', 'array']`
    - `business_hours.timezone`: `['nullable', 'timezone']`
    - `business_hours.windows`: `['nullable', 'array', 'max:14']`
    - `business_hours.windows.*.days`: `['required_with:business_hours.windows', 'array']`
    - `business_hours.windows.*.days.*`: `['integer', 'between:1,7']`
    - `business_hours.windows.*.from`: `['required_with:business_hours.windows', 'date_format:H:i']`
    - `business_hours.windows.*.to`: `['required_with:business_hours.windows', 'date_format:H:i']`
    - `handoff_sentiment_threshold`: `['sometimes', 'numeric', 'between:-1,0.5']`
    - `max_fallback_turns`: `['sometimes', 'integer', 'between:1,10']`
    - `human_request_triggers`: `['nullable', 'array', 'max:50']`
    - `human_request_triggers.*`: `['string', 'max:80']`
    - `rate_limit_per_minute`: `['sometimes', 'integer', 'between:1,120']`
    - `allowed_tools`: `['nullable', 'array']`
    - `allowed_tools.*`: `['array']`
    - `allowed_tools.*.*`: `['string', 'max:80']`
    - `widget_appearance`: `['nullable', 'array']`
    - `widget_appearance.primary_color`: `['nullable', 'regex:/^#[0-9a-fA-F]{6}$/']`
    - `widget_appearance.position`: `['nullable', Rule::in(['bottom-right', 'bottom-left'])]`
    - `widget_appearance.launcher_label`: `['nullable', 'string', 'max:60']`
    - `credentials`: `['nullable', 'array']`
    - `credentials.bot_token`: `['nullable', 'string', 'max:200']`
    - `credentials.phone_number_id`: `['nullable', 'string', 'max:60']`
    - `credentials.access_token`: `['nullable', 'string', 'max:500']`
    - `credentials.app_secret`: `['nullable', 'string', 'max:200']`
    - `webhook_secret`: `['nullable', 'string', 'min:16', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ConversationalPortalAiBot\Http\Resources\ChannelConfigResource`
  - `id`: `(string) $this->getKey()`
  - `name`: `$this->name`
  - `channel`: `$this->channel`
  - `public_key`: `$this->public_key`
  - `is_enabled`: `$this->is_enabled`
  - `enabled_locales`: `$this->enabled_locales`
  - `default_locale`: `$this->default_locale`
  - `persona`: `$this->persona ?? []`
  - `business_hours`: `$this->business_hours ?? []`
  - `handoff_sentiment_threshold`: `$this->handoff_sentiment_threshold`
  - `max_fallback_turns`: `$this->max_fallback_turns`
  - `human_request_triggers`: `$this->human_request_triggers ?? []`
  - `rate_limit_per_minute`: `$this->rate_limit_per_minute`
  - `allowed_tools`: `$this->allowed_tools ?? []`
  - `widget_appearance`: `$this->widget_appearance ?? []`
  - `has_credentials`: `!empty($this->credentials)`
  - `has_webhook_secret`: `$this->webhook_secret !== null`
  - `webhook_path`: `in_array($this->channel, ['whatsapp', 'telegram'], true) ? '/api/v1/chatbot/webhooks/' . $this->channel . '/' . $this->public_key : null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/portal-chatbot/channels/{id}`

- **Route Name**: `portal-chatbot.channels.destroy`
- **Action**: `Modules\ConversationalPortalAiBot\Http\Controllers\ChannelConfigController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:portal_chatbot`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('channel_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/portal-chatbot/channels/{id}/rotate-key`

- **Route Name**: `portal-chatbot.channels.rotate-key`
- **Action**: `Modules\ConversationalPortalAiBot\Http\Controllers\ChannelConfigController@rotateKey`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:portal_chatbot`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ConversationalPortalAiBot\Http\Resources\ChannelConfigResource`
  - `id`: `(string) $this->getKey()`
  - `name`: `$this->name`
  - `channel`: `$this->channel`
  - `public_key`: `$this->public_key`
  - `is_enabled`: `$this->is_enabled`
  - `enabled_locales`: `$this->enabled_locales`
  - `default_locale`: `$this->default_locale`
  - `persona`: `$this->persona ?? []`
  - `business_hours`: `$this->business_hours ?? []`
  - `handoff_sentiment_threshold`: `$this->handoff_sentiment_threshold`
  - `max_fallback_turns`: `$this->max_fallback_turns`
  - `human_request_triggers`: `$this->human_request_triggers ?? []`
  - `rate_limit_per_minute`: `$this->rate_limit_per_minute`
  - `allowed_tools`: `$this->allowed_tools ?? []`
  - `widget_appearance`: `$this->widget_appearance ?? []`
  - `has_credentials`: `!empty($this->credentials)`
  - `has_webhook_secret`: `$this->webhook_secret !== null`
  - `webhook_path`: `in_array($this->channel, ['whatsapp', 'telegram'], true) ? '/api/v1/chatbot/webhooks/' . $this->channel . '/' . $this->public_key : null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/portal-chatbot/handoffs`

- **Route Name**: `portal-chatbot.handoffs.index`
- **Action**: `Modules\ConversationalPortalAiBot\Http\Controllers\HandoffConsoleController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:portal_chatbot`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `status`
  - `priority`
  - `mine`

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

### `GET|HEAD /api/v1/portal-chatbot/handoffs/{id}`

- **Route Name**: `portal-chatbot.handoffs.show`
- **Action**: `Modules\ConversationalPortalAiBot\Http\Controllers\HandoffConsoleController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:portal_chatbot`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ConversationalPortalAiBot\Http\Resources\OperatorMessageResource`
  - `id`: `(string) $this->getKey()`
  - `sequence`: `$this->sequence`
  - `sender_type`: `$this->sender_type`
  - `sender_user_id`: `$this->sender_user_id`
  - `content`: `$this->sanitized_content`
  - `raw_content`: `$this->content`
  - `locale`: `$this->locale`
  - `cards`: `$this->cards ?? []`
  - `citations`: `$this->citations ?? []`
  - `guardrail_status`: `$this->guardrail_status`
  - `guardrail_notes`: `$this->guardrail_notes ?? []`
  - `sentiment_score`: `$this->sentiment_score`
  - `tokens_in`: `$this->tokens_in`
  - `tokens_out`: `$this->tokens_out`
  - `latency_ms`: `$this->latency_ms`
  - `created_at`: `$this->created_at?->toIso8601String()`
- **JsonResource**: `Modules\ConversationalPortalAiBot\Http\Resources\ToolAuditResource`
  - `id`: `(string) $this->getKey()`
  - `session_id`: `$this->session_id`
  - `message_id`: `$this->message_id`
  - `tool_name`: `$this->tool_name`
  - `arguments`: `$this->arguments ?? []`
  - `stripped_arguments`: `$this->stripped_arguments ?? []`
  - `party_role`: `$this->party_role`
  - `context_account_id`: `$this->context_account_id`
  - `outcome`: `$this->outcome`
  - `latency_ms`: `$this->latency_ms`
  - `result_hash`: `$this->result_hash`
  - `error`: `$this->error`
  - `created_at`: `$this->created_at?->toIso8601String()`
- **JsonResource**: `Modules\ConversationalPortalAiBot\Http\Resources\HandoffResource`
  - `id`: `(string) $this->getKey()`
  - `session_id`: `$this->session_id`
  - `trigger_reason`: `$this->trigger_reason`
  - `status`: `$this->status`
  - `priority`: `$this->priority`
  - `queue`: `$this->queue`
  - `assigned_user_id`: `$this->assigned_user_id`
  - `helpdesk_ticket_id`: `$this->helpdesk_ticket_id`
  - `sentiment_score`: `$this->sentiment_score`
  - `summary`: `$this->summary ?? []`
  - `sla_due_at`: `$this->sla_due_at?->toIso8601String()`
  - `claimed_at`: `$this->claimed_at?->toIso8601String()`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `resolution_note`: `$this->resolution_note`
  - `created_at`: `$this->created_at?->toIso8601String()`
- **JsonResource**: `Modules\ConversationalPortalAiBot\Http\Resources\SessionResource`
  - `id`: `(string) $this->getKey()`
  - `channel`: `$this->channel`
  - `party_role`: `$this->party_role`
  - `locale`: `$this->locale`
  - `status`: `$this->status`
  - `sentiment_score`: `$this->sentiment_score`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `last_activity_at`: `$this->last_activity_at?->toIso8601String()`
  - `rating`: `$this->rating`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/portal-chatbot/handoffs/{id}/claim`

- **Route Name**: `portal-chatbot.handoffs.claim`
- **Action**: `Modules\ConversationalPortalAiBot\Http\Controllers\HandoffConsoleController@claim`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:portal_chatbot`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ConversationalPortalAiBot\Http\Resources\HandoffResource`
  - `id`: `(string) $this->getKey()`
  - `session_id`: `$this->session_id`
  - `trigger_reason`: `$this->trigger_reason`
  - `status`: `$this->status`
  - `priority`: `$this->priority`
  - `queue`: `$this->queue`
  - `assigned_user_id`: `$this->assigned_user_id`
  - `helpdesk_ticket_id`: `$this->helpdesk_ticket_id`
  - `sentiment_score`: `$this->sentiment_score`
  - `summary`: `$this->summary ?? []`
  - `sla_due_at`: `$this->sla_due_at?->toIso8601String()`
  - `claimed_at`: `$this->claimed_at?->toIso8601String()`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `resolution_note`: `$this->resolution_note`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/portal-chatbot/handoffs/{id}/messages`

- **Route Name**: `portal-chatbot.handoffs.messages`
- **Action**: `Modules\ConversationalPortalAiBot\Http\Controllers\HandoffConsoleController@messages`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:portal_chatbot`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `after` (default: `0`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ConversationalPortalAiBot\Http\Resources\OperatorMessageResource`
  - `id`: `(string) $this->getKey()`
  - `sequence`: `$this->sequence`
  - `sender_type`: `$this->sender_type`
  - `sender_user_id`: `$this->sender_user_id`
  - `content`: `$this->sanitized_content`
  - `raw_content`: `$this->content`
  - `locale`: `$this->locale`
  - `cards`: `$this->cards ?? []`
  - `citations`: `$this->citations ?? []`
  - `guardrail_status`: `$this->guardrail_status`
  - `guardrail_notes`: `$this->guardrail_notes ?? []`
  - `sentiment_score`: `$this->sentiment_score`
  - `tokens_in`: `$this->tokens_in`
  - `tokens_out`: `$this->tokens_out`
  - `latency_ms`: `$this->latency_ms`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/portal-chatbot/handoffs/{id}/reply`

- **Route Name**: `portal-chatbot.handoffs.reply`
- **Action**: `Modules\ConversationalPortalAiBot\Http\Controllers\HandoffConsoleController@reply`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:portal_chatbot`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ConversationalPortalAiBot\Http\Requests\OperatorReplyRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `message`: `['required', 'string', 'min:1', 'max:4000']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\ConversationalPortalAiBot\Http\Resources\OperatorMessageResource`
  - `id`: `(string) $this->getKey()`
  - `sequence`: `$this->sequence`
  - `sender_type`: `$this->sender_type`
  - `sender_user_id`: `$this->sender_user_id`
  - `content`: `$this->sanitized_content`
  - `raw_content`: `$this->content`
  - `locale`: `$this->locale`
  - `cards`: `$this->cards ?? []`
  - `citations`: `$this->citations ?? []`
  - `guardrail_status`: `$this->guardrail_status`
  - `guardrail_notes`: `$this->guardrail_notes ?? []`
  - `sentiment_score`: `$this->sentiment_score`
  - `tokens_in`: `$this->tokens_in`
  - `tokens_out`: `$this->tokens_out`
  - `latency_ms`: `$this->latency_ms`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/portal-chatbot/handoffs/{id}/resolve`

- **Route Name**: `portal-chatbot.handoffs.resolve`
- **Action**: `Modules\ConversationalPortalAiBot\Http\Controllers\HandoffConsoleController@resolve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:portal_chatbot`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ConversationalPortalAiBot\Http\Requests\ResolveHandoffRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `note`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ConversationalPortalAiBot\Http\Resources\HandoffResource`
  - `id`: `(string) $this->getKey()`
  - `session_id`: `$this->session_id`
  - `trigger_reason`: `$this->trigger_reason`
  - `status`: `$this->status`
  - `priority`: `$this->priority`
  - `queue`: `$this->queue`
  - `assigned_user_id`: `$this->assigned_user_id`
  - `helpdesk_ticket_id`: `$this->helpdesk_ticket_id`
  - `sentiment_score`: `$this->sentiment_score`
  - `summary`: `$this->summary ?? []`
  - `sla_due_at`: `$this->sla_due_at?->toIso8601String()`
  - `claimed_at`: `$this->claimed_at?->toIso8601String()`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `resolution_note`: `$this->resolution_note`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/portal-chatbot/knowledge/documents`

- **Route Name**: `portal-chatbot.knowledge.index`
- **Action**: `Modules\ConversationalPortalAiBot\Http\Controllers\KnowledgeController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:portal_chatbot`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `locale`
  - `source_type`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($service->documents($request->query('locale') ? (string) $request->query('locale') : null, $request->query('source_type') ? (string) $request->query('source_type') : null), $this->message('listed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/portal-chatbot/knowledge/documents`

- **Route Name**: `portal-chatbot.knowledge.store`
- **Action**: `Modules\ConversationalPortalAiBot\Http\Controllers\KnowledgeController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:portal_chatbot`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ConversationalPortalAiBot\Http\Requests\SaveDocumentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `source_type`: `['required', Rule::in(KnowledgeService::sourceTypes())]`
    - `source_id`: `['nullable', 'string', 'max:64']`
    - `locale`: `['required', Rule::in(['it', 'de', 'fr', 'en'])]`
    - `title`: `['required', 'string', 'max:190']`
    - `content`: `['required_without:sections', 'nullable', 'string', 'max:200000']`
    - `sections`: `['required_without:content', 'nullable', 'array', 'max:500']`
    - `sections.*.section_ref`: `['nullable', 'string', 'max:190']`
    - `sections.*.page_ref`: `['nullable', 'string', 'max:40']`
    - `sections.*.content`: `['required', 'string', 'max:50000']`

#### Response Schema (Status: 201, 401, 403, 422)
- **Inline Response**: `createdResponse($service->upsertDocument($request->validated()), $this->message('document_saved'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `DELETE /api/v1/portal-chatbot/knowledge/documents/{sourceType}/{sourceId}`

- **Route Name**: `portal-chatbot.knowledge.destroy`
- **Action**: `Modules\ConversationalPortalAiBot\Http\Controllers\KnowledgeController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:portal_chatbot`

#### Parametri di Route e Query String
- **Route Params**: `sourceType`, `sourceId`
- **Query/Input Estratti**:
  - `locale`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(['removed' => $service->deleteDocument($sourceType, $sourceId, $request->query('locale') ? (string) $request->query('locale') : null)], $this->message('document_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/portal-chatbot/knowledge/reindex`

- **Route Name**: `portal-chatbot.knowledge.reindex`
- **Action**: `Modules\ConversationalPortalAiBot\Http\Controllers\KnowledgeController@reindex`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:portal_chatbot`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `source_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($service->reindex($request->query('source_id') ? (string) $request->query('source_id') : null), $this->message('reindexed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/portal-chatbot/knowledge/status`

- **Route Name**: `portal-chatbot.knowledge.status`
- **Action**: `Modules\ConversationalPortalAiBot\Http\Controllers\KnowledgeController@status`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:portal_chatbot`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($service->status(), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/portal-chatbot/options`

- **Route Name**: `portal-chatbot.options`
- **Action**: `Modules\ConversationalPortalAiBot\Http\Controllers\ChannelConfigController@options`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:portal_chatbot`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['locales' => ChatLocales::SUPPORTED, 'channels' => array_map(static fn(ChannelType $channel): string => $channel->value, ChannelType::cases()), 'roles' => array_map(static fn(PartyRole $role): string => $role->value, PartyRole::cases()), 'tools' => $tools->names(), 'tool_matrix' => config('portal_chatbot.tool_matrix')], $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/portal/chatbot/sessions`

- **Route Name**: `portal-chatbot.portal.sessions.start`
- **Action**: `Modules\ConversationalPortalAiBot\Http\Controllers\PortalChatController@start`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:120,1`, `App\Http\Middleware\EnsurePortalSession`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ConversationalPortalAiBot\Http\Requests\StartSessionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `locale`: `['nullable', 'string', Rule::in(ChatLocales::SUPPORTED)]`

#### Response Schema (Status: 201, 422)
- **JsonResource**: `Modules\ConversationalPortalAiBot\Http\Resources\MessageResource`
  - `id`: `(string) $this->getKey()`
  - `sequence`: `$this->sequence`
  - `sender_type`: `$this->sender_type`
  - `content`: `$this->sanitized_content`
  - `locale`: `$this->locale`
  - `cards`: `$this->cards ?? []`
  - `citations`: `$this->citations ?? []`
  - `guardrail_status`: `$this->guardrail_status`
  - `created_at`: `$this->created_at?->toIso8601String()`
- **JsonResource**: `Modules\ConversationalPortalAiBot\Http\Resources\SessionResource`
  - `id`: `(string) $this->getKey()`
  - `channel`: `$this->channel`
  - `party_role`: `$this->party_role`
  - `locale`: `$this->locale`
  - `status`: `$this->status`
  - `sentiment_score`: `$this->sentiment_score`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `last_activity_at`: `$this->last_activity_at?->toIso8601String()`
  - `rating`: `$this->rating`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->sessions->start()`, `$this->resolver->channel()`, `$this->sessions->messagesAfter()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/portal/chatbot/sessions/{id}/cards/invoice-download`

- **Route Name**: `portal-chatbot.portal.cards.invoice-download`
- **Action**: `Modules\ConversationalPortalAiBot\Http\Controllers\PortalChatController@invoiceDownload`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:120,1`, `App\Http\Middleware\EnsurePortalSession`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ConversationalPortalAiBot\Http\Requests\InvoiceCardRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `invoice_id`: `['required', 'uuid']`
    - `payment_method`: `['nullable', 'string', Rule::in(CardActionService::METHODS)]`

#### Response Schema (Status: 200, 404, 422)
- **Inline Response**: `successResponse($this->cards->downloadLink($actor, (string) $request->validated('invoice_id')), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->sessions->findForActor()`, `$this->cards->downloadLink()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/portal/chatbot/sessions/{id}/cards/payment-intent`

- **Route Name**: `portal-chatbot.portal.cards.payment-intent`
- **Action**: `Modules\ConversationalPortalAiBot\Http\Controllers\PortalChatController@paymentIntent`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:120,1`, `App\Http\Middleware\EnsurePortalSession`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ConversationalPortalAiBot\Http\Requests\InvoiceCardRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `invoice_id`: `['required', 'uuid']`
    - `payment_method`: `['nullable', 'string', Rule::in(CardActionService::METHODS)]`

#### Response Schema (Status: 201, 404, 422)
- **Inline Response**: `createdResponse($payment, $this->message('payment_started'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->sessions->findForActor()`, `$this->cards->startPayment()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/portal/chatbot/sessions/{id}/handoff`

- **Route Name**: `portal-chatbot.portal.sessions.handoff`
- **Action**: `Modules\ConversationalPortalAiBot\Http\Controllers\PortalChatController@handoff`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:120,1`, `App\Http\Middleware\EnsurePortalSession`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **Inline Response**: `successResponse($this->payload($session, $this->sessions->messagesAfter($session, $before)), $this->message('handoff_requested'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->sessions->findForActor()`, `$this->handoffs->open()`, `$this->sessions->messagesAfter()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($session->status !== SessionStatus::Closed->value)`
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/portal/chatbot/sessions/{id}/messages`

- **Route Name**: `portal-chatbot.portal.sessions.messages`
- **Action**: `Modules\ConversationalPortalAiBot\Http\Controllers\PortalChatController@messages`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:120,1`, `App\Http\Middleware\EnsurePortalSession`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `after` (default: `0`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **Inline Response**: `successResponse($this->payload($session, $this->sessions->messagesAfter($session, max(0, (int) $request->query('after', 0)))), $this->message('listed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->sessions->findForActor()`, `$this->sessions->messagesAfter()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/portal/chatbot/sessions/{id}/messages`

- **Route Name**: `portal-chatbot.portal.sessions.send`
- **Action**: `Modules\ConversationalPortalAiBot\Http\Controllers\PortalChatController@send`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:120,1`, `App\Http\Middleware\EnsurePortalSession`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ConversationalPortalAiBot\Http\Requests\SendMessageRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `message`: `['required', 'string', 'min:1', 'max:4000']`

#### Response Schema (Status: 200, 404, 409, 422)
- **Inline Response**: `successResponse($this->payload($session, $this->sessions->messagesAfter($session, $before)), $this->message('message_sent'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->sessions->findForActor()`, `$this->limiter->hit()`, `$this->resolver->explicitLocale()`, `$this->sessions->pinLocale()`, `$this->orchestrator->handle()`, `$this->sessions->messagesAfter()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (in_array($session->status, [SessionStatus::Closed->value, SessionStatus::Resolved->value], true))`
  - Branch: `if ($explicit !== null && $explicit !== $session->locale)`
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/portal/chatbot/sessions/{id}/rating`

- **Route Name**: `portal-chatbot.portal.sessions.rating`
- **Action**: `Modules\ConversationalPortalAiBot\Http\Controllers\PortalChatController@rate`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:120,1`, `App\Http\Middleware\EnsurePortalSession`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ConversationalPortalAiBot\Http\Requests\RateSessionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `rating`: `['required', 'integer', 'between:1,5']`
    - `comment`: `['nullable', 'string', 'max:1000']`

#### Response Schema (Status: 200, 404, 422)
- **JsonResource**: `Modules\ConversationalPortalAiBot\Http\Resources\SessionResource`
  - `id`: `(string) $this->getKey()`
  - `channel`: `$this->channel`
  - `party_role`: `$this->party_role`
  - `locale`: `$this->locale`
  - `status`: `$this->status`
  - `sentiment_score`: `$this->sentiment_score`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `last_activity_at`: `$this->last_activity_at?->toIso8601String()`
  - `rating`: `$this->rating`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->sessions->findForActor()`, `$this->sessions->rate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/portal/chatbot/widget-config`

- **Route Name**: `portal-chatbot.portal.config`
- **Action**: `Modules\ConversationalPortalAiBot\Http\Controllers\PortalChatController@widgetConfig`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:120,1`, `App\Http\Middleware\EnsurePortalSession`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200)
- **JsonResource**: `Modules\ConversationalPortalAiBot\Http\Resources\WidgetConfigResource`
  - `channel`: `$this->channel`
  - `enabled_locales`: `$this->enabled_locales`
  - `default_locale`: `$this->default_locale`
  - `persona`: `array_intersect_key((array) $this->persona, array_flip(['name', 'tone']))`
  - `widget_appearance`: `$this->widget_appearance ?? []`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->resolver->channel()`
- **Matrice Branch & Edge Case da Testare**:
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-self-service/chatbot/sessions`

- **Route Name**: `portal-chatbot.supplier.sessions.start`
- **Action**: `Modules\ConversationalPortalAiBot\Http\Controllers\PortalChatController@start`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:120,1`, `Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ConversationalPortalAiBot\Http\Requests\StartSessionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `locale`: `['nullable', 'string', Rule::in(ChatLocales::SUPPORTED)]`

#### Response Schema (Status: 201, 422)
- **JsonResource**: `Modules\ConversationalPortalAiBot\Http\Resources\MessageResource`
  - `id`: `(string) $this->getKey()`
  - `sequence`: `$this->sequence`
  - `sender_type`: `$this->sender_type`
  - `content`: `$this->sanitized_content`
  - `locale`: `$this->locale`
  - `cards`: `$this->cards ?? []`
  - `citations`: `$this->citations ?? []`
  - `guardrail_status`: `$this->guardrail_status`
  - `created_at`: `$this->created_at?->toIso8601String()`
- **JsonResource**: `Modules\ConversationalPortalAiBot\Http\Resources\SessionResource`
  - `id`: `(string) $this->getKey()`
  - `channel`: `$this->channel`
  - `party_role`: `$this->party_role`
  - `locale`: `$this->locale`
  - `status`: `$this->status`
  - `sentiment_score`: `$this->sentiment_score`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `last_activity_at`: `$this->last_activity_at?->toIso8601String()`
  - `rating`: `$this->rating`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->sessions->start()`, `$this->resolver->channel()`, `$this->sessions->messagesAfter()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/supplier-self-service/chatbot/sessions/{id}/cards/invoice-download`

- **Route Name**: `portal-chatbot.supplier.cards.invoice-download`
- **Action**: `Modules\ConversationalPortalAiBot\Http\Controllers\PortalChatController@invoiceDownload`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:120,1`, `Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ConversationalPortalAiBot\Http\Requests\InvoiceCardRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `invoice_id`: `['required', 'uuid']`
    - `payment_method`: `['nullable', 'string', Rule::in(CardActionService::METHODS)]`

#### Response Schema (Status: 200, 404, 422)
- **Inline Response**: `successResponse($this->cards->downloadLink($actor, (string) $request->validated('invoice_id')), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->sessions->findForActor()`, `$this->cards->downloadLink()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-self-service/chatbot/sessions/{id}/cards/payment-intent`

- **Route Name**: `portal-chatbot.supplier.cards.payment-intent`
- **Action**: `Modules\ConversationalPortalAiBot\Http\Controllers\PortalChatController@paymentIntent`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:120,1`, `Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ConversationalPortalAiBot\Http\Requests\InvoiceCardRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `invoice_id`: `['required', 'uuid']`
    - `payment_method`: `['nullable', 'string', Rule::in(CardActionService::METHODS)]`

#### Response Schema (Status: 201, 404, 422)
- **Inline Response**: `createdResponse($payment, $this->message('payment_started'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->sessions->findForActor()`, `$this->cards->startPayment()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/supplier-self-service/chatbot/sessions/{id}/handoff`

- **Route Name**: `portal-chatbot.supplier.sessions.handoff`
- **Action**: `Modules\ConversationalPortalAiBot\Http\Controllers\PortalChatController@handoff`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:120,1`, `Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **Inline Response**: `successResponse($this->payload($session, $this->sessions->messagesAfter($session, $before)), $this->message('handoff_requested'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->sessions->findForActor()`, `$this->handoffs->open()`, `$this->sessions->messagesAfter()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($session->status !== SessionStatus::Closed->value)`
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-self-service/chatbot/sessions/{id}/messages`

- **Route Name**: `portal-chatbot.supplier.sessions.messages`
- **Action**: `Modules\ConversationalPortalAiBot\Http\Controllers\PortalChatController@messages`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:120,1`, `Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `after` (default: `0`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **Inline Response**: `successResponse($this->payload($session, $this->sessions->messagesAfter($session, max(0, (int) $request->query('after', 0)))), $this->message('listed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->sessions->findForActor()`, `$this->sessions->messagesAfter()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-self-service/chatbot/sessions/{id}/messages`

- **Route Name**: `portal-chatbot.supplier.sessions.send`
- **Action**: `Modules\ConversationalPortalAiBot\Http\Controllers\PortalChatController@send`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:120,1`, `Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ConversationalPortalAiBot\Http\Requests\SendMessageRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `message`: `['required', 'string', 'min:1', 'max:4000']`

#### Response Schema (Status: 200, 404, 409, 422)
- **Inline Response**: `successResponse($this->payload($session, $this->sessions->messagesAfter($session, $before)), $this->message('message_sent'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->sessions->findForActor()`, `$this->limiter->hit()`, `$this->resolver->explicitLocale()`, `$this->sessions->pinLocale()`, `$this->orchestrator->handle()`, `$this->sessions->messagesAfter()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (in_array($session->status, [SessionStatus::Closed->value, SessionStatus::Resolved->value], true))`
  - Branch: `if ($explicit !== null && $explicit !== $session->locale)`
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/supplier-self-service/chatbot/sessions/{id}/rating`

- **Route Name**: `portal-chatbot.supplier.sessions.rating`
- **Action**: `Modules\ConversationalPortalAiBot\Http\Controllers\PortalChatController@rate`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:120,1`, `Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ConversationalPortalAiBot\Http\Requests\RateSessionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `rating`: `['required', 'integer', 'between:1,5']`
    - `comment`: `['nullable', 'string', 'max:1000']`

#### Response Schema (Status: 200, 404, 422)
- **JsonResource**: `Modules\ConversationalPortalAiBot\Http\Resources\SessionResource`
  - `id`: `(string) $this->getKey()`
  - `channel`: `$this->channel`
  - `party_role`: `$this->party_role`
  - `locale`: `$this->locale`
  - `status`: `$this->status`
  - `sentiment_score`: `$this->sentiment_score`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `last_activity_at`: `$this->last_activity_at?->toIso8601String()`
  - `rating`: `$this->rating`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->sessions->findForActor()`, `$this->sessions->rate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/supplier-self-service/chatbot/widget-config`

- **Route Name**: `portal-chatbot.supplier.config`
- **Action**: `Modules\ConversationalPortalAiBot\Http\Controllers\PortalChatController@widgetConfig`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:120,1`, `Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200)
- **JsonResource**: `Modules\ConversationalPortalAiBot\Http\Resources\WidgetConfigResource`
  - `channel`: `$this->channel`
  - `enabled_locales`: `$this->enabled_locales`
  - `default_locale`: `$this->default_locale`
  - `persona`: `array_intersect_key((array) $this->persona, array_flip(['name', 'tone']))`
  - `widget_appearance`: `$this->widget_appearance ?? []`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->resolver->channel()`
- **Matrice Branch & Edge Case da Testare**:
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

