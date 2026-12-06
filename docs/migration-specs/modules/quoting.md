# Modulo: QUOTING

Totale endpoint: **21**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/cpq/quotes` | `cpq.quotes.index` | `Modules\Quoting\Presentation\Http\Controllers\QuoteController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_quotes` |
| `POST` | `/api/v1/cpq/quotes` | `cpq.quotes.store` | `Modules\Quoting\Presentation\Http\Controllers\QuoteController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_quotes` |
| `GET|HEAD` | `/api/v1/cpq/quotes/{id}` | `cpq.quotes.show` | `Modules\Quoting\Presentation\Http\Controllers\QuoteController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_quotes` |
| `PUT` | `/api/v1/cpq/quotes/{id}` | `cpq.quotes.update` | `Modules\Quoting\Presentation\Http\Controllers\QuoteController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_quotes` |
| `POST` | `/api/v1/cpq/quotes/{id}/approve-and-issue` | `cpq.quotes.approve-and-issue` | `Modules\Quoting\Presentation\Http\Controllers\QuoteController@approveAndIssue` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_quotes_admin` |
| `GET|HEAD` | `/api/v1/cpq/quotes/{id}/compare/{otherId}` | `cpq.quotes.compare` | `Modules\Quoting\Presentation\Http\Controllers\QuoteController@compare` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_quotes` |
| `POST` | `/api/v1/cpq/quotes/{id}/convert-to-invoice` | `cpq.quotes.convert-invoice` | `Modules\Quoting\Presentation\Http\Controllers\QuoteController@convertToInvoice` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_quotes` |
| `POST` | `/api/v1/cpq/quotes/{id}/convert-to-order` | `cpq.quotes.convert` | `Modules\Quoting\Presentation\Http\Controllers\QuoteController@convertToOrder` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_quotes` |
| `GET|HEAD` | `/api/v1/cpq/quotes/{id}/documents/{kind}` | `cpq.quotes.document` | `Modules\Quoting\Presentation\Http\Controllers\QuoteController@document` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_quotes` |
| `POST` | `/api/v1/cpq/quotes/{id}/issue` | `cpq.quotes.issue` | `Modules\Quoting\Presentation\Http\Controllers\QuoteController@issue` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_quotes` |
| `POST` | `/api/v1/cpq/quotes/{id}/reorder` | `cpq.quotes.reorder` | `Modules\Quoting\Presentation\Http\Controllers\QuoteController@reorder` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_quotes` |
| `POST` | `/api/v1/cpq/quotes/{id}/revisions` | `cpq.quotes.revisions` | `Modules\Quoting\Presentation\Http\Controllers\QuoteController@createRevision` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_quotes` |
| `GET|HEAD` | `/api/v1/public/proposals/{token}` | `cpq.public.show` | `Modules\Quoting\Presentation\Http\Controllers\PublicProposalController@show` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1` |
| `POST` | `/api/v1/public/proposals/{token}/comments` | `cpq.public.comments` | `Modules\Quoting\Presentation\Http\Controllers\PublicProposalController@comment` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Illuminate\Routing\Middleware\ThrottleRequests:20,1` |
| `GET|HEAD` | `/api/v1/public/proposals/{token}/documents/{kind}` | `cpq.public.document` | `Modules\Quoting\Presentation\Http\Controllers\PublicProposalController@document` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1` |
| `POST` | `/api/v1/public/proposals/{token}/reject` | `cpq.public.reject` | `Modules\Quoting\Presentation\Http\Controllers\PublicProposalController@reject` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1` |
| `PUT` | `/api/v1/public/proposals/{token}/selections` | `cpq.public.selections` | `Modules\Quoting\Presentation\Http\Controllers\PublicProposalController@selections` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1` |
| `POST` | `/api/v1/public/proposals/{token}/signature` | `cpq.public.signature` | `Modules\Quoting\Presentation\Http\Controllers\PublicProposalController@initiateSignature` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Illuminate\Routing\Middleware\ThrottleRequests:10,1` |
| `POST` | `/api/v1/public/proposals/{token}/signature/complete` | `cpq.public.signature.complete` | `Modules\Quoting\Presentation\Http\Controllers\PublicProposalController@completeSignature` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Illuminate\Routing\Middleware\ThrottleRequests:10,1` |
| `POST` | `/api/v1/public/proposals/{token}/verify-pin` | `cpq.public.pin` | `Modules\Quoting\Presentation\Http\Controllers\PublicProposalController@verifyPin` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Illuminate\Routing\Middleware\ThrottleRequests:10,1` |
| `POST` | `/api/v1/public/signature-webhooks` | `cpq.public.webhook` | `Modules\Quoting\Presentation\Http\Controllers\PublicProposalController@webhook` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/cpq/quotes`

