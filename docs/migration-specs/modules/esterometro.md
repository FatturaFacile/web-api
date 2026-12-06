# Modulo: ESTEROMETRO

Totale endpoint: **19**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `POST` | `/api/v1/esterometro/classify-preview` | `-` | `Modules\Esterometro\Http\Controllers\SelfInvoiceController@classifyPreview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:esterometro` |
| `GET|HEAD` | `/api/v1/esterometro/dashboard` | `-` | `Modules\Esterometro\Http\Controllers\DashboardController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:esterometro` |
| `GET|HEAD` | `/api/v1/esterometro/rules` | `-` | `Modules\Esterometro\Http\Controllers\RuleController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:esterometro` |
| `POST` | `/api/v1/esterometro/rules` | `-` | `Modules\Esterometro\Http\Controllers\RuleController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:esterometro` |
| `PUT` | `/api/v1/esterometro/rules/{id}` | `-` | `Modules\Esterometro\Http\Controllers\RuleController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:esterometro` |
| `DELETE` | `/api/v1/esterometro/rules/{id}` | `-` | `Modules\Esterometro\Http\Controllers\RuleController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:esterometro` |
| `GET|HEAD` | `/api/v1/esterometro/self-invoices` | `-` | `Modules\Esterometro\Http\Controllers\SelfInvoiceController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:esterometro` |
| `POST` | `/api/v1/esterometro/self-invoices` | `-` | `Modules\Esterometro\Http\Controllers\SelfInvoiceController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:esterometro` |
| `POST` | `/api/v1/esterometro/self-invoices/batch-send` | `-` | `Modules\Esterometro\Http\Controllers\SelfInvoiceController@batchSend` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:esterometro` |
| `POST` | `/api/v1/esterometro/self-invoices/from-passive/{passiveInvoiceId}` | `-` | `Modules\Esterometro\Http\Controllers\SelfInvoiceController@generateFromPassive` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:esterometro` |
| `GET|HEAD` | `/api/v1/esterometro/self-invoices/{id}` | `-` | `Modules\Esterometro\Http\Controllers\SelfInvoiceController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:esterometro` |
| `PUT` | `/api/v1/esterometro/self-invoices/{id}` | `-` | `Modules\Esterometro\Http\Controllers\SelfInvoiceController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:esterometro` |
| `POST` | `/api/v1/esterometro/self-invoices/{id}/reconcile-vat` | `-` | `Modules\Esterometro\Http\Controllers\SelfInvoiceController@reconcileVat` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:esterometro` |
| `POST` | `/api/v1/esterometro/self-invoices/{id}/sdi-notification` | `-` | `Modules\Esterometro\Http\Controllers\SelfInvoiceController@recordSdiNotification` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:esterometro` |
| `POST` | `/api/v1/esterometro/self-invoices/{id}/send-sdi` | `-` | `Modules\Esterometro\Http\Controllers\SelfInvoiceController@sendToSdi` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:esterometro` |
| `POST` | `/api/v1/esterometro/self-invoices/{id}/validate` | `-` | `Modules\Esterometro\Http\Controllers\SelfInvoiceController@validateXml` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:esterometro` |
| `GET|HEAD` | `/api/v1/esterometro/self-invoices/{id}/xml` | `-` | `Modules\Esterometro\Http\Controllers\SelfInvoiceController@downloadXml` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:esterometro` |
| `GET|HEAD` | `/api/v1/esterometro/settings` | `-` | `Modules\Esterometro\Http\Controllers\SettingsController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:esterometro` |
| `PUT` | `/api/v1/esterometro/settings` | `-` | `Modules\Esterometro\Http\Controllers\SettingsController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:esterometro` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `POST /api/v1/esterometro/classify-preview`

- **Route Name**: `-`
- **Action**: `Modules\Esterometro\Http\Controllers\SelfInvoiceController@classifyPreview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:esterometro`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Esterometro\Http\Requests\ClassifyPreviewRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `passive_invoice_id`: `['nullable', 'uuid']`
    - `supplier_country_code`: `['required_without:passive_invoice_id', 'string', 'size:2']`
    - `transaction_nature`: `['nullable', Rule::in(TransactionNature::values())]`
    - `source_vat_nature`: `['nullable', 'string', 'max:10']`
    - `has_customs_import_bill`: `['nullable', 'boolean']`
    - `supplier_charged_italian_vat`: `['nullable', 'boolean']`
    - `regularization_trigger`: `['nullable', 'string', 'in:omitted_4_months,irregular_30_days,manual']`
    - `override_document_type`: `['nullable', Rule::in(SelfInvoiceDocumentType::values())]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $result])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->classifier->classifyPassiveInvoice()`, `$this->classifier->classify()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!empty($data['passive_invoice_id']))`
  - Branch: `else (ramo negativo di `!empty($data['passive_invoice_id'])`)`
  - Branch: `if ($result['suggested_document_type'] instanceof SelfInvoiceDocumentType)`
  - Branch: `if ($result['document_type'] instanceof SelfInvoiceDocumentType)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/esterometro/dashboard`

- **Route Name**: `-`
- **Action**: `Modules\Esterometro\Http\Controllers\DashboardController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:esterometro`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $this->monitor->getDashboardSummary($tenantId)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->monitor->getDashboardSummary()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/esterometro/rules`

- **Route Name**: `-`
- **Action**: `Modules\Esterometro\Http\Controllers\RuleController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:esterometro`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Esterometro\Http\Resources\SelfInvoiceRuleResource`
  - `id`: `$rule->id`
  - `tenant_id`: `$rule->tenant_id`
  - `is_global`: `$rule->tenant_id === null`
  - `code`: `$rule->code`
  - `name`: `$rule->name`
  - `document_type`: `$rule->document_type->value`
  - `supplier_region`: `$rule->supplier_region`
  - `supplier_country_code`: `$rule->supplier_country_code`
  - `transaction_nature`: `(string) $rule->transaction_nature`
  - `source_vat_nature_prefix`: `$rule->source_vat_nature_prefix`
  - `default_vat_rate`: `(float) $rule->default_vat_rate`
  - `default_vat_nature`: `$rule->default_vat_nature`
  - `default_deductibility_percent`: `(float) $rule->default_deductibility_percent`
  - `soggetto_emittente`: `$rule->soggetto_emittente`
  - `priority`: `$rule->priority`
  - `legal_reference`: `$rule->legal_reference`
  - `is_active`: `$rule->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/esterometro/rules`

- **Route Name**: `-`
- **Action**: `Modules\Esterometro\Http\Controllers\RuleController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:esterometro`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `soggetto_emittente` (default: `'CC'`)
  - `priority` (default: `50`)
  - `is_active` (default: `true`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Esterometro\Http\Requests\StoreClassificationRuleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `['required', 'string', 'max:60']`
    - `name`: `['required', 'string', 'max:160']`
    - `document_type`: `['required', Rule::in(SelfInvoiceDocumentType::values())]`
    - `supplier_region`: `['required', 'string', 'in:IT,EU,EXTRA_EU,SM,ANY']`
    - `supplier_country_code`: `['nullable', 'string', 'size:2']`
    - `transaction_nature`: `['required', 'string', 'max:30']`
    - `source_vat_nature_prefix`: `['nullable', 'string', 'max:10']`
    - `default_vat_rate`: `['required', 'numeric', 'min:0', 'max:100']`
    - `default_vat_nature`: `['nullable', 'string', 'max:10']`
    - `default_deductibility_percent`: `['required', 'numeric', 'min:0', 'max:100']`
    - `soggetto_emittente`: `['nullable', 'string', 'in:CC,TZ']`
    - `priority`: `['nullable', 'integer', 'min:1', 'max:9999']`
    - `legal_reference`: `['nullable', 'string', 'max:190']`
    - `is_active`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Esterometro\Http\Resources\SelfInvoiceRuleResource`
  - `id`: `$rule->id`
  - `tenant_id`: `$rule->tenant_id`
  - `is_global`: `$rule->tenant_id === null`
  - `code`: `$rule->code`
  - `name`: `$rule->name`
  - `document_type`: `$rule->document_type->value`
  - `supplier_region`: `$rule->supplier_region`
  - `supplier_country_code`: `$rule->supplier_country_code`
  - `transaction_nature`: `(string) $rule->transaction_nature`
  - `source_vat_nature_prefix`: `$rule->source_vat_nature_prefix`
  - `default_vat_rate`: `(float) $rule->default_vat_rate`
  - `default_vat_nature`: `$rule->default_vat_nature`
  - `default_deductibility_percent`: `(float) $rule->default_deductibility_percent`
  - `soggetto_emittente`: `$rule->soggetto_emittente`
  - `priority`: `$rule->priority`
  - `legal_reference`: `$rule->legal_reference`
  - `is_active`: `$rule->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/esterometro/rules/{id}`

