# Modulo: PUBLIC ADMINISTRATION

Totale endpoint: **15**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `POST` | `/api/v1/public-administration/contacts/{contact}/verify-ipa` | `public-administration.contacts.verify-ipa` | `Modules\PublicAdministration\Http\Controllers\IpaController@verifyContact` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/public-administration/dictionary` | `public-administration.dictionary` | `Modules\PublicAdministration\Http\Controllers\DictionaryController@dictionary` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/public-administration/invoices/{invoice}/validation` | `public-administration.invoices.validation` | `Modules\PublicAdministration\Http\Controllers\InvoiceValidationController@validation` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/public-administration/ipa/import` | `public-administration.ipa.import` | `Modules\PublicAdministration\Http\Controllers\IpaController@import` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/public-administration/ipa/lookup` | `public-administration.ipa.lookup` | `Modules\PublicAdministration\Http\Controllers\IpaController@lookup` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/public-administration/ipa/search` | `public-administration.ipa.search` | `Modules\PublicAdministration\Http\Controllers\IpaController@search` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/public-administration/nso/orders` | `public-administration.nso.orders.index` | `Modules\PublicAdministration\Http\Controllers\NsoOrderController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/public-administration/nso/orders/import` | `public-administration.nso.orders.import` | `Modules\PublicAdministration\Http\Controllers\NsoOrderController@import` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/public-administration/nso/orders/{order}` | `public-administration.nso.orders.show` | `Modules\PublicAdministration\Http\Controllers\NsoOrderController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/public-administration/nso/orders/{order}/invoice` | `public-administration.nso.orders.invoice` | `Modules\PublicAdministration\Http\Controllers\NsoOrderController@invoice` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/public-administration/nso/orders/{order}/resolve` | `public-administration.nso.orders.resolve` | `Modules\PublicAdministration\Http\Controllers\NsoOrderController@resolve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/public-administration/nso/orders/{order}/respond` | `public-administration.nso.orders.respond` | `Modules\PublicAdministration\Http\Controllers\NsoOrderController@respond` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/public-administration/nso/summary` | `public-administration.nso.summary` | `Modules\PublicAdministration\Http\Controllers\DictionaryController@summary` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/public-administration/split-payment/preview` | `public-administration.split-payment.preview` | `Modules\PublicAdministration\Http\Controllers\InvoiceValidationController@splitPaymentPreview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/webhooks/nso/orders/{tenant}` | `public-administration.nso.webhook` | `Modules\PublicAdministration\Http\Controllers\NsoWebhookController` | `api, Illuminate\Routing\Middleware\ThrottleRequests:120,1` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `POST /api/v1/public-administration/contacts/{contact}/verify-ipa`