- **Route Name**: `cpq.quotes.index`
- **Action**: `Modules\Quoting\Presentation\Http\Controllers\QuoteController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_quotes`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `status`
  - `contact_id`
  - `sales_rep_id`
  - `expiring_before`
  - `per_page` (default: `25`)
  - `root_quote_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Quoting\Presentation\Http\Resources\CpqQuoteResource`
  - `id`: `$this->id`
  - `root_quote_id`: `$this->root_quote_id`
  - `parent_quote_id`: `$this->parent_quote_id`
  - `quote_number`: `$this->quote_number`
  - `revision`: `$this->revision`
  - `status`: `$this->status->value`
  - `jurisdiction`: `$this->jurisdiction`
  - `locale`: `$this->locale`
  - `contact_id`: `$this->contact_id`
  - `customer_name`: `$this->customer_name`
  - `customer_email`: `$this->customer_email`
  - `currency`: `$this->currency`
  - `valid_until`: `$this->valid_until?->toDateString()`
  - `payment_terms`: `$this->payment_terms`
  - `incoterms`: `$this->incoterms`
  - `cover_letter`: `$this->cover_letter`
  - `terms_and_conditions`: `$this->terms_and_conditions`
  - `header_discount_percent`: `$this->header_discount_percent`
  - `min_margin_percent`: `$this->min_margin_percent`
  - `requires_approval`: `$this->requires_approval`
  - `auto_convert`: `$this->auto_convert`
  - `auto_convert_target`: `$this->auto_convert_target?->value`
  - `signature_level`: `$this->signature_level->value`
  - `totals`: `['net' => $this->total_net, 'tax' => $this->total_tax, 'gross' => $this->total_gross, 'cost' => $this->total_cost, 'margin_percent' => $this->margin_percent]`
  - `snapshot_hash`: `$this->snapshot_hash`
  - `issued_at`: `$this->issued_at?->toIso8601String()`
  - `accepted_at`: `$this->accepted_at?->toIso8601String()`
  - `signed_document_hash`: `$this->signed_document_hash`
  - `audit_certificate_hash`: `$this->audit_certificate_hash`
  - `converted_sales_order_id`: `$this->converted_sales_order_id`
  - `sections`: `$this->whenLoaded('sections', fn() => $this->sections->map(static fn($s): array => ['id' => $s->id, 'title' => $s->title, 'description' => $s->description, 'page_break_before' => $s->page_break_before, 'discount_percent' => $s->discount_percent, 'sort_order' => $s->sort_order])->all())`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn($l): array => ['id' => $l->id, 'section_id' => $l->section_id, 'line_type' => $l->line_type->value, 'selection_mode' => $l->selection_mode->value, 'alternative_group' => $l->alternative_group, 'is_default_selected' => $l->is_default_selected, 'sku' => $l->sku, 'description' => $l->description, 'uom' => $l->uom, 'quantity' => $l->quantity, 'unit_price' => $l->unit_price, 'unit_cost' => $l->unit_cost, 'discount_percent' => $l->discount_percent, 'discount_fixed' => $l->discount_fixed, 'tier_prices' => $l->tier_prices, 'tax_rate' => $l->tax_rate, 'sort_order' => $l->sort_order])->all())`
  - `audit_events`: `$this->whenLoaded('auditEvents', fn() => $this->auditEvents->map(static fn($e): array => ['sequence' => $e->sequence, 'event' => $e->event, 'actor' => $e->actor, 'ip_address' => $e->ip_address, 'occurred_at' => $e->occurred_at->toIso8601String(), 'event_hash' => $e->event_hash])->all())`
  - `signature_envelopes`: `$this->whenLoaded('envelopes', fn() => $this->envelopes->map(static fn($e): array => ['id' => $e->id, 'level' => $e->level->value, 'provider' => $e->provider, 'status' => $e->status, 'signer_name' => $e->signer_name, 'signed_at' => $e->signed_at?->toIso8601String(), 'document_hash' => $e->document_hash])->all())`
  - `comments`: `$this->whenLoaded('comments', fn() => $this->comments->map(static fn($c): array => ['author_type' => $c->author_type, 'author_name' => $c->author_name, 'body' => $c->body, 'created_at' => $c->created_at?->toIso8601String()])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/cpq/quotes`

- **Route Name**: `cpq.quotes.store`
- **Action**: `Modules\Quoting\Presentation\Http\Controllers\QuoteController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_quotes`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Quoting\Presentation\Http\Requests\SaveQuoteRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `jurisdiction`: `['sometimes', Rule::in(['CH', 'IT', 'EU'])]`
    - `locale`: `['sometimes', Rule::in(['it-CH', 'de-CH', 'fr-CH', 'it-IT', 'en'])]`
    - `contact_id`: `['nullable', 'uuid']`
    - `sales_rep_id`: `['nullable', 'uuid']`
    - `customer_name`: `[$required, 'string', 'max:190']`
    - `customer_email`: `['nullable', 'email', 'max:190']`
    - `customer_phone`: `['nullable', 'string', 'max:40']`
    - `billing_address`: `['nullable', 'array']`
    - `shipping_address`: `['nullable', 'array']`
    - `currency`: `['sometimes', Rule::in(['CHF', 'EUR'])]`
    - `exchange_rate`: `['sometimes', 'numeric', 'gt:0']`
    - `valid_until`: `['nullable', 'date', 'after_or_equal:today']`
    - `payment_terms`: `['nullable', 'string', 'max:120']`
    - `incoterms`: `['nullable', 'string', 'max:12']`
    - `cover_letter`: `['nullable', 'string', 'max:20000']`
    - `terms_and_conditions`: `['nullable', 'string', 'max:50000']`
    - `header_discount_percent`: `['sometimes', 'numeric', 'between:0,100']`
    - `min_margin_percent`: `['nullable', 'numeric', 'between:-100,100']`
    - `auto_convert`: `['sometimes', 'boolean']`
    - `auto_convert_target`: `['nullable', Rule::enum(ConversionTarget::class)]`
    - `signature_level`: `['sometimes', Rule::enum(SignatureLevel::class)]`
    - `sections`: `['sometimes', 'array', 'max:100']`
    - `sections.*.id`: `['nullable', 'uuid']`
    - `sections.*.key`: `['required_with:sections', 'string', 'max:64']`
    - `sections.*.title`: `['required_with:sections', 'string', 'max:190']`
    - `sections.*.description`: `['nullable', 'string', 'max:5000']`
    - `sections.*.page_break_before`: `['sometimes', 'boolean']`
    - `sections.*.discount_percent`: `['sometimes', 'numeric', 'between:0,100']`
    - `lines`: `['sometimes', 'array', 'max:1000']`
    - `lines.*.id`: `['nullable', 'uuid']`
    - `lines.*.section_key`: `['nullable', 'string', 'max:64']`
    - `lines.*.line_type`: `['required_with:lines', Rule::enum(QuoteLineType::class)]`
    - `lines.*.selection_mode`: `['sometimes', Rule::enum(LineSelectionMode::class)]`
    - `lines.*.alternative_group`: `['nullable', 'string', 'max:64', 'required_if:lines.*.selection_mode,alternative_group']`
    - `lines.*.is_default_selected`: `['sometimes', 'boolean']`
    - `lines.*.product_id`: `['nullable', 'uuid']`
    - `lines.*.sku`: `['nullable', 'string', 'max:64']`
    - `lines.*.description`: `['required_with:lines', 'string', 'max:500']`
    - `lines.*.long_description`: `['nullable', 'string', 'max:5000']`
    - `lines.*.uom`: `['nullable', 'string', 'max:16']`
    - `lines.*.resource_role`: `['nullable', 'string', 'max:120']`
    - `lines.*.quantity`: `['sometimes', 'numeric', 'min:0']`
    - `lines.*.unit_price`: `['sometimes', 'numeric', 'min:0']`
    - `lines.*.unit_cost`: `['sometimes', 'numeric', 'min:0']`
    - `lines.*.discount_percent`: `['sometimes', 'numeric', 'between:0,100']`
    - `lines.*.discount_fixed`: `['sometimes', 'numeric', 'min:0']`
    - `lines.*.tier_prices`: `['nullable', 'array']`
    - `lines.*.tier_prices.*.min_qty`: `['required_with:lines.*.tier_prices', 'numeric', 'min:0']`
    - `lines.*.tier_prices.*.unit_price`: `['required_with:lines.*.tier_prices', 'numeric', 'min:0']`
    - `lines.*.tax_rate`: `['sometimes', 'numeric', 'between:0,100']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Quoting\Presentation\Http\Resources\CpqQuoteResource`
  - `id`: `$this->id`
  - `root_quote_id`: `$this->root_quote_id`
  - `parent_quote_id`: `$this->parent_quote_id`
  - `quote_number`: `$this->quote_number`
  - `revision`: `$this->revision`
  - `status`: `$this->status->value`
  - `jurisdiction`: `$this->jurisdiction`
  - `locale`: `$this->locale`
  - `contact_id`: `$this->contact_id`
  - `customer_name`: `$this->customer_name`
  - `customer_email`: `$this->customer_email`
  - `currency`: `$this->currency`
  - `valid_until`: `$this->valid_until?->toDateString()`
  - `payment_terms`: `$this->payment_terms`
  - `incoterms`: `$this->incoterms`
  - `cover_letter`: `$this->cover_letter`
  - `terms_and_conditions`: `$this->terms_and_conditions`
  - `header_discount_percent`: `$this->header_discount_percent`
  - `min_margin_percent`: `$this->min_margin_percent`
  - `requires_approval`: `$this->requires_approval`
  - `auto_convert`: `$this->auto_convert`
  - `auto_convert_target`: `$this->auto_convert_target?->value`
  - `signature_level`: `$this->signature_level->value`
  - `totals`: `['net' => $this->total_net, 'tax' => $this->total_tax, 'gross' => $this->total_gross, 'cost' => $this->total_cost, 'margin_percent' => $this->margin_percent]`
  - `snapshot_hash`: `$this->snapshot_hash`
  - `issued_at`: `$this->issued_at?->toIso8601String()`
  - `accepted_at`: `$this->accepted_at?->toIso8601String()`
  - `signed_document_hash`: `$this->signed_document_hash`
  - `audit_certificate_hash`: `$this->audit_certificate_hash`
  - `converted_sales_order_id`: `$this->converted_sales_order_id`
  - `sections`: `$this->whenLoaded('sections', fn() => $this->sections->map(static fn($s): array => ['id' => $s->id, 'title' => $s->title, 'description' => $s->description, 'page_break_before' => $s->page_break_before, 'discount_percent' => $s->discount_percent, 'sort_order' => $s->sort_order])->all())`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn($l): array => ['id' => $l->id, 'section_id' => $l->section_id, 'line_type' => $l->line_type->value, 'selection_mode' => $l->selection_mode->value, 'alternative_group' => $l->alternative_group, 'is_default_selected' => $l->is_default_selected, 'sku' => $l->sku, 'description' => $l->description, 'uom' => $l->uom, 'quantity' => $l->quantity, 'unit_price' => $l->unit_price, 'unit_cost' => $l->unit_cost, 'discount_percent' => $l->discount_percent, 'discount_fixed' => $l->discount_fixed, 'tier_prices' => $l->tier_prices, 'tax_rate' => $l->tax_rate, 'sort_order' => $l->sort_order])->all())`
  - `audit_events`: `$this->whenLoaded('auditEvents', fn() => $this->auditEvents->map(static fn($e): array => ['sequence' => $e->sequence, 'event' => $e->event, 'actor' => $e->actor, 'ip_address' => $e->ip_address, 'occurred_at' => $e->occurred_at->toIso8601String(), 'event_hash' => $e->event_hash])->all())`
  - `signature_envelopes`: `$this->whenLoaded('envelopes', fn() => $this->envelopes->map(static fn($e): array => ['id' => $e->id, 'level' => $e->level->value, 'provider' => $e->provider, 'status' => $e->status, 'signer_name' => $e->signer_name, 'signed_at' => $e->signed_at?->toIso8601String(), 'document_hash' => $e->document_hash])->all())`
  - `comments`: `$this->whenLoaded('comments', fn() => $this->comments->map(static fn($c): array => ['author_type' => $c->author_type, 'author_name' => $c->author_name, 'body' => $c->body, 'created_at' => $c->created_at?->toIso8601String()])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/cpq/quotes/{id}`

- **Route Name**: `cpq.quotes.show`
- **Action**: `Modules\Quoting\Presentation\Http\Controllers\QuoteController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_quotes`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Quoting\Presentation\Http\Resources\CpqQuoteResource`
  - `id`: `$this->id`
  - `root_quote_id`: `$this->root_quote_id`
  - `parent_quote_id`: `$this->parent_quote_id`
  - `quote_number`: `$this->quote_number`
  - `revision`: `$this->revision`
  - `status`: `$this->status->value`
  - `jurisdiction`: `$this->jurisdiction`
  - `locale`: `$this->locale`
  - `contact_id`: `$this->contact_id`
  - `customer_name`: `$this->customer_name`
  - `customer_email`: `$this->customer_email`
  - `currency`: `$this->currency`
  - `valid_until`: `$this->valid_until?->toDateString()`
  - `payment_terms`: `$this->payment_terms`
  - `incoterms`: `$this->incoterms`
  - `cover_letter`: `$this->cover_letter`
  - `terms_and_conditions`: `$this->terms_and_conditions`
  - `header_discount_percent`: `$this->header_discount_percent`
  - `min_margin_percent`: `$this->min_margin_percent`
  - `requires_approval`: `$this->requires_approval`
  - `auto_convert`: `$this->auto_convert`
  - `auto_convert_target`: `$this->auto_convert_target?->value`
  - `signature_level`: `$this->signature_level->value`
  - `totals`: `['net' => $this->total_net, 'tax' => $this->total_tax, 'gross' => $this->total_gross, 'cost' => $this->total_cost, 'margin_percent' => $this->margin_percent]`
  - `snapshot_hash`: `$this->snapshot_hash`
  - `issued_at`: `$this->issued_at?->toIso8601String()`
  - `accepted_at`: `$this->accepted_at?->toIso8601String()`
  - `signed_document_hash`: `$this->signed_document_hash`
  - `audit_certificate_hash`: `$this->audit_certificate_hash`
  - `converted_sales_order_id`: `$this->converted_sales_order_id`
  - `sections`: `$this->whenLoaded('sections', fn() => $this->sections->map(static fn($s): array => ['id' => $s->id, 'title' => $s->title, 'description' => $s->description, 'page_break_before' => $s->page_break_before, 'discount_percent' => $s->discount_percent, 'sort_order' => $s->sort_order])->all())`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn($l): array => ['id' => $l->id, 'section_id' => $l->section_id, 'line_type' => $l->line_type->value, 'selection_mode' => $l->selection_mode->value, 'alternative_group' => $l->alternative_group, 'is_default_selected' => $l->is_default_selected, 'sku' => $l->sku, 'description' => $l->description, 'uom' => $l->uom, 'quantity' => $l->quantity, 'unit_price' => $l->unit_price, 'unit_cost' => $l->unit_cost, 'discount_percent' => $l->discount_percent, 'discount_fixed' => $l->discount_fixed, 'tier_prices' => $l->tier_prices, 'tax_rate' => $l->tax_rate, 'sort_order' => $l->sort_order])->all())`
  - `audit_events`: `$this->whenLoaded('auditEvents', fn() => $this->auditEvents->map(static fn($e): array => ['sequence' => $e->sequence, 'event' => $e->event, 'actor' => $e->actor, 'ip_address' => $e->ip_address, 'occurred_at' => $e->occurred_at->toIso8601String(), 'event_hash' => $e->event_hash])->all())`
  - `signature_envelopes`: `$this->whenLoaded('envelopes', fn() => $this->envelopes->map(static fn($e): array => ['id' => $e->id, 'level' => $e->level->value, 'provider' => $e->provider, 'status' => $e->status, 'signer_name' => $e->signer_name, 'signed_at' => $e->signed_at?->toIso8601String(), 'document_hash' => $e->document_hash])->all())`
  - `comments`: `$this->whenLoaded('comments', fn() => $this->comments->map(static fn($c): array => ['author_type' => $c->author_type, 'author_name' => $c->author_name, 'body' => $c->body, 'created_at' => $c->created_at?->toIso8601String()])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/cpq/quotes/{id}`

- **Route Name**: `cpq.quotes.update`
- **Action**: `Modules\Quoting\Presentation\Http\Controllers\QuoteController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_quotes`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Quoting\Presentation\Http\Requests\SaveQuoteRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `jurisdiction`: `['sometimes', Rule::in(['CH', 'IT', 'EU'])]`
    - `locale`: `['sometimes', Rule::in(['it-CH', 'de-CH', 'fr-CH', 'it-IT', 'en'])]`
    - `contact_id`: `['nullable', 'uuid']`
    - `sales_rep_id`: `['nullable', 'uuid']`
    - `customer_name`: `[$required, 'string', 'max:190']`
    - `customer_email`: `['nullable', 'email', 'max:190']`
    - `customer_phone`: `['nullable', 'string', 'max:40']`
    - `billing_address`: `['nullable', 'array']`
    - `shipping_address`: `['nullable', 'array']`
    - `currency`: `['sometimes', Rule::in(['CHF', 'EUR'])]`
    - `exchange_rate`: `['sometimes', 'numeric', 'gt:0']`
    - `valid_until`: `['nullable', 'date', 'after_or_equal:today']`
    - `payment_terms`: `['nullable', 'string', 'max:120']`
    - `incoterms`: `['nullable', 'string', 'max:12']`
    - `cover_letter`: `['nullable', 'string', 'max:20000']`
    - `terms_and_conditions`: `['nullable', 'string', 'max:50000']`
    - `header_discount_percent`: `['sometimes', 'numeric', 'between:0,100']`
    - `min_margin_percent`: `['nullable', 'numeric', 'between:-100,100']`
    - `auto_convert`: `['sometimes', 'boolean']`
    - `auto_convert_target`: `['nullable', Rule::enum(ConversionTarget::class)]`
    - `signature_level`: `['sometimes', Rule::enum(SignatureLevel::class)]`
    - `sections`: `['sometimes', 'array', 'max:100']`
    - `sections.*.id`: `['nullable', 'uuid']`
    - `sections.*.key`: `['required_with:sections', 'string', 'max:64']`
    - `sections.*.title`: `['required_with:sections', 'string', 'max:190']`
    - `sections.*.description`: `['nullable', 'string', 'max:5000']`
    - `sections.*.page_break_before`: `['sometimes', 'boolean']`
    - `sections.*.discount_percent`: `['sometimes', 'numeric', 'between:0,100']`
    - `lines`: `['sometimes', 'array', 'max:1000']`
    - `lines.*.id`: `['nullable', 'uuid']`
    - `lines.*.section_key`: `['nullable', 'string', 'max:64']`
    - `lines.*.line_type`: `['required_with:lines', Rule::enum(QuoteLineType::class)]`
    - `lines.*.selection_mode`: `['sometimes', Rule::enum(LineSelectionMode::class)]`
    - `lines.*.alternative_group`: `['nullable', 'string', 'max:64', 'required_if:lines.*.selection_mode,alternative_group']`
    - `lines.*.is_default_selected`: `['sometimes', 'boolean']`
    - `lines.*.product_id`: `['nullable', 'uuid']`
    - `lines.*.sku`: `['nullable', 'string', 'max:64']`
    - `lines.*.description`: `['required_with:lines', 'string', 'max:500']`
    - `lines.*.long_description`: `['nullable', 'string', 'max:5000']`
    - `lines.*.uom`: `['nullable', 'string', 'max:16']`
    - `lines.*.resource_role`: `['nullable', 'string', 'max:120']`
    - `lines.*.quantity`: `['sometimes', 'numeric', 'min:0']`
    - `lines.*.unit_price`: `['sometimes', 'numeric', 'min:0']`
    - `lines.*.unit_cost`: `['sometimes', 'numeric', 'min:0']`
    - `lines.*.discount_percent`: `['sometimes', 'numeric', 'between:0,100']`
    - `lines.*.discount_fixed`: `['sometimes', 'numeric', 'min:0']`
    - `lines.*.tier_prices`: `['nullable', 'array']`
    - `lines.*.tier_prices.*.min_qty`: `['required_with:lines.*.tier_prices', 'numeric', 'min:0']`
    - `lines.*.tier_prices.*.unit_price`: `['required_with:lines.*.tier_prices', 'numeric', 'min:0']`
    - `lines.*.tax_rate`: `['sometimes', 'numeric', 'between:0,100']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Quoting\Presentation\Http\Resources\CpqQuoteResource`
  - `id`: `$this->id`
  - `root_quote_id`: `$this->root_quote_id`
  - `parent_quote_id`: `$this->parent_quote_id`
  - `quote_number`: `$this->quote_number`
  - `revision`: `$this->revision`
  - `status`: `$this->status->value`
  - `jurisdiction`: `$this->jurisdiction`
  - `locale`: `$this->locale`
  - `contact_id`: `$this->contact_id`
  - `customer_name`: `$this->customer_name`
  - `customer_email`: `$this->customer_email`
  - `currency`: `$this->currency`
  - `valid_until`: `$this->valid_until?->toDateString()`
  - `payment_terms`: `$this->payment_terms`
  - `incoterms`: `$this->incoterms`
  - `cover_letter`: `$this->cover_letter`
  - `terms_and_conditions`: `$this->terms_and_conditions`
  - `header_discount_percent`: `$this->header_discount_percent`
  - `min_margin_percent`: `$this->min_margin_percent`
  - `requires_approval`: `$this->requires_approval`
  - `auto_convert`: `$this->auto_convert`
  - `auto_convert_target`: `$this->auto_convert_target?->value`
  - `signature_level`: `$this->signature_level->value`
  - `totals`: `['net' => $this->total_net, 'tax' => $this->total_tax, 'gross' => $this->total_gross, 'cost' => $this->total_cost, 'margin_percent' => $this->margin_percent]`
  - `snapshot_hash`: `$this->snapshot_hash`
  - `issued_at`: `$this->issued_at?->toIso8601String()`
  - `accepted_at`: `$this->accepted_at?->toIso8601String()`
  - `signed_document_hash`: `$this->signed_document_hash`
  - `audit_certificate_hash`: `$this->audit_certificate_hash`
  - `converted_sales_order_id`: `$this->converted_sales_order_id`
  - `sections`: `$this->whenLoaded('sections', fn() => $this->sections->map(static fn($s): array => ['id' => $s->id, 'title' => $s->title, 'description' => $s->description, 'page_break_before' => $s->page_break_before, 'discount_percent' => $s->discount_percent, 'sort_order' => $s->sort_order])->all())`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn($l): array => ['id' => $l->id, 'section_id' => $l->section_id, 'line_type' => $l->line_type->value, 'selection_mode' => $l->selection_mode->value, 'alternative_group' => $l->alternative_group, 'is_default_selected' => $l->is_default_selected, 'sku' => $l->sku, 'description' => $l->description, 'uom' => $l->uom, 'quantity' => $l->quantity, 'unit_price' => $l->unit_price, 'unit_cost' => $l->unit_cost, 'discount_percent' => $l->discount_percent, 'discount_fixed' => $l->discount_fixed, 'tier_prices' => $l->tier_prices, 'tax_rate' => $l->tax_rate, 'sort_order' => $l->sort_order])->all())`
  - `audit_events`: `$this->whenLoaded('auditEvents', fn() => $this->auditEvents->map(static fn($e): array => ['sequence' => $e->sequence, 'event' => $e->event, 'actor' => $e->actor, 'ip_address' => $e->ip_address, 'occurred_at' => $e->occurred_at->toIso8601String(), 'event_hash' => $e->event_hash])->all())`
  - `signature_envelopes`: `$this->whenLoaded('envelopes', fn() => $this->envelopes->map(static fn($e): array => ['id' => $e->id, 'level' => $e->level->value, 'provider' => $e->provider, 'status' => $e->status, 'signer_name' => $e->signer_name, 'signed_at' => $e->signed_at?->toIso8601String(), 'document_hash' => $e->document_hash])->all())`
  - `comments`: `$this->whenLoaded('comments', fn() => $this->comments->map(static fn($c): array => ['author_type' => $c->author_type, 'author_name' => $c->author_name, 'body' => $c->body, 'created_at' => $c->created_at?->toIso8601String()])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/cpq/quotes/{id}/approve-and-issue`

- **Route Name**: `cpq.quotes.approve-and-issue`
- **Action**: `Modules\Quoting\Presentation\Http\Controllers\QuoteController@approveAndIssue`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_quotes_admin`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Quoting\Presentation\Http\Requests\IssueQuoteRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `validity_days`: `['nullable', 'integer', 'between:1,365']`
    - `use_pin`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/cpq/quotes/{id}/compare/{otherId}`

- **Route Name**: `cpq.quotes.compare`
- **Action**: `Modules\Quoting\Presentation\Http\Controllers\QuoteController@compare`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_quotes`

#### Parametri di Route e Query String
- **Route Params**: `id`, `otherId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($handler->handle(new CompareQuoteRevisionsQuery($id, $otherId))))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/cpq/quotes/{id}/convert-to-invoice`

- **Route Name**: `cpq.quotes.convert-invoice`
- **Action**: `Modules\Quoting\Presentation\Http\Controllers\QuoteController@convertToInvoice`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_quotes`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Quoting\Presentation\Http\Requests\ConvertQuoteRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `down_payment_percent`: `['nullable', 'numeric', 'gt:0', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse(['invoice_id' => (string) $invoice->id, 'invoice_number' => $invoice->getAttribute('invoice_number'), 'is_deposit' => (bool) $invoice->is_deposit])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/cpq/quotes/{id}/convert-to-order`

- **Route Name**: `cpq.quotes.convert`
- **Action**: `Modules\Quoting\Presentation\Http\Controllers\QuoteController@convertToOrder`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_quotes`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(['sales_order_id' => (string) $order->id, 'order_number' => $order->getAttribute('order_number')])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/cpq/quotes/{id}/documents/{kind}`

- **Route Name**: `cpq.quotes.document`
- **Action**: `Modules\Quoting\Presentation\Http\Controllers\QuoteController@document`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_quotes`

#### Parametri di Route e Query String
- **Route Params**: `id`, `kind`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($path === null || !$disk->exists($path))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/cpq/quotes/{id}/issue`

- **Route Name**: `cpq.quotes.issue`
- **Action**: `Modules\Quoting\Presentation\Http\Controllers\QuoteController@issue`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_quotes`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Quoting\Presentation\Http\Requests\IssueQuoteRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `validity_days`: `['nullable', 'integer', 'between:1,365']`
    - `use_pin`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/cpq/quotes/{id}/reorder`

- **Route Name**: `cpq.quotes.reorder`
- **Action**: `Modules\Quoting\Presentation\Http\Controllers\QuoteController@reorder`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_quotes`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Quoting\Presentation\Http\Requests\ReorderQuoteRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `section_order`: `['present', 'array']`
    - `section_order.*`: `['uuid']`
    - `line_order`: `['present', 'array']`
    - `line_order.*.id`: `['required', 'uuid']`
    - `line_order.*.section_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Quoting\Presentation\Http\Resources\CpqQuoteResource`
  - `id`: `$this->id`
  - `root_quote_id`: `$this->root_quote_id`
  - `parent_quote_id`: `$this->parent_quote_id`
  - `quote_number`: `$this->quote_number`
  - `revision`: `$this->revision`
  - `status`: `$this->status->value`
  - `jurisdiction`: `$this->jurisdiction`
  - `locale`: `$this->locale`
  - `contact_id`: `$this->contact_id`
  - `customer_name`: `$this->customer_name`
  - `customer_email`: `$this->customer_email`
  - `currency`: `$this->currency`
  - `valid_until`: `$this->valid_until?->toDateString()`
  - `payment_terms`: `$this->payment_terms`
  - `incoterms`: `$this->incoterms`
  - `cover_letter`: `$this->cover_letter`
  - `terms_and_conditions`: `$this->terms_and_conditions`
  - `header_discount_percent`: `$this->header_discount_percent`
  - `min_margin_percent`: `$this->min_margin_percent`
  - `requires_approval`: `$this->requires_approval`
  - `auto_convert`: `$this->auto_convert`
  - `auto_convert_target`: `$this->auto_convert_target?->value`
  - `signature_level`: `$this->signature_level->value`
  - `totals`: `['net' => $this->total_net, 'tax' => $this->total_tax, 'gross' => $this->total_gross, 'cost' => $this->total_cost, 'margin_percent' => $this->margin_percent]`
  - `snapshot_hash`: `$this->snapshot_hash`
  - `issued_at`: `$this->issued_at?->toIso8601String()`
  - `accepted_at`: `$this->accepted_at?->toIso8601String()`
  - `signed_document_hash`: `$this->signed_document_hash`
  - `audit_certificate_hash`: `$this->audit_certificate_hash`
  - `converted_sales_order_id`: `$this->converted_sales_order_id`
  - `sections`: `$this->whenLoaded('sections', fn() => $this->sections->map(static fn($s): array => ['id' => $s->id, 'title' => $s->title, 'description' => $s->description, 'page_break_before' => $s->page_break_before, 'discount_percent' => $s->discount_percent, 'sort_order' => $s->sort_order])->all())`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn($l): array => ['id' => $l->id, 'section_id' => $l->section_id, 'line_type' => $l->line_type->value, 'selection_mode' => $l->selection_mode->value, 'alternative_group' => $l->alternative_group, 'is_default_selected' => $l->is_default_selected, 'sku' => $l->sku, 'description' => $l->description, 'uom' => $l->uom, 'quantity' => $l->quantity, 'unit_price' => $l->unit_price, 'unit_cost' => $l->unit_cost, 'discount_percent' => $l->discount_percent, 'discount_fixed' => $l->discount_fixed, 'tier_prices' => $l->tier_prices, 'tax_rate' => $l->tax_rate, 'sort_order' => $l->sort_order])->all())`
  - `audit_events`: `$this->whenLoaded('auditEvents', fn() => $this->auditEvents->map(static fn($e): array => ['sequence' => $e->sequence, 'event' => $e->event, 'actor' => $e->actor, 'ip_address' => $e->ip_address, 'occurred_at' => $e->occurred_at->toIso8601String(), 'event_hash' => $e->event_hash])->all())`
  - `signature_envelopes`: `$this->whenLoaded('envelopes', fn() => $this->envelopes->map(static fn($e): array => ['id' => $e->id, 'level' => $e->level->value, 'provider' => $e->provider, 'status' => $e->status, 'signer_name' => $e->signer_name, 'signed_at' => $e->signed_at?->toIso8601String(), 'document_hash' => $e->document_hash])->all())`
  - `comments`: `$this->whenLoaded('comments', fn() => $this->comments->map(static fn($c): array => ['author_type' => $c->author_type, 'author_name' => $c->author_name, 'body' => $c->body, 'created_at' => $c->created_at?->toIso8601String()])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/cpq/quotes/{id}/revisions`

- **Route Name**: `cpq.quotes.revisions`
- **Action**: `Modules\Quoting\Presentation\Http\Controllers\QuoteController@createRevision`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cpq_quotes`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 201, 401, 403, 404)
- **JsonResource**: `Modules\Quoting\Presentation\Http\Resources\CpqQuoteResource`
  - `id`: `$this->id`
  - `root_quote_id`: `$this->root_quote_id`
  - `parent_quote_id`: `$this->parent_quote_id`
  - `quote_number`: `$this->quote_number`
  - `revision`: `$this->revision`
  - `status`: `$this->status->value`
  - `jurisdiction`: `$this->jurisdiction`
  - `locale`: `$this->locale`
  - `contact_id`: `$this->contact_id`
  - `customer_name`: `$this->customer_name`
  - `customer_email`: `$this->customer_email`
  - `currency`: `$this->currency`
  - `valid_until`: `$this->valid_until?->toDateString()`
  - `payment_terms`: `$this->payment_terms`
  - `incoterms`: `$this->incoterms`
  - `cover_letter`: `$this->cover_letter`
  - `terms_and_conditions`: `$this->terms_and_conditions`
  - `header_discount_percent`: `$this->header_discount_percent`
  - `min_margin_percent`: `$this->min_margin_percent`
  - `requires_approval`: `$this->requires_approval`
  - `auto_convert`: `$this->auto_convert`
  - `auto_convert_target`: `$this->auto_convert_target?->value`
  - `signature_level`: `$this->signature_level->value`
  - `totals`: `['net' => $this->total_net, 'tax' => $this->total_tax, 'gross' => $this->total_gross, 'cost' => $this->total_cost, 'margin_percent' => $this->margin_percent]`
  - `snapshot_hash`: `$this->snapshot_hash`
  - `issued_at`: `$this->issued_at?->toIso8601String()`
  - `accepted_at`: `$this->accepted_at?->toIso8601String()`
  - `signed_document_hash`: `$this->signed_document_hash`
  - `audit_certificate_hash`: `$this->audit_certificate_hash`
  - `converted_sales_order_id`: `$this->converted_sales_order_id`
  - `sections`: `$this->whenLoaded('sections', fn() => $this->sections->map(static fn($s): array => ['id' => $s->id, 'title' => $s->title, 'description' => $s->description, 'page_break_before' => $s->page_break_before, 'discount_percent' => $s->discount_percent, 'sort_order' => $s->sort_order])->all())`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn($l): array => ['id' => $l->id, 'section_id' => $l->section_id, 'line_type' => $l->line_type->value, 'selection_mode' => $l->selection_mode->value, 'alternative_group' => $l->alternative_group, 'is_default_selected' => $l->is_default_selected, 'sku' => $l->sku, 'description' => $l->description, 'uom' => $l->uom, 'quantity' => $l->quantity, 'unit_price' => $l->unit_price, 'unit_cost' => $l->unit_cost, 'discount_percent' => $l->discount_percent, 'discount_fixed' => $l->discount_fixed, 'tier_prices' => $l->tier_prices, 'tax_rate' => $l->tax_rate, 'sort_order' => $l->sort_order])->all())`
  - `audit_events`: `$this->whenLoaded('auditEvents', fn() => $this->auditEvents->map(static fn($e): array => ['sequence' => $e->sequence, 'event' => $e->event, 'actor' => $e->actor, 'ip_address' => $e->ip_address, 'occurred_at' => $e->occurred_at->toIso8601String(), 'event_hash' => $e->event_hash])->all())`
  - `signature_envelopes`: `$this->whenLoaded('envelopes', fn() => $this->envelopes->map(static fn($e): array => ['id' => $e->id, 'level' => $e->level->value, 'provider' => $e->provider, 'status' => $e->status, 'signer_name' => $e->signer_name, 'signed_at' => $e->signed_at?->toIso8601String(), 'document_hash' => $e->document_hash])->all())`
  - `comments`: `$this->whenLoaded('comments', fn() => $this->comments->map(static fn($c): array => ['author_type' => $c->author_type, 'author_name' => $c->author_name, 'body' => $c->body, 'created_at' => $c->created_at?->toIso8601String()])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/public/proposals/{token}`

- **Route Name**: `cpq.public.show`
- **Action**: `Modules\Quoting\Presentation\Http\Controllers\PublicProposalController@show`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`

#### Parametri di Route e Query String
- **Route Params**: `token`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **Inline Response**: `successResponse($handler->handle(new GetPublicQuoteProposalQuery($token, $this->session($request), $request->ip()))))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/public/proposals/{token}/comments`

- **Route Name**: `cpq.public.comments`
- **Action**: `Modules\Quoting\Presentation\Http\Controllers\PublicProposalController@comment`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Illuminate\Routing\Middleware\ThrottleRequests:20,1`

#### Parametri di Route e Query String
- **Route Params**: `token`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Quoting\Presentation\Http\Requests\PublicProposalRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$method = 'rulesFor' . ucfirst((string) $this->route()?->getActionMethod());
return method_exists($this, $method) ? $this->{$method}() : [];`

#### Response Schema (Status: 200, 201, 404, 422)
- **Inline Response**: `successResponse(['id' => $comment->id], statusCode: Response::HTTP_CREATED)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/public/proposals/{token}/documents/{kind}`

- **Route Name**: `cpq.public.document`
- **Action**: `Modules\Quoting\Presentation\Http\Controllers\PublicProposalController@document`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`

#### Parametri di Route e Query String
- **Route Params**: `token`, `kind`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($path === null || !$disk->exists($path))`
  - Branch: `catch (QuoteAccessDeniedException)`
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/public/proposals/{token}/reject`

- **Route Name**: `cpq.public.reject`
- **Action**: `Modules\Quoting\Presentation\Http\Controllers\PublicProposalController@reject`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`

#### Parametri di Route e Query String
- **Route Params**: `token`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Quoting\Presentation\Http\Requests\PublicProposalRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$method = 'rulesFor' . ucfirst((string) $this->route()?->getActionMethod());
return method_exists($this, $method) ? $this->{$method}() : [];`

#### Response Schema (Status: 200, 404, 422)
- **Inline Response**: `successResponse(['status' => 'rejected'])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/public/proposals/{token}/selections`

- **Route Name**: `cpq.public.selections`
- **Action**: `Modules\Quoting\Presentation\Http\Controllers\PublicProposalController@selections`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`

#### Parametri di Route e Query String
- **Route Params**: `token`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Quoting\Presentation\Http\Requests\PublicProposalRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$method = 'rulesFor' . ucfirst((string) $this->route()?->getActionMethod());
return method_exists($this, $method) ? $this->{$method}() : [];`

#### Response Schema (Status: 200, 404, 422)
- **Inline Response**: `successResponse($handler->handle(new UpdateCustomerQuoteSelectionsCommand($token, $this->session($request), array_map(static fn($v): bool => (bool) $v, (array) $request->validated('selections')), $request->ip()))))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/public/proposals/{token}/signature`

- **Route Name**: `cpq.public.signature`
- **Action**: `Modules\Quoting\Presentation\Http\Controllers\PublicProposalController@initiateSignature`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Illuminate\Routing\Middleware\ThrottleRequests:10,1`