- **Route Name**: `-`
- **Action**: `Modules\Esterometro\Http\Controllers\RuleController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:esterometro`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Esterometro\Http\Requests\StoreClassificationRuleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `['required', 'string', 'max:60']`
    - `name`: `['required', 'string', 'max:160']`
    - `document_type`: `['required', Rule::in(SelfInvoiceDocumentType::values())]`
    - `supplier_region`: `['required', 'string', 'in:IT,EU,EXTRA_EU,SM,ANY']`
    - `supplier_country_code`: `['nullable', 'string', 'size:2']`
    - `transaction_nature`: `['required', 'string', 'max:30']`
    - `source_vat_nature_prefix`: `['nullable', 'string', 'max:10']`
    - `default_vat_rate`: `['required', 'numeric', 'min:0', 'max:100']`
    - `default_vat_nature`: `['nullable', 'string', 'max:10']`
    - `default_deductibility_percent`: `['required', 'numeric', 'min:0', 'max:100']`
    - `soggetto_emittente`: `['nullable', 'string', 'in:CC,TZ']`
    - `priority`: `['nullable', 'integer', 'min:1', 'max:9999']`
    - `legal_reference`: `['nullable', 'string', 'max:190']`
    - `is_active`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Esterometro\Http\Resources\SelfInvoiceRuleResource`
  - `id`: `$rule->id`
  - `tenant_id`: `$rule->tenant_id`
  - `is_global`: `$rule->tenant_id === null`
  - `code`: `$rule->code`
  - `name`: `$rule->name`
  - `document_type`: `$rule->document_type->value`
  - `supplier_region`: `$rule->supplier_region`
  - `supplier_country_code`: `$rule->supplier_country_code`
  - `transaction_nature`: `(string) $rule->transaction_nature`
  - `source_vat_nature_prefix`: `$rule->source_vat_nature_prefix`
  - `default_vat_rate`: `(float) $rule->default_vat_rate`
  - `default_vat_nature`: `$rule->default_vat_nature`
  - `default_deductibility_percent`: `(float) $rule->default_deductibility_percent`
  - `soggetto_emittente`: `$rule->soggetto_emittente`
  - `priority`: `$rule->priority`
  - `legal_reference`: `$rule->legal_reference`
  - `is_active`: `$rule->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/esterometro/rules/{id}`

- **Route Name**: `-`
- **Action**: `Modules\Esterometro\Http\Controllers\RuleController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:esterometro`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 204, 401, 403, 404)
- **Inline Response**: `response()->json(null, 204)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/esterometro/self-invoices`

- **Route Name**: `-`
- **Action**: `Modules\Esterometro\Http\Controllers\SelfInvoiceController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:esterometro`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `document_type`
  - `status`
  - `sdi_status`
  - `passive_invoice_id`
  - `search`
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Esterometro\Http\Resources\SelfInvoiceResource`
  - `id`: `$model->id`
  - `tenant_id`: `$model->tenant_id`
  - `passive_invoice_id`: `$model->passive_invoice_id`
  - `supplier_id`: `$model->supplier_id`
  - `document_type`: `$model->document_type->value`
  - `document_type_label`: `$model->document_type->description()`
  - `legal_reference`: `$model->document_type->legalReference()`
  - `suggested_document_type`: `$model->suggested_document_type?->value`
  - `is_type_overridden`: `$model->is_type_overridden`
  - `override_reason`: `$model->override_reason`
  - `compliance_warnings`: `$model->compliance_warnings ?? []`
  - `status`: `$model->status->value`
  - `sdi_status`: `$model->sdi_status->value`
  - `deadline_urgency`: `$urgency->value`
  - `document_number`: `$model->document_number`
  - `fiscal_year`: `$model->fiscal_year`
  - `sequential_number`: `$model->sequential_number`
  - `sectional_code`: `$model->sectional_code`
  - `integration_date`: `$model->integration_date->toDateString()`
  - `operation_date`: `$model->operation_date?->toDateString()`
  - `receipt_date`: `$model->receipt_date?->toDateString()`
  - `transmission_deadline_date`: `$model->transmission_deadline_date->toDateString()`
  - `regularization_trigger`: `$model->regularization_trigger`
  - `supplier_country_code`: `$model->supplier_country_code`
  - `supplier_region`: `$model->supplier_region`
  - `supplier_name`: `$model->supplier_name`
  - `supplier_vat_number`: `$model->supplier_vat_number`
  - `supplier_fiscal_code`: `$model->supplier_fiscal_code`
  - `supplier_address`: `$model->supplier_address`
  - `original_invoice_number`: `$model->original_invoice_number`
  - `original_invoice_date`: `$model->original_invoice_date?->toDateString()`
  - `original_sdi_identifier`: `$model->original_sdi_identifier`
  - `original_currency`: `$model->original_currency`
  - `original_net_amount`: `(float) $model->original_net_amount`
  - `original_vat_amount`: `(float) $model->original_vat_amount`
  - `original_gross_amount`: `(float) $model->original_gross_amount`
  - `exchange_rate`: `(float) $model->exchange_rate`
  - `exchange_rate_date`: `$model->exchange_rate_date?->toDateString()`
  - `exchange_rate_source`: `$model->exchange_rate_source`
  - `currency`: `$model->currency`
  - `taxable_amount_eur`: `(float) $model->taxable_amount_eur`
  - `vat_amount_eur`: `(float) $model->vat_amount_eur`
  - `deductible_vat_eur`: `(float) $model->deductible_vat_eur`
  - `non_deductible_vat_eur`: `(float) $model->non_deductible_vat_eur`
  - `gross_amount_eur`: `(float) $model->gross_amount_eur`
  - `soggetto_emittente`: `$model->soggetto_emittente`
  - `recipient_code`: `$model->recipient_code`
  - `sdi_identificativo`: `$model->sdi_identificativo`
  - `sdi_filename`: `$model->sdi_filename`
  - `xml_content`: `$this->when($request->boolean('include_xml') || $request->routeIs('*.show'), $model->xml_content)`
  - `xml_sha256`: `$model->xml_sha256`
  - `sent_at`: `$model->sent_at?->toIso8601String()`
  - `delivered_at`: `$model->delivered_at?->toIso8601String()`
  - `rejected_at`: `$model->rejected_at?->toIso8601String()`
  - `rejection_code`: `$model->rejection_code`
  - `rejection_description`: `$model->rejection_description`
  - `sales_vat_entry_id`: `$model->sales_vat_entry_id`
  - `purchase_vat_entry_id`: `$model->purchase_vat_entry_id`
  - `journal_entry_id`: `$model->journal_entry_id`
  - `is_vat_reconciled`: `$model->is_vat_reconciled`
  - `notes`: `$model->notes`
  - `lines`: `$this->whenLoaded('lines', static fn(): array => $model->lines->map(static fn($l): array => ['id' => $l->id, 'line_number' => $l->line_number, 'description' => $l->description, 'transaction_nature' => $l->transaction_nature->value, 'quantity' => (float) $l->quantity, 'unit_price_original' => (float) $l->unit_price_original, 'unit_price_eur' => (float) $l->unit_price_eur, 'taxable_amount_original' => (float) $l->taxable_amount_original, 'taxable_amount_eur' => (float) $l->taxable_amount_eur, 'source_vat_nature' => $l->source_vat_nature, 'vat_rate' => (float) $l->vat_rate, 'vat_nature' => $l->vat_nature, 'vat_amount_eur' => (float) $l->vat_amount_eur, 'deductibility_percent' => (float) $l->deductibility_percent, 'deductible_vat_eur' => (float) $l->deductible_vat_eur, 'non_deductible_vat_eur' => (float) $l->non_deductible_vat_eur, 'normative_reference' => $l->normative_reference])->all())`
  - `sdi_logs`: `$this->whenLoaded('sdiLogs', static fn(): array => $model->sdiLogs->map(static fn($log): array => ['id' => $log->id, 'event_type' => $log->event_type, 'from_status' => $log->from_status, 'to_status' => $log->to_status, 'sdi_identificativo' => $log->sdi_identificativo, 'sdi_filename' => $log->sdi_filename, 'error_code' => $log->error_code, 'error_description' => $log->error_description, 'created_at' => $log->created_at?->toIso8601String()])->all())`
  - `created_at`: `$model->created_at?->toIso8601String()`
  - `updated_at`: `$model->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'lines'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/esterometro/self-invoices`