- **Route Name**: `public-administration.contacts.verify-ipa`
- **Action**: `Modules\PublicAdministration\Http\Controllers\IpaController@verifyContact`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `contact`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `App\Http\Resources\ContactResource`
  - `__spread_0__`: `app(CustomFieldPresenter::class)->present(CustomFieldEntity::Customer, $this->resource)`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `type`: `$this->type`
  - `legal_type`: `$this->legal_type`
  - `country`: `$this->country`
  - `company_name`: `$this->company_name`
  - `first_name`: `$this->first_name`
  - `last_name`: `$this->last_name`
  - `email`: `$this->email`
  - `phone`: `$this->phone`
  - `vat_number`: `$this->vat_number`
  - `fiscal_code`: `$this->fiscal_code`
  - `uid_number`: `$this->uid_number`
  - `eori_number`: `$this->eori_number`
  - `default_incoterm`: `$this->default_incoterm`
  - `sdi_code`: `$this->sdi_code`
  - `pec`: `$this->pec`
  - `is_public_administration`: `(bool) $this->is_public_administration`
  - `is_healthcare_entity`: `(bool) $this->is_healthcare_entity`
  - `ipa_office_name`: `$this->ipa_office_name`
  - `ipa_administration_name`: `$this->ipa_administration_name`
  - `ipa_status`: `$this->ipa_status`
  - `ipa_verified_at`: `$this->ipa_verified_at?->toIso8601String()`
  - `nso_endpoint_id`: `$this->nso_endpoint_id`
  - `document_language`: `$this->document_language`
  - `iban`: `$this->maskedFor($request, $this->iban)`
  - `qr_iban`: `$this->maskedFor($request, $this->qr_iban)`
  - `payment_terms_days`: `$this->payment_terms_days`
  - `parent_id`: `$this->parent_id`
  - `hierarchy_type`: `$this->hierarchy_type`
  - `ebill_recipient_id`: `$this->ebill_recipient_id`
  - `ebill_status`: `$this->ebill_status ?? 'unknown'`
  - `ebill_channel_type`: `$this->ebill_channel_type`
  - `ebill_verified_at`: `$this->ebill_verified_at?->toISOString()`
  - `ebill_opt_in_preferred`: `(bool) $this->ebill_opt_in_preferred`
  - `fiscal_verified_at`: `$this->fiscal_verified_at?->toISOString()`
  - `fiscal_verification_source`: `$this->fiscal_verification_source`
  - `registry_source`: `$this->registry_source`
  - `rea_number_province`: `$this->rea_number_province`
  - `share_capital`: `$this->share_capital`
  - `legal_form`: `$this->legal_form`
  - `vat_active_status`: `$this->vat_active_status`
  - `registry_last_verified_at`: `$this->registry_last_verified_at?->toISOString()`
  - `addresses`: `ContactAddressResource::collection($this->whenLoaded('addresses'))`
  - `persons`: `ContactPersonResource::collection($this->whenLoaded('persons'))`
  - `created_at`: `$this->created_at?->toISOString()`
  - `updated_at`: `$this->updated_at?->toISOString()`
  - **Nested Resource `App\Http\Resources\ContactAddressResource`**:
    - `id`: `$this->id`
    - `contact_id`: `$this->contact_id`
    - `type`: `$this->type`
    - `label`: `$this->label`
    - `recipient_name`: `$this->recipient_name`
    - `is_default`: `(bool) $this->is_default`
    - `notes`: `$this->notes`
    - `street`: `$this->street`
    - `house_number`: `$this->house_number`
    - `postal_code`: `$this->postal_code`
    - `city`: `$this->city`
    - `state_canton`: `$this->state_canton`
    - `country`: `$this->country`
    - `created_at`: `$this->created_at?->toISOString()`
    - `updated_at`: `$this->updated_at?->toISOString()`
  - **Nested Resource `App\Http\Resources\ContactPersonResource`**:
    - `id`: `$this->id`
    - `contact_id`: `$this->contact_id`
    - `first_name`: `$this->first_name`
    - `last_name`: `$this->last_name`
    - `job_title`: `$this->job_title`
    - `role`: `$this->role`
    - `email`: `$this->email`
    - `phone`: `$this->phone`
    - `mobile`: `$this->mobile`
    - `language`: `$this->language`
    - `is_primary`: `(bool) $this->is_primary`
    - `notes`: `$this->notes`
    - `created_at`: `$this->created_at?->toISOString()`
    - `updated_at`: `$this->updated_at?->toISOString()`
- **JsonResource**: `Modules\PublicAdministration\Http\Resources\IpaOfficeResource`
  - `id`: `$this->id`
  - `office_code`: `$this->office_code`
  - `office_name`: `$this->office_name`
  - `administration_code`: `$this->administration_code`
  - `administration_name`: `$this->administration_name`
  - `fiscal_code`: `$this->fiscal_code`
  - `city`: `$this->city`
  - `province`: `$this->province`
  - `pec`: `$this->pec`
  - `is_healthcare`: `(bool) $this->is_healthcare`
  - `e_invoicing_active`: `(bool) $this->e_invoicing_active`
  - `split_payment_applicable`: `$this->split_payment_applicable`
  - `status`: `$this->status`
  - `source`: `$this->source`
  - `synced_at`: `$this->synced_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/public-administration/dictionary`