#### Parametri di Route e Query String
- **Route Params**: `token`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Quoting\Presentation\Http\Requests\PublicProposalRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$method = 'rulesFor' . ucfirst((string) $this->route()?->getActionMethod());
return method_exists($this, $method) ? $this->{$method}() : [];`

#### Response Schema (Status: 200, 404, 422)
- **Inline Response**: `successResponse($handler->handle(new InitiateQuoteSignatureCommand($token, $this->session($request), (string) $data['signer_name'], $data['signer_role'] ?? null, $data['signer_email'] ?? null, $data['signer_phone'] ?? null, (string) ($data['otp_channel'] ?? 'email'), true, $request->ip(), $request->userAgent()))))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/public/proposals/{token}/signature/complete`

- **Route Name**: `cpq.public.signature.complete`
- **Action**: `Modules\Quoting\Presentation\Http\Controllers\PublicProposalController@completeSignature`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Illuminate\Routing\Middleware\ThrottleRequests:10,1`

#### Parametri di Route e Query String
- **Route Params**: `token`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Quoting\Presentation\Http\Requests\PublicProposalRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$method = 'rulesFor' . ucfirst((string) $this->route()?->getActionMethod());
return method_exists($this, $method) ? $this->{$method}() : [];`

#### Response Schema (Status: 200, 404, 422)
- **Inline Response**: `successResponse($handler->handle(new CompleteQuoteSignatureCommand($token, $this->session($request), (string) $request->validated('envelope_id'), ['otp' => (string) $request->validated('otp')], $request->ip(), $request->userAgent()))))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/public/proposals/{token}/verify-pin`

- **Route Name**: `cpq.public.pin`
- **Action**: `Modules\Quoting\Presentation\Http\Controllers\PublicProposalController@verifyPin`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Illuminate\Routing\Middleware\ThrottleRequests:10,1`

#### Parametri di Route e Query String
- **Route Params**: `token`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Quoting\Presentation\Http\Requests\PublicProposalRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$method = 'rulesFor' . ucfirst((string) $this->route()?->getActionMethod());
return method_exists($this, $method) ? $this->{$method}() : [];`

#### Response Schema (Status: 200, 404, 422)
- **Inline Response**: `successResponse(['session' => $handler->handle(new VerifyPublicQuoteAccessCommand($token, (string) $request->validated('pin'), $request->ip()))]))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/public/signature-webhooks`

- **Route Name**: `cpq.public.webhook`
- **Action**: `Modules\Quoting\Presentation\Http\Controllers\PublicProposalController@webhook`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 403)
- **Inline Response**: `successResponse($handler->handleWebhook($reference, $payload, (string) $request->header('X-Signature', ''), $request->ip()))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (QuoteAccessDeniedException)`
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