- **Route Name**: `-`
- **Action**: `Modules\Esterometro\Http\Controllers\SelfInvoiceController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:esterometro`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Esterometro\Http\Requests\StoreSelfInvoiceRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `passive_invoice_id`: `['nullable', 'uuid']`
    - `supplier_id`: `['nullable', 'uuid']`
    - `document_type`: `['required', Rule::in(SelfInvoiceDocumentType::values())]`
    - `transaction_nature`: `['nullable', Rule::in(TransactionNature::values())]`
    - `override_reason`: `['nullable', 'string', 'max:500']`
    - `regularization_trigger`: `['nullable', 'string', 'in:omitted_4_months,irregular_30_days,manual']`
    - `integration_date`: `['required', 'date']`
    - `operation_date`: `['nullable', 'date']`
    - `receipt_date`: `['nullable', 'date']`
    - `supplier_country_code`: `['required_unless:document_type,TD21,TD27', 'nullable', 'string', 'size:2']`
    - `supplier_name`: `['required_unless:document_type,TD21,TD27', 'nullable', 'string', 'max:200']`
    - `supplier_vat_number`: `['nullable', 'string', 'max:40']`
    - `supplier_fiscal_code`: `['nullable', 'string', 'max:30']`
    - `supplier_address`: `['nullable', 'array']`
    - `original_invoice_number`: `['nullable', 'string', 'max:80']`
    - `original_invoice_date`: `['nullable', 'date']`
    - `original_sdi_identifier`: `['nullable', 'string', 'max:64']`
    - `original_currency`: `['nullable', 'string', 'size:3']`
    - `exchange_rate`: `['nullable', 'numeric', 'gt:0']`
    - `notes`: `['nullable', 'string', 'max:2000']`
    - `validate_and_reconcile`: `['nullable', 'boolean']`
    - `lines`: `['required', 'array', 'min:1']`
    - `lines.*.description`: `['required', 'string', 'max:1000']`
    - `lines.*.transaction_nature`: `['nullable', Rule::in(TransactionNature::values())]`
    - `lines.*.quantity`: `['nullable', 'numeric', 'gt:0']`
    - `lines.*.unit_price_original`: `['required', 'numeric', 'min:0']`
    - `lines.*.taxable_amount_original`: `['nullable', 'numeric', 'min:0']`
    - `lines.*.vat_rate`: `['required', 'numeric', 'min:0', 'max:100']`
    - `lines.*.vat_nature`: `['nullable', 'string', 'max:10']`
    - `lines.*.deductibility_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `lines.*.normative_reference`: `['nullable', 'string', 'max:190']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Esterometro\Http\Resources\SelfInvoiceResource`
  - `id`: `$model->id`
  - `tenant_id`: `$model->tenant_id`
  - `passive_invoice_id`: `$model->passive_invoice_id`
  - `supplier_id`: `$model->supplier_id`
  - `document_type`: `$model->document_type->value`
  - `document_type_label`: `$model->document_type->description()`
  - `legal_reference`: `$model->document_type->legalReference()`
  - `suggested_document_type`: `$model->suggested_document_type?->value`
  - `is_type_overridden`: `$model->is_type_overridden`
  - `override_reason`: `$model->override_reason`
  - `compliance_warnings`: `$model->compliance_warnings ?? []`
  - `status`: `$model->status->value`
  - `sdi_status`: `$model->sdi_status->value`
  - `deadline_urgency`: `$urgency->value`
  - `document_number`: `$model->document_number`
  - `fiscal_year`: `$model->fiscal_year`
  - `sequential_number`: `$model->sequential_number`
  - `sectional_code`: `$model->sectional_code`
  - `integration_date`: `$model->integration_date->toDateString()`
  - `operation_date`: `$model->operation_date?->toDateString()`
  - `receipt_date`: `$model->receipt_date?->toDateString()`
  - `transmission_deadline_date`: `$model->transmission_deadline_date->toDateString()`
  - `regularization_trigger`: `$model->regularization_trigger`
  - `supplier_country_code`: `$model->supplier_country_code`
  - `supplier_region`: `$model->supplier_region`
  - `supplier_name`: `$model->supplier_name`
  - `supplier_vat_number`: `$model->supplier_vat_number`
  - `supplier_fiscal_code`: `$model->supplier_fiscal_code`
  - `supplier_address`: `$model->supplier_address`
  - `original_invoice_number`: `$model->original_invoice_number`
  - `original_invoice_date`: `$model->original_invoice_date?->toDateString()`
  - `original_sdi_identifier`: `$model->original_sdi_identifier`
  - `original_currency`: `$model->original_currency`
  - `original_net_amount`: `(float) $model->original_net_amount`
  - `original_vat_amount`: `(float) $model->original_vat_amount`
  - `original_gross_amount`: `(float) $model->original_gross_amount`
  - `exchange_rate`: `(float) $model->exchange_rate`
  - `exchange_rate_date`: `$model->exchange_rate_date?->toDateString()`
  - `exchange_rate_source`: `$model->exchange_rate_source`
  - `currency`: `$model->currency`
  - `taxable_amount_eur`: `(float) $model->taxable_amount_eur`
  - `vat_amount_eur`: `(float) $model->vat_amount_eur`
  - `deductible_vat_eur`: `(float) $model->deductible_vat_eur`
  - `non_deductible_vat_eur`: `(float) $model->non_deductible_vat_eur`
  - `gross_amount_eur`: `(float) $model->gross_amount_eur`
  - `soggetto_emittente`: `$model->soggetto_emittente`
  - `recipient_code`: `$model->recipient_code`
  - `sdi_identificativo`: `$model->sdi_identificativo`
  - `sdi_filename`: `$model->sdi_filename`
  - `xml_content`: `$this->when($request->boolean('include_xml') || $request->routeIs('*.show'), $model->xml_content)`
  - `xml_sha256`: `$model->xml_sha256`
  - `sent_at`: `$model->sent_at?->toIso8601String()`
  - `delivered_at`: `$model->delivered_at?->toIso8601String()`
  - `rejected_at`: `$model->rejected_at?->toIso8601String()`
  - `rejection_code`: `$model->rejection_code`
  - `rejection_description`: `$model->rejection_description`
  - `sales_vat_entry_id`: `$model->sales_vat_entry_id`
  - `purchase_vat_entry_id`: `$model->purchase_vat_entry_id`
  - `journal_entry_id`: `$model->journal_entry_id`
  - `is_vat_reconciled`: `$model->is_vat_reconciled`
  - `notes`: `$model->notes`
  - `lines`: `$this->whenLoaded('lines', static fn(): array => $model->lines->map(static fn($l): array => ['id' => $l->id, 'line_number' => $l->line_number, 'description' => $l->description, 'transaction_nature' => $l->transaction_nature->value, 'quantity' => (float) $l->quantity, 'unit_price_original' => (float) $l->unit_price_original, 'unit_price_eur' => (float) $l->unit_price_eur, 'taxable_amount_original' => (float) $l->taxable_amount_original, 'taxable_amount_eur' => (float) $l->taxable_amount_eur, 'source_vat_nature' => $l->source_vat_nature, 'vat_rate' => (float) $l->vat_rate, 'vat_nature' => $l->vat_nature, 'vat_amount_eur' => (float) $l->vat_amount_eur, 'deductibility_percent' => (float) $l->deductibility_percent, 'deductible_vat_eur' => (float) $l->deductible_vat_eur, 'non_deductible_vat_eur' => (float) $l->non_deductible_vat_eur, 'normative_reference' => $l->normative_reference])->all())`
  - `sdi_logs`: `$this->whenLoaded('sdiLogs', static fn(): array => $model->sdiLogs->map(static fn($log): array => ['id' => $log->id, 'event_type' => $log->event_type, 'from_status' => $log->from_status, 'to_status' => $log->to_status, 'sdi_identificativo' => $log->sdi_identificativo, 'sdi_filename' => $log->sdi_filename, 'error_code' => $log->error_code, 'error_description' => $log->error_description, 'created_at' => $log->created_at?->toIso8601String()])->all())`
  - `created_at`: `$model->created_at?->toIso8601String()`
  - `updated_at`: `$model->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->generator->createManual()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/esterometro/self-invoices/batch-send`

- **Route Name**: `-`
- **Action**: `Modules\Esterometro\Http\Controllers\SelfInvoiceController@batchSend`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:esterometro`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Esterometro\Http\Requests\BatchSendSelfInvoiceRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `ids`: `['required', 'array', 'min:1', 'max:50']`
    - `ids.*`: `['required', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => ['sent_ids' => $sent, 'failed' => $failed]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->dispatcher->dispatch()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($selfInvoice === null)`
  - Branch: `catch (Throwable)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/esterometro/self-invoices/from-passive/{passiveInvoiceId}`