- **Route Name**: `public-administration.dictionary`
- **Action**: `Modules\PublicAdministration\Http\Controllers\DictionaryController@dictionary`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['locale' => $locale, 'texts' => $dictionary->texts($locale), 'catalogs' => ['cig_exemption_reasons' => CigExemptionReason::values(), 'reference_blocks' => PaReferenceBlock::values(), 'nso_statuses' => NsoOrderStatus::values(), 'nso_cycles' => NsoCycle::values(), 'nso_match_statuses' => NsoMatchStatus::values(), 'nso_actions' => NsoResponseAction::values()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/public-administration/invoices/{invoice}/validation`

- **Route Name**: `public-administration.invoices.validation`
- **Action**: `Modules\PublicAdministration\Http\Controllers\InvoiceValidationController@validation`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `invoice`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($result, $this->message($result['valid'] ? 'invoice_valid' : 'invoice_blocked'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/public-administration/ipa/import`

- **Route Name**: `public-administration.ipa.import`
- **Action**: `Modules\PublicAdministration\Http\Controllers\IpaController@import`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PublicAdministration\Http\Requests\ImportIpaRegistryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `file`: `['required', 'file', 'max:51200', 'extensions:txt,csv,tsv']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($counts, $this->message('ipa_imported'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/public-administration/ipa/lookup`

- **Route Name**: `public-administration.ipa.lookup`
- **Action**: `Modules\PublicAdministration\Http\Controllers\IpaController@lookup`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PublicAdministration\Http\Requests\LookupIpaRequest`
  - `authorize()`: `return true;`
  - `prepareForValidation()`: `if (is_string($this->query('code'))) {
    $this->merge(['code' => PaCodeValidator::normalize($this->query('code'))]);
}`
  - **Regole**:
    - `code`: `['required', 'string', new ValidPaCode('ipa')]`
    - `refresh`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\PublicAdministration\Http\Resources\IpaOfficeResource`
  - `id`: `$this->id`
  - `office_code`: `$this->office_code`
  - `office_name`: `$this->office_name`
  - `administration_code`: `$this->administration_code`
  - `administration_name`: `$this->administration_name`
  - `fiscal_code`: `$this->fiscal_code`
  - `city`: `$this->city`
  - `province`: `$this->province`
  - `pec`: `$this->pec`
  - `is_healthcare`: `(bool) $this->is_healthcare`
  - `e_invoicing_active`: `(bool) $this->e_invoicing_active`
  - `split_payment_applicable`: `$this->split_payment_applicable`
  - `status`: `$this->status`
  - `source`: `$this->source`
  - `synced_at`: `$this->synced_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/public-administration/ipa/search`

- **Route Name**: `public-administration.ipa.search`
- **Action**: `Modules\PublicAdministration\Http\Controllers\IpaController@search`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PublicAdministration\Http\Requests\SearchIpaRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `q`: `['required', 'string', 'min:2', 'max:100']`
    - `limit`: `['nullable', 'integer', 'min:1', 'max:25']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\PublicAdministration\Http\Resources\IpaOfficeResource`
  - `id`: `$this->id`
  - `office_code`: `$this->office_code`
  - `office_name`: `$this->office_name`
  - `administration_code`: `$this->administration_code`
  - `administration_name`: `$this->administration_name`
  - `fiscal_code`: `$this->fiscal_code`
  - `city`: `$this->city`
  - `province`: `$this->province`
  - `pec`: `$this->pec`
  - `is_healthcare`: `(bool) $this->is_healthcare`
  - `e_invoicing_active`: `(bool) $this->e_invoicing_active`
  - `split_payment_applicable`: `$this->split_payment_applicable`
  - `status`: `$this->status`
  - `source`: `$this->source`
  - `synced_at`: `$this->synced_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/public-administration/nso/orders`

- **Route Name**: `public-administration.nso.orders.index`
- **Action**: `Modules\PublicAdministration\Http\Controllers\NsoOrderController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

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

### `POST /api/v1/public-administration/nso/orders/import`

- **Route Name**: `public-administration.nso.orders.import`
- **Action**: `Modules\PublicAdministration\Http\Controllers\NsoOrderController@import`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PublicAdministration\Http\Requests\ImportNsoOrderRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `xml`: `['required_without:file', 'nullable', 'string', 'max:5000000']`
    - `file`: `['required_without:xml', 'nullable', 'file', 'max:5120', 'extensions:xml']`
    - `cycle`: `['nullable', Rule::enum(NsoCycle::class)]`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\PublicAdministration\Http\Resources\NsoOrderResource`
  - `id`: `$this->id`
  - `contact_id`: `$this->contact_id`
  - `sales_order_id`: `$this->sales_order_id`
  - `invoice_id`: `$this->invoice_id`
  - `related_order_id`: `$this->related_order_id`
  - `document_kind`: `$this->document_kind`
  - `cycle`: `$this->cycle`
  - `status`: `$this->status`
  - `match_status`: `$this->match_status`
  - `unmatched_reasons`: `$this->unmatched_reasons ?? []`
  - `order_id`: `$this->order_id`
  - `issue_date`: `$this->issue_date->toDateString()`
  - `buyer_endpoint_id`: `$this->buyer_endpoint_id`
  - `supplier_endpoint_id`: `$this->supplier_endpoint_id`
  - `agreement_code`: `$this->agreement_code`
  - `triplet`: `$this->triplet`
  - `cig`: `$this->cig`
  - `cup`: `$this->cup`
  - `buyer_name`: `$this->buyer_name`
  - `buyer_vat`: `$this->buyer_vat`
  - `buyer_fiscal_code`: `$this->buyer_fiscal_code`
  - `buyer_ipa_code`: `$this->buyer_ipa_code`
  - `delivery`: `['name' => $this->delivery_name, 'street' => $this->delivery_street, 'postal_code' => $this->delivery_postal_code, 'city' => $this->delivery_city, 'country' => $this->delivery_country, 'requested_date' => $this->requested_delivery_date?->toDateString()]`
  - `currency`: `$this->currency`
  - `total_net`: `(string) $this->total_net`
  - `total_gross`: `(string) $this->total_gross`
  - `note`: `$this->note`
  - `received_via`: `$this->received_via`
  - `response_code`: `$this->response_code`
  - `response_note`: `$this->response_note`
  - `responded_at`: `$this->responded_at?->toIso8601String()`
  - `lines_count`: `$this->whenCounted('lines')`
  - `lines`: `NsoOrderLineResource::collection($this->whenLoaded('lines'))`
  - `events`: `NsoOrderEventResource::collection($this->whenLoaded('events'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\PublicAdministration\Http\Resources\NsoOrderLineResource`**:
    - `id`: `$this->id`
    - `line_id`: `$this->line_id`
    - `position`: `$this->position`
    - `description`: `$this->description`
    - `item_name`: `$this->item_name`
    - `quantity`: `(string) $this->quantity`
    - `unit_code`: `$this->unit_code`
    - `unit_price`: `(string) $this->unit_price`
    - `line_total`: `(string) $this->line_total`
    - `vat_rate`: `(string) $this->vat_rate`
    - `aic_code`: `$this->aic_code`
    - `dm_code`: `$this->dm_code`
    - `cpv_code`: `$this->cpv_code`
    - `gtin`: `$this->gtin`
    - `supplier_item_code`: `$this->supplier_item_code`
    - `buyer_item_code`: `$this->buyer_item_code`
    - `cig`: `$this->cig`
    - `cup`: `$this->cup`
    - `product_id`: `$this->product_id`
    - `match_status`: `$this->match_status`
    - `matched_by`: `$this->matched_by`
    - `sales_order_item_id`: `$this->sales_order_item_id`
  - **Nested Resource `Modules\PublicAdministration\Http\Resources\NsoOrderEventResource`**:
    - `id`: `$this->id`
    - `type`: `$this->type`
    - `from_status`: `$this->from_status`
    - `to_status`: `$this->to_status`
    - `user_id`: `$this->user_id`
    - `payload`: `$this->payload`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['lines', 'events']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/public-administration/nso/orders/{order}`

- **Route Name**: `public-administration.nso.orders.show`
- **Action**: `Modules\PublicAdministration\Http\Controllers\NsoOrderController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `order`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\PublicAdministration\Http\Resources\NsoOrderResource`
  - `id`: `$this->id`
  - `contact_id`: `$this->contact_id`
  - `sales_order_id`: `$this->sales_order_id`
  - `invoice_id`: `$this->invoice_id`
  - `related_order_id`: `$this->related_order_id`
  - `document_kind`: `$this->document_kind`
  - `cycle`: `$this->cycle`
  - `status`: `$this->status`
  - `match_status`: `$this->match_status`
  - `unmatched_reasons`: `$this->unmatched_reasons ?? []`
  - `order_id`: `$this->order_id`
  - `issue_date`: `$this->issue_date->toDateString()`
  - `buyer_endpoint_id`: `$this->buyer_endpoint_id`
  - `supplier_endpoint_id`: `$this->supplier_endpoint_id`
  - `agreement_code`: `$this->agreement_code`
  - `triplet`: `$this->triplet`
  - `cig`: `$this->cig`
  - `cup`: `$this->cup`
  - `buyer_name`: `$this->buyer_name`
  - `buyer_vat`: `$this->buyer_vat`
  - `buyer_fiscal_code`: `$this->buyer_fiscal_code`
  - `buyer_ipa_code`: `$this->buyer_ipa_code`
  - `delivery`: `['name' => $this->delivery_name, 'street' => $this->delivery_street, 'postal_code' => $this->delivery_postal_code, 'city' => $this->delivery_city, 'country' => $this->delivery_country, 'requested_date' => $this->requested_delivery_date?->toDateString()]`
  - `currency`: `$this->currency`
  - `total_net`: `(string) $this->total_net`
  - `total_gross`: `(string) $this->total_gross`
  - `note`: `$this->note`
  - `received_via`: `$this->received_via`
  - `response_code`: `$this->response_code`
  - `response_note`: `$this->response_note`
  - `responded_at`: `$this->responded_at?->toIso8601String()`
  - `lines_count`: `$this->whenCounted('lines')`
  - `lines`: `NsoOrderLineResource::collection($this->whenLoaded('lines'))`
  - `events`: `NsoOrderEventResource::collection($this->whenLoaded('events'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\PublicAdministration\Http\Resources\NsoOrderLineResource`**:
    - `id`: `$this->id`
    - `line_id`: `$this->line_id`
    - `position`: `$this->position`
    - `description`: `$this->description`
    - `item_name`: `$this->item_name`
    - `quantity`: `(string) $this->quantity`
    - `unit_code`: `$this->unit_code`
    - `unit_price`: `(string) $this->unit_price`
    - `line_total`: `(string) $this->line_total`
    - `vat_rate`: `(string) $this->vat_rate`
    - `aic_code`: `$this->aic_code`
    - `dm_code`: `$this->dm_code`
    - `cpv_code`: `$this->cpv_code`
    - `gtin`: `$this->gtin`
    - `supplier_item_code`: `$this->supplier_item_code`
    - `buyer_item_code`: `$this->buyer_item_code`
    - `cig`: `$this->cig`
    - `cup`: `$this->cup`
    - `product_id`: `$this->product_id`
    - `match_status`: `$this->match_status`
    - `matched_by`: `$this->matched_by`
    - `sales_order_item_id`: `$this->sales_order_item_id`
  - **Nested Resource `Modules\PublicAdministration\Http\Resources\NsoOrderEventResource`**:
    - `id`: `$this->id`
    - `type`: `$this->type`
    - `from_status`: `$this->from_status`
    - `to_status`: `$this->to_status`
    - `user_id`: `$this->user_id`
    - `payload`: `$this->payload`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['lines', 'events']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/public-administration/nso/orders/{order}/invoice`

- **Route Name**: `public-administration.nso.orders.invoice`
- **Action**: `Modules\PublicAdministration\Http\Controllers\NsoOrderController@invoice`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `order`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 201, 401, 403, 404)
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
- **JsonResource**: `Modules\PublicAdministration\Http\Resources\NsoOrderResource`
  - `id`: `$this->id`
  - `contact_id`: `$this->contact_id`
  - `sales_order_id`: `$this->sales_order_id`
  - `invoice_id`: `$this->invoice_id`
  - `related_order_id`: `$this->related_order_id`
  - `document_kind`: `$this->document_kind`
  - `cycle`: `$this->cycle`
  - `status`: `$this->status`
  - `match_status`: `$this->match_status`
  - `unmatched_reasons`: `$this->unmatched_reasons ?? []`
  - `order_id`: `$this->order_id`
  - `issue_date`: `$this->issue_date->toDateString()`
  - `buyer_endpoint_id`: `$this->buyer_endpoint_id`
  - `supplier_endpoint_id`: `$this->supplier_endpoint_id`
  - `agreement_code`: `$this->agreement_code`
  - `triplet`: `$this->triplet`
  - `cig`: `$this->cig`
  - `cup`: `$this->cup`
  - `buyer_name`: `$this->buyer_name`
  - `buyer_vat`: `$this->buyer_vat`
  - `buyer_fiscal_code`: `$this->buyer_fiscal_code`
  - `buyer_ipa_code`: `$this->buyer_ipa_code`
  - `delivery`: `['name' => $this->delivery_name, 'street' => $this->delivery_street, 'postal_code' => $this->delivery_postal_code, 'city' => $this->delivery_city, 'country' => $this->delivery_country, 'requested_date' => $this->requested_delivery_date?->toDateString()]`
  - `currency`: `$this->currency`
  - `total_net`: `(string) $this->total_net`
  - `total_gross`: `(string) $this->total_gross`
  - `note`: `$this->note`
  - `received_via`: `$this->received_via`
  - `response_code`: `$this->response_code`
  - `response_note`: `$this->response_note`
  - `responded_at`: `$this->responded_at?->toIso8601String()`
  - `lines_count`: `$this->whenCounted('lines')`
  - `lines`: `NsoOrderLineResource::collection($this->whenLoaded('lines'))`
  - `events`: `NsoOrderEventResource::collection($this->whenLoaded('events'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\PublicAdministration\Http\Resources\NsoOrderLineResource`**:
    - `id`: `$this->id`
    - `line_id`: `$this->line_id`
    - `position`: `$this->position`
    - `description`: `$this->description`
    - `item_name`: `$this->item_name`
    - `quantity`: `(string) $this->quantity`
    - `unit_code`: `$this->unit_code`
    - `unit_price`: `(string) $this->unit_price`
    - `line_total`: `(string) $this->line_total`
    - `vat_rate`: `(string) $this->vat_rate`
    - `aic_code`: `$this->aic_code`
    - `dm_code`: `$this->dm_code`
    - `cpv_code`: `$this->cpv_code`
    - `gtin`: `$this->gtin`
    - `supplier_item_code`: `$this->supplier_item_code`
    - `buyer_item_code`: `$this->buyer_item_code`
    - `cig`: `$this->cig`
    - `cup`: `$this->cup`
    - `product_id`: `$this->product_id`
    - `match_status`: `$this->match_status`
    - `matched_by`: `$this->matched_by`
    - `sales_order_item_id`: `$this->sales_order_item_id`
  - **Nested Resource `Modules\PublicAdministration\Http\Resources\NsoOrderEventResource`**:
    - `id`: `$this->id`
    - `type`: `$this->type`
    - `from_status`: `$this->from_status`
    - `to_status`: `$this->to_status`
    - `user_id`: `$this->user_id`
    - `payload`: `$this->payload`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'items'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/public-administration/nso/orders/{order}/resolve`

- **Route Name**: `public-administration.nso.orders.resolve`
- **Action**: `Modules\PublicAdministration\Http\Controllers\NsoOrderController@resolve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `order`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PublicAdministration\Http\Requests\ResolveNsoOrderRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `contact_id`: `['nullable', 'uuid', $own('contacts')]`
    - `lines`: `['nullable', 'array']`
    - `lines.*`: `['required', 'uuid', $own('products')]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\PublicAdministration\Http\Resources\NsoOrderResource`
  - `id`: `$this->id`
  - `contact_id`: `$this->contact_id`
  - `sales_order_id`: `$this->sales_order_id`
  - `invoice_id`: `$this->invoice_id`
  - `related_order_id`: `$this->related_order_id`
  - `document_kind`: `$this->document_kind`
  - `cycle`: `$this->cycle`
  - `status`: `$this->status`
  - `match_status`: `$this->match_status`
  - `unmatched_reasons`: `$this->unmatched_reasons ?? []`
  - `order_id`: `$this->order_id`
  - `issue_date`: `$this->issue_date->toDateString()`
  - `buyer_endpoint_id`: `$this->buyer_endpoint_id`
  - `supplier_endpoint_id`: `$this->supplier_endpoint_id`
  - `agreement_code`: `$this->agreement_code`
  - `triplet`: `$this->triplet`
  - `cig`: `$this->cig`
  - `cup`: `$this->cup`
  - `buyer_name`: `$this->buyer_name`
  - `buyer_vat`: `$this->buyer_vat`
  - `buyer_fiscal_code`: `$this->buyer_fiscal_code`
  - `buyer_ipa_code`: `$this->buyer_ipa_code`
  - `delivery`: `['name' => $this->delivery_name, 'street' => $this->delivery_street, 'postal_code' => $this->delivery_postal_code, 'city' => $this->delivery_city, 'country' => $this->delivery_country, 'requested_date' => $this->requested_delivery_date?->toDateString()]`
  - `currency`: `$this->currency`
  - `total_net`: `(string) $this->total_net`
  - `total_gross`: `(string) $this->total_gross`
  - `note`: `$this->note`
  - `received_via`: `$this->received_via`
  - `response_code`: `$this->response_code`
  - `response_note`: `$this->response_note`
  - `responded_at`: `$this->responded_at?->toIso8601String()`
  - `lines_count`: `$this->whenCounted('lines')`
  - `lines`: `NsoOrderLineResource::collection($this->whenLoaded('lines'))`
  - `events`: `NsoOrderEventResource::collection($this->whenLoaded('events'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\PublicAdministration\Http\Resources\NsoOrderLineResource`**:
    - `id`: `$this->id`
    - `line_id`: `$this->line_id`
    - `position`: `$this->position`
    - `description`: `$this->description`
    - `item_name`: `$this->item_name`
    - `quantity`: `(string) $this->quantity`
    - `unit_code`: `$this->unit_code`
    - `unit_price`: `(string) $this->unit_price`
    - `line_total`: `(string) $this->line_total`
    - `vat_rate`: `(string) $this->vat_rate`
    - `aic_code`: `$this->aic_code`
    - `dm_code`: `$this->dm_code`
    - `cpv_code`: `$this->cpv_code`
    - `gtin`: `$this->gtin`
    - `supplier_item_code`: `$this->supplier_item_code`
    - `buyer_item_code`: `$this->buyer_item_code`
    - `cig`: `$this->cig`
    - `cup`: `$this->cup`
    - `product_id`: `$this->product_id`
    - `match_status`: `$this->match_status`
    - `matched_by`: `$this->matched_by`
    - `sales_order_item_id`: `$this->sales_order_item_id`
  - **Nested Resource `Modules\PublicAdministration\Http\Resources\NsoOrderEventResource`**:
    - `id`: `$this->id`
    - `type`: `$this->type`
    - `from_status`: `$this->from_status`
    - `to_status`: `$this->to_status`
    - `user_id`: `$this->user_id`
    - `payload`: `$this->payload`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'events'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/public-administration/nso/orders/{order}/respond`

- **Route Name**: `public-administration.nso.orders.respond`
- **Action**: `Modules\PublicAdministration\Http\Controllers\NsoOrderController@respond`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `order`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PublicAdministration\Http\Requests\RespondNsoOrderRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `action`: `['required', Rule::enum(NsoResponseAction::class)]`
    - `note`: `['nullable', 'string', 'max:1000', 'required_if:action,reject', 'required_if:action,cancel']`
    - `lines`: `['nullable', 'array', 'required_if:action,change']`
    - `lines.*.line_id`: `['required', 'string', 'max:20']`
    - `lines.*.quantity`: `['required', 'numeric', 'gt:0']`
    - `lines.*.unit_price`: `['required', 'numeric', 'min:0']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\PublicAdministration\Http\Resources\NsoOrderResource`
  - `id`: `$this->id`
  - `contact_id`: `$this->contact_id`
  - `sales_order_id`: `$this->sales_order_id`
  - `invoice_id`: `$this->invoice_id`
  - `related_order_id`: `$this->related_order_id`
  - `document_kind`: `$this->document_kind`
  - `cycle`: `$this->cycle`
  - `status`: `$this->status`
  - `match_status`: `$this->match_status`
  - `unmatched_reasons`: `$this->unmatched_reasons ?? []`
  - `order_id`: `$this->order_id`
  - `issue_date`: `$this->issue_date->toDateString()`
  - `buyer_endpoint_id`: `$this->buyer_endpoint_id`
  - `supplier_endpoint_id`: `$this->supplier_endpoint_id`
  - `agreement_code`: `$this->agreement_code`
  - `triplet`: `$this->triplet`
  - `cig`: `$this->cig`
  - `cup`: `$this->cup`
  - `buyer_name`: `$this->buyer_name`
  - `buyer_vat`: `$this->buyer_vat`
  - `buyer_fiscal_code`: `$this->buyer_fiscal_code`
  - `buyer_ipa_code`: `$this->buyer_ipa_code`
  - `delivery`: `['name' => $this->delivery_name, 'street' => $this->delivery_street, 'postal_code' => $this->delivery_postal_code, 'city' => $this->delivery_city, 'country' => $this->delivery_country, 'requested_date' => $this->requested_delivery_date?->toDateString()]`
  - `currency`: `$this->currency`
  - `total_net`: `(string) $this->total_net`
  - `total_gross`: `(string) $this->total_gross`
  - `note`: `$this->note`
  - `received_via`: `$this->received_via`
  - `response_code`: `$this->response_code`
  - `response_note`: `$this->response_note`
  - `responded_at`: `$this->responded_at?->toIso8601String()`
  - `lines_count`: `$this->whenCounted('lines')`
  - `lines`: `NsoOrderLineResource::collection($this->whenLoaded('lines'))`
  - `events`: `NsoOrderEventResource::collection($this->whenLoaded('events'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\PublicAdministration\Http\Resources\NsoOrderLineResource`**:
    - `id`: `$this->id`
    - `line_id`: `$this->line_id`
    - `position`: `$this->position`
    - `description`: `$this->description`
    - `item_name`: `$this->item_name`
    - `quantity`: `(string) $this->quantity`
    - `unit_code`: `$this->unit_code`
    - `unit_price`: `(string) $this->unit_price`
    - `line_total`: `(string) $this->line_total`
    - `vat_rate`: `(string) $this->vat_rate`
    - `aic_code`: `$this->aic_code`
    - `dm_code`: `$this->dm_code`
    - `cpv_code`: `$this->cpv_code`
    - `gtin`: `$this->gtin`
    - `supplier_item_code`: `$this->supplier_item_code`
    - `buyer_item_code`: `$this->buyer_item_code`
    - `cig`: `$this->cig`
    - `cup`: `$this->cup`
    - `product_id`: `$this->product_id`
    - `match_status`: `$this->match_status`
    - `matched_by`: `$this->matched_by`
    - `sales_order_item_id`: `$this->sales_order_item_id`
  - **Nested Resource `Modules\PublicAdministration\Http\Resources\NsoOrderEventResource`**:
    - `id`: `$this->id`
    - `type`: `$this->type`
    - `from_status`: `$this->from_status`
    - `to_status`: `$this->to_status`
    - `user_id`: `$this->user_id`
    - `payload`: `$this->payload`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'events'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/public-administration/nso/summary`

- **Route Name**: `public-administration.nso.summary`
- **Action**: `Modules\PublicAdministration\Http\Controllers\DictionaryController@summary`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($queries->summary(), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/public-administration/split-payment/preview`

- **Route Name**: `public-administration.split-payment.preview`
- **Action**: `Modules\PublicAdministration\Http\Controllers\InvoiceValidationController@splitPaymentPreview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PublicAdministration\Http\Requests\PreviewSplitPaymentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `contact_id`: `['required', 'uuid', Rule::exists('contacts', 'id')->where(static fn($query) => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))]`
    - `reverse_charge`: `['nullable', 'boolean']`
    - `withholding_tax_enabled`: `['nullable', 'boolean']`
    - `total_gross`: `['required', 'numeric', 'min:0']`
    - `total_tax`: `['required', 'numeric', 'min:0']`
    - `withholding_amount`: `['nullable', 'numeric', 'min:0']`
    - `stamp_duty_amount`: `['nullable', 'numeric', 'min:0']`
    - `items`: `['required', 'array', 'min:1']`
    - `items.*.tax_rate`: `['required', 'numeric', 'min:0', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse(['public_administration' => $isPa, 'applies' => $decision['applies'], 'reason' => $decision['reason'], 'reason_label' => $decision['reason'] !== null ? $dictionary->text('PA.SPLIT.REASON.' . $decision['reason']) : null, 'total_gross' => $gross, 'split_payment_vat' => $decision['applies'] ? $vat : '0.00', 'withholding_amount' => $withholding, 'net_payable' => $policy->netPayable($gross, $vat, $withholding, $decision['applies'])], $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/webhooks/nso/orders/{tenant}`

- **Route Name**: `public-administration.nso.webhook`
- **Action**: `Modules\PublicAdministration\Http\Controllers\NsoWebhookController`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:120,1`

#### Parametri di Route e Query String
- **Route Params**: `tenant`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PublicAdministration\Http\Requests\NsoWebhookRequest`
  - `authorize()`: `$secret = config('public_administration.nso.webhook_secret');
$signature = (string) $this->header('X-Nso-Signature', '');
return is_string($secret) && $secret !== '' && $signature !== '' && hash_equals(hash_hmac('sha256', $this->getContent(), $secret), strtolower($signature));`

#### Response Schema (Status: 200, 201, 404, 422)
- **Inline Response**: `successResponse(['id' => $order->id, 'status' => $order->status], $this->message('nso_imported'), Response::HTTP_CREATED)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