- **Route Name**: `-`
- **Action**: `Modules\Esterometro\Http\Controllers\SelfInvoiceController@generateFromPassive`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:esterometro`

#### Parametri di Route e Query String
- **Route Params**: `passiveInvoiceId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Esterometro\Http\Resources\SelfInvoiceResource`
  - `id`: `$model->id`
  - `tenant_id`: `$model->tenant_id`
  - `passive_invoice_id`: `$model->passive_invoice_id`
  - `supplier_id`: `$model->supplier_id`
  - `document_type`: `$model->document_type->value`
  - `document_type_label`: `$model->document_type->description()`
  - `legal_reference`: `$model->document_type->legalReference()`
  - `suggested_document_type`: `$model->suggested_document_type?->value`
  - `is_type_overridden`: `$model->is_type_overridden`
  - `override_reason`: `$model->override_reason`
  - `compliance_warnings`: `$model->compliance_warnings ?? []`
  - `status`: `$model->status->value`
  - `sdi_status`: `$model->sdi_status->value`
  - `deadline_urgency`: `$urgency->value`
  - `document_number`: `$model->document_number`
  - `fiscal_year`: `$model->fiscal_year`
  - `sequential_number`: `$model->sequential_number`
  - `sectional_code`: `$model->sectional_code`
  - `integration_date`: `$model->integration_date->toDateString()`
  - `operation_date`: `$model->operation_date?->toDateString()`
  - `receipt_date`: `$model->receipt_date?->toDateString()`
  - `transmission_deadline_date`: `$model->transmission_deadline_date->toDateString()`
  - `regularization_trigger`: `$model->regularization_trigger`
  - `supplier_country_code`: `$model->supplier_country_code`
  - `supplier_region`: `$model->supplier_region`
  - `supplier_name`: `$model->supplier_name`
  - `supplier_vat_number`: `$model->supplier_vat_number`
  - `supplier_fiscal_code`: `$model->supplier_fiscal_code`
  - `supplier_address`: `$model->supplier_address`
  - `original_invoice_number`: `$model->original_invoice_number`
  - `original_invoice_date`: `$model->original_invoice_date?->toDateString()`
  - `original_sdi_identifier`: `$model->original_sdi_identifier`
  - `original_currency`: `$model->original_currency`
  - `original_net_amount`: `(float) $model->original_net_amount`
  - `original_vat_amount`: `(float) $model->original_vat_amount`
  - `original_gross_amount`: `(float) $model->original_gross_amount`
  - `exchange_rate`: `(float) $model->exchange_rate`
  - `exchange_rate_date`: `$model->exchange_rate_date?->toDateString()`
  - `exchange_rate_source`: `$model->exchange_rate_source`
  - `currency`: `$model->currency`
  - `taxable_amount_eur`: `(float) $model->taxable_amount_eur`
  - `vat_amount_eur`: `(float) $model->vat_amount_eur`
  - `deductible_vat_eur`: `(float) $model->deductible_vat_eur`
  - `non_deductible_vat_eur`: `(float) $model->non_deductible_vat_eur`
  - `gross_amount_eur`: `(float) $model->gross_amount_eur`
  - `soggetto_emittente`: `$model->soggetto_emittente`
  - `recipient_code`: `$model->recipient_code`
  - `sdi_identificativo`: `$model->sdi_identificativo`
  - `sdi_filename`: `$model->sdi_filename`
  - `xml_content`: `$this->when($request->boolean('include_xml') || $request->routeIs('*.show'), $model->xml_content)`
  - `xml_sha256`: `$model->xml_sha256`
  - `sent_at`: `$model->sent_at?->toIso8601String()`
  - `delivered_at`: `$model->delivered_at?->toIso8601String()`
  - `rejected_at`: `$model->rejected_at?->toIso8601String()`
  - `rejection_code`: `$model->rejection_code`
  - `rejection_description`: `$model->rejection_description`
  - `sales_vat_entry_id`: `$model->sales_vat_entry_id`
  - `purchase_vat_entry_id`: `$model->purchase_vat_entry_id`
  - `journal_entry_id`: `$model->journal_entry_id`
  - `is_vat_reconciled`: `$model->is_vat_reconciled`
  - `notes`: `$model->notes`
  - `lines`: `$this->whenLoaded('lines', static fn(): array => $model->lines->map(static fn($l): array => ['id' => $l->id, 'line_number' => $l->line_number, 'description' => $l->description, 'transaction_nature' => $l->transaction_nature->value, 'quantity' => (float) $l->quantity, 'unit_price_original' => (float) $l->unit_price_original, 'unit_price_eur' => (float) $l->unit_price_eur, 'taxable_amount_original' => (float) $l->taxable_amount_original, 'taxable_amount_eur' => (float) $l->taxable_amount_eur, 'source_vat_nature' => $l->source_vat_nature, 'vat_rate' => (float) $l->vat_rate, 'vat_nature' => $l->vat_nature, 'vat_amount_eur' => (float) $l->vat_amount_eur, 'deductibility_percent' => (float) $l->deductibility_percent, 'deductible_vat_eur' => (float) $l->deductible_vat_eur, 'non_deductible_vat_eur' => (float) $l->non_deductible_vat_eur, 'normative_reference' => $l->normative_reference])->all())`
  - `sdi_logs`: `$this->whenLoaded('sdiLogs', static fn(): array => $model->sdiLogs->map(static fn($log): array => ['id' => $log->id, 'event_type' => $log->event_type, 'from_status' => $log->from_status, 'to_status' => $log->to_status, 'sdi_identificativo' => $log->sdi_identificativo, 'sdi_filename' => $log->sdi_filename, 'error_code' => $log->error_code, 'error_description' => $log->error_description, 'created_at' => $log->created_at?->toIso8601String()])->all())`
  - `created_at`: `$model->created_at?->toIso8601String()`
  - `updated_at`: `$model->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->generator->generateFromPassiveInvoice()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/esterometro/self-invoices/{id}`

- **Route Name**: `-`
- **Action**: `Modules\Esterometro\Http\Controllers\SelfInvoiceController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:esterometro`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Esterometro\Http\Resources\SelfInvoiceResource`
  - `id`: `$model->id`
  - `tenant_id`: `$model->tenant_id`
  - `passive_invoice_id`: `$model->passive_invoice_id`
  - `supplier_id`: `$model->supplier_id`
  - `document_type`: `$model->document_type->value`
  - `document_type_label`: `$model->document_type->description()`
  - `legal_reference`: `$model->document_type->legalReference()`
  - `suggested_document_type`: `$model->suggested_document_type?->value`
  - `is_type_overridden`: `$model->is_type_overridden`
  - `override_reason`: `$model->override_reason`
  - `compliance_warnings`: `$model->compliance_warnings ?? []`
  - `status`: `$model->status->value`
  - `sdi_status`: `$model->sdi_status->value`
  - `deadline_urgency`: `$urgency->value`
  - `document_number`: `$model->document_number`
  - `fiscal_year`: `$model->fiscal_year`
  - `sequential_number`: `$model->sequential_number`
  - `sectional_code`: `$model->sectional_code`
  - `integration_date`: `$model->integration_date->toDateString()`
  - `operation_date`: `$model->operation_date?->toDateString()`
  - `receipt_date`: `$model->receipt_date?->toDateString()`
  - `transmission_deadline_date`: `$model->transmission_deadline_date->toDateString()`
  - `regularization_trigger`: `$model->regularization_trigger`
  - `supplier_country_code`: `$model->supplier_country_code`
  - `supplier_region`: `$model->supplier_region`
  - `supplier_name`: `$model->supplier_name`
  - `supplier_vat_number`: `$model->supplier_vat_number`
  - `supplier_fiscal_code`: `$model->supplier_fiscal_code`
  - `supplier_address`: `$model->supplier_address`
  - `original_invoice_number`: `$model->original_invoice_number`
  - `original_invoice_date`: `$model->original_invoice_date?->toDateString()`
  - `original_sdi_identifier`: `$model->original_sdi_identifier`
  - `original_currency`: `$model->original_currency`
  - `original_net_amount`: `(float) $model->original_net_amount`
  - `original_vat_amount`: `(float) $model->original_vat_amount`
  - `original_gross_amount`: `(float) $model->original_gross_amount`
  - `exchange_rate`: `(float) $model->exchange_rate`
  - `exchange_rate_date`: `$model->exchange_rate_date?->toDateString()`
  - `exchange_rate_source`: `$model->exchange_rate_source`
  - `currency`: `$model->currency`
  - `taxable_amount_eur`: `(float) $model->taxable_amount_eur`
  - `vat_amount_eur`: `(float) $model->vat_amount_eur`
  - `deductible_vat_eur`: `(float) $model->deductible_vat_eur`
  - `non_deductible_vat_eur`: `(float) $model->non_deductible_vat_eur`
  - `gross_amount_eur`: `(float) $model->gross_amount_eur`
  - `soggetto_emittente`: `$model->soggetto_emittente`
  - `recipient_code`: `$model->recipient_code`
  - `sdi_identificativo`: `$model->sdi_identificativo`
  - `sdi_filename`: `$model->sdi_filename`
  - `xml_content`: `$this->when($request->boolean('include_xml') || $request->routeIs('*.show'), $model->xml_content)`
  - `xml_sha256`: `$model->xml_sha256`
  - `sent_at`: `$model->sent_at?->toIso8601String()`
  - `delivered_at`: `$model->delivered_at?->toIso8601String()`
  - `rejected_at`: `$model->rejected_at?->toIso8601String()`
  - `rejection_code`: `$model->rejection_code`
  - `rejection_description`: `$model->rejection_description`
  - `sales_vat_entry_id`: `$model->sales_vat_entry_id`
  - `purchase_vat_entry_id`: `$model->purchase_vat_entry_id`
  - `journal_entry_id`: `$model->journal_entry_id`
  - `is_vat_reconciled`: `$model->is_vat_reconciled`
  - `notes`: `$model->notes`
  - `lines`: `$this->whenLoaded('lines', static fn(): array => $model->lines->map(static fn($l): array => ['id' => $l->id, 'line_number' => $l->line_number, 'description' => $l->description, 'transaction_nature' => $l->transaction_nature->value, 'quantity' => (float) $l->quantity, 'unit_price_original' => (float) $l->unit_price_original, 'unit_price_eur' => (float) $l->unit_price_eur, 'taxable_amount_original' => (float) $l->taxable_amount_original, 'taxable_amount_eur' => (float) $l->taxable_amount_eur, 'source_vat_nature' => $l->source_vat_nature, 'vat_rate' => (float) $l->vat_rate, 'vat_nature' => $l->vat_nature, 'vat_amount_eur' => (float) $l->vat_amount_eur, 'deductibility_percent' => (float) $l->deductibility_percent, 'deductible_vat_eur' => (float) $l->deductible_vat_eur, 'non_deductible_vat_eur' => (float) $l->non_deductible_vat_eur, 'normative_reference' => $l->normative_reference])->all())`
  - `sdi_logs`: `$this->whenLoaded('sdiLogs', static fn(): array => $model->sdiLogs->map(static fn($log): array => ['id' => $log->id, 'event_type' => $log->event_type, 'from_status' => $log->from_status, 'to_status' => $log->to_status, 'sdi_identificativo' => $log->sdi_identificativo, 'sdi_filename' => $log->sdi_filename, 'error_code' => $log->error_code, 'error_description' => $log->error_description, 'created_at' => $log->created_at?->toIso8601String()])->all())`
  - `created_at`: `$model->created_at?->toIso8601String()`
  - `updated_at`: `$model->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['lines', 'sdiLogs']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/esterometro/self-invoices/{id}`

- **Route Name**: `-`
- **Action**: `Modules\Esterometro\Http\Controllers\SelfInvoiceController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:esterometro`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Esterometro\Http\Requests\UpdateSelfInvoiceRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `document_type`: `['sometimes', Rule::in(SelfInvoiceDocumentType::values())]`
    - `override_reason`: `['nullable', 'string', 'max:500']`
    - `supplier_name`: `['sometimes', 'string', 'max:200']`
    - `supplier_vat_number`: `['nullable', 'string', 'max:40']`
    - `supplier_fiscal_code`: `['nullable', 'string', 'max:30']`
    - `supplier_country_code`: `['sometimes', 'string', 'size:2']`
    - `supplier_address`: `['nullable', 'array']`
    - `original_invoice_number`: `['nullable', 'string', 'max:80']`
    - `original_invoice_date`: `['nullable', 'date']`
    - `original_sdi_identifier`: `['nullable', 'string', 'max:64']`
    - `recipient_code`: `['sometimes', 'string', 'size:7']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Esterometro\Http\Resources\SelfInvoiceResource`
  - `id`: `$model->id`
  - `tenant_id`: `$model->tenant_id`
  - `passive_invoice_id`: `$model->passive_invoice_id`
  - `supplier_id`: `$model->supplier_id`
  - `document_type`: `$model->document_type->value`
  - `document_type_label`: `$model->document_type->description()`
  - `legal_reference`: `$model->document_type->legalReference()`
  - `suggested_document_type`: `$model->suggested_document_type?->value`
  - `is_type_overridden`: `$model->is_type_overridden`
  - `override_reason`: `$model->override_reason`
  - `compliance_warnings`: `$model->compliance_warnings ?? []`
  - `status`: `$model->status->value`
  - `sdi_status`: `$model->sdi_status->value`
  - `deadline_urgency`: `$urgency->value`
  - `document_number`: `$model->document_number`
  - `fiscal_year`: `$model->fiscal_year`
  - `sequential_number`: `$model->sequential_number`
  - `sectional_code`: `$model->sectional_code`
  - `integration_date`: `$model->integration_date->toDateString()`
  - `operation_date`: `$model->operation_date?->toDateString()`
  - `receipt_date`: `$model->receipt_date?->toDateString()`
  - `transmission_deadline_date`: `$model->transmission_deadline_date->toDateString()`
  - `regularization_trigger`: `$model->regularization_trigger`
  - `supplier_country_code`: `$model->supplier_country_code`
  - `supplier_region`: `$model->supplier_region`
  - `supplier_name`: `$model->supplier_name`
  - `supplier_vat_number`: `$model->supplier_vat_number`
  - `supplier_fiscal_code`: `$model->supplier_fiscal_code`
  - `supplier_address`: `$model->supplier_address`
  - `original_invoice_number`: `$model->original_invoice_number`
  - `original_invoice_date`: `$model->original_invoice_date?->toDateString()`
  - `original_sdi_identifier`: `$model->original_sdi_identifier`
  - `original_currency`: `$model->original_currency`
  - `original_net_amount`: `(float) $model->original_net_amount`
  - `original_vat_amount`: `(float) $model->original_vat_amount`
  - `original_gross_amount`: `(float) $model->original_gross_amount`
  - `exchange_rate`: `(float) $model->exchange_rate`
  - `exchange_rate_date`: `$model->exchange_rate_date?->toDateString()`
  - `exchange_rate_source`: `$model->exchange_rate_source`
  - `currency`: `$model->currency`
  - `taxable_amount_eur`: `(float) $model->taxable_amount_eur`
  - `vat_amount_eur`: `(float) $model->vat_amount_eur`
  - `deductible_vat_eur`: `(float) $model->deductible_vat_eur`
  - `non_deductible_vat_eur`: `(float) $model->non_deductible_vat_eur`
  - `gross_amount_eur`: `(float) $model->gross_amount_eur`
  - `soggetto_emittente`: `$model->soggetto_emittente`
  - `recipient_code`: `$model->recipient_code`
  - `sdi_identificativo`: `$model->sdi_identificativo`
  - `sdi_filename`: `$model->sdi_filename`
  - `xml_content`: `$this->when($request->boolean('include_xml') || $request->routeIs('*.show'), $model->xml_content)`
  - `xml_sha256`: `$model->xml_sha256`
  - `sent_at`: `$model->sent_at?->toIso8601String()`
  - `delivered_at`: `$model->delivered_at?->toIso8601String()`
  - `rejected_at`: `$model->rejected_at?->toIso8601String()`
  - `rejection_code`: `$model->rejection_code`
  - `rejection_description`: `$model->rejection_description`
  - `sales_vat_entry_id`: `$model->sales_vat_entry_id`
  - `purchase_vat_entry_id`: `$model->purchase_vat_entry_id`
  - `journal_entry_id`: `$model->journal_entry_id`
  - `is_vat_reconciled`: `$model->is_vat_reconciled`
  - `notes`: `$model->notes`
  - `lines`: `$this->whenLoaded('lines', static fn(): array => $model->lines->map(static fn($l): array => ['id' => $l->id, 'line_number' => $l->line_number, 'description' => $l->description, 'transaction_nature' => $l->transaction_nature->value, 'quantity' => (float) $l->quantity, 'unit_price_original' => (float) $l->unit_price_original, 'unit_price_eur' => (float) $l->unit_price_eur, 'taxable_amount_original' => (float) $l->taxable_amount_original, 'taxable_amount_eur' => (float) $l->taxable_amount_eur, 'source_vat_nature' => $l->source_vat_nature, 'vat_rate' => (float) $l->vat_rate, 'vat_nature' => $l->vat_nature, 'vat_amount_eur' => (float) $l->vat_amount_eur, 'deductibility_percent' => (float) $l->deductibility_percent, 'deductible_vat_eur' => (float) $l->deductible_vat_eur, 'non_deductible_vat_eur' => (float) $l->non_deductible_vat_eur, 'normative_reference' => $l->normative_reference])->all())`
  - `sdi_logs`: `$this->whenLoaded('sdiLogs', static fn(): array => $model->sdiLogs->map(static fn($log): array => ['id' => $log->id, 'event_type' => $log->event_type, 'from_status' => $log->from_status, 'to_status' => $log->to_status, 'sdi_identificativo' => $log->sdi_identificativo, 'sdi_filename' => $log->sdi_filename, 'error_code' => $log->error_code, 'error_description' => $log->error_description, 'created_at' => $log->created_at?->toIso8601String()])->all())`
  - `created_at`: `$model->created_at?->toIso8601String()`
  - `updated_at`: `$model->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->generator->updateAndRebuild()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/esterometro/self-invoices/{id}/reconcile-vat`

- **Route Name**: `-`
- **Action**: `Modules\Esterometro\Http\Controllers\SelfInvoiceController@reconcileVat`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:esterometro`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Esterometro\Http\Resources\SelfInvoiceResource`
  - `id`: `$model->id`
  - `tenant_id`: `$model->tenant_id`
  - `passive_invoice_id`: `$model->passive_invoice_id`
  - `supplier_id`: `$model->supplier_id`
  - `document_type`: `$model->document_type->value`
  - `document_type_label`: `$model->document_type->description()`
  - `legal_reference`: `$model->document_type->legalReference()`
  - `suggested_document_type`: `$model->suggested_document_type?->value`
  - `is_type_overridden`: `$model->is_type_overridden`
  - `override_reason`: `$model->override_reason`
  - `compliance_warnings`: `$model->compliance_warnings ?? []`
  - `status`: `$model->status->value`
  - `sdi_status`: `$model->sdi_status->value`
  - `deadline_urgency`: `$urgency->value`
  - `document_number`: `$model->document_number`
  - `fiscal_year`: `$model->fiscal_year`
  - `sequential_number`: `$model->sequential_number`
  - `sectional_code`: `$model->sectional_code`
  - `integration_date`: `$model->integration_date->toDateString()`
  - `operation_date`: `$model->operation_date?->toDateString()`
  - `receipt_date`: `$model->receipt_date?->toDateString()`
  - `transmission_deadline_date`: `$model->transmission_deadline_date->toDateString()`
  - `regularization_trigger`: `$model->regularization_trigger`
  - `supplier_country_code`: `$model->supplier_country_code`
  - `supplier_region`: `$model->supplier_region`
  - `supplier_name`: `$model->supplier_name`
  - `supplier_vat_number`: `$model->supplier_vat_number`
  - `supplier_fiscal_code`: `$model->supplier_fiscal_code`
  - `supplier_address`: `$model->supplier_address`
  - `original_invoice_number`: `$model->original_invoice_number`
  - `original_invoice_date`: `$model->original_invoice_date?->toDateString()`
  - `original_sdi_identifier`: `$model->original_sdi_identifier`
  - `original_currency`: `$model->original_currency`
  - `original_net_amount`: `(float) $model->original_net_amount`
  - `original_vat_amount`: `(float) $model->original_vat_amount`
  - `original_gross_amount`: `(float) $model->original_gross_amount`
  - `exchange_rate`: `(float) $model->exchange_rate`
  - `exchange_rate_date`: `$model->exchange_rate_date?->toDateString()`
  - `exchange_rate_source`: `$model->exchange_rate_source`
  - `currency`: `$model->currency`
  - `taxable_amount_eur`: `(float) $model->taxable_amount_eur`
  - `vat_amount_eur`: `(float) $model->vat_amount_eur`
  - `deductible_vat_eur`: `(float) $model->deductible_vat_eur`
  - `non_deductible_vat_eur`: `(float) $model->non_deductible_vat_eur`
  - `gross_amount_eur`: `(float) $model->gross_amount_eur`
  - `soggetto_emittente`: `$model->soggetto_emittente`
  - `recipient_code`: `$model->recipient_code`
  - `sdi_identificativo`: `$model->sdi_identificativo`
  - `sdi_filename`: `$model->sdi_filename`
  - `xml_content`: `$this->when($request->boolean('include_xml') || $request->routeIs('*.show'), $model->xml_content)`
  - `xml_sha256`: `$model->xml_sha256`
  - `sent_at`: `$model->sent_at?->toIso8601String()`
  - `delivered_at`: `$model->delivered_at?->toIso8601String()`
  - `rejected_at`: `$model->rejected_at?->toIso8601String()`
  - `rejection_code`: `$model->rejection_code`
  - `rejection_description`: `$model->rejection_description`
  - `sales_vat_entry_id`: `$model->sales_vat_entry_id`
  - `purchase_vat_entry_id`: `$model->purchase_vat_entry_id`
  - `journal_entry_id`: `$model->journal_entry_id`
  - `is_vat_reconciled`: `$model->is_vat_reconciled`
  - `notes`: `$model->notes`
  - `lines`: `$this->whenLoaded('lines', static fn(): array => $model->lines->map(static fn($l): array => ['id' => $l->id, 'line_number' => $l->line_number, 'description' => $l->description, 'transaction_nature' => $l->transaction_nature->value, 'quantity' => (float) $l->quantity, 'unit_price_original' => (float) $l->unit_price_original, 'unit_price_eur' => (float) $l->unit_price_eur, 'taxable_amount_original' => (float) $l->taxable_amount_original, 'taxable_amount_eur' => (float) $l->taxable_amount_eur, 'source_vat_nature' => $l->source_vat_nature, 'vat_rate' => (float) $l->vat_rate, 'vat_nature' => $l->vat_nature, 'vat_amount_eur' => (float) $l->vat_amount_eur, 'deductibility_percent' => (float) $l->deductibility_percent, 'deductible_vat_eur' => (float) $l->deductible_vat_eur, 'non_deductible_vat_eur' => (float) $l->non_deductible_vat_eur, 'normative_reference' => $l->normative_reference])->all())`
  - `sdi_logs`: `$this->whenLoaded('sdiLogs', static fn(): array => $model->sdiLogs->map(static fn($log): array => ['id' => $log->id, 'event_type' => $log->event_type, 'from_status' => $log->from_status, 'to_status' => $log->to_status, 'sdi_identificativo' => $log->sdi_identificativo, 'sdi_filename' => $log->sdi_filename, 'error_code' => $log->error_code, 'error_description' => $log->error_description, 'created_at' => $log->created_at?->toIso8601String()])->all())`
  - `created_at`: `$model->created_at?->toIso8601String()`
  - `updated_at`: `$model->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->vatReconciliation->reconcile()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/esterometro/self-invoices/{id}/sdi-notification`

- **Route Name**: `-`
- **Action**: `Modules\Esterometro\Http\Controllers\SelfInvoiceController@recordSdiNotification`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:esterometro`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `notification_type`
  - `sdi_identificativo`
  - `error_code`
  - `error_description`
  - `raw_payload`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Esterometro\Http\Requests\RecordSdiNotificationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `notification_type`: `['required', 'string', 'in:' . implode(',', self::NotificationTypes)]`
    - `sdi_identificativo`: `['nullable', 'string', 'max:64']`
    - `error_code`: `['nullable', 'string', 'max:30']`
    - `error_description`: `['nullable', 'string', 'max:2000']`
    - `raw_payload`: `['nullable', 'string']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Esterometro\Http\Resources\SelfInvoiceResource`
  - `id`: `$model->id`
  - `tenant_id`: `$model->tenant_id`
  - `passive_invoice_id`: `$model->passive_invoice_id`
  - `supplier_id`: `$model->supplier_id`
  - `document_type`: `$model->document_type->value`
  - `document_type_label`: `$model->document_type->description()`
  - `legal_reference`: `$model->document_type->legalReference()`
  - `suggested_document_type`: `$model->suggested_document_type?->value`
  - `is_type_overridden`: `$model->is_type_overridden`
  - `override_reason`: `$model->override_reason`
  - `compliance_warnings`: `$model->compliance_warnings ?? []`
  - `status`: `$model->status->value`
  - `sdi_status`: `$model->sdi_status->value`
  - `deadline_urgency`: `$urgency->value`
  - `document_number`: `$model->document_number`
  - `fiscal_year`: `$model->fiscal_year`
  - `sequential_number`: `$model->sequential_number`
  - `sectional_code`: `$model->sectional_code`
  - `integration_date`: `$model->integration_date->toDateString()`
  - `operation_date`: `$model->operation_date?->toDateString()`
  - `receipt_date`: `$model->receipt_date?->toDateString()`
  - `transmission_deadline_date`: `$model->transmission_deadline_date->toDateString()`
  - `regularization_trigger`: `$model->regularization_trigger`
  - `supplier_country_code`: `$model->supplier_country_code`
  - `supplier_region`: `$model->supplier_region`
  - `supplier_name`: `$model->supplier_name`
  - `supplier_vat_number`: `$model->supplier_vat_number`
  - `supplier_fiscal_code`: `$model->supplier_fiscal_code`
  - `supplier_address`: `$model->supplier_address`
  - `original_invoice_number`: `$model->original_invoice_number`
  - `original_invoice_date`: `$model->original_invoice_date?->toDateString()`
  - `original_sdi_identifier`: `$model->original_sdi_identifier`
  - `original_currency`: `$model->original_currency`
  - `original_net_amount`: `(float) $model->original_net_amount`
  - `original_vat_amount`: `(float) $model->original_vat_amount`
  - `original_gross_amount`: `(float) $model->original_gross_amount`
  - `exchange_rate`: `(float) $model->exchange_rate`
  - `exchange_rate_date`: `$model->exchange_rate_date?->toDateString()`
  - `exchange_rate_source`: `$model->exchange_rate_source`
  - `currency`: `$model->currency`
  - `taxable_amount_eur`: `(float) $model->taxable_amount_eur`
  - `vat_amount_eur`: `(float) $model->vat_amount_eur`
  - `deductible_vat_eur`: `(float) $model->deductible_vat_eur`
  - `non_deductible_vat_eur`: `(float) $model->non_deductible_vat_eur`
  - `gross_amount_eur`: `(float) $model->gross_amount_eur`
  - `soggetto_emittente`: `$model->soggetto_emittente`
  - `recipient_code`: `$model->recipient_code`
  - `sdi_identificativo`: `$model->sdi_identificativo`
  - `sdi_filename`: `$model->sdi_filename`
  - `xml_content`: `$this->when($request->boolean('include_xml') || $request->routeIs('*.show'), $model->xml_content)`
  - `xml_sha256`: `$model->xml_sha256`
  - `sent_at`: `$model->sent_at?->toIso8601String()`
  - `delivered_at`: `$model->delivered_at?->toIso8601String()`
  - `rejected_at`: `$model->rejected_at?->toIso8601String()`
  - `rejection_code`: `$model->rejection_code`
  - `rejection_description`: `$model->rejection_description`
  - `sales_vat_entry_id`: `$model->sales_vat_entry_id`
  - `purchase_vat_entry_id`: `$model->purchase_vat_entry_id`
  - `journal_entry_id`: `$model->journal_entry_id`
  - `is_vat_reconciled`: `$model->is_vat_reconciled`
  - `notes`: `$model->notes`
  - `lines`: `$this->whenLoaded('lines', static fn(): array => $model->lines->map(static fn($l): array => ['id' => $l->id, 'line_number' => $l->line_number, 'description' => $l->description, 'transaction_nature' => $l->transaction_nature->value, 'quantity' => (float) $l->quantity, 'unit_price_original' => (float) $l->unit_price_original, 'unit_price_eur' => (float) $l->unit_price_eur, 'taxable_amount_original' => (float) $l->taxable_amount_original, 'taxable_amount_eur' => (float) $l->taxable_amount_eur, 'source_vat_nature' => $l->source_vat_nature, 'vat_rate' => (float) $l->vat_rate, 'vat_nature' => $l->vat_nature, 'vat_amount_eur' => (float) $l->vat_amount_eur, 'deductibility_percent' => (float) $l->deductibility_percent, 'deductible_vat_eur' => (float) $l->deductible_vat_eur, 'non_deductible_vat_eur' => (float) $l->non_deductible_vat_eur, 'normative_reference' => $l->normative_reference])->all())`
  - `sdi_logs`: `$this->whenLoaded('sdiLogs', static fn(): array => $model->sdiLogs->map(static fn($log): array => ['id' => $log->id, 'event_type' => $log->event_type, 'from_status' => $log->from_status, 'to_status' => $log->to_status, 'sdi_identificativo' => $log->sdi_identificativo, 'sdi_filename' => $log->sdi_filename, 'error_code' => $log->error_code, 'error_description' => $log->error_description, 'created_at' => $log->created_at?->toIso8601String()])->all())`
  - `created_at`: `$model->created_at?->toIso8601String()`
  - `updated_at`: `$model->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->dispatcher->handleNotification()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/esterometro/self-invoices/{id}/send-sdi`

- **Route Name**: `-`
- **Action**: `Modules\Esterometro\Http\Controllers\SelfInvoiceController@sendToSdi`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:esterometro`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Esterometro\Http\Resources\SelfInvoiceResource`
  - `id`: `$model->id`
  - `tenant_id`: `$model->tenant_id`
  - `passive_invoice_id`: `$model->passive_invoice_id`
  - `supplier_id`: `$model->supplier_id`
  - `document_type`: `$model->document_type->value`
  - `document_type_label`: `$model->document_type->description()`
  - `legal_reference`: `$model->document_type->legalReference()`
  - `suggested_document_type`: `$model->suggested_document_type?->value`
  - `is_type_overridden`: `$model->is_type_overridden`
  - `override_reason`: `$model->override_reason`
  - `compliance_warnings`: `$model->compliance_warnings ?? []`
  - `status`: `$model->status->value`
  - `sdi_status`: `$model->sdi_status->value`
  - `deadline_urgency`: `$urgency->value`
  - `document_number`: `$model->document_number`
  - `fiscal_year`: `$model->fiscal_year`
  - `sequential_number`: `$model->sequential_number`
  - `sectional_code`: `$model->sectional_code`
  - `integration_date`: `$model->integration_date->toDateString()`
  - `operation_date`: `$model->operation_date?->toDateString()`
  - `receipt_date`: `$model->receipt_date?->toDateString()`
  - `transmission_deadline_date`: `$model->transmission_deadline_date->toDateString()`
  - `regularization_trigger`: `$model->regularization_trigger`
  - `supplier_country_code`: `$model->supplier_country_code`
  - `supplier_region`: `$model->supplier_region`
  - `supplier_name`: `$model->supplier_name`
  - `supplier_vat_number`: `$model->supplier_vat_number`
  - `supplier_fiscal_code`: `$model->supplier_fiscal_code`
  - `supplier_address`: `$model->supplier_address`
  - `original_invoice_number`: `$model->original_invoice_number`
  - `original_invoice_date`: `$model->original_invoice_date?->toDateString()`
  - `original_sdi_identifier`: `$model->original_sdi_identifier`
  - `original_currency`: `$model->original_currency`
  - `original_net_amount`: `(float) $model->original_net_amount`
  - `original_vat_amount`: `(float) $model->original_vat_amount`
  - `original_gross_amount`: `(float) $model->original_gross_amount`
  - `exchange_rate`: `(float) $model->exchange_rate`
  - `exchange_rate_date`: `$model->exchange_rate_date?->toDateString()`
  - `exchange_rate_source`: `$model->exchange_rate_source`
  - `currency`: `$model->currency`
  - `taxable_amount_eur`: `(float) $model->taxable_amount_eur`
  - `vat_amount_eur`: `(float) $model->vat_amount_eur`
  - `deductible_vat_eur`: `(float) $model->deductible_vat_eur`
  - `non_deductible_vat_eur`: `(float) $model->non_deductible_vat_eur`
  - `gross_amount_eur`: `(float) $model->gross_amount_eur`
  - `soggetto_emittente`: `$model->soggetto_emittente`
  - `recipient_code`: `$model->recipient_code`
  - `sdi_identificativo`: `$model->sdi_identificativo`
  - `sdi_filename`: `$model->sdi_filename`
  - `xml_content`: `$this->when($request->boolean('include_xml') || $request->routeIs('*.show'), $model->xml_content)`
  - `xml_sha256`: `$model->xml_sha256`
  - `sent_at`: `$model->sent_at?->toIso8601String()`
  - `delivered_at`: `$model->delivered_at?->toIso8601String()`
  - `rejected_at`: `$model->rejected_at?->toIso8601String()`
  - `rejection_code`: `$model->rejection_code`
  - `rejection_description`: `$model->rejection_description`
  - `sales_vat_entry_id`: `$model->sales_vat_entry_id`
  - `purchase_vat_entry_id`: `$model->purchase_vat_entry_id`
  - `journal_entry_id`: `$model->journal_entry_id`
  - `is_vat_reconciled`: `$model->is_vat_reconciled`
  - `notes`: `$model->notes`
  - `lines`: `$this->whenLoaded('lines', static fn(): array => $model->lines->map(static fn($l): array => ['id' => $l->id, 'line_number' => $l->line_number, 'description' => $l->description, 'transaction_nature' => $l->transaction_nature->value, 'quantity' => (float) $l->quantity, 'unit_price_original' => (float) $l->unit_price_original, 'unit_price_eur' => (float) $l->unit_price_eur, 'taxable_amount_original' => (float) $l->taxable_amount_original, 'taxable_amount_eur' => (float) $l->taxable_amount_eur, 'source_vat_nature' => $l->source_vat_nature, 'vat_rate' => (float) $l->vat_rate, 'vat_nature' => $l->vat_nature, 'vat_amount_eur' => (float) $l->vat_amount_eur, 'deductibility_percent' => (float) $l->deductibility_percent, 'deductible_vat_eur' => (float) $l->deductible_vat_eur, 'non_deductible_vat_eur' => (float) $l->non_deductible_vat_eur, 'normative_reference' => $l->normative_reference])->all())`
  - `sdi_logs`: `$this->whenLoaded('sdiLogs', static fn(): array => $model->sdiLogs->map(static fn($log): array => ['id' => $log->id, 'event_type' => $log->event_type, 'from_status' => $log->from_status, 'to_status' => $log->to_status, 'sdi_identificativo' => $log->sdi_identificativo, 'sdi_filename' => $log->sdi_filename, 'error_code' => $log->error_code, 'error_description' => $log->error_description, 'created_at' => $log->created_at?->toIso8601String()])->all())`
  - `created_at`: `$model->created_at?->toIso8601String()`
  - `updated_at`: `$model->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->dispatcher->dispatch()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/esterometro/self-invoices/{id}/validate`

- **Route Name**: `-`
- **Action**: `Modules\Esterometro\Http\Controllers\SelfInvoiceController@validateXml`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:esterometro`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `reconcile_vat` (default: `true`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Esterometro\Http\Resources\SelfInvoiceResource`
  - `id`: `$model->id`
  - `tenant_id`: `$model->tenant_id`
  - `passive_invoice_id`: `$model->passive_invoice_id`
  - `supplier_id`: `$model->supplier_id`
  - `document_type`: `$model->document_type->value`
  - `document_type_label`: `$model->document_type->description()`
  - `legal_reference`: `$model->document_type->legalReference()`
  - `suggested_document_type`: `$model->suggested_document_type?->value`
  - `is_type_overridden`: `$model->is_type_overridden`
  - `override_reason`: `$model->override_reason`
  - `compliance_warnings`: `$model->compliance_warnings ?? []`
  - `status`: `$model->status->value`
  - `sdi_status`: `$model->sdi_status->value`
  - `deadline_urgency`: `$urgency->value`
  - `document_number`: `$model->document_number`
  - `fiscal_year`: `$model->fiscal_year`
  - `sequential_number`: `$model->sequential_number`
  - `sectional_code`: `$model->sectional_code`
  - `integration_date`: `$model->integration_date->toDateString()`
  - `operation_date`: `$model->operation_date?->toDateString()`
  - `receipt_date`: `$model->receipt_date?->toDateString()`
  - `transmission_deadline_date`: `$model->transmission_deadline_date->toDateString()`
  - `regularization_trigger`: `$model->regularization_trigger`
  - `supplier_country_code`: `$model->supplier_country_code`
  - `supplier_region`: `$model->supplier_region`
  - `supplier_name`: `$model->supplier_name`
  - `supplier_vat_number`: `$model->supplier_vat_number`
  - `supplier_fiscal_code`: `$model->supplier_fiscal_code`
  - `supplier_address`: `$model->supplier_address`
  - `original_invoice_number`: `$model->original_invoice_number`
  - `original_invoice_date`: `$model->original_invoice_date?->toDateString()`
  - `original_sdi_identifier`: `$model->original_sdi_identifier`
  - `original_currency`: `$model->original_currency`
  - `original_net_amount`: `(float) $model->original_net_amount`
  - `original_vat_amount`: `(float) $model->original_vat_amount`
  - `original_gross_amount`: `(float) $model->original_gross_amount`
  - `exchange_rate`: `(float) $model->exchange_rate`
  - `exchange_rate_date`: `$model->exchange_rate_date?->toDateString()`
  - `exchange_rate_source`: `$model->exchange_rate_source`
  - `currency`: `$model->currency`
  - `taxable_amount_eur`: `(float) $model->taxable_amount_eur`
  - `vat_amount_eur`: `(float) $model->vat_amount_eur`
  - `deductible_vat_eur`: `(float) $model->deductible_vat_eur`
  - `non_deductible_vat_eur`: `(float) $model->non_deductible_vat_eur`
  - `gross_amount_eur`: `(float) $model->gross_amount_eur`
  - `soggetto_emittente`: `$model->soggetto_emittente`
  - `recipient_code`: `$model->recipient_code`
  - `sdi_identificativo`: `$model->sdi_identificativo`
  - `sdi_filename`: `$model->sdi_filename`
  - `xml_content`: `$this->when($request->boolean('include_xml') || $request->routeIs('*.show'), $model->xml_content)`
  - `xml_sha256`: `$model->xml_sha256`
  - `sent_at`: `$model->sent_at?->toIso8601String()`
  - `delivered_at`: `$model->delivered_at?->toIso8601String()`
  - `rejected_at`: `$model->rejected_at?->toIso8601String()`
  - `rejection_code`: `$model->rejection_code`
  - `rejection_description`: `$model->rejection_description`
  - `sales_vat_entry_id`: `$model->sales_vat_entry_id`
  - `purchase_vat_entry_id`: `$model->purchase_vat_entry_id`
  - `journal_entry_id`: `$model->journal_entry_id`
  - `is_vat_reconciled`: `$model->is_vat_reconciled`
  - `notes`: `$model->notes`
  - `lines`: `$this->whenLoaded('lines', static fn(): array => $model->lines->map(static fn($l): array => ['id' => $l->id, 'line_number' => $l->line_number, 'description' => $l->description, 'transaction_nature' => $l->transaction_nature->value, 'quantity' => (float) $l->quantity, 'unit_price_original' => (float) $l->unit_price_original, 'unit_price_eur' => (float) $l->unit_price_eur, 'taxable_amount_original' => (float) $l->taxable_amount_original, 'taxable_amount_eur' => (float) $l->taxable_amount_eur, 'source_vat_nature' => $l->source_vat_nature, 'vat_rate' => (float) $l->vat_rate, 'vat_nature' => $l->vat_nature, 'vat_amount_eur' => (float) $l->vat_amount_eur, 'deductibility_percent' => (float) $l->deductibility_percent, 'deductible_vat_eur' => (float) $l->deductible_vat_eur, 'non_deductible_vat_eur' => (float) $l->non_deductible_vat_eur, 'normative_reference' => $l->normative_reference])->all())`
  - `sdi_logs`: `$this->whenLoaded('sdiLogs', static fn(): array => $model->sdiLogs->map(static fn($log): array => ['id' => $log->id, 'event_type' => $log->event_type, 'from_status' => $log->from_status, 'to_status' => $log->to_status, 'sdi_identificativo' => $log->sdi_identificativo, 'sdi_filename' => $log->sdi_filename, 'error_code' => $log->error_code, 'error_description' => $log->error_description, 'created_at' => $log->created_at?->toIso8601String()])->all())`
  - `created_at`: `$model->created_at?->toIso8601String()`
  - `updated_at`: `$model->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->generator->validateAndBuildXml()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/esterometro/self-invoices/{id}/xml`

- **Route Name**: `-`
- **Action**: `Modules\Esterometro\Http\Controllers\SelfInvoiceController@downloadXml`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:esterometro`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($xml === null || $xml === '')`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/esterometro/settings`

- **Route Name**: `-`
- **Action**: `Modules\Esterometro\Http\Controllers\SettingsController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:esterometro`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Esterometro\Http\Resources\SelfInvoiceSettingResource`
  - `id`: `$s->id`
  - `tenant_id`: `$s->tenant_id`
  - `auto_generate_mode`: `$s->auto_generate_mode`
  - `auto_post_vat_registers`: `$s->auto_post_vat_registers`
  - `auto_post_journal`: `$s->auto_post_journal`
  - `sales_vat_section_code`: `$s->sales_vat_section_code`
  - `purchase_vat_section_code`: `$s->purchase_vat_section_code`
  - `numbering_prefix`: `$s->numbering_prefix`
  - `numbering_padding`: `$s->numbering_padding`
  - `default_recipient_code`: `$s->default_recipient_code`
  - `use_tenant_sdi_code`: `$s->use_tenant_sdi_code`
  - `signature_format`: `$s->signature_format`
  - `clearing_account_id`: `$s->clearing_account_id`
  - `non_deductible_account_id`: `$s->non_deductible_account_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/esterometro/settings`

- **Route Name**: `-`
- **Action**: `Modules\Esterometro\Http\Controllers\SettingsController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:esterometro`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Esterometro\Http\Requests\UpdateEsterometroSettingsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `auto_generate_mode`: `['sometimes', 'string', 'in:auto_draft,auto_validate,manual']`
    - `auto_post_vat_registers`: `['sometimes', 'boolean']`
    - `auto_post_journal`: `['sometimes', 'boolean']`
    - `sales_vat_section_code`: `['sometimes', 'string', 'max:20']`
    - `purchase_vat_section_code`: `['sometimes', 'string', 'max:20']`
    - `numbering_prefix`: `['sometimes', 'string', 'max:20']`
    - `numbering_padding`: `['sometimes', 'integer', 'min:3', 'max:8']`
    - `default_recipient_code`: `['sometimes', 'string', 'size:7']`
    - `use_tenant_sdi_code`: `['sometimes', 'boolean']`
    - `signature_format`: `['sometimes', 'string', 'in:none,cades,xades']`
    - `clearing_account_id`: `['nullable', 'uuid']`
    - `non_deductible_account_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Esterometro\Http\Resources\SelfInvoiceSettingResource`
  - `id`: `$s->id`
  - `tenant_id`: `$s->tenant_id`
  - `auto_generate_mode`: `$s->auto_generate_mode`
  - `auto_post_vat_registers`: `$s->auto_post_vat_registers`
  - `auto_post_journal`: `$s->auto_post_journal`
  - `sales_vat_section_code`: `$s->sales_vat_section_code`
  - `purchase_vat_section_code`: `$s->purchase_vat_section_code`
  - `numbering_prefix`: `$s->numbering_prefix`
  - `numbering_padding`: `$s->numbering_padding`
  - `default_recipient_code`: `$s->default_recipient_code`
  - `use_tenant_sdi_code`: `$s->use_tenant_sdi_code`
  - `signature_format`: `$s->signature_format`
  - `clearing_account_id`: `$s->clearing_account_id`
  - `non_deductible_account_id`: `$s->non_deductible_account_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

